# U-TOOLS-SPEED · tools · compile.py sees new files; Baseline kept needs an owner
Size: S
Stage: build
Base: 95c574c
Paths: tools/compile.py; tools/round_check.py; tools/tests/*
Model: Sonnet + medium

Goal: `compile.py` compiles the .cs files a round adds before Unity rewrites its csproj (no false green); `round_check` accepts `Baseline: kept` only when the reason names another domain's open round or decision.
Replaces: nothing.
Out: no file under TileStories/Assets (Unity is running a round); no Unity call.
Look: n/a (tools).

## Pack
- Audit 23 Dez: Unity's csproj lists every source (`<Compile Include>`); a new .cs is missing until Unity rewrites them, so compile.py reports green without it. Fix: per assembly, a temporary overlay project = the csproj + every on-disk `.cs` under the assembly's folder (asmdef root, minus sub-folders owned by another asmdef) not listed, minus listed files that are gone; build that; delete it after.
- Worker rule (`__AI_worker.md` §4): a touched file is cleaned whole; `Baseline: kept <file> — <reason>` only when the cleanup needs another domain's open decision, named. round_check today accepts any reason ≥ 7 chars (round_check.py:22-24, 344).
- Restrictions: keep both tools' CLI and output format; Windows paths; no network.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | a new .cs with a compile error under an assembly folder, absent from the csproj, makes compile.py red; removing it → green; a csproj entry for a deleted file no longer breaks the build | run: python tools/tests/test_compile_overlay.py | pass | open |
| 2 | code | `Baseline: kept X — <reason>` passes only if the reason names a round id (U-…) that has a file in proj_guides/rounds/ or a row in a domain plan, or a decision id (e.g. MD-123, AT-275); else the baseline check is open with a clear message | run: python tools/tests/test_round_check_kept.py | pass | open |
| 3 | editor | n/a: tools only | n/a: tools only | — | open |
| 4 | data | n/a: tools only | n/a: tools only | — | open |
| 5 | settings | n/a: tools only | n/a: tools only | — | open |
