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

## `And now: Lab round L1 -- PoiEditor index + Design system · the whole Editor, the kit finished`
GATE: Lab. Branch: `unity/m2-services` (Lab paths + `EditorIndex.json` only).
Goal:
- The Editor index holds the FINAL app: every tab, node and part. Each has a milestone and a shown status (built · planned · later · LAB). The Lab draws a planned node dimmed with its milestone.
- The design system is finished in the Lab before M2.0: every component is configurable from its own node, and every list is an item list over the one action registry.
Read: `proj_guides/_6.12_Plan_Audit/G_index_changes.md` (the spec, apply it all); `E_config_design_system.md` §2-§4; `_6.0` §5 row L1; `proj_guides/_7.0_Domain_Briefings/M2_design_system.md` §5-§6; Lab `README.md`, `PROTOTYPE_STRUCTURE.md`; `src/editor/tree.js`, `plan.js`, `kit.js`, `world-rows.js` (`wrTapList`), `src/components/*`, `src/core/theme.js`, `src/screen/router.js` (`actionDef`).
Editor nodes: all (index); 1.2 split; 1.3 On tap.
Build, in order:
1. **The index, from G.** Apply G §0-§6 to `TileStories/Assets/Framework/PoiEditor/EditorIndex.json`:
   - global legend, `itemList` kind, shown status;
   - all tabs and nodes;
   - the 1.2, 1.3 and 1.9 moves;
   - data keys;
   - the 6 M2 parts;
   - "Without a network";
   - the remap.

   Also add:
   - the last round's proposals: On tap's 3 lists + Placement, Line, Line at most; App-state notices under Toast and banner; Pointing default 2;
   - retire 2.7, 3.3.6 and 3.3.10 in the Lab.

   **Unity guard:**
   - keep every part id a Unity drawer registers (`grep -r "EditorPart(" TileStories/Assets`); keep M1 parts' block "M1";
   - a part a drawer covers that moves node keeps its id;
   - list in the report every id whose node changed.

   `python proj_guides/_6.1_Editor_Index/render_index.py` then `--check` OK. Settle G §4's 5 "confirm" keys by reading the code.
2. **The Lab tree follows the index.**
   - `tree.js` (ED_TABS, ED_NODES, ED_PLAN, TODO lines) matches the JSON. test10x / test10y green.
   - Every planned / later node is drawn as one dimmed line with its milestone. No node is missing.
3. **`itemList(path, scope, max)`**, one Editor helper generalising `wrTapList`:
   - add, remove, move; Action pick from `actionDef`; Icon; Words; a cap that warns and never locks.
   - On tap uses it.
   - The other lists in E §3 move onto it only where they are M2.0 (the rest are L2+). No list hand-rolls its own controls.
4. **Design system finish (`_6.0` L1):**
   - **Presets:** shared enter/exit presets Rise, Pop, Fade + exit Fade on motion tokens. Replace the ~31 local keyframes, or mark each kept one with why.
   - **Tokens:** a focus-ring token, applied to every focusable kit part. The Guide label's dark contrast ≥ 4.5:1.
   - **1.2 split:** Looks, Tokens (DEV: family accordions × cell), Primitives, Components, Motion, Lab tools.
   - **Each component's foldout:** Variants, Parts, States, Enter and exit.
   - **Kit additions:** the Navigation bar shared (card + action bar); Pointer and Card as kit components.
   - **Icons:** the 45 inline `<svg>` → the icon set (`uiIcon`).
   - **Approval sheet:** one Lab scene/page listing the 20 awaiting tokens + Fredoka + the new system tokens, with the values (they are approved; mark them approved).
5. **Prints:**
   - every kit component × 4 looks (Premium/Playful × light/dark) × its states, as one contact sheet per family;
   - the Editor's 1.2 and 1.3 and a dimmed planned node.

   These feed the M2.0 briefing page.
6. **Triage the two reds the last round left:**
   - test12b [ready]×2 + [records];
   - the App self-test's 25 "NO EFFECT" rows (`@D.app.capture.*`, `@D.app.comfort.*`, `@D.app.effectPolicy.tour`).

   For each: fix it, or mark the row planned with its milestone (no row that does nothing shown as built).
TEST PLAN: baseline none. Tier Feature: test10x, test10y, test15j, the files the presets/icons touch (≤ 4 named in the report), `runtest8.ps1 -tabs app`. Add console scenes `ds_components` (cycles families × looks) and `ed_planned` (opens a dimmed node). ≤ 20 min tests.
Stop when: 1-6 built, `render_index.py --check` OK, prints judged, feature tests green. Budget stop: 1-3 first (the index is the priority), hand off the rest.
Docs: `_6.1_Editor_Index/README.md`, `PROTOTYPE_STRUCTURE.md` rows, module headers (≤ 15-word line 1).
Out: Unity code; publishing. Paid calls: none. Git: none.
WORKER MODEL: Opus + high, because the index spans 92 nodes and must stay consistent with Unity's registry. SUBAGENTS: at most one, for the 45 SVG → icon swaps (mechanical), Sonnet + medium.
Report extras: nodes by status before/after; part ids moved; keyframes replaced/kept; SVGs replaced; reds fixed vs marked planned. System notes: no.
