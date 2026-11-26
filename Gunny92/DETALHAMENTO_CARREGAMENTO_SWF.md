# Gunny92 / DDTank — detalhamento do carregamento de SWF, páginas e montagem

> **Base analisada:** `D:\Gunny92` (snapshot local).  
> **Escopo:** cliente Flash/AS3 (`Flash/`, `flashbaseSrc/`), endpoints/configs (`Request/`, `Resource.Server/`, `Server/`) e launcher (`launcher_base/`).  
> **Observação importante:** o runtime original usa `Loader.loadBytes`/AVM Flash (não Flash Player externo via Ruffle no código-fonte analisado). A página web que faz o *embed* do SWF do jogo (`/play2/<token>`) é servida remotamente e **não está versionada neste workspace**; o que existe aqui comprova o bootstrap do cliente, os loaders AS3, os arquivos SWF/XML e os serviços de dados/recursos.

---

## 1. Visão geral do fluxo

```text
Launcher Electron (local)
  └─ webview abre: http://launcher.gunny92.com/play2/<token>   [fora do workspace]
       └─ página de embed carrega o preloader/jogo Flash
            └─ lê Flash/config.xml (bootstrap de URLs/idioma/features)
                 ├─ policy: crossdomain.xml
                 ├─ core AS3: ConfigParaser + PathManager + DDT.lunch/startLoad
                 ├─ StartupResourceLoader
                 │    ├─ language.txt / zhancode.txt
                 │    ├─ ui/<lang>/swf/expression.swf
                 │    ├─ módulos UI core via UIModuleLoader (ui/<lang>/swf/*.swf + config xml/zip)
                 │    └─ dados via REQUEST_PATH (*.ashx/*.xml: templates, mapas, loja, quests, pets, servidores...)
                 ├─ StateManager entra em LOGIN (ou fluxo inicial)
                 └─ navegação carrega módulos/páginas sob demanda (room, game, bag, shop...)
                      ├─ SWF de UI/módulo: símbolos + timelines no ApplicationDomain
                      ├─ UI montada por ComponentFactory + addChild nas views/estados
                      └─ assets de jogo (imagens/SWFs de mapa/bomba/living/pet/armas): SITE/Resource.Server
```

---

## 2. Entrada do jogo (como o SWF principal é aberto)

### 2.1 Launcher Electron — `launcher_base/`
| Arquivo | Papel | Evidência |
|---|---|---|
| `launcher_base/const.js` | Host do backend | `host = 'http://launcher.gunny92.com'` |
| `launcher_base/main.js` | Habilita Flash PPAPI/Pepper e cria janela de jogo | `app.commandLine.appendSwitch('ppapi-flash-path', .../flashver/<plugin>)`; `webviewTag: true`; `createPlayWindow()` carrega `windows/play.html` |
| `launcher_base/flashver/` | Plugin Pepper Flash por SO | `pepflashplayer.dll` / `libpepflashplayer.so` / `PepperFlashPlayer.plugin` (referenciado pelo `main.js`) |
| `launcher_base/windows/play.html` | Shell com WebView | `<webview id="gameContent" plugins></webview>` |
| `launcher_base/preloads/play.js` | Navega para a página do jogo com token | `webview.src = config.host + '/play2/' + localStorage.getItem('token')` |

**Conclusão:** o launcher **não** embute diretamente o `.swf` neste repositório; ele hospeda o plugin Flash e abre a rota remota `/play2/<token>`. O HTML/ASPX/PHP que contém `<object>/<embed>`/flashvars e aponta para `DDT_Loading`/`Loading`/config **não foi encontrado em `D:\Gunny92`**.

### 2.2 SWFs de boot/loading presentes em `Flash/`
- `Flash/DDT_Loading.swf` (≈8,25 MB)
- `Flash/DDT_Loading1.swf` (≈8,01 MB)
- `Flash/Loading.swf` (≈136 KB)
- Backups: `Flash/backup/DDT_Loading*.swf`
- Suporte: `audio.swf`, `shape.swf`, `shapelite.swf`, `partical.xml`, `particallite.xml`, `characterDefine.xml`, `crossdomain.xml`.

Esses arquivos são candidatos naturais ao preloader/loader embutido pela página remota, mas o *embed* exato não pode ser afirmado sem a página `/play2/<token>`.

---

