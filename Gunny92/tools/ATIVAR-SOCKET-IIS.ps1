# Ativa a regra WebSocket existente no IIS. Execute manualmente como administrador.
# Nao instala componentes nem altera bindings, certificados ou firewall.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$Config = 'D:\site 2.0\Web.config'
$AppCmd = Join-Path $env:windir 'System32\inetsrv\appcmd.exe'
$Backup = $null
$WebWriteAttempted = $false
$ProxyWriteAttempted = $false
$OriginalProxyEnabled = $null

function Format-SafeAppCmdError {
    param([string[]] $Lines)
    # Apenas vocabulario diagnostico conhecido: jamais repassar valores, caminhos,
    # argumentos ou trechos da configuracao vindos do stderr do executavel.
    $allowed = @{}
    foreach ($word in @(
        'ERROR', 'message', 'cannot', 'find', 'requested', 'collection', 'element',
        'unrecognized', 'attribute', 'section', 'module', 'not', 'found', 'invalid',
        'configuration', 'file', 'locked', 'access', 'denied', 'permission', 'failed',
        'to', 'read', 'write', 'the', 'parameter', 'does', 'exist', 'specified',
        'value', 'is', 'already', 'installed', 'missing', 'required', 'unable',
        'erro', 'mensagem', 'nao', 'foi', 'encontrado', 'secao', 'modulo',
        'configuracao', 'acesso', 'negado', 'invalido', 'arquivo', 'permissao'
    )) { $allowed[$word.ToLowerInvariant()] = $true }
    $safeLines = @(
        foreach ($line in ($Lines | Select-Object -First 3)) {
            $words = @([regex]::Matches($line, '[\p{L}\p{N}_./:=@\\-]+') | ForEach-Object {
                $word = $_.Value
                if ($allowed.ContainsKey($word.ToLowerInvariant())) { $word } else { '[redigido]' }
            } | Select-Object -First 40)
            if ($words.Count -gt 0) { $words -join ' ' }
        }
    )
    if ($safeLines.Count -eq 0) { return 'stderr sem diagnostico seguro' }
    return ($safeLines -join '; ')
}

function Invoke-AppCmd {
    param([string[]] $Arguments)
    # Nao imprimir a configuracao completa (ela pode conter dados sensiveis).
    # No Windows PowerShell 5.1, stderr de executavel nativo com 2>&1 pode
    # virar ErrorRecord; nao deixe isso esconder o exit code real do appcmd.
    $previousErrorAction = $ErrorActionPreference
    try {
        $ErrorActionPreference = 'Continue'
        $output = & $AppCmd @Arguments 2>&1
        $exitCode = $LASTEXITCODE
    } finally {
        $ErrorActionPreference = $previousErrorAction
    }
    if ($exitCode -ne 0) {
        # Nunca exibir stdout (especialmente list config), nem argumentos.
        $stderr = @($output | Where-Object { $_ -is [System.Management.Automation.ErrorRecord] } | ForEach-Object { $_.Exception.Message })
        throw ('appcmd falhou (exit code {0}): {1}' -f $exitCode, (Format-SafeAppCmdError -Lines $stderr))
    }
    return @($output | Where-Object { $_ -isnot [System.Management.Automation.ErrorRecord] } | ForEach-Object { [string]$_ })
}

function Get-ProxyEnabled {
    $value = @(Invoke-AppCmd -Arguments @('list', 'config', '/section:system.webServer/proxy', '/text:enabled'))
    $text = ($value -join '').Trim()
    if ($text -notmatch '^(true|false)$') {
        throw 'Nao foi possivel determinar o estado global do proxy ARR; nenhuma ativacao deve prosseguir.'
    }
    return [bool]::Parse($text)
}

