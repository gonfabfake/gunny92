---
description: Teste controlado de leitura e ferramentas do agente local (sem alterar arquivos)
agent: gunny-local
---
Teste curto, leitura APENAS, em D:\Gunny92. Etapa 1: use `read` para abrir D:\Gunny92\gameSrc\Game.Server\Game.Server.csproj (somente primeiras linhas) e diga qual TargetFrameworkVersion encontrou. Etapa 2: use `glob` (se disponível) para encontrar D:\Gunny92\gameSrc\*.sln. Etapa 3: SE E SOMENTE SE os passos anteriores derem certo, use `bash` para executar `powershell.exe -NoProfile -Command "(Get-Location).Path"`, identificando a raiz atual. Nunca use `execute`, `filesystem` ou JavaScript solto em ferramentas de terminal. Se qualquer ferramenta estiver indisponível, reporte o nome e a mensagem EXATA e interrompa. Não invente resultados, não altere arquivos, responda em pt-BR.
