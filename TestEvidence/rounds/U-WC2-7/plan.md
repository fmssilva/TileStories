# U-WC2-7 · plan (M) · the skin: option sheets for every R11 part, values in tokens

Read: `__AI_worker.md`; round file; `context.md` (fresh, `ctx.py --verify` green; L0, rules, L1 Wall/TestKit, kit card, app-tab rules); `_world-container.md` §19 R1/R2/R2c/R10/R11, §19b, §19c, §20–§20i; `_app-tab.md` Helpers row (l.39), 4b table, «Dourado», «Luz suave»; `kit.md` (Labels by opt-in, Edge/Show/Comet/Helper rows); U-KIT-HELPERS study.md (H2/H5–H13, Q9) + study2.md (18 decisions); U-KIT-HELPERS-5 plan.md (edge light default); U-WC2-FRAME-STUDY study.md + `shots/FINAL.png`; code: `Wall/Runtime/Panel/World/*`, `Rules/World/EdgeGuideRule.cs`, `EdgeIndicatorView.cs`, `Helpers.cs`, `TsComet/TsHelperFigure/TsMoveArrows/TsShowFrame` token reads, `Theme.default.uss`; `HelpersShowPrintsSceneTests.InMemory` (the existing way to print a token trial).
Mockups opened: wc2b `b1_one_pl` (chevron + phone), wc2d `m8_ghost` (ghost ~45 %), FRAME-STUDY `FINAL.png` (frame A), `at1/u_cl/propagate/item__md-23.jpg` (See through key, item bar 4 looks); sheet texts of wc2 §6 (Full ground), §8 (inert), §9 (ring), wc2b §1 (edge), §3 (ribbon). The other cells in the table are named by file and opened at the build step, each beside its Unity print.
Checks before the plan: `compile.py` 0 errors in 25 projects (csproj stale on 17 deleted files: a Unity refresh rewrites it); Unity MCP answers.

## 0. What the round is now
U-KIT-HELPERS moved most of R11 into the kit's Helpers family and the developer chose their forms (24 Dec). «Helpers already chosen are not reopened». So each R11 part falls in one of three classes:
- **D · decided**: the form and its values were chosen on an earlier sheet. The sheet shows mockup | today in 4 looks so that every R11 part is present (acceptance 1), with no options.
- **O · open**: the value was never printed for him. The sheet shows mockup | today | 2-3 options × 4 looks, recommended first, and the value goes in one token (defaults = the mockup).
- **B · to build**: a decided look that has no drawer yet (frame A). It is built in the world container with kit tokens, then sheeted as O for its open strengths.

