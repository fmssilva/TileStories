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
- **Unity open a long time or runs suddenly slow:** a worker never restarts Unity, because the Editor belongs to the developer or the Architect. Note the uptime (`Get-Process Unity` StartTime) and the run times in the report. If runs become unusable, stop and report. Only the Architect decides on a restart.
- **Restart Unity:** no run, compile, held lock or dirty scene → `execute_code` `EditorApplication.OpenProject(<project dir>)` (direct; the delayCall form did not fire, U-FX9) → wait for `mcpforunity://editor/state`. MCP not back → relaunch detached (path below).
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

### `U-CL C1 · App tab · Playful line + glass, light and dark (component round 1; study then propagate)`
Goal: the Playful outline becomes a hand-drawn painter's stroke (irregular, varying width, clean, minimal) and Playful gets glass, in light and dark; Playful dark less bold. 5-6 good line options + 3-4 glass + bold, on whole demo pages; dev picks; then propagate to every user. Replaces: the smooth even hand line (AT-64/137) for Playful.
Packet: `plans/U-CL/C1_playful_line.md`. Decisions: AT-64/67/113/137/197/203/206; every ID ticked. Look reference: none yet (the options are the study); today = a separate reference sheet, never an option. Editor nodes: none.
TEST PLAN: Feature only: HandShapeRuleTests, the new PlayfulOutlineGuardTests (planted red once), ComponentKitViewTests, DemoPages_OpenInEveryLook, then the Explicit print walk. Watcher method, never `wait_timeout`. Stop when: phase 1 sheets `at1/u_cl/c1_*.jpg` viewed, report; phase 2 (after the pick) every user on the painter, guard allowance 0 or named. Out: Premium (any pixel change = bug), nav bar structure (C3).
Model: Opus. Report extras: inventory counts, sheet paths, contrast numbers, comments_check = 0.
**Phase 2 now (dev picks 16 Dec): AT-210 line a, AT-211 glass (light b + firmer title plate, dark a a little more opaque), AT-212 strokes.** Real tokens in the Theme asset (no study cells), every user on the painter, guard allowance 0 or each line named with its owner round; nav icons + chevron on the stroke tokens. Look reference: c1_line_a*, c1_glass_all_*. Sheets after ×2 Playful looks on the 4 demo pages + 3 domain pages (Card, Media gallery, Guide) and Premium before = after (pixel diff). TEST PLAN: Feature (the phase-1 set + GlobalSkinGuard, UiKitGuard, ThemeContrastTests) + the guard set.

