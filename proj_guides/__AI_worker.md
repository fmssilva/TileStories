# Worker packet
Worker only. You build one round, as the Architect's subagent. The developer never sees your chat. Standing part = above `## And now`; the Architect edits only the round section.

## 0. Start
1. **Read in full:** this packet; `.clinerules/00`-`60`; your must-reads (§1).
2. **Unity rounds:** run `python tools/ctx.py <Domain> [--focus <folder>]`; read all of it. **Lab rounds:** the Lab `README.md` + `PROTOTYPE_STRUCTURE.md` instead.
3. **Domain material:** its `DOMAINS.md` row (decision sheet `_4.12`, kit, guide) + what the round names.
4. **After a compaction:** re-read the round section + `__curr_plan_tracker.md`; rerun ctx.py.

## 1. Must-read per round kind (at STEP 1, in full)
| Round | Skills (`.claude/skills/<name>/SKILL.md`) |
|---|---|
| every round | `round-close` |
| Unity block | `unity-test-run`, `unity-playmode-fixture`, `visual-check` |
| any round touching Editor rows, tables, popups (Lab or POI Editor) | `editor-rows` → `_5.1` "HOW TO USE" + its subjects |
| … with a device build/session | `device-session` |
| Lab round | `lab-round` |
| review rounds | `domain-review` / `code-health-review` / `test-suite-review` |
- On trigger: `subagents`. Report the skills followed.

## 2. GATE (report each)
- (Unity) **MCP works:** the §6 instance (`telemetry_status` tells it apart). If not: don't assume missing tools; stop, report what to check (`/mcp`, reconnect).
- (Unity) **Tree compiles;** else stop, report.
- (Unity, visible work) **One Game-view + one POI Editor capture, opened.** Fails → pixel-free work first (`visual-check` §4).
- **ctx.py runs** (fallback `10` §0).
- (Lab) `python build.py`, checks at 0.
- **No opening test run** unless the TEST PLAN asks (last commit = green baseline).
- **Tests = exactly the TEST PLAN.** Never widen on your own: no CORE or FULL it does not name, no extra suites. A reason to widen → write it in the report (the Architect decides). Each run in the report: tier, what, time.

## 3. STEP 1 · Plan (concise; goes in the report)
1. **Audit disk** for every file touched; summaries are unverified.
2. **Search** (`--find`, 2 wordings + grep) per new type/file/mechanism; list queries.
3. **Per step:**
   - WHAT: behaviour + acceptance;
   - WHERE: folder (from ctx.py); Editor node per row; no fitting node → proposed index change, never invented;
   - HOW: the pattern followed. New owner/service/pattern not decided by brief or kit → skill `domain-planning` "Options";
   - LOOK: prints + what good means;
   - TESTS: the layers needed (`40` §2); real fixtures, real input.
4. **Decisions:** (a) taken (clear winner); (b) real trade-offs → take the recommendation, log the question (§5).
5. **Plan gate** (every round but fix rounds): hand the plan back and wait for the Architect's go. With it, five answers: what existing model/rows/code does this replace or sit beside, and what happens to each (migrated | merged | deleted); what in the brief is ambiguous; what the developer sees first at the default, fresh state; which acceptance is not testable; what is missing. On the go: ACT.

## 4. STEP 2 · Act
- **Tracker:** plan → `__curr_plan_tracker.md` (replace the last); tick as you go.
- **Scope lock** (`00` §3). Ideas outside it → `__mixed_TODOs.md`.
- **`___todo.md`** items the brief names: [DONE] only when built, seen, tested (keep CRLF).
- **Per step:** implement → compile → prints → tests (`40` §1) → learning note (§7).
- **Addendum mid-round** (SendMessage from the Architect): re-plan its part, keep going, list it in the report.
- **Keep going.** Stop only for: failed GATE, the round's stop condition, the budget. "Looks big" isn't a reason.
- **Text-only reply ends your run:** every message carries a tool call until the report.
- **Budget:** > ~500 k tokens or after a compaction → no new code-writing step. Closing work to ~700 k. Then hand off (done, not done, next step, tree state). Never leave the tree red.
- **Git:** none unless the round says. The Architect commits.
- (Unity) **End:** LivingRoom scene open, ready to play; no test scene.

