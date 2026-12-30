# U-KIT-LAYERS · W2 audit · pages (K5 + C1) · 29 Dec
Read only, working tree at 20:40-21:00. Format: file:line · item · what · W3 fix · screens.
`S/` = `TileStories/Assets/Framework/Services/`, `G/` = `S/Dev/ComponentGallery/`, `C/` = `TileStories/Assets/Framework/Card/Runtime/`.
Limit: `git diff HEAD` mixes W1 with the earlier, uncommitted U-KIT-ONE-LOOK(-CLIENTS) edits. Rows marked «unlisted» are changes in the tree that no findings file names.

## (a) K5: misses not in U-KIT-LAYERS.K5.md
- S/Runtime/Ui/Screens/PageView.cs:133-134 · 6, 3 · unlisted change: on the screen the sheet page's HeadRow and Page each wear their own one glass (`TsSurface.Glass`), stacked under the SheetHead band glass. That makes 2-3 adjacent glass faces where the page has one · the page is one glass (Page), and the row sits on it with no face of its own; check the seams in prints · card full view, Media item page (every sheet PageView)
- S/Runtime/Ui/Path/PathLineView.cs:30 · 3, 6 · unlisted change: Capsule now `GlassGround` in place of `--ts-surf-raised-n1-face`. The capsule lost its raised effect (flat glass). Raised/sunk is an effect on top of the surface, by role · capsule = the one glass + the raised role effect (K1 role, no argument) · page head path capsule over a picture
- G/ComponentGalleryPages.cs:240-246 · 7, 1 · `OnPage` adds the head and body straight into a `TsScreen`. The app puts the head in `PageHead`/`PageBody` (ExploreView:27, Templates:89), and `AppScreensHost.Ground` keeps its TsScreen empty with pages over it · OnPage fills `screen.PageHead` / `screen.PageBody`, as a client page does · PageBars, Globals, States, Overlays demos
- G/ComponentGalleryPages.cs:334,361,367,580 · 6 · a TsPanelBar top band (TopBand glass) inside the TsScreen glass ground: band glass on ground glass (the app's PageView non-sheet does the same) · K1: the band on a glass ground is the effect only (as the W3 nested rule) · page heads on a page, demo and app
- G/ComponentGalleryPages.cs:331-332 · 7 · «the item page's head over a picture» is a bare `TsPanelBar` (Gradient). The app's item head is TsItemPage's bar, Auto/Floating by state (TsItemPage:117,284) · drop the row (the ItemPage demo shows the real head) or build it through `ComponentGalleryItemPage.Fill` · App tab PageBars
- G/ComponentGalleryPages.cs:327-337 · 29 · the «capsule over a picture» row was dropped, but the app still shows the capsule (TsTopBar.SetLook capsule) · bring it back as the app builds it (TsTopBar over a picture with capsule) · App tab PageBars
- G/ComponentGalleryPages.cs:173-183 · 6, 31 · «Surfaces»: three `new TsPanel()` labelled solid / glass / ink are now identical. `TsPanel("nested")` sits inside one of them (glass on glass until K1 makes nested effect-only) · one default TsPanel + one nested; fix the labels; kinds go to Options/ if they are still offered · App tab Pages > Surfaces
- G/ComponentGalleryPages.cs:369-373 · 6, 3 · `cg-globals-well` went from `TsPanel("well")` to `TsPanel()` inside a TsPanel. The sunk role effect is lost, and it is a second glass in the panel · keep the role `well` (= the sunk effect only over the parent's glass, K1) · Globals filters panel
- G/ComponentGalleryPages.cs:146 · 2 · `TsButton("Small","main"){ Minor = true }` swaps the size argument for another look argument · button role (W3 role rule) or Options/ · Pages > Buttons
- G/ComponentGalleryPages.cs:147 · 31 · `Labeled("Solid", new TsIconButton(Settings))`: the label names a kind the button no longer has · drop it or move the solid kind to Options/ · Pages > Buttons
- G/ComponentGalleryPages.cs:883-899 · 2, 4 · `Materials`: loops over `TsSurface.Kinds` / `TsMaterial.Kinds` on a demo page outside `Options/` (only the options sheet may pass looks) · move it to `ComponentGalleryOptions` · App tab Pages > Materials
- G/ComponentGalleryTemplates.cs:33-39 · 6 · Full template: a `TsPanel` on a `TsScreen(PageForm)`, whose ground is already the one glass: glass on glass · body content straight on `PageBody` (the page is the glass), or nested = effect only · Templates > Full
- G/ComponentGalleryTemplates.cs:67,77,98 · 2, 14 · `TsButton("Not now","outline-bold")` kind, `bar.SetDiscs("m")` size, `BlockCm = _ => 6f` fixed number · role / kit default / dock default · Templates > Form, AR
- G/ComponentGalleryGestures.cs:40,51 · 2, 6, 12 · `TsSurface.Wear(stage, Sunk)` + `Wear(thing, Raised)`: depth look arguments, a raised stand-in glass on a sunk glass, and the «thing» is no kit part · stage = `Picture` wall; thing = the kit part the gesture acts on (TsMediaTile / TsPanel) · App tab Gestures
- G/ComponentGalleryV12Page.cs:136-145 · 6, 7 · Settings: `TsPanel` + `TsPanel("nested")` sub = glass on glass. The app's settings page is not a placed panel · K1 nested = effect; host the real settings view, or the decided mock stays as the print reference only · V12 Controls
- G/ComponentGalleryV12Page.cs:244-260 · 7, 6 · Media: a placed `TsPanel` page + nested filter panel with a hand head row. The app's Media page is a sheet PageView + DockHead row + SubRowView · build it from PageView (sheet) + the Media head as MediaPage does · V12 Media1/Media2
- G/ComponentGalleryV12Page.cs:291-303 · 7, 8 · On tap: builds `TsPlaceFloat` directly. The app builds it through `Wall/OnTap/World/OnTapView.cs:32` (Ramp = RampFor, the UiDocumentContent world host, MinScale) · demo builds `new OnTapView(...)` and shows its `Float` on the world host · V12 OnTap
- G/ComponentGalleryV12Page.cs:314,320 · 3, 10 · `CategoryHex = "#D9822B"`: a colour literal for the balloon category · read the category token (`--ts-surf-category-n`) · V12 Parts balloon
- G/ComponentGalleryV12Page.cs:146-147,253 · 2 · `Minor = true` on Save/Map/Through time (was size "s"): look argument swapped · button role · V12 Controls, Media
- G/ComponentGalleryMediaControls.cs (ctl-pause/ctl-stop) · 2 · `TsIconButton{ Minor = true }` swaps the size argument · kit default / role · Media controls page
- G/ComponentGalleryMarks.cs:258-275 · 7, 3, 2 · Wash: the section wash is built by hand (El paper + `TsSheet.PaperClass` + own mark + `wash.Show(…, 0.2f, 120f, true)`), apart from the card's `SectionSheets`; the 0.2 / 120 numbers repeat the card data (CardConfigData 0.12 / 120); `Caps = true` · one builder both call (kit L4 «section wash» or the card's), numbers → token, no Caps · Marks > Wash
- G/ComponentGalleryTimeline.cs:85-90 + G/ComponentGallery.uss:92 · 9, 14, 30 · lanes: `TsMediaTile` sized by demo USS `.cg-tl-tile` (height thumb-size, margins); the Lanes form has no app user (the app's MediaTimelineView uses Periods + TsMediaGrid) · lanes → Options/ (or K4 decides to keep it); drop `.cg-tl-tile` sizing · Timeline page
- G/ComponentGalleryTimeline.cs:70 · 14, 7 · `tile.style.height = tile.layout.width`: a hand square; the app's tiles take their shape from TsMediaGrid · the grid/tile default shape · Timeline > periods
- G/ComponentGalleryTimeline.cs:28,44 · 8 · the timeline stage `.cg-tl-stage` has no wall under it (in the app it sits on the Media page glass over the wall) · stage = `Picture(backdrop)` · Timeline page
- G/ComponentGalleryItemPage.cs:57 · 7, 11 · the stage picture is a raw `Image`; the app uses `Media/Page/Pieces/PicturePiece` · a kit stage picture piece (K4 TsStage) that both use · ItemPage demo
- G/ComponentGallery.uss:23,36,39,86 + `.cg-cell > .ts-type--caption` (21) · 9 · demo USS targets kit classes (`.ts-icon` margin, `.ts-media__frame` height, `.ts-masked` size, `.ts-pageview__row > …`, `.ts-type--caption` margin) · put the layout on the demo's own wrapper; never select `.ts-*` · Icons, Pages, Marks, Sheet
- G/ComponentGallery.uss:35,80 · 14 · `.cg-narrow` is declared twice (60 % then 50 %) · keep one · Pages narrow shots
- G/ComponentGallery{Celebrations:37,Effects:21,Gestures:23,Helpers:43,Icons:17,Marks:17,47,MediaControls:16,Pages:127,234,Sheet:15,TapLooks:39,Timeline:19}.cs · 11 · raw `ScrollView` page roots where `TsScroll` exists (dev chrome, low) · `TsScroll` · every App tab page
- TileStories/Assets/Framework/Card/Dev/CardGalleryHarness.cs:68-76 · 7, 8 · the card demo hosts PoiCardSheetView on a bare frame with no wall / TsGlassSource, unlike the app · host it over the wall (TsGlassSource), as the app does (owner C1 Dev + K5) · App tab card gallery, every block demo
- proj_guides/domains/app-tab/kit.md:33,45,46 · 7 · L5/L4 parts with no demo page: PathPage, PathLineView, PathListView · K5 adds demo rows that host them as PageView does · App tab
- U-KIT-LAYERS.K5.md «Not fixed» PathLineView:173,183 · stale · already on the `small-label` role in the tree · drop the line · -

## (a) C1: misses not in U-KIT-LAYERS.C1.md
- C/Sheet/Screen/SectionSheets.cs:104 · 6, 21, 26 · each family section sheet is painted with `--ts-family-<k>-glass` (alpha .55, raw backgroundColor through NavTint.Fill, no Seen) under the block's TsVeil frame (BlockFrame:31) and the nested TsPanels, all inside the TsSheet glass: up to 4 glass layers. **Likely cause of the «opaque detail card panels»** · the section sheet becomes the effect only, or no face (K1); NavTint.Fill on the sheet goes · every card section (About, Stories, Media, Visit, Play), 4 looks
- C/Navigation/Screen/CardPagerView.cs:47 · 6 · the page cue is a `new TsPanel` over the card stack, which is already on the sheet glass · effect only (K1/K3 nested rule) · card pages
- C/Sheet/Screen/CardTextView.cs:61 · 6 · the word-definition pop is a `TsPanel` inside a text block inside a TsVeil slot: a 3rd glass · nested = effect only · word definitions in every story text
- C/Sheet/Screen/SectionOpenerView.cs:28-36,64-65 · 12, 13 · the opener's «filled pill» is a bare VisualElement, and the pill and line are filled from C# with the family colour: a second chip/badge · kit TsChip/TsBadge with a family role (K2) · every section opener
- C/Sheet/Screen/CompactRowView.cs:33-44 · 12 · `card-compact`: its own row beside the kit TsListRow · TsListRow (K2/K3) · compact block rows
- C/Blocks/About/HeroWordsOnPicture.cs:110-140 · 12, 37 · a second halo painter: raw Labels `card-hero__halo` mirror the words, and their look rule is now empty (inherited ink). DressWords also sets TsText `On="picture"`, so the subtitle gets 2 halos · drop the halo layer, the kit On=picture owns it; `HaloLabels` is read by tests → W4 · hero in halo mode, 4 looks
- C/Rules/Elements/ElementMotionRule.cs:17-28 · 15 · local motion: reveal 0.36 s, stagger 0.06, rise 16 / slide 24 px, zoom 1.06 / 28 s · kit motion tokens (K1) · story page element entrance, parallax
- C/Elements/CalloutElement.cs:13 · 2 · `TsDivider{Strong=true}` (C1.md lists only PullQuote) · kit default or role · callout bar
- C/Blocks/Media/MediaPreviewView.cs:109,195 · 2 · `tile.Root.Shape = "square"/"big"` · TsMediaTile default/role (K3/K4) · media preview block
- C/Sheet/Screen/CardImage.cs:26 · 2, 12 · `TsMediaFrame{Plain=true}` · TsMediaFrame default (with C1 #12) · every card picture
- C/Audio/Screen/CardMiniFace.cs:83; C/Blocks/Stories/PersonBlockView.cs:28; C/Navigation/Screen/NavBarView.cs:24 · 2 · `TsAvatarButton{Minor=true}`: the size moved from AvatarBadgeRule.S/M to Minor, still a look argument · avatar default/role (K4; W4 note avatar default M) · mini face, person monogram, nav-bar Guide
- C/Blocks/About/HeaderBlockView.cs:122-125 + Media.uss `.card-hero__label` · 9, 14 · own padding on the kit TsBadge · drop it; badge default · split_then_now hero
- C/Navigation/Screen/CardMenuOverlay.cs:57 · 20 / decided · the popover scrim was decided clear (P4.4b: the card shows what a pick changes) and is now the TsVeil default · developer, with prints · Aa settings popover

## (b) W1 change verdicts: K5 (numbers = K5.md change list)
- K5 #1 PathListView.cs:45 `new TsPanel` · OK · KindOf "glass" kept
- K5 #2 PathListView.cs:62 `Wear(Rows,"nested","m",false)` · WRONG · it is still a Wear with kind/size/hand look arguments (`hand:false` drops the Playful frame). «nested» today = glass + raised (TsSurface.KindLook:161), so it is still a 2nd glass on the panel; TsList is already framed · drop the Wear (TsList alone), or the nested role once K1 makes it effect-only · path list
- K5 #3 Pages.cs:1045 Read block → `TsItemPanel` · OK · matches MediaItemPanel (the app reads along on its lines)
- K5 #4 Pages.cs:1033 Read caption → `TsPanel()` · WRONG, visible · the app's captions are `TsBadge("", "caption")` (Guide/Tour/Screen/TourCaption.cs:15, the ink plate AT-147), not a glass panel: demo ≠ app · `new TsBadge(ReadWords, "caption")`, Posed on `badge.Text` · Read page captions
- K5 #5-9 OnPage replaces `.cg-frame` · OK in intent (no opaque frame) · caveat: kids go into the TsScreen, not PageHead/PageBody (see (a))
- K5 #10 Scroll page shots on `Picture` · OK
- K5 #11 `Titled(…)` without Gradient · OK
- K5 #12 plain crop → `TsMediaFrame.Thumb(crop,"round",false)` · OK (a crop demo; the "round" shape is a part option, Options/ later)
- K5 #13, #15 gaps → `.cg-row--gap*` / `.cg-home-search` · OK
- K5 #14 V11 → `V12.HomeSearch` · OK · `v11-search-row`, `v11-gear`, `v11-ar` names are kept (name + "-search-row"), GuideV11GalleryTests:131 holds
- K5 #16 Timeline TsMediaTile + TsScroll · OK, test risk · TsScroll is a ScrollView (TimelineGalleryTests:88 `GetFirstAncestorOfType<ScrollView>` holds), but its Floor/Fade may move the ScrollToLane anchor asserts → W4 run
- K5 #17 USS faces + dead rules removed · OK · no C# user of the dead classes; `cg-frame/read-*/tl-tile/shot--tall` are named only in GlobalSkinGuardTests / DemoPageStyleGuardTests (W4)
- unlisted · G/ComponentGalleryStudy.cs (-303 lines: Recommended, Strongest, Plan, Start, DemoPages…) · OK · no other user; `Variants`/`Run` kept for CardMarksSceneTests:283-295
- unlisted · G/ComponentGalleryPages.cs TsPanel("solid"/"glass"/"ink"/"stage"/"well") → TsPanel() · OK by the rule except `well` (sunk role lost, see (a))

## (b) W1 change verdicts: C1
- C/Elements/ComposedBlockView.cs:62 `new TsFade` · WRONG · with no arguments it sets no `--fade-stops` (Surfaces.uss:266 has none for `.ts-fade`), so the cut fade draws 0 stops and is invisible; the words end hard at the clip · K1 gives `.ts-fade` a default stops token; the caller stays argument-free · every composed block preview
- C/Blocks/About/HeaderBlockView.cs:409-418 DressWords title `display-xl` · WRONG, visible · display-xl is not bold (Type.uss:5): the hero title goes bold → regular. `card-hero--narrow` is still added but styles nothing, and PoiCardHeroSceneTests:124 asserts `--ts-size-hero-narrow` → red · K1: the hero role carries the decided weight and narrow size; W4 test · hero on every place, 4 looks
- C/Blocks/About/PullQuoteBlockView.cs:32; C/Blocks/Visit/TodayMapBlockView.cs:38,48 caption{bold} → `label` · WRONG, visible · label is body size and full ink, so text that was caption size in ink-2 gets bigger · `caption-label` (the strong caption role, TsText.StrongRoles) · pull-quote author, today-map headings
- C/Blocks/About/ActionsBlockView.cs:63; C/Blocks/About/FunFactBlockView.cs:108 · WRONG · the size arguments "s"/"m" became `Minor = !cta` / `Minor = true`: a look argument swapped, not removed · role only (W3 button role) · action pills, fun-fact flip
- C/Elements/LineElement.cs:26 Weight bold dropped · OK by the rule, visible · line titles lose bold → prints W4
- FunFact:104, QuickFacts:44, BlockStackView:567 Caps dropped · OK by the rule, visible · `--ts-eyebrow-caps` is 0 in 2 of 3 theme blocks → prints
- C/Blocks/Community/FeedbackBlockView.cs:50 Quiet dropped on body · OK, visible · ink-2 → ink
- Quiet dropped on caption (17 sites), bold dropped on label (4), QuickFacts `Quiet=!big` · OK · no visible change
- C/Elements/MediaFrame.cs:73,75 · OK · caption a little smaller (body-small → caption)
- HeaderBlockView Then/Now → TsBadge · OK · ThenLabel/NowLabel kept as `.Text`
- PoiCard.uss panel-up 9-slice removed · OK · `panel-up` is still used elsewhere (GuidePanelView, AppLaunchHost, Page.uss), untouched
- PoiCard.uss `.ts-card-time-chip` removed · OK · it is a `name`, not a class (CardTimeChip.cs:12,26); TimeControlSceneTests:108 queries by name
- Media.uss / Components.uss dangling selectors removed · OK · no other users (`--ts-el-page-top-bleed` is now unused in ElementTokens.uss: list as redundant)

## Counts
K5: 30 new misses, 17 W1 changes checked (2 wrong: #2, #4; 1 caveat: #5-9), 2 unlisted changes OK, 2 unlisted changes with a miss (PageView glass, path capsule).
C1: 13 new misses (SectionSheets 4-layer glass the top one), W1: 4 wrong (TsFade, hero display-xl, caption→label, Minor swap), 3 visible-by-rule (prints), the rest OK.
