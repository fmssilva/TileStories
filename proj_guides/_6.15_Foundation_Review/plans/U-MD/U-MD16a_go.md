# U-MD16a · Pontos e links, the engine: one point type, backlinks, broken links, Nearest, Media's m: d: p:, the RegionDrawer key · M · engine (no skin)
Brief for one worker round (**Opus**: it reshapes who resolves `m:` and `d:` across Services, Card, Media and AppShell, and fixes an IMGUI gesture).

Read it whole first. Then read:
- `_README.md` §1-§5 (the traced address);
- `_ledger.md` («Carry-overs», MD17);
- `proj_guides/domains/media/arquivo/decisions.md` (MD-403..416 + MD-423..429);
- the MD17 study (`md2_media.html`, the MD17 section, published 39b2b17): read its data and code parts; its looks are U-MD2b/6/7/8.

Worker rules: `__AI_worker.md`. Skills, at STEP 1: `unity-test-run`, `unity-playmode-fixture` (the RegionDrawer real-click test), `round-close`. **No Editor row** is added, so there is no visual walk; the RegionDrawer gets a real-click test instead.

**ctx:**
- `python tools/ctx.py Media --focus Runtime/Data Runtime/Rules Runtime/Service`;
- `python tools/ctx.py Services --focus Runtime/Ui/Show Runtime/Rules/Study`;
- `python tools/ctx.py Card --focus Runtime/Show Runtime/Rules/Show`;
- `python tools/ctx.py PoiEditor --focus Editor/Places`.

Never a bare `ctx.py Media`; never raise a cap.

## Goal
Every «point with a link» (MD-403) has one data shape and one address.

**Points and links:**
- A picture's regions become points (same JSON).
- A point can sit in time (video/audio) as well as on a box, a direction or a 3D part.
- Media resolves the addresses of its items and points (`m:`, `d:`, `p:`).
- Backlinks and broken links are computed, never stored.
- The registry can say «the nearest thing that exists» for a broken path, so links, the Guide and tours can fall back to the parent (MD-409).
- The link events are declared for Feedback.
- The RegionDrawer's drag stops depending on the IMGUI control ids above it (MD-413, closes the MD-380 carry-over).

**Held back until the developer answers MD-406 / 407 / 414:** only a data key and a state field, no behaviour:
- `MediaItemSettings.point_label` (inherit «»);
- `MediaOrigin.Point` (the point the visitor came from);
- nothing for the hotspot block.

**Nothing the visitor sees changes:** today's guide shows, tour cues and card details resolve exactly as before, now through Media.

**Done =**
- **Data:**
  - `MediaRegion : MediaPoint` with the same JSON keys.
  - `rect` and `time` added to `MediaPoint`.
  - An old U-DC16 record (`regions [{id, name, rect}]`) reads and writes byte-identical.
- **Pure rules:** `MediaPointRule`, `BacklinkRule` and `LinkCheckRule` with fixtures; `RulePurityTests` green.
- **Nearest:** `ShowTargetRegistry.Nearest` with its fixture.
- **Addresses:**
  - `MediaShowTargets` registers `m`, `d`, `p`; `CardShowTargets` no longer registers `m` or `d`.
  - Every existing `ShowTargetRegistryTests` case passes **unchanged** (the same paths, names, errors and list rows).
  - New cases pass for `poi:<p>/m:<record>` and `…/m:<record>/p:<point>`.
- **Events:** `link` {open, missing} and `show` {missing} are in `AppMetricEvents.Build()`.
- **RegionDrawer:** a real-click test shows a drag that keeps its gesture when a row appears above the picture mid-drag, and it was red before the fix.
- **Checks:** LivingRoom `Data/` is clean after an Editor load and save. The fixtures are green in the copied XML, and the planted break was seen red once.