## 1. The R11 list: owner · today · token · options
| # | R11 part | Owner (code) | Class | Today | Token | Options to print (rec. first) | Mockup cell |
|---|---|---|---|---|---|---|---|
| 1 | Chevron + phone button, CTA style (gold disc, chevron no fill, thicker, no black base) | `EdgeIndicatorView` (kit, H1 light run) | D (H1, study2 Q1) | run of 2 gold chevrons, no plate, gold phone disc; 22 pt chevron, 5 pt stroke, 6 pt gap | `--ts-cmp-helper-chevron/-stroke/-gap/-run-length` | none | wc2b `b1_one_*` |
| 1a | the run's alpha at the Edge stage (piece already at the edge, spot near) | `EdgeGuideRule.EdgeChevron` **raw 0.5** (world container) | O | 0.5 | **new** `--ts-cmp-edge-chevron-rest` | 0.5 (today) · 0.7 · 0.35 | wc2b `b1_p1..p3` (the pulse) |
| 1b | the squeeze floor of a piece pushed to the edge | `EdgeGuideRule.SqueezeMin` **raw 0.7** | O | 0.7 | **new** `--ts-cmp-edge-squeeze-min` | 0.7 · 0.8 · 0.6 | wc2c `d1_diag` |
| 2 | Glow ellipse / rim (size, pulse) | `EdgeIndicatorView` (H2) | D form (study1 Q9 = Rim; data default still Ellipse → Q1) | ellipse 110 × 36 pt, peak 0.5; rim 2.6 pt, reach 170, spread 3.5 | `--ts-edge-glow-along`, `--ts-cmp-edge-glow-toward/-peak`, `--ts-cmp-edge-rim-*` | none (HELPERS-5 c1 sheet set the peak) | wc2b `b1_one_*` |
| 3 | Outline (target) | `TsShowFrame` Target look (kit, H8) | D (H8 A) | dashed 8/6 pt in `--ts-wall-mark` | `--ts-line-frame-dash/-gap` | none | wc2 `s2b_target_*` |
| 4 | Ribbon (carry arrow) | `TsComet` Ribbon (kit, `Helpers.Show(CarryArrow)`) | D (§20b A, alpha ~60 % decided) | alpha 0.6, bend 0.18 | `--ts-line-ribbon-alpha/-bend` | none | wc2b `b3_soft` |
| 5 | Pill «Move this way» | `StandingPillView` (AppShell, not in Paths) on `TsNotice` compact | D form; look = TsNotice tokens | TsNotice toast compact | TsNotice tokens | none (a look defect here goes to TsNotice's tokens) | wc2b `b2_both_*` |
| 6 | Question «We lost the wall» + «Wall found» | `ArStatusPanelView`/`ArPopHost` (AppShell) on `TsNotice` | D (§20d, §20e: the kit's notices) | system notice; words opt-in in kit.md | TsNotice tokens | none | wc2d `q1_ask`, `q3_found` |
| 7 | Inert (wall while a piece is held) | `WorldLayer.Hold` | D (wc2 §8 Q3 = A: same look, only no touch) | no look change | none (no value) | none | wc2 `s8a_same` |
| 8 | Full ground | `IWorldStage.Ground` → `TsGlassSource` Blurry | O (blur set as a placeholder in 6b) | 24 | `--ts-cmp-full-ground-blur` | 24 · 16 · 32 (offline flat wall; live = camera, no value) | wc2 `s6a_blur_*`, `s6b_live_*` |
| 9 | 3D ring | → Q2 | D if it is the H4-D figure ring (Helpers); no drawer if it is the 3D model's Float ring (U-MD-3D-WORLD) | — | — | none | wc2 §9 is the Playful chosen ring (accent, decided) |
| 10 | Figure colour / glow | `TsHelperFigure` (kit, H4-D) | D form + colour (green = `--ts-positive`, gold on arrival); glow O | alpha 0.94, check rise 0.3; shine via `--ts-shine` | `--ts-cmp-standing-alpha`, `--ts-cmp-helper-light` 0.62 / `-rim` 0.35 | glow: 0.62 · 0.8 · 0.45 (`--ts-cmp-helper-light`) | wc2b `b2_both_*`; Helpers study2 H4 |
| 11 | Gizmo alpha | `WorldPiece.GizmoAlphaToken` → `PieceGizmoView` (rise-from) | O (§19 R2c placeholder) | 0.55 | `--ts-cmp-gizmo-alpha` | 0.55 · 0.7 · 0.4 | wc2d `m2_move` |
| 12 | Ghost alpha (behind the wall) | `PictureQuadContent` via `--ts-cmp-piece-ghost` | O (placeholder) | 0.45 | `--ts-cmp-piece-ghost` | 0.45 (mockup «~45 %») · 0.6 · 0.3 | wc2d `m8_ghost` |
| 12a | Ghost back of the move arrows | `TsMoveArrows` | D (H6, 35 %) | 0.35 | `--ts-cmp-gizmo-back-alpha` | none | study2 H6 |
| 12b | Shadow growth with depth | `PieceTransformRule.ShadowGrowPerM` **raw placeholder** (§19 R2) | O | today's const | **new** `--ts-cmp-piece-shadow-grow` | today · ×1.5 · ×0.5 | wc2d `m7_depth` |
| 13 | See through alpha + ruler look | `SeeThroughView` (alpha); ruler = `TsItemPage` (kit) | O alpha; ruler D (kit `TsSlider`/item bar) | 0.5 | `--ts-cmp-see-through` | 0.5 · 0.65 · 0.35 | `item__md-23.jpg` (key in the bar) |
| 14 | Piece controls ✕ / scale / move / Reset | `PieceControlsView` → `TsIconButton` glass s (chosen = main) | D (glass discs, icons by function) + Q3 on Reset's word | 4 glass s discs, no words | TsIconButton tokens | Reset: icon only (rec.) vs icon + word (needs a «Labels by opt-in» row) | wc2d `m1_select`, `m6_adjust` |
| 15 | Flight trail («weak today») | `TsComet` (kit, `Helpers.Show(Trail)`, H9 form decided) | O strength | width 2 px (1.5 / 3 per look), glow 3 px at 0.3 | `--ts-live-comet-width`, `--ts-comet-glow-width/-alpha` | glow alpha 0.5 + width 3 · today · 0.7 + width 4 | wc2 `s2a_fly`, `s7b_fly` |
| 16 | Playful light: bar icons in the world, dock text on glass | `TsItemBar`/`TsCommandRows` in the world (G-W) and the dock's `TsItemPanel` (kit) | O (a contrast fix at the token) | measured at step 1 with the kit's contrast test (text ≥ 5:1, icons ≥ 3:1, both test walls) | Playful-light ink/glass tokens of those parts (named after the measure) | today · darker ink · stronger glass tint | md-23 Playful light column |
| 17 | Frame of photos/videos in the world (A: glass + running light; chosen = gold) ; 3D none | **new** `PieceFrameView` (`Wall/Runtime/Panel/World`, a world-container part) + `TsShowFrame`/`ShowFrameRule` **piece** look (an option on an existing kit part, no new part) | B, then O for the run strength | not drawn (`WorldPiece.Framed` flag only) | **new** `--ts-cmp-piece-frame-rim` 3 pt (one value, the Premium light one, §20i), `--ts-duration-piece-frame-lap` 12 s, `-lap-chosen` 6 s, `--ts-cmp-piece-frame-run-alpha`; tail `--ts-comet-tail-share` | run alpha on normal pieces: 0.25 · 0.4 · 0.15; chosen 0.9 fixed | FRAME-STUDY `FINAL.png` |
| 18 | Top of the bar «N1b» | → Q4 | ? | ? | ? | ? | not found in any doc or sheet |

Also in the raw-number sweep (world container, look only; behaviour numbers such as overlap, magnets, metres stay): `ChosenPlaceGuide.MarkerRing 1.18 / DiscShare 0.66` (frame size round a marker: geometry, kept), `AzuWorldView.TrailFadeS 0.25` → `--ts-duration-exit`-family token, `WallPanelView.GiveWayFadeS 0.12` → a duration token, `PlacingAidsView` `1.4f` chevron room → `EdgeIndicatorView.ChevronRoom`, `WallPanelView.LookGapPt 32 / SpaceGapPt 8 / TouchTargetPt 44` → `--ts-space-*` / `--ts-touch-target` reads. Each one gets its token or a one-line reason in the report.

## 2. Six dimensions
- **Design** · feito aqui: sheets only; values in `--ts-cmp-*` (Theme.default.asset + valores.md, `theme_values.py`); 5 new tokens (1a, 1b, 12b, 17 ×4); frame A as a `TsShowFrame` piece look + `PieceFrameView` (contentor part, kit tokens). No new kit part.
- **Code** · feito aqui: raw look numbers of §1 → tokens; `PieceFrameView` (line mesh, 1 material, rebuilt on resize, run in the shader on `_Time`, Reduce motion = still) asked by `WorldPiece` when `Framed`; no client file touched except to drop a look line the guard finds.
- **Editor** · feito aqui: 1.2.8 › «Skin» group: one read-only row per skin token (value + ▶ its demo state in `WorldStatesDemo`/`HelpersWorldDemo`/`SeeThroughDemo`); EditorIndex.json + EDITOR_INDEX.md in step (skill `editor-rows`).
- **Data** · n/a: look values are tokens, not wall data (the per-piece «Frame in the world» is already U-WC2-8f2's).
- **Settings** · from the skeleton: `motion.reduce` through `UiMotion.Of` (glow pulse, trail, frame run still); `wall.hints`/`wall.pointers` unchanged. Proof `SkinSceneTests`.
- **Navigation** · n/a: no page or state change.

## 3. Steps
1. `TokenTrial` (Wall/Tests/PlayMode): lift `HelpersShowPrintsSceneTests.InMemory` into one helper (numbers, pixels, **and colours**), used by both; restores in `finally`. (exists: the reflection in HelpersShowPrintsSceneTests; none found: `ctx --find "token override"`, `"try a token value"`.)
2. Tokens: add the 5 new ones to Theme.default.asset + valores.md at today's value (= mockup where it names one: ghost 45 %); replace the raw numbers of §1; `compile.py Wall Services.Ui`, `kit_lint`, `token_lint`, `theme_values`.
3. Frame A: `ShowFrameRule` piece shape + `TsShowFrame` look `piece`/`piece-chosen`; `PieceFrameView` in the world; still under Reduce motion; video: run paused while it plays.
4. Guard: `WorldOwnerGuardTests.NoWorldPart_CarriesARawLookNumber` (Panel/World + Rules/World + the §19b client files: no colour literal, no alpha/size float literal in a look position; allow-list = geometry with a reason) + one planted case red.
5. Prints: `SkinPrintsSceneTests` (Explicit, Panorama, 4 looks, both test walls where the part sits on the wall): per part mockup | today | options; `tools/sheet.py` → `skin.jpg` + `index.html` (one block per R11 part, recommended first, D parts marked «decided, not reopened»). 1st sheet within 45 min of step 2. Plus the 3 owed prints: medallion half hidden (MARK), a marker under a floating piece (DEPTH), tablet landscape «A step back» framing (8f).
6. Editor rows 1.2.8 › Skin, ▶ each; Editor grab.
7. `SkinSceneTests`: each animated part (edge glow pulse, trail, frame run) still under Reduce motion.
8. Review («ready for review»), then the final run: `WorldOwnerGuardTests`, `SkinSceneTests`, `HelpersShowPrintsSceneTests` (it uses TokenTrial), round_check.

## 4. Questions (my recommendation in force until answered)
- **Q1** Edge light default: study1 Q9 chose **Rim**; `AppHelpersSettings.edge_light` / 1.2.5 default is still **Ellipse** (HELPERS-5 left it). → Rec.: show both on the sheet as «decided Rim vs today's data», no change of data here (data is n/a in this round).
- **Q2** «Anel 3D»: no owner draws a 3D ring for a model today (Float ring = U-MD-3D-WORLD); the only 3D ring is the H4-D figure's (decided). → Rec.: treat it as H4-D (D), leave the model's Float ring to U-MD-3D-WORLD.
- **Q3** Reset's word: rec. icon only (the reset icon reads beside ✕/scale/move); a word would need a «Labels by opt-in» row.
- **Q4** «topo da barra N1b»: not found in the domain doc, the app-tab doc, BOARD or any sheet. → Rec.: skip until the Architect names the sheet and cell.
- **Q5** `tools/token_lint.py` is outside Paths, so it cannot learn «no raw look numbers in world parts». → Rec.: that proof is the new `WorldOwnerGuardTests` case (row 3); row 2 keeps token_lint for the token names.
- **Q6** Frame A is a build (shader + mesh + a TsShowFrame look) inside a skin round. → Rec.: build it here (it is in the decisions in force and row 6 names its light run); if the go says no, it moves to HELPERS-3 and row 6 drops «light run on the frame».
- **Q7** «Click on the piece closes the See-through ruler» (§19 R10 open: page swallows taps) is behaviour → Rec.: not here (Out: behaviour stays).

## 5. Acceptance (as in the round file; proofs unchanged except row 2/3 per Q5)
1 design `img: TestEvidence/rounds/U-WC2-7/skin.jpg` · 2 code `run: python tools/token_lint.py` · 3 code `test: WorldOwnerGuardTests` (+ raw-number case, planted red) · 4 editor `run: python tools/kit_lint.py` · 5 data n/a · 6 settings `test: SkinSceneTests` · 7 navigation n/a.
