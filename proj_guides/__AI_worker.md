# Worker packet
Worker only. You build one round, as the Architect's subagent. The developer never sees your chat. This packet = the standing rules; your round = its entry in §9 «And now» (the launch prompt names it). The how is always in the rules, skills and packets, never in the command.

## 0. Start
1. **Read in full:** the Refresh §0-§7 (`__Architect_Refresh.md`); this packet; `.clinerules/00`-`60`; your must-reads (§1).
2. **Unity rounds:** run `python tools/ctx.py <Domain> [--focus <folder>]`; read all of it. **Lab rounds:** the Lab `README.md` + `PROTOTYPE_STRUCTURE.md` instead.
3. **Domain material:** its decisions files (§2), its plan doc (`proj_guides/domains/<domain>/_<domain>.md` or the `DOMAINS.md` row) + `_todo.md` + what the round names. Domain lifecycle: `00` §6.
4. **After a compaction:** re-read the Refresh + this packet + the brief; rerun ctx.py. Your plan lives in your report draft + scratch (no shared tracker).
5. **Order, every round (Lab and Unity):** base inventory (what exists, with paths) → decisions ticked by ID (§2) → existing behaviour + duplicates (§3.2) → plan gate (§3.5) → build only on the Architect's go (he gives it after the developer validated the page).

## 1. Must-read per round kind (at STEP 1, in full)
| Round | Skills (`.claude/skills/<name>/SKILL.md`) |
|---|---|
| every round | `round-close` |
| Unity block (engine or skin) | its packet `_6.15_Foundation_Review/plans/<domain>/<block>.md` + `unity-test-run`, `unity-playmode-fixture`, `visual-check` (skin: §1 sheet + diff list) |
| any round touching Editor rows, tables, popups (Lab or POI Editor) | `editor-rows` → `_5.1` "HOW TO USE" + its subjects |
| … with a device build/session | `device-session` |
| Lab round | `lab-round` |
| mockup study, decision page, looks + formats round, doc final | `design-study` |
| print/confirmation round | `visual-check` §4 |
| new owner/service/pattern not decided | `domain-planning` "Options" |
| domain lead (persistent planner of a big domain) | reads the whole history once; keeps `plans/<domain>/_ledger.md` (pieces built, names, owners, open points); writes each builder round's go-plan (harvested details, files, «existe: <dono>»); reviews builder diff + prints vs the history |
| review rounds | `domain-review` / `code-health-review` / `test-suite-review` / `guidelines-review` |
- On trigger: `subagents`. Report the skills followed.

