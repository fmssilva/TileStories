# U-WC2-8e · world-container · the wall plan (mini-map when pointing away)
Size: M
Stage: plan
Base: 06d9e90fb
Paths: TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss; proj_guides/domains/app-tab/valores.md; tools/token_lint.baseline; TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMiniPlan.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers/*; TileStories/Assets/Framework/Services/Runtime/Settings/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Runtime/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/world-container/_world-container.md; proj_guides/domains/app-tab/kit.md; proj_guides/domains/settings/*; TestEvidence/rounds/U-WC2-8e/*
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

## Plan (worker, 25 Dez)
Checks before planning: `ctx.py --round U-WC2-8e --verify` fresh · Unity MCP answers (console clean) · `compile.py Wall` 0 errors.
Read: context.md (L0, rules, L1 Wall + AppShell, kit card, app-tab rules, L2 Helpers/Settings/Panel-World/Tests, data app.world); `_world-container.md` §19 rules, R7 (8d done), R8, «Helpers já no contentor», §20 lines 509/517/518; mockups `design_review/wc2d/n1_away.jpg`, `n2_back`, `n3_lost`, `z2_final_away.jpg` and `U-KIT-HELPERS/captures2/plan_light.png` (option A, recommended: fixed plan, wall on top, beacon at the open place, gold dashes visitor → beacon, 1 m bar).
Owners missing from the pack: none. `--find` «mini map / wall plan / radar / pointed away»: no own wall mini-map drawing exists (hits are Find's `MinimapView` comments only) → «Replaces» deletes nothing.

### Today vs target
| # | Today (file:line) | Target |
|---|---|---|
| 1 | `TsMiniPlan.cs:9-119` one form (360): ring, north tick, cone, dot; `Beacon(at)` at a 0-1 point (l.42) | option **Form {Compass (today, default), Wall}**. Wall: the part brings its glass tile (TsSurface glass class, no own look), draws the wall as segments at the top, the places as small dots, the beacon on the lit one, gold dashes viewer → beacon, the viewer dot + cone, a 1 m bar + its caption (TsText caption, words given by the client). Input = a plain record `MiniPlanWall` (metres in plan: `Segments`, `Places`, `Lit`, `Viewer`, `Bearing`, `HalfFov`, `MetreWords`) in the same file. Pure static `TsMiniPlan.Fit(...)` (metres → px, wall on top, visitor always inside) beside `ConePolygon`. Compass clients (Media 360, `PanoramaPiece.cs:74`) unchanged |
| 2 | `WallViewRule.cs:13-56` no Away; `WallViewRecords.cs:11` `Look` never read | `WallViewRule.Plan(prev, in)`: `AwayS` grows while `WallInArea == false` and not Lowered and session Tracking; shown at `AwayS ≥ PlanAfterS` (auto), at once with any wall back; never in Lost/Relocalising (`IsLoss`), never on the flat wall; `always` = shown whenever the wall is known and not lost/lowered; `off` = never. `PlanAfterS = 1` |
| 3 | none | `WallPlanRule` (new pure, `Rules/World`): the plan from the faces (`WallFaceRule.RootFrames`, flat wall = one segment of the plane's width) + the camera's local position/yaw under the root + hfov (`StandingRule.Hfov`); `Seen(face quads in view space, area)`: near-plane clip, project, intersect the free area (whole wall out = false) |
| 4 | `WorldLayer.cs:171-183` LateUpdate ticks Look, OffWall, Standing… | new `WallPlanFlow` (plain class, no UI class; like `StandingFlow`), `WorldLayer.Plan`, ticked after `OffWall`: reads `OffWall.View`, `Lowered` (l.161), `FreeArea` (l.367), `Session.Faces`, places (`SpawnedMarkers`), lit = the open place (`OffWall` OnTheWall logic: active piece's group / page); creates one `TsMiniPlan(Wall)` in `WorldRoot()` (l.588; row «World's screen layer», which already names `wall.minimap`), top right of the free area under the head; its box joins `ScreenObstacles` (l.616) so the chevron never sits under it |
| 5 | `WorldData.cs:74-81` `WorldOffWall` fade/ask/found | + `plan_after_s` (Empty); `WorldClassResolver.cs:125-131` + `PlanAfterOf` (wall > app > 1) |
| 6 | `WorldRows.cs:421-447` Off the wall rows (app + wall), ▶ cycles Start · Lost · Continued · Found (`WorldStatesDemo.cs:613`) | + row «Wall plan after» (app 1.2.8 + wall 2.5, range 0.5-5 s); ▶ cycle gains **Away** (`OffWallStage.Away`: a piece laid, then `TurnAway` far enough that the whole wall leaves the area; again = back); «What happens» text + help gain the plan; `EditorIndex.json` (~8642-8710, ~14307) + `EDITOR_INDEX.md:753-757` |
| 7 | `WallRegistrations.cs:30` `wall.minimap` declared, reader «(later)» | reader = `WallPlanFlow`, read through `AppSettings` (first reader); `keys.md` by `settings_catalog.py` |
| 8 | `WorldStatesDemo.cs:79` `TurnAway` turns 0.75 hfov (wall may stay partly in) | `Away(session, shape)` uses a turn that leaves the whole wall out; works on `Shape` U (in memory) for the U print |

### 6 dimensions
- design · feito aqui: kit `TsMiniPlan` option Wall (2 clients: 360 and wall, §19 rule ok) + beacon `Helpers.Show(Beacon)` (exists); lines `--ts-media-plan-*`, gold dashes from the helpers' gold token; one new size token `--ts-media-plan-wall-size` (valores.md, 4 looks; Q3); `kit_catalog.py` regenerates kit.md (options: Form).
- code · feito aqui: `WallViewRule.Plan` + `WallPlanRule` (pure, EditMode) → `WallPlanFlow` ← `WorldLayer`. No client changes (Find's `MinimapView` untouched).
- Editor · feito aqui: 1.2.8 › Off the wall › Wall plan after (+ 2.5 wall row) · ▶ Away (skill `editor-rows`).
- data · feito aqui: `app/world.json › off_wall.plan_after_s` (default 1 from code; wall's world.json overrides).
- settings · feito aqui: `wall.minimap` auto · always · off, first reader.
- navigation · n/a: a state of the world page, no path entry. Flat wall: n/a (no plan, §19 rule), 1 print proves nothing shows.

### Demo + prints
- `WorldStatesDemo` Off the wall ▶ «Away» on LivingRoom (Mock yaws away) and on the U shape.
- `TestEvidence/rounds/U-WC2-8e/plan.jpg`: mockup n1 | Unity Away × 4 looks · U wall · back (n2: none) · Lost (n3: none, question only) · flat wall (none). First sheet within 45 min of the first build step.

### Tests (only these)
- EditMode: `WallViewRuleTests` (+ Away: 0.9 s no, 1 s yes, any wall back hides at once, Lost/Relocalising never, Lowered never, off/always), `WallPlanRuleTests` (new: flat + U segments, cone turns with yaw while the wall stays, `Seen` near clip and partial wall), `MiniPlanViewTests` (+ `Fit`, 1 m bar length), `ComponentsEditorNodeTests` (+ row and ▶ Away), `OffWallEditorTests` (cycle gains Away).
- PlayMode: `WallPlanSceneTests` (new, LivingRoom + Mock; skill `unity-playmode-fixture`): rows 2, 4, 5 of the acceptance (shows/hides, Lost, lowered, cone turns, Find unchanged = Find's `MinimapView` still drawn as before, `plan_after_s` default 1 and override 2, `off` never, `always`), prints Explicit.
- Guards in round_check: kit_lint, token_lint, theme_values, kit_catalog --check, settings_lint.

### Risks
- Chevron and plan both near the top right when the wall is to the right: the plan's box joins `ScreenObstacles`; a print checks it.
- The system notices' dock (under the search) is not a world row, so a notice could sit over the plan. The developer said the system notices are getting one owner that stacks them (another round): here I only keep the plan under the band's top; I do not move the dock.
- Mock turn: `TurnShare 0.75` may leave a wide wall half in view → Away needs its own turn; the U wall needs more.
- The wall's screen footprint behind the camera: near-plane clip in `WallPlanRule` (tested), never `WorldToScreenPoint` of points behind.
- Cone/bearing sign (plan x right = root's +x, wall on top): pinned by a rule test before any print.

### Questions (recommendation taken until answered)
1. `wall.minimap = always`: **rec.** shown whenever the wall is known and tracking, also on the wall; still never in Lost/Relocalising, lowered or on the flat wall.
2. Gold dashes visitor → beacon (HELPERS option A print, not in R8's words): **rec.** yes (gold = way to a place, AT-217).
3. Plan size: **rec.** new token `--ts-media-plan-wall-size` (≈ 120 pt, the mockup's third of the width); the 360's 64 px stays.
4. ▶ Away: **rec.** the 5th state of the existing Off the wall ▶, not a second ▶.
5. The «1 m» caption: **rec.** a Wall word (`plan_metre`, «1 m») passed by the flow; the kit part draws it with TsText caption (no unit formatter exists in Services).

## Go (Architect, 25 Dez)
Accepted all 5: (1) `always` = whenever the wall is known, also when looking at it; never in Lost, lowered or on the flat wall. (2) gold dashes visitor → beacon: yes. (3) token `--ts-media-plan-wall-size` ≈ 120 pt; the 360 plan keeps 64 px. (4) Away = 5th state of the Off the wall ▶. (5) Wall word `plan_metre` passed by the flow. Use a wider Mock turn so Away is real. The plan must clear the system dock under the search (print check). Reviewer before the final selection run. Build.
