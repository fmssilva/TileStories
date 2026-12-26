# U-MD10 · media · the item page in the world: the Media item page opens on the wall through the item skeleton (PagePlace.World) and the world container, one call, no world code in Media
Size: L
Stage: build
Base: bf44a26d7
Paths: TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/Wall/*; TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Framework/Guide/Tests/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/media/*; proj_guides/domains/world-container/*; proj_guides/domains/app-tab/*; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; tools/kit_lint.baseline; tools/token_lint.baseline; tools/kit_lint.py; tools/tests/*; TestEvidence/rounds/U-MD10/*; TileStories/Assets/Apps/LivingRoom/Data/places/*; TileStories/Assets/Apps/LivingRoom/Data/media/*; proj_guides/domains/settings/keys.md
Model: Opus, medium

Goal: with «Wall» chosen (`media.place`), the visitor opens a Media item and it opens in the world: the item laid at its place (snapped kinds) or floating (others) by the world container, the item page's panel and commands beside it, full view and See through as states of the same page; a Guide link to a picture with a Media sheet opens that item page on the screen or on the wall by the same choice.
Replaces: any world code left in Media (`MediaItemPage`, `MediaItemPanel`, `CardPreviewStage` §14 lines → 0); `media.place` read in one place
Out: the screen item page (U-KIT-ITEM) stays as is; the printer (dock → wall) is U-MD11; 3D in the world is U-MD-3D-WORLD; the skin values are U-WC2-7/7b tokens.
Look: `domains/media/_media.md` §14–17 (with the 22 Dez note: §14–17 are done by the world container); `domains/world-container/_world-container.md` §19b (the Media row), §20–§20i (newest decisions win, e.g. the lost-wall behaviour of §20d over §17's older text); `TestEvidence/rounds/U-MD-C-AUDIT/gaps.md` M1–M8

## Pack
- Decisions in force: §19b Media row (the call: the item skeleton in `PagePlace.World` → `group.Lay(item, PlacingAids.Visit(), origin)`; Visit = all aids, Follow, full Handle, snap at 10 %); `media.place` chooses screen or wall (user choice kept, 22 Dez); the Guide link to a picture with a Media sheet opens the item page (screen or wall by `media.place`); one page for every item kind in the world; panel and piece adjust separately in the world (the screen split rule does not apply); full and See through are states, not pages; ‹ leaves a state first, then the page; wall marks inert while a piece is handled or full is on.
- Mockups: media §14–17 prints (md-26, md-31 and the §14 world page cells); world-container §20 sheets.
- Owners: `TsItemPage` (+ `PagePlace`), `IWorldStage`, `WorldLayer`, `PlaceGroup`, `PlacingAids`; Media as a thin client; Editor 1.2.6 Item page / 1.2.8 World container.
- Restrictions: kit and skeleton first; Media passes data only; guards (`WorldOwnerGuardTests`, kit_lint §14/§22) stay green and the Media line in their allowances goes to 0.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | the Media item page in the world, 4 looks: photo snapped, video floating, panel beside, full on the wall, See through; beside the §14–17 mockup cells | img: TestEvidence/rounds/U-MD10/world_item.jpg | matches the mockups' language; nothing covers the piece | open: older than the code: TestEvidence/rounds/U-MD10/world_item.jpg |
| 2 | code | the item skeleton opens in `PagePlace.World` through the world container with one call; Media has no world code | test: MediaWorldPageSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-MD10 |
| 3 | code | guards: Media's allowance lines are 0; a planted world line in Media goes red | test: WorldOwnerGuardTests | green, planted red | open: no results newer than the code in TestEvidence/rounds/U-MD10 |
| 4 | code | Guide link → the item page on the screen or on the wall by `media.place` (both cases) | test: MediaWorldPageSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-MD10 |
| 5 | editor | 1.2.6 / 1.2.8 rows for the world page (▶ demo) in step with EditorIndex + EDITOR_INDEX.md | run: python tools/kit_lint.py | green | done |
| 6 | data | n/a unless the plan finds a key; `media.place` is an existing settings key | n/a: no new data | — | done |
| 7 | settings | `media.place` Screen/Wall picks the place; Reduced motion: the flight to the wall is instant | test: MediaWorldPageSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-MD10 |
| 8 | navigation | the world item page is one path entry; full, See through, handling are states; ‹ leaves the state, then the page, and the world is put back (marks live) | test: MediaWorldPageSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-MD10 |

## Go
Plan A accepted (TestEvidence/rounds/U-MD10/plan.md). Q1 yes, LayItem removed. Q2 picture, then-now, animation, video this round; 3D → U-MD-3D-WORLD; 360 and audio stay on screen until a mockup. Q3 ✕ on the page's own piece = back to the screen, the choice unchanged. Q4 gallery → U-MD11. Q5 both paths added. Q6 full on the wall = the piece fades, full on the screen over the world's ground (MD-321). The two container fixes (‹ skips pieces pinned by an open page; See through fades the same item's laid piece) are in scope. Conflicts resolved as you named them (newer wins). Open the §20 HTML sheets beside your prints before the reviewer.

## Baseline
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss — 57 off-prefix theme names, renamed with the theme migration in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemPage.cs — --ts-media-stage-tallest is a theme name, renamed in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs — --ts-topbar-fade-tail is a theme name, renamed in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Wall/Dev/SkinDemo.cs — --ts-comet-glow-* are theme names, renamed in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Wall/Runtime/Panel/World/WorldPiece.cs — --ts-touch-target, renamed with its 5 readers in U-KIT-TOUCH-TOKEN
