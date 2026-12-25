# U-KIT-HELPERS-2 · app-tab · world helpers in 3D: the 3D arrow (H3), the visitor figure + green ground chevrons (H4-D), the move arrows (H6), the edge light of «Toward»
Size: M
Stage: build (go 25 Dez) (written, waiting for the go)
Base: 847e4e5cd
Paths: TileStories/Assets/Framework/PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs; TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs; TileStories/Assets/Framework/AppShell/Runtime/AppDesignHost.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers/*; TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/*; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/app-tab/*; proj_guides/domains/world-container/_world-container.md; tools/kit_lint.py; tools/tests/test_kit_lint.py; tools/kit_lint.baseline; TileStories/Assets/Framework/Apps/*/Data/app/helpers.json; tools/token_lint.baseline; TestEvidence/rounds/U-KIT-HELPERS-2/*
Model: Opus, medium

Goal: the world helpers that are still flat become the decided 3D ones, all drawn by the one Helpers owner (`Helpers.Show`, U-KIT-HELPERS-1) and seated through `WorldLayers.Seat`; the world container uses them with no drawing of its own.
Replaces: today's flat visitor pill arrow / chevron pair for «move yourself», the flat move-axis arrows of U-WC2-8h, the old edge glow still used by the helper that points to a spot off screen (`Toward`).
Out: the celebrations (snap glow + wave, game goal panel + `TsStars`, 1.2.7 Celebration: U-KIT-HELPERS-3); the final showcase prints for the developer (U-HELPERS-SHOW, only at the end of the Helpers domain); the skin round (U-WC2-7).
Look: `TestEvidence/rounds/U-KIT-HELPERS/helpers2.html` + `captures2/` + `study2.md` (decided 24 Dez); `_app-tab.md` Helpers row («Escolhas dele (24 Dez…)»).

## Pack
- Decisions in force (24 Dez, the 18 recs accepted with his changes):
  - **H3 3D arrow:** extruded arrow + 2 echo copies lit 1-2-3, face always to the camera, front/back at 30°; in Premium less transparent and fuller, close to Playful.
  - **H4 visitor:** version D (ring with pointer), the Playful figure and the Premium arrow in both styles (Premium = Playful); the green chevrons of H1 in 3D, always **lying on the floor** (horizontal arrows in real perspective, like version C), whatever the direction; fixed on-screen size 44 pt, S/M/L; arrival: the figure turns gold and a gold ✓ rises, then all goes.
  - **H6 move arrows:** simple, 3D, not round, the same arrow as H4-D; left/right and up/down against the piece, front/back at the piece's centre; never pointing at the visitor at 0°: when an axis faces the camera it snaps ~15° to the diagonal; front = vivid blue, back = ghost blue; tubes 26×9 pt, touch 44 pt.
  - **Toward edge light:** the off-screen helper uses the HELPERS-1 edge light (ellipse under the chevron, at the camera's free-area edge, under dock/bars), not the old glow.
- Owners: one `Helpers` owner draws all; world helpers seat through `WorldLayers.Seat` (layer census stays green); motion through the one motion door (Full/Calm/Reduced); sizes and colours from tokens (new ones in `valores.md` if needed).
- Budget: ≤ 4 draw calls per helper family; measure ms/frame in the Editor with the demo full.
- Editor: 1.2.5 «Helpers» rows for the new families (size S/M/L where decided), each with ▶ demo (editor-rows skill).
- 6 dimensions: design (demo page prints, 4 looks, beside helpers2 captures), code (owner + world container callers), Editor (rows), data (none expected — say), settings (motion level only), navigation (none — say).
- Skills: unity-test-run, unity-playmode-fixture, visual-check, editor-rows, page-build.
- Plan first (M): today vs target with file:line (incl. every caller in the world container that draws its own arrow today), the tests (owner census: no helper drawn outside the owner; planted case), the print walk, risks; wait for the go. Reviewer before the final selection.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | H3, H4-D, H6 and Toward drawn by the Helpers owner; no world-container file draws its own arrow/figure/glow | test: HelpersCensusSceneTests | green; planted stray red | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-2 |
| 2 | code | H6 axis snap: an axis facing the camera turns ~15° to the diagonal; front vivid, back ghost | test: HelpersRuleTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-2 |
| 3 | code | H4 chevrons lie on the floor for every direction (left, right, forward, back, diagonals) | test: HelpersRuleTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-2 |
| 4 | code | world helpers seat through WorldLayers.Seat; census green, no new baseline lines | test: WorldLayerCensusTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-2 |
| 5 | code | motion: Full animates, Calm once, Reduced still | test: HelpersRuleTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-2 |
| 6 | editor | 1.2.5 rows + ▶ demo; EDITOR_INDEX + EditorIndex.json in step | test: ComponentsEditorNodeTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-2 |
| 7 | design | demo page prints, 4 looks, each family beside its helpers2 capture | img: TestEvidence/rounds/U-KIT-HELPERS-2/helpers.jpg | looked at by Architect | open: missing TestEvidence/rounds/U-KIT-HELPERS-2/helpers.jpg |
| 8 | design | cost: ms/frame with the demo full, Editor | img: TestEvidence/rounds/U-KIT-HELPERS-2/helpers.jpg | number reported | open: missing TestEvidence/rounds/U-KIT-HELPERS-2/helpers.jpg |
| 11 | data | one key app/helpers.json › figure_size (s · m · l, empty = m) | test: ComponentsEditorNodeTests | green | open |
| 9 | settings | motion level only | n/a: no new visitor key | — | done |
| 10 | navigation | none | n/a: no route, Back or page change (‹ still closes the gizmo first) | — | open: proof must start with img: / test: / run: / file: / n/a: |

## Plan (worker, 25 Dez)
Read: context.md (L0, rules, L1 Wall + PoiEditor, kit card, app-tab rules, L2 Helpers), study2.md + captures2 `h3_light`, `h4_light`, `h6_light`, `_app-tab.md` Helpers row, `_world-container.md` R3/R6/§20g. Owners missing from the pack: none (`HelperMatcap` does not exist yet: it is born here).

### Today vs target (file:line)
| Family | Today | Target |
|---|---|---|
| H4 «move yourself» | `Helpers.cs:120` Walk = flat `EdgeIndicatorView{Pair, You}`; asked at `PlacingAidsView.cs:43`, moved at `:74-79` from `WorldPiece.cs:445,507` (`StandingFlow.SideFor`); its Pair/Lead code `EdgeIndicatorView.cs:164-189,250-262,443-460` | Walk = 3D **TsHelperFigure** (Playful figure + floor ring + green chevrons **lying on the floor** in real perspective, any floor direction; 44 pt on screen, S 36 · M 44 · L 56; arrival = gold figure + gold ✓ rising, then gone). `PlacingAidsView.ShowWalk` passes a floor direction + the client-made pose; Pair/Lead code deleted |
| H6 move arrows | `PieceGizmoView.cs:43-188` builds its own mesh (prisms + pyramids, UI/Default, ZTest Always), lean 35° (`PieceTransformRule.ZLeanDeg`, `:91-97`) | the owner's **TsMoveArrows** draws: the same extruded arrow as H4-D (flat, not round), x/y against the piece's edges, z out of the piece's centre; an axis facing the camera snaps ~15° to the diagonal (`HelperArrowRule.Snap`); front = vivid blue, back = ghost blue; 26 × 9 pt, touch 44. `PieceGizmoView` keeps only geometry in, `Hit`/`AxisDir`/drag (no mesh); seat stays `PieceControls` |
| H3 pointer | none (layer row `Helpers3D` reserved, `WorldStackRule.cs:140`; placeholder in `WorldStatesDemo.Reserve`) | **TsHelperArrow**: extruded arrow + 2 echo copies lit 1-2-3 (H1 timing), wide face to the camera, toward/away tilted 30°, wall shadow; Premium fuller/less transparent (near Playful). No container client yet (owner + demo + census); row unreserved |
| Toward | `EdgeIndicatorView.cs:522,573-610` old strip+bands glow when `!Angle`; clients `ChosenPlaceGuide.cs:90,98-102`, `WallPanelView.cs:581-585` pass no Area | Toward lights the HELPERS-1 edge light (ellipse/rim, `PaintLight`) at the camera's free-area edge, under dock/bars; clients pass `Area`; old `Glow()` + `MidDepth` + `--ts-edge-glow-depth`/`--ts-edge-mid-depth` (if no other reader) removed |

### Design (how)
- **One owner, 3D side.** `Helpers.Show(kind, target, owner)` gains kinds `Pointer` (H3), `Move` (H6); `Walk` turns 3D. A 3D handle holds a GameObject (`handle.Body`), not a VisualElement; `Helpers.Live` lists both (3D = active body). Parts in `Ui/Components/Helpers/`: `TsHelperArrow`, `TsHelperFigure`, `TsMoveArrows` (Ts* so kit_catalog lists them), one mesh builder `HelperShapes` (arrow, chevron, ring, figure, ✓; built once per size, 0 B per frame like 8h), shader `Resources/TileStories/Helpers/HelperMatcap.shader` (vertex colour, fake matcap light + rim, inverted-hull ink pass; Resources = in the build, no ProjectSettings edit).
- **Seat seam (Services cannot see Wall).** Rec. **A**: the target carries the seat: `HelperTarget.Seat = r => WorldLayers.Seat(r, WorldLayerId.Helpers3D)` (Move: `PieceControls`); Show throws without one, so no unseated helper. B: a static `Helpers.WorldSeat` set by Wall at load (hidden global). C: move the 3D parts into Wall (two owners).
- **Pose comes from the client** (kit_lint §14 stays green, the owner never projects): the target carries `At` (world point), `Frame` (wall right/up/out), `PtPerM` at that point and the camera position (face-to-camera). The world container already has all of these (`PieceGizmoView.Show`, `ScreenFrame`).
- **Pure rule** `Rules/Helpers/HelperArrowRule.cs` (Services): `Snap(axis, toCamera, deg)` (head-on axis → ~15° to the down-right diagonal), `Face(dir, toCamera)` (wide face to the camera, toward/away lean 30°), `Floor(dir, up)` (any direction → lying on the floor plane), `Echo(i, age, pace)` (reuses `HelperLookRule.Chevron`), `Size(form)` (S/M/L).
- **Motion** through `UiMotion.MotionNow()` + `HelperLookRule.PaceOf`: Full runs, Calm one run then still, Reduced still (no echo light, no rise: the ✓ just shows).
- **Budget**: H3 = body + ink + shadow = 3 draw calls; H4 = figure/ring/chevrons one mesh + ink + floor shadow = 3; H6 = one mesh + ink = 2. Measured with `UnityStats` + `FrameTimeReadout` in the demo.

### 6 dimensions
- design: tokens new in `valores.md` (level 4, `--ts-cmp-*` / `--ts-world-*`): `--ts-world-arrow-cm` 12, `--ts-world-arrow-lean` 30, `--ts-world-arrow-echo` 2 · `--ts-cmp-standing-size` = `--ts-disc-m` (S 36 / L 56 as `-s`/`-l`) · `--ts-cmp-gizmo-len` 26, `-tube` 9, `-snap` 15, `-back-alpha` (ghost) · colours only from existing tokens (`--ts-positive`, CTA gold, `LineRule.AxisX/Y/Z`, `--ts-line-ink`). Theme asset + generated USS in step (theme_values).
- code: Services `Ui/Components/Helpers/*`, `Rules/Helpers/*`, `Data/AppHelpersSettings.cs`; Wall clients `PlacingAidsView`, `WorldPiece` (pose in), `PieceGizmoView` (no mesh), `ChosenPlaceGuide`/`WallPanelView` (Area), `WorldStackRule` row `Helpers3D` unreserved (drawer: Helpers); `EdgeIndicatorView` cleaned (Pair, Lead, old glow).
- Editor: 1.2.5 › Helpers: rows **Pointer arrow** (▶ demo), **Visitor figure** + *Size* S · M · L (▶ demo), **Move arrows** (▶ demo); Helpers page row help updated (pair section goes); EDITOR_INDEX + EditorIndex.json via render_index.
- data: **one key**, `app/helpers.json › figure_size` ("s" · "m" · "l", empty = m; AppHelpersSettings, no migration) — the round said «none expected»; the S/M/L row needs it (question 2).
- settings: `motion.reduce` level only; `wall.hints` already hides the figure (`Aids.Seen`); no new key.
- navigation: none (‹ still closes the gizmo first, unchanged).

### Demo + prints
Rec. **A**: a 3D stage in `Wall/Dev` (`WorldStatesDemo.Helpers3D(session, family, view)`) on the Panorama flat stage (`WorldSceneStage`): the real camera, the real seat and cost. Sheets by a PlayMode print test, composed with `tools/sheet.py`: H3 8 directions × 2 looks (Premium | Playful), H4 left/right/forward/back/diagonal + arrival + S/M/L, H6 head-on (snap) and 35° side, Toward at an edge with the dock; 4 looks; each beside its `captures2` print → `TestEvidence/rounds/U-KIT-HELPERS-2/helpers.jpg` + the ms/frame and draw calls with the demo full. B: RenderTexture cells on the UI Helpers page (one page for all helpers, but a fake camera and fake cost).

### Tests
- `HelpersRuleTests` (new, EditMode, pure): snap ~15° for a head-on axis and none off-axis; front vivid/back ghost alphas; floor chevrons lie in the floor plane for left, right, forward, back and 4 diagonals; H3 face to the camera + 30° lean; Full/Calm/Reduced paces.
- `HelpersOwnerTests` (extend): kind → part map incl. the 3D kinds; Show without a seat throws; Live lists 3D handles.
- `HelpersCensusSceneTests` (extend): a laid piece lists Walk 3D + Move under its owners; **planted stray**: a renderer seated in `Helpers3D`/`PieceControls` that no handle owns → the census names it (red); no `MeshFilter` mesh built in `Wall/Runtime/Panel/World/*` outside the owner's parts.
- `WorldLayerCensusTests` (run as is: green, no new baseline line).
- touched, rerun: `StandingSceneTests`, `PlacingHoldSceneTests` (Walk now 3D), `PieceHandlingSceneTests` (gizmo hit/drag), `WorldPieceShadersTests` (HelperMatcap found), `ComponentsEditorNodeTests` (rows + ▶), `render_index --check`.

### Risks
- H6 hit/drag must keep 8h's behaviour (drag along the axis, finger leads) while the mesh moves owner: `PieceHandlingSceneTests` is the net.
- `WorldPiece.cs` ~1080 lines: I only change the gizmo/aids calls, no other cleanup (whole-file cleanup = its baseline lines only).
- Inverted-hull ink on thin 9 pt tubes may alias on device: checked in prints at phone size; fallback = rim only.
- Overlap with **U-WC2-8i**: the figure + its StandingFlow hookup + arrival land here, so 8i shrinks to its «Visitor position» demo states and the 8-direction scene acceptance (question 1).

### Questions (recommendation taken unless told)
1. 8i overlap → rec.: this round draws and hooks the figure (Walk 3D, arrival); 8i keeps only its demo/acceptance in the scene.
2. Data key `app/helpers.json › figure_size` for the S/M/L row → rec.: yes (existing owner, empty = M).
3. Seat seam → rec. A (seat carried by the target).
4. Demo → rec. A (3D stage in Wall/Dev, real camera).
5. kit_lint §21 «helper by hand» to name the new parts (`tools/kit_lint.py` is outside Paths) → rec.: add it to Paths; else the scene census alone guards.

## Go (Architect, 25 Dez)
Accepted all 5: (1) the figure + its StandingFlow hookup land here; 8i keeps only its demo and scene acceptance (I update the BOARD). (2) one data key `app/helpers.json › figure_size` (S/M/L, default the decided one) with its Editor row. (3) the seat travels with the target (WorldLayers.Seat delegate). (4) the demo is a 3D stage in Wall/Dev on the real camera. (5) tools/kit_lint.py (+ its tests) added to Paths for §21. Build.

## Build notes (worker)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset — the theme's off-prefix names move in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs — its off-prefix token list moves in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/LineRule.cs — shared theme names (--ts-danger, --ts-divider…) move in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Edge/EdgeIndicatorView.cs — its --ts-edge-* names move in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers/TsHelperArrow.cs — reads the shared gold and shine (--ts-wall-mark, --ts-shine) until U-THEME-RENAME names them
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers/TsHelperFigure.cs — reads the shared gold (--ts-wall-mark) until U-THEME-RENAME names it
Baseline: kept TileStories/Assets/Framework/Wall/Runtime/Panel/World/WallPanelView.cs — --ts-wall-panel-halo/-line move in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Wall/Runtime/Panel/World/WorldPiece.cs — --ts-touch-target is renamed in U-KIT-TOUCH-TOKEN
Baseline: kept TileStories/Assets/Framework/Wall/Runtime/Panel/World/ChosenPlaceGuide.cs — its Project( leaves with group.Spot in U-CL-GUIDE-WORLD
Baseline: kept TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryV12Page.cs — its demo icons go by function in U-ICONS-DEMO (only the pair demo left here); --ts-guide-star in U-THEME-RENAME
