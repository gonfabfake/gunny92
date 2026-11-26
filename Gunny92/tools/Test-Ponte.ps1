# ============================================================
#  Test-Ponte.ps1 -- Diagnostico da ponte SEM abrir o jogo
#  Uso: powershell -NoProfile -ExecutionPolicy Bypass -File D:\Gunny92\tools\Test-Ponte.ps1
#  Faz os 4 testes: TCP 8400, TCP Listen 8401, HTTP 200 /health v3 JSON, WS 101.
#  Nao abre navegador, nao abre Ruffle, nao abre jogo. So diagnostico.
#  Saida: exit 0 = tudo OK; exit 1 = alguma falha; exit 2 = uso/opcoes invalidas.
# ============================================================

param(
    [int]$PontePort = 8401,
    [string]$TargetHost = "127.0.0.1",
    [int]$TargetPort = 8400,
    [string]$HealthPath = "/health",
    [string]$OutLog = "D:\Gunny92\tools\_proxy_out.log",
    [string]$ErrLog = "D:\Gunny92\tools\_proxy_err.log"
)

$ErrorActionPreference = "Continue"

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
function Test-HttpHealth([int]$porta) {
    try {
        $url = "http://127.0.0.1:$porta$HealthPath"
        $r = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 5 -ErrorAction Stop
        $body = [string]$r.Content
        $ok = $false
        $detail = ""
        if ($r.StatusCode -eq 200 -and $r.Headers['Content-Type'] -match '^application/json(?:\s*;|\s*$)') {
            try {
                $health = $body | ConvertFrom-Json -ErrorAction Stop
                $ok = ($health.status -ceq 'ok' -and
                    ($health.pid -is [int] -or $health.pid -is [long]) -and $health.pid -gt 0 -and
                    $health.listen -is [string] -and $health.listen -like "*:$porta" -and
                    $health.target -is [string] -and $health.target -ceq "${TargetHost}:$TargetPort".ToLowerInvariant() -and
                    $null -ne $health.limits -and
                    ($health.limits.maxConnections -is [int] -or $health.limits.maxConnections -is [long]) -and $health.limits.maxConnections -gt 0 -and
                    $null -ne $health.stats -and
                    ($health.stats.activeConnections -is [int] -or $health.stats.activeConnections -is [long]) -and $health.stats.activeConnections -ge 0 -and
                    (-not $listenOk -or @($listen | Where-Object { $_.OwningProcess -eq $health.pid }).Count -gt 0))
                if (-not $ok) { $detail = ' (JSON sem assinatura v3 valida)' }
            } catch { $detail = ' (JSON invalido)' }
        } elseif ($body -like '*socket-proxy*') { $detail = ' (health legado em texto; exige JSON v3)' }
        else { $detail = ' (esperado HTTP 200 application/json v3)' }
        return @{ Ok = $ok; Body = "HTTP $($r.StatusCode) `"$url`": $body$detail"; Url = $url }
    } catch { return @{ Ok = $false; Body = "HTTP falha em /health: $($_.Exception.Message)"; Url = "http://127.0.0.1:$porta$HealthPath" } }
}
function Test-Ws101([int]$porta) {
    $msg = ""; $ok = $false
    for ($t = 1; $t -le 2; $t++) {
        $ws = $null; $cts = $null
        try {
            $ws = New-Object System.Net.WebSockets.ClientWebSocket
            $cts = New-Object System.Threading.CancellationTokenSource
            $cts.CancelAfter(5000)
            $uri = "ws://127.0.0.1:$porta/?host=$TargetHost&port=$TargetPort"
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
Write-Host "   Diagnostico da ponte (SEM abrir o jogo)"
Write-Host "   Ponte: ws://127.0.0.1:$PontePort -> tcp://$TargetHost`:$TargetPort"
Write-Host "   Health: $HealthPath"
Write-Host " ===================================================="
Write-Host ""

# ---------- 1. TCP 8400 (Road) ----------
$tcp8400 = Test-TcpPort $TargetHost $TargetPort
Write-Host " [1/4] TCP $TargetPort (Road) -- ${TargetHost}:$TargetPort"
if ($tcp8400) { Write-Host "       OK  Porta TCP $TargetPort responde." }
else { Write-Host "       FALHOU: Porta TCP $TargetPort NAO responde. Road fora do ar? Rode INICIAR-TUDO.ps1." }
Write-Host ""

# ---------- 2. TCP Listen 8401 ----------
$listen = Get-NetTCPConnection -State Listen -ErrorAction SilentlyContinue | Where-Object { $_.LocalPort -eq $PontePort }
$listenOk = [bool]$listen
Write-Host " [2/4] TCP Listen $PontePort (ponte escutando)"
if ($listenOk) {
    $pidDono = $listen[0].OwningProcess
    Write-Host "       OK  Porta $PontePort em Listen (PID $pidDono)."
    # Identifica se e ponte ou alheio
    $info = $null
    try { $info = Get-CimInstance Win32_Process -Filter "ProcessId=$pidDono" -ErrorAction SilentlyContinue } catch {}
    if ($info) {
        $cmd = [string]$info.CommandLine
        $exe = [string]$info.ExecutablePath
        if ($cmd -like "*socket-proxy.js*") { Write-Host "       Dono confirmado como ponte: $exe $cmd" }
        elseif (-not $cmd) { if (-not $exe) { $exe = "(nao legivel sem elevacao)" }; Write-Host "       ATENCAO: nao foi possivel confirmar o dono (CommandLine vazio/ilegivel - outra sessao? Rode como administrador para confirmar)."; Write-Host "       Executavel: $exe" }
        else { Write-Host "       ATENCAO: dono NAO e socket-proxy.js (processo alheio): $exe"; Write-Host "       CommandLine: $cmd" }
    } else {
        try { $gp = Get-Process -Id $pidDono -ErrorAction Stop; Write-Host "       Processo: $($gp.ProcessName).exe (PID $pidDono)" } catch { Write-Host "       (nao consegui ler o processo dono)" }
    }
} else {
    Write-Host "       FALHOU: Nenhum processo em Listen na porta $PontePort. Ponte nao esta rodando."
}
Write-Host ""

# ---------- 3. HTTP 200 /health ----------
$http = Test-HttpHealth $PontePort
Write-Host " [3/4] HTTP 200 GET $HealthPath"
Write-Host "       $($http.Body)"
if ($http.Ok) { Write-Host "       OK  HTTP 200 com JSON /health v3 valido." }
else { Write-Host "       FALHOU: /health nao retornou JSON v3 valido." }
Write-Host ""

# ---------- 4. WS 101 ----------
$ws = Test-Ws101 $PontePort
Write-Host " [4/4] WebSocket 101 ws://127.0.0.1:$PontePort/?host=$TargetHost&port=$TargetPort"
Write-Host "       $($ws.Body)"
if ($ws.Ok) { Write-Host "       OK  WS handshake 101 Open." }
else { Write-Host "       FALHOU: WS handshake nao completou (pode ser Road fora do ar ou ponte nao rodando)." }
Write-Host ""

# ---------- Extra: multiplas instancias + logs ----------
Write-Host " ----------------------------------------------------"
$pidsPonte = @()
try { $pidsPonte += Get-CimInstance Win32_Process -Filter "Name='node.exe'" -ErrorAction SilentlyContinue | Where-Object { $_.CommandLine -like "*socket-proxy.js*" } | ForEach-Object { $_.ProcessId } } catch {}
$pidsPonte = @($pidsPonte | Where-Object { $_ } | Sort-Object -Unique)
Write-Host " PIDs da ponte (socket-proxy.js): $($pidsPonte -join ', ')"
if ($pidsPonte.Count -eq 0) { Write-Host "   Nenhuma instancia encontrada." }
elseif ($pidsPonte.Count -eq 1) { Write-Host "   OK  Uma unica instancia (ideal)." }
else { Write-Host "   ATENCAO: multiplas instancias ($($pidsPonte.Count)). Rode INICIAR-PONTE.ps1 para normalizar." }
Write-Host ""
if (Test-Path $OutLog) { Write-Host " Ultimas linhas de $OutLog :"; Get-Content $OutLog -Tail 5 -ErrorAction SilentlyContinue | ForEach-Object { Write-Host "   $_" }; Write-Host "" }
else { Write-Host " Log nao encontrado: $OutLog" }
if (Test-Path $ErrLog) { Write-Host " Ultimas linhas de $ErrLog :"; Get-Content $ErrLog -Tail 5 -ErrorAction SilentlyContinue | ForEach-Object { Write-Host "   $_" }; Write-Host "" }
else { Write-Host " Log nao encontrado: $ErrLog" }

Write-Host " ----------------------------------------------------"
$tudoOk = ($tcp8400 -and $listenOk -and $http.Ok -and $ws.Ok)
if ($tudoOk) {
    Write-Host " RESULTADO: OK -- ponte saudavel (TCP + Listen + HTTP + WS)."
    Write-Host " ===================================================="
    Write-Host ""
    exit 0
} else {
    Write-Host " RESULTADO: FALHA -- veja os itens acima com 'FALHOU'."
    Write-Host "   Acoes: 1) Rode INICIAR-TUDO.ps1 (ordem SQL > Center > Fighting > Road > IIS > Ponte);"
    Write-Host "          2) Se 8401 ocupada por processo alheio, libere manualmente (sem matar Node alheio);"
    Write-Host "          3) Se Road 8400 nao responde, verifique D:\Gunny92\Server\road\logs\Error.log."
    Write-Host " ===================================================="
    Write-Host ""
    exit 1
}
