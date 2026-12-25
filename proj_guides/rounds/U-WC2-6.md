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
