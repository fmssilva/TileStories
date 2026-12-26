# U-ITEM-BACK · app-tab (page kit) · the first ‹ tap on the item page always goes back
Size: S
Stage: build
Base: ef4d1bd69
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Runtime/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/TestKit/*; tools/kit_lint.baseline; proj_guides/domains/app-tab/*; proj_guides/domains/navbar/*; TestEvidence/rounds/U-ITEM-BACK/*
Model: Opus, medium

Goal: on the item page (screen and world, live and wall photo), the first tap on the top bar's ‹ goes back, every time. U-WALL-FLATCAM saw the first tap after opening ignored in some runs, on live too, though the tap reached `ts-topbar-back`; the app's Back (`AppScreensHost.PressBack`) always closed it. U-MD-3D-WORLD also saw a slow-frame mouse tap on ‹ pass the 0.5 s long press and open the path list.
Replaces: whatever swallows the first ‹ press (fixed in its owner: the top bar back key, `TsItemPage`, `PathPage` or the press/long-press rule); tests that tap ‹ through `PressBack` instead of a real tap go back to a real tap.
Out: the long-press path list (it stays at 0.5 s of real press time); the look.
Look: `domains/navbar/_navbar.md` path list §5; state: pronto.

## Pack
- Decisions in force: ‹ tap = back one page; ‹ long press (0.5 s) = the path list; one router (`PathPage`) owns the path.
- Owners: top bar back key in the kit (`ts-topbar-back`); `Services/Runtime/Ui/Screens/PathPage.cs`; `Services/Runtime/Ui/Components/Page/TsItemPage.cs`; `AppShell/Runtime/AppScreensHost`.
- Restrictions: reproduce first with a real tap (pointer down/up through the panel) and say the cause; the long press must count real press time, not frame count, so a slow frame never turns a tap into a long press. No waits in tests to hide it.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | n/a: no look change | n/a: behaviour only | n/a | open |
| 2 | code | first real tap on ‹ right after the item page opens goes back: screen, world live, world on the wall photo; 20 repeats each | test: ItemBackTapSceneTests | 60/60 | open |
| 3 | code | a tap with a slow frame (≥0.6 s between down and up frames but a short real press) is a tap, not a long press; a real 0.5 s hold still opens the path list | test: ItemBackTapSceneTests | green | open |
| 4 | editor | n/a: no Editor change | n/a: no Editor change | n/a | open |
| 5 | data | n/a: no data change | n/a: no data file or key changes | n/a | open |
| 6 | settings | n/a: no visitor key | n/a: no settings key | n/a | open |
| 7 | navigation | after the back, the path is one shorter and the page under shows again (path list shows the right Current page) | test: ItemBackTapSceneTests | green | open |
| 8 | code | FlatWallCameraSceneTests row-7 test taps ‹ for real again | test: FlatWallCameraSceneTests | green | open |
