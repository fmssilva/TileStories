# U-KIT-PAGE-B · app-tab · Media and the card sheet on PathPage
Size: M
Stage: build (plan accepted 22 Dec: TestEvidence/rounds/U-KIT-PAGE/plan.md rows B1, B2; build A closed in 583bdf7)
Base: 583bdf7
Paths: TileStories/Assets/Framework/AppShell/Runtime/**; TileStories/Assets/Framework/AppShell/Tests/**; TileStories/Assets/Framework/Media/Runtime/**; TileStories/Assets/Framework/Media/Tests/**; TileStories/Assets/Framework/Card/Runtime/Sheet/**; TileStories/Assets/Framework/Card/Tests/**; TileStories/Assets/Framework/Services/Runtime/Ui/Screens/*; TileStories/Assets/Framework/Services/Tests/*; tools/kit_lint.baseline; tools/kit_lint.py; tools/tests/test_kit_lint.py; proj_guides/domains/app-tab/kit.md; TestEvidence/rounds/U-KIT-PAGE-B/*
Model: Opus, medium

Goal: the Media item page and gallery, and the card sheet (CardPath), go onto the path only through PathPage, like the Card full view in build A: tile → item → ‹ comes back as left (point, stop, filter, paused time), and no page wires Visit/Keep/PageReturned by hand.
Replaces: AppShell `MediaPathLink` hand wiring, Media's `_returning` flag, `PathPage.Follow` (the temporary bridge from A), CardPath's hand Visit/Keep/PageReturned (`Opened`, `OpenOther`, `KeepCard`), the matching `kit_lint.baseline` lines, dead `BlockFullView.ReturnTo`/`_returnOffset`.
Out: the item skeleton itself (panels, Full) is U-KIT-ITEM; the router (`RouterRule`) is unchanged.
Look: `domains/app-tab/_app-tab.md` «Plano por rondas» row U-KIT-PAGE

## Pack
- Source: `TestEvidence/rounds/U-KIT-PAGE/plan.md` (whole; rows B1, B2; §4 PageState with room for U-KIT-ITEM), `TestEvidence/rounds/U-KIT-PAGE/progress.md` (what A built and left: PathPage._pending, ScrollPart give-up, guard owners, `PoiCardSheetView.cs:642` path-list jump).
- Decisions in force: option B (one kit helper `PathPage`, PageView by default); a page left in Full returns in Full with the controls shown; one replay flag `PathPage.Replaying`; page memory is the router's page state, not settings (`domains/settings/_settings.md` §1); Full exits (`domains/media/_media.md` §6, 22 Dec): Back leaves Full first (`PathPage.BackInside`).
- Known red before this round (not A's): `ShowPathSceneTests.TheHand_TapsTheBarItem…` (the guide's link opens Media's md-item, the test expects the takeover). Find out whether B1 is the fix; if it is not, write why.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | Media item and gallery on PathPage: tile → item → ‹ as left (point, stop, filter, paused); `_returning` and `PathPage.Follow` gone | test: AppPathSceneTests | all green + CardStoryMediaGalleryTests green | open |
| 2 | code | CardPath on PathPage; baseline shrinks to 0 hand path lines outside owners (or each left one named with its reason) | run: python tools/kit_lint.py | OK, baseline smaller | open |
| 3 | design | prints: gallery → item → back as left, 4 looks | img: TestEvidence/rounds/U-KIT-PAGE-B/sheet_B.jpg | 1 sheet | open |
| 4 | code | ShowPath hand tap test: green, or its reason written | test: ShowPathSceneTests | green or reasoned | open |
| 5 | editor | n/a: no Editor rows, the path is read-only in 1.2.6 | n/a: no Editor rows, path read-only | — | done |
| 6 | settings | n/a: page memory is not a settings key | n/a: page memory is not settings | — | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
