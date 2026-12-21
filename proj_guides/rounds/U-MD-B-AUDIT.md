# U-MD-B-AUDIT · media · block B (item pages §6–13): what is decided vs what Unity has
Size: S
Stage: build
Base: b71a8db
Paths: TestEvidence/rounds/U-MD-B-AUDIT/*
Model: Sonnet, medium

Goal: one table per section §6–§13 of `_media.md` listing every feature, rule, Editor row and data key decided for the item pages, and whether Unity has it (with the file/test/print that proves it), so the developer reviews only the gaps.
Replaces: nothing (read only)
Out: READ ONLY. No edit anywhere except the evidence folder; Unity is not used (another round owns it). Do not edit `_media.md` or the archive yet.
Look: `domains/media/_media.md` §6–§13; state: maqueta

## Pack
- Developer (21 Dec): one final Media doc = `_media.md` rewritten in place, block by block; for each block read the sources, check Unity, build the gaps, prints mockup | 4 looks, write the section clean, delete what was merged from the old docs. «TEM DE SER BLOCO A BLOCO.» This round is step 1 of block B only. Block A audit (done) is the model: TestEvidence/rounds/U-MD-A-AUDIT/ (same three files, same columns).
- Sources to read (only the parts about the item page and its kinds: base and look, video, audio, 3D, 360, then & now, animation, photo with points and links): `domains/media/_media.md` §6–13 (+ its Notas), `arquivo/decisions.md` (MD-* ids), `arquivo/media_plano_longo.md`, `arquivo/media_faseA.md`, `_todo.md`, `domains/media/unity/README.md`, the mockups in `domains/media/screens/`.
- Code: `TileStories/Assets/Framework/Media/**`, kit parts it uses (`Services/Runtime/Ui/**`), the item Editor rows, data `places/<id>.json › media`; latest prints in `TestEvidence/rounds/U-CL-PROP-MEDIA/`.
- Restrictions: compile.py and the fast checks are allowed (read only); no Unity; a later decision overrides an earlier one (newest wins; say which id); developer decisions from 21 Dec (one glass, no labels by default, global tokens, fill-width command bar (TsCommandRows.Fill), panel heading = caption headline, sunk well = darkened glass) override older look decisions.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | data | audit table per §6–13: feature · decided where (id) · in Unity? (✓/✗/partly) · proof (file:line, test, print) · gap note | file: TestEvidence/rounds/U-MD-B-AUDIT/audit.md | every decided feature listed once | done |
| 2 | data | list of contradictions / superseded decisions (old id → newer id) and of lines in the sources that are now obsolete (to delete at the block close) | file: TestEvidence/rounds/U-MD-B-AUDIT/merge_list.md | each with source file:line | done |
| 3 | data | gaps ranked: must (decided, missing) · check with developer (unclear) · drop (superseded), each with a recommendation and size | file: TestEvidence/rounds/U-MD-B-AUDIT/gaps.md | ≤ 1 page | done |
| 4 | design | n/a | n/a: read-only audit, no look change | — | open |
| 5 | code | n/a | n/a: read-only audit, no code change | — | open |
| 6 | editor | n/a | n/a: read-only audit, no Editor change | — | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
