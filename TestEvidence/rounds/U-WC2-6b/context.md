# Context: U-WC2-6b (generated: `python tools/ctx.py --round U-WC2-6b`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/TestKit/EditMode/Guards": "474509bf7a44", "card:code:TileStories/Assets/Framework/Wall/Runtime/Panel/World": "2b20e7dc6b12", "card:code:TileStories/Assets/Framework/Wall/Tests/EditMode": "88c769aef5e3", "card:data:app.world": "d28bf2547335", "card:kit parts": "a75e3eb2e931", "pack": "b060c58c88c3", "proj_guides/domains/world-container/_world-container.md#19": "74a4ff59ed07", "proj_guides/domains/world-container/_world-container.md#20": "e27875bc05b9"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: proj_guides/domains/world-container/_world-container.md S19; proj_guides/domains/world-container/_world-container.md S20.
- Owners named: 7; names that resolve to nothing: 0.
- Bytes per card: L0 4599, rules 1771, L1 Wall 6485, L1 Media 4402, L1 AppShell 3503, L1 PoiEditor 3748, L1 TestKit 1799, kit 4453, app-tab rules 13411, code:Framework/TestKit/EditMode/Guards 3875, code:Framework/Wall/Runtime/Panel/World 546, code:Framework/Wall/Tests/EditMode 348, kit parts 523, data:app.world 1039, kit parts in Paths 2622, test fixtures 2167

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
- Media (180; Media L7) the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's...
- PoiEditor (254; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (619; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (85; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
- Wall (365; Wall L4) the painted wall in AR: config, session, tracking, markers, selection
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
- L5 page skeletons 5 . L4 components 53 . L3 elements 18 . L2 lines and type 10 . L1 surfaces 15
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

# L1 Wall (`Framework/Wall`; asm Wall L4 -> Data, Services, Services.Ui, Immersal.Core)

the painted wall in AR: config, session, tracking, markers, selection

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Wall/<folder>`)
- Dev/ (23) the wall's dev code and galleries (TileStories.DevTools by .asmref): the demo stages and preview grids (WallDemoHost), marker, cluster and orientation harnesses and scenes
- Dev/ClusterGallery/ (0) ClusterGalleryScene.unity: the Phase A cluster gallery
- Dev/MarkerGallery/ (0) MarkerGalleryScene.unity: the Phase A marker gallery, its backdrop and a reference screenshot [sub: Backdrops, Screenshots]
- Dev/OrientationGallery/ (0) OrientationGalleryScene.unity: the Phase A orientation gallery
- Editor/ (16) the wall's Editor tools (TileStories.Editor by .asmref): the cluster prefab wiring
- Runtime/ (175) assembly TileStories.Wall (L4, namespace TileStories.Wall)
- Runtime/Data/ (20) assembly TileStories.Data (L3, namespace TileStories.Data): the wall's config records, WallConfigData (the root) and the marker system's enums and flags; Find's and the card's Data/ join it by .asmref
- Runtime/FlatWall/ (1) the flat wall without AR (a phone without AR): its view [sub: World]
- Runtime/Lines/ (1) the wall's drawn lines: one line from a panel to its place (WorldLineView) [sub: World]
- Runtime/Markers/ (21) the marker pipeline: LODController and MarkerVisualSettings; World/ holds the uGUI marker views [sub: World]
- Runtime/OnTap/ (2) On tap: the float a tap on a place's marker opens on the wall. Not the card (Card) nor the Sub-row part (the kit's SubRowView) [sub: World]
- Runtime/Panel/ (20) the wall panel: any content put on the wall beside a place (world container) [sub: World]
- Runtime/Records/ (11) the Wall kit's plain records the rules read and answer (On tap, AR session, faces, sections, Wall Life); RulePurityTests scans them
- Runtime/Rules/ (72) pure: positions, palettes, hierarchy, orientation, overlap and displacement, visuals, clusters, selection alpha, status ramps, taxonomy names, the wall languages record read (WallLanguageRule) [sub: Copy, Faces, Geometry, OnTap, Sections, Session, Units, WallLife, World]
- Runtime/Selection/ (2) the tap selection: the event bus, the highlight controller
- Runtime/Session/ (7) WallSession (loads, localises and spawns a wall, raises its lifecycle events), its dev hook and its config loader [sub: Screen]
- Runtime/Show/ (1) the wall's show-target resolver (w: a place's marker). Not the registry (Services/Runtime/Ui/Show) nor the player (Guide/Runtime/Show)
- Runtime/Tracking/ (7) localisation (IWallTracker, Immersal, the Editor's mock tracker), the AR wall surface
- Runtime/WallData/ (7) the wall's data files in memory (`_6.3_M1_Data_Kit` steps 1-2): pure
- Runtime/WallLife/ (2) Wall Life: the effect director (EffectDirector) and its player over the rules
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Tests/ (151) the wall's tests
- Tests/EditMode/ (98) EditMode (TileStories.Editor.Tests by .asmref): config, markers, LOD, displacement, the LivingRoom scene wiring
- Tests/PlayMode/ (53) PlayMode (TileStories.Tests.Runtime by .asmref): real markers, LOD, displacement, clusters, selection, tracking

## editor nodes it owns (`ed:<number>`)
- 1.2.8 In the world (34 rows, decided): every piece placed on the wall: the general rules, the classes, guiding to its...
- 2.1 Categories (1 rows, decided): the category table: words, colour, symbol
- 2.2 Hierarchy Levels (1 rows, decided): what shows at each level of the wall, and the looks each level picks
- 2.3 Labels and tags (4 rows, decided): the marker label looks and the tag looks
- 2.4 Markers (8 rows, decided): the marker looks, the condition scale and the marker's time
- 2.5 In the world (30 rows, decided): what this wall changes of the App tab's In the world (1.2.8): the same...
- 2.7 On tap (19 rows, decided): what a tap on a place shows: its looks, its buttons, where it stands
- 3.1 The wall (0 rows, decided): the wall's own: identity and theme, tracking, standing, time, on the wall, questions
- 3.1.1 Identity and theme (7 rows, decided): name and config, its media, its theme over the app's default, rights, sources, a...
- 3.1.2 Tracking (3 rows, decided): the wall's scale and its place in the world, beside the Immersal map
- 3.1.3 Standing (5 rows, decided): where the visitor stands: safe standing spots, the spot to watch the show, the...
- 3.1.5 On the wall (6 rows, decided): the wall's Media here: uses, scenes and acts, map uses, caption anchors, under the...
- 3.2 A zone (4 rows, decided): a shape with no card: a section of the wall or a find
- 3.3 A POI (0 rows, decided): one place: its identity, position, marker look, media, on the wall, card and guide...
- 3.3.1 Identity (13 rows, decided): what the place is, its facts, its interests and its linked places
- 3.3.2 Position and shape (3 rows, decided): position, facing, the Verified lock, region shapes, its painted spot
- 3.3.3 Marker look (4 rows, decided): its picks: layers, point, region and label looks, badge, symbol, On-tap layout
- 3.3.5 On the wall (3 rows, decided): this place's Media here on the wall
- 9.6 Data checks (0 rows, decided): the validator's findings by name, errors then warnings; the config checks

## data families (`data:<family>`)
- owns app.on-tap = app/on-tap.json (OnTapSettings, App)
- owns app.world = app/world.json (AppWorldDocument, App)
- owns card = card.json (WallConfigData node, Wall)
- owns card-library = card-library.json (WallConfigData node, Wall)
- owns guide = guide.json (WallConfigData node, Wall)
- owns markers = markers.json (WallConfigData node, Wall)
- owns place = places/<id>.json (WallConfigData place item, Wall)
- owns terms = terms.json (WallConfigData node, Wall)
- owns wall = wall.json (WallConfigData node, Wall)
- owns wall-life = wall-life.json (WallLifeDocument, Wall)
- owns words = words/card.json (WallConfigData node, Wall)
- owns world = world.json (WorldDocument, Wall)

## settings (`set:<key>`)
- 3 The wall [Wall]

## kit parts its code uses (`kit:<Part>`)
- EdgeIndicatorView, FullBalloonView, PathPage, SubRowView, TsButton, TsChevron, TsChip, TsComet, TsCommandRows, TsHalo, TsIcon, TsIconButton, TsIcons, TsListRow, TsMark, TsMaskedImage, TsMaterial, TsMiniPlan, TsNotice, TsPanel, TsPictureLink, TsScroll, TsShowFrame, TsStatusDot, TsText, TsTextPanel, TsVolume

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
- Runtime/Rules/ (53) Media's pure rules (no Unity objects, EditMode-testable): playback, frames, commands, points, gallery, timeline, kit. Not views (Page/) nor state (Service/) [sub: Preview]
- Runtime/Service/ (5) the media session: MediaService (records, kit, sets, the page stack, playback), its state and the item set. Not pages (Page/) nor pure rules (Rules/)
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
- Tests/ (65) the composition root's tests
- Tests/EditMode/ (28) EditMode (TileStories.Editor.Tests by .asmref): StaticState's resets
- Tests/PlayMode/ (37) PlayMode (TileStories.Tests by .asmref): the screens host and Start on the real scene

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
- Editor/ (157) assembly TileStories.Editor (never ships): the POI Editor window, one partial class across many files, and EditorPaths
- Editor/AssetPaths/ (2) the window's asset path helpers
- Editor/ConfigData/ (4) the window's config load, save and history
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
- EditMode/ (65) assembly TileStories.Editor.Tests: the shared EditMode fixtures and the source-scanning guards
- EditMode/Guards/ (36) the architecture and kit-use guards over the whole project (domain shape, composition root, kit use, skins) and their allowances. Not a domain's own tests (its Tests/ folder)
- PlayMode/ (20) assembly TileStories.Tests.Runtime: the shared PlayMode fixtures (TestPaths, TestEvidence, FixedFrameForTheRun, ReferenceCard)

## editor nodes it owns (`ed:<number>`)

## data families (`data:<family>`)
- owns none

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- EdgeIndicatorView, FullBalloonView, PageView, PathLineView, PathListView, ScrollPaper, SubRowArc, SubRowView, TsAnimatedIcon, TsAvatarButton, TsBackdrop, TsBadge, TsBubble, TsButton, TsChevron, TsChip, TsChoice, TsComet, TsCommandRows, TsDemoArc, TsDemoHand, TsDivider, TsDots, TsFade, TsField, TsFilterPanel, TsGlassSource, TsGlint, TsHalo, TsIcon, TsIconButton, TsIcons, TsIllustration, TsItemPage, TsLight, TsListRow, TsLiveGround, TsMaskedImage, TsMaterial, TsMediaFrame, TsMini, TsMiniPlan, TsNavBar, TsNotice, TsOpenRow, TsPanel, TsPanelBar, TsPeriodKey, TsPressable, TsProgress, TsReadAlong, TsRoughFrame, TsScreen, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStatusDot, TsSurface, TsSwitch, TsTap, TsText, TsTiles, TsTimeline, TsTopBar, TsTransport, TsVoiceRecorder, TsVoiceWave, TsVolume

# Kit card (visible work): L5 + L4 name -- what, L3 names (`kit:<Part>` for a full row; L2/L1: `kit:L2`, `kit:L1`)

## L5 page skeletons (5)
- PageView -- A page over its host: head, page area, path...
- PathPage -- One page on the app's path: every page skeleton...
- TsItemPage -- The item page skeleton (U-KIT-ITEM, level 5): one item...
- TsScreen -- The page frame: one full screen of one form.
- TsScrollPage -- The scroll page: a page body that scrolls inside...
## L4 components (53)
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
     | Superficie (`Surface (flush on the wall)`: ordem interna fixa mapa < entao e agora < hora do dia < repintar < remendo < animacao plana < moldura de destaque < See through; reservada) | superficie (-60...-32, passo 4) | (a chegar: Wall Life K1/K2, `WallHighlightView`) | -- | `wall.life` | desvanece | fora da escada |
     | Fantasma (`Ghost (behind the wall)`: parte atras da parede) | faixa (na malha da peca) | `PictureQuadContent` | -- | -- | -- | -- |
     | Foto da parede (`Wall photo (flat wall)`: parede plana) | faixa (-100) | `FlatWallView` | -- | `wall.photo` | -- | -- |
     | 3D opaco (`Opaque 3D`: modelos, pecas com dobradica; reservada) | opaco (buffer de profundidade) | (a chegar: `Object3DContent`) | -- | `wall.life` (dobradicas) | desvanece | fora da escada |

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
- PanelGuardTests.cs -- G-PN (U-CL C4, AT-203, AT-207): a panel's face, edge and corners are...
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

# L2 code: Framework/Wall/Runtime/Panel/World/ (20 .cs; TileStories.Wall)
the scene side: WorldLayer (band, rows, world.json, inert, budget), PlaceWorldGroup (a place's state, its one panel), WallPanelView, WallPanel.uss

- PlaceWorldGroup.cs -- One place in the world: state, one panel, laid pieces.
- WorldLayer.cs -- The wall's world layer: band, rows, places, inert count, pieces at once.
- WorldPiece.cs -- A laid piece: dock to spot and back; the visitor handles it.
- (18 more: `ctx.py --level L2 code:Framework/Wall/Runtime/Panel/World`)

# L2 code: Framework/Wall/Tests/EditMode/ (98 .cs; TileStories.Editor.Tests)
EditMode (TileStories.Editor.Tests by .asmref): config, markers, LOD, displacement, the LivingRoom scene wiring

- WorldOwnerGuardTests.cs -- The world container's guard: no world panel made outside it.
- (97 more: `ctx.py --level L2 code:Framework/Wall/Tests/EditMode`)

# L2 design: the pack's kit parts (kit.md rows)

- TsGlassSource: file ``Ui/Components/Surfaces/Glass/TsGlassSource.cs`` . block .ts-glass-source
- The world behind the glass (AT-263): shows a picture in place and keeps one blurred copy per blur token for the level-1 faces over it.
- options: -
- demo pages: Helpers, Levels, V12Page
- TsItemPage: file ``Ui/Components/Page/TsItemPage.cs`` . block .ts-item-page
- The item page skeleton (U-KIT-ITEM, level 5): one item over a PageView.
- options: -
- demo pages: ItemPage

# L2 data: app.world = `Apps/<Wall>/Data/app/world.json` (record AppWorldDocument; owner Wall; scope App)

- type `AppWorldDocument` (Wall/Runtime/Data/WorldData.cs): fields turn_mode, turn_cap, size_cm, size_min, size_max, size_open_cm, follow, pinch_max, hide, line_cm, lift_cm, guide_squeeze_m, guide_burst_m, IsEmpty, panel, azu, marker, label, line, patch, object3d, IsEmpty, snap_overlap, hold, keep_share, back_share, IsEmpty, fade_after_s, ask_after_s, found_s
- Editor rows on it: 1.1 Premium (`D.app.themes.premium`); 1.1 Playful (`D.app.themes.playful`); 1.1 Theme a visitor starts on (`D.app.theme.theme`); 1.1 Mode a visitor starts on (`D.app.theme.mode`); 1.1 Audience (`D.app.defaultAudience`); 1.1 Depth (`D.app.defaultLength`); 1.1 The audiences (`D.app.audiences`); 1.1 Play first (`D.app.audiences.*.traits.playFirst`); 1.1 Time in plain words (`D.app.audiences.*.traits.plainTime`); 1.1 Distances (`D.app.audiences.*.traits.distance`); 1.1 Rewards (`D.app.audiences.*.traits.rewards`); 1.1 Depth (`D.app.depth`) (+243)

# L2 design: kit parts the Paths files use (98, most used first; reuse them, never copy)

- TsIcons, TsText, TsIconButton, TsButton, TsNavBar, TsTopBar, TsDivider, TsIcon, TsSurface, EdgeIndicatorView, TsPanelBar, TsChevron, TsPanel, TsNotice, TsField, TsChip, TsHalo, TsListRow, TsSegmented, TsSheet, SubRowView, TsScreen, TsTimeline, TsTap (+74 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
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
- TsButton: file ``Ui/Components/Buttons/TsButton.cs`` . block .ts-btn
- The Button: main, tonal, glass, outline, text, soft, positive or CTA.
- options: Words; Kind; Size; Icon; Full; Kinds: main, tonal, glass, outline, outline-bold, text, positive, cta; Sizes: s, m
- demo pages: Icons, Levels, Pages, Templates, V11Page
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
- TsIcon: file ``Ui/Components/Icons/TsIcon.cs`` . block -
- One UI line icon, drawn with Painter2D at the look's icon stroke.
- options: Function; Bold; Filled
- demo pages: Icons, Level4, MediaControls, Pages, Sheet

# L2 test fixtures of Wall, Media, AppShell, PoiEditor, TestKit: print harnesses and helpers (reuse them, never copy)

- MediaBestOfPrintsTests (AppShell), MediaPagePrints (AppShell), GalleryFixtures (Media), LabAppShellFixture (AppShell), LabComposeExpected (Wall), LabSpotExpected (Wall), LabWallFixture (Wall), LabWorldExpected (Wall), MediaB1Options (AppShell), PanoramaFixture (Wall), WorldSceneStage (Wall)
- MediaBestOfPrintsTests.cs (AppShell/Tests/PlayMode) -- Best of prints (Explicit; U-MD12c, MD-676 in U-MD4b): Best of, motion, wow, captions; TestEvidence/U-MD4b/<id>.png at x2; members: Restore, Prints_ExploreAll_Today, Prints_PropMediaG4, Prints_BestOf_AndWow, Prints_BestOf_Tablet, Prints_FourHighlights, Prints_Motion, Prints_ReduceMotion
- MediaPagePrints.cs (AppShell/Tests/PlayMode) -- U-CL-PROP-MEDIA: prints a Media page in a look on a wall The look set as the; members: Look, Wall, Leave, Fit, Shot
- GalleryFixtures.cs (Media/Tests/EditMode) -- The gallery tests' shared set and time (U-MD4a): a Years axis (1700 . 1755 . 1900; members: Time, Eras, Set, Stop, Moment
- LabAppShellFixture.cs (AppShell/Tests/EditMode) -- GENERATED by _compile_check/export_lab_appshell.js from the committed Lab (2026-12-03): do not edit; members: readonly
- LabComposeExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_compose.js from the committed Lab at b6799de: src/world/on-tap-compose.js (sha1 6bc017786646), src/world/on-tap.js; members: Parts, Bunches, Scrims, Depths, Arcs
- LabSpotExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_spot.js: what the Lab's own tapSpotSolve answers on fixed scenes (a 390 x 844; members: Scenes
- LabWallFixture.cs (Wall/Tests/EditMode) -- The Lab's own wall, as its Node tests read it (test13e reads src/world/places.js and src/world/zones.js; test11w,; members: Plane, Units, Places, Finds, Find, Section, T, Look
- LabWorldExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_world.js: what the Lab's own world container functions answer (world.js, wall-panel.js, labels.js) on fixed; members: Sizes, Turns, Bands, Spots, Fits, Lines, Scales

- Total 56694 bytes (budget 26271: one section 22000, each more 2500, + the rules block): WARNING over budget by 30423, nothing cut; biggest cards: app-tab rules 13411, L1 Wall 6485, L0 4599
