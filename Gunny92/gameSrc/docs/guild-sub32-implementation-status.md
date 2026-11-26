# Subcódigo 32 — status global de implementação

## Estado atual

O cliente AS3 foi editado, mas o SWF publicado tem hash idêntico ao backup antigo; portanto, o SWF publicado não inclui a nova UI. A compilação/publicação do cliente está bloqueada pela ausência de Flex Ant/`FLEX_HOME`. Não presumir que o protocolo sub32 está disponível no cliente publicado.

O caminho de login/compatibilidade permanece no-op: não carrega nem atualiza o buff de guilda. A presença de classes auxiliares não implica integração em runtime.

O `GuildHonorActivationService` é abstrato e não está conectado a repository nem a publisher. O `TryActivate` do repository é totalmente negado por direitos: não existe contrato de schema/SQL validado que permita débito e persistência atômicos. Nenhuma ativação pode ser considerada implementada.

## Migration, backups e build

A tabela `dbo.GuildTimedBuff` foi criada em `Db_Tank41_Gunny92`. Antes da alteração foi feito o backup full `D:\Gunny92\backups\guild_timed_buff_pre_migration_20261109_224647\Db_Tank41_Gunny92.bak`; `RESTORE VERIFYONLY` passou. Não há linhas ativadas. A criação do schema não representa funcionalidade de ativação nem valida o contrato transacional.

Builds do source server passam. O código do servidor não foi deployed nem reiniciado. O registro foi precedido por cópias datadas dos documentos pertinentes; isso não altera o estado funcional nem comprova integração/runtime.

## Limites e próximo passo

Embora a tabela exista, não há linhas ativadas nem confirmação de handler registrado, fluxo funcional de login, persistência autorizada, publicação pós-commit ou implantação do servidor. Antes de ativar o recurso, confirmar payload/resposta do cliente publicado e schema/regras de direitos; então definir contrato transacional real e integração de service, repository e publisher. Falta Flex Ant/`FLEX_HOME` para publicar o cliente. Esta atualização é somente documental.
