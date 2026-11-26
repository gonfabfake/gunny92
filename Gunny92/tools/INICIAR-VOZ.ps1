# ============================================================
#  INICIAR-VOZ.ps1
#  Sobe SO o backend de voz STK:  node voice-signaling.js
#  Porta 8787 (padrao) + health check GET /health.
#  Nao altera autenticacao, jogo ou socket-proxy.js.
#  Logs sem senha/audio. NUNCA imprime o segredo no console/log.
#
#  Uso:
#    powershell -NoProfile -ExecutionPolicy Bypass -File "D:\Gunny92\tools\INICIAR-VOZ.ps1"
#    powershell -NoProfile -ExecutionPolicy Bypass -File "D:\Gunny92\tools\INICIAR-VOZ.ps1" -Port 8787
#    powershell -NoProfile -ExecutionPolicy Bypass -File "D:\Gunny92\tools\INICIAR-VOZ.ps1" -ForceRestart
#
#  v1 (2026-11-08):
#    - Parametros opcionais: -Port (padrao 8787), -ToolsDir, -ForceRestart.
#      PADRAO: NUNCA mata Processo existente sem -ForceRestart
#      explicito (e nunca mata instancia saudavel, mesmo com o switch).
#    - Segredo persistente VOICE_SIGNAL_SECRET >=32 bytes UTF-8:
#      ordem de leitura: Machine env -> Process env -> arquivo
#      .voice-secret (trim, validado) -> gerar novo via RNG
#      criptografico. Tentativa de persistir em Machine env; se
#      falhar (ex.: sem admin), salva em arquivo com ACL restrito
#      (SYSTEM/Administradores). Exporta SOMENTE no escopo do
#      processo filho via $env:VOICE_SIGNAL_SECRET.
#    - Inicializacao: Start-Process destacada com append REAL
#      via wrapper .cmd + cmd.exe /c com >> e 2>> (mesmo padrao
#      de INICIAR-PONTE.ps1). Start-Process direto com
#      -RedirectStandardOutput/-RedirectStandardError TRUNCA o
#      log, por isso o wrapper com append e usado aqui. O
#      wrapper executa "node voice-signaling.js" com
#      WorkingDirectory = ToolsDir, WindowStyle Minimized.
#      Fallback documentado (NAO usado): Start-Process node
#      direto com -RedirectStandardOutput/-RedirectStandardError.
#    - Retry de health ate ~15s a cada 1s: Invoke-WebRequest
#      em http://127.0.0.1:8787/health. Sucesso = "VOZ OK".
#    - Logs em PT-BR (ASCII seguro, sem acento, para console Windows).
#  Compatibilidade: PowerShell 5.1.
# ============================================================

param(
    [int]$Port = 8787,
    [string]$ToolsDir = "",
    [switch]$ForceRestart
)

$ErrorActionPreference = "Continue"

if ([string]::IsNullOrWhiteSpace($ToolsDir)) {
    if ($PSScriptRoot) { $ToolsDir = $PSScriptRoot } else { $ToolsDir = "D:\Gunny92\tools" }
}
$voiceJs = Join-Path $ToolsDir "voice-signaling.js"
$secretFile = Join-Path $ToolsDir ".voice-secret"
$voiceLog = Join-Path $ToolsDir "voice-signaling.log"
$wrapper = Join-Path $ToolsDir "_voice_start.cmd"
$healthPath = "/health"

