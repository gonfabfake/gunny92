$log = 'D:\Gunny92\tools\_fw_allow_dump.log'
"==== FW ALLOW DUMP $(Get-Date) ====" | Out-File $log -Encoding utf8

"==== regras de ENTRADA com Allow, perfil Any ou Public, portas de interesse ====" | Out-File $log -Append -Encoding utf8
$ports = 80,8400,8401,9302,9308,3389,8000,7680,1801,2103,2105,2107,1433,445,135
Get-NetFirewallRule -Direction Inbound -Action Allow -Enabled True -ErrorAction SilentlyContinue | ForEach-Object {
    $pf = $_ | Get-NetFirewallPortFilter
    $ok = $false
    if ($pf.LocalPort -ne 'Any' -and $pf.LocalPort) {
        foreach ($t in ($pf.LocalPort -split ',')) {
            $tt = $t.Trim()
            try { if ($ports -contains [int]$tt) { $ok = $true } } catch {}
        }
    }
    if ($ok) {
        $prog = ($_ | Get-NetFirewallApplicationFilter).Program
        [PSCustomObject]@{ Nome=$_.DisplayName; Port=$pf.LocalPort; Proto=$pf.Protocol; Profile=$_.Profile; Programa=$prog }
    }
} | Format-Table -AutoSize | Out-String | Out-File $log -Append -Encoding utf8

"==== regras Allow por PROGRAMA (game services / IncrediBuild / msmq / termservice) ====" | Out-File $log -Append -Encoding utf8
Get-NetFirewallRule -Direction Inbound -Action Allow -Enabled True -ErrorAction SilentlyContinue | ForEach-Object {
    $prog = ($_ | Get-NetFirewallApplicationFilter).Program
    if ($prog -match 'Road.Service|Center.Service|Fighting.Service|IncrediBuild|msmq|mqsvc|TermService|svchost|ManagerService') {
        $pf = $_ | Get-NetFirewallPortFilter
        [PSCustomObject]@{ Nome=$_.DisplayName; Enabled=$_.Enabled; Profile=$_.Profile; Port=$pf.LocalPort; Programa=$prog }
    }
} | Format-Table -AutoSize | Out-String | Out-File $log -Append -Encoding utf8

"==== perfil das NICs ====" | Out-File $log -Append -Encoding utf8
Get-NetConnectionProfile | Format-Table InterfaceAlias, NetworkCategory | Out-String | Out-File $log -Append -Encoding utf8

"==== fim ====" | Out-File $log -Append -Encoding utf8
