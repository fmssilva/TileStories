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
- **Heavy lock** (`%TEMP%/ts_heavy.lock`, shared by every lane): take and release in one guarded block (`if mkdir "$L"; then … ; rm -rf "$L"; fi`): never a bare `rm -rf` after a `mkdir` that may have failed (it deletes another lane's lock). `owner.txt` = lane | tier | what | time. Hold it only while a build, run, capture or index write runs. After releasing, wait 10 s before re-taking. Waiting: poll every 1-2 s, one waiter, give up at 8 min, retry later.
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

## `And now: Lab round L3e -- Fechar o caminho · On tap ao baixo, escala do texto em tablet, prints por ver, testes vermelhos antigos`
**Hand-off (2026-12-03 morning; it wins over the text below):** step 1 is DONE and committed (test15q green; MUTATE runs to the end). You start at step 2. Facts from the last worker:
- Fresh prints, never opened, in `design_review/l3e/` (`a_assent`, `a_study`, `a_more`, `f_hello_in`, `f_hello_choose`, `a_refused`, `a_cardfull`, `a_xpcam`, `a_offer_l`, `classes`, and the baselines `tap_land_a`, `tap_xl_a`, `tap_port_a`, `tap_tab_a`, `doors_a`): step 2 = open and judge them (good = nothing cut, foot buttons on screen, one focal point, no pointer under the offer in landscape), fix, reprint.
- Step 3, the cause is found: `tapBand()` (`world/on-tap.js` ~179) assumes a foot bar; on 844 × 390 it leaves ~198 px, `tapSpotKeep` returns null and the float docks. In landscape the bar is a rail: bound the band by the rail's left edge and the search's bottom (`pointersFit` in `world/pointing.js` detects the rail the same way). Fan-out: a landscape class on the float set from the band's height in `tcpClass`, `.tcp--ly-fan` as a row (picture left, words + the `.tcp-plate--on` row right), `tcpFit` sets the words' padding from the row. Bunch: `tapPaint` forces `o.place="above"` for a balloon: in landscape let it stand beside, with shorter `TAP_DECL.bunch.hand_pt` / `len_pt`.
- Step 4 proposal (not built): the wall welcome (`world/wall-welcome.js` `wlToast`, `.css`) keeps every door (tests and the 1.3 rows count them): the main door full width, the themed route one soft button, Play / Watch / Just look around as one row of text links.
- Step 5: `D.theme.formats` (`core/theme.js` ~774) has only `--ts-fmt-type`; add title and body factors there and apply where the text step multiplies `--ts-size-*` (~831).
- Also: about 135 PT strings in `core/words.js` are still formal (Toque, Escolha, o seu…; `wl_doors` "como quer começar"): convert all visitor words to informal "tu" (a mechanical pass; then `words_csv.js --check`).
- A test that shows a "once" unprompted record twice in one page must start a new visit first (`ui.unp.visit=null`).
- Tools to reuse: `…/scratchpad/l3e/` (`run.sh` guarded lock runner, `jobs.py` + `l3e_states.py` + `shots.py` sheets, `probe.py`, `ed.py`). Waiting on the lock: one `run_in_background` job, never foreground sleeps.
GATE: Lab. `python build.py` at 0. Heavy lock `%TEMP%/ts_heavy.lock` (packet §4 rule: guarded take/release, 10 s wait after releasing). Commit nothing. No plan gate; the developer is asleep: you decide. Design before tests (skill `visual-check` §1).
Goal: close what L3d left, so the Lab's path from loading to a first tap is finished in the four looks × four formats and its tests are green.
Read first: L3d's and L3c's open points (below); prints `design_review/l3d/*.jpg`, `_6.14_Design_Research/R3_ontap/prints/lab3/*`; `proj_guides/design_examples/`.
Build (in order):
1. **`test15q` [path] pack offer is red** (`{"on":false,"btns":0}`: the offer never showed in the test): find whether the app or the check is wrong (the unprompted slot may be held by another offer; the print `l3d/r2_offer` shows it working); fix; run `test15q` + `MUTATE=1` (L3d's mutation run aborted on a click timeout at "Turn on the camera": fix that step too; the pack-offer and pointer checks must be seen red once).
2. **Open and judge every print L3d made but never opened** (its walk table's "open" rows): child's assent after the button fix, consent in study mode, privacy More reprint, Hello entrance frames, Hello → Choose frames (the seek version), camera refused, card at Full with the ✦ after Close, Explore with the camera on, first wall with the offer in phone landscape (a pointer peeked under the offer), the unprompted classes safety and tip. Reprint after the last source edits (the page on disk was one edit behind). Fix what is not good.
3. **On tap in phone landscape:** Fan-out and the bunch get a landscape form instead of docking (Fan-out: picture left, words and buttons right, one piece; the bunch: a shorter held bunch beside the marker); Media open in landscape; Media open at text XL on the bunch (the kinds crowd the right edge and the marker label). Print 4 looks, 0° and turned.
4. **The general or themed visit question** (the wall welcome; L3d: "shown, busy, not redesigned"): make it as calm as the other Choose questions.
5. **Tablet type scale app-wide:** one factor per format for titles and body beyond the entry (Explore, You, Settings, the card, On tap); print before/after; put the factors in `D.theme.formats` (the Unity `ScreenFormatRule` reads the same table).
6. **Editor:** 2.7 Compose rows changed one by one with the phone printed (drop or grey what no longer applies after L3c); the Editor's wall word row ("this wall's" Aa row: edit, Undo) printed and checked; index rows: Start › Picture, 1.3.4 "A phone without AR", a "This wall's words" reference row at Places › 3.1 (under the lock; `render_index.py`, `--check` 0; list the ids).
7. **Old reds:** test13d ([continue], [ambient], [marks]: a story offer holds the slot: dismiss it in the setup or measure from when the slot frees), test9l "words and their owners", test10v ([editor] lip draws the same in Premium: assert on a look that has a lip; [theme] Playful choice fill).
8. **Kit findings in the Lab's code:** battery saver = one step down + the Calm floor (code, header and index row agree); guidance tips ask the unprompted manager before showing; the pack offer reports taken / not now to the manager; no `session end` on page close; the privacy sheet's On re-runs the child's steps when the visitor is a child; one field for "once"; "Tap to go on" after a call whenever anything was paused; onboarding reruns until finished after a kill mid-way; the loupe joins the one foot control; Start Off + camera refused goes to Explore; crop the dark photo border of `assets/wall/lisbon_1755.jpg`.
Then tests (after the walk): `test15q` (+ MUTATE), `test15nb`, `test15n`, `test15k`, `test15l`, `test13d`, `test9l`, `test10v`, `test10e`, `runtest8 -tabs app,global`; new checks for what you fixed, each seen red once. First runs over 20 min are accepted this round (name the times).
Stop when: steps 1-4 done and judged, the listed tests green or each red explained. Budget stop order: 8 → 7 → 6 → 5 (never 1-4).
Out: new features, Unity files (except `EditorIndex.json` rows of step 6), paid media (the guide's PT lines changed to "tu": list the lines to re-render; do not render).
Report: round-close template + the walk table; the PT-PT OK page updated in visitor order; index rows by id; exact paths; commit message.

## `And now: Unity block M2b2 -- AppShell · Consentimento e Olá (continuação)`
Brief: `_6.15_Foundation_Review/M2b_brief.md`, sections "Shared by every part" and "And now: Unity block M2b2". No plan gate; the developer's decisions there stand. Heavy lock: packet §4 rule. Commit nothing.
**Hand-off from the last worker (2026-12-03; it wins over the brief's text):** done and committed: the Lab's words re-imported (1828 words), LivingRoom's wall words from `lab_src/wall_words.csv` (`WallWordImportMenu`). No consent, Hello or flow code is in the tree yet. Your steps, in order:
0. Two real-click POI Editor tests are red only when Unity is behind another window: `NavigationBarEditorTabTests.RaisedDepth_IsASliderUnderRaisedOnly_ARealDragWritesIt_OneUndoStep` (the drag does not lower the depth) and `ProfilesEditorTests.TheAudiences_AddRemoveAndMove_ThroughRealClicks_…` ("Move later" lands wrong). Make them focus-free (skill `unity-playmode-fixture`: events sent to the window, never dependent on focus or on the OS cursor); rerun alone with Unity behind.
1. Print Start, 4 looks, phone portrait, EN + PT: "Lisbon · before 1755" shows from the wall's words; PT in "tu".
2. The first pages' frame: drafts are parked in `TileStories/TestEvidence/AppShell/M2b2_handoff/` (never compiled, never viewed: treat as a draft to check, not as truth): `EntryPageView.cs.txt`; `GeneratedSheetSpec_entry_tokens.patch` (adds `--ts-entry-body / -note / -eyebrow / -hello / -line / -figure` to the generated sheet; accepted: apply to `Services/Runtime/Ui/Theme/Rules/GeneratedSheetSpec.cs`, regenerate through `ThemeUssGenerator.Write`, `ThemeUssStaleTests` green); veil sprites `EntryVeil{Figure,FigureLand,Words,WordsLand}{,Dark}.png` + `veils.py` (the Lab's veil with alphas converted for linear blending); `MascotStill.png`. Move what you keep to `AppShell/Runtime/Onboarding/Screen/`; write `.entry-page*`, `.entry-bg--figure` / `--words` in `Entry.uss`.
3. `ConsentView.cs` + the privacy view over `ConsentFlowRule`; a small `AppConsent` port (ages 18 / 13, metrics On by default; M2a6 feeds it later) in `StaticState.Entries`.
4. `AppScreensHost` entry-layer show / clear; `AppLaunchHost.Begin` sets `PagesOn = true`, `MetricsOn` from the port, `Consent` from `AppMetrics.Session.Consent`, Choose's page Off (M2b3 builds it).
5. Hello: `Guide/Runtime/Mascot/Screen/MascotFigureView.cs` with the still picture first (the live 3D model is a later step if budget allows); import its USS in `TileStoriesTheme.tss`.
6. The gallery's Hello and Consent pages (`ComponentGalleryPages.cs`), the visual walk, the tests, one CORE.
Traps found: the Lab's final CSS wins over the brief: a figure page's band is 44 % (30 % on a landscape phone); words pages: band 24 %, veil 40 % at the top (82 % on a landscape phone). `--ts-touch-target` is 48 px. The Lab's language chip is an ink-filled pill (`TsSegmented` needs an override in `Entry.uss`). `StudySession.Answer(false)` removes who said yes: Unity needs its own memory of "was a child". No unprompted host exists yet (M2a6): no shown / taken / notnow. `TestWall` is LivingRoom's data: a test over it uses keys the wall does not hold. `rise` and `fade` presets carry no stagger: delay each part by `--ts-stagger`. Unity blends in linear colour, CSS in sRGB: measure the words' contrast on real pixels (≥ 4.5:1).
Look to match: `_4.2_TileStories_Lab/design_review/l2f/consent.jpg`, `l3d/r2_guardian.jpg`, `r2_more.jpg`, `r2_hello.jpg`, `l2f/f_entry.jpg`; structure and words: `lab_src/src/feedback/feedback.js` + `.css`, `guidance/present.js` at HEAD. Words only through `AppWords`.
Walk (before tests): Premium light / dark, Playful light / dark × phone portrait, phone landscape, tablet portrait, tablet landscape for consent, More, guardian, assent, Hello; each button pressed; entrance / exit frames at ≤ 60 ms; text XL; side by side with the Lab; the table in the report. Tests: each new one seen red once. Stop order if short: 5's live model → the gallery pages → text XL prints (never 3-4).