function Append-Log([string]$path, [string]$line) {
    # Append robusto com FileShare.ReadWrite (wrapper segura stdout via >>).
    try {
        $fs = [System.IO.File]::Open($path, [System.IO.FileMode]::Append, [System.IO.FileAccess]::Write, [System.IO.FileShare]::ReadWrite)
        $sw = New-Object System.IO.StreamWriter($fs, [System.Text.Encoding]::UTF8)
        $sw.WriteLine($line); $sw.Close(); return $true
    } catch {
        try { Add-Content -Path $path -Value $line -Encoding UTF8 -ErrorAction SilentlyContinue; return $true } catch { return $false }
    }
}
function Test-SecretValido([string]$valor) {
    # voice-signaling.js exige >=32 bytes UTF-8 (nao so 32 chars).
    if ([string]::IsNullOrWhiteSpace($valor)) { return $false }
    try { $bytes = [System.Text.Encoding]::UTF8.GetByteCount($valor) } catch { return $false }
    return ($bytes -ge 32)
}
function New-VoiceSecret {
    # 32 bytes via RNG criptografico .NET -> hex 64 chars.
    # NAO usar Get-Random aqui: Get-Random nao e RNG criptografico
    # e nao serve para segredo. Fallback NAO existe por design:
    # se RandomNumberGenerator falha, o erro e propagado e o
    # script aborta em vez de gerar segredo fraco.
    $bytes = New-Object byte[] 32
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    try { $rng.GetBytes($bytes) } finally { try { $rng.Dispose() } catch {} }
    $hex = -join ($bytes | ForEach-Object { $_.ToString("x2") })
    return $hex
}
function Save-SecretFile([string]$valor, [string]$caminhoArquivo) {
    # Salva segredo SEM newline final e restringe ACL so para
    # SYSTEM/Administradores. Nunca loga o valor.
    try {
        [System.IO.File]::WriteAllText($caminhoArquivo, $valor, (New-Object System.Text.UTF8Encoding $false))
    } catch {
        # Fallback sem BOM em ASCII (hex e ASCII puro).
        Set-Content -Path $caminhoArquivo -Value $valor -Encoding ASCII -NoNewline -ErrorAction Stop
    }
    # ACL restrito: remove heranca e concede so para SYSTEM/Administradores.
    # Comando especificado: icacls <arquivo> /inheritance:r /grant SYSTEM:F Administradores:F
    # Tenta primeiro por SID (independente de idioma) e, se falhar,
    # tenta os nomes especificados acima.
    $icaclsOk = $false
    try {
        $saidaSid = & icacls.exe $caminhoArquivo /inheritance:r /grant:r *S-1-5-18:F *S-1-5-32-544:F 2>&1 | Out-String
        if ($LASTEXITCODE -eq 0) { $icaclsOk = $true } else { Write-Host "        Aviso: icacls via SID retornou $LASTEXITCODE. Tentando por nome..." }
    } catch { Write-Host "        Aviso: icacls via SID falhou: $($_.Exception.Message)" }
    if (-not $icaclsOk) {
        try {
            $saidaNome = & icacls.exe $caminhoArquivo /inheritance:r /grant SYSTEM:F Administradores:F 2>&1 | Out-String
            if ($LASTEXITCODE -eq 0) { $icaclsOk = $true } else { Write-Host "        Aviso: icacls por nome retornou $LASTEXITCODE." }
        } catch { Write-Host "        Aviso: icacls por nome falhou: $($_.Exception.Message)" }
    }
    if (-not $icaclsOk) {
        Write-Host "        ATENCAO: nao foi possivel restringir ACL do arquivo de segredo."
        Write-Host "                O arquivo pode ficar legivel para outros usuarios locais."
        Write-Host "                Rode como ADMINISTRADOR para corrigir:"
        Write-Host "                  icacls `"$caminhoArquivo`" /inheritance:r /grant SYSTEM:F Administradores:F"
    }
    return $icaclsOk
}
function Get-VoicePids {
    # Retorna SOMENTE PIDs de node contendo voice-signaling.js na CommandLine.
    # Nunca inclui Node alheio.
    $lista = @()
    try {
        $lista += Get-CimInstance Win32_Process -Filter "Name='node.exe'" -ErrorAction SilentlyContinue |
            Where-Object { $_.CommandLine -like "*voice-signaling.js*" } | ForEach-Object { $_.ProcessId }
    } catch {}
    return @($lista | Where-Object { $_ } | Sort-Object -Unique)
}
function Get-ListeningPort([int]$porta) {
    try {
        $l = Get-NetTCPConnection -State Listen -ErrorAction SilentlyContinue | Where-Object { $_.LocalPort -eq $porta } | Select-Object -First 1
        if ($l) { return $l } else { return $null }
    } catch { return $null }
}
function Get-InfoProcesso([int]$pidProc) {
    try { return Get-CimInstance Win32_Process -Filter "ProcessId=$pidProc" -ErrorAction SilentlyContinue } catch { return $null }
}
function Test-VozHealth([int]$porta) {
    # Health: Invoke-WebRequest GET http://127.0.0.1:<porta>/health
    # NOTA: voice-signaling.js so aceita POST assinado; GET /health
    # responde 405. Um 405 prova que e o voice-signaling que
    # atende a porta (nao e "connection refused"). Por isso:
    #   HTTP 200 -> OK | HTTP 405 -> OK (servidor responde) |
    #   erro de conexao -> NAO OK.
    $url = "http://127.0.0.1:$porta$healthPath"
    try {
        $r = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 3 -ErrorAction Stop
        $status = [int]$r.StatusCode
        $corpo = [string]$r.Content
        if ($status -eq 200) {
            return @{ Ok = $true; Status = $status; Body = "HTTP 200 `"$url`": $corpo" }
        }
        return @{ Ok = $false; Status = $status; Body = "HTTP $status `"$url`": $corpo" }
    } catch {
        $status = 0
        try {
            if ($_.Exception -and $_.Exception.Response) {
                $status = [int]$_.Exception.Response.StatusCode
            }
        } catch {}
        if ($status -eq 405) {
            return @{ Ok = $true; Status = $status; Body = "HTTP 405 `"$url`": servidor responde (espera-se POST assinado; GET nao permitido)" }
        }
        return @{ Ok = $false; Status = $status; Body = "HTTP falha em $url : $($_.Exception.Message)" }
    }
}

