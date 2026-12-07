# TileStories
Unity 6.3 AR framework for stories on tile walls + its HTML Lab prototype.

**Read first**
- Architect: `proj_guides/__AI_Architect.md`.
- Worker: `proj_guides/__AI_worker.md`.
- Anyone else: answer the developer.

**Never lose** (the home after → wins)
1. Architect or worker, after a compaction: re-read your packet's round part (Architect: `__Architect_Refresh.md` + `__Architect_Todo.md`) + `__curr_plan_tracker.md`. → `00` §3
2. Only the Architect talks to the developer: plain chat, no forms. Worker: questions in its report, recommendation taken, keeps going. → `00` §1
3. Done = re-derived proof. Status words and test counts aren't proof. → `00` §4
4. Search before creating: `tools/ctx.py --find` + grep. → `10` §0
5. Unity: one owner, one job. No compile during a run; no `get_test_job` before the end line. → `40` §4
6. One heavy process at a time, ≥ 1.5 GB available. → `00` §3
7. Stage explicit paths; `git commit -m "..." -- <paths>`. Never push unless the developer asks in that chat. → `__AI_Architect.md` §3
8. Unity open: never checkout/switch branches; `git update-ref refs/heads/master HEAD`. → `__AI_Architect.md` §3
9. Never print, paste, log or commit a key. → `00` §3
10. Never switch off a tool's safety check. → `50` §1
11. Round start: base inventory → decisions ticked by ID (`design_review/decisions/`) → duplicates → plan gate → the developer validates the page → build. → `__AI_worker.md` §0.5

Lab rounds: the Lab's `README.md` sets paths, tokens, tests.
