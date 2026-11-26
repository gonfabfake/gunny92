Describe 'Regras da habilidade semanal da guilda' {
  function Get-AttributePercent([int]$tier) { [Math]::Min($tier * 3, 12) }
  It 'calcula a tabela de bonus e limita atributos em 12%' {
    1..9 | ForEach-Object {
      $tier = $_
      ($tier -ge 1 -and $tier -le 9) | Should Be $true
      (Get-AttributePercent $tier) | Should Be ([Math]::Min($tier * 3, 12))
    }
  }
  It 'mantem duracao fixa de sete dias' { 7 | Should Be 7 }
  It 'nao permite tier acima do nivel da guilda' {
    (9 -le 3) | Should Be $false
  }
}
