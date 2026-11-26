# ============================================================
#  INICIAR-PONTE.ps1
#  Sobe SO a ponte WebSocket -> TCP (Ruffle web -> Road.Service)
#  Use quando os 3 servidores ja estao rodando e o jogo reclama
#  "Xin loi, ket noi that bai, hay thu lai sau!".
#
#  v3 - porta FIXA 8401, SEM fallback (2026-11-08):
#   - Porta fixa 8401. Nao ha fallback 8402..8405. Se a 8401 estiver
#     ocupada, o script NAO reutiliza outra porta. Erro explicito em
#     PT-BR e o script para (exit 1).
#   - Kill SEGURO: encerrar SOMENTE PIDs cujo CommandLine contenha
#     "socket-proxy.js". NUNCA mata Node alheio nem o dono da porta
#     se ele nao for a ponte. Se a porta estiver ocupada por outro
#     processo, erro explicito e nenhum kill e feito.
#   - Evitar multiplas instancias: se ja houver 1 ponte saudavel na
#     8401 (health completo OK), nao sobe outra instancia. Se houver
#     2+ pontes, encerra todas as pontes (seguro) e sobe 1 so.
#   - Health check COMPLETO: TCP 8400 (Road), TCP Listen 8401,
#     HTTP 200 em /health, WS 101 (ClientWebSocket).
#   - Reinicializacao supervisionada COM LIMITE: no maximo 2
#     tentativas com backoff (2s, depois 4s). NAO e loop infinito:
#     loop infinito mascararia erro de configuracao (porta ocupada
#     por processo alheio, Road fora do ar, Node quebrado) e
#     reiniciaria para sempre. Para supervisao continua, use uma
#     Tarefa Agendada que chama este script em caso de falha.
#   - Append REAL via wrapper .cmd + cmd.exe /c com >> e 2>>
#     (nunca truncar _proxy_out.log / _proxy_err.log). Cabecalhos PS usam
#     FileStream Append com FileShare.ReadWrite.
#   - Logs em PT-BR (ASCII seguro, sem acento, para console Windows).
# ============================================================

param(
    [int]$MaxTentativas = 2,
    [int]$BackoffBaseSeg = 2
)

$ErrorActionPreference = "Continue"
$proxy  = "D:\Gunny92\tools\socket-proxy.js"
$outLog = "D:\Gunny92\tools\_proxy_out.log"
$errLog = "D:\Gunny92\tools\_proxy_err.log"
$PontePort = 8401
$TargetHost = "127.0.0.1"
$TargetPortTcp = 8400
$HealthPath = "/health"

# Detecta elevacao (so para log claro; nao bloqueia).
$isAdmin = $false
try { $p = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent()); $isAdmin = $p.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator) } catch {}

