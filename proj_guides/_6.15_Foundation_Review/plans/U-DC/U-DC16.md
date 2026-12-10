# U-DC16 · The author's details: named regions of a picture · M · engine only (Editor drawer; no LY2 gate)
Shared rules + names + the traced example: `_README.md`. Needs U-DC15 (`ShowTarget`, `CardShowTargets`, `TsShowFrame`). Schema owner = Media (DC-212): this block builds only the slice of the media record the guide needs.

## Goal
The author draws a detail of a picture once and names it; tours, the live guide, Media's numbered points (MD-43) and hotspots all use it. A tour step's words name it (`cues[] {at, target}`): when the reading reaches the word, the frame lands on the detail.
**Done =** prints of the region drawer (POI Editor, dark skin, default width + 620 pt) and of a step whose 3 words each put the frame on its region; `MediaRegionsDataTests`, `CueTargetTests`, `RegionDrawerTests`, `CueFrameSceneTests` green in the copied XML.

## Decisions (verbatim)
- [x] DC-212 · Pormenores do autor no registo de média `regions[] {id, nome por língua, rect 0-1}` (visita, guia ao vivo, MD-43, hotspots); Editor 5.1 › Details (desenhador), 3.3.7 escolhe da lista; muda DC-182 para `cues[] {at, target}` · rec. · esquema = Média · DC7 · aceite 10 dez
- [x] DC-182 · Dados: `places/<id>.json › tour.steps[].cues[] {at, region}` novo no Unity; `show_media` passa de ponto a `region` (ponto como recurso); `app/guide.json › focus.into_pictures`, `mascot.on_card{premium, playful}` · rec. · DC5 · aceite 10 dez
- [x] DC-181 · Editor: zero cliques novos; 7.2 Focus › Into pictures = «Corners, zoom when small» (omissão) · Corners · Ring; 7.1.4 «On the card» célula por Estilo (Walks out · Looks from the Mini); regiões = as do 3.3.7 Guide script › Spots it names (o `show_media` escolhe pelo nome); Unity precisa do desenhador de região no POI Editor · rec. · DC5 · aceite 10 dez
- Depends on (U-DC15): 
- [x] DC-211 · Alvos endereçáveis: caminho `poi:<id>/s:<família>/b:<bloco>/m:<item>/d:<pormenor>` (+ `r:` `p:` `w:` `@x,y,w,h`); `ShowTargetRegistry` em Services, cada domínio regista o resolvedor do seu prefixo; o nó dá nome, retângulo/quadrilátero ao vivo, pormenores e Reach; ids são chaves · rec. · ⚠ entre domínios, OK dele · DC7 · aceite 10 dez
- [x] DC-196 · Zoom: os cantos mantêm a forma do pormenor; um só fator = mín(0,8·L/l, 0,8·A/a, 4); «pequeno» = < 1/3 nos dois lados ou lado menor < 60 pt; os cantos seguem o pormenor (muda DC-174) · rec. · DC6 · aceite 10 dez

