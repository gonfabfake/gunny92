# ============================================================
#  INICIAR-TUDO.ps1
#  DDTank Gunny92 - Inicializador completo
#  Ordem garantida: SQL -> Center 9302 -> Fighting 9308 ->
#  Road 8400 -> IIS -> ponte (8401 fixa) -> validacao final.
#
#  v3 (2026-11-08):
#   - Ordem estrita com espera pronta (Wait-TcpPort / Wait-Http),
#     sem depender so de Start-Sleep fixo.
#   - Ponte: delegada a INICIAR-PONTE.ps1 (porta FIXA 8401, sem
#     fallback 8402..8405, kill seguro so de socket-proxy.js,
#     health completo TCP 8400 + Listen 8401 + HTTP 200 /health + WS 101).
#   - Kill seguro: este script so mata Center/Fighting/Road no
#     inicio. A ponte NAO e morta aqui; o kill da ponte acontece
#     SOMENTE dentro de INICIAR-PONTE.ps1 com confirmacao de
#     CommandLine "socket-proxy.js". Nunca mata Node alheio.
#   - Validacao final com os 4 itens de health do ponte.
#   - Logs em PT-BR (ASCII seguro para console Windows).
# ============================================================

$ErrorActionPreference = "Continue"
$srv  = "D:\Gunny92\Server"
$site = "D:\site 2.0"
$PonteScript = "D:\Gunny92\INICIAR-PONTE.ps1"
$PontePort = 8401
$TargetHost = "127.0.0.1"
$TargetPortTcp = 8400
$HealthPath = "/health"

