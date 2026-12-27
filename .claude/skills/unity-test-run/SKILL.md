---
name: unity-test-run
description: Running TileStories Unity tests through the MCP - parameters, the Editor-log watcher instead of polling get_test_job, TestResults.xml, run times, orphaned jobs, batch fallback, Editor log. Must-read at STEP 1 of every Unity block.
---

# Unity test run (worker; Architect when rerunning a claim)
Rules: `40` §3-§4. Paths, lock, restart: §7.

## 1. Before
- `mcpforunity://editor/state`: `tests.is_running` + `compilation.is_compiling` false. A job runs → wait; never cancel (loses results).
- Compile outside Unity first: `tools/compile.py` 0 errors (seconds; the same as VS Code). Then one `refresh_unity` just before the run job (the only Unity compile) → `read_console` (Error) = zero `error CS`. Comment- or header-only edits need `compile.py` only, no new Unity run.
- Close capture/helper windows (they steal focus from real-click tests).
- Before any run: `execute_code` `return TileStories.Editor.EditorAutomation.Preflight();` → `[Preflight] ready` or a refusal naming the scene / rig count / running job. Fix what it names; never save or clear for it. Every test run is unattended by itself (`TestRunBoundary`): questions answer Cancel and log.
- Any run/build: ≥ 4 GB available (`(Get-Counter '\Memory\Available MBytes')`), else wait. Low because idle `AssetImportWorker`s are back (a Library wipe resets it) → `execute_code`: `EditorUserSettings.desiredImportWorkerCount = 1; standbyImportWorkerCount = 0; idleImportWorkerShutdownDelayMilliseconds = 30000; AssetDatabase.ForceToDesiredWorkerCount()`.

