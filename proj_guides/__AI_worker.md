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

## `And now: Lab round L2b -- Wall · the On-tap composer (R3 defaults, every good option composable)`
GATE: Lab. Branch: `unity/m2-services` (Lab paths + `EditorIndex.json` 1.3.5). Starts after L2 is committed (one builder in `src/`).
Goal:
- On tap becomes a **composer**: the panel, the buttons, the line, the marker, the sub-buttons, facing, entrance and idle motion are independent parts, each picked from its own registry.
- A **Recipe** pick sets every part in one tap. Each part can then be overridden in place, per Style cell.
- Defaults = R3's recommendation (the developer, 2026-12-01).
- Every combination is valid or falls back with a named warning. Nothing breaks.
- This is the contract Unity M3 implements.
Read:
- `proj_guides/_6.14_Design_Research/R3_ontap/R3_ontap.md` (all) and `proto.html` (the sandbox: port its geometry and looks, not its code style);
- prints in `R3_ontap/prints/`;
- `lab_src/src/world/on-tap.js|css`, `components/shapes.js`, `services/motion.js`, `screen/router.js` (`actionDef`), `editor/kit.js` (`itemList`);
- Lab `README.md`.
Editor nodes: App › 1.3.5 On tap; Places › a place's On-tap override (Marker with a model).

Decided (the developer: "recommended as defaults, but every GOOD option available in the Editor to try, configure and compose"):
1. **Parts and their registries** (one `Def` per option: key, name, Unity path, needs, cost):

| Part | Options (good only) | Premium default | Playful default |
|---|---|---|---|
| Body | Plaque (shadow box) · Bubble · Card · Lectern · Balloon · Signpost · Pinned note · None (buttons only) | Plaque | Balloon |
| Picture | Arch window (recessed) · Bleed with scrim · Round portrait · Top strip · None | Arch window | Round portrait |
| Buttons place | In the body (one row) · Arc round the marker · Floating beside the body · On strings (balloons) | In the body | On strings |
| Button look | Pill + glass discs · Role discs with lips · Mini balloons · Chips | Pill + discs | Mini balloons |
| Layers | Single · Fan-out · Constellation (tablet or landscape only; a phone falls back to Single and says so) | Single | Single |
| Line | Straight · String · Spring · Rod (brass) · Post (wood) · Pencil · None | Straight | String |
| Line route | Around the model · Direct (x-ray, dashed behind it) | Around | Around |
| Marker with a model or region | Show · Small dot · Hide (wall default, place override) | Small dot | Small dot |
| Sub-buttons open | Inline swap · Arc fan · Ring turn · Float up | Inline swap | Float up |
| Facing | Wall (sticky, hinge past 30°) · Phone | Wall | Wall |
| Entrance | Grow from the line's end · Inflate · Pop · Swing · Slap · Fly from the marker (on the shared presets) | Grow | Inflate |
| Idle motion | None · Bob · Sway (Calm or Reduced = still) | None | Bob |

2. **Recipes** (one pick sets every part):
   - Plaque, Balloon bunch, Bubble, Fan-out, Panel + ring, Constellation, Signpost, Pinned note, Lectern;
   - the Style default = its recipe;
   - an overridden part shows a dot and "Back to the recipe".
   Recipes are data, so a new recipe is one record.
3. **Compatibility as data:** each Def declares `needs` (for example "On strings" needs a Line other than None; "Constellation" needs width ≥ 600 pt). The resolver returns the plan plus warnings. An incompatible pick falls back to the nearest valid option, and the Editor names it ("Arc round the marker needs a marker: using Small dot"). Never a crash, never a silent change.
4. **From the R3 report:**
   - line 3 pt + 2 pt halo, 24 pt anchor ring, joint dot;
   - hinge at 30°;
   - eyebrows 13 px;
   - panels 290 pt;
   - Premium-light discs get a 1.5 pt ink rim;
   - the contrast walk covers every recipe on the sunlit wall.
   The hinge angle and the line widths are code declarations (passive rows).
