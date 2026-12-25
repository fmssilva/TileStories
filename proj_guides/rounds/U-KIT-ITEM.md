# U-KIT-ITEM · app-tab · the item page skeleton in the kit (full view, continuous panels, in-page lists, points), Media becomes its first client
Size: L
Stage: plan
Base: 7a8f21874
Paths: TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/app-tab/*; proj_guides/domains/media/_media.md; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; tools/kit_lint.baseline; tools/token_lint.baseline; TestEvidence/rounds/U-KIT-ITEM/*
Model: Opus, medium
Unity: none during the plan stage (another round owns Unity); the build waits for my go and for Unity to be free.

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
| 1 | design | skeleton demo + Media item page in 4 looks: rest, panel dragged, magnets, hidden ⌃, full view with commands and after 2 s, Animate playing in page, points | img: TestEvidence/rounds/U-KIT-ITEM/item.jpg | looked at vs the decided prints | open |
| 2 | code | one skeleton owns full view, divider, magnets, in-page lists, points; Media hands data only | test: ItemSkeletonSceneTests | green | open |
| 3 | code | guard: a page re-implementing full view / panel drag goes red (planted) | test: UiKitGuardTests | green | open |
| 4 | editor | App-tab node for the item skeleton (rows + ▶ demo); min height and magnets read from tokens | test: ComponentsEditorNodeTests | green | open |
| 5 | data | n/a unless the plan finds a data key; panel height and scroll per item stay session memory in the page state | test: ItemSkeletonSceneTests | restore after link and back | open |
| 6 | settings | Reduced motion → magnets instant, no slide | test: ItemSkeletonSceneTests | green | open |
| 7 | navigation | full view not in the path; ‹ / back leaves full view first, then the page; back from a link restores heights, scroll, time | test: ItemSkeletonSceneTests | green | open |
