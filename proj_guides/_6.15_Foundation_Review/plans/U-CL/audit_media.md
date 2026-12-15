# U-CL kit-use audit: MEDIA (read-only, 15 Dec 2026)

Scope: `TileStories/Assets/Framework/Media/Runtime/**` (no Tests/Editor). Paths below are relative to `TileStories/Assets/Framework/`. Short names: `MP.uss` = `Media/Runtime/Page/MediaPage.uss`, `MG.uss` = `MediaGallery.uss`, `MT.uss` = `MediaTile.uss`, `MPT.uss` = `MediaPageTokens.uss` (all in `Media/Runtime/Page/`), `ItemPage` = `MediaItemPage.cs`, `Panel` = `MediaItemPanel.cs`, `GalPage` = `MediaGalleryPage.cs`.
Kit read first: `Services/Runtime/Ui/Components/Page/{PageTopBar.cs,Page.uss,TsItemBar.cs}`, `Type/TsText.cs` (roles display-xl..ornament, caps), `Lists/{TsListRow.cs,TsTile.cs}`, `Messages/{TsProgress,TsDots,TsBadge}.cs`, `Page/TsEmptyState.cs`, `Surfaces/{TsPanel.cs,Surfaces.uss:63-92}`, `Buttons/TsStatusDot.cs`.

Reading honesty: the 23 UI-building files (4 `.uss`, 7 + 10 page/piece `.cs`, PanoramaPiece, MediaTileMotion) were read in full. The other 85 files (Rules, Service, Playback, Preview, Data, Sets, Show, ItemPlayback) were grep-scanned for `VisualElement|style.|new Ts*|AddToClassList|Label|Color|Painter2D|UIElements`; they build no UI (only hits: `Preview/PreviewSurface.cs:16,34` is an input surface; `Service/MediaSet.cs:39,43` stores an origin element). No `.uxml` exists in scope.

Line map for the concatenated USS evidence: all `MPT.uss` lines are file lines.

---

## A. Pages and skeletons

Where the screens live: the **gallery** is mounted in the card's page slot (`AppShell/Runtime/AppMediaHost.cs:303,389`) or in a `TsSheet` dock (`AppMediaHost.cs:~414`); the **item page** sits on the kit `PageView` (`ItemPage.cs:96`). Legend: OK = kit; LOCAL = own element + USS class; layout = a plain container with layout-only rules (not counted in the share).

### A1. Item page (`MediaItemPage`, `MediaItemPanel`, Pieces)

