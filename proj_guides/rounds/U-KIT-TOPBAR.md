# U-KIT-TOPBAR · app-tab kit · top bar with an optional filter bar inside
Size: M
Stage: build
Base: 62a44d7
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsDivider.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/SubRowArc.cs; TileStories/Assets/Framework/Services/Editor/Design/LineRows.cs; TileStories/Assets/Framework/Services/Editor/Design/BarRows.cs; TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/ComponentPicks.cs; TileStories/Assets/Framework/AppShell/Runtime/AppMediaHost.cs; TileStories/Assets/Framework/AppShell/Tests/PlayMode/**; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/**; proj_guides/domains/app-tab/valores.md; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss; TileStories/Assets/Framework/Services/Dev/**; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/Media/Runtime/**; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; tools/kit_lint.baseline; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/_app-tab.md; proj_guides/domains/media/_media.md
Model: Opus + medium

Goal: a page's top bar can carry the page's filter bar inside it: one top area, its height and fade grow to hold it, no extra gap, a soft line with a glow in the centre fading to the sides separates the two; the Media gallery's filter line moves inside; the developer picks the line's strength and the fade on an option sheet first.
Replaces: the Media gallery's separate filter line under the top bar: merged into `TsTopBar`
Out: icons (U-ICONS-1 runs beside it: don't touch Icons/ or Buttons/), the filter panel itself, the timeline
Look: `domains/media/_media.md` §3 «Decidido 22 Dez» (top bar + filters); `domains/app-tab/_app-tab.md` row U-KIT-TOPBAR; state: no decided print → the option sheet decides (stage A)

## Pack
- Decisions in force: `_media.md` §3 (22 Dez): the top bar accepts the filter bar optionally; height and the 0-96 fade adjust by themselves; less space between them; a soft line with a glow, visible in the centre and fading to the edges; plan `TestEvidence/rounds/U-ICONS-PLAN/plan.md` row U-KIT-TOPBAR (`TsTopBar.Filters(row)`, `TsScrollPage.Pinned` passes it, Editor 1.2.5 row «Top bar, with filters», demo page Top bars).
- Mockups (open all): `proj_guides/domains/media/unity/md-02b.jpg`, `md-03` prints referenced in `_media.md` §3.
- Owners: code `TsTopBar`, `TsScrollPage.Pinned` · Editor 1.2.5 row + demo page `DemoTopBars` · data n/a · settings n/a.
- Restrictions: two stages in one round: **A** = option sheet only (3 options for line strength × fade stop, 4 looks, Media gallery with filters open), then stop and report for his pick; **B** (after his pick, the Architect sends it) = build. Kit tokens only (level-2 light line token); Unity behind; prints only through a print-walk test.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | option sheet: 3 line/fade options in 4 looks on the gallery with filters | img: TestEvidence/rounds/U-KIT-TOPBAR/options.jpg | 3 options × 4 looks | open |
| 2 | design | after the pick: gallery top area = top bar with filters inside, no gap, line as picked, 4 looks | img: TestEvidence/rounds/U-KIT-TOPBAR/topbar.jpg | 4 looks | open |
| 3 | code | `TsTopBar.Filters(row)` grows height and fade; `TsScrollPage.Pinned` passes it; Media uses it | test: TsTopBarTests, MediaGallerySceneTests | green | open |
| 4 | editor | 1.2.3 «Divider, light» row (separator strength) + 1.2.5 «Top bar, with filters» demo row + Top bars demo | test: ComponentsEditorNodeTests, ComponentsLevelSceneTests | green | open |
| 5 | data | n/a: no data | n/a: no data | — | open |
| 6 | settings | n/a: no visitor choice | n/a: no visitor choice | — | open |

## Go (Architect, 23 Dez) — starts after U-ICONS-1 is committed (the Architect tells you)
Plan accepted, option 1: `TsDivider` form `light` (level-2 light line, centre glow fading to the ends) + `TsTopBar.Filters(row)` + `TsScrollPage.Head/Pin(row)` (Pinned only as fallback); Media `Seat()` pins through the skeleton; `AppMediaHost` sets `Head`. Q1-Q5 as recommended: only the scrolled (pinned) state goes into the top bar; filters open → the band reaches the panel's foot; separator row in 1.2.3, demo row in 1.2.5; 3 combined presets × 4 looks; Paths/proofs fixed here. Stage A = the code + option sheet (values through test-only theme styles), then stop and report for his pick; stage B after his pick. Baseline: kept TileStories/Assets/Framework/Media/Runtime/Page/MediaGalleryPage.cs — `_reduceMotion` lines belong to U-CL-CARD-1. Don't touch `MediaGallery.uss`, nor icon-name lines in TsTopBar/TsChevron (U-ICONS). Regenerate the .uss and kit.md, never edit them by hand.

## Carried in (from U-ICONS-1, 23 Dez)
- `MediaControlsGalleryTests.TheFadingField_TheWordsLoseTheirAlpha_NoBandOverThem` is red ("precondition: too long, the words fade", 0 alphas), also alone; passed on 21 Dec. Find the cause (TsField / fade) and fix it in the kit part, with the test green.
