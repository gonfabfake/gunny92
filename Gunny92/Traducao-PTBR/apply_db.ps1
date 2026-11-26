<#
    Aplica as traducoes SEGURAS em Shop_Goods.
    1) Cria backup dedicado
    2) Atualiza em transacao, so onde o nome atual ainda bate com o original
       (evita sobrescrever alteracoes feitas por outro processo)
#>
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Data
$tmp = 'C:\Users\Fabricio\AppData\Local\Temp\opencode'
$enc = New-Object System.Text.UTF8Encoding($false)

$stamp = (Get-Date -Format 'yyyyMMdd_HHmmss')
$bk = "Backup_PTBR_ITENS_$stamp"

# le o arquivo de traducoes
$todos = @()
foreach ($l in [System.IO.File]::ReadAllLines("$tmp\aplicar_itens.tsv", $enc)) {
    if ([string]::IsNullOrWhiteSpace($l)) { continue }
    $p = $l -split "`t", 4
    if ($p.Count -lt 4) { continue }
    $todos += [pscustomobject]@{ ID=[int]$p[0]; Orig=$p[2]; Trad=$p[3] }
}

# Coluna Name e nvarchar(50): nunca truncar (gera nome cortado feio).
# Traducoes que estouram o limite ficam no idioma original.
$rows = @($todos | Where-Object { $_.Trad.Length -le 50 })
$estouro = @($todos | Where-Object { $_.Trad.Length -gt 50 })
Write-Host "Traducoes a aplicar : $($rows.Count)"
Write-Host "Ignoradas (>50 car.): $($estouro.Count)  (ficam no idioma original)"

$cs = "Data Source=localhost;Initial Catalog=Db_Tank41_Gunny92;User ID=sa;Password=CHANGE_ME"
$con = New-Object System.Data.SqlClient.SqlConnection($cs); $con.Open()

# ---- 1) BACKUP ----
$cmd = $con.CreateCommand()
$cmd.CommandText = "SET NOCOUNT ON; SELECT * INTO [$bk] FROM dbo.Shop_Goods;"
[void]$cmd.ExecuteNonQuery()
Write-Host "Backup criado: $bk  ($((sqlcmd -S localhost -d Db_Tank41_Gunny92 -E -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM [$bk]" -W -h -1 2>$null | Select-Object -First 1).Trim()) linhas)"

# ---- 2) UPDATE em transacao ----
$upd = $con.CreateCommand()
$upd.CommandText = "UPDATE dbo.Shop_Goods SET Name=@novo WHERE TemplateID=@id AND Name=@antigo"
$upd.Transaction = $con.BeginTransaction()

$ok = 0; $skip = 0
try {
    foreach ($r in $rows) {
        [void]$upd.Parameters.Clear()
        [void]$upd.Parameters.Add('@id',[System.Data.SqlDbType]::Int);      $upd.Parameters['@id'].Value = $r.ID
        [void]$upd.Parameters.Add('@antigo',[System.Data.SqlDbType]::NVarChar); $upd.Parameters['@antigo'].Value = $r.Orig
        [void]$upd.Parameters.Add('@novo',[System.Data.SqlDbType]::NVarChar);   $upd.Parameters['@novo'].Value = $r.Trad
        $n = $upd.ExecuteNonQuery()
        if ($n -gt 0) { $ok++ } else { $skip++ }
    }
    $upd.Transaction.Commit()
    Write-Host "COMMIT ok. Atualizados: $ok | ignorados (nome ja mudara): $skip"
} catch {
    $upd.Transaction.Rollback()
    Write-Host "ROLLBACK: $($_.Exception.Message)"
}

# ---- 3) verificacao ----
$chk = $con.CreateCommand()
$chk.CommandText = @'
SET NOCOUNT ON;
SELECT
 (SELECT COUNT(*) FROM dbo.Shop_Goods
   WHERE Name COLLATE Latin1_General_BIN2 LIKE N'%[' + NCHAR(0x1EA0) + N'-' + NCHAR(0x1EF9) + N']%'
      OR Name COLLATE Latin1_General_BIN2 LIKE '%[' + NCHAR(0x011E) + NCHAR(0x011F) + NCHAR(0x015E) + NCHAR(0x015F) + N']%')
   AS Restam_Estrangeiro,
 (SELECT COUNT(*) FROM dbo.Shop_Goods WHERE Name IS NULL OR LEN(LTRIM(RTRIM(Name)))=0) AS Nome_Vazio,
 (SELECT COUNT(*) FROM dbo.Shop_Goods) AS Total;
'@
$rd = $chk.ExecuteReader()
if ($rd.Read()) {
    Write-Host ""
    Write-Host "=== VERIFICACAO ==="
    Write-Host ("  Itens ainda em outro idioma : {0}" -f $rd.GetValue(0))
    Write-Host ("  Itens com nome vazio        : {0}" -f $rd.GetValue(1))
    Write-Host ("  Total de itens              : {0}" -f $rd.GetValue(2))
}
$rd.Close(); $con.Close()
Write-Host ""
Write-Host "Backup preservado em: dbo.$bk"