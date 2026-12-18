# U-MD2a · App tab controls for Media, the engine: fade, gestures, icon timing, celebration maths, Snapped cues, three glass roles · M · engine (no skin)
Brief for one worker round (**Sonnet**: pure rules, tokens and Editor rows on existing patterns; every value and table row is decided below).

Read it whole first. Then read:
- `_README.md` §1-§2;
- `U-MD2.md` (the parent packet; this brief wins where they differ; its skin half is U-MD2b);
- `_ledger.md`;
- `proj_guides/domains/media/arquivo/decisions.md` (the lines below + MD-381..386).

Worker rules: `__AI_worker.md`. Skills, at STEP 1: `editor-rows`, `unity-test-run`, `visual-check` (Editor rows only), `round-close`.

**ctx:** the App tab's pieces are Services'. Run:
- `python tools/ctx.py Services --focus LookKit Runtime/Rules/Cues Runtime/Rules/Effects Runtime/Ui/Theme Editor/Design --node app.design-system.looks --node app.design-system.media-kit --node app.design-system.in-the-world --node app.sound-and-haptics`;
- then `python tools/ctx.py Media --focus Editor` for the Gestures row.

Never `ctx.py Media` bare (over its 70k cap, Architect 12 Dec); never raise a cap.

## Goal
The App tab gets the engine half of the controls the Media pages need. Every piece is an App tab piece in Services, not in Media (MD-145/203/223/262: other domains use them too):
- one fade rule for every scroller;
- one gesture table;
- the animated icons' timing;
- the celebration's maths;
- two new cues;
- three new glass roles with their 1.2.1 rows.

Nothing the visitor sees changes. Every rule is used by its tests and by U-MD2b's skin (TsField button, SubRowView looks, TsAnimatedIcon, CelebrateEffect…), which waits for the LY-MD 2b prints.

**Done =**
- `FadeEdgeRule`, `GestureMap`, `AnimatedIconRule` and `ConfettiRule` exist with their fixtures; `RulePurityTests` is green.
- `snapped` and `snap_hint` play through `UiCueRule.Decide`, also from a `design.json` saved before this round (MD-384).
- The three glass roles are in `Theme.default.asset` and the generated sheet, per style × mode. `GlassRoleGuardTests` is green with the roles added and `--ts-glass-over` still raw.
- Editor dark-skin prints (default width + 620 pt) of:
  - 1.2.1 › Media glass · Stage glass · Tab glass;
  - 1.2.12 › Gestures;
  - 1.2.11 › Gestures (the link);
  - 1.4 › Snapped · Snap hint.
- LivingRoom `Data/` and `app/design.json` are byte-identical after an Editor load and save (`git status` clean).
- The fixtures below are green in the copied `TestResults.xml`, and the planted break was seen red once.