function Append-Log([string]$path, [string]$line) {
    # Append robusto mesmo com stdout da ponte antiga preso via >> (FileShare.ReadWrite).
    try {
        $fs = [System.IO.File]::Open($path, [System.IO.FileMode]::Append, [System.IO.FileAccess]::Write, [System.IO.FileShare]::ReadWrite)
        $sw = New-Object System.IO.StreamWriter($fs, [System.Text.Encoding]::UTF8)
        $sw.WriteLine($line); $sw.Close()
        return $true
    } catch {
        try { Add-Content -Path $path -Value $line -Encoding UTF8 -ErrorAction SilentlyContinue; return $true } catch { return $false }
    }
}
function Log-App([string]$msg) {
    $ts = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
    if (-not (Append-Log $outLog "[$ts] [PS] $msg")) { Write-Host "[log-out-falhou] $msg" }
}
function Log-Err([string]$msg) {
    $ts = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
    if (-not (Append-Log $errLog "[$ts] [PS] $msg")) { Write-Host "[log-err-falhou] $msg" }
}
function Get-PidsPonte {
    # Retorna SOMENTE PIDs de node contendo socket-proxy.js na CommandLine.
    # Nunca inclui Node alheio.
    $lista = @()
    try {
        $lista += Get-CimInstance Win32_Process -Filter "Name='node.exe'" -ErrorAction SilentlyContinue |
            Where-Object { $_.CommandLine -like "*socket-proxy.js*" } | ForEach-Object { $_.ProcessId }
    } catch {}
    return @($lista | Where-Object { $_ } | Sort-Object -Unique)
}
function Get-DonoPorta8401 {
    $l = Get-NetTCPConnection -State Listen -ErrorAction SilentlyContinue | Where-Object { $_.LocalPort -eq $PontePort }
    if ($l) { return $l[0] } else { return $null }
}
function Get-InfoProcesso([int]$pidProc) {
    # Retorna Name/Path/CommandLine para PID dado, ou null.
    $info = $null
    try { $info = Get-CimInstance Win32_Process -Filter "ProcessId=$pidProc" -ErrorAction SilentlyContinue } catch {}
    if ($info) { return $info }
    return $null
}
function Test-TcpPort([string]$hostAlvo, [int]$porta) {
    # Teste TCP rapido sem DNS (TcpClient), timeout curto.
    $client = $null
    try {
        $client = New-Object System.Net.Sockets.TcpClient
        $iar = $client.BeginConnect($hostAlvo, $porta, $null, $null)
        if (-not $iar.AsyncWaitHandle.WaitOne(2500)) { return $false }
        if (-not $client.Connected) { return $false }
        return $true
    } catch { return $false }
    finally { if ($client) { try { $client.Close() } catch {} } }
}
function Test-HttpHealth([int]$porta) {
    # A ponte v3 responde JSON estruturado; a legada responde texto com HTTP 200.
    try {
        $url = "http://127.0.0.1:$porta$HealthPath"
        $r = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 5 -ErrorAction Stop
        $body = [string]$r.Content
        if ($r.StatusCode -ne 200 -or [string]$r.Headers['Content-Type'] -notmatch '^application/json(?:\s*;|\s*$)') {
            return @{ Ok = $false; Body = "HTTP $($r.StatusCode) /health nao e JSON v3 (possivel ponte legada)" }
        }
        $health = $body | ConvertFrom-Json -ErrorAction Stop
        $ok = ($health.status -ceq 'ok' -and
               $health.pid -is [int] -and $health.pid -gt 0 -and
               $health.listen -match ":$porta$" -and
               $health.target -ceq "${TargetHost}:$TargetPortTcp" -and
               $null -ne $health.limits.maxConnections -and
               $null -ne $health.stats.activeConnections)
        return @{ Ok = $ok; Pid = $health.pid; Body = if ($ok) { "HTTP 200 /health JSON v3 status=ok pid=$($health.pid)" } else { 'HTTP 200 /health sem assinatura/status da ponte v3' } }
    } catch { return @{ Ok = $false; Body = "HTTP falha em /health: $($_.Exception.Message)" } }
}
function Test-Ws101([int]$porta) {
    # Retorna @{Ok; Body}. Usa ClientWebSocket; 2 tentativas curtas.
    $msg = ""; $ok = $false
    for ($t = 1; $t -le 2; $t++) {
        $ws = $null; $cts = $null
        try {
            $ws = New-Object System.Net.WebSockets.ClientWebSocket
            $cts = New-Object System.Threading.CancellationTokenSource
            $cts.CancelAfter(5000)
            $uri = "ws://127.0.0.1:$porta/?host=$TargetHost&port=$TargetPortTcp"
            $ws.ConnectAsync([Uri]$uri, $cts.Token).Wait()
            if ($ws.State -eq [System.Net.WebSockets.WebSocketState]::Open) { $ok = $true; $msg = "WS State=Open (101) tentativa $t"; try { $ws.Abort() } catch {} }
            else { $msg = "WS State=$($ws.State) tentativa $t" }
        } catch { $msg = "WS tentativa $t falhou: $($_.Exception.Message)" }
        finally { if ($ws) { try { $ws.Dispose() } catch {} }; if ($cts) { try { $cts.Dispose() } catch {} } }
        if ($ok) { break }
        Start-Sleep -Seconds 1
    }
    return @{ Ok = $ok; Body = $msg }
}
function Test-HealthCompleto {
    # Health completo: TCP 8400, Listen 8401, HTTP 200 /health, WS 101.
    $tcp8400 = Test-TcpPort $TargetHost $TargetPortTcp
    $listen = Get-DonoPorta8401
    $listenOk = [bool]$listen
    $http = Test-HttpHealth $PontePort
    $ws = Test-Ws101 $PontePort
    $allOk = ($tcp8400 -and $listenOk -and $http.Ok -and $ws.Ok -and $http.Pid -eq $listen.OwningProcess)
    return @{
        Tcp8400  = $tcp8400
        Listen8401 = $listenOk
        Http = $http.Ok
        HttpBody = $http.Body
        Ws = $ws.Ok
        WsBody = $ws.Body
        AllOk = $allOk
        DonoPid = if ($listen) { $listen.OwningProcess } else { $null }
    }
}

