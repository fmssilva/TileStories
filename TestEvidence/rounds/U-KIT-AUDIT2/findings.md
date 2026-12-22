# U-KIT-AUDIT2 · kit use + guard gaps (22 Dec, read-only, Opus)
Paths under `TileStories/Assets/Framework/`. Numbers = finding ids used by the fix rounds (`_app-tab.md` «Plano por rondas»).

## Old rounds
- U-AR-BLUR: obsolete (blur 0 in all 4 looks, `valores.md:11`). Leftover: header comment `AppShell/Runtime/AppGlassHost.cs:1` names the round.
- U-CL-PROPAGATE: Media done (U-CL-PROP-MEDIA); the rest = kit_lint baseline 480, §8 client pages 567: Card (PoiCard.uss 44, Media.uss 39, About.uss 35, Navigation.uss 31, Play.uss 24, Components.uss 22), Find SearchUI.uss 33, Onboarding (Entry 16, Camera 12, Choose 11), WallTime TimeControl.uss 13, Explore 10, OnTap, Guide. Rewritten as per-domain rounds.
- U-FULL-N: obsolete (scope = files of 18 Dec). Replace by test-suite-review + code-health-review after the Unity queue.

## Exceptions
**Kit**
1. `TsScreen` (Ui/Components/Page/TsScreen.cs) and `TsScrollPage` don't compose `PathPage`; only `PageView` does. M
2. TsField, TsNotice own tap handling (MotionGateGuardTests ClickAllowed); token `--ts-timeline-glide-ms` unused. S

**Card**
3. Motion from wall data, not the gate: `Card/Runtime/Blocks/CardContextBuilder.cs:38` (`context.ReduceMotion = settings.container?.reduce_motion`) → ElementMotion.cs:39/79, OpenSectionView.cs:83/147, CardPagerView.cs:49, CardChromeView.cs:71, CarouselElement.cs:47, HeroMotionRule; via PoiCardHost.cs:269 → AppShell/AppMediaHost.cs:307 → MediaGalleryPage.cs:36/282, MediaTimelineView.cs:58-62. → `UiMotion.Of`. L
4. Hand scroll: NavController.cs:255-281 (NavScrollRule.Glide), CardChromeView.cs:210-218 (CardChromeRule.GlideOffset) → `TsScroll.GlideTo`. M
5. Plain ScrollView: BlockStackView.cs:247, BlockFullView.cs:27, DrawerTreeNavView.cs:53, GalleryBlockView.cs:65, RelatedBlockView.cs:51 → `TsScroll`; hand `ScrollTo`: DialogueBlockView.cs:164, CardShowMark.cs:213. M
6. Plain buttons (no press look/sound/vibration): VideoPanel.cs:66-105, AudioGuideBlockView.cs:59-90 → `TsTransport`; KnowledgeCheckBlockView.cs:251-268, DialogueBlockView.cs:198-209 → `TsChoice`; FeedbackBlockView:160, ActionsBlockView:83, PlaceInArBlockView:35, ShowOnWallBlockView:42/98, CollectBlockView:73, TodayMapBlockView:67, WallLocatorBlockView:220, NavContentsBlockView:269, StoryChaptersBlockView:160, HotspotImageBlockView:241/246 → `TsButton`/`TsIconButton`. 44 plain buttons across domains. M
7. Own picture taps: PictureElement.cs:36, PicturePairElement.cs:45, VideoElement.cs:73, GalleryBlockView.cs:79/228, RelatedBlockView.cs:169, QuickFactsBlockView.cs:160, FunFactBlockView.cs:123, ComposedBlockView.cs:70, GalleryMediaLook.cs:67, CardTextView.cs:72, CardMenuOverlay.cs:57 → `TsTap.Hook`. S–M
8. Elements rebuilding kit parts: ListElement (→ TsList/TsListRow), DividerElement, LineElement (→ TsDivider), PictureElement (→ TsMediaFrame), CarouselElement (→ TsChipRow/TsScroll), CalloutElement, PullQuoteElement (→ TsTextPanel/TsText). M–L
9. Look values in Card code: SectionStyleRule.cs:101-126, NavBarView.cs:119-151, NavSlots.cs:37 (`TsSurface.Wear`), PoiCardSheetView.cs:22 (`--ts-glass-sheet`), OpenSectionView ink/hair tokens; + .uss lines above. L
10. Nav pieces with plain buttons: NavItems.cs (3), CompactRowView.cs, PageFootView.cs, CardTimeChip.cs (→ TsChip), ProgressMapNavView, NextUpNavView. S–M
11. PoiCardHost.cs:496 reads Escape itself (`Sheet.Back()`); PoiCardHost.cs:470-480 restores scroll by hand over two ticks → router / PathPage Capture/Restore. S

