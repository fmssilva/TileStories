# U-MD12 · The card and the entries: the Best of block, the wow block, entries by origin, then the card merges · M+M · skin (two rounds)
Brief for two worker rounds, one file (**Opus · Opus**).
- **Part 1 (entries):** the card's Best of block with its motion, the wow block and the poor strip, the entries into Média by origin, the guide's `show m:`, and `short_name`.
- **Part 2 (merges):** the card's media frame onto `TsMediaFrame`; the card's video bar onto `TsSegmentBar`; the 4.6 caption and speed rows into 1.2.12; About blocks in the item panel; two item-panel fixes left here by U-MD8b and U-MD7c (MD-631).
- **Part 3 (U-MD12c, added 14 Dec):** prints and sheets, Best of motion, the per-block captions and speeds three-way choice; see «Part 3» at the end.

**Refreshed 14 Dec · MD-L4 (binding over the rest of this file):**
- The MD-Q answers are in (media.md line «Arq 14 dez», provisional; the developer reviews at 10:00): MD-602 Best of 1 + 2, a 4th highlight splits the second small slot · MD-605 `short_name` optional (no longer «waits his OK») · MD-597 «Explore all» keeps the lightbox until U-MD4b. If the developer changes one at 10:00, only that part is redone (the line says so).
- The gate MD-603 is open: U-MD8b-1 (a7a4e6c) and U-MD8b-2 (adad682) are committed. U-MD2b (a6d7ec5) and U-MD3b (c6a4bc7) are committed too.
- **Runs after U-FX6** (the T-FULL reds, `plans/U-FX/U-FX6_reds.md`): `CardGalleryTests` (in this round's filter) has stale and flaky rows that U-FX6 owns. Start only when U-FX6 is committed; a `CardGalleryTests` row still red at the start = say so, never fix it here.
- `StaticStateGuardTests` and `DomainCategoryGuardTests` cover the Media statics and fixtures (U-FX6 adds the resets and `[Category]`): every new static or fixture of this round follows them from the start.

Read it whole first. Then read:
- `U-MD12.md` (the packet, with «Update 12 Dec» and «Update 13 Dec»: binding where they differ; this brief is binding over all);
- `U-MD6b_go.md` and `U-MD7b_go.md` (the item page and the time pieces you open and reuse);
- `U-MD8b_go.md` (the preview owner now in `Media/Runtime/Preview`);
- `_ledger.md`; `domains/media/_todo.md`; `proj_guides/domains/media/arquivo/decisions.md`: the lines below and MD-597..606 (MD-L3); `navbar.md` NB-60..100 (the path owns ‹ and ✕); `detail-card.md` DC-300..327 (the card as built, DC-327 = media on the text column).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1: sheet + diff list), `editor-rows`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Card --focus Runtime/Blocks/Media Runtime/Elements Runtime/Show Runtime/Navigation`
- `python tools/ctx.py Media --focus Runtime/Rules Runtime/Service Runtime/Show Runtime/Page Runtime/Preview`
- `python tools/ctx.py AppShell --focus Runtime`

Never a bare `ctx.py Media`; never raise a cap.

**Runs after** U-MD8b-1 and U-MD8b-2 are committed (MD-603). The Best of 3D and 360 tiles use the preview owner that U-MD8b-1 moves into Media. This round never edits `Media/Runtime/Preview`, `Media/Runtime/Rules/Preview` or `Media/Runtime/Page/Pieces`: it only reads them. A change there that it needs → stop, report. Never together with U-MD5a, U-MD3b or U-MD2b (one Unity owner).

## Look reference (`tools/sheet.py`; the mockup is the skin, never the Lab)
- Canonical print **md-25** (`proj_guides/domains/media/screens/md-25-entries.jpg`), left panel only. It shows:
  - the Media block on the card: overline «MEDIA · 12»;
  - the sentence «Discover every video, animation, 3D model and more about the Ribeira Palace» in the title face;
  - the big tile playing, with the «Playing» tag and the «Comes alive · 3» chip;
  - two small tiles, 3D (with the 1.5 s count) and 360°, each with its kind chip;
  - the row link «Explore all 12 ›».
- The middle panel (On tap row) is OT's. The right panel (picture link in a text, the dock) is U-MD10/U-MD11's. Neither is built here.
- Looks + formats: `_media.md` §1 md-25: `ly_best_pd`, `ly_best_yl`, `ly_best_yd`, `ly_best_tp_pl` (tablet).
- Sheet: `python tools/sheet.py proj_guides/domains/media/screens/screens.json --unity-dir <your prints> --out <scratch> --only md-25`. Diff list per element: same / not yet → block / wrong → fixed before the report.
- **md-25 shows 1 big + 2.** MD-156 says «1 grande + 3». The print wins for the layout of a set with 3 wow kinds. With a 4th highlight, the second small tile slot splits in two (MD-602, adopted 14 Dec, provisional). Print both cases; the 4-highlight print goes in the report for the developer's 10:00 review (no [!] any more unless he changes it).
- **No current print:**
  - the wow block «Comes alive · 3» on its own;
  - the poor-place strip;
  - Reduce Motion (the still poster).
  Build each from its lines and mark it «no print: lines X» in the report.
- Part 2 has no new look. Card prints before/after must be identical except the decided merges.

## Goal · part 1 (entries)
- **`MediaEntryRule`** (Media/Runtime/Rules, pure, MD-326 as now read):
  - `(MediaOrigin.Kind, item?) → Lands {Gallery | Item | Tab}` + `List {All | Filtered | Spot}`.
  - The Back and ✕ columns of MD-326 are **not** Media's any more. ‹ = `RouterRule.Back` (one line), ✕ = `ClosePath` (NB-69/71/85, MD-601). The rule carries no back or close targets.
- **`MediaOrigin.Kind`** (`Media/Runtime/Service/MediaSet.cs`): `CardBar · CardBlock · SeeAll · OnTap · GuideShow · Link · WallPin · TourStop · GalleryTile`, plus `None` (today's opens). One field, no second origin type.
- **Best of** = a look `best_of` of the card's Gallery block (MD-141/145/156; no new block kind):
  - picks: `MediaHighlightsRule.Pick` (built; MD-319 order);
  - which blocks: `MediaHighlightsRule.Blocks(set, cardBlocks, place.media.blocks)` (built; MD-142: Auto · Best of only · None);
  - the auto block sits first in the place's Media section (MD-604);
  - words: overline «MEDIA · N» (DC-305 overline style), the sentence (8.2 Terms; `{place}` = the place's name), «Explore all N ›» as a row link.
  - **Motion:**
    - the big tile plays the record's `preview` range in a muted loop (`MediaPreviewRule.Range`, MD-346/352). A video plays through `Media/Runtime/Playback`. An animation without a painter shows its `preview.image` (MD-588) and the report names it.
    - The `TsDemoHand` turns the 3D tile and pans the 360 tile for 3 s, then rests (`DemoHandRule`). The tiles draw through the preview owner (read only).
    - Reduce Motion or 1.2.12 autoplay Off = the still poster (`preview.image`, else the frame).
    - Paused when off screen (the card's scroll).
    - Autoplay over 5 s has pause and stop through Reduce Motion and the autoplay row (WCAG 2.2.2; packet «Risks»).
  - Crops keep `focus` (MD-353).
- **Wow block** (at most 1; MD-142): «Comes alive · N» (or the kind's words), the same tile look with that kind's records.
- **Poor strip** (< 4 media): one row of the set's tiles, no sentence.
- **Entries wired now:**
  - **Best of or wow tile** → `MediaService.Open(set, item, CardBlock)`. The item page opens (`AppMediaHost` mounts it, MD-571); the router line is the card's child.
  - **«Explore all N ›»** → today's card gallery behaviour until U-MD4b (MD-597): the `PictureViewer` lightbox over the place's pictures, from the first. U-MD4b swaps that one call for `Open(set, "", SeeAll)`.
  - **Guide `show m:<id>` / a link** → the item, through `MediaService.Follow` (built). `MediaShowTargets` gains Reach for `m:` under `poi:`:
    - when the record is a Best of tile: the steps `BarItem` (the card bar's Media) › the tile;
    - otherwise: `Link` (it lands on the item). The gallery tile step comes with U-MD4b.
    - `d:` under `m:` frames the detail with `TsShowFrame` (built).
- **Not wired, the table only** (each named with its block): `CardBar`, `OnTap` and `GalleryTile` (U-MD4b, OT); `WallPin` (U-MD10/U-MD13); `TourStop` (U-MD15, MD-503).
- **`short_name`** (MD-605; the developer's 14 Dec Q3, adopted 14 Dec): an optional, per-language visitor field on the place (`POIData.short_name`, Places 3.3.1 › Its name, under Name). The Coming soon CTA uses it: «See the palace's 11» (md-17) when set, else today's «See all 11». **Never in the path** (MD-518 kept: the path cuts the full name). Empty = today's words, so every wall stays the same.

## Goal · part 2 (merges; after part 1 is committed)
- **`MediaFrame` → client of `TsMediaFrame`** (MD-311, DC-224; left by U-MD6b-2).
  - The card element keeps its classes and numbers. Card prints at Half and Full are identical before and after (U-FX2 4e2188d / DC-327: media on the text column).
  - Not identical → stop, report both prints.
- **The card's video chapter bar → `TsSegmentBar`** (left by U-MD7b; `SegmentBarRule` is the one rule). Card video prints identical, or the decided difference named.
- **4.6 card rows «Captions at start» and «Speeds»** → read from 1.2.12 › Item page (`item.captions`, `item.speeds`; MD-591).
  - The card rows become `moved` index entries.
  - The card reads the Media kit through `MediaService.Settings`. One value, two readers.
- **About blocks in the item panel** (MD-579): `AppMediaHost` gives `MediaItemPanel.About` the card's block views. Without it, caption + credit (as now).
- **Two item-panel fixes left here** (MD-631; both are the panel's type and order, never a piece in `Media/Runtime/Page/Pieces`):
  - **md-06 (360) at Half:** the panel shows the caption with the ① point chip, as the print; today it shows the «In this picture» list at Half (U-MD8b todo). The list stays for Full. Its empty thumbnails are U-MD4b's (tile previews), not this round's.
  - **md-04 (audio):** the chapter title is larger than the print and the panel scrolls, cutting «Read by…» at its top (U-MD7c todo). The title takes the print's size (a token of `MediaPageTokens.uss`); the panel's first line stays in view at rest.
  - Sheets md-04 and md-06 before/after; only these two differences change.

## Decisions (verbatim; tick each in the plan: applied / later block / [!])
- [ ] MD-112, MD-141, MD-142, MD-143, MD-156, MD-319, MD-326: verbatim in `U-MD12.md` «Decisions»; tick each there.
- [ ] MD-145 · Templates globais (revisão): (…) Best of = look do bloco Gallery (4.3) · rec. · MD9
- [ ] MD-205 · Link «↑ on the wall» = pílula no texto (…) · MD13: element built (MD-582); the pill in a text is U-MD11 → later.
- [ ] MD-211 (OT) · On tap = as abas do cartão: OT's; On tap Media → gallery = U-MD4b.
- [ ] MD-311 · Regra «reutilizar e fundir» (…) moldura = `TsMediaFrame` (o `MediaFrame` do cartão passa a cliente, DC-224, U-MD6) (…) · U-MD1/U-MD3/U-MD6/U-MD7
- [ ] MD-346 · Pré-visualização a mexer nas listas (…) `preview {image, from, to}` · dev 12 dez · U-MD1 (dados) + U-MD5
- [ ] MD-352 · `preview {image, from, to}`: vídeo, áudio e animação em segundos; 3D e 360 em graus de yaw do varrimento; 0/0 = o da framework (…)
- [ ] MD-353 · (…) `focus` [x, y] 0-1 (o ponto que todo o recorte guarda: mosaicos, capas) (…)
- [ ] MD-503 · Visita guiada pára num item (MD-259): abre a página do item no sítio da tabela de entrada (MD-326) (…) → U-MD15.
- [ ] MD-518 · Nomes longos: no caminho cortam no fim com «…» (…); sem campo novo «nome curto» · rec. · MD19 → kept for the path; `short_name` lives outside it (MD-605).
- [ ] MD-537 · Mostrar um azulejo da galeria (MD-510) = cantos dourados (`TsShowFrame`) (…) → the Best of tile shown by the guide gets the gold corners.
- [ ] MD-571 · (…) o bloco galeria do cartão mantém o `PictureViewer` até ao U-MD12 (entradas) · U-MD6b
- [ ] MD-579 · Blocos About no painel do item (…) o About fica para o U-MD12 (diferença nomeada) · U-MD6b
- [ ] MD-588 · As animações desenham-se por uma costura (`AnimationOverlay.Painter`); sem pintor o quadro fica parado (…) · U-MD7b/U-MD9b
- [ ] MD-591 · (…) as linhas 4.6 do cartão ficam até ao U-MD12 · U-MD7b/U-MD12
- [ ] MD-597, MD-601, MD-602, MD-603, MD-604, MD-605 (MD-L3; media.md).
- [ ] Arq 14 dez (media.md line 35) · MD-Q q01..q12 adopted provisionally: here MD-602, MD-605, MD-597 (and U-FX2 «strips to the edges»: the Best of is not a strip; its tiles sit on the text column, DC-327).
- [ ] MD-631 · U-MD12 refreshed (MD-L4): runs after U-FX6; part 2 takes md-06 at Half (caption + ① chip) and the md-04 panel type (left by U-MD8b, U-MD7c) · líder Média (MD-L4) · U-MD12
- [ ] MD-617/620 (U-MD8b, read only here): the 360 page as built; nothing in `Pieces` changes.
- [ ] NB-69, NB-71, NB-73, NB-85: ‹ / ✕ / Visit belong to the router.

### How the lines land here
- **Applied (part 1):**
  - MD-141/156 (Best of look, motion, poster, «Explore all N ›»), MD-142, MD-145, MD-319, MD-346/352/353.
  - MD-326's «lands / list» columns (`MediaEntryRule`); MD-112/143 live parts (block → item; guide `show` → item + frame).
  - MD-537 (gold corners on a shown tile), MD-571 (the Best of leaves `PictureViewer`; «Explore all» keeps it, MD-597), MD-601..605.
- **Applied (part 2):** MD-311 (frame), MD-579 (About), MD-591 (4.6 rows), MD-631 (md-06 Half caption + ① chip; md-04 panel type).
- **N/A, superseded:** MD-326 «‹/✕ targets» (→ NB-69/71/85, MD-601); MD-112 «passos da Sub-row» (→ MD-129); MD-141 «See all N» words (→ MD-156 «Explore all N ›»).
- **Later:**
  - U-MD4b: gallery landings (`CardBar`, `SeeAll` swap, `GalleryTile`, filtered → All step).
  - OT: `OnTap`.
  - U-MD10/U-MD13: `WallPin`.
  - U-MD15: `TourStop` (MD-503).
  - U-MD11: the picture-link pill in a text.
- **Options kept as records:** MD-156 B «Hero reel», C «Peek carousel». Not built (no canonical print); only Best of is built.

## What exists
| Piece | State |
|---|---|
| `MediaHighlightsRule.Pick/Blocks` (MD-142/319) + tests | existe: Media/Runtime/Rules (U-MD1b) |
| `PlaceMediaSet.blocks` + 3.3.4 «Media blocks on the card» row | existe: Media/Runtime/Data/MediaSets.cs; Media/Editor/MediaRecordRows.cs `places.a-poi.media.media-blocks` |
| `MediaPreviewRule.Range` | existe: Media/Runtime/Rules |
| `MediaService.Open/Follow`, `MediaOrigin {Path, Element, Point}` | existe: Media/Runtime/Service (no Kind yet) |
| `MediaShowTargets` (m:, d:, p:; Reach None) | existe: Media/Runtime/Show (U-MD16a) |
| Item page mount on Open | existe: AppShell/Runtime/AppMediaHost.cs `MediaPageMount` (U-MD6b) |
| `GalleryBlockView` (4 looks, `PictureViewer`) | existe: Card/Runtime/Blocks/Media/GalleryBlockView.cs |
| `BlockStackBuilder` (the card's stack) | existe: Card/Runtime/Blocks/BlockStackBuilder.cs |
| `TsDemoHand` + `DemoHandRule`, `TsShowFrame`, `GuideShowDirector` | existe: Services/Runtime/Ui/Show, Guide/Runtime/Show |
| Preview owner (`CardPreviewService`, `PanoramaViewRule`, `TurntableRule`, …) | existe after U-MD8b-1: Media/Runtime/Preview, Media/Runtime/Rules/Preview (read only here) |
| Playback (`CardVideoService`, `MediaPlayback`) | existe: Media/Runtime/Playback (U-MD7a) |
| `MediaFrame` (card), `TsMediaFrame` (App tab) | existe: Card/Runtime/Elements/MediaFrame.cs; Services/Runtime/Ui/Components/Media/TsMediaFrame.cs |
| `TsSegmentBar` + `SegmentBarRule` | existe: Services/Runtime/Ui/Components/Media; Media/Runtime/Rules (U-MD7a/b) |
| `MediaItemPanel` (no About drawer wired; 360 «In this picture» list at Half; the audio chapter title) | existe: Media/Runtime/Page/MediaItemPanel.cs, TimeRows.cs, MediaPageTokens.uss |
| `CardGalleryTests` reds (stale/flaky) | owner: U-FX6 (`plans/U-FX/U-FX6_reds.md`), before this round |
| `md_soon_see_all` («See all {0}») | existe: Media/Runtime/Words/Media.words.json |
| `MediaEntryRule`, `MediaOrigin.Kind`, `best_of` look, `short_name` | nada encontrado: `class MediaEntryRule\|OriginKind\|best_of\|BestOfLook\|short_name` under `Framework/**` (only `MediaHighlightsRule.BestOf` const) |

## Files
- **Part 1:**
  - create: `Media/Runtime/Rules/MediaEntryRule.cs`; tests `MediaEntryRuleTests`, `MediaEntriesSceneTests` (AppShell PlayMode, beside `MediaItemPageSceneTests`).
  - change:
    - `Media/Runtime/Service/MediaSet.cs` (`MediaOrigin.Kind`);
    - `Media/Runtime/Show/MediaShowTargets.cs` (Reach for `m:`);
    - `Card/Runtime/Blocks/Media/GalleryBlockView.cs` (look `best_of`, wow, strip; card styles in its USS);
    - `Card/Runtime/Blocks/BlockStackBuilder.cs` (the auto block);
    - `Card/Runtime/Blocks/Media/BuiltInBlocks.Media.cs` (the look option);
    - the place data (`POIData.short_name`) and 3.3.1 row; Terms words; `Media.words.json` (`md_soon_see_short`);
    - 1.2.12 › Gallery › autoplay / hand demo rows if absent (check `MediaKitData` first);
    - EditorIndex lines below.
- **Part 2:** change `Card/Runtime/Elements/MediaFrame.cs`; the card video view that draws the chapter bar (find it: `ChapterRule` callers in Card); the 4.6 rows (moved); `AppShell/Runtime/AppMediaHost.cs` (About drawer); `Media/Runtime/Page/MediaItemPanel.cs`, `TimeRows.cs`, `MediaPageTokens.uss` (MD-631 fixes).

## Index change (applied by the Architect at the go)
- `library.media-looks.the-presentation.gallery-best-of` (Best of: Autoplay On · Hand demo On; help names MD-156).
- `places.a-poi.its-name.short-name` (Short name, optional, per language; help: «Used in a sentence, never in the path»).
- 4.6 `card.card-controls.*captions*` and `*speeds*` → `moved` to `app.design-system.media-kit.item-page.captions` and `.speeds` (part 2).
- Counts + `EDITOR_INDEX.md` (render_index.py).

## Steps
- **Part 1:**
  1. `MediaEntryRule` + tests (every MD-326 row; ‹/✕ absent).
  2. `MediaOrigin.Kind`; `MediaShowTargets` Reach + tests.
  3. Best of look (still first), then motion, the wow block and the poor strip.
  4. Wiring: tiles → Open; «Explore all» (MD-597); guide `show m:`.
  5. `short_name` data + row + words.
  6. Sheet md-25 + diff list; walk; tests.
- **Part 2:**
  1. `MediaFrame` → `TsMediaFrame` behind card before/after prints.
  2. Video bar → `TsSegmentBar` behind card video prints.
  3. 4.6 rows → 1.2.12 readers.
  4. About drawer.
  5. md-06 Half caption + ① chip; md-04 chapter title and panel top (sheets before/after).
  6. Walk; tests.

## Visual walk (phone portrait, Premium light first, then the four looks; **dark skin** for Editor rows)
- **Part 1:**
  1. md-25 sheet: overline, sentence, 1 big + 2 (and the 4-highlight case), chips, «Explore all 12 ›». [sheet + diff list]
  2. The big tile loops muted; the hand turns the 3D 3 s then rests; the 360 pans; RM = poster; scrolled off = paused. [strip ×3]
  3. Highlights order (animation · 3D · then & now · 360 · video · ☆ photos). [print]
  4. Wow block only when `Blocks` says; poor place = strip. [prints ×2, «no print» marked]
  5. A tile by a real tap → the item page; ‹ returns to the card at the same scroll; ✕ empties the path to the base (router). [yes/no ×3]
  6. «Explore all 12 ›» → today's lightbox (MD-597). [print]
  7. Guide `show m:<id>` on a Best of record: the hand taps Media, then the tile; the item opens; `d:` framed with gold corners. [strip]
  8. Coming soon with and without `short_name`. [prints ×2]
- **Part 2:**
  1. Card media blocks before/after (picture, video, zoom, before/after) at Half and Full: identical. [diff per print]
  2. Card video chapter bar before/after. [diff]
  3. Item panel with an About block. [print]
  4. 1.2.12 Captions / Speeds rows change the card video. [yes/no]
  5. md-06 at Half: caption + ① chip, no list; at Full the list. [sheet md-06 + diff list]
  6. md-04: chapter title at the print's size; «Read by…» in view at rest. [sheet md-04 + diff list]

## Tests (feature tier)
- **Part 1:**
  - EditMode, new: `MediaEntryRuleTests`. Changed: `MediaShowTargetsTests` (Reach).
  - EditMode, kept: `MediaHighlightsRuleTests`, `ShowTargetRegistryTests`, `GuideShowRuleTests`, `DemoHandRuleTests`, `CardNavModelTests`, `BlockStackBuilderTests`, `RulePurityTests`, `AssemblyLevelTests`, `CompositionRootGuardTests`, `EditorRowBindingTests`, `LiteralGuardSpecTests`.
  - PlayMode, new: `MediaEntriesSceneTests` (real taps: tile → item, ‹, ✕, «Explore all», guide show).
  - PlayMode, kept: `CardGalleryTests`, `GuideShowSceneTests`, `PoiCardSceneTests`, `MediaItemPageSceneTests`.
  - **Planted break, seen red once:** `MediaEntryRule` lands a `CardBlock` tile on the gallery → `MediaEntryRuleTests` red.
  - Filters:
    - EditMode: `test_names: ["TileStories.Editor.Tests.MediaEntryRuleTests","TileStories.Editor.Tests.MediaShowTargetsTests","TileStories.Editor.Tests.MediaHighlightsRuleTests","TileStories.Editor.Tests.ShowTargetRegistryTests","TileStories.Editor.Tests.GuideShowRuleTests","TileStories.Editor.Tests.DemoHandRuleTests","TileStories.Editor.Tests.CardNavModelTests","TileStories.Editor.Tests.BlockStackBuilderTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.CompositionRootGuardTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.LiteralGuardSpecTests"]`
    - PlayMode: `test_names: ["TileStories.Tests.MediaEntriesSceneTests","TileStories.Tests.CardGalleryTests","TileStories.Tests.GuideShowSceneTests","TileStories.Tests.PoiCardSceneTests","TileStories.Tests.MediaItemPageSceneTests"]`
- **Part 2:**
  - EditMode, kept: `SegmentBarRuleTests`, `ItemFrameRuleTests`, `MediaKitRowsTests`, `EditorRowBindingTests`, `LiveSyncFieldMatrixTests`.
  - PlayMode, kept: `CardGalleryTests`, `PoiCardSceneTests`, `MediaItemPageSceneTests`, plus the card video fixture that draws the chapter bar (name it from the search; it is in the filter).
  - **Planted break, seen red once:** the card frame reads its own aspect again (not `ItemFrameRule`) → the frame test red.
- Check each name's namespace in its file before a run (some EditMode fixtures sit in `TileStories.Tests`, e.g. `SectionSheetRuleTests`, `GlassRoleGuardTests`).

## Out of scope
- U-MD4b (the gallery page, its landings, the filtered → All step).
- OT's tabs.
- U-MD10/11/13 (world, picture link in text, wall pins).
- U-MD15 (tour stops, the bar of 6).
- The other gallery looks off the lightbox (developer's call).
- Hero reel and Peek carousel.

## Stop condition
- **Part 1:** stop and report when the md-25 sheet is judged, the walk is all yes or named, and the filters are green.
- **Part 2:** stop and report when the card prints are identical (or each difference decided), the md-04/md-06 sheets show only the two MD-631 changes, the walk is yes, and the filters are green.
- Started before U-FX6 is committed = wrong order: stop.
- Any card print changes without a decision → stop, report both prints.
- A preview file must change → stop (U-MD8b's files).

## Report
`round-close`, plus:
- the ID checklist;
- the md-25 sheet path and its diff list;
- the entries table as tested (origin → lands, list; ‹/✕ = router);
- before/after card prints (part 2);
- planted-break evidence; XML paths; learning notes.

## Open questions
Answered 14 Dec (MD-Q, «Arq 14 dez», provisional until the developer's 10:00 review):
1. The auto Best of block sits first in the place's Media section (MD-604; not in MD-Q, stays rec.).
2. 4 highlights: the second small slot splits in two (MD-602, adopted). Print both cases for the review.
3. «Explore all N ›» keeps the lightbox until U-MD4b (MD-597, adopted); the report names the difference (N counts all media, the lightbox shows pictures).
4. `short_name` optional, per language, never in the path (MD-605, adopted).
- New (recommendation taken; go on): the md-06 Half caption keeps the ① chip of the first point only (as the print); with no point, the caption alone.

## Part 3 · U-MD12c (written 14 Dec by the Média lead after the part 2 report; binding over parts 1-2 where they differ)
Brief for one worker round (**Opus**): §9 «U-MD12c» in `__AI_worker.md`. What U-MD12 left: the prints and sheets of parts 1 and 2, all the Best of motion, the per-block captions and speeds as a three-way choice. Not this round's: the frame merge (`MediaFrame` → `TsMediaFrame`) goes with U-MD6/AT-56 in a round with before/after prints, and the card video bar → `TsSegmentBar` goes to the card's look round (MD-673).

**State at the start (read from git, 6b9205e):**
- Built:
  - `MediaTileView` (Media/Runtime/Page): picture by `focus`, kind chip, «Playing» tag; no motion yet.
  - The Best of look in `GalleryMediaLook`; «Explore all» → `OpenMedia("", …)` = the gallery level (SeeAll, MD-597 as answered 14 Dec; the lightbox call is gone).
  - About blocks in the item panel (`PoiCardHost.DrawBlocks` → `MediaItemPanel.About`, MD-579); md-06 at rest = caption + point 1's chip; md-04 = heading 20, credit at the foot while the transcript shows (MD-631); the Short name row (`places.a-poi.identity.short-name`, MD-672).
- **Check first:** until U-MD4b mounts `MediaGalleryPage`, a gallery level has no page (`MediaPageMount` shuts on a gallery level). Print what a tap on «Explore all 12 ›» shows today. If it shows nothing, or a blank layer, say so first in the report (a visible dead tap on the card); do not build a stand-in page (U-MD4b's).

Read: this file's parts 1-2; `U-MD12.md`; `U-MD4b_go.md` (it extends `MediaTileView` next: keep the tile's API open for grid sizes); `proj_guides/domains/media/arquivo/decisions.md` lines MD-141, 142, 156, 319, 346, 352, 353, 452, 489, 579, 588, 591, 597, 602, 605, 631, 659, 660, 669, 670, 671, 672, 673; `detail-card.md` DC-305 (overline), DC-327 (media on the text column).

Skills at STEP 1: `visual-check` (§1 sheet + diff list), `editor-rows`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py Media --focus Runtime/Page Runtime/Rules Runtime/Data Runtime/Preview Editor` · `python tools/ctx.py Card --focus Runtime/Blocks/Media Runtime/Blocks/Guides Runtime/Data` · `python tools/ctx.py Services --focus Runtime/Ui/Components/Show Runtime/Ui/Components/Media`.

### Look reference per screen (`tools/sheet.py`; the mockup is the skin, never the Lab)
Every sheet at ×2 (390 pt on 780 px). Diff list per element: same / not yet → block / wrong → fixed / decided → the line.
1. **md-25 Best of** (`proj_guides/domains/media/screens/md-25-entries.jpg`, left panel; `--only md-25`); looks `ly_best_pd`, `ly_best_yl`, `ly_best_yd`; tablet `ly_best_tp_pl` (all `proj_guides/_4.2_TileStories_Lab/design_review/md2_media/`). Where it sits: in About after Quick Facts (MD-669), as in `ly_best_pl.jpg`: «ITS LIFE» line, then «— MEDIA · 12», the sentence in the title face (3 lines at 390 pt), the big tile at the left (about 55 % of the column) with «Playing» at its top left and «Comes alive · 3» at its foot; at the right 3D (chip «3D» at its foot) over 360° (chip «360°»); the row link «Explore all 12 ›» on a pale accent plate across the column; then «DID YOU KNOW?». The 4-highlight case (MD-602): no print; print it and mark «no print: MD-602».
2. **Wow block** `ly_best_c2_pl.jpg` (+ `_pd`, `_yl`, `_yd`): under «Explore all», overline «— COMES ALIVE · 3», one wide tile (column width, ~150 pt high) with the label «Lights on at dusk · and 2 more» (white plate, bottom left) and an accent disc with the Animate icon at the bottom right. Part 1 said «no print» for it: this is its print.
3. **Best of motion** `m10_b_motion.jpg` (three frames, the sheet compares each to a Unity frame at the same second): 0.0 s, 1.5 s, 3.0 s, described under «Motion» below.
4. **md-04 audio** (`…/screens/md-04-item-audio.jpg`, `--only md-04`; looks `ly_is_audio_pd/yl/yd`): head «The palace by the river» + path; rings + bars over the cover with the progress line; row 1x · −10 · ❚❚ · +10 · «✓ Words» (Checked); Compose · On the wall (CTA) · Full; the panel: «Audio · 1580s · 3:11», «TRANSCRIPT · CHAPTER 2», the chapter title «The Torreão rises», the transcript with the lit line, the «MAKE IT YOURS» invite card, «ⓘ Read by Ana Lima · TileStories · How we know ›» at the foot; the item bar «7 of 12».
5. **md-06 360** (`…/screens/md-06-item-360.jpg`, `--only md-06`; looks `ly_is_pano_pd/yl/yd`): head **«The tiled room»** + path (check the title is there: today's report says it may be missing); the window with point ① and the «Chapel ›» link pill; «Turn with the phone» (Checked); On the wall (CTA) · Step in; the panel: «360° · c. 1700», «UPPER FLOOR · 1 OF 5», the heading «The tiled room», ① + the caption «Where the king received ambassadors. Turn the phone to look around.», «ⓘ Reconstruction · TileStories, 2026 · How we know ›»; the item bar «4 of 12» with the 360 thumbnail chosen.
6. **About blocks in the item panel** (MD-579): no canonical print shows an author's About block inside the item panel. The two nearest are md-04's «MAKE IT YOURS» card (an invite About block, MD-118) and md-15 (`…/screens/md-15-about.jpg`: the About skeleton, «the item panel is almost an About block»). Print the panel with one text block and one picture block from `record.about[]`, compare their type and spacing with md-15 and md-04, and mark «no print: MD-579».
7. **Coming soon** (`…/screens/md-17-not-found.jpg`, `--only md-17`): with `short_name` = the print: «✦ COMING SOON» pill, «The palace in 3D is still on its way», the sentence, «See the palace's 11» (main, grid glyph) · «‹ Back» (tonal), «ⓘ The link came from The royal procession · 2». Without `short_name`: the same with «See all 11» (MD-605); no print, mark «no print: MD-605».
8. **Short name Editor row** (`places.a-poi.identity.short-name`, MD-672): dark skin, default width and 620 pt, empty and filled (EN · PT).

### Motion (MD-141/156, MD-346/352/452, MD-588, MD-659/660/670; numbers from the lines and `m10_b_motion`)
- **The big tile:** plays the record's preview range muted, in a loop: `MediaPreviewRule.Range(r)` (0/0 = 0-3 s; MD-452). MD-660 (accepted) keeps the authored range and sets the gallery's 3-6 s preview as the cover block's default, so this round plays the authored range, else 0-3 s.
  - A video plays through `Media/Runtime/Playback`.
  - An animation draws through `AnimationOverlay.Painter`. With no painter the frame stays still, and then there is no «Playing» tag (MD-588: the tag only while something moves). The lights in `m10_b_motion` («lights start · more lights · all lit») are the animation's own frames; their painter is U-MD9b's: «not yet → U-MD9b».
  - «Playing» tag visible only while it moves.
- **3D and 360 tiles: the ring demo** (MD-156 «a TsDemoHand roda o 3D e faz pan ao 360 (3 s, depois descansa)»; the Architect's answer: the ring drags, no finger). Per `m10_b_motion`:
  - 3D: the ring (a white glass circle with a dark rim, ~40 pt: measure it on the print) starts at the left edge of the model at 0.0 s, sits on its middle at 1.5 s and on its right side at 3.0 s. The model turns with it through the real drag maths (`TurntableRule`, read through the preview owner, never a second turn rule). A dashed arc over the model shows the turn while it runs.
  - 360: the ring goes the other way, from the right (0.0 s) to the middle (1.5 s) to the left (3.0 s), and the panorama pans with it (`PanoramaViewRule`).
  - The ease = `DemoHandRule.InOutCubic` over 3 s. Then the ring fades (`LiftOpacity`, the built curve) and the tile rests on the frame where it stopped (no snap back, no repeat).
  - One pure function for the ring's path: `DemoHandRule.Drag(from, to, u)` → (position, opacity), beside `Glide`/`Lift`; EditMode tests in `DemoHandRuleTests`.
  - It runs once per card opening, when the tile is first fully in view. The two tiles run at the same time, as in the print.
- **The «0.0 s / 1.5 s / 3.0 s» pill** at the top right of the 3D tile in `m10_b_motion`, `ly_best_pl` and md-25 reads as the demo's clock in the Lab captures. Rec.: not built; the diff list says «decided: capture clock» (question 1 below).
- **Reduce Motion, or 1.2.12 autoplay Off** = the still cover:
  - `preview.image`, else the poster, else the first frame; no ring; no «Playing» tag.
  - The default cover of a video or animation at 0:05 (MD-659/670) needs `preview.cover_at`, which is the cover block's field. Until then, the report names it «cover: waits the cover block».
- **Off screen** (the card's scroll moves the tile out of view) = paused, both the loop and the ring. Back in view = the loop goes on; a ring demo cut short finishes and rests.
- **WCAG 2.2.2** (anything moving for over 5 s can be paused): the loop stops through Reduce Motion and the autoplay row. Name in the report whether the 1.2.12 row exists; if it does not, add it (`library.media-looks.the-presentation.gallery-best-of` Autoplay On · Hand demo On, part 1's index line).
- **Wow block:** the same loop on its wide tile. Its disc = the Animate icon (`TsAnimatedIcon` key; it rests on the still glyph under Reduce Motion).

### Captions and speeds per block: three-way choice (the Architect's provisional answer, cited by MD-673 as «MD-669»; see question 2)
- Fields today (read from code):
  - video block `captions_on` and audio-guide block `captions_on`: `BlockFieldType.Toggle` «Captions On By Default» (`BuiltInBlocks.Media.cs:57`, `BuiltInBlocks.Guides.cs:17`); missing = off;
  - audio-guide `speeds`: Choice over `AudioSpeedRule.Presets`; empty = Narration.
  - The kit: `MediaKitSettings.item.captions` (default On, MD-10) and `.speeds` (default `narration`), 1.2.12 rows `item-captions`, `item-speeds` (MD-591).
- **New:**
  - Each block's «Captions on at start» and «Speeds» = «As the media kit» (default) · On · Off. Speeds: «As the media kit» · Narration · Wide · Off.
  - A new Choice field `captions` (kit · on · off) beside the old toggle. Never retype `captions_on` from bool to string: a JSON reader of the old type breaks.
  - The resolver is one pure function in Media: `MediaKitRule.Captions(blockValue, kit)` / `.Speeds(blockValue, kit)`, read by the card's video and audio-guide views through `MediaService.Settings` (part 2's line: one value, two readers).
- **Migration, no card print changes:**
  - In today's data no block sets `captions_on`, so every block is off. The kit says On. A block that moved to «As the media kit» would switch its captions on, and the print would change.
  - So the round writes `captions: "off"` on every video and audio-guide block that has a captions file (`key: "captions"`) and no `captions_on: true`. A `captions_on: true` becomes `captions: "on"`. The old key is then removed. One Undo-able Editor pass or one script, logged per file.
  - Files found today: `Apps/LivingRoom/Data/places/lamp.json`, `lamp_military.json`, `lamp_residential.json`, `painting.json` (and `lamp_economic.json`, `castelo_de_sao_jorge.json` if they carry a captions file: check).
  - **`Apps/Panorama` has untracked files today:** touch `castelo_de_sao_jorge.json` only if `git status Apps/Panorama/Data` is clean; otherwise stop on that file and report it.
  - Speeds: today's empty = Narration = the kit's default, so empty stays empty («As the media kit») and gives the same speeds. `lamp_economic.json`'s `"wide"` stays `wide`.
- Rows: the block field rows show the three-way choice with «As the media kit (On)» naming the inherited value (`editor-rows`: inherit shown). Index: the block fields' lines (find them; none for captions today, so add them under the block's 4.x node) plus counts and `EDITOR_INDEX.md`.

### Steps
1. Print what «Explore all» shows today (before anything).
2. Captions/speeds resolver + migration + rows → card video prints before/after identical.
3. Motion: `DemoHandRule.Drag` + tests; the big tile loop; the ring on 3D/360; Reduce Motion; off screen.
4. Prints and sheets 1-8 above, then the walk, then the tests.

### Visual walk (phone portrait, Premium light first, then the four looks; dark skin for Editor rows)
1. md-25 sheet + diff list (in About after Quick Facts); the 4-highlight print. [sheet]
2. Wow block vs `ly_best_c2_pl`. [sheet]
3. Motion at 0.0 / 1.5 / 3.0 s vs `m10_b_motion`; at 4 s the ring has gone and the tile rests. [3 sheets + 1 print]
4. Reduce Motion: still covers, no ring, no tag. [print, «no print» marked]
5. Scroll the card so the tiles leave the view: paused (log); back: the loop goes on. [log]
6. md-04 and md-06 sheets + diff lists (the md-06 title). [sheets]
7. About blocks in the panel. [print, «no print: MD-579»]
8. Coming soon with and without `short_name`. [sheet + print]
9. Short name row, captions/speeds rows (dark skin, default + 620 pt). [prints]
10. Card video before/after the migration: identical. [diff]
11. «Explore all» today (step 1). [print + yes/no]

### Tests (feature tier)
- EditMode:
  - changed: `DemoHandRuleTests` (Drag: path, ease, fade), `MediaKitRuleTests` (Captions/Speeds: kit · on · off, empty = kit);
  - new: `CaptionsMigrationTests` (true → on; a block with a captions file and no toggle → off; speeds empty stays empty);
  - kept: `MediaHighlightsRuleTests`, `MediaPreviewRuleTests`, `MediaKitRowsTests`, `EditorRowBindingTests`, `LiveSyncFieldMatrixTests`, `RulePurityTests`, `LiteralGuardSpecTests`.
- PlayMode:
  - new or in `MediaEntriesSceneTests`: Best of motion (in view → loop plays and «Playing» shows; the ring reaches its end and rests by 3.2 s; scrolled off → paused; Reduce Motion → still, no ring);
  - kept: `MediaEntriesSceneTests`, `MediaItemPageSceneTests`, `MediaItemPreviewSceneTests`, `MediaItemTimeSceneTests`, `CardGalleryTests`, `PoiCardSceneTests`, and the card video fixture (find the one that reads `captions_on`).
- **Planted break, seen red once:** the resolver ignores the block's «off» → `MediaKitRuleTests` red, and the card video print differs.
- After any USS edit: refresh scope «all» (§9).
- Check each name's namespace in its file before a run.

### Out of scope
- The gallery page (U-MD4b).
- The frame merge (U-MD6/AT-56, MD-673) and the card video bar (the card's look round).
- The cover block: `cover_at`, `path[]`, `start_at`.
- The animation painter (U-MD9b).

### Stop condition
- Stop and report when sheets 1-8 are judged, the walk is yes or named, the migration leaves every card print identical, and the filters are green.
- A card print changes after the migration → stop, report both prints.
- The ring needs a change in `Media/Runtime/Preview` or `Media/Runtime/Rules/Preview` → stop (U-MD8b's files; read only).

### Report
`round-close`, plus: every sheet's path + diff list; the motion frames; the migration log per file; the «Explore all» print of step 1; planted-break evidence; XML paths.

### Open questions (recommendation taken; go on)
1. The «0.0 s / 1.5 s / 3.0 s» pill on the 3D tile: the Lab's capture clock (rec.: not built) vs a countdown pill (`TsCountdownPill`) on the tile.
2. The three-way captions answer has no line of its own. MD-673 cites it as «MD-669», but MD-669 is «Best of in About». Rec.: the Architect gives it its own ID (next free MD-674) and corrects MD-673.
3. «Explore all» before U-MD4b: if step 1 shows a dead tap, rec.: keep it, name it in the report, and U-MD4b fixes it; vs bringing back the lightbox until U-MD4b. Your call: it is a visible regression on the card.
