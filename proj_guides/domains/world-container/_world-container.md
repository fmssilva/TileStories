# Contentor no mundo · plano completo (v1)
Estado: v1 feito (U-WC4); **v2 a construir: o plano em vigor é o §19 (rondas), §19b (clientes), §19c (por decidir)**
Ler com `_estudos.md` (estudos e racional). Decisões: `design_review/decisions/wall-panel.md` (WP), `ontap.md` (OT), `app-tab.md` (AT). Plano Unity antigo: `_6.15/plans/WC_world_container_plano.md` (W0-W10; este doc substitui a sua secção «Editor e dados» e a ordem W4-W10). Confirmado 07 dez: construir por esta ordem; On tap a seguir (Lab ~50 %, testes mínimos; Unity 100 %, telemóvel vertical primeiro).

## 1. Big picture
- **O que é:** um componente da tab App (WP-33/34/67) que põe qualquer peça no mundo ao lado de um lugar: âncora + linha + lugar + tamanho + virar + gestos + esconder + guiar quando o lugar sai do ecrã. O cliente só traz o conteúdo.
- **Onde vive no ecrã:** entre a câmara (a parede) e as peças do ecrã RA. Lê uma só **faixa livre** (o ecrã menos margem, linha de cima, barra, controlos abertos em baixo) e trata as **peças laterais** (controlo do tempo, botão do guia, dock) como obstáculos (WP-49/64).
- **Três camadas no mundo:** parede (marcadores, regiões, remendos, modelos de pé) → linhas (por baixo de tudo, WP-59) → painéis/balões. O que está na parede cede pela **escada** (painel aberto › Azu › marcadores › etiquetas; linhas e remendos nunca se mexem, WP-48).
- **Peças da tab App que o contentor usa (nunca desenhos de domínio):**
  - **Linha** = parte do **Balão completo** (AT-23/33): uma regra de linha (centro → centro, S suave, por trás), dois desenhos: a linha do contentor (marcador → corpo) e os fios dos balões de botão dentro do conteúdo (OT-60/74).
  - **Balão completo** (Balão + Linha + Fita): corpo do On tap Playful; o contentor só vê «um corpo com centro».
  - **Indicador de borda** (chevron + brilho, AT-41/42/43): a orientação quando o lugar sai do ecrã.
  - **Kit de efeitos** (AT-06/07, FX): entrada/saída do painel (papel «A panel enters»), voo ecrã ↔ parede (WP-62), rebentar (AT-34), Reduzir movimento.
  - **Escala** («ladder» de tamanho): 60 cm reais, 20-60 % do ecrã, conteúdo desenhado a 390 px, uma escala (WP-40/42/63).
- **Tab App vs parede vs cliente (WP-67, decidido):** a tab App define (1.2.11 «In the world»: regras + classes + guiar); a parede só altera (2.5, opcional); cada cliente muda o seu nó. Quem ganha: **cliente › parede › tab App › código**. A pele é do estilo (Premium vidro denso, Playful papel/mão, AT-17); a pele nunca muda regras.

## 2. Clientes
Legenda das peças: Â âncora · L linha · T tamanho (classe) · V virar · S solver+escada de encaixe · E escada (rank) · G gestos · H esconder sob controlo · B guiar na borda · F entrada/saída.

| # | Cliente | Contém | Peças | Adaptador | Nó Editor | Dados (cliente) | Lab | Unity | IDs | Em aberto |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | On tap Premium (painel pequeno → cresce com Média) | foto, palavras no fundo, fila de botões, Sub-row levantada | Â L T V S E(0) G H B F | documento UI (390 px) | 2.7 › In the world | `app/on-tap.json › world` | ✔ conteúdo; B só nas injeções OT5 | regras ✔; `OnTapView` não existe | OT-31/75/80, AT-41..43 | crescer com Média = o painel reescala sem saltar de lado (D4) |
| 2 | On tap Playful (Balão completo + cacho) | balão principal + balões de botão + fitas + rolo de Média | Â L(→ centro do balão principal) T V S E(0) G H B F | documento UI; o corpo declara o seu centro e caixa | 2.7 › In the world | idem | ✔ cacho (OT-79), fios internos; B só OT5 | cacho só regras (`OnTapBunchRule`) | OT-59/60/74/79, AT-23/33/34/37/42 | caixa do cacho para o solver = balões + fitas (não só o principal) |
| 3 | Cartão na parede (tablet) | o cartão do telemóvel inteiro, sem cabeçalho, rola | Â L T V S E(0) G H F (B rec.) | documento UI 390 × 560 | 4.9 › In the world + Its line | `card.json › card_settings.on_the_wall.world` (+ `.line`) | ✔ (`card-wall.js`) | painel ✔ com cartão de teste (WC3); `CardOnWallView` não existe | WP-01..16, 27-29, 60-63 | B no tablet (D5) |
| 4 | Azu + balão da visita | balão com a frase do passo; pés do Azu como obstáculo | Â L(fio) T V(face) S E(1) H B (trela) | documento UI pequeno | 7.1 › In the world; fio 7.2 | `guide.json › azu.world` | ✔ via `wpSpotSolve` (`wtHomeSolve` = invólucro) | não existe | WP-50/51/61, GV-11, AT-24 | a trela da visita = o mesmo B (D3) |
| 5 | Marcadores | ponto, selo, contorno de categoria | V(up) T(cm por nível, ≥ 44 px) E(2) H | sprite/uGUI (fica) | 2.4 › In the world | `markers.json › world` | ✔ lê classe | lê `MarkerOrientationResolver`; W5 | WM-03/05/10, WP-54 | números da sessão do tablet |
| 6 | Etiquetas (nomes) + nomes de modelo / reconstrução | nome, bolinha de categoria (Playful) | V(do marcador) E(3) H | uGUI / UI | 2.3 › In the world | `markers.json › labels.world` (rec.) | ✔ (`labelsPlace`, `WORLD_UNDER`) | `MarkerOverlapResolver`; W5 | WM-05/09/11, WP-13 | — |
| 7 | Linhas: do contentor, guia das etiquetas, fio do balão, rotas | traço + halo | L (classe Linha), H(fade), nunca cede | LineRenderer | linha do painel: no cliente; guia: 2.5 Deslocamento; fio: 7.2; rotas: 6.1 | `world.line` de cada dono | ✔ uma camada por cliente | `WorldLineView` ✔; `MarkerLeaderLine` à parte (W6) | WP-45/47/59, OT-59, AT-23 | — |
| 8 | Remendos do tempo / Vida da parede | repintura nos azulejos | V(plano) H(stay), nunca cede | malha/textura no plano | 3.1.4 › In the world | `time.json › patches.world` | só a célula (nenhum desenho lê a classe) | não existe (M4) | WP-35, WM-02, TI-* | — |
| 9 | Objeto 3D posto na parede (média 3D do cartão, modelo de pé) | modelo que gira só no eixo (CA-10) | Â L T V S E G H F | **objeto 3D** (novo adaptador) | 5.2 Media looks › In the world (novo) | `media looks › world` (rec.) | só obstáculo (`modelWallBoxes`) | `ArPlacementRule` à parte | WP-69 (rec.), CA-10 | D2 |
| 10 | Vídeo / imagem a crescer na parede | média do bloco | via cartão (3) ou objeto (9) | documento UI ou textura | no bloco (4.3) | — | não | não | CA-09 | sem cliente próprio (rec.) |
| 11 | Resultados da pesquisa / alvos de jogo (search-games) | lugar encontrado; alvo do jogo | On tap (1/2) + B + marcador | — | 1.3.7 Find / 6.2 | — | pesquisa abre o On tap (OT-67) | — | OT-67, AT-40 | domínio futuro usa o B |
| — | **Não são clientes** (peças do ecrã, entram como faixa ou obstáculo) | Mini, folhas, painel do guia, pop-out de média, pergunta de parar, dock, inquéritos, controlo do tempo, Azu flutuante na sua casa, apontadores (via B) | faixa / obstáculo | — | 1.3.4 compositor | — | ✔ `WORLD_CONTROLS` | ✔ `WorldLayer.Add` | WP-49/58/61/64, AR-11 | — |
| — | Fora do contentor (WP-58) | etiquetas de factos do palco, balão preso do Azu | — | — | — | — | `world-stage.js`, `balloon-leash.js` | — | WP-58 | o balão preso funde-se no B (D3) |

## 3. Peças do contentor (design · Editor · código · dados)
Editor: **A** = tab App 1.2.11 · **P** = parede 2.5 (só alteração) · **C** = nó do cliente. Dados: framework `WorldClasses` → app `app/world.json` → parede `world.json` → célula do cliente → visitante.

| Peça | Design | Editor | Lab | Unity | Dados |
|---|---|---|---|---|---|
| Âncora | o marcador do lugar; nunca se esconde enquanto o seu painel está aberto (WP-54) | — (declarada no código) | `wpAnchorId`, `world.anchorOf` | `WallPanelView` | — |
| Linha | centro do marcador → centro do corpo, S suave (onda 0,5-2 cm), por trás de marcador, região, modelo e painel; sem anel nem rota (WP-59, OT-59); pele do estilo + halo 2 pt; fios do cacho = mesma regra dentro do conteúdo (OT-60/74) | A: Balão completo › Linha (1.2.4: forma, onda); C: «Line, at most» (cm) | `wpLineSvg`, `tcpPath`, `wpLineLayer` (uma camada por cliente sob `#world`) | `WorldLineView` (2 LineRenderers, ordenado atrás); a forma S passa para `WorldLineRule` (novo, puro) | classe Linha (cm, mín. px); `line_cm` no cliente |
| Classes de tamanho | Painel 60 cm, 20-60 % da largura; Azu 15 cm 64-96 px; Marcador cm do nível ≥ 44 px; Linha 0,4 cm ≥ 1 px; Objeto 3D (novo) cm do modelo, 20-60 % (rec.) | A: tabela de classes; P: mesma tabela vazia; C: cm · mín. · máx. | `WORLD_DEF`, `worldSizePx`, `worldClamp` | `WorldClasses`, `WorldSizeRule` | `classes.<cls>.size` |
| Escala do conteúdo | desenho a 390 px, escala única; nunca mais alto que a faixa (WP-63); piso 44 pt para toques (WP-42) | — | `wpScale` | `WorldSizeRule.Scale`, `Capped` | — |
| Virar | até 30° para a câmara (0 = chapado, 90 = de frente), teto só na classe Painel/Objeto (WP-43) | A: «Turn, at most»; C: modo + teto | `worldTurn` | `WallPanelTurnRule` (renomear `WorldTurnRule` no W5 com `MarkerOrientationResolver`) | `turn.cap`, `classes.<cls>.turn` |
| Faixa | ecrã − margem − linha de cima − barra (ou coluna deitado) − controlos abertos abaixo de 60 % (WP-49) | A: margem; P: margem | `worldBand`, `WORLD_CONTROLS`, `WORLD_LOW_SHARE` | `ScreenBandRule` (+ `LowShare`), `WorldLayer.Add` | `band.margin` |
| Escada (rank) | painel aberto › Azu › marcadores › etiquetas; entre marcadores o nível; empate: o de menor prioridade cede (WP-48, WM-03) | A: só leitura | `WORLD_LADDER`, `worldGivesWay` | `PriorityLadder` | código (nunca célula) |
| Solver + escada de encaixe | lado com mais parede livre no alcance da linha, longe do lugar, marcadores, modelos, faixa e peças laterais; mantém o lado; sem espaço: (1) todos os obstáculos, (2) os moles cedem, (3) encolhe em passos de 4 % até ao piso, (4) nunca sobre o próprio lugar → B (WP-52/53/68) | — | `wpSpotSolve`, `wpSpotFit`, `wpObstacles` | `WorldSpotRule` (+ `Fit`, a fazer), `WallPanelKeepRule` | — |
| Gestos | **pinça** = tamanho à volta do centro, 0,6-3× (ler mais de longe sem andar); **arrastar com 2 dedos/rato** = mover no plano da parede (destapar o que está atrás); **1 dedo** = rolar o conteúdo (como no telemóvel); **duplo toque** = volta ao lugar (desfazer rápido); mexido → «Back to its place» no Mini (WP-06/28); um toque que começa no painel é do painel (o zoom e o pan da parede plana largam-no) | — (comportamento fixo) | `wpGestures`, `wpMoved`, `wpHome` | `PinchRule`, `ScreenUIHit.Claim`, `WallPanelState` | visitante: `WallPanelState` (sessão, não gravado) |
| Esconder | um controlo aberto sobre o centro esconde o painel; a âncora fica; borda metida sob o Mini não conta (WP-54) | A: «Under an open control» (omissão); C: idem | `wpUnder`, `worldHideUnder` | `ScreenBandRule.Under` | `hide` |
| Guiar na borda (B) | à vista → desliza para a borda puxado pela linha → 2 m (na parede, desde a âncora) espremido contra a borda por onde a linha sai, chevron + brilho nessa borda → 4 m rebenta → painel pequeno com aro dourado, foto + nome, chevron 26 pt a piscar ~1,2 s; brilho fixo (Premium) / a piscar com a seta (Playful); 4 bordas; cacho espelha na borda direita (AT-24/27/34..43) | A: 1.2.11 › Guiding to the place (2 m, 4 m); brilhos = tokens `--ts-glow-*` 1.2.1 (AT-43); Indicador de borda 1.2.4 | **só nas injeções** `design_review/ot5/src/inject*.js`; estados em `look-away.js`, mola em `balloon-leash.js`, chips em `pointing.js` | `LookAwayRule` (estados) existe; resto não existe → `EdgeGuideRule` (novo, puro) + `EdgeIndicatorView` (Services.Ui) | `app/world.json › guide {squeeze_m, burst_m}` |
| Adaptador de conteúdo | o contentor dá caixa, escala e virar; o cliente enche (WP-69) | — | `cwPlace`, On tap float (implícito) | `IWallPanelContent` (novo): `UiDocumentContent`, `Object3DContent` | — |
| Entrada / saída | nasce do botão tocado e voa a crescer; a linha desenha-se do marcador no fim; sai pelo mesmo caminho; Premium Rise, Playful Bounce from its anchor (OT-39, WP-62) | A: 1.2.9 papéis (sem linha própria) | `cwShow/cwOff`; desenho da linha do On tap **perdido no WCL** | `UiEffects.OpenFromOrigin` (FX E5) | `effects.json` |
| Reduzir movimento | fade; linha parada; sem rebentar (corte direto ao painel pequeno); sem onda | 1.5 (AT-21) | `effectResolve` | `MotionRule` | perfil |
| Deitado / tablet | o mesmo cálculo: 60 cm reais; teto pela faixa (WP-63); deitado a barra é coluna à direita (AR-07); tablet: mais px por cm → painel maior até 60 % | — | `worldBand` (coluna) | `ScreenBandRule` | — |
| Desempenho no tablet | 1 passe por frame (`WorldLayer`), solver só quando muda pose/tamanho (lado mantido), UIDocument world-space por painel aberto (≤ 2), linhas = 2 LineRenderers | — | — | `WorldLayer`; spike na sessão do tablet | — |

### Gestos: quem fica com o toque (WP-99..102)
- O contentor é a caixa de UM componente (On tap, tablet, depois objeto 3D), nunca a parede inteira (WP-98).
- Regra: decide onde começa o 1.º dedo (`ScreenUIHit.Claim`): numa peça pousada = a peça (R2, U-WC2-8g); num painel (On tap, cartão na parede) = o painel; fora = a parede (RA: nada, o zoom da câmara saiu; parede plana: pan e zoom da foto). Vale para tudo no contentor; nunca há zoom da câmara.

| Gesto | Começa numa peça (item pousado) | Começa num painel | Começa fora (a parede) |
|---|---|---|---|
| 1 toque | mostra os controlos da peça (~2 s) e abre a barra | botão / conteúdo do painel | marcador abre o On tap; vazio fecha-o (OT-98) |
| 1 dedo a arrastar | move a peça (a encaixada levanta depois da folga) | rola o conteúdo | parede plana: pan; RA: nada |
| Pinça (2 dedos) | escala 0,25-4× | tamanho do painel 0,6-3× | parede plana: zoom da foto 1-6× (`FlatWallView`); RA: nada |
| 2 dedos a arrastar | inclina (bola, ~15°/cm; parede plana: não, §19c) | move o painel no plano da parede | parede plana: pan; RA: nada |
| Torção | roda no plano | — | nada |
| Duplo toque | Repor | painel volta ao lugar e tamanho | nada |
| Um dedo dentro e outro fora | é de quem tem o 1.º dedo | idem | idem |
| ⤢ no canto do painel (só depois de mexer) | — | repõe o painel | — |

- Feedback: enquanto agarrado, o painel ganha a luz dourada suave dos CTA por trás (efeito «selecionado» da tab App); os dois ⤢ ficam em sítios diferentes (canto do painel vs. em baixo à direita).
- Painel no máximo (60 % da largura): sobram ≥ 40 % de parede à vista.
- Hoje: Unity tem tudo no WallPanelView (On tap incluído); o Lab não precisa (Dev 08 dez).

