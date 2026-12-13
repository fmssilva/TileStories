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
- One heavy run; FULL/build only with ≥ 1.5 GB available; never build during a test run.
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

### `U-DC23 · Visitar um lugar · Unity block (skin fixes)`
Goal: every DC screen equal to the mockup. Audit rows assigned to U-DC23 in plans/AUDIT_maqueta_vs_unity.md: 2.1, 2.3, 2.5, 2.7, 3.2-3.5, 5.4-5.6, 6.1, 7.4, 7.6, 7.7, 8.2, 8.3, 9.1, 9.3, 9.4, 10.3, 10.4, 11.1-11.3, 11.6 + captures 3.7, 7.1, 8.4, 9.5, 10.7, 11.9, 15.3. Plus DC-01 at Full: paper under the head, the hero's title not twice, path ≥ 4.5:1 (U-AP1c print 02/06). The ⚠ rows are settled by «the latest decision wins» (developer, 13 Dec): 5.5 icon colours per section = the mockup; 5.6 the bar stays with the guide's Mini on top (LY2-09); 6.1 ✦ on a navy disc, white ✦, gold rim, «Guide» label (LY2 s11/s12); 2.5 Playful title face = the mockup's bold rounded. Replaces: each wrong look in place; nothing new.
Packet: plans/U-DC/ packets of the blocks that built each screen (U-DC13, 15, 17, 18, 22) + plans/U-DC_visitar_um_lugar_plano.md. Decisions: decisions/detail-card.md, layouts.md (LY2-*), navbar.md NB-56/58; every audit row ticked.
Look reference: proj_guides/_4.2_TileStories_Lab/design_review/dc3/screens/screens.json (17 canonical screens) + the audit sheets plans/audit_mu/*.jpg; the mockup prints each audit row cites. Editor nodes: none expected; any change → editor-rows.
TEST PLAN: the fixtures of the touched views by name (list them in STEP 1); `python tools/sheet.py <dc3 screens.json> --unity-dir TestEvidence/U-DC23` with prints named <screen id>.png, + diff list per screen. Stop when: every row above is «igual» or names a later block. Out: Média pages, the item bar (U-MD3b/6b), the onWall icon (U-MD2b).
Model: Opus. Report extras: the diff list per screen; contrast numbers.

### `MD-F · Média · final plan (domain lead)`
Goal: the Média plan made final, as if closing planning today. (a) Every decision in media.md (+ the DC/NB/LY/SU lines it touches) in chronological order, latest wins, partial overrides accepted (a print may be good only in one part); (b) the 4 dimensions, and per component: local, or a global App tab token/element/page shared app-wide (screen ↔ world, Média ↔ Animate ↔ About, same skeletons); (c) every usage flow (entries, item, links, not found, path, guide, first-time help, wall, lost wall). Output: ONE final plan `proj_guides/domains/media/_media.md` (rewritten v1: the old Phase-A study content goes to archive) holding per screen a section with its canonical image embedded `![](screens/<id>.jpg)`, a one-line caption, the decision IDs, the parts taken from other rounds; then the 4 dimensions, flows, block order (merge `plans/U-MD_media_plano.md` into it; that file becomes a one-line pointer) and what is built (U-MD1..8a, 16, 6a, 7a). `proj_guides/domains/media/screens/`: move the current `design_review/md2_media/screens/` there (git mv) and complete it: one current Base print per screen (gallery, dock, item × 7 types screen + wall, Animate, About, path list, not found, links/points, guide in Média, first-time help, Best of…) + `screens.json`; where no single print holds the integrated decision, make it (design-study skill, clean Lab copy, phone Premium light; max ~12 new). Looks + formats prints: linked per screen, not copied. Update the U-MD packets' look references to the screens paths. Replaces: the scattered «doc final» pieces.
Packet: plans/U-MD/_README.md, _ledger.md. Decisions: media.md whole (live + superseded) + the MD2 doc rounds with prints, oldest to newest.
Look reference: the decided prints themselves. Editor nodes: list them per screen (no Editor change).
TEST PLAN: none (docs + mockups); `python tools/rules_check.py` clean; every image link resolves. Stop when: each screen has its image, IDs and flows; nothing decided is missing. Out: no Unity (another round owns it), no Lab src.
Model: Opus (the domain lead). Report extras: screen list; conflicts found + how resolved; items for the developer.
