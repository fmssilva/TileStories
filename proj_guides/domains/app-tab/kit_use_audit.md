# U-KIT-USE-AUDIT · local look and structure that should be kit (27 Dec 2026)

The rule: client pages only call kit skeletons and components, with no look arguments (`proj_guides/__AI_worker.md` §3); a kit part uses the biggest kit part that fits, down to tokens.
Scope: `TileStories/Assets/Framework/<Domain>/Runtime` (+ .uss/.uxml) for Card, Media, Wall, WallTime, Guide, Find, AppShell,
PoiEditor, World container (`Wall/Runtime/Panel/World`, `Wall/Runtime/Rules/World`). Read-only on code; no Unity.
Paths below are under `Assets/Framework/<Domain>/Runtime/` unless they say otherwise.

Signals used:
- `python tools/kit_lint.py`: 0 problems, 518 known. `python tools/token_lint.py`: 0 problems (896 off-prefix names baselined).
- `tools/kit_lint.baseline`, client-domain lines by rule: Card 360 (§8 179, §9 104, §11 38, §12 19, §13 11, §10 4, §7 2, §21 1, §22 1);
  AppShell 51 (§8 29, §9 20, §7 1, §21 1); Find 40 (§9 26, §8 9, §11 4, §7 1); Guide 18 (§9 13, §8 5); WallTime 14 (§8 12, §7 1, §11 1);
  Wall 10 (§8 8, §9 2); World 8 (§8 7, §7 1); Media 3 (§9 2, §12 1). Out of scope: Services 8 (kit itself), Apps/LivingRoom 7.
- Greps beyond the guards: new element trees, raw px / colours in .uss, `new Color`, own drag / capture, own `schedule.Execute` /
  coroutine timing, own long-press timers, Painter2D, LineRenderer, sorting orders, depth offsets. kit_lint does not read raw px in
  domain .uss, domain-local token sheets, or icon drawing names inside a dictionary: those rows are «new».
- PoiEditor has no `Runtime` folder (Editor window only): no rows.

Size: S = one file, a swap to an existing part; M = several files or a part's wiring; L = a structural move or a whole .uss family.

## Card

