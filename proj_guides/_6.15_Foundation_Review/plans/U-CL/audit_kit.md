# U-CL · audit KIT (read-only)
Area: `TileStories/Assets/Framework/Services/Runtime/Ui/**` (Components, Theme, Screens, Path, Packs, Effects, Show, Shared, Cues, Motion, Actions) + the App-tab demo pages `Services/Dev/ComponentGallery/**`. No other `Services/Runtime` folder builds UI (grep for `UnityEngine.UIElements` outside `Ui/`: none). All paths below are under `TileStories/Assets/Framework/Services/` (written `Ui/…` = `Runtime/Ui/…`, `Dev/…` = `Dev/ComponentGallery/…`). Tests/ and Editor/ skipped.

**Coverage, stated honestly.** The scope is 26,061 lines in 174 runtime files + 2,716 lines in the gallery. I read in full or in large part the files marked R in section F (the page/bar/surface/message/list/chip/mini/show/path/packs sheets, the head-bar and sheet C#, the demo-page C#, the gallery sheet). Every other file was scanned by pattern (literals, `style.<look>=`, `new Label`, `font-size`, constants, painters, token use per sheet; marked G) and the matches were read with context. `Theme/Generated/Theme.default.uss` (3,235 lines, generated) was only mapped (token families, selector blocks) and checked for definitions of every `var(--ts-…)` the kit uses (all defined). «OK» below always carries the line that shows it.

Convention: **kit-internal** = a kit component built from a second, local version of something the kit already has. The domain pages are other agents' areas.

---
## A. Pages and skeletons

### A1. The page shell (`PageView`, used by Card takeover + Media item page)
```
PageView.Root                         own VisualElement (PageView.cs:62)                   -> layout only, OK
 ├ head  PageTopBar                    kit, one 48 pt row (PageView.cs:66)                  -> OK, but see KIT-2 (the kit has 2 head bars)
 │   ├ Close/Back/Down/Where           TsIconButton glass s (PageTopBar.cs:51,153), TsChevron (:45)  -> OK
 │   ├ Head column                     own VisualElement .ts-page-bar__head (PageTopBar.cs:56)   -> layout
 │   │   ├ Title                       plain `Label` + Page.uss:30-44 (font-size heading, bold)   -> TsText "heading" (KIT-3)
 │   │   └ Path                        PathLineView, own Labels + Path.uss:15-32 (13 px own size) -> TsText role (KIT-4)
 ├ Page (client area)                  own VisualElement (PageView.cs:63)                   -> layout, OK
 └ PathListView (opened on demand)     own panel .ts-path-list__panel Path.uss:72 (bg panel, radius, padding) -> TsPanel solid (KIT-21)
     ├ Title, Section                  TsText eyebrow (PathListView.cs:53,59)   OK
     ├ Here                            TsListRow, then restyled Path.uss:89-109 (own card: border, radius, bg) -> a TsListRow kind (KIT-22)
     ├ Rows group                      own box Path.uss:112-120 (hairline, radius, surface)   -> TsList / TsPanel solid (KIT-22)
     ├ chevron per row                 `new TsIcon("chev")` (PathListView.cs:192)           -> TsChevron Secondary (Right) like DemoSettings does
     └ Cancel                          TsButton tonal m (PathListView.cs:70)   OK
```
### A2. Sheet page form (`PageView` with `sheetPage`)
```
Root .ts-pageview--sheet
 ├ SheetHead  TsPanelBar(PageTopBar, Opaque, Top)  kit (PageView.cs:72)                    OK (the row form of TsPanelBar)
 ├ HeadRow    own VisualElement .ts-pageview__row  Page.uss:178 (bg --ts-panel, height, padding) -> a TsPanelBar row (Opaque) or TsPanel, not a third head surface (KIT-5)
 ├ Page       own .ts-pageview__page  Page.uss:179-180 (bg --ts-panel, padding)          -> TsPanel solid (KIT-5)
 └ Dock       TsSheet(true)  kit (PageView.cs:75)                                         OK
```
### A3. Kit head and bar composites (the «bars» level)
| Part | What it is built from | Should be |
|---|---|---|
| `PageTopBar` Ui/Components/Page/PageTopBar.cs | own row + TsIconButton + TsChevron + plain Label + PathLineView; Page.uss:6-41 | the single TsTopBar (KIT-2) |
| `TsPanelBar` Top form Ui/Components/Surfaces/TsPanelBar.cs:46-58 | own `_bar` row, `_mid` plain Label (:29), `_large` TsText display, lead/trail TsIconButton (:143) | merged into the same TsTopBar |
| `TsPanelBar` row form (:60) | a wrapper that takes any row (PageTopBar, head rows) | the surface part of the TsTopBar |
| `TsSheet` classic head Surfaces/TsSheet.cs:112-123 | own head row, plain Labels `_title/_line` (:34-35), TsIconButton close | TsTopBar «in-panel form» (KIT-5) |
| `TsPanel.TopRow` Surfaces/TsPanel.cs:87-97, Surfaces.uss:27-33 | own absolute 48 pt row | same in-panel form |
| `TsDialog` Surfaces/TsDialog.cs:16-17 | plain Labels title + body, Surfaces.uss:164-165 | TsText heading/body |
| `TsMini` row 1 Mini.uss:19-39 | own row: close, picture, plain title/sub Labels (TsMini.cs:19-20), controls | TsListRow-like head + TsText roles |
| `SubRowView` head/inner title | TsText eyebrow (SubRowView.cs:199) OK; kinds = TsIconButton re-skinned by Nav.uss:43-99,333-339 (KIT-12) | keep, move the re-skin into TsIconButton kinds |
| `TsItemBar` Page.uss:56-98 | TsNavBar-based bar; own thumbs, plain `Count`/`mark` Labels (TsItemBar.cs:60,150) | TsText chip/caption; thumbs = TsStamp/TsTile picture part |

So the kit holds **five** head/top-row implementations (PageTopBar, TsPanelBar Top, TsSheet head, TsPanel top-row, TsMini row 1) and **four** head surfaces (PageTopBar capsule Page.uss:45-60, TsPanelBar `--glass/--opaque/--gradient` Surfaces.uss:109-127, `.ts-pageview__row`, `.ts-sheet__row`).

### A4. App-tab demo pages (`Dev/ComponentGallery`, `Page` enum in ComponentGalleryHarness.cs:20)
Pages: Kit, Start, Hello, Choose, Consent, Settings, Controls, Lists, Talk, Overlays, Media, Downloads, Guardian, Assent, Camera, CameraOff, Effects, EffectsDense, Nav, Fields, States, Avatar, Recorder, Read, HelloRead, PageBars, PageMarks, MediaControls, Sheet, Globals, Timeline, **DemoGallery, DemoItem, DemoGuide, DemoSettings**. Start/Hello/Choose/Consent/Camera are the real AppShell views (ComponentGalleryPages.cs:936-978), covered by their area agent. The four Demo pages are the kit's own screens; I break them down.

**DemoGallery** (DemoPages.cs:15-43)
```
stage .cg-demo                       own El + cg sheet (DemoPages.cs:226)     -> layout, OK (backdrop only)
 ├ pic .cg-pic                       own, background image (DemoPages.cs:221-222)  -> content, OK
 └ col .cg-demo__col                 own layout column (cg.uss:96)
    ├ TopBar                         PageTopBar, Opt "topbar": capsule | wrapped in TsPanelBar (DemoPages.cs:195-209)  -> OK but the page chooses between two head forms (KIT-2)
    ├ host .cg-demo__dock-host       layout
    │  └ TsSheet(true) dock          kit (DemoPages.cs:22)    OK
    │     ├ FilterRow: `El("cg-md-head", seg, field)`   own head row with own glass+radius (cg.uss:102) -> TsPanelBar row / TsPanel glass (KIT-30)
    │     │   ├ TsSegmented compact, TsField button compact       OK (DemoPages.cs:23-24)
    │     ├ TsPanel glass + SubRowView(Head)                       OK (DemoPages.cs:26-29,171-190)
    │     └ TsMediaFrame                                           OK
    ├ hint: TsDemoRing           kit, OK
    └ NavBar: `El("cg-navbar", TsNavBar)`   TsNavBar, items built with literal word/icon table (DemoPages.cs:162-186)  OK
```
**DemoItem** (DemoPages.cs:45-86): PageTopBar; `TsPanel glass` (class `cg-demo__panel`) holding `TsMediaFrame` + 2 `TsPointMarker`; action row = 4 `TsIconButton glass m` with Label + Cta (:61-63); second `TsPanel glass` with TsText eyebrow/title/body, nested `TsPanel raised` > `TsListRow` + trailing TsIconButton; `TsChevron Down` in the corner; `TsItemBar` (TsNavBar.Look Fill glass). All kit; the only local nodes are `El(cg-demo__grow)` (flex spacer). OK. Wrong: the media-page head in the real page carries a local subtitle (U-PG note; not in the kit).

**DemoGuide** (DemoPages.cs:88-116): PageTopBar; spacer; `TsPanel stage` hero with 3 TsText (eyebrow/display/caption); the real `GuidePanelView` (Guide domain, not kit); TsText eyebrow, `TsChipRow` of `TsChip`; TsNavBar. OK except that the guide panel is a domain view (other agent).

**DemoSettings** (DemoPages.cs:118-134): PageTopBar; `TsPanel glass` > TsText eyebrow, `TsSegmented` («Premium/Playful»), 2 `TsListRow` + `TsSwitch` trailing, nested `TsPanel raised` > `TsSlider` + `TsListRow` with `TsChevron Right Secondary` trailing, a row of `TsButton main` + `TsButton glass`; SubRowView. All kit.

**Settings** (ComponentGalleryPages.cs:981-1000): the **older second Settings demo**: TsText display + eyebrows, **`TsChip` rows used as segmented choices** (Look, Light/dark, Text size), `TsListRow` with trailing **`new TsIcon("chev")`** (not TsChevron), `TsSwitch`. Two settings demos with different controls for the same choices (KIT-33).

**PageBars / Globals** (ComponentGalleryPages.cs:340-384): kit bars shown in forms: `new TsPanelBar("Ribeira Palace")` (Top form with title, :344), `TsPanelBar(Head(),…)` rows, `TsPanelBar("Ribeira Palace","close","settings",true,Glass)` (:349). These are the only callers of the TsPanelBar Top form (verified by grep: no runtime caller outside Dev; Media/Card/PageView use only the row form: MediaItemPage.cs:830, PageView.cs:72).

**Kit page / Controls / Lists / Talk / Overlays / Media / Nav / Fields / States / Avatar / Recorder / Read / Timeline / Sheet / MediaControls / Effects / Downloads**: all sections are `Section(title, …)` = `El("cg-section", TsText eyebrow, …)` (Pages.cs:64-69) and show kit components; the local wrappers are `cg-shot` (picture stage with radius, cg.uss:44), `cg-frame` (bg, border, cg.uss:48), `cg-fx-stage/page/slide`, `cg-read-block`, `cg-read-cap`, `cg-md-head`, `cg-md-panel`, `cg-sheet-shot`, `cg-tl-tile`, `cg-mascot` (surfaces with own bg/border/radius; tokens only, but copies of TsPanel/TsMediaFrame looks: KIT-30). `ComponentGalleryStudy.cs` holds the option sheets: it writes colour literals as `#RRGGBB@alpha` strings into candidate token sets (e.g. :77-85,171-177,319-325) — by design the place where look values are picked; not a defect, but it is the only place in scope with hex literals (see KIT-31).

---
## B. Findings table
Levels: token / element / component / bar / surface / skeleton / dup / C#. Size S ≤ 30 min, M a sheet, L a round.

| id | level | path:line | what is wrong | kit part it should use | size |
|---|---|---|---|---|---|
| KIT-1 | dup/bar | Ui/Components/Page/PageTopBar.cs:23-159 vs Ui/Components/Surfaces/TsPanelBar.cs:46-58 | Two top bars: PageTopBar (close · title+path · where · back/down, 48 pt row) and the TsPanelBar Top form (lead · compact title · trail + large display title). Only Dev uses the Top form (Pages.cs:344,349,353; no runtime caller). | one TsTopBar = PageTopBar + the Top form's title modes; TsPanelBar stays the surface (gradient/opaque/glass/over-media) | L |
| KIT-2 | bar | PageTopBar.cs:153; TsPanelBar.cs:143; Page.uss:45-60 | The same round «glass s» button is built three times (Round in PageTopBar, End in TsPanelBar, TsSheet close at TsSheet.cs:122) and the same head capsule look exists as `.ts-page-bar--capsule` (own border/radius/bg) and as `.ts-panelbar--glass` (Surfaces.uss:114). | TsTopBar slots = TsIconButton, one capsule/glass surface | M |
| KIT-3 | element | Ui/Components/Page/PageTopBar.cs:59; Page.uss:30-44,57 | Title is a plain Label with its own size/weight/ellipsis (`font-size: heading`, bold; capsule `body-open`; weight option `--title-medium` Page.uss:44). | TsText «heading» (add a weight option + ellipsis to TsText) | S |
| KIT-4 | element | Ui/Path/Path.uss:15-32; PathLineView.cs:213,224 | Path text = plain Labels on `--ts-path-size` (13 px, PageTokens.uss:13), a size outside the type scale; own pill `.ts-path__pill` Path.uss:36 (chip look). | TsText role (caption/chip) + a TsBadge/TsChip pill | S |
| KIT-5 | surface/bar | Page.uss:178-180; Surfaces.uss:78-96 (`__head/__title/__line`); Surfaces.uss:27-33 | Third and fourth head: `.ts-pageview__row` own bg `--ts-panel`; TsSheet head own row + Labels; TsPanel top-row own geometry. | TsTopBar in-panel form | M |
| KIT-6 | element | Ui/Components/Surfaces/TsSheet.cs:34-35; Surfaces.uss:95-96 | Sheet title/line plain Labels with local `font-size: heading` bold / `caption` (= TsText heading / caption). | TsText heading + caption | S |
| KIT-7 | element | TsDialog.cs:16-17; Surfaces.uss:164-165 | Dialog title/body plain Labels (= TsText heading / body). | TsText | S |
| KIT-8 | element | TsPanelBar.cs:29; Surfaces.uss:142 | `_mid` plain Label bold body, centred, ellipsis. | TsText label + ellipsis option | S |
| KIT-9 | element (systemic) | 55 plain `Label` text parts in 33 kit files; 98 `font-size`/weight lines in 16 kit sheets outside Type.uss (e.g. Lists.uss:28-35,68-69; Messages.uss:19-20,110,126,213,244,290; Talk.uss:27-28,92-94,153-154,183,201; Mini.uss:40-75; Nav.uss:227-228,287-310; Media.uss:36,70-71,84,87; Controls.uss:87-88,149-150,204-206; Fields.uss:4,49,76; Chips.uss:24,43; Buttons.uss:190; Timeline.uss:90-211) | Only 10 places in the kit create a `TsText` (SubRowView.cs:199; TsEmptyState.cs:25,28; TsTimeline.cs:93,159; TsMark.cs:17; DownloadsView.cs:19-20; PathListView.cs:53,59). Everything else re-declares «body bold», «caption in ink-2», «eyebrow bold», «chip bold» as local classes. About 15 % of the kit's text parts use TsText. | TsText roles on every text part (a part = a TsText child with a role; roles missing: see D) | L |
| KIT-10 | token | Ui/Components/Nav/NavTokens.uss:13-31; Page/PageTokens.uss:6-21; Surfaces/SheetTokens.uss:6-9; Timeline/TimelineTokens.uss:7-18; Media/MediaTokens.uss:6-10 | Five kit token sheets define 69 `--ts-*` values as raw px/numbers outside the Theme asset (e.g. `--ts-itembar-thumb: 44px`, `--ts-point-marker: 28px`, `--ts-timeline-cell: 160px`, `--ts-navbar-label-text: 14px`, `--ts-scrub-band: 32px`). They do not follow density, roundness or text step. | the Theme asset (generated sheet) | M |
| KIT-11 | token | PageTokens.uss:11,13; NavTokens.uss:17; TimelineTokens.uss:17 | Four text sizes outside the type scale: itembar mark 11 px, path 13 px, nav label 14 px, timeline tag 11 px (`--ts-size-*` is the scale; `--ts-size-body-open` is a fifth entry used at Buttons.uss:64, Page.uss:57). | a type-scale step (chip/eyebrow) | S |
| KIT-12 | component | Ui/Components/Nav/Nav.uss:43-56,69-99,333-339 | TsIconButton's disc, icon and label are rewritten by the sub-row in ≥ 20 rules (sizes, bg, icon colour, label size/weight) — a kit class re-skinned by another kit sheet; same in Page.uss:102-108 (TsChevron on `.ts-ibtn__disc`) and Surfaces.uss:117-127 (`.ts-panelbar__slot … .ts-ibtn__disc` over-media fill with `--ts-topbar-over-media`, while Buttons.uss:197 already has `.ts-ibtn--over-media` with `--ts-chrome-glass-hero`). Two over-media fills for one button. | TsIconButton kinds/forms (sub-row kind, close, scroll) and ONE over-media token | M |
| KIT-13 | token | Ui/Components/Buttons/Buttons.uss:324 | `color: var(--ts-pal-glass-stone-950)`: a palette entry of one style used directly by a component (the only `--ts-pal-*` use in the kit). | a role token (`--ts-on-…`) | S |
| KIT-14 | token | Nav.uss:56 | `margin-top: 1px` literal. | `--ts-space-*`/hairline token | S |
| KIT-15 | token | Buttons.uss:71,100,147,201,231,237,262,329; Chips.uss:53; Fields.uss:78; Lists.uss:71; Messages.uss:262; Nav.uss:244 | Press/CTA scales as literals: `scale: 0.95/0.96/0.97/0.98`, `1.06/1.08/1.1/1.22`, `translate: 0 -6%`, `30% -30%`. Seven different press scales for the same gesture. | `--ts-press-scale`, `--ts-cta-scale` tokens (one value per gesture) | S |
| KIT-16 | token | Components.uss:50 (`rotate: -8deg`); Materials.uss:51,74-76 (`rotate:-2deg`, `scale:1.4 1`, `rotate:-28deg`, `translate:-13.3% -33.3%`); Surfaces.uss:193 (`rotate:-3deg; translate:-3%`); Type.uss:72-73 (`±4deg`), :55-67 (percent geometry), :90 (`360deg`); Show.uss:10-12,62 (`15%/46%`) | Playful tilts and tape geometry as literals in sheets. | `--ts-tilt-*` tokens (`--ts-tilt-badge` exists, Lists.uss:127) | S |
| KIT-17 | token (C#) | Components/Buttons/TsAvatarButton.cs:20-21; Show/DemoHandRule.cs:18-31; Show/ShowFrameRule.cs:11-52; Balloon/FullBalloonRule.cs:14-18; Edge/EdgeIndicatorView.cs:22-34; Surfaces/TsHalo.cs:20-21,222-225; Effects/Comet/TsComet.cs:16-18; Nav/ScrollPaper.cs:13,84,108; Talk/TsVoiceRecorder.cs:229-232; Surfaces/Light/TsLight.cs:206 | 163 numeric constants, of which ~70 are look values: sizes (`TapeH 17`, `CloseDrawn 32`, `SmallH 64`, `RingSize 40`, `StarSize 12`, `BarWidth 4`), alphas (`TrackAlpha .14`, `RippleNearA .22`, `GlowAlpha .3`, `SparkEdgeAlpha .55`, `MaxOpacity .72`), stroke widths (`TailStroke 1.4`, `BandStroke 1.6`, painter `lineWidth` 0.8/1/3.6/4.6/7). None readable from the theme. | theme tokens read via ThemeController (as TsChevron.cs:26-28 already does) | L |
| KIT-18 | token (C#) | Show/DemoHandRule.cs:20-31; Show/ShowFrameRule.cs:20,52; Nav/NavBarShapeRule.cs:21; Surfaces/Light/LiveStateRule.cs:55-64; Avatar TsAvatarButton.cs:21 (`ThinkTurnS 1.4`); TsChevron breath is a token (PageTokens.uss:29) | Durations/easings as constants (`GlideS .62`, `ZoomS .6`, `HoldS 3`, `SlideSeconds .5`, `RestPeriodS 9`, `LightsCycleS 24`) instead of `--ts-duration-*`/`--ts-ease-*` (78 + 20 exist). | duration/ease tokens | M |
| KIT-19 | C# | Surfaces/Light/TsLight.cs:313 | `e.style.backgroundColor = Color.white` (mask layer; allow-listed «allowance 2»). | a theme token or a shader constant | S |
| KIT-20 | C# look | Page/TsChevron.cs:92; Messages/TsBadge.cs:53; Buttons/ButtonStates.cs:49,52; Nav/TsNavBar.cs:106,369,376,389,395-396; Nav/TsPointer.cs:75; Balloon/FullBalloonView.cs:191 | `style.backgroundColor/color =` driven from C# with colours read from the theme. Token-read, not literal; but a second path to a look (should be a modifier class + custom property). TsNavBar.cs:394 also holds literal washes `0.2f/0.12f`; TsNavBar.cs:369 `white`. | USS modifier + `var(--ts-…)`; wash alpha token | M |
| KIT-21 | surface | Ui/Path/Path.uss:72-81 | `.ts-path-list__panel` own bg `--ts-panel`, radius, padding (a TsPanel solid with open top). | TsPanel solid (open-top option) | S |
| KIT-22 | surface/component | Path.uss:89-109,112-120 | `.ts-path-list__here` / `__rows`: own card/group look (border, radius, bg) and a restyle of kit class `.ts-row--chosen` (Path.uss:89). | TsList + TsListRow `chosen` kind | S |
| KIT-23 | surface | Ui/Packs/Packs.uss:20 | `.ts-downloads-plate` own surface (bg surface, radius, padding) — a copy of TsPanel solid; also overrides kit classes `.ts-type--heading` (Packs.uss:15) and `.ts-btn` min-height (:17). | TsPanel solid; TsButton size | S |
| KIT-24 | dup/surface | Talk.uss:8-22 `.ts-choice__opt`; Lists.uss:39-52 `.ts-tile`; Mini.uss:56-66 `.ts-mini__pop`; Surfaces.uss:151-163 `.ts-dialog`; Page.uss:72-84 `.ts-itembar__thumb` | Five «card on a surface» looks, each with own border + radius (m or l) + bg `--ts-surface`/`--ts-glass-*` + a Playful frame block. | TsPanel/TsMaterial kinds (one «card» kind), tile and choice = a panel + row | M |
| KIT-25 | dup | Surfaces/TsMaterial.cs:12 `glass, balloon, solid-lip, solid-lip-s, frame` vs TsPanel.cs:16 `glass, solid, ink, raised, stage` vs TsBubble.cs:20 `solid, glass` vs TsTile `--glass` vs TsMini (`TsPanel("glass")`) | Three surface kind systems with different names for the same looks (glass vs mat-glass vs bubble glass vs tile glass; solid vs solid-lip vs bubble solid). Materials.uss:11-49 re-declares the same bg/radius/border as Surfaces.uss:10-24. | one surface kind set (TsPanel), TsMaterial = wear for non-panels | M |
| KIT-26 | dup | Messages.uss:161-224 TsProgress (bar 4-px `--ts-progress-height`, thin `--ts-segment-height`, segments, ring); Media.uss:78-81 TsSegmentBar track/seg/fill; Nav.uss:296-297 `ts-subrow__track-line`; Surfaces.uss:213 `ts-sheet__edge`; Messages.uss:99-108 TsDots; Controls.uss:155-168 slider fill; Lists TsListRow uses TsProgress thin (TsListRow.cs:113 — OK, fixed) | Six progress/segment lines, two height tokens (`--ts-progress-height`, `--ts-segment-height`) and three track colours (`--ts-progress-track`, `--ts-hair`, surface-2). Media.uss:79-80 mixes both heights in one bar. | TsProgress (bar, thin, segments) for all; TsSegmentBar and TsDots as TsProgress forms | M |
| KIT-27 | dup | Messages.uss:135-140 `.ts-badge--tag.ts-badge--glass`; Messages.uss:227-250 `.ts-recon`; Components.uss:38-49 `.ts-celebrate__chip`; Show.uss:8-22 `.ts-demo-hand__label`; Path.uss:36 `.ts-path__pill`; Messages.uss:276 `.ts-countdown` | Six small pills (glass tag, dark glass tag, gold chip, dark label, grey pill, countdown) each with own padding/radius/bg/font. | TsBadge forms (tag, glass, soon, soft) with one pill geometry | M |
| KIT-28 | dup | Chips.uss:27-41 `.ts-chip__dot`; Buttons.uss:204-231 `TsStatusDot`; Messages.uss:22 `.ts-message__status`; Messages.uss:99 `.ts-dots__dot`; Messages.uss:133 `.ts-badge--dot`; Timeline.uss `--ts-timeline-dot`; Buttons.uss:322 wall-mark dot | Seven dots with their own size tokens (`--ts-dot-size`, `--ts-status-dot`, `--ts-timeline-dot`, `--ts-point-marker-badge`). | TsStatusDot kinds (family, wall, status, count) | M |
| KIT-29 | dup | Lists.uss:15-24 `.ts-row__pic`; Lists.uss:55-65 `.ts-tile__pic`; Lists.uss:88 `.ts-stamp`; Page.uss:72-95 `.ts-itembar__thumb`; Mini.uss:23-31 `.ts-mini__pic` + `.ts-mini__pop-pic`; Media.uss `.ts-plink`; Talk `.ts-bubble__picture` | Seven picture-thumb boxes (radius m or s, bg surface-2, scale-and-crop) each re-declared. | TsStamp/TsMediaFrame as the one thumb | M |
| KIT-30 | surface (demo) | Dev/ComponentGallery.uss:102-105 `cg-md-head`/`cg-md-panel`; :44 `cg-shot`; :48 `cg-frame`; :89-91 `cg-read-block/-cap`; :67-70 `cg-fx-stage/page`; :31 `cg-mascot`; :122 `cg-tl-tile`; :112 `cg-sheet-shot` | Demo pages paint their own glass head, panel, plate, frame, stage (bg + border + radius, all tokens) instead of kit panel kinds. `cg-md-head` is a copy of the dock row/head the kit already has (TsSheet FilterRow, DemoPages.cs:23-27 puts it inside the kit dock). | TsPanel glass/solid, TsPanelBar row, TsMediaFrame | M |
| KIT-31 | token (demo) | Dev/ComponentGallery.uss:67,100-101,125; Pages.cs:233-243; Dev/ComponentGalleryStudy.cs:77-325 | Layout tokens used for another purpose as heights (`--ts-pill-min-width` as a stage height cg.uss:67; `--ts-drawer-max-width` as a stage height :48-50,92,126; `--ts-media-height`); hex-literal option sets in the Study file (by design: the option sheet, ~120 literals). | `--ts-stage-height` tokens; Study = allowed | S |
| KIT-32 | skeleton | Ui/Components/Page/PageTopBar.cs:21-27; Page/TsChevron.cs:20-24 | Look options held as static C# state (`PageTopBar.AppTitleWeight`, `TsChevron.AppLook`, `TsChevron.UseLook`) instead of theme options; they reset by hand in `ResetStaticState`. | theme option → root class | S |
| KIT-33 | dup (demo) | Dev/ComponentGallery/ComponentGalleryPages.cs:981-1000 vs ComponentGalleryDemoPages.cs:118-134 | Two Settings demos: one uses TsChip rows as segmented choices and `TsIcon("chev")` as trailing; the other TsSegmented + TsChevron Secondary. The chip row fakes TsSegmented. | TsSegmented (and TsChevron) in both | S |
| KIT-34 | reference (OK) | Ui/Components/Page/TsEmptyState.cs:25,28; Page.uss:164-170 | The kit empty state is clean: TsText title/body and an illustration slot. Domains that paint their own «coming soon» are other areas. | – | – |
| KIT-35 | component | Show/TsShowFrame.cs:42-43; Show.uss:48-58 | The soft ✕ is a local disc (`ts-show-frame__close-disc`, size/radius set in C# from `ShowFrameRule.CloseDrawn 32`) = a TsIconButton glass s. | TsIconButton plain/over-media | S |
| KIT-36 | element | Ui/Components/Icons/TsIcon.cs + UiIcons.cs (118 keys) vs TsChevron | Chevron has two homes: icons `chev/back/down/up` AND the TsChevron part; the kit's own users pick the raw icon (PathListView.cs:192; Gallery Settings Pages.cs:995-998) beside TsChevron Secondary (DemoPages.cs:129). | TsChevron everywhere an arrow is a control | S |
| KIT-37 | dup | Surfaces.uss:65 `.ts-sheet__dim` (scrim), :150 `.ts-dialog__scrim` (scrim), :147 `.ts-veil` (`--ts-veil-glass`), Path.uss `__veil`, Show `ts-demo-hand__veil` | Four dimmers: two on `--ts-scrim`, one on `--ts-veil-glass`, one local. | TsVeil with two forms (scrim, glass) | S |
| KIT-38 | component | Ui/Components/Surfaces/TsPanelBar.cs:110-114,131-138 | Gradient/fade painted in C# with token names read as strings (`--ts-glass-sheet`, `--ts-topbar-*`) and a `FadePainter` from LookKit; a third gradient painter beside the nav bar's and ScrollPaper's. | one fade part | M |
| KIT-39 | reference (allowed) | Buttons.uss:324 (58 %), Mini.uss:82 (56 %), Talk.uss:24,112 (48 %, 60 %), Show.uss:10-12 | Percent-of-parent sizes: layout, kept. Recorded so nobody re-flags them. | – | – |
| KIT-40 | skeleton | Ui/Screens/PageView.cs:62-79 | The sheet page and the item page are two code paths in one class (`sheetPage` flag, `Bar` is built differently, `HeadRow`/`Dock` null on the item page). | two forms of one page shell | M |

Ok-lines (what the kit does right, with evidence): TsListRow uses TsProgress thin for the playing row (TsListRow.cs:113); TsEmptyState uses TsText (TsEmptyState.cs:25,28); SubRowView head = TsText eyebrow (SubRowView.cs:199); every kit USS value outside the five token sheets is `var(--ts-…)` (checked by a pattern scan of all 21 component sheets: the only non-token numbers are 0/1/50 %/100 %, press scales KIT-15, tilts KIT-16, and the lines above); every `var(--ts-…)` used by the kit and the gallery sheet is defined (839 defined vs 0 undefined). No `#hex` or `rgb(` in any kit/gallery USS outside `Theme.default.uss`. Only one `Color.white` in kit C# (KIT-19) plus colour maths in HandShapeRule.cs:91,348 and VolumeRule.cs:67-200 (parsing/lerp, not looks).

---
## C. Duplicates (every version)
1. **Top/head bar:** PageTopBar (Page.uss:6-60); TsPanelBar Top form (Surfaces.uss:130-144); TsSheet classic head (Surfaces.uss:78-96); TsPanel top-row (Surfaces.uss:27-33); `.ts-pageview__row` (Page.uss:178); TsMini row 1 (Mini.uss:19-39); gallery `cg-md-head` (cg.uss:102). → KIT-1, 2, 5, 30.
2. **Text roles:** TsText (11 roles) vs the local classes: row words/line, tile name/line, choice words/sub, sheet title/line, dialog title/body, message words/sub, badge words, recon, countdown, progress count, dots count, mini title/sub/caption/pop, pointer name/far, subrow key/stop/inner, field label/msg/words, slider label/value/end, seg words/count, chip words/value, bubble who/text, vrec title/hint/time/pill, media caption/plink/segbar names, itembar count/mark, page title, path part/step, panelbar mid, celebrate chip/stamp, demo-hand label, timeline texts. Role map: «body bold» = `label`; «caption ink-2» = `caption`; «eyebrow bold ink-2» = `eyebrow`; «chip bold» = `chip` + weight. → KIT-9.
3. **Progress:** TsProgress bar/thin/segments/ring; TsSegmentBar; sub-row `track-line`; sheet `edge`; TsDots; slider tracker (see KIT-26).
4. **Pills / tags:** TsBadge forms, TsRecon, celebrate chip, demo-hand label, path pill, countdown, TsChip, TsPictureLink tag (KIT-27).
5. **Dots:** chip dot, status dot, message status, dots dot, badge dot, timeline dot, wall-mark dot, point-marker badge (KIT-28).
6. **Surfaces:** TsPanel kinds, TsMaterial kinds, TsBubble surfaces, tile glass, choice option, mini pop, dialog, path-list cards, downloads plate (KIT-24, 25, 21-23).
7. **Picture thumbs:** row pic, tile pic, stamp, itembar thumb, mini pic/pop-pic, picture link, bubble picture (KIT-29).
8. **Dimmers:** sheet dim, dialog scrim, TsVeil, path veil, demo-hand veil (KIT-37).
9. **Close/round button:** TsIconButton glass s in PageTopBar, TsPanelBar, TsSheet, TsMini, TsField clear; local disc in TsShowFrame (KIT-35).
10. **Chevron:** TsChevron vs `TsIcon("chev")` as a control (KIT-36).
11. **Over-media button fill:** `.ts-ibtn--over-media` (Buttons.uss:197, `--ts-chrome-glass-hero`) vs `.ts-panelbar__slot.ts-ibtn--over-media` (Surfaces.uss:117, `--ts-topbar-over-media`) vs path capsule `--ts-topbar-over-media` (Path.uss:55) vs `.ts-chip--over-media` / `.ts-btn--over-media` (hero) (KIT-12).
12. **Settings demo ×2** (KIT-33).

---
## D. Missing kit parts (add to kit first)
1. **TsTopBar** (one head: leading button · title [+ optional path or subtitle] · trailing buttons; forms: page row, capsule, in-panel/sheet head, compact; surface via TsPanelBar). Replaces PageTopBar, TsPanelBar Top form, TsSheet/TsPanel head rows. Also fixes the page-specific local subtitle/strip (Media/Guide/Onboarding/Explore heads).
2. **TsText weight/ellipsis options** (weight bold/medium; `nowrap-ellipsis`; `on-glass/on-scrim` ink) so titles, mid, path, names can be TsText; role «count/value» (bold caption) and «mini title» are today local.
3. **A `caption` / `tag` part over media** (the one glass pill: TsBadge tag/glass) with a slot for words + icon — consolidates KIT-27 (also the Media/Guide caption duplicate noted in U-CH M11).
4. **TsStatusDot kinds** `wall`, `family`, `count` (U-CH M3) so chips, messages, dots, badges use one dot.
5. **TsProgress forms** `segments with caption names + knob` (TsSegmentBar) and `dots` (TsDots) under one class.
6. **TsPanel kind «card»** (bordered surface radius l) for tile/choice/mini pop/path-list cards, and a `open-top` option for the path list.
7. **TsIconButton forms** `sub-row kind`, `sub-row close`, `scroll kind`, `chevron-secondary` (so Nav.uss and Page.uss stop overriding its parts).
8. **Theme-asset entries** for the 69 kit-token values and for ~70 look constants (sizes, alphas, durations) now in C# (KIT-10, 17, 18).
9. **TsVeil forms** `scrim` and `glass` (KIT-37).
10. **A demo-stage kit part** for the gallery (picture stage, framed stage, effect stage) so demo pages stop painting surfaces (KIT-30).

---
## E. Counts
- Files in scope: **174** runtime `.cs/.uss` in `Services/Runtime/Ui` (no `.uxml` exists) + **10** gallery files = **184**. Read in full or large part (R): **33**; read in parts (R-p): **4**; pattern-scanned with matches read (G): **146**; `Theme/Generated/Theme.default.uss` mapped only (M): **1**. So the brief's «read every file in full» was **not** met for 147 files: 26 k lines did not fit one pass. The pattern scans cover every look-bearing construct (literals, `style.*=`, `Label`, `font-size`, constants, painters, token use per sheet), but a defect that is none of those could be missed.
- Findings: **40** rows, **38 defects** (KIT-34 and KIT-39 are reference rows). By primary level: bar 3 (1, 2, 5) · element 7 (3, 4, 6, 7, 8, 9, 36) · token 7 (10, 11, 13, 14, 15, 16, 31) · C# 4 (17, 18, 19, 20) · component 3 (12, 35, 38) · surface 4 (21, 22, 23, 30) · dup 8 (24, 25, 26, 27, 28, 29, 33, 37) · skeleton 2 (32, 40) · reference 2 (34, 39). Sizes: S 20 · M 15 · L 3.
- Text parts: 55 plain `Label` parts vs 10 `TsText` uses in the kit = **about 15 %** of the kit's text parts use a TsText role.
- Share of nodes that use the kit correctly: the four Demo pages (counted by hand from their builders in ComponentGalleryDemoPages.cs: Gallery 16 nodes, Item 22, Guide 17, Settings 20 = **75**) have **1** node with a local look (`cg-md-head`, cg.uss:102) = **99 %** kit or layout-only. The older Settings demo (ComponentGalleryPages.cs:981-1000, about 13 nodes) fakes TsSegmented with 3 chip rows = about 77 %. The kit's internals are not scored as a share: see KIT-9 (text, 15 %) and the duplicate list in C.
- Tokens: 603 distinct `--ts-*` in the generated theme; 839 `--ts-*` defined across all sheets; 69 of them sit in five kit token sheets as raw px/numbers (KIT-10); 0 uses of an undefined token in the kit and gallery sheets.

---
## G. Kit catalogue (component | kinds / options | tokens | file)
Paths relative to `Ui/Components/`. «tokens» lists the families the sheet reads; the full list per sheet is `grep -o "var(--ts-[a-z0-9-]*"`.

| Component | Kinds / options | Tokens (main) | File |
|---|---|---|---|
| TsText | roles: display-xl, display, title, heading, body, label, chip, caption, eyebrow, stat, ornament; Caps; display fit | `--ts-size-*`, `--ts-display-size`, `--ts-ink`, `--ts-ink-2`, `--ts-accent-text`, `--ts-open-eyebrow-tracking`, `--ts-type-caps` | Type/TsText.cs, Type/Type.uss |
| TsMark / TsSkeleton / TsSpinner / TsTiles | mark role; skeleton rows 2; spinner; 5-tile pattern, tilt by style | `--ts-surface-2`, `--ts-duration-slower`, `--ts-ease`, `--ts-accent`, `--ts-role-guide` | Type/TsMark.cs, TsSkeleton.cs, TsSpinner.cs, TsTiles.cs, Type.uss |
| TsReadAlong | highlight Comet/other modes, trail 2-14 | `--ts-accent`, `--ts-ink` | Type/TsReadAlong.cs, ReadAlongBandRule.cs |
| TsIcon / TsAnimatedIcon | key (118 icons in UiIcons), Filled | `--ts-icon-size`, `--ts-icon-stroke`, `--ts-icon-stroke-scale`, `--icon-stroke` | Icons/TsIcon.cs, UiIcons.cs, IconPathRule.cs |
| TsButton | kinds main, tonal, glass, outline, outline-bold, text, soft, positive, cta; sizes s/m/l; roles story, guide, save, media, play, saved; Form strong/checked; Full; OverMedia; Icon | `--ts-accent*`, `--ts-tonal`, `--ts-button-*`, `--ts-role-*`, `--ts-outline*`, `--ts-lip-*`, `--ts-shadow-hard`, `--ts-press-opacity`, `--ts-duration*` | Buttons/TsButton.cs, Buttons.uss |
| TsIconButton | kinds glass, solid, main, plain; sizes s/m/l; contexts chrome/field; Label; Cta; OverMedia; checked | `--ts-icon-button-m/l/main`, `--ts-button-glass*`, `--ts-chrome-glass-hero`, `--ts-chrome-line-hero`, `--ts-glass-over-*` | Buttons/TsIconButton.cs, Buttons.uss |
| TsStatusDot | statuses ok, look, limited, gone, error, off, chosen | `--ts-status-dot`, `--ts-dot-*`, `--ts-wall-mark` | Buttons/TsStatusDot.cs |
| TsAvatarButton | states (AvatarState), sizes, badge, progress, voice level | `--ts-accent`, `--ts-tonal`, `--ts-dot-ring`, constants in AvatarBadgeRule (KIT-17) | Buttons/TsAvatarButton.cs, AvatarBadgeRule.cs |
| TsChip / TsChipRow | kinds filter, suggestion; On; Dot family; Value; OverMedia; row scroll/wrap/fade | `--ts-chip-*`, `--ts-result-fill`, `--ts-family-*`, `--ts-field-raised`, `--ts-chrome-glass-hero` | Chips/TsChip.cs, TsChipRow.cs, Chips.uss |
| TsField | kinds text, search, button; sizes regular/compact; forms plain/outlined; contexts content/chrome; materials glass/solid; states focus, error, disabled, loading; lift raised; label, message, voice/send tools | `--ts-field-raised`, `--ts-glass-bar`, `--ts-danger`, `--ts-focus-width`, `--ts-control-edge`, `--ts-size-body` | Fields/TsField.cs, Fields.uss |
| TsSwitch / TsSlider / TsSegmented | switch on/off; slider value, pin, ends; segmented selection thumb/fill/auto, sizes regular/compact, counts | `--ts-switch-*`, `--ts-slider-thumb`, `--ts-progress-height`, `--ts-chosen-*`, `--ts-control-edge`, `--ts-track-*`, `--ts-knob-*` | Controls/*.cs, Controls.uss |
| TsListRow / TsList | row: words, line, about, icon, picture, trailing, chosen, progress; list dividers full/none | `--ts-row-height(-2)`, `--ts-thumb-size`, `--ts-hair`, `--ts-press-shade`, `--ts-chosen-border` | Lists/TsListRow.cs, TsList.cs, Lists.uss |
| TsTile / TsStamp | tile glass; stamp sizes s/m/l, collected, seal | `--ts-surface`, `--ts-glass-bar`, `--ts-tilt-badge`, `--ts-outline-width` | Lists/TsTile.cs, TsStamp.cs |
| TsBadge | forms accent, soft, correct, dot, tag, soon; glass, icon | `--ts-result-fill`, `--ts-correct*`, `--ts-notify`, `--ts-tag`, `--ts-wall-mark`, `--ts-gold-ink` | Messages/TsBadge.cs, Messages.uss |
| TsNotice | kinds system, toast; statuses info/warn/ok; looks disc/edge/tile; compact/wide/stack | `--ts-system-*`, `--ts-glass-panel`, `--ts-app-glass-edge`, `--ts-pill-radius` | Messages/TsNotice.cs |
| TsProgress | shapes bar, segments, ring; Thin; count | `--ts-progress-height`, `--ts-segment-height`, `--ts-progress-track`, `--ts-accent`, `--ts-hair` | Messages/TsProgress.cs |
| TsDots / TsRecon / TsCountdownPill | dots now/count; recon forms full/icon/compact, kind imagined; countdown running/still | `--ts-dot-size`, `--ts-glass-bar`, `--ts-sheet-open`, `--ts-control-edge` | Messages/*.cs |
| TsPanel | kinds glass, solid, ink, raised, stage; Nested; Cta (halo); Live; TopRow | `--ts-panel`, `--ts-glass-panel`, `--ts-glass-stage`, `--ts-chrome-glass-hero`, `--ts-sheet-open`, `--ts-radius-l`, `--ts-lip-l`, `--ts-hair` | Surfaces/TsPanel.cs, Surfaces.uss |
| TsPanelBar | surfaces gradient, opaque, glass, over-media, page, auto; sides top/bottom; Top form (lead, trail, compact); row form | `--ts-top-fade`, `--ts-topbar-*`, `--ts-chrome-band`, `--ts-glass-sheet`, `--ts-panel` | Surfaces/TsPanelBar.cs, TopBarRule.cs |
| PageTopBar | title weight bold/medium; OverMedia; capsule; SetLook/SetEnd/SetDiscs; path line | `--ts-touch-target`, `--ts-size-heading`, `--ts-glass-bar`, `--ts-radius-xl`, `--ts-app-glass-edge` | Page/PageTopBar.cs, Page.uss, Path/PathLineView.cs |
| TsSheet | stops peek/half/full; dock (free height, FilterRow/PageControls, edge progress); grabber-off, head-off, stacked | `--ts-glass-sheet`, `--ts-glass-stack`, `--ts-dock-*`, `--ts-grabber-*`, `--ts-scrim`, `--ts-duration-slow` | Surfaces/TsSheet.cs, SheetMotion.cs, SheetDrag.cs, SheetStopRule.cs, SheetTokens.uss |
| TsDialog / TsVeil / TsMaterial | dialog stacked; veil; material kinds glass, balloon, solid-lip, solid-lip-s, frame | `--ts-glass-panel`, `--ts-scrim`, `--ts-veil-glass`, `--ts-mat-*` | Surfaces/TsDialog.cs, TsVeil.cs, TsMaterial.cs, Materials.uss |
| TsHalo / TsRoughFrame / TsVolume / TsHills / TsLight / TsRing | halo shapes disc/pill/box/balloon; rough frame sides; volume well/glass/solid/raised/track; hills; light layers (live/comet); focus ring | `--ts-glow-*`, `--ts-wobble-*`, `--ts-lip-*`, `--ts-outline*`, `--hand-*` | Surfaces/*.cs, Light/TsLight.cs, TsRing.cs |
| TsNavBar | shapes floating/full-width; fills solid/glass/clear; indicators raised/pill/underline/none; hi look raised/lit; highlight one/none | `--ts-navbar-*`, `--ts-role-*`, `--ts-family-*` | Nav/TsNavBar.cs, NavBarShapeRule.cs, NavBarLookRule.cs, Nav.uss, NavTokens.uss |
| SubRowView (+ ScrollPaper, SubRowArc) | layout row/scroll; lines both/long; well raised/sunk/glow; period raised/glow_underline/outline; edge rule/arc/arc-relief; keys header/tabs; Head; Alone | `--ts-subrow-*`, `--ts-scroll-*`, `--ts-progress-track`, `--ts-chosen-*` | Nav/SubRowView.cs, ScrollPaper.cs, SubRowArc.cs, Nav.uss |
| TsPointer | looks chip, dot, arrow (5 kinds) | `--ts-glass-bar`, `--ts-accent`, `--ts-family-*` | Nav/TsPointer.cs, Nav.uss |
| TsChevron | forms primary, secondary, alert; directions up/down/left/right; looks plain/bold/bold-light | `--ts-chevron-*` | Page/TsChevron.cs, PageTokens.uss |
| TsItemBar / TsPointMarker / TsEmptyState | item bar thumbs + count; point marker plain/link/chosen/path; empty state illustration, pill, title, line, actions | `--ts-itembar-*`, `--ts-point-marker-*`, `--ts-accent`, `--ts-on-accent` | Page/*.cs, Page.uss, PageTokens.uss |
| TsMediaFrame / TsMaskedImage / TsPictureLink / TsSegmentBar | shapes rounded/arch; controls none/play/expand; motifs soft/arch/scallop/cartouche; link; scrub bar | `--ts-media-height`, `--ts-arch-rise`, `--ts-scrim-hero`, `--ts-picture-dim`, `--ts-segbar-*`, `--ts-scrub-*` | Media/*.cs, Media.uss, MediaTokens.uss |
| TsBubble / TsChoice / TsVoiceRecorder / TsVoiceWave | bubble tails none/down/up/left/right, surfaces solid/glass, who, mine, note, secret, floating; choice list/grid; recorder modes; wave | `--ts-bubble-*`, `--ts-choice-*`, `--ts-result-fill`, `--ts-role-story` | Talk/*.cs, Talk.uss |
| TsTimeline | looks lanes/events; directions vertical/horizontal | `--ts-timeline-*` (literal px, KIT-10) | Timeline/TsTimeline.cs, Timeline.uss, TimelineTokens.uss |
| TsMini | TsPanel glass; pop-media; face; close/end | `--ts-glass-panel`, `--ts-chrome-disc`, `--ts-tap-picture` | Mini/TsMini.cs, Mini.uss |
| TsShowFrame / TsDemoHand / TsDemoRing | corners, close, bar; hand path, pill, veil; ring | `--ts-frame-close`, `--ts-chrome-glass-hero`, `--ts-on-scrim` (+ rule constants KIT-17) | Show/*.cs, Show.uss |
| FullBalloonView / EdgeIndicatorView / TsComet / CelebrateEffect | balloon with tape; edge indicator small/large; comet; celebration looks | `--ts-fullballoon-*`, `--ts-edge-*`, `--ts-mat-balloon` | Balloon/*, Edge/*, Effects/* |
| PathLineView / PathListView / DownloadsView | path line capsule; list «Your path history»; downloads area | `--ts-path-*`, `--ts-panel`, `--ts-press-shade` | Ui/Path/*, Ui/Packs/* |
| Theme | ThemeAsset, ThemeController, ThemeResolver, rules (Glass, Glow, BrightLight, ScreenFormat) | generated `--ts-*` (603) | Ui/Theme/** |

---
## F. Files read
R = read in full or in large part (cat/sed of the file); G = pattern-scanned (literals, `style.*=`, `new Label`, `font-size`, constants, painter calls, token sets) with matches read.
Paths are under `TileStories/Assets/Framework/Services/`.

### R (33): read in full or in large part, under Runtime/Ui/
- Runtime/Ui/Components/Page/PageTopBar.cs
- Runtime/Ui/Components/Page/Page.uss
- Runtime/Ui/Components/Page/PageTokens.uss
- Runtime/Ui/Components/Surfaces/TsPanelBar.cs
- Runtime/Ui/Components/Surfaces/Surfaces.uss
- Runtime/Ui/Components/Surfaces/Materials.uss
- Runtime/Ui/Components/Surfaces/SheetTokens.uss
- Runtime/Ui/Components/Messages/Messages.uss
- Runtime/Ui/Components/Lists/Lists.uss
- Runtime/Ui/Components/Chips/Chips.uss
- Runtime/Ui/Components/Mini/Mini.uss
- Runtime/Ui/Components/Show/Show.uss
- Runtime/Ui/Components/Components.uss
- Runtime/Ui/Components/Edge/Edge.uss
- Runtime/Ui/Components/Nav/NavTokens.uss
- Runtime/Ui/Components/Timeline/TimelineTokens.uss
- Runtime/Ui/Components/Surfaces/TsSheet.cs
- Runtime/Ui/Components/Surfaces/TsDialog.cs
- Runtime/Ui/Components/Surfaces/TsPanel.cs
- Runtime/Ui/Components/TsParts.cs
- Runtime/Ui/Components/Type/TsText.cs
- Runtime/Ui/Components/Icons/TsIcon.cs
- Runtime/Ui/Components/Icons/UiIcons.cs
- Runtime/Ui/Components/Page/TsChevron.cs
- Runtime/Ui/Components/Talk/Talk.uss
- Runtime/Ui/Path/Path.uss
- Runtime/Ui/Packs/Packs.uss
- Runtime/Ui/Packs/DownloadsView.cs
- Runtime/Ui/Screens/PageView.cs
- Runtime/Ui/Screens/FootControlSlot.cs
- Runtime/Ui/Shared/ScreenFrame.cs
- Dev/ComponentGallery/ComponentGallery.uss
- Dev/ComponentGallery/ComponentGalleryDemoPages.cs

### R-p (4): read in parts (line ranges), Dev/ComponentGallery/
- ComponentGalleryPages.cs (56-76, 340-385, 416-432, 936-1001; all lines grep-scanned)
- ComponentGalleryHarness.cs (Page enum, Looks)
- ComponentGalleryEffects.cs (57-80)
- ComponentGalleryMediaControls.cs (36-52)

### M (1): mapped only (token families, selector blocks, definitions)
- Runtime/Ui/Theme/Generated/Theme.default.uss

### G (146): pattern-scanned, matches read with context
- Dev/ComponentGallery/ComponentGallerySheet.cs
- Dev/ComponentGallery/ComponentGalleryStudy.cs
- Dev/ComponentGallery/ComponentGalleryTimeline.cs
- Dev/ComponentGallery/FrameStripCapture.cs
- Runtime/Ui/Actions/ActionRecords.cs
- Runtime/Ui/Actions/ActionRegistry.cs
- Runtime/Ui/Actions/ItemListRule.cs
- Runtime/Ui/AssemblyInfo.cs
- Runtime/Ui/Components/Balloon/Balloon.uss
- Runtime/Ui/Components/Balloon/FullBalloonRule.cs
- Runtime/Ui/Components/Balloon/FullBalloonView.cs
- Runtime/Ui/Components/Buttons/AvatarBadgeRule.cs
- Runtime/Ui/Components/Buttons/AvatarSlots.cs
- Runtime/Ui/Components/Buttons/ButtonStateRule.cs
- Runtime/Ui/Components/Buttons/ButtonStates.cs
- Runtime/Ui/Components/Buttons/Buttons.uss
- Runtime/Ui/Components/Buttons/TsAvatarButton.cs
- Runtime/Ui/Components/Buttons/TsButton.cs
- Runtime/Ui/Components/Buttons/TsIconButton.cs
- Runtime/Ui/Components/Buttons/TsStatusDot.cs
- Runtime/Ui/Components/Chips/TsChip.cs
- Runtime/Ui/Components/Chips/TsChipRow.cs
- Runtime/Ui/Components/Controls/Controls.uss
- Runtime/Ui/Components/Controls/TsSegmented.cs
- Runtime/Ui/Components/Controls/TsSlider.cs
- Runtime/Ui/Components/Controls/TsSwitch.cs
- Runtime/Ui/Components/Edge/EdgeIndicatorView.cs
- Runtime/Ui/Components/Fields/FieldLinesRule.cs
- Runtime/Ui/Components/Fields/Fields.uss
- Runtime/Ui/Components/Fields/TsField.cs
- Runtime/Ui/Components/Icons/IconPathRule.cs
- Runtime/Ui/Components/Icons/TsAnimatedIcon.cs
- Runtime/Ui/Components/Lists/TsList.cs
- Runtime/Ui/Components/Lists/TsListRow.cs
- Runtime/Ui/Components/Lists/TsStamp.cs
- Runtime/Ui/Components/Lists/TsTile.cs
- Runtime/Ui/Components/Media/Media.uss
- Runtime/Ui/Components/Media/MediaTokens.uss
- Runtime/Ui/Components/Media/TsMaskedImage.cs
- Runtime/Ui/Components/Media/TsMediaFrame.cs
- Runtime/Ui/Components/Media/TsPictureLink.cs
- Runtime/Ui/Components/Media/TsSegmentBar.cs
- Runtime/Ui/Components/Messages/TsBadge.cs
- Runtime/Ui/Components/Messages/TsCountdownPill.cs
- Runtime/Ui/Components/Messages/TsDots.cs
- Runtime/Ui/Components/Messages/TsNotice.cs
- Runtime/Ui/Components/Messages/TsProgress.cs
- Runtime/Ui/Components/Messages/TsRecon.cs
- Runtime/Ui/Components/Mini/IMiniFace.cs
- Runtime/Ui/Components/Mini/MiniDriver.cs
- Runtime/Ui/Components/Mini/MiniRule.cs
- Runtime/Ui/Components/Mini/TsMini.cs
- Runtime/Ui/Components/Nav/ItemBarRule.cs
- Runtime/Ui/Components/Nav/Nav.uss
- Runtime/Ui/Components/Nav/NavBarLookRule.cs
- Runtime/Ui/Components/Nav/NavBarShapeRule.cs
- Runtime/Ui/Components/Nav/ScrollPaper.cs
- Runtime/Ui/Components/Nav/SubRowArc.cs
- Runtime/Ui/Components/Nav/SubRowFitRule.cs
- Runtime/Ui/Components/Nav/SubRowView.cs
- Runtime/Ui/Components/Nav/TsNavBar.cs
- Runtime/Ui/Components/Nav/TsPointer.cs
- Runtime/Ui/Components/Page/TsEmptyState.cs
- Runtime/Ui/Components/Page/TsItemBar.cs
- Runtime/Ui/Components/Page/TsPointMarker.cs
- Runtime/Ui/Components/Show/DemoHandRule.cs
- Runtime/Ui/Components/Show/ShowFrameRule.cs
- Runtime/Ui/Components/Show/TsDemoHand.cs
- Runtime/Ui/Components/Show/TsDemoRing.cs
- Runtime/Ui/Components/Show/TsShowFrame.cs
- Runtime/Ui/Components/Surfaces/ChosenBlurRule.cs
- Runtime/Ui/Components/Surfaces/DockHeadRule.cs
- Runtime/Ui/Components/Surfaces/DockHeightRule.cs
- Runtime/Ui/Components/Surfaces/HandShapeRule.cs
- Runtime/Ui/Components/Surfaces/Light/LiveStateRule.cs
- Runtime/Ui/Components/Surfaces/Light/TsLight.cs
- Runtime/Ui/Components/Surfaces/SheetDrag.cs
- Runtime/Ui/Components/Surfaces/SheetMotion.cs
- Runtime/Ui/Components/Surfaces/SheetStopRule.cs
- Runtime/Ui/Components/Surfaces/TopBarRule.cs
- Runtime/Ui/Components/Surfaces/TsHalo.cs
- Runtime/Ui/Components/Surfaces/TsHills.cs
- Runtime/Ui/Components/Surfaces/TsMaterial.cs
- Runtime/Ui/Components/Surfaces/TsRoughFrame.cs
- Runtime/Ui/Components/Surfaces/TsVeil.cs
- Runtime/Ui/Components/Surfaces/TsVolume.cs
- Runtime/Ui/Components/Surfaces/VolumeRule.cs
- Runtime/Ui/Components/Talk/TsBubble.cs
- Runtime/Ui/Components/Talk/TsChoice.cs
- Runtime/Ui/Components/Talk/TsVoiceRecorder.cs
- Runtime/Ui/Components/Talk/TsVoiceWave.cs
- Runtime/Ui/Components/Talk/VoiceRecorderRule.cs
- Runtime/Ui/Components/Timeline/Timeline.uss
- Runtime/Ui/Components/Timeline/TsTimeline.cs
- Runtime/Ui/Components/TsRing.cs
- Runtime/Ui/Components/Type/DisplayFitRule.cs
- Runtime/Ui/Components/Type/ReadAlongBandRule.cs
- Runtime/Ui/Components/Type/TsMark.cs
- Runtime/Ui/Components/Type/TsReadAlong.cs
- Runtime/Ui/Components/Type/TsSkeleton.cs
- Runtime/Ui/Components/Type/TsSpinner.cs
- Runtime/Ui/Components/Type/TsTiles.cs
- Runtime/Ui/Components/Type/Type.uss
- Runtime/Ui/Cues/UiCueService.cs
- Runtime/Ui/Effects/Celebrate/CelebrateEffect.cs
- Runtime/Ui/Effects/Comet/CometRule.cs
- Runtime/Ui/Effects/Comet/TsComet.cs
- Runtime/Ui/Effects/EffectHandle.cs
- Runtime/Ui/Effects/UiEffectDriver.cs
- Runtime/Ui/Effects/UiEffects.cs
- Runtime/Ui/Motion/EnterExitPreset.cs
- Runtime/Ui/Motion/EnterExitPresetRule.cs
- Runtime/Ui/Motion/UiMotion.cs
- Runtime/Ui/Path/LongPress.cs
- Runtime/Ui/Path/PathLineView.cs
- Runtime/Ui/Path/PathListView.cs
- Runtime/Ui/Screens/PagePlace.cs
- Runtime/Ui/Screens/PagePlaceRule.cs
- Runtime/Ui/Screens/ScreenRegistries.cs
- Runtime/Ui/Screens/ScreenRouter.cs
- Runtime/Ui/ServicesUiRegistrations.cs
- Runtime/Ui/Shared/FontKeyLibrary.cs
- Runtime/Ui/Shared/PinchRule.cs
- Runtime/Ui/Shared/SafeAreaHelper.cs
- Runtime/Ui/Shared/ScreenBandRule.cs
- Runtime/Ui/Shared/ScreenUIHit.cs
- Runtime/Ui/Shared/SpriteKeyLibrary.cs
- Runtime/Ui/Shared/TapRule.cs
- Runtime/Ui/Shared/TextBoxes.cs
- Runtime/Ui/Shared/TwoFingerPinch.cs
- Runtime/Ui/Shared/UIAccessibility.cs
- Runtime/Ui/Show/ShowNode.cs
- Runtime/Ui/Show/ShowTarget.cs
- Runtime/Ui/Show/ShowTargetRegistry.cs
- Runtime/Ui/Theme/Rules/BrightLightRule.cs
- Runtime/Ui/Theme/Rules/GeneratedSheetSpec.cs
- Runtime/Ui/Theme/Rules/GlassRule.cs
- Runtime/Ui/Theme/Rules/GlowRule.cs
- Runtime/Ui/Theme/Rules/ScreenFormatRule.cs
- Runtime/Ui/Theme/Rules/ThemeCellRule.cs
- Runtime/Ui/Theme/Rules/ThemeTableRule.cs
- Runtime/Ui/Theme/ThemeAsset.cs
- Runtime/Ui/Theme/ThemeAssetTable.cs
- Runtime/Ui/Theme/ThemeController.cs
- Runtime/Ui/Theme/ThemeResolver.cs
- Runtime/Ui/Theme/ThemeTable.cs