## Decisions (verbatim; tick each in the plan: applied / data-or-state only / later block / [!])
- [ ] MD-351 · Pontos = um só tipo `MediaPoint {id, name, text, opens, yaw, pitch, part, at[]}`: no 360 por yaw/pitch, no 3D numa parte ou num ponto `at` (a «média dentro do modelo» do DC-30/34 entra aqui); `id` dá o endereço `p:<id>` (ShowTarget Point, dono Média); `opens` = um caminho ShowTarget (`m:<id>`, `b:<bloco>`, `poi:<id>`), como o `opens` das partes; Tour do modelo `tour.stops[] {part, point, view}` · rec. · líder Média (colheita DC-30, DC-34, MD-43) · U-MD1a/U-MD8
- [ ] MD-380 · O 3.1.8 desenha-se acima dos lugares: tem os mesmos controlos em todos os estados (uma linha-botão; «+ Add a record…» abre um menu), para que o aparecimento de um registo não mude os ids dos controlos seguintes e um arrasto em curso nos Details (que cria o registo da imagem) não perca o gesto · rec. · worker · U-MD1b
- [ ] MD-403 · Links entre itens = um só tipo «ponto com link» {id, nome, texto, abre, onde}; o onde por tipo: caixa na imagem (foto, então e agora, fotograma do vídeo), momento ou intervalo (vídeo, áudio), yaw/pitch (360), parte ou ponto xyz (3D), caixa na foto da parede; `opens` = qualquer endereço ShowTarget (item, ponto, bloco do About, lugar, parede) ou vazio (só o rótulo) · dados: `MediaPoint` + `rect`, `time` (aditivo); `MediaRegion : MediaPoint` (nome e JSON iguais; ganha text, opens, time); `MediaLink` do 360 → pontos (nada escrito hoje); `MediaPart.opens` fica; capítulos à parte · rec. · MD17
- [ ] MD-404 · Ligações de volta calculadas, nunca guardadas: `BacklinkRule` (Média) lê todos os `opens`; «Also in · N» no painel do item (linhas de lista) e «Linked from» (só leitura) no Editor 5.1 · rec. · MD17
- [ ] MD-405 · Marcador = novo elemento da tab App «Point marker» (1.2.4) = o pino do bloco hotspot promovido: disco numerado na cor da Secção, anel branco, alvo 44 pt; com link = o distintivo (seta do `HotspotPinRule`); escolhido = anel accent; igual na foto, vídeo (no seu momento), 360, 3D e parede; 360 → 360 do mesmo grupo = forma caminho (seta + nome) automática · rec. · MD17
- [ ] MD-406 · Tocar num ponto (versão A): o rótulo «Point label» (novo elemento 1.2.4) toma o lugar dos comandos debaixo da peça (a linha da aba, MD-251): número, nome, texto curto, pílula com miniatura do alvo (MD-205, glifo do tipo do alvo); ✕ devolve os comandos; a área do ponto ganha os cantos (`TsShowFrame`, DC-173); B junto ao ponto, C no painel, D lupas = opções no 1.2.12 Media kit · rec. · MD17
- [ ] MD-407 · Abrir o alvo: a pílula abre o alvo como um nível de item a mais (máx. 2 níveis de item; o seguinte substitui; a pilha MD-114 não cresce); ‹ volta à origem com o ponto escolhido; ✕ volta à origem da visita; chega enquadrado (ponto 3D/360 = a sua vista; pormenor = cantos); a mão faz só os passos que mudam o ecrã (DC-245); um alvo escondido pela profundidade do visitante abre na mesma · rec. · MD17
- [ ] MD-408 · «Não encontrado» (versão A): o aviso da tab App (`TsNotice`, nova forma Missing, em-linha) no lugar do rótulo: o que falta e porquê em palavras («This 3D model isn't here anymore» · «It was taken off this wall…») + ação para o pai mais próximo («See the palace's media») + Back; nunca página em branco; B (vai ao pai + aviso) e C (página vazia) rejeitadas · rec. · MD17
- [ ] MD-409 · `ShowTargetRegistry.Nearest(path, here)` → {o nó mais fundo que existe, o segmento que falta, o porquê}; links, Guia, tours e a mão usam-no; Guia e tour mostram o pai mais próximo sem nota (afina DC-244: antes nada no ecrã); o aviso no Editor fica · rec. · MD17
- [ ] MD-410 · Eventos: a Média emite `link_open {from, to}` e `link_missing {from, to, nearest}`, o registo `show_missing` (Guia, tour), declarados em `AppMetricEvents` (via `MediaRegistrations`); guardar e mostrar = Feedback (SU-06, U-FB) · rec. · MD17
- [ ] MD-411 · Endereços: `m:<id do registo>` debaixo do lugar/parede = a página do item (MD-351 pedia `m:<id>`); dígitos debaixo de `b:` = a imagem do bloco (como hoje); `d:<ponto>` = ponto numa imagem ou no tempo, `p:<ponto>` = ponto no 3D/360; `MediaShowTargets` (Média) regista m:, d: e p: dos registos; `CardShowTargets` deixa o d: · rec. · MD17
- [ ] MD-412 · Editor 5.1 › um registo › «Points & links (N)» (substitui › Details): clicar na imagem (RegionDrawer), no 360 (equirectangular) ou na pré-visualização 3D = um ponto, arrastar = a caixa; vídeo/áudio: o momento = a posição da barra; tabela # · nome (línguas) · onde (números, só leitura) · Opens ▾ (a lista 7.5 «What the guide can show» por nome, com ▶) · ▶ · ✕; link partido = ⚠ na linha + linha em 9.6 Data checks pelo nome com Go to ›, nunca bloqueia (não 9.7, que bloqueia) · rec. · MD17
- [ ] MD-413 · RegionDrawer: o arrastar chaveado pela chave da imagem, não pelo id de controlo IMGUI (fecha o carry-over MD-380) · rec. · MD17
- [ ] MD-414 · Bloco hotspot_image (Card) = duplicado dos pontos: os spots passam a ler os pontos do registo da imagem (abre = qualquer endereço em vez de BlockRef); pino e `HotspotPinRule` → Point marker · precisa do OK dele (toca no Card) · rec. · MD17
- [ ] MD-415 · GestureMap (MD-383): uma linha «tocar num ponto» por superfície + vídeo (pausa + rótulo), áudio (marca na barra), peça na parede; no 3D/360 um toque = pouco movimento e curto (o resto é arrastar; limiares a medir no U-MD8) · rec. · MD17
- [ ] MD-416 · Unity: novo bloco pequeno **U-MD16 · Pontos e links** (EditMode, sem peles: dados aditivos, `MediaPointRule`, `BacklinkRule`, `LinkCheckRule`, `MediaShowTargets`, `Nearest`, os 2 eventos, a tabela 5.1, o RegionDrawer chaveado, a linha 9.6) depois do U-MD2a e antes do U-MD6; peles: marcador, rótulo e nota → U-MD2b · foto → U-MD6 · vídeo/áudio → U-MD7 · 3D/360 → U-MD8 · parede → U-MD10/11 · «Also in» → U-MD6 · entradas → U-MD12 · rec. · MD17
- [ ] MD-423 · U-MD16 parte-se: **U-MD16a motor** (agora) = campos aditivos dos pontos + `MediaRegion : MediaPoint`, `MediaPointRule`, `BacklinkRule`, `LinkCheckRule`, `ShowTargetRegistry.Nearest`, `MediaShowTargets` (m:, d:, p:) + `ShowNode.Asset`, o RegionDrawer chaveado pela chave da imagem, os eventos só declarados; à espera das respostas dele: o lugar do rótulo (MD-406) = só a chave de dados `item.point_label`, os 2 níveis (MD-407) = só o estado `MediaOrigin.Point`, o hotspot (MD-414) = nada; **U-MD16b Editor** (sem looks) = 5.1 «Points & links» (MD-412) + a linha 9.6 dos links partidos · rec. · líder Média · U-MD16a/U-MD16b
- [ ] MD-424 · Dados do ponto (afina MD-403): `rect` float[4] (x, y, w, h 0-1, `RegionRectRule`), `time` float[] ([] nenhum · [t] momento · [de, até] intervalo, segundos); `MediaRegion` = subclasse vazia de `MediaPoint` (mesmas chaves JSON; ganha text, opens, time… escritos só quando postos); `MediaLink` fica só de leitura (nenhum ficheiro tem um); os pontos de um registo = `regions` ∪ `panorama.points` ∪ `model.points` (`MediaPointRule.All`); prefixo pela casa: regiões → d:, pontos do 360/3D → p: · rec. · líder Média · U-MD16a
- [ ] MD-425 · Um só dono do m: (afina MD-411): `MediaShowTargets` regista m, d e p (`ShowTarget.Owners` m e d → Média); m:<dígitos> debaixo de um bloco = a imagem do bloco pela função que o AppShell passa do Card (`CardShowTargets.BlockPicture`, o código de hoje); m:<id do registo> debaixo de poi:/w: = o registo quando está no conjunto desse sujeito; d: debaixo de qualquer nó com `ShowNode.Asset` (o ficheiro que mostra) = um ponto do registo desse ficheiro; p: debaixo de um m: de 3D/360 = o seu ponto; o `CardShowTargets` deixa de registar m e d · rec. · líder Média · U-MD16a
- [ ] MD-426 · `Nearest(path, here)` → {Found: os nós da raiz ao mais fundo que resolveu, Missing: o segmento que falta («» quando resolve inteiro), Why: as palavras do resolvedor}; o `Resolve` não muda; com raiz nunca devolve nulo (Found vazio quando falta a própria raiz) · rec. · líder Média · U-MD16a
- [ ] MD-427 · Ligações de volta e links partidos: um `opens` relativo lê-se debaixo da raiz do sujeito do registo de origem (o primeiro conjunto de lugar que o tem, senão w:); `BacklinkRule.Of` → caminho absoluto do alvo → lista (registo, ponto), nunca guardada; `LinkCheckRule.Broken` → (registo, ponto, Nearest) para cada `opens` que não resolve inteiro; `opens` vazio = só rótulo, nunca partido · rec. · líder Média · U-MD16a
- [ ] MD-428 · Eventos declarados (MD-410): `MediaRegistrations.Register(MetricEventList)` = feature «link», evs open e missing (what = caminho de → caminho para; missing junta o mais próximo); `ServicesRegistrations` = feature «show», ev missing (Guia, tour); só declarados; emitir = os blocos que abrem links (U-MD6+); guardar e mostrar = Feedback (SU-06) · rec. · líder Média · U-MD16a
- [ ] MD-429 · RegionDrawer (MD-413): `Host.Key` = a chave da imagem; o estado do arrasto chaveado pela chave e o id de controlo pedido com uma pista da chave; o contorno do 3.1.8 (MD-380) fica, inofensivo · rec. · líder Média · U-MD16a
- [ ] Dev 12 Dec (binding): «completeness over speed · see what exists, no duplicates; merge duplicates · same skeletons screen ↔ world and across domains · data fields are a framework».
- [ ] Architect 12 Dec: MD17 is published; the developer's answers on MD-406 (label place), MD-407 (max 2 levels) and MD-414 (hotspot block, Card) are pending → data or state only, no skin, no migration. SU-06: the visit log is Feedback's; Media only declares and later emits events.