Write-Host ""
Write-Host " ===================================================="
Write-Host "   STK Voz - Iniciando backend (node voice-signaling.js)"
Write-Host "   Porta $Port | Health GET $healthPath | ToolsDir $ToolsDir"
Write-Host "   ForceRestart=$($ForceRestart.IsPresent) (padrao: NAO matar sem -ForceRestart)"
Write-Host " ===================================================="
Write-Host ""

# ---------- Validacoes basicas ----------
if ($Port -lt 1 -or $Port -gt 65535) {
    Write-Host " ERRO: porta invalida: $Port (esperado 1..65535)."
    exit 1
}
if (-not (Test-Path $ToolsDir)) {
    Write-Host " ERRO: ToolsDir nao encontrado: $ToolsDir"
    exit 1
}
if (-not (Test-Path $voiceJs)) {
    Write-Host " ERRO: arquivo da voz nao encontrado: $voiceJs"
    Write-Host "       Verifique D:\Gunny92\tools\voice-signaling.js e tente de novo."
    exit 1
}
$nodeCmd = Get-Command node -ErrorAction SilentlyContinue
if (-not $nodeCmd) {
    Write-Host " ERRO: Node.js nao encontrado no PATH."
    Write-Host "       Instale o Node.js (https://nodejs.org) ou adicione node.exe ao PATH e rode de novo."
    Write-Host "       Subida manual (com segredo no env do processo filho):"
    Write-Host "         `$env:VOICE_SIGNAL_SECRET = '<valor de Machine env ou .voice-secret>'"
    Write-Host "         `$env:VOICE_SIGNAL_PORT = '$Port'"
    Write-Host "         node voice-signaling.js   (em $ToolsDir)"
    exit 1
}
$node = $nodeCmd.Source
if (-not $node) { try { $node = $nodeCmd.Path } catch {} }
if (-not $node) { $node = "node.exe" }
Write-Host " Node: $node"
Write-Host " Voz : $voiceJs"

# ---------- (a) Segredo persistente >=32 bytes (nunca imprimir) ----------
Write-Host " Resolvendo segredo VOICE_SIGNAL_SECRET (>=32 bytes UTF-8)..."
$machineSecret = $null
$processSecret = $null
$fileSecret = $null
try { $machineSecret = [Environment]::GetEnvironmentVariable('VOICE_SIGNAL_SECRET','Machine') } catch { $machineSecret = $null }
try { $processSecret = $env:VOICE_SIGNAL_SECRET } catch { $processSecret = $null }
try { if (Test-Path $secretFile) { $fileSecret = [System.IO.File]::ReadAllText($secretFile) } } catch { $fileSecret = $null }
if ($fileSecret) { try { $fileSecret = $fileSecret.Trim() } catch {} }