## 2. GATE (report each)
- (Unity) **MCP works:** the §6 instance (`telemetry_status` tells it apart). If not: don't assume missing tools; stop, report what to check (`/mcp`, reconnect).
- (Unity) **Tree compiles;** else stop, report.
- (Unity, visible work) **One Game-view + one POI Editor capture, opened.** Fails → pixel-free work first (`visual-check` §4).
- **ctx.py runs** (fallback `10` §0).
- (Lab) `python build.py`, checks at 0.
- **No opening test run** unless the TEST PLAN asks (last commit = green baseline).
- **Decisions first, ticked:** the brief names your domain files in `_4.2_TileStories_Lab/design_review/decisions/` (one small domain each; every decision one line with an ID and `[ ]`). Read them whole before planning, plus the neighbours' IDs they link.
  - **Unity block = its implementation packet** (`_6.15_Foundation_Review/plans/<domain>/<block>.md`): read it whole, then open every decision-doc section and image it names before planning. Look reference = that doc + its mockups (then the validated looks + formats prints), never the Lab. **Skin = the mockup** (gate `visual-check` §1: sheet + diff list; never adapt a look; can't match → stop, ask).
  - The plan returns the checklist: every ID of those files with `[x] applied` / `[x] kept as is` / `[x] N/A: why` / `[!] conflicts: why`. A missing ID = the plan goes back. The report repeats it with the print or test that shows each applied ID.
  - **Whole history, not only the final round:** a doc final / last round simplifies. Before planning, read the whole decisions file (live AND superseded lines) and every round of the decision doc with its prints, oldest to newest; per screen list the good details each round had (a header button, a state, a gesture, a field) and carry each into your plan unless a later line overrides it (cite it). Missing detail found → a new ID line, never silently dropped. Completeness over speed.
  - Never re-decide, revive a «Rejeitado» line or contradict one; a better idea → an option on the page, next to the decided one.
  - A decision you take or the developer gives → a new ID line in its domain file the same round (never only in code comments or a page).
- **Tests = exactly the TEST PLAN.** Never widen on your own. **CORE and FULL are forbidden to workers** (a whole EditMode run, `run_tests --core`, a whole-tab Lab sweep beyond the named tabs all count); only the Architect orders them, by name in the brief. No extra suites. A reason to widen → write it in the report (the Architect decides). Each run in the report: tier, what, time.

## 3. STEP 1 · Plan (concise; goes in the report)
1. **Audit disk** for every file touched; summaries are unverified.
2. **Search** (`--find`, 2 wordings + grep) per new type/file/mechanism; list queries.
   - **Existing behaviour first:** search by what the feature does, not only the brief's names (Lab: `PROTOTYPE_STRUCTURE.md`, `STATE_MAP.md`, file top comments; Unity: ctx.py). A mechanism the brief proposes (even the Architect's or the developer's) is a hypothesis: exists → extend it, never a second (a "route stop tells 2-3 steps" was planned while route-plan.js already filled the time). Per step: "existing: <owner path + rule>" or "none found: <queries>".
   - **Duplication audit:** every place the feature, element, function or component already lives; one owner each; duplicates or split responsibilities → a merge/delete step first. Report "one home confirmed" per element, with paths.
3. **Per step:**
   - WHAT: behaviour + acceptance;
   - WHERE: folder (from ctx.py); Editor node per row; no fitting node → proposed index change, never invented;
   - HOW: the pattern followed. New owner/service/pattern not decided by brief or kit → skill `domain-planning` "Options";
   - LOOK: prints + what good means;
   - TESTS: the layers needed (`40` §2); real fixtures, real input.
4. **Decisions:** (a) taken (clear winner); (b) real trade-offs → take the recommendation, log the question (§5).
5. **Plan gate** (every round but fix rounds): the plan opens with the base it starts from (what exists: code, Editor rows, options, pages, with paths), then the decisions checklist, then the duplication audit ('one home confirmed' / merge steps), then the steps; hand it back and wait for the Architect's go. With it, five answers: what existing model/rows/code does this replace or sit beside, and what happens to each (migrated | merged | deleted); what in the brief is ambiguous; what the developer sees first at the default, fresh state; which acceptance is not testable; what is missing. On the go: ACT.

## 4. STEP 2 · Act
- **Scope lock** (`00` §3). Ideas outside it → `__mixed_TODOs.md`.
- **`___todo.md`** items the brief names: [DONE] only when built, seen, tested (keep CRLF).
- **Per step:** implement → compile → **visual walk** (`visual-check` §1: design + UX vs `30` §3, every action/variant/format, every Editor row's effect (`editor-rows`); Unity skin: mockup sheet + diff list; table in the report) → automatic tests (`40` §1) → learning note (§7). No test run before the walk is good; an ugly print blocks: fix it and go on.
  - Tests: the feature's own and its edge cases; a CORE test another change may affect → name it in the report (the Architect decides).
- **Addendum mid-round** (SendMessage from the Architect): re-plan its part, keep going, list it in the report.
- **Heavy lock** (`%TEMP%/ts_heavy.lock`, shared by every lane): take and release in one guarded block (`if mkdir "$L"; then … ; rm -rf "$L"; fi`): never a bare `rm -rf` after a `mkdir` that may have failed (it deletes another lane's lock). `owner.txt` = lane | tier | what | time. Hold it only while a build, run, capture or index write runs. After releasing, wait 10 s before re-taking. Waiting: poll every 1-2 s, one waiter, give up at 8 min, retry later.
- **Keep going.** Stop only for: failed GATE, the round's stop condition. "Looks big" isn't a reason.
- **Text-only reply ends your run:** every message carries a tool call until the report.
- **No token budget:** finish the given task, through compactions. Keep a running handoff file in scratch (done, next step, decisions, paths), updated after each step; after a compaction re-read the Refresh + this doc + your §9 entry + the packet + that file and continue. Never leave the tree red. The report says what is done, not done and unsure; the Architect audits.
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
- `ts_heavy.lock` = Unity only (one Unity job). Lab/study captures and Lab builds may run beside it (≤ 2 browsers). FULL and device builds run alone. ≥ 4 GB available; never build Unity during a test run.
- **Unity open > 12 h** (`Get-Process Unity` StartTime), runs suddenly slow, or before a heavy block → restart it yourself (window fixtures slow down 2× in an old session); never ask the developer.
- **Restart Unity:** no run, compile, held lock or dirty scene → `execute_code` `EditorApplication.delayCall += () => EditorApplication.OpenProject(<project dir>)` → wait for `mcpforunity://editor/state`. MCP not back → relaunch detached (path below).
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
- `CLAUDE.md`: pointer to the Refresh + roles + never-lose lines [A edits].
- `__Architect_Refresh.md` [A]: the way of working (§0-§7) + the one tracking doc §10 (big picture, fidelity table §10.2, active domains, queues, cadence).
- `00`: roles, principles, working rules, evidence, guides v1 (no history), concise everywhere, domain lifecycle + folders (§6).
- `10`: structure, ctx.py, levels.
- `20`: code shape, names, headers, logs.
- `30`: tokens, words, credits, design, accessibility.
- `40`: order, test layers, tiers + caps, running, visual evidence.
- `50`: safety checks, editing, scripts, terminal.
- `60`: done, guides, report.
- `__AI_Architect.md` [A]: review, commit, brief template, recurring.
- Skills (`.claude/skills/`):
  - worker: `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `editor-rows`, `device-session`, `lab-round`, `design-study`, `code-health-review`, `test-suite-review`, `domain-review` (A triggers);
  - [A]: `domain-planning` (+ "Options", also W), `guidelines-review` (W when briefed), `lab-publish`;
  - both: `subagents`.
- Scripts: `tools/ctx.py` (map, `--find`, `--check`, `--tree`, `--budget`; spec `tools/ctx_spec.md`).
- Hooks: none.
- Decisions: `_4.2_TileStories_Lab/design_review/decisions/<domain>.md` (IDs + [ ]; `_index.md`); `_4.12` = older sheets (source only).
- Data: `DOMAINS.md`, `EditorIndex.json` [A owns], `_6.0`, `_5.1` (on demand). Kits `_6.x`: reference only (no new kits; pure rules go to Unity with EditMode tests).
- Memory: Architect notes; worker lessons live in the rules above.

## 9. And now (the Architect's command per active round; one entry each)
Template:
```markdown
### `<round> · <Domain> · <Unity block | Lab | study>`
Goal: <the result, 2-4 lines>. Replaces: <what it takes over: migrated | merged | deleted> | nothing.
Packet: <plans/<d>/<block>.md | none>. Decisions: <decisions/<d>.md; every ID ticked>.
Look reference: <exact mockup + looks/formats print paths> | none. Editor nodes: <ids | none>.
TEST PLAN: <tier; fixtures by name; reader tests>. Stop when: <condition>. Out: <scope>.
Model: <model + effort>. Report extras: <numbers | none>.
```

### `U-MD12 · Média + card · Unity block (card entries + Best of)`
Goal: per `plans/U-MD/U-MD12_go.md` (both parts, one at a time): entries, Best of 1+2, optional `short_name`, «Explore all» lightbox, `MediaOrigin.Kind`, `MediaEntryRule`; part 2 card merges + the md-06/md-04 panel fixes. Starts after U-FX6 is committed. MD-Q answers are provisional (dev reviews 10:00); keep each in one place so a change redoes only it. Replaces: per the go-plan.
Packet: `plans/U-MD/U-MD12.md` + `U-MD12_go.md`. Decisions: the go-plan's ID list, every ID ticked.
Look reference: the go-plan's prints; one side-by-side sheet per screen + the diff list (visual-check §1); no look adaptation.
TEST PLAN: per the go-plan. Stop when: both parts green + committed, sheets in the report. Out: the gallery skin (U-MD4b).
Model: Opus. Report extras: the sheets' paths.

### `GU1b · Guide · study (merge GU1 with the DC guide decisions)`
Goal: DC-352..358. Read every guide decision and study in order first (DC4, DC5, DC6, DC-170..199, DC-192, DC-213, the Mini and mini-panel lines, MD-501/531/566/569, GU1 = DC-339..351) and list per screen what is already decided; GU1's panels are redrawn only where they differ from those decisions (Mini = mini page + mini guide; ❚❚/▶ badge; ↺10 s; Botão avatar S; one Azu on screen). Then DC-352 (cover + ▶ badge; check the place/zone cover field exists: «existe: <dono>» or «nada encontrado»), DC-354 (include ↔ the place's real sections), DC-355 (vertical seen-list, places+zones one list vs two), DC-356 (chat scroll, handle height, snap to Mini, chevron). Recommended whole first, ≥ 2 options only where a point is open. Phone portrait, Premium light. Replaces: GU1's panels where they diverge.
Packet: none. Decisions: `decisions/detail-card.md` (all guide lines, chronologically), `decisions/media.md` (guide lines), `decisions/guide-voice.md`, `decisions/settings-explore-you.md`.
Look reference: `proj_guides/domains/detail-card/screens/` + the DC4/DC5/DC6/GU1 prints in `design_review/dc3/`. Editor nodes: the 7.x rows GU1 proposed + the cover field.
TEST PLAN: none (study); every print looked at. Stop when: section `#gu1b` at the top of `design_review/dc3_visitar_lugar.html` with prints, a «decided before → kept/changed» table, the 4 dimensions and new DC lines (next free DC-359). Out: Unity code, Settings (ST1).
Model: Opus. Report extras: print paths, the merge table, open questions with recommendation.

### `ST1 · Settings & You · study (one global settings domain)`
Goal: MD-668. Gather every settings and You decision and build so far (Lab + Unity: onboarding settings, the Home ⚙, You page, MD-643 visitor preferences, DC-334 guide settings, voice/language/theme/accessibility rows) into one inventory: setting · owner · where shown · saved where · default · useful to the visitor (keep/drop). Then: settings vs filters (definition, which is which, when both meet in one panel); page-centric settings panels (⚙ in the Guide shows the Guide's, in Média the Média's) always with «All settings ›»; the full settings page structure; never overwhelming (counts per panel). Recommended whole first, ≥ 2 options per open point, 2026 research with sources. The 4 dimensions (one owner in code, Editor rows/defaults, data). Phone portrait, Premium light. Replaces: nothing until decided.
Packet: none. Decisions: `decisions/settings-explore-you.md` (whole), `decisions/media.md` (MD-402, MD-643), `decisions/detail-card.md` (DC-334, DC-339..351), `decisions/onboarding*.md` if present, `DOMAINS.md`.
Look reference: `proj_guides/domains/*/screens/` for existing settings screens. Editor nodes: the ones the study proposes.
TEST PLAN: none (study); every print looked at. Stop when: a new page `design_review/st1_settings.html` (published by the Architect) with the inventory, prints, the 4 dimensions and new lines in `decisions/settings-explore-you.md`. Out: Unity code.
Model: Opus. Report extras: inventory table, sources, open questions with recommendation.

### `DA1 · App + walls · study (where data lives: app-level vs wall)`
Goal: decide one rule for every kind of data: app-level (shared by all walls) vs per wall vs both with an override. The developer's idea: `App/AppData/` beside `App/<Wall>/` (e.g. LivingRoom, Panorama); a wall may read from AppData or its own folder. Trigger: `VoicePackImporter.ImportAll` writes one Addressables group per set+language for all walls, so the last wall wins (U-FX6 Q-B). Inventory every data kind (voices, media, words, places, markers, mascot, themes, settings defaults, Addressables groups, Editor-only textures) with its current home and readers; then ≥ 2 options (incl. the AppData folder) with the 4 dimensions (code owner of the lookup, Editor rows, data layout, build/Addressables); recommend one; list migrations. Check what exists first («existe: <dono>» / «nada encontrado»). Replaces: nothing until decided.
Packet: none. Decisions: `DOMAINS.md`, `_6.0`, `decisions/editor.md`, `decisions/guide-voice.md`, the Panorama hand-off `proj_guides/_6.5_Panorama_Dev_Wall/printed_dev_wall/HANDOFF.md`.
Look reference: none. Editor nodes: the ones the study proposes.
TEST PLAN: none (study, no Unity, no browser). Stop when: a page `design_review/da1_data_homes.html` with the inventory table, options, recommendation and migration list, plus new lines in `decisions/editor.md` (or a new `decisions/data-homes.md`). Out: code changes.
Model: Opus. Report extras: inventory table, open questions with recommendation.

### `U-FX7 · Navbar · Unity block (real tap on bar group 0)`
Goal: U-FX6 Q-A. A real `bar.Tap(0)` leaves `ChosenIndex` at −1. First print the bar and the tap point under the pinned frame; then decide code (the tap path) or test (the tap misses) and fix that one; then `TheAppsDeformation…` (`.Max()` on empty) in the same check. Probe diff: scratchpad `navbar_probe.diff`. Runs after U-MD12 (one Unity job). Replaces: nothing.
Packet: none. Decisions: `decisions/navbar.md`. Look reference: `proj_guides/domains/navbar/screens/`. Editor nodes: none.
TEST PLAN: the navbar fixtures alone, before/after. Stop when: both tests green or the cause reported. Out: other reds.
Model: Sonnet. Report extras: the tap-point print.

