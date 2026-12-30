# U-KIT-LAYERS — read-only audit, slice «client pages» (after W4c, 30 Dec)
Read: `__AI_worker.md` §3 THE look rule; `rounds/U-KIT-LAYERS.md` acceptance 1-5, checklist 6-47. Code read directly (grep sweep over every
`.cs`/`.uss` under `Framework/{Card,Stories,Album,AppShell,Find,Feedback,Routes,Media,Wall,WallTime,Geo,Guide,Games,SharedPlay}` and
`Apps/*`, Tests and Editor left out, then each hit read in context). `kit_lint` used as a hint only. Nothing changed.
Stories, Album, Routes, Games, SharedPlay hold only a `*.words.json` (no page code). Feedback and Geo hold no UI code.
Format: file:line · rule (acceptance 1-3 / checklist n) · what · owner.

## Counts
| folder | breaks | doubtful (decision id to check) |
|---|---|---|
| Card (C1) | 32 | 2 |
| AppShell (C2) | 15 | 1 |
| Find (C2) | 6 | 0 |
| Feedback (C2) | 0 | 0 |
| Routes, Stories, Album, Games, SharedPlay | 0 (no page code) | 0 |
| Media (C3) | 10 | 1 |
| Wall (C3) | 14 (+1 shared with AppShell 4) | 1 |
| WallTime (C3) | 3 | 0 |
| Geo (C3) | 0 | 0 |
| Guide (C4) | 8 | 1 |
| Apps (C4) | 1 | 0 |
| **total** | **89** | **6** |
Domain demo folders (`Card/Dev`, `Wall/Dev`, outside the C slices): 3 more, listed at the end, not counted above.

