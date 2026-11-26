# Opcode 129 / subcode 32 — auditoria e bloqueios

## Resultado da auditoria (2026-11-09)

Esta etapa não implementa nem ativa o recurso. O repositório está na branch `flash` e contém grande quantidade de alterações locais, incluindo `Game.Server` e `Bussiness`; nenhuma alteração existente foi sobrescrita. A tabela `dbo.GuildTimedBuff` foi criada em `Db_Tank41_Gunny92` após full backup `D:\Gunny92\backups\guild_timed_buff_pre_migration_20261109_224647\Db_Tank41_Gunny92.bak`; `RESTORE VERIFYONLY` passou e não há linhas ativadas. Builds do source server passam, mas o código não foi deployed nem reiniciado.

## Fluxo de protocolo confirmado

- `Game.Server/Game.Server.Packets/Client/ConsortiaHandler.cs` recebe o opcode 129 e encaminha ao processador da guilda.
- `Game.Server/Game.Server.Consortia/ConsortiaLogicProcessor.cs` lê o subcódigo como `Int32`.
- `Game.Server/Game.Server.Consortia/Handle/ConsortiaHandleMgr.cs` registra automaticamente classes `IConsortiaCommandHadler` com atributo `[Consortia(n)]`.
- `ConsortiaChat.cs` (subcode 20) ilustra broadcast para os jogadores da guilda no processo local; também encaminha ao LoginServer.
- `WorldMgr.OnPlayerOnline` participa do fluxo de presença/login da guilda. É necessário confirmar o contrato de sincronização entre servidores antes de afirmar entrega a todos os membros online em múltiplos processos.

O subcode 32 ainda não está confirmado como disponível no protocolo do cliente publicado. O cliente AS3 foi editado, mas o SWF publicado tem hash igual ao backup antigo e não inclui a UI nova; falta Flex Ant/`FLEX_HOME`. O layout de resposta indicado é action `byte`, tier `byte`, end `DateTime`, active `bool`, guildLevel `int`, guildContribution `int`; deve ser validado contra cliente publicado antes de produção.

## Persistência e bloqueios

O código expõe `ConsortiaInfo.ConsortiaID` como `int` e `ConsortiaUserInfo.ConsortiaID` como `int`, então esse é o tipo coerente para a referência de guilda. O modelo `ConsortiaInfo` não contém campos de habilidade solicitados. Não foram encontradas definições SQL de tabelas/procedures em `database/` para confirmar o schema físico; os métodos de negócio existentes chamam procedures cuja implementação não está neste workspace. Portanto, não é seguro inventar tabela/colunas, nem afirmar atomicidade/rollback com procedures existentes.

`RichesOffer` existe no modelo de membro e no código de contribuição, mas seu armazenamento/semântica e a autoridade do saldo para esta compra não foram confirmados no schema/procedure disponível. Deduzir/cobrar por operação C# sem transação confirmada permitiria corrida e cobrança sem ativação ou vice-versa.

## Regras informadas que precisam ser preservadas na implementação

- 9 tiers; HP +1% por tier; demais atributos +3% por tier, com teto de 12%.
- Tier solicitado não pode exceder o nível da guilda.
- Somente líder/vice-líder; IDs de cargos não foram comprovados e precisam ser configuráveis. Não usar suposições de IDs como autorização.
- Ativação exige `RichesOffer > 0`; validade de 7 dias; renovação somente depois de expirado e substituindo a data final.
- Broadcast guildwide ao entrar online/login e na ativação/renovação.
- Operação financeira e persistência devem ser atômicas, com rollback em erro.

## Dependências para concluir com segurança

1. DDL real da tabela de guildas e das tabelas/procedures que alteram `RichesOffer`/riqueza, ou autorização para criar procedimento transacional novo após revisão do schema.
2. Custo por tier (ou aprovação da configuração proposta). Não há tabela de custos identificada no contexto; custos devem ser configuráveis e não inventados.
3. IDs reais de leader/vice no modelo de cargos, ou decisão de configuração externa explícita.
4. Contrato do cliente para subcode 32, incluindo ordem/tipos dos campos, códigos de ação e resposta para erro.
5. Definição operacional de broadcast entre processos (LoginServer/servidores de jogo) e confirmação de como o estado guilda é carregado/atualizado no login.

## Segurança operacional

Não executar SQL adicional de ativação, não reiniciar serviço, não fazer pull nem trocar branch. Antes de modificar arquivos já dirty, gerar backup `.bak` com os bytes exatos atuais e preservar as alterações. A tabela de timed buff já existe no banco mencionado, mas não há ativações e isso não valida o contrato financeiro/runtime.

## Próximo passo

Fornecer o schema/procedures relevantes e confirmar os custos, cargos e pacote do cliente. Então implementar handler, operação atômica, migration idempotente e broadcast com backups prévios dos arquivos dirty que precisarem de edição.
