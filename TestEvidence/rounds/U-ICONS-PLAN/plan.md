# U-ICONS-PLAN · one plan: icons + buttons, haptic without sound, top bar with filters (23 Dec)

Plan stage, read-only, no Unity, no code changed. Paths are under `TileStories/Assets/Framework/` unless they start with `proj_guides/`, `tools/` or `TestEvidence/`.
Read: `context.md` (L0, kit card, app-tab rules, ed:1.2.2, ed:1.2.4), `ctx --level L2` ed:1, ed:1.2, ed:1.2.3, ed:1.2.5, ed:1.2.7, ed:1.4; `_app-tab.md` rows U-ICONS-PLAN/1/2, U-KIT-TOPBAR, U-CL-*; `kit.md`; `valores.md` (icon, family, CTA rows); `_media.md` §3; studies U-ICONS-STUDY, U-ICONS-STUDY2, U-ICONS-PLAYFUL; prints `icons_pick/pf_kit.jpg`, `v2_matrix.jpg`, `pf_all.jpg`. Code: `Ui/Components/Icons/*`, `Buttons/*`, `Page/TsTopBar.cs`, `Ui/Cues/UiCueService.cs`, `Wall/Runtime/Panel/World/PlacingAidsView.cs`, `Media/Runtime/Page/MediaGalleryPage.cs`, `TestKit/EditMode/Guards/KitUseGuardSpec.cs`, `tools/kit_lint.py` + baseline, `PoiEditor/EditorIndex.json`.
Owners missing from the pack: none for icons/buttons. **Missing print:** the top bar holding the filter bar has words only (`_media.md` §3, «Decidido 22 Dez»), no decided print → Q1.

## 1. Inventory of today

### 1a. Icons
| Piece | Where | Today | Gap against the decisions |
|---|---|---|---|
| Drawings | `Services/Runtime/Ui/Components/Icons/UiIcons.cs` | 119 drawings keyed by drawing name + 3 frame sets (`animate_0..5`, `onWall_0..5`, `compose_0..5`); `Solid` set (send, trash, quote, spark) | names a drawing, not a function; 15 redraws from his refs, `moon`, `collapse`, `history`, `fit`, `langAx`, knight, binoculars, 6 AR-state signs, `error`, wifi-struck `offline` missing; `send` is solid (his ref is stroke) |
| Painter | `Icons/TsIcon.cs` | `Key` (drawing), `Filled`, `Ink`, `Sprite`; one stroke pass; stroke = `--ts-icon-stroke` × `--ts-icon-stroke-scale` | no `Function`, no `Bold`, no duotone pass; header says «Playful dark 0.8», theme has 0.6 (drift) |
| Path parser | `Icons/IconPathRule.cs` | SVG → `IconOp` (Move, Line, Cubic, Close) | no «closed sub-paths» split (needed for duotone) |
| Animated | `Icons/TsAnimatedIcon.cs` + `AnimatedIconRule` | frames played **once**, rests on the glyph; timing by `TimingOf(glyph)` switch | decided: smooth infinite loop while offered; bold in every frame; frames per registry (wall 4, Compose 6, Animate 8, AR searching 8) |
| Function table | none (`TsIcons` does not exist) | `CardIconKeys.cs` (27 card words → drawing) is the only function-style table, card only | registry with Family, Pair(off,on), Frames, Mood, Fill auto/none |
| Tokens | `valores.md` | `--ts-icon-stroke`, `--ts-icon-stroke-scale` (Playful 3 × 0.6), `--ts-disc-light-icon-stroke` 2.4, `--ts-navbar-stroke-bold` 2.6, `--ts-family-{about,stories,media,play,visit}` | `--ts-icon-stroke-bold`, `--ts-icon-treat`, `--ts-family-<f>-tint` (+ family `app`, and guides/community/ar/navigation tints), `--ts-icon-tint-cta`, `--ts-icon-tint-chosen`, `--ts-icon-fill-offset`; Playful `--ts-line-outline-cta` = gold |