## 3. Bootstrap de configuração — `Flash/config.xml`

Arquivo: `D:\Gunny92\Flash\config.xml`

### 3.1 Chaves que controlam “de onde carregar”
```xml
<FLASHSITE value="http://177.11.56.131/Flash/" />
<BACKUP_FLASHSITE value="http://177.11.56.131/Flash/" />
<USE_MD5 value="false" />
<SITE value="http://177.11.56.131/Resource.Server/" />
<REQUEST_PATH value="http://177.11.56.131/Request/" />
<LOGIN_PATH value="http://177.11.56.131/" siteName="Gunny92" />
<WEEKLYSITE value="http://177.11.56.131/Flash/" />
<POLICY_FILES><file value="http://177.11.56.131/Flash/crossdomain.xml" /></POLICY_FILES>
<LANGUAGE value="spain" />
<TRAINER_PATH value="tutorial.swf" />
<update><version from="1" to="259"><file value="flash/*"/><file value="*"/></version></update>
```

| Chave | Uso |
|---|---|
| `FLASHSITE` / `BACKUP_FLASHSITE` | Base dos SWFs/configs de UI do cliente (`ui/<lang>/...`), áudio, bombas etc.; fallback em falha/MD5 |
| `SITE` / `RESOURCE_SITE` | Base de assets de runtime (imagens/SWFs de mapa, living, pets, armas, etc.) servidos pelo Resource Server |
| `REQUEST_PATH` | APIs/dados XML/ASHX do jogo (`ServerList.ashx`, `BallList.xml`, templates, mapas, quests...) |
| `LANGUAGE` | Seleciona pacote de UI: `ui/spain/...` |
| `POLICY_FILES` | `Security.loadPolicyFile` para crossdomain |
| `MODULE`/gates (`WEEKLY`, `CIVIL`, `CHURCH`, eventos, features) | Habilita módulos/funcionalidades |

### 3.2 Quem faz o parse no AS3
- `flashbaseSrc/src/ddt/data/ConfigParaser.as` — lê nós/atributos (`FLASHSITE`, `BACKUP_FLASHSITE`, `SITE`, `REQUEST_PATH`, `LANGUAGE`, `MUSIC_LIST`, `POLICY_FILES`, gates, `DUNGEON_OPEN`...) e chama `PathManager.setup(PathInfo)`.
- `flashbaseSrc/src/ddt/data/PathInfo.as` — modelo dos campos.
- `flashbaseSrc/src/StaticConfig.as` — expõe resolução por `REQUEST_PATH`, `FlashSite`, `ResFlashSite` (inclui `getSwfPath(module)` no padrão `ui/<lang>/swf/<module>`).

---

## 4. Inicialização do cliente AS3

| Classe | Caminho | Responsabilidade |
|---|---|---|
| `DDT` | `flashbaseSrc/src/ddt/DDT.as` | Entrada lógica: `lunch/startLoad(configXml, user, pass, mode, ...)` → `ConfigParaser.paras(...)` → `PathManager.setup(...)` → `StartupResourceLoader.start(mode)`; após `CORE_SETUP_COMPLETE` configura managers e entra em `StateType.LOGIN` |
| `StartupResourceLoader` | `flashbaseSrc/src/ddt/loader/StartupResourceLoader.as` | Sequência de carga inicial (idioma, expression, módulos UI core, dados do REQUEST_PATH) |
| `PathManager` | `flashbaseSrc/src/ddt/manager/PathManager.as` | Constrói URLs/paths de UI, XML, SWF, som, mapas, armas, pets, living, bombas etc. |
| `StateManager` | `flashbaseSrc/src/ddt/manager/StateManager.as` | Troca de estados/páginas: prepara estado, transição, `root.addChild(current.getView())`, remove view anterior |
| `StateCreater` | `flashbaseSrc/src/ddt/states/StateCreater.as` | Mapeia `StateType` → view/controller e **pré-carrega módulos UI necessários** antes de instanciar o estado |

