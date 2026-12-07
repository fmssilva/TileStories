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
- **Decisions first, ticked:** the brief names your domain files in `_4.2_TileStories_Lab/design_review/decisions/` (one small domain each; every decision one line with an ID and `[ ]`). Read them whole before planning, plus the neighbours' IDs they link.
  - The plan returns the checklist: every ID of those files with `[x] applied` / `[x] kept as is` / `[x] N/A: why` / `[!] conflicts: why`. A missing ID = the plan goes back. The report repeats it with the print or test that shows each applied ID.
  - Never re-decide, revive a «Rejeitado» line or contradict one; a better idea → an option on the page, next to the decided one.
  - A decision you take or the developer gives → a new ID line in its domain file the same round (never only in code comments or a page).
- **Tests = exactly the TEST PLAN.** Never widen on your own. **CORE and FULL are forbidden to workers** (a whole EditMode run, `run_tests --core`, a whole-tab Lab sweep beyond the named tabs all count); only the Architect orders them, by name in the brief. No extra suites. A reason to widen → write it in the report (the Architect decides). Each run in the report: tier, what, time.

## 3. STEP 1 · Plan (concise; goes in the report)
1. **Audit disk** for every file touched; summaries are unverified.
2. **Search** (`--find`, 2 wordings + grep) per new type/file/mechanism; list queries.
   - **Existing behaviour first (every round):**
     - Search by what the feature does, not only by the brief's names. Read the domain's module headers (Lab: `PROTOTYPE_STRUCTURE.md`, `STATE_MAP.md`, each file's top comment; Unity: ctx.py).
     - A mechanism the brief proposes, even from the Architect or the developer, is a hypothesis: check it against the code. If the behaviour already exists → extend it and say so; never a second mechanism.
     - Report per step: "existing: <owner path + its rule>" or "none found: <queries>".
     - E.g. "a route stop tells 2-3 steps" was planned while route-plan.js already fills the time by block importance + place rank.
   - **Duplication audit (every round, Lab and Unity):** list every place the feature, element, function or component already lives (e.g. search, the Settings page, markers, top bar). One owner each; duplicates or split responsibilities → a merge/delete step first in the plan. Report: 'one home confirmed' per element, with paths.
3. **Per step:**
   - WHAT: behaviour + acceptance;
   - WHERE: folder (from ctx.py); Editor node per row; no fitting node → proposed index change, never invented;
   - HOW: the pattern followed. New owner/service/pattern not decided by brief or kit → skill `domain-planning` "Options";
   - LOOK: prints + what good means;
   - TESTS: the layers needed (`40` §2); real fixtures, real input.
4. **Decisions:** (a) taken (clear winner); (b) real trade-offs → take the recommendation, log the question (§5).
5. **Plan gate** (every round but fix rounds): the plan opens with the base it starts from (what exists: code, Editor rows, options, pages, with paths), then the decisions checklist, then the steps; hand it back and wait for the Architect's go. With it, five answers: what existing model/rows/code does this replace or sit beside, and what happens to each (migrated | merged | deleted); what in the brief is ambiguous; what the developer sees first at the default, fresh state; which acceptance is not testable; what is missing. On the go: ACT.

## 4. STEP 2 · Act
- **Tracker:** plan → `__curr_plan_tracker.md` (replace the last); tick as you go.
- **Scope lock** (`00` §3). Ideas outside it → `__mixed_TODOs.md`.
- **`___todo.md`** items the brief names: [DONE] only when built, seen, tested (keep CRLF).
- **Per step:** implement → compile → **visual walk** (skill `visual-check` §1; its table in the report) → automatic tests (`40` §1) → learning note (§7). No test run before the walk is good. The walk (the developer, 2026-12-03):
  - **a) Design + UX:** the bar in `30` §3 (look, motion, UX heuristics, glass and contrast); references `proj_guides/design_examples/`. Print every important detail along every action a visitor can take in the feature; judge each part in Premium / Playful × light / dark × text S / M / L × PT / EN × Expert / Fun × phone / tablet × portrait / landscape. **Lab: two stages** (`lab-round` §1): Base (phone portrait, Premium + Playful, light, EN, M) until the developer approves, then the variants.
  - **b) Editor:** each config row changed gives the right result in the app; a sound hierarchy (inner configs never change the main ones); every good config offered, none irrelevant; domain-centric, no inner component or label outside its container.
  - An ugly print blocks: fix it and go on.
  - Tests: the feature's own and its edge cases; ask whether a CORE test another change may affect needs checking now (name it), else CORE waits for its 4-5-round turn.
