# Context: U-MD11 (generated: `python tools/ctx.py --round U-MD11`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/Card/Runtime/Blocks/Media": "6f90954c918e", "card:code:TileStories/Assets/Framework/Card/Runtime/Blocks/Visit": "436308994b6b", "card:code:TileStories/Assets/Framework/Card/Runtime/Elements": "c53dbda13b11", "card:code:TileStories/Assets/Framework/Card/Runtime/OnWall/World": "a4e5af7537b6", "card:code:TileStories/Assets/Framework/Card/Runtime/Show": "0097b9249291", "card:code:TileStories/Assets/Framework/Media/Runtime/Rules": "c3e479bda9ac", "card:code:TileStories/Assets/Framework/Media/Runtime/Show": "32ec45b6bbe0", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media": "f1e0bd5ad8eb", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page": "276cae9998a4", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Effects/Celebrate": "d22db4106081", "card:code:TileStories/Assets/Framework/TestKit/EditMode/Guards": "474509bf7a44", "card:code:TileStories/Assets/Framework/Wall": "38721eacc73b", "card:code:TileStories/Assets/Framework/Wall/Runtime/Panel/World": "1e4252c13b1c", "card:code:TileStories/Assets/Framework/Wall/Runtime/Rules/World": "349d9df0c849", "card:code:TileStories/Assets/Framework/Wall/Runtime/Show": "32f98ddfa03c", "card:data:app.world": "dd3801dbbbdf", "card:ed:1.2.5": "d6b15353fd89", "card:ed:1.2.6": "fda195711775", "card:ed:1.2.7": "0a93804eaafa", "card:ed:1.2.8": "d0318131df94", "card:ed:1.2.9": "13d0c6946fae", "card:ed:5.1": "d2ff70a1dfe1", "card:kit parts": "0af0a0e5c32c", "pack": "512951bb1582", "proj_guides/domains/media/_media.md#14": "b79b5e22b229", "proj_guides/domains/media/_media.md#15": "444b3c1a375e", "proj_guides/domains/media/_media.md#16": "aeb20716a99c", "proj_guides/domains/media/_media.md#17": "34c416c1e8d6", "proj_guides/domains/media/_media.md#19": "b54011fcdfba", "proj_guides/domains/media/_media.md#20": "9848f93eff24"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: proj_guides/domains/media/_media.md S14; proj_guides/domains/media/_media.md S15; proj_guides/domains/media/_media.md S16; proj_guides/domains/media/_media.md S17; proj_guides/domains/media/_media.md S19; proj_guides/domains/media/_media.md S20.
- Owners named: 36; names that resolve to nothing: 0.
- Bytes per card: L0 4599, rules 1771, L1 Media 4402, L1 Wall 6498, L1 AppShell 3503, L1 Guide 4106, L1 TestKit 1799, L1 Card 4751, kit 4453, app-tab rules 14219, code:Framework/Media/Runtime/Show 273, code:Framework/Services/Runtime/Ui/Effects/Celebrate 358, code:Framework/Wall 511, code:Framework/Wall/Runtime/Rules/World 2489, code:Framework/TestKit/EditMode/Guards 3875, code:Framework/Card/Runtime/Show 318, code:Framework/Card/Runtime/Blocks/Media 1283, code:Framework/Card/Runtime/Blocks/Visit 289, code:Framework/Card/Runtime/Elements 354, code:Framework/Card/Runtime/OnWall/World 211, code:Framework/Media/Runtime/Rules 546, code:Framework/Services/Runtime/Ui/Components/Media 330, code:Framework/Services/Runtime/Ui/Components/Page 424, code:Framework/Wall/Runtime/Panel/World 380, code:Framework/Wall/Runtime/Show 294, kit parts 2667, data:app.world 592, ed:1.2.5 7017, ed:1.2.6 1155, ed:1.2.7 719, ed:1.2.8 5396, ed:1.2.9 403, ed:5.1 663, kit parts in Paths 2620, test fixtures 2361, planned 111

# L0 project (always; 5 dimensions, one line a node; descend: `ctx.py --level L1 <Domain>`, `--level L2 <id>`)

