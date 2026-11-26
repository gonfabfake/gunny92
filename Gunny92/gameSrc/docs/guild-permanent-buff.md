# Buff permanente de guild

## Estado pós-checkpoint

O módulo de runtime (helper, repository, properties e integração de combate) foi retirado por estar parcial e sem fluxo de login, interface ou upgrade integrado. Não há buff guild-wide operacional no runtime. Permanecem somente a proposta de migration e esta documentação; a migration **não foi executada**.

## Requisitos pretendidos

- O nível e os efeitos são compartilhados por toda a guilda.
- HP: +1% por nível, até o máximo de 9% (nível 9).
- Attack, Defence, Agility e Luck: +3% por nível, até o máximo de 12%.
- Exibir o nível e seus efeitos a todos os membros da guilda.

Esses são requisitos pretendidos, não comportamento implementado. Não implementar UI nesta etapa.

## Persistência e implantação

Há uma migration proposta em `database/migrations/20261109_create_guild_skill_level.sql`; ela **não foi executada**. O tipo `INT` para a chave de guilda é uma hipótese: `ConsortiaID` é `int` no modelo C#, mas o tipo físico no banco não foi confirmado. Antes de implementar o runtime ou executar a migration, é necessário definir custo, permissão/autorização e protocolo, além de confirmar o schema real e o tipo físico da chave. O tipo C# não prova o tipo da coluna física.

Custos, regras de permissão e protocolo permanecem pendentes; não inventar nem inferir esses detalhes.