## Card (C1)
1. Card/Runtime/Navigation/Screen/NavTint.cs:54-55 · 2, 10, 12 · a domain painter writes `style.color` / `style.backgroundColor` from the family token (a second tone painter beside TsTones / TsWash's family tone); callers CalloutElement.cs:81, LineElement.cs:66, ListElement.cs:91-92, ProseElement.cs:63-65, PullQuoteElement.cs:78, CompactRowView.cs:72, CardPagerView.cs:64, NavContentsBlockView.cs:79 · K2 (family tone on TsText / TsIcon), then C1
2. Card/Runtime/Elements/CalloutElement.cs:87, LineElement.cs:54,65, ListElement.cs:28-29, ProseElement.cs:71-72, PullQuoteElement.cs:84, Sheet/Screen/BlockStackView.cs:345 · 10 · inline `style.color` resets that undo NavTint's ink (go away with 1) · C1
3. Card/Runtime/Elements/ElementTokens.uss:8-40 · 3, 36 · 19 `--ts-el-*`, `--ts-preview-*`, `--ts-page-card-gap` tokens defined in a domain sheet · K1 (valores)
4. Card/Runtime/Elements/ElementTokens.uss:14,18,20,26,29,30,40 · 3, 14 · raw numbers: -16px (= -space-4), 48px twice (= touch target), -24px, 280px, 10px twice · K1
5. Card/Runtime/Elements/ElementTokens.uss:32,35 · 3 · look numbers 0.5 (preview cap) and 120 (picture min) in a domain sheet (read by ComposedBlockView.cs:17-18) · K1
6. Card/Runtime/Elements/Components.uss:60,64,72,76,102,114,149 · 16 · line pitch per element (`--ts-el-leading` 90-123) set in a domain sheet, read by ElementStyle.cs:55 · K1 type roles
7. Card/Runtime/Elements/Components.uss:91-93 · 16 · drop-cap `font-size` by size class in a domain sheet · K1/K2 (TsText drop-cap role)
8. Card/Runtime/Elements/Components.uss:13-355 (78 selectors) · 9, 12 · the card's element components are named and styled with the kit prefix (`.ts-el*`, `.ts-composed*`, `.ts-page-foot`) inside a domain: a second element layer beside kit L2/L3 · Architect: move into the kit or rename `card-*` (K2)
9. Card/Runtime/Elements/Components.uss:244 · 9 · targets the kit class `.ts-strip--settling` · K2 (TsStrip glide)
10. Card/Runtime/Elements/CalloutElement.cs:44-45,70 · 2 · `Panel.Kind = "well" / "ink" / "solid"` chosen by tone (look keys; «solid» is an open decision) · K3 (callout role on TsPanel)
11. Card/Runtime/Blocks/About/FunFactBlockView.cs:62 · 2 · `fact.Box.Kind = flips ? "nested" : "solid"` («solid» look key) · C1 / K3
12. Card/Runtime/Blocks/About/FunFactBlockView.cs:64 · 2 · `TsMaterial.Wear(fact.Box, flips ? "" : "frame")` look key from a client · C1
13. Card/Runtime/Blocks/About/FunFactBlockView.cs:117-118, QuickFactsBlockView.cs:86, Blocks/Media/MediaPreviewView.cs:48, Elements/ComposedBlockView.cs:71, Elements/ItemTap.cs:24, Sheet/Screen/CardTextView.cs:69 · 2, 19 · `look: TsTap.Looks.None` passed by the page (press look switched off), no decision id · K2 (a TsTap role, e.g. «block tap»), then C1
14. Card/Runtime/Blocks/Ar/PlaceInArBlockView.cs:82 · 2, 19 · `Button.Kind = placed ? "tonal" : "main"`: state drawn by a kind swap; the W3 role API (`Act`) not used · C1
15. Card/Runtime/Blocks/Media/MediaPreviewView.cs:191 · 2 · `new MediaTileView("s")`: size key into TsMediaTile.Size · C1 (with Media 6)
16. Card/Runtime/Blocks/Meta/SourcesBlockView.cs:50 · 2 · `Confidence.Form = verified ? "strong" : "tag"` (TsBadge form = look key) · K4 (badge role «verified»), then C1
17. Card/Runtime/OnWall/World/CardOnWallView.cs:84 · 2 · `TsMaterial.Wear(_frame, "frame")` · K4 (world container's card frame)
18. Card/Runtime/OnWall/World/CardOnWallView.cs:14-16,82-83 · 3, 14 · DesignSize 390 x 560, HeroPx 280 as code numbers, set inline · K1 / K4
19. Card/Runtime/OnWall/World/CardOnWallView.cs:17 · 13, 15 · `EnterPremium = "rise", EnterPlayful = "bounce_anchor"`: motion chosen per style in the page · motion kit (UiEffects role)
20. Card/Runtime/Navigation/Screen/NavBarView.cs:21 · 2 · `new TsNavBar { Halo = true }` (look member set by the client) · K4
21. Card/Runtime/Navigation/Screen/NavBarView.cs:22, Sheet/Screen/PoiCardSheetView.cs:166 · 2, 20 · `AddToClassList(TsSurface.OverContentClass)`: the page picks the chrome-over-content step (his chrome sheet decision is still open) · K1 / developer
22. Card/Runtime/Sheet/Screen/PoiCardSheetView.cs:199-200 · 27, 40 · `TsSheet.PaperClass` put by hand on PageSlot and the stack's scroll (the Sheet glass read outside the sheet's own door) · K5 (TsSheet)
23. Card/Runtime/Sheet/Screen/PoiCardSheetView.cs:205-207 · 40 · TsWash internals (`TilesClass`, `TilesRowClass`) put on the page strip by hand · K1 (TsWash)
24. Card/Runtime/Sheet/Screen/PoiCardSheetView.cs:369 · 3 · `PieceBarGap = 8f` (= --ts-space-2) · C1
25. Card/Runtime/Sheet/Screen/BlockFrame.cs:31 · 1, 6 · the block frame is a TsVeil inserted behind every block (a veil used as a face); W3 asked for the kit panel that owns a block frame · K3
26. Card/Runtime/Sheet/Screen/CompactRowView.cs:14-60 · 11, 12 · own compact row (TsPressable + bare TsText + own full-view glyph) re-making TsListRow (Expanded / trailing button); the W4 swap is still open · C1
27. Card/Runtime/Sheet/Screen/CardParts.uss:81-98,137-146 · 9, 19 · pressed/hover face cleared by domain USS on those own pressables (goes with 26) · C1
28. Card/Runtime/Blocks/Play/KnowledgeCheckBlockView.cs:67, Sheet/Screen/CardTextView.cs:61, Navigation/Screen/CardPagerView.cs:48 · 6 · a default `new TsPanel()` inside the card's glass (block / sheet) → glass on glass unless the kit's nested rule catches it; not `nested` · K3 (nested by context) / C1
29. Card/Runtime/Blocks/About/HeroWordsOnPicture.cs:14-21 · 3 · contrast floor 4.5 / 4.75, ring 4, halo reach 0.375 as code numbers (W3: a contrast floor moves to a token) · K1
30. Card/Runtime/Blocks/About/HeroWordsOnPicture.cs:130-145 · 12, 37 · a second text layer (the halo twin) copies the front label's font, size, weight, spacing inline: a text light outside TsLight / TsText · K2 (TsText on-picture halo)
31. Card/Runtime/Blocks/About/HeaderBlockView.cs:283-286,335,474-475 and Elements/ElementMotion.cs:46,131-160 · 15 · own tick loops (Every(33), Every(16)) drive opacity / translate / scale of the hero and the rows (timings from tokens, engine local; Reduce Motion gate not seen in these files) · motion kit
32. Card/Runtime/Navigation/Screen/CardMenuOverlay.cs:57 + Sheet/Screen/PoiCard.uss:38-39 · 2, 9 · domain USS clears the kit veil's face (`.card-menu--popover > .card-menu__scrim`); open developer decision (W4 list: «decided clear, now default veil») · developer, then K3

(Also R9 placements on kit classes, layout only, counted once inside 8: PoiCard.uss:121 deep selector into `.ts-scroll` internals, :339,:355 `.ts-wash__ground` display, :437 `.poi-card-flow.ts-topbar` position.)

Doubtful (a decision id must be named, else kit default):
- Card/Runtime/Elements/ElementStyle.cs:28-44 + BuiltInElements.cs:38-53 · 45 · authored per-row look options (tone, size s/m/l, align, width, frame) become classes; the only ref is `_3.3 R14.2` · Architect
- Card/Runtime/Sheet/Screen/BlockFrame.cs:38-41 (CardOptions.Emphases) · 45 · authored emphasis per block · Architect
Allowed: Card/Runtime/Blocks/About/ActionsBlockView.cs:63 `"cta"` kind (a role in ROLE_KEYS).

## AppShell (C2)
1. AppShell/Runtime/Main/MainScreenHost.cs:466 · 2, 20 · `_foot.AddToClassList(TsSurface.OverWorldClass)`: the page picks a surface step · K1/K4
2. AppShell/Runtime/Main/MainScreenHost.cs:238-240,484 · 10, 18 · the rail turns the bar, its icons and labels by inline `rotate` ±90 · K4 (TsNavBar rail form)
3. AppShell/Runtime/Main/CardAskOfferView.cs:84 · 14 · `maxWidth = Length.Percent(80)` in place of a token · K3 (TsBubble)
4. AppShell/Runtime/Main/Main.uss:13 + Wall/Runtime/Session/Screen/ArStatus.uss:4 · 3 · `width: 94%` written twice · K1 (one bar-width token)
5. AppShell/Runtime/Onboarding/Screen/Camera.uss:5,8-9,17-19,23,41,74-75,79,85 · 14 · picture and layout geometry in raw percents (92 %, 230 %, -40 / -60 %, 47 / 14 %, 88 %, 61 %, 36 %, 44 %) · K5 (entry skeleton)
6. AppShell/Runtime/Onboarding/Screen/Choose.uss:52-54,61 · 3, 12 · the same picture geometry again (-40 % -60 % 230 %, 30 % 50 %) plus 62 / 72 %: EntryPreview re-makes the camera view's picture · C2
7. AppShell/Runtime/Onboarding/Screen/Camera.uss:14-15,20,24-25,27,96-104 · 15, 3 · local entrance and scan motion (opacity / scale 0.4, 1.05, 1.03 as literals; own transitions) · motion kit / K4 (TsShowFrame scan)
8. AppShell/Runtime/Onboarding/Screen/Camera.uss:99 · 2 · `opacity: var(--ts-alpha-faint)` on the scan frame (a look in a page sheet) · K4
9. AppShell/Runtime/Onboarding/Screen/Camera.uss:34-35,45,70-72; Entry.uss:25-26,30,86-87,100-101,105,114,119-120,150-151; Choose.uss:34,37,62 · 16 · `font-size` set per element in domain USS (`--ts-entry-*`, `--ts-size-*`), not by a type role · K1 (entry type roles)
10. AppShell/Runtime/Onboarding/Screen/Entry.uss:22,36,46,98; Camera.uss:44,50,88; Choose.uss:22 · 9, 16 · `-unity-text-align` on the kit's `.ts-type` from a domain sheet · K2
11. AppShell/Runtime/Onboarding/Screen/Entry.uss:51-58 · 9, 13 · Playful-only rules (`.ts-style-balloons`) in a page sheet hide the kit fades and move the kit hills (-18 %, -8 %) · K5 / K1
12. AppShell/Runtime/Onboarding/Screen/Camera.uss:54,68,90; Entry.uss:73,81,115,133; Choose.uss:16,67-68 · 9 · rules on kit classes (`.ts-backdrop` hidden, `.ts-btn` margin / width, `.ts-chip`, `.ts-choice__opt` widths, `.ts-topbar__head` margin) · K5 (entry skeleton)
13. AppShell/Runtime/Onboarding/Screen/ScanFrameView.cs:16,44-45,74 · 3, 12, 15 · own scan frame: shares 0.24 / 0.2 / 0.78 / 1.7 / 0.62 and own breathe / lock timers beside TsShowFrame's «scan» look · K4
14. AppShell/Runtime/Onboarding/Screen/CameraPageView.cs:128 · 15 · own demo stepping loop (`Every(Beat)`) · motion kit
15. AppShell/Runtime/Notices/Notices.uss:13 · 9 · `.app-notices__item.ts-message--wide` targets a kit modifier · K4 (TsNotice Wide in a stack)

Doubtful: AppShell/Runtime/Explore/Screen/ExploreView.cs:26 · 2 · `Form = TsTopBar.Large` chosen by the page, no decision id in code · Architect.
Allowed (decision on record): EntryPageView.cs:103-108 `DecidedButton` faces (EN-22, AT-109; provisional per W3).

## Find (C2)
1. Find/Runtime/Screen/Minimap/MinimapView.cs:104-139 · 10, 12 · own minimap dots: inline width / height / radius / background colour beside TsMiniPlan (Wall form) / TsStatusDot · K4
2. Find/Runtime/Screen/Minimap/MinimapView.cs:15-16,150-155 · 3, 19 · chosen / faded states drawn inline (scale 1.5, opacity 0.35) · K4
3. Find/Runtime/Screen/Minimap/MinimapView.cs:124-126 · 13 · dot colour from CategoryPalette (marker code colours, see Wall 3) · Markers / K1
4. Find/Runtime/Screen/Results/ResultsListView.cs:41-47 · 12 · own empty state (VisualElement + TsText + TsButton) beside the kit's TsEmptyState · C2
5. Find/Runtime/Screen/Search/SearchUIHost.cs:146-147 · 2, 20 · `TsSurface.OverWorldClass` + `TsTopBar.SearchWorldClass` put on the row by the page · K4 / K5
6. Find/Runtime/Screen/Filter/FilterTrayView.cs:36 and Search/VoiceActivityIndicatorView.cs:28 · 35 · visitor words as C# strings («Clear filters», «Clear every filter», «Voice search in progress») · C2

## Media (C3)
1. Media/Runtime/Page/TimeRows.cs:64,88 · 2, 19 · TsButton kinds `"outline"` / `"glass"` by code; the chosen state is a kind swap (W3: the `Act` roles) · C3
2. Media/Runtime/Page/MediaItemPage.cs:502,515,522; TimeRows.cs:75,77; Pieces/AnimationOverlay.cs:98-105 · 12, 40 · the command rows built by hand with TsCommandRows' inner classes (KeyClass, MainKeyClass, TimeRowClass, GrowClass, TimeClass) instead of handing keys to TsCommandRows · K4, then C3
3. Media/Runtime/Page/MediaItemPanel.cs:69,97,265,283,290 · 40 · TsItemPanel's inner classes (Feature, Heading, Line, Lit) put on by the page · K3
4. Media/Runtime/Page/MediaItemPanel.cs:342-350 · 12, 2, 3 · own link card (thumb + words) with `TsMediaFrame.Thumb(thumb, "m", false)` size key and ThumbShare 0.25, beside TsPictureLink · K4
5. Media/Runtime/Page/MediaGalleryPage.cs:565,575 · 2 · `WallDot.Size = "s" / "m"` by grid density · K4 (TsMediaTile owns its dot)
6. Media/Runtime/Page/MediaTileView.cs:35-37 · 2 · the binder passes a size key into TsMediaTile (default "m", callers "s") · C3
7. Media/Runtime/Page/Pieces/VideoPiece.cs:33 · 11 · raw `new Image` for the video frames · K4 (TsStage / TsMediaFrame)
8. Media/Runtime/Page/Pieces/VideoPiece.cs:28 · 2, 26 · the page picks `TsMediaFrame.Letterbox` (a ground look) · K4
9. Media/Runtime/Page/Pieces/ModelPiece.cs:20-21,277-283; PanoramaPiece.cs:198-204 · 15 · own 16 ms ease loop (EaseShare 0.25, DegreesPerUnit 0.3) · kit Gestures / motion
10. Media/Runtime/Page/Pieces/ModelPiece.cs:67 · 2 · `EnableInClassList(TsMediaFrame.StageSolid, …)` from the page · K4

Doubtful: ModelPiece.cs:16,67 · 45 · the stage look («see_through» / «solid») comes from the media record · Architect (decision id).

## Wall (C3)
1. Wall/Runtime/Panel/World/WallPanel.uss:2-4 · 36, 22 · local tokens `--ts-wall-panel-line/-halo` defined in a domain sheet, pointing at the old names `--ts-ontap-line/-halo` (checklist 36 names them), read by WallPanelView.cs:26-27 · K1
2. Wall/Runtime/Markers/World/MarkerClusterView.cs:39,43,95,102,240,310 · 3, 13, 16 · cluster disc / count colours as literals, HSV pie shades, font ratio in code · Markers (v6) / K1
3. Wall/Runtime/Rules/StatusRamp.cs:32,41-46,141; CategoryPalette.cs:28; BadgeCategoryPalette.cs:35; MarkerVisualResolver.cs:60,150 · 3, 13 · marker colours and shade numbers in code · Markers / K1
4. Wall/Runtime/Markers/World/MarkerHaloEffect.cs:19,98,118-142; MarkerRippleEffect.cs:23,75,175-199 · 13, 15, 37 · own halo / ripple tints and fade-scale pulses · Markers / TsLight / motion kit
5. Wall/Runtime/Markers/World/MarkerView.cs:188,792-793; MarkerCircleGlyphView.cs:29,57; MarkerRingView.cs:34; MarkerLeaderLine.cs:70,126 · 11, 13, 15, 16 · uGUI world markers paint their own colours, font size, fades and line (no kit part, no token) · Markers (v6)
6. Wall/Runtime/Data/WallConfigData.cs:27,36; WallRuntimeSettings.cs:71,80,93,105; Markers/MarkerVisualSettings.cs:58-59; Markers/WallMarkerStyle.cs:48 · 45, 20 · per-wall look values (hex colours) in wall data / settings · Markers v6
7. Wall/Runtime/Rules/WallLife/WallLifeLooks.cs:29 (+ WallLifeLookRule.cs:49) · 45 · a colour «243,230,200» in wall-life look data, a colour knob · Wall life (U-LIFE-KIT)
8. Wall/Runtime/Rules/OnTap/OnTapScrimRule.cs:24 + OnTap/World/OnTapView.cs:104 · 13 · scrim tone by a `mode == "dark"` branch · K1 (per-look token)
9. Wall/Runtime/OnTap/World/OnTapView.cs:17-18; OnTapHost.cs:18 · 3 · MinScale 0.92, BunchMinScale 0.78, PartMaxPx 12 in code · K1
10. Wall/Runtime/Panel/World/PlaceWorldGroup.cs:43 · 3 · Room 1.15, MarkerRing 1.18, DiscShare 0.66 in code · K1 / K4
11. Wall/Runtime/Panel/World/WorldLayer.cs:18,616 · 3 · Gap 8, KeyStepPt 8 (= --ts-space-2, written again) · K4 (world container)
12. Wall/Runtime/Lines/World/WorldLineView.cs:73,112 · 37 · own `Sprites/Default` material and line colours (a line material outside the kit's line / light owner) · K1 / K4
13. Wall/Runtime/Panel/World/PictureQuadContent.cs:286,355-380 · 37, 3 · own shadow material and soft ramp (smoothstep 0.55..1) · TsLight
14. Wall/Runtime/Selection/SelectionHighlightController.cs:17 · 3, 15 · DefaultFade 0.15 s in code · motion kit
15. Wall/Runtime/Session/Screen/ArStatus.uss:4 · 3 · `width: 94%` (counted with AppShell 4; listed for its owner) · K1

Doubtful: Wall/Runtime/Rules/OnTap/OnTapComposeRule.cs:70-133 · 20 · runtime compose presets naming looks («Pill + glass discs», flat, bounce…) in the wall's runtime; only allowed as an App tab option sheet · Architect.

## WallTime (C3)
1. WallTime/Runtime/Control/Screen/TimeControl.uss:14,21 · 14, 42 · `bottom: 132px` / `120px`: fixed offsets dodging the bottom bar instead of the live dock room · K5 (skeleton dock room)
2. WallTime/Runtime/Control/Screen/TimeControl.uss:2-31 + TimeControlView.cs:77-91,171 · 36, 9 · domain classes in the kit prefix (`ts-time*`) · C3
3. WallTime/Runtime/Control/Screen/TimeControlView.cs:76-100 · 1, 8 · own UIDocument root + a floating TsPanel placed by px, not a kit dock / sheet skeleton · K5 (missing part: floating control dock)

## Guide (C4)
1. Guide/Runtime/Tour/Screen/TourCaption.uss:16 · 14, 42 · `bottom: 180px` fixed offset · K5
2. Guide/Runtime/Tour/Screen/TourCaption.cs:24, Tour/GuideTourHost.cs:310 (+ TourCaption.uss:3,11) · 36 · domain classes in the kit prefix (`ts-guide-*`) · C4
3. Guide/Runtime/Ask/Screen/GuidePanel.uss:20 · 9, 34 · ellipsis on the kit's `.ts-chip__words` from a domain sheet (hand overflow) · K2 (TsChip)
4. Guide/Runtime/Ask/Screen/GuidePanelView.cs:76-95 · 12 · the panel head built by hand (avatar, words, grabber, discs): missing kit part, open to U-KIT-SKELETONS · K5
5. Guide/Runtime/Mascot/Screen/AzuOnCardView.cs:29-30,82,222-223 · 15, 10 · own follow tick, carried scale 1.08, fade by inline `opacity` · motion kit / K4
6. Guide/Runtime/Mascot/Screen/MascotJumpView.cs:34,133,140-141 + Mascot/MascotPresence.cs:24-25 · 15, 3 · own jump tween (0.576 s, lift 60, scale 0.75 / 0.3, fade 0.2) by inline scale / opacity · motion kit
7. Guide/Runtime/Mascot/AzuPlacement.cs:54-62 · 3, 14 · Azu box 76 x 88 and gaps 6 / 4 / 12 / 4 pt in code · K1
8. Guide/Runtime/Show/GuideShowDirector.cs:47 · 3 · PillFrom 24 in code · K1

Doubtful: GuidePanelView.cs:272-273 · 2 · `new TsBubble(…, "none")` tail picked by the page (TsBubble Tails option) · Architect.
Allowed (decision on record): GuidePanel.uss:49-51 ask-offer ink (DC-48, DC-72; waits for TsBubble's «offer» role, K3); Mascots.uss:4-7 face pictures (DC-62/73, the one reader).

## Apps (C4)
1. Apps/LivingRoom/Scripts/SizeComparison/SizeComparisonBlockView.cs:79 · 6, 12 · the size shapes are a default `new TsPanel` inside the card block (glass on glass) standing in for a missing round-shape part (open to U-KIT-SKELETONS) · K3 / K5

## Domain demo folders (outside C1-C4, not counted)
- Wall/Dev/WallPanelDemo.cs:36,42,55,89 · 7, 11, 35, 14 · raw `new ScrollView`, literal words («No place with a card»), `paddingTop = 16`, inline whiteSpace · Wall
- Wall/Dev/WorldStatesDemo.cs:606-608 · 14 · dock geometry in raw percents (3 %, 2 %) · Wall
- Card/Dev/CardGalleryHarness.cs:77-81 · 7 · the gallery frame centred by inline left 50 % / translate -50 % (a host the app does not use) · C1

## Notes for the Architect
- No client passes a size / surface / kind key from the LOOK_KEYS list on TsPanel, TsIconButton, TsSegmented, TsField, TsVeil, TsNavBar fill/shape/indicator or TsPanelBar surface: those W3 removals hold. The open look arguments are the ones above (TsTap look, TsButton kind strings, TsMediaTile / dot / thumb size, TsBadge form, TsNavBar Halo, surface classes put on by pages).
- The biggest remaining shapes: the card's own element layer (Card 3-9), the uGUI world markers (Wall 2-6, wait for Markers v6), the onboarding sheets (AppShell 5-12), Media's hand-built command rows (Media 2-3).
- Not verified: what the screen shows (no prints read for this audit); Reduce Motion gating inside the motion loops listed.
