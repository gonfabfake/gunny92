# Análise `consortion.swf` (DDTank UI module)

## 1) Resumo executivo
- **Arquivo:** `D:\Gunny92\Flash\ui\spain\swf\consortion.swf` (388.743 bytes, 2026-11-09 22:51:08, CWS compressed, AS3).
- **Natureza:** **biblioteca de assets/símbolos** do módulo de UI "consortion" (não é aplicação standalone). Contém 1 frame, 1 `DoABC2`, 1 `SymbolClass` com **80 classes exportadas**, todas no namespace `asset.*` (ex.: `asset.building.*`, `asset.consortion.*`, `asset.memberItem.*`, `asset.eventItem.*`, `asset.placardAndEvent.*`, `asset.conortionTask.*`). Conteúdo predominante: `DefineBitsLossless/2` e `DefineBitsJPEG3` (bitmaps) e poucos `DefineSprite` wrappers; sem timeline/lógica de aplicação.
- **Relação com XML:** `D:\Gunny92\Flash\ui\spain\xml\xml\xml\consortion.xml` (`<style name="consortion" ... source="ui/spain/swf/consortion.swf">`) referencia esses linkages em `resourceLink`/skins de componentes (ex.: `asset.consortion.level1..10`, `asset.memberList.*`, `asset.placardAndEvent.*`, `asset.building.*`). O módulo é carregado dinamicamente por `UIModuleLoader` (nome `consortion`).
- **Relação com código AS3:** lógica em `D:\Gunny92\flashbaseSrc\src\consortion\` (`ConsortionControl/Model`, views como `selfConsortia.*`, `club.*`, analyzers, data) **não está embutida** neste SWF; é compilada no `EasyGunny.swc` por `flashbaseSrc/build.xml` (compc, `include-sources src/*`). **Não há `.fla/.xfl` nem target que gere `consortion.swf`** no repositório.
- **Originais não modificados.** Análise/exports salvos em `D:\Gunny92\_consortion_analysis\`.

## 2) Inspeção (FFDec CLI v26.2.1)
Comandos usados (outputs em `_consortion_analysis\`):
- `ffdec-cli.exe -dumpSWF consortion.swf > consortion_dumpSWF.txt`
- `ffdec-cli.exe -dumpAS3 consortion.swf > consortion_dumpAS3.txt`
- Listagem de tags: `DefineSceneAndFrameLabelData` (1 cena/frame), muitos `DefineBits*` (chid 1..80), `DoABC2` (tag 84), `SymbolClass` (tag 85, 80 símbolos), `ShowFrame`.

Achados principais do dump:
- `SymbolClass` mapeia linkages `asset.*` (80 entradas) — biblioteca de símbolos exportados para uso pelo runtime/UI.
- Export de scripts gera classes como `public dynamic class <name> extends BitmapData` (pacote `asset.*`), confirmando símbolos de imagem.

## 3) Exports realizados (`D:\Gunny92\_consortion_analysis\exports\`)
- `scripts\scripts\asset\**\*.as` + `scripts\_assets\*`: **80 classes AS3** de símbolos `BitmapData` com `[Embed(source="/_assets/...")]` — base mais útil para recompilar uma biblioteca de assets.
- `images\`: **80 bitmaps** extraídos (PNG/JPG).
- `shapes\`, `sprites\`: sem conteúdo gráfico relevante adicional (ativos são majoritariamente bitmaps).
- `frames\1.png`: render do frame 1 (quase vazio).
- `fla\consortion.fla` (~984 KB) + `fla\asset\**\*.as`: FLA gerado com stubs de símbolos (pacote `asset.*`).
- `xfl\consortion.fla` + `xfl\asset\**\*.as`: gerado via `-format fla:xfl -export fla ...` (nesta versão FFDec produziu `.fla`/estrutura similar; utilizável como ponto de partida).

Cópias auxiliares: `consortion.xml.copy.txt`.

## 4) Comparação com módulos semelhantes
| SWF | Tamanho | Frames | DoABC2 | DefineSprite | Símbolos (SymbolClass) | Observação |
|---|---:|---:|---:|---:|---:|---|
| `consortion.swf` | 388.743 | 1 | 1 | (poucos wrappers) | 80 (`asset.*`) | Assets UI consórcio principal |
| `consortionclub.swf` | 135.824 | 1 | 1 | 1 | 36 (`asset.club.*`, `asset.createConsortionFrame.*`, `asset.consortion.BG`) | Lista/criação/convites de consórcio |
| `consortionii.swf` | 615.953 | 1 | 1 | vários | 156 (`asset.chairmanChannel.*`, `asset.consortiaii.*`, `asset.consortion.*` bank/jobManage/shop/skill/task/upgrade...) | Consórcio II (módulo maior) |

Padrão: SWFs de módulo UI = **bibliotecas de assets linkados** (`asset.*`) + bytecode mínimo das classes de símbolo, carregadas junto ao XML de estilo; lógica AS3 reside no codebase/SWC.

## 5) Viabilidade: `.fla` / configuração de compilação para gerar `consortion.swf`

### A) Republicar a partir do FLA exportado (caminho mais direto para assets)
1. Fazer backup do original `Flash\ui\spain\swf\consortion.swf`.
2. Abrir `D:\Gunny92\_consortion_analysis\exports\fla\consortion.fla` (ou `exports\xfl\consortion.fla`) no Adobe Animate/Flash Pro.
3. Conferir na Library os símbolos com **linkage/export AS3** exatamente `asset.*` e classe base adequada (BitmapData quando aplicável) — o `consortion.xml` e o runtime dependem desses nomes.
4. Document/Publish: AS3, 1 frame, destino SWF módulo; publicar e validar no cliente (visual e carregamento via `UIModuleLoader`).

**Risco/ajustes:** decompilação pode alterar compressão, qualidade, 9-slice ou metadados; pode exigir correções manuais antes de substituir o SWF publicado.

### B) Scaffold de recompilação por código (proposto)
Criado em `D:\Gunny92\tools\consortion_rebuild\`:
- `build_consortion_assets.bat` — compila com `mxmlc` (Flex 4.6.0) uma biblioteca SWF a partir de classes com `[Embed]`.
- `consortion.as3proj` — projeto FlashDevelop (template) apontando para `src/`.
- `README.txt` — passos para copiar `exports\scripts\scripts\asset` → `src\asset` e `exports\scripts\_assets` → `src\_assets` e ajustar includes.

**Limitação:** gera uma biblioteca de assets reconstruída (linkages), mas equivalência binária/visual ao original não é garantida sem validação. Não incorpora a lógica `flashbaseSrc` (que já está no SWC).

### C) Build existente (`flashbaseSrc`)
- `flashbaseSrc/build.xml` (compc/FLEX_HOME) produz apenas `lib/EasyGunny.swc`. O pipeline original dos SWFs de módulo UI (arte/FLA) não está presente; com o material disponível, (A) ou (B) são os caminhos acionáveis.

## 6) Limitações
- Sem `.fla/.xfl` original nem target de build para `consortion.swf`; reconstrução fiel depende de republicação/ajuste manual do export.
- Exports são derivados; **SWFs publicados originais intactos**.
- `exports\scripts` contém `[Embed]` com caminhos `/_assets/...` (gerados pelo FFDec) — para recompilar, copiar/ajustar estrutura de `_assets` conforme scaffold.
- Possíveis diferenças de encoding em alguns nomes exibidos no dump texto de `consortionii` (verificar linkages no FFDec GUI/FLA).
- Validação final requer teste no cliente (carregamento do módulo + UI conforme `consortion.xml`).
