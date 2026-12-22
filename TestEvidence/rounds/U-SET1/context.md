# Context: U-SET1 (generated: `python tools/ctx.py --round U-SET1`; never edit by hand)
<!-- ctx-fingerprint {"TestEvidence/rounds/U-SETTINGS/plan.md#1": "33f5069c3dae", "TestEvidence/rounds/U-SETTINGS/plan.md#18": "da39a3ee5e6b", "TestEvidence/rounds/U-SETTINGS/plan.md#4": "996b90064f28", "pack": "ec9ad113c4f4", "proj_guides/domains/settings/keys.md#6": "a0fbdfb93d51"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: TestEvidence/rounds/U-SETTINGS/plan.md S1; TestEvidence/rounds/U-SETTINGS/plan.md S4; TestEvidence/rounds/U-SETTINGS/plan.md S18; proj_guides/domains/settings/keys.md S6.
- Owners named: 0; names that resolve to nothing: 0.
- Bytes per card: L0 4529, rules 1596, L1 AppShell 3391, L1 Media 4338, L1 Guide 4090, L1 Find 1732, L1 Wall 6553, kit parts in Paths 2885, test fixtures 2088

# L0 project (always; 5 dimensions, one line a node; descend: `ctx.py --level L1 <Domain>`, `--level L2 <id>`)

## code `TileStories/Assets/Framework/<Domain>` (.cs files; ids `code:<path>`)
- Album (0; no asm) the album, keepsakes and What next (M11): today only its interface words
- AppShell (135; AppShell L15) the composition root: what names every owner
- Card (430; Card L8) the card: sheet, blocks, elements, navigation, media viewers, audio, video, preview, AR placement
- DevTools (27; DevTools) assembly TileStories.DevTools (Editor and development builds only, namespace TileStories.DevTools): the...
- Feedback (24; Feedback L14) consent, opinion and corrections, the study's surveys (M13): the questionnaire engine, its rules and words
- Find (40; Find L7) the one finder: the search index, query state, filter, results and the minimap
- Games (0; no asm) the wall's games (M7): today only its interface words
- Geo (4; Geo L6) the city and its map layers (M9); since M4 the wall's georeference record (geo.json) and its site handed...
- Guide (87; Guide L9) the guide (_6.10_Guide_Kit; born in M1 with one tour step): the tour, its voice packs; later the dock, the...
- Media (182; Media L7) the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's...
- PoiEditor (252; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (556; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (83; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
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
- L5 page skeletons 4 . L4 components 46 . L3 elements 18 . L2 lines and type 10 . L1 surfaces 15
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
- kit_catalog: kit.md is what the code gives: after changing a kit part run `python tools/kit_catalog.py`
- img: an `img:` proof: each print newer than the round's last .cs/.uss change
- test: a `test:` fixture proof: its TestResults .xml in TestEvidence/rounds/<id>/, newer than the code

# L1 AppShell (`Framework/AppShell`; asm AppShell L15 -> Feedback, Card, Guide, Find, Media, Geo, WallTime, Wall, Data, Services.Ui, Services, LookKit, Lofelt.NiceVibrations)

the composition root: what names every owner

## code folders (.cs files; line = what it holds, what does not go there; ids `code:AppShell/<folder>`)
- Editor/ (13) the app's build checks (TileStories.Editor by .asmref)
- Editor/Build/ (9) build guards: dev features and the POI Editor rig never ship
- Editor/Onboarding/ (1) Start's Editor lists: the pictures Start can stand on (App > 1.3.2)
- Runtime/ (57) assembly TileStories.AppShell (L15, namespace TileStories.AppShell): StaticState, every mutable runtime static's reset
- Runtime/Data/ (1) AppShell records in TileStories.Data (by .asmref): the screens document
- Runtime/Explore/ (1) Explore, the no-camera home: its screen view and sheet (the head and the camera row today; its list is M2b6's) [sub: Screen]
- Runtime/Format/ (1) the screen format host: size, dpi and safe area to root classes and panel scale
- Runtime/Haptics/ (1) the device's haptics plugin behind IHaptics (Nice Vibrations)
- Runtime/Main/ (4) the main AR screen chrome: top buttons, action bar, the Mini place, the guide panel
- Runtime/Notices/ (4) the system notices' dock under the search on the screens' notices layer, its host, and the network's notice drawn in it (M2a6)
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
- reads app.design=app/design.json [Services] . app.feedback=app/feedback.json [Feedback] . app.policy=app/policy.json [Services] . app.profiles=app/profiles.json [Services] . feedback=feedback.json [Feedback]

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- DownloadsView, PageView, PathListView, PathPage, TsBackdrop, TsBubble, TsButton, TsButtonStack, TsChevron, TsChip, TsChoice, TsDots, TsFade, TsGlassSource, TsHills, TsIcon, TsIconButton, TsIllustration, TsLight, TsNavBar, TsNotice, TsPanelBar, TsReadAlong, TsScreen, TsScroll, TsSegmented, TsSheet, TsShowFrame, TsSurface, TsSwitch, TsText, TsTiles, TsTopBar, TsVoiceRecorder, TsVoiceWave

# L1 Media (`Framework/Media`; asm Media L7 -> WallTime, Wall, Data, Services, Services.Ui, LookKit)

the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's and the wall's sets, the one playback, the media kit, the gallery and item pages. Kit parts it shows are the App tab's (Services/Runtime/Ui), never Media's own; the visitor's remembered choices belong to the settings registry (U-SETTINGS)

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Media/<folder>`)
- Dev/ (0) Media's dev-only pages (TileStories.DevTools by .asmref); never in a build. Kit demo pages go in Services/Dev/ComponentGallery
- Editor/ (8) Media's Editor rows and checks (TileStories.Editor by .asmref): the media kit, records, points, 3D and 360 rows, the Live Play Mode applier. Not runtime code; the rows' tree is EditorIndex.json
- Runtime/ (104) assembly TileStories.Media (L7): runtime code by feature folder. Editor rows go in Media/Editor, tests in Media/Tests, dev pages in Media/Dev, UI parts in the App tab kit
- Runtime/Data/ (4) the media records and documents (TileStories.Data by .asmref): MediaRecord and its parts, PlaceMediaSet, the media kit document and defaults. Plain data only: no rules, no Unity objects
- Runtime/Page/ (18) Media's pages (the gallery, the item page, its panel and the timeline view): binders that put kit parts and data on a page. No look values, no own UI parts (kit first), no pure rules (Rules/) [sub: Pieces]
- Runtime/Playback/ (9) the one playback: the loop over PlaybackRule and the card's audio and video owners and outputs. A view never owns an AudioSource or VideoPlayer; the Mini's look is the kit's
- Runtime/Preview/ (8) the 3D and 360 preview owner the card and the item page read: one slot per block, the stage camera and lights. Not the item page's pieces (Page/Pieces)
- Runtime/Rules/ (54) Media's pure rules (no Unity objects, EditMode-testable): playback, frames, commands, points, gallery, timeline, kit. Not views (Page/) nor state (Service/) [sub: Preview]
- Runtime/Service/ (5) the media session: MediaService (records, kit, sets, the page stack, playback), its state and the item set. Not pages (Page/) nor pure rules (Rules/)
- Runtime/Sets/ (4) the media sources: a place's (explicit ids or the card's files) and the wall's (media-kit set). Not the records (Data/) nor the gallery's order (Rules/)
- Runtime/Show/ (1) Media's show-target resolver (m:, d:, p: addresses). Not the registry (Services/Runtime/Ui/Show)
- Runtime/Words/ (0) Media's interface words (Media.words.json, md_* keys), written by the words importer. Never words inside code or the place's own texts
- Tests/ (70) Media's tests (the test assemblies by .asmref). Shared fixtures go in TestKit
- Tests/EditMode/ (69) Media's EditMode tests: rules, records, kit files and a place's set as data (TileStories.Editor.Tests by .asmref). Scene and page tests go in PlayMode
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
- PageView, SubRowView, TsBadge, TsButton, TsChevron, TsChip, TsCommandRows, TsCompare, TsDemoArc, TsDemoRing, TsDots, TsEmptyState, TsField, TsFilterPanel, TsGrabber, TsIcon, TsIconButton, TsIllustration, TsItemBar, TsListRow, TsMediaFrame, TsMediaGrid, TsMediaTile, TsMiniPlan, TsPanel, TsPanelBar, TsPictureLink, TsPointLayer, TsPointMarker, TsProgress, TsReadAlong, TsScroll, TsScrollPage, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStatusDot, TsText, TsTimeline, TsTopBar, TsTransport, TsVeil, TsVoiceWave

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
- TsAvatarButton, TsBadge, TsBubble, TsChip, TsComet, TsDemoHand, TsField, TsGrabber, TsIconButton, TsListRow, TsMini, TsPanel, TsProgress, TsReadAlong, TsSheet, TsShowFrame, TsText, TsTransport, TsVoiceRecorder, TsVoiceWave

# L1 Find (`Framework/Find`; asm Find L7 -> Wall, Data, Services, Services.Ui)

the one finder: the search index, query state, filter, results and the minimap

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Find/<folder>`)
- Dev/ (3) the finder's dev code (TileStories.DevTools by .asmref): the search demo (layout, spawner) and its check
- Runtime/ (28) assembly TileStories.Find (L7, namespace TileStories.Find)
- Runtime/Data/ (3) the finder's config records (TileStories.Data by .asmref): SelectFilterSearchSettings, the query options and SynonymGroup
- Runtime/Index/ (2) POISearchIndex and its tokenizer: the searchable text of every POI
- Runtime/Query/ (4) the live search state: Find's host on the wall, recent and suggested searches, and the result set coordinator
- Runtime/Rules/ (6) pure: the tokenizer, text distance, facets, the search panels, view modes and the minimap layout
- Runtime/Screen/ (10) Find's UI Toolkit views [sub: Filter, Minimap, Results, Search]
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Tests/ (9) the finder's tests
- Tests/EditMode/ (6) EditMode (TileStories.Editor.Tests by .asmref): index, recent and suggested searches, the voice indicator
- Tests/PlayMode/ (3) PlayMode (TileStories.Tests.Runtime by .asmref): the search scene on real markers

## editor nodes it owns (`ed:<number>`)
- 1.3.7 Find (8 rows, decided): selection, search, filters, results, minimap, voice, keyword fields

## data families (`data:<family>`)
- owns none

## settings (`set:<key>`)
- 6 Your visit [Find, Services]

## kit parts its code uses (`kit:<Part>`)
- TsField, TsIcon, TsIconButton, TsListRow, TsProgress, TsSegmented, TsSurface

# L1 Wall (`Framework/Wall`; asm Wall L4 -> Data, Services, Services.Ui, Immersal.Core)

the painted wall in AR: config, session, tracking, markers, selection, the zoom

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Wall/<folder>`)
- Dev/ (19) the wall's dev code and galleries (TileStories.DevTools by .asmref): the demo stages and preview grids (WallDemoHost), marker, cluster and orientation harnesses and scenes
- Dev/ClusterGallery/ (0) ClusterGalleryScene.unity: the Phase A cluster gallery
- Dev/MarkerGallery/ (0) MarkerGalleryScene.unity: the Phase A marker gallery, its backdrop and a reference screenshot [sub: Backdrops, Screenshots]
- Dev/OrientationGallery/ (0) OrientationGalleryScene.unity: the Phase A orientation gallery
- Editor/ (11) the wall's Editor tools (TileStories.Editor by .asmref): the cluster prefab wiring
- Runtime/ (149) assembly TileStories.Wall (L4, namespace TileStories.Wall)
- Runtime/Data/ (19) assembly TileStories.Data (L3, namespace TileStories.Data): the wall's config records, WallConfigData (the root) and the marker system's enums and flags; Find's and the card's Data/ join it by .asmref
- Runtime/FlatWall/ (1) the flat wall without AR (a phone without AR): its view [sub: World]
- Runtime/Lines/ (1) the wall's drawn lines: one line from a panel to its place (WorldLineView) [sub: World]
- Runtime/Markers/ (21) the marker pipeline: LODController and MarkerVisualSettings; World/ holds the uGUI marker views [sub: World]
- Runtime/OnTap/ (2) On tap: the float a tap on a place's marker opens on the wall. Not the card (Card) nor the Sub-row part (the kit's SubRowView) [sub: World]
- Runtime/Panel/ (7) the wall panel: any content put on the wall beside a place (world container) [sub: World]
- Runtime/Records/ (9) the Wall kit's plain records the rules read and answer (On tap, AR session, faces, sections, Wall Life); RulePurityTests scans them
- Runtime/Rules/ (57) pure: positions, palettes, hierarchy, orientation, overlap and displacement, visuals, clusters, selection alpha, status ramps, taxonomy names, the wall languages record read (WallLanguageRule) [sub: Copy, Faces, Geometry, OnTap, Sections, Session, Units, WallLife, World]
- Runtime/Selection/ (3) the tap selection: the event bus, the highlight controller, zoom on select
- Runtime/Session/ (6) WallSession (loads, localises and spawns a wall, raises its lifecycle events), its dev hook and its config loader [sub: Screen]
- Runtime/Show/ (1) the wall's show-target resolver (w: a place's marker). Not the registry (Services/Runtime/Ui/Show) nor the player (Guide/Runtime/Show)
- Runtime/Tracking/ (11) localisation (IWallTracker, Immersal, the Editor's mock tracker), the AR wall surface and the AR zoom (controller, gestures, math, state)
- Runtime/WallData/ (7) the wall's data files in memory (`_6.3_M1_Data_Kit` steps 1-2): pure
- Runtime/WallLife/ (2) Wall Life: the effect director (EffectDirector) and its player over the rules
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Runtime/Zoom/ (1) the zoom's on-screen controls [sub: Screen]
- Tests/ (108) the wall's tests
- Tests/EditMode/ (75) EditMode (TileStories.Editor.Tests by .asmref): config, markers, LOD, displacement, zoom math, the LivingRoom scene wiring
- Tests/PlayMode/ (33) PlayMode (TileStories.Tests.Runtime by .asmref): real markers, LOD, displacement, clusters, selection, tracking

## editor nodes it owns (`ed:<number>`)
- 1.2.8 In the world (12 rows, decided): every piece placed on the wall: the general rules, the classes, guiding to its...
- 2.1 Categories (1 rows, decided): the category table: words, colour, symbol
- 2.2 Hierarchy Levels (1 rows, decided): what shows at each level of the wall, and the looks each level picks
- 2.3 Labels and tags (4 rows, decided): the marker label looks and the tag looks
- 2.4 Markers (8 rows, decided): the marker looks, the condition scale and the marker's time
- 2.5 In the world (16 rows, decided): what this wall changes of the App tab's In the world (1.2.8): the same...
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
- EdgeIndicatorView, FullBalloonView, SubRowView, TsButton, TsChevron, TsChip, TsComet, TsHalo, TsIcon, TsIconButton, TsListRow, TsMark, TsMaskedImage, TsMaterial, TsNotice, TsPanel, TsShowFrame, TsStatusDot, TsText, TsVolume

# L2 design: kit parts the Paths files use (88, most used first; reuse them, never copy)

- TsText, TsIconButton, TsButton, TsSurface, TsTopBar, TsChevron, TsNavBar, TsSheet, TsPanel, TsField, TsTimeline, TsVolume, TsIcon, TsNotice, SubRowView, TsPointMarker, TsMediaFrame, TsReadAlong, TsScroll, TsLight, TsProgress, TsBackdrop, TsListRow, TsMediaGrid (+64 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- TsText: file ``Ui/Components/Type/TsText.cs`` . block .ts-type
- A line of words in one type role, on its size token.
- options: Caps; Gold; Quiet; Lead; Words; Role; Weight; UnityBox; Italic; Ellipsis; Align; On; LeadRule; WallDot; Roles: display-xl, display, title, heading, body, open, label, lead, chip, caption, small, tab, eyebrow, stat, ...
- demo pages: Effects, Level4, Levels, Marks, MediaControls
- TsIconButton: file ``Ui/Components/Buttons/TsIconButton.cs`` . block .ts-ibtn
- The Icon button: the kit's disc in a 48 pt target; the on-the-wall glyph lights it (CTA) by default (AT-124).
- options: Icon; Kind; Size; Context; OverMedia; Label; Named; Kinds: glass, solid, main, plain; Sizes: s, m, l; Contexts: chrome, field, head; Faces: balloon
- demo pages: Level4, Levels, Marks, MediaControls, Pages
- TsButton: file ``Ui/Components/Buttons/TsButton.cs`` . block .ts-btn
- The Button: main, tonal, glass, outline (hairline or bold), text, soft, positive or CTA.
- options: Words; Kind; Size; Icon; Full; Kinds: main, tonal, glass, outline, outline-bold, text, positive, cta; Sizes: s, m
- demo pages: Levels, Pages, Templates, V11Page, V12Page
- TsSurface: file ``Ui/Components/Surfaces/TsSurface.cs`` . block .ts-surface
- TsSurface: the App tab's surfaces.
- options: Kinds: glass, solid, ink, well, stage, card, nested, bar, sheet, stack; Sizes: s, m, l; LevelSizes: s, m, l, round; Hues: about, stories, media, play, visit, guides, community, animate; Inks: about, stories, media, ...
- demo pages: Levels, Pages, V11Page, V12Page
- TsTopBar: file ``Ui/Components/Page/TsTopBar.cs`` . block .ts-topbar
- The Top bar (AT-65/136/204/214): one 48 pt row, level 1's top band.
- options: -
- demo pages: Level4, Pages, Templates, V12Page
- TsChevron: file ``Ui/Components/Page/TsChevron.cs`` . block .ts-chevron
- The Chevron: Primary opens a panel or page, Secondary a row.
- options: Form; Direction
- demo pages: Levels, Pages, Templates, V12Page
- TsNavBar: file ``Ui/Components/Nav/TsNavBar.cs`` . block .ts-navbar
- The Navigation bar: one painted bar of items, one chosen.
- options: -
- demo pages: Level4, Pages, Templates, V11Page, V12Page
- TsSheet: file ``Ui/Components/Surfaces/TsSheet.cs`` . block .ts-sheet
- The Sheet: Peek, Half or Full with its grabber; the dock: free height, thin head.
- options: Title; Line; Stacked; GrabberOff; Fit; Side; HeadOff; Stops: peek, half, full
- demo pages: Pages, Sheet, Templates

# L2 test fixtures of AppShell, Media, Guide, Find, Wall: print harnesses and helpers (reuse them, never copy)

- MediaBestOfPrintsTests (AppShell), MediaPagePrints (AppShell), GalleryFixtures (Media), LabAppShellFixture (AppShell), LabComposeExpected (Wall), LabGuideFixture (Guide), LabSpotExpected (Wall), LabWallFixture (Wall), LabWorldExpected (Wall), MediaB1Options (AppShell), PanoramaFixture (Wall)
- MediaBestOfPrintsTests.cs (AppShell/Tests/PlayMode) -- Best of prints (Explicit; U-MD12c, MD-676 in U-MD4b): Best of, motion, wow, captions; TestEvidence/U-MD4b/<id>.png at x2; members: Restore, Prints_ExploreAll_Today, Prints_PropMediaG4, Prints_BestOf_AndWow, Prints_BestOf_Tablet, Prints_FourHighlights, Prints_Motion, Prints_ReduceMotion
- MediaPagePrints.cs (AppShell/Tests/PlayMode) -- U-CL-PROP-MEDIA: one way to print a Media page -- the look set as the visitor sets; members: Look, Wall, Leave, Fit, Shot
- GalleryFixtures.cs (Media/Tests/EditMode) -- The gallery tests' shared set and time (U-MD4a): a Years axis (1700 . 1755 . 1900; members: Time, Eras, Set, Stop, Moment
- LabAppShellFixture.cs (AppShell/Tests/EditMode) -- GENERATED by _compile_check/export_lab_appshell.js from the committed Lab (2026-12-03): do not edit; members: readonly
- LabComposeExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_compose.js from the committed Lab at b6799de: src/world/on-tap-compose.js (sha1 6bc017786646), src/world/on-tap.js; members: Parts, Bunches, Scrims, Depths, Arcs
- LabGuideFixture.cs (Guide/Tests/EditMode) -- The Lab's palace tour, its times and Azu's intro lines, for tests; members: T, TA, PalaceSteps, PalaceTimes, Time, IntroLines
- LabSpotExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_spot.js: what the Lab's own tapSpotSolve answers on fixed scenes (a 390 x 844; members: Scenes
- LabWallFixture.cs (Wall/Tests/EditMode) -- The Lab's own wall, as its Node tests read it (test13e reads src/world/places.js and src/world/zones.js; test11w,; members: Plane, Units, Places, Finds, Find, Section, T, Look

- Total 32206 bytes (budget 31096: one section 22000, each more 2500, + the rules block): WARNING over budget by 1110, nothing cut; biggest cards: L1 Wall 6553, L0 4529, L1 Media 4338