| Node | Built from now (evidence) | Should be |
|---|---|---|
| frame `view.Root` + `.md-page` | OK kit `PageView` (ItemPage.cs:96) | same |
| head | OK `TsPanelBar(view.Bar, Auto, Top)` (ItemPage.cs:97, 830) | same |
| head row: ✕, ‹, On the wall, title, path | OK `PageTopBar` (ItemPage.cs:98-102; PageTopBar.cs:46-62) | same |
| head 2nd line "Photo · 1662" | LOCAL `Label.md-page__line` inserted into the kit bar's `Head` (ItemPage.cs:103, 836-842; MP.uss:7) | PageTopBar subtitle part: **missing in kit, add to kit first** |
| column | layout `.md-page__column` (MP.uss:9) | |
| plate | OK `TsPanel("glass")`, kind `stage` for 3D/360/soon (ItemPage.cs:107, 188, 209, 472) | same |
| stage | layout (ItemPage.cs:110) | |
| picture: blur fill | LOCAL `.md-picture__fill` + `filter: blur(24px)` (PicturePiece.cs:368; MPT.uss:85; MP.uss:25) | picture layer, kit `TsMediaFrame` option "blurred fill": missing in kit |
| picture: frame | OK `TsMediaFrame` (PicturePiece.cs:372) | same |
| picture: point markers / chosen frame | OK `TsPointMarker`, `TsShowFrame` (PicturePiece.cs:388, 379) | same |
| then and now: pictures | image layers (ThenNowPiece.cs:623-629) | |
| then and now: handle line | LOCAL `.md-thennow__handle` 2 px line (ThenNowPiece.cs:583-588; MP.uss:37; MPT.uss:13) | kit compare handle: missing in kit |
| then and now: knob, year tags | OK `TsIconButton("compare")`, `TsBadge("tag")` (ThenNowPiece.cs:585, 633) | same |
| video: poster / frame | image layers (VideoPiece.cs:703-710) | |
| video: caption | LOCAL `Label.md-video__caption` with own size, colour, radius, scrim (VideoPiece.cs:711; MP.uss:145) | kit caption-over-media plate: missing in kit |
| audio: rings, disc | LOCAL `.md-audio__ring/__disc` with literal opacity (AudioPiece.cs:235-251; MP.uss:148-153) | kit "Effect" illustration: missing in kit |
| audio: voice bars | OK `TsVoiceWave` (AudioPiece.cs:252) | same |
| audio: carousel dots | LOCAL `.md-audio__dot` (AudioPiece.cs:271-281; MP.uss:157-159) | `TsDots` (Messages/TsDots.cs) |
| 3D: surface, chips, markers | OK `TsChip("filter")` with dot, `TsPointMarker` (ModelPiece.cs:220-223, 89) | same |
| 3D: "Drag to turn" | MISUSE `TsButton` made non-interactive with `pickingMode=Ignore` (ModelPiece.cs:96-100) | `TsBadge` tag form, or kit hint |
| 360: plan tile | OK `TsPanel("glass")` (PanoramaPiece.cs:69) holding LOCAL `MiniPlanView` own Painter2D drawing (MiniPlanView.cs:564-594) | kit mini-map: missing in kit |
| coming soon (stage) | LOCAL `ComingSoonPiece`: 9 tiles with own Painter2D, literal fractions (ComingSoonPiece.cs:364-385; MP.uss:84-89) | `TsEmptyState.Illustration` slot with a kit illustration: missing in kit |
| commands (kind row + base bar) | layout VEs `.md-page__commands/__kinds/__base` on the plate (ItemPage.cs:112-115; MP.uss:15-17) | kit command bar: missing in kit (see MEDIA-40) |
| hair line between rows | LOCAL `.md-page__rule` (ItemPage.cs:114; MP.uss:16) | kit divider: missing in kit |
| time bar | OK `TsSegmentBar` (ItemPage.cs:290) | same |
| keys (1x, CC, Words, play, ±10) | OK `TsButton`, `TsIconButton` (TimeRows.cs:637, 643) | same |
| see through: eye, ruler, check | OK `TsIconButton`, `TsSlider` (SeeThroughRuler.cs:493, 498, 502) | same |
| Slide / Fade | OK `TsSegmented` (ItemPage.cs:573) | same |
| base slots | OK `TsIconButton(..., Label=, Cta=, Form=)` (ItemPage.cs:590) | same |
| panel | OK `TsPanel("glass")` (Panel.cs:74) | same |
| panel grabber | LOCAL `.md-panel__grabber` 40x5 bar (Panel.cs:76-79; MP.uss:94; MPT.uss:7-8) | kit grabber part (the sheet has `ts-sheet__grab-bar`, Surfaces.uss:92, not reusable alone): missing in kit |
| panel ⌄ | OK `TsChevron` (Panel.cs:80) | same |
| panel first line | LOCAL `Label.md-panel__first` (Panel.cs:89; MP.uss:97) | `TsText("caption")` |
| eyebrows, caption, credit, titles | OK `TsText` roles (Panel.cs:92,96,104,105,115,126,135,137,144) | same |
| caption point ① | OK `TsPointMarker` (Panel.cs:109) | same |
| ⓘ info row | LOCAL row `.md-panel__info` + `TsIcon("info")` + `TsText`, kit icon restyled (Panel.cs:180-193; MP.uss:167-171) | kit info line: missing in kit |
| point rows ("In this picture") | LOCAL row: `TsPointMarker` + `.md-panel__thumb` + `TsText` + `TsChevron` (Panel.cs:492-505; MP.uss:99-101) | `TsListRow` (as the parts list does, Panel.cs:281) |
| chosen point card | OK `TsPanel("solid")` (Panel.cs:509) with LOCAL head row (Panel.cs:511-521; MP.uss:107) and OK `TsPictureLink` (Panel.cs:526) | `TsListRow` chosen inside the panel |
| point thumb crop | LOCAL `.md-panel__thumb` (Panel.cs:555-565; MP.uss:101) | `TsListRow.Picture` or `TsMaskedImage` (Components/Media) |
| invitation cards | OK `TsPanel("glass")` + OK `TsIconButton`, LOCAL `.md-panel__invite-thumb` 72 px (Panel.cs:538-550; MP.uss:111-112) | `TsListRow` with Picture + Trailing |
| parts list, animations list | OK `TsListRow` with Picture/Progress/Trailing (Panel.cs:281, 406) | same |
| tour stop head | LOCAL row of two `TsChevron` secondary + eyebrow (Panel.cs:255-262; MP.uss:106) | kit stepper: missing in kit |
| transcript lines | OK `TsText("body")` + `TsReadAlong` (Panel.cs:346, 386); lit colour LOCAL `.md-panel__line--lit` (MP.uss:176-177) | kit read-along lit state |
| coming soon (panel) | OK `TsEmptyState` + `TsButton` actions (Panel.cs:312; ItemPage.cs:493-494); `TsText("caption")` info rows | same |
| item bar | OK `TsItemBar` (ItemPage.cs:119) | same |
| ⌃ in Full | OK `TsChevron(Up, Primary)` (ItemPage.cs:122) | same |
| animation overlay: Again, play, slider, Style | OK `TsIconButton`, `TsSlider`, `TsButton` (AnimationOverlay.cs:41, 104, 107, 115) | same |
| animation overlay: "0:08 / 0:20" | LOCAL `Label.md-anim__time` (AnimationOverlay.cs:111; MP.uss:163) | `TsText("caption")` |
| floating video: panel, buttons | OK `TsPanel("glass")`, `TsIconButton` (FloatingVideo.cs:422, 431, 445) | same |
| floating video: progress | LOCAL `.md-float__progress/__fill`, width set in C# (FloatingVideo.cs:435-440, 490; MP.uss:185-186) | `TsProgress` bar thin |
| floating video: time | LOCAL `Label.md-float__time` (FloatingVideo.cs:441; MP.uss:187) | `TsText("eyebrow"/"caption")` |

