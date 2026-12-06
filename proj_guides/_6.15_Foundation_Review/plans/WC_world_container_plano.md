# Plano Unity · WC · O contentor do mundo (Painel na parede)
Estado: **aprovado pelo developer a 06 dez (as 12 recomendações)**, com uma mudança dele no Editor (06 dez): a 2.5 guarda só as regras gerais do contentor + uma tabela só de leitura «quem usa e o que muda»; cada cliente (Azu, marcadores, etiquetas, painel, linhas, remendos) configura os seus valores no seu nó, herdando a omissão (célula vazia = omissão). Afeta o W4 e a decisão 6. W0 já; W1-W10 depois da sessão de 7 dez. Base: V9 (tokens do mundo) e V1f4 (o tablet na parede).

## Em resumo
- No Unity há 9 regras repetidas: lado livre, faixa do ecrã, vizinhos no ecrã, virar, tamanho, cm→px, linhas, desempate e pinça.
- Fica uma casa para cada uma: `Wall/Runtime/Rules/World/` e o `WallPanelView`.
- Antes de segunda (7 dez) não muda nada nos marcadores: o LOD e o tamanho são medidos nesse dia.
- **Diferença encontrada:** o V9 diz que o conteúdo é desenhado a 240 px; o V1f4 diz 390 px (o cartão do telemóvel). O plano segue o V1f4 (390 px), por ser o mais recente.

## O que já existe
| Peça | Ficheiro (Framework/) | O que faz | Quem a usa | Testes | Classe V9 |
|---|---|---|---|---|---|
| Lado livre do On tap | `Wall/…/Rules/OnTap/OnTapSpotRule` | escolhe um dos 8 lados livres, alcance em cm, lado mantido, limites | `OnTapRule`, `OnTapRouteRule` (sem cena) | `WallOnTapSpotRuleTests`, `…GeometryTests` | Painel |
| Faixa do ecrã | `SpotBand.Of` (`Records/OnTapRecords`) | zona livre: margens, 2 alvos de toque em cima, barra em baixo | `OnTapSpotRule`, `OnTapArcRule` | idem | todas |
| Margens seguras | `Services/…/Ui/Shared/SafeAreaHelper` | margens do entalhe | cartão, Explorar, Pesquisa, zoom | `SafeAreaHelperTests` | entra na faixa |
| Dobra do On tap | `OnTapFacingRule`, `OnTapDecl.HingeDeg` 30, parte Facing do compositor | roda só depois dos 30° | `OnTapComposeRule`, `OnTapDepthRule` | `WallOnTapPieceRulesTests` | Painel |
| Profundidade | `OnTapDepthRule` (lift 10–12 cm, camadas) | distância à parede | `OnTapComposeRule` | idem | Painel |
| Escala do flutuante | `OnTapSpotRule.Scale` (zoom 1–1,25) | tamanho no ecrã | — | idem | Painel |
| Virar marcadores | `MarkerOrientationResolver`, `MarkerBillboard` (+`MarkerChildOrientation`) | modos `wall_fixed` · `yaw_only` · `always_facing_camera`; cima | `MarkerView`, Editor (`FacingEditAdvice`) | `MarkerOrientationResolverTests` + 8 | Marcador, Etiqueta |
| Tamanho do marcador | `HierarchyLevelEntry.size_cm` → `MarkerView` (/100) | cm reais por nível, sem mínimo no ecrã | `MarkerView` | `HierarchyLevelSizeRangeTests` | Marcador |
| LOD | `LODController`, `LodSettings`, `LodStats` | distância → quantos se veem; densidade (encolher, agrupar) | `WallSession` | `LODControllerTests` + 15 | Marcador |
| Agrupar | `ClusterGrouping` (union-find, `density_radius_px`) | grupos no ecrã | `LODController` | `ClusterGroupingTests` + 4 | Marcador |
| Desvio | `MarkerOverlapResolver` (890 linhas, 3 algoritmos, histerese) | afasta etiquetas e marcadores | `LODController` (passo 8) | `Displacement*` (14) | Etiqueta |
| Grupos do desvio | `MarkerOverlapResolver.BuildOverlapGroups` | outro union-find (`overlap_threshold_px`) | o próprio | `DisplacementComputeTests` | Etiqueta |
| Desempate | `DisplacementTieBreakStrategy` (omissão `symmetric`) + `MarkerHierarchyResolver.priority` | quem cede | desvio, corte do LOD | `…TieBreakStrategyTests`, `HierarchyPriority…` | escada |
| Toque no meio de vizinhos | `ZoomOnSelectController.CountNeighbours` | 3.º contador de vizinhos | o próprio | `ARZoom*` | Marcador |
| Linha guia | `MarkerLeaderLine` (LineRenderer, largura em **m**, no prefab) | do sítio verdadeiro ao deslocado | `MarkerView` | `LeaderLineGeometryTests`, `…RealMarkerTests` | Linha |
| Linhas do On tap | `OnTapRouteRule`, `OnTapDecl.LinePt` (**pt**), `OnTapSettings.line_cm` (**cm**) | caminho e larguras | rules | `WallOnTap*` | Linha |
| Unidades | `WallUnits`, `WallPlaneData` | unidade da parede ↔ cm ↔ m | zonas, secções, cópia | `WallUnitsTests` | conversão |
| cm à mão | `MarkerView` ×4, `ArPlacementRule`, `Search/DisplacementDemoLayout` (`/100f`) | cm → m sem regra | — | — | conversão |
| Zoom da câmara | `ARZoomMath`, `ARZoomGestureInput`, `ARZoomController`, `ZoomControlView` | pinça, duplo toque, botões | AR e parede plana | `ARZoomMathTests` + 4 | — |
| Pinça de imagem | `Card/…/ZoomPanRule`, `ZoomPanSurface` | pinça à volta do ponto, arrastar | `zoom_image`, visor | — | — |
| Parede plana | `FlatWallView` (EnhancedTouch) | arrastar e pinça sem AR | sessão | — | — |
| Modelo em AR | `Card/…/ArPlacementRule` | pôr um modelo à frente da parede (cm, virado ao visitante) | `ArPlacementService` | `ArPlacementTests` | fica (é 3D, não é painel) |
| Azu no mundo, balão, remendos do tempo, cartão na parede | — | **não existem no Unity** (`TourStageRule` só escolhe o palco) | — | — | Azu, Remendo, Painel |

