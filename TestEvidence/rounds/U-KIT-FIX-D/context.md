# Context: U-KIT-FIX-D (generated: `python tools/ctx.py --round U-KIT-FIX-D`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/Media/Runtime/Page": "3fc4dc413e9c", "card:code:TileStories/Assets/Framework/Media/Runtime/Playback": "75d6c8770d72", "card:code:TileStories/Assets/Framework/Media/Runtime/Rules": "0036c7291be4", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components": "2c3ffce75b90", "card:data:app.media": "df8a61639212", "card:data:media-kit": "9d8c57bee605", "card:data:place": "c5232d7f9d73", "card:ed:1.2.9": "dc544debf0e3", "card:ed:3.1.8": "2751c1a1e635", "card:ed:3.3.4": "ea07a0f3add2", "card:kit parts": "97bcc6ce411d", "pack": "ef0033f40ed6", "proj_guides/domains/media/_media.md#1": "f12c9e8d88b2"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: proj_guides/domains/media/_media.md S1.
- Owners named: 23; names that resolve to nothing: 0.
- Bytes per card: L0 4937, rules 1456, L1 Media 4501, kit 3957, app-tab rules 2585, code:Framework/Media/Runtime/Page 587 CUT from 623, code:Framework/Services/Runtime/Ui/Components 548 CUT from 2495, code:Framework/Media/Runtime/Playback 413, code:Framework/Media/Runtime/Rules 576 CUT from 612, kit parts 551 CUT from 2300, data:app.media 508, data:media-kit 517, data:place 683, ed:1.2.9 564 CUT from 3724, ed:3.1.8 589 CUT from 4114, ed:3.3.4 516 CUT from 758, kit parts in Paths 527 CUT from 2957, test fixtures 290 CUT from 1110, planned 130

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
- Services (543; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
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
- L5 page skeletons 3 . L4 components 46 . L3 elements 17 . L2 lines and type 10 . L1 surfaces 15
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

# Rules you will be checked on (round_check, on every file the round changes; generated from its checks)

- paths: every file changed since Base sits inside the round's Paths (a .meta is free; a file another open round's Paths own is a note)
- links: a code file (.cs, .uss, .uxml) added or changed since Base: a header comment, its line 1 at most 12 words (its line in the map)
- links: a new folder with files: its row in tools/notes/<Domain>.tsv (what it holds + what does not go there), at most 40 words (80 for a domain or wall root); a deleted folder: its row deleted
- comments_check: a .cs file changed since Base: comments only in its header (at most 3 lines, before the first type); none after code on a line; `// EXTERNAL:` lines are the one exception
- kit_lint: Kit-use lint without Unity: no colour/alpha/look literal in the kit's components, the demo pages and the domain pages.
- token_lint: Token-name lint without Unity: every `--ts-*` defined once, only allowed prefixes, the old (pre-level) names still in use.
- theme_values: Theme values check without Unity: the theme asset and its generated USS equal valores.md, cell by cell, in the 4 looks.
- kit_catalog: kit.md is what the code gives: after changing a kit part run `python tools/kit_catalog.py`
- img: an `img:` proof: each print newer than the round's last .cs/.uss change
- test: a `test:` fixture proof: its TestResults .xml in TestEvidence/rounds/<id>/, newer than the code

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
- PageView, SubRowView, TsBadge, TsButton, TsChevron, TsChip, TsCommandRows, TsCompare, TsDemoArc, TsDemoRing, TsDots, TsEmptyState, TsField, TsFilterPanel, TsGrabber, TsIcon, TsIconButton, TsIllustration, TsItemBar, TsListRow, TsMediaFrame, TsMediaGrid, TsMediaTile, TsMiniPlan, TsPanel, TsPanelBar, TsPictureLink, TsPointLayer, TsPointMarker, TsProgress, TsReadAlong, TsScroll, TsScrollPage, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStatusDot, TsText, TsTimeline, TsTopBar, TsTransport, TsVeil, TsVoiceWave

# Kit card (visible work): L5 + L4 name -- what, L3 names (`kit:<Part>` for a full row; L2/L1: `kit:L2`, `kit:L1`)

