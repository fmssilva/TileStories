# U-KIT-LAYERS · K5 (L5 skeletons + Ui/Screens + Ui/Path + App tab demo pages) · W1 findings
Code only, no compile, no Unity. Checked against acceptance 1-5 and the checklist 6-47. Line numbers are after the edit.

## Changes (file:line, before → kit part used) — 17
1. `Runtime/Ui/Path/PathListView.cs:45` «Path history» panel: raw `VisualElement` + `TsSurface.Wear(Panel, "glass")` → `new TsPanel()` (L1 panel, its default = the one glass; KindOf stays "glass", AppPathSceneTests:893 holds). [1, 2]
2. `Runtime/Ui/Path/PathListView.cs:62` previous-pages group: `TsSurface.Wear(Rows, "card")` = a second glass on the glass panel (glass on glass) → the kit's role for a group inside a panel, `"nested"` (one glass + raised). [6, 3] Screens: path list over every page (AppPath).
3. `Dev/ComponentGallery/ComponentGalleryPages.cs:1044` Read page block: own `.cg-read-block` face (`--ts-glass-sheet`, a paper glass outside its owners) → `TsItemPanel` (the panel the app reads along in, MediaItemPanel). [7, 12, 27]
4. `ComponentGalleryPages.cs:1032` Read page caption: own `.cg-read-cap` face (`--ts-chrome-glass-hero`, a second glass) + on-scrim ink → `TsPanel()` with the kit ink. [6, 9, 33]
5. `ComponentGalleryPages.cs:240` new `OnPage(backdrop, …)`: the wall (glass source) under a `TsScreen` (page = one glass ground), as the app hosts a page. Replaces the opaque `.cg-frame` (`--ts-bg` + hair border) at:
6. `ComponentGalleryPages.cs:334` PageBars «on Opaque» head → `OnPage` (title now «on a page (the one glass ground)»). [6, 8, 26]
7. `ComponentGalleryPages.cs:361, 367` Globals top bar «Page» and lit → `OnPage`. [6, 8, 26]
8. `ComponentGalleryPages.cs:559` States > Empty → `OnPage(…, tall)`. [26]
9. `ComponentGalleryPages.cs:580` Overlays top bar on page → `OnPage`. [26]
10. `ComponentGalleryPages.cs:438-470` Scroll page shots: `El("cg-frame …")` (opaque, no wall) → `Picture(backdrop, …)` (the wall the app's page sits on). [7, 8, 26]
11. `ComponentGalleryPages.cs:409` `Titled(…, surface)`: the `TsPanelBar.Gradient` look argument dropped (3 callers) → `new TsPanelBar(bar, TsPanelBar.Top)` (side only, the kit default surface). [2]
12. `ComponentGalleryPages.cs:646` plain-crop frame: inline `borderTop*Radius = 36` (a look literal the guard regex misses: style initialiser) → `TsMediaFrame.Thumb(crop, "round", false)`. [10]
13. `ComponentGalleryPages.cs:635/697/723`, `ComponentGalleryMarks.cs:134-136,182`: hand margins 8 / 12 / 16 px → USS `.cg-row--gap` (space-2) / `.cg-row--gap-l` (space-4) / the line's own `cg-line` spacing. [14]
14. `ComponentGalleryV11Page.cs:71` hand copy of the home search row (SearchOverlayView + gear + AR + 8 px) → `ComponentGalleryV12Page.HomeSearch` (the one demo builder; names kept, GuideV11GalleryTests holds). [12, 14]
15. `ComponentGalleryV12Page.cs:390-403` HomeSearch: `marginLeft = 8f` → `.cg-home-search > *` (space-2). [14]
16. `ComponentGalleryTimeline.cs:85-89` lane tiles: drawn stand-ins `.cg-tl-tile` (own surface-2 face + radius) → `TsMediaTile` with the wall picture; `ComponentGalleryTimeline.cs:33,48` raw `ScrollView` → `TsScroll` (the kit scroll). [11, 12]
17. `ComponentGallery.uss`: faces removed — `.cg-frame` ×2, `.cg-read-block` ×2, `.cg-read-cap` ×2, `.cg-shot--tall` background, `.cg-tl-tile` face, `.cg-icons > .ts-icon` size + colour (skin override on the kit icon); dead rules (no C# user) removed: `.cg-screen .cg-flow .cg-head .cg-seg .cg-hello .cg-foot .cg-start .cg-start__in` (incl. 2 skin overrides on `.ts-type`) `.cg-dock .cg-consent .cg-bullet .cg-demo__nav`. [6, 9, 26]

## Needed in shared files (W4 close; fixers do not edit them)
- `TestKit/EditMode/Guards/GlobalSkinGuardTests.cs:574-583` `GalleryPaints`: drop `.cg-frame`, `.cg-read-block`, `.cg-read-cap`, `.cg-shot--tall`, `.cg-tl-tile` (the test asserts «named paints the sheet holds no more: drop them» → red until then).
- `TestKit/EditMode/Guards/DemoPageStyleGuardTests.cs:27-32` `UssToday`: same drops + `.cg-icons > .ts-icon`, `.cg-start__in .ts-type`, `.cg-start__in .ts-type--eyebrow, …` (list may only shrink; stays green, cleanup).
- `DemoPageStyleGuardTests.InlineLook` regex only sees `.style.x =`; a `style = { borderTopLeftRadius = … }` initialiser passes (change 12 was such a hit). Recommend: also match `style = \{[^}]*(Color|Radius|Width|opacity|font)`.
- `kit.md` regen not needed (no part added).

## Not fixed: needs a missing kit part, an owner outside K5, or a developer decision
- `ComponentGallery.uss:57-63` + `ComponentGalleryEffects.cs` / `ComponentGalleryMediaControls.cs:136`: the Effects page's stage `.cg-fx-stage` (surface-2 face) and abstract subjects `.cg-fx-subject/-preview/-page/-slide/-picture` (accent/surface faces). Motion props, no kit part shows «a thing moving». Needs: a kit «motion sample» part, or subjects = `TsPanel` on a `Picture` wall. Screens: App tab Effects, Media controls.
- `ComponentGallery.uss:5` `.cg-col` `background-color: var(--ts-bg)`: the gallery column ground (dev chrome, D-1). Every demo part not on a `Picture` sits on this opaque ground, not on a wall → glass parts there show no wall (8, 26). Rec.: every demo row on a wall (`Picture`), the column ground kept only as dev chrome. Developer decision (affects every demo print).
- `ComponentGallery.uss:23` `.cg-icons--navbar > .ts-icon { --icon-stroke: var(--ts-navbar-stroke) }` (`ComponentGalleryIcons.cs:111` «as the app»): restyles plain icons instead of showing the real `TsNavBar` (7, 9). Fix = show a TsNavBar; names `navbar-today` read by icon tests → W4.
- Demo ≠ app, home search row (7, 12): the app builds it by hand in `Find/Runtime/Screen/Search/SearchUIHost.cs:142-152` (C2), the demo copies it in `ComponentGalleryV12Page.HomeSearch`. Needs one builder both call (a kit L5 «home top» or `SearchUIHost.Row`), owner C2 + K5.
- `Runtime/Ui/Screens/PageView.cs:71` `Bar.Surface = TsPanelBar.Page`: a surface option set inside the kit (it also creates the bar's band). `ComponentGalleryPages.cs:361,367` pass the same `TsPanelBar.Page`. Needs K1/K4 (TsPanelBar): one surface, the Page padding as the bar's own default when it carries a TsTopBar; then both lines go. Screens: every PageView page (card full view, Media item).
- `TsPanelBar.Surfaces` (gradient/opaque/glass/over-media/page/auto/floating) all show the one glass now; `ComponentGalleryPages.cs:331-336` «Gradient … Opaque» rows and `TsItemPage.cs:117,284,540,570` (Auto/Floating by state) are surface options by code (13). Owner K1/K4.
- `Runtime/Ui/Components/Page/Page.uss:293-294` (L5 `.ts-item-page__over--world`) restyles the kit caption `.ts-stage__caption` (scrim plate) and `.ts-badge__words` ink from the skeleton (9, 19); `Page.uss:303,326` clear the block's border/radius/background by state. Page.uss is shared with K3/K4 → not edited. Rec.: TsStage gets a «world» caption state.
- Kit-internal look options inside L5 (2, «inside the kit too»): `TsScrollPage.cs:38` overline `Caps`+`LeadRule`, `:50` `TsDots(…, "round") { Pill, Upto }`; `TsItemPage.cs:135,142` `TsChevron(…, Primary)`; `PathLineView.cs:55` `TsTap … look: Shade`; `PathListView.cs:53` `Here { ChosenPlain }`. Each needs its L3/L4 owner to make it the part's default or a role.
- `Path/PathLineView.cs:138` `EndsInEllipsis` cuts the last crumb's words (34) vs «drops whole parts, never cuts a word». Decided crumb behaviour (NB-79..81)? Developer decision.
- `Path/Path.uss:32` `.ts-path__pill` background `--ts-press-shade` (a press-state token used as a face, 19/22); `Path.uss:76-88` `.ts-path-list__here` own border + radius-l on a TsListRow (19, 6: a card look on a list row). Rec.: a TsListRow «current» state in the kit (K2/K3).
- `ComponentGalleryLevel4.cs:253` demo forces `view.Root.ScreenForm = PageForm` on a PageView; the app's PageView keeps Over (TsScrollPage sets Paper). Same face, but demo ≠ app (7). Remove in U-KIT-DEMO-DEDUP.
- Look-argument catalogues on demo pages (~95 sites: Pages 33, V12 25, Marks 12, Levels 11, V11 4, others ≤2): kinds/sizes/forms/weights (`"glass"`, `Minor`, `Weight = "bold"`, `Framed`, `Shape`, `Size`, `TsNotice.Looks` loop). Most are option sheets (allowed only to choose a default); the V11/V12/Levels mockup pages pass them as fixed looks (`Weight = "bold"` V12:78, Levels:168,189,250,264; Marks:117-118) = local type (16). Needs the U-KIT-DEMO-DEDUP pass: one canonical default demo per part + one options sheet.
- Fixed stage numbers (14) kept as mock coordinates (guard: composition): `Level4.cs:169`, `Levels.cs:105,106,181,249`, `Marks.cs:170,300`, `Pages.cs:626,638,642,678,690`, `V11.cs:38`, `V12.cs:72,252,281`. Rec.: `--ts-demo-stage-*` tokens where they are stage sizes.
- `DevTools/Device/DevSettingsPanel.cs:231-233` (not K5) and `ComponentGalleryPages.cs:113` build the Downloads plate as `VisualElement + TsSurface.Wear` → `TsPanel` in both (C2/DevTools).

## Not verified
No compile, no Unity: the OnPage/TsItemPanel/TsScroll swaps need W4's compile and the demo prints (Read, PageBars, Globals, States, Overlays, Timeline, Media pages; empty state height in the tall OnPage shot).

## W3 (after W2-pages audit) — code only, not compiled
Line numbers are after the edit. `G/` = `Services/Dev/ComponentGallery/`, `S/` = `Services/Runtime/Ui/`.

### The 2 wrong W1 changes, corrected
- W1 #2 `S/Path/PathListView.cs:62`: `TsSurface.Wear(Rows, "nested", "m", false)` removed. The rows are a plain `TsList` on the panel's glass, with no arguments and no second face. [2, 6]
- W1 #4 `G/ComponentGalleryPages.cs` (Read caption): `TsPanel` → `new TsBadge(ReadWords, "caption")`, read along on `caption.Text`, as `Guide/Tour/Screen/TourCaption.cs:16` builds the tour caption. [7]

### Unlisted changes the audit found
- `S/Screens/PageView.cs:133`: `TsSurface.Glass(HeadRow)` + `TsSurface.Glass(Page)` (two faces under the band) → `TsSurface.GlassGround(Root, !world)`. On the screen the sheet page is now ONE glass, and its band, row and body sit on it; with K1's nested rule the band draws its effect only. In the world it is clear, on the dock's glass. [6, 3] Screens: card full view, Media item page, every sheet PageView.
- `S/Path/PathLineView.cs:31-42`: Capsule `GlassGround` (flat) → `TsSurface.Wear(this, SurfaceDepth.Raised)` (the one glass + the raised role effect); off → `TsSurface.Bare`. `S/Path/Path.uss:36-37`: `.ts-path--capsule.ts-surf` keeps the pill radius over `.ts-surf`'s radius-l. [3, 6] Screens: card head at Half, takeover, every capsule path.

### W2 (a) misses fixed
- `G/ComponentGalleryPages.cs` `OnPage(backdrop, tall, title, head, body…)`: the page is now built as the app builds one: the wall under `TsScrollPage.Over` (its PageView, head, paper ground and body). Before, it was a TsScreen with the parts placed by hand. Callers: PageBars «a page's head on its page», Globals top bar Page + lit (`h => h.WhereLit = true`), States > Empty (tall), Overlays (`h => h.Form = TsTopBar.Large`). All `TsPanelBar.Page` arguments are gone from the demo. [7, 1, 6]
- PageBars: the bare `TsPanelBar` row «the item page's head over a picture» is dropped (the ItemPage demo shows the real head). The «capsule over a picture» row is back, built as the card builds it: a `TsTopBar` on a `TsTopBar.HostClass` host + `SetLook(false, true)` (CardFlowHeader.Show), path from `DemoPathRouter`. [7, 29]
- Kit page > Surfaces: the three identical panels labelled solid/glass/ink → one `TsPanel` («the one glass») + a `TsPanel("nested")` inside it (the raised effect on its glass). [6, 31]
- Globals `cg-globals-well`: `TsPanel()` → `TsPanel("well")` (the sunk role on the panel's glass). [6, 3]
- Kit page > Buttons: `TsButton("Small","main"){Minor}`, the kinds row (tonal/glass/outline/text), `Labeled("Solid", …)` and `TsIconButton(Play, "main")` → acts by role on the page (`Act = SecondaryAct / QuietAct`, `TsIconButton.MainAct`). The kinds and sizes moved to the new options sheet `ComponentGalleryOptions.Buttons()`. [2, 31]
- `Materials`: the loops over `TsSurface.Kinds` / `TsMaterial.Kinds` sit under the new `ComponentGalleryOptions.Surfaces(…)`. [2, 4]
- `G/ComponentGalleryTemplates.cs`: Full template's `TsPanel` on the page's glass ground → the content goes straight on `PageBody` [6]. Form: `"outline-bold"` / `"main"` → `Act = SecondaryAct` / default [2]. List rows: `TsChevron(Right, Secondary)` → `TsChevron.Glyph(Right)`, as ExploreView:29 does [7, 2]. `SetDiscs("m")` is left for W4, as asked. `BlockCm = _ => 6f` is kept: it stands in for card data (the app reads `DockCmOfFamily`), not a look.
- `G/ComponentGalleryGestures.cs`: `Wear(stage, Sunk)` + `Wear(thing, Raised)` → the stage is the wall (`Picture(backdrop, "cg-tap-stage")`) and the thing is a kit `TsPanel`. `Build(backdrop)` gets the page's wall (Pages:31). `GestureFormsTests:298` calls `Build()` with no wall and still works (the parameter is optional). [2, 6, 12, 8]
- `G/ComponentGalleryV12Page.cs` On tap: a hand `new TsPlaceFloat(...)` → `new OnTapView(words, row, kinds, Balloon(look))`, built as `OnTapHost.Open` does (settings word keys `tap_*`), and its `Float` is placed. [7, 8]
- V12 Parts: `CategoryHex = "#D9822B"` → `KitTheme.Colour(SurfaceRule.Category(3))` (`--ts-surf-category-3`). [3, 10]
- V12 Controls/Media/tools: `Minor` + `"main"`/`"glass"` on Save, Map, Through time ×2, Story order → default / `Act = SecondaryAct`; language row chevron → `TsChevron.Glyph`. [2]
- `G/ComponentGalleryLevels.cs:151,156,170`: Story order ×2 and notice OK: `"glass"`/`"text"` + `Minor` → `Act = SecondaryAct` / `QuietAct` (Tone system kept: it is a role). [2]
- `G/ComponentGalleryMarks.cs` Wash: the hand wash (El + `TsWash` + own mark + `Show(…, 0.2f, 120f)` + `Caps`) → the card's own `OpenSectionView`, mounted as `SectionSheets.Take` mounts it. Its look comes from the card's section data defaults (`CardSectionSettings`: intensity 0.12, depth 120); start, colour and still motion are passed as data; it is inked by `InkLabels`. The `cg-wash__eyebrow` / `cg-wash__mark` classes are kept for CardMarksSceneTests:259-271. [7, 3, 2]
- `G/ComponentGalleryTimeline.cs`: both stages → `Picture(backdrop, "cg-tl-stage")` (on the wall) [8]. The Lanes form (no app user) → new options sheet `ComponentGalleryOptions.Timelines(...)`; names `tl-lanes`/`tl-closed` kept [30].
- `G/ComponentGalleryItemPage.cs:57`: raw `Image` + a hand aspect of 6/5 → the app's `TileStories.Media.PicturePiece`, fitted as `MediaItemPage.Fit` does (`Fit` / `Cover`, height from the piece). The name `demo-picture` is kept (ItemSkeletonSceneTests:92,173). [7, 11]
- `G/ComponentGallery.uss`: no selector targets a `.ts-*` class any more (0 left). The changes:
  - `.cg-cell > .cg-cell__under` (new `ComponentGalleryPages.Under`, used by Pages, Marks and MediaControls Cell).
  - `.cg-icons > *`, `.cg-motif > *:first-child`, `.cg-fx-row > *:first-child`, `.cg-md-head > *:first-child`, `.cg-tap-cell > *:first-child`.
  - `.cg-md-head` takes its own grow, so the `.ts-pageview__row > .cg-md-head` rule is gone.
  - `.cg-wash > .cg-wash__body`, and `.cg-sheet-page .cg-section > .cg-section__title` (Section tags its title).
  - Removed: `.cg-motif-look { --masked-scrim }` (the demo set a kit part's look; no app user of the scrim form; the row now shows the default), `.cg-icons--navbar > .ts-icon { --icon-stroke }` (the strip no longer claims «as the app»), and the `.cg-narrow` duplicate plus its dead `> .ts-media__frame` height. [9, 14]
- `G/ComponentGalleryTapLooks.cs:73`: `Weight = bold/regular` → role `"small-label"` / `"small"` (K1 W3 roles). [16]
- Raw `ScrollView` page roots → `TsScroll` in 13 places (Celebrations, Effects, Gestures, Helpers, Icons, Marks ×2, MediaControls, Pages ×2, Sheet, TapLooks, Timeline). [11]

### Still open after W3 (owner / reason / screens)
- `G/ComponentGalleryV12Page.cs:136-160` Settings and `:244-280` Media: these are placed panels with a hand head row. The app's Settings and Media pages are a sheet PageView + DockHead + SubRowView with live media data, and no app builder takes demo data. Needs a data-free entry on `MediaGalleryPage` / the settings view (Media/AppShell owners) before the demo can call it. Screens: V12 Controls, Media1/2.
- `G/ComponentGalleryTimeline.cs:71`: hand square (`style.height = layout.width`). In the app the shape comes from `MediaTileView` + `GalleryTileRule.Squares` (Media domain). Needs a kit square tile shape on `TsMediaTile` (K4). `.cg-tl-tile` (height thumb-size) stays, now only on the options sheet's lanes.
- `Card/Dev/CardGalleryHarness.cs:68-76` (C1 file): the card demo still has no wall / `TsGlassSource` under it. The harness has no wall picture; it needs a demo wall texture + `new TsGlassSource { Covers = true }` under `Frame` (C1 Dev, needs an asset).
- `kit.md` «no demo page» for PathPage / PathListView: the capsule row now shows `PathLineView`. PathPage is composed by every PageView demo (Level4, Sheet, Templates, the new `OnPage`). A `PathListView` demo needs `DemoPathRouter.List()` to return rows (it returns none), so Open shows nothing. Needs `PathRow` stand-ins (K5, next).
- `ComponentGalleryOptions.Buttons()` holds every kind and size; V12:470-530 and Marks:96,144,281,291 part tables still pass kinds, sizes and shapes outside `Options/` (U-KIT-DEMO-DEDUP).
- `S/Screens/PageView.cs:71` `Bar.Surface = TsPanelBar.Page` (it also creates the band) and `TsItemPage` Auto/Floating stay with K1/K4 (TsPanelBar surfaces).
- `PathLineView` Capsule off → `Bare` leaves the Playful hand frame that `Wear` inserted. Check in W4 prints (Playful, card Half → Full) that no outline stays. If one does, `TsSurface.Bare` should drop the frame (K1).

### Needed in shared files (W4)
- From W1: GlobalSkinGuardTests `GalleryPaints` / DemoPageStyleGuardTests `UssToday`. Also drop `.cg-cell > .ts-type--caption`, `.cg-icons > .ts-icon`, `.cg-icons--navbar > .ts-icon`, `.cg-narrow`, `.cg-motif > .ts-masked`, `.cg-fx-row > .ts-type--caption`, `.ts-pageview__row > .cg-md-head`, `.cg-wash > .ts-type--body`, `.cg-sheet-page .cg-section > .ts-type`, `.cg-tap-cell > .ts-type` from any list that names them.
- Tests to run: AppPathSceneTests (path list rows: no card surface; capsule), ItemSkeletonSceneTests (PicturePiece fit), CardMarksSceneTests (wash via OpenSectionView), TimelineGalleryTests (TsScroll, Picture stage), GestureFormsTests, GuideV11GalleryTests, DemoEqualsAppSceneTests, OneSurfaceSweepTests on the demo pages.

W3 count: 2 wrong W1 changes corrected, 2 unlisted changes fixed, 22 audit misses fixed, 7 left open (owners named above).
