$log = 'D:\Gunny92\tools\_deploy_spectate.log'
"==== DEPLOY SPECTATE $(Get-Date) ====" | Out-File $log -Encoding utf8
$ErrorActionPreference = 'Continue'

function Log($msg) { $msg | Out-File $log -Append -Encoding utf8; Write-Host $msg }

"isAdmin: $(([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator))" | Out-File $log -Append -Encoding utf8

# 1. Parar processos do jogo + ponte WS
Get-Process -Name Center.Service,Fighting.Service,Road.Service -ErrorAction SilentlyContinue | ForEach-Object {
    Log "parando $($_.Name) (PID $($_.Id))"
    Stop-Process -Id $_.Id -Force -ErrorAction SilentlyContinue
}
Get-CimInstance Win32_Process -Filter "Name='node.exe'" -ErrorAction SilentlyContinue |
    Where-Object { $_.CommandLine -like '*socket-proxy.js*' } |
    ForEach-Object { Log "parando socket-proxy (PID $($_.ProcessId))"; Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }

# Aguardar ate liberar os handles dos DLLs (mesmo criterio do INICIAR-TUDO)
$waited = 0
while ($waited -lt 15) {
    $busy = $false
    foreach ($dll in @('D:\Gunny92\Server\road\Game.Logic.dll','D:\Gunny92\Server\road\Game.Server.dll','D:\Gunny92\Server\road\Road.Service.exe','D:\Gunny92\Server\fight\Game.Logic.dll','D:\Gunny92\Server\fight\Game.Server.dll','D:\Gunny92\Server\fight\Fighting.Service.exe')) {
        try { [System.IO.File]::Open($dll,'Open','ReadWrite','None').Close() } catch { $busy = $true }
    }
    if (-not $busy) { break }
    Start-Sleep -Seconds 1
    $waited++
}
Start-Sleep -Seconds 2

# 2. Deploy
$pairs = @(
    @('D:\Gunny92\gameSrc\Game.Logic\bin\Release\Game.Logic.dll',  'D:\Gunny92\Server\road\Game.Logic.dll'),
    @('D:\Gunny92\gameSrc\Game.Server\bin\Release\Game.Server.dll','D:\Gunny92\Server\road\Game.Server.dll'),
    @('D:\Gunny92\gameSrc\Road.Service\bin\Release\Road.Service.exe','D:\Gunny92\Server\road\Road.Service.exe'),
    @('D:\Gunny92\gameSrc\Game.Logic\bin\Release\Game.Logic.dll',  'D:\Gunny92\Server\fight\Game.Logic.dll'),
    @('D:\Gunny92\gameSrc\Game.Server\bin\Release\Game.Server.dll','D:\Gunny92\Server\fight\Game.Server.dll'),
    @('D:\Gunny92\gameSrc\Fighting.Service\bin\Release\Fighting.Service.exe','D:\Gunny92\Server\fight\Fighting.Service.exe')
)
foreach ($p in $pairs) {
    try {
        Copy-Item $p[0] $p[1] -Force
        $src = Get-Item $p[0]; $dst = Get-Item $p[1]
        Log ("copiado {0} -> {1} ({2} bytes, {3})" -f $src.Name, $p[1], $dst.Length, $dst.LastWriteTime)
    } catch {
        Log ("FALHA ao copiar {0}: {1}" -f $p[0], $_.Exception.Message)
    }
}

# 3. Backup dos antigos (ja feito manualmente em D:\Gunny92\_backup_dlls_20261102)

# 4. Subir tudo de novo (SQL + Center + Fight + Road + IIS + ponte)
& 'D:\Gunny92\INICIAR-TUDO.ps1' *>> $log

"==== fim $(Get-Date) ====" | Out-File $log -Append -Encoding utf8