### A2. Gallery page (`MediaGalleryPage`, `GalleryFilterBar`, `MediaTileView`, `MediaTimelineView`)

| Node | Built from now (evidence) | Should be |
|---|---|---|
| frame `.md-gallery` + `ScrollView` | layout (GalPage.cs:105-110) | |
| page head | NONE of its own: the card's head hosts it; instead a LOCAL "overline" = `.md-overline__rule` VE + `TsText("eyebrow", Caps)` with accent colour and bold forced by domain CSS (GalPage.cs:112-121; MT.uss:5-25) | a kit section header (page head or eyebrow with rule): missing in kit |
| top line: Grid / Timeline | OK `TsSegmented(..., "auto") { Size="compact" }` (GalPage.cs:127) | same |
| top line: filter field | OK `TsField("button")` (GalPage.cs:130) | same |
| top line container | layout `.md-gallery__line` (GalPage.cs:125) | |
| open filter panel | OK `TsPanel("solid")`, padding overridden by `.md-gallery__panel.ts-panel` (GalPage.cs:146; MG.uss:23-25) | same, no override |
| pinned top line | LOCAL `.md-gallery__pinned` own glass-sheet background, translate, transition (GalPage.cs:185-188; MG.uss:188-198) | `TsPanelBar` / `TsPanel` kind: missing as a "sticky bar" in kit |
| veil | OK `TsVeil` (GalPage.cs:180) | same |
| filter rows (kinds, eras, points, moment) | OK `SubRowView { Alone, Shown, Head }` (GalleryFilterBar.cs:88) with kit `AddKind/AddPeriodKey/AddPeriodDot/AddInner/AddInnerDot` | same |
| filter titles | OK `TsText("eyebrow")` (GalleryFilterBar.cs:155) | same |
| filter foot: order, "N shown", close | OK `TsButton("outline","s")`, `TsText("caption")`, `TsChevron(Up, Primary)` (GalleryFilterBar.cs:62-66) in layout `.md-filters__foot` | same |
| pinch density dots | LOCAL `.md-gallery__density` pill + `.md-gallery__density-dot` (GalPage.cs:192-199; MG.uss:207-222) | `TsDots` on a kit glass pill |
| tile | LOCAL `.md-tile` own surface (radius-l, surface-2, overflow) with `.md-tile__picture` (MediaTileView.cs:270-275; MT.uss:27-34, 59-66) | kit media tile: missing in kit (`TsTile` is thumb + name + line, not a picture tile) |
| tile chip / tag | OK `TsBadge("tag")` (MediaTileView.cs:280, 284) | same |
| tile Play, Full, wide Play | OK `TsIconButton` (MediaTileView.cs:330, 333, 347) | same |
| tile wide row words | OK `TsText("eyebrow"/"body")` (MediaTileView.cs:340-342) + LOCAL width/ellipsis rules (MT.uss:147-157) | same |
| tile gold wall dot | LOCAL `.md-tile__wall-dot` 20/15 px, ring (MediaTileView.cs:353; MT.uss:102-112; MPT.uss:46-48) | `TsStatusDot` or `TsBadge("dot")` |
| tile moving frames, arc | LOCAL `.md-tile__live/__arc` + OK `TsDemoRing` (MediaTileMotion.cs:88-94); arc = own Painter2D (MediaTileMotion.cs:264-282) | kit demo effect |
| Timeline view | OK `TsTimeline(Lanes)`, now line, now tag (MediaTimelineView.cs:456-460, 521) | same |
| dock strip head | OK `TsText("label")` x2, `TsIconButton("sliders")`; LOCAL `.md-gallery__strip-dot` (GalPage.cs:172-178; MG.uss:110-116) | dot: `TsStatusDot`/`TsBadge("dot")` |
| dock | OK `TsSheet(true)` (AppMediaHost.cs:~414), `Dock.FilterRow` | same |
| coming soon (no lanes) | LOCAL `ComingSoonPiece` + two `TsText` in `.md-gallery__soon` (GalPage.cs:152-160; MG.uss:154-162) | `TsEmptyState` (the item panel uses it, Panel.cs:312) |

