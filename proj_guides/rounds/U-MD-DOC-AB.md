# U-MD-DOC-AB · media · the one doc: blocks A + B written into `_media.md`
Size: S
Stage: build
Base: 0910f3f
Paths: proj_guides/domains/media/_media.md; proj_guides/domains/media/_todo.md; proj_guides/domains/media/arquivo/*; proj_guides/domains/media/unity/README.md; TestEvidence/rounds/U-MD-DOC-AB/*
Model: Sonnet, medium

Goal: `_media.md` is the only place that says what §1–13 of Media are, what Unity has (✓ ~ ✗ with proof), what is decided and what is still a question; the old docs no longer hold anything about §1–13.
Replaces: §1–13 content of `arquivo/decisions.md`, `arquivo/media_plano_longo.md`, `arquivo/media_faseA.md`, `_todo.md`: deleted once merged (merge lists of the two audits).
Out: docs only; no code, no Unity. §14–25 untouched (later blocks). Keep the mockup images and `### Notas` of each section.
Look: n/a

## Pack
- Developer (21 Dec): «um doc final com tudo bem organizado da média»; no new planning files we lose track of; block by block.
- Inputs: TestEvidence/rounds/U-MD-A-AUDIT/{audit,merge_list,gaps}.md and TestEvidence/rounds/U-MD-B-AUDIT/{audit,merge_list,gaps}.md.
- Section format, every §1–13 (PT-PT, short):
  - `![maqueta](...)` as now, + final prints line when they exist (`unity/md-NN.jpg`);
  - **Fica / Comporta-se**: short bullets, newest decision only, no ids in the sentence;
  - **Funcionalidades** table: funcionalidade · Unity (✓ ~ ✗) · prova (test name, file, or print) · id(s);
  - **Peças** (real code names), **Editor** (nodes), **Dados** (real file › key), **Settings** (visitor choice keys, or «—»);
  - **Decidido 21 Dez** (answers) and **Por decidir** (open questions with recommendation);
  - `### Notas` kept.
- Decided 21 Dec, block A: Q1–Q8 of A gaps accepted as recommended (filter panel = the one glass; «● N» only on the tape; wall year = accent face; Playful compact segmented without stroke; chosen period dot decided on the final print, one token; drop «Roomy»; 2nd period line closed by default + print open; grabber checked on the large print, kit if missing). Must gaps M1–M3 as ✗ rows.
- Block B: questions Q1–Q5, Q7 under «Por decidir» with the audit's recommendation; Q4 (`points_look`) note: «highlight of points on the picture / 3D model in the item page, not the wall»; Q6, Q8 → block D (Animate). M1 «remember visitor choices» goes to the global settings owner (Settings dimension), Media only reads/writes keys.
- Top of the doc: a 6-line «Estado» list per block (A §1–5, B §6–13, C §14–17, D §18–19, E §20–25) with ✓/~/✗ counts and the next round.
- Restrictions: never delete a line from the sources that is not in `_media.md` after; list every deletion (file:line → § it went to) in TestEvidence/rounds/U-MD-DOC-AB/merged.md; status every 30 min.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | data | §1–13 in the section format, every audit row present once | file: proj_guides/domains/media/_media.md | 63 + block B rows, 0 lost | open |
| 2 | data | §1–13 content gone from the 4 old docs, each deletion listed | file: TestEvidence/rounds/U-MD-DOC-AB/merged.md | each with its target § | open |
| 3 | data | Estado list on top | file: proj_guides/domains/media/_media.md | 5 blocks | open |
| 4 | design | n/a | n/a: docs only | — | open |
| 5 | code | n/a | n/a: docs only | — | open |
| 6 | editor | n/a | n/a: docs only | — | open |
| 7 | settings | n/a | n/a: docs only | — | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
