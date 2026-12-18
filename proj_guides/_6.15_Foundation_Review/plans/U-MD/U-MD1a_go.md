# U-MD1a · Media data: assembly, record, sets, app + wall files, registrations · M · engine (no skin, no rules, no service)
Brief for one worker round. Read whole, then `_README.md` §1-§5, `U-MD1.md` (the parent packet; this brief wins where they differ), `_ledger.md`, `proj_guides/domains/media/arquivo/decisions.md` whole (live + superseded lines), the U-MD1 handoff (`scratchpad/umd1_handoff.md`, its «Update 12 Dec» is binding). Worker rules: `__AI_worker.md`; skills `round-close`, `unity-test-run` (STEP 1). No Editor rows here, so no `editor-rows` and no visual walk; no PlayMode.

## Goal
Media becomes a domain with its own assembly and its whole data shape, as a framework (a palace, a square, a viewpoint, a statue, a bridge, a factory: MD-330). Nothing a visitor sees changes; no rule, source, service or Editor row yet (U-MD1b).
**Done =**
- `TileStories.Media` compiles at level 7; `AssemblyLevelTests`, `DomainShapeTests`, `CompositionRootGuardTests` green.
- Every new field round-trips; an old U-DC16 record (`{id, kind, file, regions}`) reads unchanged; LivingRoom `Data/` byte-identical after a load + save (no `media` written on places, no `app/media.json`, no `media-kit.json` created).
- `DOMAINS.md` Media row, `tools/notes.tsv` rows, the index lines (Architect applies) listed in the report.
- Fixtures below green in the copied `TestResults.xml`.

