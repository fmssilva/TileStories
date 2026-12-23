# U-WC2-8h · world container · move on 3 axes, depth, ghost
Size: M
Stage: plan
Base: 22b97a4
Paths: TileStories/Assets/Framework/Wall/Runtime/Panel/World/*; TileStories/Assets/Framework/Wall/Runtime/Rules/World/*; TileStories/Assets/Framework/Wall/Runtime/Data/WorldData.cs; TileStories/Assets/Framework/Wall/Runtime/Words/Wall.words.json; TileStories/Assets/Framework/Wall/Editor/WorldRows.cs; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Wall/Runtime/Shaders/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss; TileStories/Assets/Apps/*/Data/app/world.json
Model: Opus + medium

Goal: the visitor taps «move» on a handled piece and drags one of 3 translucent 3D arrow pairs to move it on that axis only (z = toward the visitor / into the wall); in front of the wall a soft shadow grows with depth; the part behind the wall shows as a ghost; from between piece and wall the back face shows.
Replaces: nothing (adds to U-WC2-8g's PiecePose / PieceControlsView).
Out: no client page code (WorldOwnerGuard, kit_lint §14); no new kit part; look values (gizmo alpha, ghost alpha) are placeholders for U-WC2-7; flat wall: move shows x/y only.
Look: `domains/world-container/_world-container.md` §19 R3 (the whole row is the spec) + shared rules + §20e; mockups `proj_guides/_4.2_TileStories_Lab/design_review/wc2d_world.html` m2, m7-m10; current look `TestEvidence/rounds/U-WC2-8g/handling.jpg`. State: pronto.

## Pack
- Decisions in force: §19 R3 row: move button in the right column between size and Reset; arrows x red / y green / z blue (`--ts-danger` / `--ts-positive` / `--ts-accent`); tap outside or ~6 s idle closes; depth −0.5…+2 m, never < 0.3 m from the camera; shadow in front grows with depth; ghost ~45 %, dashed edge, clipped at the wall plane; back face mirrored and faded; ‹ closes the gizmo first. §19c rec: flat wall tilt and depth off.
- Owners: code `PieceGizmoView` (container part), `PieceTransformRule` + axis/depth, `PictureQuadContent` two faces + wall-plane clip · Editor 1.2.8 › Handling + Depth range · data `app/world.json › handling {depth_min_m -0.5, depth_max_m 2, near_m 0.3, gizmo_hide_s 6}` · settings `motion.reduce` (read only) · icon function `TsIcons.Move` (exists from U-ICONS-1).
- Restrictions: icons by function; taps/haptics through TsTap/UiCueService; motion door; first-finger ownership from U-WC2-8g (gizmo arrows = the piece's controls); new cmp tokens only `--ts-cmp-gizmo-alpha`, `--ts-cmp-piece-ghost`; prints only via the print-walk test; Unity open → never git stash or checkout; note the frame cost of the clip shader (Editor profiler is fine; device later).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | gizmo open on a handled piece; ghost behind the wall; back face from between; shadow in front; 4 looks + flat wall (x/y only) | img: TestEvidence/rounds/U-WC2-8h/move.jpg | readable piece, arrows on it, inside the free area | open |
| 2 | code | each arrow moves only its axis; depth and near-camera limits on both sides; ghost only on the back part; back face seen from between; tap outside / 6 s closes | test: PieceTransformRuleTests, PieceHandlingSceneTests | green | open |
| 3 | editor | 1.2.8 › Handling › Depth range (+ gizmo hide) writes app/world.json; ▶ opens the demo | test: HandlingEditorTests | green | open |
| 4 | data | handling depth keys with defaults; empty = app default | test: WorldHandlingDataTests | green | open |
| 5 | settings | motion.reduce: no arrow pulse or eased close | test: PieceHandlingSceneTests | green | open |
| 6 | navigation | ‹ closes the gizmo first, then the controls, then returns pieces | test: PieceHandlingSceneTests | green | open |
