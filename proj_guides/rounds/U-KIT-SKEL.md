# U-KIT-SKEL · app-tab · every page skeleton composes PathPage; kit taps; 2 old reds
Size: M
Stage: build (the developer's rule 22 Dec: skeletons carry everything; Unity priority)
Base: eff118f
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/*; TileStories/Assets/Framework/Services/Runtime/Ui/Screens/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/TestKit/**; TileStories/Assets/Framework/Services/Editor/Design/BarRows.cs; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/Wall/Runtime/OnTap/**; TileStories/Assets/Framework/Wall/Tests/PlayMode/OnTapSceneTests.cs; tools/kit_catalog.py; tools/kit_lint.baseline; tools/token_lint.baseline; proj_guides/domains/app-tab/valores.md; proj_guides/domains/app-tab/kit.md; TestEvidence/rounds/U-KIT-SKEL/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss; TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs; tools/kit_lint.py; tools/tests/*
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
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset — the theme defines every off-prefix name (814); renaming them is a token round, this one only removed --ts-timeline-glide-ms
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss — 28 off-prefix names the sheet already read; the round added role-paper rules on --ts-el-role-* (allowed names)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs — --ts-page-ground is the screen's ground token; renaming it is a token round, the round only composed PathPage
Baseline: kept TileStories/Assets/Framework/Services/Tests/PlayMode/GlobalsGalleryTests.cs — its census lists the theme's off-prefix names (98) on purpose; the round only took the removed token out
Baseline: kept TileStories/Assets/Framework/Services/Editor/Design/BarRows.cs — its rows bind the --ts-commands-* sizes (14); renaming them is a token round, the round only dropped the stale commands-body binding
Baseline: kept TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs — its import lists name the theme's off-prefix tokens (565); the round only took --ts-timeline-glide-ms out
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss — the timeline's off-prefix sizes (21) belong to a token round; the round only dropped the dead glide alias
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss — generated from the theme asset (792 names); regenerated after the token removal, renaming is a token round
Baseline: kept TileStories/Assets/Framework/Wall/Tests/PlayMode/OnTapSceneTests.cs — its asserts read the On tap tokens (--ts-ontap-*, --ts-subrow-row-radius) by name; the round only dropped the superseded OT-131 tape assert

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | TsScreen and TsScrollPage compose PathPage; a page on each opens from its button, closes to it, comes back as left | test: PageSkeletonPathTests | green | done |
| 2 | code | kit_catalog skeleton list empty | run: python tools/kit_catalog.py --check | green, list empty | done |
| 3 | code | TsField, TsNotice tap via TsTap; ClickAllowed shrinks by 2 | test: MotionGateGuardTests | green | done |
| 4 | design | pages on TsScreen/TsScrollPage look the same before/after, 4 looks | img: TestEvidence/rounds/U-KIT-SKEL/sheet.jpg | same | done |
| 5 | editor | old red A green | test: EditorRowBindingTests | green | done |
| 6 | design | old red B green, cause written | test: OnTapSceneTests | green | blocked: OT-22 papers and OT-131 heart green (cause: KIT-U3 a42e9db dropped the Playful role-paper USS; restored in Buttons.uss); OT-131 tape assert dropped per AT-250/251/269; the test now stops at OT-106 "the media disc" (pink role-media), which KIT-U4A D4 replaced with the light disc E2: the domain lead decides |
| 7 | data | — | n/a: page memory is in-memory PathPage only |  | done |
| 8 | settings | — | n/a: no settings key; motion via the gate |  | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
