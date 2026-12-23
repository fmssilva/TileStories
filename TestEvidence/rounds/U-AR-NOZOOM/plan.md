# U-AR-NOZOOM · plan (stage: plan, read-only)

Base 048d788 (HEAD now bced754, a study commit, no code). `ctx.py --round U-AR-NOZOOM --verify`: fresh. `compile.py`: 0 errors in 25 projects.
Read: context.md (L0, rules, L1 Wall/AppShell/Card/Find/PoiEditor/TestKit, kit card), `_world-container.md` §19 row 6a2 + §20d + the gesture table (l. 60-74), every file below.
Owner missing from the pack: **Zoom on Select** (`ZoomOnSelectController`, Find's `selection.zoom`): a second writer of the camera zoom (Q1).

## 1. What the camera zoom is today (one feature, four doors)
One static factor `ARZoomState.ZoomFactor`, written only by `ARZoomController`; it drives (a) the AR camera's FOV, (b) the flat wall's orthographic size, (c) LOD/cluster effective distance, (d) standing's un-zoom. Doors: pinch + double tap (`ARZoomGestureInput`), the pill/corner/column (`ZoomControlView`), Zoom on Select (`ZoomOnSelectController`).

## 2. Every reader / writer, and what happens to it
| # | file:line | what it does | do |
|---|---|---|---|
| 1 | Wall/Runtime/Tracking/ARZoomController.cs (all, 194 l.) | the one writer; FOV = base / zoom in LateUpdate; tap/pinch/step entry points | **delete** |
| 2 | Wall/Runtime/Tracking/ARZoomState.cs (all) | the static factor | **delete** |
| 3 | Wall/Runtime/Tracking/ARZoomGestureInput.cs (all) | pinch + double tap off the screen UI -> controller | **delete** |
| 4 | Wall/Runtime/Tracking/ARZoomMath.cs (all) | pinch/double-tap/step math | **delete** (its pinch is `PinchRule`'s already; IsDoubleTapOK only served #14) |
| 5 | Wall/Runtime/Zoom/Screen/ZoomControlView.cs/.uxml/.uss (+ folder `Runtime/Zoom/`) | the «2×» pill, corner button, column; a `WorldRow.Side` obstacle | **delete** (WorldRow.Side stays: TimeControlView uses it) |
| 6 | Wall/Runtime/Data/WallRuntimeSettings.cs:183-229 | `ZoomControls`, `ZoomSettings` | **delete** both |
| 7 | Wall/Runtime/Data/WallConfigData.cs:66 | `zoom_settings` field | **delete** |
| 8 | Wall/Runtime/WallData/WallDataFileMap.cs:54 | `K("zoom_settings")` in markers.json | **delete** |
| 9 | Wall/Runtime/Session/WallSession.cs:96-97, 304-308 | `ZoomSettings`, `ApplyZoomSettings` | **delete** |
| 10 | Wall/Runtime/Session/WallSession.cs:126,132,667-680 | builds `ZoomOnSelectController` from the scene's ARZoomController | **remove** the zoom-on-select half (highlight stays) |
| 11 | Wall/Runtime/Selection/ZoomOnSelectController.cs (all) | a crowded tap zooms the camera | **delete** (Q1) |
| 12 | Find/Runtime/Data/SelectFilterSearchSettings.cs:37,44+ | `selection.zoom` (`ZoomOnSelectSettings`) | **delete** (Q1) |
| 13 | Wall/Runtime/Panel/World/StandingFlow.cs:74-75 | un-zooms the FOV before the best distance | **simplify**: `vfov = cam.fieldOfView` (the lens) |
| 14 | Wall/Runtime/Rules/Session/StandingRule.cs:18 | `Unzoomed` | **delete** |
| 15 | Wall/Runtime/Markers/LODController.cs:270, 360-372 | effective distance = real / zoom; stats carry the zoom | **simplify**: effective = real distance; comment lines go |
| 16 | Wall/Runtime/Rules/LodStats.cs:37,42-43 | `ZoomFactor` in the stats | **remove** the field and the parameter |
| 17 | Wall/Runtime/Rules/ClusterGrouping.cs:77-83 | centroid distance / zoom | **simplify** to the real distance |
| 18 | Wall/Runtime/FlatWall/World/FlatWallView.cs:14,87,147-153 | flat wall size = fit / ARZoomState; two fingers left to the zoom | **simplify + own zoom** (section 3, Q2) |
| 19 | Wall/Runtime/Rules/FlatWallRule.cs:7-11,38-39 | `SizeAt(fit, zoom)` | **keep**, comment says «the flat wall's own zoom»; + `MaxZoom` |
| 20 | Card/Runtime/Sheet/TapOutsideDismissal.cs (all) | a tap on nothing waits the zoom's double-tap window | **delete** (no double tap left: close at once) |
| 21 | Card/Runtime/Sheet/Screen/CardTapOutside.cs:9-12,17,20,30-34,39-43,48,64-82 | feeds #20 the zoom settings | **simplify**: no zoom func, closes on the tap |
| 22 | Card/Runtime/Sheet/Screen/PoiCardHost.cs:47-48,198-199 | `ClosePending`; hands CardTapOutside the zoom settings | **remove** `ClosePending` and the zoom argument |
| 23 | AppShell/Runtime/StaticState.cs:35 | ARZoomState reset entry | **delete** the line |
| 24 | PoiEditor/Editor/LivePlayModeConfig/LivePlayModeZoomApplier.cs (all) | live push of zoom_settings | **delete** |
| 25 | PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.LodZoom.cs:115, 347-387 | «Zoom: 1.0x» readout line; the Zoom section rows | **delete** both (file keeps LOD; rename not needed) |
| 26 | PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.LodZoomHelp.cs:151-260 (zoom helps + test guides) | help texts | **delete** the zoom ones |
| 27 | PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.GlobalScene.cs:53; POIEditorToolWindow.cs:278; POIEditorToolWindow.Constants.cs:265 | the Zoom foldout, its state, its colour | **delete** |
| 28 | PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.SearchFilter.cs:73-83; SearchFilterHelp.cs:43-58 | Zoom on Select rows (5) | **delete** (Q1) |
| 29 | PoiEditor/EditorIndex.json:9893-9901 | row `app.screens.main-ar-screen.zoom-buttons` | **delete**; 1.3.4 `sub` drops «the zoom» (l. 9765) |
| 30 | PoiEditor/EditorIndex.json:13093-13111, 13144 (part g:8), 13453-13460 | node 2.5: `zoom_settings` in data, «zoom» in sub, part «Zoom», row `...zoom` | **delete** row + part + data entry, sub reworded; the node **id** `global.orientation-lod-zoom-displacement` **kept** (stable id, ~60 rows and the Lab map point at it) |
| 31 | Services/Runtime/Paths/FrameworkPaths.cs:45,65-66 | Zoom folder, uxml, uss paths | **delete** |
| 32 | Services/Runtime/Gestures/PinchRule.cs:8 | header: «ARZoomMath's pinch joins it later» | **update**: the flat wall's pinch reads it |
| 33 | Card/Runtime/Sheet/Screen/ZoomPanSurface.cs:14 | header names ARZoomGestureInput | **update** wording only |
| 34 | Card/Runtime/Sheet/Screen/CardTokens.uss:183; Find/Runtime/Screen/Search/SearchUI.uss:173 | comments naming ZoomControlView | **comment only**; values untouched («nothing else moved») |
| 35 | Apps/LivingRoom/LivingRoomScene.unity, Apps/Panorama/Dev/PanoramaDevScene.unity | GameObject `ZoomRig` (Transform, ARZoomController, ARZoomGestureInput, ZoomControlView, UIDocument) | **delete the GameObject** in Unity (MCP), save both scenes |
| 36 | TestKit/EditMode/Guards/UiKitGuardTests.cs:36; WorldBarGuardTests.cs:22,110 | allowance for ZoomControlView; `ts-zoom-` in the bar regex and a planted case | **delete** allowance and regex branch; planted case uses another bar class |
| 37 | TestKit/PlayMode/SceneLeakGuard.cs:43; SearchSceneFixture.cs:219,327-329,349,432 | zoom in the leak record; zoom resets | **remove**; the fixture's restore sets the flat wall back to 1× (`FlatView?.ZoomTo(1)`) |
| 38 | settings registry (`keys.md`) | — | **n/a**: no visitor key holds a zoom |
| 39 | data: Apps/*/Data/markers.json, StreamingAssets | — | **n/a**: no wall saves `zoom_settings` or `selection.zoom` (checked both walls); JsonUtility ignores the key in an old file: migration **note only**, no step |
| 40 | PoiEditor/Tests/EditMode/Data/defaults_pinned.json:119,120,143,161 | pinned defaults of ZoomSettings, SelectionSettings.zoom, WallConfigData | **update** (records gone; the golden file's note says no wall relied on them) |
| 41 | proj_guides/domains/app-tab/kit.md:168 | StandingRule members list `Unzoomed` | **regenerate** (`kit_catalog.py`) |

Kept, separate features (not the camera): the card picture's pinch `ZoomPanSurface` (zoom_image, lightbox), the guide's detail zoom `CardShowMark`/`ShowFrameRule`, the 3D/360 entry-view `zoom`, WallTime's highlight zoom, the world-container panel's own pinch (`WallPanelState.Zoom`).

## 3. The flat wall's zoom: same feature today, kept as its own (Q2)
Evidence: FlatWallView.cs:87/149 reads `ARZoomState.ZoomFactor`; its pinch is ARZoomGestureInput's (l. 152). So today it IS the camera zoom. But (a) without it the flat wall is a fixed fit: `Pan` only moves when zoomed, so the pan dies too; (b) on a flat photo there is no lens or standing to confuse; (c) the U-WC2-5 bug is AR-only; (d) 14 scene fixtures stage the flat wall at 2×-6× for their prints.
Recommend: FlatWallView owns it. `Zoom` (1..`FlatWallRule.MaxZoom` = 6, the highest the fixtures use), `ZoomTo(z)`; its LateUpdate reads two fingers that did not start on screen UI (`ScreenUIHit.IsOverScreenUI`, as the AR reader did) through `PinchRule.Zoom`. No double tap, no pill. The camera stands `ViewDistanceM / Zoom` in front of the nearest place (orthographic: the picture is unchanged), so LOD's real distance equals today's effective distance: LOD and every flat print stay as they are. A finger on a piece stays the piece's (STUDY4's pinch-to-scale is untouched).
Alternative B: no flat zoom (fit only, pan code goes); then 14 fixtures need new framing and their prints change. Not recommended.

## 4. Tests that change
Delete (whole file): ARZoomMathTests, ARZoomStateTests, ZoomControlViewEditModeTests, ARZoomCameraFovTests, ARZoomRoutingTests, TapOutsideDismissalTests.
Delete cases: LODControllerTests ZoomFactorIncrease_... (+ the 1x pin/teardown); LodRealPipelineTests the two 4× unlock cases (l. 365-378, 480-490); LodWallSceneTests ZoomButtons_... (l. 312) and the double-tap levels case (l. 355-375); StandingRuleTests AZoomedCamera_TheSameBestDistance; SearchUiRulesTests ZoomOnSelect_* (3); SearchDemoTests ZoomOnSelect_* (l. 177-250); SearchSettingsFieldTests ZoomOnSelect_*/ZoomFactor_* (l. 104-206); SearchSceneTests l. 40; PoiCardSceneTests ZoomOff_ATapOnNothing_ClosesAtOnce becomes the one «a tap on nothing closes at once» (ClosePending asserts go); StaticStateResetTests zoom case; LodStatsTests ZoomFactor asserts; LodAuthoringRoundTripTests zoom lines + `_showGlobalZoom`; LodZoomEditorTabTests 137-157, 214; LodZoomLiveSyncTests + LiveSyncFieldMatrixTests the zoom_settings block; POIEditorVisualHierarchyTests ZoomSectionColor; WallSessionSurfaceTests ApplyZoomSettings (planted name renamed); LivingRoomSceneWiringTests 52-62 (asserts instead: no ZoomRig in the scene).
Rewrite: PoiCardTapZoomTests (it is «tap outside vs camera double-tap» + «card picture pinch never zooms the camera»): the double-tap cases go; one real tap on nothing closes at once; **a real pinch on empty camera space leaves `Camera.main.fieldOfView` as it was** (acceptance row 2); pinch on the card / Lamp lightbox / zoom_image keep, asserting the FOV instead of ARZoomState. PoiCardAudioSceneTests 222-230, 270-276: the «mini-player clear of the zoom column» checks go. OnTapSceneTests 143-150, FormatsSceneTests 281-288, WallPanelSceneTests 296-305 (column as an obstacle): pill/column checks go. WallPanelSceneTests 355/387: «camera zoom left alone» becomes «flat zoom left alone». WallArSessionSceneTests 26-27,164-176: `flat.ZoomTo` + one new case: a real pinch on the flat wall zooms the photo, one starting on a panel never does.
Swap `ARZoomState.SetZoom(z,..)` -> `FlatView.ZoomTo(z)` (z = 1 lines just go): ArScreenSceneTests:63, AzuOnWallSceneTests:88, CardFlowSceneTests:87,116,132-168 logs,215,263, CardTopFormatsSceneTests:382, ChosenPlaceGuideSceneTests:87,193,248, FormatsSceneTests:84,91, MediaPagePrints:44, St1PrintsSceneTests:226,228, V8SweepPrintsTests:105, OnTapFlowTests:72, OnTapSceneTests:94,360,393,405,486,560, WallPanelSceneTests:141,329,444, WorldSceneStage:28. Pins at 1× just go: ClusterGroupingTests, ClusterReconcileTests, ClusterPipelineIntegrationTests, ClusterReconcilePlayModeTests, DisplacementDemoFixture, LodRealPipelineTests:47,61, LodWallSceneTests:75,101, OrientationClusterIntegrationTests, OrientationLiveUpdateTests. ThemeTypeTests:46 counts UIDocuments ≥ 3 «(card, search, zoom)»: re-check the count without the zoom's.
Run at the end: EditMode Wall + Card + Find + PoiEditor + TestKit categories touched (StandingRuleTests, EditorRowBindingTests, DefaultsPinnedTests, LivingRoomSceneWiringTests, guards); PlayMode StandingSceneTests, ArScreenSceneTests, PoiCardTapZoomTests, PoiCardSceneTests, WallArSessionSceneTests, WallPanelSceneTests, OnTapSceneTests, LodWallSceneTests, LodRealPipelineTests, SearchSceneTests/SearchDemoTests/SearchSettingsFieldTests. Not CORE/FULL.

## 5. Prints
Before the first code change: ArScreenSceneTests' `ontap_<look>` (flat wall at 2×, the «2×» pill bottom right) in 4 looks; after: the same 4. `nozoom.jpg` = sheet before | after × 4 looks (tools/sheet.py): the pill gone, nothing else moved (pixel compare outside the pill's box, as this round must not change the look). Plus one AR-camera print after a real pinch (FOV unchanged).

## 6. Recipe lines
Skeleton n/a (removal, no page) · parts n/a (no kit part changes; TsChip stays) · look n/a (no token; comments only in 2 USS) · world n/a · visitor choices n/a (no key) · Editor: rows removed (#25-30) · data: no key in saved walls, note only · proof: prints above + guards (kit_lint, kit_catalog --check, token_lint, theme_values, settings_lint) + tests §4.

## 7. Acceptance (the round's table, proofs unchanged)
1 nozoom.jpg · 2 StandingRuleTests, StandingSceneTests, ArScreenSceneTests, PoiCardTapZoomTests, WallArSessionSceneTests + grep 0 hits of ARZoom/ZoomSettings/ZoomFactor/Unzoomed in Assets · 3 EditorRowBindingTests · 4 settings_lint 0.

## 8. Questions (recommendation taken unless told otherwise)
- Q1 Zoom on Select (Find, Editor «Zoom on Select» + 4 rows, `selection.zoom`) zooms the camera on a crowded tap: it goes with the camera zoom. Rec: remove now (it is the same camera zoom; a crowd on the flat wall can be pinched).
- Q2 Flat wall: keep its own pinch zoom (section 3, max 6×, no double tap, no pill). Rec: yes.
- Q3 Paths: deleted files/folders need their rows out of `tools/notes/Wall.tsv`, `Card.tsv`, `PoiEditor.tsv`, `TestKit.tsv`, `Services.tsv` (one line) and `tools/kit_lint.baseline:477` (ZoomControlView.uxml); none is in Paths. Rec: add `tools/notes/*.tsv` and `tools/kit_lint.baseline` to Paths.
- Q4 Docs outside Paths that still describe the zoom: `_2.4` Marker LOD §9-10 (zoom spec), `_world-container.md` gesture table l. 60-74 + l. 121 (in Paths: I update it). Rec: the Architect's domain lead updates `_2.4`; I update `_world-container.md` (rows «Pinça fora: zoom da câmara» -> «RA: nada; parede plana: zoom da foto»; double tap outside: nothing; pill row out) and §19 row 6a2 size S -> M.
- Q5 PoiCardTapZoomTests keeps its name (it still proves the card picture's pinch zoom). Rec: keep.
