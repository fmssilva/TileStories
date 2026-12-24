# U-WC2-DEPTH · world-container · draw order follows distance from the wall
Size: S
Stage: build
Base: 7963410
Paths: TileStories/Assets/Framework/Wall/Runtime/Rules/World/*; TileStories/Assets/Framework/Wall/Runtime/Panel/World/*; TileStories/Assets/Framework/Wall/Runtime/Markers/*; TileStories/Assets/Framework/Wall/Runtime/FlatWall/*; TileStories/Assets/Framework/Wall/Runtime/Lines/*; TileStories/Assets/Framework/Wall/Runtime/OnTap/World/OnTapHost.cs; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; proj_guides/domains/world-container/*; proj_guides/domains/app-tab/_app-tab.md; proj_guides/domains/app-tab/kit.md; TestEvidence/rounds/U-WC2-DEPTH/*; TileStories/Assets/Framework/Wall/Runtime/Session/WallSession.cs; TileStories/Assets/Framework/Wall/Runtime/Data/*; TileStories/Assets/Apps/Panorama/Tests/PlayMode/PanoramaDevSceneTests.cs
Model: Opus, medium

Goal: world things sort by their real distance from the wall, so a marker 5 cm in front of the wall is under a piece floating 10 cm in front, from any viewing angle; fixed bands only where depth ties or lies. Spec: `TestEvidence/rounds/U-WC2-STUDY5/study.md` part A and `A1.png`/`A3.png`; decisions `_world-container.md` §20g (STUDY5 A, recommendations followed until he answers).
Replaces: U-WC2-MARK's pure band order for markers and floating pieces (kept for the exceptions).
Out: the gallery arrangement (8f2), piece size (8f2), helpers.

## Pack
- Decisions: §20g A — order by distance from the wall; fixed bands only for wall photo, ghost behind the wall, lines, snapped piece (1 cm, draws as the wall's skin = over the markers, orders at 5.5), held piece, panel, controls; screen UI always above the world; markers 5 cm in front of the wall via a Marker class row «In front of the wall» (default 5 cm; markers in a 3D room keep their data position); a floating piece pushed back under 5 cm goes under the markers; world demos and prints on the Panorama wall; no GPU depth buffer.
- Owners: `WorldStackRule` (U-WC2-MARK) gains `Depth`; new `WorldDepth` (pure: distance from the wall plane → order); `MarkerView` spawn lift; `WorldStatesDemo` on Panorama.
- Guards: `WorldStackGuardTests` stays; new `WorldDepthGuardTests` (EditMode) and a PlayMode `DrawOrderFollowsDepth` test (marker at 5 cm under a piece at 10/15/20 cm, viewed head-on and at 45°; pushed-back piece at 3 cm under the marker).
- Editor: the Marker class row «In front of the wall»; the read-only «World layers» table on 1.2.8 (`A3.png`) — use skill editor-rows; add the table to `_app-tab.md` (world layers, one owner).
- Run the print walk + touched fixtures in ONE job by test_names; prove the walk leaves no state behind.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Panorama prints: markers under floating pieces head-on and at 45°, snapped piece over its markers, pushed-back piece under them; 4 looks + flat wall | img: TestEvidence/rounds/U-WC2-DEPTH/depth.jpg | as A1.png | open: older than the code: TestEvidence/rounds/U-WC2-DEPTH/depth.jpg |
| 2 | code | order from distance; bands only for the exceptions | test: WorldDepthGuardTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-DEPTH |
| 3 | code | real scene: draw order follows depth from two angles | test: DrawOrderFollowsDepth | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-DEPTH |
| 4 | editor | Marker class «In front of the wall» (5 cm) + read-only «World layers» on 1.2.8 | test: WorldDepthGuardTests | rows present, one owner | open: no results newer than the code in TestEvidence/rounds/U-WC2-DEPTH |
| 5 | data | the marker lift is a class value with a 5 cm default; nothing per wall needed | n/a: default in the class row, no wall data | n/a: default in the class row, no wall data | done |
| 6 | settings | n/a: no visitor choice | n/a: no visitor choice | n/a: no visitor choice | done |
| 7 | navigation | n/a: same page state | n/a: same page state | n/a: same page state | done |

Baseline: kept TileStories/Assets/Framework/Wall/Runtime/Panel/World/WorldPiece.cs — `--ts-touch-target` is the kit-wide token; its rename is round U-KIT-TOUCH-TOKEN (`app-tab/_todo.md`)
