$log = 'D:\Gunny92\tools\_fix_public_access.log'
"==== $(Get-Date) ====" | Out-File $log -Encoding utf8
"whoami: $([Security.Principal.WindowsIdentity]::GetCurrent().Name)" | Out-File $log -Append -Encoding utf8
$isAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
"isAdmin: $isAdmin" | Out-File $log -Append -Encoding utf8

$appcmd = "$env:windir\system32\inetsrv\appcmd.exe"
"==== appcmd list site (antes) ====" | Out-File $log -Append -Encoding utf8
& $appcmd list site *>> $log

$siteName = 'DDtank'
$current = (& $appcmd list site "$siteName" 2>&1 | Out-String)
"site '$siteName' dump: $current" | Out-File $log -Append -Encoding utf8
if ($current -match '192\.168\.1\.112:80:') {
    "binding ja existe" | Out-File $log -Append -Encoding utf8
} else {
    "adicionando binding 192.168.1.112:80..." | Out-File $log -Append -Encoding utf8
    & $appcmd set site "$siteName" /+bindings.[protocol='http',bindingInformation='192.168.1.112:80:'] *>> $log
}

function Add-FwRule($name, $port) {
    netsh advfirewall firewall add rule name="$name" dir=in action=allow protocol=TCP localport=$port profile=any *>> $log
}
Add-FwRule 'DDTank - Site HTTP (80)' 80
Add-FwRule 'DDTank - Jogo TCP (8400)' 8400
Add-FwRule 'DDTank - Ponte WebSocket (8401)' 8401

"==== appcmd list site (depois) ====" | Out-File $log -Append -Encoding utf8
& $appcmd list site *>> $log
"==== fim ====" | Out-File $log -Append -Encoding utf8
