# U-WORLD-FACES · world-container · distance from the wall measured along each face's own normal (U-shaped and round walls)
Size: M
Stage: plan
Base: ffcbaaf62
Paths: TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Tests/*; tools/kit_lint.py; tools/kit_lint.baseline; tools/tests/*; proj_guides/domains/world-container/_world-container.md; TestEvidence/rounds/U-WORLD-FACES/*
Model: Opus, medium

Goal: everything drawn in the world (markers, LOD, pieces, panel, helpers, demo) takes its "in front of the wall" direction from the face it stands on (`faces[]` via `WallFaceRule.FaceAt(x)`), so a U-shaped or round wall gets every layer right; a round wall is many short faces.
Replaces: the single normal `root.forward` in `MarkerView.cs:~488`, `PlaceWorldGroup.cs:~211`, `WorldStatesDemo.cs:~416`, `LODController` (only `WallPanelView.cs:~496` uses `fr.Normal` today).
Out: Immersal tracking itself (pose stays from `ImmersalWallTracker`); look of anything; clients beyond what the world layers already route.
Look: none new (behaviour only); state: pronto.

## Pack
- Decisions in force: `_world-container.md` §20i (24 Dez night note «parede em U ou círculo»); U-WORLD-LAYERS-1 (06cb5ba): every drawer through `WorldLayers.Seat`, depth cm through `WorldDepth` — the fix goes inside `WorldDepth` (one owner), callers pass their developed x (or anchor) instead of reading a normal.
- Data: no new keys (faces[] exists); if a wall has no faces, one face = today's behaviour.
- Guard: kit_lint (or the world census) goes red when a world drawer reads `root.forward` / `transform.forward` for wall depth outside `WorldDepth`; planted-stray case in tools/tests.
- 6 dimensions: design n/a (prints only prove geometry), code (WorldDepth + callers), Editor (say if the wall face rows need a ▶ demo of a U wall; none new expected), data (none), settings (none), navigation (none).
- Skills: unity-test-run, unity-playmode-fixture, visual-check.
- Plan first (M): today vs target with file:line for every depth reader, the tests (pure EditMode on a U wall: 3 faces at 90°, and a 12-face round wall; a marker, a placed piece and the panel on each face stand off along that face's normal), the print walk, risks; wait for the go. Reviewer before the final test selection.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | `WorldDepth` gives the offset along the face normal at x; one face = today | test: WorldDepthFacesTests | green on flat, U (3 faces) and round (12 faces); planted single-normal case red | open |
| 2 | code | Markers, LOD, placed pieces, panel and demo use it | test: WorldStackSceneTests | green; on a U wall every layer stands in front of its own face | open |
| 3 | code | Guard: no world drawer reads a raw forward for wall depth | test: tools/tests/test_kit_lint.py | planted stray red, tree green, no new baseline lines | open |
| 4 | design | Top-down + 45° prints of a U demo wall with markers, 2 pieces and the panel on side faces | img: TestEvidence/rounds/U-WORLD-FACES/faces.jpg | looked at by Architect | open |
| 5 | editor | none new (or say which row) | run: python tools/round_check.py U-WORLD-FACES | editor check ok | open |
| 6 | data | none | n/a: faces[] already stored | — | open |
| 7 | settings | none | n/a | — | open |
| 8 | navigation | none | n/a | — | open |
