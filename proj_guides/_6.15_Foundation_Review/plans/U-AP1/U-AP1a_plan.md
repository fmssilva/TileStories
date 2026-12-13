# U-AP1a · O caminho da app — engine · plan (STEP 1, worker, 13 Dec)
Brief `U-AP1_go.md` (read whole). Read: Refresh, `__AI_worker.md`, skills unity-test-run · unity-playmode-fixture · visual-check · editor-rows · round-close; `decisions/navbar.md` whole (live + Rejeitado + AP1/AP1b + 2 dev lines); `media.md` MD-281, 482, 486, 506, 513..523, 539..554; `../U-MD/_ledger.md`; `ap1_caminho_app.html` AP1 §1-§5 + AP1b with prints (`ap1_flow`, `ap1_lines`, `ap1_story_hist`, `ap1_card_link`, `ap1b_page_R`, `ap1b_head_R_root`; measure table); ctx AppShell/Services/Card/Media/Guide (focus per brief).
Architect answers 1-5 (13 Dec) applied below. Code not touched until GO.

## 0. Base (what exists, on disk)
| Piece | Owner · path | Today |
|---|---|---|
| Router rule | `AppShell/Runtime/Rules/Router/RouterRule.cs` | `RouterState {View, Stop, History (screens), Overlays}`; Go (loop erase by `IndexOf`), SheetTo (camera-less close → last screen / Explore), SetOverlay, CloseAll, Top, Back (overlay › sheet › screen) |
| Router | `AppShell/Runtime/Router/AppRouter.cs` | one `RouterState`, `Changed`, `WallPictureOn`; `AppScreens.Boot` → `ScreenRouter.Use` |
| Port | `Services/Runtime/Ui/Screens/ScreenRegistries.cs` `IScreenRouter` (View, Stop, Go, SheetTo, Open, Close, IsOpen, Back); `ScreenRouter.Current` | no Visit/PageReturned/Keep/Crumb/List |
| Back key | `AppScreensHost.Update` (Escape → `Router.Back()`, else background) **and** `PoiCardHost.Update` :458 (Escape → `Sheet.Back()`, `NavBackRule`: full view › card overlay › row › Full→Half→Peek › close) | two owners on one key; the router's "sheet" step only mirrors the stop (nobody applies router stop changes to the sheet) |
| Card open | `SelectionEventBus.Select` → `PoiCardHost.Show(poiId)`; sources: `MarkerSelectable`, `ResultsListView.TapRow`, `MinimapView`, `CardActions.OpenCard`, `PoiCardSheetView.SelectPoi` (a block → another place), `WallShowTargets` (guide), Mini `OpenAudiosCard` | no path |
| Card close | sheet `StopChanged` → `AppScreensHost.OnCardStop` → `Router.SheetTo` | — |
| Takeover | `Card/Runtime/Sheet/Screen/TakeoverView.cs` `_returnTo`/`ReturnsToAPage`/`GoBack`; `CardFullViewOpener.ReturnToThePageOpenNow` (one level: viewer › block page at its scroll); openers: `OpenFullView(block)`, `OpenTakeover(name,…)` from PreviewBlockView, VideoBlockView, PictureViewer, VideoElement | — |
| Media | `Media/Runtime/Service/MediaService.cs`: stack ≤ 4 (`MediaDepthRule`), `Open/Go/Filter/Back/Follow/Close`, events `Opened/Changed/Closed/Followed(from,to,missing)`, per-level `MediaItemState` (MD-545); `AppMediaHost.Compose` | no `Followed` subscriber; no `Return`; no caller of `IMediaPort.Open` outside tests (no Media page skin yet: U-MD6b) |
| Guide | `GuideActions.ShowPath` → `GuideShowDirector.Play` (`Playing`, `Stop`, `Ended`) | no landing mark |
| Fit | `Card/Runtime/Rules/Navigation/PageCrumbFitRule.Widths` (point › section › name) + `PageChromeRuleTests`; `Services/LookKit/FadeEdgeRule` (+ `FadeEdgeRuleTests`) | no `Path` |
| Explore/You | `ExploreView` = head only (list = M2b6); You = screen key | no row opens a card in Unity yet: NB-71 «✕ → Explore» is rule-level only this round |
| Data | `RouterState` "Nothing of it is saved"; `StaticState` entries for `AppScreens`, `ScreenRouter`, `AppShowTargets` | path will live on the `AppRouter` instance |