- **Addendum mid-round** (SendMessage from the Architect): re-plan its part, keep going, list it in the report.
- **Heavy lock** (`%TEMP%/ts_heavy.lock`, shared by every lane): take and release in one guarded block (`if mkdir "$L"; then … ; rm -rf "$L"; fi`): never a bare `rm -rf` after a `mkdir` that may have failed (it deletes another lane's lock). `owner.txt` = lane | tier | what | time. Hold it only while a build, run, capture or index write runs. After releasing, wait 10 s before re-taking. Waiting: poll every 1-2 s, one waiter, give up at 8 min, retry later.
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
- **Unity open > 12 h** (`Get-Process Unity` StartTime) before a heavy run → restart it first (window fixtures slow down 2× in an old session).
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

## `And now: Lab round L3h -- A entrada repensada (fecho) · prints por abrir, páginas da criança, test9l`
GATE: Lab. `python build.py` at 0. Heavy lock `%TEMP%/ts_heavy.lock` (packet §4 rule; a Unity builder shares it: take it per batch, release between batches, 10 s after releasing; wait with one `run_in_background` job). Commit nothing. Design before tests (skill `visual-check` §1). No new features.
Goal: L3g's new entry (committed baa97f6; its report facts below) is fully seen and its tests are green, so Unity can build it next.
L3g in one line: Start (no button, holds ≥ 1.2 s) → consent as two lists (Yes green on the right, same size as No) → O teu estilo (look + live preview) → A tua visita (audience, language) → Azu's welcome (Guia-me / Por minha conta) → the wall's photo with the camera panel (Ligar a câmara / Continuar sem câmara; refused → Continuar com a foto / Abrir Definições; no-camera mark reopens it) → Allow → finding → found → tour or look line. Prints `_4.2_TileStories_Lab/design_review/l3g/`, OK page `design_review/l3g_ok.html`, scratch tools `C:/Users/franc/AppData/Local/Temp/claude/40339de5183b80ad/2bab6f8c-33fb-4cd2-9e78-7d5d95377279/scratchpad/l3g/` (lock runner, print states, OK page generator: reuse).
Build (in order; each: print → open → judge → fix → reprint):
1. **Reprint and open** every L3g sheet fixed but not reprinted: `start`, `consent` (Playful Yes green), `look` (phone-landscape preview overflow, tablet-landscape preview height), `visit`, `hello`, `panel` (tablet-landscape padding). Open the never-opened ones: `picks`, `panel_ask`, `refused`, `flow_y`, `flow_l`. 4 looks × 4 formats; good = nothing cut, foot buttons on screen, one focal point, words ≥ 4.5:1 on real pixels.
2. **Batch C (never printed):** the guardian's consent, the child's assent, More (privacy), consent in study mode, in the new two-list form; 4 looks × 4 formats. Text size on tablet portrait: the consent's lists read small: apply the format's type factor if under the phone's apparent size.
3. **test9l** pins the old flow (Hello first, Show me how, Skip-all, Try again, Explore): rewrite it on the new order (the `gd8_*` scenes are already updated); each changed check seen red once on a planted break.
4. **test10x** (Editor tree / index parity) with the three new 1.3.2 rows and 1.3.4 "Without the camera"; `render_index.py --check` 0. The hand-edited `counts.rows` / `counts.decided` in `EditorIndex.json`: regenerate them the normal way (never by hand) and confirm the same numbers. Do NOT stage or edit `proj_guides/_6.1_Editor_Index/render_index.py` beyond what the render needs (a Unity lane added `M3a`…`M3k` to `STRICT_BLOCKS`: keep it).
5. **Reds L3g left unexplained:** test11y [labels] "offOv", test11z [ontap] Media chooser, test11z [onb] rerun: new from L3g or older (compare with `git stash`-free means: run on a HEAD~1 copy under `%TEMP%`)? Fix if L3g's.
Then tests: `test15q`, `test9l`, `test10x`, `test11y`, `test11z`, `test13r`; first runs over 20 min accepted (name the times).
Stop when: 1-4 done; budget stop order 5 → 4 → 3 (never 1-2). Budget ~250 k.
Out: Unity files (except `EditorIndex.json` counts of step 4), paid media, new features.
Report: round-close + the walk table; the OK page updated (batch C added) in visitor order; exact paths; commit message.

## `And now: Unity block T3 -- Limpeza dos testes 3 · sobras do T2 + a biblioteca de símbolos órfã`
Skills `unity-test-run`, `unity-playmode-fixture`, `test-suite-review` (§ cheapest proof); `_Test_Suite_4.md` (T2, ad65ceb) lists the leftovers. Test files and test helpers, plus one asset delete. Heavy lock: packet §4 rule (a Lab round shares it; never start a run below 1.5 GB available). Commit nothing.
**Why now:** the night FULL (52f649b) took EditMode 13.9 min against T2's ~7 min, likely contention with the Lab lane, unproven. T2 left three slow spots.
1. **Measure EditMode alone first:** full EditMode with the lock held and no other heavy process (check `tasklist` for node/chrome test runners); name the time. If > 8 min, rank the top 10 fixtures from that XML before step 2.
2. **T2 leftovers:** Live Card and Story Editor fixed-frame waits (~10 s) → `PoiEditorWindowHost.UntilPlayShows(condition, cap)`; `LiveSyncFieldMatrixTests` loads the wall once per fixture, not per case (~4 s a case). Each change names the guarantee kept.
3. **Orphan delete:** `Apps/LivingRoom/Content/Symbols/Wall_IconLibrary.asset` (+ .meta) — unused since M3b part 3 (symbols load by Addressables address via `WallSymbolLibraries`). Prove no reference first: grep its GUID across `Assets/` and `ProjectSettings/`, and the Addressables groups. Any hit → stop and report, don't delete.
4. **`ScopeBarTests.WhileTheAppRuns…`:** green in the night full run (1 of 2); step 1's run is the 2nd proof. Red → find the leak (order dependence).
- Gates: Feature per change; full EditMode once after step 2 (time named) + PlayMode `Core` once. No FULL.
- Budget ~150 k. Stop order: 1 → 3 → 2 → 4. Report: round-close + times before/after.
- Report paths list: `C:/Users/franc/AppData/Local/Temp/claude/40339de5183b80ad/2bab6f8c-33fb-4cd2-9e78-7d5d95377279/scratchpad/t3/paths.txt`.
