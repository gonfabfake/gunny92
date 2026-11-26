# Ponte WebSocket ↔ TCP (Ruffle → Road) — README em PT-BR

> **Atualizado em:** 2026-11-08
> **Escopo deste documento:** `tools/socket-proxy.js` (rewrite), `INICIAR-PONTE.ps1`, `INICIAR-TUDO.ps1`, `Test-Ponte.ps1`, `play.php` / `config.php` do site (`D:\site 2.0`).
> **Regra:** nada aqui foi inventado — cada comportamento descrito pode ser conferido nos arquivos citados. Se algo ainda não está ativo em produção, está marcado como **PENDÊNCIA**.

---

## 1. O que é a ponte

A ponte é o programa `D:\Gunny92\tools\socket-proxy.js` (Node.js, sem dependências npm — **zero-dep**, só módulos nativos `http`, `net`, `crypto`) que faz a tradução entre o mundo do navegador e o mundo do servidor de jogo:

- O jogo DDTank/Gunny é um SWF que usa `flash.net.Socket`, ou seja, **TCP cru**.
- O Ruffle, rodando no navegador, **não abre TCP**. Ele abre um **WebSocket** para a URL informada em `config.socketProxy` (definida no `play.php`).
- Sem ponte, o Ruffle responde `Missing WebSocket proxy for host 127.0.0.1, port 8400` e o jogo trava na tela de login com a mensagem **“Xin loi, ket noi that bai, hay thu lai sau!”** (em português: “Desculpe, conexão falhou, tente novamente mais tarde”). Na prática, isso aparece para o jogador como **erro de 99% / carregamento travado**.

A ponte resolve isso: ela aceita o WebSocket do navegador e **encaminha os bytes binários, byte a byte, sem conversão**, para o `Road.Service` em TCP.

Resumo da arquitetura (rewrite atual):

| Conceito | Valor fixo por padrão |
|---|---|
| Escuta da ponte (WebSocket) | `127.0.0.1:8401` (apenas loopback) |
| Destino TCP (servidor de jogo) | `127.0.0.1:8400` (Road), **fixo** |
| URL de desenvolvimento no navegador | `ws://127.0.0.1:8401` (ver `config.php`/`play.php`) |
| URL de produção pretendida | `wss://DOMINIO/socket` (via reverse proxy com TLS — **pendência**, ver §9) |
| Health check | `http://127.0.0.1:8401/health` (JSON, só loopback) |
| Raiz HTTP | `http://127.0.0.1:8401/` → texto `socket-proxy WebSocket->TCP ativo...` |

---

## 2. Como funciona

### 2.1 Diagrama do fluxo

```
┌──────────────────────────┐       WebSocket binário       ┌───────────────────────┐
│  Navegador (Ruffle/SWF)  │ ────────────────────────────► │  socket-proxy.js      │
│  flash.net.Socket        │                               │  (127.0.0.1:8401)       │
└──────────────────────────┘                               │  Zero-dep, Node nativo  │
                                                         └───────────┬─────────────┘
                                                                     │ TCP cru, binário
                                                                     ▼
                                                         ┌───────────────────────┐
                                                         │  Road.Service         │
                                                         │  127.0.0.1:8400       │
                                                         └───────────────────────┘

Cadeia completa de subida (INICIAR-TUDO.ps1):
SQL Server (1433) → Center (9302) → Fighting (9308) → Road (8400) → IIS (80) → Ponte (8401)
```

### 2.2 O que a ponte faz (e o que ela não faz)

