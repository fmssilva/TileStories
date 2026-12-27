# U-CL-CARD-SHEET · card (client) · the card is a kit TsSheet; Back, scroll and motion through the kit
Size: M (if the plan finds it is bigger than M: C2 and C4 split out into U-CL-CARD-MOTION, and the plan says so)
Stage: plan
Base: a067c8f64 (build after U-HEALTH and U-KIT-DOCK-ROOM close)
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/Media/Runtime/Page/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/*; TileStories/Assets/Framework/Services/Runtime/Ui/Path/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Tests/*; tools/kit_lint.baseline; TestEvidence/rounds/U-CL-CARD-SHEET/*; proj_guides/domains/app-tab/_app-tab.md; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/kit_use_audit.md; proj_guides/BOARD.md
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
