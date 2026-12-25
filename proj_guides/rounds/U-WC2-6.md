# U-WC2-6 · world-container · the item's spot on the wall in the Editor (3 points, Place it, Best seen from)
Size: M
Stage: plan
Base: 12fd96271
Paths: TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Media/Runtime/*; TileStories/Assets/Framework/Media/Editor/*; TileStories/Assets/Framework/Media/Tests/*; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/world-container/_world-container.md; proj_guides/domains/media/_media.md; TestEvidence/rounds/U-WC2-6/*
Model: Opus, medium

Goal: the developer puts an item (image or 3D model) in its exact spot on the wall in the Editor with zero typing: «Place it» (default) drags/scales/rotates the item over the wall photo and writes the match itself; «Match 3 points» (fine mode) taps a point on the item then the same point on the wall, 3×. «Best seen from» (Auto ≈ x m greyed, or own value) + «Stand here» moves the Editor camera there. The app then snaps the piece by those 3 pairs.
Replaces: the w: box as the only spot source (it stays the fallback when no points); the 3.1.3 «show spot» Undo that did not record: fixed.
Out: the arrange/keep/stack rules; helper looks; the runtime snap aids (only the spot source changes); See through (U-WC2-6b).
Look: `domains/world-container/_world-container.md` §19 R9 (U-WC2-6), «O item no seu sítio: 3 pontos (22 Dez)», «Distância ideal por peça (22 Dez)»; skill `editor-rows`.

## Pack
- Decisions in force: R9 «Faz» verbatim; 3 points (22 Dez) replace 4 corners, same for image and 3D; a 4th pair only shows the error in cm; no points = the real w: box; best distance auto from the screen fraction (U-WC2-5), developer may override; WORLD-FACES (25 Dez): the ▶ of a U wall in the Editor lands here — each place's spot sits on its own face.
- Owners: `WorldMatchRule` (Wall/Runtime/Rules/World, pure: 3 pairs ↔ position/rotation/scale both ways) · `PlaceWorldGroup.Spot` reads w: and match · Editor 5.1 › record › In the world (Its place on the wall, Best seen from, ▶), 0.5 Handles (media corners, model anchor, standing spots), 9 warnings (Snap without a spot; ideal spot outside safe spots) · data `MediaWorld.match[3] {item, wall}`, `MediaModel.match[3]`; empty = the w: box.
- Restrictions: `editor-rows` skill rules (edit in place, modes not per-field clicks, one real test per button, words on their element); one drag = one Undo; faces from `WallFaces` (a U wall works); settings n/a; navigation n/a.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Editor prints: Place it over the wall photo, Match 3 points mid-way, Best seen from + Stand here, a U wall ▶, the 9 warnings | img: TestEvidence/rounds/U-WC2-6/editor.jpg | looked at | open |
| 2 | code | 3 pairs reproduce the transform both ways (image + model); 4th pair shows the error in cm; no points = the real w: box; a U wall place uses its face | test: WorldMatchRuleTests | green | open |
| 3 | editor | one real click per row type; a drag = one Undo; «Stand here» moves the Editor camera; ▶ opens Placing with the item in its marked spot | test: WorldSpotEditorTests | green | open |
| 4 | data | match[3] round-trips in MediaWorld and MediaModel; empty stays empty | test: WorldMatchRuleTests | green | open |
| 5 | settings | n/a: developer-only | n/a: Editor only | — | open |
| 6 | navigation | n/a: Editor only | n/a: no path entry | — | open |

## Plan (worker, 25 Dez; waiting for «## Go»)
Read: worker packet; `ctx.py --round U-WC2-6 --verify` fresh; context.md (L0, rules, L1 Wall/Media/PoiEditor, kit card, app-tab rules, L2 World/Tests); `_world-container.md` §13 (3 pontos), §14 (distância ideal), §17, §19 R9, §20d/§20g C («Lay it on the wall» → this round), §20i U-WORLD-FACES; `U-WC2-STUDY3/study.md` §7 (Place it from the picture's TL/TR/BL corners; 3D = the model's base box); skill `editor-rows`. Index nodes read: 0.5, 1.2.8, 3.1.3, 5.1 (rows in-the-world, its-place, best-seen-from, size/frame-in-the-world), 9.6. No mockup print: Editor-only (design n/a, R9). Owner missing from the pack: `WallPrintsBackdrop` (Wall/Dev, the only wall photo laid on wall coordinates in the Editor) and `WallShapeRule.Box` (a place's region box) — both inside Paths.
**Media folder:** the Paths are right. `MediaWorld`/`MediaModel` live in `Framework/Media/Runtime/Data/MediaKinds.cs` (TileStories.Data by .asmref), the record in `Media/Runtime/Data/MediaRecords.cs`; the 5.1 In the world rows are drawn from `Framework/Wall/Editor/` (WorldRows, StandingRows, PieceRows), also in Paths. No file outside Paths.

### Today vs target
| # | What | Today (file:line) | Target |
|---|---|---|---|
| 1 | Spot source | `PlaceWorldGroup.Spot` (Wall/Runtime/Panel/World/PlaceWorldGroup.cs:221) = the marker's symbol centre + the item's own size (40 cm default) on the marker's face; `Lay` :211-213 | `Spot(placeId, item)`: ≥ 3 pairs in `match` → the item's 4 corners through `WorldMatchRule` on the face of the pairs' x (`WallFaces.At`); no pairs → the **real w: box** = the place's region box (`WallShapeRule.Box` over its knots, wall units → m by `WallUnits`), the item fitted inside it at its aspect (contain, centred); a place with no regions (LivingRoom) keeps today's marker centre + size |
| 2 | Match rule | none found (`ctx.py --find` «3 points», «match pairs»; grep `match`, `Umeyama`, `Similarity`) | new pure `Wall/Runtime/Rules/World/WorldMatchRule.cs`: `Solve(pairs)` → `WorldMatch {Position, Rotation, Scale}` (least squares, Horn's quaternion; the first 3 pairs solve, a 4th only measures `ErrorCm`); `Pairs(match pose, item corners)` = the other way (pose → 3 pairs TL/TR/BL); `Corners(match, aspect)` for a picture; image item points = picture [u, v] (0..1 from top-left, v scaled by aspect), model item points = model-local metres (its base box) |
| 3 | Data | `MediaWorld` (Media/Runtime/Data/MediaKinds.cs:75) has verb, w, depth, path, stand_m, width_cm, frame; `MediaModel` :141 has no match | + `MediaMatch {float[] item; float[] wall}` and `MediaWorld.match` (List, 0, 3 or 4); wall = the place's data frame in metres (as `POIData.position`, x = developed x, so a U wall works); empty = the box. See Q1 on `MediaModel.match` |
| 4 | Snapped pose turn | `WorldPiece` reads the spot's centre + size (WorldPiece.cs:387-397), the quad is axis-aligned today | a turned spot quad: the snapped pose takes the quad's in-plane turn too (only the spot source changes; the aids are untouched) |
| 5 | 5.1 › Its place on the wall | `WorldRows.DrawItsPlace` (Wall/Editor/WorldRows.cs:377) = a place popup only | same row: the place popup + a two-option mode «Place it» (default) · «Match 3 points», a state line in grey («The place's box» / «Placed · 3 points» / «4th point off by 1.2 cm»), «Back to the place's box» (clears match, one Undo). New `Wall/Editor/WorldSpotRows.cs` + `WorldSpotScene.cs` (the Scene view part) so WorldRows (985 lines) does not grow |
| 6 | Place it (Scene) | 0.5 Handles row exists in the index only for other things; `POIEditorToolWindow.HandleSceneGui` (PoiEditor/Editor/POIEditorToolWindow.cs:74) edits markers only | on «Place it» the Scene view frames the place; the picture at 50 % on a hidden-don't-save quad over the wall (Panorama: `WallPrintsBackdrop`'s face print under it; LivingRoom: the room), move / scale / turn handles in the wall's plane (face-aware); a model = its prefab instance, hidden-don't-save, base box handles. MouseUp writes `match` once through the window's popup-edit scope → **one drag = one Undo**. A Float record: the same handles write `width_cm` only («Lay it on the wall», §20g C) |
| 7 | Match 3 points (Scene) | none | click a point on the item, then the same point on the wall (ray on the backdrop/room collider, else the face plane), ×3; numbered discs on both; a 4th pair optional (error in cm); each completed pair = one Undo; Esc leaves the mode |
| 8 | Best seen from + Stand here | exists: `StandingRows.DrawBest` (Wall/Editor/StandingRows.cs:208), `Stand` :226 uses the root's normal and the marker position | Auto reads the spot's real size (match or box), not 40 cm; Stand here faces the spot's own face (`WallFaces`, U wall) and its centre |
| 9 | ▶ | `PieceRows.Lay` (Wall/Editor/PieceRows.cs:69) lays the record always floating (`WorldStatesDemo.Record` forces Float, WorldStatesDemo.cs:804); Size and Frame each have their own ▶ | one ▶ on the record's In the world row: Fit → Placing with the item in its marked spot (Record keeps the verb + w + match); Float → floating as today; the Size and Frame ▶ go (editor-rows: one ▶ per element). See Q3 |
| 10 | U wall ▶ | `WorldStatesDemo.Shape` (WorldStatesDemo.cs:880) makes a U only in memory | the ▶ on a U-shaped demo wall lands the piece on its place's face (test + print) |
| 11 | Tab 9 warnings | none for world | `[PublishCheck]` on `library.all-media.its-place`: «<record>: fits a place but has none (it floats)»; on `library.all-media.best-seen-from`: «<record>: best seen from 5.8 m, outside every safe spot (nearest: 2. By the bench)» (StandingRule.Best); index rows get `check {group: publish.data-checks, severity: warn}`; names, never ids |
| 12 | 3.1.3 show spot Undo | `DrawShowSpot` (StandingRows.cs:172); the test (StandingEditorTests.cs:168-170) never asserts its Undo | first a failing real-click assertion, then the fix at its cause (suspect: the toggle's MouseUp held as a `drag:` gesture by `ActiveEditGesture`, ConfigHistory.cs:170, merging into the previous step) |

### 6 dimensions
- design: n/a (Editor only; the Scene quad is a dev overlay, no kit part, no token). Row look by the window's kit (`EditorRowDrawers`, `POIEditorToolWindow` fields).
- code: feito aqui — `WorldMatchRule` (Wall/Runtime/Rules/World), `PlaceWorldGroup.Spot`, `WorldPiece` turn, `WorldStatesDemo.Record` (Wall/Dev).
- Editor: feito aqui — 5.1 › Its place on the wall (modes, state, reset), Best seen from, one ▶; 0.5 › Handles (help text names the item's corners, a model's anchor, the standing spots, as R9); 9.6 two lines; index + Lab `EDITOR_INDEX.md` help texts.
- data: feito aqui — `MediaWorld.match`; round trip; empty stays empty (no migration).
- settings: n/a — developer only. navigation: n/a — no path entry.

### Steps
1. `WorldMatchRule` + `WorldMatchRuleTests` (EditMode): picture and model poses → pairs → Solve = same pose (1e-4); a 4th pair 1 cm off → ErrorCm ≈ 1; collinear pairs → null (stays the box); data round trip.
2. `MediaMatch` + `MediaWorld.match`; `PlaceWorldGroup.Spot` (match / real box / today); snapped turn; U wall face. compile.py + kit_lint/token_lint/theme_values.
3. Editor rows (WorldSpotRows), Scene part (WorldSpotScene, hooked from `HandleSceneGui`), Best seen from / Stand here, one ▶, checks, index + Lab index, show-spot Undo.
4. Prints, then «ready for review», then the final run.

### Demo + prints (`TestEvidence/rounds/U-WC2-6/editor.jpg`, dark skin, default width + 620 pt)
a. 5.1 record, Its place on the wall in «Place it» + the Scene view (picture at 50 % over the Panorama face print, handles); b. «Match 3 points» after 2 pairs (discs on item and wall); c. 4 pairs with «4th point off by x cm»; d. Best seen from (Auto grey) + Stand here's Scene camera; e. the ▶ on the Game view: Placing with the piece at its marked spot, flat and on the U demo wall; f. 9.6 with the two warnings. Window by `PoiEditorWindowHost` GrabPixels; the Scene view by rendering its camera to a texture (no focus, no window to the front).

### Tests (only these)
- `WorldMatchRuleTests` (EditMode, new, Wall/Tests/EditMode): rows 2 and 4.
- `WorldSpotEditorTests` (EditMode, new): real click per row type (place popup, each mode, reset, Stand here, ▶), a Scene drag = one Undo (SendEvent MouseDown/Drag×n/Up on a SceneView), Stand here moves the Scene camera (StandHereForTest), ▶ calls Record with the verb/w/match; warnings by name; show-spot one Undo.
- `WorldSpotSceneTests` (PlayMode, new, Panorama): a match lays the snapped piece's corners on the expected wall points (< 1 cm), no match = the region box, U wall = its face.
- Re-run: `StandingEditorTests`, `ComponentsEditorNodeTests`, `EditorRowBindingTests`, `WorldStackSceneTests`, `RulePurityTests`, `WorldDepthGuardTests` (spot code touches world placement).

### Risks
- Scene-view clicks in tests (SendEvent to a SceneView) without focus: if flaky, drive `WorldSpotScene` through its own event entry (same code path), real click kept for the window rows.
- Panorama faces are 240 cm wide over a 24 m wall: framing per face, not the whole wall.
- The real w: box changes today's snap size on Panorama (pieces become the region's size, often bigger/smaller than 40 cm): existing PlayMode tests that assume 40 cm may move — checked in the re-run list, fixed in the test only if the box is right.
- A model in Edit mode: loading its prefab via `MediaAssetFor(Model)`; no runtime 3D client yet (U-MD-3D-WORLD), so the model's match is proven in EditMode + Editor only.
- `WorldPiece.cs` is large and its header long; touched → cleaned whole (header ≤ 3 lines rule applies to changed .cs).

### Questions (recommendation taken until answered)
1. `MediaModel.match` as well as `MediaWorld.match`? **Rec.: one field, `MediaWorld.match`, for pictures and models** (a model record already has `world`; two fields = two truths). Acceptance row 4 then reads «round-trips in MediaWorld for a picture and a model».
2. «Match 3 points» where? §17 says item left / wall photo right in the window; R9 (newer) puts Place it in the Scene view. **Rec.: both modes in the Scene view** (the only surface where a 3D model and a 3D room wall can be clicked; a 2D wall photo exists only for Panorama). Newer wins: R9 over §17.
3. One ▶ per element: **Rec.: the ▶ moves to the In the world row** (lays as its verb says) and the Size/Frame per-row ▶ go (editor-rows rule).
4. «Lay it on the wall» for a Float record (§20g C points here): **Rec.: yes, the same Place it handles write only `width_cm`** (no position stored).
5. Solve: **Rec.: least squares on the first 3 pairs, the 4th measures only** (3 pairs over-determine a similarity; a frame-from-triangle method would hide the misfit).

## Go (Architect, 25 Dez)
Accepted all 5: (1) one field `MediaWorld.match` for pictures and models; row 4 = round-trips in MediaWorld for a picture and a model. (2) both modes in the Scene view (R9 is newer than §17). (3) one ▶ on the In the world row; the separate ▶ on Size and Frame go. (4) «Place it» also lays a floating record, writing only `width_cm`. (5) least squares on 3 pairs, the 4th only measures. Owners `WallPrintsBackdrop` and `WallShapeRule.Box` in. Update the existing PlayMode tests that assumed 40 cm to the real w: box, and say which. Reviewer before the final selection run. Build.
