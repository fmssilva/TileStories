# U-KIT-DOCKHEAD · app-tab · the dock's head is the kit's top bar (option C), filters inside it
Size: M
Stage: plan
Base: eecc49198
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/*; TileStories/Assets/Framework/Services/Runtime/Ui/Screens/*; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Media/Runtime/Page/*; TileStories/Assets/Framework/Media/Tests/*; TileStories/Assets/Framework/AppShell/Runtime/AppMediaHost.cs; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/app-tab/*; proj_guides/domains/media/*; tools/kit_lint.py; tools/kit_lint.baseline; tools/token_lint.baseline; tools/tests/*; TestEvidence/rounds/U-KIT-DOCKHEAD/*
Model: Opus, medium

Goal: the dock's head (`TsSheet` dock) becomes the kit's `TsTopBar` in its InPanel form with no title, with the top bar's own Filters option. Closed: as today. Filters open: held in the dock's head under line A (only while open); the dock rises to Half and comes back to its earlier height. The low dock uses the same band; the item page's controls in the world (U-MD10) too. One head owner for every dock and panel.
Replaces: `TsSheet`'s own `_row/_filters/_controls/_gap` (deleted); the two paths for placing a page in the world (`MediaGalleryPage.Seat` and `PageView.SetPlace(World)`) become one; pages lose any hand on `TsSheet.FilterRow/HeadRow` (kit_lint rule that goes red if a page touches them).
Out: the card's head (U-CL-CARD-2, next); the top bar's curve (decided and built, TOPBAR-D).
Look: `TestEvidence/rounds/U-DOCK-WORLD-STUDY/dock_world.jpg` option C (`c_closed_*.jpg`, `c_open_*.jpg`, 4 looks) = the decided mockup; `study.md`; state: decidido 24 Dez (C).

## Pack
- Decisions in force: `domains/app-tab/_app-tab.md` row U-KIT-DOCKHEAD (C; card head + dock together in U-CL-CARD-2: yes); top bar rule (full width from the top, gradient by `TsTopBar`'s automatic point, 93/94 %, filters only add height + line A, one gap token both sides of line A); ‹ closes the open panel first.
- Defects to fix here, at the dock-head owner (BOARD):
  1. Playful light: the About title and text in the world dock barely read (dark on dark) — 24 Dez.
  2. Phone on its side: the dock's About text rises over the search bar — 25 Dez (print the landscape case).
- Owners: `Services/Runtime/Ui/Components/Surfaces/TsSheet.cs`, `Components/Page/TsTopBar.cs`, `Screens/PageView.cs`, `Media/Runtime/Page/MediaGalleryPage.cs`, `AppShell/Runtime/AppMediaHost.cs`, `Services/Dev/ComponentGallery/ComponentGallerySheet.cs`.
- Restrictions: kit first, tokens only; clients call the skeleton. A file the round touches is cleaned whole. Editor: only the 2-line text of node 1.2.6 changes.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | the dock head matches option C in the 4 looks, closed and filters open; Playful light About readable; landscape: the About text stays under the search bar | img: TestEvidence/rounds/U-KIT-DOCKHEAD/dock.jpg | 4 looks × closed/open/low/landscape | open |
| 2 | code | `TsSheet` has no own head row/filters/controls; the head is `TsTopBar` InPanel | test: TsSheetDockTests | green | open |
| 3 | code | the dock rises to Half on filters open and returns to its earlier height | test: DockSheetSceneTests | green | open |
| 4 | code | one path places a page in the world | test: MediaGallerySceneTests | green | open |
| 5 | code | kit_lint goes red if a page touches `TsSheet.FilterRow/HeadRow` | run: python tools/kit_lint.py | 0 problems; red-case test | open |
| 6 | editor | node 1.2.6 text updated; demo ▶ opens the dock with filters | test: EditorIndexTests | green | open |
| 7 | data | n/a: no data change | n/a: no data file or key changes | n/a | open |
| 8 | settings | n/a: no visitor setting | n/a: the dock has no visitor choice | n/a | open |
| 9 | navigation | ‹ closes the open filters first, then the dock | test: DockSheetSceneTests | green | open |
