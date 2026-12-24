# U-KIT-HELPERS-1 · app-tab · the Helpers owner, its demo page and the edge helpers of the world container
Size: L
Stage: build
Base: 7f896ad88
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Runtime/Rules/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/Design/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/AppShell/Runtime/AppShellRegistrations.cs; TileStories/Assets/Framework/AppShell/Runtime/AppDesignHost.cs; TileStories/Assets/Framework/AppShell/Tests/PlayMode/ChosenPlaceGuideSceneTests.cs; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/EditorRowDrawersTests.cs; TileStories/Assets/Apps/*/Data/app/*; tools/notes/Services.tsv; tools/kit_catalog.py; proj_guides/_4.2_TileStories_Lab/EDITOR_INDEX.md; tools/kit_lint.py; tools/kit_lint.baseline; proj_guides/domains/app-tab/*; proj_guides/domains/world-container/_world-container.md; proj_guides/rounds/U-KIT-HELPERS-1.md; TestEvidence/rounds/U-KIT-HELPERS-1/*
Model: Opus, medium

Goal: one kit owner `Helpers.Show(kind, target, owner)` draws every helper (screen and world layers); the world container's edge helpers (chevron run + edge rim, minimap beacon) and its placing aids ask it instead of drawing their own. Premium and Playful share the shapes; only material and easing differ.
Replaces: U-WC2-8b2 (absorbed). The helpers' skin leaves U-WC2-7.
Out: H3/H4/H6 world arrows and the 3D figure (U-KIT-HELPERS-2, before 8i); celebrations (HELPERS-3); Compose/Games helpers (HELPERS-5/6); the world-layers door (U-WORLD-LAYERS-1, next round: seat new world helpers in the current `WorldStackRule` bands now, one line each, and list them for LAYERS-1).
Look: `TestEvidence/rounds/U-KIT-HELPERS/helpers.html` + `helpers2.html` (the decided options) and the developer's picks in `proj_guides/domains/app-tab/_app-tab.md` row U-KIT-HELPERS (24 Dez).

## Pack
- Studies: `TestEvidence/rounds/U-KIT-HELPERS/study.md` §7 row HELPERS-1 (scope), `study2.md` (H1 run length = one Editor value, default short; H2 rim; minimap beacon in `TsMiniPlan`), refs in `refs/`.
- His picks that bind this round: H1 light run also in Playful, shorter, run length an Editor value (default short so the piece can sit at the screen edge); the gold edge glow is an ellipse centred under the chevron (≈2 cm toward the target, ≈6 cm wide), chevron + glow + phone button move as one block, never clipped, fading under dock/search/nav (screen UI always on top, `_world-container.md` §20e/§20g); the minimap «pointed off the wall» uses the beacon (H5) over the kit's mini-plan; H13 highlight = the kit frame `TsShowFrame`, no world dimming; Reduce motion honoured through the one motion gate.
- Owners today to make ask the owner: `EdgeIndicatorView`, `PlacingAidsView`, `StandingFlow`, `ChosenPlaceGuide` (find their file:line).
- Guard: kit_lint rule (study §17 number may differ) — a helper drawn outside `Helpers`; baseline only shrinks.
- 6 dimensions: design (demo page «Helpers», 4 looks, 2 walls, Reduce motion), code (owner + `HelperKind` + `HelperLookRule`), Editor (1.2.5 group, run length row), data (`app/helpers.json`), settings (none new; Reduce motion via the gate), navigation (n/a — say why).
- Skills: page-build, visual-check, unity-test-run, unity-playmode-fixture, editor-rows.
- Cost: check `Painter2D` gradient strokes in Unity 6.3 (may need a gradient texture); frame cost on a mid phone.
- Plan first (L): today vs target with file:line, the demo page states, the tests and print walk (one job per mode), risks; then wait for the go.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | demo page «Helpers» in 4 looks × 2 walls: chevron run + ellipse glow at each screen edge and a corner, with dock open, phone + person pair, run length 1/2/3/5, minimap beacon, Calm and Reduce motion still frames | img: TestEvidence/rounds/U-KIT-HELPERS-1/helpers.jpg | his picks hold | open: missing TestEvidence/rounds/U-KIT-HELPERS-1/helpers.jpg |
| 2 | code | every container edge helper drawn through `Helpers.Show`; PlacingAidsView/StandingFlow/ChosenPlaceGuide/WallPanelView/WorldPiece ask it; no pulse timing left in a client | test: HelpersOwnerTests, HelpersCensusSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-1 |
| 3 | editor | 1.2.5 Helpers group: run length row (1-5, default 2), edge light row, ▶ demo; real clicks write `app/helpers.json` | test: ComponentsEditorNodeTests, EditorRowDrawersTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-1 |
| 4 | data | `app/helpers.json` loads; no file / empty = defaults; out of range clamps | test: HelpersDataTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-1 |
| 5 | settings | Full = run, Calm = one run then still, Reduced = still, all through `UiMotion.Of` | test: HelpersMotionTests, MotionGateGuardTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-1 |
| 6 | navigation | helpers never enter the path | n/a: helpers are never pages; no path line, no Back, no Capture/Restore | n/a | done |
| 7 | world | the container's edge helpers keep their behaviour (true angle, camera-area edge, one block, pair, Azu/bar avoided); only the decided change (§20f: glow unclipped, pulsing with the chevron) | test: WorldPlacingSceneTests, StandingSceneTests, PieceHandlingQaTests, WallPanelSceneTests, WallEdgeGuideRuleTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-1 |
| 8 | code | guard: a helper part built outside `Helpers` is red; baseline only shrinks | run: python tools/kit_lint.py | green | done |

## Plan (worker, 24 Dez; waiting for the go)

Read: this round file, `__AI_worker.md`, `context.md` (generated here: it was missing, `ctx.py --round` then `--verify` = fresh), L1 Wall + TestKit + the kit card, L2 Ui / Rules / Editor-Design / Themes, `study.md` (all), `study2.md` (all), `_app-tab.md` row U-KIT-HELPERS, `_world-container.md` §19 R8 + §20-§20i, kit.md head + «Kit helpers». Prints opened: `captures2/h1_light.png`, `rec_4looks.png`, `rec_reduced.png`, `plan_light.png`, `captures/h2_edge.jpg`. Searched: `ctx --find` not needed past grep on `EdgeIndicatorView`, `TsComet`, `TsShowFrame`, `EdgeGuideRule.(Chevron|Glow|Plate)Alpha`, `app/icons.json`, `strokeGradient`, `MiniPlan`. Unity not used (another round owns it).

### 1. Today vs target (file:line)
| # | Today | Target |
|---|---|---|
| T1 | No owner. Each client builds its kit part and runs its own pulse: `WorldPiece.cs:422-427` (UiMotion + `EdgeGuideRule.ChevronAlpha/GlowAlpha(Squeeze, now)`), `ChosenPlaceGuide.cs:92-95` (same), `WallPanelView.cs:582-585` (same, no motion gate at all) | `Services/Runtime/Ui/Components/Helpers/Helpers.cs` (new, kit): `HelperHandle Helpers.Show(HelperKind kind, HelperTarget target, object owner)`; handle `Move(target)` per frame, `Hide()`, `Dispose()`, `View`; the handle runs its own time and asks `UiMotion.Of(view, MotionRule.Cue)`; `Helpers.Live` = (kind, owner) census for tests. Clients pass geometry + presence only |
| T2 | Pulse = `EdgeGuideRule.Blink` 1.2 s cosine, glow fixed on Premium glass (`EdgeGuideRule.cs:162-171`, AT-39) | `HelperLookRule` (pure, `Services/Runtime/Rules/Helpers/`, new): run alphas per chevron over `--ts-duration-pulse` 1.8 s with `--ts-duration-helper-step` .18 s; glow breathes with the run in both looks (§20f); Calm = one run then the still form; Reduced = still (`--ts-cmp-helper-still`); Premium/Playful differ in easing only. `EdgeGuideRule` keeps the stages and `PlateAlpha` (presence); `Blink/ChevronAlpha/GlowAlpha` go (their tests move to `HelperLookRule`) |
| T3 | One chevron in a disc plate + phone disc (`EdgeIndicatorView.cs:33-37, 97-112, 322-344`) | Run form: N chevrons (N = run length, default 2) without plate, bold, gold, on the same line as the phone disc (CTA gold disc, no black base, §20b/§20c), plus a short streak (`Painter2D.strokeGradient`, exists in 6.3: `set_strokeGradient` in UIElementsModule.dll; already used in `DevTools/Spikes/LiveCostSpike.cs:347`, so no gradient texture). Per frame only opacities change; the streak repaints on geometry change only |
| T4 | Ellipse clipped to the free area (`EdgeIndicatorView.cs:39-40, 64-70, 239-252`; asserted in `WorldPlacingSceneTests.cs:232-234`) | Ellipse unclipped (§20f), centred on the chevron, ≈2 cm toward × ≈6 cm across (today's `--ts-cmp-edge-glow-toward` 64 / `--ts-edge-glow-along` 180 = half axes, kept), fading under the screen UI because the host is `WorldLayer.WorldRoot` (below every screen document). The 3 test lines become «unclipped, its host below the screen documents» |
| T5 | `PlacingAidsView.cs:18-22` builds `TsShowFrame`, 2 `TsComet`, 2 `EdgeIndicatorView`; `Show/ShowWalk` (`:55-78`) | Same public surface (`Edge`, `Walk`, `Frame`, `Arrow`, `Trail` stay as the handles' views, so the 8b/8c/8QA tests keep reading them); built by `Helpers.Show(Turn / Walk / Target / CarryArrow / Trail, …, piece)` |
| T6 | `StandingFlow.cs:39-40` gives the side; draws nothing (the person chevron is `PlacingAidsView.Walk`) | Unchanged in code beyond its header: it already asks nothing to draw; the Walk helper reaches `Helpers` through T5. Listed so the census proves it |
| T7 | `ChosenPlaceGuide.cs:118-130` builds `TsShowFrame` + `EdgeIndicatorView` on `ScreenRoot` (above screen UI); body comments at `:8-10` (comments_check) | `Helpers.Show(Toward …)` and `Helpers.Show(Highlight …)` (= `TsShowFrame` show look, H13); header cleaned; the host stays `ScreenRoot` and is listed for LAYERS-1 (§20h already names it) |
| T8 | `WallPanelView.cs:572-585` builds the panel's `EdgeIndicatorView` + small pill (photo, name, tap) | `Helpers.Show(Toward …)` with the pill (`Hold`, `SmallTapped` kept on the view); `Indicator` property kept (46 test reads) |
| T9 | `TsMiniPlan.cs` (99 l.): compass, cone, dot; no beacon | `TsMiniPlan.Beacon(Vector2? at)` drawing the H5 screen beacon (gold disc + 2 ripples; Playful star) through one painter in `Helpers` (`HelperPaint.Beacon`), the same the demo page shows. The Wall option of the plan stays R8 (U-WC2-8e) |
| T10 | No demo page, no 1.2.5 group, no `app/helpers.json` | Demo page `ComponentGalleryHelpers.cs` (`Page.Helpers`, `Page.HelpersDark`); `Services/Editor/Design/HelperRows.cs` (node `app.design-system.helpers`, part `ap:helpers`); `AppHelpersSettings` record {run_length, edge_light} |
| T11 | kit_lint has §1-§20; nothing stops a domain building `EdgeIndicatorView`/`TsComet`/`TsShowFrame` | §21 «helper outside Helpers»: building one of the three (incl. `T x { get; } = new(...)`) outside `Services/Runtime/Ui/` and `Services/Dev/` and tests is red. Baseline after the round (4 lines, each with its round): `ScanFrameView.cs:18` (H11, U-KIT-HELPERS-4), `CardShowMark.cs:251` (H13, U-KIT-HELPERS-3), `MascotJumpView.cs:23` and `AzuWorldView.cs:215` (H9 trails, U-KIT-HELPERS-3) |

Options for the owner (L):
- **A (rec.) static kit facade + handle.** `Helpers.Show` builds today's part inside the kit and hands back a handle; clients never `new` a helper; one timing; tests read `handle.View`. Smallest move of today's tested geometry (`Angled`, `PairedAt`, `Fit` stay in `EdgeIndicatorView`).
- B a `HelperLayer` element per host that owns its helpers. Cleaner tree, but the kit would need a host per document and the 8b tests' access paths change.
- C keep clients building parts, only route timing through `HelperLookRule`. No guard possible, «one owner» not met.

### 2. Parts and the six dimensions
| Part | Design (kit part, token) | Code (folder) | Editor (node) | Data (file, key) | Settings |
|---|---|---|---|---|---|
| Owner | `Helpers` L4 helper family row in kit.md; `HelperKind` {Turn, Walk, Toward, Target, Highlight, CarryArrow, Trail, Beacon} | `Ui/Components/Helpers/` (new), `Rules/Helpers/HelperLookRule.cs` (new) | – | – | `motion.reduce` via `UiMotion.Of` only |
| H1 run | `EdgeIndicatorView` Run; new `--ts-cmp-helper-run-length` 2, `--ts-cmp-helper-chevron` 22 pt, `-gap` 6 pt, `-rest` .14, `-still` .42/.70/1, `--ts-duration-helper-step` .18 s (study §5) | `Ui/Components/Edge/EdgeIndicatorView.cs` | 1.2.5 › Helpers › Direction chevrons: Run length 1-5 (2) | `app/helpers.json › run_length` (empty = 2) | `wall.pointers` read by the client (`WorldPiece.cs:317`), unchanged |
| H2 edge light | ellipse, unclipped, breathes with the run; existing `--ts-edge-glow-along`, `--ts-cmp-edge-glow-toward` | same file | 1.2.5 › Helpers › Edge light: Ellipse (· Rim, see Q1) | `app/helpers.json › edge_light` | as H1 |
| Phone / person discs | CTA gold disc, no black base, chevron bold without plate (§20b/§20c) | same file (`ButtonStates.Wear` pick) | – | – | – |
| H5 beacon (screen) | gold disc + 2 ripples; Playful star; `--ts-world-ripple-count` 2 on the plan | `Helpers` painter + `Ui/Components/Media/TsMiniPlan.cs` | – (1.2.8 Off the wall is R8) | – | – |
| Demo page | `ComponentGalleryHelpers.cs`, 4 looks, normal + interior wall (the Levels pattern: `ComponentGalleryLevels.cs:20-35` tint), Calm/Reduced columns via `UiMotion.CalmClass/ReducedClass` | `Services/Dev/ComponentGallery/` | ▶ «Open the helpers page» on 1.2.5 › Helpers | – | – |
| Guard | – | `tools/kit_lint.py` §21 + baseline | – | – | – |

Navigation: n/a. Helpers are never pages: no path line, no ‹ of their own, no Capture/Restore; they sit under the screen UI and never take a tap except the panel's small pill, which is today's.
World layers: every HELPERS-1 helper is in the «World's screen layer» row (`WorldLayer.WorldRoot`, screen space). None takes a `WorldStackRule` band or a `WorldDepth` offset, so no new band line. For LAYERS-1: `ChosenPlaceGuide` and the panel's chevron still sit on `ScreenRoot`, above the screen UI (already on the §20h list).

### 3. Steps (each: exists / new)
1. `HelperLookRule` + its EditMode tests (new, pure). Then `HelperKind`, `HelperTarget`, `HelperHandle`, `Helpers` (new).
2. `EdgeIndicatorView`: Run form, plate off, CTA disc, streak, unclipped ellipse (exists: extend; its header rewritten).
3. Tokens: `Theme.default.asset` + regenerated USS + `valores.md` rows; `token_lint`, `theme_values`.
4. Clients: `PlacingAidsView`, `WorldPiece` (pulse lines out), `ChosenPlaceGuide` (header cleaned), `WallPanelView`, `StandingFlow` header (exists: rewire).
5. `TsMiniPlan.Beacon` (exists: extend).
6. Data record + family + applier (new; see Q3 for Paths).
7. Editor `HelperRows` + `EditorIndex.json` 1.2.5 Helpers rows (new).
8. Demo page + harness `Page.Helpers/HelpersDark` (new).
9. kit_lint §21 + baseline (new); `kit_catalog.py` → kit.md (Helpers row; «Kit helpers» → «Kit utilities», study Q1 accepted).
10. compile.py (Services.Ui, Services, Wall, Editor, tests), kit_lint, token_lint, theme_values, then Unity: 1 EditMode job, 1 PlayMode job, prints.

### 4. Demo page «Helpers» (Editor 1.2.5 › Helpers › ▶), phone 390×844, 4 looks side by side, pinned time
| State | What it shows | Falsifiable check on the print |
|---|---|---|
| S1 right edge | piece pressed right, phone disc + run 2 + ellipse | chevrons point right, glow centred on chevron 2, nothing clipped at the area edge |
| S2 top-right corner (315°) under the search bar | the block at the true angle | glow passes under the search bar (bar fully opaque over it), chevron inside the area |
| S3 left edge, dock open | the block above the dock | glow fades under the dock; the block clear of the dock |
| S4 bottom edge over the nav bar | the block above the nav | same |
| S5 pair | phone + person chevrons on one side | never overlapping; same run |
| S6 run lengths 1 · 2 · 3 · 5 | four blocks in a row | N chevrons lit, ~42 pt for 2 |
| S7 minimap beacon | `TsMiniPlan` + beacon (Premium disc, Playful star) | beacon gold, 2 ripples, readable on both walls |
| S8 motion | Full at t = .09/.27 s, Calm after one cycle, Reduced | Reduced = still alphas .70/1; Calm = the same still after 1.8 s |
| Walls | `Page.Helpers` normal tiles, `Page.HelpersDark` interior tint | chevron and disc ≥ 3:1 on both (the kit's pixel contrast check) |

### 5. Tests and print walk (one Unity job per mode, after the other round frees Unity)
- EditMode job: `HelperLookRuleTests` (new; run alphas, Calm, Reduced, run length clamp), `HelpersOwnerTests` (new; Show/Move/Hide, census, a handle per owner, Dispose), `HelpersDataTests` (new; round trip, no file = defaults, clamp 1-5), `HelpersMotionTests` (new; the view under `ReducedClass`/`CalmClass` resolves still), `WallEdgeGuideRuleTests` (Blink lines move), `ComponentsEditorNodeTests` (+ Helpers group: slider click writes the file, ▶ opens the page via `OpenForTest`), `EditorRowDrawersTests` (OpenParts + `ap:helpers`), `UiKitGuardTests`, `MotionGateGuardTests`, `PlayfulOutlineGuardTests`, `K9bKitValueTests`.
- PlayMode job: `HelpersPrintsSceneTests` (new; S1-S8 × 4 looks × 2 walls → `helpers.jpg`, and a frame-cost line: ms per frame of 6 live helpers in the Editor), `HelpersCensusSceneTests` (new; `WorldStatesDemo.Toward` + chosen place + panel: `Helpers.Live` lists each client), `WorldPlacingSceneTests`, `StandingSceneTests`, `PieceHandlingQaTests`, `WallPanelSceneTests`, `ChosenPlaceGuideSceneTests`, `AzuOnWallSceneTests`, `MediaItemPageSceneTests`, `CompositionTests`.
- Print walk: `helpers.jpg` beside `captures2/h1_light.png`, `h1_dark.png`, `rec_4looks.png`, `rec_reduced.png`, `plan_light.png`; plus one `WorldPlacingSceneTests` angles print (8b) to show the block in the real scene. Checklist = the column of §4.

### 6. Risks
- **Two decided behaviour changes** ride along: 1.2 s blink → 1.8 s run, and the Premium glow stops being fixed (AT-39) because §20f says it pulses with the chevron. Tests that pin the old values change (`WallEdgeGuideRuleTests.cs:91-100`, `WorldPlacingSceneTests.cs:232-234`).
- **Paths gaps** (Q3): the data family and applier live in AppShell, the record in `Services/Runtime/Data`, the Editor tests in `PoiEditor/Tests`, the folder notes in `tools/notes/Services.tsv`, the «Kit utilities» rename in `tools/kit_catalog.py`. `StreamingAssets/app/helpers.json` is not where app documents live (`Apps/<Wall>/Data/app/`) and no file is needed (empty = defaults).
- **Baselines in touched files:** `ChosenPlaceGuide.cs` §14 line (finding 25, group.Lay, world container round) and `WallPanelView.cs` §19 line (U-WORLD-LAYERS-1) stay as `Baseline: kept`; `Theme.default.asset` / `Theme.default.uss` owe ~800 old token names each (theme-wide, not this round) → `Baseline: kept`. Demo files `ComponentGalleryV12Page.cs` / `TapLooks.cs` are not touched (they keep their `EdgeIndicatorView`: demos are allowed by §21).
- **U-KIT-TOPBAR-C** is open in the same files (`ComponentGalleryHarness.cs` Page enum, `EditorIndex.json`, theme asset, kit.md): build after it is committed, or the merge of those four files is by hand.
- Frame cost: Editor ms only; the mid phone is not measured in this round (HELPERS-2 has the device pass).
- The ellipse unclipped can reach under the top bar's glass: if the gold shows through the glass too strongly on Premium light, the fix is the ellipse's alpha token, never a clip.

### 7. Questions (recommendation taken if no answer)
1. **Edge light shape.** The pack says ellipse (§20e, his words); the study's recommended whole and `study2.md` say rim (H2A), and §20f left the choice to the Unity sheet. → **Rec.: ellipse is the default (his words); the rim is a second form in the same 1.2.5 row and on the demo page (S1-S4 in both), so he picks on the Unity sheet.** Costs ~60 lines more; without it, the rim is dropped.
2. **Run length on the person chevron.** → **Rec.: shares H1's value** (study2 Q5, for H4; the 2D Walk chevron follows it too).
3. **Paths.** → **Rec.: add** `Services/Runtime/Data/AppHelpersSettings.cs`, `AppShell/Runtime/AppShellRegistrations.cs`, `AppShell/Runtime/AppDesignHost.cs`, `PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs`, `PoiEditor/Tests/EditMode/EditorRowDrawersTests.cs`, `AppShell/Tests/PlayMode/ChosenPlaceGuideSceneTests.cs` (only if its reads break), `tools/notes/Services.tsv`, `tools/kit_catalog.py`, `proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md`; drop `StreamingAssets/app/helpers.json`. The live Play Mode applier (`LivePlayModeDesignApplier.cs`) is left out: a run-length change shows on the next Play (rec.).
4. **Guard scope.** → **Rec.: §21 covers `EdgeIndicatorView`, `TsComet`, `TsShowFrame`** (H1/H2, H9, H13), with the 4 baseline lines of T11 for HELPERS-3/4. Narrower option: only `EdgeIndicatorView` now, zero baseline.
5. **Minimap beacon without the Wall plan.** → **Rec.: this round draws the beacon and `TsMiniPlan.Beacon`, shown on today's compass plan; the wall-on-top form is R8 (U-WC2-8e).**

## Go (Architect, 24 Dez)
Go, with all 5 recommendations: Q1 ellipse by default (his words, §20e), rim as a second form in the same 1.2.5 row and on the demo page; Q2 the person chevron uses H1's run value; Q3 the Paths above (helpers.json dropped: app documents under `Apps/<Wall>/Data/app/`, no file = defaults; `AppHelpersSettings.cs` is inside `Services/Runtime/*`); Q4 §21 covers EdgeIndicatorView, TsComet, TsShowFrame with the 4 baseline lines named for HELPERS-3/4; Q5 beacon + `TsMiniPlan.Beacon` on today's plan, wall-on-top plan stays in 8e. Build only after U-KIT-TOPBAR-C is committed and U-UNITY-UNFOCUS has released Unity (rebase Base then).
