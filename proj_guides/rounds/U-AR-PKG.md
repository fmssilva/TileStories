# U-AR-PKG · S · world container · AR packages to 6.4 (decided 30 Dez)
Size: S
Stage: build (S builds at once)
Base: d5761c4
Paths: Packages/manifest.json; Packages/packages-lock.json; ProjectSettings/*; TileStories/Assets/XR/*; TileStories/Assets/Framework/Wall/Runtime/Tracking/*; TileStories/Assets/Framework/Wall/Tests/*; proj_guides/rounds/U-AR-PKG*; TestEvidence/rounds/U-AR-PKG/*

What: AR Foundation, ARCore XR and ARKit XR packages move from 6.3.5 to the newest 6.4.x (the camera-background stutter fix on GLES3 + multithreaded rendering). Immersal SDK 2.3.0 stays and must keep working; Android stays GLES3 only (Immersal's validation). Nothing else changes. Revertible: the old versions are written in this file before the change.
Why: `world-container/study/device_agnostic.md` §5 line «ARCore plugin version»; the developer said yes on 30 Dez. Tests at the user study use only our Android tablet.

| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | the three packages at the same 6.4.x; Immersal 2.3.0 unchanged; the project compiles with 0 errors | `TestEvidence/rounds/U-AR-PKG/packages.txt` (manifest + lock lines) and console | 6.4.x ×3, 0 errors | open |
| 2 | code | Immersal's project validation has no new error; Android graphics API is still exactly GLES3 | `TestEvidence/rounds/U-AR-PKG/validation.txt` | same as before the change | open |
| 3 | code | the AR and tracking tests that existed pass (EditMode + PlayMode selection for Wall/Tracking and AR session host) | `editmode.xml`, `playmode.xml` | all green | open |
| 4 | design | n/a: no screen changes | - | - | n/a |
| 5 | editor | n/a: no Editor row | - | - | n/a |
| 6 | data | n/a: no data | - | - | n/a |
| 7 | settings | n/a: no visitor choice | - | - | n/a |
| 8 | navigation | n/a: no path | - | - | n/a |
| 9 | time | n/a: no year shown | - | - | n/a |
| 10 | code | Android build of the dev scene succeeds (no device needed); the tablet probe (wall lock + camera with no stutter) is written as a 5-step check for the developer's next tablet session | `build.txt`, `tablet_probe.md` | build ok | open |

Not in this round: AR Optional in the store, DeviceCaps, iOS.
