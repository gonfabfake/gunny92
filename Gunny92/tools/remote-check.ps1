$log = 'D:\Gunny92\tools\_remote_check.log'
"==== VERIFICA REMOTO $(Get-Date) ====" | Out-File $log -Encoding utf8

$dir = 'C:\inetpub\logs\LogFiles\W3SVC1'
$files = Get-ChildItem $dir -Filter 'u_ex*.log' -ErrorAction SilentlyContinue | Sort-Object Name -Descending | Select-Object -First 7
"arquivos analisados:" | Out-File $log -Append -Encoding utf8
$files | ForEach-Object { "  $($_.Name) ($([math]::Round($_.Length/1KB)) KB)" | Out-File $log -Append -Encoding utf8 }

foreach ($f in $files) {
    "===== $($f.Name) =====" | Out-File $log -Append -Encoding utf8
    $ips = @{}
    Get-Content $f.FullName | ForEach-Object {
        if ($_ -match '^(\d{4}-\d{2}-\d{2}) (\d{2}:\d{2}:\d{2}) \S+ (\S+) (\S+) (\S*) (\d+) (\S+|-) ([\d\.:]+|::1) ') {
            $ip = $Matches[8]
            if (-not $ips.ContainsKey($ip)) { $ips[$ip] = 0 }
            $ips[$ip]++
        }
    }
    "IPs unicos: $($ips.Count)" | Out-File $log -Append -Encoding utf8
    $ips.GetEnumerator() | Sort-Object Value -Descending | ForEach-Object {
        $classe = if ($_.Key -in @('127.0.0.1','::1','192.168.1.112','177.11.56.131')) { 'local/hairpin' }
                  elseif ($_.Key -match '^192\.168\.' -or $_.Key -match '^25\.' -or $_.Key -match '^100\.') { 'LAN/VPN' }
                  else { 'EXTERNO' }
        "{0,-20} {1,6}  {2}" -f $_.Key, $_.Value, $classe | Out-File $log -Append -Encoding utf8
    }
    "" | Out-File $log -Append -Encoding utf8
}

"==== conexoes ESTABLISHED agora (80/8400/8401) ====" | Out-File $log -Append -Encoding utf8
Get-NetTCPConnection -State Established -ErrorAction SilentlyContinue | Where-Object { $_.LocalPort -in 80,8400,8401 } | Select-Object LocalAddress, LocalPort, RemoteAddress, RemotePort | Format-Table -AutoSize | Out-String | Out-File $log -Append -Encoding utf8

"==== top 15 paths dos EXTERNOS (7 dias) ====" | Out-File $log -Append -Encoding utf8
$paths = @{}
foreach ($f in $files) {
    Get-Content $f.FullName | ForEach-Object {
        if ($_ -match '^(\d{4}-\d{2}-\d{2}) (\d{2}:\d{2}:\d{2}) \S+ \S+ (\S+) \S* (\d+) \S+ ([\d\.:]+|::1) ') {
            $ip = $Matches[5]; $path = $Matches[3]
            if ($ip -notin @('127.0.0.1','::1','192.168.1.112','177.11.56.131') -and $ip -notmatch '^192\.168\.' -and $ip -notmatch '^25\.' -and $ip -notmatch '^100\.') {
                if (-not $paths.ContainsKey($path)) { $paths[$path] = 0 }
                $paths[$path]++
            }
        }
    }
}
$paths.GetEnumerator() | Sort-Object Value -Descending | Select-Object -First 15 | ForEach-Object { "{0,6}  {1}" -f $_.Value, $_.Key | Out-File $log -Append -Encoding utf8 }

"==== erros 4xx/5xx dos EXTERNOS (7 dias) ====" | Out-File $log -Append -Encoding utf8
foreach ($f in $files) {
    Get-Content $f.FullName | ForEach-Object {
        if ($_ -match '^(\d{4}-\d{2}-\d{2}) (\d{2}:\d{2}:\d{2}) \S+ \S+ \S+ \S* \d+ \S+ ([\d\.:]+|::1) .* (4\d\d|5\d\d) ') {
            $ip = $Matches[3]; $status = $Matches[4]
            if ($ip -notin @('127.0.0.1','::1','192.168.1.112','177.11.56.131') -and $ip -notmatch '^192\.168\.') {
                "$($Matches[1]) $($Matches[2])  $ip  HTTP $status  $_" | Out-File $log -Append -Encoding utf8
            }
        }
    }
}
"==== fim ====" | Out-File $log -Append -Encoding utf8
