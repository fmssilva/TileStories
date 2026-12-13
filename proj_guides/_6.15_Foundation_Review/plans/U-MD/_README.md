# U-MD packets · Media of a place · shared part
Read this first, then your block's packet, end to end. Master plan (order, gates, trace): `../U-MD_media_plano.md`. Law: `proj_guides/_4.2_TileStories_Lab/design_review/decisions/media.md` (MD-01..280 + MD-300+; the verbatim lines are copied into each packet; latest wins). Design: `design_review/md2_media.html` › «Doc final» (sections a-j) + rounds R13 → R1 below it; prints `design_review/md2_media/`, `design_review/md4_media_kit/`. Also read `decisions/detail-card.md` (DC built, U-DC4..22) for every piece the packet reuses.

## 1. Standing rules (every packet)
- Worker packet `proj_guides/__AI_worker.md` §0-§7; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`; + `editor-rows` when the packet has Editor rows. `python tools/ctx.py <Domain> --focus <folder>` at STEP 1.
- Order inside a block: base inventory → IDs ticked → duplication audit → plan gate (back to the Architect) → engine (data, pure rules + EditMode tests, Editor rows) → skin (views) → visual walk (prints, judged) → the block's tests → report. No test run before the walk is good.
- **Engine gate:** doc final validated (12 Dec) = open. **Skin gate:** LY-MD looks + formats validated.
- **Look source** for any skin: «LY-MD prints when validated; until then the doc final + the round prints named» in the packet. Phone portrait · Premium light first. **The reference is the approved mockup, never the Lab.** The mockups' local skins (`.md2-plate`, `.m9-pan`, `.m8-inner`, `.m10-when`, doc final c «Estilos locais») are records only (MD-169): build with App tab tokens and elements. New tokens = Unity-ahead tokens with their MD ID (`ThemeTableImport.UnityAdds` + `design_review/unity_ahead_tokens.md`).
- **Merge rule (Dev 12 Dec, media.md «uma só folha», MD-311):** reuse and improve the skeleton that exists; merge duplicates into it; never a second version (MD-275, MD-279). Each packet's «Unity today» says «existe: <owner>» or «nada encontrado: <searches>» per piece.
- **Guide pieces on Media pages = DC's as built** (MD-275): `GuidePanelView`, `TsAvatarButton` + `AvatarSlots`, `TsMini` + `CardMiniFace`, `TsShowFrame` + `ShowTargetRegistry`, `TsDemoHand` + `DemoHandRule`, `TsReadAlong` + `ReadAlongBandRule`, `MascotPresence`. Guide drawings in the Media mockups are sketches.
- Tests = exactly the packet's list. CORE/FULL forbidden. EditMode filter: `test_names: ["TileStories.Editor.Tests.<Fixture>", ...]`; PlayMode: `test_names: ["TileStories.Tests.<Fixture>", ...]`. JSON arrays. Watcher on the Editor log, never `get_test_job` polling; copy `TestResults.xml` to the scratchpad after each run. New fixtures `[Category("Media")]` (Media assembly) or their domain's.
- Unity: one owner, one job; `EditorAutomation.Preflight()` before runs; ≥ 1.5 GB available; heavy lock `%TEMP%/ts_heavy.lock` around runs and captures; never chain TestRunnerApi; Unity open > 12 h → restart first. API you have not used before → `unity_reflect` (search → get_type → get_member) before writing it.
- Git: none (the Architect commits). End: LivingRoom scene open.
- Editor index: `TileStories/Assets/Framework/PoiEditor/EditorIndex.json` is the Architect's; the packet's «Index change» lines are applied by the Architect at the go, mirrored in `lab_src/EDITOR_INDEX.md` through `proj_guides/_6.1_Editor_Index/render_index.py`. A bound row needs `field` + `cell` + `options|range|source` and no drawer code (`EditorRowBindingTests` green); custom rows use `[EditorRow(id)]` on an `EditorPartContext` method (precedent `Wall/Editor/WorldRows.cs`).
- A new `app/design.json` app-wide pick goes into `AppComponentPicks` (`Services/Runtime/Data/AppDesignSettings.cs`, `components.*`); a page-template pick into the new `AppTemplatePicks templates` (MD-304); a new cue into `UiCueRule.Ids` + `UiCue.Defaults()` (`design.json › cues`); an effect into `EffectRoles` + the ThemeAsset roles (MD-315).

## 2. Names map (one owner each; every packet uses these names)
| Name | Kind | Path (Framework/…) | Assembly | Block |
|---|---|---|---|---|
| `TileStories.Media` | runtime assembly, level 7 in `AssemblyLevelTests` (MD-314) | `Media/Runtime/TileStories.Media.asmdef` | — | U-MD1 |
| `MediaRecord` + parts (`MediaChapter`, `MediaThenNow`, `MediaPart`, `MediaPanorama`, `MediaWorld`, `MediaSpot`, `MediaAnimation`) | one record per media item, `media/<id>.json` (family "media", built U-DC16) | `Media/Runtime/Data/MediaRecords.cs` (extended) | TileStories.Data (asmref) | U-MD1 |
| `PlaceMediaSet` | a place's set, `places/<id>.json › media` | `Media/Runtime/Data/MediaSets.cs` | TileStories.Data | U-MD1 |
| `AppMediaDocument`, `MediaKitDocument` | `app/media.json` (family `app.media`) · wall `media-kit.json` (family `media-kit`) (MD-313) | `Media/Runtime/Data/MediaKitData.cs` | TileStories.Data | U-MD1 |
| `MediaRegistrations` | registers `app.media`, `media-kit` (records stay in `WallRegistrations.Media`) | `Media/Runtime/MediaRegistrations.cs` | Media | U-MD1 |
| `IMediaPort` | Open/Close from below Media (Wall's On tap, Guide) | `Services/Runtime/Media/IMediaPort.cs` | Services | U-MD1 |
| `MediaService`, `MediaOrigin` | Open · Go · Back · Close to origin; one playback; events | `Media/Runtime/Service/` | Media | U-MD1 |
| `MediaSet`, `MediaState` | runtime contract `{subject, items[], stages, axis}`; session `{list, item, columns}` | `Media/Runtime/Service/` | Media | U-MD1 |
| `PlaceMediaSource`, `WallMediaSource` (+ Route, Zone planned) | subject → `MediaSet` (read, never copy) | `Media/Runtime/Sets/` | Media | U-MD1 |
| `PlaybackRule` | pure: one playback (was `CardSoundRule`, moved) | `Media/Runtime/Rules/PlaybackRule.cs` | Media | U-MD1 |
| `CarouselRule`, `MediaHighlightsRule`, `MediaDepthRule`, `MediaKindsRule` | pure | `Media/Runtime/Rules/` | Media | U-MD1 |
| `MediaKitRows` | Editor 1.2.12 · 3.1.8 · 5.1 | `Media/Editor/MediaKitRows.cs` | TileStories.Editor (asmref) | U-MD1 |
| `GlassRule` roles `--ts-glass-media`, `--ts-glass-stage`, `--ts-glass-tab` | App tab glass roles (MD-02, 252, 312) | `Services/Runtime/Ui/Theme/Rules/GlassRule.cs` | Services.Ui | U-MD2 |
| `TsField` button mode | Filter field (MD-168, 184) | `Services/Runtime/Ui/Components/Fields/TsField.cs` | Services.Ui | U-MD2 |
| `TsSegmented` Compact | MD-186, 264 | `…/Components/Controls/TsSegmented.cs` | Services.Ui | U-MD2 |
| `SubRowView` well, period keys, inner line | MD-148/166/167/185 | `…/Components/Nav/SubRowView.cs` | Services.Ui | U-MD2 |
| `TsListRow` expanded | MD-154 | `…/Components/Lists/TsListRow.cs` | Services.Ui | U-MD2 |
| `TsAnimatedIcon` | MD-137 | `…/Components/Icons/TsAnimatedIcon.cs` | Services.Ui | U-MD2 |
| `TsPictureLink` | MD-205 | `…/Components/Type/TsPictureLink.cs` | Services.Ui | U-MD2 |
| `TsCountdownPill` | MD-241 | `…/Components/Messages/TsCountdownPill.cs` | Services.Ui | U-MD2 |
| `CelebrateEffect`, `ConfettiRule` | effect role `celebrate` (MD-144, 315) | `Services/Runtime/Ui/Effects/Celebrate/` | Services.Ui | U-MD2 |
| `GestureMap` | pure: surface + gesture → action (MD-100, 307) | `Services/Runtime/Ui/Gestures/GestureMap.cs` | Services.Ui | U-MD2 |
| `FadeEdgeRule` | pure: which edge fades, how wide (MD-65, 170, 306) | `Services/LookKit/FadeEdgeRule.cs` (beside `Fade.cs`) | LookKit | U-MD2 |
| `PageView`, `PagePlace {Screen, World}` | the page template engine (= APP A7, one name, MD-226) | `Services/Runtime/Ui/Screens/` | Services.Ui | U-MD3 |
| `TsSheet` (one sheet) + `SheetStopRule` (moved) + `DockHeadRule` + `DockHeightRule` | the dock: head + height (Dev 12 Dec) | `…/Components/Surfaces/` | Services.Ui | U-MD3 |
| `TsItemBar`, `ItemBarRule` | MD-247 | `…/Components/Nav/` | Services.Ui | U-MD3 |
| `TsOrnament`, `OrnamentAnchorRule`, `CommandRowsRule` | button tab under the piece; anchors PieceBottom · DockHead (MD-251, 253, 256, 267) | `…/Components/Ornament/` | Services.Ui | U-MD3 |
| Media pages, players, world, card, help | `MediaGalleryPage`, `MediaItemPage`, `AnimatePage`, Playback, `MediaShowTargets` … | `Media/Runtime/Page/`, `Playback/`, `Show/` | Media | U-MD4..14 (2b) |
- Reused as built (DC/WC/FX, never copied): `UiEffects.OpenFromOrigin/CloseToOrigin` (FX), `UiCueService`/`UiCueRule`, `PinchRule` + `ScreenBandRule` (Services.Ui/Shared), `WallPanelView`/`WorldLayer`/`UiDocumentContent`/`EdgeGuideRule`/`WorldShowFrameRule`/`ChosenPlaceGuide` (Wall), `CardOnWallView` (grows into the World page host, MD-311), `RegionLookupRule`, `RegionDrawer`, `PictureLuminance`, `ButtonStateRule`, `TsVolume`/`VolumeRule`, `FadePainter`.
- Dependency arrows (asmdefs, checked 12 Dec): LookKit ← Services ← Services.Ui ← Data ← Wall ← WallTime ← Geo; **Media** ← {Card, Guide} ← AppShell. Media references Data, Services, Services.Ui, LookKit, Wall, WallTime (Geo only from U-MD13). Below Media, Wall and Guide reach it through `IMediaPort` (Services) set by the AppShell root. Card and Guide never reference each other.

## 3. Data layers (MD-32, MD-313; doc final f)
| Layer | Where | What |
|---|---|---|
| F framework | code constants | kit defaults: columns 2 · thin head 12/40/8 · breaks 400/280 · item bar Bottom · tab Tab · stage 30 % · media glass 40 % · snap 10 % · off 1 s/4 s · help 1×/visit, 2× ever; a missing file = these |
| A app | `app/media.json` (`AppMediaDocument`) | `gallery {subrow, single_opens, kinds_order[], filter_bar_look, periods {look, inner_open}, world_breaks[], collapse}` · `item {leaving}` · `animate {filter, view}`; only what the app changes |
| A app (other homes) | `app/design.json` | `components.*` (well, period keys, picture link, ornament placement), `templates.*` (sheet head, item bar, MD-304), `cues[]` (snapped); ThemeAsset effect role `celebrate`; `app/world.json` (snap, off wall, placing hints: WC) |
| P wall | `media-kit.json` (`MediaKitDocument`) | `set {items[]}` (the whole wall, 3.1.8) + `changes {…}` (empty = the App tab's) |
| P record | `media/<id>.json` (`MediaRecord`) | id, kind, file, caption, credit, depicts, chapters[], transcript(+by language), regions[], highlight, then_now, parts[], panorama, world, spot, about[], animation; one record, one home (MD-113) |
| P sets | `places/<id>.json › media {items[]}` · `zones/<id> › media, sound` (planned) · `routes/<id> › media` (planned) | record ids in the author's order; absent = implicit set (MD-302); a route reads, never copies |
| V visitor (session) | `MediaState {list, item, columns}`, `item_at`, `see_through[item]`, `dock.height[block]`, `place.last` (MD-301), `off_wall.note_dismissed[place]` | never saved unless said; playback position and chapter live in `MediaService` |

## 4. Editor index lines (proposed; applied by the Architect)
- **New 1.2.12 «Media kit»** (`app.design-system.media-kit`, owner media, scope app): parts General rules · Presentations (On the sheet · Over the camera · In the world · Small) · Gallery · Item page · Animation view · Stages · Gestures (read only, MD-316) · Who uses (read only). Moved here: 4.6 row `card.card-controls.picture-viewer-video-player` and 5.2 rows `library.media-looks.the-presentation`, `library.media-looks.picture-viewer`, `library.media-looks.the-video-player-s-options` (→ `moved` entries).
- **New 3.1.8 «The wall's media»** (`places.the-wall.the-wall-s-media`, owner media, scope wall; like 3.1.4 `places.the-wall.the-wall-s-time`): the wall's set + «This wall changes» (empty = 1.2.12).
- **5.1 All media:** record rows (U-MD1); unity column → `MediaRecord`, `MediaKitRows`, `RegionDrawer` (no «Media Library window»).
- **3.3.4 Media:** stays a view; unity column → `PlaceMediaSource` + `MediaKitRows` (no «Media Library window»).
- **1.2.8 Page templates:** unity column → «`PageView` + `PagePlace` in C# (Services/Runtime/Ui/Screens), templates Sheet page · Item page; no UXML, no ScriptableObject» (FX decision 2, APP plan item 8).
- **1.2.4 Components:** Filter field (Field › button mode), Segmented › Compact, Sub-row › Well look + Period keys, List row › Expanded, Picture link, Countdown pill, Item bar, Ornament (U-MD2/3). **1.2.3** UI icons › Animate (animated), Compose, Screen ‖ Wall. **1.2.5** Effects › Celebration. **1.2.1** Glass › Media glass · Stage glass · Tab glass.
- **2.5 / 1.2.11:** both named «In the world»; packets always write number + name.

## 5. The address (one example traced through the blocks)
`poi:paco/s:media/b:b_gal/m:m_paco_2/d:torreao` = the Ribeira Palace › Media section › its gallery › record `m_paco_2` › detail «tower».
- U-MD1: `m:` takes the record id (DC-241); `PlaceMediaSource` gives the set; `RegionLookupRule` (built) finds `d:` in `MediaRecord.regions`.
- U-MD3: `PageView` opens the Item page for `m_paco_2` in `PagePlace.Screen`; the Screen ‖ Wall switch moves it to `PagePlace.World` (same head, rows, bar).
- U-MD12 (2b): `MediaShowTargets` registers `m:`/`p:` in `ShowTargetRegistry` (the empty point U-DC15 left).

## 6. ID → packet
In `../U-MD_media_plano.md` › «Rastreio» (one table, verified by script: every MD ID has one home).

## LY-MD notes (looks + formats round, parallel)
- Skin parts compare their prints with the LY-MD prints screen by screen once validated (MD-278: every page header shows the Screen ‖ Wall switch; several doc-final prints lost it).

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- §2 names map additions (U-MD1a): `MediaView`, `MediaPoint`, `MediaPart`, `MediaTour`, `MediaModel`, `MediaPanorama`, `MediaSpot`, `MediaPreview`, `MediaKitSettings`, `MediaKitDefaults` (all `Media/Runtime/Data/`, TileStories.Data). Dates = WallTime `TimeTag` lists (MD-348).
- §3 record line now: id, kind, file, name, alt, caption, credit, when, highlight, focus, length, chapters, transcript(+by language), audio_picture, picture, then_now, preview, spot, world, about, regions, model, panorama, animation (U-MD1a_go.md).
- Live ledger: `_ledger.md` (status per block, names, open points).

## Update 13 Dec · MD-F
- Final plan: `proj_guides/domains/media/_media.md` (31 screens, 4 dimensions, flows, blocks; `U-MD_media_plano.md` = pointer). Canonical prints: `proj_guides/domains/media/screens/` + `screens.json`; every packet's look reference points there (MD-565).
- Open: the Guide's Mini on Média pages = the card rule (bar stays, Mini on top), MD-566 [!]; gallery has no path, item path from level 3 (MD-567); md-30 new print before U-MD13 (MD-568).