### 4.1 Sequência do `StartupResourceLoader.start(mode)`
1. `loadLanguage()` → `PathManager.getLanguagePath()` / `zhancode` (`ui/spain/language.txt`, `zhancode.txt`).
2. `loadExppression()` → `ui/spain/swf/expression.swf`.
3. `loadUIModule()` → enfileira módulos UI via `UIModuleLoader` conforme modo:
   - `NEWBIE` (1): mínimo (ex.: `TIMEBOX/awardSystem`).
   - `NORMAL` (2): core como `ROAD_COMPONENT, CORE_ICON_AND_TIP, CORE_SCALE_BITMAP, COREI, COREII, CHAT, PLAYER_TIP, LEVEL_ICON, ENTHRALL, HALL, TOOLBAR, QUEST, TIMEBOX, ACADEMY_COMMON, DDTCORESCALEBITMAP, DDT_HALLICON, WONDERFULACTIVI` (nomes lógicos; ver `UIModuleTypes`).
4. Ao completar `TIMEBOX` (marco do fluxo), dispara `CORE_LOAD_COMPLETE` e monta uma `QueueLoader` com dados de `REQUEST_PATH`/analyzers: templates/itens/loja, categorias, cards, consórcia, listas de servidor, quests, esforço, mapas/PVE/open maps, `BallList`/`BombConfig`, pets/skills/exp, VIP/server config, wonderful activity, suits/gates condicionais etc. Ao final: `CORE_SETUP_COMPLETE` (`_queueIsComplete=true`).
5. `addNotStartupNeededResource()` pré-registra módulos carregados sob demanda: `BAG, CHAT_BALL, ROOM_LIST, ROOM, CHALLENGE_ROOM, GAME, GAMEII, GAMEOVER, STORE, IM` (entre outros, conforme versão).
6. `startLoadRelatedInfo()` carrega dados dependentes do jogador (amigos, consórcia, correio, calendário, feedback, descontos da loja etc.).

---

## 5. Como a URL/path de cada SWF e recurso é construída

### 5.1 UI / páginas / módulos (cliente)
Base: `FLASHSITE` + `LANGUAGE` (ex.: `http://177.11.56.131/Flash/ui/spain`).

| Recurso | Padrão (evidência `PathManager` / `ComponentSetting` / `StaticConfig`) | Exemplo local |
|---|---|---|
| SWF de módulo UI | `ui/<LANG>/swf/<module>.swf` | `Flash/ui/spain/swf/hall.swf`, `room.swf`, `bagAndInfo.swf`, `RoomList.swf`, `game.swf` |
| XML de config UI por módulo | `ui/<LANG>/xml/<module>.xml` | `Flash/ui/spain/xml/xml/xml/hall.xml`, `room.xml`, `loading.xml` |
| Pacote ZIP de configs UI | `ui/<LANG>/xml/xml.png` | carregado por `UIModuleLoader` (modo `CONFIG_ZIP`) |
| Expressões/chat | `ui/<lang>/swf/expression.swf` | `Flash/ui/spain/swf/expression.swf` |
| Textos globais | `ui/<lang>/language.txt`, `zhancode.txt`, `movingnotification.txt`, `levelreward.xml` | `Flash/ui/spain/language.txt` |
| Áudio base | `FLASHSITE + audio.swf` | `Flash/audio.swf` |
| Shape/partículas | `FLASHSITE + shape.swf`, `partical.xml` | `Flash/shape.swf`, `Flash/partical.xml` |
| Bombas | `FLASHSITE + bombs/<id>.swf` (via `PathManager.solveBombSwf`) | assets de bomb no `Resource.Server/image/bomb/...` também existem como SWF/recursos de jogo |
| Treinador | `TRAINER_PATH = tutorial.swf` (resolvido pela base/config do cliente) | referência em `config.xml` |

> **Nota de nomenclatura:** o ID lógico vem de `UIModuleTypes` (ex.: `HALL="hall"`, `COREI="coreI"`, `ROOM_LIST="RoomList"`, `BAG="bagAndInfo"`, `TOOLBAR="ToolBar"`). O case do arquivo físico pode variar (`corei.swf` vs `coreI`); o loader resolve pelo nome do módulo/convenção.

