# U-CL audit: CARDBLOCKS (Card blocks + Apps runtime UI)

Scope: `TileStories/Assets/Framework/Card/Runtime/Blocks/**` (every block) and `TileStories/Assets/Apps/**` runtime UI (only `Apps/LivingRoom/Scripts/**` has runtime UI; no `.uxml` exists in scope). Read-only audit, 15 Dec 2026. All paths below are relative to `TileStories/Assets/`.

How the reading was done (honest note): every `.uss` in scope was read in full (comments stripped, one line per rule, line numbers kept). Every `.cs` was read through a line filter that keeps class/field declarations, every `new X`, `AddToClassList`, `style.*`, `CardIcons`, `Ts*`, colour/number lines, `.Add(` and `ClassList` lines; pure comment lines, braces and `using` were dropped. The `BuiltInBlocks.*.cs` / `Block*.cs` definition files were scanned with a grep for `style.`, `Painter`, `Color`, `VisualElement`, `AddToClassList`, `new Ts`, `uss`: no look code in them except `BlockFieldReader` colour parsing of swatch content (OK). The earlier audit U-CH was not used as proof. Out-of-scope files I also read to judge the blocks: `Card/Runtime/Sheet/Screen/CardIcons.cs`, `CardImage.cs`, `CardTextView.cs`, `CardParts.uss`, `CardTokens.uss`, `Card/Runtime/Navigation/Screen/Navigation.uss` (nav-contents rules only), and the kit headers/APIs of `Services/Runtime/Ui/Components/*` + `Icons/UiIcons.cs`.

Short form for tokens: `§name` = `var(--ts-name)`. «CT» = `Card/Runtime/Sheet/Screen/CardTokens.uss` line 10 (`.ts-card.ts-theme-default { --ts-… : <px literal> }`), a Card-private token layer that is NOT in `Theme.default.uss`.

## Headline

- Of the ~19 kit components instantiated in the whole scope (`new TsText`×5, `TsButton`×1, `TsChip`×3, `TsIcon`×3, `TsListRow`×2, `TsChevron`×3, `TsTimeline`×1, `TsAnimatedIcon`×1) versus ~195 look-bearing local nodes (90 `new Label`, 23 `new Button`, 13 `CreateVector`, 18 `CardIcons.Create()`, 16 `CardImage`, plus ~35 local-look `VisualElement`s: dots, tracks, rings, panels), about **9 %** of the look-bearing nodes are kit.
- Every block USS is a **domain look sheet**: 102 `font-size` declarations, 45 `-unity-font-style`, 106 `background-color`, 73 `border-radius` in the 10 USS files. The values are `var(--ts-…)`, but they re-style text, buttons, panels and bars that the kit already has as classes.
- **Three icon systems** coexist inside the blocks (CardIcons USS icon, CardIcons.VectorGlyph, kit TsIcon). Hint verified: `VectorGlyph` paints **14** own shapes (`CardIcons.cs:133`).
- No block uses `TsPanel`, `TsPanelBar`, `PageTopBar`, `TsIconButton`, `TsSegmentBar`, `TsProgress`, `TsDots`, `TsBadge`, `TsTile`, `TsBubble`, `TsChoice`, `TsStamp`, `TsPointMarker`, `TsMaskedImage` or `TsMediaFrame` (grep over scope: 0 hits for each).

---

## A. Pages and skeletons

Notation per node: `node <- built from now (path:line)  ->  should be`. «L» = own element + domain USS class. «K» = kit. Every block root is `VisualElement.card-block.card-<x>`; the card page frame/head/section are outside this scope (Card/Runtime/Sheet). Each block is one page section; the section frame around it (heading, open/closed) is Card-owned and not audited here.

### A.1 About family (`About/About.uss`)

