# U-KIT-LAYERS-2 · slice C2 (AppShell, Find, Guide) · code only
## Status (newest on top)
- 30 Dec · wave 3 done: K2 doors swapped, DemoEqualsApp CardSide AsTheApp + best_of part (§F); Guide + Find 0 errors; AppShell blocked by Card (C1 SetLook callers) · next: builder close
- 30 Dec · wave 2 done: kit roles from K1/K2 swapped (§D); AppShell, Find, Guide compile 0 errors · next: builder close
- 30 Dec · done: C2-owned lines fixed, AppShell/Find/Guide compile 0 errors (compile.py per asm); the rest waits for the kit roles below · next: client swap once K0-K2 land (builder)
- 30 Dec · started: reading audit-clients AppShell 1-15, Find 1-6, Guide 1-8 + doubtfuls
- 30 Dec · done: Find 6 (words → Find.words.json), AppShell 6 (one band picture: CameraPageView.BandPicture), Guide 2 (guide-* names) · next: AppShell 1-15, Find 1-5, Guide 1,3-8

## A. Fixed in C2 (code only, compiled per assembly, no Unity)
- Find 6: `Filter/FilterTrayView.cs:36` «Clear filters» / «Clear every filter» and `Search/VoiceActivityIndicatorView.cs:28` «Voice search in progress» → words `find_clear_filters`, `find_clear_filters_name`, `find_listening` in `Find/Runtime/Words/Find.words.json` (en + pt). `ListenBarLabel` is now a static property (was const; only tooltip + one test read it).
- AppShell 6: the look page's preview no longer re-makes the camera band picture: `CameraPageView.BandPicture(picture)` (class `cam-view__pic`, the one rule in Camera.uss) is called by `EntryPreview`; `.chs-pv__pic` rule and EntryPreview's `Part` helper deleted. KitUseAllowances G-C row for EntryPreview.cs removed (0 now; kit_lint asked for it).
- AppShell 3: `CardAskOfferView.cs:84` inline `maxWidth = 80%` deleted → TsBubble's own `--ts-bubble-max-width` (85 %). Print needed: card ask offer.
- Guide 2: `ts-guide-root`, `ts-guide-cap`, `ts-guide-cap-plate`, `ts-guide-cap-text` → `guide-*` (GuideTourHost.cs, TourCaption.cs/.uss); no test or tool used the old names.
- Doubtfuls resolved by kit_lint ROLE_KEYS (no change): ExploreView `Form = TsTopBar.Large` (TsTopBar form = where the bar sits); GuidePanelView `TsBubble(…, "none")` (TsBubble tail = where the speaker is).

