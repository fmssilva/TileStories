# U-WC2-MARK · world-container · wall marks under the pieces
Size: M
Stage: build
Base: d443194
Paths: TileStories/Assets/Framework/Wall/Runtime/Rules/*; TileStories/Assets/Framework/Wall/Runtime/Panel/World/*; TileStories/Assets/Framework/Wall/Runtime/Markers/*; TileStories/Assets/Framework/Wall/Runtime/FlatWall/*; TileStories/Assets/Framework/Wall/Runtime/Lines/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Wall/Runtime/OnTap/World/OnTapHost.cs; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; proj_guides/domains/world-container/*; TestEvidence/rounds/U-WC2-MARK/*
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
| 1 | design | snapped, floating ×3 and Follow-away prints with the place medallion and label under the pieces; 4 looks + flat wall | img: TestEvidence/rounds/U-WC2-MARK/marks.jpg | no mark over a piece; the covered place stays findable | open: missing TestEvidence/rounds/U-WC2-MARK/marks.jpg |
| 2 | code | the stacking rule: wall marks < laid < floating < controls; a mark covered by a piece moves under it or shows its tab | test: MarkerOverlapResolverTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-MARK |
| 3 | code | real lays: a tap on a covered medallion hits the piece, not the marker; after the piece leaves, the marker is tappable again | test: MarkerUnderPieceSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-MARK |
| 4 | editor | n/a unless the tab needs a row | n/a: no author choice | — | done |
| 5 | data | n/a: no data | n/a: no data | n/a: no data | open: n/a needs a reason |
| 6 | settings | n/a: no visitor choice | n/a: no visitor choice | — | done |
| 7 | navigation | n/a: the same page state | n/a: same page state | — | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`.

## Plan (worker, 24 Dez; plan stage, waiting for the go)
Read: `context.md` (`--verify` fresh; L0, rules, L1 Wall, kit card, app-tab rules, L2 Rules, Panel/World, Markers, FlatWall, Lines, EditMode, fixtures); `_world-container.md` §19 rules + R2 open (a) + 8QA/8c notes, §12 inert rows, §20f; prints `U-WC2-8QA/real_states.jpg` (red and pink markers drawn over the piece's top-left corner, flat and AR), `wc2d/m8_ghost.jpg` (pieces over the wall; the mockup says nothing on marks). Code read: `MarkerOverlapResolver` (API, ApplyDisplacement), `LODController` (step 8), `POI_Marker.prefab` / `POI_Cluster.prefab` (world canvases, sortingOrder 0, leader LineRenderer 0), `MarkerSelectable`, `MarkerClusterSelectable`, `WorldLineView` (-20/-19), `FlatWallView` (photo -100), `PictureQuadContent` (Sprites/Default body 0, shadow -1), `PieceGizmoView` (1, ZTest Always), `OnTapHost` (panel renderers 50 every LateUpdate), `WallPanelView` (world UIDocument, no order of its own), `WorldLayer` (WorldRoot screen doc, ScreenUIHit), `PieceGestures` (Owns/Hit by `Order`), `WorldPiece` (Order, `_quad`, IsSnapped), `WorldStatesDemo` (Handling hides every marker). URP, transparency sort default. No Unity (another agent owns it). Owners missing from the pack: `OnTapHost` (Runtime/OnTap/World, not in Paths) → Q1.

### Who decides the draw order today (finding)
Nobody, as one owner. Every wall mark and every piece body is a transparent renderer in the default sorting layer at **sortingOrder 0** (marker and cluster world canvases from their prefabs, the leader lines, the piece quad on Sprites/Default); none writes depth (UI/Default and Sprites/Default are ZWrite Off). So URP falls back to **camera distance of each renderer's centre**: a marker's small billboarded canvas, its centre nearer the camera than the centre of a large piece 1 cm off the wall, draws last, on top (the 8QA print). The pieces among themselves are also by distance, while touch picks the highest `WorldPiece.Order` (draw and touch can disagree). Fixed numbers scattered in 5 files: photo -100, lines -20/-19, shadow -1, gizmo 1, On tap 50. `MarkerOverlapResolver` only spreads markers from each other in screen space; it knows no piece. Touch is already mostly right: `MarkerSelectable` drops a press `ScreenUIHit` gives to a piece (any piece, laid or floating); **`MarkerClusterSelectable` does not** (a tap on a cluster under a piece opens the cluster: a gap).

### The one stacking rule and where it lives
`Rules/World/WorldStackRule.cs` (new, pure, EditMode/PlayMode-tested), the only place a world sorting order is written:
| band | sortingOrder | who reads it |
|---|---|---|
| Wall (flat wall photo) | -100 | `FlatWallView` |
| Lines (halo, core) | -20 / -19 | `WorldLineView` (WP-59: under everything) |
| Marks (markers, clusters, labels, leader lines, their effects) | 0 | `MarkerView`, `MarkerClusterView`, `MarkerLeaderLine` (set at spawn, not left to the prefab) |
| Laid (snapped, untouched) | 10 + 2·rank (shadow) / +1 (body) | `PictureQuadContent` via `WorldPiece` |
| Floating (Float, Follow away, carried, handled) | 20 + 2·rank / +1; rank by `Order`, the carried/handled one last | same |
| Panel (On tap, card on the wall) | 50 | `WallPanelView` (its renderers, every frame, the loop moved from `OnTapHost`) |
| Controls (move arrows) | 60, ZTest Always | `PieceGizmoView` |
The bar, ✕/scale/Repor and Azu already sit in the screen documents (`WorldLayer.WorldRoot`, overlay): above every world renderer by construction. Ranks are capped inside each band (budget: 1 Snap + ≤ 3 Float); a piece's ghost (part behind the wall) is the same renderer, so it too goes over marks. The panel above the pieces follows touch today (`PieceGestures.OnPanel` wins before a piece) → Q2.

### How a covered place stays findable
- **The piece's own place: a tab.** `MarkerOverlapResolver.Tuck` (new, pure): a marker whose point lies inside its own place's piece quad (seen, px) moves to the nearest edge of that quad that is on screen and not the bar's edge, half its medallion showing outside (the half under the piece is hidden by the stack), label hidden, leader line from the existing displacement path. Enters ≥ r inside, leaves ≥ r outside (no flicker while a piece glides). Runs every LOD cycle after displacement, even with displacement off; a tucked marker skips displacement that cycle. A tap on the tab's visible half is outside the piece quad → `MarkerSelectable` → the place's On tap.
- **Other places' marks and clusters under a piece:** under it, no tab (Q3); reachable when the piece goes (Return, ✕, Follow away), by Find/minimap, and the piece's own bar.
- **While a piece is held or placed:** the wall is inert (`WorldLayer.Hold`, U-WC2-1/§20c) — exists, unchanged; the clusters join the ScreenUIHit check.
- No new kit part, token or look: the tab is today's medallion, moved (the ½ share is geometry, a rule constant like the resolver's, Q4).

### Dimensions
| Dimension | Mark | Owner and change |
|---|---|---|
| design | done here (no new part/token) | today's marker and piece looks; order by `WorldStackRule`; tab = the medallion at the piece's edge. Print `marks.jpg` |
| code | done here | `WorldStackRule` (new, Rules/World); `MarkerOverlapResolver.Tuck`; readers listed above; `MarkerClusterSelectable` ScreenUIHit check; `WorldLayer.PieceQuads(cam)` (px quads of every live piece, laid or floating, with its place id) for LODController |
| editor | n/a: no author choice | the demo case rides the existing 1.2.8 Place states ▶; no EditorIndex row |
| data | n/a: no data | — |
| settings | n/a: no visitor choice | — |
| navigation | n/a: same page state | — |

### Exact changes
1. `Rules/World/WorldStackRule.cs` (new): `const` bands above; `Piece(bool laid, int rank, out int shadow, out int body)`; `Rank(pieces)` by Order, carried/handled last, cap.
2. `Markers/World/MarkerView.cs`, `MarkerClusterView.cs`, `MarkerLeaderLine.cs`: their canvas / LineRenderer `sortingOrder = WorldStackRule.Marks` at Awake (prefabs keep 0; a guard test compares).
3. `Panel/World/PictureQuadContent.cs`: `SetOrder(shadow, body)` (no more literal -1); `WorldPiece.cs` hands it the rank each tick only when it changes (laid ↔ floating, set changes).
4. `Panel/World/PieceGizmoView.cs`: `WorldStackRule.Controls` instead of 1.
5. `Panel/World/WallPanelView.cs`: its renderers to `WorldStackRule.Panel` in its own LateUpdate; `OnTap/World/OnTapHost.cs`: its `SortingOrder` const and loop go (Q1).
6. `Lines/World/WorldLineView.cs`, `FlatWall/World/FlatWallView.cs`: read their band.
7. `Rules/MarkerOverlapResolver.cs`: `Tuck(markerPx, radiusPx, quad, barEdge, screen, wasTucked)` pure → offset or none; `ApplyTucks(units, cam, quads, state)` applies `ApplyMarkerOffset` + `SetLabelVisible(false)` and clears when free. `Markers/LODController.cs`: calls it after step 8 (outside the `dispEnabled` branch), quads from `WorldLayer.Of(session)?.PieceQuads(cam)`.
8. `Markers/World/MarkerClusterSelectable.cs`: `|| ScreenUIHit.IsClaimed(eventData.pressPosition)` (as MarkerSelectable).
9. `Panel/World/WorldLayer.cs`: `PieceQuads(cam)` (each live, not returning piece: place id, seen quad px, bar edge).
10. `Dev/WorldStatesDemo.cs`: `Marks(session, MarksCase)` — Snapped (own place under), Floats ×3 over neighbours (from AtOnce), Follow away (Hold + TurnAway); markers left on; Handling stops hiding markers (Q5). In the 1.2.8 Place states ▶ cycle.
11. Headers of every touched file updated; each touched file cleaned whole (baseline lines, stale comments; `WorldPiece.cs` stays a candidate for the health review, not split here).
12. `_world-container.md` §19 R2 (a) → done line (Architect commits).

### Tests
- **`MarkerOverlapResolverTests` (PlayMode, extended; row 2):** pure Tuck: point inside → nearest edge, half showing, for each edge and a twisted quad; never the bar edge; a quad cut by the screen picks the next edge on screen; point outside → none; hysteresis band; a tucked marker skips displacement. Stack: `WorldStackRule` Wall < Lines < Marks < Laid < Floating < Panel < Controls for every rank in the budget, shadow under its own body, carried top; real renderers via the fixture's `CreateTestMarker` + a laid and a floating `PictureQuadContent` + gizmo: their sortingOrders obey the rule; prefab orders = Marks.
- **`MarkerUnderPieceSceneTests` (PlayMode, new, `WorldSceneStage`, real touches; row 3):** (a) snapped piece over its place: a real tap at the medallion's own point → the piece's bar, no selection, no On tap; (b) a tap on the tab → that place's On tap; (c) a floating piece over another marker and over a cluster: taps → the piece, neither the marker nor the cluster; (d) Return the piece, wait gone: the marker back at its spot (tab cleared), a tap selects it; (e) held: wall inert (one assert). `[Explicit]` print walk: Snapped, Floats ×3, Follow away × 4 looks (AR mock) + flat wall 1 → `TestEvidence/rounds/U-WC2-MARK/marks.jpg` (row 1).
- **`WorldOwnerGuardTests` (EditMode, extended):** no `sortingOrder =` literal in Wall/Runtime outside `WorldStackRule` (text scan, as its other guards).
- Re-run, expected green by design: `WorldArrangeSceneTests`, `PieceHandlingSceneTests`, `WorldLayerHoldSceneTests`, `OnTapSceneTests`, `DisplacementLabelTests` (their prints may now show markers).

### Risks
- Sorting order beats distance everywhere in the band: two laid pieces never interleave by depth (they don't overlap in the arrangement except the ≤ 10 % float edge, where newest-on-top is the decided look).
- A marker's world canvas with an `overrideSorting` child would escape the band — none today; the guard scan covers new ones.
- Tabs follow a gliding piece only at the LOD cycle rate: may trail by a cycle (hysteresis hides the flicker; checked in the print walk).
- The AR camera background / any future occlusion depth is untouched (no ZWrite anywhere in these renderers).
- `OnTapHost` outside Paths: without Q1 the 50 stays duplicated as a literal there (a guard would be red).
- Showing markers in the Handling demo changes earlier rounds' print look (not their proofs).

### Questions (recommendation taken)
1. `OnTapHost.cs` (Runtime/OnTap/World) holds a copy of the panel order → **rec.: add it to Paths; its const and LateUpdate loop go, `WallPanelView` owns the panel's order for every client.**
2. The On tap / card panel over or under a floating piece? → **rec.: over (band Panel 50), as touch already gives the panel first; the panel avoids laid pieces since 8f, so it rarely meets one.**
3. A tab for other places' covered markers and clusters too? → **rec.: no; only the piece's own place gets the tab (the round's «medallion»); the others go under, reachable when the piece leaves and through Find; avoids a crowd of tabs round 3 floats.**
4. Tab size: half the medallion out, as a rule constant (no token) → **rec.: yes; if the developer wants it tuned it goes on the U-WC2-7 option sheets as `--ts-cmp-world-tab-peek`.**
5. The Handling demo hides every marker (the defect's workaround) → **rec.: stop hiding them; the demo shows the real wall.**
6. Acceptance row 2 names only `MarkerOverlapResolverTests`; the stack rule's own claims sit there too (one fixture) and the literal guard in `WorldOwnerGuardTests` → **rec.: keep row 2 as is, add the guard as a note, no new row.**

## Go (24 Dez, Architect)
Plan accepted, Q1-Q6 as recommended: OnTapHost.cs added to Paths, and `WallPanelView` owns the panel order; the panel sits over a floating piece; only the piece's own place gets the tab; half the medallion peeks, as a rule constant (`--ts-cmp-world-tab-peek` only if U-WC2-7 tunes it); the Handling demo stops hiding markers; the stacking cases go in MarkerOverlapResolverTests and the guard scan is a note. Also fix the touch gap: `MarkerClusterSelectable` honours `ScreenUIHit.IsClaimed`. Build after U-WC2-8f is committed (Base moves to that commit).
