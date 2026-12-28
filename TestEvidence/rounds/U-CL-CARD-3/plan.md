# U-CL-CARD-3 · plan (L) · accepted 28 Dez
Written by the planning builder; saved by the Architect. No code, no Unity at plan time.

## 0. Findings
- kit_lint: 0 problems, 475 known; the card holds 317 lines (§8 177, §9 101, §11 33, §13 3, §7 2, §25 1). token_lint 0; 85 of CardTokens' 91 names in the token baseline. `--ts-chevron` gone.
- Audit rows already closed: C7, C8, C10, C13, C32, C33. C6 / C11's §12 lines left with U-CL-CARD-MOTION, but ElementMotion still has its own `Every(16)` tick.
- CardTokens.uss: 91 definitions, 74 px; ElementTokens.uss: 44 definitions, 21 px. FloatingSlot:60 reads `layout.height`, not the seen top. About.uss status rings still use Wall's `Rings/*.png`. SectionStyleRule mixes `new Color` ×3.
- Owners outside the first Paths: Theme.default.asset (`Services/Runtime/Resources/TileStories/Themes/`), valores.md, LivingRoomBlocksTests (reads CardTokens.uss), PoiCardHost's serialized CardTokens field (Q1).
- Mockups: the 17 `detail-card/screens/dc-*.jpg` (screens.json lists 17) + the U-CL-CARD-WORLD sheet.

## 1. Slicing: A, one slice per .uss family
«A file you touch is cleaned whole»: each audit row edits a block family's .uss carrying 10-34 baseline lines, so a slice per .uss family closes alone. (B by audit row cannot close smaller than the whole; C one pass breaks the first-sheet rule.)

