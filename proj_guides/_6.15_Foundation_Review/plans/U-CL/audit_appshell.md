# U-CL audit: APPSHELL (read only, 15 Dec 2026)

Scope: `TileStories/Assets/Framework/AppShell/Runtime/**`, `Feedback/Runtime/**`, `Geo/Runtime/**` (runtime only). Paths below are relative to `TileStories/Assets/Framework/` unless they start with `Services/`, `Wall/` etc. Line numbers are the file's own (`cat -n`).

Method note. The UI files (every `.uss`, every `*View.cs`, the hosts that build or place UI) were read in full. The other `.cs` files (rules, data, hosts with no UI) were not read line by line: I grepped the whole scope for `VisualElement|.style.|Label|UIElements|new Ts|AddToClassList` and read every hit's file or the hit's surroundings (list in F). `Feedback/Runtime` and `Geo/Runtime` have no UI code at all (no file references UIElements; the consent and privacy pages that Feedback owns in the Lab are built in AppShell: `AppShell/Runtime/Onboarding/Screen/ConsentView.cs`, `PrivacyView.cs`; `AppShellRegistrations.cs:146-148` says so). `ArStatusPanelView.cs` and `ArStatus.uss` live in `Wall/Runtime/Session/Screen/` (not in the scope folders) but are the AR status UI the area names, so they are read and listed as an extra.

Verdict classes used for nodes: **OK** = kit class, no domain rule touches it. **OK-layout** = kit class, a domain selector touches only layout (margin, width, flex). **OVERRIDE** = kit class, a domain selector or C# changes its look (font-size, colour, weight, scale, tint, rotate). **LOCAL** = own element with own look (background, border, radius, shadow) where the kit has, or should have, the part. Plain layout containers (flex direction, padding for safe area) are neutral and not counted.

---

## A. Pages and skeletons

