# ============================================================
#  DDTank Gunny92 - Liberar acesso publico/LAN
#  Rode como ADMINISTRADOR (clique direito > Executar como administrador)
#
#  O que este script faz:
#   1. Mostra os sites e bindings atuais do IIS
#   2. Adiciona o binding 192.168.1.112:80 no site 'DDtank'
#      (mantem o 127.0.0.1:80 existente; nao remove nada)
#   3. Abre no Firewall do Windows as portas TCP de ENTRADA:
#      80 (site), 8400 (jogo), 8401 (ponte WebSocket->TCP)
#   4. Testa se o site responde pelo IP local 192.168.1.112
#
#  Nao mexe em: 443, 9302, 9308, 2109 (uso interno servidor-servidor)
# ============================================================

$ErrorActionPreference = 'Continue'
$appcmd = "$env:windir\system32\inetsrv\appcmd.exe"
$siteName = 'DDtank'

Write-Host ""
Write-Host "=== Sites e bindings ANTES ==="
& $appcmd list site
Write-Host ""

# ---------- 1. Binding 192.168.1.112:80 no site ----------
$current = (& $appcmd list site "$siteName" 2>&1 | Out-String)
if ($current -match '192\.168\.1\.112:80:') {
    Write-Host "[IIS] Binding 192.168.1.112:80 ja existe em '$siteName'."
} else {
    Write-Host "[IIS] Adicionando binding 192.168.1.112:80 em '$siteName'..."
    & $appcmd set site "$siteName" /+bindings.[protocol='http',bindingInformation='192.168.1.112:80:']
}
Write-Host ""

# ---------- 2. Firewall: entrada TCP 80 / 8400 / 8401 ----------
function Add-FwRule($name, $port) {
    $existing = netsh advfirewall firewall show rule name="$name" 2>&1 | Out-String
    if ($existing -match 'Regras? (encontradas|correspondentes)' -or $existing -match 'Rules? (matched|found)') {
        Write-Host "[FW] Regra '$name' ja existe."
    } else {
        netsh advfirewall firewall add rule name="$name" dir=in action=allow protocol=TCP localport=$port profile=any | Out-Null
        Write-Host "[FW] Regra '$name' criada (TCP $port, entrada, todos os perfis)."
    }
}
Add-FwRule 'DDTank - Site HTTP (80)' 80
Add-FwRule 'DDTank - Jogo TCP (8400)' 8400
Add-FwRule 'DDTank - Ponte WebSocket (8401)' 8401
Write-Host ""

Write-Host "=== Sites e bindings DEPOIS ==="
& $appcmd list site
Write-Host ""

# ---------- 3. Teste local pelo IP LAN ----------
try {
    $r = Invoke-WebRequest 'http://192.168.1.112/' -UseBasicParsing -TimeoutSec 10
    Write-Host "[OK] http://192.168.1.112/ -> HTTP $($r.StatusCode)"
} catch {
    Write-Host "[FALHA] http://192.168.1.112/ -> $($_.Exception.Message)"
}

Write-Host ""
Write-Host "LEMBRETE (roteador): encaminhar TCP 80, 8400 e 8401 para 192.168.1.112"
Write-Host ""
