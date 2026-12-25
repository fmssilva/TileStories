# U-WC2-8e · world-container · the wall plan (mini-map when pointing away)
Size: M
Stage: plan
Base: 06d9e90fb
Paths: TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMiniPlan.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers/*; TileStories/Assets/Framework/Services/Runtime/Settings/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Runtime/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/world-container/_world-container.md; proj_guides/domains/app-tab/kit.md; proj_guides/domains/settings/*; TestEvidence/rounds/U-WC2-8e/*
Model: Opus, medium

Goal: when the visitor points the phone away from a known wall for ≥ 1 s (phone not lowered), a small wall plan shows top right under the head: the wall to scale, its places (the open one lit), the visitor's dot at the real distance, the real camera view cone, a 1 m mark; it hides as soon as any wall is back, and never during a real loss (only the question then). The chevron keeps pointing at the piece's spot.
Replaces: any own mini-map drawing in the wall code: deleted; Find keeps its `MinimapView` unchanged.
Out: the Find mini-map; the loss flow (8d); helper looks except the beacon on the plan; StandingRule numbers.
Look: `domains/world-container/_world-container.md` §19 R8 (8e), «Helpers já no contentor» (minimap = the beacon on the kit mini-plan); mockups `design_review/wc2d_world.html` (minimap) and `TestEvidence/rounds/U-KIT-HELPERS/captures2/` (beacon).

## Pack
- Decisions in force: §19 R8 «Faz» (verbatim behaviour above); HELPERS 24 Dez: the minimap of «pointed away» uses the beacon (farol) over the kit mini-plan; 8d: never during Lost/Relocalising.
- Owners: `TsMiniPlan` option **Wall** (2 clients: 360 and wall; lines `--ts-media-plan-*`) · `WallViewRule` + «Away» (whole wall outside the free area ≥ 1 s, not Lowered) · `WorldLayer` shows/hides · geometry from `WallSession` + pose (faces from `WallFaces`) · beacon via `Helpers.Show`.
- Editor: 1.2.8 › Off the wall: «Wall plan after 1 s» · data `off_wall.plan_after_s 1` · settings `wall.minimap` (auto = this rule · always · off; first reader) through the settings registry · navigation n/a.
- Restrictions: kit only (an option on `TsMiniPlan`, no new part); tokens only; the plan never covers the search bar, the dock or the Guide; a U or curved wall draws its faces.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | demo «Away» in 4 looks + a U wall: plan top right, places, lit open place, dot, cone, 1 m mark, beacon | img: TestEvidence/rounds/U-WC2-8e/plan.jpg | looked at, matches the mockup | open |
| 2 | code | shows after 1 s away, hides as soon as the wall is back; never in Lost/Relocalising; not when lowered; the cone turns, the wall stays; Find unchanged | test: WallPlanSceneTests | green | open |
| 3 | editor | 1.2.8 › Off the wall: «Wall plan after 1 s» + ▶ Away | test: ComponentsEditorNodeTests | green | open |
| 4 | data | `off_wall.plan_after_s` read with default 1 | test: WallPlanSceneTests | green | open |
| 5 | settings | `wall.minimap` auto/always/off in the registry; off never shows | test: WallPlanSceneTests | green | open |
| 6 | navigation | n/a: a state of the world page | n/a: no path entry | — | open |
