$log = 'D:\Gunny92\tools\_iis_check.log'
"==== IIS CHECK $(Get-Date) ====" | Out-File $log -Encoding utf8
"isAdmin: $(([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator))" | Out-File $log -Append -Encoding utf8

$appcmd = "$env:windir\system32\inetsrv\appcmd.exe"

"==== appcmd list site ====" | Out-File $log -Append -Encoding utf8
$out = cmd /c "`"$appcmd`" list site 2>&1"
$out | Out-File $log -Append -Encoding utf8

"==== appcmd list site DDtank /config (bindings completos) ====" | Out-File $log -Append -Encoding utf8
$out = cmd /c "`"$appcmd`" list site DDtank /config 2>&1"
$out | Out-File $log -Append -Encoding utf8

"==== appcmd list vdir ====" | Out-File $log -Append -Encoding utf8
$out = cmd /c "`"$appcmd`" list vdir 2>&1"
$out | Out-File $log -Append -Encoding utf8

"==== appcmd list app ====" | Out-File $log -Append -Encoding utf8
$out = cmd /c "`"$appcmd`" list app 2>&1"
$out | Out-File $log -Append -Encoding utf8

"==== servico W3SVC ====" | Out-File $log -Append -Encoding utf8
Get-Service W3SVC | Format-List Name, Status, StartType | Out-String | Out-File $log -Append -Encoding utf8

"==== regras de firewall DDTank ====" | Out-File $log -Append -Encoding utf8
Get-NetFirewallRule -DisplayName 'DDTank*' -ErrorAction SilentlyContinue | ForEach-Object {
    $p = $_ | Get-NetFirewallPortFilter
    [PSCustomObject]@{ Nome=$_.DisplayName; Enabled=$_.Enabled; Dir=$_.Direction; Action=$_.Action; Port=$p.LocalPort; Proto=$p.Protocol; Profile=$_.Profile }
} | Format-Table -AutoSize | Out-String | Out-File $log -Append -Encoding utf8

"==== ultimas linhas do log do site (erros 4xx/5xx de hoje) ====" | Out-File $log -Append -Encoding utf8
$today = (Get-Date).ToString('yyMMdd')
Get-ChildItem 'C:\inetpub\logs\LogFiles\W3SVC1' -Filter "u_ex$today.log" -ErrorAction SilentlyContinue | ForEach-Object {
    Get-Content $_.FullName | Select-String -Pattern ' (404|403|500|503|502) ' | Select-Object -Last 15
} | Out-String | Out-File $log -Append -Encoding utf8

"==== ultimas 10 linhas do log do site ====" | Out-File $log -Append -Encoding utf8
Get-ChildItem 'C:\inetpub\logs\LogFiles\W3SVC1' -Filter "u_ex$today.log" -ErrorAction SilentlyContinue | ForEach-Object { Get-Content $_.FullName | Select-Object -Last 10 } | Out-String | Out-File $log -Append -Encoding utf8

"==== fim ====" | Out-File $log -Append -Encoding utf8
