# U-MD8a · 3D e 360, the engine: entry views, parts, the tour, 360 groups and paths, the view cone, one equirect maths, the 5.1 rows · M · engine (no skin)
Brief for one worker round (**Sonnet**: pure rules on record fields that exist since U-MD1a, Card converters, Editor rows on built patterns).

Read it whole first. Then read:
- `U-MD8.md` (the packet, with «Update 12 Dec» and «Update 12 Dec (4)»: binding where they differ);
- `_ledger.md`;
- `proj_guides/domains/media/arquivo/decisions.md`: the lines below and MD-466..474 (this round's).

Worker rules: `__AI_worker.md`. Skills, at STEP 1: `editor-rows`, `visual-check` (Editor rows only), `unity-playmode-fixture` (the rows' real-click tests), `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Media --focus Runtime/Rules Runtime/Data Editor`;
- `python tools/ctx.py Card --focus Runtime/Rules/Preview Runtime/Blocks/Media`;
- `python tools/ctx.py WallTime --focus Editor Runtime/Rules/When`.

Never a bare `ctx.py Media`; never raise a cap.

## Goal
Everything a 3D or 360 item decides, as pure rules on its record, before the stage is skinned:
- **Entry view:** one `MediaView` for 3D and 360 (MD-350), read into the Card's turntable and panorama states; double tap returns to it (MD-307).
- **Parts (3D):** which part a node belongs to, the parts painted when Parts is on, a tap = the part's text and what it opens (MD-48, MD-332).
- **Tour (3D):** the stops in order with their view, text and target (MD-332, MD-351).
- **360 views:** the views of one group in order («{group} · n of count» as data, MD-331); a point that opens another view of the same group is a path (MD-405); the mini-plan's view cone (MD-14).
- **One equirect maths** (MD-458): Card's `EquirectRule` delegates to Media's.
- **5.1 rows:** the 3D and 360 fields become editable (they are read-only lines today).

**No skin:** no stage, no overlay paint, no gyro button, no Step in, no mini-plan drawing, no tap thresholds, no 1.2.12 «3D stage» row (U-MD8b, after LY-MD/MD18). **No item-page buttons** (U-MD6a, after MD18).

**Done =**
- **Rules:** `MediaViewRule`, `PartsOverlayRule`, `ModelTourRule`, `PanoramaGroupRule`, `PanoramaPlanRule` with fixtures; `RulePurityTests` green.
- **Card:** `TurntableRule.From(MediaView)`, `PanoramaViewRule.From(MediaView)`; `EquirectRule` delegates; every existing Card preview test passes **unchanged**.
- **Entry view, one home:** the panorama block reads its record's `panorama.entry_view` when set, else `start_heading`; `MediaRecordsMove.Plan` lists the move (dry run); LivingRoom data unchanged.
- **Editor:** the 5.1 3D and 360 rows editable, one real-click test per control, dark-skin prints at default width and 620 pt.
- **Checks:** LivingRoom `Data/` is clean after an Editor load and save; the planted break was seen red once.

## Decisions (verbatim; tick each in the plan: applied / later block / [!])
- [ ] MD-12 · 3D sobre a câmara; Rooms (dollhouse, pisos) → 360 da divisão com voo + fade · rec. · Dev 09 dez · → em parte substituída por MD-48, MD-56 (Partes em vez de divisões)
- [ ] MD-14 · 360 em janela + giroscópio + mini-planta com cone + hotspots; Step in; planeta pequeno Off · rec.
- [ ] MD-48 · 3D «Partes» flexíveis (torres, entrada, claustro, telhado; numa praça = edifícios), nunca «quartos» fixos: sobreposição/filtro dentro da página do 3D que pinta cada parte de uma cor; tocar = descrição; uma parte pode abrir como modelo próprio · Dev 09 dez · MD2 (muda MD-12)
- [ ] MD-56 · 3D `parts[] {nodes, color, text, opens}` e `versions[] {kind, ref}` substituem `rooms[]` e Through time; o 360 de uma divisão passa a ponto ou parte · rec. · MD5 · → em parte substituída por MD-80 (sai versions[])
- [ ] MD-80 · «Versions» do 3D funde-se nas Animações (chip «Animations» = a página filtrada ao modelo); «afastar para a cidade» vira ligação no painel; o jogo fica em Jogos; sai `model_3d.versions[]` · rec. · MD6
- [ ] MD-132 · 3D e 360 «quase sempre um só»: não muda a estrutura; abrem como os outros, na vista de entrada do autor; a única diferença: arrastar na média roda/olha (não passa ao seguinte), por isso muda-se de item pelo carrossel · nada novo no Editor/dados (vista de entrada já no registo) · rec. · MD9 (comentário 7; esclarece MD-109)
- [ ] MD-252 · 3D na página do ecrã (comentário 6): o modelo sobre um palco transparente a 30 % (papel 30 %, a câmara vê-se), não uma caixa sólida; a placa dos comandos fica a 82 % · Editor 1.2.1 Tokens › Glass › Stage glass (30 %, novo token `--ts-glass-stage`) · 1.2.12 Media kit › Item page › 3D stage (See-through (default) · Solid) · rec. · MD15 (comentário 6)
- [ ] MD-307 · Linhas do `GestureMap` (afina MD-60, MD-100): duplo toque = 1× ↔ 2× na foto e vista inicial no 3D/360; deslizar para cima abre o painel; voltar do sistema = um nível; pinça = colunas na grelha, zoom na média, tamanho do 3D no mundo (MD-280) · rec. · U-MD packets (colheita R3/R4·3, m6_gest, m7_g_edge) · U-MD2
- [ ] MD-331 · 360°: `panorama` = uma vista: `name` (ex. «The tiled room», «From the viewpoint», «North corner»), `group` opcional (rótulo livre do autor: «Upper floor», «North side»; vazio = sem grupo), `order`, `spot` opcional (onde foi tirada: na parede, num nó do modelo ou lat/lon), `when` opcional (Tempo), `links {to, yaw, pitch}` (ir para outra vista), `points {yaw, pitch, name, text, opens}` (pontos numerados). Rótulo ao visitante «{group} · {n} of {count}» com a palavra da app «views», nunca «rooms»; sai `room`/`floor` do plano U-MD1 · rec. · Architect · U-MD1
- [ ] MD-332 · 3D: `parts {id, name, nodes[], color, text, opens, depicts, when}` sem tipos fixos (torre, portal, claustro, telhado ou edifícios de uma praça); `when` usa o Tempo (TimeStop/era, MD-327), nunca texto livre; `opens` pode abrir outra média (a parte como modelo próprio). No modelo: `entry_view` (a vista de entrada/por defeito), `size_m` opcional (tamanho real, para pousar no mundo à escala), `stands` («ground» | «wall» | «float», defeito ground), `tour {stops: part ou vista}` · rec. · Architect · U-MD1
- [ ] MD-345 · 360° «Turn with the phone»: ícone com setas de rotação do telemóvel; com rótulo ao lado quando há espaço, só ícone quando não · dev 12 dez · LY-MD 2b + U-MD6
- [ ] MD-350 · Vista de entrada = um só tipo `MediaView {yaw, pitch, zoom}` para 3D e 360 (`model.entry_view`, `panorama.entry_view`), também nas paragens do Tour; o `start_heading` do bloco panorama_360 passa ao registo no U-MD8 (movimento único, uma casa) · rec. · líder Média (colheita MD-132, R1 12_360) · U-MD1a/U-MD8
- [ ] MD-351 · Pontos = um só tipo `MediaPoint {id, name, text, opens, yaw, pitch, part, at[]}`: no 360 por yaw/pitch, no 3D numa parte ou num ponto `at` (a «média dentro do modelo» do DC-30/34 entra aqui); `id` dá o endereço `p:<id>` (ShowTarget Point, dono Média); `opens` = um caminho ShowTarget (`m:<id>`, `b:<bloco>`, `poi:<id>`), como o `opens` das partes; Tour do modelo `tour.stops[] {part, point, view}` · rec. · líder Média (colheita DC-30, DC-34, MD-43) · U-MD1a/U-MD8
- [ ] MD-356 · Campos por tipo agrupados no registo: `model {entry_view, size_m, stands, parts[], points[], tour}`, `panorama {name, group, order, entry_view, north, links[], points[]}`, `animation {base, owner, preset, styles[], loops}`, `then_now {now}`; `stands` = a pose do próprio modelo, `world.verb` = para onde vai (os dois ficam); o `about` de uma animação = o `about` do registo (uma casa) · rec. · líder Média · U-MD1a
- [ ] MD-405 · Marcador = novo elemento da tab App «Point marker» (1.2.4) = o pino do bloco hotspot promovido: disco numerado na cor da Secção, anel branco, alvo 44 pt; com link = o distintivo (seta do `HotspotPinRule`); escolhido = anel accent; igual na foto, vídeo (no seu momento), 360, 3D e parede; 360 → 360 do mesmo grupo = forma caminho (seta + nome) automática · rec. · MD17
- [ ] MD-415 · GestureMap (MD-383): uma linha «tocar num ponto» por superfície + vídeo (pausa + rótulo), áudio (marca na barra), peça na parede; no 3D/360 um toque = pouco movimento e curto (o resto é arrastar; limiares a medir no U-MD8) · rec. · MD17
- [ ] MD-424 · Dados do ponto (afina MD-403): `rect` float[4] (x, y, w, h 0-1, `RegionRectRule`), `time` float[] ([] nenhum · [t] momento · [de, até] intervalo, segundos); `MediaRegion` = subclasse vazia de `MediaPoint` (mesmas chaves JSON; ganha text, opens, time… escritos só quando postos); `MediaLink` fica só de leitura (nenhum ficheiro tem um); os pontos de um registo = `regions` ∪ `panorama.points` ∪ `model.points` (`MediaPointRule.All`); prefixo pela casa: regiões → d:, pontos do 360/3D → p: · rec. · líder Média · U-MD16a
- [ ] MD-458 · A matemática equirectangular dos pontos 360 vive em `MediaPointRule.DirectionOf(uv)` e `UvOf(yaw, pitch)` (estáticos puros, yaw = (x−0,5)·360, pitch = (0,5−y)·180, 1 decimal). **Num bloco posterior o `EquirectRule` do Card passa a delegar nestes dois, para não haver duas cópias; o Card não é tocado agora** · Arquiteto (12 dez) · U-MD16b
- [ ] MD-466..474 (this round, in `media.md`): copy them here from the file when you start; they are the lead's answers in «How the lines land».
- [ ] Dev 12 Dec (binding): «completeness over speed · see what exists, no duplicates; merge duplicates · same skeletons screen ↔ world and across domains · data fields are a framework (a palace, a square, a viewpoint, a statue, a bridge, a factory) · dates from WallTime · dark-skin Editor prints».
- [ ] Architect 12 Dec: MD18 (running) reshapes the item page's button rows: nothing here names a button or a row.

### How the lines land here (the plan repeats this with [x] per ID)
- **Applied (engine + Editor):**
  - MD-350 / 132 / 307 → `MediaViewRule` + the Card converters (MD-467), the one home of the 360 entry view (MD-468);
  - MD-48 / 56 (live part) / 332 → `PartsOverlayRule` (MD-469) + 5.1 parts rows;
  - MD-332 / 351 → `ModelTourRule` (MD-470) + 5.1 tour rows;
  - MD-331 / 405 (data part) → `PanoramaGroupRule` (MD-471) + 5.1 360 rows;
  - MD-14 (cone maths) → `PanoramaPlanRule.Cone` (MD-472);
  - MD-458 → `EquirectRule` delegates (MD-473);
  - MD-356 (`stands`, `size_m`) → 5.1 rows (MD-474).
- **Later (U-MD8b skin):** MD-12/14/48/252 stage, overlay paint, part colour palette, Tour beat with the guide (DC show pieces), gyro toggle (MD-345 icon), Step in, mini-plan drawing, MD-405 path shape, MD-415 tap thresholds, the `start_heading` move's Apply and the block field's removal.
- **Elsewhere:** MD-80 («Animations» of the model = U-MD9; «zoom out to the city» = U-MD13), U-MD10 (3D in the world: `size_m`, `stands`).
- **[!] resolved (lead):** Card's `EquirectRule` reads v bottom-to-top and full precision; `MediaPointRule.DirectionOf` reads y top-to-bottom and rounds to 1 decimal. Delegating as is would change Card's numbers → Media gets the unrounded core `Angles(uv)`; `DirectionOf` rounds it; `EquirectRule` calls `Angles` with y = 1 − v (MD-473).

## What exists (read before planning; «existe: <owner>» / «nada encontrado: <searches>»)
| Step | Finding |
|---|---|
| Record fields | existe: `Media/Runtime/Data/MediaKinds.cs`: `MediaView {yaw, pitch, zoom}` (:96); `MediaPart {id, name, nodes[], color, text, opens, when}` (:129); `MediaTourStop {part, point, view}`, `MediaTour {stops}` (:144-154); `MediaModel {entry_view, size_m, stands, parts, points, tour}` (:159); `MediaLink {to, yaw, pitch}` (:172, read only, MD-424); `MediaPanorama {name, group, order, entry_view, north, links, points}` (:182). Record `spot`, `when`. **`plan {file, box}`: nada encontrado** (not in U-MD1a, by decision). |
| Points | existe: `MediaPointRule` (`All`, `Find`, `Where`, `Links`, `DirectionOf(uv)` rounded + `UvOf(yaw, pitch)`, :70-73; y top-to-bottom). The 5.1 «Points & links» row (U-MD16b) already edits 3D/360 points: not repeated here. |
| Card preview | existe: `Card/Runtime/Rules/Preview/`: `TurntableRule` (`TurntableState Start (0, 0, 1, 0)`, zoom 1-3, pitch ±80, `Drag`, `Pinch`, `Idle`), `PanoramaViewRule` (`PanoramaViewState Start (0, 0, DefaultFov 70)`, fov 40-100, pitch ±85, `Drag`, `Pinch`, `Gyro`), `PanoramaGyroRule`, `EquirectRule` (`DirectionOf(u, v)` → Vector3, `UvOf(Vector3)`, v bottom-to-top, full precision), `ModelFitRule`, `PanoramaSphereRule`. Block views `PanoramaBlockView.cs:47` (`StartHeading` from the field), `ModelTurntableBlockView`. Block field `BuiltInBlocks.Panorama360StartHeadingField = "start_heading"` (`BuiltInBlocks.Media.cs:89`, 0-360). **`From(MediaView)` converters: nada encontrado.** |
| Data in use | existe: LivingRoom `Apps/LivingRoom/Data/places/lamp.json` has a panorama block with `start_heading`; `lamp.json`, `lamp_residential.json`, `painting.json` hold 3D/360 blocks. No `media.json` records. |
| Move | existe: `Media/Editor/MediaRecordsMove.cs` (`Plan(documents)` dry run, `Apply`; precedent for a one-time block → record move, MD-303). |
| Record lookup | existe: `RegionLookupRule.RecordOf(media, file)`, `Key(file)`. |
| 5.1 rows | existe: `Media/Editor/MediaRecordRows.cs` `[EditorRow(P + "model")]` and `[EditorRow(P + "panorama")]`: passive lines «(its editor comes with the 3D page, U-MD7)» / «(… 360 page, U-MD8)»; index rows `library.all-media.model` (:12874), `.panorama` (:12885), kind passive. Patterns: `EditorRowDrawers.WordCell` (words per language), `Inherit.Number` / number cells, `MediaKitRows.Choice`, `RegionPicker.Targets` + `ShowOnGameView` (U-MD16b, the Opens picker), `WallTime/Editor/TimeTagPicker.Draw(time, lang, audience, label, when, help)` (a `when` by stop, year/span or moment). |
| Node names | **nada encontrado:** a helper listing a model file's node names (`grep -rn "GetComponentsInChildren<Transform>\|NodeNames" Framework/PoiEditor/Editor Framework/Card/Editor`). |
| Colour picker | **nada encontrado:** a colour-role/token picker for content (`grep -rn "Role.*Picker\|ColorRoles" Framework`; `Services/Editor/Design/DesignRows.cs` picks themes and knobs, not content colours). → automatic slot now, picker with the palette in U-MD8b (MD-469). |
| New names | nada encontrado: `class (MediaViewRule|PartsOverlayRule|ModelTourRule|PanoramaGroupRule|PanoramaPlanRule)` under `Framework/**`. |

## Files
**Change:**
- `Media/Runtime/Rules/MediaPointRule.cs`: `public static (float Yaw, float Pitch) Angles(Vector2 uv)` (unrounded, y top-to-bottom); `DirectionOf` = `Angles` rounded to 1 decimal (results unchanged).
- `Card/Runtime/Rules/Preview/EquirectRule.cs`: `DirectionOf(u, v)` builds its vector from `MediaPointRule.Angles(new Vector2(u, 1 − v))`; `UvOf(direction)` computes yaw/pitch from the vector and returns `MediaPointRule.UvOf(yaw, pitch)` with y flipped back. One convention, two readers (MD-473).
- `Card/Runtime/Rules/Preview/TurntableRule.cs`: `From(MediaView v)` → `TurntableState(yaw, pitch, zoom clamped 1-3 (0 = 1), spin 0)`.
- `Card/Runtime/Rules/Preview/PanoramaViewRule.cs`: `From(MediaView v, float northDeg = 0)` → `PanoramaViewState(yaw, pitch, fov = DefaultFov / zoom clamped 40-100 (0 = DefaultFov))`.
- `Card/Runtime/Blocks/Media/PanoramaBlockView.cs`: the start view = the record's `panorama.entry_view` through `MediaViewRule.EntryOf` when the file has a record with a set view, else today's `start_heading` (MD-468).
- `Media/Editor/MediaRecordsMove.cs`: `Plan` also lists each panorama block's `start_heading` → its record's `panorama.entry_view.yaw` (making the record when none); `Apply` is not called this round.
- `Media/Editor/MediaRecordRows.cs`: the `model` and `panorama` rows become groups of editable rows (MD-474, below); `Serves` keeps their kinds.
- `PoiEditor/EditorIndex.json` (owner media, part `ml:all`, block U-MD8a, mark «MD-331/332/350/356, U-MD8a»): `library.all-media.model` and `.panorama` become groups with the rows below (kind row, data paths `D.media[].model.*` / `.panorama.*`); then `render_index.py`.

**Create:**
- `Media/Runtime/Rules/MediaViewRule.cs` (pure): `IsSet(MediaView v)` (any of yaw, pitch, zoom ≠ 0); `EntryOf(MediaRecord r)` → the model's or panorama's `entry_view`, else null; `Zoom(v)` (0 = 1).
- `Media/Runtime/Rules/PartsOverlayRule.cs` (pure):
  - `PartOf(parts, nodePath)` → the first part whose `nodes` holds the node or one of its ancestors (`nodePath` = names root → node);
  - `Painted(parts, on)` → (part, colour key, slot): `color` when set, else an automatic slot by order (`slot = index`); off = none;
  - `Tap(part)` → (id, text, opens) ("" opens = text only); `Opens(part)` through the same show paths as points.
- `Media/Runtime/Rules/ModelTourRule.cs` (pure): `Stops(model)` → each `tour.stops` entry, or (no stops) the model's points in order (MD-351: the «media inside» points); per stop: view (`stop.view` when set, else the point's part/`at` has none → the entry view), text (the part's or point's), target (`p:<point>` or the part id); `Next(stops, i, step)` clamped; `HasTour(model)`.
- `Media/Runtime/Rules/PanoramaGroupRule.cs` (pure): `Views(set, record)` → the set's panoramas with the same group (author cell, `WordAt.Author`), by `order`, then set order; `Label(set, record)` → (group, n, count) or null when the group is empty (the words «views» are 8.2's, U-MD8b); `IsPath(point, set, record)` → the point opens `m:<id>` of another view in the same group (MD-405 data part).
- `Media/Runtime/Rules/PanoramaPlanRule.cs` (pure): `Cone(northDeg, yawDeg, fovDeg)` → (from, to) bearings from the wall's north, wrapped 0-360.
- `Media/Editor/ModelNodes.cs`: `Names(GameObject model)` → node paths (root → leaf, the Transform hierarchy), for the parts' node picker.
- **Tests** (`Media/Tests/EditMode/`): `MediaViewRuleTests`, `PartsOverlayRuleTests`, `ModelTourRuleTests`, `PanoramaGroupRuleTests`, `PanoramaPlanRuleTests`, `MediaModelPanoramaRowsTests` (real click); `MediaRecordsMoveTests` (+ the start_heading plan); `MediaPointRuleTests` (+ `Angles`). Card: `TurntableRule` / `PanoramaViewRule` `From` cases in their existing test classes.

