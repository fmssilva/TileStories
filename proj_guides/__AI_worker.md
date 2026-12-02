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

## `And now: Lab round L2f -- Entrada e formatos · passeio visual: Start, consentimento, as perguntas, os quatro formatos; fecho do L2e`
GATE: Lab. `python build.py` at 0. Heavy lock `%TEMP%/ts_heavy.lock` for every build-run, test, print run and index write (a Unity worker and a kit worker share it; waiters give up at their timeout). Commit nothing. No plan gate: this is the visual walk L2e owed, then its fixes.
Goal: every entry screen and every shell screen is one the developer would ship, in Premium and Playful, light and dark, phone and tablet, portrait and landscape; L2e's reds closed. Design before tests (skill `visual-check` §1; `lab-round` §1).
Read: skill `visual-check` §1; `proj_guides/design_examples/` (open every image: Premium = one immersive piece, big picture, text on a soft gradient, light versions with dark text, glass components; Playful = bold, rounded, layered, colourful); `design_review/l2e/*.jpg` (L2e's sheets) and L2e's commit 62beb22; `screen/start.js`, `choose.js`, `formats.css`, `feedback/feedback.js`.
Known defects (the Architect's look at L2e's sheets; fix, then find the rest yourself):
- Start: the lower half is a heavy black scrim in every look, also in light mode and in Playful (a dark blob; Playful does not look playful). Wanted: the picture large and alive; the lightest smooth gradient that keeps 4.5:1 on the real pixels; light mode = a light scrim with dark text; Playful = its own colour and shapes. Tablet portrait: the text block is tiny and low; scale type with the format.
- Consent on the phone in landscape: the sheet covers the whole screen and its buttons are cut at the bottom (Playful); More and the child link are under the fold. On the phone in portrait the print is broken (the Editor overlaps the shot): retake.
- Consent text: long bullets; make it scannable (short lines, one idea each), same meaning, PT "tu" + EN.
Build (in order):
1. **Walk the entry flow** as a new visitor, pressing every option: loading, Start, hello, consent (Yes / No thanks / More / A child, with a grown-up → guardian's consent → child's assent), who's exploring, each Choose question (Style Premium / Playful, Expert / Fun, Depth quick / normal / deep, Light / Dark, EN / PT, text size, general or themed visit), camera permission (allowed / refused → Explore without the camera), the first wall view. Each: 4 looks × 4 formats, entrance and exit motion as frames. Fix until good.
2. **Walk the shell** in the four formats: wall chrome, card at Half and Full, Explore, You, Settings (every section), Help and about, notices and offers (one of each class), Mini player, search. Small controls under 44 pt (chip, segmented, switch, small buttons): grow the hit area in the component layer.
3. **Editor rows** of 1.3.2 Start and first run, 1.7 consent and ages, 1.2.1 Formats, 1.5 Unprompted, tab 9 and + New wall: change each row, see the effect on the phone at once; capture the Editor; name needless rows.
4. **L2e's reds:** test13d ([ambient], [marks], [continue], [drop]), test9l "words and their owners", test10v [editor] lip values and [theme] Playful choice fill; `words_csv.js` Domain column.
TEST PLAN: after the walk is good: test15q (+ MUTATE), test13d, test9l, test10v, test10e, `runtest8 -tabs app`; ≤ 20 min first runs. Core / full tags thought through for the new checks.
Stop when: the walk table is complete with every verdict good or named open with its reason; the listed tests green. Budget stop order: 4 → 3 → 2 (never 1).
Out: On tap (2.7; its own round next), new features, Unity files. Paid calls: none.
Report: round-close template + the walk table (action or row | variant | format | print | verdict | fixed or open); a PT-PT OK page with the best prints per screen; exact paths; commit message.

## `And now: Unity block M2a2 -- Services · Perfil e barra de âmbito: perfis, a barra de âmbito do Editor, a primeira lista com linhas por item`
**Architect facts (2026-12-02 night; they win over the outline below):**
- This section is an outline, not a full brief: your STEP 1 plan IS the brief. Write it in the M2a1 brief's shape (`_6.15_Foundation_Review/M2a_brief.md`, section M2a1: Replaces with file:line, First open, steps with acceptance, TEST PLAN, stop order) and hand it back at the plan gate.
- M2a1 is merged (8066be0): `SaveSliceRegistry` + `SliceFileStore`, `AppSaveSlices.Build()`, `StudySession`, `AppMetrics`, `VisitorReset.NewVisitor` / `AppStudy.NewVisitor()`, the dev panel's Study section, `builtBlocks` has M2a1. Read its files before planning; copy its registration idiom.
- Carried over from M2a1, do them first (small): (1) the POI Editor's Forget (4.8) calls `AppStudy.NewVisitor()`; its three tests rewritten to the new contract (one model for "new visitor"); (2) index: hoist the three `set:help` rows of 1.3.3 to node level (rows only, under the lock, `render_index.py` + `--check` 0) so "What the app remembers" draws; print it; (3) tests that exercise `search use` (text + filter chip) through real input; (4) register the `profile` event (`profile change`) with this round's ProfileService.
- Kit: re-read `proj_guides/_6.8_M2_Services_Kit/` at STEP 1 (K3 changed it tonight: `ProfilesDefinition.default_length` = `normal`; `Rules/Unprompted/UnpromptedRule.cs` and `Rules/Pacing/OfferPaceRule.cs` in Unity are stale snapshots: leave them, M2a6 replaces them).
- Index before your first C#: retag this round's rows to `M2a2` as `M2a_brief.md` "Architect, before launch" item 4 lists (0.2 and 1.1, minus the words rows → `M2a3`), under the lock.
- App documents: AppShell registers Services-owned app files (`AppShellRegistrations.Register(families)`, guarded; descriptor owner "Services"); `app/profiles.json` is its first.
- Editor principles (the developer's): the scope bar is a mode, never a per-field button; a pick never changes another row by side effect (an impossible option is greyed with its reason); inner things nested in their parent; a list is its accordion directly; each label edited on its element; names not ids; help text app-agnostic.
- Flow per step: implement → compile → visual walk (skill `visual-check` §1: every control of the scope bar pressed, every row changed and its effect seen, dark skin, 880 + 620 pt, table in the report) → automatic tests. The Lab's scope bar and 1.1 Profiles are the approved look: open the Lab build's Editor (`lab_src`, tab App › 1.1 and the bar on top) and match it.
- Lanes sharing the heavy lock tonight: a Lab worker (it may write `EditorIndex.json` rows of 1.3.x / 2.7: re-read under the lock before each index write) and a kit worker.
- No developer tonight: questions take your recommendation; never wait beyond the plan gate.
**Outline (from the M2a brief):**
- **Goal:** the visitor's profile is resolved once per change from data (audiences, depths, traits, defaults, style, mode, motion, text step), and every look and shown-rule reads it. The Editor's scope bar (0.2) sets the window's one scope; 1.1 Profiles is drawn from rows.
- **Replaces:**
  - `ThemeModeRule.Shown` (`Services/Runtime/Ui/Theme/ThemeModeRule.cs`): **merged** into `ProfileRule.Mode`.
  - The card's per-wall language + mode picks (`CardLocalState.cs:96-122`, keys `ts.card.<wall>.language` / `.mode`): **migrated** to the `profile` slice (the Lab's `P.profile`). The card reads the ProfileService.
  - `POIEditorToolWindow.Outline.cs:149` `Dimensions(…, null, null)`: **migrated** (audiences and depths from `app/profiles.json`).
  - The per-part "Design cells edit …" line (`EditorRowDispatch.cs:53-56`, "until the scope bar shows it"): **deleted**.
  - `card_settings.default_mode` → Mode's own field in `app/design.json`: **migrated**, with its migration. 4.1's row becomes a reference in M2c.
- **Steps:**
  1. Place the part 1 rest (+ `LabScopeFixture`). Fix kit gap 6 first.
  2. The `app/profiles.json` family (App scope; registered per Architect 12).
  3. ProfileService + MotionService runners. Each fills `ProfileContext` from data and the device and resolves once per change; `ProfileChanged` event.
  4. The adaptation switch's effect: off → `ProfileRule.Defaults` for every visitor, the picks ignored, recorded. `profile change` if K3 landed. The session start's aud / len filled.
  5. `[Scoped(kind)]` on Data fields, read once into `ScopeDeclarations` (kit decision 2).
  6. 0.2 scope bar: Style · Mode · Language (the first `PickRow`, registry = 8.1's list) · Audience · Depth, writing `IEditorPartHost.Scope` (`EditorPartContext.cs:26`). It also holds:
     - ⚠ n empty (`ProfileValues.EmptyAll`);
     - Filling an empty field (`fill`);
     - the empty-cell choice ("(style's own)" first, back to empty) and the Varies mark;
     - Text size and Reduce motion passives.
  7. 1.1:
     - defaults: two choice rows; two refs, Language with its `shows` once Architect 5 is settled;
     - The audiences: the first list drawer + per-item rows (an `[EditorRow]` form that takes the item); traits nested;
     - Depth groups;
     - the 3 words rows dimmed until M2a3.
- **Acceptance:**
  - the kit's ~40 profile / scope / shown tests are green in Unity;
  - a Fun visitor sees Fun's cells and Expert's hidden blocks stay hidden (PlayMode, LivingRoom);
  - adaptation off: two different picks give the same resolved profile;
  - the bar sets one scope that every cell row reads (real window, four Style × Mode × two languages);
  - Varies shows when cells differ;
  - `app/design.json` and `card.json` are byte-identical after open + Save, except the migrated field (fixture pair);
  - the list drawer adds, removes and moves an audience with one Undo each.
- **Waits on:** M2a1 (slices, the switch). Kit gap 6. Architect 12, 13.