## B. Needs K0 (shared files)
- kit_lint baseline: `TourCaption.uss: .guide-cap`, `.guide-root (domain USS block)` = the renamed `ts-guide-*` (kit_lint §9 now sees them; same case as C3's `time-control*`).

## C. Waiting on a kit role (owner slice in brackets); the client change once it lands
- AppShell 1 / Find 5 [K0/K2]: `MainScreenHost.cs:466` and `SearchUIHost.cs:146-147` put `TsSurface.OverWorldClass` (+ `TsTopBar.SearchWorldClass`) on their rows. Ask: TsScreen OverForm (or TsTopBar.WearSearch) marks its parts over the world itself; then both lines go.
- AppShell 2 [K2]: rail = `TsNavBar` rail form (rotations, row direction, margins, HiFace display in MainScreenHost.cs:236-256, 482-485).
- AppShell 4 [K1]: one bar-width share token for `Main.uss:13` and `ArStatus.uss:4` `width: 94%`.
- AppShell 5, 7-12 [K5 + K1]: entry skeleton (camera/choose/entry geometry, entrance motion, entry type roles for `--ts-entry-*` font sizes, `-unity-text-align` on `.ts-type`, Playful hills, rules on kit classes). Too wide for a client slice: the onboarding pages become the entry skeleton's.
- AppShell 13 [K2]: TsShowFrame scan states (rest faint / out / lock) + timers; then ScanFrameView and `Camera.uss:96-104` go. AppShell 14 [K1 motion]: a kit demo stepper for CameraPageView `Every(Beat)`.
- AppShell 15 [K2]: TsNotice stacked form (Notices.uss:13 targets `.ts-message--wide`).
- Find 1-3 [K2 + Markers]: minimap dots = `TsStatusDot("point")` with On = chosen and a kit «faded» state; dot/tap px are Editor data (`minimap.dot_size_px`, tests SearchSettingsFieldTests:351-362) — keep until the Search + Filters plan decides them.
- Find 4 [K2]: TsEmptyState always shows the «soon» pill; no-results needs a form without the pill (title/line + one action). Then ResultsListView:39-44 uses it (names `results-empty*`, `results-relax` kept).
- Guide 1 [K5]: `TourCaption.uss:16 bottom: 180px` → the skeleton's live dock room. Guide 3 [K1 TsChip]: ellipsis on `.ts-chip__words`. Guide 4 [K5]: panel head part (U-KIT-SKELETONS). Guide 5-6 [K1 motion]: Azu follow / jump tweens. Guide 7-8 [K1]: tokens for Azu box 76 x 88, gaps 6/4/12/4, PillFrom 24 (pure rules read in EditMode: the token must be readable there).
- Found, not in the audit: `GuidePanelView.cs:274 bubble.Flat = true` is a look member set by the page [K2]: a TsBubble «thread» role (in a conversation: flat face, no tail) would take it.

## D. Wave 2: swapped to the K1/K2 roles
- Guide `GuidePanelView.cs:274` `bubble.Flat = true` → `bubble.Thread = true` (TsBubble.Thread); `:53` `TsText("eyebrow") { Caps, Gold }` → role `"gold-eyebrow"`.
- Guide `GuidePanel.uss:20` ellipsis on `.ts-chip__words` deleted (the kit chip now ellipsizes inside a max width; `:19 max-width: 100%` stays).
- Find `SearchUIHost.cs:146-147` → `TsTopBar.WearSearchOverWorld(row)`.
- Find `ResultsListView.cs:39-44` → `TsEmptyState("", "") { Soon = false }`, the message is its Title, `results-relax` in its Actions (names `results-empty`, `results-relax` and the EmptyMessage/EmptyShown/RelaxText API kept; `results-empty-message` gone, no reader).
- AppShell `Notices.uss:13` deleted (the kit's `.ts-message--wide` stretches already).
- AppShell `CameraPageView.cs` demo loop (`Beat`, `Hold`, StartDemo/Step, `Every(Beat)`) → `TsClock.Steps(this, 4, SetBeat)`; Stop on detach.
- Guide `AzuOnCardView.cs:31,82`, `MascotJumpView.cs:14,34` own FrameMs → `TsClock.Tick`; `GuideCapsule.cs:15,27` own 60 ms → `TsClock.Tick(…, paint: true)` (the kit paint clock, 33 ms: the talk level reads a little more often).
- AppShell `PackOfferView.cs:73-75` → `AddAction(words, download, TsButton.MainAct)` (the act through the new parameter).

## E. Still listed (not swapped)
- `EntryPageView.cs:49 Strip.SetLook(false, false)`: the kit has no `TsTopBar.ShowTitle` yet (only Card's TakeoverView wraps SetLook) → swap when K2 lands it.
- `MainScreenHost.cs:466` `_foot` OverWorld: no kit foot slot (K2 proposal: TsScreen dock/foot slot).
- K0 token asks (K1 table): `--ts-bar-width-share` (AppShell 4), Azu box/gaps (Guide 7), `--ts-guide-pill-from` (Guide 8), `--ts-azu-carried-scale` + mascot jump shape (Guide 5-6 numbers), `--ts-duration-demo-*` (TsClock).
- MascotJumpView jump/fade: still its own pose maths on the kit tick; `TsClock.Tween` swap waits for the jump tokens (one change with them).
- Deferred to U-KIT-SKELETONS: nav bar rail (AppShell 2), ShowFrame scan states (AppShell 13), entry skeleton (AppShell 5, 7-12), caption above the live dock (Guide 1), guide panel head (Guide 4). Minimap dots (Find 1-3): the Search plan.
- Prints at close: card ask offer (bubble 85 %), camera + look page band, search no-results (now TsEmptyState), guide panel thread bubbles, pack offer toast.

## F. Wave 3
- `EntryPageView.cs:49` `Strip.SetLook(false, false)` → `Strip.ShowTitle(false)`.
- `MainScreenHost.cs:464-466` hand-made foot + `OverWorldClass` → `TsScreen.WorldFoot("main-foot")` + `FootClass`.
- `GuidePanelView` constructor: `Floating = place != GuidePanelPlace.Mini` (TsPanel.Floating, the chrome-over-content role c; Card and Floating places).
- Camera page's card: `EntryPageView` panel-kind body `new TsPanel { Floating = true }` (the panel kind is only the camera page).
- `AppShell/Tests/PlayMode/DemoEqualsAppSceneTests.cs`: CardSide sets `_cards.AsTheApp = true` before `ShowPoi`; new part `best_of` (in `Parts`): demo `Page.Media` → `cg-best-of-best_of`; app → the painting card's `card-media-preview--best_of` (scrolled into view). If the painting card's preview is not the best_of variant, the part reads «not read (app)»: check at the close.
- Kept, with reason:
  - `EntryPageView.DecidedButton` `b.Kind = face` («positive», «outline-bold»): no act exists for these faces (acts: main / secondary / quiet / cta); decided faces EN-22, AT-109 (audit «Allowed»). Waits for a kit act per face or his call.
  - `SearchOverlayView.cs:37` `Context = "chrome"` NOT dropped: TsField has no host-context door (only TsIconButton takes its field host's context, K1); its default is «content», so dropping it would change the search bar's face. Context is a ROLE_KEY (where it sits). Needs a K1 door (e.g. TsTopBar.WearSearch sets the field's chrome context) before it goes.
- Compile: Guide 0, Find 0. AppShell does not build yet: Card still calls the removed `SetLook` (`CardFlowHeader.cs:61`, `TakeoverView.cs:99`, C1); no error in AppShell's own files was reported.