### 1b. Buttons (level 3) and their common tap
| Piece | File | Today |
|---|---|---|
| Tap base | `Buttons/TsPressable.cs` (on Unity `Button`) | Role, Tone, Cta, Strong, Form strong/checked; `Presses(face, cue)` hooks `TsTap` |
| Tap answer | `Buttons/TsTap.cs` | press look (`UiEffects.Play(face, Press)`), then `UiEffects.Feedback(target, cue)` = sound + haptic, then the action |
| State rule | `Buttons/ButtonStateRule.cs` | 4 states (Normal, Cta, Selected, CtaSelected), 7 disc states, element picks `--ts-el-*`, `Strong(s)`, `WallGlyph = "onWall"` lit by default | 
| Elements | `TsIconButton` (kinds glass/solid/main/plain, sizes s/m/l, contexts chrome/field/head), `TsButton` (8 kinds), `TsChip`, `TsChevron`, `TsAvatarButton` (on raw `Button`), `TsStatusDot`, `TsSegmented`, `TsSwitch` | each takes a raw drawing name |
| Gaps (STUDY2 §3) | `ButtonStateRule.DiscOf` returns Disabled before the state → «disabled + chosen» loses chosen; bold only in the nav bar; no state pair; Playful CTA brush in ink, not gold (`HandPenRule`) |
| Cues | `Ui/Cues/UiCueService.cs` | `Play(id)` = sound + haptic through `UiCueRule.Decide`; no haptic-only door. `PlacingAidsView.cs:98-99` (Wall) calls `UiCueRule.Decide` + `UiCueService.Haptics.Play` by hand for the soft party (the bridge of U-WC2-8a) |

### 1c. Rows and bars (level 4) that hold buttons
`TsTopBar` (close, back/down chevrons, `Where` = "map", trail discs `Slot`, optional `Search(field, filter, …)` row), `TsCommandRows`, `TsNavBar` (own bold pair 1.8/2.6), `SubRowView`, `TsFilterPanel`, `TsChipRow`, `TsTransport`, `TsField.AddTool`. The top bar has no «filter bar inside» option: the Media gallery puts its filter line (`Views` segmented + `Field` button, `MediaGalleryPage.cs:79-97`) in the scroll body under the skeleton's pinned `TsTopBar` (`TsScrollPage.Pinned`).

### 1d. Where icons are picked by name (runtime, no tests, no Editor; script count, lines with a drawing name in an icon position)
| Owner | lines | main files |
|---|---|---|
| Kit (`Ui/Components`, not Icons) | 35 | TsVoiceRecorder 6, TsField 5, TsMediaTile 4, TsTopBar 3, TsChevron 2, + 15 parts 1 each (ButtonStateRule `onWall`, AvatarBadgeRule, TsBadge `soon`, TsNotice, TsBubble, TsLight…) |
| Services non-kit | 3 | DownloadsView, PathListView (`list`), PageView (`map`) |
| Demo pages (`Services/Dev`) | 101 | ComponentGalleryPages 41, V12Page 29, Levels 11, Level4 7 |
| AppShell | 26 | AppShellActions 8, AppRouter 5, AppShellSettings 3 (ItemRef defaults), NetworkNoticeView 3, ChooseView 3, HelloView 2 |
| Card | 33 | VideoPanel 4, CardMiniFace 4, KnowledgeCheck 3, CardActions 2, CardShowActions 2, PoiCardSheetView 2, + 15 files 1-2 (and `CardIconKeys` table) |
| Media | 35 | MediaItemPage 11, MediaTileView 6, MediaItemPanel 4, AnimationOverlay 4, GalleryFilterBar 3, FloatingVideo 3 |
| Wall | 30 | ArStatusRule 11, OnTapSettings 5, ArStatusPanelView 5, ZoomControlView.uxml 5 |
| Guide | 12 | GuideActions 4, GuideOptionsSheet 3, GuidePanelView 3, GuideCardStrip 2 |
| Find | 3 | SearchOverlayView 2, FindActions 1 |
| **Domains total** | **142** (+ 101 demo, 35 kit) | |