$vozSecret = $null
$segredoOrigem = ""
if (Test-SecretValido $machineSecret) {
    $vozSecret = $machineSecret; $segredoOrigem = "Machine env"
} elseif (Test-SecretValido $processSecret) {
    $vozSecret = $processSecret; $segredoOrigem = "Process env"
} elseif (Test-SecretValido $fileSecret) {
    $vozSecret = $fileSecret; $segredoOrigem = "arquivo .voice-secret"
    Write-Host "        Segredo reutilizado do arquivo (trim + validado)."
    if (Test-Path $secretFile) {
        Write-Host "        Arquivo: $secretFile (permissao restrita SYSTEM/Administradores)."
    }
} else {
    if (Test-Path $secretFile) {
        Write-Host "        Aviso: arquivo $secretFile existe mas esta vazio/curto (<32 bytes). Gerando novo segredo."
    } elseif ($machineSecret) {
        Write-Host "        Aviso: Machine env existe mas esta curto (<32 bytes). Gerando novo segredo."
    } elseif ($processSecret) {
        Write-Host "        Aviso: Process env existe mas esta curto (<32 bytes). Gerando novo segredo."
    }
    $vozSecret = New-VoiceSecret
    $segredoOrigem = "gerado novo (RNG criptografico, 32 bytes -> hex 64 chars)"
}

Write-Host "        Origem do segredo: $segredoOrigem (valor NAO exibido, >=32 bytes UTF-8 OK)."

# Persiste se o segredo nao veio de Machine env (novo ou so-Process):
# tenta Machine env; se falhar (ex.: sem admin), salva em arquivo restrito.
# Se veio de arquivo, tenta promover para Machine env (sem apagar o arquivo).
$precisaPersistir = $false
if ($segredoOrigem -like "gerado novo*") { $precisaPersistir = $true }
if ($segredoOrigem -eq "Process env") { $precisaPersistir = $true }
if ($segredoOrigem -eq "arquivo .voice-secret") { $precisaPersistir = $true }