**Faz:**
- Fala o protocolo do Ruffle: aceita o WebSocket e encaminha **somente mensagens binárias** nos dois sentidos (WebSocket → TCP e TCP → WebSocket), sem compressão e sem conversão. Isso mantém **compatibilidade binária de 100%** com o protocolo do jogo.
- Formata frames RFC 6455 à mão (valida RSV, máscara obrigatória cliente→servidor, frames de controle ≤125 bytes, comprimentos de 16/64 bits, ping/pong/close, fragmentação estrita, backpressure com pause/resume nas duas direções).
- Destino TCP **fixo**, definido pelo operador (padrão `127.0.0.1:8400`, configurável via `--target`/`--target-host`/`--target-port` ou variáveis `PROXY_TARGET*`). A query `?host=&port=` que o navegador manda **nunca escolhe o destino**: ela só é aceita se for **igual ao destino fixo** (allowlist). Qualquer outro valor recebe **403 Forbidden**.
- Limites de segurança/robustez: limite global de conexões (padrão **200**), limite por IP (padrão **20**), limite de tamanho de mensagem/buffer (padrão **16 MiB**), heartbeat ping/pong (padrão **30 s**), timeout de inatividade (padrão **120 s**), timeout de conexão TCP (padrão **10 s**), validação opcional de Origin (`PROXY_ALLOWED_ORIGINS`), shutdown gracioso em `SIGINT`/`SIGTERM`.
- **Logs estruturados em JSON** (uma linha por evento: `ts`, `level`, `event`, `conn`, `ip`, contadores) **sem vazar payload, headers, `Sec-WebSocket-Key` ou query**. Fallback legado: mensagem de **texto** contendo `policy-file-request` recebe o XML de cross-domain policy **em WebSocket texto** — nunca é injetado no binário de jogo. Mensagem binária contendo essa substring é tratada como **dado de jogo** (bug corrigido na v3).
- Rotas HTTP sem Upgrade: `GET /` → texto histórico `socket-proxy WebSocket->TCP ativo. Conecte via WebSocket.` (o `INICIAR-PONTE.ps1` valida por essa frase); `GET /health` e `GET /stats` → JSON `{status, uptime, listen, target, stats}` **apenas de loopback**; de IP não-loopback retornam **404** (não revelam que o endpoint existe).

**Não faz:**
- **Não termina TLS.** A ponte escuta HTTP/WebSocket **sem TLS** (`ws://`). Não há certificado embutido nela.
- Não escolhe destino por URL, não faz balanceamento, não persiste dados.
- Não é um servidor de jogo: ela só traduz. `Center`, `Fighting` e `Road` continuam sendo os `.exe` .NET do servidor.

### 2.3 Por que a porta da ponte é fixa em **8401** (sem fallback)

A versão atual do `INICIAR-PONTE.ps1` (v3) usa **porta fixa 8401, sem fallback para 8402–8405**. Se a 8401 estiver ocupada por outro processo, o script **para com erro explícito em PT-BR** (exit 1) e **não mata processo alheio**. Motivo: cair silenciosamente em outra porta quebraria a URL que o `play.php` entrega ao Ruffle (`ws://host:8401/...`) e geraria erro 99% “fantasma”.

O kill é **seguro**: o script só encerra PIDs cuja linha de comando contenha `socket-proxy.js`. Processos Node alheios e o dono da porta (quando não é a ponte) nunca são encerrados automaticamente.

### 2.4 Papel de cada arquivo

| Arquivo | Papel |
|---|---|
| `D:\Gunny92\tools\socket-proxy.js` | A ponte em si (zero-dep). Escuta `127.0.0.1:8401`, aponta para `127.0.0.1:8400`. |
| `D:\Gunny92\INICIAR-PONTE.ps1` | Sobe **só** a ponte (quando os servidores já estão no ar). Kill seguro, health completo, máx. 2 tentativas com backoff. |
| `D:\Gunny92\INICIAR-TUDO.ps1` | Sobe tudo na ordem `SQL > Center > Fighting > Road > IIS > Ponte` e faz a validação final. A ponte é delegada ao `INICIAR-PONTE.ps1`. |
| `D:\Gunny92\tools\Test-Ponte.ps1` | Diagnóstico **sem abrir o jogo**: testa TCP 8400, Listen 8401, HTTP 200 em `/health` e WS 101. |
| `D:\site 2.0\config.php` | Configuração central do site. Define `GAME_SOCKET_TARGET_HOST` (`127.0.0.1`), `GAME_SOCKET_PORT` (`8400`), `GAME_SOCKET_PROXY_PORT` (`8401`), `GAME_WS_PROXY_URL` (configurável por ambiente) e `GAME_SOCKET_PROXY_HOSTS`. |
| `D:\site 2.0\play.php` | Página do jogo. Monta o `socketProxy` do Ruffle a partir do `config.php` + host dinâmico da requisição. |

---

## 3. Arquivos alterados e backups

