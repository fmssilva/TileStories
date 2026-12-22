# U-CTX-WARN · tools · context size = a warning, never a cut
Size: S
Stage: build
Base: d2823c8
Paths: tools/ctx_levels.py; tools/ctx.py; tools/ctx_spec.md; tools/tests/*; TestEvidence/rounds/U-CTX-WARN/*
Model: Sonnet, medium

Goal: the round context and every level card carry all their content; the byte budgets only warn (which cards are biggest, by how much), so the developer and the Architect see where to trim by hand.
Replaces: `fit_parts` cutting cards to fit the round budget; `card_cut` cutting a card over its own limit; exit 1 when a card or the round is over the budget.
Out: no change to what a card contains or to the levels; round_check's other checks unchanged; no Unity.
Look: n/a

## Pack
- Decision in force (developer, 22 Dec): «the size limits are warnings to see where we can cut, never hard limits that cut content automatically. The agent must have the context it needs; we watch the warnings and improve the system to be complete but as concise as possible.»
- Owners: `tools/ctx_levels.py` (`BUDGET`, `fit_parts`, `card_cut`, `round_context`, the level cards' foot), `tools/ctx.py` (the `--round` / `--level` report and exit code), `tools/ctx_spec.md` (the written rule).
- The warning line stays in context.md's foot and in the command's report: total vs budget and the 3 biggest cards with their bytes.
- Restrictions: header line 1 ≤ 12 words, comments only in the header.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | an over-budget round context keeps every card whole and exits 0 with a warning naming the biggest cards | run: python tools/tests/test_ctx.py | green | done |
| 2 | code | a level card over its limit is printed whole with a warning, exit 0 | run: python tools/tests/test_ctx.py | green | done |
| 3 | data | this round.s own context regenerated whole: no «CUT» in it | file: TestEvidence/rounds/U-CTX-WARN/context.md | 0 cut cards | done |
| 4 | editor | n/a: tools only | n/a: tools only | — | done |
| 5 | settings | n/a: tools only | n/a: tools only | — | done |
| 6 | design | n/a: tools only | n/a: tools only | — | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
