<#
    Aplicador de mapas v2 - trata prefixo "Tan thu_", sufixo "(nho)",
    numeros/romanos no final e texto entre aspas.
#>
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Data
$tmp = 'C:\Users\Fabricio\AppData\Local\Temp\opencode'
$enc = New-Object System.Text.UTF8Encoding($false)

$dic = @{}
foreach ($l in [System.IO.File]::ReadAllLines("$tmp\dic_mapas.txt", $enc)) {
    $l = $l.Trim()
    if ($l -eq '' -or $l.StartsWith('#')) { continue }
    $p = $l -split "`t"
    if ($p.Count -lt 2) { continue }
    $dic[$p[0].Trim().ToLower()] = $p[1].Trim()
}
Write-Host "Dicionario de mapas: $($dic.Count) termos"

$mapas = @{
  'sà huyệt' = 'Saara'
  'pháo đài hắc ám' = 'Fortaleza das Trevas'
  'cơ giới' = 'Cidade Mecânica'
  'mê cung ma thuật' = 'Labirinto Mágico'
  'thành tuyết' = 'Cidade de Neve'
  'lâu đài phép thuật' = 'Castelo Mágico'
  'không gian thần bí' = 'Espaço Misterioso'
  'kẽ hở không gian' = 'Fenda do Espaço'
  'ảo ảnh đồi cát' = 'Miragem das Dunas'
  'xưởng hơi nước' = 'Fábrica a Vapor'
  'kho báu người cá' = 'Tesouro do Homem-Peixe'
  'thành trời' = 'Torre Celeste'
  'rừng ma pháp' = 'Floresta Mágica'
  'trang viên đỏ' = 'Jardim Vermelho'
  'giải cứu gà con' = 'Resgate dos Pintinhos'
  'tiếp tục' = 'Continuar'
  'tiếp tục ải' = 'Continuar Fase'
  'ải' = 'Fase'
  'tân thủ' = 'Novato'
  'sư đồ' = 'Mapa'
  'halloween' = 'Halloween'
}
foreach ($k in $mapas.Keys) { if (-not $dic.ContainsKey($k)) { $dic[$k] = $mapas[$k] } }

# nomes base ja traduzidos que aparecem com prefixo/sufixo
foreach ($k in @('phố nấm lùn','ba tư huyền bí','cố hương','lớp học ma thuật','đu quay','bờ biển ngà','cầu vồng','thần miếu','lễ đường','động huyền vũ','dây điện','xe lửa','thành hải tặc','u tịch trấn','thành cổ','xương rồng viễn tây','maya hoang tàn','đáy biển','mộc diệp trấn','cầu không gian','côn luân tiên cảnh','cối xay gió','cầu vận hà','ưu linh quỷ thành','rừng nhiệt đới')) {
    if (-not $dic.ContainsKey($k)) { Write-Host "  (sem base: $k)" }
}

function Traduz-Mapa([string]$nome) {
    $n = $nome.Trim()
    $sufixo = ''
    # sufixo (nho)
    if ($n -match '^(.*?)\s*\(nhỏ\s*\)\s*$') { $n = $Matches[1].Trim(); $sufixo = ' (Pequeno)' }
    # prefixo Tan thu_
    $prefixo = ''
    if ($n -match '^Tân thủ_(.+)$') { $prefixo = 'Novato_'; $n = $Matches[1].Trim() }
    # texto entre aspas
    $aspas = ''
    if ($n -match '^(.*?)"([^"]+)"(.*)$') {
        $aspas = '"' + $dic[$Matches[2].ToLower()] + '"'
        if (-not $dic.ContainsKey($Matches[2].ToLower())) { return $null }
        $n = ($Matches[1] + ' ' + $Matches[3]).Trim()
    }
    # numero/romano no final
    $cauda = ''
    if ($n -match '^(.*?)([\s]+[0-9]+|[ⅠⅡⅢⅣⅤ]+)$') { $cauda = $Matches[2]; $n = $Matches[1].Trim() }

    $k = $n.ToLower()
    if (-not $dic.ContainsKey($k)) {
        # tenta o nome inteiro (sem separar numero)
        if ($dic.ContainsKey($nome.Trim().ToLower())) { return $dic[$nome.Trim().ToLower()] }
        return $null
    }
    return $prefixo + $dic[$k] + $cauda + $aspas + $sufixo
}

