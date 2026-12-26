# U-CL-WALL-WORLD · ontap · the On tap panel in the world: the On tap panel opens on its place through the world container (`WorldLayer.Place(id).Open(content)`), one call, no world code in the On tap host
Size: M
Stage: build
Base: 783fe41bb
Paths: TileStories/Assets/Framework/Wall/*; TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/ontap/*; proj_guides/domains/world-container/*; proj_guides/domains/app-tab/*; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; tools/kit_lint.baseline; tools/token_lint.baseline; tools/kit_lint.py; tools/tests/*; TestEvidence/rounds/U-CL-WALL-WORLD/*
Model: Opus, medium

Goal: the On tap panel is world content like any other: `OnTapHost` asks the container (`WorldLayer.Place(id).Open(OnTapView as UiDocumentContent)`), one panel per place (D8); the container gives it its depth (`WorldStackRule`), the panel gestures (§3, no `Handle`), the edge guide at 2 m / 4 m, the lost-wall and Away behaviour and the ‹ order; `OnTapHost` loses its allowance line (`Allowed` 1 → 0). Carried from U-WC2-6b: a tap on the piece closes the See through ruler; the chevron when the place is off screen.
Replaces: `OnTapHost` world code (allowance line 1 → 0); any own depth, fade or follow code in the On tap view.
Out: the card on the wall (U-CL-CARD-WORLD); the Guide/Azu (U-CL-GUIDE-WORLD); On tap look values (kit tokens, its own skin rounds).
Look: `domains/world-container/_world-container.md` §19b On tap row, §3 panel gestures, §20–§20i (newest wins), §19c; `domains/ontap/*` (newest decisions); the On tap mockup prints named there.

## Pack
- Decisions in force: §19b On tap row (one call, D8 one panel per place, panel gestures, edge guide 2 m / 4 m); the ‹ leaves a state then the page; the wall is inert while a piece is held; markers stay on Away; the lost-wall question (§20d).
- Owners: `IWorldStage`/`WorldLayer`, `PlaceGroup`, `WorldStackRule`, `Helpers.Show` (edge guide); `OnTapHost`/`OnTapView` a thin client; Editor 1.2.8.
- Restrictions: kit and container first; WorldOwnerGuardTests and kit_lint §14/§22 stay green and the On tap allowance goes to 0; anything missing goes into the container and its demo first.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | On tap panel on its place, 4 looks: open, edge guide when off screen, beside a laid piece (depth), Away; beside the On tap mockups | img: TestEvidence/rounds/U-CL-WALL-WORLD/ontap_world.jpg | matches the mockups' language; nothing covers the panel wrongly | open: missing TestEvidence/rounds/U-CL-WALL-WORLD/ontap_world.jpg |
| 2 | code | `OnTapHost` opens through the container with one call; no own world code | test: OnTapWorldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-CL-WALL-WORLD |
| 3 | code | guards: On tap allowance 0; a planted world line goes red | test: WorldOwnerGuardTests | green, planted red | open: no results newer than the code in TestEvidence/rounds/U-CL-WALL-WORLD |
| 4 | code | carried: tap on the piece closes the See through ruler; chevron when the place is off screen | test: OnTapWorldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-CL-WALL-WORLD |
| 5 | editor | 1.2.8 row for the On tap in the world (▶ demo) in step with EditorIndex + EDITOR_INDEX.md | run: python tools/kit_lint.py | green | done |
| 6 | data | n/a unless the plan finds a key | n/a: no new data | — | done |
| 7 | settings | Reduced motion: the panel appears without its motion; the edge guide (chevron + glow) follows `wall.pointers` | test: OnTapWorldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-CL-WALL-WORLD |
| 8 | navigation | the open On tap is a state of the wall page; ‹ closes it first; a second place closes the first (D8) | test: OnTapWorldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-CL-WALL-WORLD |

## Go
Plan A: `WorldLayer.Of(session).Place(id).Open(PanelAsk)` → `IWorldPanel`; everything in the world moves into the container (lift, rest wave, parallax, line draw-in, entrance/leave, destroy, marker selection, Wall Life share); the place enters `PlaceState.OnTap`; `PanelLiftRule` with parity test vs `OnTapDepthRule`. Q1: leave `OnTapView`'s skin lines to U-CL-WALL (I add it to the BOARD). Q2 yes: wall lost with only On tap open → it freezes, no question. Q3 yes (row 7 changed to `wall.pointers`). Q4 yes. Q5: write the §0 decisions table as the domain doc `proj_guides/domains/ontap/_ontap.md` (newest decision per line, sources named); `_todo.md` keeps only open items. Reviewer before the final run.
