# U-AR-PKG · S · world container · AR packages to 6.4 (decided 30 Dez)
Size: S
Stage: build (S builds at once)
Base: d5761c4
Paths: TileStories/Packages/manifest.json; TileStories/Packages/packages-lock.json; TileStories/ProjectSettings/*; TileStories/Assets/XR/*; TileStories/Assets/Framework/Wall/Runtime/Tracking/*; TileStories/Assets/Framework/Wall/Tests/*; tools/notes/_project.tsv (added by the worker: the build's bake made 2 new git-ignored folders that need their registry rows); proj_guides/rounds/U-AR-PKG*; TestEvidence/rounds/U-AR-PKG/*

What: AR Foundation, ARCore XR and ARKit XR packages move from 6.3.5 to the newest 6.4.x (the camera-background stutter fix on GLES3 + multithreaded rendering). Immersal SDK 2.3.0 stays and must keep working; Android stays GLES3 only (Immersal's validation). Nothing else changes. Revertible: the old versions are written in this file before the change.
Why: `world-container/study/device_agnostic.md` §5 line «ARCore plugin version»; the developer said yes on 30 Dez. Tests at the user study use only our Android tablet.

| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | the three packages at the same 6.4.x; Immersal 2.3.0 unchanged; the project compiles with 0 errors | file: TestEvidence/rounds/U-AR-PKG/packages.txt | 6.4.x ×3, 0 errors | done |
| 2 | code | Immersal's project validation has no new error; Android graphics API is still exactly GLES3 | file: TestEvidence/rounds/U-AR-PKG/validation.txt | same as before the change | done |
| 3 | code | the AR and tracking tests that existed pass (EditMode + PlayMode selection for Wall/Tracking and AR session host) | test: WallArSessionTests, ArStatusRuleTests, WallSessionRuleTests, TrackingSpikeTests, DevCameraInputTests, EditorCameraLookTests, StandingRuleTests, WallArSessionSceneTests, ArScreenSceneTests, CameraFlowSceneTests, FlatWallCameraSceneTests, LodWallSceneTests, StandingSceneTests, PoiCardPlaceInArSceneTests | all green | done |
| 4 | design | no change of this kind | n/a: no screen changes | - | done |
| 5 | editor | no change of this kind | n/a: no Editor row | - | done |
| 6 | data | no change of this kind | n/a: no data file or key changes, only package versions | - | done |
| 7 | settings | no change of this kind | n/a: no visitor choice | - | done |
| 8 | navigation | no change of this kind | n/a: no page, path or Back changes | - | done |
| 9 | time | no change of this kind | n/a: no year shown | - | done |
| 10 | code | Android build of the dev scene succeeds (no device needed) | file: TestEvidence/rounds/U-AR-PKG/build.txt | build ok | done |
| 11 | code | the tablet probe (wall lock + camera with no stutter) is written as a 5-step check for the developer's next tablet session | file: TestEvidence/rounds/U-AR-PKG/tablet_probe.md | 5 steps | done |

Not in this round: AR Optional in the store, DeviceCaps, iOS.

Revert (versions before the change, `TileStories/Packages/manifest.json` + `packages-lock.json` at d5761c4): com.unity.xr.arcore 6.3.5 · com.unity.xr.arfoundation 6.3.5 · com.unity.xr.arkit 6.3.5 · com.unity.xr.management 4.5.4 · com.unity.xr.core-utils 2.6.0 (depth 1) · com.immersal.core git 5b0f144e2350bd3cfd755f551ae4085d25d3ff94 (package 2.3.0). Revert = `git checkout d5761c4 -- TileStories/Packages/manifest.json TileStories/Packages/packages-lock.json` with Unity closed, then reopen.
