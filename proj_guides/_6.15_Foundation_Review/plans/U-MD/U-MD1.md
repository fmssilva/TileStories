# U-MD1 · Media data + the one service · L · engine (no skin)
Shared rules + names + layers + the traced address: `_README.md` §1-§5. Gate: doc final validated 12 Dec (open). Base of every later U-MD block; runs before or beside U-MD2 (no dependency between them).

## Goal
Media becomes a domain with its own assembly. The record grows from U-DC16's slice into the whole record, a subject (a place, the whole wall; route and zone planned) hands a `MediaSet`, and one `MediaService` opens, steps and closes media back to its origin with one playback at a time. The app and the wall get their media files, and the Editor gets its home (1.2.12), the wall's media (3.1.8) and the record node (5.1). No view changes yet: today's card blocks keep drawing from their fields.
**Done =**
- `TileStories.Media` compiles at level 7. `AssemblyLevelTests`, `DomainShapeTests` and `CompositionRootGuardTests` are green.
- A LivingRoom place with no `media` field gives its implicit set in card order (print of the dev log line, or a test).
- Editor 1.2.12, 3.1.8 and 5.1 are shown in dark-skin prints: default width and 620 pt.
- The fixtures under Tests are green in the copied XML.

## Decisions (verbatim, ticked)
- [x] MD-17 · Dados novos: registo `spot`, `transcript`; `model_3d.rooms[]`, `phases[]`; `panorama_360.room`, `north`, `links[]` · rec. · → em parte substituída por MD-56, MD-80 (saem rooms[] e phases[])
- [x] MD-19 · Lugar pobre: sem Timeline com < 3 datados; sem Rooms sem divisões; sem See the area sem georreferência · rec. · → em parte substituída por MD-56 (sem Partes em vez de sem Rooms)
- [x] MD-24 · Média = domínio próprio com «esqueleto» pronto a usar, como o world container: tokens + componentes na tab App e o fluxo inteiro (vistas, visualizadores, Timeline, 3D/360/zona) dentro da Média; os clientes só o usam · Dev 09 dez · MD3
- [x] MD-25 · Matriz anfitriões × sujeitos: anfitriões = cartão (inteiro, meio, Mini), tablet, parede, On tap; sujeitos = um lugar, um percurso, uma zona/área da parede, a parede inteira · Dev 09 dez · MD3 · [!] DC-25 (Sub-row da Média no cartão) perde para MD-129 → ronda DC (MD-260)
- [x] MD-26 · Tab App 1.2.12 «Media kit»: regras gerais, Apresentações (Na folha · Sobre a câmara · No mundo · Pequeno), Visualizador, Palcos, Quem usa; a parede só muda em 3.1.8 · rec. · MD3 · → em parte substituída por MD-244 (as partes do 1.2.12)
- [x] MD-27 · Um só `MediaService` (Open · Go · Back · Close de volta à origem), uma reprodução de cada vez, eventos para o contexto do guia · rec. · MD3
- [x] MD-28 · Contrato do cliente: o sujeito entrega um `MediaSet {subject, items[], stages, axis}`; o anfitrião entrega origem, apresentações e faixa; nenhum anfitrião desenha peças da Média · rec. · MD3
- [x] MD-29 · Matriz: piloto = coluna «um lugar» + parede inteira × parede; percurso, zona e página da parede planeados (Editor e dados) · rec. · MD3
- [x] MD-30 · Código: `Framework/Media/Runtime/` (assembly própria entre Geo e Card) + `IMediaPort` em Services (o On tap no Wall abre a Média); migração §11.3; componentes do kit em `Services/Runtime/Ui/Components/Media/` · rec. · MD3 (MD-18 ✅)
- [x] MD-31 · (Dev 09 dez ✅ juntar 4.6 + 5.2 no 1.2.12: esqueletos/templates num sítio, clientes instanciam nos seus domínios) Editor: 3.3.4 = casa do conjunto do lugar; novos 3.2 › Its media e 6.1 › Its media; 4.6 Media viewer e 5.2 The presentation passam para 1.2.12 · rec., por confirmar (muda nós) · MD3
- [x] MD-32 · Dados: `app/media.json` (novo) + parede `Data/media.json` (só mudanças); conjuntos no ficheiro do sujeito; um percurso lê a média dos seus lugares, nunca copia · rec. · MD3
- [x] MD-38 · Sujeitos planeados (percurso, zona, Timeline da parede inteira) só no Editor e nos dados; usam o kit sem mudança, o sujeito só dá o conjunto · rec. · MD4
- [x] MD-81 · Pilha de páginas: ‹ recua um nível, migalha diz onde estás (3D › Animações › O terramoto › Nos azulejos), ✕ fecha tudo e volta à parede (MediaService.Back) · rec. · MD6 · → em parte substituída por MD-114, MD-136 (sem migalha)
- [x] MD-109 · Por lugar: fotos 5-30, vídeo 0-3, áudio 0-3, antes e agora 0-3, animações 0-5 = coleções (filtro); 3D 0-1 e 360 0-2 = um só (importa a vista de entrada; vários 360 ligam-se por ligações) · rec. · MD8
- [x] MD-111 · Carrossel do item = a lista da galeria ao abrir (com o filtro); de fora da galeria (bloco, guia, On tap, parede, Sub-row 3D/360) = All; miniaturas com a marca do tipo (0:55 · 3D · 360° · ⇆ · ✦ · ♪); deslizar só nos tipos sem arrastar próprio · código `CarouselRule` (puro) · dados sessão `MediaState {list, item}` · rec. · MD8 · → em parte substituída por MD-247 (o carrossel = a barra de itens)
- [x] MD-113 · Grafo: Lugar 1:1 conjunto; conjunto N:N registo (casa = 1); registo 1:N pormenor, 1:N bloco About, 0..1 «agora», 0..1 região da parede; animação N:1 base (foto, vídeo, 3D ou região) + dona 0..1 + predefinição de efeito N:1 (o mesmo efeito em várias médias = vários registos, nunca N:N); parte do 3D abre ≤ 1 modelo; jogo N:1 registo · dados registo da animação `{kind:"animation", base:{m|p|w}, owner, preset, styles[], calm}` · rec. · MD8
- [x] MD-114 · Profundidade: máx. 4 níveis (Galeria › Item › Lay it on the wall › Compose); Animate não empilha (estado da página); Lay it on the wall nunca dentro de outro; Compose é o último (só Share sai); ✕ volta à origem (cartão, balão, parede) · estende MD-81/101 · rec. · MD8 · → em parte substituída por MD-226 (o mundo é um lugar da mesma página, não um nível)
- [x] MD-244 · Esqueletos no Editor (comentário f): 1.2.8 Page templates (geral: zonas cabeça · linha · palco · linhas · palavras · barra; Places Screen · World; Help for the visitor) → esqueleto do domínio (1.2.12 Media kit: Media gallery page · Media item page · Media tab = a galeria como secção · Media preview block = Best of) → clientes (3.1 a parede, 3.2 uma zona, 3.3.4 um POI, 6.1 um percurso) só entregam o `MediaSet`; o mesmo para About (4.3), Stories (6.4), Games (6.2), Guide (7.2); nenhuma opção duplicada · rec. · MD14 (comentário f)
- [x] MD-270 · Um só campo para «na parede»: o registo diz `world {verb, w?}` (MD-196); sai `lay_on_wall` Off · Visita · Jogo (MD-104/160); «On the wall» existe em todos os itens (MD-230), com `w:` encaixa com as ajudas (MD-250), sem `w:` flutua; o jogo de pousar e os níveis (MD-122) são dos Jogos («Put it in place», MD-227) · Editor 5.1 › In the world (verbo, sítio) · rec. · MD-FINAL (conflito MD-104 ↔ MD-227/230/250)
- [x] MD-273 · A MD4 junta-se (MD-70): ficam a média da parede inteira em 3.1.8 «The wall's media» (o conjunto + «This wall changes», vazio = tab App), o som da zona no Mini (3.2 › Its sound), as fontes por sujeito `Media/Runtime/Sets/` (Place · Route · Zone · Wall) e o movimento «abre a crescer da peça de origem e volta a ela» (OpenFromOrigin; Reduzir movimento = sem animar); o resto da MD4 está nas linhas MD-25..39 ou substituído (MD-34, 36, 37, 26) · rec. · MD-FINAL
- [x] MD-275 · Guia IA nas páginas da Média = as peças já feitas no DC (painel do guia, botão Avatar, Mini, mostrar, mão, frase acesa); os desenhos do Guia nas maquetas da Média são só esboço; nunca uma segunda versão · Dev 12 dez «usar o que já está feito do domínio DC» · dono DC
- [x] MD-279 · Merge com o DC: cada bloco U-MD confirma o que o DC já construiu (U-DC4..22) e ajusta em vez de duplicar; a ronda de adaptação (MD-260, U-MD15) lista cada peça DC tocada · Dev 12 dez
- [x] Dev 12 dez (media.md › Decisões): uma só folha … Regra geral: reutilizar e melhorar os esqueletos que existem e fundir duplicados (moldura, pinça, reprodução, cartão na parede) → here: reprodução (one playback owner)
- [x] MD-300 · Os intervalos dos períodos são as eras da parede (8.2 Terms, kind Era); o registo guarda só `depicts` (ano ou era), nunca eras próprias · rec. · U-MD packets (colheita R4·6) · U-MD1/U-MD4
- [x] MD-302 · Conjunto implícito: sem `media.items[]` no lugar, o conjunto = as médias dos blocos do cartão pela ordem do cartão, cada ficheiro casado com o seu registo por `file`; sem registo = registo só em memória (tipo pelo ficheiro); o Editor só grava um registo quando o autor lhe dá alguma coisa (como as regiões, DC-241); repetidos pelo ficheiro saem · rec. · U-MD packets (auditoria) · U-MD1
- [x] MD-303 · Audio Guide e Antes/depois → registos num movimento único do Editor (`MediaRecordsMove`, como o `WorldDocumentMove`), corrido no bloco que muda a vista (U-MD6 então e agora, U-MD7 áudio), nunca antes; o U-MD1 dá só o esquema e o ensaio (o `WallDataMigrator` migra um ficheiro de cada vez e não cria registos) · rec. · U-MD packets (auditoria; afina MD-110 e o plano) · U-MD1
- [x] MD-311 · Regra «reutilizar e fundir» (Dev 12 dez) aplicada aos duplicados do código: moldura = `TsMediaFrame` (o `MediaFrame` do cartão passa a cliente, DC-224, U-MD6); pinça = `PinchRule` (o `ZoomPanSurface`/`ZoomPanRule` leem-no, U-MD6); reprodução = `MediaService` (o `CardSoundRule` passa a `PlaybackRule` no U-MD1, os coordenadores entram no U-MD7); cartão na parede = o `CardOnWallView` cresce para anfitrião da World page (U-MD3); folha = `TsSheet` (U-MD3) · rec. · U-MD packets (Dev 12 dez) · U-MD1/U-MD3/U-MD6/U-MD7
- [x] MD-313 · Ficheiros: `app/media.json` (família `app.media`) + parede `media-kit.json` (família `media-kit`: o conjunto da parede inteira, 3.1.8, + «This wall changes»); os registos ficam na família «media» (`media/<id>.json`, U-DC16); muda o «Data/media.json» do MD-32 (a família «media» já existe) · rec. · U-MD packets (Q1, OK do Arquiteto) · U-MD1
- [x] MD-314 · Assembly `TileStories.Media` no nível 7 (`AssemblyLevelTests`), refere Data · Services · Services.Ui · LookKit · Wall · WallTime (Geo só no U-MD13); Card, Guide e AppShell referem-na; o registo fica em TileStories.Data (asmref); afina MD-30 («entre Geo e Card») · rec. · U-MD packets (Q9, OK do Arquiteto) · U-MD1
- [x] MD-317 · `MediaKind` fica tipos de ficheiro; animação é `kind` do registo e «então e agora» = foto com `then_now` (MD-110) · rec. · U-MD packets (Q5, OK do Arquiteto) · U-MD1

