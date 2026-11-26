# Relatorio de validacao (10/11/2026)

- OpenCode CLI: **evidencia real**: `opencode v2.2.7`.
- `opencode run --help`: **evidencia real**, suporta `--format json`, `--session`, `--dir` e `--auto`.
- Modelos: **evidencia real**, provedores locais/OpenAI/OpenCode listados.
- ActionScript: protocolo existente localizado em `GameSocketOut.as` e `SocketManager.as`.
- Servidor C#/banco: **bloqueio**; nenhum `.cs`, `.sln`, `.csproj` ou `.sql` existe nesta raiz.
- Build: nao executado; FLEX_HOME/Ant nao foram confirmados e nao se deve publicar SWF sem o pipeline real.
- SWF original: preservado; nenhuma publicacao foi feita.
- Custos: nao identificados; cobranca fica bloqueada no cliente ate configuracao oficial.
- Backups: `backup\guild-tier-20261110_203251`.

Os cenarios de permissao, transacao, concorrencia, persistencia, expiracao no
servidor e aplicacao dos atributos nao podem ser declarados aprovados sem o
repositorio C# e um banco de teste isolado.
