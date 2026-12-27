# Context: U-HEALTH (generated: `python tools/ctx.py --round U-HEALTH`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes": "f96c0004d572", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components": "2af7f9149993", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light": "4678868ba78d", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Effects/Comet": "2ef6f9222b07", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Screens": "445c7012715d", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Theme": "2acb6f9c3494", "card:ed:1.2.5": "bac33bae752d", "card:kit parts": "ce75962dd447", "pack": "0d676510e7c0", "proj_guides/domains/app-tab/_app-tab.md#10": "c09b65e2073e"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: proj_guides/domains/app-tab/_app-tab.md S10.
- Owners named: 10; names that resolve to nothing: 0.
- Bytes per card: L0 4599, rules 1771, L1 TestKit 1822, L1 AppShell 3503, L1 Media 4402, L1 Card 4759, L1 Wall 6494, L1 WallTime 2248, L1 PoiEditor 3748, L1 Guide 4106, L1 Find 1757, code:Framework/Services/Runtime/Ui/Components/Surfaces/Light 668, code:Framework/Services/Runtime/Ui/Effects/Comet 373, code:Framework/Services/Runtime/Ui/Screens 806, code:Framework/Services/Runtime/Ui/Components 2661, code:Framework/Services/Runtime/Ui/Theme 1119, code:Framework/Services/Runtime/Resources/TileStories/Themes 195, kit parts 1750, ed:1.2.5 8071, kit parts in Paths 2630, test fixtures 2411

# L0 project (always; 5 dimensions, one line a node; descend: `ctx.py --level L1 <Domain>`, `--level L2 <id>`)