## 4. Árvore do Editor (desde a raiz)
```
▸ 0 Editing …
▾ 1 App
  ▸ 1.1 Profiles
  ▾ 1.2 Styles
    ▸ 1.2.1 Tokens            ~ Glow per look × mode (--ts-glow-*, AT-43)
    ▸ 1.2.3 Elements
    ▾ 1.2.4 Components
        + Full balloon (Balloon · Line · Tape; AT-23/33)
        ~ Pointer → Edge indicator (chevron + glow; users: 1.3.4 Pointing, 1.2.11 Guiding)
    ▸ 1.2.7 Panels            + Wall panel (skin only: Premium glass edge, Playful hand frame + tape)
    ▸ 1.2.9 Effect defaults   (A panel enters / leaves: no new row)
    ▸ 1.2.10 Materials
    ▾ 1.2.11 In the world  [NOVO]
        General rules: Screen band margin · Turn, at most (default) · Under an open control (default)
                       Who gives way (ro) · Readable (ro)
        Classes (table, a row each, collapsed): Wall panel · Azu + balloon · Marker · Label · Line · Patch · 3D object [novo]
                       Turn (mode + cap) · Size (cm · at least · at most) · Under a control · Line, at most (panel, 3D)
        Guiding to the place: Squeezed from (m) 2 · Bursts at (m) 4 · glow → 1.2.1 (ro)
        Who uses it and what it changes (ro, › to each node)
  ▸ 1.3 Screens               (1.3.4 Pointing ~ draws with the Edge indicator)
  ▸ 1.4 … 1.9
▾ 2 Marker Config
  ▸ 2.3 Labels and tags › In the world
  ▸ 2.4 Markers › In the world
  ▾ 2.5 In the world      ~ «This wall changes» (the same fields as 1.2.11, empty = the App's) · Orientation · LOD · Zoom · Displacement
  ▸ 2.7 On tap › In the world
▸ 3 Places   (3.1.4 The wall's time › In the world)
▸ 4 Detail Card (4.9 On the wall › In the world · Its line)
▸ 5 Library  (5.2 Media looks › In the world [novo, 3D object])
▸ 6 Experiences (6.1 Routes: the route's line)
▾ 7 Guide    (7.1 The mascot › In the world · 7.2 The tour › the balloon's string)
▸ 8, 9
```
- **Herança (WP-65):** campo vazio = valor herdado a cinzento + «inherits» (a dica diz de onde: parede, tab App ou framework); valor posto = «Own · Reset»; números em campo com passo, sem slider (o Lab ainda usa slider: alinhar).
- **«Quem usa»:** a lista só leitura vive uma vez, na 1.2.11; a 2.5 mostra só o que esta parede muda.
- **Cliques:** mudar o tamanho do On tap = 2.7 › In the world › Size (3 cliques); mudar para todas as paredes = 1.2.11 › Classes › Wall panel (3 cliques).

## 5. Árvore do código
### Unity (`TileStories/Assets/Framework/`)
```
AppShell/ Card/ Find/ Guide/ …        (registam as suas linhas na faixa; inalterados)
Services/Runtime/Ui/
  Shared/ScreenBandRule.cs  ScreenFrame.cs  PinchRule.cs        = (o zoom da parede plana e o ZoomPanRule leem o PinchRule; ARZoomMath saiu, U-AR-NOZOOM)
  Components/
    Surfaces/TsRoughFrame.cs …                                 =
    Balloon/FullBalloonView.cs                                  + (Balão + Linha + Fita; OnTap e Guia usam)
    Edge/EdgeIndicatorView.cs                                   + (chevron + brilho; pointers e B)
Wall/Runtime/
  Records/WorldRecords.cs        ~ + Object3D na tabela; AppWorldDocument
  Data/WorldData.cs              ~ + AppWorldDocument (app/world.json); WorldDocument passa a alteração
  WallData/WallRegistrations.cs  ~ + família app «world» (WallDocumentScope.App)
  Rules/World/
    WorldClassResolver.cs        ~ cadeia célula › parede › app › código
    WorldSpotRule.cs             ~ + Fit (escada de encaixe, WP-68)
    WorldSizeRule.cs  WallPanelTurnRule.cs  WallPanelKeepRule.cs  PriorityLadder.cs  ScreenScale.cs  =
    WorldLineRule.cs             + (S suave, onda; puro)
    EdgeGuideRule.cs             + (2 m / 4 m, borda de saída, interpolação; usa LookAwayRule)
  Rules/Session/LookAwayRule.cs  = (estados; o B lê-o)
  Rules/OnTap/OnTapFacingRule.cs  OnTapRouteRule.cs   − (OT-90 / OT-94; funde-se em WallPanelTurnRule / WorldLineRule)
  Panel/World/WallPanelView.cs   ~ conteúdo por IWallPanelContent; estado B
  Panel/World/IWallPanelContent.cs  UiDocumentContent.cs  Object3DContent.cs   +
  Panel/World/WorldLayer.cs  WallPanelFrame.cs   =
  Lines/World/WorldLineView.cs   ~ forma do WorldLineRule (hoje reta)
  Markers/ …MarkerLeaderLine     ~ W6: desenha com WorldLineView
  Editor/WorldRows.cs            ~ partes: AppRules (1.2.11), WallOverride (2.5), Client (2.3/2.4/2.7/3.1.4/4.9/5.2/7.1)
PoiEditor/EditorIndex.json       ~ + nó 1.2.11, parte 5.2, renomes
```
### Lab (`lab_src/src/`)
```
components/frames.js (handOutline balão) · nav.js       ~ + Full balloon, Edge indicator (componentes da tab App)
world/
  world.js          ~ WORLD_DEF + object3d; D.app.world/D.wall.world (WCL ✔); WORLD_LOW_SHARE como regra
  wall-panel.js     ~ (WCL ✔) + wpMount(adaptador); estado B
  edge-guide.js     + funde look-away.js + balloon-leash.js + OT5 inject*.js
  look-away.js  balloon-leash.js   − (passam a funções do edge-guide.js; testes Node mantidos)
  pointing.js       ~ desenha com o Edge indicator
  on-tap.js  on-tap-compose.js    ~ só conteúdo; repor o desenho da linha (perdido no WCL)
  card-wall.js      = (cliente)
  world-tour.js     ~ wtHomeSolve → wtSpot (invólucro; sai o nome de solver)
  markers.js  labels.js  time-*.js  =/~ (W5; remendos leem a classe)
media/model.js      ~ + adaptador 3D (WP-69)
editor/world-rows.js ~ ap:world (1.2.11), 2.5 = alteração, wc:object3d; números em campo
_6.9_M3_Wall_Kit/_compile_check/export_lab_world.js ~ regex para D.app.world
```
### Duplicações e fusões
| Duplicado | Fica | Sai |
|---|---|---|
| Apontadores na borda (`pointing.js` chips), chevron do B (OT5), Bead da visita (`look-away.js`) | **Indicador de borda** (1.2.4) com 3 utilizadores | os 3 desenhos |
| Trela da visita (`balloon-leash.js`), deslizar/espremer 2→4 m (OT5), `WallPanelKeepRule` | `EdgeGuideRule` (estados + distância) sobre `WallPanelKeepRule` | a trela própria |
| Rota da linha do On tap (`OnTapRouteRule`, 6 estilos) vs `WorldLineView` | `WorldLineRule` + `WorldLineView` | `OnTapRouteRule`, `LinePt` → classe |
| Dobra do On tap (`OnTapFacingRule`, `HingeDeg`) | `WallPanelTurnRule` | `OnTapFacingRule` (OT-90) |
| `wtHomeSolve` (nome de solver) | `wpSpotSolve` | o nome |
| 2.5 a guardar regras (Lab e Unity) | 1.2.11 | regras na 2.5 (fica só a alteração) |
| Marcadores: 2 union-find + contador (W5) | `ScreenNeighbours` | (plano WC) |

## 6. Camadas de dados
| Camada | Ficheiro | Chave | Escreve |
|---|---|---|---|
| framework | código `WorldClasses` (Lab `WORLD_DEF`, `WORLD_RULES_DEF`) | por classe: `turn{mode,cap}`, `size{cm,min,max}`, `hide`, `line_cm` | ninguém |
| app | `Apps/<App>/Data/app/world.json` (**novo**, `AppWorldDocument`, família «world», âmbito App) | `band.margin`, `turn.cap`, `hide`, `guide{squeeze_m,burst_m}`, `classes.<cls>` | 1.2.11 |
| parede | `Apps/<App>/Data/world.json` (existe, `WorldDocument`) | a mesma forma, só o que muda; sem ficheiro = app | 2.5 |
| cliente | o ficheiro do dono | `app/on-tap.json › world` · `card.json › card_settings.on_the_wall.world/.line` · `guide.json › azu.world` · `markers.json › world`, `labels.world` · `time.json › patches.world` · media looks `› world` | o nó do cliente |
| visitante | sessão (não gravado) | `WallPanelState{side,dx,dy,zoom}` | gestos |
- **Esquema da célula:** `{turn:{mode:""|cap|face|up|plane, cap}, size:{cm,min,max}, hide:""|hide|fade|stay, line_cm}`; vazio = −1 / "" (JsonUtility).
- **Migração:** o `world.json` da parede de hoje (definição) passa a alteração; um passo único copia os valores postos para `app/world.json` se a app não tiver ficheiro e esvazia a parede (verificado: LivingRoom e Panorama não têm `world.json` nem `app/on-tap.json` → nada a mover hoje; o passo fica para paredes futuras); `WorldRows` 2.5 → parte AppRules na 1.2.11; o push ao vivo relê o ficheiro da app; `LabWorldExpected` sem mudança de valores.

## 7. Design por cliente (Premium/Playful × claro/escuro)
| Cliente | Prints que existem | Faltam |
|---|---|---|
| On tap Premium | `ot5/open__premium*.jpg`, `st__premium*`, `def0/def5/def1__premium`, `bu0/bu1/bu2__premium*` | painel pequeno a crescer com Média dentro do contentor (Unity) |
| On tap Playful | `ot5/open__playful*`, `def5__playful*`, `bu2__playful*`, `med__playful*` | cacho espelhado na borda direita (AT-42) em escuro |
| Cartão na parede | `wp1/tab__playful*`, `sw0-2__*` (voo), `u_ot1/wc_look_*` (Unity, 4 looks + deitado) | tablet com B (se D5 sim); Premium escuro no Lab |
| Azu + balão | `wp1/aztalk__*`, `azlisten__*`, `azidle__*` | balão da visita dentro do contentor (Unity) |
| Marcadores / etiquetas sob painel | `u_ot1/wc_hidden_under_control.png`, `wc_band_free_side.png` | escada a esconder nomes sob painel no Unity (W5) |
| Objeto 3D | — | tudo (D2: maqueta só se ele quiser antes do Unity) |
| Linha | `u_ot1/wc_line_card.png`, `wc_line_ontap.png` (ainda com aro: antes do WP-59) | linha centro → centro no Unity |
| Editor | `wp1/wc4_2_5_*.png`, `wc4_2_7_own.png`, `wc4_4_9_own.png` (Unity, antes de WP-67) | 1.2.11 no Lab e no Unity |

## 8. Lacunas hoje
| # | Lacuna | Onde | Correção | Dono |
|---|---|---|---|---|
| G1 | WP-67/68/69 no `wall-panel.md` | decisões | feito | Arquiteto |
| G2 | Nó 1.2.11 não existe (índice, Lab, Unity) | Editor | entrada no `EditorIndex.json` + partes | ronda WC-L1 |
| G3 | Guiar na borda só nas injeções OT5 | Lab | `edge-guide.js` + Indicador de borda | WC-L2 |
| G4 | Desenho da linha do On tap perdido no WCL (OT-39) | Lab | repor a entrada na camada de linhas | WC-L1 |
| G5 | Linha do Unity reta, com aro nos prints | Unity | `WorldLineRule` (S) + centro → centro | WC-U1 |
| G6 | `WorldSpotRule` sem escada de encaixe | Unity | `Fit` como `wpSpotFit` | WC-U1 |
| G7 | Sem `app/world.json`; parede é definição | Unity | `AppWorldDocument` + cadeia + migração | WC-U1 |
| G8 | Conteúdos reais não estão no painel (`OnTapView`, `CardOnWallView`) | Unity | W7 com os blocos On tap / cartão | U-OT / T1-T6 |
| G9 | Remendos não leem a classe | Lab | ler `worldClassOf("patches")` quando M4 desenhar | M4 |
| G10 | Editor do Lab usa slider em vez de campo (WP-65) | Lab | `wcNum` → campo com passo | WC-L1 |
| G11 | `WORLD_LOW_SHARE` 60 % literal (WP-49) | Lab | fica regra do código, nomeada (não célula) | WC-L1 |
| G12 | Cena F6 (faixa a 60 %), regex do exportador, prints e testes do WCL | Lab | terminar no WC-L1 | WC-L1 |
| G13 | Zoom com coluna de botões; ⤢ depois de mexer e luz de agarrado em falta | Unity | Z1 no ZoomControlView; ⤢ + luz no WallPanelView (WP-100..102) | U-OT8 |

## 9. Sequência (bases primeiro; nada feito duas vezes)
| Passo | O quê | Provas | O que muda no já feito |
|---|---|---|---|
| WC-L1 · Lab base | **manter** o patch WCL (F1-F5 + dados WP-67); repor o desenho da linha; nó 1.2.11 (`ap:world`) com regras + classes + «quem usa»; 2.5 = alteração; números em campo; F6; exportador | test10x (índice), testes Node das regras, prints: tablet que antes caía no recurso cego, linha atrás do modelo, 1.2.11 e 2.5 | `world-rows.js` 2.5 perde as regras |
| WC-L2 · Lab guiar | `edge-guide.js` + Indicador de borda (1.2.4) a partir das injeções OT5; `pointing.js` e Bead desenham com ele; `look-away.js`/`balloon-leash.js` fundidos | testes Node dos estados 2/4 m, 4 bordas; prints 2 m / 3 m / 4 m / painel pequeno × 2 estilos × claro/escuro | sai o desenho próprio dos apontadores |
| WC-L3 · Lab adaptador (se D2 = agora) | `wpMount` + adaptador 3D numa cena | 1 cena, prints | — |
| WC-U1 · Unity dados + regras | `AppWorldDocument`, cadeia, migração, `WorldRows` → 1.2.11 + 2.5 alteração, `Fit`, `WorldLineRule`, linha centro → centro; sai `OnTapRouteRule`/`OnTapFacingRule` | EditMode (resolver 4 níveis, migração, fit, linha S), 1 quebra plantada por família, `WallPanelSceneTests`, prints `u_ot1` refeitos | Editor 2.5/2.7/4.9 do WC4 |
| WC-U2 · Unity guiar | `EdgeGuideRule` + `EdgeIndicatorView` + `FullBalloonView` (Services.Ui) | EditMode distâncias/bordas; PlayMode painel fora do ecrã; prints 4 looks | — |
| W7 · conteúdos | On tap e cartão como `UiDocumentContent` (com U-OT e T1-T6) | cenas reais com cliques | conteúdo de teste do WC3 sai |
| W5/W6/W8/W9 | marcadores, linhas guia, pinça única, cm → m (plano WC, números da sessão) | como no plano WC | — |
| W10 | Azu, remendos, objeto 3D declaram a classe quando forem construídos | — | — |

## 10. Decisões (D1-D8 confirmadas pelo developer 07 dez, as recomendações)
- **D1 · Patch WCL por commitar:** manter como base (implementa WP-59/63/64/67/68 já decididos; as causas medidas: o tablet caía no recurso cego porque o próprio lugar deixava 199/325 px; a linha estava acima do modelo). Repor só o desenho da linha perdido. **Recomendado: manter.**
- **D2 · Objeto 3D como cliente (WP-69):** o contentor leva um objeto 3D com as mesmas regras; nova classe «3D object» (cm do modelo, 20-60 %, teto 30°), nó 5.2 › In the world. **Recomendado: sim; construir no Unity com o domínio da média 3D (W10), sem maqueta Lab antes.**
- **D3 · Um só «Guiar na borda»:** a trela da visita (`balloon-leash`), o espremer 2→4 m do On tap e os apontadores de lugares fora do ecrã são o mesmo mecanismo; um `EdgeGuideRule` + um Indicador de borda (1.2.4), 2 m / 4 m na 1.2.11. **Recomendado: fundir (AT-24 já pede «sem 2.º mecanismo»).**
- **D4 · On tap Premium a crescer com Média (OT-75):** o painel reescala no mesmo lado e mantém a âncora da linha; só muda de lado se deixar de caber. **Recomendado: assim.**
- **D5 · Guiar na borda também no tablet:** o tablet usa o mesmo B (painel pequeno com foto + nome). **Recomendado: sim, mesma peça.**
- **D6 · Pele do painel na 1.2.7 Panels › Wall panel** (só a pele) e Balão completo na 1.2.4. **Recomendado: assim.**
- **D7 · Onde fica a definição:** nó novo 1.2.11 «In the world» (WP-67) vs proposta WCL de pôr na 1.2.4 Components. **Recomendado: 1.2.11** (é regra + classes + guiar, não um componente visual; a entrada no índice custa pouco).
- **D8 · Um painel por lugar:** com o On tap aberto, «Parede» no cartão (WP-62) ou o Sobre a ir para a parede troca o conteúdo **no mesmo contentor** (mesma âncora, mesmo lado, mesma linha; o On tap sai, o cartão entra), nunca dois contentores no mesmo lugar; lugares diferentes: abrir um fecha o outro (a escada tem um só «painel aberto», WP-48). **Recomendado: assim.**
- Decidido, não se pergunta: definido na tab App, parede só alteração, cliente › parede › App › código (WP-67) · encolher até ao piso (WP-68) · 390 px, escala única, teto 30° (WP-40..44) · linha centro → centro por trás (WP-59, OT-59) · escada e faixa (WP-48/49) · gestos (WP-06/28) · esconder (WP-54) · peças laterais como obstáculo (WP-64) · teto pela faixa (WP-63) · edge chevron, brilhos, 2→4 m (AT-34..43) · células por cliente com «Own · Reset» (WP-38/65).

