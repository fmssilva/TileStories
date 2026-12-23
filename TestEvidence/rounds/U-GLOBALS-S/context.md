# Context: U-GLOBALS-S (generated: `python tools/ctx.py --round U-GLOBALS-S`; never edit by hand)
<!-- ctx-fingerprint {"TestEvidence/rounds/U-KIT-AUDIT2/findings.md#all": "53808dbc8308", "card:code:TileStories/Assets/Framework/Find/Runtime/Screen/Minimap": "1ef1c40905c9", "card:code:TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes": "f96c0004d572", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui": "8204c6c140bf", "card:kit parts": "b42a3477c35c", "pack": "08f2b88c7ff6", "proj_guides/domains/app-tab/_app-tab.md#all": "304a291819e8"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: none named with a section.
- Owners named: 7; names that resolve to nothing: 0.
- Bytes per card: L0 4529, rules 1771, L1 AppShell 3402, L1 Guide 4097, L1 Wall 6553, L1 Media 4345, L1 Find 1739, L1 WallTime 2248, L1 TestKit 1778, kit 3961, app-tab rules 5947, code:Framework/Find/Runtime/Screen/Minimap 191, code:Framework/Services/Runtime/Ui 1663, code:Framework/Services/Runtime/Resources/TileStories/Themes 195, kit parts 1925, kit parts in Paths 2622, test fixtures 2138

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
- Services (558; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (83; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
- Wall (295; Wall L4) the painted wall in AR: config, session, tracking, markers, selection, the zoom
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
- baseline: a file the round changes that tools/kit_lint.baseline or token_lint.baseline still holds: its lines go, or the round file says `Baseline: kept <file> -- <reason>`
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
- DownloadsView, PageView, PathListView, PathPage, TsBackdrop, TsBubble, TsButton, TsButtonStack, TsChevron, TsChip, TsChoice, TsDots, TsFade, TsGlassSource, TsHills, TsIcon, TsIconButton, TsIllustration, TsLight, TsListRow, TsNavBar, TsNotice, TsPanelBar, TsReadAlong, TsScreen, TsScroll, TsSegmented, TsSheet, TsShowFrame, TsSurface, TsSwitch, TsText, TsTiles, TsTopBar, TsVoiceRecorder, TsVoiceWave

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
- TsAvatarButton, TsBadge, TsBubble, TsChip, TsComet, TsDemoHand, TsField, TsGrabber, TsIconButton, TsListRow, TsMini, TsPanel, TsProgress, TsReadAlong, TsSheet, TsShowFrame, TsTap, TsText, TsTransport, TsVoiceRecorder, TsVoiceWave

# L1 Wall (`Framework/Wall`; asm Wall L4 -> Data, Services, Services.Ui, Immersal.Core)

the painted wall in AR: config, session, tracking, markers, selection, the zoom

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Wall/<folder>`)
- Dev/ (20) the wall's dev code and galleries (TileStories.DevTools by .asmref): the demo stages and preview grids (WallDemoHost), marker, cluster and orientation harnesses and scenes
- Dev/ClusterGallery/ (0) ClusterGalleryScene.unity: the Phase A cluster gallery
- Dev/MarkerGallery/ (0) MarkerGalleryScene.unity: the Phase A marker gallery, its backdrop and a reference screenshot [sub: Backdrops, Screenshots]
- Dev/OrientationGallery/ (0) OrientationGalleryScene.unity: the Phase A orientation gallery
- Editor/ (11) the wall's Editor tools (TileStories.Editor by .asmref): the cluster prefab wiring
- Runtime/ (152) assembly TileStories.Wall (L4, namespace TileStories.Wall)
- Runtime/Data/ (19) assembly TileStories.Data (L3, namespace TileStories.Data): the wall's config records, WallConfigData (the root) and the marker system's enums and flags; Find's and the card's Data/ join it by .asmref
- Runtime/FlatWall/ (1) the flat wall without AR (a phone without AR): its view [sub: World]
- Runtime/Lines/ (1) the wall's drawn lines: one line from a panel to its place (WorldLineView) [sub: World]
- Runtime/Markers/ (21) the marker pipeline: LODController and MarkerVisualSettings; World/ holds the uGUI marker views [sub: World]
- Runtime/OnTap/ (2) On tap: the float a tap on a place's marker opens on the wall. Not the card (Card) nor the Sub-row part (the kit's SubRowView) [sub: World]
- Runtime/Panel/ (8) the wall panel: any content put on the wall beside a place (world container) [sub: World]
- Runtime/Records/ (9) the Wall kit's plain records the rules read and answer (On tap, AR session, faces, sections, Wall Life); RulePurityTests scans them
- Runtime/Rules/ (59) pure: positions, palettes, hierarchy, orientation, overlap and displacement, visuals, clusters, selection alpha, status ramps, taxonomy names, the wall languages record read (WallLanguageRule) [sub: Copy, Faces, Geometry, OnTap, Sections, Session, Units, WallLife, World]
- Runtime/Selection/ (3) the tap selection: the event bus, the highlight controller, zoom on select
- Runtime/Session/ (6) WallSession (loads, localises and spawns a wall, raises its lifecycle events), its dev hook and its config loader [sub: Screen]
- Runtime/Show/ (1) the wall's show-target resolver (w: a place's marker). Not the registry (Services/Runtime/Ui/Show) nor the player (Guide/Runtime/Show)
- Runtime/Tracking/ (11) localisation (IWallTracker, Immersal, the Editor's mock tracker), the AR wall surface and the AR zoom (controller, gestures, math, state)
- Runtime/WallData/ (7) the wall's data files in memory (`_6.3_M1_Data_Kit` steps 1-2): pure
- Runtime/WallLife/ (2) Wall Life: the effect director (EffectDirector) and its player over the rules
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Runtime/Zoom/ (1) the zoom's on-screen controls [sub: Screen]
- Tests/ (112) the wall's tests
- Tests/EditMode/ (78) EditMode (TileStories.Editor.Tests by .asmref): config, markers, LOD, displacement, zoom math, the LivingRoom scene wiring
- Tests/PlayMode/ (34) PlayMode (TileStories.Tests.Runtime by .asmref): real markers, LOD, displacement, clusters, selection, tracking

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
- PageView, SubRowView, TsBadge, TsButton, TsChevron, TsChip, TsCommandRows, TsCompare, TsDemoArc, TsDemoRing, TsDots, TsEmptyState, TsField, TsFilterPanel, TsGrabber, TsIcon, TsIconButton, TsIllustration, TsItemBar, TsListRow, TsMediaFrame, TsMediaGrid, TsMediaTile, TsMiniPlan, TsPanel, TsPanelBar, TsPictureLink, TsPointLayer, TsPointMarker, TsProgress, TsReadAlong, TsScroll, TsScrollPage, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStatusDot, TsTap, TsText, TsTimeline, TsTopBar, TsTransport, TsVeil, TsVoiceWave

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
- TsField, TsIcon, TsIconButton, TsListRow, TsProgress, TsSegmented, TsSurface, TsTap

# L1 WallTime (`Framework/WallTime`; asm WallTime L5 -> Wall, Data, Services, Services.Ui)

the wall's time (`_6.6_M1_WallTime_Kit`): the axes and stops, the one TimeState, the time control, the card's chip reads it

## code folders (.cs files; line = what it holds, what does not go there; ids `code:WallTime/<folder>`)
- Editor/ (10) WallTime's Editor tools (TileStories.Editor by .asmref); TimeTagPicker, the one When picker (5.1 Depicts: MediaWhenRow)
- Runtime/ (37) assembly TileStories.WallTime (L5, namespace TileStories.WallTime)
- Runtime/Control/ (2) the time control: TimeControlRule (pure) and Screen/ (TimeControlView, TimeControl.uss) [sub: Screen]
- Runtime/Data/ (7) time.json's records (TileStories.Data by WallTime.Runtime.Data.asmref): WallTimeDefinition, TimeAxisDefinition, TimeStop, TimeHighlight (+ zoom), TimeTag; word fields are ScopeCell lists
- Runtime/Rules/ (23) the kit's 15 pure rules, ported from the Lab's time-plan.js: Axes (TimeRule), Zoom, Sweep, Dates (ParseDate), Places, When (TimeTagRule), Depicts, Proposals, Validation (TimeValidator), Eras (EraRule), Day, Solar, Offers, Loupe, WhatChanged, Gallery, DayShow, Common [sub: Axes, Common, Crossing, Dates, Day, DayShow, Depicts, Eras, Gallery, Loupe, Offers, Places, Proposals, Solar, Sweep, Validation, WhatChanged, When, Zoom]
- Runtime/State/ (4) the wall's one clock: TimeState and its host on the wall session, WallTimeHost
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Tests/ (32) WallTime's tests
- Tests/EditMode/ (30) the kit's 17 fixtures + LabWallTimeFixture (the Lab wall's time) + TimeControlRuleTests (TileStories.Editor.Tests by .asmref)
- Tests/PlayMode/ (2) WallTime's PlayMode tests (TileStories.Tests.Runtime by .asmref): the time on the real LivingRoom scene. Rule tests go in EditMode

## editor nodes it owns (`ed:<number>`)
- 3.1.4 The wall's time (11 rows, decided): the wall's axes and their stops, highlights, the day, the rules, the time loupe

## data families (`data:<family>`)
- owns eras = eras.json (ErasDocument, Wall)
- owns time = time.json (WallTimeDefinition, Wall)
- reads geo=geo.json [Geo]

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- none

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
- EdgeIndicatorView, FullBalloonView, PageView, PathLineView, PathListView, ScrollPaper, SubRowArc, SubRowView, TsAnimatedIcon, TsAvatarButton, TsBackdrop, TsBadge, TsBubble, TsButton, TsChevron, TsChip, TsChoice, TsComet, TsCommandRows, TsDemoArc, TsDemoHand, TsDivider, TsDots, TsFade, TsField, TsFilterPanel, TsGlassSource, TsGlint, TsHalo, TsIcon, TsIconButton, TsIllustration, TsLight, TsListRow, TsLiveGround, TsMaskedImage, TsMaterial, TsMediaFrame, TsMini, TsMiniPlan, TsNavBar, TsNotice, TsOpenRow, TsPanel, TsPanelBar, TsPeriodKey, TsPressable, TsProgress, TsReadAlong, TsRoughFrame, TsScreen, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStatusDot, TsSurface, TsSwitch, TsTap, TsText, TsTiles, TsTimeline, TsTopBar, TsTransport, TsVoiceRecorder, TsVoiceWave, TsVolume

# Kit card (visible work): L5 + L4 name -- what, L3 names (`kit:<Part>` for a full row; L2/L1: `kit:L2`, `kit:L1`)

## L5 page skeletons (4)
- PageView -- A page over its host: head, page area, path...
- PathPage -- One page on the app's path: every page skeleton...
- TsScreen -- The page frame: one full screen of one form.
- TsScrollPage -- The scroll page: a page body that scrolls inside...
## L4 components (46)
- DownloadsView -- Settings' Downloads area: the visit pack's size, its state...
- EdgeIndicatorView -- The screen's edge a line leaves by (EdgeIndicatorView; the...
- FullBalloonView -- The App tab's Full balloon: a balloon, its line...
- PathLineView -- The app's path line under a page title, from...
- PathListView -- "Path history": the path's pages in a glass panel.
- ScrollPaper -- The Sub-row's Scroll layout's paper: a parchment sheet between...
- SubRowArc -- The Sub-row's one top line (SubRowEdgeRule): straight between the...
- SubRowView -- The Sub-row: the second row a client's open button...
- TsAnimatedIcon -- An animated UI icon: frames played once, resting on...
- TsBubble -- The Bubble: the guide's signed tip, a tail down,...
- TsChoice -- The Choice: a list or grid of options, the...
- TsComet -- The App tab effect "Comet" as a trail: a...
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
- TsShowFrame -- The App tab's "Show frame" (1.2.7; DC-173, DC-174, DC-196,...
- TsStatusRow -- The status row (V12d settings, AT-255, G-A D42): a...
- TsTimeline -- The Timeline: Media's lanes, period grid, or dated story...
- TsTopBar -- The Top bar (AT-65/136/204/214): one 48 pt row, level...
- TsTransfer -- The Transfer (U-CL KIT-U4B M7, transferencias print): a download's...
- TsTransport -- The transport: one owner of the play, pause, seek...
- TsVoiceRecorder -- The Voice recorder: the veil over its panel, the...
- TsVoiceWave -- The voice wave: rounded bars following a voice or...
## L3 elements (18)
- TsAvatarButton, TsBadge, TsButton, TsButtonStack, TsChevron, TsChip, TsChipRow, TsField, TsIcon, TsIconButton, TsPeriodKey, TsPressable, TsProgress, TsSegmented, TsSlider, TsStatusDot, TsSwitch, TsTap
- L2 10, L1 15: lines, type and surfaces (look values live only there)

## Regras de todos os ecras
- **Receita para planear uma pagina, uma funcionalidade ou um dominio** (22 Dez; vai em todos os pacotes):
  1. **Esqueleto:** procura no `kit.md` o esqueleto (nivel 5) que serve; a pagina e esse esqueleto + dados. Nao serve -> compoe um esqueleto novo no kit a partir das maiores pecas, com tudo de origem: `PathPage` (abre do botao, fecha para ele, caminho, <, volta como deixaste), movimento pela porta `UiMotion.Of`, toques pelo `TsTap`, rolar pelo `TsScroll`; so depois o usa a pagina.
  2. **Pecas:** dentro do esqueleto, a maior peca do kit que serve (nivel 4 antes de 3, 3 antes de 2); nunca a copia de uma peca numa pagina. Falta uma peca -> entra no kit primeiro, com a sua folha de opcoes.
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

# L2 code: Framework/Find/Runtime/Screen/Minimap/ (1 .cs; TileStories.Find)
the minimap driven by the result set

- MinimapView.cs -- The minimap: one dot per POI; a tap selects the nearest.

# L2 code: Framework/Services/Runtime/Ui/ (179 .cs; TileStories.Services.Ui)
assembly TileStories.Services.Ui (L2, namespace TileStories.Services): the UI shared by every domain, the theme and the panel kit

- Actions/ (3) the app's one action registry and the item list every host holds (design system kit)
- AssemblyInfo.cs -- The test assemblies read the shared UI's internal seams, as they read...
- Components/ (132) the component kit: one view per component, one USS per family, tokens only
- Cues/ (1) UiCueService: the six UI cues' sounds and haptics, the visitor's two switches
- Effects/ (6) the effects' player: UiEffectDriver, EffectHandle, the UiEffects facade
- Frames/ (0) Playful's 34 hand-drawn 9-slice frames (the Lab's SVGs as PNG, 200 px per unit)
- Motion/ (3) the shared enter and exit presets on the motion tokens (design system kit)
- Packs/ (1) Settings' Downloads area: the visit pack's size, state and one button (DownloadsView, Packs.uss)
- Path/ (3) the app's path: the line under a page's title, the list Your path history, the long press, their USS
- Screens/ (4) the page view, its foot-control slot and the world container's door (IWorldStage; the registries, the router port and PagePlace moved to Services/Runtime/Navigation, U-CL K10)
- Shared/ (8) the panel kit both UI systems use: PanelSettings, safe area, screen hit test, accessibility helpers, sprite and font key libraries
- Show/ (2) the app's one show-target registry and its node. Not the address type (Runtime/Show) nor a domain's resolver (its own Show/ folder)
- Theme/ (15) the theme: ThemeAsset, ThemeController, the generated USS and the .tss every panel loads

# L2 code: Framework/Services/Runtime/Resources/TileStories/Themes/ (0 .cs; TileStories.Services)
Theme.default.asset: the shipped theme (ThemeController loads TileStories/Themes/Theme.default)


# L2 design: the pack's kit parts (kit.md rows)

- TsIconButton: file ``Ui/Components/Buttons/TsIconButton.cs`` . block .ts-ibtn
- The Icon button: the kit's disc in a 48 pt target; the on-the-wall glyph lights it (CTA) by default (AT-124).
- options: Icon; Kind; Size; Context; OverMedia; Label; Named; Kinds: glass, solid, main, plain; Sizes: s, m, l; Contexts: chrome, field, head; Faces: balloon
- demo pages: Level4, Levels, Marks, MediaControls, Pages
- TsNotice: file ``Ui/Components/Messages/TsNotice.cs`` . block .ts-message
- A system notice or toast: the app speaking about itself.
- options: Words; Kind; Status; Sub; Icon; Compact; Wide; Stack; Below; Look; Kinds: system, toast; Statuses: info, warn, ok; Looks: disc, edge, tile
- demo pages: Level4, Marks, Pages, V12Page
- TsRoughFrame: file ``Ui/Components/Surfaces/TsRoughFrame.cs`` . block .ts-rough-frame
- Playful's hand-drawn part, painted past its box.
- options: Seed; TailAt; Tail; TailSide; Sides: bottom, top, left, right
- demo pages: -
- TsScroll: file ``Ui/Components/Page/TsScroll.cs`` . block .ts-scroll
- The page scroller: no bars, fades its cuts, glides, carries drags.
- options: FillPage; Centre
- demo pages: -
- TsScrollPage: file ``Ui/Components/Page/TsScrollPage.cs`` . block .ts-scroll-page
- The scroll page: a page body that scrolls inside its host.
- options: -
- demo pages: Pages
- TsSurface: file ``Ui/Components/Surfaces/TsSurface.cs`` . block .ts-surface
- TsSurface: the App tab's surfaces.
- options: Kinds: glass, solid, ink, well, stage, card, nested, bar, sheet, stack; Sizes: s, m, l; LevelSizes: s, m, l, round; Hues: about, stories, media, play, visit, guides, community, animate; Inks: about, stories, media, ...
- demo pages: Levels, Pages, V11Page, V12Page
- TsTap: file ``Ui/Components/Buttons/TsTap.cs`` . block -
- The kit's one tap answer: press look, cue, then the action.
- options: -
- demo pages: TapLooks

# L2 design: kit parts the Paths files use (83, most used first; reuse them, never copy)

- TsText, TsButton, TsNavBar, TsTopBar, TsChevron, TsIcon, TsPanel, TsSheet, TsAvatarButton, TsField, TsHalo, TsChip, TsReadAlong, TsVolume, SubRowView, TsLight, TsProgress, TsTimeline, TsPanelBar, TsSegmented, TsListRow, TsMediaFrame, TsPointMarker, EdgeIndicatorView (+59 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- TsText: file ``Ui/Components/Type/TsText.cs`` . block .ts-type
- A line of words in one type role, on its size token.
- options: Caps; Gold; Quiet; Lead; Words; Role; Weight; UnityBox; Italic; Ellipsis; Align; On; LeadRule; WallDot; Roles: display-xl, display, title, heading, body, open, label, lead, chip, caption, small, tab, eyebrow, stat, ...
- demo pages: Effects, Level4, Levels, Marks, MediaControls
- TsButton: file ``Ui/Components/Buttons/TsButton.cs`` . block .ts-btn
- The Button: main, tonal, glass, outline (hairline or bold), text, soft, positive or CTA.
- options: Words; Kind; Size; Icon; Full; Kinds: main, tonal, glass, outline, outline-bold, text, positive, cta; Sizes: s, m
- demo pages: Levels, Pages, Templates, V11Page, V12Page
- TsNavBar: file ``Ui/Components/Nav/TsNavBar.cs`` . block .ts-navbar
- The Navigation bar: one painted bar of items, one chosen.
- options: -
- demo pages: Level4, Pages, Templates, V11Page, V12Page
- TsTopBar: file ``Ui/Components/Page/TsTopBar.cs`` . block .ts-topbar
- The Top bar (AT-65/136/204/214): one 48 pt row, level 1's top band.
- options: -
- demo pages: Level4, Pages, Templates, V12Page
- TsChevron: file ``Ui/Components/Page/TsChevron.cs`` . block .ts-chevron
- The Chevron: Primary opens a panel or page, Secondary a row.
- options: Form; Direction
- demo pages: Levels, Pages, Templates, V12Page
- TsIcon: file ``Ui/Components/Icons/TsIcon.cs`` . block -
- One UI line icon, drawn with Painter2D at the look's icon stroke (times the look's --ts-icon-stroke-scale: Playful dark 0.8, AT-122).
- options: Key; Filled
- demo pages: MediaControls, Pages, Sheet
- TsPanel: file ``Ui/Components/Surfaces/TsPanel.cs`` . block .ts-panel
- The Panel: the container that wears a surface kind (TsSurface); lit (CTA), with its head.
- options: Kind; Size; Cta; Sizes: s, m, l
- demo pages: MediaControls, Pages, Templates, V11Page, V12Page
- TsSheet: file ``Ui/Components/Surfaces/TsSheet.cs`` . block .ts-sheet
- The Sheet: Peek, Half or Full with its grabber; the dock: free height, thin head.
- options: Title; Line; Stacked; GrabberOff; Fit; Side; HeadOff; Stops: peek, half, full
- demo pages: Pages, Sheet, Templates

# L2 test fixtures of AppShell, Guide, Wall, Media, Find, WallTime, TestKit: print harnesses and helpers (reuse them, never copy)

- MediaBestOfPrintsTests (AppShell), MediaPagePrints (AppShell), GalleryFixtures (Media), LabAppShellFixture (AppShell), LabComposeExpected (Wall), LabGuideFixture (Guide), LabSpotExpected (Wall), LabWallFixture (Wall), LabWallTimeFixture (WallTime), LabWorldExpected (Wall), MediaB1Options (AppShell), PanoramaFixture (Wall)
- MediaBestOfPrintsTests.cs (AppShell/Tests/PlayMode) -- Best of prints (Explicit; U-MD12c, MD-676 in U-MD4b): Best of, motion, wow, captions; TestEvidence/U-MD4b/<id>.png at x2; members: Restore, Prints_ExploreAll_Today, Prints_PropMediaG4, Prints_BestOf_AndWow, Prints_BestOf_Tablet, Prints_FourHighlights, Prints_Motion, Prints_ReduceMotion
- MediaPagePrints.cs (AppShell/Tests/PlayMode) -- U-CL-PROP-MEDIA: one way to print a Media page -- the look set as the visitor sets; members: Look, Wall, Leave, Fit, Shot
- GalleryFixtures.cs (Media/Tests/EditMode) -- The gallery tests' shared set and time (U-MD4a): a Years axis (1700 . 1755 . 1900; members: Time, Eras, Set, Stop, Moment
- LabAppShellFixture.cs (AppShell/Tests/EditMode) -- GENERATED by _compile_check/export_lab_appshell.js from the committed Lab (2026-12-03): do not edit; members: readonly
- LabComposeExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_compose.js from the committed Lab at b6799de: src/world/on-tap-compose.js (sha1 6bc017786646), src/world/on-tap.js; members: Parts, Bunches, Scrims, Depths, Arcs
- LabGuideFixture.cs (Guide/Tests/EditMode) -- The Lab's palace tour, its times and Azu's intro lines, for tests; members: T, TA, PalaceSteps, PalaceTimes, Time, IntroLines
- LabSpotExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_spot.js: what the Lab's own tapSpotSolve answers on fixed scenes (a 390 x 844; members: Scenes
- LabWallFixture.cs (Wall/Tests/EditMode) -- The Lab's own wall, as its Node tests read it (test13e reads src/world/places.js and src/world/zones.js; test11w,; members: Plane, Units, Places, Finds, Find, Section, T, Look

- Total 50412 bytes (budget 23771: one section 22000, each more 2500, + the rules block): WARNING over budget by 26641, nothing cut; biggest cards: L1 Wall 6553, app-tab rules 5947, L0 4529
