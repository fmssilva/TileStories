# U-WC2-8g · world container · handling a piece (core)
Size: L
Stage: plan
Base: f3c432d
Paths: TileStories/Assets/Framework/Wall/Runtime/Panel/World/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcons.cs (only if a function is missing); TileStories/Assets/Framework/PoiEditor/* (1.2.8 Handling rows); app/world.json; Dev demo (WorldStatesDemo, DevCameraInput)
Model: Opus + medium

Goal: the visitor can move, scale, tilt and twist a piece placed in the world, with magnets near the automatic pose, controls around the piece (✕, scale, Repor) and Repor / double tap back to automatic; the same on the flat wall (offline photo).
Replaces: WorldPiece centre-on-plane → a Pose (position, rotation, scale): migrated.
Out: no client page code (WorldOwnerGuardTests, kit_lint §14 stay green); no camera zoom; no new kit part (TsIconButton glass s, TsHalo Edged exist); look details go to U-WC2-7.
Look: `domains/world-container/_world-container.md` §19 R2 (the whole row is the spec), §19 shared rules, §3 touch table, §20e controls/magnets/Repor, §19c Q2-Q5 (follow the recommendation); mockups `proj_guides/_4.2_TileStories_Lab/design_review/wc2d_world.html` (manipulation part). State: pronto.

## Pack
- Decisions in force: §19 R2 row (gestures, magnets 10 cm/10°/3°/10 %, controls ✕ top-left + scale + Repor top-right column, hide after ~2 s, ✕ flies to the dock 300 ms, double tap = Repor); §19c rec.: Repor only + a 4 s «Reset · Undo» toast; rotate by gestures only; pinch 0.25-4× on a piece; flat wall: tilt and depth off.
- Mockups (open all): `wc2d_world.html` manipulation sections; prints of U-WC2-8b `TestEvidence/rounds/U-WC2-8b/edge.jpg` for the current look.
- Owners: code `PieceTransformRule` (pure), `PieceGestures`, `PieceControlsView`, `PlacingAids.Handle` mask, `WorldLayer.Hold` · Editor 1.2.8 › Handling · data `app/world.json › handling {…}` · settings `motion.reduce`, `sound.vibration` (read only, no new key).
- Restrictions: icons by function only (`TsIcons.Scale`, `Reset`, `Close`); taps/haptics through `TsTap`/`UiCueService`; motion through the motion door; prints only via the round's print-walk test (no manage_camera screenshots, no Window/ menus); Unity open → never git stash or checkout.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Handling state: controls around the piece, held halo, Repor shown after a change; Front / 45° / Between × 4 looks + flat wall | img: TestEvidence/rounds/U-WC2-8g/handling.jpg | controls on the piece, inside the camera free area, under screen UI | open |
| 2 | code | each real gesture changes only its axis within limits; magnets and re-snap on both sides of each threshold; Repor and double tap return exact; controls show on tap, hide at 2 s; ✕ → dock and the thumbnail puts it back | test: PieceTransformRuleTests, PieceHandlingSceneTests | green | open |
| 3 | editor | 1.2.8 › Handling: Size range · Turn speed · Tilt at most · Magnets · Controls hide after · ▶ opens the Handling demo | test: <editor row test> | rows write app/world.json | open |
| 4 | data | `app/world.json › handling` with the defaults above; the visitor's pose is session only | test: <data round-trip test> | defaults load, empty = app default | open |
| 5 | settings | motion.reduce = no inertia; sound.vibration gates the magnet tick | test: <in #2 fixture> | green | open |
| 6 | navigation | ‹ closes open controls first, then returns pieces (ReturnLaid); ✕ keeps the page and path row | test: <in #2 fixture> | green | open |
