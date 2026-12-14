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

### `U-MD12c · Média + card · Unity block (U-MD12 leftovers: prints, motion, kit captions)`
Goal: finish U-MD12 per its report (14 Dec, commit 6b9205e). (1) Print pass: md-04 / md-06 sheets + diff lists, the About-in-panel print, «Coming soon» with and without `short_name`, the Short name Editor row capture; fix «The tiled room» title missing on md-06 if the mockup has it. (2) Motion (MD-141/156, MD-346/352): muted loop on video/animation tiles, Playing tag, 3D/360 ring via `DemoHandRule.Drag` 3 s then stop, Reduce Motion = poster, off-screen pause. (3) MD-674 (provisional): «Captions on at start» and «Speeds» per block = tri-state «As the media kit» (default) · On · Off; migrate today's values as they are, so no card print changes. Index id `places.a-poi.identity.short-name` stays (MD-672). Out (MD-673): the MediaFrame → TsMediaFrame merge (rides U-MD6 with AT-56) and the card video bar → TsSegmentBar (decided with the card look round). Runs after U-FX7 (one Unity job). Replaces: U-MD12 part 2 leftovers.
Packet: `plans/U-MD/U-MD12.md` + `U-MD12_go.md` (the Média lead adds a part-3 section first). Decisions: MD-141, 156, 346, 352, 579, 597, 631, 669, 671..673. Look reference: the go-plan's prints; one side-by-side sheet per screen + the diff list (visual-check §1); no look adaptation.
TEST PLAN: per the go-plan part 3; refresh scope «all» after any USS edit. Stop when: green + committed-ready, every sheet in the report. Out: the gallery skin (U-MD4b).
Model: Opus. Report extras: the sheets' paths.

### `ST1c · Settings & You · study (a Settings page with wow and a clear shape)`
Goal: the developer's ST1b comments, 14 Dec (`decisions/settings-explore-you.md`, the «Dev 14 dez» line). (1) «All settings» inside a button with ⚙, clearly not the ✕. (2) Item CC and 1× save for all and stay visible. (3) The Settings page redesigned: clear hierarchy (indent, colour, titles, lines); each area recognisable without reading (icon, picture or area background); modern, immersive, AR-flavoured but simple; preview blocks that show a setting's effect live where possible; research ≥ 5 references (settings pages that feel alive) with sources. (4) Per area, the few settings a visitor would enjoy choosing «like a developer» (e.g. another mascot in Guide settings): list, keep only the useful ones, say why. (5) Not now: the «Later» group and the LOD sliders (note only). Recommended whole first, then ≥ 2 options for the page shape. Phone portrait, Premium light. Reuse App-tab parts (AT1 checklist, ED-15): «existe: <dono>» or «nada encontrado». Replaces: ST1b's page look where it differs.
Packet: none. Decisions: `decisions/settings-explore-you.md` (SE-01..36 + the dev line), `decisions/detail-card.md` (DC-339..367), `decisions/app-tab.md` (AT-44..60). Look reference: `design_review/st1s/st1b_*.jpg`. Editor nodes: as proposed.
TEST PLAN: none (study); every print looked at. Stop when: section `#st1c` at the top of `design_review/st1_settings.html` + new SE lines (next free SE-37). Out: Unity code.
Model: Opus (the Settings lead). Report extras: print paths, reference list, open questions with recommendation.

### `U-AT2 · App tab · Unity block (engine guards + nodes by id)`
Goal: AT1's engine part (accepted 14 Dec): AT-46 the «chosen» guard (exception list that only shrinks), AT-49 element sizes to `ElementTokens.uss` + `--ts-type-caps` once, AT-51 the token guard over every Framework sheet (SearchUI rgba → token), AT-54 the 44 pt floor on by default for small kit sizes, and code calls Editor nodes by id (~45 sites; guard: no node number in code). Then the Architect swaps the tab order in the index (ED-12..17, order A). Runs after U-MD4b p1 (one Unity job). Replaces: per AT1 §A.5.
Packet: `design_review/at1_app_tab.html` (§A.5, §B). Decisions: AT-44..60, ED-12..17. Look reference: none changes (prints before/after must match). Editor nodes: none move.
TEST PLAN: the new guards red on a planted case, green after; EditMode CORE. Stop when: green + commit-ready. Out: the per-domain fix blocks (they ride each domain's next round).
Model: Opus. Report extras: the guards' exception lists.

### `U-FX7 · Navbar · Unity block (real tap on bar group 0)`
Goal: U-FX6 Q-A. A real `bar.Tap(0)` leaves `ChosenIndex` at −1. First print the bar and the tap point under the pinned frame; then decide code (the tap path) or test (the tap misses) and fix that one; then `TheAppsDeformation…` (`.Max()` on empty) in the same check. Probe diff: scratchpad `navbar_probe.diff`. Runs after U-MD12 (one Unity job). Replaces: nothing.
Packet: none. Decisions: `decisions/navbar.md`. Look reference: `proj_guides/domains/navbar/screens/`. Editor nodes: none.
TEST PLAN: the navbar fixtures alone, before/after. Stop when: both tests green or the cause reported. Out: other reds.
Model: Sonnet. Report extras: the tap-point print.