### 1e. Old buttons and local button look in domains (kit_lint baseline today)
| Domain | §11 raw controls | §9 own button/chip/icon blocks | §8 client look lines |
|---|---|---|---|
| Card | 43 keys in 31 files (`new Button(` 31, `new Button {` 6, `new Clickable(` 9, ClickEvent 3, ScrollView 5) | `.card-icon` ×5 sheets, `.nav-chip(s)`, `.nav-tabs-chips`, `PlacedModelChipView`, `CardTimeChip` | 185 |
| Find | 5 (FilterTrayView: Button, Toggle, ScrollView; ResultsListView, SearchOverlayView) | `.facet-chip(s)`, `.minimap-icon` | 10 |
| WallTime | 1 key (`TimeControlView` `new Button(` ×2, buttons with words) | – | 12 |
| Wall | 1 (OnTapView ClickEvent) + `ZoomControlView.uxml` (domain UXML) | – | 25 |
| AppShell · Guide · Media | 0 | AppShell 20, Guide 14, Media 13 domain UI classes (none a button by name) | 29 · 7 · 0 |
Kit buttons already used by domains: Media 20 `new Ts*Button/TsChip`, Guide 10, Card 10, AppShell 7, Wall 5.

### 1f. Guards today
- `KitUseGuardSpec` G-I (Unity only): a second painter, lone glyph characters, icon pictures, a name with no drawing. Does not see «right icon for this function».
- `kit_lint.py` §1-§14 (no icon section; header: «Not mirrored: … G-I icon»), §9 (domain UI class), §11 (raw controls), §8 (client look); baseline 563 known, shrink only; `round_check` clears a touched file.
- Tests: `AnimatedIconRuleTests`, `Card/FamilyIconAndWordsTests`, `KindIconTests`, `UiCueTests`, `KitMotionTapTests`, `MotionGateGuardTests`.

### 1g. Editor and data today
- Editor: a «UI icons» group under `app.design-system.looks` with 2 passive rows (Animated; To the screen / On the wall). Icon fields: `PoiEditor/Editor/Kit/POIEditorToolWindow.ItemListField.cs:39` **free text**; `CardNavigationBar.cs:158/161` popup over `CardIconKeys` words; `SymbolTable.cs:334` «Line symbol» popup over every drawing.
- Data: no UI drawing names in wall JSON today. `ItemRef(action, icon, word)` defaults live in C# (`AppShellSettings.cs:62,109,111`, `OnTapSettings.cs`, `CardConfigData.cs:273`); `ItemListRule` lets a data icon win over the action's. `places/*.json` quick-fact fields hold **card words** (`time`, `ticket`, `access`, `location`, `light`, `info`), read through `CardIconKeys`. Marker `symbol` in `markers.json` = wall marker sprites, out of scope.

## 2. The kit hierarchy (who owns what)

