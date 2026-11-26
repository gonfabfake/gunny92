$ErrorActionPreference = 'Stop'
$dir = Join-Path $HOME '.config\opencode'
$configPath = Join-Path $dir 'opencode.json'
$agentsPath = Join-Path $dir 'AGENTS.md'
New-Item -ItemType Directory -Force -Path $dir | Out-Null
$base = 'http://127.0.0.1:8080/v1'
Write-Host 'Verificando o servidor llama.cpp...' -ForegroundColor Cyan
try { $models = Invoke-RestMethod -Uri "$base/models" -TimeoutSec 8 } catch { throw 'Servidor indisponivel. Inicie primeiro o llama-server na porta 8080.' }
$id = @($models.data | ForEach-Object { $_.id } | Where-Object { $_ }) | Select-Object -First 1
if (-not $id) { throw 'Nenhum modelo carregado em /v1/models.' }
Write-Host "Modelo identificado: $id" -ForegroundColor Green
if (Test-Path $configPath) {
  Copy-Item $configPath "$configPath.backup-$(Get-Date -Format yyyyMMdd-HHmmss)"
  try { $cfg = Get-Content $configPath -Raw -Encoding UTF8 | ConvertFrom-Json } catch { throw 'Seu opencode.json possui sintaxe que o PowerShell nao conseguiu interpretar. Nada foi alterado.' }
} else { $cfg = [pscustomobject]@{} }
if (-not ($cfg.PSObject.Properties.Name -contains '$schema')) { $cfg | Add-Member -NotePropertyName '$schema' -NotePropertyValue 'https://opencode.ai/config.json' }
if (-not ($cfg.PSObject.Properties.Name -contains 'provider')) { $cfg | Add-Member -NotePropertyName 'provider' -NotePropertyValue ([pscustomobject]@{}) }
$provider = [pscustomobject]@{
  npm = '@ai-sdk/openai-compatible'
  name = 'LFM3 Local via llama.cpp'
  options = [pscustomobject]@{ baseURL = $base; apiKey = 'CHANGE_ME' }
  models = @{ $id = [pscustomobject]@{ name = 'LFM3-1.7B Local'; limit = [pscustomobject]@{ context = 4096; output = 512 } } }
}
if ($cfg.provider.PSObject.Properties.Name -contains 'lfm3local') { $cfg.provider.lfm3local = $provider }
else { $cfg.provider | Add-Member -NotePropertyName 'lfm3local' -NotePropertyValue $provider }
# Mantem outros provedores e a escolha de modelo atual, quando houver.
$cfg | ConvertTo-Json -Depth 50 | Set-Content -Path $configPath -Encoding UTF8
$rule = @'

<!-- INICIO REGRAS LFM3 PTBR -->
## Idioma padrao
Responda sempre em portugues brasileiro (pt-BR), de forma clara e natural.
Mantenha comandos, nomes de bibliotecas, identificadores de codigo e mensagens tecnicas originais quando necessario.
Explique codigo e diagnosticos em portugues. So use outro idioma quando solicitado explicitamente.
Ao editar codigo, faca mudancas pequenas e verificaveis; nao afirme ter executado testes que nao executou.
<!-- FIM REGRAS LFM3 PTBR -->
'@
if (Test-Path $agentsPath) {
  Copy-Item $agentsPath "$agentsPath.backup-$(Get-Date -Format yyyyMMdd-HHmmss)"
  $old = Get-Content $agentsPath -Raw -Encoding UTF8
  if ($old -notmatch '<!-- INICIO REGRAS LFM3 PTBR -->') { Add-Content -Path $agentsPath -Value $rule -Encoding UTF8 }
} else { Set-Content -Path $agentsPath -Value $rule -Encoding UTF8 }
Write-Host "Configuracao salva em $configPath" -ForegroundColor Green
Write-Host "Regras PT-BR salvas em $agentsPath" -ForegroundColor Green
Write-Host "Abra o OpenCode e use /models para selecionar LFM3 Local via llama.cpp." -ForegroundColor Yellow
