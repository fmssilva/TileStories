# U-MD6a · A página do item, the engine: its state, which buttons each kind has, single_opens, links, back and the path, «not there yet», the point tap, the guide's voice in one playback · M · engine (no skin)
Brief for one worker round (**Opus**: it reshapes `MediaService`'s stack around links and a session trail, adds a voice player to the one playback, and moves a Card rule into Media; the rest is pure rules).

Read it whole first. Then read:
- `U-MD6.md` (the packet, with «Update 12 Dec» and «Update 12 Dec (5)»: binding where they differ);
- `_ledger.md`;
- `proj_guides/domains/media/arquivo/decisions.md`: the lines below, the line «Dev 12 dez (noite)» (top of the file) and MD-520..530 (this round's);
- `U-MD16a_go.md` («Nearest», `MediaShowTargets`) and `U-MD8a_go.md` (`ModelTourRule.HasTour`, read here).

Worker rules: `__AI_worker.md`. Skills, at STEP 1: `editor-rows` (two kit rows), `visual-check` (Editor rows only), `unity-playmode-fixture` (the rows' real-click tests), `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Media --focus Runtime/Rules Runtime/Service Runtime/Data Editor`;
- `python tools/ctx.py Card --focus Runtime/Rules/Blocks Runtime/Sheet/Screen`;
- `python tools/ctx.py Services --focus Runtime/Ui/Show Runtime/Study Runtime/Ui/Components/Surfaces`.

Never a bare `ctx.py Media`; never raise a cap.

**Runs after U-MD8a** (reads `ModelTourRule.HasTour`; both edit `EditorIndex.json`).

## Goal
Everything the one item page decides, as pure rules and `MediaService` state, before MD20 and the looks:
- **Its state:** the selected point, the panel's stop, See through, Full's commands; kept per page, so a return brings the page back as it was (MD-516).
- **Its buttons:** for each kind, which kind commands exist (top row) and the four fixed common slots (Animate · Compose · On the wall · Full), with an empty slot where one is missing (MD-475/476). **Ids only:** no words, icons, sizes, rows or line breaks (MD18 shapes are the skin's).
- **single_opens:** one item opens at once when the kit says so (MD-131).
- **Links and back:** a link replaces the page (the stack stays ≤ 4); a session trail remembers it, 20 lines with the start pinned, a return erases the loop (MD-516/517); ‹ = one step; ✕ = back to the origin and the trail empties. The crumb's data: root, how many skipped, the previous page; the current page never in it (MD-514 as changed: option D). The path list's data, newest first, «You're here» flagged (its look is MD20's).
- **«Not there yet»:** a link whose target is missing opens the item level in a Missing state with the nearest existing parent (MD-488 engine).
- **Tap a point:** selected, the panel goes to its entry, a second tap closes (MD-484/485).
- **The guide's voice in the one playback:** when the voice starts, media pause; when it ends, what it paused resumes (MD-506 engine). The Guide registers its player in U-MD15.
- **Pure rules from the packet:** See through, Full's timer, the frame's shape, the invitations.
- **One move:** `ZoomPanRule` from Card to Media (same API).

**Not here:** the page and its panel, the Panel bar, chevrons, the Coming soon element, the crumb's look, the path list's look (MD20), the Mini's place (MD-491/501: the Guide's, U-MD15), the frame and pinch merges and the before/after move (U-MD6b, behind prints).

**Done =**
- **Rules:** `KindCommandsRule`, `CommonSlotsRule`, `MediaTrailRule`, `PointTapRule`, `SeeThroughRule`, `FullViewRule`, `ItemFrameRule`, `InviteBlocksRule` with fixtures; `PlaybackRule` voice cases; `RulePurityTests` green.
- **Service:** `MediaService.Follow`, `Back` / `Close` on the trail, single_opens in `Open`, `Missing` state, per-level `MediaItemState`; `MediaServiceTests` green with every existing case **unchanged**.
- **Move:** `ZoomPanRule` in Media; every Card zoom test passes unchanged.
- **Kit:** `item.point_label` (default «entry») and `item.full_controls_s` resolve through `MediaKitRule`; two rows on 1.2.12 and 3.1.8, dark-skin prints at default width and 620 pt.
- **Checks:** LivingRoom `Data/` is clean after an Editor load and save; the planted break was seen red once.

## Decisions (verbatim; tick each in the plan: applied / later block / [!])
- Dev 12 dez (noite): tudo o que não comento fica aprovado. MD18 (MD-475..492) aceite; MD19 (MD-499..519) aceite, incluindo MD-501 e MD-506, salvo: MD-514 → opção D «<raiz familiar> › … › <página anterior>» a desvanecer à direita (a atual nunca no caminho); MD-515 → a lista desce da cabeça com o caminho como título, «Your path history · n pages», «You are here» destacado, depois «Previous pages», scroll, botão Cancel em baixo, tocar fora = cancelar (MD20). Pedidos: saídas do Mini (abrir o painel, fechar para só o botão) e merge do fluxo MD19 com o domínio do Guia (DC) (MD20).
- [ ] MD-42 · Foto: a moldura segue a forma da imagem (larga = largura toda, ao alto = mais alta); zoom cresce a ecrã inteiro com a faixa de miniaturas sempre por cima · Dev 09 dez · MD2 · → em parte substituída por MD-247 (a faixa = a barra de itens)
- [ ] MD-72 · Ecrã inteiro: comandos à vista 2 s (1-3 s em 1.2.12), depois só ⌃; o Botão avatar desvanece com eles; Reduzir movimento = corte · rec. · MD6
- [ ] MD-101 · Painel de descrição = blocos do cartão ordenados pelo autor (Lede · Texto · Pontos · Citação · Experimenta · Lugares · Crédito); ligação a página já aberta volta a ela; ligação a lugar fecha a pilha; migalha com no máximo 4 níveis · rec. · MD7 · → em parte substituída por MD-136 (sem migalha)
- [ ] MD-114 · Profundidade: máx. 4 níveis (Galeria › Item › Lay it on the wall › Compose); Animate não empilha (estado da página); Lay it on the wall nunca dentro de outro; Compose é o último (só Share sai); ✕ volta à origem (cartão, balão, parede) · estende MD-81/101 · rec. · MD8 · → em parte substituída por MD-226 (o mundo é um lugar da mesma página, não um nível)
- [ ] MD-118 · Blocos de convite no painel About, automáticos (o autor reordena ou esconde): «This picture comes alive · N» (lista aberta com ▶), «On its tiles» (Lay it on the wall, CTA), «Make it yours» (Compose); um só template Try it (MD-101) com 3 fontes · Editor 1.2.12 › Item page › Invitations (cada On) · código `InviteBlocksRule` (puro) · dados `about[] {kind:"invite", of}` · rec. · MD8
- [ ] MD-131 · Animations é só um filtro; cada tipo = a mesma grelha filtrada (3D, 360 e vídeos também); sai «um só item → abre-o logo» por omissão (o item único fica um mosaico grande; 1 toque abre) · Editor 1.2.12 › Gallery › A single item opens directly: Off (era On) · código `GalleryFilterRule` · rec. · MD9 (muda MD-108; comentários 3 e 7)
- [ ] MD-226 · Pares «página no ecrã ↔ página no mundo»: recomendado A «Uma página, dois lugares»: o mesmo modelo de página nos dois sítios, com a mesma cabeça (✕ · Screen ‖ Wall · ⌄), as mesmas linhas na mesma ordem (filtro, carrossel) e a mesma barra em baixo; só a média muda de sítio (moldura ↔ azulejos) e a folha desce. B = a doca própria da R10 (abas no topo da doca, fita, cápsula) e C = «a página sem a moldura» (as linhas todas na doca) = analisadas · Editor 1.2.8 Page templates › cada modelo › Places (Screen · World) · código `PageView` + `PagePlace {Screen, World}` (Services/Runtime/Ui/Screens) · rec. · MD14 (pedido principal dele)
- [ ] MD-229 · Página do item no mundo: a mesma cabeça (sem o ícone da parede, nos dois lugares: um só botão = o «On the wall» da linha comum, muda MD-58/76 nas páginas do item), o carrossel no topo no mesmo sítio, a peça nos azulejos, as duas linhas do ecrã na borda de baixo da peça como duas cápsulas (esquerda = a linha do tipo, direita = a linha comum, a mesma ordem), o mesmo painel de descrição em baixo (espreita 210 pt), o Botão Guia a flutuar como no ecrã · muda MD-208/209 (cápsula só do tipo) e o item da MD-214 · código `WorldItemPage` = `MediaPage` com `PagePlace.World` + `TsOrnament` ×2 (`OrnamentAnchorRule` com lado) · rec. · MD14 (comentário c) · → em parte substituída por MD-247, MD-251 (barra de itens; aba de botões)
- [ ] MD-230 · Comandos por tipo no mundo (a linha do ecrã copiada): foto [See through] | [Animate · N · Compose · On the wall ✓ · Full]; vídeo [−10 · ❚❚ · +10 · CC] | [On the wall ✓ · Full] + linha do tempo; áudio = vídeo com Words; então e agora [Slide‖Fade · See through] | [Compose · On the wall ✓ · Full] + a pega na peça; 3D [Parts · Tour] | [Animate · On the wall ✓ · Full] + arrastar/pinçar; 360 [Turn with the phone] | [On the wall ✓ · Step in] + pontos; animação [❚❚ · Style] | [Animate ✓ · Compose · On the wall ✓ · Full] + linha do tempo; fica de fora só o 1× do vídeo e do áudio (raro; está no Full) · código `WorldCommandsRule` (MD-209) passa a ler as duas linhas do `MediaPage` (uma só lista por tipo) · rec. · MD14 (comentário c) · → em parte substituída por MD-254 (Compose em todos; 360 sem)
- [ ] MD-233 · See through: A «a linha vira régua»: tocar = a cápsula vira [◐ ——●—— 60 % ✓] no mesmo sítio, começa a 50 %; ✓, tocar na peça ou 4 s parado = a cápsula volta com See through Selecionado; tocar outra vez = 100 %; sem painel novo; também na página no ecrã (a imagem sobre a câmara); B popover vertical e C interruptor 50/100 = analisadas · Editor 1.2.4 › Ornament › Slider state (ro) · código `TsOrnament` estado «slider» + `SeeThroughRule` (puro: toque, tempo → valor, estado) · dados visitante (sessão) `see_through[item]` · rec. · MD14 (comentário c)
- [ ] MD-243 · Tabela botão → resultado (R11·4) decidida; painéis novos só 3: a régua do See through (estado da cápsula), a página do plano do Guia (uma Sheet page com elementos que existem) e a pílula de contagem; fluxos que mudam: Full no mundo = o visualizador de ecrã inteiro (✕ volta ao mundo), On the wall ✓ no mundo = volta à página no ecrã, uma aba abre no último lugar usado · rec. · MD14
- [ ] MD-247 · Barra de itens (comentário 1): recomendado A «a barra de itens em baixo», no lugar e com a altura da barra do cartão (66 pt): Botão Guia 1.º · miniaturas (o atual com aro) · «n of 12»; tocar/deslizar = item seguinte; na página do item substitui a barra do cartão (‹ na cabeça volta à lista e a barra do cartão volta); a mesma no ecrã e no mundo; B carrossel no topo (R11), C só ‹ n of 12 ›, D fita debaixo da média = analisadas · Editor 1.2.4 Components › Item bar (novo, = moldura da Nav bar) · 1.2.8 Page templates › Item page › Item bar (Bottom (default) · Top · Arrows only) · código `TsItemBar` (Services/Runtime/Ui/Components/Nav) + `ItemBarRule` (puro: itens, atual, janela visível) · dados nada novo (a lista = o conjunto da página); visitante (sessão) `item_at` · rec. · MD15 (comentário 1; muda MD-229 carrossel no topo)
- [ ] MD-254 · Compose em todos (comentário 8): a linha comum de cada item normal tem Compose (foto, vídeo, áudio, então e agora, 3D, animação), não só o Animate; 360 fica sem (é uma sala, não uma imagem plana) · código a lista comum do `MediaPage` (MD-230) · rec. · MD15 (comentário 8; muda MD-230)
- [ ] MD-272 · Página do item: a cabeça diz tipo · data («Photo · 1662»); a barra de itens conta a lista aberta («3 of 12», com filtro «2 of 5»); o nome do filtro só no Field-botão da galeria (sai o subtítulo «All · 1700 · 3 of 12» do MD-136) · rec. · MD-FINAL (conflito MD-136 ↔ MD-247)
- [ ] MD-281 · Subtítulo da página do item = tipo · data; nas médias com tempo + a duração («Photo · 1662», «Video · today · 0:55», «Audio · 1580s · 3:11», «3D model · c. 1700», «360° · c. 1700», «Animation · 1662 · 0:20», «Then & now · c. 1750 · today»); o título diz o que se vê; os capítulos ficam na barra do tempo · afina MD-272 · rec. · LY-MD (12 dez)
- [ ] MD-286 · Ecrã inteiro com a barra de itens: a imagem de ponta a ponta (preenche, zoom/pan), os pontos ficam; aos 0 s o cabeçalho + UMA linha de comandos (Full Selecionado) + a barra de itens; depois de 2 s só ⌃ ao centro em baixo; o Botão Guia sai com eles · afina MD-72 com MD-247 · rec. · LY-MD (12 dez)
- [ ] MD-303 · Audio Guide e Antes/depois → registos num movimento único do Editor (`MediaRecordsMove`, como o `WorldDocumentMove`), corrido no bloco que muda a vista (U-MD6 então e agora, U-MD7 áudio), nunca antes; o U-MD1 dá só o esquema e o ensaio (o `WallDataMigrator` migra um ficheiro de cada vez e não cria registos) · rec. · U-MD packets (auditoria; afina MD-110 e o plano) · U-MD1
- [ ] MD-321 · Foto ao alto ou estreita: a moldura cresce até à altura do palco e o resto da largura enche-se com a própria imagem desfocada (nunca barras nem preto, MD-03) · rec. · U-MD packets (colheita R6·2, m9_k_tall) · U-MD6
- [ ] MD-389 · Mini com média (MD-287 + MD-347): o Mini construído (Lab card/mini-player.js, no lugar da barra) com o Botão Guia do DC; ✕ · capa + marca do tipo · título numa linha · «2 of 3 · 1:28» · ❚❚ (vidro, Selecionado) · Guia · ⌃; a linha do tempo com as marcas dos capítulos no rodapé do Mini · rec. · LY-MD (12 dez)
- [ ] MD-409 · `ShowTargetRegistry.Nearest(path, here)` → {o nó mais fundo que existe, o segmento que falta, o porquê}; links, Guia, tours e a mão usam-no; Guia e tour mostram o pai mais próximo sem nota (afina DC-244: antes nada no ecrã); o aviso no Editor fica · rec. · MD17
- [ ] MD-433 · `item.point_label` (MD-406 à espera) = só dados: o campo + `IsEmpty`; fora de `MediaKitRule.Fields`/`Resolve` e sem linha do Editor até à resposta · Architect (GO Q2) · U-MD16a
- [ ] MD-475 · Página do item, dois andares (versão R «painel base com linha», dev 12 dez): em cima a média e os comandos dela (barra de tempo, capítulos, transporte, See through, Parts, Tour); uma linha em degradê; em baixo a barra base com os comuns (Animate, Compose, On the wall, Full); afina MD-387 (B fica a base), substitui MD-253/254 «uma linha quando cabe» · rec. · MD18
- [ ] MD-476 · Barra base = 4 lugares fixos encostados à direita: On the wall e Full nunca mudam de sítio; o que falta deixa o lugar vazio (afina MD-98); premium: placa com --ts-glass-volume + sombra funda, discos raised, On the wall anel dourado + brilho; V1..V5 só registadas, sem opção no Editor · rec. · MD18
- [ ] MD-478 · Rótulos dos botões sempre visíveis (NN/g Icon usability); nunca escondidos ao fim de 15 s; opção «When they fit» só nos casos estreitos (5+ botões, coluna de tablet): ícone + palavra no toque longo, a ajuda da 1.ª vez dá-lhes nome (MD-242); Editor 1.2 Buttons › Labels: Always (default) · When they fit · rec. · MD18
- [ ] MD-484 · Tocar num ponto (substitui MD-406): nenhum rótulo por cima; o número fica Selected, cantos dourados na área (DC-173), o painel rola (300 ms, mola) até «In this picture · N» e abre a entrada como cartão elevado opaco (raised) com lupa (recorte), nome, texto e a pílula do link (MD-205); painel em baixo sobe a meio; 2.º toque fecha; tocar na entrada centra o ponto; igual no mundo (painel debaixo da peça) · rec. · MD18
- [ ] MD-485 · As listas «In this picture» / «On the model» = List row da tab App com número + lupa; `item.point_label` (MD-433) ganha o valor «entry» (default); controls · point · panel ficam opções do 1.2.12 Media kit · rec. · MD18
- [ ] MD-486 · Caminho (breadcrumb) na cabeça só quando se chegou por um link: substitui o subtítulo tipo · data (afina MD-281), uma linha, nunca duas; tocar num nível volta a esse nível; ao voltar, o subtítulo volta · rec. · MD18
- [ ] MD-488 · «Ainda não existe» (substitui MD-408 nota no sítio; MD-409 Nearest fica): abre a página do alvo; a média mostra V1 «O azulejo em falta» (grelha de azulejos com um lugar dourado tracejado e um azulejo a chegar, 1,2 s de 6 em 6 s, parado com Reduce motion); o painel: COMING SOON · «<nome> is still on its way» · o que há perto · CTA para o pai mais próximo + Back · «The link came from …»; V2 «O Azu procura» e V3 «Moldura à espera» registadas · rec. · MD18
- [ ] MD-489 · Novo elemento da tab App States › Empty, forma «Coming soon» (pílula dourada clara + ilustração do tema); serve a Média e qualquer alvo ainda por publicar · rec. · MD18
- [ ] MD-490 · «Ainda não existe» igual no ecrã e no mundo: no mundo o sítio da peça tracejado a dourado com a mesma grelha e o mesmo painel; o Guia continua sem nota (DC-244, MD-409) · rec. · MD18
- [ ] MD-491 · Mini: o Mini do cartão (MD-389) fica em baixo no lugar da barra quando nenhuma página/painel está aberto e a média continua (DC-141); o Mini do Guia (painel do Guia dobrado, DC-85/278) pousa no topo do painel ou dock aberto quando o Guia mostra algo, o conteúdo sobe 8 pt (DC-297); nunca os dois (DC-192) · regra · MD18
- [ ] MD-499 · O Guia na Média = as peças do DC como estão (U-DC4..22), uma regra de lugares para todas as páginas (ecrã e mundo): Botão Guia no 1.º lugar da barra de baixo (barra de itens na página do item, barra do cartão nas outras) · painel grande = Floating do DC a crescer do botão · Mini do Guia no lugar dessa barra; prioridade DC-199 sem mudança; nada do DC re-decidido · rec. · MD19
- [ ] MD-500 · Painel grande (conversa) em qualquer página da Média: por cima do que está aberto (doca, painel do item, About, Animate), confirma MD-258 A e estende-o às páginas no ecrã; o topo nunca acima de 40 % da altura (a peça/placa à vista, MD-260 #1); ⌄ ou tocar fora = volta ao botão; o lugar do botão mostra ✦ (DC-192, LY2-01) · rec. · MD19
- [ ] MD-501 · Mini do Guia = A «no lugar da barra de baixo», como no ecrã AR (1.3.4 Mini position «Replaces the bar», `ActionBarRule.MiniReplacesBar`) e no cartão (DC-141): a barra de itens/do cartão sai, o que está aberto assenta no Mini (encolhe ~40 pt), nunca tapa a peça nem os comandos; substitui a 2.ª metade de MD-491 e «borda de cima da doca» de MD-258/MD-260 #2; B (borda de cima), C (em baixo por cima do painel), D (painel desce ao degrau baixo) = analisadas · ⚠ toca o Mini do Guia (DC/Guia): precisa do OK dele · rec. · MD19
- [ ] MD-503 · Visita guiada pára num item (MD-259): abre a página do item no sítio da tabela de entrada (MD-326); Mini «Visit · stop n of m» no lugar da barra; painel no degrau do meio com a frase acesa; cantos na peça; ✕ no Mini = «Stop the visit?» (WP-24) · rec. · MD19
- [ ] MD-506 · Som: a voz do Guia entra no `PlaybackRule` como mais um leitor: quando o Azu fala, o vídeo/áudio/Read along pausa (pílula «Paused · Azu is talking») e retoma sozinho no fim se foi ele que pausou; escrever a pergunta não pausa; Animate (mudo) continua · ⚠ Guia + Média: precisa do OK dele · rec. · MD19
- [ ] MD-509 · «Ainda não existe» (MD-488): o Botão Guia fica, sem nota (DC-244, MD-409); se perguntas, responde com o que há mais perto · rec. · MD19
- [ ] MD-511 · Editor: nada novo; a Média lê 1.3.4 Mini position e 4.3 The guide on a card; 1.2.12 Media kit › General rules (read only) ganha «the path» e «a page that comes back»; teto 40 % = `guide.json › panel.world_max` (U-MD15) também no ecrã · rec. · MD19
- [ ] MD-513 · U-MD15 adapta (lista): teto 40 % ecrã e mundo · Mini no lugar da barra de itens/do cartão · `MascotPresence` com lugar no mundo ao lado da peça (U-DC21) · Botão Guia na barra de itens (M 52) · mostrar na parede e no painel · paragens de média no tour · voz do Guia no `PlaybackRule` · oferta e ajuda nunca juntas · rec. · MD19
- [ ] MD-514 · Caminho = A «‹ From <página anterior>» + contador «n ▾» numa linha, o nome corta no fim; a página atual nunca no caminho (o título já a diz); substitui a forma de MD-486 (continua só quando se chegou por um link) e MD-487 (o modo «Left» do `PageCrumbFitRule` não se faz); B «… › This», C trilho cortado à esquerda, D «Media › … › atual» com degradê à direita, E «Media › ⋯ › anterior» (Carbon) = analisadas · rec. · MD19
- [ ] MD-515 · Tocar no caminho abre «Your path · n» por baixo da cabeça (precedente: menu de histórico do Back no iOS): List row com miniatura, nome em 2 linhas, tipo · de onde; mais recente em cima, «You're here» marcada; tocar numa linha volta lá; ‹ da cabeça = 1 passo; ✕ = volta ao início · rec. · MD19
- [ ] MD-516 · Página que já está no histórico e volta = c) regressar a ela: o ciclo apaga-se, a página volta como estava (ponto, scroll, tempo); nunca 2.ª cópia (a), nunca deixar a lista como estava (b) (Android `popUpTo` em fluxos circulares) · rec. · MD19
- [ ] MD-517 · O que entra: uma linha por página (galeria, página do item, páginas da doca, cartão de outro POI); capítulo, ponto, aba e scroll = estado da linha; 20 linhas, o início fixo (a 21.ª tira a mais antiga depois do início); esvazia com ✕ ou ao sair do lugar; não se guarda entre visitas; as camadas continuam no máx. 4 (MD-101): o link substitui a página e a lista lembra-a (afina MD-114/136) · código `MediaPathRule` novo (puro) no `MediaService` · rec. · MD19
- [ ] MD-518 · Nomes longos: no caminho cortam no fim com «…» (uma linha, nunca duas); na lista inteiros em 2 linhas; sem campo novo «nome curto» · rec. · MD19
- [ ] MD-520..530 (this round, in `media.md`): copy them here from the file when you start; they are the lead's answers in «How the lines land».
- [ ] Dev 12 Dec (binding): «completeness over speed · see what exists, no duplicates; merge duplicates · same skeletons screen ↔ world and across domains · everything from App tab tokens and elements · data fields are a framework · dates from WallTime · dark-skin Editor prints · what I do not comment on is approved».
- [ ] Architect 12 Dec: MD18 and MD19 approved (0ae76cf); MD-515's list look comes from MD20 (running): engine only here.

### How the lines land here (the plan repeats this with [x] per ID)
- **Applied (engine):**
  - MD-475 / 476 / 230 / 254 → `KindCommandsRule` + `CommonSlotsRule` (MD-524): which, never where;
  - MD-131 → single_opens in `MediaService.Open` (MD-525);
  - MD-101 (live part) / 114 / 226 / 514 (D) / 515 (data) / 516 / 517 / 518 (data: full names kept) → `MediaTrailRule` + `MediaService.Follow` / `Back` / `Close` (MD-521..523);
  - MD-409 / 488 / 490 / 509 (engine) → the Missing state (MD-523);
  - MD-484 / 485 / 433 (hold ends) → `PointTapRule` + `item.point_label` (MD-526);
  - MD-506 / 513 (Media part) → `PlaybackRule` voice (MD-527);
  - MD-72 / 286 / 233 / 42 / 321 / 118 → `FullViewRule`, `SeeThroughRule`, `ItemFrameRule`, `InviteBlocksRule` (MD-529);
  - MD-311 (one rule, its lowest owner) → `ZoomPanRule` to Media (MD-530).
- **Later (U-MD6b skin, after LY-MD + MD20):** MD-475..483 looks (two floors, line, slot look, scrub clearance, labels, glyph, Panel bar, chevrons), MD-484's raised entry card and its 300 ms scroll, MD-486/514/515 looks, MD-488/489/490 Coming soon element and V1 animation, MD-247/272/281 head and item bar words, MD-303 before/after move run, the frame (`MediaFrame` → `TsMediaFrame`) and pinch (`ZoomPanSurface` → `PinchRule`) merges, MD-33 tablet 60 %, PlayMode scene tests.
- **Guide (U-MD15, MD-513):** MD-491 / 499..505 / 507 / 508 / 510 (button place, big panel, Mini in the bar's place, show, tour stops, offer, first-time help, Full, one Mini); the Guide's voice player registers with `MediaService` there.
- **Elsewhere:** MD-478 labels mode (App tab 1.2 Buttons, design), MD-492 clock button (Time domain), MD-511 rows («the path», «a page that comes back») = General rules (read only) text, written with U-MD6b.
- **[!] resolved (lead):**
  - `MediaPathRule` already exists (`Services/Runtime/Media/MediaPathRule.cs`: asset files and `MediaKind`). The trail is `MediaTrailRule`: one name per meaning (MD-521).
  - MD-517 «a link replaces the page» vs `MediaDepthRule` (max 4): `Follow` replaces the top level, so the stack never grows by a link; the trail holds the history (MD-523).

## What exists (read before planning; «existe: <owner>» / «nada encontrado: <searches>»)
| Step | Finding |
|---|---|
| Stack | existe: `Media/Runtime/Service/MediaService.cs`: `_stack` of `Level(kind, set, item)`, `Open(set, item, origin)` (:129; refused past `MediaDepthRule`; from a gallery the item keeps `State.List`), `Filter(…)` (U-MD4a; MD-465: the filter lives while the stack is open), `Go(step | item)`, `Back()` (one level; the last closes), `Close()` → `MediaOrigin`, events `Opened`, `Changed`, `Closed`, `PlaybackChanged`, `Levels`, `IsOpen`, `State` (`MediaState {List, Item, Columns, Filter, ColumnsPinned}`). `MediaOrigin {Path, Element, Point}` (`MediaSet.cs:33`). `MediaDepthRule` (`Max 4`; kinds gallery · item · compose · animate (never stacks) · world (refused)). |
| Kit | existe: `MediaItemSettings {leaving, stage_3d, invitations, point_label}` (`MediaKitData.cs`; `point_label` data only, out of `MediaKitRule.Fields`, MD-433); `MediaKitDefaults` (Leaving, Stage3d, Invitations On); `MediaKitRule.Resolve` / `Fields` / `Where`; `MediaKitRows` (`Choice`, `Inherit.Number`; rows `item-leaving`, `item-3d-stage`; index :3830-3880 and :10118-10160). **`full_controls_s`: nada encontrado.** `gallery.single_opens` resolves (default Off) and has its row; **no reader** (`grep -rn "single_opens" Framework/Media/Runtime --include=*.cs`: data and resolver only). |
| Kinds and counts | existe: `MediaKindsRule.KindOf` (then_now = a picture with `now`), `MediaRecord.world.verb` (`MediaWorld`), `transcript`, `chapters`, `model.parts`, `MediaAnimation.base.m` (what an animation plays over). `ModelTourRule.HasTour` (U-MD8a). |
| Points | existe: `MediaPointRule.All(record)` (regions, then 360, then 3D points), `Find`; `MediaOrigin.Point` (MD-407 state); `ShowTargetRegistry.Nearest(path, here)` → `ShowNearest {Found, Missing, Why}`; `ShowTarget.Absolute`. |
| Panel stops | existe: `Services/Runtime/Ui/Components/Surfaces/SheetStopRule.cs` (stops, `SnapFree`): the panel's stop names come from it, never a copy. |
| Playback | existe: `Media/Runtime/Rules/PlaybackRule.cs` (`Player {Was, Now, IsVideo}`, `Pause(players)`, `Winner`, the two-player `Decide`); `IMediaPlayer {Playing, IsVideo, Changed, Pause()}` (`Media/Runtime/Service/IMediaPlayer.cs`; implementers: only `MediaServiceTests.FakePlayer`); `MediaService.Play / Release / Playing`. Guide voice: `Guide/Runtime/Tour/TourRunner.cs` (`Playing`, `TourPhase.Speaking`): Guide is level 9, above Media; it registers through `MediaService` in U-MD15. **A voice player kind: nada encontrado.** |
| Events | existe: `AppMetrics.Log(feature, ev, what, ms, n, text)` (`Services/Runtime/Study/AppMetrics.cs:13`; precedent `PoiCardHost.cs:360`); features `link` {open, missing} declared (U-MD16a, MD-428). **No emitter yet.** |
| Zoom | existe: `Card/Runtime/Rules/Blocks/ZoomPanRule.cs` (contain, scale 1..Max, zoom about a point, pan clamp); users: `ZoomPanSurface`, `CardShowMark`, `HotspotImageBlockView`; tests `Card/Tests/EditMode/MediaRulesTests.cs`, PlayMode `CardGalleryTests.Media`, `PoiCardTapZoomTests`. |
| Crumb | existe: `Card/Runtime/Rules/Navigation/PageCrumbFitRule.cs` (cuts the middle; its «Left» mode is not made, MD-514), `Card/Runtime/Elements/PageTopBar.cs` (the crumb's place in the head: skin). |
| App tab / DC pieces (named for U-MD6b, not touched) | existe: `TsTopBar`, `TsSheet` + `SheetStopRule`, `TsListRow`, `TsNotice`, `TsMini`, `TsIconButton` + `ButtonStateRule`, `TsShowFrame`, `TsAvatarButton`, `GuidePanelView`, `ActionBarRule.MiniReplacesBar` (`AppShell/Runtime/Rules/Router/RouterRule.cs:166`), `GuideShowDirector`. **nada encontrado:** `TsChevron`, `TsPanelBar`, States › Empty «Coming soon», `TsItemBar`, `TsOrnament`, `CommandRowsRule`, `ItemBarRule` (MD18 §11 agrees). |
| New names | nada encontrado: `class (KindCommandsRule|CommonSlotsRule|MediaTrailRule|PointTapRule|SeeThroughRule|FullViewRule|ItemFrameRule|InviteBlocksRule|MediaItemState)` under `Framework/**`. |

## Files
**Change:**
- `Media/Runtime/Service/MediaService.cs`:
  - each `Level` gains `MediaItemState Item` (below) and `bool ByLink`;
  - `Open(set, item, origin)`: unchanged, except **single_opens** (MD-525): opening a gallery (`item ""`) whose list (after the filter) has one record and `Settings.gallery.single_opens == on` opens that item instead (no gallery level; ‹ returns to the origin). With the stack empty the trail starts (its pinned start = this page);
  - `Follow(string path, string here)` (MD-523): absolute path (`ShowTarget.Absolute`); a place path `poi:<id>` alone → `Close()` (MD-101: the card takes over) and returns the origin; else `Nearest`: whole → replace the top level with the target (the record's set and item; a `d:`/`p:` point sets the new level's `Item.Point`) and `Trail.Visit`; missing → the top level becomes an item level in `Missing` (`MediaMissing {Target, Nearest, From}`) and the trail visits it; logs `AppMetrics.Log("link", "open" | "missing", from + " → " + to)` (MD-428);
  - `Back()`: with ≥ 2 trail lines, one trail step (the previous line's level and state come back); else today's `Back`;
  - `Close()`: also `Trail.Clear()`; `ClearTrail()` for «leaving the place» (called by the card host when the place changes: the call site is U-MD6b/U-MD12; the method and its test are here);
  - `MediaTrailRule.Trail Trail { get; }` (session only, never saved);
  - **Voice** (MD-527): `Play(player)` reads `player.IsVoice`; `PlaybackRule.Pause` decides; players paused by a voice are remembered; when the voice stops, `PlaybackRule.ResumeAfterVoice` lists them and the service calls `Resume()` on each.
- `Media/Runtime/Service/IMediaPlayer.cs`: `+ bool IsVoice => false;` and `+ void Resume();` (default interface members if the Unity C# version allows; else add to the one fake and document).
- `Media/Runtime/Service/MediaState.cs`: `+ MediaItemState`, `+ MediaMissing`; `MediaState.Missing` (null = none).
- `Media/Runtime/Rules/PlaybackRule.cs`: `Player` gains `IsVoice`; a voice that starts wins over any media (muted loops and Animate never count, as today); `ResumeAfterVoice(before, now, pausedByVoice)` → indexes to resume (only those the voice paused, MD-506); writing a question is not a voice (nothing to code: the Guide does not register typing).
- `Media/Runtime/Data/MediaKitData.cs`: `MediaItemSettings.full_controls_s = -1` (1-3 s, MD-72); `MediaKitDefaults.PointLabel = "entry"`, `PointLabels = {entry, controls, point, panel}`, `FullControlsS = 2`; the `point_label` comment loses «pending».
- `Media/Runtime/Rules/MediaKitRule.cs`: `Fields` + `item.point_label`, `item.full_controls_s` (resolve, `Where`, `IsSet`).
- `Media/Editor/MediaKitRows.cs`: rows `item-point-label` (`Choice`: Entry in the panel (default) · Above the controls · At the point · Panel only) and `item-full-controls` (`Inherit.Number`, 1-3 s, step 0.5), App and This wall.
- `PoiEditor/EditorIndex.json` (owner media, mark «MD-485 / MD-72, U-MD6a»): `app.design-system.media-kit.item-point-label`, `.item-full-controls` and the two `places.the-wall.the-wall-s-media.changes-item-*`; help app-agnostic: «What a tap on a point shows: its entry in the panel (the panel goes to it), …» / «In full screen the commands show for this long, then only ⌃ stays. Empty: 2 s.»; then `render_index.py`.
- **Move:** `Card/Runtime/Rules/Blocks/ZoomPanRule.cs` → `Media/Runtime/Rules/ZoomPanRule.cs` (namespace `TileStories.Media`, same API, `.meta` GUID kept by `git mv`); Card users add the `using`; its tests move with it to `Media/Tests/EditMode/ZoomPanRuleTests.cs` (cases unchanged) and leave `MediaRulesTests` (MD-530).

**Create (pure, `Media/Runtime/Rules/`):**
- `KindCommandsRule.cs` (MD-524): `Of(record, hasTour)` → ordered ids: picture [`see_through`]; then_now [`slide_fade`, `see_through`]; video [`back_10`, `play`, `forward_10`, `captions` (with a transcript)]; audio [`back_10`, `play`, `forward_10`, `words` (with a transcript)]; model [`parts` (with parts), `tour` (`hasTour`)]; panorama [`turn_with_phone`]; animation [`play`, `style` (with styles)].
- `CommonSlotsRule.cs` (MD-524): `Of(record, animationsOver)` → 4 slots in fixed order, each an id or "" (an empty place, MD-476): `animate` (kind animation, or picture/model with `animationsOver > 0`; `Count` = N for «Animate · N»), `compose` (all but panorama, MD-254), `on_the_wall` (`world.verb` set), `full` (`step_in` for a panorama). `AnimationsOver(records, record)` = animations whose `base.m` is the record's id.
- `MediaTrailRule.cs` (MD-522): `Trail` (session object) + pure ops: `Line {Path, Kind (gallery · item · dock_page · card), State (string → string: chapter, point, tab, scroll), ByLink}`; `Start(line)` (pinned); `Visit(line)`: a line with the same path → the lines after it go and its own `State` comes back (MD-516 c), else append; `Max = 20`: the 21st drops the oldest after the start; `Step()` (‹: back one line); `Clear()`; `Crumb()` → null unless the current line came by a link, else (`Root` = the start, `Skipped` = lines between the root and the previous, `Previous`) (MD-514 D: «<root> › … › <previous>»; the current never in it); `List()` → newest first, the current flagged `Here` (MD-515 data). Names are never stored: the skin reads them by path (MD-518).
- `PointTapRule.cs` (MD-526): `Tap(selected, point, panelStop, label)` → (selected, panelStop, entry): label `entry`: the same point again → none + the stop as before the first tap (a second tap closes); another → that point, a panel at its lowest stop rises to the middle (`SheetStopRule`'s stop names), entry = its index in `MediaPointRule.All`; `EntryTap(point)` → centre on it; labels `controls`, `point`, `panel` return the selection with no panel move (their looks are U-MD6b).
- `SeeThroughRule.cs` (MD-233): `(mode Button | Slider, value, event Tap | Check | PieceTap | Idle(s) | Drag(v))` → (mode, value, selected): Button + Tap → Slider at 0.5 (first time) or 1.0 (when selected, «again = 100 %»); Slider + Check / PieceTap / Idle ≥ 4 s → Button, selected; Drag clamps 0-1.
- `FullViewRule.cs` (MD-72/286): `(sinceShownS, touched, reduceMotion, controlsS)` → Shown | Hidden (only ⌃); touched → Shown and the timer restarts; reduce motion = a cut (no fade time).
- `ItemFrameRule.cs` (MD-42/321): `(pictureAspect, stageW, stageH)` → (frame rect, fill: none | sides | top_bottom): wide fills the width; tall grows to the stage height with its own blurred picture at the sides; never black (MD-03).
- `InviteBlocksRule.cs` (MD-118): `(record, animationsOver, composeExists, invitationsOn, hidden ids)` → `comes_alive` (N > 0, with N), `on_its_tiles` (`world.verb` set), `make_it_yours` (`composeExists`); invitations off = none.
- `Media/Runtime/Service/MediaState.cs`: `MediaItemState {Point = "", PanelStop = "", SeeThrough (mode, value, selected), FullShownAt = -1}`; `MediaMissing {Target, ShowNearest Nearest, From}`.
- **Tests** (`Media/Tests/EditMode/`): `KindCommandsRuleTests`, `CommonSlotsRuleTests`, `MediaTrailRuleTests`, `PointTapRuleTests`, `SeeThroughRuleTests`, `FullViewRuleTests`, `ItemFrameRuleTests`, `InviteBlocksRuleTests`, `ZoomPanRuleTests` (moved cases); `PlaybackRuleTests` (+ voice); `MediaServiceTests` (+ Follow, trail back, Close clears, single_opens, Missing, voice resume); `MediaKitRuleTests` (+ two fields); `MediaKitRowsTests` (+ two rows, real click).

## Data examples
- **Slots:** picture `m_painting_1` with 2 animations over it, `world.verb "fit"` → [`animate` (2), `compose`, `on_the_wall`, `full`]; video `m_tiles_video`, no world → [`""`, `compose`, `""`, `full`] (the empty places stay, MD-476); panorama → [`""`, `""`, `on_the_wall` if set, `step_in`]; animation → [`animate`, `compose`, `on_the_wall`?, `full`].
- **Kind commands:** model with parts and no tour stops but 2 points → [`parts`, `tour`]; audio without a transcript → [`back_10`, `play`, `forward_10`].
- **Trail:** start Gallery(painting) → Item m1 → link → Item m7 (`ByLink`) → link → Item m9 → link back to m1: the trail is [Gallery, m1] with m1's point and scroll restored (loop erased); `Crumb` at m9 = (Gallery, skipped 1, m7); 25 visits with no repeat → 20 lines, the Gallery start kept, the oldest after it dropped.
- **Missing:** `Follow("poi:painting/m:m_gone", …)` → item level, `Missing {Target "poi:painting/m:m_gone", Nearest.Deepest = Painting, From = the point's path}`; `AppMetrics` line `link missing`.
- **single_opens on:** a gallery filtered to 1 record → `Levels` = [item].
- **Voice:** video playing; the voice starts → the video pauses (paused by voice); the voice ends → the video resumes; the visitor pauses the video while the voice talks → it does not resume.
- **Kit:** `app/media.json` `{"item":{"point_label":"panel","full_controls_s":3}}` → resolves; empty → «entry», 2.
- **LivingRoom:** no item keys, no records: a load and save writes nothing.

## Steps
1. **Move `ZoomPanRule`** (no change in behaviour); Card EditMode + `CardGalleryTests.Media`, `PoiCardTapZoomTests` green.
2. **Pure rules** + fixtures (slots, kind commands, trail, point tap, See through, Full, frame, invitations).
   - **Planted break:** `MediaTrailRule.Visit` appends a returning page instead of erasing the loop → the loop case red; restore.
3. **Playback voice** (`PlaybackRule`, `IMediaPlayer`, service resume) + tests.
4. **Service:** `Follow`, trail `Back`/`Close`/`ClearTrail`, single_opens, Missing, per-level state; `MediaServiceTests` (old cases unchanged).
5. **Kit fields + rows + index**, `render_index.py`; real-click tests; the walk.
6. The whole filter; copy the XML.

## Visual walk (Editor; **dark skin**; default width and 620 pt; `visual-check`)
1. 1.2.12 › Item page: «Point label» (Entry in the panel greyed as the framework's) and «Full screen commands» (2 s greyed). [yes/no]
2. Setting Point label to Panel only writes only `item.point_label "panel"` (diff shown), «Own · Reset», one Undo removes it. [yes/no]
3. 3.1.8 This wall changes: the same rows greyed «inherits · the App tab». [yes/no]
4. At 620 pt: no clipped labels, the (i) column aligned. [yes/no]

An ugly print blocks the commit.

## Tests (feature tier)
- **EditMode new:** the eight rule fixtures (the examples above + empty cases: a record with nothing → kind commands per kind minimum; slots never shift; trail of one line has no crumb; Crumb null without a link; a second tap closes; See through «again = 100 %»; Full under reduce motion; tall/wide/square frames; invitations off), `ZoomPanRuleTests` (moved).
- **EditMode changed:** `PlaybackRuleTests` (+ voice), `MediaServiceTests` (+ the service cases), `MediaKitRuleTests`, `MediaKitRowsTests`, `MediaRulesTests` (ZoomPan cases leave).
- **EditMode unchanged, must stay green:** `CarouselRuleTests`, `GalleryFilterRuleTests`, `MediaDepthRuleTests`, `MediaShowTargetsTests`, `ShowNearestTests`, `SheetStopRuleTests`, `AppStudyTests`.
- **PlayMode neighbours (unchanged):** `CardGalleryTests` (Media part), `PoiCardTapZoomTests`, `MediaServiceSceneTests`.
- **Guards:** `RulePurityTests`, `AssemblyLevelTests` (Card → Media downward), `DomainShapeTests`, `EditorRowBindingTests`, `StaticStateGuardTests` (the trail is per service, never static), `LiveSyncFieldMatrixTests` (the two kit fields: rows or reasons, as MD-418/422).
- **Planted break:** step 2. Seen red once.
- **Filters:** check each class's namespace on disk; no CORE, no FULL.
- **Run rules:** heavy lock, ≥ 1.5 GB free; restart Unity if it has been up > 12 h; wait on the Editor log's `[TestRun] ended`; copy `TestResults.xml` after each run.

## See first
- `md2_media.html`, read for data and states (not looks):
  - MD18 § 1 (the two rows: `md18_rec_photo`, `md18_rec_video`, `md18_rec_m3d`), § 5 (point → entry: `md18_p_rec`, `md18_p_world`), § 6 (the crumb), § 7 («not there yet»: `md18_nf1`, `md18_nf_w`), § 10 (the four dimensions: `CommonSlotsRule`), § 11 (what exists);
  - MD19 § 0, § 3 (the flow, DC-199 priority), § 4 (`md19_crumb_d`), § 5 (`md19_history`: loops), § 6, § 7 (what U-MD15 adapts);
  - earlier rounds for the buttons per kind: R11 · 4 (the buttons → results table), R12 · 1 (`m15_it_wide_s`, `m15_it_video_s`), R14 c (MD-230), R15 (MD-254), R4 · 2 (`m7_c_rows`, `m7_c_hide`), R3 (`m6_f_on`, `m6_f_off`: Full), R11 (`m14_see_board`: See through), R6 (`m9_k_tall`: the tall frame).
- `decisions/detail-card.md` DC-141, DC-192, DC-199, DC-244 (the Mini, one Azu, priority, no note on missing).
- **Code:** every file in «What exists».

## Out of scope
- **U-MD6b (skin, after LY-MD + MD20):** `MediaItemPage`, `MediaItemPanel`, the two floors, Panel bar, chevrons, labels, the 3D glyph, the entry card and its scroll, the crumb and path list looks, Coming soon (element + V1), the head and item bar words, the before/after move run (MD-303), the frame and pinch merges, tablet 60 %, the PlayMode scene tests, General rules text (MD-511).
- **U-MD15 (Guide):** the Guide button's place, the big panel, the Mini's place (MD-501), showing, tour stops, offer and help rules, the Guide's voice player registering.
- **U-MD7** (video/audio/animation pieces), **U-MD8b** (3D/360 stage), **U-MD10** (the world piece and its flight), **U-MD12** (entries and the card's taps).

## Stop condition
Stop and report when any of these happens:
- All of the above is green in the copied XML, the walk is all yes, and LivingRoom `Data/` is clean.
- Any existing `MediaServiceTests`, `CarouselRuleTests` or Card zoom test changes a result: revert that step and report (never edit an existing case to pass).
- `IMediaPlayer` default members do not compile in this Unity version: add the members to the fake, note it, go on.
- A guard goes red and needs a change outside these files: report it; do not widen.

## Report
`round-close`, plus:
- the ID checklist;
- the slots and kind commands per kind as built (one line per kind);
- the trail's API and the loop/cap evidence;
- the voice pause/resume evidence;
- the dark-skin print paths with each walk answer;
- the planted-break evidence;
- the XML paths;
- tokens used;
- learning notes.

Questions go in the report, each with your recommendation; then go on.