### How the lines land here (the plan repeats this with [x] per ID)
- **Applied:** MD-403 → MD-424 (data); MD-404 + 427 (`BacklinkRule`); MD-409 + 426 (`Nearest`); MD-411 + 425 (`MediaShowTargets`); MD-410 + 428 (events declared); MD-413 + 429 (RegionDrawer key); MD-351 (`p:` resolves); MD-380 (closed by 429).
- **Data / state only:** MD-406 (`item.point_label` key, inherit, no default behaviour); MD-407 (`MediaOrigin.Point`); MD-415 (GestureMap rows exist since U-MD2a, MD-397: nothing new).
- **Later blocks:**
  - MD-405 (Point marker, U-MD2b), MD-406 / 408 (label, Missing notice: U-MD2b skin + U-MD6), MD-407 (depth behaviour, after his answer).
  - MD-412 (5.1 «Points & links» + the 9.6 line: **U-MD16b**, Editor).
  - MD-414 (hotspot block: Card, his OK).
  - MD-416's skin list (U-MD2b/6/7/8/10/11/12).
- **[!] resolved (lead):**
  - The registry holds ONE resolver per prefix, and `m:` has two meanings (MD-411: digits under `b:`, a record id under `poi:`/`w:`). One owner (Media) takes `m:` and hands digit ids under a block to Card's existing code through a function (MD-425).
  - `d:` must keep today's card rects and Show. A node now carries `Asset` and `Within` (the builder of a child for a sub-rect), so Media finds the point while the card still draws it (MD-425).

