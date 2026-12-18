# U-MD16b · Pontos e links, the Editor: 5.1 «Points & links (N)», «Linked from», the 9.6 broken-links line · M · Editor (no looks)
Brief for one worker round (**Sonnet**: pattern work on rules and drawers that exist; every new behaviour has a precedent named below).

Read it whole first. Then read:
- `_ledger.md` («Carry-overs», U-MD16a lines);
- `proj_guides/domains/media/arquivo/decisions.md` MD-403..416, MD-423..436 and this brief's MD-437..445;
- `U-MD16a_go.md` («What exists», «Data examples»): the engine you now draw.

Worker rules: `__AI_worker.md`. Skills, at STEP 1: `editor-rows`, `visual-check`, `unity-playmode-fixture` (real-click tests on the window), `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Media --focus Editor Runtime/Rules Runtime/Show`;
- `python tools/ctx.py PoiEditor --focus Editor/Places Editor/Publish`;
- `python tools/ctx.py Guide --focus Editor`;
- `python tools/ctx.py Services --focus Runtime/Ui/Show`.

Never a bare `ctx.py Media`; never raise a cap.

## Goal
An author sees, adds and links every point of a media record in one place, 5.1 All media › a record › «Points & links (N)», which replaces › Details.

**The row:**
- On a picture: drag = a box (as today); a click = a point (MD-438).
- On a 360 (its equirectangular picture): a click = a direction point (yaw, pitch).
- Every point in one table: # · name (each language) · text (each language) · where (numbers, read only) · Opens ▾ (by name, from the 7.5 list) · ▶ · ✕.
- A broken link shows ⚠ on its row, with the words why, by name.

**Beside it:**
- «Linked from» (read only): every point of the wall that opens this record or one of its points, each with Go to ›.
- 9.6 Data checks: one warning line «Broken links», by place and name, with Go to › to the row. It never blocks (9.7 blocks; this is not 9.7).

**One engine path:** the registry's private relative-path reading (`WalkPath`) merges into `ShowTarget.Absolute` (the U-MD16a carry-over).

**Done =**
- **Row:** `library.all-media.points-and-links` replaces `library.all-media.details` (index, code, tests); 3.3.6 Card › a picture › Details draws the same drawer with the same columns.
- **Real-click tests:** one per control (click point, drag box, 360 point, Opens pick, ▶ greyed, ✕ + Undo, Linked from Go to ›, 9.6 Go to ›), each green in the copied XML.
- **9.6:** `PublishChecks.Lines(index, "9.6", …)` holds «Broken links» with its items by name; `PublishChecks.Problems` and `Unplaced` are empty.
- **Engine:** every `ShowTargetRegistryTests` and `ShowNearestTests` case passes **unchanged** after the `WalkPath` merge.
- **Walk:** dark skin, default width and 620 pt, all yes.
- **Checks:** LivingRoom `Data/` is clean after an Editor load and save; the planted break was seen red once.

