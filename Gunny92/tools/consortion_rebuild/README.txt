consortion_rebuild - scaffold para reconstruir biblioteca de assets consortion.swf
(NÃO modifica SWFs originais; trabalhar em cópia/saída separada)

1) Preparar fontes (a partir dos exports FFDec):
   - Copiar D:\Gunny92\_consortion_analysis\exports\scripts\scripts\asset  -> .\src\asset
   - Copiar D:\Gunny92\_consortion_analysis\exports\scripts\_assets         -> .\src\_assets
   - As classes usam [Embed(source="/_assets/...")]. O mxmlc resolve relativo ao source-path;
     se necessário ajuste os caminhos dos Embed para "_assets/..." ou para a pasta correta.

2) Compilar (Windows, Flex SDK 4.16.1):
   - build_consortion_assets.bat  (gera .\out\consortion_assets.swf)
   - Requer C:\flex_sdk_4.16.1\bin\mxmlc.bat

3) FlashDevelop:
   - Abrir consortion.as3proj, ajustar classpaths/platform se preciso, build library.

4) Validar:
   - Conferir no FFDec/Animate que os 80 símbolos asset.* estão exportados com linkage correto.
   - Testar carregamento com consortion.xml (ui/spain/xml/xml/xml/consortion.xml) no cliente.
   - Só substituir Flash\ui\spain\swf\consortion.swf após backup e testes.

Limitações: reconstrução de biblioteca de assets (linkages/bitmaps); não garante equivalência binária
ao original (compressão, metadados). Lógica do módulo permanece em flashbaseSrc (EasyGunny.swc).