## Decisions (verbatim; tick each in the plan: applied / kept / N/A / [!])
- [ ] MD-11 · Áudio: transcrição sincronizada (tocar salta) + capítulo com `part` acende a parede · rec.
- [ ] MD-17 · Dados novos: registo `spot`, `transcript`; `model_3d.rooms[]`, `phases[]`; `panorama_360.room`, `north`, `links[]` · rec. · → em parte substituída por MD-56, MD-80 (saem rooms[] e phases[])
- [ ] MD-19 · Lugar pobre: sem Timeline com < 3 datados; sem Rooms sem divisões; sem See the area sem georreferência · rec. · → em parte substituída por MD-56 (sem Partes em vez de sem Rooms)
- [ ] MD-24 · Média = domínio próprio com «esqueleto» pronto a usar, como o world container: tokens + componentes na tab App e o fluxo inteiro (vistas, visualizadores, Timeline, 3D/360/zona) dentro da Média; os clientes só o usam · Dev 09 dez · MD3
- [ ] MD-30 · Código: `Framework/Media/Runtime/` (assembly própria entre Geo e Card) + `IMediaPort` em Services (o On tap no Wall abre a Média); migração §11.3; componentes do kit em `Services/Runtime/Ui/Components/Media/` · rec. · MD3 (MD-18 ✅)
- [ ] MD-31 · (Dev 09 dez ✅ juntar 4.6 + 5.2 no 1.2.12: esqueletos/templates num sítio, clientes instanciam nos seus domínios) Editor: 3.3.4 = casa do conjunto do lugar; novos 3.2 › Its media e 6.1 › Its media; 4.6 Media viewer e 5.2 The presentation passam para 1.2.12 · rec., por confirmar (muda nós) · MD3
- [ ] MD-32 · Dados: `app/media.json` (novo) + parede `Data/media.json` (só mudanças); conjuntos no ficheiro do sujeito; um percurso lê a média dos seus lugares, nunca copia · rec. · MD3
- [ ] MD-38 · Sujeitos planeados (percurso, zona, Timeline da parede inteira) só no Editor e nos dados; usam o kit sem mudança, o sujeito só dá o conjunto · rec. · MD4
- [ ] MD-102 · Imagem do áudio = Efeito (por omissão) · Imagem · Carrossel · Vídeo sem som; substitui o Automático do MD-74 · rec. · MD7
- [ ] MD-109 · Por lugar: fotos 5-30, vídeo 0-3, áudio 0-3, antes e agora 0-3, animações 0-5 = coleções (filtro); 3D 0-1 e 360 0-2 = um só (importa a vista de entrada; vários 360 ligam-se por ligações) · rec. · MD8
- [ ] MD-110 · Antes e agora = uma foto com «agora» (outra foto ou a parede), uma vez na grelha (mosaico partido) e no carrossel normal; linha do tipo Slide ‖ Fade; filtro/Sub-row = fotos com «agora» · Editor 5.1 registo › Now (another picture · the wall) · código `MediaKindsRule` · dados registo `then_now {now: m_… | "wall"}`; o bloco Antes/depois passa a lê-lo (migração num passo) · rec. · MD8
- [ ] MD-113 · Grafo: Lugar 1:1 conjunto; conjunto N:N registo (casa = 1); registo 1:N pormenor, 1:N bloco About, 0..1 «agora», 0..1 região da parede; animação N:1 base (foto, vídeo, 3D ou região) + dona 0..1 + predefinição de efeito N:1 (o mesmo efeito em várias médias = vários registos, nunca N:N); parte do 3D abre ≤ 1 modelo; jogo N:1 registo · dados registo da animação `{kind:"animation", base:{m|p|w}, owner, preset, styles[], calm}` · rec. · MD8
- [ ] MD-128 · Tipos na barra = coluna ícone + palavra (o estilo da Sub-row), pela ordem «uau» 3D · 360° · Animations · Then & now · Photos · Videos · Audio (a ordem dele, confirmada), só os presentes, sem contagens (o filtro ativo mostra «3D · 1 ×»); no telemóvel ao alto M cabem 6 inteiros + o 7.º sob o desvanecer; L/XL rola com desvanecer · Editor 1.2.12 › Gallery › Kinds order (lista, arrastar) · código `GalleryFilterRule.Kinds(set)` · dados `gallery.kinds_order[]` · rec. · MD9 (comentário 1) · → em parte substituída por MD-168 (o filtro ativo no resumo do Field-botão)
- [ ] MD-129 · Sai a Sub-row da Média no cartão e no On tap (duplicava os tipos da barra); fica opção do Editor Off por omissão · Editor 1.2.12 › Gallery › Media Sub-row (Off · On) — substitui «Sub-row kinds» do MD-108 · código `MediaKindsRule` deixa de dar botões à barra quando Off · dados `gallery.subrow:false` · rec. · MD9 (muda MD-108, MD-115; comentário 1)
- [ ] MD-131 · Animations é só um filtro; cada tipo = a mesma grelha filtrada (3D, 360 e vídeos também); sai «um só item → abre-o logo» por omissão (o item único fica um mosaico grande; 1 toque abre) · Editor 1.2.12 › Gallery › A single item opens directly: Off (era On) · código `GalleryFilterRule` · rec. · MD9 (muda MD-108; comentários 3 e 7)
- [ ] MD-140 · Repetir: por predefinição do efeito (ambiente repete: luzes, água; história toca 1× e acaba em «Again»); autoplay da 1.ª ao tocar Animate · Editor 5.2 › Effect presets › Loops (On/Off) · 5.1 uma animação › Loops (empty = o da predefinição) · 1.2.12 › Animation view › Plays the first at once (On) · dados `preset.loops`, `animation.loops?` · rec. · MD9 (muda o Loop global do MD-116)
- [ ] MD-141 · Bloco «Media» no cartão = o bloco Gallery que já existe com um look novo «Best of»: 1 grande + 3 destaques com marca do tipo + «See all N» → página da Média; nunca filtros nem barra · Editor 5.2 Media looks › The presentation › Gallery layout (+ Best of) · 5.1 registo › Highlight (☆) · código `Card/Runtime/Blocks/Media/GalleryBlockView` (+ look) + `Media/Runtime/Rules/MediaHighlightsRule` (puro) · dados registo › `highlight` (opcional) · rec. · MD9 (comentário 9) · → em parte substituída por MD-156
- [ ] MD-142 · Mais blocos «uau» no cartão: no máximo 1 extra (ex.: «Comes alive · 3» a tocar) e só se o lugar tem ≥ 2 do tipo e o cartão tem ≤ 6 blocos; lugar pobre (< 4 médias) = faixa simples · Editor 3.3.4 › Media blocks on the card: Auto (default) · Best of only · None · código `MediaHighlightsRule.Blocks(set, cardLength)` · rec. · MD9 (comentário 9)
- [ ] MD-154 · Cada linha da lista colapsada: pré-visualização · título · duração · ▶; se a animação tem descrição própria, chevron à direita (⌄/⌃); tocar no chevron ou na linha abre-a; a que toca fica marcada (fundo + barra de progresso) · Editor 5.1 uma animação › About (opcional) · código `TsListRow` + estado novo «expanded» (elemento da tab App, 1.2.4 List and row) · dados `animation.about?` · rec. · MD10 (comentário 5)
- [ ] MD-196 · Cada domínio dá a forma das suas médias no mundo com 4 verbos da tab App: Encaixar (no `w:`, alinhada) · Flutuar (perto do lugar, profundidade 1-3) · Passar (atravessa a parede num caminho, ex. a procissão) · Sobrepor (animação por cima da imagem encaixada); várias ao mesmo tempo (no máx. 1 encaixada + 1 sobreposta + 3 a flutuar + 1 a passar) · Editor 5.2 Media looks › In the world (Fit · Float · Pass · Over) por registo · código `WorldMediaRule` (puro: verbo → caixa, profundidade, caminho) · dados `media/<home>.json › world {verb, w?, depth?, path?}` · rec. · MD12 (comentários 10, 15)
- [ ] MD-244 · Esqueletos no Editor (comentário f): 1.2.8 Page templates (geral: zonas cabeça · linha · palco · linhas · palavras · barra; Places Screen · World; Help for the visitor) → esqueleto do domínio (1.2.12 Media kit: Media gallery page · Media item page · Media tab = a galeria como secção · Media preview block = Best of) → clientes (3.1 a parede, 3.2 uma zona, 3.3.4 um POI, 6.1 um percurso) só entregam o `MediaSet`; o mesmo para About (4.3), Stories (6.4), Games (6.2), Guide (7.2); nenhuma opção duplicada · rec. · MD14 (comentário f)
- [ ] MD-270 · Um só campo para «na parede»: o registo diz `world {verb, w?}` (MD-196); sai `lay_on_wall` Off · Visita · Jogo (MD-104/160); «On the wall» existe em todos os itens (MD-230), com `w:` encaixa com as ajudas (MD-250), sem `w:` flutua; o jogo de pousar e os níveis (MD-122) são dos Jogos («Put it in place», MD-227) · Editor 5.1 › In the world (verbo, sítio) · rec. · MD-FINAL (conflito MD-104 ↔ MD-227/230/250)
- [ ] MD-273 · A MD4 junta-se (MD-70): ficam a média da parede inteira em 3.1.8 «The wall's media» (o conjunto + «This wall changes», vazio = tab App), o som da zona no Mini (3.2 › Its sound), as fontes por sujeito `Media/Runtime/Sets/` (Place · Route · Zone · Wall) e o movimento «abre a crescer da peça de origem e volta a ela» (OpenFromOrigin; Reduzir movimento = sem animar); o resto da MD4 está nas linhas MD-25..39 ou substituído (MD-34, 36, 37, 26) · rec. · MD-FINAL
- [ ] MD-274 · Fechar a página com um vídeo a tocar = o Mini segura o som com a capa e o capítulo, como o áudio (MD-35, uma só reprodução, MD-27); o vídeo pequeno a flutuar (MD-23) fica opção do Editor (Off) · Editor 1.2.12 › Item page › Leaving while playing (Mini (default) · Floating video) · rec. · MD-FINAL (conflito MD-23 ↔ MD-35)
- [ ] MD-275 · Guia IA nas páginas da Média = as peças já feitas no DC (painel do guia, botão Avatar, Mini, mostrar, mão, frase acesa); os desenhos do Guia nas maquetas da Média são só esboço; nunca uma segunda versão · Dev 12 dez «usar o que já está feito do domínio DC» · dono DC
- [ ] MD-279 · Merge com o DC: cada bloco U-MD confirma o que o DC já construiu (U-DC4..22) e ajusta em vez de duplicar; a ronda de adaptação (MD-260, U-MD15) lista cada peça DC tocada · Dev 12 dez
- [ ] MD-300 · Os intervalos dos períodos são as eras da parede (8.2 Terms, kind Era); o registo guarda só `depicts` (ano ou era), nunca eras próprias · rec. · U-MD packets (colheita R4·6) · U-MD1/U-MD4
- [ ] MD-302 · Conjunto implícito: sem `media.items[]` no lugar, o conjunto = as médias dos blocos do cartão pela ordem do cartão, cada ficheiro casado com o seu registo por `file`; sem registo = registo só em memória (tipo pelo ficheiro); o Editor só grava um registo quando o autor lhe dá alguma coisa (como as regiões, DC-241); repetidos pelo ficheiro saem · rec. · U-MD packets (auditoria) · U-MD1
- [ ] MD-303 · Audio Guide e Antes/depois → registos num movimento único do Editor (`MediaRecordsMove`, como o `WorldDocumentMove`), corrido no bloco que muda a vista (U-MD6 então e agora, U-MD7 áudio), nunca antes; o U-MD1 dá só o esquema e o ensaio (o `WallDataMigrator` migra um ficheiro de cada vez e não cria registos) · rec. · U-MD packets (auditoria; afina MD-110 e o plano) · U-MD1
- [ ] MD-304 · Barra de itens com uma só casa: 1.2.8 Page templates › Item page › Item bar (`design.json › templates.item_page.item_bar`, Bottom por omissão); sai `item.item_bar` do `app/media.json` (doc final f) · rec. · U-MD packets (conflito MD-247 ↔ doc final f) · U-MD3
- [ ] MD-311 · Regra «reutilizar e fundir» (Dev 12 dez) aplicada aos duplicados do código: moldura = `TsMediaFrame` (o `MediaFrame` do cartão passa a cliente, DC-224, U-MD6); pinça = `PinchRule` (o `ZoomPanSurface`/`ZoomPanRule` leem-no, U-MD6); reprodução = `MediaService` (o `CardSoundRule` passa a `PlaybackRule` no U-MD1, os coordenadores entram no U-MD7); cartão na parede = o `CardOnWallView` cresce para anfitrião da World page (U-MD3); folha = `TsSheet` (U-MD3) · rec. · U-MD packets (Dev 12 dez) · U-MD1/U-MD3/U-MD6/U-MD7
- [ ] MD-313 · Ficheiros: `app/media.json` (família `app.media`) + parede `media-kit.json` (família `media-kit`: o conjunto da parede inteira, 3.1.8, + «This wall changes»); os registos ficam na família «media» (`media/<id>.json`, U-DC16); muda o «Data/media.json» do MD-32 (a família «media» já existe) · rec. · U-MD packets (Q1, OK do Arquiteto) · U-MD1
- [ ] MD-314 · Assembly `TileStories.Media` no nível 7 (`AssemblyLevelTests`), refere Data · Services · Services.Ui · LookKit · Wall · WallTime (Geo só no U-MD13); Card, Guide e AppShell referem-na; o registo fica em TileStories.Data (asmref); afina MD-30 («entre Geo e Card») · rec. · U-MD packets (Q9, OK do Arquiteto) · U-MD1
- [ ] MD-317 · `MediaKind` fica tipos de ficheiro; animação é `kind` do registo e «então e agora» = foto com `then_now` (MD-110) · rec. · U-MD packets (Q5, OK do Arquiteto) · U-MD1
- [ ] MD-327 · Dados dos períodos = os do Tempo (existem): pontos = `TimeStop` do eixo Years (com `imp`); eras = Terms kind Era (MD-300); momento com 2.ª linha = `TimeHighlight` com `zoom.stops`; sai o `moments[]` novo do MD-147; a ordem por tempo = `GalleryOrderRule.ByDate` (WallTime) · rec. · U-MD packets (auditoria) · U-MD4
- [ ] MD-328 · Animações e Wall Life: a predefinição de efeito de uma animação (`animation.preset`, 5.2 Effect presets) = um look do Wall Life (`wall-life.json › looks`, `EffectDefinition`); as animações da própria parede = os usos do Wall Life (3.1.5) lidos pelo Animate › Wall; sem `world.json › wall_layer.animate[]` nem `places/<id>.json › animate[]` novos; o orçamento = `EffectBudgetRule` · rec. · U-MD packets (auditoria; afina MD-79, 113, 199) · U-MD9
- [ ] MD-330 · Campos de dados como framework (dev 12 dez): nada de «quartos»/«andares» fixos; servem um palácio, uma praça, um miradouro, uma estátua, uma ponte, uma fábrica · rec. · Architect · U-MD1
- [ ] MD-331 · 360°: `panorama` = uma vista: `name` (ex. «The tiled room», «From the viewpoint», «North corner»), `group` opcional (rótulo livre do autor: «Upper floor», «North side»; vazio = sem grupo), `order`, `spot` opcional (onde foi tirada: na parede, num nó do modelo ou lat/lon), `when` opcional (Tempo), `links {to, yaw, pitch}` (ir para outra vista), `points {yaw, pitch, name, text, opens}` (pontos numerados). Rótulo ao visitante «{group} · {n} of {count}» com a palavra da app «views», nunca «rooms»; sai `room`/`floor` do plano U-MD1 · rec. · Architect · U-MD1
- [ ] MD-332 · 3D: `parts {id, name, nodes[], color, text, opens, depicts, when}` sem tipos fixos (torre, portal, claustro, telhado ou edifícios de uma praça); `when` usa o Tempo (TimeStop/era, MD-327), nunca texto livre; `opens` pode abrir outra média (a parte como modelo próprio). No modelo: `entry_view` (a vista de entrada/por defeito), `size_m` opcional (tamanho real, para pousar no mundo à escala), `stands` («ground» | «wall» | «float», defeito ground), `tour {stops: part ou vista}` · rec. · Architect · U-MD1
- [ ] MD-333 · Datas de qualquer média (`when` da foto, do vídeo, da parte, da vista) = referência ao domínio Tempo (WallTime: TimeStop do eixo Years, Terms kind Era, TimeHighlight); a Média não cria datas próprias (confirma MD-327) · rec. · Architect · U-MD1
- [ ] MD-338 · Pinça na grelha: de 1 a 6 colunas (rec.; 1 = uma média por linha, 6 = vista geral); o corte <280 pt para fita mantém-se (MD-280) · dev 12 dez (pergunta) · rec. · U-MD5
- [ ] MD-346 · Pré-visualização a mexer nas listas (animações, vídeo, 3D a rodar, 360 a deslizar); no Editor o autor escolhe a imagem de capa e o intervalo de pré-visualização (início/fim) de vídeo, animação, 3D e 360 (`preview {image, from, to}`) · dev 12 dez · rec. · U-MD1 (dados) + U-MD5
- [ ] MD-348 · Datas da Média = `List<TimeTag>` do WallTime (o tipo «When on content» que já existe em TileStories.Data; precedente `EffectUse.when`): paragem `{axis, stops}` · ano ou intervalo `{axis, from, to}` (um ano = from = to) · momento `{zoom, stops}`; sem tipo de data novo. O registo tem um só campo de data, `when` (é o `depicts` do MD-300); o `DepictsSource.Depicts` do WallTime enche-se a partir dele (`MediaWhenRule`, U-MD1b); vazio = o `DepictsRule` propõe pela legenda/nome/crédito; o `when` de uma vista 360 = o do seu registo (uma casa); as partes do 3D têm `when` próprio · rec. · líder Média (MD-333) · U-MD1a
- [ ] MD-349 · Eras: no Unity não há Terms kind Era (`terms.json` = só glossário do cartão; o Lab tem `terms.js` kind era {from, to, short}); até o domínio Tempo/Palavras as portar, uma era no `when` = intervalo `{from, to}`; depois o `TimeTag` ganha `era` (dono WallTime) e os períodos do U-MD4 leem-nas · rec. · líder Média · U-MD4 (porta)
- [ ] MD-350 · Vista de entrada = um só tipo `MediaView {yaw, pitch, zoom}` para 3D e 360 (`model.entry_view`, `panorama.entry_view`), também nas paragens do Tour; o `start_heading` do bloco panorama_360 passa ao registo no U-MD8 (movimento único, uma casa) · rec. · líder Média (colheita MD-132, R1 12_360) · U-MD1a/U-MD8
- [ ] MD-351 · Pontos = um só tipo `MediaPoint {id, name, text, opens, yaw, pitch, part, at[]}`: no 360 por yaw/pitch, no 3D numa parte ou num ponto `at` (a «média dentro do modelo» do DC-30/34 entra aqui); `id` dá o endereço `p:<id>` (ShowTarget Point, dono Média); `opens` = um caminho ShowTarget (`m:<id>`, `b:<bloco>`, `poi:<id>`), como o `opens` das partes; Tour do modelo `tour.stops[] {part, point, view}` · rec. · líder Média (colheita DC-30, DC-34, MD-43) · U-MD1a/U-MD8
- [ ] MD-352 · `preview {image, from, to}`: vídeo, áudio e animação em segundos; 3D e 360 em graus de yaw do varrimento; 0/0 = o da framework (3 s do início; uma volta lenta); imagem vazia = a própria imagem, o poster do vídeo ou o fallback do bloco 3D/360 (lido, nunca copiado) · rec. · líder Média (MD-346) · U-MD1a (dados) + U-MD4/U-MD12 (listas)
- [ ] MD-353 · Identidade do registo vinda da Media Library do Lab: `name` (nome do autor no Editor, nunca do visitante), `alt` (palavras para o leitor de ecrã, células Words), `focus` [x, y] 0-1 (o ponto que todo o recorte guarda: mosaicos, capas); os campos de direitos (source, licence, inputRights, make, role, tier, review, evidence, still, lods) ficam com a Biblioteca/créditos (5.x, «Before publishing»), que os junta depois sem mudar estes · rec. · líder Média (colheita Lab `core/media.js` mRec) · U-MD1a
- [ ] MD-354 · `spot` = um só tipo `MediaSpot {w, model, node, lat, lon, facing_deg}` (um de três: endereço na parede · registo 3D + nó · lat/lon; lat = lon = 0 = nenhum, como o `GeoSite`): onde foi tirada uma foto e o sítio de uma vista 360 (MD-331) · rec. · líder Média · U-MD1a
- [ ] MD-355 · `length` (segundos) nos registos de vídeo, áudio e animação (DC-34), para «0:55» (MD-111) e o subtítulo (MD-281); o Editor lê-o do ficheiro; 0 = desconhecido · rec. · líder Média (colheita DC-34) · U-MD1a
- [ ] MD-356 · Campos por tipo agrupados no registo: `model {entry_view, size_m, stands, parts[], points[], tour}`, `panorama {name, group, order, entry_view, north, links[], points[]}`, `animation {base, owner, preset, styles[], loops}`, `then_now {now}`; `stands` = a pose do próprio modelo, `world.verb` = para onde vai (os dois ficam); o `about` de uma animação = o `about` do registo (uma casa) · rec. · líder Média · U-MD1a
- [ ] MD-357 · Animação nova de um item (regra dev 12 dez): 5.1 uma animação › Effect preset tem «New look…», que cria o look na biblioteca central do Wall Life (hoje `wall-life.json › looks`, 5.2 Media looks) e o escolhe; nunca uma cópia nem um override no item; Calm/Reduzir = o `calm`/`reduced` do look (sai `animation.calm` do registo); `styles[]` = ids de looks do Wall Life; elementos/tokens novos de animação entram pelo Wall Life e pela tab App · rec. · Dev 12 dez (linha 30) · U-MD1a (dados) + U-MD7/U-MD9 (Editor)

