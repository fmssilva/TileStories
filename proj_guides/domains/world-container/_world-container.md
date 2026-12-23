# Contentor no mundo · plano completo (v1)
Estado: v1 feito (U-WC4); **v2 em planeamento (§11, 22 Dez)**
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
- Regra: decide onde começa o 1.º dedo (ScreenUIHit.Claim). No painel = painel; fora = câmara (RA) ou parede plana.

| Gesto | Começa no painel | Começa fora do painel |
|---|---|---|
| 1 toque | botão / conteúdo do painel | marcador abre o On tap; vazio fecha-o (OT-98) |
| 1 dedo a arrastar | rola o conteúdo | parede plana: pan; RA: nada |
| Pinça (2 dedos) | tamanho do painel 0,6-3× | RA: nada (o zoom da câmara saiu, §20d); parede plana: zoom da foto 1-6× (`FlatWallView`) |
| 2 dedos a arrastar | move o painel no plano da parede | parede plana: pan; RA: nada |
| Duplo toque | painel volta ao lugar e tamanho | nada |
| Pinça com um dedo dentro e outro fora | é do painel se o 1.º dedo começou nele | é da parede plana se o 1.º dedo começou fora (RA: nada) |
| ⤢ no canto do painel (só depois de mexer) | repõe o painel | — |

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

## 19. v2 · rondas por ordem (motor primeiro; cada uma ≤ 6 linhas de aceitação)
Plano completo (mapa do kit, mapa dos esqueletos, 6 dimensões por ronda): `TestEvidence/rounds/U-WC2-REPLAN/plan.md` (U-WC2-REPLAN, 22 Dez). Regra: só peças e tokens do kit que existem (opções novas em peças existentes, nenhuma peça nova); o aspeto escolhe-se na U-WC2-7. Cada cliente faz uma só chamada (`group.Open`, `group.Lay` ou o esqueleto do item em `PagePlace.World`); guarda de arquitetura contra posições/projeções/voos feitos fora do contentor.

**Regra dele (23 Dez) para todas as rondas do contentor, do motor aos clientes:**
- **As 6 dimensões em cada ronda:** design (só peças e tokens do kit; opções novas em peças existentes) · código (no esqueleto do contentor, nunca no cliente) · Editor (linha na 1.2.8 com ▶) · dados · definições · navegação. O plano de cada ronda diz, para cada uma, «vem do esqueleto», «feito aqui» ou «não se aplica, porquê».
- **Demo antes do cliente:** cada ronda acaba com o seu estado no palco de demo (`WorldStatesDemo`, ▶ da 1.2.8), com prints nos 4 looks. A pele (U-WC2-7) escolhe-se só nessas páginas de demo, em folhas de opções.
- **Propagar aos clientes (9+):** cada cliente faz uma só chamada (`group.Open`, `group.Lay` ou o esqueleto do item em `PagePlace.World`) e entrega dados; não tem código de pôr, encaixar, voar ou guiar. Prova por cliente: a guarda de arquitetura verde, a sua lista na baseline encolhe para zero, e prints do cliente iguais à demo. Falta alguma coisa ao cliente → acrescenta-se ao esqueleto e à demo primeiro, nunca no cliente.

