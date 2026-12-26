# U-KIT-DOCKHEAD · app-tab · the dock's head is the kit's top bar (option C), filters inside it
Size: M
Stage: build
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
| 1 | design | the dock head matches option C in the 4 looks, closed and filters open; Playful light About readable; landscape: the About text stays under the search bar | img: TestEvidence/rounds/U-KIT-DOCKHEAD/dock.jpg | 4 looks × closed/open/low/landscape | open: missing TestEvidence/rounds/U-KIT-DOCKHEAD/dock.jpg |
| 2 | code | `TsSheet` has no own head row/filters/controls; the head is `TsTopBar` InPanel | test: TsSheetDockTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-DOCKHEAD |
| 3 | code | the dock rises to Half on filters open and returns to its earlier height | test: DockSheetSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-DOCKHEAD |
| 4 | code | one path places a page in the world | test: MediaGallerySceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-DOCKHEAD |
| 5 | code | kit_lint goes red if a page touches `TsSheet.FilterRow/HeadRow` | run: python tools/kit_lint.py | 0 problems; red-case test | done |
| 6 | editor | node 1.2.6 text updated; demo ▶ opens the dock with filters | test: EditorIndexTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-DOCKHEAD |
| 7 | data | n/a: no data change | n/a: no data file or key changes | n/a | done |
| 8 | settings | n/a: no visitor setting | n/a: the dock has no visitor choice | n/a | done |
| 9 | navigation | ‹ closes the open filters first, then the dock | test: DockSheetSceneTests; test: MediaGallerySceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-DOCKHEAD |

## Plan
Read: L0, «Rules you will be checked on», L1 Media, L1 TestKit, the kit card + «Regras de todos os ecrãs», L2 Surfaces/Page/Screens/Theme/Media Page/Guards; `study.md`, `dock_world.jpg`, `c_open_pl.jpg`; BOARD defect lines 108-109 + their prints (`U-WORLD-LAYERS-1/layers.jpg`, `U-WC2-8f2/wall.jpg`); code: `TsSheet`, `TsTopBar`, `DockHeadRule`, `PageView`, `TsScrollPage`, `TsItemPage` (world part), `MediaGalleryPage` (PlaceIn/Seat/ShowFilters), `AppMediaHost.Put`, `ComponentGallerySheet/Templates/Level4`, `Surfaces.uss` + `Page.uss` dock rules, `kit_lint` OWNER_RULES, EditorIndex 1.2.6 `templates.sheet-page` + `DesignRows.TemplatesDemoRow`. Pre-checks: `ctx --verify` fresh; MCP answers (console: no compile error); `compile.py` 0 errors in 25 projects.
Search (`ctx.py --find` «dock head», «filter row» + grep `FilterRow|HeadRow|ControlRow|DockHead\.|Filters\(`): users of the dock's own row = `MediaGalleryPage.Seat`, `PageView.SetPlace`, `ComponentGallerySheet` ×5, `ComponentGalleryTemplates` ×1, `Page.uss:211`, `ComponentGallery.uss:106`, tests `TsSheetDockTests`, `MediaGallerySceneTests` ×4. `DockHead.PageControls` has no runtime user (demo only).

