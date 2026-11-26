# GuildSkillLevel

## Estado pós-checkpoint e relação com o modelo existente

O módulo de runtime (helper, repository, properties e integração de combate) foi retirado por estar parcial e sem login, UI ou upgrade integrado. Permanecem apenas a proposta de migration e a documentação; não há recurso operacional. `GuildSkillLevel` é o conceito de nível pretendido e deve ser distinguido de `ConsortiaInfo.SkillLevel`, campo legado independente. Não reutilizar nem alterar implicitamente o significado de `ConsortiaInfo.SkillLevel`.

## Requisitos pretendidos

- O nível e os efeitos são guild-wide, compartilhados por todos os membros.
- HP recebe +1% por nível, até 9% no nível 9.
- Attack, Defence, Agility e Luck recebem +3% por nível, até o máximo de 12%.
- O nível e os efeitos devem ser exibidos a todos os membros da guilda.

Isso descreve o requisito pretendido, não código existente. A UI e sua integração não estão implementadas; não implementar UI nesta etapa.

## Persistência e migration

Há uma migration proposta em `database/migrations/20261109_create_guild_skill_level.sql`; ela **não foi executada**. O uso de `INT` para a chave de guilda é uma suposição: `ConsortiaID` é `int` em C#, mas o tipo físico da coluna permanece desconhecido. Antes de implementar ou executar migration, definir custo, permissão/autorização e protocolo, e confirmar o schema real e o tipo físico da chave.

## Funcionalidades ainda ausentes ou indefinidas

- Runtime de buff (helper/repository/properties/combate), login e fluxo de upgrade foram retirados ou não estão implementados.
- UI e mecanismo para exibir nível/efeitos a todos os membros estão pendentes; não inventar protocolo/XML.
- Custo e regras de autorização/permissão estão pendentes; não assumir valores ou papéis.
- A relação com `ConsortiaInfo.SkillLevel` segue separada e não definida.

Esses pontos precisam ser definidos antes de implementar o recurso. A migration SQL é apenas proposta, não foi executada, e seu schema/tipo de chave deve ser confirmado contra o banco real.