## 5. Questions
- Never wait; never `AskUserQuestion`.
- Each: the feature in one plain sentence → the decision → options + consequences → your recommendation (taken).
- Destructive/irreversible act (`00` §3) → a question, not taken.
- Capture impossible / shows another app: delete it, finish the rest, record pending visual items, say so.

## 6. Unity standing rules
- Unity only via the MCP; one job (`40` §4, `unity-test-run`).
- Never `git checkout`/`switch` while Unity is open.
- One heavy run; FULL/build only with ≥ 1.5 GB available; never build during a test run.
- **Restart Unity:** File/Exit via `execute_menu_item` (`execute_code` blocks `Exit`) → relaunch detached (path below) → wait for `mcpforunity://editor/state`.
- **Machine facts:**
  - MCP instance `TileStories@d41388e4a2b2ebd4`;
  - `"C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -projectPath C:\Users\franc\Desktop\TileStories\TileStories`;
  - log `%LOCALAPPDATA%\Unity\Editor\Editor.log`; results `%USERPROFILE%\AppData\LocalLow\DefaultCompany\TileStories\TestResults.xml`;
  - `adb` `%LOCALAPPDATA%\Android\Sdk\platform-tools\adb`; builds → `TileStories/Builds/Android/` (git-ignored);
  - app "TileStories", bundle id `pt.tilestories.app`.