### ID checklist
- **Applied here:** MD-17 (spot, transcript, panorama room/north/links; rooms[]/phases[] out per MD-56/80). MD-24/30/314 (assembly). MD-27/28 (service + contract). MD-32/313 (files). MD-81/114 (depth 4, ✕ to origin). MD-109 (counts per kind = `MediaKindsRule`). MD-111 (`CarouselRule` + `MediaState`; the strip UI → MD-247 in U-MD3). MD-113 (graph + animation record). MD-270 (`world {verb, w?}`). MD-273 (Sets/ and the 3.1.8 node; OpenFromOrigin = the FX call, used from U-MD3). MD-300, 302, 303, 311 (playback), 317.
- **Editor rows only, no runtime:** MD-29/38 (route, zone and whole-wall timeline appear in the Editor and in data only). MD-26/31/244 (1.2.12 skeleton, moves from 4.6/5.2).
- **Kept as is:** MD-19 (poor place). This block gives the counts (`MediaKindsRule.Counts`); the gallery reads them in U-MD4.
- **Kept as is:** MD-25 (matrix). It is the reason for `MediaSet` + `MediaOrigin`; no host is built here.
- **Kept as is:** MD-275, MD-279. No guide or DC piece is touched; `RegionLookupRule`, `RegionDrawer` and family "media" are reused.
- **[!] Conflict:** MD-32 «parede `Data/media.json`» → MD-313: `media-kit.json`, because "media" is the built records family.