### 3.1 O que foi alterado (rewrite da ponte + scripts + site)

| # | Arquivo | O que mudou |
|---|---|---|
| 1 | `D:\Gunny92\tools\socket-proxy.js` | Rewrite completo: zero-dep (framing RFC 6455 manual), destino fixo `127.0.0.1:8400`, escuta padrão `127.0.0.1:8401`, allowlist de destino, limites, heartbeat, `/health` loopback, logs JSON. |
| 2 | `D:\Gunny92\INICIAR-PONTE.ps1` | v3: porta fixa **8401 sem fallback**, kill seguro (só `socket-proxy.js`), anti-múltiplas-instâncias, health completo (4 itens), supervisão limitada (2 tentativas + backoff). |
| 3 | `D:\Gunny92\INICIAR-TUDO.ps1` | Ordem estrita com espera pronta (`Wait-TcpPort`/`Wait-Http`): `SQL > Center 9302 > Fighting 9308 > Road 8400 > IIS > Ponte 8401`; ponte delegada ao `INICIAR-PONTE.ps1`; validação final com os 4 itens de health; passo de voz não-bloqueante (8787). |
| 4 | `D:\Gunny92\tools\Test-Ponte.ps1` | Novo: 4 testes (TCP 8400, Listen 8401, HTTP 200 `/health`, WS 101) + inventário de PIDs + últimas linhas de log. Não abre jogo nem navegador. |
| 5 | `D:\site 2.0\config.php` | Bloco “Socket / WS”: `GAME_SOCKET_TARGET_HOST`, `GAME_SOCKET_PORT` (8400), `GAME_SOCKET_PROXY_PORT` (8401), `GAME_WS_PROXY_URL` (via `getenv`, `null` = auto), `GAME_SOCKET_PROXY_HOSTS`. Sem hard-code de domínio de prod. |
| 6 | `D:\site 2.0\play.php` | Monta `socketProxy` dinâmico: usa `GAME_WS_PROXY_URL` se definido; em HTTPS sem env usa `wss://host/socket`; em HTTP (dev) usa `ws://host:8401/`; anexa `?host=127.0.0.1&port=8400`; envia lista de hosts ao Ruffle. |

### 3.2 Backups existentes (liste conferido em disco)

**Ponte e scripts (em `D:\Gunny92`):**
- `D:\Gunny92\tools\socket-proxy.js.bak-20261108_003959`
- `D:\Gunny92\INICIAR-PONTE.ps1.bak_20261108_003949`
- `D:\Gunny92\INICIAR-TUDO.ps1.bak_20261108_003949`
- `D:\Gunny92\_backup_erro99_20261108\23-antes-socket-proxy.js-20261108_002959.bak`
- `D:\Gunny92\_backup_erro99_20261108\23-antes-INICIAR-PONTE.ps1-20261108_002959.bak`
- `D:\Gunny92\_backup_erro99_20261108\23-antes-INICIAR-TUDO.ps1-20261108_002959.bak`
- `D:\Gunny92\_backup_erro99_20261108\23-antes-_proxy_out.log-20261108_002959.bak`
- `D:\Gunny92\_backup_erro99_20261108\23-antes-_proxy_err.log-20261108_002959.bak`
- `D:\Gunny92\_backup_erro99_20261108\23-antes-_proxy_start.cmd-20261108_002959.bak`
- `D:\Gunny92\_backup_erro99_20261108\play.php.bak`
- `D:\Gunny92\_backup_erro99_20261108\play.php.site2.0.bak`

**Site (em `D:\site 2.0\backups`):**
- `D:\site 2.0\backups\socketproxy-config-20261108-004147\config.php`
- `D:\site 2.0\backups\socketproxy-config-20261108-004147\play.php`
- `D:\site 2.0\backups\20261108-004016-play.php`

> Observação: no `D:\Gunny92\_backup_erro99_20261108\` também há cópias de outros arquivos do projeto (configs, logs, `communication` etc.) geradas no mesmo backup de segurança. O que importa para reverter a ponte são os 9 itens listados acima.

---

## 4. Como iniciar

### 4.1 Subida completa (recomendado)

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Gunny92\INICIAR-TUDO.ps1
```

O script sobe, nesta ordem, com espera pronta em cada passo:

