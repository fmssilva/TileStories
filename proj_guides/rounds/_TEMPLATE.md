# <id> · <domain> · <what>
Size: S | M | L
Stage: plan | build (S: build from the start)
Base: <commit the round starts from>
Paths: TileStories/Assets/Framework/<Domain>/*; <others>  (every changed file inside; the Architect commits by these globs)
Model: <model + effort>

Goal: <what the visitor or developer can do after it, 1-3 lines>
Replaces: <old part: migrated | merged | deleted> | nothing
Out: <what must not change>
Look: `domains/<d>/_<d>.md` §<n> lines <a-b> + the images to open; state of that doc: <maqueta | pronto>

## Pack
- Decisions in force: <IDs with their line; the domain lead or the Architect writes them, `tools/dec.py find` helps>
- Mockups (open all): <the domain doc's § numbers, or one exact print path per screen and look>
- Owners: <code · Editor nodes · data keys>
- Restrictions: <limits only, never steps>

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | | img: <path> | | open |
| 2 | code | | test: <Fixture> | | open |
| 3 | editor | | run: python tools/<x>.py | | open |
| 4 | data | | n/a: <reason> | | open |
| 5 | settings | | n/a: <reason> | | open |
| 6 | navigation | | n/a: <reason> | | open |

One row at least per dimension (design, code, editor, data, settings, navigation): a proof, or `n/a: <reason>`; round_check is red without it.
Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The `test:` proofs are the round's Feature tests (`40` §3); CORE/FULL only as a named row. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
