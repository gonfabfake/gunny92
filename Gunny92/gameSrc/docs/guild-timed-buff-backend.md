# Buff temporário de guilda — backend

## Contrato pretendido

- 9 tiers; tier solicitado entre 1 e 9 e não maior que o nível atual da guilda.
- Bônus de HP = tier%; Ataque/Defesa/Agilidade/Sorte = min(3 × tier, 12) %.
- A seleção/ativação é restrita a líder ou vice-líder. A autorização deve usar o cargo do membro validado no servidor, não um ID presumido.
- Elegibilidade exige `RichesOffer > 0`. Custos por tier: honra `3.000 + 4.000 × (tier - 1)`; Gold do ativador `20.000 + 7.500 × (tier - 1)`.
- O estado ativo dura 7 dias. Enquanto `ExpiresAt > agora`, nenhuma seleção/reativação/renovação deve substituir ou estender o estado; quando expirado, uma nova ativação substitui-o.
- O estado é da guilda e seus efeitos devem abranger todos os membros, inclusive os que entrarem durante a validade.

## Persistência preparada

`dbo.GuildTimedBuff` foi criada em `Db_Tank41_Gunny92` após full backup `D:\Gunny92\backups\guild_timed_buff_pre_migration_20261109_224647\Db_Tank41_Gunny92.bak`; `RESTORE VERIFYONLY` passou. Não há linhas ativadas. A tabela não implementa débitos nem comprova operação transacional. Não repetir a migration; qualquer ativação depende de validar o contrato financeiro.

## Pacote e interfaces

O protocolo já observado para guilda é opcode `129`, com subcódigo lido como `Int32`, e handlers registrados por `[Consortia(n)]` via `IConsortiaCommandHadler`. Isso não prova que exista subcódigo livre nem contrato cliente para esse buff. Não adicionar endpoint/subcódigo inventado. A integração deve receber do cliente o tier pretendido e retornar estado/erro conforme contrato confirmado; o servidor deve carregar guilda, cargo, nível e `RichesOffer` authoritative, calcular preços, verificar expiração e persistir atomicamente. A disseminação entre processos/login e a composição no combate permanecem dependentes das interfaces existentes e precisam ser conectadas após validação do fluxo real.

## Bloqueios conhecidos

- Os procedimentos e o schema físico que debitam contribuição/honra, `RichesOffer` e Gold não foram confirmados; cobrar com métodos C# avulsos não garante atomicidade.
- O código confirma `ChairmanID`; não confirma o modelo/código de vice-líder aplicável à autorização deste recurso.
- Não está confirmado o contrato de pacote cliente nem como propagar o estado de forma consistente entre processos.

## Estado de publicação

Builds do source server passam, mas o código não foi deployed nem reiniciado. O cliente AS3 foi editado; porém o SWF publicado tem hash igual ao backup antigo e não inclui a UI nova. Falta Flex Ant/`FLEX_HOME` para publicar o cliente.
