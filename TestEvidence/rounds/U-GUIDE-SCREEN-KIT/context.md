# Context: U-GUIDE-SCREEN-KIT (generated: `python tools/ctx.py --round U-GUIDE-SCREEN-KIT`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/Guide/Runtime/Mascot": "4db04b13c734", "card:code:TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes": "f96c0004d572", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers": "bd3e48eed884", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Effects/Comet": "2ef6f9222b07", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Theme": "2acb6f9c3494", "card:code:TileStories/Assets/Framework/TestKit/EditMode/Guards": "6b27857e3ace", "card:kit parts": "05756eec391b", "pack": "9907a1aa4ae2", "proj_guides/domains/guide/_guide.md#all": "f177545cf140"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: none named with a section.
- Owners named: 1; names that resolve to nothing: 0.
- Bytes per card: L0 4599, rules 1771, L1 Guide 4106, L1 TestKit 1813, kit 4517, app-tab rules 14221, code:Framework/Guide/Runtime/Mascot 900, code:Framework/Services/Runtime/Ui/Components/Helpers 1009, code:Framework/Services/Runtime/Ui/Theme 1119, code:Framework/Services/Runtime/Resources/TileStories/Themes 195, code:Framework/TestKit/EditMode/Guards 3857, code:Framework/Services/Runtime/Ui/Effects/Comet 373, kit parts 206, kit parts in Paths 2810, test fixtures 291

# L0 project (always; 5 dimensions, one line a node; descend: `ctx.py --level L1 <Domain>`, `--level L2 <id>`)

