# U-KIT-LAYERS · slice C2 (AppShell, Find, Feedback, Routes Runtime) · W1 findings
29 Dec 20:45. Code read only, no compile, no Unity. Checked against acceptance 1-5 and checklist 6-20.
Clean: `Feedback/Runtime` (rules, data, surveys: no UI), `Routes/Runtime` (words json only), AppShell rule/host files with no view (Rules/*, App*Host except below, Router/AppRouter, Data except the rows in D).

## A. Changes made (2)
- `AppShell/Runtime/Main/MainScreenHost.cs:389-392` (AskStop) before: two loose `TsButton` with `Full = true` added to the sheet → kit part `TsButtonStack` (L3 «a button pair», as ConsentView, FeedbackBlockView); `Full` look arg dropped. Names `main-stop-continue`/`main-stop-stop` kept (tests Q them by name; new wrapper `main-stop-pair`). Screen: guide stop ask sheet (main AR screen). Note: the pair now sits side by side, stacked only when words overflow (the kit's default) — needs the W4 print.
- `Find/Runtime/Screen/Search/SearchOverlayView.cs:31,64,114,124` before: suggestion `TsListRow`s added bare into the `TsPanel` (no dividers, unlike the results list) → rows inside the kit `TsList` (new field `_suggestionRows`, element `search-suggestion-list`); `Suggestions` API unchanged (SearchUiRulesTests:372 uses Q). Screen: search suggestions under the search bar.

## B. Look arguments still passed (acceptance 2; need a kit default or a named kit part — K-owners / developer)
- `AppShell/Runtime/Explore/Screen/ExploreView.cs:26` `TsTopBar { Form = TsTopBar.Large }`; `Title => _head.LargeTitle` depends on it. Needs: TsTopBar form chosen by its skeleton (top-level page = large) inside the kit (K3/K5). Screen: Explore.
- `AppShell/Runtime/Notices/NetworkNoticeView.cs:36,42,46`, `PackOfferView.cs:72`, `PieceResetToastView.cs:31`, `StandingPillView.cs:89-90`: `TsNotice(..., "system"/"toast", "warn"/"ok") { Compact / Wide / Stack = true }`. Kind+status are meaning; Compact/Wide/Stack are look forms. Needs: named kit parts (e.g. notice mark / banner / offer) so pages pass none (K4, TsNotice). Screens: network banner + mark, pack offer toast, piece reset toast, standing pill (main AR screen).
- `Find/Runtime/Screen/Search/SearchOverlayView.cs:36` `TsField("search", …) { Context = "chrome" }`. Needs: the search field's default context in the kit (K2, TsField). Screen: main search bar.
- `AppShell/Runtime/Main/MainScreenHost.cs:386` `TsSheet(…, "half") { GrabberOff = true, Stacked = true }`; `:388` `_stopSheet.Surface.style.bottom = bottom` (inline placement into the kit part). Needs: a kit «ask sheet» form (K1/K5). Screen: guide stop ask.
- `MainScreenHost.cs:390-391`, `CardAskOfferView.cs:86` (`"text"`, `Minor = true`), `EntryPageView.cs:94` (kind passed through): button kinds main/outline/text by hand. Needs: TsButtonStack choosing first = main, second = outline by default (K2), then the kinds go. Screens: stop ask, card ask offer, entry pages.
- `AppShell/Runtime/Main/MainScreenHost.cs:469` `TsAvatarButton { Minor = true }`. Needs a kit default for the bar's avatar (K4 TsNavBar). Screen: main action bar.
- `CardAskOfferView.cs:78` `TsBubble(lead, "down", …)` tail arg; `:85` and `ChooseView.cs:258` `TsChip(…, "suggestion", …)`; `ChooseView.cs:156`/`HelloView.cs:114` `TsChoice(layout|"list")`; `PrivacyView.cs:93` `TsList { Marker = "bullet" }`; `Find/Runtime/Screen/Search/SearchOverlayView.cs:56` `TsProgress("bar", 1f) { Listening = true }`; `EntryPageView.cs:61` `TsScroll { FillPage, Centre }`; text roles passed (`StartView.cs:52-63`, `ConsentView.cs:139,153`, `EntryPreview.cs:36,39`, `EntryPageView.cs:86`). Recommendation: role/kind = meaning, keep until the developer decides whether roles count as config args; list for W2.

## C. Local look / layers in client code (checklist 6-19; need a kit part — not fixable inside C2 without one)
- `Find/Runtime/Screen/Minimap/MinimapView.cs:104-140` (12, 10, 13): the minimap's dots are hand-made VisualElements: radius `dotPx*0.5` (:121-122), `backgroundColor` = token or category colour (:124-126), size from data px (:119-120). `:15-16,153-154` (19): selected scale 1.5 and faded opacity 0.35 written as consts (look values outside tokens). Needs: a kit «points map» part (TsMiniPlan gaining a POI-points form, its dot = TsStatusDot kind point, chosen/faded = kit state + tokens) (K4). Screen: search Map view (minimap).
- `AppShell/Runtime/Main/MainScreenHost.cs:236-256, 482-485` (12, 18): the landscape rail rotates the kit nav bar's insides by hand (`Bar.style.rotate`, `Bar.Row.style.flexDirection`, `DiscIcon/HiIcon/item.Icon/item.Label.style.rotate`, `Bar.style.margin* = 0`, `Bar.HiFace.style.display`). Needs: a `TsNavBar` rail form in the kit (K4). Screen: main AR screen, phone landscape.
- `AppShell/Runtime/Onboarding/Screen/EntryPageView.cs:58` (6/12): the panel-kind page builds its own `TsPanel` body at the foot of the screen. Biggest kit part = `TsSheet` dock form (or a TsScreen panel form). Needs K5 decision. Screens: camera page (panel form).
- `Find/Runtime/Screen/Results/ResultsListView.cs:39-44` (12): the no-results block is VisualElement + TsText + TsButton; kit `TsEmptyState` is the states owner. Needs: TsEmptyState with an action and no picture form (K3). Screen: search results empty.
- `Find/Runtime/Screen/Filter/FilterTrayView.cs:36`: words «Clear filters» / tooltip hard-coded English (not AppWords). Not a look; listed.

## D. USS look rules in domain sheets (checklist 9, 16)
- Local type (16): font-size by `--ts-entry-*` / `--ts-size-*` on domain classes: `Onboarding/Screen/Choose.uss:34,37,62`; `Camera.uss:34,35,45,70,71,72`; `Entry.uss:25,26,30,86,87,100,101,105,114,119,120,150,151` (file lines). The `--ts-entry-*` scale is a second type scale only onboarding reads. Needs: entry type roles in TsText (K1 tokens + L2 TsText roles), then these rules go. Screens: Start, Hello, Consent, Privacy, Choose, Camera.
- Opacity look (9/10): `Camera.uss:99` `.scan-frame__frame { opacity: var(--ts-alpha-faint) }` on the kit `TsShowFrame` scan look, plus `:102-104` scale/opacity states; `ScanFrameView.cs` builds the TsShowFrame by hand (kit_lint baseline «helper by hand»). Needs: scan rest/out/lock states in TsShowFrame (K4). Screen: camera scan.
- Skin on kit insides (9): `Entry.uss:73` `.entry-page__strip .ts-topbar__head { margin: 0 }` and `:72` strip padding 0 (reaches into TsTopBar). Needs: TsTopBar strip (no-title) form (K3). Screen: entry pages' top strip.
- Layout-only rules on kit classes (margins/align/width only, no look): `Main.uss:39-47`, `Notices.uss:13`, `Camera.uss:54,68`, `Choose.uss:16,67-68`, `Entry.uss:22,23,31,81,98,115,133`. Kept (layout).

## E. Look rows outside the App tab (checklist 20; developer decision, nothing removed)
- `Find/Runtime/Data/SelectFilterSearchSettings.cs:25` `selection.dim_alpha`, `:52` `filter.dim_alpha`, `:73-75` `minimap.icon_style / dot_size_px / tap_target_px`.
- `AppShell/Runtime/Data/AppShellSettings.cs:41` `onboarding.layout`, `:94-96` `main.miniPlayer / barLit / landBar` (read at `MainScreenHost.cs:487`).
Recommendation: dim alpha, dot size and tap target → kit tokens; layout/bar-lit/land-bar → App tab rows; the domain fields stay readable until then.

## F. Checklist 21-47 (read in code)
- 35 literal visitor words: `Find/Runtime/Screen/Filter/FilterTrayView.cs:36` («Clear filters», tooltip «Clear every filter»), `:67` tooltip «Filter by …»; `Find/Runtime/Screen/Search/SearchOverlayView.cs:118` tooltip «Search for …»; `Find/Runtime/Screen/Search/ViewModeControl.cs:30` segments «List», «Map», «Highlight»; `Find/Runtime/Data/SelectFilterSearchSettings.cs:38-39` English no-results defaults. Fix = AppWords cells (Find words file; one W3 change, no look). Screens: filter tray, search suggestions, view-mode control, no-results.
- 36 local custom property: `AppShell/Runtime/Onboarding/Screen/Entry.uss:25` `--st-title-size` (Start title fit) defined in a domain sheet. Goes with the entry type roles (D). Screen: Start.
- 45 look in data: the rows in E (`barLit`, `landBar`, `miniPlayer`, `onboarding.layout`, minimap dot/tap px, dim alphas).
- 21 (checked): `AppShell/Runtime/Router/AppScreensHost.cs:136,164-166` sets `style.opacity = 0` to hide whole screens while switching, restores after; not a face alpha. Listed only.
- 31 (checked): `ExploreView.cs:26`, `EntryPageView.cs:47` `TsTopBar(null, null, null)`: Explore fills its title; the entry strip is a no-title top bar on purpose (see D, strip form).
- 42: `MainScreenHost.cs:388` the stop sheet's bottom set from the caller's measured bar top (live measure, kept) but written inline into the kit's Surface; see B.
- 22-27, 37-41, 43-44, 46-47: no hit in C2 files (no face tokens, hand frames, light/gradient, scroll/gesture/path by hand, world depth, prints or theme in this slice's Runtime).

## W3 (20:45-21:00): fixes of U-KIT-LAYERS.W2-clients.md C2 items + own open items
Changes:
- `Find/Runtime/Screen/Search/SearchOverlayView.cs` · W1 TsList wrap **reverted** (W2: Playful `TsList` frame inside the `TsPanel` = double glass, Lists.uss:42-51). Rows bare in the panel again, as before W1. Re-wrap once K3's «TsList inside a panel drops its frame» rule lands (not in K3.md at 21:00).
- `AppShell/Runtime/Main/MainScreenHost.cs:390-391` · kinds «main»/«outline» → none / `Act = TsButton.SecondaryAct` (K3 act role). Look: Stop goes outline → glass (kit default). W4 print.
- `AppShell/Runtime/Main/CardAskOfferView.cs:86` · «text» → `Act = TsButton.QuietAct`; `Minor` kept (role). Same look.
- `AppShell/Runtime/Main/CardAskOfferView.cs:112-114` · `8f` ×2 → `KitTheme.Number("--ts-space-2")` (acc 3).
- `AppShell/Runtime/Main/ArPopHost.cs:245` · fallback `8f` → `KitTheme.Number("--ts-space-2")`.
- `AppShell/Runtime/Notices/PackOfferView.cs:73-75` · `AddAction(…, "main")` → `Act = TsButton.MainAct` on the returned button; name `download` kept.
- `Find/Runtime/Screen/Minimap/MinimapView.cs:36` · `look: TsTap.Looks.None` removed (no decision; kit tap look default). W4 print: the whole map now shows the kit press look.
- `AppShell/Runtime/Onboarding/Screen/EntryPageView.cs:92-110` · `Button(parent, act, …)` now takes a `TsButton` act (`Act = act`); new `DecidedButton(parent, kind, …)` for the decided faces only (EN-22, AT-109: consent Yes «positive», No / camera Later / Open Settings «outline-bold»; ConsentViewTests:86-87 assert them). `Full` kept: it is the foot's word-wrap role (`.ts-btn--full` white-space normal; removing it would cut labels, item 34).
- `ChooseView.cs:95-96` main/text → `MainAct`/`QuietAct` (same look). `PrivacyView.cs:53` «tonal» → `SecondaryAct` (tonal → glass, W4 print). `ConsentView.cs:64-68` No/Yes → `DecidedButton`; links «text» → `QuietAct` (same look). `CameraPageView.cs:76-79` main → `MainAct`, outline-bold → `DecidedButton`.

Still open at 21:00 (kit part not in K*.md yet, or needs a decision), W2-clients lines kept as written:
- Kit parts: TsList-in-panel rule (K3) for ResultsListView/suggestions/Explore row; ask-sheet form (K5) for MainScreenHost:386; notice named parts (K4: Compact/Wide/Stack/Column); TsField search default context (K2); TsTopBar strip form + `SetLook` (K3, EntryPageView:49); TsFilterPanel group door (K3); points-map form (K4, minimap dots, scale/opacity consts); TsNavBar rail form (K4); notice dock / pop / pill / bubble anchor slots (K5: SystemNoticeDock, ArPopHost, StandingPillView, CardAskOfferView placement + maxWidth 80 %); TsBubble offer role (K4, `Live`/mood DC-150/153); Start skeleton (K5, StartView + Entry.uss hills/fade skins); scan-frame tokens + TsShowFrame states (K1/K4); camera demo = TsMediaFrame + TsPointLayer, motion tokens for Beat/Hold and Camera.uss pop/rise (K1); EntryPreview picture + glass source (K1/K4); entry type roles (K1, all `--ts-entry-*` font-size rules); TsChipRow for Choose quick chips (exists: next pass); chrome column width token (Main.uss:13 94 %); guide panel height share token (AppShellSettings guidePanel.h).
- Words (item 35), not done this pass (tests compare some English strings; one W4-compiled pass): FilterTrayView:36,67,102-108; SearchOverlayView:106,116; VoiceActivityIndicatorView:28; ViewModeControl:30,35; SelectFilterSearchSettings:38-39.
- Look rows (20/45): `voice.indicator_style` (VoiceActivityIndicatorViewTests + SearchSettingsFieldTests read both styles; forcing mic_text needs those tests changed in W4), plus section E rows.
- Explore `Form = TsTopBar.Large` (top-level page title AT-65/136): kept as a decided form; Explore bare TsListRow waits for the K3 list rule.

## Files changed in W1 + W3 (C2)
- `TileStories/Assets/Framework/AppShell/Runtime/Main/MainScreenHost.cs`
- `TileStories/Assets/Framework/AppShell/Runtime/Main/CardAskOfferView.cs`
- `TileStories/Assets/Framework/AppShell/Runtime/Main/ArPopHost.cs`
- `TileStories/Assets/Framework/AppShell/Runtime/Notices/PackOfferView.cs`
- `TileStories/Assets/Framework/AppShell/Runtime/Onboarding/Screen/EntryPageView.cs`, `ChooseView.cs`, `PrivacyView.cs`, `ConsentView.cs`, `CameraPageView.cs`
- `TileStories/Assets/Framework/Find/Runtime/Screen/Minimap/MinimapView.cs`
- `TileStories/Assets/Framework/Find/Runtime/Screen/Search/SearchOverlayView.cs` (W1 change reverted in W3: net none from C2)
- Note (W2 line 53): the other ~39 C2 files with uncommitted diffs predate this round (U-KIT-ONE-LOOK-CLIENTS); not C2 W1/W3 work.

## Left for W3 / W4
- Shared files: none needed by these 2 changes. W4: compile `AppShell`/`Find` asm; prints of the stop-ask sheet (pair side by side) and search suggestions (dividers now) in 4 looks.

## W3b (after K1-K4 W3; code only, nothing compiled)
Changes:
- `Find/Runtime/Screen/Search/SearchOverlayView.cs:31,61-64,114-115,125` · suggestion rows bare in the `TsPanel` → inside the kit `TsList` (`search-suggestion-list`) again; K1 W3 2 (`TsRoughFrame.GlassOnGlass`/`InsideGlass`) makes a list inside a panel draw no second glass. Refill removes only the `TsListRow` children (TsList keeps its frame child at 0; `Clear()` would drop it). `Suggestions` (TsPanel) and `suggestion-<t>` names kept (SearchUiRulesTests:372).
- `AppShell/Runtime/Explore/Screen/ExploreView.cs:31-33` · bare `TsListRow` in `PageBody` (W2 l.52) → inside a kit `TsList` (`xp-rows`); `xp-cam`, `CameraRow` kept (CameraFlowSceneTests:155,160).
- `AppShell/Runtime/Onboarding/Screen/EntryPageView.cs:101-109` · **DecidedButton check:** it was a second construction path (own `new TsButton(kind)` beside `Button`). Now it is `Button(parent, MainAct, …)` + one of two named faces only, `PositiveFace` / `BoldOutlineFace` (EN-22, AT-109); any other string keeps the act's look. So it only names the EN-22/AT-109 kit kinds: no second version of a kit part, one button-role API (`Act`). Callers `ConsentView.cs:64-65`, `CameraPageView.cs:77,79` pass the named faces. ResultsListView already `TsPanel > TsScroll > TsList`: unchanged, now one glass by K1.
- No `Weight` argument, no `Caps`/`Quiet` on eyebrow/caption, no K1 number token applies to C2 files (grep: none).
Still open (why):
- Notice forms (`Compact/Wide/Stack/Column`, NetworkNoticeView, PackOfferView, PieceResetToastView, StandingPillView): K4 W3 left «TsNotice Look/Compact/Wide/Stack/Column callers» with no named notice parts yet.
- `TsField { Context = "chrome" }` (SearchOverlayView:36): K2 W3 added no default context.
- `EntryPageView.cs:49` `Strip.SetLook(false, false)`: no TsTopBar strip form yet (K4 «SetLook capsule → clients» but no form to call).
- Stop ask sheet form (MainScreenHost:386), TsNavBar rail, points-map form (MinimapView consts 1.5 / .35), entry type roles (`--ts-entry-*`), scan frame states, words (item 35), look rows (section E): no K1-K4 part/token added for them.
- AT-109 is still a provisional box in `app-tab/arquivo/decisions.md:124`; if it is dropped, `BoldOutlineFace` goes and those 3 buttons take `SecondaryAct`.
- W4: compile AppShell/Find; prints: search suggestions (dividers, Playful one glass), Explore row in a list frame (Playful), consent / camera feet unchanged.
