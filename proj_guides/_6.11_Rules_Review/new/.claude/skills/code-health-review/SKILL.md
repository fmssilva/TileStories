---
name: code-health-review
description: TileStories maintenance code-health review every 12-15 rounds and before close-out - in its place, no dead/duplicate/speculative code, readable, good comments, project rules; AUDIT then FIX. Worker (Opus) runs.
---

# Code health review (worker runs; Architect schedules)
- Input: repo, `.clinerules/`, rounds since last review (`git log`). Not compiling → report.
- AUDIT (report only) → FIX chunks. Read what the period touched, sample the rest. Per finding: file, problem, simplest fix, risk. Suspected duplicates: `--find` in 2 wordings.

## Criteria
- **In place:** layer, folder (`10` §1), arrows down, lowest owner, one concept once.
- **No dead code:** unused types/members/params/branches/settings, commented code, traces, raw `Debug.Log`.
- **No duplication:** keep the better one, used by both.
- **No speculation:** no "maybe" options, one-implementation interfaces, one-case layers.
- **No over-engineering:** abstraction must remove more than it adds.
- **Readable:** names, small methods, files split by job (not length).
- **Comments:** why only; header line per file (`20` §3); no history.
- **Project rules:** no literals/visitor words; complete rows; no shims; guards green, allow-lists shrinking.
- **Tests are code:** shared helpers; names say what's proven.
- **Result:** `_Code_Health_<n>.md` (findings + chunks, value first). FIX: behaviour unchanged, suites green, docs updated.