| Level | Owner | Holds | Moves here |
|---|---|---|---|
| L1-L2 tokens | `Theme.default.asset` / `valores.md` | stroke 2 / bold 2.6, `--ts-icon-treat`, family tints (+ `app`), tint CTA/chosen, fill offset, mood colours, Playful gold CTA brush | Playful `--ts-icon-stroke` 3×0.6 → 2 direct; `--ts-disc-light-icon-stroke` and `--ts-navbar-stroke-bold` fold into the two icon tokens (old names in token_lint's old-name list) |
| L3 icon | `Ui/Components/Icons/`: `TsIcons` (new registry: function id → drawing, Family, Pair, Frames+timing, Mood, Fill, Mark/Function), `UiIcons` (drawings only), `TsIcon` (`Function`, `Bold`, 2 passes by `--ts-icon-treat`), `TsAnimatedIcon` (loop, bold all frames, Reduce Motion = rest frame via `UiMotion`) | `CardIconKeys` table → aliases to function ids; `TsAnimatedIcon.TimingOf` switch → registry |
| L3 button | `Buttons/`: `TsPressable` (+`TsTap`: press, sound, haptic) → `TsIconButton`, `TsButton`, `TsChip`, `TsChevron`, `TsAvatarButton`; `ButtonStateRule` | every icon-taking part takes a **function id** (`Icon = TsIcons.Map`); `ShowState` sets `TsIcon.Bold` and the chosen tint from `ButtonStateRule.Strong`; `DiscState.DisabledChosen`; a `Pair` button swaps drawing on `Checked` (action pair) or keeps it (on/off toggle); `WallGlyph` → `TsIcons.OnTheWall` | `TsAvatarButton` moves onto `TsPressable` (today on raw `Button`) |
| L3 cue | `Ui/Cues/UiCueService` | `Play(id)` (sound+haptic) and **new `Haptic(cue, kind)`** (vibration only, same switches and strength) | the bridge in `PlacingAidsView.cs:98-99` |
| L4 rows/bars | `TsTopBar` (+ **filter bar inside**, option), `TsCommandRows`, `TsNavBar`, `SubRowView`, `TsFilterPanel`, `TsChipRow`, `TsTransport`, `TsField` tools | they ask for functions, never drawings; nav bar's own bold pair goes | the gallery's filter line goes into `TsTopBar` |
| L5 skeletons | `TsScrollPage` (its `Pinned` top bar carries the filter bar when the page hands one), `PageView`, `TsScreen` | – | – |
| Pages | domain | call the largest part with a function id or an action; no drawing name, no `new Button`, no own button look | – |

Rule line for «Regras de todos os ecrãs» (after the go): «a function shows its registry icon (`TsIcons`); a missing function or drawing enters the kit first; a page never names a drawing».

## 3. The six dimensions per round

| Round | Design (tokens · option sheet) | Code owner | Editor | Data | Settings | Navigation |
|---|---|---|---|---|---|---|
| U-KIT-HAPTIC | none (cue rows exist, 1.4) | `Ui/Cues/UiCueService.Haptic`; `PlacingAidsView` calls it | n/a: 1.4 cues already list Haptic per cue | n/a | existing keys `sound.vibration`, haptic strength (`ServicesSettings`); none new | n/a |
| U-ICONS-1 | stroke 2 / bold 2.6 tokens; Icons demo page (4 looks) | `Icons/` (`TsIcons`, `TsIcon.Function/Bold`, `TsAnimatedIcon`), `UiIcons` new drawings, `ButtonStateRule` (DisabledChosen, bold), `Buttons/*` accept function ids, kit defaults → `TsIcons` | 1.2.4 Level 3 splits into two groups: **Icons** (stroke, bold rows + «Icons page» opener + the read-only function table, replacing the `ui-icons` passive rows under `looks`) and **Buttons** (the existing disc/chevron/button rows + Disc states page); every icon field → one popup «function» (blank = the action's own) | `TsIcons` ids; `CardIconKeys` words = aliases (places JSON stays valid) | none | n/a (dev page via the harness enum) |
| U-ICONS-PLAYFUL | `--ts-icon-treat`, `--ts-family-<f>-tint` (+`app`), tint CTA/chosen, fill offset, mood colours; Playful `--ts-line-outline-cta` gold; option sheet for the device checks (navy tint 2.46:1, `fit`/`points` Fill none) | `TsIcon` duotone pass, `IconPathRule` closed sub-paths, `HandPenRule` gradient for CTA | rows in the Icons group (treatment per look, fill offset); tint rows next to the group colours in 1.2.1 | theme only | none | n/a |
| U-KIT-TOPBAR | option sheet (Q1): height, fade stop, the glowing separator line (level-2 light line token) in 4 looks | `TsTopBar.Filters(row)` option; `TsScrollPage.Pinned` passes it | 1.2.5 row «Top bar, with filters» (separator strength) + demo page Top bars | n/a | none | n/a (pinned state stays in `PathPage`) |
| U-ICONS-2 (domains) | prints only | AppShell/Guide/Find/Wall/Media actions, `ItemRef` defaults → `""`, AR status, notices, path list, media pages | ItemListField popup (done in U-ICONS-1) shows names | loader map old drawing name → function id for saved `ItemRef.icon` / nav bar `icon`; unknown → `""` + Editor warning | none | n/a |
| U-CL-CARD-2 (+icons) | prints | Card blocks/nav → `TsIconButton`/`TsButton`/`TsChip`, `CardIconKeys` alias | Card nav-bar icon popup over functions | places quick-fact words unchanged | none | n/a |

## 4. Demo pages on the App tab
- **New «Icons» page** (harness `Page.Icons`; replaces the anonymous `cg-icons` grid at `ComponentGalleryPages.cs:217-219`): one row per function — id, meaning, family dot, the icon in 4 looks normal + chosen (bold), the pair partner, animated ones looping; then the marks (chev, back, close…); a «conflict» badge when two functions share a drawing without a listed share. Opened from Editor 1.2.4 › Icons. Reference: `icons_pick/pf_all.jpg` (layout of the 42 functions).
- **Disc states page** (`DemoDiscStates`, exists): add rows chosen-bold, disabled+chosen, toggle pair, CTA Playful gold brush (reference `v2_matrix.jpg`).
- **Top bars page** (`DemoTopBars`, exists): add top bar + filter bar (row, large, pinned) in 4 looks.
- **Level 4 / V12 / Pages**: swap their 101 raw drawing names for `TsIcons` ids (they drift today, e.g. Stories `book` vs `bookOpen`); no new layout.
- AR status: the 7 AR states on the Icons page (no separate page).

## 5. Client migration

### 5a. What each domain carries (from §1d-1e)
| Domain | icon lines | raw controls | own button look | Round |
|---|---|---|---|---|
| Kit + Services non-kit | 38 | 0 | – | U-ICONS-1 (the kit first) |
| Demo pages | 101 | – | – | U-ICONS-1 (Icons page) + U-ICONS-DEMO |
| AppShell | 26 | 0 | – | U-ICONS-2 |
| Guide | 12 | 0 | – | U-ICONS-2 |
| Find | 3 | 5 | `.facet-chip(s)`, `.minimap-icon` | icons U-ICONS-2; buttons/chips U-CL-FIND |
| Wall | 30 | 1 + Zoom UXML | – | icons U-ICONS-2 (ZoomControlView: only if U-AR-NOZOOM keeps it, Q3) |
| WallTime | 0 | 1 (2 word buttons) | 12 look lines | U-CL-WALL (`TsButton`/`TsIconButton` or label opt-in) |
| Media | 35 | 0 | – | U-ICONS-2 (+ gallery filter line → top bar in U-KIT-TOPBAR) |
| Card | 33 | 43 keys | `.card-icon` ×5, nav chips, chip views | U-CL-CARD-2 (buttons + icons in one pass) |

### 5b. Guards that go red (all shrink-only baselines)
1. **kit_lint §15 «icon by name»** (no Unity, seconds): a string literal that is a `UiIcons` drawing name in an icon position (`new TsIcon(`, `new TsIconButton(`, `Icon =`, `.Key =`, `Glyph`, `Slot(`, `AddTool(`, `ActionDef(` 3rd arg, `ItemRef(` 2nd arg, `ShowTag/ShowChip/AddKind/AddOption`, UXML `icon="…"`) outside `Ui/Components/Icons/` is red unless it is a Mark. Baseline at U-ICONS-1 end: 142 domain lines + demo lines, kit 0, keyed `file xN | why: <round>`.
2. **kit_lint §16 «icon outside the list»**: a function id string not in `TsIcons` (parsed from `TsIcons.cs`) in the same positions → red, no baseline.
3. **§11 raw controls** and **§9 domain UI class** already turn a page's own button red; §9 gains the stems `btn`, `-key`, `chip`, `icon` for USS blocks (today `.card-icon` is caught by stem only partly).
4. Unity `IconRegistryTests`: every function resolves; no two functions share a drawing unless listed; every `ActionDef`/`ItemRef` default is a function id or `""`; every pair has both drawings; every frame set loops (last joins first).
5. `kit_catalog.py` generates kit.md «Icons (functions)» from `TsIcons.cs`; `--check` red when stale.

## 6. Rounds (order, size, dependencies)

| # | Round | Size | What | Needs | Replaces |
|---|---|---|---|---|---|
| 1 | **U-KIT-HAPTIC** | S | `UiCueService.Haptic(cue, kind)` (same dedup, switches, strength); `PlacingAidsView.cs:98-99` uses it; `UiCueTests` case (vibration off → nothing; sound never plays) | none; can run now | the `UiCueService.Haptic` note in U-CL-* (Services) |
| 2 | **U-ICONS-1** | M (Unity) | `TsIcons` registry (42 functions from `pf_all.jpg` + marks, Family, Pair, Frames, Mood, Fill); new drawings (15 ref redraws, moon, collapse, history, fit, langAx, knight, binoculars, wifi offline, error, 6 AR signs, 4 loop sets); `TsIcon.Function/Bold`; tokens stroke 2 / bold 2.6 (fold navbar and light-disc tokens); `ButtonStateRule` DisabledChosen + bold from `Strong`; pairs on `TsIconButton`; `TsAnimatedIcon` loop + bold; kit's 38 own lines on `TsIcons`; Icons page; Editor 1.2.4 groups Icons/Buttons + one function popup; §15/§16 + baseline; `IconRegistryTests`; kit.md Icons section | none (decisions in force) | U-ICONS-1 |
| 3 | **U-ICONS-PLAYFUL** | M (Unity) | duotone pass (`IconPathRule` closed sub-paths, offset), family tints + `app`, tint CTA/chosen, mood colours (Playful states), Playful CTA brush gold (`HandPenRule`); prints 4 looks + sun wall + dark interior; device check of the 2.46:1 navy pair | 2 | Playful part of U-ICONS-1 |
| 4 | **U-KIT-TOPBAR** | M (Unity) | option sheet first (Q1), then `TsTopBar.Filters(row)`: height and fade follow, no gap, glowing separator; `TsScrollPage.Pinned` carries it; Media gallery line moves in (`MediaGalleryPage.cs:79-97`); Top bars page; prints 4 looks | U-KIT-PAGE (done); independent of 2-3 | U-KIT-TOPBAR |
| 5 | **U-ICONS-2** | M (Unity) | AppShell, Guide, Find, Wall, Media (106 lines) on `TsIcons`; `ItemRef` defaults → `""`; `ItemListRule`: blank = the action's; loader map old names → ids; conflicts C1-C14/R1-R11 as decided; their §15 baseline lines gone; prints OnTap, main bar, gallery + item, AR panel, path list in 4 looks | 2 (3 for Playful prints) | U-ICONS-2 |
| 6 | **U-ICONS-DEMO** | S (Unity prints) | the demo pages' 101 lines on `TsIcons`; Disc states + Level 4 pages re-printed; demo baseline 0 | 2 | – (new, small) |
| 7 | **U-CL-FIND** / **U-CL-WALL** (existing rows) | M each | buttons and chips: Find FilterTrayView/ResultsList/SearchOverlay → `TsChip`/`TsChipRow`/`TsIconButton`, search + filters → top bar with filters; WallTime TimeControl word buttons → kit (label opt-in if words are essential) | 4, 5 | extend the rows (no new row) |
| 8 | **U-CL-CARD-2** (existing) | L | Card's 43 raw controls + 33 icon lines + `.card-icon`/nav-chip blocks in one pass | U-KIT-ITEM, 2 | extend the row |

Order: 1 now (S) · 2 → 3 · 4 in parallel with 2-3 (different files; one Unity owner at a time) · 5 after 2 · 6 after 2 · 7-8 in their domain slots. Each round's acceptance = `round_check` green, its baseline lines gone, prints in 4 looks beside the decided prints (`pf_all.jpg`, `v2_matrix.jpg`, `pf_cta.jpg`; for 4 the sheet Q1 picks).

Plan line per step («do esqueleto / feito aqui / n/a»): skeleton n/a (no new page; the Icons page is a dev page) · parts: feito aqui (kit) · look: tokens only · world n/a · visitor choices n/a (existing sound/vibration keys) · Editor: rows above · proof: guards above.

## Open questions (recommendation in bold)
1. **Q1 Top bar with filters has no decided print.** **Rec.: U-KIT-TOPBAR starts with a Unity option sheet (2-3 separator strengths, fade stop) on the Top bars page; he picks; then build.**
2. **Q2 Demo pages under §15?** **Rec.: yes, with their own baseline cleared by U-ICONS-DEMO** (they drift today and are the look reference he picks from).
3. **Q3 ZoomControlView (5 icon lines, domain UXML).** He wants camera zoom removed (U-AR-NOZOOM, plan stage). **Rec.: U-ICONS-2 skips it; U-AR-NOZOOM deletes it or moves it to `TsIconButton`.**
4. **Q4 Card icons: separate round or inside U-CL-CARD-2?** **Rec.: inside U-CL-CARD-2** (same files, one set of prints); `CardIconKeys` becomes aliases already in U-ICONS-1 so the card shows the new drawings at once.
5. **Q5 Editor home of Icons/Buttons.** **Rec.: two groups inside 1.2.4 Level 3 · Elements** (icons are level 3 like the disc), the function table read-only (a wall never changes a function's icon), the tints beside the group colours in 1.2.1; no new top-level node.
