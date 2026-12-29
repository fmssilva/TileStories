# U-CL-CARD-3-D · detail-card · the card's paper, light and section colours are the kit's; no CardTokens.uss
Size: M
Stage: build
Base: 66e44f3c1
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs; TileStories/Assets/Framework/Services/Runtime/Gestures/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Apps/LivingRoom/*; tools/owner_lint.baseline; tools/kit_lint.baseline; tools/token_lint.baseline; tools/notes/Card.tsv; proj_guides/domains/app-tab/kit.md; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset; proj_guides/domains/app-tab/valores.md; TileStories/Assets/Framework/Services/Runtime/Paths/FrameworkPaths.cs; TileStories/Assets/Framework/Wall/Tests/EditMode/LivingRoomSceneWiringTests.cs
Model: Opus, high

Goal: the card's paper is the kit surface `sheet`, the rim light is `TsReadingLight`, section styles come from the kit's family colours, and `CardTokens.uss` no longer exists; what stays in the card is out of the kit_lint, token and owner_lint baselines; a near-empty card (lamp_economic: header + «Media · 1») reads well at Half and Full; the chosen section in the card bar matches dc-15.
Replaces: `CardTokens.uss` (+ the serialized field on `PoiCardHost` and the line in `LivingRoomBlocksTests`), the card's own paper/rim/section paint, left-over px; `PoiCard.uss` paint on `.ts-sheet--paper .poi-card__stack` and `.poi-card__page-slot` (GlobalSkinGuard red); `CardChromeView`'s raw PointerUp (→ a kit `Gesture` form).
Out: «See it as» and the dc-14 «Watch» button are R9/R10 (U-DC29); Games and Visit blocks stay until their domains decide (DC-98).
Look: `proj_guides/domains/detail-card/_detail-card.md` §4 R8 (lines «### R8» to «### R9», including the 29 Dez additions), §2.7, §2.8; `TestEvidence/rounds/U-CL-CARD-3/plan.md` §2 D minus the px of deleted views and minus «pins → TsPointLayer»; state: plano do líder (28 Dez).

Plan go (29 Dez): steps S1, S2, S4, S6, S7, S8, S9 only. S3 (TsWash) and S5 (file cleaning) move to round U-CL-CARD-3-D2; Baseline: kept lines for files S5 would clean name U-CL-CARD-3-D2. Q3 wave = a TsWash start (D2). Q4 pill = the mockup's pale chosen accent, same for every section, disc in the section colour. Q5 CardMenuOverlay.cs: Baseline: kept — U-CL-CARD-3-D2. Q6 SizeComparison.uss: not touched; stale comment in the report. Acceptance row 4 (editor) stays n/a (Wash row moves to D2).

## Pack
- Decisions in force: DC-10; plan U-CL-CARD-3 D. The 2 choices of `TestEvidence/rounds/U-CL-CARD-3/kit_gaps.jpg` taken by recommendation: ring 0.1; reading light wider + the family's hue. Chosen section in the card bar: the developer was asked (29 Dez); recommendation in force unless he answers: follow dc-15 — a pale pill in the section's tone holding the disc and the word, fixed at the kit owner (`TsNavBar` «pill» option) and made the card's choice.
- Mockups (open all): `proj_guides/domains/detail-card/screens/dc-01-half-card.jpg`, `dc-02-full-card-top.jpg`, `dc-03-guide-panel-rest.jpg` (the picture goes on behind the panel to the band, DC-329), `dc-13-about-body.jpg`, `dc-14-stories-block.jpg`, `dc-15-card-navbar.jpg`.
- Owners: kit `TsSurface` sheet, `TsReadingLight`, `TsRingMark`, family colours, `TsNavBar`, `Gesture` (`Services/Runtime/Gestures`); card `HeaderBlockView`, `HeroRule`, the section opener; owner_lint tags U-CL-CARD-3-D if any.
- `CardMenuOverlay.cs` and `TimelineBlockView.cs` have uncommitted changes not from these rounds: do not edit them; if the plan needs them, stop and ask.
- Restrictions: a look defect is fixed at its kit owner, never in the card page; before/after prints on the same state; confirm a fix with its own tests only; commit list includes deletions.

## Baseline
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Blocks/Media/Media.uss — U-CL-CARD-3-D2 (S5: the card's own USS cleaning, plan go 29 Dez)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Blocks/Visit/Visit.uss — U-CL-CARD-3-D2 (S5: the card's own USS cleaning, plan go 29 Dez)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Elements/Components.uss — U-CL-CARD-3-D2 (S5: the card's own USS cleaning, plan go 29 Dez)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss — U-CL-CARD-3-D2 (S5: the card's own USS cleaning, plan go 29 Dez)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/CardParts.uss — U-CL-CARD-3-D2 (S5: the card's own USS cleaning, plan go 29 Dez)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss — U-CL-CARD-3-D2 (S5: the card's own USS cleaning, plan go 29 Dez)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Navigation/Screen/CardMenuOverlay.cs — U-CL-CARD-3-D2 (Q5: uncommitted changes not from these rounds)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/CardGuideButton.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Card/Tests/EditMode/NavBarRuleTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/CardTrackGalleryTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardSceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardSectionsSceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/SectionSheetSceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/ButtonStateRule.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/SurfaceRule.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSurface.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Tests/EditMode/ThemeTokenGuardTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Tests/PlayMode/ThemeFrameSceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Tests/PlayMode/ThemePipelineTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Card/Tests/EditMode/FamilyIconAndWordsTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/CardLightSceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Tests/EditMode/GlassRoleGuardTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Tests/PlayMode/TsFieldNavBarTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/GlobalSkinGuardTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardNavBarSceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Tests/PlayMode/OneGlassCensusTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | card at Half and Full beside dc-01/02/03/13/14/15, 4 looks; lamp_economic at Half and Full reads (no ghost name, no empty opener); chosen section as dc-15 | img: TestEvidence/rounds/U-CL-CARD-3-D/card_blocks.jpg | as the mockups | done |
| 2 | navigation | n/a: no navigation change | n/a: look and code round | — | done |
| 3 | code | CardTokens.uss gone; GlobalSkinGuard green on PoiCard.uss; the card's files out of the kit_lint and token baselines | test: GlobalSkinGuardTests | pass | done |
| 4 | editor | n/a: no Editor change unless the plan names one | n/a: look and code round | — | done |
| 5 | data | n/a: no data change | n/a: look and code round | — | done |
| 6 | settings | n/a: no visitor choice changes | n/a: look and code round | — | done |