## 2. Slices (order A → B1 → B2 → B3 → E → C → D)
**A · Kit gaps and token homes** (only ElementTokens of the card .uss):
- `TsReadingLight` (L2, beside TsLight/TsHalo): lights a target's inner rim band, fades between targets via `UiMotion.Of`, family hue tint; LitBlockRule stays in the card.
- `TsRingMark` (L3): Painter2D ring solid / dash long-medium-short / dotted; sizes s, m; tone `--ts-status-*`; pure `RingDashRule` (reusable by U-KIT-WORLD-MARK).
- `TsListRow.Value`: label left, value right; a long value drops below (DC-306).
- Follow-up 3: Playful card tab-bar weak glass fixed at TsSurface `bar` (L1 token).
- Theme home for card sizes (valores.md + asset, today's values); `--ts-el-*` move 1:1, ElementTokens.uss deleted.
- Demo rows (Levels / Marks pages); option sheets for reading light (band, strength, fade) and ring mark (stroke, dash) in 4 looks; Editor rows 1.2.3 (light), 1.2.4 (ring); EditorIndex; kit.md. Proof `kit_gaps.jpg`.

**B1 · About + Meta + Community** (About.uss, Meta.uss, Community.uss): follow-up 4 (Header's `Model3DAutoSpinField` write goes; the model view's `UiMotion.Plays` gate stays); C28 HeroWordsOnPicture colour → theme; C14 Actions + ActionsRule → TsButton (labels row in kit.md); C20 QuickFacts / RichText / Sources → TsList + TsListRow.Value + TsText (+ follow-up 2: facts inside the frame on the wall at Tablet); C25 FunFact → TsPanel + TsText + text TsButton, PullQuote → TsText quote, Swatches → TsStatusDot, Feedback → TsButtonStack; C21 ProcessSteps → TsDots, Status → TsProgress segments + TsRingMark (C31).

**B2 · Stories + Play + Guides**: C16 choices → TsChoice; C22 speech → TsBubble; C25 Person monogram → TsAvatarButton `Initials` (kit first); ComparePoints → TsPanel ×2 + TsText; StoryChapters → TsList + TsProgress + TsButton; Poll / Collect → TsProgress bar; C15 AudioGuide → TsTransport + TsListRow; C9 AudioScrubber → TsProgress time shape, file deleted (follow-up 5, §25 line goes).

**B3 · Media + Visit + Ar**: C24 Gallery + GalleryMediaLook → TsMediaGrid / TsMediaTile; Related → TsPictureLink; C23 Hotspot → TsPointLayer + TsPointMarker, loupe = round TsMediaFrame crop (`TsMediaFrame.Crop` into the kit first if missing); C15 Video / VideoPanel → TsTransport + TsListRow; ZoomImage → TsMediaFrame; TodayMap → TsCompare; C20 PracticalInfo → TsList; C14 WallLocator / PlaceInAr / NavContents → TsButton; C30 Media.uss px → tokens.

**E · Elements** (Components.uss): C19 the 11 element classes become IElementComponent adapters holding a kit part (as NavBarView with TsNavBar): Line → TsDivider, List → TsList, Picture → TsMediaFrame, PicturePair → TsCompare, Prose / PullQuote → TsText, Callout → TsNotice / TsPanel, Video → TsMediaFrame + TsTransport, Carousel → TsScroll + TsDots, PageFoot → TsOpenRow / TsButton, Spacer → gap token; C11 ElementMotion → `UiMotion.Enter` staggered by a duration token; C17 taps → `TsTap.Hook`; C30 px → tokens; 4.3 element-look rows keep driving.

**C · Navigation**: C27 NavBarView / BottomBar / BarSheet / DrawerTree / CardMenuOverlay → TsNavBar, TsSheet (drawer), TsVeil scrim, TsIconButton / TsChevron (§7 `--ts-tonal` goes); C14 NextUp / ProgressMap → TsButton; C17 CardChromeView; C18 CardTimeChip → TsChip; TakeoverView chips → `View.Bar.Filters`; follow-up 1: FloatingSlot places the chip from the seen top (layout + translate), chip reshot at Half.

**D · Sheet and close-out** (PoiCard.uss, CardParts.uss): C1 paper → TsSurface `sheet` (§7 line goes); C12 RimLightView → TsReadingLight; C28 SectionStyleRule / OpenSectionView → TsSurface hues; C17 CardTextView; C30 px; CardTokens.uss deleted with PoiCardHost's field and the LivingRoomBlocksTests line; docs (audit C9, C11, C12, C14-C31 done; `_todo`; audit (c)); final `card_blocks.jpg` montage.

**Every slice:** its .uss tokens move to theme names; its files leave the kit_lint and token baselines; before/after prints of its blocks in 4 looks beside the dc prints (`card_blocks_<slice>.jpg`); compile, kit_lint, token_lint, theme_values, `kit_catalog --check`; only its own fixtures; «ready for review» before the final run.

## 3. Smaller choices (taken: A each)
- Size tokens A: a size a kit part draws uses the part's `--ts-cmp-<part>-*`; card-only structure → `--ts-cmp-card-*` at today's values; C# reads through the theme reader.
- Reading light A (new L2 TsReadingLight). Ring mark A (new L3 TsRingMark). Element classes A (adapters).

## 4. Tests
- Row 5 per follow-up: 1 FloatingSlotTests (seen-top) + PoiCardPlaceInArSceneTests at Half; 2 CardFlowSceneTests tablet; 3 PoiCardThemeSceneTests Playful bar print; 4 ModelTurntableGalleryTests + PoiCardModel3DSceneTests; 5 CardAudioGalleryTests + PoiCardAudioSceneTests; + UiKitGuardTests, KitUseGuardTests, MotionGateGuardTests, ThemeTokenGuardTests, CardViewSourceRulesTests.
- Row 6: LivePlayModeCard*, LivePlayModeNavigationBarTests, LivePlayModeStoryEditorTests, LivePlayModeMediaSettingsTests, DetailCardEditorTabTests, EditorIndexTests. Row 7: CardConfigRoundTripTests, ElementDataRoundTripTests, BlockKindRoundTripTests. Row 9: PoiCardNavSceneTests (+ OpenBlockAndBack), AppPathSceneTests.
- Per slice: B1 CardGalleryTests.About/.Meta/.Community, PoiCardSceneTests.About/.Meta, PoiCardHeroSceneTests · B2 CardGalleryTests.Stories/.Play, CardStoryGalleryTests, CardTimelinePrintsSceneTests · B3 CardGalleryTests.Media/.Visit/.Ar, CardVideoGalleryTests, PoiCardVideoSceneTests, PoiCardNavSceneTests.Hotspot · E PoiCardExpandableSceneTests, PoiCardPagesSceneTests, PoiCardPageChromeSceneTests, CardStoryMediaGalleryTests · C PoiCardNavBarSceneTests, PoiCardSectionsSceneTests, CardTrackGalleryTests · D PoiCardSheetDragSceneTests, PoiCardChromeSceneTests, CardLightSceneTests, PoiCardBrightPageSceneTests, CardFlowSceneTests.
- Known noise: CardGalleryTests apart from LivingRoom fixtures (U-HEALTH leak); `PoiCardNavSceneTests.AJumpToABlock…` order-only (U-HEALTH-2).
- Risk: CardGalleryChecks pixel cases may turn red where a kit part draws differently; prove one case, then update the expectation, never the part.
