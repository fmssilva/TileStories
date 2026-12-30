# Context: U-AR-PKG (generated: `python tools/ctx.py --round U-AR-PKG`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/Wall/Runtime/Tracking": "65a5f4a7c538", "pack": "e4f06bf8d0dc"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: none named with a section.
- Owners named: 0; names that resolve to nothing: 0.
- Bytes per card: L0 4576, rules 1812, L1 Wall 6677, code:Framework/Wall/Runtime/Tracking 889, kit parts in Paths 2375, test fixtures 1767

# L0 project (always; 5 dimensions, one line a node; descend: `ctx.py --level L1 <Domain>`, `--level L2 <id>`)

## code `TileStories/Assets/Framework/<Domain>` (.cs files; ids `code:<path>`)
- Album (0; no asm) the album, keepsakes and What next (M11): today only its interface words
- AppShell (146; AppShell L15) the composition root: what names every owner
- Card (374; Card L8) the card: sheet, blocks, elements, navigation, the Mini face, AR placement
- DevTools (27; DevTools) assembly TileStories.DevTools (Editor and development builds only, namespace TileStories.DevTools): the...
- Feedback (24; Feedback L14) consent, opinion and corrections, the study's surveys (M13): the questionnaire engine, its rules and words
- Find (40; Find L7) the one finder: the search index, query state, filter, results and the minimap
- Games (0; no asm) the wall's games (M7): today only its interface words
- Geo (4; Geo L6) the city and its map layers (M9); since M4 the wall's georeference record (geo.json) and its site handed...
- Guide (89; Guide L9) the guide (_6.10_Guide_Kit; born in M1 with one tour step): the tour, its voice packs; later the dock, the...
- Media (177; Media L7) the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's...
- PoiEditor (254; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (668; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (91; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
- Wall (416; Wall L4) the painted wall in AR: config, session, tracking, markers, selection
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
- L5 page skeletons 5 . L4 components 61 . L3 elements 19 . L2 lines and type 11 . L1 surfaces 16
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
- img: an `img:` proof: each print newer than the round's last .cs/.uss change
- test: a `test:` fixture proof: its TestResults .xml in TestEvidence/rounds/<id>/, newer than the code

# L1 Wall (`Framework/Wall`; asm Wall L4 -> Data, Services, Services.Ui, Immersal.Core)

the painted wall in AR: config, session, tracking, markers, selection

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Wall/<folder>`)
- Dev/ (31) the wall's dev code and galleries (TileStories.DevTools by .asmref): the demo stages and preview grids (WallDemoHost), marker, cluster and orientation harnesses and scenes
- Dev/ClusterGallery/ (0) ClusterGalleryScene.unity: the Phase A cluster gallery
- Dev/MarkerGallery/ (0) MarkerGalleryScene.unity: the Phase A marker gallery, its backdrop and a reference screenshot [sub: Backdrops, Screenshots]
- Dev/OrientationGallery/ (0) OrientationGalleryScene.unity: the Phase A orientation gallery
- Dev/WallLifeKit/ (0) the 1.2.7 Wall life kit stage's fixture: zones, role shapes and uses on the Panorama, laid in memory (dev only)
- Editor/ (18) the wall's Editor tools (TileStories.Editor by .asmref): the cluster prefab wiring
- Runtime/ (196) assembly TileStories.Wall (L4, namespace TileStories.Wall)
- Runtime/Data/ (20) assembly TileStories.Data (L3, namespace TileStories.Data): the wall's config records, WallConfigData (the root) and the marker system's enums and flags; Find's and the card's Data/ join it by .asmref
- Runtime/FlatWall/ (1) the flat wall without AR (a phone without AR): its view [sub: World]
- Runtime/Lines/ (1) the wall's drawn lines: one line from a panel to its place (WorldLineView) [sub: World]
- Runtime/Markers/ (21) the marker pipeline: LODController and MarkerVisualSettings; World/ holds the uGUI marker views [sub: World]
- Runtime/OnTap/ (2) On tap: the float a tap on a place's marker opens on the wall. Not the card (Card) nor the Sub-row part (the kit's SubRowView) [sub: World]
- Runtime/Panel/ (28) the wall panel: any content put on the wall beside a place (world container) [sub: World]
- Runtime/Records/ (11) the Wall kit's plain records the rules read and answer (On tap, AR session, faces, sections, Wall Life); RulePurityTests scans them
- Runtime/Rules/ (77) pure: positions, palettes, hierarchy, orientation, overlap and displacement, visuals, clusters, selection alpha, status ramps, taxonomy names, the wall languages record read (WallLanguageRule) [sub: Copy, Faces, Geometry, OnTap, Sections, Session, Units, WallLife, World]
- Runtime/Selection/ (2) the tap selection: the event bus, the highlight controller
- Runtime/Session/ (7) WallSession (loads, localises and spawns a wall, raises its lifecycle events), its dev hook and its config loader [sub: Screen]
- Runtime/Show/ (1) the wall's show-target resolver (w: a place's marker). Not the registry (Services/Runtime/Ui/Show) nor the player (Guide/Runtime/Show)
- Runtime/Tracking/ (7) localisation (IWallTracker, Immersal, the Editor's mock tracker), the AR wall surface
- Runtime/WallData/ (7) the wall's data files in memory (`_6.3_M1_Data_Kit` steps 1-2): pure
- Runtime/WallLife/ (10) Wall Life: the effect director (EffectDirector) and its player over the rules [sub: Kit]
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Tests/ (171) the wall's tests
- Tests/EditMode/ (107) EditMode (TileStories.Editor.Tests by .asmref): config, markers, LOD, displacement, the LivingRoom scene wiring
- Tests/PlayMode/ (64) PlayMode (TileStories.Tests.Runtime by .asmref): real markers, LOD, displacement, clusters, selection, tracking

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
- EdgeIndicatorView, FullBalloonView, PathPage, SubRowView, TsButton, TsChevron, TsChip, TsComet, TsCommandRows, TsHalo, TsIconButton, TsIcons, TsItemPage, TsLight, TsList, TsListRow, TsMaskedImage, TsMaterial, TsMediaFrame, TsMiniPlan, TsNotice, TsPanel, TsPictureLink, TsPlaceFloat, TsPressable, TsScroll, TsShowFrame, TsStatusDot, TsText, TsTextPanel

# L2 code: Framework/Wall/Runtime/Tracking/ (7 .cs; TileStories.Wall)
localisation (IWallTracker, Immersal, the Editor's mock tracker), the AR wall surface

- DevCameraInput.cs -- One frame of the Editor's free-fly camera input, read in one place.
- EditorCameraLook.cs -- Pure-rotation helper for the editor / development camera look controls.
- IArWall.cs -- The wall an AR placement stands on (the card's place-in-AR, _3.1 step...
- ImmersalWallTracker.cs -- Wraps the Immersal Localizer for the IWallTracker seam (Localizer and XRSpace set...
- IWallTracker.cs -- What a wall tracker reports; WallArSessionHost decides from it (ArSessionRule), the tracker...
- MockLocalizationProvider.cs -- The Editor's wall tracker: settable device tracking, WASD fly camera Editor /...
- WallArSurface.cs -- The wall scene's IArWall (_3.1 step 10B.1): the wall session's frame (MarkerSpawnRoot,...

# L2 design: kit parts the Paths files use (25, most used first; reuse them, never copy)

- EdgeIndicatorView, TsPlaceFloat, TsIconButton, TsIcon, TsIcons, TsButton, TsHalo, TsItemPage, TsMaskedImage, TsText, SubRowView, TsMiniPlan, TsNotice, TsVolume, TsCommandRows, TsLight, TsRoughFrame, TsShowFrame, TsSurface, TsBadge, TsGlassSource, TsMark, TsPanel, TsScrollPage (+1 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- EdgeIndicatorView: file ``Ui/Components/Edge/EdgeIndicatorView.cs`` . block .ts-edge-indicator
- The screen's edge a line leaves by, drawn for Helpers.
- options: Icon; Angle; RunLength; EdgeLight
- demo pages: Helpers, TapLooks, V12Page
- TsPlaceFloat: file ``Ui/Components/Balloon/TsPlaceFloat.cs`` . block .ts-place-float
- The place float: what a place opens on the wall (On tap).
- options: -
- demo pages: -
- TsIconButton: file ``Ui/Components/Buttons/TsIconButton.cs`` . block .ts-ibtn
- The Icon button: the kit's disc in a 48 pt target.
- options: Icon; Kind; Size; Act; Context; OverMedia; Label; Named; Kinds: glass, solid, main, plain; Sizes: s, m, l; Contexts: chrome, field, head; Faces: balloon
- demo pages: Gestures, Icons, ItemPage, Level4, Levels
- TsIcon: file ``Ui/Components/Icons/TsIcon.cs`` . block -
- One UI line icon, drawn with Painter2D at the look's icon stroke.
- options: Function; Bold; Filled
- demo pages: Icons, Level4, Marks, MediaControls, Pages
- TsIcons: file ``Ui/Components/Icons/TsIcons.cs`` . block -
- The kit's icons by function: drawing, family, state pair, frames, mood.
- options: -
- demo pages: Gestures, Icons, ItemPage, Level4, Levels
- TsButton: file ``Ui/Components/Buttons/TsButton.cs`` . block .ts-btn
- The Button: main, tonal, glass, outline, text, soft, positive or CTA.
- options: Words; Kind; Minor; Act; Icon; Full; Hug; Kinds: main, tonal, glass, outline, outline-bold, text, positive, cta; Sizes: s, m
- demo pages: Icons, Levels, Marks, Pages, Situations
- TsHalo: file ``Ui/Components/Surfaces/TsHalo.cs`` . block .ts-halo
- The CTA light round a lit part's shape, painted only outside it.
- options: Shape; Radius; Sparks; Edged
- demo pages: V12Page
- TsItemPage: file ``Ui/Components/Page/TsItemPage.cs`` . block .ts-item-page
- The item page skeleton (U-KIT-ITEM, level 5): one item over a PageView.
- options: -
- demo pages: ItemPage, DemoWorldStage

# L2 test fixtures of Wall: print harnesses and helpers (reuse them, never copy)

- WallLifeKitPrintsTests (Wall), LabComposeExpected (Wall), LabSpotExpected (Wall), LabWallFixture (Wall), LabWorldExpected (Wall), PanoramaFixture (Wall), WorldSceneStage (Wall)
- WallLifeKitPrintsTests.cs (Wall/Tests/PlayMode) -- The Wall life kit's prints on the Panorama dev wall (Explicit); members: Prints_StripsOptionsAndFourLooks
- LabComposeExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_compose.js from the committed Lab at b6799de: src/world/on-tap-compose.js (sha1 6bc017786646), src/world/on-tap.js; members: Parts, Bunches, Scrims, Arcs
- LabSpotExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_spot.js: what the Lab's own tapSpotSolve answers on fixed scenes (a 390 x 844; members: Scenes
- LabWallFixture.cs (Wall/Tests/EditMode) -- The Lab's own wall, as its Node tests read it (test13e reads src/world/places.js and src/world/zones.js; test11w,; members: Plane, Units, Places, Finds, Find, Section, T, Look
- LabWorldExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_world.js: what the Lab's own world container functions answer (world.js, wall-panel.js, labels.js) on fixed; members: Sizes, Turns, Bands, Spots, Fits, Lines, Scales
- PanoramaFixture.cs (Wall/Tests/EditMode) -- The Panorama dev wall (proj_guides/_6.5_Panorama_Dev_Wall: wall.json, zones/*.json, places/*.json) and the panel's facts (_6.0 section 9: about; members: Plane, Units, Sections, Faces, Face, Places, PlaceOrder, PacoOutline
- WorldSceneStage.cs (Wall/Tests/PlayMode) -- The flat-wall stage for the world container's scene tests and prints; members: Flat, Drag, Fingers, Turn, Hold, Touches, Calm, DoubleTap

- Total 18778 bytes (budget 23812: one section 22000, each more 2500, + the rules block)
