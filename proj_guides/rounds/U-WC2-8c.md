# U-WC2-8c · world-container · permanent aids Follow / Stay
Size: M
Stage: build
Base: a931153
Paths: TileStories/Assets/Framework/Wall/Runtime/Rules/World/*; TileStories/Assets/Framework/Wall/Runtime/Panel/World/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Edge/*; TileStories/Assets/Framework/Wall/Runtime/Data/WorldData.cs; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/StreamingAssets/*; proj_guides/domains/world-container/*; TestEvidence/rounds/U-WC2-8c/*
Model: Opus, medium

Goal: after a piece snaps, the visitor can turn the phone away and back. In Follow (visits, the default), the active piece leaves its place when less than 50 % of it is in the free camera area, waits 100 % visible at the nearest edge with the phone chevron and glow pointing the true way, and flies back (soft party) when 60 % of its place is in view again. In Stay (Games, Compose), it snaps and stays with the wall. The developer picks the mode in the Editor.
Replaces: today's «snap once, then the aids end»: the snap-and-keep logic merges into `SnapAidRule.Keep`.
Out: gestures and the transform rule of 8g/8h/8QA (no change in feel); the 8b edge indicator look (U-KIT-HELPERS / U-WC2-7 own it); lost-wall flow (8d).
Look: `domains/world-container/_world-container.md` §19 R4, §20c item 1, §20d (camera-area edge); state: plan ready, look = today's kit parts.

## Pack
- Decisions in force: §19 R4 (whole text) · §19 header rule (6 dimensions per round, skeleton only, demo before client) · §20c 1 (permanent vs snap-only, developer choice per domain) · §20d (chevrons on the camera-area edge, not the screen edge) · 8a Party Full/Soft/None (a return = Soft) · 8g: a piece the visitor moved stays where he put it · 8b `EdgeGuideRule.Bearing` + `EdgeIndicatorView` Angle.
- Mockups: `design_review/wc2c.html` (permanent aids) and `wc2d_world.html` (camera-area edge); print paths in §20c/§20d.
- Owners: `SnapAidRule` (pure) · `WorldPiece` (detach/re-attach) · `PlacingAids` (`Hold`) · `WorldStatesDemo` · Editor 1.2.8 › Placing hints (`WorldRows.cs`) · data `app/world.json › placing {hold, keep_share, back_share}`.
- Restrictions: no new kit part; new token only `--ts-cmp-placing-rest-share` if a look value is needed; clients make no call change (Visit = Follow by default; Games/Compose presets get Stay); flat wall: pan away follows the same way (1 print or n/a with reason).

## Plan (worker, plan stage; waits for the go)
Read: context.md (fresh, `--verify` green): L0, rules, L1 Wall, kit card, app-tab rules, L2 Rules/World, Panel/World, Edge, Themes, Generated, Tests/EditMode, data app.world, fixtures. Domain doc §13, §19 (rules, Feito, R1-R12), §19b, §19c, §20-§20f. Code: `SnapAidRule`, `WorldPiece` (whole), `PlacingAidsView`, `PlaceWorldGroup`, `WorldLayer` (head, tick, surface), `OffWallFlow`, `WallViewRecords`, `LookAwayRule` + `SessionRecords`, `WorldData`, `WorldClassResolver`, `MockLocalizationProvider`, `WorldStatesDemo`, `WorldRows` (Placing hints), EditorIndex rows placing-*, `PlacingHintsEditorTests`, `SnapAidRuleTests` and `WorldPlacingSceneTests` (names), `settings/keys.md` (wall.hints, wall.pointers). Prints opened: wc2c `c1`-`c6`, `f3_lowered`, Editor tree in `wc2c_world.html` §3/«No Editor». Owners missing from the pack: none; `LookAwayRule` (Rules/Session) is an extra owner (Q2).

### What exists (searched: `--find "follow"`, `"keep share"`, grep `Keep|Hold|Lowered|Follow|placing`)
- `SnapAidRule` (exists: Rules/World/SnapAidRule.cs): `PlacingAids {Outline, Arrow, Edge, Fly, Celebrate, SnapOverlap, Handle}`, `Visit()`, `Game()`, `Carried()`, `Seen(hints, pointers)`, `Flat()`; `Step`, `Show`, `Party(earlier, cause)` (Full/Soft/None), `RestScale` (already reads `--ts-cmp-placing-rest-share` = 0.42, in Theme.default.asset), `Rest(side, along, …)` (rest box inside the band, clear of rows), `Clip` (convex polygon clip). No hold mode, no keep rule.
- `WorldPiece` (exists): once `IsSnapped`, every tick sets `_centre = spotCentre` = today's Stay for every client. Before the first snap, `Step == Guide` already rests the piece at the free area's edge at the true angle (`EdgeGuideRule.Bearing`, `SnapAidRule.Rest`, `RestScale`) with the phone chevron. `_settle` + `FlyTo(spotCentre)` already flies a snapped piece home (used by `Find()` after a lost wall). Gap: a piece the visitor moved (`Handled`) and released with its spot off screen is pulled to the edge today (only `Depth != 0` is spared via `PieceTransformRule.Guided`), which breaks the 8g decision.
- `PlacingAidsView` (exists): `Edge` (EdgeIndicatorView Icon phone + Angle), `Celebrate(rect, Soft)` = corners flash + light haptic. Nothing to add.
- `WorldStatesDemo` (exists): `Placing` (lay, flight snaps), `Toward` (flat wall pan to an angle), `Look` (Mock `Place(pose)` by `DemoViewRule`), `Aids()` = `Visit(SnapOverlapOf)`. No turn-away step.
- `WorldRows` (exists): 1.2.8 › Placing hints = `Snap from (overlap, %)` (App + Wall 2.5 rows, `Inherit.Number`), `The sequence` (▶ lays), `Celebrate again`. `Inherit.Choice` exists (used by Hide).
- Data (exists): `WorldPlacing {snap_overlap}`, resolver `SnapOverlapOf` (wall > app > code). Settings: `wall.hints` (outline, arrow), `wall.pointers` (placing chevron + glow), `motion.reduce` via `UiMotion`. Lowered: `LookState.Lowered` exists in `LookAwayRule`, but nothing computes it at runtime (only tests and `EdgeGuideRule.StageOf` read it).

### The 6 dimensions
- design: from the skeleton. Rest look = today's Guide rest (`SnapAidRule.Rest` + `RestScale` on the existing `--ts-cmp-placing-rest-share`); chevron + glow = `EdgeIndicatorView` Angle; return = `PlacingAidsView.Celebrate(Soft)`. No new part. No new token, because the named token already exists. valores.md and the theme stay unchanged.
- code: done here in Rules/World (`SnapAidRule`), Panel/World (`WorldPiece`, `WorldLayer`), Rules/World/`WorldClassResolver`, Data/`WorldData` (Q6: Data/ sits under Wall/Runtime/Data, outside Paths).
- Editor: done here, 1.2.8 › Placing hints + its 2.5 mirror (`WorldRows`, EditorIndex.json).
- data: done here, `app/world.json` / `world.json › placing {hold, keep_share, back_share}`; empty = code. No shipped file changes.
- settings: from the skeleton (`wall.pointers`, `wall.hints`, `motion.reduce`, `sound.vibration` through `UiCueService`); no new key.
- navigation: n/a, a state of the same page with no path entry.

### Exact changes
1. `SnapAidRule.cs` (pure):
   - `enum PlacingHold { Follow, Stay }`. `PlacingAids.Hold` (ctor arg, default Follow); `Visit(overlap, hold = Follow)`; `Game()` gives Stay; new `Compose()` = Visit aids + `Handle.All` + Stay (Q4). `Carried/Seen/Flat` keep Hold.
   - `SnapCause.Back` → `Party` = Soft whatever the count. `const double LetGoS = 0.3`, `KeepDefault = 0.5`, `BackDefault = 0.6`.
   - `Share(IReadOnlyList<ScreenPoint> quad, ScreenRect area)`: the quad's area share inside the area (`Clip` against the area's 4 corners). Any corner behind the camera gives 0.
   - `Keep(double share, bool wasHeld, double underS, double dt, KeepShares s)` returns `(bool Held, double UnderS)`. Held stays held while share ≥ keep; under keep the timer runs, and at ≥ LetGoS it lets go. Let go comes back at share ≥ back. Between keep and back nothing changes (hysteresis).
   - `Follows(PlacingHold hold, bool handled, bool lowered, bool active, bool carried)`: Stay, handled, carried, not active → false. `lowered` → freeze (the caller keeps the last state; `Keep` is not stepped).
   - `HoldOf(PlacingAids aids, PlacingHold data)`: Stay from the preset wins; else the data's.
2. `WorldData.cs`: `WorldPlacing.hold = ""`, `keep_share`, `back_share = Empty`; IsEmpty includes them.
3. `WorldClassResolver.cs`: `HoldOf(wall, app)` ("follow" | "stay"; anything else Follow) and `KeepOf(wall, app)` → `KeepShares` (wall > app > code; 0 < keep < back ≤ 1, else the code pair, the way `GuideOf` handles a bad squeeze/burst pair).
4. `WorldPiece.cs`:
   - New `Away` (bool, public) and `_underS`. While `IsSnapped && hasSpot && !Carried && !Flying && !_settle`, each tick:
     - share = `Share(Quad(cam, spot), area)` (at the automatic pose the piece's quad is the spot's, since both have the item's size);
     - `Follows(...)` false → Away = false (Stay path, today's code);
     - lowered → keep the current state;
     - else step `Keep`.
   - Let go: `Away = true`. Step reports `Guide`. The rest box comes from the existing Guide branch (Bearing, RestScale, Rest), entered by `FlyTo(rest)` the first time (a glide; Reduce motion: at once). The chevron and glow come from `Show(Guide)`.
   - Back: `Away = false`, `_settle = true`, `Party = Party(Snaps, Back)` (Soft). On the settle's last frame: `_view.Celebrate(spotRect, Soft, …)`, the `Snapped` event is not raised again, and `Snaps++` is skipped.
   - `IsSnapped` stays true while Away (group state, budget verb and bar unchanged; the wall is not made inert).
   - Lowered: no detach and no flight; the chevron is hidden (`EdgeGuideRule.StageOf` Rest already gives that).
   - A drag on an Away piece lifts it as today (`Lift` clears Away). `Float()` (lost) clears Away. `Find()` settles only when not Away.
   - Handled: a released moved piece with its spot off screen keeps its place (`step == Guide && (Handled || !Guided(Depth))` → Target), the 8g rule for every mode.
5. `WorldLayer.cs`:
   - `Active` piece = the last laid or touched (Make, Press, OpenBar); cleared on Back.
   - `Lowered` (bool): steps `LookAwayRule.Step` with only `TiltDeg` = the camera's pitch below the horizon (other inputs neutral), threshold `LookAwayConfig.TiltDeg` (45°) for `LowerHoldS` (1.5 s). It is off on the flat wall (orthographic).
6. `WorldStatesDemo.cs`: `Hold(session, PlacingHold hold)` lays and snaps on screen (as `Placing`, with Visit aids carrying that hold). `TurnAway(session, bool away)`: the Mock yaws by 0.6 × hfov off the spot (`mock.Place`), or on the flat wall pans by 0.6 × the area's width. A second call turns back.
7. `WorldRows.cs` + EditorIndex.json, 6 rows (App `app.design-system.in-the-world.placing-hold|placing-keep|placing-back`; Wall `global.orientation-lod-zoom-displacement.world.placing-*`):
   - «After it snaps»: `Inherit.Choice` follow/stay, «Follows the visitor · Stays on the wall»;
   - «Lets go under (%)»: 20-90 step 5, default 50;
   - «Comes back at (%)»: 25-95, default 60. Comes back ≤ Lets go gives a warning and the framework's pair.
   - The ▶ on «After it snaps» (a timed moment, which editor-rows §3 allows): «▶ Turn away on the Game view» (greyed until Play), then «▶ Turn back». `HoldForTest` hook as `LayForTest`.
   - Help text for the sequence and the snap rows: say what happens after the snap.
8. Tests:
   - `SnapAidRuleTests` +6: Share (in, half, out, behind); Keep hysteresis at 0.49/0.50/0.59/0.60 from both states; LetGoS 0.29 vs 0.30, a return above keep resets the timer; Follows (Stay, handled, carried, not active); HoldOf (Game and Compose Stay, Visit by data); `HoldOf/KeepOf` data: empty → 0.5/0.6/Follow, set values, a bad pair → defaults, an old JSON without the keys loads, the wall overrides the app.
   - `PlacingHintsEditorTests` +3: pick Stay writes "stay" with one Undo; numbers with the bad-pair warning; ▶ greyed until Play, then calls `HoldForTest`.
   - New `PlayMode/PlacingHoldSceneTests`, each on the LivingRoom stage with the Mock:
     - turn away: snapped at 0.2 s, Away at ≥ 0.3 s, RestRect 100 % in `Area`, the chevron shown at `Bearing`;
     - turn back: returns with SoftCelebrations +1, Celebrations unchanged;
     - Stay (Game aids): stays with the wall;
     - a moved piece stays;
     - two pieces: only the active one follows;
     - pitched down 60° for 1.6 s: no change;
     - `wall.pointers` off: no chevron, still Away;
     - `motion.reduce`: back with no flying frame;
     - flat wall pan: same.
   - Prints there, `Prints_Follow_FourLooks`: on the wall / away / back / Stay × 4 looks + flat wall → `tools/sheet.py` → `TestEvidence/rounds/U-WC2-8c/follow.jpg`.
   - Existing `WorldPlacingSceneTests` re-run (Q5).

### Risks
- Existing scene tests that move the camera or pan after a snap (`WorldPlacingSceneTests`, `OffWallSceneTests`, `PieceHandling*`, `StandingSceneTests`, `WorldPrintSceneTests`) now see Follow. Each one that assumes Stay either lays with Stay or is re-asserted; I list each.
- Lost while Away, then found: `Find()` must not fly the piece home if its spot is still out of view; covered by one PlayMode case.
- With a 0.3 s let-go and a 1.5 s Lowered, a lowered phone detaches first, then freezes at the edge (this matches print f3). Lowered never freezes a piece still on the wall.
- `WorldPiece.cs` is 974 lines; the new code (~60 lines) goes into one `Keep` block in `Tick`. A split is out of scope (one report line if it grows).
- The rest box moves every frame while the phone turns. The first glide aims at a moving target (`FlyTo` lerps to the live target), so check it for jitter in the print.

### Questions (recommendation taken until answered)
1. Row 6 names `wall.hints` for the chevron/glow, but keys.md and code give it to `wall.pointers` (hints = outline/arrow). → Rec: keep the registry: `wall.pointers` off hides the chevron + glow, `wall.hints` off hides the outline/arrow, and the piece holds with either; the test covers both. Architect: fix row 6's wording.
2. Lowered has no runtime source today. → Rec: `WorldLayer` steps the existing `LookAwayRule` (camera pitch ≥ 45° for 1.5 s), no copy. 8e reuses it («not Lowered»). Alternative: a new rule in SnapAidRule, which would duplicate.
3. «Only the active piece» is not defined. → Rec: the piece last laid or touched; the others behave as Stay. 8f may refine this.
4. `PlacingAids.Compose()` has no client yet (M11). → Rec: add it now (one line, tested), since the round's restriction names the preset; else Game only.
5. A moved piece with its spot off screen is pulled to the edge today (8g gap). → Rec: fix it here for every mode (it stays put, no chevron, as a deep piece does), with 1 PlayMode case.
6. `WorldPlacing` lives in `Wall/Runtime/Data/WorldData.cs` (asm TileStories.Data), outside Paths. → Rec: add `Wall/Runtime/Data/WorldData.cs` to Paths; without it the data row cannot be built.
7. Does `hold "stay"` in 1.2.8 also turn visits to Stay? → Rec: yes (the developer's choice per wall, §20c 1); a preset's Stay (Game, Compose) always wins.
8. round_check flags `Theme.default.asset` and `Theme.default.uss` as touched since Base (812 and 790 baseline names). This round does not change them; the changes come from U-KIT-SEP-1 after 96d1a5f. → Rec: drop the Themes and Generated folders from Paths (no token is needed), or move Base to the commit the build starts from.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Follow state: the piece detached at the edge, with chevron and glow, and back in place; Stay leaves with the wall; 4 looks + flat wall | img: TestEvidence/rounds/U-WC2-8c/follow.jpg | readable, true direction, piece 100 % inside the free area | open: missing TestEvidence/rounds/U-WC2-8c/follow.jpg |
| 2 | code | 50/60 hysteresis on both sides of each threshold; Stay never follows; a moved piece never follows; Lowered freezes; only the active piece follows | test: SnapAidRuleTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-8c |
| 3 | code | real phone turn in PlayMode (Mock rotates): detach after 0.3 s, return with Soft party | test: PlacingHoldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-8c |
| 4 | editor | 1.2.8 › Placing hints: «After it snaps» Follows the visitor · Stays on the wall, Lets go under, Comes back at; ▶ opens Follow / Stay demo | test: PlacingHintsEditorTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-8c |
| 5 | data | `placing {hold "follow", keep_share 0.5, back_share 0.6}` read with defaults; old files load | test: SnapAidRuleTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-8c |
| 6 | settings | `wall.pointers` off hides the chevron/glow and `wall.hints` off stops the aids' hints, but the piece still holds; `motion.reduce`: return without flight | test: PlacingHoldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-8c |
| 7 | navigation | n/a: a state of the same page, no path entry | n/a: state of the same page | — | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`.

## Go (24 Dez, Architect)
Plan accepted, Q1-Q8 as recommended: row 6 now names `wall.pointers` (chevron and glow) and `wall.hints`; Lowered = `LookAwayRule` on camera pitch in `WorldLayer` (8e reuses it); active piece = the one last laid or touched, the others act as Stay; `PlacingAids.Compose()` added now; the 8g gap fixed for every mode (a moved piece stays where it was put); `WorldData.cs` added to Paths; Themes/Generated dropped from Paths (no token). Hold «stay» in the Editor turns visits to Stay; a Game/Compose preset's Stay always wins. Build after U-KIT-SEP-1 is committed: Base moves to that commit.