function Test-Socket {
    $request = [System.Net.HttpWebRequest][System.Net.WebRequest]::Create('http://127.0.0.1/socket')
    $request.Method = 'GET'
    $request.AllowAutoRedirect = $false
    $request.Timeout = 5000
    $request.ReadWriteTimeout = 5000
    $response = $null
    try {
        $response = [System.Net.HttpWebResponse]$request.GetResponse()
        if ($response.StatusCode -ne [System.Net.HttpStatusCode]::OK) {
            throw ('Probe HTTP falhou: esperado 200; recebido {0}.' -f [int]$response.StatusCode)
        }
    } finally {
        if ($null -ne $response) { $response.Dispose() }
    }

    $socket = New-Object System.Net.WebSockets.ClientWebSocket
    $timeout = New-Object -TypeName System.Threading.CancellationTokenSource -ArgumentList 5000
    try {
        $uri = [uri]'ws://127.0.0.1/socket?host=127.0.0.1&port=8400'
        $socket.ConnectAsync($uri, $timeout.Token).GetAwaiter().GetResult()
        if ($socket.State -ne [System.Net.WebSockets.WebSocketState]::Open) {
            throw ('Probe WebSocket falhou: State={0}; esperado Open.' -f $socket.State)
        }
    } finally {
        $timeout.Dispose()
        $socket.Dispose()
    }
}