## Decisions (verbatim; tick each in the plan: applied / later block / [!])
- [ ] MD-403 · Links entre itens = um só tipo «ponto com link» {id, nome, texto, abre, onde}; o onde por tipo: caixa na imagem (foto, então e agora, fotograma do vídeo), momento ou intervalo (vídeo, áudio), yaw/pitch (360), parte ou ponto xyz (3D), caixa na foto da parede; `opens` = qualquer endereço ShowTarget (item, ponto, bloco do About, lugar, parede) ou vazio (só o rótulo) · dados: `MediaPoint` + `rect`, `time` (aditivo); `MediaRegion : MediaPoint` (nome e JSON iguais; ganha text, opens, time); `MediaLink` do 360 → pontos (nada escrito hoje); `MediaPart.opens` fica; capítulos à parte · rec. · MD17
- [ ] MD-404 · Ligações de volta calculadas, nunca guardadas: `BacklinkRule` (Média) lê todos os `opens`; «Also in · N» no painel do item (linhas de lista) e «Linked from» (só leitura) no Editor 5.1 · rec. · MD17
- [ ] MD-406 · Tocar num ponto (versão A): o rótulo «Point label» (novo elemento 1.2.4) toma o lugar dos comandos debaixo da peça (a linha da aba, MD-251): número, nome, texto curto, pílula com miniatura do alvo (MD-205, glifo do tipo do alvo); ✕ devolve os comandos; a área do ponto ganha os cantos (`TsShowFrame`, DC-173); B junto ao ponto, C no painel, D lupas = opções no 1.2.12 Media kit · rec. · MD17
- [ ] MD-407 · Abrir o alvo: a pílula abre o alvo como um nível de item a mais (máx. 2 níveis de item; o seguinte substitui; a pilha MD-114 não cresce); ‹ volta à origem com o ponto escolhido; ✕ volta à origem da visita; chega enquadrado (ponto 3D/360 = a sua vista; pormenor = cantos); a mão faz só os passos que mudam o ecrã (DC-245); um alvo escondido pela profundidade do visitante abre na mesma · rec. · MD17
- [ ] MD-409 · `ShowTargetRegistry.Nearest(path, here)` → {o nó mais fundo que existe, o segmento que falta, o porquê}; links, Guia, tours e a mão usam-no; Guia e tour mostram o pai mais próximo sem nota (afina DC-244: antes nada no ecrã); o aviso no Editor fica · rec. · MD17
- [ ] MD-412 · Editor 5.1 › um registo › «Points & links (N)» (substitui › Details): clicar na imagem (RegionDrawer), no 360 (equirectangular) ou na pré-visualização 3D = um ponto, arrastar = a caixa; vídeo/áudio: o momento = a posição da barra; tabela # · nome (línguas) · onde (números, só leitura) · Opens ▾ (a lista 7.5 «What the guide can show» por nome, com ▶) · ▶ · ✕; link partido = ⚠ na linha + linha em 9.6 Data checks pelo nome com Go to ›, nunca bloqueia (não 9.7, que bloqueia) · rec. · MD17
- [ ] MD-414 · Bloco hotspot_image (Card) = duplicado dos pontos: os spots passam a ler os pontos do registo da imagem (abre = qualquer endereço em vez de BlockRef); pino e `HotspotPinRule` → Point marker · precisa do OK dele (toca no Card) · rec. · MD17
- [ ] MD-415 · GestureMap (MD-383): uma linha «tocar num ponto» por superfície + vídeo (pausa + rótulo), áudio (marca na barra), peça na parede; no 3D/360 um toque = pouco movimento e curto (o resto é arrastar; limiares a medir no U-MD8) · rec. · MD17
- [ ] MD-423 · U-MD16 parte-se: **U-MD16a motor** (agora) = campos aditivos dos pontos + `MediaRegion : MediaPoint`, `MediaPointRule`, `BacklinkRule`, `LinkCheckRule`, `ShowTargetRegistry.Nearest`, `MediaShowTargets` (m:, d:, p:) + `ShowNode.Asset`, o RegionDrawer chaveado pela chave da imagem, os eventos só declarados; à espera das respostas dele: o lugar do rótulo (MD-406) = só a chave de dados `item.point_label`, os 2 níveis (MD-407) = só o estado `MediaOrigin.Point`, o hotspot (MD-414) = nada; **U-MD16b Editor** (sem looks) = 5.1 «Points & links» (MD-412) + a linha 9.6 dos links partidos · rec. · líder Média · U-MD16a/U-MD16b
- [ ] MD-427 · Ligações de volta e links partidos: um `opens` relativo lê-se debaixo da raiz do sujeito do registo de origem (o primeiro conjunto de lugar que o tem, senão w:); `BacklinkRule.Of` → caminho absoluto do alvo → lista (registo, ponto), nunca guardada; `LinkCheckRule.Broken` → (registo, ponto, Nearest) para cada `opens` que não resolve inteiro; `opens` vazio = só rótulo, nunca partido · rec. · líder Média · U-MD16a
- [ ] MD-430 · Um registo em nenhum conjunto de lugar (afina MD-427): um `opens` relativo fica **partido, precisa de um lugar** («needs a place») — nunca w: por omissão; a raiz da parede decide-se no U-MD10/11 · Architect (GO Q5) · U-MD16a
- [ ] MD-433 · `item.point_label` (MD-406 à espera) = só dados: o campo + `IsEmpty`; fora de `MediaKitRule.Fields`/`Resolve` e sem linha do Editor até à resposta · Architect (GO Q2) · U-MD16a
- [ ] MD-434 · `RegionRectRule.Of`/`NewId` do Card delegam em `MediaPointRule.RectOf`/`FreeId` (uma só regra da caixa e do id); `RegionLookupRule.Name` aceita qualquer `MediaPoint` · líder Média · U-MD16a
- [ ] MD-435 · O registo da cena lê os registos e os conjuntos da sessão pelo anfitrião do cartão (`PoiCardHost.MediaRecords` / `MediaSetOf` → `MediaService.SetOf`); o registo só de dados (tabela 7.5) monta o conjunto do lugar com `PlaceMediaSource.Set` + os ficheiros do cartão · líder Média · U-MD16a
- [ ] MD-437..445 (this round, in `media.md`): copy them here from the file when you start; they are the lead's answers below in «How the lines land».
- [ ] Dev 12 Dec (binding): «completeness over speed · see what exists, no duplicates; merge duplicates · same skeletons screen ↔ world and across domains · data fields are a framework · dark-skin Editor prints».
- [ ] Architect 12 Dec: the MD-406 / 407 / 414 hold stays (no label-place row, no item-level row, no hotspot change); MD-415 `tap_point` rows for video, audio and the wall piece come with their skins.