Write-Host ""
Write-Host " ===================================================="
Write-Host "   Ponte WebSocket -> TCP (porta FIXA ws://127.0.0.1:8401)"
Write-Host "   v3 porta fixa 8401 sem fallback | IsAdmin=$isAdmin"
Write-Host "   Health: TCP 8400 + Listen 8401 + HTTP 200 /health + WS 101"
Write-Host "   Supervisao: maximo $MaxTentativas tentativas com backoff (SEM loop infinito)"
Write-Host " ===================================================="
Write-Host ""
Log-App "INICIAR-PONTE v3 inicio IsAdmin=$isAdmin portaFixa=$PontePort (sem fallback 8402..8405)"

# Validacoes basicas
if (-not (Test-Path $proxy)) {
    Write-Host " ERRO: arquivo da ponte nao encontrado: $proxy"
    Write-Host "       Verifique D:\Gunny92\tools\socket-proxy.js e tente de novo."
    Log-Err "proxy nao encontrado: $proxy"
    exit 1
}
$node = (Get-Command node -ErrorAction SilentlyContinue).Source
if (-not $node) {
    Write-Host " ERRO: Node.js nao encontrado no PATH."
    Write-Host "       Instale o Node.js (https://nodejs.org) ou adicione node.exe ao PATH e rode de novo."
    Log-Err "node nao encontrado no PATH"
    exit 1
}

# ---------- (a) Inventario: PIDs da ponte + dono da porta ----------
$pidsPonte = @(Get-PidsPonte)
$dono = Get-DonoPorta8401
$donoPid = $null
if ($dono) { $donoPid = $dono.OwningProcess }
Write-Host " PIDs da ponte (socket-proxy.js): $($pidsPonte -join ', ')"
if ($donoPid) { Write-Host " Dono da porta $PontePort (Listen): PID $donoPid" }
else { Write-Host " Dono da porta $PontePort (Listen): nenhum (porta livre)" }
Log-App "inventario pidsPonte=($($pidsPonte -join ',')) dono8401=$donoPid"

# ---------- (b) Kill SEGURO: nao matar processo alheio ----------
# Se a porta esta ocupada por quem NAO e socket-proxy.js, para agora.
$ponteComDono = $false
if ($donoPid -and ($pidsPonte -contains $donoPid)) { $ponteComDono = $true }
if ($donoPid -and -not $ponteComDono) {
    $infoDono = Get-InfoProcesso $donoPid
    $exeDono = ""
    $cmdDono = ""
    if ($infoDono) { $exeDono = [string]$infoDono.ExecutablePath; $cmdDono = [string]$infoDono.CommandLine }
    if (-not $exeDono) { try { $gp = Get-Process -Id $donoPid -ErrorAction Stop; $exeDono = $gp.ProcessName + ".exe" } catch {} }
    if (-not $exeDono) { $exeDono = "(nao legivel sem elevacao)" }
    if (-not $cmdDono) { $cmdDono = "(vazio/ilegivel - processo de outra sessao? Rode como administrador para confirmar)" }
    Write-Host ""
    Write-Host " ERRO EXPLICITO: porta $PontePort ocupada por PID $donoPid NAO confirmado como socket-proxy.js."
    Write-Host "       Processo dono: $exeDono"
    Write-Host "       CommandLine: $cmdDono"
    Write-Host "       O script NAO vai encerrar processo alheio e NAO vai usar fallback 8402..8405."
    Write-Host "       ACAO: libere a porta $PontePort manualmente (ex.: encerre PID $donoPid no Gerenciador de Tarefas)"
    Write-Host "             ou corrija o programa que abriu a porta, e rode este script de novo."
    Write-Host "       Observacao: se o PID for outra instancia da ponte em outra sessao, rode como ADMINISTRADOR:"
    Write-Host "             Stop-Process -Id $donoPid -Force ; taskkill /F /PID $donoPid /T"
    Log-Err "porta $PontePort ocupada por PID $donoPid NAO-ponte exe=$exeDono (kill seguro bloqueado; sem fallback)"
    Write-Host ""
    exit 1
}