## Depends on (built)
- U-DC16 (502c120). Records and media regions:
  - `MediaRecord {id, kind, file, regions}`, `MediaRegion` (`Media/Runtime/Data/MediaRecords.cs`, asmref → TileStories.Data).
  - `WallRegistrations.Media` (`WallItemsFamily<MediaRecord>("media", "media", 1, …)`).
  - `RegionLookupRule` (`Card/Runtime/Rules/Show/`): `RecordOf(media, file)`, `NewRecordId(media, place)` → `m_<place>_<n>`.
  - `RegionDrawer` (`PoiEditor/Editor/Places/`).
- `CardHost.MediaRecords` / `UseMedia` and `Card/Editor/LivePlayModeMediaApplier`: reads and live pushes.
- `WorldDocumentMove` (`Wall/Editor/WorldDocumentMove.cs`): the one-time-move precedent for MD-303.
- `AppDocumentFamilies` (`AppShell/Runtime/`): the place where domains register their families.

## See first
Look source: no skin in this block. Rounds, all of them:
- **Doc final:**
  - a · «O fluxo inteiro» and «O melhor print de cada passo»
  - c · «Mapa de esqueletos»
  - d · «Editor» (the 1.2.12 row table «Linhas da Média»)
  - e · «Código»
  - f · «Dados»
  - g · «Conflitos e lacunas»
  - h · «Blocos Unity»