## 1. Decisions checklist (every ID of the brief)
**navbar.md**
- [x] NB-60 applied: one path, owner `RouterRule`/`AppRouter`; every page owner reports through the port.
- [x] NB-61 applied: a line = a page {screen, address, kind, jump, from, state}; kinds per MD-549.
- [x] NB-62 applied: card sections/dock tabs, Animate, Screen‖Wall, Full, point, carousel item = line state (never `Visit`); router overlays + the card's overlay + the list never lines.
- [x] NB-63 applied: state kept per line (`Keep`) and handed back by `PageReturned`; Media returns paused (`Return` never plays); the card's scroll and stop returned (Q7: AP1 §1, dev 12 Dec; MD-550 superseded), Screen‖Wall not; tour step not returned (nothing kept for it).
- [x] NB-64 applied: bases main/explore/you = line 0 (no address); never a crumb (`Crumb` null on a base).
- [x] NB-65 kept as superseded: root = first page from a base (start rule); the root NAME → NB-79 (`Crumb.Place`).
- [x] NB-66 applied: `start` restarts; a bar switch (`Go`) never touches `History`; ✕ empties.
- [x] NB-67 applied: `BeginGuide/EndGuide`; only the landing is a line (`Jump=guide`); ‹ pops it at once.
- [x] NB-68 N/A: superseded by NB-81 (crumb data always; showing = U-AP1b).
- [x] NB-69 applied (engine): one Back owner; order MD-548 with the page's own inner steps first (see Q1); ‹ placement on the card = U-AP1b.
- [x] NB-70 later block U-AP1b (list UI); engine gives `List()`.
- [x] NB-71 applied: `ClosePath` → line 0's screen; camera-less Main → today's fallback; marker selection untouched (OT-128).
- [x] NB-72 applied: `RouterState.Screens` (renamed) + `History` = lines; pure Visit · Keep · Back line · ReturnTo · ClosePath · Crumb · List · Begin/EndGuide; no `MediaTrailRule`.
- [x] NB-73 applied: port `Visit/Keep/ReturnTo/ClosePath/Crumb/List/BeginGuide/EndGuide/PageReturned`; Media via `AppMediaHost`; Card (`PoiCardHost`, `CardFullViewOpener`/`TakeoverView`); Guide marks the landing; `_returnTo` merged.
- [x] NB-74 applied: address = ShowTarget path (ids); bases = screen keys; names resolved, never stored.
- [x] NB-75 later block U-AP1b (Editor row, MD-553).
- [x] NB-76 applied: `RouterRule.MaxLines = 20`; session memory only (no slice). `RootShare` see Q4.
- [x] NB-77 later block U-AP1b (words).
- [x] NB-78 applied as listed (MD-523 Close empties nothing; `SheetTo` no longer decides with a path; `_returnTo` merged; PageTopBar part → U-AP1b).
- [x] NB-79 applied (data + fit rule): `Crumb` = {BaseScreen, Root, Skipped, Previous, Pages}; `Path` fit; look → U-AP1b.
- [x] NB-80 applied: base = line 0's screen.
- [x] NB-81 later block U-AP1b (always shown; no subtitle to drop: `PageTopBar` has none, MD-554).
- [x] NB-82 later block U-AP1b (words).
- [x] NB-83 applied: the fit fixtures with these numbers (prints → U-AP1b).
- [x] NB-84 applied for the engine (fit order place › previous, base fixed); `PageTopBar`/`Widths` removal → U-AP1b.
- NB-01..20, 50..59, NB-C1..C3: N/A (the bar's look; not touched).
**media.md**
- [x] MD-281 later (U-MD6b, MD-554). [x] MD-482 later (U-MD6b). [x] MD-486 N/A superseded (NB-79..81).
- [x] MD-506 applied: `Return` sets state paused; never starts playback.
- [x] MD-513 later (U-MD15). [x] MD-514 N/A superseded (MD-539). [x] MD-515 data applied (`List`: newest first, here first, «from» per row via `From`); form → MD-540 (U-AP1b).
- [x] MD-516 applied (loop erased, state returned). [x] MD-517 applied (20 lines, root pinned, index 2 leaves; dock pages per NB-62; "empties on leaving the place" → NB-66; ≤ 4 media levels kept: `Return` rebuilds a level no longer in the stack).
- [x] MD-518 applied (names resolved at read; no short-name field). [x] MD-519 kept (record).
- [x] MD-521/522 N/A superseded (router owns it; their good details kept: one line per page, root pinned, 21st drops the oldest after the root, crumb = root/skipped/previous, current never, list newest first).
- [x] MD-523 applied: Followed → Visit link; `Close` empties nothing; metrics stay in Media.
- [x] MD-539 data applied («2 pages = start › previous; previous = start → start only», current never); look → U-AP1b. [x] MD-540/541/542 later U-AP1b. [x] MD-543 applied (session only).
- [x] MD-544 applied (root yields first, ≤ 30 %). [x] MD-545 applied (Media's line state copies PanelScroll, At).
- [x] MD-546 applied (block split). [x] MD-547 applied (Q1 answer 1). [x] MD-548 applied (answer 2). [x] MD-549 applied (answer 3). [x] MD-550 superseded by AP1 §1 (Q7: the stop returns). [x] MD-551 applied.
- [x] MD-552, 553 later U-AP1b. [x] MD-554 later U-MD6b.
**card / detail-card / ontap / layouts**
- [x] CA-01 kept this round (‹ in ⌄'s place = U-AP1b). [x] DC-96 N/A (skin). [x] DC-164/179 applied (the hand's pages are not lines). [x] DC-199 applied (the visitor's Back stops a show first). [x] DC-213 kept (`list_targets` untouched). [x] OT-128 kept (ClosePath never clears the selection). [x] LY-05/09/13/18/19 N/A (LY rounds).

**Good details per screen, oldest round → newest, and where they land**
- *Line model* — MD19: one line per page, the 21st drops the oldest after the root, state per line, loop → return (Android `popUpTo`) → `Visit`. MD-545: PanelScroll + At → Media line state. AP1 §1 table: gallery filter/columns, 360 heading, 3D orbit → Media line state holds `MediaItemState` copy + gallery `Filter` (skins fill the fields later). AP1 flow: carousel item = state → Q3.
- *Crumb* — MD-539: «2 pages = start › previous», «previous = start → start only», current never → `Crumb` tests. MD-544: root ≤ 30 %, cut order root › previous → `Path`. AP1b: base never cut, the place joins «…» when the previous would be left < whole, fade only when cut, NB-83 numbers → `Path` fixtures.
- *List* — MD-515: newest first, «You're here», type · from → `List()` rows carry Kind, Jump, From; MD-540 «Where you started» = the root flag; «Azu showed you» = `Jump == guide`.
- *Back/✕* — AP1 §3: system Back = overlays › stop › line (card inner steps kept, Q1); ✕ → base, marker stays Selected (OT-128); a bar switch keeps the path (card waits at Peek/Mini) → `Go` never touches `History`; Back while the path's page is not on screen (on Explore by the bar) → screens, not lines (guard).
- *Links/missing* — MD-523/488: a missing target is still a line; `Return` reopens it as `Missing`; a place link: `Followed` first, then the card opens (order checked: `Follow` raises `Followed` before `Close`).

## 2. Duplication audit
- Path history: **existe** `RouterState.History` (screens) → becomes `Screens`; `TakeoverView._returnTo` → **merged** (deleted); `MediaService._stack` = Media's level stack (≤ 4, drawing levels, not history) → **kept** (the path holds pages; `Return` re-reads levels). `MediaTrailRule`: never built (grep: none). One home confirmed: `RouterRule`.
- Back key: `AppScreensHost` + `PoiCardHost` → **one** (AppScreensHost; card polls only when no owner declared it, Q2).
- Crumb fit: `PageCrumbFitRule.Widths` (Card) = old 3-part crumb (U-AP1b deletes it) + new `Path` (Q4 home). FadeEdge = `Services/LookKit/FadeEdgeRule` (reused, not copied).
- Names: `ShowTargetRegistry.Resolve(...).Name` (existe) + words for screen keys (existe: `main_bar_wall`, `explore_title`, `main_bar_you`) → **no stored names**.
- Searches: `grep -rn "PathLine\|PageLine\|Visit(\|PageReturned\|Keep(\|Crumb(\|ReturnTo(\|ClosePath\|BeginGuide"` in Framework → nada; `"_returnTo\|ReturnsToAPage\|ReturnToThePageOpenNow"` → TakeoverView, CardFullViewOpener, CardStoryMediaGalleryTests:277; `"\.History\b"` → RouterRule, AppShellFlowTests:41/131, AppShellRouterTests:38, MediaService comment :25; `"escapeKey"` → AppScreensHost, PoiCardHost, 3 Card PlayMode fixtures (real Escape); `"Followed"` subscribers → MediaServiceTests only.

## 3. Steps
**Step 1 · RouterRule (pure) + `AppShellPathTests`**
- WHAT: rename `History` → `Screens` (RouterRule Go/SheetTo/Back, AppShellRouterTests :38, AppShellFlowTests :41/:131; same expected strings). Add `PathLine`, `PathCrumb`, `History`, `GuideAt`, `MaxLines = 20`, jumps `link|guide|place`, and `Visit · Keep · BackLine (inside Back) · ReturnTo · ClosePath · Crumb · List · BeginGuide · EndGuide` per the brief's shapes.
- Rules as built: Visit (start or empty → `[base(View if base else Main), page]`; while `GuideAt ≥ 0` `start` is ignored and lines above `GuideAt` are replaced by the newest, `Jump = guide`; an address already a line → truncate to it, its state replaced when given; same as last → no change; else append `{Screen = View, From = last.Address}`; pages > 20 → remove index 2). Back (MD-548): overlays › [path open and `View == last.Screen`] pages ≥ 2 → one line (change `Kind="page"`, `Back=true`), else root → `ClosePath` › [no path] today's sheet step › `Screens`. `ClosePath`: `History` empty, `Stop = Closed`, `View = line 0's Screen` (Main without the picture → last screen, else Explore). `SheetTo(Closed)` decides the screen only with no path. `Go(reset)` clears both.
- WHERE: `AppShell/Runtime/Rules/Router/RouterRule.cs`; test `AppShell/Tests/EditMode/AppShellPathTests.cs` (namespace `TileStories.Editor.Tests`).
- existe: `RouterRule` (extend). nada encontrado: page lines (searches §2).
- Planted break: `Visit` appends a returning page instead of truncating → `Visit_APageAlreadyInThePath_ErasesTheLoop…` red; restore (switch file in `Temp/`, one compile).
**Step 2 · Port + AppRouter**
- `IScreenRouter` + `Visit(address, kind, jump = "", start = false, state = null)`, `Keep(address, state)`, `bool ReturnTo(address)`, `ClosePath()`, `PathCrumbNames Crumb()`, `IReadOnlyList<PathRow> List()`, `BeginGuide()`, `EndGuide()`, `bool OwnsBackKey { get; }` (Q2), `event Action<string, object> PageReturned`. `PathCrumbNames {Base, Place, Skipped, Previous, Pages}`, `PathRow {Address, Name, Kind, Jump, From, Here, Start}` in `Services/Runtime/Ui/Screens/` (beside the port).
- `AppRouter`: raises `PageReturned(address, state)` after a line Back, `ReturnTo`, and a `Visit` loop erase (other owners close pages above); `PageReturned("", null)` after `ClosePath` (every owner closes its pages). `NameOf` = `AppShowTargets.Current.Resolve(address)` last node's Name; a screen key → its word (`main_bar_wall`, `explore_title`, `main_bar_you`); the place = the root address's `poi:` node, else the root page's title. `InnerBack` hook (Func<bool>) asked after overlays, before the rule's line step (Q1). Path per instance (never static).
- existe: `IScreenRouter`, `AppRouter`, `ShowTargetRegistry`. Tests: `AppRouterTests` + `PageReturned`/`Crumb`/`List` names cases.
**Step 3 · ✕ and close**
- `AppScreensHost.OnCardStop(Closed)` → `ClosePath()` when the path's root is a card line (every close route: ✕ after its confirm, Back at Peek, tap outside); the ✕ keeps `RequestClose` (guide-talking confirm). Q5. `PoiCardSheetView.CloseButton` unchanged.
- Changed tests: only cases asserting «a card opened from Explore with the camera closes to the wall» (grep found none: Explore rows don't open cards yet) → expect 0; any other changed result = stop.
**Step 4 · Media**
- `MediaService.Return(address, MediaLineState state)`: shows the level at that address (pops above it) or rebuilds it when the stack no longer holds it (≤ 4, MD-517/101), sets its `MediaItemState` copy + gallery `Filter`, `Missing` reopened for a missing target; never plays (MD-506); raises `Changed`, never `Followed`. `MediaLineState {Item, Page (copy), Filter}` + `MediaItemState.Copy()` in `Media/Runtime/Service/MediaState.cs`.
- `AppMediaHost`: `Opened` → `Visit(address, gallery|item)`; `Followed(from,to,missing)` → `Visit(to, item|card, link)`; `Changed` → `Keep(address, MediaLineState)` (+ carousel, Q3); `PageReturned(a, s)`: a media address → `Return`, `""` or a non-media address not above → `Close()` (empties nothing in the router). Address (MD-549): item `<subject>/m:<id>` (subject `poi:<id>` or `w:<id>`); gallery = origin path's `…/b:<key>` if it has one, else `poi:<id>/s:media`, else `w:<id>`.
- existe: `MediaService` events, `MediaOrigin.Path`, `ShowTarget` prefixes. Tests: `MediaServiceTests` + `Return_*` (level shown, state set, paused, no Followed, rebuild beyond 4, missing); old cases unchanged.
**Step 5 · Card**
- Root line: `PoiCardHost.Show(poiId)` → `Visit("poi:<id>", "card", start: true)` unless the last line is already that address (an opener visited first). Openers inside a page visit first: `PoiCardSheetView.SelectPoi` → `Keep(card)` + `Visit(poi:<b>, card, place)`; Media's place link → `Followed` (step 4) before the card opens.
- `Keep("poi:<id>", CardPageState {Section, Scroll})` before a page opens from the card (`CardFullViewOpener.OpenPages`, `SelectPoi`). `PageReturned(poi:<id>)` → select it if another place shows, close the takeover, restore section + scroll (stop, Screen‖Wall not returned).
- Takeover: `CardFullViewOpener` visits `poi:<id>/b:<block>` (block) / `poi:<id>/b:<block>/m:<page>` (viewer; `OpenTakeover` callers pass the block key — 4 callers); sibling swipe = state (address follows, Q3). `TakeoverView.GoBack` → `ScreenRouter.Current.Back()` when the router's last line is its address, else closes (dev scenes, EditMode: as today without a return). `_returnTo`, `ReturnsToAPage`, `ReturnToThePageOpenNow` deleted; `PageReturned(block page, {Scroll})` → `OpenFullView(block)` + `ReturnTo(offset)`.
- One Back key: `PoiCardHost` polls Escape only when `ScreenRouter.Current?.OwnsBackKey != true`; `AppScreensHost` declares it. Card inner steps for the router: `PoiCardSheetView.InnerBack()` = `NavBackRule` without CloseFullView (a line) and, for a non-root card, without CloseCard (a line back); `Back()` unchanged for no-router callers (EditMode `BlockFullViewTests`, `FullViewSiblingsSheetTests`, `PageChromeSheetTests` stay as they are).
- existe: `NavBackRule`, `CardFullViewOpener`, `SelectionEventBus`.
**Step 6 · Guide**
- `GuideShowDirector.Play` → `BeginGuide`; `Finish` (shown, stop, replaced) → `EndGuide`; `ShowPath` without a director wraps its reaches. DC-199: `AppScreensHost`'s Back stops a playing show first (`Shows.Stop()` → `EndGuide`), then Back runs.
**Step 7 · `Path` fit + NB-83 fixtures** (home per Q4)
- `Path(base, place, previous, ellipsis, separator, available, hasSkipped, rootShare = 0.30)` → {Base (never cut), Place (whole · ≤ 30 % · 0 joins «…»), Previous (whole · cut, Fades), Ellipsis}. Order: all whole › place = min(P, 30 %) when the previous then fits whole › place joins «…», previous takes the rest (fades only when cut). Previous = root → place only.
**Step 8 · run** (§4) and copy the XML.

## 4. Tests (feature tier; no CORE, no FULL)
- **EditMode new:** `TileStories.Editor.Tests.AppShellPathTests` (the 15 brief cases + guide-in-same-page = no line, Back on a base with a path open → screens, Visit while GuideAt ignores start); `PathCrumbFitRuleTests` (or `PageChromeRuleTests` + cases, Q4): all whole; place ≤ 30 %; place joins «…»; previous fades; base never cut; NB-83 (202 pt line, Home 38, place 61, previous R 82 vs A 58, the 11 pt case joins «…»); `MediaServiceTests` + `Return_*`; `AppRouterTests` + port cases.
- **EditMode changed (same expected values):** `AppShellRouterTests`, `AppShellFlowTests` (rename).
- **EditMode unchanged, green:** `SheetStopRuleTests`, `CardFlowRuleTests`, `NavBackRuleTests`, `CardFullViewOpenerTests`, `BlockFullViewTests`, `FullViewSiblingsSheetTests`, `PageChromeSheetTests`, `PageChromeRuleTests`, `MediaShowTargetsTests`, `ShowNearestTests`; guards `RulePurityTests`, `AssemblyLevelTests`, `StaticStateGuardTests`, `DomainShapeTests`.
- **PlayMode neighbours** (`test_names`, split ≤ 15 min): AppShell `CardFlowSceneTests`, `ShowPathSceneTests`, `GuideShowSceneTests`; Card `PoiCardNavBarSceneTests`, `PoiCardNavSceneTests` (real Escape), `PoiCardLayoutSceneTests` (real Escape), `PoiCardFullViewSiblingsSceneTests` (real Escape), `PoiCardPageChromeSceneTests`, `PoiCardExpandableSceneTests`, `PoiCardStorySceneTests`, `PoiCardVideoSceneTests`, `PoiCardModel3DSceneTests`, `PoiCardPanoramaSceneTests`, `PoiCardTapZoomTests`, `CardStoryMediaGalleryTests` (the `returnTo` case :277), `CardStoryGalleryTests`, `CardVideoGalleryTests`, `ModelTurntableGalleryTests`, `PanoramaGalleryTests`; `CardGalleryTests` only its takeover-Back cases by `group_names` (whole fixture ~27 min, Q6); Media `MediaServiceSceneTests`.
- **Changed by the merge:** `CardStoryMediaGalleryTests.ARealTapOnAPicture_OpensTheViewer_AndBackReturnsToThePageAtItsScroll` — `ReturnsToAPage` goes; asserts the viewer is a line above the page (`ScreenRouter.Current.List()`) and Back returns to the page at its scroll (through `PageReturned`).
- Planted break: step 1 (loop) seen red once, restored, green.
- Run: heavy lock + ≥ 1.5 GB; Unity up > 12 h → restart first; Preflight; Editor-log watcher on `[TestRun] ended`; copy `TestResults.xml` per run to scratch.

## 5. Walk (pixel-free round; U-AP1b prints)
Nothing on screen changes (Explore rows don't open cards yet). Checks by Play Mode `execute_code` on LivingRoom, logged, no captures: 1 marker → card: `History` = [main, poi:x]; 2 a block's full view → +1 line, viewer → +1; ‹ (real tap) → page at its scroll, then card; 3 Escape at Full → Half → Peek → closed, path empty, marker selection as today; 4 a guide show of another block while a page is open → one `guide` line; Back during a show stops it first; 5 a bar switch to Explore keeps the path. Each answered yes/no in the report.

## 6. Five answers
- Replaces/sits beside: `RouterState.History` → renamed `Screens` (migrated); `TakeoverView._returnTo` + `ReturnsToAPage` + `ReturnToThePageOpenNow` (deleted, merged into lines); `PoiCardHost` Escape poll (kept only as the no-owner fallback); `MediaService.Close` "empties a trail" (none existed: nothing); `SheetTo` camera-less branch (kept with no path; `ClosePath` with one).
- Ambiguous: Back order vs the card's inner steps (Q1); two Back calls on one key (Q2); carousel/sibling = state but the address names the item (Q3); `Path`'s home (Q4); ✕ trigger point (Q5).
- First seen at default: nothing visible; the system Back and ‹ behave as today on the card and its pages.
- Not testable here: NB-71 ✕ → Explore on a real Explore row (no row yet: rule test only); Media `Return` on a drawn page (no Media page skin until U-MD6b: service-level only).
- Missing: Explore/You rows (M2b6), Media pages (U-MD6b), Stories/Games pages (their blocks).

## 7. Questions (GO 13 Dec: Q1-Q6 yes, Q7 no)
- **Q1 · Back and the card's own steps.** Back walks back through what is open. The brief's order (MD-548) has no place for the card's own steps (its menu, an open row, Full → Half → Peek), which `NavBackRule` does today and 3 real-Escape fixtures pin. Options: (a) router order only (the card closes from Full in one press: those tests change, NB-69 «degrau» lost); (b) **rec.** the page's inner steps between overlays and the line (`AppRouter.InnerBack`, asked only when the card is the shown line): Full → Half → Peek → [root: the card's own close with its guide-talking confirm → `ClosePath`; non-root: one line back]. Matches NB-69 «sobreposições, degrau, linha».
- **Q2 · One key owner.** The brief has both hosts call `Router.Back()` — that is two Backs per press. Rec.: `AppScreensHost` is the only Escape reader when it exists (`IScreenRouter.OwnsBackKey`); `PoiCardHost` keeps `Sheet.Back()` only where no owner declared it (dev scenes, the card harness). No new static.
- **Q3 · Carousel and sibling pages.** Moving to the next item (Media carousel) or the next sibling page (takeover chips/swipe) is state of the same line (NB-62, AP1 flow print), but the line's address names the item. Rec.: the line stays one line and its address follows the item shown (`Keep(address, state, now: newAddress)`), so the crumb and the list name what the visitor last saw (MD-518). Alternative: address fixed at the first item, item in the state (the crumb names an item the visitor left).
- **Q4 · Where `Path` lives.** The brief puts it in Card's `PageCrumbFitRule`, but Media (L7, below Card) draws the item page's head in U-MD6b and needs the same rule. Rec.: a pure `PathCrumbFitRule` in `Services/LookKit/` beside `FadeEdgeRule`, holding `RootShare = 0.30` (the drawing constant; `RouterRule` keeps `MaxLines` only, small refinement of NB-76); tests `PathCrumbFitRuleTests` in `Services/Tests/EditMode`. Card's `Widths` stays until U-AP1b removes it.
- **Q5 · Where ✕ empties the path.** Rec.: at the card's close, whatever closed it (`AppScreensHost.OnCardStop(Closed)` with a card root), so ✕, Back at Peek and a tap outside all end the path once; the ✕ keeps its guide-talking confirm. Risk checked at build: a link to another place must not pass through Closed (`PoiCardHost.Show` rebinds without closing: verified by a PlayMode neighbour).
- **Q6 · `CardGalleryTests` (~27 min).** Rec.: only its takeover-Back cases by `group_names`; the whole fixture waits for the next FULL.
- **Q7 · Card stop on return.** AP1 §1's table said the card's stop (Peek/Half/Full) returns; MD-550 and the brief say it does not. Rec.: MD-550 (the sheet's stop is one app-wide value); noted, not built. **Architect: NO** — the developer accepted the AP1 §1 table: the stop comes back, kept in the line's state (`CardPageState.Stop`); MD-550 marked superseded.

## 8. Files (as built)
Changed: `AppShell/Runtime/Rules/Router/RouterRule.cs`, `AppShell/Runtime/Router/AppRouter.cs`, `AppShell/Runtime/Router/AppScreensHost.cs`, `AppShell/Runtime/AppMediaHost.cs` (+ `MediaPathLink`: the one place naming Media for the path), `Services/Runtime/Ui/Screens/ScreenRegistries.cs` (port + `PathCrumbNames`, `PathJump`, `PathRow`), `Media/Runtime/Service/MediaService.cs`, `Media/Runtime/Service/MediaState.cs`, `Card/Runtime/Sheet/Screen/PoiCardHost.cs`, `PoiCardSheetView.cs`, `TakeoverView.cs`, `CardFullViewOpener.cs`, `Guide/Runtime/Show/GuideShowDirector.cs`, `Guide/Runtime/Tour/GuideActions.cs`; tests `AppShellRouterTests.cs`, `AppShellFlowTests.cs`, `AppRouterTests.cs`, `MediaServiceTests.cs`, `CardStoryMediaGalleryTests.cs`.
Added: `Card/Runtime/Sheet/Screen/CardPath.cs` (the card's lines: state, PageReturned), `Media/Runtime/Rules/MediaAddressRule.cs` (MD-549), `Services/LookKit/PathCrumbFitRule.cs` (Q4), `AppShell/Tests/EditMode/AppShellPathTests.cs`, `Services/Tests/EditMode/PathCrumbFitRuleTests.cs`; decision lines NB-85..88 (`decisions/navbar.md`), MD-550 marked (`decisions/media.md`).
Not touched: `CardMiniFace.cs`, `LivingRoomDevSwitches.json`, `TileStories.slnx`, `.claude/settings.local.json`.
