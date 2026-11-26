# Validação de salas Elite

## Correções atuais

- A faixa suportada é **20–100**, inclusive; valores abaixo de 20 e acima de 100 são rejeitados.
- O grupo 1 é **20–40** e o grupo 2 é **41–100**. O valor de grupo do protocolo permanece 1/2; não há novos IDs nem alteração de protocolo.
- A validação é aplicada na **criação**, **entrada**, **setup** e no **pacote** da sala.
- Quando o evento está fechado, a criação é rejeitada; o fluxo não abre o evento automaticamente.
- Score e Champion usam os mesmos bits/subcomandos existentes; o SWF não foi recompilado. Os nomes antigos de assets Flash
  (`between30_40`/`between41_50`) são mantidos como fallback visual porque os recursos gráficos originais
  ainda exibem esses rótulos.
- O ranking XML filtra jogadores para 20–100 e pagina a fonte inteira antes de separar os grupos.

## Limitações

- Ainda não há teste end-to-end nem servidor ativo para validação integrada.
- Não usar comando administrativo para abrir a sala; a abertura deve seguir o fluxo normal autorizado.
- O código legado `ExerciseMgr`/conectores ainda contém estado Champion paralelo; o fluxo principal permanece
  em `EliteGameMgr`. A entrada principal remove duplicidade entre os dicionários G3/G4, mas a convergência
  completa do legado exige validação em ambiente integrado.
- Sem novos assets, os botões usam imagens legadas como fallback de IDs visuais legados; o SWF não foi recompilado,
  embora a lógica e os intervalos sejam 20–40 e 41–100. Não foram introduzidos novos IDs visuais, IDs de protocolo
  ou subcomandos.