## The minimum, decided here (brief: «decide and justify the minimum»)
- Unity has no media record and no 5.1 All media window (index 5.1: block M2, "MediaRecord, MediaLibrary"), and no 3.3.7 step editor (block M5 GuideTour). A picture is today an `asset` path on a block field or item (`Card/Runtime/Data/CardConfigData.cs` `BlockFieldValue.asset`, `BlockItemFieldValue.asset`).
- So this block adds only: (1) the media record **file and its `regions[]`**, with the fields DC-34 already fixed (`id`, `kind`, `file`) and nothing else of Media's; (2) the **region drawer as one reusable Editor control**, hosted now on the picture where the Unity author meets it (3.3.6 Card content › a picture field's foldout › «Details»), and later by 5.1 (Media) with no change; (3) `GuideStep.cues[]` + its runtime; the 3.3.7 «Spots it names» pick control (`RegionPicker`) is built and tested here but hosted by the 3.3.7 steps editor when M5 builds it (until then cues are written in `places/<id>.json`).
- Why not wait for Media: U-DC17/20 and the agent need named details now; the slice is the decided shape, so Media extends it, never migrates it. Why not store regions on the step (the Lab's `cues[].region`): DC-212 moved them to the picture (one drawing, every client).
- Question for the developer (recommendation taken): the drawer's temporary host 3.3.6 › picture › Details (recommended) vs no drawer until 5.1 exists.

## See first
- DC3 doc › DC7 §2 diagram «O autor (visitas, demos)» (draw the detail on the picture, name it; the step picks it: `cue {at, target}`; zero clicks when details exist), DC7 «No Editor» (3.3.7 Spots it names: pick a picture's detail (names) + ▶; 5.1 a picture › Details: draw a region, its name per language, ▶), DC5 «No Editor» (the drawer: press and release, 2 clicks, as in the Lab).
- `dc3/g6_zoom_shapes.jpg` (what a named detail looks like when shown: square, vertical, horizontal).
- Editor look: the existing POI Editor rows (dark skin); no LY2 gate (Editor, not phone).

## Lab source to port
- `guide/focus.js` demo step "g3" (:13-15): three cues with `region` [x, y, w, h] as fractions of the natural picture: palace `[.2,.42,.8,.2]`, tower `[0,.2,.25,.42]`, fountain `[.34,.5,.34,.34]`; a cue fires when the reading head reaches the first word that starts with `at` (`cueIndex`, :19).
- `guide/focus.js` Editor bits (:116-119): click-and-drag draws a region, clamped 0-1, minimum size 0.04, rounded to 3 decimals; the «Spots it names» rows.

## Unity today
- Exists, change: `Guide/Runtime/Data/GuideScript.cs` (`GuideStep`: add `public List<GuideCue> cues = new()`; new `[Serializable] class GuideCue { [Scoped(ScopeKind.Words)] public List<ScopeCell> at = new(); public string target = ""; }` — `at` = the word that fires it, one cell per language (EN and PT name their own word, as `on_wall_word`); `Guide/Runtime/Tour/TourRunner.cs` (fires a cue when `ReadAlongRule` passes its word → runs action `show {target}` with `says` = the line); `Card/Runtime/Show/CardShowTargets.cs` (U-DC15: `d:<id>` now resolves through the picture's media record regions; `Details` lists them).
- New data types (TileStories.Data assembly, namespace `TileStories.Data`): `Media/Runtime/Data/MediaRecords.cs` — `MediaRecord {string id; string kind = "picture"; string file; List<MediaRegion> regions}`, `MediaRegion {string id; [Scoped(ScopeKind.Words)] List<ScopeCell> name; float[] rect /* x,y,w,h 0-1 */}`; new folder `Framework/Media/Runtime/Data/` (Unity has no Media domain yet; this slice is its first file, Media extends it) with `Media.Runtime.Data.asmref` → TileStories.Data (as `Card/Runtime/Data/Card.Runtime.Data.asmref`).
- New file family, one file per record (the zones pattern): `Wall/Runtime/WallData/WallRegistrations.cs` gains `public static readonly WallItemsFamily<MediaRecord> Media = new WallItemsFamily<MediaRecord>("media", "media", 1, Owner, WallDocumentScope.Wall, r => r.id);` + its line in `Register`; a missing folder = no records.
- New rule: `Card/Runtime/Rules/Show/RegionLookupRule.cs` (pure: picture file → record → region by id; missing → «x (missing)»); in the Card because its one reader is the Card resolver (the data assembly holds no rules); Media takes it when it builds its own resolver.
- New Editor: `PoiEditor/Editor/Places/RegionDrawer.cs` (IMGUI control: the picture's preview, drag = new rect (min .04, 3 decimals), handles to move/resize, a name field per language, red delete, ▶ = the frame on the Game view), `PoiEditor/Editor/Places/RegionPicker.cs` (a dropdown of the place's named details, names never ids, «x (missing)»; ▶). Host: `PoiEditor/Editor/Places/POIEditorToolWindow.CardContent.cs` (a picture field's foldout gains «Details»).

## Data
- P (new): `Apps/LivingRoom/Data/media/<record id>.json`, e.g. `media/m_paco_1.json`:
  `{"id":"m_paco_1","kind":"picture","file":"paco/ribeira_1662.jpg","regions":[{"id":"torreao","name":[{"key":"en","value":"the tower"},{"key":"pt","value":"o torreão"}],"rect":[0,0.2,0.25,0.42]}]}` (the items family adds its own format/version header as `zones/` does). A record is created the first time a picture gets a region (`id` = `m_<place>_<n>`, never reused); `file` = the block field's `asset` path (the match key until Media moves blocks to record ids).
- P (changed): `places/<id>.json › tour.steps[].cues[]`: `{"at":[{"key":"en","value":"tower"},{"key":"pt","value":"torreão"}],"target":"poi:paco/b:b_gal/m:2/d:torreao"}`. No migration (no Unity place has cues today; the Lab's `cues[].region` maps to a region on the step's picture when content is ported).
- Readers: `CardShowTargets` (`d:`), `TourRunner` (cues), the 7.5 table (U-DC15), Media later (MD-43, hotspots). Layer: P. V: none.

## Editor
- 3.3.6 Card › a block › a picture field › new foldout «Details» (id `places.a-poi.card.picture-details`): the drawer; help: "Draw the parts of this picture the guide can show: drag a box on it, name it in each language. A tour step and the live guide pick them by name; the guide frames them and zooms in when they are small." Edit in place (each detail a row of the foldout: name cells, rect read-only numbers, ▶, red delete with no popup: Undo restores it).
- 3.3.7 Guide script › The steps › a step › «Spots it names» (id `places.a-poi.guide-script.spots-it-names`, `field: tour.steps[].cues`): a list of {the word (cells), the detail (`RegionPicker`)} — hosted when M5 builds the steps editor; registered in the index now with `status: decided`, `block: U-DC16 (control) · M5 (host)`.
- 5.1 All media › a picture › Details: the same drawer when Media builds 5.1 (index note only).
- Popups: none (delete = Undo). Words: names, never ids; a deleted region = «tower (missing)» in a picker.
- Index change: the 2 new ids + 5.1 note; EDITOR_INDEX.md regenerated.

## Steps
1. Spike (first, ≤ 1.5 h): IMGUI rect drawing over the picture preview in the POI Editor (`GUI.DrawTexture` + `Event` drag) in a scratch window; stop and report if the preview is not reachable.
2. Engine: `MediaRecords` + family + `RegionLookupRule` + tests; `GuideCue` + `TourRunner` cue firing + tests.
3. `CardShowTargets` `d:` + `Details`.
4. Editor: `RegionDrawer` in 3.3.6 › picture › Details; `RegionPicker` (tested standalone).
5. Visual walk → tests.

## Visual walk
1. POI Editor (dark), 3.3.6 › a picture › Details at default width and 620 pt: the picture fills the row width, drawn regions outlined, names beside, nothing clipped? [yes/no]
2. Drag a box: min size .04 enforced, numbers rounded to 3 decimals, one Undo step removes it? [yes/no ×2]
3. ▶ on a region: the Game view shows the card picture with the corners on that region (zoom if small)? [yes/no]
4. A tour step with 3 cues (palace · tower · fountain on a test picture): each word puts the frame on its region in order (3-frame strip)? [yes/no]
5. A cue whose region was deleted: the picker shows «tower (missing)»; at runtime nothing is framed and a warning names it? [yes/no]

## Tests (feature tier)
- EditMode (new): `MediaRegionsDataTests` (round-trip JSON; rect clamped 0-1, min .04; names per language; ids never reused), `CueTargetTests` (word → target per language; a deleted target = warning «x (missing)», no throw), `RegionLookupRuleTests`; Editor real-window `RegionDrawerTests` (drag draws, name edits, Undo, save writes `media/<place>.json` — `Temp/` files, `PoiEditorWindowHost`, events sent with `PaintNow` between, one tick per gesture). Changed: `TourRunnerTests` (cues fire once each, in order), `ShowTargetRegistryTests` (`d:` resolves).
- PlayMode (new): `CueFrameSceneTests` (a fixture place: one picture, 3 regions, a written step with 3 cues; each word frames its region).
- Guards: `ScopedCellsGuardTests`, `WordCellsGuardTests`, `DataInertTests`, `DomainCategoryGuardTests`, `DomainShapeTests` (the new Media folder), `EditorRowBindingTests`, `MessagesNameRowsNotKeysTests`.
- Filters: EditMode `test_names: ["TileStories.Editor.Tests.MediaRegionsDataTests","TileStories.Editor.Tests.CueTargetTests","TileStories.Editor.Tests.RegionLookupRuleTests","TileStories.Editor.Tests.RegionDrawerTests","TileStories.Editor.Tests.TourRunnerTests","TileStories.Editor.Tests.ShowTargetRegistryTests","TileStories.Editor.Tests.ScopedCellsGuardTests","TileStories.Editor.Tests.WordCellsGuardTests","TileStories.Editor.Tests.DataInertTests","TileStories.Editor.Tests.DomainCategoryGuardTests","TileStories.Editor.Tests.DomainShapeTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.MessagesNameRowsNotKeysTests"]`; PlayMode `test_names: ["TileStories.Tests.CueFrameSceneTests"]`.

## Risks / traps
- The drawer is the most expensive Editor piece: step 1 spike; IMGUI gestures in one editor tick (skill `unity-playmode-fixture`).
- A new domain folder (`Framework/Media`) may trip `DomainShapeTests`/`DomainCategoryGuardTests`: read them first; register the folder the way they expect (the Media domain owns it; say so in the folder's README line).
- Words cells: `[Scoped(ScopeKind.Words)]` lists only (`ScopedCellsGuardTests`).
- `file` matching by path breaks if a picture is renamed: the Editor rename path must update the record (check `AssetPaths/` helpers) or warn.
- Driving the Editor via `execute_code`: `EditorAutomation.Begin("mcp")`, clear the notice queue before `End()`.

## Out of scope
- 5.1 All media, the rest of the media record (caption, credit, chapters…), Media's points and hotspots (MD). The 3.3.7 steps editor (M5). Lab changes.

## Report
round-close + ID checklist + the minimum's question + visual-walk table + Editor captures `TestEvidence/U-DC16/` + XML.
