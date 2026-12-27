# U-CL-CARD-MOTION · card (client) · ‹ through the app path; Reduce Motion only from UiMotion
Size: M
Stage: plan
Base: fc5187b1c (build after U-CL-CARD-SHEET closes)
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/Media/Runtime/Page/*; TileStories/Assets/Framework/AppShell/Runtime/Router/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/Services/Runtime/Ui/Path/*; TileStories/Assets/Framework/Services/Runtime/Ui/Motion/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/PoiEditor/*; tools/kit_lint.baseline; TestEvidence/rounds/U-CL-CARD-MOTION/*; proj_guides/domains/app-tab/_app-tab.md; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/kit_use_audit.md; proj_guides/BOARD.md
Model: Opus, medium

Goal: The card's ‹ and Escape go through the app's path. `PathPage.BackInsideHere` closes the card's inner things first, then the card. There is no card-only Back chain left. Every card motion asks `UiMotion.Of` whether to move, the same as every other page, so the visitor's single Reduce Motion choice reaches the card. The card's page turns use the kit's paged glide.
Replaces:
- `CardInnerBack` in AppScreensHost, the card's Escape read, and the NavBackRule → Takeover.GoBack chain (deleted).
- The card's own ReduceMotion flag in 14 files and in MediaGalleryPage, fed by the wall data (deleted; UiMotion.Of).
- CardPagerView's own page-turn settle timer and inset poll (→ the TsScroll paged glide; kit option if missing).
- The PoiEditor Detail Card «reduce motion» row and its EditorIndex entry: deleted, or turned into a link to the one Motion row. The plan decides which.
- The wall data's card reduce-motion field: removed, or read once as a wall default into UiMotion. The plan decides which. Old JSON must still load.
Out:
- the card's look;
- the TsSheet stops form from U-CL-CARD-SHEET;
- the motion levels Full, Calm and Reduced, as UiMotion defines them;
- every Back result the visitor sees today (same page after each ‹; only the owner changes).

## Pack
- Decisions in force:
  - Reduce Motion has one source, UiMotion (U-KIT-MOTION-1). The Card's switch moved to the wall's motion level (decided 22 Dec), and visitors change it in Settings.
  - Back: ‹ closes inner things first (PathPage.BackInsideHere).
  - The router owns the path; pages never read Escape.
- Audit rows: C2, C4, C6 and M1 in `proj_guides/domains/app-tab/kit_use_audit.md`. Also take over the §10 and §12 baseline lines that U-CL-CARD-SHEET re-labelled to this round.
- Owners: the router (`AppShell/Runtime/Router/AppScreensHost.cs`) and PathPage (`Services/Runtime/Ui/Path`); UiMotion; TsScroll; the PoiEditor Detail Card rows; CardConfigData.
- Restrictions:
  - The kit's Back and motion rules stay one owner each. A card need the kit lacks goes in as a kit option first.
  - Each file you touch is cleaned whole, or gets a `Baseline: kept` line naming its round.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | navigation | Back from each inner card state (a section open, full view, takeover, menu) gives the same page as today, through the router; no card Escape reader is left (grep 0) | test: PoiCardNavSceneTests | green | open |
| 2 | settings | With Reduce Motion set in Settings (UiMotion Reduced), the card's motions (sheet spring, element motion, pager turn, header) are instant; with Full, they animate. The card has no ReduceMotion flag left (grep 0) | test: ElementMotionRuleTests (+ a card case through UiMotion) | green | open |
| 3 | code | The pager turns through the kit's paged glide, with no own settle timer or inset poll | test: PoiCardPagesSceneTests | green | open |
| 4 | data | The card's reduce-motion field is removed or mapped (the plan decides); an old wall JSON with the field still loads | test: CardContextBuilderTests (+ an old-JSON case) | green | open |
| 5 | editor | The Detail Card reduce-motion row is gone or links to the Motion row; EditorIndex.json agrees | test: EditorIndexTests | green | open |
| 6 | design | Back and motion prints: the card after each ‹, and Full vs Reduced mid-motion, in 2 looks | img: TestEvidence/rounds/U-CL-CARD-MOTION/motion.jpg | same pages; Reduced still | open |
| 7 | code | kit_lint §10 and §12 lines for the card and MediaGalleryPage cleared | run: python tools/kit_lint.py | 0 problems; lines removed | open |
