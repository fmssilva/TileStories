# U-WC2-8f · world-container · several pieces: arrangement
Size: M
Stage: build
Base: e5769a1
Paths: TileStories/Assets/Framework/Wall/Runtime/Rules/World/*; TileStories/Assets/Framework/Wall/Runtime/Panel/World/*; TileStories/Assets/Framework/Wall/Runtime/Data/WorldData.cs; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/StreamingAssets/*; proj_guides/domains/world-container/*; TestEvidence/rounds/U-WC2-8f/*
Model: Opus, medium

Goal: when the visitor has several pieces out at once, they are arranged by one pure rule on any device and orientation. Each new piece sits ~10 cm in front of the last and covers ~10 % of it, the newest on top. The grid adapts to give the biggest piece size (phone portrait 2 columns, landscape 3 in a row, tablet 2×2 / 3+1). Without room, the overlap grows to 50 %, then the oldest goes back to the dock. A snapped piece is the anchor: floating ones arrange around it, covering ≤ 10 % of its edges. The card / On tap panel never covers a laid piece.
Replaces: the `FloatSlot` / `RestScales` ladder (deleted); `WorldFlyRule` stops arranging (it only flies).
Out: gestures, Follow/Stay (8c), the flight and the printer (8a/U-WC2-4), the look of rest (today's kit parts), markers.
Look: `domains/world-container/_world-container.md` §19 R5, §20 (several pieces), §20c (any device, slight overlap of the newest over the oldest); state: plan ready, look = today's kit parts.

## Pack
- Decisions in force: §19 R5 (whole text) · §19 header rule (6 dimensions, skeleton only, demo before client) · §20c «programar em termos genéricos para todos os aparelhos… sobrepor ligeiramente os mais recentes sobre os mais antigos» · budget ≤ 3 Float (`WorldBudgetRule`, U-WC2-1) · 8a older pieces wear the bar `Folded` · 8c: only the active piece follows; the others act as Stay.
- Mockups: `design_review/wc2c.html` and `wc2d_world.html` (several pieces); print paths in §20c/§20d.
- Owners: `WorldArrangeRule` (new, pure) · `WorldFlyRule` · `WorldSpotRule` (+ laid piece as obstacle) · `WorldBudgetRule` · `WorldStatesDemo` At once · Editor 1.2.8 › At once (`WorldRows.cs`) · data `app/world.json › arrange {overlap, overlap_max, step_cm}`.
- Restrictions: no new kit part, no new look token; clients make no call change; all sizes in free-area points (never screen pixels or fixed devices); flat wall: same arrangement (1 print or n/a with reason).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | 1-4 pieces floating, and 1 snapped + floating, phone portrait/landscape and tablet portrait/landscape, 4 looks + flat wall | img: TestEvidence/rounds/U-WC2-8f/arrange.jpg | newest on top, 10 % overlap, nothing under the bars, the card never on a laid piece | open |
| 2 | code | the arrangement in 4 formats × 2 cases; 10 % → 50 % → the oldest goes back; the anchor covered ≤ 10 % | test: WorldArrangeRuleTests | green | open |
| 3 | code | real lays in PlayMode: the 4th piece sends the oldest to the dock; the card panel avoids a laid piece | test: WorldArrangeSceneTests | green | open |
| 4 | editor | 1.2.8 › At once: Overlap · Overlap at most · In front by, with ▶ to the At once demo | test: WorldContainerEditorTests | green | open |
| 5 | data | `arrange {overlap 0.1, overlap_max 0.5, step_cm 10}` read with defaults; old files load | test: WorldArrangeRuleTests | green | open |
| 6 | settings | n/a: no visitor choice | n/a: no visitor choice | — | open |
| 7 | navigation | a piece sent back goes to its own dock; no path entry | test: WorldArrangeSceneTests | green | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`.

## Plan (worker, 24 Dez; plan stage, waiting for the go)
Read: `context.md` (L0, rules, L1 Wall, kit card, app-tab rules, L2 Rules/World, Panel/World, EditMode, data app.world, fixtures; `--verify` fresh); `_world-container.md` §19 rules + R4/R5, §20c, §20d, §20e; `U-WC2-STUDY4/study.md` §5; mockups `wc2d/s1_two, s2_three, s3_tight, s4_snapped, s9_formats` (opened; s5/s6 = rejected options). Code read: `WorldFlyRule`, `WorldBudgetRule`, `WorldSpotRule` (header + callers), `WorldPiece` (Tick, FloatSpot, WithBar, Return), `WorldLayer` (Admit, PieceClear, Band), `WallPanelView.Place`, `OnTapHost` (uses WallPanelView), `WorldStatesDemo`, `WorldRows` (At once, Snap/Shares two-level pattern), `WorldData`, `WorldClassResolver`, `EditorIndex.json` (at-once row), tests listed below. Owners missing from the pack: none (WallPanelView is the card/On tap panel's owner, reached through Panel/World). Unity: MCP answers; `compile.py` 0 errors (25 projects; stale csproj note only).

### What exists
- `WorldFlyRule` arranges today: `RestScales {1, .8, .64, .5}` + `TryFloatSlot` / `FloatSlot` / `Least` / `Candidates` (free slot near the marker's x, top of band first, smaller, else least overlap); `Away` (way back: dock row, else nearest edge) and `Meets` (rect meets rects + gap; also used by `SnapAidRule.Rest`).
- `WorldPiece.FloatSpot`: each Float piece (no spot) solves its own slot once (`_floatAt`, world-fixed), against `WorldLayer.PieceClear(this)` (side rows, Azu, the others' `RestRect`/seen+bar); `_rest` = the ladder's scale (grow eases in the flight). No depth step: every piece sits `LiftM` (1 cm) off the wall; pose depth (8h) is the visitor's.
- `WorldBudgetRule` (U-WC2-1): Snap 1 · Overlay 1 · Float 3 · Pass 1; `WorldLayer.Admit` sends the oldest of a verb back (`Return` → its own dock rect `_origin`, else `Away`). Stays as is.
- `WorldSpotRule`: pure free-side solver + `Fit` ladder; `WallPanelView.Place` gives it hard = own place + Side rows + band obstacles, soft = other markers. Laid pieces are not obstacles today. On tap's panel is a `WallPanelView` (OnTapHost:163), so one change covers card + On tap.
- At once: 1.2.8 row `app.design-system.in-the-world.at-once`, passive, text `WorldRows.AtOnce()` (caps); no demo of its own (the ▶ is Place states'). Several pieces today appear only in `WorldStatesDemo.Print` (1 snap + 2 Float), `Toward(two)`, `Standing(two)`, `LayEntry`.

### Dimensions
| Dimension | Mark | Owner and change |
|---|---|---|
| design | done here (no new part/token) | today's rest look; older pieces' bar `Folded` (8a, `FoldBar`); the newest on top by depth; card/On tap gives way. Prints: `arrange.jpg` |
| code | done here | `WorldArrangeRule` (new, pure, `Rules/World`); `WorldLayer.Arrange` (one owner of the set); `WorldPiece` asks it instead of `FloatSpot`'s ladder; `WallPanelView.Place` + laid pieces as hard obstacles; `WorldFlyRule` loses the ladder |
| editor | done here | 1.2.8 › At once: Overlap · Overlap at most · In front by (+ 2.5 mirrors, Q2), ▶ on the At once row → `WorldStatesDemo.AtOnce` |
| data | done here | `WorldArrange {overlap, overlap_max, step_cm}` on `WorldDocument` (`arrange`), empty cells = code defaults 0.1/0.5/10; resolver `WorldClassResolver.ArrangeOf` (wall > app > code) |
| settings | n/a | no visitor choice (`motion.reduce` already gates the glide through `FlyFrame`) |
| navigation | from the skeleton | a piece sent back = `WorldPiece.Return()` → its own `_origin` dock rect (else `Away`); no path entry |

### Exact changes
1. **`Rules/World/WorldArrangeRule.cs` (new, pure).** In free-area points (the `WorldLayer.Band` rect; never screen px/devices).
   - In: `area`, pieces oldest→newest `(w, h, barH, barW)` at natural seen size, `anchor` (snapped piece + its bar, or null), `obstacles` (side rows, Azu), `near` (the place's marker point), `ArrangeShares {Overlap, Max, StepCm}`, `floor` (short side ≥ 2 × `--ts-touch-target`), gap.
   - Solve: for overlap o = Overlap, then +0.1 steps to Max: for every cols c = 1..n (rows = ⌈n/c⌉, short last row centred: 2+1, 3+1), the largest scale s ≤ 1 with c·w·s − (c−1)·o·w·s ≤ room W and rows likewise (each row's height + bar room); keep the (c, o) with the largest s; ties → fewer rows. First o where s·short side ≥ floor wins. None at Max → drop the oldest (into `Back`) and solve n−1.
   - Placement: all floating → the block centred on `near`, clamped into the area, slid off obstacles (`Meets`); with an anchor → the same grid in the largest of the 4 rooms round the anchor (left/right/above/below), each room widened into the anchor by `Overlap` of its edge, so a float covers ≤ 10 % of the anchor's side.
   - Order: the newest last (right/bottom), on top; never over another piece's bar (bar strip = hard); `Depth(i) = (i+1)·StepCm` in front of the anchor/wall (anchor 0).
   - Out: `Arrangement {Slots[i] (rect, scale, depthCm), Back (indices), Overlap used}`. `Meets` moves here from `WorldFlyRule` (SnapAidRule calls it).
2. **`WorldFlyRule`**: delete `RestScales`, `FloatSlot`, `TryFloatSlot`, `Least`, `Candidates`, `Meets`; header says it only flies (+ `Away`).
3. **`WorldLayer.Arrange`**: one solve over the layer's floating, untouched (`!Handled`, `!Carried`, `!Returning`) no-spot pieces + the snapped anchor (the one Snap of the budget, when on screen), redone only when the set changes (laid, returned, closed, handled, snapped) or the free area flips orientation (Q3); `Back` → `piece.Return()`. `PieceClear` keeps side rows + Azu + handled pieces; arranged pieces no longer clear each other. `LaidRects()` (pieces + bars) for the panel.
4. **`WorldPiece`**: `FloatSpot` → reads its slot from `WorldLayer.Arrange`; a changed slot resets `_floatAt` and glides there (`FlyKind.Switch`, Reduce motion = at once); `_rest` = slot scale corrected for the depth (seen size at depth = slot size); new `ArrangeM` depth added in `Seat` beside the pose depth (not in `PiecePose`: Reset, magnets and `Guided(Depth)` stay the visitor's); a newer piece folds the older bars (`FoldBar`). Header updated.
5. **`WallPanelView.Place`**: `_layer.LaidRects()` → `FlatOf` → hard obstacles. No fit clear of them → the existing Fit ladder (shrink) → its fallback (Q4).
6. **Data** `WorldData.cs`: `WorldArrange` class + `arrange` field + `IsEmpty`; `WorldClassResolver.ArrangeOf` (0 < overlap ≤ max ≤ 0.9, step 0–50 cm, else the framework's triple). JsonUtility: old files without `arrange` load with empty cells (test). No StreamingAssets file carries `world.json` today, so nothing there to edit.
7. **Editor** `WorldRows.cs` + `EditorIndex.json`: rows `arrange-overlap` (%, 0–40, step 5), `arrange-overlap-max` (%, 10–80, step 5; under Overlap → warning + the framework's pair, as Squeeze/Burst), `arrange-step` (cm, 0–30, step 1), `Inherit.Number` like Shares, app + wall prefixes; At once row becomes passive + ▶ «▶ Several pieces on the Game view» (greyed out of Play), cycling the demo cases; `AtOnce()` text adds «, or when there's no room even at Overlap at most».
8. **Demo** `Dev/WorldStatesDemo.cs`: `AtOnce(session, int floats, bool snapped)` lays Float items from other places' photos (as `Print` does) + optionally the place's own snapped; cases 1·2·3 floats, 4 (the oldest back), 1 snapped + 2, a tight case (a dock row raised → 50 %); `Reset` clears them. Header updated.
9. **Domain doc**: §19 «Feito» row + R5 ✓ at close (Architect commits).

### Tests
- **`WorldArrangeRuleTests` (EditMode, new)**: 4 free areas from the 4 formats (390×844, 844×390, tablet 820×1180 / 1180×820 minus bars) × {floats only, 1 snapped + floats} × n = 1..4: portrait phone 2 cols, landscape 3 in a row, tablet 2×2 / 3+1; overlap of each neighbour pair = 10 % (±1 pt) while room; tight area → overlap rises in steps to ≤ 50 %, then `Back = [0]`; anchor side covered ≤ 10 %; no piece over a bar; inside the area, clear of obstacles; depths 10/20/30 cm, newest top; `Meets` cases moved from WorldFlyRuleTests; data: `ArrangeOf` defaults, wall > app > code, bad triples → defaults, a JSON without `arrange` loads (acceptance row 5).
- **`WorldArrangeSceneTests` (PlayMode, new, `WorldSceneStage`)**: real lays through `group.Lay`: 3 floats arranged, a 4th sends the oldest flying to *its own* dock rect and the budget counts 3 (rows 3, 7); the 50 % case sends the oldest back with only 3 laid; the card panel (`WallPanelView`) and On tap opened beside laid pieces never meet their rects; 1 snapped + 2: anchor kept, floats cover ≤ 10 % of it; flat wall same arrangement; `[Explicit]` print walk 4 formats × 4 looks × cases + flat wall → `TestEvidence/rounds/U-WC2-8f/arrange.jpg` (row 1).
- **`WorldContainerEditorTests`**: At once rows on the real window (3 rows, ranges, empty = framework), the ▶ greyed until Play, a press calls the demo once (row 4).

### Existing tests that depend on the old ladder
- `WorldFlyRuleTests.AFloat_RestsInAFreeSlot_NearItsPlace_ClearOfTheDockTheGuideAndTheOthers` and `AFullBand_HasNoFreeSlot_SoTheFloatRestsSmaller`: deleted (FloatSlot/RestScales gone); their still-true claims (clear of the dock and Guide, near the place) move to WorldArrangeRuleTests. `AGuidedPiece_…` uses `Meets` → `WorldArrangeRule.Meets`.
- `WorldPrintSceneTests.ThePrinter_SnapAndFloat_…`: «the two Float apart» and «the Float clear of the snapped piece» become «overlap ≤ the arrangement's share» and «the anchor covered ≤ 10 %»; «clear of the dock and the Guide», «no bar over another piece» stay. Its print (`Prints_TheFlightStrip_…`) will change.
- Unchanged, still green by design: `WorldFlyRuleTests.AtMostThreeFloat_…`, `PlaceGroupRuleTests` budget, `WallPanelSceneTests.TheBudget_…`, `WorldFlyRuleTests.APieceWithNoDockRect_…`, `OffWallSceneTests`/`PlacingHoldSceneTests` (`Floating` of a snap piece = Guide rest, not arranged). Run them in the round's job with the new fixtures.

### Risks
- Re-arranging older pieces when a new one arrives moves what the visitor reads (s1→s2 do move); glide + only on set change keeps it calm.
- Depth parallax: a piece 30 cm nearer at ~1 m is seen ~40 % larger; the slot scale must be solved at its depth or the 10 % overlap drifts (test measures seen rects, not world sizes).
- A crowded screen (3 floats + anchor + Azu + a docked sheet) can leave no spot for the card panel clear of the pieces → Q4.
- `WorldPiece.cs` is ~1090 lines; the file is touched, so it gets cleaned whole: the float/arrange block moves into the layer, not added to the piece.
- The flat wall's ortho camera: depth gives z-order only (no parallax); arrangement in points works the same.

### Questions (recommendation taken)
1. 2×2 / 3+1 on a tablet needs 4 pieces, but the budget is ≤ 3 Float → **rec.: keep the budget (U-WC2-1); 4 on screen = 1 snapped + 3 floating; the rule solves any n (tests to 4) so a client may raise the cap later; a 4th float sends the oldest back.**
2. Wall-level override (2.5) for the three rows? Round names 1.2.8 only; §17 says 2.5 = the same fields empty → **rec.: add the 2.5 mirrors (pattern of Snap/Shares, a few lines).**
3. When does the set re-arrange? → **rec.: on set change (laid, returned, closed, handled, snapped) and when the free area flips portrait/landscape; never on a turn of the phone (floats stay in the world, as today); a piece the visitor moved leaves the arrangement and is an obstacle.**
4. No spot for the card/On tap panel clear of laid pieces → **rec.: pieces are hard obstacles; the panel shrinks by its Fit ladder; if nothing still fits, it docks (today's no-fit behaviour) rather than covering a piece.**
5. «Overlap» step 10 % → 50 %: in 10 % steps → **rec.: yes (5 solves at most; no new Editor row).**

## Go (24 Dez, Architect)
Plan accepted, Q1-Q5 as recommended: the budget stays at ≤ 3 Float (1 snapped + 3 floating on a tablet; a 4th float sends the oldest back); the 2.5 wall mirrors are added; re-arrange only when the set changes or the free area flips portrait/landscape (glide, or jump under Reduce motion); a moved piece leaves the arrangement and becomes an obstacle; with no room, the card panel shrinks through its fit ladder, then docks; 10 % steps up to 50 %, with no extra row. Since `WorldPiece.cs` is touched, clean it whole: move the 8c Follow block into its own helper (it was flagged at the 8c close).
