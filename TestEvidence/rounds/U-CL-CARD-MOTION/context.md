# Context: U-CL-CARD-MOTION (generated: `python tools/ctx.py --round U-CL-CARD-MOTION`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/AppShell/Runtime/Router": "2e988467bbba", "card:code:TileStories/Assets/Framework/Media/Runtime/Page": "aeb8205643ac", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Motion": "48ad87aff5f6", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Path": "a691a7bfe4cd", "card:kit parts": "55cf676fb0ae", "pack": "6100dd4e6706", "proj_guides/domains/app-tab/kit_use_audit.md#10": "da39a3ee5e6b", "proj_guides/domains/app-tab/kit_use_audit.md#12": "da39a3ee5e6b"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: proj_guides/domains/app-tab/kit_use_audit.md S10; proj_guides/domains/app-tab/kit_use_audit.md S12.
- Owners named: 1; names that resolve to nothing: 0.
- Bytes per card: L0 4599, rules 1771, L1 Card 4778, L1 Media 4402, L1 AppShell 3503, L1 PoiEditor 3748, code:Framework/Media/Runtime/Page 1292, code:Framework/AppShell/Runtime/Router 398, code:Framework/Services/Runtime/Ui/Path 489, code:Framework/Services/Runtime/Ui/Motion 418, kit parts 237, kit parts in Paths 2613, test fixtures 2085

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
- PoiEditor (253; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (630; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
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

# L1 Card (`Framework/Card`; asm Card L8 -> Media, Find, WallTime, Wall, Data, Services, Services.Ui, LookKit)

the card: sheet, blocks, elements, navigation, media viewers, audio, video, preview, AR placement

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Card/<folder>`)
- Dev/ (19) the card's dev code and galleries (TileStories.DevTools by .asmref): the card and nav harnesses, gallery definitions and media
- Dev/CardGallery/ (0) CardGalleryScene.unity: the Phase A card gallery (CardGalleryTests load it)
- Dev/CardNavGallery/ (0) CardNavGalleryScene.unity: the Phase A navigation gallery
- Dev/GalleryVideo/ (0) gallery_short.mp4 (12 s) and gallery_long.mp4 (95 s): 160x90, 10 fps, silent, written by CardGalleryVideoGenerator
- Editor/ (4) the card's Editor tools (TileStories.Editor by .asmref)
- Editor/Dev/ (2) generators of the gallery media: the gallery video and the .glb writer
- Runtime/ (235) assembly TileStories.Card (L8, namespace TileStories.Card)
- Runtime/ArPlacement/ (3) the card's AR placement owner: ONE model in the world at a time [sub: Screen]
- Runtime/Audio/ (3) the card clip length reader (a block's clip minutes); the audio owner lives in Media/Runtime/Playback [sub: Screen]
- Runtime/Blocks/ (61) the block system's infrastructure (registry, stack builder, bind context, field reader); one sub-folder per block family [sub: About, Animate, Ar, Community, Guides, Media, Meta, Navigation, Play, Stories, Visit]
- Runtime/Data/ (2) the card's config records (TileStories.Data by .asmref): CardConfigData and ElementOptions
- Runtime/Elements/ (28) the composed blocks' elements: UI Toolkit pieces that draw on ANY panel, their element views and Components.uss
- Runtime/Navigation/ (28) the card's ontology: the families and the nav model; Screen/ holds the bars and menus [sub: Screen]
- Runtime/OnWall/ (1) the card on the wall (WP-110 Tablet + Mini): World/ holds CardOnWallView, a client of the world container [sub: World]
- Runtime/Rules/ (70) pure card rules, one sub-folder per feature [sub: ArPlacement, Blocks, Elements, Navigation, Sheet, Show]
- Runtime/Sheet/ (32) the card's host on the wall and the sheet: tap-outside dismissal; Screen/ holds the sheet, host and chrome [sub: Screen]
- Runtime/Show/ (1) the card's show-target resolver (poi:, s:, b: addresses for the guide's shows). Not the show registry or player (Services/Runtime/Ui/Show, Guide/Runtime/Show)
- Runtime/State/ (2) the card's local state and the poll results seam
- Runtime/Time/ (1) the card's view of the wall's time: Screen/CardTimeChip (reads the wall's TimeState) [sub: Screen]
- Runtime/Video/ (1) the card video views (the video owner lives in Media/Runtime/Playback) [sub: Screen]
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Tests/ (172) the card's tests
- Tests/EditMode/ (97) EditMode (TileStories.Editor.Tests by .asmref): the block contract, elements, navigation, the card's rules and words
- Tests/Live/ (7) TileStories.Editor.Tests.Live: the EditMode fixtures that ENTER Play Mode (10-45 s each); PlayModeEntryRuleTests keeps them here and only them
- Tests/PlayMode/ (68) PlayMode (TileStories.Tests.Runtime by .asmref): the card scene, the Phase A gallery, media, navigation, preview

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
- PageView, PathLineView, PathListView, PathPage, TsAnimatedIcon, TsAvatarButton, TsBadge, TsButton, TsChevron, TsChip, TsCompare, TsDemoHand, TsDivider, TsHalo, TsIcon, TsIconButton, TsIcons, TsLight, TsListRow, TsMaterial, TsMediaTile, TsMini, TsNavBar, TsOpenRow, TsPressable, TsProgress, TsReadAlong, TsScroll, TsSheet, TsShowFrame, TsStatusDot, TsSurface, TsTap, TsText, TsTimeline, TsTopBar

# L1 Media (`Framework/Media`; asm Media L7 -> WallTime, Wall, Data, Services, Services.Ui, LookKit)

the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's and the wall's sets, the one playback, the media kit, the gallery and item pages. Kit parts it shows are the App tab's (Services/Runtime/Ui), never Media's own; the visitor's remembered choices belong to the settings registry (U-SETTINGS)

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Media/<folder>`)
- Dev/ (0) Media's dev-only pages (TileStories.DevTools by .asmref); never in a build. Kit demo pages go in Services/Dev/ComponentGallery
- Editor/ (8) Media's Editor rows and checks (TileStories.Editor by .asmref): the media kit, records, points, 3D and 360 rows, the Live Play Mode applier. Not runtime code; the rows' tree is EditorIndex.json
- Runtime/ (101) assembly TileStories.Media (L7): runtime code by feature folder. Editor rows go in Media/Editor, tests in Media/Tests, dev pages in Media/Dev, UI parts in the App tab kit
- Runtime/Data/ (4) the media records and documents (TileStories.Data by .asmref): MediaRecord and its parts, PlaceMediaSet, the media kit document and defaults. Plain data only: no rules, no Unity objects
- Runtime/Page/ (17) Media's pages (the gallery, the item page, its panel and the timeline view): binders that put kit parts and data on a page. No look values, no own UI parts (kit first), no pure rules (Rules/) [sub: Pieces]
- Runtime/Playback/ (9) the one playback: the loop over PlaybackRule and the card's audio and video owners and outputs. A view never owns an AudioSource or VideoPlayer; the Mini's look is the kit's
- Runtime/Preview/ (8) the 3D and 360 preview owner the card and the item page read: one slot per block, the stage camera and lights. Not the item page's pieces (Page/Pieces)
- Runtime/Rules/ (52) Media's pure rules (no Unity objects, EditMode-testable): playback, frames, commands, points, gallery, timeline, kit. Not views (Page/) nor state (Service/) [sub: Preview]
- Runtime/Service/ (5) the media session: MediaService (records, kit, sets, the page stack, playback), its state and the item set. Not pages (Page/) nor pure rules (Rules/)
- Runtime/Sets/ (4) the media sources: a place's (explicit ids or the card's files) and the wall's (media-kit set). Not the records (Data/) nor the gallery's order (Rules/)
- Runtime/Show/ (1) Media's show-target resolver (m:, d:, p: addresses). Not the registry (Services/Runtime/Ui/Show)
- Runtime/Words/ (0) Media's interface words (Media.words.json, md_* keys), written by the words importer. Never words inside code or the place's own texts
- Tests/ (68) Media's tests (the test assemblies by .asmref). Shared fixtures go in TestKit
- Tests/EditMode/ (67) Media's EditMode tests: rules, records, kit files and a place's set as data (TileStories.Editor.Tests by .asmref). Scene and page tests go in PlayMode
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
- Tests/ (71) the composition root's tests
- Tests/EditMode/ (28) EditMode (TileStories.Editor.Tests by .asmref): StaticState's resets
- Tests/PlayMode/ (43) PlayMode (TileStories.Tests by .asmref): the screens host and Start on the real scene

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