Also in this round (Architect, 2026-12-01):
- **From the L2 report:**
  - test13d: dismiss the consent sheet in its first-run path, then re-check the guide's offer wake.
  - test10g: retire it; Unity's `ThemeParityTests` owns the Lab → Unity token contract now. Keep its non-token checks if it has any, else delete it, saying so.
  - On tap's tag and docked summary draw through the kit's Card (`components/surfaces.js`).
  - Contrast: re-check the dark `--ts-surface-2` in linear light (Unity keeps #26231F, which passes its measured audit); align the Lab.
- **M2 validation answers 2-6, now decided:** the recommendations stand.
  - Mark these `EditorIndex.json` rows decided: 1.2 action bar look; 1.3 Downloads and Sound of the place; 1.3 Games order; 1.4 UI sounds, Cues and mix; 1.5 packs and Wi-Fi; 4.1 Sound; 5.5 offered before the visit; 8.1 alt text and captions.
  - New: a **Vibration** On/Off in Settings › Sound and motion. "Sounds" mutes cues, scenes and the place's sound, but never the guide or the haptics. Vibration mutes the haptics.
- **Idle motion goes through the effects system.** Never a loop of its own: Bob and Sway are effect looks in `core/effects.js` (kind idle, cost light, Calm = half amplitude, Reduced and Still = still), counted in `D.app.effectPolicy`'s "at most 3 loops in view".
  - **Easy to tap while moving:** the hit area stays at the rest position, grown by the amplitude.
  - The visual moves ≤ 4 pt and ≤ 3°.
  - The motion pauses while a finger is down, and for 1 s after.
  - Test it in test15n: a tap at the rest centre, at every phase, opens the right action.
- **Frame guard** (the effects' live budget; the rule + its 1.2.5 rows; Unity `EffectDirector` in M3):
  - when the frame time stays over its budget (33 ms) for 2 s, loops drop one form (Full → Calm → still), lowest priority first;
  - they come back after 10 s under budget;
  - a Lab console slider fakes the frame time (`ds_frameguard`).
  - The Thursday device sessions set the real values.

Build:
1. Registries + resolver (`world/on-tap-compose.js`): Defs, recipes, needs, fallback, warnings. The existing On-tap placement solver (free side, ≤ 60 cm, clear of region and model) works on the resolved plan's footprint.
2. Each part drawn on the kit (`shapes.js` RoughFrame for the Playful bodies, the motif clip, motion presets).
3. **Editor 1.3.5** (editor-rows skill):
   - Recipe (design cell per Style);
   - a "Compose" foldout with one row per part, each option's demo playing on the phone;
   - the item lists for buttons unchanged.
   Count the clicks: recipe = 1.
4. **Ask Azu's console:**
   - `ontap_recipes` cycles the 9 recipes × 4 looks;
   - `ontap_matrix` steps through every part's options one at a time on the default;
   - `ontap_turn` sweeps 0-60°.
5. Prints, saved in `R3_ontap/prints/lab/`:
   - recipes × 4 looks at 0° and 45°;
   - the sunlit wall;
   - Media open per sub-button mode.
TEST PLAN:
- Baseline: none.
- Tier Feature: new `test15n` [compose] with:
  - every combination of Body × Buttons place × Line × Sub-buttons × Layers on both Styles, resolved: no exception; the plan inside the screen band; buttons ≥ 44 pt; 0 px of words overlapping; contrast ≥ 4.5:1;
  - the fallback warnings named;
  - recipes round-trip;
  - `MUTATE=1` drops a `needs` check and goes red.
- Also test15j, test15k, test10x, test10y, `runtest8 -tabs app`.
- Heavy lock for every run. ≤ 20 min.
Stop when: the composer, the 9 recipes, the 1.3.5 rows and the prints are done, and test15n and the Feature tier are green.
Docs: `PROTOTYPE_STRUCTURE.md` rows, module headers, `EditorIndex.json` 1.3.5 rows (`render_index.py --check`).
Out: Unity; publishing. Paid calls: none. Git: none.
WORKER MODEL: Opus + high (geometry, many looks). SUBAGENTS: at most one, for the Def records (Sonnet + medium).
Report extras:
- the combinations tested and the fallbacks hit;
- the recipe list with parts;
- the port notes for `_6.9` (the M3 kit: `OnTapComposeRule` + registries + the exhaustive test).
System notes: no.

## `And now: Unity block M2.0b -- Design system · the hand-off: motion, cues, lists, drawers, the rest of the kit`
GATE: Unity. Branch: `unity/m2-services` (Unity is open: never switch branches). Lab round L2 runs beside you on Lab paths. Commit nothing.
**Heavy lock:** as in M2.0 (`C:/Users/franc/AppData/Local/Temp/ts_heavy.lock`). `owner.txt` = lane + tier + what + start time. A run needs ≥ 1.5 GB available (`\Memory\Available MBytes`); under that, wait.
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