**Não existe ainda:** `OnTapView`, `CardOnWallView`, Azu no mundo, `TimePatch`, nenhum UIDocument em world space. Juntar agora custa pouco.

## Duplicações
| Regra | Fica (keeper) | Junta | Sai |
|---|---|---|---|
| Lado livre | `WorldSpotRule` (nasce do `OnTapSpotRule`) | painel (On tap e cartão), Azu | `OnTapSpotRule`. O `MarkerOverlapResolver` fica como algoritmo das etiquetas, a ler a mesma faixa e a mesma escada |
| Faixa do ecrã | `ScreenBandRule` (nova) | `SpotBand.Of`, margens do `SafeAreaHelper`, retângulos dos controlos (barra, folha, Mini, zoom), `bandY1` do arco | `SpotBand.Of` |
| Vizinhos no ecrã | `ScreenNeighbours` (com o union-find do `ClusterGrouping`) | `BuildOverlapGroups`, a contagem do `EvaluateDensity`, `CountNeighbours` | 2 union-find e 1 contador |
| Virar | `WorldTurnRule` (o `MarkerOrientationResolver` mudado de nome, com mais um modo: `yaw_capped`, teto em graus) | a dobra do On tap | `OnTapFacingRule`, `OnTapDecl.HingeDeg`, a parte Facing do compositor |
| Tamanho | `WorldSizeRule` (cm → px pela distância e pelo FOV, com mín./máx.) | `OnTapSpotRule.Scale`, `size_cm` dos marcadores (ganha o mínimo de 44 px) | `Scale` |
| cm ↔ m ↔ px | `WallUnits` + `ScreenScale` (uma conversão) | `/100f` à mão, `ReachPx`, `cm*pxPerCm` do lift | as contas inline (`WallCopyRule.Px` fica: é a densidade da textura) |
| Linhas | `WorldLineView` (LineRenderer no plano da parede; a pele vem do estilo) | `MarkerLeaderLine` (a classe fica no prefab, a desenhar com a vista nova), os 6 estilos de linha do On tap, o fio do cartão | `DisplacementSettings.leader_line_width` (m) e `OnTapSettings.line_cm` (cm) passam para as classes |
| Desempate | uma escada `PriorityLadder` (painel › Azu › marcadores › etiquetas; entre marcadores, o nível) | `DisplacementTieBreakStrategy` | nada (`symmetric` fica como opção, mas a omissão passa a `lower_priority_only`) |
| Pinça e duplo toque | `PinchRule` (Services.Ui) | `ARZoomMath.PinchScaleForDelta`/`IsDoubleTapOK`, `ZoomPanRule.ZoomAbout`, o arrastar da parede plana | as cópias (o ciclo de níveis de zoom fica no `ARZoomMath`) |
| Histerese | **não se junta**: são 3 coisas diferentes (distância do LOD, 2 ciclos do desvio, bónus do lado mantido) | — | — |

