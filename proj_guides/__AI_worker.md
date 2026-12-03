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

## `And now: Lab round L3h -- A entrada repensada (fecho) · prints por abrir, páginas da criança, test9l`
GATE: Lab. `python build.py` at 0. Heavy lock `%TEMP%/ts_heavy.lock` (packet §4 rule; a Unity builder shares it: take it per batch, release between batches, 10 s after releasing; wait with one `run_in_background` job). Commit nothing. Design before tests (skill `visual-check` §1). No new features.
Goal: L3g's new entry (committed baa97f6; its report facts below) is fully seen and its tests are green, so Unity can build it next.
L3g in one line: Start (no button, holds ≥ 1.2 s) → consent as two lists (Yes green on the right, same size as No) → O teu estilo (look + live preview) → A tua visita (audience, language) → Azu's welcome (Guia-me / Por minha conta) → the wall's photo with the camera panel (Ligar a câmara / Continuar sem câmara; refused → Continuar com a foto / Abrir Definições; no-camera mark reopens it) → Allow → finding → found → tour or look line. Prints `_4.2_TileStories_Lab/design_review/l3g/`, OK page `design_review/l3g_ok.html`, scratch tools `C:/Users/franc/AppData/Local/Temp/claude/40339de5183b80ad/2bab6f8c-33fb-4cd2-9e78-7d5d95377279/scratchpad/l3g/` (lock runner, print states, OK page generator: reuse).
Build (in order; each: print → open → judge → fix → reprint):
1. **Reprint and open** every L3g sheet fixed but not reprinted: `start`, `consent` (Playful Yes green), `look` (phone-landscape preview overflow, tablet-landscape preview height), `visit`, `hello`, `panel` (tablet-landscape padding). Open the never-opened ones: `picks`, `panel_ask`, `refused`, `flow_y`, `flow_l`. 4 looks × 4 formats; good = nothing cut, foot buttons on screen, one focal point, words ≥ 4.5:1 on real pixels.
2. **Batch C (never printed):** the guardian's consent, the child's assent, More (privacy), consent in study mode, in the new two-list form; 4 looks × 4 formats. Text size on tablet portrait: the consent's lists read small: apply the format's type factor if under the phone's apparent size.
3. **test9l** pins the old flow (Hello first, Show me how, Skip-all, Try again, Explore): rewrite it on the new order (the `gd8_*` scenes are already updated); each changed check seen red once on a planted break.
4. **test10x** (Editor tree / index parity) with the three new 1.3.2 rows and 1.3.4 "Without the camera"; `render_index.py --check` 0. The hand-edited `counts.rows` / `counts.decided` in `EditorIndex.json`: regenerate them the normal way (never by hand) and confirm the same numbers. Do NOT stage or edit `proj_guides/_6.1_Editor_Index/render_index.py` beyond what the render needs (a Unity lane added `M3a`…`M3k` to `STRICT_BLOCKS`: keep it).
5. **Reds L3g left unexplained:** test11y [labels] "offOv", test11z [ontap] Media chooser, test11z [onb] rerun: new from L3g or older (compare with `git stash`-free means: run on a HEAD~1 copy under `%TEMP%`)? Fix if L3g's.
Then tests: `test15q`, `test9l`, `test10x`, `test11y`, `test11z`, `test13r`; first runs over 20 min accepted (name the times).
Stop when: 1-4 done; budget stop order 5 → 4 → 3 (never 1-2). Budget ~250 k.
Out: Unity files (except `EditorIndex.json` counts of step 4), paid media, new features.
Report: round-close + the walk table; the OK page updated (batch C added) in visitor order; exact paths; commit message.

