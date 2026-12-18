# U-MD3a · One sheet, the engine: SheetStopRule to the App tab, free height, the dock's head state, page place, dock data · M · engine (no skin) + the Live-push proof
Brief for one worker round (**Sonnet**: one mechanical move across ~100 files plus small pure rules; every number is decided below).

Read it whole first. Then read:
- `_README.md` §1-§5;
- `U-MD3.md` (the parent packet; this brief wins where they differ; the rest of it is U-MD3b, MD-398);
- `_ledger.md` («Carry-overs»);
- `proj_guides/domains/media/arquivo/decisions.md` (the lines below + MD-398..402).

Worker rules: `__AI_worker.md`. Skills, at STEP 1: `editor-rows`, `unity-test-run`, `unity-playmode-fixture`, `visual-check` (one Editor row), `round-close`.

**ctx:**
- `python tools/ctx.py Card --focus Runtime/Rules/Sheet Runtime/Sheet/Screen Runtime/Data Editor --node card.blocks`;
- `python tools/ctx.py Services --focus Runtime/Ui/Components/Surfaces Runtime/Ui/Shared`;
- `python tools/ctx.py Media --focus Editor Tests/PlayMode`.

Never a bare `ctx.py Media` (over its cap); never raise a cap.

**Two stages + one carry-over, one round:**
- **Stage A (the move):** behaviour unchanged, every card fixture green. Commit point A.
- **Stage B (the rules + dock data + one Editor row).**
- **Stage C (carry-over from U-MD1b):** prove in Play Mode that a Live push of `app/media.json` / `media-kit.json` reaches `MediaService.Settings`.

## Goal
- **One sheet engine** (Dev 12 Dec, «uma só folha»):
  - The sheet's stop rule leaves the card for the App tab, so `TsSheet` and the card read the same rule. The card keeps only its own option reads.
  - The rule gains free height (3 cm to half the screen, MD-191).
  - Three pure rules decide the dock's height, the dock head's state and the page's place.
  - Card data carries the dock heights by block family and each block's own height and «On the wall».
- **Nothing the visitor sees changes:** the card's sheet keeps its stops and looks. `TsSheet` does not use free height yet (U-MD3b brings the dock skin with the LY-MD 2b prints).

**Done =**
- **The move:**
  - `SheetStopRule` lives in `Services/Runtime/Ui/Components/Surfaces/` (namespace `TileStories.Services`) with no Data or Card reference.
  - `grep -rn "namespace TileStories.Card" … SheetStopRule.cs` = 0.
  - `OpenStop`, `FullTopGap` and the ratio clamp live in `Card/Runtime/Rules/Sheet/CardSheetOptions.cs`.
  - Every caller compiles, and Card EditMode + the listed card sheet scenes are green **before** Stage B.
- **Stage B:** `SnapFree`, `DockHeightRule`, `DockHeadRule` and `PagePlaceRule` with fixtures; `RulePurityTests` green.
- **Dock data:**
  - `card.json` reads and writes `dock.height_cm` (changes only).
  - `BlockInstanceData.dock_cm` / `on_wall` round-trip.
  - LivingRoom `Data/` is byte-identical after an Editor load and save.
  - 4.3 «Dock height by family» in **dark-skin** prints at default width and 620 pt (the developer's rule; U-MD2a's light-skin prints were an exception, not a precedent).
- **Stage C:** the new Live fixture is green. A changed `app/media.json` column count reaches `MediaService.Of(session).Settings` during Play Mode, and a `media-kit.json` change wins over it.
- The fixtures below are green in the copied XML, and the planted break was seen red once.

