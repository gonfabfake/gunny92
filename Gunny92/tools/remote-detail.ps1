$log = 'D:\Gunny92\tools\_remote_detail.log'
"==== DETALHE EXTERNO $(Get-Date) ====" | Out-File $log -Encoding utf8
$today = 'C:\inetpub\logs\LogFiles\W3SVC1\u_ex261102.log'
if (Test-Path $today) {
    "===== linhas com 192.178.7.201 =====" | Out-File $log -Append -Encoding utf8
    Select-String -Path $today -Pattern '192\.178\.7\.201' | ForEach-Object { $_.Line } | Out-File $log -Append -Encoding utf8
    "===== linhas com 179.131.145.162 =====" | Out-File $log -Append -Encoding utf8
    Select-String -Path $today -Pattern '179\.131\.145\.162' | ForEach-Object { $_.Line } | Out-File $log -Append -Encoding utf8
    "===== linhas com 66.249.71.197 =====" | Out-File $log -Append -Encoding utf8
    Select-String -Path $today -Pattern '66\.249\.71\.197' | ForEach-Object { $_.Line } | Out-File $log -Append -Encoding utf8
} else { "arquivo de hoje nao encontrado" | Out-File $log -Append -Encoding utf8 }
"==== Road: conexoes bytes>0 (clientes reais) em _out.txt ====" | Out-File $log -Append -Encoding utf8
$f = 'D:\Gunny92\Server\road\_out.txt'
$lines = Select-String -Path $f -Pattern 'Incoming connection from' | ForEach-Object { $_.Line }
$lines | Out-File $log -Append -Encoding utf8
"==== fim ====" | Out-File $log -Append -Encoding utf8
