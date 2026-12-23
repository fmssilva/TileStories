# U-ICONS-1 · app-tab kit · icon registry by function
Size: M
Stage: build
Base: 62a44d7
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/**; TileStories/Assets/Framework/Services/Runtime/Ui/Screens/PageView.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Path/PathListView.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Packs/DownloadsView.cs; TileStories/Assets/Framework/Services/Runtime/Rules/Motion/AnimatedIconRule.cs; TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/CardIconKeys.cs; TileStories/Assets/Framework/Card/Tests/**; TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseGuardSpec.cs; TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseGuardTests.cs; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/**; proj_guides/domains/app-tab/valores.md; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss; TileStories/Assets/Framework/Services/Dev/**; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/Services/Editor/**; TileStories/Assets/Framework/PoiEditor/Editor/**; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; tools/kit_lint.py; tools/kit_lint.baseline; tools/kit_catalog.py; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/_app-tab.md
Model: Opus + medium

Goal: every icon is asked for by its function (`TsIcons.Map`, `TsIcons.Scale`…), never by drawing name; the kit owns one list function → drawing (family, state pairs, animated frames, mood), normal and bold weight from the same drawing; the developer sees all icons on an «Icons» page in the App tab (4 looks) and picks an icon from a popup.
Replaces: icons chosen by drawing name inside the kit (38 lines): migrated | free-text icon fields in the Editor: replaced by a popup
Out: domain pages (U-ICONS-2), demo pages beyond the Icons page (U-ICONS-DEMO), the Playful duotone pass (U-ICONS-PLAYFUL-B), the card (U-CL-CARD-2)
Look: `domains/app-tab/_app-tab.md` row U-ICONS-1 (all decisions of 22-23 Dez in it); state: pronto

## Pack
- Decisions in force: the U-ICONS-1 row in `_app-tab.md` (choices per function = the recommended ones except Língua = langAx; normal/bold from one drawing, bold only for chosen/on; pairs play/pause and sun/moon; animated = smooth endless loop; Mood only for states; a wall never changes a function's icon); plan `TestEvidence/rounds/U-ICONS-PLAN/plan.md` round 2 (all of it) and its lines 79-89 (dimension table); new functions asked by the world container: `scale` (≠ `expand`), `move`, `reset`, and an «Undo» action on the `TsNotice` toast if missing.
- Mockups (open all): `proj_guides/_4.2_TileStories_Lab/design_review/icons_pick.html` (picks), `.../icons_pick/refs/` (his references), `TestEvidence/rounds/U-ICONS-STUDY2/study.md` matrix.
- Owners: code `TsIcons`, `TsIcon.Function/Bold`, `TsAnimatedIcon`, `UiIcons`, `ButtonStateRule` · Editor 1.2.4 Level 3 → groups «Icons» and «Buttons», one function popup for every icon field · data: `TsIcons` ids; `CardIconKeys` words become aliases (saved files stay valid) · settings none.
- Restrictions: kit only (no domain page edits except where a kit default moves); tokens `--ts-icon-stroke` 2 / `--ts-icon-stroke-bold` 2.6; kit_lint §15 «icon by name» + §16 with a baseline that only shrinks; Unity behind; prints only through a print-walk test (a hook denies MCP screenshots).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Icons page: every function, normal + bold, pairs, animated loops, 4 looks; Playful normal weight by default | img: TestEvidence/rounds/U-ICONS-1/icons.jpg | 4 looks, bold only on chosen | done |
| 2 | code | registry complete (each function has a drawing, family, pair where asked); kit parts take function ids; DisabledChosen state | test: IconRegistryTests | green | done |
| 3 | code | no drawing name in an icon position inside the kit; domains on a baseline that only shrinks | run: python tools/kit_lint.py | ok | done |
| 4 | editor | 1.2.4 groups Icons / Buttons; icon fields are one function popup (blank = the action's own) | test: IconRegistryEditorTests | green | done |
| 5 | data | old drawing names in saved files load as their function (aliases) | test: IconRegistryTests | green | done |
| 6 | settings | n/a: no visitor choice | n/a: no visitor choice | — | done |

## Go (Architect, 23 Dez)
Plan accepted. Recommendations taken: Q1 `reset` = existing `again`; `undo` curved-back arrow; `move` four-arrow cross; `scale` corner box + diagonal arrow (≠ `expand`) — marked «proposed» on the Icons page for his pick; Q2 a separate `TsIcons.Symbols` list for content symbols (category «Line symbol» popup), §15 exempts it; Q3 IconPathRule reads opacity/stroke-width per path, TsIcon draws a second pass; Q4 fold only the nav bar bold now, 1.8 → 2 as an option on the Icons page; Q5 Card «Chosen Icon» stays for U-CL-CARD-2. Conflicts: endless smooth loop replaces MD-137/341/626; Língua drawing = `n-langAa` (the «A + Japanese letter» he picked); Disc-state rows go on the Icons page. Endless loops stop when hidden/detached. Proofs added: `IconsPageSceneTests.Prints_Icons_FourLooks` + sheet; existing fixtures to rerun as listed in the plan. U-KIT-TOPBAR waits for this round (shared TsTopBar).

LATER: the card nav-bar «Icon» / «Chosen Icon» popups (`POIEditorToolWindow.CardNavigationBar.cs:158,161`) move to the function popup (`IconFunctionPopup`) in U-CL-CARD-2.

Baselines kept (worker, approved by the Architect 23 Dez):
Baseline: kept TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGallery.uss — its owed token names are not the icons' (this round added layout rules for the Icons page only)
Baseline: kept TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/AvatarBadgeRule.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/ButtonStateRule.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/ButtonStates.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/TsSegmented.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Edge/EdgeIndicatorView.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsIllustration.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsBubble.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceRecorder.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Path/PathListView.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Tests/PlayMode/GlobalsGalleryTests.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/Services/Tests/PlayMode/MediaControlsGalleryTests.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseGuardTests.cs — touched for icon names or the one token rename only (U-ICONS-1); its owed token names are another area's