function Append-Log([string]$path, [string]$line) {
    # Append robusto com FileShare.ReadWrite (ponte segura stdout via >>).
    try {
        $fs = [System.IO.File]::Open($path, [System.IO.FileMode]::Append, [System.IO.FileAccess]::Write, [System.IO.FileShare]::ReadWrite)
        $sw = New-Object System.IO.StreamWriter($fs, [System.Text.Encoding]::UTF8)
        $sw.WriteLine($line); $sw.Close(); return $true
    } catch {
        try { Add-Content -Path $path -Value $line -Encoding UTF8 -ErrorAction SilentlyContinue; return $true } catch { return $false }
    }
}
function Test-TcpPort([string]$hostAlvo, [int]$porta) {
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
function Wait-TcpPort([string]$hostAlvo, [int]$porta, [int]$timeoutSec, [string]$descricao) {
    # Espera ativa ate a porta responder (max $timeoutSec). Retorna $true/$false.
    $esperado = 0
    while ($esperado -lt $timeoutSec) {
        if (Test-TcpPort $hostAlvo $porta) {
            Write-Host "        Pronto: $descricao responde em ${hostAlvo}:$porta (espera ${esperado}s)."
            return $true
        }
        Start-Sleep -Seconds 1
        $esperado++
    }
    Write-Host "        FALHOU: $descricao nao respondeu em ${hostAlvo}:$porta apos ${timeoutSec}s."
    return $false
}
function Wait-HttpOk([string]$url, [int]$timeoutSec, [string]$descricao) {
    $esperado = 0
    while ($esperado -lt $timeoutSec) {
        try {
            $r = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 5 -ErrorAction Stop
            if ($r.StatusCode -eq 200) {
                Write-Host "        Pronto: $descricao responde HTTP 200 em $url (espera ${esperado}s)."
                return $true
            }
        } catch {}
        Start-Sleep -Seconds 1
        $esperado++
    }
    Write-Host "        FALHOU: $descricao nao respondeu HTTP 200 em $url apos ${timeoutSec}s."
    return $false
}
function Test-HttpHealth([int]$porta) {
    try {
        $url = "http://127.0.0.1:$porta$HealthPath"
        $r = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 5 -ErrorAction Stop
        $body = [string]$r.Content
        $ok = ($r.StatusCode -eq 200 -and $body -like "*socket-proxy*")
        return @{ Ok = $ok; Body = "HTTP $($r.StatusCode) `"$url`": $body" }
    } catch { return @{ Ok = $false; Body = "HTTP falha em /health: $($_.Exception.Message)" } }
}
function Test-Ws101([int]$porta) {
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

Write-Host ""
Write-Host " ===================================================="
Write-Host "   DDTank Gunny92 - Iniciando servidor completo"
Write-Host "   Ordem: SQL -> Center 9302 -> Fighting 9308 -> Road 8400 -> IIS -> Ponte 8401 -> Validacao"
Write-Host " ===================================================="
Write-Host ""

# ---------- 0. Encerrar instancias anteriores (SO servidores de jogo; ponte delegada) ----------
Write-Host " Encerrando instancias anteriores dos servidores de jogo..."
Get-Process -Name "Center.Service","Fighting.Service","Road.Service" -ErrorAction SilentlyContinue |
    Stop-Process -Force -ErrorAction SilentlyContinue
Write-Host "        Observacao: a ponte (socket-proxy.js) NAO e encerrada aqui. Ela e tratada no passo 6/6"
Write-Host "        por INICIAR-PONTE.ps1 com kill seguro (somente PID com CommandLine socket-proxy.js)."
Start-Sleep -Seconds 1

# Aguardar ate que os handles dos DLLs (GameServerScripts.dll etc.) sejam liberados.
# 2s era insuficiente e causava UnauthorizedAccessException no RecompileScripts,
# derrubando o Road.Service ("Failed to start the server").
$waited = 0
while ($waited -lt 12) {
    $busy = $false
    foreach ($dll in @("D:\Gunny92\Server\road\GameServerScripts.dll","D:\Gunny92\Server\fight\GameServerScripts.dll","D:\Gunny92\Server\center\GameServerScripts.dll")) {
        if (Test-Path $dll) {
            try { [System.IO.File]::Open($dll,'Open','ReadWrite','None').Close() } catch { $busy = $true }
        }
    }
    if (-not $busy) { break }
    Start-Sleep -Seconds 1
    $waited++
}
Start-Sleep -Seconds 3

# ---------- 1. SQL Server (verificar antes de tudo) ----------
Write-Host " [1/6] SQL Server -- verificando..."
$sql = Get-Service -Name "MSSQLSERVER" -ErrorAction SilentlyContinue
if ($sql -and $sql.Status -ne "Running") {
    Write-Host "        SQL Server parado. Tentando iniciar..."
    Start-Service -Name "MSSQLSERVER" -ErrorAction SilentlyContinue
    Start-Sleep -Seconds 6
    $sql = Get-Service -Name "MSSQLSERVER" -ErrorAction SilentlyContinue
}
if ($sql -and $sql.Status -eq "Running") {
    Write-Host "        OK  SQL Server em execucao."
} else {
    Write-Host "        FALHOU: SQL Server nao esta em execucao. Verifique o servico MSSQLSERVER."
    Write-Host "        Os servidores de jogo vao tentar subir mesmo assim, mas podem falhar no banco."
}
$portSqlOk = Test-TcpPort "127.0.0.1" 1433
Write-Host "        TCP 1433 (SQL) responde: $portSqlOk"

# ---------- 2. Center (porta 9302) ----------
Write-Host " [2/6] Center Server (porta 9302)..."
$dir = "$srv\center"
$p = Start-Process -FilePath "$dir\Center.Service.exe" -WorkingDirectory $dir `
        -RedirectStandardOutput "$dir\_out.txt" -WindowStyle Minimized -PassThru
Start-Sleep -Seconds 3
if (Get-Process -Id $p.Id -ErrorAction SilentlyContinue) {
    Write-Host "        Processo iniciado PID $($p.Id). Aguardando porta 9302 pronta..."
    $centerPronto = Wait-TcpPort "127.0.0.1" 9302 30 "Center"
    if ($centerPronto) { Write-Host "        OK  Center pronto PID $($p.Id)" }
    else {
        Write-Host "        FALHOU: Center PID $($p.Id) nao abriu 9302 em 30s. Veja $dir\logs\Error.log"
    }
} else {
    Write-Host "        FALHOU - processo Center nao iniciou. Veja $dir\logs\Error.log"
}

# ---------- 3. Fighting (porta 9308) ----------
Write-Host " [3/6] Fighting Server (porta 9308)..."
$dir = "$srv\fight"
$p = Start-Process -FilePath "$dir\Fighting.Service.exe" -WorkingDirectory $dir `
        -RedirectStandardOutput "$dir\_out.txt" -WindowStyle Minimized -PassThru
Start-Sleep -Seconds 3
if (Get-Process -Id $p.Id -ErrorAction SilentlyContinue) {
    Write-Host "        Processo iniciado PID $($p.Id). Aguardando porta 9308 pronta..."
    $fightPronto = Wait-TcpPort "127.0.0.1" 9308 30 "Fighting"
    if ($fightPronto) { Write-Host "        OK  Fighting pronto PID $($p.Id)" }
    else {
        Write-Host "        FALHOU: Fighting PID $($p.Id) nao abriu 9308 em 30s. Veja $dir\logs\Error.log"
    }
} else {
    Write-Host "        FALHOU - processo Fighting nao iniciou. Veja $dir\logs\Error.log"
}

# ---------- 4. Road (porta 8400) ----------
Write-Host " [4/6] Road / Game Server (porta 8400)..."
$dir = "$srv\road"
$p = Start-Process -FilePath "$dir\Road.Service.exe" -WorkingDirectory $dir `
        -RedirectStandardOutput "$dir\_out.txt" -WindowStyle Minimized -PassThru
Start-Sleep -Seconds 3
if (Get-Process -Id $p.Id -ErrorAction SilentlyContinue) {
    Write-Host "        Processo iniciado PID $($p.Id). Aguardando porta 8400 pronta (ate 60s)..."
    $roadPronto = Wait-TcpPort "127.0.0.1" 8400 60 "Road"
    if ($roadPronto) { Write-Host "        OK  Road pronto PID $($p.Id)" }
    else {
        Write-Host "        FALHOU: Road PID $($p.Id) nao abriu 8400 em 60s. Veja $dir\logs\Error.log"
    }
} else {
    Write-Host "        FALHOU - processo Road nao iniciou. Veja $dir\logs\Error.log"
}

# ---------- 5. IIS / Site (porta 80) ----------
Write-Host " [5/6] Site IIS (porta 80)..."
$iis = Get-Service -Name "W3SVC" -ErrorAction SilentlyContinue
if ($iis -and $iis.Status -ne "Running") {
    Write-Host "        W3SVC parado. Tentando iniciar..."
    Start-Service -Name "W3SVC" -ErrorAction SilentlyContinue
    Start-Sleep -Seconds 4
}
Start-Sleep -Seconds 2
$iisOk = Wait-HttpOk "http://127.0.0.1/" 20 "IIS"
if ($iisOk) {
    Write-Host "        OK  Site IIS responde HTTP 200."
} else {
    Write-Host "        Site nao respondeu. No Gerenciador do IIS,"
    Write-Host "        clique com o botao direito no site 'DDtank' > Iniciar."
}

# ---------- 6. Ponte WebSocket -> TCP (porta FIXA 8401, sem fallback) ----------
# Delegada a INICIAR-PONTE.ps1: la esta a logica de kill seguro, porta fixa,
# health completo (TCP 8400, Listen 8401, HTTP 200 /health, WS 101) e
# supervisao com limite. Nao duplicamos a logica aqui para evitar divergencia.
# A ponte so deve ser iniciada DEPOIS do Road (8400 pronto) e do IIS.
Write-Host " [6/6] Ponte WebSocket->TCP (porta FIXA 8401, sem fallback) via INICIAR-PONTE.ps1..."
$ponteExit = -1
if (Test-Path $PonteScript) {
    $psExe = (Get-Command pwsh -ErrorAction SilentlyContinue)
    if ($psExe) { $psExePath = $psExe.Source } else { $psExePath = "powershell.exe" }
    Write-Host "        Executando: $psExePath -NoProfile -ExecutionPolicy Bypass -File `"$PonteScript`""
    & $psExePath -NoProfile -ExecutionPolicy Bypass -File "$PonteScript"
    $ponteExit = $LASTEXITCODE
    if ($ponteExit -eq 0) {
        Write-Host "        OK  Ponte iniciada por INICIAR-PONTE.ps1 (exit 0)."
    } else {
        Write-Host "        FALHOU: INICIAR-PONTE.ps1 retornou exit $ponteExit. Veja o log acima e D:\Gunny92\tools\_proxy_err.log."
        Write-Host "        O jogo pode ficar em 99% / 'ket noi that bai' enquanto a ponte estiver fora."
    }
} else {
    Write-Host "        NAO ENCONTRADO: $PonteScript -- a ponte nao foi iniciada."
}

# ---------- 7. Voz (signaling porta 8787 via INICIAR-VOZ.ps1; WS/WSS via IIS ARR) ----------
# A voz e opcional e NAO pode derrubar o jogo/ponte: falha aqui e
# absorvida em try/catch e apenas registrada (nao-bloqueante). Nenhum
# processo e encerrado neste bloco.
Write-Host " [voz] Voz signaling (porta 8787) via INICIAR-VOZ.ps1 (nao-bloqueante)..."
if (Test-Path 'D:\Gunny92\tools\INICIAR-VOZ.ps1') {
    try {
        & 'D:\Gunny92\tools\INICIAR-VOZ.ps1'
        Write-Host "        OK  Voz inicializada (porta 8787) via INICIAR-VOZ.ps1."
    } catch {
        Write-Host " AVISO: voz falhou ($($_.Exception.Message)); jogo/ponte seguem (nao-bloqueante)."
        Append-Log 'D:\Gunny92\tools\_voz.log' "INICIAR-TUDO voz falhou (nao-bloqueante): $($_.Exception.Message)"
    }
} else {
    Write-Host " INICIAR-VOZ.ps1 nao encontrado; voz pulada (skip nao-bloqueante)."
}

# ---------- Validacao final ----------
Write-Host ""
Write-Host " ===================================================="
Write-Host "   VALIDACAO FINAL"
Write-Host " ===================================================="
$finalTcp8400 = Test-TcpPort "127.0.0.1" 8400
$finalListen = Get-NetTCPConnection -State Listen -ErrorAction SilentlyContinue | Where-Object { $_.LocalPort -eq 8401 }
$finalListenOk = [bool]$finalListen
$finalHttp = Test-HttpHealth 8401
$finalWs = Test-Ws101 8401
$centerOk = Test-TcpPort "127.0.0.1" 9302
$fightOk = Test-TcpPort "127.0.0.1" 9308
Write-Host "  Center 9302 TCP  : $centerOk"
Write-Host "  Fighting 9308 TCP: $fightOk"
Write-Host "  Road 8400 TCP    : $finalTcp8400"
Write-Host "  Ponte 8401 Listen: $finalListenOk"
Write-Host "  Ponte /health 200: $($finalHttp.Ok) -- $($finalHttp.Body)"
Write-Host "  Ponte WS 101     : $($finalWs.Ok) -- $($finalWs.Body)"
$tudoOk = ($centerOk -and $fightOk -and $finalTcp8400 -and $finalListenOk -and $finalHttp.Ok -and $finalWs.Ok)
if ($tudoOk) {
    Write-Host "  RESULTADO: TUDO OK (servidores + ponte saudaveis)."
} else {
    Write-Host "  RESULTADO: INCOMPLETO -- verifique os itens acima com 'nao' e os logs Error.log de cada servidor."
}

Write-Host ""
Write-Host " ===================================================="
Write-Host "   TUDO NO AR"
Write-Host " ===================================================="
Write-Host ""
Write-Host "  SITE (publico)"
Write-Host "    Inicio  : http://177.11.56.131/"
Write-Host "    Login   : http://177.11.56.131/login.php"
Write-Host "    Servidor: http://177.11.56.131/servers.php"
Write-Host "    Admin   : http://177.11.56.131/admin/login.php"
Write-Host "  SITE (local)"
Write-Host "    Inicio  : http://127.0.0.1/  (ou http://192.168.1.112/)"
Write-Host ""
Write-Host "  PORTAS"
Get-NetTCPConnection -State Listen -ErrorAction SilentlyContinue |
    Where-Object { $_.LocalPort -in @(80,8400,8401,9302,9308,2109,8787) } |
    Select-Object -ExpandProperty LocalPort | Sort-Object -Unique |
    ForEach-Object { Write-Host "    - $_" }
Write-Host ""
Write-Host "  PROCESSOS"
Get-Process -Name "Center.Service","Fighting.Service","Road.Service" -ErrorAction SilentlyContinue |
    Select-Object Name, Id |
    Format-Table -AutoSize | Out-String | Write-Host
Write-Host "  Banco : Db_Tank41_Gunny92 (sa / 123456)"
Write-Host "  Pasta : $srv"
Write-Host ""