$cs = "Data Source=localhost;Initial Catalog=Db_Tank41_Gunny92;User ID=sa;Password=CHANGE_ME"
$con = New-Object System.Data.SqlClient.SqlConnection($cs); $con.Open()
$cmd = $con.CreateCommand()
$cmd.CommandText = @'
SET NOCOUNT ON;
SELECT ID, Name COLLATE Latin1_General_BIN2 AS Name FROM dbo.Game_Map
WHERE Name COLLATE Latin1_General_BIN2 LIKE N'%[' + NCHAR(0x1EA0) + N'-' + NCHAR(0x1EF9) + N']%'
   OR Name COLLATE Latin1_General_BIN2 LIKE '%[' + NCHAR(0x011E) + NCHAR(0x011F) + NCHAR(0x015E) + NCHAR(0x015F) + N']%'
ORDER BY ID;
'@
$rd = $cmd.ExecuteReader()
$plano = New-Object System.Collections.ArrayList
while ($rd.Read()) {
    $id = $rd.GetValue(0); $nome = [string]$rd.GetValue(1)
    $novo = Traduz-Mapa $nome
    if ($novo -and $novo -ne $nome -and $novo.Length -le 50) {
        [void]$plano.Add([pscustomobject]@{ ID=$id; Antigo=$nome; Novo=$novo })
    }
}
$rd.Close()
Write-Host "Mapas a traduzir agora: $($plano.Count)"

$stamp = (Get-Date -Format 'yyyyMMdd_HHmmss')
$bk = "Backup_PTBR_MAPAS_$stamp"
$c1 = $con.CreateCommand(); $c1.CommandText = "SET NOCOUNT ON; SELECT * INTO [$bk] FROM dbo.Game_Map;"
[void]$c1.ExecuteNonQuery()

$tx = $con.BeginTransaction()
$u = $con.CreateCommand(); $u.Transaction = $tx
$u.CommandText = "UPDATE dbo.Game_Map SET Name=@novo WHERE ID=@id AND Name=@antigo"
$ok = 0
try {
    foreach ($r in $plano) {
        [void]$u.Parameters.Clear()
        [void]$u.Parameters.Add('@id',[System.Data.SqlDbType]::Int);         $u.Parameters['@id'].Value = $r.ID
        [void]$u.Parameters.Add('@antigo',[System.Data.SqlDbType]::NVarChar); $u.Parameters['@antigo'].Value = $r.Antigo
        [void]$u.Parameters.Add('@novo',[System.Data.SqlDbType]::NVarChar);   $u.Parameters['@novo'].Value = $r.Novo
        [void]$u.ExecuteNonQuery(); $ok++
    }
    $tx.Commit(); Write-Host "COMMIT - atualizados: $ok"
} catch { $tx.Rollback(); Write-Host "ROLLBACK: $($_.Exception.Message)" }

$v = $con.CreateCommand()
$v.CommandText = @'
SET NOCOUNT ON;
SELECT COUNT(*) FROM dbo.Game_Map
WHERE Name COLLATE Latin1_General_BIN2 LIKE N'%[' + NCHAR(0x1EA0) + N'-' + NCHAR(0x1EF9) + N']%'
   OR Name COLLATE Latin1_General_BIN2 LIKE '%[' + NCHAR(0x011E) + NCHAR(0x011F) + NCHAR(0x015E) + NCHAR(0x015F) + N']%';
'@
Write-Host "Mapas ainda em outro idioma: $($v.ExecuteScalar())"
$con.Close()

$sb = New-Object System.Text.StringBuilder
foreach ($r in $plano) { [void]$sb.AppendLine("$($r.Antigo)`t-> $($r.Novo)") }
[System.IO.File]::WriteAllText("$tmp\mapas_aplicados2.txt", $sb.ToString(), $enc)
Write-Host "Amostra: mapas_aplicados2.txt"