### 5.2 Assets de jogo (imagens/SWFs de conteúdo) — `SITE` / Resource Server
`PathManager` resolve caminhos de runtime usando `SITE`/bases de imagem (nomes exatos variam por método):
- Mapas: `image/map/...` / `solveMapPath` (inclui `ForePic`, `BackPic`, `DeadPic`, `Pic` vindos dos dados).
- Living/NPC/cenas de jogo: `solveGameLivingPath` → `image/<...>.swf`.
- Pets: `solvePetAssetUrl` → `image/game/pet/...swf`.
- Armas/equipamentos: `solveGoodsPath` → `image/equip|tool|prop|arm|card...` (PNG `icon/game/show` em `Resource.Server/image/arm/<id>/...`; alguns packs têm `game.swf`).
- Bomb/efeitos de batalha: `bombs/<id>.swf`, partículas/configs.
- Cenas especiais: igreja `image/church/scene/<p>.swf`, little game `image/world/map/<id>/scene.swf` etc.

### 5.3 Cache-busting / query / reescrita
- `LoaderManager.fixedVariablesURL`: para `BYTE/DISPLAY/BITMAP/MODULE_LOADER` injeta `lv` (versão do `LoaderSavingManager`); para `TEXT/COMPRESS_TEXT` injeta `rnd`; `REQUEST/COMPRESS_REQUEST` não recebem esse padrão.
- `ModuleLoader/UIModuleLoader`: validam cabeçalho/MD5 (`road7`/`md5Dic/swf_head`, `USE_MD5`); em falha trocam `FLASHSITE` → `BACKUP_FLASHSITE` e tentam novamente (zip pode usar `?rnd=...`).
- `LoaderNameFilter.getLoadFilePath`: pode reescrever nome/path real do arquivo a partir de mapa XML.
- Microcliente/Electron+ExternalInterface (quando ativo): `ExternalInterface`/`LoadInterfaceManager` podem mediar carga local/cache.

---

## 6. Infraestrutura de carregamento (AS3) — quem chama quem

### 6.1 Núcleo `com.pickgliss.loader`
| Classe | Caminho | Função |
|---|---|---|
| `LoaderManager` | `flashbaseSrc/src/com/pickgliss/loader/LoaderManager.as` | Fábrica + fila global; cache por URL; concorrência (≈8); resolve nome via `LoaderNameFilter`; cria loader por tipo; injeta `lv/rnd`; modos WEB/LOCAL (`ExternalInterface`) |
| `BaseLoader` | `.../BaseLoader.as` | `URLLoader` binário por padrão; retries (3); eventos `PROGRESS/LOAD_ERROR/COMPLETE`; `loadFromWeb/loadFromExternal/loadFromBytes` |
| `DisplayLoader` | `.../DisplayLoader.as` | Baixa bytes e instancia com `flash.display.Loader.loadBytes`; cacheia bytes (`LoaderSavingManager`) |
| `ModuleLoader` (tipo 4) | `.../ModuleLoader.as` | SWF de módulo/UI em `ApplicationDomain`/`Context`; valida/strip cabeçalho+MD5; fallback `BACKUP_FLASHSITE`; decrypt opcional se não `CWS`; `getDefinition/hasDefinition` |
| `CodeModuleLoader` (tipo 9) | `.../CodeModuleLoader.as` | Após carregar, instancia classe (`className`) e chama `setup()` |
| `UIModuleLoader` | `.../UIModuleLoader.as` | **Gerenciador de módulos/páginas de UI**: carrega config (`xml.png` ZIP ou `<module>.xml`), registra em `ComponentFactory.setup(xml)`, carrega SWF do módulo; fila `_queue` + loaders ativos; emite `UIModuleEvent` com `module/state` |
| `LoadResourceManager` | `.../LoadResourceManager.as` | Camada de conveniência: `createLoader/startLoad`, integra microcliente, monta paths |
| `QueueLoader` | `.../QueueLoader.as` | Fila sequencial de loaders |
| `LoaderNameFilter` | `.../LoaderNameFilter.as` | Reescreve nomes/paths de carga |

**Tipos de loader (evidência):** `BITMAP=0, DISPLAY=1, TEXT=2, BYTE=3, MODULE=4, COMPRESS_TEXT=5, REQUEST=6, COMPRESS_REQUEST=7, (CodeModule=9)`.

### 6.2 Fluxo genérico de carga
```text
chamada (LoaderManager/LoadResourceManager)
  -> normaliza nome (LoaderNameFilter)
  -> monta URL final (fixedVariablesURL: lv/rnd conforme tipo)
  -> reutiliza loader por URL ou cria por tipo
  -> startLoad:
       cache local? (LoaderSavingManager) -> loadFromBytes
       senão -> WEB: URLLoader.load | LOCAL: ExternalInterface/ExternalLoadStart
  -> BaseLoader COMPLETE/PROGRESS/ERROR
  -> Display/Module: loadBytes -> conteúdo no display/ApplicationDomain
```