## What exists (read before planning; «existe: <owner>» / «nada encontrado: <searches>»)
| Step | Finding |
|---|---|
| Point | existe: `Media/Runtime/Data/MediaKinds.cs:106` `MediaPoint {id, name [VisitorText, Words], text [VisitorText, Words], opens, yaw, pitch, part, at float[]}` (comment: «id gives p:<id>, p + 6 hex, never reused»). `MediaPart {…, opens, when}` (:123). `MediaLink {to, yaw, pitch}` (:166). `MediaPanorama {…, links, points}` (:176). **`rect`, `time` on a point: nada encontrado.** |
| Region | existe: `Media/Runtime/Data/MediaRecords.cs:59` `MediaRegion {id, name [Words, no VisitorText], rect float[]}` (U-DC16). `Card/Runtime/Rules/Show/RegionRectRule.cs` (Card; `MinSide 0.04`, `Of(region)`; uses Data). `Media/Runtime/Rules/RegionLookupRule.cs` (moved in U-MD1b: `RecordOf`, `RegionsOf`, `Region`, `Name`, `NewRecordId`, `Path`, `Key`). **No record file on disk today** (`find Apps -path "*Data/media/*.json"` = none), so the shape change touches no data. |
| Registry | existe: `Services/Runtime/Ui/Show/ShowTargetRegistry.cs` (`Register(prefix, IShowResolver)`: a prefix twice stops the boot; `Resolve(path, here, out error)` walks root → leaf and returns null on the first miss, with `LastError`; `Children(node)` = the resolver of `node.Prefix`; `List` ≤ 60 rows). `ShowNode {Path, Prefix, Id, Kind, Name, Reach, Rect, Quad, InView, Show, Clear}` + `IShowResolver {Resolve, Children}` (`ShowNode.cs`). `ShowTarget`: prefixes, `Roots` {poi, w}, `Owners` (m and d → «the Card domain», p → «the Media domain»). **`Nearest`: nada encontrado.** |
| Card's resolver | existe: `Card/Runtime/Show/CardShowTargets.cs`: `Prefixes {poi, s, b, m, d}` (:24), `Resolve` switch (:82-106), `Children` (:109-146: block → `MediaNode` per picture; picture → `DetailNode` per region via `RegionLookupRule.RegionsOf(_media(), file)`), `MediaNode` (:209-226, `Rect` = the picture's worldBound, `Show` = `ShowBlock(… CardShowMark.Mark.Picture(i))`), `DetailNode` (:230-248, rect in frame via `InFrame` + `RegionRectRule.Of`, `Show` = `ShowBlock(… Mark.Detail(item, natural))`). Kinds `PlaceKind, SectionKind, BlockKind, MediaKind, DetailKind, AreaKind` (:25; read by `Guide/Editor/GuideShowRows.cs:57`). |
| Composition | existe: `AppShell/Runtime/AppShowTargets.cs`: `Build()` = `Build(CardShowTargets.OfScene(), new WallShowTargets(…))`; the test overload `Build(places, settings, …, media)` (:28-30); `ResetStaticState`. `CardShowTargets.OfScene()` reads `PoiCardHost.MediaRecords` (→ `CardHost` → `MediaService`, U-MD1b). |
| Media's sets | existe: `MediaService.SetOf(subject)` (`poi:<id>` → `PlaceMediaSource`, `wall` → `WallMediaSource`), `MediaService.Of(WallSession)`, `MediaOrigin {Path, Element}` (`Media/Runtime/Service/MediaSet.cs:32`), `MediaItemSettings {leaving, stage_3d, invitations}` (`MediaKitData.cs:54`). |
| Events | existe: `AppShell/Runtime/AppMetricEvents.cs` `Build()` (Services, Wall, WallTime, Card, Find, Guide, Feedback register; **Media does not**). `MetricEventDecl(feature, evs[], block, what, owner)` + `MetricEventList.Register` (a duplicate feature throws) (`Services/Runtime/Rules/Study/MetricEventList.cs`); precedent `WallRegistrations.Register(MetricEventList)` (:78). Test `AppStudyTests:233` (the composed list). **Features `link` / `show`: nada encontrado** (rerun `grep -rn "\"link\"\|\"show\"" --include=*Registrations.cs`). |
| RegionDrawer | existe: `PoiEditor/Editor/Places/RegionDrawer.cs`: `Host {Picture, Regions, Add, Languages, Play, CanPlay, Indent, Nest}` (:40), statics `_control`, `_mode`, `_start`, `_region` (:56-60), `GetControlID(FocusType.Passive, picture)` (:67), drag guard `hotControl != control \|\| _control != control` (:147). Callers: `PoiEditor/Editor/Places/POIEditorToolWindow.CardContent.cs` (:401-433), `Media/Editor/MediaRecordRows.cs` (5.1 Details). Test `PoiEditor/Tests/EditMode/RegionDrawerTests.cs`. The MD-380 workaround in `MediaKitRows` 3.1.8 stays. |
| New names | nada encontrado: `class (MediaPointRule|BacklinkRule|LinkCheckRule|MediaShowTargets|ShowNearest)` and `point_label` under `Framework/**`. |

