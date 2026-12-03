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

## `And now: Unity block M2bE -- AppShell · A entrada nova (do Lab L3g/L3h)`
Brief: `_6.15_Foundation_Review/M2b_brief.md`, sections "Shared by every part" and "And now: Unity block M2bE". No plan gate; the developer approved the flow (2026-12-03). Heavy lock: packet §4 rule (a Lab round shares it). Commit nothing. Never write `EditorIndex.json` (report the `builtBlocks` line); never touch Lab or kit files.
**Launch facts (2026-12-03; they win over the brief):**
- HEAD e4add2a: M3a parts 1-4 committed (Wall kit placed, `WallMarkerStyle`, live places). CORE today: PlayMode 93/0; EditMode red only `EditorRowBindingTests.TheRealTree_…` and `StartEditorTests` ×2 (the L3g index rows your step 1 binds).
- Lab L3h is STILL RUNNING (the child's pages in the new form, the child path's Playful + Fun presets, a guardian line "Para menores de 13 anos, és tu quem decide.", flow fixes F18 `gdCamBack` → `arStartSession`, F19 `gdCamLater` routes like `gdCamOffGo`, F20 the panel re-run keeps the Entry answer, F21 "sem câmara" kept across relaunch). Order: steps 0, 1, 2, 3, 5, 6 first; before step 4's child pages and step 7, check `git log --oneline -5` for an "L3h" commit and port from it; if it is not in yet, build from L3g and list what L3h changes for a follow-up.
- Kit K5 (7d347b3) predates F18-F21: port those from the Lab, not the kit.
- The Wall kit's AR states (`nocam` state, the 1.8 s "finding") are not in `_6.9` yet: build the panel's AR side from the Lab's `world/ar-states.js` in AppShell / the existing AR host; name the Wall-side rule for M3c.
- Azu's lines are rendered (60da4f0): `voicebench/out/azure-ryan-duarte` (keys `gd_pg_hello` framework + Lisbon wall, `gd_pg_ask`); Unity reads them through `VoicePackLoader` (check how the Lab's sets reach Unity's packs; if they do not yet, the caption shows and the report says so).
- Model ladder: you are Opus; helpers Sonnet + medium (never Fable). Budget ~400 k; stop order in the brief.
- Report paths list: `C:/Users/franc/AppData/Local/Temp/claude/40339de5183b80ad/2bab6f8c-33fb-4cd2-9e78-7d5d95377279/scratchpad/m2be/paths.txt`.