## Decisions (verbatim; tick each in the plan: applied / kept for U-MD3b / N/A / [!])
- [ ] MD-164 · Esqueletos globais: «On the wall layout» do Page template Media page (1.2.8) sobre o world container; Ornament = elemento novo da tab App (1.2.4), também para o 3D no mundo e o lugar escolhido; doca = Sheet com o stop novo «Peek 3 cm»; List row ganha «expanded»; Well look da Sub-row · rec. · MD10 · → em parte substituída por MD-191, MD-226 (altura livre; Places)
- [ ] MD-191 · Altura livre: arrastar a pega muda a altura sem degraus entre 3 cm e meio ecrã; a doca lembra a altura de cada bloco durante a visita; tocar na pega alterna entre a altura do bloco e meio ecrã (HIG Sheets) · Editor 4.3 Blocks › cada tipo › Dock height (cm) · código `SheetStopRule` ganha um intervalo contínuo; `DockHeightRule` (puro: mín., máx., por bloco) · dados `card.json › dock.height_cm {about 4.5, media 3, stories 3.5, animate 5.5, games 3, guide 2}`; visitante (sessão) `dock.height[bloco]` · rec. · MD12 (comentários 6, 9)
- [ ] MD-194 · Cada bloco decide o que vai à parede e a altura da doca: About 4,5 cm (herói encaixado + imagens que saem ao ler) · Media 3 cm (o item encaixado; doca = legenda + ‹ ›) · Stories 3,5 cm (cenas) · Animate 5,5 cm (a lista) · Games 3 cm · Guia/tour 2 cm (legenda) · Visit = só ecrã · Editor 4.3 › cada tipo › On the wall (MD-173) + Dock height · dados `card.blocks[i].on_wall?`, `card.blocks[i].dock_cm?` · rec. · MD12 (comentário 9)
- [ ] MD-226 · Pares «página no ecrã ↔ página no mundo»: recomendado A «Uma página, dois lugares»: o mesmo modelo de página nos dois sítios, com a mesma cabeça (✕ · Screen ‖ Wall · ⌄), as mesmas linhas na mesma ordem (filtro, carrossel) e a mesma barra em baixo; só a média muda de sítio (moldura ↔ azulejos) e a folha desce. B = a doca própria da R10 (abas no topo da doca, fita, cápsula) e C = «a página sem a moldura» (as linhas todas na doca) = analisadas · Editor 1.2.8 Page templates › cada modelo › Places (Screen · World) · código `PageView` + `PagePlace {Screen, World}` (Services/Runtime/Ui/Screens) · rec. · MD14 (pedido principal dele)
- [ ] MD-257 · As outras abas no mesmo esqueleto (comentário 10): cabeça igual · linha de filtros só com ≥ 2 tipos ou > 6 itens · lista/grelha · página do item (peça + aba de botões + painel + barra de itens) · comandos da página EM CIMA da doca no mundo (no ecrã na cabeça da secção) · Botão Guia 1.º na barra; About = um item (sem filtro; herói com a sua aba; Read along em cima da doca); Stories = lista simples no ecrã → página da história (cena na parede, capítulos na barra de itens); Games = lista com filtro → página do jogo (mira na parede, A hint · Skip em cima da doca, perguntas na barra de itens); Guide = o do domínio Guia (não redesenhado) · Editor 1.2.8 Page templates › Item page (novo: zonas cabeça · peça · comandos · painel · barra de itens), usado por Media, Animate, Stories, Games · rec. · MD15 (comentário 10) · → em parte substituída por MD-264, MD-266, MD-267
- [ ] MD-264 · Cabeça fina da doca (comentário 2): zona da pega 12 pt (pega 36 × 4 pt a 4 pt do topo) + UMA linha de 40 pt (44 ao toque) + 8 pt = o conteúdo começa a 60 pt do topo da doca (R12: Media 103 pt, Animate 168 pt); sem placa nem caixa à volta da linha (os controlos assentam no vidro da doca); lados 16 pt; sem etiqueta «Media · 12» / «Animate · 5» (a barra do cartão já diz a aba; a contagem vai no Field-botão); sem linha (sem filtros nem comandos) = só a pega, conteúdo a 16 pt; o mesmo em Media, Animate, About, Stories, Games, no ecrã e no mundo · Editor 1.2.8 Page templates › Sheet page › Head (Thin (default) · Roomy) · 1.2.4 Components › Segmented e Field button › Size (Compact 40 pt, novo; o ✓ do selecionado escondido = a opção «Selected: thumb» que existe) · código `TsSheet` (existe, Components/Surfaces) ganha a cabeça fina (pega + uma linha) + `TsSegmented` (existe) tamanho Compact + `DockHeadRule` (puro: estado da página → FilterRow · PageControls · None) · dados `design.json › theme.cells[sheet.head]` · rec. · MD16 (comentário 2; muda MD-248/255 linha de filtros dentro de placa)
- [ ] MD-266 · Read along dentro da doca (comentário 4): recomendado A: parado, a linha da cabeça do About = ▶ Read along · «2 min · 4 parts»; a tocar, a MESMA linha troca para ❚❚ · ■ · «Read along · 1 of 4» e o progresso corre na borda de cima da doca (3 pt, acento); ■ devolve a linha parada; nada em cima da doca; B no pé da doca (longe do início do texto, tapa a última linha) e C a pega vira o leitor (alvos de 32 pt, briga com o arrastar) = analisadas · Editor nada novo (4.3 › About › Read along fica) · código `TsSheet` cabeça no estado PageControls · rec. · MD16 (comentário 4; muda MD-257 «Read along em cima da doca»)
- [ ] MD-267 · Regra da cabeça (comentário 4): comandos da PÁGINA (parede a tocar, leitura, história, jogo) vivem na linha da cabeça da doca, no lugar da linha de filtros enquanto tocam, com o progresso na borda de cima da doca; comandos da PEÇA na aba debaixo da peça (MD-251); nunca uma barra pousada em cima da doca; aplica-se a: animação da parede (❚❚ · ■ · Style · 0:14 / 0:40 · Compose · Full), Stories (❚❚ · ■ · «Chapter 1 of 4»; a cena com See through | Compose · Full), Games (A hint · Skip · «20 points»); no ecrã a mesma linha fica na cabeça da secção · código `OrnamentAnchorRule`: âncora `DockTop` sai → `DockHead` (a linha da cabeça do `TsSheet`); `PieceBottom` fica · rec. · MD16 (comentário 4; muda MD-256 barra em cima da doca e MD-257 A hint · Skip em cima da doca)
- [ ] MD-278 · O botão Ecrã ‖ Parede está sempre no cabeçalho de todas as páginas (galeria, item de cada tipo, Animate, About, Stories, Games); vários prints do doc final perderam-no — os prints de looks + formatos repõem-no · Dev 12 dez · dono tab App (cabeçalho de página)
- [ ] MD-284 · Botão Ecrã ‖ Parede no cabeçalho de todas as páginas = UM botão com o ícone do outro sítio (página no ecrã → onWall; no mundo → onScreen), o mesmo do Mini e da faixa (Lab card/chrome.js V1e); nas páginas do item fica também o «On the wall» da linha comum: a mesma ação, com o estado (CTA no ecrã, CTA + Selecionado no mundo, MD-155) · muda MD-229 (com MD-278) · rec. · LY-MD (12 dez)
- [ ] MD-301 · Lugar da última aba: visitante (sessão) `place.last` (screen | world); uma aba abre no último lugar usado (MD-243) · rec. · U-MD packets (colheita R11) · U-MD3
- [ ] MD-309 · A linha da cabeça da doca troca (filtros ↔ comandos da página) com esvair cruzado de 200 ms · rec. · U-MD packets (colheita R13·0) · U-MD3
- [ ] MD-311 · Regra «reutilizar e fundir» (Dev 12 dez) aplicada aos duplicados do código: moldura = `TsMediaFrame` (o `MediaFrame` do cartão passa a cliente, DC-224, U-MD6); pinça = `PinchRule` (o `ZoomPanSurface`/`ZoomPanRule` leem-no, U-MD6); reprodução = `MediaService` (o `CardSoundRule` passa a `PlaybackRule` no U-MD1, os coordenadores entram no U-MD7); cartão na parede = o `CardOnWallView` cresce para anfitrião da World page (U-MD3); folha = `TsSheet` (U-MD3) · rec. · U-MD packets (Dev 12 dez) · U-MD1/U-MD3/U-MD6/U-MD7
- [ ] MD-387 · Página do item, duas linhas de botões (estudo MD-344, versão B): os comuns (Animate, Compose, On the wall, Full) numa barra à direita, com a moldura da barra de itens, sempre no mesmo sítio em todos os tipos; os comandos do tipo ficam soltos por cima; numa só linha quando cabem (foto: See through à esquerda, a barra à direita) · rec. · LY-MD (12 dez)
- [ ] MD-388 · «6 on the wall» (MD-340): na doca alta entra no Field-botão como «All · 12 · all time · ● 6» (o ponto dourado = o dos sítios na parede); na cabeça fina «12 media · ● 6 on the wall»; saem a pílula sobre a parede e a linha debaixo das miniaturas · rec. · LY-MD (12 dez)
- [ ] MD-398 · U-MD3 parte-se em dois: **U-MD3a motor** (não espera o LY-MD 2b nem o MD17) = o `SheetStopRule` desce para Services.Ui (+ `CardSheetOptions` no Card), `SnapFree`, `DockHeightRule`, `DockHeadRule`, `PagePlaceRule`, dados da doca (`card.json › dock.height_cm` por família, `blocks[i].dock_cm`, `blocks[i].on_wall`), linha 4.3 «Dock height by family», e a prova em Play Mode do envio ao vivo para `MediaService.Settings` (resto do U-MD1b); **U-MD3b** (depois das prints LY-MD 2b validadas: MD-387..393 mudam a barra dos comuns, a barra de itens e as palavras da cabeça) = `TsSheet` doca + `PoiCardSheetView` cliente, `PageView`/modelos 1.2.8 (com o «not found» do MD17), `TsItemBar` + `ItemBarRule`, `TsOrnament` + `OrnamentAnchorRule` + `CommandRowsRule` (pela MD-387), linhas 1.2.8/1.2.4 e as linhas por bloco no 3.3.6 · rec. · líder Média · U-MD3a/U-MD3b
- [ ] MD-399 · Alturas da doca por família de bloco (afina MD-191, 194; framework): about 4,5 · media 3 · stories 3,5 · animate 5,5 (a família Animate quando existir, MD-358) · play 3 (Games) · guides 2 (Guia/tour); outra família = 3 cm; visit = só ecrã (On the wall desligado, só leitura); `card.json › dock.height_cm` = lista de mudanças {family, cm} (vazia = a da framework); `blocks[i].dock_cm` -1 = a da sua família; `blocks[i].on_wall` «» · on · off (vazio = o da família) · rec. · líder Média · U-MD3a
- [ ] MD-400 · Altura livre (afina MD-191): `DockHeightRule.Clamp(cm, disponível)` entre 3 cm e metade do disponível, `PtPerCm = 160 / 2,54`; `Toggle(atual, cm do bloco, meio)` = na altura do bloco → meio ecrã, senão → a do bloco; `SheetStopRule.SnapFree`: um largar lento fica onde está entre 3 cm e Half; acima de Half vai ao Half ou ao Full (o mais perto); abaixo de 0,6 × 3 cm (sem ser sacudidela) fecha; entre isso e 3 cm vai aos 3 cm; uma sacudidela = o `Snap` de hoje · rec. · líder Média · U-MD3a
- [ ] MD-401 · Estado da cabeça da doca (MD-257, 264, 266, 267): `DockHeadRule.Of(tipos, itens, comandosDaPáginaATocar)` = PageControls enquanto a página toca; senão FilterRow com ≥ 2 tipos ou > 6 itens; senão None (só a pega, conteúdo a 16 pt); o esvair cruzado de 200 ms (MD-309) e as palavras da linha (MD-388) são da pele · rec. · líder Média · U-MD3a
- [ ] MD-402 · Lugar da página (MD-226, 278, 284, 301): `PagePlaceRule.Open(last, podeIrÀParede, mundoDisponível)` = o último lugar da sessão (por omissão Screen) quando é possível, senão Screen; um bloco com On the wall desligado (Visit sempre) abre no ecrã; o interruptor Ecrã ‖ Parede troca e guarda `place.last` (sessão, nunca gravado) · rec. · líder Média · U-MD3a
- [ ] Dev 12 Dec (binding): «uma só folha» (one sheet: `TsSheet` owns the dock, the card's sheet becomes its client; media.md › Decisões, packet U-MD3); «completeness over speed · see what exists, no duplicates · same skeletons screen ↔ world and across domains · everything from App tab tokens and elements · data fields are a framework».
- [ ] Architect 12 Dec: LY-MD 2b waits for the developer's validation (MD-387..393 open), so nothing that draws the commands bar, the item bar or the head's words is built here. The MD17 study («point with link» + «not found») is running: `PageView` (where «not found» lands) is U-MD3b.

### How the lines land here (the plan repeats this with [x] per ID)
- **Applied (U-MD3a):**
  - Dev «one sheet» + MD-311 (the stop rule moves to the App tab; no copy left in Card).
  - MD-191/164 → free height (`SnapFree`, `DockHeightRule`, MD-400).
  - MD-194 → the dock data + 4.3 defaults (MD-399).
  - MD-257/264/266/267 → `DockHeadRule` states only (MD-401).
  - MD-226/278/284/301 → `PagePlaceRule` (MD-402).
- **Kept for U-MD3b:**
  - MD-28, 58, 59, 65, 82, 95, 121, 125, 136, 145, 158, 170, 173, 174, 182, 198, 203, 208, 214, 217, 223, 227, 228, 229, 232, 236, 243, 244, 247, 248, 251, 253, 256, 272, 304, 309, 310, 337, 342, 387-393.
  - The handle sizes and head numbers of MD-264 (the skin draws them; DockHeadRule only says which row).
- **Carry-over (U-MD1b, ledger):** the Live push into `MediaService.Settings` (Stage C).
- **[!] resolved (lead):**
  - The packet's «4.3 › each type: Dock height (`card:blocks[i].dock_cm`)» mixes two homes. The defaults by family are the wall's card settings (`card.json`, 4.3); a block's own height and «On the wall» belong to a place's card block (3.3.6), and their rows come with U-MD3b. Here they are data only, read by `DockHeightRule` (MD-399).
  - MD-191's keys `games` / `guide` = the block families `play` / `guides` (`BuiltInFamilies`).

## What exists (read before planning; «existe: <owner>» / «nada encontrado: <searches>»)
| Step | Finding |
|---|---|
| Stop rule | existe: `Card/Runtime/Rules/Sheet/SheetStopRule.cs` (namespace `TileStories.Card`, 92 lines): `enum Stop {Dismissed, Peek, Half, Full}`, `struct Stops {Peek, Half, Full, HeightOf}`, `FlickHeightsPerSecond 1.2`, `DismissBelowPeekRatio 0.6`, `Compute(available, peek, halfMaxRatio, fullTopGap)` (clamps the ratio with `CardContainerSettings.HalfMaxRatioMin/Max`: a Data read), `FullTopGap(fullHeight, cameraStripGap)` (reads `CardOptions.FullHeightCameraStrip`), `CoversScreenTop`, `RevealsBlocks`, `OpenStop(string)` (reads `CardOptions.StopHalf`), `Snap(stops, height, velocity, available)`. |
| Its callers | existe: about 100 files name it (mostly `SheetStopRule.Stop.X`). Calls of the three Card reads: `Card/Runtime/Sheet/Screen/PoiCardSheetView.cs` (2), `PoiCardHost.cs` (1), `Card/Tests/EditMode/CardRulesTests.cs` (17), `Card/Tests/PlayMode/PoiCardLiveUpdateTests.cs` (3), `PoiCardSceneTests.cs` (1), `TestKit/PlayMode/CardTestInput.cs` (1); `Card/Runtime/Data/CardConfigData.cs:314` (a comment). 27 files lack `using TileStories.Services;` (outside Card too: `Find/Tests/EditMode/SearchUiRulesTests.cs:173`, `WallTime/Tests/PlayMode/TimeControlSceneTests.cs:109`, `DevTools/Device/FrameRunSection.cs:174`; `Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:10` = a comment). Every one of those asmdefs references `TileStories.Services.Ui`. Rerun `grep -rl SheetStopRule` yourself. |
| App sheet | existe: `Services/Runtime/Ui/Components/Surfaces/TsSheet.cs` (namespace `TileStories.Services`; string stops peek/half/full, `SetStop`, `StopChanged`; no drag of its own, no free height). Users: `AppShell/Runtime/Main/MainScreenHost`, `AppShell/Runtime/Router/AppScreensHost`, the component gallery. |
| Card's sheet | existe: `PoiCardSheetView.cs` (846 lines, `_halfMaxRatio = CardContainerSettings.HalfMaxRatioMax` at :143), `SheetDrag.cs`, `CardFlowRule`, `CardBoxRule`, `HeroRule`, `CardChromeRule`, `NavBackRule`, `CardDemoRule` (Card/Runtime/Rules/…). Not changed in behaviour here. |
| Card data | existe: `Card/Runtime/Data/CardConfigData.cs`: `CardSettings` (:17; `container = new CardContainerSettings()` :28; `half_max_ratio = 0.40f` :312), `BlockInstanceData` (:382). The `card.json` node = `WallDataNodeFile("card.json", "card", …)` (`Wall/Runtime/WallData/WallDataFileMap.cs:59`). Families: `Card/Runtime/Navigation/BuiltInFamilies.cs` (about, media, guides, stories, ar, play, visit, community, navigation, meta). **`dock`, `dock_cm`, `on_wall` on blocks: nada encontrado** (`grep -rn "dock_cm\|height_cm\|on_wall" Card/Runtime/Data`). |
| Dock / head / place rules | **nada encontrado:** `grep -rlE "class (DockHeightRule|DockHeadRule|PagePlaceRule|CardSheetOptions)"`; `grep -rn "SnapFree\|FreeHeight\|PtPerCm"`. Cm precedent: `AppFormatHost` (panel units = dp). |
| Media Live push | existe: `Media/Editor/LivePlayModeMediaApplier.cs` (Families media, app.media, media-kit; `UseRecords` + `UseKit`); `MediaService.Settings = MediaKitRule.Resolve(App, Kit)`; `Media/Tests/PlayMode/MediaServiceSceneTests.cs` (records only). Live fixtures: `Card/Tests/Live/` with asmdef `TileStories.Editor.Tests.Live`; `DomainShapeTests:35` («a domain's own Live fixtures add it»). **A Live test of `Settings`: nada encontrado.** |
| 4.3 rows | existe: index 4.3 `card.blocks` (owner card, parts `s3`, `n:guideon`, rows `element-looks`, `block-layouts`, `each-block-kind`, `in-the-world`…). No `[EditorRow("card.…")]` drawer found (`grep -rln "\[EditorRow(\"card\."`): 4.3 is drawn by the Detail Card tab's own code. Find where `card.blocks.each-block-kind` is drawn before adding a row; precedent `[EditorRow]` files: `Media/Editor/MediaKitRows.cs`, `Wall/Editor/WorldRows.cs`. |

## Files
**Stage A, move** (`git mv`, keep the history):
- `Card/Runtime/Rules/Sheet/SheetStopRule.cs` → `Services/Runtime/Ui/Components/Surfaces/SheetStopRule.cs`, `namespace TileStories.Services`.
  - `using TileStories.Data` goes. `Compute(available, peek, halfRatio, fullTopGap)` takes the ratio as given (the caller clamps).
  - `FullTopGap` and `OpenStop` leave. The header says «the App tab's sheet stops: TsSheet's and the card's (its options: CardSheetOptions)».
- **Create** `Card/Runtime/Rules/Sheet/CardSheetOptions.cs` (pure): `OpenStop(string)`, `FullTopGap(string, float)` (moved whole, the same words), `HalfRatio(CardContainerSettings c)` (clamp to `HalfMaxRatioMin..Max`; null → Max).
- **Change:**
  - `using TileStories.Services;` where missing.
  - `SheetStopRule.OpenStop/FullTopGap` → `CardSheetOptions.…`.
  - `SheetStopRule.Compute(…, ratio, …)` → `Compute(…, CardSheetOptions.HalfRatio(…) or the clamped value, …)` in the files listed in «What exists».
  - `CardRulesTests`: the clamp cases move to `CardSheetOptionsTests` (Card/Tests/EditMode); the stop cases stay, calling the moved rule.
  - Fix the comment in `CardConfigData.cs:314` and `TsSheet.cs:10`.

**Stage B, create:**
- `Services/Runtime/Ui/Components/Surfaces/DockHeightRule.cs`, `DockHeadRule.cs` (pure, App tab).
- `Services/Runtime/Ui/Screens/PagePlace.cs` (`enum PagePlace {Screen, World}`, the packet's name) + `PagePlaceRule.cs` (pure).
- `Card/Runtime/Rules/Sheet/CardDockRule.cs` (pure, Card's): family → cm through the card data (reads `CardSettings.dock`, `BlockInstanceData.dock_cm`, `BuiltInFamilies`), handing numbers to `DockHeightRule`.
- `Card/Editor/CardDockRows.cs`: `[EditorRow("card.blocks.dock-height-by-family")]`, a table, one row per family by name. Each cell is a number in cm (2-10) with the inherit helper: empty = the framework's value, greyed «framework»; set = «Own · Reset». Visit reads «Screen only». No ids shown.
- Tests: `SheetStopRuleTests` (Services/Tests/EditMode: the old stop cases that lived in `CardRulesTests` + `SnapFree`), `DockHeightRuleTests`, `DockHeadRuleTests`, `PagePlaceRuleTests` (Services/Tests/EditMode), `CardSheetOptionsTests`, `CardDockRuleTests`, `CardDockDataTests` (Card/Tests/EditMode).

**Stage B, change:**
- `SheetStopRule.cs`: `SnapFree` (MD-400) + `const float FloorCm = 3f` is not here (it is `DockHeightRule`'s; `SnapFree` takes the floor in panel units).
- `Card/Runtime/Data/CardConfigData.cs`:
  - `CardSettings.dock = new CardDockSettings()`, where `CardDockSettings {List<CardDockHeight {string family; float cm}> height_cm}`;
  - `BlockInstanceData.dock_cm = -1f`, `on_wall = ""`;
  - null guards where the class already guards lists.
- `PoiEditor/EditorIndex.json` (authorised; one writer; then `render_index.py`): row `card.blocks.dock-height-by-family` on 4.3.
  - Fields: kind `row`, owner card, part `s3`, block `U-MD3a`, data `D.card.dock.height_cm`, unity `CardDockSettings, CardDockRule, DockHeightRule`.
  - help: «How high the dock opens for each kind of block, in centimetres (2-10); empty = the framework's (About 4.5, Media 3, Stories 3.5, Animate 5.5, Games 3, Guide 2). A block can change its own in its card.»
- `tools/notes.tsv`: a row for `Services/Runtime/Ui/Screens` if it is new.

**Stage C, create:**
- `LivePlayModeMediaSettingsTests.cs`, placed by `DomainShapeTests:35`: the Media domain's own Live folder (`Media/Tests/Live/` + an asmref to `TileStories.Editor.Tests.Live`) if the guard accepts it; else beside the card's Live fixtures with a note.
- Pattern: `Card/Tests/Live/LivePlayModePlacesTests.cs`.

## The engine (exact shapes)
- **`SheetStopRule.SnapFree(Stops stops, float height, float velocity, float available, float floor)`** (MD-400):
  - A flick → `Snap(...)` as today, returned as a height (`stops.HeightOf`) with its `Stop`.
  - Else:
    - height < `DismissBelowPeekRatio × floor` → Dismissed;
    - < floor → floor (Peek);
    - ≤ Half → rests at `height` (state `Peek` when height < Half);
    - > Half → the nearer of Half / Full.
  - Returns `(Stop stop, float height)`.
- **`DockHeightRule`:**
  - `const float FloorCm = 3f`, `PtPerCm = 160f / 2.54f`.
  - `Clamp(float cm, float availablePt)`: [3, availablePt / 2 / PtPerCm].
  - `ToPt(cm)`.
  - `Toggle(float currentCm, float blockCm, float halfCm)`: |current − block| < 0.1 → half, else → block.
  - `DefaultCm(float own, float family, float framework)`: own ≥ 0 → own; else family ≥ 0 → family; else framework.
- **`CardDockRule`:**
  - `Defaults` = {about 4.5, media 3, stories 3.5, animate 5.5, play 3, guides 2}; other families 3 (MD-399).
  - `CmOf(CardSettings s, BlockInstanceData b, string family)` → `DockHeightRule.DefaultCm(b.dock_cm, s.dock change for family or -1, Defaults[family] or 3)`.
  - `OnWall(b, family)`: visit → false; `b.on_wall` "off" → false; "on" → true; "" → the family's (true except visit).
- **`DockHeadRule.Of(int kinds, int items, bool pageControlsPlaying)`** → `FilterRow` | `PageControls` | `None` (MD-401).
- **`PagePlaceRule`:**
  - `Open(PagePlace last, bool mayGoOnWall, bool worldAvailable)` → World only when last = World && mayGoOnWall && worldAvailable, else Screen.
  - `Toggle(PagePlace now, bool mayGoOnWall, bool worldAvailable)` (World unreachable → stays Screen).
  - `Default = Screen` (MD-402). `place.last` itself is session state the U-MD3b page holds; nothing is written.

## Data examples
- `card.json` with no `dock` → `CardDockRule.CmOf(media block)` = 3; and the file is byte-identical after load + save.
- `{"dock": {"height_cm": [{"family": "about", "cm": 5}]}}` → About 5, Stories 3.5 (framework).
- Block `{"kind": "gallery", "dock_cm": 4.2}` → 4.2. Block `{"kind": "visit_hours", "on_wall": "on"}` (family visit) → OnWall false.
- `SnapFree` (available 800, peek floor = 3 cm ≈ 189 pt, half 400, full 760), slow releases:
  - 300 → (Peek, 300);
  - 150 → (Peek, 189);
  - 100 → Dismissed;
  - 500 → Half;
  - 650 → Full.
  - A flick up from 300 → Half (as `Snap`).

## Steps
1. **Stage A.**
   - Move + `CardSheetOptions` + every caller; compile.
   - Run Card EditMode (`CardRulesTests`, `CardChromeRuleTests`, `NavBackRuleTests`, `HeroRulesTests`, `CardFlowRuleTests`, `CardBoxRuleTests`, `CardDemoRuleTests`, `SearchUiRulesTests`) + PlayMode `PoiCardSheetDragSceneTests`, `PoiCardFullHeightSceneTests`, `PoiCardSceneTests`, `PoiCardLiveUpdateTests`.
   - All green, with the same counts as before the move.
   - **Commit point A** (`git commit -m "…" -- <paths>`).
2. **Stage B rules** + fixtures. **Planted break:** `SnapFree` lets a slow release rest above Half (no clamp) → `SheetStopRuleTests` red; restore.
3. **Dock data** + `CardDockRule` + data tests (LivingRoom byte-identical).
4. **4.3 row + index**, `render_index.py`; visual walk (dark skin).
5. **Stage C** Live fixture.
6. The whole filter; copy the XML.

## Visual walk (Editor; **dark skin**; default width and 620 pt; `visual-check`)
1. 4.3 «Dock height by family»: one row per family by name, empty cells greyed with the framework's cm, Visit «Screen only». [yes/no]
2. Setting About = 5 writes only `dock.height_cm [{about, 5}]` to `card.json` (diff shown), shows «Own · Reset», and one Undo removes it. [yes/no]
3. At 620 pt: no clipped labels, the (i) column aligned. [yes/no]

An ugly print blocks the commit.

## Tests (feature tier)
- **EditMode new:** `SheetStopRuleTests`, `DockHeightRuleTests`, `DockHeadRuleTests`, `PagePlaceRuleTests`, `CardSheetOptionsTests`, `CardDockRuleTests`, `CardDockDataTests`.
- **EditMode changed:** `CardRulesTests` (clamp cases out), `SearchUiRulesTests` (using only).
- **Guards:** `RulePurityTests`, `AssemblyLevelTests` (the move adds no reference), `DomainShapeTests`, `EditorRowBindingTests`, `UiKitGuardTests`, `WordCellsGuardTests`.
- **PlayMode (Stage A proof, unchanged behaviour):** `PoiCardSheetDragSceneTests`, `PoiCardFullHeightSceneTests`, `PoiCardSceneTests`, `PoiCardLiveUpdateTests`, `FormatsSceneTests`, `MediaServiceSceneTests`.
- **Live (Stage C):** `LivePlayModeMediaSettingsTests`:
  - an app column count of 3 → `Settings.gallery.columns` 3;
  - a wall change of 4 → 4;
  - clearing the wall's change → 3 again.
- **Planted break:** step 2. Seen red once.
- **Filters:**
  - Check each class's namespace on disk.
  - EditMode `TileStories.Editor.Tests.<Class>`; PlayMode `TileStories.Tests.<Class>`; Live per its asmdef.
  - No CORE, no FULL.
- **Run rules:**
  - Heavy lock, ≥ 1.5 GB free.
  - Restart Unity if it has been up > 12 h.
  - Wait on the Editor log's `[TestRun] ended`.
  - Copy `TestResults.xml` after each run.

## See first
- Doc final b («Páginas, painéis e blocos (par ecrã ↔ mundo)») and c («(b) Páginas e blocos que partilham um esqueleto»).
- R9 `m12_fl_*` and R12/R13 dock prints:
  - `m15_flow`, `m16_med_w` (thin head: what the head row holds; DockHeadRule's three states);
  - MD-191's round (MD12, comments 6 and 9) dock heights.
- MD4 `01_place_half`, `04_place_wall` (the two places).
- **Code:** every file in «What exists», `SheetDrag.cs`, `PoiCardSheetView.cs` (how it computes stops: do not change it), `WorldRows.cs` (the inherit helper), `LivePlayModePlacesTests.cs`.

## Out of scope (U-MD3b or later)
- `TsSheet` dock skin (free height drawn, Peek 3 cm, thin head, head states, progress edge, handle toggle, cross-fade), `PoiCardSheetView` as a `TsSheet` client (with before/after prints).
- `PageView` + templates + the Screen ‖ Wall switch drawn (MD17's «not found» lands there).
- `TsItemBar` / `ItemBarRule`, `TsOrnament` / `OrnamentAnchorRule` / `CommandRowsRule` (MD-387 changes them).
- 1.2.8 / 1.2.4 rows, the 3.3.6 per-block Dock height + On the wall rows.
- `CardOnWallView` as the World page host.
- The RegionDrawer gesture key (MD-380 carry-over: its owner block or MD17).
- The 1.4 real-click test (carry-over: the next block that touches 1.4).

## Stop condition
Stop and report when any of these happens:
- Stages A-C are green in the copied XML, the walk is all yes, and LivingRoom `Data/` is clean.
- Stage A changes any card fixture's result: revert and report (never «fix» a card test to pass).
- A guard goes red and needs a change outside these files: report it; do not widen.
- The Live fixture cannot sit in a Media folder under `DomainShapeTests`: put it beside the card's, say so, and go on.

## Report
`round-close`, plus:
- the ID checklist;
- the moved-rule grep proofs (0 `SheetStopRule.OpenStop|FullTopGap`; the Card namespace gone);
- the card fixture counts before/after the move;
- the rules' public API as built;
- the dock data as built;
- the walk answers with dark-skin print paths;
- the XML paths;
- tokens used;
- learning notes.

Questions go in the report, each with your recommendation; then go on.