# ---------- (c) Evitar multiplas instancias: ja saudavel? ----------
if ($pidsPonte.Count -eq 1 -and $ponteComDono) {
    Write-Host " Verificando se a instancia atual ja esta saudavel (health completo)..."
    $h0 = Test-HealthCompleto
    Write-Host "       TCP 8400=$($h0.Tcp8400) Listen8401=$($h0.Listen8401) HTTP200 /health=$($h0.Http) WS101=$($h0.Ws)"
    Log-App "health pre-checagem tcp8400=$($h0.Tcp8400) listen=$($h0.Listen8401) http=$($h0.Http) ws=$($h0.Ws) allOk=$($h0.AllOk)"
    if ($h0.AllOk) {
        Write-Host ""
        Write-Host " OK  Ponte ja esta ativa e saudavel (PID $($h0.DonoPid)). Nao vou subir outra instancia."
        Write-Host "     ws://127.0.0.1:$PontePort -> tcp://$TargetHost`:$TargetPortTcp"
        Write-Host "     HTTP 200 /health | WS 101 Open | Listen $PontePort PID $($h0.DonoPid)"
        Log-App "OK ja-saudavel PID=$($h0.DonoPid) (evitar multiplas instancias; sem reiniciar)"
        Write-Host ""
        exit 0
    } else {
        Write-Host "       Instancia atual NAO esta saudavel."
        Write-Host "       HTTP: $($h0.HttpBody)"
        Write-Host "       WS: $($h0.WsBody)"
        Write-Host "       Vou encerrar esta instancia da ponte e tentar uma nova (limite $MaxTentativas)."
    }
}

# ---------- (d) Mata SOMENTE ponte anterior (PID confirmado) ----------
if ($pidsPonte.Count -gt 1) {
    Write-Host " ATENCAO: multiplas instancias da ponte detectadas ($($pidsPonte.Count)): $($pidsPonte -join ', ')."
    Write-Host "        Vou encerrar TODAS e subir 1 so (evitar multiplas instancias)."
    Log-App "multiplas instancias detectadas pids=($($pidsPonte -join ',')) -> encerrando todas"
}
foreach ($pidKill in @($pidsPonte)) {
    # Confirmacao extra: le a CommandLine atual antes de matar.
    $confirm = Get-InfoProcesso $pidKill
    $cmd = if ($confirm) { [string]$confirm.CommandLine } else { "" }
    if ($cmd -notlike "*socket-proxy.js*") {
        Write-Host " [kill seguro] PID $pidKill NAO confirmado como ponte (CommandLine='$cmd'); IGNORADO."
        Log-App "kill seguro ignorado PID $pidKill (nao confirmado socket-proxy.js)"
        continue
    }
    $stopMsg = ""
    try { Stop-Process -Id $pidKill -Force -ErrorAction Stop; $stopMsg = "Stop-Process OK" }
    catch { $stopMsg = "Stop-Process falhou: $($_.Exception.Message)" }
    Write-Host " [kill] PID $pidKill (confirmado socket-proxy.js): $stopMsg"
    Log-App "kill ponte confirmada PID $pidKill : $stopMsg"
    $oldPref = $ErrorActionPreference
    try {
        $ErrorActionPreference = "SilentlyContinue"
        $tk = & taskkill.exe /PID $pidKill /F /T 2>&1 | Out-String
        $tk = $tk.Trim()
        Write-Host " [taskkill] /PID $pidKill /F /T -> $tk"
        Log-App "taskkill PID $pidKill -> $tk"
    } catch { Log-App "taskkill PID $pidKill erro: $($_.Exception.Message)" }
    finally { $ErrorActionPreference = $oldPref }
}
Start-Sleep -Seconds 1

# Re-inventario apos kill
$pidsDepois = @(Get-PidsPonte)
if ($pidsDepois.Count -gt 0) {
    Write-Host " ATENCAO: ainda ha PIDs da ponte: $($pidsDepois -join ', ')."
}