1. **SQL Server** (`MSSQLSERVER`, porta 1433) — verifica e tenta iniciar se estiver parado.
2. **Center** (`D:\Gunny92\Server\center\Center.Service.exe`, porta **9302**) — aguarda até 30 s.
3. **Fighting** (`D:\Gunny92\Server\fight\Fighting.Service.exe`, porta **9308**) — aguarda até 30 s.
4. **Road / Game Server** (`D:\Gunny92\Server\road\Road.Service.exe`, porta **8400**) — aguarda até 60 s.
5. **IIS / Site** (`W3SVC`, porta 80) — aguarda HTTP 200 em `http://127.0.0.1/`.
6. **Ponte** (`INICIAR-PONTE.ps1`, porta fixa **8401**) — health completo antes de declarar OK.
7. *(Opcional, não-bloqueante)* **Voz** (`D:\Gunny92\tools\INICIAR-VOZ.ps1`, porta 8787) — se falhar, o jogo/ponte continuam.

Ao final, o script imprime a **VALIDAÇÃO FINAL** (Center, Fighting, Road, Listen 8401, `/health` 200, WS 101) e a lista de portas em Listen (`80, 8400, 8401, 9302, 9308, 2109, 8787`).

### 4.2 Subir só a ponte (servidores já no ar)

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Gunny92\INICIAR-PONTE.ps1
```

Comportamento da v3 (porta fixa, sem fallback):

- Se já houver **1 ponte saudável** na 8401 (health completo OK), o script **não sobe outra** e sai com `exit 0`.
- Se houver **2 ou mais pontes**, encerra **todas as pontes** (com confirmação de `CommandLine` contendo `socket-proxy.js`) e sobe **1 só**.
- Se a porta 8401 estiver ocupada por **processo alheio** (não confirmado como ponte), o script **para com erro explícito** — libere a porta manualmente e rode de novo. **Nunca** usa 8402–8405.
- Tenta no máximo **2 vezes** com backoff (2 s, depois 4 s). **Não** faz loop infinito. Para supervisão contínua, use uma **Tarefa Agendada do Windows** que chama o script em caso de falha.

### 4.3 Como parar

| O que parar | Como |
|---|---|
| Ponte | `Stop-Process` só no PID confirmado como ponte (ver §5.2). Ou pelo Gerenciador de Tarefas / `taskkill /F /PID <pid> /T`. |
| Center / Fighting / Road | `Stop-Process -Name Center.Service,Fighting.Service,Road.Service -Force` (ou reinicie via `INICIAR-TUDO.ps1`, que já encerra as instâncias anteriores no início). |
| Site | Pare o serviço `W3SVC` ou o site `DDtank` no Gerenciador do IIS. |
| Tudo | Reinicie a máquina ou execute `INICIAR-TUDO.ps1` novamente (ele já mata só os servidores de jogo no início; a ponte é tratada dentro do `INICIAR-PONTE.ps1`). |

> **Regra de ouro:** nunca use `taskkill /F /IM node.exe` genérico — pode derrubar Node alheio (outros serviços). Mate apenas o PID confirmado da ponte.

---

## 5. Como verificar (sem abrir o jogo)

### 5.1 Diagnóstico oficial — `Test-Ponte.ps1`

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Gunny92\tools\Test-Ponte.ps1
```

Ele executa os **4 testes** e mostra o resultado de cada um (exit `0` = tudo OK, exit `1` = alguma falha):

1. **TCP 8400** (`127.0.0.1:8400`) — o Road responde?
2. **TCP Listen 8401** — a ponte está escutando? Mostra o PID dono e confirma se o `CommandLine` é `socket-proxy.js`.
3. **HTTP 200 em `/health`** — `http://127.0.0.1:8401/health` retorna 200 com corpo contendo `socket-proxy`.
4. **WebSocket 101** — handshake `ws://127.0.0.1:8401/?host=127.0.0.1&port=8400` chega em `State=Open`.

No final, ele lista os PIDs da ponte (ideal: **1**), avisa se houver múltiplas instâncias e imprime as **últimas 5 linhas** de `_proxy_out.log` e `_proxy_err.log`.

