$log = 'D:\Gunny92\tools\_deploy_spectate2.log'
"==== DEPLOY SPECTATE 2 $(Get-Date) ====" | Out-File $log -Encoding utf8

Get-Process -Name Center.Service,Fighting.Service,Road.Service -ErrorAction SilentlyContinue | ForEach-Object {
    "parando $($_.Name) (PID $($_.Id))" | Out-File $log -Append -Encoding utf8
    Stop-Process -Id $_.Id -Force -ErrorAction SilentlyContinue
}
Get-CimInstance Win32_Process -Filter "Name='node.exe'" -ErrorAction SilentlyContinue |
    Where-Object { $_.CommandLine -like '*socket-proxy.js*' } |
    ForEach-Object { "parando socket-proxy (PID $($_.ProcessId))" | Out-File $log -Append -Encoding utf8; Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }

$waited = 0
while ($waited -lt 15) {
    $busy = $false
    foreach ($dll in @('D:\Gunny92\Server\road\Game.Logic.dll','D:\Gunny92\Server\fight\Game.Logic.dll')) {
        try { [System.IO.File]::Open($dll,'Open','ReadWrite','None').Close() } catch { $busy = $true }
    }
    if (-not $busy) { break }
    Start-Sleep -Seconds 1
    $waited++
}
Start-Sleep -Seconds 2

Copy-Item 'D:\Gunny92\gameSrc\Game.Logic\bin\Release\Game.Logic.dll' 'D:\Gunny92\Server\road\Game.Logic.dll' -Force
Copy-Item 'D:\Gunny92\gameSrc\Game.Logic\bin\Release\Game.Logic.dll' 'D:\Gunny92\Server\fight\Game.Logic.dll' -Force
"copiado:" | Out-File $log -Append -Encoding utf8
Get-Item 'D:\Gunny92\Server\road\Game.Logic.dll','D:\Gunny92\Server\fight\Game.Logic.dll' | Select-Object FullName, Length, LastWriteTime | Format-Table -AutoSize | Out-String | Out-File $log -Append -Encoding utf8

& 'D:\Gunny92\INICIAR-TUDO.ps1' *>> $log
"==== fim $(Get-Date) ====" | Out-File $log -Append -Encoding utf8