## L5 page skeletons (3)
- PageView -- A page over its host (the card's TakeoverView, the...
- TsScreen -- The page frame: one full screen of one form,...
- TsScrollPage -- The scroll page: a page body that scrolls inside...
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
- TsEmptyState -- States > Empty: a target not there yet, with...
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
- TsPeriodHead -- The period section header: date key, name, count, line...
- TsPictureLink -- The Picture link: a link to a media item...
- TsPointLayer -- The Point layer: numbered points over a picture, model...
- TsPointMarker -- The Point marker: a numbered disc in its number's...
- TsScroll -- The page scroller: vertical (or a sideways strip), no...
- TsShowFrame -- The App tab's "Show frame" (1.2.7; DC-173, DC-174, DC-196,...
- TsStatusRow -- The status row (V12d settings, AT-255, G-A D42): a...
- TsTimeline -- The Timeline (MD-06, 21, 600; AT-209): one element, three...
- TsTopBar -- The Top bar (AT-65/136/204/214): one 48 pt row, level...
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

- GalleryFilterBar.cs -- The gallery's one filter panel's body (md-22, MD-481; U-MD4b): the rows the...
- MediaGalleryPage.cs -- Media's gallery page: the place's media as one filterable grid.
- (cut: 2 more lines over this card's 600 bytes; in full: `ctx.py --level L2 code:TileStories/Assets/Framework/Media/Runtime/Page`)

# L2 code: Framework/Services/Runtime/Ui/Components/ (131 .cs; TileStories.Services.Ui)
the component kit: one view per component, one USS per family, tokens only

- Balloon/ (2) the kit's Full balloon (L4): view, pure geometry rule, sheet. Not the place's On tap content (Wall/Runtime/OnTap)
- Buttons/ (10) Button and Icon button, their family USS
- Chips/ (2) Chip and the chip row, their family USS
- (cut: 21 more lines over this card's 600 bytes; in full: `ctx.py --level L2 code:TileStories/Assets/Framework/Services/Runtime/Ui/Components`)

# L2 code: Framework/Media/Runtime/Playback/ (9 .cs; TileStories.Media)
the one playback: the loop over PlaybackRule and the card's audio and video owners and outputs. A view never owns an AudioSource or VideoPlayer; the Mini's look is the kit's

- VideoPreviewPool.cs -- The gallery's muted preview players (MD-698): a pool of at most Cap...
- (8 more: `ctx.py --level L2 code:Framework/Media/Runtime/Playback`)

# L2 code: Framework/Media/Runtime/Rules/ (54 .cs; TileStories.Media)
Media's pure rules (no Unity objects, EditMode-testable): playback, frames, commands, points, gallery, timeline, kit. Not views (Page/) nor state (Service/)

- GalleryCollapseRule.cs -- The gallery's filter bar while the visitor scrolls (MD-130, 323, 450), pure:...
- GalleryTileRule.cs -- A gallery tile's shape, rows and height (MD-131, MD-282, MD-678, MD-696), pure:...
- (cut: 2 more lines over this card's 600 bytes; in full: `ctx.py --level L2 code:TileStories/Assets/Framework/Media/Runtime/Rules`)

# L2 design: the pack's kit parts (kit.md rows)

- TsDots: file ``Ui/Components/Messages/TsDots.cs`` . block .ts-dots
- Progress as dots (the Lab's components/messages.js "progress", form dots), the kit's one dots part (U-CL K5): Steps = one short
- TsEmptyState: file ``Ui/Components/Page/TsEmptyState.cs`` . block .ts-empty
- States > Empty: a target not there yet, with its own picture.
- TsField: file ``Ui/Components/Fields/TsField.cs`` . block .ts-field
- (cut: 11 more lines over this card's 600 bytes; in full: `ctx.py --level L2 kit:<Part>`)

# L2 data: app.media = `Apps/<Wall>/Data/app/media.json` (record AppMediaDocument; owner Media; scope App) > gallery.*

- type `AppMediaDocument` (Media/Runtime/Data/MediaKitData.cs): fields gallery, item, animate, IsEmpty, subrow, single_opens, kinds_order, filter_bar_look, periods, world_breaks, collapse, scroll_to_period, columns, autoplay, hand_demo, IsEmpty, look, inner_open, IsEmpty, leaving, stage_3d, invitations, point_label, full_controls_s, captions, speeds, IsEmpty, filter, view, plays_first

# L2 data: media-kit = `Apps/<Wall>/Data/media-kit.json` (record MediaKitDocument; owner Media; scope Wall) > changes.gallery.*

- type `MediaKitDocument` (Media/Runtime/Data/MediaKitData.cs): fields gallery, item, animate, IsEmpty, subrow, single_opens, kinds_order, filter_bar_look, periods, world_breaks, collapse, scroll_to_period, columns, autoplay, hand_demo, IsEmpty, look, inner_open, IsEmpty, leaving, stage_3d, invitations, point_label, full_controls_s, captions, speeds, IsEmpty, filter, view, plays_first

# L2 data: place = `Apps/<Wall>/Data/places/<id>.json` (record WallConfigData place item; owner Wall; scope Wall) > media

- type `WallConfigData place item` (Wall/Runtime/Data/WallConfigData.cs): fields wall_id, wall_name, immersal_map_id, langs, plane, marker_shape, badge_shape, marker_outline_mode, outline_uniform_color_hex, marker_use_badge, badge_corner, badge_size_ratio, ring_size_ratio, icon_color_hex, icon_size_ratio, label_gap_ratio, label_font_size_ratio, label_font_key, outline_preview, demo_field, displacement_demo, dev_places_enabled, contour_spin_deg_per_s, category_styles, badge_categories, outline_levels, hierarchy_levels, time_markers, pois, effect_defaults

# L2 editor: 1.2.9 Media kit [decided] -- how media open, show and play in every place: the gallery, the item page, Animate; who...
unity: AppMediaDocument (app/media.json, family app.media), MediaKitRule (Media/Runtime/Rules), MediaKitRows (Media/Editor)

(no row named 'Gallery (subrow, single, kinds order, columns, collapse, scroll-to-period, filter-bar-look, periods-look, second-line, autoplay, hand-demo, world-breaks)': all rows shown)
- Gallery [group, decided] -- 
- (cut: 19 more lines over this card's 600 bytes; in full: `ctx.py --level L2 ed:1.2.9`)

# L2 editor: 3.1.8 The wall's media [decided] -- the whole wall's media in the author's order, and what this wall changes of the media...
unity: MediaKitDocument (media-kit.json, family media-kit), WallMediaSource (Media/Runtime/Sets), MediaKitRows (Media/Editor)

- The wall's set [list, decided] data `D.mediaKit.set.items` -- The whole wall's media, in the author's order: the media of the...
- This wall changes [group, decided] -- 23 rows (`ctx.py --level L2 ed:3.1.8/This wall changes`)
- (cut to its groups: 23 rows not shown; a group in full: `ctx.py --level L2 ed:3.1.8/<group>`)

# L2 editor: 3.3.4 Media [decided] -- this place's media, each a link to the block that shows it, each file with its...
unity: MediaRecordRows (3.3.4 view, Media/Editor) . PlaceMediaSource (Media/Runtime/Sets)

- The place's media [view, decided] -- The place's set: each record by its name and kind, a link...
- Make this order the place's own [action, decided] -- Writes the set shown now as the place's own list (one Undo...
- (cut: 3 more lines over this card's 600 bytes; in full: `ctx.py --level L2 ed:3.3.4`)

# L2 design: kit parts the Paths files use (69, most used first; reuse them, never copy)

- TsSurface, TsIconButton, TsTopBar, TsNavBar, TsSheet, TsTimeline, TsVolume, SubRowView, TsButton, TsIcon, TsText, TsChevron, TsPanel, TsProgress, TsNotice, TsReadAlong, TsStatusDot, TsListRow, TsPanelBar, TsScroll, TsCommandRows, TsScreen, TsAvatarButton, TsHalo (+45 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- (cut: 16 more lines over this card's 600 bytes; in full: `ctx.py --level L2 kit:<Part>`)

# L2 test fixtures of Media: print harnesses and helpers (reuse them, never copy)

- MediaBestOfPrintsTests (AppShell), MediaPagePrints (AppShell), GalleryFixtures (Media), MediaB1Options (AppShell)
- (cut: 4 more lines over this card's 600 bytes; in full: `ctx.py --level L2 code:<file>`)

# Planned, named by the pack (not on disk yet: `novo:` names; settings keys until U-SETTINGS)

- MediaState.ColumnsPinned . prefs

- Total 26107 bytes (budget 23456: one section 22000, each more 2500, + the rules block): OVER even with every card cut, the pack names too much
