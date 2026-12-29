# U-CL-CARD-3-C · plan (M) · waiting for the go
Base be9ef6a9e. No code, no Unity build at plan time (compile Card 0 errors; MCP answers; owner_lint green, 3 lines tagged U-CL-CARD-3-C).

## 0. Read
- ctx.py --verify green; context.md (L0, rules, L1 Card / PoiEditor / TestKit, kit card, the L2 cards); _detail-card.md §2.6, §3.1-3.4, §4 R7, §5 Q2/Q5; U-CL-CARD-3/plan.md §2 C.
- Prints opened: dc-15-card-navbar.jpg (Guide first with Azu, chosen = full disc in a pale pill, words in the section colour), dc-02-full-card-top.jpg (4 looks: head ✕ · title · Screen‖Wall · ⌄, the bar at the foot), navbar/barra-cartao.jpg (raised disc form; dc-15 is the decided one).
- Code: Navigation/Screen/* (all), Rules/Navigation/{NavBarRule, CardLayoutRule, NavSlotRule, FloatingSlotRule}, CardMenuOverlay (read only), Time/Screen/CardTimeChip, Data/CardConfigData (CardNavigationSettings), PoiCardHost.OpenGalleryFromBar, PoiCardSheetView (menu button, GroupTapped), Editor CardNavigation*.cs, EditorIndex 4.2, Dev/CardNavGallery*, the guards' allowances.

## 1. Findings
- **Média button and Média → gallery already work** (R2): `NavBarView.Bind` passes `present = {media}` when `context.PlaceMedia.Items.Count > 0`, `NavBarRule.Entries` keeps an item with no targets, `PoiCardHost.OpenGalleryFromBar` opens the gallery. What is missing: the decision sits in the view, not the rule, and no scene test proves it on a place with records and no media block.
- **CardMenuOverlay** (foreign uncommitted edits): neither the glossary nor the contents sheet uses it. Its users: system Back (NavBackRule), the head's menu button (opens the Menu element = DrawerTree only), FloatingSlot (layer order), the full view opener. It reads `Sheet.Slots.MenuView` (INavElementView) and `MenuKey`. → It stays unedited: NavSlots keeps `MenuView/MenuKey` (always null now) and `INavElementView` stays (NavBarView implements it). No stop needed.
- **Cascade of the deletion** (each only served the 7 elements): NavChipRow, NavFacetBar, NavElementRegistry (+ NavElementDefinition, NavSlotKeys, NavChoice), NavSlotRule; rules NextUpRule, ProgressMapRule, BarSheetRule, NavFacetRule, NavLabelRule; NavItems' NavTab, NavChip, NavCount (NavTint stays: 17 users); Navigation.uss blocks .nav-tabs*, .nav-item, .nav-chip*, .nav-facets*, .nav-progress*, .nav-bar__*, .nav-next-up*, .nav-drawer*, .nav-pager*; tests NavElementRegistryTests, NavFacetRuleTests. NavStrip stays (Carousel, CardTrackFit).
- **Tabs / Pages layouts** use the Family Pager whenever the bar is off (CardLayoutRule.TopElement). 4.1's decided row is «Scroll · Accordion»; Tabs/Pages are offered by the Editor's Layout popup anyway.
- **Data**: shipped card.json files are sparse (no top/bottom/menu, bar on by default). Fields read only by deleted code: `top`, `bottom`, `menu`, `labels`, `show_counts`, `max_slots`.
- **CardTimeChip**: raw `new Button` (kit_lint baseline). WallTime's TimeControlSceneTests (outside Paths) reads it as `Q<Button>(ChipName).text`; a TsChip keeps its words in an inner TsText, so `.text` is empty → that test must change.
- **FloatingSlot**: places from `sheet.layout.height`, so during a drag or a stop transition (translate) the chip sits where the sheet will be, not where it is seen; reads `--ts-float-gap` (token baseline, CardTokens.uss = R8).
- **NavBarView**: 4 kit_lint lines (client looks "--ts-accent", "--ts-ink", "--ts-ink-2", "--ts-surface"); the main screen's bar already picks through `NavBarLookRule` names (MainChosen, IconNeutral).
- **Words** of deleted elements (nav_next_up*, nav_more...) live in Card.words.json (Paths) and CardStrings.cs (Services/Runtime/Words, not in Paths).
- Already stale before this round: ThemePixelSetTests / TypefaceMeasureTests look for gallery entry «Nav_text_tabs_big» (retired earlier); CardNavGalleryDefinitions still names R2's deleted media blocks.

## 2. Steps (owner · exists/none · dimension)
1. **Delete** the 7 elements, BuiltInNavElements, the 3 bases and the cascade of §1 (owner: none left; the bar is TsNavBar in NavBarView). NavSlots binds only the bar (Top or Bottom per `NavBarRule.AtBottom`); MenuView/MenuKey stay null for CardMenuOverlay. `NavItems.cs` → `NavTint.cs` (NavTint only). PoiCardSheetView: the head's menu button goes (it only opened the Drawer). Code · navigation.
2. **Tabs / Pages without a pager** (Q-A below, rec. A): `CardLayoutRule.Effective` → Tabs/Pages only with the bar shown, else Scroll; `TopElement`, `PagerNamesTheSection` go; CardPagerView stays (bar switches pages). Code.
3. **NavBarRule.Entries owns Média's button**: a `mediaRecords` count argument instead of the view's `present` set (exists: NavBarRule.Entries; extend). NavBarView only passes `context.PlaceMedia.Items.Count`. Code · navigation.
4. **NavBarView look → kit names**: NavBarLookRule (kit, Services/Runtime/Ui/Components/Nav) gets the card's three chosen picks (accent · ink · group) and the action's icon/disc names, as MainChosen/IconNeutral already are; NavBarView carries no token literal → its 4 baseline lines go. Design (dc-15: chosen full disc, words in the section colour — already TsNavBar's `ChosenDisc` with `Labels` icon+text; print decides if a token is off → fix in TsNavBar/theme, never in the card).
5. **CardTimeChip → TsChip**: Root = kit `TsChipRow` holding one `TsChip` (kind suggestion, words «In 1758», icon Close at end via `IconAtEnd`, tooltip kept); `Text` = the chip's Words; class/name API kept (PoiCardHost, LifeLineRowTests unchanged); its kit_lint and ControlGuard lines go. The dead `.ts-card-time-chip` block in PoiCard.uss is left for R8 (not touched: PoiCard.uss is R8's whole-file clean). Design · code.
6. **FloatingSlot reads the seen top** (follow-up 1): the sheet's height comes from `worldBound` relative to the layer (layout + translate), re-placed on the sheet's geometry, on its transition end and on each drag move (PoiCardSheetView already raises the drag; exists: SheetDrag). Gap from the kit spacing token `--ts-space-2` (8, no new value) instead of `--ts-float-gap`. FloatingSlotRule unchanged (pure). Code · design.
7. **Data**: remove `top`, `bottom`, `menu`, `labels`, `show_counts`, `max_slots` from CardNavigationSettings (+ CardOptions.NavNone/Label and Labels* if no reader is left). An old file naming a deleted element reads as the bar (bar on by default) and saves without the keys (Q-B, rec. A). Data.
8. **Editor**: EditorIndex 4.2 «Next Up» → status `later`, help «The next section's link (DC-06: off by default; rebuilt from a mockup if wanted)»; 4.6 «Navigation bar · Section pager · Open Row · Expand Row» unchanged; no element row exists already (NavigationBarEditorTabTests checks). Editor.
9. **Dev gallery**: CardNavGalleryDefinitions keeps the nav_contents block and the 3 layouts, each with the bar on; element entries go; the harness loses OpenMenu. Code.
10. **Tests repointed/cleaned**: CardLayoutRuleTests, PoiCardLayoutSceneTests, PoiCardShowAfterReadingSceneTests (bar instead of pager), CardTopFormatsSceneTests (menu case goes), DetailCardEditorTabTests (top/bottom/menu edits go), CardConfigRoundTripTests (retired-elements case without NavSlotRule + new case of row 5), StaticStateGuardTests, ControlGuardTests, KitUseAllowances, UiKitGuardTests; owner_lint.baseline 3 lines, kit_lint.baseline lines of deleted files; tools/notes/Card.tsv if a folder empties (none expected); kit.md regenerated if NavBarLookRule/TsChip rows change.
11. **Prints**: before (now, same state) and after: Ribeira at Full (dc-02 frame) and Half bar crop (dc-15), 4 looks, plus a place with records and no media block showing Média; the placed-model chip at Half mid-drag. Sheet `navbar_before_after.jpg` beside dc-15 / dc-02.

Per step: «do esqueleto» (the card sheet's PathPage, untouched) · motion/taps/scroll from TsNavBar/TsChip/TsScroll (unchanged) · settings n/a.

## 3. Acceptance (round table, proofs)
| # | Dimension | Claim | Proof |
|---|---|---|---|
| 1 | design | bar as dc-15, top as dc-02, 4 looks; Média on a place with records and no media block | img: navbar_before_after.jpg |
| 2 | navigation | tap → jump, Média → gallery (new case: records, no media block), chosen follows the reading line | test: PoiCardNavBarSceneTests |
| 3 | code | the 7 + BuiltInNavElements + 3 bases gone; no U-CL-CARD-3-C line | run: python tools/owner_lint.py |
| 4 | editor | 4.2 Next Up `later`; no deleted element offered | test: NavigationBarEditorTabTests (+ index assertion) |
| 5 | data | old file with `"top": "kind_chips"` etc. reads as the bar, saves without | test: CardConfigRoundTripTests |
| 6 | settings | n/a: no visitor choice | n/a |
Also run (own fixtures only): CardLayoutRuleTests, PoiCardLayoutSceneTests, PoiCardShowAfterReadingSceneTests, FloatingSlotTests, PoiCardPlaceInArSceneTests (Half), LifeLineRowTests, TimeControlSceneTests (chip cases), DetailCardEditorTabTests, CardTopFormatsSceneTests, ControlGuardTests, UiKitGuardTests, KitUseGuardTests, StaticStateGuardTests.

## 4. Questions (recommendation taken unless told)
- **Q-A Tabs/Pages with the bar off** — A (rec.): read as Scroll (the bar is the card's one navigation). B: keep a pager = rebuild FamilyPager from kit parts (no mockup). C: delete Tabs/Pages (not in 4.1's decided row) — bigger, a later round.
- **Q-B old bar-off files** — A (rec.): field removal only; a file with an explicit `bar.enabled: false` stays off (no shipped file has it). B: a WallDataMigrator card step turning the bar on when a deleted element was named (version bump + frozen fixture).
- **Q-C Paths widening needed**: `TileStories/Assets/Framework/WallTime/Tests/PlayMode/TimeControlSceneTests.cs` (2 lines: read the chip as TsChip.Words). Without it row 5-of-step-5 stays red there.
- **Q-D Baseline: kept** lines to add to the round file (Architect): `Baseline: kept Navigation.uss -- .card-menu is CardMenuOverlay's (foreign uncommitted edits, not to be edited); .card-pager, .nav-contents, .poi-card-nav__guide and --ts-tonal go with R8 D′ (CardTokens/paper)`. Dead blocks of the deleted elements are removed now.
- **Q-E CardChromeView** (its PointerUp watcher line) — A (rec.): not touched this round (the chrome is already TsTopBar + TsSurface strip; the bar-off `hide_on_scroll` fallback stays harmless); the finger watcher needs a kit `Gesture` form (Services/Runtime/Gestures, outside Paths) → R8 or a kit round. B: add `Gesture.Watch` now (+ Paths).
- **Q-F words** of the deleted elements (Card.words.json + CardStrings.cs): rec. delete in a follow-up with Services/Runtime/Words in Paths; not this round.
- Conflict noted: _detail-card.md R7 names NavFacetRuleTests as a proof; NavFacetRule only serves DrawerTree → deleted with it (round file, newer, lists no such proof).
