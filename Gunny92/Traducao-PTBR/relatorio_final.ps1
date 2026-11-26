$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Data
$tmp = 'C:\Users\Fabricio\AppData\Local\Temp\opencode'
$enc = New-Object System.Text.UTF8Encoding($false)

$tabelas = @(
  @('Shop_Goods','Name'), @('Pet_Template_Info','Name'), @('Cloth_Property_Template','Name'),
  @('NPC_Info','Name'), @('Game_Map','Name'), @('Achievement','Title'), @('Mission_Info','Name'),
  @('Quest','Title'), @('Shop_Type','Name'), @('New_Title','Name'), @('Consortia_Badge','BadgeName'),
  @('God_Card','Name'), @('Card_Info','Name'), @('DailyLeagueLevel','Name'), @('Pet_Skill_Info','Name'),
  @('EliteGame_Award','Name'), @('Event_Live','Name'), @('Fair_Battle_Reward_Temp','Title'),
  @('Pve_Info','Description'), @('Daily_Award','Name'), @('HotSpringRoom','Name')
)

$cs = "Data Source=localhost;Initial Catalog=Db_Tank41_Gunny92;User ID=sa;Password=CHANGE_ME"
$con = New-Object System.Data.SqlClient.SqlConnection($cs); $con.Open()

$sb = New-Object System.Text.StringBuilder
[void]$sb.AppendLine("TABELA".PadRight(26) + "LINHAS".PadLeft(7) + "VN/TR".PadLeft(7) + "  %PT-BR")
[void]$sb.AppendLine(('-' * 56))
$totGeral = 0; $badGeral = 0

foreach ($t in $tabelas) {
    $tab = $t[0]; $col = $t[1]
    $chk = $con.CreateCommand()
    $chk.CommandText = "IF OBJECT_ID('dbo.$tab') IS NOT NULL AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.$tab') AND name='$col') SELECT 1 ELSE SELECT 0"
    if ([int]$chk.ExecuteScalar() -eq 0) { continue }
    # padrao CORRETO de deteccao (inclui I-dot e i-ponto do turco)
    $PAT = "[$col] COLLATE Latin1_General_BIN2 LIKE N'%[' + NCHAR(0x1EA0) + N'-' + NCHAR(0x1EF9) + N']%'
        OR [$col] COLLATE Latin1_General_BIN2 LIKE '%[' + NCHAR(0x011E) + NCHAR(0x011F) + NCHAR(0x015E) + NCHAR(0x015F) + NCHAR(0x0130) + NCHAR(0x0131) + N']%'"
    $chk2 = $con.CreateCommand()
    $chk2.CommandText = @"
SET NOCOUNT ON;
SELECT COUNT(*),
 SUM(CASE WHEN $PAT THEN 1 ELSE 0 END)
FROM dbo.$tab WHERE [$col] IS NOT NULL AND LEN(LTRIM(RTRIM([$col]))) > 0;
"@
    $rd = $chk2.ExecuteReader()
    if ($rd.Read()) {
        $tot = [int]$rd.GetValue(0)
        $bad = if ($rd.IsDBNull(1)) { 0 } else { [int]$rd.GetValue(1) }
        $totGeral += $tot; $badGeral += $bad
        $pct = if ($tot -gt 0) { [math]::Round(100 * ($tot - $bad) / $tot, 1) } else { 0 }
        [void]$sb.AppendLine($tab.PadRight(26) + $tot.ToString().PadLeft(7) + $bad.ToString().PadLeft(7) + ("  {0}%" -f $pct))
    }
    $rd.Close()
}
[void]$sb.AppendLine(('-' * 56))
[void]$sb.AppendLine("TOTAL".PadRight(26) + $totGeral.ToString().PadLeft(7) + $badGeral.ToString().PadLeft(7) +
  ("  {0}%" -f [math]::Round(100*($totGeral-$badGeral)/$totGeral,1)))
[System.IO.File]::WriteAllText("$tmp\RELATORIO-FINAL.txt", $sb.ToString(), $enc)
$con.Close()
Write-Host "Relatorio final gravado em RELATORIO-FINAL.txt"