## `And now: Unity block M3a (part 2) -- Wall · Fechar as mudanças puras: o vermelho do Show on Wall, os testes, CORE`
Brief: `_6.15_Foundation_Review/M3_brief.md` section M3a (context only). No plan gate. Heavy lock: packet §4 rule; a Lab round may hold it: do the pixel-free reading first, wait with one `run_in_background` job, never foreground sleeps. Commit nothing.
**Hand-off from part 1 (2026-12-03; it wins over the brief):** steps 0, 1, 2, 4 and most of 5 are built and compile, UNCOMMITTED in the tree (165 paths: `C:/Users/franc/AppData/Local/Temp/claude/40339de5183b80ad/2bab6f8c-33fb-4cd2-9e78-7d5d95377279/scratchpad/m3a/paths.txt`; report facts below). Step 3 (`WallMarkerStyle`) is NOT yours: it becomes its own part later. Never write `EditorIndex.json`; never touch Lab files.
- Built: the kit placed in `Wall/Runtime/{Data,Records,Rules/*}` + `Wall/Tests/EditMode` (104 tests; `WallLifeLookRule`, `WallLifeTriggerRule` + tests and `WallUnits.MediaPlane` held back for M2a5); `WallConfigData` split into 6 files; `WallSession.ApplyMarkerSettings` writes by id (`FromJsonOverwrite`), `ReconcilePlaces`, `LivePlayModePlacesApplier` (Order 25), rig reconcile on the window's Undo / Redo (`ReconcileRigPlaces`), `SearchSceneFixture.MustReload` copy branch → Assert; `PlaceText.Name/Summary` (11 runtime reads); `WallSessionSurfaceTests` (pins 9 `Apply*`); EffectKinds / MotionRule "idle".
Steps, in order:
1. **The red:** `PoiCardSceneTests.TheLamp_ShowOnWall_ARealTapDropsTheCardToPeek_TheRightMarkerStaysLit_AndNeighboursAreTheNearestPoints` fails in fixture order ("every other marker dimmed, expected 25, was 0"), green alone; green in last night's FULL (before 367c390). Find the cause: read `git diff HEAD -- TileStories/Assets/Framework/Wall/Runtime/Session/WallSession.cs` first (prime suspect: the reconcile keeps / replaces `SpawnedMarkers` or the selection-clear on a changed set, run by an earlier test's push or a second `SpawnPOIs`); if not found by reading, run the fixture once with HEAD's `WallSession.cs` swapped in (copy aside, restore byte for byte). Fix the cause, never the assertion. Fixture green twice in order.
2. **EditMode half** (one run): the kit's 16 fixtures, `RulePurityTests`, `DataInertTests`, `StaticStateGuardTests`, `StaticStateResetTests`, `WallDataFilesTests`, `WallDataBakeTests`, `WallDataFileMapTests`, `LiveSyncFieldMatrixTests`, `LodZoomLiveSyncTests`, `LivePlayModeConfigTests`, `LivePushFamiliesTests`, `ServicesMotionRuleTests`, `WallSessionSurfaceTests`. Each new test (live places ×2, surface guard) seen red once by a planted break, reverted.
3. **LivingRoom open + Save in the POI Editor: 0 files changed** (`git status` on `Apps/LivingRoom/Data/` before / after).
4. **Walk:** the wall at phone portrait and tablet landscape × Premium light, Playful dark (`AppLaunch.Preset = Wall`), judged against `TestEvidence/Gate/` and earlier Wall prints: markers, labels, dimming as before; live add / delete / Undo frames taken after the LOD settles (part 1's 5-frame shots caught the reset flash: accepted for the dev-only path).
5. **One CORE** (`Core` PlayMode, then full EditMode). Zero failures, or each red named with its cause.
6. If budget remains: the tap-flake repeats (20 each, alone): `SearchSceneTests.ARealMarkerTap_Selects_DimsTheOthers_OpensTheCard_AndASecondTapClears`, `SearchSceneFixture.IsEmptyAround`'s mis-tap; cause or "not reproduced in 20" (no `[Retry]`).
Out: step 3, the live rig drag (part 1's question 1: taken, (a), goes with step 3's part), new features. Stop order: 1 → 2 → 3 → 5 → 4 → 6. Budget ~250 k.
Report: round-close; walk table; the red's cause; runs with times; the full path list (part 1's + yours) in `C:/Users/franc/AppData/Local/Temp/claude/40339de5183b80ad/2bab6f8c-33fb-4cd2-9e78-7d5d95377279/scratchpad/m3a/paths2.txt`; one-line commit message.
