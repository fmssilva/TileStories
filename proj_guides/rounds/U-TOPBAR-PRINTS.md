# U-TOPBAR-PRINTS · app-tab · prints of every client page's top bar
Size: S
Stage: build
Base: 0b73e85
Paths: TestEvidence/rounds/U-TOPBAR-PRINTS/*; proj_guides/domains/app-tab/_app-tab.md
Model: Opus, medium

Goal: show the developer, in the 4 looks, that every existing client page gets its head from the kit `TsTopBar` (audit 24 Dez, `_app-tab.md` row U-TOPBAR-AUDIT), and the two filter-row variants (filters inside the top bar; the world dock's own filter row). Prints only: no code change. If a print shows a defect, list it with its owning round (the audit's fix list), do not fix it here.
Out: any code; the fixes (U-CL-CARD-2/3, U-CL-GUIDE, U-CL-WALL, U-CL-FIND, U-CL-SHELL, media).

## Pack
- Tests (all existing `Explicit("prints")`, run by test_names only, ONE job): `V8SweepPrintsTests` `Sweep_Entry`, `Sweep_World`, `Sweep_Card`, `Sweep_Media` with run="after" in the 4 looks (they overwrite `TestEvidence/U-CL/sweep/after/`; that is fine); `MediaGallerySceneTests.Prints_TopBar` (4 looks) and `Prints_Dock`. Optional if cheap: `AppPathSceneTests.Prints_BlockPage_OpenCloseReturn_FourLooks` (Takeover head).
- Build one contact sheet: 4 looks × ~14 pages (entry_start, consent, choose, hello, camera, world_home, arstatus, ontap, explore, card_half, guide_panel, card_full, media_gallery, media_item) + topbar filters + dock; labels on each cell.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | every client page's head in the 4 looks + both filter-row variants, on one sheet I looked at | img: TestEvidence/rounds/U-TOPBAR-PRINTS/topbars.jpg | each page's head is the kit top bar; the open items match the audit list | open: missing TestEvidence/rounds/U-TOPBAR-PRINTS/topbars.jpg |
| 2 | code | n/a: prints only, no code | n/a: prints only | n/a: prints only | done |
| 3 | editor | n/a: no author choice | n/a: no author choice | n/a: no author choice | done |
| 4 | data | n/a: nothing stored | n/a: nothing stored | n/a: nothing stored | done |
| 5 | settings | n/a: no visitor choice | n/a: no visitor choice | n/a: no visitor choice | done |
| 6 | navigation | n/a: no page change | n/a: no page change | n/a: no page change | done |
