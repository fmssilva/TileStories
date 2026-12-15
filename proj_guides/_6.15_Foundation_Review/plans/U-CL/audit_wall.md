# U-CL · Kit-use audit · area WALL (read-only)

Scope: `TileStories/Assets/Framework/Wall/Runtime/**` and `.../WallTime/Runtime/**`. Paths below are relative to `TileStories/Assets/Framework/` (so `Wall/Runtime/...` is `TileStories/Assets/Framework/Wall/Runtime/...`). The kit is `Services/Runtime/Ui/Components/*` and `Services/Runtime/Ui/Theme/Generated/Theme.default.uss`.

Coverage note (honest): the scope has 293 runtime files. The 14 files that build UI were read in full or in the UI-bearing parts (list in F). The ~280 data, rule, tracking and world-marker `.cs` files hold no UI Toolkit, so they were scanned with grep (`VisualElement`, `UIElements`, `style.`, `Painter2D`, `generateVisualContent`, `new Color`, `Color.`, `#hex`, `TMP`, `fontSize`), not read line by line. Every hit of those greps is judged below. There is no `.uxml` in WallTime and the only one in Wall is `ZoomControlView.uxml`.

Kit parts confirmed to exist (read): TsButton, TsIconButton (has `Status` dot: `Components/Buttons/TsIconButton.cs:106`), TsChip (`TsChip.cs:13`), TsPanel (kinds glass/solid/ink/raised/stage, `TsPanel.cs:22`), TsPanelBar, TsText (roles + caps from `--ts-type-caps`, `Type/TsText.cs:10-25`), TsMark, TsNotice (`ts-message`), TsListRow, TsChevron, TsProgress, TsDots, TsSlider (marks + pin, `TsSlider.cs:7-9`), TsTimeline (NowLine), TsMaskedImage, TsHalo, TsVolume, TsComet, TsShowFrame, EdgeIndicatorView, SubRowView, FullBalloonView. Tokens that matter here: `--ts-ontap-panel 290px`, `--ts-ontap-piece 128px`, `--ts-ontap-balloon-w 232px`, `--ts-ontap-recess 16px`, `--ts-tap-picture 120px`, `--ts-balloon-string 2px`, `--ts-slider-thumb 28px`, `--ts-tap-slop 10px`, `--ts-touch-target 48px`, `--ts-line-width`, `--ts-radius-s/m/l/xl`, `--ts-space-1..6`, `--ts-segment-height`, `--ts-dot-size` (all in `Theme.default.uss`, lines 86, 104-122, 136-148, 1163-1164).

---

## A. Pages and skeletons

Legend: K = kit part (OK). N = own element or local copy. Layout-only containers (flex rows, absolute hosts) are listed but not counted.

### A1. On tap, Premium (the small panel) - `Wall/Runtime/OnTap/World/OnTapView.cs`, `OnTap.uss`
| node | now | should be |
|---|---|---|
| frame `OnTapView : VisualElement` `.ts-ontap--panel` | own element, hosted in a World Space UIDocument by `UiDocumentContent` (`OnTapView.cs:83`, `UiDocumentContent.cs:13-69`) | layout shell; OK |
| face `Image` + baked ramp + border/radius | own `Image` (`OnTapView.cs:93,254`), `border-width:1px`, radii `16px` (`OnTap.uss:9`) | kit surface (TsPanel glass / media frame). **Missing in kit: picture card face with contrast ramp** (N) |
| `TsVolume` on the face | kit (`OnTapView.cs:255`; `OnTap.uss:12` overrides it) | K |
| eyebrow row | layout row (`OnTap.uss:15`) | OK |
| category icon | `VisualElement` + `backgroundImage = sprite` (`OnTapView.cs:290-293`; `OnTap.uss:17`) | TsIcon / UiIcons (N) |
| eyebrow text | `TsText("eyebrow")` (`OnTapView.cs:295`) with `.ToUpperInvariant()` and `.ts-type` overrides (`OnTap.uss:16`) | K, drop the overrides |
| title | `TsMark(..., "display")` (`OnTapView.cs:299`) | K |
| subtitle | `TsText("body")` (`OnTapView.cs:306`), color override (`OnTap.uss:19`) | K |
| button row | `TsIconButton("glass","m")` (`OnTapView.cs:244`, `MakeButton`) | K |
| raised Sub-row | `SubRowView` (`OnTapView.cs:76`) | K |

