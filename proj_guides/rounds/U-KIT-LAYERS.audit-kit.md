# U-KIT-LAYERS — audit «kit + demo pages» (after W4c, read-only, 30 Dec)
Scope: `Framework/Services/Runtime/Ui/**` (217 .cs + 23 .uss) and `Framework/Services/Dev/ComponentGallery/**` (26 files). Rules: round file acceptance 1-5 + checklist 6-47, `__AI_worker.md` §3. Read from code; earlier findings files not used. `kit_lint`: 0 problems, 147 known, so every line below is something the lint does not see.
Paths: `Ui/` = `Framework/Services/Runtime/Ui/`, `CG/` = `Framework/Services/Dev/ComponentGallery/`.
Not counted (allowed): `ComponentGalleryOptions.cs`, `ComponentGalleryTapLooks.cs` (option sheets), `ComponentGalleryStudy.cs` (look study), absolute placement of a part on the gallery's fixed 390×844 board (harness, not the part's look), roles that kit.md lists with a decision (Minor, Act, avatar size DC-357, TsText roles, AT-146/147 type options, TsTopBar MaxOpacity/HoldPoint U-KIT-TOPBAR-D, TsTopBar.Form).

## Breaks (file:line · rule · what · owner)

### Rule 2/4: look argument on a demo page outside the Options file (the Options header: «the look arguments live in this file alone»)
- CG/ComponentGalleryPages.cs:394 · 2 · `new TsButton("Later","outline")` · TsButton (role by Act; kind → Options sheet)
- CG/ComponentGalleryPages.cs:395 · 2 · `TsButton("Map","glass")`, `TsIconButton(Play,"main")` · TsButton / TsIconButton
- CG/ComponentGalleryPages.cs:780 · 2 · `TsButton("Guide","tonal")` ×4 · TsButton
- CG/ComponentGalleryPages.cs:814 · 2 · `TsButton("Ask","tonal")` board row · TsButton
- CG/ComponentGalleryPages.cs:873-874 · 2 · `TsIconButton(Send,"main")`, `TsButton(...,"cta")`, `TsButton("Later","tonal")` · TsButton / TsIconButton
- CG/ComponentGalleryPages.cs:191-198 · 2/4 · loops `TsNotice.Looks` and sets `Look = look` on every notice: a look pick shown as a demo row · TsNotice (Look → Options sheet; kit.md lists `Look` with no decision ID)
- CG/ComponentGalleryPages.cs:201 · 2 · `offer.AddAction("Download", null, "main")` · TsNotice.AddAction (kind passed through)
- CG/ComponentGalleryPages.cs:266,276 · 2/13 · the demo picks `TsSegmented.Selected` "fill"/"thumb" by the style class: the default lives in the page, not the kit · TsSegmented (default per style by theme)
- CG/ComponentGalleryPages.cs:346 · 2/7 · `capsuleHead.SetLook(false,true)` copies CardFlowHeader's call instead of using it · TsTopBar.SetLook / CardFlowHeader
- CG/ComponentGalleryLevel4.cs:238 · 2/7 · `card.SetLook(true,false)` (same copy, card head at rest) · TsTopBar / CardFlowHeader
- CG/ComponentGalleryPages.cs:863 · 2 · `TsTopBar.Slot("back","m")` size · TsTopBar.Slot
- CG/ComponentGalleryLevel4.cs:68-69 · 2 · `TsTopBar.Slot("map","m")`, `("down","m")` · TsTopBar.Slot
- CG/ComponentGalleryPages.cs:939,943,949-955,1009 · 2 · `TsField.Context = "chrome"/"content"` set by the page · TsField (context from its host)
- CG/ComponentGalleryPages.cs:662 · 2 · `TsMediaFrame.Thumb(crop,"round",false)` shape pick · TsMediaFrame
- CG/ComponentGalleryPages.cs:185 · 2 · `new TsPanel("nested")` (the kit now draws the effect for a panel in a panel without it, line 385) · TsPanel
- CG/ComponentGalleryV12Page.cs:142,247 · 2 · `new TsPanel("nested")` · TsPanel
- CG/ComponentGalleryV12Page.cs:116 · 2 · notice actions kinds "main"/"positive"/"outline"/"text" · TsNotice.AddAction / TsButton
- CG/ComponentGalleryV12Page.cs:193 · 2 · `TsButton("Let's go","main")` · TsButton
- CG/ComponentGalleryV12Page.cs:472-496 · 4 · full catalogue of button/icon-button kinds, tones, Strong (outline-bold, positive, cta-kind, tone-danger, tone-system…) on a «decided frame» page · TsButton / TsIconButton (catalogue → Options sheet)
- CG/ComponentGalleryV12Page.cs:549,553,564,568 · 2 · `TsButton(...,"outline")` ×3, `("Next","cta")` · TsButton
- CG/ComponentGalleryV12Page.cs:167 · 2 · `TsDots(4,0,"round") { Pill = true }` · TsDots
- CG/ComponentGalleryV12Page.cs:526 · 2 · `TsHalo { Thin = true }` · TsHalo
- CG/ComponentGalleryV11Page.cs:113 · 2 · `TsButton("Start the tour","glass") { Cta = true }` · TsButton
- CG/ComponentGalleryIcons.cs:90 · 2 · `TsButton("Start the tour","cta")` · TsButton
- CG/ComponentGalleryMarks.cs:96 · 2 · `TsButton("Show me where it is","tonal")` · TsButton
- CG/ComponentGalleryMarks.cs:147 · 2 · `TsButton("Add to my story","main")` · TsButton
- CG/ComponentGalleryMarks.cs:21 · 2 · `TsProgress { Thin = true }` · TsProgress
- CG/ComponentGalleryMarks.cs:164 · 2 · `TsListPoint { Size = "m", Ink = ink }` · TsListPoint
- CG/ComponentGalleryMarks.cs:170,173 · 2/10 · `TsDivider { Strong, Colour = TsSurface.HueFace(...) }`, `style = { width = 48, marginTop = 12 }` · TsDivider (hue by role; size by token)
- CG/ComponentGalleryMarks.cs:289,299,302 · 2 · `TsDots(..,"round") { Pill, OnScrim }`, `TsBadge { Tight = true }` · TsDots / TsBadge
- CG/ComponentGalleryMediaControls.cs:27,86,96 · 4 · `SubRowView.WellLook` / `PeriodLook` rows («the period keys' looks») outside the Options file · SubRowView (→ Options sheet)
- CG/ComponentGalleryLevels.cs:119,213-214 · 2 · `TsIconButton { Light = true }` · TsIconButton
- CG/ComponentGalleryLevels.cs:137,212,215 · 2 · `TsChevron { Line = ChevronLine.Cta / Accent }` · TsChevron
- CG/ComponentGalleryLevels.cs:170 · 2 · `TsButton { Tone = "system" }` set by the page (the notice owns it) · TsNotice / TsButton
- CG/ComponentGalleryLevels.cs:202 · 2 · `TsIconButton(items[i], "plain")` · TsIconButton
- CG/ComponentGalleryLevels.cs:229 · 2 · `TsIconButton(Media, size: "s"/"m"/"l")` · TsIconButton (no decision on record for icon-button sizes)
- CG/ComponentGalleryV12Page.cs:78, CG/ComponentGalleryLevel4.cs:101, CG/ComponentGalleryLevels.cs:168,189,250,264, CG/ComponentGalleryMarks.cs:117-118, CG/ComponentGalleryIcons.cs:41 · 16 · `TsText { Weight = "bold"/"regular"/"role" }` per instance outside the AT-146 type-options row · type roles (K1)

### Rule 2: look argument inside the kit (THE rule: «inside the kit too»)
- Ui/Components/Messages/TsNotice.cs:173 · 2 · `new TsButton(words, kind, …)`: the notice passes its caller's kind through · TsNotice (acts by role)
- Ui/Effects/Celebrate/CelebrateEffect.cs:165 · 2 · `TsButton(…, "cta", …)` · TsButton role
- Ui/Effects/Celebrate/CelebrateEffect.cs:115 · 16 · `TsText { Weight = "role" }` · type roles
- Ui/Packs/DownloadsView.cs:77 · 2 · `TsButton(…, done ? "text" : "tonal")` · TsButton role
- Ui/Path/PathListView.cs:66 · 2 · `TsButton("", "tonal", Close)` · TsButton role
- Ui/Components/Fields/TsField.cs:247 · 2 · `TsIconButton(icon, bare ? "plain" : null)` · TsIconButton
- Ui/Components/Fields/TsField.cs:58,248 · 2 · `Context = "field"` set on its tool buttons · TsIconButton (context from host)
- Ui/Components/Page/TsTopBar.cs:611 · 2 · `TsIconButton(icon, size: size)`; `SetDiscs(size)` :674 still offered (disc size is his open decision) · TsTopBar
- Ui/Components/Page/TsTopBar.cs:660 · 2 · `SetLook(title, capsule)` public look switch used by 3 clients · TsTopBar (state by place, not a look call)
- Ui/Components/Page/TsScrollPage.cs:50 · 2 · `TsDots(dots,-1,"round") { Pill = true }` · TsDots default
- Ui/Components/Page/TsPointList.cs:70 · 2 · `new TsPanel("nested")` · TsPanel
- Ui/Components/Page/TsChevron.cs:26 · 2 · `TsIconButton { Light = true }` · TsIconButton
- Ui/Components/Nav/SubRowView.cs:328 · 2 · `kind.Face = ""; kind.Light = true` · TsIconButton
- Ui/Components/Nav/SubRowView.cs:253 · 2 · `Form = ButtonStateRule.FormChecked` · TsIconButton
- Ui/Components/Mini/TsMini.cs:134 · 16 · `TsText(…,"eyebrow") { Gold = true, Caps = true }` · type role (a gold eyebrow role)
- Ui/Components/Nav/SubRowView.cs:153, Ui/Components/Nav/TsFilterPanel.cs:27, Ui/Components/Page/TsScrollPage.cs:38 · 16 · `Caps = true`, `LeadRule = true` on TsText · type roles
- Ui/Components/Messages/TsNotice.cs:146 · 2/4 · public `Look` (kit.md lists it, no decision ID) · TsNotice
- Ui/Components/Controls/TsSegmented.cs:49 · 2 · public `Selected` "thumb"/"fill"/"auto": the per-style default is picked by callers (see demo :266) · TsSegmented
- Ui/Components/Nav/SubRowView.cs:104-105 · 2/4 · public `WellLook` / `PeriodLook` · SubRowView

### Rule 3: a look number written outside its token / twice
- Ui/Shared/UIAccessibility.cs:59 vs Ui/Path/PathLineView.cs:207 · 3 · tap target 44 and 48 in two consts · one touch-target token (`--ts-touch-target`)
- Ui/Components/Edge/EdgeIndicatorView.cs:37 · 3 · `ContrastMin = 3f` = `UIAccessibility.MinRatioLargeTextOrUIComponent` (3.0) twice · one contrast-floor token
- Ui/Components/Buttons/AvatarBadgeRule.cs:53 · 3 · `OutContrast = 3.4f` contrast floor in code · K1 token
- Ui/Components/Show/DemoHandRule.cs:9 · 3/14 · hand `Width = 30f, Height = 39f` · K1 size token
- CG/ComponentGalleryLevels.cs:15,257-258 · 3/14 · `ChosenPoint = 24f, PlainPoint = 16f` size the TsStatusDot by hand · TsStatusDot sizes
- CG/ComponentGalleryLevel4.cs:184,282,285 · 3 · `DemoMax = 0.6f`, `DemoHold = 0.6f` values written in the demo · `--ts-surf-top-*` tokens (option value)
- CG/ComponentGallery.uss:3,89 · 3/22 · `--ts-demo-stage-s: var(--ts-pill-min-width)`, `.cg-wash { width: var(--ts-pill-min-width) }`: a pill token reused as a stage size · K1 demo-stage token

### Rule 26: opaque ground in a kit part (`--ts-surface`/`-2` are rgb in dark and Playful)
- Ui/Components/Media/Media.uss:39 · 26 · `.ts-media` frame ground `--ts-surface-2` · TsMediaFrame
- Ui/Components/Media/Media.uss:93 · 26 · `.ts-media-tile` ground `--ts-surface-2` · TsMediaTile
- Ui/Components/Media/Media.uss:101 · 26 · `.ts-media-tile--stage` `--ts-media-stage` rgb in 4 looks · TsMediaTile
- Ui/Components/Media/Media.uss:78 · 26 · `.ts-plink__picture` `--ts-surface-2` · TsPictureLink
- Ui/Components/Media/Media.uss:238 · 26 · `.ts-compare--framed` `--ts-surface-2` · TsCompare
- Ui/Components/Media/Media.uss:270 · 26 · `.ts-thumb--ground` `--ts-surface-2` · TsMediaFrame.Thumb
- Ui/Components/Page/Page.uss:107 · 26 · `.ts-itembar__thumb--current` `--ts-surface` (named in checklist 26, still there) · TsItemBar
- Ui/Components/Page/Page.uss:226 · 26 · `.ts-illustration__tile` `--ts-surface` · TsIllustration
- Ui/Components/Media/Media.uss:20 · 26 · `.ts-media-stage--solid` `--ts-surf-glass-solid` (his open decision, row 11) · TsMediaStage — for the developer

### Rule 13: look by code branch
- Ui/Components/Surfaces/TsHalo.cs:75 · 13 · `Dark ? --ts-ink : --ts-shine` rim · per-look token (W4 list, still open)
- Ui/Components/Helpers/TsHelperFigure.cs:77 · 13 · `Playful ? ink : shine` · per-style token
- Ui/Components/Type/ReadAlongBandRule.cs:31-33 · 13 · `LookFor(dark)` picks `--ts-readalong-head-dark` vs light · one per-mode token
- Ui/Components/Balloon/TsPlaceFloat.cs:467 · 13 · `Dark = ThemeController.IsDark` fed to the ramp · per-mode token

### Rule 7/8: demo ≠ app, missing host
- CG/ComponentGalleryPages.cs:236-241 (Kit, Controls, Lists, Talk, Fields, Recorder-search, Downloads) · 8 · `Page()` = a bare TsScroll on `.cg-col { background-color: var(--ts-bg) }`: panels, notices, fields, chips shown with no glass source, the app shows them over the wall/camera · kit skeleton (demo page over `ComponentGalleryHelpers.Wall`)
- CG/ComponentGalleryPages.cs:120-126 · 7 · Downloads plate: the demo wears `TsSurface.Wear` on its own plate; no app screen hosts DownloadsView (only DevSettingsPanel) · Settings › Downloads owner
- CG/ComponentGalleryPages.cs:783-788 · 7 · «On tap's row» built by hand (TsPanel + 4 TsIconButton with roles) instead of the On tap owner · Wall On tap view
- CG/ComponentGalleryPages.cs:977-994 · 7/6 · GuidePanel: hides the panel's own Recorder and adds a demo recorder to its hierarchy; `cg-rec-panel` adds padding to GuidePanelView · GuidePanelView (pose its own recorder)
- CG/ComponentGalleryPages.cs:1047 · 7 · caption «as the tour builds it (TourCaption)» built as a TsBadge, not by TourCaption · TourCaption
- CG/ComponentGalleryPages.cs:1056-1062 · 7 · read-along block: «the demo builds that same panel» (TsItemPanel by hand) instead of MediaItemPanel · MediaItemPanel

### Rule 1/12/11: not the biggest kit part, second version, raw control
- CG/ComponentGalleryV12Page.cs:346-352 · 12 · Animate disc built from `ComponentPicks.Wear` + TsAnimatedIcon · TsIconButton (animate)
- CG/ComponentGalleryV12Page.cs:366-367 · 12 · demo hand built from `ButtonStates.Wear(...,"disc-light")` instead of TsDemoHand (GlassSeen «demo hand» off the glass) · TsDemoHand
- CG/ComponentGalleryV12Page.cs:359-361 · 1 · picture via `TsMediaFrame.Thumb(thumb,"m")` + own `backgroundImage` · TsMediaFrame
- CG/ComponentGalleryLevels.cs:246-250 · 1/14 · period key: `TsPeriodKey.Wear` on a bare element + local height 24, centring · TsPeriodKey / SubRowView key
- Ui/Components/Mini/TsFloatPlayer.cs:25 · 11 · `new Image` frame where TsMediaFrame exists · TsMediaFrame
- Ui/Components/Balloon/TsPlaceFloat.cs:115,367 · 11 · raw `Image` face/portrait (known, open to U-KIT-SKELETONS) · kit part missing
- CG/ComponentGallery.uss:11 · 12 · `.cg-section` own hairline (border-bottom `--ts-hair`) instead of TsDivider · TsDivider
- CG/ComponentGallery.uss:42-48 · 12/26 · effect stages/subjects: own surface (`--ts-surface-2` + border + radius), accent fills, `--ts-surface` page · kit effect stage part

### Rule 10/14: inline size on a kit part in a demo page
- CG/ComponentGalleryLevels.cs:105-106 · 14 · `segmented.style.width = 188f`, `all.style.width = 118f` inside the kit TsFilterPanel head · TsFilterPanel.SetHead
- CG/ComponentGalleryPages.cs:642 · 10 · `TsPictureLink { style = { width = 140 } }` · TsPictureLink stacked size
- CG/ComponentGalleryPages.cs:654,658,661 · 10 · `TsMediaFrame { style = { width = 96/72, height = 72 } }` · TsMediaFrame thumb sizes
- CG/ComponentGalleryPages.cs:695,707 · 14 · flush holder 200×120, `tile.style.height = 120` (then reset at 677/688/689) · TsMediaTile / TsMediaGrid
- CG/ComponentGalleryMarks.cs:308 · 14 · `bar.style.width = 320` · TsProgress
- CG/ComponentGalleryV11Page.cs:38 · 14 · `plate.style.minHeight = 84f` · its owner's plate
- CG/ComponentGallerySheet.cs:49,62 · 14 · `s.style.left = 40 %` · TsSheet
- CG/ComponentGalleryPages.cs:523, CG/ComponentGalleryTemplates.cs:75, CG/ComponentGallerySituations.cs:73 · 14 · `BlockCm = _ => 6f` / `DockCm` fixed dock height · TsSheet default

### Rule 15/41: local clock, hand scroll
- Ui/Components/Nav/TsNavBar.cs:435, Ui/Path/PathListView.cs:112, Ui/Components/Balloon/TsPlaceFloat.cs:226 (16 ms); Ui/Components/Helpers/HelperBeacon.cs:27, Ui/Components/Lists/TsOpenRow.cs:77 (33 ms); Ui/Components/Type/TsReadAlong.cs:18 `TickMs = 16` · 15 · six frame clocks beside `TsItemPage.ClockMs = 100` · one kit clock
- Ui/Components/Page/ItemSeeThroughRule.cs:10 `IdleS = 4f`, Ui/Components/Page/ItemFullRule.cs:8 `DefaultControlsS = 2f`, Ui/Components/Show/ShowFrameRule.cs:41 `Settle = 0.6f` · 15/3 · timings in code · motion tokens
- CG/ComponentGalleryLevel4.cs:267 · 41 · `scroll.scrollOffset = …` by hand · TsScroll.GlideTo
- CG/ComponentGalleryGestures.cs:111 · 41 · `page.scrollOffset -= …` · TsScroll
- CG/ComponentGalleryHarness.cs:148 · 41 · `scrollOffset` set for long-page prints (print tool; low) · TsScroll

## Count per rule
| rule | breaks (lines above) |
|---|---|
| 1 Biggest kit part | 3 |
| 2 Look argument (demo, outside Options) | 37 |
| 2 Look argument (inside the kit) | 19 |
| 3 Value once / in its token | 7 |
| 4 Option outside an option sheet (counted with 2 where shared) | 4 |
| 7 Demo ≠ app | 7 (incl. 2 SetLook copies) |
| 8 Missing host | 1 (7 demo pages) |
| 10 Inline look | 3 |
| 11 Raw control | 2 |
| 12 Second version | 4 |
| 13 Look by branch | 5 (incl. demo :266) |
| 14 Fixed numbers | 9 |
| 15 Local motion/clock | 2 (9 consts) |
| 16 Local type (Weight/Caps/Gold by arg) | 4 lines (13 sites) |
| 22 Token reused | 1 |
| 26 Opaque ground | 9 (1 for his decision) |
| 41 Hand scroll | 3 |
| 5/6/9/17-21/23-25/27-40/42-47 | 0 found in this slice |

Biggest owners: **TsButton/TsIconButton kinds** (≈30 sites; the Act role exists, callers and the kit still pass "tonal/glass/outline/cta/main/plain"), **TsText Weight/Caps/Gold** (13), **Media.uss opaque grounds** (7), **demo pages with no glass source** (7 pages).
