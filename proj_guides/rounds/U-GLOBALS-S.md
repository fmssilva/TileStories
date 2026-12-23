# U-GLOBALS-S · app-tab · client pages use the global owners (motion gate, TsTap, TsScroll, kit buttons)
Size: M
Stage: build (the developer's rule 22 Dec: skeletons and kit parts carry everything; Unity priority)
Base: cce1399
Paths: TileStories/Assets/Framework/AppShell/**; TileStories/Assets/Framework/Guide/**; TileStories/Assets/Framework/Wall/**; TileStories/Assets/Framework/Media/**; TileStories/Assets/Framework/Find/Runtime/Screen/Minimap/**; TileStories/Assets/Framework/WallTime/Runtime/**; TileStories/Assets/Framework/Card/Runtime/Show/CardShowTargets.cs; TileStories/Assets/Framework/Services/Runtime/Ui/**; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/TestKit/**; TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs; tools/kit_lint.baseline; tools/token_lint.baseline; proj_guides/domains/app-tab/valores.md; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/_app-tab.md; TestEvidence/rounds/U-GLOBALS-S/*
Model: Opus, medium

Goal: every S finding outside the Card in the kit audit is closed at its owner, so no client page reads motion, taps, scrolls or draws plain buttons by itself. Each fixed file leaves `kit_lint.baseline` (or gets `Baseline: kept <file> — <reason>`). Plus the small follow-ups listed below.
Replaces: the pages' own `ThemeController.Motion` / `UiMotion.MotionNow` / `ReduceCut` reads, own click handlers, hand scroll writes and plain UXML buttons.
Out: Card findings (U-CL-CARD-1..3); no new kit part (if one is missing, stop and ask in the report); no look change except where a finding says so (prints before = after otherwise). Moved out by the Architect (22 Dec, after the build): finding 26 Zoom UXML and 28 TimeControl labelled buttons → U-CL-WALL; 29 onboarding .uss look lines → U-CL-SHELL; 30 SystemNoticeDock (needs a notice dock kit part) → U-CL-SHELL.
Look: `domains/app-tab/_app-tab.md` «Regras de todos os ecrãs» (recipe) and «Plano por rondas» (U-GLOBALS-S)

## Pack
- Findings (file:line in `TestEvidence/rounds/U-KIT-AUDIT2/findings.md`):
  - 12 Media motion: MediaItemPage.cs:352/709, PanoramaPiece.cs:192, ModelPiece.cs:277 → `UiMotion.Of`.
  - 13 Media taps: MediaItemPage.cs:169, MediaItemPanel.cs:213/329, FloatingVideo.cs:40 → `TsTap`/kit buttons.
  - 14 Media scroll: MediaItemPanel.cs:299 jump, MediaItemPage.cs:256/263 offset reset → `TsScroll` (GlideTo / its reset).
  - 17 MinimapView.cs:33 own tap → `TsTap`.
  - 19 Guide motion: MascotPresenceHost.cs:57/71, AzuOnCardView.cs:100, GuideTourHost.cs:378 → `UiMotion.Of`.
  - 20 Guide taps: GuideCardStrip.cs:33/100, GuideMiniFace.cs:129, GuidePanelView.cs:86 → `TsTap`.
  - 23 Wall/On tap motion: OnTapHost.cs:154/224, WallPanelView.cs:398, ChosenPlaceGuide.cs:104, AzuWorldView.cs:42 → `UiMotion.Of`.
  - 26 ZoomControlView.cs:144-151 plain buttons + domain UXML → `TsIconButton`.
  - 28 TimeControlView.cs 2 plain buttons → kit buttons; TimeControl.uss look lines → tokens/kit; WallTimeHost.cs:155 → `UiMotion.Of`.
  - 29 Onboarding: ScanFrameView.cs:75/84, CameraPageView, HelloView motion → `UiMotion.Of`; Entry/Camera/Choose .uss look lines → tokens; ExploreView.cs:35 plain button; Explore.uss.
  - 30 MainScreenHost.cs:24 names `--ts-accent`, :207 hand scroll; SystemNoticeDock.cs own UI → `TsNotice` Stack.
- Follow-ups placed here:
  - token `--ts-path-fade-width` unused since U-NAV-CRUMB → remove (values, theme, import list, baseline).
  - `CardShowTargets.Picture(index)` opens the set's 1st image, not the target's (`m:1/d:tower` → `paco_gallery_2`): confirm and tighten the Guide test (ShowPathSceneTests).
  - `MediaGalleryMount` (AppShell/Runtime/AppMediaHost.cs:312) builds its own `PathPage` → use `Page.Skeleton.Path` (TsScrollPage composes one since U-KIT-SKEL).
  - `TsFieldNavBar` fixture: 4 Premium-light reds, old (already red in U-KIT-MOTION-1): find the cause, fix at owner.
  - **Decided by the developer 23 Dec (after the build):** (a) Playful: a toggle button that is ON (the filter) draws a thicker line than at rest — fix in `TsIconButton`'s on state (all toggle buttons), then the TsFieldNavBar Field test goes green as written; (b) the veil under the path history list (`PathListView`) is darker so the page text no longer reads through the glass rows and Cancel — fix at the kit's veil owner (token/kit part), so every veiled panel gets it; prints of the path list over the Media item page in 4 looks.
  - Playful dark On tap scroll: kind labels (Then & now, Gallery, 3D, 360°) are cream on parchment, low contrast (`TestEvidence/rounds/U-KIT-SKEL/ontap_sheet.jpg`) → the scroll's ink at its kit owner (Nav.uss panel sub-row scroll layout), ≥ 4.5:1.
- Restrictions: Unity one owner; Unity open → never checkout; never touch others' files (CardMenuOverlay.cs, NavBarRuleTests.cs, PoiEditor tests); changed files in a lint baseline → clear them or `Baseline: kept <file> — <reason>`. Size limits are warnings.

Baseline: kept TileStories/Assets/Framework/AppShell/Runtime/Explore/Screen/Explore.uss — its `.xp` column block: Explore is a domain page until U-CL-SHELL moves it onto a kit skeleton
Baseline: kept TileStories/Assets/Framework/AppShell/Runtime/Explore/Screen/ExploreView.cs — class ExploreView (domain UI class): U-CL-SHELL
Baseline: kept TileStories/Assets/Framework/AppShell/Runtime/Onboarding/Screen/EntryPageView.cs — class EntryPageView and `--ts-stagger`: the onboarding restyle (finding 29 look lines), U-CL-SHELL
Baseline: kept TileStories/Assets/Framework/AppShell/Runtime/Onboarding/Screen/ScanFrameView.cs — class ScanFrameView: U-CL-SHELL
Baseline: kept TileStories/Assets/Framework/Find/Runtime/Screen/Minimap/MinimapView.cs — `TsSurface.Wear` glass: finding 16, Find's round
Baseline: kept TileStories/Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanelView.cs — `--ts-link-line` and the class: finding 22, the Guide look round
Baseline: kept TileStories/Assets/Framework/Guide/Runtime/Mascot/Screen/AzuOnCardView.cs — `--ts-glass-shadow`, `--ts-wall-mark`: finding 22, the Guide look round
Baseline: kept TileStories/Assets/Framework/Guide/Runtime/Tour/Screen/GuideCardStrip.cs — class GuideCardStrip: finding 22, the Guide look round
Baseline: kept TileStories/Assets/Framework/Media/Runtime/Page/MediaGalleryPage.cs — `_reduceMotion` is finding 3 (U-CL-CARD-1, the card's flag); `--ts-media-strip-tile` a theme name for the token rename
Baseline: kept TileStories/Assets/Framework/Media/Runtime/Page/MediaItemPage.cs — `--ts-media-stage-tallest`: an off-prefix theme name, the token rename / U-KIT-ITEM
Baseline: kept TileStories/Assets/Framework/Media/Runtime/Page/Pieces/ModelPiece.cs — `--ts-media-model-aspect`, `--ts-media-part-fade`: off-prefix theme names, the token rename / U-KIT-ITEM
Baseline: kept TileStories/Assets/Framework/Media/Runtime/Page/Pieces/PanoramaPiece.cs — `--ts-media-pano-aspect`: off-prefix theme name, the token rename / U-KIT-ITEM
Baseline: kept TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs — its import list names every off-prefix token; `--ts-path-fade-width` removed this round; the rest is the off-prefix token rename
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset — the whole theme table; `--ts-path-fade-width` removed this round; the rest is the off-prefix token rename
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss — generated from the theme asset; `--ts-path-fade-width` removed this round; the rest is the off-prefix token rename
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss — 51 off-prefix nav/sub-row token names: the token rename; this round only adds the scroll ink rule
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs — `--ts-fade-strip`: off-prefix kit token name, the token rename
Baseline: kept TileStories/Assets/Framework/Services/Tests/PlayMode/TsFieldNavBarTests.cs — `--ts-navbar-hi-size` is the kit token rename's (token_lint baseline owner); the test no longer names it
Baseline: kept TileStories/Assets/Framework/Wall/Runtime/Panel/World/AzuWorldView.cs — `WorldShowFrameRule.Project` x3: finding 25, U-WC2
Baseline: kept TileStories/Assets/Framework/Wall/Runtime/Panel/World/ChosenPlaceGuide.cs — `WorldShowFrameRule.Project`: finding 25, U-WC2
Baseline: kept TileStories/Assets/Framework/Wall/Runtime/Panel/World/WallPanelView.cs — `--ts-wall-panel-halo`, `--ts-wall-panel-line`: off-prefix world tokens, U-WC2

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | findings 12, 19, 23, 28, 29 motion reads go through `UiMotion.Of`; their baseline lines gone | test: MotionGateGuardTests | green, list shrinks | done |
| 2 | code | findings 13, 17, 20 taps via `TsTap`; 29 ExploreView plain button → kit row | run: python tools/kit_lint.py | 0 problems, baseline shrinks | done |
| 3 | code | finding 14 scroll via `TsScroll` (+ `TsScroll.Drag` for MainScreenHost) | run: python tools/kit_lint.py | 0 problems | done |
| 4 | design | touched pages look the same before/after in 4 looks (Media item, Guide panel/strip, On tap, zoom, time control, onboarding, main screen) | img: TestEvidence/rounds/U-GLOBALS-S/sheet.jpg | same, except row 7 | done |
| 5 | code | `--ts-path-fade-width` gone; MediaGalleryMount uses the skeleton path | test: AppPathSceneTests | green | done |
| 6 | code | Guide show target opens the target image; TsFieldNavBar reds fixed with cause written | test: ShowPathSceneTests | green | blocked: show target green (bug not reproduced). TsFieldNavBar cause: stale asserts on the old kit model (faces via TsVolume; Playful round discs drawn by the brush as a Box of half-size radius, AT-93; Premium frame child empty; hi 48, NB-101) — updated, 3 of 4 tests green (playmode_6_navbar.xml); left red: Playful filter on = same line weight as at rest (1.4 = 1.4) → decided 23 Dec: thicker when on (`TsIconButton`) |
| 7 | design | Playful dark scroll labels readable ≥ 4.5:1 | img: TestEvidence/rounds/U-GLOBALS-S/ontap_scroll.jpg | readable, 4 looks | done |
| 8 | code | fixtures of touched domains green (Media gallery/item, Guide, OnTap, TsFieldNavBar, onboarding) | test: OnTapSceneTests | green | blocked: all touched fixtures green (playmode_5.xml) except TsFieldNavBar Field test (row 6) and GuidePanelPlaces ask line x2: cause 22d9fe8 (U-CL GUIDE, 18 Dec) forces the short line on the Card place, test (DC-104) not updated → U-CL-GUIDE |
| 12 | design | path list veil darker (kit owner); toggle-on thicker line in Playful | img: TestEvidence/rounds/U-GLOBALS-S/veil_toggle.jpg | page text no longer reads through the list; on ≠ rest line, 4 looks | todo |
| 9 | data | — | n/a: no data change |  | done |
| 10 | settings | — | n/a: motion through the gate, no new key |  | done |
| 11 | editor | — | n/a: no Editor row changes |  | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