### A2. On tap, Playful (balloon bunch) - same files
| node | now | should be |
|---|---|---|
| main balloon + body | `FullBalloonView(FullBalloonView.Body())` (`OnTapView.cs:340-347`) | K |
| title and subtitle | `TsMark` and `TsText`; font-size and align overrides (`OnTap.uss:29-30,35`) | K, drop the overrides |
| button balloons | `FullBalloonView(TsIconButton)` (`OnTapView.cs:321`) | K |
| held glow | `TsHalo` (`OnTapView.cs:174`) | K |
| portrait balloon | `FullBalloonView(frame)`, frame = `VisualElement` + `Image` of a CPU-cut round texture (`OnTapView.cs:329-334,526-552`) | **missing in kit: round portrait picture** (TsMaskedImage has no disc motif) (N) |
| portrait ring | `VisualElement.ts-ontap__ring`, `2.5px` border, `42px` radii (`OnTap.uss:39`) | kit ring token (N) |
| split knot | own `generateVisualContent` + `Painter2D` bead (`OnTapView.cs:87,599-613`) | **missing in kit: string knot / bead** (N) |
| scroll (Media) | `SubRowView` layout "scroll" (`OnTapView.cs:76`) | K |
| tapes | `FullBalloonView.TapePart` (`OnTapView.cs:353`) | K |

### A3. Wall panel chrome - `Wall/Runtime/Panel/World/WallPanelView.cs`, `WallPanel.uss`
| node | now | should be |
|---|---|---|
| held glow | `TsHalo` (`WallPanelView.cs:245`) | K |
| reset button | `TsIconButton("expand","glass","s")` (`:247`) | K |
| line | `WorldLineView` LineRenderers, tones from `--ts-wall-panel-line/halo` (`:53-54`, `WallPanel.uss:2-5`) | K (tokens) |
| content page `.ts-wall-panel__page` | `background-color: var(--ts-glass-panel); color: var(--ts-ink)` (`WallPanel.uss:7-10`; used by `Card/Runtime/OnWall/World/CardOnWallView.cs:88`) | TsPanel glass (N) |

### A4. Zoom controls - `Wall/Runtime/Zoom/Screen/ZoomControlView.uxml/.uss/.cs`
frame `.ts-zoom-control` (layout, `uss:4-10`) > strip: 3 x `<ts:TsIconButton kind="glass" over-media>` (`uxml:6-8`) K. Dock (`uxml:11`): `<ts:TsChip kind="suggestion" over-media>` (`uxml:12`) K, but `opacity:0.88` overrides it (`uss:29-31`) (N); corner `<ts:TsIconButton>` (`uxml:13`) K with a class that has no rule.

### A5. AR status panel and notice - `Wall/Runtime/Session/Screen/ArStatusPanelView.cs`, `ArStatus.uss`
| node | now | should be |
|---|---|---|
| notice | `TsNotice(title,"system",warn/info)` (`cs:26`) | K, but its look is overridden (`uss:9,34-39`) (N) |
| panel | `TsPanel("glass")` (`cs:42`) | K |
| head row `.ar-panel__head` | own row (`cs:44-45`, `uss:15`) | TsPanelBar / TsListRow head (N) |
| head badge `.ar-panel__head-badge` | own disc: `TsIcon("ar")` + `TsStatusDot` (`cs:46-49`, `uss:16-29`) | `TsIconButton` with `Status` (`TsIconButton.cs:106`) (N) |
| head words | 3 x `TsText` eyebrow/heading/caption (`cs:53-55`) | K |
| close | `TsIconButton("close","glass","s")` (`cs:97`) | K |
| rows | `TsListRow` (`cs:71`), `TsButton("text","s")` (`cs:82`), value `TsText caption` (`cs:76`; `uss:33` colour override) | K |
| settings chevron | `new TsIcon("chev")` (`cs:90`) | TsChevron Secondary (N) |

