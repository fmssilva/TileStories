# U-KIT-HELPERS-2 · app-tab · world helpers in 3D: the 3D arrow (H3), the visitor figure + green ground chevrons (H4-D), the move arrows (H6), the edge light of «Toward»
Size: M
Stage: plan
Base: 847e4e5cd
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers/*; TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/*; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/app-tab/*; proj_guides/domains/world-container/_world-container.md; tools/kit_lint.baseline; tools/token_lint.baseline; TestEvidence/rounds/U-KIT-HELPERS-2/*
Model: Opus, medium

Goal: the world helpers that are still flat become the decided 3D ones, all drawn by the one Helpers owner (`Helpers.Show`, U-KIT-HELPERS-1) and seated through `WorldLayers.Seat`; the world container uses them with no drawing of its own.
Replaces: today's flat visitor pill arrow / chevron pair for «move yourself», the flat move-axis arrows of U-WC2-8h, the old edge glow still used by the helper that points to a spot off screen (`Toward`).
Out: the celebrations (snap glow + wave, game goal panel + `TsStars`, 1.2.7 Celebration: U-KIT-HELPERS-3); the final showcase prints for the developer (U-HELPERS-SHOW, only at the end of the Helpers domain); the skin round (U-WC2-7).
Look: `TestEvidence/rounds/U-KIT-HELPERS/helpers2.html` + `captures2/` + `study2.md` (decided 24 Dez); `_app-tab.md` Helpers row («Escolhas dele (24 Dez…)»).

## Pack
- Decisions in force (24 Dez, the 18 recs accepted with his changes):
  - **H3 3D arrow:** extruded arrow + 2 echo copies lit 1-2-3, face always to the camera, front/back at 30°; in Premium less transparent and fuller, close to Playful.
  - **H4 visitor:** version D (ring with pointer), the Playful figure and the Premium arrow in both styles (Premium = Playful); the green chevrons of H1 in 3D, always **lying on the floor** (horizontal arrows in real perspective, like version C), whatever the direction; fixed on-screen size 44 pt, S/M/L; arrival: the figure turns gold and a gold ✓ rises, then all goes.
  - **H6 move arrows:** simple, 3D, not round, the same arrow as H4-D; left/right and up/down against the piece, front/back at the piece's centre; never pointing at the visitor at 0°: when an axis faces the camera it snaps ~15° to the diagonal; front = vivid blue, back = ghost blue; tubes 26×9 pt, touch 44 pt.
  - **Toward edge light:** the off-screen helper uses the HELPERS-1 edge light (ellipse under the chevron, at the camera's free-area edge, under dock/bars), not the old glow.
- Owners: one `Helpers` owner draws all; world helpers seat through `WorldLayers.Seat` (layer census stays green); motion through the one motion door (Full/Calm/Reduced); sizes and colours from tokens (new ones in `valores.md` if needed).
- Budget: ≤ 4 draw calls per helper family; measure ms/frame in the Editor with the demo full.
- Editor: 1.2.5 «Helpers» rows for the new families (size S/M/L where decided), each with ▶ demo (editor-rows skill).
- 6 dimensions: design (demo page prints, 4 looks, beside helpers2 captures), code (owner + world container callers), Editor (rows), data (none expected — say), settings (motion level only), navigation (none — say).
- Skills: unity-test-run, unity-playmode-fixture, visual-check, editor-rows, page-build.
- Plan first (M): today vs target with file:line (incl. every caller in the world container that draws its own arrow today), the tests (owner census: no helper drawn outside the owner; planted case), the print walk, risks; wait for the go. Reviewer before the final selection.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | H3, H4-D, H6 and Toward drawn by the Helpers owner; no world-container file draws its own arrow/figure/glow | test: HelpersCensusSceneTests | green; planted stray red | open |
| 2 | code | H6 axis snap: an axis facing the camera turns ~15° to the diagonal; front vivid, back ghost | test: HelpersRuleTests | green | open |
| 3 | code | H4 chevrons lie on the floor for every direction (left, right, forward, back, diagonals) | test: HelpersRuleTests | green | open |
| 4 | code | world helpers seat through WorldLayers.Seat; census green, no new baseline lines | test: WorldLayerCensusTests | green | open |
| 5 | code | motion: Full animates, Calm once, Reduced still | test: HelpersRuleTests | green | open |
| 6 | editor | 1.2.5 rows + ▶ demo; EDITOR_INDEX + EditorIndex.json in step | test: (name in plan) + render_index --check | green | open |
| 7 | design | demo page prints, 4 looks, each family beside its helpers2 capture | img: TestEvidence/rounds/U-KIT-HELPERS-2/helpers.jpg | looked at by Architect | open |
| 8 | design | cost: ms/frame with the demo full, Editor | img: TestEvidence/rounds/U-KIT-HELPERS-2/helpers.jpg | number reported | open |
| 9 | settings | motion level only | n/a: no new visitor key | — | open |
| 10 | navigation | none | n/a | — | open |
