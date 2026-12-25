# U-TOOLS-SPEED · tools · round_check faster and stricter on the 6 dimensions (no Unity)
Size: S
Stage: build
Base: 21b6b5f8c
Paths: tools/round_check.py; tools/tests/*; proj_guides/rounds/_TEMPLATE.md; proj_guides/__AI_worker.md; .claude/skills/round-close/SKILL.md; TestEvidence/rounds/U-TOOLS-SPEED/*
Model: Opus, medium
Unity: none (do not touch Unity; a Unity round runs beside this one)

Goal: (1) round_check runs its fast and structure checks in parallel (thread pool), same checks, same output order: 137 s → about 40 s (TestEvidence/rounds/U-SPEED-AUDIT/audit.md §2). (2) The acceptance table must have a row for all 6 dimensions: design, code, editor, data, settings, navigation (each a proof or «n/a: reason»); today only 4 are required (round_check.py:41). (3) The template and the worker guide name the 6 rows. (4) round_check prints the elapsed time per check.
Out: what each check checks; kit_lint internals; Unity.

## Pack
- Decisions in force: the developer's rule «planear tudo nas 6 dimensões (design/kit, código, Editor, dados, definições, navegação), e o sistema confirma sempre que possível» (25 Dez); audit.md §2 item 2.
- Restrictions: no behaviour change other than the two named; existing closed-round tests stay valid (old round files are not re-checked).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | checks run in parallel, output order unchanged, timing printed | test: tools/tests/test_round_check.py | green; timed run ≤ 60 s on U-KIT-HELPERS-5 with --no-write | open |
| 2 | code | missing settings or navigation row → OPEN line | test: tools/tests/test_round_check.py | planted file red | open |
| 3 | design | n/a: tooling | n/a: no look | — | open |
| 4 | editor | n/a: tooling | n/a: no Editor row | — | open |
| 5 | data | n/a: tooling | n/a: no data | — | open |
| 6 | settings | n/a: tooling | n/a: no setting | — | open |
| 7 | navigation | n/a: tooling | n/a: no path | — | open |
