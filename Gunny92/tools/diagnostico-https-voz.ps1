# Diagnóstico de leitura apenas. Não altera bindings, certificados, firewall ou serviços.
$ErrorActionPreference = 'Stop'
$identity = [Security.Principal.WindowsIdentity]::GetCurrent()
$principal = [Security.Principal.WindowsPrincipal]::new($identity)
if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Write-Error 'Abra o PowerShell como Administrador para consultar IIS e firewall.'
    exit 1
}
Import-Module WebAdministration
Write-Output '=== Sites e bindings IIS ==='
Get-Website | ForEach-Object {
    $site = $_
    [pscustomobject]@{ Nome = $site.Name; Estado = $site.State; Caminho = $site.PhysicalPath }
    Get-WebBinding -Name $site.Name | Select-Object protocol, bindingInformation, sslFlags
} | Format-List
Write-Output '=== Certificados locais (sem chaves privadas) ==='
Get-ChildItem Cert:\LocalMachine\My | ForEach-Object {
    $san = ($_.Extensions | Where-Object { $_.Oid.Value -eq '2.5.29.17' } | ForEach-Object { $_.Format($true) }) -join '; '
    [pscustomobject]@{ Assunto = $_.Subject; Expira = $_.NotAfter; TemChave = $_.HasPrivateKey; SAN = $san }
} | Format-List
Write-Output '=== Processos escutando portas relevantes ==='
Get-NetTCPConnection -State Listen -LocalPort 80,443,8400,8401,8787 -ErrorAction SilentlyContinue |
    Select-Object LocalAddress, LocalPort, OwningProcess | Format-Table -AutoSize
Write-Output '=== Avisos ==='
Write-Output 'Confirme o encaminhamento externo das portas 80/443 e use certificado confiável com SAN de IP para 177.11.56.131.'
Write-Output 'O jogo atual também precisa de WSS; não troque WS por WSS sem um proxy TLS configurado.'
