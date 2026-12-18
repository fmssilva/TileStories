# U-MD9b · Animate, the skin: the family and its colour, the Checked form, the Animate page by group, Over the wall, the wall playing in the dock head · M+M · skin (two rounds)
Brief for two worker rounds, one file (**Opus · Opus**). **Refreshed 14 Dec (MD-L5b):** part 1 gains MD-648/666 (the card bar's defaults and the Editor's > 6 warning); MD-669 (Best of in About) and MD-649/650 touch part 2 only through U-MD4b's page and the dock head (read U-MD4b_go's refresh). Nothing else in MD-642..671 lands here.
**Refreshed 14 Dec (MD-L6) after U-MD4b p1 (8833ed2) and MD-672..682:** the order changed (MD-675: U-MD4b p1 ran before part 1), so part 1 also swaps the gallery's Strong stand-ins; part 2 mounts `AnimatePage` the way the gallery is mounted (the card's `PageSlot`, MD-677) and its dock half waits U-MD4b part 2. See «After 8833ed2» below; it is binding over the lines above it where they differ.
- **Part 1 (App tab + card pieces; no page):** the `animate` card family with its colour, the `animate` block kind and its 4.3 rows, the Checked form of Selected (MD-607) with the stand-ins it replaces, «New look…» in 5.1. Runs after U-MD4b p1b (one Unity owner; MD-675 moved U-MD4b p1 first).
- **Part 2 (the page):** step 1 the LivingRoom's draft Animate data; then `AnimatePage` (md-14), Over the wall + Real map, the wall playing (md-29), a screen row → the item page playing. **Runs after U-MD4b part 2** (the screen half needs part 1, built; the dock half needs part 2's dock mount) (`AnimatePage` = `MediaGalleryPage` in List view, MD-255: never a second page shell).

