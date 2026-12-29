# U-CARD-ELEMENT-TAPS · detail-card · a story's picture or video opens Média's item page
Size: S
Stage: build
Base: 813bc55b0
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/Services/Runtime/Paths/FrameworkPaths.cs; tools/owner_lint.baseline; tools/kit_lint.baseline; tools/token_lint.baseline; tools/notes/Card.tsv
Model: Opus, high
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Blocks/Media/Media.uss — U-CARD-FULLVIEW-PAGE (R6: the takeover and hero rules left in it; this round deleted only the lightbox, zoom-pan and video panel rules) and U-THEME-RENAME (off-prefix --ts-* names)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round only took OpenTakeover out)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardStorySceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round only renamed OpensViewer)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round only dropped the deleted files' allowances)

Goal: tapping a picture in a story (picture, picture pair, carousel) opens Média's item page of that file's record, and ‹ returns to the same story page at the same scroll; a picture whose file has no Média record opens nothing; a story's video is a muted looping poster that opens its item; the card's own picture viewer, zoom-pan surface and video panel no longer exist.
Replaces: `PictureViewer`, `ZoomPanSurface`, `VideoPanel`, the viewer kind of `CardPath` (ViewerKind/ViewerAddress), `VideoElement`'s in-place player → deleted; taps go to `MediaService.Open` / `PoiCardHost.OpenMedia` by record.
Out: the block full view and «Read the story ›» are R6 (U-CARD-FULLVIEW-PAGE); «Tell it on the wall» is the world container's; no new kit part.
Look: `proj_guides/domains/detail-card/_detail-card.md` §4 R4 (lines «### R4» to «### R5») and §2.4; state: plano do líder (28 Dez).

## Pack
- Decisions in force: §4 R4 «Decisões tuas» word for word (Média §21, 22 Dez: a picture with a record opens the item page, the only one; 28 Dez). Question 4 taken by recommendation: a story picture without a Média record opens nothing.
- Mockups (open all): `proj_guides/domains/detail-card/screens/dc-14-stories-block.jpg` (the picture in the column, the two tonal buttons, «Read the story ›»).
- Owners: Média item page (`MediaItemPage` on `TsItemPage`), `MediaService.Open`, `PoiCardHost.OpenMedia`, `PathPage` (return to the same page and scroll); owner_lint tags U-CARD-ELEMENT-TAPS (7 lines in `tools/owner_lint.baseline`).
- «Watch»: the round's first progress line says what it opens today and its owner (video = Média record; visit = Guide) before touching it.
- Editor: the picture elements' «Tap» option becomes «Opens the item» · «None»; help: «opens the item page when the picture has a record in Média».
- Restrictions: «Owner first, never a port» (`__AI_worker.md` §3); before/after prints on the same state; confirm a fix with its own tests only.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | story page: picture and video poster as dc-14; tap → Média item page; 4 looks | img: TestEvidence/rounds/U-CARD-ELEMENT-TAPS/element_taps_before_after.jpg | as dc-14 | done |
| 2 | navigation | story picture → item page → ‹ returns to the same story page and scroll; picture without a record: nothing opens | test: CardStoryMediaGalleryTests, AppPathSceneTests, PoiCardPageChromeSceneTests | pass | done |
| 3 | code | PictureViewer, ZoomPanSurface, VideoPanel and the viewer path kind are gone; owner_lint has no U-CARD-ELEMENT-TAPS line left | run: python tools/owner_lint.py | green, 0 lines tagged U-CARD-ELEMENT-TAPS | done |
| 4 | editor | the picture elements' Tap option reads «Opens the item» · «None» with its help | test: StoryEditorTabTests, ElementRegistryTests, ElementRulesTests | pass | done |
| 5 | data | n/a: no data change; a picture opens its item only through its file's existing record | n/a: no data change in this round | — | done |
| 6 | settings | n/a: no visitor choice changes | n/a: no visitor choice in this round | — | done |