## 2. Parameters
- Feature: the fixtures the round file names + their grep readers, by `test_names`; EditMode and PlayMode named in one go. Never the «EditMode half» (old tier). Print walks are `[Explicit]`: they run only when named.
- PlayMode: `test_names: ["TileStories.Tests.CardVideoGalleryTests", ...]` — JSON array; a comma string = 0 tests.
- Gallery cases: `group_names: ["CardGalleryTests\\..*\\(\"quick_facts"]` (regex over full name + params).
- CORE: `category_names: ["Core"]`, PlayMode → EditMode.
- Card review phase: the component's selection (`_Test_Suite_2.md` §3.2: one `test_names` run + one `group_names` run) + `category_names: ["CardSmoke"]` alone.
- `[Explicit]` doesn't exclude from unfiltered runs; MCP can't exclude a category. `category_names` also runs `[Explicit]` tests (Unity matches the fixture's category): a domain's suite = its fixtures in `test_names` (U-TEST-SPEED: Wall by category 898 s, by names 589 s).
- **Select by exact fixture names** (`test_names: ["TileStories.Tests.AppPathSceneTests", ...]`): a fixture's `[Explicit]` print walks stay out (reported Skipped). A `group_names` regex matches each test's own name, so it also runs every `[Explicit]` `Prints_*` it matches: never use one for a feature, CORE or FULL run. A print walk runs only by its own full name.
- FULL = `tools/test_chunks.py`: `plan` packs the fixtures (Unity's test list, written by `TestRunnerApi.RetrieveTestList`) into chunks of ≤ 14 min by measured times; each PlayMode chunk is one `test_names` run; EditMode is one `assembly_names` run of the test assemblies; `merge` joins the chunk XMLs, `sum` lists the reds, `times` writes the per-fixture CSV.
- Every PlayMode run checks fixture leaks (`FixtureLeakGuard`, U-HEALTH): a fixture that leaves a scene object or a kept-alive object turns the next fixture's first test red with «<fixture> left behind: …». Fix the leaving fixture (a wall scene: `AppTestScene.Leave`), never the guard.
- Test assemblies: 2 + Live (`Tests/EditMode` → `TileStories.Editor.Tests`, `Tests/PlayMode` → `TileStories.Tests.Runtime`). Architecture guards run in the EditMode half.

## 3. Wait without polling
- Unity stays behind: `40` §4 (watcher, Game view «Play Unfocused», no windows). `get_test_job` raises Unity via the server's focus nudge (`utils/focus_nudge.py`, can't disable).
1. Before `run_tests`: `stat -c %s "$LOCALAPPDATA/Unity/Editor/Editor.log"`.
2. Start; one line: what runs + expected time (§5).
3. One `run_in_background` Bash watcher (never Monitor): wait for `[TestRun] ended` **after that offset**. If Editor.log does not grow during the run (seen 23 Dez, U-VEIL-GLASS; always after a restart by `OpenProject`, 27 Dez), wait on the mtime of `TestResults.xml` instead (take the mtime just before `run_tests`).
4. Sleep: no Unity call until the watcher wakes you (the hook `test_job_guard.py` denies an early `get_test_job`; a deny = keep sleeping).
5. On wake: `get_test_job` once. (`editor/state` reads don't nudge.) Report the server log's «nudge» count since round start = 0.
- "Background" only if both `TestRunBoundary` lines say `(Unity behind)`; "(in front)" = green but proves nothing about focus.
- While a run goes, edit only outside `Assets/` (a saved `.cs` recompiles when a Live test enters Play Mode → "Unexpected assembly reload", run lost).
- Full EditMode: confirm the end with `get_test_job` once; a Live test's `[TestRun] ended` mid-run is not the run's end.

## 4. After
- **Copy `TestResults.xml`** to `TestEvidence/rounds/<round id>/<run>.xml` now (`round_check` reads it there) (all failures; job shows 25; next run overwrites). Per-fixture times: `TestEvidence/Harness/fixture_times.csv`.
- Zero failures; new tests present by name; unchanged total = stale build.
- After a fix: rerun only the red cases (`test_names` of those cases). The round's whole selection runs once, last, after the last code edit. Never `get_test_job` with `wait_timeout` (the hook denies it); wait on the Editor.log watcher.
- Update §5 when a time moves > ~10 %.

## 5. Run times
- Full EditMode 24.8 min (5257 tests, 4 assemblies, U-HEALTH 27 Dec); it runs only in FULL. CardSmoke ~1.3 min (22).
- CORE = category `Core`, PlayMode (85, 3.3 min) then EditMode (162, 0.5 min): ~5 min with entry and reload. Cap 15. List: `TestEvidence/rounds/U-HEALTH/core.md`.
- FULL: ~130 min (U-HEALTH 27 Dec: EditMode 24.8 + PlayMode 105 in 8 chunks of 4-20 min, 2203 tests; slowest CardGalleryTests 13.8 min, `times_playmode.csv`). Over the 60 cap: next test-suite review. Play Mode keeps statics from run to run (no domain reload), so restart Unity before a FULL and before confirming an order-dependent red.
- **A full run suddenly far slower → restart Unity first** (§7).

## 6. When things go wrong
- No start / 0 tests / "running" with an empty log → console `error CS` first.
- Edits not picked up → `execute_code`: `AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport)` + `CompilationPipeline.RequestScriptCompilation()`.
- **Orphaned job** (reload mid-run; later runs refused): Play Mode off, nothing progressing → wait 5 min since its last update → one `refresh_unity` compile=request (`[TestJobManager] Clearing stale job`). Still there → report: Unity restart (§7).
- Aborted run → delete `Assets/InitTestScene*.unity` (open another scene first if active).
- Stalled call → assume a modal; report; queue nothing.
- **Editor log** (+ `Editor-prev.log`): read before guessing; rank repeats (strip digits, `sort | uniq -c | sort -rn`). Deleting it fixes nothing.
- Once per machine: Preferences > Asset Pipeline > Auto Refresh = "Enabled Outside Playmode" (`kAutoRefreshMode`=2). Doesn't guard EditMode runs.
- **Batch mode** only if MCP is down; here it often exits 1 with no XML → stop, report; never retry; no XML ≠ pass.
- Mutation checks: one compile, breaks behind a switch file in `Temp/`, MCP runs; never a run chain.

## 7. Machine, lock, restart
- **Heavy lock** `%TEMP%/ts_heavy.lock` (Unity only; Lab captures and builds may run beside it, ≤ 2 browsers; FULL and device builds alone; ≥ 4 GB available): take and release in one guarded block (`if mkdir "$L"; then … ; rm -rf "$L"; fi`), never a bare `rm -rf`. `owner.txt` = lane | tier | what | time. Hold it only while a build, run, capture or index write runs. Busy: one waiter, poll 1-2 s, give up at 8 min, retry later; after releasing wait 10 s.
- **Slow Unity:** note the uptime (`Get-Process Unity` StartTime) and the run times in the report. Only the Architect restarts it.
- **Restart (Architect):** no run, compile, held lock or dirty scene → `execute_code` `EditorApplication.OpenProject(<project dir>)` (the delayCall form does not fire) → wait for `mcpforunity://editor/state`. MCP not back → relaunch detached.
- MCP instance `TileStories@d41388e4a2b2ebd4` (`telemetry_status` tells it apart).
- `"C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -projectPath C:\Users\franc\Desktop\TileStories\TileStories`
- Log `%LOCALAPPDATA%\Unity\Editor\Editor.log`; results `%USERPROFILE%\AppData\LocalLow\DefaultCompany\TileStories\TestResults.xml`.
- `adb` `%LOCALAPPDATA%\Android\Sdk\platform-tools\adb`; builds → `TileStories/Builds/Android/`; bundle id `pt.tilestories.app`.
