# U-WORLD-LAYERS-1 · world-container · one door for depth and order in the world, typed layers, the panel's one number, ScreenStack, the census
Size: M
Stage: build
Base: 9f98de997
Paths: TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/AppShell/Runtime/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/OnTap/Runtime/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Apps/*/Data/*; tools/kit_lint.py; tools/kit_lint.baseline; tools/doc_check.py; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/world-container/_world-container.md; proj_guides/domains/app-tab/*; TileStories/Assets/Apps/LivingRoom/LivingRoomScene.unity; TileStories/Assets/Apps/Panorama/Dev/PanoramaDevScene.unity; TileStories/Assets/Framework/DevTools/Device/FrameTimeReadout.cs; proj_guides/rounds/U-WORLD-LAYERS-1.md; TestEvidence/rounds/U-WORLD-LAYERS-1/*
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
| 8 | world | the container keeps its behaviour: placing, handling, wall view, markers | test: WorldPlacingSceneTests, PieceHandlingQaTests, WallPanelSceneTests, WorldStackSceneTests | green | open |

## Plan (worker, 24 Dez; waits for the go)
Read: `context.md` (fresh) L0 · rules · L1 Wall, AppShell, TestKit, PoiEditor · L2 code:Services/Runtime/Ui; `_world-container.md` §20h; study whole; `_app-tab.md` 4b; skills editor-rows, visual-check. Code read: `WorldStackRule.cs`, `WorldDepth.cs`, `WorldLayer.cs` 66-76/495-545, `WorldStackGuardTests`, `WorldDepthGuardTests` (Owners/Allowed), `kit_lint.py` §18-§20 + baseline, `doc_check.py`, `WorldRows.cs` 111-138/700-728, `WorldRecords.cs` WorldClasses, `MarkerLeaderLine.cs`, `WorldStatesDemo.cs` 244-256/378, `HELPERS-1` diff (ChosenPlaceGuide, WallPanelView, PlacingAidsView). Owners missing from the pack (the pack names none): all of the above; not blocking.
Search: `exists:` WorldStackRule/WorldDepth (extend), WorldLayer.WorldRoot (the S1 door), WorldCell.lift_cm (every class already has it: no schema change), WorldClassResolver.MarkerCmOf (the pattern for PanelCmOf), HelpersCensusSceneTests (the census pattern; `SurfaceCensus` is the UI-surface census, not reusable). `none found:` «WorldLayers», «WorldLayerId», «ScreenStack», «layer tag», «sorting seat».

### A. Shape (code)
- `Rules/World/WorldStackRule.cs` (pure, stays the table owner): `enum WorldLayerId` front to back (17): DevOverlays, SystemNotices, Pages, ScreenUi, WorldScreen, PieceControls, Helpers3D*, WallPanel, HeldPiece, FloatingPieces, LaidPiece, Markers, Lines, Surface*, Ghost, WallPhoto, Opaque3D* (*reserved, no client). `LayerBy` + `Surface`, `Opaque`. `WorldLayerRow(WorldLayerId id, name, by, draws, who, row, setting, lostWall, givesWay)`; `Layers` = 17 typed rows (= new 4b). New pure `Order(WorldLayerId, float cm = 0, int rank = 0)` and `Range(WorldLayerId)` (min..max; Screen/Opaque rows: none); `LayerOf(StackPiece)` = Held/Laid/Floating. `Depth/Mark/Piece/Rank` unchanged inside.
- **Band numbers fixed:** WallPhoto −100 · Surface −60 + 4·sub, 8 subs (map, then-and-now, time of day, repaint K1, patch, flat animation K2, highlight H13, See through) = −60…−32 · Lines −20 halo / −19 core · Markers/Laid/Floating by depth 0…6413 (400 half-cm steps × 16 + 13) · Held 7000…7009 · WallPanel 7100 · Helpers3D 7150 · PieceControls 7200. Test asserts: every number inside int16, ranges disjoint and in the table's order, depth max < Held, Surface max < LineHalo.
- `Panel/World/WorldLayers.cs` (new, the one door; runtime): `Seat(Renderer r, WorldLayerId id, int rank = 0, float cm = 0, bool under = false)` and `Seat(Canvas c, …)`: writes `Order(id,cm,rank)` (−1 when `under`: the shadow) only when it differs, adds `WorldLayerTag {Layer}` once, returns the order; Opaque3D: tag only; a Screen row: throws (screen rows go by `Root`). `Root(WorldLayer, WorldLayerId)`: WorldScreen → `WorldRoot()`, ScreenUi → `ScreenRoot()` (Azu's declared row). `Place(Transform wall, Vector3 onWall, float cm)` = `onWall + WorldDepth.Off(wall.forward, cm)`. `WorldLayerTag` (MonoBehaviour, 1 field) beside it.
- `WorldDepth.PanelCm = 10f`; `WorldClassResolver.PanelCmOf(wall, app)` (wall > app > 10, as MarkerCmOf); `WorldLayer.PanelCm` set in `Use` (live sync rides the existing applier).
- `Services/Runtime/Ui/Screens/ScreenStack.cs` (kit owner): `World = -1, Ui = 1, Card = 2, Pages = 10, Dev = 10000` (notices are a layer inside the Pages document, no own doc: no const) + `ScreenSeat` (MonoBehaviour, `ScreenStackId` field, Awake writes its UIDocument's order). WorldRoot doc → `ScreenStack.World`.

### B. Today → target, per place (study numbering; lines checked at 9f98de9)
| # | Place | Today | Target |
|---|---|---|---|
| 1 | `FlatWall/World/FlatWallView.cs:108` | `Photo.sortingOrder = WorldStackRule.Wall` | `WorldLayers.Seat(Photo, WallPhoto)` |
| 2 | `Lines/World/WorldLineView.cs:12-13, 92` | `lr.sortingOrder = order` (Allowed) | `Seat(lr, Lines, rank 0 halo / 1 core)`; HaloOrder/CoreOrder consts go |
| 3 | `Markers/World/MarkerLeaderLine.cs` + `POI_Marker.prefab:253` | prefab order 0 | seated in **W3 Markers**, rank 0 (under its marker, rank 1) by `MarkerView.StackOn`; prefab untouched (see §20 below) |
| 4 | `Markers/World/MarkerView.cs:487` | `canvas.sortingOrder = Mark(Cm(..))` | `Seat(canvas, Markers, 1, Cm(..))` + its leader line |
| 5 | marker effects | inherit the canvas | unchanged (inherit; census walks the canvas) |
| 6 | `Markers/LODController.cs:510` | cluster `Mark(Cm(centroid))` | `Seat(clusterCanvas, Markers, 1, Cm(centroid))` |
| 7-9 | LOD, PriorityLadder, Tuck/Covered | n/a | unchanged; «gives way» column shows the ladder |
| 10-11 | `Panel/World/WorldLayer.cs:72-73`, `PictureQuadContent.cs:71, 78-80` | `Renderer.sortingOrder = body`, `shadow = body - 1` (Allowed ×2) | `PictureQuadContent.Stack(id, rank, cm)` → `Seat(body, id, rank, cm)` + `Seat(shadow, id, rank, cm, under: true)`; `WorldLayer` hands `LayerOf(StackPiece)` + rank |
| 12 | ghost (in mesh) | body's | row Ghost, no own renderer (table only) |
| 13 | `Panel/World/PieceGizmoView.cs:51` | `= WorldStackRule.Controls` | `Seat(r, PieceControls)` |
| 14 | `Panel/World/WallPanelView.cs:21, 85, 300, 495` | `LiftCm = 10`, `Lift = LiftCm`, renderers `= Panel`, `anchorW - fr.Normal * (Lift/100f)` | `Lift` default = `_layer.PanelCm`; `Stack()` → `Seat(r, WallPanel)`; `anchorW + WorldDepth.Off(fr.Normal, Lift)` (same point: Off = −normal·cm/100); `LiftCm` const goes |
| 14b | `Rules/OnTap/OnTapDepthRule.cs:21`, `OnTapComposeRule.cs:340` (`OnTapDecl.LiftCm 10`), `OnTap/World/OnTapHost.cs:169-170`, `Editor/OnTapRows.cs:260` | its own 10 cm, cap 12 | `OnTapDepthRule.Of(..., panelCm)` = `min(panelCm, LiftMaxCm)`; `OnTapDecl.LiftCm` goes (Lab test row reads `WorldDepth.PanelCm`); cap 12 stays (On tap's own; Out) |
| 15 | `Card/.../CardOnWallView.cs:64` | panel alias | **Out** (U-CL-CARD-WORLD); its renderers sit under the seated panel, so the census passes; `OnTapHost.SortingOrder` alias stays for it |
| 16 | `ArPlacementService/Rule` | §14/§19 baseline | **Out** (U-MD-3D-WORLD) |
| 17-18, 28 | Wall Life, H13 frame, figure/minimap | not built | rows Surface/Floating/Opaque3D/WorldScreen reserved; placeholders in the ▶ |
| 19 | `Wall/Dev/WorldStatesDemo.cs:256` | `centre - wall.forward * depthM` | `WorldLayers.Place(wall, centre, depthM * 100)` (§19 ×2 → 0) |
| 20 | `CardPreviewStage` | exempt | exempt (census walks the wall root + WorldLayer only) |
| 21 | `WorldLayer.cs:536, 542` | `= low.sortingOrder - 1` (Allowed) | `= ScreenStack.World`; screen docs ≥ `ScreenStack.Ui` checked by ScreenStackTests |
| 22-24 | placing aids, piece controls, gestures (`WorldPiece.cs:160-164, 302-303`, `PieceGestures.cs:189-223`) | `WorldRoot()` | `WorldLayers.Root(layer, WorldScreen)` |
| 25 | `ChosenPlaceGuide.cs:119` (HELPERS-1 frame + Toward) | `ScreenRoot()`: over the search, dock, bar | `Root(layer, WorldScreen)`: under the screen UI (§20h decided); its §14 `Project` line stays (U-CL-GUIDE-WORLD) |
| 26 | `WallPanelView.cs:578` (HELPERS-1 Toward chevron) | `ScreenRoot()` | `Root(layer, WorldScreen)` |
| 27 | `AzuWorldView.cs:210` | `ScreenRoot()` | `Root(layer, ScreenUi)`: Azu declared screen UI (§20h); its `Project` ×3 stay (Out) |
| 29-30 | 8 scene docs (LivingRoom 338/853/1441/1512, Panorama 264/725/1313/1384) | saved 1 / 2 | saved 0 + `ScreenSeat` (Ui / Card) on each; §20 ×8 → 0 (**Q1**) |
| 31 | `AppShell/Runtime/Router/AppScreensHost.cs:22, 58` | own const 10 | `ScreenStack.Pages`; const goes (§18 ×2 → 0) |
| — | `DevTools/Device/FrameTimeReadout.cs:16, 60` | own const 10000 | `ScreenStack.Dev` (§18 ×2 → 0) (**Q1**) |
| — | `WorldStatesDemo.cs:156, 392` | `ScreenRoot()` for the demo dock | unchanged: a demo screen panel (S2), not a world thing |

### C. Guards
- `WorldStackGuardTests`: owners = WorldStackRule.cs, WorldLayers.cs, ScreenStack.cs; a write reading `ScreenStack.*` is through the rule; scope widened to every runtime root (`SourceRoots.Runtime()` + Dev); its in-code `Allowed` → **empty**; the only exceptions are kit_lint.baseline §18's lines (CardOnWallView:64), read by the test, so one list (**decision**: the alternative, keeping the scan to Wall/Runtime, hides the card).
- kit_lint §18 THROUGH_THE_RULE + owners mirror the above; §19 loses WallPanelView ×1 and WorldStatesDemo ×2; §20: a saved LineRenderer is fine when a script on its GameObject calls `WorldLayers.Seat` (MonoBehaviour `m_Script` guid → .cs) — POI_Marker leaves without a prefab edit (**decision**; option B, creating the line in code and stripping the prefab, costs a prefab edit and moves its material to code); scene lines leave with Q1. §14 gains `\.ScreenRoot\s*\(` outside WorldLayer.cs/WorldLayers.cs (Azu goes through `Root`, so 0 lines; the demo's 2 are Dev screen panels → `Root(layer, ScreenUi)` too).
- `doc_check`: parses `new WorldLayerRow(WorldLayerId.X, "name", LayerBy.Y`; BY + `superfície` → Surface, `opaco` → Opaque.
- `WorldDepthGuardTests.TheLayersTable_TwelveRows…` → 17 rows, reserved rows named.

### D. Dimensions
- **Design:** no look change. Layers ▶ prints, 4 looks + flat; placeholders (Surface quad flat on the wall, Helpers3D quad by the panel, Opaque3D quad 15 cm out, half over the panel) tinted by kit category tokens (`--ts-surf-category-n`), Dev only. 4b table rewritten to the 17 rows + columns Setting · Lost wall · Gives way (study §2c, piece controls row fixed: ✕/scale on S1, arrows W9).
- **Code:** A + B. **Editor:** 1.2.8 › World layers lists the 17 rows with the 3 new columns (WorldRows.cs:133-138); Classes › Wall panel row gets «In front of the wall (cm)» (empty = 10, 0-30, step 0.5; help: «On tap stops at 12 cm») in both 1.2.8 and 2.5 (same drawer, scope bar); EditorIndex.json help of the panel row + world-layers row, mirrored in the Lab's EDITOR_INDEX.md. **Data:** `app/world.json › classes.panel.lift_cm` (field exists on WorldCell; no file written unless an author sets it). **Settings:** none new; the rows' Setting column names the registry's keys: `wall.labels` (Markers' labels), `wall.life` (Surface K1/K2, Floating K4/K5, Opaque3D K3), `wall.hints` (WorldScreen aids, Helpers3D), `wall.pointers` (chevrons, glow), `wall.minimap`, `wall.photo` (WallPhoto), `motion.reduce` (every animated row). **Navigation:** n/a: layers are no page and add no path, Back or page state.

### E. Tests (new · changed)
- EditMode: **WorldLayersTests** (new: typed list = rows, ids unique and ordered; bands int16, disjoint, in order; Order per row; Seat writes, tags once, skips equal; PanelCmOf empty → 10, app, wall wins; JSON `classes.panel.lift_cm` loads; OnTapDepthRule reads it, capped 12; WallPanelView lifted point = Off). **ScreenStackTests** EditMode part (consts in order; the two scenes: every screen UIDocument saved 0 with a ScreenSeat). WorldStackGuardTests, WorldDepthGuardTests (+ its 1.2.8 Editor real clicks: panel cell writes `lift_cm` 14 by a click, empty clears), WallOnTapComposeRuleTests.
- PlayMode: **WorldLayerCensusTests** (new: Panorama demo, `WorldStatesDemo.Census` = Layers + panel open + gizmo + line + placeholders, front, then the flat wall; LivingRoom room scene: every Renderer/Canvas/world UIDocument under the wall root and WorldLayer carries a tag (own or a parent's) and its order sits in `Range(tag)`; world-code VisualElement hosts sit under WorldRoot's doc except Azu's). **ScreenStackTests** scene part (LivingRoom: docs at their ScreenStack orders, WorldRoot doc below all). Kept green: WorldPlacingSceneTests, PieceHandlingQaTests, WallPanelSceneTests, WorldStackSceneTests (DrawOrderFollowsDepth), HelpersCensusSceneTests, AzuOnWallSceneTests.
- Print walk: `WorldStackSceneTests.Prints_Layers_…` writes `TestEvidence/rounds/U-WORLD-LAYERS-1/layers.jpg` (4 looks × front/45° + flat + the Opaque-vs-panel close-up).

### F. Unity, one job per mode
0 · compile.py (Wall, Services.Ui, AppShell, DevTools, Editor, tests) + kit_lint/token_lint/theme_values/doc_check/kit_catalog --check green before Unity. 1 · Edit Mode, no run: add ScreenSeat to the 8 scene docs, zero their orders, save; reopen LivingRoom. 2 · EditMode job (E EditMode). 3 · PlayMode job: print walk first in the same job + census + the kept fixtures; look at layers.jpg beside the depth.jpg reference (the look must not change), fix, re-run once. 4 · round_check.

### G. Risks
- WorldScreen is a lower doc: the chosen-place frame and the panel's Toward chevron now draw under the search, dock and nav bar (decided), and the chevron's small-panel tap must still reach it (the placing aids' buttons on WorldRoot already do) → HelpersCensusSceneTests + a chevron-tap case.
- Marker canvas rank 0 → 1 (leader line under it): every marker order +1, still under every piece at the same step (pieces from PieceAt 4); DrawOrderFollowsDepth proves it.
- URP: does a world-space UIDocument test depth against opaque 3D? The Opaque placeholder print says; if the panel is hidden, rule 3 (W6-W9 win) needs a ZTest note → question, not fixed here.
- Seat on the panel runs every frame: compare-before-write, tag once; frame cost read from the census run.
- Scene saves while the LivingRoom is open: done in step 1 only, never during a run.

### Questions (each with my recommendation; I go on with it)
- **Q1 Paths:** the 2 scenes (`Apps/LivingRoom/LivingRoomScene.unity`, `Apps/Panorama/Dev/PanoramaDevScene.unity`) and `Framework/DevTools/Device/FrameTimeReadout.cs` are outside Paths, but acceptance 4/7 and the baseline give their lines to this round. Rec.: add the three. If not: `Baseline: kept` for those lines, ScreenStack read by AppScreensHost and WorldRoot only.
- **Q2:** acceptance row 8 names `WorldStatesSceneTests`, which does not exist. Rec.: read it as `WorldStackSceneTests`.
- **Q3:** leader line: 4b (LAYERS-0) puts MarkerLeaderLine in Lines, study §2c and the §20 baseline line put it in Markers (W3). Rec.: W3, under its marker (it moves with it); 4b follows.

## Go (Architect, 24 Dez)
Plan accepted with its 5 decisions. Q1: the 2 scenes and FrameTimeReadout.cs added to Paths (scenes: only the sorting/seat edits the plan names, save only if dirty from them). Q2: row 8 reads WorldStackSceneTests (fixed). Q3: leader line in Markers, just under its marker; fix rule 4b and its doc_check table to match. Build, one EditMode job, one PlayMode job with the print walk first, look at layers.jpg, report.