Parâmetros opcionais (não necessários no uso normal): `-PontePort 8401 -TargetHost 127.0.0.1 -TargetPort 8400`.

### 5.2 Verificações manuais rápidas

```powershell
# 1) Road respondendo?
Test-NetConnection 127.0.0.1 -Port 8400

# 2) Quem ocupa a 8401?
Get-NetTCPConnection -State Listen | Where-Object { $_.LocalPort -eq 8401 }
# PID dono:
Get-NetTCPConnection -State Listen | Where-Object { $_.LocalPort -eq 8401 } | Select-Object OwningProcess
# Confirma se é a ponte:
Get-CimInstance Win32_Process -Filter "ProcessId=<PID>" | Select-Object Name, ExecutablePath, CommandLine

# 3) Health da ponte (HTTP 200 + JSON):
Invoke-WebRequest -Uri http://127.0.0.1:8401/health -UseBasicParsing
# Raiz histórica:
Invoke-WebRequest -Uri http://127.0.0.1:8401/ -UseBasicParsing

# 4) PIDs da ponte:
Get-CimInstance Win32_Process -Filter "Name='node.exe'" | Where-Object { $_.CommandLine -like "*socket-proxy.js*" } | Select-Object ProcessId, CommandLine
```

> Desde o rewrite, a ponte escuta por padrão **apenas em `127.0.0.1`** (loopback). Se precisar escutar em LAN, passe `--host 0.0.0.0` explicitamente — isso será registrado como `warn` no log. No uso normal pelo `INICIAR-PONTE.ps1`, não passe `--host`: o script depende apenas do loopback.

---

## 6. Como configurar o endereço público

### 6.1 Desenvolvimento / acesso local (HTTP puro)

- **Não defina** `GAME_WS_PROXY_URL`. Com isso, o `play.php` deriva automaticamente:
  - Página em HTTP (`http://...`) → `ws://<host>:8401/?host=127.0.0.1&port=8400`
  - Exemplo local: `ws://127.0.0.1:8401`
- As constantes são definidas em `D:\site 2.0\config.php` (com override por variável de ambiente via `getenv`):

| Constante | Padrão dev | Env correspondente |
|---|---|---|
| `GAME_SOCKET_TARGET_HOST` | `127.0.0.1` | `GAME_SOCKET_TARGET_HOST` |
| `GAME_SOCKET_PORT` | `8400` | `GAME_SOCKET_PORT` |
| `GAME_SOCKET_PROXY_PORT` | `8401` | `GAME_SOCKET_PROXY_PORT` |
| `GAME_WS_PROXY_URL` | `null` (auto) | `GAME_WS_PROXY_URL` |
| `GAME_SOCKET_PROXY_HOSTS` | `177.11.56.131,127.0.0.1,192.168.1.112,localhost` | `GAME_SOCKET_PROXY_HOSTS` |

- `GAME_SOCKET_PROXY_HOSTS` é a lista (CSV) de hosts que o Ruffle aceita como proxy. O `play.php` sempre acrescenta o host dinâmico da requisição (`HTTP_HOST`) à lista, para nunca responder `Missing WebSocket proxy`.

### 6.2 Produção (HTTPS / WSS)

- Defina a variável de ambiente **no servidor** (sem gravar o domínio no código):

```powershell
# PowerShell (sessão do IIS/app pool, ou setx para persistir):
$env:GAME_WS_PROXY_URL = "wss://DOMINIO/socket"
# Para persistir como variável de máquina:
setx /M GAME_WS_PROXY_URL "wss://DOMINIO/socket"
```

- Com `GAME_WS_PROXY_URL` definido, o `play.php` usa esse valor literal como `socketProxy` do Ruffle (acrescentando `?host=127.0.0.1&port=8400` apenas se a URL ainda não tiver query).
- Se a página for servida em **HTTPS sem** `GAME_WS_PROXY_URL`, o `play.php` usa o fallback `wss://<host>/socket` (atrás de TLS termination no reverse proxy). **Nunca** use `wss://host:8401` direto: a ponte é plain HTTP e o handshake TLS quebraria.

> **Atenção — certificado para IP cru:** página em HTTPS com IP público puro (sem domínio DNS) não obtém certificado válido na maioria das CAs. Produção HTTPS/WSS exige **domínio DNS + certificado válido** (ex.: Let’s Encrypt). Com IP cru, o jogo só funciona com o site em **HTTP puro** (`ws://...`).