## 11. v2 · o mundo inteiro (22 Dez): um esqueleto para tudo o que vai à parede
**Ordem dele (22 Dez):** não se constroem páginas soltas no mundo (World page da Média, pousar, parede perdida, jogo de encaixe). Primeiro o contentor no mundo completo, com páginas de demo simples mas realistas na tab App; depois os clientes só o chamam. A Média bloco C (§14–17) e a pílula «na parede» esperam por isto.

### Plano por rondas (por esta ordem)
| # | Ronda | Faz | Prova no fim | Estado |
|---|---|---|---|---|
| 1 | U-WC2-PLAN (L, só plano; líder Opus) — ✓ feito e aceite 22 Dez (6841538) | junta este §11 + MD-188/189/195/226/227/233/234/250/270/276/321/325/332 + `_estudos.md` + Lab «Safe standing spots» num plano das 5 dimensões (design · código · Editor · dados · settings), com a hierarquia, os clientes e as demos | §12–§19 abaixo; opções e pesquisas em `TestEvidence/rounds/U-WC2-PLAN/plan.md` | **plano feito 22 Dez, espera o teu OK** (Q1–Q7 no §19) |
| 2 | U-WC2-STUDY (skill `design-study`) | as 10 maquetas do §19 | folha na página de revisão | depois da 1 |
| 3+ | rondas de build | por fatias, pela ordem do §19 (motor primeiro, depois a pele, depois os clientes) | prints 4 looks + testes | depois do teu OK à 2 |

### Decisões em vigor (as de antes, confirmadas, e as de 22 Dez)
- **Hierarquia** (MD-188/189, rec. de 12 Dez, falta o teu OK na U-WC2-PLAN): parede no mundo › zonas › lugares (POIs) › peças (On tap, blocos, média pousada, Azu); cada pai decide que filhos se veem em cada estado (repouso, On tap, dentro, a pousar, parede a animar, perdida). O contentor de hoje (§1–10) passa a ser o nível «peça».
- **Página no mundo = a mesma para todos os tipos** (MD-226/229/249): mesma cabeça, barra de itens e painel; muda só o verbo de cada tipo (MD-216/230: foto/vídeo/áudio/então-e-agora = encaixar; 3D = flutuar sobre um anel; 360 = janela; animação = por cima/passar). O cliente só entrega dados.
- **Ajudas de encaixe completas, já no contentor** (22 Dez): contorno dourado, seta para o sítio, guia de borda quando o sítio sai do ecrã, encaixe sozinho a ~10 % à vista, flash + cantos + vibração leve (MD-121/124/250). Os jogos («Put it in place») **não fazem ajudas próprias**: só desligam algumas, conforme a dificuldade (opção do contentor).
- **Ajudas de posição do visitante** (22 Dez, novo): além de apontar o telemóvel, o contentor diz ao visitante onde se pôr: «chega-te para trás», «um passo para a direita»… Cada peça pode ter uma distância ideal (ex.: uma foto grande de Lisboa a ~6 m, a Praça do Comércio a ~2 m). Base: os «Safe standing spots» do Lab (`D.wall.spots`, `tooCloseM`).
- **Editor do developer** (22 Dez, novo): definir com facilidade os cantos da imagem na parede, pontos de ancoragem de um modelo 3D e a posição/distância ideal do visitante. Desenho do editor na U-WC2-PLAN (hoje só existem `w:` + `WorldShowFrameRule`, MD-180, MD-332).
- **See through** (22 Dez): ao vivo usa a câmara, com a imagem a encaixar sozinha no seu sítio da parede; offline usa a foto da parede. Só os itens que encaixam na parede o têm (foto, então e agora, animação; MD-230); vídeo, áudio, 3D e 360 não.
- **Parede perdida** (MD-234, o mais novo, ganha ao texto velho do `_media.md` §17): fora da parede ≥ 1 s as peças esvaem-se em 300 ms e ficam ancoradas; ≥ 4 s uma pergunta: «You're not pointing at the wall.» / «Turn back to the wall and don't miss a thing. Or do you want to see it all on screen?» [See it on screen] [Continue on the wall]. Nunca salta sozinho.
- **Festa do encaixe dourada no Premium** (selo + faíscas): exceção escrita à regra do dourado (22 Dez; `_app-tab.md`).
- **Peças da parede inertes** (22 Dez, novo): enquanto o visitante mexe numa peça sobre a parede, os marcadores e pontos de toque da parede ficam inertes. Estado gerido pelo contentor (pai), não por cada página.
- **Fundo quando a imagem encolhe no ecrã inteiro** (22 Dez, por estudar na U-WC2-STUDY): opções (a) a própria imagem desfocada a encher (MD-321, já usada no palco) ou (b) transparente, a câmara atrás com os marcadores da parede inertes («sensação RA»). Rec.: (b) ao vivo, (a) offline.
- **«Impressora»** (MD-195/325): ao rolar o painel, a imagem sai inclinada do bordo de cima da doca, voa e pousa no seu sítio (ou flutua); no máximo 3; rolar para trás devolve-a. Precisa de `WorldFlyRule`.
- **Pontos dentro de um item** (22 Dez): ficam na peça do kit `TsPointLayer` (o ponto fora do recorte espera na borda e toca-se). Tratar o item como um mundo próprio com ajudas para o mover: **não** (complexidade sem ganho). Se for preciso, mais tarde: tocar num ponto na borda leva a imagem até ele (uma opção do `TsPointLayer`).
- **Anel dourado do tipo «na parede» no Playful** (pergunta da FIX-C): decide-se aqui, com as peças da parede todas juntas.
- **Mais tarde, por esta ordem** (22 Dez): Compose (é do Álbum, MD-78) e o jogo de encaixe (Jogos) só depois do contentor v2 estar feito.

## 12. v2 · hierarquia e estados (U-WC2-PLAN, rec.)
Numeração: o nó «In the world» é hoje **1.2.8** (o §4 e as MD velhas dizem 1.2.11). Opções e pesquisas: `TestEvidence/rounds/U-WC2-PLAN/plan.md` §1.
- **Quatro níveis, cada pai decide os filhos com uma regra pura:** **Parede no mundo** (`WorldLayer`, existe: 1 passe por frame, faixa, níveis app/parede; ganha o estado da parede, o «inerte» e o orçamento) › **Zona** (`ZoneWorldGroup`: só dados e endereço `w:<zona>` até o 1.º cliente, Animate ou Histórias) › **Lugar no mundo** (`PlaceWorldGroup` + `PlaceGroupRule`, um por POI; o D8 «um painel por lugar» muda-se do `WallPanelView` para aqui) › **Peça** (o contentor de hoje: `WallPanelView` + adaptador; adaptadores novos `PictureQuadContent`, `Object3DContent`).
- **Filhos do lugar** (MD-188): identidade (marcador + nome · região · modelo · animação; a «principal» escolhe-se no Editor) · On tap · as peças da página (cartão/About) · média pousada · lugar do Azu.
- **Orçamento da parede** (MD-196): no máximo 1 Encaixar + 1 Sobrepor + 3 Flutuar + 1 Passar ao mesmo tempo; o mais velho volta à doca (`WorldBudgetRule`).
- **Peças inertes** (22 Dez): `WorldLayer.Hold()` (contagem; quem mexe numa peça ou a está a pousar pede-o, larga-o no fim); enquanto houver um, os toques de `MarkerSelectable`, `MarkerClusterSelectable` e `WallShowTargets` não fazem nada. Nenhuma página o faz à mão.

| Estado do lugar | Identidade | Região | On tap | Peças da página | Média pousada | Azu | Outros lugares |
|---|---|---|---|---|---|---|---|
| Repouso | ✓ | — | — | — | — | casa | ✓ |
| On tap | ✓ escolhido | ✓ | ✓ | — | — | ao lado | cedem pela escada (WP-48) |
| Dentro (página no mundo) | ✓ escolhido | ✓ | sai (D8) | ✓ | a do item | ao lado da peça | esbatidos |
| A pousar | ✓ | contorno tracejado do sítio | — | doca | a chegar, com ajudas | olha para o sítio | inertes |
| Parede a animar | escondida | — | — | doca | sobreposição | — | escondidos |
| Fora ≥ 1 s / perdida | esvai 300 ms, ancorada | esvai | esvai | a doca fica | esvai; a relocalizar Encaixar → Flutuar (MD-210) | — | esvaem |
| A mexer numa peça | inerte | — | — | — | — | — | inertes |

## 13. v2 · ajudas de encaixe (dono: o contentor, nunca a Média nem os Jogos)
- **`SnapAidRule`** (puro, `Wall/Runtime/Rules/World`): entra o quad do sítio projetado (`WorldShowFrameRule.Project`) e a faixa; sai **Guiar** (sítio fora do ecrã → guia de borda, `EdgeGuideRule`) · **Alvo** (contorno tracejado dourado + seta da peça ao sítio) · **Encaixado** (≥ 10 % da área do sítio à vista, MD-121) com um só evento `Snapped` → clarão + cantos (`TsShowFrame`) + toque leve + cue `snapped` + `CelebrateEffect`. Sem `w:` = Flutuar, sem ajudas (MD-250).
- **Encaixe único** (22 Dez, revisto em §20): uma só regra pela sobreposição da peça com o sítio (ajuda 10 %, jogos mais); o visitante nunca precisa de acertar ao milímetro.
- **Interruptores por cliente:** quem chama passa uma máscara `PlacingAids {outline, arrow, edge, autoSnap, snapArea, celebrate}`; por omissão tudo ligado (a visita). Os Jogos («Put it in place») só desligam partes por dificuldade; nunca fazem ajudas próprias.
- **Verbos** (`WorldMediaRule`, MD-196/216): Encaixar no `w:` · Flutuar perto do lugar (profundidade 1-3) · Passar num caminho · Sobrepor sobre a peça encaixada.
- **O item no seu sítio: 3 pontos** (22 Dez, substitui os 4 cantos): o developer marca 3 pontos no item (ex.: o topo da torre, a base do prédio, um canto da parede) e os mesmos 3 pontos na foto da parede; 3 pares chegam para a posição, a rotação e a escala, igual para uma imagem e para um modelo 3D. Um 4.º par é opcional e só serve para mostrar o erro. Sem pontos: a caixa do `w:`. O See through offline recorta a foto da parede pelo mesmo ajuste.

## 14. v2 · posição do visitante
- **`StandingRule`** (puro, `Wall/Runtime/Rules/Session`, ao lado do `LookAwayRule`): entra a pose do telemóvel face à parede e o sítio ideal da peça; sai OK · «Step back» · «Come closer» · «A step to the left/right», com histerese (0,2 m) e espera de 1,5 s.
- **Distância ideal por peça** (22 Dez, a regra simples dele): a peça deve ocupar uma fração `f` do ecrã (por omissão 50 %, entre 40 e 60 %, token da 1.2.8). Para caber a largura: `d = L / (2·tan(hfov/2)·f)`; para caber a altura, o mesmo com a altura e o `vfov`; fica a maior das duas distâncias (a peça cabe inteira). Uma conta leve, sem rastreio extra; o developer pode pôr a sua distância. O sítio ideal é preso aos **sítios seguros** da parede (Lab `D.wall.spots`, «Too close» 1 m); fora deles, o mais perto.
- Uma pílula de cada vez sob a linha de cima (`TsNotice`), nunca por cima de uma frase do Azu; o Azu pode dizê-la antes de um passo do tour (Lab).

## 15. v2 · vista da parede, See through, fundo do ecrã inteiro
- **`WallViewRule`** (puro, sobre `ArSessionRule` + `LookAwayRule`): Na parede · Ao lado (guia de borda) · Fora ≥ 1 s (as peças esvaem-se 300 ms, ancoradas; a doca fica) · Fora ≥ 4 s = a pergunta do MD-234 · Perdida (mesmo caminho, «Point at the wall to find it again») · A relocalizar (Encaixar mostra-se Flutuar até ao próximo sucesso, 300 ms). **`OffWallFlow`** (Wall) aplica-o ao `PlaceWorldGroup` e pede a pergunta ao `ArPopHost`: um `TsNotice` com 2 ações [See it on screen] (tonal) · [Continue on the wall] (principal); espera o fim da frase do Azu; Continue = não volta neste lugar nesta visita. Nunca salta sozinho.
- **See through** (só Encaixar: foto, então e agora, animação): ao vivo = a própria peça no seu sítio na parede, translúcida sobre a câmara; offline = a foto da parede recortada pelo mesmo ajuste dos 3 pontos por trás da moldura. Um só dado (os 3 pares de pontos) serve os dois.
- **Fundo do ecrã inteiro** quando a imagem encolhe: rec. (b) transparente com a câmara e os marcadores inertes ao vivo, (a) a própria imagem desfocada offline (MD-321); decide-se na folha da U-WC2-STUDY.

## 16. v2 · voo, impressora e a página no mundo
- **`WorldFlyRule`** (puro, MD-329): retângulo de origem no ecrã → pose na parede ao longo de t; 300 ms (interruptor), 400 ms (item a item), 450 ms (impressora), rasto; uma correção do rastreio a meio move o alvo; Reduzir movimento = aparece no sítio.
- **`WorldPrintRule`** (puro, MD-195/325): posições das imagens no texto rolado → sai · a voar · pousada · volta; usa o orçamento (≤ 3 a flutuar). Clientes: o About (Cartão) e a Média.
- **No mundo o item separa-se do painel** (22 Dez): o painel (doca) ajusta-se como o visitante quiser; o item vive na parede, com o seu tamanho e, se o verbo deixar, a sua escala mudada por pinça.
- **Página no mundo = o esqueleto do item (U-KIT-ITEM) em `PagePlace.World`** (MD-226/229/249): o bloco do item passa a peça (verbo do tipo); a aba de comandos debaixo da peça (rec.: uma opção `Form` do `TsCommandRows`, não uma peça nova); a doca = o mesmo painel de descrição com os 2 ímanes; «Full» = o estado de ecrã inteiro da mesma página, sair repõe o mundo como estava. O cliente só entrega dados.

## 17. v2 · Editor do developer (fácil: zero trabalho por omissão, ≤ 3 cliques para mudar)
- **5.1 › um registo › In the world** (existe: verbo): + *Its place on the wall* (escolher `w:` + «Match 3 points»: o item à esquerda, a foto da parede à direita; tocar num ponto do item e depois no mesmo ponto da parede, 3 vezes; o erro aparece em cm; vazio = a caixa do `w:`; «Show in Scene»), igual para imagem e 3D, em vez de cantos e âncora separados (`size_m`, `stands` ficam) · *Best seen from* («Auto ≈ 5,8 m» a cinzento ou valor próprio; «Stand here» põe a câmara do Editor lá) · ▶.
- **0.5 Scene view › Handles** (existe): + cantos de uma média, âncora de um modelo, sítios de pé (espelham as linhas; um arrasto = um Desfazer).
- **1.2.8 In the world** (existe) + grupos: Place states (só leitura) · Placing hints · Off the wall · Flight · At once · Visitor position · Full background · Media in the world (só leitura); cada grupo com ▶ para a sua cena de demo. **2.5** = os mesmos campos vazios.
- **3.1.3 Standing** (sítios seguros, Too close, sítio do espetáculo) · **3.3.2** + «Main on the wall» (MD-188) · **3.3.5** as peças do lugar · **8.2 Terms** as palavras novas · **9** avisos (Encaixar sem sítio; sítio ideal fora dos sítios seguros).
- **Demos na tab App:** um palco de dev no Panorama impresso (`IWallDemoStages`, como o LOD demo), uma cena por estado; o ▶ das linhas da 1.2.8 abre-a. Simples mas realistas: são as mesmas regras e peças que os clientes chamam.

## 18. v2 · dados e settings
- **app** `app/world.json` (+ `placing`, `off_wall`, `fly`, `budget`, `standing`, `full_bg`) › **parede** `world.json` (alteração, mesma forma) + `wall.json › standing {spots, too_close_m, show_spot}` › **zona** `zones/<id>.json › world` (reservado) › **lugar** `places/<id>.json › world.identity` › **peça** `MediaWorld` (existe) + `match[3] {item, wall}`, `stand_m`; `MediaModel` + `match[3]` › **jogo** `games/<id>.json › aids` (mais tarde) › **visitante** só sessão (`WallPanelState`, peças pousadas, `off_wall.continued[lugar]`).
- **Settings** (grupo 3 «A parede»; espera a U-SET1): uma chave nova `wall.hints` (bool, ligada; contorno, seta e pílulas de posição); `wall.pointers` (existe no plano) liga o guia de borda. Lidas: `motion.reduce`, `sound.vibration`, `sound.cues`, `media.place`. Não são chaves: o encaixe, a pergunta, o «Continue» por lugar (memória), as ajudas de um jogo, a distância ideal.

## 19. v2 · plano final por rondas (em vigor; 23 Dez)
Este é o plano único: junta §11-§18, §20-§20e (o mais novo ganha) e as rec. da STUDY3/STUDY4 onde ele não comentou. Cada decisão está numa só ronda; o §20 fica só como registo. Mapa do kit e dos esqueletos: `TestEvidence/rounds/U-WC2-REPLAN/plan.md`. Clientes: §19b. Por decidir: §19c.

