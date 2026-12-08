# Cartão na parede + Mini + world container (WP)
Limites: o tablet (o cartão do telemóvel como painel no mundo), o Mini (folha minimizada e faixa de controlos do tablet) e as regras do mundo que o tablet e o On tap usam (classes, tamanho, virar, faixa, escada, solver, linha única, esconder sob controlos). O conteúdo do On tap → `ontap.md`; Azu e voz → `guide-voice.md`; marcadores/etiquetas/LOD → `wall-markers.md`; cartão no ecrã → `card.md`; painel do guia, botão RA → `ar-screen.md`.
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`. `DEC:n` = linha n do DECISIONS.md em c6a687c.

## Decisões
### Tablet (o cartão na parede)
- [ ] WP-01 · O tablet = o cartão do telemóvel inteiro (390 px de desenho) escalado como imagem, no contentor do mundo; texto M fixo; só a largura muda as linhas · ✅ V1f2/V1f3/V1f4 · DEC:159 · world/card-wall.js
- [ ] WP-02 · Pele só do estilo: Premium borda fina de vidro denso; Playful moldura desenhada à mão (fita ligada por omissão, → ST); preso ao marcador por uma linha (→ WP-45) · ✅ V1f4 · V1f2; DEC:160 · world/card-wall.css
- [ ] WP-03 · Aresta Premium: 1 px de vidro denso + aro + luz no topo + sombra (≤ 3 px visíveis, sem margem branca) · Dev V7f2 ✅ · V7d3; DEC:348 · world/card-wall.css
- [ ] WP-04 · Sem cabeçalho, sem barra do cartão, sem botões, sem pega; imagem do herói até à borda (sem margem), nos dois estilos · Dev V1f3 ✅ V1f4 · DEC:161 · world/card-wall.js
- [ ] WP-05 · Sem barra de secções na parede: o tablet rola pelos blocos; secções = tocar no lugar (Mini) → ecrã · ✅ V1f3 §1 D · DEC:163 · world/card-wall.js
- [ ] WP-06 · Gestos: pinça = tamanho, arrastar (dois dedos/rato) = mover, um dedo rola, duplo toque repõe; depois de mexer só «Back to its place» no Mini (WP-28) · ✅ V1f3 §2 · V7f2; DEC:164 · world/wall-panel.js wpGestures
- [ ] WP-07 · Andar pelo cartão como no telemóvel (scroll), sem tamanho de ecrã por bloco · Dev V1f3 ✅ · DEC:166 · world/card-wall.js
- [ ] WP-08 · Página do tablet com 560 px de altura de desenho; o cartão rola dentro; esconde-se só quando um controlo lhe tapa o meio · rec. · V7f2; DEC:333 · world/card-wall.js
- [ ] WP-09 · Com o guia: o tablet rola até ao bloco contado; frase acesa no bloco só quando o passo lê o texto do bloco (2 de 12); a legenda está sempre no Mini · ✅ V1f3 §4 · V1f4; DEC:165 · world/card-wall.js
- [ ] WP-10 · Linha de história contada (r:) no tablet: palavras sob a abertura do bloco História, frase acesa (substituto do Lab); no Unity o toque abre a página da história · Dev V7f2 ✅ · V7f2, V7d3; DEC:334; DEC:349 · world/card-wall.js
- [ ] WP-11 · Nó 4.9 «On the wall» antes do 4.8 Test: que blocos o tablet mostra (filtro `tags.imp` = Tells/Profundidade do visitante); dentro, «In the world» com «Its line» (→ WP-35) · rec. · V7f2, V1f4; DEC:335 · world/card-wall.js
- [ ] WP-12 · Dados do 4.9: `D.card.onWall.world` no Lab (objeto que já existia); Unity `card.json › onTheWall.world` · rec. (pergunta) · V9L2; DEC:366 · world/card-wall.js
- [ ] WP-13 · Linha do tablet: chips e nomes de modelos que ela cruza escondem-se; nomes da parede afastam-se dela (a escada) · rec. · V7d3; DEC:347 · world/card-wall.js
- [ ] WP-14 · Onde abre uma história: Na parede (o Sobre/Story do On tap), nunca no toque do próprio marcador com a câmara desligada; Editor 7.2 › In the world · rec. · card-wall.js · world/card-wall.js
- [ ] WP-15 · Tablet sem pausa, −10 s nem anterior/seguinte: ficam no Mini · ✅ V1f3/V1f4 · DEC:302 · —
- [ ] WP-16 · Imagem do herói até à borda: construída na V7f2 · ✅ · DEC:298 · world/card-wall.js

### Mini (folha minimizada; é também a faixa de controlos do tablet)
- [ ] WP-17 · Mini fica NO LUGAR da barra principal por omissão; X fecha e a barra volta; «por cima da barra» = opção do Editor · Dev ✅ V1f2/V1f4 · DEC:129 · card/mini-player.js
- [ ] WP-18 · Um só Mini com duas faces (cartão e guia); o dock deixa de ter Mini de parede; o mini leitor da L2c funde-se nele · Dev V1f ✅ · V1f2; DEC:130 · card/mini-player.js
- [ ] WP-19 · Uma só folha de minimizar: a do cartão, com ou sem guia a falar; a legenda é a linha de baixo; sem «Azu is telling…» · Dev V1f ✅ · V1f2; DEC:238 · card/mini-player.js
- [ ] WP-20 · Linha 1: X · foto+nome (toque = abre no ecrã) · cápsula + −10 s à direita do título, longe do X (só com o guia) · «pôr na parede» (minimizado) ou ⌄ (na parede) · Dev V1f2 ✅ V1f4 · DEC:131 · card/mini-player.js
- [ ] WP-21 · Linha 2: legenda ao vivo (2 linhas, largura toda, margens pequenas) só quando o guia fala; sem legendas, a linha do lugar; ⌃ sai da cara do guia · Dev V1f2 ✅ · DEC:132 · card/mini-player.js
- [ ] WP-22 · Cápsula do guia = um componente (cara do Azu, onda ao falar, anel = progresso da visita, toque = pausa/continuar, −10 s), no Mini ou no botão IA · rec. ✅ V1f4 · V1f2; DEC:133 · guide/ (capsule)
- [ ] WP-23 · Opção «por cima da barra»: a cápsula vive no botão IA; −10 s e legenda ficam no Mini; o botão IA mantém o anel durante a visita · ✅ V1f4 · V1f2; DEC:134 · card/mini-player.js
- [ ] WP-24 · X com o guia a falar → folha pequena «Stop the visit?» [Continue the visit] [Stop], sem bloquear o ecrã; guia calado → fecha logo; aviso de 5 s = opção; `D.guide.stopUndo` = «Ask first» · Dev V1f ✅ · V1f2/V1f4; DEC:135 · guide/controls.js miniStopAsk
- [ ] WP-25 · Caixa da imagem: passo do guia num bloco com imagem/vídeo → caixa sobre o Mini até ao passo seguinte; toque abre o cartão a meio nesse bloco; automática, sem marca por bloco; o que fica por baixo esconde-se · Dev V1f ✅ · V1f2, V1f4 e; DEC:136 · card/mini-player.js (mpop)
- [ ] WP-26 · Mini mostra pausa sempre que o guia fala (não só numa visita) · rec. · V1b E; DEC:141 · card/mini-player.js
- [ ] WP-27 · Estado «na parede»: o Mini é a faixa de controlos do tablet: X · lugar (toque = ler no ecrã) · ⌄ tira da parede; nunca aparecem os dois · ✅ V1f3 §5, V1f4 · DEC:162 · card/mini-player.js
- [ ] WP-28 · «Back to its place» antes do ⌄, só enquanto o tablet está mexido (o duplo toque faz o mesmo) · ✅ V1f3 §2, V1f4 g · V7f2 · card/mini-player.js
- [ ] WP-29 · Um só botão para a parede: «pôr na parede» (minimizado) ↔ ⌄ (na parede); Ecrã = tocar no nome nos dois estados · ✅ V1f4 · DEC:321 · card/mini-player.js
- [ ] WP-30 · Entra como painel (efeito do estilo, 1.2.9) só a 1.ª vez que aparece, nunca num redesenho · rec. · mini-player.js · card/mini-player.js
- [ ] WP-31 · A casa do Azu fica acima do Mini e volta quando ele sai · rec. · V1d (código) · world/guide-button.js
- [ ] WP-32 · Editor: conteúdo do Mini enquanto o guia fala no 4.1 (`D.guide.miniCtl`); lugar do Mini no compositor do ecrã RA (→ AR-20) · ✅ V1f4 · card/mini-player.js

### World container (regras partilhadas pelo tablet e pelo On tap)
- [ ] WP-33 · Um «Painel na parede» (world container) reutilizável, componente da tab App em contexto mundo: âncora + linha, regra de tamanho, virar para mim, pinça/arrastar, esconder sob controlos; serve On tap e tablet (outros depois); conteúdo desenhado à sua largura e escalado inteiro · Dev V1f2 + V9 ✅ · DEC:210 · world/wall-panel.js
- [ ] WP-34 · O componente «Painel na parede» vive na tab App (contexto mundo) · Dev V1f2 ✅ · V9; DEC:88 · world/wall-panel.js
- [ ] WP-35 · Classes do mundo (Painel, Azu+balão, Marcador, Etiqueta, Linha, Remendo) com Virar, Tamanho, Cede a, Esconde sob controlos; casa = a parede; 2.5 «In the world» (opção B); App só tem as omissões do código · Dev V9 ✅ · V9 §2; DEC:211 · world/world.js WORLD_DEF
- [ ] WP-36 · Tabela `D.wall.world` em Marker Config › 2.5, cada classe uma linha recolhida; «Cede a» só leitura · rec. · V7f2; DEC:329 · editor/world-rows.js
- [ ] WP-37 · Contentor = só regras gerais (margem da faixa, quem cede só leitura, teto de virar, sob um controlo aberto, «legível até ~1,1 m») + lista só leitura «quem usa e o que muda» com ›; linhas sem célula nomeadas com a sua casa (linha do On tap → 2.7, linhas guia → 2.5 Displacement, fio do balão → 7.2, rotas → 6.1) · Dev 06 dez ✅ · V9L2; DEC:363 · editor/world-rows.js
- [ ] WP-38 · Cada cliente configura no SEU nó («In the world»): On tap 2.7 (`D.app.onTap.world`), cartão 4.9 (`D.card.onWall.world`), Azu 7.1 (`D.guide.azu.world`), marcadores 2.4, etiquetas 2.3, remendos 3.1.4; nunca ir a outra tab; vazio herda (cliente › contentor › código), a cinzento; valor posto com «Own · Reset» · Dev 06 dez ✅ · V9L2; DEC:227; DEC:364 · editor/world-rows.js wcPart
- [ ] WP-39 · Um resolvedor `worldClassOf` (Lab) = `WorldClasses` + world.json + ficheiro do dono (Unity); omissões só no código (`WORLD_DEF`), nunca editadas · rec. · V9L2; DEC:365 · world/world.js worldClassOf
- [ ] WP-40 · Tamanho do painel: 60 cm reais, entre 20 % e 60 % da largura do ecrã, conteúdo escalado; piso 20 % com pinça (a 20 % as letras são pequenas: aproxima-se ou pinça); linha passiva «legível até ~1,1 m» · Dev V1f2/V1f3 ✅ + V9 · DEC:213 · world/wall-panel.js wpPanelPx
- [ ] WP-41 · O piso de 20 % substitui o limite 40 %/55 % · Dev V1f2 ✅ · DEC:167 · world/wall-panel.js
- [ ] WP-42 · Escala única do painel (60 cm ↔ 390 px) com piso de toque de 44 pt para o On tap (no telemóvel fica sempre a 0,92) · rec. (pergunta) · V7f2; DEC:332 · world/wall-panel.js wpScale
- [ ] WP-43 · Virar para mim: um slider 0-90° (0 = plano da parede, 90 = sempre para a câmara), omissão 30°, é um teto; só a classe «cap» o usa, vem do contentor; Azu, marcador, linha e remendo sem teto próprio · Dev V1f2 + V9 ✅ · V9L2; DEC:182 · world/world.js worldTurn
- [ ] WP-44 · Teto de virar no kit: `WorldClasses` com `null` para as classes sem teto · rec. · V9L2; DEC:367 · world/world.js
- [ ] WP-45 · Linhas (fio do cartão, On tap, linhas guia) = um componente de linha: pele no estilo, comprimento na classe; Lab `wpLineSvg` (anel no marcador 24/54 pt, ponto da junta, x-ray atrás do modelo, à volta do modelo no lado livre); Unity WorldLineView · ✅ V9 §4 · V9, V2c; DEC:216; DEC:417 · world/wall-panel.js wpLineSvg
- [ ] WP-46 · «Line at most» do On tap passa a linha da classe Painel (sai do 2.7) · rec. · V9; DEC:183 · world/wall-panel.js wpReachPx
- [ ] WP-47 · Um só caminho: uma linha `wpLineSvg` (eram 3), um encaixe na faixa `wpClampBand`/`wpFit` (eram 2), uma caixa vista `wpSeenBox` (eram 2) · rec. · V2c; DEC:411 · world/wall-panel.js
- [ ] WP-48 · Escada de prioridade: Painel aberto › Azu › Marcadores › Etiquetas; Linhas e Remendos nunca se mexem; a ordem de quem cede é uma só, no contentor · Dev V9 ✅ · V9; DEC:212 · world/world.js
- [ ] WP-49 · Uma faixa livre `worldBand` (substitui wallLabelBand, wallUnderSheet, tapBand, wtTopBand/wtFootBand) + controlos abertos `WORLD_CONTROLS` (Mini, folhas, painel do guia, pop-out, pergunta de parar, dock, palavras do guia) · rec. · V7f2; DEC:330 · world/world.js
- [ ] WP-50 · Um solver `wpSpotSolve` para On tap, tablet e balão do Azu · rec. · V7f2; DEC:331 · world/wall-panel.js wpSpotSolve
- [ ] WP-51 · O lugar do balão do Azu vem do `wpSpotSolve`, os pés do Azu como obstáculos por candidato (sai `wtHomeSolve`) · rec. · V7d3; DEC:346 · world/wall-panel.js
- [ ] WP-52 · Solver: o lado com mais parede livre dentro do alcance da linha, longe da caixa do lugar (regiões, marcador, modelo de pé), dos outros marcadores e modelos, da faixa da pesquisa e da barra, do botão do guia e do dock; o lado mantém-se enquanto cabe · rec. · on-tap.js (M2), wall-panel.js · world/wall-panel.js wpObstacles
- [ ] WP-53 · Sem lugar no alcance: o painel mantém à vista um alvo de toque da sua linha desse lado · rec. · V7h0 (código) · world/wall-panel.js wpPlace
- [ ] WP-54 · O que fica por baixo de um controlo aberto esconde-se (nomes, marcadores, etiquetas, ponteiros); a âncora do tablet nunca se esconde · ✅ V1f4 · V1b H; DEC:137 · world/wall-panel.js wpUnder
- [ ] WP-55 · Editor 2.5 «No mundo»: tabela de classes primeiro, depois LOD · Zoom · Deslocamento · rec. · V9; DEC:275 · editor/world-rows.js
- [ ] WP-56 · Migração: `D.wall.world` (Lab), `WallConfigData.world_classes` (Unity); plano `WC_world_container_plano.md` (9 duplicações, W0-W10, 12 decisões) · Dev 06 dez ✅ (aprovado) · Refresh §10.2; DEC:217 · —
- [ ] WP-57 · Confirmar que o world container está bem feito no Lab, para todos os componentes do mundo o usarem (Lab e Unity) · Dev 07 dez · DEC:423 · world/wall-panel.js
- [ ] WP-58 · Ficam fora do contentor (não são painéis): etiquetas de factos do palco e balão preso do Azu; para a ronda do Azu · rec. · V2c §0 · world/world-stage.js, world/balloon-leash.js
- [ ] WP-59 · Linha: sem anel no marcador e sem rota à volta do modelo; vai ao centro e passa atrás (→ OT-59, AT-23) · Dev 07 dez · world/wall-panel.js wpLineSvg
- [ ] WP-60 · Casa dos dados do contentor (fixa WP-56): `world.json` do muro (WorldDocument, família «world»), um ficheiro por muro; sem ficheiro = os valores do código (WorldClasses); `WallConfigData.world_classes` não nasce · Main 07 dez (plano WC aprovado) · WC W4 · Wall/Runtime/Records/WorldRecords.cs
- [ ] WP-61 · Azu com um painel aberto (responde a WP-C7): cede para a borda livre (lado oposto ao tablet, acima do Mini), nunca sobre o tablet nem a linha; estados com peças da tab App: a falar = onda da cápsula ao lado dele, a ouvir (Ask) = anel do acento a pulsar + micro, parado = nada; sem balão do Azu enquanto o tablet mostra o bloco contado · rec. · WP1 · world/guide-button.js azHomePlace
- [ ] WP-62 · Ecrã → parede: o tablet nasce do botão tocado (Parede no cabeçalho, CA-01, ou «pôr na parede» no Mini, WP-29), voa a crescer até ao lugar e a linha desenha-se do marcador no fim; ⌄/Ecrã fazem o caminho inverso até ao botão (novo face a WP-30, que só cobre a entrada do Mini); Premium Rise, Playful Bounce from its anchor, Reduzir = fade · rec. · WP1 · world/card-wall.js cwShow/cwOff
- [ ] WP-63 · O painel nunca fica mais alto que a faixa (telemóvel deitado, folhas abertas): o painel inteiro encolhe, uma só escala · Arq. 07 dez (rec.) · WC3 · Wall/Runtime/Panel/World/WallPanelView.cs Capped
- [ ] WP-64 · Peças do ecrã ao lado (botões de zoom, botão do guia, dock) registam-se como obstáculos: o solver afasta-se delas, nunca as esconde (Lab wpObstacles) · Arq. 07 dez (rec.) · WC3 · Wall/Runtime/Panel/World/WorldLayer.cs
- [ ] WP-65 · Linhas «In the world» no Editor: um campo vazio mostra o valor herdado a cinzento com «inherits» (a dica diz de onde: 2.5 ou o framework); um valor próprio mostra «Own · Reset» (Reset esvazia); números em campo (snap ao passo), sem slider; cada linha do índice desenha só o seu campo (o «Under an open control» do On tap e da linha é a sua sub-linha) · Arq. 07 dez (go WC4) · WC4 · Wall/Editor/WorldRows.cs Inherit
- [ ] WP-66 · O ▶ por elemento em 2.5 (abrir o painel demo em Play) passa para a W7 · Arq. 07 dez (go WC4) · W7 · —
- [ ] WP-67 · O contentor define-se na tab App (nó novo 1.2.11 «In the world»: regras gerais, classes, guiar na borda; ficheiro `app/world.json`); o `world.json` do muro passa a só alteração (2.5, opcional; corrige WP-60); cada cliente muda o seu nó; quem ganha: cliente › parede › tab App › código · Dev 07 dez ✅ · plano `domains/world-container/_world-container.md` · Wall/Runtime/Rules/World/WorldClassResolver.cs
- [ ] WP-68 · Sem espaço livre: (1) todos os obstáculos, (2) os moles cedem pela escada, (3) o painel encolhe em passos de 4 % até ao piso, (4) nunca sobre o próprio lugar → guiar na borda · Arq. 07 dez · WCL · world/wall-panel.js wpSpotFit
- [ ] WP-69 · Adaptador de conteúdo: o contentor dá caixa, escala e virar; o cliente enche com um documento de UI ou um objeto 3D (classe «3D object», nó 5.2 › In the world) · rec. (plano D2) · plano WC · Wall/Runtime/Panel/World/IWallPanelContent.cs
- [ ] WP-70 · Classe «3D object» fora da escada (como linhas e remendos: nunca cede) até o domínio da média 3D decidir; «Bursts at» tem de ser maior que «Squeezed from», senão aviso na linha e valem os 2 m / 4 m do código · rec. (WC-L1) · world/world.js worldGuide, WORLD_LADDER
- [ ] WP-71 · Painel pequeno (rebentar, ≥ 4 m): um toque abre o cartão do sítio a meio (Half); o painel aberto fecha (nunca voo da câmara de volta nem desligar o guiar) · rec. (WC-L2) · world/edge-guide.js edgeOpenCard
- [ ] WP-72 · Guiar na borda: o painel (On tap e tablet, D5) desliza para a borda por onde a linha sai e encosta-se a ela, a 38 pt do ecrã (a sala do chevron), nos primeiros 0,5 m fora do ecrã; depois espreme-se (AT-34) · rec. (WC-L2b) · world/edge-guide.js edgePress
- [ ] WP-73 · Um painel por lugar (D8): quando o On tap e o tablet trocam de conteúdo no mesmo lugar, o contentor mantém o lado com força (o solver só o larga se já não couber) · rec. (WC-L2b) · world/wall-panel.js wpSpotSolve (o.hold), cwShow/tapOpen
- [ ] WP-111 · Ecrã inteiro: ↓ vai para o meio ecrã (como o Unity) · Dev 08 dez · WP5 K1 · CardFlowRule
- [ ] WP-112 · Cartão: sai a pega de arrastar; o cabeçalho é só ✕ · Ecrã|Wall · chevron, subido para mais perto do topo · Dev 08 dez (comentário WP5) · PoiCardSheetView
- [ ] WP-113 · Cabeçalho do cartão sem botão de definições (já há a roda dentada junto à pesquisa) · Dev 08 dez · WP5 K2, ST1 D3 · PoiCardSheetView.SettingsButton
- [ ] WP-114 · Barra de secções só no ecrã inteiro, não no meio ecrã (como o Lab) · Dev 08 dez · WP5 K3 · PoiCardSheetView
- [ ] WP-115 · A barra de cima fica visível enquanto o guia fala · Dev 08 dez · WP5 K6 · MainScreenHost
- [ ] WP-116 · Guia no meio ecrã e no ecrã inteiro: o painel do guia que já existia no cartão (↺ 10 s · botão do guia com o tempo à roda · voz a mexer · pausa · chevron para as opções do guia) + painel suave com uma linha pequena de legenda; confirmar o que o Unity tem e organizar numa maquete · Dev 08 dez (comentários WP5) · maquete WP6 · GuideMiniFace / cartão · WP6 rec.: painel no pé do cartão com a legenda (1 linha) dentro; ↺ 10 s · Azu+anel · onda · ⏸ · ↑ (48 pt, ordem do Mini); sai o ⌄ «esconder» do dock; ↑ abre o painel do guia do Lab sem «Aa» e ⇕; Azu do herói/flutuante escondem-se; prints wp6/
- [ ] WP-117 · Tamanho dos painéis no mundo (On tap, tablet): estudar tamanho inicial físico no ecrã (ex. ~6 cm), depois a escala segue a distância entre ~20 % e 60 % do ecrã, mais zoom do próprio painel; telemóvel vs tablet · Dev 08 dez · estudo WC-S1 · WorldSpotRule / WorldClassResolver
- [ ] WP-118 · Tamanho no mundo (modelo C): abre com 6 cm físicos no ecrã (cm pelo dpi), limitado a 20-60 % do lado curto e à faixa (WP-63); On tap e tablet, cada cliente pode mudar · Dev 08 dez (WC-S1, tudo recomendado) · WorldSizeRule / WorldClasses
- [ ] WP-119 · Segue a distância a 50 %: tamanho = abertura × (S0/S)^0,5; zona morta ±10 %, suavizar ~0,3 s; Reduzir movimento só muda quando o visitante para · Dev 08 dez (WC-S1) · WorldSizeRule
- [ ] WP-120 · Pinça do painel 0,6-3× por cima do tamanho automático, até 90 % do lado curto; os 60 % (≥ 40 % de parede para o zoom da câmara) valem só para o tamanho automático · Dev 08 dez (WC-S1) · WallPanelState
- [ ] WP-121 · Limites contam pelo lado curto (rodar não muda nada); ⤢ = abrir de novo (6 cm à distância atual) · Dev 08 dez (WC-S1) · WorldSizeRule / WallPanelView
- [ ] WP-122 · Sessão no tablet: registar o modelo e medir com régua uma barra de 6 cm no painel Dev (prova o Screen.dpi); WP-C6 (escala única + piso 44 pt) fechado, igual neste modelo · Dev 08 dez (WC-S1) · Dev panel
- [ ] WP-123 · Guia no cartão (WP6 opção A): painel suave fixo no fundo do cartão; 1 linha de legenda (palavra dita sublinhada) por cima de ↺ 10 s · Azu + anel · voz · ⏸ · ↑ (ordem e sítio do Mini); por cima da barra de secções no ecrã inteiro; o título sobe, nada tapado · Dev 08 dez («no geral parece bem») · WP6 · cartão / GuideCapsule
- [ ] WP-124 · ⏸ no cartão e tocar no Azu fazem o mesmo; anel = progresso da visita (WP-22), tempo do passo na barra de tempo das opções; com o painel no ecrã escondem-se o Azu do herói e o Azu flutuante · Dev 08 dez (WP6 rec.) · WP6
- [ ] WP-125 · Opções do guia (o ↑ abre): sem a barra de arrastar no topo, sem «Azu · stop 1 of 10», sem «Aa», sem ⇕, sem o desenho do Azu; o painel fica mais baixo, o chevron para minimizar no canto superior direito (mais no canto) e o texto começa junto ao topo do painel; ficam velocidade, «Stop the visit?», perguntar ao Azu, palavras do passo, barra de tempo, ⏮ ⏭ ↻ 10 s · Dev 08 dez (comentário WP6) · WP6 06_open · guide dock / opções
- [ ] WP-126 · Cartão ecrã inteiro fica acima da barra de pesquisa (z); ao rolar, o cartão passa por cima dela; WP-115 vale onde o cartão não a cobre (meio ecrã, Mini, tablet) · Dev 08 dez (comentário WP6 03_fullscroll) · PoiCardSheetView / MainScreenHost
- [ ] WP-127 · Painel que abre pelo ecrã: o teto automático (60 % do lado curto) também limita a caixa inteira (cacho Playful com satélites), nunca abaixo do piso de toque; no telemóvel o cacho fica à escala 0,78 como antes e não encolhe ao abrir Média (OT-118) · Worker U-WC3 (rec.) · WallPanelView.Place
- [ ] WP-128 · Pinça para maior: a caixa fica dentro da faixa (cresce pelo meio, nunca sai pela borda do ecrã) · Worker U-WC3 (print do tablet a cortar) · WallPanelView.Place
- [ ] WP-129 · «Opens at» = 0 no Editor: o painel guarda os seus cm na parede (modelo antigo, objeto real); régua de 6 cm (WP-122) como secção do painel Dev (Device), sem interruptor de dados: o DevTools não existe numa build de release · Worker U-WC3 · WorldClassResolver / DevSettingsPanel
- [ ] WP-130 · WP7 = doc final do fluxo do cartão + guia no cartão (base para construir): Lab ~50 % só o necessário, Unity 100 % · Dev 08 dez («parece bem no geral») · WP7 · —
- [ ] WP-131 · Painel do guia no cartão (meio e inteiro) tem sempre o ↑ que abre as opções do guia (faltava no print 11 da WP7; WP-123) · Dev 08 dez (comentário WP7) · GuideCardStrip
- [ ] WP-132 · Ecrã inteiro: a barra de secções só aparece com scroll, como o Unity já faz · Dev 08 dez (comentário WP7) · PoiCardSheetView
- [ ] WP-133 · Ao escrever (perguntar ao Azu) com o teclado do telemóvel aberto, o painel do guia sobe para se ver o que se escreve · Dev 08 dez (comentário WP7) · GuideOptionsSheet / teclado
- [ ] WP-134 · Botão «Start the guide» no cartão também no Playful · Dev 08 dez (comentário WP7 meio Playful claro) · cartão
- [ ] WP-135 · Opções do guia no Unity: as perguntas (chips) só aparecem quando o sítio as oferece; o Unity ainda não tem dados de perguntas sugeridas (o Lab: D.tour.guideAsks) nem o Ask: perguntar (chip, Enter, micro) abre o painel do guia até o Ask chegar (AR-12) · Worker U-DC3 (rec.) · GuideOptionsSheet.Questions / MainScreenHost
- [ ] WP-136 · A tira do guia no Unity esconde o botão «Find it on the wall» (o pé é da tira); a velocidade do chip vale para a sessão (o perfil do visitante guarda-a quando a página Definições > O guia existir) · Worker U-DC3 (rec.) · PoiCardSheetView.PlaceLocate / GuideOptionsSheet
- [ ] WP-137 · Os marcadores de outros lugares cujo alvo de toque (o símbolo como se vê, ≥ 44 pt) toca a caixa do painel aberto cedem: escondem-se e não recebem toques (escada WP-48, como o Lab world.placeMarker); a âncora nunca (WP-54) · Worker U-WC4 · WallPanelView.GiveWay / MarkerView.SetGivenWay
- [ ] WP-138 · Peças do ecrã por cima do mundo escondem-se debaixo de um controlo aberto (cartão a meio/inteiro, Mini, painel do guia): pílula/canto/coluna do zoom; o chip «Through time» também debaixo de um painel no mundo mostrado · Worker U-WC4 · ScreenBandRule.Covered / ZoomControlView / TimeControlView

## Rejeitado / substituído
### Tablet (o cartão na parede)
- [ ] WP-80 · Painel vs Leque como escolha do Editor (V1b F), `D.guide.cwForm` · ❌ substituído por WP-02 (forma vem do estilo) · DEC:318 · —
- [ ] WP-81 · Cabeçalho X · Ecrã‖Parede · ⌄ no tablet e barra do cartão (V1f2) · ❌ substituído por WP-04 + WP-27 · DEC:320 · —
- [ ] WP-82 · Botões anterior/seguinte de bloco no tablet (Dev V1) · ❌ substituído por WP-15 · DEC:304 · —
- [ ] WP-83 · Legenda dentro do tablet; opção «linha/palavras/ambas» · ❌ substituído por WP-09 (letras de 7 px a 45 %) · V1f3 §4 · —
- [ ] WP-84 · Barra do cartão no pé do tablet (A), compacta (B) ou no ecrã (C) · ❌ substituído por WP-05 · V1f3 §1 · —
- [ ] WP-85 · «Prender à parede» e «maior/menor» · ❌ a pinça e o contentor fazem-no · V1f3 §2 · —

### Mini (folha minimizada; é também a faixa de controlos do tablet)
- [ ] WP-86 · Mini «folha pequena acima da barra» (V1b) · ❌ substituído por WP-17 · DEC:316 · —
- [ ] WP-87 · Cápsula à esquerda do título (V1f2) · ❌ substituído por WP-20 · DEC:317 · —
- [ ] WP-88 · Dois botões Ecrã e Parede + cápsula (V1f3): o nome ficava «The…» · ❌ substituído por WP-29 · V1f4 · —
- [ ] WP-89 · Mini leitor à parte (L2c §4) · ❌ substituído por WP-18 · DEC:325 · —
- [ ] WP-90 · «X para e fecha» sem perguntar · ❌ substituído por WP-24 · V1f2 · —
- [ ] WP-91 · Linha «Azu is telling…» · ❌ substituída pela legenda (WP-21) · V1f2 · —
- [ ] WP-92 · 1.3.4 «Mini player's place» · ❌ substituído pelo compositor (AR-20) · V1f4 · —

### World container (regras partilhadas pelo tablet e pelo On tap)
- [ ] WP-93 · Limite de tamanho 40 %/55 % (V1f2) · ❌ substituído por WP-40 · DEC:319 · —
- [ ] WP-94 · Nome sob painel aberto sobe com linha fina (V4 #3) · ❌ substituído por WP-54 · DEC:322 · —
- [ ] WP-95 · «Wall settings» na tab App (Dev V1f3, estudo) · ❌ respondido B na V9: tabela na parede (WP-35) · DEC:218 · —
- [ ] WP-96 · Clientes configurados no contentor (decisão 6 do WC, passo W4 original) · ❌ substituído por WP-38 · Dev 06 dez · —
- [ ] WP-97 · Solvers próprios `tapSpotSolve` + `wtHomeSolve` + `cwPlace`; 3 conversões cm → px · ❌ substituído por WP-50/WP-40 · V9 · —

## Conflitos / por confirmar
### Tablet (o cartão na parede)
- [ ] WP-C1 · «Reutilizar o Mini como base do tablet? símbolo de ecrã no tablet» (Dev V1f3) · rec. (V2c): o tablet é o cartão inteiro; o ecrã é o toque no lugar do Mini · DEC:300 · —
- [ ] WP-C2 · Chave dos dados: `D.card.onWall.world` (Lab) vs `onTheWall.world` (Unity) · rec.: alinhar o Lab ao Unity na ronda de dados · V9L2 · —

### Mini (folha minimizada; é também a faixa de controlos do tablet)
- [ ] WP-C3 · Foto com a cápsula: V1f4 ✅ «X · foto e nome» em todos os estados vs build V7f2 «sem foto enquanto a cápsula ou Back to its place aparecem» (o nome lia «The…») · rec.: confirmar com ele; até lá o build (nome ganha espaço); a página V1f4 é que tem o ✅ · V1f4, mini-player.js · — · WP1 rec.: sem foto só enquanto a cápsula ou «Back to its place» aparecem (o nome lê-se inteiro); prints wp1/minig vs miniphoto
- [ ] WP-C4 · Caixa da imagem diz «Azu is showing …» vs WP-19 «sem Azu is telling…» · rec.: a caixa mostra só o título do bloco (o Azu já se vê na cápsula) · V2c print c_mini_image · — · WP1 rec. confirmada: só o título do bloco (print wp1/miniimg)
- [ ] WP-C5 · Ícone «pôr na parede» e ícones Ecrã/Parede mais claros (Dev V1, V1f4) · por responder · V1, V1f4 (casa: card.md) · — · WP1 rec.: ícone novo da tab App (1.2.3) «on the wall» = cartão a descer para a grelha de azulejos (A); B pionés

### World container (regras partilhadas pelo tablet e pelo On tap)
- [ ] WP-C6 · Escala única com piso 44 pt (WP-42) foi pergunta na V7f2 · por confirmar · V7f2 · —
- [ ] WP-C7 · Escada «Painel aberto › Azu» (WP-48) vs prints V2c: o Azu flutuante fica por cima do tablet e do cartão acostado · rec.: o Azu cede (encosta à borda livre) enquanto um painel está aberto · V2c c_wall_*, t_docked · — · WP1 → WP-61

### OT7 (08 dez)
- [ ] WP-98 · O world container é a caixa reutilizável que põe UM componente no mundo ao lado do seu lugar (On tap, tablet; objeto 3D depois): âncora, linha, tamanho, virar, gestos, esconder, guiar na borda; NÃO contém a parede · Dev 08 dez (confirmação) · plano WC §1 · WallPanelView
- [ ] WP-99 · Os gestos do contentor (WP-06) valem para todos os clientes, On tap incluído; Unity já os tem no WallPanelView; só Unity (o Lab não precisa) · Dev 08 dez · OT7 · WallPanelView
- [ ] WP-100 · Depois de mexer (mover/pinça), aparece um ⤢ suave no canto superior direito do painel: toque = volta ao lugar e ao tamanho; igual em todos os clientes (o tablet mantém também «Back to its place» no Mini, WP-28); sem botões maior/menor (WP-85) · Dev 08 dez («as opções parecem bem») · OT7 zd__* · WallPanelView
- [ ] WP-101 · Zoom da câmara Z1: sem botões no ecrã; pinça + duplo toque; pílula leve «⤢ 2×» só enquanto há zoom (toque = 1×), em baixo à direita acima da barra; Editor «Zoom controls: None + pill (omissão) · One corner button · Column» substitui «Show UI Buttons»; a coluna só é obstáculo (WP-64) quando escolhida · Dev 08 dez · OT7 rec_zoom__* · Wall/Runtime/Zoom/Screen/ZoomControlView
- [ ] WP-102 · Gestos sem confusão: o toque é de quem está debaixo do 1.º dedo (ScreenUIHit.Claim); no painel = painel, fora = câmara/parede; tabela de cenários no plano WC §3 «Gestos: quem fica com o toque»; enquanto agarrado (mover/pinça) o painel ganha a luz dourada suave dos CTA por trás, o mesmo efeito de «selecionado» da tab App (GlowRule/TsHalo), nunca um efeito novo · Dev 08 dez · plano WC · WallPanelView, ARZoomGestureInput
- [ ] WP-103 · «One corner button» (WP-101): um ⤢ pequeno de vidro no mesmo canto da pílula; toque = volta a 1× com zoom, senão um passo de zoom; pílula = chip «suggestion» da tab App (⤢ + «2×», 88 %) · worker U-OT8 08 dez · ZoomControlView
- [ ] WP-104 · O ⤢ de repor (WP-100) e a luz de agarrado (WP-102) seguem o corpo do conteúdo: painel = canto superior direito, meio fora, luz em caixa de cantos 16; balão = rebordo de cima, à direita do meio, luz em elipse; TsHalo ganha a forma «box» (cantos) · worker U-OT8 08 dez · WallPanelView, TsHalo

### WP2 comentários (08 dez)
- [ ] WP-105 · Guiar na borda (2 m / 4 m, deslizar, espremer, painel pequeno) é do world container para todos os clientes; configurável na App e na parede, e cada cliente pode alterar (célula por cliente, «Own · Reset») · Dev 08 dez · plano WC · EdgeGuideRule, WorldClassResolver.GuideOf
- [ ] WP-106 · A linha do tablet é a do contentor: a mesma ondulada do On tap (estilo da linha por tema; Premium branca a estudar) · Dev 08 dez · WP2 tab__playful · WorldLineRule
- [ ] WP-107 · Mini: sai «Back to its place» (o ⤢ do painel faz isso, WP-100) · Dev 08 dez («talvez»; rec. sim) · WP2 tabmoved · Mini
- [ ] WP-108 · Guia no Mini: botão «recuar 10 s» à esquerda do botão do guia · Dev 08 dez · WP2 aztalk · Mini
- [ ] WP-109 · Fluxos do cartão (About vs Guia; a meio, ecrã inteiro, tablet + Mini; chevron ↑/↓; ecrã ↔ parede; Média sobre o tablet) estudados numa maquete de percursos no domínio do cartão, com todas as variantes juntas · Dev 08 dez · WP3 (a fazer) · —
- [ ] WP-110 · Fluxo do cartão (WP4): estados On tap · meio ecrã · ecrã inteiro · tablet + Mini · só Mini; chevrons = tamanho, Ecrã|Wall = onde; meio ecrã = ponto comum com o toggle SEM nenhum selecionado (Ecrã → ecrã inteiro, Wall → tablet + Mini) + ↓ (só Mini) + ✕, sem ↑ (o Ecrã faz isso); ecrã inteiro = ✕ · Ecrã|Wall (Ecrã selecionado) · ↓; Mini (com e sem tablet) = ✕ · ↑ (+ ↺ 10 s e pausa com guia), ↑ → meio ecrã; About → meio ecrã; Guia → tablet + Mini; só Mini = só ouvir o guia, Média num painel pequeno por cima do Mini à direita; afastar do tablet → borda 2 m/4 m, Mini fica · Dev 08 dez (toggle neutro proposto por ele) · WP4 · Card sheet, Mini, CardOnWallView
