# Hooks · candidates (no settings written)
Rule: only where a real, repeated failure goes away at ~no maintenance cost. Alarm hooks are already removed.

## Recommended: at most one
| # | Hook | Failure it removes | Cost | Verdict |
|---|---|---|---|---|
| H1 | **Git-staging guard.** PreToolUse on `Bash\|PowerShell`; block (exit 2, message names the safe form) `git (-C \S+ )?add\s+(-A\|--all\|:/)`, `git add\s+(--\s+)?\.(\s\|$)` (a whole-word dot only; `.clinerules/…`, `.gitignore` pass), `git commit\s+(-a\|-am\|--all)` | `git add -A` swept other work into a pushed round (17c); a sweeping commit took a builder's staged renames (2b3ba52) | ~30 lines Python + 1 test file of real commands; ~100-300 ms per shell call; `py -3`; fail open (exception → exit 1) | **Optional.** Recurred twice; the rule is now in CLAUDE.md + Architect §3. Add only if it recurs once more |

## Considered, not recommended
| # | Hook | Why not |
|---|---|---|
| H2 | Reject `run_tests` with a comma-string `test_names` | Real silent failure (0 tests), cheap and exact; but no evidence it recurred. First candidate if it does |
| H3 | Block checkout/switch while `Unity.exe` runs | Must allow `checkout -b`, `checkout -- <file>`, `reset -- <paths>`; `tasklist` per git call; false blocks stall unattended agents |
| H4 | Block `get_test_job` during an open run | Needs an age cutoff + override file; blocks orphan healing |
| H5 | FULL/build under 3 GB free | A hook can't wait; the agent loops or stops |
| H6 | Secrets read guard | Developer: no secrets guards; rule only (`00` §3) |
| H7 | SessionStart(compact) re-ground print | `CLAUDE.md` line 1 already survives compaction |
| H8 | Require `-- <paths>` on every commit | Developer's own chats commit normally; rule only |

## Cleanup (no cost)
- Delete the dead `.claude/hooks/alert.ps1` and `alarm-loop.ps1` (nothing calls them).
- Hook changes take effect in a new conversation (VS Code extension).
