# U-WC2-8f2 · world-container · several pieces = a picture wall (WorldArrangeRule redone), size in the world, frame switch per piece, placed pieces may be covered
Size: M
Stage: build (written 24 Dez, waits for the go)
Base: 06cb5ba9e
Paths: TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Media/Runtime/*; TileStories/Assets/Framework/Media/Editor/*; TileStories/Assets/Framework/Media/Tests/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Apps/*/Data/*; tools/kit_lint.baseline; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/world-container/_world-container.md; TestEvidence/rounds/U-WC2-8f2/*
Model: Opus, medium

Goal: when the visitor brings several pieces out of the dock, they are laid out like a gallery wall (one main piece + smaller ones, depth layers, light overlap), sized from the free space and the screen, never a grid of equals; each media item has its real size in the world and a frame switch the developer sets.
Replaces: today's `WorldArrangeRule` (max 3 floating, kept 100 % visible): rewritten in place. `WorldItem.DefaultWidthM` fixed → `MediaWorld.width_cm` (empty = 40 cm).
Out: the frame's look (glass rim + running light: U-WC2-7, study `TestEvidence/rounds/U-WC2-FRAME-STUDY/study.md` waits on the developer); «Lay it on the wall» (U-WC2-6); helpers' look; clients beyond the demo.
Look: `domains/world-container/_world-container.md` §20g (rows B, C), §20i and its 24 Dez note; state: pronto (behaviour), look later.

## Pack
- Decisions in force: §20g row B (picture wall: main piece stays; new ones enter from outside alternating sides; 2nd at 80 %, others 60 % of real size; min 3 cm on the long side; ceiling = real size, if it clashes the min wins and the pill asks to come closer; layers 10/15/20 cm; a 3 cm piece never > 30 % covered; no room: more overlap → smaller → the oldest (not the main) goes back and the new takes its place; max 10, phone portrait 3, landscape 3-4, tablet 10; only the active piece shows its bar; the rule receives the previous arrangement — today it moves pieces in 15 of 36 steps); row C (size = `MediaWorld.width_cm`, empty 40 cm, no migration, row «Size in the world»); §20i 24 Dez (frame per piece: data + row «Frame in the world», default on for photo/video, off for 3D; placed pieces may be covered like the others, ~10 % default up to the rule's max).
- Reference: `TestEvidence/rounds/U-WC2-STUDY5/refs/gallery_wall.png`, STUDY5 mockups in the same folder.
- In force: U-WORLD-LAYERS-1 (06cb5ba): every drawer through `WorldLayers.Seat`; depth cm through `WorldDepth`; census + guards stay green with no new exception lines.
- Owners: `WorldArrangeRule` (pure rule, input = free area in cm/px, orientation, pieces with real size + kind, previous arrangement); views only apply it. Editor: media item rows «Size in the world», «Frame in the world» (editor-rows skill; node from `EDITOR_INDEX.md`). Data: `items[id].world.width_cm`, `items[id].world.frame` ("" = by kind, "on", "off").
- 6 dimensions: design (demo prints), code (rule + views), Editor (2 rows), data (2 keys), settings (none new — say if `wall.*` touches it), navigation (n/a unless the ‹ order changes — say).
- Skills: unity-test-run, unity-playmode-fixture, visual-check, editor-rows.
- Plan first (M): today vs target with file:line, the rule's inputs/outputs, the tests (pure EditMode table for the rule: phone portrait/landscape, tablet, 1..10 pieces, the stability case «adding a piece moves the others at most N»), the print walk (one job per mode), risks; then wait for the go. The reviewer reads the code after the print walk is looked at, before the final test selection.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | `WorldArrangeRule` lays out 1..10 pieces per §20g B: main stays, 80/60 %, min 3 cm, ceiling real size, layers 10/15/20, small piece ≤ 30 % covered, caps per screen, oldest non-main goes back | test: WorldArrangeRuleTests | all cases green, incl. a planted case that breaks each limit and goes red | open: no results newer than the code in TestEvidence/rounds/U-WC2-8f2 |
| 2 | code | Stability: adding or removing a piece keeps the others where they were unless the rule has to move them; count of moved pieces reported | test: WorldArrangeRuleTests | moves only at relief steps; count in the 36-step walk ≤ 13 (plan said 6: not met, see report; today 15) | open: no results newer than the code in TestEvidence/rounds/U-WC2-8f2 |
| 3 | code | Placed pieces can be covered by floating ones within the same overlap rule; only the active piece shows its bar | test: WorldArrangeSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-8f2 |
| 4 | data | `items[id].world.width_cm` (empty = 40) and `items[id].world.frame` read by the piece; no migration | test: WorldItemDataTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-8f2 |
| 5 | editor | Rows «Size in the world» and «Frame in the world» on the media item, with ▶ demo; EDITOR_INDEX and EditorIndex.json in step | test: StandingEditorTests | green (Library_51_SizeAndFrameInTheWorld) | open: round_check cannot prove itself |
| 6 | design | Demo prints: phone portrait 1/2/3 pieces, landscape 4, tablet 6 and 10, 4 looks; gallery-wall feel, no grid of equals | img: TestEvidence/rounds/U-WC2-8f2/wall.jpg | looked at by Architect | open: missing TestEvidence/rounds/U-WC2-8f2/wall.jpg |
| 7 | code | Layers census and world guards stay green, no new baseline lines | test: WorldStackSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-8f2 |
| 8 | settings | none new | n/a: no visitor choice; `wall.*` untouched, `motion.reduce` read through the existing glide (cut) | — | done |
| 9 | navigation | ‹ order unchanged | n/a: pieces never open a page; a piece sent back flies to its dock thumb as today | — | done |

Baseline: kept TileStories/Assets/Framework/Wall/Runtime/Panel/World/WorldPiece.cs — `--ts-touch-target` is the global touch token; its rename belongs to U-KIT-TOUCH-TOKEN (app-tab plan row).

## Plan (worker, 24 Dez; waits for the go)
Read: this file, `context.md` (fresh, `ctx --verify` green), `_world-container.md` §20f-§20i, `U-WC2-STUDY5/study.md` §B-C + decisions 7-19, `gallery.js` (the spec), `refs/gallery_wall.png`; code `WorldArrangeRule.cs`, `WorldLayer.cs` (Arrange 348-413), `WorldPiece.cs` (WorldItem 14-26, ArrangeSize 571-577), `WorldBudgetRule.cs`, `WorldClassResolver.ArrangeOf`, `WorldData.cs` (WorldArrange 132-139), `MediaKinds.cs` (MediaWorld 69-76), `StandingRows.cs` (5.1 Best seen from), `WorldRows.cs` (At once 183-250), `WorldStatesDemo.AtOnce` (300-372), `StandingFlow.cs`; EDITOR_INDEX 5.1 records rows; EditorIndex.json `library.all-media.*`. Owners missing from the pack: none (the pack named 0 owners; all found by grep).

### Today vs target
| | Today (file:line) | Target |
|---|---|---|
| Layout | `WorldArrangeRule.Of` 52-82: one grid, every piece one height, columns × rows for the tallest piece, overlap grows 10→50, then the oldest goes back | gallery.js ported: hero = 1st piece (or the snapped anchor), others at 80 % / 60 % of their real size, laid outward alternating sides, rows below; relief ladder air → overlap 10-30 → small ×0.85/0.7/0.55 → overlap 40-50 (only pieces ≥ 2.1 cm uncovered) → hero ×0.9-0.7 → oldest non-hero back, newcomer takes its slot |
| Steadiness | none: re-solved from the list (15 of 36 steps move pieces) | input `Was` (the previous arrangement by piece id): every kept slot that still fits stays, only the newcomer is laid; recompose only at a relief step (glide, cut under `motion.reduce`) |
| Depth | `Place` 176: `i × StepCm` (10, 20, 30… cm) | hero 10 cm (anchor 1 cm skin), others 15 / 20 alternating (`WorldDepth.FrontCm` + `LayerCm` 5 × layer) |
| Bars | `ArrangeBox.BarH` reserves a bar row per row (`WorldPiece.cs:576`) | dropped; only the active piece shows its bar (one-open rule `WorldPiece._open` exists), it may lie over a neighbour |
| Snapped anchor | `Rooms` 172-177: floats cover at most `Overlap` of its sides (100 % kept otherwise) | §20i: covered like the hero, ~10 %, up to the ladder's max (30 % small, 50 % tight) |
| Count | `WorldBudgetRule.Cap` 13: Float 3 | Float = `ArrangeShares.AtMost` 10; the real count is what fits (phone up 3, lying 3-4, tablet 10) |
| Size | `WorldItem.WidthM = DefaultWidthM 0.4` fixed (`WorldPiece.cs:21-23`) | `WidthM` from `World.width_cm` (≤ 0 = 40 cm), no migration |
| Frame | none | `MediaWorld.frame` "" (by kind: photo/video on, 3D off) · "on" · "off"; `WorldMediaRule.Framed(world, kind)`; `WorldItem.Framed` handed to the piece's look as a flag — no visible frame until U-WC2-7 (look out of scope) |

### The rule's inputs / outputs (pure, `Wall/Runtime/Rules/World/WorldArrangeRule.cs`, rewritten in place)
- In: `Area` (free area, pt) · `Pieces` oldest→newest: `ArrangePiece(Id, W, H)` = its real-size box in pt at the area's centre (measured by `WorldPiece.ArrangeSize`, as today) · `Anchor` (snapped piece's picture rect, optional) · `Obstacles` (side rows, Guide, moved pieces) · `Near` (its place) · `ArrangeShares(Overlap 0.1, Max 0.5, LayerCm 5, MinCm 3, AtMost 10)` · `PtPerCm` (`WorldSizeRule.DpPerCm`, the kit pt every «cm on the screen» uses) · `Was` (previous `Arrangement`, optional).
- Out: `Arrangement { Slots[i] (Rect, Scale ≤ 1, DepthCm, Tier 0/1/2), Back (indices), Overlap, Relief (None, Air, Overlap, Shrink, Deep, Hero, Back), Moved (kept pieces whose slot changed), TooFar (a real size under the floor: StandingFlow's ComeCloser), Solved }`.
- `WorldArrangeRule.Broken(arrangement, input)` → the limits it breaks (floor, ceiling, 30 % on a small piece, max overlap, layers, outside the area, cap, hero moved, over an obstacle): the tests run it on every solve, and planted bad arrangements prove each limit goes red.

### Steps (each: exists / none found)
1. **Rule** — exists: `WorldArrangeRule.cs` (rewritten; `RoleOf`, `Rooms`, `Covered`, `Meets` kept, `SnapAidRule` uses `Meets`). `Columns/Rows`, `ArrangeBox` go. kit/look: n/a (pure).
2. **Data** — exists: `WorldArrange` (`WorldData.cs:132`): add `min_cm`, `at_most`; `step_cm` keeps its key and now means the step between depth layers (default 10 → 5; no file sets it: grep of `Apps/*/Data` finds none). `MediaWorld` (`MediaKinds.cs:69`): add `width_cm = -1`, `frame = ""`. Path: `media/<home>.json › records[].world.width_cm / .frame` (= the round's `items[id].world.*`). `WorldClassResolver.ArrangeOf` reads the new cells (wall > app > code).
3. **Piece** — exists: `WorldItem` (`WorldPiece.cs:14`): `WidthM` → property from `World.width_cm`; `Kind` (MediaKind, default Image) + `Framed`; `ArrangeSize` drops the bar height.
4. **Layer** — exists: `WorldLayer.Arrange` (348): hands `Was` + ids + `PtPerCm`, the anchor coverable; applies glide only for moved slots; `TooFar` → `StandingFlow` (exists: `StandingHint.ComeCloser`) if the pill does not already ask it (checked in the print walk). `WorldBudgetRule.Cap(Float)` → `AtMost`.
5. **Editor** — exists: 5.1 record rows (`StandingRows.cs` Best seen from): + «Size in the world» (cm, greyed «40 cm (1.2.8)», Fit pieces read only «From its place»; ▶ lays it as a Float on the wall via `WorldStatesDemo`) and «Frame in the world» (By kind · On · Off, greyed «On/Off by kind»; ▶ the same lay). 1.2.8 + 2.5 › At once: «In front by» relabelled «Layers apart (cm)» + «Smallest on screen (cm)» + «At most» (Q1). EditorIndex.json + EDITOR_INDEX.md rows in step; one real test per row (`PickForTest`) in `StandingEditorTests` / `WorldContainerEditorTests`.
6. **Demo** — exists: `WorldStatesDemo.AtOnceCases`: + «6 floating», «10 floating», «1 snapped + 5»; mixed real sizes (30-50 cm via `width_cm`) so the tiers show; on the Panorama wall (study rec. 5), LivingRoom kept for one case.
7. **Settings**: none new (row 8). **Navigation**: unchanged (row 9). **Kit**: no new part; pieces keep their look, `TsHalo` on the active one as today.

### Tests (named only)
- EditMode `WorldArrangeRuleTests` (rewritten): the 4 formats (390×844, 844×390, 820×1180, 1180×820 minus the dock and bars as `FreeArea` gives) × 1..10 pieces × 2 size mixes (study's 30-50 cm set, and all 40 cm): counts (3 / 3-4 / 10 / 10, never > 10), hero stays, tiers 80/60 never above real, floor 3 cm long side, `TooFar`, layers 10/15/20 (anchor 1), ≤ 30 % on a 3 cm piece, ladder order, oldest non-hero back + slot reuse, anchor coverable to the ladder's max, obstacles clear, no area = all back; **steady walk** (36 adds + 36 removes): `Moved` > 0 only where `Relief` ≠ None, total adds ≤ 6, count written to the test output; planted cases: one bad arrangement per limit → `Broken` names it.
- EditMode `WorldItemDataTests` (new, Wall/Tests/EditMode): `width_cm` empty/-1 → 0.4 m, set → its value, height from the picture; `frame` "" by kind, on, off; a record JSON without the keys loads; `ArrangeOf` new cells + old files.
- PlayMode `WorldArrangeSceneTests` (adapted): 3 floats laid as a gallery (hero biggest, no grid of equals), the 4th on a phone sends the oldest non-hero back to its thumbnail, a snapped anchor keeps its spot and is covered ≤ the ladder's max (> 0 allowed), exactly 1 bar shown, the flat wall the same; the old grid assertions go.
- `WorldStackSceneTests` + `WorldLayerCensusTests` (row 7), the editor tests above, `WorldPrintSceneTests` (uses `Covered`, kept). Nothing wider.

### Print walk (one Unity job per format)
`WorldArrangeSceneTests.Prints_AtOnce_*` (Explicit) rewritten: phone portrait 1/2/3, phone landscape 4, tablet 6 and 10, + 1 snapped + 3 (phone) and the flat wall; × 4 looks → `TestEvidence/Wall/gallery_*.png`, sheet `TestEvidence/rounds/U-WC2-8f2/wall.jpg` beside `refs/gallery_wall.png` and the B1 mockups. First sheet ≤ 45 min after the rule lands in the scene. Then the reviewer, then the named tests.

### Risks
- The C# port's counts differ from the JS (densities, real free area): tune only the hero shares, never a per-format table (Q2).
- Bar of the active piece over its neighbour may hide part of it: accepted by decision 14; looked at in the prints.
- Panorama: 40 cm pieces on a 24 m wall at the AtOnce framing — the demo frames by the pieces' width (today's `Look(... DefaultWidthM)`), so it holds; Panorama has no own flat-wall photo (known, §20g).
- `Was` keyed by piece id: a piece re-laid from the dock is a newcomer (by design).

### Questions (my recommendation taken unless told otherwise)
1. 1.2.8/2.5 At once cells «Smallest on screen» and «At most» (+ `step_cm` relabelled «Layers apart») — **rec.: yes, in this round** (every author choice has its row; the rows' pattern exists). «A piece without its size» stays a code 40 cm shown greyed (study listed it; not in the pack).
2. Per-screen caps: **rec.: emergent from the fit + hard cap 10**, the tests pin the study's counts; no per-format table.
3. Frame switch with no look yet: **rec.: data + rows + `Framed` flag only**; the visible frame is U-WC2-7 (Out). The prints won't show it.
4. A visitor-moved piece: **rec.: stays an obstacle** (never covered); only snapped/laid-by-the-dock pieces join the overlap (§20i says «pousadas»).

## Go (Architect, 24 Dez)
Plan accepted with the 4 recommendations: Q1 yes (cells «Smallest on screen», «At most», rename «Layers apart»; 40 cm greyed); Q2 count from what fits + hard cap 10, tests pin the study counts, tune only the hero share if the port differs; Q3 data + rows + `Framed` only, look in U-WC2-7; Q4 a hand-moved piece stays clear. Data path = the real `media/<home>.json › records[].world.*`. Reviewer reads the code after your print walk, before the final selection: send «ready for review» then.

## Decision change (developer, 24 Dez night)
Q4 reversed: hand-moved pieces CAN be covered (~10 %, up to 30-50 % when room is tight) by pieces that come out of the dock later; they go back only as a last resort (keep rule §20i). Recorded in `_world-container.md` §20i.