| # | Ronda | Faz (design · código · Editor · dados · settings · navegação) | Aceitação (resumo) | Depende de |
|---|---|---|---|---|
| 1 | U-WC2-STUDY ✓ (760110f) · 1b U-WC2-STUDY2 ✓ (29bccc9) · U-WC2-REPLAN ✓ | maquetas e comentários (§20, §20b); este plano | folhas aceites | — |
| 2 | U-WC2-1 · hierarquia + guardas (M) ✓ 22 Dez (eff118f; Lost = §20: nada se esvai; D8 já no grupo; On tap e cartão na parede ainda por `WallPanelView.Make`, lista que só encolhe, das rondas dos clientes) | `PlaceWorldGroup` + `PlaceGroupRule`, `WorldLayer.Hold/Place`, `WorldBudgetRule`, D8 muda-se; `IWorldStage` (Services) para o esqueleto do kit; guarda de arquitetura; secção «World container» gerada no kit.md · 1.2.8 Place states + At once (só leitura) + ▶ palco do Panorama · sem dados nem chaves · On tap não entra no caminho | 7 estados (EditMode) · inerte com toque real · orçamento · `WallPanelSceneTests`/`OnTapSceneTests` verdes · guarda vermelha com quebra plantada · print do palco | 1 |
| 3 | U-WC2-2 · pousar (L) · **feito** (Pair → U-WC2-5; ‹ devolve à doca → por fazer; brilho do segurado = `TsHalo` Edged; Parede a animar ≠ Perdida: a animar esconde os marcadores e a peça fica encaixada por baixo da sobreposição; Perdida = nada se esvai (marcadores ficam), a peça flutua; a marca própria da Perdida = a pergunta, U-WC2-3) | **também (da U-WC2-1):** o grupo aplica o aspeto de cada estado pela `PlaceView` da regra (hoje Lost/Handling/Inside parecem iguais; brilho do segurado não se vê no cartão claro; cantos do Show frame em Placing tapam o fim do cartão); a parede larga os «hold» que ficarem ao sair; testes de `MarkerClusterSelectable`/`WallShowTargets` inertes e hold dentro de hold · opções: `TsShowFrame` look `target`, `TsComet` Ribbon (seta), `EdgeIndicatorView` Icon/Pair/Anchor (telemóvel) · `SnapAidRule` (uma regra de sobreposição), `WorldMediaRule`, `PictureQuadContent`, `group.Lay` + `PlacingAids`, `Snapped` → cantos + cue + vibração + `CelebrateEffect` · 1.2.8 Placing hints + ▶, 5.1 escolhe `w:` · `app/world.json › placing.snap_overlap` · `wall.hints`, `wall.pointers`, `motion.reduce`, `sound.*` · pousar = estado da página, ‹ devolve a peça à doca | 10 % encaixa, 9 % não · máscara dos Jogos · arrasto real encaixa · quebra «1.º canto» vermelha · sítio fora do ecrã: peça do lado certo + chevron · prints 4 looks | 2 |
| 4 | U-WC2-3 · vista da parede (M) ✓ 23 Dez | `TsNotice` + 2 `TsButton` com ícone (linha no «Labels by opt-in» do kit.md) · `WallViewRule` (nada se esvai; pergunta só se a parede se perde mesmo), `OffWallFlow`, `ArPopHost`, relocalizar · 1.2.8 Off the wall + ▶, 8.2 Terms · `off_wall`; sessão `continued[lugar]` · «See it on screen» = `PagePlaceRule.Toggle` (mesma linha do caminho); ‹ fecha a pergunta | olhar ao lado não esvai · perda real → pergunta 1× por lugar · espera o Azu · nunca salta · prints | 3 |
| 5 | U-WC2-4 · voo, impressora, barra (M) ✓ 23 Dez | `TsComet` rasto; `TsCommandRows` Form World + `CommandRowsWidthRule` · `WorldFlyRule`, `WorldPrintRule` · 1.2.8 Flight + ▶ · `fly` · `motion.reduce` · rolar para trás devolve; sair da página devolve tudo à doca **Da U-WC2-2:** o ‹ devolve a peça pousada à doca (não construído na 2). | 300/400/450 ms + Reduzir movimento · ≤ 3 a flutuar · barra mín./90 %/dentro da peça · tira de 3 quadros | 3 |
| 6 | U-WC2-5 · posição (M) ✓ 23 Dez (f543671; campo de visão sem zoom, pílula única 1×/30 s, Auto 5.1 pelo tamanho da peça) | `EdgeIndicatorView` Icon `user` + Pair; `TsNotice` compacto · `StandingRule` (fração do ecrã 50 %, histerese) · 3.1.3 Standing + ▶, 1.2.8 Visitor position · `wall.json › standing`, `MediaWorld.stand_m` · `wall.hints` **Da U-WC2-2:** uma galeria com 2 peças (maqueta b1_two) contra o orçamento de 1 Snap (MD-196): **decidido 23 Dez (U-WC2-5):** a galeria pousa como uma só entrada Snap, um sítio ideal e um chevron de pessoa para todas; cada peça mantém o seu chevron de telemóvel. | auto 4 m → ~6 m · histerese · uma pílula, nunca sobre o Azu · 2 chevrons sem se taparem · prints | 2 |
| 6a | U-WC2-8a · festa ao reencaixar + barra (S) ✓ 23 Dez (peça levantada passa a ajudas «Carried»: não voa de volta sozinha; toque na peça encaixada abre a barra e já não abre o On tap do marcador debaixo) | `SnapAidRule.Party` Full na 1.ª vez, Soft depois (cantos + vibração leve), None ao reencontrar a parede · arrastar uma peça encaixada para fora (`Carry`/`Owns` hoje bloqueados) · barra aberta ~4 s (token `--ts-duration-bar-hold`) e depois `TsCommandRows` World **Folded** (chevron suave); uma barra aberta de cada vez; fica aberta com leitor de ecrã | festa Full→Soft testada; arrastar para fora e reencaixar; barra dobra aos 4 s; prints 4 looks | 5 |
| 6a2 | U-AR-NOZOOM (M) | §20d: o zoom da câmara sai (pinça na câmara) — `ARZoomController` desligado/retirado, `ARZoomState` fora do `StandingFlow` (`StandingRule.Unzoomed` deixa de ser preciso); a pinça fica livre para escalar peças (STUDY4) | pinça não muda o campo de visão; testes da U-WC2-5 verdes | 6a |
| 6b | U-WC2-8b · direção em qualquer ângulo (S) | `EdgeGuideRule.Bearing` a partir do centro da **área livre da câmara** (não da doca nem do ecrã: §20d, o retângulo entre barra de topo/pesquisa, doca aberta e barra de navegação; chevrons, brilho e peças encostadas nessa borda) · zona de canto: a peça pousa no canto · `EdgeIndicatorView` opção **Angle** (chevron no ângulo verdadeiro; §20e: brilho = elipse 2×6 cm sob o chevron, chevron+elipse+telemóvel em bloco; UI de ecrã sempre por cima) · uma só regra para «atrás da câmara»; sem minimapa «Turn round» (§20d) | diagonais e atrás testados; prints | 6a |
| 6g | U-WC2-8g · mexer na peça, núcleo (L) — da U-WC2-STUDY4 | gestos sempre ligados: 1 dedo move na parede, pinça escala 0,25×–4× (ímanes 1× e «cabe no sítio»), 2 dedos inclinam (~15°/cm, inércia 0,3 s, ±75° foto, livre 3D), torção roda no plano (ímanes 0°/90°), toque duplo volta ao sítio; reencaixe só com inclinação < 10°, profundidade < 5 cm, tamanho ±15 % + 10 %; §20e: ✕ em cima à esquerda, escala/mover/repor em cima à direita (toque mostra, somem ~2 s), «Repor» em vez de «Fit to place», ímanes 10 cm/10°/10 %; `PlacingAids.Handle` (máscara para Compose e Jogos); Editor 1.2.8 › Handling | gestos testados; prints | 6b |
| 6h | U-WC2-8h · «Ajustar», profundidade, fantasma, demo View (M) — STUDY4 | botão «Ajustar» no grupo comum da barra: setas 3D vermelho/verde/azul, pega de tamanho, pega de inclinação; profundidade −0,5 m…+2 m com sombra; atrás da parede = fantasma; vê-se o verso; `WorldStatesDemo` linha «View» (frente, 45°, lado, entre peça e parede) + Alt+arrastar para orbitar | demo e prints | 6g |
| 6i | U-WC2-8i · boneco 3D da posição (M) — STUDY4 | boneco verde translúcido 3D, seta 3D que sai de debaixo dele e corre (§20e; sem mancha), à chegada fica dourado + ✓ dourado a subir, ao centro em baixo da área livre da câmara; substitui o chevron 2D da pessoa (o par da U-WC2-5); o chevron dourado do telemóvel fica | prints 4 looks | 6f |
| 6c | U-WC2-8c · ajudas permanentes Follow/Stay (M) — espera a U-WC2-STUDY4 (manipulação: mover peças encaixadas muda o Follow/Stay) — **STUDY4:** o Follow só vale para uma peça ainda no seu sítio; depois da 8g/8h | `PlacingAids.Hold`: **Follow** por omissão na visita (no sítio enquanto ≥ 50 % à vista; descola abaixo; pousa 100 % visível na borda mais perto com o chevron do telemóvel e o brilho; volta a ≥ 60 %); **Stay** para Jogos e Compose; braços em baixo congela · Editor: linha da opção por domínio | histerese 50/60 testada; Stay não segue; prints | 6b |
| 6d | U-WC2-8d · perda a sério v2 + arranque (M) — **rever com §20d:** pergunta com a mensagem «aponta para a parede» como principal e 2 botões suaves «Continue as you are» / «Continue on screen»; parede reencontrada = festa suave + painel RA verde ~4 s (AR-14…20); maquetas na STUDY4 — **STUDY4:** pergunta = «Wall lost» pequeno + a frase de ação, 2 botões empilhados suaves com ícone; ao reencontrar: cantos abrem, vibração leve, aviso verde «Wall found» com OK ~4 s, estado novo `Found` no `ArStatusRule` | (reabre §20 «nada se esvai», proposta dele) a 1 s o conteúdo da parede esvai-se; a página/peça que se lê fica congelada no vidro; pergunta aos 2 s; ao reencontrar, as peças voam de volta sem festa · arranque: cantos do scan + aviso, nunca a pergunta; página aberta antes de achar a parede mostra a peça no ecrã e voa para a parede no 1.º encaixe · Wall Life espera com a parede perdida (seguimento 8b da U-WC2-3) | os 2 fluxos testados; 1 s/2 s em linhas do Editor (afinar no aparelho) | 6c |
| 6e | U-WC2-8e · minimapa no kit (M) — **rever com §20d:** minimapa só com a parede conhecida e o visitante a apontar para fora; real (visitante + parede à escala); nunca com a parede perdida; maquetas na STUDY4 — **STUDY4:** planta da parede = `TsMiniPlan` + opção «Wall» (parede à escala fixa em cima, cone de visão real); só com a parede conhecida, toda fora da área da câmara ≥ 1 s e telemóvel não baixado; o Find fica com o seu `MinimapView` (a mudança para o kit cai) | `MinimapView` passa do Find ao kit com opção **View**; aparece em cima à direita, sob a cabeça, só com a parede toda fora do ecrã há 1 s; `wall.minimap` auto | minimapa aparece/some; Find igual; prints | 6d |
| 6f | U-WC2-8f · peças sem lugar (S) — **substituída por §20d:** sobreposição por omissão (~10 cm à frente, 10 % → 50 %), arranjo tipo grelha, ✕ para fechar uma peça; maquetas na STUDY4 — **STUDY4 (M):** `WorldArrangeRule` na área livre da câmara: cada nova ~10 cm à frente, tapa ~10 %, grelha adaptável, até 50 %, depois a mais antiga volta à doca; a encaixada é âncora | uma regra em pontos de ecrã para qualquer aparelho: lugar livre → encolher até ao mínimo → cascata (a mais nova por cima, cada antiga ≥ 40 % à vista) → a mais antiga volta à doca | telemóvel/tablet × ao alto/deitado testados | 6c |
| 7 | U-WC2-6 · Editor (M) | `WorldMatchRule` (3 pares → posição, rotação, escala; 4.º = erro) · 5.1 «Match 3 points», «Best seen from» + «Stand here»; 0.5 Handles; 9 avisos · `match[3]` em `MediaWorld`/`MediaModel` **Da U-WC2-2:** em Inside/Handling o cartão fica por cima do topo da peça encaixada: o sítio do cartão (`WorldSpotRule`) evita a peça pousada. | 1 clique real por tipo de linha · arrasto = 1 Desfazer · 3 pares reproduzem a transformação · prints | 3, 6 |
| 8 | U-WC2-7 · pele (M) | só folhas de opções no Unity, nas páginas de demo da tab App: chevron + ícone (CTA, sem base preta), contorno, fita, pílula, pergunta, inerte, fundo do Full, anel 3D **Da U-WC2-2:** a peça encostada do lado da doca fica por baixo do Azu (o Azu não está registado como linha da banda); chevron de borda = disco dourado, a maqueta tem disco preto. **Da U-WC2-4:** rasto do voo fraco nos prints; Playful claro: ícones da barra no mundo e texto da doca sobre o vidro com contraste fraco (texto ≥ 4,5:1, no valor do kit); Float sem lugar nem a metade: hoje fica onde tapa menos, alternativa «a mais antiga volta» decide-se com tamanhos do aparelho. **Da U-WC2-5:** o disco do ícone da pessoa fica meio por baixo da barra; com o sítio fora do ecrã em cima, o par de chevrons tapa os botões da barra de pesquisa (o chevron do telemóvel já o fazia); com duas peças, a segunda fica sobre a barra de navegação; Undo do «show spot» (3.1.3) não fica gravado (seguimento curto); o chevron da pessoa segue o lado do chevron do telemóvel e pode apontar contra a direção da pílula (decidir aqui). **Antes da 7:** U-WC2-STUDY3 (§20c) e as rondas de ajuste que ela decidir (festa suave ao reencaixar, barra que se esconde, ajudas permanentes, perda a sério). | folha mockup \| Unity × 4 looks por peça; escolhas nos tokens | 2-7 |
| 8b | seguimentos da U-WC2-3 | **Wall Life numa parede perdida:** os marcadores já não se esvaem em Lost, por isso o `EffectDirector` (espera só com `!ContentShown`) continua a tocar numa parede perdida; rec. esperar também em Lost/Relocalising (toca a linha do `EffectDirector` no kit_lint.baseline: `ThemeController.ReduceCut` → `UiMotion.Of`), na U-WC2-7 ou na ronda do Wall Life. **A banda não guarda a doca:** com a galeria na parede, a peça que descansa no lado (Guide) fica por baixo da doca (`WorldLayer.Band` não regista a doca como linha); da U-WC2-4. *Feito na U-WC2-4:* o papel `WorldRow.Dock` — a doca substitui as linhas Control que a contêm (a folha inteira do cartão); a galeria regista a sua doca em `MediaGalleryMount`; prova `WorldPrintSceneTests.TheRealGalleryDock_KeepsTheRestingBandClear`. **A pergunta:** botões lado a lado do `TsNotice` Stack (kit) vs empilhados tonal/principal da maqueta b5; aspeto na U-WC2-7. **Spike no aparelho** (plan.md §1): braços em baixo mantém o tracking; o que dá `None`; tempo em Relocalising e salto do Immersal; falsas perguntas por 10 min. | — | 4 |
| 9+ | clientes | U-KIT-ITEM (kit; em paralelo com 3-4) → U-MD10 (página no mundo; inclui o teste «ligação do Guia → página do item na parede quando o visitante escolheu Wall», que a U-NAV-CRUMB não pôde provar) → U-MD11 (impressora, ligações) · On tap e cartão em `group.Open` · Azu (Guia; ligação a imagem abre a página do item, ecrã ou parede por `media.place`) · 3D; depois Jogos (`PlacingAids` por nível) e Compose | nos seus domínios | 2-8 |

**Perguntas (sigo a rec. até dizeres):** Q1 hierarquia de 4 níveis com a zona só em dados por agora (rec. sim) · Q2 uma só chave `wall.hints` (rec. uma) · Q3 marcadores inertes: iguais, só sem toque (rec.) ou esbatidos → STUDY · Q4 aba debaixo da peça = opção do `TsCommandRows` (rec.) em vez do `TsOrnament` novo do MD-251 · Q5 fundo do Full (b) ao vivo, (a) offline → STUDY · Q6 anel «na parede» no Playful em acento, não dourado (rec.) → STUDY · Q7 demos num palco de dev no Panorama impresso, aberto pelo ▶ da 1.2.8 (rec.) e não na galeria de componentes.

## 20. v2 · as maquetas: o que ficou decidido (comentários dele, 22 Dez)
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
