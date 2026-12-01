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

## `And now: Lab round L2c -- Services and the app shell · L2's hand-off (M2 ready)`
GATE: Lab. Branch: `unity/m2-services` (Lab paths + `EditorIndex.json`). Starts after L2b is committed (one builder in `src/`).
Goal: every M2 item decided in the Lab, so Unity M2 starts with nothing open (Lab ahead of Unity, `__AI_Architect.md` §5).
Read:
- `_6.0` §5 rows L2, L2c and §4 row M2;
- `proj_guides/_6.12_Plan_Audit/E_config_design_system.md` §3 (item lists), `F_config_domains.md` (M2 domains);
- `editor/kit.js` (`itemList`), `screen/router.js` (`actionDef`), `phone/feedback.js`;
- `proj_guides/_6.13_*_Kit/` PORT_MAP (the Unity names M2 will use);
- Lab `README.md`.
Already in Unity (M2.0b), so match it: `UiCueService` + `IHaptics`; `ItemListField` drawer (pick, move, remove, + Add, warnings, never locks); actions registry boot; `app/design.json` (theme, bright light, Reduce Motion, cues).
Build (in order; mark each item's Unity path):
1. **(i) Action bar** on `actionDef` + one item list (the kit's `itemList`); cap + warning, never a lock.
2. **(k) Onboarding, Settings, Explore lists** as item lists on the same kit (one pattern, three hosts).
3. **(j) Guidance buttons** picked from the action registry, not hard-coded.
4. **(a) Mini player** in the guide's Mini slot: one print per look (4) + its Editor row.
5. **(l) Offline forms registry** + the "Without a network" state: what each screen shows offline; one row per form.
6. **(m) Haptics and sound out of `D.card`** into the app's cue settings (the Unity `app_design.cues` shape); 1.4 Sound row refers to 1.2.5 cues. Settings › Sound and motion: Sounds (cues, scenes, place sound; never the guide or haptics) + Vibration (haptics) as decided.
7. **(n) Audience and depth traits** on 1.1 (Expert/Fun + Depth = content, never looks).
8. **(e) `_4.12` refresh** + one bulk OK page (a row per decided item, PT-PT, prints).
9. **(o) `render_index.py`** checks that every row's data key exists in `D` (a missing key = a named error).
10. **Playful weight check (from Unity M2.0c):** measure the Fredoka "l" stem in px on the `ds_approve` sheet at 28/56/112 px (ink across a row). Unity measures 4.17 / 8.27 / 16.55 px. Report both; > 5 % heavier in the Lab = gamma blending, say so.
11. **test13d (from L2b):** the wake works now; still red: a 5th door (`route:theme:architecture`) vs the test's 4, [continue], [ambient] (the offer never comes since L2), [marks] (needs ambient). Fix the cause or the stale expectation; say which.
Contrast: every look change passes test15k [contrast], sunlit wall included.
TEST PLAN:
- Baseline: none.
- Tier Feature: the test files of the items touched + test15k, test10x, test10y, test13d, `runtest8.ps1 -tabs app`; console scenes for each new flow.
- Heavy lock for every run. ≤ 20 min first runs (reruns of reds reported apart).
Stop when: 1-11 built, rows in the index, feature tests green. Budget stop: 1-5, hand off the rest.
Docs: `PROTOTYPE_STRUCTURE.md` rows, module headers (≤ 15-word line 1), `EditorIndex.json` rows (`render_index.py --check`).
Out: Unity; publishing; paid calls. Git: none.
WORKER MODEL: Opus + high. SUBAGENTS: at most one, for mechanical item-list migrations (Sonnet + medium).
Report extras: items done vs handed off; each item's Unity path; index changes; the M2 brief's open points (should be none).
System notes: no.

## `And now: Unity block T1 -- Limpeza dos testes · CORE ~6 min, FULL ~26 min, every guarantee kept`
GATE: Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Lab L2b/L2c run beside you on Lab paths. Commit nothing.
**Heavy lock:** `C:/Users/franc/AppData/Local/Temp/ts_heavy.lock`; `owner.txt` = lane + tier + what + start time. A run needs ≥ 1.5 GB available (`\Memory\Available MBytes`); under that, wait. Import workers 1 desired / 0 standby: leave them.
Goal: the audit `proj_guides/_Test_Suite_3.md` §9 chunks F1-F6, in its order. Test files only, plus the test helpers; no runtime code.
Read: `_Test_Suite_3.md` (all), skill `test-suite-review`, `unity-test-run`, `unity-playmode-fixture`; `.clinerules/40-testing.md` §3.
Decided (developer 2026-12-01: "os testes antigos já foram bem limpos... CORE com o que é realmente necessário"):
- CORE = `category_names: ["Core"]` PlayMode (the critical path only, method / TestCase tags) + the full EditMode suite (every guard).
- NavBar walk: bottom bar only, one case; screenshots behind `TestEvidence/NavBar/RENDERS`.
- Cards container: kept → gallery cases (the M2 card restyle follows the Lab).
- Every removal names the test that keeps its guarantee (proof per removal), or says "obsolete because ...".
Build (order from §9):
1. **F1 CORE re-aim:** the 15 class-level `Core` tags → method / TestCase level per §7; `_Test_Suite_1.md` §3 + `unity-test-run` §5 times updated.
2. **F4 duplicates + obsolete:** §6 table; fold scene-only asserts into the seam tests first; HeroMeasure flag + gate before set-up.
3. **F2 NavBar walk** + **F3 matrices → one case per behaviour** (PageChrome, Story, Hero, Sections, Locate, ShowAfterReading, Effects).
4. **F5 scene once per fixture:** measure one fixture's set-up first; `[UnityOneTimeSetUp]` load + per-test reset + a guard that state does not leak; wall + gallery fixtures.
5. **F6 condition waits:** `Settle(x)` → until-still with a cap; the `Open` helpers; set-up `Wait(0.8f)`; measure NavBar + PoiCardScene before/after.
TEST PLAN:
- Baseline: none (0dab6ad is green: CORE PlayMode + full EditMode at M2.0b, M2.0c Feature).
- Tier Feature per chunk: the fixtures that chunk edits (named), ≤ 10 min per run.
- F1 ends with one CORE (to measure it). F5/F6 are shared ground: one CORE at the end. No FULL: the Architect runs it at night and compares totals.
- Never widen on your own.
Stop when: F1-F6 done, CORE ≤ 6 min measured, the removals table with proofs, Feature + CORE green. Budget stop: F1 + F4 + F2, hand off the rest.
Docs: `_Test_Suite_3.md` §10 "measured" column; `40` §3 times if they move.
Out: runtime code; Lab; device builds. Paid calls: none. Git: none.
WORKER MODEL: Opus + high. SUBAGENTS: none in Unity.
Report extras: the removals table (test → kept by / obsolete because); CORE and per-fixture times before/after; skipped count before/after.
System notes: yes.
