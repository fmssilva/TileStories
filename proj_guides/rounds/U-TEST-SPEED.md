# U-TEST-SPEED · tests · print walks stop running in every suite
Size: S
Stage: build
Base: f5582c7
Paths: TileStories/Assets/Framework/**/Tests/**/*.cs (only `[Test]`/`[UnityTest]` attributes on print walks); tools/kit_lint.py or a new tools/test_lint.py + tools/tests/; proj_guides/domains/testing (if a doc line names the rule)
Model: Sonnet, medium

Goal: a PlayMode run of a domain no longer spends ~2.5 min re-taking prints. Every print walk (`Prints_*`, and any test whose only job is writing captures) is `[Explicit("print walk")]`, run by name in its round.
Replaces: the 13 non-Explicit `Prints_*` (speed audit 23 Dez, mostly Wall) → Explicit; nothing deleted.
Out: no assertion removed or weakened; a print walk that also asserts behaviour keeps those asserts in a normal test (split it if needed, same checks).
Look: n/a

## Pack
- Decisions in force: speed audit 23 Dez (95c574c procedures: one print walk per round, run by name); `__AI_worker.md` (a file you touch is cleaned whole only for the lines you change here — attribute lines only, so `Baseline: kept` with reason «attribute-only round, U-TEST-SPEED»).
- Owners: test files of each domain; the guard in tools/.
- Restrictions: Unity only to run the Wall PlayMode suite once before/after (time it); compile with tools/compile.py first.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | every `Prints_*` and capture-only test carries `[Explicit("print walk")]`; behaviour asserts kept in normal tests | run: python tools/test_lint.py --prints | 0 non-Explicit print walks | open |
| 2 | code | guard: a new `Prints_*` without Explicit fails the lint (with a unit test in tools/tests) | run: python -m pytest tools/tests -q | green | open |
| 3 | code | Wall PlayMode suite time before vs after, same pass count apart from the now-Explicit ones | file: TestEvidence/rounds/U-TEST-SPEED/timing.txt | ≥ 2 min saved | open |
| 4 | design | n/a | n/a: no look change | | open |
| 5 | editor/data/settings/navigation | n/a | n/a: tests only | | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
