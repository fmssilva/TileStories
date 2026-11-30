# Plan tracker: Unity round · M0b, the restructure (moves only)

Brief: `proj_guides/__AI_worker.md`, "And now: Unity round -- M0b" (`_6.0` §4 M0b; `proj_guides/_6.2_M0b_Move_Map/`). Branch
`unity/m0b-moves`. Scratch: `...scratchpad\m0b\`. Git: only what `move.py` does (`git mv` / `git add` / `git rm` of its own files); no
commit. One Unity job at a time; the `HEAVY_RUNNING` lock around every run; wait on the Editor log's `[TestRun] ended`, never poll.
No behaviour, look, namespace or rename change; only the Services and DevTools asmdefs. Developer's untracked files untouched
(`IPCE/projeto/`, `proj_guides/__cond.md`, the Lab's `__pycache__/`); `TileStories/SourceMedia/` untouched.

## Plan (short)
- **Baseline facts:** M0 EditMode gate 2232 names (`m0/runs/editmode_gate_names.txt`), FULL PlayMode 1153 (932 passed, 221 skipped,
  0 failed; `m0/full/playmode_full_after.xml`). Assemblies before: TileStories 410 files, Editor 124, Editor.Tests 220, Tests.Runtime 114,
  Live 5, LookKit 8.
- **Phase 1:** quit Unity, `move.py --dry-run` then `move.py`, relaunch, compile, scenes and prefabs.
- **Path edits (checks.md §2.4):** the three tables + their callers, paths only.
- **Phase 2:** quit Unity, `move.py --dry-run --phase asmdefs --allow-dirty` then the real run, relaunch, compile, counts.
- **Gates:** EditMode full (names = M0's 2232), CORE, FULL PlayMode (names = M0's 1153, 0 failed), memory > 3 GB first.
- **Docs:** `10-structure.md` rewritten for the moved tree; `_Test_Suite_2`, `40-testing`, `00-process`, `20-code-quality` path lines.

## Steps
- [x] 0 GATE: UnityMCP connected at the start (TileStories@d41388e4a2b2ebd4), compile clean, dry run 1006 / 134 / 155 / 28 / 6 / 114
- [x] 1 Unity quit (File/Exit through the MCP; `EditorApplication.Exit` is blocked by execute_code's safety check); phase 1 run: 1006 moves in 134 git mv groups, 155 folders, 28 .asmref, 6 USS rewrites, 114 old folders retired (90 by the script, 24 orphaned folder .meta files by its fixed retire pass); tree = map, 0 orphan .meta
- [x] 2 Relaunch 19:38: startup compile 0 error CS, every TileStories assembly rebuilt; files per assembly unchanged (410/124/220/5/8/114 + LivingRoom 6/1/3)
- [x] 2b Scenes loaded through the MCP (after the developer started the server): the 6 scenes and the 2 marker prefabs, 0 missing scripts each, console 0 errors / 0 warnings; LivingRoomScene reopened
- [x] 3 Path edits: 3 tables + 17 callers + CardStringTableChecks (multi-folder overload); 98 table entries all exist on disk; UI guard scan counts 88 / 70 / 17 (= the emulation)
- [x] 4 Phase 2 (Unity closed with its close button, relaunched 19:53): Services + DevTools asmdefs; startup compile 0 error CS, TileStories.Services / DevTools built; files: TileStories 358, Services 24, DevTools 29 (28 + AssemblyInfo), LookKit 8, Editor 124, Editor.Tests 220, Live 5, Tests.Runtime 114
- [x] 5 EditMode full gate: 2232 = 2229 passed, 3 skipped, 0 failed, 199 s; names identical to M0's 2232
- [x] 6 CORE gate: PlayMode 179 = 175 passed, 4 skipped, 0 failed, 9.5 min (names identical to M0's CORE); EditMode Core 120/120, 12 s
- [x] 7 FULL PlayMode gate: 1153 = 923 passed, 221 skipped, 9 failed, 51.2 min; names identical to M0's 1153. The 9 reds were a move consequence: About.uss's relative ring urls ("../../World/Markers/Rings/...") no longer resolved, so the status / compare rings drew Unity's warning icon. Urls rewritten to /Assets/Framework/Wall/Runtime/Markers/World/Rings/...; the 9 rerun alone 9/9 green; CardSmoke 20 passed, 2 skipped, 0 failed
- [x] 7b 40-testing RUN TIMES updated (EditMode full 3.3 min, CORE 9.7 min, FULL 51 min)
- [x] 8 Docs: 10-structure (§1.2, 1.4, 1.5, 1.6, §2, §4 and the §5 tree: Dev/ + Framework/ regenerated, 1117 lines, ASCII), _Test_Suite_2, 40-testing, 00-process, 20-code-quality path lines
- [x] 9 Final report
