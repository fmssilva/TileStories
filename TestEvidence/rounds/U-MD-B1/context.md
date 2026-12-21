# Context: U-MD-B1 (generated: `python tools/ctx.py --round U-MD-B1`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/Card/Runtime/Blocks/Media": "c935ad165cdc", "card:code:TileStories/Assets/Framework/Card/Runtime/Rules/Show": "22f589fa5a52", "card:code:TileStories/Assets/Framework/Media/Runtime/Data": "4ebbcb2c7e8e", "card:code:TileStories/Assets/Framework/Media/Runtime/Page": "1a648cb35221", "card:code:TileStories/Assets/Framework/Media/Runtime/Page/Pieces": "22759a228611", "card:code:TileStories/Assets/Framework/Media/Runtime/Rules": "2fcb1066bdb7", "card:code:TileStories/Assets/Framework/Media/Runtime/Rules/Preview": "cfefae936917", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui": "25db1e22cada", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media": "22c8376f005d", "card:data:place": "c5232d7f9d73", "card:ed:1.2.6": "00c28817dfef", "card:ed:1.2.9": "361ceac52bbd", "card:ed:5.1": "437c4c83f655", "card:kit parts": "ee755d2b4dc8", "pack": "ae0527172e88", "proj_guides/domains/app-tab/_app-tab.md#all": "0ecef90ebcef", "proj_guides/domains/media/_media.md#11": "22e814d2107f", "proj_guides/domains/media/_media.md#13": "fa8d1355d6c3", "proj_guides/domains/media/_media.md#29-45": "76d0b70c7aab", "proj_guides/domains/media/_media.md#6": "b7eb6660be1d", "proj_guides/domains/media/_media.md#7": "92ccadb6a8b9", "proj_guides/domains/media/_media.md#9": "ad756c0564cc"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: proj_guides/domains/media/_media.md lines 29-45; proj_guides/domains/media/_media.md S6; proj_guides/domains/media/_media.md S7; proj_guides/domains/media/_media.md S9; proj_guides/domains/media/_media.md S11; proj_guides/domains/media/_media.md S13.
- Owners named: 52; names that resolve to nothing: 0.
- Bytes per card: L0 4937, L1 Media 4498, kit 3881, app-tab rules 2655, code:Framework/Media/Runtime/Page 522, code:Framework/Media/Runtime/Page/Pieces 642, code:Framework/Media/Runtime/Rules 1260, code:Framework/Services/Runtime/Ui 1622, code:Framework/Card/Runtime/Blocks/Media 315, code:Framework/Card/Runtime/Rules/Show 281, code:Framework/Media/Runtime/Data 420, code:Framework/Media/Runtime/Rules/Preview 323, code:Framework/Services/Runtime/Ui/Components/Media 353, kit parts 4364, data:place 683, ed:1.2.6 428, ed:1.2.9 1211, ed:5.1 562, settings planned 119

# L0 project (always; 5 dimensions, one line a node; descend: `ctx.py --level L1 <Domain>`, `--level L2 <id>`)