### Regras de todas as rondas (escritas uma vez, valem em cada linha abaixo)
- **6 dimensões:** cada ronda diz design · código · Editor · dados · settings · navegação; o plano do worker marca cada uma «do esqueleto» / «feito aqui» / «n/a + porquê».
- **Design:** só peças e tokens do kit que existem; opção nova numa peça do kit só se ≥ 2 clientes a pedem; o que só o contentor usa é peça do contentor (`Wall/Runtime/Panel/World`), pintada com tokens do kit; ícone novo = função nova no kit (`TsIcon`, registo `TsIcons` depois da U-ICONS-1); pormenores de aspeto → folhas de opções da U-WC2-7, nunca valores inventados nem maquetas no Lab.
- **Código:** no esqueleto do contentor (`WorldLayer`, `PlaceWorldGroup`, `WorldPiece` + regras puras (nome em …Rule) com EditMode), nunca num cliente (`WorldOwnerGuardTests`, kit_lint §14).
- **Demo antes do cliente:** cada ronda acaba com o seu estado no `WorldStatesDemo` (▶ da 1.2.8) e prints nos 4 looks; os clientes (§19b) só chamam.
- **Área livre da câmara** (§20d): um só retângulo, dado pelo `WorldLayer.Band`: entre a barra de topo/pesquisa (+ pílula), a doca ou folha aberta e a barra de navegação/do item, menos as peças laterais registadas (Azu, controlo do tempo). Chevrons, brilho, peças encostadas, arranjo, boneco e planta usam as bordas dela, nunca as do ecrã. A UI de ecrã (pesquisa, navegação, doca) fica sempre por cima das coisas do mundo, chevrons incluídos.
- **Toque:** quem fica com cada gesto = tabela do §3 (o 1.º dedo decide: peça · painel · parede).
- **Parede plana** (offline: o visitante vê a foto da parede no telemóvel; `FlatWallView`, câmara ortográfica; `WallPanelFrame` serve as duas): o mesmo contentor sobre a foto: pousar, encaixe, festa, barra, controlos da peça, ✕, Repor, arranjo, Follow/Stay e chevrons ao fazer pan/zoom funcionam igual. Não existem lá: posição do visitante (boneco, pílula, «Best seen from»), perda/pergunta/«Wall found», planta, braços em baixo. Inclinar e profundidade: desligados (rec., §19c). Cada ronda prova a sua parte na parede plana com 1 print, ou escreve n/a.
- **Settings de todas:** `motion.reduce` (sem inércia, voo, pulsar nem correr), `sound.vibration` e `sound.cues` pelo `TsTap`/`UiCueService`; chave nova só com linha no `settings/keys.md`.
- **Dados:** `app/world.json` (1.2.8) › `world.json` da parede (2.5, a mesma forma, vazia = a da app) › célula do cliente › sessão do visitante (nunca gravada). Cada número abaixo tem a sua linha na 1.2.8 para afinar no aparelho.

### Feito
| Ronda | Commit | Ficou |
|---|---|---|
| U-WC2-PLAN · STUDY · STUDY2 · REPLAN · STUDY3 · STUDY4 | 6841538 · 760110f · 29bccc9 · — · 4892122 · bced754 | plano, 4 folhas de maquetas, comentários dele (§20-§20e); Q1-Q7 do plano seguidas pela rec. |
| U-WC2-1 hierarquia + guardas (M) | eff118f | `PlaceWorldGroup` + `PlaceGroupRule`, `WorldLayer.Hold/Place`, `WorldBudgetRule`, D8 no grupo, `IWorldStage`, guarda, 1.2.8 Place states + At once, palco `WorldStatesDemo` |
| U-WC2-2 pousar (L) | 4234596 | `SnapAidRule` (uma regra de sobreposição, 10 %), `group.Lay` + `PlacingAids`, `PictureQuadContent`, `TsShowFrame` target, `TsComet` Ribbon, `EdgeIndicatorView` Icon/Anchor, `TsHalo` Edged, aspeto por estado, 1.2.8 Placing hints, 5.1 escolhe `w:` |
| U-WC2-3 vista da parede (M) | 5adf5c0 | `WallViewRule`, `OffWallFlow`, `ArPopHost`, pergunta 1× por lugar (forma e palavras mudam na 8d), `TsNotice` Column, 1.2.8 Off the wall |
| U-WC2-4 voo, impressora, barra (M) | 29274be | `WorldFlyRule`, `WorldPrintRule`, `TsCommandRows` Form World, `WorldRow.Dock`, ‹ e sair da página devolvem à doca |
| U-WC2-5 posição (M) | f543671 | `StandingRule/Flow` (campo de visão real), pílula «Move this way» 1×/30 s, Too close, 3.1.3 / 1.2.8 / 5.1 Auto; galeria = uma entrada Snap; o chevron 2D da pessoa sai na 8i |
| U-WC2-8a festa ao reencaixar + barra (S) | 4437b5b | arrastar uma encaixada para fora, `Party` Full/Soft/None, barra dobra aos 4 s (`Folded`) |
| U-AR-NOZOOM (M) | ebd0c55 | zoom da câmara e Zoom on Select saem; a parede plana guarda a pinça da foto 1-6× (a sua lente e a distância do LOD seguem a pinça) |
| U-WC2-8b direção verdadeira (M) | a61ea08 | `EdgeGuideRule.Bearing/Toward/Along` (ângulo do centro da área livre, uma regra atrás, canto a 15 %), `EdgeIndicatorView` Angle (chevron + disco + elipse num bloco, dentro da área livre; token `--ts-cmp-edge-glow-toward`), banda = um retângulo, laterais e Azu = obstáculos (`PieceClear` + espaço do chevron), ajudas por baixo da UI de ecrã (`WorldLayer.WorldRoot`), `AppGlassHost` lê `WorldLayer.OnScreenPx`, demo `WorldStatesDemo.Toward`; o `ChosenPlaceGuide` passa ao Angle na U-CL-GUIDE-WORLD |
| U-WC2-8g mexer na peça, núcleo (L) | d9e490e | `PiecePose` + `PieceTransformRule` (limites, ímanes, eixo travado, chão de 44 pt pela peça direita), `PieceGestures` (1.º dedo decide; os toques na barra são da barra, arrastar passa à peça), `PieceControlsView` (✕ · escala · Repor), Repor/duplo toque + aviso «Reset · Undo» 4 s (`PieceResetToastView`), ✕ voa para a doca, ‹ fecha os controlos primeiro, 1.2.8 Handling, demo Handling (vistas + órbita só no Editor); íman da posição puxa sem vibrar |
| U-WC2-8c ajudas permanentes Follow/Stay (M) | — | `PlacingAids.Hold {Follow, Stay}` (`Visit` = Follow; `Game`, `Compose` = Stay; o «Stays on the wall» da 1.2.8 vira a visita para Stay), `SnapAidRule.Keep/Share/Follows` (descola < 50 % do sítio na área livre durante 0,3 s, volta a ≥ 60 %, festa Soft `SnapCause.Back`), `WorldPiece.Away` (repouso da Guide, desliza; volta pelo voo do settle), `WorldLayer.Active` (a última posta ou tocada; as outras ficam) e `Lowered` (`LookAwayRule` na inclinação da câmara: ainda descola, nunca volta, congela no vidro, sem chevron), sítio com o centro ainda na área sai pelo lado mais perto (`EdgeGuideRule.Nearest`), tamanho com easing no voo, espaço do chevron entre a peça e a borda da área, encontrada com o sítio fora fica Away, parede plana sem posição do visitante (`StandingFlow`: sem chevron de pessoa nem pílula), peça mexida nunca puxada para a borda, `placing {hold, keep_share, back_share}`, 1.2.8 / 2.5 After it snaps + Lets go under · Comes back at, demo `WorldStatesDemo.Hold/TurnAway` |
| U-WC2-8f várias peças: arranjo (M) | — | `WorldArrangeRule` (puro, em pontos da área livre: só a flutuar o bloco começa no topo da área, centrado no sítio (maquetas s1/s2/s9), a mais antiga à profundidade 0 e cada nova 10 cm à frente; com âncora a 1.ª fica 10 cm à frente dela; sem área ou sem altura todas voltam (`Back`, nunca um lugar vazio); peça mexida = obstáculo, a voltar = nada (`RoleOf`); uma altura comum, grelha colunas × linhas pela maior peça, a mais nova à direita e 10 cm à frente tapa 10 % da anterior, linhas nunca sobrepostas (cada uma guarda a faixa da barra), sem espaço sobe 10 % de cada vez até 50 %, depois a mais antiga volta à sua miniatura; encaixada = âncora com o espaço ao lado), `WorldLayer.Arrange` único dono (re-arranja só quando o conjunto ou ao alto/deitado mudam; desliza com a duração do Switch), peça mexida sai e passa a obstáculo, `WallPanelView` evita as peças pousadas, encolhe pela escada do Fit e, se nem assim cabe, levanta `Crowded` e o `PlaceWorldGroup` põe-no na doca (`Docked`; volta quando há espaço), sai a escada `FloatSlot`/`RestScales`, `PieceFollow` (o bloco Follow da 8c sai do `WorldPiece`), `arrange {overlap, overlap_max, step_cm}`, 1.2.8 / 2.5 At once: Overlap · Overlap at most · In front by + ▶ por caso, demo `WorldStatesDemo.AtOnce` (7 casos) |

### Por fazer, por esta ordem
**R1 · U-WC2-8b ✓ (a61ea08; ver «Feito»).** Para a U-WC2-7: tamanho e pulsar da elipse (hoje 180×64 pt, cortada na área), bloco a 45° ao lado da peça em vez do canto (maqueta d1), peça a 90° encostada ao Azu.

**R2 · U-WC2-8g ✓ (ver «Feito»).** Abertos: (a) o marcador do lugar fica à frente da sua peça pousada → regra da escada (marcador por baixo da peça pousada) no `MarkerOverlapResolver`, ronda própria dos marcadores (rec. sim; pergunta a ele); (b) a barra abre dentro da peça quando não cabe por baixo → afastá-la enquanto se mexe (`CommandRowsWidthRule`, rec. sim, numa ronda da barra); (c) na parede plana o Azu tapa o canto da peça → U-WC2-7. Texto original da R2 abaixo, como registo.

**R2 (registo) · U-WC2-8g · mexer na peça, núcleo (L)**
- Faz: `WorldPiece` guarda uma `Pose` (posição, rotação, escala), já não um centro no plano. Gestos sempre ligados, sem modo (§3): 1 dedo move (no plano paralelo à parede, à profundidade da peça) · pinça escala 0,25-4× (nunca < 44 pt no ecrã) · 2 dedos inclinam como uma bola (eixo perpendicular ao arrasto pelo centro; ~15°/cm; inércia 0,3 s; foto ±75°, 3D livre) · torção roda no plano · duplo toque = Repor. **Ímanes** perto do automático em cada ação: posição ~10 cm, rotação ~10°, inclinação ~3°, escala ~10 %, com toque leve; reencaixa só com sobreposição ≥ `snap_overlap` **e** dentro dos ímanes (festa suave). **Controlos à volta da peça** (à parte da barra de baixo, que fica com os botões do tipo e os comuns): ✕ em cima à esquerda; em cima à direita, em coluna, **escala** (ícone «arrastar para crescer/encolher», nunca o do ecrã inteiro; arrastá-lo com 1 dedo escala) e **Repor** (o lugar do meio fica para o «mover» da 8h); um toque na peça mostra-os, somem ~2 s depois de parada; Repor aparece suave assim que a peça difere do automático e fica até se repor. **Repor** = volta ao modo automático e limpa posição, tamanho e rotação (desfazer: §19c). **✕** tira a peça do mundo (voa para a doca, 300 ms); a página e a doca ficam; tocar na miniatura da doca (ou rolar até ela) volta a pô-la.
- Design: `TsIconButton` glass s (`close` + funções novas `scale`, `reset`); segurado = `TsHalo` Edged (existe); botões sem palavras.
- Código: `PieceTransformRule` (puro: deltas → pose, limites, ímanes, inércia, reencaixe 3D) · `PieceGestures` (lê os toques, um `ScreenUIHit.Claim`) · `PieceControlsView` (peça do contentor) · `PlacingAids.Handle {Move, Size, Tilt, Twist, Depth, Close, Reset}` (máscara para Jogos e Compose) · `WorldLayer.Hold` enquanto se mexe.
- Editor: 1.2.8 › grupo novo **Handling**: Size range · Turn speed · Tilt at most · Magnets (position, rotation, tilt, size) · Controls hide after · ▶.
- Dados: `app/world.json › handling {size_min 0.25, size_max 4, turn_deg_cm 15, inertia_s 0.3, tilt_max 75, magnet {pos_cm 10, rot_deg 10, tilt_deg 3, scale 0.1}, controls_hide_s 2}`; a pose do visitante = sessão.
- Settings: `motion.reduce` (sem inércia), `sound.vibration` (toque dos ímanes) · Navegação: estado da mesma página; ✕ = peça para a doca, a linha do caminho fica; ‹ fecha primeiro os controlos abertos, depois devolve as peças (`ReturnLaid`).
- Demo: estado **Handling** + linha **View** no ▶ (Front · 45° esq./dir. · Side · Between piece and wall; `DemoViewRule` em Dev pela pose do `MockLocalizationProvider`) + Alt+arrastar orbita a peça (`DevCameraInput`; nunca nas builds).
- Aceitação: cada gesto real (PlayMode, toques) muda só o seu eixo, dentro dos limites · ímanes e reencaixe nos 2 lados de cada limiar (EditMode) · duplo toque e Repor voltam exatos · controlos com um toque, somem aos 2 s, Repor fica · ✕ → doca e a miniatura repõe · prints Front/45°/Between × 4 looks + parede plana.

**R2b · U-WC2-8b2 (S, depois da 8h):** brilho da borda sem recorte, por baixo da UI, chevron encostado à borda da área da câmara, pulsa com o chevron (§20f). **R2c · U-WC2-8QA (M, depois da 8b2):** teste real de mexer na peça em casos limite + prints do marcador e da barra (§20f).

**R2c · U-WC2-8QA · feito 24 Dez:** 13 casos com dedos reais (`PieceHandlingQaTests`; traços e notas em `TestEvidence/rounds/U-WC2-8QA/`). Corrigido no esqueleto: inclinar = graus por cm **de dedo** (antes por cm na parede: 75° em 0,3 cm a 0,6 m; a linha Turn speed passa a «deg per finger cm», 15); o eixo de 2 dedos trava pelo caminho dos dedos (uma pinça ou torção com um dedo parado já não inclina); arrasto rasante (vista de lado) espera em vez de saltar; levantar um dos 2 dedos: o que fica continua a mover, sem salto; uma peça rodada com 2 dedos ficava «agarrada» e nunca reencaixava; reencaixe depois do 1.º só dentro do íman da posição (§19 R2), antes bastava a sobreposição (um arrasto de 15-20 cm voltava sempre ao sítio). Medido (`speeds.txt`): inclinar 15°/cm de dedo a 0,6-2,5 m e a 45°, inércia ~2,8° em 0,24 s, torção 1:1, pinça 1:1, mover e setas x debaixo do dedo (0,05-0,21 m por cm conforme a distância). Abertos: íman da torção a 90° (maqueta m5) não feito, só 0° (§19 R2); a inclinação não volta a 0 à mão (íman 3°: só Repor) → afinar no aparelho (R12); a barra que não cabe por baixo abre **dentro** da peça e fica sob o Azu e o «Through time» (print `real_states.jpg`), os chevrons de andar ficam por cima da peça → ronda da barra / U-WC2-7; o marcador do lugar à frente da peça pousada (print) → ronda dos marcadores.

**R3 · U-WC2-8h · mover em 3 eixos, profundidade, fantasma (M) · ✓ 24 Dez (48f3684)**
- Faz: botão **mover** (coluna da direita, entre escala e Repor) mostra 3 pares de setas 3D translúcidas relativas à peça (x vermelho, y verde, z azul); arrastar uma seta move só nesse eixo (z = para o visitante / para dentro da parede); toque fora ou ~6 s parado fecha. Profundidade −0,5 m…+2 m, nunca a < 0,3 m da câmara; à frente da parede, sombra suave que cresce com a profundidade; a parte atrás da parede = fantasma (~45 %, bordo tracejado, recorte no plano da parede); entre a peça e a parede vê-se o verso (espelhado, esbatido).
- Design: cores `--ts-danger` / `--ts-positive` / `--ts-accent`; alfas novos `--ts-cmp-gizmo-alpha`, `--ts-cmp-piece-ghost` (valores na U-WC2-7); função de ícone nova `move`.
- Código: `PieceGizmoView` (peça do contentor) · `PieceTransformRule` + eixo e profundidade · `PictureQuadContent` com 2 faces + recorte no shader.
- Editor: 1.2.8 › Handling + Depth range · Dados: `handling {depth_behind_m 0.5 (distância positiva atrás da parede; uma célula vazia não guarda negativos), depth_max_m 2, near_m 0.3, gizmo_hide_s 6}` (U-WC2-8h) · Settings: `motion.reduce` · Navegação: ‹ fecha primeiro o gizmo.
- Demo: Handling com View «Between piece and wall» e órbita.
- Aceitação: cada seta move só o seu eixo · limites de profundidade e da câmara · fantasma só na parte de trás · verso visto de entre · parede plana: o mover só mostra x/y · custo de frame no tablet anotado · prints 4 looks.
- **Feito 24 Dez:** setas nos eixos da parede (azul na diagonal quando de frente); limite perto da câmara guarda o lado durante todo o arrasto; o dedo da seta conduz e termina o gesto; direção e método fixos no início; malhas só refeitas quando mudam, 0 B de lixo por frame (1,5 ms em repouso, 2,5 ms a atravessar); peça fora da parede já não é puxada para a borda (só a encaixada). **Abertos → U-WC2-7 / U-KIT-HELPERS:** setas dominam peças pequenas ou inclinadas (aspeto na folha / nos Helpers); botão Mover tapa a ponta +x; na parede plana o toque do expandir tapa o Mover; moldura tracejada da 8g segue a pose automática; sombra fraca a 60°; cunha preta da foto calma a 45°; placeholders `ShadowGrowPerM`, proporções das setas, `--ts-cmp-gizmo-alpha`, `--ts-cmp-piece-ghost`.