## Onde vive
**Onde (3 opções):**
- **A · Recomendado.** Dentro do Wall:
  - regras em `Wall/Runtime/Rules/World/`;
  - registos em `Records/WorldRecords`;
  - vistas em `Wall/Runtime/Panel/World/` e `Lines/World/`;
  - dados num documento novo da parede, `world.json` (`WorldDocument`, família `world`).
  - As 2 regras só de ecrã (`ScreenBandRule`, `PinchRule`) vão para `Services/Runtime/Ui/Shared/`, ao lado do `SafeAreaHelper`.
  - Porquê: Cartão, Guia, Tempo e AppShell já dependem do Wall, por isso as setas apontam para baixo e não há assembly nova. A tabela vive na parede, como o resto da 2.5.
- **B · Um domínio novo `TileStories.World`, abaixo do Wall.**
  - Bom: fronteira limpa.
  - Mau: a tabela pertence à parede (nó 2.5 do Wall), por isso o mesmo assunto ficaria com dois donos. Também obriga a registos novos e a uma linha nova no DOMAINS.
- **C · Tudo em Services.** Não serve: os cm precisam da escala da parede (Data), e o Services não pode depender do Data.

**Como (3 opções):**
1. **Recomendado.**
   - As predefinições das classes ficam num registo no código (`WorldClasses`).
   - O `world.json` guarda os valores da parede.
   - Cada componente declara a sua classe no código (`WorldClass.Panel`).
   - Um só passe por frame (`WorldLayer`, na ordem da escada) resolve painel → Azu, e diz ao LOD que retângulos estão ocupados.
2. Um ScriptableObject por classe: seria editado no Inspector, fora do POI Editor. Rejeitado.
3. Cada componente com os seus campos: é o que temos hoje, a duplicação. Rejeitado.

Seta para cima: o Cartão e o Guia registam o seu conteúdo no painel, e o AppShell e o Cartão registam os seus controlos na faixa. Ambos usam um registo que o nível de baixo é dono (`WorldLayer.Of(session)`).

## O contentor
**`WallPanelView`** (nome recomendado; no Editor, «Wall panel»).

| O painel é dono de | O conteúdo é dono de |
|---|---|
| a âncora (o marcador, que nunca se esconde) e a linha até ele (`WorldLineView`, comprimento máx. da classe) | a sua disposição a 390 px de largura de desenho |
| o lado livre (`WorldSpotRule`) e o lado mantido | os seus botões, a rolagem e as palavras |
| o tamanho: 60 cm reais, entre 20 e 60 % do ecrã, escala uniforme (`WallPanelSizeRule` sobre `WorldSizeRule`) | o que mostra em cada passo |
| virar: teto de ±30° (`WallPanelTurnRule` = `WorldTurnRule`, modo `yaw_capped`) | a pele (vidro denso no Premium, moldura à mão no Playful), que vem do estilo |
| a distância à parede (o lift passa ao painel; «Layered» fica: camadas filhas do mesmo painel) | os toques dentro do conteúdo |
| pinça e arrastar do visitante; duplo toque repõe; avisa «movido» | — |
| esconder-se sob os controlos (`ScreenBandRule`) | — |

- **Sem botões no painel.** «Back to its place» aparece fora dele (no Mini, segundo o V1f4) quando o painel avisa «movido».
- **Registos:** `WorldClassEntry` (virar, tamanho cm, mín. px, máx. %, esconde), `WallPanelState` (lado, deslocamento do visitante, escala, movido), `ScreenBand`, `WorldOccupant` (retângulo + degrau na escada).
- **Caminho no Unity:**
  - UIDocument em world space (`PanelRenderMode.WorldSpace`, tamanho fixo de 390 × h px de desenho), com a escala do transform dada pela regra de tamanho;
  - LineRenderer em `TransformZ`, no plano da parede;
  - EnhancedTouch com projeção no plano da parede;
  - um toque que começa no painel é do painel; os outros vão para a pinça da câmara (o `ARZoomGestureInput` já deixa em paz os toques na UI do ecrã).
  - A API exata confirma-se com `unity_reflect` no kit.