### 6.3 Fluxo específico de módulo/página UI — `UIModuleLoader`
1. `setup(baseUrl, backupUrl)` → `ComponentSetting.FLASHSITE/BACKUP_FLASHSITE`; `_zipPath = baseUrl + ui/<LANG>/xml/xml.png`.
2. Baixa ZIP `xml.png` (BYTE_LOADER), valida MD5/cabeçalho, fallback para backup; descompacta (`FZip`) e para cada XML chama `ComponentFactory.Instance.setup(xml)`.
3. `addUIModuleImp(module, state?)` / fila:
   - modo `CONFIG_XML`: baixa `ui/<LANG>/xml/<module>.xml` (TEXT) → `ComponentFactory.setup(xml)` → obtém `@source` → carrega SWF.
   - modo `CONFIG_ZIP` (padrão): resolve direto `ui/<LANG>/swf/<module>.swf`.
4. Carrega SWF como `MODULE_LOADER` (tipo 4). `loadProgressMessage=module`, `loadCompleteMessage=state`.
5. Dispara `UIModuleEvent.UI_MODULE_PROGRESS/COMPLETE/ERROR` com `module/state`. Consumidores: `StateCreater`, `HelperUIModuleLoad`, managers.

---

## 7. Como a “página” do jogo é aberta e montada

### 7.1 Estados = páginas/telas
`StateManager` controla a navegação. `StateCreater.getNeededUIModuleByType(state)` define quais módulos UI carregar antes de criar a view.

Exemplos de mapeamento estado → necessidade de módulo (evidência de código):
- `MAIN` → `HALL`
- salas/jogo → incluem `ROOM`, `GAME`, `GAMEII`, `GAMEOVER`, `CHAT_BALL` (conforme estado)
- `LOGIN` pode não exigir módulo no mapa indicado (fluxo próprio/recursos já disponíveis)

Fluxo de troca:
```text
StateManager.setState(StateType.X)
  -> StateCreater.createAsync(X)
       -> se faltar módulo: Loading + UIModuleLoader.addUIModuleImp(módulos, X)
       -> ao completar: instancia view/controller (ex.: HallStateView, LoginStateView, GameView)
  -> StateManager prepara/transiciona
  -> root.addChild(current.getView())        // monta a página na cena raiz
  -> remove view anterior / lifecycle (enter/leaving/added/removed)
```

### 7.2 Montagem visual a partir do SWF carregado
O SWF de UI **não** é apenas “um arquivo aberto”: ele fornece **símbolos/definitions/timelines** para o `ApplicationDomain` do Flash.

1. `ModuleLoader/DisplayLoader` executa `Loader.loadBytes(bytes, LoaderContext/Context)` sobre o SWF baixado.
2. Configs XML registram estilos/componentes via `ComponentFactory.Instance.setup(xml)`.
3. A view/estado cria instâncias com `ComponentFactory.Instance.creat/creatComponentByStylename/creatBitmap(...)` (ou `ModuleLoader.getDefinition` quando necessário).
4. A página é composta anexando filhos: `addChild(view)`, `addChild(ChatManager.Instance.view)`, toolbars, ícones, camadas, popups etc.

Exemplo citado (Hall): `ComponentFactory.creat("asset.hall.hallMainViewAsset")` → `addChild(_hallMainView)`; toolbar/chat/ícones adicionados à view.

### 7.3 Chamadas para “abrir uma página/módulo” (padrões reais)
- **Troca de página/tela:** `StateManager.setState(...)` (alto nível).
- **Pré-carga explícita de módulo(s) por uma tela/componente:** `UIModuleLoader.Instance.addUIModuleImp(module, state)` ou `UIModuleLoader.addUIModlue(...)`.
- **Helper com loading e callback:** `ddt/utils/HelperUIModuleLoad.loadUIModule([modulos], update, params)` — usa `UIModuleSmallLoading`, deduplica carregados, chama `update` ao completar.
- **Fila genérica de assets (XML/SWF/Morn UI):** `ddt/utils/AssetModuleLoader` cria loaders via `LoadResourceManager`/`PathManager.getXMLPath|getMornUIPath|getSwfPath` e executa com `QueueLoaderUtil`.

