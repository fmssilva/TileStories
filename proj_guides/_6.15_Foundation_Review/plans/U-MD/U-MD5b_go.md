# U-MD5b · Timeline, the skin: dated draft records, the App tab Timeline, the gallery's Timeline view, the Stories block as a client · M · skin (one round)
Brief for one worker round (**Opus**). **Refreshed 14 Dec (MD-L6) after U-MD4b p1 (8833ed2) and MD-672..682:** step 1 is mostly done (8833ed2 dated the painting's records and the Castelo spans) → it becomes «check + fill the rest»; the Timeline view goes behind the built `Views` toggle of `MediaGalleryPage` (today the Soon state); the dock half waits U-MD4b part 2. See «After 8833ed2» below; binding over the lines above it where they differ.

Read it whole first. Then read:
- `U-MD5.md` (the packet, with «Update 12 Dec», «Update 13 Dec» and «Update 14 Dec · MD-L3»: binding where they differ; this brief is binding over all);
- `U-MD5a_go.md` (the engine this skin draws: `TimelineLanesRule`, `TimelineNowRule`, `TimelineClockRule`, built eed7b66);
- `U-MD4b_go.md` (part 1 as built in 8833ed2 + p1b: `MediaGalleryPage` with `Views` Grid ‖ Timeline and the Soon state, `MediaGalleryMount` in the card's `PageSlot`, the collapse of p1b; «Part 2 after 8833ed2» for the dock);
- `_ledger.md`; `domains/media/_todo.md` (the U-MD2b block: «Test data …» and «U-MD5b (from U-MD5a eed7b66) …»); `proj_guides/domains/media/arquivo/decisions.md`: the lines below, MD-576, MD-600, MD-606 and the line «Arq 14 dez» (line 35); `time.md` TI-06..11 (the eras port, fea7f31).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1: sheet + diff list), `editor-rows`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Media --focus Runtime/Rules Runtime/Page Runtime/Service Runtime/Words`
- `python tools/ctx.py Services --focus Runtime/Ui/Components Runtime/Rules/Timeline`
- `python tools/ctx.py Card --focus Runtime/Blocks/Stories`
- `python tools/ctx.py WallTime --focus Runtime/State Runtime/Control Runtime/Data`

Never a bare `ctx.py Media`; never raise a cap.

**Runs after U-MD4b p1b** (MD-600, MD-606: the Timeline view lives in `MediaGalleryPage`, behind its Grid ‖ Timeline toggle, built 8833ed2; the collapse MD-337 is p1b's). The dock half (walk 5: the now lane's pins) needs U-MD4b part 2: if part 2 is not committed, that item is «not yet → U-MD4b p2», named, never built here. Never together with U-MD9b (either part) or U-MD6c (one Unity owner).

## Look reference (`tools/sheet.py`; the mockup is the skin, never the Lab)
- **md-11** (`proj_guides/domains/media/screens/md-11-timeline.jpg`), on screen, the Media section of the card:
  - head row as the gallery's: Grid ‖ Timeline (Timeline chosen, Segmented compact) + the Field-button «All · 12 · all ti…» fading under the filter glyph (U-MD4b's);
  - a vertical rail at the left with one ring per lane; the now lane's ring filled in the accent;
  - each closed lane = one raised pill row «<date in the title face, bold> <name> · N» (MD-21);
  - the dashed accent «now» line across the screen's upper third, with its tag «now · c. 1700» (accent fill, light words) at the left (MD-21, MD-337 sticky row above it);
  - the now lane open: a light raised card with the accent ring, its title line «c. 1700 As painted · 3», then its tiles (three; a video tile with «▶ 0:55»);
  - the bar with Media lit.
- **Looks + formats** (`_media.md` §1 md-11): `ly_tl_s_pd`, `ly_tl_s_yl`, `ly_tl_s_yd` (`proj_guides/_4.2_TileStories_Lab/design_review/md2_media/`).
- **Parts from other rounds:** `ly_tl_w_pl.jpg` (the Timeline in the dock: gold pins on the wall for the now lane's items with a spot, the Field «All · 12 · all time · ● 6», MD-340 is U-MD4b's); R1 `02_timeline.jpg` and `03_timeline_1755.jpg` (the wall behind the glass follows the scroll: at 1755 the wall shows 1755); R4 `m7_p_rec.jpg`, `m7_p_inner.jpg` (periods; MD-318 keeps the inner bar simple).
- **History read for this brief** (oldest to newest): R1 Visto2-3 (Timeline over the camera; «lê galleryByDate, escreve setTime(…, "visitor")») · R2 MD-21 (only the now lane opens) · R4 periods · R11 «Grid ‖ Timeline — o mesmo; a Timeline move o relógio» · MD-337/339/340 (dev 12 Dec) · LY-MD `ly_tl_s_*`, `ly_tl_w_*`. Details carried: the wall follows the scroll (R1), the dashed now line with its tag (LY-MD), the rings on a rail (LY-MD), lane counts (MD-21), the dock's pins (ly_tl_w). Dropped by later lines: the chip «In <ano> ×» (MD-168), `depicts` strings (MD-348: `when`).
- **Sheet:** `python tools/sheet.py proj_guides/domains/media/screens/screens.json --unity-dir <your prints> --out <scratch> --only md-11`. Diff list per element: same / not yet → block / wrong → fixed before the report.
- **Stories block before/after:** the card's Stories timeline block (the painting and lamp places carry a `timeline` block) at Half and Full, four looks: identical except the decided changes (name each).
- **No current print:** MD-339 (a lane's panel), the horizontal Timeline (Stories), Reduce Motion. Build from the lines, mark «no print: lines X».

## Goal
- **Step 1 · dated draft records (data only; the todo's «Test data» line):**
  - **LivingRoom, the painting place** (`Apps/LivingRoom/Data/places/painting.json`, «Ribeira Palace»; its card holds 15 media files: `paco_gallery_1..4`, `paco_hero`, `paco_hotspots`, `paco_map`, `ribeira_palace_hero`, `azulejo_detail`, `paco_before_1755`, `paco_after_today`, the square video, the palace audio, the arch model, the tiled room 360).
    - One record per file (MD-311): a file that already has one (`m_lamp_1` paco_after_today, `m_lamp_2` paco_before_1755, `m_lamp_4` the 360, `m_lamp_economic_1` the palace audio) only gains `when`; the others get a new record `Apps/LivingRoom/Data/media/m_painting_<n>.json` (kind, file, name, `when`).
    - `when` = `List<TimeTag>` `{axis: "years", stops: [<id>]}` with the wall's stop ids (`time.json`: `y1500`, `y1580`, `c1700`, `quake`, `rebuild`, `today`); never a `depicts` string (MD-348).
    - Spread to read like md-11: c. 1500 · 1, 1580s · 2, c. 1700 · 3 (with the video: the «▶ 0:55» tile), 1755 · 3, 1758 · 1, Today · 2 (12). The 360 is «c. 1700» (md-06). Where a file's picture says otherwise, the picture wins; the report lists file → lane.
    - Names: short visitor names from the card's captions where they exist (EN + PT cells).
  - **Castelo** (`Apps/Panorama/Data/media/m_castelo_de_sao_jorge_*.json`): `when` spans `{from, to}` on the records without one (the Panorama wall has no `time.json`, so no lanes there: its Timeline stays hidden; never add a `time.json`, that is the Time domain's). **Skip Castelo** if `git status` shows uncommitted changes under `Apps/Panorama` (another lane, PW1, works it; `m_castelo_de_sao_jorge_7.json` is a U-FX6 «out» row) and say so.
  - Log `TimelineLanesRule.Lanes` for the painting (lanes, counts) before any view.
- **`TsTimeline`** (Services/Runtime/Ui/Components/Timeline, App tab 1.2.3 Elements › Timeline; knows lanes and items, never WallTime):
  - vertical (default) and horizontal (the Stories block's horizontal look);
  - a lane = {label, name, count, tiles}; closed = one raised pill row «label name · N»; the now lane = the open card (accent ring, the lane's title line, its tiles);
  - the rail with a ring per lane, the now lane's filled;
  - the dashed now line + tag at a fixed height (the screen's upper third, a token);
  - `Scrolled(float)` event; `ScrollToLane(int, bool animate)`; Reduce Motion = jump.
  - Every value a token (`--ts-timeline-*` in the Services.Ui token sheet); no literal colours or sizes.
- **MD-339 · a lane's panel = the About block's form:** the open lane's card uses the common title line and separators of the About block (the shared type and separator pieces of the App tab), never a panel style of its own. Read the About block's skin (Card) for which pieces those are; the element uses the same App tab pieces, it never references Card.
- **`MediaTimelineView`** (Media/Runtime/Page; the gallery's Timeline view, the client):
  - lanes = `TimelineLanesRule.Lanes(set filtered by the gallery's filter state, …)`; the now lane = `TimelineNowRule.NowLane`; collapsed = `TimelineNowRule.Collapsed`;
  - tiles = the gallery's tiles (U-MD4b's tile and preview; a video shows «▶ <length>»); a tile tap = `MediaService.Open(set, id, GalleryTile)` (the gallery landing, as U-MD4b wires it);
  - the clock, exactly as the todo's U-MD5b note says (from U-MD5a eed7b66): **on a visitor drag the view calls `TimeSweepRunner.Stop()` before `TimelineClockRule.OnScroll(..., sweeping: false)`, passes `LaneStopAt(wallV, laneStops)` as `wallIndex`, and sets `wroteIt` around its own `SetTime`**; a move by anyone else → `OnClock` → `ScrollToLane` (no echo);
  - in the dock: the now lane's items with a spot show their pins on the wall (the same pins as the gallery grid's in the dock, U-MD4b; never a second pin drawer).