- **Regra a mudar:** `10` §1.5 diz «world space → uGUI». Os marcadores continuam em uGUI; o painel precisa de UI Toolkit em world space, porque o cartão já é UI Toolkit.
- **Conteúdos:**
  - o `OnTapView` (M3) é desenhado como conteúdo, com a mesma escala: o flutuante, mais estreito, fica proporcionalmente menor;
  - o `CardOnWallView` é o documento do cartão a 390 px, sem cabeçalho, sem barra e sem botões.

## Editor e dados
- **2.5 passa a «In the world»** (id novo `global.in-the-world`, com entrada em `renamed`).
  - Primeiro a tabela das classes; depois Orientação · LOD · Zoom · Deslocamento, como estão.
  - Colunas: Classe · Quem declara (passiva) · Virar (modo + graus) · Tamanho (cm · mín. px · máx. %) · Cede a (passiva, vem da escada) · Esconde sob controlos.
  - Linhas: Wall panel · Azu + balloon · Marker · Label · Line · Patch. As células que não se aplicam ficam cinzentas, com o motivo.
  - O tamanho do Marker aponta para a 2.2 («cm por nível ›»).
  - Um ▶ no cabeçalho abre o painel na parede de demonstração.
  - Linha passiva: «legível até ~1,1 m».
- **On tap** (hoje 2.7 no Unity; no Lab, 1.3 / «AR screen and camera»):
  - saem «Line at most», «Compose › Facing» e a dobra da linha passiva;
  - entra uma referência: «Lugar, tamanho e virar: In the world › Wall panel ›».
- **4.x «On the wall»** (nó novo do cartão): só a apresentação (o que o tablet mostra), com uma referência à 2.5.
- **1.2 Estilos › Componentes:** ganha «Wall panel» (só a pele: borda, moldura, traço da linha).
- **Dados:**
  - `world.json`, versão 1 (família nova; nunca um campo novo na raiz do `WallConfigData`). Se falta, valem as predefinições do código.
  - O 1.º carregamento lê `displacement_settings.leader_line_width` (m → cm da classe Line).
  - Depois, `markers.json` v4 → v5 tira `leader_line_width` (um passo no `WallDataMigrator`).
  - `OnTapSettings.line_cm` → «linha máx.» da classe Painel. No Unity não há ficheiro `on-tap.json`, por isso é só código; no Lab é o `D.app.onTap.line_cm`.
  - Na LivingRoom não há valores guardados de LOD nem de desvio (valem as omissões), por isso mudar a omissão do desempate muda-a logo: fica para depois de segunda.
- **Índice:** os nós e as linhas acima, `counts` regenerados, `EditorRowBindingTests`. As mudanças de separador e de nó de topo são tuas (ver as decisões).

## Passos
| Passo | O quê | Apaga | Risco | Quando |
|---|---|---|---|---|
| W0 | Kit: registos + regras puras (`WorldSpotRule`, `ScreenBandRule`, `WorldSizeRule`, `WallPanelTurnRule`, `PriorityLadder`, `ScreenScale`) com NUnit fora do Unity | — | nenhum | **já** (paralelo) |
| W1 | `Rules/World/` no Unity: mover e renomear as regras do On tap; testes movidos | `OnTapSpotRule`, `OnTapFacingRule`, `SpotBand.Of`, `HingeDeg`, `Scale` | baixo: nenhuma cena as chama | **antes de segunda**, pode entrar no master |
| W2 | `WallPanelView` + `WorldLineView` com um conteúdo de teste numa cena PlayMode (tamanho, teto, lado, faixa, pinça, «movido») | — | médio: o toque em world space no tablet ainda não foi provado | antes de segunda, **só no ramo** (fora do build de segunda) |
| — | **Sessão do tablet, seg. 7 dez:** mede o LOD e o tamanho dos marcadores como estão hoje | — | — | 7 dez |
| W3 | Ronda no Lab V9L: `D.wall.world`, um solver e uma faixa, a tabela da 2.5 com a sua demo (o Lab vai à frente) | as 4 faixas e os 3 solvers do Lab | baixo | em paralelo com W0–W2 |
| W4 | Dados e Editor: `world.json` v1, `markers` v5, 2.5 «In the world», referências no On tap e no 4.x, saem as linhas do On tap | linhas «Line at most», «Facing», a dobra | médio | depois de seg. e do W3 |
| W5 | Marcadores entram: mínimo de 44 px, escondem-se sob os controlos e sob o painel, escada no passo 8, `ScreenNeighbours`, omissão do desempate | `BuildOverlapGroups`, `CountNeighbours`, a contagem do `EvaluateDensity` | **alto** (LOD e desvio: 30+ testes) | depois de seg., com os números medidos |
| W6 | Linhas: `MarkerLeaderLine` e as linhas do On tap desenham com o `WorldLineView` | o LineRenderer próprio, `leader_line_width`, `LinePt` → classe | médio | depois do W5 |
| W7 | Conteúdos: `OnTapView` como conteúdo (com o M3); `CardOnWallView` + Mini (com o bloco V1f4) | o lugar e a escala próprios de cada um | médio | quando os blocos chegarem |
| W8 | `PinchRule` em Services.Ui: zoom da câmara, imagem do cartão, painel | as cópias no `ARZoomMath` e no `ZoomPanRule` | baixo-médio | depois de seg. |
| W9 | cm → m numa só regra (`MarkerView`, `ArPlacementRule`, demos) | os `/100f` | baixo | com o W5 |
| W10 | Azu e Remendos declaram a sua classe quando forem construídos (Azu: 15 cm, 64–96 px, 2.º degrau; Remendo: fixo) | — | — | quando forem construídos |