if ($precisaPersistir) {
    $persisteMachine = $false
    try {
        [Environment]::SetEnvironmentVariable('VOICE_SIGNAL_SECRET', $vozSecret, 'Machine')
        # Le de volta para confirmar (compara so o tamanho/validez, sem imprimir).
        $confirma = $null
        try { $confirma = [Environment]::GetEnvironmentVariable('VOICE_SIGNAL_SECRET','Machine') } catch {}
        if (Test-SecretValido $confirma) { $persisteMachine = $true }
    } catch { $persisteMachine = $false }
    if ($persisteMachine) {
        Write-Host "        Segredo persistido em Machine env (VOICE_SIGNAL_SECRET)."
    } else {
        Write-Host "        Sem acesso a Machine env (faltou admin?). Salvando em arquivo restrito."
        # Se a origem ja e o arquivo, so garante o ACL. Se nova, cria o arquivo.
        if ($segredoOrigem -eq "arquivo .voice-secret") {
            # Reaplica ACL restrito (icacls /inheritance:r /grant SYSTEM:F Administradores:F)
            $null = Save-SecretFile $vozSecret $secretFile
        } else {
            $null = Save-SecretFile $vozSecret $secretFile
        }
        Write-Host "        Segredo salvo em arquivo: $secretFile"
        Write-Host "        ACL esperado: icacls `"$secretFile`" /inheritance:r /grant SYSTEM:F Administradores:F"
    }
} else {
    Write-Host "        Segredo ja persistido em Machine env. Nada a persistir."
}

# Exporta SOMENTE no escopo do processo filho (heranca via env do processo pai).
# Nunca imprime o valor.
$env:VOICE_SIGNAL_SECRET = $vozSecret
$env:VOICE_SIGNAL_PORT = "$Port"
Write-Host "        Env exportado no processo filho: VOICE_SIGNAL_SECRET (oculto) + VOICE_SIGNAL_PORT=$Port."

# ---------- (b) Porta ja escuta? So valida; so mata com -ForceRestart ----------
$listen = Get-ListeningPort $Port
if ($listen) {
    $donoPid = $listen.OwningProcess
    Write-Host ""
    Write-Host " Porta $Port ja escuta (Listen) - dono PID $donoPid. Validando health..."
    $infoDono = Get-InfoProcesso $donoPid
    if ($infoDono) {
        Write-Host "        Processo: $([string]$infoDono.ExecutablePath)"
        Write-Host "        CommandLine: $([string]$infoDono.CommandLine)"
    }
    $h0 = Test-VozHealth $Port
    Write-Host "        Health GET $healthPath : Ok=$($h0.Ok) - $($h0.Body)"
    if ($h0.Ok) {
        Write-Host ""
        Write-Host " OK  VOZ OK - porta $Port ja escuta e health OK (PID $donoPid)."
        Write-Host "     NAO vou matar Processo existente; so validei. Nada a iniciar."
        Write-Host "     http://127.0.0.1:$Port$healthPath (GET) | Log: $voiceLog"
        [void](Append-Log $voiceLog "[$((Get-Date -Format 'yyyy-MM-dd HH:mm:ss'))] [PS] VOZ OK ja ativo PID $donoPid porta $Port (health OK, sem reiniciar)")
        exit 0
    } else {
        Write-Host ""
        Write-Host " ATENCAO: porta $Port escuta mas health FALHOU (PID $donoPid)."
        Write-Host "        $($h0.Body)"
        if (-not $ForceRestart.IsPresent) {
            Write-Host "        NAO vou matar PID $donoPid sem -ForceRestart explicito."
            Write-Host "        Para reiniciar, rode com:  -ForceRestart"
            Write-Host "        Ou encerre manualmente o PID $donoPid e rode este script de novo."
            [void](Append-Log $voiceLog "[$((Get-Date -Format 'yyyy-MM-dd HH:mm:ss'))] [PS] porta $Port ocupada PID $donoPid health falha; NAO matado (sem -ForceRestart)")
            exit 1
        }
        # Com -ForceRestart: kill SEGURO somente se for voice-signaling.js.
        $confirm = Get-InfoProcesso $donoPid
        $cmdConfirm = ""
        if ($confirm) { $cmdConfirm = [string]$confirm.CommandLine }
        if ($cmdConfirm -notlike "*voice-signaling.js*") {
            Write-Host " ERRO: PID $donoPid NAO confirmado como voice-signaling.js."
            Write-Host "       CommandLine: $cmdConfirm"
            Write-Host "       O script NAO vai encerrar Processo alheio (kill seguro)."
            Write-Host "       Libere a porta $Port manualmente e rode este script de novo."
            exit 1
        }
        Write-Host " -ForceRestart presente e PID $donoPid confirmado como voice-signaling.js."
        Write-Host " Encerrando PID $donoPid para subir nova instancia..."
        try { Stop-Process -Id $donoPid -Force -ErrorAction Stop; Write-Host " [kill] Stop-Process PID $donoPid OK" } catch { Write-Host " [kill] Stop-Process PID $donoPid falhou: $($_.Exception.Message)" }
        $oldPref = $ErrorActionPreference
        try {
            $ErrorActionPreference = "SilentlyContinue"
            $tk = & taskkill.exe /PID $donoPid /F /T 2>&1 | Out-String
            $tk = $tk.Trim()
            Write-Host " [taskkill] /PID $donoPid /F /T -> $tk"
        } catch {}
        finally { $ErrorActionPreference = $oldPref }
        Start-Sleep -Seconds 1
        $waited = 0
        while ($waited -lt 5) {
            $l2 = Get-ListeningPort $Port
            if (-not $l2) { break }
            Start-Sleep -Seconds 1
            $waited++
        }
        $l3 = Get-ListeningPort $Port
        if ($l3) {
            Write-Host " ERRO: porta $Port ainda ocupada apos 5s (PID $($l3.OwningProcess))."
            Write-Host "       Rode como ADMINISTRADOR: Stop-Process -Id $($l3.OwningProcess) -Force"
            Write-Host "                              taskkill /F /PID $($l3.OwningProcess) /T"
            exit 1
        }
        Write-Host " Porta $Port livre apos kill (espera=${waited}s)."
    }
} else {
    Write-Host " Porta $Port livre (nenhum Listen). Subindo voz..."
}

# ---------- (c) Sobe destacada/background com append >> ----------
# Start-Process node direto com -RedirectStandardOutput/-RedirectStandardError
# truncaria o log a cada subida. O wrapper .cmd com ">>" e "2>>"
# preserva o historico (mesmo padrao de INICIAR-PONTE.ps1).
# O wrapper NAO contem o segredo: o filho herda via $env: acima.
Write-Host ""
Write-Host " Subindo voz destacada: node voice-signaling.js (porta $Port)..."
[void](Append-Log $voiceLog "[$((Get-Date -Format 'yyyy-MM-dd HH:mm:ss'))] [PS] INICIAR-VOZ subindo porta $Port node=$node (segredo origem: $segredoOrigem, sem valor)")

Set-Content -Path $wrapper -Value "@echo off`r`n`"$node`" `"$voiceJs`" >> `"$voiceLog`" 2>> `"$voiceLog`"`r`n" -Encoding ASCII -ErrorAction SilentlyContinue
Write-Host " Wrapper: $wrapper"
try { $conteudoWrapper = Get-Content $wrapper -Raw -ErrorAction Stop; Write-Host "          $($conteudoWrapper.Trim())" } catch {}

$pp = Start-Process -FilePath "cmd.exe" -ArgumentList "/c `"$wrapper`"" `
        -WorkingDirectory $ToolsDir `
        -WindowStyle Minimized -PassThru
$cmdPid = $pp.Id
Write-Host " Start-Process cmd=$cmdPid (wrapper -> node voice-signaling.js) . Aguardando health..."

# ---------- (d) Retry health ate ~15s, a cada 1s ----------
$healthOk = $false
$ultimoBody = ""
for ($tent = 1; $tent -le 15; $tent++) {
    try {
        $url = "http://127.0.0.1:$Port$healthPath"
        $r = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 3 -ErrorAction Stop
        if ([int]$r.StatusCode -eq 200) {
            $healthOk = $true; $ultimoBody = "HTTP 200 `"$url`": $([string]$r.Content)"
            break
        }
        $ultimoBody = "HTTP $([int]$r.StatusCode) `"$url`": $([string]$r.Content)"
    } catch {
        $status = 0
        try { if ($_.Exception -and $_.Exception.Response) { $status = [int]$_.Exception.Response.StatusCode } } catch {}
        if ($status -eq 405) {
            # voice-signaling responde 405 a GET; prova que o servidor subiu.
            $healthOk = $true; $ultimoBody = "HTTP 405 `"$url`": servidor responde (espera-se POST assinado)"
            break
        }
        $ultimoBody = "falha GET $url : $($_.Exception.Message)"
    }
    if ($tent -lt 15) { Start-Sleep -Seconds 1 }
}

