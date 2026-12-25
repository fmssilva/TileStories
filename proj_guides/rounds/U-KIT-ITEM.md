# U-KIT-ITEM · app-tab · the item page skeleton in the kit (full view, continuous panels, in-page lists, points), Media becomes its first client
Size: L
Stage: build
Base: c7c98dd67
Paths: TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/app-tab/*; proj_guides/domains/media/_media.md; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; tools/kit_lint.baseline; tools/token_lint.baseline; tools/kit_lint.py; tools/kit_catalog.py; tools/tests/*; TestEvidence/rounds/U-KIT-ITEM/*
Model: Opus, medium
Unity: yours for the build (free now).

Goal: the item page's behaviour lives in ONE kit skeleton (composes PathPage), never in a page: (1) full view = a state of the same page (no path entry; enter saves panel heights + scroll, exit restores; commands stay 2 s then hide, only the ⌃ stays; exit by the ‹ top-right always visible, the Full button, phone back; no drag-down exit, so zoom/pan inside the item never closes it); (2) one divider between the item block (item + commands) and the description panel, continuous drag, item always fits whole, item block min ~4 cm (token), 2 magnets on release (natural item base; < ~1 cm hides → ⌃), flick up = max / down = hide, Reduced = instant; (3) in-page lists that play (Animate: scroll to «Watch it come alive», play the first, open its ⌄ row; next by tap) and numbered points, both as skeleton features; (4) PagePlace.World hook: item block and panel decoupled (the world container owns the item; §16 / §19b), only the hook here, no world client code. MediaItemPage / MediaItemPanel / FullViewRule become thin clients that hand data.
Replaces: Media's own copies of these behaviours (MediaItemPage, MediaItemPanel, FullViewRule); the 3-stop panel (MD-43/71).
Out: the world client (U-MD10), the printer (U-MD11), the Animate gallery page (block D), the Card (U-CL-CARD-*).
Look: decided prints in TestEvidence/rounds/U-MD-* / media/unity md-0x (the item page), _media.md §6.

## Pack
- Decisions in force, word for word: _media.md §6 «Decidido 21 Dez … Bloco do item», «Decidido 22 Dez (esqueleto do item)», «Decidido 22 Dez (os dois painéis ajustam-se de forma contínua …)», «Decidido 22 Dez (ecrã inteiro = um estado da mesma página …) Como se sai», §12 (Animate in page, 22 Dez), §15; _app-tab.md row U-KIT-ITEM; _world-container.md §19b row «Página do item da Média no mundo» (only the PagePlace.World hook); navbar §3 (PathPage only writer; states are not path entries).
- Owners to reuse: PathPage (page state, back), the motion door, the kit scroll, TsCommandRows, the kit touch (sound/haptic), settings keys from the registry (Reduced motion), icons by function.
- Plan must cover the 6 dimensions + navigation for each feature, the guard that keeps item behaviour out of pages (planted case), the App-tab demo page for the skeleton (4 looks), and the Media migration with its proofs.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | skeleton demo + Media item page in 4 looks: rest, panel dragged, magnets, hidden ⌃, full view with commands and after 2 s, Animate playing in page, points | img: TestEvidence/rounds/U-KIT-ITEM/item.jpg | looked at vs the decided prints | done |
| 2 | code | one skeleton owns full view, divider, magnets, in-page lists, points; Media hands data only | test: ItemSkeletonSceneTests | green | done |
| 3 | code | guard: a page re-implementing full view / panel drag goes red (planted) | test: UiKitGuardTests | green | done |
| 4 | editor | App-tab node for the item skeleton (rows + ▶ demo); min height and magnets read from tokens | test: ComponentsEditorNodeTests | green | done |
| 5 | data | n/a unless the plan finds a data key; panel height and scroll per item stay session memory in the page state | test: ItemSkeletonSceneTests | restore after link and back | done |
| 6 | settings | Reduced motion → magnets instant, no slide | test: ItemSkeletonSceneTests | green | done |
| 7 | navigation | full view not in the path; ‹ / back leaves full view first, then the page; back from a link restores heights, scroll, time | test: ItemSkeletonSceneTests | green | done |

## Go
Plan A accepted (TestEvidence/rounds/U-KIT-ITEM/plan.md): TsItemPage (L5, on PageView → PathPage), TsItemPanel / TsPlayList / TsPointList (L4), ItemSplitRule + ItemFullRule, ItemPageState held per item by Media, the 3 cm tokens, PagePlace.World hook only, kit_lint §22 + mirror guard with a planted case, ComponentGalleryItemPage demo + 1.2.6 rows. Answers:
1. kit_lint.py, kit_catalog.py (and tools/tests) added to Paths.
2. MediaPage.uss: the developer's rule is «a file a round touches is cleaned whole» → move the 9 stage-piece blocks to their kit owners in this round too (no Baseline: kept for it). If one piece has no kit owner yet, say which in the report.
3. Back from a link opened in full view → back in full view, commands shown again for 2 s.
4. Panel height per item; a new item opens at rest; a hidden panel stays hidden across items.
5. 1.2.6 rows = sliders that write the tokens (option sheet), with ▶ to the demo.
6. Full-screen seconds stay a Media data row in 1.2.9 handed to the skeleton.
7. 3D parts list and tour stop panel stay Media panel sections.
Reviewer before the final run. Prints vs the decided prints (item-aspeto, md-08, md-16, md-15-full) in 4 looks.

## Baseline

Baseline: kept TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset — the theme's off-prefix names move to level names in U-THEME-RENAME (this round adds 3 --ts-cmp-item-* tokens only)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss — generated from the theme; its off-prefix names go with U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/AppShell/Tests/PlayMode/MediaGallerySceneTests.cs — test lines read the theme's off-prefix tokens (--ts-topbar-under, --ts-media-strip-tile); they follow U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs — reads the theme's off-prefix tokens (--ts-glass-sheet, --ts-panelbar-fade); they move with U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Media/Runtime/Page/Pieces/ModelPiece.cs — reads --ts-media-model-aspect / --ts-media-part-fade, renamed in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Media/Runtime/Page/Pieces/PanoramaPiece.cs — reads --ts-media-pano-aspect, renamed in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss — the kit sheet's off-prefix names are renamed in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss — the kit sheet's off-prefix names are renamed in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss — the kit sheet's off-prefix names are renamed in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss — the kit sheet's off-prefix names are renamed in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemPage.cs — reads --ts-media-stage-tallest (the stage's tallest, shared with Media), renamed in U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Edge/EdgeIndicatorView.cs — not touched by this round (U-KIT-HELPERS-5 commit after the base); its names go with U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsGlint.cs — not touched by this round (U-KIT-HELPERS-5 commit after the base); its names go with U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Effects/Celebrate/CelebrateEffect.cs — not touched by this round (U-KIT-HELPERS-5 commit after the base); its names go with U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/CommandRowsGuardTests.cs — planted test lines quote off-prefix names; they follow U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/ControlGuardTests.cs — test lines quote off-prefix names; they follow U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/GlobalSkinGuardTests.cs — planted test lines quote off-prefix names; they follow U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs — allowance reasons quote off-prefix names; they follow U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseGuardTests.cs — planted test lines quote off-prefix names; they follow U-THEME-RENAME
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/PageTopGuardTests.cs — planted test lines quote off-prefix names; they follow U-THEME-RENAME