### 6.3 O que **não** mudar

- Não altere `socket-proxy.js` para tentar “colocar TLS dentro dela” — o caminho correto é o **reverse proxy** (nginx/IIS ARR) terminando TLS e repassando para `127.0.0.1:8401`.
- Não hard-code o domínio de produção no `play.php` ou `config.php`.

---

## 7. Como diagnosticar o erro de 99% / “ket noi that bai”

Sintomas típicos: o jogo carrega o SWF mas trava na tela de login em 99% ou mostra **“Xin loi, ket noi that bai, hay thu lai sau!”** também pode aparecer `Missing WebSocket proxy for host 127.0.0.1, port 8400` no console do navegador (F12).

Passo a passo (na ordem):

1. **Rode o diagnóstico oficial** sem abrir o jogo:

   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File D:\Gunny92\tools\Test-Ponte.ps1
   ```

2. **Interprete os 4 testes:**

   | Falha em | Causa provável | Ação |
   |---|---|---|
   | `[1/4] TCP 8400` | Road fora do ar ou ainda subindo | Rode `INICIAR-TUDO.ps1`. Se persistir, veja `D:\Gunny92\Server\road\logs\Error.log`. |
   | `[2/4] Listen 8401` | Ponte não está rodando | Rode `INICIAR-PONTE.ps1` (se os servidores já estão no ar) ou `INICIAR-TUDO.ps1`. |
   | `[2/4]` avisa “dono NÃO é socket-proxy.js” | Outro programa ocupou a 8401 | Libere a porta manualmente (Gerenciador de Tarefas, PID indicado). **Não** use outro fallback: a porta é fixa. |
   | `[3/4] HTTP /health` | Ponte não respondeu ou PID errado | Confira os logs (§8), reinicie só a ponte (`INICIAR-PONTE.ps1`). |
   | `[4/4] WS 101` | Ponte no ar mas Road inalcançável | Rode `INICIAR-TUDO.ps1` (Road primeiro). Verifique `road\logs\Error.log`. |
   | PIDs: “múltiplas” | Mais de uma ponte rodando | Rode `INICIAR-PONTE.ps1` — ele normaliza para **1** instância. |

3. **Outros sintomas:**
   - Navegador mostra `Missing WebSocket proxy`: o `socketProxy` do Ruffle não cobriu o host. Confira `GAME_SOCKET_PROXY_HOSTS` (config via env) e o host da página. O `play.php` já injeta o host dinâmico — mas se você alterou `config.php`, compare com o backup `socketproxy-config-20261108-004147`.
   - Site em **HTTPS** mas jogo falha: provavelmente `wss://host:8401` ou falta o reverse proxy. Ative `GAME_WS_PROXY_URL="wss://DOMINIO/socket"` (§6.2) — veja a **pendência** no §9.
   - `EADDRINUSE` no log da ponte: porta 8401 ocupada. Encerre só o PID confirmado da ponte (ver §5.2). Se o PID for alheio, libere manualmente.

---

## 8. Como ver os logs

### 8.1 Logs da ponte (append, nunca truncados)

| Arquivo | Conteúdo |
|---|---|
| `D:\Gunny92\tools\_proxy_out.log` | Saída principal: JSON estruturados (`proxy_start`, `ws_upgrade`, `tcp_connect`, `conn_closed`, métricas) + cabeçalhos `[PS]` do `INICIAR-PONTE.ps1`. |
| `D:\Gunny92\tools\_proxy_err.log` | Erros: `listen_error` (`EADDRINUSE`), `tcp_error`, `ws_error`, erros de diagnóstico do PowerShell. |

```powershell
# Últimas 20 linhas:
Get-Content D:\Gunny92\tools\_proxy_out.log -Tail 20
Get-Content D:\Gunny92\tools\_proxy_err.log -Tail 20

# Acompanhar ao vivo (Ctrl+C para parar):
Get-Content D:\Gunny92\tools\_proxy_out.log -Wait -Tail 20
```

