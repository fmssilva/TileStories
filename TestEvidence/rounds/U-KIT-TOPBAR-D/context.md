# Context: U-KIT-TOPBAR-D (generated: `python tools/ctx.py --round U-KIT-TOPBAR-D`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes": "f96c0004d572", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page": "ecff8d20211d", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces": "6ebbec4f20c5", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Theme": "2acb6f9c3494", "card:kit parts": "9fee35dcb120", "pack": "a94324996b75", "proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md#all": "7f705a438812", "proj_guides/domains/app-tab/_app-tab.md#all": "f4ab6eeedcf5", "proj_guides/domains/app-tab/valores.md#all": "5220def92d39"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: none named with a section.
- Owners named: 2; names that resolve to nothing: 0.
- Bytes per card: L0 4599, rules 1771, L1 PoiEditor 3706, kit 4045, app-tab rules 11306, code:Framework/Services/Runtime/Ui/Components/Page 1373, code:Framework/Services/Runtime/Ui/Components/Surfaces 3248, code:Framework/Services/Runtime/Ui/Theme 1119, code:Framework/Services/Runtime/Resources/TileStories/Themes 195, kit parts 463, kit parts in Paths 2809

# L0 project (always; 5 dimensions, one line a node; descend: `ctx.py --level L1 <Domain>`, `--level L2 <id>`)

