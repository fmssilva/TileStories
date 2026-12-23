# U-AR-NOZOOM · wall (AR camera) · the camera zoom goes out
Size: M
Stage: build
Base: 048d788
Paths: TileStories/Assets/Framework/Wall/**; TileStories/Assets/Framework/AppShell/**; TileStories/Assets/Framework/Card/**; TileStories/Assets/Framework/Find/**; TileStories/Assets/Framework/PoiEditor/**; TileStories/Assets/Framework/TestKit/**; TileStories/Assets/Framework/Services/**; TileStories/Assets/Apps/LivingRoom/LivingRoomScene.unity; TileStories/Assets/Apps/Panorama/Dev/PanoramaDevScene.unity; TileStories/Assets/StreamingAssets/**; proj_guides/domains/world-container/_world-container.md; proj_guides/domains/settings/keys.md; proj_guides/domains/app-tab/kit.md; tools/notes/*.tsv; tools/kit_lint.baseline; proj_guides/_2.4_Marker_LOD.md; TestEvidence/rounds/U-AR-NOZOOM/*
Model: Opus + medium

Goal: the visitor can no longer zoom the camera (pinch on the camera and the «2×» zoom pill go out), so a pinch is free to scale pieces later (U-WC2-STUDY4) and the camera's field of view is always the lens's.
Replaces: `ARZoomController` / `ARZoomState` and the zoom pill: deleted or switched off (plan says which); `StandingRule.Unzoomed` and the zoom read in `StandingFlow` (U-WC2-5) go with it; anything reading the zoom factor (`LODController`, `FlatWallView`, `WallRuntimeSettings`, `LivePlayModeZoomApplier`, `StaticState`, test fixtures) is simplified.
Out: the offline flat-wall photo view (`FlatWallView`) may keep its own pan/zoom if it is a different feature from the camera zoom — the plan decides with evidence and asks if unsure; piece placing, standing, On tap, card tap-zoom (`PoiCardTapZoomTests` — check what it is) keep working.
Look: `domains/world-container/_world-container.md` §20d («Zoom da câmara: sai, pelo menos por agora») and §19 row 6a2.

## Pack
- Decision in force: developer 23 Dez: «sobre isto de dar para fazer zoom na câmara… o melhor é remover essa funcionalidade, pelo menos por agora… vai dificultar sempre tudo… misturar controlar câmara vs itens». Recorded §20d.
- Owners: `ARZoomController` (Wall) · `ARZoomState` · zoom pill (find its owner) · `LODController` · `FlatWallView` · settings keys with zoom (check `proj_guides/domains/settings/keys.md`) · Editor rows/notices that mention zoom (`EditorIndex.json`).
- Restrictions: remove dead code, don't leave unused options; keep one owner per behaviour; if a settings key or Editor row goes, its data reader goes too (with a migration note if saved data had it).

## Plan stage (do first, then stop and report)
List every reader/writer of the camera zoom with file:line, what it does, and keep / remove / simplify for each; say whether the flat-wall photo zoom is the same feature; list the tests that change and the prints to take (camera page without the pill, 4 looks). Then wait for the go.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | no zoom pill on the AR camera page, 4 looks | img: TestEvidence/rounds/U-AR-NOZOOM/nozoom.jpg | the «2×» pill gone, nothing else moved | done |
| 2 | code | a pinch on the camera does not change the field of view; standing distance uses the lens; no reader of the removed zoom left | test: StandingRuleTests, StandingSceneTests, ArScreenSceneTests, PoiCardTapZoomTests, WallArSessionSceneTests | green | done |
| 3 | editor | Editor rows/notices about camera zoom removed or updated | test: EditorRowBindingTests | green | done |
| 4 | data | settings/data keys for zoom removed with their readers, or n/a | run: python tools/settings_lint.py | 0 | done |
| 5 | settings | as 4 | n/a: covered by 4 |  | done |

## Go (Architect, 23 Dez)
Plan `TestEvidence/rounds/U-AR-NOZOOM/plan.md` accepted. Q1 Zoom on Select goes too (camera zoom writer). Q2 the flat wall (offline photo) keeps its own pinch zoom in `FlatWallView` (1…6×, no double tap, no pill) — a different feature from the camera zoom. Q3 Paths widened (notes tsv, kit_lint baseline). Q4 update the `_2.4` Marker LOD spec §9-10 too (in Paths) and `_world-container.md` gesture table + row 6a2 size M. Q5 keep the `PoiCardTapZoomTests` name.

## Baselines kept (worker)
Baseline: kept TileStories/Assets/Framework/AppShell/Tests/PlayMode/CardTopFormatsSceneTests.cs — only its zoom line changed; the topbar token names belong to the top bar round (U-TOPBAR)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardHost.cs — only the tap-outside wiring changed; back key, motion read and hand scroll are U-CL-CARD-1's
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardSceneTests.cs — only the pending-close asserts changed; the gap token names are the card's token owner's
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/WorldBarGuardTests.cs — only the zoom-control branch went; the glass and bar names are what the guard itself checks
Baseline: kept TileStories/Assets/Framework/Wall/Tests/PlayMode/OnTapSceneTests.cs — only the pill block changed; the On tap token names are the On tap look owner's
