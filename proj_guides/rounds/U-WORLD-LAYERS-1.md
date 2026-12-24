# U-WORLD-LAYERS-1 · world-container · one door for depth and order in the world, typed layers, the panel's one number, ScreenStack, the census
Size: M
Stage: plan
Base: 9f98de997
Paths: TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/AppShell/Runtime/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/OnTap/Runtime/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Apps/*/Data/*; tools/kit_lint.py; tools/kit_lint.baseline; tools/doc_check.py; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/world-container/_world-container.md; proj_guides/domains/app-tab/*; proj_guides/rounds/U-WORLD-LAYERS-1.md; TestEvidence/rounds/U-WORLD-LAYERS-1/*
Model: Opus, medium

Goal: every thing drawn in the world gets its distance from the wall and its draw order through one door, `WorldLayers.Seat(thing, layer)`, over a typed layer list (`WorldLayerId`) that is the same list the 4b table shows; the panel's lift is one number (`WorldDepth.PanelCm`, data `classes.panel.lift_cm`, empty = 10 cm); screen documents get their order from a small kit owner `ScreenStack`; a PlayMode census proves nothing in the world sits outside its layer.
Out: moving each client (Card on wall, On tap compose, AR placement, Azu) beyond what the door needs: their exception lines shrink in their own rounds; Wall Life K4/K5 and 3D clients (only their bands are reserved here); look of anything.

## Pack
- Decision: `proj_guides/domains/world-container/_world-container.md` §20h (12 recs accepted 24 Dez) — read it whole.
- Study: `TestEvidence/rounds/U-WORLD-LAYERS-STUDY/study.md`: inventory (31 places), proposed table, §5 row U-WORLD-LAYERS-1 (scope, line 180), questions 3, 10, 11, open points (line 222-224: URP world-space UIDocument vs opaque 3D, one print; band numbers fixed with the int16 assert).
- In force since LAYERS-0 (76db895): kit_lint §18-§20 with baselines that only shrink; doc_check 4b table = `WorldStackRule.Layers`. This round makes `WorldStackGuardTests.Allowed` 3 → 0, §19 WallPanelView → 0, §20 leader line and scene docs → 0, `WorldStatesDemo.cs:256` → 0.
- HELPERS-1 (29b0cbc) seated its world helpers in the current `WorldStackRule` bands: they move through the door too.
- Reserved, no client: band «Surface» (between photo and lines, fixed inner order), row «3D opaque» (depth buffer), band «Helpers 3D» (H3/H4, fixed, never hidden). Each gets a placeholder quad in the Layers ▶.
- Editor: 1.2.8 «World layers» read-only table with the new columns; panel cell «In front of the wall» (empty = 10 cm) on the panel's row. Use the editor-rows skill.
- 6 dimensions: design (Layers ▶ prints, 4 looks + flat), code (door, typed list, ScreenStack), Editor (1.2.8 columns + panel cell), data (`classes.panel.lift_cm`), settings (none new; the existing `wall.*` switch whole layers — say which), navigation (n/a — say why).
- Skills: unity-test-run, unity-playmode-fixture, visual-check, editor-rows.
- Plan first (M): today vs target with file:line for each of the 31 places this round touches, the band numbers you fix, the tests and the print walk (one job per mode), risks; then wait for the go.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | one door: markers, clusters, leader line, lines, pieces, shadow, gizmo, panel, flat wall and HELPERS-1's world helpers seated through `WorldLayers.Seat`; typed `WorldLayerId` list = 4b table | test: WorldLayersTests, WorldStackGuardTests (Allowed empty); run: python tools/doc_check.py | green | open |
| 2 | code | census: in the demo wall and the room scene every world renderer/document carries its layer tag and sits at its band's depth and order | test: WorldLayerCensusTests | green | open |
| 3 | data | panel lift is one number: `classes.panel.lift_cm` loads, empty = 10, WallPanelView and On tap read `WorldDepth.PanelCm` | test: WorldLayersTests | green | open |
| 4 | code | `ScreenStack` gives the screen documents' order; scenes, AppScreensHost and WorldRoot read it; screen UI always above the world | test: ScreenStackTests | green | open |
| 5 | editor | 1.2.8 World layers shows the new columns and reserved rows; panel cell «In front of the wall» writes the data by a real click | test: the 1.2.8 Editor tests | green | open |
| 6 | design | Layers ▶ in 4 looks + flat: every band visible in order, reserved bands as placeholders, one print of the Opaque placeholder against the panel | img: TestEvidence/rounds/U-WORLD-LAYERS-1/layers.jpg | order holds | open |
| 7 | code | guards: kit_lint §18-§20 baselines shrink by the lines above; nothing new | run: python tools/kit_lint.py | green | open |
| 8 | world | the container keeps its behaviour: placing, handling, wall view, markers | test: WorldPlacingSceneTests, PieceHandlingQaTests, WallPanelSceneTests, WorldStatesSceneTests | green | open |