try {
    $identity = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = New-Object Security.Principal.WindowsPrincipal($identity)
    if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
        throw 'Execute este script em um PowerShell elevado (Administrador).'
    }
    if (-not (Test-Path -LiteralPath $AppCmd -PathType Leaf)) {
        throw 'appcmd.exe nao encontrado: IIS deve estar instalado antes da ativacao.'
    }
    if (-not (Test-Path -LiteralPath $Config -PathType Leaf)) {
        throw 'Web.config esperado nao encontrado; nenhuma configuracao foi alterada.'
    }

    # list modules sem /app.name lista os modulos habilitados no servidor.
    # /global nao e parametro suportado por list modules (appcmd exit 1413).
    # A regra rewrite e validada no XML abaixo; list config rewrite pode falhar
    # mesmo com RewriteModule registrado, portanto nao serve como preflight.
    $modules = @(Invoke-AppCmd -Arguments @('list', 'modules', '/text:name'))
    if (-not @($modules | Where-Object { $_.Trim() -ieq 'RewriteModule' }).Count) {
        throw 'URL Rewrite nao esta instalado/registrado no IIS; nenhuma configuracao foi alterada.'
    }
    if (-not @($modules | Where-Object { $_.Trim() -ieq 'ApplicationRequestRouting' }).Count) {
        throw 'ARR (Application Request Routing) nao esta instalado/registrado no IIS; nenhuma configuracao foi alterada, nem backup criado.'
    }
    try {
        $OriginalProxyEnabled = Get-ProxyEnabled
    } catch {
        throw ('ARR nao esta operacional (secao proxy indisponivel): {0}' -f $_.Exception.Message)
    }

    # Validar a regra antes de criar backup ou modificar o proxy global.
    $bytes = [System.IO.File]::ReadAllBytes($Config)
    $hasBom = $bytes.Length -ge 3 -and $bytes[0] -eq 239 -and $bytes[1] -eq 187 -and $bytes[2] -eq 191
    $utf8 = New-Object System.Text.UTF8Encoding($false, $true)
    $offset = if ($hasBom) { 3 } else { 0 }
    $raw = $utf8.GetString($bytes, $offset, $bytes.Length - $offset)
    [xml]$document = $raw
    $rules = $document.SelectNodes('/configuration/system.webServer/rewrite/rules/rule[@name="Socket WS reverse proxy"]')
    if ($null -eq $rules -or $rules.Count -ne 1 -or $rules[0].GetAttribute('enabled') -cne 'false') {
        throw 'A regra existente Socket WS reverse proxy deve ser unica e ter enabled="false"; nenhuma configuracao foi alterada.'
    }
    $tags = [regex]::Matches($raw, '<rule\b[^>]*>', [System.Text.RegularExpressions.RegexOptions]::IgnoreCase)
    $chosen = $null
    foreach ($tag in $tags) {
        $name = [regex]::Match($tag.Value, '(?<![\w:-])name\s*=\s*(["''])(?<value>.*?)\1', [System.Text.RegularExpressions.RegexOptions]::IgnoreCase)
        if ($name.Success -and $name.Groups['value'].Value -ceq 'Socket WS reverse proxy') {
            if ($null -ne $chosen) { throw 'Regra duplicada no texto do Web.config; nenhuma configuracao foi alterada.' }
            $chosen = $tag
        }
    }
    if ($null -eq $chosen) { throw 'Tag da regra nao localizada no Web.config; nenhuma configuracao foi alterada.' }
    $attribute = [regex]::Match($chosen.Value, '(?<![\w:-])enabled\s*=\s*(["''])(?<value>false)\1', [System.Text.RegularExpressions.RegexOptions]::IgnoreCase)
    if (-not $attribute.Success) { throw 'Atributo enabled="false" nao localizado; nenhuma configuracao foi alterada.' }
    $position = $chosen.Index + $attribute.Groups['value'].Index
    $updated = $raw.Substring(0, $position) + 'true' + $raw.Substring($position + $attribute.Groups['value'].Length)
    [xml]$validated = $updated
    if ($validated.SelectNodes('/configuration/system.webServer/rewrite/rules/rule[@name="Socket WS reverse proxy"]')[0].GetAttribute('enabled') -cne 'true') {
        throw 'Falha na validacao da regra atualizada; nenhuma configuracao foi alterada.'
    }

    # Todo o preflight (inclusive ARR e proxy global) terminou antes do backup.
    $Backup = '{0}.bak.{1}' -f $Config, (Get-Date -Format 'yyyyMMdd-HHmmss-fff')
    if (Test-Path -LiteralPath $Backup) { throw 'Nome do backup ja existe; nenhuma configuracao foi alterada.' }
    Copy-Item -LiteralPath $Config -Destination $Backup -ErrorAction Stop

    if (-not $OriginalProxyEnabled) {
        $ProxyWriteAttempted = $true
        $null = Invoke-AppCmd -Arguments @('set', 'config', '/section:system.webServer/proxy', '/enabled:true', '/commit:apphost')
        if (-not (Get-ProxyEnabled)) { throw 'ARR nao confirmou proxy global habilitado.' }
    }

    $newBytes = $utf8.GetBytes($updated)
    if ($hasBom) { $newBytes = [byte[]]@(239, 187, 191) + $newBytes }
    $WebWriteAttempted = $true
    [System.IO.File]::WriteAllBytes($Config, $newBytes)

    Test-Socket
    Write-Host ('SUCESSO: regra existente habilitada, proxy ARR validado; HTTP 200 e WebSocket Open. Backup: {0}' -f $Backup)
} catch {
    $cause = $_.Exception.Message
    $rollbackErrors = New-Object 'System.Collections.Generic.List[string]'
    if ($WebWriteAttempted -and $null -ne $Backup) {
        try {
            Copy-Item -LiteralPath $Backup -Destination $Config -Force -ErrorAction Stop
        } catch {
            $rollbackErrors.Add(('Web.config: {0}' -f $_.Exception.Message))
        }
    }
    if ($ProxyWriteAttempted) {
        try {
            # Se a leitura falhar depois da tentativa de escrita, restaurar o
            # estado conhecido em vez de deixar o proxy possivelmente habilitado.
            $needsRestore = $true
            try { $needsRestore = (Get-ProxyEnabled) -ne $OriginalProxyEnabled } catch { }
            if ($needsRestore) {
                $value = if ($OriginalProxyEnabled) { 'true' } else { 'false' }
                $null = Invoke-AppCmd -Arguments @('set', 'config', '/section:system.webServer/proxy', ('/enabled:{0}' -f $value), '/commit:apphost')
                if ((Get-ProxyEnabled) -ne $OriginalProxyEnabled) { throw 'Estado global do proxy nao foi restaurado.' }
            }
        } catch {
            $rollbackErrors.Add(('proxy ARR global: {0}' -f $_.Exception.Message))
        }
    }
    [Console]::Error.WriteLine(('ERRO: {0}' -f $cause))
    if ($rollbackErrors.Count -gt 0) {
        [Console]::Error.WriteLine(('FALHA NO ROLLBACK: {0}' -f ($rollbackErrors -join '; ')))
    } elseif ($WebWriteAttempted -or $ProxyWriteAttempted) {
        [Console]::Error.WriteLine('Rollback concluido para as configuracoes alteradas; confira o estado do IIS antes de tentar novamente.')
    } else {
        [Console]::Error.WriteLine('Preflight interrompido: nenhuma configuracao foi alterada.')
    }
    exit 1
}
