# U-CARD-TESTS-REPOINT · detail-card · the Guide's show tests point at what the card shows now
Size: S
Stage: build
Base: 73e41eea5
Paths: TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/Card/Tests/*; TileStories/Assets/Framework/Guide/Tests/*; TileStories/Assets/Framework/TestKit/*; tools/kit_lint.baseline; tools/token_lint.baseline
Model: Opus, high

Goal: every test that U-CARD-MEDIA-PREVIEW (R2) left red because it aims at a retired media block (block_5, block_10, block_12, a picture block in another section) proves the same guarantee again on what the card shows now: the Média preview on the card (`b:<BlockStackBuilder.MediaMainKey>/m:<record>`, corners on that tile, no zoom), a story picture with a record, or `d:` → Média's item page (DC-245); no guarantee is dropped and no test is deleted to get green.
Replaces: the retired-block targets in GuideShowSceneTests (4), CueFrameSceneTests (2), ShowPathSceneTests (5 non-print tests) and the Explicit prints of those fixtures.
Out: AzuOnCardSceneTests «Sit» (red since 28 Dez, not this cause) stays for U-HEALTH; no runtime change unless a test shows a real bug — then stop and report it.
Look: `proj_guides/domains/detail-card/_detail-card.md` §2.2 and §2.10 (what the card shows and how the Guide shows it); state: R2–R6 closed (29 Dez).

## Pack
- Decisions in force: DC-245 (only `d:` opens a page; `m:`, `@area` and points keep the corners on the card picture, no zoom); Média §21 (a picture with a record opens the item page, the only one); the card shows Média only through its preview (28 Dez).
- Owners: `CardShowTargets` (the card's target list), `BlockStackBuilder.MediaMainKey`, `MediaService.Open` + `Follow`, `TsShowFrame`.
- Restrictions: for each red test, the progress file names its guarantee in one line and where it now points; confirm with the fixture's own run only; a test that cannot be repointed is reported with a recommendation, never deleted silently.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | n/a: no look change; the prints of the repointed fixtures run again | n/a: test-only round | — | open |
| 2 | navigation | the Guide's show path (long way, cue frame, d: → item page) passes on the current card | test: ShowPathSceneTests | pass | open |
| 3 | code | GuideShowSceneTests and CueFrameSceneTests pass with no retired block key left in any test | test: GuideShowSceneTests | pass | open |
| 4 | editor | n/a: no Editor change | n/a: test-only round | — | open |
| 5 | data | n/a: no data change; fixtures that add a record restore it in teardown | n/a: test-only round | — | open |
| 6 | settings | n/a: no visitor choice | n/a: test-only round | — | open |
