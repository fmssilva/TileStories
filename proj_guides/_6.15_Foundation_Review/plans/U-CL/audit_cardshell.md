# U-CL audit: CARDSHELL (Card/Runtime without Blocks/)

Read-only audit, 15 Dec. Scope: `TileStories/Assets/Framework/Card/Runtime/**` except `Blocks/**`. Paths below are relative to `TileStories/Assets/Framework/Card/Runtime/` unless they start with `Services/`.
Kit = `Services/Runtime/Ui/Components/*`; tokens = `Services/Runtime/Ui/Theme/Generated/Theme.default.uss`.

**Coverage statement (honest).** Read in full: the 4 domain sheets (`PoiCard.uss`, `CardParts.uss`, `Navigation.uss`, `Components.uss`), `CardTokens.uss`, `ElementTokens.uss`, `CardIcons.cs`, `CardFlowHeader.cs`, `NavItems.cs`, `NavBarView.cs`, `TakeoverView.cs`, `SectionOpenerView.cs`, `PlacedModelChipView.cs`, `CardTimeChip.cs`, `CardTokenColours.cs`, `PageTopBar.cs` (kit). Read in part (look-relevant ranges): `PoiCardSheetView.cs` (1-520, 1020-1046), `NextUpNavView.cs`, `ProgressMapNavView.cs`, `NavChipRow.cs`, `OpenSectionView.cs`, `CompactRowView.cs`, `PageFootView.cs`, `VideoElement.cs`, `BlockFrame.cs`, `CardShowMark.cs`. Every other `.cs` in scope was scanned with a pattern search (`new Button/Label/Ts*`, every `style.<look>`, `Painter2D`, `Color`, `AddToClassList`), not read line by line: this is the gap. The `Rules/`, `Data/`, `State/`, `Show/`, `Audio/Clip*`, `ArPlacement/ArPlacementService`, `Navigation/*Model|*Controller|*Registry` files hold no look code (the pattern search found none except `Rules/Navigation/SectionStyleRule.cs:101,118,126`, colour maths on theme colours = OK). No `.uxml` exists in scope.

---

## A. Pages and skeletons

Marks: **K** = kit part, correct. **L** = local copy / own look. **LO** = layout-only, correct. Evidence is `path:line`.

### A1. The card sheet (PoiCardSheetView) — the page for a POI

