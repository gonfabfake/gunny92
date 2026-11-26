$log = 'D:\Gunny92\tools\_fix_public_access3.log'
"==== $(Get-Date) ====" | Out-File $log -Encoding utf8
$appcmd = "$env:windir\system32\inetsrv\appcmd.exe"
$siteName = 'DDtank'
"isAdmin: $(([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator))" | Out-File $log -Append -Encoding utf8

"==== bindings antes ====" | Out-File $log -Append -Encoding utf8
$out = cmd /c "`"$appcmd`" list site $siteName 2>&1"
$out | Out-File $log -Append -Encoding utf8

"==== tentando adicionar 192.168.1.112:80 ====" | Out-File $log -Append -Encoding utf8
$out = cmd /c "`"$appcmd`" set site $siteName /+bindings.[protocol='http',bindingInformation='192.168.1.112:80:'] 2>&1"
$out | Out-File $log -Append -Encoding utf8

"==== bindings depois ====" | Out-File $log -Append -Encoding utf8
$out = cmd /c "`"$appcmd`" list site $siteName 2>&1"
$out | Out-File $log -Append -Encoding utf8
"==== fim ====" | Out-File $log -Append -Encoding utf8
