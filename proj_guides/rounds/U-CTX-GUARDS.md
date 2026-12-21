# U-CTX-GUARDS · tools · the structure lines can't be forgotten
Size: S
Stage: build
Base: c01026e
Paths: tools/*; tools/tests/*; tools/notes/*; .clinerules/10-structure.md; .clinerules/20-code-quality.md; proj_guides/__AI_worker.md; proj_guides/__AI_Architect.md; .claude/skills/round-close/SKILL.md; .claude/skills/domain-planning/SKILL.md
Model: Opus, medium

Goal: an agent that adds a file or a folder cannot finish without its line, at the right length, and a worker never works from a stale context.
Replaces: the two different word limits (20 §3 «≤ 15 words», ctx leaf 12)
Out: no Unity, no .cs edits.
Look: n/a

## Pack
- Developer (21 Dec night): «onde fica claro para o agente o que fazer quando cria ficheiro ou pasta? um script verifica se ele escreve os sumários? nas regras? tamanhos x ficheiro, xx pasta, xxx domínio?» and «no ai worker: lê o ficheiro de contexto; se não existe atualizado, para e pede».
- Today: `--links` is red for a folder without a registry row; NO check is red for a new/changed code file without its header line or over the limit; 20 §3 says ≤ 15 words, ctx says 12; worker §1 line 14 says «missing or stale → ask, meanwhile ctx.py <Domain>» (= goes on).
- One table of limits, in ONE place (10-structure §0) that 20 §3 points to: file header line ≤ 12 words · folder row ≤ 40 · domain root ≤ 80; the check reads the same numbers from ctx_spec.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | round_check red on a file added or changed since Base without a header line or with line 1 over the limit; red on a folder row over its limit | test: tools/tests/test_round_check.py | planted cases red, clean green | open |
| 2 | design | the limits table once (10-structure §0), 20 §3 points to it; «new file / new folder = write its line in the same change» rule in 10 §0 and in round-close | file: .clinerules/10-structure.md | one table, no second number | open |
| 3 | design | __AI_worker.md: context.md missing or stale → STOP and ask the Architect (no fallback) | file: proj_guides/__AI_worker.md | one line | open |
| 4 | data | the current tree passes (fix existing over-limit lines in files you may edit, list the rest) | run: python tools/ctx.py --links | 0 missing | open |
| 7 | code | reviewer F1: `--round --verify` red when the round's context has unresolved owners; `--links` red (not a warning) for unresolved owners in the round's own pack | test: tools/tests/test_round_check.py | planted unresolved owner red | open |
| 8 | code | reviewer F2: the fingerprint also covers the card sources (headers of named files, EditorIndex.json nodes, tools/notes rows, kit.md part rows); a renamed/moved node after generation = stale | test: tools/tests/test_ctx.py | planted rename red | open |
| 9 | code | reviewer F4/F6/F7/F8: auto-described folders still need a registry row; over-limit rows red; round_check shows the `proj_guides/...` link lines; missing ctx.py in the real root = red, not skipped; a header emptied in an older file = red | test: tools/tests/test_round_check.py | each planted case red | open |
| 10 | design | reviewer F3/F5: no pointer to `ctx.py <Domain>` / `--tree` as fallback in __AI_worker.md, __AI_Architect.md, 10-structure.md, skill domain-planning (the old mode itself stays until the A/B trial in U-MD-A-BUILD); 10-structure keeps no hand list of existing classes/paths or planned domains (planned levels → AssemblyLevelTests or the domain docs) | file: .clinerules/10-structure.md | grep finds no fallback pointer | open |
| 5 | editor | n/a | n/a: tools only | — | open |
| 6 | settings | n/a | n/a: tools only | — | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
