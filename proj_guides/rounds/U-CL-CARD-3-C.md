# U-CL-CARD-3-C · detail-card · the card's navigation is the kit bar + the «Contents» block
Size: M
Stage: build
Base: be9ef6a9e
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Apps/*/Data/places/*; tools/owner_lint.baseline; tools/kit_lint.baseline; tools/token_lint.baseline; tools/notes/Card.tsv; proj_guides/domains/app-tab/kit.md; TileStories/Assets/Framework/WallTime/Tests/PlayMode/TimeControlSceneTests.cs; TileStories/Assets/Framework/Services/Runtime/Words/*; TileStories/Assets/Framework/Services/Tests/PlayMode/ThemePixelSetTests.cs; TileStories/Assets/Framework/Services/Tests/PlayMode/TypefaceMeasureTests.cs; TileStories/Assets/Framework/Services/Tests/EditMode/CardStringsTests.cs; TileStories/Assets/Framework/Services/Tests/EditMode/WordImportRunTests.cs
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss — .card-menu is CardMenuOverlay's (uncommitted edits not from these rounds); .card-pager, .nav-contents, .poi-card-nav__guide and --ts-tonal go with U-CL-CARD-3-D (R8 D′, _detail-card.md §4)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round changed only its navigation lines)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/NavBarLookRule.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round changed only its navigation lines)
Baseline: kept TileStories/Assets/Framework/Card/Tests/EditMode/NavBarRuleTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round changed only its navigation lines)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/CardGalleryTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round changed only its navigation lines)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardNavBarSceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round changed only its navigation lines)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/ControlGuardTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round changed only its navigation lines)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/GlobalSkinGuardTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round changed only its navigation lines)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round changed only its navigation lines)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/PanelGuardTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round changed only its navigation lines)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/PlayfulOutlineGuardTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round changed only its navigation lines)
Model: Opus, high

Goal: the card's bar, chrome, time chip and floating slot are kit parts; the card's navigation is the bar (`TsNavBar` in `NavBarView`) plus the «Contents» block; the bar gives Média its button whenever the place's media set has ≥ 1 record, even with no block of that family; the placed model's chip settles by the top seen at mid-screen (`FloatingSlot` reads the seen top).
Replaces: the 7 unused navigation elements (`BarSheetNavView`, `DrawerTreeNavView`, `NextUpNavView`, `ProgressMapNavView`, `FamilyPagerNavView`, `IconTabsChipsNavView`, `KindChipsNavView`), `BuiltInNavElements` and their bases (`BottomBarNavView`, `TabsNavView`, `IconTabsNavView`) → deleted; `CardTimeChip` → `TsChip`; an old `card_settings.navigation` key of a deleted element reads as the bar.
Out: the card's paper, tokens and section colours are R8 (D′); the takeover chips are done (R6); «Up next» (DC-06) stays only as a «later» Editor line.
Look: `proj_guides/domains/detail-card/_detail-card.md` §4 R7 (lines «### R7» to «### R8») and §2.6; `TestEvidence/rounds/U-CL-CARD-3/plan.md` §2 C minus the deleted elements and minus the takeover chips; state: plano do líder (28 Dez).

## Pack
- Decisions in force: §4 R7 «Decisões tuas» (DC-59/97/118, DC-318/319, DC-06). Question 2 taken by recommendation: delete the 7 elements and their bases; the bar + «Contents» are enough; «Up next» stays as a «later» line in the Editor. Question 5 taken by recommendation: until Animate exists the bar's sections are the print's (Guide · About · Stories · Media · Games · Visit); MD-228's order comes with Média block D.
- Mockups (open all): `proj_guides/domains/detail-card/screens/dc-15-card-navbar.jpg` (Guide first with Azu, chosen section as a full disc, words in the section colour), `proj_guides/domains/detail-card/screens/dc-02-full-card-top.jpg`, `proj_guides/domains/navbar/screens/barra-cartao.jpg`.
- Owners: kit `TsNavBar`, `TsChip`, `TsTopBar`; `NavBarRule.Entries`, `NavController`, `CardLayoutView`, `CardNavModel`, `NavContentsBlockView` stay; owner_lint tags U-CL-CARD-3-C.
- `CardMenuOverlay.cs` has uncommitted changes that are not this project's rounds: do not edit or delete it. The plan says whether the glossary and the contents sheet still use it; if it must change, stop and ask.
- Editor: 4.2 Sections and 4.6 «Navigation bar · Section pager · Open Row · Expand Row» stay; 4.2 «Next Up» becomes a «later» line (DC-06).
- Restrictions: «Owner first, never a port» (`__AI_worker.md` §3); before/after prints on the same state; confirm a fix with its own tests only; commit list includes deletions.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | card bar as dc-15 and card top as dc-02, 4 looks; Média button present on a place with records and no media block | img: TestEvidence/rounds/U-CL-CARD-3-C/navbar_before_after.jpg | as dc-15 / dc-02 | done |
| 2 | navigation | tap a section → jump (Média → gallery); the chosen follows the reading line (DC-319) | test: PoiCardNavBarSceneTests | pass | open: PoiCardNavBarSceneTests did not run |
| 3 | code | the 7 elements, BuiltInNavElements and the 3 bases are gone; owner_lint has no U-CL-CARD-3-C line left | run: python tools/owner_lint.py | green, 0 lines tagged U-CL-CARD-3-C | done |
| 4 | editor | 4.2 Next Up is a «later» line; no deleted element is offered | test: NavigationBarEditorTabTests | pass | open: NavigationBarEditorTabTests did not run |
| 5 | data | an old card.json with a deleted element's navigation key reads as the bar and saves without it | test: CardConfigRoundTripTests | pass | open: CardConfigRoundTripTests did not run |
| 6 | settings | n/a: no visitor choice changes | n/a: no visitor choice in this round | — | done |