**5.1 rows (MD-474), each a field of the record, names never ids:**
- **360:** Name (words), Group (words; help «A free label that groups views: Upper floor, North side. Empty: no group»), Order (number), Entry view (yaw · pitch · zoom), North (degrees).
- **3D:** Entry view (yaw · pitch · zoom), Real size (m; 0 = not said), Stands (Ground (default) · Wall · Float), Parts (a list: name, text (words), nodes (picker of `ModelNodes.Names`; the file not in the project → a text field), opens (`RegionPicker.Targets`), when (`TimeTagPicker`), colour «Automatic» read only), Tour (a list of stops: a part or a point by name, its view numbers).
- Help: app-agnostic English, no hard-coded app («a palace's towers, a square's buildings, a bridge's arches»).

## Data examples
- **360 group:** `m_room_a {"panorama":{"name":[{"lang":"en","value":"The tiled room"}],"group":[{"lang":"en","value":"Upper floor"}],"order":1,"entry_view":{"yaw":40,"pitch":-5,"zoom":0},"north":120,"points":[{"id":"p1a2b3c","yaw":90,"pitch":0,"opens":"m:m_room_b"}]}}`, `m_room_b` same group, order 2.
  - `Label(m_room_a)` = (Upper floor, 1, 2); `IsPath(p1a2b3c)` = true; `PanoramaViewRule.From` = (40, −5, fov 70).
  - `Cone(120, 40, 70)` = (125, 195).
- **3D parts:** `m_lamp_3d {"model":{"entry_view":{"yaw":30,"pitch":10,"zoom":1.5},"size_m":0.6,"stands":"ground","parts":[{"id":"shade","name":[{"lang":"en","value":"The shade"}],"nodes":["Lamp/Shade"],"text":[{"lang":"en","value":"Hand-painted glass"}]},{"id":"base","nodes":["Lamp/Base"],"opens":"m:m_base_3d"}],"tour":{"stops":[{"part":"shade"},{"point":"p8c01d2","view":{"yaw":200,"pitch":0,"zoom":2}}]}}}`
  - `PartOf(["Lamp","Shade","Bulb"])` = shade; `Painted(on)` = shade slot 0, base slot 1; `Tap(base)` opens `m:m_base_3d`.
  - Tour: stop 1 = shade at the entry view (30, 10, 1.5); stop 2 = p8c01d2 at (200, 0, 2).
- **Move plan:** lamp.json's panorama block `start_heading 90` → «Lamp · 360 view: entry view yaw 90 (new record)»; nothing written.

## Steps
1. **One equirect maths:** `Angles`, `EquirectRule` delegation; every `EquirectRule`, `PanoramaBlockView` and `MediaPointRule` test unchanged.
2. **Rules** + fixtures (`MediaViewRule`, `PartsOverlayRule`, `ModelTourRule`, `PanoramaGroupRule`, `PanoramaPlanRule`).
   - **Planted break:** `PartsOverlayRule.PartOf` matches only the exact node (no ancestor) → the «Bulb under Shade» case red; restore.
3. **Card converters** + the panorama block's entry view (`PoiCardPanoramaSceneTests` green, LivingRoom view unchanged: lamp has no record).
4. **Move plan** (dry run) + test.
5. **5.1 rows + index**, `ModelNodes`, `render_index.py`; real-click tests; the walk.
6. The whole filter; copy the XML.

## Visual walk (Editor; **dark skin**; default width and 620 pt; `visual-check`)
1. 5.1 › a 360 record: Name, Group, Order, Entry view, North as rows; its points stay in «Points & links». [yes/no]
2. 5.1 › a 3D record: Entry view, Real size, Stands, Parts (two parts open: nodes picked by name from the model, opens by name, when by stop), Tour (two stops by name). [yes/no]
3. One edit writes only that field to `media.json` (diff shown); one Undo removes it. [yes/no]
4. At 620 pt: no clipped labels, the (i) column aligned, the three view numbers on one line. [yes/no]

An ugly print blocks the commit.

## Tests (feature tier)
- **EditMode new:** the five rule fixtures (examples above + empty cases: no parts, no tour and no points = `HasTour` false, an empty group = no label, a zero view = not set); `MediaModelPanoramaRowsTests` (one real click per control: each number, Stands, add/remove a part, pick a node, pick opens, pick when, add/remove a stop).
- **EditMode changed:** `MediaRecordsMoveTests` (+ start_heading), `MediaPointRuleTests` (+ `Angles`), Card's turntable/panorama rule tests (+ `From`).
- **EditMode unchanged, must stay green:** every Card preview test (`EquirectRule`, `PanoramaBlockViewTests`, `GeneratedModelAndPanoramaTests`, `ArPlacementTests`), `MediaShowTargetsTests`, `MediaRecordRowsTests`.
- **PlayMode neighbours (unchanged):** `PoiCardPanoramaSceneTests`, `PanoramaGalleryTests`, `ModelTurntableGalleryTests`.
- **Guards:** `RulePurityTests`, `AssemblyLevelTests` (Card → Media is downward), `EditorRowBindingTests`, `WordCellsGuardTests`, `LiteralGuardSpecTests`, `StaticStateGuardTests`, `LiveSyncFieldMatrixTests` (rows or reasons for the newly edited fields, as MD-418/422).
- **Planted break:** step 2. Seen red once.
- **Filters:** check each class's namespace on disk; no CORE, no FULL.
- **Run rules:** heavy lock, ≥ 1.5 GB free; restart Unity if it has been up > 12 h; wait on the Editor log's `[TestRun] ended`; copy `TestResults.xml` after each run.

## See first
- `md2_media.html`: R2 «3D: Partes e Versões» (`m5_3d_parts`, `m5_3d_part_tapped`), R11 «R11 · 4» (`m14_it_m3d_s`, `m14_it_pano_s`: Parts · Tour, Turn with the phone, points), R1 `10_3d`, `12_360` (the mini-plan cone), the MD17 section (360 points and paths). For data and states only.
- `decisions/detail-card.md` DC-30, DC-34 (the 3D's «media inside» points and tour), DC-156 (the model turns + beacon).
- **Code:** every file in «What exists».

## Out of scope
- **U-MD8b (skin):** the stage (30 % glass, MD-252), overlay paint and the parts' colour palette, the Tour beat (guide + `GuideShowDirector`), gyro toggle (MD-345), Step in, the mini-plan drawing (and a `plan` field if R1 needs it), the MD-405 path shape, MD-415 tap thresholds, the 1.2.12 «3D stage» row, the move's Apply.
- **U-MD6a:** the item page's state, buttons per kind, back and breadcrumb (after MD18).
- **U-MD9** (the model's animations), **U-MD10** (3D in the world), **U-MD13** («zoom out to the city»).
- **`panorama.links`:** read only (MD-424); new ways are points.

## Stop condition
Stop and report when any of these happens:
- All of the above is green in the copied XML, the walk is all yes, and LivingRoom `Data/` is clean.
- Any existing Card preview test changes a result after step 1 or 3: revert that step and report (never edit an existing case to pass).
- A record field is missing for a rule: stop and report it as a `[!]` (no new field this round).
- A guard goes red and needs a change outside these files: report it; do not widen.

## Report
`round-close`, plus:
- the ID checklist;
- the rules' APIs as built (one line each);
- the move plan's lines for LivingRoom;
- the dark-skin print paths with each walk answer;
- the planted-break evidence;
- the XML paths;
- tokens used;
- learning notes.

Questions go in the report, each with your recommendation; then go on.