## Decisions (verbatim; tick each in the plan: applied / kept for U-MD2b / N/A / [!])
- [ ] MD-02 · Papel novo da tab App «Media glass» `--ts-glass-media`: Premium claro 40 %, escuro 48 %, Bright light 70 %; Playful = moldura sólida com câmara à volta · rec. · Dev 09 dez
- [ ] MD-04 · Palavras só em placas `--ts-glass-over`; Unity sobe o alfa da placa até ≥ 5:1 no pior píxel da câmara (PictureLuminance) · rec. · → em parte substituída por MD-20 (a placa = Panel glass 82 %; fica a regra ≥ 5:1)
- [ ] MD-20 · Placas por trás das palavras = Panel glass 82 % (Premium claro); o Media glass fica 40 % · rec. · MD2 (MD-04 ajustado)
- [ ] MD-60 · Visualizador como um bom programa de imagens: arrastar passa, pinça faz zoom, duplo toque · pedido dele · MD2 r2
- [ ] MD-65 · Faixa de miniaturas: as pontas desvanecem quando há mais para os lados · pedido dele · MD2 r2
- [ ] MD-100 · Gestos como no Fotos: com zoom, 1 ou 2 dedos movem; na borda resiste e depois passa à seguinte; uma tabela para todos os tipos; lista «Gestures» na tab App só de leitura, gerada do `GestureMap` · rec. · MD7
- [ ] MD-111 · Carrossel do item = a lista da galeria ao abrir (com o filtro); de fora da galeria (bloco, guia, On tap, parede, Sub-row 3D/360) = All; miniaturas com a marca do tipo (0:55 · 3D · 360° · ⇆ · ✦ · ♪); deslizar só nos tipos sem arrastar próprio · código `CarouselRule` (puro) · dados sessão `MediaState {list, item}` · rec. · MD8 · → em parte substituída por MD-247 (o carrossel = a barra de itens)
- [ ] MD-124 · Encaixe sem olhar: um toque leve (háptico Success) + som suave; pista = Selection tick; falhar sem som; cue novo «Snapped» (+ «Snap hint») em 1.4; Premium = brilho dourado + carrilhão + frase calma; Playful = estrelas das cores dos papéis + «pop» + frase alegre; som desligado = só háptico; Reduzir movimento = sem estrelas · Editor 1.4 › The cues · código `CueRegistry` (já existe) · dados `app/sound.json › cues[]` · rec. · MD8 (comentário dele) · → em parte substituída por MD-144 (o visual da vitória)
- [ ] MD-127 · Barra de filtros da galeria = UM componente no aspeto da Sub-row (V-A): linha 1 numa placa (Grid ‖ Timeline · All/filtro ativo · Filters); aberto, o Filters fica «open» e a sua 2.ª linha pende por baixo (linha azul + entalhe): tipos · períodos · ordem · ⌃ · Editor 1.2.12 › Gallery › Filter bar look (Sub-row bar (default) · Tabs · Dark header); 1.2.4 Sub-row › Filter bar (ro) · código `Media/Runtime/Page/FilterBar` (pele do `SubRowView`) + `GalleryFilterRule` (puro) · dados `app/media.json › gallery.filter_bar.look` · rec. · MD9 (pedido dele: comentário 4) · → em parte substituída por MD-150, MD-168, MD-184, MD-264 (linha 1 = Field-botão; sem placa)
- [ ] MD-132 · 3D e 360 «quase sempre um só»: não muda a estrutura; abrem como os outros, na vista de entrada do autor; a única diferença: arrastar na média roda/olha (não passa ao seguinte), por isso muda-se de item pelo carrossel · nada novo no Editor/dados (vista de entrada já no registo) · rec. · MD9 (comentário 7; esclarece MD-109)
- [ ] MD-137 · Ícone Animate novo = bola a saltar numa moldura de filme (6 fotogramas, 0,9 s, 2 voltas e para no 3.º; Reduzir movimento = fotograma parado); usado no botão Animate, no filtro Animations, nas miniaturas e na lista (em vez de ▶) · Editor 1.2.3 Elements › UI icons › Animate (animated, ro) · código `Services/Runtime/Ui/Components/Icons/TsAnimatedIcon` (folha de sprites ou fotogramas vetoriais em `UiIcons`) · dados nenhum · rec. · MD9 (comentário 8)
- [ ] MD-144 · Vitória do encaixe: Premium = selo dourado que se desenha à volta da peça + um brilho que a atravessa + 10 faíscas douradas lentas (1,0 s) + «In place»; Playful = «pop» + confetes das cores dos papéis com gravidade + carimbo «Yes!» (1,2 s, `--ts-duration-celebrate`); Reduzir movimento = um brilho parado + «In place»; háptico Success + som (MD-124) · Editor 1.2.5 Effects › Celebration (por estilo; Off) · código `Services/Runtime/Ui/Effects/Celebrate/CelebrateEffect` + `ConfettiRule` (puro: velocidade, gravidade, rotação), peças UITK em pool (ou ParticleSystem no world container) · dados `app/effects.json › celebration {premium, playful}` · rec. · MD9 (comentário 11; muda o visual do MD-124)
- [ ] MD-145 · Templates globais (revisão): Filter bar = variante do SubRowView na tab App (1.2.4), também para Explorar/Pesquisa; Animated icon = elemento da tab App (1.2.3); Celebration = efeito da tab App (1.2.5) para jogos, álbum e conquistas; Best of = look do bloco Gallery (4.3) · rec. · MD9
- [ ] MD-147 · Períodos no painel: o momento que abre uma 2.ª linha = ponto CTA dourado + chevron (⌄ fechado, ⌃ aberto); os de um só nível ficam simples (sai o dourado do 1700); a 2.ª linha fechada por omissão, abre com um toque no ponto, pendurada dentro do bloco When (linha azul + entalhe) · Editor 1.2.12 › Gallery › Periods › Second line (Closed (default) · Open) · código `PeriodBarRule.HasInner(moment)` + pele CTA do ponto · dados `periods.inner_open:false`; um momento com `moments[]` tem 2.ª linha · rec. · MD10 (comentário 1)
- [ ] MD-148 · Períodos + momentos = um só bloco «When» no aspeto da Sub-row dentro do painel: cantos redondos, linha azul em cima, look afundado (sombra interior) por omissão; elevado e brilho = opções · Editor 1.2.4 Sub-row › Well look (Sunk (default) · Raised · Glow) · código `TsVolume` com camadas inset (`--vol: well`, `VolumeRule` já lê inset) · dados `app/design.json › theme.cells[well.look]` · rec. · MD10 (comentário 2) · → em parte substituída por MD-166 (elevado por omissão)
- [ ] MD-154 · Cada linha da lista colapsada: pré-visualização · título · duração · ▶; se a animação tem descrição própria, chevron à direita (⌄/⌃); tocar no chevron ou na linha abre-a; a que toca fica marcada (fundo + barra de progresso) · Editor 5.1 uma animação › About (opcional) · código `TsListRow` + estado novo «expanded» (elemento da tab App, 1.2.4 List and row) · dados `animation.about?` · rec. · MD10 (comentário 5)
- [ ] MD-155 · Comandos e trilho de tipos usam só os 4 estados globais da tab App: Normal · Selected (✓ + palavras mais fortes) · CTA (luz dourada) · CTA + selected; usos: On the wall = CTA (CTA + selected quando a imagem está na parede), Animate a tocar = Selected; tipos: All = Selected por omissão, o tipo destaque do lugar = CTA (1 por vista), escolhido = CTA + selected · código `TsIconButton` kind cta × state selected (`ButtonStateRule`, existem) · rec. · MD10 (comentário 6)
- [ ] MD-166 · Bloco When = elevado por omissão: a linha elevada da Sub-row da tab App (OT-71/77): face `--ts-sheet-open`, `--ts-radius-l`, linha `--ts-accent`, `--ts-shadow-raised` + aresta de luz `--ts-glass-over-edge` (forma levantada do Field, LY2-34); o painel aberto fica no vidro da barra (sem 2.ª placa branca), por isso o When é a superfície mais clara e alta; afundado e brilho = opções · Editor 1.2.4 Sub-row › Well look (Raised (default) · Sunk · Glow) · código `SubRowView` look raised · dados `design.json › theme.cells[well.look]=raised` · rec. · MD11 (comentário 1; muda o omissão do MD-148)
- [ ] MD-167 · 2.ª linha de um momento (1755 aberto): a mesma linha elevada, 4 cantos redondos; o ⌃ num disco de vidro `--ts-glass-over` (36 pt, alvo 44) centrado na linha azul do topo, no canto direito, a linha vê-se por trás · código pele do `SubRowView` (inner) · rec. · MD11 (comentário 2; afina MD-147)
- [ ] MD-168 · Um só controlo de filtros: linha 1 = Grid ‖ Timeline + o Field da tab App (forma de pesquisa) em modo botão: «número + o quê» («All · 12 · all time · story order», «3 Animations · 1755»), o número primeiro, o resto esvai-se por alfa sob o ícone de filtros dentro do Field; tocar em qualquer sítio abre o painel (ícone «open», entalhe); escolhido ≠ All = aro de escolhido; limpar = «All» no trilho do painel; saem o chip «… ×» e o botão Filters à parte · Editor 1.2.4 Fields › Filter field (novo modo, ro) · código `TsField` modo button + `GalleryFilterRule.Summary(state)` · rec. · MD11 (comentário 3; muda a linha 1 do MD-127/149/150)
- [ ] MD-169 · Botões: só os 4 estados da tab App (`TsIconButton` kind glass/cta × state selected, `ButtonStateRule`), confirmado sem estudo novo; as maquetas da R8 só com tokens (`--ts-glass-panel`, `--ts-sheet-open`, `--ts-shadow-raised`, `--ts-surface-2`, `--ts-glass-over(-edge)`); a pele local das maquetas R5-R7 (`.md2-plate`, `.m9-pan`, `.m8-inner`, `.m10-when`) fica só como registo; referência dos pacotes = R8 · rec. · MD11 (comentário 4; confirma MD-155)
- [ ] MD-170 · Banda branca (regra da tab App): um desvanecer só na borda real de quem rola (`FadePainter` na viewport), na cor do fundo real com o mesmo alfa (nunca mais denso); sobre vidro ou câmara esvai-se o conteúdo por alfa; nunca uma peça solta; auditoria: maquetas R6 `.m6-fade` (corrigida), R7 `.m10-pf/.m10-tf` (tinta 97 % sobre vidro 82 %, corrigida na R8); Unity (só leitura) `.ts-composed__fade` tinta `--ts-surface` por omissão, `TsChipRow` `--ts-chiprow-fade` = chão do ecrã, névoa do `SubRowView` cai em `--ts-surface` opaco, `TsTopBar` `--ts-top-fade` cor fixa, `OpenSectionView` (por medir); cartão LY2-31/32/38 e faixa do guia LY-28 sem risco · rec. · MD11 (comentário 5) · → notas para DC/tab App, não feitas aqui
- [ ] MD-184 · Filtros = UM botão: o Field inteiro (texto + ícone) é o alvo e mostra o estado: premido = o Field todo encolhe a 97 % e afunda (`--ts-surface-2` + sombra interior); escolhido = aro de escolhido e texto + ícone em acento no Field todo; aberto = escolhido + halo + ícone ⌃ + entalhe; o ícone perde o disco e o aro próprios · Editor 1.2.4 Fields › Filter field (sem linha nova) · código `TsField` modo button: o estado vive no contentor (`ButtonStateRule` aplicado ao Field) · rec. · MD12 (comentário 1; afina MD-168)
- [ ] MD-185 · Períodos tocáveis numa só linha: cada era = tecla elevada (face `--ts-action-button`, luz em cima `--ts-glass-over-edge`, sombra curta, 2 pt entre teclas), a escolhida com face de acento; cada ponto = disco elevado de 22 pt (a mesma luz e sombra), o escolhido em acento com aro; o momento com 2.ª linha mantém a luz CTA dourada (MD-147); sublinhado com brilho e pílulas de contorno = opções · Editor 1.2.4 Sub-row › Period keys (Raised (default) · Glow underline · Outline) · código pele do `SubRowView` + `PeriodBarRule` (`TsVolume` raised) · dados `design.json › theme.cells[period.look]` · rec. · MD12 (comentário 2)
- [ ] MD-186 · Playful: Grid ‖ Timeline = o Segmented da tab App na forma compacta: uma linha, dois ícones (grelha · linhas), 44 × 40 pt, o escolhido com face de acento; nunca empilhado; sem traço à mão (no Playful as linhas desenhadas só nas peças principais) · Editor 1.2.4 Segmented › Compact (Playful: icons (default)) · rec. · MD12 (comentário 3; fecha a nota «Segmented empilhado» da R8)
- [ ] MD-187 · Os 4 estados: confirmado outra vez, sem estudo novo: só `TsIconButton` kind × state da tab App (MD-155/169); a R9 usa-os também no Field-botão, nas teclas dos períodos e nas abas da doca · rec. · MD12 (comentário 4)
- [ ] MD-195 · A doca como impressora: ao rolar, quando o texto chega a uma imagem do bloco, ela sai pela borda de cima da doca (inclinada), voa e pousa: encaixada no seu sítio se tem `w:` (alinhada aos azulejos) ou a flutuar perto do lugar com profundidade (paralaxe com o telemóvel, sombra, 1-3 camadas); no texto fica a marca «↑ on the wall» (tocar traz a imagem à frente); rolar para trás devolve-a à doca; Reduzir movimento = aparece no sítio · Editor 4.3 › cada tipo › Images on scroll (Fly to the wall (default) · Stay in the dock) · código `ScrollFlyRule` (puro: posição do texto → imagem a voar/pousada) + FX `FlyToWorld` (E5) + `WallPanelView` por imagem (≤ 3 vivas) · rec. · MD12 (comentários 9, 10)
- [ ] MD-203 · Esqueletos globais (tab App): «Dock page» (1.2.8) para todos os blocos e domínios; Ornament de canto (1.2.4); os 4 verbos do mundo (1.2.11 › Media in the world); Period keys (1.2.4 Sub-row); Segmented compacto; o Field-botão inteiro; «Lugar no mundo» e «Zona no mundo» (1.2.11, pais dos world containers) · rec. · MD12 · → em parte substituída por MD-244
- [ ] MD-205 · Link «↑ on the wall» = pílula no texto (30 pt, 44 ao toque): miniatura 38 × 26 pt da própria imagem + ↑ + «on the wall»; só miniatura com ↑ e miniatura na margem = opções · Editor 1.2.4 Components › Text link › Picture link (Thumbnail + words (default) · Thumbnail only · Margin) · código `TsPictureLink` (Services/Runtime/Ui/Components/Text, novo elemento da tab App) · dados `design.json › theme.cells[picture_link.look]` · rec. · MD13 (comentário 1; afina MD-195)
- [ ] MD-206 · Tocar no link: a peça vem à frente com a moldura dourada (`TsShowFrame`, 1,2 s, toque leve); tocar outra vez devolve-a; fora do ecrã = guia de borda · código `WallShowTargets` (existe) · rec. · MD13 (comentário 1)
- [ ] MD-223 · Esqueletos globais (tab App): Ornament compacto (1.2.4), Picture link (1.2.4 Text link, novo), Off the wall (1.2.11), fila do On tap = as secções do cartão (2.7 lê 4.2); a fita da Media usa o Gallery/strip da Média · rec. · MD13 · → em parte substituída por MD-248, MD-251
- [ ] MD-241 · Pílula de contagem = elemento novo da tab App (1.2.4 «Countdown pill»): anel que esvazia + «Closes in N» + [Keep open] (tonal); some ao fim, com Keep open ou com qualquer toque no painel; Reduzir movimento = só o número · código `Services/Runtime/Ui/Components/Messages/TsCountdownPill` · rec. · MD14 (comentário e)
- [ ] MD-247 · Barra de itens (comentário 1): recomendado A «a barra de itens em baixo», no lugar e com a altura da barra do cartão (66 pt): Botão Guia 1.º · miniaturas (o atual com aro) · «n of 12»; tocar/deslizar = item seguinte; na página do item substitui a barra do cartão (‹ na cabeça volta à lista e a barra do cartão volta); a mesma no ecrã e no mundo; B carrossel no topo (R11), C só ‹ n of 12 ›, D fita debaixo da média = analisadas · Editor 1.2.4 Components › Item bar (novo, = moldura da Nav bar) · 1.2.8 Page templates › Item page › Item bar (Bottom (default) · Top · Arrows only) · código `TsItemBar` (Services/Runtime/Ui/Components/Nav) + `ItemBarRule` (puro: itens, atual, janela visível) · dados nada novo (a lista = o conjunto da página); visitante (sessão) `item_at` · rec. · MD15 (comentário 1; muda MD-229 carrossel no topo)
- [ ] MD-248 · Doca baixa e pontos de quebra (comentário 2): a grelha da Media escala com a altura da doca, a mesma grelha com mosaico grande: página no ecrã 2 colunas (100 %) · doca ≥ 400 pt 3 colunas (~60 %) · doca 280-400 pt 4 colunas (~45 %) · doca < 280 pt ou telemóvel deitado = layout C: uma fila de 74 pt que rola para o lado, a linha de filtros sai e fica UM botão de filtro na cabeça da doca; tocar = a doca sobe com o painel de filtros já aberto · Editor 1.2.12 Media kit › World view = «Scales with the dock (default)» + linha Breakpoints (400 · 280 pt) · código `GridScaleRule` (puro: altura, largura, orientação → colunas, mosaico, layout) · dados `media.json › gallery.world_breaks` (omissão no framework) · rec. · MD15 (comentário 2; muda MD-235 Tall/Low → regra automática)
- [ ] MD-251 · Aba de botões (comentário 5): recomendado A: os botões ficam SEMPRE por baixo da borda de baixo da peça, numa aba `--ts-glass-over` com os cantos de cima retos e encostados à peça e os de baixo redondos (18), da largura da peça; grupo do tipo à esquerda, grupo comum à direita; não cabem numa linha → 2 linhas (a comum por baixo, à direita); linha do tempo EM CIMA da borda de baixo da peça (vídeo, áudio, animação); botões = os normais claros da tab App (`TsIconButton` Glass: face branca, glifo de tinta), 40 pt / 44 ao toque, Selecionado = face de acento, CTA = aro dourado; B cápsulas 2/3 abaixo da borda e C cápsulas por baixo com folga = analisadas · Editor 1.2.4 Components › Ornament › Placement (Tab under the piece (default) · Capsules 2/3 below · Capsules below) + Buttons (App buttons (default)) · código `TsOrnament` + `OrnamentPlacement.Tab`; `OrnamentAnchorRule` (encostado, largura = peça) · dados `design.json › theme.cells[ornament.placement]` · rec. · MD15 (comentário 5; muda MD-229 duas cápsulas e MD-232 discos de tinta)
- [ ] MD-252 · 3D na página do ecrã (comentário 6): o modelo sobre um palco transparente a 30 % (papel 30 %, a câmara vê-se), não uma caixa sólida; a placa dos comandos fica a 82 % · Editor 1.2.1 Tokens › Glass › Stage glass (30 %, novo token `--ts-glass-stage`) · 1.2.12 Media kit › Item page › 3D stage (See-through (default) · Solid) · rec. · MD15 (comentário 6)
- [ ] MD-262 · Para outros domínios (linhas, não feitas aqui): tab App = Item bar, Ornament › Placement Tab, `--ts-glass-stage`, `CommandRowsRule`; WC = ajudas de pousar automáticas na chegada de um item (MD-250); NB = a barra de itens toma o lugar da barra do cartão dentro de uma página do item; DC = ronda de adaptação (MD-260); Guia = paragens (MD-259); Stories/Games = página do item com a barra de itens · rec. · MD15
- [ ] MD-264 · Cabeça fina da doca (comentário 2): zona da pega 12 pt (pega 36 × 4 pt a 4 pt do topo) + UMA linha de 40 pt (44 ao toque) + 8 pt = o conteúdo começa a 60 pt do topo da doca (R12: Media 103 pt, Animate 168 pt); sem placa nem caixa à volta da linha (os controlos assentam no vidro da doca); lados 16 pt; sem etiqueta «Media · 12» / «Animate · 5» (a barra do cartão já diz a aba; a contagem vai no Field-botão); sem linha (sem filtros nem comandos) = só a pega, conteúdo a 16 pt; o mesmo em Media, Animate, About, Stories, Games, no ecrã e no mundo · Editor 1.2.8 Page templates › Sheet page › Head (Thin (default) · Roomy) · 1.2.4 Components › Segmented e Field button › Size (Compact 40 pt, novo; o ✓ do selecionado escondido = a opção «Selected: thumb» que existe) · código `TsSheet` (existe, Components/Surfaces) ganha a cabeça fina (pega + uma linha) + `TsSegmented` (existe) tamanho Compact + `DockHeadRule` (puro: estado da página → FilterRow · PageControls · None) · dados `design.json › theme.cells[sheet.head]` · rec. · MD16 (comentário 2; muda MD-248/255 linha de filtros dentro de placa)
- [ ] MD-277 · Ícones Ecrã ‖ Parede: um só par em toda a app, sempre os mesmos; se «On the wall» usa seta, a seta fica a 45° para não parecer um «A» · Dev 12 dez · dono tab App (ícones)
- [ ] MD-280 · Pinça na grelha nos dois sítios (ecrã e doca); quando o visitante usa a pinça, as colunas deixam de seguir a altura da doca (o zoom dele manda) e só fica o ponto de quebra grelha → fita abaixo de 280 pt · substitui MD-271 · Dev 12 dez
- [ ] MD-285 · Ícone onWall = seta a 45° a entrar nos azulejos (quadrado com a cruz dos azulejos, a seta vem de baixo à esquerda); saem o alvo com a seta direita (lia-se «A») e o →| do toWall (fica só como nome antigo do mesmo glifo); o link com miniatura (MD-205) usa o mesmo glifo em vez de ↑ · código `UiIcons` onWall (Lab `components/registry.js` UI_ICONS) · dono tab App (MD-277) · rec. · LY-MD (12 dez)
- [ ] MD-305 · Vitória Playful = 34 confetes; o selo Premium desenha-se com um traço animado (afina MD-144) · rec. · U-MD packets (colheita R6·6, m9_w_pl/yl) · U-MD2
- [ ] MD-306 · Desvanecer das pontas de uma fita: 26-30 pt, só do lado que tem mais (`FadeEdgeRule` + `FadePainter`; afina MD-65) · rec. · U-MD packets (colheita R3, m6_thumbs_zoom) · U-MD2
- [ ] MD-307 · Linhas do `GestureMap` (afina MD-60, MD-100): duplo toque = 1× ↔ 2× na foto e vista inicial no 3D/360; deslizar para cima abre o painel; voltar do sistema = um nível; pinça = colunas na grelha, zoom na média, tamanho do 3D no mundo (MD-280) · rec. · U-MD packets (colheita R3/R4·3, m6_gest, m7_g_edge) · U-MD2
- [ ] MD-308 · Ícone novo da tab App «Compose» (lápis +), ao lado do par Ecrã ‖ Parede (MD-277) · rec. · U-MD packets (colheita R4) · U-MD2
- [ ] MD-312 · Vidro da aba de botões e do disco ⌃: papel novo `--ts-glass-tab` (valor do vidro «over»); `--ts-glass-over` fica vidro cru (o `GlassRoleGuardTests` não abre); `--ts-glass-media` e `--ts-glass-stage` entram nos papéis (afina MD-167, MD-251) · rec. · U-MD packets (Q3, OK do Arquiteto) · U-MD2
- [ ] MD-315 · Vitória nos dados = papel de efeito `celebrate` no ThemeAsset (por estilo: Gold seal · Confetti pop · Off) + escolha no `design.json`; não existe `app/effects.json` no Unity (muda a parte «dados» do MD-144) · rec. · U-MD packets (Q7, OK do Arquiteto) · U-MD2
- [ ] MD-316 · Tabela «Gestures» (só leitura, gerada do `GestureMap`) vive em 1.2.12 Media kit › Gestures; 1.2.11 In the world › Gestures = ligação (MD-100) · rec. · U-MD packets (Q6, OK do Arquiteto; R7) · U-MD2
- [ ] MD-334 · Ícone «no ecrã» também com seta, par do «na parede» (seta a 45° para dentro dos azulejos ↔ seta a sair para o ecrã): um só par de ícones na app (MD-277/285) · dev 12 dez · LY-MD 2b + U-MD2
- [ ] MD-335 · Botões e estados (CTA + Selecionado, Selecionado, CTA, Normal) = só os tokens e elementos da tab App; nenhum estilo local (regra geral: tudo a partir da tab App) · dev 12 dez · todos os blocos
- [ ] MD-336 · Playful leve: chevrons e controlos secundários (sub-row, abrir/fechar) muito leves, transparentes, minimalistas; linhas e superfícies opacas só nas peças principais · dev 12 dez · LY-MD 2b + U-MD skins
- [ ] MD-341 · Ícones animados (como o Animate): On the wall = seta que vai e volta à parede; Compose = estrelas de edição a cintilar; parados com «Reduzir movimento» · dev 12 dez · LY-MD 2b + U-MD2
- [ ] MD-345 · 360° «Turn with the phone»: ícone com setas de rotação do telemóvel; com rótulo ao lado quando há espaço, só ícone quando não · dev 12 dez · LY-MD 2b + U-MD6
- [ ] MD-381 · U-MD2 parte-se em dois: **U-MD2a motor** (agora, não espera o LY-MD 2b) = `FadeEdgeRule`, `ConfettiRule`, `GestureMap` + tabela 1.2.12 › Gestures + ligação 1.2.11, `AnimatedIconRule`, cues `snapped`/`snap_hint`, papéis de vidro `--ts-glass-media`/`-stage`/`-tab` + linhas 1.2.1 + guarda; **U-MD2b pele** (depois das prints LY-MD 2b validadas) = `TsField` botão, `TsSegmented` Compact, looks do `SubRowView` + escolhas, `TsListRow` expanded, ícones (Compose, par ecrã ↔ parede, Animate, On the wall e Compose animados, Turn with the phone), `TsAnimatedIcon`, `TsPictureLink`, `TsCountdownPill`, `CelebrateEffect` + papel `celebrate` + `--ts-duration-celebrate` + 1.2.5 Celebration, `FadePainter` no chão real, prints da galeria · rec. · líder Média · U-MD2a/U-MD2b
- [ ] MD-382 · Um só dono do desvanecer: `FadeEdgeRule` (LookKit, puro) ao lado do `Fade` que existe (`FadeStop`, `FadeOptions`, `FadeRule`, `FadePainter`): que bordas têm mais conteúdo (com 1 pt de folga), largura 28 pt (26-30) na fita ou a do componente, modo Tinta = a cor do chão real com o alfa dele (nunca mais densa; dá `FadeOptions` Across/vertical com as paragens do `FadeRule`) ou modo Máscara sobre vidro/câmara = alfa do conteúdo (`AlphaAt`); o caminho Unity da máscara (opacidade por filho, sem banda pintada) prova-se no U-MD2b · rec. · líder Média (MD-65, 170, 306) · U-MD2a
- [ ] MD-383 · Tabela do `GestureMap` (afina MD-60, 100, 111, 132, 247, 280, 307): foto = deslizar passa · pinça zoom · duplo toque 1× ↔ 2× · com zoom 1 ou 2 dedos movem, na borda resiste e depois passa · deslizar para cima abre o painel; então e agora = a pega arrasta (sem passar) · pinça zoom · duplo toque 1× ↔ 2× · deslizar para cima painel; vídeo e animação = deslizar passa · pinça zoom · para cima painel; áudio = deslizar passa · para cima painel; 3D = arrastar roda · pinça zoom · duplo toque vista de entrada · sem passar nem «para cima» (o arrasto vertical inclina; painel pela pega); 360 = arrastar olha · pinça zoom · duplo toque vista de entrada · sem passar nem «para cima»; grelha = pinça colunas (U-MD4) · toque abre; barra de itens = deslizar passa · toque abre esse item; peça no mundo = pinça tamanho · arrastar move; todos = voltar do sistema recua um nível; foto, então e agora, 3D e 360 = toque num ponto abre o ponto (uma linha por superfície, pronta para o estudo MD17 das ligações); o que não está na tabela = nada · rec. · líder Média · U-MD2a
- [ ] MD-384 · Cues novos num `design.json` já gravado: uma lista `cues` sem o id lê a entrada de `UiCue.Defaults()` (o `UiCueRule.Find` recorre aos valores por omissão), por isso `snapped` e `snap_hint` tocam em paredes gravadas antes; nada se reescreve sem o autor mexer · rec. · líder Média · U-MD2a
- [ ] MD-385 · Valores dos papéis de vidro (Unity à frente, `unity_ahead_tokens.md`): `--ts-glass-media` Premium claro 0,40 · escuro 0,48 · Bright light 0,70, Playful = a face sólida do estilo (sem vidro, MD-02); `--ts-glass-stage` 0,30 nos dois modos e nos dois estilos (o papel 30 % do MD-252); `--ts-glass-tab` = o mesmo valor do vidro «over» escrito pelo vidro derivado ao lado do `--ts-glass-over` (Playful = a sua face opaca, MD-336); o `--ts-glass-over` continua cru · rec. · líder Média (MD-02, 252, 312) · U-MD2a
- [ ] MD-386 · Regras puras dos ícones animados e da vitória: `AnimatedIconRule.FrameAt(t, definição, reduzir movimento)` com {fotogramas, ciclo, voltas, fotograma de repouso}; Animate = 6 · 0,9 s · 2 voltas · repousa no 3.º; Reduzir movimento = o de repouso; On the wall e Compose (MD-341) têm as suas definições no U-MD2b. `ConfettiRule` (semente fixa): Playful 34 confetes, gravidade, rotação, vida ≤ 1,2 s; Premium 10 faíscas lentas ≤ 1,0 s + progresso do traço do selo 0-1; Reduzir movimento = 0 peças · rec. · líder Média (MD-137, 144, 305, 341) · U-MD2a
- [ ] Dev 12 Dec (binding, the Architect's brief): «completeness over speed · see what exists, no duplicates · harvest the good detail of every round · same skeletons screen ↔ world and across domains · everything from App tab tokens and elements · data fields are a framework».
- [ ] Architect 12 Dec: MD17 «Links between items» (a coming study after LY-MD 2b: one «point with link» type {where, name, text, opens any show address}; where = photo rect · video/audio moment · 360 direction · 3D part/xyz) must not be foreclosed; SU-06 visit log = Feedback's block (Media only emits events).

### How the lines land here (the plan repeats this with [x] per ID)
- **Applied (U-MD2a):**
  - MD-65/170/306 → `FadeEdgeRule` (MD-382). MD-170's audit list is the DC / App tab lane's: not touched.
  - MD-60/100/111/132/247/280/307 → `GestureMap` (MD-383). MD-316 → the 1.2.12 › Gestures table + the 1.2.11 link.
  - MD-137/341 (timing only) → `AnimatedIconRule` (MD-386).
  - MD-144/305 (maths only) → `ConfettiRule` (MD-386).
  - MD-124 (ids, haptics, sounds) → `snapped`, `snap_hint` (+ MD-384).
  - MD-02/252/312 → the three glass roles (MD-385).
- **Kept for U-MD2b (skin, after the LY-MD 2b prints):**
  - MD-04, 20, 127, 147, 148, 154, 155, 166, 167, 168, 169, 184, 185, 186, 187, 195, 205, 206, 241, 248 (rows of the Field), 251, 264, 277, 285, 308, 334, 335, 336, 345.
  - MD-315 (the `celebrate` role + effect: a role needs its effect, `EffectRoleThemeTests`).
  - The visual parts of MD-137/144/305/341.
- **N/A here:** MD-280's grid columns (`GridDensityRule`, U-MD4: GestureMap only names the action).
- **[!] resolved (lead):**
  - MD-307 «swipe up opens the panel» vs a 3D/360 that turns on every drag: on 3D and 360 the panel opens by its handle, never by a swipe (MD-383).
  - The packet's `Services/Runtime/Ui/Gestures/GestureMap.cs` moves to `Services/Runtime/Rules/Gestures/` (a pure table → under `Rules/`, `RulePurityTests`).
  - The packet's `ConfettiRule` beside `CelebrateEffect` → `Services/Runtime/Rules/Effects/` (pure; the effect stays in `Ui/Effects/Celebrate/` in U-MD2b).

## What exists (read before planning; «existe: <owner>» / «nada encontrado: <searches>»)
| Step | Finding |
|---|---|
| Fade | existe: `Services/LookKit/Fade.cs` (TileStories.LookKit, level 0): `FadeStop {Offset, Colour}`, `FadeOptions {Stops, Across}` + `Ramp(colour, start, length)`, `FadeRule.ColourAt/Cuts` (pure), `FadePainter : Manipulator` (paints colour bands; no alpha mask). Users: `Card/Runtime/Sheet/Screen/OpenSectionView.cs:72`, `PoiCardSheetView.cs:26,33` (`TopStrip`, `TopFade`), tests `TopStripRuleTests`, `CardTopFormatsSceneTests:156-172`. **Which edges have more, width, ink vs mask: nada encontrado** (`grep -rn "class FadeEdgeRule\|EdgesWithMore\|AlphaAt"`). |
| Pinch / double tap | existe: `Services/Runtime/Ui/Shared/PinchRule.cs` (`Zoom`, `Move`, `DoubleTap`, 320 ms; the wall panel's). `Card/Runtime/Rules/Blocks/ZoomPanRule.cs` (the card picture's zoom; joins PinchRule in U-MD6, W8). `Wall/Runtime/Tracking/ARZoomGestureInput.cs` (AR zoom). **A gesture → action table: nada encontrado** (`grep -rlE "(class|enum) \w*Gesture\w*"` = only `ARZoomGestureInput`). |
| Cues | existe: `Services/Runtime/Rules/Cues/UiCueRule.cs`: `Ids` {tap, open, found, collect, wrong, page}, `About` (id → Name, PlayedBy), `HapticNames`, `Find(settings, id)` (null when the list lacks the id), `Decide(...)` (a null cue plays nothing). `Services/Runtime/Records/UiCueRecords.cs`: `UiCueSettings.cues = UiCue.Defaults()`, `UiCue(id, hap, snd, vol)`. Editor: `Services/Editor/Design/POIEditorToolWindow.DesignSystem.cs:105-135` `DrawCuesSection` (one foldout per `UiCueRule.Ids`; it adds a missing cue to the list while drawing). Sounds: `EffectLibraryDefaults.cs:120-127` (tick, pop, open, boop, page, found, reward_chime → file `reward`, hmm). Index 1.4 `app.sound-and-haptics.the-cues` (list). |
| Effect roles | existe: `Services/Runtime/Rules/Effects/EffectRoles.cs` (14 roles + `All`, `Motion`); `EffectRoleRule`, `EffectLibraryDefaults`. **`celebrate`: nada encontrado** (the only hit is the mascot pose `MascotContract.Celebrate`, Guide: unrelated). It comes in U-MD2b with its effect. |
| Glass | existe: `Services/Runtime/Ui/Theme/Rules/GlassRule.cs` (`Tint`, `Opacity`, derived `Over`, `Read`; `BrightFloor` 0.96). `ThemeTableRule.cs:67-68` writes Over and Read per style that draws glass. `GeneratedSheetSpec.cs:46, 311` (the sheet's derived-glass block). `Services/Editor/Design/GlassRows.cs` (rows OpacityRow, PanelRow, SheetRow, StackRow; `TokenOf` row → token; `Own/Set` on the ThemeAsset's style × mode sets). `Services/Tests/EditMode/GlassRoleGuardTests.cs` (`Roles` bar · panel · sheet · stack · read; `RawGlass` app-glass, over). Tests `GlassRowsTests`, `GlassRuleTests`. Asset `Services/Runtime/Resources/TileStories/Themes/Theme.default.asset` (`--ts-glass-panel` at ~2179/3591). Unity-ahead: `ThemeTableImport.UnityAdds` (`Services/Editor/Theme/ThemeTableImport.cs:44`) + `design_review/unity_ahead_tokens.md`. Bright light: `BrightLightRule` (`ts-sun-bright` state), row 1.2.1 `app.design-system.looks.bright-light`. **`--ts-glass-media/-stage/-tab`: nada encontrado** (`grep -rn "glass-media\|glass-stage\|glass-tab"`). |
| Icon timing | existe: `UiIcons` / `TsIcon` (Components/Icons; no animated icon). **`AnimatedIconRule`, `TsAnimatedIcon`: nada encontrado.** |
| Celebration maths | **`ConfettiRule`, `CelebrateEffect`, `CelebrateRule`: nada encontrado.** Effect-folder precedent: `Ui/Effects/Comet/TsComet`. |
| Media kit rows | existe: `Media/Editor/MediaKitRows.cs` (`AppPrefix "app.design-system.media-kit."`; `[EditorRow]` per row; passive rows `general-rules`, `presentations`, `who-uses`). Index 1.2.12 (part `ap:media`, owner media): no `gestures` row yet. |
| Ref row | existe: kind `ref` rows (`app.design-system.motion.cues-ref`: `to`, `shows`, `part`, `help`). 1.2.11 `app.design-system.in-the-world` (owner wall, part `ap:world`, `WorldRows`). |

## Files
**Create** (under `TileStories/Assets/Framework/`):
- `Services/LookKit/FadeEdgeRule.cs` (pure, beside `Fade.cs`).
- `Services/Runtime/Rules/Gestures/GestureMap.cs` (pure table + names).
- `Services/Runtime/Rules/Motion/AnimatedIconRule.cs` (pure).
- `Services/Runtime/Rules/Effects/ConfettiRule.cs` (pure, seeded).
- Tests in `Services/Tests/EditMode/`: `FadeEdgeRuleTests`, `GestureMapTests`, `AnimatedIconRuleTests`, `ConfettiRuleTests`.
- `Media/Tests/EditMode/MediaGesturesRowTests.cs` (the 1.2.12 table is drawn from the map).

**Change:**
- `Services/Runtime/Rules/Cues/UiCueRule.cs`:
  - `Snapped = "snapped"`, `SnapHint = "snap_hint"` added to `Ids`.
  - `About`: Snapped = («Snapped», «a piece snaps into its place on the wall»); Snap hint = («Snap hint», «the guide's hint while placing a piece»).
  - `Find` falls back to the `UiCue.Defaults()` entry when the settings lack the id (MD-384; the header line says so).
- `Services/Runtime/Records/UiCueRecords.cs` `Defaults()`:
  - `new UiCue("snapped", "success", "reward", 0.6f)` (the soft chime = the existing reward chime at 60 %, a draft file; Q2);
  - `new UiCue("snap_hint", "selection", "none", 1f)` (MD-124: no sound).
- `Services/Editor/Design/POIEditorToolWindow.DesignSystem.cs` `DrawCuesSection`: stop adding a missing cue while drawing. Draw the default greyed. The first edit adds it (one Undo), so opening the Editor writes nothing (MD-384; the «nothing written until the author sets it» rule of U-MD1b).
- `Services/Runtime/Ui/Theme/Rules/GlassRule.cs`: `Tab = "--ts-glass-tab"` among the tokens the derived glass writes.
- `ThemeTableRule.cs:67-68`: `r.Set(GlassRule.Tab, glass.Css)` beside Over/Read.
- `GeneratedSheetSpec.cs`: the spec line + the `foreach` at ~311 includes Tab.
- `Theme.default.asset`: `--ts-glass-media` and `--ts-glass-stage` per style × mode (MD-385, through the Unity-ahead path the panel/sheet roles' non-Lab values use; if they come only from the Lab table, add them as `UnityAdds` with style selectors, as `unity_ahead_tokens.md` documents).
- `Services/Editor/Theme/ThemeTableImport.cs` `UnityAdds` (if that is the path) + `proj_guides/_4.2_TileStories_Lab/design_review/unity_ahead_tokens.md`: one row per token with its MD IDs.
- `Services/Editor/Design/GlassRows.cs`:
  - `MediaRow`, `StageRow`, `TabRow` (`app.design-system.looks.media-glass` / `.stage-glass` / `.tab-glass`) in `TokenOf` (Tab → read only: «the over glass, derived»).
  - Drawn after StackRow through the same `[EditorRow]` drawer (a style that draws no glass reads «Solid: <style> draws its own ground», as today).
- `Services/Tests/EditMode/GlassRoleGuardTests.cs`: `Roles` += media, stage, tab; `RawGlass` unchanged.
- `Media/Editor/MediaKitRows.cs`: `[EditorRow(AppPrefix + "gestures")]`, a read-only table generated from `GestureMap.Rows` (one foldout per surface, collapsed to its name; inside, gesture → action names). No hand-written list.
- `PoiEditor/EditorIndex.json` (authorised for this round; one writer; then `python proj_guides/_6.1_Editor_Index/render_index.py`):
  - 1.2.1 rows `app.design-system.looks.media-glass`, `.stage-glass`, `.tab-glass` (part `ap:look`, kind row, after `stacked-sheet-glass`, block `U-MD2a`).
    - help «The see-through behind media on the camera (40 %), the 3D stage (30 %), the button tab under a piece (the over glass, read only).» (one sentence per row, English ASCII);
    - data `D.app.glass.media` / `.stage` / `.tab`.
  - 1.2.12 row `app.design-system.media-kit.gestures` (kind `passive`, owner media, part `ap:media`).
    - help «Every gesture on every media surface and what it does, one table for the app (read only; the code's GestureMap).»
    - unity `GestureMap`.
  - 1.2.11 row `app.design-system.in-the-world.gestures` (kind `ref`, `to: app.design-system.media-kit`, `shows: GestureMap`, part `ap:world`).
    - help «Reference: the gestures on a piece in the world are 1.2.12 Media kit's.»
  - 1.4: no index change (the list grows from `UiCueRule.Ids`); its unity column names Snapped and Snap hint.
- `tools/notes.tsv`: a row for `Services/Runtime/Rules/Gestures` (ASCII).

## The engine (exact shapes)
- **`FadeEdgeRule`** (MD-382):
  - `enum FadeEdges {None=0, Start=1, End=2, Both=3}`.
  - `Edges(float scroll, float viewport, float content, float slack = 1f)`: Start when `scroll > slack`; End when `scroll + viewport < content - slack`.
  - `const float StripWidth = 28f` (26-30, MD-306). `Width(float own) => own > 0 ? own : StripWidth`.
  - `Ink(Color ground, FadeEdges edges, float length, float width, bool across) → FadeOptions`: the ground colour **at its own alpha** at the edge, clear inward (built with `FadeStop`s like `FadeOptions.Ramp`; a hard 0 at the far side). Never denser than the ground (alpha ≤ ground.a).
  - `AlphaAt(float x, float length, FadeEdges edges, float width) → float` (1 inside, linear to 0 at a fading edge): the content-alpha mask over glass or camera.
  - `ModeOver(bool overGlassOrCamera)` → Mask | Ink.
  - Header: «one fade owner: every scroller asks here; FadePainter draws Ink; Mask = per-child opacity (U-MD2b)».
- **`GestureMap`** (MD-383):
  - Keys:
    - surfaces `picture`, `then_now`, `video`, `audio`, `animation`, `model`, `panorama`, `grid`, `item_bar`, `world_piece`;
    - gestures `swipe`, `drag`, `drag_zoomed`, `pinch`, `double_tap`, `swipe_up`, `tap`, `tap_point`, `back`;
    - actions `next_item`, `zoom`, `zoom_toggle` (1× ↔ 2×), `move`, `move_then_next` (resist at the edge, then the next), `open_panel`, `slide_handle`, `turn`, `look`, `entry_view`, `columns`, `open_item`, `size`, `open_point`, `back_one_level`, `none`.
  - `Action(surface, gesture)` (`none` when not in the table), `Rows()` → (surface, gesture, action) in table order, and `Name(key)` (Editor names in English ASCII: «Photo», «Then and now», «Swipe», «Pinch», «Double tap», «Next item», «Zoom 1x / 2x», «Back one level»…).
  - The table, every row a test case:

    | surface | swipe | drag | drag_zoomed | pinch | double_tap | swipe_up | tap | tap_point | back |
    |---|---|---|---|---|---|---|---|---|---|
    | picture | next_item | – | move_then_next | zoom | zoom_toggle | open_panel | – | open_point | back_one_level |
    | then_now | – | slide_handle | move | zoom | zoom_toggle | open_panel | – | open_point | back_one_level |
    | video | next_item | – | – | zoom | – | open_panel | – | – | back_one_level |
    | audio | next_item | – | – | – | – | open_panel | – | – | back_one_level |
    | animation | next_item | – | – | zoom | – | open_panel | – | – | back_one_level |
    | model | – | turn | – | zoom | entry_view | – | – | open_point | back_one_level |
    | panorama | – | look | – | zoom | entry_view | – | – | open_point | back_one_level |
    | grid | – | – | – | columns | – | – | open_item | – | back_one_level |
    | item_bar | next_item | – | – | – | – | – | open_item | – | back_one_level |
    | world_piece | – | move | – | size | – | – | – | – | back_one_level |

  - «–» = `none`. Video and animation points are the MD17 study's (a moment, not a place): no row now; the study adds rows, never renames these.
- **`AnimatedIconRule`** (MD-386):
  - `struct AnimatedIcon {int Frames; float Cycle; int Loops; int Rest}`; `static readonly AnimatedIcon Animate = new(6, 0.9f, 2, 2)` (the 3rd frame, 0-based 2).
  - `FrameAt(float t, AnimatedIcon icon, bool reduceMotion)`: Reduce Motion → `Rest`; `t ≥ Cycle × Loops` → `Rest`; else `floor(t / Cycle × Frames) mod Frames`.
  - `Ends(icon) = Cycle × Loops`. On the wall and Compose (MD-341) get their definitions in U-MD2b (no guessed numbers now).
- **`ConfettiRule`** (MD-386), seeded (`System.Random(seed)`, no `UnityEngine.Random`):
  - `Burst(string look, int seed) → IReadOnlyList<Piece {x0, y0, vx, vy, spin, life, colourIndex}>`. `confetti_pop` = 34 pieces, life ≤ 1.2 s, colour index over the role colours (0..n-1, the skin maps them); `gold_seal` = 10 sparks, slow (|v| ≤ ¼ of the confetti's), life ≤ 1.0 s.
  - `At(Piece p, float t, float gravity) → (x, y, angle, alpha)`, with alpha 0 past life. Confetti feel gravity; sparks float (gravity × 0.1).
  - `SealStroke(float t) → 0..1` over 1.0 s (ease-out, `EffectCurveRule` if it has one; no copy).
  - `Pieces(look, reduceMotion)`: Reduce Motion → 0. `Duration(look)`: 1.0 / 1.2 s.
- **Glass values (MD-385):**
  - `--ts-glass-media`: Premium light 0.40 · dark 0.48 (tint = the style's glass tint). Bright light: 0.70 through the `ts-sun-bright` state (find how the sun state overrides tokens; if only the global `BrightFloor` exists, add the media role's own bright value there and report `[!]`). Playful: the style's solid frame face (copy how `--ts-glass-panel` is set for Balloons).
  - `--ts-glass-stage`: 0.30 in both styles and both modes (Q1).
  - `--ts-glass-tab`: derived = Over's value (Playful: what Balloons' panel role holds, its opaque face, MD-336).

## Data examples
- `design.json` saved before this round, `"cues": [{"id":"tap",...},{"id":"page",...}]` (6 entries):
  - `UiCueRule.Find(s, "snapped")` → the default entry (hap `success`);
  - `Decide(s, "snapped", sounds: false, vibration: true)` → haptic success, no sound;
  - the file is byte-identical after an Editor open + save.
- Fade: viewport 300, content 900, scroll 0 → End; scroll 300 → Both; scroll 600 → Start; content 300 → None.
  - `Ink(#F4EFE6 @ 0.82, End, 300, 28, across: true)` → alpha 0.82 at x = 300, 0 at x = 272, never above 0.82.
  - `AlphaAt(286, 300, End, 28)` = 0.5.
- Gestures: `Action("model", "swipe_up")` = `none`; `Action("grid", "pinch")` = `columns`; `Action("then_now", "swipe")` = `none`; `Action("world_piece", "pinch")` = `size`.
- Icon: `FrameAt(0.16, Animate, false)` = 1; `FrameAt(1.9, Animate, false)` = 2 (rest); `FrameAt(0.1, Animate, true)` = 2.

## Steps
1. **Rules** (FadeEdgeRule, GestureMap, AnimatedIconRule, ConfettiRule) + fixtures; compile; run them. **Planted break:** `Ink` writes alpha 1 at the edge (denser than the ground) → `FadeEdgeRuleTests` red; restore.
2. **Cues:** ids, About, Defaults, the `Find` fallback, and the Editor draw that writes nothing; `UiCueTests` + a new case for the saved-list file.
3. **Glass roles:** GlassRule Tab, ThemeTableRule, GeneratedSheetSpec, the asset values, the Unity-ahead rows, GlassRows rows, the guard roles; regenerate the theme sheet through the Editor's own path (never by hand).
4. **Index + Editor rows:** the index lines, `render_index.py`, the Gestures `[EditorRow]` and the ref row.
5. **Visual walk** (Editor only), then the filter run. Copy the XML.

## Visual walk (Editor; dark skin; default width and 620 pt; `visual-check`)
1. 1.2.1: are Media glass, Stage glass and Tab glass right after Stacked sheet glass? Do they show Premium light 40 %, dark 48 %, Stage 30 %, Tab read only «the over glass», and Playful «Solid: …»? [values read]
2. Editing Media glass to 0.42 changes the asset and the generated sheet only (diff shown), and one Undo restores both. [yes/no]
3. 1.2.12 › Gestures: one foldout per surface, named («Photo», «3D model»…), never keys; the 10 surfaces × their rows match the table above. [count = 10 surfaces, the rows]
4. 1.2.11 › Gestures: a reference row that opens 1.2.12. [yes/no]
5. 1.4: Snapped and Snap hint show with their «Played by» words. On a design.json saved before, they read greyed «default» and nothing is written until an edit. [yes/no]
6. At 620 pt: no clipped labels, the (i) column aligned, the table readable without horizontal scroll. [yes/no]

An ugly print blocks the commit.

## Tests (feature tier; EditMode only)
- **New:** `FadeEdgeRuleTests`, `GestureMapTests` (every table cell; every surface has `back`; `tap_point` only on picture/then_now/model/panorama; unknown → `none`; every key has a `Name`), `AnimatedIconRuleTests`, `ConfettiRuleTests` (34 / 10 pieces; lives; gravity; same seed = same burst; Reduce Motion = 0), `MediaGesturesRowTests`.
- **Changed:** `UiCueTests` (+ ids, defaults, the saved-list fallback, the Editor draw writes nothing), `GlassRuleTests` (Tab = Over), `GlassRowsTests` (three rows after Stacked; Playful solid), `GlassRoleGuardTests` (roles added; over still raw).
- **Guards / neighbours:** `RulePurityTests`, `EditorRowBindingTests`, `ThemeTokenGuardTests`, `ThemeParityTests` (the Unity-ahead adds), `LiteralGuardSpecTests`, `UiKitGuardTests`, `AssemblyLevelTests`, `TopStripRuleTests` (Fade untouched), `BrightLightRuleTests`, `EffectRoleRuleTests`.
- **No PlayMode this round.** The Live push into `MediaService.Settings` (carry-over) is proven by the next block with Play Mode.
- **Filter:** check each class's namespace on disk, then `test_names` = each as `TileStories.Editor.Tests.<Class>`. No CORE, no FULL.
- **Run rules:**
  - Heavy lock `%TEMP%/ts_heavy.lock`, ≥ 1.5 GB free.
  - Restart Unity if it has been up > 12 h.
  - Wait on the Editor log's `[TestRun] ended`.
  - Copy `TestResults.xml`.

## See first (contact sheets to save context)
- Doc final c («(a) Usado por 2+ clientes → um só componente») and d («Linhas da Média», the Gestures line).
- **R3:** `m6_thumbs_zoom` (strip ends fade), `m6_gest` (the gesture table's first form).
- **R4** «R4 · 3 · Gestos»: `m7_g_edge` (with zoom, at the edge goes on to the next).
- **R6:** `m9_icon_pl` / `m9_icon_yl` (the Animate icon's 6 frames), `m9_w_pl` / `m9_w_yl` / `m9_w_rm` (Gold seal · Confetti pop · Reduce Motion: count the pieces).
- **R5:** `m8_l_snap_pl` / `m8_l_snap_yl` (the snap cue moment).
- R7 `m10_i_band` + «R8 · 4 · A banda branca» (the fade audit: what the rule must forbid).
- **R1 §5:** `04_photo` (media glass 40 %).
- **Code:** every file in «What exists», plus `EffectCurveRule.cs`, `ThemeUssGenerator` (the regeneration path), `unity_ahead_tokens.md` (head).

## Out of scope (U-MD2b or later)
- **U-MD2b:** every component and look (TsField button, TsSegmented Compact, SubRowView well/keys + `AppComponentPicks` fields + rows, TsListRow expanded), the icons, `TsAnimatedIcon`, `TsPictureLink`, `TsCountdownPill`, `CelebrateEffect`, the `celebrate` role + `--ts-duration-celebrate` + 1.2.5 Celebration, `FadePainter` at the real ground and the Mask's Unity path, gallery prints, contrast ratios on camera pictures.
- **U-MD4:** `GridDensityRule`.
- **U-MD10:** firing Snapped / Snap hint.
- **The DC / App tab lane:** the MD-170 audit outside Media.
- **MD17:** links and points with a moment.

## Stop condition
Stop and report when any of these happens:
- The fixtures are green in the copied XML, the walk is all yes, and LivingRoom `Data/` + `app/design.json` are clean.
- A step does not compile: revert it and report.
- A guard goes red and needs a change outside these files: report it; do not widen.
- The asset's token path for a role is not the one assumed (Lab table vs Unity-ahead): pick the Unity-ahead path, report `[!]`, go on.

## Report
`round-close`, plus:
- the ID checklist;
- the GestureMap table as built (paste the `Rows()` dump);
- the glass values as built (role × style × mode);
- the cue entries;
- the index diff stat + the render output;
- the walk answers with print paths;
- the XML path;
- tokens used;
- learning notes.

Questions go in the report, each with your recommendation; then go on.
