# Ativação de honor da guilda — contrato bloqueado

## Status global

Não há contrato implementável validado para ativação de honor. O `TryActivate` do repository está totalmente negado por rights; não deve efetuar débito nem persistência. O `GuildHonorActivationService` é abstrato e não está conectado a repository nem a publisher. O caminho de login também é no-op. A tabela `dbo.GuildTimedBuff` foi criada em `Db_Tank41_Gunny92`, sem linhas ativadas; a existência da tabela não remove esse bloqueio.

O comportamento pretendido abaixo é apenas requisito futuro, não contrato atualmente atendido:

- débito de Gold e persistência do honor na mesma transação;
- sucesso somente após `COMMIT`, sem efeitos parciais em caso de falha;
- publicação aos membros somente após commit, com refresh no login quando necessário.

## Bloqueio de schema e direitos

Este checkout não confirma tabela/coluna autoritativa da guilda, armazenamento e ledger de Gold, identidade pagadora, rotinas existentes ou direitos que autorizariam a operação. Nenhum nome físico, parâmetro SQL, procedure ou permissão pode ser presumido a partir de interfaces ou migrations preparadas.

O banco alvo já recebeu a criação de `dbo.GuildTimedBuff`, após full backup `D:\Gunny92\backups\guild_timed_buff_pre_migration_20261109_224647\Db_Tank41_Gunny92.bak`; `RESTORE VERIFYONLY` passou. Não há linhas ativadas. Isso registra o estado verificado e não é instrução para reaplicar migration. `20261109_guild_honor_atomic_contract_gate.sql` permanece fail-closed. Não executar SQL adicional para ativação sem validar contrato e autorização.

## Requisitos antes de remover o bloqueio

1. Inspecionar o schema implantado e rotinas existentes; registrar nomes, tipos, constraints, semântica do saldo/ledger, conta debitada e regras de direitos.
2. Definir uma operação transacional única no repository, com serialização de concorrência, validação de saldo, lançamento no ledger oficial e persistência de tier/expiração.
3. Verificar resultados/linhas afetadas e retornar sucesso somente após commit; em falha, rollback integral. Definir deadlock, retry e idempotência segundo as regras existentes.
4. Integrar concretamente o service ao repository e o publisher somente após commit; validar protocolo/payload do cliente independentemente antes de registrar handler e definir refresh de login.
5. Revisar e testar em ambiente apropriado cenários de saldo insuficiente, concorrência, falha entre escritas, rollback e confirmação pós-commit. Só então planejar migration/deploy.

## Não fazer

- Não contornar a negação de rights do `TryActivate` nem presumir autorização.
- Não atualizar saldo em cache nem inventar tabela/coluna de Gold ou ledger.
- Não alterar schema, ledger ou procedures com base em suposições.
- Não executar o gate, a migration preparada de timed buff ou SQL desta preparação.
- Não registrar/bindar handler antes da confirmação independente do payload e resposta do protocolo.

## Registro de documentação

Antes desta edição foram criadas cópias datadas dos documentos Guild e READMEs de migration. Builds do source server passam, mas o código não foi deployed nem reiniciado. O cliente AS3 foi editado, porém o SWF publicado tem hash igual ao backup antigo e não contém a UI nova; falta Flex Ant/`FLEX_HOME`. Esta atualização foi exclusivamente documental; não executou SQL, build ou deploy.