---

## 8. Mapa de módulos/páginas → arquivo SWF (evidência)

Os IDs lógicos ficam em `flashbaseSrc/src/ddt/data/UIModuleTypes.as` e resolvem para `Flash/ui/spain/swf/<nome>.swf`.

| Módulo lógico (exemplos) | SWF em `Flash/ui/spain/swf/` | Papel típico |
|---|---|---|
| `hall` | `hall.swf` | Lobby/principal |
| `room` | `room.swf` | Sala de jogo |
| `RoomList` | `RoomList.swf` | Lista de salas |
| `game` / `gameii` / `gameOver` | `game.swf`, `gameii.swf`, `gameover.swf` | Batalha / pós-jogo |
| `bagAndInfo` | `bagAndInfo.swf` | Mochila/informações |
| `shop` | `shop.swf` | Loja |
| `store` | `store.swf` | Forja/loja de composição |
| `chat` / `chatBall` | `chat.swf`, `chatball.swf` | Chat |
| `quest` | `quest.swf` | Missões |
| `ToolBar` | `ToolBar.swf` | Barra de ferramentas |
| `serverList` / `login` | `serverList.swf`, `login.swf` | Login/servidores |
| `coreI`/`coreII`/`coreIconAndTip`/`coreScaleBitmap`/`roadcomponent` | `corei.swf`, `coreii.swf`, `coreiconandtip.swf`, `coreScaleBitmap.swf`, `roadcomponent.swf` | Núcleo de componentes/UI compartilhada |
| `ddthallicon` / `ddticon` | `ddthallicon*.swf`, `ddticon*.swf` | Ícones do hall |
| `wonderfulactivity` | `wonderfulactivity.swf` | Atividades |
| `churchRoom`/`ChurchRoomList` | `churchroom.swf`, `ChurchRoomList.swf` | Igreja/casamento |
| `hotSpringRoom*` | `hotSpringRoom.swf`, `hotSpringRoomList.swf` | Fonte termal |
| `consortion*` | `consortion.swf`, `consortionclub.swf`, `consortionii.swf` | Guilda/consórcio |
| `petsbag` / `farm` | `petsbag.swf`, `farm.swf` | Pets/fazenda |
| `fightLib` / `trainer*` | `fightLib.swf`, `trainer*.swf` | Treino/biblioteca |
| `IM`, `email`, `feedback` | `IM.swf`, `email.swf`, `feedback.swf` | Social/suporte |

> Lista representativa (há muitos outros: `auction`, `academy*`, `lottery*`, `vipView`, `elitegame`, `worldboss*`, `gemstone`, `totem`, etc. em `Flash/ui/spain/swf/`).

**Importante:** neste snapshot, **não** foi encontrado um XML/endpoint de “module list / UI list / part list” no `Request` mapeando página→SWF dinamicamente. O mapeamento é principalmente **convencional + embutido no cliente** (`UIModuleTypes` + `ComponentSetting/PathManager` + arquivos presentes em `ui/<lang>/swf|xml`).

---

## 8.1 Imagens/SWFs com imagem — como são carregados e montados

1. **UI (botões, fundos, janelas, ícones de interface):** normalmente vêm do **SWF de módulo** (`ui/<lang>/swf/*.swf`) como símbolos de biblioteca/timeline. O AS3 carrega o SWF via `ModuleLoader.loadBytes` e cria instâncias por `ComponentFactory`/definitions; depois anexa com `addChild`. Os XMLs de UI (`ui/<lang>/xml/.../*.xml`) descrevem estilos e podem referenciar `source="ui/spain/swf/<nome>.swf"` (ex.: `loading.xml`).
2. **Imagens/recursos de runtime (itens, mapas, personagens, pets, bombas, cenas):** o cliente resolve o path com `PathManager` usando `SITE`/`Resource.Server` (e metadados vindos de `REQUEST_PATH`, como `Pic/ForePic/BackPic/DeadPic/Data/Icon` em `FlashUtils`/XMLs). O download passa por `LoaderManager`/`DisplayLoader`/`BitmapLoader`/loaders específicos (`MapLoader`, `*CharacterLoader*`, `BitmapLoaderProxy` etc.).
3. **Resource Server como resolvedor/cache:** `Resource.Server/index.php?url=...` serve arquivo local ou faz proxy/cache de `http://cdn.ddtgn.7road.net/`, respondendo `Content-Type` por extensão (`.swf`, `.png`, `.jpg`, `.xml`, `.ui`). Isso permite que o cliente peça assets ao `SITE` mesmo quando o arquivo não está local.
4. **Montagem final:** o conteúdo visual (`Bitmap`, `MovieClip`/timeline do SWF carregado) é anexado a containers/camadas da cena ou view (`addChild`), seguindo o ciclo do estado/personagem/mapa.