| # | file:line | what is local | kit owner | size | baselined / new |
|---|---|---|---|---|---|
| C1 | Sheet/Screen/PoiCardSheetView.cs:176, PoiCard.uss:9 | the card's own sheet: stops, drag (kit `SheetMotion` wired by hand), surface, 19 domain blocks, own glass (PoiCard.uss:25) | TsSheet | L | done U-CL-CARD-SHEET: TsSheet stops form (§22, sheet §8 lines and `.poi-card-layer` off); kept: the paper colour `--ts-glass-sheet` (§7, not the one glass: the kit refuses it) and content §8/§9 → U-CL-CARD-3 |
| C2 | Sheet/Screen/PoiCardHost.cs:118, PoiCardSheetView.cs:162, TakeoverView.cs:21 | Escape read by the card; inner Back chain (NavBackRule → Takeover.GoBack) | router / PathPage | M | §10 ×4 (U-CL-CARD-MOTION) |
| C3 | BlockStackView.cs:247, BlockFullView.cs:27, PoiCardSheetView.cs:388, PoiCardHost.cs:403 | plain ScrollView, offset by hand, scroll restored over two ticks | TsScroll; PathPage Capture/Restore | M | done U-CL-CARD-SHEET: TsScroll + `TsScroll.Place`; rebind and Restore through CardPath's ScrollPart, no timer |
| C4 | 14 files: ElementMotion.cs:10, HeaderBlockView.cs:49, CardContextBuilder.cs:38, Data/CardConfigData.cs:59, CardPagerView.cs:49, OpenSectionView.cs:63 … | the card's own ReduceMotion flag, fed by the wall data | UiMotion.Of | M | §12 ×19 (U-CL-CARD-MOTION) |
| C5 | Navigation/Screen/NavController.cs:240, CardChromeView.cs:45, Blocks/Stories/DialogueBlockView.cs:164, Sheet/Screen/CardShowMark.cs:209 | own glide `Every(16)` / ScrollTo | TsScroll.GlideTo | S | done U-CL-CARD-SHEET for CardChromeView (GlideTo seconds) and DialogueBlockView (`TsScroll.Reveal`); kept: NavController (its jump holds the landing after the glide: GlideTo has no hold) → U-CL-CARD-MOTION; CardShowMark → done U-CL-CARD-WORLD (`TsScroll.RevealAcross`; zoom via `HelperZoom.Glide`) |
| C6 | Navigation/Screen/CardPagerView.cs:176, :279 | own page-turn settle timer and inset poll | TsScroll.GlideTo (paged) | M | new (flag part in §12) |
| C7 | Sheet/Screen/SwipeGrab.cs:55 (used by KnowledgeCheck, Carousel, CardPager, NavStrip, BlockFullView, PoiCardSheetView) | the card's own one-finger swipe owner: slop, late capture, hand-off | kit gap: gesture part | M | done U-KIT-GESTURE (`Gesture.Swipe`, SwipeGrab in `Services/Runtime/Gestures`) |
| C8 | Sheet/Screen/ZoomPanSurface.cs:42 | own pinch / pan frame (kit PinchRule, local gesture) | kit gap: gesture part, zoom-pan form | M | done U-KIT-GESTURE (`Gesture.Pinch` = PinchPan) |
| C9 | Blocks/Guides/AudioScrubber.cs:40 | own scrub bar: track, fill, knob, capture | TsProgress (time shape, seek drag) | S | new · B2 (U-CL-CARD-3): moved to B3 with VideoPanel (both share AudioScrubber and Guides.uss) · B3b1: AudioScrubber deleted; AudioGuide and VideoPanel use TsProgress time with the new ShowPlayed / Sought / Seeking (kit, demo row); Guides.uss emptied |
| C10 | Blocks/Media/PreviewBlockView.cs:243, :266 (+ ModelTurntableBlockView.cs:50, PanoramaBlockView.cs:80) | own drag and auto-move tick for 3D / 360 previews | gesture part + UiMotion; TsStage | M | done U-KIT-GESTURE (`Gesture.Pinch`; auto-move through `UiMotion.Plays(AutoSpin)`, also off under Calm) |
| C11 | Elements/ElementMotion.cs:61 | own row-reveal driver `Every(16)` | UiMotion.Enter / Of | M | new (its flag in §12) |
| C12 | Sheet/Screen/Light/RimLightView.cs:85 | own rim-light layer, fade and move timing | kit gap: reading light (near TsHalo / TsLight) | M | new |
| C13 | Sheet/Screen/CardShowMark.cs:14 | own show frame, bar breath `Every(16)`, zoom ease, drag | Helpers.Show(Highlight) | M | done U-CL-CARD-WORLD: Helpers forms corners/bar/ring + Follow/Clip + HelperZoom (pinch, Ctrl+wheel handed back); CardShowMark asks one Helpers.Show; baseline lines gone |
| C14 | ActionsBlockView.cs:83, Rules/Blocks/ActionsRule.cs:58, PlaceInArBlockView.cs:35, ShowOnWallBlockView.cs:42, NavContentsBlockView.cs:269, CollectBlockView.cs:73, StoryChaptersBlockView.cs:160, RelatedBlockView.cs:60, TodayMapBlockView.cs:67, WallLocatorBlockView.cs:220, Elements/PageFootView.cs:29, NextUpNavView.cs:57, ProgressMapNavView.cs:103 | plain Buttons | TsButton | M | §11 (U-CL-CARD-3) · B1 (U-CL-CARD-3): ActionsBlockView → TsIconButton circles in a TsGrid, tonal / CTA TsButton; the rest in B2/B3 · B2: Collect add, StoryChapters prev/next → TsButton (pager) · B3a: PlaceInAr, ShowOnWall → TsButton Hug (new option); WallLocator neighbours TsChip in TsGrid(2); NavContents rows → TsListRow (Tapped) |
| C15 | Blocks/Guides/AudioGuideBlockView.cs:52, Blocks/Media/VideoBlockView.cs:59, VideoPanel.cs:57, :154 | own transport keys; chapter buttons | TsTransport; TsListRow | M | §11 (U-CL-CARD-3) · B2: AudioGuide play → TsTransport.Key, title row TsBeside, chips TsChipRow; Video in B3 · B3b1: VideoPanel play + overlay and the video teaser → TsTransport.Key, full screen → TsIconButton, chapters → TsChip in TsChipRow, time / note / caption line → TsText, teaser length → TsBadge; preview teaser → TsIconButton |
| C16 | Blocks/Play/KnowledgeCheckBlockView.cs:251, Blocks/Stories/DialogueBlockView.cs:198 | own answer / choice buttons | TsChoice | M | §11 (U-CL-CARD-3) · B2 (U-CL-CARD-3): KnowledgeCheck + Dialogue choices → TsChoice (+ Verdict, picture option) |
| C17 | QuickFactsBlockView, GalleryBlockView, GalleryMediaLook.cs:66, RelatedBlockView, ComposedBlockView, PictureElement, PicturePairElement, VideoElement, CardMenuOverlay.cs:70, CardTextView.cs:72, CardChromeView.cs:40 | own taps (Clickable, ClickEvent, lone PointerUp) | TsTap.Hook | S | §11 (U-CL-CARD-3) |
| C18 | Time/Screen/CardTimeChip.cs:24 | Button as a chip | TsChip | S | §11 (U-CL-CARD-3) |
| C19 | Elements/: CalloutElement.cs:9, LineElement.cs:8, ListElement.cs:8, PictureElement.cs:13, PicturePairElement.cs:12, ProseElement.cs:9, PullQuoteElement.cs:9, SpacerElement.cs:7, VideoElement.cs:20, CarouselElement.cs:12, PageFootView.cs:11 | 11 domain element classes | Line → TsDivider; List → TsList; Picture → TsMediaFrame; PicturePair → TsCompare; Prose, PullQuote → TsText; Callout → TsNotice / TsPanel; Video → TsMediaFrame + TsTransport; Carousel → TsScroll + TsDots; PageFoot → TsOpenRow / TsButton; Spacer → gap token | L | §9 ×11 (U-CL-CARD-3) |
| C20 | SourcesBlockView.cs:80, PracticalInfoBlockView.cs:69, QuickFactsBlockView.cs:135, StoryChaptersBlockView.cs:68, RichTextBlockView.cs:70 | rows, lists and headings as VisualElement + Label trees | TsList / TsListRow; TsText | M | new (their looks in the block .uss, C26) · B1 (U-CL-CARD-3): QuickFacts (TsList + TsListRow.Value, TsChipRow, TsGrid), Sources (TsList + TsBadge), RichText headings (TsText); PracticalInfo, StoryChapters in B2 · B2: StoryChapters pages → TsPager + TsText; Poll options TsList · B3a: PracticalInfo → lined TsGrid of TsBeside rows (TsIconButton disc, TsText label over value); NavContents → TsListRow + Mark (new) with a stop TsStatusDot tick |
| C21 | PollBlockView.cs:151, CollectBlockView.cs:156, StoryChaptersBlockView.cs:153, ProcessStepsBlockView.cs:77, StatusBlockView.cs:130 | own fill bars, segments, step rails, status scale | TsProgress (bar, segments); TsDots (steps) | M | new · B1 (U-CL-CARD-3): Status → TsRingMark + TsProgress segments in a TsGrid; ProcessSteps → TsBeside rail + TsBadge count (no TsDots: a step needs its number); Poll, Collect, StoryChapters in B2 · B2: Poll → TsListRow progress, Collect → TsProgress bar, StoryChapters → TsProgress segments |
| C22 | Blocks/Stories/DialogueBlockView.cs:186 | own speech bubbles | TsBubble | S | new · B2 (U-CL-CARD-3): Dialogue → TsBubble thread (Plain, Mine) |
| C23 | Blocks/Media/HotspotImageBlockView.cs:241, :246 | own pins and loupes | TsPointLayer + TsPointMarker | M | §11 (buttons); structure new |
| C24 | GalleryBlockView.cs:221, RelatedBlockView.cs:162 | own picture shots; own related cards | TsMediaTile / TsMediaGrid; TsPictureLink | M | §11 (taps); structure new |
| C25 | PersonBlockView.cs:25, ComparePointsBlockView.cs:38, SwatchesBlockView.cs:81, FunFactBlockView.cs:102, PullQuoteBlockView.cs:28, FeedbackBlockView.cs:45, TodayMapBlockView.cs:39, ZoomImageBlockView.cs:27 | hand trees: monogram, two sides, swatches, fact box, attribution, thumbs row, then / now bridge | TsPanel + TsText; Feedback → TsButtonStack; TodayMap → TsCompare; ZoomImage → TsMediaFrame | M | new · B1 (U-CL-CARD-3): FunFact (TsPanel nested / Tilted + TsMaterial frame, text TsButton), PullQuote (TsBeside bar + TsText), Swatches (TsStatusDot sample), Feedback (TsButtonStack), ComparePoints rings (TsRingMark); the rest in B2/B3 · B2: Person → TsAvatarButton Initials + TsBeside; ComparePoints sides → TsGrid Centred · B3b1: ZoomImage caption / hint → TsText; TodayMap words → TsText, Directions → TsButton Full (bridge kept side by side, TsCompare is a slider: question in the B3b1 report) |
| C26 | Blocks/: About.uss:20, Media.uss:10, Play.uss:10, Stories.uss:26, Visit.uss:12, Guides.uss:23, Meta.uss:17, Ar.uss:12, Community.uss:11; Elements/Components.uss:26; Sheet/Screen/CardParts.uss:9 | 135 look lines + 59 domain blocks | the kit part each block becomes (C19–C25); look values from kit kinds / tokens | L | §8 ×135, §9 ×59 (U-CL-CARD-3) · B1/B2: About, Meta, Community, Stories, Play, Guides .uss emptied · B3a: Ar.uss emptied; Visit.uss practical/locator rules gone (locator on new TsAxis + TsStatusDot); Navigation.uss dead nav-contents rules gone; 10 dead CardTokens removed |
| C27 | Navigation/Screen/Navigation.uss:30, NavBarView.cs, BottomBarNavView.cs:58, BarSheetNavView.cs:131, DrawerTreeNavView.cs:41, CardMenuOverlay.cs:70 | the card's own nav bars, More arrows, drawer, menu scrim; own glass + 14 looks + 15 blocks | TsNavBar; TsSheet (drawer); TsVeil scrim; TsIconButton / TsChevron | L | §7, §8 ×18, §9 ×15; BottomBar / BarSheet trees new |
| C28 | Rules/Navigation/SectionStyleRule.cs:86, Blocks/About/HeroWordsOnPicture.cs, Sheet/Screen/OpenSectionView.cs | own colour mixing (`new Color`) of section tints | TsSurface hues; tokens | S | §8 ×6 · B1 (U-CL-CARD-3): HeroWordsOnPicture reads KitTheme.HeroScrim; SectionStyleRule, OpenSectionView in C |
| C29 | Sheet/Screen/CardTokens.uss:11 (106 defs, 75 px), Elements/ElementTokens.uss:7 (44 defs, 21 px) | domain-local size tokens | theme tokens (Theme.default.asset), sizes owned by the kit parts | M | new |
| C30 | Elements/Components.uss:167–506 (14 px), PoiCard.uss:663, Blocks/Media/Media.uss:676 | raw px sizes (6 px dots, 48 × 3 bar, 56 × 44 key) | the owning kit part (TsDots, TsGrabber) or tokens | S | new |
| C31 | Blocks/About/About.uss:430 | status rings drawn with Wall's marker PNGs (`Wall/Runtime/Markers/World/Rings/*.png`) | kit gap: ring mark (near TsStatusDot) | S | done U-CL-CARD-3 (A: TsRingMark + RingMarkRule; B1: status and compare_points draw it, the marker PNGs leave the card) |
| C32 | Sheet/Screen/CardIconKeys.cs:43 | 11 icons asked by drawing name: clock, access, ticket, sun, jumpTo, lines, grid, timeline, chat, chart, star | TsIcons functions (lines = Read, star = Rating exist; 9 missing: kit gap) | S | done U-ICONS-CARD (9 functions in `TsIcons`: time, accessibility, tickets, light, jump_to, grid, timeline, chat, chart; map `CardIconKeys.Icons` read by §15) |
| C33 | ArPlacement/Screen/PlacedModelChipView.cs:43, ShowOnWallBlockView.cs:98, WallLocatorBlockView.cs:155 | AR chip buttons; neighbour buttons; own viewer-follow tick | TsChip / TsIconButton; TsButton; WorldLayer.Standing | M | done U-CL-CARD-WORLD (chips suggestion, Remove = TsIconButton Trash, «Show on the wall» = TsButton tonal, locator follows `Standing.Walked`; baseline lines gone) |