O `INICIAR-PONTE.ps1` escreve via wrapper `D:\Gunny92\tools\_proxy_start.cmd` com `>>`/`2>>` (append real via `cmd.exe /c`) — **os logs nunca são truncados** na subida. Os eventos JSON nunca incluem payload, headers, `Sec-WebSocket-Key` ou query completa.

### 8.2 Health em JSON (loopback apenas)

```powershell
Invoke-WebRequest -Uri http://127.0.0.1:8401/health -UseBasicParsing | ConvertFrom-Json | ConvertTo-Json -Depth 5
```

Retorna: `status`, `ts`, `uptimeSec`, `pid`, `listen`, `target`, `limits` e `stats` (conexões ativas, aceitas/rejeitadas, frames, bytes, timeouts, erros). De IP não-loopback, retorna **404**.

### 8.3 Logs dos servidores de jogo

- Center: `D:\Gunny92\Server\center\logs\Error.log`
- Fighting: `D:\Gunny92\Server\fight\logs\Error.log`
- Road: `D:\Gunny92\Server\road\logs\Error.log`
- Saída padrão de cada um: `_out.txt` na pasta do servidor (gerado pelo `INICIAR-TUDO.ps1`).

---

## 9. Pendências (não embarcar em produção sem resolver)

> **Verificado em 2026-11-08:** o código está pronto para HTTPS/WSS, mas a **infraestrutura de produção ainda não está ativa**.

| # | Pendência | Situação atual (verificada) | O que falta |
|---|---|---|---|
| P1 | **Reverse proxy com TLS termination para WSS** | `D:\site 2.0\Web.config` **não** contém ARR/proxy nem regra para `/socket`. O site sobe em **HTTP puro** (`http://127.0.0.1/`, `http://177.11.56.131/`). A ponte escuta `ws://` sem TLS. | Configurar IIS ARR (ou nginx) com certificado válido para o domínio, fazendo `wss://DOMINIO/socket` → `http://127.0.0.1:8401`. |
| P2 | **Variável `GAME_WS_PROXY_URL` em produção** | `config.php` lê via `getenv` e cai para `null` (auto). Nenhum domínio de prod está gravado no código (correto). | Definir `GAME_WS_PROXY_URL="wss://DOMINIO/socket"` no ambiente do servidor (ver §6.2) e reciclar o app pool. |
| P3 | **Certificado válido + DNS** | Sem reverse proxy/TLS ativo, não há certificado publicado para o IP/domínio. IP cru não gera cert válido na maioria das CAs. | Apontar DNS do domínio para o servidor, emitir certificado (ex.: Let’s Encrypt) e publicar no IIS. |
| P4 | **Redirecionar/ajustar `SITE_BASE_URL` e URLs do jogo para HTTPS** | `config.php` usa `http://177.11.56.131` (HTTP). | Ajustar para `https://DOMINIO` somente após P1–P3 estarem ativos (senão, o jogo quebra por TLS). |

Enquanto P1–P3 não forem resolvidos, **use HTTP puro** com `ws://` (dev local ou IP público HTTP). Não force `wss://host:8401` — sempre quebrará.

---

## 10. Como reverter (rollback)

Se o rewrite causar regressão, volte aos backups **na ordem abaixo**. Faça cópia do estado atual antes de tudo.

### 10.1 Reverter a ponte e os scripts

```powershell
# 1) Copie o estado atual para uma pasta de segurança:
Copy-Item D:\Gunny92\tools\socket-proxy.js D:\Gunny92\tools\socket-proxy.js.atual-antes-rollback.bak -Force
Copy-Item D:\Gunny92\INICIAR-PONTE.ps1 D:\Gunny92\INICIAR-PONTE.ps1.atual-antes-rollback.bak -Force
Copy-Item D:\Gunny92\INICIAR-TUDO.ps1 D:\Gunny92\INICIAR-TUDO.ps1.atual-antes-rollback.bak -Force

# 2) Restaure os backups listados em §3.2 (escolha UM conjunto):
Copy-Item D:\Gunny92\tools\socket-proxy.js.bak-20261108_003959 D:\Gunny92\tools\socket-proxy.js -Force
Copy-Item D:\Gunny92\INICIAR-PONTE.ps1.bak_20261108_003949 D:\Gunny92\INICIAR-PONTE.ps1 -Force
Copy-Item D:\Gunny92\INICIAR-TUDO.ps1.bak_20261108_003949 D:\Gunny92\INICIAR-TUDO.ps1 -Force

# — ou, se preferir o backup pré-correção do erro 99%:
# Copy-Item D:\Gunny92\_backup_erro99_20261108\23-antes-socket-proxy.js-20261108_002959.bak D:\Gunny92\tools\socket-proxy.js -Force
# Copy-Item D:\Gunny92\_backup_erro99_20261108\23-antes-INICIAR-PONTE.ps1-20261108_002959.bak D:\Gunny92\INICIAR-PONTE.ps1 -Force
# Copy-Item D:\Gunny92\_backup_erro99_20261108\23-antes-INICIAR-TUDO.ps1-20261108_002959.bak D:\Gunny92\INICIAR-TUDO.ps1 -Force

# 3) Reinicie tudo:
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Gunny92\INICIAR-TUDO.ps1
```