- **R1** (§1 «A Média no cartão e a Timeline»; §2 «Os visualizadores sobre a câmara»; §3 «3D, divisões e 360»; «Por peça: as quatro dimensões»):
  - `00_graph` (the first graph)
  - `16_poor` (poor place = mosaic only, MD-19)
  - `01_media_card`
  - `12_360` (mini-plan, links)
  - `08_audio` (transcript)
- **R2 (MD5):**
  - `m5_graph` (structure)
  - `m5_3d_parts` / `m5_3d_part_tapped` (parts[])
  - `m5_fx_*` (animation presets)
- **R3:**
  - `m6_graph`, `m6_w_graph` (the flow graphs)
  - `m6_a_stack` (the page stack 3D › Animations › The earthquake › On its tiles; ‹ one level, MD-81)
- **R4:** `m7_ab_up`, `m7_ab_stack` (about blocks; a link to an open page returns to it, MD-101).
- **R5** («R5 · Verificação global dos esqueletos»):
  - `m8_g_data`, `m8_g_flow` (the N:N graph, MD-113)
  - `m8_a_all` / `m8_a_anim` / `m8_a_3d` (one gallery; 3D/360 open the item at once = `single_opens`)
- **R6** («Verificação global»): `m9_g_data`, `m9_g_flow`, `m9_matrix` (hosts × subjects, MD-25).
- **R9** («R9 · 3 · ESTUDO FUNDO … uma árvore»): `m12_tree`, `m12_flow`, `m12_fl_direct` / `m12_fl_enter` / `m12_fl_ontap` / `m12_fl_wall` (entries and origins → `MediaOrigin`).
- **R10:** `m13_flow` («O grafo de todos os caminhos»).
- **R11** («R11 · 4 · Todos os botões → o que acontece»): `m14_flow` (button → result table).
- **R12:** `m15_flow`.
- **MD4** (`md4_media_kit/`):
  - `00_matrix` (presentations × subjects)
  - `06_route_card`, `08_zone_ontap`, `10_wall_timeline`, `11_wall_area` (planned subjects)
  - `12_editor_1212` (the 1.2.12 node)
- **Doc final best prints:** `m10_b_rec`, `m13_ot_rec`.

## Lab source to port
- `media/` model and rules in the Lab exist only as mockups (the MD rounds used injected mockups, «nada gravado no src», R7 j). There is no Lab parity test. Numbers come from the lines above and from doc final f.