## Files
**Change:**
- `Media/Runtime/Data/MediaKinds.cs` `MediaPoint`:
  - `+ public float[] rect = new float[0];` (x, y, w, h 0-1);
  - `+ public float[] time = new float[0];` ([] none · [t] a moment · [from, to] an interval, seconds).
  - Header lines for both. The comment «p + 6 hex» becomes «a 3D/360 point's id: p + 6 hex; a picture's region keeps its own id».
- `Media/Runtime/Data/MediaRecords.cs`: `public class MediaRegion : MediaPoint { }` (its three fields come from the base; the comment says «a picture's point: the same JSON as U-DC16, plus what a point can hold»).
  - Check that `name` now carrying `[VisitorText]` is right for a region (visitors see detail names: yes); `WordCellsGuardTests` decides.
- `Media/Runtime/Data/MediaKitData.cs`: `MediaItemSettings.point_label = ""` (inherit; no default behaviour, MD-406 pending; comment «the point label's place: the developer's answer to MD-406 sets the options»).
- `Media/Runtime/Service/MediaSet.cs`: `MediaOrigin.Point` (string, "" none; constructor optional arg), MD-407 state.
- `Services/Runtime/Ui/Show/ShowNode.cs`:
  - `+ public string Asset = "";` (the media file a node shows, `RegionLookupRule.Key` form).
  - `+ public Func<string, string, string, Rect, ShowNode> Within = (prefix, id, name, rect01) => null;` (builds a child for a 0-1 sub-rect, set by whoever builds the node).
- `Services/Runtime/Ui/Show/ShowTargetRegistry.cs`: `Nearest(string path, string here)` → `ShowNearest {IReadOnlyList<ShowNode> Found; string Missing; string Why}` (MD-426), sharing `Walk`'s loop (refactor `Walk` to stop and report instead of duplicating it).
- `Services/Runtime/Ui/Show/ShowTarget.cs`: `Owners[Media]` and `Owners[Detail]` = «the Media domain».
- `Card/Runtime/Show/CardShowTargets.cs`:
  - `Prefixes` = {poi, s, b}.
  - `MediaNode` sets `Asset` (the picture's key) and `Within` (today's `DetailNode` body, parameterised by id, name and natural rect).
  - `public ShowNode BlockPicture(ShowNode block, string id)` = today's `m:` case under a block.
  - `Children` of a picture leaves Card (Media answers).
  - `DetailNode` stays only as `Within`'s body; `MediaKind`/`DetailKind` constants stay (GuideShowRows reads them).
- `AppShell/Runtime/AppShowTargets.cs`: both `Build` overloads add `new MediaShowTargets(records, setOf, card.BlockPicture).RegisterInto(registry)`; the scene's `records` / `setOf` come from the scene session's `MediaService` (as `OfScene` finds the card host).
- `Media/Runtime/MediaRegistrations.cs`: `Register(MetricEventList)`: feature `link`, evs `open`, `missing` (MD-428 words, owner «Media», block `U-MD16`).
- `Services/Runtime/ServicesRegistrations.cs`: feature `show`, ev `missing`.
- `AppShell/Runtime/AppMetricEvents.cs`: `TileStories.Media.MediaRegistrations.Register(events);`.
- `PoiEditor/Editor/Places/RegionDrawer.cs`:
  - `Host.Key`;
  - `_control` → `_dragKey` (string) + the control id from `GetControlID(("region:" + key).GetHashCode(), FocusType.Passive, picture)`;
  - the drag guard compares `_dragKey == host.Key` while `hotControl` is held.
  - Callers set `Key` (`POIEditorToolWindow.CardContent.cs`, `MediaRecordRows.cs`).

**Create:**
- `Media/Runtime/Rules/MediaPointRule.cs` (pure):
  - `All(MediaRecord r)` → (point, home: `regions` | `panorama` | `model`) in that order.
  - `PrefixOf(home)` → `d` | `p`.
  - `Where(MediaPoint p)` → `Rect` | `Time` | `Direction` | `Part` | `At` | `None`.
  - `Find(r, id)`.
  - `NewId(r)` → `p` + 6 hex not used in the record (never reused: also skip ids named in any `opens` of the record).
  - `Time(p)` → (from, to) with from = to for a moment.
- `Media/Runtime/Rules/BacklinkRule.cs` (pure): `Of(IReadOnlyList<MediaRecord> records, Func<MediaRecord, string> rootOf, Func<string, string, string> absolute)` → `IReadOnlyDictionary<string, IReadOnlyList<(string record, string point)>>`.
  - Inputs: every point's `opens` + every `MediaPart.opens`.
  - `absolute(opens, here)` = the path read under `here` (the registry's rule, handed in).
- `Media/Runtime/Rules/LinkCheckRule.cs` (pure): `Broken(records, rootOf, Func<string, string, ShowNearest> nearest)` → list of (record, point, ShowNearest). An empty `opens` is never broken.
- `Media/Runtime/Show/MediaShowTargets.cs` (`IShowResolver`; not under Rules: it builds nodes):
  - Constructor: `(Func<IReadOnlyList<MediaRecord>> records, Func<string, MediaSet> setOf, Func<ShowNode, string, ShowNode> blockPicture)`.
  - `Prefixes` {m, d, p}; `RegisterInto(registry)`.
  - **Resolve:**
    - `m` under a block → `blockPicture(parent, id)`;
    - `m` under `poi:`/`w:` → the record node when the record is in `setOf(subject)` (Kind `item`, Name = the record's `name` or its file name, Asset = its file; Reach None and Show → false until U-MD6);
    - `d` under a node with `Asset` → the point of `RegionLookupRule.RecordOf(records, Asset)` by id → `parent.Within("d", id, name, rect or whole)`, and when `Within` returns null a plain node (Kind `point`, no rect);
    - `p` under an `item` node of a model/panorama → a plain point node (Kind `point`).
    - An unknown id: no error text (the registry names what exists, as today).
  - **Children:** block-picture nodes and item nodes → their points as above.
  - The header names MD-411/425.
- **Tests:**
  - `Media/Tests/EditMode/`: `MediaPointDataTests` (old region JSON byte-identical; a point with rect + time round-trips; `MediaRegion` is a `MediaPoint`), `MediaPointRuleTests`, `BacklinkRuleTests`, `LinkCheckRuleTests`, `MediaShowTargetsTests`.
  - `Services/Tests/EditMode/ShowNearestTests.cs`.

## Data examples
- **Old record:** `{"id":"m_painting_1","kind":"picture","file":"images/paco_before_1755.jpg","regions":[{"id":"torreao","name":[{"lang":"en","value":"the tower"}],"rect":[0.1,0.2,0.3,0.4]}]}` → reads; `CanonicalJsonWriter.WithoutDefaults` writes the same bytes.
- **Video moment:** `{"id":"m_painting_3","kind":"video","file":"video/tiles.mp4","regions":[{"id":"kiln","name":[{"lang":"en","value":"The kiln"}],"time":[12.5],"opens":"poi:fabric/m:m_fabric_2"}]}`
  - `MediaPointRule.Where` = Time.
  - `BacklinkRule`: `poi:fabric/m:m_fabric_2` ← (m_painting_3, kiln).
- **Interval:** `"time":[30,42]` → (30, 42).
- **360 point:** `"panorama":{"points":[{"id":"p1a2b3c","yaw":40,"pitch":-5,"opens":"m:m_painting_1/d:torreao"}]}` read under `poi:painting` → absolute `poi:painting/m:m_painting_1/d:torreao`.
- **Nearest:** `poi:painting/m:m_gone/d:x` → Found [poi:painting], Missing `m:m_gone`, Why «no m:m_gone in Painting; there is: …». A whole path → Missing «». `poi:nowhere/b:x` → Found [], Missing `poi:nowhere`.
- **Addresses:**
  - `poi:painting/b:b_gal/m:1/d:torreao` resolves exactly as today (name, rect, Show).
  - `poi:painting/m:m_painting_1` resolves when the record is in painting's set (explicit or implicit), else the error names the set's items.

## Steps
1. **Data** (point fields, the region subclass, `point_label`, `MediaOrigin.Point`) + `MediaPointDataTests`; compile.
2. **Pure rules** + fixtures.
3. **`Nearest`** (the `Walk` refactor) + `ShowNearestTests`; `ShowTargetRegistryTests` green with no change.
4. **Addresses:**
   - `ShowNode.Asset/Within`, Card's `BlockPicture` + `Within`, `MediaShowTargets`, the AppShell composition, the Owners.
   - Run `ShowTargetRegistryTests` (unchanged), `MediaShowTargetsTests`, and the PlayMode neighbours.
   - **Planted break:** Card's `MediaNode` without `Asset` → the detail case of `ShowTargetRegistryTests` red; restore.
5. **Events** + `AppStudyTests` (the composed list).
6. **RegionDrawer:** write the real-click test first (drag, insert a row above mid-drag, finish the drag: the region moved), see it red, then fix.
7. The whole filter; copy the XML.

## Tests (feature tier)
- **EditMode new:** `MediaPointDataTests`, `MediaPointRuleTests`, `BacklinkRuleTests`, `LinkCheckRuleTests`, `MediaShowTargetsTests`, `ShowNearestTests`.
- **EditMode changed:** `RegionDrawerTests` (+ the key drag case), `AppStudyTests` (+ link/show).
- **EditMode unchanged, must stay green:** `ShowTargetRegistryTests`, `RegionLookupRuleTests`, `MediaRegionsDataTests`, `MediaRecordDataTests`, `GuideShowRowsTests` (if present), `CompositionRootGuardTests`.
- **Guards:** `RulePurityTests`, `AssemblyLevelTests`, `DomainShapeTests`, `WordCellsGuardTests`, `StaticStateGuardTests`, `LiveSyncFieldMatrixTests` (new point fields need its rows or exclusions with reasons, as MD-418/422).
- **PlayMode neighbours** (through the registry): `CueFrameSceneTests`, `ShowPathSceneTests`, `GuideShowSceneTests`, `ShowFrameSceneTests`, `MediaServiceSceneTests`.
- **Planted break:** step 4. Seen red once.
- **Filters:**
  - Check each class's namespace on disk.
  - EditMode `TileStories.Editor.Tests.<Class>`; PlayMode `TileStories.Tests.<Class>`.
  - No CORE, no FULL.
- **Run rules:**
  - Heavy lock, ≥ 1.5 GB free.
  - Restart Unity if it has been up > 12 h.
  - Wait on the Editor log's `[TestRun] ended`.
  - Copy `TestResults.xml` after each run.

## See first
- MD17 study page: the data table (the «where» per kind), the address list, the «not found» flow, the code list (MD-416).
- DC: `decisions/detail-card.md` DC-211/212/213/244/245 (the show registry, details, the errors that name what exists); U-DC16 plan (`plans/U-DC/`).
- **Code:** every file in «What exists», plus `GuideShowRows.cs` (how 7.5 names kinds), `CueFrameSceneTests.cs` (a cue resolving a detail), `MediaKitRows.cs` 3.1.8 (the MD-380 workaround).

## Out of scope
- **U-MD16b (Editor, no looks):** the 5.1 «Points & links (N)» table (MD-412) and the 9.6 Data checks line for broken links, both read from `LinkCheckRule` and `MediaPointRule`.
- **Skins:**
  - the Point marker, the label and the Missing notice (U-MD2b);
  - showing a point on a photo (U-MD6), video/audio (U-MD7), 3D/360 (U-MD8), the wall (U-MD10/11);
  - «Also in» (U-MD6);
  - entries (U-MD12).
- **Emitting the events** (the blocks that open links).
- **Pending the developer:** MD-406 options, MD-407 depth behaviour, MD-414 (any hotspot change).
- **Converting `panorama.links` into points:** nothing is written today; a move only if a record ever has links.
- **The 3D/360 tap thresholds** (U-MD8).

## Stop condition
Stop and report when any of these happens:
- All of the above is green in the copied XML and LivingRoom `Data/` is clean.
- Any `ShowTargetRegistryTests` case changes its result: revert step 4 and report (never edit an existing case to pass).
- A guard goes red and needs a change outside these files: report it; do not widen.
- `MediaRegion : MediaPoint` changes any written JSON: stop, report the diff, and propose keeping `MediaRegion` separate with the new fields copied (a `[!]`).

## Report
`round-close`, plus:
- the ID checklist;
- the point shape as built (one line per field);
- `MediaShowTargets`' resolve table (prefix × parent → node);
- `Nearest`'s API;
- the event declarations;
- the RegionDrawer red → green evidence;
- the XML paths;
- tokens used;
- learning notes.

Questions go in the report, each with your recommendation; then go on.
