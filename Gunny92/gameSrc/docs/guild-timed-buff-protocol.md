# Guild timed buff — pacote pretendido e estado verificado

> Os campos abaixo descrevem o contrato proposto, não funcionalidade confirmada no cliente publicado ou no servidor em execução. O source server builda, mas não foi deployed nem reiniciado. O cliente AS3 foi editado; o SWF publicado tem hash igual ao backup antigo e não contém a nova UI. Falta Flex Ant/`FLEX_HOME` para publicar o cliente.

## Cliente → Game.Server

- Opcode: `129` (consortia).
- Subcode pretendido: `32`, lido como `Int32` pelo `ConsortiaLogicProcessor`; não afirmar roteamento funcional ao handler no servidor implantado.
- Payload: `action: byte`, `tier: byte`.
- `action = 0`: consulta; `tier` é ignorado.
- `action = 1`: ativa o tier informado (1–9).

## Game.Server → cliente

Resposta proposta: opcode `129`, subcode `32` (byte), seguido de `action: byte`, `tier: byte`, `expiresAt: DateTime`, `active: bool`, `guildLevel: int`, `guildContribution: int`. Ordem, tipos e tratamento de falha ainda precisam ser validados com o cliente efetivamente publicado.

## Persistência e autenticação

`dbo.GuildTimedBuff` foi criada em `Db_Tank41_Gunny92`, após backup full em `D:\Gunny92\backups\guild_timed_buff_pre_migration_20261109_224647\Db_Tank41_Gunny92.bak`; `RESTORE VERIFYONLY` passou. Não há linhas ativadas. A presença da tabela não comprova operação transacional nem ativação em runtime.

## Distribuição e combate

O broadcast/relay abaixo é comportamento pretendido, não estado confirmado como deployed.

Login e aplicação em combate também não devem ser tratados como operacionais até confirmação de deploy e teste de ponta a ponta. Builds source server passam, mas o código não foi deployed nem reiniciado.

Os arquivos com alterações locais prévias foram copiados para `backups/guild-timed-buff-20261109-212312/` e `backups/guild-timed-buff-20261109-212418/` antes das edições feitas nesta etapa. Não foram executados testes contra banco real nem a migration.