## code `TileStories/Assets/Framework/<Domain>` (.cs files; ids `code:<path>`)
- Album (0; no asm) the album, keepsakes and What next (M11): today only its interface words
- AppShell (143; AppShell L15) the composition root: what names every owner
- Card (430; Card L8) the card: sheet, blocks, elements, navigation, media viewers, audio, video, preview, AR placement
- DevTools (27; DevTools) assembly TileStories.DevTools (Editor and development builds only, namespace TileStories.DevTools): the...
- Feedback (24; Feedback L14) consent, opinion and corrections, the study's surveys (M13): the questionnaire engine, its rules and words
- Find (40; Find L7) the one finder: the search index, query state, filter, results and the minimap
- Games (0; no asm) the wall's games (M7): today only its interface words
- Geo (4; Geo L6) the city and its map layers (M9); since M4 the wall's georeference record (geo.json) and its site handed...
- Guide (87; Guide L9) the guide (_6.10_Guide_Kit; born in M1 with one tour step): the tour, its voice packs; later the dock, the...
- Media (177; Media L7) the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's...
- PoiEditor (254; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (624; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (85; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
- Wall (396; Wall L4) the painted wall in AR: config, session, tracking, markers, selection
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
- L5 page skeletons 5 . L4 components 54 . L3 elements 18 . L2 lines and type 10 . L1 surfaces 15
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

# L1 Guide (`Framework/Guide`; asm Guide L9 -> Media, WallTime, Wall, Data, Services, Services.Ui)

the guide (_6.10_Guide_Kit; born in M1 with one tour step): the tour, its voice packs; later the dock, the mascot, guidance and Ask

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Guide/<folder>`)
- Editor/ (6) the guide's Editor rows and tools (TileStories.Editor by .asmref): voice, poses, show targets, the mascot's controller builder. Never runtime code
- Runtime/ (51) assembly TileStories.Guide (the guide, its mascot Azu, tours, asking, shows): runtime code by feature folder. Editor rows go in Guide/Editor, tests in Guide/Tests, kit parts in the App tab kit
- Runtime/Ask/ (2) asking the guide on a place: the visit's conversation and the guide's panel. Not the suggested-question rules (Rules/Ask) nor the panel's surface (the kit's TsPanel) [sub: Screen]
- Runtime/Data/ (3) the guide's records (TileStories.Data by .asmref): guide.json, a place's guide script, voice set manifests. Plain values only, no logic
- Runtime/Mascot/ (12) the guide mascot on screens [sub: Screen]
- Runtime/Records/ (2) the guide's rule records (voice plan, sources, device facts)
- Runtime/Rules/ (15) pure rules: Guide (Rules/<Feature>/, 10 S1.4) [sub: Ask, Show, Tour, Voice]
- Runtime/Show/ (1) plays a show the visitor's way with the App tab's demo hand. Not where a target is (each domain's Show/ resolver) nor the hand's look (the kit's TsDemoHand)
- Runtime/Tour/ (7) the tour: its runner and its host on the session, the caption in Screen/ [sub: Screen]
- Runtime/Voice/ (8) the guide's one voice: the service, its player, the live voice, the packs, the spoken lines
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Tests/ (30) Guide's tests (the test assemblies by .asmref): rules and views of the guide, the mascot and tours. Shared fixtures go in TestKit
- Tests/EditMode/ (28) the guide's EditMode tests (TileStories.Editor.Tests by .asmref): its rules and Editor rows. Scene tests go in PlayMode
- Tests/PlayMode/ (2) the guide's PlayMode tests (TileStories.Tests.Runtime by .asmref): the tour and the voice on the real LivingRoom scene

## editor nodes it owns (`ed:<number>`)
- 3.3.7 Guide script (10 rows, decided): the place's tour, its questions, game words, jokes and the tour's end here
- 7.0 Media (1 rows, later): the guide's music tracks and voice files, each with its record
- 7.1 The mascot (3 rows, decided): who it is, its look, voice, speech on screen, manner, gestures and how it...
- 7.1.1 Who and look (7 rows, decided): who it is, its character, its 3D model and props
- 7.1.2 Voice and guide (8 rows, decided): its voice and who may hear which, its speed, the answers, the music under...
- 7.1.3 Speech on screen and captions (7 rows, decided): how its words show while it speaks, and the captions
- 7.1.4 Manner and moments (6 rows, decided): how big, how lively, how it speaks and moves; its introduction and its walk
- 7.1.5 Gestures (4 rows, decided): the gesture library: placement, expression, attention, idle
- 7.1.6 Asking the visitor (1 rows, decided): the insistence ladder, one per audience
- 7.2 The tour (14 rows, decided): the story told: from the card, focus, the panel, the ways in, in the...
- 7.3 Games on the tour (6 rows, decided): the tour's pacing of its games: the quiz, Don't say it!, Find it on...
- 7.4 The mascot speaks up (7 rows, decided): tips, remarks, play and walkthroughs, Azu's offers; the first pages by a link
- 7.5 Ask the mascot (10 rows, decided): the visitor's questions: what the visitor sees, what the mascot reads, the engine

## data families (`data:<family>`)
- owns none
- reads app.profiles=app/profiles.json [Services]

## settings (`set:<key>`)
- 2 The guide [Guide, Services]

## kit parts its code uses (`kit:<Part>`)
- TsAvatarButton, TsBadge, TsBubble, TsChip, TsComet, TsDemoHand, TsField, TsGrabber, TsIconButton, TsIcons, TsListRow, TsMini, TsPanel, TsProgress, TsReadAlong, TsSheet, TsShowFrame, TsTap, TsText, TsTransport, TsVoiceRecorder, TsVoiceWave

# L1 TestKit (`Framework/TestKit`; asm Editor.Tests -> Editor, Tests.Runtime, Card, WallTime, Media, Geo, Guide, Feedback, Find, Wall, Data, Services.Ui, Services, LookKit, AppShell, DevTools)

the test assemblies' homes: shared fixtures and the architecture guards

## code folders (.cs files; line = what it holds, what does not go there; ids `code:TestKit/<folder>`)
- EditMode/ (65) assembly TileStories.Editor.Tests: the shared EditMode fixtures and the source-scanning guards
- EditMode/Guards/ (36) the architecture and kit-use guards over the whole project (domain shape, composition root, kit use, skins) and their allowances. Not a domain's own tests (its Tests/ folder)
- PlayMode/ (20) assembly TileStories.Tests.Runtime: the shared PlayMode fixtures (TestPaths, TestEvidence, FixedFrameForTheRun, ReferenceCard)

## editor nodes it owns (`ed:<number>`)

## data families (`data:<family>`)
- owns none

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- EdgeIndicatorView, FullBalloonView, PageView, PathLineView, PathListView, ScrollPaper, SubRowArc, SubRowView, TsAnimatedIcon, TsAvatarButton, TsBackdrop, TsBadge, TsBubble, TsButton, TsChevron, TsChip, TsChoice, TsComet, TsCommandRows, TsDemoArc, TsDemoHand, TsDivider, TsDots, TsFade, TsField, TsFilterPanel, TsGlassSource, TsGlint, TsHalo, TsIcon, TsIconButton, TsIcons, TsIllustration, TsItemPage, TsLight, TsListRow, TsLiveGround, TsMaskedImage, TsMaterial, TsMediaFrame, TsMini, TsMiniPlan, TsNavBar, TsNotice, TsOpenRow, TsPanel, TsPanelBar, TsPeriodKey, TsPlaceFloat, TsPressable, TsProgress, TsReadAlong, TsRoughFrame, TsScreen, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStatusDot, TsSurface, TsSwitch, TsTap, TsText, TsTiles, TsTimeline, TsTopBar, TsTransport, TsVoiceRecorder, TsVoiceWave, TsVolume

# Kit card (visible work): L5 + L4 name -- what, L3 names (`kit:<Part>` for a full row; L2/L1: `kit:L2`, `kit:L1`)

## L5 page skeletons (5)
- PageView -- A page over its host: head, page area, path...
- PathPage -- One page on the app's path: every page skeleton...
- TsItemPage -- The item page skeleton (U-KIT-ITEM, level 5): one item...
- TsScreen -- The page frame: one full screen of one form.
- TsScrollPage -- The scroll page: a page body that scrolls inside...
## L4 components (54)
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
- TsFloatPlayer -- The Float player: a playing video left small at...
- TsIllustration -- The kit's pictures: empty-state grid, audio disc, camera-off disc.
- TsItemBar -- The Item bar: a bar panel holding the Guide,...
- TsItemPanel -- The item panel: an item page's description under the...
- TsList -- A list: rows with dividers between them, on the...
- TsListRow -- A list row: icon, words, a line and a...
- TsMaskedImage -- A picture clipped to the look's content motif by...
- TsMediaFrame -- The Media frame: every block picture's frame.
- TsMediaGrid -- The media grid (U-CL C7): rows of TsMediaTile, a...
- TsMediaTile -- The media tile: one picture tile for every grid...
- TsMini -- The Mini: the card's small sheet at the screen's...
- TsMiniPlan -- A mini-plan: a 360's compass tile or a wall...
- TsNavBar -- The Navigation bar: one painted bar of items, one...
- TsNotice -- A system notice or toast: the app speaking about...
- TsOpenRow -- The Open Row: a preview's last line that opens...
- TsPeriodHead -- The period section header: date key, name, count, line...
- TsPictureLink -- The Picture link: a link to a media item,...
- TsPlaceFloat -- The place float: what a place opens on the...
- TsPlayList -- The Play list: an in-page list of things that...
- TsPointLayer -- The Point layer: numbered points over a picture, model...
- TsPointList -- The Point list: an item's numbered points in its...
- TsPointMarker -- The Point marker: a numbered disc in its number's...
- TsScroll -- The page scroller: no bars, fades its cuts, glides,...
- TsShowFrame -- The App tab's "Show frame": camera corners round what...
- TsStage -- The Stage: what stands in an item's frame, its...
- TsStatusRow -- The status row: a state told on its own...
- TsTimeline -- The Timeline: Media's lanes, period grid, or dated story...
- TsTopBar -- The Top bar (AT-65/136/204/214): every page head's one skeleton.
- TsTransfer -- The Transfer: a download's plate with its state and...
- TsTransport -- The transport: one owner of the play, pause, seek...
- TsVoiceRecorder -- The Voice recorder: veil, tap plate, hold pill and...
- TsVoiceWave -- The voice wave: rounded bars following a voice or...
## L3 elements (18)
- TsAvatarButton, TsButton, TsButtonStack, TsChip, TsChipRow, TsField, TsIcon, TsIconButton, TsIcons, TsPeriodKey, TsPressable, TsProgress, TsSegmented, TsSlider, TsStars, TsStatusDot, TsSwitch, TsTap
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
     | Setas da peca no mundo (`Piece controls`: as setas de mover H6, `TsMoveArrows`) | faixa (7200) | `PieceGizmoView` (pede `Helpers.Show(Move)`; nao desenha) | -- | -- | escondem | -- |
     | Ajudas 3D (`3D helpers`: seta 3D H3 `TsHelperArrow`, boneco H4-D + chevrons no chao `TsHelperFigure`; U-KIT-HELPERS-2) | faixa (7150) | `Helpers` (pedidas por `PlacingAidsView`; demo `HelpersWorldDemo`); sem distancia a parede no censo | -- | `wall.hints` | escondem | -- |
     | Painel na parede (`Wall panel`: On tap, cartao) | faixa (7100) | `WallPanelView` | 1.2.8 > Classes > Wall panel > In front of the wall (10 cm; o On tap para aos 12) | -- | congela no vidro | passo 0 (o foco) |
     | Peca segurada (`Held piece`) | faixa (7000...7009) | `WorldPiece` | -- | -- | congela | -- |
     | Pecas a flutuar (`Floating pieces`: e mais tarde os agentes e particulas do Wall Life) | profundidade (10 cm em diante) | `WorldPiece` | 1.2.8 > At once > In front by | `wall.life` (Wall Life) | as outras desvanecem, a ativa congela | -- |
     | Peca encaixada (`Laid piece (snapped)`: 1 cm, ordena a 5,5 cm, pele da parede) | profundidade* | `WorldPiece` | -- | -- | desvanece (nao a ativa) | -- |
     | Marcadores, clusters, etiquetas (`Markers, clusters, labels`: 5 cm numa parede plana; numa sala 3D o ponto dos dados; a linha guia logo abaixo do seu marcador) | profundidade | `MarkerView`, `MarkerClusterView`, `MarkerLeaderLine` | 1.2.8 > Classes > Marker > In front of the wall (5 cm) | `wall.labels` (etiquetas) | desvanecem | passos 2-3 |
     | Linhas (`Lines`) | faixa (-20 / -19) | `WorldLineView` | -- | -- | desvanecem | fora da escada |
     | Superficie (`Surface (flush on the wall)`: ordem interna fixa mapa < entao e agora < hora do dia < repintar < remendo < animacao plana < moldura de destaque < See through; reservada) | superficie (-60...-32, passo 4) | `SeeThroughView` (`PictureQuadContent`, U-WC2-6b); a chegar: Wall Life K1/K2, `WallHighlightView` | -- | `wall.life` | desvanece | fora da escada |
     | Fantasma (`Ghost (behind the wall)`: parte atras da parede) | faixa (na malha da peca) | `PictureQuadContent` | -- | -- | -- | -- |
     | Foto da parede (`Wall photo (flat wall)`: parede plana) | faixa (-100) | `FlatWallView` | -- | `wall.photo` | -- | -- |
     | 3D opaco (`Opaque 3D`: modelos (U-MD-3D-WORLD), pecas com dobradica a chegar) | opaco (buffer de profundidade) | `Object3DContent` | -- | `wall.life` (dobradicas) | desvanece | fora da escada |

     Cada linha nomeia entre plicas a sua linha de `WorldStackRule.Layers`, pela mesma ordem e com o mesmo "Por" (`python tools/doc_check.py` fica vermelho se a tabela e o codigo divergirem). Guardas rapidas sem Unity: `kit_lint` S18 (ordem escrita fora de `WorldStackRule`), S19 (desvio ao longo da normal da parede fora de `WorldDepth`), S20 (ordem guardada em cenas e prefabs); cada uma com baseline que so encolhe, cada linha com a ronda que a tira.

     Peca a flutuar empurrada para menos de 5 cm vai para baixo dos marcadores. Entre coisas transparentes nao ha buffer de profundidade; o 3D opaco escreve-o e liga com o 1.o cliente 3D. As linhas reservadas tem um marcador de lugar no > da 1.2.8 > World layers.
  5. **Escolhas do visitante:** chaves declaradas no `<Dominio>Registrations` e lidas pelo `AppSettings`; memoria de pagina nao e definicao (vai no `PathPage`).
  6. **Editor e dados:** cada escolha do autor tem a sua linha (skill `editor-rows`); dados no esquema de `places/<id>.json` / `app/*.json`.
  7. **Prova:** prints nos 4 looks; as guardas verdes: `kit_lint` (S10 caminho e Back fora do router, S11 controlos crus do Unity, S12 movimento fora da porta, S13 rolar a mao, S14 mundo a mao, S18-20 ordem e profundidade do mundo a mao, S22 divisor, ecra inteiro ou Back interno de uma pagina de item fora de `TsItemPage`), `kit_catalog --check` (esqueleto sem `PathPage`), `settings_lint` (chaves, `PlayerPrefs`), `token_lint`, `MotionGateGuardTests`; um ficheiro que a ronda toca sai da baseline (`round_check`). O plano escreve uma linha por passo: "do esqueleto" / "feito aqui" / "n/a + porque".
- **Cinco niveis:** 1 superficies . 2 linhas e luz . 3 elementos . 4 componentes . 5 paginas. So os niveis 1 e 2 tem valores de aspeto; os outros escolhem (AT-272).
- **Dourado** so em tres sitios: CTA, Guia e a indicacao do caminho para um lugar (AT-217). Excecoes escritas: a moldura do escolhido (abaixo), a festa do encaixe (Rim: brilho, luz a volta da peca, onda, faiscas e ok dourados, 1,2 s) e o painel do objetivo de jogo (estrelas, raios, CTA dourado) (U-KIT-HELPERS-3).
- **Festas (U-KIT-HELPERS-3):** um so dono, `Helpers.Celebrate(kind, target, owner)` (Snap . Resnap . Goal . Route); formas em `app/helpers.json > celebrate{snap, goal}` (Rim/Seal/Burst/Off; Stars/Medal/Confetti), editaveis na 1.2.7 Celebration com > por forma; peca nova `TsStars` (L3, 0-3); Reduzir movimento = formas paradas; orcamento <= 4 draw calls, <= 40 particulas, sem flash de ecra inteiro (`TestEvidence/rounds/U-KIT-HELPERS-3/cost.txt`). O painel do objetivo nao e um aviso: fica na linha Screen UI do cliente, na placa do kit (`ComponentPicks.Search`, texto >= 5:1 sobre a parede nos 4 looks); toda forma de objetivo (Stars, Medal, Confetti) leva a acao do jogo no CTA, apanha os toques e fecha no CTA ou no < (`Helpers.Back`, primeiro passo do Back da app). Valores de aspeto em `--ts-cmp-celebrate-*`; a medalha usa o par estavel `--ts-wall-mark` / `--ts-on-wall-mark`.
- **Acento** (o que esta escolhido): azul nos dois claros; marfim `#E2D8C6` no Premium escuro; azul-ceu `#93B5EE` no Playful escuro (AT-253).
- **Cores dos grupos** (About, Media, Stories...) tem uma so casa, no tema; iguais na barra, no balao e nos botoes (AT-269).
- **Cores de categoria** (21 Dez): uma paleta global de 8 cores com a maior distancia de cor entre elas, para numerar e distinguir coisas (primeiro uso: os pontos da Media); os valores do modo claro valem nos 4 looks; texto sempre branco; cada cor o mais clara e suave que o contraste do texto deixa. Casa: nivel 1 do tema (`--ts-surf-category-1..8`, valores em `valores.md`); escolhida a paleta B (21 Dez). O numero e a identidade (para daltonicos a cor so ajuda). Disco com aro branco nos 4 looks.
- **Moldura do escolhido** (21 Dez): os cantos dourados suaves da maqueta sao a moldura universal do que esta escolhido numa imagem, foto ou 3D (4.o uso do dourado). Na parede (`WallHighlightView`) usa os seus tracos: `--ts-cmp-show-frame-wall-stroke` 5 pt, `-wall-under` 1,5 pt, `-wall-glow-width` 14 pt (o ecra fica nos 3 / 1 / 7); a respiracao na parede nunca desce abaixo de `--ts-cmp-show-frame-wall-breath-low` 0,85 (cantos dourados firmes, H13) (U-KIT-HELPERS-5).
- **Moldura das pecas no mundo** (U-WC2-7, frame A): foto e video levam aro de vidro de cantos redondos (`--ts-cmp-piece-frame-rim` 3 pt, raio `--ts-radius-s`), linha escura por fora (`-under` 0,75 pt), o contorno do kit e a sombra `--ts-shadow-raised`, com uma luz fraca a correr sobre o aro e a linha, com halo (`--ts-cmp-piece-frame-run-alpha`, `-halo` 2 aros, uma volta em `--ts-duration-piece-frame-lap` 12 s, cada peca na sua fase); a escolhida: aro dourado (`-rim-gold` 0,85), contorno CTA, brilho dourado e luz dourada de cabeca branca (`-run-alpha-chosen` 0,9, `-lap-chosen` 6 s); 3D sem moldura; as tintas do Premium claro nos 4 looks (`ShowFrameRule.Piece`); Reduzir movimento = luz parada. Desenho: `PieceFrameView` (contentor), na malha da peca.
- **Luz suave** (U-KIT-HELPERS-5): o brilho da borda (elipse ou contorno), os raios do objetivo e os brilhos do vidro sao uma so malha com alfa por vertice (`SoftFill`): sem bandas; a elipse fica centrada na corrida, a corrida colada a borda da area da camara; a luz e o dourado da corrida (`--ts-cmp-edge-glow-light` -> `--ts-wall-mark`, pico 0,5), a corrida do Toward nunca abaixo de `--ts-cmp-helper-toward-low` 0,85 (>= 3:1 sobre a parede), o contorno (Rim) numa faixa por dentro da area (`--ts-cmp-edge-rim-spread`); raios a 0,4.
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

# L2 code: Framework/Guide/Runtime/Mascot/ (12 .cs; TileStories.Guide)
the guide mascot on screens

- AzuPlacement.cs -- DC-194, DC-195, DC-157, DC-172, LY2-06 (pure; the Lab's mascot/placement.js azSitSpot, guide/dock.js besideWords):...
- DropHomeRule.cs -- DC-193, DC-219 (pure).
- MascotAnimator.cs -- DC-198 in Unity: the base controller (Mascot.controller, written by Tools > TileStories...
- MascotContract.cs -- DC-198: the app's interface to any mascot.
- MascotPresence.cs -- Where the one Azu is (DC-192) and how he moves between places.
- MascotPresenceHost.cs -- Keeps the one Azu where MascotPresence says; a move is a jump.
- MascotProfile.cs -- DC-62, DC-73: every button, face, figure and balloon reads the mascot here,...
- MascotSources.cs -- DC-198 for one mascot: each pose's clip (the data's `clip`, "" =...
- Screen/ (4) the mascot figure view, its sheet and its still picture

# L2 code: Framework/Services/Runtime/Ui/Components/Helpers/ (9 .cs; TileStories.Services.Ui)
the helpers' one owner (Helpers.Show: every direction chevron, frame, comet and beacon a domain shows) and the minimap beacon. Not a domain's geometry (the client passes it)

- HelperBeacon.cs -- The beacon (H5): a place to go to; asked of Helpers.Show.
- HelperBody.cs -- A 3D helper's body: one mesh, one renderer, seated by its client.
- Helpers.cs -- The helpers' one owner (kit L4): clients ask Show or Celebrate.
- HelperShapes.cs -- The 3D helpers' one mesh builder; parts tinted by group.
- TsHelperArrow.cs -- The pointer arrow (H3): an extruded 3D arrow facing the camera.
- TsHelperFigure.cs -- The visitor figure (H4-D) and its green chevrons lying on the floor.
- TsMoveArrows.cs -- The move arrows (H6): three pairs of 3D arrows round a piece.
- TsStars.cs -- The Stars (Level 3): 0-3 stars, the middle one larger.
- WallHighlightView.cs -- The show frame flush on the wall (H13): one flat line mesh.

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


# L2 code: Framework/TestKit/EditMode/Guards/ (36 .cs; TileStories.Editor.Tests)
the architecture and kit-use guards over the whole project (domain shape, composition root, kit use, skins) and their allowances. Not a domain's own tests (its Tests/ folder)

- AzuFaceGuardTests.cs -- Azu in the kit is the Guide's mascot, the 3D explorer (KIT-U4B...
- CommandRowsGuardTests.cs -- G-CR: an item's command rows are the kit's (U-CL C6, AT-207/208).
- CompositionRootGuardTests.cs -- The composition root's hand lists, guarded: AppActions.Build, AppDocumentFamilies.Build, AppSaveSlices.Build, AppMetricEvents.Build, AppOfflineForms.Build...
- ControlGuardTests.cs -- G-B: every button and control is the kit's (U-CL C5, AT-215).
- DemoPageStyleGuardTests.cs -- A look value in a demo page hides a kit defect (the...
- DomainCategoryGuardTests.cs -- Every test fixture carries its domain's category: the Feature tier's handle.
- DomainShapeTests.cs -- Every domain has the same shape, read from its folders and asmdefs.
- GameViewUnfocusedTests.cs -- Play Mode never focuses a Game view; setting it opens nothing.
- GlobalSkinGuardTests.cs -- The global skin guard: domain sheets place kit parts, never paint them.
- KitUseAllowances.cs -- The kit-use guards' allowances: each file's hits and its zeroing round.
- KitUseGuardSpec.cs -- Kit-use guards per runtime file, held to KitUseAllowances.
- KitUseGuardTests.cs -- The kit-use guards in ratchet mode, per runtime file.
- LiteralGuardSpec.cs -- UiKitGuardTests' rules (M2 step 0 #8; _6.0 S1 guards: "no literal colour,...
- LiteralGuardSpecTests.cs -- The literal guard's rules (UiKitGuardTests, M2 step 0 #8: "a mutation (insert...
- MotionGateGuardTests.cs -- Kit parts ask UiMotion.Of and tap through TsTap, nothing own.
- MutableStaticScan.cs -- The one mutable-static detector of the source guards (StaticStateGuardTests, RulePurityTests).
- NoChainedTestRunsTests.cs -- No code starts a test run from inside the Editor.
- NodeNumberGuardTests.cs -- The node-number guard (ED-13): code names an Editor node by its id;...
- NoMarkTagTests.cs -- DC-176: TsReadAlong (App tab) paints the reading behind any text; the `<mark>`...
- NoMascotLiteralsTests.cs -- DC-62, DC-73: buttons, faces, figures and balloons read the mascot from MascotProfile,...
- NoNewResourcesFolderTests.cs -- No new shipping Resources folder: everything in one ships in every build.
- NoProfileLiteralsTests.cs -- Behaviour never reads a profile option's name: no such literal in runtime...
- NoRawModalTests.cs -- No modal outside the two wrappers, EditorDecision and EditorFilePicker.
- NoRawWindowTests.cs -- No Editor window opened or focused outside UnityBehind or a [MenuItem] method.
- PageTopGuardTests.cs -- G-T: a page's top is the one kit top bar's.
- PanelGuardTests.cs -- G-PN: a panel's face, edge and corners are the kit's.
- PlayfulOutlineGuardTests.cs -- Playful outlines, rules and underlines: drawn only by the hand painter.
- PoiEditorPartialRatchetTests.cs -- The ratchet on the window's partial class: its legacy files, a list...
- PressableTextGuardTests.cs -- No code reads Button.text off a kit tap part: its words are...
- RawDebugLogRatchetTests.cs -- No new raw Debug.Log( (_6.0 section 4.6; 20-code-quality 2.1): every TileStories line...
- ScopedCellsGuardTests.cs -- Every cell field of the wall's data says what it varies by.
- SourceRoots.cs -- The runtime's source folders and assemblies, computed from disk, never hand-listed.
- TsLightOwnerTests.cs -- DC-160: TsLight (App tab) owns the RimSweep and SectionGlass materials, moved out...
- UiKitGuardTests.cs -- The UI kit's literal guard: no literal colour or px No literal...
- WordCellsGuardTests.cs -- Every visitor text of the wall's data is word cells.
- WorldBarGuardTests.cs -- G-W: the bars over the world wear the kit's look A domain...

# L2 code: Framework/Services/Runtime/Ui/Effects/Comet/ (2 .cs; TileStories.Services.Ui)
the Comet effect: the guide light's sharp head and fading tail, rule and trail. Not who plays it (the Live panel, the guide)

- CometRule.cs -- The App tab effect "Comet" (1.2.7, DC-217), pure: the one look of...
- TsComet.cs -- The App tab effect "Comet": a gold trail along a path.

# L2 design: the pack's kit parts (kit.md rows)

- TsComet: file ``Ui/Effects/Comet/TsComet.cs`` . block .ts-comet
- The App tab effect "Comet": a gold trail along a path.
- options: Ribbon
- demo pages: -

# L2 design: kit parts the Paths files use (98, most used first; reuse them, never copy)

- TsIcons, TsText, TsIconButton, TsNavBar, TsTopBar, TsDivider, TsButton, TsSurface, TsIcon, TsPanelBar, TsPanel, TsChevron, TsField, TsAvatarButton, TsSheet, TsChip, TsListRow, TsItemPage, TsTimeline, TsScreen, SubRowView, TsProgress, TsSegmented, TsTap (+74 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- TsIcons: file ``Ui/Components/Icons/TsIcons.cs`` . block -
- The kit's icons by function: drawing, family, state pair, frames, mood.
- options: -
- demo pages: Icons, ItemPage, Level4, Pages, V12Page
- TsText: file ``Ui/Components/Type/TsText.cs`` . block .ts-type
- A line of words in one type role, on its size token.
- options: Caps; Gold; Quiet; Lead; Words; Role; Weight; UnityBox; Italic; Ellipsis; Align; On; LeadRule; WallDot; Roles: display-xl, display, title, heading, body, open, label, lead, chip, caption, small, tab, eyebrow, stat, ...
- demo pages: Celebrations, Effects, Helpers, Icons, ItemPage
- TsIconButton: file ``Ui/Components/Buttons/TsIconButton.cs`` . block .ts-ibtn
- The Icon button: the kit's disc in a 48 pt target.
- options: Icon; Kind; Size; Context; OverMedia; Label; Named; Kinds: glass, solid, main, plain; Sizes: s, m, l; Contexts: chrome, field, head; Faces: balloon
- demo pages: Icons, ItemPage, Level4, Levels, Marks
- TsNavBar: file ``Ui/Components/Nav/TsNavBar.cs`` . block .ts-navbar
- The Navigation bar: one painted bar of items, one chosen.
- options: -
- demo pages: Level4, Pages, Templates, V11Page, V12Page
- TsTopBar: file ``Ui/Components/Page/TsTopBar.cs`` . block .ts-topbar
- The Top bar (AT-65/136/204/214): every page head's one skeleton.
- options: -
- demo pages: Level4, Pages, Templates, V12Page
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

# L2 test fixtures of Guide, TestKit: print harnesses and helpers (reuse them, never copy)

- LabGuideFixture (Guide)
- LabGuideFixture.cs (Guide/Tests/EditMode) -- The Lab's palace tour, its times and Azu's intro lines, for tests; members: T, TA, PalaceSteps, PalaceTimes, Time, IntroLines

- Total 43383 bytes (budget 23771: one section 22000, each more 2500, + the rules block): WARNING over budget by 19612, nothing cut; biggest cards: app-tab rules 14221, L0 4599, kit 4517