**Media**
12. Own motion read: MediaItemPage.cs:352/709, PanoramaPiece.cs:192, ModelPiece.cs:277 (`ThemeController.Motion`). S
13. Own taps: MediaItemPage.cs:169, MediaItemPanel.cs:213/329, FloatingVideo.cs:40 (MediaGalleryPage.cs:122 veil close is fine). S
14. MediaItemPanel.cs:299 jumps scroll; MediaItemPage.cs:256/263 reset offset by hand. S
15. Item page still domain-built (MediaItemPage/MediaItemPanel/FullViewRule) → U-KIT-ITEM; MediaPage.uss 11, MediaGallery.uss 2 look lines. L (planned)

**Find**
16. Own glass: SearchOverlayView.cs:65, ResultsListView.cs:33, FilterTrayView.cs:31, MinimapView.cs:29 (`TsSurface.Wear(…"glass")`); FilterTrayView rebuilds TsFilterPanel (own ScrollView :34); ResultsListView → TsList. M
17. MinimapView.cs:33 own tap. S
18. ViewModeControl.cs:52 visitor choice in DeviceStateStore → AppSettings key. S

**Guide**
19. Own motion read: MascotPresenceHost.cs:57/71, AzuOnCardView.cs:100, GuideTourHost.cs:378 (`UiMotion.MotionNow`, `ThemeController.ReduceCut`). S
20. Own taps: GuideCardStrip.cs:33/100, GuideMiniFace.cs:129, GuidePanelView.cs:86. S
21. MascotProfile.cs:73 visitor pick in DeviceStateStore → AppSettings. S
22. Look lines: MascotJumpView `--ts-ink`, AzuOnCardView `--ts-glass-shadow`; GuideStrip.uss 5, GuidePanel.uss 4. M

**Wall, On tap, world**
23. Own motion read: OnTapHost.cs:154/224, WallPanelView.cs:398, ChosenPlaceGuide.cs:104, AzuWorldView.cs:42. S
24. OnTapView.cs:387-440, :535-536 read colour tokens, paint own ground; :74 own tap. M
25. World placement by hand: ArPlacementService.cs:55/72, AzuWorldView.cs:215-235, ChosenPlaceGuide.cs:140 → `group.Lay` (U-WC2). L (planned)
26. ZoomControlView.cs:144-151 plain UXML buttons + domain UXML → TsIconButton. S
27. Colour literals: MarkerHalo, Ripple, ClusterView, CircleSpriteFactory, StatusRamp, MarkerVisualResolver (`new Color`) → tokens. M

**WallTime**
28. TimeControlView.cs 2 plain buttons, TimeControl.uss 13 look lines; WallTimeHost.cs:155 `UiMotion.MotionNow`. S–M

**AppShell**
29. Onboarding motion read: ScanFrameView.cs:75/84, CameraPageView, HelloView; look lines in Entry/Camera/Choose .uss; ExploreView.cs:35 plain button; Explore.uss 10. M
30. MainScreenHost.cs:24 names `--ts-accent`; :207 hand scroll; SystemNoticeDock.cs own UI where kit has `TsNotice` Stack. S

## Guards today and gaps (fast checks all green)
| Rule | Today | Gap | Cheapest guard |
|---|---|---|---|
| Look only levels 1–2 | kit_lint §1–8, token_lint, theme_values; Unity: UiKitGuard, KitUseGuard, DemoPageStyleGuard, OneGlassCensus | 480 baseline entries never forced down | round_check: a file the round touches must leave the baseline |
| Skeleton / largest part | kit_lint §9 (names), CompositionTests (Media only) | plain Unity controls not caught; skeleton without PathPage | kit_lint §11 raw controls in domains; kit_catalog --check: level-5 skeleton composes PathPage |
| Motion gate | MotionGateGuardTests (Unity, kit folder only) | domains unguarded | kit_lint §12: `ThemeController.Motion`, `UiMotion.MotionNow(`, `reduce_motion`, `bool _?reduceMotion` outside *Rule.cs and Ui/Motion |
| Taps | MotionGateGuardTests.EveryKitTap (kit only) | domains unguarded | §11 incl. `new Clickable(`, `ClickEvent` |
| Scroll | none | — | kit_lint §13: `.ScrollTo(`, `scrollOffset =` in scheduled loops, `new ScrollView(` outside TsScroll.cs |
| Path / Back | kit_lint §10 (baseline 0) | Escape/Back read outside router | §10 + `escapeKey`, `OwnsBackKey`, `.GoBack(` outside path owners |
| Visitor choices | settings_lint (a)–(d) | allow-list has 2 visitor choices; `PlayerPrefs.` unmatched | add `PlayerPrefs\.` to (a); each allow-list entry names its owner round |
| World placement | none (U-WC2-1 plans WorldOwnerGuardTests, Unity) | — | kit_lint section: `AddComponent<UIDocument>`, `worldSpaceSizeMode`, `transform.(local)?position =` outside Wall/Runtime/Panel/World + container owners; baseline starts with ArPlacementService |