## code `TileStories/Assets/Framework/<Domain>` (.cs files; ids `code:<path>`)
- Album (0; no asm) the album, keepsakes and What next (M11): today only its interface words
- AppShell (132; AppShell L15) the composition root: what names every owner
- Card (430; Card L8) the card: sheet, blocks, elements, navigation, media viewers, audio, video, preview, AR placement
- DevTools (27; DevTools) assembly TileStories.DevTools (Editor and development builds only, namespace TileStories.DevTools): the...
- Feedback (24; Feedback L14) consent, opinion and corrections, the study's surveys (M13): the questionnaire engine, its rules and words
- Find (40; Find L7) the one finder: the search index, query state, filter, results and the minimap
- Games (0; no asm) the wall's games (M7): today only its interface words
- Geo (4; Geo L6) the city and its map layers (M9); since M4 the wall's georeference record (geo.json) and its site handed...
- Guide (87; Guide L9) the guide (_6.10_Guide_Kit; born in M1 with one tour step): the tour, its voice packs; later the dock, the...
- Media (180; Media L7) the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's...
- PoiEditor (252; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (542; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (82; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
- Wall (287; Wall L4) the painted wall in AR: config, session, tracking, markers, selection, the zoom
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
- L5 page skeletons 2 . L4 components 46 . L3 elements 17 . L2 lines and type 10 . L1 surfaces 15
- a page = an L5 skeleton + the largest parts + data; only L1-L2 hold look values (tokens); a missing part goes into the kit first

## data families (ids `data:<family>`; one JSON a document under `Apps/<Wall>/Data/`; [owner])
- app.design=app/design.json [Services] . app.feedback=app/feedback.json [Feedback] . app.media=app/media.json [Media] . app.on-tap=app/on-tap.json [Wall] . app.policy=app/policy.json [Services] . app.profiles=app/profiles.json [Services] . app.screens=app/screens.json [AppShell] . app.world=app/world.json [Wall] . card=card.json [Wall] . card-library=card-library.json [Wall] . eras=eras.json [WallTime] . feedback=feedback.json [Feedback] . geo=geo.json [Geo] . guide=guide.json [Wall] . markers=markers.json [Wall] . media-kit=media-kit.json [Media] . place=places/<id>.json [Wall] . terms=terms.json [Wall] . time=time.json [WallTime] . wall=wall.json [Wall] . wall-life=wall-life.json [Wall] . words=words/card.json [Wall] . world=world.json [Wall]

## settings (ids `set:<key>`; no registry yet (U-SETTINGS): groups from settings_ontology.md, keys planned)
- 1 O visitante e o aspeto (Look and reading) [Services > perfil]
- 2 O guia (Guide settings) [Guide]
- 3 A parede (Wall settings, o  da Home) [Wall / ecra RA]
- 4 Som e movimento (Sound and motion) [Services (sinais) + Media...]
- 5 A Media (escolhas lembradas: mudam-se no seu ecra,... [Media]
- 6 A tua visita (Your visit) [Services (packs), Geo, Find]
- 7 Ajuda e sobre (Help and about) [AppShell / Services]
- 8 Tu (You) [AppShell]
- 9 Memoria e estado (nunca nas Definicoes; o Editor...
- 10 So do autor (Editor; nunca do visitante)

# L1 Media (`Framework/Media`; asm Media L7 -> WallTime, Wall, Data, Services, Services.Ui, LookKit)

the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's and the wall's sets, the one playback, the media kit, the gallery and item pages. Kit parts it shows are the App tab's (Services/Runtime/Ui), never Media's own; the visitor's remembered choices belong to the settings registry (U-SETTINGS)

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Media/<folder>`)
- Dev/ (0) Media's dev-only pages (TileStories.DevTools by .asmref); never in a build. Kit demo pages go in Services/Dev/ComponentGallery
- Editor/ (8) Media's Editor rows and checks (TileStories.Editor by .asmref): the media kit, records, points, 3D and 360 rows, the Live Play Mode applier. Not runtime code; the rows' tree is EditorIndex.json
- Runtime/ (103) assembly TileStories.Media (L7): runtime code by feature folder. Editor rows go in Media/Editor, tests in Media/Tests, dev pages in Media/Dev, UI parts in the App tab kit
- Runtime/Data/ (4) the media records and documents (TileStories.Data by .asmref): MediaRecord and its parts, PlaceMediaSet, the media kit document and defaults. Plain data only: no rules, no Unity objects
- Runtime/Page/ (18) Media's pages (the gallery, the item page, its panel and the timeline view): binders that put kit parts and data on a page. No look values, no own UI parts (kit first), no pure rules (Rules/) [sub: Pieces]
- Runtime/Playback/ (9) the one playback: the loop over PlaybackRule and the card's audio and video owners and outputs. A view never owns an AudioSource or VideoPlayer; the Mini's look is the kit's
- Runtime/Preview/ (8) the 3D and 360 preview owner the card and the item page read: one slot per block, the stage camera and lights. Not the item page's pieces (Page/Pieces)
- Runtime/Rules/ (54) Media's pure rules (no Unity objects, EditMode-testable): playback, frames, commands, points, gallery, timeline, kit. Not views (Page/) nor state (Service/) [sub: Preview]
- Runtime/Service/ (4) the media session: MediaService (records, kit, sets, the page stack, playback), its state and the item set. Not pages (Page/) nor pure rules (Rules/)
- Runtime/Sets/ (4) the media sources: a place's (explicit ids or the card's files) and the wall's (media-kit set). Not the records (Data/) nor the gallery's order (Rules/)
- Runtime/Show/ (1) Media's show-target resolver (m:, d:, p: addresses). Not the registry (Services/Runtime/Ui/Show)
- Runtime/Words/ (0) Media's interface words (Media.words.json, md_* keys), written by the words importer. Never words inside code or the place's own texts
- Tests/ (69) Media's tests (the test assemblies by .asmref). Shared fixtures go in TestKit
- Tests/EditMode/ (68) Media's EditMode tests: rules, records, kit files and a place's set as data (TileStories.Editor.Tests by .asmref). Scene and page tests go in PlayMode
- Tests/PlayMode/ (1) Media's PlayMode tests: the service and pages on the real wall (TileStories.Tests.Runtime by .asmref). Pure rules are tested in EditMode

## editor nodes it owns (`ed:<number>`)
- 1.2.9 Media kit (23 rows, decided): how media open, show and play in every place: the gallery, the item page,...
- 3.1.8 The wall's media (23 rows, decided): the whole wall's media in the author's order, and what this wall changes of...
- 3.3.4 Media (2 rows, decided): this place's media, each a link to the block that shows it, each file...

## data families (`data:<family>`)
- owns app.media = app/media.json (AppMediaDocument, App)
- owns media-kit = media-kit.json (MediaKitDocument, Wall)
- reads wall-life=wall-life.json [Wall]

## settings (`set:<key>`)
- 4 Som e movimento (Sound and motion) [Services (sinais) + Media (legendas)] (keys planned, U-SETTINGS)
- 5 A Media (escolhas lembradas: mudam-se no seu ecra, Settings so... [Media] (keys planned, U-SETTINGS)

## kit parts its code uses (`kit:<Part>`)
- PageView, SubRowView, TsBadge, TsButton, TsChevron, TsChip, TsCommandRows, TsCompare, TsDemoArc, TsDemoRing, TsDots, TsEmptyState, TsField, TsFilterPanel, TsGrabber, TsIcon, TsIconButton, TsIllustration, TsItemBar, TsListRow, TsMediaFrame, TsMediaGrid, TsMediaTile, TsMiniPlan, TsPanel, TsPanelBar, TsPictureLink, TsPointLayer, TsPointMarker, TsProgress, TsReadAlong, TsScroll, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStatusDot, TsSurface, TsText, TsTimeline, TsTopBar, TsTransport, TsVeil, TsVoiceWave

# Kit card (visible work): L5 + L4 name -- what, L3 names (`kit:<Part>` for a full row; L2/L1: `kit:L2`, `kit:L1`)

## L5 page skeletons (2)
- PageView -- A page over its host (the card's TakeoverView, the...
- TsScreen -- The page frame: one full screen of one form,...
## L4 components (46)
- DownloadsView -- Settings' Downloads area: the visit pack's size, its state...
- EdgeIndicatorView -- The screen's edge a line leaves by (EdgeIndicatorView; the...
- FullBalloonView -- The App tab's Full balloon: a balloon, its line...
- PathLineView -- The app's path under a page's title (NB-79..81, MD-539/544):...
- PathListView -- "Your path history" (MD-540/541, NB-70): the head that opened...
- ScrollPaper -- The Sub-row's Scroll layout's paper: a parchment sheet between...
- SubRowArc -- The Sub-row's one top line (SubRowEdgeRule): straight between the...
- SubRowView -- The Sub-row: the second row a client's open button...
- TsAnimatedIcon -- An animated UI icon: its frames played once on...
- TsBubble -- The Bubble: the guide's signed tip, a tail down,...
- TsChoice -- The Choice: a list or grid of options, the...
- TsComet -- The App tab effect "Comet" as a trail: a...
- TsCommandRows -- The Command rows: an item's two floors of commands...
- TsCompare -- The compare frame: then over now, cut at a...
- TsDemoArc -- The demo ring's dashed arc: the turn path drawn...
- TsDemoHand -- The App tab's "Demo hand" (1.2.7, DC-218): one layer...
- TsDemoRing -- The Demo hand's drag form (MD-156): a 40 pt...
- TsDots -- Progress as dots (the Lab's components/messages.js "progress", form dots),...
- TsEmptyState -- States > Empty: a target not there yet; its...
- TsFilterPanel -- The Filters panel (KIT-U4A, D2; Media mockup panel): an...
- TsIllustration -- The kit's pictures: the empty state's azulejo grid, an...
- TsItemBar -- The Item bar: a bar panel holding the Guide,...
- TsList -- A list: rows with dividers between them, on the...
- TsListRow -- A list row: a leading icon, words, a line...
- TsMaskedImage -- A picture clipped to the look's content motif by...
- TsMediaFrame -- The Media frame: every block picture's frame.
- TsMediaGrid -- The media grid (U-CL C7): rows of TsMediaTile, a...
- TsMediaTile -- The media tile: one picture tile for every media...
- TsMini -- The Mini: the card's small sheet at the screen's...
- TsMiniPlan -- A 360's mini-plan (MD-14, 472; kit since U-CL-PROP-MEDIA, G-P):...
- TsNavBar -- The Navigation bar: one painted bar of items, neutral...
- TsNotice -- A system notice or toast: the app speaking about...
- TsOpenRow -- The Open Row: a preview's last line that opens...
- TsPeriodHead -- The period section header (AT-209, M19, U-CL C7): a...
- TsPictureLink -- The Picture link: a link to a media item...
- TsPointLayer -- The Point layer: numbered points over a picture, model...
- TsPointMarker -- The Point marker: a numbered disc in its number's...
- TsScroll -- The page scroller: vertical (or a sideways strip), no...
- TsShowFrame -- The App tab's "Show frame" (1.2.7; DC-173, DC-174, DC-196,...
- TsStatusRow -- The status row (V12d settings, AT-255, G-A D42): a...
- TsTimeline -- The Timeline (MD-06, 21, 600; AT-209): one element, three...
- TsTopBar -- The Top bar (AT-65/136/204/214): one 48 pt row (the...
- TsTransfer -- The Transfer (U-CL KIT-U4B M7, transferencias print): a download's...
- TsTransport -- The transport: one owner of the play, pause, seek...
- TsVoiceRecorder -- The Voice recorder: the veil over its panel, the...
- TsVoiceWave -- The voice wave: rounded bars, a voice's pattern while...
## L3 elements (17)
- TsAvatarButton, TsBadge, TsButton, TsButtonStack, TsChevron, TsChip, TsChipRow, TsField, TsIcon, TsIconButton, TsPeriodKey, TsPressable, TsProgress, TsSegmented, TsSlider, TsStatusDot, TsSwitch
- L2 10, L1 15: lines, type and surfaces (look values live only there)

## Regras de todos os ecras
- **Cinco niveis:** 1 superficies . 2 linhas e luz . 3 elementos . 4 componentes . 5 paginas. So os niveis 1 e 2 tem valores de aspeto; os outros escolhem (AT-272).
- **Dourado** so em tres sitios: CTA, Guia e a indicacao do caminho para um lugar (AT-217).
- **Acento** (o que esta escolhido): azul nos dois claros; marfim `#E2D8C6` no Premium escuro; azul-ceu `#93B5EE` no Playful escuro (AT-253).
- **Cores dos grupos** (About, Media, Stories...) tem uma so casa, no tema; iguais na barra, no balao e nos botoes (AT-269).
- **Cores de categoria** (21 Dez): uma paleta global de 8 cores com a maior distancia de cor entre elas, para numerar e distinguir coisas (primeiro uso: os pontos da Media); os valores do modo claro valem nos 4 looks; texto sempre branco; cada cor o mais clara e suave que o contraste do texto deixa. Casa: nivel 1 do tema (`--ts-surf-category-1..8`, valores em `valores.md`); escolhida a paleta B (21 Dez). O numero e a identidade (para daltonicos a cor so ajuda). Disco com aro branco nos 4 looks.
- **Moldura do escolhido** (21 Dez): os cantos dourados suaves da maqueta sao a moldura universal do que esta escolhido numa imagem, foto ou 3D (4.o uso do dourado).
- **Playful** tem o mesmo vidro e relevo do Premium, com linha a mao a pincel fino em todos os elementos (AT-275). Playful escuro e azul-marinho, nunca roxo.
- **Azu** e sempre o explorador 3D, tambem onde um print mostra o azulejo antigo (AT-262).
- **Texto** a 5:1 ou mais contra o seu proprio fundo, botoes, icones e formas a 3:1, nos 4 looks e nas duas paredes de teste: normal e interior escuro (AT-264, KIT-FIX).
- **Uma peca por funcao.** Variante sem uso sai (AT-261).
- **Combinacao repetida = peca do kit** (21 Dez): pecas do kit combinadas da mesma maneira em 2 sitios ou mais (ex.: o ponto escolhido = numero + moldura + numero ao lado, na foto, 3D e 360) passam a ser uma peca do nivel 4, com a regra de posicao no kit; o dominio so a chama.
- **Pagina nova ou esqueleto novo:** segue a skill `page-build` (esqueleto do kit primeiro, maiores pecas, movimento/som/vibracao do kit, caminho e estado pelo router, settings, Editor, dados, prints).
- **Desfazer / refazer** (21 Dez): so onde se edita: no runtime, as paginas que criam (Compose e afins), com um padrao partilhado do kit; no Editor offline, o do Editor (`DocumentHistory`). Nunca nas paginas de ver.
- Codigo das pecas: `Framework/Services/Runtime/Ui/Components/`. Valores: `Theme.default.asset`. O Editor passa a 1.2.1 a 1.2.10 pela ordem dos niveis (AT-270); os numeros aqui ja sao os novos.

# L2 code: Framework/Media/Runtime/Page/ (18 .cs; TileStories.Media)
Media's pages (the gallery, the item page, its panel and the timeline view): binders that put kit parts and data on a page. No look values, no own UI parts (kit first), no pure rules (Rules/)

- MediaItemPage.cs -- The Media item page (md-09, MD-475..489), one per open item on the...
- MediaItemPanel.cs -- The item page's panel (md-09, md-16, md-07, md-17; MD-475, 484, 554, 569):...
- (10 more: `ctx.py --level L2 code:Framework/Media/Runtime/Page`)

# L2 code: Framework/Media/Runtime/Page/Pieces/ (9 .cs; TileStories.Media)
what stands on the item page's stage, one class per item kind (picture, video, audio, 3D, 360, then and now, animation). Not the frame (the kit's TsMediaFrame) nor playback (Playback/)

- ModelPiece.cs -- A 3D item on the page (md-05).
- PicturePiece.cs -- The item page's picture (md-09, md-12; MD-42, 321, 529).
- ThenNowPiece.cs -- The item page's then and now (md-07; MD-110, 581): the kit's compare...
- VideoPiece.cs -- A video item's picture on the page (md-03): the poster, then the...
- (5 more: `ctx.py --level L2 code:Framework/Media/Runtime/Page/Pieces`)

# L2 code: Framework/Media/Runtime/Rules/ (54 .cs; TileStories.Media)
Media's pure rules (no Unity objects, EditMode-testable): playback, frames, commands, points, gallery, timeline, kit. Not views (Page/) nor state (Service/)

- BacklinkRule.cs -- Links back, computed and never stored (MD-404, 427), pure: every opens of...
- ChapterRule.cs -- A video's chapters (_3.1 step 9B), pure: which authored rows become chips...
- CommonSlotsRule.cs -- The item page's base bar (the bottom floor, MD-475, 476, 254, 524),...
- FullViewRule.cs -- Full screen's commands (MD-72, 286, 529), pure: at 0 s the head,...
- ItemFrameRule.cs -- The item page's frame (MD-42, 321, 529), pure: the frame follows the...
- KindCommandsRule.cs -- The item page's kind commands (top floor, MD-475, 230, 524; pure, ids...
- MediaPointRule.cs -- A record's points with a link (MD-403, 424), pure: every point of...
- ModelTourRule.cs -- The tour of a 3D (MD-332, 351, 470), pure: its stops in...
- PartsOverlayRule.cs -- The parts of a 3D (MD-48, 332, 469), pure.
- PointTapRule.cs -- A tap on a point of a picture, a 360 or a...
- SegmentBarRule.cs -- The time bar of a video, audio or animation (MD-73, 83, 97,...
- (38 more: `ctx.py --level L2 code:Framework/Media/Runtime/Rules`)

# L2 code: Framework/Services/Runtime/Ui/ (175 .cs; TileStories.Services.Ui)
assembly TileStories.Services.Ui (L2, namespace TileStories.Services): the UI shared by every domain, the theme and the panel kit

- Actions/ (3) the app's one action registry and the item list every host holds (design system kit)
- AssemblyInfo.cs -- The test assemblies read the shared UI's internal seams, as they read...
- Components/ (130) the component kit: one view per component, one USS per family, tokens only
- Cues/ (1) UiCueService: the six UI cues' sounds and haptics, the visitor's two switches
- Effects/ (6) the effects' player: UiEffectDriver, EffectHandle, the UiEffects facade
- Frames/ (0) Playful's 34 hand-drawn 9-slice frames (the Lab's SVGs as PNG, 200 px per unit)
- Motion/ (3) the shared enter and exit presets on the motion tokens (design system kit)
- Packs/ (1) Settings' Downloads area: the visit pack's size, state and one button (DownloadsView, Packs.uss)
- Path/ (3) the app's path: the line under a page's title, the list Your path history, the long press, their USS
- Screens/ (2) the page view and its foot-control slot (the registries, the router port and PagePlace moved to Services/Runtime/Navigation, U-CL K10)
- Shared/ (8) the panel kit both UI systems use: PanelSettings, safe area, screen hit test, accessibility helpers, sprite and font key libraries
- Show/ (2) the app's one show-target registry and its node. Not the address type (Runtime/Show) nor a domain's resolver (its own Show/ folder)
- Theme/ (15) the theme: ThemeAsset, ThemeController, the generated USS and the .tss every panel loads

# L2 code: Framework/Card/Runtime/Blocks/Media/ (11 .cs; TileStories.Card)
the Media family: kinds, views and their .uss

- ModelTurntableBlockView.cs -- The model_3d block (_3.1 step 10A.2b.3, Display Takeover in 10A.3.1; everything the...
- (11 more: `ctx.py --level L2 code:Framework/Card/Runtime/Blocks/Media`)

# L2 code: Framework/Card/Runtime/Rules/Show/ (1 .cs; TileStories.Card)
pure rules of the card's show targets: a picture's named details (RegionLookupRule, RegionRectRule)

- RegionRectRule.cs -- A picture's named detail as a rectangle (DC-212; the Lab's guide/focus.js cueAt):...

# L2 code: Framework/Media/Runtime/Data/ (4 .cs; TileStories.Data)
the media records and documents (TileStories.Data by .asmref): MediaRecord and its parts, PlaceMediaSet, the media kit document and defaults. Plain data only: no rules, no Unity objects

- MediaKinds.cs -- The kinds of a record (MediaRecord.kind, MD-317): a file kind, or "animation"...
- (3 more: `ctx.py --level L2 code:Framework/Media/Runtime/Data`)

# L2 code: Framework/Media/Runtime/Rules/Preview/ (6 .cs; TileStories.Media)
pure rules of the 3D and 360 previews (sphere mesh). Not the preview stage (Runtime/Preview)

- TurntableRule.cs -- Pure so every case is a unit test: a drag turns the...
- (5 more: `ctx.py --level L2 code:Framework/Media/Runtime/Rules/Preview`)

# L2 code: Framework/Services/Runtime/Ui/Components/Media/ (8 .cs; TileStories.Services.Ui)
the Media frame and TsMaskedImage (its UI Shader Graph), their family USS

- ThenNowRule.cs -- Then and now's one slider (MD-110, 581; TsCompare, AT-171), pure: the handle's...
- (8 more: `ctx.py --level L2 code:Framework/Services/Runtime/Ui/Components/Media`)

# L2 design: the pack's kit parts (kit.md rows)

- TsCommandRows: file ``Ui/Components/Page/TsCommandRows.cs`` . block .ts-commands
- The Command rows: an item's two floors of commands (AT-208, MD-475/476): row 1 this item's (a sunk tier, also for one control: sized to it, or the full width with ...
- options: Form; Fill
- demo pages: Level4, Pages, V12Page
- TsCompare: file ``Ui/Components/Media/TsCompare.cs`` . block .ts-compare
- The compare frame: then over now, cut at a handle or faded.
- options: Framed
- demo pages: Pages
- TsItemBar: file ``Ui/Components/Page/TsItemBar.cs`` . block .ts-itembar
- The Item bar: a bar panel holding the Guide, the list's thumbs (media thumbs, a badge mark), the open one ringed, "n of N".
- options: -
- demo pages: Pages, V12Page
- TsListRow: file ``Ui/Components/Lists/TsListRow.cs`` . block .ts-row
- A list row: a leading icon, words, a line and a trailing part.
- options: Chosen; ChosenPlain; ShowPressed; ShowFocus; Words; Bare; WallDot; Line; Icon; Expanded; About; Progress
- demo pages: Pages, Sheet, Templates, V12Page
- TsMediaFrame: file ``Ui/Components/Media/TsMediaFrame.cs`` . block .ts-media
- The Media frame: every block picture's frame.
- options: Picture; Flush; Bleed; ThumbRadii: m, s, round
- demo pages: Pages, V12Page
- TsMini: file ``Ui/Components/Mini/TsMini.cs`` . block .ts-mini
- The Mini: the card's small sheet at the screen's foot, the guide's controls with it.
- options: -
- demo pages: Levels
- TsPanel: file ``Ui/Components/Surfaces/TsPanel.cs`` . block .ts-panel
- The Panel: the container that wears a surface kind (TsSurface); lit (CTA), with its head.
- options: Kind; Size; Cta; Sizes: s, m, l
- demo pages: MediaControls, Pages, Templates, V11Page, V12Page
- TsPanelBar: file ``Ui/Components/Surfaces/TsPanelBar.cs`` . block .ts-panelbar
- The Panel bar (1.2.6, MD-482): a page's top or bottom bar surface under the row a client hands it (the Top bar, a search field, a
- options: Surface; Side
- demo pages: Pages, Templates, V12Page
- TsPictureLink: file ``Ui/Components/Media/TsPictureLink.cs`` . block .ts-plink
- The Picture link: a link to a media item inside words, its picture in front.
- options: Picture; Tag; Words
- demo pages: Pages
- TsPointLayer: file ``Ui/Components/Page/TsPointLayer.cs`` . block .ts-pointlayer
- The Point layer: numbered points over a picture, model or 360.
- options: -
- demo pages: Pages
- TsPointMarker: file ``Ui/Components/Page/TsPointMarker.cs`` . block .ts-pointmarker
- The Point marker: a numbered disc in its number's category colour.
- options: Number; Chosen; Path
- demo pages: Pages
- TsProgress: file ``Ui/Components/Messages/TsProgress.cs`` . block .ts-progress
- Progress as a bar, segments or a media time bar, with its two clocks.
- options: Thin; Listening; Marks; Shapes: bar, segments, time
- demo pages: Levels, Marks, Pages
- TsSegmented: file ``Ui/Components/Controls/TsSegmented.cs`` . block .ts-seg
- The Segmented control: two to five exclusive segments, the chosen one marked.
- options: Selected; Size; Selections: thumb, fill, auto; Sizes: regular, compact
- demo pages: Levels, MediaControls, Pages, Templates, V12Page
- TsSheet: file ``Ui/Components/Surfaces/TsSheet.cs`` . block .ts-sheet
- The Sheet: Peek, Half or Full with its grabber; the dock: free height, thin head.
- options: Title; Line; Stacked; GrabberOff; Fit; Side; HeadOff; Stops: peek, half, full
- demo pages: Pages, Sheet, Templates
- TsShowFrame: file ``Ui/Components/Show/TsShowFrame.cs`` . block .ts-show-frame
- The App tab's "Show frame" (1.2.7; DC-173, DC-174, DC-196, DC-210): four L camera corners round what is shown, 3 pt in the CTA gold
- options: Look
- demo pages: V12Page
- TsSurface: file ``Ui/Components/Surfaces/TsSurface.cs`` . block .ts-surface
- TsSurface: the App tab's surfaces.
- options: Kinds: glass, solid, ink, well, stage, card, nested, bar, sheet, stack; Sizes: s, m, l; LevelSizes: s, m, l, round; Hues: about, stories, media, play, visit, guides, community, animate; Inks: about, stories, media, ...
- demo pages: Levels, Pages, V11Page, V12Page
- TsTransport: file ``Ui/Components/Mini/TsTransport.cs`` . block .ts-transport
- The transport: one owner of the play, pause, seek and stop keys.
- options: Keys: back10, fwd10, prev, next, play, pause, stop; Sizes: s, m
- demo pages: Level4, Pages, V12Page

# L2 data: place = `Apps/<Wall>/Data/places/<id>.json` (record WallConfigData place item; owner Wall; scope Wall) > media

- type `WallConfigData place item` (Wall/Runtime/Data/WallConfigData.cs): fields wall_id, wall_name, immersal_map_id, langs, plane, marker_shape, badge_shape, marker_outline_mode, outline_uniform_color_hex, marker_use_badge, badge_corner, badge_size_ratio, ring_size_ratio, icon_color_hex, icon_size_ratio, label_gap_ratio, label_font_size_ratio, label_font_key, outline_preview, demo_field, displacement_demo, dev_places_enabled, contour_spin_deg_per_s, category_styles, badge_categories, outline_levels, hierarchy_levels, time_markers, pois, effect_defaults

# L2 editor: 1.2.6 Level 5 . Pages and templates [decided] -- six generic skeletons a page picks: each its zones (a pick of 1.2.5 / 1.2.2, On...
unity: TsScreen forms page/paper/sheet/over (Kit/Page/TsScreen) + PageView; gallery TplSheet/TplFull/TplList/TplForm/TplAr

- Item page > Item bar [row, decided] data `design.json > templates.item_page.item_bar` -- Where the item page's Item bar stands: Bottom (in the card bar's...

# L2 editor: 1.2.9 Media kit [decided] -- how media open, show and play in every place: the gallery, the item page, Animate; who...
unity: AppMediaDocument (app/media.json, family app.media), MediaKitRule (Media/Runtime/Rules), MediaKitRows (Media/Editor)

- Item page [group, decided] -- 
  - Leaving while playing [row, decided] data `D.app.media.item.leaving` -- Closing an item page while a video or a sound plays: the...
  - 3D stage [row, decided] data `D.app.media.item.stage_3d` -- A 3D model on the screen page stands on a see-through stage...
  - Point label [row, decided] data `D.app.media.item.point_label` -- What a tap on a point of a picture, a 360 or...
  - Full screen commands [row, decided] data `D.app.media.item.full_controls_s` -- In full screen the commands show for this long after a tap,...
  - Captions at start [row, decided] data `D.app.media.item.captions` -- A video with captions opens with them on (CC lit) or off;...
  - Speeds [row, decided] data `D.app.media.item.speeds` -- The speeds the 1x button steps through on a video or audio...
  - Invitations [row, decided] data `D.app.media.item.invitations` -- The invitation cards at the end of an item's panel (This picture...

# L2 editor: 5.1 All media [decided] -- every record, the one home of each, with its audits
unity: MediaRecord (Media/Runtime/Data) . rows MediaRecordRows (Media/Editor) . Details = RegionDrawer (PoiEditor/Editor/Places, U-DC16) . Depicts = TimeTagPicker (WallTime/Editor)

  - Now (then & now) [row, decided] data `D.media[].then_now.now` -- Makes this picture a then & now: its now is another picture...
  - Points & links [row, decided] data `D.media[].regions . panorama.points . model.points` -- Every point of this media and what each opens: drag a box...

# Settings named by the pack, planned (no registry yet, U-SETTINGS)

- visitor.view.* . media . ts.media.resume.<id>

- Total 31588 bytes (budget 32000: one section 22000, each more 2500)
