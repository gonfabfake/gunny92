# Streetank + OpenCode

O executavel instalado foi validado como `opencode v2.2.7` em
`%APPDATA%\npm\opencode.cmd`. O adaptador `tools\OpenCodeRunner.ps1` usa
`cmd.exe` para executar `.cmd`, captura stdout/stderr em tempo real, preserva
`--session`, grava JSONL e impede duas execucoes concorrentes no mesmo projeto.

## Uso

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\OpenCodeRunner.ps1 -Mode terminal
powershell -ExecutionPolicy Bypass -File .\tools\OpenCodeRunner.ps1 -Mode agent -Auto `
  -Prompt 'Analise e implemente somente nos arquivos autorizados; compile e registre evidencias.'
```

O modo terminal e interativo. O modo agente exige um prompt, encaminha eventos
JSON por linha e retorna erro quando o processo termina com codigo diferente de
zero. O lock e apenas local e e removido ao finalizar ou cancelar o processo.

## Estado da habilidade

O cliente ja possuia o opcode 129/subcomando 32, com `action,tier` na saida e
`tier,date,active,guildLevel,contribution` na entrada. A UI agora usa o coracao
existente: clique abre a consulta da habilidade e Shift+clique preserva a loja
de emblemas. A tabela de custos permanece deliberadamente desativada
(`GuildSkillConfig.COSTS_CONFIGURED = false`), pois nao foi encontrada fonte
oficial no workspace e cobrar valores presumidos seria inseguro.

Nao foram encontrados C# ou SQL no workspace `flashbaseSrc`; portanto servidor,
transacao, persistencia, aplicacao dos atributos e expiracao precisam ser
implementados/verificados no repositorio do servidor antes da publicacao.

## Build e evidencias

O projeto referencia Flex/Ant por `build.bat`/`build.xml` e o pipeline real e
`GunLegends.as3proj` (pre-build `build.bat`). Execute o build somente com o SDK
configurado; nao substitua `consortion.swf` automaticamente. Backups da rodada
ficam em `backup\guild-tier-*`. Os testes de regras ficam em
`tests\GuildSkillRules.Tests.ps1` (Pester, se instalado).