### How the lines land here (the plan repeats this with [x] per ID)
- **Applied:**
  - MD-412 → MD-437 (the row and its scope), 438 (click = a point), 439 (the table, one drawer), 440 (Opens ▾), 443 (9.6);
  - MD-404 → MD-442 («Linked from»);
  - MD-427 / 430 → MD-441 (a record's home);
  - MD-409 (the Editor's warning words come from `Nearest`, names only);
  - U-MD16a carry-over → MD-444 (`WalkPath` merge).
- **Later blocks:**
  - MD-412's 3D-preview click → U-MD8 (the 3D preview is built there);
  - MD-412's «moment = the bar's position» → U-MD7 (the Editor player is built there); until then a video/audio point's row edits name, text, opens and delete, and its time stays as written;
  - MD-415 → skins.
- **Hold (MD-445):** MD-406 / 407 / 414 and MD-433: no row.

## What exists (read before planning; «existe: <owner>» / «nada encontrado: <searches>»)
| Step | Finding |
|---|---|
| The 5.1 row | existe: `Media/Editor/MediaRecordRows.cs:283` `DrawDetails` (`[EditorRow(P + "details")]`): picture via `POIEditorToolWindow.MediaAssetFor(file, …, MediaKind.Image, …)`, then `RegionDrawer.Draw(new RegionDrawer.Host {Picture, Key = RegionLookupRule.Key(r.file), Regions = r.regions, Add, Languages = ctx.Languages, CanPlay = false, Indent, Nest = 16f})`. `Serves` (:114): `"details"` → picture only. Index `EditorIndex.json:12766` row `library.all-media.details` (kind row, owner media, part `ml:all`, data `D.media[].regions`). Test `MediaRecordRowsTests:67-68` names the row id. |
| The drawer | existe: `PoiEditor/Editor/Places/RegionDrawer.cs` (309 lines): `Host {Picture, Key, Regions (List<MediaRegion>), Add (Func<Rect, MediaRegion>), Languages, Play (Action<MediaRegion>), CanPlay, Indent, Nest}`; gesture keyed by `Host.Key` (MD-429); `DrawDetailRows` (:216) = title + ▶ + `DeleteButton.DrawLayout` + a name per language + «Box (0-1)» read only; `Title`, `BoxText`, `SetName`; test seam `RectProbe` («detail 1 play», «detail 1 delete», «detail 1 en»). A press without a drag draws nothing today (`RegionDrawerTests:104`). Hosts: `POIEditorToolWindow.CardContent.cs:418-438` (3.3.6, `Play = ShowDetailOnGameView(…)`, `CanPlay = Application.isPlaying && item >= 0`) and 5.1. |
| Picker by name | existe: `PoiEditor/Editor/Places/RegionPicker.cs`: `Option {Path, Name}`, `Options(config, media, place)` (details only, from `AppShowTargets.Build(…).List(place, int.MaxValue)`), `Label` («<known> (missing)» via `RegionLookupRule.Missing`), `Draw(label, target, known, options, play, canPlay)` (popup + ▶, greyed outside Play), `Bare(path)` (drops `s:`). Only `RegionDrawerTests` calls it today (its 3.3.7 host waits M5). |
| The 7.5 list | existe: `Guide/Editor/GuideShowRows.cs`: `Rows(config, place, media)` = `AppShowTargets.Build(() => config?.pois, () => config?.card_settings, () => media).List(place)`; the table's label `r.Name + "  (" + r.Kind + ")"` (:42, inline); `Home(kind)`; a Place popup over the places with a card. |
| Data-only registry | existe: `AppShell/Runtime/AppShowTargets.cs:38` `Build(places, settings, media)` (Card + Media, no wall resolver; the place set = `PlaceMediaSource.Set` + `CardMediaFilesRule.Files`, MD-435). |
| ▶ on the Game view | existe: `POIEditorToolWindow.CardContent.cs:442` `ShowDetailOnGameView(path)` (private): `GuideActions.ShowPath(path, "", out why)`, else `EditorNotice.Queue("The detail cannot be shown", …)`. |
| Engine | existe (U-MD16a): `Media/Runtime/Rules/MediaPointRule.cs` (`All`, `PrefixOf`, `Find`, `Where(p, home)` → `Place {None, Rect, Time, Direction, Part, At}`, `RectOf`, `Time`, `NewId`, `FreeId`, `Links`); `BacklinkRule.Of(records, rootOf, absolute)`; `LinkCheckRule.Broken(records, rootOf, nearest)` → (Record id, Point id, `ShowNearest`); `ShowTargetRegistry.Nearest(path, here)`; `ShowTarget.Absolute(path, here)` (`ShowTarget.cs:114`); `ShowNode.Asset`. **A production `rootOf`: nada encontrado** (only the test's `RootOf`, `MediaShowTargetsTests.cs:121`). |
| A record's places | existe: `MediaRecordRows.UsesOf(docs, r)` (:379): each place whose `PlaceMediaSource.Set(…)` holds the record (by `KeyOf`), then the wall's set; `PlaceName(poi)`; `KeyOf(r)`; `Listed(config, media)`; `Open(ctx, r)` (:133, opens one record in 5.1). |
| Relative reading twice | existe: `ShowTargetRegistry.WalkPath` (:62, private, used by `Resolve` :44 and `Nearest` :57) inserts the root of `here` itself, beside `ShowTarget.Absolute` (same logic) → merge (MD-444). |
| Publish checks | existe: `PoiEditor/Editor/Publish/PublishChecks.cs`: `[PublishCheck("<row id>")] static PublishCheckResult X(WallDocumentSet documents)` in the row's own `<Domain>/Editor/`; `PublishCheckResult(IEnumerable<string> items)`; `Lines(index, group, documents, checks)`; `Problems`, `Unplaced`. Index: `"check": {"group": "9.6", "severity": "warn"}` on the home row. Precedents: `Wall/Editor/PlacePublishChecks.cs:13` (items by `EditorNames.Poi`), `Guide/Editor/MascotPoseRows.cs:187`; test precedent `Guide/Tests/EditMode/PosesRowTests.cs:119` (`PublishChecks.Lines(EditorIndex.Shared, "9.7", …).Single(l => l.RowId == …)`). 9.6 node `publish.data-checks`. |
| Real-click fixture | existe: `MediaRecordRowsTests.cs:127` (`PoiEditorWindowHost`, `OutlineFolds.SetNodeOpen("library.all-media")`, `EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, key, true)`, `PopupPickForTest`, `UndoStepsLeft`); `RegionDrawerTests` (`Drag`, `At`, `_window.Click("detail 1 delete")`). |
| Inherit | existe: `Inherit` + `EditorPartContext.ForItem(record)` (5.1 rows bind through it). **No point field inherits** (a point's words are its own): the row uses `ForItem` for its item scope and `Inherit` nowhere; if a field ever inherits, `Inherit` only, never a new helper. |
| New names | nada encontrado: `points-and-links`, `linked-from`, `MediaPointChecks`, `HomeOf`, `PlacesOf` under `Framework/**` and `EditorIndex.json`. |

## Files
**Change:**
- `Services/Runtime/Ui/Show/ShowTargetRegistry.cs`: `WalkPath` reads the relative path through `ShowTarget.Absolute(path, here)`; when the result still has no root it returns today's «needs a place: nothing is in view» error. One relative-reading rule in the codebase (MD-444).
- `PoiEditor/Editor/Places/RegionDrawer.cs` (the one drawer, MD-439):
  - `Host.Regions` → `Host.Points` (`IReadOnlyList<MediaPoint>`: a `List<MediaRegion>` passes as is) + `Host.Remove` (`Action<MediaPoint>`) + `Host.Home` (`MediaPointRule.Home`: Regions = boxes on the picture, Panorama = directions on the equirectangular picture, Model = rows only).
  - **Gestures:** Regions: a drag = a box (today), a press without a drag on empty picture = a point = the minimum box (`RegionRectRule.MinSide`) centred on the press, clamped inside (MD-438); Panorama: a press without a drag = a direction point (yaw = (x − 0.5) × 360, pitch = (0.5 − y) × 180, 1 decimal), a drag on a point moves it. One Undo step each.
  - **Paint:** boxes as today; directions as a numbered dot (`Line` colour, `Under` backing).
  - **Rows** (`DrawDetailRows` → `DrawPointRows`, for `MediaPoint`): title «#. name» · ⚠ (when `Host.Broken(point)` returns words) · ▶ · ✕; a name per language; a text per language (`SetText`, the same write-only-a-change rule as `SetName`); «Where» read only (`WhereText`, below); «Opens» (`Host.Opens`, when set: draws the picker row).
  - `public static void Rows(Host host)`: the rows only, for a record with no picture to draw on (model, video, audio, a 360 whose file is not in the project).
  - `WhereText(point, home)`: Rect → `BoxText`; Time → «at 12.5 s» / «12.5-20 s»; Direction → «yaw 40  pitch -5»; Part → «part: <the part's name>» (by name, the record's `model.parts`); At → «x 0.1  y 0.2  z 0.3»; None → «a label only».
- `PoiEditor/Editor/Places/RegionPicker.cs` (MD-440): `Targets(config, media, home)` → options = the 7.5 rows of the home place first, then each other place with a card as «<place name>/<label>» (Unity's popup submenu; a «/» inside a name is shown as « - »); label = `GuideShowRows.Label(row)`; `Draw` gains the empty text as a parameter («(nothing: a label only)» for Opens; «(pick a detail)» stays for its own callers); picking «(nothing…)» writes "".
- `Guide/Editor/GuideShowRows.cs`: `public static string Label(ShowTargetRegistry.Row r)` = today's inline `r.Name + "  (" + r.Kind + ")"`; the 7.5 table calls it (one label, two readers).
- `PoiEditor/Editor/Places/POIEditorToolWindow.CardContent.cs`:
  - the 3.3.6 host passes `Points`, `Remove`, `Home = Regions`, `Opens`, `Broken` (the same table as 5.1: one skeleton);
  - `ShowDetailOnGameView` → `internal static void ShowOnGameView(string path)` (one ▶ helper for the drawer's ▶ and the Opens ▶; words «The target cannot be shown»).
- `Media/Editor/MediaRecordRows.cs`:
  - `DrawDetails` → `DrawPointsAndLinks` (`[EditorRow(P + "points-and-links")]`); heading «Points & links (N)», N = `MediaPointRule.All(r).Count`; picture records → `RegionDrawer.Draw` with `Home = Regions`; panoramas → `Draw` on the equirectangular picture with `Home = Panorama` (`panorama.points`), else `Rows`; models → `Rows` (`model.points`, `Home = Model`) + the line «Add points on the 3D preview (comes with the 3D page)»; video/audio → `Rows` (`regions`) + «Add a moment from the player (comes with the video page)».
  - New points get `MediaPointRule.NewId(r)` for p: points, `RegionRectRule.NewId` (→ `FreeId`, MD-434) for regions.
  - `Serves`: `points-and-links` → picture, video, audio, panorama, model; `linked-from` → every kind.
  - `PlacesOf(docs, r)` → the places whose set holds the record, in wall order (the loop `UsesOf` has today; `UsesOf` calls it). `HomeOf(docs, r)` = `"poi:" + PlacesOf(…)[0].id`, else "" (MD-441).
  - `[EditorRow(P + "linked-from")]` `DrawLinkedFrom` (MD-442).
- `PoiEditor/EditorIndex.json` (owner media, part `ml:all`, block U-MD16b):
  - `library.all-media.details` → id `library.all-media.points-and-links`, name «Points & links», kind row, data `D.media[].regions · panorama.points · model.points`, help «Every point of this media and what each opens: drag a box or click a point on the picture, click a direction on a 360. A point that opens nothing is a label.», mark «MD-412, U-MD16b (was Details)», `"check": {"group": "9.6", "severity": "warn"}`.
  - New after it: `library.all-media.linked-from`, name «Linked from», kind passive, help «Read only: every point on this wall that opens this media or one of its points, each a link to it.», mark «MD-404, U-MD16b».
  - `library.all-media.panorama` / `model` help: «… its points are in Points & links».
  - Then `render_index.py` (the Lab's index view stays in step).
- `Media/Tests/EditMode/MediaRecordRowsTests.cs:67-68`: the new row id.
- `PoiEditor/Tests/EditMode/RegionDrawerTests.cs:104-105`: «a click draws nothing» → «a click draws a point, the minimum box, one Undo step» (MD-438; the only existing case that changes, by decision).

**Create:**
- `Media/Editor/MediaPointChecks.cs`:
  - `Broken(WallDocumentSet docs)` → list of (Record, Point, words) from `LinkCheckRule.Broken(records, r => MediaRecordRows.HomeOf(docs, r), registry.Nearest)` with the data-only registry (`AppShowTargets.Build(() => docs.Config.pois, () => docs.Config.card_settings, () => records)`); the row's ⚠ and the 9.6 line both read it (one reader).
  - Words (names, never ids): a record with no place → «needs a place: put this media in a place's set (3.3.4)»; else «opens something that is no longer there; the nearest is <Deepest.Name>» (no `Why`, no `Missing`: they carry ids).
  - `[PublishCheck("library.all-media.points-and-links")] static PublishCheckResult BrokenLinks(WallDocumentSet documents)`: items «<place name> · <record title> › <point title>: <words>» (`PlaceName`, `MediaEditorWords.Title`, `RegionDrawer.Title`; a record with no place: «No place · …»).
  - `LinkedFrom(WallDocumentSet docs, MediaRecord r)` → list of (source record, point): every `BacklinkRule.Of(records, HomeOf, ShowTarget.Absolute)` key whose resolved nodes (data-only registry `Resolve`) include a node with `Asset == RegionLookupRule.Key(r.file)`.
- `Media/Tests/EditMode/MediaPointChecksTests.cs` (plain fixtures on a `WallDocumentSet` built in code).
- `Media/Tests/EditMode/MediaPointsRowTests.cs` (real-click, `PoiEditorWindowHost`).

## Data examples
- **Picture with three points** (`media.json`):
  `{"id":"m_painting_1","kind":"picture","file":"images/paco_before_1755.jpg","regions":[{"id":"torreao","name":[{"lang":"en","value":"The tower"}],"rect":[0.1,0.2,0.3,0.4]},{"id":"r2","name":[{"lang":"en","value":"The bell"}],"rect":[0.48,0.18,0.04,0.04],"opens":"poi:painting/b:b_story"},{"id":"r3","name":[{"lang":"en","value":"The kiln"}],"rect":[0.7,0.6,0.2,0.2],"opens":"poi:painting/m:m_gone"}]}`
  - Rows: «1. The tower · box x 0.1 y 0.2 w 0.3 h 0.4 · Opens (nothing)», «2. The bell · box … · Opens The story (block)», «3. The kiln ⚠ opens something that is no longer there; the nearest is Painting».
  - 9.6: «Broken links · 1 · Painting · The tile panel › 3. The kiln: opens something that is no longer there; the nearest is Painting».
- **360 click** at (0.75, 0.25) → `{"id":"p3f9a01","yaw":90,"pitch":45}` in `panorama.points`.
- **Linked from:** `m_lamp_3d` has `model.points [{"id":"p8c01d2","opens":"poi:painting/m:m_painting_1/d:torreao"}]` → on `m_painting_1`: «Linked from · Lamp (3D model) › 1. Look up · Go to ›».
- **No place:** a record only in the wall's set with `"opens":"b:b_story"` → ⚠ «needs a place: put this media in a place's set (3.3.4)».
- **LivingRoom:** has no `media.json` records: a load and save writes nothing.

## Steps
1. **WalkPath merge** (MD-444): `ShowTargetRegistryTests`, `ShowNearestTests`, `MediaShowTargetsTests` green **unchanged**.
2. **Checks engine:** `MediaPointChecks` (`HomeOf`, `Broken`, `LinkedFrom`, the words) + `MediaPointChecksTests`.
   - **Planted break:** the 9.6 item uses `record.id` instead of the title → the «no ids in any item» case red; restore.
3. **Drawer:** `RegionDrawer` points, homes, gestures, rows, `Rows(host)`, `WhereText`; `RegionDrawerTests` (the one changed case + new cases) green.
4. **Picker + 7.5 label:** `RegionPicker.Targets`, `GuideShowRows.Label`; the 7.5 table reads the same.
5. **5.1 rows + index** (`points-and-links`, `linked-from`, the 9.6 check), the 3.3.6 host, `render_index.py`; `MediaPointsRowTests`.
6. **Visual walk** (below), then the whole filter; copy the XML.

## Visual walk (Editor; **dark skin**; default width and 620 pt; `visual-check`)
1. 5.1 › the picture record: «Points & links (3)», three boxes numbered on the picture, the table under it with names, texts, where, Opens by name; row 3 shows ⚠ with its words. [yes/no]
2. A click on empty picture adds «4.» as a small box (one Undo removes it); a drag adds a box. [yes/no]
3. Opens ▾ open: the home place's targets first by name, the other places as submenus by place name; no id anywhere. [yes/no]
4. A 360 record: dots on the equirectangular picture, «yaw 90  pitch 45» in its row. [yes/no]
5. A video record: rows only, its moment read «at 12.5 s», the «comes with the video page» line. [yes/no]
6. The target record: «Linked from» lists the source by name with Go to ›; Go to › opens it. [yes/no]
7. 9.6 Data checks: «Broken links · 1», the item by place and names, Go to › lands on the 5.1 row; 9.7 has no such line. [yes/no]
8. 3.3.6 Card › the same picture › Details: the same table, the same columns. [yes/no]
9. At 620 pt: no clipped labels, the (i) column aligned, ▶ and ✕ on the title row. [yes/no]

An ugly print blocks the commit.

## Tests (feature tier)
- **EditMode new:**
  - `MediaPointChecksTests`: `HomeOf` (first place in wall order; none = ""); `Broken` words (gone target, needs a place, an empty opens never broken); 9.6 items by name with no record or point id in any item; `LinkedFrom` (a 3D point → a picture's detail; a link to another record is not listed).
  - `MediaPointsRowTests` (real click, one per control): click = point (1 Undo); drag = box; 360 click = yaw/pitch; Opens pick (`PopupPickForTest`) writes the bare absolute path, «(nothing…)» writes ""; ▶ greyed outside Play with its reason; ✕ deletes and Undo restores; Linked from Go to › opens the source record; the 9.6 line's Go to › selects the row.
- **EditMode changed:** `RegionDrawerTests` (the click case per MD-438; `Points`/`Remove`), `MediaRecordRowsTests` (row id).
- **EditMode unchanged, must stay green:** `ShowTargetRegistryTests`, `ShowNearestTests`, `MediaShowTargetsTests`, `MediaPointRuleTests`, `GuideShowRuleTests`, `ContentTabTests`, `PosesRowTests`.
- **Guards:** `EditorRowBindingTests`, `EditorIndex` guards (owner, part, check group), `PublishChecks.Problems` / `Unplaced` empty, `WordCellsGuardTests`, `AssemblyLevelTests`, `RulePurityTests`, `StaticStateGuardTests`.
- **Planted break:** step 2. Seen red once.
- **Filters:**
  - Check each class's namespace on disk (`TileStories.Editor.Tests` for Media and PoiEditor EditMode tests).
  - No CORE, no FULL.
- **Run rules:** heavy lock, ≥ 1.5 GB free; restart Unity if it has been up > 12 h; wait on the Editor log's `[TestRun] ended`; copy `TestResults.xml` after each run.

## See first
- `md2_media.html`, the MD17 section: the Editor 5.1 «Points & links» print, the «where» per kind table, the «not found» words.
- `decisions/detail-card.md` DC-181, DC-212, DC-213 (the drawer, the picker by name, names that never show ids).
- **Code:** every file in «What exists»; `ContentTabRows.cs` (how a 9.x line draws Go to ›).

## Out of scope
- **Skins:** the Point marker, the label and the Missing notice (U-MD2b); a point on the photo (U-MD6), video/audio (U-MD7), 3D/360 (U-MD8), the wall (U-MD10/11); «Also in» (U-MD6).
- **The 3D-preview click and the video/audio bar moment** (U-MD8, U-MD7).
- **Hold (MD-445):** no row for `item.point_label` (MD-406/433), no item-level setting (MD-407), no hotspot change (MD-414).
- **MD-415** `tap_point` rows (with their skins).
- **Emitting `link` events** (the blocks that open links).
- **The wall root for a record in no place** (U-MD10/11, MD-430).
- **`panorama.links` → points** (nothing is written today).

## Stop condition
Stop and report when any of these happens:
- All of the above is green in the copied XML, the walk is all yes, and LivingRoom `Data/` is clean.
- Any `ShowTargetRegistryTests` or `ShowNearestTests` case changes its result after the `WalkPath` merge: revert step 1 and report (never edit an existing case to pass).
- A guard goes red and needs a change outside these files: report it; do not widen.
- The 360 file does not load as a picture through `MediaAssetFor`: draw `Rows` only for 360s, report it as a `[!]`, and go on.

## Report
`round-close`, plus:
- the ID checklist;
- the drawer's `Host` as built (one line per field);
- the 9.6 line and the «Linked from» words as built;
- the dark-skin print paths with each walk answer;
- the planted-break evidence;
- the XML paths;
- tokens used;
- learning notes.

Questions go in the report, each with your recommendation; then go on.
