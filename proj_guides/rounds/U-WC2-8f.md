# U-WC2-8f · world-container · several pieces: arrangement
Size: M
Stage: plan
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