- **MD-337 · the sticky filter row:** on scroll the row sticks flush under the head, no gap, in Timeline view as in Grid. It is the gallery's collapse (`GalleryCollapseRule`, U-MD4b): check it holds in Timeline view; never a second sticky rule.
- **Stories client:** `TimelineBlockView` (Card) draws on `TsTimeline` (horizontal or vertical by its look): it hands its events (date, title, text, now) and its look; its pool and classes move into the element; the Stories prints stay identical except the decided changes.
- **Editor:** 1.2.3 Elements › Timeline (read only + ▶ demo): «One timeline for Media, the Stories block and By date; its lanes are the wall's Years stops (3.1.4)». The Stories timeline block row's unity column names `TsTimeline`.
- **By date:** not built (its domain); named only.

## After 8833ed2 (Média lead, 14 Dec · MD-L6)
- **U-AT3 (MD-L7):** runs after U-AT3 and U-MD4c. The open lane's card and the raised pill rows use the **App-tab default (U-AT3)** panel and raised tokens (MD-339 already says «App tab pieces»), the now-lane ring uses U-AT3's chosen contour, and the sticky row uses the Sub-row default. Never a local style; the diff list says «App-tab default (U-AT3)».
- **Step 1 now = check + fill.** 8833ed2 wrote `m_painting_1..9` (8 pictures + the square video `m_painting_8`) and gave `when` to `m_lamp_1` (today), `m_lamp_2` (quake), `m_lamp_4` (c1700, the 360), and spans to Castelo `_1/_2/_4/_5/_8` (from 2000). Lanes today (by file): y1580 · 1, c1700 · 5, quake · 3, today · 3 = 12 (md-11: c. 1500 · 1, 1580s · 2, c. 1700 · 3, 1755 · 3, 1758 · 1, Today · 2). Do only:
  - log `TimelineLanesRule.Lanes` for the painting first (lanes, counts);
  - `when` on the palace audio `m_lamp_economic_1` (it has none; the audio row of md-11's c. 1700 lane, if the file says so);
  - a record for the arch model (3D) only if U-MD9b part 2 has not written it (one home: U-MD9b part 2 «After 8833ed2»; one record per file);
  - **never re-date** a record 8833ed2 dated to match md-11's spread: the lane counts are a data difference, named in the diff list (rec., question 4).
- **The view's home:** `MediaGalleryPage.ShowView` shows the Soon state (`md_gal_soon`, `md_gal_soon_line`) when `TimelineShown`; `MediaTimelineView` replaces that state (Soon stays for a set with no lanes). The head is the gallery's (MD-677: ⌄ and the card's compact strip on the screen).
- **Tiles in the open lane** = `MediaTileView` (the one tile; kind chip words at ≤ 3 per row, the cube glyph `model3d` for 3D, the beige stage MD-679); shapes from `GalleryTileRule` (`Shapes(kinds, columns, Grid)`; MD-678's tall video when the lane has one and pairs beside it); never a lane-only tile.
- **The lead tile** of a lane: none (a lane has no big tile; MD-681 is the grid's).

 and `U-MD5a_go.md` unless quoted; tick each in the plan: applied / later block / [!])
- [ ] MD-06, MD-07, MD-21, MD-318: verbatim in `U-MD5.md` «Decisions».
- [ ] MD-327, MD-333, MD-348, MD-349, MD-576, MD-600, TI-06: verbatim in `U-MD5a_go.md` «Decisions».
- [ ] MD-337 · Linha de filtros fixa ao rolar para encostada à barra principal, sem espaço entre elas · dev 12 dez · LY-MD 2b + U-MD5
- [ ] MD-339 · Painel de cada período/data da Timeline = o bloco About (composable, títulos e separadores comuns), não um painel próprio · dev 12 dez · rec. · U-MD5
- [ ] MD-340 · «6 of 13 have their own spot on the wall» sobe para a linha de cima (total + botão de filtro), sem roubar altura às miniaturas · dev 12 dez · LY-MD 2b + U-MD5 → U-MD4b's (MD-359); here only read in the dock print.
- [ ] MD-338 · Pinça na grelha 1-6 colunas · → U-MD4b (MD-359); not the Timeline.
- [ ] MD-168 · Um só controlo de filtros (…); saem o chip «… ×» (…) · the Field is U-MD4b's; the «In <ano> ×» chip is gone.
- [ ] MD-57, MD-93, MD-103, MD-300 · periods (U-MD4a/4b; superseded parts → MD-185, MD-103, MD-348): records only.
- [ ] MD-311 · reutilizar e fundir: one record per file; the Stories block a client, never a second timeline.
- [ ] MD-346 · previews in lists · the tiles are U-MD4b's.
- [ ] MD-634 · U-MD5b step 1 = dated draft records on the LivingRoom painting place (12, md-11's lanes; existing records only gain `when`); Castelo dated by spans only, skipped while another lane holds `Apps/Panorama`; never a `time.json` · líder Média (MD-L4) · U-MD5b
- [ ] MD-635 · MD-339 read: the open lane's card uses the About block's shared title line and separators (App tab pieces), never its own panel style; no new content source (a stop has no text field) · rec. · líder Média (MD-L4) · U-MD5b

### How the lines land here
- **Applied:** MD-06 (one element, three clients: Media, Stories; By date named), MD-07 live part, MD-21, MD-339 (MD-635 reading), MD-337 (check on the gallery's collapse), MD-348 (lanes from `when`), MD-634.
- **Kept as is:** MD-318 (no zoom ruler), MD-05/19 (`HasTimeline`, ≥ 3 dated), MD-327/333 (the Time domain's stops).
- **Elsewhere:** MD-338/340 (U-MD4b), MD-349 eras (ported; lanes are stops, never eras), By date (its domain).
- **N/A, superseded:** MD-07 «In <ano> ×» (→ MD-168).

## What exists
| Piece | State |
|---|---|
| `TimelineLanesRule`, `TimelineClockRule` | existe: Media/Runtime/Rules (U-MD5a eed7b66) |
| `TimelineNowRule` | existe: Services/Runtime/Rules/Timeline (U-MD5a) |
| `PeriodBarRule`, `GalleryFilterRule.Fits/HasTimeline`, `GalleryCollapseRule`, `MediaWhenRule` | existe: Media/Runtime/Rules |
| `TimeState`, `TimeSweepRunner`, `TimeStop` (no text field), `TimeTag` (+ `era`) | existe: WallTime/Runtime |
| `TimeControlView` (a drag stops the sweep) | existe: WallTime/Runtime/Control/Screen (read only) |
| `TimelineBlockView` (Stories; vertical or horizontal; `Event {Box, Dot, Rail, Date, Title, Text, IsNow}`) | existe: Card/Runtime/Blocks/Stories/TimelineBlockView.cs |
| `MediaGalleryPage` (`Views` Grid ‖ Timeline, `TimelineShown`, Soon state), `MediaTileView`, `GalleryTileRule`, `MediaGalleryMount` | existe: Media/Runtime/Page, Media/Runtime/Rules, AppShell/Runtime/AppMediaHost.cs (8833ed2) |
| Collapse (MD-337), tile previews | p1b (running) |
| The gallery in the dock, its pins | not yet: U-MD4b part 2 |
| `TsSegmented` compact (counts), `TsField` button | existe: Services.Ui (U-MD2b, U-FX5) |
| LivingRoom `time.json` Years stops `y1147 · y1500 · y1580 · c1700 · quake (scene quake1755) · rebuild · today` | existe: Apps/LivingRoom/Data/time.json |
| LivingRoom records: 16 (`m_lamp_1..4`, `m_lamp_economic_1`, `m_lamp_military_1`, `m_painting_1..9`); 12 with `when` (the painting's set) | existe: Apps/LivingRoom/Data/media (8833ed2) |
| Castelo records: 9; `_3` (1700-1755) and `_1/_2/_4/_5/_8` (from 2000) with `when` | existe: Apps/Panorama/Data/media (8833ed2); no `time.json`, Timeline hidden there |
| `TsTimeline`, `MediaTimelineView` | nada encontrado: `class TsTimeline\|MediaTimelineView\|TimelineView` under `Framework/**` |

## Files
- data: `Apps/LivingRoom/Data/media/m_lamp_economic_1.json` (`when`); the arch model's record only if U-MD9b part 2 has not written it. Castelo: done (8833ed2).
- create: `Services/Runtime/Ui/Components/Timeline/TsTimeline.cs` + `Timeline.uss` (+ tokens), its Component Gallery page; `Media/Runtime/Page/MediaTimelineView.cs`; tests `TsTimelineTests` (EditMode, layout), `MediaTimelineSceneTests` (AppShell PlayMode, beside `MediaItemPageSceneTests`).
- change: `Card/Runtime/Blocks/Stories/TimelineBlockView.cs` (+ `Stories.uss`: classes move to the element); `Media/Runtime/Page/MediaGalleryPage.cs` (`ShowView`: the Timeline view in place of the Soon state) + `MediaGallery.uss`; the 1.2.3 row (`Services/Editor` or where 1.2.3 Elements rows live); index line.

## Index change (applied by the Architect at the go)
- `app.design-system.elements.timeline` (ro + ▶; unity column `TsTimeline` + `TimelineNowRule`; help: one timeline for Media, the Stories block and By date; lanes = the wall's Years stops, 3.1.4).
- The Stories timeline block row: unity column names `TsTimeline`.
- Counts + `EDITOR_INDEX.md` (render_index.py).

## Steps
1. Draft dated records (step 1); log the lanes.
2. `TsTimeline` in the Component Gallery (vertical, horizontal; closed/open lanes; now line) + 1.2.3 row (dark skin print).
3. `TimelineBlockView` on `TsTimeline`: Stories before/after prints.
4. `MediaTimelineView` in the gallery (screen, then dock); the clock link.
5. Sheet md-11 + diff list; walk; tests.

## Visual walk (phone portrait, Premium light first, then the four looks; **dark skin** for Editor rows)
1. md-11 sheet: rail and rings, closed lanes «date name · N», the dashed now line + tag, the open lane card with its tiles, Grid ‖ Timeline. [sheet + diff list]
2. Scroll to 1755: `TimeState` = 1755 (log), the wall behind the glass changes, the time control (if open) agrees. [log + print]
3. Move the clock with the time control to 1758: the Timeline scrolls to its lane; no loop (log shows one write). [log]
4. A sweep running + a visitor drag: the sweep stops first, then one write. [log]
5. In the dock: the Timeline view; the now lane's pins on the wall. [print vs `ly_tl_w_pl`]
6. Sticky row: scrolled, the row sits flush under the head. [print]
7. A tile tap opens the item; ‹ returns to the Timeline at the same lane. [yes/no]
8. Stories block before/after (Half, Full; four looks). [diff per print]
9. Reduce Motion: jumps, no glide. [print, «no print» marked]

## Tests (feature tier)
- **EditMode, new:** `TsTimelineTests` (closed lane = one line; the now lane open; empty lanes hidden; horizontal look).
- **EditMode, kept:** `TimelineLanesRuleTests`, `TimelineNowRuleTests`, `TimelineClockRuleTests`, `PeriodBarRuleTests`, `GalleryFilterRuleTests`, `MediaWhenRuleTests`, `WallTimeStateTests`, `UiKitGuardTests`, `RulePurityTests`, `AssemblyLevelTests` (Services.Ui never references WallTime), `EditorRowBindingTests`, `LiteralGuardSpecTests`, `StaticStateGuardTests`, `DomainCategoryGuardTests`, `MediaRecordRowsTests` (the records added: pick by id, U-FX6's rule).
- **PlayMode, new:** `MediaTimelineSceneTests` (a real drag moves `TimeState`; a time-control move scrolls the view; the sweep stops on a drag).
- **PlayMode, kept:** `CardStoryGalleryTests`, `CardStoryMediaGalleryTests` (the Stories blocks incl. the timeline), `MediaItemPageSceneTests`.
- **Planted break, seen red once:** the view writes `SetTime` without `wroteIt` → the time-control test sees an echo → `MediaTimelineSceneTests` red.
- Filters: build them from the names above (`TileStories.Editor.Tests.<Name>` / `TileStories.Tests.<Name>`); check each name's namespace in its file before a run.

## Out of scope
- U-MD4b (gallery page, toggle, Field, Summary, collapse rule itself, pins, tile previews, MD-338/340).
- The eras as lanes (never: lanes are stops), the zoom ruler (MD-318), By date's own page.
- `time.json` (Time domain), the Panorama lane's files.

## Stop condition
- Stop and report when md-11 is judged, the Stories before/after is identical or each difference decided, the walk is all yes or named, and the filters are green.
- Started before U-MD4b is committed (beyond step 1) = wrong order: stop.
- `TsTimeline` needs a WallTime type → wrong; keep it generic (level).
- A Stories print changes without a decision → stop, report both prints.

## Report
`round-close`, plus: the ID checklist; the file → lane table (step 1) and the lanes log; the md-11 sheet + diff list; Stories before/after; planted-break evidence; XML paths; learning notes.

## Open questions (recommendation taken; go on)
1. MD-339 «painel de cada período = o bloco About»: read as the open lane's card built from the About block's shared title line and separators (rec., MD-635) vs a panel opened from a lane with the period's text (there is no text field on a stop; it would need Time domain data). Rec.: the first; the second is a Time domain question.
2. A record fitting two lanes sits in both (U-MD5a's reading of `Fits`); the count says it. Kept.
3. Castelo has no Years axis: its Timeline stays hidden (rec.) vs a `time.json` for the Panorama wall (Time domain's call).
4. (MD-L6) md-11's lane spread vs the dates 8833ed2 gave (y1580 · 1, c1700 · 5, quake · 3, today · 3). Rec.: keep the dates (the pictures chose them); the diff list names «data: lane counts». The Architect may ask for a re-date instead.