### A6. Time control - `WallTime/Runtime/Control/Screen/TimeControlView.cs`, `TimeControl.uss`
Whole page is local: nothing but the mount code is kit. Tree: root `.ts-time-root` (layout) > entry chip, panel > value line, ruler (track, fill, ticks, tick words, thumb), actions row (As painted, Done).
| node | now | should be |
|---|---|---|
| entry chip | Unity `Button` + `.ts-time-entry` own look (`cs:82`, `uss:13-27`) | TsChip suggestion/glass (N) |
| panel | `VisualElement .ts-time`: own radius, border, glass bg (`cs:86`, `uss:29-40`) | TsPanel glass (N) |
| value line | `Label` + `ts-el--display` + own size/bold/ellipsis (`cs:89-91`, `uss:42-52`) | TsText display or title (N) |
| ruler: track, fill | own `VisualElement`s (`cs:183-188`, `uss:60-77`) | TsProgress / TsSlider track (N) |
| ticks | own dots `--ts-dot-size` (`cs:193-203`, `uss:79-92`) | TsDots / TsSlider marks, **missing in kit: stepped ruler with a word under each stop** (N) |
| tick words | `Label` own size/colour (`cs:198`, `uss:94-121`) | TsText caption (N) |
| thumb | own `24px` disc (`cs:204`, `uss:123-133`) | TsSlider knob (`--ts-slider-thumb 28px`) (N) |
| action chips | Unity `Button` + `.ts-time__chip` (`cs:278-283`, `uss:142-158`) | TsChip / TsButton (N) |

