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
4. **Decisions:** (a) taken (clear winner); (b) real trade-offs → take the recommendation, log the question (§5). Start ACT.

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
- One heavy run; FULL/build only with > 3 GB free; never build during a test run.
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

## `And now: Lab round L2 -- Services and the app shell · the M2 Lab list, plus the L1c hand-off`
GATE: Lab. Branch: `unity/m2-services` (Lab paths + `EditorIndex.json`).
Goal: every M2 item is decided in the Lab before Unity M2, on the design system L1b/L1c built.
Read:
- `_6.0` §5, row L2 (the list) and §4 row M2;
- `proj_guides/_6.12_Plan_Audit/E_config_design_system.md` §3 (item lists);
- `F_config_domains.md` (the M2 domains);
- the last two entries of `proj_guides/__night_diary.md`;
- Lab `README.md`.
Build:
1. **The L1c hand-off:**
   - the Navigation bar as one shared component (card + action bar; its family and options on 1.2.4);
   - `pointer` and `card` as kit components (`world/pointing.js`; On tap, Tile and the summary card on Panel). Their index status becomes built.
2. **Seen in the L1c prints:** the guide's offer never shows while the On-tap panel is open. It waits until the panel closes, or until the card opens and takes its place.
3. **Index:**
   - rename 1.2.5 "Motion and cues";
   - 1.4's Cues row says the six UI cues are on 1.2.5.
4. **The `_6.0` §5 L2 list**, in its order. Mark the Unity path of each item.
5. **The guide offer's words:** at most 14 words. Write the new line; do not render it (the Architect renders voice lines).
Contrast: every look change passes test15k [contrast], including the sunlit wall.
TEST PLAN:
- Baseline: none.
- Tier Feature: the test files of the items you touch, plus test15k, test10x, test10y and `runtest8.ps1 -tabs app`.
- Console scenes for each new flow.
- ≤ 20 min of tests.
- test10g is broken (a stale `Theme.default.uss` path since M0b): fix its path, or report it.
Stop when: 1-5 are built and the feature tests are green. Budget stop: 1-3 plus the first half of 4; hand off the rest.
Docs: `PROTOTYPE_STRUCTURE.md` rows, module headers (≤ 15-word line 1).
Out: Unity; publishing; paid calls (voice lines included). Git: none.
WORKER MODEL: Opus + high. SUBAGENTS: at most one, for mechanical item-list migrations (Sonnet + medium).
Report extras:
- items done vs handed off;
- index changes;
- the new guide line's words.
System notes: yes (4-5 rounds since the last).