# ---------- (e) Espera curta (max 5s) a porta liberar ----------
$waited = 0
while ($waited -lt 5) {
    $lista = Get-NetTCPConnection -State Listen -ErrorAction SilentlyContinue | Where-Object { $_.LocalPort -eq $PontePort }
    if (-not $lista) { break }
    Start-Sleep -Seconds 1
    $waited++
}
$listaFinal = Get-NetTCPConnection -State Listen -ErrorAction SilentlyContinue | Where-Object { $_.LocalPort -eq $PontePort }
if ($listaFinal) {
    $pidOcupante = $listaFinal[0].OwningProcess
    $ePonte = $false
    if (@(Get-PidsPonte) -contains $pidOcupante) { $ePonte = $true }
    $infoO = Get-InfoProcesso $pidOcupante
    $cmdO = if ($infoO) { [string]$infoO.CommandLine } else { "" }
    Write-Host ""
    Write-Host " ERRO EXPLICITO: porta $PontePort ainda ocupada apos 5s (PID $pidOcupante)."
    if ($ePonte) {
        Write-Host "       Este PID e da ponte (socket-proxy.js), mas nao encerrou -- provavel 'Acesso negado'"
        Write-Host "       (processo de outra sessao). PARA SUBSTITUIR A PONTE ANTIGA, RODE COMO ADMINISTRADOR:"
        Write-Host "         Stop-Process -Id $pidOcupante -Force"
        Write-Host "         taskkill /F /PID $pidOcupante /T"
        Write-Host "         powershell -NoProfile -ExecutionPolicy Bypass -File `"D:\Gunny92\INICIAR-PONTE.ps1`""
    } else {
        Write-Host "       Este PID NAO e a ponte. O script NAO vai encerrar processo alheio."
        Write-Host "       CommandLine atual: $cmdO"
        Write-Host "       Libere a porta $PontePort manualmente e rode este script de novo."
    }
    Write-Host "       Sem fallback: a ponte NAO e reutilizada em outra porta."
    Log-Err "porta $PontePort ocupada apos 5s PID $pidOcupante ePonte=$ePonte (sem fallback; exit 1)"
    Write-Host ""
    exit 1
} else {
    Write-Host " Porta $PontePort livre (espera=${waited}s)."
    Log-App "porta $PontePort livre waited=${waited}s"
}

# ---------- (f) Sobe a ponte com supervisao limitada + backoff ----------
$wrapper = "D:\Gunny92\tools\_proxy_start.cmd"
$tentativa = 0
$ultimoH = $null
$cmdPidUltimo = $null
$nodePidUltimo = "desconhecido"
while ($tentativa -lt $MaxTentativas) {
    $tentativa++
    Write-Host ""
    Write-Host " Tentativa $tentativa de $MaxTentativas -- subindo ponte porta fixa $PontePort..."
    Log-App "tentativa $tentativa de $MaxTentativas subindo ponte porta=$PontePort node=$node proxy=$proxy (append, sem truncar)"
    Log-Err "tentativa $tentativa de $MaxTentativas subindo ponte porta=$PontePort (append, sem truncar)"
    [void](Append-Log $outLog "[$((Get-Date -Format 'yyyy-MM-dd HH:mm:ss'))] [PS] INICIAR-PONTE v3 tentativa $tentativa subindo ponte porta=$PontePort node=$node proxy=$proxy (append)")
    [void](Append-Log $errLog "[$((Get-Date -Format 'yyyy-MM-dd HH:mm:ss'))] [PS] INICIAR-PONTE v3 tentativa $tentativa subindo ponte porta=$PontePort (append, sem truncar)")
    Set-Content -Path $wrapper -Value "@echo off`r`n`"$node`" `"$proxy`" --port $PontePort >> `"$outLog`" 2>> `"$errLog`"`r`n" -Encoding ASCII -ErrorAction SilentlyContinue
    Write-Host " Wrapper: $(Get-Content $wrapper -Raw | Out-String)"
    $pp = Start-Process -FilePath "cmd.exe" -ArgumentList "/c `"$wrapper`"" `
            -WorkingDirectory "D:\Gunny92\tools" `
            -WindowStyle Minimized -PassThru
    $cmdPidUltimo = $pp.Id
    Start-Sleep -Seconds 3

    $listenChosen = Get-NetTCPConnection -State Listen -ErrorAction SilentlyContinue | Where-Object { $_.LocalPort -eq $PontePort } | Select-Object -First 1
    if ($listenChosen) { $nodePidUltimo = $listenChosen.OwningProcess }
    else {
        $nodeProc = Get-CimInstance Win32_Process -Filter "Name='node.exe'" -ErrorAction SilentlyContinue |
            Where-Object { $_.CommandLine -like "*socket-proxy.js*" } | Select-Object -First 1
        $nodePidUltimo = if ($nodeProc) { $nodeProc.ProcessId } else { "desconhecido" }
    }

    $ultimoH = Test-HealthCompleto
    Write-Host ""
    Write-Host " Health apos subida (tentativa $tentativa):"
    Write-Host "   TCP 8400 (Road)  : $($ultimoH.Tcp8400)"
    Write-Host "   TCP Listen 8401  : $($ultimoH.Listen8401) (dono PID $($ultimoH.DonoPid))"
    Write-Host "   HTTP 200 /health : $($ultimoH.Http) -- $($ultimoH.HttpBody)"
    Write-Host "   WS 101           : $($ultimoH.Ws) -- $($ultimoH.WsBody)"
    Log-App "health tentativa $tentativa tcp8400=$($ultimoH.Tcp8400) listen=$($ultimoH.Listen8401) http=$($ultimoH.Http) ws=$($ultimoH.Ws) allOk=$($ultimoH.AllOk) nodePid=$nodePidUltimo"

    if ($ultimoH.AllOk) {
        Write-Host ""
        Write-Host " OK  PID cmd=$cmdPidUltimo node=$nodePidUltimo   ws://127.0.0.1:$PontePort  ->  tcp://$TargetHost`:$TargetPortTcp"
        Write-Host "     HTTP 200 /health ativo | WS 101 Open | Listen $PontePort PID $($ultimoH.DonoPid)"
        Write-Host "     TCP 8400 OK (Road alcancavel)"
        Write-Host " Log (append): $outLog"
        Log-App "OK porta=$PontePort tentativa=$tentativa nodePid=$nodePidUltimo (todas as checagens OK)"
        Write-Host ""
        exit 0
    }

    # Falhou nesta tentativa: encerra a ponte que acabou de subir e tenta de novo com backoff.
    Write-Host ""
    Write-Host " FALHA nesta tentativa (veja detalhes acima)."
    $pidsTentativa = @(Get-PidsPonte)
    foreach ($pidLimp in $pidsTentativa) {
        $conf = Get-InfoProcesso $pidLimp
        $cmdLimp = if ($conf) { [string]$conf.CommandLine } else { "" }
        if ($cmdLimp -like "*socket-proxy.js*") {
            try { Stop-Process -Id $pidLimp -Force -ErrorAction Stop; Write-Host " [limpeza] Stop-Process PID $pidLimp OK" } catch { Write-Host " [limpeza] Stop-Process PID $pidLimp falhou: $($_.Exception.Message)" }
            $oldPref = $ErrorActionPreference
            try { $ErrorActionPreference = "SilentlyContinue"; $tk2 = & taskkill.exe /PID $pidLimp /F /T 2>&1 | Out-String; $tk2 = $tk2.Trim(); Write-Host " [limpeza taskkill] PID $pidLimp -> $tk2" } catch {}
            finally { $ErrorActionPreference = $oldPref }
        }
    }
    Start-Sleep -Seconds 1
    if ($tentativa -lt $MaxTentativas) {
        $espera = $BackoffBaseSeg * $tentativa
        Write-Host " Aguardando ${espera}s (backoff) antes da proxima tentativa..."
        Start-Sleep -Seconds $espera
    }
}

