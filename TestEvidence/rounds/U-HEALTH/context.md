# Context: U-HEALTH (generated: `python tools/ctx.py --round U-HEALTH`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes": "f96c0004d572", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components": "2af7f9149993", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light": "4678868ba78d", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Effects/Comet": "2ef6f9222b07", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Screens": "445c7012715d", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Theme": "2acb6f9c3494", "card:ed:1.2.5": "bac33bae752d", "card:kit parts": "ce75962dd447", "pack": "9fa15d187c54", "proj_guides/domains/app-tab/_app-tab.md#10": "c09b65e2073e"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: proj_guides/domains/app-tab/_app-tab.md S10.
- Owners named: 10; names that resolve to nothing: 0.
- Bytes per card: L0 4599, rules 1771, L1 TestKit 1813, L1 AppShell 3503, code:Framework/Services/Runtime/Ui/Components/Surfaces/Light 668, code:Framework/Services/Runtime/Ui/Effects/Comet 373, code:Framework/Services/Runtime/Ui/Screens 806, code:Framework/Services/Runtime/Ui/Components 2661, code:Framework/Services/Runtime/Ui/Theme 1119, code:Framework/Services/Runtime/Resources/TileStories/Themes 195, kit parts 1750, ed:1.2.5 8071, kit parts in Paths 2629, test fixtures 746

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
- PoiEditor (254; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (624; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (85; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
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
- EditMode/ (65) assembly TileStories.Editor.Tests: the shared EditMode fixtures and the source-scanning guards
- EditMode/Guards/ (36) the architecture and kit-use guards over the whole project (domain shape, composition root, kit use, skins) and their allowances. Not a domain's own tests (its Tests/ folder)
- PlayMode/ (20) assembly TileStories.Tests.Runtime: the shared PlayMode fixtures (TestPaths, TestEvidence, FixedFrameForTheRun, ReferenceCard)

## editor nodes it owns (`ed:<number>`)

## data families (`data:<family>`)
- owns none

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- EdgeIndicatorView, FullBalloonView, PageView, PathLineView, PathListView, ScrollPaper, SubRowArc, SubRowView, TsAnimatedIcon, TsAvatarButton, TsBackdrop, TsBadge, TsBubble, TsButton, TsChevron, TsChip, TsChoice, TsComet, TsCommandRows, TsDemoArc, TsDemoHand, TsDivider, TsDots, TsFade, TsField, TsFilterPanel, TsGlassSource, TsGlint, TsHalo, TsIcon, TsIconButton, TsIcons, TsIllustration, TsItemPage, TsLight, TsListRow, TsLiveGround, TsMaskedImage, TsMaterial, TsMediaFrame, TsMini, TsMiniPlan, TsNavBar, TsNotice, TsOpenRow, TsPanel, TsPanelBar, TsPeriodKey, TsPlaceFloat, TsPressable, TsProgress, TsReadAlong, TsRoughFrame, TsScreen, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStatusDot, TsSurface, TsSwitch, TsTap, TsText, TsTiles, TsTimeline, TsTopBar, TsTransport, TsVoiceRecorder, TsVoiceWave, TsVolume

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

# L2 design: kit parts the Paths files use (89, most used first; reuse them, never copy)

- TsIcons, TsIconButton, TsDivider, TsTopBar, TsText, TsNavBar, TsButton, TsIcon, EdgeIndicatorView, TsSheet, TsNotice, TsVolume, TsItemPage, TsPanelBar, TsChip, TsScreen, SubRowView, TsPanel, TsTimeline, TsHalo, TsProgress, TsSegmented, TsChevron, TsReadAlong (+65 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- TsIcons: file ``Ui/Components/Icons/TsIcons.cs`` . block -
- The kit's icons by function: drawing, family, state pair, frames, mood.
- options: -
- demo pages: Icons, ItemPage, Level4, Pages, Sheet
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
- TsText: file ``Ui/Components/Type/TsText.cs`` . block .ts-type
- A line of words in one type role, on its size token.
- options: Caps; Gold; Quiet; Lead; Words; Role; Weight; UnityBox; Italic; Ellipsis; Align; On; LeadRule; WallDot; Roles: display-xl, display, title, heading, body, open, label, lead, chip, caption, small, tab, eyebrow, stat, ...
- demo pages: Celebrations, Effects, Helpers, Icons, ItemPage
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

# L2 test fixtures of TestKit, AppShell: print harnesses and helpers (reuse them, never copy)

- MediaPagePrints (AppShell), LabAppShellFixture (AppShell), MediaB1Options (AppShell)
- MediaPagePrints.cs (AppShell/Tests/PlayMode) -- U-CL-PROP-MEDIA: prints a Media page in a look on a wall The look set as the; members: Look, Wall, Leave, Fit, Shot
- LabAppShellFixture.cs (AppShell/Tests/EditMode) -- GENERATED by _compile_check/export_lab_appshell.js from the committed Lab (2026-12-03): do not edit; members: readonly
- MediaB1Options.cs (AppShell/Tests/PlayMode) -- U-MD-B1 option sheets, test-only: (a) item block a1 bare commands + sunk item tier, a2 +; members: Block, PartColour, Fade, Colour, PhotoEffect, ModelEffect, Category, Palette8

- Total 32363 bytes (budget 23771: one section 22000, each more 2500, + the rules block): WARNING over budget by 8592, nothing cut; biggest cards: ed:1.2.5 8071, L0 4599, L1 AppShell 3503