## `And now: Unity block M2.0 -- Design system · theme, kit, motion, gallery, entry screens`
GATE: Unity. Branch: `unity/m2-services` (Unity is open: never switch branches). A Lab round (L2) runs beside you on Lab paths. Commit nothing; stage nothing.
**Heavy lock (both lanes):** before any test run (Unity run_tests, DeviceBuild, Lab browser tests), take the lock with `mkdir C:/Users/franc/AppData/Local/Temp/ts_heavy.lock` (it fails if held: wait on it with a background check; do not poll get_test_job), write your name into `owner.txt` inside it, and `rm -rf` it right after the run. A lock older than 90 minutes is stale: report it, then take it. Compiles and the Editor itself are not runs.
Goal: the approved design (L1b f753e6a + L1c 91b99ab, the developer's OK 2026-12-01 on https://claude.ai/artifact/Kg2CsXTb97kVx25obkx9Tt) lives in Unity as data plus one generated sheet, a component kit, motion presets, the entry screens and a gallery, before the rest of M2.
Read:
- `ctx.py Services` (the Services.Ui focus);
- `_6.0` §4 row M2.0 and the design-system notes in §5;
- the kits `proj_guides/_6.13_Design_System_Kit/` (README, PORT_MAP: what goes where) and `_6.8_M2_Services_Kit/`. The M2.0 parts it reuses: `ScopeCell`, `ScopeField`, `ProfileValues`, `MotionRule`, `TextStepRule`, `EffectForm`. Place them now, as the M2 kit says; never a copy.
- `_7.0_Domain_Briefings/M2_design_system.md` §5-§6;
- the prints in `proj_guides/_7.0_Domain_Briefings/M2_page/prints/m20/` (the reference look);
- the Lab sources the kit names (theme.js, shapes.js, motion.js, components/*).
Editor nodes: App › 1.2.1-1.2.6 (Looks, Tokens, Primitives, Components, Motion and cues, Tools) and their `EditorIndex.json` parts. Required-drawer rule: block "M2.0" parts get drawers; the rest stay planned.
Build (each step: compiles, tests, a print vs the Lab print):
1. **Place the kits:** `_6.13` and the `_6.8` parts it needs, at the README §1 paths and assemblies. All kit EditMode tests green in Unity.
2. **Theme data and the sheet:**
   - the ThemeAsset holds the 4 cells, 15 knobs, the `sun` state, text steps, Reduced/Cut sets;
   - the generator writes ONE USS sheet (root classes style × mode × knob × state);
   - `ThemeController` swaps root classes;
   - a Lab → Unity parity test from the kit fixture.
3. **Assets:**
   - Fredoka, plus the Fraunces static cuts (144 Light, 144 SemiBold, 72 SemiBold, Italic) as SDF;
   - the line icon set;
   - Playful's 34 frames as 9-slice sprites; the button sprites without the 42 % shine.
   - Licences are warnings until publish.
4. **Primitives:**
   - `TsMaskedImage`, a UI Shader Graph with `_Motif`, `_ArchRise`, `_Scrim*`, `_Reveal`;
   - the RoughFrame spike: Painter2D in `generateVisualContent`, rebuilt on resize, with the tail. Report AA and the frame cost;
   - glass = the dense tint.
5. **Components:**
   - the 23 views + the 7 card parts on the kit (M1's views restyled);
   - the three label families (≥ 2 of ground / face / shape; a test like the Lab's test15k [families]);
   - role colours, lips and press (70/220 ms), the focus ring.
6. **Motion and cues:**
   - `UiMotion` with the 9 presets: the kit's `exit_fade` maps to the Lab's `exit`; the pivot is an argument. Calm, Reduced and Still per the kit;
   - `UiCueService` with the 6 cues (PlayOneShot), from the Lab's draft WAVs in `proj_guides/_4.2_TileStories_Lab/sfx/ui/`;
   - haptics: name the native plugin options and their licences, with a recommendation; do not add a plugin in this block.
7. **Actions and lists:**
   - `ActionRegistry` + `ActionDef`/`ItemRef` in Services.Ui;
   - the `ItemListField` drawer (pick, ↑↓, +/−, ⚠ unknown or over the cap; warns, never locks).
8. **Bright light:**
   - `BrightLightRule` (Auto/Off, threshold 0.8) sets `ts-sun-bright`;
   - verify `ARCameraFrameEventArgs.lightEstimation.averageBrightness` in Unity 6.3 / AR Foundation with `unity_reflect`/`unity_docs`, and name the fallback if it is null.
9. **ComponentGallery scene:** every component × 4 looks × states. Then the entry screens: Start, Hello › Choose, consent, Settings.
10. **Guard:** `UiKitGuardTests` goes red on one inserted literal colour or size (the kit's LiteralGuardSpec).
11. **Editor:** drawers for the M2.0 parts on 1.2.x (the editor-rows skill). Undo and live push.
LOOK: prints of the gallery and the entry screens × 4 looks × 4 formats, side by side with the Lab's `m20/` prints. Name each difference: fixed, or a Unity limit with its reason.
TEST PLAN:
- Baseline: CORE once at the start, under the lock.
- Tier Feature per step (the new EditMode fixtures, the parity test, the guard, the family test). Then CORE at the end, ≤ 15 min.
- No FULL in this block; the Architect runs it at night.
Stop when:
- 1-11 are built;
- the prints match or each difference is named;
- Feature + CORE are green;
- `ctx.py --check` has no new findings.
Budget stop: 1-5 + 9 first (the look is the deliverable); hand off the rest.
Docs: `DOMAINS.md` rows; module headers (≤ 15-word line 1); the kit README "placed" notes.
Out: On tap and the wall (M3; an On-tap exploration runs separately); publishing; device builds. Paid calls: none. Git: none.
WORKER MODEL: Opus + high, because it is a new owner across theme, shaders and UI Toolkit, with visual parity.
SUBAGENTS: none in Unity (single owner); at most one read-only (Sonnet + medium) for the asset inventory.
Report extras:
- the parity test result (tokens matched / differing);
- the Unity limits found;
- the RoughFrame frame cost;
- the haptics options;
- the prints list.
System notes: no.
