# Detail card · merge audit (28 Dec)
Read-only audit of `TileStories/Assets/Framework/Card/` against the owners that already exist. No code changed.

**Target (developer, 28 Dec):** the card keeps only media **preview blocks**. A tap on a preview opens the Média page (gallery or item page) and that's all. Every old card media page and item or full view is deleted: full picture with zoom/pan, the video panel's full controls, the hotspot pins and loupes page, the full audio player, the 3D and 360 full views, then/now, and the card's gallery variants. The same rule covers every non-media duplicate found below.

**Why this is cheap:** every card media file is **already a Média record**. `CardMediaFilesRule` puts every `InMediaSet` block field into the place's implicit set (`MediaService.FilesOf`, `AppMediaHost.cs:21`). The record key is `RegionLookupRule.Key(file)` (`CarouselRule.KeyOf`). The route already exists and is already used by Best of (`GalleryMediaLook`): `BlockBindContext.OpenMedia(key, tile)` → `PoiCardHost.OpenMedia` (`PoiCardHost.cs:462`) → `MediaService.Open(set, key, origin)`. A key opens the item page; `""` opens the gallery. The preview piece also exists already: `MediaTileView` + `MediaTileMotion` (kit `TsMediaTile`: muted video loop, 3D/360 ring turn, kind chip and icon, Still under Reduce motion), laid out by `TsMediaGrid` and `MediaHighlightsRule`.

## 1. Card code that duplicates an owner

### 1a. Media blocks → one preview block each, opening Média

