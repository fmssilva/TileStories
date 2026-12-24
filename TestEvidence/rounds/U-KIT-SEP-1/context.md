# Context: U-KIT-SEP-1 (generated: `python tools/ctx.py --round U-KIT-SEP-1`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/PoiEditor/Editor/DetailCard": "ec217f30de18", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists": "0f6593006074", "card:code:TileStories/Assets/Framework/TestKit/EditMode/Guards": "4193c05ba972", "card:kit parts": "f9ebba417f4e", "pack": "437a52f7fa63", "proj_guides/domains/app-tab/_app-tab.md#all": "9db50010663e"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: none named with a section.
- Owners named: 1; names that resolve to nothing: 0.
- Bytes per card: L0 4519, rules 1771, L1 Card 4751, L1 PoiEditor 3668, L1 TestKit 1787, kit 4055, app-tab rules 6177, code:Framework/Services/Runtime/Ui/Components/Lists 546, code:Framework/PoiEditor/Editor/DetailCard 3367, code:Framework/TestKit/EditMode/Guards 3698, kit parts 349, kit parts in Paths 2698, test fixtures 1137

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
- Services (569; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (83; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
- Wall (323; Wall L4) the painted wall in AR: config, session, tracking, markers, selection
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
- app.design=app/design.json [Services] . app.feedback=app/feedback.json [Feedback] . app.media=app/media.json [Media] . app.on-tap=app/on-tap.json [Wall] . app.policy=app/policy.json [Services] . app.profiles=app/profiles.json [Services] . app.screens=app/screens.json [AppShell] . app.world=app/world.json [Wall] . card=card.json [Wall] . card-library=card-library.json [Wall] . eras=eras.json [WallTime] . feedback=feedback.json [Feedback] . geo=geo.json [Geo] . guide=guide.json [Wall] . markers=markers.json [Wall] . media-kit=media-kit.json [Media] . place=places/<id>.json [Wall] . terms=terms.json [Wall] . time=time.json [WallTime] . wall=wall.json [Wall] . wall-life=wall-life.json [Wall] . words=words/card.json [Wall] . world=world.json [Wall]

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

# L1 Card (`Framework/Card`; asm Card L8 -> Media, Find, WallTime, Wall, Data, Services, Services.Ui, LookKit)

the card: sheet, blocks, elements, navigation, media viewers, audio, video, preview, AR placement

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Card/<folder>`)
- Dev/ (19) the card's dev code and galleries (TileStories.DevTools by .asmref): the card and nav harnesses, gallery definitions and media
- Dev/CardGallery/ (0) CardGalleryScene.unity: the Phase A card gallery (CardGalleryTests load it)
- Dev/CardNavGallery/ (0) CardNavGalleryScene.unity: the Phase A navigation gallery
- Dev/GalleryVideo/ (0) gallery_short.mp4 (12 s) and gallery_long.mp4 (95 s): 160x90, 10 fps, silent, written by CardGalleryVideoGenerator
- Editor/ (4) the card's Editor tools (TileStories.Editor by .asmref)
- Editor/Dev/ (2) generators of the gallery media: the gallery video and the .glb writer
- Runtime/ (237) assembly TileStories.Card (L8, namespace TileStories.Card)
- Runtime/ArPlacement/ (3) the card's AR placement owner: ONE model in the world at a time [sub: Screen]
- Runtime/Audio/ (3) the card clip length reader (a block's clip minutes); the audio owner lives in Media/Runtime/Playback [sub: Screen]
- Runtime/Blocks/ (61) the block system's infrastructure (registry, stack builder, bind context, field reader); one sub-folder per block family [sub: About, Animate, Ar, Community, Guides, Media, Meta, Navigation, Play, Stories, Visit]
- Runtime/Data/ (2) the card's config records (TileStories.Data by .asmref): CardConfigData and ElementOptions
- Runtime/Elements/ (28) the composed blocks' elements: UI Toolkit pieces that draw on ANY panel, their element views and Components.uss
- Runtime/Navigation/ (28) the card's ontology: the families and the nav model; Screen/ holds the bars and menus [sub: Screen]
- Runtime/OnWall/ (1) the card on the wall (WP-110 Tablet + Mini): World/ holds CardOnWallView, a client of the world container [sub: World]
- Runtime/Rules/ (71) pure card rules, one sub-folder per feature [sub: ArPlacement, Blocks, Elements, Navigation, Sheet, Show]
- Runtime/Sheet/ (33) the card's host on the wall and the sheet: tap-outside dismissal; Screen/ holds the sheet, host and chrome [sub: Screen]
- Runtime/Show/ (1) the card's show-target resolver (poi:, s:, b: addresses for the guide's shows). Not the show registry or player (Services/Runtime/Ui/Show, Guide/Runtime/Show)
- Runtime/State/ (2) the card's local state and the poll results seam
- Runtime/Time/ (1) the card's view of the wall's time: Screen/CardTimeChip (reads the wall's TimeState) [sub: Screen]
- Runtime/Video/ (1) the card video views (the video owner lives in Media/Runtime/Playback) [sub: Screen]
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Tests/ (170) the card's tests
- Tests/EditMode/ (96) EditMode (TileStories.Editor.Tests by .asmref): the block contract, elements, navigation, the card's rules and words
- Tests/Live/ (7) TileStories.Editor.Tests.Live: the EditMode fixtures that ENTER Play Mode (10-45 s each); PlayModeEntryRuleTests keeps them here and only them
- Tests/PlayMode/ (67) PlayMode (TileStories.Tests.Runtime by .asmref): the card scene, the Phase A gallery, media, navigation, preview

## editor nodes it owns (`ed:<number>`)
- 3.3.6 Card (15 rows, decided): its sections, its blocks in order and each block's content
- 4.1 Card (6 rows, decided): how the sheet opens and looks, the next card's peek, the mini player
- 4.2 Sections (3 rows, decided): the card's chapters, one per Navigation Bar item
- 4.3 Blocks (17 rows, decided): the element looks, the block layouts, each block kind and the guide's entries on...
- 4.4 Motion and card effects (2 rows, decided): how parts move and shine: motions, interactions, card effects
- 4.5 Templates (2 rows, decided): the card starters a place applies (copied)
- 4.6 Card Controls (7 rows, decided): the parts around the content: bar, top bar, page chrome
- 4.7 See it as (1 rows, decided): the lens settings: the interests a visitor picks on the card
- 4.9 On the wall (4 rows, decided): the card as the tablet beside its place: what it shows

## data families (`data:<family>`)
- owns none
- reads app.profiles=app/profiles.json [Services]

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- PageView, PathLineView, PathListView, PathPage, TsAnimatedIcon, TsAvatarButton, TsBadge, TsButton, TsChevron, TsChip, TsCompare, TsDemoHand, TsDivider, TsHalo, TsIcon, TsIconButton, TsIcons, TsLight, TsListRow, TsMaterial, TsMediaTile, TsMini, TsNavBar, TsOpenRow, TsPanelBar, TsProgress, TsReadAlong, TsShowFrame, TsStatusDot, TsSurface, TsText, TsTimeline, TsTopBar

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
- reads app.design=app/design.json [Services] . app.policy=app/policy.json [Services] . app.profiles=app/profiles.json [Services] . app.screens=app/screens.json [AppShell]

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- TsDivider, TsIcons

# L1 TestKit (`Framework/TestKit`; asm Editor.Tests -> Editor, Tests.Runtime, Card, WallTime, Media, Geo, Guide, Feedback, Find, Wall, Data, Services.Ui, Services, LookKit, AppShell, DevTools)

the test assemblies' homes: shared fixtures and the architecture guards

## code folders (.cs files; line = what it holds, what does not go there; ids `code:TestKit/<folder>`)
- EditMode/ (63) assembly TileStories.Editor.Tests: the shared EditMode fixtures and the source-scanning guards
- EditMode/Guards/ (34) the architecture and kit-use guards over the whole project (domain shape, composition root, kit use, skins) and their allowances. Not a domain's own tests (its Tests/ folder)
- PlayMode/ (20) assembly TileStories.Tests.Runtime: the shared PlayMode fixtures (TestPaths, TestEvidence, FixedFrameForTheRun, ReferenceCard)

## editor nodes it owns (`ed:<number>`)

## data families (`data:<family>`)
- owns none

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- EdgeIndicatorView, FullBalloonView, PageView, PathLineView, PathListView, ScrollPaper, SubRowArc, SubRowView, TsAnimatedIcon, TsAvatarButton, TsBackdrop, TsBadge, TsBubble, TsButton, TsChevron, TsChip, TsChoice, TsComet, TsCommandRows, TsDemoArc, TsDemoHand, TsDivider, TsDots, TsFade, TsField, TsFilterPanel, TsGlassSource, TsGlint, TsHalo, TsIcon, TsIconButton, TsIcons, TsIllustration, TsLight, TsListRow, TsLiveGround, TsMaskedImage, TsMaterial, TsMediaFrame, TsMini, TsMiniPlan, TsNavBar, TsNotice, TsOpenRow, TsPanel, TsPanelBar, TsPeriodKey, TsPressable, TsProgress, TsReadAlong, TsRoughFrame, TsScreen, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStatusDot, TsSurface, TsSwitch, TsTap, TsText, TsTiles, TsTimeline, TsTopBar, TsTransport, TsVoiceRecorder, TsVoiceWave, TsVolume

# Kit card (visible work): L5 + L4 name -- what, L3 names (`kit:<Part>` for a full row; L2/L1: `kit:L2`, `kit:L1`)

## L5 page skeletons (4)
- PageView -- A page over its host: head, page area, path...
- PathPage -- One page on the app's path: every page skeleton...
- TsScreen -- The page frame: one full screen of one form.
- TsScrollPage -- The scroll page: a page body that scrolls inside...
## L4 components (48)
- DownloadsView -- Settings' Downloads area: the visit pack's size, state and...
- EdgeIndicatorView -- The screen's edge a line leaves by (EdgeIndicatorView; the...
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
- TsMiniPlan -- A 360's mini-plan (MD-14, 472; kit since U-CL-PROP-MEDIA, G-P):...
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
- TsTopBar -- The Top bar (AT-65/136/204/214): one 48 pt row, level...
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
  5. **Escolhas do visitante:** chaves declaradas no `<Dominio>Registrations` e lidas pelo `AppSettings`; memoria de pagina nao e definicao (vai no `PathPage`).
  6. **Editor e dados:** cada escolha do autor tem a sua linha (skill `editor-rows`); dados no esquema de `places/<id>.json` / `app/*.json`.
  7. **Prova:** prints nos 4 looks; as guardas verdes: `kit_lint` (S10 caminho e Back fora do router, S11 controlos crus do Unity, S12 movimento fora da porta, S13 rolar a mao, S14 mundo a mao), `kit_catalog --check` (esqueleto sem `PathPage`), `settings_lint` (chaves, `PlayerPrefs`), `token_lint`, `MotionGateGuardTests`; um ficheiro que a ronda toca sai da baseline (`round_check`). O plano escreve uma linha por passo: "do esqueleto" / "feito aqui" / "n/a + porque".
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

# L2 code: Framework/Services/Runtime/Ui/Components/Lists/ (4 .cs; TileStories.Services.Ui)
the list row, the Tile and the Stamp, their family USS

- Lists.uss -- Lists: the list row, its icon, words, trailing part and divider.
- TsDivider.cs -- The Divider: the kit's one separator, five levels from plain to artistic.
- TsList.cs -- A list: rows with dividers between them, on the card's frame in...
- TsListRow.cs -- A list row: icon, words, a line and a trailing part.
- TsOpenRow.cs -- The Open Row: a preview's last line that opens a page.

# L2 code: Framework/PoiEditor/Editor/DetailCard/ (22 .cs; TileStories.Editor)
the Detail Card tab: card settings, blocks, words, glossary

- BlockTemplates.cs -- Detail Card > Block Library > Templates: presets of element rows.
- CardGalleryOpener.cs -- Detail Card > Card Container > Test > Open Gallery (_3.1 step...
- NavigationWarningRule.cs -- NavigationWarningRule.cs The conditions of Detail Card > Navigation's notes (_3.2 section 7),...
- POIEditorToolWindow.BlockFieldDrawer.Assets.cs -- POIEditorToolWindow.BlockFieldDrawer.Assets.cs Partial: the media row of the generic block-field drawer (BlockFieldDrawer.cs dispatches...
- POIEditorToolWindow.BlockFieldDrawer.cs -- Partial: the one generic drawer of a block's fields.
- POIEditorToolWindow.BlockFieldDrawer.References.cs -- POIEditorToolWindow.BlockFieldDrawer.References.cs Partial: the reference popups of the generic block-field drawer (BlockFieldDrawer.cs dispatches...
- POIEditorToolWindow.BlockFieldDrawer.Values.cs -- POIEditorToolWindow.BlockFieldDrawer.Values.cs Partial: the single-value rows of the generic block-field drawer (BlockFieldDrawer.cs dispatches...
- POIEditorToolWindow.BlockTemplates.cs -- POIEditorToolWindow.BlockTemplates.cs Partial: Detail Card > Block Library > Templates (_3.3 R14.4, R14.5):...
- POIEditorToolWindow.CardComponents.cs -- POIEditorToolWindow.CardComponents.cs Partial: Detail Card > Card Components (_3.3 R17.5): the shared pieces...
- POIEditorToolWindow.CardDefaultMedia.cs -- POIEditorToolWindow.CardDefaultMedia.cs Partial: Detail Card > Default Media (_3.1_POI_Card_Blocks.md section 8.1, step 13):...
- POIEditorToolWindow.CardGlossary.cs -- POIEditorToolWindow.CardGlossary.cs Partial: Detail Card > Glossary (_3.1_POI_Card_Blocks.md section 8.1): card_settings.glossary, the words...
- POIEditorToolWindow.CardNavigation.cs -- POIEditorToolWindow.CardNavigation.cs Partial: Detail Card > Navigation (_3.2_POI_Card_Navigation.md section 7) -- how a...
- POIEditorToolWindow.CardNavigationBar.cs -- POIEditorToolWindow.CardNavigationBar.cs Partial: Detail Card > Navigation > Navigation Bar (_3.3 S4 third...
- POIEditorToolWindow.CardNavigationBarHelp.cs -- POIEditorToolWindow.CardNavigationBarHelp.cs Partial: the (i) texts of Detail Card > Navigation > Navigation...
- POIEditorToolWindow.CardNavigationHelp.cs -- POIEditorToolWindow.CardNavigationHelp.cs Partial: every text of Detail Card > Navigation outside the Navigation...
- POIEditorToolWindow.CardNavigationPreview.cs -- POIEditorToolWindow.CardNavigationPreview.cs Partial: Detail Card > Navigation's Test > Preview Navigation (the existing...
- POIEditorToolWindow.CardSections.cs -- Partial: Detail Card > Sections, how each OPEN section looks.
- POIEditorToolWindow.CardSectionsHelp.cs -- Partial: every (i) text and Test guide of Detail Card > Sections.
- POIEditorToolWindow.CardTexts.cs -- POIEditorToolWindow.CardTexts.cs Partial: 8 Languages & Terms > 8.3 Texts check: a read-only...
- POIEditorToolWindow.DetailCard.cs -- POIEditorToolWindow.DetailCard.cs Partial: the third tab, "Detail Card" (_3.1_POI_Card_Blocks.md section 8.1).
- POIEditorToolWindow.DetailCardHelp.cs -- POIEditorToolWindow.DetailCardHelp.cs Partial: every text of the Detail Card tab and of Specific...
- TextsCheckList.cs -- What 8.3 Texts check lists (read-only): per language, how many of the...

# L2 code: Framework/TestKit/EditMode/Guards/ (34 .cs; TileStories.Editor.Tests)
the architecture and kit-use guards over the whole project (domain shape, composition root, kit use, skins) and their allowances. Not a domain's own tests (its Tests/ folder)

- AzuFaceGuardTests.cs -- Azu in the kit is the Guide's mascot, the 3D explorer (KIT-U4B...
- CommandRowsGuardTests.cs -- G-CR (U-CL C6, AT-208/207, MD-475/476): an item's command rows are the kit's...
- CompositionRootGuardTests.cs -- The composition root's hand lists, guarded: AppActions.Build, AppDocumentFamilies.Build, AppSaveSlices.Build, AppMetricEvents.Build, AppOfflineForms.Build...
- ControlGuardTests.cs -- G-B (U-CL C5, AT-215): every button and control is the kit's.
- DemoPageStyleGuardTests.cs -- A look value in a demo page hides a kit defect (the...
- DomainCategoryGuardTests.cs -- Every test fixture carries its domain's category: the Feature tier's handle.
- DomainShapeTests.cs -- Every domain has the same shape, read from its folders and asmdefs.
- GlobalSkinGuardTests.cs -- The global skin guard: domain sheets place kit parts but never paint...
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
- PageTopGuardTests.cs -- G-T (U-CL C2, AT-204): a page's top is the one kit top...
- PanelGuardTests.cs -- G-PN (U-CL C4, AT-203, AT-207): a panel's face, edge and corners are...
- PlayfulOutlineGuardTests.cs -- A Playful outline, rule or underline is drawn by the one hand...
- PoiEditorPartialRatchetTests.cs -- The ratchet on the window's partial class: its legacy files, a list...
- PressableTextGuardTests.cs -- No code reads Button.text off a kit tap part: its words are...
- RawDebugLogRatchetTests.cs -- No new raw Debug.Log( (_6.0 section 4.6; 20-code-quality 2.1): every TileStories line...
- ScopedCellsGuardTests.cs -- Every cell field of the wall's data says what it varies by.
- SourceRoots.cs -- The runtime's source folders and assemblies, computed from disk, never hand-listed.
- TsLightOwnerTests.cs -- DC-160: TsLight (App tab) owns the RimSweep and SectionGlass materials, moved out...
- UiKitGuardTests.cs -- The UI kit's literal guard: no literal colour or px No literal...
- WordCellsGuardTests.cs -- Every visitor text of the wall's data is word cells.
- WorldBarGuardTests.cs -- G-W: the bars over the world wear the kit's look A domain...

# L2 design: the pack's kit parts (kit.md rows)

- TsDivider: file ``Ui/Components/Lists/TsDivider.cs`` . block .ts-divider
- The Divider: the kit's one separator, five levels from plain to artistic.
- options: Form; Down; Fine; FormNames: Base line, Light line, Line with symbol, Tile line, Important line
- demo pages: Levels, Separators, V12Page

# L2 design: kit parts the Paths files use (90, most used first; reuse them, never copy)

- TsText, TsIcons, TsNavBar, TsIconButton, TsSurface, TsIcon, TsButton, TsChevron, TsTopBar, TsPanelBar, TsLight, TsChip, TsTimeline, TsField, TsPanel, TsListRow, TsSheet, TsProgress, TsAvatarButton, TsSegmented, TsTap, TsStatusDot, TsHalo, TsNotice (+66 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- TsText: file ``Ui/Components/Type/TsText.cs`` . block .ts-type
- A line of words in one type role, on its size token.
- options: Caps; Gold; Quiet; Lead; Words; Role; Weight; UnityBox; Italic; Ellipsis; Align; On; LeadRule; WallDot; Roles: display-xl, display, title, heading, body, open, label, lead, chip, caption, small, tab, eyebrow, stat, ...
- demo pages: Effects, Icons, Level4, Levels, Marks
- TsIcons: file ``Ui/Components/Icons/TsIcons.cs`` . block -
- The kit's icons by function: drawing, family, state pair, frames, mood.
- options: -
- demo pages: Icons, Pages
- TsNavBar: file ``Ui/Components/Nav/TsNavBar.cs`` . block .ts-navbar
- The Navigation bar: one painted bar of items, one chosen.
- options: -
- demo pages: Level4, Pages, Templates, V11Page, V12Page
- TsIconButton: file ``Ui/Components/Buttons/TsIconButton.cs`` . block .ts-ibtn
- The Icon button: the kit's disc in a 48 pt target.
- options: Icon; Kind; Size; Context; OverMedia; Label; Named; Kinds: glass, solid, main, plain; Sizes: s, m, l; Contexts: chrome, field, head; Faces: balloon
- demo pages: Icons, Level4, Levels, Marks, MediaControls
- TsSurface: file ``Ui/Components/Surfaces/TsSurface.cs`` . block .ts-surface
- TsSurface: the App tab's surfaces.
- options: Kinds: glass, solid, ink, well, stage, card, nested, bar, sheet, stack; Sizes: s, m, l; LevelSizes: s, m, l, round; Hues: about, stories, media, play, visit, guides, community, animate; Inks: about, stories, media, ...
- demo pages: Levels, Pages, Separators, V11Page, V12Page
- TsIcon: file ``Ui/Components/Icons/TsIcon.cs`` . block -
- One UI line icon, drawn with Painter2D at the look's icon stroke.
- options: Function; Bold; Filled
- demo pages: Icons, MediaControls, Pages, Sheet
- TsButton: file ``Ui/Components/Buttons/TsButton.cs`` . block .ts-btn
- The Button: main, tonal, glass, outline, text, soft, positive or CTA.
- options: Words; Kind; Size; Icon; Full; Kinds: main, tonal, glass, outline, outline-bold, text, positive, cta; Sizes: s, m
- demo pages: Levels, Pages, Templates, V11Page, V12Page
- TsChevron: file ``Ui/Components/Page/TsChevron.cs`` . block .ts-chevron
- The Chevron: Primary opens a panel or page, Secondary a row.
- options: Form; Direction
- demo pages: Levels, Pages, Templates, V12Page

# L2 test fixtures of Card, PoiEditor, TestKit: print harnesses and helpers (reuse them, never copy)

- CardBodyPrintsSceneTests (Card), CardTimelinePrintsSceneTests (Card), CardGalleryChecks (Card), PreviewPixels (Card)
- CardBodyPrintsSceneTests.cs (Card/Tests/PlayMode) -- U-DC24 prints on the real LivingRoom scene: the painting's card body at Full against the LY2; members: Restore, Prints_K8CardBar, Prints_EveryBlockKind, Prints_Body_Phone_FourLooks, Prints_LifeDotTap_Phone, Prints_Body_Formats
- CardTimelinePrintsSceneTests.cs (Card/Tests/PlayMode) -- The card's Stories timeline blocks printed before and after TsTimeline (U-MD5b); members: Restore, Prints_StoriesTimeline
- CardGalleryChecks.cs (Card/Tests/PlayMode) -- The generic Phase A checks of ONE block entry on the gallery card (_3.1 section 7,; members: OnePixel, Render, PixelAt, PixelExactlyAt, ScreenPixel, ShowEntry, SettledBlock, AssertBlockEntry
- PreviewPixels.cs (Card/Tests/PlayMode) -- Reads what a preview's RenderTexture really drew (the stage clears to transparent black, so "drawn" means; members: DrawnBounds, AssertDrawnInsideWithMargin, At, Average

- Total 39688 bytes (budget 23771: one section 22000, each more 2500, + the rules block): WARNING over budget by 15917, nothing cut; biggest cards: app-tab rules 6177, L1 Card 4751, L0 4519
