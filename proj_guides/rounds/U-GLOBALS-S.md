# U-GLOBALS-S · app-tab · client pages use the global owners (motion gate, TsTap, TsScroll, kit buttons)
Size: M
Stage: build (the developer's rule 22 Dec: skeletons and kit parts carry everything; Unity priority)
Base: cce1399
Paths: TileStories/Assets/Framework/AppShell/**; TileStories/Assets/Framework/Guide/**; TileStories/Assets/Framework/Wall/**; TileStories/Assets/Framework/Onboarding/**; TileStories/Assets/Framework/Services/Runtime/Ui/**; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/TestKit/**; TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs; tools/kit_lint.baseline; tools/token_lint.baseline; proj_guides/domains/app-tab/valores.md; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/_app-tab.md; TestEvidence/rounds/U-GLOBALS-S/*
Model: Opus, medium

Goal: every S finding outside the Card in the kit audit is closed at its owner, so no client page reads motion, taps, scrolls or draws plain buttons by itself. Each fixed file leaves `kit_lint.baseline` (or gets `Baseline: kept <file> — <reason>`). Plus the small follow-ups listed below.
Replaces: the pages' own `ThemeController.Motion` / `UiMotion.MotionNow` / `ReduceCut` reads, own click handlers, hand scroll writes and plain UXML buttons.
Out: Card findings (U-CL-CARD-1..3); no new kit part (if one is missing, stop and ask in the report); no look change except where a finding says so (prints before = after otherwise).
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
  - Playful dark On tap scroll: kind labels (Then & now, Gallery, 3D, 360°) are cream on parchment, low contrast (`TestEvidence/rounds/U-KIT-SKEL/ontap_sheet.jpg`) → the scroll's ink at its kit owner (Nav.uss panel sub-row scroll layout), ≥ 4.5:1.
- Restrictions: Unity one owner; Unity open → never checkout; never touch others' files (CardMenuOverlay.cs, NavBarRuleTests.cs, PoiEditor tests); changed files in a lint baseline → clear them or `Baseline: kept <file> — <reason>`. Size limits are warnings.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | findings 12, 19, 23, 28, 29 motion reads go through `UiMotion.Of`; their baseline lines gone | test: MotionGateGuardTests | green, list shrinks | open: no results newer than the code in TestEvidence/rounds/U-GLOBALS-S |
| 2 | code | findings 13, 17, 20 taps via `TsTap`; 26, 28, 29 plain buttons → kit buttons | run: python tools/kit_lint.py | 0 problems, baseline shrinks | done |
| 3 | code | finding 14 and 30 scroll via `TsScroll`; 30 notice via `TsNotice` Stack | run: python tools/kit_lint.py | 0 problems | done |
| 4 | design | touched pages look the same before/after in 4 looks (Media item, Guide panel/strip, On tap, zoom, time control, onboarding, main screen) | img: TestEvidence/rounds/U-GLOBALS-S/sheet.jpg | same, except row 7 | open: missing TestEvidence/rounds/U-GLOBALS-S/sheet.jpg |
| 5 | code | `--ts-path-fade-width` gone; MediaGalleryMount uses the skeleton path | test: AppPathSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-GLOBALS-S |
| 6 | code | Guide show target opens the target image; TsFieldNavBar reds fixed with cause written | test: ShowPathSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-GLOBALS-S |
| 7 | design | Playful dark scroll labels readable ≥ 4.5:1 | img: TestEvidence/rounds/U-GLOBALS-S/ontap_scroll.jpg | readable, 4 looks | open: missing TestEvidence/rounds/U-GLOBALS-S/ontap_scroll.jpg |
| 8 | code | fixtures of touched domains green (Media gallery/item, Guide, OnTap, TsFieldNavBar, onboarding) | test: OnTapSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-GLOBALS-S |
| 9 | data | — | n/a: no data change |  | done |
| 10 | settings | — | n/a: motion through the gate, no new key |  | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
