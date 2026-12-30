# Search + Filters · study (29 Dec, planning only; built later)

> **Superado (30 Dez):** a casa do domínio é `../_search-games.md` (v2: inventário, 6 dimensões, sincronia com o Tempo, D1-D7). Este ficheiro fica só como fonte.

> ## Tens de decidir (só isto)
> 1. **One filter model for the whole app (wall, gallery, dock, results)?** → **Rec: yes.** One `FilterState` + one pure `FacetRule` (any value within a group, every group across) + counts. Media's `GalleryFilterRule` and Find's `FilterFacetEvaluator` become clients. Today there are 3 copies (Find, Media, Lab).
> 2. **Which filter groups does the visitor see on the wall?** → **Rec v1: Category (main + Also) · When (Time's part) · Today (standing / altered / lost) · any Keyword Field ticked «Filter».** The badge, outline-status and hierarchy-level groups leave the visitor UI: they are author words, not visitor questions. Interests come once `_4.7` §6.6 data exists.
> 3. **Where do results show?** → **Rec: the wall is the result.** Places that do not match dim to the wall-dim token; they are never hidden by default. The list is the «results» page (path type decided 22 Dec) on `TsScrollPage`: it opens in the dock at Half, over the wall, and goes Full as a page. The List / Map / Highlight switch and Find's own minimap go away.
> 4. **The filter row in the top bar: one summary button or loose chips?** → **Rec: one summary button** «Religious · Baroque · 3 ⌄» + ✕, in `TsTopBar.Filters`. This is the gallery's pattern. It shows only while a filter is on.
> 5. **What does search find in v1?** → **Rec: places + media records** (title, kind, place). Sections and game details come later. A game's hidden answers are left out once games exist (`_4.6` S8).
> 6. **The mic in the search field?** → **Rec: one speech owner (the Guide's).** The mic fills the field; a question goes to Ask. Find keeps no speech code.
> 7. **Sorting?** → **Rec: in lists only** (results, gallery). The orders: Nearest (the default with the camera) · Story order · Oldest · Newest; the dates come from Time. The wall has no sort.
> 8. **Are filters remembered?** → **Rec: never saved** (session only, like the gallery). Recent searches stay on the device, and Forget clears them. The `find.view` key goes.
> 9. **Selection (tap, dim the others, zoom-on-select): should it leave Find?** → **Rec: yes, to On tap.** Find only hands over a result set.

Prints: `img/01…06` (made with `mockups/build_mockups.py`, reusing the Time study's look CSS so both studies use one language). Premium light, Premium dark, Playful light, Playful dark side by side.

---

## 1 · Evidence: what exists

| Part | Where | State |
|---|---|---|
| Finder (index, prefix, typos, synonyms, ranks, «Found by») | `Framework/Find/Runtime/Index/POISearchIndex.cs`, `SearchKeywordSources.cs` | built, well tested (`SearchEngineTests`) — **keep** |
| Result set (query + filters → ids, relax hint) | `Find/Runtime/Query/ResultSetCoordinator.cs` | built — keep, feed it `FilterState` |
| Wall facets: category · badge · status · level · keyword fields | `Find/Runtime/Rules/FilterFacetEvaluator.cs` | built — 1 of 3 filter models |
| Gallery filter: kind · period · order | `Media/Runtime/Rules/GalleryFilterRule.cs`, `Page/GalleryFilterBar.cs` | built — 2 of 3 |
| Lab filter: cats (+Also) · interests · fate · today · eras · section | `lab_src/src/world/find-plan.js` `facetFilter` | built — 3 of 3, the most complete design |
| Kit: filter panel | `Services/…/Nav/TsFilterPanel.cs` (head · kinds · body · foot) | used by the gallery only |
| Kit: top bar search row + filter row | `TsTopBar.Search(field, filter, discs)`, `TsTopBar.Filters(row)` | built (TOPBAR-C/D, DOCKHEAD) |
| Kit: chips, field, list row, mini plan | `TsChip`, `TsChipRow`, `TsField` (search), `TsListRow`, `TsMiniPlan` | built |
| Find's own tray, list, view switch, minimap | `FilterTrayView`, `ResultsListView`, `ViewModeControl`, `MinimapView` + `MinimapLayout` | **duplicates of kit parts** |
| Main-screen search | `SearchUIHost` (own `UIDocument`, `SearchUI.uss`, own row); `MainScreenHost` finds it with `FindFirstObjectByType` | **outside the top-bar skeleton**; Playful-dark legibility defect (BOARD 29 Dec, U-APP-TOUR) |
| Voice | `VoiceSearchController`, `DebugTranscriber`, `TranscriberFactory` (no device backend) | second speech path next to the Guide's |
| Selection bus + alpha | `SelectionEventBus`, `SelectionHighlightController` (the one alpha writer) | good rule; wrong domain |
| Settings | `FindRegistrations`: `find.view` (list/map), save slice `find` (recent, last view), metric `search.use` | `find.view` becomes dead with Q3 |
| Editor | App › Find (1.3.7), `POIEditorToolWindow.SearchFilter*.cs`: 8 sub-foldouts, 36 fields, each with a real test | too wide (selection, minimap, voice, views belong to others) |
| Path | «results» page type decided (`navbar/_navbar.md` §3, 22 Dec) | not built |
| Time | `time/_time.md`: «fits this period» moves to `WallTime`; one period choice for the app | Time owns the period rule |

**Duplications to remove:** 3 filter models · 2 filter panels (tray vs `TsFilterPanel`) · 2 minimaps (`MinimapView` vs `TsMiniPlan`) · 2 search rows (`SearchUIHost` row vs `TsTopBar.Search`) · 2 speech paths · the List/Map/Highlight modes over a wall that already highlights.

**Kept from the old studies:** the ranking (`_2.6` §4), the combobox with ≤ 5 rows + «Ask Azu» (`_4.6` S1), near-you ranking (`find-plan.js`), facets OR/AND + counts per chip (`_4.7` §6.6). **Dropped:** the search map + loupe (`_4.6.1` B5; the minimap belongs to the world container), My list / Go (Routes domain).

---

## 2 · The recommended whole

### 2.1 Search over the camera — `img/01_search_typing.jpg`
![](img/01_search_typing.jpg)
- Look here for: the field focused (accent ring), ≤ 5 suggestion rows under it, «See all …», «Ask Azu».
- Each row: category disc · name with the typed letters in bold · why it matched («keyword», «same as church») · distance or «on screen».
- Typing lights the matches on the wall live; the others dim.
- Tap a row: the wall turns to the place (chevron if it is off screen, Helpers) and On tap opens.
- Enter or «See all» opens the «results» page.
- Kit: `TsTopBar.Search` + a **new kit option: suggestions under a `TsField` search** (a `TsPanel` of `TsListRow`); today `SearchOverlayView` builds it by hand.

### 2.2 Results on the wall + the filter row — `img/02_results_on_wall.jpg`
![](img/02_results_on_wall.jpg)
- Look here for: the field keeps the query, with ✕ and the filter tool's count badge; line A, then **one summary button** + ✕; matches ringed in gold, the rest dimmed; one pill «3 places · 4 media ⌃» opens the list.
- The filter row is the same `TsTopBar.Filters` band in the gallery, the dock, the results page and the main screen.

### 2.3 Results list: the «results» page — `img/03_results_dock.jpg`, `img/05_results_page.jpg`
![](img/03_results_dock.jpg)
![](img/05_results_page.jpg)
- Look here for: the dock at Half with the wall still visible above; groups PLACES · n and MEDIA · n; the sort button in the head; Full = the same page with a path («Home ›»), the search row and the filter row in the top bar.
- Rows: `TsListRow` (thumbnail with category dot, name, category · date, distance). Media: the gallery's tiles (a call to the Media owner, never a copy).

### 2.4 The filter panel — `img/04_filter_panel.jpg`
![](img/04_filter_panel.jpg)
- Look here for: **one `TsFilterPanel`** skeleton. Head = the summary button (open ⌃) + Clear. Kinds = category discs (in the gallery: media kinds). Groups: WHEN (Time's part, era keys) · TODAY · each keyword field marked Filter. Foot = «n places · n media» + ⌃ (+ the order only in lists).
- Each chip carries its count for the current query (`findFacetCounts`); a chip with 0 still shows, quieter.
- Nothing matches → the panel's foot says it and offers «Remove <last filter>» (fixes `_2.6` §10, «the tray covers the relax button»).

### 2.5 Options also looked at — `img/06_options.jpg`
![](img/06_options.jpg)
- **A (rec)** the wall is the result + one summary button.
- **B · today's List/Map/Highlight over the camera:** it covers the wall; three modes for one result set.
- **B · hide the others:** the wall loses its context. It stays an Editor option (Filtered-out: dim · hide).
- **B · loose chips row:** a second part the gallery does not have; it grows without end.

---

## 3 · The six dimensions

**Design and kit (one filter skeleton, everywhere)**
- The closed state is a summary `TsField` button + ✕ in `TsTopBar.Filters`. The open state is `TsFilterPanel`.
- The panel gains generic groups: `AddGroup(title, chips, note)` with `TsChipRow` + `TsChip` (filter kind, count value).
- The gallery's `GalleryFilterBar` becomes a client of the same groups; its kinds and periods stay its content.
- New kit option: search suggestions under `TsField` (search kind). Wall dim = one token for both selection and filter (today `dim_alpha` ×2 in the config, a look value outside the kit).
- No look argument in any client. 4-look prints on an App-tab demo page first.

**Code (one owner per function)**
- Filter core → `Framework/Services/Runtime/Filter/`: `FilterState`, `FacetRule`, `IFacetSource`. Owner: this domain (`owners.json` «filter»). Sources: Wall (category, today, keyword fields), WallTime (period, read from Time's one period state, never copied), Media (kind).
- Find keeps the finder + `ResultSetCoordinator` + a `FindSession` per wall (query, filter, result set; replaces the state now in `SearchUIHost`). It also builds the «results» page on `TsScrollPage` + `PathPage`.
- To remove: `SearchUIHost` own document + `SearchUI.uss`, `FilterTrayView`, `ResultsListView`, `ViewModeControl`, `ViewModeParser`, `MinimapView`, `MinimapLayout`, `SearchPanelsRule` (most), `FindActions.Map`, `VoiceSearchController`, `DebugTranscriber`, `TranscriberFactory`, `VoiceActivityIndicatorView` (about 1,000 of about 2,600 lines in `Find/Runtime`).
- To move: `SelectionEventBus`, `SelectionHighlightController`, `ZoomOnSelectController` → On tap. The alpha rule keeps one writer, and Find hands it the result set.
- The main screen composes the search through `TsTopBar.Search`. `MainScreenHost`'s `FindFirstObjectByType<SearchUIHost>` goes.
- The finder also indexes media records (`MediaSet` titles, kinds, place) as entries of kind `media`.

**Editor (App › Find, 1.3.7)**
- Keep: Search (match words, partial words, typos, no-results texts) · Filters (the groups the visitor sees: Category · When · Today · keyword fields; Filtered-out: dim · hide) · Suggestions (rows max, recent count, Ask row) · Keywords & Synonyms · Test (search demo).
- Move out: Selection → On tap · Minimap → 1.2.8 Off the wall (wall plan, already there) · Voice → Guide · Results & Views → gone.
- Per POI: Summary & Keywords stays. Category gets «Also» (≤ 2 chips; `_4.7` §6.6).
- Each change keeps the one-real-test-per-field guard (`SearchSettingsFieldTests`; the field count drops from 36 to about 15).

**Data (what can be filtered)**

| Group | Field | File | Owner |
|---|---|---|---|
| Category | `category` + new `also_categories` (≤ 2) | `places/<id>.json` | Markers taxonomy |
| When | `built`, `lost_in` (places), `when` (media) | places, `media/<home>.json` | Time (`WallTime` period rule) |
| Today | `today.state` (standing · altered · gone) | places | Time data, read here |
| Keyword field | `search_keyword_fields` whose field has `filterable` | places + `wall.json › search_fields` | Find |
| Media kind | the record's kind | `media/<home>.json` | Media |
| Interests (later) | the roll-up of the blocks' interests | places / blocks | `_4.7` |

- Searchable but not filterable: name, short name, summary, keywords, synonyms, category words, media titles.
- Never filterable: badge, outline status, hierarchy level, position (Q2).
- Config: `wall.json › select_filter_search` shrinks (one migration script, no shim).

**Settings**
- No row on the Settings page. Remove `find.view`. The save slice `find` keeps only the recent searches (Forget clears them). Filters are session-only (Q8).

**Navigation**
- «results» = a path type: `Home › Results`; its address holds the query + the filter.
- Place row → On tap on the wall; the dock drops to its low row. Media row → the Media item page (`Home › Results › item`); ‹ returns to the results as you left them (`PathPage`: scroll, filter, group).
- ‹ on results → the wall, with the query and the filter still on. ✕ in the field clears both. In the dock, ‹ closes the filter panel first (DOCKHEAD rule).

---

## 4 · Boundaries

- **Time:** owns the period rule, the period state and the WHEN body part. This domain only places it as a group and reads it as a source. (`_time.md` U-TIME-FIND becomes part of U-FIND-2 below.)
- **Media:** owns the gallery's content (kinds, periods UI, tiles, item page). It uses the shared filter core and panel groups.
- **On tap:** owns selection, the dim of the others and zoom-on-select.
- **World container:** owns the wall plan / minimap (`TsMiniPlan`) and the off-screen chevron (Helpers).
- **Guide:** owns speech and Ask.
- **Routes / Games:** My list, Go, and the hidden answers come later (`_4.6` S5-S8), each in its own domain.

---

## 5 · Proposed rounds (after the decisions; each with 4-look prints)

| # | Round | Size | Does | Depends on |
|---|---|---|---|---|
| 1 | U-FILTER-CORE | M | `FilterState` + `FacetRule` + sources; Find's evaluator and `GalleryFilterRule` become clients; no visible change | U-TIME-PERIOD (Time) |
| 2 | U-KIT-FILTERS | M | `TsFilterPanel` groups + summary button + search suggestions option; wall-dim token; App-tab demo page in 4 looks → developer prints | 1 |
| 3 | U-FIND-1 | L | main search through `TsTopBar.Search`; `FindSession`; live dim on the wall; filter row + panel on the wall; removes the tray, views, minimap, own document; selection → On tap | 2, U-KIT-GLASS-SEEN |
| 4 | U-FIND-2 | M | «results» page (dock Half / Full, path, Back as left); media in the finder; sort; Time's WHEN group and date orders (was U-TIME-FIND) | 3, U-TIME-PERIOD |
| 5 | U-FIND-EDITOR | S/M | App › Find shrinks; rows move to On tap / Guide / 1.2.8; config migration; field tests re-pointed | 3 |
| later | U-FIND-VOICE, interests group, game-hidden answers | S each | speech through the Guide; `_4.7` interests; Games | Guide, `_4.7`, Games |

**Risks:** the glass legibility over the camera (U-KIT-GLASS-SEEN first) · moving selection touches many PlayMode fixtures (`SearchSceneFixture`) · the media index needs every media record's place id.