Cada passo deixa os testes verdes. Antes de segunda nada toca nos marcadores, no LOD, no desvio, no `markers.json` nem na cena do build.

## Testes
- **Regras puras (EditMode):**
  - lado livre (casos movidos + obstáculos + faixa);
  - faixa: entalhe, barra, folha a meio, Mini; telemóvel e tablet; ao alto e deitado;
  - tamanho: a tabela do V9 (0,8 m → 60 %, 1 m → 48 %, 1,5 m → 32 %, 2,4 m → 20 %) e o mínimo de 44 px;
  - teto: yaw 0/20/30/45/−60 → 0/20/30/30/−30;
  - escada;
  - `ScreenNeighbours`: os mesmos grupos que os 2 union-find antigos, em posições gravadas, antes de os apagar;
  - migração v4 → v5 e o `world.json` (ida e volta, omissões, m → cm);
  - `RulePurityTests` cobre `Rules/World/`.
- **PlayMode, uma cena real por comportamento junto:**
  - o painel na parede de demonstração (tamanho a 3 distâncias, teto a 45°, some sob a folha e a barra, pinça + arrastar + duplo toque, «movido»);
  - marcadores sob o painel escondem-se (W5);
  - linha guia partilhada (`DisplacementSettingsRealMarkerTests` fica);
  - On tap como conteúdo;
  - cartão na parede.
- **Uma quebra plantada por família**, vista vermelha uma vez: lado sempre igual · faixa sem barra · tamanho sem limite · sem teto · escada trocada · raio dos vizinhos errado · migração sem semente.
- **Níveis:**
  - Feature `[Category("World")]` em cada passo;
  - no W5, as famílias LOD, Desvio e Orientação, mais o CORE uma vez;
  - Editor: `EditorRowBindingTests` e o test10x do Lab.

## Decisões a confirmar
1. Onde vive: Wall `Rules/World/` + documento `world.json`; só a faixa e a pinça em Services.Ui. Recomendado: assim (A).
2. Largura de desenho: 390 px (V1f4) em vez dos 240 do V9. Recomendado: 390.
3. Uma escala única (60 cm ↔ 390 px) para todos os conteúdos: o On tap fica proporcionalmente menor, com o texto do mesmo tamanho real. Recomendado: assim.
4. Virar: um só `WorldTurnRule` (o resolver dos marcadores, com o modo `yaw_capped`). Recomendado: assim; a dobra sai.
5. Lift e Layered: passam a ser do painel, e as camadas ficam filhas dele. Recomendado: manter as duas.
6. Desempate: a omissão passa a `lower_priority_only` (como no Lab), e `symmetric` fica como opção. Recomendado: sim, depois de segunda.
7. Marcador: cm por nível com mínimo de 44 px. Recomendado: sim, no W5, com os números de segunda.
8. Chão de 20 %: manter, com a linha «legível até ~1,1 m» e a pinça. Recomendado: manter.
9. «Cede a» na tabela: só leitura, porque a escada é uma só, no código. Recomendado: só leitura.
10. Regra `10` §1.5: permitir UI Toolkit em world space para painéis (os marcadores ficam em uGUI). Recomendado: sim.
11. Nós do Editor: 2.5 renomeada «In the world», nó novo 4.x «On the wall», e «Wall panel» na 1.2. Recomendado: assim (são mudanças tuas no índice).
12. Ordem: W0–W2 já (W2 só no ramo); tudo o que toca marcadores depois de segunda; a ronda V9L no Lab antes do W4. Recomendado: assim.
