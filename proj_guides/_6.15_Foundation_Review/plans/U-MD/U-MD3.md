# U-MD3 · App tab pages: one sheet, PageView in two places, item bar, button tab · L · engine now · skin after LY-MD
Shared rules + names + the traced address: `_README.md` §1-§5. Gate: engine open (doc final 12 Dec; one sheet decided by the developer on 12 Dec, media.md › Decisões). Skin = LY-MD validated. Depends on U-MD2 (Compact sizes, Field button, `--ts-glass-tab`, `FadeEdgeRule`). This block is APP A7 (page templates, one name `PageView`). It is the base of every page: Media, Animate, About, Stories, Games (MD-257), DC and the Guide's plan page (MD-243).

## Goal
- **One sheet.** `TsSheet` (App tab) owns the dock's head and height:
  - stops plus free height between 3 cm and half the screen;
  - the thin head with one row (filters, or page controls, or nothing);
  - the progress edge.
  - `SheetStopRule` moves down to Services.Ui, and the card's `PoiCardSheetView` becomes a `TsSheet` client.
- **One page engine.** `PageView` builds a template (Sheet page, Item page) from App tab parts, in two places (`PagePlace.Screen` · `PagePlace.World`), with the same head, rows and bar.
  - The Screen ‖ Wall switch sits in every page head (MD-278).
  - The card on the wall (`CardOnWallView`) grows into the World page host.
- **New kit parts:** the item bar (`TsItemBar`) and the button tab under a piece (`TsOrnament` + `OrnamentAnchorRule` + `CommandRowsRule`).

**Done =**
- **Prints:** the card at Peek / Half / Full / free height (card unchanged except where the decisions say); a test Sheet page with the thin head in its 3 states; a test Item page in Screen and World with the item bar and the button tab (1 and 2 rows). Premium light phone portrait first; × 4 looks after LY-MD.
- **Editor:** 1.2.8 + 1.2.4 + 4.3 rows, dark skin.
- **Fixtures** under Tests green in the copied XML.
- **The card's sheet scene fixtures stay green** (listed).

