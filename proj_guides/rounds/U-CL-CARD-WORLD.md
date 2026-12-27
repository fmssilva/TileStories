# U-CL-CARD-WORLD · card (client) · the card on the wall through the world container; card world bits through the kit
Size: L
Stage: plan
Base: 7ae1359b9
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/Wall/Runtime/Panel/World/*; TileStories/Assets/Framework/Wall/Runtime/OnTap/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/TestKit/*; tools/kit_lint.baseline; TestEvidence/rounds/U-CL-CARD-WORLD/*; proj_guides/domains/world-container/_world-container.md; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/kit_use_audit.md; proj_guides/BOARD.md
Model: Opus, medium

Goal: The card on the wall (tablet) is one container call. It works like the On tap: `WorldLayer.Of(session).Place(id).Open(PanelAsk)` → `IWorldPanel`, with the card as the panel's UI document. The container draws the line, the entrance and exit, the seat and the edge guide. «Wall» in the card swaps the content in the same container as the On tap (D8: one panel per place). The card's world bits go through the kit:
- the show frame and breath → `Helpers.Show(Highlight)`;
- the viewer-follow tick → `WorldLayer.Standing`;
- the AR chip and neighbour buttons → kit buttons.
Replaces:
- CardOnWallView's own world panel making (deleted; `WorldOwnerGuardTests.Allowed` for it → 0, so the Allowed list is empty);
- CardShowMark's own frame, bar breath `Every(16)`, zoom ease and drag (→ Helpers.Show(Highlight); audit C13);
- PlacedModelChipView, ShowOnWallBlockView and WallLocatorBlockView: own chip and neighbour buttons and the follow tick (audit C33).
Out:
- the card's look and stops (U-CL-CARD-SHEET);
- Back and motion (U-CL-CARD-MOTION);
- the blocks' look (U-CL-CARD-3);
- 3D/360 preview drag (audit C10: waits for U-KIT-GESTURE).
Look: the world container's decided look. Reference: `proj_guides/domains/world-container/_world-container.md` §19b row «Cartão na parede (tablet)» and §10 D5, D8; the On tap's Unity prints from U-CL-WALL-WORLD; the card-on-wall Lab mockups listed in the world-container doc (`wp1/tab__playful*`, `sw0-2__*`, `u_ot1/wc_look_*`).

## Pack
- Decisions in force:
  - D5: guiding at the edge on the tablet too, with the same piece B (a small panel with photo + name).
  - D8: one panel per place. «Wall» in the card swaps the content in the same container: same anchor, side and line.
  - §19b: each client is one call plus data. It never places, snaps, flies or guides.
  - Festa (U-KIT-HELPERS-3) and show highlight come only from Helpers.
- Audit rows: C13 and C33 (`proj_guides/domains/app-tab/kit_use_audit.md`). Also the baseline lines U-CL-CARD-SHEET re-labelled to this round (CardShowMark's ScrollTo and §21).
- Owners:
  - WorldLayer / Place / `Open(PanelAsk)` / `IWorldPanel` (the door the On tap uses);
  - WallPanelView: seat; HoldsSeat from U-ONTAP-SEAT;
  - Helpers.Show and Celebrate;
  - WorldLayer.Standing;
  - kit buttons and chips;
  - card data `card.json › card_settings.on_the_wall` (keep its shape);
  - Editor 4.9 «In the world + Its line» (keep the rows).
- Restrictions:
  - If the container lacks something the card needs, it goes into the container and its demo first, never into the card.
  - `WorldOwnerGuardTests.Allowed` must end empty.
  - Each file you touch is cleaned whole, or gets a `Baseline: kept` line naming its round.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | The card on the wall opens through `Place(id).Open(PanelAsk)`. CardOnWallView has no world panel code, and `WorldOwnerGuardTests.Allowed` is empty | test: WorldOwnerGuardTests | green, Allowed = {} | open |
| 2 | code | D8: with the On tap open, «Wall» in the card swaps the content in the same container: same anchor, side and line, never two panels at one place | test: CardFlowSceneTests (+ a D8 swap case) | green | open |
| 3 | code | The show frame comes from Helpers.Show(Highlight); CardShowMark has no own frame, breath, ease or drag (kit_lint §21 and ScrollTo lines cleared) | run: python tools/kit_lint.py | 0 problems; lines removed | open |
| 4 | code | The follow tick goes through WorldLayer.Standing, and the chip and neighbour buttons are kit parts (C33 lines cleared) | test: PoiCardSceneTests | green | open |
| 5 | design | The card on the wall (tablet): open, swap from On tap, edge guide, show highlight, in 4 looks, beside the decided mockups | img: TestEvidence/rounds/U-CL-CARD-WORLD/card_world.jpg | matches the container look | open |
| 6 | editor | The 4.9 rows still drive the card on the wall, with no row dead | test: EditorIndexTests | green | open |
| 7 | data | `card_settings.on_the_wall` keeps its shape, and an old wall loads | test: CardContextBuilderTests | green | open |
| 8 | settings | n/a: no visitor choice changes (media.place stays the visitor's screen/wall choice) | n/a: unchanged | | open |
| 9 | navigation | ‹ from the card on the wall goes through the app path (U-CL-CARD-MOTION) and closes the panel, as on screen | test: AppPathSceneTests | green | open |
