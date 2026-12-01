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

## `And now: Unity block M2.0b -- Design system · the hand-off: motion, cues, lists, drawers, the rest of the kit`
GATE: Unity. Branch: `unity/m2-services` (Unity is open: never switch branches). Lab round L2 runs beside you on Lab paths. Commit nothing.
**Heavy lock:** as in M2.0 (`C:/Users/franc/AppData/Local/Temp/ts_heavy.lock`). `owner.txt` = lane + tier + what + start time. A run needs > 3 GB free; under that, wait.
Goal: finish M2.0 on top of commit 89e4cc9, using that report's hand-off (`proj_guides/__night_diary.md`, last entry).
Decided (your M2.0 questions):
1. Dark `--ts-surface-2`: keep Unity's #26231F. The Lab re-checks it in linear light.
2. Card nav 62/40 stays in CardTokens.uss until the M2 card restyle.
3. `--ts-phone-max-width` for the AppShell frame: use the Lab's phone frame width if `core/theme.js` or `phone/*.css` has one; else 560 pt, flagged in the report.
4. The ThemeTokenGuard exemptions are removed in the M2 card restyle.
5. Haptics: Nice Vibrations (MIT). Add it in this block behind a `IHaptics` port (a null port in the Editor and in tests); its licence is a warning until publish.
6. Over-long kit headers go to the description migration block; not now.
7. The Playful display title ("Make the visit yours") looks heavier than the Lab's Fredoka SemiBold. Check the weight and the atlas, and fix it.
Build:
1. `UiMotion`: the 9 presets on `EnterExitPresetRule`; the pivot is an argument; the kit's `exit_fade` maps to the Lab's `exit`. A PlayMode test: "ends at opacity 1" and "Reduced = 0.2 s fade".
2. `UiCueService`: the 6 cues (PlayOneShot from `proj_guides/_4.2_TileStories_Lab/sfx/ui/`, imported under Services), the haptic per cue through `IHaptics`, and Sounds and Vibration as separate switches.
3. `ActionRegistry` at boot, plus the `ItemListField` drawer (pick, ↑↓, +/−, ⚠ unknown or over the cap; warns, never locks).
4. The 1.2.1-1.2.5 drawers (the editor-rows skill), with undo and live push. Capture the POI Editor in the dark skin.
5. The remaining views: segmented, slider, tile, stamp, sheet, top bar, dialog, bubble, badge, progress bar/ring, media frame, chip-row fade. The 7 card parts on Playful and the knob rules. The three-label-families test.
6. `TsMaskedImage` UI Shader Graph (`_Motif`, `_ArchRise`, `_Scrim*`, `_Reveal`), plus the RoughFrame spike: Painter2D, rebuilt on resize, with the tail. Report its frame cost in the Editor and name the device check.
7. Wire Bright light: the AR camera frame → `BrightLightRule` → `ThemeController.SetSun`.
8. The two missing prints (Choose and Settings, phone landscape), plus the gallery × 4 looks for every new view.
TEST PLAN:
- Baseline: none (89e4cc9 is green on CORE).
- Tier Feature per step: the new fixtures, plus the PlayMode fixtures a grep for each changed type or token finds, named. ≤ 10 min per run.
- CORE once at the end (M2.0 is shared ground), ≤ 15 min. No FULL: the Architect runs it at night.
- Never widen a tier on your own.
Stop when: 1-8 are built, the prints are compared with the Lab's `m20/` prints, Feature + CORE are green, and `ctx.py --check` has no new findings. Budget stop: 1-4 first; hand off the rest.
Docs: `DOMAINS.md` rows; module headers (≤ 15-word line 1).
Out: On tap (M3); publishing; device builds. Paid calls: none. Git: none.
WORKER MODEL: Opus + high. SUBAGENTS: none in Unity.
Report extras:
- the views done;
- the RoughFrame cost;
- the haptics wiring;
- each run with its tier and time.
System notes: no.
