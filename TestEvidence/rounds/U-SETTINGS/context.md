# Context: U-SETTINGS (generated: `python tools/ctx.py --round U-SETTINGS`; never edit by hand)
<!-- ctx-fingerprint {"TestEvidence/rounds/U-KIT-SCAN/motion.md#all": "9b82bb1a4e65", "card:code:TileStories/Assets/Framework/Media/Runtime/Page": "e06360f460d0", "card:code:TileStories/Assets/Framework/Media/Runtime/Page/Pieces": "5139dfe39d07", "card:code:TileStories/Assets/Framework/Media/Runtime/Rules": "9f275a4f41ce", "card:code:TileStories/Assets/Framework/Media/Runtime/Service": "d7f69991b2b4", "card:code:TileStories/Assets/Framework/WallTime/Runtime/Rules/Gallery": "86f22fc371d2", "card:ed:1.2.9": "acfec072eba7", "card:ed:5.1": "91353f7ff64b", "card:kit parts": "becc0200872b", "pack": "fabc632f5193", "proj_guides/domains/media/_media.md#2": "6eac64c33c91", "proj_guides/domains/media/_media.md#7": "d98833be2569", "proj_guides/domains/settings/settings_ontology.md#all": "cff380e0bbc7"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: proj_guides/domains/media/_media.md S7; proj_guides/domains/media/_media.md S2.
- Owners named: 23; names that resolve to nothing: 0.
- Bytes per card: L0 4937, rules 425, L1 Media 4501, code:Framework/Media/Runtime/Page 433, code:Framework/Media/Runtime/Page/Pieces 421, code:Framework/WallTime/Runtime/Rules/Gallery 213, code:Framework/Media/Runtime/Rules 668, code:Framework/Media/Runtime/Service 392, kit parts 2577, ed:1.2.9 2004, ed:5.1 274, test fixtures 1110, planned 143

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

# L2 code: Framework/Media/Runtime/Page/ (18 .cs; TileStories.Media)
Media's pages (the gallery, the item page, its panel and the timeline view): binders that put kit parts and data on a page. No look values, no own UI parts (kit first), no pure rules (Rules/)

- GalleryFilterBar.cs -- The gallery's one filter panel's body (md-22, MD-481; U-MD4b): the rows the...
- (11 more: `ctx.py --level L2 code:Framework/Media/Runtime/Page`)

# L2 code: Framework/Media/Runtime/Page/Pieces/ (9 .cs; TileStories.Media)
what stands on the item page's stage, one class per item kind (picture, video, audio, 3D, 360, then and now, animation). Not the frame (the kit's TsMediaFrame) nor playback (Playback/)

- VideoPiece.cs -- A video item's picture on the page (md-03): the poster, then the...
- (8 more: `ctx.py --level L2 code:Framework/Media/Runtime/Page/Pieces`)

# L2 code: Framework/WallTime/Runtime/Rules/Gallery/ (1 .cs; TileStories.WallTime)
pure rule of the Gallery's order by date

