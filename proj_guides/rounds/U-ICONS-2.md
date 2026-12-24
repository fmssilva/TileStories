# U-ICONS-2 · app-tab · client domains ask icons by function (AppShell, Guide, Find, Wall, Media)
Size: M
Stage: build
Base: 7921460
Paths: TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Framework/Guide/*; TileStories/Assets/Framework/Find/*; TileStories/Assets/Framework/Wall/*; TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Runtime/Data/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Framework/PoiEditor/Tests/*; proj_guides/domains/app-tab/*; proj_guides/domains/*/_todo.md; TestEvidence/rounds/U-ICONS-2/*; tools/kit_lint.py; tools/kit_lint.baseline; TileStories/Assets/Framework/Services/Editor/Design/*
Model: Opus, medium

Goal: every client page outside the Card asks the kit for an icon by its function (`TsIcons`), never by drawing name, so the colour (PlayfulB), the stroke and future swaps reach every page from one place; the developer can show labels under icons.
Replaces: drawing-name calls in AppShell, Guide, Find, Wall, Media: migrated; old drawing names in wall JSON: converted by the loader.
Out: the Card (U-CL-CARD-2, incl. `PoiCardSheetView.cs:95` and the card nav bar popups); demo pages (U-ICONS-DEMO); new drawings beyond the decided ones.
Look: `_app-tab.md` rows U-ICONS-2, U-ICONS-PRINTS, U-ICONS-PLAYFUL-B ✓; prints `TestEvidence/rounds/U-ICONS-PRINTS/*`, `design_review/icons_pick/pf_all.jpg`.

## Pack
- Decisions in force (from the U-ICONS-2 row; where he gave no answer, the Architect's recommendation stands):
  - `ActionDef`, `ItemRef` ("" = the function's own icon), ArStatus, Network, Zoom, WallPanel, PathList go through the registry; old names converted on load.
  - Premium base stroke: B 1.5 (today 2), also the Card's bar in U-CL-CARD-2; bold only for chosen in Playful; the nav bar uses the normal stroke (P10).
  - «move» = his drawing (hand with index finger, tap arc, arrow right; kit stroke), not the cross arrows. Rest of the option sheet = the 1st of each line (P9); Fit, Turn your phone, Filters, Stories as his images (P7); AR = letters «AR» in scan corners (P8).
  - Editor › Icons: «Show icon labels» box (default off) + a «Label» field per icon, shown in the app only when on (data `app/icons.json › show_labels`, `labels{function}`; words in `.words`).
  - A wall never changes an app function's icon: it only picks from the list.
  - Each page where icons change is cleaned whole in this round (tokens, kit parts, stale comments, Editor/data/settings/navigation per the domain plan; rule in `__AI_worker.md`).
- Owners: `TsIcons` registry, `IconColourRule`, `TsIcon`; Editor 1.2.4 › Icons; `app/icons.json`.
- Guard: a rule that goes red when a page names a drawing outside the registry (allow-list that only shrinks; Card files listed until U-CL-CARD-2).
- At the end: re-shoot the client pages (Media item, card nav bar, main bar, Guide in card, Guide floating) in 4 looks with «Use icon colour» on and off.
- Skills: page-build, editor-rows, visual-check, unity-test-run.
- Plan first (M): the list per domain of old calls (file:line count), the 6 dimensions, the slices and their order, risks, questions with recommendations; then wait for my go.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | client pages in 4 looks, colour box on and off; Premium stroke 1.5; move/fit/AR drawings | img: TestEvidence/rounds/U-ICONS-2/clients.jpg | icons from the registry, colour in Playful | open: missing TestEvidence/rounds/U-ICONS-2/clients.jpg |
| 2 | code | no client page outside the Card names a drawing | test: IconRegistryTests | green; allow-list = Card files only | open: no results newer than the code in TestEvidence/rounds/U-ICONS-2 |
| 3 | editor | «Show icon labels» + «Label» per icon, real click test | test: IconColourEditorTests | green | open: no results newer than the code in TestEvidence/rounds/U-ICONS-2 |
| 4 | data | old drawing names in wall JSON convert on load; `show_labels`, `labels` round-trip | test: IconRegistryTests | green | open: no results newer than the code in TestEvidence/rounds/U-ICONS-2 |
| 5 | settings | n/a: author choice only, no visitor key | n/a: author only | n/a: author only | done |
| 6 | navigation | n/a: no page change | n/a: no page change | n/a: no page change | done |

## Plan (worker, 24 Dez; waits the go)
Read: L0; L1 AppShell, Guide, Find, Wall, Media, PoiEditor; kit card + `_app-tab.md` rows U-ICONS-*; `TsIcons.cs`, `UiIcons.cs`, `IconColourRule.cs`, `AppIconsSettings.cs`, `ItemRef.cs`, `ActionRecords.cs`, `ItemListRule.cs`, `IconFunctionPopup.cs`, `ItemListField`; ed 1.2.4 (`ap:icons` rows in EditorIndex.json); kit_lint §15/16 + baseline; prints `U-ICONS-PRINTS/{clients,stroke_options,icons_page}.jpg`, `notes.md`, `pf_all.jpg`; `U-ICONS-CHECK/{local_icons.md,new_icon_options.html}`.
Owners not in the pack (= Q1): `Services/Editor/Design/ElementRows.cs` + `DesignRows.cs` (the 1.2.4 Icons drawers), `tools/kit_lint.py` + `tools/kit_lint.baseline` (the guard), `AppShell/Runtime/Router/AppRouter.cs:110 IconOf` (the PathList icons), `AppShell/Runtime/AppDesignHost.cs` (applies app/icons.json).

### What exists: icon positions per domain (base 56146c4; my scan = kit_lint §15 positions + switch arms + object initialisers; `d` drawing, `a` alias, `f` function id as a string; false hits removed: route keys, view modes, tail sides, action keys)
| Domain | File: lines | n |
|---|---|---|
| AppShell (35 in 9) | `AppShellActions.cs:25,27,29,30,31,32,34` (ActionDef: chat d, lines d, list d, user a, gear a, heart a, ar f) | 7 |
| | `Data/AppShellSettings.cs:62,109,111` (ItemRef: sun, lines, list, sparkles, user, gear, ar) | 7 |
| | `Notices/NetworkNoticeView.cs:43,49,53` (cloud for offline ×2, check) | 3 |
| | `Notices/StandingPillView.cs:12` (user) | 1 |
| | `Onboarding/Screen/ChooseView.cs:56` (sparkles, sparkle d, expert d, people a) | 4 |
| | `Onboarding/Screen/ConsentView.cs:28,128` (people ×2, list, close, check, info) | 6 |
| | `Onboarding/Screen/HelloView.cs:116,117` (tour a, sparkles) | 2 |
| | `Router/AppRouter.cs:112-116` (PathList: pin a, gallery, image a, tour a, star) | 5 |
| Guide (25 in 5) | `Ask/Screen/GuidePanelView.cs:98,101,104` (gear a, down, up) | 3 |
| | `Tour/GuideActions.cs:30,31,33,35` (play for the tour, sparkles ×3 for the Guide) | 4 |
| | `Tour/Screen/GuideCardStrip.cs:38,77×2,97,106,112` | 6 |
| | `Tour/Screen/GuideMiniFace.cs:125,133` | 2 |
| | `Tour/Screen/GuideOptionsSheet.cs:42,58-63,80,131×2` | 10 |
| Find (3 in 2) | `FindActions.cs:12` (compass d) · `Screen/Search/SearchOverlayView.cs:51,53` (mic, sliders a) | 3 |
| Wall (33 in 6) | `Data/OnTapSettings.cs:19,20,24,25,29` (11 ItemRefs: sparkles, info, image a, heart a, compare, gallery, ar for 3D, compass d, route) | 11 |
| | `Rules/OnTap/OnTapRule.cs:147` (image a) | 1 |
| | `Panel/World/PlacingAidsView.cs:13` (phone d, user a) · `Panel/World/WallPanelView.cs:185` (expand a) | 3 |
| | `Rules/Session/ArStatusRule.cs:100-110,123-129` (camera, image, grid, scan ×4, wave, frame, cloud, ar, image, again, gear) | 14 |
| | `Session/Screen/ArStatusPanelView.cs:38,39,54,103` (phone d, ar ×2, close) | 4 |
| Media (47 in 10) | `Page/GalleryFilterBar.cs:43,62,185,186` · `Page/MediaGalleryPage.cs:119` | 5 |
| | `Page/MediaItemPage.cs:347×2,490,491,553×2,560,790,791,797-800` (grid d, turnPhone a, turn3d d, onWall a, expand a…) | 13 |
| | `Page/MediaItemPanel.cs:170,229,262,283×2,405,411×2` (turn3d d, onWall a, animate as play) | 8 |
| | `Page/MediaTileView.cs:94-98,103` (model3d a, compass d, headphones a) | 6 |
| | `Pieces/AnimationOverlay.cs:38,99,110,121×2` (again d, sparkle d) · `Pieces/FloatingVideo.cs:44,54,95×2` | 9 |
| | `Pieces/ModelPiece.cs:88` (turn3d) · `Pieces/SeeThroughRuler.cs:30,39` (eye a) · `Page/TimeRows.cs:47-49` | 6 |
Total 143 positions in 32 files; kit_lint §15 sees 21 of them (aliases and helper calls pass green: the guard gap). Editor: `PoiEditor/Editor/Kit/POIEditorToolWindow.ItemListField.cs:60` copies the action's icon into a new item (should stay ""). Wall JSON today: no ItemRef icon in LivingRoom or Panorama (`app/screens.json`, no `app/on-tap.json`), so the loader proof is a test file. Tests naming old drawings: 6 Services test files (IconRegistryTests, TsNoticeTests, ButtonCheckedFormTests, ButtonStatesSceneTests, ComponentKitViewTests, IconsPageSceneTests).

### The 6 dimensions
- design: kit `TsIcons` + `UiIcons` (drawings), tokens `--ts-icon-stroke` Premium 2 → 1.5 and `--ts-navbar-stroke` → the icon stroke (valores.md, Theme.default.asset, generated USS); `TsIconButton` shows the author label under the icon; no look line in any page.
- code: domain files above ask `TsIcons.<Function>` (pairs by `On`, never `playing ? "pause" : "play"`); `TsIcons.Normalise(name)` (alias → function id, function and symbol stay); `ItemListRule` normalises item icons on read.
- Editor: 1.2.4 › Icons: new rows «Show icon labels» (choice, default off) and «Icon labels» (table: function, drawing, Label field) in EditorIndex.json, drawn in `Services/Editor/Design/ElementRows.cs` (Q1); Live Play Mode via `LivePlayModeDesignApplier`.
- data: `app/icons.json` `show_labels` (bool) + `labels` (list `{function, word}`, JsonUtility has no dictionary); ItemRef defaults in `AppShellSettings`/`OnTapSettings` become "" (the action's own icon); old names converted on read.
- settings: n/a (author only).
- navigation: n/a (no page change; the PathList icons only change their source).

### Slices, in order
1. **Kit drawings + stroke** (Services/Ui): P9 = option A of each line in `new_icon_options.html` (mic, next, prev, undo, back10, fwd10, scale, reset, play/pause rounded filled, sun/moon, history; close, back, share, save, download, settings, you stay); P7 fit, turn_phone, filter, story from his refs (`icons_pick/v2_ref_*`); P8 AR = «AR» letters in scan corners; move = his hand drawing (Q2); `Proposed` off. Premium stroke 1.5, nav bar on the normal stroke (P10). Functions for meanings that have none (Q3). First sheet: Icons page 4 looks beside `pf_all.jpg`/stroke B, within 45 min.
2. **Data + loader**: `AppIconsSettings` show_labels/labels; `TsIcons.Normalise`; `ItemListRule` read; ItemRef defaults ""; ItemListField:60 → ""; `AppDesignHost.ApplyIcons` passes labels; kit holder `IconLabels` read by `TsIconButton` (own Label/Named wins).
3. **Guard**: kit_lint §15 also flags aliases and the helper positions (`TsTransport.Key`, `AddOption`, `AddKind`, `AddTool`, `Icon =` in initialisers, `*IconOf`/`MarkOf` arms); baseline = Card files + demos only; mirrored by `IconRegistryTests.NoClientPageNamesADrawing` (allow-list = Card files, shrink only), like TsDividerTests mirrors §17.
4. **Domains**, smallest first: Find (3) → Guide (25) → Wall (33) → AppShell (35) → Media (47); each file cleaned whole (body comments folded into the header, ≈170 lines in 14 files; baselines per Q7); wrong-function icons fixed per Q3's table.
5. **Editor** rows + `IconColourEditorTests` real clicks (box, a Label field, round-trip).
6. **Prove**: compile + lints; IconRegistryTests, IconRegistryEditorTests, IconColourEditorTests, the 6 Services tests above, the domains' tests of touched files (ItemListRule, ArStatus, OnTap, MediaItemPage); prints by the existing walks (`MediaItemPageSceneTests.Prints_Screens_Phone`, `DcScreensPrintsTests.Prints_Screens_Phone`, `GuidePanelPlacesTests`) in 4 looks × colour on/off → `clients.jpg`; round_check.

### Risks
- Paths: the guard (`tools/`) and the 1.2.4 drawers (`Services/Editor/`) are outside Paths (Q1).
- The move drawing's picture is not on disk (Q2).
- Labels under icons grow bars (main bar, item bar, AR top); text that does not fit drops whole, but heights may shift: shown only in `TsIconButton`, prints with labels on in slice 6.
- Stroke 1.5 changes every Premium print, the card bar too (through the kit token; no Card file touched).
- `ArStatusRule` is a pure rule: `TsIcons` constants are compile-time strings; check RulePurityTests stays green.
- Wrong-function swaps change what the visitor sees (sparkles → guide star, list → binoculars, chat → langAx, compass → 360, ar → 3D cube on tap's 3D, cloud → offline): intended, shown in the prints.
- Clean-whole grows the diff (ChooseView 38, AppShellSettings 24, OnTapRule 22 comment lines).

### Questions (my recommendation in force until you answer)
1. Add to Paths `tools/kit_lint.py`, `tools/kit_lint.baseline`, `TileStories/Assets/Framework/Services/Editor/Design/*`? **Rec: yes** (the guard and the 1.2.4 drawers have one owner each; no copy in PoiEditor).
2. The move drawing (hand + index, tap arc, arrow right) is only in the chat. **Rec:** save it as `TestEvidence/rounds/U-ICONS-2/refs/move.png`; I draw it last in slice 1 and draw from the words if it is not there by then (flagged in the report).
3. Meanings with no function, drawings that exist. **Rec:** map to existing functions: See all grid → `gallery`; phone (to screen) → `to_screen`; AR frame row → `ar_found`; scan → `ar_searching`; wave → `ar_limited`; again (find the wall) → `ar_relocalising`; again (replay animation) → `reset`; camera → `camera_off`; cloud offline → `offline` (slow keeps `cloud`); pin → `visit`; image → `media`; tour (story page) → `story`; star (game) → `games`; compass → `view_360`; ar on tap's 3D → `model_3d`; compare → `before_after`; Guide sparkles → `guide`; tour start play → `guided_tour`; Guide panel down → `minimise`; animation play → `play` pair. Two new functions on existing drawings: `turn_model` (turn3d: drag to turn, part opens) and `style` (sparkle: animation style). Onboarding choice pictures (`expert`, `sparkle`) and consent bullets (`list`) are content → `TsIcons.Symbols`. `redo` stays out (no client).
4. Labels' words: **Rec:** `labels[{function, word}]`, the word in the wall's words (`ic_<function>`, per language like other words), empty = the function's meaning; shown only in `TsIconButton`, a button's own label wins.
5. Stroke: **Rec:** Premium `--ts-icon-stroke` 1.5 and `--ts-navbar-stroke` → the icon stroke in this round, through the kit token (the card bar follows without a Card file).
6. Function ids written as strings (`"play"`): **Rec:** constants (`TsIcons.Play`) in every file touched; the guard does not flag them.
7. Baselines of touched files: **Rec:** fix here `SearchOverlayView` raw `Button` → `TsIconButton` and its `TsSurface.Wear`, `GuidePanelView` `--ts-link-line`; keep `Baseline: kept GuidePanelView.cs, GuideCardStrip.cs, GuideOptionsSheet.cs — domain UI class: the Guide panel into the kit is U-CL-GUIDE's`, `Baseline: kept MediaGalleryPage.cs — _reduceMotion: the card's flag path is U-CL-CARD-1's`.

## Go (Architect, 24 Dez)
Q1-Q7 as recommended.
- Q2: his «move» picture is not on disk (it came only in the chat). Draw it from the description (hand, index finger, tap arc, arrow right, kit stroke) and flag it; the developer can resend the picture for a later touch-up.
- Q3: `turn_model` and `style` are added as functions; onboarding/consent pictures go to Symbols.
- Q7: fix SearchOverlayView and GuidePanelView entries here; the three Guide views keep `Baseline: kept … — U-CL-GUIDE`, MediaGalleryPage's reduce-motion read keeps `Baseline: kept … — U-CL-CARD-1`.
- Each slice compiles with tools/compile.py first; the print walk and the suites run in ONE job per test mode, by test_names.
