$log = 'D:\Gunny92\tools\_autostart.log'
"==== AUTOSTART $(Get-Date) ====" | Out-File $log -Encoding utf8
$taskName = 'Gunny92 - Iniciar Servidor'

$action = New-ScheduledTaskAction -Execute 'powershell.exe' -Argument '-NoProfile -ExecutionPolicy Bypass -File "D:\Gunny92\INICIAR-TUDO.ps1"'
$trigger = New-ScheduledTaskTrigger -AtStartup
$principal = New-ScheduledTaskPrincipal -UserId 'SYSTEM' -LogonType ServiceAccount -RunLevel Highest
$settings = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -StartWhenAvailable -ExecutionTimeLimit ([TimeSpan]::Zero) -MultipleInstances IgnoreNew

if (Get-ScheduledTask -TaskName $taskName -ErrorAction SilentlyContinue) {
    Unregister-ScheduledTask -TaskName $taskName -Confirm:$false
    "tarefa anterior removida" | Out-File $log -Append -Encoding utf8
}
Register-ScheduledTask -TaskName $taskName -Action $action -Trigger $trigger -Principal $principal -Settings $settings -Description 'Inicia SQL Server, Center, Fight, Road, IIS, a ponte WebSocket e a sinalizacao de voz (porta 8787) do DDTank Gunny92 no boot.' | Out-Null
$t = Get-ScheduledTask -TaskName $taskName
"tarefa registrada: $($t.TaskName) | estado=$($t.State) | principal=$($t.Principal.UserId)" | Out-File $log -Append -Encoding utf8
Get-ScheduledTask -TaskName $taskName | Format-List TaskName, State, Description | Out-String | Out-File $log -Append -Encoding utf8
"==== fim ====" | Out-File $log -Append -Encoding utf8
