# U-CL-WALL · ontap · the On tap skin through the kit (no look lines left in the client)
Size: M
Stage: plan
Base: 8c4bc49fa
Paths: TileStories/Assets/Framework/Wall/Runtime/OnTap/*; TileStories/Assets/Framework/Wall/Runtime/Rules/*; TileStories/Assets/Framework/Wall/Runtime/Panel/*; TileStories/Assets/Framework/Wall/Runtime/FlatWall/*; TileStories/Assets/Framework/Wall/Runtime/Markers/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; proj_guides/domains/ontap/*; proj_guides/domains/app-tab/*; proj_guides/domains/world-container/*; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; tools/kit_lint.baseline; tools/token_lint.baseline; tools/tests/*; TestEvidence/rounds/U-CL-WALL/*
Model: Opus, medium

Goal: the On tap panel on the wall is drawn only by kit parts and tokens. `OnTapView` keeps the place's content and calls the kit; its 8 kit_lint baseline lines (raw colours, look tokens read in the client, own ClickEvent) go to zero. The open look defects of the On tap are fixed at their kit owner.
Replaces: the look lines in `OnTapView.cs` / `OnTap.uss` (moved into the kit's balloon/panel part or its tokens; the client's copies deleted); `OnTapView`'s own ClickEvent (→ `TsTap.Hook`); `OnTapDepthRule` (deleted with its tests if the container does not want refit/lean; otherwise `PanelLiftRule` gains them with parity; say which in the plan).
Out: the On tap behaviour and the world container's rules (edge guide, lift, lost/away, ‹), all decided in `_ontap.md`.
Look: `domains/ontap/_ontap.md` (OT-01..134 as built, Look row); `domains/ontap/_todo.md`; state: pronto.

## Pack
- Decisions in force: `_ontap.md` whole (one line per topic, newest); `_todo.md` «Decidido 26 Dez»: no free spot on the edge → the panel takes the small form (burst); `OnTapDepthRule` out if the container does not want refit/lean — decide here.
- Defects to fix at the kit owner:
  1. Playful: the eyebrow wraps to 3 lines and the title sits on the gold band (playful dark, unreadable).
  2. On tap: the search's foot shadow (Premium light) — check if still there; say.
  3. On the wall photo, a place label at the bottom right prints mirrored (seen in U-WALL-FLATCAM's flatcam.jpg) — marker label owner.
  4. The small panel (burst at 4 m) print in the 4 looks is missing from the walk.
- Owners: `Wall/Runtime/OnTap/World/OnTapView.cs`, `OnTap.uss`, `OnTapHost.cs`; the kit's panel/balloon part and tokens (find the largest kit part that fits; a missing look goes into the kit first, with its App-tab demo); `PanelLiftRule`; the marker label owner.
- Restrictions: kit first, tokens only; the client draws nothing itself. No new look values without a kit token and an App-tab demo row.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | the On tap prints match the as-built look in the 4 looks: open, edge squeezed, small panel at 4 m, beside a piece, Away; playful title readable, eyebrow ≤ 2 lines; no mirrored label on the wall photo | img: TestEvidence/rounds/U-CL-WALL/ontap.jpg | 4 looks × 5 states | open |
| 2 | code | `OnTapView` holds no look line: kit_lint baseline lines for OnTapView = 0; no raw colour, no look token read, no own ClickEvent | run: python tools/kit_lint.py | 0 OnTapView lines | open |
| 3 | code | the On tap behaviour tests still pass (one call, edge guide, burst, ‹, lost/away) | test: OnTapWorldSceneTests | green | open |
| 4 | code | `OnTapDepthRule`: deleted with its tests, or its refit/lean live in `PanelLiftRule` with parity tests — one owner of the panel's depth | test: PanelLiftRuleTests | green | open |
| 5 | editor | any kit part or token added has its App-tab row with ▶ demo; the 1.2.8 On tap demo still opens | run: python tools/round_check.py U-CL-WALL --compile | rows present | open |
| 6 | data | n/a: no data change | n/a: no data file or key changes | n/a | open |
| 7 | settings | `wall.pointers` off still hides the chevron and glow | test: OnTapWorldSceneTests | green | open |
| 8 | navigation | ‹ still closes an open On tap first | test: OnTapWorldSceneTests | green | open |