```
Layer poi-card-layer                      LO  PoiCard.uss:8-14 (position only)
└ Root .poi-card (the sheet)              L   own element + own surface (radius-l, line border, clear bg, height transition) PoiCard.uss:17-32;
                                              engine is kit SheetMotion (PoiCardSheetView.cs:256) but the element is not TsSheet.
                                              SHOULD: TsSheet (dock / half / full) | missing in kit if the card's 3 stops + Side form differ
  ├ Handle .poi-card__handle              LO  clear drag strip PoiCard.uss:40-50
  ├ TopShade .poi-card__top-shade         L   own band element, height by C# PoiCardSheetView.cs:262-267, 1030; PoiCard.uss:80-100
  ├ ChromeBand .poi-card__chrome-band     L   own band + kit FadePainter/TopBarRule.Page PoiCardSheetView.cs:269-278, 1038-1044; PoiCard.uss:102-130;
  │                                           glass form own bg --ts-chrome-band PoiCard.uss:120-125
  │                                           SHOULD: TsPanelBar surface Page / Glass (Services Surfaces/TsPanelBar.cs:25-37, same TopBarRule.Page)
  ├ CloseButton TsIconButton("close","glass","s")   K  PoiCardSheetView.cs:316  (but placed APART from the head, see CARDSHELL-1)
  ├ Flow head PageTopBar (CardFlowHeader)  K   CardFlowHeader.cs:41-46 (built with onClose=null; X is the sheet's own; manual Lay() CardFlowHeader.cs:95-107)
  │   ├ Where / Down / Back (TsIconButton, TsChevron)  K  Services Components/Page/PageTopBar.cs
  │   ├ Title (display face label) / Path (PathLineView)  K  PageTopBar.cs
  ├ MenuButton (plain Button + 3-bar CardIcon)  L  PoiCardSheetView.cs:327-332; PoiCard.uss:138-152
  │                                           SHOULD: TsIconButton("lines" or "more","glass","s") in the head's slot
  ├ HeaderSlot .poi-card__header (the sheet's OWN bar with its OWN title .card-header__title)  L  PoiCard.uss:185-200, 857-860; Blocks/About/About.uss:15
  │                                           second head bar next to PageTopBar (CARDSHELL-5)
  ├ Stack ScrollView .poi-card__stack     LO  bg var(--ts-glass-sheet) PoiCard.uss:278-285; TsLight kit BlockStackView.cs:353 (K)
  │   ├ Section sheet .card-section (tinted glass + edge + light + shadow)  L  PoiCard.uss:419-518, SectionSheets.cs
  │   │     SHOULD: TsPanel("glass") + TsLight, family tint as a kit parameter
  │   ├ Section opener (family pill + line)  L  SectionOpenerView.cs:31-45; PoiCard.uss:520-562   SHOULD: TsBadge/TsChip pill + TsText
  │   ├ Open section (eyebrow, rule, divider, start tiles, wave)  L/K mixed  OpenSectionView.cs:119 (TsText eyebrow K), kit painters FadePainter/TileRow/Wave K,
  │   │                                  but own size/bold on the name PoiCard.uss:769-780, inline paints OpenSectionView.cs:212-254
  │   ├ Block slot + heading (TsText "eyebrow" Caps)  K   BlockStackView.cs:724-726
  │   ├ Block frame (rim + groove + 9-slice shadow + surface)  L  BlockFrame.cs:48-60; PoiCard.uss:316-413   SHOULD: TsPanel("solid", raised) | missing in kit (metal rim)
  │   ├ Long text: paragraph, lede, drop cap, glossary definition  L  CardTextView.cs:60-69,202; CardParts.uss:7-66   SHOULD: TsText body/lede + TsPanel/TsNotice (definition) | missing in kit: drop cap
  │   ├ Compact row (Expandable block)  L  CompactRowView.cs:38-70; CardParts.uss:664-764 (chevron TsChevron = K, full-view = own Button + VectorGlyph)   SHOULD: TsListRow (Expanded) + TsIconButton("expand")
  │   ├ Hero piece / foot piece  LO  PoiCard.uss:862-877
  │   └ Time chip (Button .ts-card-time-chip, 36px)  L  CardTimeChip.cs:25-27; PoiCard.uss:827-839   SHOULD: TsChip("filter") with close
  ├ Top nav slot .poi-card__nav-top (pill, own bg/border/radius)  L  PoiCard.uss:214-229, NavSlots.cs:49-52   SHOULD: TsNavBar / TsPanelBar surface
  │   └ NavBarView → TsNavBar (kit) + TsAvatarButton guide  K  NavBarView.cs:31-33 (but with the card's icon set injected, CARDSHELL-14)
  ├ BottomArea: footer (sticky CTA) + bottom nav slot  L  PoiCard.uss:601-620 (bg --ts-bar / --ts-surface + border)
  ├ PageSlot (a page over the blocks)     LO  PoiCard.uss:290-302
  ├ PageStrip (tile row)                  K   kit TileRowPainter PoiCardSheetView.cs:123, 306-312
  ├ Floating slot .poi-card-floating      LO  FloatingSlot.cs:32-41
  │   └ Placed-model chip (2 plain Buttons + Labels, NO stylesheet rule)  L  PlacedModelChipView.cs:41-53; no `poi-card-chip*` rule in any .uss/.uxml/.tss of the repo (searched)   SHOULD: TsChip
  ├ Guide button (floating)  TsAvatarButton  K  CardGuideButton.cs:34
  ├ Mini (TsMini + TsIconButton + TsAvatarButton + TsSegmentBar)  K  CardMiniFace.cs:115-127
  ├ Menu overlay: scrim + panel  L  CardMenuOverlay.cs:49-60; Navigation.uss:451-474 (scrim own `.card-menu__scrim`)   SHOULD: TsVeil (Services Surfaces/TsVeil.cs) | TsSheet
  ├ Pager peek cues (next / back page)  L  CardPagerView.cs:67-83; Navigation.uss:720-779
  └ Takeover (full view) PageView + PageTopBar  K  TakeoverView.cs:73-77 (View = kit PageView)
      └ page chips TsChip("filter") with a CardIcons icon inserted  K/L  TakeoverView.cs:120-125; the chip's look is overridden in Blocks/Media/Media.uss:546-550 (outside my scope, see CARDSHELL-39)
```

### A2. Navigation elements (slots in the sheet)

| Node | Built from now (evidence) | Should be |
|---|---|---|
| Tabs (text_tabs / icon_tabs) | L: `Button` + `Label` + underline div, `.nav-tabs__*` (NavItems.cs:29-61; Navigation.uss:5-112) | a kit tab/segment strip: TsSegmented is a pill track (Controls/TsSegmented.cs), not an underline tab; **missing in kit: Tab bar (underline, scrolling) → add to kit first** |
| Chip strip (kind_chips, icon_tabs_chips) | L: `Button` > pill div > dot + Label (`NavChip.Create` NavItems.cs:78-97; Navigation.uss:114-182) | TsChip("filter") in TsChipRow (Chips/TsChip.cs, TsChipRow.cs) |
| Facet bar (two menus) | L: same `.nav-chip` reused (NavFacetBar.cs:42-47; Navigation.uss:184-216) | TsChipRow + TsChip |
| Progress map | L: `Button` + icon + Label + bar div (ProgressMapNavView.cs:103-115; Navigation.uss:230-296) | TsSegmentBar (Media/TsSegmentBar.cs, `.ts-segbar__name`) or TsProgress segments |
| Next up | L: row + 3 Labels + `Button` with `card-pill` (NextUpNavView.cs:44-62; Navigation.uss:372-446) | TsPanelBar(bottom) + TsText caption + TsButton("outline") |
| Bottom bar / More list | L: second tab bar `.nav-bar__*` (BottomBarNavView.cs:63-82,233; Navigation.uss:298-358) beside kit TsNavBar | TsNavBar (kit) + SubRowView for the list |
| Bar with kinds (bar_sheet) | L: `.nav-bar__more-list` rows (BarSheetNavView.cs:44-62; Navigation.uss:329-370) | kit SubRowView `AddKind` (Nav/SubRowView.cs) |
| Drawer tree | L: `.nav-drawer` panel + rows (DrawerTreeNavView.cs:47-65; Navigation.uss:510-567) | TsSheet / TsPanel + TsListRow |
| Menu header (title + X) | L: Label + `Button` with two crossed bars (NavItems.cs:111-137; Navigation.uss:476-508; PoiCard.uss:165-183) | TsPanelBar + TsIconButton("close") |
| Family pager | K chevrons (FamilyPagerNavView.cs:116) + L Labels (Navigation.uss:674-718) | TsChevron (K) + TsText |
| Nav contents rows (block lives in Blocks, its CSS here) | L: ring marker + Labels (Navigation.uss:569-672) | TsListRow + TsBadge/check |
| NavBar with groups | K: TsNavBar (NavBarView.cs:31) | — |