## code `TileStories/Assets/Framework/<Domain>` (.cs files; ids `code:<path>`)
- Album (0; no asm) the album, keepsakes and What next (M11): today only its interface words
- AppShell (137; AppShell L15) the composition root: what names every owner
- Card (430; Card L8) the card: sheet, blocks, elements, navigation, media viewers, audio, video, preview, AR placement
- DevTools (27; DevTools) assembly TileStories.DevTools (Editor and development builds only, namespace TileStories.DevTools): the...
- Feedback (24; Feedback L14) consent, opinion and corrections, the study's surveys (M13): the questionnaire engine, its rules and words
- Find (40; Find L7) the one finder: the search index, query state, filter, results and the minimap
- Games (0; no asm) the wall's games (M7): today only its interface words
- Geo (4; Geo L6) the city and its map layers (M9); since M4 the wall's georeference record (geo.json) and its site handed...
- Guide (87; Guide L9) the guide (_6.10_Guide_Kit; born in M1 with one tour step): the tour, its voice packs; later the dock, the...
- Media (182; Media L7) the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's...
- PoiEditor (253; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (590; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (85; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
- Wall (344; Wall L4) the painted wall in AR: config, session, tracking, markers, selection
- WallTime (79; WallTime L5) the wall's time (`_6.6_M1_WallTime_Kit`): the axes and stops, the one TimeState, the time control, the...
- Apps/: LivingRoom the only wall with real content; the dev... . Panorama the printed Panorama dev wall (PW1, _6.5_Panorama_Dev_Wall/printed_dev_wall/HANDOFF.md): three...

## editor tabs (ids `ed:<number>`; EditorIndex.json, rules: skill editor-rows)
- 0 Editor tools: Outside the tabs: Undo and Redo, the wall picker and...
- 1 App: The app around every wall: profiles, the design system, the...
- 2 Marker Config: How markers look and behave: the looks every wall shares...
- 3 Places: The wall, its zones and its POIs, one list each,...
- 4 Detail Card: The design every card and page follows. A place's blocks...
- 5 Library: All the wall's media, one record each, the media looks,...
- 6 Experiences: Routes, games, moments and stories across places, in an order...
- 7 Guide: The mascot and everything it says or does on its...
- 8 Languages & Terms: The wall's languages and its shared words. Every other word...
- 9 Publish: Is this wall ready, and what stops a build: every...

## design: the App tab kit (ids `kit:<Part>` or `kit:L<n>`; kit.md; Editor 1.2.2-1.2.6 = L1-L5)
- L5 page skeletons 4 . L4 components 48 . L3 elements 17 . L2 lines and type 10 . L1 surfaces 15
- a page = an L5 skeleton + the largest parts + data; only L1-L2 hold look values (tokens); a missing part goes into the kit first

## data families (ids `data:<family>`; one JSON a document under `Apps/<Wall>/Data/`; [owner])
- app.design=app/design.json [Services] . app.feedback=app/feedback.json [Feedback] . app.helpers=app/helpers.json [Services] . app.icons=app/icons.json [Services] . app.media=app/media.json [Media] . app.on-tap=app/on-tap.json [Wall] . app.policy=app/policy.json [Services] . app.profiles=app/profiles.json [Services] . app.screens=app/screens.json [AppShell] . app.world=app/world.json [Wall] . card=card.json [Wall] . card-library=card-library.json [Wall] . eras=eras.json [WallTime] . feedback=feedback.json [Feedback] . geo=geo.json [Geo] . guide=guide.json [Wall] . markers=markers.json [Wall] . media-kit=media-kit.json [Media] . place=places/<id>.json [Wall] . terms=terms.json [Wall] . time=time.json [WallTime] . wall=wall.json [Wall] . wall-life=wall-life.json [Wall] . words=words/card.json [Wall] . world=world.json [Wall]

## settings (ids `set:<key>`; the registry)
- 1 Look and reading [Services]
- 2 The guide [Guide, Services]
- 3 The wall [Wall]
- 4 Sound and motion [Services]
- 5 Media (remembered on their screen) [Media]
- 6 Your visit [Find, Services]

# Rules you will be checked on (round_check, on every file the round changes; generated from its checks)

- paths: every file changed since Base sits inside the round's Paths (a .meta is free; a file another open round's Paths own is a note)
- links: a code file (.cs, .uss, .uxml) added or changed since Base: a header comment, its line 1 at most 12 words (its line in the map)
- links: a new folder with files: its row in tools/notes/<Domain>.tsv (what it holds + what does not go there), at most 40 words (80 for a domain or wall root); a deleted folder: its row deleted
- comments_check: a .cs file changed since Base: comments only in its header (at most 3 lines, before the first type); none after code on a line; `// EXTERNAL:` lines are the one exception
- kit_lint: Kit-use lint without Unity: no colour/alpha/look literal in the kit's components, the demo pages and the domain pages.
- token_lint: Token-name lint without Unity: every `--ts-*` defined once, only allowed prefixes, the old (pre-level) names still in use.
- theme_values: Theme values check without Unity: the theme asset and its generated USS equal valores.md, cell by cell, in the 4 looks.
- settings_lint: Settings lint without Unity: a visitor's value is stored only by its owner, every key asked is declared, keys.md is fresh.
- baseline: a file the round changes that tools/kit_lint.baseline or token_lint.baseline still holds: its lines go, or the round file says `Baseline: kept <file> -- <reason>`
- kit_catalog: kit.md is what the code gives: after changing a kit part run `python tools/kit_catalog.py`
- img: an `img:` proof: each print newer than the round's last .cs/.uss change
- test: a `test:` fixture proof: its TestResults .xml in TestEvidence/rounds/<id>/, newer than the code

# L1 PoiEditor (`Framework/PoiEditor`; asm Editor -> Wall, Card, WallTime, Media, Geo, Guide, Feedback, Find, Data, Services.Ui, Services, LookKit, AppShell, DevTools)

the POI Editor: the Editor assembly's home

## code folders (.cs files; line = what it holds, what does not go there; ids `code:PoiEditor/<folder>`)
- Editor/ (156) assembly TileStories.Editor (never ships): the POI Editor window, one partial class across many files, and EditorPaths
- Editor/AssetPaths/ (2) the window's asset path helpers
- Editor/ConfigData/ (3) the window's config load, save and history
- Editor/DetailCard/ (22) the Detail Card tab: card settings, blocks, words, glossary
- Editor/Documents/ (12) the wall's data files on disk [sub: Bake, Migrations, Validation]
- Editor/Kit/ (18) reusable pieces every section draws through: rows, tables, layout, keyword lists [sub: Icons]
- Editor/LivePlayModeConfig/ (19) pushes window edits to the running Play Mode scene, one applier per domain
- Editor/MarkerConfig/ (19) the Marker Config tab: wall-wide marker, LOD, displacement, effects and search sections
- Editor/Places/ (19) the Places tab: per-POI editing [sub: Icons]
- Editor/Popups/ (16) EditorPopup and EditorDecision: the window's only popups and dialogs
- Editor/Publish/ (5) Tab 9 Publish: the home rows' checks as lines, 9.2 Content and its readiness report
- Editor/RigLifecycle/ (1) the POI Editor rig's lifecycle in the scene
- Editor/Scope/ (2) the scope bar (Editor tools > 0.2, Edit as): the window's one scope, its rule and its two preferences
- Editor/Shell/ (10) the POI Editor's shell: the index model, its registries of part and row drawers, the outline renderer. Not a domain's rows (each domain's Editor/ folder)
- Editor/Top/ (3) the window's top line of folds: Phone preview (0.4), Editor preferences (0.10), DEV (0.7)
- Tests/ (97) the POI Editor's tests
- Tests/EditMode/ (97) EditMode (TileStories.Editor.Tests by .asmref): the window's rows, tables, popups, undo, save and help texts [sub: Data]

## editor nodes it owns (`ed:<number>`)
- 0.1 Editing (3 rows, decided): Undo and Redo, the wall picker, Save
- 0.2 The scope bar (4 rows, decided): the editing scope for every tab: the options an edit lands in, and what...
- 0.4 Phone preview (10 rows, decided): the phone's simulated state, in groups: The phone, Time, Dev panel (Unity: its equivalents)...
- 0.6 Editor navigation (3 rows, decided): the outline, the accordion bar, Open to level, Find, the demos
- 0.3 Profile differences (0 rows, later): every cell of the wall that differs between options, with a filter by option
- 0.5 The Scene view (3 rows, Unity-only): where shapes, anchors, corners and offsets are drawn
- 0.7 Unity's developer chrome (4 rows, Unity-only): project-wide machinery that never ships to visitors
- 0.8 The assistant's panel (1 rows, later): where the Claude or MCP assistant works
- 0.10 Editor preferences (6 rows, decided): how the Editor behaves on this computer, never saved to the wall
- 9.1 Setup (0 rows, decided): the journey, one line a step: wall, languages, tracking, standing, places
- 9.2 Content (0 rows, decided): per section: places with a card, a guide script, alt text; empty cells
- 9.7 Before a build (0 rows, decided): stand-in markers, developer switches, the open scene, the last bake, the mascot's missing poses...

## data families (`data:<family>`)
- owns none
- reads app.design=app/design.json [Services] . app.icons=app/icons.json [Services] . app.policy=app/policy.json [Services] . app.profiles=app/profiles.json [Services] . app.screens=app/screens.json [AppShell]

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- TsDivider, TsIcons

# Kit card (visible work): L5 + L4 name -- what, L3 names (`kit:<Part>` for a full row; L2/L1: `kit:L2`, `kit:L1`)

## L5 page skeletons (4)
- PageView -- A page over its host: head, page area, path...
- PathPage -- One page on the app's path: every page skeleton...
- TsScreen -- The page frame: one full screen of one form.
- TsScrollPage -- The scroll page: a page body that scrolls inside...
## L4 components (48)
- DownloadsView -- Settings' Downloads area: the visit pack's size, state and...
- EdgeIndicatorView -- The screen's edge a line leaves by, drawn for...
- FullBalloonView -- The App tab's Full balloon: a balloon, its line...
- PathLineView -- The app's path line under a page title, from...
- PathListView -- "Path history": the path's pages in a glass panel.
- ScrollPaper -- The Sub-row's Scroll layout's paper: a parchment sheet between...
- SubRowArc -- The Sub-row's one top line (SubRowEdgeRule): straight between the...
- SubRowView -- The Sub-row: the second row a client's open button...
- TsAnimatedIcon -- An animated UI icon: its function's frames in a...
- TsBadge -- The Badge: a picture's tag, or a caption on...
- TsBubble -- The Bubble: the guide's signed tip, a tail down,...
- TsChevron -- The Chevron: Primary opens a panel or page, Secondary...
- TsChoice -- The Choice: a list or grid of options, the...
- TsComet -- The App tab effect "Comet": a gold trail along...
- TsCommandRows -- The Command rows: an item's two floors of commands...
- TsCompare -- The compare frame: then over now, cut at a...
- TsDemoArc -- The demo ring's dashed arc: the turn path drawn...
- TsDemoHand -- The App tab's "Demo hand" (1.2.7, DC-218): one layer...
- TsDemoRing -- The Demo hand's drag form (MD-156): a 40 pt...
- TsDots -- Progress as dots, the kit's one dots part (U-CL...
- TsEmptyState -- States > Empty: a target not there yet, with...
- TsFilterPanel -- The Filters panel (KIT-U4A, D2; Media mockup panel): an...
- TsIllustration -- The kit's pictures: empty-state grid, audio disc, camera-off disc.
- TsItemBar -- The Item bar: a bar panel holding the Guide,...
- TsList -- A list: rows with dividers between them, on the...
- TsListRow -- A list row: icon, words, a line and a...
- TsMaskedImage -- A picture clipped to the look's content motif by...
- TsMediaFrame -- The Media frame: every block picture's frame.
- TsMediaGrid -- The media grid (U-CL C7): rows of TsMediaTile, a...
- TsMediaTile -- The media tile: one picture tile for every grid...
- TsMini -- The Mini: the card's small sheet at the screen's...
- TsMiniPlan -- A 360's mini-plan: compass tile, ring, view cone, viewer's...
- TsNavBar -- The Navigation bar: one painted bar of items, one...
- TsNotice -- A system notice or toast: the app speaking about...
- TsOpenRow -- The Open Row: a preview's last line that opens...
- TsPeriodHead -- The period section header: date key, name, count, line...
- TsPictureLink -- The Picture link: a link to a media item,...
- TsPointLayer -- The Point layer: numbered points over a picture, model...
- TsPointMarker -- The Point marker: a numbered disc in its number's...
- TsScroll -- The page scroller: no bars, fades its cuts, glides,...
- TsShowFrame -- The App tab's "Show frame": camera corners round what...
- TsStatusRow -- The status row: a state told on its own...
- TsTimeline -- The Timeline: Media's lanes, period grid, or dated story...
- TsTopBar -- The Top bar (AT-65/136/204/214): every page head's one skeleton.
- TsTransfer -- The Transfer: a download's plate with its state and...
- TsTransport -- The transport: one owner of the play, pause, seek...
- TsVoiceRecorder -- The Voice recorder: veil, tap plate, hold pill and...
- TsVoiceWave -- The voice wave: rounded bars following a voice or...
## L3 elements (17)
- TsAvatarButton, TsButton, TsButtonStack, TsChip, TsChipRow, TsField, TsIcon, TsIconButton, TsIcons, TsPeriodKey, TsPressable, TsProgress, TsSegmented, TsSlider, TsStatusDot, TsSwitch, TsTap
- L2 10, L1 15: lines, type and surfaces (look values live only there)

## Regras de todos os ecras
- **Receita para planear uma pagina, uma funcionalidade ou um dominio** (22 Dez; vai em todos os pacotes):
  1. **Esqueleto:** procura no `kit.md` o esqueleto (nivel 5) que serve; a pagina e esse esqueleto + dados. Nao serve -> compoe um esqueleto novo no kit a partir das maiores pecas, com tudo de origem: `PathPage` (abre do botao, fecha para ele, caminho, <, volta como deixaste), movimento pela porta `UiMotion.Of`, toques pelo `TsTap`, rolar pelo `TsScroll`; so depois o usa a pagina.
  2. **Pecas:** dentro do esqueleto, a maior peca do kit que serve (nivel 4 antes de 3, 3 antes de 2); nunca a copia de uma peca numa pagina. Falta uma peca -> entra no kit primeiro, com a sua folha de opcoes.
  2b. **Icones:** uma funcao mostra o icone do registo (`TsIcons`, por id de funcao); falta uma funcao ou um desenho -> entra primeiro no kit; uma pagina nunca nomeia um desenho (guardas `kit_lint` S15/S16 a partir da U-ICONS-1).
  3. **Aspeto:** so tokens; nenhuma cor, alfa ou tamanho na pagina; o grupo que so agrupa nao pinta. Pormenores por decidir -> folha de opcoes no Unity, nao valores inventados.
  4. **Mundo:** o que vai a parede ou ao mundo passa pelo contentor no mundo (`PlaceWorldGroup`, `group.Lay`, pagina do item em `PagePlace.World`).
  4b. **Camadas do mundo** (U-WC2-DEPTH, 24 Dez; um so dono em codigo: `WorldStackRule`, lida so para ler na 1.2.8 > World layers, sem dados nem definicoes). O que esta no mundo desenha-se pela **distancia real a parede** (certa de qualquer angulo); faixas fixas so onde a profundidade empata ou mente. O ecra fica sempre por cima do mundo. Uma so porta: `WorldLayers.Seat(coisa, camada)` poe a ordem (e a marca da camada, `WorldLayerTag`, que o censo `WorldLayerCensusTests` le); `WorldLayers.Root` da o anfitriao as linhas de ecra; `WorldLayers.Place` poe a distancia. As linhas sao a lista com tipo `WorldLayerId` (U-WORLD-LAYERS-1). Um cliente nunca escreve uma ordem nem um desvio ao longo da normal da parede (`WorldStackGuardTests`, `WorldDepthGuardTests` ficam vermelhas); a distancia vem de `WorldDepth`; os documentos de ecra leem `ScreenStack`.

     | Camada (da frente para tras) | Por | Quem desenha | O numero que se muda | Definicao que a esconde | Parede perdida | Cede o lugar |
     |---|---|---|---|---|---|---|
     | Sobreposicoes de dev (`Dev overlays`) | ecra (`ScreenStack.Dev` 10000) | `FrameTimeReadout` | -- | -- (so dev) | -- | -- |
     | Avisos do sistema (`System notices`: uma camada do documento das paginas) | ecra | `TsNotice` / `ArPopHost` | -- | -- | ficam | -- |
     | Paginas, takeovers, folhas (`Pages, takeovers, sheets`) | ecra (`ScreenStack.Pages` 10) | `AppScreensHost` | -- | -- | ficam | -- |
     | UI de ecra (`Screen UI`: barra de topo, doca, navegacao, barra do item, controlo do tempo, passo do tour, Azu) | ecra (`ScreenStack.Ui` 1, `Card` 2) | as paginas; `ScreenSeat` nas cenas | -- | -- | ficam | -- |
     | Camada de ecra do mundo (`World's screen layer`: chevrons, brilho da borda, ajudas de colocar, controlos da peca x escala mover repor, moldura do lugar escolhido, chevron de guia do painel) | ecra (`ScreenStack.World` -1, `WorldLayer.WorldRoot`) | `WorldLayers.Root`: `PlacingAidsView`, `PieceControlsView`, `ChosenPlaceGuide`, `WallPanelView` | -- | `wall.pointers`, `wall.hints`, `wall.minimap` | as ajudas escondem; cantos de procura | -- |
     | Setas da peca no mundo (`Piece controls`: so a malha das setas do gizmo) | faixa (7200) | `PieceGizmoView` | -- | -- | escondem | -- |
     | Ajudas 3D (`3D helpers`: seta 3D H3, chevrons do boneco H4; reservada) | faixa (7150) | (a chegar) | -- | `wall.hints` | escondem | -- |
     | Painel na parede (`Wall panel`: On tap, cartao) | faixa (7100) | `WallPanelView` | 1.2.8 > Classes > Wall panel > In front of the wall (10 cm; o On tap para aos 12) | -- | congela no vidro | passo 0 (o foco) |
     | Peca segurada (`Held piece`) | faixa (7000...7009) | `WorldPiece` | -- | -- | congela | -- |
     | Pecas a flutuar (`Floating pieces`: e mais tarde os agentes e particulas do Wall Life) | profundidade (10 cm em diante) | `WorldPiece` | 1.2.8 > At once > In front by | `wall.life` (Wall Life) | as outras desvanecem, a ativa congela | -- |
     | Peca encaixada (`Laid piece (snapped)`: 1 cm, ordena a 5,5 cm, pele da parede) | profundidade* | `WorldPiece` | -- | -- | desvanece (nao a ativa) | -- |
     | Marcadores, clusters, etiquetas (`Markers, clusters, labels`: 5 cm numa parede plana; numa sala 3D o ponto dos dados; a linha guia logo abaixo do seu marcador) | profundidade | `MarkerView`, `MarkerClusterView`, `MarkerLeaderLine` | 1.2.8 > Classes > Marker > In front of the wall (5 cm) | `wall.labels` (etiquetas) | desvanecem | passos 2-3 |
     | Linhas (`Lines`) | faixa (-20 / -19) | `WorldLineView` | -- | -- | desvanecem | fora da escada |
     | Superficie (`Surface (flush on the wall)`: ordem interna fixa mapa < entao e agora < hora do dia < repintar < remendo < animacao plana < moldura de destaque < See through; reservada) | superficie (-60...-32, passo 4) | (a chegar: Wall Life K1/K2, `WallHighlightView`) | -- | `wall.life` | desvanece | fora da escada |
     | Fantasma (`Ghost (behind the wall)`: parte atras da parede) | faixa (na malha da peca) | `PictureQuadContent` | -- | -- | -- | -- |
     | Foto da parede (`Wall photo (flat wall)`: parede plana) | faixa (-100) | `FlatWallView` | -- | `wall.photo` | -- | -- |
     | 3D opaco (`Opaque 3D`: modelos, pecas com dobradica; reservada) | opaco (buffer de profundidade) | (a chegar: `Object3DContent`) | -- | `wall.life` (dobradicas) | desvanece | fora da escada |

     Cada linha nomeia entre plicas a sua linha de `WorldStackRule.Layers`, pela mesma ordem e com o mesmo "Por" (`python tools/doc_check.py` fica vermelho se a tabela e o codigo divergirem). Guardas rapidas sem Unity: `kit_lint` S18 (ordem escrita fora de `WorldStackRule`), S19 (desvio ao longo da normal da parede fora de `WorldDepth`), S20 (ordem guardada em cenas e prefabs); cada uma com baseline que so encolhe, cada linha com a ronda que a tira.

     Peca a flutuar empurrada para menos de 5 cm vai para baixo dos marcadores. Entre coisas transparentes nao ha buffer de profundidade; o 3D opaco escreve-o e liga com o 1.o cliente 3D. As linhas reservadas tem um marcador de lugar no > da 1.2.8 > World layers.
  5. **Escolhas do visitante:** chaves declaradas no `<Dominio>Registrations` e lidas pelo `AppSettings`; memoria de pagina nao e definicao (vai no `PathPage`).
  6. **Editor e dados:** cada escolha do autor tem a sua linha (skill `editor-rows`); dados no esquema de `places/<id>.json` / `app/*.json`.
  7. **Prova:** prints nos 4 looks; as guardas verdes: `kit_lint` (S10 caminho e Back fora do router, S11 controlos crus do Unity, S12 movimento fora da porta, S13 rolar a mao, S14 mundo a mao, S18-20 ordem e profundidade do mundo a mao), `kit_catalog --check` (esqueleto sem `PathPage`), `settings_lint` (chaves, `PlayerPrefs`), `token_lint`, `MotionGateGuardTests`; um ficheiro que a ronda toca sai da baseline (`round_check`). O plano escreve uma linha por passo: "do esqueleto" / "feito aqui" / "n/a + porque".
- **Cinco niveis:** 1 superficies . 2 linhas e luz . 3 elementos . 4 componentes . 5 paginas. So os niveis 1 e 2 tem valores de aspeto; os outros escolhem (AT-272).
- **Dourado** so em tres sitios: CTA, Guia e a indicacao do caminho para um lugar (AT-217). Excecoes escritas: a moldura do escolhido (abaixo) e a festa do encaixe no Premium, selo + faiscas, 1 s (22 Dez).
- **Acento** (o que esta escolhido): azul nos dois claros; marfim `#E2D8C6` no Premium escuro; azul-ceu `#93B5EE` no Playful escuro (AT-253).
- **Cores dos grupos** (About, Media, Stories...) tem uma so casa, no tema; iguais na barra, no balao e nos botoes (AT-269).
- **Cores de categoria** (21 Dez): uma paleta global de 8 cores com a maior distancia de cor entre elas, para numerar e distinguir coisas (primeiro uso: os pontos da Media); os valores do modo claro valem nos 4 looks; texto sempre branco; cada cor o mais clara e suave que o contraste do texto deixa. Casa: nivel 1 do tema (`--ts-surf-category-1..8`, valores em `valores.md`); escolhida a paleta B (21 Dez). O numero e a identidade (para daltonicos a cor so ajuda). Disco com aro branco nos 4 looks.
- **Moldura do escolhido** (21 Dez): os cantos dourados suaves da maqueta sao a moldura universal do que esta escolhido numa imagem, foto ou 3D (4.o uso do dourado).
- **Playful** tem o mesmo vidro e relevo do Premium, com linha a mao a pincel fino em todos os elementos (AT-275). Playful escuro e azul-marinho, nunca roxo.
- **Azu** e sempre o explorador 3D, tambem onde um print mostra o azulejo antigo (AT-262).
- **Texto** a 5:1 ou mais contra o seu proprio fundo, botoes, icones e formas a 3:1, nos 4 looks e nas duas paredes de teste: normal e interior escuro (AT-264, KIT-FIX).
- **Uma peca por funcao.** Variante sem uso sai (AT-261).
- **Combinacao repetida = peca do kit** (21 Dez): pecas do kit combinadas da mesma maneira em 2 sitios ou mais (ex.: o ponto escolhido = numero + moldura + numero ao lado, na foto, 3D e 360) passam a ser uma peca do nivel 4, com a regra de posicao no kit; o dominio so a chama.
- **Texto que nao cabe num botao** (22 Dez): perde partes inteiras, da menos importante para a mais importante (ex.: "All . N . 1755 " -> "All . N " -> "All "); nunca corta uma palavra nem sai do ecra. Regra do kit, para todos os botoes com resumo.
- **Ponto escolhido: moldura por omissao, o cliente pode pedir a sua** (22 Dez): `TsPointLayer` mostra a moldura dourada por omissao; o cliente passa uma opcao (sem moldura) e recebe o ponto escolhido para o realcar ele mesmo. No 3D o realce e pintar a sub-parte do modelo com uma cor suave e transparente, que vem de um token do kit (nunca um valor do dominio). Uma so opcao na peca e um so token; a peca nunca sabe o que e um modelo 3D.
- **Esqueleto novo de pagina** (22 Dez): compoe um `PathPage` (U-KIT-PAGE). Abre a partir do botao que o abriu, fecha para ele, e o caminho, o < e o regresso "como deixaste" vem de graca; a pagina cliente so junta o seu estado proprio (`Capture`/`Restore`). O `PageView` ja o faz por omissao. Guarda: `kit_lint` S10. O caminho em si (cabeca, lista, router) e do dominio Nav bar (`navbar/_navbar.md` S3).
- **Peca nova do kit** (22 Dez): se mexe, pergunta a porta unica `UiMotion.Of(elemento, tipo)` (nunca um "reduzir movimento" seu); se se toca, responde pelo `TsPressable`/`TsTap` (pressao + som + vibracao); se rola sozinha, usa `TsScroll.GlideTo`. A guarda `MotionGateGuardTests` fica vermelha se nao. A pagina cliente nao faz nada disto: vem com as pecas.
- **Pagina nova ou esqueleto novo:** segue a skill `page-build` (esqueleto do kit primeiro, maiores pecas, movimento/som/vibracao do kit, caminho e estado pelo router, settings, Editor, dados, prints).
- **Desfazer / refazer** (21 Dez): so onde se edita: no runtime, as paginas que criam (Compose e afins), com um padrao partilhado do kit; no Editor offline, o do Editor (`DocumentHistory`). Nunca nas paginas de ver.
- Codigo das pecas: `Framework/Services/Runtime/Ui/Components/`. Valores: `Theme.default.asset`. O Editor passa a 1.2.1 a 1.2.10 pela ordem dos niveis (AT-270); os numeros aqui ja sao os novos.

# L2 code: Framework/Services/Runtime/Ui/Components/Page/ (13 .cs; TileStories.Services.Ui)
the page parts: head, Item bar, Chevron, Point marker, Empty, their tokens and USS

- CommandRowsWidthRule.cs -- The command bar under a world piece: its width and place.
- Page.uss -- The page's App tab parts (Services/Runtime/Ui/Components/Page): the Top bar (TsTopBar).
- PointMarkerPlaceRule.cs -- Where a point's number stands on its picture (TsPointLayer), pure.
- TsChevron.cs -- The Chevron: Primary opens a panel or page, Secondary a row.
- TsCommandRows.cs -- The Command rows: an item's two floors of commands (AT-208, MD-475/476).
- TsEmptyState.cs -- States > Empty: a target not there yet, with its own picture.
- TsIllustration.cs -- The kit's pictures: empty-state grid, audio disc, camera-off disc.
- TsItemBar.cs -- The Item bar: a bar panel holding the Guide, the list's thumbs...
- TsPointLayer.cs -- The Point layer: numbered points over a picture, model or 360.
- TsPointMarker.cs -- The Point marker: a numbered disc in its number's category colour.
- TsScreen.cs -- The page frame: one full screen of one form.
- TsScroll.cs -- The page scroller: no bars, fades its cuts, glides, carries drags.
- TsScrollPage.cs -- The scroll page: a page body that scrolls inside its host.
- TsTopBar.cs -- The Top bar (AT-65/136/204/214): every page head's one skeleton.

# L2 code: Framework/Services/Runtime/Ui/Components/Surfaces/ (35 .cs; TileStories.Services.Ui)
the Panel, Sheet, Top bar, Dialog and RoughFrame, their family USS; SheetStopRule (stops, snap, SnapFree), DockHeightRule, DockHeadRule

- ChosenBlurRule.cs -- The chosen disc's soft blur (AT-62): alpha, blur and drop tokens.
- DockHeadRule.cs -- What the dock's head row holds (MD-257, 264, 266, 267, 401): the...
- DockHeightRule.cs -- How high the dock stands, in centimetres on the screen and in...
- Glass/ (2) the glass surface's blur: the world behind the glass and its blur plan. Not the glass kind's tokens (Theme) nor the shader (Resources/TileStories/Ui/Glass)
- GlintRule.cs -- The glass glints of the V8 page (AT-236/238/239) as pure geometry.
- HandPenRule.cs -- The Playful hand line's pen: fine, soft, irregular, tapered, overshooting its start.
- HandShape.cs -- KIT-FIX (19 Dec, AT-275): Playful's hand-drawn shape.
- HandShapeRule.cs -- The Lab's hand generator as pure geometry: spec in, polygons out.
- Light/ (4) the moving light and the Live ground: TsLight, its shader graphs, the Live state and ground rules. Not their run-time materials (Resources/TileStories/Ui/Light)
- LineRule.cs -- Level 2 (AT-272/274/275): which lines and light a level-1 surface wears.
- Materials.uss -- Materials: the theme's wear materials on non-panel elements (TsMaterial.Wear: balloon, frame).
- SheetDrag.cs -- A sheet's vertical drag: the height follows the finger, then SheetMotion rests...
- SheetMotion.cs -- A sheet's height, stops and drag: the engine of the dock and...
- SheetStopRule.cs -- The App tab's sheet stops: TsSheet's and the card's (its own options:...
- SurfaceRule.cs -- The App tab's level 1 (AT-263/265): a surface's tokens and nesting.
- Surfaces.uss -- Surfaces: the App tab's surface kinds and their container.
- TopBarRule.cs -- The top bar gradient: flat to the hold point, then fading.
- TsBackdrop.cs -- The picture backdrop: the wall's picture drifting, a drawn veil, Playful's hills.
- TsFade.cs -- The fade part: a drawn one-colour gradient over its parent, stops from...
- TsGlint.cs -- The glass glints child (AT-236/238): GlintRule's lights, before the hand line.
- TsGrabber.cs -- The Grabber: the short bar a sheet is pulled and tapped by.
- TsHalo.cs -- The CTA light round a lit part's shape, painted only outside it.
- TsHills.cs -- Two hand-drawn hills (accent behind, ground in front), shown where --ts-hills is...
- TsMaterial.cs -- Dresses a non-panel element in one of the theme's wear materials (balloon,...
- TsPanel.cs -- The Panel: the container that wears a surface kind (TsSurface); lit (CTA),...
- TsPanelBar.cs -- The Panel bar (1.2.6, MD-482): a page's top or bottom bar surface.
- TsRoughFrame.cs -- Playful's hand-drawn part, painted past its box.
- TsSheet.cs -- The Sheet: Peek, Half or Full with its grabber; the dock: free...
- TsSurface.cs -- TsSurface: the App tab's surfaces.
- TsTextPanel.cs -- The text panel (V12d item page, AT-255): a glass panel with its...
- TsVeil.cs -- The Veil: the mode's glass over what lies under a piece.
- TsVolume.cs -- The volume child: VolumeRule's layers for a surface.
- VolumeRule.cs -- Premium's volume as geometry: shadow lists in, rows out.

# L2 code: Framework/Services/Runtime/Ui/Theme/ (15 .cs; TileStories.Services.Ui)
the theme: ThemeAsset, ThemeController, the generated USS and the .tss every panel loads

- Fonts/ (0) the app's two faces as static TMP + UI Toolkit (+ halo) font assets; README.txt says how they are built
- Generated/ (0) Theme.default.uss: GENERATED from the theme asset by ThemeUssGenerator; never edited by hand
- KitTheme.cs -- A pure kit rule's theme read (U-CL K9b, KIT-17/18, C2-2): the kit's...
- Rules/ (8) the theme table's pure rules: resolve, design cells, the one generated sheet
- ThemeAsset.cs -- The app's look as DATA (_3.3 R12.1, M2.0): the ONE source of...
- ThemeAssetTable.cs -- The ThemeAsset read as the kit's ThemeTable, values written the Lab's way.
- ThemeColour.cs -- The theme's colour reading and arithmetic (U-KIT-CLEAN): CSS colour text to a...
- ThemeController.cs -- Marks a screen's root with the app's look: the sheet's root classes.
- ThemeResolver.cs -- A theme's values for one look, for C# (_3.3 R12.1): the card's...
- ThemeTable.cs -- The kinds of a theme token, in the order every set lays...

# L2 code: Framework/Services/Runtime/Resources/TileStories/Themes/ (0 .cs; TileStories.Services)
Theme.default.asset: the shipped theme (ThemeController loads TileStories/Themes/Theme.default)


# L2 design: the pack's kit parts (kit.md rows)

- TsPanelBar: file ``Ui/Components/Surfaces/TsPanelBar.cs`` . block .ts-panelbar
- The Panel bar (1.2.6, MD-482): a page's top or bottom bar surface.
- options: Surface; Side
- demo pages: Pages, Templates, V12Page
- TsTopBar: file ``Ui/Components/Page/TsTopBar.cs`` . block .ts-topbar
- The Top bar (AT-65/136/204/214): every page head's one skeleton.
- options: -
- demo pages: Level4, Pages, Templates, V12Page

# L2 design: kit parts the Paths files use (87, most used first; reuse them, never copy)

- TsIcons, TsText, TsIconButton, TsNavBar, TsDivider, TsButton, TsSurface, TsIcon, TsChevron, TsField, TsPanel, TsSheet, TsListRow, TsScreen, TsTimeline, TsTap, TsStatusDot, TsChip, TsSegmented, TsVolume, TsProgress, EdgeIndicatorView, SubRowView, TsNotice (+63 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- TsIcons: file ``Ui/Components/Icons/TsIcons.cs`` . block -
- The kit's icons by function: drawing, family, state pair, frames, mood.
- options: -
- demo pages: Icons, Level4, Pages
- TsText: file ``Ui/Components/Type/TsText.cs`` . block .ts-type
- A line of words in one type role, on its size token.
- options: Caps; Gold; Quiet; Lead; Words; Role; Weight; UnityBox; Italic; Ellipsis; Align; On; LeadRule; WallDot; Roles: display-xl, display, title, heading, body, open, label, lead, chip, caption, small, tab, eyebrow, stat, ...
- demo pages: Effects, Helpers, Icons, Level4, Levels
- TsIconButton: file ``Ui/Components/Buttons/TsIconButton.cs`` . block .ts-ibtn
- The Icon button: the kit's disc in a 48 pt target.
- options: Icon; Kind; Size; Context; OverMedia; Label; Named; Kinds: glass, solid, main, plain; Sizes: s, m, l; Contexts: chrome, field, head; Faces: balloon
- demo pages: Icons, Level4, Levels, Marks, MediaControls
- TsNavBar: file ``Ui/Components/Nav/TsNavBar.cs`` . block .ts-navbar
- The Navigation bar: one painted bar of items, one chosen.
- options: -
- demo pages: Level4, Pages, Templates, V11Page, V12Page
- TsDivider: file ``Ui/Components/Lists/TsDivider.cs`` . block .ts-divider
- The Divider: the kit's one separator, five levels from plain to artistic.
- options: Form; Down; Fine; FormNames: Base line, Light line, Line with symbol, Tile line, Important line
- demo pages: Levels, Separators, V12Page
- TsButton: file ``Ui/Components/Buttons/TsButton.cs`` . block .ts-btn
- The Button: main, tonal, glass, outline, text, soft, positive or CTA.
- options: Words; Kind; Size; Icon; Full; Kinds: main, tonal, glass, outline, outline-bold, text, positive, cta; Sizes: s, m
- demo pages: Icons, Levels, Pages, Templates, V11Page
- TsSurface: file ``Ui/Components/Surfaces/TsSurface.cs`` . block .ts-surface
- TsSurface: the App tab's surfaces.
- options: Kinds: glass, solid, ink, well, stage, card, nested, bar, sheet, stack; Sizes: s, m, l; LevelSizes: s, m, l, round; Hues: about, stories, media, play, visit, guides, community, animate; Inks: about, stories, media, ...
- demo pages: Levels, Pages, Separators, V11Page, V12Page
- TsIcon: file ``Ui/Components/Icons/TsIcon.cs`` . block -
- One UI line icon, drawn with Painter2D at the look's icon stroke.
- options: Function; Bold; Filled
- demo pages: Icons, Level4, MediaControls, Pages, Sheet

- Total 36092 bytes (budget 23771: one section 22000, each more 2500, + the rules block): WARNING over budget by 12321, nothing cut; biggest cards: app-tab rules 11306, L0 4599, kit 4045
