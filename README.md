# Gunny92 + flashbaseSrc

Repositório com o código-fonte do servidor e do cliente do jogo DDTank (pasta `Gunny92`) e com os fontes ActionScript 3 do cliente Flash (`flashbaseSrc`).

O foco deste repositório é **código, configuração e documentação**. Assets pesados e artefatos gerados não fazem parte do conteúdo versionado (veja a seção "O que NÃO está incluído").

## Estrutura de pastas

- `Gunny92/gameSrc`: solução C# .NET (`GunLegends.sln`), servidores Center/Fighting/Road, lógica de jogo e camada de dados.
- `Gunny92/Server`: configurações de deploy dos serviços (center, fight, road).
- `Gunny92/GM`: painel e ferramentas GM em C#.
- `Gunny92/Request`: front-end ASP.NET (login, cadastro, renomeação, etc.).
- `Gunny92/Flash`: XMLs e configurações do cliente.
- `Gunny92/HelperV1.1`: ferramenta WinForms.
- `Gunny92/launcher_base`: launcher em Electron (apenas código).
- `Gunny92/Resource.Server`: XMLs e `index.php` (assets não incluídos).
- `Gunny92/tools` e `Gunny92/Traducao-PTBR`: scripts de operação e de tradução.
- `flashbaseSrc`: projeto ActionScript 3 (`src/`, `lib/`, `build.xml`, `asconfig.json`).

## O que NÃO está incluído

Não estão versionados neste repositório:

- imagens, sons e arquivos SWF;
- mapas;
- bancos de dados;
- binários compilados (DLL/EXE);
- backups e logs do Gunny92.

O objetivo é preservar apenas código, configuração e documentação. Esses artefatos devem ser obtidos ou gerados localmente de acordo com o ambiente de cada um.

## Como compilar

### Gunny92

Abra a solução no Visual Studio (projeto .NET Framework) e compile:

```
Gunny92/gameSrc/GunLegends.sln
```

### flashbaseSrc

Use Apache Ant com o `build.xml`, ou o `asconfig.json` (AS3 / compilador ActionScript).

## Segurança

As credenciais encontradas nos arquivos de configuração foram substituídas por `CHANGE_ME`. Configure as senhas e strings de conexão localmente e nunca faça commit de segredos.

## Aviso sobre licenças

Parte do código deriva de bases de terceiros (gunny-project, GM.Service, Streetank). Verifique licenças e direitos antes de reutilizar ou redistribuir.

---

Data de importação: 2026-11-26