### A3. C# `style.*` assignments (Section 8 of the brief)

Layout-only or state-driven, allowed to stay: every `style.display =` (ItemPage.cs:100, 444, 474, 543, 578, 606, 738; Panel.cs:94-146 and others; GalPage.cs:141, 166, 182, 187, 200, 265, 482, 579-582; PanoramaPiece/ModelPiece/PicturePiece/ThenNow/Video/Audio piece `display`); sizes and positions computed from the stage (PicturePiece.cs:403-426; ModelPiece.cs:246-247, 262-263, 320-321; PanoramaPiece.cs:98-99, 115-116; VideoPiece.cs:737-746; AudioPiece.cs:229-230; ThenNowPiece.cs:603-604, 617, 619; GalPage.cs:469, 702; Panel.cs:204, 207; FloatingVideo.cs:490); picture data (`backgroundImage/Size/Position`: Panel.cs:542, 560-563; MediaTileView.cs:294-298; PicturePiece.cs:370); See-through amount and Then-opacity from rules (PicturePiece.cs:441-442; ThenNowPiece.cs:618).
Look-like, flagged in B: `style.opacity` fades computed in C# (GalPage.cs:346-348, 616; MediaTileMotion.cs:246) and `style.scale` with literal (AudioPiece.cs:195).

---

## B. Findings

