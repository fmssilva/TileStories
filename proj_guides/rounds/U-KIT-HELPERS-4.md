# U-KIT-HELPERS-4 · app-tab · H13 highlight = the one kit frame (run + breathing corners), on screen and on the wall
Size: S
Stage: build
Base: 799b22a62
Paths: TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs; TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/app-tab/*; tools/kit_lint.baseline; tools/token_lint.baseline; TileStories/Assets/Framework/AppShell/Tests/PlayMode/ShowFrameSceneTests.cs; TestEvidence/rounds/U-KIT-HELPERS-4/*
Model: Opus, medium

Goal: every highlight («look here», a wall region, a chosen point in a photo, a piece's spot over the dashed target) is the one kit frame: corners fly in from 1.3× and click (.48 s), a white light runs corner to corner once, then only the corners breathe (1.8 s) over a faint gold under-glow; nothing dims the world. On the wall the same rule drives one line mesh.
Replaces: the Lab spotlight / wash / region looks (never to Unity); any other wall highlight drawing: through `WallHighlightView` = only the frame mesh; 1.2.5 › Wall highlight loses its forms.
Out: other helpers (HELPERS-1/2/3), the Compose selection box, colours of the frame (gold corners + dark under-line stay).
Look: `TestEvidence/rounds/U-KIT-HELPERS/study2.md` §7 (rec. A, accepted 24 Dez: «H13 realce = o frame (B) global do kit, melhorado e igual em todo o lado, sem escurecer o mundo; wow com pouco custo»); captures2 H13 panels.

## Pack
- Decisions in force: study2 §7 rec. A verbatim; his 24 Dez note «H13 = TsShowFrame, sem escurecer»; tokens `--ts-show-frame-glow` .14; corners 28 % of the shorter side, 12-26 pt.
- Owners: `TsShowFrame` (screen, gains the «run» entry) · `ShowFrameRule` · `WallHighlightView` (wall: only that line mesh) · Editor 1.2.7 › Show frame (read only), 1.2.5 › Wall highlight (forms removed) · data none · settings `motion.reduce` (Reduced = corners shown still, no run) · navigation n/a.
- Restrictions: tokens only; motion door; cost: 1 Painter2D element on screen, 1 line mesh on the wall; guard: no client draws its own highlight (planted case).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | the frame in its 4 uses (wall region, point in a photo, look here, piece's spot) at fly-in, run, breathe, 4 looks; nothing dimmed | img: TestEvidence/rounds/U-KIT-HELPERS-4/frame.jpg | looked at, matches captures2 | open: older than the code: TestEvidence/rounds/U-KIT-HELPERS-4/frame.jpg |
| 2 | code | one owner on screen and on the wall; Reduced = still corners; no dimming | test: ShowFrameSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-4 |
| 3 | code | guard: no client draws a highlight by itself (planted case red) | test: HelpersOwnerTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-4 |
| 4 | editor | 1.2.7 Show frame read-only row; 1.2.5 Wall highlight without forms | test: ComponentsEditorNodeTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-4 |
| 5 | data | n/a: no data key | n/a: no data change | — | done |
| 6 | settings | motion.reduce → still corners | test: ShowFrameSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-HELPERS-4 |
| 7 | navigation | n/a: an effect | n/a: no path entry | — | done |

Baseline: kept TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset — the whole theme's ~800 off-prefix names belong to the token rename (other domains' tokens)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss — generated from that asset, same reason
Baseline: kept TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs — its K9b lists name every domain's tokens, same rename
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs — --ts-wall-mark and --ts-frame-under are shared with the Card, the marks and the celebrations
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs — the names are other parts' allowances (glint, halo, hand)
