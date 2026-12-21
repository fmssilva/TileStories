# U-CTX-LEVELS · tools · the project structure by levels, for the 5 dimensions, with the fewest tokens
Size: L
Stage: plan (proposal only; nothing is built until the developer's go)
Base: 25e6d6b
Paths: TestEvidence/rounds/U-CTX-LEVELS/*
Model: Opus, medium

Goal: an agent starting a round gets the complete structure it needs (code · Editor · design/kit · data · settings) and nothing else, by descending a tree level by level, so new features land in the right place and leave no loose ends.
Replaces: nothing yet (proposal)
Out: READ ONLY. No edit outside the evidence folder; no Unity (another round owns it).
Look: n/a

## Pack
- Developer (21 Dec): «a estrutura gerada por níveis: cada pasta com uma definição clara e completa do que tem dentro, para o agente descer a árvore até aos ficheiros do seu domínio»; same for Editor, design (kit), data, settings; «como se complementam» (links between dimensions); «melhor em qualidade e menor em tokens»; should some parts always be given (e.g. the App tab kit)?
- Measured today: worker baseline (CLAUDE.md + __AI_worker.md + .clinerules/*) ≈ 48 KB; `ctx.py Media` ≈ 70 KB and `--focus` does not shrink it; `ctx.py --domains` ≈ 11 KB; kit.md (U-KIT-CLEAN) 91 parts; Editor index: `proj_guides/_6.1_Editor_Index`, `EditorIndex.json`, skill `editor-rows`; data: `places/<id>.json`; settings: no owner yet (U-SETTINGS planned).
- Read: tools/ctx.py + tools/ctx_spec.md, .clinerules/10-structure.md, proj_guides/__AI_worker.md §1, proj_guides/domains/app-tab/kit.md, skill editor-rows, DOMAINS.md, one domain doc section (`_media.md` §6) as the example consumer.
- Restrictions: Python stdlib only for any proposed tool; every level has a byte budget; generated from disk or checked against it (never a hand list that goes stale).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | data | measurements: what a worker reads today per round kind (bytes per source), what is unused | file: TestEvidence/rounds/U-CTX-LEVELS/today.md | table | open |
| 2 | code | proposal: one level model for the 5 dimensions (L0 project · L1 domain · L2 folder/node/part · L3 file), one-line purpose per node, where each line comes from (header, asmdef, kit level, Editor node, data schema), budgets per level, what is always given (e.g. kit L4–L5 summary) | file: TestEvidence/rounds/U-CTX-LEVELS/proposal.md | 2–3 options with a recommendation | open |
| 3 | code | links between dimensions: how a feature row (domain doc) names its owner in each dimension and how a check finds a missing/loose one | file: TestEvidence/rounds/U-CTX-LEVELS/proposal.md | 1 section | open |
| 4 | data | worked example: the Media item page (§6) through all levels, bytes before vs after | file: TestEvidence/rounds/U-CTX-LEVELS/example.md | ≤ 1/3 of today's bytes, nothing missing | open |
| 5 | design | n/a | n/a: proposal only | — | open |
| 6 | editor | n/a | n/a: proposal only | — | open |
| 7 | settings | n/a | n/a: proposal only | — | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