**R4 · U-WC2-8c · ajudas permanentes Follow/Stay (M) · ✓ 24 Dez (ver «Feito»)**
- Faz: `PlacingAids.Hold {Follow, Stay}`. **Follow** (visita, por omissão): a peça ativa que o visitante não mexeu fica no sítio enquanto ≥ 50 % dela está na área livre; abaixo disso 0,3 s descola e pousa 100 % visível na borda mais perto, no ângulo verdadeiro, com o chevron do telemóvel e o brilho; volta (voo + festa suave) quando ≥ 60 % do sítio está na área; braços em baixo (Lowered) congela; só a peça ativa segue; uma peça mexida pelo visitante fica onde ele a pôs. **Stay** (Jogos, Compose): encaixa e fica, sai do ecrã com a parede.
- Design: aspeto de repouso que existe + `EdgeIndicatorView` Angle; token `--ts-cmp-placing-rest-share`.
- Código: `SnapAidRule.Keep(share, wasHeld)`; `WorldPiece` descola e recola.
- Editor: 1.2.8 › Placing hints: «After it snaps: Follows the visitor · Stays on the wall» · Lets go under 50 % · Comes back at 60 %.
- Dados: `placing {hold "follow", keep_share 0.5, back_share 0.6}` · Settings: `wall.hints`, `wall.pointers` · Navegação n/a.
- Demo: estado **Follow** (o Mock roda o telemóvel) e **Stay**.
- Aceitação: histerese 50/60 (EditMode) · Stay não segue · peça mexida não segue · Lowered congela · parede plana: pan para fora segue igual · prints.

- **Plano aceite 24 Dez (ronda `rounds/U-WC2-8c.md`):** peça ativa = a última pousada ou tocada (as outras fazem Stay) · Lowered = `LookAwayRule` no pitch da câmara (45° durante 1,5 s), que a 8e reutiliza · `wall.pointers` esconde chevron e brilho · uma peça mexida fica onde foi posta em todos os modos (corrige a falha da 8g) · `hold «stay»` no Editor também põe as visitas em Stay; o Stay de um preset de Jogos/Compose ganha sempre · sem token novo (`--ts-cmp-placing-rest-share` já existe).

- **Pontas da 8c (24 Dez):** `WorldPiece.cs` ~1080 linhas → separar o bloco Follow num ajudante na próxima revisão de saúde do código · prints `standing_*` da parede plana desatualizados (o Standing corre agora em RA) → refazer na próxima ronda que toque no Standing · brilho grande da borda → 8b2/HELPERS · medalhão do lugar à frente da peça → ronda dos marcadores.

**R5 · U-WC2-8f · várias peças: arranjo (M) · ✓ 24 Dez (ver «Feito»)**
- Faz: `WorldArrangeRule` (puro, em pontos da área livre, qualquer aparelho e orientação): cada peça nova ~10 cm à frente da anterior (paralaxe ao andar), tapa ~10 % dela, a mais nova por cima e levantada; grelha que se adapta (colunas × linhas que dão a maior peça: telemóvel ao alto 2 colunas, deitado 3 em linha, tablet 2×2 / 3+1); sem espaço a sobreposição cresce até 50 %, depois a mais antiga volta à doca (orçamento ≤ 3 Float). Uma encaixada é a âncora: as que flutuam arranjam-se à volta e podem tapar ≤ 10 % das suas bordas. O painel do cartão/On tap evita a peça pousada (`WorldSpotRule` recebe-a como obstáculo). Sai a escada `FloatSlot`/`RestScales`.
- Design: aspeto de repouso existente; as mais antigas com a barra `Folded`.
- Código: `WorldArrangeRule`; `WorldFlyRule` deixa de arrumar; `WorldSpotRule` + peça pousada.
- Editor: 1.2.8 › At once: Overlap 10 % · Overlap at most 50 % · In front by 10 cm.
- Dados: `app/world.json › arrange {overlap 0.1, overlap_max 0.5, step_cm 10}` · Settings n/a · Navegação: a peça que volta vai para a sua doca.
- Demo: **At once** com 1-4 peças, só a flutuar e 1 encaixada + a flutuar, nos 4 formatos.
- Aceitação: telemóvel/tablet × ao alto/deitado × 2 casos (EditMode) · 10 % → 50 % → a mais antiga volta · o cartão nunca sobre a peça pousada · parede plana igual · prints.

- **Plano aceite 24 Dez (`rounds/U-WC2-8f.md`):** `WorldLayer.Arrange` é o único dono do conjunto · orçamento fica ≤ 3 Float · re-arranja só quando o conjunto muda ou a área vira ao alto/deitado · peça mexida sai do arranjo e passa a obstáculo · sem espaço o painel do cartão encolhe e depois vai à doca · linhas espelho no 2.5 · degraus de 10 % até 50 %.

- **Pontas da 8f (24 Dez):** a demo do tablet deitado ainda mostra «A step back from the wall» (enquadramento perto demais) → U-WC2-7 · `PieceHandlingSceneTests.Reset_WithItsSpotOffScreen` falhou 1× (8 cm) e passou depois → vigiar (U-HEALTH) · peças não crescem além do tamanho real para encher a grelha (Q1, rec. não; pergunta a ele) · uma peça encaixada que se mexe ou o Guia em movimento só re-arranjam quando muda a identidade ou o ecrã (de propósito).
- **U-WC2-8f2 (24 Dez, por fechar):** `WorldArrangeRule` v2 = parede de quadros (porta do `gallery.js` da STUDY5: principal, 80/60 %, mínimo 3 cm, teto tamanho real, camadas 5/10 cm à frente da principal, escada ar → sobrep. → menores → sobrep. 40-50 % → principal menor → a mais antiga volta), `Was` (fica o que já estava; mexe só nos degraus de alívio: 13 de 36 passos, todos nos degraus de alívio; alvo 6 não atingido), mexidas à mão = `Fixed` (podem ser tapadas), um só limite de tapar (a sobreposição em vigor) para âncora, principal e mexidas, o solver só devolve arranjos que o `Broken` aceita, sem espaço livre dos obstáculos todas voltam, à volta de uma âncora sem espaço por baixo as filas vão para cima, o painel do cartão aberto é obstáculo (a galeria dá-lhe lugar), `TooFar` pede «Come closer» (visitor position), seam `Rank` para a SELECT-1, `arrange {min_cm, at_most}`, `MediaWorld.width_cm/frame` + linhas 5.1 «Size in the world» · «Frame in the world». **Pontas:** no telemóvel o mínimo de 3 cm deixa ~3 peças (a demo Layers passou a encaixada + 2); o `Crowded` do painel já quase não acontece (a galeria cede) e ficou sem teste próprio; o medalhão por cima da principal era dado da sala de teste (marcador `painting_religious` a 30 cm, sentado certo pelo `WorldLayers.Seat`): a demo encosta os marcadores à parede (5 cm) e o teste Gallery verifica que nenhum marcador fica à frente de uma peça; a barra aberta nunca fica sobre outra peça (por cima, senão dentro); o censo só cobre o Panorama; no telemóvel deitado o texto do cartão sobre a barra de pesquisa → U-CL.
- **U-WC2-MARK ✓ (6cec069, 24 Dez):** `WorldStackRule` é o único dono da ordem de desenho no mundo (guarda `WorldStackGuardTests`, 3 exceções com razão); o medalhão do próprio lugar fica meio escondido na borda da peça que não tem a barra e abre o lugar com um toque; marcador libertado volta ao estado de antes. **Pontas:** nenhum print mostra o medalhão escondido (a peça da demo fica ao lado do lugar) → 1 print na U-WC2-7; `OnTapSceneTests…InTheFourLooks` vermelho só na corrida longa (verde sozinho 3×) → U-HEALTH; o resolver e o Tuck mexem os dois na etiqueta → limpar na ronda dos marcadores; `CardOnWallView` ainda tem ordem própria → U-CL-CARD-WORLD; profundidade real vs ordem → U-WC2-STUDY5.
- **U-WC2-MARK (plano aceite 24 Dez, `rounds/U-WC2-MARK.md`):** uma só regra de empilhar no mundo, `WorldStackRule` (foto −100 · linhas −20/−19 · marcas 0 · peças pousadas 10+ · a flutuar 20+, a segurada por último · painel 50 · controlos 60); o medalhão do próprio lugar espreita a meio na borda da peça (`MarkerOverlapResolver.Tuck`), os outros marcadores ficam por baixo; guarda contra `sortingOrder` fora da regra; toque num grupo de marcadores debaixo de uma peça é da peça.

**R6 · U-WC2-8i · boneco 3D da posição (M) · depois da 8f**
- **Avisos da posição junto ao boneco (25 Dez, dele):** «Move this way», «Come closer», «A step back from the wall» (Too close) aparecem ao lado do boneco do visitante, ao centro em baixo da área livre, não na fila dos avisos do sistema no topo. Com as ajudas desligadas o «Too close» (segurança) aparece no mesmo sítio, sem boneco. Ronda U-WC2-8j (S), logo a seguir à 8d.
  - Feito (U-WC2-8j): a pílula sai da doca dos avisos do sistema para a camada dos avisos, no sítio que o `StandingFlow.PillAt` dá: o lugar livre mais perto do boneco (acima primeiro, depois ao lado, ou desviado do que encontra), dentro da área livre, nunca sobre o boneco, as suas setas, o Guia, as filas do ecrã, a barra da peça nem a doca; com as ajudas desligadas o «Too close» fica sem boneco no mesmo sítio.
- **Fechada (25 Dez):** demo «Visitor position» com 7 estados (esquerda, direita, longe, perto, diagonal, chegada, Toward) sobre a parede; diagonais pela `StandingRule.Way(hint, offAlong, offBack)`; 1.2.8 «Shows as: Figure»; Toward com alfa mínimo «still» e brilho fixo.
- **U-KIT-HELPERS-2 (25 Dez):** o boneco (H4-D, `TsHelperFigure` do dono `Helpers`), as suas setas verdes deitadas no chão, a chegada (dourado + ✓) e a ligação ao `StandingFlow` (`Figure`, `WayFor`, `ArrivedAt`; `StandingRule.Way`) já estão feitos; o par 2D saiu. A 8i fica só com os estados da demo «Visitor position» e a aceitação na cena (8 direções, chegada, parede plana n/a, prints). O `Toward` usa a luz da borda da HELPERS-1 na borda da área livre (`Area`), o brilho antigo saiu.
  - Fechada. Regras novas: com a peça na mão ou as setas abertas, a linha do marcador ao seu lugar esconde-se (`MarkerView.LeaderHidden`, posta por `WorldLayer.Tuck`); as setas de mover desviam-se dos botões do kit à vista (`HelperTarget.Avoid`), nunca por baixo deles.
- Faz: `StandingFigureView`: boneco 3D verde translúcido, a brilhar e a pulsar, ao centro em baixo da área livre, sem ligação a uma peça; uma seta 3D sai de debaixo dele e corre na direção certa (esquerda, direita, frente, trás, diagonais); sem mancha. À chegada as setas somem, o boneco fica dourado e sobe um ✓ dourado (CTA), depois some tudo. Substitui o chevron 2D da pessoa (o par da U-WC2-5); o chevron do telemóvel fica na peça; a pílula «Move this way» e o aviso «Too close» ficam.
- Design: `--ts-positive`, `--ts-glow-*`, dourado CTA, ícone `check`; tokens novos `--ts-cmp-standing-size/-alpha`.
- Código: `StandingFigureView` (peça do contentor; câmara de sobreposição ou RenderTexture na UI) ← `StandingFlow` (direção de `StandingRule.Step` + a da câmara à parede).
- Editor: 1.2.8 › Visitor position: «Shows as: Figure» (só leitura) · Dados n/a · Settings `wall.hints` · Navegação n/a.
- Demo: **Visitor position** com o sítio à esquerda, à direita, longe, perto e a chegada.
- Aceitação: a seta certa nas 8 direções · chegada dourada + ✓ uma vez · nunca tapa o chevron do telemóvel · parede plana n/a · prints 4 looks.

**R7 · U-WC2-8d · perda a sério v2, arranque, «Wall found» (M) · depois da 8c**
- Faz: **Apontar para fora** com a parede conhecida: nada se esvai; o Follow e o chevron levam a peça. **Perda a sério** (`Lost`/`Relocalising` a meio da visita): 0-1 s nada; ≥ 1 s o conteúdo da parede esvai-se (marcadores, nomes, linhas, regiões, Wall Life, outras peças pousadas) e a página que se lê fica (a doca igual; a peça ativa ou o painel na parede congela no vidro); ≥ 2 s a pergunta (1× por lugar por visita, espera a frase do Azu, nunca salta sozinha): sobrancelha «Wall lost» + ícone scan, mensagem = a ação «Point your phone at the wall to see everything again.», 2 botões suaves empilhados com ícone, sem CTA nem verde: ✓ «Continue as you are» (fecha; a peça congelada fica; cantos do scan a respirar onde estava a parede + pílula «Point at the wall to see everything again») · `toScreen` «Continue on screen». **Reencontrada:** cantos do scan abrem (700 ms) + vibração leve (festa suave, sem faíscas) e o aviso verde «Wall found. AR is working again.» com OK, que some sozinho aos ~4 s; as peças voam de volta sem festa. **Arranque** não é perda: cantos do scan e, aos 3 s, o aviso com [Use the wall photo] [Keep AR on]; nunca a pergunta nem o «Wall found»; uma página aberta antes de achar a parede mostra a peça no ecrã e voa no 1.º encaixe. O Wall Life espera em Lost/Relocalising.
- Design: `TsNotice` system Column (Status ok no encontrado), `TsButton` tonal + ícones, `TsShowFrame` scan / `ScanFrameView`; nenhum painel novo; a linha do `ArStatusPanelView` no «Labels by opt-in» muda as palavras.
- Código: `ArStatusRule` + `Found` (só Relocalising/Lost → Tracking com `HadWall`), `ArStatusPanelView`, `WallViewRule`, `OffWallFlow`, `PlaceGroupRule.Of(Lost)` (identidade, outros e pousadas esvaem; ativa e página congelam), `EffectDirector` espera em Lost.
- Editor: 1.2.8 › Off the wall: Fades after 1 s · Asks after 2 s (existe) · Found notice for 4 s; 8.2 Terms: `off_wall_title`, `off_wall_line`, `off_wall_continue`, `off_wall_screen`, `ar_found`, `ar_ok`.
- Dados: `off_wall {fade_after_s 1, ask_after_s 2, found_s 4}`; sessão `continued[lugar]` · Settings: `motion.reduce`, `sound.vibration` · Navegação: «Continue on screen» = o lugar Screen da mesma página (`PagePlaceRule.Toggle`, mesma linha do caminho; as peças voltam à doca); ‹ fecha a pergunta.
- Demo: **Start**, **Lost**, **Found** (o Mock perde e reencontra a parede).
- Aceitação: apontar para fora não esvai · perda: 1 s esvai, 2 s pergunta 1×/lugar, espera o Azu, nunca salta · reencontrar: aviso ~4 s + cantos, peças sem festa · o arranque nunca pergunta · parede plana n/a · prints 4 looks.
- Feito (U-WC2-8d): a perda é um estado do `OffWallFlow` (um lugar que entra ou assenta durante a perda junta-se a Lost; o encontrado repõe todos); os avisos do pop AR que o visitante não pediu vão para a doca dos avisos do sistema (`SystemNoticeDock`), empilhados; o boneco e o seu chevron esvaem com a parede; os cantos em espera não têm véu; uma vez por lugar por visita (`AppVisit`); o OK do aviso usa a tinta do aviso (`--ts-ink`).

**R8 · U-WC2-8e · planta da parede (M) · depois da 8d**
- **Fechada (25 Dez):** `TsMiniPlan` forma Wall (placa da pesquisa, barra da parede em cima, visitante e cone à escala por baixo, preso à borda com seta se sair), `WallPlanRule` + `WallPlanFlow` (em cima à direita da área livre, por baixo dos avisos do sistema, nas `ScreenObstacles`), `off_wall.plan_after_s 1`, `wall.minimap` auto/always/off, token `--ts-cmp-mini-plan-wall-size` 120. Parede sem faces: só os lugares.
- Faz: o chevron aponta sempre ao sítio da peça; a planta responde só a «onde está a parede?»: a parede à escala, fixa em cima (os seus lugares, o aberto aceso), o ponto do visitante à distância real e o cone de visão real (campo de visão da câmara), marca de 1 m; em cima à direita, sob a cabeça. Aparece só com a parede conhecida (tracking bom), toda fora da área livre há ≥ 1 s e o telemóvel não baixado; some mal volta alguma parede; nunca com a parede perdida a sério (aí só a pergunta). O Find fica com o seu `MinimapView`.
- Design: `TsMiniPlan` opção **Wall** (2 clientes: 360 e parede; linhas `--ts-media-plan-*`).
- Código: `WallViewRule` + «Away: parede toda fora ≥ 1 s, não Lowered»; `WorldLayer` mostra/esconde; geometria do `WallSession` + pose.
- Editor: 1.2.8 › Off the wall: Wall plan after 1 s · Dados `off_wall.plan_after_s 1` · Settings `wall.minimap` (auto = esta regra · always · off; 1.º leitor) · Navegação n/a.
- Demo: **Away** (o Mock vira para longe).
- Aceitação: aparece ao 1 s e some ao voltar · nunca em Lost · o cone roda, a parede fica · Find igual · parede plana n/a · prints.