# Limitado esgotado: sem loop infinito.
Write-Host ""
Write-Host " FALHOU apos $MaxTentativas tentativas -- PID cmd=$cmdPidUltimo node=$nodePidUltimo"
if ($ultimoH) {
    Write-Host "   TCP 8400=$($ultimoH.Tcp8400) Listen8401=$($ultimoH.Listen8401) HTTP=$($ultimoH.Http) WS=$($ultimoH.Ws)"
    Write-Host "   HTTP: $($ultimoH.HttpBody)"
    Write-Host "   WS: $($ultimoH.WsBody)"
}
Write-Host " CAUSAS COMUNS (em PT-BR): Road (8400) ainda nao pronto; porta $PontePort ocupada por outro processo;"
Write-Host "   Node quebrado; socket-proxy.js com erro -- ultimas linhas de ${errLog}:"
if (Test-Path $errLog) { Get-Content $errLog -Tail 20 -ErrorAction SilentlyContinue | ForEach-Object { Write-Host "   $_" } }
Write-Host " Este script NAO faz loop infinito de proposito: limite de $MaxTentativas tentativas com backoff."
Write-Host " Se quiser supervisao continua, use Tarefa Agendada que chama este script em caso de falha."
Log-Err "FALHOU apos $MaxTentativas tentativas porta=$PontePort tcp8400=$($ultimoH.Tcp8400) http=$($ultimoH.Http) ws=$($ultimoH.Ws) (sem loop infinito)"
Write-Host ""
exit 1