# L2 code: Framework/Media/Runtime/Page/ (17 .cs; TileStories.Media)
Media's pages (the gallery, the item page, its panel and the timeline view): binders that put kit parts and data on a page. No look values, no own UI parts (kit first), no pure rules (Rules/)

- GalleryFilterBar.cs -- The gallery's one filter panel's body (md-22, MD-481).
- ItemPlayback.cs -- One item page's way to its sound: the card's audio or video...
- MediaGallery.uss -- Media's gallery page room: its line, grid, Timeline and strip.
- MediaGalleryPage.cs -- Media's gallery page: the place's media as one filterable grid.
- MediaItemPage.cs -- The Media item page (md-09, MD-475..489), one per open item.
- MediaItemPanel.cs -- The Media item page's panel words, put in the kit's item panel.
- MediaTileMotion.cs -- A Best of tile's motion: video loop or 3D/360 ring.
- MediaTileView.cs -- Media's binder of the kit's media tile for one record.
- MediaTimelineView.cs -- The gallery's Timeline view: the grid by the wall's periods.
- Pieces/ (8) what stands on the item page's stage, one class per item kind (picture, video, audio, 3D, 360, then and now, animation). Not the frame (the kit's TsMediaFrame) nor playback (Playback/)
- TimeRows.cs -- The time kinds' rows (md-03, 04): KindCommandsRule's ids as keys.