## Media

| # | file:line | what is local | kit owner | size | baselined / new |
|---|---|---|---|---|---|
| M1 | Page/MediaGalleryPage.cs:31 | the card's ReduceMotion flag | UiMotion.Of | S | §12 (U-CL-CARD-MOTION) |
| M2 | Page/MediaGalleryPage.cs:273, :322, :328 | own density-pill and grid-swap timers (`DensityShownMs` 1000) | UiMotion.Enter / Exit + duration token | S | new |
| M3 | Page/MediaGallery.uss:9, :23 | 2 domain blocks; own fade transition | TsScrollPage / TsVeil | S | §9 ×2; transition new |
| M4 | Page/MediaTileMotion.cs:99 | own tile motion tick, no motion gate | TsMediaTile + UiMotion.Of | S | new |
| M5 | Page/Pieces/ModelPiece.cs:276, PanoramaPiece.cs:197 | own ease `Every(16)` with EaseShare | UiMotion (stage-ease kind; kit gap if none) | M | new |
| M6 | Preview/PreviewSurface.cs:37 | own drag / pinch / tap / double-tap surface | kit gap: gesture part | M | done U-KIT-GESTURE (PreviewSurface became the kit's PinchPan; Model/PanoramaPiece call `Gesture.Pinch`) |
| M7 | Page/Pieces/ModelPiece.cs:230 | PointerDown StopPropagation on a part chip | TsChip / TsTap | S | new |
| M8 | Page/MediaItemPage.cs:378 | a slot's `clicked` hooked by its name | TsCommandRows command | S | new |

## Wall (markers, AR status)

| # | file:line | what is local | kit owner | size | baselined / new |
|---|---|---|---|---|---|
| W1 | Markers/World/MarkerClusterView.cs:39, :43, :102 | hard disc, accent and count colours | marker tokens | S | §8 |
| W2 | Markers/World/MarkerHaloEffect.cs:19, MarkerRippleEffect.cs:23, MarkerCircleSpriteFactory.cs:76 | own tints; own generated sprites | tokens; kit gap: world marker part | M | §8 ×3 |
| W3 | Rules/CategoryPalette.cs:28, BadgeCategoryPalette.cs:35, StatusRamp.cs:32, MarkerVisualResolver.cs:122, Markers/WallMarkerStyle.cs:48 (`#E3BD72`), Markers/MarkerVisualSettings.cs:59 | palette colours in code | theme tokens (category hues) | M | §8 ×4; WallMarkerStyle, MarkerVisualSettings new |
| W4 | Markers/World/MarkerView.cs:770, MarkerClusterView.cs:395, MarkerRevealEffect.cs:53, MarkerHaloEffect.cs:118, MarkerRippleEffect.cs:173, MarkerRingView.cs:89, Markers/LODController.cs:74 | own coroutine fades, pulses, ring spin; no motion gate | kit gap: world motion gate (UiMotion is UI Toolkit only) | M | new |
| W5 | Markers/World/MarkerHaloEffect.cs:114 | own Beacon variant pulse | Helpers.Show(Beacon) / HelperBeacon | S | new |
| W6 | Markers/World/MarkerLeaderLine.cs:20, Lines/World/WorldLineView.cs:84 | own LineRenderer lines (leader, On tap line) | kit gap: world line part | M | new |
| W7 | Session/Screen/ArStatus.uss:2, :26 | `.ar-panel`, `.ar-pop` blocks; 4 looks | TsPanel / TsNotice kinds | S | §8 ×4, §9 ×2 (U-CL-WALL) |

## World container (Wall/Runtime/Panel/World, Rules/World)

| # | file:line | what is local | kit owner | size | baselined / new |
|---|---|---|---|---|---|
| X1 | Panel/World/WallPanel.uss:8 | own glass face and ink | TsSurface glass / TsPanel | S | §7, §8 ×3 (U-CL-WALL-WORLD) |
| X2 | Panel/World/PieceControlsView.cs:52, :128 | own size drag on the Size key | kit gap: gesture part | S | done U-KIT-GESTURE (`Gesture.Press`) |
| X3 | Panel/World/WorldPanel.cs:62, :69 | own enter wait (`WaitForSecondsRealtime`) | UiMotion.Enter | S | new |

Draw order and depth: no hand orders left (§18–§20 empty); WorldLayer.cs:816 only compares document orders.

## WallTime

| # | file:line | what is local | kit owner | size | baselined / new |
|---|---|---|---|---|---|
| T1 | Control/Screen/TimeControlView.cs:82, :280 | Buttons as the entry and the chips | TsChip / TsIconButton | S | §11 (WallTime U-CL, F17) |
| T2 | Control/Screen/TimeControlView.cs:183–221 | own track, fill, tick words, ruler drag with capture | TsSlider (Words, marks) | M | new |
| T3 | Control/Screen/TimeControlView.cs:108, :142 | own polls `Every(100)` covered / `Every(500)` idle close | PathPage covered state; idle close: kit gap (auto-close timer) | S | new |
| T4 | Control/Screen/TimeControl.uss:23, :21, :16–143 | own glass, 12 looks, 18 raw px | TsPanel / TsSurface glass; tokens | M | §7, §8 ×12; px new |

## Guide

| # | file:line | what is local | kit owner | size | baselined / new |
|---|---|---|---|---|---|
| G1 | Ask/Screen/GuidePanelView.cs:76 | own head: avatar + two lines + tap | TsTopBar with an avatar lead (kit gap if it has none) | M | §9 |
| G2 | Ask/Screen/GuidePanel.uss:3, :48 | 2 blocks, 2 looks | the head's kit part | S | §8 ×2, §9 ×2 |
| G3 | Mascot/Screen/AzuOnCardView.cs:71, :237 | own carry drag with capture | kit gap: gesture part | M | §8, §9 (class); drag done U-KIT-GESTURE (`Gesture.Carry` = HoldCarry) |
| G4 | Mascot/DropHomeRule.cs:12, AzuOnCardView.cs:222 | own long-press threshold 0.35 s | LongPress.On (the kit's hold time) | S | done U-KIT-GESTURE (the carry hold 0.35 s is `GestureRule.CarryHold`; LongPress.On stays the menu hold 0.5 s) |
| G5 | Mascot/Screen/AzuOnCardView.cs:392 | own Painter2D carry shadow and drop marks | kit gap: Helpers carry / drop kind | M | new |
| G6 | Mascot/Screen/GuideCapsule.cs:24, MascotJumpView.cs:34 | own ticks (60 ms talk level, 16 ms jump) | UiMotion.Of; TsVoiceWave level | S | §9 (GuideCapsule); ticks new |
| G7 | Mascot/Screen/MascotFigureView.cs:10, Mascot.uss:3 | the guide's figure as a domain UI class | kit gap: guide figure part (or declared content) | S | §9 ×2 |
| G8 | Tour/Screen/GuideCardStrip.cs:11, GuideOptionsSheet.cs:14, TourCaption.cs:10, GuideStrip.uss:3, TourCaption.uss:16 | subclasses of TsPanel / TsSheet; 2 looks; `bottom: 180px` | kit parts composed, not subclassed; tokens | S | §9 ×6, §8 ×2; px new |

## Find

| # | file:line | what is local | kit owner | size | baselined / new |
|---|---|---|---|---|---|
| F1 | Screen/Filter/FilterTrayView.cs:34 | the tray rebuilds the filter panel: ScrollView, Toggle chips, Clear button, title Label | TsFilterPanel; TsChipRow + TsChip; TsButton; TsText | M | §11 ×3, §8 (U-CL-FIND) |
| F2 | Screen/Results/ResultsListView.cs:52 | relax Button; own list | TsButton; TsList | S | §11, §8 (U-CL-FIND) |
| F3 | Screen/Minimap/MinimapView.cs:34 | own map look; tap read on PointerDown | TsMiniPlan (wall form); TsTap | M | §8; tap new |
| F4 | Screen/Search/SearchUI.uss:5, :7–13, :70–204 | 26 blocks; alias vars as own glass; 6 looks; 23 raw px | TsPanel / TsField / TsChip; tokens | M | §7, §8 ×6, §9 ×26; px new |
| F5 | Screen/Search/SearchOverlayView.cs:49 | own suggestion-hide timer (200 ms) | TsField suggestion list / UiMotion.Exit | S | new |

## AppShell

| # | file:line | what is local | kit owner | size | baselined / new |
|---|---|---|---|---|---|
| A1 | Onboarding/Screen/Entry.uss:7, :23, :72 | own glass, 12 looks, 3 blocks | TsScreen / TsSurface | M | §7, §8 ×12, §9 ×3 (U-CL-SHELL) |
| A2 | Onboarding/Screen/Camera.uss:4, :24–129; CameraPageView.cs:135 | 8 looks, 4 blocks, 5 own transitions; own demo stepper (Beat 600, Hold 2400) | TsPanel; TsDemoHand; UiMotion | M | §8 ×8, §9 ×4; timer, transitions new |
| A3 | Onboarding/Screen/Choose.uss:7, :20 | 8 looks, 3 blocks | TsChoice / TsSegmented kinds | S | §8 ×8, §9 ×3 |
| A4 | Onboarding/Screen/ScanFrameView.cs:11, :50 | own TsShowFrame + breathe and lock timers | Helpers.Show (scan) | S | §21 H11 (U-KIT-HELPERS-4: ✓ on BOARD, line still in baseline), §9 |
| A5 | EntryPageView.cs:14, EntryPreview.cs:12, StartView.cs:16, Explore/Screen/ExploreView.cs:10, Notices/SystemNoticeDock.cs:14; Explore.uss:3, Main.uss:2, Notices.uss:4, Router/AppScreens.uss:4 | domain UI classes and blocks | TsScreen / TsScrollPage; TsNotice stack | M | §9 ×9, §8 ×1 |
| A6 | Main/MainScreenHost.cs:249 | own margins on the nav bar | TsNavBar option / TsScreen DockAboveFoot | S | new |
| A7 | Main/ArPopHost.cs:73 | own outside-tap close (trickle PointerDown) | TsVeil / PathPage close | S | new |

## PoiEditor

No runtime UI (only `PoiEditor/Editor`): 0 rows.

## (a) Count per domain

| domain | rows | baselined | new | baseline lines |
|---|---|---|---|---|
| Card | 33 | 18 (part new in 4) | 15 | 360 |
| Media | 8 | 2 | 6 | 3 |
| Wall | 7 | 4 | 3 | 10 |
| World container | 3 | 1 | 2 | 8 |
| WallTime | 4 | 2 | 2 | 14 |
| Guide | 8 | 6 | 2 | 18 |
| Find | 5 | 4 | 1 | 40 |
| AppShell | 7 | 5 | 2 | 51 |
| PoiEditor | 0 | 0 | 0 | 0 |
| total | 75 | 42 | 33 | 504 |

Stale owners: CardShowMark.cs (H13, U-KIT-HELPERS-3) and ScanFrameView.cs (H11, U-KIT-HELPERS-4) are ✓ on BOARD yet their §21
lines stay; baseline lines tagged U-CL-CARD-1 have no round on BOARD's order (SHEET → WORLD → 3).

## (b) Kit gaps (a new kit part first)

1. ~~**Gesture part**~~: done U-KIT-GESTURE (`Gesture`: Swipe, Press, Pinch = PinchPan, Carry = HoldCarry; kit_lint §25). Left to
   ~~U-KIT-GESTURE-2: TimeControlView (T2), TsCompare, TsProgress, TsVoiceRecorder, HelperMarks~~ done 28 Dez; AudioScrubber with U-CL-CARD-3 (C9).
2. ~~**Icon functions** missing in TsIcons (C32)~~: done U-ICONS-CARD (menu = Read).
3. **World marker part** + **world motion gate**: the wall's marker disc, cluster, halo, ripple, ring and their motion in kit tokens, gated
   like UiMotion (W2, W4).
4. **World line part**: the On tap line and the leader line (W6).
5. ~~**Reading light** on a block (C12)~~: in the kit U-CL-CARD-3 A (`TsReadingLight`, L2); the card moves onto it in D.
6. ~~**Ring mark** (solid / dashed / dotted status ring) (C31)~~: in the kit U-CL-CARD-3 A (`TsRingMark`, L3, `RingMarkRule`); About moves onto it in B1.
7. **Helpers carry / drop kind**: Azu's carry shadow and drop marks (G5).
8. **Guide head and figure**: an avatar lead on TsTopBar (G1) and a guide figure part (G7), unless the kit declares the figure content.
9. **Auto-close timer** for an idle control (T3); **stage-ease motion kind** for 3D / 360 easing (M5) if UiMotion has none.
10. **Card size tokens**: 150 domain-local size tokens (C29) need a theme token home before the card's .uss can leave them.

## (c) Proposed order

1. **U-CL-CARD-SHEET**: C1, C3, C5 (sheet and its scroll); C2 (Back through the router) and C4 (motion flag, 14 files) if the round
   stays M, otherwise C2 + C4 + C6 + M1 go to one leftover round **U-CL-CARD-MOTION** (M) right after it.
2. **U-CL-CARD-WORLD**: C13 (stale H13 line), C33, C10 (3D / 360 preview drag, shared with M6 once the gesture part exists).
3. Before U-CL-CARD-3, two small kit rounds: **U-KIT-GESTURE** (M, gap 1) and **U-ICONS-CARD** (S, gap 2); gaps 5, 6 and 10 enter the
   kit in the same window (option sheets on the App tab).
4. **U-CL-CARD-3**: C7–C9, C11, C12, C14–C32 (the block / element / navigation move; C26 and C29 close last).
5. **Media rounds** (U-MD12 → U-MD4b → U-MD5b / U-MD9b p2): M2–M8; M6 after U-KIT-GESTURE.
6. **Guide** (U-CL-GUIDE / U-GUIDE-SCREEN-KIT): G1–G8, after gaps 1, 7, 8.
7. **Settings** (U-SET2 → U-SET3): no client rows in this scope.
8. Leftovers, already in `_app-tab.md` «Plano por rondas»: **U-CL-FIND** (F1–F5), **U-CL-SHELL** (A1–A7, with the stale H11 line),
   WallTime's U-CL round (T1–T4), **U-CL-WALL** (W1, W3, W7) and **U-CL-WALL-WORLD** (X1–X3). New: **U-KIT-WORLD-MARK** (M, gaps 3–4)
   before U-CL-WALL takes W2, W4–W6.
