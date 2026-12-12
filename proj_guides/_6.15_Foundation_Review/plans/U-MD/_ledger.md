# U-MD ledger · Média lead (live; re-read after a compaction)
Law: `decisions/media.md` (MD-01..364). Plan: `../U-MD_media_plano.md` (order, trace). Packets: `U-MD*.md` (each ends with «Update 12 Dec · Média lead»). Lead never writes Unity code; the Architect approves, launches, reports.

## Status per block (12 Dec)
| Block | Status | Brief / next | Model |
|---|---|---|---|
| U-MD0 spike | waits tablet | packet | Sonnet |
| U-MD1a data | built + committed 68cfe37 (61/61; MD-360/361) | — | Sonnet |
| U-MD1b rules · service · Editor | **brief ready** `U-MD1b_go.md` (stages E engine / F Editor, commit point between) | Architect launch | Opus |
| U-MD2 App tab controls | packet + MD-334/341/345 notes | engine any time; skin after LY-MD 2b | Opus |
| U-MD3 pages, one sheet | packet + MD-337/342 | after U-MD2 | Opus |
| U-MD4 gallery | packet + **gate MD-349 (eras)** | after U-MD1b, 2, 3 | Opus |
| U-MD5 Timeline | packet + MD-339 | after U-MD4 | Sonnet |
| U-MD6 item frame | packet | after U-MD3, 4 | Opus |
| U-MD7 item time | packet + MD-343/347/357 | after U-MD6 | Opus |
| U-MD8 3D/360 | packet + data rewritten (MD-331/332/350/351) | after U-MD6 | Opus |
| U-MD9 Animate | packet + dev 12 Dec (MD-357/358) | after U-MD4, 7 | Opus |
| U-MD10 World page | gate WC review (MD-276) | after U-MD3, 6 | Opus |
| U-MD11 off the wall | packet | after U-MD10 | Sonnet |
| U-MD12 card + entries | packet + previews | after U-MD1b, 6 | Sonnet |
| U-MD13 whole wall | packet | after Geo zone | Sonnet |
| U-MD14 first-time help | gate M5 `GuidanceCatalog` | — | Sonnet |
| U-MD15 DC round | packet + MD-347/358 | after U-MD10 | Opus |

## Built so far (Media domain)
- `Media/Runtime/Data/MediaRecords.cs` `MediaRecord {id, kind, file, regions}` + `MediaRegion` (U-DC16, asmref → TileStories.Data); family `WallRegistrations.Media` ("media", v1).
- U-MD1a built (12 Dec): asmdef `TileStories.Media` (L7), `MediaRegistrations` (`app.media`, `media-kit`), `MediaKinds.cs`, `MediaSets.cs` (`PlaceMediaSet` on `POIData.media`, `WallMediaSet`), `MediaKitData.cs` (`MediaKitSettings`, `AppMediaDocument`, `MediaKitDocument`, `MediaKitDefaults`), the whole `MediaRecord`; MD-360/361 as built; tests `MediaRecordDataTests`, `MediaKitDataTests`, `PlaceMediaSetDataTests`. Next: U-MD1b.

## The record (decided 12 Dec, U-MD1a)
- id, kind (picture · video · audio · model · panorama · animation), file, name, alt, caption, credit, when (`List<TimeTag>`), highlight, focus, length, chapters {at, name, part}, transcript (+by language), audio_picture + picture[], then_now {now}, preview {image, from, to}, spot `MediaSpot {w, model, node, lat, lon, facing_deg}`, world {verb, w, depth, path: WallKnot[]}, about (BlockInstanceData[]), regions, model {entry_view, size_m, stands, parts[], points[], tour}, panorama {name, group, order, entry_view, north, links[], points[]}, animation {base {m,p,w}, owner, preset (Wall Life look id), styles[] (look ids), loops}.
- Shared types: `MediaView {yaw, pitch, zoom}`, `MediaPoint {id, name, text, opens, yaw, pitch, part, at[]}` (`p:<id>`), `MediaPart {id, name, nodes[], color, text, opens, when}`.
- One home each: a 360's spot/when = the record's; an animation's about = the record's; calm = the Wall Life look's.

## Decisions by block (IDs)
- U-MD1a: 11, 17, 102, 110, 113, 141, 140, 142, 196/270, 300→348, 302, 313, 314, 317, 327/333, 328/357 (data), 330-332, 338 (range), 346/352, 349-356.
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

## Open points (with recommendation)
- Q1-Q4 accepted by the Architect 12 Dec (MD-362): eras via Time/Words port before U-MD4; new looks → this wall's `wall-life.json` for now; index: record rows owner media, rights rows services; rights fields stay Library/credits.
- Implicit set includes header `image` + `second_image`? rec. yes (MD-363; the place's own photos; duplicates drop). Developer can veto at the 3.3.4 print.
- `stands` (model pose) vs `world.verb` (where it goes): both kept (MD-356); check in U-MD10 prints.
- Panorama mini-plan `plan {file, box}` not in the record; add in U-MD8 only if the R1 `12_360` plan needs a drawn plan.
- `IMediaPort` has no caller until U-MD3 (On tap / World page): lands with its test only.
- **ctx:** Media over its 70k cap (Architect 12 Dec): builders run `ctx.py Media --focus <folders>`; never raise the cap.

## Left to other domains
- Time/Words: Era terms (MD-349). Library/credits (5.x): rights fields (MD-353). Wall Life: looks library scope, new-look authoring (MD-357). Album: Compose. Games: «Put it in place». Guide: snap voice, tour stops (MD-259). WC: snap aids, flight, Place in the world (MD-276, 329). OT/NB/DC: see plan «Fora daqui».

## Changes 12 Dec (this round)
- media.md MD-348..359 appended; U-MD1a_go.md written; every packet + _README got «Update 12 Dec · Média lead»; plan trace rows for 281-289, 330-359.
- U-MD1b_go.md written (60 verbatim lines, exists table, engine shapes, index lines the worker applies, walk 8, tests, stop); media.md MD-362..364; ledger updated.
