# Context: U-UNITY-UNFOCUS (generated: `python tools/ctx.py --round U-UNITY-UNFOCUS`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/TestKit/EditMode/Guards": "679aab3f97de", "pack": "4e2637805f00"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: none named with a section.
- Owners named: 0; names that resolve to nothing: 0.
- Bytes per card: L0 4557, rules 1665, L1 TestKit 1787, code:Framework/TestKit/EditMode/Guards 3885, kit parts in Paths 2247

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
- Media (182; Media L7) the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's...
- PoiEditor (253; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (576; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (85; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
- Wall (334; Wall L4) the painted wall in AR: config, session, tracking, markers, selection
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
- L5 page skeletons 4 . L4 components 48 . L3 elements 17 . L2 lines and type 10 . L1 surfaces 15
- a page = an L5 skeleton + the largest parts + data; only L1-L2 hold look values (tokens); a missing part goes into the kit first

## data families (ids `data:<family>`; one JSON a document under `Apps/<Wall>/Data/`; [owner])
- app.design=app/design.json [Services] . app.feedback=app/feedback.json [Feedback] . app.icons=app/icons.json [Services] . app.media=app/media.json [Media] . app.on-tap=app/on-tap.json [Wall] . app.policy=app/policy.json [Services] . app.profiles=app/profiles.json [Services] . app.screens=app/screens.json [AppShell] . app.world=app/world.json [Wall] . card=card.json [Wall] . card-library=card-library.json [Wall] . eras=eras.json [WallTime] . feedback=feedback.json [Feedback] . geo=geo.json [Geo] . guide=guide.json [Wall] . markers=markers.json [Wall] . media-kit=media-kit.json [Media] . place=places/<id>.json [Wall] . terms=terms.json [Wall] . time=time.json [WallTime] . wall=wall.json [Wall] . wall-life=wall-life.json [Wall] . words=words/card.json [Wall] . world=world.json [Wall]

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
- EdgeIndicatorView, FullBalloonView, PageView, PathLineView, PathListView, ScrollPaper, SubRowArc, SubRowView, TsAnimatedIcon, TsAvatarButton, TsBackdrop, TsBadge, TsBubble, TsButton, TsChevron, TsChip, TsChoice, TsComet, TsCommandRows, TsDemoArc, TsDemoHand, TsDivider, TsDots, TsFade, TsField, TsFilterPanel, TsGlassSource, TsGlint, TsHalo, TsIcon, TsIconButton, TsIcons, TsIllustration, TsLight, TsListRow, TsLiveGround, TsMaskedImage, TsMaterial, TsMediaFrame, TsMini, TsMiniPlan, TsNavBar, TsNotice, TsOpenRow, TsPanel, TsPanelBar, TsPeriodKey, TsPressable, TsProgress, TsReadAlong, TsRoughFrame, TsScreen, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStatusDot, TsSurface, TsSwitch, TsTap, TsText, TsTiles, TsTimeline, TsTopBar, TsTransport, TsVoiceRecorder, TsVoiceWave, TsVolume

# L2 code: Framework/TestKit/EditMode/Guards/ (36 .cs; TileStories.Editor.Tests)
the architecture and kit-use guards over the whole project (domain shape, composition root, kit use, skins) and their allowances. Not a domain's own tests (its Tests/ folder)

- AzuFaceGuardTests.cs -- Azu in the kit is the Guide's mascot, the 3D explorer (KIT-U4B...
- CommandRowsGuardTests.cs -- G-CR (U-CL C6, AT-208/207, MD-475/476): an item's command rows are the kit's...
- CompositionRootGuardTests.cs -- The composition root's hand lists, guarded: AppActions.Build, AppDocumentFamilies.Build, AppSaveSlices.Build, AppMetricEvents.Build, AppOfflineForms.Build...
- ControlGuardTests.cs -- G-B (U-CL C5, AT-215): every button and control is the kit's.
- DemoPageStyleGuardTests.cs -- A look value in a demo page hides a kit defect (the...
- DomainCategoryGuardTests.cs -- Every test fixture carries its domain's category: the Feature tier's handle.
- DomainShapeTests.cs -- Every domain has the same shape, read from its folders and asmdefs.
- GameViewUnfocusedTests.cs -- Play Mode never focuses a Game view, and setting that opens or...
- GlobalSkinGuardTests.cs -- The global skin guard: domain sheets place kit parts but never paint...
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
- PlayfulOutlineGuardTests.cs -- A Playful outline, rule or underline is drawn by the one hand...
- PoiEditorPartialRatchetTests.cs -- The ratchet on the window's partial class: its legacy files, a list...
- PressableTextGuardTests.cs -- No code reads Button.text off a kit tap part: its words are...
- RawDebugLogRatchetTests.cs -- No new raw Debug.Log( (_6.0 section 4.6; 20-code-quality 2.1): every TileStories line...
- ScopedCellsGuardTests.cs -- Every cell field of the wall's data says what it varies by.
- SourceRoots.cs -- The runtime's source folders and assemblies, computed from disk, never hand-listed.
- TsLightOwnerTests.cs -- DC-160: TsLight (App tab) owns the RimSweep and SectionGlass materials, moved out...
- UiKitGuardTests.cs -- The UI kit's literal guard: no literal colour or px No literal...
- WordCellsGuardTests.cs -- Every visitor text of the wall's data is word cells.
- WorldBarGuardTests.cs -- G-W: the bars over the world wear the kit's look A domain...

# L2 design: kit parts the Paths files use (66, most used first; reuse them, never copy)

- TsPanelBar, TsIconButton, TsLight, TsHalo, TsNavBar, TsAvatarButton, TsChip, TsIcon, TsSegmented, TsTopBar, TsSurface, TsProgress, TsButton, TsPanel, TsReadAlong, TsField, TsNotice, TsText, SubRowView, TsBubble, TsDots, TsMaterial, TsTap, TsTransport (+42 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- TsPanelBar: file ``Ui/Components/Surfaces/TsPanelBar.cs`` . block .ts-panelbar
- The Panel bar (1.2.6, MD-482): a page's top or bottom bar surface.
- options: Surface; Side
- demo pages: Pages, Templates, V12Page
- TsIconButton: file ``Ui/Components/Buttons/TsIconButton.cs`` . block .ts-ibtn
- The Icon button: the kit's disc in a 48 pt target.
- options: Icon; Kind; Size; Context; OverMedia; Label; Named; Kinds: glass, solid, main, plain; Sizes: s, m, l; Contexts: chrome, field, head; Faces: balloon
- demo pages: Icons, Level4, Levels, Marks, MediaControls
- TsLight: file ``Ui/Components/Surfaces/Light/TsLight.cs`` . block -
- The App tab's moving light: the one owner of the light shader.
- options: -
- demo pages: V11Page
- TsHalo: file ``Ui/Components/Surfaces/TsHalo.cs`` . block .ts-halo
- The CTA light round a lit part's shape, painted only outside it.
- options: Shape; Radius; Sparks; Edged
- demo pages: V12Page
- TsNavBar: file ``Ui/Components/Nav/TsNavBar.cs`` . block .ts-navbar
- The Navigation bar: one painted bar of items, one chosen.
- options: -
- demo pages: Level4, Pages, Templates, V11Page, V12Page
- TsAvatarButton: file ``Ui/Components/Buttons/TsAvatarButton.cs`` . block .ts-avbtn
- The Avatar button: the guide's face, ring, badge and gold light.
- options: Size
- demo pages: Levels, Pages, V11Page, V12Page
- TsChip: file ``Ui/Components/Chips/TsChip.cs`` . block .ts-chip
- The Chip: a filter or a suggestion, with icon, dot or value.
- options: Words; Kind; On; IconDisc; Icon; Value; Kinds: filter, suggestion
- demo pages: Level4, Levels, Marks, Pages, V11Page
- TsIcon: file ``Ui/Components/Icons/TsIcon.cs`` . block -
- One UI line icon, drawn with Painter2D at the look's icon stroke.
- options: Function; Bold; Filled
- demo pages: Icons, Level4, MediaControls, Pages, Sheet

- Total 14824 bytes (budget 23665: one section 22000, each more 2500, + the rules block)
