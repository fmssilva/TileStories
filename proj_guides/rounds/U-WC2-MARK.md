# U-WC2-MARK · world-container · wall marks under the pieces
Size: M
Stage: plan
Base: 322dcf2
Paths: TileStories/Assets/Framework/Wall/Runtime/Rules/*; TileStories/Assets/Framework/Wall/Runtime/Panel/World/*; TileStories/Assets/Framework/Wall/Runtime/Markers/*; TileStories/Assets/Framework/Wall/Runtime/FlatWall/*; TileStories/Assets/Framework/Wall/Runtime/Lines/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; proj_guides/domains/world-container/*; TestEvidence/rounds/U-WC2-MARK/*
Model: Opus, medium

Goal: a piece laid or floating in the world is never covered by the wall's own marks. The place's medallion, its name label («The Camera»), other markers and their lines go under any piece in front of them, by one stacking rule: wall marks < laid piece < floating piece < its controls. A mark whose piece covers it stays reachable: the medallion shows as a small tab at the piece's edge, or the wall is inert while a piece is held (U-WC2-1).
Replaces: today's order, where the medallion and label draw over the piece (prints of 8g, 8QA, 8c, 8f).
Out: marker look and LOD (markers domain), the piece gestures, the arrangement (8f), Follow (8c).
Look: `domains/world-container/_world-container.md` §19 R2 (a) «regra da escada (marcador por baixo da peça pousada) no `MarkerOverlapResolver`»; review-page question (8QA, «medalhão atrás da peça», rec. yes, followed until he answers); state: plan ready, look = today's kit parts.

## Pack
- Decisions in force: §19 R2 open item (a) · §19 header rule (6 dimensions, skeleton only, demo before client) · U-WC2-1: the wall is inert while a piece is held · §20c: the wall's markers and interaction points go inert while the visitor handles a piece.
- Mockups: the 8QA print `TestEvidence/rounds/U-WC2-8QA/real_states.jpg` (the defect); `design_review/wc2d_world.html` (pieces over the wall).
- Owners: `MarkerOverlapResolver` · the marker / label render order (find the owner: uGUI canvas order, sorting, or world depth) · `WorldLayer` (piece order) · `WorldStatesDemo`.
- Restrictions: one stacking rule in the skeleton, never per client; no new kit part; no new look token unless the tab needs one (then the `--ts-cmp-` prefix); flat wall the same (1 print).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | snapped, floating ×3 and Follow-away prints with the place medallion and label under the pieces; 4 looks + flat wall | img: TestEvidence/rounds/U-WC2-MARK/marks.jpg | no mark over a piece; the covered place stays findable | open |
| 2 | code | the stacking rule: wall marks < laid < floating < controls; a mark covered by a piece moves under it or shows its tab | test: MarkerOverlapResolverTests | green | open |
| 3 | code | real lays: a tap on a covered medallion hits the piece, not the marker; after the piece leaves, the marker is tappable again | test: MarkerUnderPieceSceneTests | green | open |
| 4 | editor | n/a unless the tab needs a row | n/a: no author choice | — | open |
| 5 | data | n/a: no data | n/a: no data | — | open |
| 6 | settings | n/a: no visitor choice | n/a: no visitor choice | — | open |
| 7 | navigation | n/a: the same page state | n/a: same page state | — | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`.
