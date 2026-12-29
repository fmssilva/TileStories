# Context: U-KIT-DEMO-SHEET (generated: `python tools/ctx.py --round U-KIT-DEMO-SHEET`; never edit by hand)
<!-- ctx-fingerprint {"pack": "ef4cc2b7b9c9"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: none named with a section.
- Owners named: 0; names that resolve to nothing: 0.
- Bytes per card: L0 4576, rules 1812, L1 TestKit 1843, kit parts in Paths 2644

# L0 project (always; 5 dimensions, one line a node; descend: `ctx.py --level L1 <Domain>`, `--level L2 <id>`)

## code `TileStories/Assets/Framework/<Domain>` (.cs files; ids `code:<path>`)
- Album (0; no asm) the album, keepsakes and What next (M11): today only its interface words
- AppShell (145; AppShell L15) the composition root: what names every owner
- Card (375; Card L8) the card: sheet, blocks, elements, navigation, the Mini face, AR placement
- DevTools (27; DevTools) assembly TileStories.DevTools (Editor and development builds only, namespace TileStories.DevTools): the...
- Feedback (24; Feedback L14) consent, opinion and corrections, the study's surveys (M13): the questionnaire engine, its rules and words
- Find (40; Find L7) the one finder: the search index, query state, filter, results and the minimap
- Games (0; no asm) the wall's games (M7): today only its interface words
- Geo (4; Geo L6) the city and its map layers (M9); since M4 the wall's georeference record (geo.json) and its site handed...
- Guide (87; Guide L9) the guide (_6.10_Guide_Kit; born in M1 with one tour step): the tour, its voice packs; later the dock, the...
- Media (177; Media L7) the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's...
- PoiEditor (253; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (661; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (91; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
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
- L5 page skeletons 5 . L4 components 60 . L3 elements 19 . L2 lines and type 11 . L1 surfaces 16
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

# L1 TestKit (`Framework/TestKit`; asm Editor.Tests -> Editor, Tests.Runtime, Card, WallTime, Media, Geo, Guide, Feedback, Find, Wall, Data, Services.Ui, Services, LookKit, AppShell, DevTools)

the test assemblies' homes: shared fixtures and the architecture guards

## code folders (.cs files; line = what it holds, what does not go there; ids `code:TestKit/<folder>`)
- EditMode/ (66) assembly TileStories.Editor.Tests: the shared EditMode fixtures and the source-scanning guards
- EditMode/Guards/ (36) the architecture and kit-use guards over the whole project (domain shape, composition root, kit use, skins) and their allowances. Not a domain's own tests (its Tests/ folder)
- PlayMode/ (25) assembly TileStories.Tests.Runtime: the shared PlayMode fixtures (TestPaths, TestEvidence, FixedFrameForTheRun, ReferenceCard)

## editor nodes it owns (`ed:<number>`)

## data families (`data:<family>`)
- owns none

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- EdgeIndicatorView, FullBalloonView, PathLineView, PathListView, ScrollPaper, SubRowArc, SubRowView, TsAnimatedIcon, TsAvatarButton, TsBackdrop, TsBadge, TsBubble, TsButton, TsChevron, TsChip, TsChoice, TsComet, TsCommandRows, TsDemoArc, TsDemoHand, TsDivider, TsDots, TsFade, TsField, TsFilterPanel, TsGlassSource, TsGlint, TsGrid, TsHalo, TsIcon, TsIconButton, TsIcons, TsIllustration, TsItemPage, TsLight, TsLiveGround, TsMaskedImage, TsMaterial, TsMediaFrame, TsMini, TsMiniPlan, TsNavBar, TsNotice, TsOpenRow, TsPanel, TsPanelBar, TsPeriodKey, TsPlaceFloat, TsPressable, TsProgress, TsReadAlong, TsRingMark, TsRoughFrame, TsScreen, TsScrollPage, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStars, TsStatusDot, TsSurface, TsSwitch, TsTap, TsText, TsTiles, TsTimeline, TsTopBar, TsTransport, TsVoiceRecorder, TsVoiceWave, TsVolume, TsWash

# L2 design: kit parts the Paths files use (107, most used first; reuse them, never copy)

- TsIcons, TsText, TsIconButton, TsNavBar, TsTopBar, TsDivider, TsButton, TsIcon, TsSurface, TsPanelBar, TsSheet, TsPanel, TsListRow, TsChevron, TsField, TsTimeline, TsStatusDot, TsScreen, TsVolume, TsTap, TsChip, TsAvatarButton, TsHalo, TsProgress (+83 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- TsIcons: file ``Ui/Components/Icons/TsIcons.cs`` . block -
- The kit's icons by function: drawing, family, state pair, frames, mood.
- options: -
- demo pages: Gestures, Icons, ItemPage, Level4, Levels
- TsText: file ``Ui/Components/Type/TsText.cs`` . block .ts-type
- A line of words in one type role, on its size token.
- options: Caps; Gold; Quiet; Lead; Paragraph; Below; Words; Role; Size; Weight; UnityBox; Italic; Ellipsis; Align; On; LeadRule; WallDot; Roles: display-xl, display, title, heading, body, open, label, lead, lede, quote, chip, ...
- demo pages: Celebrations, Effects, Gestures, Helpers, Icons
- TsIconButton: file ``Ui/Components/Buttons/TsIconButton.cs`` . block .ts-ibtn
- The Icon button: the kit's disc in a 48 pt target.
- options: Icon; Kind; Size; Context; OverMedia; Label; Named; Kinds: glass, solid, main, plain; Sizes: s, m, l; Contexts: chrome, field, head; Faces: balloon
- demo pages: Gestures, Icons, ItemPage, Level4, Levels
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
- options: Form; Down; Fine; Strong; FormNames: Base line, Light line, Line with symbol, Tile line, Important line
- demo pages: Levels, Marks, Separators, V12Page
- TsButton: file ``Ui/Components/Buttons/TsButton.cs`` . block .ts-btn
- The Button: main, tonal, glass, outline, text, soft, positive or CTA.
- options: Words; Kind; Size; Icon; Full; Hug; Kinds: main, tonal, glass, outline, outline-bold, text, positive, cta; Sizes: s, m
- demo pages: Icons, Levels, Marks, Pages, Templates
- TsIcon: file ``Ui/Components/Icons/TsIcon.cs`` . block -
- One UI line icon, drawn with Painter2D at the look's icon stroke.
- options: Function; Bold; Filled
- demo pages: Icons, Level4, Marks, MediaControls, Pages

- Total 11432 bytes (budget 23812: one section 22000, each more 2500, + the rules block)
