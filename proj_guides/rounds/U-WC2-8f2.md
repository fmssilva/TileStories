# U-WC2-8f2 · world-container · several pieces = a picture wall (WorldArrangeRule redone), size in the world, frame switch per piece, placed pieces may be covered
Size: M
Stage: plan
Base: 06cb5ba9e
Paths: TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Media/Runtime/*; TileStories/Assets/Framework/Media/Editor/*; TileStories/Assets/Framework/Media/Tests/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Apps/*/Data/*; tools/kit_lint.baseline; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/world-container/_world-container.md; TestEvidence/rounds/U-WC2-8f2/*
Model: Opus, medium

Goal: when the visitor brings several pieces out of the dock, they are laid out like a gallery wall (one main piece + smaller ones, depth layers, light overlap), sized from the free space and the screen, never a grid of equals; each media item has its real size in the world and a frame switch the developer sets.
Replaces: today's `WorldArrangeRule` (max 3 floating, kept 100 % visible): rewritten in place. `WorldItem.DefaultWidthM` fixed → `MediaWorld.width_cm` (empty = 40 cm).
Out: the frame's look (glass rim + running light: U-WC2-7, study `TestEvidence/rounds/U-WC2-FRAME-STUDY/study.md` waits on the developer); «Lay it on the wall» (U-WC2-6); helpers' look; clients beyond the demo.
Look: `domains/world-container/_world-container.md` §20g (rows B, C), §20i and its 24 Dez note; state: pronto (behaviour), look later.

## Pack
- Decisions in force: §20g row B (picture wall: main piece stays; new ones enter from outside alternating sides; 2nd at 80 %, others 60 % of real size; min 3 cm on the long side; ceiling = real size, if it clashes the min wins and the pill asks to come closer; layers 10/15/20 cm; a 3 cm piece never > 30 % covered; no room: more overlap → smaller → the oldest (not the main) goes back and the new takes its place; max 10, phone portrait 3, landscape 3-4, tablet 10; only the active piece shows its bar; the rule receives the previous arrangement — today it moves pieces in 15 of 36 steps); row C (size = `MediaWorld.width_cm`, empty 40 cm, no migration, row «Size in the world»); §20i 24 Dez (frame per piece: data + row «Frame in the world», default on for photo/video, off for 3D; placed pieces may be covered like the others, ~10 % default up to the rule's max).
- Reference: `TestEvidence/rounds/U-WC2-STUDY5/refs/gallery_wall.png`, STUDY5 mockups in the same folder.
- In force: U-WORLD-LAYERS-1 (06cb5ba): every drawer through `WorldLayers.Seat`; depth cm through `WorldDepth`; census + guards stay green with no new exception lines.
- Owners: `WorldArrangeRule` (pure rule, input = free area in cm/px, orientation, pieces with real size + kind, previous arrangement); views only apply it. Editor: media item rows «Size in the world», «Frame in the world» (editor-rows skill; node from `EDITOR_INDEX.md`). Data: `items[id].world.width_cm`, `items[id].world.frame` ("" = by kind, "on", "off").
- 6 dimensions: design (demo prints), code (rule + views), Editor (2 rows), data (2 keys), settings (none new — say if `wall.*` touches it), navigation (n/a unless the ‹ order changes — say).
- Skills: unity-test-run, unity-playmode-fixture, visual-check, editor-rows.
- Plan first (M): today vs target with file:line, the rule's inputs/outputs, the tests (pure EditMode table for the rule: phone portrait/landscape, tablet, 1..10 pieces, the stability case «adding a piece moves the others at most N»), the print walk (one job per mode), risks; then wait for the go. The reviewer reads the code after the print walk is looked at, before the final test selection.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | `WorldArrangeRule` lays out 1..10 pieces per §20g B: main stays, 80/60 %, min 3 cm, ceiling real size, layers 10/15/20, small piece ≤ 30 % covered, caps per screen, oldest non-main goes back | test: WorldArrangeRuleTests | all cases green, incl. a planted case that breaks each limit and goes red | open |
| 2 | code | Stability: adding or removing a piece keeps the others where they were unless the rule has to move them; count of moved pieces reported | test: WorldArrangeRuleTests | moves ≤ the plan's number in the 36-step walk (today 15) | open |
| 3 | code | Placed pieces can be covered by floating ones within the same overlap rule; only the active piece shows its bar | test: <PlayMode fixture named in plan> | green | open |
| 4 | data | `items[id].world.width_cm` (empty = 40) and `items[id].world.frame` read by the piece; no migration | test: <EditMode fixture named in plan> | green | open |
| 5 | editor | Rows «Size in the world» and «Frame in the world» on the media item, with ▶ demo; EDITOR_INDEX and EditorIndex.json in step | run: python tools/round_check.py U-WC2-8f2 | editor check ok | open |
| 6 | design | Demo prints: phone portrait 1/2/3 pieces, landscape 4, tablet 6 and 10, 4 looks; gallery-wall feel, no grid of equals | img: TestEvidence/rounds/U-WC2-8f2/wall.jpg | looked at by Architect | open |
| 7 | code | Layers census and world guards stay green, no new baseline lines | test: WorldStackSceneTests | green | open |
| 8 | settings | none new | n/a: says why in plan | — | open |
| 9 | navigation | ‹ order unchanged | n/a: says why in plan | — | open |
