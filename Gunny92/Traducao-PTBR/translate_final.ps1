<#
    Motor FINAL de traducao Vietinês/Turco -> PT-BR (DDTank BR).
    - Cobertura medida em CARACTERES (nao posicoes): evita falso 100%.
    - Trava de seguranca: so libera o item se o resultado nao contiver
      nenhum caractere vietnamita, turco ou chineso.
#>
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Data
$tmp = 'C:\Users\Fabricio\AppData\Local\Temp\opencode'
$enc = New-Object System.Text.UTF8Encoding($false)

# ---------------- indice (une os dois dicionarios) ----------------
$index = @{}
foreach ($fn in @("$tmp\dic_vn_pt.txt", "$tmp\dic_extra.txt", "$tmp\dic_lote4.txt", "$tmp\dic_lote5.txt", "$tmp\dic_lote6.txt", "$tmp\dic_lote7.txt", "$tmp\dic_lote8.txt")) {
    if (-not (Test-Path $fn)) { continue }
    foreach ($l in [System.IO.File]::ReadAllLines($fn, $enc)) {
        $l = $l.Trim()
        if ($l -eq '' -or $l.StartsWith('#')) { continue }
        $p = $l -split "`t"
        if ($p.Count -lt 2) { continue }
        $term = $p[0].Trim(); $dest = $p[1].Trim()
        if ($term -eq '' -or $dest -eq '') { continue }
        $prio = 1
        if ($p.Count -ge 3) { [void][int]::TryParse($p[2].Trim(), [ref]$prio) }
        $key = $term.ToLower()
        if ($index.ContainsKey($key)) {
            if ($prio -gt $index[$key].P) { $index[$key] = [pscustomobject]@{ D=$dest; P=$prio } }
        } else {
            $index[$key] = [pscustomobject]@{ D=$dest; P=$prio }
        }
    }
}
Write-Host "Dicionario: $($index.Count) termos"

$maxWords = 1
foreach ($k in $index.Keys) {
    $w = ($k -split '\s+').Count
    if ($w -gt $maxWords) { $maxWords = $w }
}

# ---------------- deteccao de idiomas proibidos no resultado ----------------
function TemEstrangeiro([string]$s) {
    foreach ($ch in $s.ToCharArray()) {
        $c = [int]$ch
        if ($c -ge 0x1EA0 -and $c -le 0x1EF9) { return $true }   # vietnamita
        if (@(0x011E,0x011F,0x015E,0x015F,0x0130,0x0131) -contains $c) { return $true } # turco
        if ($c -ge 0x4E00 -and $c -le 0x9FFF) { return $true }   # chines
        if ($c -ge 0x3040 -and $c -le 0x30FF) { return $true }   # japones
    }
    return $false
}

$SEP = '[^\p{L}\p{N}]'

# ---------------- traducao ----------------
function Translate-Name([string]$name) {
    if ([string]::IsNullOrWhiteSpace($name)) { return $null }
    $parts = [regex]::Split($name, '([\s\-_.:,;|/\\+]+)')
    $out = New-Object System.Text.StringBuilder
    $matchedChars = 0; $totalChars = 0
    $i = 0
    while ($i -lt $parts.Count) {
        if ($parts[$i] -match $SEP) { [void]$out.Append($parts[$i]); $i++; continue }

        $bestP = -1; $bestLen = 0; $bestDest = $null; $bestEnd = $i; $bestChars = 0
        for ($len = [Math]::Min($maxWords, $parts.Count - $i); $len -ge 1; $len--) {
            $words = @(); $j = $i; $ok = $true; $chars = 0
            for ($w = 0; $w -lt $len; $w++) {
                while ($j -lt $parts.Count -and $parts[$j] -match $SEP) { $j++ }
                if ($j -ge $parts.Count -or $parts[$j] -match $SEP) { $ok = $false; break }
                $words += $parts[$j]; $chars += $parts[$j].Length; $j++
            }
            if (-not $ok) { continue }
            $key = ($words -join ' ').ToLower()
            if ($index.ContainsKey($key)) {
                $e = $index[$key]
                if ($e.P -gt $bestP) { $bestP=$e.P; $bestLen=$len; $bestDest=$e.D; $bestEnd=$j; $bestChars=$chars }
            }
        }

        if ($bestDest -ne $null) {
            [void]$out.Append($bestDest)
            $matchedChars += $bestChars
            $i = $bestEnd
        } else {
            # token sem caractere estrangeiro (numero, sigla, "Lv2", "Super")
            # nao precisa de traducao -> conta como coberto
            [void]$out.Append($parts[$i])
            if (TemEstrangeiro $parts[$i]) { $totalChars += $parts[$i].Length }
            else { $matchedChars += $parts[$i].Length }
            $i++
        }
    }

    $res = $out.ToString()
    $cov = if (($matchedChars + $totalChars) -gt 0) { [math]::Round($matchedChars / ($matchedChars + $totalChars), 3) } else { 0 }

    # filtro de qualidade: rejeita palavra repetida adjacente ("Amor Amor Simples")
    $dw = [regex]::Matches($res.ToLower(), '[\p{L}\p{N}]+') | ForEach-Object { $_.Value }
    $temDup = $false
    for ($k = 1; $k -lt $dw.Count; $k++) {
        if ($dw[$k] -eq $dw[$k-1] -and $dw[$k].Length -gt 2) { $temDup = $true; break }
    }

    $seguro = (-not (TemEstrangeiro $res)) -and (-not $temDup) -and ($res -ne $name)
    return [pscustomobject]@{
        Original=$name; Traduzido=$res; Cobertura=$cov
        Mudou=($res -ne $name); Seguro=$seguro
    }
}

