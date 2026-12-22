# U-NAV-CRUMB · navbar · path line drops whole names; guide link test
Size: S
Stage: build (the developer's go, 22 Dec) — starts after U-SET1 frees Unity
Base: e8c4cfb
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Path/*; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/AppShell/Tests/PlayMode/ShowPathSceneTests.cs; TestEvidence/rounds/U-NAV-CRUMB/*
Model: Sonnet, medium

Goal: (1) the path line under a page title never cuts a word: middle names become «…», «Home» and the previous page stay; only if the previous page alone does not fit does it end in «…». (2) `ShowPathSceneTests.TheHand_TapsTheBarItem…` expects the decided behaviour: the guide's link to a picture with a Media record opens Media's item page, in the visitor's chosen place (Screen or Wall).
Replaces: the mid-word fade of NB-79.
Out: no other path change; no look change besides the line's text.
Look: `domains/navbar/_navbar.md` §3 («Quando não cabe»); `domains/media/_media.md` §21 («Decidido 22 Dez»)

## Pack
- Owner: `PathCrumbFitRule` (pure rule, EditMode tests) and `PathLineView`; `ShownFrom = 3` stays.
- Same rule as buttons (whole parts, `_app-tab.md`).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | fit rule: whole names only, Home + previous kept, «…» for the middle, end-ellipsis only for an over-long previous | test: PathCrumbFitRuleTests | all green | open |
| 2 | code | guide link test expects Media's item page (Screen; Wall when the visitor chose Wall) | test: ShowPathSceneTests | all green | open |
| 3 | design | print of a long path line, 4 looks | img: TestEvidence/rounds/U-NAV-CRUMB/sheet.jpg | 1 sheet | open |
| 4 | editor | n/a: path is read-only in 1.2.6 | n/a: path is read-only in 1.2.6 | — | done |
| 5 | data | n/a: nothing saved | n/a: path is memory only | — | done |
| 6 | settings | n/a: no settings key | n/a: no settings key here | — | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
