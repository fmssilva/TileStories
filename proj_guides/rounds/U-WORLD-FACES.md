# U-WORLD-FACES · world-container · distance from the wall measured along each face's own normal (U-shaped and round walls)
Size: M
Stage: build (go 25 Dez; starts after U-WC2-8f2 closes)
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

## Plan (worker, 25 Dez; plan stage, no Unity, no code; waits for the go)
Read: this file, `context.md` (`ctx --verify` green: L0, rules, L1 Wall), `_world-container.md` §20h-§20i (24 Dez night note); code `WorldDepth.cs`, `WallFaceRule.cs`, `WallFaceRecords.cs` (FaceFrame), `WallPlaneData.cs` (faces[]), `WallPanelFrame.cs`, and every reader below; `WorldDepthGuardTests.cs`, `kit_lint.py` §19, `WallFaceRuleTests` (U fixture). Data: Panorama `wall.json` (3 free-standing prints, no `joins`/`turn_deg`), LivingRoom (no plane: a 3D room, untouched). Owners missing from the pack: none (the pack named 0; all found by grep `WorldDepth\.|\.forward|MarkerSpawnRoot|FaceFrame`).
Line numbers: the working copy of 25 Dez, with U-WC2-8f2's edits in it; re-read at build.

### What the grep found (the round file's premise, corrected)
1. **No face reaches the world today.** `WallFaceRule.Frames/Position` are read only by tests; `WallPrintsBackdrop` (Dev) lays prints flat at `x0_cm`. Every world thing stands in the flat frame of `WallSession.MarkerSpawnRoot` (`WallSession.cs:73`): POI positions are root-local metres (`POIPositionResolver`, Panorama x 20.236 m = 2023.6 cm on the 2393.4 cm plane), lifted along the root's local forward (`WorldDepth.Lifted`, `WorldDepth.cs:23`).
2. **The panel is no exception:** `fr.Normal` (`WallPanelView.cs:496`) is `wall.forward` of the root (`WallPanelFrame.cs:31`, built at `WallPanelView.cs:317` with `MarkerSpawnRoot`).
3. So on a U the *direction* alone is not enough: a marker at developed x on the right arm is still laid on the root's straight line. **The fix needs the point too** (developed x,y → its face's 3D spot), from the same face pose (Q1).

