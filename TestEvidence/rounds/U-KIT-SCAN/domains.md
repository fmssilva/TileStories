# U-KIT-SCAN · every domain and screen: kit use vs own UI and own motion (acceptance 3)

Base c01026e, read only. Paths under `TileStories/Assets/Framework/` (Apps: `TileStories/Assets/Apps/`). Runtime files only (no Tests, Editor, Dev, DevTools).

How it was counted (a script, re-runnable from the report's method; numbers are counts, not judgements):
- **UI files** = runtime .cs files that use `UnityEngine.UIElements`.
- **kit refs / parts** = mentions of the 91 kit.md part names in those files / how many different parts.
- **raw new** = `new VisualElement|Label|Button|Image|ScrollView|TextField|Toggle|Slider(` — includes plain layout boxes, so it is a ceiling of own UI, not a count of copies.
- **guards** = today's allowances in `TestKit/EditMode/Guards/KitUseAllowances.cs` (`ByGuard`; shrink-only, each owned by a U-CL area round A1..A14): G-L raw Label/TextField (own text), G-C look written from C#, G-P own Painter2D, G-H a head outside TsTopBar. This is the sharpest «own UI» measure the project already enforces.
- **USS** = own sheets / own blocks (not `ts-`/`unity-`) / `transition` rules. **ts-camouflage** = `ts-*` blocks in a domain sheet that the kit does not own (kit_lint §9 skips every `ts-` block, so these escape the domain-UI check).
- **own motion** = files with `schedule…Every`, `style.opacity|translate|scale|rotate =` or own USS transitions; **engine** = calls to `UiEffects`/`UiMotion`; **cues** = `UiEffects.Feedback`/`UiCueService` calls; **router** = `Visit/Keep/ReturnTo/ClosePath/PageReturned/BeginGuide`.

## 1. Table, all domains

| domain | screens (folders) | UI files | kit refs / parts | raw new | guards G-L/C/P/H (files; round) | own USS: sheets/blocks/transitions; ts-camouflage | own motion files | engine | cues | router | Reduce source | domain doc |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| AppShell | Onboarding/Screen (Start, Hello, Choose, Consent, Privacy, Entry pages, Camera, ScanFrame), Main (AR screen chrome, ArPop, GuidePanelHost), Notices (SystemNoticeDock), Explore/Screen, Router (AppScreensHost) | 22 | 163 / 30 | 20 | 0/6/0/3 (6; A1, A2) | 7 / 12 / 10 (all in `Onboarding/Screen/Camera.uss`); `ts-tilt-a..d` (Choose.uss) | 6: `Main/MainScreenHost.cs`, `Main/ArPopHost.cs`, `AppGlassHost.cs`, `Onboarding/Screen/CameraPageView.cs`, `Router/AppScreensHost.cs`, `Camera.uss` | 21 (enter_panel ×3 hosts; UiMotion fade/exit on screens and entry pages) | 0 | 10 (only `AppMediaHost` = Media's bridge) | `ThemeController.Motion` ×5 files | none under `proj_guides/domains/` (Editor 1.3.x) |
| Card | Sheet/Screen (sheet, takeover = PageView, full view, open section, rim light, show mark), Navigation/Screen (nav bar, pager, family/next-up/progress navs), Blocks (38 UI files, 9 sheets), Elements (composed rows), ArPlacement | 108 | 180 / 30 | 408 (Blocks 271, Navigation 51, Sheet 47, Elements 31) | **129/64/0/15 (61 files; A6-A11)** | 15 / 75 / 21; **`ts-el-*` ×17 + `ts-composed`, `ts-page-foot`, `ts-card`, `ts-card-time-chip`** (`Elements/Components.uss`, `ElementTokens.uss`, `Sheet/Screen/CardTokens.uss`, `PoiCard.uss`) | 20 incl. `Elements/ElementMotion.cs` (rows enter on scroll), `Navigation/Screen/CardPagerView.cs` (pager translate), `Blocks/About/HeaderBlockView.cs` (11 hits), `Sheet/Screen/CardShowMark.cs` (11), `PoiCard.uss` (14 transitions) | 1 (`UiEffects.Press` in `Blocks/Media/GalleryMediaLook.cs`; plus `OpenFromOriginWhenLaidOut` in `Sheet/Screen/CardFullViewOpener.cs`) | 0 | 9 (`CardPath.cs`, `CardFullViewOpener.cs`) | its own `container.reduce_motion` OR profile (`CardContextBuilder.cs:38`, `PoiCardHost.cs:382`) | `detail-card/` (`_todo.md`, screens) |
| Media | Page (gallery, item page = PageView, item panel, timeline, filter bar), Page/Pieces (picture, video, audio, 3D, 360, floating video) | 19 | **269 / 43** | 43 | 0/0/0/3 (2; A4) | 2 / 13 / 6; `ts-text` (`Page/MediaPage.uss`) | 8: `Page/MediaTileMotion.cs` (play in view), `Page/MediaItemPanel.cs` (own scroll glide, no Reduce gate), `Page/MediaItemPage.cs`, `Pieces/ModelPiece.cs`, `Pieces/PanoramaPiece.cs`, `Pieces/FloatingVideo.cs`, 2 sheets | 0 | 0 | 0 (its path lives in AppShell `AppMediaHost.cs`) | card's switch (gallery) + `ThemeController.Motion` (item page, 3D, 360) | `media/_media.md` |
| Wall | OnTap/World (OnTapView, OnTapHost), Panel/World (WallPanelView, WorldLayer, AzuWorldView, ChosenPlaceGuide), Session/Screen (ArStatusPanelView), Zoom/Screen (ZoomControlView + UXML) | 9 | 74 / 18 | 21 | 0/5/1/2 (4; A2, A12) | 4 / 2 / 0; `ts-ontap`, `ts-wall-panel`, `ts-zoom-control`; 1 UXML | 3: `OnTap/World/OnTapView.cs` (8), `OnTap/World/OnTapHost.cs`, `Panel/World/AzuWorldView.cs` | 5 (enter_panel/leave, enter_list for balloon buttons) | 0 | 0 | `ThemeController.Motion` ×4 files | `ontap/_todo.md`, `world-container/` |
| Guide | Ask/Screen (GuidePanelView), Mascot/Screen (AzuOnCard, MascotJump, MascotFigure, GuideCapsule), Tour/Screen (GuideCardStrip, GuideOptionsSheet, GuideMiniFace, TourCaption) | 13 | 101 / 20 | 5 | 1/5/4/2 (4; A3) | 5 / 6 / 0; `ts-guide-cap`, `ts-guide-root`, `ts-mascot` | 2: `Mascot/Screen/AzuOnCardView.cs`, `Mascot/Screen/MascotJumpView.cs` | 1 (`MotionNow` in `Tour/GuideTourHost.cs`) | 0 | 4 (BeginGuide/EndGuide only) | `ThemeController.Motion` ×2 | none (`proj_guides/_6.10_Guide_Kit`) |
| Find | Screen (SearchOverlayView, SearchUIHost, ResultsListView, FilterTrayView, MinimapView, ViewModeControl) | 6 | 17 / 7 | 23 | 2/7/0/2 (4; A14) | 1 / **26** / 0 | 1: `Screen/Minimap/MinimapView.cs` | 0 | 0 | **0** (results/search are no path page) | none | `search-games/_todo.md` (nav pictures only) |
| WallTime | Control/Screen (TimeControlView) | 1 | **0 / 0** | 12 | 2/0/0/0 (1; A13) | 1 / 0 / 0; **`ts-time`, `ts-time-entry`, `ts-time-root`** | 1: `Control/Screen/TimeControlView.cs` | 0 (`MotionNow` in `State/WallTimeHost.cs`, a non-UI file) | 0 | 0 | MotionRule (host) | none |
| Apps/LivingRoom | `Scripts/SizeComparison/SizeComparisonBlockView.cs` (a wall's own block) | 1 | 0 / 0 | 7 | 2/0/0/0 (1; A11) | 1 / 1 / 0 | 0 | 0 | 0 | 0 | — | — |
| Geo, Feedback | no UI file (Feedback: engine + rules; Geo: records) | 0 | — | — | — | — | — | — | — | — | — | none |
| Album, Games, Stories, Routes, SharedPlay | no asm; only interface words (`Runtime/Words`) | 0 | — | — | — | — | — | — | — | — | — | none |
| PoiEditor (runtime side) | none: the folder holds `Editor/` + `EditorIndex.json` only; its phone preview (`Editor/Top/PhonePreview.cs`) sets a stand-in `ReduceMotion` | 0 | — | — | — | — | — | — | — | — | — | — |
| Services (the kit itself, for scale) | Ui/Components, Ui/Path, Ui/Screens, Ui/Packs, Ui/Effects | — | — | — | G-K 6, G-T 9 (5 files; A1, A5, A6) | — | — | — | — | — | — | `app-tab/` |

Kit-use guard totals by domain (allowances, so the debt each area round has to bring to 0): **Card 208 over 61 files** · Find 11 · Guide 12 · AppShell 9 · Wall 8 · Media 3 · WallTime 2 · LivingRoom 2.

## 2. Domain UI classes (kit_lint §9 baseline, `tools/kit_lint.baseline`)
27 C# classes + 159 USS blocks + 1 UXML are today's grandfathered domain UI. C# classes (each a copy candidate of a kit part named in brackets where kit.md has one):
- Card `Elements/`: CalloutElement, CarouselElement (no kit carousel), DividerElement [TsDivider], LineElement, ListElement [TsList], PageFootView, PictureElement [TsMediaFrame], PicturePairElement [TsCompare?], ProseElement [TsText], PullQuoteElement, SpacerElement, VideoElement.
- AppShell: ExploreView, SystemNoticeDock [TsNotice stack], EntryPageView, EntryPreview, ScanFrameView [TsShowFrame?], StartView.
- Guide: GuidePanelView, AzuOnCardView, GuideCapsule, MascotFigureView, MascotJumpView, GuideCardStrip [TsItemBar?], GuideOptionsSheet [TsSheet + TsChoice], TourCaption.
- Wall: OnTapView; `Zoom/Screen/ZoomControlView.uxml`.
(«[X?]» = a name or role overlap read from kit.md, not checked against the mockups; the area round decides.)

## 3. Screens per domain: what is kit, what is own (the largest)

| screen | file | kit | own | motion |
|---|---|---|---|---|
| Card header block | `Card/Runtime/Blocks/About/HeaderBlockView.cs` | 4 kit refs | raw 16, G-L 5, G-C 8, G-H 2 | own (11 hits), card's reduce switch |
| Card hotspot image | `Card/Runtime/Blocks/Media/HotspotImageBlockView.cs` | 0 | raw 13, G-L 4 | — |
| Card knowledge check | `Card/Runtime/Blocks/Play/KnowledgeCheckBlockView.cs` | 3 | raw 15, G-L 7 | own (2); **no «wrong»/«collect» cue** although UiCueRule names them for a wrong answer and a reward |
| Card nav bar | `Card/Runtime/Navigation/Screen/NavBarView.cs`, `NavItems.cs` | TsNavBar | NavItems raw 12, G-L 4, G-H 2 | TsNavBar slide gated by the card switch |
| Card pager | `Card/Runtime/Navigation/Screen/CardPagerView.cs` | — | own translate + `.card-pager--settling` transitions | own carousel turn (not `UiEffects.Turn`) |
| Card composed rows | `Card/Runtime/Elements/*` + `ElementMotion.cs` | 2 | 12 domain UI classes, `ts-el-*` blocks | rows enter on scroll (own enter_list) |
| Media item page | `Media/Runtime/Page/MediaItemPanel.cs` | 92 kit refs | raw 17 | own scroll glide 300 ms, ungated |
| Media gallery | `Media/Runtime/Page/MediaGalleryPage.cs` | 37 | raw 3 | grid fade in its own sheet; tiles' play-in-view `MediaTileMotion.cs` |
| On tap | `Wall/Runtime/OnTap/World/OnTapView.cs` | 33 | raw 12, G-C 2, G-P 1 | engine enter_panel/enter_list + 8 own move hits |
| Time control | `WallTime/Runtime/Control/Screen/TimeControlView.cs` | **0** | raw 12, own `ts-time*` blocks | own sweep (host clock) |
| Find results / filter tray | `Find/Runtime/Screen/Results/ResultsListView.cs`, `Filter/FilterTrayView.cs` | 3 / 1 | raw 5 / 7, 26 own USS blocks in one sheet | none |
| Onboarding camera | `AppShell/Runtime/Onboarding/Screen/CameraPageView.cs` + `Camera.uss` | 11 | raw 5, G-C 1 | 10 own USS transitions (marker, tag, scan frame) |
| Guide panel | `Guide/Runtime/Ask/Screen/GuidePanelView.cs` | 26 | raw 2, G-H 2 | opened by AppShell `GuidePanelHost` (enter_panel) |

## 4. Sub-domains not yet reviewed (the developer's «há mais algum subdomínio?»)
App tab nodes in `PoiEditor/EditorIndex.json` (1.x) against `proj_guides/domains/app-tab/_app-tab.md` (16 sections: surfaces … small parts) and the domain folders under `proj_guides/domains/`:

| sub-domain | Editor node | code | domain doc / review | owner of the review |
|---|---|---|---|---|
| **Effects and motion** (roles, presets, origin zoom, carousel, parallax, celebrate) | 1.2.7 | `Services/Runtime/Ui/Effects`, `Ui/Motion`, `Rules/Effects`, `Rules/Motion` | no section in `_app-tab.md`; this report is the first audit | App tab lead (kit) |
| **Sound and haptics** (cues) | 1.4 | `Services/Runtime/Ui/Cues`, `Rules/Cues`, AppShell `Haptics/` | none; 4 of 8 cues have no runtime caller (motion.md §0) | App tab lead |
| **In the world** (world container) | **1.2.8** (`_world-container.md` §8 G2 still says «nó 1.2.11» — a stale number) | `Wall/Runtime/Panel/World/*` (WallPanelView, WorldLayer, IWallPanelContent), `Wall/Runtime/Rules/World/*`; only its 2D pieces are kit parts (FullBalloonView, EdgeIndicatorView) | `world-container/` has a full plan (W0-W10) but the container itself is **not a kit.md part**: a client (On tap, card on wall, Azu) cannot find it in kit.md | App tab lead + Wall (container code) |
| **Page skeletons and the path** | 1.2.6 | `Ui/Screens/PageView.cs`, `Ui/Path/*`, router | `navbar/_navbar.md` holds NB-60..84; no App tab section; state.md here | App tab lead |
| Media kit | 1.2.9 | kit Media parts + Media domain | `media/_media.md` | Media lead |
| Screens: Start and first run, Settings and You, Main AR screen, Explore, Find | 1.3.2-1.3.7 | AppShell, Find | **no domain doc** for onboarding/AppShell screens or Find (only `search-games/_todo.md` with 5 nav pictures); `settings/settings_ontology.md` is an ontology, not a screen plan; Settings/You/Downloads views do not exist in Unity (ontology «Faltas») | Architect (open a domain lead) |
| Together, After the visit (What next, Capture and share, Album), Feedback, Policy | 1.7-1.9 | Feedback asm; Album/SharedPlay no asm | none | later rounds (M8-M13) |
| Guide screens (panel, mini, conversation, choice cards) | 7.x + App 1.2.5 sections 10-13 | Guide | `_app-tab.md` §10-13 cover their look; no Guide domain doc under `proj_guides/domains/` | Guide lead |
| Time control | WallTime | `WallTime/Runtime/Control/Screen` | none; 0 kit parts used | WallTime / area round A13 |

## 5. The same kit parts composed by hand in 2+ domain files (copies a kit part should absorb)
Method: for each domain runtime .cs, each method body's set of kit types built with `new` (91 kit.md names); a set of ≥2 types seen in ≥2 files. Then each hit was opened and kept only when the files build the same thing. Skipped: TsPointMarker + TsShowFrame in Media's `PicturePiece`/`ModelPiece`/`PanoramaPiece` (moving to one kit part in U-MD-B1-FIX; it also shows here as TsPanel + TsPointMarker in `MediaItemPanel.cs` + `PanoramaPiece.cs`).

| # | composed by hand | files | it should become |
|---|---|---|---|
| C1 | a play/pause key + a time bar (+ the time words) | `Card/Runtime/Audio/Screen/CardMiniFace.cs:99, 111` (TsIconButton «play» + TsProgress «time»); `Media/Runtime/Page/Pieces/FloatingVideo.cs:44-54` (TsIconButton play/pause + TsProgress bar + TsText time + close); `Guide/Runtime/Tour/Screen/GuideOptionsSheet.cs:51` (TsProgress bar beside its keys) | **TsTransport** with its time bar (TsProgress «time» shape already has the two clocks): one «player strip» — keys + bar + clocks — instead of three |
| C2 | an icon in a disc + a title + a line | `AppShell/Runtime/Explore/Screen/ExploreView.cs:35-46` (the camera row: own Button + disc + 2 TsText); `AppShell/Runtime/Onboarding/Screen/ConsentView.cs:166-178` (`Line()`: disc + TsIcon + TsText) | **TsListRow** (leading icon, words, line, trailing) — the Explore row also gets the tap base (motion.md F7) |
| C3 | a status disc with its badge + eyebrow + heading | `Wall/Runtime/Session/Screen/ArStatusPanelView.cs:44-54` (disc + TsIcon «ar» + TsStatusDot corner + 2 TsText) | **TsStatusRow** («the state's disc with its status badge…») — one file today, but the kit part exists, so it is a copy |
| C4 | an empty / «soon» state: illustration + words + way on | `Media/Runtime/Page/MediaGalleryPage.cs:110-112` (TsEmptyState + a TsIllustration added by hand into it); `Media/Runtime/Page/MediaItemPage.cs:453-465` (TsIllustration on the stage + the words through `Panel.ShowSoon`); `AppShell/Runtime/Onboarding/Screen/CameraPageView.cs:91-99` (TsIllustration «camera-off» + 2 TsText + buttons) | **TsEmptyState** bringing its own illustration (a Kind option: azulejo, effect, camera-off) — callers stop adding it |
| C5 | a page head + a scroller (+ dots) built without a skeleton | `Media/Runtime/Page/MediaGalleryPage.cs` (TsTopBar + TsScroll + TsDots); `AppShell/Runtime/Onboarding/Screen/EntryPageView.cs` (TsTopBar + TsScroll + TsDots); `AppShell/Runtime/Explore/Screen/ExploreView.cs` (TsTopBar + words) | an **L5 skeleton**: PageView (or a «scroll page» form of it) — and then the path state (state.md) and the origin zoom (F1) reach these pages too |
| C6 | a text field + its own send/mic key beside it | `Guide/Runtime/Tour/Screen/GuideOptionsSheet.cs:73-82` (TsField «text» + a TsIconButton «mic» added next to it) while `Guide/Runtime/Ask/Screen/GuidePanelView.cs:126-140` and `Find/Runtime/Screen/Search/SearchOverlayView.cs:51` use the kit's tools (`MicPressed`, `AddTool`) | **TsField**'s own tools (`AddAskTools` / `AddTool`, `Services/Runtime/Ui/Components/Fields/TsField.cs:183, 224`) |

Pairs found and dropped as no copy: TsIcon + TsText (7 files) and TsIconButton + TsText (5) — glue of unrelated rows; TsListRow + TsText (4) — a row plus a page's own heading.

### A guard that would catch it (proposal; owner: TestKit `Guards/` + mirror in `tools/kit_lint.py` §10)
- **Rule (CompositionGuard):** per domain runtime file, per method, the set of kit types built with `new`. A set is a *signature* when it has ≥ 3 types, or ≥ 2 types with one L4/L5 part (levels from kit.md / KitUseGuardSpec). A signature seen in ≥ 2 domain files that is not in a shrink-only baseline = red, naming the files and the parts; a round may allow one by name («Composition allowed: A+B»), as §9 does.
- **Today's count** with that rule: 9 signatures from the L4 rule + 4 from the ≥3 rule (overlapping), i.e. C1-C5 plus 3 dropped pairs (TsListRow + TsText; TsScroll + TsText; TsText + TsTopBar, the last two being C5 again) → the baseline starts at ~10 lines.
- **False positives:** atoms glue everything (TsIcon, TsText, TsIconButton, TsButton: 5-7 files each) → atoms alone never form a signature; a page head (TsTopBar + TsScroll) is legitimate inside a skeleton → the kit's own files and the L5 skeletons are out of scope; two unrelated rows in one long method share a set → per-method, not per-file, and a human keeps the baseline. Expect 1-3 such lines a month.
- **False negatives:** a copy split over helper methods (`CameraPageView`'s `El/Text/Button` wrappers hide `new`), or built with raw `VisualElement` + classes (C2/C3 make the disc by hand) — the existing G-L/G-C ratchets and §9 still catch those; the composition guard only adds «same kit parts, twice».
