# U-CARD-FULLVIEW-PAGE · detail-card · a block's full view is a kit scroll page; the Guide shows a detail on Média's item page
Size: M
Stage: build
Base: e9bd6c2b5
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/Guide/*; TileStories/Assets/Apps/LivingRoom/Data/places/painting.json; tools/owner_lint.baseline; tools/kit_lint.baseline; tools/token_lint.baseline; tools/notes/Card.tsv; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; TileStories/Assets/Framework/Services/*; proj_guides/domains/app-tab/kit.md; proj_guides/_6.1_Editor_Index/render_index.py
Model: Opus, high
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Blocks/Media/Media.uss — U-CL-CARD-3 (R8 D′: the card's paper and tokens leave the baselines; this round only took out the takeover's rules)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/CardParts.uss — U-CL-CARD-3 (R8 D′: the card's paper and tokens leave the baselines; this round only took out .card-full-view)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round added two flex rules)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round only lowered CardShowMark's allowance)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/TsChipRow.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round added Reveal)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round added ShowAcross)

Goal: a block's full view («Read the story ›», an opened block) is a `TsScrollPage` with the kit top bar and the siblings' chips in the bar's filter row (`TsTopBar.Filters`), and the foot is a `TsPageLink`; ‹ returns to the card as you left it (stop and scroll), the phone's back through `PathPage.BackLast`; when the Guide shows a detail (`d:`), it opens Média's item page with the gold frame on that detail instead of zooming inside the card.
Replaces: `TakeoverView`'s own `PageView`, `TsScroll` and `SwipeGrab` → the kit's `TsScrollPage`; `CardShowMark` `Mark.Picture` and the card's zoom glide on a picture → Média item page with `TsShowFrame`; the rest of `Card/Runtime/Blocks/Media/Media.uss` that only served the takeover.
Also (tidy from R4): `painting.json` rows `open_viewer` (4) and `play_in_place` (1) saved as `open_item`; EditorIndex 4.6 «Picture viewer · Video player» rows dropped and 5.2 «Picture viewer / Picture tap / Pair tap / Video tap» → «Opens the item · None» (EditorIndex.json and the Lab's EDITOR_INDEX.md re-rendered).
Out: card navigation bar, chrome and time chip are R7 (C′); the card's paper and tokens are R8 (D′); the «Watch» button of dc-14 is R9/R10.
Look: `proj_guides/domains/detail-card/_detail-card.md` §4 R6 (lines «### R6» to «### R7»), §2.5 and §2.10; state: plano do líder (28 Dez).

## Pack
- Decisions in force: §4 R6 «Decisões tuas» word for word (DC-11, CA-09, U-KIT-PAGE `PathPage`, `TsTopBar.Filters` 22 Dez, DC-245 + Média §21); none to take.
- Mockups (open all): `proj_guides/domains/detail-card/screens/dc-09-zoom.jpg` (gold corners, soft ✕ — now on the item page), `proj_guides/domains/detail-card/screens/dc-14-stories-block.jpg` («Read the story ›»).
- Owners: `TsScrollPage`, `TsTopBar.Filters`, `TsPageLink`, `PathPage` (kit); `MediaItemPage` + `TsShowFrame` (Média, Helpers); `CardShowTargets` stays the card's target list; owner_lint tags U-CARD-FULLVIEW-PAGE.
- `AppPathSceneTests` moves to `OpenFullView` (no takeover path).
- Restrictions: «Owner first, never a port» (`__AI_worker.md` §3); before/after prints on the same state; confirm a fix with its own tests only.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | a story in full view: kit top bar, siblings' chips in the filter row, `TsPageLink` foot; Guide detail on the item page with the gold frame as dc-09; 4 looks | img: TestEvidence/rounds/U-CARD-FULLVIEW-PAGE/fullview_before_after.jpg | as dc-14 / dc-09 | done |
| 2 | navigation | full view → ‹ back to the card at the same stop and scroll; phone back through PathPage.BackLast; chip → sibling block | test: PoiCardFullViewSiblingsSceneTests | pass | done |
| 3 | code | TakeoverView on TsScrollPage (no own PageView/TsScroll/SwipeGrab), Mark.Picture gone; owner_lint has no U-CARD-FULLVIEW-PAGE line left | run: python tools/owner_lint.py | green, 0 lines tagged U-CARD-FULLVIEW-PAGE | done |
| 4 | editor | 4.6 page chrome unchanged; 4.6 viewer rows gone, 5.2 taps read «Opens the item · None» | test: StoryEditorTabTests | pass | done |
| 5 | data | painting.json holds no open_viewer / play_in_place; old values still read as open_item | test: ElementDataRoundTripTests | pass | done |
| 6 | settings | n/a: no visitor choice changes | n/a: no visitor choice in this round | — | done |
