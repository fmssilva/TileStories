# U-MD-3D-WORLD · media · 3D in the world: a Media 3D model opens on the wall through the world container (`Object3DContent`, float on its ring or snap by `match[3]`), the same item page as photos and video, no world code in Media or the AR placement service
Size: L
Stage: build
Base: edacc2d60
Paths: TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/Wall/*; TileStories/Assets/Framework/Card/Runtime/ArPlacement/*; TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; TileStories/Assets/Apps/LivingRoom/Data/media/*; proj_guides/domains/media/*; proj_guides/domains/world-container/*; proj_guides/domains/app-tab/*; proj_guides/domains/settings/keys.md; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; tools/kit_lint.baseline; tools/token_lint.baseline; tools/kit_lint.py; tools/tests/*; TestEvidence/rounds/U-MD-3D-WORLD/*; TileStories/Assets/Framework/Card/Runtime/Rules/ArPlacement/*; TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/CardOwners.cs; TileStories/Assets/Framework/Card/Tests/EditMode/ArPlacementTests.cs; TileStories/Assets/Framework/Card/Tests/EditMode/CardViewSourceRulesTests.cs; TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardPlaceInArSceneTests.cs; TileStories/Assets/Framework/Card/Tests/PlayMode/CardGalleryTests.Ar.cs; TileStories/Assets/Framework/Card/Dev/CardGalleryHarness.cs; TileStories/Assets/Framework/Card/Tests/EditMode/FloatingSlotTests.cs; TileStories/Assets/Framework/Card/Runtime/Blocks/Ar/BuiltInBlocks.Ar.cs; TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardHost.cs
Model: Opus, medium

Goal: with «Wall» chosen, a 3D model (Media item or gallery print) is laid by the container: `group.Lay(item, PlacingAids.Visit())` with a new `Object3DContent` adaptor — floats on its ring, or snaps by its 3 points (`match[3]`, `WorldMatchRule`) when it has them; class «3D object» (model cm, 20–60 %, tilt cap 30° for the view, but `Handle` rotates free with no tilt limit); no frame on 3D (frame A is photos/videos only); the bar under the piece (md-27); same item page, full, See through rules as U-MD10; `ArPlacementService` loses its §14 lines and `ArPlacementRule` merges into the container. Carried from U-MD11: prove the video piece's time bar + caption while playing (md-13) in the same sheet.
Replaces: `ArPlacementService` world code (§14 `localPosition` ×2 → 0); `ArPlacementRule` (merged).
Out: the card on the wall (U-CL-CARD-WORLD); 3D look values (tokens); Compose/Games use of 3D.
Look: `domains/world-container/_world-container.md` §19b 3D row, D2 (WP-69), 3-point match (22 Dez + U-WC2-6), §20–§20i (newest wins: frame A not on 3D; 3D opaque in front of the panel covers it); `domains/media/_media.md` (md-27, md-13; «Feito 26 Dez» U-MD10/U-MD11 notes).

## Pack
- Decisions in force: §19b 3D row; D2 class «3D object»; 3 points for image and 3D alike; no frame on 3D; one depth order (`WorldStackRule`), 3D writes depth; `media.place` Screen/Wall; the item page in the world is one path entry.
- Owners: `IWorldStage`/`WorldLayer`, `PlaceGroup`, `PlacingAids`, `WorldMatchRule`, `WorldStackRule`, `TsItemPage`; Media and `ArPlacementService` thin clients; Editor 1.2.8 + 5.2 Media looks › In the world.
- Restrictions: container first; guards green, the ArPlacement allowance to 0; missing pieces into the container and its demo first.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | 3D model on the wall, 4 looks: floating on its ring, snapped by 3 points, bar under (md-27), handled (rotate), full; plus the video piece playing with time bar + caption (md-13); beside the mockups | img: TestEvidence/rounds/U-MD-3D-WORLD/world_3d.jpg | matches the mockups; no frame on 3D | open: older than the code: TestEvidence/rounds/U-MD-3D-WORLD/world_3d.jpg |
| 2 | code | 3D laid through the container with one call (`Object3DContent`); no own placement in Media or ArPlacement | test: Media3DWorldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-MD-3D-WORLD |
| 3 | code | guards: ArPlacement §14 lines 0; a planted line goes red | test: WorldOwnerGuardTests | green, planted red | open: no results newer than the code in TestEvidence/rounds/U-MD-3D-WORLD |
| 4 | code | 3-point snap places the model (pose within the 4th-pair error); rotate free with no tilt limit | test: Media3DWorldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-MD-3D-WORLD |
| 5 | editor | 1.2.8 «3D in the world» ▶ demo and 5.2 › In the world row, in step with EditorIndex + EDITOR_INDEX.md | run: python tools/kit_lint.py | green | done |
| 6 | data | the model's real size and its 3 points come from existing data (or the plan names the one field) | test: Media3DWorldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-MD-3D-WORLD |
| 7 | settings | `media.place` Wall lays the 3D; Reduced motion: no fly, no idle spin | test: Media3DWorldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-MD-3D-WORLD |
| 8 | navigation | the 3D item page in the world is one path entry; ‹ leaves handling, then full, then the page | test: Media3DWorldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-MD-3D-WORLD |

## Go
Plan A: one piece-body door `IPieceBody` (`PictureQuadContent`, new `Object3DContent`: opaque 3D layer, ring, no frame, no ghost); pure `Object3DRule` takes the pose half of `ArPlacementRule`; Media no code (`Takes` accepts models, `WorldLayer.Models` wired by `AppMediaHost`); `ArPlacementService` a thin client, one `group.Lay`. Q2: Card paths added. Q3 `model.size_m` largest side, 0 = model units are metres. Q4 yes, token `--ts-duration-model-lap` 30 s read by the container and `MediaTileMotionRule`. Q5–Q9 as recommended (hide below half alpha, dithered fade → U-WC2-7; no «Drag to turn» in the world; 3D never behind the wall; `ArPlacementRule` keeps its name; card gallery proves the button, LivingRoom proves the placement). Newest-wins conflicts as you took them; fix `_media.md` §14's old line. Reviewer before the final run.

## Baselines
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset — U-THEME-RENAME (the shared theme's off-prefix names; this round adds level-prefixed tokens only)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss — U-THEME-RENAME (generated from the theme asset)
Baseline: kept TileStories/Assets/Framework/Wall/Runtime/Panel/World/WorldPiece.cs — U-KIT-TOUCH-TOKEN (`--ts-touch-target` renamed with its 5 readers)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss — U-THEME-RENAME (the page kit's off-prefix names; the review's world over-box rules use level-prefixed tokens only)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemPage.cs — U-THEME-RENAME (`--ts-media-stage-tallest`; the review adds one class name only)