# Descobre PID node apos subida (dono da porta ou por CommandLine).
$nodePid = "desconhecido"
$listenDepois = Get-ListeningPort $Port
if ($listenDepois) { $nodePid = $listenDepois.OwningProcess }
else {
    $pidsAgora = @(Get-VoicePids)
    if ($pidsAgora.Count -gt 0) { $nodePid = ($pidsAgora -join ",") }
}

if ($healthOk) {
    Write-Host ""
    Write-Host " OK  VOZ OK - backend de voz responde em http://127.0.0.1:$Port$healthPath"
    Write-Host "     PID cmd=$cmdPid node=$nodePid | Porta $Port"
    Write-Host "     $($ultimoBody)"
    Write-Host "     Log (append): $voiceLog"
    Write-Host "     Segredo: origem $segredoOrigem (valor nao exibido)."
    [void](Append-Log $voiceLog "[$((Get-Date -Format 'yyyy-MM-dd HH:mm:ss'))] [PS] VOZ OK porta $Port cmdPid=$cmdPid nodePid=$nodePid")
    # Limpeza defensiva da variavel local (o filho ja herdou o env).
    $vozSecret = $null; $processSecret = $null; $fileSecret = $null; $machineSecret = $null
    exit 0
}

Write-Host ""
Write-Host " FALHOU: voz nao respondeu em http://127.0.0.1:$Port$healthPath apos ~15s."
Write-Host "        Ultimo resultado: $ultimoBody"
Write-Host "        PID cmd=$cmdPid node=$nodePid"
Write-Host "        Log (append): $voiceLog"
Write-Host "        Origem do segredo: $segredoOrigem (valor nao exibido)."
if (Test-Path $voiceLog) {
    Write-Host "        Ultimas linhas do log:"
    try { Get-Content $voiceLog -Tail 20 -ErrorAction Stop | ForEach-Object { Write-Host "          $_" } } catch {}
}
Write-Host "        Subida manual (em $ToolsDir, segredo SEM imprimir valor):"
Write-Host "          `$env:VOICE_SIGNAL_SECRET = '<valor de Machine env ou .voice-secret>'"
Write-Host "          `$env:VOICE_SIGNAL_PORT = '$Port'"
Write-Host "          node voice-signaling.js"
[void](Append-Log $voiceLog "[$((Get-Date -Format 'yyyy-MM-dd HH:mm:ss'))] [PS] FALHOU health porta $Port cmdPid=$cmdPid nodePid=$nodePid ultimo: $ultimoBody")
$vozSecret = $null; $processSecret = $null; $fileSecret = $null; $machineSecret = $null
exit 1