**R9 · U-WC2-6 · Editor do sítio na parede (M) · depois da 8e**
- **Fechada (25 Dez):** `WorldMatchRule` (3 pares por mínimos quadrados, ida e volta; o 4.º mede em cm; imagem [u,v], modelo metros locais pela caixa real), `MediaWorld.match`, `PlaceWorldGroup.Spot` (pontos → cantos no troço; sem pontos → a caixa real do `w:`; sem contorno → centro do marcador), Scene: «Place it» e «Match 3 points» (`WorldSpotScene.Gesture`, 1 arrasto = 1 Desfazer, termina em Play/recarregar/fechar), um ▶ na linha In the world, «Stand here» à distância real, 9.6 «Fits with no place» e «Outside the safe spots».
- **Go (25 Dez):** um só campo `MediaWorld.match` para imagem e modelo (não `MediaModel.match`); os dois modos na Scene; um só ▶ na linha In the world (saem os ▶ de Size e Frame); «Place it» também pousa uma peça a flutuar e grava só `width_cm`; 3 pares por mínimos quadrados, o 4.º só mede.
- Faz: `WorldMatchRule` (3 pares ↔ posição, rotação e escala, nos dois sentidos; um 4.º par só mostra o erro em cm), igual para imagem e modelo 3D. Zero cliques: o sítio = a caixa real do `w:` (hoje é o centro do marcador + o tamanho do item). **«Place it»** (por omissão): na Scene (0.5 Handles) o item a 50 % sobre a foto da parede com pegas mover/escalar/rodar; um arrasto = um Desfazer; escreve `match[3]` sozinho a partir dos cantos. **«Match 3 points»** (modo fino): tocar num ponto do item e depois no mesmo ponto da parede, 3×. «Best seen from» (Auto ≈ x m a cinzento, ou valor próprio) + «Stand here» (a câmara do Editor vai lá). 0.5 Handles: cantos de uma média, âncora de um modelo, sítios de pé. 9: avisos (Encaixar sem sítio; sítio ideal fora dos sítios seguros). O Desfazer do «show spot» da 3.1.3 passa a gravar.
- Design n/a (Editor; skill `editor-rows`) · Código: `WorldMatchRule` (`Wall/Runtime/Rules/World`); `PlaceWorldGroup.Spot` lê `w:` e `match`.
- Editor: 5.1 › registo › In the world (Its place on the wall, Best seen from, ▶) · 0.5 Handles · 9.
- Dados: `MediaWorld.match[3] {item, wall}`, `MediaModel.match[3]`; vazio = a caixa `w:` · Settings n/a · Navegação n/a.
- Demo: o ▶ da linha abre o Placing com o item no sítio marcado.
- Aceitação: 1 clique real por tipo de linha · arrasto = 1 Desfazer · 3 pares reproduzem a transformação (ida e volta, EditMode) · o 4.º par mostra o erro · `w:` sem pontos = caixa real · prints do Editor.

**R10 · U-WC2-6b · See through + fundo do Full (M) · depois da U-WC2-6 e da U-KIT-ITEM**
- Faz: **See through** (só Encaixar: foto, então e agora, animação; vídeo, áudio, 3D e 360 não): ao vivo = a peça no seu sítio, translúcida sobre a câmara; parede plana = a foto da parede recortada pelos mesmos 3 pontos, por trás da moldura. **Fundo do Full** quando a imagem encolhe: ao vivo transparente, a câmara atrás e os marcadores inertes; parede plana = a própria imagem desfocada (MD-321).
- Design: `TsGlassSource` (imagem desfocada); alfa do See through = token novo `--ts-cmp-see-through` (valor na U-WC2-7).
- Código: `PictureQuadContent` opção SeeThrough (lê `match[3]`); o Full do esqueleto do item pede o fundo ao `IWorldStage`.
- Editor: 1.2.8 › Full background (só leitura) · Dados n/a (usa `match[3]`) · Settings `wall.photo` (parede plana) · Navegação: Full = estado da mesma página; sair repõe o mundo como estava.
- Demo: **See through** ao vivo e na parede plana; **Full** com a imagem a encolher.
- Aceitação: o recorte coincide com a parede (erro ≤ o do 4.º par) · só os tipos Encaixar o mostram · Full ao vivo deixa ver a câmara, plana desfoca · prints 4 looks + parede plana.
- Feito (U-WC2-6b, plano A): a chave e a régua são do esqueleto (`TsItemPage.UseItem(id, imagem)`, `ItemSeeThroughRule`, palavras `item_see_through`/`item_see_through_done`); o desenho é do contentor (`IWorldStage.Sees`/`SeeThrough` → `WorldLayer` → `SeeThroughView`: um `PictureQuadContent` nos cantos do sítio (`match`, senão a caixa do lugar), na linha Surface, passo `WallSurfaceStep.SeeThrough`); `SeeThroughRule.Offers` = Encaixar + `w:`; na parede plana a peça fica no seu sítio sobre a foto e a vista enquadra-o (`FlatWallView.Look`, repõe ao sair); entra com `--ts-duration` (Reduzir movimento: logo). Fundo do Full: `IWorldStage.Ground` (Camera ao vivo, com `Hold` = marcas inertes; Photo na parede plana = `TsGlassSource` `Blurry` + `Covers` com a imagem). Guardas: `WorldOwnerGuardTests.NoClient_DrawsSeeThroughItself_ItAsksTheWorldStage`, kit_lint §22. Editor 1.2.8 › See through (▶ `SeeThroughDemo`) e Full background. Em aberto: o chevron-guia quando o sítio está fora do ecrã; «um toque na peça fecha a régua» (MD-233): `ItemSeeThroughRule.Event.PieceTap` existe e é testado, mas ainda ninguém o envia — no See through a página cobre o ecrã e fica com os toques, e deixar passar um toque da área livre ao mundo é uma mudança do esqueleto para todos os estados (decidir na U-WC2-7 ou numa ronda do kit); hoje fecha-se com ✓, ‹ ou 4 s parada.

**R11 · U-WC2-7 · pele (M) · depois de R1-R10**
- Só folhas de opções no Unity, nas páginas de demo, escolhas nos tokens: chevron + botão do telemóvel estilo CTA (fundo dourado CTA, chevron sem fundo, mais grosso, sem base preta), elipse do brilho, contorno, fita (seta), pílula, pergunta e aviso «Wall found», inerte, fundo do Full, anel 3D, boneco (cor, brilho), gizmo e fantasma (alfas), See through, controlos da peça (✕, escala, mover, Repor; Repor com palavra só se o ícone não se ler → «Labels by opt-in»), rasto do voo (fraco hoje), Playful claro (ícones da barra no mundo e texto da doca sobre o vidro no contraste do kit).
- Aceitação: folha maqueta | Unity × 4 looks por peça; escolhas só em tokens; nenhuma linha de aspeto num cliente.

**R12 · spike no aparelho (S) · na sessão do tablet (skill `device-session`)**
- Braços em baixo mantém o tracking? · o que dá `None` · tempo em Relocalising e salto do Immersal · falsas perdas em 10 min · afinar 1 s / 2 s, 15°/cm, inércia, ímanes e limites · custo do fantasma (2 faces + recorte) e do boneco no tablet. Valores só nas linhas da 1.2.8.
- **Julgar em movimento no tablet (U-WC2-7b: uma foto parada não decide; valor = o de hoje = maqueta):** sombra com profundidade (`--ts-cmp-piece-shadow-grow`, de frente a peça tapa-a) · setas de mover (`--ts-cmp-gizmo-alpha` é o início da subida, um só frame) · rasto do voo (`--ts-comet-glow-alpha`, `-width`) · luz do boneco (`--ts-cmp-helper-light`) · luz que corre na moldura (`--ts-cmp-piece-frame-run-alpha`, 2 pt no aro).
- **Notas da U-WC2-7b:** o chevron da página da parede (H1, 2 chevrons) fica por cima do título do cartão quando a página encosta à borda (print `skin_edge.jpg`) → afinar com a barra/cartão; pausa do vídeo ao sair da parede não feita (sem dono de vídeo nos Paths).

## 19b. Clientes (cada um: uma chamada + dados; nada de pôr, encaixar, voar ou guiar)
Falta alguma coisa a um cliente → entra primeiro no esqueleto e na demo (§19), nunca no cliente. Prova de cada um: a guarda verde, a sua linha na baseline / `Allowed` a zero, prints do cliente iguais aos da demo. Quando todos migrarem: `WorldOwnerGuardTests.Allowed` e a secção §14 da `kit_lint.baseline` ficam vazias.

| Cliente | A chamada | Interruptores | Sai do cliente (→ 0) | Ronda |
|---|---|---|---|---|
| Página do item da Média no mundo (+ galeria, impressora) | o esqueleto do item (U-KIT-ITEM) em `PagePlace.World` → `group.Lay(item, PlacingAids.Visit(), origem)`; impressora `group.Print(slots, dockTop, aids)`; `media.place` escolhe ecrã ou parede | Visit: todas as ajudas, Follow, `Handle` todo, encaixe 10 % | código de mundo em `MediaItemPage` / `MediaItemPanel` / `FullViewRule`; `CardPreviewStage` (§14, 3 linhas) → §19c | U-KIT-ITEM → **U-MD10 feito** (página no mundo: `TsItemPage.OpenIn(media.place)` → `WorldStage.Lay(WorldAsk)` → `PageItemLaid`: peça presa ao endereço da página, barra aberta (`HoldsBar`) com os comandos da página (`LendTo`), linhas Top/Dock, sítio Inside; ✕ da peça = página no ecrã; Full = peça desvanece (`KeptAway`, `Refade`); See through desvanece a peça do mesmo item e devolve os comandos à página (régua na cápsula); a barra deixa cair teclas inteiras (`TsCommandRows.FitTo`), nunca corta; no muro plano o sítio é enquadrado na área livre acima da barra e da doca (`FlatWallView.Look(cantos, vista)`); os auxílios do mundo não se escondem sob as páginas; ‹ poupa peças presas; Media sem código de mundo, guarda 0; teste da ligação do Guia na parede) → U-MD11 (impressora, galeria, ligações) |
| On tap | `WorldLayer.Place(id).Open(OnTapView como UiDocumentContent)`; D8: um painel por lugar | painel (gestos do painel, §3; sem `Handle`); guiar na borda 2 m / 4 m | `OnTapHost` (`Allowed` 1) | U-CL-WALL-WORLD (depois da U-WC2-6, com a U-CL-WALL) |
| Cartão na parede (tablet) | `group.Open(cartão como UiDocumentContent)`; «Parede» troca o conteúdo no mesmo contentor (D8) | painel; guiar na borda também no tablet (D5) | `CardOnWallView` (`Allowed` 1) | U-CL-CARD-WORLD (depois da U-CL-CARD-1..3) |
| Guia / Azu | o Azu é filho do lugar (o grupo dá o seu sítio); a moldura do lugar escolhido vem do `group.Spot`; uma ligação do Guia a uma imagem abre a página do item (ecrã ou parede por `media.place`) | o Azu é linha lateral da banda (R1); nunca tapado | `AzuWorldView` (§14, `Project` ×3), `ChosenPlaceGuide` (§14, `Project` ×1) | U-CL-GUIDE-WORLD (depois da 8b) |
| 3D (modelo posto na parede ou de pé) | `group.Lay(item, PlacingAids.Visit())` com `Object3DContent` (adaptador novo; Flutuar sobre o anel, ou Encaixar com `match[3]`) | `Handle`: rodar livre, sem limite de inclinação | `ArPlacementService` (§14, `localPosition` ×2); `ArPlacementRule` funde-se no contentor | U-MD-3D-WORLD (W10, depois da U-WC2-6) |
| Jogos («Put it in place») | `group.Lay(item, PlacingAids.Game(nível))` | `snap_overlap` sobe (fácil ~50 %, difícil ~90 %); contorno, seta e voo desligados; Hold = Stay; `Handle` por nível (fácil: Move + Reset; difícil: a peça chega com tamanho e rotação errados, Reset desligado); dados `games/<id>.json › aids` | nada (nasce no contentor; nunca ajudas próprias) | M7 Jogos (depois dos testes) |
| Compose (Álbum) | `group.Lay(item, PlacingAids.Compose())` | Stay + `Handle` todo; as poses gravam-se com o álbum; desfazer/refazer = padrão do kit (só aqui) | nada | M11 Álbum |
| Casca (vidro) | lê o retângulo da parede no ecrã ao `WorldLayer` | — | `AppGlassHost` (§14, `WorldToScreenPoint` ×2) | R1 (U-WC2-8b) |

- **Festa do encaixe (U-KIT-HELPERS-3):** o contentor pede `Helpers.Celebrate(Snap | Resnap, piece.CelebrateTarget(cam), aids)` (cantos do lugar na parede, `Settle` 1,03→1); o 1.º encaixe = forma da 1.2.7 (Rim por omissão), o seguinte = suave (luz à volta + ✓, vibração leve, sem onda, faíscas nem som), Found = nada; o rasto do Azu vem de `Helpers.Show(Trail)`. Nenhum ficheiro de `Wall/Runtime/Panel/World` desenha festa ou rasto (`HelpersOwnerTests`).

## 19c. Por decidir (sigo a rec. até ele responder; aspeto vai para a U-WC2-7)
1. **Perda a sério esvai?** §20 (22 Dez) «nada se esvai» vs a proposta dele no §20c (23 Dez): esvair o conteúdo da parede e manter a página. Aplicado o mais novo na R7; apontar para fora continua sem esvair nada. **Rec.: assim.**
2. **Desfazer na visita:** a rec. do §20e era «Repor direto + desfazer o último», mas a regra do kit diz desfazer só onde se edita (Compose). **Rec.:** na visita só Repor (e o duplo toque); logo a seguir a um Repor, um toast do kit (`TsNotice` toast) «Reset · Undo» durante ~4 s desfaz esse Repor; desfazer passo a passo e a lista de ações ficam para o Compose.
3. **Rodar com uma mão:** os controlos dele têm escala, mover e Repor, sem rodar. **Rec.:** rodar só por gestos (2 dedos + torção); sem 4.º botão nem pega de rodar no gizmo.
4. **Pinça diferente no painel e na peça** (painel 0,6-3×, peça 0,25-4×). **Rec.:** manter; o painel tem texto, abaixo de 0,6× já não se lê.
5. **Parede plana:** inclinar e profundidade (setas z, fantasma) desligados numa foto ortográfica sem paralaxe. **Rec.: sim**; ficam mover, escala, torção, ✕ e Repor.
6. **`CardPreviewStage`** (palco de pré-visualização fora do ecrã, numa RenderTexture, não a parede): **Rec.:** isenção de dono escrita na kit_lint §14 com a razão, em vez de o migrar.

## 20. v2 · as maquetas: o que ficou decidido (comentários dele, 22 Dez)
O plano em vigor é o §19; esta secção é o registo dos comentários.
Folha: `proj_guides/_4.2_TileStories_Lab/design_review/wc2_world.html` (U-WC2-STUDY). Aceite o que não está abaixo.
- **Estados do lugar (§12):** os 6 estados ficam; não há escolha a fazer entre eles.
- **Ajudas = passos de uma só sequência, não opções:** sai da doca → voa → (sítio no ecrã) contorno + seta → íman → encaixa e festa. As «opções» da folha eram só variantes do aspeto do contorno. **Voo e seta:** se o sítio está no ecrã, a peça voa direta para ele e encaixa (não precisa de seta); a seta só aparece quando é o visitante a levar a peça (arrastar, jogo). Seta: experimentar uma mais «3D», suave e com transparência (STUDY2).
- **Sítio fora do ecrã:** tudo junto: (a) a peça encosta ao lado do ecrã mais perto do sítio; (b) um chevron desse lado com um **ícone de telemóvel** («vira o telemóvel para aqui»); (c) um brilho suave na borda; (d) a pulsar devagar. O mesmo modelo serve a posição do visitante (§14) com um chevron com **ícone de pessoa** («anda para aqui»). Os dois ficam no lado do ecrã mais perto do sítio, sem se taparem (STUDY2 prova). Com 2 peças: cada chevron fica colado à borda da sua peça (que já está encostada ao lado certo), não à borda do ecrã.
- **Encaixe único e contínuo** (substitui «10 % à vista» + «íman 5 cm/5°» como duas coisas): uma só regra de encaixe com um só valor, a **sobreposição** da peça com o seu sítio. Ajuda: encaixa a partir de 10 % sobreposto; jogos sobem o valor (fácil ~50 %, difícil ~90 %). Um número por nível de dificuldade, fácil de afinar (`app/world.json › placing.snap_overlap`, linha 1.2.8).
- **Barra de comandos no mundo:** sempre ligada à peça e centrada na sua base. Largura = a da peça, mas nunca menor que o mínimo onde os botões cabem bem para o dedo, nem maior que 90 % do ecrã; se a base está fora do ecrã, a barra sobe para dentro da peça. Sem toque para crescer: já nasce com o mínimo (o 3D da folha é o exemplo do mínimo). No Unity: o painel do item guarda os botões comuns e a barra afundada os do tipo (como na página do item); ver nos prints do Unity.
- **Posição do visitante (§14):** os 2 chevrons iguais (telemóvel e pessoa), suaves, a pulsar; uma etiqueta curta de vez em quando; o Azu explica a primeira vez (no tour). Experimentar na STUDY2.
- **Parede perdida (muda MD-234):** **não se esvai nada** quando o visitante aponta para fora (braços cansados, telemóvel para baixo): a peça fica normal no ecrã e as ajudas levam-na ao sítio. Só quando a parede se perde mesmo (o Immersal já não sabe onde está) aparece o painel com a pergunta «See it on screen» / «Continue on the wall», **cada botão com o seu ícone**.
- **Impressora:** entra no esquema normal (voo, chevrons se o sítio está fora do ecrã). Peças que não encaixam na parede (Float): voam e pousam no mundo, mas ficam à vista enquanto o visitante lê sobre elas na doca; quando a doca fecha, ficam no seu sítio do mundo.
- **Anel do escolhido no Playful:** é o que o Unity já tem (acento, AT-217); a folha usou o Lab antigo. Nada a decidir.

