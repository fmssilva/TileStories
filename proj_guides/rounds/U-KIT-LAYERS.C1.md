# U-KIT-LAYERS · slice C1 (Card, Stories, Album Runtime) · W1 findings
Scope: `Framework/Card/Runtime` (210 .cs/.uss). `Stories/Runtime` and `Album/Runtime` hold only `*.words.json`: nothing to fix there.
Checked against acceptance 1-5, checklist 6-47 and the carried-in hero defect. Code only: not compiled, no Unity, no commit.
All paths below are under `TileStories/Assets/Framework/Card/Runtime/`.

## Changes (22 files, 34 edits)
### Carried in: the card hero's words in light looks (S1's losses)
- `Blocks/Media/Media.uss:90-101`: S1 left two dangling selector lists. The first merged eyebrow, subtitle and the no-halo words into `.card-hero__text`'s margin and padding. → dropped. The words now take their look from kit type roles.
- `Blocks/Media/Media.uss:~200`: `.card-hero--plate` eyebrow, title and subtitle had merged into `.card-hero--split_then_now .card-hero__picture` (position relative, width auto, flex-grow 1 on the plate's words). → dangling lines dropped.
- `Blocks/About/HeaderBlockView.cs:283-290` + new `DressWords` (before `PlacePicture`). Before: the hero's TsText had no role (body) and no ink, so the words were white-less and small on a light fade. → kit type roles:
  - title: `display-xl` (`--ts-display-size` = `--ts-size-hero`; DisplayFitRule fits it), on `scrim`, bare as LY2-14 asks;
  - eyebrow: on `scrim`;
  - subtitle: `body`, on `picture` (the kit's halo shadow and outline), or on `scrim` in Edge Scrim;
  - the plate (no picture): `title`/`body` in the card ink, nothing on.
  Screens: the card hero on every place (About), all 4 looks.
- `Blocks/About/HeaderBlockView.cs:33-36,122-125,329-332,398-399`: the Then/Now labels were TsText that had lost their plate. → kit `TsBadge` (default form). `ThenLabel`/`NowLabel` are kept, as the badge's `Text` (tests read `.text`). Screen: the split_then_now hero.
- `Elements/ComposedBlockView.cs:62`: the preview's cut fade was a bare VisualElement that had lost its PNG and tint. → kit `TsFade` (no args). `Elements/Components.uss:~305`: place and height only, `top: auto`. Screens: every composed block preview on the card.
### Dangling selectors (the same S1 fault, elsewhere)
- `Elements/Components.uss:35-37`: accent-tone words merged into the inverse plate's padding. → dropped.
- `Elements/Components.uss:~148`: pull-quote paragraphs merged into `.ts-el-list`'s leading. → dropped.
- `Elements/Components.uss:~186`: every full-bleed media frame took `--ts-el-page-top-bleed` (-24 px margin-top). → dropped.
  Screens: story pages and full views (pull quote, list, full-bleed picture).
### Extra layer / own face (6, 9, 26, 39)
- `Sheet/Screen/PoiCard.uss:446-449`: Playful painted a PNG 9-slice panel (`panel-up.png`, `panel-up-d.png`) on `.card-block-slot--framed`, on top of the slot's TsVeil glass, i.e. a second face. → removed; the slot shows only the kit glass. Screens: every framed card block, Playful light and dark.
- `Sheet/Screen/PoiCard.uss:437-444`: `.ts-card-time-chip { height: 36px … }`. It is a dead rule (ChipName is a `name`, not a class), carried a fixed number (14) and a `ts-` domain class (9). → removed; the TsChip keeps its kit size. Screen: card time chip (WallTime away).
### Look arguments on TsText removed (2, 16, 32: kit role defaults)
- `Quiet = true` on `caption` (caption is already ink-2): PullQuoteBlockView:34, StatusBlockView:45, SwatchesBlockView:82 (x2), PlaceInArBlockView:31, ShowOnWallBlockView:39, NavContentsBlockView:239, CollectBlockView:53,59, KnowledgeCheckBlockView:65,69, PollBlockView:53, ComparePointsBlockView:39, PersonBlockView:30, StoryChaptersBlockView:57, PracticalInfoBlockView:74, TodayMapBlockView:57, WallLocatorBlockView:52,53.
- `Quiet = !big` QuickFactsBlockView:114. `Quiet = true` on `body` FeedbackBlockView:50 (now the body ink).
- `Weight = "bold"` on `label` (label is already bold): SwatchesBlockView:81, PollBlockView:144, ComparePointsBlockView:39, PracticalInfoBlockView:74.
- `caption {Weight=bold}` → role `label`: PullQuoteBlockView:32, TodayMapBlockView:38,48.
- `Caps = true` on `eyebrow` overrode the look's `--ts-eyebrow-caps`. Now the look decides: FunFactBlockView:104, QuickFactsBlockView:44, BlockStackView:567.
- `Elements/MediaFrame.cs:73,75`: the caption was `body {Size=s, Quiet}` and is now role `caption`; the credit `small {Quiet}` is now `small`.
- `Elements/LineElement.cs:26`: `Weight = "bold"` on the title element was removed; the `title` role decides.

## Not fixed: needs a kit part (K1/K2) or a developer decision
1. (6, 21) **Glass on glass**: `TsPanel("nested")` inside a framed slot that already wears TsVeil glass. FunFactBlockView:104, CollectBlockView:48, KnowledgeCheckBlockView:77, PersonBlockView:35, and `new TsPanel()` KnowledgeCheckBlockView:67. Two glass layers stack their alpha, so the panel reads near-opaque: likely the «opaque detail card panels». Kit (K1) should make "nested" = the raised effect over a clear face when it sits on a glass, or the blocks drop the inner panel. Developer/Architect decides. Screens: Fun fact, Collect, Knowledge check, Person blocks.
2. (1, 32) `Sheet/Screen/BlockFrame.cs:31`: the block frame is a `TsVeil` (role: over a piece), not the kit `TsPanel` (container on the one glass). The biggest part is TsPanel. Changing it moves `PartCount`/tests, so it is for W4. Screens: every framed block.
3. (45, 20) Look in card data (per wall/POI): `Data/CardConfigData.cs:53-61` (section start, divider, divider_image, colour, intensity 0.12, tint_depth 120, motion), `:135-139` (nav item icon_selected, color, section_style), `:207` block `emphasis` (`BlockFrame.Apply` emphasis classes), `:81` open_row_emphasis. Element rows' tone, size, align, width, frame (`Elements/ElementStyle.cs:25-46`; `SizeOf` → TsText.Size in Line/Prose/PullQuote/Callout/List elements). The header's `words_on_picture`/`tone_spread` fields (HeaderBlockView:287-289). All are developer decisions; nothing removed.
4. (13, 3) Family tone painted from C#: `Navigation/Screen/NavTint.cs` sets `style.color`/`backgroundColor` from a token (CalloutElement:81, LineElement:67, ListElement:91-92, ProseElement:63-65, PullQuoteElement, NavContentsBlockView:134). It is a second painter beside the kit's hues. It needs a kit «family ink» option on TsText/TsIcon (K2); then NavTint goes.
5. (3) `Rules/Sheet/HeroWordsRule.cs:22-23`: the tone and scrim gradient stops are literal alphas in a card rule. They belong in a theme token (K1).
6. (36, 14) `Elements/ElementTokens.uss`: defines `--ts-el-*` and `--ts-page-card-gap` in a domain sheet, with px literals (-16, 48, -24, 280, 10 px). They should move to the theme (K1); the sheet stays as the reader. Kept, because Components.uss and C# read them.
7. (16) Forced capitals: `ElementStyle.Capitals` (LineElement:63 eyebrow, CalloutElement:75) upper-cases in every look, past the kit's `--ts-eyebrow-caps`. TsText caps is `ToUpperInvariant` (no language rules). The kit should take language-aware caps (K2), then these two calls go.
8. (19) Local state weight: StatusBlockView:89 (current step bold), NavContentsBlockView:205 (read/unread bold or regular). These should be the TsListRow/TsText state (K2/K3).
9. (13, 15) `OnWall/World/CardOnWallView.cs:51`: the enter motion is branched by look (`IsPlayful` → bounce_anchor, else rise). It should be a kit motion token per look.
10. (8) `TsIcon` hero line symbol (HeaderBlockView:101): its ink lost `--ts-on-scrim` in S1, and the kit has no on-picture icon ink outside `.ts-ibtn--over-media`. Needs a kit `TsIcon` «on picture» (K2). Until then the symbol takes the sheet ink (dark on the picture in light looks).
11. (S1) Spotlight ring `.card-hero__ring` (HeaderBlockView:126): it lost its accent ring. There is no kit part for «focus ring on a picture» (TsRingMark is a status ring, ink-2, el sizes). Kit part needed (K3/K4). Screen: spotlight_crop hero.
12. (S1) Media frame corners: `--ts-el-media-radius` was removed from `.ts-el-media__frame`, so the story pictures are square. `CardImage`/`MediaFrame` are the card's own frame beside the kit `TsMediaFrame` (12, second version). Moving them to TsMediaFrame is a bigger change and needs a plan (W3/W4).
13. (2) Other look options still passed: `Minor = true` on TsButton/TsIconButton (7 places: PlacedModelChipView:35, CardMiniFace:81, ActionsBlockView:63, FunFactBlockView:108, PracticalInfoBlockView:72, …), `TsDivider(..){Strong=true}` PullQuoteElement:33, `LeadRule` MediaPreviewView:43, `TsBubble{Plain}` DialogueBlockView:168, `TsProgress{Marks}` CardMiniFace:93. Kinds that are a role (main/tonal/cta/text/plain, suggestion/filter, nested) are kept as roles. Each needs a kit default or a developer call.
14. (18) Hand order: WallLocatorBlockView:119-120 SendToBack, CardOnWallView:95 tape BringToFront, CardFlowHeader:64, PoiCardSheetView:215,440. These are layering of the card's own chrome; check in W2.
15. For W4 (shared files): `kit_lint` asks to lower the `PoiCard.uss` literal allowance in `UiKitGuardTests.cs` (now 0 allowed 1).

Not checked here (Unity guards / prints): 7 demo = app, 21 seen-alpha, 28 content under chrome, 29 dropped elements, 33 ink vs face, 35 literal words, 37-39, 46-47.

## W3 (after W2-pages; code only, not compiled)
Paths under `TileStories/Assets/Framework/Card/Runtime/`.
### Changes (19 files)
1. **The opaque card, first cause.** `Sheet/Screen/SectionSheets.cs:104`: each family run's sheet was painted with `--ts-family-<k>-glass` (alpha .55, raw `backgroundColor` through `NavTint.Fill`, no Seen), under the TsVeil block frames and the nested TsPanels, all inside the TsSheet glass. → that line is removed and the sheet paints no face of its own; its living light (TsLight) stays. The header comment says so. Screens: every card section (About, Stories, Media, Visit, Play) in 4 looks. `SectionSheetRule.GlassOf` is now redundant; it is kept because tests read it.
2. **Acts, not kinds** (K3's `TsButton.Act` / `TsIconButton.Act`):
   - explicit "main" dropped (it is the default): PlaceInAr:30, Collect:58, Dialogue:55, TodayMap:58;
   - "tonal" → `Act = SecondaryAct`: ShowOnWall:36, Feedback:141, Dialogue:56, Related:45, Actions pill row:63;
   - "text" → `QuietAct`: FunFact:108;
   - icon "plain" → `TsIconButton.QuietAct`: Feedback:150;
   - "cta" kept (decided CTA kind, surface plan A).
3. **`Minor` dropped** (W2: a swapped look argument): ActionsBlockView:63, FunFactBlockView:108, PlacedModelChipView:35, CardMiniFace:81,83 (avatar), PersonBlockView:28 (avatar), NavBarView:24 (avatar), PracticalInfoBlockView:72.
4. **W1 wrong fix**: caption{bold} → `caption-label` (K1's strong role; no longer the bigger `label`): PullQuoteBlockView:32, TodayMapBlockView:38,48.
5. `TsDivider{Strong=true}` dropped → kit default: CalloutElement:13, PullQuoteElement:33.
6. **Double halo**: `Blocks/About/HeroWordsOnPicture.cs` `Fit` → `LayHalo(false)`. The mirrored back labels (raw Labels with no look rule left) are no longer laid; the kit's `TsText On="picture"` (DressWords) is the halo. The layer and the `HaloLabels` API are kept.
7. `Blocks/Media/Media.uss` `.card-hero__label`: the own padding on the kit TsBadge was dropped; only its place remains.

### W1 changes that stay, with a reason
- `ComposedBlockView:62` `TsFade` with no args: right at the caller. The kit has no default stops for `.ts-fade` (Surfaces.uss:266), so it draws nothing (S1 had already lost the old PNG). **K1:** give `.ts-fade` a default `--fade-stops` (a «cut» ramp token); the caller stays as it is.
- Hero title `display-xl` (DressWords): no bold display role exists yet. **K1:** a strong display role (`display-xl-label`, or a `hero` role with the narrow size that DisplayFitRule or the token carries); then DressWords takes it. `card-hero--narrow` is still set and styles nothing (redundant name, kept). W4: `PoiCardHeroSceneTests:124` asserts `--ts-size-hero-narrow`.

### Still open (owner named)
- **K1 effect-only nesting:** `CardPagerView.cs:47` (page cue TsPanel) and `CardTextView.cs:61` (word pop TsPanel) need no caller change; `TsVolume.InsideGlass` (K1 W3) makes them effect-only. The same goes for the four `TsPanel("nested")` of W1 open item 1 and for the TsVeil block frame. W4 prints.
- **K2, family role:** `SectionOpenerView.cs:28-36,64-65`, the filled family pill and line painted by NavTint. It needs a TsBadge/TsChip family hue role (`TsSurface.Hues` exist; no badge/chip reads them). Then NavTint.Fill goes. W1 open item 4 (NavTint inks) is the same need.
- **K2/K3, row:** `CompactRowView.cs`, its own row. TsListRow is a VisualElement with TsTap, while the compact row's public `Toggle`/`FullView` are Buttons that tests read (`ExpandableBlocksTests:166-174`, `CardGalleryChecks:247-252`, `CardPagerView:72`). The swap needs a pressable TsListRow (or tests repointed to `row.Answer`), so it is for W4.
- **K4, TsMediaFrame:** `CardImage.cs:26` `Plain = true`. CardImage, the motion and the region maths read `PlainPicture`. Dropping Plain needs TsMediaFrame's masked picture to expose the same picture element (K4 open items, `TsMediaFrame` radius roles). Same with W1 open item 12.
- **K3/K4:** `MediaPreviewView.cs:109,195` `tile.Root.Shape = "square"/"big"`. The first-big layout is the grid's job (`TsMediaGrid.BigSpan`).
- **K1 tokens:** `Rules/Elements/ElementMotionRule.cs:17-28` (reveal .36 s, stagger .06, rise 16 / slide 24 px, zoom 1.06 / 28 s, parallax .1) and `HeroWordsRule.cs:22-23` stops. No such tokens in the theme yet, and adding them needs the asset + regen (Unity).
- **Developer, with prints:** `CardMenuOverlay.cs:57`, the popover scrim (decided clear, P4.4b) that is now the TsVeil default.
- **W4 tests:**
  - `SectionSheetSceneTests.cs:184-185` asserts the sheet's background = family glass; it should now be clear;
  - `PoiCardHeroSceneTests.cs:457,492` and `PoiCardBrightPageSceneTests.cs:238` expect halo back labels;
  - `PoiCardHeroSceneTests:124` narrow size;
  - buttons that were tonal are now glass (secondary act), so print them.

## W3b (K1's W3b names wired; code only, not compiled)
Paths under `TileStories/Assets/Framework/Card/Runtime/`.
1. `Blocks/About/HeaderBlockView.cs:413` DressWords: the hero title is `display-xl-label` on a picture and `title-label` on the plate. The decided bold is back, through the role. DisplayFitRule still fits it (BaseRole).
2. `Rules/Elements/ElementMotionRule.cs:17-28`: the 11 consts are now static properties of the same names, read with `KitTheme.Number`:
   - EnterLine `--ts-cmp-element-enter-line`, RevealRise `--ts-cmp-element-rise`, SlideDistance `--ts-cmp-element-slide`;
   - RevealDuration `--ts-duration-slow`, Stagger `--ts-duration-element-stagger`, ZoomPeriod `--ts-duration-element-zoom`;
   - MaxStaggerSteps (rounded int) `--ts-cmp-element-stagger-steps`, ParallaxFactor `--ts-cmp-element-parallax`, ZoomMax `--ts-cmp-element-zoom-max`, PanShare `--ts-cmp-element-pan-share`, StrongFactor `--ts-cmp-element-strong`;
   - PanPeriod stays HeroMotionRule's const.
   No const context reads them (checked: the tests read them as values).
3. `Rules/Sheet/HeroWordsRule.cs:21-41`: the gradient stops and tone shares now come from the theme.
   - ToneStops and ScrimStops are properties built from `--ts-cmp-hero-tone-stops` / `--ts-cmp-hero-scrim-stops`. The tokens live in the mode lists, so they are read with the current mode's resolver (`ThemeAsset.ResolverFor`; first mode when none is shown); x = at, y = alpha.
   - ToneWidth / ToneHeight / ToneAcross read `--ts-cmp-hero-tone-width` / `-height` / `-across`.
   - ToneDense / ScrimDense were 0.38 / 0.36, a copy of a stop's x. They are now read from the tone's 2nd and the scrim's 3rd stop, so each number exists once.
   - The names are kept (LookKitRulesTests reads ToneDense / ScrimDense / Layer).
4. `ComposedBlockView:62` `new TsFade()` is unchanged: K1's default `--ts-surf-fade-cut` now draws the cut.
- **W4:**
  - These C# reads go to the theme asset (`ThemeController.Load` → resolver), not the USS, so they need no regen. The asset rows are K1's; check that they resolve on the first Unity run.
  - `PoiCardHeroSceneTests:124` (narrow size).
  - `HeroWordsRule` header comment still quotes the prototype's numbers as history; drop them in W4 if the guard counts comments.