### A3. Elements (composed page / preview rows)

| Node | Built from now | Should be |
|---|---|---|
| Title, Eyebrow, Heading, Lede, Paragraph | L: `Label` `.ts-el__text` with own font-size per size option and `-unity-font-style: bold`, `letter-spacing: 1px` (LineElement.cs:23; Components.uss:73-129, 98-101) | TsText roles title / eyebrow / heading / body (Type/TsText.cs:18) |
| Drop cap | L: `.card-text__dropcap` heights 48/54/61px, margins -8/-10/-11px (Components.uss:135-146) | missing in kit → TsText drop-cap form |
| Callout | L: panel with bar, own border/radius/bg (CalloutElement.cs:28; Components.uss:154-201) | TsNotice / TsPanel("solid") |
| Pull quote | L (PullQuoteElement.cs:25; Components.uss:205-257; vector QuoteOpen mark) | TsText + kit icon (missing: quote mark) |
| List | L: bullet 6px circle + Labels (ListElement.cs:99-101; Components.uss:259-296) | TsListRow / TsText |
| Divider | L: hair line 2px + vector azulejo 34px (DividerElement.cs:21; Components.uss:298-319) | missing in kit: Divider/ornament |
| Spacer | LO (Components.uss:321-324) | — |
| Picture / Pair / Carousel / Video teaser frames | L: `MediaFrame` own class (MediaFrame.cs:11, style.borderTop*Radius :62-68; Components.uss:333-449) | TsMediaFrame (Media/TsMediaFrame.cs) / TsPictureLink |
| Video play disc + length badge | L: `card-video__overlay` + VectorGlyph Play; `.ts-el-video__badge` (VideoElement.cs:54-65; Components.uss:457-476) | TsIconButton("play") + TsBadge("tag") |
| Open Row | TsChevron K (OpenRowView.cs:41) + Label L (Components.uss:490-498) | TsListRow / TsButton("text") |
| Composed page surface | L: `.ts-composed__page` bg --ts-surface, 48px foot (Components.uss:560-563) | TsPanel / PageView body |
| Page foot (Previous / Next cards) | L: 2 `Button` cards, 3 Labels (PageFootView.cs:29-31; Components.uss:581-647) | TsButton("outline") or TsListRow + TsChevron |

**Share of nodes on the kit (A1+A2+A3, counted below in E): 12 of 56 = 21 %.**

---

### A4. Nodes added in the full-read round

| node | file:line | verdict |
|---|---|---|
| Guide button | CardGuideButton.cs (`TsAvatarButton`) | K (kit); layer + `style.left/bottom` = LO |
| Mini face play / guide / bar / mark | CardMiniFace.cs (`TsIconButton`, `TsAvatarButton`, `TsSegmentBar`, `TsIcon`) | K |
| Floating slot | FloatingSlot.cs (`poi-card-floating`, display + bottom) | LO |
| On-wall frame/page | CardOnWallView.cs (own frame, `HeroPx = 280f`) | LO (size literal noted in -43 class) |
| Rim light layer | RimLightView.cs | own: -51 |
| Block full view | BlockFullView.cs | own: -50 |
| Picture holder / zoom / viewer | CardImage.cs, ZoomPanSurface.cs, PictureViewer.cs | own: -49 |
| Open row | OpenRowView.cs | own: -45 |
| Composed fade | ComposedBlockView.cs:89 | own: -44 |
| Tabs / icon-tab chips / progress segments | TabsNavView.cs, IconTabsChipsNavView.cs, ProgressMapNavView.cs (own Labels, Buttons, bars) | own: -15, -17 |
| Carousel / pair / picture / prose / line elements | CarouselElement.cs, PicturePairElement.cs, PictureElement.cs, ProseElement.cs, LineElement.cs | element shells with domain classes + NavTint; covered by -9,-10,-37,-47 |

## B. Findings table

Ids `CARDSHELL-n`. Size: S small, M medium, L large.

