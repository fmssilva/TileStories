# U-TOOLS-OWNER · tools · owner_lint: one owner per function, copies turn red
Size: S
Stage: build
Base: 5de4ed5cb
Paths: tools/owner_lint.py; tools/owners.json; tools/owner_lint.baseline; tools/round_check.py; tools/tests/; proj_guides/__AI_worker.md
Model: Sonnet, medium

Goal: a seconds-long check names the owner of a function (`--who "<words>"`) and turns red when code outside the owner re-implements it (a new hit, or a hit in a file the round touches). round_check runs it.
Replaces: nothing (new check); the «Owner first, never a port» rule line in `__AI_worker.md` §3 gets its tool.
Out: no Unity, no C# change; today's hits stay in the baseline, each tagged with the merge round that removes it.
Look: n/a (tool). Spec: `proj_guides/domains/detail-card/merge_audit.md` §5.

## Pack
- Decisions in force: 28 Dez (developer): the card keeps only Média previews; one owner per function; «a file you touch is cleaned whole».
- Owners: style of `tools/kit_lint.py` (baseline, output format, tests in `tools/tests/`); `tools/round_check.py` (where checks are wired).
- Restrictions: seed `owners.json` with the 10 entries of merge_audit §5 (verify each regex against today's code; adjust, do not invent owners); false positives are cleared with `allowed` + reason, never inline exemptions; baseline lines carry their round tag (M1…M4, U-CL-CARD-3); runs < 5 s.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | owner_lint reports today's hits only through the baseline; a new copy in a test fixture turns red | test: tools/tests/test_owner_lint.py | pass | open: not a test file of tools/tests: tools/tests/test_owner_lint.py |
| 2 | code | `--who "video player"` prints the owner path | run: python tools/owner_lint.py --who "video player" | owner path printed | open: not a script of this repo: tools/owner_lint.py |
| 3 | code | round_check runs owner_lint | run: python tools/round_check.py U-TOOLS-OWNER | owner_lint row green | open: round_check cannot prove itself |
| 4 | design | n/a: tool only | n/a: tool | — | open: n/a needs a reason |
| 5 | editor | n/a: no Editor row | n/a: tool | — | open: n/a needs a reason |
| 6 | data | n/a: no app data | n/a: tool | — | open: n/a needs a reason |
| 7 | settings | n/a: no visitor choice | n/a: tool | — | open: n/a needs a reason |
| 8 | navigation | n/a: no page | n/a: tool | — | open: n/a needs a reason |
