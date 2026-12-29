# U-CARD-SHOW-FIX · detail-card · the Guide shows a detail at once and can show the Média preview on the card
Size: S
Stage: build
Base: 50e539eb2
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/Guide/*; TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Framework/Media/*; tools/kit_lint.baseline; tools/token_lint.baseline; tools/owner_lint.baseline
Model: Opus, high

Goal: (1) a `d:` cue on a picture whose Média item page is already open on that record goes straight to the detail (no hand walk to the card picture), so each cue word frames its own detail in order; (2) the Guide can point at the Média preview on the card: `b:<MediaMainKey or MediaWowKey>/m:<record>/@area` puts the corners on that record's tile (not tile 0), no page opens (DC-245).
Replaces: the `tap Link` step that `ShowPathRule` / `CardShowTargets.Here` add before a `d:` when Média is already open on the record; `PoiCardHost.ShowBlock` refusing keys not in `poi.card.blocks`; `CardShowTargets.Area` turning a record id into tile 0.
Out: AzuOnCard «Sit» stays for U-HEALTH; no look change.
Look: `proj_guides/domains/detail-card/_detail-card.md` §2.10; the trace in `CueFrameSceneTests.EachWord_PutsTheMarkOnItsDetail_InTheLinesOrder` (palace>shut [] ; palace [tap Link 0] ; tower ; fountain [tap Link 0] ; fountain d:dfount0 [tap Link 0 | show]).

## Pack
- Decisions in force: DC-245 (only `d:` opens a page; `m:`, `@area` and points keep the corners on the card picture, no zoom); Média §21; the card shows Média only through its preview (28 Dez).
- Owners: `ShowPathRule`, `CardShowTargets`, `PoiCardHost.ShowBlock`, `BlockStackBuilder.MediaMainKey` / `MediaWowKey`, `MediaService.Open` + `Follow`, `TsShowFrame`.
- Restrictions: fix at the owner; add the preview-tile case back into GuideShowSceneTests (a record that is not the first tile); confirm with the fixtures' own runs only.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | the corners sit on the named preview tile; each cue word frames its detail on the item page | img: TestEvidence/rounds/U-CARD-SHOW-FIX/show_fix_prints.jpg | corners on tile N; frame per word | open |
| 2 | navigation | cue words in order each frame their own detail, no Link walk while the item page is open on the record | test: CueFrameSceneTests | pass | open |
| 3 | code | a point on a preview tile marks that tile; `ShowBlock` accepts the preview keys | test: GuideShowSceneTests | pass | open |
| 4 | editor | n/a: no Editor change | n/a: runtime fix only | — | open |
| 5 | data | n/a: no data change | n/a: runtime fix only | — | open |
| 6 | settings | n/a: no visitor choice | n/a: runtime fix only | — | open |