---

## 9. Como o cliente obtém listas/configs de dados do servidor (`Request/`)

### 9.1 Padrão de resposta
- Serialização: `gameSrc/Road.Flash/Road.Flash/FlashUtils.cs`.
- Formato comum: `<Result value="true|false" message="..." ...><Item ...atributos.../></Result>`.
- `Content-Type` frequentemente `text/plain`; conteúdo XML.
- Cache/geração: `Request/csFunction.cs` (`CreateCompressXml`, compressão `StaticFunction.Compress` quando aplicável; `TemplateAlllist` com escrita atômica). `Server/center` agenda `CreateAllXml.ashx?format=text` para regenerar XMLs.

### 9.2 Endpoints/arquivos relevantes
| Endpoint/arquivo | Retorno/campos (resumo) |
|---|---|
| `Request/ServerList.ashx(.cs)` | servidores via `CenterServiceClient.GetServerList()` → `Item(ID, Name, IP, Port, State, MustLevel, LowestLevel, Online, Remark)`; `State==-1` filtrado; `total` online |
| `Request/Login.ashx.cs` | login (payload RSA/base64 decodificado: nome/senha/novasenha/nickname + `site`) → dados do jogador (id, nick, sexo, stats, gold/money, GP, consórcia, VIP, fight power etc.) |
| `Request/LoginSelectList.ashx.cs` | lista de personagens por conta → itens com id/nick/grade/repute/sexo/vitórias/consórcia/VIP etc. |
| `Request/LoadItemsCategory.ashx(.cs/.xml)` | categorias de itens `Item(ID, Name, Place, Remark)`; pode gerar XML comprimido |
| `Request/LoadMapsItems.ashx`, `MapServerList.ashx`, `LoadPVEItems.ashx` (+ `.xml`) | mapas/PVE com campos como `ForePic/BackPic/DeadPic/Pic/BackMusic`, scripts/templates conforme `FlashUtils` |
| `Request/BallList.ashx(.xml)`, `bombconfig.ashx(.xml)` | balas/bombas: partículas (`FlyingPartical`, `BombPartical`, `Crater`), sons, configs |
| `Request/serverconfig.xml` (estático) | `<Item Name="..." Value="..."/>` (edição, níveis, VIP, rates, flags de eventos/servidores). No cliente: `flashbaseSrc/src/ddt/data/analyze/ServerConfigAnalyz.as` (`DictionaryData<Name,ServerConfigInfo>`). *Não foi encontrado `ServerConfig.ashx` no Request.* |
| muitos `*.ashx/*.xml` | templates, loja, quests, cards, pets, consórcia, celebs, achievements, active lists, totem, suit, drop, NPC etc. — consumidos pelo `StartupResourceLoader`/analyzers após o marco de UI core |

### 9.3 Relação backend
- `Server/road/Road.Service.exe.config`: `request = http://127.0.0.1/Request/` (jogo consulta Request).
- `Server/center/Center.Service.exe.config`: agenda `XmlAutoBuildUrl=http://127.0.0.1/Request/CreateAllXml.ashx?format=text` (60s) para manter XMLs/templates atualizados.
- `Request/Web.config`: ASP.NET 4.8, SQL (`conString`), Center WCF `net.tcp://127.0.0.1:2109/`, chaves de login/charge/admin.

---

## 10. Resumo prático: “como abrir cada parte”

