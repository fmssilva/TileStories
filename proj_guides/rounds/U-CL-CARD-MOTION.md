# U-CL-CARD-MOTION · card (client) · ‹ through the app path; Reduce Motion only from UiMotion
Size: M
Stage: build
Base: 657c87ea7
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Screens/PathPage.cs; TileStories/Assets/Framework/Services/Tests/EditMode/PathPageTests.cs; TileStories/Assets/Framework/Services/Runtime/Rules/Motion/GlideToRule.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/SheetStopRule.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs; TileStories/Assets/Framework/TestKit/PlayMode/SearchSceneFixture.cs; TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/AppShell/Runtime/AppMediaHost.cs; TileStories/Assets/Framework/Services/Runtime/Navigation/ScreenRegistries.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Screens/PathPage.cs; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/TestKit/PlayMode/VisitorMotion.cs; tools/notes/TestKit.tsv; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/Data/defaults_pinned.json; TileStories/Assets/Framework/Media/Runtime/Page/*; TileStories/Assets/Framework/AppShell/Runtime/Router/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/Services/Runtime/Ui/Path/*; TileStories/Assets/Framework/Services/Runtime/Ui/Motion/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/PoiEditor/*; tools/kit_lint.baseline; TestEvidence/rounds/U-CL-CARD-MOTION/*; proj_guides/domains/app-tab/_app-tab.md; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/kit_use_audit.md; proj_guides/BOARD.md
Model: Opus, medium

Goal: The card's ‹ and Escape go through the app's path. `PathPage.BackInsideHere` closes the card's inner things first, then the card. There is no card-only Back chain left. Every card motion asks `UiMotion.Of` whether to move, the same as every other page, so the visitor's single Reduce Motion choice reaches the card. The card's page turns use the kit's paged glide.
Replaces:
- `CardInnerBack` in AppScreensHost, the card's Escape read, and the NavBackRule → Takeover.GoBack chain (deleted).
- The card's own ReduceMotion flag in 14 files and in MediaGalleryPage, fed by the wall data (deleted; UiMotion.Of).
- CardPagerView's own page-turn settle timer and inset poll (→ the TsScroll paged glide; kit option if missing).
- The PoiEditor Detail Card «reduce motion» row and its EditorIndex entry: deleted, or turned into a link to the one Motion row. The plan decides which.
- The wall data's card reduce-motion field: removed, or read once as a wall default into UiMotion. The plan decides which. Old JSON must still load.
Out:
- the card's look;
- the TsSheet stops form from U-CL-CARD-SHEET;
- the motion levels Full, Calm and Reduced, as UiMotion defines them;
- every Back result the visitor sees today (same page after each ‹; only the owner changes).

## Pack
- Decisions in force:
  - Reduce Motion has one source, UiMotion (U-KIT-MOTION-1). The Card's switch moved to the wall's motion level (decided 22 Dec), and visitors change it in Settings.
  - Back: ‹ closes inner things first (PathPage.BackInsideHere).
  - The router owns the path; pages never read Escape.
- Audit rows: C2, C4, C6 and M1 in `proj_guides/domains/app-tab/kit_use_audit.md`. Also take over the §10 and §12 baseline lines that U-CL-CARD-SHEET re-labelled to this round.
- Owners: the router (`AppShell/Runtime/Router/AppScreensHost.cs`) and PathPage (`Services/Runtime/Ui/Path`); UiMotion; TsScroll; the PoiEditor Detail Card rows; CardConfigData.
- Restrictions:
  - The kit's Back and motion rules stay one owner each. A card need the kit lacks goes in as a kit option first.
  - Each file you touch is cleaned whole, or gets a `Baseline: kept` line naming its round.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | navigation | Back from each inner card state (a section open, full view, takeover, menu) gives the same page as today, through the router; no card Escape reader is left (grep 0) | test: PoiCardNavSceneTests | green | done |
| 2 | settings | With Reduce Motion set in Settings (UiMotion Reduced), the card's motions (sheet spring, element motion, pager turn, header) are instant; with Full, they animate. The card has no ReduceMotion flag left (grep 0) | test: ElementMotionRuleTests (+ a card case through UiMotion) | green | open: ElementMotionRuleTests (+ a card case through UiMotion) did not run |
| 3 | code | The pager turns through the kit's paged glide, with no own settle timer or inset poll | test: PoiCardPagesSceneTests | green | done |
| 4 | data | The card's reduce-motion field is removed or mapped (the plan decides); an old wall JSON with the field still loads | test: CardContextBuilderTests (+ an old-JSON case) | green | open: CardContextBuilderTests (+ an old-JSON case) did not run |
| 5 | editor | The Detail Card reduce-motion row is gone or links to the Motion row; EditorIndex.json agrees | test: EditorIndexTests | green | open: EditorIndexTests did not run |
| 6 | design | Back and motion prints: the card after each ‹, and Full vs Reduced mid-motion, in 2 looks | img: TestEvidence/rounds/U-CL-CARD-MOTION/motion.jpg | same pages; Reduced still | done |
| 7 | code | kit_lint §10 and §12 lines for the card and MediaGalleryPage cleared | run: python tools/kit_lint.py | 0 problems; lines removed | done |

## Plan (worker, 27 Dez; on top of U-CL-CARD-SHEET's outcome; waits for the go)

### Size: M holds
One kit option (C6, below) and one Editor ref row; the rest is deleting the card's own Back and motion owners. No new owner, no new data shape. Read on top of U-CL-CARD-SHEET: the card is a TsSheet stops form (its spring is the kit's, gated by the kit); the stack is a TsScroll with CardPath's ScrollPart; NavController/CardChromeView glide through `TsScroll.GlideTo(…, seconds)` (gated by `MotionRule.ScrollTo` in the kit). The §10 and §12 lines it re-labelled are this round's.

### Back (C2): one owner, the card's PathPage
Today: `AppScreensHost.InnerBack` = Helpers → Question → `PathPage.BackInsideHere` → ReturnLaid → GalleryOffTheWall → **CardInnerBack**; plus `KeyKeptByCard` before the router; plus `PoiCardHost.Update` reads Escape when no router owns the key; `PoiCardSheetView.Back()` and `.InnerBack(root)` are two copies of one switch.
- `CardPath` sets `Page.BackInside = () => sheet.IsOpen && sheet.InnerBack(Root)`, `Root` = no router line, or the card's line is the path's first (`Router.List().Count == 1`). `PathPage.BackInsideHere` already asks the page that `IsHere`, and an attached shown page with no address (the card open off the path = today's `path.Count < 2 → Back()`). exists: `Ui/Screens/PathPage.cs` BackInside / BackInsideHere (no kit change).
- `PoiCardSheetView`: `Back()` deleted; one `InnerBack(bool root)`; its CloseFullView step calls `Takeover.Path.Back()` (the kit's PageView path), so `TakeoverView.GoBack` is deleted (its 3 test callers in AppPathSceneTests → `Takeover.Path.Back()`). NavBackRule stays: a pure rule of the card's inner things (order: full view, menu, open row, Full→Half→Peek, close).
- `AppScreensHost`: `CardInnerBack()`, `KeyKeptByCard()` and the `_sheet.BackStepsDown` read deleted; `PressBack` = shows stop → `Router.Back()`.
- `PoiCardHost.Update`: the Escape line deleted. Then nothing reads `OwnsBackKey`: deleted from `IScreenRouter`, `AppRouter`, `AppScreensHost`, `DemoPathRouter` (Paths to add).
- Order change (risk): the card's steps move from last to the PathPage slot, before `ReturnLaid` (closes a laid piece's arrows) and `GalleryOffTheWall`. Both act on a page/piece that is itself Here, so the card is not `IsHere` then; the new Back table test (below) proves each ‹ gives today's page.
- Tests: the 5 `sheet.Back()` callers → `sheet.InnerBack(true)`; a new `PoiCardNavSceneTests` case walks ‹ through `ScreenRouter.Current.Back()` from: open row at Half, menu open, full view (block line), viewer over it, Full, Half, Peek → asserts the router's Here and the card stop after each press = the table recorded at step 1 on the base.

### Reduce Motion (C4, M1): every card motion asks `UiMotion.Of(element, kind)`
Today the wall's `container.reduce_motion` OR the profile's Reduce feeds `BlockBindContext.ReduceMotion`, passed by hand to 14 card files and Media's gallery, and the card puts `UiMotion.ReducedClass` on its own root. After: no flag; each site asks the gate where it moves, with the kind `MotionRule.Kinds` names:

| Site | Motion | Kind |
|---|---|---|
| HeaderBlockView, HeroWordsOnPicture | pan, zoom, their sweep | AmbientLoop |
| HeaderBlockView | parallax, text rise, lift and text opacity | ScrollEffect |
| HeaderBlockView | 3D auto spin; video loop | AutoSpin; Video |
| ElementMotion (+ ComposedBlockView.Bind) | reveal, slide in / parallax / slow zoom, pan | Entrance / ScrollEffect / AmbientLoop (`ElementMotionRule.KindOf(effect)`, pure) |
| CarouselElement | strip glide class | ScrollTo |
| OpenSectionView, SectionSheets | section reveal and drift; the divider's motion | Entrance; AmbientLoop |
| CardChromeView | bar show/hide (`InstantClass` set from the gate) | Transition |
| CardPagerView | page turn | Transition (inside the kit glide, C6) |
| NavController | jump | ScrollTo (already the kit's GlideTo after U-CL-CARD-SHEET; `NavScrollRule.IsInstant` keeps only `jump_motion`) |
| GalleryMediaLook, MediaGalleryPage, MediaTileMotion, MediaTimelineView | tile loops, video tiles, timeline | AmbientLoop, Video (the rules keep a bool input = the gate's answer; *Rule.cs are exempt) |
| PoiCardHost ShowMark.Still | the show mark | Cue |

- Deleted: `BlockBindContext.ReduceMotion`, `CardContextBuilder`'s line, `ElementMotion.ReduceMotion`, `PoiCardHost.ReduceMotionShown / _shownReduce / ProfileReduce`, the two `ReducedClass` lines in `PoiCardSheetView`, `MediaGalleryPage.UseMotion`'s flag (and `AppMediaHost`'s argument), `MediaTimelineView`'s ReducedClass toggle.
- A motion change while a card is open: `PoiCardHost` rebinds through `UiMotion.Follow(Sheet.Root, Rebind)` (the kit's hook on `ThemeController.MotionChanged`), replacing today's `ProfileReduce != _shownReduce` poll in Update.
- Visible change, by design (Out: «the levels as UiMotion defines them»): under **Calm** the card now does what Calm means everywhere: the header's Ken Burns loop and the video loop stand still (AmbientLoop off, Video still), auto spin stops, the show mark plays (today it stands still at Calm). Full and Reduced: as today.
- Tests: ~20 card/Media fixtures set `container.reduce_motion = true`. They switch to the visitor's choice, the same path as Settings: a shared `VisitorMotion` helper in TestKit/PlayMode (`AppProfileHost.Service.Set(ProfileService.Motion, pick, SettingsSource)` + restore; ShowFrameSceneTests' private copy moves to it). EditMode fixtures put `UiMotion.ReducedClass` on their test root (`UiMotion.LevelAt` reads it). New cases: `ElementMotionRuleTests.KindOf` (each effect → its kind) and a CardMotionGate case (Reduced → header pan, element entrance, pager turn, chrome instant; Full → they move).

### Data (C4): delete `container.reduce_motion`
- Options: (a) **delete** the field; (b) read it once as a wall default into UiMotion.
- **Rec. (a).** The wall's motion level already exists as the theme knob `motion` (Editor 1.5 «Motion level», `ProfileRule.Resolve` → `MotionRule.For`); (b) would make a second wall source for one choice. Card data is read with `JsonUtility` (`WallDocuments`), which skips an unknown key: an old card.json with `"reduce_motion": true` still loads, the key is ignored. No wall in `Apps/` carries it; `defaults_pinned.json` is regenerated.
- Test: a `CardContextBuilderTests` case loads the old JSON (field set true) and checks the other container fields load and the context has no motion of its own.

### Editor (C4): the Detail Card row becomes a link
- Options: (a) delete the toggle; (b) **replace it with a ref row to the one Motion row**.
- **Rec. (b).** Delete `DrawToggleField("Reduce Motion", …)` and `CardReduceMotionHelp`. Add in EditorIndex 4.1 Card a `ref` row «Reduce Motion» → `app.design-system.looks.motion-level`, help: «Set for the whole wall in 1.5 Motion level; each visitor changes it in Settings.» exists: `EditorIndex.KindRef`, drawn by `EditorRowDrawers` (as «Mini player»). An author who looks in the card's place finds where it went. Test: EditorIndexTests + DetailCardEditorTabTests (the toggle's case → the ref row's).

### Pager (C6): the kit's paged glide
CardPagerView slides the whole stack sideways with `style.translate`, a USS transition (`card-pager--settling`) and a `StartingIn(duration)` timer that ends the turn; on bind it polls `Every(0).Until(UsesTheInset)` until the peek inset resolves. TsScroll has no paged glide (kit.md options FillPage, Centre; none found: `ctx --find "paged glide"`, `"page turn slide"`, grep `Settle|Slide|Paged` in Services/Runtime/Ui).

| | What | + | − |
|---|---|---|---|
| **A (rec.)** | Kit option **`TsScroll.GlidePage(scroll, from, to, drive, done)`**: one value glides over `--ts-duration` through `UiEffects.Driver` on the scroll's motion slot, gated by `UiMotion.Of(scroll, Transition)` (not Play → lands at once), cancelled by a finger, `done` when it lands. `GlideTo` and it share one private glide. The pager drives its `Offset` + `Place()`; timer, settling class and its 2 USS lines go. | one glide engine; Reduce Motion by the gate; no timer | TsScroll grows one call |
| B | A kit L4 `TsPager` (drag, cues, glide) and the card a client | the cleanest page | the cues are card content; overlaps U-KIT-GESTURE and U-CL-CARD-3 |
| C | Keep the USS transition, end it on `TransitionEndEvent` | no kit change | still the card's own motion owner; the audit row stays open |

- Inset poll → `Place()` on the stack content's `CustomStyleResolvedEvent` (the paged class restyles it; the peek is still read back from `--ts-page-peek`, its one home). If Unity does not raise it on that restyle, fallback: one `Place()` on the sheet's `Shown` (U-CL-CARD-SHEET's event). Proof: a `PoiCardPagesSceneTests` case: first bind with no size change → peek > 0, page width = viewport − peek.
- Demo: one line on the ComponentGallery Level4 TsScroll demo (a strip that turns pages, Full | Reduced lanes); `kit_catalog.py` → kit.md.

### Per part (owner per dimension)
- **Back**. Print: the card after each ‹ (no new look; reference `TestEvidence/rounds/U-CL-CARD-SHEET/card_sheet.jpg`). Design: n/a (no look). Code: `Card/Runtime/Sheet/Screen/{CardPath, PoiCardSheetView, PoiCardHost, TakeoverView}.cs`, `AppShell/Runtime/Router/{AppScreensHost, AppRouter}.cs`. Editor: n/a (4.2 «Back Button» row unchanged). Data: n/a. Settings: n/a. Navigation: the card's `PathPage.BackInside`.
- **Motion**. Design: kit `UiMotion.Of` + `MotionRule.Kinds` (no new kind). Code: the 16 files above. Editor: 4.1 ref row. Data: `card.json > container.reduce_motion` deleted. Settings: `motion.reduce` (ServicesSettings, exists) through AppProfile → ThemeController. Navigation: n/a.
- **Pager**. Design: kit `TsScroll.GlidePage`, `--ts-duration`. Code: `Card/Runtime/Navigation/Screen/CardPagerView.cs`, `Ui/Components/Page/TsScroll.cs`. Editor/Data/Settings/Navigation: n/a.

### Steps (each: compile.py + kit_lint/token_lint/theme_values)
1. Base, before any change (after U-CL-CARD-SHEET lands): the Back table (state → Here + stop after ‹) and mid-motion prints Full | Reduced → `TestEvidence/rounds/U-CL-CARD-MOTION/before/`.
2. Kit: `TsScroll.GlidePage` + EditMode case + Level4 demo line; kit_catalog → kit.md.
3. Back: CardPath BackInside; one InnerBack; AppScreensHost, PoiCardHost Escape, OwnsBackKey and TakeoverView.GoBack deleted; tests.
4. Motion: the gate per site (table), flag and data field deleted, `UiMotion.Follow` rebind, Media and AppMediaHost; `VisitorMotion` helper; tests moved off `reduce_motion`.
5. Pager: GlidePage + the inset event; Editor ref row; EditorIndex; defaults_pinned.
6. Prints → `motion.jpg` (the card after each ‹, Full vs Reduced mid-motion: header pan, section reveal, pager mid-turn; 2 looks). Self-review, «ready for review» → reviewer → final selection.

### Baseline
- Clear: §10 PoiCardHost `OwnsBackKey`, `escapeKey`; PoiCardSheetView `GoBack(` ×2; TakeoverView `GoBack(`. §12 every card line (HeaderBlockView, CardContextBuilder, GalleryMediaLook, CardConfigData, CarouselElement, ComposedBlockView, ElementMotion, CardPagerView, NavController, IBlockView, OpenSectionView, PoiCardHost incl. `ThemeController.Motion`, PoiCardSheetView, SectionSheets) and MediaGalleryPage.
- Touched files whose other lines belong to an open round: `Baseline: kept PoiCard.uss — U-CL-CARD-3` (blocks' and content look; only the 2 settling lines leave); `Baseline: kept HeaderBlockView.cs, OpenSectionView.cs, CarouselElement.cs, GalleryMediaLook.cs — U-CL-CARD-3` for any §8/§11/§13 line that is the blocks' own (listed at build, none expected after U-CL-CARD-SHEET); `Baseline: kept CardShowMark` untouched (U-CL-CARD-WORLD).

### Acceptance as proposed (replaces the table above on the go)
| # | Dimension | Acceptance | Proof | Expected |
|---|---|---|---|---|
| 1 | navigation | ‹ from each inner state (open row, menu, full view, viewer, Full, Half, Peek) gives the same Here and stop as the base table, through `ScreenRouter.Back()`; no card Escape reader, no CardInnerBack/KeyKeptByCard, no OwnsBackKey (grep 0) | test: PoiCardNavSceneTests | green |
| 2 | settings | Visitor Reduce Motion (Settings path) → header pan, element entrance, section reveal, chrome, pager turn instant; Full → they move; no card ReduceMotion flag (grep 0) | test: ElementMotionRuleTests (+ KindOf, CardMotionGate) | green |
| 3 | code | The pager turns through `TsScroll.GlidePage`; no settle timer, no inset poll; peek > 0 on first bind | test: PoiCardPagesSceneTests | green |
| 4 | code | `TsScroll.GlidePage`: lands, cancels on a finger, at once when not Play | test: TsScrollTests | green |
| 5 | data | `container.reduce_motion` deleted; an old card JSON with it loads | test: CardContextBuilderTests (+ old JSON) | green |
| 6 | editor | The Detail Card toggle is gone; 4.1 has a ref row to 1.5 Motion level; EditorIndex agrees | test: EditorIndexTests | green |
| 7 | design | The card after each ‹, and Full vs Reduced mid-motion, 2 looks | img: TestEvidence/rounds/U-CL-CARD-MOTION/motion.jpg | same pages; Reduced still |
| 8 | code | §10 and §12 card + MediaGalleryPage lines gone | run: python tools/kit_lint.py | 0 problems, lines removed |

Final selection run: PoiCardNavSceneTests, ElementMotionRuleTests, PoiCardPagesSceneTests, TsScrollTests (or the EditMode fixture that holds TsScroll's cases), CardContextBuilderTests, EditorIndexTests, DetailCardEditorTabTests, DefaultsPinnedTests, NavBackRuleTests, PathPageTests, AppRouterTests, AppPathSceneTests (the takeover Back cases), MotionGateGuardTests, and each fixture whose `reduce_motion` line moved (listed at build). Nothing wider.

### Paths to add
`TileStories/Assets/Framework/Card/Runtime/*` is in (Card/*). Outside: `TileStories/Assets/Framework/AppShell/Runtime/AppMediaHost.cs` (the flag argument); `TileStories/Assets/Framework/Services/Runtime/Navigation/ScreenRegistries.cs` + `TileStories/Assets/Framework/Services/Dev/ComponentGallery/DemoPathRouter.cs` (OwnsBackKey); `TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryLevel4.cs` (the GlidePage demo); `TileStories/Assets/Framework/TestKit/PlayMode/VisitorMotion.cs` (new shared helper); `tools/notes/TestKit.tsv` (its row). PathPage (`Ui/Screens/PathPage.cs`) is not changed; the Paths' `Ui/Path/*` is not needed.

### Questions (my recommendation is taken unless you say otherwise)
1. Data: delete `reduce_motion` (a) or map it to a wall default (b)? **Rec. (a)**: the theme knob is the wall's one level.
2. Editor: delete the toggle or link it? **Rec. link** (4.1 ref row → 1.5 Motion level).
3. Pager: A, B or C? **Rec. A** (`TsScroll.GlidePage`).
4. «Back Button = none» (4.2): today the card then swallows ‹ (`KeyKeptByCard`). With the router the owner, **rec.: «none» = the card adds no inner steps; ‹ goes back along the path like every page.** No wall uses «none» (default step_down), so no visitor sees a change.
5. Calm now reaches the card (Ken Burns and video loops still, the show mark plays). **Rec.: yes**, as UiMotion defines Calm.
6. `OwnsBackKey` has no reader left: **rec. delete it** (Paths above).

### Read (nodes)
L0, L1 Card, Media, AppShell, PoiEditor (context.md); kit card TsScroll; code: AppScreensHost (InnerBack, PressBack, KeyKeptByCard, CardInnerBack), AppRouter.Back, PathPage (BackInside, BackInsideHere, ScrollPart), CardPath, PoiCardSheetView (Back, InnerBack, ReducedClass), PoiCardHost (Update, rebind, ShowMark), TakeoverView, PageView.GoBack, NavBackRule, CardMenuOverlay, CardPagerView, NavController jump, UiMotion, MotionRule, ProfileRule motion, AppProfileHost.ApplyToTheTheme, ServicesSettings motion.reduce, ElementMotion, ElementOptions motions, CardConfigData container, WallDocuments loader, DetailCard row + help, EditorIndex 4.1 / 1.5 motion-level / KindRef, MediaGalleryPage.UseMotion, AppMediaHost, kit_lint §10/§12 rules and baseline, kit_use_audit C2/C4/C6/M1, U-CL-CARD-SHEET plan + go. Owners missing from the pack: `Ui/Screens/PathPage.cs` (the pack points at `Ui/Path`), AppMediaHost, ScreenRegistries (IScreenRouter), ComponentGalleryLevel4, a TestKit helper.

## Go (Architect, 27 Dez)
1. Data: delete `container.reduce_motion`, and prove that old JSON still loads.
2. Editor: replace the toggle with a ref row pointing to 1.5 Motion level.
3. Pager: option A, `TsScroll.GlidePage`, as a kit option. Add a line in kit.md and a demo line in the ComponentGallery.
4. «Back Button = none»: the card adds no inner steps, and ‹ goes back along the path.
5. Calm reaches the card, as UiMotion defines it.
6. Delete `OwnsBackKey`.
Paths extended with the files your plan needs. Build starts only when I send «build», after U-CL-CARD-SHEET closes.

### Baseline kept (build)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Blocks/About/HeroWordsOnPicture.cs — U-CL-CARD-3 (the card's blocks, elements and local look tokens move to the theme there)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Blocks/Media/GalleryMediaLook.cs — U-CL-CARD-3 (its own picture tap → TsTap.Hook, finding 7)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Elements/CarouselElement.cs — U-CL-CARD-3 (the elements' own UI class)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Elements/ComposedBlockView.cs — U-CL-CARD-3 (its own tap → TsTap.Hook, finding 7; preview tokens)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Navigation/Screen/CardChromeView.cs — U-CL-CARD-3 (the chrome's lone PointerUp → TsTap.Hook)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Navigation/Screen/CardPagerView.cs — U-CL-CARD-3 (the card's blocks, elements and local look tokens move to the theme there)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/IBlockView.cs — U-CL-CARD-3 (the card's blocks, elements and local look tokens move to the theme there)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/OpenSectionView.cs — U-CL-CARD-3 (the card's blocks, elements and local look tokens move to the theme there)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss — U-CL-CARD-3 (the card's blocks, elements and local look tokens move to the theme there)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs — U-CL-CARD-3 (the card's blocks, elements and local look tokens move to the theme there)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/CardLightSceneTests.cs — U-CL-CARD-3 (the test reads the card tokens it measures)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/CardStoryGalleryTests.cs — U-CL-CARD-3 (the test reads the card tokens it measures)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardFullHeightSceneTests.cs — U-CL-CARD-3 (the test reads the card tokens it measures)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardHeroSceneTests.cs — U-CL-CARD-3 (the test reads the card tokens it measures)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardNavBarSceneTests.cs — U-CL-CARD-3 (the test reads the card tokens it measures)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardSectionsSceneTests.cs — U-CL-CARD-3 (the test reads the card tokens it measures)
Baseline: kept TileStories/Assets/Framework/Media/Runtime/Page/MediaGalleryPage.cs — U-MD11 (Media's strip tile token; its rename is Media look work)
Baseline: kept TileStories/Assets/Framework/AppShell/Tests/PlayMode/MediaGallerySceneTests.cs — U-MD11 (the test reads Media's strip tile token)
Baseline: kept TileStories/Assets/Framework/AppShell/Tests/PlayMode/MediaEntriesSceneTests.cs — MD-614 (the test reads Media's stage token)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs — AT-198 (the kit's fade strip token, kept by name)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs — U-KIT-TOUCH-TOKEN (renames --ts-touch-target with its 5 readers)

## Handed over by U-CL-CARD-SHEET
- `NavController` jump glide (audit C5, NavController.cs:240) still has its own glide: it holds its landing after the glide, and its test spy is frozen. Move it to `TsScroll.GlideTo(seconds)` plus a kit «hold landing» option, and update the spy. Its baseline line is tagged U-CL-CARD-MOTION.
- Go addendum: add a «hold landing» option to `TsScroll.GlideTo`, and move the NavController jump onto it.
- SwipeGrab now lives in `Services/Runtime/Gestures` (namespace Services).
