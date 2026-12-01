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

## `And now: Lab round L1c -- Design system · the L1b hand-off, the kit finished on the flow`
GATE: Lab. Branch: `unity/m2-services` (Lab paths + `EditorIndex.json` rows on 1.2.x / 2.4 only).
Goal: finish the design system in the Lab before Unity M2.0. Every L1b hand-off item and checklist fail is closed, so the flow passes R1 §7 and R2 §8 in 4 looks.
Read:
- The L1b report in `proj_guides/__night_diary.md` (2026-12-01, L1b). Build on commit f753e6a.
- `proj_guides/_6.14_Design_Research/R1_premium_immersive.md` §7 and `R2_playful_kids.md` §8 (the checklists).
- `proj_guides/_6.12_Plan_Audit/E_config_design_system.md` §2-§4.
- Lab `README.md`.
Editor nodes: 1.2.1-1.2.6; 1.3.5 On tap; 2.4 labels; the entry pages.
Decided (Architect, from the L1b questions):
1. **Tilt:** cards with words rest at most ±1° (R2 legibility, readers aged 7-11). Pictures, badges and stickers keep ±1.6-2.6°. One token per kind.
2. **Playful wall label face:** Fredoka on a drawn plate (kept).
3. **On tap anchor:** the tag grows from the end of its line, and the line draws first. Amend R1 §7 check 8 in the R1 file to say so.
4. **The "Reconstruction" chip** on a 3D model is wall content, so it uses the content family, not an ink pill.
Build:
1. **Checklist fails:**
   - R1 5: the picture takes 45 % of the panel.
   - R1 6: the title is 1.6 × body.
   - R1 9: the On-tap panel morphs into the card sheet (shared element: picture and title travel; Reduced = a cross-fade).
   - R2 6: RoughFrame draws the bubble's tail in the same wobble.
   - R2 14: Playful's main disc is 56 inside its target.
   - R2 5 per decision 1.
   - Judge R1 14 (dark plate shadows) and R2 4, 10, 15 on prints; say pass or fail.
2. **Cues** (1.2.5 Motion): tap, open, found, reward, soft oops, page turn.
   - Each is a sound + a haptic pattern + its Editor row (On, volume, the pattern).
   - Sounds are free drafts: WebAudio synth rendered to short WAVs, or CC0 files already in the repo. No paid calls.
   - Haptics in the Lab: `navigator.vibrate` plus a visible pulse in the Lab console. Unity path: the native plugin (note it).
   - Wire them to their events (button press, On tap open, a found place, a reward, a wrong answer, a card page).
   - Celebrations ≤ 1.5 s.
3. **Focus ring** token on every focusable kit part. The Guide label's dark contrast ≥ 4.5:1.
4. **1.2.2-1.2.4 content:**
   - Tokens as family accordions × cell.
   - Primitives (`ap:type`, `ap:frames`, `ap:surf`), with the motifs (Arch, Scallop, Cartouche, Soft) printed.
   - Every component's Variants / Parts / States / Enter-and-exit.
5. **Kit components:** the Navigation bar shared (card + action bar); Pointer and Card as kit components. Update their index status to built.
6. **Approval sheet:** one Lab scene listing the 20 tokens, Fredoka, the system tokens, Fraunces display and the L1b tokens, with values. Mark them approved.
7. **Seen in the L1b prints:**
   - Azu overlaps the palace's wall label (labels print). Azu keeps clear of wall labels.
   - Hello's buttons get the lip.
   - The offline notice: an element peeks out behind its top-right corner. Find and fix it.
   - Lists stagger and Playful cards enter from alternating sides, both actually used in the flow.
8. **test12b's 2 reds:** give "The rebuilding, 1758 (act 3)" and "Today's river front (act 4)" a draft still captured from their own scene (prototype-only drafts are allowed).
9. **`tools/review/labpage.py`:** BASE no longer calls `goScreen("card")`; use the demo wall the tests use.
10. **Index:** 2.4 "Content plate" help; the new rows on 1.2.x; `render_index.py --check` OK.
11. **Prints for the M2.0 page.** Save them in `proj_guides/_7.0_Domain_Briefings/M2_page/prints/m20/`, as PNG ≤ 700 KB each:
    - flow × 4 looks: phone portrait plus tablet landscape;
    - pressed states;
    - the morph mid-frame;
    - each component family × 4 looks;
    - the Editor 1.2.1-1.2.6 in dark.
TEST PLAN:
- Baseline: none.
- Tier Feature: test15k (extended for the tilt per kind, cues, focus ring, picture ratio, title ratio), test15j, test12b, test10x, test10y, `runtest8.ps1 -tabs app`.
- Console scenes: `ds_flow`, `ds_components`, plus `ds_cues` (plays each cue).
- ≤ 20 min of tests.
Stop when:
- Every item in R1 §7 and R2 §8 is pass, or not judged with a reason (device-only).
- Every new knob and option has its 1.2 row.
- The Feature tests are green and the prints are saved.
- Budget stop: items 1, 2, 7, 8 and 11 first; hand off the rest.
Docs: `PROTOTYPE_STRUCTURE.md` rows, module headers (≤ 15-word line 1).
Out: Unity; publishing; Rive; the mascot's sprite sheet. Paid calls: none. Git: none.
WORKER MODEL: Opus + high, because it is design judgement across 4 looks.
SUBAGENTS: at most one, for the mechanical 1.2.2 token-accordion rows (Sonnet + medium).
Report extras:
- checklist pass/fail counts, before and after;
- cues and their events;
- knobs and rows added per node;
- the prints list;
- index changes.
System notes: no.
