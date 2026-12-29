# Context: U-CARD-FULLVIEW-PAGE (generated: `python tools/ctx.py --round U-CARD-FULLVIEW-PAGE`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/Card/Runtime/Audio/Screen": "102fb01c2266", "card:code:TileStories/Assets/Framework/Card/Runtime/Blocks": "d7473eb3b2fd", "card:code:TileStories/Assets/Framework/Card/Runtime/Blocks/Media": "43f60d897de1", "card:code:TileStories/Assets/Framework/Card/Runtime/Blocks/Navigation": "8ff019dbfd2e", "card:code:TileStories/Assets/Framework/Card/Runtime/Elements": "a26a637bc2c3", "card:code:TileStories/Assets/Framework/Card/Runtime/Navigation": "ce3e65f9649e", "card:code:TileStories/Assets/Framework/Card/Runtime/Navigation/Screen": "6a0a90f1d2bf", "card:code:TileStories/Assets/Framework/Card/Runtime/OnWall/World": "2b9c435d375e", "card:code:TileStories/Assets/Framework/Card/Runtime/Rules/Navigation": "1b9ace748c53", "card:code:TileStories/Assets/Framework/Card/Runtime/Sheet/Screen": "3b82af1b249b", "card:code:TileStories/Assets/Framework/Media": "e30cf0ec20a7", "card:code:TileStories/Assets/Framework/Media/Editor": "7cb7dff031e9", "card:code:TileStories/Assets/Framework/Media/Runtime": "b03d9db62fab", "card:code:TileStories/Assets/Framework/Media/Runtime/Page": "297e675159c4", "card:code:TileStories/Assets/Framework/Media/Runtime/Rules": "69192dc441e4", "card:code:TileStories/Assets/Framework/Media/Runtime/Service": "af969e9e5d14", "card:code:TileStories/Assets/Framework/Services/Runtime/Gestures": "1da3a5e5820d", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page": "978f9af81103", "card:data:card": "87d9c1e270fd", "card:data:place": "d94007a9e86a", "card:ed:1.2.9": "361ceac52bbd", "card:ed:2.1": "335448fe7163", "card:ed:3.3.4": "ea07a0f3add2", "card:ed:4.1": "044346b456e1", "card:ed:4.2": "0676589bb82f", "card:ed:4.3": "ecbef103f50b", "card:ed:4.6": "02a6c85ab453", "card:ed:5.1": "ba550b10e07a", "card:ed:5.2": "5737d99bcad3", "card:kit parts": "fb5cab7b65b3", "card:set:captions_start": "0f08771c8623", "card:set:media.place": "5ee0be16fca8", "card:set:media.speed": "74fc69670a6f", "card:set:sound.captions": "da527a143853", "pack": "1066931b6714", "proj_guides/__AI_worker.md#3": "03aad0222dd1", "proj_guides/domains/detail-card/_detail-card.md#2": "6cc14e3f8ca5", "proj_guides/domains/detail-card/_detail-card.md#4": "237d0940a847"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: proj_guides/__AI_worker.md S3; proj_guides/domains/detail-card/_detail-card.md S4; proj_guides/domains/detail-card/_detail-card.md S2.
- Owners named: 68; names that resolve to nothing: 0.
- Bytes per card: L0 4576, rules 1918, L1 Card 4784, L1 Media 4400, L1 AppShell 3503, L1 PoiEditor 3748, L1 TestKit 1831, L1 Guide 4106, kit 4944, app-tab rules 14221, code:Framework/Media 1023, code:Framework/Media/Runtime 1855, code:Framework/Card/Runtime/Audio/Screen 231, code:Framework/Card/Runtime/Blocks 346, code:Framework/Card/Runtime/Blocks/Media 283, code:Framework/Card/Runtime/Blocks/Navigation 299, code:Framework/Card/Runtime/Elements 596, code:Framework/Card/Runtime/Navigation 322, code:Framework/Card/Runtime/Navigation/Screen 1682, code:Framework/Card/Runtime/OnWall/World 196, code:Framework/Card/Runtime/Rules/Navigation 278, code:Framework/Card/Runtime/Sheet/Screen 693, code:Framework/Media/Editor 415, code:Framework/Media/Runtime/Page 481, code:Framework/Media/Runtime/Rules 380, code:Framework/Media/Runtime/Service 383, code:Framework/Services/Runtime/Gestures 444, code:Framework/Services/Runtime/Ui/Components/Page 344, kit parts 1778, data:card 675, data:place 676, ed:1.2.9 1211, ed:2.1 395, ed:3.3.4 758, ed:4.1 1491, ed:4.2 613, ed:4.3 2515, ed:4.6 1337, ed:5.1 4993, ed:5.2 3448, set:captions_start 31, set:media.place 320, set:media.speed 289, set:sound.captions 281, kit parts in Paths 2854, test fixtures 2132

# L0 project (always; 5 dimensions, one line a node; descend: `ctx.py --level L1 <Domain>`, `--level L2 <id>`)

