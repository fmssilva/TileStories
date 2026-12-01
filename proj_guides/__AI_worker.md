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

## `And now: Lab round L1b -- Design system · the design direction, judged on the first flow`
GATE: Lab. Branch: `unity/m2-services` (Lab paths + `EditorIndex.json` only).
Goal:
- Every look decision of the app is made on one flow: entry pages → AR screen labels → On tap → card. Each of the 4 looks (Premium/Playful × light/dark) gets researched defaults.
- Every option is configurable bottom-up on 1.2 (Looks · Tokens · Primitives · Components · Motion). Nothing is hard-coded.
- The developer judges this flow in prints before Unity M2.0.
Read:
- `proj_guides/_6.14_Design_Research/R1_premium_immersive.md` and `R2_playful_kids.md`: the recipes, gap lists §5/§6, defaults tables, test flows and checklists. Build from them.
- `proj_guides/_6.12_Plan_Audit/E_config_design_system.md` §2-§4.
- `_7.0_Domain_Briefings/M2_design_system.md` §6.
- Lab `README.md`; the L1 report's hand-off below.
Editor nodes: 1.2.1-1.2.6; 1.3 (On tap, entry pages); the onboarding/Hello/consent nodes; Pointing.
Decided (build these):
1. **Three label families,** distinct in ≥ 2 of ground / typeface / shape:
   - App chrome: glass, sans, pills, screen edges.
   - Content on the wall: serif (Premium) or drawn (Playful), an arch top, tied to its place.
   - System notices: a solid plate, dark in light mode and light in dark mode, with a status icon. Never glass, never serif, never drawn. `--ts-system-bg` changes accordingly.
   - Playful rule: drawn = story, straight = the app. Consent and system notices stay plain.
   - A check (test) measures the ≥ 2 rule per look.
2. **Premium:**
   - Image-bleed panels with a scrim tinted from the picture, words ≥ 4.5:1.
   - One loud action: On tap = a Story pill + 3 glass icon buttons.
   - The arch, scallop and cartouche motif for wall content and entry pictures.
   - Editorial display type: a new 64 pt display size, line-height and letter-spacing tokens. Fraunces static cuts for Unity are noted.
   - Depth in cm (marker 0 · label +1 · panel +4). Panels lean 50 % toward the phone (≤ 25°), keep a constant screen size (≥ 13 pt) and cast a soft wall shadow.
3. **Playful:**
   - storytree's 3-layer frame (hard shadow in the same wobble, the face, a dashed inner line), with 3 shape variants cycled so neighbours differ. The wobble is real along the whole edge, drawn in code for long panels.
   - Resting tilt ±1.6–2.6°.
   - A Duolingo lip and press (sink 70 ms, back 220 ms), with soft colours per action: Story sky, Guide sun, Save coral, Media mint, Play grape. Ink ≥ 12:1. Exactly one saturated main button per view.
   - Remove the 42 % white shine from the button sprites.
   - Celebrations ≤ 1.5 s. No streaks, timers or leaderboards.
   - Age 7–11 (`_4.1.10`).
4. **Entrances from where things live:**
   - On tap grows from its marker as its line draws, its picture is revealed through the arch, then its words and buttons stagger.
   - The panel morphs into the card sheet.
   - Notices slide from their edge. Azu's bubble pops from its tail. Lists stagger 40 ms. Playful cards enter from alternating sides.
   - Shared presets on motion tokens (Rise, Pop, Fade, exit Fade, Grow-from-anchor, Reveal, Drop-in), replacing the ~31 local keyframes. Keep loops with their reason.
   - Calm = no overshoot. Reduced = a 0.2 s fade. Still = none.
   - USS-safe curves only: R1 §4's ease-out-circ mapping; ease-out-back, elastic and bounce are Playful only.
5. **A Cues family:** 6 cues (tap, open, found, reward, soft oops, page turn), each a sound plus a haptic, in 1.2.5 Motion. Haptics are a Unity native plugin (note it for M2).
6. **The L1 hand-off:**
   - Focus-ring token on every focusable kit part. Guide label dark ≥ 4.5:1.
   - 1.2.1-1.2.4 content: Looks merges `ap:depth`; Tokens as family accordions × cell; Primitives (`ap:type`, `ap:frames`, `ap:surf`); every component's Variants / Parts / States / Enter-and-exit.
   - The Navigation bar shared. Pointer and Card as kit components.
   - The approval sheet (the 20 tokens, Fredoka, the new system tokens, Fraunces display).
   - test12b's 3 reds per the L1 diagnosis: drafts count as prototype-only; icon keys and still names are allowed.
Build order:
1. Tokens and knobs: R1 §5 and R2 §6 gaps, with rows on 1.2.x.
2. Primitives: frames, masks, surfaces.
3. Components: their recipes and states.
4. Apply them to the flow: first run → Hello → consent → who's exploring → AR screen labels and pointers → On tap → card.
5. Prints: the flow × 4 looks, phone portrait + tablet landscape, plus 1 dark Editor print per 1.2.x node. Judge each print against R1 §7's and R2 §8's checklists, every item marked pass or fail.
6. The rest of the hand-off.
TEST PLAN: baseline none. Tier Feature: test15j, test10x, test10y, test12b, a new test for the families rule + presets + item lists, `runtest8.ps1 -tabs app`. Console scenes: `ds_flow` (steps the flow in the current look) and `ds_components` (families × looks). ≤ 20 min of tests.
Stop when: the flow prints in 4 looks pass the checklists, every new knob has its 1.2 row, and the feature tests are green. Budget stop: steps 1-5 first (the flow prints are the deliverable); hand off the rest.
Docs: `PROTOTYPE_STRUCTURE.md` rows, module headers. Index changes → the report (Architect owns; you may edit `EditorIndex.json` for rows on 1.2.x, and `render_index.py --check` must pass).
Out: Unity; publishing; Rive (later spike); the mascot's sprite sheet. Paid calls: none. Git: none.
WORKER MODEL: Opus + high, because it is design judgement across 4 looks with many shared parts. SUBAGENTS: at most one, for mechanical keyframe → preset swaps (Sonnet + medium).
Report extras: knobs added per node; families-rule scores per look; checklist pass/fail counts; keyframes replaced/kept; the plan changes for `_6.0` M2.0 (TsMaskedImage shader, code-drawn frames spike, Fraunces cuts, haptics plugin). System notes: no.
