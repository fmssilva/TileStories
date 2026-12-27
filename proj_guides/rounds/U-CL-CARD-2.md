# U-CL-CARD-2 · detail-card · the card head is the kit top bar
Size: M
Stage: build
Base: 8a46b4b69
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/*; TileStories/Assets/Framework/Services/Runtime/Ui/Icons/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/TestKit/*; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/detail-card/*; proj_guides/domains/app-tab/*; tools/kit_lint.py; tools/kit_lint.baseline; tools/token_lint.baseline; tools/tests/*; TestEvidence/rounds/U-CL-CARD-2/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/PoiEditor/Tests/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/*
Model: Opus, medium

Goal: the detail card (Half, Full, menu) wears the kit `TsTopBar` like the dock does since U-KIT-DOCKHEAD: ✕/‹, title and action buttons inside one full-width bar with the decided curve; the card's own head code is gone. The card's About text reads in all 4 looks. The card asks its icons by function.
Replaces: the card's own close button beside the bar (`PoiCardSheetView` ✕ `TsIconButton("close")`) and `NavMenuHeader`: migrated into `TsTopBar`, old code deleted; `CardOnWallView` own sortingOrder loop: deleted (`WallPanelView.Stack` via `WorldStackRule` owns world draw order).
Out: the dock (U-KIT-DOCKHEAD, closed), the Takeover chips and block class renames (U-CL-CARD-3), the card in the world container (U-CL-CARD-WORLD).
Look: `proj_guides/domains/app-tab/_app-tab.md` rows U-KIT-TOPBAR-C, U-KIT-TOPBAR-D, U-KIT-DOCKHEAD (the bar rule); `proj_guides/domains/detail-card/_todo.md` lines 20-33 (this round's items). State: decided.

## Pack
- Decisions in force (verbatim in the app-tab rows named in Look): the top bar skeleton rule (full width, to the top edge, curve 0 → max, everything inside, kit buttons, filters only add height + line A); max 93 % light / 94 % dark, hold point automatic (middle of the lowest element, `TsTopBar.FitBand()`); one gap token both sides of line A; dock head = `TsTopBar` InPanel (U-KIT-DOCKHEAD). Premium icon stroke 1.5 (U-ICONS-PRINTS). Icon labels: default off, a label field per icon (U-ICONS-2).
- Mockups (open all): `TestEvidence/rounds/U-KIT-TOPBAR-D/topbar.jpg` (the approved bar, 4 looks); `TestEvidence/rounds/U-TOPBAR-PRINTS/topbars.jpg` (print `card_full`: today's defect — empty opaque band, hard edge over the image, ✕ outside the bar); `TestEvidence/rounds/U-KIT-DOCKHEAD/dock.jpg` (how the dock head looks now: the same bar on a sheet).
- Owners: `TsTopBar` (Page/) is the only head; `TsIcons` function ids; `PoiCardSheetView.cs` (✕ ~213-221, «Where» icon asked by drawing ~95); `NavItems.cs` `NavMenuHeader` ~110; `NavSlots.Top` (decide in the plan: does it map to `TsTopBar.Filters`? recommend yes if it is a filter row, else keep it as a body slot and say why); `CardOnWallView.cs:64`; Editor help text «Glass» in the POI Editor detail-card help (find it) is out of date → rewrite to the bar rule; Editor node 1.2.2 Surfaces rows stay the bar's only knobs.
- Also (from U-KIT-DOCKHEAD prints): in the Playful dock the card's hero title shows through the glass — fix at the owner (token/kit), not in the card.
- Restrictions: no card-local colours, opacities or head rows; the About text colour comes from the look's token (fix at the token/kit owner if the defect is there). A file the round touches is cleaned whole (or `Baseline: kept <path> — <reason naming round>`).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | card Half, Full and menu head = the kit bar (full width, curve, ✕ and actions inside) in the 4 looks, side by side with topbar.jpg; About text legible in Playful light over the wall | img: TestEvidence/rounds/U-CL-CARD-2/card.jpg | matches the bar rule; no band, no ✕ outside | open |
| 2 | code | the card has no own head row or close button; `NavMenuHeader` gone or a thin `TsTopBar` client | test: PageTopGuardTests, CardHeadTests | green | open |
| 3 | code | `CardOnWallView` keeps no sortingOrder of its own | test: WorldLayerCensusTests | green | open |
| 4 | code | kit_lint red if a card page builds its own head row | run: python tools/tests/test_kit_lint.py | OK | open |
| 5 | code | card icons asked by function (no drawing names), Share/✕/⌄ with label fields | test: CardHeadTests | green | open |
| 6 | editor | detail-card help text describes the bar rule (no «Glass» band); no new card-local head rows | file: the help file | updated | open |
| 7 | data | the unused `top_band` field and its Top Band row leave `CardConfigData` and the Editor; no wall JSON holds it | test: DetailCardEditorTabTests | green | open |
| 8 | settings | n/a: no visitor setting | n/a: no visitor setting | | open |
| 9 | navigation | ‹/✕ in the card bar keep today's path behaviour (menu ‹ back, Full ✕ closes to Half/closed as today) | test: PoiCardSceneTests, CardFlowSceneTests | green | open |

## Go (27 Dez, Architect)
Plan accepted as returned, with every recommendation:
- Q1 Paths: AppShell/Tests, PoiEditor/Tests, the theme assets and Theme/ added (above). Wall/Tests: run only.
- Q2 Baselines: re-label untouched lines to U-CL-CARD-3; keep PoiCard.uss/Navigation.uss → U-CL-CARD-3, PoiCardHost + ReduceMotion/GoBack/scrollOffset → U-CL-CARD-1, VideoPanel/PullQuote → U-CL-CARD-3; the SheetMotion line → new round U-CL-CARD-SHEET (I add it to `_app-tab.md`).
- Q3 Top Band: delete the row, the field and its labels.
- Q4 Band over the hero at Half: the bar's own gradient everywhere, as the decided `top-card` demo.
- Q5 Size: whole round.
- `NavSlots.Top` → `TsTopBar.Filters`. Proof names fixed in the table (CardHeadTests new; PoiCardSceneTests + CardFlowSceneTests).
- Defects 8 and 9: fix at the token/surface owner after the step-1 print; if the owner is a theme value, it changes for all clients — show it in card.jpg beside the old crop.
