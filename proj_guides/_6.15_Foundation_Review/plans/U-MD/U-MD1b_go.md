# U-MD1b · Media engine + Editor home: rules, sources, the one service, moves, 1.2.12 / 3.1.8 / 5.1 / 3.3.4 · L · engine + Editor (no visitor skin)
Brief for one worker round (Opus). Read it whole first. Then read:
- `_README.md` §1-§5;
- `U-MD1.md` (the parent packet; this brief wins where they differ);
- `_ledger.md`;
- `U-MD1a_go.md` (the record as built);
- `proj_guides/domains/media/arquivo/decisions.md`, the whole file (live and superseded lines; MD-360/361 = as built).

Worker rules: `__AI_worker.md`. Skills, at STEP 1: `editor-rows`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `round-close`.

**ctx (Architect's decision, 12 Dec):** Media is over its 70k-char cap.
- Never run `ctx.py Media` bare, and never raise the cap in `DOMAINS.md`.
- Use `python tools/ctx.py Media --focus Runtime/Data Tests/EditMode` at the start, then `--focus Runtime/Rules Runtime/Sets Runtime/Service Editor` once those folders exist (ctx warns on a missing folder).
- For the moves: `python tools/ctx.py Card --focus Runtime/Rules/Show Runtime/Rules/Video Editor`.
- Add `--node app.design-system.in-the-world --node library.all-media --node places.a-poi.media` for the index heads.

**Two stages, one round.** A commit point sits between them, so the Architect may launch them as two rounds without a new brief:
- **Stage E (engine):** steps 1-6.
- **Stage F (Editor):** steps 7-11.
Stage E's tests must be green before Stage F starts.

## Goal
Media gets its engine and its Editor home. The rules leave Card for Media. A subject (a place, the whole wall) hands a `MediaSet`. One `MediaService` per session holds the records and the open stack, with one playback at a time. The app's kit (1.2.12), the wall's media (3.1.8), each record (5.1) and the place's set view (3.3.4) become Editor rows.

No visitor view changes: today's card blocks keep drawing from their fields, and the card's two players still pause each other exactly as today.

**Done =**
- **Moves:**
  - `PlaybackRule` and `RegionLookupRule` live in `Media/Runtime/Rules`.
  - `grep -rn "CardSoundRule" TileStories/Assets` = 0 hits.
  - `RegionLookupRule` has 0 hits outside `namespace TileStories.Media` users.
  - Every caller compiles.
- **One reader:** `CardHost.MediaRecords` returns `MediaService.Of(session).Records`, the same list object. The PlayMode test proves it, and that a Live push reaches both.
- **The implicit set:** LivingRoom `painting` (no `media` field) gives its implicit set in the card's shown order. Each item is matched by file, with no duplicates (EditMode test on a copied place, plus the 3.3.4 print).
- **Editor:** 1.2.12, 3.1.8, 5.1 and 3.3.4 in dark-skin prints, at default width and at 620 pt, with every visual-walk answer «yes».
- **Index:** the lines below are applied by the worker, `render_index.py` is rerun, and `EditorRowBindingTests` is green.
- **Data:** LivingRoom `Data/` is byte-identical after an Editor load and save (`git status -- TileStories/Assets/Apps/LivingRoom/Data` clean). Nothing writes `app/media.json` or `media-kit.json` until the author sets a value.
- **Tests:** the fixtures below are green in the copied `TestResults.xml`, and the planted break was seen red once.

## Decisions (verbatim; tick each in the plan: applied / kept / N/A / [!])
- [ ] MD-24 · Média = domínio próprio com «esqueleto» pronto a usar, como o world container: tokens + componentes na tab App e o fluxo inteiro (vistas, visualizadores, Timeline, 3D/360/zona) dentro da Média; os clientes só o usam · Dev 09 dez · MD3
- [ ] MD-25 · Matriz anfitriões × sujeitos: anfitriões = cartão (inteiro, meio, Mini), tablet, parede, On tap; sujeitos = um lugar, um percurso, uma zona/área da parede, a parede inteira · Dev 09 dez · MD3 · [!] DC-25 (Sub-row da Média no cartão) perde para MD-129 → ronda DC (MD-260)
- [ ] MD-27 · Um só `MediaService` (Open · Go · Back · Close de volta à origem), uma reprodução de cada vez, eventos para o contexto do guia · rec. · MD3
- [ ] MD-28 · Contrato do cliente: o sujeito entrega um `MediaSet {subject, items[], stages, axis}`; o anfitrião entrega origem, apresentações e faixa; nenhum anfitrião desenha peças da Média · rec. · MD3
- [ ] MD-29 · Matriz: piloto = coluna «um lugar» + parede inteira × parede; percurso, zona e página da parede planeados (Editor e dados) · rec. · MD3
- [ ] MD-30 · Código: `Framework/Media/Runtime/` (assembly própria entre Geo e Card) + `IMediaPort` em Services (o On tap no Wall abre a Média); migração §11.3; componentes do kit em `Services/Runtime/Ui/Components/Media/` · rec. · MD3 (MD-18 ✅)
- [ ] MD-31 · (Dev 09 dez ✅ juntar 4.6 + 5.2 no 1.2.12: esqueletos/templates num sítio, clientes instanciam nos seus domínios) Editor: 3.3.4 = casa do conjunto do lugar; novos 3.2 › Its media e 6.1 › Its media; 4.6 Media viewer e 5.2 The presentation passam para 1.2.12 · rec., por confirmar (muda nós) · MD3
- [ ] MD-38 · Sujeitos planeados (percurso, zona, Timeline da parede inteira) só no Editor e nos dados; usam o kit sem mudança, o sujeito só dá o conjunto · rec. · MD4
- [ ] MD-81 · Pilha de páginas: ‹ recua um nível, migalha diz onde estás (3D › Animações › O terramoto › Nos azulejos), ✕ fecha tudo e volta à parede (MediaService.Back) · rec. · MD6 · → em parte substituída por MD-114, MD-136 (sem migalha)
- [ ] MD-101 · Painel de descrição = blocos do cartão ordenados pelo autor (Lede · Texto · Pontos · Citação · Experimenta · Lugares · Crédito); ligação a página já aberta volta a ela; ligação a lugar fecha a pilha; migalha com no máximo 4 níveis · rec. · MD7 · → em parte substituída por MD-136 (sem migalha)
- [ ] MD-109 · Por lugar: fotos 5-30, vídeo 0-3, áudio 0-3, antes e agora 0-3, animações 0-5 = coleções (filtro); 3D 0-1 e 360 0-2 = um só (importa a vista de entrada; vários 360 ligam-se por ligações) · rec. · MD8
- [ ] MD-110 · Antes e agora = uma foto com «agora» (outra foto ou a parede), uma vez na grelha (mosaico partido) e no carrossel normal; linha do tipo Slide ‖ Fade; filtro/Sub-row = fotos com «agora» · Editor 5.1 registo › Now (another picture · the wall) · código `MediaKindsRule` · dados registo `then_now {now: m_… | "wall"}`; o bloco Antes/depois passa a lê-lo (migração num passo) · rec. · MD8
- [ ] MD-111 · Carrossel do item = a lista da galeria ao abrir (com o filtro); de fora da galeria (bloco, guia, On tap, parede, Sub-row 3D/360) = All; miniaturas com a marca do tipo (0:55 · 3D · 360° · ⇆ · ✦ · ♪); deslizar só nos tipos sem arrastar próprio · código `CarouselRule` (puro) · dados sessão `MediaState {list, item}` · rec. · MD8 · → em parte substituída por MD-247 (o carrossel = a barra de itens)
- [ ] MD-113 · Grafo: Lugar 1:1 conjunto; conjunto N:N registo (casa = 1); registo 1:N pormenor, 1:N bloco About, 0..1 «agora», 0..1 região da parede; animação N:1 base (foto, vídeo, 3D ou região) + dona 0..1 + predefinição de efeito N:1 (o mesmo efeito em várias médias = vários registos, nunca N:N); parte do 3D abre ≤ 1 modelo; jogo N:1 registo · dados registo da animação `{kind:"animation", base:{m|p|w}, owner, preset, styles[], calm}` · rec. · MD8
- [ ] MD-114 · Profundidade: máx. 4 níveis (Galeria › Item › Lay it on the wall › Compose); Animate não empilha (estado da página); Lay it on the wall nunca dentro de outro; Compose é o último (só Share sai); ✕ volta à origem (cartão, balão, parede) · estende MD-81/101 · rec. · MD8 · → em parte substituída por MD-226 (o mundo é um lugar da mesma página, não um nível)
- [ ] MD-128 · Tipos na barra = coluna ícone + palavra (o estilo da Sub-row), pela ordem «uau» 3D · 360° · Animations · Then & now · Photos · Videos · Audio (a ordem dele, confirmada), só os presentes, sem contagens (o filtro ativo mostra «3D · 1 ×»); no telemóvel ao alto M cabem 6 inteiros + o 7.º sob o desvanecer; L/XL rola com desvanecer · Editor 1.2.12 › Gallery › Kinds order (lista, arrastar) · código `GalleryFilterRule.Kinds(set)` · dados `gallery.kinds_order[]` · rec. · MD9 (comentário 1) · → em parte substituída por MD-168 (o filtro ativo no resumo do Field-botão)
- [ ] MD-129 · Sai a Sub-row da Média no cartão e no On tap (duplicava os tipos da barra); fica opção do Editor Off por omissão · Editor 1.2.12 › Gallery › Media Sub-row (Off · On) — substitui «Sub-row kinds» do MD-108 · código `MediaKindsRule` deixa de dar botões à barra quando Off · dados `gallery.subrow:false` · rec. · MD9 (muda MD-108, MD-115; comentário 1)
- [ ] MD-131 · Animations é só um filtro; cada tipo = a mesma grelha filtrada (3D, 360 e vídeos também); sai «um só item → abre-o logo» por omissão (o item único fica um mosaico grande; 1 toque abre) · Editor 1.2.12 › Gallery › A single item opens directly: Off (era On) · código `GalleryFilterRule` · rec. · MD9 (muda MD-108; comentários 3 e 7)
- [ ] MD-140 · Repetir: por predefinição do efeito (ambiente repete: luzes, água; história toca 1× e acaba em «Again»); autoplay da 1.ª ao tocar Animate · Editor 5.2 › Effect presets › Loops (On/Off) · 5.1 uma animação › Loops (empty = o da predefinição) · 1.2.12 › Animation view › Plays the first at once (On) · dados `preset.loops`, `animation.loops?` · rec. · MD9 (muda o Loop global do MD-116)
- [ ] MD-141 · Bloco «Media» no cartão = o bloco Gallery que já existe com um look novo «Best of»: 1 grande + 3 destaques com marca do tipo + «See all N» → página da Média; nunca filtros nem barra · Editor 5.2 Media looks › The presentation › Gallery layout (+ Best of) · 5.1 registo › Highlight (☆) · código `Card/Runtime/Blocks/Media/GalleryBlockView` (+ look) + `Media/Runtime/Rules/MediaHighlightsRule` (puro) · dados registo › `highlight` (opcional) · rec. · MD9 (comentário 9) · → em parte substituída por MD-156
- [ ] MD-142 · Mais blocos «uau» no cartão: no máximo 1 extra (ex.: «Comes alive · 3» a tocar) e só se o lugar tem ≥ 2 do tipo e o cartão tem ≤ 6 blocos; lugar pobre (< 4 médias) = faixa simples · Editor 3.3.4 › Media blocks on the card: Auto (default) · Best of only · None · código `MediaHighlightsRule.Blocks(set, cardLength)` · rec. · MD9 (comentário 9)
- [ ] MD-154 · Cada linha da lista colapsada: pré-visualização · título · duração · ▶; se a animação tem descrição própria, chevron à direita (⌄/⌃); tocar no chevron ou na linha abre-a; a que toca fica marcada (fundo + barra de progresso) · Editor 5.1 uma animação › About (opcional) · código `TsListRow` + estado novo «expanded» (elemento da tab App, 1.2.4 List and row) · dados `animation.about?` · rec. · MD10 (comentário 5)
- [ ] MD-196 · Cada domínio dá a forma das suas médias no mundo com 4 verbos da tab App: Encaixar (no `w:`, alinhada) · Flutuar (perto do lugar, profundidade 1-3) · Passar (atravessa a parede num caminho, ex. a procissão) · Sobrepor (animação por cima da imagem encaixada); várias ao mesmo tempo (no máx. 1 encaixada + 1 sobreposta + 3 a flutuar + 1 a passar) · Editor 5.2 Media looks › In the world (Fit · Float · Pass · Over) por registo · código `WorldMediaRule` (puro: verbo → caixa, profundidade, caminho) · dados `media/<home>.json › world {verb, w?, depth?, path?}` · rec. · MD12 (comentários 10, 15)
- [ ] MD-226 · Pares «página no ecrã ↔ página no mundo»: recomendado A «Uma página, dois lugares»: o mesmo modelo de página nos dois sítios, com a mesma cabeça (✕ · Screen ‖ Wall · ⌄), as mesmas linhas na mesma ordem (filtro, carrossel) e a mesma barra em baixo; só a média muda de sítio (moldura ↔ azulejos) e a folha desce. B = a doca própria da R10 (abas no topo da doca, fita, cápsula) e C = «a página sem a moldura» (as linhas todas na doca) = analisadas · Editor 1.2.8 Page templates › cada modelo › Places (Screen · World) · código `PageView` + `PagePlace {Screen, World}` (Services/Runtime/Ui/Screens) · rec. · MD14 (pedido principal dele)
- [ ] MD-244 · Esqueletos no Editor (comentário f): 1.2.8 Page templates (geral: zonas cabeça · linha · palco · linhas · palavras · barra; Places Screen · World; Help for the visitor) → esqueleto do domínio (1.2.12 Media kit: Media gallery page · Media item page · Media tab = a galeria como secção · Media preview block = Best of) → clientes (3.1 a parede, 3.2 uma zona, 3.3.4 um POI, 6.1 um percurso) só entregam o `MediaSet`; o mesmo para About (4.3), Stories (6.4), Games (6.2), Guide (7.2); nenhuma opção duplicada · rec. · MD14 (comentário f)
- [ ] MD-252 · 3D na página do ecrã (comentário 6): o modelo sobre um palco transparente a 30 % (papel 30 %, a câmara vê-se), não uma caixa sólida; a placa dos comandos fica a 82 % · Editor 1.2.1 Tokens › Glass › Stage glass (30 %, novo token `--ts-glass-stage`) · 1.2.12 Media kit › Item page › 3D stage (See-through (default) · Solid) · rec. · MD15 (comentário 6)
- [ ] MD-270 · Um só campo para «na parede»: o registo diz `world {verb, w?}` (MD-196); sai `lay_on_wall` Off · Visita · Jogo (MD-104/160); «On the wall» existe em todos os itens (MD-230), com `w:` encaixa com as ajudas (MD-250), sem `w:` flutua; o jogo de pousar e os níveis (MD-122) são dos Jogos («Put it in place», MD-227) · Editor 5.1 › In the world (verbo, sítio) · rec. · MD-FINAL (conflito MD-104 ↔ MD-227/230/250)
- [ ] MD-272 · Página do item: a cabeça diz tipo · data («Photo · 1662»); a barra de itens conta a lista aberta («3 of 12», com filtro «2 of 5»); o nome do filtro só no Field-botão da galeria (sai o subtítulo «All · 1700 · 3 of 12» do MD-136) · rec. · MD-FINAL (conflito MD-136 ↔ MD-247)
- [ ] MD-273 · A MD4 junta-se (MD-70): ficam a média da parede inteira em 3.1.8 «The wall's media» (o conjunto + «This wall changes», vazio = tab App), o som da zona no Mini (3.2 › Its sound), as fontes por sujeito `Media/Runtime/Sets/` (Place · Route · Zone · Wall) e o movimento «abre a crescer da peça de origem e volta a ela» (OpenFromOrigin; Reduzir movimento = sem animar); o resto da MD4 está nas linhas MD-25..39 ou substituído (MD-34, 36, 37, 26) · rec. · MD-FINAL
- [ ] MD-274 · Fechar a página com um vídeo a tocar = o Mini segura o som com a capa e o capítulo, como o áudio (MD-35, uma só reprodução, MD-27); o vídeo pequeno a flutuar (MD-23) fica opção do Editor (Off) · Editor 1.2.12 › Item page › Leaving while playing (Mini (default) · Floating video) · rec. · MD-FINAL (conflito MD-23 ↔ MD-35)
- [ ] MD-275 · Guia IA nas páginas da Média = as peças já feitas no DC (painel do guia, botão Avatar, Mini, mostrar, mão, frase acesa); os desenhos do Guia nas maquetas da Média são só esboço; nunca uma segunda versão · Dev 12 dez «usar o que já está feito do domínio DC» · dono DC
- [ ] MD-279 · Merge com o DC: cada bloco U-MD confirma o que o DC já construiu (U-DC4..22) e ajusta em vez de duplicar; a ronda de adaptação (MD-260, U-MD15) lista cada peça DC tocada · Dev 12 dez
- [ ] MD-281 · Subtítulo da página do item = tipo · data; nas médias com tempo + a duração («Photo · 1662», «Video · today · 0:55», «Audio · 1580s · 3:11», «3D model · c. 1700», «360° · c. 1700», «Animation · 1662 · 0:20», «Then & now · c. 1750 · today»); o título diz o que se vê; os capítulos ficam na barra do tempo · afina MD-272 · rec. · LY-MD (12 dez)
- [ ] MD-300 · Os intervalos dos períodos são as eras da parede (8.2 Terms, kind Era); o registo guarda só `depicts` (ano ou era), nunca eras próprias · rec. · U-MD packets (colheita R4·6) · U-MD1/U-MD4
- [ ] MD-302 · Conjunto implícito: sem `media.items[]` no lugar, o conjunto = as médias dos blocos do cartão pela ordem do cartão, cada ficheiro casado com o seu registo por `file`; sem registo = registo só em memória (tipo pelo ficheiro); o Editor só grava um registo quando o autor lhe dá alguma coisa (como as regiões, DC-241); repetidos pelo ficheiro saem · rec. · U-MD packets (auditoria) · U-MD1
- [ ] MD-303 · Audio Guide e Antes/depois → registos num movimento único do Editor (`MediaRecordsMove`, como o `WorldDocumentMove`), corrido no bloco que muda a vista (U-MD6 então e agora, U-MD7 áudio), nunca antes; o U-MD1 dá só o esquema e o ensaio (o `WallDataMigrator` migra um ficheiro de cada vez e não cria registos) · rec. · U-MD packets (auditoria; afina MD-110 e o plano) · U-MD1
- [ ] MD-304 · Barra de itens com uma só casa: 1.2.8 Page templates › Item page › Item bar (`design.json › templates.item_page.item_bar`, Bottom por omissão); sai `item.item_bar` do `app/media.json` (doc final f) · rec. · U-MD packets (conflito MD-247 ↔ doc final f) · U-MD3
- [ ] MD-311 · Regra «reutilizar e fundir» (Dev 12 dez) aplicada aos duplicados do código: moldura = `TsMediaFrame` (o `MediaFrame` do cartão passa a cliente, DC-224, U-MD6); pinça = `PinchRule` (o `ZoomPanSurface`/`ZoomPanRule` leem-no, U-MD6); reprodução = `MediaService` (o `CardSoundRule` passa a `PlaybackRule` no U-MD1, os coordenadores entram no U-MD7); cartão na parede = o `CardOnWallView` cresce para anfitrião da World page (U-MD3); folha = `TsSheet` (U-MD3) · rec. · U-MD packets (Dev 12 dez) · U-MD1/U-MD3/U-MD6/U-MD7
- [ ] MD-313 · Ficheiros: `app/media.json` (família `app.media`) + parede `media-kit.json` (família `media-kit`: o conjunto da parede inteira, 3.1.8, + «This wall changes»); os registos ficam na família «media» (`media/<id>.json`, U-DC16); muda o «Data/media.json» do MD-32 (a família «media» já existe) · rec. · U-MD packets (Q1, OK do Arquiteto) · U-MD1
- [ ] MD-314 · Assembly `TileStories.Media` no nível 7 (`AssemblyLevelTests`), refere Data · Services · Services.Ui · LookKit · Wall · WallTime (Geo só no U-MD13); Card, Guide e AppShell referem-na; o registo fica em TileStories.Data (asmref); afina MD-30 («entre Geo e Card») · rec. · U-MD packets (Q9, OK do Arquiteto) · U-MD1
- [ ] MD-317 · `MediaKind` fica tipos de ficheiro; animação é `kind` do registo e «então e agora» = foto com `then_now` (MD-110) · rec. · U-MD packets (Q5, OK do Arquiteto) · U-MD1
- [ ] MD-319 · Ordem do Best of: destaques automáticos pela ordem animação · 3D · então e agora · 360 · vídeo, depois as fotos com ☆ do autor; no máx. 1 grande + 3 (`MediaHighlightsRule.Pick`, U-MD1) · rec. · U-MD packets (colheita R6·4, m9_b_best) · U-MD12
- [ ] MD-327 · Dados dos períodos = os do Tempo (existem): pontos = `TimeStop` do eixo Years (com `imp`); eras = Terms kind Era (MD-300); momento com 2.ª linha = `TimeHighlight` com `zoom.stops`; sai o `moments[]` novo do MD-147; a ordem por tempo = `GalleryOrderRule.ByDate` (WallTime) · rec. · U-MD packets (auditoria) · U-MD4
- [ ] MD-328 · Animações e Wall Life: a predefinição de efeito de uma animação (`animation.preset`, 5.2 Effect presets) = um look do Wall Life (`wall-life.json › looks`, `EffectDefinition`); as animações da própria parede = os usos do Wall Life (3.1.5) lidos pelo Animate › Wall; sem `world.json › wall_layer.animate[]` nem `places/<id>.json › animate[]` novos; o orçamento = `EffectBudgetRule` · rec. · U-MD packets (auditoria; afina MD-79, 113, 199) · U-MD9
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
- [ ] MD-357 · Animação nova de um item (regra dev 12 dez): 5.1 uma animação › Effect preset tem «New look…», que cria o look na biblioteca central do Wall Life (hoje `wall-life.json › looks`, 5.2 Media looks) e o escolhe; nunca uma cópia nem um override no item; Calm/Reduzir = o `calm`/`reduced` do look (sai `animation.calm` do registo); `styles[]` = ids de looks do Wall Life; elementos/tokens novos de animação entram pelo Wall Life e pela tab App · rec. · Dev 12 dez (linha 30) · U-MD1a (dados) + U-MD7/U-MD9 (Editor)
- [ ] MD-359 · Casas corrigidas das linhas de 12 dez: MD-337 e 338 → U-MD4 (galeria; `GridDensityRule` 1-6); MD-339 → U-MD5; MD-340 → U-MD4 (ecrã) + U-MD10 (doca); MD-343 → U-MD7 (`SegmentBarRule`); MD-345 → U-MD2 (ícone) + U-MD8; MD-347 → U-MD7 (Mini) + U-MD15 (Guia); MD-334, 341 → U-MD2; MD-342 → U-MD3; MD-335/336 → todas as peles · líder Média · registo (nada a construir)
- [ ] MD-360 · Registo como construído (U-MD1a): `animation.base` é `@base` em C# e a chave JSON é «base»; o `text` de um ponto é só `[Scoped(Words)]` (não existe `LongText`); `name` do registo é texto do autor (string), nunca do visitante; `MediaPoint.at` e `focus` são `float[]`; sem `imp` no registo (MD-259) e sem campo para os nomes dos capítulos na linha do tempo (MD-343 = opção do Editor no U-MD6) · rec. · líder Média + worker · U-MD1a
- [ ] MD-361 · Ficheiros do kit como construídos (U-MD1a): `AppMediaDocument : MediaKitSettings` e `MediaKitDocument {set {items}, changes}`; herdar = texto «», número -1, lista vazia; sim/não = escolha «» · on · off; `columns` int, `world_breaks` float[2]; a família `app.media` entra na lista de famílias da tab App do `WallDocumentFamilyTests` · rec. · líder Média + worker · U-MD1a
- [ ] MD-362 · Respostas do Arquiteto (12 dez) às Q1-Q4 do líder: eras entram pela porta Tempo/Palavras antes do U-MD4 (MD-349); «New look…» cria o look no `wall-life.json` desta parede por agora (os looks são da parede, MD-357); no índice as linhas do registo (5.1) passam a dono `media` e as de direitos ficam com `services`, o nó 5.1 fica na tab Library; os campos de direitos ficam com a Biblioteca/créditos (MD-353); a Média passou o teto de 70k do ctx: os construtores usam `ctx.py Media --focus <pastas>`, o teto não sobe · Arquiteto · U-MD1b
- [ ] MD-363 · Conjunto implícito (afina MD-302): quais ficheiros contam diz-o a definição do campo (`BlockFieldDefinition.InMediaSet`, só campos Asset), nunca a extensão (um 360 é um JPG): galeria `pictures[].image`, antes/depois `before` (o `after` é o «agora», MD-110), zoom `image`, hotspot `image`, vídeo `clip`, guia áudio `clip`, 3D `model`, 360 `panorama`, cabeça `image` e `second_image`; nunca pósteres, fallbacks, legendas, o clip em ciclo nem o modelo da cabeça; a ordem = a ordem que o cartão mostra (`BlockStackBuilder`), não a lista crua; o Card dá os ficheiros (`CardMediaFilesRule`), o AppShell liga-os ao `MediaService.FilesOf` · rec. · líder Média · U-MD1b
- [ ] MD-364 · Motor da Média (U-MD1b): `PlaybackRule` = N leitores (ganha o que acabou de começar; empate = o vídeo; pausa os outros, nada para), com a forma de 2 leitores para o `CardSoundCoordinator` até ao U-MD7; `MediaDepthRule` recusa `world` (o mundo é um lugar da mesma página, MD-226); o `MediaService` é o único leitor dos registos (o `CardHost` delega) e lê também `app.media` e `media-kit` (`Settings = MediaKitRule.Resolve`); `IMediaPort` em Services com `MediaPort.Resolve` (o objeto da sessão → o seu serviço), posto no arranque; a escolha de datas no Editor = `TimeTagPicker` do Tempo (WallTime/Editor), reutilizado depois pelo Wall Life · rec. · líder Média · U-MD1b
- [ ] Dev 12 Dec (binding, the Architect's brief): «completeness over speed · see what exists, no duplicates; reuse and improve existing skeletons, merge duplicates · harvest the good detail of every round · same skeletons screen ↔ world and across domains · everything from App tab tokens and elements · data fields are a framework · dates always from WallTime».
- [ ] Architect 12 Dec, Q1-Q4 accepted:
  - Q1: eras come in through the Time/Words port before U-MD4 (MD-349). Here, `when` = stops · years · moments only.
  - Q2: «New look…» creates the look in **this wall's** `wall-life.json › looks` for now (MD-357; the looks are wall-scope today).
  - Q3: index ownership: the record rows move to owner `media`; the rights rows stay with `services`.
  - Q4: the rights fields stay with Library/credits (MD-353).

### How the lines land here (the plan repeats this with [x] per ID)
- **Applied (engine):**
  - MD-27 (`MediaService` Open · Go · Back · Close, one playback, events).
  - MD-28 (`MediaSet {subject, items, stages, axis}` + `MediaOrigin`).
  - MD-111 (`CarouselRule`: from the gallery = the filtered list, else All; the marks).
  - MD-114 → MD-226 (`MediaDepthRule`: max 4; Animate never stacks; Compose last; the world is a place of the same page, never a level).
  - MD-109 (`MediaKindsRule` counts + limits as warnings).
  - MD-110/317 (`KindOf`: then & now = a picture with `then_now`).
  - MD-141/142/319 (`MediaHighlightsRule.Pick/Blocks`).
  - MD-272/281/348 (`MediaWhenRule`: `when` → `DepictsSource.Depicts`, the head's date part).
  - MD-302 (`PlaceMediaSource`).
  - MD-273 (`Media/Runtime/Sets`: Place + Wall; Route/Zone planned, MD-29/38).
  - MD-311 (`CardSoundRule` → `PlaybackRule`; one reader of the records).
  - MD-30 (`IMediaPort` in Services).
  - MD-361 (`MediaKitRule.Resolve`: framework → app → wall).
- **Applied (Editor):**
  - MD-31 + MD-244 (1.2.12 = the domain's skeleton; clients only hand a set).
  - MD-128/129/131/274/338 (bound 1.2.12 rows).
  - MD-273/313 (3.1.8).
  - MD-353/348/352/270/110/141 (5.1 record rows).
  - MD-302 (3.3.4 «Make this order the place's own»).
  - MD-357 (the «Effect preset» picker of Wall Life looks + «New look…», read-only until U-MD7/9, see step 9).
- **Data shape only, behaviour later:** MD-303 (`MediaRecordsMove`, dry run only; it runs in U-MD6/U-MD7). MD-350/351 (model/panorama read-only in 5.1 until U-MD8). MD-154 (`animation.about` = the record's About; list rows are U-MD9).
- **Kept / N/A:** MD-19, 25, 38, 81, 101, 196 (world verbs are data; `WorldMediaRule` is U-MD13), 275, 279 (no DC or Guide piece is touched; the Guide's `GuideShowRows` keeps naming 5.1), 300, 327, 328, 331, 332, 333, 349, 359, 360.
- **[!] resolved here (lead):**
  - MD-302 says «in card order». The card draws blocks in `BlockStackBuilder`'s order (families), which is not the raw `card.blocks` order, so the implicit set follows the **shown** order. This is the planted break.
  - MD-302 «as médias dos blocos»: which file fields count is declared on the field definition (`BlockFieldDefinition.InMediaSet`, step 5), never guessed from the extension. Posters, fallbacks, captions, before_after's `after` (the «now», MD-110) and decorations are not items.

## What exists (read before planning; «existe: <owner>» / «nada encontrado: <searches>»)
| Step | Finding |
|---|---|
| Two-player rule | existe: `Card/Runtime/Rules/Video/CardSoundRule.cs` (`namespace TileStories.Card`; `enum Step {None, PauseAudio, PauseVideo}`; `Decide(audioWas, audio, videoWas, video)`). Callers: `Card/Runtime/Video/CardSoundCoordinator.cs:33-38`. Comments only in `Card/Runtime/Sheet/Screen/CardOwners.cs:12` and `Card/Runtime/Video/CardVideoService.cs:13`. Test: `Card/Tests/EditMode/CardVideoRulesTests.cs:98-106` (one method, 7 asserts). |
| Region lookup | existe: `Card/Runtime/Rules/Show/RegionLookupRule.cs` (`namespace TileStories.Card`; uses Data + Services only; its header already says «Media takes it when it builds its own»). Callers: `Card/Runtime/Show/CardShowTargets.cs` (143, 235), `PoiEditor/Editor/Places/POIEditorToolWindow.CardContent.cs` (401-433), `PoiEditor/Editor/Places/RegionPicker.cs:50`. Tests: `Card/Tests/EditMode/RegionLookupRuleTests.cs`, `MediaRegionsDataTests.cs` (136-148), `PoiEditor/Tests/EditMode/RegionDrawerTests.cs:46`. Grep each file for `using TileStories.Card` before you remove anything. |
| Records reader | existe: `Card/Runtime/Sheet/CardHost.cs:25-63`: `MediaRecords`, `_media`, `ReadMedia()` (an `ItemsRead` over `WallRegistrations.Media`; the Editor answers at once, a device reads over frames with `StartCoroutine(Rest)`), `UseMedia(List<MediaRecord>)`. Other readers: `PoiCardHost.MediaRecords` (line ~519, through `CardHost.Of`), `CardShowTargets:47`. |
| Live push | existe: `Card/Editor/LivePlayModeMediaApplier.cs` (Order 125, Families `[media]`, `CardHost.Of(session).UseMedia(copy)`). The precedent for two families: `Wall/Editor/LivePlayModeWorldApplier.cs` (World + AppWorld, Order 190). |
| Session component | existe: `CardHost.Of(WallSession)` (GetComponent or AddComponent) and `WorldLayer.Of(session)` (reads `Session.Documents.Read(family, r => …)` in a coroutine). `WallSession`: `Wall/Runtime/Session/WallSession.cs`. **A static «running session»: nada encontrado** (`grep "static WallSession (Current|Active|Running)"`). |
| Static ports | existe: `AppShell/Runtime/AppShowTargets.cs` (`Current {get; private set;}`, `Boot()`, `ResetStaticState`); `AppShell/Runtime/StaticState.cs` (40 entries, `new Entry(typeof(X), X.ResetStaticState, "Current")`); `StaticStateGuardTests` and `StaticStateResetTests` (TestKit/EditMode); `AppBoot.Start` (`AppVisitHost.Compose()` pattern, the Geo `GeoSiteHost.Boot()` line). |
| Card's media files | existe: `Wall/Runtime/Rules/BlockMediaRule.cs` (`Images(block)`: image paths only, by extension). `MediaPathRule` (`Services/Runtime/Media`): `MediaKind {None, Image, Audio, Captions, Video, Model, Panorama}`, `KindOfExtension` (a panorama is a JPG, so the kind cannot come from the extension). `BlockFieldDefinition.Media` (Asset fields; `Card/Runtime/Blocks/BlockFieldDefinition.cs`). `BlockRegistry.Shared`, `BlockRegistry.Validate`. `BlockStackBuilder.Build(poi, settings, registry, …)` = the order the card draws. **A «which file fields are the place's media» flag: nada encontrado** (`grep "InMediaSet\|MediaSetField\|IsMediaItem"`). |
| Asset fields today | existe: gallery `pictures[].image`; before_after `before` and `after`; zoom_image `image`; hotspot_image `image`; video `clip` (PerLanguage), `poster`, `captions`; audio_guide `clip` (PerLanguage), `captions`; model_3d `model`, `fallback`; panorama_360 `panorama`, `fallback`; header `image`, `second_image`, `loop_clip`, `model`; place_in_ar `model`; knowledge check `image_<slot>`; today map `image`. |
| Dates | existe: `TimeTag {axis, stops, from, to, zoom}`. `TimeTagRule.Words(TimeRule, tags, language, audience)` reads «1662 to 1662» for a year. `TimeRule(WallTimeDefinition, nowYear)`. `DepictsSource(id, kind, name, caption, credit, depicts)` + `DepictsRule.Of(source, nowYear)` → `Depicts {Date, Span, Proposed, From}`. `GalleryOrderRule.ByDate/Years<T>(items, recordOf, nowYear)` (`WallTime/Runtime/Rules/{Depicts,Gallery,When}`). **`new DepictsSource` outside tests: nada encontrado**, so `MediaWhenRule` is its first runtime caller. |
| Time picker in the Editor | **A `TimeTag` picker or drawer: nada encontrado** (`grep -rln "TimeTag" */Editor` = none). Precedent for Time drawing a row on another node: `WallTime/Editor/PlaceTimeRows.cs` (`[EditorRow("places.a-poi.identity.lost-in")]`, `ctx.Item is POIData`, `new TimeRule(ctx.Record(WallTimeRegistrations.Time), DateTime.UtcNow.Year)`). |
| Duration words | existe: `Card/Runtime/Rules/Blocks/TimeCodeRule.cs` (Card, level 8: Media cannot call it). Check it for a seconds → «m:ss» formatter (step 3). |
| Inherit helper | existe: `Wall/Editor/WorldRows.cs` (`Level {App, Wall}`, ONE `Inherit` helper: greyed «inherits · <where>» / «Own · Reset», one Undo per edit; `ctx.Record(family)`). |
| Bound rows | existe: index rows with `field: "<family>:<path>"` + `cell` + `options`/`range`/`source` (e.g. `app.design:components.subRow`, cell `none`); `EditorRowBindingTests`; `indexParts` (the parts the Unity Editor draws; every row on such a part is bound or `[EditorRow]`). |
| One-time move | existe: `Wall/Editor/WorldDocumentMove.cs` (`Apply(WallDocumentSet)`). |
| Wall Life looks | existe: `Wall/Runtime/Data/WallLifeDocument.cs` (`looks List<EffectDefinition {id, name, kind, …}>`, wall scope, `WallRegistrations.Life`); Editor 5.2 `library.media-looks` and 3.1.5 (planned). |
| Index nodes | existe: 1.2.1-1.2.11 (1.2.11 `app.design-system.in-the-world`, owner wall, part `ap:world`); 3.1.1-3.1.7 (3.1.4 `places.the-wall.the-wall-s-time`, owner time); 3.3.4 `places.a-poi.media` (owner card, parts `pl:mediarefs`, `pl:make`; rows `the-place-s-media`, `make-media`, `add-move-up`); 5.1 `library.all-media` (owner services; parts `ml:all`, `mk:queue`; rows `each-record`, `depicts` (owner time), `its-role` (owner stories), `used-in-n-places`, `review-queue`, 2 later rows); 4.6 row `card.card-controls.picture-viewer-video-player`; 5.2 rows `the-presentation`, `picture-viewer`, `the-video-player-s-options`. **1.2.12 and 3.1.8: nada encontrado.** `moved` entries `{what, from, to, fromId, id, proposal}`. |
| New names | nada encontrado: `class|interface|struct (PlaybackRule|CarouselRule|MediaHighlightsRule|MediaDepthRule|MediaKindsRule|MediaWhenRule|MediaKitRule|PlaceMediaSource|WallMediaSource|MediaFile|MediaService|MediaSet|MediaState|MediaOrigin|IMediaPlayer|IMediaPort|MediaPort|AppMediaHost|CardMediaFilesRule|MediaKitRows|MediaRecordRows|MediaRecordsMove|TimeTagPicker)` under `Framework/**`. Rerun this grep yourself before step 1. |

## Files
**Move** (`git mv`, keep the history; then change the namespace to `TileStories.Media`):
- `Card/Runtime/Rules/Show/RegionLookupRule.cs` → `Media/Runtime/Rules/RegionLookupRule.cs`. Rewrite the header: «Media's own; the card's show targets, the region drawer and the picker read it».
- `Card/Runtime/Rules/Video/CardSoundRule.cs` → `Media/Runtime/Rules/PlaybackRule.cs` (renamed, generalised, step 2).
- `Card/Tests/EditMode/RegionLookupRuleTests.cs` → `Media/Tests/EditMode/RegionLookupRuleTests.cs` (same test assembly through the asmref).
- `Card/Editor/LivePlayModeMediaApplier.cs` → `Media/Editor/LivePlayModeMediaApplier.cs` (step 6).

**Create** (under `TileStories/Assets/Framework/`):
- `Media/Runtime/Rules/`:
  - `CarouselRule.cs`, `MediaDepthRule.cs`, `MediaHighlightsRule.cs`, `MediaKindsRule.cs`, `MediaWhenRule.cs`, `MediaKitRule.cs`.
  - All pure; `RulePurityTests` covers the folder: no UnityEngine object, no static state.
- `Media/Runtime/Sets/`: `MediaFile.cs` (`struct MediaFile {string File; string Kind}`), `PlaceMediaSource.cs`, `WallMediaSource.cs`.
- `Media/Runtime/Service/`: `MediaSet.cs` (+ `MediaOrigin`), `MediaState.cs`, `IMediaPlayer.cs`, `MediaService.cs`.
- `Services/Runtime/Media/IMediaPort.cs`: `IMediaPort` + `static class MediaPort {Func<GameObject, IMediaPort> Resolve; IMediaPort For(GameObject); ResetStaticState()}`.
- `AppShell/Runtime/AppMediaHost.cs`: `Compose()`, called from `AppBoot.Start` beside `AppVisitHost.Compose()`. It sets `MediaPort.Resolve = go => MediaService.Of(go ? go.GetComponent<WallSession>() : null)` and `MediaService.FilesOf = blocks => CardMediaFilesRule.Files(…)`.
- `Card/Runtime/Rules/Blocks/CardMediaFilesRule.cs` (Card's own: it reads Card's definitions): `Files(POIData place, CardSettings settings, BlockRegistry registry) → List<MediaFile>`. It walks the blocks in `BlockStackBuilder.Build`'s order. Each `InMediaSet` field gives the field's own asset, else its first language's (as `BlockMediaRule.Images`), then its items'. Kind: Image → `picture`, Video → `video`, Audio → `audio`, Model → `model`, Panorama → `panorama`. `default:` stock keys are skipped.
- `Media/Editor/Media.Editor.asmref` (→ the `TileStories.Editor` GUID; copy `WallTime/Editor/WallTime.Editor.asmref`).
- `Media/Editor/MediaKitRows.cs` (1.2.12 + 3.1.8), `Media/Editor/MediaRecordRows.cs` (5.1 + 3.3.4), `Media/Editor/MediaRecordsMove.cs`.
- `WallTime/Editor/TimeTagPicker.cs`:
  - The one «When» picker: a pick of the wall's stops (names), a year or a span (from-to), or a moment (a highlight's name). It returns a `List<TimeTag>`; names, never ids.
  - Reused later by Wall Life uses (`EffectUse.when`), so it lives with Time.
  - `WallTime/Editor/MediaWhenRow.cs`: `[EditorRow("library.all-media.depicts")]` (owner time, drawn on the record that `ctx.Item` hands in).
- `Media/Tests/EditMode/`: the fixtures below. `Media/Tests/PlayMode/Media.Tests.PlayMode.asmref` (→ `TileStories.Tests` GUID) + `MediaServiceSceneTests.cs`.

**Change:**
- `Card/Runtime/Blocks/BlockFieldDefinition.cs`: add `public bool InMediaSet;` with a one-line comment: «Asset only: this file is one of the place's media (the implicit set, MD-302)». `BlockRegistry.ValidateFields` refuses it on a non-Asset field.
- `InMediaSet = true` on exactly these fields:
  - `Card/Runtime/Blocks/Media/BuiltInBlocks.Media.cs`: gallery `pictures[].image`, before_after `before`, zoom_image `image`, hotspot_image `image`, video `clip`, model_3d `model`, panorama_360 `panorama`.
  - `Card/Runtime/Blocks/Guides/BuiltInBlocks.Guides.cs`: audio_guide `clip`.
  - `Card/Runtime/Blocks/About/BuiltInBlocks.About.cs`: header `image` and `second_image`. This is open question Q1; the recommendation is in.
  - Not: posters, fallbacks, captions, before_after `after`, header `loop_clip` and `model`, place_in_ar, knowledge check, today map.
- `Card/Runtime/Sheet/CardHost.cs`: `MediaRecords => MediaService.Of(_session).Records`; `UseMedia(list) => MediaService.Of(_session).UseRecords(list)`. Remove `_media`, `_mediaRead`, `ReadMedia`, `Rest`. The read moves whole into `MediaService` (the same device coroutine path). Keep both members: their callers stay.
- `Card/Runtime/Video/CardSoundCoordinator.cs`: call `PlaybackRule` (the two-player overload); its comment names `PlaybackRule`. Fix the comments in `CardOwners.cs:12` and `CardVideoService.cs:13`.
- `Card/Tests/EditMode/CardVideoRulesTests.cs`: remove the `CardSoundRule_…` method and the «CardSoundRule» word in its header (the cases move to `PlaybackRuleTests`).
- The `RegionLookupRule` callers listed in «What exists»: add `using TileStories.Media;` (remove `using TileStories.Card;` only where nothing else needs it).
- `AppShell/Runtime/AppBoot.cs`: `AppMediaHost.Compose();`.
- `AppShell/Runtime/StaticState.cs`: entries for `MediaPort` («Resolve») and `MediaService` («FilesOf»).
- `PoiEditor/EditorIndex.json` (authorised for this round; the lines below), then `python proj_guides/_6.1_Editor_Index/render_index.py`, which regenerates `counts` and `lab_src/EDITOR_INDEX.md`.
- `tools/notes.tsv`: rows for `Media/Runtime/Rules`, `Media/Runtime/Sets`, `Media/Runtime/Service`, `Media/Editor`, `Media/Tests/PlayMode` (ASCII, one line each).
- `DOMAINS.md` Media row: state `scaffold` → `engine`. Never touch the cap.

## The engine (exact shapes)
- **`PlaybackRule`:**
  - `struct Player {bool Was; bool Now; bool IsVideo}`; `List<int> Pause(IReadOnlyList<Player> players)`.
  - Logic: started = Now && !Was. None started → none. Winner = the first started video, else the first started.
  - Pause every other player that is `Now`. Nothing is stopped.
  - Keep `enum Step` + `Decide(audioWas, audio, videoWas, video)` as the two-player form over `Pause` (`CardSoundCoordinator` calls it until U-MD7 folds the coordinator into `MediaService`).
  - The header keeps today's words (who wins, nothing stopped, resume where it was).
- **`MediaSet`:**
  - `{string Subject; IReadOnlyList<MediaRecord> Items; IReadOnlyList<string> Stages; string Axis}` (MD-28). `Subject` = `poi:<id>` | `wall` (route/zone planned).
  - `MediaOrigin {string Path; VisualElement Element}` (null Element in the world; `Path` a ShowTarget path).
- **`MediaState`:** `{IReadOnlyList<string> List; string Item; int Columns}` (layer V, session).
- **`MediaService`** (MonoBehaviour on the session object, `static Of(WallSession)`, as `CardHost.Of`):
  - **Records:** `Records` (read once; the device coroutine path from CardHost) and `UseRecords(List<MediaRecord>)`.
  - **Documents:** `App` (`AppMediaDocument`) and `Kit` (`MediaKitDocument`), read like `WorldLayer.Read`. `UseKit(app, kit)` for the Live push. `Settings => MediaKitRule.Resolve(App, Kit)`.
  - **Sets:** `SetOf(string subject)`: `poi:<id>` → `PlaceMediaSource`, `wall` → `WallMediaSource`, else an empty set.
  - **Stack:** `Open(MediaSet, string item, MediaOrigin)` pushes a level when `MediaDepthRule.CanPush` (else false). `Go(int step)` and `Go(string item)` move inside `State.List` (`CarouselRule.Next`). `Back()` pops one level. `Close()` pops all; it returns the origin and the caller runs `UiEffects.CloseToOrigin(Origin.Element)`.
  - **Playback:** `Play(IMediaPlayer)` registers a player; on its `Changed`, `PlaybackRule.Pause` decides. `Playing` (the one playing or null).
  - **Events** (in order): `Opened`, `Changed`, `Closed`, `PlaybackChanged`.
  - It implements `IMediaPort` (`Open(subject, itemId, originPath)`, `Close()`, `IsOpen`).
  - `public static Func<POIData, IReadOnlyList<MediaFile>> FilesOf` (set by `AppMediaHost`; null = no implicit set; listed in StaticState).
- **`PlaceMediaSource.Set(POIData place, IReadOnlyList<MediaRecord> records, IReadOnlyList<MediaFile> files)`:**
  - Explicit `media.items` (record ids) keep their order; unknown ids are dropped (an Editor warning, never a block).
  - Absent or empty → `files` in order. Each is matched by `RegionLookupRule.RecordOf(records, file)`. No record → an in-memory `MediaRecord {id = "", kind from the MediaFile, file}`, never written.
  - Duplicates by `RegionLookupRule.Key(file)` are dropped (the first stays).
- **`WallMediaSource.Set(MediaKitDocument kit, records)`:** `kit.set.items` in order. Header: «not an asset loader».
- **`CarouselRule`:**
  - `ListFor(MediaSet set, string filterKind, bool fromGallery)`: from the gallery = the filtered ids; anywhere else = all ids (MD-111).
  - `Next(list, item, step)`: clamped, no wrap. Write the test first and ask the Lab print `m10_b_rec` whether the end wraps; no wrap unless a line says so.
  - `Mark(MediaRecord r, string length)` → «0:55» · «3D» · «360°» · «⇆» (then & now) · «✦» (animation) · «♪» (audio) · «» (picture).
- **`MediaDepthRule.CanPush(IReadOnlyList<string> stack, string kind)`:** at most 4. `animate` never stacks. `compose` is last (nothing after it). The world is not a level (MD-226): `world` is refused as a kind.
- **`MediaHighlightsRule`:**
  - `Pick(set, max = 4)`: first the wow kinds in the order animation · model · then & now · panorama · video (MD-319), then the pictures with `highlight`. At most 1 big + 3.
  - `Blocks(set, cardBlockCount, placeBlocks)`: `placeBlocks` = `media.blocks` (`""` auto · `best_of` · `none`). Auto gives Best of, plus at most 1 extra wow block when the place has ≥ 2 of that kind and the card has ≤ 6 blocks. A poor place (< 4 media) gets a simple strip (MD-142).
- **`MediaKindsRule`:**
  - `KindOf(record)`: `then_now` set on a picture → `then_now`; else `kind`.
  - `Counts(set)` (only the kinds present, in `MediaKitRule`'s kinds order, MD-128).
  - `Limits(set)` → warnings by MD-109: photos 5-30, video 0-3, audio 0-3, then & now 0-3, animations 0-5, 3D 0-1, 360 0-2.
  - The warnings use names and plain words, never ids.
- **`MediaWhenRule`:**
  - `Source(MediaRecord r, TimeRule time) → DepictsSource`.
  - Depicts from the first tag of `when`:
    - a stop → that stop's `date`;
    - a span → «from» when from = to;
    - a moment → its highlight's span read the same way;
    - empty → «».
  - `DepictsRule` then proposes from caption/name/credit (MD-348).
  - Test `DepictsRule.Of` on «1580-1600» first. If it parses a span, a span writes «from-to»; else «c. <from>» and an `[!]` in the report.
  - `HeadDate(r, time, nowYear, string length)` → «1662», «today · 0:55», «c. 1700» (the date part of MD-281). The kind word comes from the caller (U-MD3 skins).
  - The `length` words: if `TimeCodeRule` has a formatter, the caller passes the string (no copy); else `MediaWhenRule.Length(seconds)` («m:ss») and a note in the report.
- **`MediaKitRule.Resolve(AppMediaDocument app, MediaKitDocument kit) → MediaKitSettings`:**
  - Each field: the wall's `changes` if set, else the app's, else `MediaKitDefaults`.
  - Inherit = `""`, `-1`, or an empty list (MD-361).
  - Columns are clamped 1-6; `world_breaks` keeps its 2 values.
  - `Where(field)` → «this wall» · «the App tab» · «the framework» for the Editor's greyed text, so one helper serves runtime and Editor.

## Data examples (put each in a test as a literal)
- `places/painting.json` (LivingRoom, copied), no `media` field → `PlaceMediaSource` gives the `InMediaSet` files of the card in `BlockStackBuilder` order. The expected list is printed in the test name's comment, from the copied file.
- Explicit: `{"media": {"items": ["m_painting_2", "m_painting_1"], "blocks": "best_of"}}` → order 2, 1; `Blocks` → Best of only.
- Kit:
  - `app/media.json`: `{"format": "app.media", "version": 1, "gallery": {"columns": 3, "subrow": "on"}}`.
  - `media-kit.json`: `{"format": "media-kit", "version": 1, "set": {"items": ["m_wall_1"]}, "changes": {"gallery": {"columns": 4}}}`.
  - Resolve → columns 4 (this wall), subrow on (the App tab), single_opens off (the framework), kinds_order = `MediaKitDefaults.KindsOrder`.
- When: a record `{"id": "m_painting_1", "kind": "picture", "file": "images/paco_before_1755.jpg", "when": [{"axis": "years", "from": "1755", "to": "1755"}]}` → `DepictsSource.Depicts` «1755»; `HeadDate` «1755». An empty `when` with the caption «The palace in 1662» → `DepictsRule` proposes «1662», Proposed = true.
- Move (dry run, `MediaRecordsMove.Plan(documents)`): a copied place with an `audio_guide` (clip + captions) and a `before_after` (before, after, start) gives:
  - a record `{kind: audio, file: <clip>, transcript: <captions>}`;
  - a record `{kind: picture, file: <before>, then_now: {now: <the after's record id>}}`, plus a record for `after`;
  - `media.items` in card order.
  - It writes nothing: the files are byte-identical after `Plan`. There is no `Apply` call in this round.

## Steps
**Stage E (engine).**
1. **Moves first, behaviour unchanged.**
   - `git mv` RegionLookupRule (+ its test) and CardSoundRule → PlaybackRule; change the namespace; fix the `using` lines; compile.
   - Run `RegionLookupRuleTests`, `MediaRegionsDataTests`, `RegionDrawerTests` and `CardVideoRulesTests` (still holding the old method until step 2). All green.
2. **PlaybackRule N players.** Write `PlaybackRuleTests`: the 7 old asserts through `Decide`, plus a 3-player case and an «only what started wins» case. Remove the old method from `CardVideoRulesTests`.
3. **Pure rules.** Carousel, Depth, Highlights, Kinds, When, KitRule, each with its fixture.
4. **The field flag + Card's files.** `InMediaSet` + Validate + the flagged fields, then `CardMediaFilesRule` + its test (`BlockStackBuilder` order).
5. **Sources.** `MediaFile`, `PlaceMediaSource`, `WallMediaSource` + `PlaceMediaSourceTests`. **Planted break:** walk `place.card.blocks` raw instead of the shown order. The test must go red on a place whose family order differs (build one in the test). Restore it.
6. **Service + port.**
   - `MediaService`, `MediaSet`, `MediaState`, `IMediaPlayer`, `IMediaPort` + `MediaPort`, `AppMediaHost`, the StaticState entries.
   - CardHost delegates.
   - `LivePlayModeMediaApplier` → `Media/Editor`: Families `[media, app.media, media-kit]` (`MediaRegistrations.AppMedia.Id`, `.Kit.Id`), Order 125. Fingerprint = records + both documents. Apply: `UseRecords(copy)` + `UseKit(appCopy, kitCopy)`.
   - `MediaServiceTests` (EditMode, a session object built as in the CardHost tests) + `MediaServiceSceneTests` (PlayMode).
   - **Commit point E:** the Stage E tests are green. Report the XML path, then continue (or stop here if the Architect split the round).

**Stage F (Editor).**

7. **Index first.** Apply the index lines below, run `render_index.py`, then `EditorRowBindingTests` (still green, because the new parts are not yet in `indexParts`). Add `ap:media` and `wall:media` to `indexParts` only in step 8, with their drawers.
8. **1.2.12 + 3.1.8** (`MediaKitRows`). The bound rows need no drawer code. The read-only foldouts and the «This wall changes» inherit rows are `[EditorRow]`. Reuse `WorldRows`' one inherit helper: if it is private, lift it into a shared `Inherit` (Wall/Editor) used by both; never copy it.
9. **5.1 + 3.3.4** (`MediaRecordRows`, `TimeTagPicker`, `MediaWhenRow`).
   - **5.1:** a foldout per record, collapsed to its `name` (else its file name; never the id). The rows are in the index list below.
   - Details = the `RegionDrawer` (built, U-DC16), called with the record's file, unchanged.
   - About = the 4.3 block drawers (the card's block editor reused, no copy). If they cannot take a record's list, show About read-only and report `[!]`.
   - Model, panorama and animation fields are read-only until U-MD7/U-MD8/U-MD9. The «Effect preset» row is a read-only list of this wall's Wall Life looks by name (MD-357). «New look…» shows, disabled, with the help text «Comes with Animate (U-MD9): creates the look in this wall's Wall Life library». No per-item copy is ever possible.
   - **3.3.4:** the place's set (explicit or implicit, the implicit greyed «from the card»), each row a link to 5.1. The MD-109 limits show as warnings. «Make this order the place's own» writes `media.items` (one Undo step; an `EditorDecision` only if it would drop items).
   - An Editor record is written only when the author gives it something (DC-241). The implicit `id ""` record gets a real id (`RegionLookupRule.NewRecordId`) on its first edit.
10. **`MediaRecordsMove`** (`Plan` only, plus its dry-run test; `Apply` exists but is not called; header: «run by U-MD6 (then & now) and U-MD7 (audio), never before»).
11. **Visual walk** (below), then the Editor tests, then the full filter. Copy the XML.

## Index lines (the worker applies them to `PoiEditor/EditorIndex.json`; authorised by the Architect for this round; editor-rows rules: lowest owner, names never ids, app-agnostic English ASCII help, one field per row)
- **5.1 `library.all-media`:**
  - The unity column becomes «`MediaRecord` (Media/Runtime/Data) · rows `MediaRecordRows` (Media/Editor) · Details = `RegionDrawer` (PoiEditor/Editor/Places, U-DC16) · Depicts = `TimeTagPicker` (WallTime/Editor)». `shown` → `built (part)`.
  - The node owner stays `services` (the Library tab).
  - New rows on part `ml:all`, owner `media`, each `[EditorRow]` (`kind: row`, `data: D.media[].<field>`): `name`, `alt`, `caption`, `credit`, `focus`, `highlight`, `now` (then & now), `in-the-world`, `spot`, `chapters`, `transcript`, `length`, `image-of-the-audio`, `preview`, `about`, `details`, `model` (ro), `panorama` (ro), `animation` (ro, holds the «Effect preset» + «New look…» rows), `used-in-n-places` (exists: set owner `media`, computed from the sets).
  - `library.all-media.depicts` keeps its name «Depicts» and owner `time`. Its unity data → `MediaRecord.when` (`List<TimeTag>`: a pick of the wall's stops, years and moments; eras when Time ports them, MD-349). Remove its Lab `range 1000-2100` only if `EditorRowBindingTests` requires a match; else keep it as the Lab's.
  - **Q3:** `each-record` keeps owner `services`. Its help keeps only the rights fields (source, licence, AI record, evidence and certainty, LODs, still, disclosure label, review state, pack tier); caption and credit move to the new media rows (same words). `review-queue` and the later rows stay `services`; `its-role` stays `stories`.
- **3.3.4 `places.a-poi.media`:**
  - The unity data column becomes `POIData.media` (`PlaceMediaSet {items, blocks}`); the unity column becomes «`MediaRecordRows` (3.3.4 view) · `PlaceMediaSource`». `shown` → `built (part)`.
  - Rows `the-place-s-media` and `add-move-up` (renamed «Make this order the place's own» only if its Lab name says the same; else a new row `make-own-order`) get owner `media` (the lowest owner of the set, MD-31). `make-media` stays as it is (Authoring).
  - New row `media-blocks` (`field: "places:media.blocks"` if `places` is the family id that binding expects; else `[EditorRow]`). Its options are Auto («») · Best of only (`best_of`) · None (`none`) (MD-142).
- **New node 1.2.12 `app.design-system.media-kit`:**
  - Name «Media kit», scope `app`, role `[R]`, owner `media`, status `decided`, block `U-MD1b`, shown `built (part)`, part `ap:media`.
  - data `["D.app.media"]`; unity «`AppMediaDocument` (app/media.json), `MediaKitRule`, `MediaKitRows`».
  - help: «The media kit, once for the app: how media open, show and play in every place that uses them. A wall changes only what it needs (3.1.8).»
  - Rows:
    - `who-uses` (ro, `[EditorRow]`): card 3.3.4/4.3 · On tap 2.7 · Guide 7.x · the wall 3.1.8 · a zone 3.2 and a route 6.1 (planned), each a link.
    - `presentations` (ro): On the sheet · Over the camera · In the world · Small, with their hosts.
    - `general-rules` (ro): depth 4, one playback at a time, the MD-109 limits as warnings.
    - `gallery-subrow`: `field: "app.media:gallery.subrow"`, cell `none`, options «» Inherit · `off` Off · `on` On (MD-129).
    - `gallery-single-opens`: `app.media:gallery.single_opens`, the same options (MD-131).
    - `gallery-kinds-order`: `app.media:gallery.kinds_order`, `source` = the 7 kinds by name (MD-128).
    - `gallery-columns`: `app.media:gallery.columns`, `range` 1-6, empty = 2 (MD-338).
    - `item-leaving`: `app.media:item.leaving`, options Mini (`mini`) · Floating video (`floating`) (MD-274).
    - `item-3d-stage`: `app.media:item.stage_3d`, See-through · Solid (MD-252).
    - `animate-plays-first`: `app.media:animate.plays_first` (MD-140).
  - The Gallery look rows (periods, filter bar, breaks, collapse) come with U-MD4; Gestures with U-MD2; Item bar stays in 1.2.8 (MD-304).
  - `lab`: `{"node": "1.2.12"}` only if the Lab has the node; else no `lab` key and a `note` «Lab: md4_media_kit/12_editor_1212 (mockup)».
- **New node 3.1.8 `places.the-wall.the-wall-s-media`:**
  - Name «The wall's media», scope `wall`, role `[I]`, owner `media`, status `decided`, block `U-MD1b`, shown `built (part)`, part `wall:media`.
  - data `["D.mediaKit"]`; unity «`MediaKitDocument` (media-kit.json), `WallMediaSource`, `MediaKitRows`».
  - help: «The whole wall's media, in the author's order, and what this wall changes of the media kit (empty = the App tab's).»
  - Rows:
    - `the-wall-s-set`: `[EditorRow]`, a record picker list by name, writes `media-kit:set.items`.
    - `this-wall-changes`: a group with the same rows as 1.2.12, each `[EditorRow]` through the inherit helper, ids `…the-wall-s-media.changes-<row>`.
- **`moved` entries** (developer OK, MD-31: «juntar 4.6 + 5.2 no 1.2.12»):
  - `{what: "Picture viewer · video player", from: "4.6", to: "1.2.12", fromId: "card.card-controls.picture-viewer-video-player", proposal: "MD-31"}`.
  - The same for 5.2 `library.media-looks.the-presentation`, `.picture-viewer`, `.the-video-player-s-options`.
  - The rows themselves stay where they are until U-MD6/U-MD7 bring their drawers (the `moved` entry is the record). Do not delete them now.
- Rerun `render_index.py`; `counts` and `lab_src/EDITOR_INDEX.md` regenerate. Paste the diff stat in the report.

## Visual walk (Editor only; dark skin; default width and 620 pt; `visual-check`)
1. 1.2.12: are the foldouts collapsed to their names (Who uses, Presentations, General rules, Gallery, Item page, Animate), with names, never ids? [yes/no]
2. Setting Gallery › Columns = 3 writes `app/media.json` with only `gallery.columns` (diff shown). A Live Play Mode push reaches `MediaService.Settings` (log line). [yes/no]
3. 3.1.8 «This wall changes»: is every empty field greyed «inherits · the App tab» (or «· the framework»), and does a set one show «Own · Reset»? [yes/no]
4. 5.1: does a LivingRoom picture with regions open the same `RegionDrawer` as 3.3.6, with caption and credit per language × depth and Depicts showing stop names / years, never ids? [yes/no]
5. 3.3.4 `painting`: does the implicit set list every flagged file of its card in the card's shown order, greyed «from the card», each › to 5.1? [count = the test's expected list]
6. Do the MD-109 limits read as warnings, never blocking? [yes/no]
7. 5.1 an animation (a test record in Temp): «Effect preset» lists this wall's Wall Life looks by name, and «New look…» is disabled with its help. [yes/no]
8. Are 620 pt widths readable: no clipped labels, the (i) column aligned, no horizontal scroll? [yes/no]

An ugly print blocks the commit (memory «Visual walk before tests»).

## Tests (feature tier)
- **EditMode, new** (`Media/Tests/EditMode`, `[Category("Media")]`):
  - `PlaybackRuleTests`, `CarouselRuleTests`, `MediaDepthRuleTests` (incl. `world` refused, MD-226), `MediaHighlightsRuleTests`, `MediaKindsRuleTests`, `MediaWhenRuleTests`, `MediaKitRuleTests`.
  - `CardMediaFilesRuleTests` (in `Card/Tests/EditMode`: the flags, the per-language fallback, `default:` skipped, the shown order).
  - `PlaceMediaSourceTests`, `MediaServiceTests` (Open/Go/Back/Close, origin returned, depth refused at 5, one playback, events in order, `UseRecords` swaps the list CardHost returns).
  - `MediaRecordsMoveTests` (dry run, nothing written).
  - `MediaKitRowsTests` (bound rows write the app file; inherit shows the App value and «Own · Reset»; one real test per button, `EditorDecision.Responder` for «Make this order the place's own» when it drops items).
  - `MediaRecordRowsTests` (a foldout per record named, never by id; the first edit of an implicit record gives it an id; nothing is written untouched).
  - `TimeTagPickerTests` (stop/year/moment → `TimeTag`; names shown).
- **Moved:** `RegionLookupRuleTests` (Media/Tests), the CardSoundRule cases (→ `PlaybackRuleTests`).
- **Guards / neighbours:** `AssemblyLevelTests`, `DomainShapeTests`, `DomainCategoryGuardTests`, `RulePurityTests`, `CompositionRootGuardTests`, `EditorRowBindingTests`, `StaticStateGuardTests`, `StaticStateResetTests`, `WordCellsGuardTests`, `WallDocumentFamilyTests`, `MediaRegionsDataTests`, `RegionDrawerTests`, `CardVideoRulesTests`, `BlockMediaRuleTests`, `MediaRecordDataTests`, `MediaKitDataTests`, `PlaceMediaSetDataTests`, `MediaSourceTests`, `AudioMediaTests`, `VideoMediaTests`, `ShowTargetRegistryTests`.
- **PlayMode:**
  - `MediaServiceSceneTests` (LivingRoom: `CardHost.Of(s).MediaRecords` is the same list as `MediaService.Of(s).Records`; a Live push reaches both; the card's audio + video still pause each other).
  - Neighbours: `CueFrameSceneTests`, `ShowPathSceneTests` (they read records through CardHost).
- **Planted break, seen red once:** step 5 (raw block order) → `PlaceMediaSourceTests` red; restore.
- **Filters:**
  - Check each fixture's namespace on disk first; a different one → the report says so.
  - EditMode: `test_names` = every class above as `TileStories.Editor.Tests.<Class>`.
  - PlayMode: `["TileStories.Tests.MediaServiceSceneTests","TileStories.Tests.CueFrameSceneTests","TileStories.Tests.ShowPathSceneTests"]`.
  - No CORE or FULL (the Architect's order only).
- **Run rules:**
  - Heavy lock `%TEMP%/ts_heavy.lock`, ≥ 1.5 GB free.
  - Restart Unity first if it has been up > 12 h.
  - Wait on the Editor log's `[TestRun] ended`, never on `get_test_job` polling.
  - Copy `TestResults.xml` after each run.

## See first (open before the plan; contact sheets to save context)
- **Doc final** (`md2_media.html` #doc-final):
  - c «Mapa de esqueletos» (rows «O conjunto MediaSet», «O serviço»);
  - d «Editor» (the 1.2.12 table «Linhas da Média»);
  - e «Código»; f «Dados»; g «Conflitos e lacunas».
- **Rounds:**
  - R3 `m6_a_stack` (the stack, ‹ one level);
  - R5 `m8_g_flow`, `m8_a_all` / `m8_a_3d` (single_opens);
  - R6 `m9_g_flow`, `m9_matrix`, `m9_b_best` (Best of order);
  - R9 `m12_fl_*` (origins → `MediaOrigin`);
  - R10 `m13_flow`; R11 `m14_flow` (button → result);
  - R12 `m15_flow`.
- **Prints:** `md4_media_kit/12_editor_1212` (the 1.2.12 node), `00_matrix`; doc final `m10_b_rec`, `m13_ot_rec` (carousel marks, «n of 12»).
- **Code:** every file in «What exists», plus `WorldRows.cs` (whole: the inherit helper), `PlaceTimeRows.cs`, `RegionDrawer.cs`, `WorldDocumentMove.cs`, `LivePlayModeWorldApplier.cs`, `BlockStackBuilder.Build`.

## Out of scope
- Every visitor view (U-MD3+).
- Folding `CardSoundCoordinator` into `MediaService` and the players' adapters (U-MD7).
- Running `MediaRecordsMove` (U-MD6/U-MD7).
- The model/panorama/animation editors (U-MD7/U-MD8/U-MD9; read-only here).
- «New look…» live (U-MD9).
- Eras (MD-349, the Time/Words port).
- The Library's rights rows (services).
- `WorldMediaRule` (U-MD13).
- `MediaShowTargets` / `p:` (U-MD12).
- Route/zone sources (planned).
- `GridDensityRule` (U-MD4).
- The gallery look rows (U-MD4).
- Any change to `DOMAINS.md`'s cap.
- An `IMediaPort` caller: the first is U-MD3 (On tap / World page); here only its test.

## Stop condition
Stop and report when any of these happens:
- Stage F's tests are green in the copied XML, the walk answers are all yes, and LivingRoom `Data/` is clean.
- After commit point E, if the Architect split the round.
- A move breaks a caller outside the listed files: revert the step and report.
- A guard goes red and needs a change outside this brief's files: report it; do not widen.
- The 4.3 block drawers cannot take a record's About without changing Card's drawer API: About stays read-only, `[!]`, and you go on.

## Report
`round-close`, plus:
- the ID checklist;
- the moved-files list with the grep proofs (0 `CardSoundRule`, the `RegionLookupRule` callers);
- `PlaybackRule`'s and `MediaService`'s public API as built (one line each);
- the implicit set of `painting` (the list);
- the index diff stat + the render output;
- the 8 walk answers with print paths;
- the XML paths (E and F);
- tokens per stage;
- learning notes.

Questions go in the report, each with your recommendation; then go on.
