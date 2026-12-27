# U-CL-CARD-SHEET · card (client) · the card is a kit TsSheet; Back, scroll and motion through the kit
Size: L (C1 changes a shared kit part; C2 + C4 split out to U-CL-CARD-MOTION)
Stage: build
Base: a067c8f64 (build after U-HEALTH and U-KIT-DOCK-ROOM close)
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/TestKit/PlayMode/CardTestInput.cs; TileStories/Assets/Framework/Media/Runtime/Page/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/*; TileStories/Assets/Framework/Services/Runtime/Ui/Path/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Tests/*; tools/kit_lint.baseline; TestEvidence/rounds/U-CL-CARD-SHEET/*; proj_guides/domains/app-tab/_app-tab.md; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/kit_use_audit.md; proj_guides/BOARD.md
Model: Opus, medium

Goal: The detail card is one kit `TsSheet`, with Peek/Half/Full, drag and spring, as the dock already is. The card client gives only its content. Back (‹ and Escape) goes through the router (`PathPage.BackInsideHere`). Scroll goes through `TsScroll` and the page state through PathPage Capture/Restore. Reduce Motion comes from `UiMotion.Of`, not from the card's own flag.
Replaces:
- the card's own sheet: `PoiCardSheetView` stops, drag and surface, plus its own glass in PoiCard.uss (migrated into TsSheet, then deleted);
- the Escape and NavBackRule → Takeover.GoBack chain (deleted);
- the hand-built ScrollView, offsets and scroll restored over two ticks (deleted);
- the glides `Every(16)` and ScrollTo (→ TsScroll.GlideTo);
- the card's ReduceMotion flag in 14 files and MediaGalleryPage (deleted; UiMotion.Of).
Out:
- the card's look as decided in U-CL-CARD-2: head = TsTopBar, the 4 looks;
- the card's heights per stop as the visitor sees them today: the same px, within 2;
- the blocks' content and look: that is U-CL-CARD-3;
- the card in the world: that is U-CL-CARD-WORLD.
Look: no new look. Before/after prints must match. Reference: `TestEvidence/rounds/U-CL-CARD-2/card.jpg` (git show 2008d0513 if deleted).

## Pack
- Decisions in force:
  - U-CL-CARD-2 (2008d0513): the head is TsTopBar; the sheet drags from the head's empty spaces.
  - _app-tab row U-CL-CARD-SHEET (27 Dec): the card leaves its own SheetMotion and becomes a TsSheet; the client gives only content.
  - Page-state rule (U-KIT-PAGE): a page's state on return comes from PathPage Capture/Restore, never page code.
  - Back rule: ‹ closes inner things first (PathPage.BackInsideHere).
  - Reduce Motion has one source, UiMotion (U-KIT-MOTION-1).
- Audit rows (all of them, `proj_guides/domains/app-tab/kit_use_audit.md`): C1, C2, C3, C4, C5, M1. Also move these baseline lines here:
  - CardShowMark (its owner U-KIT-HELPERS-3 is closed);
  - every `U-CL-CARD-1` tag (no such round in the order). Clear them or re-label them with a reason.
- Owners: TsSheet (`Components/Surfaces/TsSheet.cs`, SheetStopRule, DockHeightRule); PathPage and the router (`Ui/Path/*`); TsScroll; UiMotion. Editor: card stop rows if any exist; no new rows. Data: CardConfigData's reduce-motion field. Plan whether to delete it, or to read it only as a wall default into UiMotion.
- Restrictions:
  - If TsSheet lacks something the card needs (for example, a card-only stop), add it to TsSheet as a kit option, never in the card.
  - The dock must stay green: TsSheetDockTests and the dock prints.
  - kit_lint §24 stays green.
  - Each file you touch is cleaned whole, or gets a `Baseline: kept` line naming its round.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | The card at Peek, Half, Full and in the ‹ state, 4 looks, before \| after: identical | img: TestEvidence/rounds/U-CL-CARD-SHEET/card_sheet.jpg | same | open |
| 2 | code | The card has no stops, drag or surface code of its own: it is a TsSheet. The audit rows C1 and C5 are cleared from kit_lint.baseline | run: python tools/kit_lint.py | 0 problems; baseline lines removed | open |
| 3 | code | Drag, spring and stops behave as before. Fling to Full, drag to dismiss, and tap-head toggle all work | test: PoiCardSheetDragSceneTests | green | open |
| 4 | navigation | ‹ and Escape go through the router: inner things close first, then the card. Leaving and coming back restores scroll and stop through PathPage | test: PoiCardNavSceneTests | green | open |
| 5 | settings | Reduce Motion from UiMotion reaches every card motion. No card ReduceMotion flag is left (grep 0) | test: ElementMotionRuleTests (+ a new CardMotionGate case) | green | open |
| 6 | data | The card's reduce-motion field is removed or mapped to the wall default (the plan decides). Old wall JSON still loads | test: CardContextBuilderTests (+ an old-JSON case) | green | open |
| 7 | editor | Any Editor row that set the card's reduce motion is gone, or points to the one Motion row | test: EditorIndexTests | green | open |
| 8 | code | The dock is not changed by the TsSheet changes | test: TsSheetDockTests | green | open |

## Plan (worker, 27 Dez; waits for the go)

### Size: bigger than M → split (as the round file allows)
- C1 alone is a shared kit part change: TsSheet gets a third form (stops + drag + spring, client-given stops). By `__AI_worker` §2 that is **L** (options below, the developer sees them).
- C2 needs `AppShell/Runtime/Router/AppScreensHost.cs` (`CardInnerBack`); C4 needs `PoiEditor/Editor/DetailCard/POIEditorToolWindow.DetailCard.cs`, `EditorIndex.json`, `PoiEditor/Tests` and 16 card/Media files. None are in Paths, and neither changes the sheet.
- **Recommendation:** this round = **C1 + C3 + C5** (the sheet and its scroll), size L. **U-CL-CARD-MOTION** (M, right after) = **C2 + C4 + C6 + M1** (Back through the router, the card's ReduceMotion flag → UiMotion.Of, the pager's settle timer, Media's flag), with acceptance rows 5, 6, 7 and the ‹/Escape half of row 4.

### Options for C1 (the card becomes a TsSheet)
| | What | + | − |
|---|---|---|---|
| **A (rec.)** | TsSheet gets a **stops form**: `new TsSheet(TsSheet.Form.Stops)` runs its own SheetMotion on fixed Peek/Half/Full. New kit options: `PeekFrom` (Func<float>: the client's head foot), `HalfRatio`, `TopGap`, `OneStop` (Half = Full, the side box), `GrabZone` (drag areas the client names, `TakeFrom` set by the kit), `Paper` (the body wears `--ts-glass-sheet`; off = clear, for a page over the wall). It also gets the `Side` shape. The card keeps its content and its box rule (CardBoxRule: which box, the hero), and puts its parts into `sheet.Body`. `PoiCardSheetView` keeps its public face (`Root` = sheet.Surface with class `poi-card`, `Layer` = the sheet, `Stop`, `Stops`, `Motion`, `Drag`, `Stack.Scroll`). The 58 test files that read it don't change. | one sheet engine for card and dock; tests stable; smallest diff | TsSheet grows 6 options; PoiCardSheetView stays a big content binder (its hero/foot-piece placement is content, not sheet) |
| B | The card becomes a TsSheet **dock** (free height) with magnet stops | no new form | changes how the card behaves (free height ≠ 3 stops); row 3 and the "same px" rule break |
| C | A new kit L5 `TsReadingSheet` that composes TsSheet + TsTopBar + TsScroll, the card a client of it | the cleanest page = skeleton + data | a new skeleton now overlaps U-CL-CARD-3 (blocks); a much larger round |

### Per part (owner per dimension)
- **Sheet (C1)**. Print: `TestEvidence/rounds/U-CL-CARD-2/card.jpg`. Design: kit `TsSheet` stops form, `Surfaces.uss` (`.ts-sheet--stops`, `--paper`, `--side` already there); tokens already global: `--ts-radius-l`, `--ts-line`, `--ts-glass-sheet`, `--ts-duration`. Code: `Services/Runtime/Ui/Components/Surfaces/TsSheet.cs` (exists, extend); `SheetMotion`/`SheetStopRule.Compute` (exist, reused as they are); card `Sheet/Screen/PoiCardSheetView.cs` (Motion, RecomputeStops' stop math, drag wiring, `Hide`/`SetStopState` go to the kit; it keeps the box, hero and pieces). Editor: n/a (4.1 Card rows Open At, Half Height Max, Full Height read as before, no new row). Data: `card.json > container.{open_stop, half_max_ratio, full_height}` unchanged. Settings: n/a. Navigation: CardPath's PathPage unchanged (Root stays the page root).
- **Scroll (C3)**. Code: `BlockStackView.cs:247` and `BlockFullView.cs:27` `new ScrollView` → `new TsScroll()` (exists: `Components/Page/TsScroll.cs`); `PoiCardHost.Rebind` two-tick restore → `CardPath`'s `ScrollPart` Save/Load (exists: `PathPage.cs` ScrollPart, which holds for up to 4 layout passes); `CardPath.Restore`'s `ExecuteLater(120)` → run on the sheet's `Shown` for that place (a new event on PoiCardSheetView, no timer). Hand offsets (`KeepReadingPlace`, `ShowHeaderAtPeek`, `BlockFullView` reset) → a new kit call `TsScroll.Place(scroll, y)`: instant, cancels a glide; none found: `ctx --find "scroll restore glide"`, grep `scrollOffset =` in Services/Runtime/Ui shows only TsScroll and PathPage.
- **Glides (C5)**. `NavController.Jump/Step` (`Every(0)` + NavScrollRule.Glide) → `TsScroll.GlideTo(scroll, () => Landing(slot), done, seconds)`. This needs a new optional `seconds` on GlideTo, because the nav jump's time depends on distance (NavScrollRule) and the target moves while the sheet rises (GlideTo already re-reads the target every frame). `CardChromeView.KeepTheEnd` `Every(16)` → GlideTo with the area's seconds. `DialogueBlockView:164` ScrollTo → `TsScroll.GlideTo(target)`. **CardShowMark is not touched** (see Baseline).

### Steps (build order after the go; each: compile.py + kit_lint/token_lint/theme_values)
1. Base prints and numbers before any change: `CardTopFormatsSceneTests.Prints_CardHead` (Peek/Half/Full/‹, 4 looks) → `TestEvidence/rounds/U-CL-CARD-SHEET/before/`; stop heights per box (bottom/column/side) → `before/stops.txt`.
2. Kit: TsSheet stops form + options + `Surfaces.uss` rules (the card's surface values moved in as tokens it already uses); `TsScroll.Place` + `GlideTo(seconds)`; a demo on the Sheet page (`ComponentGallerySheet.cs`); `kit_catalog.py` → kit.md. New EditMode cases in `TsSheetStopsTests` (stops from PeekFrom/HalfRatio/TopGap/OneStop, release snaps, dismiss).
3. Card: PoiCardSheetView on TsSheet (Layer/Root/Motion are the sheet's); delete the card's own drag wiring, `.poi-card` surface/transition/`--dragging`/`--side` shape rules and the three `--ts-glass-sheet` lines in PoiCard.uss (→ `Paper`).
4. Scroll + glides (C3, C5) as above.
5. After prints with the same fixture → `card_sheet.jpg` (before | after, 4 looks × Peek/Half/Full/‹) + stop heights vs `before/stops.txt` (within 2 px). Self-review, then «ready for review» → reviewer → final selection.

### Baseline
- Clear: §22 `PoiCardSheetView new SheetMotion(`; §7 + §8 `PoiCard.uss --ts-glass-sheet`; §8 PoiCard.uss surface lines the move takes (border-top-color line, radius); §13 scrollOffset/ScrollTo lines of BlockStackView, BlockFullView, PoiCardSheetView, PoiCardHost, NavController, CardChromeView, DialogueBlockView; §11 `new ScrollView(` of BlockStackView and BlockFullView.
- Re-label (no such round `U-CL-CARD-1`): §10 back-key lines (PoiCardHost, PoiCardSheetView, TakeoverView) and every §12 ReduceMotion line, MediaGalleryPage's included → `U-CL-CARD-MOTION`. GalleryBlockView, RelatedBlockView and DrawerTreeNavView ScrollView/scrollOffset → `U-CL-CARD-3` (blocks/nav, C27). CardShowMark `ScrollTo` + §21 `new TsShowFrame` → `U-CL-CARD-WORLD` (C13 moves it to Helpers.Show; touching it here would mean cleaning it whole = C13).
- `Baseline: kept PoiCard.uss — U-CL-CARD-3`: its remaining §8/§9 lines are the blocks' and content's look (`.card-*`, `.poi-card__*` content layout), not the sheet. `Baseline: kept PoiCardSheetView.cs, PoiCardHost.cs, NavController.cs, OpenSectionView.cs… §12 lines — U-CL-CARD-MOTION (C4)`. These files are touched now and still keep their §12 lines until that round.

### Acceptance as proposed (replaces the table above on the go)
| # | Dimension | Acceptance | Proof | Expected |
|---|---|---|---|---|
| 1 | design | Peek, Half, Full, ‹ state, 4 looks, before \| after identical; stop heights within 2 px per box | img: TestEvidence/rounds/U-CL-CARD-SHEET/card_sheet.jpg | same |
| 2 | code | No stops/drag/surface code in the card; §22, §7 and the sheet's §8/§13/§11 lines gone | run: python tools/kit_lint.py | 0 problems, lines removed |
| 3 | code | Drag, spring, stops, fling to Full, drag to dismiss, tap-head toggle | test: PoiCardSheetDragSceneTests | green |
| 4 | navigation | Leave and come back: stop and scroll restored through PathPage (no timer, no two-tick restore) | test: PoiCardNavSceneTests | green |
| 5 | code | TsSheet stops form: options, snap, dismiss; TsScroll.Place / GlideTo(seconds) | test: TsSheetStopsTests | green |
| 6 | code | The dock is unchanged | test: TsSheetDockTests | green |
| 7 | editor | n/a: no Editor row changes (4.1 rows read as before); the Reduce Motion row moves in U-CL-CARD-MOTION | n/a | |
| 8 | data | n/a: card.json container keys unchanged; reduce_motion in U-CL-CARD-MOTION | n/a | |
| 9 | settings | n/a: no visitor choice; Reduce Motion in U-CL-CARD-MOTION | n/a | |

Final selection run: PoiCardSheetDragSceneTests, PoiCardNavSceneTests, TsSheetStopsTests, TsSheetDockTests, SheetStopRuleTests, CardTopFormatsSceneTests, MotionGateGuardTests. Nothing wider.

### Paths to add (needed by plan A)
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs` (Place, GlideTo seconds); `TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGallerySheet.cs` (the demo of the new form); `TileStories/Assets/Framework/TestKit/PlayMode/CardTestInput.cs` (only if the drag areas move; the plan keeps them, so likely untouched).

### Questions (my recommendation is taken unless you say otherwise)
1. Split C2 + C4 (+ C6, M1) into U-CL-CARD-MOTION? **Rec.: yes**, with the Paths above.
2. Option A, B or C for C1? **Rec.: A.**
3. Spring time: the card springs over `--ts-duration` (0.22 s), the kit sheet over `--ts-duration-slow` (0.36 s). **Rec.: the stops form uses the card's 0.22 s** (behaviour unchanged, as Out asks). A later look round can make one sheet spring.
4. The card surface keeps `--ts-radius-l` and no padding, while the kit sheet has `radius-xl` and padding. **Rec.: the stops form carries the card's shape** (no new look, as Out asks). The question of one sheet shape goes to the next look sheet.
5. `.poi-card__*` content selectors (header, stack, footer, hero-piece): keep the names (≈50 test files query them). **Rec.: keep**; they leave with U-CL-CARD-3.

### Read (nodes)
L0, L1 Card, L1 Media, kit card + «Regras de todos os ecrãs» (context.md); L2 Surfaces, Path, Media/Page; code: TsSheet, SheetMotion, SheetDrag, SheetStopRule, DockHeightRule, PathPage, TsScroll, AppScreensHost (InnerBack), PoiCardSheetView, PoiCardHost (Rebind, Update), CardPath, CardFlowHeader, CardSheetOptions, CardBoxRule, BlockStackView (scroll), NavController (jump), CardChromeView (glide), PoiCard.uss, Surfaces.uss; kit_lint.baseline; kit_use_audit §Card. Owners missing from the pack: TsScroll.cs and AppScreensHost.cs (outside Paths), ComponentGallerySheet.cs (the demo).

## Go (Architect, 27 Dez)
1. Split: yes. This round is C1 + C3 + C5. C2 + C4 + C6 + M1 go to U-CL-CARD-MOTION, which comes right after. Rows 5-7 and the ‹/Escape half of row 4 move there, so they are n/a here with that reason.
2. Plan A: TsSheet gets a stops form. Its options are PeekFrom, HalfRatio, TopGap, OneStop, GrabZone and Paper. Each one has a line in the ComponentGallery demo.
3. Spring time: the card keeps 0.22 s through a stops-form token (`--ts-duration`), not a literal. Write in kit.md that the dock keeps `--ts-duration-slow` and why.
4. Shape: the stops form keeps the card's radius-l and no padding, as kit options read from tokens. The before/after prints must match.
5. The `.poi-card__*` content class names stay.
6. Baselines: as your plan lists them.
7. Build starts only when I send «build»: after U-HEALTH and U-KIT-DOCK-ROOM close.