### Steps (each: owner · dimension; "do esqueleto" / "feito aqui" / "n/a")
1. **TsTopBar: the InPanel form takes Filters in flow** — exists: `TsTopBar.Filters(row)` + `Hold(row)`. Feito aqui (kit, L4): in `InPanel` the filters box stands in the flow under the held row (`.ts-topbar--in-panel > .ts-topbar__filters { position: relative }`, `FitBand` skips `Near` for it; the band `_top` already hidden in InPanel = paints nothing, the dock is the surface); line A (`FiltersLine`) shows only while a panel is in Filters; one gap token both sides (`SurfaceRule.TopLineGap`, as on screen). Design: kit L4 + tokens `--ts-topbar-line-gap`/`--ts-dock-head-gap` (no new token planned; one only if the print asks, in `valores.md` + theme). Kit row + options sheet: InPanel closed/open in the 4 looks on the Sheet demo page.
2. **TsSheet (dock): the head is `Top`** — feito aqui (kit, L1 surface part). Deleted: `_row/_gap/_filters/_controls`, `HeadRow/FilterRow/ControlRow`, `RowClass/RowOnClass/NoRowClass/GapClass` and their USS (`Surfaces.uss:241-249`, `Page.uss:211`). The dock shows its `_top` (no title, no buttons: `SetEnd(false,false)`, no close). New API, the one path for a page in the world: `Seat(VisualElement page, VisualElement line)` (page into the body, line held by `Top.Hold`; null line = `DockHead.None`, the content `--ts-space-1` under the grab as today); `Head` (DockHead) stays, set by `DockHeadRule`, and only says which line is held (`SetLine(DockHead, VisualElement)`; the filter↔controls cross-fade becomes the held row's swap through `UiMotion.Of`). `Panel(VisualElement panel)`: `Top.Filters(panel)`, remembers the height and rises to Half (`SetStop("half")`, SheetMotion's transition = the motion gate's); `Panel(null)` returns to the remembered height (`RestAtCm`). Drag stays on the grab + the held row (`Motion.Drag.TakeFrom(_top, true)`).
3. **TsScrollPage: one place for the line and the panel** — feito aqui (kit L5). `PlaceIn(World, TsSheet dock)` (type the dock, was `VisualElement`) seats the page by `dock.Seat(Root, line)`; new `Line(VisualElement)` + `Panel(VisualElement panel, Action close)`: screen = today's `Pin`/head `Filters` (unchanged look), world = `dock.SetLine` / `dock.Panel`. `Path.BackInside` = close the open panel (navigation: ‹ closes the filters first, then the page; the skeleton owns it, no page Back by hand, kit_lint §10).
4. **MediaGalleryPage: a thin client** — code (Media/Page). `Seat` loses its `InDock` branch and every `Dock.FilterRow` hand: it calls `Skeleton.Line(InStrip ? StripHead : Line)` and `Skeleton.Panel(FiltersOpen ? Panel : null, CloseFilters)`; the panel is pinned in the dock head (not inserted in the scroll); `OpenFromStrip` = `ShowFilters(true)` (the dock's rise is the kit's). `ShowDockHead` → `Dock.Head = DockHeadRule.Of(...)` stays (the rule is the kit's). Low dock (strip) = the same band with `StripHead`. Cleaned whole; `Baseline: kept MediaGalleryPage.cs -- _reduceMotion x5, U-CL-CARD-1 (the card's flag, another domain's open decision)`.
5. **PageView.SetPlace(World)** — code (Screens). `Dock.Seat(Page, HeadRow)` + `Dock.Head = DockHead.FilterRow`; the screen branch unchanged. Same call as the gallery = one path.
6. **AppMediaHost.Put** — code (AppShell). `Page.PlaceIn(Dock)` unchanged in shape; drops nothing else (it never touched the row). Only if step 3's signature asks.
7. **Item page in the world (U-MD10)** — n/a in code: `TsItemPage` in the world has no dock and no controls row (its `TsItemPanel` + the piece's `TsCommandRows` under the world piece); `DockHead.PageControls` stays a `TsSheet` line kind (demo "sheet-controls") so a future page-controls client uses the same band. See Q3.
8. **kit_lint §23 «dock head by hand»** — new `OwnerRule`: `\b\w*[Dd]ock\s*\.\s*(?:FilterRow|HeadRow|ControlRow|Top)\b` and `\.Top\s*\.\s*(?:Hold|Filters)\s*\(` on a sheet outside `KIT_UI`; section in `SECTION_ORDER`/`REASONED`; red-case + green-case tests in `tools/tests/test_kit_lint.py`. Starts at 0 hits (no baseline lines).
9. **Demo pages** (`ComponentGallerySheet`, `Templates`) — design. Docks built with `Seat`/`SetLine`/`Panel`: closed, filters open, low (strip head), controls, none, and the landscape case on the Sheet page; icons by function (`TsIcons`) so the file leaves the §15 baseline (2 lines). `ComponentGallery.uss:106` rule retargeted to `.ts-topbar__held`.
10. **Editor** — `EditorIndex.json` 1.2.6 `templates.sheet-page` help (2 lines): «… in the world the head stays on top; the dock's head is the Top bar (In panel, no title): the page's line, and under line A its open filters, the dock rising to Half.» + `unity` field; `EDITOR_INDEX.md` regenerated/edited the same. ▶: the 1.2.6 demo «ar» (TplAr) opens the dock with its filters open. EditorIndexTests.
11. **Kit docs** — `kit_catalog.py` (TsSheet/TsTopBar rows, options), `_app-tab.md` row status; `valores.md` only if a token changes.
12. **The two BOARD defects** — step 0 of the build: print Playful light About in the world dock + phone landscape, read which owner paints them (see Q1), fix there.
Data n/a (no file/key); settings n/a (filters open = page state, not a choice; `MediaSettings.PinnedColumns` untouched).

### Tests (the round's, nothing wider)
EditMode: `TsSheetDockTests` (rewrite `TheHead_ShowsOneLayer…` → `TheHead_IsTheTopBar_InPanel_NoTitle_LineHeld`; new `APanel_RaisesToHalf_AndCloseReturnsToTheEarlierHeight`; `TheSheetPage_…` asserts `Dock.Line`), `TsTopBarTests` (InPanel filters in flow, line A only with a panel), `DockHeadRuleTests` (unchanged, run), `EditorIndexTests`. PlayMode: `DockSheetSceneTests` (head measures, rise/return, ‹ closes the panel then the dock), `MediaGallerySceneTests` (the 4 `FilterRow` asserts → `Dock.Line`; `TheCardsDisc_PutsTheSamePage_InTheDockOverTheWall_AndBack` = one path; strip button), `Prints_Dock` extended to closed/open/low/landscape × 4 looks → `TestEvidence/rounds/U-KIT-DOCKHEAD/dock.jpg` (mockup C | Unity). `python -m pytest tools/tests/test_kit_lint.py`.

### Acceptance additions (proposed)
Row 5 proof: `run: python -m pytest tools/tests/test_kit_lint.py` (the red case). Row 9 also `test: MediaGallerySceneTests` (gallery Back). Row 1 split if Q1 lands outside Paths.

### Questions (each with my recommendation; I go on with it)
1. **The two BOARD defects are in the card's sheet, not `TsSheet`.** The «About» dock in the prints is `PoiCardSheetView` at Peek over the world (Card domain, `CardTokens.uss`; kit_lint.baseline says it moves to `TsSheet` in U-CL-CARD-2). Neither is in Paths. **Rec.:** build step 0 reads the cause; if it is a kit owner (the glass face's Playful light alpha over a dark world = L1 token in `valores.md`/theme; the landscape top limit = `SheetStopRule`) I fix it here; if it lives only in Card files, add `TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/*` + `Card/Tests/*` to Paths, or move both to U-CL-CARD-2 (where the card sheet becomes `TsSheet`, which avoids cleaning `PoiCardSheetView` whole twice). My pick if no answer: kit fix here when possible, else note them to U-CL-CARD-2.
2. **Line A while closed:** off (study Q4, mockup C closed). The grab zone + gap separate the line from the grid. **Rec.:** off.
3. **Item page in the world:** today it has no dock/controls row (TsItemPanel + world command rows), so «the same band» has no client yet. **Rec.:** keep `DockHead.PageControls` as a line kind of the same band (demo only); no change to `TsItemPage` here.
4. **Filter↔controls cross-fade (MD-266)** was two stacked layers; with one held row it becomes a swap. **Rec.:** a short fade through `UiMotion.Of` on the held row; same feel, one owner.
5. **Rise when the dock is already above Half** (dragged high): **Rec.:** rise only if lower than Half; return only if the visitor has not dragged meanwhile.
Files outside Paths I may need: `Card/Runtime/Sheet/Screen/*`, `Card/Tests/*` (only per Q1).

## Go
Plan accepted, all recommendations:
1. Step 0: print both defects and find the cause. A kit owner (Playful light glass token, `SheetStopRule` landscape) → fix here. Cause only in Card files → both defects move to U-CL-CARD-2 (I note it on the BOARD); no Card paths here. If they move, split row 1: the dock rows stay here; the two defects are marked `moved: U-CL-CARD-2`.
2. Line A off while closed.
3. `DockHead.PageControls` as a line kind, demo only; `TsItemPage` unchanged.
4. One held row with a short fade through `UiMotion.Of`.
5. Rise only from below Half; return only if the visitor did not drag meanwhile.
Table changes applied (rows 5, 9). `MediaGalleryPage.cs` `_reduceMotion` baseline kept (U-CL-CARD-1) — write the `Baseline: kept` line.