### How the lines land here (the plan repeats this with [x] per ID)
- **Applied (data only):** MD-17 (spot, transcript, panorama north/links; rooms[]/phases[] out), MD-11 (chapters `part`), MD-102 (audio_picture + picture[]), MD-110 (then_now), MD-113 (graph; animation record), MD-141 (highlight), MD-140 (animation `loops`), MD-142 (`media.blocks`), MD-196/270 (`world {verb, w, depth, path}`), MD-300 → MD-348 (`when`), MD-302 (absent `media` = implicit, nothing written), MD-313 (files), MD-314 (asmdef), MD-317 (kinds), MD-327/333 (dates = WallTime), MD-328 + MD-357 (preset/styles = Wall Life look ids; no `calm`), MD-330..332 (framework fields), MD-338 (columns 1-6), MD-346/352 (preview), MD-349..356.
- **Data shape only, behaviour in U-MD1b:** MD-24, 30, 32 (sets), 38 (route/zone planned: no field now), 109 (counts), 128/129/131 (app defaults), 274 (`item.leaving`), 303 (move = U-MD1b, dry run), 304 (no `item.item_bar` in app/media.json), 311 (reuse), 244/31 (Editor nodes, U-MD1b).
- **Kept / N/A:** MD-19, 273, 275, 279 (no DC or Guide piece touched).
- **[!] resolved:** MD-300 `depicts` (string) vs MD-333 «never free text»: MD-348 (one field `when`, `List<TimeTag>`). MD-331 `panorama.spot/when` vs the record's `spot/when`: one home = the record's (MD-348, 354). MD-113 `animation.calm` vs MD-328/357: the look's `calm`/`reduced`.