| id | level | path:line | what is wrong | kit part it should use | size |
|---|---|---|---|---|---|
| MEDIA-1 | token | MPT.uss:3-49 (41 numeric `--md-*` lengths, set on `.ts-app`) | Media's private sizing tokens in the global app scope: plate side 8 px, row 64 px, grabber 40x5 (:5-8), thumbs 48/72 (:10-11), handle 2 px, column 480 px (:13,15), wide row 76/64, strip 74 (:41-44), wall dot 20/15/2 (:46-48). They duplicate or should be theme tokens; a second token vocabulary beside `--ts-*`. (This confirms the "~40 literals" hint: 41 by grep.) | `--ts-space-*`, `--ts-touch-target`, `--ts-grabber-*` (Surfaces.uss:92), a list-row picture token | M |
| MEDIA-2 | token | MPT.uss:17-20, 22, 25, 38-39 | Position magic numbers tied to other parts' heights (soon tile 56/gap 4/grid 184/hole 68; Full commands at 100; bar lift -16; Full bar at 172; Full caption at 240). They break silently when the item bar or a bar changes. | derive from kit bar/nav tokens | M |
| MEDIA-3 | token | MPT.uss:26-37 | Effect disc 80, rings 96/128/152, ring lines 4/2, wave 160x32, dot 6, floating video 176x99 top 112, all literal px. | kit tokens for the Effect illustration and for a floating mini-panel | M |
| MEDIA-4 | token | MPT.uss:53, 59, 74 | `--md-stage-tallest: 360`, `--md-pano-aspect: 1.4286`, `--md-model-aspect: 1.3333`: plain numbers used as style channel into C# (ItemPage.cs:26, 723; ModelPiece.cs:20; PanoramaPiece.cs:16). C# also keeps fall-backs `4f/3f` and `1.4f` (ModelPiece.cs:56; PanoramaPiece.cs:47). | a theme number token read via one kit helper | S |
| MEDIA-5 | token | MPT.uss:64, 67, 69, 70 | mini-plan: 64 px size, 0.3 cone alpha, 2 px ring, 8 px dot, literal. | theme tokens | S |
| MEDIA-6 | token | MPT.uss:85, 88, 89 | `blur(24px)`, `translate: 72px -96px`, `rotate: 18deg` literal. | motion/blur theme tokens | S |
| MEDIA-7 | token | MP.uss:150-152, 158 | literal `opacity: 0.85 / 0.5 / 0.25 / 0.5` (rings, dot). | alpha theme tokens | S |
| MEDIA-8 | token | MP.uss:134 (via cut rule), MG.uss:231 | literal `transition-duration: 0s` (Reduce Motion cut) beside the token durations. | a `--ts-duration-none` token or the theme's reduced-motion switch | S |
| MEDIA-9 | token | AudioPiece.cs:194; MediaTileMotion.cs:268-282; ComingSoonPiece.cs:372-383; MiniPlanView.cs:569 | look numbers in C# painters: ring scale `0.06f`, phase `0.21f`; arc `lineWidth 3f`, centre `0.62f`, 205/335 deg, dash 7, gap 6; azulejo `0.06/0.32/0.09`. | theme tokens read through `CustomStyleProperty`, as MiniPlanView already does for its colours | M |
| MEDIA-10 | token | Panel.cs:441-457 (`RevealAnimations`: 300 ms, `Pow(1-t,3)`, `Every(16)`); ItemPage.cs:433 (`300`); ItemPage.cs:340 (`3f` segment gap); ModelPiece.cs:23-24; PanoramaPiece.cs:17-20 | duration and easing literals in C# instead of the motion tokens. | `UiMotion` (Services/Runtime/Ui/Motion/UiMotion.cs) / `--ts-duration-*` | S |
| MEDIA-11 | element | ItemPage.cs:103, 836-842; MP.uss:7 | **Hint verified.** The item page adds its own `Label.md-page__line` as the 2nd child of the kit bar's public `PageTopBar.Head` (`PageTopBar.cs:31`, written by `Head.Insert(1,…)`), with own font-size, colour and ellipsis. `ShowLines` flips it on and off against the path line (ItemPage.cs:735-740). The kit head has title + path only. | PageTopBar subtitle part: **missing in kit, add to kit first** (then `TsText("caption")`) | M |
| MEDIA-12 | element | Panel.cs:89-91; MP.uss:97 | `Label.md-panel__first` own caption look. | `TsText("caption")` | S |
| MEDIA-13 | element | AnimationOverlay.cs:111, FloatingVideo.cs:441; MP.uss:163, 187 | time labels `Label` with own font-size (`caption`, `eyebrow`) and ink. | `TsText` | S |
| MEDIA-14 | element | VideoPiece.cs:711; MP.uss:145 | caption over the video is a `Label` with own size, colour, padding, radius, scrim background. | kit caption plate over media: missing in kit | M |
| MEDIA-15 | element | MT.uss:20-25; MP.uss:168, 170-171, 175-177; MG.uss:105, 159; MT.uss:147 | domain rules restyle `TsText`/`TsIcon`: accent-text + bold on the eyebrow, heading size on a `title`, bold/ink on caption, icon size and colour, text-align, margins. | roles/variants in `Type.uss`; no `.ts-type`/`.ts-icon` selectors in domain sheets | M |
| MEDIA-16 | element | ComingSoonPiece.cs:364-385; MediaTileMotion.cs:264-282; MiniPlanView.cs:564-594 | three own Painter2D drawings (azulejo tile, dashed 3D arc, plan cone). Illustrations, not icons, but own geometry with literals. | kit illustration / demo-effect parts: missing in kit | M |
| MEDIA-17 | component | Panel.cs:492-505; MP.uss:99-101 | each point row is a local row (marker, round thumb, heading+caption words, chevron) styled like a list row, while the parts list and the animation list in the same panel are `TsListRow` (Panel.cs:281, 406). Three row versions in one panel (point row, raised card, invite card). | `TsListRow` (Picture, Trailing, Chosen) | M |
| MEDIA-18 | component | Panel.cs:507-521; MP.uss:107, 111-112, 200 | raised point card and invitation card: own head/row layout in a `TsPanel`, own thumb (72 px / 48 px). | `TsListRow` chosen/with Picture inside the kit panel | M |
| MEDIA-19 | component | Panel.cs:555-565; MP.uss:101 | `.md-panel__thumb` round crop with own border on-accent, radius round, surface-2. Third thumb version beside `TsItemBar` thumb and `TsListRow.Picture`. | `TsListRow.Picture` or `TsMaskedImage` | S |
| MEDIA-20 | component | Panel.cs:76-79; MP.uss:94; MPT.uss:7-8 | own grabber bar; the kit one exists only inside `TsSheet` (`.ts-sheet__grab-bar`, Surfaces.uss:92). Second grabber. | standalone kit Grabber: missing in kit | S |
| MEDIA-21 | component | FloatingVideo.cs:435-440, 490; MP.uss:185-186 | own progress line (track + fill, width written in C#). Kit has `TsProgress` bar/thin, `TsSlider`, `TsSegmentBar`; the animation overlay uses `TsSlider` (AnimationOverlay.cs:107) for the same job. | `TsProgress` (Thin) | S |
| MEDIA-22 | component | AudioPiece.cs:271-281; MP.uss:157-159 | carousel dots as local `.md-audio__dot`. | `TsDots` | S |
| MEDIA-23 | component | GalPage.cs:192-199; MG.uss:207-222 | pinch density dots + pill as local elements. | `TsDots` on a kit glass pill | S |
| MEDIA-24 | component | MediaTileView.cs:353; MT.uss:102-112; GalPage.cs:173; MG.uss:110-116 | gold wall dot (tile) and strip dot as plain styled `VisualElement`s. | `TsStatusDot` / `TsBadge("dot")` | S |
| MEDIA-25 | component | ModelPiece.cs:96-100; MP.uss:52-54 | a hint made from `TsButton` with picking off and children forced ignore; a Full-mode rule hides its `.ts-btn__words`. A button that is not a button. | `TsBadge("tag")` or a kit hint | S |
| MEDIA-26 | component | GalPage.cs:152-160; MG.uss:154-162 vs Panel.cs:312 | Coming soon exists twice: gallery = `ComingSoonPiece` + 2 `TsText`; item page = `TsEmptyState` (plus `ComingSoonPiece` again on the stage, ItemPage.cs:475). | `TsEmptyState` everywhere with one kit illustration | M |
| MEDIA-27 | component | Panel.cs:180-193; MP.uss:167-171 | ⓘ info row: `TsIcon` resized and recoloured by domain CSS plus own wrap/flex layout. | kit info line: missing in kit | S |
| MEDIA-28 | component | MP.uss:27, 54, 70, 74, 76, 105, 126, 168, 189, 193, 194; MG.uss:23, 105, 159; MT.uss:20, 147 | 16 domain selectors touch kit classes: `.ts-media__frame` (radius zeroed), `.ts-btn__words` (hidden), `.ts-seg` and `.ts-seg__item` (basis, padding), `.ts-btn` (align, margin, padding), `.ts-ibtn__label` (margins, hidden), `.ts-ibtn`, `.ts-icon`, `.ts-panel`, `.ts-type`. | variants on the kit parts (compact segment, label-hidden button, flush frame); no domain selector on `.ts-*` | M |
| MEDIA-29 | component | Panel.cs:255-262; MP.uss:106 | tour step head = two `TsChevron` + eyebrow in a local row. | kit stepper: missing in kit | S |
| MEDIA-30 | component | MediaTileView.cs:270-275; MT.uss:27-34, 36-38 | the media tile (picture, focus crop, kind chip, play disc) has its own surface (radius-l, surface-2, stage tint) in Media's sheet; it is shared by the card's Best of (`Card/Runtime/Blocks/Media/Media.uss:15` already patches `.md-tile--stage`). | kit media tile: missing in kit | L |
| MEDIA-31 | component | ThenNowPiece.cs:583-588; MP.uss:37 | compare handle line is a local 2 px element holding a kit icon button. | kit compare slider/handle: missing in kit | S |
| MEDIA-32 | component | ItemPage.cs:114; MP.uss:16, 121 | `.md-page__rule` local hair line between command rows. | kit divider: missing in kit | S |
| MEDIA-33 | bar | ItemPage.cs:112-115; MP.uss:15-17, 119 | the commands (kind row + base bar) are two local rows on the plate, 64 px each (`--md-row`), and in Full become a local glass row with own background and radius. Not a kit bar. | kit command bar (like TsItemBar/TsNavBar frame): missing in kit | L |
| MEDIA-34 | bar | GalPage.cs:185-188; MG.uss:188-198 | pinned top line = own glass-sheet bar with translate and transition. | `TsPanelBar` / kit sticky bar: missing | M |
| MEDIA-35 | bar | GalPage.cs:112-121; MT.uss:5-25 | the gallery has no kit head; a local "overline" (rule + eyebrow) plays the head role, and the Best of reuses it. Item page head is `PageTopBar`; gallery is not. Two different heads for two Media pages. | a kit page head or section header: missing in kit | M |
| MEDIA-36 | surface | MP.uss:45, 48, 59 | `background-color: var(--ts-glass-panel)` on `.md-page__commands` (3D, 360) and `.md-model--solid` set by the domain. | `TsPanel` kind | S |
| MEDIA-37 | surface | MP.uss:84, 87-88, 119 | `.md-soon` own plate (glass-tab, radius-m); tile and hole own radius/border; Full commands own bg + radius-l. | kit surface kinds | S |
| MEDIA-38 | surface | MP.uss:143, 147, 182, 145 | `.md-video/.md-audio` letterbox bg, Effect surface-2, float frame letterbox, caption scrim: own backgrounds. | kit media-stage surface | S |
| MEDIA-39 | surface | MG.uss:207-210 | density pill own glass-panel bg and pill radius. | kit glass pill | S |
| MEDIA-40 | skeleton | ItemPage.cs:106-121 | item page tree is `column > plate(stage, commands(kinds, rule, base)) + panel + itembar` with `commands` an unnamed local component and two parallel Coming-soon structures (stage piece + panel empty state). | kit command bar, one Coming-soon | M |
| MEDIA-41 | skeleton | GalPage.cs:123-145, 185-188 | the same top line is moved between four hosts (Top, Panel, Pinned, Dock.FilterRow) by `Seat()` re-parenting a single element; the page owns the bar placement the kit should own. | kit bar with a pinned mode | M |
| MEDIA-42 | C# | GalPage.cs:346-348, 616; MediaTileMotion.cs:246; AudioPiece.cs:195 | `style.opacity` fades and `style.scale` computed in C# (FadeEdgeRule alphas, arc alpha, ring scale). Fade is look; values come from rules, not tokens. | kit fade/mask edge part; scale from motion token | S |
| MEDIA-43 | dup | see C | the list of duplicates in section C. | | |

Level totals: token 10 (MEDIA-1..10), element 6 (11..16), component 16 (17..32), bar 3 (33..35), surface 4 (36..39), skeleton 2 (40,41), C# 1 (42). 42 findings (43 is the index to C).

---

## C. Duplicates (same thing in two or more versions)

1. **Head second line**: kit `PageTopBar` title + `PathLineView`; Media `Label.md-page__line` (ItemPage.cs:836-842) swapped with the path by `ShowLines`.
2. **Caption text**: `TsText("caption")` (Panel.cs:115, GalleryFilterBar.cs:64) vs `Label` + own CSS: `md-page__line`, `md-panel__first`, `md-anim__time`, `md-float__time`, `md-video__caption`.
3. **Coming soon**: `TsEmptyState` (Panel.cs:312) vs `ComingSoonPiece` + `TsText` (GalPage.cs:152-160) vs `ComingSoonPiece` on the stage (ItemPage.cs:475).
4. **Progress line**: `TsSegmentBar` (time bar), `TsSlider` (animation, see-through), `TsListRow.Progress` (animation row, Panel.cs:422), local `md-float__progress` (FloatingVideo.cs:435).
5. **Dots**: kit `TsDots`, `TsStatusDot`, `TsBadge("dot")` vs local `md-audio__dot`, `md-gallery__density-dot`, `md-gallery__strip-dot`, `md-tile__wall-dot`.
6. **Rows in the item panel**: `TsListRow` (parts, animations) vs local point row, raised card head, invitation card.
7. **Thumbs**: `TsItemBar` thumb, `TsListRow.Picture`, `TsTile` pic, local `md-panel__thumb`, `md-panel__invite-thumb`, `md-tile__picture`.
8. **Grabber**: `ts-sheet__grab-bar` vs `md-panel__grabber`.
9. **Eyebrow with rule**: `TsText("eyebrow")` vs `md-overline` (rule + restyled eyebrow), also used by the card's Best of.
10. **Glass plate**: `TsPanel("glass")` vs bare `background-color: var(--ts-glass-panel)` on commands/model (MP.uss:45, 48, 59, 119) and `--ts-glass-sheet` on the pinned bar (MG.uss:193).
11. **Hair line**: kit row dividers vs `md-page__rule`.
12. **Info line**: none in kit vs `md-panel__info` (used by credit and "link came from").
13. **Stepper**: `TsChevron` pair local (Panel.cs:255-262).
14. **Head of the two Media pages**: item = `PageTopBar`; gallery = card head + local overline.
15. **Tile**: `TsTile` (thumb + name + line) vs `MediaTileView` (picture tile) in the same app.

## D. Missing kit parts the Media scope needs (add to kit first)

1. PageTopBar subtitle slot (kind + date line under the title, hidden when the path shows).
2. Standalone Grabber (for a panel that peeks).
3. Section header / overline (rule + eyebrow) as a kit page head for gallery-type pages.
4. Media tile (picture, focus crop, kind chip, play disc, mark) + its stage tint.
5. Caption plate over media (video subtitle).
6. Info line (ⓘ + words).
7. Divider / hair rule.
8. Stepper (chevron, eyebrow, chevron).
9. Command bar for the kind row and base bar (and its Full glass row).
10. Sticky/pinned bar mode.
11. Kit illustrations: azulejo "coming soon", Effect (disc and rings), mini-plan, compare handle.
12. Blurred-fill option on `TsMediaFrame`.
13. Variants replacing domain overrides: compact `TsSegmented` in a row, `TsButton`/`TsIconButton` label-hidden, flush `TsMediaFrame`.

## E. Counts

- Files in scope (cs + uss + uxml, no Tests/Editor): 108. Read in full: 23 UI-building files. Grep-scanned, no UI built: 85. Kit files read: 14 (plus `AppMediaHost.cs:296-420` for mounting).
- Findings per level: token 10, element 6, component 16, bar 3, surface 4, skeleton 2, C# 1 = **42**. Size: L 2, M 15, S 25.
- Literals: 41 numeric `--md-*` tokens in MPT.uss; 4 literal opacities in MP.uss (150-152, 158); 2 `0s` durations; 16 domain selectors on kit classes (MEDIA-28); 0 `#hex`/`rgba(` in any Media USS or C# (checked by grep).
- Share of nodes that use the kit correctly: item page 47 kit of 66 (71%), gallery 22 kit of 29 (76%), together **69 of 95 = 73%** (plain layout containers excluded; a node counts as kit when its element is the kit class with no domain look override).

## F. Files read

Read in full (UI-building):
`Media/Runtime/Page/MediaPageTokens.uss`, `MediaPage.uss`, `MediaGallery.uss`, `MediaTile.uss`, `MediaItemPage.cs`, `MediaItemPanel.cs`, `MediaGalleryPage.cs`, `GalleryFilterBar.cs`, `MediaTileView.cs`, `MediaTimelineView.cs`, `TimeRows.cs`, `MediaTileMotion.cs`, `Pieces/AnimationOverlay.cs`, `AudioPiece.cs`, `ComingSoonPiece.cs`, `FloatingVideo.cs`, `MiniPlanView.cs`, `ModelPiece.cs`, `PanoramaPiece.cs`, `PicturePiece.cs`, `SeeThroughRuler.cs`, `ThenNowPiece.cs`, `VideoPiece.cs`.

Grep-scanned for UI constructs (none found): `Page/ItemPlayback.cs`; `Data/` (MediaKinds, MediaKitData, MediaRecords, MediaSets); `MediaRegistrations.cs`; `Playback/` (CardAudioPlayer, CardAudioService, CardVideoService, ICardAudio, ICardVideo, IVideoOutput, MediaPlayback, UnityVideoOutput, VideoPreviewPool); `Preview/` (CardPreviewService, CardPreviewStage, CardPreviewStage.Handles, DeviceAttitude, ICardPreview, IPreviewParts, IPreviewStage, PreviewSurface); `Rules/` (all 56 files incl. `Rules/Preview/*`); `Service/` (IMediaPlayer, MediaService, MediaSet, MediaState); `Sets/` (AnimateSetSource, MediaFile, PlaceMediaSource, WallMediaSource); `Show/MediaShowTargets.cs`.

Kit read: `Services/Runtime/Ui/Components/Page/PageTopBar.cs`, `Page.uss`, `TsItemBar.cs`, `TsEmptyState.cs` (header), `Type/TsText.cs`, `Lists/TsListRow.cs`, `TsTile.cs`, `Messages/TsDots.cs`, `TsProgress.cs` (header), `TsBadge.cs` (header), `Surfaces/TsPanel.cs` (header), `Surfaces.uss` (grab lines), `Buttons/TsStatusDot.cs` (header); also `AppShell/Runtime/AppMediaHost.cs:296-420`.
