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
- **Per step:** implement → compile → **visual walk** (skill `visual-check` §1: every action, variant, format and Editor row printed and judged as design; fixed until good; its table in the report) → automatic tests (`40` §1) → learning note (§7). No test run before the walk is good.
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

## `And now: Unity block M2bE (part 2) -- AppShell · A entrada nova: o painel da câmara, as duas páginas de escolhas, a voz do Azu, o movimento, a volta visual completa`
Brief: `_6.15_Foundation_Review/M2b_brief.md` section M2bE (steps 5-8 + LOOK). No plan gate; the developer approved the flow. Heavy lock: packet §4 rule (a Lab round shares it). Commit nothing. Never write `EditorIndex.json`; never touch Lab or kit files.
**Hand-off from part 1 (b5db30d; it wins over the brief):** rules (kit K5 + L3h F18-F21, re-exported `LabAppShellFixture` from 1bb4a17), Start without button (Hold + Ready), consent two lists + positive Yes same size + guardian's why line + child presets (`ChildPathPresets`), Azu's welcome with two ways (no voice yet), camera buttons (Turn on / Continue without; refused: Continue with the photo / Open Settings), `--ts-positive` tokens, `TsButton` kind `positive`. CORE ran in part 1 (PlayMode 93/0, EditMode green after 2 fixes): rounds since CORE = 0. Interim: `ChooseView` draws only Style, Audience, Length (`AppLaunchHost.DrawnQuestions`).
Steps, in order:
1. **Step 7, the camera panel over the wall's photo** (Lab: `guidance/present.js/.css` panel, `world/ar-states.js`, prints `design_review/l3g/panel*.jpg`, `refused.jpg`, `nocam.jpg`): a panel rising over the flat wall (not a full page); the viewfinder demo; "A parede numa foto · Ligar a câmara" mark on the flat wall (reopens the panel, `CamAgain`); while the panel is up the wall's pointers and the ✦ are hidden; Allow → finding (corners, 1.8 s as the Lab) → found → the wall wakes; Guia-me → the tour starts with no doors; Por minha conta → Azu's look line. The AR states live in AppShell / the existing AR host for now; name the Wall-side rule for M3c.
2. **Step 5, two choice pages:** O teu estilo (Style, Light/Dark, Text size, with the live preview card; the page restyles at each tap; preview beside the title in landscape, a low 16/5 band on a portrait phone) and A tua visita (audience, language; depth / interests only when asked at the start); Skip keeps the defaults and goes to Azu. Remove the `DrawnQuestions` interim.
3. **Step 6, Azu's voice:** his line and question play from the rendered pack (`voicebench/out/azure-ryan-duarte`, keys `gd_pg_hello` framework + Lisbon wall, `gd_pg_ask`) through `VoicePackLoader`; the caption follows the word times. If the Lab's sets do not reach Unity's packs yet, find the step that brings them (M5a may own it): build only the bridge for these lines, or show the caption and name the gap.
4. **Step 8, motion:** each screen fades over the next; the panel rises first, then its parts, buttons last; the ways cards from opposite sides; all cut under Reduce Motion; stagger by `--ts-stagger`.
5. **The full walk in REAL frames** (Game view at the format's size, not the gallery: part 1's gallery prints read at half the Lab's size): Start, consent, guardian, assent, More, look, visit, Azu, panel, refused, no-camera mark, finding / found × Premium light / dark, Playful light / dark × phone portrait, phone landscape, tablet portrait, tablet landscape; text S / M / XL on consent, look and Azu; PT and EN; each button pressed; entrance frames ≤ 60 ms; the bound Editor rows (1.3.2 Start "Holds at least", Layout "Two pages", Ask light or dark, Ask the text size, Ask the language; 1.3.4 "Without the camera") each changed with its effect printed; side by side with the Lab's prints (`design_review/l3g/`). Reprint part 1's unreprinted fixes (consent marks, chip, Azu's question).
6. Tests: FEATURE only (no CORE: it ran in part 1): the entry's EditMode fixtures and scene tests; each new test seen red once on a planted break (part 1's new EditMode tests too: `StartHandsOver_…`, `TheWelcome_…`, `GuideMe_…`, `ContinueWithoutCamera_…` ×2, `AChildsYes_…`).
Stop order: 1 → 2 → 5 → 3 → 4 → 6. Budget ~350 k.
Report: round-close; the walk table (every row above); runs with times; path list in `C:/Users/franc/AppData/Local/Temp/claude/40339de5183b80ad/2bab6f8c-33fb-4cd2-9e78-7d5d95377279/scratchpad/m2be2/paths.txt`; the `builtBlocks` line for M2bE + the `EditorPartRegistryTests.cs:41` pin (you may edit the test pin; the Architect edits the index); one-line commit message.