## code `TileStories/Assets/Framework/<Domain>` (.cs files; ids `code:<path>`)
- Album (0; no asm) the album, keepsakes and What next (M11): today only its interface words
- AppShell (143; AppShell L15) the composition root: what names every owner
- Card (431; Card L8) the card: sheet, blocks, elements, navigation, media viewers, audio, video, preview, AR placement
- DevTools (27; DevTools) assembly TileStories.DevTools (Editor and development builds only, namespace TileStories.DevTools): the...
- Feedback (24; Feedback L14) consent, opinion and corrections, the study's surveys (M13): the questionnaire engine, its rules and words
- Find (40; Find L7) the one finder: the search index, query state, filter, results and the minimap
- Games (0; no asm) the wall's games (M7): today only its interface words
- Geo (4; Geo L6) the city and its map layers (M9); since M4 the wall's georeference record (geo.json) and its site handed...
- Guide (87; Guide L9) the guide (_6.10_Guide_Kit; born in M1 with one tour step): the tour, its voice packs; later the dock, the...
- Media (177; Media L7) the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's...
- PoiEditor (253; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (625; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (89; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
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

# L1 TestKit (`Framework/TestKit`; asm Editor.Tests -> Editor, Tests.Runtime, Card, WallTime, Media, Geo, Guide, Feedback, Find, Wall, Data, Services.Ui, Services, LookKit, AppShell, DevTools)

the test assemblies' homes: shared fixtures and the architecture guards

## code folders (.cs files; line = what it holds, what does not go there; ids `code:TestKit/<folder>`)
- EditMode/ (66) assembly TileStories.Editor.Tests: the shared EditMode fixtures and the source-scanning guards
- EditMode/Guards/ (36) the architecture and kit-use guards over the whole project (domain shape, composition root, kit use, skins) and their allowances. Not a domain's own tests (its Tests/ folder)
- PlayMode/ (23) assembly TileStories.Tests.Runtime: the shared PlayMode fixtures (TestPaths, TestEvidence, FixedFrameForTheRun, ReferenceCard)

## editor nodes it owns (`ed:<number>`)

## data families (`data:<family>`)
- owns none

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- EdgeIndicatorView, FullBalloonView, PageView, PathLineView, PathListView, ScrollPaper, SubRowArc, SubRowView, TsAnimatedIcon, TsAvatarButton, TsBackdrop, TsBadge, TsBubble, TsButton, TsChevron, TsChip, TsChoice, TsComet, TsCommandRows, TsDemoArc, TsDemoHand, TsDivider, TsDots, TsFade, TsField, TsFilterPanel, TsGlassSource, TsGlint, TsHalo, TsIcon, TsIconButton, TsIcons, TsIllustration, TsItemPage, TsLight, TsListRow, TsLiveGround, TsMaskedImage, TsMaterial, TsMediaFrame, TsMini, TsMiniPlan, TsNavBar, TsNotice, TsOpenRow, TsPanel, TsPanelBar, TsPeriodKey, TsPlaceFloat, TsPressable, TsProgress, TsReadAlong, TsRoughFrame, TsScreen, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStars, TsStatusDot, TsSurface, TsSwitch, TsTap, TsText, TsTiles, TsTimeline, TsTopBar, TsTransport, TsVoiceRecorder, TsVoiceWave, TsVolume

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
- Tests/ (171) the card's tests
- Tests/EditMode/ (97) EditMode (TileStories.Editor.Tests by .asmref): the block contract, elements, navigation, the card's rules and words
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
- PageView, PathLineView, PathListView, PathPage, TsAnimatedIcon, TsAvatarButton, TsBadge, TsButton, TsChevron, TsChip, TsCompare, TsDemoHand, TsDivider, TsHalo, TsIcon, TsIconButton, TsIcons, TsLight, TsListRow, TsMaterial, TsMediaTile, TsMini, TsNavBar, TsOpenRow, TsPressable, TsProgress, TsReadAlong, TsShowFrame, TsStatusDot, TsSurface, TsTap, TsText, TsTimeline, TsTopBar

# L1 Wall (`Framework/Wall`; asm Wall L4 -> Data, Services, Services.Ui, Immersal.Core)

the painted wall in AR: config, session, tracking, markers, selection

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Wall/<folder>`)
- Dev/ (30) the wall's dev code and galleries (TileStories.DevTools by .asmref): the demo stages and preview grids (WallDemoHost), marker, cluster and orientation harnesses and scenes
- Dev/ClusterGallery/ (0) ClusterGalleryScene.unity: the Phase A cluster gallery
- Dev/MarkerGallery/ (0) MarkerGalleryScene.unity: the Phase A marker gallery, its backdrop and a reference screenshot [sub: Backdrops, Screenshots]
- Dev/OrientationGallery/ (0) OrientationGalleryScene.unity: the Phase A orientation gallery
- Editor/ (18) the wall's Editor tools (TileStories.Editor by .asmref): the cluster prefab wiring
- Runtime/ (186) assembly TileStories.Wall (L4, namespace TileStories.Wall)
- Runtime/Data/ (20) assembly TileStories.Data (L3, namespace TileStories.Data): the wall's config records, WallConfigData (the root) and the marker system's enums and flags; Find's and the card's Data/ join it by .asmref
- Runtime/FlatWall/ (1) the flat wall without AR (a phone without AR): its view [sub: World]
- Runtime/Lines/ (1) the wall's drawn lines: one line from a panel to its place (WorldLineView) [sub: World]
- Runtime/Markers/ (21) the marker pipeline: LODController and MarkerVisualSettings; World/ holds the uGUI marker views [sub: World]
- Runtime/OnTap/ (2) On tap: the float a tap on a place's marker opens on the wall. Not the card (Card) nor the Sub-row part (the kit's SubRowView) [sub: World]
- Runtime/Panel/ (28) the wall panel: any content put on the wall beside a place (world container) [sub: World]
- Runtime/Records/ (11) the Wall kit's plain records the rules read and answer (On tap, AR session, faces, sections, Wall Life); RulePurityTests scans them
- Runtime/Rules/ (75) pure: positions, palettes, hierarchy, orientation, overlap and displacement, visuals, clusters, selection alpha, status ramps, taxonomy names, the wall languages record read (WallLanguageRule) [sub: Copy, Faces, Geometry, OnTap, Sections, Session, Units, WallLife, World]
- Runtime/Selection/ (2) the tap selection: the event bus, the highlight controller
- Runtime/Session/ (7) WallSession (loads, localises and spawns a wall, raises its lifecycle events), its dev hook and its config loader [sub: Screen]
- Runtime/Show/ (1) the wall's show-target resolver (w: a place's marker). Not the registry (Services/Runtime/Ui/Show) nor the player (Guide/Runtime/Show)
- Runtime/Tracking/ (7) localisation (IWallTracker, Immersal, the Editor's mock tracker), the AR wall surface
- Runtime/WallData/ (7) the wall's data files in memory (`_6.3_M1_Data_Kit` steps 1-2): pure
- Runtime/WallLife/ (2) Wall Life: the effect director (EffectDirector) and its player over the rules
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Tests/ (162) the wall's tests
- Tests/EditMode/ (103) EditMode (TileStories.Editor.Tests by .asmref): config, markers, LOD, displacement, the LivingRoom scene wiring
- Tests/PlayMode/ (59) PlayMode (TileStories.Tests.Runtime by .asmref): real markers, LOD, displacement, clusters, selection, tracking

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
- EdgeIndicatorView, FullBalloonView, PathPage, SubRowView, TsButton, TsChevron, TsChip, TsComet, TsCommandRows, TsHalo, TsIcon, TsIconButton, TsIcons, TsItemPage, TsListRow, TsMaskedImage, TsMaterial, TsMiniPlan, TsNotice, TsPanel, TsPictureLink, TsPlaceFloat, TsScroll, TsShowFrame, TsStatusDot, TsText, TsTextPanel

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
- TsField, TsIcon, TsIconButton, TsIcons, TsListRow, TsPanel, TsProgress, TsSegmented, TsSurface, TsTap

# L2 code: Framework/Services/Runtime/Ui/Components/Surfaces/Light/ (4 .cs; TileStories.Services.Ui)
the moving light and the Live ground: TsLight, its shader graphs, the Live state and ground rules. Not their run-time materials (Resources/TileStories/Ui/Light)

- LiveGroundRule.cs -- The Guide panel's Live ground (AT-242/245/247, V11 `design_review/at1/v11/v11_mock.html`), pure: the soft shapes...
- LiveStateRule.cs -- What the guide is doing now, as its Live panels show it...
- TsLight.cs -- The App tab's moving light: the one owner of the light shader.
- TsLiveGround.cs -- The Live ground's layer (AT-247, V11): LiveGroundRule's soft blobs drawn as baked...

# L2 code: Framework/Services/Runtime/Ui/Effects/Comet/ (2 .cs; TileStories.Services.Ui)
the Comet effect: the guide light's sharp head and fading tail, rule and trail. Not who plays it (the Live panel, the guide)

- CometRule.cs -- The App tab effect "Comet" (1.2.7, DC-217), pure: the one look of...
- TsComet.cs -- The App tab effect "Comet": a gold trail along a path.

# L2 code: Framework/Services/Runtime/Ui/Screens/ (6 .cs; TileStories.Services.Ui)
the page view, its foot-control slot and the world container's door (IWorldStage; the registries, the router port and PagePlace moved to Services/Runtime/Navigation, U-CL K10)

- FootControlSlot.cs -- The main screen's foot control slot: one control at a time.
- IWorldStage.cs -- The world container's door for the kit's skeletons (IWorldStage, WorldStage, WorldGround, IWorldSight).
- PageView.cs -- A page over its host: head, page area, path list.
- PathPage.cs -- One page on the app's path: every page skeleton composes one (U-KIT-PAGE).
- ScreenSeat.cs -- A scene's screen document takes its order from ScreenStack (saved order 0).
- ScreenStack.cs -- The screen documents' one order, from the world's layer to dev.

# L2 code: Framework/Services/Runtime/Ui/Components/ (157 .cs; TileStories.Services.Ui)
the component kit: one view per component, one USS per family, tokens only

- Balloon/ (4) the kit's Full balloon (L4): view, pure geometry rule, sheet. Not the place's On tap content (Wall/Runtime/OnTap)
- Buttons/ (11) Button and Icon button, their family USS
- Chips/ (2) Chip and the chip row, their family USS
- ComponentPicks.cs -- Level 4 (KIT-U4A/U4B, AT-272): the bars', rows', messages' and Guide's parts each...
- Components.uss -- The kit's shared parts: icon size, Playful's frame child, focus ring.
- Controls/ (3) the Switch, the Segmented control and the Slider, their family USS
- Edge/ (1) the kit's edge indicator (L4): the screen edge a wall line leaves by. Not the rule that picks the edge (Wall's EdgeGuideRule)
- Fields/ (2) the Text field and search box (TsField) with in-field tools, their family USS
- Helpers/ (9) the helpers' one owner (Helpers.Show: every direction chevron, frame, comet and beacon a domain shows) and the minimap beacon. Not a domain's geometry (the client passes it)
- Icons/ (6) the UI line icons: their drawings, the path reader, the icon view
- KitOptions.cs -- One look option of a kit part (U-CL K10, KIT-32/C1-10): its name,...
- KitPaint.cs -- The kit's C# ink and edge writes (G-K, U-CL A5): what USS...
- Lists/ (5) the list row, the Tile and the Stamp, their family USS
- Media/ (9) the Media frame and TsMaskedImage (its UI Shader Graph), their family USS
- Messages/ (6) notices, toasts, badges, progress (dots, bar, segments, ring), their family USS
- Mini/ (6) the kit's Mini (L4): the small sheet at the screen's foot, its faces, rule, driver and transport keys. Not the audio or video owners (Media/Runtime/Playback)
- Nav/ (10) the Sub-row and the Navigation bar (TsNavBar), its shape rules, its tokens and family USS
- Page/ (20) the page parts: head, Item bar, Chevron, Point marker, Empty, their tokens and USS
- Show/ (6) the kit's show parts (L4): demo hand, demo ring and arc, show frame, with their pure rules. Not when a show plays (Guide/Runtime/Show)
- Surfaces/ (36) the Panel, Sheet, Top bar, Dialog and RoughFrame, their family USS; SheetStopRule (stops, snap, SnapFree), DockHeightRule, DockHeadRule
- Talk/ (5) the Choice and the Bubble, their family USS
- Timeline/ (3) the Timeline (TsTimeline): Media's lanes and the Stories block's events, its tokens and USS
- TsParts.cs -- The kit's shared parts: modifier classes, frame child, focus ring.
- TsRing.cs -- The focus ring, painted outside its part by the look's gap and...
- Type/ (8) the type roles and the tiles loader, their family USS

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


# L2 design: the pack's kit parts (kit.md rows)

- PageView: file ``Ui/Screens/PageView.cs`` . block -
- A page over its host: head, page area, path list.
- options: -
- demo pages: ItemPage, Level4, Sheet, Templates
- TsAvatarButton: file ``Ui/Components/Buttons/TsAvatarButton.cs`` . block .ts-avbtn
- The Avatar button: the guide's face, ring, badge and gold light.
- options: Size
- demo pages: Levels, Pages, V11Page, V12Page
- TsComet: file ``Ui/Effects/Comet/TsComet.cs`` . block .ts-comet
- The App tab effect "Comet": a gold trail along a path.
- options: Ribbon
- demo pages: -
- TsField: file ``Ui/Components/Fields/TsField.cs`` . block .ts-field
- The Text field, search box and Field button of the kit.
- options: Lead; Rest; Size; Chosen; Open; Kind; Context; Material; State; Value; Placeholder; PlaceholderShort; Lines; Lift; Error; Kinds: text, search, button; Sizes: regular, compact; Contexts: content, chrome; Materials: ...
- demo pages: Helpers, Level4, Levels, MediaControls, Pages
- TsLight: file ``Ui/Components/Surfaces/Light/TsLight.cs`` . block -
- The App tab's moving light: the one owner of the light shader.
- options: -
- demo pages: V11Page
- TsStars: file ``Ui/Components/Helpers/TsStars.cs`` . block .ts-stars
- The Stars (Level 3): 0-3 stars, the middle one larger.
- options: Count
- demo pages: Celebrations
- TsSurface: file ``Ui/Components/Surfaces/TsSurface.cs`` . block .ts-surface
- TsSurface: the App tab's surfaces.
- options: Kinds: glass, solid, ink, well, stage, card, nested, bar, sheet, stack; Sizes: s, m, l; LevelSizes: s, m, l, round; Hues: about, stories, media, play, visit, guides, community, animate; Inks: about, stories, media, ...
- demo pages: Levels, Pages, Separators, V11Page, V12Page

# L2 editor: 1.2.5 Level 4 . Components [decided] -- level 4: the bars and rows (top bar, search, filters, sub-row, command rows, navigation) and the...
unity: ComponentPicks (theme picks --ts-cmp-*, valores.md) worn by TsSurface.Wear; TsTopBar, TsFilterPanel, SubRowView, TsTimeline, TsCommandRows, TsTransport, TsNavBar; sizes --ts-navbar-*, --ts-commands-*; ComponentPicks.MessageTokens (theme picks --ts-cmp-*, valores.md) worn...

(no row named 'Painel do Guia': all rows shown)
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
- Place float [row, decided] -- Opens the float a place opens on the wall when it is...
- Place float, eyebrow lines at most [row, decided] -- How many lines the eyebrow may take on the float; past it,...
- Place float, eyebrow width share [row, decided] -- The eyebrow's widest line as a share of the balloon body, so...
- Place float, body sway cap [row, decided] -- How far, in degrees, the closed balloon body may lean on its...
- Place float, balloon body height [row, decided] -- The balloon body's height in pt (its width is the On tap...
- Place float, picture over the words [row, decided] -- On the panel, how much of the picture shows over the words,...
- Place float, picture balloon [row, decided] -- The picture balloon's size in pt, on the balloon form. One value...
- Place float, subtitle inset [row, decided] -- The subtitle's inset each side inside the balloon body, so its lines...
- Place float, knot [row, decided] -- The knot's radius where the strings meet, in pt. One value for...
- Direction chevrons, run length [row, decided] data `D.app.helpers.run_length` -- How many chevrons light one after the other in the direction run...
- Edge light [row, decided] data `D.app.helpers.edge_light` -- The gold light at the screen's edge where the direction run points....
- Helpers page [row, decided] -- Opens the Helpers page in the Game view, in the four looks:...
- Pointer arrow [row, decided] -- Shows the 3D pointer arrow on the running wall in its eight...
- Visitor figure [row, decided] -- Each press shows the next way of the visitor figure on the...
- Visitor figure, size [row, decided] data `D.app.helpers.figure_size` -- The visitor figure's height on the screen, the same at any distance:...
- Move arrows [row, decided] -- Each press shows the selected piece's move arrows from the next view...
- Wall highlight [row, decided] -- Each press shows a region on the wall by the App tab's...

# L2 design: kit parts the Paths files use (92, most used first; reuse them, never copy)

- TsIcons, TsText, TsIconButton, TsDivider, TsTopBar, TsNavBar, TsButton, TsIcon, TsChevron, EdgeIndicatorView, TsChip, TsPanelBar, TsPanel, TsNotice, TsSheet, TsItemPage, TsListRow, TsVolume, TsTimeline, TsHalo, TsProgress, TsSegmented, SubRowView, TsReadAlong (+68 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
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
- TsTopBar: file ``Ui/Components/Page/TsTopBar.cs`` . block .ts-topbar
- The Top bar (AT-65/136/204/214): every page head's one skeleton.
- options: -
- demo pages: Level4, Pages, Templates, V12Page
- TsNavBar: file ``Ui/Components/Nav/TsNavBar.cs`` . block .ts-navbar
- The Navigation bar: one painted bar of items, one chosen.
- options: -
- demo pages: Level4, Pages, Templates, V11Page, V12Page
- TsButton: file ``Ui/Components/Buttons/TsButton.cs`` . block .ts-btn
- The Button: main, tonal, glass, outline, text, soft, positive or CTA.
- options: Words; Kind; Size; Icon; Full; Kinds: main, tonal, glass, outline, outline-bold, text, positive, cta; Sizes: s, m
- demo pages: Icons, Levels, Pages, Templates, V11Page
- TsIcon: file ``Ui/Components/Icons/TsIcon.cs`` . block -
- One UI line icon, drawn with Painter2D at the look's icon stroke.
- options: Function; Bold; Filled
- demo pages: Icons, Level4, MediaControls, Pages, Sheet

# L2 test fixtures of TestKit, AppShell, Media, Card, Wall, WallTime, PoiEditor, Guide, Find: print harnesses and helpers (reuse them, never copy)

- CardBodyPrintsSceneTests (Card), CardTimelinePrintsSceneTests (Card), MediaBestOfPrintsTests (AppShell), MediaPagePrints (AppShell), CardGalleryChecks (Card), GalleryFixtures (Media), LabAppShellFixture (AppShell), LabComposeExpected (Wall), LabGuideFixture (Guide), LabSpotExpected (Wall), LabWallFixture (Wall), LabWallTimeFixture (WallTime), LabWorldExpected (Wall), MediaB1Options (AppShell), PanoramaFixture (Wall), PreviewPixels (Card), WorldSceneStage (Wall)
- CardBodyPrintsSceneTests.cs (Card/Tests/PlayMode) -- U-DC24 prints on the real LivingRoom scene: the painting's card body at Full against the LY2; members: Restore, Prints_K8CardBar, Prints_EveryBlockKind, Prints_Body_Phone_FourLooks, Prints_LifeDotTap_Phone, Prints_Body_Formats
- CardTimelinePrintsSceneTests.cs (Card/Tests/PlayMode) -- The card's Stories timeline blocks printed before and after TsTimeline (U-MD5b); members: Restore, Prints_StoriesTimeline
- MediaBestOfPrintsTests.cs (AppShell/Tests/PlayMode) -- Best of prints (Explicit; U-MD12c, MD-676 in U-MD4b): Best of, motion, wow, captions; TestEvidence/U-MD4b/<id>.png at x2; members: Restore, Prints_ExploreAll_Today, Prints_PropMediaG4, Prints_BestOf_AndWow, Prints_BestOf_Tablet, Prints_FourHighlights, Prints_Motion, Prints_ReduceMotion
- MediaPagePrints.cs (AppShell/Tests/PlayMode) -- U-CL-PROP-MEDIA: prints a Media page in a look on a wall The look set as the; members: Look, Wall, Leave, Fit, Shot
- CardGalleryChecks.cs (Card/Tests/PlayMode) -- The generic Phase A checks of ONE block entry on the gallery card (_3.1 section 7,; members: OnePixel, Render, PixelAt, PixelExactlyAt, ScreenPixel, ShowEntry, SettledBlock, AssertBlockEntry
- GalleryFixtures.cs (Media/Tests/EditMode) -- The gallery tests' shared set and time (U-MD4a): a Years axis (1700 . 1755 . 1900; members: Time, Eras, Set, Stop, Moment
- LabAppShellFixture.cs (AppShell/Tests/EditMode) -- GENERATED by _compile_check/export_lab_appshell.js from the committed Lab (2026-12-03): do not edit; members: readonly
- LabComposeExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_compose.js from the committed Lab at b6799de: src/world/on-tap-compose.js (sha1 6bc017786646), src/world/on-tap.js; members: Parts, Bunches, Scrims, Arcs

- Total 61669 bytes (budget 23771: one section 22000, each more 2500, + the rules block): WARNING over budget by 37898, nothing cut; biggest cards: ed:1.2.5 8071, L1 Wall 6494, L1 Card 4759
