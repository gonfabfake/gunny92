$base='http://127.0.0.1:8080/v1'
try {
  $models=Invoke-RestMethod "$base/models" -TimeoutSec 8
  $id=@($models.data | ForEach-Object {$_.id}) | Select-Object -First 1
  if (-not $id) { throw 'Nao ha modelo carregado.' }
  $payload = @{model=$id; messages=@(@{role='system';content='Responda somente em portugues brasileiro, de forma curta.'},@{role='user';content='Diga uma frase sobre o que voce pode fazer.'}); max_tokens=512; temperature=0.2; stream=$false} | ConvertTo-Json -Depth 8
  $r = Invoke-RestMethod -Method Post -Uri "$base/chat/completions" -ContentType 'application/json; charset=utf-8' -Body ([System.Text.Encoding]::UTF8.GetBytes($payload)) -TimeoutSec 120
  Write-Host "Modelo: $id"
  Write-Host 'Resposta:' -ForegroundColor Green
  Write-Host $r.choices[0].message.content
  if (-not $r.choices[0].message.content) { Write-Warning 'A API respondeu sem texto visivel. Verifique template/chat e tokens.' }
} catch { Write-Host "ERRO: $_" -ForegroundColor Red }
Read-Host 'Pressione ENTER para fechar'