| Card block (files, lines) | Owner it duplicates | Becomes (preview) | Opens | Delete | Data that must move to the Média record (`places/<id>.json › media`) | Risk |
|---|---|---|---|---|---|---|
| `gallery` carousel / grid / filmstrip / stack (`GalleryBlockView.cs` 246; lightbox at :193-195) | Média gallery §1 + item page §6 | The block's Best of look only: `GalleryMediaLook` + `MediaHighlightsRule` (1 big + 2), already Média's §25 entry | tile → item page (`OpenMedia(key)`); elsewhere / «Explore all» → gallery (`OpenMedia("")`) | `GalleryBlockView` 4 variants (the class keeps only the media-look branch, or `GalleryMediaLook` becomes the block view), `GalleryCarousel/Grid/Filmstrip/Stack` consts, Media.uss `card-gallery*` | `pictures[].caption/credit` → record `caption/credit` (only where the record has none). A curated subset has no set subject (`MediaSet` knows only `poi:` and `wall`): use ☆ `highlight` instead (MD decided) | `CardGalleryTests.Media`, `CardGalleryChecks` pixel cases, `CardTrackGalleryTests`; Editor 3.3 gallery variant row goes dead |
| `zoom_image` (`ZoomImageBlockView.cs` 52 + `ZoomPanSurface.cs` 78) | item page picture (`PicturePiece`, `ZoomPanRule`, Full) | one `MediaTileView` (picture) + caption `TsText` | item page of that file | both files; `card-zoom*` in Media.uss | `caption` → record caption | `PoiCardTapZoomTests` (zoom part), DC-260 (the visitor's pinch on the guide's zoom: now the item page's) |
| `hotspot_image` (`HotspotImageBlockView.cs` 247, `HotspotPinRule.cs` 16) | item page points §13 (`TsPointLayer`, `TsPointList`, `PointOpenRule`/`PointTapRule`) | one `MediaTileView` with an «In this picture · N» count (`TsBadge`) | item page, points list | both files; `card-hotspot*` in Media.uss; slice D «pins → TsPointLayer» | `spots[] {x,y,title,text,opens_block}` → `regions[] {at,name,text,opens}`. **opens_block (a card block) has no item-page target today**: `opens` takes a link; add `b:<block>` as a link form, or drop | `PoiCardNavSceneTests.Hotspot`, Guide `d:` show targets (`CardShowTargets.DetailNode`) must resolve to the record's regions (`RegionLookupRule`, already partly) |
| `video` inline / chapters (`VideoBlockView.cs` 151, `VideoPanel.cs` 202) | item page video §7 (`VideoPiece`, `TsCommandRows`, `SegmentBarRule`, captions, `FloatingVideo`, Mini) | one `MediaTileView` (muted loop span `MediaPreviewRule`, length badge) | item page, playing | both files; `card-video*` in Media.uss; B3b1 work (TsTransport, scrubber) is lost | `chapters[] {t,label}` → `chapters[] {at,name}`; `captions` → record captions/transcript; `poster` → `preview.image`; `captions_start` → app setting `item.captions` (visitor key) | `PoiCardVideoSceneTests`, `CardVideoGalleryTests`; Editor «How a video plays when tapped» (`vtap` here/player) dies |
| `model_3d` (`ModelTurntableBlockView.cs` 55 + `PreviewBlockView.cs` 283) | item page 3D §9 (`ModelPiece`, `ModelTourRule`, the 3D on the wall) | one `MediaTileView` (3D ring turn) | item page | `ModelTurntableBlockView`, `PreviewBlockView` (if Panorama goes too) | `fit`, `auto_spin`, `title` → `model.*` / record name; `fallback` → `preview.image` | `ModelTurntableGalleryTests`, `PoiCardModel3DSceneTests`, `CardPreviewStageTests`; follow-up 4 (auto-spin gate) disappears |
| `panorama_360` (`PanoramaBlockView.cs` 111 + `PreviewBlockView`) | item page 360 §10 (`PanoramaPiece`, gyro, plan) | one `MediaTileView` (360 ring) | item page | `PanoramaBlockView`, `PreviewBlockView` | `start_heading` → `panorama` entry view; `fallback` → `preview.image` | `PanoramaGalleryTests`, `PoiCardPanoramaSceneTests`, `PanoramaBlockViewTests` |
| `before_after` (`BeforeAfterBlockView.cs` 68) | item page then/now §11 (`ThenNowPiece`, `ThenNowRule`: «one slider for page and card») | one `MediaTileView` (then/now kind) | item page | the file; `card-before-after*` | **two files → one record**: `after` record gets `then_now.now = before` (or the reverse, whichever matches `MediaThenNow`). Today the implicit set makes **two separate picture records** | the visitor loses the drag inside the card (question 1) |
| `audio_guide` (`AudioGuideBlockView.cs` 157) | item page audio §8 (`AudioPiece`, speeds, «Words», `TsReadAlong`) + Mini §22 (`MiniPlayerRule`, `TsMini`) | one row: kind icon, title, length, a play key that opens the page (`TsListRow`, or a `MediaTileView` in the audio-wave form) | audio item page, playing | speed chip, captions chip, caption line, scrubber (whole view → preview) | `captions` → `transcript_by_language`; `speeds` → `item.speeds`; `clip` stays `PerLanguage` (check the implicit record keeps per-language files) | dc-01 «Listen» (question 2); `CardAudioGalleryTests`, `PoiCardAudioSceneTests`, `CardAudioServiceTests` |
| Story elements: `PictureElement` 76, `PicturePairElement` 96, `CarouselElement` 85, `VideoElement` 164 | the same item page | **stay inline** (they are the story's illustration, the text's layout), but the tap is only `OpenMedia(key)`; the video element becomes a muted-loop poster (`MediaTileMotion`), never a player | item page | `PictureViewer.cs` 51; `VideoElement`'s «Play In Place» path; `CardVideoPlayer` use by the element | element caption/credit → record when missing | `CardStoryMediaGalleryTests`, `PoiCardPagesSceneTests`, Editor element «Tap» options |
| `animate` (`AnimateBlockView.cs` 17, draws nothing) | Média Animate page §18 | ok: already a stub | — | nothing now | — | — |
| `header` hero picture / loop clip / model (`HeaderBlockView.cs` 434) | — (the card's own hero, DC-325) | stays | (an optional tap → item page, not needed) | — | — | — |

**The card's full-view plumbing that only serves the deleted views:**

| File | Delete or keep |
|---|---|
| `Elements/PictureViewer.cs`, `Sheet/Screen/ZoomPanSurface.cs` | delete |
| `IBlockHost.OpenTakeover` (`IBlockView.cs:78`), `CardFullViewOpener.OpenTakeover` (:42-48), `PoiCardSheetView.OpenTakeover` (:603), `CardOnWallView` :115, `CardPath.ViewerKind/ViewerAddress` | delete once there are no callers (also `AppPathSceneTests` :294, :562 use it as a fixture: switch to `OpenFullView`) |
| `PreviewBlockView` takeover teaser (`TakeoverKeySuffix`, `FullClass`), `VideoBlockView` takeover (:136) | go with their views |
| `Video/Screen/CardVideoPlayer.cs` (the MonoBehaviour that ticks `CardVideoService`) | **keep, move to Média** (`MediaItemPage`, `FloatingVideo` and `VideoPreviewPool` use the same service). Rename the Card-named playback (`CardVideoService`, `CardAudioService`, `ICardVideo`, `ICardAudio`, `CardPreviewService`) → `Media*` in the same round |
| Media.uss (card): `card-gallery__full*`, takeover, video, zoom, hotspot, before/after structure | delete (not tokenised in D) |

### 1b. Non-media duplicates

| Card code (lines) | Owner | Keep | Delete / change | Risk |
|---|---|---|---|---|
| `TakeoverView.cs` 165 + `BlockFullView.cs` 106 + `CardFullViewOpener.cs` 104 (a block's own full page among its siblings: story, timeline…) | kit L5 `TsScrollPage` (scroll inside its host + `PathPage`) + `TsTopBar.Filters` | the function (an expanded card block, sibling chips, prev/next foot `TsPageLink`) is the card's | compose `TsScrollPage` instead of `PageView` + own `TsScroll` + own `SwipeGrab`; chips → `View.Bar.Filters` (todo 24 Dec); media pages leave it (1a) | `PoiCardFullViewSiblingsSceneTests`, `BlockFullViewTests`, `CardFullViewOpenerTests`, `PageChromeSheetTests`, `AppPathSceneTests`, `OpenFromOriginSceneTests` |
| `CardOnWallView.cs:64` own sortingOrder loop | world container `WorldStackRule` / `WallPanelView.Stack` | the rest (it is already a `Place(id).Open(PanelAsk)` client) | delete the loop (todo, U-WC2-MARK) | `WorldStackGuardTests` |
| `CardMiniFace.cs` 228 + `CardAudioCoordinator.cs` 84 | Mini = kit `TsMini` + Média `MiniPlayerRule` / `MediaService.Held` (§22) | the place face (photo, name, tap opens the card, ✕) | the card-audio play / progress branch (`_play`, `_bar`, `AudioVisible`): the sound that is playing is always Média's Held now. «Keep Audio Playing» (`MiniPlayerRule.StopsWithCard`) → Média `item.leaving` | `OneAzuSceneTests`, `GuidePanelPlacesTests`, Mini scene tests; Editor 4.x Keep Audio Playing row |
| `CardShowMark.cs` 233 picture-detail zoom (`Mark.Picture`, `ZoomPanRule` glide) | Média §21 (decided 22 Dec): the Guide's link to a picture with a record opens the item page | the block bar / ring marks (Helpers) and the corners on a preview | the in-card detail zoom on a picture (it was dc-08/dc-09's lightbox era). Questions 3 | `ShowPathSceneTests`, `ChosenPlaceGuideSceneTests`, dc-08 / dc-09 prints |
| Card nav elements: `BarSheetNavView` 147, `DrawerTreeNavView` 174, `NextUpNavView` 126, `ProgressMapNavView` 159, `FamilyPagerNavView` 125, `IconTabsChipsNavView`, `KindChipsNavView`, `CardMenuOverlay` 132, `CardPagerView` 247 | Nav bar domain: `TsNavBar` (one part, both bars), path = `TsTopBar` + `PathLineView`, path list = `TsSheet` + `PathListView` | `NavBarView` (already `TsNavBar`), `NavController`, `CardLayoutView` | **no decided mockup except dc-15** (TsNavBar); DC-06 puts Next Up off by default. Porting 8 undecided elements in slice C is the same blind copy → question 4 before C | `PoiCardNavBarSceneTests`, `NavFacetRuleTests`, Editor 4.2 Sections rows |
| `CardPath.cs` 134 (the card's `PathPage`) | kit `PathPage` | keep: it is the card sheet's own page on the path, composed correctly | its viewer kind (1a) | — |
| `ArPlacementService`, `PlacedModelChipView`, `PlaceInArBlockView` | world container (`group.Lay`, U-MD-3D-WORLD) | keep: already thin clients | — | — |

## 2. The card's own: fine to keep porting onto kit parts
About: `header`, `status`, `quick_facts`, `rich_text`, `fun_fact`, `pull_quote`, `process_steps`, `swatches`, `actions` · Meta: `sources` · Community: `feedback` · Stories: `story` (composed elements: text, line, list, callout, spacer, page foot), `timeline` (story events, not Média's period timeline), `person`, `story_chapters`, `compare_points`, `dialogue` · Play: `knowledge_check`, `poll`, `collect` · Visit: `practical_info`, `wall_locator`, `today_map` (map + directions; stays side by side, B3b1), `related` · Ar: `show_on_wall`, `place_in_ar` · Nav: `nav_contents`.
Sheet and chrome: `PoiCardSheetView` (TsSheet), `CardFlowHeader` (TsTopBar), `SectionSheets` / `OpenSectionView` / `SectionOpenerView`, `RimLightView` (→ TsReadingLight), `CardChromeView`, `FloatingSlot`, `CardTimeChip` (reads Time's `TimeState`), `CardGuideButton`, `BlockStackView`, `CardTextView`.

## 3. Remaining U-CL-CARD-3 slices against this

| Item | Verdict |
|---|---|
| **E2b** List → TsList, Callout → TsNotice / TsPanel, ElementMotion → `UiMotion.Enter`, px → tokens, drop-cap box px | **valid as written** (story text only, as BOARD says). The element adapters from E1 for Picture / PicturePair / Carousel / Video: their **tap** changes in merge round M3, not in E2b |
| C · C27 NavBarView → TsNavBar, C14 / C17 / C18 CardChromeView, CardTimeChip → TsChip, FloatingSlot seen top | valid |
| C · BottomBar / BarSheet / DrawerTree / NextUp / ProgressMap / FamilyPager → kit | **wait for question 4**: port only the ones he keeps; drop the rest (code, Editor options, data values fall back to the bar) |
| C · CardMenuOverlay → TsVeil + TsSheet | valid only if drawer_tree or bar_sheet survive question 4; else drop with them |
| C · TakeoverView chips → `View.Bar.Filters` | **change**: merge round M4 (Takeover on `TsScrollPage`), chips included |
| D · C1 paper → TsSurface `sheet`, C12 RimLight → TsReadingLight, C28 SectionStyle / OpenSection, C17 CardTextView, CardTokens.uss deleted | valid |
| D · C30 px of Media.uss (takeover, video, zoom, hotspot pins, before/after, media-look heights) | **drop** for the deleted views (they are deleted, not tokenised); only the media-look heights stay |
| D · «Hotspot pins → TsPointLayer» (B3b2 leftover) | **drop**: the points live on the item page, which already uses `TsPointLayer` |
| Plan row 5 follow-up 4 (auto-spin gate in Header / model view) | Header's part valid; the model block's part drops with the block |
| Plan row 5 follow-up 5 (AudioScrubber → TsProgress) | already done in B3b1; the audio block becomes a preview, so its test changes in M2 |
| B3b1 / B3b2 work already done on Video, VideoPanel, ZoomImage, Hotspot loupe, Gallery variants | it is thrown away by M1–M2. `TsMediaFrame.Crop` **stays** (Wall On tap uses it) |

## 4. Merge rounds (in order)
Each round: prints before / after on **the same state** (LivingRoom, the lamp / Ribeira Palace card, same stop), 4 looks, beside dc-13 / dc-14 / md-25 and the item page prints md-06…13.

| # | Round | Size | Design / kit | Code | Editor | Data | Settings | Navigation | Prints that prove it |
|---|---|---|---|---|---|---|---|---|---|
| M0 | **U-CARD-MEDIA-DATA**: card media fields → records | M | — | `tools/card_media_migrate.py` (dry-run, then write): for each block file it finds or creates the record (`m_<place>_<n>`, `RegionLookupRule`) and moves caption, credit, spots → regions, chapters, captions → transcript, poster/fallback → `preview.image`, model fit / title, panorama start heading, before + after → one `then_now` record; the block keeps only `file` (+ title) | Média 5.1 rows show the moved values; nothing is deleted yet | `places/<id>.json › media` written; `CardConfigRoundTripTests`, `MediaRecordDataTests`, a new migration EditMode test, one per block kind | — | — | item page of each migrated record, 4 looks (shows caption, points, chapters) |
| M1 | **U-CARD-MEDIA-PREVIEW**: picture-like blocks | M | `MediaTileView` (+ `TsMediaGrid` / `TsBadge`); no new kit part | `gallery` → media look only; `zoom_image`, `hotspot_image`, `before_after`, `model_3d`, `panorama_360`, `video` → one `MediaPreviewBlockView` (one tile + caption, kind from the record) on `OpenMedia(key)`; delete 1a's files and the Media.uss parts | 3.3 block rows: drop variant / display / `vtap` rows with no function left; 4.3 rows that pointed at deleted views → gone; `EditorIndex` regenerated; `DetailCardEditorTabTests` | blocks read the record; old fields ignored on load (M0 moved them) | captions / speeds: the item page's `visitor.view.*` (none in the card) | tap → item page on the path (`Home › place › Media › item`); ‹ goes back to the card at the same stop and scroll (`CardPath`) | card body with each preview | the item page opened from it | ‹ back on the card, same scroll; 4 looks |
| M2 | **U-CARD-AUDIO-MINI**: audio guide + Mini | M | `TsListRow` / `TsMediaTile`; `TsMini` | `audio_guide` → preview row opening the audio page playing; `CardMiniFace` loses the card-audio branch (Média's Held only); `CardAudioCoordinator` → Média `item.leaving`; rename `Card*` playback → `Media*`, `CardVideoPlayer` → Média | Keep Audio Playing row → 1.2.9 › Leaving | `transcript_by_language`, `item.speeds` | speed, Words: visitor keys (Settings M1) | the Mini's tap returns to the item page at the same time point (`ReturnToHeld`) | dc-01 half card | dc-06 Mini | md-24 Mini, 4 looks |
| M3 | **U-CARD-ELEMENT-TAPS**: story media elements | S | none | Picture / PicturePair / Carousel / Video elements: tap = `OpenMedia(key)`; the video element = muted loop poster; `PictureViewer`, `OpenTakeover` and the viewer path kind deleted | element «Tap» options cut down to «Opens the item» / «None» | — | — | story → item → ‹ → the same story page | dc-14 Stories, then the item page, then back |
| M4 | **U-CARD-FULLVIEW-PAGE**: the block full view on the kit skeleton | M | `TsScrollPage` + `TsTopBar.Filters` + `TsPageLink` | `TakeoverView` / `BlockFullView` / `CardFullViewOpener` compose `TsScrollPage`; own swipe and scroll go; `CardOnWallView` sortingOrder loop goes; `CardShowMark` picture zoom → Média §21 route | 4.x Page chrome row unchanged | — | — | `PathPage` from the skeleton (kit_lint §10); sibling chips, ‹, «as you left it» | a story block in full view, chips, foot; 4 looks |
| M5 | **U-CL-CARD-3 C′ and D′** (rewritten as in §3) | L (existing) | as plan | as plan, without the deleted views | — | — | — | — | `card_blocks.jpg` final |

M0 first: if the blocks became previews before the data moved, the item page would open a record without its caption, points or chapters. M1 and M2 can run in parallel after M0 (different files). M4 after M3 (it removes `OpenTakeover`).

**Questions for the developer (recommendation in bold; taken if he says nothing):**
1. Then/now in the card: **a preview tile that opens the item page** (the decision), or keep the inline drag slider as the preview (`ThenNowPiece` would then be shared)?
2. dc-01 «Listen»: **the tap opens the audio item page, already playing, and leaving it puts the sound in the Mini**; or a play key that plays in place with the Mini?
3. dc-08 / dc-09 (the Guide shows a detail): **corners on the card preview, then the item page zoomed on the point** (Média §21), not a zoom inside the card.
4. Card nav elements other than the bar (dc-15): **keep only the bar and `nav_contents`; drop bar_sheet, drawer_tree, next_up, progress_map, family_pager, kind_chips and icon_tabs_chips** (no mockup; DC-06 already set Next Up off).

## 5. Stopping this class of mistake

**Rule line** for `__AI_worker.md` §3, after «Search by what the feature does»:
> **Owner first, never a port.** Before porting, restyling or building any view, name what it does (a picture full screen, a player, a gallery, a bar, a path, a sheet, anything on the wall) and find that function's owner: `python tools/owner_lint.py --who "<function>"`, `ctx.py --find`, then the domain docs. Another domain or a kit skeleton owns it → your view becomes a preview or a call to that owner (route, `Open…`), its data moves to the owner's data, and your copy is deleted in this round. Only a function with no owner is ported. The plan writes `owner: <path>` or `owner: none (<queries>)` for each view.

The same line goes at the top of the `page-build` skill checklist («0. Owner of each function on the page»), and in `domain-planning`.

**Automated check: `tools/owner_lint.py`** (cheap, in the style of kit_lint, run by `round_check`):
- `tools/owners.json`: one entry per owned function: `{function, owner (path), words (for --who), signatures (regexes), allowed (globs)}`. Seed entries:
  - picture full screen / zoom-pan → `Media/Runtime/Page/Pieces/PicturePiece.cs`; signatures `ZoomPanSurface|PictureViewer|OpenTakeover\(|Gesture\.Pinch\(` outside `Media/**` and `Services/Runtime/**`
  - video player and controls → `VideoPiece` / `TsItemPage`; `VideoPanel|\.Seek\(|SetSpeed\(|TsTransport\(` outside Media, kit
  - 3D / 360 viewer → `ModelPiece` / `PanoramaPiece`; `PreviewBlockView|ICardPreview\.(Render|Turn)|TurntableRule|PanoramaViewRule` outside Media
  - then/now slider → `ThenNowPiece`; `new TsCompare\(` outside Media, kit
  - points on a picture → `TsPointLayer`; `class \w*Hotspot\w*View`
  - gallery → `MediaGalleryPage`; `class \w*Gallery\w*View` outside Media
  - Mini / audio held → `MiniPlayerRule` / `TsMini`; `new TsMini\(` outside Media / AppShell
  - page skeleton → kit L5; `new PageView\(|new PathPage\(` outside `Services/Runtime/Ui/**` (allowed: `CardPath.cs` with a reason)
  - world draw order → `WorldStackRule`; `sortingOrder\s*=` outside `Wall/**`
  - nav bar / top bar → `TsNavBar` / `TsTopBar`; `class \w*(Bar|Tabs)NavView` outside Nav, kit
- Output like kit_lint: `owner_lint: <file>:<line> re-implements «<function>»; owner <path>`. `owner_lint.baseline` holds today's hits, each tagged with its merge round (M1…M4); a new hit or a file that is touched turns red (the same «a file you touch is cleaned whole» rule).
- `--who "<words>"` prints the owner of a function (the worker's search step), so the rule line has a tool.
- Cost: about 150 lines of Python and one JSON file, run in seconds. False positives are cleared with `allowed` plus a reason, never with an inline exemption.
- The owners list grows from each domain's `_<d>.md` «Código» line. The domain lead adds an entry when a domain closes (`domain-review`).