# L2 code: Framework/AppShell/Runtime/Router/ (2 .cs; TileStories.AppShell)
the app router, the screens host document and its sheet

- AppRouter.cs -- The app's one router: screens, sheet stops, overlays and path changes.
- AppScreens.uss -- The app's screens' document: its root, its layers and the ground.
- AppScreensHost.cs -- The screens host: the router's views; Back asks inner steps first.

# L2 code: Framework/Services/Runtime/Ui/Path/ (3 .cs; TileStories.Services.Ui)
the app's path: the line under a page's title, the list Your path history, the long press, their USS

- LongPress.cs -- A long press on a button: held Seconds, `held` runs.
- Path.uss -- The app's path: its line under a page title and "Path history".
- PathLineView.cs -- The app's path line under a page title, from the router's crumb.
- PathListView.cs -- "Path history": the path's pages in a glass panel.

# L2 code: Framework/Services/Runtime/Ui/Motion/ (3 .cs; TileStories.Services.Ui)
the shared enter and exit presets on the motion tokens (design system kit)

- EnterExitPreset.cs -- One shared enter or exit preset (M2 step 0 #5, decision 4;...
- EnterExitPresetRule.cs -- The shared enter and exit presets and how each plays now (M2...
- UiMotion.cs -- The motion gate every part asks, and the enter and exit presets.

# L2 design: the pack's kit parts (kit.md rows)

- TsScroll: file ``Ui/Components/Page/TsScroll.cs`` . block .ts-scroll
- The page scroller: no bars; glides, pages, reveals, drags.
- options: FillPage; Centre
- demo pages: Level4, Sheet

# L2 design: kit parts the Paths files use (99, most used first; reuse them, never copy)

- TsIcons, TsText, TsIconButton, TsDivider, TsNavBar, TsTopBar, TsButton, TsIcon, TsChevron, TsSurface, TsSheet, TsListRow, TsLight, TsChip, TsPanel, TsTimeline, TsPanelBar, TsField, TsItemPage, TsProgress, TsTap, TsScreen, SubRowView, TsVolume (+75 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- TsIcons: file ``Ui/Components/Icons/TsIcons.cs`` . block -
- The kit's icons by function: drawing, family, state pair, frames, mood.
- options: -
- demo pages: Icons, ItemPage, Level4, Pages, Sheet
- TsText: file ``Ui/Components/Type/TsText.cs`` . block .ts-type
- A line of words in one type role, on its size token.
- options: Caps; Gold; Quiet; Lead; Words; Role; Weight; UnityBox; Italic; Ellipsis; Align; On; LeadRule; WallDot; Roles: display-xl, display, title, heading, body, open, label, lead, chip, caption, small, tab, eyebrow, stat, ...
- demo pages: Celebrations, Effects, Helpers, Icons, ItemPage
- TsIconButton: file ``Ui/Components/Buttons/TsIconButton.cs`` . block .ts-ibtn
- The Icon button: the kit's disc in a 48 pt target.
- options: Icon; Kind; Size; Context; OverMedia; Label; Named; Kinds: glass, solid, main, plain; Sizes: s, m, l; Contexts: chrome, field, head; Faces: balloon
- demo pages: Icons, ItemPage, Level4, Levels, Marks
- TsDivider: file ``Ui/Components/Lists/TsDivider.cs`` . block .ts-divider
- The Divider: the kit's one separator, five levels from plain to artistic.
- options: Form; Down; Fine; FormNames: Base line, Light line, Line with symbol, Tile line, Important line
- demo pages: Levels, Separators, V12Page
- TsNavBar: file ``Ui/Components/Nav/TsNavBar.cs`` . block .ts-navbar
- The Navigation bar: one painted bar of items, one chosen.
- options: -
- demo pages: Level4, Pages, Templates, V11Page, V12Page
- TsTopBar: file ``Ui/Components/Page/TsTopBar.cs`` . block .ts-topbar
- The Top bar (AT-65/136/204/214): every page head's one skeleton.
- options: -
- demo pages: Level4, Pages, Templates, V12Page
- TsButton: file ``Ui/Components/Buttons/TsButton.cs`` . block .ts-btn
- The Button: main, tonal, glass, outline, text, soft, positive or CTA.
- options: Words; Kind; Size; Icon; Full; Kinds: main, tonal, glass, outline, outline-bold, text, positive, cta; Sizes: s, m
- demo pages: Icons, Levels, Pages, Templates, V11Page
- TsIcon: file ``Ui/Components/Icons/TsIcon.cs`` . block -
- One UI line icon, drawn with Painter2D at the look's icon stroke.
- options: Function; Bold; Filled
- demo pages: Icons, Level4, MediaControls, Pages, Sheet

# L2 test fixtures of Card, Media, AppShell, PoiEditor: print harnesses and helpers (reuse them, never copy)

- CardBodyPrintsSceneTests (Card), CardTimelinePrintsSceneTests (Card), MediaBestOfPrintsTests (AppShell), MediaPagePrints (AppShell), CardGalleryChecks (Card), GalleryFixtures (Media), LabAppShellFixture (AppShell), MediaB1Options (AppShell), PreviewPixels (Card)
- CardBodyPrintsSceneTests.cs (Card/Tests/PlayMode) -- U-DC24 prints on the real LivingRoom scene: the painting's card body at Full against the LY2; members: Restore, Prints_K8CardBar, Prints_EveryBlockKind, Prints_Body_Phone_FourLooks, Prints_LifeDotTap_Phone, Prints_Body_Formats
- CardTimelinePrintsSceneTests.cs (Card/Tests/PlayMode) -- The card's Stories timeline blocks printed before and after TsTimeline (U-MD5b); members: Restore, Prints_StoriesTimeline
- MediaBestOfPrintsTests.cs (AppShell/Tests/PlayMode) -- Best of prints (Explicit): motion, wow and captions; members: Restore, Prints_ExploreAll_Today, Prints_PropMediaG4, Prints_BestOf_AndWow, Prints_BestOf_Tablet, Prints_FourHighlights, Prints_Motion, Prints_ReduceMotion
- MediaPagePrints.cs (AppShell/Tests/PlayMode) -- U-CL-PROP-MEDIA: prints a Media page in a look on a wall The look set as the; members: Look, Wall, Leave, Fit, Shot
- CardGalleryChecks.cs (Card/Tests/PlayMode) -- The generic Phase A checks of ONE block entry on the gallery card (_3.1 section 7,; members: OnePixel, Render, PixelAt, PixelExactlyAt, ScreenPixel, ShowEntry, SettledBlock, AssertBlockEntry
- GalleryFixtures.cs (Media/Tests/EditMode) -- The gallery tests' shared set and time (U-MD4a): a Years axis (1700 . 1755 . 1900; members: Time, Eras, Set, Stop, Moment
- LabAppShellFixture.cs (AppShell/Tests/EditMode) -- GENERATED by _compile_check/export_lab_appshell.js from the committed Lab (2026-12-03): do not edit; members: readonly
- MediaB1Options.cs (AppShell/Tests/PlayMode) -- U-MD-B1 option sheets, test-only: (a) item block a1 bare commands + sunk item tier, a2 +; members: Block, PartColour, Fade, Colour, PhotoEffect, ModelEffect, Category, Palette8

- Total 31727 bytes (budget 26271: one section 22000, each more 2500, + the rules block): WARNING over budget by 5456, nothing cut; biggest cards: L1 Card 4778, L0 4599, L1 Media 4402