### A0. Where Settings and «You» are built (answer to the hint)
They are not built. `AppShellRegistrations.cs:61` registers the screen `You` and `:68` the overlay `settings` (`OverlayPresentation.Page`) as names only. `AppLaunchHost.cs:91-92` fills `AppScreens.Views` for **Start and Explore only**. `AppScreensHost.cs:277` falls back to `new VisualElement()` for any key with no factory, so «You» shows an empty view on the ground. No code in the repo opens the `settings` overlay as a page. The only Settings content that exists is the section record `ServicesUiRegistrations.cs:18` (`SectionDef("downloads")`) and its view `Services/Runtime/Ui/Packs/DownloadsView.cs:14` (its own comment: «M2b5's Settings mounts it; until then the dev panel and the component gallery show it»), plus `DevTools/Device/DevSettingsPanel.cs` (dev only). Skeleton for both: **missing → build from kit** (see D).

### A1. Entry frame (EntryPageView, shared by Hello, Consent, Privacy, Choose, Camera) and Start

Tree (EntryPageView.cs:47-64):
```
entry-page (own, Entry.uss:115 bg --ts-sheet-open)                      LOCAL -> kit page frame (missing)
 ├ EntryBackdrop (own, EntryBackdrop.cs; Entry.uss:7-14, 86-112)       LOCAL -> kit surface (picture + gradient veil; missing)
 │   ├ pic (own)                                                        LOCAL
 │   ├ TsHills (kit, EntryBackdrop.cs:33)                               OK
 │   └ veil (PNG sprite, Entry.uss:90-97)                               LOCAL -> kit gradient (FadePainter / TsVeil)
 └ safe (layout; padding set in C# EntryPageView.cs:207-214)            neutral
    ├ top strip `__top` (own, EntryPageView.cs:52, Entry.uss:119-122)    LOCAL (bar) -> kit panel bar / page head
    │   ├ dots pill `__dots` (own pill bg+radius, Entry.uss:123-128)     LOCAL -> TsDots owns its pill
    │   │   └ TsDots (kit, EntryPageView.cs:55)                          OK
    │   └ lang slot -> TsSegmented (kit, :140; Entry.uss:131 size)       OK-layout
    └ body (layout)
       ├ mid = raw ScrollView (EntryPageView.cs:57-62)                  neutral (kit has no page scroller: D)
       └ foot (layout) -> TsButton via Button() (EntryPageView.cs:104)  per page
```
Start (StartView.cs:35-62, Entry.uss:17-53):
```
.st (own, bg --ts-bg)                 LOCAL -> kit page frame
 ├ EntryBackdrop                       (counted above)
 └ __in band
    ├ TsHills (kit, StartView.cs:39)            OK
    ├ __ramp (PNG sprite, Entry.uss:22-27) + __unit/__half/__more spacers   LOCAL -> kit gradient
    └ __body (PNG sprite, Entry.uss:31-37)      LOCAL -> kit gradient / panel
       └ safe > col > words: TsText eyebrow / display-xl / body (StartView.cs:49-52)   OVERRIDE (Entry.uss:44, 46, 47)
          act > load: TsTiles (StartView.cs:57) OK; caption TsText (:60) OVERRIDE (Entry.uss:51)
```
Should be: one kit **screen frame** (full-bleed + ground + safe area), one kit **page head** for the first pages (dots + language), TsText roles unchanged, a kit **gradient veil/ramp** instead of 12 PNGs.

### A2. Hello (HelloView.cs:50-72, 121-137)
```
HelloView : EntryPageView
 ├ top strip (shared, LOCAL)
 ├ mid > fig: MascotFigureView (Guide's, HelloView.cs:58)                OK
 │          TsText display `__hello` (:60)   OVERRIDE font-size/colour (Entry.uss:145)
 │          TsText body `__line` (:61)       OVERRIDE (Entry.uss:146)
 └ foot: TsText body `__ask` (:63)           OVERRIDE (Entry.uss:189 size, bold, align)
         __ways > TsChoice list (:130)       OK-layout (Entry.uss:190 `width:100%`, already the kit's width, Talk.uss:5)
```
Should be: TsText `display` / `body` untouched (an entry size = a kit role or step), the question as TsText `label`.

### A3. Consent (ConsentView.cs:54-87, 113-176)
```
ConsentView : EntryPageView  (Entry.uss:150: top strip hidden; Entry.uss:203-207 shows it again, top-right)
 ├ __words: TsText eyebrow (:63) OVERRIDE (Entry.uss:158) | TsText display `__t` (:64) OVERRIDE (:159) | TsText caption `__age` (:65) OVERRIDE (:160)
 ├ __lines > rows built by Line() (:165-176): row (own) > disc `__ic` (own: bg, round radius, Entry.uss:163-168) > TsIcon (OVERRIDE scale/tint, :169) + TsText body (OVERRIDE :170)   LOCAL
 ├ __gs > two lists (:149-159): heading TsText eyebrow (OVERRIDE :183-185 colour) + Line() rows (LOCAL)
 ├ TsText promise (:68) OVERRIDE (:196), TsText ai (:69) OVERRIDE (:197)
 └ foot: __acts: TsButton outline-bold No, TsButton positive Yes (:72-73) OK-layout (Entry.uss:173-177; stacking logic FitActs ConsentView.cs:180-197)
         __links: TsButton text More, Child (:75-76) OK-layout (Entry.uss:210-211)
```
Should be: marked lines = a kit list row with icon (TsListRow, or a new TsMarkRow in kit); Yes/No = a kit button pair that stacks by itself; TsText untouched.

### A4. Privacy sheet (PrivacyView.cs:35-95)
```
PrivacyView : EntryPageView
 ├ TsText display `__t` (:41) OVERRIDE (Entry.uss:159)
 ├ __groups > g: TsText eyebrow `__h` (:86) OVERRIDE (Entry.uss:214)
 │          row `__li` (own, :91) > dot `__dot` (own disc, Entry.uss:216-221)  LOCAL  + TsText body (OVERRIDE Entry.uss:222)
 └ foot: __count row (own layout, :45) > TsText label (OVERRIDE Entry.uss:224) + TsSwitch (kit, :47) OK ; TsButton tonal Close (:53) OK-layout (Entry.uss:140)
```
Should be: the count row = TsListRow with `Trailing` = TsSwitch (TsListRow.cs:131); the dot lines = the same marked-line kit part as Consent.

### A5. Choose (ChooseView.cs:89-139, 142-201, 287-303)
```
ChooseView : EntryPageView (top strip shown again, Choose.uss:7)
 ├ __quick: TsChip suggestion (:298)                      OK-layout (Choose.uss:16 margins)
 ├ __chs-row: TsText eyebrow/display/caption (:112-114)   OVERRIDE (Entry.uss:158-159, Choose.uss:49)
 │   └ EntryPreview (look page): .chs-pv band (bg, border, radius, Choose.uss:56-62) LOCAL; __mk marker disc (:64-69) LOCAL; __card (bg, radius, :70-76) LOCAL; TsText name/line OVERRIDE (:78-79)
 ├ per question: TsText head (OVERRIDE Choose.uss:20, :40 size) 
 │   TsChoice grid/list (:185) OVERRIDE (rotate tilt Choose.uss:26-29; flex/width :91-92; `.ts-choice__sub` :23)
 │   TsSegmented (:169) OK-layout (Choose.uss:53)
 │   TsText note (OVERRIDE Choose.uss:21-22)
 └ foot: TsButton main Go OK ; TsButton text Skip OK-layout (Choose.uss:41)
```
Should be: preview = kit media frame (TsMediaFrame) + kit marker (TsPointMarker) + a TsPanel `solid` card; tilt = a kit option of TsChoice (the token `--ts-tilt` exists, `Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1302`).

### A6. Camera panel (CameraPageView.cs:52-109) and scan frame (ScanFrameView.cs)
```
CameraPageView : EntryPageView (Panel kind: no backdrop, no strip)
 ├ body = local bottom sheet (Camera.uss:85-93: bg, border, radius-xl, Playful outline + lip)   LOCAL -> TsSheet / TsPanel solid
 ├ __art > cam-view (viewfinder: border, radius, Camera.uss:5-10)                                LOCAL
 │    ├ pic (background image content)                                                            neutral
 │    ├ 3 markers `cam-view__mk` (Camera.uss:18-25)                                                LOCAL -> TsPointMarker
 │    ├ tag pill `cam-view__tag` (Camera.uss:31-40) + TsText caption (OVERRIDE :42)                LOCAL -> TsChip / TsBadge
 │    └ 4 corners `cam-view__c` (Camera.uss:44-48)                                                 LOCAL -> TsShowFrame (the scan frame already uses it, ScanFrameView.cs:25)
 ├ refused: `cam__off` disc (Camera.uss:51-58) + TsIcon (OVERRIDE size/colour :58)                 LOCAL -> TsEmptyState (Illustration/Title/Line)
 ├ TsText display `__hello` (:95) / body `__line` (:96) OVERRIDE (Camera.uss:62-63, 73, 103-105)
 └ foot: 4 × TsButton main / outline-bold (:97-100) OK-layout (Camera.uss:101, 124, 125)
ScanFrameView: dim (own, bg --ts-scrim + opacity, Camera.uss:131-133) LOCAL -> TsVeil ; TsShowFrame scan look (kit) OK
```

### A7. Explore (ExploreView.cs:25-65)
```
.xp (own, bg --ts-bg, Explore.uss:4)                                  LOCAL -> kit page frame
 └ __col
    ├ TsText display `xp__t` (:30-32)   OVERRIDE (Explore.uss:10 --ts-entry-display)   -> kit page head / PageTopBar title (no head bar at all today)
    ├ TsText caption `xp__l` (:33-35)   OVERRIDE (Explore.uss:11)
    └ camera row = Unity `Button` with its class removed (:36-37), `xp__cam` (tonal bg, radius, Explore.uss:12-18; Playful outline+lip :19-22)   LOCAL -> TsListRow (icon, title, line, chevron, Tapped)
       ├ disc `xp__cam-ic` (own, :24-29) LOCAL ; TsIcon camera (OVERRIDE :30)
       ├ TsText body/caption (:42-47) OVERRIDE (:32-33)
       └ TsIcon chev (:48) OVERRIDE (:34)   -> TsChevron / TsListRow trailing
```
Explore's list «is M2b6's» (comment :7): not built yet, nothing to audit; no empty state, no list.

### A8. Main screen host (MainScreenHost.cs)
```
main-chrome layer (layout; Main.uss:2-10)
 ├ foot (layout) > Mini shell (Card's; Main.uss:45-53 width/align)  OK-layout ; TsNavBar (:516) OVERRIDE in C# (rail: rotate -90, RowReverse, icon rotate 90: :249-252, :537-538)
 ├ GuidePanelView (Guide's, :494) OK-layout (Main.uss:11-24)
 ├ top buttons: TsIconButton glass m (:554) OK
 ├ "Stop the visit?": TsSheet half (:423) OK-layout (Main.uss:34) + 2 × TsButton (:426-427) OK-layout (Main.uss:35)
CardAskOfferView: TsBubble (:78), TsChip suggestion (:85), TsButton soft (:86)   OK; C# `maxWidth = 80%`, `8f` offsets (:84, :112-113) OVERRIDE/literal
```
The bar's rail form is done from outside the kit (see APPSHELL-24).

### A9. Notices and AR status
```
SystemNoticeDock (layout column, Notices.uss; SystemNoticeDock.cs:353-356 places it)  neutral
 ├ NetworkNoticeView: TsNotice system warn/ok banner, mark, back (:179, :185, :189)  OK
 └ PackOfferView: TsNotice toast + TsButton main via AddAction (:264-265)             OK ; Notices.uss:66 `.ts-message--wide` align-self OK-layout
ArPopHost -> ArStatusPanelView (Wall/Runtime/Session/Screen/ArStatusPanelView.cs, extra):
 ├ TsNotice (:26) OVERRIDE (ArStatus.uss:34-39 padding/wrap/actions of `.ts-message`)
 └ TsPanel glass (:42) OK-layout (ArStatus.uss:10-14)
    ├ head badge `ar-panel__head-badge` (own disc, bg --ts-dot-ring, ArStatus.uss:16-27) LOCAL + TsIcon OVERRIDE (:28-29)
    ├ TsStatusDot (:49) OK ; 3 × TsText (:53-55) OK ; value TsText OVERRIDE colour (ArStatus.uss:33)
    ├ TsListRow rows (:73) OK-layout (ArStatus.uss:32 `.ts-row` padding) ; TsButton text s (:82) OK ; TsIconButton glass s (:97) OK-layout (ArStatus.uss:31)
```
App screens document (AppScreensHost.cs:78-96): root + 5 layers (layout) neutral; `.app-screens__ground` own bg `--ts-bg` (AppScreens.uss:71) LOCAL (page ground, see APPSHELL-18).

### A10. Feedback and Geo runtime UI
None. `Feedback/Runtime` (rules, data, surveys) and `Geo/Runtime` (`GeoSiteHost.cs`, `WallGeoreference.cs`) contain no UIElements code.

---

## B. Findings

| id | level | path:line | what is wrong | kit part it should use | size |
|---|---|---|---|---|---|
| APPSHELL-1 | bar | `AppShell/Runtime/Onboarding/Screen/EntryPageView.cs:52-55`, `Entry.uss:119-122` | The first pages build their own top strip (`entry-page__top`: dots + language chip) instead of a kit head; every other page uses PageTopBar / TsPanelBar. | TsPanelBar (Page/Opaque surface) with TsDots and TsSegmented in its slots; if its slot cannot take them: **missing in kit → add a first-pages head** | M |
| APPSHELL-2 | surface | `Entry.uss:123-128` | Dots pill is an own element with own bg `--ts-sheet-open`, radius and padding around kit TsDots. | TsDots with its pill as a kit option | S |
| APPSHELL-3 | skeleton | `EntryPageView.cs:47-64`, `Entry.uss:115-118` | No kit screen frame: the page, its safe area and ground are rebuilt per screen. | **missing in kit → screen frame** (full-bleed, ground, safe area, parts' entrance) | L |
| APPSHELL-4 | dup | `EntryPageView.cs:207-214`, `ExploreView.cs:86-94`, `StartView.cs:99-105` | Three copies of `PadSafe` (insets from `ThemeController.Format.Insets` into padding). Kit has `Services/Runtime/Ui/Shared/SafeAreaHelper.cs:74` (`PanelInsets`). | the screen frame (APPSHELL-3) / SafeAreaHelper | S |
| APPSHELL-5 | dup | `EntryPageView.cs:84`, `StartView.cs:78`, `ExploreView.cs:69` | Three copies of the same `El(parent, name)` helper. | one helper in the screen frame | S |
| APPSHELL-6 | surface | `Entry.uss:22-27, 31-37, 38-39, 90-97`; PNGs `EntryRamp*.png`, `EntryVeil*.png` (12 files) | Gradient bands drawn as 12 PNG sprites, one per mode/format, tinted with `--ts-bg`/`--ts-sheet-open`; `.ts-mode-dark` rules pick the dark sprite. Kit draws a gradient with `FadePainter` (TsPanelBar Gradient) and has `TsVeil`. | kit gradient veil/ramp (TsPanelBar gradient painter, TsVeil); **missing in kit: picture-backdrop veil** | L |
| APPSHELL-7 | skeleton | `Entry.uss:7-14, 86-112`, `EntryBackdrop.cs:12-65` | Picture backdrop (drifting picture + veil + hills) is a domain part. | **missing in kit → backdrop surface** (TsHills is kit and is reused) | M |
| APPSHELL-8 | element | `Entry.uss:20 font-size/weight/align lines` (44, 46, 47, 51, 145, 146, 158-160, 170, 184-185, 189, 196-197, 214, 222, 224, 241), `Camera.uss:42, 62, 63, 73, 103-105`, `Choose.uss:17-22, 40, 49, 78-79, 86`, `Explore.uss:10-11, 32-33` | 29 USS lines set font-size / weight / colour / align on TsText roles (e.g. `.entry-page .entry-page__t { font-size: var(--ts-entry-display); color: …; white-space }`). The kit role should carry them. | TsText roles as they are; if the entry needs a bigger size: a kit size step on the role | L |
| APPSHELL-9 | token | `Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2380-2401` (`--ts-entry-title/display/lede/caption/body/note/eyebrow/hello/line/figure`), used 23× in `Entry.uss`, `Camera.uss`, `Choose.uss`, `Explore.uss` | A second type scale in the global theme named after one domain (px literals, per format and text step), parallel to `--ts-size-*` / `--ts-display-size`. | the kit's `--ts-size-*` roles (add steps there if a size is missing) | M |
| APPSHELL-10 | component | `Entry.uss:131` | Kit TsSegmented parts restyled (`.ts-seg__item` min size, flex). | TsSegmented size option (`Size` already exists, TsSegmented.cs:64) | S |
| APPSHELL-11 | component | `Entry.uss:140, 173, 176, 211`, `Camera.uss:101, 124, 125`, `Choose.uss:41`, `Main.uss:35` | Domain rules set margin/width/flex on `.ts-btn` (foot stack, Yes/No pair, links). Layout only. | kit button group / pair (see APPSHELL-12) | S |
| APPSHELL-12 | component | `ConsentView.cs:180-197`, `Entry.uss:172-177` | Yes/No pair with its own «stack when the label does not fit» measuring code (`FitActs`, `Wider`). | **missing in kit → TsButtonPair** (same size, stacks by itself) | M |
| APPSHELL-13 | component | `Entry.uss:169, 191-192`, `Explore.uss:30, 34`, `Camera.uss:58` | Kit TsIcon restyled from a domain sheet (scale 0.75, tint, size, colour). | TsIcon size/tone options, inside a kit disc (APPSHELL-14) | S |
| APPSHELL-14 | dup | `ConsentView.cs:165-176`, `Entry.uss:162-170, 186-187`; `PrivacyView.cs:91-93`, `Entry.uss:215-222`; `Explore.uss:24-29` | «A mark on a disc/dot + words» exists three times: Consent's icon disc rows, Privacy's dot rows, Explore's icon disc. Kit has TsListRow (icon + words + line) and TsBadge. | TsListRow with icon; **missing in kit: a marked-line row (disc/check/cross/dot + words)** | M |
| APPSHELL-15 | component | `PrivacyView.cs:45-48`, `Entry.uss:223-224` | Count row = own flex row + TsText + TsSwitch. | TsListRow with `Trailing = TsSwitch` (TsListRow.cs:131) | S |
| APPSHELL-16 | component | `ExploreView.cs:36-51`, `Explore.uss:12-23, 24-34` | «Turn on the camera» row is a Unity `Button` stripped of its class (`:37`) and styled as a tonal row with disc, two lines and chevron; Playful outline/lip written again (`:19-22`). | TsListRow (Icon, Words, Line, Trailing chevron, Tapped); the same row ArStatusPanelView already uses (ArStatusPanelView.cs:73, 90) | M |
| APPSHELL-17 | skeleton | `ExploreView.cs:30-35`, `Explore.uss:5-11` | Explore has its own title and line, no head bar, no kit head. Title overridden with `--ts-entry-display`. | kit page head (PageTopBar title / TsPanelBar large title, TsPanelBar.cs:20 «title large under it»); line as TsText caption | M |
| APPSHELL-18 | surface | `Explore.uss:4`, `Entry.uss:17, 115`, `AppScreens.uss:70-74`, `Camera.uss:129` | Seven copies of «absolute, inset 0, ground `--ts-bg` / `--ts-sheet-open`». Two different ground tokens for the same job (`--ts-bg` on Start/Explore/ground, `--ts-sheet-open` on entry pages). | the screen frame (APPSHELL-3) | S |
| APPSHELL-19 | surface | `Camera.uss:85-93`, `Camera.uss:93` | Camera panel is a local bottom sheet (bg, border, radius-xl, Playful outline + lip). | TsSheet / TsPanel `solid` | M |
| APPSHELL-20 | component | `Camera.uss:5-10, 44-48`, `ScanFrameView.cs:25` | Viewfinder corners `cam-view__c` duplicate TsShowFrame, which the same file uses for the scan frame. | TsShowFrame (scan look) | M |
| APPSHELL-21 | component | `Camera.uss:18-25`, `Choose.uss:64-69`, `Entry.uss:216-221` | Marker/dot discs drawn three times (accent fill, ring of the ground). Kit has TsPointMarker, TsStatusDot. | TsPointMarker | S |
| APPSHELL-22 | component | `Camera.uss:31-42` | Name tag over the viewfinder is a local pill (bg, border, pill radius, text). | TsChip / TsBadge | S |
| APPSHELL-23 | component | `Camera.uss:51-58`, `CameraPageView.cs:90-93, 95-96` | Refused state = own disc + icon + title + line. | TsEmptyState (Illustration, Title, Line, Actions; TsEmptyState.cs:36-40) | S |
| APPSHELL-24 | C# | `MainScreenHost.cs:249-252, 537-538, 255-256` | Rail form of the nav bar is made from outside the kit: `Bar.style.rotate = -90°`, `Row.flexDirection = RowReverse`, each icon/label rotated 90°, each button RowReverse. Look transform on a kit part. | **missing in kit → TsNavBar rail orientation** | M |
| APPSHELL-25 | surface | `Camera.uss:56-59`, `Camera.uss:131-133` | Scan-frame dim = own element with `--ts-scrim` and opacity. | TsVeil | S |
| APPSHELL-26 | surface | `Choose.uss:56-62, 70-76, 80-81`, `EntryPreview.cs:23-39` | Look preview: band (bg, border, radius, Playful outline + lip), card (bg, radius), marker. All local. | TsMediaFrame + TsPointMarker + TsPanel `solid` (card) | M |
| APPSHELL-27 | token | `Choose.uss:26-29, 81`, `Entry.uss:81` | Playful tilts written as degrees (-0.8, 0.8, 0.6, -0.6, -1, -1.2). The token `--ts-tilt` exists (Theme.default.uss:1302, 1.4 in Playful, 0 in Premium) but USS cannot multiply it. Classes named `ts-tilt-a..d` are defined in the domain (ChooseView.cs:54, 190), in the kit's namespace. | TsChoice / TsText tilt option read from `--ts-tilt` (kit) | S |
| APPSHELL-28 | component | `Choose.uss:16, 23, 91-92`, `Entry.uss:190` | Domain rules on `.ts-chip`, `.ts-choice__sub`, `.ts-choice--grid`, `.ts-choice__opt`, `.ts-choice`. | TsChoice options (columns, no-wrap, wrap sub); TsChipRow (Chips/TsChipRow.cs) for the quick row | S |
| APPSHELL-29 | C# | `ChooseView.cs:260-261, 276-279` | Choose writes the kit's inner labels directly (`label.text = …`) for TsSegmented and TsChoice. | **missing in kit → SetWords(i, …) on TsSegmented and TsChoice (words and line)** | S |
| APPSHELL-30 | dup | `Entry.uss:72-81, 100-112, 6× ts-mode-dark 38-39, 91, 93, 95, 97` | Look rules in a domain sheet: 22 lines with `.ts-style-*` in Entry.uss (not ~30; the 28 lines in the file include 6 `.ts-mode-dark` ones), plus Camera.uss 11, 57, 93; Choose.uss 26-29, 80-81; Explore.uss 19. Total 32 `.ts-style-*` lines and 6 `.ts-mode-*` lines. Mostly Playful hills positions in percent and outline/lip. | kit options (Playful outline, lip, hills placement) | L |
| APPSHELL-31 | dup | `Entry.uss:56-59`, `.ts-voice-editorial` | A third axis (`ts-voice-*`) handled in a domain sheet (alignment of Start's words). | kit text-align option per voice | S |
| APPSHELL-32 | token | `Camera.uss:14, 26-28, 32` (and `Choose.uss:63, 65`, `Entry.uss:10, 86, 101-112`) | Literal `%`, `deg`, `scale: 0.4`, `1.05`, `1.08`, `1.03`, `-40%/-60%/230%`, hills `top: 38.5%`. No `px`, `#hex` or `rgba(` anywhere in the domain USS. These are layout/motion numbers without a token. | motion scale tokens; placement stays layout but should be named | M |
| APPSHELL-33 | C# | `CardAskOfferView.cs:84, 112, 113`; `ArPopHost.cs:155` | `maxWidth = Length.Percent(80)`, `Mathf.Max(8f, …)`, `+ 8f`, and a `: 8f` fallback for `--ts-space-2` (the token read at `:155` falls back to a literal). | `--ts-space-2` via the theme resolver; a kit bubble max-width token | S |
| APPSHELL-34 | skeleton | `AppShellRegistrations.cs:61, 68`; `AppLaunchHost.cs:91-92`; `AppScreensHost.cs:277` | Settings overlay and You screen have **no view** (see A0). «You» draws an empty VisualElement. | kit page head + TsListRow lists + TsSwitch/TsSegmented rows; **missing in kit: settings list/section** | L |
| APPSHELL-35 | skeleton | `EntryPageView.cs:57-62` | Page body scroll is a raw `ScrollView` with scrollers hidden and a minHeight set in C# (`:68`). | **missing in kit → page scroller** (also used by the card's Stack.Scroll) | S |
| APPSHELL-36 | component | `Notices.uss:66`, `ArStatus.uss:9, 32, 34-39` (Wall) | Domain rules on `.ts-message` (padding, wrap, width 60%, actions position) and `.ts-row` (padding 0). | TsNotice options (compact/wide/with close), TsListRow in a panel | S |
| APPSHELL-37 | surface | `ArStatus.uss:16-29` (Wall) | AR panel head badge is a local disc (bg `--ts-dot-ring`, radius round) with an icon coloured by `--ts-glass-over-ink`/`-on` (tokens of glass chrome). | TsBadge / TsStatusDot disc | S |
| APPSHELL-38 | C# | `AppScreensHost.cs:138-139, 171-172`, `AppMediaHost.cs:280, 296`, `AppNoticesHost.cs:47`, `GuidePanelHost.cs:189`, `MainScreenHost.cs:122-128, 353, 425, 566` | Runtime `style.display/visibility/opacity/right/bottom/maxHeight` assignments. These are layout or behaviour (hide, place, cap), not look: they may stay. Listed so the audit is complete. | stay (layout) | S |
| APPSHELL-39 | C# | `CameraPageView.cs:89`, `EntryPreview.cs:38, 53-58`, `ScanFrameView.cs:99-102`, `EntryPageView.cs:68` | Height from width (viewfinder 9/16, preview 5/16 6/16 9/16), scan box placement, scroll min height: computed layout. May stay; the ratios are literals in code (`CameraPageView.cs:25`, `EntryPreview.cs:16`, `ScanFrameView.cs:22`). | stay (layout); ratios as tokens | S |
| APPSHELL-40 | C# | `CameraPageView.cs:64`, `EntryBackdrop.cs:32`, `EntryPreview.cs:28` | `style.backgroundImage = picture`: the wall's picture as content. May stay. | stay (content) | S |

---

## C. Duplicates

1. **Head bar for first pages**: PageTopBar (Services/Runtime/Ui/Components/Page/PageTopBar.cs:20), TsPanelBar (Surfaces/TsPanelBar.cs:21), and the entry's own top strip (`EntryPageView.cs:52-55`). Explore has none and builds its own title (`ExploreView.cs:30-35`). Four ways to start a page.
2. **Screen frame / ground**: `.st` (Entry.uss:17), `.entry-page` (:115), `.xp` (Explore.uss:4), `.app-screens__ground` (AppScreens.uss:71), `.app-screens__view` (:74), `.scan-frame` (Camera.uss:129), `main-chrome` (Main.uss:2-10): seven full-bleed frames, two ground tokens (`--ts-bg`, `--ts-sheet-open`).
3. **Safe-area padding**: EntryPageView.cs:207, ExploreView.cs:86, StartView.cs:99, and kit SafeAreaHelper.cs:74.
4. **Gradient band**: 12 PNGs (Entry.uss:22-39, 90-97) vs kit FadePainter / TsVeil.
5. **Marked line**: Consent icon-on-disc rows (ConsentView.cs:165-176), Privacy dot rows (PrivacyView.cs:91-93), Explore icon disc (ExploreView.cs:39-40), kit TsListRow icon.
6. **Marker disc**: Camera.uss:18-25, Choose.uss:64-69, Entry.uss:216-221, kit TsPointMarker/TsStatusDot.
7. **Frame corners**: Camera.uss:44-48 vs TsShowFrame (ScanFrameView.cs:25).
8. **Pill/tag**: Entry.uss:123-128 (dots pill), Camera.uss:31-40 (name tag) vs kit TsChip / TsBadge / TsCountdownPill.
9. **List row with trailing**: ExploreView camera row vs TsListRow (used by ArStatusPanelView.cs:73).
10. **Bottom sheet**: Camera.uss:85-93 vs TsSheet (used at MainScreenHost.cs:423) vs TsPanel.
11. **Empty/off state**: Camera.uss:51-58 vs TsEmptyState.
12. **Type scale**: `--ts-entry-*` (Theme.default.uss:2380-2401) vs `--ts-size-*` and `--ts-display-size` (Type.uss:8-18).
13. **Outline + lip for Playful**: written again in Explore.uss:19-22, Camera.uss:57, 93, Choose.uss:80-81, kit already has it per component.
14. **`El()` helper**: three copies (APPSHELL-5). **`PadSafe`**: three copies (APPSHELL-4).
15. **Tilt**: `ts-tilt-a..d` (Choose.uss:26-29) in the kit namespace but defined in the domain; kit has `--ts-tilt`.

## D. Missing kit parts this scope needs

1. Screen frame (full-bleed, ground token, safe area, parts' entrance stagger).
2. First-pages head (progress dots + language chooser), or TsPanelBar slots that take them.
3. Picture backdrop with gradient veil/ramp (replaces the 12 PNGs).
4. Button pair that stacks (Yes/No), and a button stack for a foot.
5. Marked line / check list row (disc, check, cross or dot + words); TsListRow variant.
6. Settings list/section part (area title, rows, switches) and «You» page: neither built.
7. TsNavBar rail orientation.
8. SetWords / SetLine on TsSegmented and TsChoice.
9. Tilt option reading `--ts-tilt` for TsChoice options and titles.
10. Page scroller with hidden scrollers.
11. Type-size step for the entry's big titles inside TsText (so `--ts-entry-*` can go).

---

## E. Counts

- Files in scope: 81 (AppShell/Runtime 63 incl. 7 `.uss`, Feedback/Runtime 15, Geo/Runtime 3) plus 2 extras (ArStatusPanelView.cs, ArStatus.uss). Read in full: 27 in scope + 2 extras (every UI `.uss`, every `*View.cs`, MainScreenHost, ArPopHost, AppScreensHost, AppScreens, AppShellRegistrations, notices). Read in part: 4 (GuidePanelHost, AppLaunchHost, AppMediaHost, AppNoticesHost). The remaining 50 are non-UI files checked by grep (F). This is short of the brief's «read every file in full»: those 50 contain no UIElements code, but I did not read them line by line.
- Findings: 40 (APPSHELL-1 … 40). By level: token 3 (9, 27, 32), element 1 (8), component 12 (10, 11, 12, 13, 15, 16, 20, 21, 22, 23, 28, 36), bar 1 (1), surface 7 (2, 6, 18, 19, 25, 26, 37), skeleton 5 (3, 7, 17, 34, 35), dup 5 (4, 5, 14, 30, 31), C# 6 (24, 29, 33, 38, 39, 40). Sizes: L 5 (3, 6, 8, 30, 34), M 12, S 23. Items 38-40 are «may stay» notes (layout/content), not defects.
- Domain USS look rules: `.ts-style-*` 32 lines (Entry 22, Choose 6, Camera 3, Explore 1), `.ts-mode-*` 6 lines (Entry), `.ts-voice-*` 4 lines (Entry:56-59). No `px`, `#hex`, `rgba(` in any domain USS.
- Nodes (A, plain layout containers excluded): 97. **OK 14 (14%)**, OK-layout 19 (20%), OVERRIDE 40 (41%), LOCAL 24 (25%). Kit part used (OK + OK-layout + OVERRIDE) 73 of 97 (75%); kit part used and never touched by a domain rule 33 of 97 (34%) when OK-layout is counted as clean, 14 of 97 (14%) strictly.
  Per page (OK / OK-layout / OVERRIDE / LOCAL): frame 1/1/0/4, Start 2/0/4/3, Hello 1/1/3/0, Consent 0/4/8/2, Privacy 1/1/4/1, Choose 1/3/9/3, Camera 0/4/4/6, ScanFrame 1/0/0/1, Explore 0/0/6/3, Main chrome 3/4/2/0, Notices 4/1/0/0, screens-host ground 0/0/0/1.

## F. Files read

Read in full (UI):
`AppShell/Runtime/Onboarding/Screen/` EntryPageView.cs, Entry.uss, Camera.uss, Choose.uss, CameraPageView.cs, ChooseView.cs, ConsentView.cs, EntryBackdrop.cs, EntryPreview.cs, HelloView.cs, PrivacyView.cs, ScanFrameView.cs, StartView.cs;
`AppShell/Runtime/Explore/Screen/` ExploreView.cs, Explore.uss;
`AppShell/Runtime/Main/` Main.uss, CardAskOfferView.cs, MainScreenHost.cs, ArPopHost.cs;
`AppShell/Runtime/Notices/` Notices.uss, NetworkNoticeView.cs, PackOfferView.cs, SystemNoticeDock.cs;
`AppShell/Runtime/Router/` AppScreens.uss, AppScreensHost.cs; `AppShell/Runtime/` AppScreens.cs, AppShellRegistrations.cs;
extra: `Wall/Runtime/Session/Screen/ArStatusPanelView.cs`, `ArStatus.uss`.

Read in part (the UI-relevant part) or scanned by grep for `VisualElement|.style.|new Ts|AddToClassList`:
`AppShell/Runtime/Main/GuidePanelHost.cs` (lines 1-212 read, rest grepped), `Onboarding/AppLaunchHost.cs` (75-135 read, rest grepped), `AppMediaHost.cs` (255-300, 395-446 read, rest grepped), `Notices/AppNoticesHost.cs` (25-65), `AppShellActions.cs`, `Format/AppFormatHost.cs`, `AppFeedbackHost.cs`, `AppDesignHost.cs`, `AppDeviceHost.cs`, `AppUnpromptedHost.cs`, `Router/AppRouter.cs`, `Onboarding/HelloVoice.cs`, `Haptics/NiceVibrationsHaptics.cs`.
Grepped only, no UI code (rules, data, boot, state): `AppActions.cs, AppBoot.cs, AppDiagnosticsBoot.cs, AppDocumentFamilies.cs, AppMetricEvents.cs, AppNetworkHost.cs, AppOfflineForms.cs, AppPacksHost.cs, AppPolicyHost.cs, AppProfileHost.cs, AppSaveSlices.cs, AppShowTargets.cs, AppSpokenLines.cs, AppStudy.cs, AppUnprompted.cs, AppVisitHost.cs, AppWordsHost.cs, StaticState.cs, Data/AppShellSettings.cs, Onboarding/AppConsent.cs, Onboarding/AppLaunch.cs, Rules/Onboarding/AppFlowRule.cs, Rules/Router/RouterRule.cs`; all of `Feedback/Runtime/**` (AppFeedback.cs, FeedbackRegistrations.cs, Data/FeedbackSettings.cs, Data/Questionnaire.cs, Rules/*.cs, Surveys/*.cs) and `Geo/Runtime/**` (GeoRegistrations.cs, Data/WallGeoreference.cs, Site/GeoSiteHost.cs): none references UIElements.
Kit read for comparison: `Services/Runtime/Ui/Components/` TsParts.cs, Page/PageTopBar.cs, Page/Page.uss, Surfaces/TsPanelBar.cs (head), TsPanel.cs (head), Messages/TsDots.cs, Type/TsText.cs (head), Type/Type.uss, Controls/Controls.uss (grep), Talk/TsChoice.cs, Talk/Talk.uss (grep), Lists/TsListRow.cs (grep), Buttons/TsButton.cs (grep), Surfaces/Surfaces.uss (grep), Screens/PageView.cs (head), Theme/Generated/Theme.default.uss (grep for tokens), ServicesUiRegistrations.cs.

Caveat: earlier audit U-CH was not used as proof; every row above was re-derived from the files listed.
