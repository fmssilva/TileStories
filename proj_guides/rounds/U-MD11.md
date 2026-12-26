# U-MD11 · media · the gallery in the world: with «Wall» chosen, the Media gallery prints its items from the dock onto the wall through the world container (printer), one call, no world code in Media
Size: L
Stage: build
Base: dee7542b0
Paths: TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/Wall/*; TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Framework/Guide/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; TileStories/Assets/Apps/LivingRoom/Data/media/*; proj_guides/domains/media/*; proj_guides/domains/world-container/*; proj_guides/domains/app-tab/*; proj_guides/domains/settings/keys.md; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; tools/kit_lint.baseline; tools/token_lint.baseline; tools/kit_lint.py; tools/tests/*; TestEvidence/rounds/U-MD11/*; TileStories/Assets/Framework/Card/Runtime/Show/*; TileStories/Assets/Framework/Card/Runtime/Blocks/Media/*; TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs
Model: Opus, medium

Goal: with «Wall» chosen (`media.place`), the Media gallery (and an item page's media list) prints its items from the dock onto the wall through the world container's printer (`group.Print(slots, dockTop, aids)`): what stays visible follows `WorldKeepRule` (the open item first, then laid, then by importance), the wall-of-pictures layout (8f2) and the frame A; scrolling the dock prints more; tapping a printed piece opens its item page in the world (U-MD10's door). Same fixes carried from U-MD10: video piece progress bar + caption (md-13), key labels in the full capsule (md-23), the Guide `m:` index base (`m:1` opens the gallery's item, not the place hero), and the flat-wall camera restore when a `FlatWallView` is destroyed in the same frame as a new one.
Replaces: any gallery-to-wall code left in Media; Guide `m:` index off by one.
Out: 3D in the world (U-MD-3D-WORLD); On tap / card / Guide as world clients (their own rounds); the skin values (tokens, U-WC2-7/7b); the 2 md-item roots audit (U-HEALTH).
Look: `domains/media/_media.md` §14–17 + «Feito 26 Dez (U-MD10)»; `domains/world-container/_world-container.md` §19b Media row, §16 (printer, `WorldPrintRule`), §20–§20i (newest wins; SELECT study 24 Dez: `WorldKeepRule`); md-26, md-31, md-13, md-23 prints.

## Pack
- Decisions in force: §19b Media row (printer `group.Print`); `media.place` Screen/Wall; `WorldKeepRule` order; wall of pictures with ~10 % overlap (up to 30–50 % when tight), sizes by the real size in the Editor; frame A on photos and videos, not 3D; the item page in the world is one path entry, the gallery on the wall is a state of the gallery page.
- Owners: `TsItemPage`/`PagePlace`, `IWorldStage`, `WorldLayer`, `PlaceGroup`, `WorldPrintRule`, `WorldKeepRule`, `PieceFrameView`, `TsCommandRows`; Media a thin client; Editor 1.2.6 / 1.2.8.
- Restrictions: kit and skeleton first; Media passes data only; WorldOwnerGuardTests and kit_lint §14/§22 stay green, Media allowance stays 0; any missing piece goes into the container/kit and its demo first.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | gallery printed on the wall, 4 looks: dock scroll prints more, wall of pictures with overlap, open item kept; video piece with progress + caption; full capsule key labels; beside md-26/md-31/md-13/md-23 | img: TestEvidence/rounds/U-MD11/world_gallery.jpg | matches the mockups' language; nothing clipped | open: missing TestEvidence/rounds/U-MD11/world_gallery.jpg |
| 2 | code | the gallery prints through `group.Print` with one call; Media has no world code | test: MediaWorldGallerySceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-MD11 |
| 3 | code | guards: Media allowance 0; a planted world line in Media goes red | test: WorldOwnerGuardTests | green, planted red | open: no results newer than the code in TestEvidence/rounds/U-MD11 |
| 4 | code | Guide `m:` link opens the right item (index base), screen and wall | test: ShowPathSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-MD11 |
| 5 | editor | 1.2.6 / 1.2.8 rows for the printed gallery (▶ demo) in step with EditorIndex + EDITOR_INDEX.md | run: python tools/kit_lint.py | green | done |
| 6 | data | n/a unless the plan finds a key; item importance and real size come from existing data | n/a: no new data | — | done |
| 7 | settings | `media.place` Wall prints, Screen does not; Reduced motion: printing is instant | test: MediaWorldGallerySceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-MD11 |
| 8 | navigation | gallery on the wall is a state of the gallery page; tapping a piece pushes its item page; ‹ leaves the item, then the wall state, and returns the pieces | test: MediaWorldGallerySceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-MD11 |

## Go
Plan A: `TsScrollPage` → `WorldStage.Print(WorldPrintAsk)` → `IWorldPrint` (`PagePrint`); Media one call `Skeleton.Print(slots)` + `PrintTapped`. The gallery's place reads `media.place` (the session `_last` goes). A redraw (filter change) returns or reuses earlier printed pieces, never orphans. Q1–Q8 as recommended; Q5: Card Show/* and Blocks/Media/* added to Paths, touched files cleaned whole. Q7: judge against md-02, STUDY5 B1, md-31, md-13; a layout doubt goes in your report with prints. Reviewer before the final run.