## Unity today
- **Exists, extend:**
  - `Media/Runtime/Data/MediaRecords.cs` (existe: U-DC16). Extend `MediaRecord` in place, never migrate (its header says so).
    - Keep: `id`, `kind` ("picture" default), `file` (still the match key with a block's asset), `regions`.
    - Add:
      - `caption`, `credit` (`[VisitorText, Scoped(ScopeKind.Words)] List<ScopeCell>`).
      - `depicts` (string year or era key read by WallTime `DepictsRule`; the head's «type · date», MD-272).
      - `chapters` (`List<MediaChapter {float at; [Scoped Words] name}>`).
      - `transcript` (vtt path) + `transcript_by_language` (`List<StringPair>`, as `BlockFieldValue.asset_by_language`).
      - `highlight` (bool).
      - `then_now` (`MediaThenNow {string now}`: `m_…` or `"wall"`, MD-110).
      - `parts` (`List<MediaPart {id; [Scoped Words] name; string opens}>`, a 3D part opens ≤ 1 model, MD-113).
      - `panorama` (`MediaPanorama {room, north (deg), links[] {to, yaw, pitch}}`, MD-17).
      - `world` (`MediaWorld {verb: "fit"|"float"|"pass"|"over"; w; depth; path}`, MD-270/196; default `fit` with `w`, else `float`).
      - `spot` (`MediaSpot {lat, lon, heading}`: where it was taken ≠ `w`).
      - `about` (`List<BlockInstanceData>`: the card's own block instances, MD-101/118; `Card/Runtime/Data/CardConfigData.cs` is in TileStories.Data).
      - `animation` (`MediaAnimation {base {m|p|w}, owner, preset, styles[], calm, loops, about}`, MD-113).
    - `kind` values: `picture` · `video` · `audio` · `model` · `panorama` · `animation`. Then & now = a picture with `then_now` (MD-110, MD-317).
  - `Wall/Runtime/WallData/WallRegistrations.cs` `Media` family (existe: Wall, built U-DC16). It stays, with its folder and version 1. The new fields are additive (JsonUtility defaults), so there is no step.
  - `Wall/Runtime/Data/PlaceData.cs` `POIData` (existe: Wall). It gains `public PlaceMediaSet media = new();` beside `card` and `tour` (precedent `tour` = `GuideScript` from Guide/Runtime/Data), plus the null-guard in `OnAfterDeserialize`. Absent = implicit set (MD-302). The place family stays v3 (additive).
  - `Card/Runtime/Sheet/CardHost.cs` (existe: Card).
    - `MediaRecords` and `UseMedia` delegate to `MediaService.Of(session)`; the read moves there (one reader).
    - Callers stay: `CardShowTargets`, `GuideShowRows`, `POIEditorToolWindow.CardContent`, `LivePlayModeMediaApplier`, and the PlayMode tests that call `UseMedia`.
  - `Card/Runtime/Rules/Video/CardSoundRule.cs` (existe: Card) **moves** to `Media/Runtime/Rules/PlaybackRule.cs`.
    - Today's `Decide(audioWas, audio, videoWas, video)` keeps its behaviour, generalised to N players (the one that just started wins; on a tie the video wins).
    - `CardSoundCoordinator` calls `PlaybackRule` until U-MD7 folds it into `MediaService`. No copy is left in Card.
    - `CardVideoRulesTests`' CardSoundRule cases move to `PlaybackRuleTests`.
  - `Card/Editor/LivePlayModeMediaApplier.cs` (existe): pushes into `MediaService.Of(session).UseRecords(...)`.
  - `TestKit/EditMode/AssemblyLevelTests.cs` (existe): `Levels["TileStories.Media"] = 7` (Find is 7 too; neither references the other) and the list at line ~126.
  - `TestKit/EditMode/Guards/DomainShapeTests.cs` (existe): no change. Media must satisfy it:
    - `Media/Tests/EditMode` asmref → Editor.Tests, `Media/Tests/PlayMode` → Tests.Runtime, `Media/Editor` → Editor.
    - AppShell, Editor, Editor.Tests, Tests.Runtime and DevTools reference `TileStories.Media`.
  - `AppShell/Runtime/AppDocumentFamilies.cs` (existe): `MediaRegistrations.Register(families);`.
- **New** (nada encontrado: `class|interface|struct MediaService|IMediaPort|MediaSet|MediaState|PlaceMediaSet|AppMediaDocument|MediaKitDocument|PlaybackRule|CarouselRule|MediaHighlightsRule|MediaDepthRule|MediaKindsRule|PlaceMediaSource|WallMediaSource|MediaKitRows` under `Framework/**`):
  - `Media/Runtime/TileStories.Media.asmdef`: root namespace `TileStories.Media`; references Data, Services, Services.Ui, LookKit, Wall, WallTime.
  - `Media/Runtime/Data/MediaSets.cs`:
    - `PlaceMediaSet {List<string> items}`.
  - `Media/Runtime/Data/MediaKitData.cs`:
    - `AppMediaDocument` (format `app.media`): `gallery {bool subrow=false; bool single_opens=false; List<string> kinds_order; string filter_bar_look="subrow"; periods {look="header", inner_open="closed"}; float[] world_breaks={400,280}; bool collapse=true}`, `item {leaving="mini"}` (MD-274), `animate {filter="by_group", view="list"}`. An empty field means the framework's.
    - `MediaKitDocument` (format `media-kit`): `set {items[]}` (the whole wall) + `changes` (the same shape as the app's; empty = the app's).
  - `Media/Runtime/MediaRegistrations.cs`:
    - `AppMedia = new WallDocumentFamily<AppMediaDocument>("app.media", "app/media.json", 1, "Media", WallDocumentScope.App)`.
    - `Kit = new WallDocumentFamily<MediaKitDocument>("media-kit", "media-kit.json", 1, "Media", WallDocumentScope.Wall)`.
    - `Register(families)`.
  - `Services/Runtime/Media/IMediaPort.cs`: `bool Open(string subject, string itemId, string originPath)`, `bool Close()`, `bool IsOpen`. It is set by the AppShell root (a static `MediaPort.Current`, like `AppShowTargets.Current`). Wall's On tap and the Guide call it.
  - `Media/Runtime/Service/MediaSet.cs`:
    - `MediaSet {string Subject; IReadOnlyList<MediaRecord> Items; string[] Stages; string Axis}`, the client contract of MD-28. Hosts give `MediaOrigin {string Path; VisualElement Element}` (the element is null in the world).
  - `Media/Runtime/Service/MediaState.cs`: `MediaState {IReadOnlyList<string> List; string Item; int Columns}` (V, session).
  - `Media/Runtime/Service/MediaService.cs`, a MonoBehaviour on the session object (`MediaService.Of(WallSession)`, as `CardHost.Of`):
    - `Records` (read once, the read moved from CardHost) and `UseRecords(...)`.
    - `SetOf(string subject)`, via the sources.
    - `Open(MediaSet, string item, MediaOrigin)` pushes a level (`MediaDepthRule`, max 4).
    - `Go(int step)` / `Go(string item)` move inside `State.List` (`CarouselRule`).
    - `Back()` pops one level. `Close()` closes all and returns to the origin; the caller runs `UiEffects.CloseToOrigin` with `Origin.Element`.
    - `Playing` and `Play(IMediaPlayer)`: `PlaybackRule` decides who pauses.
    - Events `Opened`, `Changed`, `Closed`, `PlaybackChanged` (the guide's context, MD-27).
    - It implements `IMediaPort`.
  - `Media/Runtime/Service/IMediaPlayer.cs`: `bool Playing`, `void Pause()`, `event Action Changed`. The card's `ICardAudio` / `ICardVideo` adapters register in U-MD7; until then the card's coordinator calls `PlaybackRule` directly.
  - `Media/Runtime/Sets/`:
    - `PlaceMediaSource.Set(POIData place, IReadOnlyList<MediaRecord> records)`: explicit `media.items` in order; absent = every media asset of the place's card blocks in card order (gallery items, picture, before_after's `before`, video, audio_guide `clip`, model_3d, panorama_360, zoom_image, hotspot_image), each matched to its record by `file` (`RegionLookupRule.RecordOf`). No record = an in-memory record `{id: "", kind from MediaPathRule.KindOfExtension, file}`. Duplicates by file are dropped (MD-302).
    - `WallMediaSource.Set(MediaKitDocument kit, records)`.
    - `RouteMediaSource` and `ZoneMediaSource` are absent (planned: Editor + data only, MD-29/38).
  - `Media/Runtime/Rules/` (pure, `RulePurityTests` covers the folder):
    - `PlaybackRule` (moved).
    - `CarouselRule.ListFor(MediaSet set, string filterKind, string origin)` → `IReadOnlyList<string>`: from the gallery = the filtered list; from anywhere else = All (MD-111). `Next(list, item, step)`. `Mark(record)` → «0:55» · «3D» · «360°» · «⇆» · «✦» · «♪».
    - `MediaHighlightsRule.Pick(set, max)`: order animation · 3D · then&now · 360 · video, then starred photos (R6·4); `Blocks(set, cardLength)` (MD-142).
    - `MediaDepthRule.CanPush(stack, kind)`: max 4; Animate never stacks; Lay it on the wall never inside another; Compose last (MD-114).
    - `MediaKindsRule.Counts(set)` and `KindOf(record)` (then&now = picture + `then_now`), plus the per-place limits of MD-109 as Editor warnings (licences-style: warn, never block).
  - `Media/Editor/MediaKitRows.cs` (Editor, `[EditorRow]` + bound rows) and `Media/Editor/MediaRecordsMove.cs`:
    - MD-303: a one-time move used by U-MD6 and U-MD7, written here with its dry-run test only.
    - What it does: audio_guide → records with `transcript`; before_after → a picture record with `then_now`. The place's `media.items` are filled.
    - This block does not run it on LivingRoom.

## Data
- **F:** `AppMediaDocument` defaults (above), depth 4, the kinds order `3D · 360° · Animations · Then & now · Photos · Videos · Audio` (MD-128).
- **A:** `app/media.json`. LivingRoom has none; it reads as defaults and the first save writes it.
- **P:**
  - `media/<id>.json`: records, ids `m_<place>_<n>` (`RegionLookupRule.NewRecordId`, never reused).
  - `places/<id>.json › media {items[]}`.
  - `media-kit.json {set, changes}`.
- **V:** `MediaState`, plus the service's stack.
- **Ranges** (MD-300): the periods' ranges are the wall's eras, `terms.json` kind Era (8.2). The record keeps only `depicts`; it never holds its own eras.

## Editor
- **1.2.12 Media kit** (index change):
  - Read-only foldouts for this block:
    - «Who uses»: each host and subject, with links: card 3.3.4/4.3, On tap 2.7, Guide 7.x, the wall 3.1.8, a zone 3.2, a route 6.1 (planned).
    - «Presentations»: On the sheet · Over the camera · In the world · Small, with their hosts.
  - Bound rows:
    - Gallery › Media Sub-row (`field: app.media:gallery.subrow`, Off default · On, MD-129).
    - Gallery › A single item opens directly (`gallery.single_opens`, Off default, MD-131; MD-109 On superseded).
    - Gallery › Kinds order (`gallery.kinds_order`, list, MD-128).
    - Item page › Leaving while playing (`item.leaving`, Mini default · Floating video, MD-274).
  - The Gallery look rows (periods, filter bar, breaks, collapse) come with U-MD4; Gestures (read only) with U-MD2.
  - Help: «The media kit, once for the app: how media open, show and play in every place that uses them. A wall changes only what it needs (3.1.8).»
- **3.1.8 The wall's media** (index change):
  - «The wall's set» (`field: media-kit:set.items`, a record picker list in the author's order).
  - «This wall changes» (the same rows as 1.2.12 through the one inherit helper: empty = the App tab's; precedent `WorldRows.Inherit`).
- **5.1 All media:**
  - «Each record» foldout per record (names, never ids):
    - kind (read only from the file)
    - file
    - caption, credit (language × depth cells)
    - depicts (a pick of the wall's eras and years, 8.2)
    - highlight ☆
    - Now (then & now: another picture · the wall, MD-110)
    - In the world (verb · place, MD-270)
    - Spot (lat, lon, heading)
    - chapters, transcript
    - About (the card's block editor reused: the same 4.3 block drawers, no copy)
    - Details: the `RegionDrawer` (built; U-DC16 «when Media builds 5.1»)
  - Animation and parts stay a read-only view until U-MD7/U-MD8.
  - «Used in N places» (exists as a row) is computed from the sets.
- **3.3.4 Media:** a view, as today. It lists the place's set (explicit or implicit), and each row links to 5.1. «Make this order the place's own» writes `media.items` (one Undo step).
- **Index change:**
  - new node 1.2.12 (`app.design-system.media-kit`) with the rows above, and node 3.1.8 (`places.the-wall.the-wall-s-media`);
  - 5.1 and 3.3.4 unity columns (README §4);
  - the `moved` entries for 4.6 `card.card-controls.picture-viewer-video-player` and 5.2 `library.media-looks.the-presentation` / `.picture-viewer` / `.the-video-player-s-options` (their rows return in U-MD6/U-MD7);
  - regenerate counts and EDITOR_INDEX.md.

## Steps
1. **Assembly.** The asmdef + `AssemblyLevelTests` level + the consumers' references; `DomainShapeTests` and `AssemblyLevelTests` green.
2. **Data.** Extend the record, add `PlaceMediaSet`, `AppMediaDocument`, `MediaKitDocument`; `MediaRegistrations`; round-trip tests.
3. **Pure rules.** `PlaybackRule` (moved, its tests moved), `CarouselRule`, `MediaHighlightsRule`, `MediaDepthRule`, `MediaKindsRule`, and the sources, each with tests.
4. **Service.** `MediaService` + `IMediaPort` + the AppShell root wiring. CardHost delegates; LivePlayModeMediaApplier pushes to the service.
5. **Editor.** 1.2.12 / 3.1.8 / 5.1 / 3.3.4 rows; `MediaRecordsMove` with a dry run only.
6. **Visual walk** (Editor only), then tests.

## Visual walk
1. 1.2.12 in dark skin, default width and 620 pt. Are the foldouts collapsed to their names, with names never ids? [yes/no]
2. Editing Gallery › Media Sub-row writes `app/media.json` (diff shown), and a Live Play Mode push reaches the service (log). [yes/no]
3. 3.1.8 shows «inherits · App tab» greyed on every empty field, and «Own · Reset» once set. [yes/no]
4. 5.1: a LivingRoom picture with regions opens with the same `RegionDrawer` as 3.3.6, with caption and credit per language × depth. [yes/no]
5. 3.3.4 for `painting`: does the implicit set list every media asset of its card in card order, each › to 5.1? [count = the card's media assets]
6. The per-place limit warnings (MD-109) read as warnings, never blocking. [yes/no]

## Tests (feature tier)
- **EditMode, new** (`Media/Tests/EditMode`, `[Category("Media")]`):
  - `MediaRecordDataTests`: every new field round-trips; an old U-DC16 record reads with defaults; `kind` default "picture"; `world` default.
  - `MediaKitDataTests`: app and kit round-trip; empty = defaults; the family ids `app.media` / `media-kit` are unique in the registry.
  - `PlaceMediaSourceTests`: explicit order; implicit order = card order; match by file; no record = in memory; duplicates dropped.
  - `PlaybackRuleTests`: today's CardSoundRule cases moved, plus a 3-player case.
  - `CarouselRuleTests`: from the gallery = filtered, elsewhere = All; marks per kind.
  - `MediaDepthRuleTests`: 4 max; Animate never stacks; Compose last.
  - `MediaHighlightsRuleTests`: R6 order; at most 1 extra «wow» block (MD-142).
  - `MediaServiceTests`: Open/Go/Back/Close; Close returns to the origin path; one playback; events in order.
  - `MediaRecordsMoveTests`: dry run on a copied `painting.json` gives the expected records and items; it writes nothing.
  - `MediaKitRowsTests`: rows bound; inherit shows the App value.
- **Changed:**
  - `CardVideoRulesTests`: the CardSoundRule cases leave.
  - `MediaRegionsDataTests` stays green, untouched.
- **Guards:** `AssemblyLevelTests`, `DomainShapeTests`, `DomainCategoryGuardTests`, `RulePurityTests`, `CompositionRootGuardTests`, `EditorRowBindingTests`, `WallDocumentFamilyTests`, `MediaSourceTests`, `AudioMediaTests`, `VideoMediaTests`.
- **PlayMode (new):** `MediaServiceSceneTests` (LivingRoom: `CardHost.Of(session).MediaRecords` equals `MediaService.Of(session).Records`; a Live push reaches both). Changed: none (the `UseMedia` callers keep working).
- **Planted break, seen red once:** the implicit set ignores card order → `PlaceMediaSourceTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.MediaRecordDataTests","TileStories.Editor.Tests.MediaKitDataTests","TileStories.Editor.Tests.PlaceMediaSourceTests","TileStories.Editor.Tests.PlaybackRuleTests","TileStories.Editor.Tests.CarouselRuleTests","TileStories.Editor.Tests.MediaDepthRuleTests","TileStories.Editor.Tests.MediaHighlightsRuleTests","TileStories.Editor.Tests.MediaServiceTests","TileStories.Editor.Tests.MediaRecordsMoveTests","TileStories.Editor.Tests.MediaKitRowsTests","TileStories.Editor.Tests.CardVideoRulesTests","TileStories.Editor.Tests.MediaRegionsDataTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.DomainShapeTests","TileStories.Editor.Tests.DomainCategoryGuardTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.CompositionRootGuardTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.WallDocumentFamilyTests","TileStories.Editor.Tests.MediaSourceTests","TileStories.Editor.Tests.AudioMediaTests","TileStories.Editor.Tests.VideoMediaTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.MediaServiceSceneTests"]`

## Risks / traps
- Two readers of the records: the read moves to `MediaService`, and CardHost delegates (never two caches).
- The asmref folder `Media/Runtime/Data` sits inside the asmdef folder and must stay in TileStories.Data (the record is data). Check that the asmref still wins after the asmdef is added: the compiled assembly of `MediaRecord` must be `TileStories.Data`.
- `CardSoundRule` is moved, not copied; grep for it after the move should show 0 hits outside the tests' history.
- POIData gets a new field. `WallDataFileMap` reads places by family, so no map change is needed; confirm that the Editor save writes `media` only when non-empty (JsonUtility writes defaults; the file diff on LivingRoom must stay empty).
- An id is a key: the implicit record (`id: ""`) is never written. The Editor writes a record only when the author gives it something (DC-241 precedent).

## Out of scope
- Every view and page (U-MD3+).
- Moving the players (U-MD7).
- Running `MediaRecordsMove` (U-MD6/U-MD7).
- `MediaShowTargets` (U-MD12).
- Route and zone sources (planned).
- Compose (Album).

## Report
round-close + ID checklist + the Editor prints + XML + the record schema as built (one line per field: type, default, layer).

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- Split: **U-MD1a** (data, assembly, registrations, records of the domain) = `U-MD1a_go.md` (the brief, with the record as built); **U-MD1b** = rules, sources, service, Editor rows, moves, Editor walk (outline at the end of `U-MD1a_go.md`).
- Record changes (MD-348..357): `depicts` → `when` (`List<TimeTag>`, MD-348); `panorama {room, floor}` out → `panorama {name, group, order, entry_view, north, links, points}` (MD-331); `parts` move into `model {entry_view, size_m, stands, parts, points, tour}` with `parts.when` (MD-332, 356); new `name`, `alt`, `focus` (MD-353), `preview` (MD-346, 352), `length` (MD-355), `spot` = `MediaSpot {w, model, node, lat, lon, facing_deg}` (MD-354); `animation.calm` and `animation.about` out (the look's calm, the record's about: MD-356, 357).
- `MediaKitDefaults` columns 2, range 1-6 (MD-338, was 1-4).
- 5.1 Editor «depicts (a pick of the wall's eras and years)» → «Depicts» row edits `when`: stops · years · moments; eras when the Time domain ports Era terms (MD-349).
- 5.1 an animation › Effect preset: a picker of Wall Life looks + «New look…» that creates the look in the Wall Life library (MD-357); this row is U-MD1b read-only, made live in U-MD7/U-MD9.

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): none (no skin); data meaning per screen in `_media.md` §2.4. Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).
