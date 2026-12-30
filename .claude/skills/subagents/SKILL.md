---
name: subagents
description: When and how a TileStories agent delegates a self-contained task to a subagent - the test, the model/effort rung (ceiling Opus + medium), the four-line brief, fan-out, checking results. Both roles.
---

# Subagents (both; launching a round's worker = Architect §6)

## Decide
- **Delegate:** answer ≤ ~40 lines, work would flood your context (many files, pages, logs, N items vs one rule).
- **Inline:** one coherent artifact; anything needing the developer, a commit, a guide edit; quicker than briefing. Can't say it in one paragraph with paths → not ready.

## Rung (smallest that works; ceiling Opus + medium)
| Task | Model + effort |
|---|---|
| find, list, extract failures | Haiku + low (`Explore` read-only) |
| web research, audit vs one rule, draft, exact-spec edits | Sonnet + medium |
| compare options, one isolated unit + tests | Opus + medium |
- Weak result → rerun one rung higher; never patch inline.

## Brief
- `GOAL:` one sentence + why.
- `READ:` exact paths + needed rule sections only.
- `DO NOT:` edit (research), Unity, commit, git, widen scope.
- `RETURN:` verdict first; `file:line`/URL per claim; ≤ N lines; time budget; cheaper check first.
- `STATUS:` a task over 30 min writes the status line (`__AI_worker.md` §4 «Status») to `proj_guides/rounds/<task id>.progress.md`.
- Fresh agent sees nothing; `fork` sees all but costs your context.

## Fan out
- Independent pieces only; never two on one file.
- Pictures by scratchpad path; visual reviews get paths + questions.
- Unity: only while the caller waits; no worktrees.

## Check
- Report = input, not proof. Code: read diff, compile, run tests. Research: open the 2-3 load-bearing claims; no URLs = memory.
- Report line: task, model, effort, held up?
- Lessons: no-lookup agents invent numbers (demand URLs); unbounded self-tests run for hours (time budget).
