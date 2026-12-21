# U-CL-PROP-MEDIA · plan (Base c5b36c3)
Today: `today_contact.jpg` (each §: mockup above, today's Unity print below, Premium dark) · `today_gallery_4looks.jpg` (§1 in the 4 looks).
Prints taken by the existing Explicit print walks (9/9 green, 103 s). `dotnet build TileStories.Media.csproj` 0 errors.

## What today shows (Premium dark)
- D1 top bar title on a light slab in dark: white words on near-white glass (§1, §4, §6...). Owner: `TsTopBar` glass pick, or the old walks set only `ThemeController` and not the profile (V8 sweep sets both). Checked first in G1 with the sweep's `Look()`; kit fix if it stays.
- D2 `TsSegmented` in dark: «Grid» word clipped low-left (§1, §2, §3). Kit.
- D3 kind row: «See through» label overlaps the row, an empty pill beside it (§6, §13, §15). Kit `TsCommandRows`/`TsSlider` + page room.
- D4 wall prints: the old dock walk zooms the flat AR wall onto the place's marker (giant crown, «Ribeira Pa…»): not a readable wall. 10 of 26 § have no print at all (§14, 16-21, 24, 26).
- D5 dark = solid black planes; little glass over the wall in the panels (§4, §5 read OK; §6-§13 panel over wall OK).
- D6 counter words «All items (10)» vs mockup «All · 12» (field words, kit `TsField`).

## Census of local looks (Media)
- `Page/MediaPage.uss`: 14 look lines (colour, background-color, font-size, font-style, border, radius): `.md-model--solid`, `.md-panel__first`, `.md-page--full .md-page__plate`, `.md-video/.md-audio` letterbox, `.md-audio--effect`, `.md-audio__wave`, `.md-anim__time`, `.md-panel__info*`, `.md-panel__transcript-heading`, `.md-panel__line(--lit)`, `.md-float__frame`, `.md-float__time`. All are tokens, but page-owned → move to kit roles (TsText kinds, TsReadAlong lit line, TsMediaFrame letterbox, TsPanel stage).
- `Page/MediaGallery.uss`: only the grid swap opacity (motion, keep) + rooms. `.md-gallery__panel.ts-panel` = page-built panel.
- `GalleryFilterBar.cs`: builds `new TsPanel("solid")` + own head/foot/moment rows → kit `TsFilterPanel` (exists, KIT-U4A).
- C# allowances (KitUseAllowances): G-L raw Label: MediaItemPanel, AnimationOverlay, FloatingVideo (1 each); G-C style: MediaItemPanel 2, AudioPiece 3, AnimationOverlay 1, FloatingVideo 1, ModelPiece 1, PanoramaPiece 1. `MiniPlanView` paints its own line/cone/dot (G-P). `PicturePiece` opacity = motion (keep).
- Goal: all Media allowances 0; G-E extended to `Media/Runtime/**/*.uss` (no colour/alpha/blur/line/face), planted-literal red.

## Per page (screen · wall · kit · call)
| § | page | today | kit it must use | call |
|---|---|---|---|---|
| 1 | Gallery | print | TsTopBar, TsSegmented, TsField, TsMediaGrid/Tile, TsNavBar | kit fix D1 D2 D6 |
| 2 | Filters | print | TsFilterPanel, SubRowView, TsSegmented, TsChip | page → kit TsFilterPanel; delete page panel |
| 3 | Timeline | print | TsTimeline/TsPeriodHead, TsMediaGrid | new data key `gallery.scroll_to_period` (default on) + Editor 1.2.9 › Gallery row; gold halo → accent face (doc Q) |
| 4 | Gallery dock | print (bad wall) | TsSheet, TsGrabber, TsMediaGrid | kit as is; new wall print |
| 5 | Dock low | print | TsMediaGrid strip | kit as is |
| 6 | Item base | print | TsTopBar, TsMediaFrame, TsCommandRows, TsPanel, TsItemBar | kit fix D3 |
| 7 | Video | print | TsTransport, TsCommandRows | letterbox → TsMediaFrame role |
| 8 | Audio | print | TsTransport, TsReadAlong, TsVoiceWave | wave colour, effect face → kit; AudioPiece G-C 3 → 0 |
| 9 | 3D | print | TsPointMarker, TsChip, TsPanel stage | `.md-model--solid` → TsPanel stage pick; ModelPiece G-C |
| 10 | 360 | print (plan open missing) | TsPointMarker, TsIconButton, TsPanel | MiniPlanView paint → kit picks (line/cone/dot tokens) |
| 11 | Then & now | print | TsCompare, TsSegmented | kit as is |
| 12 | Animation | print | TsAnimatedIcon, TsListRow, TsSlider | AnimationOverlay G-L/G-C → TsText |
| 13 | Points | print | TsPointMarker, TsShowFrame, TsOpenRow | MediaItemPanel G-L/G-C → TsText kinds |
| 14 | Item on wall | none | TsCommandRows, TsPanel, TsItemBar | owner `Card/CardOnWallView` (out of Paths) → kit only; print new |
| 15 | Full / see-through | print | TsCommandRows, TsSlider | Full plate override → TsPanel "bare" form |
| 16 | Lay on wall | none | CelebrateEffect, dialog | no `TsDialog` in kit: use TsNotice/TsSheet; gold = written exception (doc Q) |
| 17 | Wall lost | none | EdgeIndicatorView, TsNotice | owner Wall (out of Paths) → kit only; print new |
| 18 | Animate page | none | TsListRow, TsSegmented, TsAnimatedIcon | print new; kit as is |
| 19 | Wall playing | none | TsTransport, TsReadAlong, TsListRow | print new |
| 20 | About → wall | none | TsPictureLink, TsReadAlong | print new |
| 21 | Guide shows | none | TsMini, TsShowFrame | print new (gold frame = Guide, allowed) |
| 22 | Media mini | print | TsMini, TsTransport | kit as is |
| 23 | Coming soon | print | TsEmptyState, TsIllustration, TsBadge | kit as is |
| 24 | First help | none | TsDemoHand, (no TsCountdownPill) | out: code doesn't exist (Guidance domain) → row «n/a» |
| 25 | Entries | print | TsMediaGrid, TsDemoHand | owner `Card/GalleryBlockView` (out of Paths) → print only |
| 26 | Whole wall | none | TsSlider, TsSegmented, TsPointMarker | no mockup print (doc: «end of domain») → n/a this round |

## Wall prints (D4): options
- **A (recommended)** one new Explicit walk `MediaPagesPrintsTests` (AppShell tests) using the V8 sweep's `Look()` (profile + theme) and the flat wall with the camera pulled back to the whole face, plus the kit demo's two wall pictures (normal, interior) as the flat picture. One walk prints every § screen + wall in 4 looks → feeds sheets, `wall.jpg`, `contrast.md` (`tools/surface_contrast.py`).
- B keep the old walks (5 fixtures, 5 folders) and add wall cases to each: more files touched, looks set inconsistently.
- C kit demo page hosts Media pages: no real data/flow; rejected.

## Groups in build order, each with a gate
Each group: kit fixes first (Services), then Media pages, compile (`dotnet build`), prints in 4 looks screen + wall → sheet `G<n>_sheet.jpg` (mockup | today | final) → path to the Architect → **STOP until go**. ≤ 60 min per group to its sheet.
- G0 (≤ 30 min): `MediaPagesPrintsTests` walk + wall backdrop; reprint today in 4 looks (baseline).
- G1 gallery + filters + timeline (§1-§5): D1 D2 D6, GalleryFilterBar → TsFilterPanel, timeline option + Editor row + data key, `MediaGallery.uss` clean. Tests: MediaGallerySceneTests, MediaTimelineSceneTests (option on/off).
- G2 item pages (§6-§13, §15): D3, MediaPage.uss look lines → kit, G-L/G-C allowances → 0, MiniPlanView picks. Tests: MediaItemPageSceneTests, MediaItemTimeSceneTests, MediaItemPreviewSceneTests.
- G3 on-wall pages (§14, §16, §17, §19, §20, §21): prints over both walls, kit fixes only (owners Card/Wall out of Paths); contrast.md.
- G4 Animate page + mini + help/entries (§18, §22, §23, §25; §24 §26 n/a).
- G5 guard: G-E over Media USS + C#, allowances removed, planted-literal red; `pages.md`, `pages_all.jpg`, Media `unity/README.md`; round_check.

## Questions (recommendation taken unless told)
1. §14/§17/§25 owners are Card/Wall (not in Paths): kit-only fixes + prints here; page code waits for their domain round. Recommend yes.
2. §24 and §26: n/a this round (no code / no print). Recommend yes.
3. §3 year halo gold → accent face; §16 gold seal = written exception (doc's own recommendations). Recommend yes.
4. `scroll_to_period` lives in `app/media.json` (MediaKitData, Editor 1.2.9 › Gallery). Recommend yes.
