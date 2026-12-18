# U-MD4b · The gallery, the skin: one page on the screen and in the dock, the one filter panel, the period keys, the words, the tiles, the landings · M+M · skin (two rounds)
Brief for two worker rounds, one file (**Opus · Opus**). Written 14 Dec · MD-L5 (MD-636..641). **MD-676 section added 14 Dec (after U-MD12c, 32f25aa): the card's Best of to the mockup rides part 1.** **Refreshed 14 Dec (MD-L6) after 8833ed2:** part 1 built in part (8833ed2), p1b finishing it (collapse, pinch, previews, rows, MD-677..679); part 2 re-read in «Part 2 after 8833ed2» (the mount, MD-677 screen-only, MD-678/679/680/681, the cube glyph, what exists). **Refreshed 14 Dec (MD-L5b)** with the developer's MD-Q answers and MD21: MD-649 (the Sub-row's one design = DC-82, over «MD-483 follows the print»), MD-650 (thin dock head + 6 pt), MD-667/671 (the frame piece for a shown tile), MD-670 + MD-654 (screen ↔ wall remembered; the columns choice later moves to the prefs slice), MD-659/660 (cover 0:05, preview 3-6 s), MD-669 (the Best of sits in About) and the Architect's answer: `MediaTileView` is built in U-MD12, this round extends it.
- **Part 1 (the page on the screen):** `MediaGalleryPage` in the card (md-01): the row (Grid ‖ Timeline + the Field-button), the grid with its tiles (kind chips, the big tile, the audio wide row, the tile previews), the one filter panel (md-22: the kinds rail fitted by width, the When block with era keys, point discs and a moment's second line, the order foot), the words, collapse and pinch with their timings, the three Editor look rows, and the landings: the card bar's Media, «Explore all» (MD-597 swap), a gallery tile, the filtered → All step.
- **Part 2 (the same page in the dock):** md-02, md-10, md-28: the head row on the dock glass, the grid that scales with the dock (440 / 300 / strip), the strip's head «12 media · ● 6 on the wall» and its one filter button, the gold dots of the tiles that have a place on the wall, a period tap moving the wall's clock. **Runs after part 1.**

Read it whole first. Then read:
- `U-MD4.md` (the packet, with «Update 12 Dec», «Update 12 Dec (3)» and «Update 13 Dec · MD-F»: binding where they differ; this brief is binding over all);
- `U-MD4a_go.md` (the engine this skin draws: `GalleryFilterRule`, `PeriodBarRule`, `GalleryCollapseRule`, `GridDensityRule`, `GridScaleRule`, `MediaPreviewRule.Range`, `MediaState.Filter`/`ColumnsPinned`, `MediaService.Filter`; built), and the eras port U-TI-ERA (fea7f31: `eras.json`, `EraRule`, `TimeTag.era`, `PeriodBarRule.Era`, `GalleryFilterRule.Fits` by era);
- `U-MD2b_go.md` (the pieces it draws with: `TsField` button, `TsSegmented` compact, the `SubRowView` well and period keys, the inner line, the plain icon button; built a6d7ec5) and `U-MD3b_go.md` (the dock: `TsSheet` head, `DockHeadRule`, PageView Sheet page; built c6a4bc7);
- `U-MD12_go.md` (it runs before this: `MediaOrigin.Kind`, `MediaEntryRule`, the Best of block and its «Explore all N ›» on the lightbox, MD-597);
- `U-MD5b_go.md` step 1 (the draft dated records this round's periods need: their one home);
- `_ledger.md`; `domains/media/_todo.md` (block «U-MD2b (a6d7ec5) open md-22 points»); `domains/media/_media.md` §1 (md-01, md-02, md-10, md-22, md-28) and §3 flows 1-2;
- `proj_guides/domains/media/arquivo/decisions.md` (`proj_guides/domains/media/arquivo/decisions.md`): the lines below, MD-446..452, MD-480..483, MD-565, MD-597, MD-598, MD-636..641, **MD-642..671** (MD-Q answers + MD21; read MD-649, 650, 654, 659, 660, 667, 669, 670, 671 in full) and the line «Arq 14 dez» (line 35); `detail-card.md` DC-82 (the Sub-row's design) and DC-200 (the camera frame = one general piece, `TsShowFrame`).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1: sheet + diff list), `editor-rows` (three rows), `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Media --focus Runtime/Rules Runtime/Service Runtime/Page Runtime/Words Runtime/Data Editor`
- `python tools/ctx.py Services --focus Runtime/Ui/Components/Nav Runtime/Ui/Components/Fields Runtime/Ui/Components/Controls Runtime/Ui/Components/Surfaces Runtime/Ui/Components/Buttons Runtime/Ui/Shared Runtime/Rules/Gestures`
- `python tools/ctx.py AppShell --focus Runtime` (only `AppMediaHost.cs`)
- `python tools/ctx.py Card --focus Runtime/Navigation Runtime/Sheet/Screen Runtime/Blocks/Media` (part 1, the landings only)
- `python tools/ctx.py WallTime --focus Runtime/Rules/Eras Runtime/Rules/Gallery Runtime/State Runtime/Data`

Never a bare `ctx.py Media`; never raise a cap.

**Order and gates:**
- One Unity owner. Order now: U-FX6 → U-MD12 (parts 1, 2) → U-MD9b part 1 → **U-MD4b part 1 → part 2** → U-MD5b / U-MD9b part 2 (never two in one round). U-DC29 slots in between Média blocks.
- **Gate MD-565 / MD-598: closed.** The look reference is the canonical screens of `domains/media/screens/` (MD-565); LY-MD 2b is no longer a gate (MD-598). MD-388 is a decided line («rec.»), not a gate.
- **Gate U-MD12: parts 1-2 committed (45cf142, 6b9205e); U-MD12c (prints, motion, captions) runs before this round** (one Unity owner). The «Explore all» swap is done there.
- **Gate U-MD9b part 1: soft.** It brings the Checked form of Selected (MD-607) that md-22's «All» wears. If it has not run, «All» uses today's Selected (Strong) and the diff list says «not yet → U-MD9b part 1» (U-MD9b_go question 1 swaps it there).
- **Data gate: open until step 0.** The LivingRoom's 6 media records have no `when`: no point, era or moment would show. Step 0 runs `U-MD5b_go.md` step 1 exactly as it says (its one home) if it has not run.
- «Arq 14 dez»: MD-597 (the lightbox until here) stands. **«MD-483 follows the print» is replaced by MD-649** (developer, 14 Dec q09): every second line uses the Sub-row's one design (DC-82), not md-22's drawing of it. MD-671 (the frame piece: part colour when the visitor taps, gold only when the Guide shows) is still open with the developer: this round uses the frame only for the Guide's show of a tile (gold, MD-537), which no answer changes.

## Look reference (`tools/sheet.py`; the mockup is the skin, never the Lab)
- **md-01** (`proj_guides/domains/media/screens/md-01-gallery-s.jpg`, part 1): the gallery in the card at the card bar's Media. The card's head row (✕ · title · 🔍 · ⌄) and tile strip stay; overline «— MEDIA» (accent dash + spaced capitals); the row: Segmented «Grid | Timeline» with words (MD-480: never icons, Playful included), Grid chosen (light face + ring) · ≥ 12 pt · the Field-button «All · 12» + filter glyph, the size of its words, at the right edge, no plate; ~12 pt to the first tile. The grid, 2 columns: the big tile first at full width (↗ disc at its bottom right, question 2); «Video · 0:55» (▶ disc at the centre), «3D model», «360° view», «Then & now» (split picture), «Animation · 0:20» = kind chips at the top left of each tile (light glass pill, words); the audio record = one wide row (cover · «AUDIO · 3:11 · 3 CHAPTERS» · title · ▶ accent disc, MD-282). No path line (level 2, MD-567). The card bar with Media lit.
- **md-22** (`…/md-22-filters-open.jpg`, part 1): filters open = **one panel that includes the top line** (MD-481: no hanging notch, no blue line); the panel on the page glass with a soft edge. Top line: the same Segmented + the Field-button open («All · 12 ⌃»: accent ring + halo, ⌃ in place of the glyph). Kinds rail: icon disc + word per kind, All first (Selected: ring + ✓ badge = Checked), 3D · 360° · Animations (gold ring = CTA, the place's highlight kind, MD-155) · Then & now · «Ph…» cut under the right fade (MD-322). The When block (raised well, MD-166): era keys in one row «MEDIEVAL · THE PALACE · POMBALINE · MODERN» (raised keys, 2 pt apart, MD-185), points on a track below as raised discs with years under them «1128 · 1700 · 1755 ⌃ · 1800 · Today», 1755 chosen (accent face, gold halo = CTA + Selected, bold accent year + ⌃); the second line «1 NOVEMBER 1755 · 4» raised, four round corners, ⌃ disc at its top right on the edge, its own discs «9:40 · 10:00 (chosen) · 11:00 · 2 Nov». **Read the When block and the second line through MD-649:** md-22 draws them as raised cards with no top line and a 36 pt ⌃ glass disc; the decided design is the Sub-row's (DC-82, print `proj_guides/_4.2_TileStories_Lab/design_review/dc2r_guia/r11_media.jpg`: the accent line along the top that rounds softly at its ends, the ⌄/⌃ small, soft, half transparent, resting on the line without cutting it). The diff list marks those two elements «decided: MD-649 over md-22»; everything else in md-22 (keys, discs, words, foot, the panel frame of MD-481) follows the print. Foot: «⇅ Story order» (outlined button) · «12 shown» · ⌃ (close). The grid continues below the panel.
- **md-02** (`…/md-02-gallery-wall.jpg`, part 2): the gallery in the dock over the wall, pulled tall (~440 pt): grip; the head row on the dock glass = Segmented «Grid | Timeline» + Field-button «All · 12 · all time · ● 6» + glyph (the gold dot = the wall's spots, MD-388); 3 columns, the big tile 2 × 2; kind marks as icon pills («▶ 0:55», «⇆», cube, «360», «✦»; marks only, no words at 3 columns); gold dots at the top right of the tiles that have a place on the wall; gold dots on the wall at those places.
- **md-10** (`…/md-10-dock-head.jpg`, part 2): the R13 head (green, right column) is the one: grab zone 12 pt (handle 36 × 4 pt, 4 pt from the top) + **6 pt more between the handle zone and the row (MD-650: the drag never lands on a button)** + one row 40 pt (44 to the touch) + 8 pt = content at **66 pt**; no plate; sides 16 pt; no «Media · 12» label. The R12 column (left, grey) is the old one: never built. The Animate half is U-MD9b's.
- **md-28** (`…/md-28-dock-shrink.jpg`, part 2): the dock low = layout C: «12 media · ● 6 on the wall» at the left + one filter icon button (disc) at the right of the head; one row of 74 pt tiles scrolling sideways, cut at the right edge; marks and gold dots as md-02.
- **Looks + formats** (`_media.md` §1; all in `proj_guides/_4.2_TileStories_Lab/design_review/md2_media/`): md-01 `ly_gal_s_pd`, `ly_gal_s_yl`, `ly_gal_s_yd` (looks), `ly_gal_s_tp_pl` (tablet portrait), `ly_gal_s_tl_pl` (tablet landscape), `ly_gal_s_pl_pl` (phone landscape); md-02 `ly_gal_w_pd`, `ly_gal_w_yl`, `ly_gal_w_yd`, `ly_gal_w_tp_pl`, `ly_gal_w_tl_pl`, `ly_gal_w_pl_pl`; md-10 `ly_dock_300_pd`, `ly_dock_300_yl`, `ly_dock_300_yd`; md-28 `ly_dock_strip_pd`, `ly_dock_strip_yl`, `ly_dock_strip_yd`. md-22 has no look prints: the four looks are built from the lines (MD-336/392: in Premium dark and both Playful looks the chevrons and the kinds not chosen = the plain icon button) and marked «no print: lines MD-336/392».
- **Parts from other rounds** (read each; they win only on their part): `md18_g_rec` (the filter bar, one line in every format and look, MD-480), `ly_gal_pinch_s` (pinch 1-6, the position dots), `ly_gal_scroll_s` (scrolled: line 1 pinned under the card's compact strip, MD-283/337), `m16_head` (the rail's fade, MD-322), `m15_low_440`, `m15_low_300`, `m15_low_c`, `m15_low_cf` (the dock's breaks; columns cross-fade 200 ms), `m10_f_d2` (the «Titled sections» look: Kind · When · Order).
- **History read for this brief** (oldest to newest; carry each good detail): R1/R2 `m5_gh_*`, `01_media_card`, `16_poor` (no Timeline with < 3 dated) · R3 `m6_gh_*` (period states) · R4 `m7_p_*` (points + the inner bar) · R5 `m8_a_*`, `m8_p_v1/v1era/v2/v3` (one gallery; V1 header row, V2 tabs) · R6 `m9_g_*` (one filter bar; the rail; pinch `m9_g_z1/z4`) · R7 `m10_f_*` (panel A2; `m10_f_d2` Titled sections) · R8 `m11_f_*`, `m11_w_looks` (the raised When block; one control) · R9 `m12_f_*` (pressed · selected · open · closed) · R11 `m14_gal_s/w/c` · R12 `m15_low_*` · R13 `m16_head`, `m16_med_w` · LY-MD `ly_gal_*`, `ly_dock_*` · MD18 `md18_g_rec`, `md18_g_open` (= md-22). Details carried: the pressed Field (97 % + sunk, `m12_f_pressed`), the rail's half kind under the fade (R6: 5 + the 6th at 334 px), the 22 pt point discs (MD-185) against the ~30 pt chosen disc in md-22 (question 3), the columns' 200 ms cross-fade (`m15_low_cf`), the pinch dots for 1 s (R6 · 1). Dropped by later lines: the panel hanging under the row with a notch and a blue line (MD-127/150 → MD-481), the «… ×» chip (MD-130 → MD-168), the Filters button apart (→ MD-168), the «Media · 12» label (→ MD-264), the pill «● 6 of 12 have their own spot» over the sheet (MD-235 → MD-340 → MD-388), Playful icons-only Segmented (MD-186 → MD-480), «story order» in the Field's words (md-10 R13 → MD-388 / md-02, MD-637).
- **Sheets:**
  - part 1: `python tools/sheet.py proj_guides/domains/media/screens/screens.json --unity-dir <your prints> --out <scratch> --only md-01` and `--only md-22`;
  - part 2: `--only md-02`, `--only md-10`, `--only md-28`.
  - Print at ×2 (390 pt on 780 px) so the sheets compare pt for pt (U-MD2b todo: the gallery prints came out at ×1; fix the harness scale first, one small change, named in the report).
  - Diff list per element: same / not yet → block / wrong → fixed before the report.
- **Data differences are not skin wrongs:** the LivingRoom's names, eras, years and counts differ from the print (the print's «MEDIEVAL · THE PALACE · POMBALINE · MODERN», «1128 … Today», «1 NOVEMBER 1755 · 4» and «12» are the Lab's set; the LivingRoom has `er_medieval · er_manueline · er_philippine · er_baroque …`, stops `y1147 · y1500 · y1580 · c1700 · quake · rebuild · today`, the `hl_quake` moment with 5 zoom stops). The diff list names each «data: <what>».
- **No current print:** the Field-button with a kind and a period chosen («Animations · 3 · 1755»), pressed, and the panel's «Titled sections» look in the MD-481 frame; the Timeline segment's content (U-MD5b). Build from the lines, mark «no print: lines X».

## Goal · part 1 (the page on the screen)
- **`MediaGalleryPage`** (`Media/Runtime/Page/MediaGalleryPage.cs`; MD-107: one page, two places; a `PageView` Sheet page client, U-MD3b):
  - **Where it shows on the screen (MD-638, question 1):** inside the card, as md-01: the card's head row, tile strip and bar stay; the page's head = the overline «MEDIA» (the family's word, `family_media`, in the overline style); no path line (MD-567). `AppMediaHost` mounts it for a gallery level (`MediaDepthRule.Gallery`), into the card's body (find the card host's slot for a page over its blocks; none → one `PoiCardHost` slot, named in the report; the card never builds the page, MD-571). The item page stays on the pages layer (MD-583).
  - **Row** (MD-168/184/480): `TsSegmented` compact with words «Grid | Timeline» (shown only when `GalleryFilterRule.HasTimeline`, MD-05/19) · ≥ 12 pt · `TsField` button at the right, the size of its words. Timeline chosen = U-MD5b's view; until then the content is the built «Coming soon» state (MD-489) and the report names it.
  - **The Field-button's words** (`GalleryFilterRule.Summary`, pure, MD-637): `Lead` = «All · 12» or «Animations · 3» (the kind's word + the filtered count; the number from the list, formatted); `Rest` = the period's words when one is chosen («1755», «Pombaline», «1 Nov 1755 · 10:00»), else nothing on the screen (MD-480, md-01) and «all time · ● N» in the dock (MD-388, md-02; part 2). The order never enters the words (it lives in the panel's foot). States (MD-184, built in `TsField`): pressed = 97 % + sunk; chosen (`!GalleryFilterRule.IsAll`) = the selected ring, text and glyph in accent; open = chosen + halo + ⌃.
  - **The grid** (`GridView` inside the page; MD-131, MD-133, MD-282):
    - the big tile first (the set's first record, or its highlight: find `MediaHighlightsRule`'s first; one reader), full width at 2 columns;
    - **tiles** = one tile piece, `MediaTileView` (Media/Runtime/Page), **built in U-MD12 for the Best of (its first client): read it first and extend it** (grid sizes, the kind chip's words/mark forms, the gold dot, the audio wide shape); never a second tile or a second tile-motion mechanism. If U-MD12's report shows it lives elsewhere or under another name, use that one. The picture (the record's `preview.image`, else the picture, the video's poster or the 3D/360 block's fallback: read, never copied; MD-352/452; **the cover** of a video or animation = its frame at 0:05 by default (MD-659/670) once the cover block adds `preview.cover_at`; until then the poster or `preview.image`, and the report names it «cover: waits the cover block»), the kind chip at the top left (at 1-3 columns on the screen: words + time, «Video · 0:55», «3D model», «360° view», «Then & now», «Animation · 0:20»; from 4 columns or in the dock: the mark only, `CarouselRule.Mark`, `GridDensityRule.MarkOnly`), the ▶ disc on a video;
    - **tile previews** (MD-346/352): a list tile plays its `MediaPreviewRule.Range` while in view (video/animation muted from-to seconds, 3-6 s by default (MD-660, the range of MD-346/452 stays), 3D and 360 a slow turn (the default; `preview.path[]` is the cover block's); through the preview owner `Media/Runtime/Preview`, read only); Reduce Motion or autoplay off = the still image; off screen = paused. The 360 list thumbnails of the item page («In this picture» empty thumbnails, U-MD8b todo) use the same `MediaTileView` still;
    - **audio** = one wide row (cover · «AUDIO · 3:11 · 3 CHAPTERS» · title · ▶), back to a square with ♪ in the strip and at 4+ columns (MD-282; `GalleryTileRule.Shape(kind, columns, layout)`, pure, new);
    - a tile tap = `MediaService.Open(set, item, GalleryTile)` with the filtered list (MD-111/326); ‹ returns to the gallery with its filter (MD-326 last column, the router's ‹, MD-601).
  - **The panel** (md-22, MD-481: one panel whose head is the top line; `GalleryFilterBar.cs` fills the `SubRowView`'s rows, MD-145: never a second bar):
    - **kinds rail** (MD-128/149/155/322): icon disc + word, All first; only the kinds present, in the kit's order (`GalleryFilterRule.Kinds`); All = Selected (Checked, MD-607) when no kind; the place's highlight kind = CTA (one per view); chosen = CTA + Selected or Selected; a kind tapped again = All. **The fit** (MD-322): as many whole kinds as fit + the next one half under the fade; the count from the widths (`SubRowFitRule.Fits(widths, width)` → whole, half; Services, beside `SubRowView`, pure; tablet = all);
    - **the When block** (MD-103/120/134/147/166/167/185, MD-327, MD-447/448): the raised well; the era keys row (`EraRule.Eras(time.Eras)` keeping only the eras a record of the set fits: `PeriodBarRule.Eras(set, time)`, new, pure, beside `Points`) with the chosen key on the accent face; the points (`PeriodBarRule.Points`) as raised discs on a track with the year under each; states from `PeriodBarRule.State` (Normal · Selected · Wall = CTA gold · Wall + Selected); a point with a moment (`HasInner`) = the year + ⌄, open = ⌃ and the second line (closed by default, `periods.inner_open`) with the moment's name + count and its zoom stops as discs. A tap = `PeriodBarRule.Tap` → `MediaService.Filter` (the grid filters) and the wall's clock moves (`TimeState.SetTime(axis, v, TimeMover.Visitor)`, MD-51/75; on the screen the time still moves: the card's time-aware blocks follow);
    - **second lines = the Sub-row's one design (MD-649, DC-82):** the kinds rail row, the When block and a moment's second line are `SubRowView` rows drawn in the App tab's Sub-row default (the accent line along the top, rounding softly at its ends; the chevron small, soft, half transparent, resting on the line). This page never overrides it (an override needs a written reason, MD-649); if the built `SubRowView` default is not DC-82's (compare with `r11_media.jpg`), fix it at the App tab level once, before/after print of the card's Sub-row, never in the page;
    - **the foot** (MD-639): the order button «⇅ Story order» (outlined; a tap steps Story order → Oldest first → Newest first, MD-449) · «N shown» · ⌃ close (the Secondary chevron, MD-483);
    - **look rows** (Editor, below): Filter bar look (Default = md-22 · Titled sections = Kind · When · Order titles, `m10_f_d2`), Periods look (Header row = the era keys over the points · Tabs = V2 separators), Second line (Closed · Open).
  - **Collapse** (MD-130/283/323/337/450): scrolling down > 1 pt collapses the panel (Rise 200 ms) and the top line stays pinned under the card's compact strip, flush, no gap (MD-337); back to the top reopens; a tap on the collapsed Field = Over (the panel over the page with a veil); veil tap or scroll = collapsed. Reduce Motion = a cut.
  - **Pinch** (MD-133/280/323/338/451): `GestureMap` pinch → `GridDensityRule.Columns` 1-6, the nearest snap, position dots (1 · 2 · … · 6) for 1 s; columns change in a 200 ms cross-fade; (MD-654: the columns choice moves to the visitor prefs slice in the prefs block; this round keeps the one field `MediaState.ColumnsPinned` so the move stays local) `MediaState.ColumnsPinned` on. Reduce Motion = a cut.
  - **Landings** (MD-326/597/601; `MediaEntryRule` is U-MD12's: this round wires its rows, never a second table):
    - the card bar's Media → `MediaService.Open(set, "", CardBar)` → the gallery, All (⌄ = the card's), on the screen or in the dock as the visitor last chose (MD-670: «On the wall / On screen» remembered; read `PagePlaceRule`'s `place.last` as it is, the one reader; the prefs block makes it persist, MD-654);
    - **«Explore all N ›»** (MD-597): **already swapped in U-MD12 part 2 (6b9205e: `OpenMedia("", …)` = the gallery level, the lightbox call gone).** Until this page mounts, that tap shows no page (U-MD12c prints it). This round only checks it lands here: ‹ back to the card's About at its scroll (the auto Best of sits in About after Quick Facts, MD-669); the lightbox stays for the author's own gallery blocks (MD-604) and the picture elements;
    - a gallery tile → the item with the filtered list (`GalleryTile`);
    - the Guide's show of a gallery tile = `TsShowFrame` gold corners on it (MD-537; the one frame piece, DC-200/MD-667; gold only for the Guide's show, MD-671 still open: nothing else here uses the frame);
    - **filtered → All** (MD-326 «guia show / link → item … filtrado → All primeiro»): a guide show or link to an item the open gallery's filter hides sets the filter to All first, then opens the item (one step in `MediaService`, logged);
    - `OnTap` (On tap Media → the gallery over the camera) = OT's: the row only (named in the report).

**Not in part 1:** the dock (part 2), the Timeline view (U-MD5b), the tile's flight to the wall (U-MD10), first-time help on the filter and the pinch (U-MD14), Animate's page (U-MD9b part 2).

## Goal · part 2 (the same page in the dock)
- **The head** (MD-264/309/650, md-10 R13): only the thin head (MD-650; Roomy is gone); the row sits on the dock's glass in `TsSheet`'s head (`DockHeadRule` FilterRow: ≥ 2 kinds or > 6 items; else only the grip and content at 16 pt); **6 pt more between the grab zone and the row, content at 66 pt** (MD-650: one value in `TsSheet`'s thin head, a token or constant, for every tab: Media, Animate, About, Stories, Games; the U-MD3b dock prints and `DockSheetSceneTests` move with it, quote MD-650); the Field's words add «all time · ● N» (MD-388; N = the set's records with a place on the wall: `GalleryFilterRule.OnWall(set)`, new, reading the record's place the way `CommonSlotsRule` reads On the wall: find the one reader, never a second).
- **The grid scales with the dock** (MD-248/268/280/451): `GridScaleRule.Of(inDock, dockPt, landscape, kitColumns, pinned, breaks)` on every `TsSheet.HeightChanged`: ≥ 400 pt 3 columns (big tile 2 × 2), 280-400 pt 4 columns, < 280 pt or landscape = layout C; after a pinch the visitor's columns stay, only < 280 pt still gives the strip; columns cross-fade 200 ms.
- **Layout C** (md-28): the head = «12 media · ● 6 on the wall» + one filter icon button (`DockHeadRule` FilterRow compact); one row of 74 pt tiles scrolling sideways (`FadeEdgeRule` at the ends); the button raises the dock with the panel already open.
- **Gold dots** (MD-214/388): a gold dot at the top right of a tile whose record has a place on the wall (World place only: the screen has no wall, md-01 shows none); the wall's dots are U-MD10's (named).
- **A period tap** in the dock = the same filter + the wall's clock moves (`TimeState`, log the value); the wall answers by its own time rules.
- Pinch and collapse as part 1 (MD-280: pinch in both places); in the dock the top line is the dock's head, already fixed (MD-283).

**Not in part 2:** the tile's flight and the wall's gold dots (U-MD10), the dock head's page commands swap (U-MD9b part 2 builds the first PageControls use).

### U-AT3 and U-MD4c (Média lead, 14 Dec · MD-L7; binding over every part 2 line)
- **Gates added:** U-AT3 (App tab, AT-61/62) and U-MD4c (MD-683..686, the screen fixes) both run before part 2. The dock inherits the fixed kinds order, the one panel and the Best of tap.
- **Global elements = App-tab default (U-AT3), never a local style:** the Sub-row (DC-82, MD-649: line 65's «fix it at the App tab level once» is now U-AT3's job, not this round's), the bar and card-bar labels in their button colour, the chosen contour (soft blur, not two lines; the chosen point disc of MD-680 included), the panel face, volume and shadow, the rings. The diff list says «App-tab default (U-AT3)» for each one. If one is missing, stop and report.

### Part 2 after 8833ed2 (Média lead, 14 Dec · MD-L6; binding over the part 2 lines above where they differ)
Part 1 is built in part (8833ed2) and finished by p1b (collapse, pinch, previews, rows, MD-677..679). Part 2 starts from what they built; it never rebuilds it.
- **Gate:** p1b committed (collapse, pinch and the previews are the same in the dock, MD-280). Started before = wrong order: stop.
- **The mount** (built for the screen): `MediaGalleryMount` (AppShell/Runtime/AppMediaHost.cs) puts the one `MediaGalleryPage` in the card's `PoiCardSheetView.PageSlot`; the card bar's Media reaches it through `PoiCardHost.OpenGalleryFromBar` (`Sheet.GroupTapped` → `NavBarView.GroupIntercept`). Part 2 adds the World place to **that mount**: the same page instance moves to the dock (`TsSheet` Sheet page, U-MD3b) when the visitor's place is the wall (`PagePlaceRule` `place.last`, MD-670), and back. Never a second page, never a second mount class.
- **MD-677 is the screen's:** the ⌄ head and the card's compact strip under it belong to the card. In the dock the head is the dock's (grip + the row on the glass, MD-650); no ⌄ there, no compact strip.
- **Words:** `GalleryFilterRule.Summary(…, inDock)` and `.OnWall` exist (8833ed2; the page calls them with `inDock: false` and `md_gal_dock` / `md_gal_all_time`). Part 2 passes `inDock: true` and adds only the strip's words («N media», «N on the wall»), if `md_gal_dock` does not already say them (check, name).
- **Tiles in the dock** (`GalleryTileRule`, 8833ed2: Square · Big · Wide · Tall; `Big` only at 2 columns today):
  - md-02's big tile at 3 columns = 2 × 2: extend `GalleryTileRule.Shape/Rows` (one rule; tests in `GalleryTileRuleTests`);
  - the big tile = `MediaHighlightsRule.Lead` (MD-681: the first starred highlight of any kind, else the first record; one reader, as the screen);
  - MD-678 (a tall video spans two rows with two tiles stacked beside it): at 3 columns in the dock, read md-02 first; the print has no tall video → keep MD-678 to the 2-column grid and name it «no print» (question 9);
  - kind marks at 3+ columns: the mark only (`GridDensityRule.MarkOnly`), the 3D mark = the cube glyph `model3d` (UiIcons, 8833ed2; md-02 «cube»), 360 = «360»;
  - the 3D/360 stage = the one beige token (MD-679, `md-tile--stage` in `MediaTile.uss`): the same in the dock, in every look.
- **Strip (layout C) tiles** are `MediaTileView` at 74 pt, mark only, the tile motion off (`MediaTileMotion` loops only in the grid; check, name).
- **Kept:** `TsDemoRing` (the Best of hand demo, U-MD12c) is not a gallery piece: the dock has no hand demo.
- **Question 3 is closed by MD-680** (the chosen disc ~30 pt, one token, built by p1b): the dock's period discs read the same token.

**What exists for part 2 (replaces the rows of the table below where they differ):**
| Piece | State |
|---|---|
| `MediaGalleryPage` (row, grid, Soon state for Timeline), `GalleryFilterBar`, `MediaGallery.uss`, `MediaTile.uss` | existe: Media/Runtime/Page (8833ed2) |
| `MediaGalleryMount`, `PoiCardSheetView.PageSlot`/`ShowPage`, `PoiCardHost.OpenGalleryFromBar`, `NavBarView.GroupIntercept` | existe: AppShell/Runtime/AppMediaHost.cs, Card/Runtime/Sheet/Screen, Card/Runtime/Navigation/Screen (8833ed2) |
| `GalleryTileRule` (Shape, Shapes, Rows, Height; `TileShape.Tall` MD-678), `SubRowFitRule`, `GalleryFilterRule.Summary/OnWall`, `PeriodBarRule.Eras`, `MediaHighlightsRule.Lead` | existe: Media/Runtime/Rules, Services/Runtime/Ui/Components/Nav (8833ed2) |
| Gallery words `md_gal_*` (all, all_time, dock, grid, lead, shown, soon, soon_line, timeline) | existe: Media.words.json (8833ed2) |
| Cube glyph `model3d`, `TsBadge.Icon` | existe: Services/Runtime/Ui/Components/Icons/UiIcons.cs, Messages/TsBadge.cs (8833ed2) |
| Dated LivingRoom records (`m_painting_1..9`, `m_lamp_1/2/4` with `when`; Castelo spans) | existe (8833ed2; step 0 done) |
| `MediaGallerySceneTests` | existe: AppShell/Tests/PlayMode (8833ed2): part 2 adds its dock cases there |
| The gallery in the dock (World place), `GridScaleRule` wired to `TsSheet.HeightChanged`, layout C, gold dots | nada encontrado: no dock branch in `MediaGalleryMount` (part 2) |
| Checked form of Selected | not yet: U-MD9b part 1 (now after this part's p1b; the dock's «All» wears the Strong stand-in, as the screen's) |

## MD-676 (rides part 1) · the card's Best of to the mockup (written 14 Dec after the U-MD12c review, 32f25aa)
MD-676 (Arq 14 dez, provisional): «o Best of segue a maqueta — 3 mosaicos (1 grande + 2 empilhados), não 4; escolhe destaques primeiro e completa por tipo (animação/vídeo grande, depois 3D, 360°). O giro do 3D no demo da mão iguala a maqueta (alonga o caminho do arraste, mantém a matemática real). O Best of automático segue o layout Expandable do cartão. Regra do wow (≤ 6 blocos) mantém-se.» It replaces MD-602's «a 4th highlight splits the second slot» and MD-319's «1 big + 3». It is built here because it shares `MediaTileView` and the pick with the gallery. Reuse U-MD12c's `MediaTileView`, `MediaTileMotion`, `MediaTileMotionRule` and `TsDemoRing`; never build a second tile or a second ring.

**Look reference** (sheet each one at ×2 with a filled diff list; U-MD12c's diff lists were empty templates):
- `proj_guides/domains/media/screens/md-25-entries.jpg` (left panel) and `proj_guides/_4.2_TileStories_Lab/design_review/md2_media/ly_best_pl.jpg` (+ `ly_best_pd`, `ly_best_yl`, `ly_best_yd`, tablet `ly_best_tp_pl`):
  - the big tile at the left, about 55 % of the column, as tall as the two right tiles stacked;
  - the right column holds 3D on top and 360° below, with an 8 pt gap between them;
  - each kind chip sits at the tile's **foot, bottom left**. In U-MD12c's print the 3D chip sits mid-tile over the model: wrong.
  - The 3D chip glyph is the cube (`ly_best_pl`). Unity shows the «turn» glyph; if the UiIcons set still has no cube (U-MD2b todo), say so and mark the chip «not yet → icon round».
- `m10_b_motion.jpg` (the motion frames at 0.0 / 1.5 / 3.0 s) and `ly_best_c2_pl.jpg` (the wow block under «Explore all»).

**Tile pick: exactly 3 tiles** (`MediaHighlightsRule.Pick`/`Tiles`, the one rule; its comment and tests change, quoting MD-676):
1. **Big slot:**
   - the first starred highlight (`highlight` ☆) that moves (animation, then video);
   - else the set's first animation, else its first video;
   - else the first starred highlight of any kind;
   - else the set's first picture.
2. **Top right:**
   - the next starred highlight;
   - else the first 3D;
   - else the first 360°, then the first then & now;
   - else the next picture.
3. **Bottom right:** the same fallbacks, in the same order, never repeating a record.
- Fewer than 4 media in the set = the poor strip (MD-142, unchanged).
- The wow block keeps its rule: at most 1, a kind with ≥ 2 records, only when the card has ≤ 6 blocks (MD-142).
- Tests, `MediaHighlightsRuleTests`:
  - the LivingRoom painting set gives exactly 3 tiles;
  - a set with 4 starred highlights still gives 3;
  - with no stars, the big slot is the animation, else the video;
  - the right column is 3D then 360° when present.

**The 3D turn matches the mockup** (MD-676: lengthen the drag, keep the real maths):
- **The ring's path stays as built**, because it already matches the mockup. Measured on `m10_b_motion`, as shares of the tile's width at 0.6 of its height:
  - 3D: 0.25 at 0.0 s → 0.46 at 1.5 s → 0.68 at 3.0 s;
  - 360°: 0.73 → 0.53 → 0.33.
  - These are `MediaTileMotionRule.ModelFrom/To` and `PanoramaFrom/To` today: keep them.
- **The turn is too small today.** The model follows the ring's own travel, 0.43 × the tile width (≈ 62 pt on the 145 pt tile), at `TurntableRule.DegreesPerPoint` 0.3 → **18.7°**.
- **Target:** the mockup's arch swings from showing its left side (0.0 s) through near front (1.5 s) to showing its right side (3.0 s). Estimated sweep **45° ± 5°**; the worker confirms it by matching the 1.5 s and 3.0 s silhouettes on the sheet and reports the number.
- **How:** the subject follows a drag `sweep / DegreesPerPoint` long (45° / 0.3 = **150 pt**), spread over the ring's 3 s on the same `DemoHandRule.Drag` ease. That is a drag scale of 150 / (0.43 × tile width), ≈ 2.4 at 145 pt.
  - It is one constant in `MediaTileMotionRule` (`DemoSweepDegrees = 45`), with the drag length computed from it.
  - Never change `TurntableRule.DegreesPerPoint`: it is the visitor's own sensitivity. U-MD12c added that constant inside `Media/Runtime/Rules/Preview`, which part 3 said was read only. Leave it there, and name it in the report.
- **360°:** the same rule. The pan matches the mockup frames (the dark door near the right third at 0.0 s and near the middle at 3.0 s). Estimate the degrees from the sheet the same way, and keep the rest after 3.0 s.
- Tests: `MediaTileMotionRuleTests` (the 3D yaw at 3.0 s = `DemoSweepDegrees` ± 0.5°; the ring path unchanged); `DemoHandRuleTests` kept.

**The auto Best of follows the card's Expandable layout** (MD-676):
- When the card shows its blocks Expandable (`CardOptions.DisplayExpandable`), the auto Best of is one more compact row like the others: it binds no view and holds no file until a real tap opens it, and a second tap closes it.
- `BlockStackBuilder` gives the auto block the card's display. Today the auto block breaks the «holds no file» check in `PoiCardExpandableSceneTests`; make that test green, never weaken it.
- Print the Lamp all-Expandable before and after.

**Kept as U-MD12c built them:** the «Playing» tag waits for U-MD9b's painter (MD-588); the «0.0 s» pill is not built (MD-675); captions use `captions_start` (MD-674).

**Walk (part 1, added):**
1. The md-25 / `ly_best_pl` sheet: 3 tiles, chips at the foot, the cube glyph or «not yet». [sheet + diff list]
2. The motion sheet at 0.0 / 1.5 / 3.0 s, plus 4.0 s at rest: the 3D sweep measured. [sheet + number]
3. The 4-highlight set gives 3 tiles. [print]
4. The Lamp all-Expandable: the Best of row closed holds no file; a tap opens it. [prints + yes/no]

**Tests added to part 1's filters:**
- EditMode: `MediaHighlightsRuleTests`, `MediaTileMotionRuleTests`, `DemoHandRuleTests`, `BlockStackBuilderTests`;
- PlayMode: `MediaBestOfPrintsTests`, `MediaEntriesSceneTests`, `PoiCardExpandableSceneTests`, the CardSmoke set (§9).
- **Planted break, seen red once:** `Tiles` returns 4 → `MediaHighlightsRuleTests` red.

**Not here:**
- The md-06 / md-17 panel words → `U-MD6c_go.md` (the item page's look round).
- The card bar's order and families. The bar in U-MD12c's prints is the old six (Guide · About · Stories · Media · Games · Visit); the decided bar is Guide · About · Media · Animate · Stories · Games (md-25, `ly_best_pl`). The Animate entry is U-MD9b part 1; the order and Visit leaving the bar are U-MD15 (MD-228). The sheets mark it «not yet → U-MD9b p1 / U-MD15».

## Decisions (verbatim in `U-MD4.md` «Decisions» and `U-MD4a_go.md` «Decisions» unless quoted here; tick each in the plan: applied / later block / [!])
- [ ] MD-05, MD-51, MD-75, MD-99, MD-103, MD-115, MD-127, MD-128, MD-129, MD-130, MD-131, MD-133, MD-149, MD-150, MD-155, MD-248, MD-268, MD-280, MD-323, MD-327: verbatim in `U-MD4.md` «Decisions» (and in `U-MD4a_go.md` where the engine took them).
- [ ] MD-168, MD-184, MD-185: verbatim in `U-MD4.md` «Cited, home elsewhere».
- [ ] MD-338, MD-346, MD-348, MD-349, MD-352, MD-362, MD-368, MD-446..452: verbatim in `U-MD4a_go.md` «Decisions» / `media.md`.
- [ ] MD-107 · Estrutura: uma página da Média (a secção do cartão = a galeria de tudo, grelha mista, Grid ‖ Timeline, filtros por tipo, períodos) + uma página do item comum aos 7 tipos (carrossel misto; só a linha do tipo muda); sai «uma página por tipo»; fotos, vídeos e áudios não são 3 páginas · Editor 1.2.8 + Media gallery, + Media page · código `Media/Runtime/Page/MediaGallery`, `MediaPage` · dados nada novo (o conjunto do lugar) · rec. · MD8
- [ ] MD-120 · Períodos V1: as eras numa linha de cabeçalho mais escura (a escolhida azul cheio, acesa na linha) + os pontos por baixo; ponto com barra interior = chevron ao lado do ano; aberta = no estilo da Sub-row (linha azul em cima, entalhe, fundo branco, ⌃ à direita); V2 separadores e V3 chavetas = opções · Editor 1.2.12 › Gallery › Periods › Look (Header row · Tabs · Brackets) · código pele do elemento Timeline; barra interior = `SubRowView` · dados `app/media.json › periods.look` · rec. · MD8 (comentário dele) · → em parte substituída por MD-134, MD-185
- [ ] MD-134 · Períodos: V1 cabeçalho (por omissão) e V2 separadores ficam os dois como opção do Editor, também dentro da barra de filtros · Editor 1.2.12 › Gallery › Periods › Look (Header row · Tabs) · dados `periods.look` · rec. · MD9 (confirma MD-120 com V2; comentário 4)
- [ ] MD-147 · Períodos no painel: o momento que abre uma 2.ª linha = ponto CTA dourado + chevron (⌄ fechado, ⌃ aberto); os de um só nível ficam simples (sai o dourado do 1700); a 2.ª linha fechada por omissão, abre com um toque no ponto, pendurada dentro do bloco When (linha azul + entalhe) · Editor 1.2.12 › Gallery › Periods › Second line (Closed (default) · Open) · código `PeriodBarRule.HasInner(moment)` + pele CTA do ponto · dados `periods.inner_open:false`; um momento com `moments[]` tem 2.ª linha · rec. · MD10 (comentário 1)
- [ ] MD-166 · Bloco When = elevado por omissão: a linha elevada da Sub-row da tab App (OT-71/77): face `--ts-sheet-open`, `--ts-radius-l`, linha `--ts-accent`, `--ts-shadow-raised` + aresta de luz `--ts-glass-over-edge` (forma levantada do Field, LY2-34); o painel aberto fica no vidro da barra (sem 2.ª placa branca), por isso o When é a superfície mais clara e alta; afundado e brilho = opções · Editor 1.2.4 Sub-row › Well look (Raised (default) · Sunk · Glow) · código `SubRowView` look raised · dados `design.json › theme.cells[well.look]=raised` · rec. · MD11 (comentário 1; muda o omissão do MD-148)
- [ ] MD-167 · 2.ª linha de um momento (1755 aberto): a mesma linha elevada, 4 cantos redondos; o ⌃ num disco de vidro `--ts-glass-over` (36 pt, alvo 44) centrado na linha azul do topo, no canto direito, a linha vê-se por trás · código pele do `SubRowView` (inner) · rec. · MD11 (comentário 2; afina MD-147)
- [ ] MD-214 · Media na doca = A «Fita na doca» (…) ● dourado nas que têm sítio (pontos dourados na parede) (…) · → substituída por MD-235 → MD-248 (the gold dot on a tile stays: md-02, md-28)
- [ ] MD-282 · Áudio na grelha da galeria = mosaico largo de uma linha (capa · «AUDIO · 3:11 · 3 CHAPTERS» · título · ▶), visto R4 m9_g_scroll e R11 m14_gal_s; na fita e a 4 colunas volta a quadrado com a marca 🎧 · código `GalleryTileRule` (tipo áudio → linha larga) · rec. · LY-MD (12 dez)
- [ ] MD-283 · A rolar a galeria no ecrã, a linha 1 (Grid ‖ Timeline + Field-botão) fica presa por baixo da faixa compacta do cartão; no mundo a linha da cabeça da doca já é fixa · afina MD-130 (sem o chip, MD-168) · rec. · LY-MD (12 dez)
- [ ] MD-322 · Trilho de tipos: mostra os tipos que cabem inteiros + o seguinte meio sob o desvanecer; o número sai da largura (R6: 5 + o 6.º em 334 px; o MD-128 dizia 6 + 7.º), nunca fixo; tablet = todos · rec. · U-MD packets (colheita R6·1) · U-MD4
- [ ] MD-326 · Tabela de entradas por origem (`MediaOrigin.Kind`): barra do cartão → galeria All (⌄ do cartão) · bloco Best of → item, lista All (‹ volta ao cartão) · See all → galeria (‹ ao cartão) · On tap Media → galeria sobre a câmara (✕ ao balão) · guia show / link → item + moldura no pormenor (filtrado → All primeiro) · pino ou ponto dourado → item, a média desse sítio (✕ à parede) · paragem da visita → a aba no lugar atual · mosaico → item, a lista filtrada (‹ à galeria com o filtro) · rec. · U-MD packets (colheita R5·1, R6·5; junta MD-112, 143, 211, 221) · U-MD12
- [ ] MD-337 · Linha de filtros fixa ao rolar para encostada à barra principal, sem espaço entre elas · dev 12 dez · LY-MD 2b + U-MD5
- [ ] MD-340 · «6 of 13 have their own spot on the wall» sobe para a linha de cima (total + botão de filtro), sem roubar altura às miniaturas · dev 12 dez · LY-MD 2b + U-MD5
- [ ] MD-388 · «6 on the wall» (MD-340): na doca alta entra no Field-botão como «All · 12 · all time · ● 6» (o ponto dourado = o dos sítios na parede); na cabeça fina «12 media · ● 6 on the wall»; saem a pílula sobre a parede e a linha debaixo das miniaturas · rec. · LY-MD (12 dez)
- [ ] MD-480 · Barra de filtros da galeria, igual em todos os formatos e looks: Grid ‖ Timeline com texto (nunca menu, nunca só ícones, Playful incluído; afina MD-186/392) · espaço ≥ 12 pt · Field-button do tamanho das palavras («All · 12» + ícone) encostado à direita (afina MD-168/184/264); sem placa; ~12 pt até ao 1.º azulejo · rec. · MD18
- [ ] MD-481 · Filtros abertos = um só painel que inclui a linha de cima (a linha é a cabeça do painel); sem bico nem linha azul (substitui MD-127/150 «painel pendurado») · rec. · MD18
- [ ] MD-483 · Nova família «Chevron» da tab App (1.2), definida uma vez: Primary (…) · Secondary (face 40 %, sem aresta nem sombra: abrir uma linha, os filtros; = MD-336/392) (…) · rec. · MD18 · «Arq 14 dez»: segue o print (sem linha no topo da linha interna)
- [ ] MD-525 · single_opens ligado: abrir uma galeria cuja lista (já filtrada) tem um só registo abre logo esse item (sem nível de galeria; ‹ volta à origem); desligado (omissão) = a galeria com um azulejo grande (MD-131) · líder Média · U-MD6a (built in `MediaService.Open`; kept)
- [ ] MD-565 · Plano final da Média = `proj_guides/domains/media/_media.md` (31 ecrãs com o print canónico, 4 dimensões, fluxos, blocos); `screens/` + `screens.json` mudaram (…); a referência de look de cada pacote U-MD = esses ecrãs (…) · líder MD-F · MD-F
- [ ] MD-567 · Caminho na Média (NB-95): a galeria (nível 2) não tem caminho; o item (nível 3+) mostra «Home › lugar › Media» na cabeça (…) · líder MD-F · U-MD6b
- [ ] MD-571 · A página do item no ecrã é aberta pelo AppShell (`AppMediaHost` …); o cartão nunca a hospeda; o bloco galeria do cartão mantém o `PictureViewer` até ao U-MD12 (entradas) · líder Média (MD-L2) · U-MD6b
- [ ] MD-597 · «Explore all N ›» do bloco Best of mantém o comportamento de hoje da galeria do cartão (o `PictureViewer` sobre as imagens do lugar, a partir da 1.ª) até ao U-MD4b, que troca essa chamada por `MediaService.Open(set, "", SeeAll)` (a página da galeria); a diferença (N conta todas as médias, a caixa de luz só mostra imagens) fica dita no relatório · Arquiteto (MD-L3 Q2) · U-MD12/U-MD4b
- [ ] MD-598 · A porta de pele do U-MD2b e do U-MD3b = MD-565 (…); a validação LY-MD 2b deixa de ser porta · Arquiteto (MD-L3 Q1) · U-MD2b/U-MD3b (read for U-MD4b too: MD-446's «after LY-MD 2b» falls)
- [ ] MD-601 · A coluna ‹/✕ da tabela de entradas (MD-326) é do caminho da app (…) · líder Média (MD-L3) · U-MD12
- [ ] MD-604 · O bloco Best of automático (…) fica em 1.º na secção Media do lugar (…); os blocos galeria escritos pelo autor mantêm os seus looks (e o `PictureViewer`) · rec. · líder Média (MD-L3) · U-MD12
- [ ] MD-607 · Selecionado da maqueta (…) = o «✓» (…); entra como forma «Checked» do estado Selected do `TsIconButton` (…) · rec. · líder Média (MD-L3) · U-MD2b (built in U-MD9b part 1)
- [ ] MD-636..641 (this round, MD-L5; in `media.md`): copy them here from the file when you start.
- [ ] MD-649 · A Sub-row tem UM desenho, o do DC-82 (linha azul no topo que arredonda suave nas pontas, ⌄ pequeno e meio transparente sobre a linha); todas as segundas linhas (filtros, When, tipos) usam-no; só há override com razão escrita; não se volta a perguntar · Dev 14 dez (q09; substitui o «MD-483 segue o print» da linha Arq 14 dez) · U-MD4b
- [ ] MD-650 · Cabeça da doca: só a fina (MD-264), com mais ~1 mm (6 pt) entre a pega e a linha de botões, para o arrasto nunca cair num botão · Dev 14 dez (q10) · U-MD4b parte 2
- [ ] MD-654 · Passam para a fatia «prefs»: ViewModeControl (lista/mapa), MediaState.ColumnsPinned, PagePlaceRule place.last (muda o MD-402: passa a gravada), giroscópio do 360, velocidade, legendas do visitante; ficam onde estão: CardLocalState, RecentSearchesManager, MediaItemState/See through, TourPlaceKey, HintKey · rec. · MD21 · U-MD (escolhas)
- [ ] MD-659 · Capa por tipo: vídeo/animação = um momento (omissão 0:05) ou uma imagem; 3D/360 = a vista de entrada ou uma imagem; `preview` ganha `cover_at` (s) · Editor 5.1 › Cover · rec. · MD21 · U-MD (capa)
- [ ] MD-660 · Pré-visualização na galeria: vídeo/animação de–até 3–6 s sem som (MD-346/452 ficam); 3D/360 = volta lenta (omissão) · um caminho de vistas (`preview.path[]` MediaView, «+ Add this view») · uma imagem · Editor 5.1 › Preview / Preview path · rec. · MD21 · U-MD (capa)
- [ ] MD-667 · O realce de uma parte/pormenor escolhido usa a moldura de câmara global (DC-160/DC-213, a mesma peça do Guia), mais suave que o contorno; no 3D a parte pode ser um sub-modelo com a sua própria moldura. Dono: a peça da moldura (não a Média).
- [ ] MD-669 · (Arq 14 dez, provisório) O «Best of» automático fica no About, logo a seguir aos Quick Facts (senão a seguir ao cabeçalho), como em todos os prints (md-25, m9_b_best, m10_b_rec, ly_best_*); substitui só o lugar da MD-604 («primeiro na secção Media»). O Guia chega lá por About › o mosaico.
- [ ] MD-670 · Dev 14 dez: «On the wall / On screen» fica guardado entre visitas (muda a MD-402: `place.last` passa a preferência gravada, MD-654) · capa de vídeo/animação por omissão = 0:05 (MD-659 confirmada) · «Continuar?» pergunta também na visita 360 (muda a MD-662: retomar em vídeo, áudio, animação, visita 3D e visita 360).
- [ ] MD-671 · MD-484 vs MD-665 vs MD-667 por fechar (pergunta ao dev): recomendado = a mesma peça da moldura de câmara para tudo; na cor da parte quando o visitante toca num ponto, dourada só quando o Guia mostra.
- [ ] Arq 14 dez (media.md line 35) · «MD-597 lightbox até U-MD4b» · «MD-607 Checked ✓» · ~~«MD-483 segue o print»~~ (→ MD-649).
- [ ] Dev 12 Dec (binding): «completeness over speed · see what exists, no duplicates; merge duplicates · same skeletons screen ↔ world and across domains · data fields are a framework · dates from WallTime · dark-skin Editor prints».

### How the lines land here
- **Applied, part 1:** MD-107 (the page), MD-168/184/480 (the row, the Field-button, its states), MD-637 (its words on the screen), MD-481 (one panel), MD-128/149/155/322 (the rail, its states, its fit), MD-103/120/134/147/166/167/185/327 + eras (the When block; MD-349 closed by fea7f31), MD-51/75 (a period tap = filter + clock), MD-130/283/323/337/450 (collapse), MD-133/280/323/338/451 (pinch on the screen), MD-131/282 (big tile, audio wide row), MD-346/352/452 (tile previews and their image), MD-326/597/601 (landings), MD-639 (the foot), MD-640 (gold dots only in the world), the look rows (MD-120/134/147/150).
- **Applied, refresh:** MD-649 (second lines = DC-82), MD-650 (head + 6 pt), MD-659/660 (cover 0:05 once `cover_at` exists; preview 3-6 s, slow turn), MD-669 (‹ from the gallery back to About), MD-670 (screen ↔ wall as last chosen, read only), MD-667/537 (the Guide's show of a tile = `TsShowFrame`).
- **Later, refresh:** the prefs block (MD-651..654: `ColumnsPinned`, `place.last` persisted), the cover block (MD-645/659..661: `cover_at`, `path[]`, `start_at`, 5.1 rows), the resume block (MD-646/662/670), the points block (MD-647/663..665, MD-671).
- **Applied, part 2:** MD-248/268/280/451 (the dock's columns and the strip), MD-264/309 (the head row), MD-340/388 (the dock's words and «12 media · ● 6 on the wall»), MD-214 (the tile's gold dot), MD-51 (the wall's clock in the world).
- **Later:** U-MD5b (the Timeline view), U-MD10 (flight, the wall's gold dots), U-MD14 (first-time help), OT (On tap Media), U-MD9b part 2 (`AnimatePage` = this page in List view, MD-255).
- **N/A, superseded:** MD-127/150 «painel pendurado» (→ MD-481); MD-130 «chip … ×» (→ MD-168); MD-186 Playful icons (→ MD-480); MD-214/215/235 dock variants (→ MD-248); MD-120 «linha azul em cima, entalhe» on the inner line and MD-147 «pendurada … linha azul + entalhe» (→ MD-481, then MD-649: the Sub-row's DC-82 design, over md-22); MD-120 V3 Brackets (→ MD-134); MD-128 «6 + 7.º» (→ MD-322); MD-388 «story order» in the words (→ MD-637).

## What exists
| Piece | State |
|---|---|
| `GalleryFilterRule` (Kinds, ShowsKindFilter, HasTimeline, Apply, Fits incl. era, IsAll), `PeriodBarRule` (Points, Stop, Era, Moment, HasInner, Reading, State, Tap), `GalleryCollapseRule`, `GridDensityRule` (1-6, MarkOnly), `GridScaleRule` (Of, Breaks), `MediaPreviewRule.Range` | existe: Media/Runtime/Rules (U-MD4a; era filter fea7f31) |
| `MediaState.Filter` / `ColumnsPinned`, `MediaService.Open` (gallery level, single_opens MD-525), `MediaService.Filter`, `CarouselRule.ListFor`/`Mark` | existe: Media/Runtime/Service, Media/Runtime/Rules |
| `EraRule` (Eras, Find, SpanOf, Of, OfYears, Name, ShortName), LivingRoom `eras.json`, `TimeState.SetTime` | existe: WallTime/Runtime/Rules/Eras, Apps/LivingRoom/Data, WallTime/Runtime/State |
| 1.2.12 / 3.1.8 rows Sub-row, Single opens, Kinds order, Columns, Collapse, Breakpoints; `MediaGallerySettings.filter_bar_look`, `periods.look`, `periods.inner_open` (data only, no rows) | existe: Media/Editor/MediaKitRows.cs, Media/Runtime/Data/MediaKitData.cs |
| `TsField` button (Lead/Rest, Chosen, OpenRing, `ButtonState`), `TsSegmented` compact (words), `SubRowView` (well looks, period looks, Mist, inner row, Chevron), plain icon button, `TsVolume` | existe: Services/Runtime/Ui/Components (U-MD2b a6d7ec5) |
| `TsSheet` dock (Head, `HeightChanged`), `DockHeadRule` (None/FilterRow/PageControls), PageView Sheet page | existe: Services/Runtime/Ui/Components/Surfaces (U-MD3b c6a4bc7) |
| `GestureMap` (pinch), `PinchRule`, `FadeEdgeRule`, `ScreenBandRule` | existe: Services/Runtime/Rules/Gestures, Services/Runtime/Ui/Shared, Services/LookKit |
| Preview owner (`CardPreviewService`, `CardPreviewStage`, `TurntableRule`, `PanoramaViewRule`) | existe: Media/Runtime/Preview, Media/Runtime/Rules/Preview (U-MD8b; read only) |
| `AppMediaHost` (`MediaPathLink`, `MediaPageMount`: item level only; a gallery level shuts the page) | existe: AppShell/Runtime/AppMediaHost.cs |
| «See all {0}» from the Coming soon state → `Open(set, "", Origin)` | existe: Media/Runtime/Page/MediaItemPage.cs:487 |
| `PictureViewer` lightbox (the card's gallery block, picture elements) | existe: Card/Runtime/Elements/PictureViewer.cs, Card/Runtime/Blocks/Media/GalleryBlockView.cs:195 |
| `MediaOrigin.Kind` (`CardBar · SeeAll · GalleryTile …`), `MediaEntryRule`, Best of «Explore all N ›» → gallery level | existe: U-MD12 parts 1-2 (45cf142, 6b9205e); U-MD12c (prints, motion) still before this round |
| Checked form of Selected | **not yet**: U-MD9b part 1 (soft gate) |
| Card bar = one scroll with group jumps (`NavBarView`, `NavController`) | existe: Card/Runtime/Navigation/Screen |
| Kind words `md_kind_*` | existe: Media/Runtime/Words/Media.words.json (check «3D» vs the print's «3D model», «360° view»: the tile chip may need its own word, named) |
| `MediaTileView` (Best of tiles: picture, kind chip, preview loop) | existe after U-MD12 (Arq 14 dez; Media/Runtime/Page): extended here |
| `TsShowFrame` (the camera frame, one general piece, DC-200; gold corners of a shown tile, MD-537) | existe: Services/Runtime/Ui/Components/Show/TsShowFrame.cs |
| `MediaPreview {image, from, to}` (no `cover_at`, no `path[]`, no `start_at`) | existe: Media/Runtime/Data/MediaKinds.cs (MD-659/660/661 fields = the cover block's) |
| Visitor prefs slice (MD-651) | nada encontrado: `class .*Prefs\|"prefs"` under `Services/Runtime` (only `SaveSliceRegistry`): the prefs block makes it |
| `MediaGalleryPage`, `GalleryFilterBar`, `GalleryTileRule`, `SubRowFitRule`, `PeriodBarRule.Eras`, `GalleryFilterRule.Summary`/`OnWall` | nada encontrado: `class MediaGalleryPage\|GalleryFilterBar\|GalleryTileRule\|SubRowFitRule`, `Eras(`, `Summary(`, `OnWall(` under `Framework/**/*.cs` (only `GalleryFixtures.Eras()` in tests) |
| Gallery words («all time», «N shown», «Story order», «Oldest first», «Newest first», «N media», «N on the wall») | nada encontrado: `all time\|story order\|_shown\|on_wall` in `Media.words.json` |
| Dated media in the LivingRoom | nada encontrado: `grep -l '"when"' Apps/LivingRoom/Data/media/*.json` (none) → step 0 |

## Files
- **Part 1:**
  - data (step 0, only if U-MD5b step 1 has not run): as `U-MD5b_go.md` step 1 says.
  - create: `Media/Runtime/Page/MediaGalleryPage.cs`, `GalleryFilterBar.cs` (+ their USS in `MediaPage.uss` or `MediaGallery.uss`); `Media/Runtime/Rules/GalleryTileRule.cs`; `Services/Runtime/Ui/Components/Nav/SubRowFitRule.cs` (pure).
  - change: `MediaTileView.cs` (U-MD12's: grid sizes, chip forms, gold dot, audio shape; the Best of prints stay identical, checked by U-MD12's `MediaEntriesSceneTests` and a before|after Best of print), `GalleryFilterRule.cs` (+ `Summary`, `OnWall`), `PeriodBarRule.cs` (+ `Eras`), `MediaService.cs` (filtered → All step), `AppShell/Runtime/AppMediaHost.cs` (mount the gallery level), the card host slot (question 1), the Best of «Explore all» call (U-MD12's file, one line, MD-597), the card bar's Media (`CardBar` landing), `Media.words.json` (gallery words), `Media/Editor/MediaKitRows.cs` (three rows).
  - tests: EditMode new `SubRowFitRuleTests`, `GalleryTileRuleTests`; changed `GalleryFilterRuleTests` (Summary, OnWall), `PeriodBarRuleTests` (Eras); PlayMode new `MediaGallerySceneTests` (AppShell, beside `MediaItemPageSceneTests`); changed `MediaEntriesSceneTests` («Explore all» lands on the gallery; quote MD-597).
- **Part 2:**
  - change: `MediaGalleryPage.cs` (World place: head row in `TsSheet`, `HeightChanged` → `GridScaleRule`, layout C, gold dots), `AppMediaHost.cs` (the dock page), `Media.words.json`.
  - tests: `MediaGallerySceneTests` (dock cases), `MediaGalleryDockSceneTests` only if the dock fixture cannot share the screen one (name it).

## Index change (applied by the Architect at the go)
- Part 1: `app.design-system.media-kit.gallery-filter-bar-look` (Default · Titled sections), `.gallery-periods-look` (Header row · Tabs), `.gallery-periods-second-line` (Closed · Open); the same three under `…changes-` (3.1.8, inherit). Unity column: `Media/Editor/MediaKitRows.cs`. Help: behaviour words, app-agnostic.
- Part 2: none new (Breakpoints exists).
- Counts + `EDITOR_INDEX.md` (render_index.py).

## Steps
- **Part 1:**
  0. Data: if no LivingRoom record has `when`, run `U-MD5b_go.md` step 1 as written; log the painting set's points, eras and the moment (`PeriodBarRule.Points`, `.Eras`, `HasInner`).
  1. Harness: the gallery prints at ×2 (390 pt on 780 px).
  2. Rules: `GalleryFilterRule.Summary`/`OnWall`, `PeriodBarRule.Eras`, `GalleryTileRule`, `SubRowFitRule` + EditMode tests.
  3. `MediaTileView` extended (Best of before|after print identical) + the grid; `MediaGalleryPage` in the card at the card bar's Media → md-01 sheet + diff list.
  4. The panel (`GalleryFilterBar`): rail + fit, When, foot → md-22 sheet + diff list; the four looks (no print: lines).
  5. Collapse, pinch, timings; tile previews (RM still).
  6. Landings: CardBar, «Explore all» (already swapped: check it lands), GalleryTile, filtered → All.
  7. Three Editor rows (dark skin prints, default + 620 pt).
  8. Walk; tests.
- **Part 2:**
  1. The page in the dock (U-MD3b World place): head row → md-10 sheet.
  2. Heights 440 / 300 / 260, landscape → md-02, md-28 sheets + the `GridScaleRule` table as measured.
  3. Gold dots, «● 6», a period tap moving the clock.
  4. Walk; tests.

## Visual walk (phone portrait 390 pt, Premium light first, then the four looks; **dark skin** for Editor rows)
- **Part 1:**
  1. md-01 sheet: overline, row (words, ≥ 12 pt, Field at the right the size of its words, no plate, ~12 pt to the first tile), big tile, kind chips, audio wide row, no path line. [sheet + diff list]
  2. Field-button: «All · 12» → a kind «Animations · 3» → + a period «Animations · 3 · 1755»; chosen ring; pressed 97 % + sunk; open halo + ⌃. [frames ×4, «no print» for chosen + pressed]
  3. md-22 sheet: one panel with the top line, rail (All Checked, the CTA kind, the half kind under the fade), era keys, point discs, 1755 ⌃, second line, foot; the rail, When and second line carry the Sub-row's DC-82 top line and small chevron (MD-649, «decided» in the diff list), sheet beside `r11_media.jpg`. [sheet + diff list]
  4. Rail fit: phone portrait (whole + half, measured) and tablet (all). [prints + numbers]
  5. A period tap: the grid filters, the Field's words change, the clock moves (`TimeState` value in the log); tapped again = all time. [log + prints]
  6. Scroll: the panel rises away in 200 ms, the top line pinned flush under the card's compact strip; top reopens; Over + veil. [strip]
  7. Pinch 1 · 2 · 4 · 6: nearest snap, dots for 1 s, cross-fade 200 ms; at 4+ marks only; audio square. [prints ×4]
  8. Tile previews: a video tile loops muted in view, 3D turns, 360 pans; Reduce Motion = still; scrolled off = paused. [strip ×3]
  9. Landings: the card bar's Media → gallery All; «Explore all 12 ›» → the gallery (no lightbox); a tile → item with the filtered list, ‹ back to the gallery with its filter; a guide show of a hidden item → All first. [yes/no ×4 + log]
  10. Editor rows change the page at once (dark skin, default + 620 pt). [yes/no per row]
- **Part 2:**
  1. md-10 sheet: grab zone 12 pt + 6 pt (MD-650) + row 40 pt + 8 pt = content at 66 pt; no plate, sides 16 pt; a drag that starts 2 pt above the row moves the dock and taps no button. [sheet + measures + yes/no]
  2. md-02 sheet at 440 pt: 3 columns, big tile 2 × 2, «All · 12 · all time · ● 6», marks, gold dots. [sheet + diff list]
  3. 300 pt → 4 columns; 260 pt and landscape → md-28 (strip, «12 media · ● 6 on the wall», one filter button); the button opens the dock with the panel open. [sheet + measures]
  4. After a pinch the height no longer changes the columns, but < 280 pt still gives the strip. [prints]
  5. A period tap in the dock moves the wall's clock (log) and the wall answers. [log + print]

## Tests (feature tier)
- **Part 1:**
  - EditMode, new: `SubRowFitRuleTests` (whole + half from widths; all fit; none fit), `GalleryTileRuleTests` (audio wide at 1-3 columns, square at 4+ and in the strip).
  - EditMode, changed: `GalleryFilterRuleTests` (+ Summary: «All · 12», kind, period words, screen vs dock; + OnWall), `PeriodBarRuleTests` (+ Eras: only the eras a record fits, in the wall's order).
  - EditMode, kept: `GalleryCollapseRuleTests`, `GridDensityRuleTests`, `GridScaleRuleTests`, `CarouselRuleTests`, `MediaPreviewRuleTests`, `MediaWhenRuleTests`, `EraRuleTests`, `FadeEdgeRuleTests`, `GestureMapTests`, `PinchRuleTests`, `MediaKitDataTests`, `EditorRowBindingTests`, `RulePurityTests`, `UiKitGuardTests`, `LiteralGuardSpecTests`, `AssemblyLevelTests`, `StaticStateGuardTests`.
  - PlayMode, new: `MediaGallerySceneTests` (real taps: the card bar's Media opens the gallery; the Field opens the panel; a kind filters; a period filters and moves `TimeState`; real scroll collapses and the top reopens; a two-finger pinch changes columns; a tile opens the item with the filtered list and ‹ returns with the filter).
  - PlayMode, changed: `MediaEntriesSceneTests` («Explore all» → the gallery page is visible, not only the level; the level part is U-MD12's, 6b9205e).
  - PlayMode, kept: `MediaServiceSceneTests`, `MediaItemPageSceneTests`, `MediaControlsGalleryTests`, `CardGalleryTests`, `PoiCardNavBarSceneTests`.
  - **Planted break, seen red once:** a period tap filters but never calls `TimeState.SetTime` → `MediaGallerySceneTests` red.
- **Part 2:**
  - EditMode, kept: `GridScaleRuleTests`, `DockHeadRuleTests`, `GalleryFilterRuleTests`.
  - PlayMode: `MediaGallerySceneTests` (+ dock heights 440 / 300 / 260 by a real handle drag; landscape; the strip's filter button opens the dock with the panel open; after a pinch the height keeps the columns).
  - PlayMode, changed (quote MD-650): `DockSheetSceneTests` (U-MD3b; content at 66 pt); kept: `ComponentKitViewTests`.
  - **Planted break, seen red once:** `GridScaleRule` ignores `pinned` in the page's call → `MediaGallerySceneTests` red (the rule's own test stays green: the page must pass it).
- Filters: build them from the names above (`TileStories.Editor.Tests.<Name>` / `TileStories.Tests.<Name>`); check each name's namespace in its file before a run (`GalleryFilterRuleTests` = `TileStories.Editor.Tests`; `MediaControlsGalleryTests` = `TileStories.Tests`).

## Out of scope
- The Timeline view (U-MD5b); the tile's flight and the wall's gold dots (U-MD10); the item page (built U-MD6b..8b); Animate's page (U-MD9b part 2); first-time help (U-MD14); On tap Media (OT); the Best of block's look (U-MD12).
- `time.json` and `eras.json` contents (Time domain): read only. `Media/Runtime/Preview`, `Media/Runtime/Rules/Preview`, `Media/Runtime/Page/Pieces`: read only.

## Stop condition
- **Part 1:** stop and report when md-01 and md-22 sheets are judged, the walk is all yes or named, the three rows are printed, and the filters are green.
  - Started before U-MD12 part 1 is committed = wrong order: stop.
  - The gallery cannot sit inside the card without the card building it (question 1) → stop after step 2, report the two ways with a print each.
  - A print element has no line and no owner (the ↗ disc, question 2) → build per the recommendation, print it, ask in the report; never invent a second behaviour.
- **Part 2:** stop and report when md-02, md-10 and md-28 sheets are judged, the `GridScaleRule` table is measured, and the filters are green.
  - The dock's head needs a `TsSheet` change beyond its built states → stop, report.

## Report
`round-close`, plus: the ID checklist; md-01 / md-22 (part 1) and md-02 / md-10 / md-28 (part 2) sheets + diff lists; the set log of step 0; the rail fit numbers; the `GridScaleRule` table as measured (height → columns / layout); the MD-597 difference (N counts all media; the gallery now shows them all); planted-break evidence; XML paths; learning notes.

## Open questions (recommendation taken; go on)
1. **Where the gallery shows on the screen** (MD-638). md-01 shows it inside the card (head, tile strip and bar stay; no path), while the card bar today jumps within one scroll and MD-604 puts the Best of first in the Media section. Options: (a) the gallery page over the card's body, mounted by `AppMediaHost` into a card host slot (the card never builds it, MD-571); the bar's Media lit; About or any other bar entry closes the gallery level · (b) the gallery as the content of the card's Media section in the scroll (the Best of above it) · (c) the pages layer like the item page (card hidden; contradicts md-01). **Rec. (a)**: it matches md-01 and MD-326 «barra do cartão → galeria All (⌄ do cartão)», keeps one page in two places (MD-107), and the Best of stays the card's block (MD-604).
2. **The ↗ disc on md-01's big tile** has no line. Rec.: the item's Full view (`FullViewRule`, the common Full of the item page), a tap on the tile elsewhere = the item page; the report shows the print and asks.
3. **The chosen point disc**: ~30 pt in md-22 vs 22 pt in MD-185; the track pale accent grey (print) vs beige `--ts-progress-track`. Rec.: the print (one theme token each, `--ts-period-dot` 22 / chosen 30, the track from the print), named «print over MD-185» in the diff list.
4. **Filter bar look options** (MD-150): only Default (md-22) and Titled sections (`m10_f_d2`) have a print in a frame MD-481 keeps; Tabs and Dark header (MD-127) only in the hanging-panel frame (superseded). Rec.: the row lists the two with a print; Tabs and Dark header wait for a print (MD-641).
5. **The Timeline segment before U-MD5b**: shown (the print) and lands on the «Coming soon» state (rec.) vs hidden until U-MD5b.
6. **Order control**: one button that steps Story order → Oldest first → Newest first (rec., the print shows one button) vs a small menu.
7. **MD-649 vs md-22** (the When block and the second line): the Sub-row's DC-82 design (decided by the developer, «never ask again») over the print's raised cards; rec. and binding: DC-82; the md-22 sheet names the two elements «decided».
8. **MD-667 cites DC-160/DC-213** for the camera frame; the frame piece's line is DC-200 (`TsShowFrame`, MD-121). Rec.: read MD-667 as DC-200 (a wrong-ID slip); the Architect corrects the line.
9. **(part 2, MD-L6) MD-678 in the dock**: md-02 (3 columns) shows no tall video. Rec.: the tall video stays a 2-column shape; at 3+ columns the video is a square tile; named «no print» in the md-02 diff list. The Architect may extend MD-678 instead.

> Arq 14 dez: `MediaTileView` (Media/Runtime/Page) é construído no U-MD12 (Best of = 1.º cliente). O U-MD4b estende-o (tamanhos da grelha, pontos dourados); não cria um segundo mecanismo de movimento de mosaico.