## What exists (read before planning; «existe: <owner>» / «nada encontrado: <searches>»)
| Step | Finding |
|---|---|
| Record | existe: `Media/Runtime/Data/MediaRecords.cs` `MediaRecord {id, kind, file, regions}` + `MediaRegion` (U-DC16, asmref → TileStories.Data). Extend in place; never migrate (its header). |
| Records family | existe: `Wall/Runtime/WallData/WallRegistrations.cs` `Media = WallItemsFamily<MediaRecord>("media", "media", 1, …)`. Stays (version 1; fields additive). |
| Date reference | existe: `WallTime/Runtime/Data/TimeTag.cs` (in TileStories.Data) + `TimeTagRule` (Fits, Words); precedent field `EffectUse.when` (`Wall/Runtime/Data/WallLifeDocument.cs:92`). `TimeStop` (`date`, `imp`, `scene`), `TimeHighlight` (`span`, `zoom.stops`) exist. **Era terms: nada encontrado** (`grep "kind.*era\|\"era\"\|class .*Term"` under `Framework/**`; `terms.json` = `glossary` only) → MD-349. `DepictsSource` is built nowhere outside tests (`grep "new DepictsSource"`). |
| Path in the world | existe: `WallKnot {x, y, corner, radius}` (`Wall/Runtime/Data/WallShape.cs`, TileStories.Data); precedent `EffectPlacement.path`. |
| About blocks | existe: `BlockInstanceData` (`Card/Runtime/Data/CardConfigData.cs`, TileStories.Data). |
| Words cells | existe: `[Scoped(ScopeKind.Words)] List<ScopeCell>` (`MediaRegion.name`, `TimeStop.name`); `[Scoped(ScopeKind.Ui)]` for language-only cells (`TimeStop.bell`). |
| Lat/lon | existe: `GeoSite {lat, lon (double), facing_deg}` (`Geo/Runtime/Data/WallGeoreference.cs`): 0/0 = none. |
| Address strings | existe: `ShowTarget` (`Services/Runtime/Ui/Show/ShowTarget.cs`): `m`, `p` (owner «the Media domain»), `d`, `b`, `poi`, `w`. |
| Card media fields | existe: `Card/Runtime/Blocks/Media/BuiltInBlocks.Media.cs`: video `poster`, `chapters {t, label}`; model_3d `model, fallback, auto_spin, fit`; panorama_360 `panorama, fallback, start_heading`; hotspot `spots {x, y, title, text, opens_block}`. Not touched here (U-MD6/7/8 move what they own, MD-303, MD-350). |
| Place file | existe: `Wall/Runtime/Data/PlaceData.cs` `POIData` (`card`, `tour`, `on_wall`, null guards in `OnAfterDeserialize`). |
| App-scope family + inherit | existe: `AppWorldDocument : WorldDocument`, `WorldCell.Empty = -1`, choices `""` (`Wall/Runtime/Data/WorldData.cs`); `WallRegistrations.AppWorld` ("app.world", WallDocumentScope.App). |
| Domain scaffold | existe: Feedback (`Feedback/Runtime/TileStories.Feedback.asmdef`, `Runtime/Data/*.asmref`, `FeedbackRegistrations.cs`, `Tests/EditMode/*.asmref`) and Geo (`GeoRegistrations`). |
| Composition root | existe: `AppShell/Runtime/AppDocumentFamilies.cs` (one Register line per domain; `CompositionRootGuardTests` finds a missing one). |
| Levels | existe: `TestKit/EditMode/AssemblyLevelTests.cs` `Levels` (Find 7, Card 8). |
| Shape guard | existe: `TestKit/EditMode/Guards/DomainShapeTests.cs`: a runtime asmdef needs `Tests/EditMode`; every Runtime/Data, Editor, Tests/* folder joins by .asmref; AppShell, Editor, Editor.Tests, Tests.Runtime, DevTools reference each runtime asmdef. |
| Index | existe: `PoiEditor/EditorIndex.json` 5.1 `library.all-media` (owner services, block M2; row `library.all-media.depicts` owner time, data `D.media[].depicts`); 3.3.4. No 1.2.12, no 3.1.8. The Architect applies index lines. |
| New names | nada encontrado: `class|struct (PlaceMediaSet|AppMediaDocument|MediaKitDocument|MediaKitSettings|MediaKitDefaults|MediaRegistrations|MediaView|MediaPoint|MediaPart|MediaSpot|MediaWorld|MediaPreview|MediaChapter|MediaModel|MediaPanorama|MediaAnimation|MediaThenNow)` under `Framework/**`. |

## Files
**Create** (paths under `TileStories/Assets/Framework/`):
- `Media/Runtime/TileStories.Media.asmdef`: name `TileStories.Media`, rootNamespace `TileStories.Media`, references `TileStories.Data`, `TileStories.Services`, `TileStories.Services.Ui`, `TileStories.LookKit`, `TileStories.Wall`, `TileStories.WallTime` (Geo is not referenced until U-MD13). autoReferenced true (as Geo).
- `Media/Runtime/MediaRegistrations.cs`: `AppMedia = new WallDocumentFamily<AppMediaDocument>("app.media", "app/media.json", 1, "Media", WallDocumentScope.App)`; `Kit = new WallDocumentFamily<MediaKitDocument>("media-kit", "media-kit.json", 1, "Media", WallDocumentScope.Wall)`; `Register(WallDocumentFamilyRegistry)` adds both (records stay in `WallRegistrations.Media`). Header: one line per family.
- `Media/Runtime/Data/MediaKinds.cs` (TileStories.Data): the parts of a record: `MediaChapter`, `MediaThenNow`, `MediaPreview`, `MediaSpot`, `MediaWorld`, `MediaView`, `MediaPoint`, `MediaPart`, `MediaTourStop`, `MediaTour`, `MediaModel`, `MediaPanorama`, `MediaLink`, `MediaAnimation`, `MediaAnimationBase`, and `MediaRecordKinds` / `MediaWorldVerbs` / `MediaStands` / `MediaAudioPictures` constants.
- `Media/Runtime/Data/MediaSets.cs` (TileStories.Data): `PlaceMediaSet`.
- `Media/Runtime/Data/MediaKitData.cs` (TileStories.Data): `MediaKitSettings` (+ `MediaGallerySettings`, `MediaPeriodsSettings`, `MediaItemSettings`, `MediaAnimateSettings`), `AppMediaDocument : MediaKitSettings`, `MediaKitDocument {format, version, set, changes}`, `MediaKitDefaults` (constants only; the resolver is U-MD1b).
- `Media/Tests/EditMode/Media.Tests.EditMode.asmref` (→ the Editor.Tests GUID, copy Feedback's) + the three fixtures below.

**Change:**
- `Media/Runtime/Data/MediaRecords.cs`: the record's new fields (below); header rewritten for the whole record (one line per field, layer P).
- `Wall/Runtime/Data/PlaceData.cs`: `POIData.media = new PlaceMediaSet()` beside `card`/`tour` + `media ??= new PlaceMediaSet(); media.items ??= new();` in `OnAfterDeserialize`.
- `AppShell/Runtime/AppDocumentFamilies.cs`: `TileStories.Media.MediaRegistrations.Register(families);`.
- References to `TileStories.Media` in: `AppShell/Runtime/TileStories.AppShell.asmdef`, `Card/Runtime/TileStories.Card.asmdef`, `Guide/Runtime/TileStories.Guide.asmdef`, `PoiEditor/Editor/TileStories.Editor.asmdef`, `TestKit/EditMode/TileStories.Editor.Tests.asmdef`, `TestKit/PlayMode/TileStories.Tests.asmdef`, `DevTools/TileStories.DevTools.asmdef` (DomainShapeTests' consumer list).
- `TestKit/EditMode/AssemblyLevelTests.cs`: `["TileStories.Media"] = 7` (+ the assembly list near line ~126 if it names them).
- `DOMAINS.md`: row `| Media | Framework/Media | 7 | scaffold | U-MD | media | design_review/md2_media.html; proj_guides/domains/media/arquivo/decisions.md; _6.15_Foundation_Review/plans/U-MD_media_plano.md | - | - | src/core/media.js; src/media/* | - |` (check the Sheet column with the Architect; `-` if none).
- `tools/notes.tsv`: rows for `…/Framework/Media`, `Media/Runtime`, `Media/Runtime/Data`, `Media/Tests/EditMode`, `Media/Runtime/TileStories.Media.asmdef` (ASCII, one line each).
- `Wall/Runtime/WallData/WallRegistrations.cs`: only the comment on `Media` (schema owner = Media; the record's parts live in Media/Runtime/Data). No code change.

## The record (layer P · `Apps/<Wall>/Data/media/<id>.json`), as built
`MediaRecord` (every field additive; JsonUtility defaults; `CanonicalJsonWriter.WithoutDefaults` must drop every empty one):
| Field | Type | Default | Lines |
|---|---|---|---|
| id, kind, file, regions | (exist) | "", "picture", "", [] | DC-241 |
| name | string (author's; Editor shows it, never the visitor) | "" | MD-353 |
| alt | `[VisitorText, Scoped(Words)] List<ScopeCell>` | [] | MD-353 |
| caption, credit | `[VisitorText, Scoped(Words)] List<ScopeCell>` | [] | MD-101, 320 |
| when | `List<TimeTag>` | [] (= DepictsRule proposes) | MD-348, 333, 300 |
| highlight | bool | false | MD-141 |
| focus | `float[2]` 0-1 | [] (= centre) | MD-353 |
| length | float seconds | 0 | MD-355 |
| chapters | `List<MediaChapter {float at; [Scoped Words] name; string part}>` (part = a `w:` or region id the chapter lights, MD-11) | [] | MD-11, 97 |
| transcript | string (vtt path) | "" | MD-17 |
| transcript_by_language | `[Scoped(Ui)] List<ScopeCell>` (path per language) | [] | handoff Q |
| audio_picture | string `"" = effect · image · carousel · video` | "" | MD-102 |
| picture | `List<string>` (files or `m:` ids) | [] | MD-102 |
| then_now | `MediaThenNow {string now}` (`m_…` or `"wall"`) | {} | MD-110 |
| preview | `MediaPreview {string image; float from; float to}` | {} | MD-346, 352 |
| spot | `MediaSpot {string w; string model; string node; double lat; double lon; double facing_deg}` | {} | MD-354, 331 |
| world | `MediaWorld {string verb ("" = auto · fit · float · pass · over); string w; float depth = -1; List<WallKnot> path}` | {} | MD-196, 270 |
| about | `List<BlockInstanceData>` | [] | MD-101, 154 |
| model | `MediaModel {MediaView entry_view; float size_m; string stands ("" = ground · wall · float); List<MediaPart> parts; List<MediaPoint> points; MediaTour tour}` | {} | MD-332, 350, 351, 356 |
| panorama | `MediaPanorama {[Scoped Words] name; [Scoped Words] group; int order; MediaView entry_view; float north; List<MediaLink {string to; float yaw; float pitch}> links; List<MediaPoint> points}` | {} | MD-331, 17, 14 |
| animation | `MediaAnimation {MediaAnimationBase base {m, p, w}; string owner; string preset (a Wall Life look id); List<string> styles (look ids); string loops ("" = the look's · on · off)}` | {} | MD-113, 140, 328, 357 |
- `MediaView {float yaw; float pitch; float zoom}` (zoom 0 = the kind's default).
- `MediaPoint {string id; [Scoped Words] name; [Scoped Words, LongText] text; string opens; float yaw; float pitch; string part; float[] at}`; id `p` + 6 hex, never reused (DC-241 rule).
- `MediaPart {string id; [Scoped Words] name; List<string> nodes; string color (a role/token key, never a literal); [Scoped Words] text; string opens; List<TimeTag> when}`. (MD-332 `depicts` of a part = its `when`, MD-348.)
- `MediaTour {List<MediaTourStop {string part; string point; MediaView view}> stops}`.
- `kind` values (`MediaRecordKinds`): picture · video · audio · model · panorama · animation (MD-317; then & now = a picture with `then_now`).
- Implicit records (MD-302) stay in memory with `id: ""` and are never written.

## The set and the files
- `PlaceMediaSet {List<string> items; string blocks ("" = auto · best_of · none)}` on `POIData.media` (absent/empty = implicit set; nothing written).
- `MediaKitSettings` (inherit: strings `""`, numbers `-1`, lists empty; booleans as choices `"" · on · off`): `gallery {subrow, single_opens, kinds_order[], filter_bar_look, periods {look, inner_open}, world_breaks[], collapse, columns}` · `item {leaving, stage_3d, invitations}` · `animate {filter, view, plays_first, scroll_to_list}`. No `item.item_bar` (MD-304).
- `AppMediaDocument : MediaKitSettings` {format "app.media", version 1}. `MediaKitDocument {format "media-kit", version 1, set {items[]}, changes: MediaKitSettings}`.
- `MediaKitDefaults` (F, constants): subrow off (MD-129) · single_opens off (MD-131) · kinds order `model, panorama, animation, then_now, picture, video, audio` (MD-128) · filter bar `subrow` · periods `header`, inner `closed` (MD-134, 147) · breaks 400/280 (MD-248) · collapse on (MD-130) · columns 2, min 1, max 6 (MD-133, 338) · leaving `mini` (MD-274) · stage `see_through` (MD-252) · invitations on (MD-118) · animate `by_group`, `list`, plays_first on, scroll_to_list on (MD-265, 140, 153).

## Data examples (put each in a test as a literal and round-trip it)
A picture tied to a stop, with a spot taken from a lat/lon:
```json
{"id":"m_paco_2","kind":"picture","file":"paco_gallery_1.jpg","name":"Royal procession, 23 April 1662",
 "caption":[{"key":"en|expert","value":"The royal procession in the square"}],
 "when":[{"axis":"years","from":"1662","to":"1662"}],"highlight":true,"focus":[0.5,0.47],
 "spot":{"lat":38.7075,"lon":-9.1364,"facing_deg":200},"world":{"verb":"fit","w":"w:paco"}}
```
A 360 view of a viewpoint (no rooms, no floors), linked to another view:
```json
{"id":"m_miradouro_1","kind":"panorama","file":"miradouro_n.jpg","name":"Viewpoint, north corner",
 "when":[{"axis":"years","stops":["today"]}],"spot":{"w":"w:miradouro"},
 "panorama":{"name":[{"key":"en|expert","value":"North corner"}],"group":[{"key":"en|expert","value":"The terrace"}],"order":1,
  "entry_view":{"yaw":120,"pitch":0},"north":12,"links":[{"to":"m_miradouro_2","yaw":200,"pitch":-5}],
  "points":[{"id":"p3f9a21","name":[{"key":"en|expert","value":"The castle"}],"yaw":75,"pitch":4,"opens":"m:m_castelo_1"}]},
 "preview":{"from":0,"to":90}}
```
A 3D model of a bridge (parts, not rooms), standing on the ground at real size, with a tour:
```json
{"id":"m_ponte_1","kind":"model","file":"ponte.glb","name":"The bridge, c. 1890",
 "when":[{"axis":"years","from":"c. 1890","to":"c. 1890"}],
 "model":{"entry_view":{"yaw":30,"pitch":10},"size_m":220,"stands":"ground",
  "parts":[{"id":"pt1","name":[{"key":"en|expert","value":"The iron arch"}],"nodes":["Arch_L","Arch_R"],"color":"role.accent","when":[{"axis":"years","stops":["c1890"]}]},
           {"id":"pt2","name":[{"key":"en|expert","value":"The toll house"}],"nodes":["Toll"],"opens":"m:m_ponte_toll"}],
  "points":[{"id":"p8c01d2","part":"pt1","name":[{"key":"en|expert","value":"The 1890 plaque"}],"opens":"m:m_ponte_plaque"}],
  "tour":{"stops":[{"part":"pt1"},{"point":"p8c01d2"},{"view":{"yaw":200,"pitch":20}}]}},
 "preview":{"image":"ponte_cover.jpg","from":0,"to":360}}
```
A video with chapters and a moment of the earthquake highlight:
```json
{"id":"m_paco_7","kind":"video","file":"quake.mp4","name":"The morning of 1755","length":55,
 "when":[{"zoom":"hl_quake","stops":["z0940"]}],
 "chapters":[{"at":0,"name":[{"key":"en|expert","value":"The square"}]},{"at":21,"name":[{"key":"en|expert","value":"The shaking"}],"part":"w:paco"}],
 "transcript":"quake.en.vtt","preview":{"from":12,"to":15}}
```
An animation whose look comes from Wall Life (no calm, no copy):
```json
{"id":"m_paco_9","kind":"animation","name":"The palace lights up","length":20,
 "animation":{"base":{"m":"m_paco_2"},"owner":"m_paco_2","preset":"windows_glow","styles":["windows_glow_comic"],"loops":""}}
```
A place's explicit set; the app file; the wall's file:
```json
{"media":{"items":["m_paco_2","m_paco_7","m_paco_9"],"blocks":"best_of"}}
{"format":"app.media","version":1,"gallery":{"columns":3,"kinds_order":[]}}
{"format":"media-kit","version":1,"set":{"items":["m_tinoco_1650"]},"changes":{"gallery":{"subrow":"on"}}}
```

## Steps
1. **Assembly.** asmdef, the consumers' references, `AssemblyLevelTests` level, `Media/Tests/EditMode` asmref; compile; check that `MediaRecord` still compiles into `TileStories.Data` (the asmref inside the asmdef folder wins: confirm with `typeof(MediaRecord).Assembly.GetName().Name` in a test).
2. **Data.** `MediaKinds.cs`, the record fields, `MediaSets.cs` + `POIData.media`, `MediaKitData.cs` + `MediaKitDefaults`; compile.
3. **Registrations.** `MediaRegistrations` + the AppShell line; compile.
4. **Records of the domain.** `DOMAINS.md` row, `notes.tsv` rows, the index lines written into the report for the Architect (below).
5. **Tests** (below); planted break; copy the XML.

## Index lines (the Architect applies; the worker lists them, does not edit `EditorIndex.json`)
- 5.1 `library.all-media`: unity column → «`MediaRecord` (Media/Runtime/Data, TileStories.Data) · rows `MediaKitRows` (U-MD1b) · Details = `RegionDrawer`»; row `library.all-media.depicts` keeps its name «Depicts» (owner time), unity data → `MediaRecord.when` (`List<TimeTag>`, a pick of the wall's stops, years and moments; MD-348).
- 3.3.4 `places.a-poi.media`: unity data → `POIData.media` (`PlaceMediaSet {items, blocks}`).
- New nodes 1.2.12 and 3.1.8 come with their rows in U-MD1b (no empty node now).

## Tests (feature tier; EditMode only)
- **New** (`Media/Tests/EditMode`, `[Category("Media")]`):
  - `MediaRecordDataTests`: each example above round-trips field by field; an old U-DC16 record reads with defaults; `kind` default "picture"; an empty record writes `{id, kind, file}` only through `CanonicalJsonWriter.WithoutDefaults`; `MediaRecord`'s assembly = `TileStories.Data`; `world.depth` default -1; `when` stays a `List<TimeTag>` (TimeTagRule.Words reads it: «1662 to 1662» today; the head's words are U-MD1b).
  - `MediaKitDataTests`: app and kit round-trip; an empty document = all inherit (`""`, `-1`, empty lists); family ids `app.media` and `media-kit` unique in `AppDocumentFamilies.Build`'s registry; `MediaKitDefaults` values = the list above.
  - `PlaceMediaSetDataTests`: a place with `media` round-trips; a place without it reads an empty set and saves byte-identical (copy LivingRoom `places/painting.json` to a temp folder, load + save through the store, diff empty).
- **Guards:** `AssemblyLevelTests`, `DomainShapeTests`, `DomainCategoryGuardTests`, `CompositionRootGuardTests`, `WallDocumentFamilyTests`, `WordCellsGuardTests`, `MediaRegionsDataTests`.
- **Planted break, seen red once:** drop the `media ??=` guard and feed `{"media":null}` → `PlaceMediaSetDataTests` red; restore.
- **Filter:** `test_names: ["TileStories.Editor.Tests.MediaRecordDataTests","TileStories.Editor.Tests.MediaKitDataTests","TileStories.Editor.Tests.PlaceMediaSetDataTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.DomainShapeTests","TileStories.Editor.Tests.DomainCategoryGuardTests","TileStories.Editor.Tests.CompositionRootGuardTests","TileStories.Editor.Tests.WallDocumentFamilyTests","TileStories.Editor.Tests.WordCellsGuardTests","TileStories.Editor.Tests.MediaRegionsDataTests"]` (check each fixture's namespace on disk first; a different one → the report says so).

## See first (open before the plan; contact sheets to save context)
- Doc final (`md2_media.html` #doc-final): f «Dados» (the table), e «Código», c «Mapa de esqueletos» rows «O conjunto MediaSet» and «360 · 3D · então e agora», g «Conflitos e lacunas».
- Rounds' data sections: R5, R6, R7, R9, R10, R11, R12, R13 «Nos dados»; R1 «No Editor» (3.3.6 3D Model › Media inside · Tour; 360 › Room · North · Links) and R2 §5 (Parts).
- Prints: `12_360` (mini-plan, links), `m5_3d_parts`, `m5_3d_part_tapped`, `m8_g_data`, `m9_g_data` (N:N graph), `mf_it_m3d_w`, `mf_it_pano_s` (points, Turn with the phone), `m15_it_anim_s` (animation list with preview rows), `ly_is_m3d_pl`, `ly_is_pano_pl`, `ly_ani_item_pl` (preview rows).
- Code: the «What exists» table's files, `WallLifeDocument.cs` (looks, `calm`/`reduced`), `TimeTag.cs` + `TimeTagRule.cs`, `DepictsRule.cs`, `WorldData.cs` (inherit), `FeedbackRegistrations.cs`.

## Out of scope (U-MD1b or later)
- Rules (`PlaybackRule` move, `CarouselRule`, `MediaHighlightsRule`, `MediaDepthRule`, `MediaKindsRule`, `MediaWhenRule`, `MediaKitRule.Resolve`), sources (`PlaceMediaSource`, `WallMediaSource`), `MediaService` + `IMediaPort`, `RegionLookupRule` move, `LivePlayModeMediaApplier`, Editor rows 1.2.12 / 3.1.8 / 5.1 / 3.3.4, `MediaRecordsMove`: **U-MD1b**.
- Moving card block fields to records (poster, start_heading, chapters, before_after, audio_guide): U-MD6/7/8 (MD-303, 350).
- Era terms (MD-349: Time/Words domain). The Library's rights fields (MD-353: Library/credits). Route/zone sets (planned, MD-29/38). Any view.

## Stop condition
Stop and report when: the tests above are green in the copied XML and LivingRoom `Data/` is byte-identical (`git status -- TileStories/Assets/Apps/LivingRoom/Data` clean), or the tree does not compile after a step (revert that step, report), or a guard red needs a change outside the files listed (report it, do not widen). No Editor rows, no runtime behaviour, no capture.

## Report
`round-close` + ID checklist + the record schema as built (one line per field: type, default, layer) + `DOMAINS.md`/`notes.tsv` diffs + the index lines + XML path + learning notes.

---

# U-MD1b · outline (the next round; its brief is written after U-MD1a's report)
- **Rules** (`Media/Runtime/Rules/`, pure, EditMode each): `PlaybackRule` (moved from `Card/Runtime/Rules/Video/CardSoundRule.cs`; N players; tie → video; its cases leave `CardVideoRulesTests`), `RegionLookupRule` (moved whole from `Card/Runtime/Rules/Show/`; 7 callers `using TileStories.Media`), `CarouselRule`, `MediaHighlightsRule` (MD-319 order), `MediaDepthRule` (max 4, MD-114), `MediaKindsRule` (counts, KindOf, world verbs incl. over, MD-196 limits as warnings), `MediaWhenRule` (when → `DepictsSource.Depicts`, head words «Photo · 1662», MD-281/348), `MediaKitRule.Resolve` (framework → app → wall changes; one inherit helper).
- **Sources** (`Media/Runtime/Sets/`): `PlaceMediaSource` (explicit / implicit in card order, MD-302; `filesOf` handed in by AppShell from a flag on Card's media field definitions), `WallMediaSource` («not an asset loader» header).
- **Service:** `MediaService` (session MonoBehaviour, `Of(session)`; Records read once; Open/Go/Back/Close; events), `MediaSet`, `MediaState`, `MediaOrigin`, `IMediaPlayer`; `Services/Runtime/Media/IMediaPort.cs` + `MediaPort.Current` (AppBoot; StaticState listed); `CardHost` delegates; `CardSoundCoordinator` calls `PlaybackRule`.
- **Editor** (`Media/Editor/`, asmref → Editor; skill `editor-rows`): `MediaKitRows` 1.2.12 (read-only General rules, Presentations, Who uses; bound Sub-row, Single opens, Kinds order, Columns 1-6, Leaving), 3.1.8 (set + «This wall changes» via the inherit helper), 5.1 (a foldout per record by `name`: kind ro, file, name, alt, caption, credit, When (a WallTime pick: stops · years · moments, eras later MD-349), highlight, focus, Now, In the world, Spot, chapters, transcript, Image of the audio, preview (image + from/to), About = 4.3 drawers, Details = `RegionDrawer`; model/panorama/animation read-only until U-MD7/8), 3.3.4 view + «Make this order the place's own»; `LivePlayModeMediaApplier` → `Media/Editor` (pushes `media`, `app.media`, `media-kit`); `MediaRecordsMove` dry run only.
- **Index:** new 1.2.12 + 3.1.8 nodes, 5.1/3.3.4 rows, `moved` entries (4.6, 5.2); counts + EDITOR_INDEX.md.
- **Tests:** the U-MD1 packet's list minus the three data fixtures; PlayMode `MediaServiceSceneTests`; planted break «implicit set ignores card order».
- **Visual walk:** Editor dark skin, default width + 620 pt (the U-MD1 packet's 6 checks + When picker shows stop names, never ids).
- **Model:** Opus (moves across Card/Services/AppShell + Editor rows).