## Decisions (verbatim, ticked)
- [x] Dev 12 dez (media.md › Decisões): uma só folha — `TsSheet` (tab App) fica dona da cabeça e da altura; `SheetStopRule` desce para Services.Ui; o cartão (`PoiCardSheetView`) passa a cliente. Regra geral: reutilizar e melhorar os esqueletos que existem e fundir duplicados (moldura, pinça, reprodução, cartão na parede) · gate do U-MD3 aberto.
- [x] MD-59 · Botão Guia nas páginas de média = o Botão avatar CTA da tab App (DC-57/64); a flutuar = só o botão, sem a palavra «Guide»; o painel de descrição deixa-lhe espaço · pedido dele · MD2 r2 · → em parte substituída por MD-247 (o Botão Guia = 1.º da barra de itens)
- [x] MD-65 · Faixa de miniaturas: as pontas desvanecem quando há mais para os lados · pedido dele · MD2 r2
- [x] MD-82 · Páginas internas: o chevron da cabeça aponta para a esquerda (‹ = recuar), nunca ⌄ (minimizar o cartão) · pedido dele · MD2 r3
- [x] MD-95 · Todas as páginas de média são internas: ✕ à esquerda, ‹ à direita; ícone da parede na face normal; ⌄ só no cartão · rec. · MD7 · → em parte substituída por MD-226, MD-229 (cabeça ✕ · Screen ‖ Wall · ⌄ nas páginas-folha; o item sem ícone da parede)
- [x] MD-125 · Esqueletos globais: (a) Media page e Media gallery (1.2.8), Thumbnail strip com marcas de tipo, Try it com 3 fontes, TsShowFrame + TsDemoHand (alvo e Show me do encaixe), SnapAidRule + cue Snapped + frases do Azu, SubRowView como barra interior dos períodos; (b) uma galeria + uma página do item servem cartão, On tap, parede e tablet · rec. · MD8 · → em parte substituída por MD-244
- [x] MD-145 · Templates globais (revisão): Filter bar = variante do SubRowView na tab App (1.2.4), também para Explorar/Pesquisa; Animated icon = elemento da tab App (1.2.3); Celebration = efeito da tab App (1.2.5) para jogos, álbum e conquistas; Best of = look do bloco Gallery (4.3) · rec. · MD9
- [x] MD-164 · Esqueletos globais: «On the wall layout» do Page template Media page (1.2.8) sobre o world container; Ornament = elemento novo da tab App (1.2.4), também para o 3D no mundo e o lugar escolhido; doca = Sheet com o stop novo «Peek 3 cm»; List row ganha «expanded»; Well look da Sub-row · rec. · MD10 · → em parte substituída por MD-191, MD-226 (altura livre; Places)
- [x] MD-174 · Comandos na parede: os da peça num ornamento preso a ela (MD-158: 4 s, depois só o CTA); os do cartão na doca; nunca comandos essenciais no mundo (encolhem com a distância) · rec. · MD11 · → em parte substituída por MD-251, MD-267 (aba da peça; comandos da página na cabeça da doca)
- [x] MD-182 · Esqueletos globais: «Card on the wall» = template da tab App (1.2.8) sobre o world container, clientes = cada tipo de bloco (dão a sua peça e o texto); Filter field = modo novo do Field (1.2.4); Well look raised = omissão da Sub-row; regra do desvanecer (MD-170) no `FadePainter` da LookKit · rec. · MD11 · → em parte substituída por MD-226, MD-227 (Places Screen · World)
- [x] MD-191 · Altura livre: arrastar a pega muda a altura sem degraus entre 3 cm e meio ecrã; a doca lembra a altura de cada bloco durante a visita; tocar na pega alterna entre a altura do bloco e meio ecrã (HIG Sheets) · Editor 4.3 Blocks › cada tipo › Dock height (cm) · código `SheetStopRule` ganha um intervalo contínuo; `DockHeightRule` (puro: mín., máx., por bloco) · dados `card.json › dock.height_cm {about 4.5, media 3, stories 3.5, animate 5.5, games 3, guide 2}`; visitante (sessão) `dock.height[bloco]` · rec. · MD12 (comentários 6, 9)
- [x] MD-194 · Cada bloco decide o que vai à parede e a altura da doca: About 4,5 cm (herói encaixado + imagens que saem ao ler) · Media 3 cm (o item encaixado; doca = legenda + ‹ ›) · Stories 3,5 cm (cenas) · Animate 5,5 cm (a lista) · Games 3 cm · Guia/tour 2 cm (legenda) · Visit = só ecrã · Editor 4.3 › cada tipo › On the wall (MD-173) + Dock height · dados `card.blocks[i].on_wall?`, `card.blocks[i].dock_cm?` · rec. · MD12 (comentário 9)
- [x] MD-198 · O Guia na doca = o Botão avatar de sempre (DC-57/64), a 1.ª aba; sem abas (bloco único) flutua no canto de cima-esquerda da doca; o mesmo botão em todos os modos · Editor 4.6 Card Controls › The Guide button (nada novo) · rec. · MD12 (comentário 12) · → em parte substituída por MD-228, MD-247 (o 1.º da barra)
- [x] MD-203 · Esqueletos globais (tab App): «Dock page» (1.2.8) para todos os blocos e domínios; Ornament de canto (1.2.4); os 4 verbos do mundo (1.2.11 › Media in the world); Period keys (1.2.4 Sub-row); Segmented compacto; o Field-botão inteiro; «Lugar no mundo» e «Zona no mundo» (1.2.11, pais dos world containers) · rec. · MD12 · → em parte substituída por MD-244
- [x] MD-223 · Esqueletos globais (tab App): Ornament compacto (1.2.4), Picture link (1.2.4 Text link, novo), Off the wall (1.2.11), fila do On tap = as secções do cartão (2.7 lê 4.2); a fita da Media usa o Gallery/strip da Média · rec. · MD13 · → em parte substituída por MD-248, MD-251
- [x] MD-226 · Pares «página no ecrã ↔ página no mundo»: recomendado A «Uma página, dois lugares»: o mesmo modelo de página nos dois sítios, com a mesma cabeça (✕ · Screen ‖ Wall · ⌄), as mesmas linhas na mesma ordem (filtro, carrossel) e a mesma barra em baixo; só a média muda de sítio (moldura ↔ azulejos) e a folha desce. B = a doca própria da R10 (abas no topo da doca, fita, cápsula) e C = «a página sem a moldura» (as linhas todas na doca) = analisadas · Editor 1.2.8 Page templates › cada modelo › Places (Screen · World) · código `PageView` + `PagePlace {Screen, World}` (Services/Runtime/Ui/Screens) · rec. · MD14 (pedido principal dele)
- [x] MD-227 · Nomes: «Screen page» e «World page» no Editor, no código e nos docs (sim): substituem «On the wall mode», «Card on the wall» e «Lay it on the wall» como página; as palavras do visitante vêm de 8.2 Terms (por omissão o interruptor «Screen ‖ Wall»; um chafariz pode dizer «In place»); o encaixe (MD-121) passa a ser a chegada da World page; o jogo de pousar fica nos Jogos como «Put it in place» · rec. · MD14
- [x] MD-229 · Página do item no mundo: a mesma cabeça (sem o ícone da parede, nos dois lugares: um só botão = o «On the wall» da linha comum, muda MD-58/76 nas páginas do item), o carrossel no topo no mesmo sítio, a peça nos azulejos, as duas linhas do ecrã na borda de baixo da peça como duas cápsulas (esquerda = a linha do tipo, direita = a linha comum, a mesma ordem), o mesmo painel de descrição em baixo (espreita 210 pt), o Botão Guia a flutuar como no ecrã · muda MD-208/209 (cápsula só do tipo) e o item da MD-214 · código `WorldItemPage` = `MediaPage` com `PagePlace.World` + `TsOrnament` ×2 (`OrnamentAnchorRule` com lado) · rec. · MD14 (comentário c) · → em parte substituída por MD-247, MD-251 (barra de itens; aba de botões)
- [x] MD-247 · Barra de itens (comentário 1): recomendado A «a barra de itens em baixo», no lugar e com a altura da barra do cartão (66 pt): Botão Guia 1.º · miniaturas (o atual com aro) · «n of 12»; tocar/deslizar = item seguinte; na página do item substitui a barra do cartão (‹ na cabeça volta à lista e a barra do cartão volta); a mesma no ecrã e no mundo; B carrossel no topo (R11), C só ‹ n of 12 ›, D fita debaixo da média = analisadas · Editor 1.2.4 Components › Item bar (novo, = moldura da Nav bar) · 1.2.8 Page templates › Item page › Item bar (Bottom (default) · Top · Arrows only) · código `TsItemBar` (Services/Runtime/Ui/Components/Nav) + `ItemBarRule` (puro: itens, atual, janela visível) · dados nada novo (a lista = o conjunto da página); visitante (sessão) `item_at` · rec. · MD15 (comentário 1; muda MD-229 carrossel no topo)
- [x] MD-251 · Aba de botões (comentário 5): recomendado A: os botões ficam SEMPRE por baixo da borda de baixo da peça, numa aba `--ts-glass-over` com os cantos de cima retos e encostados à peça e os de baixo redondos (18), da largura da peça; grupo do tipo à esquerda, grupo comum à direita; não cabem numa linha → 2 linhas (a comum por baixo, à direita); linha do tempo EM CIMA da borda de baixo da peça (vídeo, áudio, animação); botões = os normais claros da tab App (`TsIconButton` Glass: face branca, glifo de tinta), 40 pt / 44 ao toque, Selecionado = face de acento, CTA = aro dourado; B cápsulas 2/3 abaixo da borda e C cápsulas por baixo com folga = analisadas · Editor 1.2.4 Components › Ornament › Placement (Tab under the piece (default) · Capsules 2/3 below · Capsules below) + Buttons (App buttons (default)) · código `TsOrnament` + `OrnamentPlacement.Tab`; `OrnamentAnchorRule` (encostado, largura = peça) · dados `design.json › theme.cells[ornament.placement]` · rec. · MD15 (comentário 5; muda MD-229 duas cápsulas e MD-232 discos de tinta)
- [x] MD-253 · Comandos numa linha quando cabem (comentário 7): na página do ecrã, linha do tipo + linha comum numa só linha (separador fino) se a largura chega (foto, 360); senão 2 linhas (tipo, depois comum à direita: vídeo, áudio, 3D, animação); a mesma regra na aba do mundo · código `CommandRowsRule` (puro: larguras → 1 ou 2 linhas), partilhado ecrã/mundo · Editor nada novo · rec. · MD15 (comentário 7)
- [x] MD-256 · A tocar no Animate (comentário 9): animação da parede = a barra de comandos fica EM CIMA da doca (a mesma aba invertida: cantos de cima redondos, linha do tempo na borda de cima; ❚❚ · ■ · Style | Compose · Full); animação de um item = a peça voa para o sítio e os MESMOS botões sobem da doca para a aba debaixo da peça (linha do tempo na borda da peça); a doca mantém a lista com a linha a tocar; no ecrã uma linha abre a página do item a tocar (MD-236 fica) = Animate ≈ página Media + página do item · código `TsOrnament` com âncora `DockTop` ou `PieceBottom` (`OrnamentAnchorRule`) · rec. · MD15 (comentário 9; muda MD-217 leitor na folha) · → em parte substituída por MD-267 (a parede a tocar = linha da cabeça)
- [x] MD-257 · As outras abas no mesmo esqueleto (comentário 10): cabeça igual · linha de filtros só com ≥ 2 tipos ou > 6 itens · lista/grelha · página do item (peça + aba de botões + painel + barra de itens) · comandos da página EM CIMA da doca no mundo (no ecrã na cabeça da secção) · Botão Guia 1.º na barra; About = um item (sem filtro; herói com a sua aba; Read along em cima da doca); Stories = lista simples no ecrã → página da história (cena na parede, capítulos na barra de itens); Games = lista com filtro → página do jogo (mira na parede, A hint · Skip em cima da doca, perguntas na barra de itens); Guide = o do domínio Guia (não redesenhado) · Editor 1.2.8 Page templates › Item page (novo: zonas cabeça · peça · comandos · painel · barra de itens), usado por Media, Animate, Stories, Games · rec. · MD15 (comentário 10) · → em parte substituída por MD-264, MD-266, MD-267
- [x] MD-264 · Cabeça fina da doca (comentário 2): zona da pega 12 pt (pega 36 × 4 pt a 4 pt do topo) + UMA linha de 40 pt (44 ao toque) + 8 pt = o conteúdo começa a 60 pt do topo da doca (R12: Media 103 pt, Animate 168 pt); sem placa nem caixa à volta da linha (os controlos assentam no vidro da doca); lados 16 pt; sem etiqueta «Media · 12» / «Animate · 5» (a barra do cartão já diz a aba; a contagem vai no Field-botão); sem linha (sem filtros nem comandos) = só a pega, conteúdo a 16 pt; o mesmo em Media, Animate, About, Stories, Games, no ecrã e no mundo · Editor 1.2.8 Page templates › Sheet page › Head (Thin (default) · Roomy) · 1.2.4 Components › Segmented e Field button › Size (Compact 40 pt, novo; o ✓ do selecionado escondido = a opção «Selected: thumb» que existe) · código `TsSheet` (existe, Components/Surfaces) ganha a cabeça fina (pega + uma linha) + `TsSegmented` (existe) tamanho Compact + `DockHeadRule` (puro: estado da página → FilterRow · PageControls · None) · dados `design.json › theme.cells[sheet.head]` · rec. · MD16 (comentário 2; muda MD-248/255 linha de filtros dentro de placa)
- [x] MD-266 · Read along dentro da doca (comentário 4): recomendado A: parado, a linha da cabeça do About = ▶ Read along · «2 min · 4 parts»; a tocar, a MESMA linha troca para ❚❚ · ■ · «Read along · 1 of 4» e o progresso corre na borda de cima da doca (3 pt, acento); ■ devolve a linha parada; nada em cima da doca; B no pé da doca (longe do início do texto, tapa a última linha) e C a pega vira o leitor (alvos de 32 pt, briga com o arrastar) = analisadas · Editor nada novo (4.3 › About › Read along fica) · código `TsSheet` cabeça no estado PageControls · rec. · MD16 (comentário 4; muda MD-257 «Read along em cima da doca»)
- [x] MD-267 · Regra da cabeça (comentário 4): comandos da PÁGINA (parede a tocar, leitura, história, jogo) vivem na linha da cabeça da doca, no lugar da linha de filtros enquanto tocam, com o progresso na borda de cima da doca; comandos da PEÇA na aba debaixo da peça (MD-251); nunca uma barra pousada em cima da doca; aplica-se a: animação da parede (❚❚ · ■ · Style · 0:14 / 0:40 · Compose · Full), Stories (❚❚ · ■ · «Chapter 1 of 4»; a cena com See through | Compose · Full), Games (A hint · Skip · «20 points»); no ecrã a mesma linha fica na cabeça da secção · código `OrnamentAnchorRule`: âncora `DockTop` sai → `DockHead` (a linha da cabeça do `TsSheet`); `PieceBottom` fica · rec. · MD16 (comentário 4; muda MD-256 barra em cima da doca e MD-257 A hint · Skip em cima da doca)
- [x] MD-272 · Página do item: a cabeça diz tipo · data («Photo · 1662»); a barra de itens conta a lista aberta («3 of 12», com filtro «2 of 5»); o nome do filtro só no Field-botão da galeria (sai o subtítulo «All · 1700 · 3 of 12» do MD-136) · rec. · MD-FINAL (conflito MD-136 ↔ MD-247)
- [x] MD-278 · O botão Ecrã ‖ Parede está sempre no cabeçalho de todas as páginas (galeria, item de cada tipo, Animate, About, Stories, Games); vários prints do doc final perderam-no — os prints de looks + formatos repõem-no · Dev 12 dez · dono tab App (cabeçalho de página)
- [x] MD-301 · Lugar da última aba: visitante (sessão) `place.last` (screen | world); uma aba abre no último lugar usado (MD-243) · rec. · U-MD packets (colheita R11) · U-MD3
- [x] MD-304 · Barra de itens com uma só casa: 1.2.8 Page templates › Item page › Item bar (`design.json › templates.item_page.item_bar`, Bottom por omissão); sai `item.item_bar` do `app/media.json` (doc final f) · rec. · U-MD packets (conflito MD-247 ↔ doc final f) · U-MD3
- [x] MD-309 · A linha da cabeça da doca troca (filtros ↔ comandos da página) com esvair cruzado de 200 ms · rec. · U-MD packets (colheita R13·0) · U-MD3
- [x] MD-310 · Página que recua: o ‹ desliza a página para a direita até à de baixo; o painel sobe/desce com mola curta; Reduzir movimento = corte · rec. · U-MD packets (colheita R4, efeitos) · U-MD3
- [x] MD-311 · Regra «reutilizar e fundir» (Dev 12 dez) aplicada aos duplicados do código: moldura = `TsMediaFrame` (o `MediaFrame` do cartão passa a cliente, DC-224, U-MD6); pinça = `PinchRule` (o `ZoomPanSurface`/`ZoomPanRule` leem-no, U-MD6); reprodução = `MediaService` (o `CardSoundRule` passa a `PlaybackRule` no U-MD1, os coordenadores entram no U-MD7); cartão na parede = o `CardOnWallView` cresce para anfitrião da World page (U-MD3); folha = `TsSheet` (U-MD3) · rec. · U-MD packets (Dev 12 dez) · U-MD1/U-MD3/U-MD6/U-MD7

