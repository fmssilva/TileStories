# U-CL-CARD-3-D · detail-card · the card's paper, light and section colours are the kit's; no CardTokens.uss
Size: M
Stage: plan
Base: 66e44f3c1
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Runtime/Gestures/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Apps/LivingRoom/*; tools/owner_lint.baseline; tools/kit_lint.baseline; tools/token_lint.baseline; tools/notes/Card.tsv; proj_guides/domains/app-tab/kit.md
Model: Opus, high

Goal: the card's paper is the kit surface `sheet`, the rim light is `TsReadingLight`, section styles come from the kit's family colours, and `CardTokens.uss` no longer exists; what stays in the card is out of the kit_lint, token and owner_lint baselines; a near-empty card (lamp_economic: header + «Media · 1») reads well at Half and Full; the chosen section in the card bar matches dc-15.
Replaces: `CardTokens.uss` (+ the serialized field on `PoiCardHost` and the line in `LivingRoomBlocksTests`), the card's own paper/rim/section paint, left-over px; `PoiCard.uss` paint on `.ts-sheet--paper .poi-card__stack` and `.poi-card__page-slot` (GlobalSkinGuard red); `CardChromeView`'s raw PointerUp (→ a kit `Gesture` form).
Out: «See it as» and the dc-14 «Watch» button are R9/R10 (U-DC29); Games and Visit blocks stay until their domains decide (DC-98).
Look: `proj_guides/domains/detail-card/_detail-card.md` §4 R8 (lines «### R8» to «### R9», including the 29 Dez additions), §2.7, §2.8; `TestEvidence/rounds/U-CL-CARD-3/plan.md` §2 D minus the px of deleted views and minus «pins → TsPointLayer»; state: plano do líder (28 Dez).

## Pack
- Decisions in force: DC-10; plan U-CL-CARD-3 D. The 2 choices of `TestEvidence/rounds/U-CL-CARD-3/kit_gaps.jpg` taken by recommendation: ring 0.1; reading light wider + the family's hue. Chosen section in the card bar: the developer was asked (29 Dez); recommendation in force unless he answers: follow dc-15 — a pale pill in the section's tone holding the disc and the word, fixed at the kit owner (`TsNavBar` «pill» option) and made the card's choice.
- Mockups (open all): `proj_guides/domains/detail-card/screens/dc-01-half-card.jpg`, `dc-02-full-card-top.jpg`, `dc-03-guide-panel-rest.jpg` (the picture goes on behind the panel to the band, DC-329), `dc-13-about-body.jpg`, `dc-14-stories-block.jpg`, `dc-15-card-navbar.jpg`.
- Owners: kit `TsSurface` sheet, `TsReadingLight`, `TsRingMark`, family colours, `TsNavBar`, `Gesture` (`Services/Runtime/Gestures`); card `HeaderBlockView`, `HeroRule`, the section opener; owner_lint tags U-CL-CARD-3-D if any.
- `CardMenuOverlay.cs` and `TimelineBlockView.cs` have uncommitted changes not from these rounds: do not edit them; if the plan needs them, stop and ask.
- Restrictions: a look defect is fixed at its kit owner, never in the card page; before/after prints on the same state; confirm a fix with its own tests only; commit list includes deletions.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | card at Half and Full beside dc-01/02/03/13/14/15, 4 looks; lamp_economic at Half and Full reads (no ghost name, no empty opener); chosen section as dc-15 | img: TestEvidence/rounds/U-CL-CARD-3-D/card_blocks.jpg | as the mockups | open |
| 2 | navigation | n/a: no navigation change | n/a: look and code round | — | open |
| 3 | code | CardTokens.uss gone; GlobalSkinGuard green on PoiCard.uss; the card's files out of the kit_lint and token baselines | test: GlobalSkinGuardTests | pass | open |
| 4 | editor | n/a: no Editor change unless the plan names one | n/a: look and code round | — | open |
| 5 | data | n/a: no data change | n/a: look and code round | — | open |
| 6 | settings | n/a: no visitor choice changes | n/a: look and code round | — | open |
