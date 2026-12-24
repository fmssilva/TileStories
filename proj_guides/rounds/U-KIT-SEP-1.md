# U-KIT-SEP-1 · app-tab kit · one Separators family (5 levels) in TsDivider
Size: M
Stage: plan
Base: (set at go; after U-KIT-TOPBAR is committed)
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/*; TileStories/Assets/Framework/Services/LookKit/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Components.uss; TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs; TileStories/Assets/Framework/Card/Runtime/**; TileStories/Assets/Framework/Card/Dev/**; TileStories/Assets/Framework/PoiEditor/Editor/DetailCard/**; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/**; TileStories/Assets/Framework/Media/Dev/**; TileStories/Assets/Framework/TestKit/EditMode/Guards/**; tools/kit_lint.py; tools/kit_lint.baseline; TileStories/Assets/Framework/Services/Editor/Design/LineRows.cs; TileStories/Assets/Framework/Services/Dev/**; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss; TileStories/Assets/Framework/Card/Tests/**; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; proj_guides/domains/app-tab/{valores.md,kit.md,_app-tab.md}; TestEvidence/rounds/U-KIT-SEP-1/*
Model: Opus, medium

Goal: every separator in the app comes from one kit part, `TsDivider`, with 5 levels from plain to artistic; the developer picks any level anywhere by name (Editor and card element), and the card's own divider drawings are gone.
Replaces: the card's `DividerElement` drawing and the `OpenSectionView` divider (and any other separator drawn outside `TsDivider`): merged into `TsDivider` forms.
Out: no rule limiting which level goes where (his 23 Dec night decision); the top-bar seam stays the `light` form with A's values (U-KIT-TOPBAR); icons untouched.
Look: `TestEvidence/rounds/U-KIT-SEP/separators.html` + `separators.jpg` + `seam.jpg` (study 1dd8422); `_app-tab.md` row U-KIT-SEP; state: decided

## Pack
- Decisions in force (`_app-tab.md` U-KIT-SEP row, «Decidido 23 Dez (noite)»): family of 5 levels accepted — 1 `track` (base line) · 2 `light` (light line) · 3 `symbol` (line with a symbol, arms fade to the ends, 3a) · 4 `tiles` (a tile row revealed with scroll, 4a; Drift only on the mosaic and never beside text; fine mosaic 4c for long lists) · 5 `flourish` (scrolls with a centre tile, drawn in on entry, 5a); no level rule, the developer chooses; default between bars = the light line (today's B look as a level-2 option, A on the top-bar seam — the plan says how both live in one `light` form or a named variant); motion through the one motion gate, Reduced = still.
- Owners: `TsDivider` (forms + options Symbol, Pattern, Motion; painters in LookKit) · Editor group «Separators» in 1.2.3 Lines and light · card 7.3 and the Divider element choose by name · data: the card element stores the form name.
- Restrictions: tokens only; motion via `UiMotion`; one print walk Explicit, run by test_names; compile with tools/compile.py first; separators.html is the look reference.

## Go (Architect, 24 Dez) — build after U-KIT-TOPBAR is committed (set Base to that commit)
Plan in the progress file accepted, Q1-Q7 as recommended: Paths widened (above; the real folders — if a path still misses, say so in the report); level 2 = one `light` form with option `Fine` (`--ts-line-light*` back to B's values as the default between bars, `--ts-line-light-fine*` = A, TsTopBar sets Fine) — this matches his 23 Dec night pick; the client stores only the form name, symbol/pattern/motion are 1.2.3 picks per look; row and surface borders out; extra ornament symbols (3c-3f) to the next icons round, azulejo + any `TsIcons.Symbols` name now; `Baseline: kept OpenSectionView.cs` — its Start `_reduceMotion` lines are U-CL-CARD-1's (clean the rest of the file); `--ts-commands-rule*` left to U-THEME-RENAME. New tokens use the `--ts-line-*` prefix.

## Plan stage asks
Inventory every separator drawn today (file:line), how each maps to a level, the data migration for the card element, the Editor rows, the tests, and how A/B coexist in level 2. Then wait for the go.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | the 5 levels in 4 looks on a demo page match separators.jpg; motion strips for 4 and 5; Reduced = still | img: TestEvidence/rounds/U-KIT-SEP-1/levels.jpg | viewed | open |
| 2 | design | card sections with each level, 4 looks | img: TestEvidence/rounds/U-KIT-SEP-1/card.jpg | viewed | open |
| 3 | code | one owner: no separator drawn outside `TsDivider` (kit_lint rule + test) | test: TsDividerTests | green | open |
| 4 | editor | 1.2.3 «Separators» group with each level and its ▶ demo; card Divider element picks by name | test: LinesEditorNodeTests | green | open |
| 5 | data | card Divider element stores the form name; old data converts on load | test: CardDividerDataTests | green | open |
| 6 | settings | Reduce motion: levels 4-5 still | test: TsDividerTests | green | open |
| 7 | navigation | n/a | n/a: no navigation | | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
