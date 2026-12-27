# U-HEALTH · tests · a clean, honest suite before the domains are finished
Size: L
Stage: build
Base: 2008d0513
Paths: TileStories/Assets/Framework/*/Tests/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Framework/Services/Runtime/Ui/Screens/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/*; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; .claude/skills/unity-test-run/*; .claude/skills/unity-playmode-fixture/*; tools/*; proj_guides/BOARD.md; TestEvidence/rounds/U-HEALTH/*; TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/Wall/*; TileStories/Assets/Framework/WallTime/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/Guide/*; TileStories/Assets/Framework/Find/*; proj_guides/domains/app-tab/valores.md
Model: Opus, medium

Goal: every red in the Unity suite has a cause and an owner. The state leak between fixtures is gone, the old known reds are fixed (or each is moved to a named round with its cause), and a FULL run (EditMode + PlayMode) ends green apart from a short written list of named exceptions. Later rounds can then trust their own reds.
Replaces: the per-round "pre-existing" lists (each red gets fixed or gets one owner line).
Out: no product behaviour or look change, unless a red proves a real product bug; then fix it at its kit owner and say so.
Look: n/a (tests). The sources are the BOARD §10.9 lines that name U-HEALTH (lines ~116-120), BOARD §10.0 branch 4 follow-ups that name U-HEALTH, `domains/app-tab/_app-tab.md` line ~45 and `domains/world-container/_world-container.md` lines ~396-398.

## Pack
- Known reds and causes found so far (open each source line):
  1. **State leak:** after `AppPathSceneTests` or `CardFlowSceneTests` (LivingRoom scene), the app's tab bar (Explore/Guide/You) UIDocument survives into the next scene, and CardGallery and the fixtures after it go red (taps hit nothing, pictures read cream, phone 320). Same signature on 15 Dec. Owner: AppShell (the fixture teardown or AppScreens).
  2. The explicit print `AppPathSceneTests.Prints_PathListAndGalleryFilters_TheGlassVeil_FourLooks` skips its cleanup when it fails (needs finally/TearDown). Regex group selection also runs [Explicit] Prints_*.
  3. `CardGalleryTests.Gallery_ARealTapOpensTheLightbox`: reads HeldCount right after sheet.Hide(), but `PageView.Shut` releases media only after the close animation (U-KIT-PAGE A, 583bdf753).
  4. Old reds named in rounds since 21 Dec: GlobalSkin ×4, KitUseGuard NoUiSheet (Page.uss:297 `--ts-size-caption-world`, from U-MD-3D-WORLD), MotionGate HelperBody, Panel OpenSectionView, PlayfulOutline TsStars, ThemeParity ×2, RenderTarget Panel/World, ThemeToken CardTokens.uss, HelpersOwnerTests ×2 (PieceFrameView, Object3DContent), ThemeValuesMatch Level2, CardFlow TheGuideOnTheCard, PoiCardScene TheLamp variant, PoiCardSections jump 'Media', ThemeType chip font, LiveSyncFieldMatrix standing.*, Wall TimeControl ×4 / WallPanel ×2 / WorldPlacing ×3.
  5. Flaky: CardFlow TheFiveStates (Playful balloons moving), AzuWorldScene Playful «comet gone», a ~0.3 s frame after CardGalleryTests turning a mouse tap on ‹ into a long press.
- Last FULL: 09 Dec. Last CORE: 08 Dec. Their rules: BOARD §10.8, skill `test-suite-review` (CORE ≤ 15 min, FULL ≤ 60).
- Restrictions: never delete or weaken a guarantee to go green. A guard that is red because a client is wrong gets the client fixed. A guard whose rule changed by a decision gets updated, naming the decision. A real product bug is fixed at its owner. A red you cannot fix in this round gets one line with cause + owner round (not "pre-existing"). FULL runs alone (no other Unity job, ≥ 4 GB free).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | n/a: no look change | n/a: tests only | | open |
| 2 | code | no fixture leaves the app UI (or any UIDocument/scene object) behind: a guard fails the next fixture if one is left | test: FixtureLeakGuardTests | green, with a planted red case | open |
| 3 | code | FULL EditMode run | file: TestEvidence/rounds/U-HEALTH/full_editmode.xml | all green, or each red on the exceptions list | open |
| 4 | code | FULL PlayMode run (Prints_* excluded) | file: TestEvidence/rounds/U-HEALTH/full_playmode.xml | same | open |
| 5 | code | the exceptions list: one line per remaining red with cause, owner and round | file: TestEvidence/rounds/U-HEALTH/exceptions.md | ≤ 5 lines, none "unknown" | open |
| 6 | code | CORE re-picked to ≤ 15 min, with times | file: TestEvidence/rounds/U-HEALTH/core.md | list + measured time | open |
| 7 | editor | n/a: no Editor change | n/a: tests only | | open |
| 8 | data | n/a: no data change | n/a: tests only | | open |
| 9 | settings | n/a: no visitor setting | n/a: tests only | | open |
| 10 | navigation | n/a: no path change | n/a: tests only | | open |
| 11 | code | the test-run skill says how to select by fixture name, never a regex that also runs Prints_* | file: .claude/skills/unity-test-run/SKILL.md | updated | open |

## Go (27 Dez, Architect)
Plan accepted: leak fix option A (`AppTestScene.Leave()` + `FixtureLeakGuard` with planted red); chunks by exact fixture names (`tools/test_chunks.py`); kinds (a)-(f) per red; CORE by category `Core`.
- Q1: yes. The Unity owner (you) restarts Unity before the discovery FULL and before the final FULL (skill `unity-test-run` §7, kill only the Unity PID you checked). No Lab runs meanwhile.
- Q2: yes. The domain paths are added above, but touch only files a red names, and list them in the report.
- Q3: yes. `Baseline: kept <file> — <domain CL round or U-KIT-USE-AUDIT>` for a foreign file you touch only for a 1-2 line red fix.
- Q4: yes. List them all with owners; never force a decision-bound fix.
- The ~0.3 s hitch → long press: if a real hitch on a phone can turn a tap into a hold, fix it at `TsTap` (time and frames), because that is a product bug.
