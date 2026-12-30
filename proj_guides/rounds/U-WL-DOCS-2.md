# U-WL-DOCS-2 · S · wall life · the record contract and time on every use (v8.1 round 3)
Size: S
Stage: build (S builds at once; no Unity: the validator rule and the index lines move to U-WL-SLICE-QUAKE, the one Unity line)
Base: da7c44bb9
Paths: proj_guides/domains/media/record_contract.md; proj_guides/_4.2_TileStories_Lab/design_review/decisions/wall-life.md; proj_guides/domains/wall-life/_wall-life.md; proj_guides/rounds/U-WL-DOCS-2*

What:
- (a) The record contract, written once at the record's owner (Media): the fields U-MD-RECORD-2 adds to `MediaRecord`, in the words the art (U-WL-ART-1755), the converter (U-TL-CONVERT) and the players (U-WL-ELEMENTS) all read. Additive only; nothing renamed.
- (b) Time on every use: `EffectUse.when` and `MediaRecord.when` are the existing `TimeTag` list (years, or `{axis, era}` with the keys of the wall's `eras.json`). The 1755 day's acts are stops on that list, never a third list. `always` is the explicit empty list. The period picks a record by `TimeTagRule`; the `Overlaps` span rule is born in Time's U-TIME-PERIOD, until then `WallLifePlayer.WhenFits`.
- (c) The decision lines WL-21+ for what v8.1 holds (the developer's 30 Dec words blue, the lead's calls green).
- (d) Written here, built in round 5: the validator rule «a use with no `when`» (warning) in `WallLifeDocumentRules.cs`, and the index 3.1.5 / 6.3 lines that still name Timeline (`EditorIndex.json` «WallMoment (Timeline)», «Portal · Before 1755»).
Why: `_wall-life.md` v8.1 round 3; the 7th dimension (time) decided 30 Dec.

| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | no change of this kind | n/a: no look value; the contract carries no look field (look only in tokens) | - | done |
| 2 | code | no change of this kind in this round | n/a: the validator rule is built by U-WL-SLICE-QUAKE (row 2 there) | - | done |
| 3 | editor | no change of this kind in this round | n/a: the index lines are fixed by U-WL-SLICE-QUAKE (row 3 there) | - | done |
| 4 | data | the record contract: every new field with type, owner, who reads it, default, and the 9.2 checks | file: proj_guides/domains/media/record_contract.md | the 14 fields + 9 checks | done |
| 5 | settings | no change of this kind | n/a: no visitor choice | - | done |
| 6 | navigation | no change of this kind | n/a: no page or path | - | done |
| 7 | time | `when` on every use and record, eras as stops, `always` explicit, the period rule named | run: python tools/dec.py stale proj_guides/_4.2_TileStories_Lab/design_review/decisions/wall-life.md | 0 unmarked; WL-21+ present | done |

Not in this round: the C# fields (U-MD-RECORD-2), the converter (U-TL-CONVERT), `Overlaps` (U-TIME-PERIOD).