**header** (`HeaderBlockView.cs`, About.uss:10-42, Media.uss:50-380) the only block with a head bar and a hero.
```
Root .card-header (HeaderBlockView.cs:105-106) L container
 +- _title Label .card-header__title (:107-109; About.uss:15-32: own font-size §size-heading, bold, ink, ellipsis, opacity/translate fade)
 |     -> PageTopBar title / TsPanelBar title (kit head); text = TsText heading     [bar, CB-55]
 +- HeroPart .card-hero (:111-112; Media.uss:50)
     +- ToneLayer .card-hero__tone (:145; TonePainter scrim painted in C#, HeroWordsOnPicture.cs:70-71)  -> TsMaskedImage scrim / missing in kit (hero)
     +- Frame .card-hero__frame (:113) > Media .card-hero__media (:115)
     |    +- Picture CardImage (:151) L -> TsMaskedImage / TsMediaFrame
     |    +- SecondPicture CardImage + ThenLabel/NowLabel Labels (:152-157) -> TsMediaFrame + TsBadge tag
     |    +- Ring .card-hero__ring (:158; Media.uss:380 own ring)  -> TsPointMarker ring / missing (spotlight)
     |    +- LoopFrames VE (:160) video frames background  -> missing (video surface)
     |    +- ModelView ModelTurntableBlockView (:162) -> see A.5
     +- Foot .card-hero__foot (:118) > Text .card-hero__text (:121)
     |    +- Eyebrow TsText("eyebrow") (:123) K  (+ local colour/margin overrides About.uss: Media.uss:160)
     |    +- HeroTitle Label .card-hero__title (:125; Media.uss:174 font-size §size-hero bold) L -> TsText display/title with an over-picture option
     |    +- Line > LineSymbol TsIcon (:132) K + Subtitle Label .card-hero__subtitle (:127; Media.uss:210) L -> TsText body
     +- Actions .card-hero__actions (:139) holds the Actions block's primary button, restyled Media.uss:236-330 -> TsButton glass over-media
     +- HaloLayer + halo Labels copied per word (HeroWordsOnPicture.cs:73-75,154-194) -> missing in kit (text halo kind)
```
**status** (`StatusBlockView.cs:40-63,130-136`, About.uss:443-529)
```
Root > main > Ring VE .card-status__ring (:45; About.uss:443, bg image = wall ring PNG About.uss:459-463, tint C# :113) L  -> TsStatusDot / TsRing / TsPointMarker (verify) ; PNG as icon: CB-17
        > words: Heading Label (:52) L -> TsText caption ; Level Label (:54) L -> TsText heading ; UnknownMark Label (:47) L
 > ScaleRow .card-status__scale (:61) > Step Box/Ring(small)/Name Label (:130-136) L -> TsProgress segments + TsText caption   [missing in kit: 5-step scale]
```
**quick_facts** (`QuickFactsBlockView.cs`, About.uss:57-228; 4 looks rows/chips/grid_hairline/big_numbers)
```
Root > cell .card-facts__cell (:135) > Label .card-facts__label (:139) + Label .card-facts__value (:137)  L -> TsListRow (rows), TsChip (chips look: About.uss:79-89 own chip = bg surface-2 + radius-l), TsText label/stat (big_numbers About.uss:115)
 > Life .card-facts__life (:46) > _lifeLabel TsText("eyebrow") (:48) K (+ override About.uss:163) > rail .card-facts__rail (:50) > band/line (:53-57) + dots: Hit/Mark/Words Label (:150-160; About.uss:190-228) L -> TsTimeline / TsDots (verify) 
```
**fun_fact** (`FunFactBlockView.cs:105-124`, About.uss:232-281)
```
Box .card-fun__box (:113; own surface-2 + radius-m + padding; postcard border-left accent + rotate About.uss:275) L -> TsPanel (raised/solid)
 +- Heading TsText("eyebrow"){Caps} (:109) K  (colour/margin overridden About.uss:241 `.ts-type.card-fun__heading`; C# resets colour :65)
 +- CardTextView x2 (:111) L -> TsText body
 +- Hint VE (:115) > TsIcon("turn") (:117) K + HintWords Label (:110; About.uss:261) L -> TsText caption
```
**pull_quote** (`PullQuoteBlockView.cs:21-36`, About.uss:285-329): CardTextView L + Author Label (:30) + Source Label (:32) L, serif look = own left border accent (About.uss:289) -> TsText (quote) + TsText caption; panel -> TsPanel? (verify).
**process_steps** (`ProcessStepsBlockView.cs:73-94`, About.uss:336-385): Row > marker > Number Label disc (:83; About.uss:343 accent circle) + Rail VE (:84; About.uss:357) ; body > Title Label (:89) + CardTextView. L -> TsTimeline (vertical) / TsPointMarker numbered disc.
**swatches** (`SwatchesBlockView.cs:81-93`, About.uss:390-433): Cell > Sample VE (:83; colour = content, set C# :53, allowed) + words Name/Code/Note Labels (:86-88) L -> TsText body/caption; swatch sample = missing in kit.
**actions** (`ActionsBlockView.cs:80-90`, About.uss:533-629; looks circles / pill_row / sticky_cta)
```
Root .card-actions > Button .card-action.card-tap (+ .card-pill) (:83-85) > Icon CardIcons.Create() (:82) + Label (:82)   L  -> TsButton (pill_row, sticky_cta = cta) / TsIconButton with label (circles)
```
**rich_text** (`RichTextBlockView.cs:68-77`, About.uss:46-53): CardTextView body + Section Box > Heading Label (:72; About.uss:46 §size-heading bold) + CardTextView. L -> TsText heading/body.

### A.2 Stories family (`Stories/Stories.uss`)
**person** (`PersonBlockView.cs:22-41`, Stories.uss:14-77): top > Monogram Label disc (:27; Stories.uss:20 circle, accent border, own font) + words Name/Role Labels (:31-34) + CardTextView; `--card` look = own panel (Stories.uss:62: surface-2, radius-m, accent top border). L -> TsPanel + TsText + monogram disc (missing in kit).
**story_chapters** (`StoryChaptersBlockView.cs:65-86,153-168`, Stories.uss:80-163): Progress segments VE x n (:153; Stories.uss:85 own pill segments read/current) + Counter Label (:70) + Chapters/Track/Chapter pages (Title Label :45 + CardTextView) + Nav: two `Button.card-pill` with Label (:158-168; Stories.uss:143-163). L -> TsProgress (segments, count in words), TsText, 2x TsButton (tonal / main).
**dialogue** (`DialogueBlockView.cs:60-76,186-217`, Stories.uss:207-298): Thread > Bubble VE (Speaker Label + Text Label) (:186-191; Stories.uss:211-237) L -> TsBubble (Mine for the visitor, Unsigned/Signed); Choices Button+Label (:198-203; Stories.uss:256-268 bordered row) L -> TsChoice list; Continue/Again `Button.card-pill` (:207-217; Stories.uss:278-298) L -> TsButton.
**compare_points** (`ComparePointsBlockView.cs:38-56`, Stories.uss:170-200): 2 sides, each Ring VE reusing `card-status__ring` (:44) + UnknownMark + Title Label + Level Label. L (as status).
**timeline** (`TimelineBlockView.cs:43-45,102-107`, Stories.uss:7): `new TsTimeline(TsTimeline.Events)` K (:43); paragraphs CardTextView; Stories.uss:7 margin only. **Kit use correct** (Date/Title are TsTimeline's own).

### A.3 Visit family (`Visit/Visit.uss`)
**practical_info** (`PracticalInfoBlockView.cs:69-79`, Visit.uss:7-36): Row > Icon CardIcons.Create() (:69; Visit.uss:15 disc surface-2) + words Label label/value (:74-75). L -> TsListRow two-line with TsIcon leading.
**related** (`RelatedBlockView.cs:47-74,162-169`, Visit.uss:240-295): Track ScrollView (:51) > Card VE (image CardImage + Title Label, :162-167; Visit.uss:250 surface-2 radius-m) L -> TsTile; NextRow > Next Button (:60) > TsChevron K (:63) + NextTitle Label (:65; Visit.uss:278 pill) L -> TsListRow with TsChevron trailing.
**today_map** (`TodayMapBlockView.cs:35-75`, Visit.uss:173-229): Bridge > then(side label Label :43, CardImage :45, title Label :46) + TsChevron arrow K (:51) + now side; Map CardImage (:64); Coordinates Label (:65); Directions `Button.card-pill` (:67-70; Visit.uss:229 accent). L -> TsMediaFrame, TsText caption, TsButton cta.
**wall_locator** (`WallLocatorBlockView.cs:54-92,198-229`, Visit.uss:48-167): Strip > Track (line VE :62, dots VE :212, Self VE :65, You ring VE :68) + legend (LegendItem :198, marks as VEs) L -> missing in kit (a strip with places and a «you» ring); NeighbourRow > 2 x `Button.card-locator__neighbour` (:220) > TsChevron K (:224) + title Label (:226) L -> TsButton tonal / TsListRow.

### A.4 Play family (`Play/Play.uss`)
**knowledge_check** (`KnowledgeCheckBlockView.cs:75-115,251-276`, Play.uss:8-262)
```
Root > Counter Label (:79) L -> TsText caption
 > Stage .card-quiz__stage (:81; Play.uss:23 own surface-2 + border + radius) > Prompt Label (:83) + SwipeHint Label (:85)   -> TsPanel + TsText heading/caption
 > ChoicesRow > Choice Button.card-quiz__choice (:251-262; Play.uss:83 border §choice-border, correct/wrong border colour 115-119) + CardImage (:251) + Text Label (:251) + Mark VectorGlyph tick/cross (:256)  L -> TsChoice (+ correct/wrong state missing) + TsBadge correct; mark -> TsIcon check/close
 > Result .card-quiz__result (:91; Play.uss:199 own panel + left border) > VerdictRow > VerdictMark VectorGlyph (:95) + Verdict Label (:97) + Explanation Label (:99)  -> TsNotice / TsPanel + TsText
 > Nav > 2 x Button.card-pill + Label (:266-276; Play.uss:242-262 -- third copy of the same nav-button rule set) -> TsButton
```
**poll** (`PollBlockView.cs:56-68,159-182`, Play.uss:269-326): Question Label (:59) L; Options > **TsListRow** (:159) K with `.card-poll__option` + local Fill VE (:163; Play.uss:285), Caption Label (:166), Percent Label (:167), Mark VectorGlyph tick (:165), End VE (:179). Row = K, its result parts = L -> TsListRow trailing (TsIcon check, TsText) + TsProgress bar for the fill; Thanks Label (:63) -> TsText caption.
**collect** (`CollectBlockView.cs:52-95`, Play.uss:337-444): Tile VE (:55; Play.uss:337 own panel) > Stamp VE (:57; Play.uss:347 own 56 px framed box) > StampStar VectorGlyph (:59) ; Series/ItemName Labels (:64-66); Add `Button.card-pill` > AddMark VectorGlyph tick (:77) + AddLabel (:79); Progress Label (:84) + Track VE + Fill VE (:86-88; Play.uss:437-444). L -> TsPanel, **TsStamp** (collected state, size m), TsButton positive/tonal, TsProgress bar (thin), TsText caption.

### A.5 Media family (`Media/Media.uss`)
**gallery** (`GalleryBlockView.cs:62-85,221-226`, Media.uss:392-571; looks carousel/grid/filmstrip/stack/media_look): Track ScrollView (:65) > Shot VE .card-gallery__shot (image CardImage :221 + caption Label :221) ; Dots VE x n (:149; Media.uss:420) ; Count Label (:82) ; Main CardImage + MainCaption. L -> TsMediaFrame (+Caption), TsDots, TsText caption; tapping opens `PictureViewer` (outside scope).
 - **media_look** (`GalleryMediaLook.cs:52-75`, Media.uss:1121-1190): Overline VE (:54) with rule + OverlineWords TsText eyebrow K (:59), Sentence TsText title K (:62), Mosaic VE tiles (MediaTileView, outside scope), **Explore TsListRow K** (:66) + TsIcon("chev") K (:68) but recoloured by Media.uss:1190; Wow disc VE (:72; Media.uss:1142 own accent disc, radius 50 %) > TsAnimatedIcon K (:74). Disc -> TsIconButton main.
 - **lightbox** `.card-takeover*` (Media.uss:512-571): own full-page `background §bg`, chips strip overriding `.ts-chip__words` (550).
**before_after** (`BeforeAfterBlockView.cs:34-63`, Media.uss:580-644): Frame > After/Before CardImage (:40,43) + Clip + Handle VE (:47) > Knob VE (:49; Media.uss:619 own 48 px disc) + 2 label Labels (:52-57; Media.uss:629 own tag). L -> TsMediaFrame + TsBadge tag; compare handle = **missing in kit**.
**zoom_image** (`ZoomImageBlockView.cs:25-38`, Media.uss:652-679): Frame (ZoomPanSurface, outside) + Caption/Hint Labels (:32-35). L -> TsMediaFrame + TsText caption.
**hotspot_image** (`HotspotImageBlockView.cs:69-101,240-270`, Media.uss:688-866)
```
Frame > Image CardImage (:78) + Spot Pin Button.card-hotspot__pin (:241) > Number Label disc (:243; Media.uss:719 own numbered disc) + Jump badge VE > CardIcons.Create() open_block (:265-270; Media.uss:741 literal -6px)   L -> TsPointMarker (numbered disc, link badge, chosen ring)  [exists in kit]
Loupes VE > Loupe Button (:246; Media.uss:776 72 px round crop) + LoupeImage + LoupeRing   L -> missing in kit (loupe)
Hint Label (:83) ; Detail VE (:85; Media.uss:827 own panel) > heading (Number Label :89 + Title Label :91) + CardTextView  -> TsPanel + TsText
```
**model_turntable / panorama / preview base** (`PreviewBlockView.cs:66-101`, Media.uss:1040-1100): Frame > Surface VE (:76; render texture bg :263) + Fallback CardImage (:78) + Loading Label (:80; Media.uss:1067 own tag) + TeaserName Label (:86) + TeaserOpenButton Button.card-video__overlay (:88-93) > VectorGlyph FullScreen (:90); Hint Label (:97). L -> TsMediaFrame (one control: TsIconButton S glass `expand`), TsBadge tag, TsText caption. `ModelTurntableBlockView.cs` / `PanoramaBlockView.cs` add no UI of their own (inherit PreviewBlockView).
**video** (`VideoBlockView.cs:48-73`, `VideoPanel.cs:56-127`, Media.uss:877-1033)
```
Root > Panel VideoPanel > Surface .card-video__surface (:60) > Poster CardImage (:63) + Frames VE (:64) + PlayOverlay Button.card-video__overlay (:66-71) > VectorGlyph Play (:68)
      > controls (:77) > PlayButton Button.card-audio__play (:79-85, borrows the audio block's classes) > VectorGlyph (:82) + words Labels (TimeText :89, Note :91, borrowed card-audio__time/note) + CaptionsButton TsChip K (:95) + FullScreenButton Button.card-video__full-screen (:99-104) > VectorGlyph FullScreen (:102)
      > Scrubber AudioScrubber (:111) > CaptionLine Label (:117) > ChapterRow > chapter Button x n (:165; Media.uss:1007 own bordered chip)
 > Teaser VE (:55) > TeaserPoster CardImage + TeaserButton Button.card-video__overlay > VectorGlyph Play (VideoBlockView.cs:59-64) + TeaserLength Label (:66; Media.uss:951 own tag)
```
-> TsMediaFrame + TsIconButton (main L overlay; plain/glass S full screen), TsIconButton play/pause, TsSegmentBar (time bar), TsChip x2 (captions K, chapters), TsReadAlong/TsText caption, TsBadge tag.

### A.6 Guides, Community, Meta, Navigation, Ar, Animate
**audio_guide** (`AudioGuideBlockView.cs:46-100`, Guides.uss:8-121): top > PlayButton Button.card-audio__play (:52) > PlayGlyph VectorGlyph (:55; Guides.uss:13 own accent disc §touch-target) + words VE (Title Label :63, TimeText :65, Note :67); Scrubber AudioScrubber (`AudioScrubber.cs:28-38`: Track/Fill/Knob VEs, Guides.uss:86-99); chips VE > SpeedChip TsChip K (:83) + CaptionsButton TsChip K (:87) (only a margin override Guides.uss:117); CaptionLine Label (:94). -> TsIconButton main L, TsSegmentBar/TsSlider, TsChip (OK), TsReadAlong or TsText body.
**feedback** (`FeedbackBlockView.cs:49-61,154-158`, Community.uss:8-41): Question Label (:53) L; Row > vote **TsButton("", "tonal", "m")** K (:154) with `Icon="thumbUp/thumbDown"` K for thumbs; star variant: TsButton kind text + local VectorGlyph Star (:155) sized §vote-glyph (Community.uss:35) + `.card-feedback--stars .card-feedback__vote` min-size/padding override of the kit button (Community.uss:26); Thanks Label (:57) L. -> star = TsIconButton plain with kit `star`; question/thanks TsText.
**sources** (`SourcesBlockView.cs:32-90`, Meta.uss:7-48): Confidence Label chip (:35; Meta.uss:7-26 own chip: border, radius-m, accent fill) L -> TsBadge accent/soft; rows Box > Title/Author/Licence Labels (:80-88) L -> TsListRow two-line.
**nav_contents** (`NavContentsBlockView.cs:97-102,269-300`, rules in `Navigation/Screen/Navigation.uss:604-665`, outside the block folder): Section VE > CardIcons.Create() (:291) + Words Label (:293) + CompactRowView header (:295, own `card-compact*` row, CardParts.uss:671-760); Row Button (:269) > marker VE (:271) > VectorGlyph Tick (:273) + Heading Label (:276) + Minutes Label (:278). L -> TsListRow (leading check, trailing minutes), section head = TsListRow/TsText.
**show_on_wall** (`ShowOnWallBlockView.cs:39-60,98-103`, Ar.uss:8-70): Button.card-pill (:42) > CardIcons.Create() onWall (:46-47) + Label (:49); Caption Label (:53); Neighbours VE > Button pill + Label (:98-102; Ar.uss:52). L -> TsButton cta + TsIcon `onWall`; neighbours TsChip suggestion / TsListRow.
**place_in_ar** (`PlaceInArBlockView.cs:32-45`, Ar.uss:77-118): Button.card-pill (:35-38) > Label (:39) ; Note Label (:42). L -> TsButton main (tonal when placed, disabled), TsText caption.
**animate** (`AnimateBlockView.cs:9-11`): empty `VisualElement#card-animate` shell (no look code); its content is drawn elsewhere (kit-field driven, `KitField = "animate.filter"` in BuiltInBlocks.Animate.cs:37-45). No finding.

### A.7 Apps
**size_comparison** (`Apps/LivingRoom/Scripts/SizeComparison/SizeComparisonBlockView.cs:36-60,69-87`, SizeComparison.uss:6-62): Stage VE (:39) > Slot VE x2 > Shape VE (:77; SizeComparison.uss:24 own surface/border/radius, `--round` radius-round) ; Names VE > Name Label x2 (:83-87; SizeComparison.uss:52) ; Caption Label (:56; SizeComparison.uss:62). All values are global `§` tokens (§media-height, §space-*, §surface-2, §accent, §ink-*, §choice-border, §radius-s): **token level OK**; element level L. -> TsText caption/body; the two scaled shapes are content geometry (widths/heights computed in C# :132-141 = allowed layout) but their look (surface, border) should be a kit surface (TsPanel nested) or a kit «size stage» (missing in kit).
`FamiliarObjects.cs`, `LivingRoomBlocks.cs`, `LivingRoomCardTexts.cs`, `SizeComparisonBlock.cs`, `SizeComparisonRule.cs`: data/registration/maths only, no UI.

---

## B. Findings table

Ids use `CB-n` (CARDBLOCKS). Size S/M/L = rework effort.

| id | level | path:line | what is wrong | kit part it should use | size |
|---|---|---|---|---|---|
| CB-1 | token | Media/Media.uss:362,380,719,741,776,809,845 (+Hotspot C# unaffected) ; CT | hotspot / loupe / spotlight sizes come from Card-private tokens with px literals: `--ts-hotspot-pin(-radius)`, `-mark(-radius)`, `-jump(-radius)`, `--ts-loupe-size/-radius`, `--ts-spotlight-ring(-width/-radius)` (CT:10, not in Theme.default.uss) | theme tokens, or TsPointMarker (own sizes) | M |
| CB-2 | token | Guides/Guides.uss:86,92,99,121 ; Media/Media.uss:932-1007 | audio/video private tokens `--ts-audio-track/-knob/-knob-radius/-caption-min`, `--ts-video-overlay(-radius/-glyph)`, `--ts-video-icon`, `--ts-video-chapter-max` (CT:10) | theme tokens / TsSegmentBar, TsIconButton | M |
| CB-3 | token | Visit/Visit.uss:48-81,250-263,202 ; Play/Play.uss:347,363 ; Community/Community.uss:35 | `--ts-locator-height/-dot/-self/-you`, `--ts-related-card/-picture`, `--ts-today-thumb`, `--ts-stamp-size/-radius`, `--ts-vote-glyph` are Card-private px (CT:10) | theme tokens / TsTile, TsStamp, TsIconButton | M |
| CB-4 | token | About/About.uss:15,20,56,184,335-348,402-404,443-455 ; Stories/Stories.uss:20 | `--ts-step-number`, `--ts-rail-width`, `--ts-swatch-size`, `--ts-monogram-size`, `--ts-status-ring-size`, `--ts-status-step-ring` (CT:10) | theme tokens | S |
| CB-5 | token | Media/Media.uss:98,123,138,160,404,475,494-499,546,550 ; About/About.uss:280 | `--ts-hero-words-inset`, `--ts-hero-line-size`, `--ts-text-halo-blur/-close-width/-wide-width/-wide-blur`, `--ts-carousel-page`, `--ts-print-offset/-tilt`, `--ts-postcard-tilt`, `--ts-chip-words-max`, `--ts-grid-cell-height` private to Card (CT:10) | theme tokens | M |
| CB-6 | token | Media/Media.uss:744-745 | literal `right: -6px; bottom: -6px` | `§space-*` / TsPointMarker link badge | S |
| CB-7 | token | Media/Media.uss:1142 ; 130,164,214,258 | `border-radius: 50%` literal (round); `text-shadow: 0 1px …` offset literal in 4 rules | `§radius-round` ; a halo token | S |
| CB-8 | token | Media/Media.uss:456,488,608,619,741,719,776,809 ; Visit/Visit.uss:72,81 ; Stories/Stories.uss:20 ; Play/Play.uss:23,83,347 ; About/About.uss:278,290,513 ; Play/Play.uss:199 | tokens used for a purpose they are not named for: `--ts-slider-line`, `--ts-spotlight-ring-width`, `--ts-rail-width`, `--ts-float-edge-width`, `--ts-choice-border` as border widths; `--ts-space-1` as a border-left/bottom width | one border-width token set (`§line-width`, `§chosen-border`) | S |
| CB-9 | token | About/HeroWordsOnPicture.cs:29,40 | look numbers in C#: `WorkedRatio = 4.75f`, `HaloReach = 0.375f` (halo reach / ratio) | theme token read from the theme | S |
| CB-10 | element | all 10 USS (102 `font-size`, 45 `-unity-font-style`); e.g. About.uss:46,62,70,372,417 ; Visit.uss:28,36,155 ; Play.uss:41,217,226 ; Stories.uss:41,50,124 ; Meta.uss:34,48 ; Guides.uss:53,64,71,121 ; Community.uss:8,41 ; Ar.uss:31,39,87 | every block label is `new Label` (90 sites) + a domain class that sets font-size / weight / colour / margin 0 / padding 0; 5 `TsText` in total (HeaderBlockView.cs:123, FunFactBlockView.cs:109, QuickFactsBlockView.cs:48, GalleryMediaLook.cs:59,62) | TsText kinds `heading / body / caption / eyebrow / title / label / stat` (`Type/TsText.cs:18`) | L |
| CB-11 | element | Card/Runtime/Sheet/Screen/CardTextView.cs:200 ; CardParts.uss:7-60 (used by 8 blocks: `new CardTextView` x8) | paragraphs, lede, drop cap, definition box are own Labels with own font-size / colour / panel (outside scope but every text block depends on it) | TsText body + TsPanel | M |
| CB-12 | element | About/HeaderBlockView.cs:125-129,154-157 ; Media/Media.uss:174,183,187,210,302,307,362 | hero title, subtitle, Then/Now labels are plain Labels with own size (`§size-hero`, `§size-hero-narrow`) and weight; `.ts-style-balloons` look rule at Media.uss:187 | TsText display/title (over-picture option missing in kit) | M |
| CB-13 | element | About/HeroWordsOnPicture.cs:73-75,154-194 ; Media.uss:123-146 | text halo: one extra Label per word is created and every font property is copied by C# (`unityFontDefinition, fontSize, fontStyle, letterSpacing, wordSpacing, textAlign, whiteSpace, textOverflow` :172-180) plus geometry (:190-194); a private text-effect engine | missing in kit -> add a TsText «over picture» kind | L |
| CB-14 | element (icon) | Sheet/Screen/CardIcons.cs:133,362-446 ; users: Community/FeedbackBlockView.cs:22,84,155 ; Guides/AudioGuideBlockView.cs:22,55,173 ; Media/PreviewBlockView.cs:90 ; Media/VideoBlockView.cs:61 ; Media/VideoPanel.cs:27,68,82,102,209 ; Navigation/NavContentsBlockView.cs:35,273 ; Play/CollectBlockView.cs:21,59,77 ; Play/KnowledgeCheckBlockView.cs:27,41,95,256,229 ; Play/PollBlockView.cs:23,165 | second icon painter: `CardIcons.VectorGlyph` paints 14 own shapes with Painter2D (Tick, Cross, Star, ThumbUp, ThumbDown, Play, Pause, Stop, FullScreen, Gear, Azulejo, QuoteOpen, Close, Sliders; `CardIcons.cs:133`), 8 block files / 30 reference lines in scope (+3 more files outside: Elements/DividerElement.cs, PullQuoteElement.cs, VideoElement.cs, Sheet/CompactRowView.cs). Kit `UiIcons.All` already has `check, close, star, thumbUp, thumbDown, play, pause, stop, expand/frame, gear, sliders` (UiIcons.cs:25,26,68,100,101,30,45,46,21,41,23,37). Only Azulejo and QuoteOpen have no kit twin | TsIcon / UiIcons (add azulejo, quote to UiIcons first) | L |
| CB-15 | element (icon) | Sheet/Screen/CardIcons.cs:68-129 ; CardParts.uss:72-... (77 `.card-icon--*` rules) ; users: About/ActionsBlockView.cs:82 ; Ar/ShowOnWallBlockView.cs:46 ; Media/HotspotImageBlockView.cs:267-270 ; Visit/PracticalInfoBlockView.cs:69 ; Navigation/NavContentsBlockView.cs:291 (18 `CardIcons.Create()` sites in scope) | third icon system: icons drawn from USS frame/bar/dot boxes (`card-icon__frame/bar/dot`) for 21 keys; only 6 keys (`Info, Picture, Book, Location, Star, Animate`) are delegated to TsIcon (`KitKeys`, CardIcons.cs:59-61). Kit already has twins for most others: `clock, access, ticket, people, chat, model3d, headphones, compare, search, ar, onWall, grid, more, lines, spark/sun` | TsIcon / UiIcons (verify the remaining keys `open_block, panorama, video, timeline, sources, chart, zoom` -> add to UiIcons) | L |
| CB-16 | element (icon) | About/About.uss:459-469 ; About/StatusBlockView.cs:109-114 ; Stories/ComparePointsBlockView.cs:44 | status mark is an image (`Rings/*.png` wall marker rings via `background-image: url(...)`) tinted by C# (`unityBackgroundImageTintColor`) used as the status symbol | TsStatusDot / TsRing / TsPointMarker (verify) | M |
| CB-17 | component (button) | About/ActionsBlockView.cs:80-90 ; About/About.uss:533-629 ; Core `.card-pill` CardParts.uss:654 | action buttons = `new Button` + Icon + Label + `.card-action`, three looks (circles, pill_row, sticky_cta) own bg / radius / border; recolours `.card-icon__frame/bar/dot` (About.uss:622-628) | TsButton (pill_row, sticky = cta) / TsIconButton with label (circles) | L |
| CB-18 | component (button) | Ar/ShowOnWallBlockView.cs:42-53,98-103 ; Ar/Ar.uss:8-70 | main button and neighbour pills are `Button.card-pill` with own accent / surface-2 backgrounds | TsButton cta + TsIcon `onWall`; neighbours TsChip suggestion / TsListRow | M |
| CB-19 | component (button) | Ar/PlaceInArBlockView.cs:35-45 ; Ar/Ar.uss:77-118 | button restyled by state classes (disabled, placed) with own backgrounds | TsButton main / tonal + disabled | S |
| CB-20 | component (button) | Stories/Stories.uss:143-163 ; Play/Play.uss:242-262 ; Stories/Stories.uss:278-298 ; StoryChaptersBlockView.cs:158-168 ; KnowledgeCheckBlockView.cs:266-276 ; DialogueBlockView.cs:207-217 | the same prev/next/continue pill button is written 3 times (identical declarations: border §line-width, bg §surface-2, accent for primary, bold label) | TsButton tonal + main (one kit class) | M |
| CB-21 | component (button) | Play/CollectBlockView.cs:73-82 ; Play/Play.uss:396-425 ; Visit/TodayMapBlockView.cs:67-70 ; Visit.uss:229 | add-to-collection and directions buttons are own accent pills; check mark is a VectorGlyph | TsButton positive / cta | S |
| CB-22 | component (icon button) | Guides/AudioGuideBlockView.cs:52-59 ; Guides/Guides.uss:13-37 ; Media/VideoPanel.cs:66-85,99-104 ; Media/VideoBlockView.cs:59-65 ; Media/PreviewBlockView.cs:88-93 ; Media/Media.uss:932-995 | 6 hand-made round media buttons (play disc, overlay, full screen, teaser open) = `Button` + VectorGlyph + own size/radius/colour tokens | TsIconButton (main L overlay, glass S full screen, main M play); TsMediaFrame's «one control» | L |
| CB-23 | component (progress) | Guides/AudioScrubber.cs:28-38 ; Guides/Guides.uss:80-99 ; used by AudioGuideBlockView.cs:75 and VideoPanel.cs:111 | own scrubber (Track/Fill/Knob VEs, own track height, knob) while the kit has the time bar for audio/video | TsSegmentBar (Media/TsSegmentBar.cs) or TsSlider | M |
| CB-24 | component (progress) | Play/CollectBlockView.cs:86-90 ; Play/Play.uss:437-444 | collect progress = own track+fill (height `§progress-height`, radius-s) | TsProgress (bar, thin) | S |
| CB-25 | component (progress) | Stories/StoryChaptersBlockView.cs:68-71,153-156 ; Stories/Stories.uss:80-102 | own pill segments read/current + own counter Label | TsProgress segments with count in words | S |
| CB-26 | component (dots) | Media/GalleryBlockView.cs:149-152 ; Media/Media.uss:414-428 ; About/QuickFactsBlockView.cs:150-157 ; About.uss:198-220 ; Visit/WallLocatorBlockView.cs:212-213 ; Visit.uss:62 | three local dot families (gallery page dots, life-line dots, locator dots) | TsDots / TsStatusDot / TsPointMarker | M |
| CB-27 | component (chip/badge) | Meta/SourcesBlockView.cs:35-36 ; Meta/Meta.uss:7-26 | status chip = `Label` with border/radius/accent fill | TsBadge accent / soft | S |
| CB-28 | component (chip) | About/About.uss:79-98 ; Media/VideoPanel.cs:165 ; Media/Media.uss:1007-1022 | chip look re-made: quick-facts chip cells (radius-l, surface-2), video chapter buttons (bordered, radius-m, current = accent) | TsChip (filter) | M |
| CB-29 | component (tag) | Media/Media.uss:362 (`card-hero__label`), 629 (`before-after__label`), 951 (`card-video__length`), 1067 (`card-preview__loading`), 1096 (`card-preview__teaser-name`) ; C#: HeaderBlockView.cs:154-157, BeforeAfterBlockView.cs:52-57, VideoBlockView.cs:66, PreviewBlockView.cs:80,86 | 5 tags on pictures, each own surface chip (padding, radius-s, §surface, bold caption) | TsBadge form `tag` (Glass) | M |
| CB-30 | component (list row) | Visit/WallLocatorBlockView.cs:218-229 ; Visit.uss:129-167 ; Visit/RelatedBlockView.cs:60-71 ; Visit.uss:278-295 ; Meta.uss:28-48 ; Visit/PracticalInfoBlockView.cs:69-79 ; Visit.uss:7-36 ; Navigation/NavContentsBlockView.cs:269-283 ; About.uss:126-151 (facts rows) | 6 versions of a list row (icon/chevron + words + hairline or pill) built from `Button`/`VE` + Labels, while `TsListRow` (two-line, trailing, chosen) exists and is used only at PollBlockView.cs:159 and GalleryMediaLook.cs:66 | TsListRow | L |
| CB-31 | component (tile) | Visit/RelatedBlockView.cs:162-169 ; Visit.uss:250-269 | related cards = own surface-2 card with picture + title | TsTile | S |
| CB-32 | component (choice) | Play/KnowledgeCheckBlockView.cs:251-262 ; Play.uss:83-137,148-179 ; Stories/DialogueBlockView.cs:196-203 ; Stories.uss:256-268 | answer rows and dialogue replies are own bordered buttons, correct/wrong = border colour classes, mark = VectorGlyph (tick/cross) | TsChoice (+ answer state: missing in kit) with TsBadge `correct`, TsIcon check/close | L |
| CB-33 | component (bubble) | Stories/DialogueBlockView.cs:186-191 ; Stories.uss:211-237 | chat bubbles are own VEs (surface-2, radius-m, visitor = bordered) | TsBubble (Mine, Note, no tail) | M |
| CB-34 | component (stamp) | Play/CollectBlockView.cs:57-61 ; Play.uss:347-369 | collected stamp = own 56 px bordered box with VectorGlyph star; kit has TsStamp (collected, size m) | TsStamp | S |
| CB-35 | component (point marker) | Media/HotspotImageBlockView.cs:240-245,265-270 ; Media.uss:706-762,741-756,845 ; About/ProcessStepsBlockView.cs:83 ; About.uss:343 | numbered discs and the link badge are re-made 3 times (hotspot pin, hotspot detail number, process step number) | TsPointMarker | M |
| CB-36 | component (image) | Sheet/Screen/CardImage.cs:24-34 ; Media.uss:7-48 ; 16 `new CardImage` in scope (Hero x2, Preview, Gallery, Hotspot x2, Quiz, Related, TodayMap x3, VideoPanel, VideoBlockView, ZoomImage, BeforeAfter x2) | every picture is a `CardImage` (own `.card-image`, `.card-image__picture`, own «unavailable» label) instead of the kit picture frame | TsMediaFrame / TsMaskedImage | L |
| CB-37 | component (kit override) | Media/Media.uss:550 ; 1154 ; 1190 ; About/About.uss:163,241,254 ; Play/Play.uss:294 ; Community/Community.uss:26 | domain selectors touch kit parts: `.ts-chip__words` (max-width, ellipsis), `.ts-row__words`, `.ts-icon` (colour / size) , `.ts-type.card-*` (colour, margin, letter-spacing), `.card-poll__option--other .card-poll__option-text` (colour on TsListRow words), `.card-feedback--stars .card-feedback__vote` (min-size + padding on TsButton) | kit option / kit variant (fix at the kit owner) | M |
| CB-38 | component (style rule) | Media/Media.uss:187 | `.ts-style-balloons .card-hero__title { -unity-font-style: normal }` : a `.ts-style-*` look rule in a domain sheet | kit TsText display kind per style | S |
| CB-39 | component (cross-block) | Media/Media.uss:911,915,919,977 ; Media/VideoPanel.cs:80,84,90,92,96,118 ; PreviewBlockView.cs:89 | video panel and preview borrow `card-audio__*` / `card-video__overlay` classes of other blocks (shared look through class names) | one kit part used by all three | S |
| CB-40 | bar | About/HeaderBlockView.cs:105-109 ; About/About.uss:10-42 ; Media/Media.uss:50-380 | the card head bar is a block-local `Label.card-header__title` with its own fade (opacity + translate) and the hero has its own title bar plate (`.card-hero--plate`, Media.uss:274-330) ; the kit head is `PageTopBar` (title over path) / `TsPanelBar` | PageTopBar / TsPanelBar (title) | M |
| CB-41 | bar | About/ActionsBlockView.cs ; About.uss:592-629 (`sticky_cta`) ; Media/Media.uss:229-330 (`card-hero__actions`, `__primary`) | action bars (sticky CTA strip with top hairline + surface, hero action row) built locally | TsPanelBar (bottom, opaque) + TsButton | M |
| CB-42 | bar | Media/Media.uss:512-571 `.card-takeover*` (chips strip) ; Media/GalleryBlockView.cs:206-213 | lightbox page body, chips strip and caption written locally (own `§bg` page) | kit sheet/page + TsChipRow | M |
| CB-43 | surface | About/About.uss:232-281 ; Stories/Stories.uss:62-74 ; Play/Play.uss:23-35,199-215,337 ; Media/Media.uss:827-835 ; Sheet/CardParts.uss:42 | 6 own panels with the same recipe (`background §surface-2`, radius-m, padding §space-3/4, optional accent left/top border): fun_fact box, person card, quiz stage, quiz result, collect tile, hotspot detail, text definition | TsPanel (solid / raised / nested) | M |
| CB-44 | surface | About/HeroWordsOnPicture.cs:70-71 ; Media/Media.uss:104-146,274-330 | hero scrim = `TonePainter` manipulator painted in C#; the plate look and text halo are local | TsMaskedImage scrim (`ts-masked--scrim`) / missing in kit: hero | L |
| CB-45 | surface | Media/Media.uss:1181-1190 (explore row), 1142-1154 (wow disc) | TsListRow explore row recoloured and given own radius/bg; wow disc = own accent disc | TsListRow option / TsIconButton main | S |
| CB-46 | skeleton | Visit/WallLocatorBlockView.cs:54-92 ; Visit.uss:48-124 | the locator strip (line, place dots, self dot, «you» ring, legend) exists only here | missing in kit -> add to kit first | M |
| CB-47 | skeleton | Media/BeforeAfterBlockView.cs:34-63 ; Media.uss:600-650 | compare handle + clip has no kit part | missing in kit -> add to kit first | M |
| CB-48 | skeleton | Media/HotspotImageBlockView.cs:246-255 ; Media.uss:776-819 | loupe (round crop of the picture with ring) has no kit part | missing in kit -> add to kit first | S |
| CB-49 | skeleton | About/StatusBlockView.cs:61-63,130-136 ; About.uss:499-529 | 5-step status scale (ring + name + current underline) | TsProgress segments / missing in kit | M |
| CB-50 | skeleton | Stories/PersonBlockView.cs:27 ; Stories.uss:20 ; About/SwatchesBlockView.cs:83 ; About.uss:402 | monogram disc and colour sample have no kit part | missing in kit | S |
| CB-51 | skeleton | Play/KnowledgeCheckBlockView.cs:75-115 ; Visit/TodayMapBlockView.cs:35-75 ; Stories/StoryChaptersBlockView.cs:65-86 | each block builds its own head/body/nav composition (counter, stage, nav) instead of a kit section skeleton | kit section parts (TsPanel + TsText + TsButton) | M |
| CB-52 | dup | see section C | caption / note / hint Labels written ~20 times (`font-size §size-caption; color §ink-2; white-space: normal; margin/padding 0`): Ar.uss:39,106 ; Community.uss:41 ; Guides.uss:64,71 ; Meta.uss:48 ; Visit.uss:28,115,222 ; Play.uss:8,50,298,378,429 ; Media.uss:28,396,504,571,672,679,819,1078 ; Stories.uss:102,196 ; About.uss:62,223,262,480,517 | TsText caption | M |
| CB-53 | C# look | About/HeroWordsOnPicture.cs:172-180,190-194 | copies font look and sets box geometry on halo Labels at runtime (look in C#) | kit TsText over-picture kind | M (with CB-13) |
| CB-54 | C# look | About/StatusBlockView.cs:113-114 | `ring.style.unityBackgroundImageTintColor = status.Color` (wall's ring colour, content) | token via wall colour roles | S |
| CB-55 | C# look | About/FunFactBlockView.cs:65 | `Heading.style.color = StyleKeyword.Null` : resets a colour an outside sheet sets (`SectionSheets`), a look workaround | remove with CB-37 | S |
| CB-56 | C# look | About/HeaderBlockView.cs:251-256,315-320,446-456 | `minHeight`, `marginTop`, `marginBottom`, `translate`, `opacity` on hero parts computed from scroll/layout | layout / scroll motion: may stay (allowed layout-only) | - |
| CB-57 | C# look (OK) | About/SwatchesBlockView.cs:53 | `Sample.style.backgroundColor = color` : the colour is author content | may stay | - |
| CB-58 | C# look (OK) | Guides/AudioScrubber.cs:48-49 ; Play/CollectBlockView.cs:156 ; Play/PollBlockView.cs:151 ; Stories/StoryChaptersBlockView.cs:134 ; Media/BeforeAfterBlockView.cs:93-94 ; Visit/WallLocatorBlockView.cs:142,150,171 ; Media/HotspotImageBlockView.cs:214-233 ; Apps/.../SizeComparisonBlockView.cs:132-141 ; many `style.display` toggles | data-driven width/left/translate/percent and show/hide | may stay (layout-only) | - |
| CB-59 | element | Apps/LivingRoom/Scripts/SizeComparison/SizeComparisonBlockView.cs:56-87 ; SizeComparison.uss:52-62 | caption and name Labels with local font-size / colour; shapes with own surface/border/radius (SizeComparison.uss:24-41) | TsText caption/body ; TsPanel nested; stage = missing in kit | S |
| CB-60 | skeleton | Animate/AnimateBlockView.cs:9-11 | empty shell; nothing to audit (noted so the block is covered) | n/a | - |

## C. Duplicates

1. **Icon painters (three)**: (a) `CardIcons.Create()` USS-drawn icons, 21 own keys + 6 delegating to TsIcon (CardIcons.cs:57-129; CardParts.uss:72-... 77 rules); (b) `CardIcons.VectorGlyph` 14 Painter2D shapes (CardIcons.cs:133,362-446); (c) kit `TsIcon` / `UiIcons` (UiIcons.cs). The blocks use all three side by side (e.g. KnowledgeCheck: VectorGlyph tick/cross; ShowOnWall: CardIcons.Create; FunFact: TsIcon "turn").
2. **Time / progress lines (five)**: `AudioScrubber` (Guides.uss:80-99), collect track+fill (Play.uss:437-444), story segments (Stories.uss:80-102), poll fill (Play.uss:285) versus kit `TsProgress`, `TsSegmentBar`, `TsSlider`, `TsDots`.
3. **Pill buttons**: `.card-pill` buttons (CardParts.uss:654) in Actions, ShowOnWall, PlaceInAr, Collect, TodayMap, Story/Quiz/Dialogue nav (3 identical rule sets: Stories.uss:143-163, Play.uss:242-262, Stories.uss:278-298) versus `TsButton` (used once: FeedbackBlockView.cs:154).
4. **Round media buttons (six)**: `card-audio__play`, `card-video__overlay` (shared by video teaser, VideoPanel overlay and preview teaser), `card-video__full-screen`, `card-feedback__vote` star, hero primary pill versus `TsIconButton`.
5. **Picture tags (five)**: `card-hero__label`, `card-before-after__label`, `card-video__length`, `card-preview__loading`, `card-preview__teaser-name` versus `TsBadge tag`.
6. **List rows (six)**: facts rows, practical rows, sources rows, nav-contents rows, locator neighbours, related next, versus `TsListRow` (used twice).
7. **Panels (seven)**: fun_fact box, person card, quiz stage, quiz result, collect tile, hotspot detail, text definition versus `TsPanel`.
8. **Chips**: quick-facts chip cells, sources status chip, video chapter buttons versus `TsChip` / `TsBadge`.
9. **Pictures**: `CardImage` (`.card-image`) versus `TsMaskedImage` / `TsMediaFrame`.
10. **Numbered discs**: hotspot number, hotspot detail number, process step number versus `TsPointMarker`.
11. **Head bar**: `card-header` title bar + hero title plate versus `PageTopBar` / `TsPanelBar`.
12. **Dots**: gallery dots, life-line dots, locator dots versus `TsDots` / `TsStatusDot`.
13. **Caption styles**: ~20 caption/note/hint Labels (CB-52) versus `TsText caption`.
14. **Stamp**: `.card-collect__stamp` versus `TsStamp`.
15. **Bubbles / choices**: dialogue bubble + choice rows, quiz choice rows versus `TsBubble`, `TsChoice`.
16. **Ring**: status ring PNG versus kit rings (`TsRing` = focus ring only; `TsStatusDot`).

## D. Missing kit parts this scope needs

- Hero picture head (picture + scrim + title/eyebrow/actions) and a **text-over-picture (halo) TsText kind**.
- **Before/after compare handle**.
- **Loupe** (round crop with ring) for hotspots.
- **Wall locator strip** (line + places + «you» ring + legend).
- **Answer state** on TsChoice (right / wrong ring + mark).
- **Status scale** (ring + 5 steps) and **status symbol**.
- **Monogram disc** and **colour sample (swatch)**.
- **Size-comparison stage** (two scaled shapes + names) in Apps.
- UiIcons keys: `azulejo`, `quote`, and (to verify) `open_block`, `panorama`, `video`, `timeline`, `sources`, `chart`, `zoom` to retire the USS icon set.
- A small **answer/option row skeleton** (stage + choices + verdict + nav) as a kit section pattern (CB-51).

## E. Counts

- Files read: **77** in scope (70 under `Card/Runtime/Blocks`: 9 `.uss` + 61 `.cs`; 7 under `Apps`: 1 `.uss` + 6 `.cs`; 0 `.uxml`) plus 7 out-of-scope files read for judgement (list in F).
- Findings: 60 rows (CB-1..CB-60). By level: token 9 (CB-1..9) ; element 8 (CB-10..16, CB-59) ; component 23 (CB-17..39) ; bar 3 (CB-40..42) ; surface 3 (CB-43..45) ; skeleton 7 (CB-46..51, CB-60) ; dup 1 (CB-52) ; C# 6 (CB-53..58, of which 3 are allowed/OK).
- Sizes: L 10, M 26, S 20, n/a 4.
- Share of look-bearing nodes using the kit correctly: **about 9 %** (19 of ~214). Kit-correct blocks as a whole: `timeline` (TsTimeline, TimelineBlockView.cs:43), `feedback` thumbs (TsButton with kit icons, FeedbackBlockView.cs:154-139), partly `poll` (TsListRow), `audio_guide` chips (TsChip :83,:87), `fun_fact` eyebrow + turn icon. No block is fully kit.
- Tokens: all `.uss` colours/sizes are `var(--ts-…)` (no `#hex` / `rgba` in the 10 USS; only the literals in CB-6 and CB-7); 50 distinct Card-private tokens (CT:10, px literals) are used by the blocks (CB-1..5).

## F. Files read

(The list follows, one path per line, relative to `TileStories/Assets/`.)

- Apps/LivingRoom/Scripts/FamiliarObjects.cs
- Apps/LivingRoom/Scripts/LivingRoomBlocks.cs
- Apps/LivingRoom/Scripts/LivingRoomCardTexts.cs
- Apps/LivingRoom/Scripts/SizeComparison/SizeComparison.uss
- Apps/LivingRoom/Scripts/SizeComparison/SizeComparisonBlock.cs
- Apps/LivingRoom/Scripts/SizeComparison/SizeComparisonBlockView.cs
- Apps/LivingRoom/Scripts/SizeComparison/SizeComparisonRule.cs
- Framework/Card/Runtime/Blocks/About/About.uss
- Framework/Card/Runtime/Blocks/About/ActionsBlockView.cs
- Framework/Card/Runtime/Blocks/About/BuiltInBlocks.About.cs
- Framework/Card/Runtime/Blocks/About/FunFactBlockView.cs
- Framework/Card/Runtime/Blocks/About/HeaderBlockView.cs
- Framework/Card/Runtime/Blocks/About/HeroWordsOnPicture.cs
- Framework/Card/Runtime/Blocks/About/ProcessStepsBlockView.cs
- Framework/Card/Runtime/Blocks/About/PullQuoteBlockView.cs
- Framework/Card/Runtime/Blocks/About/QuickFactsBlockView.cs
- Framework/Card/Runtime/Blocks/About/RichTextBlockView.cs
- Framework/Card/Runtime/Blocks/About/StatusBlockView.cs
- Framework/Card/Runtime/Blocks/About/SwatchesBlockView.cs
- Framework/Card/Runtime/Blocks/Animate/AnimateBlockView.cs
- Framework/Card/Runtime/Blocks/Animate/BuiltInBlocks.Animate.cs
- Framework/Card/Runtime/Blocks/Ar/Ar.uss
- Framework/Card/Runtime/Blocks/Ar/BuiltInBlocks.Ar.cs
- Framework/Card/Runtime/Blocks/Ar/PlaceInArBlockView.cs
- Framework/Card/Runtime/Blocks/Ar/ShowOnWallBlockView.cs
- Framework/Card/Runtime/Blocks/BlockFieldDefinition.cs
- Framework/Card/Runtime/Blocks/BlockFieldReader.cs
- Framework/Card/Runtime/Blocks/BlockKindDefinition.cs
- Framework/Card/Runtime/Blocks/BlockRegistry.cs
- Framework/Card/Runtime/Blocks/BlockStackBuilder.cs
- Framework/Card/Runtime/Blocks/BuiltInBlocks.cs
- Framework/Card/Runtime/Blocks/CardContextBuilder.cs
- Framework/Card/Runtime/Blocks/CardGlossary.cs
- Framework/Card/Runtime/Blocks/CardServices.cs
- Framework/Card/Runtime/Blocks/Community/BuiltInBlocks.Community.cs
- Framework/Card/Runtime/Blocks/Community/Community.uss
- Framework/Card/Runtime/Blocks/Community/FeedbackBlockView.cs
- Framework/Card/Runtime/Blocks/FieldShownWhen.cs
- Framework/Card/Runtime/Blocks/Guides/AudioGuideBlockView.cs
- Framework/Card/Runtime/Blocks/Guides/AudioScrubber.cs
- Framework/Card/Runtime/Blocks/Guides/BuiltInBlocks.Guides.cs
- Framework/Card/Runtime/Blocks/Guides/Guides.uss
- Framework/Card/Runtime/Blocks/Media/BeforeAfterBlockView.cs
- Framework/Card/Runtime/Blocks/Media/BuiltInBlocks.Media.cs
- Framework/Card/Runtime/Blocks/Media/GalleryBlockView.cs
- Framework/Card/Runtime/Blocks/Media/GalleryMediaLook.cs
- Framework/Card/Runtime/Blocks/Media/HotspotImageBlockView.cs
- Framework/Card/Runtime/Blocks/Media/Media.uss
- Framework/Card/Runtime/Blocks/Media/ModelTurntableBlockView.cs
- Framework/Card/Runtime/Blocks/Media/PanoramaBlockView.cs
- Framework/Card/Runtime/Blocks/Media/PreviewBlockView.cs
- Framework/Card/Runtime/Blocks/Media/VideoBlockView.cs
- Framework/Card/Runtime/Blocks/Media/VideoPanel.cs
- Framework/Card/Runtime/Blocks/Media/ZoomImageBlockView.cs
- Framework/Card/Runtime/Blocks/Meta/BuiltInBlocks.Meta.cs
- Framework/Card/Runtime/Blocks/Meta/Meta.uss
- Framework/Card/Runtime/Blocks/Meta/SourcesBlockView.cs
- Framework/Card/Runtime/Blocks/Navigation/BuiltInBlocks.Navigation.cs
- Framework/Card/Runtime/Blocks/Navigation/NavContentsBlockView.cs
- Framework/Card/Runtime/Blocks/Play/BuiltInBlocks.Play.cs
- Framework/Card/Runtime/Blocks/Play/CollectBlockView.cs
- Framework/Card/Runtime/Blocks/Play/KnowledgeCheckBlockView.cs
- Framework/Card/Runtime/Blocks/Play/Play.uss
- Framework/Card/Runtime/Blocks/Play/PollBlockView.cs
- Framework/Card/Runtime/Blocks/Stories/BuiltInBlocks.Stories.cs
- Framework/Card/Runtime/Blocks/Stories/ComparePointsBlockView.cs
- Framework/Card/Runtime/Blocks/Stories/DialogueBlockView.cs
- Framework/Card/Runtime/Blocks/Stories/PersonBlockView.cs
- Framework/Card/Runtime/Blocks/Stories/Stories.uss
- Framework/Card/Runtime/Blocks/Stories/StoryChaptersBlockView.cs
- Framework/Card/Runtime/Blocks/Stories/TimelineBlockView.cs
- Framework/Card/Runtime/Blocks/Visit/BuiltInBlocks.Visit.cs
- Framework/Card/Runtime/Blocks/Visit/PracticalInfoBlockView.cs
- Framework/Card/Runtime/Blocks/Visit/RelatedBlockView.cs
- Framework/Card/Runtime/Blocks/Visit/TodayMapBlockView.cs
- Framework/Card/Runtime/Blocks/Visit/Visit.uss
- Framework/Card/Runtime/Blocks/Visit/WallLocatorBlockView.cs

Out of scope, read to judge the blocks:
- Framework/Card/Runtime/Sheet/Screen/CardIcons.cs
- Framework/Card/Runtime/Sheet/Screen/CardImage.cs
- Framework/Card/Runtime/Sheet/Screen/CardTextView.cs
- Framework/Card/Runtime/Sheet/Screen/CardParts.uss
- Framework/Card/Runtime/Sheet/Screen/CardTokens.uss
- Framework/Card/Runtime/Navigation/Screen/Navigation.uss
- Framework/Services/Runtime/Ui/Components/Icons/UiIcons.cs (+ kit headers/APIs of TsSegmentBar, TsProgress, TsDots, TsStamp, TsBubble, TsChoice, TsMediaFrame, TsMaskedImage, TsBadge, TsSlider, TsIconButton, TsChip, TsPointMarker, TsRing, TsStatusDot, PageTopBar, TsPanelBar, TsItemBar, TsTile, TsPictureLink, TsNotice, TsTimeline, TsButton, TsText)
