# U-WALL-FLATCAM · wall · the flat-wall camera hand-over + the md-item root audit
Size: S
Stage: build
Base: fc66c2b3a
Paths: TileStories/Assets/Framework/Wall/Runtime/FlatWall/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/AppShell/Runtime/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; tools/kit_lint.baseline; proj_guides/domains/world-container/*; proj_guides/domains/media/*; TestEvidence/rounds/U-WALL-FLATCAM/*
Model: Opus, medium

Goal: switching between the live camera and the wall photo (flat wall), both ways, never shows a frame with no camera or two cameras, and never leaves a second md-item page root. The two follow-ups were noted at the U-MD11 close: «the flat-wall camera is destroyed in the same frame» and «AppScreens `UseWall` path: 2 md-item roots».
Replaces: whatever destroys or swaps the flat-wall camera late or twice (merged into one owner: FlatWallView or the launch host, whichever owns it today); a duplicate md-item root (deleted).
Out: the look of the flat wall and of the item page; the world container's rules.
Look: `domains/world-container/_world-container.md` flat wall (offline) lines; state: pronto.

## Pack
- Decisions in force: offline = the wall photo with its own pinch 1-6× (camera zoom removed, U-AR-NOZOOM); the item page has one root (`TsItemPage.NewView(layer, "md-item", …)` in `AppMediaHost`).
- Owners: `Wall/Runtime/FlatWall/World/FlatWallView.cs`; `AppShell/Runtime/Onboarding/AppLaunchHost.UseWallPhoto`; `AppShell/Runtime/AppScreens.cs`; `AppShell/Runtime/AppMediaHost.cs`.
- Restrictions: first reproduce both defects in a test and say what you saw; if either does not reproduce at HEAD, say so with the proof and fix nothing for it. One owner per job; no waits in tests to hide timing.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | live → photo → live: every frame has exactly one rendering camera for the wall; prints of both states in the 4 looks | img: TestEvidence/rounds/U-WALL-FLATCAM/flatcam.jpg | one camera each frame, no black frame | open |
| 2 | code | the camera hand-over has one owner; a test counts cameras each frame over the switch both ways | test: FlatWallCameraSceneTests | green | open |
| 3 | code | after any UseWall / scene path there is exactly one md-item root | test: FlatWallCameraSceneTests | green | open |
| 4 | editor | n/a: no Editor row changes | n/a: no Editor change | n/a | open |
| 5 | data | n/a: no data change | n/a: no data | n/a | open |
| 6 | settings | the wall-photo choice (`UseWallPhoto`) still reads and writes the same visitor key | test: FlatWallCameraSceneTests | green | open |
| 7 | navigation | ‹ from the item page on the flat wall returns to the wall, same as live | test: FlatWallCameraSceneTests | green | open |
