$log = 'D:\Gunny92\tools\_fw_dedupe.log'
"==== $(Get-Date) dedupe firewall DDTank ====" | Out-File $log -Encoding utf8
$rules = Get-NetFirewallRule -DisplayName 'DDTank - Site HTTP (80)','DDTank - Jogo TCP (8400)','DDTank - Ponte WebSocket (8401)' -ErrorAction SilentlyContinue
foreach ($name in 'DDTank - Site HTTP (80)','DDTank - Jogo TCP (8400)','DDTank - Ponte WebSocket (8401)') {
    $group = @($rules | Where-Object { $_.DisplayName -eq $name })
    "$name : $($group.Count) copia(s)" | Out-File $log -Append -Encoding utf8
    if ($group.Count -gt 1) {
        # mantem a primeira, remove as demais
        $group | Select-Object -Skip 1 | ForEach-Object { Remove-NetFirewallRule -Name $_.Name -Confirm:$false }
        "  removidas $($group.Count - 1) duplicata(s)" | Out-File $log -Append -Encoding utf8
    }
}
"==== depois ====" | Out-File $log -Append -Encoding utf8
Get-NetFirewallRule -DisplayName 'DDTank*' | ForEach-Object { $p = $_ | Get-NetFirewallPortFilter; [PSCustomObject]@{ Nome=$_.DisplayName; Enabled=$_.Enabled; Port=$p.LocalPort; Profile=$_.Profile } } | Format-Table -AutoSize | Out-String | Out-File $log -Append -Encoding utf8
"==== fim ====" | Out-File $log -Append -Encoding utf8