Read it whole first. Then read:
- `U-MD9.md` (the packet, with «Update 12 Dec», «Update 13 Dec» and «Update 13 Dec · MD-L2»: binding where they differ; this brief is binding over all);
- `U-MD9a_go.md` (the engine this skin draws: `AnimateSetSource`, `AnimateGroupRule`, `OverTheWallRule`, built af3b988);
- `U-MD7b_go.md` (the item page playing an animation: `AnimationViewRule`, `AnimationOverlay`, the «Watch it come alive · N» list);
- `U-MD3b_go.md` (the dock: `TsSheet` head states, `ControlRow`, progress edge, built c6a4bc7);
- `U-MD2b_go.md` (Segmented compact with counts MD-630, Field-button, `TsAnimatedIcon`, MD-629: the Checked form left out);
- `U-MD4b_go.md` (part 1 as built in 8833ed2 + p1b; «Part 2 after 8833ed2»): `MediaGalleryPage`, `MediaGalleryMount`, `PageSlot`, `GalleryTileRule`, `MediaTileView`;
- `_ledger.md`; `domains/media/_todo.md` (U-MD8b block: «Animate family colour»); `proj_guides/domains/media/arquivo/decisions.md`: the lines below, MD-575, MD-606..608, MD-621..630 and the line «Arq 14 dez» (line 35); `navbar.md` NB-99 (bar labels in the section colour, ≥ 7:1).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1: sheet + diff list), `editor-rows`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Media --focus Runtime/Rules Runtime/Sets Runtime/Page Runtime/Words Editor`
- `python tools/ctx.py Card --focus Runtime/Navigation Runtime/Blocks Runtime/Data`
- `python tools/ctx.py Services --focus Runtime/Ui/Components/Buttons Runtime/Ui/Components/Surfaces Runtime/Ui/Components/Lists Runtime/Ui/Components/Chips Runtime/Ui/Theme`
- `python tools/ctx.py Wall --focus Runtime/WallLife Runtime/Rules/WallLife Runtime/Data`

Never a bare `ctx.py Media`; never raise a cap.

**Order and gates:**
- Part 1: after U-MD4b p1b (one Unity owner); never together with U-MD4b part 2, U-MD5b or U-MD6c (U-MD6c and part 1 both touch the item page's buttons).
- Part 2: after U-MD4b part 2 (the dock mount) and after part 1. U-MD5b and part 2 never in one round.
- Gates: U-MD4b part 1 built (8833ed2) + p1b (running); U-MD4b part 2 go-plan ready (`U-MD4b_go.md` «Part 2 after 8833ed2»), not built.

## Look reference (`tools/sheet.py`; the mockup is the skin, never the Lab)
- **md-14** (`proj_guides/domains/media/screens/md-14-animate.jpg`): the Animate section on screen. Overline «ANIMATE» under the tile strip; the row = Segmented compact «Wall 3 · Pictures 4 · 3D 1» (counts after the words, MD-630) + the Field-button «Any time» with the filter glyph; three list rows (thumbnail with the kind glyph and its preview line, title, «where · when · duration», ▶ disc at the end); «OVER THE WALL» overline; chips «Real map» (map glyph) · «1755» (clock glyph) · «Rebuilding» · «Today», scrolling, fading at the right edge; the bar with Animate lit in its family colour.
- **md-29** (`proj_guides/domains/media/screens/md-29-wall-playing.jpg`): the wall playing in the dock. The hour pill at the top of the wall «1 November 1755 · 9:40» (clock glyph); the wall's cracks (the look); the dock's head row = ❚❚ (Selected, Checked: accent ring + ✓ badge) · ■ · ✦ Style · «0:14 / 0:40» | Compose · Full; the 3 pt accent progress on the dock's top edge; overline «PLAYING · THE WHOLE WALL»; the lit line «9:40 · the ground shakes for six minutes.» (read-along band) + the rest of the sentence; the playing row = accent ring + ❚❚ end disc (gold ring + ✓ badge = CTA + Selected, Checked); the other rows with ▶.
- **Looks + formats** (`_media.md` §1): md-14 `ly_ani_s_pd`, `ly_ani_s_yl`, `ly_ani_s_yd`; md-29 `ly_wall_w_pd`, `ly_wall_w_yl`, `ly_wall_w_yd` (all `proj_guides/_4.2_TileStories_Lab/design_review/md2_media/`).
- **Parts from other rounds** (read each; they win only on their part): `ly_ani_w_pl.jpg` (Animate in the dock at rest: numbered pins on the wall for the place's animations, MD-265 «Wall» group), `ly_ani_map_pl.jpg` (Real map on: the 1650 plan over the wall in a gold frame, the pill «The real map · 1650», the chip Selected with ✓ before the word), `ly_ani_item_pl.jpg` (the item page playing = md-08, built U-MD7b).
- **History read for this brief** (oldest to newest; carry each good detail): R2 `m5_fx_*` · R3 `m6_a_*` · R9 `m12_d_animate` · R10 `m13_a_rest/play/v2/v3` (time keys → Over the wall) · R11 `m14_ani_s/w/wp` · R12 `m15_ani_s/w/wall/item` · R13 `m16_ani_s/w/map/pics`, `m16_wall_w` (head row) · LY-MD `ly_ani_*`, `ly_wall_w_*`. Details carried: numbered pins in the dock (R13 `m16_ani_w` → `ly_ani_w`), the Real map gold frame + pill (`m16_ani_map`), the hour pill on the wall while playing (MD-199), the lit sentence under «PLAYING · …» (`m16_wall_w`), the playing row marked (MD-138). Dropped by later lines: Compose CTA and Styles in the list (MD-263/265), List ‖ Timeline (MD-265), the bar over the dock (MD-256 → MD-267), the reader dock (MD-217 → MD-267).
- **Sheets:** `python tools/sheet.py proj_guides/domains/media/screens/screens.json --unity-dir <your prints> --out <scratch> --only md-14` and `--only md-29`. Part 1 sheets for the stand-ins it replaces: md-08, md-23, md-24, md-05 (Parts/Tour), md-06 (Turn with the phone), md-03/04 (CC/Words keys). Diff list per element: same / not yet → block / wrong → fixed before the report.
- **Data differences are not skin wrongs:** the LivingRoom's names, dates and counts differ from the print (the print's «Wall 3 · Pictures 4 · 3D 1» is the Lab's set). The diff list names each «data: <what>».
- **No current print:** Reduce Motion (the calm look); the bar with 6 family entries + Guide at 390 pt (md-14 shows the bar of 6 of U-MD15, MD-228: a different order and no Visit). Build from the lines, mark «no print: lines X».

## Goal · part 1 (App tab + card pieces)
- **Family `animate`** (MD-358, MD-623; the developer's colour: md-14 rgb(147,50,34), «Arq 14 dez»):
  - `BuiltInFamilies.Animate = "animate"`, order 32 (after Media 30, before AR 35), `InNav` on, words `family_animate` («Animate» / «Animar»), icon = the Animate icon (`TsAnimatedIcon` key; it rests on its still glyph in the bar).
  - The theme gains `--ts-family-animate` and its variants `-ink`, `-text`, `-light`, `-light-2`, `-sweep`, `-glass` in light and dark, as every family has (find the six in `theme.json` for `--ts-family-media`). Base = rgb(147,50,34) in Premium light; every other value derived the way the media family's are derived from its base (read the relation, never guess).
  - **Unity ahead:** one line per token in `design_review/unity_ahead_tokens.md` and in `ThemeTableImport.UnityAhead` (MD-623 + «Arq 14 dez»).
  - Contrast on the final pixels: bar icon and label ≥ 7:1 in both modes (NB-99); text variant ≥ 4.5:1; icons ≥ 3:1. Fails → stop and report the pixels (never adapt).
  - The bar never shows an empty family (`CardNavModel`): a place with no animation has no Animate entry.
- **The card bar's defaults** (MD-648, MD-666; the bar is already configurable: 4.2 › Each section › On the bar / Bar Groups + Actions; 1.2.4 Navigation bar; `CardNavBarSettings.icon_color`, `NavBarRule.IconColour`): default Icon colour = Group (check `CardOptions.NavBarIconGroup` is the default: it is today), the Guide lit gold (as built), Animate in `--ts-family-animate`. **New: an Editor notice** on the bar rows when the bar would hold more than 6 entries with the Guide (MD-228): it warns, never blocks (find the bar rows' notice pattern in `editor-rows`; one notice, behaviour words, app-agnostic). Index line: the notice on `card.card-controls.navigation-bar-actions` / Bar Groups.
- **Block kind `animate`** (MD-575): the card's Animate section = one block of kind `animate` (look List; its page = `AnimatePage` in part 2; until part 2 the block draws nothing and the family stays out of the bar: no empty section). 4.3 Blocks › Animate › Filter (By group (default) · Chips · List ‖ Map) · View (List (default) · Grid): `card:blocks[animate].filter`, `.view`; empty = 1.2.12 › Animate (inherit, as built in U-MD9a; never a second value).
- **Checked form of Selected** (MD-607, adopted «Arq 14 dez»; MD-629 notes):
  - `TsIconButton` Selected gets a form `Checked` (no 5th state; `ButtonStateRule` keeps 4): icon buttons = a ✓ badge on the disc's top right + the accent ring (md-08, md-23, md-24, md-29); word buttons = ✓ before the word + accent ring on a light face (MD-594, md-22 «All», `ly_ani_map_pl` «Real map»).
  - The form is chosen by use, like «Selected: thumb»; the app default (painted strong, AT-25) does not change.
  - Stand-ins replaced in the same round, each with a before|after sheet: md-08 Animate, md-23 Full, md-24 ❚❚, MD-614 Parts · n / Tour · n, MD-616 «Turn with the phone», MD-594 CC/Words (`md-page__key--on` in `MediaPage.uss` / `TimeRows.On` becomes a client of the form, MD-335).
  - 1.2.4 Buttons › Selected › Form row (Strong (default) · Checked · Thumb), read only per use + ▶ demo (its index line below).
  - `TsChip` filter «on» already draws a check: compare it with the word-button form on the md-22 and `ly_ani_map_pl` prints; one look for both (the chip reads the form), never two checks.
- **«New look…»** (MD-357, MD-362): 5.1 an animation › Effect preset has «New look…»: adds an `EffectDefinition` to this wall's `wall-life.json › looks` and picks it; one Undo; 5.2 Media looks lists it with «Used by N».

**Not in part 1:** the page, the dock head row, the list, Over the wall, the data step.

## Goal · part 2 (the page)
- **Step 1 · draft Animate data (data only; LivingRoom; no media files made except text):**
  - The painting place (`Apps/LivingRoom/Data/places/painting.json`, «Ribeira Palace») gets animation records: 4 with `base.m` = one of its picture records (Pictures), 1 with `base.m` = its 3D record (3D), 1 `w:` record (Wall) «The earthquake» with `when` 1755 (stop `quake`), `length` 40, preset a seed look (`WallLifeLooks`), and a short timed transcript (a draft `.vtt` beside the others) for the lit line. Picture and 3D base records: the ones U-MD5b step 1 writes (`U-MD5b_go.md` step 1 is their one home; if this part runs first, write that step exactly as it says, then go on).
  - `Apps/LivingRoom/Data/wall-life.json` (new; the Wall Life format, `WallLifeDocument`): two uses on seed looks for the Wall group («The city rises again», «The great fire»), and one `map layer` look + use «The real map» on `images/paco_map.jpg` (the 1650 plan stand-in) with `when` 1650.
  - `time.json` is the Time domain's: never changed here. Today only the `quake` stop has a scene, so the hour chips are «1755 · Today» (the print's «Rebuilding» needs the `rebuild` stop to have a scene: data difference, named).
  - One record per file (MD-311): never a second record on a file that has one.
- **`AnimatePage`** = `MediaGalleryPage` (U-MD4b) in List view with the `AnimateSetSource` set (MD-255): the same head, the same row slot; on screen it is the Animate section of the card (md-14), in the dock the same page (MD-255 «tudo igual no ecrã e na doca»).
  - Row: `TsSegmented` compact with counts from `AnimateGroupRule.Groups` (only present groups; < 2 = no Segmented; opens in Wall) + `TsField` button «Any time» only when `AnimateGroupRule.AnyTime` (> 6).
  - List: `TsListRow` per item: thumbnail (the tile preview of U-MD4b; Reduce Motion = still) with the kind glyph; title; «where · when · duration» (where = `AnimateSetSource.Source` words «the whole wall» · «the wall around it» · the place's name; when = `MediaWhenRule`; duration = `length`); end disc ▶ (`TsIconButton`); the playing row = accent ring + ❚❚ CTA + Selected, Checked (MD-138, md-29).
  - No Compose and no Styles in the list (MD-263); no List ‖ Timeline (MD-265).
  - **Over the wall** (inside Wall only): overline «OVER THE WALL»; `TsChipRow` of `TsChip` filters from `OverTheWallRule.Chips` (MD-621 `wordOf` = `TimeWords.Name`): Real map (map glyph) · hour chips (clock glyph on the first) · Today; fade at the far edge.
    - Real map on = the map-layer use told to play (`EffectDirector.Told`, the one entry; never a second player) + the pill «The real map · 1650» at the wall's top + the gold frame (`ly_ani_map_pl`); the chip Checked.
    - An hour chip = `TimeState` through `TimeSweepRunner` (the one sweeper); Today returns to now.
  - In the dock at rest: numbered pins on the wall for the place's own animations (`ly_ani_w_pl`; `TsPointMarker` numbered, MD-405; tap = play that row).
- **The wall playing** (md-29, MD-267): a Wall row ▶ → `EffectDirector.Told` = that use (or the `w:` record's look) and `DockHeadRule.Of(..., playing: true)` = `PageControls`:
  - `TsSheet.ControlRow` (built, U-MD3b) holds ❚❚ (Selected, Checked) · ■ · ✦ Style · «0:14 / 0:40» | Compose · Full; the head row cross-fades 200 ms; progress = `TsSheet.Progress` (3 pt accent on the dock's top edge).
  - Style shows only when the item has styles (`animation.styles[]`); Compose = the «Coming soon» state (MD-489; Compose is the Album domain's); Full = the wall without the dock (`FullViewRule`, as the item page's Full).
  - Overline «PLAYING · <where>» + `TsReadAlong` lit line from the transcript (`ReadAlongBandRule`); no transcript = no lit line.
  - The hour pill «<date> · <time>» at the wall's top while it plays (the wall's time pill: find its owner in WallTime/Wall before drawing; one pill element, never a second).
  - ■ returns the filter row; the budget refusing (`EffectBudgetRule`) = a notice with the reason, never stacked (packet «Risks»).
  - On screen the same row sits in the section's head (MD-267).
- **Item animations:** on screen a Pictures/3D row opens that animation's item page playing (`MediaService.Open` + `AnimationViewRule.OnAnimate`, built U-MD7b; MD-236). In the world: the piece stays, the tab under it shows the same buttons (stub; the flight is U-MD10).
- Reduce Motion: the look's `calm`/`reduced` (MD-357); pins and chips still.

## After 8833ed2 (Média lead, 14 Dec · MD-L6)
**U-AT3 (MD-L7):** the bar labels in their button's colour (AT-62, MD-687: the chosen label in the group colour and bold, the Guide dark gold), the chosen contour (soft blur) and the Checked ring's rim follow the **App-tab default (U-AT3)**, never a local style. Part 1 adds only the Animate family's colour tokens; the label and contour drawing is U-AT3's. Part 1 runs after U-AT3. The Checked form stays part 1's (MD-607); if U-AT3 already redraws the Selected states (AT-61 «botões nos 4 estados»), part 1 adds the Checked form on top of U-AT3's states and swaps the stand-ins.
**Part 1**
- **More stand-ins to swap** (U-MD4b p1 ran first, its question 1 case): md-22 «All» on the kinds rail and the chosen kind (`GalleryFilterBar.cs`, Strong stand-in) wear the Checked form; the gallery's chips and the rail read the same form (one check). Sheet: md-22 before | after | mockup (beside the six of «Goal · part 1»).
- **The bar:** the card bar's Media now opens the gallery through `PoiCardHost.OpenGalleryFromBar` (8833ed2). Part 1 adds the `animate` family but, as written, no bar entry until part 2 (no empty section); `OpenGalleryFromBar` stays Media-only in part 1.
- The bar's order and Visit leaving it stay U-MD15's (MD-228); the prints of part 1 show today's order (name it «not yet → U-MD15»).

**Part 2**
- **Where `AnimatePage` shows on the screen:** as the gallery (MD-677, MD-638 (a)): in the card's `PageSlot` through **the same `MediaGalleryMount`** (it gains the Animate set and the List view; never a second mount); the card bar's Animate → `OpenGalleryFromBar` extended to the `animate` family (one method, two families); the head keeps the card's ⌄ and the compact strip (MD-677); md-14 = this.
- **List view:** `MediaGalleryPage` gains the List view (MD-255) next to its grid; the Animate set = `AnimateSetSource`; the Grid ‖ Timeline `Views` hide in List (md-14 has the group Segmented instead, MD-630).
- **Row thumbnails** = `MediaTileView` still (the tile piece; preview per MD-346 when in view, Reduce Motion still); a 3D base = the cube glyph `model3d` and the beige stage (MD-679); never a second thumbnail.
- **Data:** the picture bases are the dated `m_painting_*` records (8833ed2); the 3D base needs a record for the arch model (none exists): write it here (one record per file, MD-311), with `when` from the 3D block's caption, and say so. `TsDemoRing` (the Best of's hand demo) is not used here.
- **The dock half** (rest pins, md-29 wall playing) needs U-MD4b part 2's dock mount: if part 2 has not been committed, stop after the screen half and report.

## Decisions (verbatim in `U-MD9.md` and `U-MD9a_go.md` unless quoted here; tick each in the plan: applied / later block / [!])
- [ ] MD-68, MD-79, MD-80, MD-199, MD-236, MD-255, MD-256, MD-263, MD-265, MD-328: verbatim in `U-MD9.md` «Decisions».
- [ ] MD-267, MD-357, MD-358, MD-575, MD-576: verbatim in `U-MD9a_go.md` «Decisions».
- [ ] MD-137 · Ícone Animate novo = bola a saltar numa moldura de filme (6 fotogramas, 0,9 s, 2 voltas e para no 3.º; Reduzir movimento = fotograma parado); usado no botão Animate, no filtro Animations, nas miniaturas e na lista (em vez de ▶) · (…) · rec. · MD9 (comentário 8)
- [ ] MD-138 · Lista das animações no painel: título «Watch it come alive · N» (…); cada linha com o ícone Animate; a que toca fica marcada com ❚❚ · (…) · rec. · MD9 (comentário 8)
- [ ] MD-140 · Repetir: por predefinição do efeito (ambiente repete: luzes, água; história toca 1× e acaba em «Again») (…)
- [ ] MD-153 · Animate: tocar rola o painel de descrição até à lista (…) · U-MD7a/7b (built; the screen row lands on it)
- [ ] MD-217, MD-218 · superseded (→ MD-256 → MD-267; → MD-255): records only.
- [ ] MD-46, MD-49, MD-55, MD-69, MD-94, MD-117 · superseded (→ MD-79, MD-80, MD-115, MD-139): records only.
- [ ] MD-251 · Aba de botões debaixo da peça (…) → the world tab is U-MD10's; here the stub only.
- [ ] MD-346 · Pré-visualização a mexer nas listas (…) · the row thumbnails = U-MD4b's tile previews.
- [ ] MD-405 · Point marker (built U-MD6b) · the numbered pins in the dock.
- [ ] MD-489 · States › Empty «Coming soon» (built U-MD6b) · Compose's state.
- [ ] MD-594, MD-607, MD-629 · the Checked form (part 1).
- [ ] MD-621, MD-622, MD-623 · U-MD9a (built; MD-623 lands here).
- [ ] MD-630 · Segmented compact with counts (built U-FX5).
- [ ] MD-648, MD-666 (verbatim in `media.md`): the card bar's defaults + the > 6 warning (part 1).
- [ ] Arq 14 dez (media.md line 35) · «cor do Animate = md-14 rgb(147,50,34)» · «MD-607 Checked ✓» (provisional; a change at 10:00 redoes only that part).
- [ ] NB-99 · bar icons and labels in the section colour, ≥ 7:1.
- [ ] MD-632 · U-MD9b in two rounds (MD-L4): part 1 (family + colour, block kind, Checked form + stand-ins, «New look…») runs before U-MD4b; part 2 (data step, page, wall playing) after U-MD4b · líder Média (MD-L4) · U-MD9b
- [ ] MD-675 (U-MD4b p1 first), MD-677 (the page in the card, ⌄), MD-679 (one stage token), MD-681 (`MediaHighlightsRule.Lead`, one reader): verbatim in `media.md`.
- [ ] MD-633 · U-MD9b draft Animate data on the LivingRoom (painting place records + `wall-life.json` uses + a map-layer use on `paco_map.jpg`); `time.json` untouched (hour chips = stops with a scene) · líder Média (MD-L4) · U-MD9b

### How the lines land here
- **Applied, part 1:** MD-358/623 (family, colour, tokens), MD-575 (block kind, 4.3 rows), MD-607/594/629 (Checked form, stand-ins swapped), MD-357/362 («New look…»), MD-632.
- **Applied, part 2:** MD-255 (page = gallery page in List), MD-263, MD-265 (groups, Any time, Over the wall in Wall), MD-199 live parts (order, the wall changes, hour pill), MD-267 (head row, progress edge, ■ returns filters), MD-256 live part (screen row → item page playing; MD-236), MD-138 (playing row), MD-137 (icon in the list thumbs), MD-328 (uses read, never copied), MD-405 (pins), MD-489 (Compose state), MD-621, MD-633.
- **Later:** U-MD10 (the world flight + tab under the piece, MD-251/256), U-MD15 (bar of 6 order, MD-228; md-14's bar order), Album (Compose).
- **N/A, superseded:** MD-46/49/55/69/94/117/217/218; MD-199 Compose CTA + Styles; MD-255 List ‖ Timeline, groups «The wall around it · Its items».

## What exists
| Piece | State |
|---|---|
| `AnimateSetSource`, `AnimateGroupRule`, `OverTheWallRule` (+ `wordOf`) | existe: Media/Runtime/Sets, Media/Runtime/Rules (U-MD9a af3b988) |
| 1.2.12 / 3.1.8 Animate › Filter · View rows, `MediaKitData.animate` | existe: Media/Editor (U-MD9a) |
| `AnimationViewRule`, `AnimationOverlay` (+ `Painter` seam), «Watch it come alive · N» | existe: Media/Runtime/Rules, Media/Runtime/Page/Pieces (U-MD7a/7b) |
| `TsSheet` dock (`Head`, `ControlRow`, `Progress`), `DockHeadRule` | existe: Services/Runtime/Ui/Components/Surfaces (U-MD3b c6a4bc7) |
| `TsSegmented` compact + counts, `TsField` button, `TsAnimatedIcon`, `TsCountdownPill`, plain icon button | existe: Services.Ui (U-MD2b a6d7ec5, U-FX5 9a34871) |
| `TsListRow` (Expanded/About/Progress, end-disc column) | existe: Services/Runtime/Ui/Components/Lists (U-MD7b, U-MD3b) |
| `TsChip` (filter, check when on), `TsChipRow` (scroll + fade) | existe: Services/Runtime/Ui/Components/Chips |
| `TsIconButton` + `ButtonStateRule` (4 states) | existe: Services/Runtime/Ui/Components/Buttons (no Checked form: MD-629) |
| `md-page__key--on` stand-in | existe: Media/Runtime/Page/MediaPage.uss:149, TimeRows.cs:90 (becomes a client) |
| `TsReadAlong` + `ReadAlongBandRule` | existe: Services/Runtime/Ui/Components/Type |
| `TsPointMarker` (numbered) | existe: Services.Ui (U-MD6b) |
| `EffectDirector.Told` (the one entry to play a use), `WallLifePlayer`, `WallLifeLooks` (seed), `EffectKinds.MapLayer` | existe: Wall/Runtime/WallLife, Wall/Runtime/Rules/WallLife, Services/Runtime/Rules/Effects |
| `TimeSweepRunner`, `TimeState` | existe: WallTime/Runtime/State |
| `BuiltInFamilies` (no `animate`; colour token `--ts-family-<key>`) | existe: Card/Runtime/Navigation/BuiltInFamilies.cs |
| Family tokens (`--ts-family-media` + 5 variants per mode) | existe: Services/Editor/Theme/LabExport/theme.json → the generated theme |
| `ThemeTableImport.UnityAhead`, `unity_ahead_tokens.md` | existe |
| `MediaGalleryPage` (Grid ‖ Timeline `Views`, Field, `GalleryFilterBar`, grid of `MediaTileView` shaped by `GalleryTileRule`; no List view) | existe: Media/Runtime/Page (U-MD4b p1 8833ed2); the List view is this part's |
| `MediaGalleryMount` (the page in the card's `PoiCardSheetView.PageSlot`), `PoiCardHost.OpenGalleryFromBar` (`GroupTapped` → `NavBarView.GroupIntercept`) | existe: AppShell/Runtime/AppMediaHost.cs, Card/Runtime/Sheet/Screen, Card/Runtime/Navigation/Screen (8833ed2): the Media family only today |
| The gallery in the dock | not yet: U-MD4b part 2 (this part's dock gate) |
| Strong stand-in on the gallery's «All» and the kinds rail | existe: Media/Runtime/Page/GalleryFilterBar.cs (8833ed2): part 1 swaps it |
| Cube glyph `model3d` (3D kind), `TsBadge.Icon`, the 3D/360 stage token (MD-679, `md-tile--stage`) | existe: UiIcons.cs, TsBadge.cs, Media/Runtime/Page/MediaTile.uss (8833ed2) |
| Dated picture records on the painting place (`m_painting_1..9`, video `m_painting_8`), the 360 `m_lamp_4` | existe: Apps/LivingRoom/Data/media (8833ed2) |
| A 3D record for the painting place (the arch model) | nada encontrado: no `kind:"model"` record in Apps/LivingRoom/Data/media |
| LivingRoom `wall-life.json`, animation records | nada encontrado: `find Apps -iname "*wall-life*"` (none); LivingRoom `media/` = 16 records (8833ed2), none `kind:"animation"` |
| `AnimatePage`, the Checked form, `--ts-family-animate` | nada encontrado: `class AnimatePage\|Checked\b` under `Services/Runtime/Ui`, `family-animate` under `Framework/**` |

## Files
- **Part 1:**
  - change: `Card/Runtime/Navigation/BuiltInFamilies.cs` (+ words, icon key); the theme (find where `--ts-family-media` is written for the runtime: `theme.json` export + `Theme.default.asset`/`.uss`); `Services/Runtime/Ui/Components/Buttons/TsIconButton.cs` + its USS (form Checked); `TsChip` (reads the form, if they differ); `Media/Runtime/Page/MediaPage.uss`, `TimeRows.cs` (client); the md-05/06/08/23/24 stand-ins (find each by `md-page__key--on` and the Strong stand-in comments of U-MD8b); the card block kind `animate` (`Card/Runtime/Blocks/…`, look List) + 4.3 rows; `Media/Editor` 5.1 «New look…»; index lines; `unity_ahead_tokens.md`; `ThemeParityTests`.
  - tests: `FamilyIconAndWordsTests`, `BuiltInFamiliesTests` (6 entries: test follows MD-358/623, quote the IDs), new `ButtonCheckedFormTests` (EditMode, the class per use).
- **Part 2:**
  - data: `Apps/LivingRoom/Data/places/painting.json` (media blocks only if the set needs it), `Apps/LivingRoom/Data/media/*.json` (new animation records), `Apps/LivingRoom/Data/wall-life.json` (new), one draft `.vtt`.
  - create: PlayMode `AnimatePageSceneTests` (AppShell, beside `MediaGallerySceneTests`); `AnimatePage` = a name for `MediaGalleryPage` in List view with the Animate set, never a second shell (a thin `AnimatePage.cs` only if the List view needs its own class, named in the report; USS in `MediaGallery.uss`).
  - change: `MediaGalleryPage.cs` (List view), `AppShell/Runtime/AppMediaHost.cs` (`MediaGalleryMount`: the Animate set; the dock via U-MD4b part 2's branch), `Card/Runtime/Sheet/Screen/PoiCardHost.cs` (`OpenGalleryFromBar` + the `animate` family); the card's `animate` block; words in `Media.words.json` («OVER THE WALL», «PLAYING · {where}», «The real map · {date}», «the whole wall», «the wall around it»).

## Index change (applied by the Architect at the go)
- Part 1: `card.blocks.animate-filter`, `.animate-view` (unity column: inherits 1.2.12); `app.design-system.components.buttons.selected-form` (ro + ▶); `library.all-media.record-animation-preset` «New look…» (help: MD-357); the family's 4.2 Sections row if the index lists families there.
- Part 2: none new (the page reads the built rows).
- Counts + `EDITOR_INDEX.md` (render_index.py).

## Steps
- **Part 1:**
  1. Family tokens (derived, contrast measured) + Unity-ahead lines; family registered; card bar print with and without animations.
  2. Checked form + 1.2.4 row; stand-ins swapped, one sheet each (before | after | mockup).
  3. Block kind `animate` + 4.3 rows (dark skin prints).
  4. «New look…» (5.1) with one Undo.
  5. Walk; tests.
- **Part 2:**
  1. Draft data (step 1 above); log the set `AnimateSetSource.Set` gives for the painting (ids, groups, chips).
  2. `AnimatePage` on screen (md-14) → sheet + diff list.
  3. Over the wall: Real map on/off, hour chip sweep.
  4. In the dock: rest (pins), the wall playing (md-29) → sheet + diff list.
  5. Screen row → item page playing; world stub.
  6. Walk; tests.

## Visual walk (phone portrait, Premium light first, then the four looks; **dark skin** for Editor rows)
- **Part 1:**
  1. Bar with Animate lit (rgb(147,50,34) at Premium light) and its label ≥ 7:1 in the 4 looks; a place without animations has no Animate entry. [prints ×5 + measures]
  2. Checked form: md-08, md-23, md-24, Parts/Tour, Turn with the phone, CC/Words: before | after | mockup. [sheets ×6]
  3. 4.3 Animate rows inherit 1.2.12; a change marks «changed». [prints]
  4. «New look…» adds a look, picks it, one Undo removes it. [yes/no]
- **Part 2:**
  1. md-14 sheet: overline, Segmented with counts, Any time only > 6, rows, Over the wall chips. [sheet + diff list]
  2. One group only = no Segmented; opens in Wall. [print]
  3. Real map: the plan over the wall + pill + gold frame; chip Checked; off again. [prints ×2]
  4. An hour chip sweeps the wall (log `TimeState`); Today returns. [log]
  5. Dock at rest: numbered pins; a pin tap plays its row. [print + yes/no]
  6. md-29 sheet: head row cross-fade, ❚❚ Checked, progress edge, lit line, hour pill, playing row. ■ returns the filters. [sheet + frames]
  7. Screen: a Pictures row opens the item page playing (md-08). [print]
  8. Reduce Motion: the calm look; pins and chips still. [print, «no print» marked]
  9. Budget refusal: the notice. [print]

## Tests (feature tier)
- **Part 1:**
  - EditMode, new: `ButtonCheckedFormTests`. Changed (quote MD-358/623): `BuiltInFamiliesTests`, `FamilyIconAndWordsTests`, `ThemeParityTests` (UnityAhead).
  - EditMode, kept: `ButtonStateRuleTests`, `CardNavModelTests`, `ThemeContrastTests`, `MediaKitRowsTests`, `EditorRowBindingTests`, `LiteralGuardSpecTests`, `UiKitGuardTests`, `RulePurityTests`.
  - PlayMode, kept: `PoiCardNavBarSceneTests`, `MediaItemPageSceneTests` (the swapped stand-ins).
  - **Planted break, seen red once:** the Checked form drops the ✓ badge → `ButtonCheckedFormTests` red.
- **Part 2:**
  - EditMode, kept: `AnimateGroupRuleTests`, `OverTheWallRuleTests`, `AnimateSetSourceTests`, `DockHeadRuleTests`, `WallLifeDirectorTests`, `WallLifePlayerTests`, `ServicesEffectBudgetTests`, `RulePurityTests`, `AssemblyLevelTests`, `EditorRowBindingTests`, `StaticStateGuardTests`, `DomainCategoryGuardTests`.
  - PlayMode, new: `AnimatePageSceneTests` (real taps: a group; Real map on/off; a Wall row → head row PageControls + progress + ■ back; a pin; a screen row → item page playing).
  - PlayMode, kept: `EffectDirectorSceneTests`, `PoiCardNavBarSceneTests`, `MediaItemPageSceneTests`.
- `ThemeContrastTests` is EditMode in the namespace `TileStories.Tests`; `WallLifePlayerTests` is EditMode.
  - **Planted break, seen red once:** ■ leaves the head in `PageControls` → `AnimatePageSceneTests` red.
- Filters: build them from the names above (`TileStories.Editor.Tests.<Name>` / `TileStories.Tests.<Name>`); check each name's namespace in its file before a run.

## Out of scope
- U-MD4b (the gallery page itself, tile previews, landings).
- U-MD10 (the world flight, the tab under the piece), U-MD15 (bar of 6 order), Album (Compose), the zone's animations (MD-29/38), Wall Life authoring beyond «New look…».
- `time.json` stops and scenes (Time domain).

## Stop condition
- **Part 1:** stop and report when the family, the Checked form (+ every stand-in sheet), the block kind rows and «New look…» are done and the filters are green.
  - The family colour fails contrast in a look → stop, report the pixels and the four values tried.
  - More than 6 entries with the Guide: the Editor warns (MD-666), the runtime does not change. If the 6 entries (5 families + Guide) do not fit at 390 pt without changing the bar's look → stop, print, ask (no adaptation).
- **Part 2:** stop and report when md-14 and md-29 sheets are judged, the walk is all yes or named, and the filters are green.
  - Started before U-MD4b is committed = wrong order: stop.
  - Playing a wall animation needs a Wall change beyond calling `EffectDirector.Told` → stop, report.

## Report
`round-close`, plus: the ID checklist; the family token table (values, contrast per look); every stand-in sheet (part 1); md-14 / md-29 sheets + diff lists; the set log from step 1; the MD-328 mapping as built (row → record or use); planted-break evidence; XML paths; learning notes.

## Open questions (recommendation taken; go on)
1. The Checked form lands in part 1 here (it is an App tab piece, and md-29 is its most visible use) vs a round of its own. Rec.: here, with every stand-in swapped in the same round (one form, one sweep). If U-MD4b runs before part 1, U-MD4b uses the Strong stand-in for md-22 «All» and part 1 swaps it too.
2. The earthquake as a `w:` animation record (it has a transcript and a length) and the quiet ones as Wall Life uses (MD-328 both read by `AnimateSetSource`). Rec.: yes; a use carries no transcript.
3. Full on a wall animation = the wall without the dock (`FullViewRule`, as the item page) vs the dock to Full. Rec.: the wall view.
4. Style with no `styles[]` = hidden (rec.) vs disabled.