### ID checklist
- **Applied here:**
  - MD-191 (free height; `DockHeightRule`; the handle tap toggles block height ↔ half).
  - MD-194 (per-block dock height + on_wall data and rows).
  - MD-226/227 (`PageView` + `PagePlace`; names «Screen page» / «World page»).
  - MD-247 (`TsItemBar` + `ItemBarRule`).
  - MD-251/253 (`TsOrnament` Tab + `CommandRowsRule`).
  - MD-256/267 (anchor `DockHead`; `DockTop` never exists).
  - MD-264 (thin head).
  - MD-266, head state `PageControls` only: the Read along content stays DC.
  - MD-272 (head «type · date»; the bar counts the open list).
  - MD-278 (the switch in every head).
  - MD-301, 304, 309, 310, 311 (card on the wall + one sheet).
- **Applied as a skeleton for clients, built later:** MD-257 (About / Stories / Games use the same templates in their domains); MD-125/145/164/182/203/223 (the remaining live parts: the Dock page = Sheet page, Ornament, Peek 3 cm. The other parts are U-MD2 / U-MD10 / U-MD11 / WC / OT, as listed in each line's «em parte substituída»).
- **Kept as is:**
  - MD-59/198: the Guide button = `TsAvatarButton` (DC-57/64), now the item bar's first item (MD-247) through `AvatarSlots` slot `bar`.
  - MD-65: the item bar's thumbnails fade by `FadeEdgeRule` (U-MD2).
  - MD-82: ‹ = back on internal pages; ⌄ only minimises the card.
- **N/A: superseded parts:** MD-95 (→ MD-226/229); MD-174 (→ MD-251/267).
- **[!] Conflict:** MD-229 «o item sem o ícone da parede» ↔ MD-278 (Dev 12 dez) «Ecrã ‖ Parede sempre no cabeçalho de todas as páginas (… item de cada tipo …)». The latest wins: the item head carries the switch. Whether the common row keeps its own «On the wall» follows LY-MD's line on «toggle = On the wall» (MD-28x, to cite when written).

## Depends on (built)
- `TsSheet` (`Services/Runtime/Ui/Components/Surfaces/TsSheet.cs`, 91 lines).
  - Today: stops peek/half/full, a head with close; used by `AppShell/Runtime/Main/MainScreenHost` and the component gallery.
- `SheetStopRule` (`Card/Runtime/Rules/Sheet/SheetStopRule.cs`, 92 lines).
  - Today: `Stop {Dismissed, Peek, Half, Full}`, `Stops`, `Compute`, `FullTopGap`, `CoversScreenTop`, `RevealsBlocks`, `OpenStop`, `Snap` (flick, dismiss below 0.6 × peek).
  - Card-only reads: `CardContainerSettings.HalfMaxRatioMin/Max`, `CardOptions.FullHeightCameraStrip`, `CardOptions.StopHalf`.
- `PoiCardSheetView` (`Card/Runtime/Sheet/Screen/PoiCardSheetView.cs`, 846 lines, `IBlockHost`).
  - Its own surface, drag and stops via SheetStopRule.
  - Card parts: hero piece, foot piece, takeover, full view, nav, `ShowOnWall`, `ShowHeaderAtPeek`.
- `CardBoxRule`, `TopStripRule` (Card/Runtime/Rules/Sheet/); `CardNavModel` + `NavBarView` (Card); `TsNavBar` (Services.Ui Nav/, `Look` shape/fill); `TsTopBar`.
- `CardOnWallView` (`Card/Runtime/OnWall/World/CardOnWallView.cs`): the card's blocks at 390 × 560 in a `WallPanelView` via `UiDocumentContent`, class "panel", opened by `PoiCardHost` as `CardFlowRule` says.
- WC (`Wall/Runtime/Panel/World/`, `Wall/Runtime/Rules/World/`): `WallPanelView`, `IWallPanelContent`, `UiDocumentContent`, `WorldLayer`, `WorldShowFrameRule` (projected corners).
- Services.Ui/Shared: `ScreenBandRule` (DC-289), `PinchRule`.
- DC pieces: `TsAvatarButton` + `AvatarSlots` (slots panel, float, bar, mini); `TsMini` / `IMiniFace` / `CardMiniFace`; `GuidePanelView` (MD-258: over the dock); `TsReadAlong` + `ReadAlongBandRule`.
- FX: `UiEffects.OpenFromOrigin` / `CloseToOrigin` / `Enter` / `Exit` and `EffectRoles.Page` (FX E2-E5 built).
- U-MD2 parts: TsSegmented compact, TsField button, `--ts-glass-tab`, `FadeEdgeRule`, `UiIcons` to-wall / to-screen.

## See first
Look source: «LY-MD prints when validated; until then the doc final + the round prints named». Rounds:
- **Doc final:**
  - b · «Páginas, painéis e blocos (par ecrã ↔ mundo, MD-226)»
  - c · «(b) Páginas e blocos que partilham um esqueleto»
  - best prints 5 `m15_it_wide_s` (item on screen: commands on one row, panel, item bar), 6 `m16_med_w` (thin head in the world), 9 `m15_it_wide_w` (button tab), 10 `m15_ani_item`, 11 `m16_wall_w` (page controls in the head row)
  - `m16_head`
- **R3** («R3 · 1 · O modelo comum da página de média»):
  - `m6_a_page`, `m6_a_stack` (the page stack)
  - `m6_l_up` / `m6_l_down` (panel up / down; ⌃ stays)
  - `m6_w_two` / `m6_w_portal` (① head = the page in place · ② commands = only the media on the tiles)
- **R4** («R4 · 1 · Cabeça e botões das páginas de média», «R4 · 2 · Os comandos comuns»):
  - `m7_h_photo`, `m7_h_video`, `m7_h_optB`
  - `m7_c_rows` (the common row in 5 kinds: same places), `m7_c_hide` (missing = hidden, the rest doesn't move), `m7_c_grey` / `m7_c_more` (rejected)
  - effects text: ‹ slides the page right, the panel moves with a short spring (MD-310)
- **R6** («R6 · 2 · A página do item · 5 configurações»): `m9_i_c1..c5` (C2 chosen), `m9_k_*` (each kind's row).
- **R7:**
  - `m10_i_c2` (C2 one plate), `m10_i_laid` (back from the wall: On the wall CTA + selected)
  - «R7 · 6 · ESTUDO FUNDO … 2.ª página do item na RA»: `m10_ar_rec`, `m10_ar_b..f`, `m10_ar_f1..f5` (ornament + dock)
- **R8** («R8 · 5 · ESTUDO FUNDO · o cartão inteiro na parede»): `m11_w_about` / `_yl` / `_pd`, `m11_w_media` / `_yl`, `m11_w_hero`, `m11_w_enter`, `m11_o_tablet` / `panels` / `rail` / `guide` / `tilt` (the rejected options: B tablet = today's `CardOnWallView` look).
- **R9** («R9 · 2 · A «Página em doca»», «Os estados da doca», «Cada bloco decide»):
  - `m12_d_rec` / `_yl` / `_pd`, `m12_d_scrolled`, `m12_d_height` (free height 3 cm → half screen)
  - `m12_d_playing`, `m12_d_paused`, `m12_d_media` / `_yl`, `m12_d_animate`, `m12_d_multi`
  - `m12_v_chev` / `toptabs` / `guidefloat` / `printer` / `mag` / `theatre` (options)
- **R10:** `m13_m_rest` (the R10 dock, B), `m13_m_item`, `m13_cap_board`, `m13_m_types` (capsules per kind, superseded by the tab), `m13_t_about` / `guide` / `stories` / `games`.
- **R11** («R11 · 1 · Os pares»; «R11 · 2 · Nomes»; «R11 · 4 · Todos os botões»):
  - `m14_gal_s` / `m14_gal_w` / `m14_gal_c`
  - `m14_it_wide_s` / `_w`, `m14_it_c`
  - `m14_it_video_s` / `_w`, `m14_it_audio_s` / `_w`, `m14_it_then_s` / `_w`, `m14_it_m3d_s` / `_w`, `m14_it_pano_s` / `_w`, `m14_it_anim_s` / `_w`
  - `m14_abt_s` / `_w`, `m14_sto_s` / `_w`, `m14_gam_s` / `_w`, `m14_gui_s` / `_w` / `_run`
  - `m14_flow`
- **R12** («R12 · 0», «Tabela de consistência», «R12 · 1 · A página do item», «R12 · 3 · … a aba de botões», «R12 · 5 · As outras abas»):
  - `m15_it_wide_s` / `_w`, `m15_it_video_s` / `_w`, `m15_it_m3d_s`, `m15_it_anim_s` / `_w`
  - `m15_ibar_c_s` / `m15_ibar_c_w` / `m15_ibar_d_s` (item bar options) and `m14_it_wide_s` (B «No topo»)
  - `m15_cap_photo` / `m15_cap_video` (the tab A vs B, C)
  - `m15_abt_w`, `m15_sto_s` / `_w`, `m15_gam_s` / `_w`
  - `m15_gui_a` / `m15_gui_show` / `m15_gui_b` / `m15_gui_c` (the guide panel over the dock: DC's `GuidePanelView`)
  - `m15_low_440` / `_300` / `_c` / `_cf` (the dock's height drives the grid: U-MD4; here only the height)
- **R13** («R13 · 0 · A cabeça fina da doca»; «R13 · 2 · Read along dentro da doca»; «A mesma regra nas outras barras»; «Tabela de consistência · atualizada»):
  - `m16_head`, `m16_med_w`
  - `m16_abt_idle` / `m16_abt_w` / `m16_abt_b` / `m16_abt_c`
  - `m16_wall_w`, `m16_sto_w`, `m16_gam_w`, `m16_ani_w`
- **MD4:** `01_place_half`, `03_place_tablet` (60 % panel, MD-33: skin after LY-MD), `04_place_wall`.

## Unity today
- **Exists, change (one sheet, Dev 12 Dec):**
  - `SheetStopRule` → `Services/Runtime/Ui/Components/Surfaces/SheetStopRule.cs` (namespace TileStories.Services, pure).
    - Moves: `Stop`, `Stops`, `Compute(available, peek, halfRatio, fullTopGap)` (the ratio arrives clamped), `CoversScreenTop`, `RevealsBlocks`, `Snap`.
    - New: `SnapFree(stops, height, velocity, available, free)`. With free height on, a slow release rests where it is between the 3 cm floor and half; a flick still snaps.
    - The three Card-option reads stay in Card as `Card/Runtime/Rules/Sheet/CardSheetOptions.cs`: `OpenStop(string)`, `FullTopGap(string, float)`, `HalfRatio(CardContainerSettings)`.
    - Every caller is updated: `PoiCardSheetView`, `PreviewBlockView`, `CardConfigData`, `CardChromeRule`, `NavBackRule`, `CardOnWallView`, `MainScreenHost`, `AppScreensHost`, the Card Dev harnesses. Tests that name it move their `using`.
  - `TsSheet` grows into the dock:
    - stops + `FreeHeight` (`DockHeightRule`);
    - `Peek3cm`, a stop at 3 cm (MD-164);
    - handle zone 12 pt (handle 36 × 4 pt, 4 pt from the top) + ONE head row of 40 pt (44 hit) + 8 pt, so the content starts 60 pt from the top; no plate or box round the row; sides 16 pt. Head `Thin` (default) · `Roomy`. No row = handle only, content at 16 pt (MD-264);
    - `HeadState {FilterRow, PageControls, None}` from `DockHeadRule`, with a 200 ms cross-fade between rows (MD-309);
    - a progress edge (3 pt accent on the top edge, MD-266/267);
    - handle tap = toggle block height ↔ half (MD-191);
    - `HeightCm(block)` remembered per block for the visit (V `dock.height[block]`);
    - events `StopChanged`, `HeightChanged` (the grid listens in U-MD4).
  - `PoiCardSheetView` becomes a `TsSheet` client. Its surface, drag, stops and head chrome come from `TsSheet`. The card keeps what is the card's: hero piece, foot piece, takeover, full view, nav, show-on-wall, the peek header (`ShowHeaderAtPeek`). Today's looks and numbers stay unless a decision changes them; its prints are compared before and after.
  - `CardOnWallView` grows into the World page host (MD-311).
    - It holds a `PageView` in `PagePlace.World` as its `UiDocumentContent`: the same `WallPanelView`, class, line and size as today.
    - The card's blocks become the About page's content once DC adopts the template; until then the host shows today's blocks inside the page frame.
    - No second «card on the wall» view.
- **New** (nada encontrado: `class PageView|PageTemplateView|PagePlace|DockHeadRule|DockHeightRule|TsItemBar|ItemBarRule|TsOrnament|OrnamentAnchorRule|CommandRowsRule|AppTemplatePicks` under `Framework/**`; no folder `Components/Ornament`):
  - `Services/Runtime/Ui/Screens/PagePlace.cs`: `enum PagePlace { Screen, World }`.
  - `Services/Runtime/Ui/Screens/PageView.cs` (C#, no UXML, FX decision 2):
    - zones head · row · stage · rows · words · bar (MD-244 «1.2.8 geral»);
    - `PageTemplate` declarations in code: `SheetPage` (head + one row + content, on `TsSheet`); `ItemPage` (head · piece · commands · panel · item bar, MD-257);
    - `Place` and `SetPlace(PagePlace)`: the same head, rows and bar; in Screen the piece sits in the page's stage frame, in World the stage leaves (the piece goes to the wall, U-MD10) and the page sits in the dock.
    - The head:
      - Sheet pages: ✕ · title · Screen ‖ Wall · ⌄;
      - Item page: ‹ (back to the list; the card bar returns) · «type · date» (MD-272) · Screen ‖ Wall · ✕;
      - the switch is always there (MD-278); its words come from 8.2 Terms (default «Screen ‖ Wall», MD-227).
    - `Open(origin)` = `UiEffects.OpenFromOrigin` (MD-273); `Back()` = slide right to the page below (MD-310); Reduce Motion = cut.
    - Clients hand content; the engine never draws media pieces (MD-28).
  - `Services/Runtime/Ui/Components/Surfaces/DockHeadRule.cs` (pure): `(hasFilters ≥ 2 kinds or > 6 items, pagePlaying, tight) → FilterRow | PageControls | None`. The page's controls (wall playing, read along, story, game) replace the filter row while they play, with progress on the top edge; never a bar sitting on the dock (MD-267).
  - `Services/Runtime/Ui/Components/Surfaces/DockHeightRule.cs` (pure):
    - `Clamp(cm, availablePt)`: min 3 cm, max half the screen;
    - `PtPerCm = 160 / 2.54` (panel units are dp, `AppFormatHost`);
    - `DefaultCm(block, fallback)`;
    - `Toggle(current, blockCm, half)`.
  - `Services/Runtime/Ui/Components/Nav/TsItemBar.cs` (MD-247, 272):
    - at the bottom, in the card bar's place and height (66 pt), in the Navigation bar's frame (`TsNavBar.Look`, reused);
    - items: the Guide button first (`TsAvatarButton`, `AvatarSlots` slot `bar`) · thumbnails (the current with a ring; marks given by the client, e.g. `CarouselRule.Mark`) · «n of N» (counts the open list, «2 of 5» with a filter);
    - tap or swipe = next;
    - in the item page it replaces the card bar; the same in Screen and World;
    - ends fade by `FadeEdgeRule`.
  - `Services/Runtime/Ui/Components/Nav/ItemBarRule.cs` (pure): `(items, current, widthPt) → visible window, counter text keys`.
  - `Services/Runtime/Ui/Components/Ornament/TsOrnament.cs` (MD-251):
    - a tab `--ts-glass-tab` ALWAYS under the piece's bottom edge: top corners square and touching the piece, bottom corners 18, the piece's width;
    - the kind group at the left, the common group at the right; when they don't fit, 2 rows (the common row below, at the right);
    - the timeline sits ON the piece's bottom edge (video, audio, animation);
    - buttons = `TsIconButton` glass (white face, ink glyph), 40 pt / 44 hit; Selected = accent face; CTA = gold ring (4 states, `ButtonStateRule`);
    - `Placement` `tab` (default) · `capsules_two_thirds` · `capsules_below` (`AppComponentPicks.ornamentPlacement`).
  - `Services/Runtime/Ui/Components/Ornament/OrnamentAnchorRule.cs` (pure):
    - anchors `PieceBottom` (screen rect or the world piece's projected quad from `WorldShowFrameRule`) and `DockHead` (the `TsSheet` head row; `DockTop` never exists, MD-267) → the tab rect, kept inside the `ScreenBandRule` band;
    - the wall-animation case (MD-256): the same buttons move from the dock head to the piece's tab.
  - `Services/Runtime/Ui/Components/Ornament/CommandRowsRule.cs` (pure, MD-253):
    - `(kindWidths[], commonWidths[], width) → 1 or 2 rows`, shared by Screen (one row when it fits: photo, 360; else 2: video, audio, 3D, animation) and World;
    - the common row's fixed order Animate · Compose · On the wall · Full, right-aligned, info at the left, missing = hidden and the rest doesn't move (MD-98 live part, MD-230/254).
  - `Services/Runtime/Data/AppDesignSettings.cs`: `AppTemplatePicks templates {sheet_page {head = "thin"}, item_page {item_bar = "bottom"}}` (MD-304) + `AppComponentPicks.ornamentPlacement = "tab"`.
  - Card data (`Card/Runtime/Data/CardConfigData.cs`):
    - `card.json › dock {height_cm {about 4.5, media 3, stories 3.5, animate 5.5, games 3, guide 2}}` (MD-191);
    - `card.blocks[i].dock_cm?`, `card.blocks[i].on_wall?` (MD-194; Visit = screen only).

## Data
- **F:** head 12/40/8, sides 16; 3 cm floor; half-screen max; item bar 66 pt; tab corners 18, buttons 40/44; cross-fade 200 ms; `PtPerCm`.
- **A:**
  - `app/design.json › templates` (sheet head, item bar) and `components.ornamentPlacement`;
  - `card.json › dock.height_cm`, `blocks[i].dock_cm`, `blocks[i].on_wall` (Card's file, the dock's client data).
- **P:** none.
- **V** (session): `dock.height[block]`, `item_at`, `place.last` (screen | world, MD-301: a tab opens in the last place used, MD-243).

## Editor
- **1.2.8 Page templates:**
  - «Sheet page» foldout: Head (Thin default · Roomy, `field: app.design:templates.sheet_page.head`); zones (read only); Places (Screen · World, read only).
  - «Item page» foldout: zones head · piece · commands · panel · item bar (read only); Item bar (Bottom default · Top · Arrows only, `templates.item_page.item_bar`); Places.
  - «Help for the visitor» = U-MD14.
  - Fix the node's unity column (README §4).
- **1.2.4 Components:**
  - «Item bar» (new, read only + ▶; frame = the Navigation bar's);
  - «Ornament» (new: Placement Tab under the piece default · Capsules 2/3 below · Capsules below, `components.ornamentPlacement`; Buttons = App buttons, read only);
  - «Sheet» › Free height (read only: 3 cm to half screen) + Peek 3 cm.
- **4.3 Blocks › each type:** «Dock height (cm)» (`field: card:blocks[i].dock_cm`, range 2-10, empty = `dock.height_cm[type]`) and «On the wall» (`blocks[i].on_wall`, the block's own pieces; Visit: screen only, read only). The defaults table «Dock height by block» sits on 4.3's head (`card:dock.height_cm`).
- **Index change:** the rows above (ids `app.design-system.templates.sheet-page`, `.sheet-page-head`, `.item-page`, `.item-page-item-bar`; `app.design-system.ui-components.item-bar`, `.ornament`, `.ornament-placement`, `.sheet-free-height`; `card.blocks.dock-height`, `card.blocks.on-the-wall`, `card.blocks.dock-height-defaults`); the 1.2.8 unity column; counts and EDITOR_INDEX.md.

## Steps
1. **Engine A, the move:** `SheetStopRule` down to Services.Ui + `CardSheetOptions` in Card; every caller updated. Card EditMode and the card sheet scene fixtures stay green before anything else changes.
2. **Engine B:** `DockHeadRule`, `DockHeightRule`, `ItemBarRule`, `OrnamentAnchorRule`, `CommandRowsRule` + tests; `AppTemplatePicks`; card dock data; Editor rows.
3. **Engine C:** `PageView` + `PagePlace` + the two template declarations + tests (zones, place switch keeps state).
4. **Skin A:** `TsSheet` dock (free height, Peek 3 cm, thin head, head states, progress edge) in the gallery; then `PoiCardSheetView` on `TsSheet`, with before/after prints of the card at Peek / Half / Full / Formats.
5. **Skin B:** `TsItemBar`, `TsOrnament` (Tab; capsule options) in the gallery; a test Item page in Screen.
6. **Skin C:** `CardOnWallView` hosts `PageView` World; the test Item page in World (dock + a test piece in a `WallPanelView`); the Screen ‖ Wall switch.
7. **Visual walk**, then tests.

## Visual walk
1. **Card before/after the merge** at Peek, Half, Full, landscape side sheet and tablet: are the prints identical except the decided head? [diff per print]
2. **Free height:** does dragging the handle rest anywhere between 3 cm and half (measured in cm through `PtPerCm`)? Does a flick snap? Does a handle tap toggle block height ↔ half? [measured]
3. **Thin head:** handle 36 × 4 at 4 pt, row 40 pt, content at 60 pt; no plate behind the row; sides 16. No row = content at 16 pt. [measured]
4. **Head states:** filter row ↔ page controls cross-fade 200 ms; the progress edge 3 pt accent on the top edge while playing. [frames]
5. **Item bar:** 66 pt, the Guide button first, the current thumb ringed, «3 of 12» / «2 of 5» with a filter; the card bar returns after ‹. [yes/no]
6. **Button tab:** square top corners touching the piece, 18 pt bottom corners, the piece's width; 1 row (photo) vs 2 rows (video) as `CommandRowsRule` says; the timeline on the piece's edge. [measured]
7. **Screen ‖ Wall** in every head (gallery, item, test About): the same head, rows and bar in both places; the item keeps its state; `place.last` is respected on the next open. [yes/no ×3]
8. **World:** the page in the dock, the test piece in a `WallPanelView` with the tab under it at 1 m and 2 m (the tab stays in the band). [prints]
9. **Motion:** opens from the tapped origin; ‹ slides right; Reduce Motion cuts. [strips]
10. **Editor rows** (dark skin, default + 620 pt) change the gallery / test page at once. [yes/no per row]

## Tests (feature tier)
- **EditMode, new:**
  - `SheetStopRuleTests` (moved cases + `SnapFree`).
  - `DockHeadRuleTests`, `DockHeightRuleTests` (floor, half, toggle, defaults per block).
  - `ItemBarRuleTests` (window, counter with and without a filter).
  - `OrnamentAnchorRuleTests` (screen rect; projected quad; band clamp; DockHead).
  - `CommandRowsRuleTests` (1 vs 2 rows by width; order; missing = hidden, no shift).
  - `PageViewTemplateTests` (zones per template; `SetPlace` keeps head, rows, bar and item).
- **EditMode, changed:** `CardBoxRuleTests`, `CardChromeRuleTests`, `NavBackRuleTests`, `PageChromeSheetTests`, `SectionSheetRuleTests` (namespace / using of the moved rule only).
- **PlayMode, new:**
  - `DockSheetSceneTests` (real drags: free height, flick, handle tap, Peek 3 cm; head states).
  - `PageViewPlacesSceneTests` (a test Item page: the switch moves Screen ↔ World with the same head, rows and bar; the item bar by a real tap; the tab 1/2 rows; `place.last`).
- **PlayMode, kept green** (the merge's guard): `PoiCardSheetDragSceneTests`, `SectionSheetSceneTests`, `PoiCardFullHeightSceneTests`, `CardTopFormatsSceneTests`, `FormatsSceneTests`, `PoiCardLayoutSceneTests`, `PoiCardSceneTests`, `PoiCardNavBarSceneTests`, `WallPanelSceneTests`, `OpenFromOriginSceneTests`, `GuidePanelPlacesTests`, `MiniSceneTests`.
- **Guards:** `AssemblyLevelTests` (Services.Ui references neither Card nor Data), `UiKitGuardTests`, `LiteralGuardSpecTests`, `RulePurityTests`, `GlassRoleGuardTests`, `EditorRowBindingTests`, `CompositionRootGuardTests`.
- **Planted break, seen red once:** `CommandRowsRule` shifts the common row when a button is missing → `CommandRowsRuleTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.SheetStopRuleTests","TileStories.Editor.Tests.DockHeadRuleTests","TileStories.Editor.Tests.DockHeightRuleTests","TileStories.Editor.Tests.ItemBarRuleTests","TileStories.Editor.Tests.OrnamentAnchorRuleTests","TileStories.Editor.Tests.CommandRowsRuleTests","TileStories.Editor.Tests.PageViewTemplateTests","TileStories.Editor.Tests.CardBoxRuleTests","TileStories.Editor.Tests.CardChromeRuleTests","TileStories.Editor.Tests.NavBackRuleTests","TileStories.Editor.Tests.PageChromeSheetTests","TileStories.Editor.Tests.SectionSheetRuleTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.UiKitGuardTests","TileStories.Editor.Tests.LiteralGuardSpecTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.GlassRoleGuardTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.CompositionRootGuardTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.DockSheetSceneTests","TileStories.Tests.PageViewPlacesSceneTests","TileStories.Tests.PoiCardSheetDragSceneTests","TileStories.Tests.SectionSheetSceneTests","TileStories.Tests.PoiCardFullHeightSceneTests","TileStories.Tests.CardTopFormatsSceneTests","TileStories.Tests.FormatsSceneTests","TileStories.Tests.PoiCardLayoutSceneTests","TileStories.Tests.PoiCardSceneTests","TileStories.Tests.PoiCardNavBarSceneTests","TileStories.Tests.WallPanelSceneTests","TileStories.Tests.OpenFromOriginSceneTests","TileStories.Tests.GuidePanelPlacesTests","TileStories.Tests.MiniSceneTests"]`
  - The kept-green list is long because the card sheet is the most-used surface. Run it in parts of ≤ 15 min under the heavy lock, alone.

## Risks / traps
- **The merge is the risk.** `PoiCardSheetView` is 846 lines and about 60 fixtures touch the sheet. Step 1 (the pure move) must land green before the surface moves, and the surface moves behind before/after prints. No behaviour change is hidden in the move.
- `SheetStopRule` in Services.Ui must not read Card or Data (Services.Ui is level 2, Data is 3): the option reads stay in `CardSheetOptions`.
- Only one dock: the card's sheet in the World place is the dock (MD-228: the card bar is the page bar in the world). Never a second sheet for Media pages.
- `PageView` never draws media pieces: clients hand content (MD-28). The Media pages themselves are U-MD4+.
- The Guide panel over the dock is DC's `GuidePanelView` (MD-258). Its maximum height in the world and the Mini's seat on the dock's top edge are the DC round (MD-260, U-MD15): not here.
- Words (head titles, «n of N», «Screen ‖ Wall») come from 8.2 Terms / words files, never literals.

## Out of scope
- The gallery, filters and grid (U-MD4).
- The item page's media and panel (U-MD6+).
- The world piece's arrival, verbs and snap (U-MD10).
- About / Stories / Games adopting the templates (DC / Stories / Games).
- The DC adaptation list (U-MD15).
- Help for the visitor (U-MD14).
- The tablet 60 % panel look (MD-33, after LY-MD).

## Report
round-close + ID checklist + visual-walk table + before/after card prints + prints `TestEvidence/U-MD3/` + XML + the `PageView` template table as built (template → zones → parts).

## LY-MD notes
- MD-278: every head shows the switch; compare with the LY-MD prints, which restore it where the doc final's prints lost it.

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- New lines here: MD-342 (buttons of the dock's lists and sections right-aligned), MD-337 (the filter row sticks flush to the main bar: the `TsSheet` head and the card's compact strip share the edge, no gap) as the page template's rule; MD-335/336 for the skin.

## Update 12 Dec (2) · Média lead
- Split (MD-398): **U-MD3a** engine = `U-MD3a_go.md` (SheetStopRule to Services.Ui + CardSheetOptions, SnapFree, DockHeightRule, DockHeadRule, PagePlaceRule, dock data by family, 4.3 row, Live push proof); **U-MD3b** = the rest of this packet after LY-MD 2b validation.
- MD-387 (commons in a right-hand bar with the item bar frame, kind commands loose above) changes `TsOrnament` / `CommandRowsRule` / `OrnamentAnchorRule`: re-plan them in U-MD3b from the validated LY-MD 2b prints.
- Dock heights are by block family (MD-399); a block's own Dock height and On the wall rows are 3.3.6 (U-MD3b), not 4.3.

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-10, md-15, md-18 (AP ap-04), md-28. Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).

## Update 13 Dec · MD-L2 (binding over this packet)
- The item-page part of 3b (`PageView` from `TakeoverView`, `TsItemBar`, Panel bar head form, Chevron, Coming soon, Point marker) moved to **U-MD6b part 1** (`U-MD6b_go.md`, MD-570). U-MD3b keeps the sheet page, the dock, the `TsSheet` thin head, the world place and `TsOrnament`, and builds on `PageView`.

## Update 14 Dec · MD-L3 (binding over this packet)
- Go-plan: `U-MD3b_go.md`. Skin gate = MD-565 (MD-598). `TsOrnament`, `OrnamentAnchorRule`, `CommandRowsRule` and the World host move to U-MD10 (MD-599). U-MD3b = the card on `TsSheet`, the dock parts, the Sheet page, the 3.3.6 block rows. Runs after U-MD2b (MD-606).