### `U-CL C2 · App tab · page top bar, 4 styles (component round 2; study then propagate)`
Goal: AT-204: one kit top bar for every page: 0→90 % gradient, slots 1 left button · title · optional bottom line · up to 3 right buttons; no other page-top gradient; more glow. Good options in all 4 looks (Premium/Playful × light/dark), on one example page per case; dev picks; then every page wears it. Replaces: every page-local head and top gradient.
Packet: none (this entry + the rules). Decisions: AT-65/68/73/74/136/204, AT-210..212 (the Playful line/glass already picked); every ID ticked. Look reference: none yet (the options are the study); today = a separate reference sheet. Editor nodes: none.
TEST PLAN: phase 1 = the demo pages open in every look + the new top-bar guard (planted red once); prints. Stop when: phase 1 sheets `at1/u_cl/c2_*.jpg` viewed, report; phase 2 after the pick. Out: world bars + nav bar (C3), panels (C4).
Model: Opus. Report extras: where-used inventory (every page head, file:line), sheet paths, contrast numbers, comments_check = 0.
**Phase 2 now (dev picks 16 Dec, AT-214):** Premium light A, Premium dark B, Playful light A, Playful dark B with a hand-drawn open foot line (build the kit's open hand line on HandPenRule; C4 reuses it for dividers); Playful titles title-medium weight; page colour solid under the whole row; tokens at TsTopBar/TopBarRule; TsTopBar owns its surface and wears TsSurface.OverContentClass over content (AT-213); card TopShade/ChromeBand/TopFade, Media Wrap, md-page-line, Explore and the entry strip move onto it; PageTopGuard allowance 0; before | after ×4 for every changed page, Premium-light pages = the A sheet. TEST PLAN: the phase-2 list in the plan + the guard set. Starts only on the Architect's «Unity free».

### `U-CL C3 · App tab · world bars + nav bar, 4 styles (component round 3; study then propagate)`
Goal: AT-205 + AT-197: the bars over the world (search bar, top bar over the camera, button bars in the world) and the nav bar, one kit look each, more glow and glass; nav bar = AT-197 B frosted pill (light) + see-through in dark. Good options in all 4 looks on one example page per case; dev picks; then every user wears it. Replaces: local world-bar looks (SearchUI search-top, card nav-top strip, any page-local bar paint).
Packet: none (this entry + the rules). Decisions: AT-197/203/205, AT-210..213 (Playful line/glass/context), AT-204 (the page top bar is C2's, not this round); every ID ticked. Look reference: none yet (the options are the study); today = a separate reference sheet. Editor nodes: none.
TEST PLAN: Feature tier as `40` §2 says (the whole EditMode half, which holds the theme and guard fixtures, + the named PlayMode fixtures); phase 1 also the new world-bar guard (planted red once) + prints. Stop when: phase 1 sheets `at1/u_cl/c3_*.jpg` viewed, report; phase 2 after the pick. Out: page top bar (C2), panels (C4).
Model: Opus. Report extras: where-used inventory (file:line), sheet paths, contrast numbers, comments_check = 0.
**Phase 2 now (AT-216):** Premium B with the gold edge and a neutral soft glow (no gold aura), Playful A with a neutral glow (no gold); the glow never clipped at the screen edge; the Premium dark nav pill follows the world density (find its owner); Sticker ring note moot. Move the 6 allowance users onto the kit (SearchUI, PoiCard nav-top/bottom, legacy .nav-bar__*, zoom opacity, MainScreenHost style switch; TimeControl stays A13); guard allowance = TimeControl only. Before | after ×4 for World, Guide, Card and Media pages. Starts on the Architect's «Unity free».

### `U-CL C4 · App tab · panels, 4 styles (component round 4; study then propagate)`
Goal: one kit panel family (level-1 panel on page/over camera, level-2 glass panel, panel on panel, narrow bar panels, sheet/dock) chosen from good options in all 4 looks: AT-203 (panels on panels identifiable), AT-207 (level-2 glass; narrow panels darker), the 15 Dec AT1 comments on volume, glow, dark-layer visibility, gradient; the open hand line (C2 p2, HandShapeKind.Line) for dividers/rules in Playful; the panel/sheet heads built locally (Guide panel, options sheet, AR panel, card menu, Mini) move onto the kit InPanel head. Replaces: local panel paint and local heads.
Packet: none (this entry + the rules). Decisions: AT-203/207/210..217 + the 15 Dec AT1 panel comments (decisions/app-tab.md) + EVERY decision doc that owns a panel (detail-card DC-*: the Guide chat panel's gold comet, breathing gold light, live veil, gold show bar, read-along; media MD-*, navbar, styles, wall-panel, layouts); every ID ticked. **Look reference (dev 17 Dec: «partir da base das maquetes decididas e melhorar»): the decided mockup prints those docs cite, per panel.** Option A = the decided mockup as is; B-D improve it without breaking any decision; nothing is re-invented. Inventory table first: panel × its decision IDs × its mockup print. Editor nodes: none.
TEST PLAN: Feature tier as `40` §2 (the whole EditMode half + named PlayMode fixtures) + a panel guard (planted red once) + prints. Stop when: phase 1 sheets `at1/u_cl/c4_*.jpg` viewed, report; phase 2 after the pick. Out: buttons (C5), item command rows (C6).
Model: Opus. Report extras: where-used inventory (file:line), sheet paths, contrast numbers, comments_check = 0.

### `U-CL C5 · App tab · buttons and controls, 4 styles (component round 5; study then propagate)`
**Amended 17 Dec (dev): runs before C4. CTA first + AT-217 gold rule.** (1) The CTA (main button, lit state) is settled first: the options already decided (AT-25 hierarchy, AT-43 glow values, AT-96 Playful one bold line + gold glow, AT-124 lit by default) shown on the final pages (C2 top bar, C3 world bars, the demo pages, card, entry) ×4 looks, strip (a) gold halo vs (b) gold ring + neutral halo; the Architect picks the recommendation, the dev confirms. (2) AT-217: gold only for CTA and the AI Guide. Inventory every other gold use (file:line, token, what it marks) and give each a non-gold ink option (Selected, dark accents, outlines, world-bar edge), printed ×4; contrast ≥ the NB-99 floors. Then the rest of this entry.
Goal: AT-215: one kit look for every button and control (primary/secondary/ghost/icon discs, chips, segmented, switch, slider, field buttons) chosen from good options in all 4 looks: glass, glow (neutral, AT-216), relief/volume, Playful dark less bold (AT-212), the 15 Dec AT1 comments on volume and glow. Every domain button that paints itself moves onto the kit. Replaces: local button/chip/control paint.
Packet: none (this entry + the rules). Decisions: AT-210..217, the 15 Dec AT1 button/control comments (decisions/app-tab.md) + EVERY decision doc that owns a button or control (detail-card DC-55/61/72/75/92/95/101/106 CTA, guide and recorder; navbar, media, styles, settings-explore-you, entry); every ID ticked. **Look reference (dev 17 Dec): the decided mockup prints those docs cite, per button/control.** Option A = the decided mockup as is; B-D improve it without breaking any decision; nothing is re-invented. Inventory table first: control × its decision IDs × its mockup print. Editor nodes: none.
TEST PLAN: Feature tier as `40` §2 (the whole EditMode half + named PlayMode fixtures) + a control guard (planted red once) + prints. Stop when: phase 1 sheets `at1/u_cl/c5_*.jpg` viewed, report; phase 2 after the pick. Out: panels (C4), item command rows (C6).
Model: Opus. Report extras: where-used inventory (file:line), sheet paths, contrast numbers, comments_check = 0.

### `U-CL · ALL DOMAINS · every page built only from App-tab kit parts (TOP PRIORITY, 15 Dec 21:40; replaces U-PG)`
Dev 21:40: «not the same frame: every page with good structure and component hierarchy, EVERY component straight from the App tab and the global tokens, no different versions of the same thing; the top bar is only one proof. Confirm every level (token, button, bar, panel, page) and every skeleton, and what it should use from the App tab. Clean the whole code.» Phase A (running): 8 read-only Sonnet audits, one per area (kit, card shell, card blocks, media, guide, appshell, wall, find), brief `plans/U-CL/U-CL_audit_brief.md`, outputs `plans/U-CL/audit_<area>.md` + `upg_findings_15dez.md`. Phase A done (241047a). Phase B plan = `plans/U-CL/U-CL_master.md` (target kit §1, page trees §2, duplicates §3, tokens §4, rounds §5, decisions §6 provisional on the recommendations). **Rounds, one Unity job each, in order: K1 guards (ratchet) → K2 TsTopBar → K3a TsText+caption → K3b surfaces → K4 page frame → K5 progress/dots/pills → K6 rows/chips/buttons (+TsOpenRow) → K7 media parts (+TsTransport) → K8 icons (TsIcon only; = U-AT2b) → K9a kit tokens → K9b kit C# constants → K10 kit internals (+ the 4 demo pages = real pages) → A1..A14 areas → Z close-out.** Each round: brief = its §5 row + the cited findings (re-find by symbol; S findings re-derived at step 1); look values out; prints ×4 before/after with named diffs; its guard exceptions shrink.
**Re-sequenced (15 Dec 23:30):** U-AT4 (2)(4) fold into K6/K2; U-AT2b = K8; U-CH phase B rows absorbed (see master §5 notes); U-MD4c look parts wait for A5; U-DC23 waits for A6–A11; U-ST1 (Settings/You, D-29) after K2/K4/K6; U-AT5 p1c after Z.

### (replaced by U-CL) `U-PG · App tab · one page frame on every page (PRIORITY, 15 Dec 21:30)`
Goal (AT-136, dev 21:19 on AT1): «prints must be on the final version; different pages still use different header bars; every block of every page must use the right App-tab tokens». Every page of Media, Guide, Card pages, Settings, Onboarding and Home is built from one frame: the kit top bar (TsTopBar, M9 in `plans/U-CH/U-CH_audit_15dez.md`: thin, 1 left button, title + optional breadcrumb, 0–3 right, gradient form per AT-140), the kit nav bar, kit panels/sheets/rows; no page-local head, plate, band or block paint. Inventory first: every page × its head and blocks today (with prints), the target kit part, the gap. Missing kit parts are added to the kit first, shown on the App-tab demo pages. A guard stops a page building its own head. Also: the 4 U-AT5 demo pages become these real pages (the «plain» Gallery page today shows an empty page with a grey dot).
Packet: AT1 comments 15 Dec 20:54–21:19 (decisions AT-136..141), `plans/U-CH/U-CH_audit_15dez.md` (M9/M10, rows routed to U-CH B that are page-frame rows), `decisions/app-tab.md`. Look reference: the mockup prints the U-ATF rows cite (top bar: AT-65/68/73/74); where pages differ from each other, the mockup page wins, never the Lab. Editor nodes: none expected.
TEST PLAN: guard red on a planted page-local head, green after; fixtures of every touched page; prints ×4 looks per page before/after with a diff list (changes are expected only where a page leaves its own head for the kit's). Stop when: every page in scope wears the kit frame, or a gap is named with its owner. Out: look values (U-AT5 p1c), card block internals (U-DC23).
Model: Opus. Report extras: the page × head × blocks inventory table; the sheet paths.
After U-PG: U-AT5 p1c = the study again on the real pages, each print block with a one-line «you decide: …», Playful dark palette options (AT-138), hand line (AT-137), glass (AT-139), bars (AT-140); then U-AT5 p2.

### `U-AT5 · App tab · look study on 4 demo pages in Unity (options → dev picks → apply at the tokens)`
Goal: the dev (15 Dec, AT1 + MD2 comments) wants the kit's surfaces chosen from real combinations, not element by element: «modern, minimal, premium/playful, wow, immersive, depth, 3D, layers, clean hierarchy and grouping», and Playful with transparency and an AR feel too. Build 4 demo pages in the App tab (Kit › Demo pages) from real screens: (1) Media gallery in the dock over the camera/wall, filter panel open (md-02/md-22); (2) item page md-12; (3) Guide panel with chips (dc-03); (4) a list/settings page with sub-row and controls. Each stacks page → panel → sub-panel → raised button on glass, ×4 looks, over camera and over plain background. Per family, 2–3 named variants: glass (alpha, volume, glow), Premium volume, Playful transparency (light + dark), nav bar, buttons incl. a glass variant, Playful-dark button face softer, controls relief, dark layer separation, Sub-row (A16: line to the tips fading on the arc; bolder chevron on a glass disc; sub-row vs sub-sub-row by relief), TsChevron (bolder stroke, lighter face), chosen contour (soft blur), hint circles, the new TsTopBar (M9: gradient 0→90 %, thin, 1 left button, title + optional breadcrumb, 0–3 right). Phase 1 = option sheets + AT1 section; STOP for the dev's picks. Phase 2 = the picks become the token/kind defaults at the owner, every domain inherits, sheets again.
Packet: `plans/U-AT/U-AT5_comments_15dez.md` (A1–A22, M1, M3, M5–M9, M13, M20 = the checklist; the rest is other rounds). Decisions: `decisions/app-tab.md` (AT-*), DC-82/94, MD-483/649, ST-84/85, NB-99..101; every touched ID ticked or superseded by a new one. Look reference: the mockup prints U-ATF rows cite + `dc3/d06_sub.jpg` (Sub-row) + `md2_media/ly_gal_open_s_{pl,pd,yl,yd}.jpg`; variants are options around those, named, never a silent look change. Editor nodes: none.
TEST PLAN: phase 1 none beyond the demo pages opening green (one fixture); phase 2: GlobalSkinGuard, UiKitGuard, ThemeContrastTests (text ≥ the NB-99 floors on every variant chosen), ComponentKitViewTests, the navbar/Sub-row fixtures by name; planted break red once. Stop when: phase 1 sheets viewed and published; phase 2 the picks are defaults, no domain overrides them. Out: Media page layout (U-MD4c), card diffs (U-DC23), new domains.
Model: Opus. Report extras: variant table per family (values), contrast per variant, sheet paths.
Phase 2 also takes U-CH rows M4/M5 (TsDots), M7 (grab), M8 (stage on Coming-soon), M9/M10 (TsPanelBar), M12 (TsListRow), the StaticStateGuard resets for the study statics and AppPathSceneTests:182 → AT-124. Phase 1b (15 Dec 16:40, before the dev's 21:30 picks): the Architect saw f2/f7/f8/f9 (glass alpha/volume, controls relief, dark layer separation, shadows) barely differ on screen. Add for those 4 families 2 bolder named variants each (D/E) that a phone-length look tells apart, on the same 4 demo pages ×4 looks, camera + plain; one sheet per family + an «A vs strongest» sheet; the dev comments to check against: AT1 «paineis sobre paineis», «dark = página preta com elementos soltos», «Playful dark botões brilhantes demais», «controls mais relevo, não só linhas», «nav bar sem brilho/volume». Defaults unchanged, theme restored byte-equal, AT1 `#u-at5` gets a «p1b» sub-section; do not publish (the Architect does). Runs alone in Unity.

### `U-MD4c · Media · filter panel + gallery fixes (after U-AT5 phase 2 for the look parts)`
Goal: MD2 comments M2, M4, M10, M11, M16, M18, M19 (`plans/U-AT/U-AT5_comments_15dez.md`) + the filter panel built only from kit parts (Sub-row, well, panel as U-AT5 picks): kind order; whole card Media block tappable; moving previews for video/animation/3D/360; filter Field rest = «All items (13)» (say what the orange ball was); md-28 strip rule (normal grid with last row fading; near one row snap, one line fading right, panel fits the row); Timeline view uses the SAME bar instance as the grid (no second wrapped bar); M19 grid grouped by the developer's periods = a quick option study first (3 options, sheets), then build the pick.
Packet: `plans/U-MD/U-MD4b_go.md` «U-AT3 and U-MD4c» + the comments file. Decisions: MD-* named there, MD-649/687. Look reference: md-02/md-11/md-22/md-28 mockup prints. Editor nodes: Media gallery rows touched only if M19 needs a period field.
TEST PLAN: MediaGallerySceneTests, GalleryTileRuleTests (+ strip snap rule), DockSheetSceneTests, UiKitGuard, GlobalSkinGuard; planted break red once. Stop when: sheets ×4 match or diffs named. Out: kit look values (U-AT5).
Model: Opus. Report extras: sheet paths.

### `U-CH · Code health · page composition audit (Media, Guide, App tab, Settings, Onboarding, Home)`
Goal: dev M18: the Timeline view had its own wrapped filter bar = duplicated composition. Audit (skill code-health-review) every page in the six domains for duplicated bars/panels/rows, local paints of kit elements, page-specific copies of a kit component, kit-internal literals (A20); list owner + fix; fix the cheap ones, queue the rest with owners.
Packet: none. Decisions: .clinerules/30, AT-97. TEST PLAN: the guards + the fixtures of touched pages. Stop when: audit table complete, cheap fixes green. Out: look values.
Model: Opus. Report extras: audit table.
Now (15 Dec 16:40): phase A only = read code + existing prints, build the audit table (no Unity, no code change; Unity is held by U-AT5 p1b, then U-AT2). Also in: the filtered strip head «3 media · ● 6 on the wall» (count ignores the filter: say the rule and its owner). Phase B (cheap fixes) after U-AT5 p2. Phase A done 15 Dec (audit file); phase B = M1 (MD-702), M6, G1, G9, O2, O6, K1.

### `U-AT4 · App tab · Unity block (the U-ATF worst kit diffs, fixed at the owner)`
Goal: the kit diffs U-ATF ranked worst (`design_review/at1_app_tab.html#u-atf`, fccc22f), each fixed at its App-tab owner so every domain gets it: (1) Playful hand line = one smooth closed line as the mockup (only thickness varies), no dashed second line in tiles/lists (HandShapeRule; AT-64/67/72); (2) TsField at rest in Premium light = the md-22 raised field (fill + hairline), not invisible (AT-100/101); (3) Premium volume down to the paineis_* prints; Playful gets its own inks on navy, not Premium's warm inks (VolumeRule + Playful theme; AT-77/108); (4) top bar = the mockup's floating form, its title size, a stronger gradient over pictures (AT-65/68/73/74; the Media page side MD-482/570 only through the kit); (5) dark-look contrast on kit pieces: Screen‖Wall, gold-on-gold «In place», slider thumb, list chevrons (one contrast check per look, NB-99 7:1 labels / 3:1 glyphs); (6) glass alphas to their ST lines: panel ST-84 .82, bar ST-85 ~.62, stack .96 (the dock over the wall stays as is: 🔔 dev); (7) a pointer tap never leaves the :focus ring on a TsIconButton (keyboard focus only); (8) Playful segmented wears the hand line as md-02 yl; (9) the display type never breaks a word («TileStori/es»): shrink-to-fit or wrap at spaces only. Card-owned diffs (ghost hero text, card head pill, family tile band) are OUT → U-DC23. Replaces: the local looks each fix removes.
Packet: none (U-ATF rows = the checklist; each row names its prints and IDs). Decisions: AT-64/65/67/68/72/73/74/77/100/101/108, NB-99, ST-84/85, MD-482/570; every ID ticked. Look reference: the mockup column of each U-ATF sheet (`design_review/at1/u_atf/*.jpg`) + the prints those rows cite; one mockup | before | after sheet per fix × 4 looks, ≤ 1600 px wide; no look adaptation.
TEST PLAN: GlobalSkinGuard, UiKitGuard, ThemeContrastTests (+ a kit-piece contrast test per look), ComponentKitViewTests, TopBarPrintsTests, FieldButtonStateTests, the navbar/Sub-row fixtures by name; planted break red once. Stop when: each fix's sheet matches or its diff is named. Out: Card diffs, dock glass, Editor.
Model: Opus. Report extras: sheet paths, contrast table before/after.

### `U-ATF · App tab · capture + inventory (the App tab's final state for the developer)`
Goal: the developer (15 Dec) wants to confirm the App tab's final state: every token family, element, component, panel and page the App tab owns, in today's Unity, ×4 looks, beside its mockup. Build ONE inventory and ONE section `#u-atf` at the top of `design_review/at1_app_tab.html`, grouped Tokens → Elements → Components → Panels → Pages. One row per item: name · owner path · deciding IDs (AT-/NB-/DC-/MD-) · state (= mockup | named diff + where it goes | not built) · sheet. Sheets: mockup | Unity, 1:1 at 390 pt, ×4 looks, at most 3 phones per sheet row, readable at the page width (no sheet wider than 1600 px; split instead). Tokens: one board per family (colours with names + values, type scale, radii, spacing, volumes/shadows, glass, motion) rendered in Unity, ×4 looks. Also a table «Domains on the kit»: per Framework domain (AppShell, Card, Media, Guide, Settings, Find, Wall, WallTime) → raw colours, px allowances (UiKitGuard), GlobalSkinGuard exceptions with their owner round, and kit elements re-drawn locally (none expected). Phase A (docs + code, no Unity) may start now; Phase B (Unity capture) only after U-MD4b p2 frees the lock (one owner). No code change: a defect seen = a row + its owner round, never a fix here.
Packet: none. Decisions: `decisions/app-tab.md` (AT-01..110), NB-99..101, the IDs AT1 sections name; `plans/U-AT/U-AT3_go.md` §2 element list = the checklist (and anything newer in AT1 sections #u-at3a..#u-at3c). Look reference: the prints each AT1 section and U-AT3_go §2 cite. Editor nodes: none.
TEST PLAN: none (capture); every sheet looked at by you before it goes in. Stop when: `#u-atf` complete, every item has a row, every sheet viewed, key scan 0. Out: fixes, Editor tab order.
Model: Opus. Report extras: counts per state (= mockup / diff / not built), the 10 worst diffs ranked by how much they hurt the «premium/playful, immersive, modern» look, sheet paths.

### `U-FX8 · tests · Unity block (CORE-14's 17 EditMode reds)`
Goal: CORE-14 (14 Dec, XML `scratchpad/TestResults_core14_editmode_full.xml`) found 17 EditMode reds on 4ccccc4, most from today's Média rounds. Fix each at its cause, never by weakening the test: (a) a load + Save re-writes `media/m_painting_1..9.json` and the Castelo media files → make the new records round-trip byte-identical (CardDockData, PlaceMediaSetData, WallDataStore ×2, PanoramaWallData); (b) DefaultsPinned: pin `autoplay`/`hand_demo` the documented way; (c) CardStrings `best_of_overline` in Keys.All; (d) RawDebugLogRatchet: the raw Debug.Log in GalleryFilterBar/MediaGalleryPage/MediaService → the project's log helper; (e) ShippedTextGlyph '●' in `md_gal_dock`: use a glyph the shipped fonts hold, or add it to the static font assets the documented way; (f) MediaPointsRow ×4 + MediaRecordRows: the new painting records broke their «the LivingRoom ships N» preconditions → update the fixture to the data, quoting U-MD4b step 0; (g) TaxonomyTableClick: find the cause. Out (name only): VoicePackImporter (→ DA1-1, voices per wall), PanoramaDeviceBuild (the developer's uncommitted Panorama/Content in the working tree — report, don't touch). Also: update `unity-test-run` §5 CORE numbers (EditMode 4244 tests ~36 min; total ~40) and flag the cap breach for the next test-suite review. Runs right after U-MD9b p1. Replaces: nothing. ALSO (from U-MD9b p1, 5a0f222): (a) PlayMode red `PoiCardNavBarSceneTests.AMergedGroupLandsOnEitherFamily_AndOffTakesTheBarAway` (expects media_best_of, gets block_5; likely the synthetic Best-of block from 8833ed2) — fix at the cause; (b) `ThemeTableImport.ImportShipped` deletes ~590 Unity-ahead token lines and resets page-open 0.42→0.3 — make the import keep every UnityAhead row (test: import, no Unity-ahead row lost).
Packet: none. Decisions: none (test fixes); quote the round that caused each. Look reference: none.
TEST PLAN: each red fixture alone, then full EditMode once. Stop when: the 15 in scope green, the 2 named. Out: the PlayMode old reds.
Model: Opus. Report extras: cause per red, one line each.

### `U-MD9b p1 · Média · Unity block (Animate: App-tab + card pieces)`
Goal: part 1 of `plans/U-MD/U-MD9b_go.md` as refreshed by the Média lead (section «After 8833ed2», 877cc66): the Animate App-tab and card pieces, the Checked form (MD-607) incl. swapping the Strong stand-in on md-22's «All» in `GalleryFilterBar.cs`, and the card bar's Animate entry. Runs after CORE-14. Never together with U-MD6c, U-MD5b or U-MD4b p2. Replaces: per the go-plan.
Packet: `plans/U-MD/U-MD9b_go.md` (part 1 + «After 8833ed2»). Decisions: as the go-plan lists, plus MD-676..682. Look reference: the go-plan's exact prints; one side-by-side sheet per screen + filled diff list (visual-check §1); no look adaptation.
TEST PLAN: per the go-plan; refresh scope «all» after USS edits. Stop when: green + commit-ready, every sheet in the report. Out: part 2 (the page).
Model: Opus. Report extras: the sheets' paths.

### `ST1c · Settings & You · study (a Settings page with wow and a clear shape)`
Goal: the developer's ST1b comments, 14 Dec (`decisions/settings-explore-you.md`, the «Dev 14 dez» line). (1) «All settings» inside a button with ⚙, clearly not the ✕. (2) Item CC and 1× save for all and stay visible. (3) The Settings page redesigned: clear hierarchy (indent, colour, titles, lines); each area recognisable without reading (icon, picture or area background); modern, immersive, AR-flavoured but simple; preview blocks that show a setting's effect live where possible; research ≥ 5 references (settings pages that feel alive) with sources. (4) Per area, the few settings a visitor would enjoy choosing «like a developer» (e.g. another mascot in Guide settings): list, keep only the useful ones, say why. (5) Not now: the «Later» group and the LOD sliders (note only). Recommended whole first, then ≥ 2 options for the page shape. Phone portrait, Premium light. Reuse App-tab parts (AT1 checklist, ED-15): «existe: <dono>» or «nada encontrado». Replaces: ST1b's page look where it differs.
Packet: none. Decisions: `decisions/settings-explore-you.md` (SE-01..36 + the dev line), `decisions/detail-card.md` (DC-339..367), `decisions/app-tab.md` (AT-44..60). Look reference: `design_review/st1s/st1b_*.jpg`. Editor nodes: as proposed.
TEST PLAN: none (study); every print looked at. Stop when: section `#st1c` at the top of `design_review/st1_settings.html` + new SE lines (next free SE-37). Out: Unity code.
Model: Opus (the Settings lead). Report extras: print paths, reference list, open questions with recommendation.

### `U-AT2 · App tab · Unity block (engine guards + nodes by id)`
Goal: AT1's engine part (accepted 14 Dec): AT-49 element sizes to `ElementTokens.uss` + `--ts-type-caps` once, AT-51 the token guard over every Framework sheet (SearchUI rgba → token), and code calls Editor nodes by id (~45 sites; guard: no node number in code). Then the Architect swaps the tab order in the index (ED-12..17, order A). Runs after U-MD4b p1 (one Unity job). Replaces: per AT1 §A.5.
Packet: `design_review/at1_app_tab.html` (§A.5, §B). Decisions: AT-44..60, ED-12..17. Look reference: none changes (prints before/after must match). Editor nodes: none move.
TEST PLAN: the new guards red on a planted case, green after; EditMode CORE. Stop when: green + commit-ready. Out: the per-domain fix blocks (they ride each domain's next round).
Model: Opus. Report extras: the guards' exception lists. (AT-46 and AT-54 moved to U-AT3; if U-AT3 ran first, read «existe».)
ALSO (U-ATF scan, 15 Dec): (a) the literal guard must also read `Media/Runtime/Page` (46 literals, 40 in MediaPageTokens.uss) and `Wall/OnTap/World` (72): extend the roots, list today's as allowances with their owner; (b) `CardIcons.VectorGlyph` is a second icon painter (Tick, Cross, Star, Thumbs, Play/Pause/Stop, FullScreen, Gear, Close, Sliders…; Feedback, AudioGuide, Preview, Video blocks) against AT-97 «one drawing per icon» → those glyphs move to TsIcon at the kit owner and a guard stops a second painter.
U-CH adds (15 Dec, `plans/U-CH/U-CH_audit_15dez.md`): guard gaps GG1–GG7 (incl. M15 roots), G5 TsSheet «head off», K2 one progress track, M2/M3 wall-dot kind and M11/G7 caption kind (proposals → dev before building), M13/M14/G8 painters → kit, H1 TsOpenRow. Queue (15 Dec 16:40): runs right after U-AT5 p1b frees Unity, before U-AT5 p2; touches no look value (prints before = after). Part 2 (added 14 Dec, ED-18/19 → ED-20/21): the Editor's top, with neutral tabs and one compact top row. Go: `plans/U-AT/U-AT2_editor_top.md`; prints `design_review/at2/at2_editor_{top,tabs}.jpg`. Same job, after part 1.
Done 15 Dec: part 1 steps 1/2/3/4/7/8 (7283ab3) + K2 (44153e6). **U-AT2b** (open, after U-AT5 p2): AT-97 = first a kit option on TsIcon/UiIcons (per-icon stroke share + filled, odd-even fill; shown on the App-tab icon demo), then port the 14 VectorGlyph shapes pixel-equal (10 clients, card gallery prints 169) and delete the painter; then step 6 painter guard (GG4/M13/M14) and step 10 `.ts-guide-cap` → caption rename. Also: thin TsProgress on the App-tab Progress demo if U-AT5 p2 did not add it (Q-C). Then part 2 (Editor top).

### `U-MD4b p2 · Média · Unity block (the gallery in the dock over the wall: md-02, md-10, md-28)`
Packet: `plans/U-MD/U-MD4b_go.md`, «Goal · part 2» + «U-AT3 and U-MD4c» + «Part 2 after 8833ed2» (binding where they differ) + what it says to read. Runs after U-MD5b (bd9a37a): the Timeline view (TsTimeline, MediaTimelineView) must also work in the dock (same page instance, MD-670); the head plate in the Timeline view and the Field's rest words «· all time · ● N» (md-02, MD-388) are this round's. Kit parts only (U-AT3a..c: hairline outline, `--ts-button-pad`, `well`, TsChip, TsVeil, TsSheet); a kit defect = fixed at its App-tab owner (.clinerules/30).
Decisions: the packet's lists (MD-636..688, MD-388, MD-649/650/667/670/671) + MD-692..696; every ID ticked. Look reference: md-02, md-10, md-28 (`proj_guides/domains/media/screens/`) + the packet's looks; sheets mockup | before | after ×4, 1:1; no look adaptation. Editor nodes: per the packet.
TEST PLAN: per the packet + MediaGallery/MediaTimeline/CardGallery fixtures by name, GlobalSkinGuard, UiKitGuard. Stop when: sheets match or each diff named.
Model: Opus. Report extras: the sheets' paths.

### `U-AT3 · App tab · Unity block (global elements at their mockup default + skin guard)`
STEP 1 must re-read, for each element, every line that names it in decisions/*.md (grep the element's words, not only the IDs in the go-plan §2) and say in the plan what it added. ALSO: Playful-dark bar labels are 6.06 (Animate) / 6.19 (Games), under NB-99 7:1 — fix with the label colours (E5). The Checked form (ring + badge, 5a0f222) already sits at the kit owner: U-AT3 only restyles its rim. Goal: AT-61/62 + MD-687 (dev 14 Dec, top priority): every App-tab global element has its final mockup design as the Unity default at its owner, the domains' local re-designs are deleted, and a guard stops a domain from painting a kit element again. Part 1 (U-AT3a): the guard, Sub-row (DC-94 d06), chevrons, the 4 button states + the chosen soft-blur contour, bar labels in their button colour + the cradle (NB-101), panel + raised-well kinds (the contract U-MD4c reads), the demo ring (MD-685). Part 2 (U-AT3b): segmented, chips, veils, show frame + camera frame, Screen ‖ Wall icons, the guard's list down. Runs right after U-FX8, before any other look block; U-MD4c right after part 1. Replaces: the local looks listed per element (deleted).
Packet: `plans/U-AT/U-AT3_go.md`. Decisions: the go-plan's §2 ID chains (AT-25, AT-43, AT-61/62, NB-99..101, DC-82/94, DC-155, DC-173/210, MD-483, MD-649, MD-671, MD-680, MD-685..687, ST-53..89); every ID ticked. Look reference: the go-plan's prints per element (d06_sub, r13_board_cta, md18_bd_chev, md21_nav_bars, md-22, dc-08, m10_b_motion + the ly_* looks); one mockup | Unity sheet per element × 4 looks, phone portrait; no look adaptation. Editor nodes: none move.
TEST PLAN: per the go-plan §7 (GlobalSkinGuardTests new, red on two planted lines then green; the kit guards kept; ButtonStateRuleTests, DemoHandRuleTests, ShowFrameRuleTests; ComponentKitViewTests + the navbar/Sub-row fixtures by name). Stop when: per part, sheets ×4 with diff lists, guard green with its list, tests green; part 1 also delivers the §3 contract. Out: the Media filter panel build (U-MD4c), card head layout (U-AP1c), Mini commands, Open row move, Checked form.
Model: Opus. Report extras: the sheets' paths, the ring measure, the guard list before/after, every deleted local look (path:line).
AT2 addition (14 Dec, AT-63..65 → AT-66..69, accepted provisionally): part 1 also builds **E0 the top bar** first (`TsPanelBar` Top form: one owner for the card, Media pages, Settings and the Guide panel), the **group colours** in E5 (new `--ts-family-*` values) and **E13 the Playful hand line** (one closed line, normal 2.1 / bold 3.4). Look reference: `design_review/at1_app_tab.html#at2` + `design_review/at2/at2_*.jpg`; the go-plan §2 E0/E5/E13 and §11 Q7-10. Editor nodes: 1.2.10 Balloon «Line thin/thick» → normal/bold, «Line breaks» goes; 4.6 «Top bar», «Top bar buttons» → references to 1.2.4 Panel bar.
