# U-CL-WALL · ontap · the On tap skin through the kit (no look lines left in the client)
Size: M
Stage: build
Base: 8c4bc49fa
Paths: TileStories/Assets/Framework/Wall/Runtime/OnTap/*; TileStories/Assets/Framework/Wall/Runtime/Rules/*; TileStories/Assets/Framework/Wall/Runtime/Panel/*; TileStories/Assets/Framework/Wall/Runtime/FlatWall/*; TileStories/Assets/Framework/Wall/Runtime/Markers/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; proj_guides/domains/ontap/*; proj_guides/domains/app-tab/*; proj_guides/domains/world-container/*; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; tools/kit_lint.baseline; tools/token_lint.baseline; tools/tests/*; TestEvidence/rounds/U-CL-WALL/*; TileStories/Assets/Framework/Wall/Runtime/Records/OnTapPieceRecords.cs; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*
Model: Opus, medium

Goal: the On tap panel on the wall is drawn only by kit parts and tokens. `OnTapView` keeps the place's content and calls the kit; its 8 kit_lint baseline lines (raw colours, look tokens read in the client, own ClickEvent) go to zero. The open look defects of the On tap are fixed at their kit owner.
Replaces: the look lines in `OnTapView.cs` / `OnTap.uss` (moved into the kit's balloon/panel part or its tokens; the client's copies deleted); `OnTapView`'s own ClickEvent (→ `TsTap.Hook`); `OnTapDepthRule` (deleted with its tests if the container does not want refit/lean; otherwise `PanelLiftRule` gains them with parity; say which in the plan).
Out: the On tap behaviour and the world container's rules (edge guide, lift, lost/away, ‹), all decided in `_ontap.md`.
Look: `domains/ontap/_ontap.md` (OT-01..134 as built, Look row); `domains/ontap/_todo.md`; state: pronto.

## Pack
- Decisions in force: `_ontap.md` whole (one line per topic, newest); `_todo.md` «Decidido 26 Dez»: no free spot on the edge → the panel takes the small form (burst); `OnTapDepthRule` out if the container does not want refit/lean — decide here.
- Defects to fix at the kit owner:
  1. Playful: the eyebrow wraps to 3 lines and the title sits on the gold band (playful dark, unreadable).
  2. On tap: the search's foot shadow (Premium light) — check if still there; say.
  3. On the wall photo, a place label at the bottom right prints mirrored (seen in U-WALL-FLATCAM's flatcam.jpg) — marker label owner.
  4. The small panel (burst at 4 m) print in the 4 looks is missing from the walk.
- Owners: `Wall/Runtime/OnTap/World/OnTapView.cs`, `OnTap.uss`, `OnTapHost.cs`; the kit's panel/balloon part and tokens (find the largest kit part that fits; a missing look goes into the kit first, with its App-tab demo); `PanelLiftRule`; the marker label owner.
- Restrictions: kit first, tokens only; the client draws nothing itself. No new look values without a kit token and an App-tab demo row.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | the On tap prints match the as-built look in the 4 looks: open, edge squeezed, small panel at 4 m, beside a piece, Away; playful title readable, eyebrow ≤ 2 lines; no mirrored label on the wall photo | img: TestEvidence/rounds/U-CL-WALL/ontap.jpg | 4 looks × 5 states | open |
| 2 | code | `OnTapView` holds no look line: kit_lint baseline lines for OnTapView = 0; no raw colour, no look token read, no own ClickEvent | run: python tools/kit_lint.py | 0 OnTapView lines | open |
| 3 | code | the On tap behaviour tests still pass (one call, edge guide, burst, ‹, lost/away) | test: OnTapWorldSceneTests | green | open |
| 4 | code | `OnTapDepthRule`: deleted with its tests, or its refit/lean live in `PanelLiftRule` with parity tests — one owner of the panel's depth | test: PanelLiftRuleTests | green | open |
| 5 | editor | any kit part or token added has its App-tab row with ▶ demo; the 1.2.8 On tap demo still opens | run: python tools/round_check.py U-CL-WALL --compile | rows present | open |
| 6 | data | n/a: no data change | n/a: no data file or key changes | n/a | open |
| 7 | settings | `wall.pointers` off still hides the chevron and glow | test: OnTapWorldSceneTests | green | open |
| 8 | navigation | ‹ still closes an open On tap first | test: OnTapWorldSceneTests | green | open |

## Plan (M, waiting for the go)
Read: `__AI_worker.md`; this file; `context.md` (`ctx.py --round U-CL-WALL --verify` fresh; L0, rules, L1 Wall/TestKit, kit card, app-tab rules 1-7 + 4b); `kit.md` (head, Labels by opt-in, L4 rows FullBalloonView/TsMark/TsPanel/TsMaterial/TsVolume); `_ontap.md` whole; `ontap/_todo.md`; `_world-container.md` (turn WP-43, flat wall §19c, sizes); `EDITOR_INDEX.md` 1.2.5 Messages & Guide (Balloon body, Balloon label tape, Messages page), 1.2.8 «On tap in the world»; `U-CL-WALL-WORLD/plan.md`.
Code read: `OnTapView` (582), `OnTap.uss` (42), `OnTapHost` (212), `OnTapDepthRule`, `PanelLiftRule` (+ tests using either), `FullBalloonView` + `Balloon.uss`, `TsMark` + `Type.uss` marks, `TsTap.Hook`, `MarkerOrientationResolver` (facing paths), kit_lint §8/§9 (`check_clients`, `domain_ui`), `GlobalSkinGuardTests` OnTap allowances, `ComponentGalleryV12Page.OnTap` (a hand-built bunch from FullBalloonViews), `OnTapWorldDemo`.
Mockups opened: `design_review/ot5/open__premium.jpg`, `open__playful_dark.jpg`, `bu2__premium_dark.jpg`; Unity as built `U-CL-WALL-WORLD/ontap_world.jpg` (defect 1 seen: Playful dark bunch, the eyebrow 3 lines, «Ribeira Palace» unreadable on its gold band), `U-WALL-FLATCAM/flatcam.jpg` (defect 3 seen: «S. Jorge Castle» mirrored, bottom right, photo row, 4 looks).
Unity: MCP answers; `compile.py` 0 errors in 25 projects (csproj stale on 17 gone files: a refresh fixes it); `kit_lint` 0 problems, 559 known.
Owners missing from the pack (read on disk): `FullBalloonView`, `TsMark`, `MarkerOrientationResolver`/`MarkerChildOrientation`, `OnTapWorldDemo`, `ComponentGalleryV12Page`.

### 1. What is look in the client today (kit_lint baseline: 8 lines `OnTapView.cs` + 4 lines `OnTap.uss`)
| Line (today) | What it draws | Goes to (kit part · token) |
|---|---|---|
| `OnTapView.cs` `"--ts-ink"`, `"--ts-ink-2"`, `"--ts-surf-glass-panel"`, `new Color(` (BakeRamp) | Premium panel face: picture cover-cropped, the readable ramp under the words, round corners, the glass ground when no picture | `TsPlaceFloat` Panel form (new L4, kit) bakes it; reads the inks and ground itself; corners `--ts-radius-l` (16) |
| `OnTapView.cs` `"--ts-mat-balloon"`, `"--ts-line-ink"` (PaintKnot) + the `Color.white/black` fallbacks | the bunch's knot where the strings meet | `TsPlaceFloat` Bunch form paints the knot (kit tokens, no fallback colours) |
| `OnTapView.cs` `class OnTapView : VisualElement` (§9) | the float as a domain UI class | `OnTapView` becomes a plain class (no UI base): it holds the kit part and On tap's content and actions |
| `OnTapView.cs` `RegisterCallback<ClickEvent>` (§11) | a tap on the body opens About | `TsPlaceFloat.BodyTapped` through `TsTap.Hook` on the panel face / main balloon (press look, sound, haptic from the kit) |
| `OnTap.uss` `border-color: var(--ts-glass-edge)` | the panel face's edge | `TsPlaceFloat` sheet (kit) |
| `OnTap.uss` `-unity-background-image-tint-color: var(--ts-ink-2)`, `color: var(--ts-ink-2)` | the eyebrow's category icon, the subtitle | `TsPlaceFloat` sheet: eyebrow icon by `TsIcon` ink, subtitle as `TsText` role `body` secondary (no colour line) |
| `OnTap.uss` `border-color: var(--ts-line-ink)` | the portrait balloon's ring | `TsPlaceFloat` sheet |
| not in the baseline but look: px sizes in `OnTap.uss` and the C# constants (`PanelW` 280, `PictureTop` 118, `FaceRadius` 16, `BodyW/H` 224×212, `PictureD` 82, `ScrollLeft/OverMedia/W`, `LinePx` 2.9, padding 15/30/34, eyebrow max 72 %), `MotionReduced()` (own motion check), the Media scroll's unroll (own transition) | sizes, the bunch's scroll unroll | tokens: existing `--ts-ontap-panel` (290 phone, 348 tablet: the decided format table; today the client ignores it and draws 280), `--ts-ontap-balloon-w`, `--ts-ontap-recess`, `--ts-balloon-string`; new `--ts-cmp-place-float-*` only for what has no token (picture top, portrait, body height, words padding, eyebrow share), each in `valores.md` + `Theme.default.asset` + 1.2.5 row; motion through `UiMotion.Of` (unroll = the kit's enter preset on `--ts-duration-pop`) |
The whole `OnTap.uss` is deleted (its `GlobalSkinGuardTests` allowances go with it); `OnTapView.cs` leaves the baseline whole (8 → 0).

### 2. The main choice: which kit part takes the skin
| | Option | Cost / risk |
|---|---|---|
| **A (rec.)** | **one new L4 `TsPlaceFloat`** («the float a place opens: Panel form, a picture face with its readable ramp, eyebrow + marked title + subtitle, a row of labelled icon buttons, a Sub-row under; Bunch form, the Full balloon body with the words, button balloons on their ties with tapes, the portrait balloon, the knot, the Scroll Sub-row»), file `Ui/Components/Balloon/TsPlaceFloat.cs` + `PlaceFloat.uss`, built from `FullBalloonView`, `TsIconButton`, `TsMark`, `TsText`, `TsIcon`, `TsVolume`, `SubRowView`, `TsHalo`. The client hands words, picture, keys (icon, word, role, CTA, press), kinds, and two of its pure rules as data: the ramp's decision (`OnTapScrimRule`, passed as a function: samples + inks in, tone + alpha out) and the bunch layout (`OnTapDecl.Bunch` slots, knot gap, turn cap, picture slot) | one part, one function (AT-261: one part per function, two style forms); the Lab-parity rules stay in Wall with their tests; the kit never names On tap. The V12 gallery's hand-built bunch (`ComponentGalleryV12Page.OnTap`) switches to it: one owner |
| B | two parts: extend `FullBalloonView` with a «bunch» and `TsPanel` with a «picture face» option | the bunch is not one balloon; the panel face's ramp is not a surface kind; two half-owners of one function |
| C | move `OnTapScrimRule`, `OnTapBunchRule`, their records and decl into the kit too | the cleanest owner but drags `Wall/Runtime/Records`, `Wall/Editor/OnTapRows`, `LabComposeExpected` (generated) out of Paths; size L |

### 3. `OnTapDepthRule` decision → **deleted with its tests** (rec.)
The container does not want refit or lean: the turn is the container's (`WallPanelTurnRule`, at most 30° toward the camera, WP-43), which is what the lean did; keeping the panel in the band is the edge guide's squeeze → burst and the size ladder (`EdgeGuideRule`, `WorldSizeRule`, `MinScale`), so lowering its depth to fit would make depth jump with position; the flat wall has depth off (§19c Q5). One owner of the panel's depth: `PanelLiftRule`.
Deleted: `Rules/OnTap/OnTapDepthRule.cs`; `WallOnTapPieceRulesTests` depth cases. Rewritten: `PanelLiftRuleTests` parity cases → the same numbers pinned directly (flat 0; raised min(cell, 12); layered: panel at `LayerK.Words` share, picture/buttons shift by their share and the seen angle, clamped); `WorldLayersTests` 122-124 → `PanelLiftRule.PlaneCm`; `WorldOwnerGuardTests.OnTapWorld` regex loses `OnTapDepthRule.Of`; `PanelLiftRule` header; `_ontap.md` Depth row; `_todo.md` line. Left: `TapDepth` struct in `Records/OnTapPieceRecords.cs` becomes dead (outside Paths, Q2); `LabComposeExpected.Depths` (generated from the Lab; never edited by hand) stays unread.

### 4. The 4 defects: owner and fix
1. **Playful eyebrow 3 lines, title on the gold band (Playful dark)** — owner the kit: eyebrow in `TsPlaceFloat` Bunch body (its share of the balloon's top by token; when it would take a 3rd line it drops whole parts, the date first: «LISBON · C. 1500 TO 1755» → «LISBON», never a cut word, kit rule 22 Dez); title band = `TsMark` Playful highlight (`Type.uss` `.ts-style-balloons .ts-mark`, `--ts-el-role-guide` / `-ink`): find which ink wins in Playful dark (the band face is 192,138,18 and its ink 27,20,70 = 5.6:1 on paper, so the print's low contrast is an override or the wrong pair); fix at `TsMark` / its tokens, measured ≥ 5:1 in the 4 looks (`UIAccessibility.ContrastRatio` in `OnTapSceneTests`).
2. **Search's foot shadow (Premium light)** — checked in the first open print; still there → owner the top bar's search (`TsTopBar` / its shadow token), fixed there; gone → closed with the print and said in the report.
3. **Mirrored place label on the wall photo** — owner the marker label's facing (`MarkerOrientationResolver` / `MarkerChildOrientation`, `Wall/Runtime/Markers` + `Rules`), never `FlatWallView`, unless the flat camera itself looks from the wrong side of that place's face (then `FlatWallView`'s camera is the owner). Red first: an EditMode case on the resolver with that place's face and the flat camera, then the fix; proved by the photo print.
4. **Small panel (burst at 4 m) missing from the walk** — the print walk takes `OnTapWorldDemo`'s «off screen at 4 m» step: 4 looks × 5 states (open, edge squeezed 2 m, small panel 4 m, beside a piece, Away) → `ontap.jpg`; + the flat wall photo row for defect 3.

### 5. Steps (each `exists:` / `none found:`)
1. **Red first**: `kit_lint` already holds the 12 lines (known); `OnTapSceneTests` gains: Playful title ≥ 5:1 on its band in 4 looks, eyebrow ≤ 2 lines; resolver case for defect 3. exists: `OnTapSceneTests`, `MarkerOrientationResolver` tests. none found for a place float part: `ctx --find "place float panel balloon bunch"`, `"tap panel picture ramp"`, grep `class Ts.*Float|Bunch`.
2. **Kit** `TsPlaceFloat` (new, `Ui/Components/Balloon/`; header «Level 4»): forms, words, keys, kinds, `BodyTapped`, `Pressed(action)`, `HeldShape/HeldRadius`, `DesignSize/Body`, `SplitAt(points)` (the knot on the line seen), `Part(picDx, keysDx)` (the layered parallax the container asks), `Saved` face of a key, `OpenKinds(bool)` (the Sub-row; unroll by `UiMotion.Of`); taps by `TsTap.Hook`; `PlaceFloat.uss` with tokens only; `kit_catalog.py` regenerates `kit.md`; `KitUseGuardSpec` level 4 list.
3. **Tokens**: map to the existing `--ts-ontap-*` where they name the same thing; new `--ts-cmp-place-float-*` for the rest, in `valores.md` and `Theme.default.asset` (4 looks, same value), `theme_values`/`token_lint` green.
4. **Client** `OnTapView` (plain class): builds `TsPlaceFloat` from `OnTapPlaceWords`, the row and the kinds; maps actions (Media toggles the kinds, Save its saved face, body → About when the row has it); `Content` = `UiDocumentContent` on the part; `Attach(panel)` hands the panel's held shape/line width/touch floor through the part; keeps the read API the tests use (`Buttons`, `Button(a)`, `Kinds`, `Main`, `Ties`, `Split`, `RampAlpha/RampMet`, `Balloon`, `Saved`, `MediaOpen`, `Part`) plus `Root` for the old `View.Q(...)` reads. `OnTapPlaceWords.Of` stays (data). `OnTapHost`: only `view.Content`/`view.Root` names; no look.
5. **Labels**: the On tap keys' words are in the decided prints (ot5 open, both styles) but not in `kit.md` «Labels by opt-in» → add the row «Guide · About · Media · Save (each key's word) | `TsPlaceFloat` (On tap) | the decided ot5 prints read them under the discs / on the tapes; OT-01..134» (Q1).
6. **Depth**: §3 above.
7. **Defects**: §4 above, each at its owner.
8. **Demos + Editor**: 1.2.5 Messages & Guide gains the row «Place float» (both forms, ▶ Messages page) and its token rows; `ComponentGalleryV12Page.OnTap` builds the bunch from `TsPlaceFloat` (Q3: the gallery is outside Paths); 1.2.8 «On tap in the world» ▶ unchanged, proved to open; `EditorIndex.json` + `EDITOR_INDEX.md` regenerated.
9. **Guards / baselines**: `kit_lint.baseline` loses the 12 On tap lines (`round_check` baseline rule); `GlobalSkinGuardTests` OnTap allowances deleted; `UiKitGuardTests`, `MotionGateGuardTests`, `KitUseGuardTests` green on the new part.
10. **Prints** (first sheet ≤ 45 min from step 2): `ontap.jpg` 4 looks × 5 states beside `ot5/open__*`, `def5__*`, `bu2__*`; flat wall photo row.
11. «ready for review» → reviewer → final run: `OnTapWorldSceneTests`, `OnTapSceneTests`, `OnTapFlowTests`, `PanelLiftRuleTests`, `WallOnTapPieceRulesTests`, `WorldLayersTests`, `WorldOwnerGuardTests`, `GlobalSkinGuardTests`, `UiKitGuardTests`, `MotionGateGuardTests`, the resolver's tests, `EditorIndexTests`; `round_check U-CL-WALL --compile`.

### 6. Dimensions
- **design**: kit `TsPlaceFloat` (new L4, from `FullBalloonView`, `TsIconButton`, `TsMark`, `TsText`, `TsIcon`, `TsVolume`, `SubRowView`, `TsHalo`), tokens `--ts-ontap-*` + new `--ts-cmp-place-float-*`, `TsMark` (defect 1), top bar search (defect 2, if still there), mockups `ot5/open`, `def5`, `bu2`. Skeleton: n/a (a wall panel's content, not a page; the container places it).
- **code**: `Services/Runtime/Ui/Components/Balloon` (kit part), `Wall/Runtime/OnTap/World` (thin `OnTapView`, `OnTap.uss` deleted), `Wall/Runtime/Rules/OnTap` (`OnTapDepthRule` deleted), `Rules/World` (`PanelLiftRule` header), marker label owner (defect 3), guards, tests.
- **editor**: 1.2.5 «Place float» row + token rows (▶ Messages page); 1.2.8 On tap demo still opens.
- **data**: n/a: no data file or key changes (`app/on-tap.json` untouched).
- **settings**: from the container: `wall.pointers` off hides the chevron and glow (unchanged; `OnTapWorldSceneTests`).
- **navigation**: from the container: ‹ closes an open On tap first (unchanged; `OnTapWorldSceneTests`); n/a path (a wall state, no page).

### 7. Questions (rec. taken until answered)
- **Q1** On tap's key words are not in «Labels by opt-in» though the decided prints show them → **add the row** (step 5); the alternative (no words) changes the decided look.
- **Q2** Paths: `Wall/Runtime/Records/OnTapPieceRecords.cs` (delete the dead `TapDepth`) and `Services/Dev/ComponentGallery/*` (the gallery's bunch → the kit part; the 1.2.5 ▶ page) are outside Paths → **please add both**; without them: `TapDepth` stays dead (one report line) and the gallery keeps its hand-built bunch.
- **Q3** `--ts-ontap-panel` is 290 (phone) / 348 (tablet) in the decided format table, the client draws 280 → **take the token** (10 pt wider on a phone, the tablet width finally honoured); say if 280 must stay (then a format cell change).
- **Q4** Option A vs B vs C (§2) → **A**.
- **Q5** `_todo.md` «Decidido 26 Dez: no free spot on the edge → the small form» is behaviour (round Out: the container's rules) → **not built here**; it waits for the next On tap behaviour round.

## Go
Plan A accepted. Q1 yes (labels row for TsPlaceFloat in kit.md). Q2 both paths added. Q3 take the token (290/348). Q4 A. Q5 not here (next On tap behaviour round). OnTapDepthRule deleted with its tests. Fix defects 1-4 at their owners; reproduce 3 with a failing test first.