### §20b · a 2.ª folha (U-WC2-STUDY2, `design_review/wc2b_world.html`), comentários dele 22 Dez
- **Aceite:** seta = fita dourada suave, «3D», translúcida (~60 %), só quando o visitante leva a peça; barra de comandos = largura da peça entre o mínimo para o dedo e 90 % do ecrã, sobe para dentro da peça se a base sai; parede perdida = pergunta só quando se perde mesmo, ícone em cada botão, texto «We lost the wall.» / «Point at the wall to find it again, or see it all on screen.» (substitui MD-234).
- **Chevrons (telemóvel e pessoa) e «Walk this way»:** a estrutura fica (ícone + chevron colado à peça, os dois em fila do lado certo, pulsar lento, etiqueta curta às vezes, o Azu explica no tour). **O aspeto decide-se depois, no Unity, com os tokens do kit** (folha de opções na tab App): ele quer experimentar mais leve, estilo CTA (botão do ícone com fundo dourado CTA, chevron sem fundo, mais grosso, dourado), sem base preta. Até lá: as peças do kit que já existem, com os seus tokens.
- **Regra deste domínio daqui para a frente:** constrói-se o comportamento todo com as peças e tokens do kit que existem; os pormenores de aspeto ficam para folhas de opções no Unity no fim (U-WC2-7), nunca mais maquetas no Lab para escolher píxeis.


### §20c · depois das rondas 2-4 (chat dele, 23 Dez) — decidido e a estudar
**Decidido:**
- **Festa ao encaixar:** uma peça encaixada fica encaixada, mas o visitante pode arrastá-la para fora outra vez; voltar a encaixar faz sempre festa, mais suave nas vezes seguintes (muda o «Carry» bloqueado da U-WC2-2).
- **Barra de comandos no mundo:** aparece quando a peça encaixa, fica ~4 s, depois esconde-se e deixa um chevron suave que a reabre (hoje as barras ficam sempre à vista em todas as peças).
- **Pílula da posição:** uma só frase para todas as direções, «Move this way» (pt «Vai por aqui»); o chevron da pessoa dá a direção; «Too close» fica aviso de segurança à parte (U-WC2-5).
- **Distância ideal:** o campo de visão lê-se em tempo real da câmara, em qualquer telemóvel ou tablet, ao alto ou deitado (U-WC2-5).
- **Peças sem lugar:** a regra é genérica para todos os aparelhos (telemóvel, tablet, ao alto, deitado), sem valores por aparelho; opções a estudar: sobrepor ligeiramente as mais recentes às mais antigas, a mais antiga volta, encolher.
- **Chevrons:** mais leves — botão do telemóvel/pessoa estilo CTA (sem base preta) e chevron sem fundo, a negrito, encostado ao botão (já na U-WC2-7; confirmar na folha).

**Estudado (U-WC2-STUDY3 ✓ 23 Dez, `TestEvidence/rounds/U-WC2-STUDY3/study.md`, maquetas `design_review/wc2c_world.html`; tabela de 27 estados × situações no estudo). Rondas 6a-6f no §19; escalar/rodar só nos Jogos (pinça + torção a 2 dedos no plano da parede, sem ícone «expandir»); Editor (U-WC2-6): «Place it» por arrasto sobre a foto da parede escreve `match[3]` sozinho, «Match 3 points» fica como modo preciso; caixa `w:` real com zero cliques. Perguntas dele na página de revisão (rec. seguida até responder). Pontos que estavam a estudar:**
1. **Ajudas permanentes vs só para encaixar:** com ajudas permanentes a peça fica no sítio enquanto está à vista; ao rodar o telemóvel, a partir de que fração visível se «descola» (50 %?) e fica à vista no ecrã com o chevron e a borda dourada; que fração fica à vista (100 % com folga hoje; 90 % encostada à borda?). Pode ser escolha do developer no Editor e por domínio (explorar um POI: permanentes; jogo: encaixa e fica, para pousar várias peças).
2. **Direção exata:** a peça e os chevrons no ponto da borda mais perto do sítio em qualquer ângulo (lados, cima, baixo, diagonais), não só esquerda/direita — confirmar o código da U-WC2-2.
3. **Tamanho e rotação:** ajuda normal = a peça escala sozinha para o sítio; jogo pode ter tamanho fixo e o visitante ajusta? Se houver escalar/rodar: pinça para escalar (+ ícone suave «expandir» no canto), e rodar com que gesto (1 dedo em x/y; e z?). Recomendar se vale a pena ou não.
4. **Apontar para fora vs parede perdida:** ao apontar para fora, um minimapa no canto superior direito a mostrar onde está a parede; parede perdida a sério: (proposta dele) esvair o conteúdo da parede, que já não estaria bem encaixado, mas manter a página que o visitante lê (cartão, About, Média, no ecrã ou na parede) e, ao fim de uns segundos, a pergunta (continuar só no ecrã ou apontar para a parede). Reabre a parte «nada se esvai na perda» do §20 — decide-se com o fluxo.
5. **Localização inicial vs perda a meio:** o arranque na página inicial (ainda a localizar) não é uma perda; fluxos diferentes.
6. **Todos os estados e situações possíveis** num fluxo completo com maquetas (a localizar, na parede, a olhar para fora, perdida, a relocalizar, peça na mão, a pousar, encaixada, a voltar, com/sem página aberta).
7. **Os 3 pontos:** hoje a U-WC2-2 encaixa na caixa `w:` do sítio; os 3 pontos chegam na U-WC2-6. Estudar o mais fácil para o developer: marcar 3 pontos no item e no mapa Immersal, ou só pousar o item no mundo no Editor e o programa tira 3 pontos sozinho (com afinação opcional).

### §20d · a 3.ª folha (U-WC2-STUDY3, `design_review/wc2c_world.html`) e o chat dele, 23 Dez — decidido e a estudar
**Decidido:**
- **Borda da câmara, não do ecrã:** chevrons, brilho dourado de borda e peças encostadas ficam na borda da **área livre da câmara** (entre a barra de topo/pesquisa, a doca aberta, a barra de navegação), nunca na borda física do ecrã. Resolve «o par de chevrons tapa os botões da pesquisa» e «a 2.ª peça sobre a barra de navegação» (U-WC2-5). Uma só regra no kit (`EdgeGuideRule` recebe o retângulo livre), entra na U-WC2-8b.
- **Direção:** o chevron aponta sempre ao ângulo verdadeiro do sítio, qualquer que seja (cima, baixo, diagonais), com o brilho dourado nessa borda. **Sem minimapa «Turn round»** quando o sítio está em baixo/atrás: o visitante pode só estar a apontar para cima.
- **Chevron e minimapa são funções independentes:** o chevron aponta sempre para o sítio da peça. O minimapa responde só a «onde está a parede?»: aparece quando a parede é conhecida mas o visitante aponta para fora dela; tem de ser **real** (posição do visitante e da parede, à escala). Com a parede **perdida a sério** não há minimapa (não se sabe onde está), só o painel de aviso.
- **Pergunta da parede perdida:** a mensagem principal (o «CTA») é a ação ideal, «Aponta o telemóvel para a parede para ver tudo outra vez»; depois 2 botões suaves, sem CTA: «Continue as you are» (em vez de «Continue on the wall») e «Continue on screen». Ícones nos botões (§20b).
- **Parede reencontrada:** festa suave + painel AR verde «parede encontrada / RA a funcionar» que some sozinho (~4 s) com «OK». Usa os painéis do domínio RA já decididos (`_4.2_TileStories_Lab/design_review/decisions/ar-screen.md` AR-14…AR-20): confirmar no estudo.
- **Várias peças no mundo:** a sobreposição é o comportamento por omissão (dá profundidade e paralaxe): peças a ~10 cm umas à frente das outras, a tapar ~10 % da de trás e até 50 % com pouco espaço; arranjo que se adapta ao espaço (tipo grelha, não só cascata), diferente se há uma peça encaixada + outras a flutuar ou só a flutuar. Substitui a ordem «lugar livre → encolher → cascata» da pergunta 5.
- **Fechar uma peça:** um ✕ suave no canto superior esquerdo tira a peça do mundo; a página (ou a doca) fica igual; tocar outra vez na peça na doca (ou rolar até ela) volta a pô-la.
- **Indicador da posição do visitante** (substitui o chevron 2D da pessoa): algo 3D e de «mundo virtual», não um chevron de site: um boneco 3D com uma seta 3D no chão por baixo a indicar esquerda/direita/frente/trás, cor diferente do chevron do telemóvel (ex. verde translúcido a brilhar e a pulsar, estilo jogo), na base da área da câmara, ao centro, não preso a uma peça. Aspeto escolhe-se em maquetas (U-WC2-STUDY4) e depois na folha do Unity.
- **Zoom da câmara:** sai, pelo menos por agora (mistura mexer na câmara com mexer nas peças, e já enganou a distância ideal na U-WC2-5). Ronda U-AR-NOZOOM (M; também o Zoom on Select; a parede plana sem RA guarda o seu próprio zoom de foto por pinça, 1-6×, sem duplo toque nem pílula).
- **Manipulação total da peça pelo visitante** (para a visita, o Compose e os Jogos; o «wow» da RA): pensar em 3D, peças encostadas à parede ou a cm à frente; o visitante pode andar à volta e até pôr-se entre a peça e a parede.
  - mover qualquer peça (a flutuar ou encaixada) para onde quiser;
  - escalar com pinça (vencedor claro) + botão suave «Fit to place» no canto durante uns segundos, numa peça que encaixa;
  - rodar em todos os eixos: proposta dele: arrastar com 2 dedos roda à volta da reta perpendicular ao movimento que passa no centro da peça; velocidade suave (ex. 1 cm ≈ 15°?) e limites a estudar, também para o zoom da peça;
  - mover em 3 eixos: botão «mover» que mostra 3 pares de setas 3D translúcidas (vermelho/verde/azul) relativas à peça; ou outra forma mais simples;
  - peças atrás da parede ficam «fantasma», meio transparentes;
  - grupo de comandos comuns no mundo: escalar, rodar, mover, fechar: onde ficam, junto da barra que já tem os botões do tipo e os comuns;
  - as páginas de demo no Unity deixam rodar/mover a parede ou a câmara para ver a profundidade.
  Substitui «escalar e rodar só nos Jogos» do §20c/STUDY3. Estudo nas 6 dimensões: U-WC2-STUDY4.


- **Ordem (STUDY4, 23 Dez):** U-AR-NOZOOM → 8b (área livre da câmara) → 8g → 8h → 8c → 8f → 8i → 8d → 8e → U-WC2-6 → U-WC2-7. Estudo `TestEvidence/rounds/U-WC2-STUDY4/study.md`, maquetas `design_review/wc2d_world.html`; 9 perguntas na página de revisão (sigo as recomendações até ele responder).

### §20e · a 4.ª folha (U-WC2-STUDY4, `design_review/wc2d_world.html`), comentários dele 23 Dez
As 9 perguntas: onde ele não comentou, fica a recomendação do estudo. Comentado:
- **Controlos da peça no mundo, à volta da peça** (separados da barra de baixo, que fica com os botões do tipo e os comuns): ✕ em cima à esquerda; em cima à direita o botão de **escala** (ícone de «arrastar para crescer/encolher», nunca o mesmo ícone do «ecrã inteiro»); por baixo dele **mover**; por baixo **repor**. Aparecem com um toque e somem ao fim de ~2 s parado. O que faz o toque duplo: decide o estudo da 8g (rec.: repor, como hoje).
- **«Repor» em vez de «Fit to place»:** um botão que volta ao modo automático e limpa todas as mudanças à peça (posição, tamanho, rotação). Aparece suave assim que o visitante muda alguma coisa e fica. A estudar na 8g: em vez de repor logo, abrir um painel pequeno com desfazer/refazer, a lista das ações e «Repor tudo» no fim (rec. do Arquiteto: v1 = repor direto + desfazer o último; a lista fica para o Compose).
- **Ímanes perto do automático, em cada ação:** posição ~10 cm, rotação ~10° (inclinação ~3°), escala ~10 %: a 8g fixa os valores, numa linha do Editor.
- **Boneco 3D do visitante:** sem a mancha de tinta; só o boneco 3D e uma seta 3D que **sai de debaixo do boneco e corre** na direção certa (ou 3 chevrons 3D que acendem 1-2-3). Ao chegar: as setas somem, o boneco fica **dourado** e sobe um ✓ dourado (CTA), depois some tudo.
- **Avisos do sistema** (parede perdida, parede encontrada): usar os avisos que o kit já tem (`TsNotice`/aviso do sistema, tokens), nunca um painel novo. Regra para tudo do contentor: só peças do kit (§19).
- **Brilho dourado da borda:** uma elipse sob o chevron, lado estreito ~2 cm na direção do alvo, lado largo ~6 cm perpendicular, centrada no chevron; chevron + elipse + botão do telemóvel movem-se e rodam **em bloco**. As coisas de ecrã (pesquisa, barra de navegação, doca) ficam sempre por cima das coisas do mundo, chevrons incluídos.

### §20f · chat dele, 23 Dez (noite) — decidido e a fazer
- **Brilho da borda (corrige a 8b):** a elipse **não é recortada** pela área livre. Fica por baixo da UI de ecrã (doca, pesquisa, barras) e desvanece por trás dela naturalmente (`WorldLayer.WorldRoot` já está por baixo). O que importa: o chevron fica **encostado à borda da área da câmara**, para o brilho ler-se como «a borda iluminada» e nunca como uma elipse solta. A elipse é só a forma simples de o fazer; alternativa a comparar: o contorno de um retângulo invisível à volta da área da câmara, aceso na direção do alvo (mesma regra: sem recorte, desvanece por trás da UI). **Pulsa com o chevron.** → ronda U-WC2-8b2 (S), depois da 8h; a forma final (elipse ou contorno) escolhe-se na folha da U-WC2-7.
- **Teste real de mexer na peça (pedido dele):** uma ronda de verificação com toques reais do agente em casos limite → U-WC2-8QA (M), depois da 8h: visitante a 45° da parede (o arrasto de 1 dedo fica colado à parede, no plano dela, não perpendicular à direção do visitante); sequências rodar → mover → escalar (e outras ordens) sem saltos; ímanes e reencaixe depois de cada sequência; velocidades (graus por cm, inércia, escala por pinça) medidas e anotadas com valores a afinar na 1.2.8; parede plana; Reduce motion. Cada caso = um teste PlayMode com toques reais + nota do que se sente; defeitos corrigidos no esqueleto.
- **Parede plana sem inclinar (porquê):** offline vê-se a foto da parede de frente, sem câmara 3D a mexer (vista plana). Inclinar uma imagem aí não mostra profundidade nenhuma, só a deixa achatada e torta, e não há como a ver de lado; rodar no plano e mudar o tamanho continuam úteis. Por isso inclinar e profundidade ficam desligados na parede plana (§19c Q5, rec.). Se ele quiser, pode ligar-se com perspetiva falsa — pergunta em aberto.
- **Explicar com prints (pedido dele):** o marcador do lugar à frente da sua peça pousada (§19 R2 aberto (a)) e a barra que abre por cima da peça quando não cabe por baixo (R2 aberto (b)) — a U-WC2-8QA tira 1 print de cada, no estado real (sem o encenar da demo), para a página de revisão.