## code `TileStories/Assets/Framework/<Domain>` (.cs files; ids `code:<path>`)
- Album (0; no asm) the album, keepsakes and What next (M11): today only its interface words
- AppShell (141; AppShell L15) the composition root: what names every owner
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
- Services (622; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (85; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
- Wall (383; Wall L4) the painted wall in AR: config, session, tracking, markers, selection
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

# L1 Wall (`Framework/Wall`; asm Wall L4 -> Data, Services, Services.Ui, Immersal.Core)

the painted wall in AR: config, session, tracking, markers, selection

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Wall/<folder>`)
- Dev/ (26) the wall's dev code and galleries (TileStories.DevTools by .asmref): the demo stages and preview grids (WallDemoHost), marker, cluster and orientation harnesses and scenes
- Dev/ClusterGallery/ (0) ClusterGalleryScene.unity: the Phase A cluster gallery
- Dev/MarkerGallery/ (0) MarkerGalleryScene.unity: the Phase A marker gallery, its backdrop and a reference screenshot [sub: Backdrops, Screenshots]
- Dev/OrientationGallery/ (0) OrientationGalleryScene.unity: the Phase A orientation gallery
- Editor/ (18) the wall's Editor tools (TileStories.Editor by .asmref): the cluster prefab wiring
- Runtime/ (181) assembly TileStories.Wall (L4, namespace TileStories.Wall)
- Runtime/Data/ (20) assembly TileStories.Data (L3, namespace TileStories.Data): the wall's config records, WallConfigData (the root) and the marker system's enums and flags; Find's and the card's Data/ join it by .asmref
- Runtime/FlatWall/ (1) the flat wall without AR (a phone without AR): its view [sub: World]
- Runtime/Lines/ (1) the wall's drawn lines: one line from a panel to its place (WorldLineView) [sub: World]
- Runtime/Markers/ (21) the marker pipeline: LODController and MarkerVisualSettings; World/ holds the uGUI marker views [sub: World]
- Runtime/OnTap/ (2) On tap: the float a tap on a place's marker opens on the wall. Not the card (Card) nor the Sub-row part (the kit's SubRowView) [sub: World]
- Runtime/Panel/ (24) the wall panel: any content put on the wall beside a place (world container) [sub: World]
- Runtime/Records/ (11) the Wall kit's plain records the rules read and answer (On tap, AR session, faces, sections, Wall Life); RulePurityTests scans them
- Runtime/Rules/ (74) pure: positions, palettes, hierarchy, orientation, overlap and displacement, visuals, clusters, selection alpha, status ramps, taxonomy names, the wall languages record read (WallLanguageRule) [sub: Copy, Faces, Geometry, OnTap, Sections, Session, Units, WallLife, World]
- Runtime/Selection/ (2) the tap selection: the event bus, the highlight controller
- Runtime/Session/ (7) WallSession (loads, localises and spawns a wall, raises its lifecycle events), its dev hook and its config loader [sub: Screen]
- Runtime/Show/ (1) the wall's show-target resolver (w: a place's marker). Not the registry (Services/Runtime/Ui/Show) nor the player (Guide/Runtime/Show)
- Runtime/Tracking/ (7) localisation (IWallTracker, Immersal, the Editor's mock tracker), the AR wall surface
- Runtime/WallData/ (7) the wall's data files in memory (`_6.3_M1_Data_Kit` steps 1-2): pure
- Runtime/WallLife/ (2) Wall Life: the effect director (EffectDirector) and its player over the rules
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Tests/ (158) the wall's tests
- Tests/EditMode/ (100) EditMode (TileStories.Editor.Tests by .asmref): config, markers, LOD, displacement, the LivingRoom scene wiring
- Tests/PlayMode/ (58) PlayMode (TileStories.Tests.Runtime by .asmref): real markers, LOD, displacement, clusters, selection, tracking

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
- EdgeIndicatorView, FullBalloonView, PathPage, SubRowView, TsButton, TsChevron, TsChip, TsComet, TsCommandRows, TsHalo, TsIcon, TsIconButton, TsIcons, TsItemPage, TsListRow, TsMark, TsMaskedImage, TsMaterial, TsMiniPlan, TsNotice, TsPanel, TsPictureLink, TsScroll, TsShowFrame, TsStatusDot, TsText, TsTextPanel, TsVolume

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
- Tests/ (69) the composition root's tests
- Tests/EditMode/ (28) EditMode (TileStories.Editor.Tests by .asmref): StaticState's resets
- Tests/PlayMode/ (41) PlayMode (TileStories.Tests by .asmref): the screens host and Start on the real scene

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
- EdgeIndicatorView, FullBalloonView, PageView, PathLineView, PathListView, ScrollPaper, SubRowArc, SubRowView, TsAnimatedIcon, TsAvatarButton, TsBackdrop, TsBadge, TsBubble, TsButton, TsChevron, TsChip, TsChoice, TsComet, TsCommandRows, TsDemoArc, TsDemoHand, TsDivider, TsDots, TsFade, TsField, TsFilterPanel, TsGlassSource, TsGlint, TsHalo, TsIcon, TsIconButton, TsIcons, TsIllustration, TsItemPage, TsLight, TsListRow, TsLiveGround, TsMaskedImage, TsMaterial, TsMediaFrame, TsMini, TsMiniPlan, TsNavBar, TsNotice, TsOpenRow, TsPanel, TsPanelBar, TsPeriodKey, TsPressable, TsProgress, TsReadAlong, TsRoughFrame, TsScreen, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStatusDot, TsSurface, TsSwitch, TsTap, TsText, TsTiles, TsTimeline, TsTopBar, TsTransport, TsVoiceRecorder, TsVoiceWave, TsVolume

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
     | Superficie (`Surface (flush on the wall)`: ordem interna fixa mapa < entao e agora < hora do dia < repintar < remendo < animacao plana < moldura de destaque < See through; reservada) | superficie (-60...-32, passo 4) | `SeeThroughView` (`PictureQuadContent`, U-WC2-6b); a chegar: Wall Life K1/K2, `WallHighlightView` | -- | `wall.life` | desvanece | fora da escada |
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

# L2 code: Framework/Media/Runtime/Show/ (1 .cs; TileStories.Media)
Media's show-target resolver (m:, d:, p: addresses). Not the registry (Services/Runtime/Ui/Show)

- MediaShowTargets.cs -- Media's show targets (MD-411, 425; the empty extension point U-DC15 left): the...

# L2 code: Framework/Services/Runtime/Ui/Effects/Celebrate/ (1 .cs; TileStories.Services.Ui)
The Celebration's layer (CelebrateEffect): Premium's gold seal, Playful's confetti, the still form; played through UiEffects.Play's Celebrate role (U-MD2b).

- CelebrateEffect.cs -- The celebrations' one drawing: snap Rim, Seal, Burst; goal Stars, Medal, Confetti.

# L2 code: Framework/Wall/ (383 .cs; no assembly)
the painted wall in AR: config, session, tracking, markers, selection

- Dev/ (26) the wall's dev code and galleries (TileStories.DevTools by .asmref): the demo stages and preview grids (WallDemoHost), marker, cluster and orientation harnesses and scenes
- Editor/ (18) the wall's Editor tools (TileStories.Editor by .asmref): the cluster prefab wiring
- Runtime/ (181) assembly TileStories.Wall (L4, namespace TileStories.Wall)
- Tests/ (158) the wall's tests

# L2 code: Framework/Wall/Runtime/Rules/World/ (26 .cs; TileStories.Wall)
pure rules of pieces on the wall and screen: who gives way, scale, panel keep and turn, edge guide, the mascot's spot

- AzuWorldSpot.cs -- DC-178, DC-197, DC-199, LY2-08 (the Lab's world/guide-button.js azHomeBox, mascot/walk.js azWallStand): - his...
- EdgeGuideRule.cs -- Guiding to the place: one mechanism for a place off screen.
- PieceFrameRule.cs -- A world photo's or video's frame: its bands and its light.
- PieceTransformRule.cs -- Handling a laid piece: turn, size, depth, the move arrows, limits, magnets.
- PlaceGroupRule.cs -- A place's state decides what each of its children shows.
- PriorityLadder.cs -- The one ladder of who gives way to whom when pieces meet...
- ScreenScale.cs -- The one conversion between the wall's centimetres, metres and the flat frame's...
- SeeThroughRule.cs -- See through, pure: who offers it, where a point falls.
- SnapAidRule.cs -- Placing a piece: one overlap snap rule, each step's aids.
- WallPanelKeepRule.cs -- The wall panel's kept spot: solved once, then held as an offset...
- WallPanelTurnRule.cs -- How far a class's piece turns toward the camera when the phone...
- WallPlanRule.cs -- The wall plan from above: segments, places, viewer, cone, seen, seat.
- WorldArrangeRule.cs -- Several pieces at once: a gallery wall in the free area's points.
- WorldBudgetRule.cs -- How many pieces the wall holds at once, by verb (MD-196).
- WorldClassResolver.cs -- World class, snap, lost wall wait, flights, fill, handling, arrange, by level.
- WorldDepth.cs -- How far each world thing stands in front of the wall.
- WorldFlyRule.cs -- A piece's flight between the screen and the wall (MD-329).
- WorldKeepRule.cs -- Who stays in the world when there is no room.
- WorldLineRule.cs -- The line's shape (WP-59, OT-59; the Lab's wall-panel.js tcpPath, tcpBez, tcpCoil; plan...
- WorldMatchRule.cs -- The item's spot from point pairs, item to wall and back U-WC2-6...
- WorldMediaRule.cs -- How a media sits in the world: verb and spot.
- WorldPrintRule.cs -- The printer: a picture leaves the dock and returns (MD-195/325).
- WorldShowFrameRule.cs -- The Show frame on the wall: a target's 4 corners seen in...
- WorldSizeRule.cs -- How big a piece is on the screen: its real size on...
- WorldSpotRule.cs -- Where a panel stands on the wall: the one free-side solver (the...
- WorldStackRule.cs -- The world's one draw order: distance from the wall, then bands.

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

# L2 code: Framework/Card/Runtime/Show/ (1 .cs; TileStories.Card)
the card's show-target resolver (poi:, s:, b: addresses for the guide's shows). Not the show registry or player (Services/Runtime/Ui/Show, Guide/Runtime/Show)

- CardShowTargets.cs -- The card's show targets: places, sections, blocks, pictures, areas.

# L2 code: Framework/Card/Runtime/Blocks/Media/ (11 .cs; TileStories.Card)
the Media family: kinds, views and their .uss

- BeforeAfterBlockView.cs -- The before_after block (_3.1 Tier 2), slider: the kit's compare frame (TsCompare,...
- BuiltInBlocks.Media.cs -- The media family: the point's pictures -- a gallery, a before /...
- GalleryBlockView.cs -- The gallery block (_3.1 Tier 2): the POI's pictures in one of...
- GalleryMediaLook.cs -- The Gallery's media looks (MD-141, 142, 156, 319, 602; md-25): drawn from...
- HotspotImageBlockView.cs -- The hotspot_image block (_3.1 Tier 2 group B): one picture with spots...
- Media.uss -- The media family's looks (_3.1 Tier 2) and the card's picture parts:...
- ModelTurntableBlockView.cs -- The model_3d block (_3.1 step 10A.2b.3, Display Takeover in 10A.3.1; everything the...
- PanoramaBlockView.cs -- The panorama_360 block (_3.1 step 10A.4; everything the stage, the teaser and...
- PreviewBlockView.cs -- What model_3d and panorama_360 share (_3.1 step 10A.4; first built as the...
- VideoBlockView.cs -- The video block (_3.1 Tier 4, step 9B).
- VideoPanel.cs -- One video player drawn on the card (_3.1 step 9B), shared by...
- ZoomImageBlockView.cs -- The zoom_image block (_3.1 Tier 2), pinch: one picture in a frame...

# L2 code: Framework/Card/Runtime/Blocks/Visit/ (5 .cs; TileStories.Card)
the Visit family: kinds, views and their .uss

- RelatedBlockView.cs -- The related block (_3.1 Tier 2 group B): other points worth seeing...
- (5 more: `ctx.py --level L2 code:Framework/Card/Runtime/Blocks/Visit`)

# L2 code: Framework/Card/Runtime/Elements/ (28 .cs; TileStories.Card)
the composed blocks' elements: UI Toolkit pieces that draw on ANY panel, their element views and Components.uss

- CarouselElement.cs -- The carousel element (_3.3 R14.2, the P4.4b review's App Store style): a...
- (29 more: `ctx.py --level L2 code:Framework/Card/Runtime/Elements`)

# L2 code: Framework/Card/Runtime/OnWall/World/ (1 .cs; TileStories.Card)
the card on the wall's world-space views

- CardOnWallView.cs -- The card on the wall (WP-01..08, WP-106, WP-110 "tablet + Mini"; the...

# L2 code: Framework/Media/Runtime/Rules/ (52 .cs; TileStories.Media)
Media's pure rules (no Unity objects, EditMode-testable): playback, frames, commands, points, gallery, timeline, kit. Not views (Page/) nor state (Service/)

- AnimationViewRule.cs -- Animate in place on the item page (MD-116, 139, 140, 153, 559),...
- PlaybackRule.cs -- One playback at a time (MD-27, MD-364), pure.
- ZoomPanRule.cs -- The zoom rules (_3.1 Tier 2; Media since MD-530, its lowest owner:...
- (44 more: `ctx.py --level L2 code:Framework/Media/Runtime/Rules`)

# L2 code: Framework/Services/Runtime/Ui/Components/Media/ (9 .cs; TileStories.Services.Ui)
the Media frame and TsMaskedImage (its UI Shader Graph), their family USS

- TsPictureLink.cs -- The Picture link: a link to a media item, picture first.
- (9 more: `ctx.py --level L2 code:Framework/Services/Runtime/Ui/Components/Media`)

# L2 code: Framework/Services/Runtime/Ui/Components/Page/ (20 .cs; TileStories.Services.Ui)
the page parts: head, Item bar, Chevron, Point marker, Empty, their tokens and USS

- ItemFullRule.cs -- The item page's full view, pure (MD-72, 286, 529; U-KIT-ITEM).
- ItemSeeThroughRule.cs -- The item page's See through key and its ruler, pure.
- (19 more: `ctx.py --level L2 code:Framework/Services/Runtime/Ui/Components/Page`)

# L2 code: Framework/Wall/Runtime/Panel/World/ (24 .cs; TileStories.Wall)
the scene side: WorldLayer (band, rows, world.json, inert, budget), PlaceWorldGroup (a place's state, its one panel), WallPanelView, WallPanel.uss

- SeeThroughView.cs -- See through: an item's picture on its own place, translucent.
- (24 more: `ctx.py --level L2 code:Framework/Wall/Runtime/Panel/World`)

# L2 code: Framework/Wall/Runtime/Show/ (1 .cs; TileStories.Wall)
the wall's show-target resolver (w: a place's marker). Not the registry (Services/Runtime/Ui/Show) nor the player (Guide/Runtime/Show)

- WallShowTargets.cs -- The wall's show targets: a place's marker (w:) and areas inside it.

# L2 design: the pack's kit parts (kit.md rows)

- EdgeIndicatorView: file ``Ui/Components/Edge/EdgeIndicatorView.cs`` . block .ts-edge-indicator
- The screen's edge a line leaves by, drawn for Helpers.
- options: Icon; Angle; RunLength; EdgeLight
- demo pages: Helpers, TapLooks, V12Page
- TsCommandRows: file ``Ui/Components/Page/TsCommandRows.cs`` . block .ts-commands
- The Command rows: an item's two floors of commands (AT-208, MD-475/476).
- options: Form; Fill; Folded
- demo pages: Level4, Pages, V12Page, DemoWorldStage
- TsItemBar: file ``Ui/Components/Page/TsItemBar.cs`` . block .ts-itembar
- The Item bar: a bar panel holding the Guide, the list's thumbs (media thumbs, a badge mark), the open one ringed, "n of N".
- options: -
- demo pages: Pages, V12Page
- TsItemPage: file ``Ui/Components/Page/TsItemPage.cs`` . block .ts-item-page
- The item page skeleton (U-KIT-ITEM, level 5): one item over a PageView.
- options: -
- demo pages: ItemPage
- TsListRow: file ``Ui/Components/Lists/TsListRow.cs`` . block .ts-row
- A list row: icon, words, a line and a trailing part.
- options: Chosen; ChosenPlain; ShowPressed; ShowFocus; Words; Bare; WallDot; Line; Icon; IconWell; Expanded; About; Progress
- demo pages: Level4, Pages, Sheet, TapLooks, Templates
- TsNotice: file ``Ui/Components/Messages/TsNotice.cs`` . block .ts-message
- A system notice or toast: the app speaking about itself.
- options: Words; Kind; Status; Sub; Eyebrow; Icon; Compact; Wide; Stack; Column; Below; Look; Kinds: system, toast; Statuses: info, warn, ok; Looks: disc, edge, tile
- demo pages: Level4, Marks, Pages, V12Page
- TsPanel: file ``Ui/Components/Surfaces/TsPanel.cs`` . block .ts-panel
- The Panel: the container that wears a surface kind (TsSurface); lit (CTA), with its head.
- options: Kind; Size; Cta; Sizes: s, m, l
- demo pages: Helpers, MediaControls, Pages, Templates, V11Page
- TsPictureLink: file ``Ui/Components/Media/TsPictureLink.cs`` . block .ts-plink
- The Picture link: a link to a media item, picture first.
- options: Picture; Tag; Words
- demo pages: Pages, TapLooks
- TsReadAlong: file ``Ui/Components/Type/TsReadAlong.cs`` . block -
- The read-along: lights the words being said in any text.
- options: -
- demo pages: Pages, V11Page
- TsSlider: file ``Ui/Components/Controls/TsSlider.cs`` . block .ts-slider
- The Slider: Unity's Slider on the theme's tokens, with marks.
- options: Words; Value; ValueHidden
- demo pages: Pages, V12Page
- TsTransport: file ``Ui/Components/Mini/TsTransport.cs`` . block .ts-transport
- The transport: one owner of the play, pause, seek and stop keys.
- options: Sizes: s, m
- demo pages: Level4, Pages, V12Page

# L2 data: app.world = `Apps/<Wall>/Data/app/world.json` (record AppWorldDocument; owner Wall; scope App) > placing.snap_overlap

- type `AppWorldDocument` (Wall/Runtime/Data/WorldData.cs): fields turn_mode, turn_cap, size_cm, size_min, size_max, size_open_cm, follow, pinch_max, hide, line_cm, lift_cm, guide_squeeze_m, guide_burst_m, IsEmpty, panel, azu, marker, label, line, patch, object3d, IsEmpty, snap_overlap, hold, keep_share, back_share, IsEmpty, fade_after_s, ask_after_s, found_s
- Editor rows on it: 1.2.8 Placing hints > Snap from (overlap) (`D.app.world.placing.snap_overlap`)

# L2 editor: 1.2.5 Level 4 . Components [decided] -- level 4: the bars and rows (top bar, search, filters, sub-row, command rows, navigation) and the...
unity: ComponentPicks (theme picks --ts-cmp-*, valores.md) worn by TsSurface.Wear; TsTopBar, TsFilterPanel, SubRowView, TsTimeline, TsCommandRows, TsTransport, TsNavBar; sizes --ts-navbar-*, --ts-commands-*; ComponentPicks.MessageTokens (theme picks --ts-cmp-*, valores.md) worn...

- Top bar, fade below the content [row, decided] -- How far the top bar's one gradient reaches below its last row...
- Top bar discs [row, decided] -- The top bar's discs (close, back, map, the right-hand buttons) at rest:...
- Search bar [row, decided] -- The search bar over the camera: its surface. Pick a surface per...
- Search discs [row, decided] -- The discs beside the search bar at rest: their surface. Pick a...
- Filters panel, body [row, decided] -- The filters panel's outer body (its title above the inner box). Pick...
- Filters panel, inner box [row, decided] -- The filters panel's inner box: the segmented control, the kinds, the periods...
- Page panel over the wall [row, decided] -- A page's panel over the wall (a Media item's plate and panel):...
- Sub-row, body [row, decided] -- The sub-row's body under a card's bar. Pick a surface per theme...
- Sub-row, period well [row, decided] -- The well that holds the period keys, in the sub-row and in...
- Sub-row, day line [row, decided] -- The second line under the chosen period key (its days), in the...
- Command rows, item tier [row, decided] -- The upper tier that holds the item's own commands (play, back, forward)....
- Command rows, item tier height [row, decided] -- The upper tier's height, in points.
- Command rows, disc size [row, decided] -- The size of the command discs, in points.
- Command rows, play size [row, decided] -- The size of the play disc, in points.
- Command rows, lower row height [row, decided] -- The lower row's height, in points.
- Command rows, call to action size [row, decided] -- The size of the call-to-action disc at the lower row's end, in...
- Command rows, gap [row, decided] -- The gap between the two tiers, in points.
- Navigation, body [row, decided] -- The body of the navigation bars (the main bar and the card's...
- Navigation, bar height [row, decided] -- The navigation bar's height, in points.
- Navigation, chosen disc [row, decided] -- The chosen item's disc, in points.
- Navigation, icon size [row, decided] -- An item's icon, in points.
- Navigation, guide size [row, decided] -- The guide's picture in the card's bar, in points.
- Navigation, highlight rise [row, decided] -- How far the highlight disc rises above the bar, in points.
- Navigation, highlight size [row, decided] -- The highlight disc's size, in points.
- Navigation, cradle half-width [row, decided] -- Half the width of the cradle the bar sinks into under the...
- Navigation bar . Deformation [row, decided] data `D.app.components.navBar.depth` -- How the bar's edge bends under the chosen button, from -1 to...
- Navigation bar > Highlight [row, decided] data `D.app.components.navBar.highlight` -- One button can be lit as the more important one: a disc...
- Navigation bar > Highlight look [row, decided] data `D.app.components.navBar.hiLook` -- Lit and raised (recommended): the lit disc stands a little higher than...
- Sub-row > Well [row, decided] data `D.app.components.wellLook` -- The look of the open Sub-row's well: Raised (the default: the lightest...
- Sub-row > Period keys [row, decided] data `D.app.components.periodLook` -- The look of the period keys over the time dots: Raised (the...
- Demo screen [row, decided] -- Opens the App tab's demo screen for bars and rows (the top...
- Components page [row, decided] -- Opens the page of the bars and rows the demo screen lacks...
- Top bar, with filters [row, decided] -- Opens the top bars page in the Game view, in the four...
- Notice plate [row, decided] -- The system notice's plate (an app state: offline, storage full, a download...
- Toast plate [row, decided] -- A short message's plate, the one that shows for a moment and...
- Guide panel body [row, decided] -- The Guide panel's body, around the guide's words, its chips and its...
- Guide panel chips [row, decided] -- The suggestion chips on the Guide panel (TRY ASKING). Pick a surface...
- Chat: visitor bubble [row, decided] -- The visitor's bubble in the guide's chat. Pick a surface per theme...
- Chat: Azu bubble [row, decided] -- The guide's bubble in the chat; the phrase being read lights up...
- Choice card [row, decided] -- A choice card the visitor has not chosen. Pick a surface per...
- Choice card chosen [row, decided] -- A choice card once chosen. Pick a surface per theme and mode;...
- Mini body [row, decided] -- The guide's mini player: the small bar that stays while the visitor...
- Transfer plate [row, decided] -- A transfer's plate: a download or an upload with its progress. Pick...
- Transfer action [row, decided] -- The Transfer's one action (Download, Try again, Remove). Pick a surface per...
- Balloon body [row, decided] -- The On-tap balloon's body; its colour comes from the place's group. Pick...
- Balloon label tape [row, decided] -- The tape the balloon's name sits on. Pick a surface per theme...
- Pin face [row, decided] -- Derived, not a surface: a pin's face takes its group's one hue;...
- Open row plate [row, decided] -- An open row's plate: a row that opens in place to show...
- Animate icon disc [row, decided] -- The disc under an Animate icon over the wall. Pick a surface...
- Toast and banner > App-state notices [row, decided] data `D.app.components.message.notice` -- How a notice about the app itself looks (offline, a slow network,...
- Aurora [row, decided] data `D.app.materials.glass.aurora` -- On (the default) . Off: the guide's Live panels carry slow lights...
- Live light [row, decided] -- How the guide's Live panels move: Comet (a gold light runs round...
- Messages page [row, decided] -- Opens the App tab's page of messages and the guide (the notice,...
- Direction chevrons, run length [row, decided] data `D.app.helpers.run_length` -- How many chevrons light one after the other in the direction run...
- Edge light [row, decided] data `D.app.helpers.edge_light` -- The gold light at the screen's edge where the direction run points....
- Helpers page [row, decided] -- Opens the Helpers page in the Game view, in the four looks:...
- Pointer arrow [row, decided] -- Shows the 3D pointer arrow on the running wall in its eight...
- Visitor figure [row, decided] -- Each press shows the next way of the visitor figure on the...
- Visitor figure, size [row, decided] data `D.app.helpers.figure_size` -- The visitor figure's height on the screen, the same at any distance:...
- Move arrows [row, decided] -- Each press shows the selected piece's move arrows from the next view...
- Wall highlight [row, decided] -- Each press shows a region on the wall by the App tab's...

# L2 editor: 1.2.6 Level 5 . Pages and templates [decided] -- six generic skeletons a page picks: each its zones (a pick of 1.2.5 / 1.2.2, On...
unity: TsScreen forms page/paper/sheet/over (Kit/Page/TsScreen) + PageView; gallery TplSheet/TplFull/TplList/TplForm/TplAr

- Templates [list, decided] data `D.app.templates` -- Sheet page, Full page with hero, List page, Carousel page, Form page,...
- Item page > Item bar [row, decided] data `design.json > templates.item_page.item_bar` -- Where the item page's Item bar stands: Bottom (in the card bar's...
- Map [row, later] -- A shared map component (moved up from 4.3's element look); waits on...
- Demo screen [row, decided] -- Opens a level-5 page template (sheet, full page, list, form, AR screen)...
- Item block, smallest [row, decided] -- The item block's smallest height on an item page, in cm on...
- Panel, hides under [row, decided] -- Let go with the description panel lower than this, in cm, and...
- Magnet reach [row, decided] -- Let go this near the item's natural base, in cm, and the...
- Item page demo [row, decided] -- Opens the item page skeleton with demo data in the Game view,...

# L2 editor: 1.2.7 Effects and motion [decided] -- the shared library: motion, sound and haptic presets with their Reduce Motion forms, each role's default...
unity: UiMotion.Enter/Exit(el, preset); MotionService; UiCueService + IHaptics over app/design.json cues (UiCueSettings)

- Snap in place [row, decided] data `D.app.helpers.celebrate.snap` -- What a piece does when it lands in its place on the...
- Game goal [row, decided] data `D.app.helpers.celebrate.goal` -- What a game shows when a level or a game is done....
- Celebration page [row, decided] -- Opens the Celebration page in the Game view, in the four looks:...
- Play a form [row, decided] -- Plays one form on the running wall: a snap form lays a...

# L2 editor: 1.2.8 In the world [decided] -- every piece placed on the wall: the general rules, the classes, guiding to its place; who...
unity: AppWorldDocument (app/world.json, family world, App scope) + WorldClasses + WorldClassResolver (Wall/Runtime/Rules/World); EdgeGuideRule (WC-U2)

- Screen band margin [row, decided] data `D.app.world.band.margin` -- The free band every piece keeps inside: the screen less this margin,...
- Turn, at most (default) [row, decided] data `D.app.world.turn.cap` -- The cap every capped piece takes unless its class or its own...
- Under an open control (default) [row, decided] data `D.app.world.hide` -- What a piece does under an open control unless its class or...
- Classes > Wall panel [row, decided] data `D.app.world.classes.panel` -- A row of the classes table, collapsed (the class, who declares it,...
- Classes > Azu + balloon [row, decided] data `D.app.world.classes.azu` -- A row of the classes table, collapsed (the class, who declares it,...
- Classes > Marker [row, decided] data `D.app.world.classes.marker` -- A row of the classes table, collapsed (the class, who declares it,...
- Classes > Label [row, decided] data `D.app.world.classes.label` -- A row of the classes table, collapsed (the class, who declares it,...
- Classes > Line [row, decided] data `D.app.world.classes.line` -- A row of the classes table, collapsed (the class, who declares it,...
- Classes > Patch [row, decided] data `D.app.world.classes.patch` -- A row of the classes table, collapsed (the class, who declares it,...
- Classes > 3D object [row, decided] data `D.app.world.classes.object3d` -- A row of the classes table, collapsed (the class, who declares it,...
- Guiding to the place > Squeezed from [row, decided] data `D.app.world.guide.squeeze_m` -- Its place off the screen this far on the wall from its...
- Guiding to the place > Bursts at [row, decided] data `D.app.world.guide.burst_m` -- This far it bursts into the small panel at that edge: photo...
- At once > Overlap . Overlap at most [row, decided] data `D.app.world.arrange.overlap` -- Several floating pieces make a gallery wall in the camera's free area:...
- At once > Layers apart [row, decided] data `D.app.world.arrange.step_cm` -- The first floating piece sits 10 cm off the wall; the others...
- At once > Smallest on screen [row, decided] data `D.app.world.arrange.min_cm` -- No floating piece is drawn smaller than this on the screen, on...
- At once > At most [row, decided] data `D.app.world.arrange.at_most` -- The most floating pieces out at once, whatever the screen; how many...
- Placing hints > Snap from (overlap) [row, decided] data `D.app.world.placing.snap_overlap` -- A piece snaps into its place on the wall once it covers...
- Placing hints > After it snaps [row, decided] data `D.app.world.placing.hold` -- What a snapped piece does when the visitor turns the phone away....
- Placing hints > Lets go under . Comes back at [row, decided] data `D.app.world.placing.keep_share` -- For a piece that follows the visitor: it lets go of its...
- Handling > Size range [row, decided] data `D.app.world.handling.size_min` -- How small and how big the visitor can make a laid piece...
- Handling > Turn speed [row, decided] data `D.app.world.handling.turn_deg_cm` -- How fast two fingers dragged over a piece tilt it, like rolling...
- Handling > Tilt at most [row, decided] data `D.app.world.handling.tilt_max` -- How far a flat picture can tilt away from the wall's plane....
- Handling > Magnets [row, decided] data `D.app.world.handling.magnet` -- Near its automatic place, size and turn, a piece is pulled back...
- Handling > Controls hide after [row, decided] data `D.app.world.handling.controls_hide_s` -- A tap on a piece shows its controls around it (close, size,...
- Handling > Depth range [row, decided] data `D.app.world.handling.depth_behind_m` -- How far the move arrows take a piece behind the wall and...
- Handling > Move arrows hide after [row, decided] data `D.app.world.handling.gizmo_hide_s` -- The piece's move button opens three pairs of arrows; a tap elsewhere...
- Off the wall > Fades after [row, decided] data `D.app.world.off_wall.fade_after_s` -- How long the wall must be really lost before its content fades:...
- Off the wall > Ask after [row, decided] data `D.app.world.off_wall.ask_after_s` -- How long the wall must be really lost (the localiser no longer...
- Off the wall > Found notice for [row, decided] data `D.app.world.off_wall.found_s` -- How long the green notice "Wall found. AR is working again." stays...
- Off the wall > Wall plan after [row, decided] data `D.app.world.off_wall.plan_after_s` -- How long the whole wall must stay out of the free area...
- Flight > Switch [row, decided] data `D.app.world.fly.switch_ms` -- The flight of a piece between the screen and the wall when...
- Flight > Item to item [row, decided] data `D.app.world.fly.item_ms` -- The flight from one item's piece to the next on the wall....
- Flight > Printer [row, decided] data `D.app.world.fly.print_ms` -- The printer's flight: a picture leaves the dock's top edge tilted as...
- Visitor position > Fills the screen [row, decided] data `D.app.world.standing.fill` -- The share of the screen a piece should fill when the visitor...
- Who uses it and what it changes [view, decided] -- Read only: each client (On tap, the card on the wall and...

# L2 editor: 1.2.9 Media kit [decided] -- how media open, show and play in every place: the gallery, the item page, Animate; who...
unity: AppMediaDocument (app/media.json, family app.media), MediaKitRule (Media/Runtime/Rules), MediaKitRows (Media/Editor)

  - Full screen commands [row, decided] data `D.app.media.item.full_controls_s` -- In full screen the commands show for this long after a tap,...

# L2 editor: 5.1 All media [decided] -- every record, the one home of each, with its audits
unity: MediaRecord (Media/Runtime/Data) . rows MediaRecordRows (Media/Editor) . Details = RegionDrawer (PoiEditor/Editor/Places, U-DC16) . Depicts = TimeTagPicker (WallTime/Editor)

  - In the world [row, decided] data `D.media[].world` -- How it shows on the wall: Fit (on its place, aligned), Float...
  - Size in the world [row, decided] data `D.media[].world.width_cm` -- Its real width in the world when it floats (the height comes...
  - Frame in the world [row, decided] data `D.media[].world.frame` -- Whether it shows the frame round it in the world, to tell...

# L2 design: kit parts the Paths files use (89, most used first; reuse them, never copy)

- TsIcons, TsText, TsIconButton, TsButton, TsNavBar, TsTopBar, TsDivider, TsIcon, TsSurface, TsPanelBar, TsChevron, TsChip, TsField, TsAvatarButton, TsSheet, TsHalo, TsSegmented, SubRowView, TsScreen, TsTap, TsProgress, TsTimeline, TsVolume, TsLight (+65 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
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

# L2 test fixtures of Media, Wall, AppShell, Guide, TestKit, Card: print harnesses and helpers (reuse them, never copy)

- CardBodyPrintsSceneTests (Card), CardTimelinePrintsSceneTests (Card), MediaBestOfPrintsTests (AppShell), MediaPagePrints (AppShell), CardGalleryChecks (Card), GalleryFixtures (Media), LabAppShellFixture (AppShell), LabComposeExpected (Wall), LabGuideFixture (Guide), LabSpotExpected (Wall), LabWallFixture (Wall), LabWorldExpected (Wall), MediaB1Options (AppShell), PanoramaFixture (Wall), PreviewPixels (Card), WorldSceneStage (Wall)
- CardBodyPrintsSceneTests.cs (Card/Tests/PlayMode) -- U-DC24 prints on the real LivingRoom scene: the painting's card body at Full against the LY2; members: Restore, Prints_K8CardBar, Prints_EveryBlockKind, Prints_Body_Phone_FourLooks, Prints_LifeDotTap_Phone, Prints_Body_Formats
- CardTimelinePrintsSceneTests.cs (Card/Tests/PlayMode) -- The card's Stories timeline blocks printed before and after TsTimeline (U-MD5b); members: Restore, Prints_StoriesTimeline
- MediaBestOfPrintsTests.cs (AppShell/Tests/PlayMode) -- Best of prints (Explicit; U-MD12c, MD-676 in U-MD4b): Best of, motion, wow, captions; TestEvidence/U-MD4b/<id>.png at x2; members: Restore, Prints_ExploreAll_Today, Prints_PropMediaG4, Prints_BestOf_AndWow, Prints_BestOf_Tablet, Prints_FourHighlights, Prints_Motion, Prints_ReduceMotion
- MediaPagePrints.cs (AppShell/Tests/PlayMode) -- U-CL-PROP-MEDIA: prints a Media page in a look on a wall The look set as the; members: Look, Wall, Leave, Fit, Shot
- CardGalleryChecks.cs (Card/Tests/PlayMode) -- The generic Phase A checks of ONE block entry on the gallery card (_3.1 section 7,; members: OnePixel, Render, PixelAt, PixelExactlyAt, ScreenPixel, ShowEntry, SettledBlock, AssertBlockEntry
- GalleryFixtures.cs (Media/Tests/EditMode) -- The gallery tests' shared set and time (U-MD4a): a Years axis (1700 . 1755 . 1900; members: Time, Eras, Set, Stop, Moment
- LabAppShellFixture.cs (AppShell/Tests/EditMode) -- GENERATED by _compile_check/export_lab_appshell.js from the committed Lab (2026-12-03): do not edit; members: readonly
- LabComposeExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_compose.js from the committed Lab at b6799de: src/world/on-tap-compose.js (sha1 6bc017786646), src/world/on-tap.js; members: Parts, Bunches, Scrims, Depths, Arcs

# Planned, named by the pack (not on disk yet: `novo:` names; settings keys until U-SETTINGS)

- novo:TsDialog

- Total 89310 bytes (budget 36271: one section 22000, each more 2500, + the rules block): WARNING over budget by 53039, nothing cut; biggest cards: app-tab rules 14219, ed:1.2.5 7017, L1 Wall 6498
