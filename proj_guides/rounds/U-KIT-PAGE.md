# U-KIT-PAGE · app-tab · pages open from their button and come back as you left them
Size: L
Stage: build A (plan accepted 22 Dec: TestEvidence/rounds/U-KIT-PAGE/plan.md; this round = build A only: A1 PathPage + PageView, A2 Card full view, guard, prints; build B is a later round)
Base: b87a9f0
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Screens/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Card/**/CardFullViewOpener.cs; TileStories/Assets/Framework/Card/**/TakeoverView*; TileStories/Assets/**/AppPathSceneTests.cs; tools/kit_lint.py; tools/tests/test_kit_lint.py; TestEvidence/rounds/U-KIT-PAGE/*
Model: Opus, medium

Goal: every page skeleton (PageView, TsScreen screens, the card sheet) opens from the button that opened it and closes back to it, and gives the router its state by default: returning to a page shows it as you left it (scroll, open section, chosen point, filter, paused time), with no page wiring this by hand.
Replaces: the hand wiring of Visit / Keep / PageReturned in Card full view, Media item (AppShell `MediaPathLink`) and CardPath; the three replay flags (`PageView.Syncing`, Media's `_returning`, TakeoverView's quiet flag)
Out: build B (Media item/gallery, AppShell `MediaPathLink`, CardPath) = the next round, after A's prints. The item skeleton (panels, Full) is U-KIT-ITEM, after this; the router itself (`RouterRule`) is unchanged.
Look: `domains/app-tab/_app-tab.md` «Plano por rondas» row U-KIT-PAGE

## Pack
- Source: `TestEvidence/rounds/U-KIT-SCAN/fixes.md` rows F1, F2; `state.md` (whole: contract 1–8, options A/B/C, the recommendation B); `motion.md` §2 (open from origin).
- Decisions in force: option B (developer's go, 22 Dec): a kit helper `PathPage` any skeleton composes, used by PageView by default. Page memory is the router's page state, not settings (`domains/settings/_settings.md` §1; NB-60..84, NB-63). The capture must be able to hold the item skeleton's panel heights and the Full state that U-KIT-ITEM will add (`domains/media/_media.md` §6, «Decidido 22 Dez»), so U-KIT-ITEM only adds fields.
- Owners: `Services/Runtime/Ui/Screens/PageView.cs`, `UiEffects.OpenFromOriginWhenLaidOut` / `CloseToOrigin`, Card `CardFullViewOpener.cs`, CardPath, AppShell `AppMediaHost.cs` / `MediaPathLink`, the router port in Services.
- Plan must give: the `PathPage` API (one call a page makes), what PageView does by default, each caller moved (Card full view, Media item, CardPath) and in what order, the one replay flag, open/close from origin in the skeleton, the guard (a page calling Visit/PageReturned by hand outside PathPage = red), prints (open/close × 4 looks), ≤ 6 build acceptance rows, and whether it splits into 2 build rounds.

## Acceptance (build A, from plan.md §7; the plan rows are done in 6203b62)
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | PathPage visits, keeps the top page before a child, restores its own line, ignores others, one replay flag | test: PathPageTests | all green | open |
| 2 | code | Card full view opens from and closes to its block; back to it at its scroll; no hand Visit/Keep left in Card full view | test: AppPathSceneTests | all green + new BlockPage_BackFromViewer_ShowsItAtItsScroll | open |
| 3 | design | prints open / close / return as left, 4 looks + Reduce (Premium light) | img: TestEvidence/rounds/U-KIT-PAGE/sheet_A.jpg | 1 sheet | open |
| 4 | code | guard red on a hand Visit outside PathPage | run: python tools/tests/test_kit_lint.py | OK | open |
| 5 | data | PageState fields with room for U-KIT-ITEM (panel heights, Full) | file: TestEvidence/rounds/U-KIT-PAGE/plan.md | §4 kept | done |
| 6 | editor | n/a: no Editor rows (the path is read-only in 1.2.6) | n/a: no rows | — | done |
| 7 | settings | n/a: page memory is not settings | n/a: not settings | — | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