# ---------------- aplica em todos os itens em outro idioma ----------------
$cs = "Data Source=localhost;Initial Catalog=Db_Tank41_Gunny92;User ID=sa;Password=CHANGE_ME"
$con = New-Object System.Data.SqlClient.SqlConnection($cs); $con.Open()
$cmd = $con.CreateCommand()
$cmd.CommandText = @'
SET NOCOUNT ON;
SELECT TemplateID, Name
FROM dbo.Shop_Goods
WHERE (Name COLLATE Latin1_General_BIN2 LIKE N'%[' + NCHAR(0x1EA0) + N'-' + NCHAR(0x1EF9) + N']%'
    OR Name COLLATE Latin1_General_BIN2 LIKE '%[' + NCHAR(0x011E) + NCHAR(0x011F) + NCHAR(0x015E) + NCHAR(0x015F) + NCHAR(0x0130) + NCHAR(0x0131) + N']%')
ORDER BY TemplateID;
'@
$rd = $cmd.ExecuteReader()
$todos = New-Object System.Collections.ArrayList
while ($rd.Read()) {
    $r = Translate-Name ([string]$rd.GetValue(1))
    if ($r) { [void]$todos.Add([pscustomobject]@{ ID=$rd.GetValue(0); Orig=$r.Original; Trad=$r.Traduzido; Cov=$r.Cobertura; Seguro=$r.Seguro }) }
}
$rd.Close(); $con.Close()

$aplicaveis = @($todos | Where-Object { $_.Seguro -and $_.Cov -ge 0.999 })
$parciais    = @($todos | Where-Object { $_.Seguro -and $_.Cov -ge 0.6 -and $_.Cov -lt 0.999 })
$rejeitados = @($todos | Where-Object { -not $_.Seguro })

Write-Host ""
Write-Host "=== RESULTADO ==="
Write-Host "  Itens em outro idioma : $($todos.Count)"
Write-Host "  APLICAVEIS (100% e limpos) : $($aplicaveis.Count)"
Write-Host "  Parciais (60-99% limpos)   : $($parciais.Count)"
Write-Host "  Rejeitados (sobrou estrangeiro) : $($rejeitados.Count)"

$sb = New-Object System.Text.StringBuilder
foreach ($r in $aplicaveis) { [void]$sb.AppendLine("$($r.ID)`t$($r.Cov)`t$($r.Orig)`t$($r.Trad)") }
[System.IO.File]::WriteAllText("$tmp\aplicar_itens.tsv", $sb.ToString(), $enc)

$sb2 = New-Object System.Text.StringBuilder
foreach ($r in $todos) { [void]$sb2.AppendLine("$($r.ID)`t$($r.Cov)`t$($r.Seguro)`t$($r.Orig)`t$($r.Trad)") }
[System.IO.File]::WriteAllText("$tmp\todas_traducoes.tsv", $sb2.ToString(), $enc)

Write-Host ""
Write-Host "aplicar_itens.tsv  ($($aplicaveis.Count) prontos para o banco)"
Write-Host "todas_traducoes.tsv (relatorio completo)"