### §20g · chat dele + comentários aos Helpers, 24 Dez — decidido e a estudar
- **Medalhão do lugar** = o disco do marcador na parede (ícone + nome do lugar, ex. «The Camera»), não um elemento novo.
- **Profundidade real (ideia dele):** na parede real os marcadores ficam ~5 cm à frente da parede e as peças começam ~10 cm à frente, por isso a profundidade já põe as marcas atrás das peças; só deixa de ser assim se o visitante empurrar uma peça para trás. → **U-WC2-STUDY5** decide o plano universal: profundidade real primeiro e a ordem do `WorldStackRule` (U-WC2-MARK) só onde a profundidade empata ou mente (UI do mundo, painel, controlos, fantasma atrás da parede). As demos passam a pôr os marcadores a ~5 cm da parede, para os testes serem reais. A U-WC2-MARK fecha como está (a ordem dela coincide com a profundidade real).
- **Camadas mundo vs ecrã nas 6 dimensões:** a ordem do mundo (foto < linhas < marcas < pousadas < a flutuar < painel < controlos) vive no kit/tab App como tabela de camadas, num só dono em código (`WorldStackRule`), lida no Editor só para ler (1.2.8), sem dados nem definições; a UI de ecrã (pesquisa, navegação, doca) está sempre por cima de tudo o que é do mundo. Os clientes não escrevem ordens: a regra de proteção `WorldStackGuardTests` fica vermelha. → STUDY5 confirma e escreve na tab App.
- **Várias peças = parede de quadros (substitui o «máx. 3 a flutuar»):** a quantidade sai do espaço livre e da orientação; tamanho mínimo de cada peça ~3 cm no ecrã; composição tipo parede de galeria (uma ou duas peças grandes + mais pequenas, equilibrada, nunca uma grelha de iguais); em 3D, camadas a profundidades diferentes (alguma ~10 cm à frente), sobreposição ~10 % que pode crescer até 50 % quando aperta; limite máximo 10 (no telemóvel na prática ~3). Referência dele: `TestEvidence/rounds/U-WC2-STUDY5/refs/gallery_wall.png`. → STUDY5 com maquetas, depois ronda **U-WC2-8f2** (refaz a `WorldArrangeRule`).
- **Tamanho das peças:** cada peça tem no Editor o seu **tamanho real no mundo**. As que encaixam usam o tamanho do sítio; as que não encaixam usam o tamanho que o developer escolhe, e o Editor deixa pousá-la na parede para ver a escala (guarda só o tamanho, não a posição). A pergunta da 8f (crescer além do tamanho real para encher a grelha) fica respondida: não cresce. → STUDY5 + U-WC2-6.
- **Helpers já no contentor:** prioridade aos Helpers que o contentor usa (chevrons, luz da borda, setas de mover, boneco, alvo, minimapa). O minimapa de «apontaste para fora da parede» usa o alvo (H5, farol) sobre a mini-planta do kit. Ordem: U-KIT-HELPERS-1 logo a seguir à U-WC2-MARK.
- **Festas (encaixe e objetivo de jogo):** o estudo Helpers-2 revê se ficam mais «wow» no Premium e no Playful, com o custo no telemóvel.
- **U-WC2-STUDY5 ✓ (24 Dez; `TestEvidence/rounds/U-WC2-STUDY5/study.md`, `study5.html`, `gallery.js` = especificação da `WorldArrangeRule` v2; na página de revisão `wc2e.html`; 19 decisões, sigo as rec. até ele responder):**
  - **A profundidade:** a ordem segue a distância à parede (certa de qualquer ângulo para planos paralelos); faixas fixas só para: foto da parede, fantasma atrás da parede, linhas, peça encaixada (1 cm, «pele da parede», ordena a 5,5 = por cima dos marcadores), peça segurada, painel, controlos; ecrã sempre por cima. Marcadores a 5 cm (linha da classe do marcador «In front of the wall»); marcadores numa sala 3D mantêm a posição dos dados; peça empurrada para < 5 cm vai para baixo dos marcadores. Demos do mundo na parede Panorama. Sem buffer de profundidade por agora. Tabela «World layers» só para ler na 1.2.8. Código: `WorldStackRule.Depth` + `WorldDepth`, guardas `WorldDepthGuardTests` + `DrawOrderFollowsDepth`. → **U-WC2-DEPTH (S)**, já.
  - **U-WC2-DEPTH feita (24 Dez, por commitar; `TestEvidence/rounds/U-WC2-DEPTH/depth.jpg`):** `WorldDepth` (Cm, Off, OnWall, MarkerCm 5, SkinCm 5,5, FrontCm 10, LiftCm 1) e `WorldStackRule.Depth/Mark/Piece` (passos de 0,5 cm; faixas: foto −100, linhas −20/−19, segurada 7000, painel 7100, controlos 7200; tabela `Layers`); `WallSession` levanta 5 cm os lugares de uma parede com plano (`wall.json › plane.w > 0`) e sem z; numa sala 3D (LivingRoom) os pontos ficam; o valor é a célula «In front of the wall» da classe Marker (1.2.8 e 2.5, `classes.marker.lift_cm`, vazio = 5 cm, sem migração; `WorldLayer.Use` → `WallSession.UseMarkerCm`); as peças a flutuar começam a 10 cm (`WorldDepth.FloatM`); a encaixada fica a 1 cm e ordena como pele; uma peça encaixada com profundidade própria ordena pela distância real. Demo `WorldStatesDemo.Layers` (▶ na 1.2.8 › World layers: de frente, 45°, empurrar a mais nova para 3 cm). Guardas `WorldDepthGuardTests`, `WorldStackSceneTests.DrawOrderFollowsDepth` (Panorama). **Efeito na LivingRoom:** os marcadores da sala ordenam pela profundidade real, por isso um marcador a 30 cm à frente da parede desenha-se e recebe o toque por cima de uma peça a 10-20 cm (testes do MARK ajustados para escolher um marcador mais perto da parede). **Em aberto:** a parede plana da Panorama não tem foto própria (usa a de stock) e as peças de 40 cm numa parede de 24 m ficam pequenas mesmo no zoom 6.
  - **B parede de quadros:** a 1.ª peça é a principal e fica; as novas entram por fora, alternando lados; 2.ª a 80 % do tamanho real, as outras 60 %; mínimo 3 cm no lado maior; teto = tamanho real (se choca, ganha o mínimo e a pílula pede para se aproximar); camadas 10/15/20 cm; peça de 3 cm nunca > 30 % tapada; sem espaço: mais sobreposição → mais pequenas → a mais antiga (não a principal) volta e a nova fica no lugar; máximo 10 (telemóvel ao alto 3, deitado 3-4, tablet 10); só a ativa mostra a barra; a regra recebe a arrumação anterior (hoje mexe peças em 15 de 36 passos). Parede plana igual. → **U-WC2-8f2 (M)**.
  - **C tamanho:** só `MediaWorld.width_cm` (altura da imagem); vazio = 40 cm (hoje `WorldItem.DefaultWidthM` fixo), sem migração; linha «Size in the world» na 8f2; «Lay it on the wall» na U-WC2-6.
- **Pontas da U-WC2-DEPTH (bb663fc):** na sala (LivingRoom) os marcadores no meio da sala passam à frente das peças (é a regra da profundidade real; 3 testes da MARK passaram a usar um marcador junto à parede); a parede Panorama não tem foto própria para a vista plana (usa a de stock) e peças de 40 cm numa parede de 24 m ficam minúsculas → dar-lhe foto numa ronda Panorama; nenhum print mostra um marcador por baixo de uma peça a flutuar (provado por `DrawOrderFollowsDepth` em todos os pares) → 1 print na U-WC2-7.

### §20h · as camadas do mundo (estudo U-WORLD-LAYERS-STUDY, 24 Dez; pedido dele no chat) — **decidido 24 Dez («parece bem»): as 12 rec. aceites**; LAYERS-0 ✓ (76db895)
Estudo completo: `TestEvidence/rounds/U-WORLD-LAYERS-STUDY/study.md` (inventário de 31 sítios, tabela proposta, 6 dimensões, guardas, rondas, 12 perguntas).
- **Casa:** fica no contentor (`Wall/Runtime/Rules/World`: `WorldDepth` + `WorldStackRule`); a tabela é a regra 4b da tab App, só para ler na 1.2.8. Não vai para o kit (o kit não sabe o que é uma parede).
- **Uma porta só:** `WorldLayers.Seat(coisa, camada)` põe distância + ordem + marca da camada; as camadas passam a lista com tipo (`WorldLayerId`), a mesma que a tabela mostra.
- **Camadas novas reservadas:** «Superfície» (Wall Life repintar/animação plana, remendos, moldura H13, mapa, então e agora, See through), «3D opaco» (pelo buffer de profundidade; liga com o 1.º cliente 3D), «Ajudas 3D» (H3/H4, faixa fixa, nunca escondidas), Wall Life K4/K5 pela distância real.
- **Ecrã sobre o mundo, sempre:** dono pequeno `ScreenStack` (kit) para a ordem dos documentos de ecrã; a moldura do lugar escolhido e o chevron do painel descem para a camada de ecrã do mundo; o Azu fica como UI de ecrã.
- **Configs:** developer só distâncias, cada uma na linha da sua coisa (marcador, peças, painel — célula nova «In front of the wall» do painel, vazio = 10 cm —, uso do Wall Life); visitante: nenhuma chave nova (as `wall.*` existentes ligam camadas inteiras).
- **Fora da regra hoje (8):** `CardOnWallView.cs:64`, elevação do painel em 2 sítios (`WallPanelView`, `OnTapComposeRule`), linha do marcador (ordem 0 do prefab), `ArPlacementService`, demo `WorldStatesDemo.cs:256`, `ChosenPlaceGuide`/chevron do painel/`AzuWorldView` por cima da UI de ecrã.
- **Guardas:** em vigor (sem Unity): `kit_lint` §18 (ordem escrita fora de `WorldStackRule`), §19 (desvio ao longo da normal fora de `WorldDepth`, também `x.Normal *`, `normal *`, `localPosition.z =`), §20 (ordem guardada em cenas e prefabs, e `LineRenderer` guardado), em todo o `Assets/Framework` + `Assets/Apps`; baselines que só encolhem, cada linha com a ronda que a tira; `python tools/doc_check.py` (sem argumentos): tabela 4b = `WorldStackRule.Layers`. A fazer na LAYERS-1: censo PlayMode `WorldLayerCensusTests`.
- **U-WORLD-LAYERS-1 feita (24 Dez, por commitar):** a porta `WorldLayers` (`Panel/World/WorldLayers.cs`: `Seat` põe a ordem da linha e a marca `WorldLayerTag`, `Root` dá o anfitrião às linhas de ecrã, `Place` a distância); `WorldLayerId` = 17 linhas com tipo em `WorldStackRule.Layers` (= 4b; colunas definição, parede perdida, cede o lugar; reservadas: Ajudas 3D 7150, Superfície −60…−32 em 8 passos, 3D opaco pelo buffer); marcadores, clusters, linha guia (logo abaixo do seu marcador), linhas, peças, sombra, gizmo, painel e foto da parede plana pela porta; a moldura do lugar escolhido e o chevron do painel descem para a camada de ecrã do mundo, o Azu fica na UI de ecrã; `WorldDepth.PanelCm` 10 cm + célula Classes › Wall panel › In front of the wall (1.2.8 e 2.5, `classes.panel.lift_cm`; o On tap lê-a com o seu teto de 12 cm); `ScreenStack` (World −1, Ui 1, Card 2, Pages 10, Dev 10000) + `ScreenSeat` nos documentos das cenas (guardados a 0); censo `WorldLayerCensusTests` (Panorama e LivingRoom). Guardas: `WorldStackGuardTests` em toda a Framework, sem exceções em código (lê a baseline §18); kit_lint §18 = CardOnWallView, §19 = ArPlacementRule, §20 = 0, §14 + `ScreenRoot` fora da porta.
- **Rondas:** U-WORLD-LAYERS-0 (S, sem Unity: docs + guardas Python) já; U-WORLD-LAYERS-1 (M: porta, lista com tipo, número do painel, `ScreenStack`, censo, faixas reservadas) depois da U-KIT-HELPERS-1 e antes da U-WC2-8f2 e HELPERS-2; os clientes mudam nas suas rondas, cada lista de exceções até 0.


### §20i · comentários dele à folha `wc2e.html` (STUDY5), 24 Dez — decidido; as outras rec. aceites
- **Moldura das peças no mundo:** contorno suave e brilhante, vidro, com uma luz que corre devagar na borda («glass glow»), para definir a imagem ou o vídeo sobre a parede. Cada peça escolhe se a tem (dado da peça; por omissão sim em foto/vídeo, não no 3D). Duas formas: vidro normal para as peças; CTA para a peça escolhida (a última tocada). Usa o frame global do kit (`TsShowFrame`, H13), não uma moldura nova. → aspeto na U-WC2-7; o interruptor por peça na U-WC2-8f2 (linha «Frame in the world»).
- **Peças pousadas também podem ser tapadas:** a regra «peça encaixada sempre 100 % visível» sai. As peças que saltam da doca ao rolar seguem a mesma regra de sobreposição que as outras: ~10 % por omissão, até ao máximo da `WorldArrangeRule` (30 % numa peça pequena, 50 % quando aperta). → U-WC2-8f2.

- **24 Dez (chat), moldura por peça na 8f2:** avaliar a opção mais «wow» antes de construir (maquetas). Fotos e vídeos levam moldura, para separar imagens sobrepostas; 3D não precisa. **Sala de teste:** os marcadores do meio da sala podem ficar à frente das peças (profundidade real); se for fácil e ajudar, encostá-los à parede ou tirá-los da demo.

- **24 Dez noite (página de revisão, estudo U-WC2-FRAME-STUDY):** moldura = **A** (vidro + luz que corre; escolhida com contorno CTA dourado + luz dourada), **com o aspeto do Premium claro em todos os 4 looks** (sem variante por look). As outras 5 rec. do estudo aceites (luz sempre fraca e desencontrada; escolhida sem os cantos do H13; 3/4 pt → um só valor, o do Premium claro, 3 pt; 3D sem moldura; vídeo com a luz parada enquanto toca). → U-WC2-7 (ou HELPERS-3 com a malha do H13).
- **24 Dez noite (chat), sobreposição:** também as peças que o visitante mexeu à mão podem ficar tapadas (~10 %) pelas que saltam depois da doca; a composição decide. Seleção do que fica visível (ordem, importância por bloco, peça da página atual sempre) → estudo U-WC2-SELECT-STUDY.
- **24 Dez noite (chat), parede em U ou círculo:** hoje a parede tem `faces[]` (troços planos com `joins`/`turn_deg`, `WallFaceRule`), mas a distância à parede ainda usa uma só normal (`root.forward`) em `MarkerView`, `PlaceWorldGroup`, `WorldStatesDemo`; só o painel usa a normal do troço. → ronda U-WORLD-FACES: `WorldDepth` mede pela normal do troço no x desenvolvido de cada coisa; círculo = muitos troços; guarda + teste numa parede em U. **25 Dez, plano aceite:** dono `WallFaces` (um filho por troço sob `MarkerSpawnRoot`); grupos nunca juntam dois troços; círculo = 12 troços; o ▶ de uma parede em U no Editor fica para a ronda U-WC2-6 (Editor). **U-WORLD-FACES feita (25 Dez, por commitar):** `WallFaces` (`Wall/Runtime/Session/WallFaces.cs`, `WallSession.Faces`): um frame por troço virado sob o `MarkerSpawnRoot`, com o x desenvolvido como x local (`WallFaceRule.RootFrames`, `Pose`, `Nearest`); troço livre = a própria raiz (parede plana igual a hoje, bit a bit). Cada coisa lê o seu troço: `MarkerView.Face` (marcador, caixa escolhida, painel, grupo), `WorldPiece.Wall` (o do marcador do seu lugar; peça livre nova: o troço que o olhar encontra; largada depois de um canto: o troço debaixo do dedo, `Reface`), o cacho pela face dos membros (`ClusterGrouping.Group` nunca junta dois troços), `StandingFlow`/arranjo pela peça líder, a demo e o fundo da parede por troço (`WorldStatesDemo.Shape`: U e redonda de 12, só em memória; `WallSession.ApplyFaces`). Guarda: `kit_lint` §19 + `WorldDepthGuardTests.FrameStrays` (nenhum desenhador do mundo lê `forward/right/up/rotation` da raiz). Prints `TestEvidence/rounds/U-WORLD-FACES/faces.jpg`. Em aberto: o disco do cacho em modo «fixo na parede» ainda roda como a raiz (por omissão olha para a câmara).

- **24 Dez noite, estudo U-WC2-SELECT-STUDY (`TestEvidence/rounds/U-WC2-SELECT-STUDY/study.md`), o que fica visível:** uma regra pura `WorldKeepRule` (`Wall/Runtime/Rules/World`), de quem fica mais tempo para quem volta primeiro: 1 fixa (o item da página do item, a peça que o Guia mostra) nunca volta; 2 a recém-chegada/última tocada entra sempre; 3 a principal fica; 4 as mexidas à mão ficam (podem ser tapadas ~10 %), só voltam em último caso; 5 o resto pela importância do bloco que já existe (`card.blocks[].tags.imp`, grupos 1-3/4-6/7-10), o grupo mais baixo primeiro; 6 no mesmo grupo a mais antiga primeiro (um toque renova). Sem dado novo nem linha nova no Editor; sem `imp` = como hoje. Seam (rank opcional em `ArrangeInput`) já na 8f2; a regra na **U-WC2-SELECT-1 (S)** logo a seguir. 10 perguntas na página de revisão (rec. do estudo seguidas até ele responder). **25 Dez: o developer aceitou a regra e as 10 recomendações da N3.** **U-WC2-SELECT-1 feita (25 Dez, por commitar; `TestEvidence/rounds/U-WC2-SELECT-1/keep.jpg`):** `WorldKeepRule` (`Rank`, `Values` para o `ArrangeInput.Rank`, `Hero`, `Group` pelos níveis do Depth, `Merge` por entrada, `Line`); `WorldItem.Pinned/Importance` (só runtime); `WorldPiece.Facts/PinnedBy/Touched` (um toque renova a idade: `WorldLayer.Touch`); `WorldLayer.Arrange` dá o rank, a âncora é a encaixada fixa, e as mexidas à mão voltam só em último caso (`ArrangeInput.FixedRank` → `Arrangement.FixedBack`; fixa = nunca); `WorldBudgetRule.Over(…, facts, pinnedAdding)`: 1 encaixada além da fixa; `PlaceWorldGroup.Lay` de um item `Pinned` já no mundo fixa-o no lugar (sem novo voo; flutuante passa a principal e desliza para esse lugar), `ReturnAll(owner)` desfixa o que esse dono fixou. Editor: 1.2.8 › At once › Which stay (só ler) + ▶ Who stays (`WorldStatesDemo.KeepCases`); ajuda da importância do bloco. **Em aberto:** no telemóvel, com a encaixada no meio, a galeria só tem lugar para 1 flutuante além dela (o F3 do estudo supunha 3) — é o espaço da `WorldArrangeRule`, não a regra; os clientes (impressora do About, página do item, Guia) passam os factos nas suas rondas.