- GalleryOrderRule.cs -- The Gallery by date (C5; 5.2 > Gallery looks > Order; Unity...

# L2 code: Framework/Media/Runtime/Rules/ (54 .cs; TileStories.Media)
Media's pure rules (no Unity objects, EditMode-testable): playback, frames, commands, points, gallery, timeline, kit. Not views (Page/) nor state (Service/)

- ChapterRule.cs -- A video's chapters (_3.1 step 9B), pure: which authored rows become chips...
- GalleryFilterRule.cs -- The gallery's ONE filter (MD-05, 111, 128, 131, 149, 327, 348, 368,...
- PeriodBarRule.cs -- The gallery's period bar as rules (MD-75, 103, 147, 155, 327, 348,...
- SegmentBarRule.cs -- The time bar of a video, audio or animation (MD-73, 83, 97,...
- (45 more: `ctx.py --level L2 code:Framework/Media/Runtime/Rules`)

# L2 code: Framework/Media/Runtime/Service/ (4 .cs; TileStories.Media)
the media session: MediaService (records, kit, sets, the page stack, playback), its state and the item set. Not pages (Page/) nor pure rules (Rules/)

- MediaState.cs -- The Media pages' session state (never saved, MD-111): MediaState = list, item,...
- (3 more: `ctx.py --level L2 code:Framework/Media/Runtime/Service`)

# L2 design: the pack's kit parts (kit.md rows)

- SubRowView: file ``Ui/Components/Nav/SubRowView.cs`` . block .ts-subrow
- The Sub-row: the second row a client's open button shows (OT-44/49), its kinds (AddKind) at the compact size (OT-57/64).
- options: Layout; Head; WellLook; PeriodLook; LayoutValues: row, scroll; WellLooks: raised, sunk, glow; PeriodLooks: raised, glow_underline, outline; KeyLayouts: header, tabs
- demo pages: Level4, MediaControls, Pages, V12Page
- TsChip: file ``Ui/Components/Chips/TsChip.cs`` . block .ts-chip
- The Chip: a filter or a suggestion, with an icon, dot or value.
- options: Words; Kind; On; IconDisc; Icon; Value; Kinds: filter, suggestion
- demo pages: Levels, Marks, Pages, V11Page
- TsCommandRows: file ``Ui/Components/Page/TsCommandRows.cs`` . block .ts-commands
- The Command rows: an item's two floors of commands (AT-208, MD-475/476): row 1 this item's (a sunk tier, also for one control: sized to it, or the full width with ...
- options: Form; Fill
- demo pages: Level4, Pages, V12Page
- TsField: file ``Ui/Components/Fields/TsField.cs`` . block .ts-field
- The Text field, search box and Field button: the kit's box, tools, clear X, message.
- options: Lead; Rest; Size; Chosen; Open; Kind; Context; Material; State; Value; Placeholder; PlaceholderShort; Lines; Lift; Error; Kinds: text, search, button; Sizes: regular, compact; Contexts: content, chrome; Materials: ...
- demo pages: Level4, Levels, MediaControls, Pages, V12Page
- TsFilterPanel: file ``Ui/Components/Nav/TsFilterPanel.cs`` . block .ts-filters
- The Filters panel (KIT-U4A, D2; Media mockup panel): an eyebrow (caps, its lead rule; Titled off: none, as in the dock), then one inner box -- a head row (the ...
- options: -
- demo pages: Levels
- TsProgress: file ``Ui/Components/Messages/TsProgress.cs`` . block .ts-progress
- Progress as a bar, segments or a media time bar, with its two clocks.
- options: Thin; Listening; Marks; Shapes: bar, segments, time
- demo pages: Levels, Marks, Pages
- TsSegmented: file ``Ui/Components/Controls/TsSegmented.cs`` . block .ts-seg
- The Segmented control: two to five exclusive segments, the chosen one marked.
- options: Selected; Size; Selections: thumb, fill, auto; Sizes: regular, compact
- demo pages: Levels, MediaControls, Pages, Templates, V12Page
- TsTransport: file ``Ui/Components/Mini/TsTransport.cs`` . block .ts-transport
- The transport: one owner of the play, pause, seek and stop keys.
- options: Keys: back10, fwd10, prev, next, play, pause, stop; Sizes: s, m
- demo pages: Level4, Pages, V12Page

# L2 editor: 1.2.9 Media kit [decided] -- how media open, show and play in every place: the gallery, the item page, Animate; who...
unity: AppMediaDocument (app/media.json, family app.media), MediaKitRule (Media/Runtime/Rules), MediaKitRows (Media/Editor)

- Gallery [group, decided] -- 
  - Media Sub-row [row, decided] data `D.app.media.gallery.subrow` -- Whether the card and On tap also show a Sub-row of the...
  - A single item opens directly [row, decided] data `D.app.media.gallery.single_opens` -- When the gallery opens with one item, the item opens at once....
  - Kinds order [row, decided] data `D.app.media.gallery.kinds_order` -- The order of the kinds in the gallery's filter; only the kinds...
  - Columns [row, decided] data `D.app.media.gallery.columns` -- How many columns the gallery's grid starts with, 1 to 6; the...
  - Collapse on scroll [row, decided] data `D.app.media.gallery.collapse` -- When the visitor scrolls the grid, the filter panel folds away and...
  - Scroll to the period [row, decided] data `D.app.media.gallery.scroll_to_period` -- In the Timeline, choosing a period in the filters glides the list...
  - Filter bar look [row, decided] data `D.app.media.gallery.filter_bar_look` -- The filter panel's look. Sub-row: the kinds, the When block and the...
  - Periods look [row, decided] data `D.app.media.gallery.periods.look` -- How the eras stand over the points. Header row: each era a...
  - Periods: second line [row, decided] data `D.app.media.gallery.periods.inner_open` -- A moment's second line (its hours or days under the point). Closed:...
  - Best of: Autoplay [row, decided] data `D.app.media.gallery.autoplay` -- A video or an animation in the card's Best of plays muted...
  - Best of: Hand demo [row, decided] data `D.app.media.gallery.hand_demo` -- Once per card opening, a ring drags across a 3D tile (it...
  - Breakpoints [row, decided] data `D.app.media.gallery.world_breaks` -- In the dock the grid scales with its height: 3 columns when...

# L2 editor: 5.1 All media [decided] -- every record, the one home of each, with its audits
unity: MediaRecord (Media/Runtime/Data) . rows MediaRecordRows (Media/Editor) . Details = RegionDrawer (PoiEditor/Editor/Places, U-DC16) . Depicts = TimeTagPicker (WallTime/Editor)


# L2 test fixtures of Media: print harnesses and helpers (reuse them, never copy)

- MediaBestOfPrintsTests (AppShell), MediaPagePrints (AppShell), GalleryFixtures (Media), MediaB1Options (AppShell)
- MediaBestOfPrintsTests.cs (AppShell/Tests/PlayMode) -- Best of prints (Explicit; U-MD12c, MD-676 in U-MD4b): Best of, motion, wow, captions; TestEvidence/U-MD4b/<id>.png at x2; members: Restore, Prints_ExploreAll_Today, Prints_PropMediaG4, Prints_BestOf_AndWow, Prints_BestOf_Tablet, Prints_FourHighlights, Prints_Motion, Prints_ReduceMotion
- MediaPagePrints.cs (AppShell/Tests/PlayMode) -- U-CL-PROP-MEDIA: one way to print a Media page -- the look set as the visitor sets; members: Look, Wall, Leave, Fit, Shot
- GalleryFixtures.cs (Media/Tests/EditMode) -- The gallery tests' shared set and time (U-MD4a): a Years axis (1700 . 1755 . 1900; members: Time, Eras, Set, Stop, Moment
- MediaB1Options.cs (AppShell/Tests/PlayMode) -- U-MD-B1 option sheets, test-only: (a) item block a1 bare commands + sunk item tier, a2 +; members: Block, PartColour, Fade, Colour, PhotoEffect, ModelEffect, Category, Palette8

# Planned, named by the pack (not on disk yet: `novo:` names; settings keys until U-SETTINGS)

- visitor.view.* . media . ts.media.resume.<id>

- Total 19729 bytes (budget 24925: one section 22000, each more 2500, + the rules block)