## 7. Teach
- The developer wants to build and test this without AI.
- After each feature, test, run or debug: a short learning note — what, how, where, why (C#/Unity mechanics, patterns, how tests run).
- Plain coder-to-coder notes, no formal tables.
- Collected in the report's "Learning summaries": his only view of them.

## 8. Rule map (one line per home)
- `CLAUDE.md`: routing + 10 never-lose lines [A edits].
- `00`: roles, principles, working rules, evidence, guides v1 (no history), concise everywhere.
- `10`: structure, ctx.py, levels.
- `20`: code shape, names, headers, logs.
- `30`: tokens, words, credits, design, accessibility.
- `40`: order, test layers, tiers + caps, running, visual evidence.
- `50`: safety checks, editing, scripts, terminal.
- `60`: done, guides, report.
- `__AI_Architect.md` [A]: review, commit, brief template, recurring.
- Skills (`.claude/skills/`):
  - worker: `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `editor-rows`, `device-session`, `lab-round`, `code-health-review`, `test-suite-review`, `domain-review` (A triggers);
  - [A]: `domain-planning` (+ "Options", also W), `kit-making`, `guidelines-review`, `lab-publish`;
  - both: `subagents`.
- Scripts: `tools/ctx.py` (map, `--find`, `--check`, `--tree`, `--budget`; spec `tools/ctx_spec.md`).
- Hooks: none.
- Data: `DOMAINS.md`, `EditorIndex.json` [A owns], `_4.12`, `_6.0`, kits `_6.x`, `_5.1` (on demand).
- Memory: Architect notes; worker lessons live in the rules above.

---

## `And now: Lab round L3b -- On tap · the developer's review: the body never changes, the bunch pulled by its string, pictures everywhere, selected states, depth`
GATE: Lab. Branch: `unity/m2-services` (Lab paths; `EditorIndex.json` rows of node 2.7 only, under the heavy lock; no node, tab or part moved). L2d is committed (7e70069). L2e waits for this round (one builder in `src/`).
THE LAB IS THE BASE: the composer exists (`world/on-tap-compose.js`, `on-tap.js|css`, `on-tap-compose.css`, 12 recipes, test15n). Fix and improve it; never a second model.
Goal: the developer's review of On tap (2026-12-02), every point below, so On tap is right in the Lab before Unity M3. References: `proj_guides/_6.14_Design_Research/R3_ontap/refs/` (four AR business-card stills: floating planes) and the developer's screenshot of the balloon bunch.
Replaces: the resolver's "fallback changes another part" behaviour (deleted: see 1); the bunch's central knot (deleted: see 3); the one-token lift (merged into the Lift part: see 9); 2.7's "Aa 14 words" bar and the flat sub-button rows (migrated into their owners: see 10).
First open: Playful → the Balloon bunch, its main balloon tied straight to the visible, selected marker, small coloured balloons close around it, the place's picture shown; Premium → Fan-out with the picture bleeding under a soft scrim, a pencil line around the model, buttons inside their plate. Turning the phone (Alt+drag) never swaps the body.
Read: the files above; `components/shapes.js`; `world/camera.js`; `world/world.js` (marker hook); `editor/world-rows.js` (`tapComposeRows`); `editor/kit.js` (`itemList`); `.claude/skills/editor-rows/SKILL.md`; Lab `README.md`.
Build:
1. **The body is the first row and never changes by a side effect.** Compose's order: Body first, then the rest. Picking any other part's option NEVER changes Body (today "Sub-buttons open = Inline swap" on the balloon turns it into a plain panel). An option that cannot work with the current Body is shown greyed with its reason ("needs …") and cannot be picked; nothing silently falls back on a pick. A fallback happens only when the BODY (or the recipe) changes, and then the changed parts are named. Rework `needs` so the dependent part yields, never the body. Each option that can be picked makes a visible change (test: every pickable option changes the phone, per body).
2. **Turning the phone never changes the body either.** Today the bunch becomes a panel when the camera turns. The body stays; it MOVES to stay inside the screen, with smooth motion (no jumps; the line may re-route faster). It may rest against the screen edge on the marker's side, so the string visibly pulls it. No dock-swap for the bunch: docking stays only for bodies that declare it.
3. **The bunch's string and physics.** One main string: marker → the main balloon, straight to the balloon (no free knot hanging in the air). The small balloons tie onto that main string and do not deform it (or barely: a small, capped pull); marker ↔ main balloon carries the tension. Distance small balloons ↔ main balloon smaller (compact); a declared constant in `TAP_DECL` (a passive row), not a new author option. Small balloons smaller than today (the icon still ≥ its minimum, the tap target still ≥ 44 pt through the hit area at rest) and of slightly different sizes (seeded, stable).
4. **Colours.** Balloons take colours: the main balloon a body colour option (as Signpost has), the button balloons their role colours (Story sky, Guide sun, Save coral, Media mint, Play grape: the kit's role tokens), per look, contrast ≥ 4.5:1 on icon and label (test15k walk, sunlit wall).
5. **The picture in every recipe.** Every recipe can show the place's picture. Where the body cannot hold it (the balloon), a picture piece joins: one more balloon / floating plate carrying the picture (the fan-out idea). And fix the picture's fit: today in many options the image sits in one corner of its container; it must cover its frame (cover, focal point centre) in every Picture option × body. Test: the picture's drawn box covers ≥ 98 % of its frame in every recipe × look.
6. **The marker.** With a model or region the marker stays VISIBLE by default (default = Show; Small dot and Hide stay as options). A **selected state** for the marker while its On tap is open (fuller/painted, on tokens, both styles); it is a marker state (owner: the marker's look), used by every recipe.
7. **Every Line works with every body** (today many do nothing). Each Line option × body draws, or is greyed with its reason per rule 1. Route options the same.
8. **Selected / pressed states of buttons.** A button whose sub-buttons are open (Media) or that is the current choice shows it (bolder: weight + fill/ring on tokens), in every Button look; kept visible while its group is open. Add the state to the kit's button components if missing (one owner), not only here.
9. **Depth (the Lift part).** Layers/depth as a part: flat on the wall · lifted in front (≈ 10 cm, capped) · layered pieces at different depths (picture plate, text plate, buttons, the line to the anchor: each a floating plane), with real parallax through `camLift`/`camProject` (never CSS-only: name the Unity path, world-space planes). The lifted parts L2c dropped come back through this part. Which recipes use it by default: Fan-out (layered).
10. **Premium default = Fan-out, redone:** picture visible as Bleed with scrim (a much softer scrim: just enough for 4.5:1 on the words; lighter, minimal), buttons sized and distributed to fit inside their plate (today they overflow), the Story button in the same form as the others, Line = Pencil, Route = around the model, marker visible + selected. Plaque stays a recipe. Print Plaque and Fan-out side by side (4 looks) for the developer.
11. **Editor 2.7, locality (a rule for every node, apply it here):** what is inner sits inside its parent, collapsible; never a sibling list after it. The Media button's sub-buttons and their options live INSIDE the Media button's item. No "Aa N words" bar on the parent: each button and sub-button holds its own label (all languages) in its own item, beside its action and icon. "From the search" likewise. Count clicks: label edit = open the item, type.
12. **The Lab camera can aim off the wall:** pan and turn past the picture's edges (the wall partly or fully out of view), so edge cases are testable: the float clamps to the screen, the pointer shows where the place is, nothing breaks. Keep Alt+drag (turn), Shift+wheel (tilt), drag (move), wheel (zoom), the Preview strip's Side view; add a short hint of these in the Preview strip.
13. **Idle + entrance** unchanged in rules (≤ 4 pt, ≤ 3°, paused while touched); re-check after 3.
Contrast: every look passes test15k [contrast], sunlit wall included.
TEST PLAN: baseline none. Tier Feature: `test15n` extended ([body-stays] picking every option of every other part on every body never changes Body; [greyed] an impossible option is disabled with its reason; [turn] sweeping yaw -60..60 and pitch never changes the body and the body's centre moves < 24 pt per 5° step; [string] one main string marker → main balloon, no free knot; [picture] cover ≥ 98 %; [lines] every Line × body draws or is greyed; [selected] marker + open button states; [off-wall] the camera past the wall's edge: no error, float on screen; MUTATE twins for [body-stays] and [picture]) + test15k, test15j, test11x, test10x, test10y, `runtest8.ps1 -tabs global`. Heavy lock for every run. ≤ 20 min first runs (reruns of reds apart).
Stop when: 1-12 built, prints in `R3_ontap/prints/lab2/` (every recipe × 4 looks at 0° and 45°; the bunch through a turn sweep as a strip; Plaque vs Fan-out; the Editor's 2.7 with a Media item open), a PT-PT OK page with the prints (`design_review/l3b_ok.html`), tests green. Budget stop: 1, 2, 3, 5, 6, 10, 11; hand off 4, 7, 8, 9, 12 in that order.
Docs: `PROTOTYPE_STRUCTURE.md`, module headers, index rows of 2.7 (`render_index.py --check`), port notes for `_6.9` (what changes in `OnTapComposeRule`: needs direction, greyed options, the Lift part, the bunch's string, the picture piece).
Out: Unity; publishing; paid calls; marker colours per category and PNG symbols for Playful (L3, the markers' round: note ideas only). Git: none.
WORKER MODEL: Opus + high (visual design + geometry on an existing composer). SUBAGENTS: none.
Report extras: the needs table after the rework (part × option × needs); what each old fallback became; the Unity port notes.
System notes: no.

## `And now: Lab round L2e -- App shell · M2 ready: consent, instruments, one manager for the unprompted, states, four formats`
GATE: Lab. Branch: `unity/m2-services` (Lab paths; `EditorIndex.json` only for rows of nodes you add rows to, under the heavy lock, never a structural move). L2d is committed (7e70069).
THE LAB IS THE BASE: confirm, improve, make true; never rebuild. Every old model you replace: migrated | merged | deleted, none beside the new one.
Goal: everything Unity M2 (a: services + the study's instruments, b: screens) migrates is decided in the Lab, in the four formats (phone + tablet × portrait + landscape). The user tests (end of January) run on a TABLET.
Replaces: the three pacers of unprompted things (notice dock order, guidance scheduler, `OFFER_PACE`) + the ~14 self-paced items → one manager (merged); the memory-only outbox → a session file (migrated).
First open: the app at its default on the tablet, portrait and landscape: onboarding → the wall → Settings/You/Explore laid out for the format, not the phone layout stretched.
Read: `_6.0` §5 row L2e + §4.2 rows M2a, M2b + §4.6 (event list) + §9 Privacy; `proj_guides/_6.15_Foundation_Review/J_lab_readiness.md` §1, §6, §7, §8, §9, §10 (first row); `D_lab_features.md` §2.2; `screen/device.js`; `services/*`, `feedback/*`, `screen/*`, `phone/*`; Lab `README.md`.
Build (mark each item's Unity path):
1. **Formats first (the hole J found):** the shell screens (onboarding/Choose, the main AR screen + action bar, Explore, You, Settings, Help, the card as side sheet, notices dock, Mini player) designed for tablet portrait, tablet landscape and phone landscape. One layout rule set on tokens (breakpoints as data), no per-screen hacks. Prints × 4 formats × Premium/Playful (light) + one dark per format. A test: no clipped words, taps ≥ 44 pt, nothing under the safe areas, in the 4 formats.
2. **One manager for everything unprompted** (Unity: Services `UnpromptedRule` + registry): every system notice and every offer of J §9 (34 rows) registers kind, priority, pacing; system notices first, an offer waits; one at a time; Editor rows on the owner nodes + one read-only list. Console scene: fire several at once.
3. **The study's instruments:** readable session id + version in Help and about; the event list v1 emitted (session, profile change, card open/close + dwell, tour, route, time, search, AR states stand-in, frame time stand-in); the outbox as a per-session file (download in the Lab; Unity: JSON lines); consent wording (PT + EN, "tu"), guardian consent + the child's assent screens, the path without consent (nothing recorded, no feature off); the adaptation on/off developer switch recorded at session start; researcher tools on the Preview strip (condition, mark, lock).
4. **Camera ask + its denied path;** the camera line reworded (what a photo, a clip, a question about the view do).
5. **States:** empty, loading, failed, offline on the kit's state component, printed; packs: storage full + resume; weak-Wi-Fi form of live voice; battery saver + a call interrupting the audio: one line each.
6. **Cues:** the rise tick, the earcons, the mascot's knock registered as cues; the mix as one table (one ducking rule).
7. **Tab 9 Publish view + the "+ New wall" popup** in the Lab (L2d left dimmed lines): a read-only view generated from the rows' `check`; the popup with real-click tests per button; prints.
8. From L2d: `D.wall.labelNumbers` NO EFFECT (fix or mark with the reason); test13d's 3 reds (the test's sequence).
Contrast: every look change passes test15k, sunlit wall included.
TEST PLAN: baseline none. Tier Feature: the test files of the items touched + a new `test15q` [formats] [unprompted] [instruments] with a MUTATE twin + test15k, test15p, test10x, test10y, `runtest8.ps1 -tabs app,publish`. Heavy lock for every run. ≤ 20 min first runs (reruns of reds apart).
Stop when: 1-8 built, prints saved (`design_review/l2e/`), a PT-PT OK page with the prints (`design_review/l2e_ok.html`), feature tests green. Budget stop: 1, 2, 3; hand off the rest in order.
Docs: `PROTOTYPE_STRUCTURE.md`, `SCREENS_MAP.md`, `STATE_MAP.md`, module headers, index rows (`render_index.py --check`).
Out: Unity code; publishing; paid calls. Git: none.
WORKER MODEL: Opus + high (layout design in 4 formats, a new shared manager on settled Lab patterns). SUBAGENTS: at most one (mechanical registrations, Sonnet + medium).
Report extras: the formats table (screen × format: designed / stretched); the manager's registry; the event list; each item's Unity path.
System notes: no.

## `And now: Unity block T1b -- Limpeza dos testes · the scene once per fixture, waits on conditions, a Feature handle per domain`
GATE: Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Lab rounds run beside you on Lab paths. Commit nothing. Current commit: 4eb2c30 (CORE green; F0a, F0a2, F0a3 in).
**Heavy lock:** `C:/Users/franc/AppData/Local/Temp/ts_heavy.lock`; `owner.txt` = lane + tier + what + start time; never under `timeout`. A run needs ≥ 1.5 GB available, checked in the run step. Before every run: `EditorAutomation.Preflight()` (skill `unity-test-run` §1).
Goal: `_Test_Suite_3.md` §9 F5 + F6, as designed in the T1 hand-off (`proj_guides/__night_diary.md` is not the source; the design is in `_Test_Suite_3.md` §9 and below). Test files and test helpers only; no runtime code. Every guarantee kept.
Replaces: per-test scene load in `SearchSceneFixture` and the gallery fixtures (migrated to once per fixture + a per-test reset, behind a per-fixture opt-in until each fixture has run green; the old path deleted when the last fixture has moved); fixed sleeps `Wait(0.8f)` / `Settle(x)` (migrated to until-still / until-settled with a cap; the fixed forms deleted where replaced).
First open: nothing visible changes; the same tests, the same names, shorter runs.
Read: `_Test_Suite_3.md` (all), skills `test-suite-review`, `unity-test-run`, `unity-playmode-fixture`; `.clinerules/40-testing.md` §3; `TestKit/PlayMode/*` (`SearchSceneFixture`, `CardTestInput`, `TestWall`, `IsolatedVisitorState`); `StaticState.cs`; `DOMAIN_TEMPLATE.md`.
Build:
1. **F5 measure first:** one fixture's set-up and tear-down cost (PoiCardSceneTests: fastest test 2.18 s ≈ 2.1 s of scene), written in the report before any change.
2. **F5 scene once per fixture:** `[UnityOneTimeSetUp]` scene load + a per-test reset: `SelectionEventBus.ResetState`, the config snapshot restored through the live-push entry, a new `IsolatedVisitorState` and a rebuilt `Card.State` / `Card.Events`, `ThemeController` mode, the mock camera's pose and FOV, `ARZoomState`, `StatusRamp` / `MarkerHierarchyResolver` (through `StaticState` where it owns them), objects a test added destroyed. Reuse `StaticState` and the F0a2 guards; no second list of statics.
3. **The leak guard:** a state digest before and after each test (selection, card stop, theme, camera, visitor state keys, scene object count); a difference fails that test by name. Planted case: a test that leaves a selection is reported.
4. **Roll-out per fixture, opt-in:** PoiCardScene first, then the other wall-scene fixtures, then the gallery fixtures; each fixture runs green alone before the next; a fixture that cannot share its scene (it changes scene-level state it cannot reset) stays per-test with the reason in a comment.
5. **F6 condition waits:** `SearchSceneFixture`'s set-up `Wait(0.8f)` → until the wall is ready (capped); `CardTestInput.Settle(x)` (572 call sites) → `UntilStill` / `UntilSettled` with a cap = the old fixed time (never slower than today, never flakier: on timeout fail with what was still moving); the `Open` helpers; Search / LOD `Wait()`. Measure NavBar + PoiCardScene before and after.
6. **A Feature handle per domain:** `[Category("<Domain>")]` on fixtures (Card, Wall, WallTime, Find, Guide, Services, PoiEditor, AppShell), so a Feature run is `category_names: ["<Domain>"]`; `40` §3 + `unity-test-run` name it (proposed lines in the report).
7. **Quarantine entries name their block:** each `[Ignore]` reason ends with its block (the card's 27 → M2b "the card onto the global tokens"; the 4 "after the pilot" → M12a; the rest named); a guard: an `[Ignore]` without a block name fails.
TEST PLAN:
- Baseline: none (4eb2c30 green).
- Tier Feature per fixture moved (named), ≤ 10 min per run. After F5: one CORE. After F6: one CORE. Shared ground.
- No FULL: the Architect runs it at night and compares with 41.9 min (PlayMode 920 pass, 225 ignored).
- Never widen on your own.
Stop when: 1-7 done, per-fixture times before/after in the report, both COREs green, `_Test_Suite_3.md` §10 "measured" filled. Budget stop: 1-4, then 5 on NavBar + PoiCardScene only; hand off the rest.
Docs: `_Test_Suite_3.md` §10; `unity-test-run` §5 times (proposed lines, the Architect applies); `DOMAIN_TEMPLATE.md` if a test step changes.
Out: runtime code; Lab; device builds. Paid calls: none. Git: none.
WORKER MODEL: Opus + high (shared test ground on a written design). SUBAGENTS: none in Unity.
Report extras: the fixtures moved / kept per-test with reasons; times before → after per fixture, CORE and the FULL estimate; flakes seen.
System notes: yes.
