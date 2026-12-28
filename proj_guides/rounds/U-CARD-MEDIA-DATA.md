# U-CARD-MEDIA-DATA · detail-card · the card's media block data moves into Média records
Size: M
Stage: build
Base: 81e849d10
Paths: TileStories/Assets/Framework/Media/Editor/*; TileStories/Assets/Framework/Media/Runtime/Data/*; TileStories/Assets/Framework/Media/Tests/*; TileStories/Assets/Framework/Card/Runtime/Data/*; TileStories/Assets/Apps/*/Data/places/*; TileStories/Assets/Apps/*/Data/media/*; tools/owner_lint.baseline
Model: Opus, high

Goal: every place with card media blocks has an explicit `places/<id>.json › media.items` in today's card order, and everything the media blocks store lives in the Média records; the gallery and every item page show the same as before. The blocks stay on the card (R2 removes them).
Replaces: block-only media fields → merged into records (`MediaRecordsMove` gains the moves); implicit media set → explicit `media.items`.
Out: no view change; no block deleted; the card still renders its blocks.
Look: `proj_guides/domains/detail-card/_detail-card.md` §4 R1 (lines «### R1» to «### R2»), §3.4; state: plano do líder (28 Dez).

## Pack
- Decisions in force: read §4 R1 «Decisões tuas» word for word (DC-241, MD-302/303/351/363/403/414/580; 28 Dez «o cartão só tem pré-visualizações»). The three «por tomar» there are taken by the recommendation: write `media.items`; fields with no home in the record (3D `fit`/`auto_spin`, `before_label`/`after_label`) are dropped; a caption already in the record wins over the block's.
- Mockups (open all): `proj_guides/domains/media/screens/md-03-item-video.jpg` (chapters, title), `md-16-points-links.jpg` (points list, point 2 open).
- Owners: `Media/Editor/MediaRecordsMove.cs` (exists: extend, never a second mover), `CardMediaFilesRule`, `RegionLookupRule.Key`, `MediaPoint`; Editor 5.1 (record values), 3.3.4 (stops saying «· from a card»).
- Restrictions: dry-run `Plan` for LivingRoom and Panorama first → stop: send the plan lines in words to the Architect; `Apply` only after the OK. owner_lint baseline tags retagged to the doc's rounds (§3.4).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | data | each moved block field is in its record; `media.items` written per place in card order | test: MediaRecordsMoveTests | pass | open: no results newer than the code in TestEvidence/rounds/U-CARD-MEDIA-DATA |
| 2 | data | records and place sets round-trip | test: MediaRecordDataTests; PlaceMediaSetDataTests; CardConfigRoundTripTests | pass | open: no results newer than the code in TestEvidence/rounds/U-CARD-MEDIA-DATA |
| 3 | design | gallery and the item page of each moved record look the same before/after (same state, 4 looks) | img: TestEvidence/rounds/U-CARD-MEDIA-DATA/items_before_after.jpg | same | open: missing TestEvidence/rounds/U-CARD-MEDIA-DATA/items_before_after.jpg |
| 4 | editor | 5.1 shows the moved values; 3.3.4 no longer says «· from a card» | img: TestEvidence/rounds/U-CARD-MEDIA-DATA/editor_5_1.jpg | values shown | open: missing TestEvidence/rounds/U-CARD-MEDIA-DATA/editor_5_1.jpg |
| 5 | code | owner_lint tags follow the doc's rounds | run: python tools/owner_lint.py | green | done |
| 6 | settings | n/a: no visitor choice changes in a data move | n/a: data move only | — | done |
| 7 | navigation | n/a: no page or path changes; R2 changes the taps | n/a: data move only | — | done |