| id | level | path:line | what is wrong | kit part it should use | size |
|---|---|---|---|---|---|
| CARDSHELL-1 | bar | PoiCardSheetView.cs:316-324; CardFlowHeader.cs:41-46,95-107 | The card's head is split: the kit PageTopBar is built with `onClose = null`; the ✕ is a second TsIconButton added to the sheet and the head is laid next to it by C# (`Lay()` writes top/left/width). Takeover pages use the whole PageTopBar. | PageTopBar's own Close (one head, no manual placing) | M |
| CARDSHELL-2 | bar / dup | PoiCardSheetView.cs:24-35,262-278,1020-1046; PoiCard.uss:80-130; CardTokens.uss:170-178 | Own top band: `TopShade` + `ChromeBand` + `TopFade` + glass modifier painted apart from the kit. Uses kit `TopBarRule.Page` and `FadePainter`, but builds its own elements, own heights (`--ts-top-shade-height`, `--ts-chrome-band-height`, `--ts-top-fade-height`) and writes `style.height` (:1030,1038,1043). The kit TsPanelBar has exactly these surfaces (Gradient/Opaque/Glass/OverMedia/Page). **The hint is confirmed.** | TsPanelBar surface Page / Glass / OverMedia | L |
| CARDSHELL-3 | component | PoiCardSheetView.cs:327-332; PoiCard.uss:132-152 | Menu button is a plain `Button` styled round (`border-radius: var(--ts-touch-target)`, own colours for bars on hero), with a CardIcons "menu" glyph. | TsIconButton("lines", "glass", "s") + OverMedia | S |
| CARDSHELL-4 | surface | PoiCard.uss:17-32; PoiCardSheetView.cs:252-256 | The sheet root is an own element with own radius/border/transition; only the engine (SheetMotion) is the kit's. Side-sheet form (:884-890) is another own surface. | TsSheet (dock/half/full) or «missing in kit → sheet with Side form» | L |
| CARDSHELL-5 | bar / dup | PoiCard.uss:185-200,857-860; PoiCardSheetView.cs:336, CardFlowHeader.cs:25 (ShownClass) | Second head bar: the sheet's own pinned `poi-card__header` (own title `.card-header__title`, own padding tokens `--ts-header-end`, `--ts-header-end-with-menu`) lives next to the PageTopBar head and is hidden by a class while the flow head shows. Two head bars, two titles. | PageTopBar only | M |
| CARDSHELL-6 | surface | BlockFrame.cs:48-60; PoiCard.uss:316-413,843-848 | Block frame = own surface: border + rim band + groove + 9-slice PNG shadow (`card_block_shadow.png`) + Playful `panel-up.png` look rules. | TsPanel("solid", raised) | L |
| CARDSHELL-7 | surface | PoiCard.uss:419-518; SectionSheets.cs | Section sheet = own tinted glass: padding, radius-xl, edge line, light layer, 9-slice shadow. Uses kit TsLight inside but the panel itself is local. | TsPanel("glass") + TsLight | L |
| CARDSHELL-8 | component | SectionOpenerView.cs:31-45; PoiCard.uss:520-562 | Opener pill is an own VisualElement + 2 Labels with own font-size/bold; colours painted inline per family. | TsBadge / TsChip pill + TsText | M |
| CARDSHELL-9 | element | CardTextView.cs:60-69,202; CardParts.uss:7-66 | Paragraph, lede, drop cap, definition title/text are `Label`s with own `font-size`, `-unity-font-style: bold`, colours; definition is an own panel (surface-2, left border). | TsText body / lede / caption; definition → TsNotice or TsPanel("solid"); drop cap «missing in kit» | M |
| CARDSHELL-10 | element | PoiCard.uss:404-406,540-551,769-780; Navigation.uss:53-80,107-111,165-182,267-273,412-418,433-445,487-496,591-594,654-672,704-718,759-766; Components.uss:77-101,179-180,286,407,470,492,629 | Text look in domain sheets: ≈ 40 rules set `font-size`/`-unity-font-style`/`color`/`letter-spacing` on plain Labels instead of a TsText role. | TsText roles (title, heading, body, caption, eyebrow, chip) | L |
| CARDSHELL-11 | element / dup | CardIcons.cs:14-130; CardParts.uss:68-650 | A second icon set: 27 keys drawn from 4 div parts (frame, 2 bars, dot) by USS (≈ 580 lines), beside kit `UiIcons` (`Components/Icons/UiIcons.cs`, 113 keys). 20 of 27 keys have a UiIcons twin (time→clock, access, ticket, grid, more, listen→headphones, people, chat, cube→model3d, light→sun, show_on_wall→onWall, open_block→down, picture→image, book→bookOpen, location→pin, info, star, animate, menu→lines); only 6 are already routed to UiIcons (`KitDrawing` CardIcons.cs:60-64). | TsIcon / UiIcons; missing in UiIcons: video, panorama, timeline, chart, sources, die, split (compare?) → add to kit | L |
| CARDSHELL-12 | element | CardIcons.cs:130-449 (VectorGlyph, Painter2D, 14 shapes, :163-166 stroke constants, :228 `0.05f`…) | Own Painter2D glyphs: Tick, Cross, Star, ThumbUp/Down, Play, Pause, Stop, FullScreen, Gear, Close, Sliders all exist in UiIcons (check, close, star, thumbUp/Down, play, pause, stop, expand, gear, sliders). Users: DividerElement.cs:21, PullQuoteElement.cs:25, VideoElement.cs:54, CompactRowView.cs:63 (+ Blocks). Azulejo and QuoteOpen are not in UiIcons. | TsIcon; Azulejo and QuoteOpen «missing in kit → add to UiIcons» | L |
| CARDSHELL-13 | component | CardIcons.cs:91-107 (Tint) | Icon colour written inline (`style.borderTopColor`, `backgroundColor`, `kit.style.color`) from theme tokens. Colours come from the theme (OK by source) but through the local icon set. | TsIcon.Colour / token parameter | S |
| CARDSHELL-14 | component / dup | NavBarView.cs:17-22,31 | The kit TsNavBar is given `CardBarIcons` (a `TsNavBar.IIcons` that creates CardIcons), so the kit bar draws the card's icon set, not UiIcons. Also CardParts.uss:84-88 overrides kit parts `.ts-navbar__icon` / `.ts-navbar__disc-icon`, and :108-111 sizes kit `.ts-icon`. | TsNavBar default UiIcons; delete the override rules | M |
| CARDSHELL-15 | component | NavItems.cs:29-61; Navigation.uss:5-112 | Tab strip is a local control (Button + Label + underline + soft pill for chosen, `--ts-tonal`). | «missing in kit → Tab bar» then use it | L |
| CARDSHELL-16 | component | NavItems.cs:78-97; NavChipRow.cs:30-40; NavFacetBar.cs:42-47; Navigation.uss:114-216 | Chip is a local copy of TsChip: pill with `--ts-chip-height`, `--ts-chip-radius`, border, dot, bold when current, own `Clear` variant. | TsChip("filter", dot) in TsChipRow | M |
| CARDSHELL-17 | component | ProgressMapNavView.cs:103-115,143; Navigation.uss:230-296 | Progress map segments are a local progress line (bar div, `--ts-segment-height`, `--ts-ahead-opacity`) inside Buttons. | TsSegmentBar / TsProgress segments | M |
| CARDSHELL-18 | component | NextUpNavView.cs:44-62; Navigation.uss:372-446 | Button is a plain `Button` with local `card-pill` + own outline colours (`--ts-choice-border`, `--ts-surface-2`), own label class. | TsButton("outline") | M |
| CARDSHELL-19 | component | NavItems.cs:111-137; Navigation.uss:498-508; PoiCard.uss:165-183 | The menu's X is a Button with two crossed bars (`.poi-card__close-bar`, `rotate: ±45deg`): a hand-made close icon + hand-made round button. | TsIconButton("close") | S |
| CARDSHELL-20 | component | DrawerTreeNavView.cs:47-65; Navigation.uss:510-567 | Drawer = own panel (bg surface, border, radius-l) + own rows. | TsSheet / TsPanel + TsListRow | M |
| CARDSHELL-21 | component / dup | BottomBarNavView.cs:63-82,233; BarSheetNavView.cs:44-62; Navigation.uss:298-370 | Two bottom-bar implementations live beside the kit TsNavBar: `nav-bar__items` (tabs) and `bar_sheet` kinds list `nav-bar__more-list` (kit has SubRowView with kinds). | TsNavBar + SubRowView | L |
| CARDSHELL-22 | component | Navigation.uss:569-672 | Contents rows: ring marker (`--ts-space-5`), tick, heading, minutes as local Labels/Buttons. | TsListRow + TsBadge | M |
| CARDSHELL-23 | component | Navigation.uss:674-718 | Family pager: chevrons are kit TsChevron (OK), words/position are local Labels. | TsText | S |
| CARDSHELL-24 | surface | CardPagerView.cs:67-83; Navigation.uss:720-779 | Pager peek cues are own panels (surface-2, border, radius-m). | TsPanel | S |
| CARDSHELL-25 | component | CompactRowView.cs:38-70; CardParts.uss:664-764 | Expandable row is a local list row: Button toggle + Labels + own full-view round Button with VectorGlyph; only the chevron is kit. | TsListRow (Expanded) + TsIconButton("expand") | M |
| CARDSHELL-26 | component | CardParts.uss:651-662; used by NextUpNavView.cs:59 and Blocks (ActionsBlockView:59, PlaceInArBlockView:37, ShowOnWallBlockView:44, CollectBlockView:75, KnowledgeCheckBlockView:271; Stories/Play/About uss comments) | `.card-pill` is a local button shape shared by about a dozen buttons. | TsButton | M |
| CARDSHELL-27 | component | CardTimeChip.cs:25-27; PoiCard.uss:827-839 | Time chip: plain `Button` + own USS with literal `height: 36px`, own border/colours/bold. | TsChip("filter") | S |
| CARDSHELL-28 | component | PlacedModelChipView.cs:41-53 | Two plain Buttons + Labels with classes `poi-card-chip*` that have **no stylesheet rule anywhere** (searched all `.uss/.uxml/.tss`): renders in Unity's default button look. | TsChip (+ TsIconButton close) | M |
| CARDSHELL-29 | component | PageFootView.cs:29-31; Components.uss:581-647,649-652 | Foot cards are own Buttons with border, radius, 3 text classes; Playful frame by `.ts-style-balloons` rules. | TsButton("outline") / TsListRow + TsChevron | M |
| CARDSHELL-30 | element | CalloutElement.cs:28; Components.uss:154-201; PullQuoteElement.cs:25; Components.uss:205-257; ListElement.cs:99-101; Components.uss:259-296; DividerElement.cs:21; Components.uss:298-319 | Callout, pull quote, list, divider are local element components with own surface/bar/bullet/line values. | TsNotice, TsText, TsListRow; Divider and pull-quote mark «missing in kit» | L |
| CARDSHELL-31 | element / surface | MediaFrame.cs:11,62-68; Components.uss:333-349; VideoElement.cs:54-65; Components.uss:447-476 | Media frame is a local class (own radius written to `style.borderTop*Radius`); video play disc + badge are own. | TsMediaFrame, TsPictureLink, TsIconButton("play"), TsBadge | M |
| CARDSHELL-32 | token | CardTokens.uss:12-205 (≈ 70 definitions); ElementTokens.uss:6-67 (≈ 45 definitions) | A domain token layer: ≈ 115 own `--ts-*` names defined outside the theme (e.g. `--ts-frame-bleed: -16px`, `--ts-open-gutter: 24px`, `--ts-hero-piece-over: -96px`, `--ts-el-title-m: 28px`, `--ts-el-body-m: 17px`, `--ts-el-space-l: 48px`, `--ts-chrome-disc-radius: 18px`). Verified: 80 of them are used by the card sheets and are not in Theme.default.uss. | Theme tokens (promote the shared ones: gutter, bleed, section gap, element sizes) | L |
| CARDSHELL-33 | token | Components.uss:158,166,216-217,243-245,272-276,284,304,309-310,314-315,547,561; :100,:180 (`letter-spacing: 1px`); :144-146 (heights 48/54/61, margins -8/-10/-11); PoiCard.uss:829 (`36px`) | Literal sizes in USS: `1px`, `6px`, `56px/44px`, `48px/3px/2px`, `10px`, `24px`, `34px`, `48px`, `36px`. | `var(--ts-…)` tokens | M |
| CARDSHELL-34 | token | PoiCard.uss:390,508 (`card_block_shadow.png`); Components.uss:548 (`hero_scrim.png` of Blocks/Media) | Hard asset paths and a texture from another domain's folder. | Theme material / kit shadow | S |
| CARDSHELL-35 | surface / look rule | PoiCard.uss:778,843-848; Navigation.uss:214,782-784; Components.uss:650-652 | `.ts-style-balloons` / `.ts-mode-light|dark` look rules in domain sheets (8 rules, 3 Playful frames: `panel-up`, `panel`, `btn2-up`). | the kit part's own Playful form (TsPanel, TsButton) | M |
| CARDSHELL-36 | C# | OpenSectionView.cs:212,238-254; :233-249,313 (`22f`, `24f`, `Joint = 1f`, `line.a = 0.6f`) | Inline colour writes `style.color/backgroundColor/unityBackgroundImageTintColor` from theme tokens (source OK) plus literals: alpha `0.6f` (:240), tile `22f` (:235), strip height `24f` (:249,313), `Joint = 1f`. | theme tokens (`--ts-open-ornament-tile`, `--ts-open-tile`) read from the theme | S |
| CARDSHELL-37 | C# | NavItems.cs:205-213 | NavTint writes `style.color` / `style.backgroundColor` on a token read from the theme (allowed source) but it is the second painter of look next to CardIcons.Tint (CARDSHELL-13). | kit parameter (Tone / token on the kit part) | S |
| CARDSHELL-38 | surface | CardShowMark.cs:168-171; PoiCard.uss:879-880 | The guide's bar «card-show__bar» is an own element (gold bar, `border-radius: var(--ts-space-1)`) drawn next to the kit TsHalo / TsShowFrame used in the same file (:222,251). | kit Show part (missing in kit → show bar) | S |
| CARDSHELL-39 | component (cross scope, for the BLOCKS agent) | Blocks/Media/Media.uss:512-550 | `.card-takeover*` and `.card-takeover__chip--icon > .ts-chip__words` touch the kit chip's part from a domain sheet; the takeover's CSS lives under Blocks but belongs to the sheet. | kit TsChip icon form | S |
| CARDSHELL-40 | component | PoiCard.uss:852-855; CardParts.uss:84-88,108-111 | Domain selectors on kit classes: `.poi-card-flow.ts-page-bar` (position, padding), `.card-icon.ts-navbar__icon`, `.card-icon.ts-navbar__disc-icon`, `.card-icon__kit.ts-icon` (width/height). | kit parameters (host slot, icon size) | S |
| CARDSHELL-41 | surface | PoiCard.uss:214-229,601-620; Navigation.uss:459-466 | Slot surfaces are own: nav-top pill (bg `--ts-bar`, border `--ts-glass-edge`, radius-xl), bottom nav (bg surface + top line), footer (bg `--ts-bar`), scrim (`--ts-scrim`). | TsPanelBar(top/bottom), TsVeil | M |
| CARDSHELL-42 | C# (layout) | — | **Layout-only, may stay:** PoiCardSheetView.cs:158-160,927-939 (layer/page room), :93,119-139 (foot piece); CardPagerView.cs:171,236-244; FloatingSlot.cs:83-84; CardGuideButton.cs:58-59; CardTrackFit.cs:30; ZoomPanSurface.cs:84-87; CardShowMark.cs:187-192; ProgressMapNavView.cs:143; CardOnWallView.cs:81-87; ElementMotion.cs:156-212 (motion on pictures). | — | — |
| CARDSHELL-43 | C# (token) | PoiCardSheetView.cs:~535 (`PieceBarGap = 8f`); OpenSectionView.cs:~60-100 (`Lerp(0.15f,1f,..)`), :235,:249,:313 (`22f`,`24f`), `TileRule.Unit + 1f` | Look numbers as C# literals, not tokens. | `--ts-space-*` / kit rule constants | S |
| CARDSHELL-44 | element | ComposedBlockView.cs:89-92; Components.uss:542-551 | Composed preview cut-fade is an own element `ts-composed__fade` with PNG `hero_scrim.png`, not the kit fade. | FadePainter / TsVeil | S |
| CARDSHELL-45 | component | OpenRowView.cs:254-324 | Open row is a Label with a hand-written per-glyph vertex-tint shine (`PostProcessTextVertices`, `--ts-open-row-shine`) and a chevron nudge. A local text effect the kit lacks. | TsListRow + TsChevron; shine = missing kit part | M |
| CARDSHELL-46 | dup (C#) | PoiCardSheetView.cs:~759-792 | `Back()` and `InnerBack()` repeat the same NavBackRule switch. Code duplication, not look. | one private method | S |
| CARDSHELL-47 | element | ElementStyle.cs (class families `ts-el--tone-/size-/align-/width-/frame-`), `ElementStyle.Capitals` (ToUpper in C#); Components.uss | Element look is driven by class-name families read by a domain sheet; eyebrow capitals done in C#. | TsText role + Caps; theme tokens | M |
| CARDSHELL-48 | C# (look) | CardShowMark.cs (own Bar: position + `style.opacity` written every 16 ms) | Extends -38: the bar breath is animated by hand in C#. | TsShowFrame / TsHalo | S |
| CARDSHELL-49 | component | CardImage.cs (`card-image`, `backgroundImage`, own unavailable Label); ZoomPanSurface.cs (`card-zoompan`); PictureViewer.cs (`card-gallery__full*` Labels) | Own picture holder, zoom surface and viewer captions beside the kit media frame. | TsMediaFrame / TsPictureLink; zoom = missing kit part | M |
| CARDSHELL-50 | surface | BlockFullView.cs (own `ScrollView` `card-full-view`, swipe `style.translate`) | Full-screen block takeover is an own scroll surface. | TsSheet (full) | M |
| CARDSHELL-51 | component | RimLightView.cs (own layer `card-rim-light`, opacity written inline) | Own rim-light layer beside kit TsLight (used at BlockStackView.cs:353). | TsLight | S |

## C. Duplicates

1. **Head bars (2):** kit PageTopBar (CardFlowHeader.cs:41) vs the sheet's own header slot + own ✕ + own menu button (PoiCardSheetView.cs:316,327; PoiCard.uss:138-200). CARDSHELL-1, 3, 5.
2. **Top band (2):** kit TsPanelBar surfaces (Services Surfaces/TsPanelBar.cs) vs TopShade/ChromeBand/TopFade (PoiCardSheetView.cs:24-35). CARDSHELL-2.
3. **Icon sets (3):** UiIcons (kit) vs CardIcons 27 keys (CardIcons.cs) vs VectorGlyph Painter2D (CardIcons.cs:130). CARDSHELL-11, 12.
4. **Close ✕ (4 versions in scope):** TsIconButton("close") (PoiCardSheetView.cs:316), PageTopBar.Close (kit), two crossed bars `.poi-card__close-bar` (NavItems.cs:127-134), VectorGlyph Shape.Close (CardIcons.cs:228-231).
5. **Chip (3):** kit TsChip, local `.nav-chip` pill (NavItems.cs:88-95), local time chip (CardTimeChip.cs:25), placed-model chip (PlacedModelChipView.cs:41).
6. **Button (3):** kit TsButton, local `.card-pill` (CardParts.uss:654), page-foot / next-up / compact-toggle Buttons.
7. **Bars at the foot (3):** kit TsNavBar + SubRowView, `nav-bar__items` bottom bar (BottomBarNavView.cs), bar_sheet list (BarSheetNavView.cs).
8. **Progress line (2):** kit TsProgress/TsSegmentBar vs `.nav-progress__bar` (ProgressMapNavView.cs:107-114).
9. **List row (2):** kit TsListRow vs `.card-compact` (CompactRowView.cs), `.nav-bar__more-row`, `.nav-drawer__row`, `.nav-contents__row`.
10. **Caption/text styles (≥ 5 local):** `nav-chip__label`, `nav-tabs__label`, `nav-next-up__caption`, `ts-page-foot__label`, `ts-el-media__caption` (all `--ts-size-caption` + `--ts-ink-2` written by hand) vs TsText caption.
11. **Panel/surface (6 local):** sheet, block frame, section sheet, nav-top pill, drawer, pager cue (each own bg + border + radius) vs TsPanel.
12. **Text element components (2):** `CardTextView` paragraph/lede and the composed `ts-el-paragraph/lede` (same text, two class families, CardParts.uss:7-30 vs Components.uss:113-129).
13. **Media frame (2):** kit TsMediaFrame vs MediaFrame (Elements/MediaFrame.cs).
14. **Divider (3):** `.card-open-section__divider-*` (PoiCard.uss:707-734), `.ts-el-divider` (Components.uss:300-319), the azulejo VectorGlyph.

## D. Missing kit parts this scope needs («add to kit first»)

1. Tab bar (underline tabs, scrolling, icon-over-word) — Navigation tabs, bottom bar items.
2. Icons not in UiIcons: video, panorama, timeline, chart, sources, die, azulejo, quote mark.
3. Drop cap and the long-text roles (lede, paragraph with glossary definition) in TsText.
4. Divider / ornament line (TsDivider).
5. Block frame with metal rim (raised panel variant) — only if the metal look stays a requirement.
6. Section pill / family tab (opener) as a TsBadge form with the family tint.
7. Page foot Previous / Next card (TsListRow or TsButton form).
8. Show bar (guide's gold bar) next to TsHalo / TsShowFrame.
9. Sheet with Side form (landscape) if TsSheet lacks it.

## E. Counts

- **Files:** 189 `.cs/.uss` files in scope (25 233 lines); no `.uxml`. Read in full: every UI file (all `.uss` and every view/screen/navigation/element `.cs`, listed in F). Files with no look code: 0 grep hits, evidence in F.
- **Findings:** 50 (ids 1-41, 43-51) + 1 layout note (-42). By size: L 11, M 21, S 18.
- **By level (new round added):** token 3, element 8 (+44, 47), component 25 (+45, 49, 51), bar 2 (+1 bar/dup), surface 1 new (-50) plus -41, C#/dup 3 new (-43, -46, -48).
- **Node share on the kit:** A1-A3 56 nodes plus 11 in A4; kit-correct or layout-only about 25 of 67 (37%); kit use only about 14 of 67 (21%).
- **Kit usage that is good:** TsIconButton, PageTopBar, TsChevron, TsAvatarButton (guide, mini), TsMini, TsSegmentBar, TsNavBar, TsText eyebrow, TsLight, TsHalo, TsShowFrame, PageView.

## F. Files read

Read in full (this and the earlier round): all `.uss` in scope; `Sheet/Screen/PoiCardSheetView.cs` (1-1047), `BlockStackView.cs`, `SectionSheets.cs`, `OpenSectionView.cs`, `SectionOpenerView.cs`, `BlockFrame.cs`, `CardTextView.cs`, `CardShowMark.cs`, `CardOwners.cs`, `CardIcons.cs`, `VectorGlyph.cs`, `CardImage.cs`, `CardGuideButton.cs`, `ZoomPanSurface.cs`, `Light/RimLightView.cs`, `BlockFullView.cs`, `CardTrackFit.cs`, `SwipeGrab.cs`; `Elements/` ComposedBlockView, MediaFrame, VideoElement, OpenRowView, ListElement, PullQuoteElement, CalloutElement, ElementStyle, DividerElement, PicturePairElement, LineElement, CarouselElement, ProseElement, PictureElement, PictureViewer, InkRects, PictureLuminance, ElementRow, ElementMotion; `Navigation/Screen/` NavBarView, BottomBarNavView, BarSheetNavView, DrawerTreeNavView, FamilyPagerNavView, NextUpNavView, NavFacetBar, NavChipRow, CardPagerView, CardChromeView, CardMenuOverlay, NavSlots, FloatingSlot, NavStrip, TabsNavView, IconTabsChipsNavView, ProgressMapNavView, NavTint, CardTokenColours; `OnWall/World/CardOnWallView.cs`; `Audio/Screen/CardMiniFace.cs`; `Navigation/BuiltInFamilies.cs`, `FamilyDefinition.cs`, `CardNavModel.cs` (only icon-key and token-name strings, no UI construction).

Skipped, no look code (grep for `new Label|Button|VisualElement|Image|Ts*`, `style.`, `AddToClassList`, `Painter2D`, `Color` gave 0 hits): CardVideoPlayer, TapOutsideDismissal, ICardDemo, IBlockView, ElementPool, CardTapOutside, CardStyleSheets, CardPath, CardFullViewOpener, BlockViewPool, CardShowActions, CardHost, CardActions, NavElementRegistry, KindChipsNavView, IconTabsNavView, INavElementView, CardLayoutView, BuiltInNavElements, SpacerElement, IElementComponent, ElementValidation, ElementRegistry, ElementRef, ElementKindDefinition, ElementComponentPool, BuiltInElements (icon-key constants only), BlockSurfaces, CardRegistrations, CardAudioCoordinator, ClipLengthReader, AssemblyInfo, ICardArPlacement, ArPlacementService, PoiCardHost and NavController (0 UI hits; located by name, outside the paths read). Rules/, Data/, State/, Show/, Tests/, Editor/ excluded by the follow-up brief.

Kit context read: `Components/Surfaces/TopBarRule.cs`, `TsPanelBar.cs` (1-60), headers of TsItemBar, TsListRow, TsChipRow, TsSegmented, TsPanel, TsSheet, SubRowView, TsEmptyState, TsBadge, and `Theme.default.uss`.
