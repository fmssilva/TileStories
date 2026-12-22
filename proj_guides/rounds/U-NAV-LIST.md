# U-NAV-LIST · navbar · the path history list in the new skin
Size: S
Stage: build (decided by the developer 22 Dec, `domains/navbar/_navbar.md` §5 notes)
Base: fea5313
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Path/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/*; TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs; TileStories/Assets/Framework/AppShell/Runtime/Words/AppShell.words.json; TileStories/Assets/Framework/AppShell/Runtime/AppShellRegistrations.cs; TileStories/Assets/Framework/AppShell/Tests/PlayMode/AppPathSceneTests.cs; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; tools/kit_lint.baseline; tools/token_lint.baseline; proj_guides/domains/app-tab/valores.md; proj_guides/domains/app-tab/kit.md; proj_guides/domains/navbar/_navbar.md; TestEvidence/rounds/U-NAV-LIST/*
Model: Opus, medium
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss — 12 off-prefix list token names (--ts-divider…): the token rename; this round only adds the row-thumb token and the icon well
Baseline: kept TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs — 565 off-prefix names are the Lab importer's own lists; this round only adds one allowed name (--ts-size-row-thumb)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset — 813 off-prefix theme names; a rename is a token round, not this one
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Path/Path.uss — --ts-path-ink, --ts-pill-radius, --ts-press-shade are shared theme names; their rename is a token round (theme asset, generated USS, other users)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss — generated from the theme asset (791 off-prefix names); it follows the asset's rename, not this round
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Path/PathListView.cs — --ts-path-bottom-room: its rename touches Services/Tests/EditMode/K9bKitValues.json, outside this round's Paths

Goal: the path history list (`PathListView`) matches the decided mockup `proj_guides/_4.2_TileStories_Lab/design_review/nav_path_list.html` (prints `nav_path_list/a_list4_*`, `b_long_*`) with the developer's 22 Dec changes:
- the panel wears the normal glass, like the other panels (not opaque);
- title «Path history», then two subtitles at the same level: «Current page» (one row, the page you are on, no «You are here:» prefix, accent on the left, not tappable) and «Previous pages» (most recent first; root «Where you started»; «Azu showed you» where the guide opened it);
- thumbnail 56 pt with `--ts-radius-m` corners (a size token on `TsListRow`, not a page value); the page-type icon in a well of the same size when the page has no photo; the current page shows its thumbnail too;
- a long list scrolls and fades at the cut ends (top and bottom); Cancel stays fixed at the bottom; the panel stops 96 pt above the bottom.
Plus: Editor row 1.2.4/1.2.6 «The path» help text says today's rule (whole names: «Home › … › previous»), not the old 30 % root.
Replaces: the old words «Your path history · n pages», «You are here: …» (NB-77/93) and the 64 pt thumbnail.
Out: icon picks (U-ICONS); the path line itself (U-NAV-CRUMB done).
Look: the mockup prints above; `domains/app-tab/_app-tab.md` «Regras de todos os ecrãs».

## Pack
- `_navbar.md` §5 (decisions + notes), NB-70/72/77/92/93, MD-540/541 in `domains/media/arquivo/decisions.md`.
- Owner code: `Services/Runtime/Ui/Path/PathListView.cs`; rows `TsListRow` (Picture/Icon options); words in `AppShell.words.json`; picture source `AppRouter.PictureOf` → `CardPath.PictureOf`.
- Restrictions: Unity one owner; never touch CardMenuOverlay.cs, NavBarRuleTests.cs, PoiEditor tests (others' files); changed files in a lint baseline → clear them or `Baseline: kept <file> — <reason>`.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | list with 4 pages and with 12 pages (scrolled), 4 looks, beside the mockup prints | img: TestEvidence/rounds/U-NAV-LIST/sheet.jpg | matches the mockup structure; normal glass | done |
| 2 | code | words, subtitles, current row not tappable, rows go back, Cancel and veil close | test: AppPathSceneTests | green | done |
| 3 | code | thumbnail size from a token on TsListRow; icon well same size | run: python tools/token_lint.py | 0 problems | done |
| 4 | editor | «The path» help text says whole names | file: TileStories/Assets/Framework/PoiEditor/EditorIndex.json | updated | done |
| 5 | data | — | n/a: path rows are memory only |  | done |
| 6 | settings | — | n/a: no key; motion via the gate |  | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
