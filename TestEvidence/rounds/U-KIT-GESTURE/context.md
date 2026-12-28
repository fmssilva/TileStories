# Context: U-KIT-GESTURE (generated: `python tools/ctx.py --round U-KIT-GESTURE`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/Services/Editor/Design": "4f3f6f52a85f", "card:code:TileStories/Assets/Framework/Services/Runtime/Gestures": "519be433b488", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces": "69be11bfa2c2", "card:ed:1.2.3": "2205afd3d8ef", "card:kit parts": "dd8c8b61e2c0", "pack": "15325c9d80f3", "proj_guides/domains/app-tab/_app-tab.md#2": "f71d430f4ff1", "proj_guides/domains/app-tab/kit_use_audit.md#all": "f7311dfc53c7"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: proj_guides/domains/app-tab/_app-tab.md S2.
- Owners named: 6; names that resolve to nothing: 0.
- Bytes per card: L0 4599, rules 1771, code:Framework/Services/Runtime/Gestures 536, code:Framework/Services/Editor/Design 1253, code:Framework/Services/Runtime/Ui/Components/Surfaces 426, kit parts 657, ed:1.2.3 2663, kit:L2 858, kit parts in Paths 2808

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
- Services (631; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (90; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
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

# L2 code: Framework/Services/Runtime/Gestures/ (4 .cs; TileStories.Services)
pure gesture rules: tap versus drag or long press, pinch and double tap. Not views or input wiring (the page or kit part that uses them)

- PinchRule.cs -- A two-finger gesture's size and move, and the double tap, pure.
- SwipeGrab.cs -- A swipeable part claims a finger once it moved, never at touch-down.
- SwipeGrabRule.cs -- Which axis a finger's move belongs to; when a part keeps it.
- TapRule.cs -- A tap versus a drag or a long press, pure (MD-415).

# L2 code: Framework/Services/Editor/Design/ (13 .cs; TileStories.Editor)
the POI Editor's App > 1.2 Design system and 1.3.1 Actions drawers

- BarRows.cs -- App > 1.2.5 Level 4: Components > Bars and rows (KIT-U4A).
- CelebrationRows.cs -- App > 1.2.7 Effects and motion > Celebration (U-KIT-HELPERS-3).
- ColourRows.cs -- App > 1.2.1 Base > Global colours (U-CL KIT-U5, AT-269): the one...
- DesignRows.cs -- App > 1.2 read-only rows: fonts, icons by function, comet, steps.
- EffectRoleRows.cs -- App > 1.2.7 Effects and motion > Effect defaults (U-FX3, AT-07).
- ElementRows.cs -- App > 1.2.4 Level 3: the Icons part, then the Buttons.
- GlassRows.cs -- The old panels' glass rows of App > 1.2.2 Level 1 ....
- HelperRows.cs -- App > 1.2.5 Level 4: Components > Helpers (U-KIT-HELPERS-1, -2).
- ItemPageRows.cs -- App > 1.2.6 Level 5: Pages and templates > Item page (U-KIT-ITEM).
- LineRows.cs -- App > 1.2.3 Lines and light, and its Separators group.
- MessageRows.cs -- App > 1.2.5 Messages and Guide rows: surface picks and demo pages.
- POIEditorToolWindow.DesignSystem.cs -- The design system's hand parts: 1.2.1 Base's token table, 1.3.1 Actions (with...
- SurfaceRows.cs -- App > 1.2.2 Surfaces: level-1 sliders, top bar max and hold point.

# L2 code: Framework/Services/Runtime/Ui/Components/Surfaces/ (36 .cs; TileStories.Services.Ui)
the Panel, Sheet, Top bar, Dialog and RoughFrame, their family USS; SheetStopRule (stops, snap, SnapFree), DockHeightRule, DockHeadRule

- HandPenRule.cs -- The Playful hand line's pen: fine, soft, irregular, tapered, overshooting its start.
- (33 more: `ctx.py --level L2 code:Framework/Services/Runtime/Ui/Components/Surfaces`)

# L2 design: the pack's kit parts (kit.md rows)

- TsGlint: file ``Ui/Components/Surfaces/TsGlint.cs`` . block .ts-glint
- The glass glints child (AT-236/238): GlintRule's lights, before the hand line.
- options: -
- demo pages: -
- TsHalo: file ``Ui/Components/Surfaces/TsHalo.cs`` . block .ts-halo
- The CTA light round a lit part's shape, painted only outside it.
- options: Shape; Radius; Sparks; Edged
- demo pages: V12Page
- TsRoughFrame: file ``Ui/Components/Surfaces/TsRoughFrame.cs`` . block .ts-rough-frame
- Playful's hand-drawn part, painted past its box.
- options: Seed; TailAt; Tail; TailSide; Sides: bottom, top, left, right
- demo pages: -

# L2 editor: 1.2.3 Level 2 . Lines and light [decided] -- level 2: the outlines (normal, fine, CTA, chosen), the light line and the disc light, the...
unity: LineRule (outline, ring, brush, light, halo) on TsSurface + TsVolume, TsGlint, TsRoughFrame; theme level-2 tokens (valores.md); TsDivider (Separators: track, light, symbol, tiles, flourish; --ts-line-*...

- Outline, normal [row, decided] -- The width of the thin light-to-shadow outline around a raised step-1 face...
- Outline, fine [row, decided] -- The width of the outline around a face inside another (steps 2...
- Outline, CTA [row, decided] -- The width of the gold outline around the one call to action...
- Chosen ring [row, decided] -- The width of the accent ring around the chosen item (a picked...
- Light line [row, decided] -- How bright the light line along the top of a raised face...
- Disc light [row, decided] -- How bright the small arc of light at ten o'clock on a...
- CTA glow [row, decided] -- How strong the gold glow around the call to action is: its...
- State glow [row, decided] -- How strong the soft pool of the state colour under a notice...
- Brush [row, decided] -- The width of the hand-drawn brush line around a Playful face, in...
- Control edges [row, decided] data `D.app.theme.edges` -- Clear . Quiet: the controls' outline. A design cell (Theme . Mode).
- Demo screen [row, decided] -- Opens the App tab's demo screen for lines and light (every outline,...
- Base line [row, decided] -- Level 1 of the separators: the plain line between rows and parts...
- Light line [row, decided] -- Level 2: a hair with a soft glow, strongest at the centre...
- Light line, fine [row, decided] -- Level 2, fine: the thinner light line, the seam between a top...
- Line with symbol: symbol [row, decided] -- Level 3 (and the important line's centre): the kit symbol between the...
- Line with symbol: arms [row, decided] -- Level 3: the two arms either side of the symbol. Fade: they...
- Line with symbol: size [row, decided] -- Level 3: the symbol's size, in points.
- Tile line: pattern [row, decided] -- Level 4: what the tile line draws. Tile row: a row of...
- Tile line: motion [row, decided] -- Level 4: Reveal: the tiles turn in one after the other as...
- Tile line: tile size [row, decided] -- Level 4: the side of each tile of the tile row, in...
- Important line: motion [row, decided] -- Level 5: Draw: the curls and the line draw themselves in when...
- Important line: height [row, decided] -- Level 5: the height of the curls and the centre symbol's band,...
- Demo screen [row, decided] -- Opens the Separators demo page (the five levels on a glass sheet...

# L2 design: kit L2 lines and type (10; full rows: kit.md)

- TsDivider -- The Divider: the kit's one separator, five levels from plain to artistic.
- TsGlint -- The glass glints child (AT-236/238): GlintRule's lights, before the hand line.
- TsHalo -- The CTA light round a lit part's shape, painted only outside it.
- TsLoader -- A loader's beat: the one copy the spinner and tiles share.
- TsMark -- The screen's one marked line over its style's Highlight (Playful: a brush...
- TsReadAlong -- The read-along: lights the words being said in any text.
- TsRoughFrame -- Playful's hand-drawn part, painted past its box.
- TsSpinner -- The spinner loader: a round track whose accent quarter turns.
- TsText -- A line of words in one type role, on its size token.
- TsTiles -- The tiles loader: five azulejo tiles moving in turn (Premium breathes, Playful...

# L2 design: kit parts the Paths files use (95, most used first; reuse them, never copy)

- TsIcons, TsText, TsIconButton, TsDivider, TsNavBar, TsTopBar, TsButton, TsSurface, TsIcon, TsSheet, EdgeIndicatorView, TsChevron, TsPanel, TsLight, TsListRow, TsPanelBar, TsChip, TsField, TsItemPage, TsTimeline, TsVolume, TsScreen, SubRowView, TsNotice (+71 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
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
- TsNavBar: file ``Ui/Components/Nav/TsNavBar.cs`` . block .ts-navbar
- The Navigation bar: one painted bar of items, one chosen.
- options: -
- demo pages: Level4, Pages, Templates, V11Page, V12Page
- TsTopBar: file ``Ui/Components/Page/TsTopBar.cs`` . block .ts-topbar
- The Top bar (AT-65/136/204/214): every page head's one skeleton.
- options: -
- demo pages: Level4, Pages, Templates, V12Page
- TsButton: file ``Ui/Components/Buttons/TsButton.cs`` . block .ts-btn
- The Button: main, tonal, glass, outline, text, soft, positive or CTA.
- options: Words; Kind; Size; Icon; Full; Kinds: main, tonal, glass, outline, outline-bold, text, positive, cta; Sizes: s, m
- demo pages: Icons, Levels, Pages, Templates, V11Page
- TsSurface: file ``Ui/Components/Surfaces/TsSurface.cs`` . block .ts-surface
- TsSurface: the App tab's surfaces.
- options: Kinds: glass, solid, ink, well, stage, card, nested, bar, sheet, stack; Sizes: s, m, l; LevelSizes: s, m, l, round; Hues: about, stories, media, play, visit, guides, community, animate; Inks: about, stories, media, ...
- demo pages: Levels, Pages, Separators, V11Page, V12Page

- Total 16778 bytes (budget 23771: one section 22000, each more 2500, + the rules block)
