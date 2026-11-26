---
description: Diagnostica e repara Gunny92 com testes e plano de extracao SWF, em etapas
agent: gunny-local
---
Objetivo conhecido: manter D:\Gunny92 funcionando, corrigir apenas erros COMPROVADOS, gerar relatório de erros encontrados/corrigidos e extrair recursos SWF de cópias organizadas para tradução pt-BR.

FASE ZERO (bloqueante): use `read` para abrir D:\Gunny92\gameSrc\Game.Server\Game.Server.csproj e `glob` para listar *.sln dentro de gameSrc. Apresente 2 evidências reais (nome do framework e caminho encontrado). Não use execute ou filesystem. Se falhar, pare e informe falha concreta; não tente corrigir o jogo ainda.

FASE 1: inventariar serviços, launcher, config, recursos SWF, registros existentes e testes seguros. Não imprimir segredos. Há relatório anterior de MSBuild com 0 erros e 392 warnings; só assuma o que confirmar em execução atual. Produzir documentação ERROS_ENCONTRADOS.md separando confirmado, risco e suspeita.

FASE 2: para cada erro comprovado, antes de modificar: identificar arquivo/linha, motivo, teste reproduzível, realizar backup com timestamp, solicitar aprovação se necessário, fazer UMA alteração pequena, executar teste e registrar ERROS_CORRIGIDOS.md com evidência/resultado/rollback. Nunca alterar banco, DLLs em execução ou configurações públicas sem aprovação.

FASE 3: levantar SWFs; executar ferramenta de inventário quando disponível; exportar de cópias com JPEXS FFDec se instalado. Estruturar por SWF de origem e tipo de recurso; criar catálogo CSV com original/hash/asset_id/tipo/caminho/status/tradução proposta. NÃO traduzir diretamente nos arquivos SWF e não misturar recursos de origens diferentes. Se FFDec não existir, informar caminho oficial e bloquear apenas a extração.

Não tente tudo de uma vez. Execute agora APENAS a FASE ZERO; retorne evidências reais e o próximo passo. Se duas tentativas de ferramenta falharem, interrompa.