## code `TileStories/Assets/Framework/<Domain>` (.cs files; ids `code:<path>`)
- Album (0; no asm) the album, keepsakes and What next (M11): today only its interface words
- AppShell (144; AppShell L15) the composition root: what names every owner
- Card (398; Card L8) the card: sheet, blocks, elements, navigation, the Mini face, AR placement
- DevTools (27; DevTools) assembly TileStories.DevTools (Editor and development builds only, namespace TileStories.DevTools): the...
- Feedback (24; Feedback L14) consent, opinion and corrections, the study's surveys (M13): the questionnaire engine, its rules and words
- Find (40; Find L7) the one finder: the search index, query state, filter, results and the minimap
- Games (0; no asm) the wall's games (M7): today only its interface words
- Geo (4; Geo L6) the city and its map layers (M9); since M4 the wall's georeference record (geo.json) and its site handed...
- Guide (87; Guide L9) the guide (_6.10_Guide_Kit; born in M1 with one tour step): the tour, its voice packs; later the dock, the...
- Media (177; Media L7) the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's...
- PoiEditor (253; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (655; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (90; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
- Wall (397; Wall L4) the painted wall in AR: config, session, tracking, markers, selection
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
- L5 page skeletons 5 . L4 components 60 . L3 elements 19 . L2 lines and type 11 . L1 surfaces 15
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
- owner_lint: Owner lint: one owner per function (tools/owners.json); code outside it that re-implements the function is red.
- baseline: a file the round changes that tools/kit_lint.baseline, owner_lint.baseline or token_lint.baseline still holds: its lines go, or the round file says `Baseline: kept <file> -- <reason>`
- kit_catalog: kit.md is what the code gives: after changing a kit part run `python tools/kit_catalog.py`
- img: an `img:` proof: each print newer than the round's last .cs/.uss change
- test: a `test:` fixture proof: its TestResults .xml in TestEvidence/rounds/<id>/, newer than the code

# L1 Card (`Framework/Card`; asm Card L8 -> Media, Find, WallTime, Wall, Data, Services, Services.Ui, LookKit)

the card: sheet, blocks, elements, navigation, the Mini face, AR placement

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Card/<folder>`)
- Dev/ (19) the card's dev code and galleries (TileStories.DevTools by .asmref): the card and nav harnesses, gallery definitions and media
- Dev/CardGallery/ (0) CardGalleryScene.unity: the Phase A card gallery (CardGalleryTests load it)
- Dev/CardNavGallery/ (0) CardNavGalleryScene.unity: the Phase A navigation gallery
- Dev/GalleryVideo/ (0) gallery_short.mp4 (12 s) and gallery_long.mp4 (95 s): 160x90, 10 fps, silent, written by CardGalleryVideoGenerator
- Editor/ (4) the card's Editor tools (TileStories.Editor by .asmref)
- Editor/Dev/ (2) generators of the gallery media: the gallery video and the .glb writer
- Runtime/ (218) assembly TileStories.Card (L8, namespace TileStories.Card)
- Runtime/ArPlacement/ (3) the card's AR placement owner: ONE model in the world at a time [sub: Screen]
- Runtime/Audio/ (1) the card's Mini face only (Screen/); the audio and video owners live in Media/Runtime/Playback [sub: Screen]
- Runtime/Blocks/ (50) the block system's infrastructure (registry, stack builder, bind context, field reader); one sub-folder per block family [sub: About, Animate, Ar, Community, Media, Meta, Navigation, Play, Stories, Visit]
- Runtime/Data/ (2) the card's config records (TileStories.Data by .asmref): CardConfigData and ElementOptions
- Runtime/Elements/ (28) the composed blocks' elements: UI Toolkit pieces that draw on ANY panel, their element views and Components.uss
- Runtime/Navigation/ (28) the card's ontology: the families and the nav model; Screen/ holds the bars and menus [sub: Screen]
- Runtime/OnWall/ (1) the card on the wall (WP-110 Tablet + Mini): World/ holds CardOnWallView, a client of the world container [sub: World]
- Runtime/Rules/ (68) pure card rules, one sub-folder per feature [sub: ArPlacement, Blocks, Elements, Navigation, Sheet, Show]
- Runtime/Sheet/ (31) the card's host on the wall and the sheet: tap-outside dismissal; Screen/ holds the sheet, host and chrome [sub: Screen]
- Runtime/Show/ (1) the card's show-target resolver (poi:, s:, b: addresses for the guide's shows). Not the show registry or player (Services/Runtime/Ui/Show, Guide/Runtime/Show)
- Runtime/State/ (2) the card's local state and the poll results seam
- Runtime/Time/ (1) the card's view of the wall's time: Screen/CardTimeChip (reads the wall's TimeState) [sub: Screen]
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Tests/ (157) the card's tests
- Tests/EditMode/ (94) EditMode (TileStories.Editor.Tests by .asmref): the block contract, elements, navigation, the card's rules and words
- Tests/Live/ (7) TileStories.Editor.Tests.Live: the EditMode fixtures that ENTER Play Mode (10-45 s each); PlayModeEntryRuleTests keeps them here and only them
- Tests/PlayMode/ (56) PlayMode (TileStories.Tests.Runtime by .asmref): the card scene, the Phase A gallery, media, navigation, preview

## editor nodes it owns (`ed:<number>`)
- 3.3.6 Card (12 rows, decided): its sections, its blocks in order and each block's content
- 4.1 Card (6 rows, decided): how the sheet opens and looks, the next card's peek, the mini player
- 4.2 Sections (3 rows, decided): the card's chapters, one per Navigation Bar item
- 4.3 Blocks (14 rows, decided): the element looks, the block layouts, each block kind and the guide's entries on...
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
- PageView, PathLineView, PathListView, PathPage, TsAvatarButton, TsAxis, TsBadge, TsBeside, TsBubble, TsButton, TsButtonStack, TsChevron, TsChip, TsChipRow, TsChoice, TsDemoHand, TsDivider, TsGrid, TsHalo, TsIcon, TsIconButton, TsIcons, TsLight, TsList, TsListPoint, TsListRow, TsMaterial, TsMediaFrame, TsMediaGrid, TsMediaTile, TsMini, TsNavBar, TsOpenRow, TsPageLink, TsPager, TsPanel, TsPictureLink, TsPressable, TsProgress, TsReadAlong, TsRingMark, TsScroll, TsSheet, TsShowFrame, TsStatusDot, TsSurface, TsTap, TsText, TsTimeline, TsTopBar

# L1 Media (`Framework/Media`; asm Media L7 -> WallTime, Wall, Data, Services, Services.Ui, LookKit)

the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's and the wall's sets, the one playback, the media kit, the gallery and item pages. Kit parts it shows are the App tab's (Services/Runtime/Ui), never Media's own; the visitor's remembered choices belong to the settings registry (U-SETTINGS)

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Media/<folder>`)
- Dev/ (0) Media's dev-only pages (TileStories.DevTools by .asmref); never in a build. Kit demo pages go in Services/Dev/ComponentGallery
- Editor/ (8) Media's Editor rows and checks (TileStories.Editor by .asmref): the media kit, records, points, 3D and 360 rows, the Live Play Mode applier. Not runtime code; the rows' tree is EditorIndex.json
- Runtime/ (101) assembly TileStories.Media (L7): runtime code by feature folder. Editor rows go in Media/Editor, tests in Media/Tests, dev pages in Media/Dev, UI parts in the App tab kit
- Runtime/Data/ (4) the media records and documents (TileStories.Data by .asmref): MediaRecord and its parts, PlaceMediaSet, the media kit document and defaults. Plain data only: no rules, no Unity objects
- Runtime/Page/ (17) Media's pages (the gallery, the item page, its panel and the timeline view): binders that put kit parts and data on a page. No look values, no own UI parts (kit first), no pure rules (Rules/) [sub: Pieces]
- Runtime/Playback/ (10) the one playback: the loop over PlaybackRule and Media's audio and video owners and players. A view never owns an AudioSource or VideoPlayer; the Mini's look is the kit's
- Runtime/Preview/ (7) the 3D and 360 preview owner the card and the item page read: one slot per block, the stage camera and lights. Not the item page's pieces (Page/Pieces)
- Runtime/Rules/ (52) Media's pure rules (no Unity objects, EditMode-testable): playback, frames, commands, points, gallery, timeline, kit. Not views (Page/) nor state (Service/) [sub: Preview]
- Runtime/Service/ (5) the media session: MediaService (records, kit, sets, the page stack, playback), its state and the item set. Not pages (Page/) nor pure rules (Rules/)
- Runtime/Sets/ (4) the media sources: a place's (explicit ids or the card's files) and the wall's (media-kit set). Not the records (Data/) nor the gallery's order (Rules/)
- Runtime/Show/ (1) Media's show-target resolver (m:, d:, p: addresses). Not the registry (Services/Runtime/Ui/Show)
- Runtime/Words/ (0) Media's interface words (Media.words.json, md_* keys), written by the words importer. Never words inside code or the place's own texts
- Tests/ (68) Media's tests (the test assemblies by .asmref). Shared fixtures go in TestKit
- Tests/EditMode/ (66) Media's EditMode tests: rules, records, kit files and a place's set as data (TileStories.Editor.Tests by .asmref). Scene and page tests go in PlayMode
- Tests/PlayMode/ (2) Media's PlayMode tests: the service and pages on the real wall (TileStories.Tests.Runtime by .asmref). Pure rules are tested in EditMode

## editor nodes it owns (`ed:<number>`)
- 1.2.9 Media kit (23 rows, decided): how media open, show and play in every place: the gallery, the item page,...
- 3.1.8 The wall's media (23 rows, decided): the whole wall's media in the author's order, and what this wall changes of...
- 3.3.4 Media (2 rows, decided): this place's media, each a link to the block that shows it, each file...

## data families (`data:<family>`)
- owns app.media = app/media.json (AppMediaDocument, App)
- owns media-kit = media-kit.json (MediaKitDocument, Wall)
- reads wall-life=wall-life.json [Wall]

## settings (`set:<key>`)
- 5 Media (remembered on their screen) [Media]

## kit parts its code uses (`kit:<Part>`)
- PageView, SubRowView, TsBadge, TsButton, TsChevron, TsChip, TsCommandRows, TsCompare, TsDemoArc, TsDemoRing, TsDots, TsEmptyState, TsField, TsFilterPanel, TsFloatPlayer, TsIcon, TsIconButton, TsIcons, TsIllustration, TsItemBar, TsItemPage, TsItemPanel, TsListRow, TsMediaFrame, TsMediaGrid, TsMediaTile, TsMiniPlan, TsPanel, TsPanelBar, TsPlayList, TsPointLayer, TsPointList, TsPointMarker, TsProgress, TsReadAlong, TsScroll, TsScrollPage, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStage, TsStatusDot, TsTap, TsText, TsTimeline, TsTopBar, TsTransport, TsVeil, TsVoiceWave

# L1 AppShell (`Framework/AppShell`; asm AppShell L15 -> Feedback, Card, Guide, Find, Media, Geo, WallTime, Wall, Data, Services.Ui, Services, LookKit, Lofelt.NiceVibrations)

the composition root: what names every owner

## code folders (.cs files; line = what it holds, what does not go there; ids `code:AppShell/<folder>`)
- Editor/ (13) the app's build checks (TileStories.Editor by .asmref)
- Editor/Build/ (9) build guards: dev features and the POI Editor rig never ship
- Editor/Onboarding/ (1) Start's Editor lists: the pictures Start can stand on (App > 1.3.2)
- Runtime/ (59) assembly TileStories.AppShell (L15, namespace TileStories.AppShell): StaticState, every mutable runtime static's reset
- Runtime/Data/ (1) AppShell records in TileStories.Data (by .asmref): the screens document
- Runtime/Explore/ (1) Explore, the no-camera home: its screen view and sheet (the head and the camera row today; its list is M2b6's) [sub: Screen]
- Runtime/Format/ (1) the screen format host: size, dpi and safe area to root classes and panel scale
- Runtime/Haptics/ (1) the device's haptics plugin behind IHaptics (Nice Vibrations)
- Runtime/Main/ (4) the main AR screen chrome: top buttons, action bar, the Mini place, the guide panel
- Runtime/Notices/ (6) the system notices' dock under the search on the screens' notices layer, its host, and the network's notice drawn in it (M2a6)
- Runtime/Onboarding/ (13) the launch: its preset and its host [sub: Screen]
- Runtime/Router/ (2) the app router, the screens host document and its sheet
- Runtime/Rules/ (2) pure AppShell rules, one sub-folder per feature [sub: Onboarding, Router]
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Tests/ (72) the composition root's tests
- Tests/EditMode/ (28) EditMode (TileStories.Editor.Tests by .asmref): StaticState's resets
- Tests/PlayMode/ (44) PlayMode (TileStories.Tests by .asmref): the screens host and Start on the real scene

## editor nodes it owns (`ed:<number>`)
- 1.3 Screens (0 rows, decided): the screens around the wall: the actions, Start and the first run, Settings and...
- 1.3.2 Start and first run (15 rows, decided): Start, and the first run: Choose's questions, who's exploring and where it is asked,...
- 1.3.3 Settings and You (16 rows, decided): what Settings shows (each switched in its element), its areas and words, and You
- 1.3.4 Main AR screen (20 rows, decided): the wall in the camera: the composer (the Mini, the AI button, Azu, the...
- 1.3.6 Explore and Today's city (5 rows, decided): the non-AR path: its sections in order, and the city map

## data families (`data:<family>`)
- owns app.screens = app/screens.json (AppScreensSettings, App)
- reads app.design=app/design.json [Services] . app.feedback=app/feedback.json [Feedback] . app.helpers=app/helpers.json [Services] . app.icons=app/icons.json [Services] . app.policy=app/policy.json [Services] . app.profiles=app/profiles.json [Services] . feedback=feedback.json [Feedback]

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- DownloadsView, PageView, PathListView, PathPage, TsBackdrop, TsBubble, TsButton, TsButtonStack, TsChevron, TsChip, TsChoice, TsDots, TsFade, TsGlassSource, TsHills, TsIcon, TsIconButton, TsIcons, TsIllustration, TsItemPage, TsLight, TsListRow, TsNavBar, TsNotice, TsPanelBar, TsReadAlong, TsScreen, TsScroll, TsSegmented, TsSheet, TsShowFrame, TsSurface, TsSwitch, TsText, TsTiles, TsTopBar, TsVoiceRecorder, TsVoiceWave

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
- reads app.design=app/design.json [Services] . app.helpers=app/helpers.json [Services] . app.icons=app/icons.json [Services] . app.policy=app/policy.json [Services] . app.profiles=app/profiles.json [Services] . app.screens=app/screens.json [AppShell]

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- TsDivider, TsIcons

# L1 TestKit (`Framework/TestKit`; asm Editor.Tests -> Editor, Tests.Runtime, Card, WallTime, Media, Geo, Guide, Feedback, Find, Wall, Data, Services.Ui, Services, LookKit, AppShell, DevTools)

the test assemblies' homes: shared fixtures and the architecture guards

## code folders (.cs files; line = what it holds, what does not go there; ids `code:TestKit/<folder>`)
- EditMode/ (66) assembly TileStories.Editor.Tests: the shared EditMode fixtures and the source-scanning guards
- EditMode/Guards/ (36) the architecture and kit-use guards over the whole project (domain shape, composition root, kit use, skins) and their allowances. Not a domain's own tests (its Tests/ folder)
- PlayMode/ (24) assembly TileStories.Tests.Runtime: the shared PlayMode fixtures (TestPaths, TestEvidence, FixedFrameForTheRun, ReferenceCard)

## editor nodes it owns (`ed:<number>`)

## data families (`data:<family>`)
- owns none

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- EdgeIndicatorView, FullBalloonView, PageView, PathLineView, PathListView, ScrollPaper, SubRowArc, SubRowView, TsAnimatedIcon, TsAvatarButton, TsBackdrop, TsBadge, TsBubble, TsButton, TsChevron, TsChip, TsChoice, TsComet, TsCommandRows, TsDemoArc, TsDemoHand, TsDivider, TsDots, TsFade, TsField, TsFilterPanel, TsGlassSource, TsGlint, TsGrid, TsHalo, TsIcon, TsIconButton, TsIcons, TsIllustration, TsItemPage, TsLight, TsLiveGround, TsMaskedImage, TsMaterial, TsMediaFrame, TsMini, TsMiniPlan, TsNavBar, TsNotice, TsOpenRow, TsPanel, TsPanelBar, TsPeriodKey, TsPlaceFloat, TsPressable, TsProgress, TsReadAlong, TsRingMark, TsRoughFrame, TsScreen, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStars, TsStatusDot, TsSurface, TsSwitch, TsTap, TsText, TsTiles, TsTimeline, TsTopBar, TsTransport, TsVoiceRecorder, TsVoiceWave, TsVolume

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

# Kit card (visible work): L5 + L4 name -- what, L3 names (`kit:<Part>` for a full row; L2/L1: `kit:L2`, `kit:L1`)

## L5 page skeletons (5)
- PageView -- A page over its host: head, page area, path...
- PathPage -- One page on the app's path: every page skeleton...
- TsItemPage -- The item page skeleton (U-KIT-ITEM, level 5): one item...
- TsScreen -- The page frame: one full screen of one form.
- TsScrollPage -- The scroll page: a page body that scrolls inside...
## L4 components (60)
- DownloadsView -- Settings' Downloads area: the visit pack's size, state and...
- EdgeIndicatorView -- The screen's edge a line leaves by, drawn for...
- FullBalloonView -- The App tab's Full balloon: a balloon, its line...
- PathLineView -- The app's path line under a page title, from...
- PathListView -- "Path history": the path's pages in a glass panel.
- ScrollPaper -- The Sub-row's Scroll layout's paper: a parchment sheet between...
- SubRowArc -- The Sub-row's one top line (SubRowEdgeRule): straight between the...
- SubRowView -- The Sub-row: the second row a client's open button...
- TsAnimatedIcon -- An animated UI icon: its function's frames in a...
- TsAxis -- The Axis: a line with marks placed along it...
- TsBadge -- The Badge: a tag, a photo caption, or a...
- TsBeside -- The Beside: a mark (ring, number, sample, bar) beside...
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
- TsFilterPanel -- The Filters panel (KIT-U4A, D2): an eyebrow, then one...
- TsFloatPlayer -- The Float player: a playing video left small at...
- TsGrid -- The Grid: equal-width cells in rows that wrap (one...
- TsIllustration -- The kit's pictures: empty-state grid, audio disc, camera-off disc.
- TsItemBar -- The Item bar: a bar panel holding the Guide,...
- TsItemPanel -- The item panel: an item page's description under the...
- TsList -- A list: rows with dividers between them, framed in...
- TsListPoint -- The List point: one reading-list line, its bullet or...
- TsListRow -- A list row: icon, words, line, value and a...
- TsMaskedImage -- A picture clipped to the look's content motif by...
- TsMediaFrame -- The Media frame: every block picture's frame.
- TsMediaGrid -- The media grid (U-CL C7): rows of media tiles,...
- TsMediaTile -- The media tile: one picture tile for every grid...
- TsMini -- The Mini: the card's small sheet at the screen's...
- TsMiniPlan -- A mini-plan: a 360's compass tile or a wall...
- TsNavBar -- The Navigation bar: one painted bar of items, one...
- TsNotice -- A system notice or toast: the app speaking about...
- TsOpenRow -- The Open Row: a preview's last line that opens...
- TsPageLink -- The Page link: a neighbour page's card, label over...
- TsPager -- The Pager: side-by-side pages in a clipped row, tallest...
- TsPeriodHead -- The period section header: date key, name, count, line...
- TsPictureLink -- The Picture link: a link to a media item,...
- TsPlaceFloat -- The place float: what a place opens on the...
- TsPlayList -- The Play list: an in-page list of things that...
- TsPointLayer -- The Point layer: numbered points over a picture, model...
- TsPointList -- The Point list: an item's numbered points in its...
- TsPointMarker -- The Point marker: a numbered disc in its number's...
- TsScroll -- The page scroller: no bars; glides, pages, reveals, drags.
- TsShowFrame -- The App tab's "Show frame": camera corners round what...
- TsStage -- The Stage: what stands in an item's frame, its...
- TsStatusRow -- The status row: a state told on its own...
- TsTimeline -- The Timeline: Media's lanes, period grid, or dated story...
- TsTopBar -- The Top bar (AT-65/136/204/214): every page head's one skeleton.
- TsTransfer -- The Transfer: a download's plate with its state and...
- TsTransport -- The transport: one owner of the play, pause, seek...
- TsVoiceRecorder -- The Voice recorder: veil, tap plate, hold pill and...
- TsVoiceWave -- The voice wave: rounded bars following a voice or...
## L3 elements (19)
- TsAvatarButton, TsButton, TsButtonStack, TsChip, TsChipRow, TsField, TsIcon, TsIconButton, TsIcons, TsPeriodKey, TsPressable, TsProgress, TsRingMark, TsSegmented, TsSlider, TsStars, TsStatusDot, TsSwitch, TsTap
- L2 11, L1 15: lines, type and surfaces (look values live only there)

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

# L2 code: Framework/Media/ (177 .cs; no assembly)
the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's and the wall's sets, the one playback, the media kit, the gallery and item pages. Kit parts it shows are the App tab's (Services/Runtime/Ui), never Media's own; the visitor's remembered choices belong to the settings registry (U-SETTINGS)

- Dev/ (0) Media's dev-only pages (TileStories.DevTools by .asmref); never in a build. Kit demo pages go in Services/Dev/ComponentGallery
- Editor/ (8) Media's Editor rows and checks (TileStories.Editor by .asmref): the media kit, records, points, 3D and 360 rows, the Live Play Mode applier. Not runtime code; the rows' tree is EditorIndex.json
- Runtime/ (101) assembly TileStories.Media (L7): runtime code by feature folder. Editor rows go in Media/Editor, tests in Media/Tests, dev pages in Media/Dev, UI parts in the App tab kit
- Tests/ (68) Media's tests (the test assemblies by .asmref). Shared fixtures go in TestKit

# L2 code: Framework/Media/Runtime/ (101 .cs; TileStories.Media)
assembly TileStories.Media (L7): runtime code by feature folder. Editor rows go in Media/Editor, tests in Media/Tests, dev pages in Media/Dev, UI parts in the App tab kit

- Data/ (4) the media records and documents (TileStories.Data by .asmref): MediaRecord and its parts, PlaceMediaSet, the media kit document and defaults. Plain data only: no rules, no Unity objects
- MediaRegistrations.cs -- Media's registrations: setting keys, two document families, metric events.
- Page/ (17) Media's pages (the gallery, the item page, its panel and the timeline view): binders that put kit parts and data on a page. No look values, no own UI parts (kit first), no pure rules (Rules/)
- Playback/ (10) the one playback: the loop over PlaybackRule and Media's audio and video owners and players. A view never owns an AudioSource or VideoPlayer; the Mini's look is the kit's
- Preview/ (7) the 3D and 360 preview owner the card and the item page read: one slot per block, the stage camera and lights. Not the item page's pieces (Page/Pieces)
- Rules/ (52) Media's pure rules (no Unity objects, EditMode-testable): playback, frames, commands, points, gallery, timeline, kit. Not views (Page/) nor state (Service/)
- Service/ (5) the media session: MediaService (records, kit, sets, the page stack, playback), its state and the item set. Not pages (Page/) nor pure rules (Rules/)
- Sets/ (4) the media sources: a place's (explicit ids or the card's files) and the wall's (media-kit set). Not the records (Data/) nor the gallery's order (Rules/)
- Show/ (1) Media's show-target resolver (m:, d:, p: addresses). Not the registry (Services/Runtime/Ui/Show)
- Words/ (0) Media's interface words (Media.words.json, md_* keys), written by the words importer. Never words inside code or the place's own texts

# L2 code: Framework/Card/Runtime/Audio/Screen/ (1 .cs; TileStories.Card)
the card's face of the Mini: Media's held sound, else the minimised place

- CardMiniFace.cs -- The card's face of the Mini (Detail Card > 4.1 Mini player).

# L2 code: Framework/Card/Runtime/Blocks/ (50 .cs; TileStories.Card)
the block system's infrastructure (registry, stack builder, bind context, field reader); one sub-folder per block family

- BlockStackBuilder.cs -- What a POI's card WILL show (_3.1 section 3), as one pure...
- (19 more: `ctx.py --level L2 code:Framework/Card/Runtime/Blocks`)

# L2 code: Framework/Card/Runtime/Blocks/Media/ (3 .cs; TileStories.Card)
the Media family: kinds, views and their .uss

- MediaPreviewView.cs -- The card's one media block: Media's preview of the place's set.
- (3 more: `ctx.py --level L2 code:Framework/Card/Runtime/Blocks/Media`)

# L2 code: Framework/Card/Runtime/Blocks/Navigation/ (2 .cs; TileStories.Card)
the Navigation family: kinds and views

- NavContentsBlockView.cs -- The nav_contents block (_3.2 5.6): the card's contents, a row per block.
- (1 more: `ctx.py --level L2 code:Framework/Card/Runtime/Blocks/Navigation`)

# L2 code: Framework/Card/Runtime/Elements/ (28 .cs; TileStories.Card)
the composed blocks' elements: UI Toolkit pieces that draw on ANY panel, their element views and Components.uss

- CarouselElement.cs -- The carousel element: a swiped strip of captioned pictures.
- PictureElement.cs -- The picture element: one picture in the kit's frame.
- PicturePairElement.cs -- The picture pair element: two pictures side by side in one proportion.
- VideoElement.cs -- The video element: a muted looping poster that opens its item.
- (26 more: `ctx.py --level L2 code:Framework/Card/Runtime/Elements`)

# L2 code: Framework/Card/Runtime/Navigation/ (28 .cs; TileStories.Card)
the card's ontology: the families and the nav model; Screen/ holds the bars and menus

- CardNavModel.cs -- The map of ONE open card (_3.2 section 4.1): what every navigation...
- (3 more: `ctx.py --level L2 code:Framework/Card/Runtime/Navigation`)

# L2 code: Framework/Card/Runtime/Navigation/Screen/ (25 .cs; TileStories.Card)
the navigation bars, menus and their views (Navigation.uss)

- BarSheetNavView.cs -- The bar_sheet navigation element (_3.2 section 5.2, B3): the bottom bar whose...
- BottomBarNavView.cs -- The bottom bar (_3.2 section 5.2, B1): up to Bar Slots icon...
- BuiltInNavElements.cs -- The framework's navigation elements kept for a later rebuild (_3.3 TODOs, [rebuild]),...
- CardLayoutView.cs -- The card's LAYOUT applied to its stack (_3.2 section 6.1, steps 13-14):...
- CardMenuOverlay.cs -- The card's ONE overlay owner (_3.2 sections 4.2 and 5.3, step 8):...
- DrawerTreeNavView.cs -- The drawer_tree element: the card's outline in a drawer (_3.2 section 5.3).
- FamilyPagerNavView.cs -- The family_pager navigation element (_3.2 section 6.1, step 14): the section being...
- IconTabsChipsNavView.cs -- The icon_tabs_chips navigation element (_3.2 section 5.1, canvas A2, L1 + L2):...
- IconTabsNavView.cs -- The icon tabs icon_tabs_chips draws over its chip row (_3.2 section 5.1):...
- KindChipsNavView.cs -- The kind_chips navigation element (_3.2 section 5.1, canvas A3, L2 flat): every...
- NavBarView.cs -- The card's Navigation Bar bound onto the kit's TsNavBar.
- NavController.cs -- The one driver of moving inside the open card.
- NextUpNavView.cs -- The next_up navigation element (_3.2 section 5.2, canvas B4, linear): a gentle...
- ProgressMapNavView.cs -- The progress_map navigation element (_3.2 section 5.1, canvas E2, an L1 map...
- TabsNavView.cs -- A row of tabs, one per section of the card, in a...
- (11 more: `ctx.py --level L2 code:Framework/Card/Runtime/Navigation/Screen`)

# L2 code: Framework/Card/Runtime/OnWall/World/ (1 .cs; TileStories.Card)
the card on the wall's world-space views

- CardOnWallView.cs -- The card on the wall (WP-110): a world container client.

# L2 code: Framework/Card/Runtime/Rules/Navigation/ (22 .cs; TileStories.Card)
pure navigation rules: the ontology, the nav model's rules, bars and menus

- NavBarRule.cs -- The Navigation Bar, pure.
- (21 more: `ctx.py --level L2 code:Framework/Card/Runtime/Rules/Navigation`)

# L2 code: Framework/Card/Runtime/Sheet/Screen/ (28 .cs; TileStories.Card)
the sheet, host, chrome, block stack and the card .uss (PoiCard, CardTokens, CardParts)

- BlockFullView.cs -- A block in full view: its second view in the takeover.
- CardFullViewOpener.cs -- What opens in the full view over the card.
- CardPath.cs -- The card's own line on the app's path: its PathPage.
- IBlockView.cs -- What a block view is handed when bound, and its contract.
- PoiCardSheetView.cs -- The card's bottom sheet: a kit TsSheet in its stops form.
- TakeoverView.cs -- The full view over the card: a page, a chip per sibling.
- (25 more: `ctx.py --level L2 code:Framework/Card/Runtime/Sheet/Screen`)

# L2 code: Framework/Media/Editor/ (8 .cs; TileStories.Editor)
Media's Editor rows and checks (TileStories.Editor by .asmref): the media kit, records, points, 3D and 360 rows, the Live Play Mode applier. Not runtime code; the rows' tree is EditorIndex.json

- MediaRecordsMove.cs -- Moves the card's media blocks into media records and each place's list.
- (7 more: `ctx.py --level L2 code:Framework/Media/Editor`)

# L2 code: Framework/Media/Runtime/Page/ (17 .cs; TileStories.Media)
Media's pages (the gallery, the item page, its panel and the timeline view): binders that put kit parts and data on a page. No look values, no own UI parts (kit first), no pure rules (Rules/)

- MediaTileMotion.cs -- A Best of tile's motion: video loop or 3D/360 ring.
- MediaTileView.cs -- Media's binder of the kit's media tile for one record.
- (9 more: `ctx.py --level L2 code:Framework/Media/Runtime/Page`)

# L2 code: Framework/Media/Runtime/Rules/ (52 .cs; TileStories.Media)
Media's pure rules (no Unity objects, EditMode-testable): playback, frames, commands, points, gallery, timeline, kit. Not views (Page/) nor state (Service/)

- MediaHighlightsRule.cs -- The card's Media preview (MD-141, 142, 156, 676), pure.
- (46 more: `ctx.py --level L2 code:Framework/Media/Runtime/Rules`)

# L2 code: Framework/Media/Runtime/Service/ (5 .cs; TileStories.Media)
the media session: MediaService (records, kit, sets, the page stack, playback), its state and the item set. Not pages (Page/) nor pure rules (Rules/)

- MediaService.cs -- The session's one Media service (MD-27, 364), on the session's object.
- (4 more: `ctx.py --level L2 code:Framework/Media/Runtime/Service`)

# L2 code: Framework/Services/Runtime/Gestures/ (12 .cs; TileStories.Services)
the kit's gesture part (Gesture: swipe, press, pinch-pan, hold-carry; TwoFingerPinch, LongPress) and its pure rules. The one owner of pointer capture (kit_lint S25); not what a gesture does (its client)

- SwipeGrab.cs -- A swipeable part claims a finger once it moved, never at touch-down.
- (11 more: `ctx.py --level L2 code:Framework/Services/Runtime/Gestures`)

# L2 code: Framework/Services/Runtime/Ui/Components/Page/ (20 .cs; TileStories.Services.Ui)
the page parts: head, Item bar, Chevron, Point marker, Empty, their tokens and USS

- ItemFullRule.cs -- The item page's full view, pure (MD-72, 286, 529; U-KIT-ITEM).
- (20 more: `ctx.py --level L2 code:Framework/Services/Runtime/Ui/Components/Page`)

# L2 design: the pack's kit parts (kit.md rows)

- PageView: file ``Ui/Screens/PageView.cs`` . block -
- A page over its host: head, page area, path list.
- options: -
- demo pages: ItemPage, Level4, Sheet, Templates
- PathPage: file ``Ui/Screens/PathPage.cs`` . block -
- One page on the app's path: every page skeleton composes one (U-KIT-PAGE).
- options: -
- demo pages: -
- TsPageLink: file ``Ui/Components/Lists/TsPageLink.cs`` . block .ts-page-link
- The Page link: a neighbour page's card, label over name.
- options: End
- demo pages: Marks
- TsScroll: file ``Ui/Components/Page/TsScroll.cs`` . block .ts-scroll
- The page scroller: no bars; glides, pages, reveals, drags.
- options: FillPage; Centre
- demo pages: Level4, Sheet
- TsScrollPage: file ``Ui/Components/Page/TsScrollPage.cs`` . block .ts-scroll-page
- The scroll page: a page body that scrolls inside its host.
- options: -
- demo pages: Pages
- TsSheet: file ``Ui/Components/Surfaces/TsSheet.cs`` . block .ts-sheet
- The kit sheet: a dock form and a Peek/Half/Full stops form.
- options: Title; Line; Stacked; GrabberOff; Fit; Side; HeadOff; Stops: peek, half, full
- demo pages: Pages, Sheet, Templates
- TsShowFrame: file ``Ui/Components/Show/TsShowFrame.cs`` . block .ts-show-frame
- The App tab's "Show frame": camera corners round what is shown.
- options: Look; Looks: show, scan, target
- demo pages: Helpers, V12Page
- TsTopBar: file ``Ui/Components/Page/TsTopBar.cs`` . block .ts-topbar
- The Top bar (AT-65/136/204/214): every page head's one skeleton.
- options: -
- demo pages: Level4, Pages, Templates, V12Page
- TsVeil: file ``Ui/Components/Surfaces/TsVeil.cs`` . block .ts-veil
- The Veil: the mode's glass over what lies under a piece.
- options: Form; Forms: glass, scrim
- demo pages: -

# L2 data: card = `Apps/<Wall>/Data/card.json` (record WallConfigData node; owner Wall; scope Wall) > card_settings.navigation

- type `WallConfigData node` (Wall/Runtime/Data/WallConfigData.cs): fields wall_id, wall_name, immersal_map_id, langs, plane, standing, marker_shape, badge_shape, marker_outline_mode, outline_uniform_color_hex, marker_use_badge, badge_corner, badge_size_ratio, ring_size_ratio, icon_color_hex, icon_size_ratio, label_gap_ratio, label_font_size_ratio, label_font_key, outline_preview, demo_field, displacement_demo, dev_places_enabled, contour_spin_deg_per_s, category_styles, badge_categories, outline_levels, hierarchy_levels, time_markers, pois

# L2 data: place = `Apps/<Wall>/Data/places/<id>.json` (record WallConfigData place item; owner Wall; scope Wall) > media

- type `WallConfigData place item` (Wall/Runtime/Data/WallConfigData.cs): fields wall_id, wall_name, immersal_map_id, langs, plane, standing, marker_shape, badge_shape, marker_outline_mode, outline_uniform_color_hex, marker_use_badge, badge_corner, badge_size_ratio, ring_size_ratio, icon_color_hex, icon_size_ratio, label_gap_ratio, label_font_size_ratio, label_font_key, outline_preview, demo_field, displacement_demo, dev_places_enabled, contour_spin_deg_per_s, category_styles, badge_categories, outline_levels, hierarchy_levels, time_markers, pois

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

# L2 editor: 2.1 Categories [decided] -- the category table: words, colour, symbol
unity: Marker > Category Symbols (MarkerDesign.cs), DefaultCategoryStyles

- Each category [list, decided] data `D.wall.cats` -- Its label (every language), colour and symbol pick; its use count includes...
- Each category's keywords [row, decided] data `D.wall.cats` -- The search's extra words for a category.

# L2 editor: 3.3.4 Media [decided] -- this place's media, each a link to the block that shows it, each file with its...
unity: MediaRecordRows (3.3.4 view, Media/Editor) . PlaceMediaSource (Media/Runtime/Sets)

- The place's media [view, decided] -- The place's set: each record by its name and kind, a link...
- Make this order the place's own [action, decided] -- Writes the set shown now as the place's own list (one Undo...
- Media blocks on the card [row, decided] data `D.poi.media.blocks` -- The media blocks the card adds for this set: Auto (the Best...
- + Make media [action, decided] -- The flow in one foldout: kind, source and generator (Code look ....
- Add . Move up [row, later] -- Move a component up to the wall when a second place uses...

# L2 editor: 4.1 Card [decided] -- how the sheet opens and looks, the next card's peek, the mini player
unity: Card Container; Navigation > Shape > Layout

- Sheet [row, decided] data `D.card.cardCfg` -- Enable, opens at, half max, full, tap outside, the phone's Back.
- Card layout [row, decided] data `D.card.cardCfg` -- Scroll . Accordion, Open one at a time, swipe strips.
- Next card peek [row, decided] data `D.card.cardCfg` -- At Peek a chip names the next place in the wall's order;...
- Mini player > Controls while the guide talks [row, decided] data `D.guide.miniCtl` -- Row 1 of the Mini while the guide talks, minimised or on...
- Mini player > The guide's button with no tour [row, decided] data `D.guide.ask.mini_cta` -- While the card stands minimised (the Mini only, or the tablet and...
- Look [row, decided] data `D.card.cardCfg` -- The sheet picks.
- Sound [group, decided] -- The cue each card event plays (one pick each from 1.4's cues,...
  - The card opens [cue, decided] data `D.card.sound.open` -- The cue this card event plays, or None.
  - A tap on a block [cue, decided] data `D.card.sound.tap` -- The cue this card event plays, or None.
  - A jump to a section [cue, decided] data `D.card.sound.jump` -- The cue this card event plays, or None.
  - A slider or a swipe [cue, decided] data `D.card.sound.slide` -- The cue this card event plays, or None.
  - Show me where it is [cue, decided] data `D.card.sound.locate` -- The cue this card event plays, or None.

# L2 editor: 4.2 Sections [decided] -- the card's chapters, one per Navigation Bar item
unity: Sections; Navigation > Bar Groups, Block Order, Families

- All sections [row, decided] data `D.card.secCfg` -- Open or cards, glass light, rim light, block order, families and group...
- The section style [row, decided] data `D.card.secCfg` -- Start and divider (picks of 4.4's card effects), motion (a pick of...
- Each section [list, decided] data `D.card.sections` -- Name (every language), icon, colour, start, its tags and On the bar,...
- Next Up [row, decided] data `D.card.secCfg` -- The next section's link.

# L2 editor: 4.3 Blocks [decided] -- the element looks, the block layouts, each block kind and the guide's entries on a card
unity: Block Library (DetailCard.cs); BlockKindDefinition

- Element looks [list, decided] data `D.blocks.styles` -- Title, eyebrow, heading, lede, paragraph, callout, pull quote, list, map, timeline, swatch...
- Block layouts [list, decided] data `D.blocks.patterns` -- Linked: a layout owns its rows' styles; a place only fills its...
- Each block kind [list, decided] data `D.card.blockDefs` -- Offered, default variant, its options and declared properties, default words (Aa), its...
- Animate > Filter [row, decided] data `pois[].card.blocks[].fields.filter` -- How the visitor narrows the place's animations: by group, with chips, or...
- Animate > View [row, decided] data `pois[].card.blocks[].fields.view` -- The place's animations as a list or a grid. Empty: as the...
- In the world [row, decided] data `D.card.blockDefs` -- Each kind's default stage and the allowed ones (Inline: Out of the...
- Dock height by family [row, decided] data `D.card.dock.height_cm` -- How high the dock opens for each kind of block, in centimetres...
- Quick Facts > Its life line [row, decided] data `D.card.blockDefs` -- Shown . Hidden.
- Today Map > Show it on the wall [row, decided] data `D.card.blockDefs` -- On . Off; the map reads its place's name and spot from...
- Related > Points from [row, decided] data `D.card.blockDefs` -- Linked (the place's Linked places) . Nearest.
- Learn more [row, decided] data `D.card.blockDefs` -- The kind `learn_more` (family Visit): Look (Rows . Chips) and its Label;...
- Was this useful? [row, decided] data `D.card.blockDefs` -- The kind `feedback`: thumbs or stars under a block.
- The guide on a card [group, decided] -- The guide's panel on a place's card, right after the hero: its...
  - The guide's panel [row, decided] data `D.guide.ask.card_panel` -- Where the panel stands on the card: Over the hero's foot (the...
  - Its look [row, decided] data `D.guide.ask.look` -- Lit (the default: the App tab's Panel in its CTA state, the...
  - Questions shown [row, decided] data `D.guide.ask.questions_shown` -- How many suggested questions the panel shows (0-3, 3 by default): the...
  - Or ask field [row, decided] data `D.guide.ask.field` -- Shown (the default): the ask bar under the questions, its words and...
- Place in AR's default distance and height [row, later] -- A model's real size is its component's; a showing's scale its Media...

# L2 editor: 4.6 Card Controls [decided] -- the parts around the content: bar, top bar, page chrome
unity: Navigation Bar, Card Components; Card Texts dissolves into each part's Aa

- Navigation bar . Section pager . Open Row . Expand Row [row, decided] data `D.card.ctl` -- Expand Row shows 4.1's Open one at a time. The bar's look...
- Navigation bar . Bar Actions [itemList, decided] data `D.card.ctl` -- The bar's items before its groups: an item list of the app's...
- The Guide button on a Half card [row, decided] data `D.guide.ask.half_button` -- Floating (the default): the guide's Avatar button at the card's bottom left...
- Glossary popup . Term page . Contents sheet [row, decided] data `D.card.ctl` -- Their words and look (a term's content is 8.2's).
- Placed model chip . jump motion . Page foot . section opener . block frame [row, decided] data `D.card.ctl` -- One part each.
- Loading and states [row, decided] data `D.card.states` -- The soon state and its page text, the mascot and AR scan...
- Hints [view, decided] data `D.card.hints` -- The guidance as the card shows it (a view).
- Picture viewer . Video player [row, decided] data `D.card.ctl` -- Their words and Shown (their look values are 5.2's).
- Sticky action [row, later] data `D.card.ctl` -- The one action that stays at the card's foot (a pick from...

# L2 editor: 5.1 All media [decided] -- every record, the one home of each, with its audits
unity: MediaRecord (Media/Runtime/Data) . rows MediaRecordRows (Media/Editor) . Details = RegionDrawer (PoiEditor/Editor/Places, U-DC16) . Depicts = TimeTagPicker (WallTime/Editor)

(no row named "Highlight *, 1.2.9 > Gallery. Saem 3.3.6 "A media block's media", "Before and After": all rows shown)
- Each record [list, decided] data `D.media` -- The rights of each record: Source, licence, AI record (derived), evidence and...
- The records [group, decided] -- Each record, collapsed to its name: its words, its date, its place...
  - Name [row, decided] data `D.media[].name` -- The author's name for it, read in the Editor only (the visitor...
  - Screen reader text [row, decided] data `D.media[].alt` -- What a screen reader says for it, in each language.
  - Caption [row, decided] data `D.media[].caption` -- Its caption, in each language and depth.
  - Credit [row, decided] data `D.media[].credit` -- Who made it and whose it is, in each language; the short...
  - Depicts [row, decided] data `D.media[].depicts` -- When the media shows: a stop of the wall's time, a year...
  - Focus point [row, decided] data `D.media[].focus` -- The point every crop keeps (tiles, covers), 0 to 1 across and...
  - Highlight [row, decided] data `D.media[].highlight` -- A starred picture joins the card's Best of after the wow kinds...
  - Now (then & now) [row, decided] data `D.media[].then_now.now` -- Makes this picture a then & now: its now is another picture...
  - In the world [row, decided] data `D.media[].world` -- How it shows on the wall: Fit (on its place, aligned), Float...
  - Its place on the wall [row, decided] data `D.media[].world.w . world.match` -- The place on the wall this item fits, by name, and how...
  - Best seen from [row, decided] data `D.media[].world.stand_m` -- How far from the wall the visitor sees this piece best. Empty...
  - Size in the world [row, decided] data `D.media[].world.width_cm` -- Its real width in the world when it floats (the height comes...
  - Frame in the world [row, decided] data `D.media[].world.frame` -- Whether it shows the frame round it in the world, to tell...
  - Where it was taken [row, decided] data `D.media[].spot` -- Where it was taken or where the view stands: a place on...
  - Transcript [row, decided] data `D.media[].transcript` -- The timed words of a video or a sound (a .vtt file):...
  - Length [row, decided] data `D.media[].length` -- Its length in seconds, for 0:55 on its tile and its title...
  - Image of the audio [row, decided] data `D.media[].audio_picture` -- What a sound shows while it plays: the playing effect, a picture,...
  - Preview [row, decided] data `D.media[].preview` -- Its cover picture and the stretch its moving preview plays in lists...
  - Points & links [row, decided] data `D.media[].regions . panorama.points . model.points` -- Every point of this media and what each opens: drag a box...
  - 3D model [group, decided] -- What makes this media one 3D model: where it looks first, its...
    - Entry view [row, decided] data `D.media[].model.entry_view` -- Where the model looks when it opens and what a double tap...
    - Real size [row, decided] data `D.media[].model.size_m` -- Its size in metres on its largest side, so it can stand...
    - Stands [row, decided] data `D.media[].model.stands` -- How the model itself stands: on the ground, on a wall or...
    - Parts [row, decided] data `D.media[].model.parts` -- The model's parts, however many (a palace's towers, a square's buildings, a...
    - Tour [row, decided] data `D.media[].model.tour` -- The stops of a walk through the model, in order: a part...
  - 360 view [group, decided] -- What makes this media one 360 view: its name, the group of...
    - Name [row, decided] data `D.media[].panorama.name` -- What this view is called, for the visitor (The tiled room, From...
    - Group [row, decided] data `D.media[].panorama.group` -- A free label that groups views: Upper floor, North side. Empty: no...
    - Order [row, decided] data `D.media[].panorama.order` -- Where this view comes in its group (1 first). Views with the...
    - Entry view [row, decided] data `D.media[].panorama.entry_view` -- Where the 360 looks when it opens and what a double tap...
    - North [row, decided] data `D.media[].panorama.north` -- Degrees from the wall's north to the middle of the picture; the...
  - Animation [group, decided] -- 
    - New look... [action, decided] -- Makes a new look in this wall's Wall Life library from the...
- Its role [row, decided] data `D.media[].role` -- Including A story's panel (labelled "Drawn for you by the app ....
- Review queue [row, decided] data `D.media[].review` -- Takes on the wall beside the code twin, check chips, Approve; the...
- Group by home . chips . search [row, later] -- Type, review, Unused, AI-made, licence.
- Bulk review and licence [row, later] -- Many records at once.

# L2 editor: 5.2 Media looks [decided] -- each media kind's named looks, In a card and On the wall
unity: EffectDefinition, EffectLibrary; MapLayerView; CarouselElement

(no row named 'Gallery layout", "Carousel': all rows shown)
- Looks by kind [list, decided] data `D.effects.looks` -- Wall effects (the Wall Life looks, portals, art styles), a model's look...
- Time of day looks [group, decided] -- Dawn, Dusk, Night, each in place: Grade (Lighter . Darker), Its tint...
  - Grade [row, decided] data `D.effects.looks.*.o.grade.blend` -- Whether the look lightens or darkens the wall.
  - Strength [row, decided] data `D.effects.looks.*.o.grade.k` -- How strongly the grade tints the wall.
  - Window glow [row, decided] data `D.effects.looks.*.o.glows` -- How much the windows glow.
  - Mist [row, decided] data `D.effects.looks.*.o.mist` -- How much mist lies on the river (Dawn only).
- Map layer looks [group, decided] -- Today's streets, today's shore, the spots, the city 3D, the grid, An...
  - Line width [row, decided] data `D.effects.looks.*.o.width_pt` -- The map line's width.
  - Dark casing [row, decided] data `D.effects.looks.*.o.casing_pt` -- A dark edge under the line.
  - Glow [row, decided] data `D.effects.looks.*.o.glow_pt` -- The glow around the line.
  - Water band [row, decided] data `D.effects.looks.*.o.band_pt` -- A band along the shore.
  - Spot ring [row, decided] data `D.effects.looks.*.o.ring_pt` -- A ring around each spot.
  - Dims the painting [row, decided] data `D.effects.looks.*.o.dim` -- How much the painting dims under the map.
  - Names at most [row, decided] data `D.effects.looks.*.o.labels` -- The most names shown.
  - Reveal [row, decided] data `D.effects.looks.*.o.reveal_s` -- How long the layer takes to appear.
  - Leaders to the spot [row, decided] data `D.effects.looks.*.o.leaders` -- A dashed line from each spot to its place.
- Chalk lines [group, decided] -- Off . On inside a look; Playful's map uses pick the chalk...
  - Chalk lines [row, decided] data `D.effects.looks.*.o.chalk` -- Whether the look draws chalk lines.
- The presentation [group, decided] -- Shown controls, defaults, the viewer's and player's options, captions on, the counter...
  - Picture tap [row, decided] data `D.blocks.styles.picture.*.o.pictap` -- What a tap on a picture does.
  - Pair tap [row, decided] data `D.blocks.styles.picture_pair.*.o.pptap` -- What a tap on a pair picture does.
  - Video tap [row, decided] data `D.blocks.styles.video.*.o.vtap` -- How a video plays when tapped.
  - Speed button [row, decided] data `D.blocks.styles.audio.*.o.speed` -- The speeds the visitor steps through.
  - Captions [row, decided] data `D.blocks.styles.audio.*.o.acap` -- Whether captions start on.
- Interactive elements [group, decided] -- Their looks.
  - Player look [row, decided] data `D.blocks.styles.audio.*.o.alook` -- A full player bar or a small chip.
  - Callout tap [row, decided] data `D.blocks.styles.callout.*.o.calltap` -- Whether a tap flips the callout.
- The video player's options [row, later] -- Its look values.
- The wall reveal's looks . the sound of the place's look [row, later] -- Two look families.
- Each media kind's default look pick [row, later] -- In a card and On the wall: design cells (Style . Mode).
- Wall Life parts . the seven kinds [list, decided] data `D.effects.lifeKinds` -- Wall Life's seven kinds as records (Repaint, Flat animation, Hinged piece, Agent...

# L2 settings: captions_start


# L2 settings: media.place

- keys.md 5 Media (remembered on their screen) [Media]:
  | id | kind | options | default | scope | store | Editor | reader | old names | in Settings |
  | media.place | choice | wall . screen | screen | visitor | R | app.design-system.media-kit | MediaItemPage, MediaGalleryPage | -- | no |

# L2 settings: media.speed

- keys.md 5 Media (remembered on their screen) [Media]:
  | id | kind | options | default | scope | store | Editor | reader | old names | in Settings |
  | media.speed | float | 0.5 . 0.75 . 1 . 1.25 . 1.5 . 2 | 1 | visitor | R | app.design-system.media-kit...

# L2 settings: sound.captions

- keys.md 4 Sound and motion [Services]:
  | id | kind | options | default | scope | store | Editor | reader | old names | in Settings |
  | sound.captions | bool | -- | on | visitor | R | app.design-system.media-kit | VideoPiece, Guide | -- | yes |

# L2 design: kit parts the Paths files use (100, most used first; reuse them, never copy)

- TsIcons, TsText, TsIconButton, TsDivider, TsButton, TsNavBar, TsIcon, TsSurface, TsPanel, TsLight, TsChevron, TsChip, TsListRow, TsPanelBar, TsProgress, TsAvatarButton, TsTap, TsField, TsTimeline, TsStatusDot, TsNotice, TsSegmented, TsChoice, TsScreen (+76 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- TsIcons: file ``Ui/Components/Icons/TsIcons.cs`` . block -
- The kit's icons by function: drawing, family, state pair, frames, mood.
- options: -
- demo pages: Gestures, Icons, ItemPage, Level4, Levels
- TsText: file ``Ui/Components/Type/TsText.cs`` . block .ts-type
- A line of words in one type role, on its size token.
- options: Caps; Gold; Quiet; Lead; Paragraph; Below; Words; Role; Size; Weight; UnityBox; Italic; Ellipsis; Align; On; LeadRule; WallDot; Roles: display-xl, display, title, heading, body, open, label, lead, lede, quote, chip, ...
- demo pages: Celebrations, Effects, Gestures, Helpers, Icons
- TsIconButton: file ``Ui/Components/Buttons/TsIconButton.cs`` . block .ts-ibtn
- The Icon button: the kit's disc in a 48 pt target.
- options: Icon; Kind; Size; Context; OverMedia; Label; Named; Kinds: glass, solid, main, plain; Sizes: s, m, l; Contexts: chrome, field, head; Faces: balloon
- demo pages: Gestures, Icons, ItemPage, Level4, Levels
- TsDivider: file ``Ui/Components/Lists/TsDivider.cs`` . block .ts-divider
- The Divider: the kit's one separator, five levels from plain to artistic.
- options: Form; Down; Fine; Strong; FormNames: Base line, Light line, Line with symbol, Tile line, Important line
- demo pages: Levels, Marks, Separators, V12Page
- TsButton: file ``Ui/Components/Buttons/TsButton.cs`` . block .ts-btn
- The Button: main, tonal, glass, outline, text, soft, positive or CTA.
- options: Words; Kind; Size; Icon; Full; Hug; Kinds: main, tonal, glass, outline, outline-bold, text, positive, cta; Sizes: s, m
- demo pages: Icons, Levels, Marks, Pages, Templates
- TsNavBar: file ``Ui/Components/Nav/TsNavBar.cs`` . block .ts-navbar
- The Navigation bar: one painted bar of items, one chosen.
- options: -
- demo pages: Level4, Pages, Templates, V11Page, V12Page
- TsIcon: file ``Ui/Components/Icons/TsIcon.cs`` . block -
- One UI line icon, drawn with Painter2D at the look's icon stroke.
- options: Function; Bold; Filled
- demo pages: Icons, Level4, Marks, MediaControls, Pages
- TsSurface: file ``Ui/Components/Surfaces/TsSurface.cs`` . block .ts-surface
- TsSurface: the App tab's surfaces.
- options: Kinds: glass, solid, ink, well, stage, card, nested, bar, sheet, stack; Sizes: s, m, l; LevelSizes: s, m, l, round; Hues: about, stories, media, play, visit, guides, community, animate; Inks: about, stories, media, ...
- demo pages: Gestures, Levels, Pages, Separators, V11Page

# L2 test fixtures of Card, Media, AppShell, PoiEditor, TestKit, Guide: print harnesses and helpers (reuse them, never copy)

- CardBodyPrintsSceneTests (Card), CardTimelinePrintsSceneTests (Card), MediaBestOfPrintsTests (AppShell), MediaPagePrints (AppShell), MediaRecordsMovePrintsTests (Media), CardGalleryChecks (Card), GalleryFixtures (Media), LabAppShellFixture (AppShell), LabGuideFixture (Guide), MediaB1Options (AppShell), PreviewPixels (Card)
- CardBodyPrintsSceneTests.cs (Card/Tests/PlayMode) -- U-DC24 prints on the real LivingRoom scene: the painting's card body at Full against the LY2; members: Restore, Prints_K8CardBar, Prints_EveryBlockKind, Prints_Body_Phone_FourLooks, Prints_LifeDotTap_Phone, Prints_Body_Formats, Prints_MediaPreview
- CardTimelinePrintsSceneTests.cs (Card/Tests/PlayMode) -- The card's Stories timeline blocks printed before and after TsTimeline (U-MD5b); members: Restore, Prints_StoriesTimeline
- MediaBestOfPrintsTests.cs (AppShell/Tests/PlayMode) -- Best of prints (Explicit): motion, wow and captions; members: Restore, Prints_ExploreAll_Today, Prints_PropMediaG4, Prints_BestOf_AndWow, Prints_BestOf_Tablet, Prints_FourHighlights, Prints_Motion, Prints_ReduceMotion
- MediaPagePrints.cs (AppShell/Tests/PlayMode) -- U-CL-PROP-MEDIA: prints a Media page in a look on a wall The look set as the; members: Look, Wall, Leave, Fit, Shot
- MediaRecordsMovePrintsTests.cs (Media/Tests/PlayMode) -- Prints of the record move: galleries and moved items, before and after; members: Restore, Prints_GalleriesAndItems
- CardGalleryChecks.cs (Card/Tests/PlayMode) -- The generic Phase A checks of ONE block entry on the gallery card (_3.1 section 7,; members: OnePixel, Render, PixelAt, PixelExactlyAt, ScreenPixel, ShowEntry, SettledBlock, AssertBlockEntry
- GalleryFixtures.cs (Media/Tests/EditMode) -- The gallery tests' shared set and time (U-MD4a): a Years axis (1700 . 1755 . 1900; members: Time, Eras, Set, Stop, Moment
- LabAppShellFixture.cs (AppShell/Tests/EditMode) -- GENERATED by _compile_check/export_lab_appshell.js from the committed Lab (2026-12-03): do not edit; members: readonly

- Total 88162 bytes (budget 28918: one section 22000, each more 2500, + the rules block): WARNING over budget by 59244, nothing cut; biggest cards: app-tab rules 14221, ed:5.1 4993, kit 4944
