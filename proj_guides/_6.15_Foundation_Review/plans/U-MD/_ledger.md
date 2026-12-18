# U-MD ledger · Média lead (live; re-read after a compaction)
Law: `proj_guides/domains/media/arquivo/decisions.md` (MD-01..687; next free MD-688; DC next free DC-368). Plan: `../U-MD_media_plano.md` (order, trace). Packets: `U-MD*.md` (each ends with «Update 12 Dec · Média lead»). Lead never writes Unity code; the Architect approves, launches, reports.

## Status per block (14 Dec, MD-L6)
| Block | Status | Brief / next | Model |
|---|---|---|---|
| U-MD0 spike | waits tablet | packet | Sonnet |
| U-MD1a data | built + committed 68cfe37 (61/61; MD-360/361) | — | Sonnet |
| U-MD1b rules · service · Editor | built + committed (E 6db1b89, F 2ba4ccc, StaticState fix 036f615; MD-365..380) | carry-overs below | Opus |
| U-MD2a App tab controls · engine | built + committed a081fda (EditMode 156/156; MD-394..397) | — | Sonnet |
| U-MD2b App tab controls · skin | built + committed a6d7ec5 (MD-624..629; Checked form not built, MD-629 → U-MD9b part 1) | — | Opus |
| U-MD3a one sheet · engine | built + committed f775e94 (MD-417..422) | — | Sonnet |
| U-MD16a points & links · engine | built + committed 9e4fca1 (MD-430..436) | — | Opus |
| U-MD16b points & links · Editor | built + committed d1021ca (MD-453..459) | — | Sonnet |
| U-MD4a gallery · engine | built + committed 970ac03 (MD-460..465; TI-06 in time.md) | — | Sonnet |
| U-MD8a 3D/360 · engine | built + committed e0f3bf9 (MD-493..498: `has_view`, `BlockBindContext.MediaRecords`) | U-MD8b skin after U-MD6b | Sonnet |
| U-MD6a item frame · engine | built + committed de608b7 (state, kind commands, Follow + `Followed` seam, Missing, voice); `MediaTrailRule` NOT built (NB-60/72: the router owns the path) | — | Opus |
| U-AP1 app path (AppShell) | built + committed (U-AP1a 00070d0, U-AP1b 3492475, U-AP1c 2d30a49) | — | Opus · Opus |
| U-MD7a item time · engine | built + committed 6250fb1 (`Media/Runtime/Playback`, `MediaPlayback`, SegmentBarRule/AudioPictureRule/AnimationViewRule, «Scrolls to the list» rows; MD-561..564) | — | Opus |
| U-MD3b one sheet · skin | built + committed c6a4bc7 (TsSheet dock: head states, ControlRow, progress edge; ornament + World host → U-MD10, MD-599) | — | Opus |
| U-MD4b gallery · skin | part 1 built in part 8833ed2 (MD-676 Best of 3 tiles + 45° turn + Expandable auto Best of; the page in the card's `PageSlot` via `MediaGalleryMount`, `GalleryFilterBar`, `GalleryTileRule`, `SubRowFitRule`, words, cube glyph, dated media); **p1b running** (collapse, pinch, previews, 3 rows, MD-677..679, disc MD-680); part 2 (dock) go-plan refreshed MD-L6 «Part 2 after 8833ed2» | part 2 after p1b | Opus · Opus |
| U-MD4c gallery · fixes | **go-plan ready** `U-MD4c_go.md` (MD-683..686: kinds order, whole Best of → gallery, rings, one panel) | after U-AT3; before U-MD4b part 2 | Opus |
| U-MD5a Timeline · engine | built + committed eed7b66 | — | Sonnet |
| U-MD5b Timeline · skin | **go-plan ready, refreshed MD-L6** `U-MD5b_go.md` (step 1 mostly done by 8833ed2 → check + fill; the view replaces the gallery's Soon state; dock half waits U-MD4b p2) | after U-MD4b p1b | Opus |
| U-MD6b item page · skin | built + committed (95c1c8f, 2f44b20, 1ab4d4c; MD-577..585) | — | Opus |
| U-MD6c item page · look | **go-plan ready** `U-MD6c_go.md` (md-04 first line at rest MD-631, invite, credit; md-06 heading, inline ①, credit; md-17 name not id, kind word, `short_name` CTA, «· 2», path; refreshed MD-L6) | after U-MD4b p1b; never with U-MD9b p1 / U-MD5b | Opus |
| U-MD7b/7c item time · skin | built + committed (94886b8, 79514e5; MD-586..596) | — | Opus |
| U-MD8b 3D/360 · skin | built + committed a7a4e6c, adad682, d756d30 (MD-609..620) | — | Opus |
| U-MD9a Animate · engine | built + committed af3b988 (MD-621..623; family → U-MD9b) | — | Sonnet |
| U-MD9b Animate · skin | **go-plan ready, refreshed MD-L6** `U-MD9b_go.md` (part 1 + the gallery's Strong stand-ins; part 2 = `MediaGalleryPage` List view through the same `MediaGalleryMount`, bar Animate via `OpenGalleryFromBar`, the arch model's 3D record) | part 1 after U-MD4b p1b; part 2 after U-MD4b part 2 + part 1 | Opus · Opus |
| U-MD10 World page | gate WC review (MD-276); takes `TsOrnament`/anchor/command rows + World host (MD-599) | after U-MD3b, 6 | Opus |
| U-MD11 off the wall | packet | after U-MD10 | Sonnet |
| U-MD12 card + entries | built + committed (45cf142, 6b9205e, U-MD12c 32f25aa); U-MD12c gaps → MD-676 (U-MD4b p1, done 8833ed2) and U-MD6c; its diff lists filled by U-MD4b p1 | — | Opus · Opus |
| U-DC29 card at rest (dc-03) + «See it as» | **go-plan ready** `../U-DC/U-DC29_go.md` (DC-328..331; U-DC28 name taken) | after U-FX6; part 2 after part 1 (DC-331 = (a), Architect's provisional choice, DC-332; dev reviews 10:00) | Opus · Opus |
| U-MD13 whole wall | packet | after Geo zone | Sonnet |
| U-MD14 first-time help | gate M5 `GuidanceCatalog` | — | Sonnet |
| U-MD15 DC round | packet + MD-347/358 | after U-MD10 | Opus |

## Built so far (Media domain)
- `Media/Runtime/Data/MediaRecords.cs` `MediaRecord {id, kind, file, regions}` + `MediaRegion` (U-DC16, asmref → TileStories.Data); family `WallRegistrations.Media` ("media", v1).
- U-MD1a built (12 Dec): asmdef `TileStories.Media` (L7), `MediaRegistrations` (`app.media`, `media-kit`), `MediaKinds.cs`, `MediaSets.cs` (`PlaceMediaSet` on `POIData.media`, `WallMediaSet`), `MediaKitData.cs` (`MediaKitSettings`, `AppMediaDocument`, `MediaKitDocument`, `MediaKitDefaults`), the whole `MediaRecord`; MD-360/361 as built; tests `MediaRecordDataTests`, `MediaKitDataTests`, `PlaceMediaSetDataTests`. Next: U-MD1b.

- U-MD1b built (12 Dec): `Media/Runtime/Rules` (PlaybackRule N players, RegionLookupRule moved, Carousel, Depth, Highlights, Kinds, When, KitRule), `Runtime/Sets` (MediaFile, PlaceMediaSource, WallMediaSource), `Runtime/Service` (MediaService one reader, MediaSet+MediaOrigin, MediaState, IMediaPlayer), `Services/Runtime/Media/IMediaPort` + `MediaPort`, `AppMediaHost`, `Card/.../CardMediaFilesRule` + `BlockFieldDefinition.InMediaSet`, `Media/Editor` (MediaKitRows 1.2.12/3.1.8, MediaRecordRows 5.1/3.3.4, MediaRecordsMove dry run, LivePlayModeMediaApplier), `WallTime/Editor/TimeTagPicker`; index 1.2.12 + 3.1.8 nodes.

- U-MD16a built (9e4fca1): `MediaPoint` + rect/time, `MediaRegion : MediaPoint`, `Media/Runtime/Rules` MediaPointRule · BacklinkRule · LinkCheckRule, `Media/Runtime/Show/MediaShowTargets` (m, d, p), `ShowTargetRegistry.Nearest` → `ShowNearest`, `ShowTarget.Absolute`, `ShowNode.Asset/Within`, `CardShowTargets.BlockPicture`, events link/show declared, RegionDrawer keyed by `Host.Key`, `item.point_label` data only, `MediaOrigin.Point`.

- U-MD8a built (e0f3bf9): entry views, parts, tour, 360 groups, cone, one equirect maths (Card `EquirectRule` delegates, MD-458), 5.1 rows.
- U-MD6a built (de608b7): `KindCommandsRule`, `CommonSlotsRule`, `PointTapRule`, `SeeThroughRule`, `FullViewRule`, `ItemFrameRule`, `InviteBlocksRule`, `ZoomPanRule` moved; `MediaService.Follow` + `event Followed(from, to, missing)` + `MediaMissing` + per-level `MediaItemState` (+ `PanelScroll`, `At`, MD-545); voice in `PlaybackRule`. No `Followed` subscriber yet (U-AP1a wires it in `AppMediaHost`).

## U-AP1 · O caminho da app (AppShell; brief `../U-AP1/U-AP1_go.md`, 13 Dec)
- Status: brief ready; no builder until the Architect reviews. Dev accepted AP1 (12 Dec) + AP1b (13 Dec): NB-60..84; media.md line «Dev 13 dez» (MD-281 → item panel 1st line; MD-486 → NB-79..81).
- Owner `RouterRule` (AppShell): `RouterState.Screens` (today's list renamed) + `History` = `PathLine {Screen, Address, Kind, Jump, From, State}`; `MaxLines 20`, `RootShare 0.30`; pure Visit · Keep · Back line · ReturnTo · ClosePath · Crumb · List · Begin/EndGuide (MD-547..551).
- Port `IScreenRouter` + Visit · Keep · ReturnTo · ClosePath · Crumb · List · Begin/EndGuide · `PageReturned(address, state)`; `AppRouter` names through `ShowTargetRegistry` (MD-518).
- Clients: Media via `AppMediaHost` (`Opened`/`Followed`/`Changed` → Visit/Keep; `PageReturned` → new `MediaService.Return`); Card (root `Visit`, `Keep`, `TakeoverView._returnTo` merged, one system Back, ✕ → `ClosePath`); Guide (`ShowPath` wrapped).
- Skin U-AP1b: `PageTopBar` path R (always off the bases; root card «Home» + ⌄), `PageCrumbFitRule.Path` (NB-83 cases), ‹ in ⌄'s place off the root (`CardFlowHeader`), list = `CardMenuOverlay` pattern + `TsList`/`TsListRow` + `TsButton`; words (MD-552); Editor 1.2.4 «The path» read only (MD-553).
- Looks decided: phone portrait Premium light only (ap1b_head_R_*, MD20 list); others from LY.
- Cross-domain (approved): Média (`Return`, subtitle → U-MD6b), Card (head, takeover, Back, `soon_back`), Guide (show wrap, `wt_back`), ar-screen/bar (`main_bar_wall`, `explore_wall`), Stories (`st_back`).
- Open: Back order reading (MD-548), `Screens`/`History` split (MD-547), gallery address (MD-549), ✕ names per base (MD-552): all rec., need the Architect's nod.

## The record (decided 12 Dec, U-MD1a)
- id, kind (picture · video · audio · model · panorama · animation), file, name, alt, caption, credit, when (`List<TimeTag>`), highlight, focus, length, chapters {at, name, part}, transcript (+by language), audio_picture + picture[], then_now {now}, preview {image, from, to}, spot `MediaSpot {w, model, node, lat, lon, facing_deg}`, world {verb, w, depth, path: WallKnot[]}, about (BlockInstanceData[]), regions, model {entry_view, size_m, stands, parts[], points[], tour}, panorama {name, group, order, entry_view, north, links[], points[]}, animation {base {m,p,w}, owner, preset (Wall Life look id), styles[] (look ids), loops}.
- Shared types: `MediaView {yaw, pitch, zoom}`, `MediaPoint {id, name, text, opens, yaw, pitch, part, at[]}` (`p:<id>`), `MediaPart {id, name, nodes[], color, text, opens, when}`.
- One home each: a 360's spot/when = the record's; an animation's about = the record's; calm = the Wall Life look's.

## Decisions by block (IDs)
- U-MD1a: 11, 17, 102, 110, 113, 141, 140, 142, 196/270, 300→348, 302, 313, 314, 317, 327/333, 328/357 (data), 330-332, 338 (range), 346/352, 349-356.
- U-MD16a: 351, 380, 403, 404, 409, 410, 411, 413, 423-436 (406/407 data-state only; 414 nothing). U-MD16b: 404 (Linked from), 412, 437-445 (3D click → U-MD8, bar moment → U-MD7).
- U-MD6b: 226, 247, 272, 281→554, 303 (before_after), 311, 33/390, 405, 475/476/478, 482, 483, 484/485, 488, 489, 511, 530 (merges), 553, 567, 570-572. U-MD7b: 102, 274, 287, 288, 303 (audio_guide), 324, 343, 347, 389, 477, 559, 561, 562, 573. U-MD8b (go-plan): 252, 311, 345, 405 shape, 415, 469 palette, 472 drawing, 479, 485, 494, 497, 574. U-MD9a: 199, 265 (data), 328, 358, 255/265 kit rows, 575, 576; U-MD9b: 255 page, 263, 267, 357.
- U-MD8a: 12/14/48/56 (live data part), 132, 307, 331, 332, 350, 351, 356, 405 (data), 458, 466-474. U-MD8b: stage, paint, palette, Tour beat, gyro (345), Step in, plan drawing, 405 shape, 415, 252.
- U-MD4a: 05, 103, 111, 128, 130, 131, 133, 149, 155 (states), 248, 268, 280, 323 (snap/state), 327, 338, 346/352 (range), 348, 368, 446-452. U-MD4b: 107, 120/134/147 rows, 166/167, 168/184/185/388, 282, 283, 322, 323 timings, 326 landings, 337, 340, 480/481, 597, 636-641; eras ported (349/362 closed by fea7f31).
- U-MD3a: 164, 191, 194, 226/278/284/301 (place rule), 257/264/266/267 (head state), 311 (sheet), 398-402. U-MD3b: the rest of U-MD3 + 387-393.
- U-MD2a: 60, 65, 100, 124 (cue ids), 137 (timing), 144/305 (ConfettiRule), 170 (rule only), 2/252/312 (glass roles), 280, 306, 307, 316, 341 (timing), 381-386. U-MD2b: the rest of the U-MD2 packet + 334/335/336/345/285.
- U-MD1b: 24, 27, 28, 30 (port), 31, 109, 110/317 (KindOf), 111, 114→226, 128/129/131/140/252/274/338 (1.2.12 rows), 141/142/319, 244, 272/281/348 (MediaWhenRule), 273, 302, 303 (dry run), 311, 313, 353, 357 (ro picker), 361 (Resolve), 362-364.
- Others: see the trace table in the plan (0 IDs without a home, MD-281..289 and 330..359 added 12 Dec).

## Pieces that already exist (owner class · path under Framework/)
- **App tab (Services.Ui):** `TsSheet` (Components/Surfaces), `TsTopBar`, `TsNavBar` + `SubRowView` (Nav), `TsField` (Fields), `TsSegmented` (Controls), `TsListRow` (Lists), `TsIconButton` + `ButtonStateRule` + `TsAvatarButton` + `AvatarSlots` (Buttons), `TsMediaFrame` (Media), `TsShowFrame` + `TsDemoHand` + `DemoHandRule` (Show), `TsReadAlong` + `ReadAlongBandRule` (Type), `TsMini` (Mini), `TsVolume` (Surfaces), `GlassRule` (Theme/Rules), `UiEffects` (OpenFromOrigin/CloseToOrigin), `UiCueService` + `UiCueRule`, `PinchRule` + `ScreenBandRule` (Shared), `ShowTarget` + `ShowTargetRegistry` (Show), `EffectRoles`, `EffectBudgetRule`, `UnpromptedRule`, `AppDesignSettings` (`components.*`), `FadePainter` (LookKit/Fade.cs).
- **Services (data/media):** `CardMediaLibrary`, `IMediaSource`, `MediaPathRule`, `ScopedMediaSource` (Services/Runtime/Media).
- **DC / Card:** `CardHost` (Sheet), `PoiCardSheetView` + `SheetStopRule` (Rules/Sheet), `GalleryBlockView`, `BeforeAfterBlockView`, `PreviewBlockView`, `ModelTurntableBlockView`, `PanoramaBlockView` (Blocks/Media), `MediaFrame` + `PictureLuminance` (Elements), `ZoomPanRule` (Rules/Blocks) + `ZoomPanSurface`, `CardSoundRule` + `ChapterRule` (Rules/Video), `CardSoundCoordinator` + `CardVideoService` (Video), `CardAudioCoordinator` + `CardAudioPlayer` + `CardMiniFace` (Audio/Screen), `MiniPlayerRule`, `PanoramaViewRule` + `PanoramaGyroRule` + `TurntableRule` + `ModelFitRule` (Rules/Preview), `RegionLookupRule` (Rules/Show), `CardShowTargets`, `CardOnWallView` (OnWall/World), `TimelineBlockView` (Blocks/Stories), block fields `BuiltInBlocks.Media.cs` (poster, chapters, start_heading, fallback, spots), `LivePlayModeMediaApplier` (Card/Editor), `RegionDrawer` (PoiEditor/Editor/Places).
- **Guide (DC-built, MD-275):** `GuidePanelView` (Guide/Runtime/Ask/Screen), `MascotPresence`, `GuideShowDirector`.
- **World container (Wall):** `WallPanelView`, `WorldLayer`, `ChosenPlaceGuide` (Panel/World), `EdgeGuideRule`, `WorldShowFrameRule` (Rules/World), `WallShowTargets` (Show), `WorldDocument`/`AppWorldDocument`/`WorldCell` (Data/WorldData.cs), `WorldRows` + `WorldDocumentMove` (Wall/Editor), `WallLifeDocument` (looks `EffectDefinition`, uses `EffectUse`, budget), `WallKnot` (Data/WallShape.cs). Not there: `SnapRule`, `SnapAidRule`, `WorldFlyRule`, `PlaceWorldGroup`.
- **WallTime:** `TimeStop`, `TimeHighlight` + `TimeZoom`, `TimeTag` (Data), `TimeTagRule` (When), `DepictsRule` + `DepictsSource`, `GalleryOrderRule`, `TimeLoupeRule`, `TimeState`, `ParseDate`. Not there: Era terms (Lab `terms.js` only).
- **Geo:** `WallGeoreference` + `GeoSite {lat, lon, facing_deg}`.
- **Composition:** `AppDocumentFamilies` (AppShell), `AssemblyLevelTests`, `DomainShapeTests`, `CompositionRootGuardTests`; scaffold precedent = Feedback.

## Carry-overs (from U-MD1b, 12 Dec)
- [U-MD7a, 13 Dec] `PlaybackRule.Decide` + `Step` (the two-player form) have no production caller since `MediaPlayback` (MD-556); kept for `PlaybackRuleTests` → drop in the next code-health cleanup. `CardVideoPlayer` stays in Card (not in MD-556; symmetry move = later cleanup if wanted).
- [closed U-MD16a, 9e4fca1] RegionDrawer drag depends on stable IMGUI control ids above it (MD-380) → key the drag by the picture's key, not the control id; home = the block that owns RegionDrawer, or MD17.
- 5.1 About read-only (MD-378) → note for the block that owns the card drawer API (4.3).
- Inherit sentinels («», -1, []) are written into `app/media.json` / `media-kit.json`; kept explicit for now.
- Live push into `MediaService.Settings` not yet proven in Play Mode → the next block with Play Mode proves it (U-MD2b gallery or U-MD3).
- SU-06 (dev 12 Dec): visit log = Feedback's own block; Media and the address registry only emit events. Never planned inside Media.
- **MD17 study (after LY-MD 2b), not foreclosed by any block:** «Links between items» = one «point with link» type {where, name, text, opens any show address}; where = photo rect · video/audio moment · 360 direction · 3D part/xyz; panorama links become points; backlinks computed; App tab «not found» element (nearest working parent, calm, never blank). Will add fields to `MediaRegion` and others. Guards: `MediaPoint` / `MediaRegion` stay additive (no renames); `GestureMap` keeps one «tap a point» row per surface (MD-383); U-MD6/U-MD8 must not hard-code panorama `links` as a separate drawn type (they may become points); `CarouselRule`/`MediaDepthRule` take any ShowTarget path as origin.
- U-MD2a prints were light skin in a grey capture session → every next round prints **dark skin** (developer rule); U-MD3a brief says so.
- 1.4 «first edit adds one entry» for a default cue: checked by reading only → real-click test in the next block that touches 1.4.
- Media glass 0.70 under Bright has no row of its own → left to the Bright light rows (1.2.1).
- LY-MD 2b looks page published (artifact DNwwevj3DfvbmFoLVkuePH), waits the developer: U-MD2b, U-MD3b (commands bar MD-387, item bar, head words MD-388) blocked until then.
- Live push into `MediaService.Settings`: proven in U-MD3a (MD-421; the Live test sits beside the card's, `AssemblyLevelTests` refuses a Media Live asmref).
- U-MD3a: `LiveSyncFieldMatrixTests` has exclusions with reasons for dock data and `pois[].media` (MD-418/422): the block that gives them a live reader removes them.
- U-MD3a: `DockHeightRule.PtPerCm` = `WorldSizeRule.DpPerCm` pinned by a test; merging them = coordinator cleanup list (MD-420).
- MD17 answers pending (MD-406 label place, MD-407 max 2 levels, MD-414 hotspot block = Card, needs his OK): U-MD16a holds data/state only; U-MD16b keeps the hold (no label-place, level or hotspot rows).
- U-MD16a: `ShowTargetRegistry.WalkPath` keeps its own relative-path reading beside `ShowTarget.Absolute` → merged in U-MD16b (the 9.6 line reads it).
- U-MD16a: MD-415 `tap_point` rows for video, audio and the wall piece → with their skins (U-MD2b/U-MD6/U-MD10), not U-MD16b.
- U-MD16a: `item.point_label` data only, no row (MD-433) → its row waits MD-406.

## Open points (with recommendation)
- Q1-Q4 accepted by the Architect 12 Dec (MD-362): eras via Time/Words port before U-MD4; new looks → this wall's `wall-life.json` for now; index: record rows owner media, rights rows services; rights fields stay Library/credits.
- Implicit set includes header `image` + `second_image`? rec. yes (MD-363; the place's own photos; duplicates drop). Developer can veto at the 3.3.4 print.
- `stands` (model pose) vs `world.verb` (where it goes): both kept (MD-356); check in U-MD10 prints.
- Panorama mini-plan `plan {file, box}` not in the record; add in U-MD8 only if the R1 `12_360` plan needs a drawn plan.
- `IMediaPort` has no caller until U-MD3 (On tap / World page): lands with its test only.
- U-MD16b: a record in several places reads relative links under the first (wall order); a link to another place's target is written absolute (MD-440/441). Revisit if authors reuse one record across places with relative links.
- U-MD4a: `TimeTagRule.Fits` treats axis "" as always-fits; Media normalises first (MD-448). Time domain may want the same rule inside `Fits` → note for the Time domain, not changed here.
- **ctx:** Media over its 70k cap (Architect 12 Dec): builders run `ctx.py Media --focus <folders>`; never raise the cap.

## Left to other domains
- Time/Words: Era terms (MD-349). Library/credits (5.x): rights fields (MD-353). Wall Life: looks library scope, new-look authoring (MD-357). Album: Compose. Games: «Put it in place». Guide: snap voice, tour stops (MD-259). WC: snap aids, flight, Place in the world (MD-276, 329). OT/NB/DC: see plan «Fora daqui».

## Changes 14 Dec · MD-L5b (refresh after the MD-Q answers + MD21)
- `U-MD4b_go.md` refreshed: MD-649 (second lines = the Sub-row's DC-82 design, over md-22 and over «MD-483 follows the print»), MD-650 (thin head + 6 pt, content at 66 pt, every dock tab), MD-659/660 (cover 0:05 once `cover_at` exists; preview 3-6 s), MD-667/671 (`TsShowFrame` only for the Guide's show of a tile), MD-669 (‹ from «Explore all» back to About), MD-670/654 (screen ↔ wall as last chosen; `ColumnsPinned` stays one field until the prefs block); `MediaTileView` = U-MD12's, extended (Arq 14 dez).
- `U-MD9b_go.md` part 1 refreshed: MD-648/666 (bar defaults; the Editor warns above 6 entries with the Guide, never blocks).
- New blocks needed (no go-plan yet): **prefs** (MD-643/651..654, MD-670 `place.last`; Services «prefs» slice + registry; waits ST1 / MD-668) · **cover** (MD-645/659..661, MD-670 0:05: `preview.cover_at`, `path[]`, `start_at`, 5.1 rows; after U-MD4b) · **resume** (MD-646/662/670: «Continue?» card, `ts.media.resume.<id>` slice, 1.2.12 › Ask to continue; video, audio, animation, 3D tour, 360 tour) · **360 plan** (MD-642/644/655..657: Plan button, the author's plans, `media.plans[]`, `panorama.on_plan`; MD-642 names it U-MD10b) · **points look** (MD-647/663..665/667: one numbered disc in the part colour, regions in every kind, `points_look`; waits MD-671). MD-658 = App tab, later. MD-668 = ST1 (Settings lead).
- MD-667 cites DC-160/DC-213 for the camera frame; the frame's line is DC-200 (`TsShowFrame`, MD-121): wrong-ID slip, for the Architect to correct.

## Changes 14 Dec · MD-L7 (developer's p1b review, MD-683..687, AT-61/62)
- Written: `U-MD4c_go.md`, a short screen-fix block: MD-683 kinds order (found: the page passes an empty `kit.kinds_order`, so the rail falls back to set order; the fix is the `MediaKitDefaults.KindsOrder` fallback), MD-684 whole Best of → gallery (tile taps excepted), MD-685 lighter demo rings (`DemoHandRule.RingOpacity` 0.9, measured from m10_b_motion; the value is U-AT3's if its sheet covers rings), MD-686 one filter panel on U-AT3's panel tokens.
- Global (AT-61/62, U-AT3, the App-tab lead's): the Sub-row DC-82, labels in their button colour, the chosen contour as a soft blur, panels and rings. U-MD4b p2, U-MD4c, U-MD5b, U-MD6c and U-MD9b now say «use the App-tab default (U-AT3)» and gate on U-AT3.
- Order now: U-AT3 → U-MD4c → U-MD4b part 2; U-MD9b part 1 / U-MD6c / U-MD5b after U-AT3, one at a time; U-MD9b part 2 last.

## Changes 14 Dec · MD-L6 (re-check after 8833ed2, MD-672..682)
- Built since MD-L5: U-MD12c 32f25aa (gaps → MD-676 + U-MD6c); U-MD4b p1 in part 8833ed2 (MD-676 Best of, the gallery in the card's `PageSlot` via `MediaGalleryMount`, `MediaGalleryPage` + `GalleryFilterBar`, `GalleryTileRule` (Tall, MD-678), `SubRowFitRule`, `Summary`/`OnWall`/`Eras`/`Lead`, words `md_gal_*`, cube glyph `model3d`, `TsBadge.Icon`, stage token MD-679, `m_painting_1..9` + `when`, Castelo spans); p1b running.
- Refreshed: `U-MD4b_go.md` («Part 2 after 8833ed2»: one mount gains the dock, MD-677 screen-only, 3-column big tile 2 × 2 + `Lead`, MD-678 at 3 columns = question 9, marks with the cube, stage token, MD-680 closes question 3); `U-MD9b_go.md` («After 8833ed2»: part 1 swaps md-22's «All»; part 2 = List view of the same page through the same mount, bar Animate via `OpenGalleryFromBar`, 3D record for the arch model, dock half gated on U-MD4b p2); `U-MD5b_go.md` (step 1 = check + fill; never re-date; view replaces the Soon state; dock half gated; question 4); `U-MD6c_go.md` (CTA lands on the gallery in the card; MD-672/677; order).
- Order now (one Unity owner): U-MD4b p1b → U-MD9b part 1 / U-MD6c / U-MD5b (one at a time; U-AT2 also after p1b) → U-MD4b part 2 → U-MD9b part 2.
- Found: no 3D record in the LivingRoom (the arch model) → U-MD9b part 2; the painting place has no `short_name` → U-MD6c draft; lane spread differs from md-11 (data).

## Changes 14 Dec · MD-L5 (go-plan U-MD4b; DC-331 (a))
- Written: `U-MD4b_go.md` (two parts; MD-636..641); `../U-DC/U-DC29_go.md` part 2 now builds DC-331 (a) (DC-332: the Architect's provisional choice, the developer reviews at 10:00; a change redoes step 1 only); packet update «14 Dec · MD-L5» in U-MD4; todos media + detail-card.
- Order now (one Unity owner): U-FX6 → U-MD12 (1, 2) → U-MD9b part 1 → U-MD4b part 1 → part 2 → U-MD5b / U-MD9b part 2; U-DC29 slots after U-FX6 between Média blocks.
- Found: the engine already filters by era (`GalleryFilterRule.Fits` + `PeriodBarRule.Era`, fea7f31) but nothing lists the eras for the bar (→ `PeriodBarRule.Eras`); `MediaOrigin` has no Kind yet (U-MD12 adds it); `MediaPageMount` shuts on a gallery level (no gallery page anywhere); the card bar jumps inside one scroll while md-01 shows the gallery inside the card (question 1, MD-638); the three look fields exist in `MediaGallerySettings` without rows; no LivingRoom record has `when` (step 0); md-01's Field says «All · 12» (MD-480) and md-02's «All · 12 · all time · ● 6» (MD-388) → MD-637; md-01's big tile ↗ has no line (question 2).
- Gates still open: U-MD12 not built (U-MD4b's hard gate); U-MD9b part 1 (soft); U-FX6 holds Unity; the developer's 10:00 review of «Arq 14 dez» (MD-597/483/607) and of DC-331 (a).

## Changes 14 Dec · MD-L4 (go-plans)
- Written: `U-MD12_go.md` refreshed (MD-631), `U-MD9b_go.md` (MD-632/633), `U-MD5b_go.md` (MD-634/635), `../U-DC/U-DC29_go.md` (DC-328..331); packet updates «14 Dec · MD-L4» in U-MD5, 9, 12; todos media + detail-card.
- Built since MD-L3 (read from git): U-TI-ERA fea7f31 (eras port), U-MD8b, U-MD9a, U-MD2b, U-MD3b, U-FX2..5, U-MD5a, U-DC27/28. U-FX6 (T-FULL reds) holds Unity now.
- Order now (one Unity owner): U-FX6 → U-MD12 (1, 2) → U-MD9b part 1 → [U-MD4b, go-plan to write] → U-MD5b / U-MD9b part 2; U-DC29 slots after U-FX6 between Média blocks.
- Found: no `wall-life.json` in any app (Animate needs draft data, MD-633); the painting place has 15 card media files (md-11's 12 lanes fit, MD-634); the Panorama wall has no `time.json`; «See it as» has index rows (4.7, 8.2 Interest) and `ShownTags.interests` but no data, rule or view; `TourPlanRule.Told(…, fits)` exists for the guide's lens.

## Changes 14 Dec · MD-L3 (go-plans)
- Written: `U-MD5a_go.md` (engine), `U-MD12_go.md` (two parts), `U-MD3b_go.md`, `U-MD2b_go.md`; packet updates «14 Dec · MD-L3» in U-MD2, 3, 5, 10, 12.
- media.md MD-597..608: «Explore all» keeps the lightbox until U-MD4b (597, Architect Q2); skin gate 2b/3b = MD-565 (598, Q1); ornament + World host → U-MD10 (599); U-MD5 split (600); ‹/✕ = router (601); Best of 1 + 2 (602 [!]); U-MD12 after U-MD8b (603); auto Best of first (604); `short_name` (605, waits his OK); order (606); Selected Checked form (607 [!]); U-MD2b scope (608).
- Gates: U-MD5a open (after U-MD9a); U-MD12 open (after U-MD8b; gallery landings wait U-MD4b); U-MD2b, U-MD3b open on MD-565. Closed: U-MD4b, U-MD5b, U-MD9b (the eras port, then 4b).
- Found: `MediaShowTargets` exists (U-MD16a) → U-MD12 adds Reach only; `MediaHighlightsRule.Pick/Blocks` + the 3.3.4 «Media blocks» row exist → U-MD12 is skin + wiring; MD-518 «no short name» is the path's → `short_name` lives outside it; `AnimatedIconRule` has only the Animate def.

## Changes 13 Dec · MD-L2 (go-plans)
- Written: `U-MD6b_go.md` (two rounds), `U-MD7b_go.md`, `U-MD8b_go.md`, `U-MD9a_go.md` (engine). Each names its canonical screens for `tools/sheet.py` and its screens with no current print.
- media.md MD-570..576 (lead): 6b takes the item-page part of U-MD3b (570); the page is opened by `AppMediaHost` (571); old-head prints read with md-09's head (572); 7b pieces new, card video/audio views stay clients, Mini face = `CardMiniFace` (573); preview owner → Media in 8b step 1 (574); U-MD9 split (575); engines order U-MD9a then U-MD5a (576).
- MD-566 closed by the developer: MD-569 (Architect commit 26fbe45; the Guide's Mini reuses the Guide/DC Mini and panels; position by space; owner `GuidePanelHost`, U-MD15). My lines first took 569..575 in the working tree and were renumbered 570..576 after the clash.
- DC-324 (card hero ~388 pt) noted in `U-MD6b_go.md` part 1 (card prints before/after taken on the card as it is).

## Changes 13 Dec
- U-MD8a (e0f3bf9) and U-MD6a (de608b7) built; `MediaTrailRule` dropped (NB-60/72).
- AP1/AP1b accepted → `plans/U-AP1/U-AP1_go.md` written (58 verbatim lines; engine/skin split; walk 11; exists table); media.md MD-546..554.
- Next Média package: `U-MD7a_go.md` (engine: the move, `MediaPlayback`, `SegmentBarRule`/`AudioPictureRule`/`AnimationViewRule`, 2 rows); media.md MD-555..560; U-MD7.md «Update 13 Dec»; plan trace rows 531-560.

## Changes 12 Dec
- media.md MD-348..359 appended; U-MD1a_go.md written; every packet + _README got «Update 12 Dec · Média lead»; plan trace rows for 281-289, 330-359.
- U-MD1b_go.md written (60 verbatim lines, exists table, engine shapes, index lines the worker applies, walk 8, tests, stop); media.md MD-362..364; ledger updated.
- U-MD1b done (E/F/fix); U-MD2a_go.md written (engine only: FadeEdgeRule, ConfettiRule, GestureMap, AnimatedIconRule, cue ids, glass roles + rows, Gestures table); media.md MD-381..386.
- U-MD2a done (a081fda); U-MD3a_go.md written (move + free height + dock/head/place rules + dock data + Live proof); media.md MD-398..402; packet U-MD3 + plan trace updated.
- U-MD3a done (f775e94); MD17 published (39b2b17, MD-403..416); U-MD16a_go.md written; media.md MD-423..429; plan row U-MD16 + trace.
- U-MD16a done (9e4fca1, MD-430..436); U-MD16b_go.md + U-MD4a_go.md written; media.md MD-437..; plan trace + U-MD4.md update.
- U-MD16b done (d1021ca, MD-453..459), U-MD4a done (970ac03, MD-460..465, TI-06); skins U-MD2b/3b/4b wait MD18 + LY-MD; U-MD8a_go.md written (MD-466..474); U-MD6a after MD18.
- Carry-overs: MD-458 closed by U-MD8a (Card EquirectRule delegates); MD-459 stacked Points & links layout waits the developer's confirmation; Time domain TI-06 (empty axis in Fits).
- MD18/MD19 approved (0ae76cf; dev «what I do not comment is approved»); U-MD6a_go.md written (MD-520..530). MD-515 list look = MD20; MD-501/506 Guide parts → U-MD15.
- Name clash found: `MediaPathRule` exists (Services, asset paths) → trail = `MediaTrailRule` (MD-521).

## Update 13 Dec · MD-F
- Final plan: `proj_guides/domains/media/_media.md` (31 screens, 4 dimensions, flows, blocks; `U-MD_media_plano.md` = pointer). Canonical prints: `proj_guides/domains/media/screens/` + `screens.json`; every packet's look reference points there (MD-565).
- Closed: the Guide's Mini on Média pages = MD-569 (dev 13 Dec; replaces MD-566); gallery has no path, item path from level 3 (MD-567); md-30 new print before U-MD13 (MD-568).
