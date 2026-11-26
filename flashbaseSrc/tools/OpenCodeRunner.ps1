[CmdletBinding()]
param(
  [ValidateSet('terminal','agent')][string]$Mode = 'agent',
  [string]$Directory = '.',
  [string]$Prompt,
  [string]$Session,
  [string]$Model = 'openai/gpt-5.6-luna',
  [switch]$Auto,
  [string]$Log = 'logs\opencode.jsonl'
)

$ErrorActionPreference = 'Stop'
$scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
if ($Directory -eq '.') { $Directory = Split-Path -Parent $scriptRoot }
if (-not [IO.Path]::IsPathRooted($Log)) { $Log = Join-Path $Directory $Log }
if (-not (Test-Path $Directory -PathType Container)) { throw "Diretorio inexistente: $Directory" }
$cmd = (Get-Command opencode.cmd -ErrorAction SilentlyContinue).Source
if (-not $cmd) { $cmd = Join-Path $env:APPDATA 'npm\opencode.cmd' }
if (-not (Test-Path $cmd)) { throw 'opencode.cmd nao encontrado no PATH nem em %APPDATA%\npm.' }

if ($Mode -eq 'terminal') {
  Push-Location $Directory
  try { & $env:ComSpec /d /s /c "`"$cmd`""; if ($LASTEXITCODE) { exit $LASTEXITCODE }; exit 0 }
  finally { Pop-Location }
}
if ([string]::IsNullOrWhiteSpace($Prompt)) { throw 'Prompt obrigatorio no modo agent.' }
$lock = Join-Path $Directory '.opencode-streetank.lock'
$lockStream = $null
try {
  $lockStream = [IO.File]::Open($lock, [IO.FileMode]::CreateNew, [IO.FileAccess]::Write, [IO.FileShare]::None)
  $lockStream.Close(); $lockStream = $null
  New-Item -ItemType Directory -Force -Path (Split-Path $Log) | Out-Null
  # v2.2.7 nao possui --dir; o WorkingDirectory identifica o projeto ativo.
  $args = @('run','--format','json','--model',$Model)
  if ($Session) { $args += @('--session',$Session) }
  if ($Auto) { $args += '--auto' }
  $args += $Prompt
  $psi = [Diagnostics.ProcessStartInfo]::new()
  $psi.FileName = $env:ComSpec
  $quoted = ($args | ForEach-Object { '"' + ($_.Replace('"','\"')) + '"' }) -join ' '
  $psi.Arguments = "/d /s /c `"`"$cmd`" $quoted`""
  $psi.WorkingDirectory = $Directory
  $psi.UseShellExecute = $false; $psi.CreateNoWindow = $true
  $psi.RedirectStandardOutput = $true; $psi.RedirectStandardError = $true
  $p = [Diagnostics.Process]::new(); $p.StartInfo = $psi
  $out = [Collections.Generic.List[string]]::new(); $err = [Collections.Generic.List[string]]::new()
  $p.add_OutputDataReceived({ param($s,$e) if ($null -ne $e.Data) { $out.Add($e.Data); Write-Host "[opencode] $($e.Data)"; Add-Content $Log $e.Data } })
  $p.add_ErrorDataReceived({ param($s,$e) if ($null -ne $e.Data) { $err.Add($e.Data); Write-Warning $e.Data } })
  [void]$p.Start(); $p.BeginOutputReadLine(); $p.BeginErrorReadLine()
  while (-not $p.HasExited) { Start-Sleep -Milliseconds 100 }
  $p.WaitForExit()
  if ($p.ExitCode -ne 0) { throw "OpenCode terminou com codigo $($p.ExitCode): $($err -join ' ')" }
} finally {
  if ($lockStream) { $lockStream.Dispose() }
  Remove-Item $lock -Force -ErrorAction SilentlyContinue
}