### A7. Azu world view - `Wall/Runtime/Panel/World/AzuWorldView.cs`
host (layout, `:234-236`) > `TsComet` K (`:237`) + figure `VisualElement` (mascot picture set by the root's `Dress`, `:238-247`; mascot art, not an icon; its `backgroundSize`/`scale` are fit and mirror layout). No finding.

### A8. Chosen-place guide - `Wall/Runtime/Panel/World/ChosenPlaceGuide.cs`
host (layout, `:137-143`) > `TsShowFrame` K (`:144`) + `EdgeIndicatorView` K (`:145`). The edge indicator on the wall panel (`WallPanelView.cs:667`) is the same kit view. No finding.

### A9. World views (no UI Toolkit)
`MarkerView`, `MarkerClusterView`, `MarkerRingView`, effects, `WorldLineView`, `FlatWallView`, `MarkerLeaderLine`: world-space TMP, Image, SpriteRenderer, LineRenderer. Their looks come from the wall's Editor-authored data (category colours, hex), not from the theme. Only the literal fallbacks are judged (WALL-12). The mini plan has no code in this scope (the Mini is `Components/Mini`, kit; Wall only reads its rectangle through `WorldLayer`: `WorldLayer.cs:12,20`). There is no now-dash element in WallTime: the time control's "now" is the `ts-time__tick--now` dot (`uss:90-92`); the kit has the dashed NowLine only in `TsTimeline` (Media lanes).

---

## B. Findings table

| id | level | path:line | what is wrong | the kit part it should use | size |
|---|---|---|---|---|---|
| WALL-1 | token | Wall/Runtime/OnTap/World/OnTap.uss:9 | `border-width:1px`; four radii `16px` | `--ts-line-width`; `--ts-ontap-recess` (16px, exists, unused) or `--ts-radius-m/l` | S |
| WALL-2 | token | OnTap.uss:14,20,21,28,41 | paddings and margins in px: `0 15px 2px 15px`, `8px 4px 10px 4px`, `0 8px 8px 8px`, `8px 30px 34px 30px`, `4px 6px` | `--ts-space-*` | S |
| WALL-3 | token | OnTap.uss:16,18,19 | `letter-spacing:1px`, `margin-top:1px`, `2px` | text spacing from the kit text role; `--ts-space-1` | S |
| WALL-4 | token | OnTap.uss:27,36,42 | `224px x 212px` body, `82px` portrait, `8px x 8px` knot | `--ts-ontap-balloon-w` (232) / `--ts-ontap-piece` / a token | M |
| WALL-5 | token | OnTap.uss:39 | ring `-1px` x4, `2.5px`, `42px` x4 | `--ts-outline-width`, `--ts-radius-round` | S |
| WALL-6 | token | Wall/Runtime/OnTap/World/OnTapView.cs:33-47,83,259 | design consts `PanelW 280`, `PictureTop 118`, `FaceRadius 16`, `BodyW 224/BodyH 212`, `PictureD 82`, `LinePx 2.9`, `340x330` are a second source of truth: the theme already has `--ts-ontap-panel 290`, `--ts-ontap-piece 128`, `--ts-tap-picture 120`, `--ts-ontap-balloon-w 232`, `--ts-ontap-recess 16`, `--ts-balloon-string 2` with other values | read those tokens (`ThemeController.TryResolverFor` + `TryNumber`, as `OnTapHost.cs:~218` already does for durations) | M |
| WALL-7 | token | Wall/Runtime/Panel/World/WallPanelView.cs:41,42,44,225 | `LookGapPt 32`, `SpaceGapPt 8`, `TouchTargetPt 44`, `HeldRadius 16f` hard-coded. Comments say "pt: --ts-touch-target", but that token is 48 (`Theme.default.uss:114`) while the const is 44 | tokens `--ts-space-6`, `--ts-space-2`, `--ts-touch-target`, `--ts-ontap-recess` | S |
| WALL-8 | token | Wall/Runtime/Zoom/Screen/ZoomControlView.uss:6,25,30 | `top:44%`, `bottom:20%` (a dock height guess; C# overrides it, `ZoomControlView.cs:81-89`), `opacity:0.88` | placement from `WorldLayer` rows only; opacity from the chip's over-media look | S |
| WALL-9 | token | Wall/Runtime/Session/Screen/ArStatus.uss:4 | `width:94%` | `--ts-fmt-*` width token | S |
| WALL-10 | token | WallTime/Runtime/Control/Screen/TimeControl.uss:16,33,41(40px),56,64,81,84,98,109,114,126-130,144,157 | ~20 px/opacity literals: `bottom:132px`, `bottom:120px`, `height:40px` (x2), `height:56px`, `top:14px/12px/4px`, `margin-left:-4px/-12px`, `left:-36px/-4px/-72px`, `width:80px`, thumb `24px`, `border-width:2px`, `opacity:0.45` | `--ts-bar-height`, `--ts-button-height-s`, `--ts-slider-thumb`, `--ts-space-*`, kit disabled look | M |
| WALL-11 | token | WallTime/Runtime/Control/Screen/TimeControlView.cs:217 | drag slop `6f` | `--ts-tap-slop` (10px) | S |
| WALL-12 | token | Wall/Runtime/Markers/World/MarkerClusterView.cs:39,43,102,310; MarkerHaloEffect.cs:19; MarkerRippleEffect.cs:23; Data/WallRuntimeSettings.cs:89,100,114,127; Markers/MarkerVisualSettings.cs:58-59; Markers/WallMarkerStyle.cs:25,48; Rules/StatusRamp.cs:32,41-46; Rules/CategoryPalette.cs:28; Rules/BadgeCategoryPalette.cs:35; Rules/MarkerVisualResolver.cs:148 | literal colours in code: cluster fallback grey, cluster disc `(0.12,0.12,0.14,0.92)`, white count, gold `0.949,0.792,0.443` / `#F2CA71` repeated 6 times (the wall gold exists as `--ts-wall-mark`), default hex strings, status ramp. These are world-space marker looks, authored by the Editor data; only the code defaults are a second palette | read `--ts-wall-mark` and the status/ink tokens for defaults; keep Editor data as the override | M |
| WALL-13 | element | OnTapView.cs:290-293; OnTap.uss:17 | category icon is a `VisualElement` with `backgroundImage` of a marker sprite, plus `-unity-background-image-tint-color` | TsIcon / UiIcons (or a TsIcon that takes a sprite) | M |
| WALL-14 | element | OnTapView.cs:295; OnTap.uss:16,29-30,35 | eyebrow upper-cased in C# (`ToUpperInvariant`) though TsText does caps from `--ts-type-caps` (`TsText.cs:10-12`); `.ts-type` gets local `letter-spacing`, `font-size`, `text-align`, `white-space` | TsText roles only (eyebrow/title/body); no local type rules | M |
| WALL-15 | element | OnTapView.cs:87,599-613 | own `Painter2D` bead (radius `2.6`, line `1.4`, offset `4`, fallbacks `Color.white`/`Color.black`) | **missing in kit: string knot** | S |
| WALL-16 | element | ArStatus.uss:33 | `color: var(--ts-ink-2)` on a TsText caption | the caption role's own ink | S |
| WALL-17 | element | TimeControl.uss:42-52,94-121; TimeControlView.cs:89-91,198 | `Label`s with own `font-size`, `-unity-font-style`, `white-space`, `text-overflow`, `-unity-text-align`; `ts-el--display` class on a raw Label | TsText display/title/caption | M |
| WALL-18 | component | OnTap.uss:41 | domain rule on kit classes `.ts-full-balloon__balloon.ts-ibtn` (padding) | kit FullBalloonView/TsIconButton option for touch room | S |
| WALL-19 | component | OnTap.uss:12 | domain rule on kit `.ts-volume` (`display:flex; --vol`) under `.ts-glass-vol` | TsVolume's own picture option | S |
| WALL-20 | component | ZoomControlView.uss:29-31; ZoomControlView.uxml:12 | `opacity` override on a kit TsChip | TsChip `over-media` look | S |
| WALL-21 | component | ZoomControlView.uxml:6,7,8,12,13 | English tooltips typed into the UXML; class `ts-zoom-control__corner` (`uxml:13`) has no rule (dead) | words from `AppWords`; drop the dead class | S |
| WALL-22 | component | WallPanelView.cs:247 | English tooltip `"Back to its place"` typed in C# | `AppWords.Get(...)` | S |
| WALL-23 | component | ArStatus.uss:9,34-39 | domain rules on kit `.ts-message` and its parts (`flex-wrap`, `padding-right`, `__text` width, `__acts` width/margin, `--compact`) | TsNotice option for a close slot and wrapped actions | M |
| WALL-24 | component | ArStatus.uss:32 | domain rule on kit `.ts-row` (padding) | TsListRow `flush` option | S |
| WALL-25 | component | ArStatus.uss:15-29; ArStatusPanelView.cs:44-49 | local head and a local status disc (`ar-panel__head-badge`, own radius, `--ts-dot-ring` bg), plus a `.ts-mode-dark` look rule (`uss:29`) | TsIconButton with `Status` (`TsIconButton.cs:106`) in a TsPanelBar/TsListRow head | M |
| WALL-26 | component | ArStatusPanelView.cs:90 | trailing `new TsIcon("chev")` | TsChevron Secondary | S |
| WALL-27 | component | TimeControlView.cs:82; TimeControl.uss:13-27 | entry chip is a Unity `Button` with own border, radius, bg, size, bold | TsChip (`suggestion`, over-media) | M |
| WALL-28 | component | TimeControlView.cs:278-283; TimeControl.uss:142-158 | As painted / Done are Unity `Button` + `.ts-time__chip`; quiet state by `opacity:0.45` | TsChip / TsButton, its disabled state | M |
| WALL-29 | component | TimeControlView.cs:179-229; TimeControl.uss:54-133 | own track, fill, dots, thumb, words: a copy of TsProgress + TsSlider (marks, knob). Kit says "the time control's eras, bands, ticks ... are WallTime's" (`TsSlider.cs:9`), but then the parts must be built from kit parts | **missing in kit: stepped time ruler (stops with words)** built on TsSlider/TsProgress | L |
| WALL-30 | surface | OnTapView.cs:93,254-256,439-516; OnTap.uss:9-10 | face = own `Image`, own border + 16px radii, own baked ramp texture and baked corners | **missing in kit: picture card with contrast ramp** (World Space cannot clip, so a baked variant must live in the kit) | L |
| WALL-31 | surface | OnTapView.cs:329-334,526-552; OnTap.uss:36-39 | round portrait: CPU-cut texture + own ring element | **missing in kit: round picture (TsMaskedImage disc)** | M |
| WALL-32 | surface | WallPanel.uss:7-10 | `.ts-wall-panel__page` own `background-color`+`color` copy of a glass panel (used by CardOnWallView.cs:88, WallPanelDemo) | TsPanel glass | S |
| WALL-33 | surface | TimeControl.uss:29-40; TimeControlView.cs:86 | panel with own radius, border, glass bg | TsPanel glass | M |
| WALL-34 | skeleton | TimeControl.uss:16,33 | chip at `bottom:132px`, panel at `bottom:120px`: a guess of the bar's height, not from the bar | place from `WorldLayer` Bar row (as `ZoomControlView.cs:75-90` does) or `--ts-navbar-height` | M |
| WALL-35 | C# | OnTapView.cs:186-195 | a hand-written transition: scale `0.06`, `ExecuteLater(16)`, own transition properties | `UiEffects.Enter` (already used at `OnTapView.cs:205`) with a Unroll role | S |
| WALL-36 | C# | OnTapHost.cs:230,267 | `view.style.opacity = 0f` / `Null` to hide before the entrance | an effect role "enter after delay" in `UiEffects` | S |

C# `style.*` inventory (every assignment checked): layout-only and fine: `OnTapView.cs:140-142,259,278,356,426,578-579,587-590` (translate for parallax, sizes from layout, positions); `WallPanelView.cs:244-281`, `UiDocumentContent.cs:58,66-67`, `ZoomControlView.cs:72,81-89,116`, `AzuWorldView.cs:157-169,235-244`, `ChosenPlaceGuide.cs:84,140-143`, `TimeControlView.cs:88,137-153,197,252-253`, `TimeControlView.cs:130` (visibility). Look values: `OnTapHost.cs:230,267` (WALL-36), `OnTapView.cs:186-195` (WALL-35), `OnTapView.cs:292` background image (WALL-13).

---

## C. Duplicates

1. **Chips**: kit `TsChip` vs the time control's entry chip (`TimeControl.uss:13-27`) and its two action chips (`:142-158`); `ZoomControlView.uxml:12` uses the kit one.
2. **Progress / slider track**: kit `TsProgress` and `TsSlider` vs `.ts-time__track/__fill/__thumb` (`TimeControl.uss:60-133`).
3. **Dots**: kit `TsDots` / `--ts-dot-size` vs `.ts-time__tick` (`TimeControl.uss:79-92`).
4. **Glass panel**: kit `TsPanel glass` vs `.ts-time` (`TimeControl.uss:29-40`), `.ts-wall-panel__page` (`WallPanel.uss:7-10`), OnTap face (`OnTap.uss:9`), ArStatus uses the kit one (`ArStatusPanelView.cs:42`).
5. **Status disc**: `TsIconButton.Status` vs `.ar-panel__head-badge` (`ArStatus.uss:16-29`).
6. **Chevron**: `TsChevron` vs `TsIcon("chev")` (`ArStatusPanelView.cs:90`).
7. **Text**: `TsText` roles vs raw `Label` with local size/weight (`TimeControlView.cs:89,198`), vs C# caps (`OnTapView.cs:295`).
8. **Icon**: `TsIcon` vs the sprite-on-element icon (`OnTapView.cs:290-293`).
9. **Sizes**: theme tokens `--ts-ontap-*`, `--ts-tap-picture`, `--ts-balloon-string` vs `OnTapView` consts (WALL-6); `--ts-touch-target 48` vs `TouchTargetPt 44` (WALL-7); `--ts-tap-slop 10` vs `6f` (WALL-11).
10. **Gold**: `--ts-wall-mark` vs six code copies of `0.949,0.792,0.443` / `#F2CA71` (WALL-12).
11. **Round pictures**: `TsMaskedImage` vs the CPU-cut portrait (`OnTapView.cs:526-552`) and the baked face (`:439-516`).
12. **Pointer slop / drag**: `TimeControlView` ruler pointer code (`:208-227`) vs `TsSlider`'s own slider.

## D. Missing kit parts this scope needs
1. Stepped time ruler: labelled stops, now tick, drag and tap-to-sweep (WALL-29).
2. Picture card face with a contrast ramp, also baked for World Space (WALL-30).
3. Round picture (disc motif for TsMaskedImage, or a TsPortrait) (WALL-31).
4. String knot / bead for the balloon bunch (WALL-15).
5. TsIcon that takes a sprite (category icon) or the category icons in UiIcons (WALL-13).
6. TsNotice slot options: close at the corner, wrapped actions (WALL-23); TsListRow flush option (WALL-24).
7. UiEffects role for a delayed enter and an unroll (WALL-35, WALL-36).
8. A "page" inside a wall panel as a TsPanel kind (WALL-32).

## E. Counts
- Files in scope: 293 runtime files (`.cs` 289, `.uss` 4, `.uxml` 1 - Wall 21577 lines, WallTime 4200 lines). Read in full or in UI parts: 14 UI files + 11 kit files for reference; the other ~280 scanned by grep (see coverage note).
- Findings: 36. By level: token 12, element 5, component 12 (WALL-18 to 29), surface 4 (WALL-30 to 33), skeleton 1 (WALL-34), C# 2 (WALL-35, 36).
- By size: S 20, M 14, L 2 (WALL-29, WALL-30).
- Duplicates: 12 (section C).
- Share of nodes on the kit: 56 visual nodes in A1-A8 (kit 35, local 21). **35 / 56 = 63 % use the kit correctly**. By page: Zoom 4/5, Azu 1/1, Guide 2/2, Wall panel 3/4, AR status 9/13, On tap Premium 6/8, Bunch 10/13, Time control 0/10 (0 %).
- `OnTap.uss` has about 38 literals (the hint said ~36): `1px`, 4 x `16px`, `15px 2px 15px`, `1px`, `2px`, `8px 4px 10px 4px`, `8px x3`, `224px/212px`, `8px 30px 34px 30px`, `82px x2`, 4 x `-1px`, `2.5px`, 4 x `42px`, `4px 6px`, `8px x2`, `1px` letter-spacing (lines 9-42).
- `.ts-style-*` / `.ts-mode-*` look rules in domain sheets: 1 (`ArStatus.uss:29` `.ts-mode-dark`).
- Domain selectors touching kit classes: `OnTap.uss:12,16,35,41`; `ArStatus.uss:9,28,32,34-39`.

## F. Files read
Read in full: `Wall/Runtime/OnTap/World/OnTap.uss`, `OnTapView.cs`; `Wall/Runtime/Panel/World/WallPanel.uss`, `AzuWorldView.cs`, `UiDocumentContent.cs`; `Wall/Runtime/Session/Screen/ArStatus.uss`, `ArStatusPanelView.cs`; `Wall/Runtime/Zoom/Screen/ZoomControlView.uss`, `ZoomControlView.uxml`, `ZoomControlView.cs`; `WallTime/Runtime/Control/Screen/TimeControl.uss`, `TimeControlView.cs`.
Read in the UI parts (greps with context, plus the ranges quoted above): `Wall/Runtime/OnTap/World/OnTapHost.cs` (lines 215-275), `Wall/Runtime/Panel/World/WallPanelView.cs` (lines 30-60, 195-330, 655-693 + grep), `ChosenPlaceGuide.cs` (lines 120-162 + grep), `WorldLayer.cs` (grep + header), `Markers/World/MarkerClusterView.cs` (lines 28-110).
Scanned by grep only (no UI Toolkit, no look code beyond WALL-12): every other `.cs` under `Wall/Runtime` (Data, FlatWall, Lines, Markers, Records, Rules, Selection, Session, Show, Tracking, WallData, WallLife, Zoom/ZoomControlView, Panel/IWallPanelContent, WallPanelFrame) and `WallTime/Runtime` (Control/TimeControlRule, Data, Rules, State, WallTimeRegistrations).
Kit read for reference: `Services/Runtime/Ui/Theme/Generated/Theme.default.uss` (tokens), `TsTimeline.cs`, `TsSlider.cs`, `TsChip.cs`, `TsPanel.cs`, `TsPanelBar.cs`, `TsNotice.cs`, `TsProgress.cs`, `TsDots.cs`, `TsBadge.cs`, `TsStatusDot.cs`, `TsChevron.cs`, `TsText.cs`, `Type.uss`, `TsHalo.cs`, `TsRing.cs`, `TsMaskedImage.cs`, `TsIconButton.cs`.
