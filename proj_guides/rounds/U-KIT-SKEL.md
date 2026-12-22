# U-KIT-SKEL · app-tab · every page skeleton composes PathPage; kit taps; 2 old reds
Size: M
Stage: build (the developer's rule 22 Dec: skeletons carry everything; Unity priority)
Base: eff118f
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/*; TileStories/Assets/Framework/Services/Runtime/Ui/Screens/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/TestKit/**; TileStories/Assets/Framework/Services/Editor/Design/BarRows.cs; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/Wall/Runtime/OnTap/**; TileStories/Assets/Framework/Wall/Tests/PlayMode/OnTapSceneTests.cs; tools/kit_catalog.py; tools/kit_lint.baseline; tools/token_lint.baseline; proj_guides/domains/app-tab/valores.md; proj_guides/domains/app-tab/kit.md; TestEvidence/rounds/U-KIT-SKEL/*
Model: Opus, medium

Goal: (1) `TsScreen` and `TsScrollPage` compose `PathPage` like `PageView`, so any page built on any kit skeleton gets path, open-from-button / close-to-it, «as you left it», motion gate, `TsTap`, `TsScroll` with zero page code; `SKELETONS_WITHOUT_PATH` in kit_catalog becomes empty. (2) TsField and TsNotice tap through `TsTap` (MotionGateGuardTests ClickAllowed shrinks); unused token `--ts-timeline-glide-ms` removed or used. (3) Two reds at HEAD go green for the right reason.
Replaces: the skeletons' own path-less open/close; the two parts' own click handlers.
Out: no page looks different (prints before = after); U-KIT-PAGE behaviour unchanged.
Look: `domains/app-tab/_app-tab.md` «Regras de todos os ecrãs» (recipe step 1) and «Plano por rondas» (U-KIT-SKEL)

## Pack
- Audit findings 1–2: `TestEvidence/rounds/U-KIT-AUDIT2/findings.md`.
- PathPage = `Services/Runtime/Ui/Screens/PathPage.cs` (Open/Capture/Restore/IPagePart, Previous, BackInsideHere); `PageView` is the model to copy. Which pages use TsScreen/TsScrollPage today: find them; each must keep working (run their fixtures).
- Old red A: `EditorRowBindingTests.TheRealTree…` — `BarRows.cs:69` still binds `commands-body`, whose index row f4427ce removed (the kit removed that body in 805ee22). Decide from the code which is right (row gone → binding goes), never re-add a row with no part.
- Old red B: `OnTapSceneTests…InTheFourLooks` OT-22, Playful light guide paper colour (red also with the old D8 path, so not U-WC2-1). Find whether the token/theme or the test's reading is wrong (glass: read renders with `ThemePixelSet.SeenOverBackdrops`, as U-MD-REDS did); fix at the owner.
- Restrictions: Unity one owner; changed files in a lint baseline → clear them or `Baseline: kept <file> — <reason>`.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | TsScreen and TsScrollPage compose PathPage; a page on each opens from its button, closes to it, comes back as left | test: PageSkeletonPathTests | green | open |
| 2 | code | kit_catalog skeleton list empty | run: python tools/kit_catalog.py --check | green, list empty | open |
| 3 | code | TsField, TsNotice tap via TsTap; ClickAllowed shrinks by 2 | test: MotionGateGuardTests | green | open |
| 4 | design | pages on TsScreen/TsScrollPage look the same before/after, 4 looks | img: TestEvidence/rounds/U-KIT-SKEL/sheet.jpg | same | open |
| 5 | editor | old red A green | test: EditorRowBindingTests | green | open |
| 6 | design | old red B green, cause written | test: OnTapSceneTests | green | open |
| 7 | data | — | n/a: page memory is in-memory PathPage only | | open |
| 8 | settings | — | n/a: no settings key; motion via the gate | | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