> Atenção: os scripts restaurados são de **antes da v3** (porta fixa 8401 sem fallback). Se voltar a eles, confirme se o `play.php` antigo usa a mesma porta/URL — a ponte antiga pode esperar comportamento diferente. Se estiver inseguro, restaure **apenas** o `socket-proxy.js` antigo e mantenha os scripts v3 (verifique com `Test-Ponte.ps1` — o backup antigo pode não ter `/health` idêntico).

### 10.2 Reverter `play.php` / `config.php`

```powershell
# Cópia prévia do estado atual:
Copy-Item "D:\site 2.0\play.php" "D:\site 2.0\play.php.atual-antes-rollback.bak" -Force
Copy-Item "D:\site 2.0\config.php" "D:\site 2.0\config.php.atual-antes-rollback.bak" -Force

# Restaurar o backup da configuração socketProxy (2026-11-08):
Copy-Item "D:\site 2.0\backups\socketproxy-config-20261108-004147\play.php" "D:\site 2.0\play.php" -Force
Copy-Item "D:\site 2.0\backups\socketproxy-config-20261108-004147\config.php" "D:\site 2.0\config.php" -Force

# — ou o backup alternativo em _backup_erro99:
# Copy-Item D:\Gunny92\_backup_erro99_20261108\play.php.bak "D:\site 2.0\play.php" -Force
```

Depois de restaurar, recicle o app pool do IIS (ou reinicie o site no Gerenciador do IIS) e valide com `Test-Ponte.ps1` + uma partida de teste.

### 10.3 `Test-Ponte.ps1` é novo

O `Test-Ponte.ps1` não possui backup anterior (arquivo criado nesta entrega). Para “reverter”, basta removê-lo ou ignorá-lo — ele não é chamado automaticamente por nenhum script.

---

## 11. Referência rápida

```powershell
# Subida completa:
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Gunny92\INICIAR-TUDO.ps1

# Só a ponte (servidores já no ar):
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Gunny92\INICIAR-PONTE.ps1

# Diagnóstico (sem abrir o jogo):
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Gunny92\tools\Test-Ponte.ps1

# Health JSON:
Invoke-WebRequest -Uri http://127.0.0.1:8401/health -UseBasicParsing

# Últimas linhas de log:
Get-Content D:\Gunny92\tools\_proxy_out.log -Tail 20
Get-Content D:\Gunny92\tools\_proxy_err.log -Tail 20
```

| Item | Valor |
|---|---|
| Ponte | `D:\Gunny92\tools\socket-proxy.js` (zero-dep) |
| Escuta | `ws://127.0.0.1:8401` (dev) — `wss://DOMINIO/socket` (prod, **pendência**) |
| Destino | `tcp://127.0.0.1:8400` (Road), fixo |
| Health | `http://127.0.0.1:8401/health` (loopback) |
| Ordem de subida | `SQL > Center 9302 > Fighting 9308 > Road 8400 > IIS > Ponte 8401` |
| Porta da ponte | **Fixa 8401, sem fallback 8402–8405** |

---
*Documento gerado a partir da leitura direta dos arquivos em `D:\Gunny92` e `D:\site 2.0` em 2026-11-08. Nenhuma informação de infraestrutura externa foi inventada; itens não confirmados estão marcados como PENDÊNCIA.*