### Options (where the face frame lives)
| | How | For | Against |
|---|---|---|---|
| **A (rec.)** | One view owner `WallFaces` (new, `Wall/Runtime/Session/WallFaces.cs`, made by `WallSession`) builds one child Transform per face under `MarkerSpawnRoot` from a pure `WallFaceRule.RootFrames` (free chains start at their `x0_cm` on the root's line = today; joined faces turn from there). Answers `At(xCm)`, `Near(world)` (nearest face in the floor plane), `Point(xCm, yCm)`. Flat / no faces / one face → `MarkerSpawnRoot` itself. Readers swap their `wall = MarkerSpawnRoot` for the face; `WorldDepth`'s maths stays (it already takes the frame); `WorldDepth.Face(faces, x)` is the one entry readers call | every reader's existing `wall.forward/right/up/rotation` maths is right per face with a one-line change; `lossyScale` inherited; flat walls bit-identical | a Transform per face (12 for a round wall: cheap); must rebuild when `MarkerSpawnRoot` switches (`correctionAnchor`) or faces change |
| B | A pose struct `WallFacePose` (point, rotation) through every signature instead of `Transform wall` | no scene objects | ~45 signatures change (WorldPiece alone ~15, PictureQuadContent, PieceGizmoView, WorldLayers), collides with 8f2 everywhere |
| C | Each thing caches a normal at seat time | smallest diff | positions still flat; the normal is a second copy per object — against «one owner» |

### Today vs target (every wall-depth / wall-frame reader; A taken)
| # | Reader (file:line) | Today | Target |
|---|---|---|---|
| 1 | `WorldDepth.cs:12-24` | Cm/Off/OnWall take a forward; `Lifted` lifts along local `Vector3.forward` | + `Face(...)` entry (face by developed x or by world point) and `LiftedOn(face, ...)`; the flat overloads stay the maths; `Lifted` kept only for a wall with no faces |
| 2 | `WallFaceRule.cs` (pure) | `Frames` puts each free chain at the origin (a print's own tracking map) | + `RootFrames(faces)` (free chains at `x0_cm/100` on the root's line, y 0 at the top), + `Nearest(faces, frames, x, z)`; `Frames` unchanged (tracking keeps it) |
| 3 | `WallSession.cs:473` (marker spawn) + `:483` `StackOn(MarkerSpawnRoot)` + `:239` billboard `Configure(..., MarkerSpawnRoot)` | lifted along root forward; depth and wall-facing orientation from the root | z ≈ 0 + faces: local position = `WallFaces.Point(x·100, -y·100)` + its face's normal × `MarkerCm`, local yaw = the face's; `StackOn(face)`; billboard configured with the face (its «face the wall» mode turns with the arm). A 3D room (z ≠ 0) unchanged |
| 4 | `MarkerView.cs:486-491` `StackOn(wall)` | `Cm` along the root | along the face it is handed; keeps it as `MarkerView.Face` (one read for every later reader: rows 7, 8, 9, 10) |
| 5 | `LODController.cs:473, 509-510` (cluster) | centroid's `Cm` along `spawnRoot.forward` | centroid snapped onto its face (`OnWall`) + `Cm` along it; clusters do not join markers of two faces (`ClusterGrouping.Group` gets a face key — Q2) |
| 6 | `WallPanelView.cs:317` (`new WallPanelFrame(cam, MarkerSpawnRoot, …)`), `:496`, `:504` | the panel's flat frame, lift and rotation from the root | frame built on the anchor marker's `Face` → flat frame, `Yaw`, `Normal`, lift and `rotation` follow the arm; `:113`, `:126` (parenting, line host) stay on the root |
| 7 | `PlaceWorldGroup.cs:202-213` `Spot` (+ `:65` chosen box) | root right/up/forward | the marker's `Face` |
| 8 | `ChosenPlaceGuide.cs:58, 111-114` `MarkerBox(m, root)`, `WallShowTargets.cs:33, 49`, `AzuWorldView.cs:68, 176` | the box square on the root | `MarkerBox(m)` reads `m.Face` (signature loses `root`); Azu's `PtPerCm(cam, f, root)` stays (a screen scale, not depth) |
| 9 | `WorldPiece.cs:149, 305, 443, 577, 705, 756, 960, 972, 1041, 1056` (`wall = Session.MarkerSpawnRoot`) → `:408, 498, 567, 578, 706-708, 911, 962-994, 1058-1070` | every seat, body, drag plane, gizmo axis from the root | one `Wall` property = the face it was laid on (`Lay`: its spot's marker face; free: `Near(seat)`), re-picked on release and on Arrange; the 20 maths lines unchanged |
| 10 | `PictureQuadContent.cs:88-125`, `PieceGizmoView.cs:84-86` | the `wall` the piece hands | nothing to change (they get the face through row 9) |
| 11 | `WorldLayers.cs:49` `Place(wall, …)` | `wall.forward` of whatever it is given | unchanged; callers hand the face |
| 12 | `StandingFlow.cs:53, 62` | the root's right/up/normal for the lead piece's box | the lead piece's `Wall` |
| 13 | `WorldStatesDemo.cs:248-256` `Look`, `:419-435` `Reserve`, `:632-636` `At` (Dev) | camera, placeholders, `At(along, back)` on the root | the place's face; `At` maps `along` through `WallFaces.Point`; + case `UWall` (faces overridden in memory on the Panorama session: 3 arms at 90°, and `Round12`) for the print walk |
| 14 | `WallPrintsBackdrop.cs:69-75` `Stand`, `:85-90` `Add` (Dev) | prints laid flat at `x0_cm` | each print quad on its face Transform; `Stand` in front of the face's own normal (so the U shows its walls) |
| — | Out, root frame on purpose (positions, not depth): `WallArSurface.cs:28`, `FlatWallView.cs:48-56`, `PoiCardHost.cs:268`, `ArPlacementRule.cs` (Card), `WallDemoHost.cs:79-83` spawners, `MockLocalizationProvider` | — | named in the guard's allowed list with a reason |

Flat walls (Panorama, any wall without `joins`): `RootFrames` = today's line, every face Transform has the root's rotation → every number above is today's (proven by row 1's flat case and the census staying green).

### 6 dimensions
- design: n/a (prints prove geometry only; no look line). code: rows 1-14 (`Wall/Runtime/Rules/{World,Faces}`, `Session`, `Markers`, `Panel/World`, `Dev`); `Services/Runtime`: nothing expected (Paths kept in case `ScreenStack` needs a line).
- Editor: none new. 3.1.2 faces rows exist (`joins`, `turn_deg`); a ▶ «see this wall's faces from above» would help the developer check a U, rec. **later** (Q3), not this round.
- data: none (faces[] exists; no face = one face = today). settings: none. navigation: none.

### Guard (row 3)
`kit_lint` §19 grows a second spelling, «a wall frame taken from the spawn root» in the world drawers (`Wall/Runtime/{Markers,Panel,Lines,OnTap}`, `Wall/Dev/WorldStatesDemo.cs`, `WallPrintsBackdrop.cs`): `wall = …MarkerSpawnRoot`, `(MarkerSpawnRoot|spawnRoot|root)\.(forward|right|up|rotation)`, a `WorldDepth.*(…, root.forward)` call. C# twin `WorldDepthGuardTests.TheWallFrame_IsItsFace` with the same regex and owners (`WallFaces.cs`, `WorldDepth.cs`); the out-of-scope files of the table's last row on its `Allowed` with reasons. `tools/tests/test_kit_lint.py`: a planted `var wall = _layer.Session.MarkerSpawnRoot; … WorldDepth.Cm(p, wall.position, wall.forward)` red, `m.Face` green; no `kit_lint.baseline` line.

### Tests (named only)
- **EditMode `WorldDepthFacesTests`** (new, `Wall/Tests/EditMode`, pure): no faces / one face = the root (bit-equal to today's `Cm/Off/Lifted`); Panorama's 3 free prints = today's line; **U** (3 faces, two +90 turns, the `WallFaceRuleTests.U()` fixture): a point at x on each arm → that arm, normal (0,−1) / (−1,0) / (0,+1) in the root frame, 5 cm marker / 10 cm panel / 1 cm seat stand off along it, `Near` of a point 5 cm in front of each arm finds it, a shared edge = the face starting there; **round** (12 faces × 30°): each face's normal at 30° steps, every stand-off points to the circle's inside, `Near` right for all 12; **planted**: today's single-normal answer on the U's side arms is ≥ 4.9 cm off (the test would go red with the old code).
- **PlayMode `WorldStackSceneTests`** + case `UWall_EveryLayerStandsInFrontOfItsOwnFace`: the Panorama session with `UWall` faces: one marker per arm, a cluster on the back, 2 laid pieces on the side arms, the panel opened from a side-arm marker, the reserved placeholders; each one's `Cm` along its own face = its class's (5 / 1 / 10 cm …), along the root's normal ≠ for the side arms; `Round12` the same for 3 markers. `WorldLayerCensusTests` (Panorama, LivingRoom) green unchanged; `WallFaceRuleTests`, `ClusterGroupingTests` (+ face key case), `WorldDepthGuardTests`.
- Nothing wider (no CORE/FULL: not named).

### Print walk (one Unity job, after 8f2 closes)
`WorldStackSceneTests.Prints_UWall` (Explicit): the `UWall` scene from above (orthographic, straight down: each marker, piece and panel a few cm inside its arm) and at 45° (perspective, Premium light — the look is not under test), + `Round12` from above → `TestEvidence/Wall/faces_*.png`, sheet `TestEvidence/rounds/U-WORLD-FACES/faces.jpg` with a flat Panorama print beside (unchanged). Self-check list: nothing behind its own wall, nothing floating in the U's middle, the panel square to its arm, the prints on the three walls.

### Steps
1. Pure: `WallFaceRule.RootFrames`, `Nearest`; `WorldDepth.Face`, `LiftedOn` + `WorldDepthFacesTests` (EditMode, no Unity needed to write; `compile.py`).
2. `WallFaces` (Session) + `WallSession` rows 3; `MarkerView.Face` row 4; LOD + `ClusterGrouping` face key row 5.
3. Panel row 6; group/guide/show/Azu rows 7-8; `WorldPiece.Wall` row 9; StandingFlow row 12.
4. Dev rows 13-14 (`UWall`, `Round12`, backdrop per face).
5. Guard §19b + twin + planted case; `kit_lint`, `token_lint`, `theme_values`, `compile.py Wall`.
6. Unity (after 8f2): EditMode set, then the print walk, sheet, «ready for review», reviewer, then the named PlayMode set.

### Collisions with U-WC2-8f2 (it is editing these now; build starts after its close)
- `WorldPiece.cs`: 8f2 at 21-27 (`WorldItem`), 575-580 (`FloatSpot`, `ArrangeSize`) — FACES touches 567, 577-578 (the same functions) and the 10 `wall =` lines.
- `WorldLayer.cs` `Arrange` 348-420: 8f2's; FACES reads only `Session.MarkerSpawnRoot` at 351 (likely no change: the pieces carry their face).
- `WorldStatesDemo.cs`: 8f2 at 305-380 (`AtOnce` cases), 587-605 (`StandAt`); FACES at 248-256, 419-435, 632-636 + new cases (no overlap, same file: rebase).
- `WorldArrangeSceneTests`, `WorldArrangeRule`, `WorldData`, the rows: 8f2 only; FACES does not touch them.

### Risks
- Position mapping is new behaviour for any wall with joined faces (none in the data today; Panorama's prints are free chains → identical). If the go says direction only (Q1 «no»), a U would still be drawn on a straight line: the acceptance «every layer in front of its own face» cannot hold.
- `MarkerSpawnRoot` switches to `correctionAnchor` at runtime (`WallSession.cs:73, 97`): `WallFaces` rebuilds on that switch and on a faces edit (Editor live edit).
- A piece dragged across a corner keeps its face until release (then `Near`); a piece arranged on screen stands in front of the face of its place.
- Data x (root-local metres ×100 = developed cm) holds for wall-plane walls (Panorama); checked against `WallUnits` in step 2, a different unit → the conversion goes through `WallUnits`, never a constant.
- Marker orientation «face the wall» (`MarkerOrientationResolver` via `MarkerBillboard._spawnRoot`) turns with the face: checked in the 45° print.

### Questions (my recommendation taken unless told otherwise)
1. Include the point mapping (developed x,y → its face's spot), not only the normal — **rec.: yes** (without it the goal fails, see «What the grep found»); option A.
2. Clusters across a corner — **rec.: never join markers of two faces** (a cluster's disc would float inside the U); the face is a key in `ClusterGrouping.Group`.
3. Editor ▶ for a U (3.1.2 faces seen from above) — **rec.: later round**, none now (row 5: none new).
4. Round wall data shape — **rec.: many short faces in `faces[]`** (12 in the test), no new `arc` key (§20i says «círculo = muitos troços»).

## Go (Architect, 25 Dez)
Accepted: Q1 yes (points mapped onto their face, not only the direction); option A (`WallFaces` owner, one child Transform per face under `MarkerSpawnRoot`, readers swap root for face, flat walls unchanged); Q2 clusters never join two faces; Q3 the Editor ▶ for a U wall goes to a later round (noted in `_world-container.md` §19); Q4 round wall = 12 short faces, no new key. Build after 8f2 closes (WorldPiece.cs, WorldStatesDemo.cs overlap).
