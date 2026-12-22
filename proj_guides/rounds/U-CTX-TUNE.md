# U-CTX-TUNE · tools · context gaps from the first A/B trial + a «planned» marker
Size: S
Stage: build
Base: 9d91bff
Paths: tools/*; tools/tests/*; tools/notes/*; .clinerules/10-structure.md; proj_guides/__AI_worker.md; proj_guides/domains/media/_media.md (marker only); proj_guides/domains/app-tab/_app-tab.md (marker only)
Model: Opus, medium

Goal: the round context gives the touched-file rules and the kit parts a round will touch; planned owners can be named without breaking strict links.
Replaces: nothing
Out: no Unity, no .cs edits.
Look: n/a

## Pack
- A/B trial (U-MD-A-BUILD, `TestEvidence/rounds/U-MD-A-BUILD/context_trial.md`) lacked: (1) cards for kit parts the Paths files already use (TsDivider, TsIllustration); (2) print-harness cards (MediaPagePrints, gallery fixture helpers); (3) the two touched-file rules round_check enforces (header line 1 ≤ 12 words; comments only in the header) — found only when red; (4) pack over budget (36.5 KB of 32 KB; Editor 3.1.8 card alone over).
- Strict links on Media fail on 5 planned names (`media.plans[]`, `panorama.on_plan`, `TsDialog`, `TsCountdownPill` in _media.md; `TsPointer` in _app-tab.md): need a marker the docs can use for «planned, not built yet» (e.g. `novo:TsDialog`) that `--links` accepts and lists separately.
- After: turn `# links: strict` on in tools/notes/Media.tsv (and Services if clean).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | context.md: a «Rules you will be checked on» block (from round_check's touched-file checks, generated) + L2 cards for kit parts used by files in Paths (capped) + test-fixture cards for the domain's print tests | test: tools/tests/test_ctx.py | planted round shows them | open |
| 2 | code | over-budget cards are cut to the named group (`ed:3.1.8/<group>`) or summarized, never silently over | run: python tools/ctx.py --round U-SETTINGS | under budget | open |
| 3 | code | a «planned» marker accepted by --links, listed as planned; strict on for Media | run: python tools/ctx.py --links | OK with strict Media | open |
| 4 | data | the 5 planned names in _media.md / _app-tab.md use the marker | file: proj_guides/domains/media/_media.md | 0 missing | open |
| 5 | editor | n/a | n/a: tools only | — | open |
| 6 | settings | n/a | n/a: tools only | — | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
