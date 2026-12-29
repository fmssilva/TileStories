# U-CL-CARD-3-D2 · detail-card · section wash in the kit, card files out of the baselines, R8 follow-ups
Size: M
Stage: build
Base: ac5c0bf73
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Apps/LivingRoom/*; TileStories/Assets/Framework/PoiEditor/Editor/EditorIndex.json; TileStories/Assets/Scenes/*; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/valores.md; tools/kit_lint.baseline; tools/token_lint.baseline; tools/kit_catalog.py; TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/Services/LookKit/*; tools/kit_lint.py; tools/tests/test_kit_lint.py
Model: Opus, high

Goal: the section styles of the card are a kit part (`TsWash`, with the wave as one of its starts) and the card only passes a family and an amount; the card's style files (`CardParts`, `PoiCard`, `Media`, `Visit`, `Components`, `Navigation.uss`) and `SectionStyleRule`/`OpenSectionView` are out of the kit_lint and token baselines; the R8 follow-ups are closed: the 4 reds, test prints no longer rewrite closed rounds' evidence, no `CardTokens.uss` reference left, «today» not clipped in «Its life», «Media» always in the card bar when the place has media.
Out: «See it as», «Watch», «Tell it on the wall» (R9/R10); the theme family colour of About (asked to the developer: keep today's unless he answers).
Look: `proj_guides/domains/detail-card/_detail-card.md` §4: the R8 section («### R8» to «### R9») including «Plano aceite» S3/S5 and «R8 fechada (29 Dez…)» with its list for the R8b; plan `TestEvidence/rounds/U-CL-CARD-3-D/plan.md` steps S3 and S5 if present, else the R8 plan message lines S3/S5 copied in the doc.

Plan go (29 Dez): option B. Q2 Paths added (Media incl. MediaService and its tests, LookKit, kit_lint.py; Card/Tests and the scenes were already in). Q3 yes: the full view stays on paper, fix the test. Q4 yes: diagnose ThemeParity, GlassRoleGuard, OneGlassCensus, PoiCardLiveUpdate; fix at the kit owner if R8 caused them, else one report line each. Q5 yes: TsWash level 1, Editor 1.2.2. PoiCard.uss and Media.uss: Baseline: kept — U-CL-CARD-3-D3.

## Pack
- Decisions in force: DC-10; R8 «Plano aceite» (Q3: the wave is a TsWash start); kit_lint §7 two glass levels (one glass for floating parts, Sheet glass for paper; Premium Sheet glass opaque); wash alpha 0.22/0.26 until the App tab row picks one.
- Mockups (open all): `proj_guides/domains/detail-card/screens/dc-02-full-card-top.jpg`, `dc-13-about-body.jpg`, `dc-14-stories-block.jpg`, `dc-15-card-navbar.jpg`.
- Prints of today's state: `TestEvidence/rounds/U-CL-CARD-3-D/card_blocks.jpg`, `TestEvidence/rounds/U-APP-TOUR/tour_card.jpg` (03 card-full dark: bar without «Media»).
- Follow-ups (each must be closed or carry a Baseline/kept line naming a round): reds `LivingRoomSceneWiring` (scene lists a sheet deleted in 4b2ebe6), `PoiCardSectionsSceneTests` (preview lives in the About run since R2), `LivingRoomBlocks` + `FamilyIconAndWords` (app kind outside the shared registry), `ThemePipelineTests` full view (Premium bg vs default; prove the cause); `TestEvidence.PathFor` routes `rounds/` to the repo root so walks of closed rounds rewrite their evidence → closed rounds write to their `raw/` or outside git; orphan `tokens:` field naming `CardTokens.uss` in `EditorIndex.json` and the Panorama, CardGallery, CardNavGallery scenes; stale comments (`SizeComparison.uss`); «today» clipped; «Media» missing from the bar in alternating runs (`Sweep_Media`).
- `CardMenuOverlay.cs` and `TimelineBlockView.cs` have uncommitted changes not from these rounds: do not edit them; their baseline lines stay with a Baseline/kept line.
- Restrictions: a look defect is fixed at its kit owner; demo row + option sheet + Editor 1.2.x row + kit.md for `TsWash`; before/after prints on the same state; confirm a fix with its own tests only; commit list includes deletions.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | card sections at Full beside dc-02/13/14, 4 looks, before/after; TsWash demo row and option sheet | img: TestEvidence/rounds/U-CL-CARD-3-D2/card_wash.jpg | as the mockups | open |
| 2 | navigation | «Media» always in the card bar when the place has media, 10 runs | test: PoiCardNavBarSceneTests | pass | open |
| 3 | code | card files out of kit_lint and token baselines; the 4 reds green | test: GlobalSkinGuardTests | pass | open |
| 4 | editor | App tab 1.2.x row «Wash» with ▶ demo | test: EditorIndexTests | pass | open |
| 5 | data | n/a: no data change | n/a: look and code round | — | open |
| 6 | settings | n/a: no visitor choice changes | n/a: look and code round | — | open |