| Parte | Como é chamada/aberta | De onde vem o SWF/imagem | Como monta |
|---|---|---|---|
| Boot do jogo | Launcher → `/play2/<token>` (remoto) → preloader Flash | `Flash/DDT_Loading*.swf`/`Loading.swf` (provável embed remoto) + `config.xml` | Preloader carrega config/core |
| Config global | Carregada no boot | `Flash/config.xml` | `ConfigParaser` + `PathManager` |
| Módulo/página UI (hall, room, bag, shop, game...) | `StateManager.setState` e/ou `UIModuleLoader.addUIModuleImp`/`HelperUIModuleLoad` | `ui/spain/swf/<module>.swf` + `ui/spain/xml/...` ou `xml.png` | `loadBytes` + `ComponentFactory.setup/creat` + `addChild(view)` |
| Dados da página (lista de servidores, itens, quests, mapas) | `StartupResourceLoader`/analyzers/managers via `LoaderManager` (REQUEST/TEXT/XML) | `REQUEST_PATH + *.ashx/*.xml` | Parsing XML → modelos/atualização de UI |
| Imagens/ícones de item, mapas, pets, living, armas | Resolução por `PathManager` + loaders específicos | `SITE`/`Resource.Server` (`image/...`) — `index.php` faz cache/proxy CDN | `Display/Bitmap/Character/MapLoader` → `Bitmap/MovieClip` anexado à cena/camada |
| Módulos sob demanda (sala, batalha, inventário etc.) | Registro/pré-carga ou carga no momento da navegação | Mesmo padrão `ui/<lang>/swf/*.swf` | Só instancia/monta após `UIModuleEvent.COMPLETE` |

---

## 11. Arquivos-chave para consulta rápida

- Config/bootstrap: `Flash/config.xml`, `Flash/crossdomain.xml`, `flashbaseSrc/src/StaticConfig.as`, `ddt/data/ConfigParaser.as`, `ddt/data/PathInfo.as`.
- Resolução de paths: `ddt/manager/PathManager.as`, `com/pickgliss/ui/ComponentSetting.as`.
- Entrada/sequência: `ddt/DDT.as`, `ddt/loader/StartupResourceLoader.as`.
- Loaders: `com/pickgliss/loader/{LoaderManager,BaseLoader,DisplayLoader,ModuleLoader,UIModuleLoader,LoadResourceManager,QueueLoader,LoaderNameFilter,CodeModuleLoader}.as`, `com/pickgliss/events/UIModuleEvent.as`.
- Estados/páginas: `ddt/manager/StateManager.as`, `ddt/states/{StateCreater,BaseStateView}.as`, `ddt/data/UIModuleTypes.as`.
- Montagem UI: `com/pickgliss/ui/ComponentFactory.as` (+ views como `hall/HallStateView.as`, `login/LoginStateView.as`).
- Helpers de carga: `ddt/utils/HelperUIModuleLoad.as`, `ddt/utils/AssetModuleLoader.as`.
- Servidor de dados: `Request/*.ashx(.cs)`, `Request/*.xml`, `Request/csFunction.cs`, `Request/Web.config`, `gameSrc/Road.Flash/Road.Flash/FlashUtils.cs`.
- Recursos: `Resource.Server/index.php`, `Resource.Server/image/`, `Resource.Server/flash/`, `Flash/ui/spain/{swf,xml}/`.
- Backend: `Server/road/Road.Service.exe.config` (`request`), `Server/center/Center.Service.exe.config` (`CreateAllXml`).
- Launcher: `launcher_base/{main.js,const.js,windows/play.html,preloads/play.js}`.

---

## 12. Limites desta análise

- **`/play2/<token>` (embed HTML/flashvars/objeto SWF)** não está no workspace; o ponto exato de injeção do `config.xml`/usuário/senha/modo no preloader não pôde ser confirmado por arquivo local.
- Não houve execução do servidor/cliente; conclusões vêm de código-fonte AS3/C#, XMLs, configs e estrutura de arquivos.
- O mapeamento dinâmico de “lista de partes” não aparece como endpoint de module-list no `Request` analisado; a divisão por módulos é majoritariamente **convencional no cliente**.
- `gameSrc/` contém código C# de servidor, não loaders AS3 de cliente. O fluxo de carregamento cliente está em `flashbaseSrc/`.
- Nomes/cases de módulos podem variar entre `UIModuleTypes` e arquivos físicos; o loader/infra trata a resolução conforme implementação.

---

*Documento gerado a partir de auditoria do repositório `D:\Gunny92` (exploração de `Flash/`, `flashbaseSrc/`, `gameSrc/`, `Request/`, `Resource.Server/`, `Server/`, `launcher_base/`).*