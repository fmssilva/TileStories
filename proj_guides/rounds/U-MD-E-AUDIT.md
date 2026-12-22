# U-MD-E-AUDIT · media · block E (entries and Guide §20–25): what is decided vs what Unity has
Size: S
Stage: build
Base: 44e10c9
Paths: TestEvidence/rounds/U-MD-E-AUDIT/*
Model: Sonnet, medium

Goal: one table per section §20–§25 of `_media.md` listing every feature, rule, Editor row and data key decided for text with a link to the wall, the Guide showing a piece, leaving with media playing, not-yet-existing items, first-time help and the entries into Media, and whether Unity has it (with the file/test/print that proves it), so the developer reviews only the gaps.
Replaces: nothing (read only)
Out: READ ONLY. No edit anywhere except the evidence folder; Unity is not used (another round owns it). Do not edit `_media.md` or the archive yet.
Look: `domains/media/_media.md` §20–§25; state: maqueta

## Pack
- Developer (21 Dec): one final Media doc = `_media.md` rewritten in place, block by block; for each block read the sources, check Unity, build the gaps, prints mockup | 4 looks, write the section clean, delete what was merged from the old docs. «TEM DE SER BLOCO A BLOCO.» This round is step 1 of block E only. Block B and C audits are the model: `git show 575441e^:TestEvidence/rounds/U-MD-B-AUDIT/<file>` and TestEvidence/rounds/U-MD-C-AUDIT/ and U-MD-D-AUDIT/ (C found the media World page missing: reuse its gap ids where D depends on it, do not repeat them) (same three files, same columns).
- Sources to read (only the parts about §20–25: text link to the wall, Guide shows a piece, leaving with media playing, not yet existing, first-time help, entries into Media): `domains/media/_media.md` §20–25 (+ its Notas), `arquivo/decisions.md` (MD-* ids), `arquivo/media_plano_longo.md`, `arquivo/media_faseA.md`, `_todo.md`, `domains/media/unity/README.md`, the mockups in `domains/media/screens/`.
- Code: `TileStories/Assets/Framework/Media/**`, kit parts it uses (`Services/Runtime/Ui/**`), the item Editor rows, data `places/<id>.json › media`; latest prints in `domains/media/unity/`.
- Restrictions: compile.py and the fast checks are allowed (read only); no Unity; a later decision overrides an earlier one (newest wins; say which id); developer decisions from 21 Dec (one glass, no labels by default, global tokens, a kit combination repeated in 2+ places = a kit part, fill-width command bar (TsCommandRows.Fill), panel heading = caption headline, sunk well = darkened glass) override older look decisions.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | data | audit table per §20–25: feature · decided where (id) · in Unity? (✓/✗/partly) · proof (file:line, test, print) · gap note | file: TestEvidence/rounds/U-MD-E-AUDIT/audit.md | every decided feature listed once | open: missing TestEvidence/rounds/U-MD-E-AUDIT/audit.md |
| 2 | data | list of contradictions / superseded decisions (old id → newer id) and of lines in the sources that are now obsolete (to delete at the block close) | file: TestEvidence/rounds/U-MD-E-AUDIT/merge_list.md | each with source file:line | open: missing TestEvidence/rounds/U-MD-E-AUDIT/merge_list.md |
| 3 | data | gaps ranked: must (decided, missing) · check with developer (unclear) · drop (superseded), each with a recommendation and size | file: TestEvidence/rounds/U-MD-E-AUDIT/gaps.md | ≤ 1 page | open: missing TestEvidence/rounds/U-MD-E-AUDIT/gaps.md |
| 4 | design | n/a | n/a: read-only audit, no look change | — | done |
| 5 | code | n/a | n/a: read-only audit, no code change | — | done |
| 6 | editor | n/a | n/a: read-only audit, no Editor change | — | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
