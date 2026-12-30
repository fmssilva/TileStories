# On tap · plano por rondas (v2, 30 Dez)
Estado: construído (look OT-01..134, `ontap_close_check.md`); no mundo pelo contentor desde a U-CL-WALL-WORLD. O aspeto da peça é da tab App (`TsPlaceFloat`, `../app-tab/_app-tab.md` §15). Pontas soltas com dono: `_todo.md`. Decisões antigas: `_4.2_TileStories_Lab/design_review/decisions/ontap.md` (OT).

**Cores:** <b style="color:#1d4ed8">Decidido</b> = pelo developer (id ou data) · <b style="color:#b91c1c">Aberto</b> · <b style="color:#15803d">Rec.</b> = a recomendação (num aspeto, fica o default do kit até ele decidir com prints).

**O fluxo do visitante:** 1) toca num marcador › 2) a linha desenha-se do marcador e o painel entra (Premium sobe, Playful salta), botões um a um › 3) Guide · About · Media · Save › 4) um botão que não fica fecha o painel; outro conteúdo toma o mesmo painel › 5) fecha: toque no vazio, 2.º toque no marcador ou ‹.

## Ronda U-ONTAP-MEDIA · o botão Media volta (S, aberta)
![On tap sem Media](../../../TestEvidence/review_29dez/img/audit-04.jpg)
- O botão Media caiu na R2 U-CARD-MEDIA-PREVIEW (6456dba): a oferta lê o conjunto de média do cartão (`CardActions.cs:35,58-63`) e `OnTapPlace.Facts` nunca é preenchido (`OnTapRecords.cs:61`).
- <b style="color:#1d4ed8">Decidido (OT-11):</b> Guide · About · Media · Save. A oferta lê o `MediaService`; prova = teste de cena com 4 botões e prints do lugar com Média (PD, PlL; PL/PlD depois).

## Ronda do aspeto do On tap no Playful (S/M, por escrever; depois da U-KIT-LAYERS-2)
![faixa do título](../../../TestEvidence/rounds/U-CL-WALL/band_compare.jpg)
- <b style="color:#b91c1c">Aberto:</b> faixa dourada do título no Playful: OT-130 pede o pincel Highlight; a maqueta ot5 não tem faixa (título creme no balão azul); hoje atrás de um interruptor no `TsPlaceFloat`. <b style="color:#15803d">Rec.:</b> seguir a maqueta ot5, sem faixa (`TestEvidence/review_29dez/img/mundo-03.jpg`).
- <b style="color:#b91c1c">Aberto:</b> o balão é bem mais pequeno que o da ot5 e esconde o subtítulo (cai por partes inteiras até sumir). <b style="color:#15803d">Rec.:</b> o balão cresce para caber sobretítulo + título + subtítulo como na ot5, pelos tokens `--ts-cmp-place-float-*` (`mundo-01.jpg`).
- <b style="color:#b91c1c">Aberto:</b> maqueta dos botões do On tap: quantos cabem (Guide, About, Media, Save…) (BOARD, 29 Dez). Sem maqueta ainda.
- <b style="color:#1d4ed8">Decidido (29 Dez, U-KIT-REAL-VS-DEMO):</b> On tap Premium = a receita da app (cartão com foto + 4 discos; Playful = balão); a demo `DemoV12OnTap` lê a mesma receita. (`rounds/U-KIT-ONE-LOOK.md` ainda o dá «pending his OK».) A demo do On tap ainda não tem a coroa (passeio da U-KIT-LAYERS-2).

## Ronda do sítio livre (S, por escrever)
![mini-mapa sob o painel](../../../TestEvidence/review_29dez/img/mundo-02.jpg)
- Sem sítio livre na borda (entre a peça assente, o Azu e o plano da parede): o painel toma a forma pequena (burst), na próxima ronda do On tap. <b style="color:#15803d">Rec. tomada (Arquiteto, 26 Dez).</b>
- O plano da parede (`WallPlanFlow.Seat`) senta-se fora dos painéis abertos, numa ronda do plano da parede (defeito: em Away o mini-mapa tapa o canto do painel; no Premium claro o painel encosta ao mini-mapa). <b style="color:#15803d">Rec. tomada (26 Dez).</b>
- Até lá: o painel fica sobre o mais leve (o plano, depois o Azu, depois a linha lateral, a peça por último); no Playful (balão alto) em Away o balão toma o canto de baixo: o Azu sai e o «Through time» esconde-se por baixo do painel (regra dele).
- Azu em cima do título do balão no Playful: decisão no `../guide/_guide.md` (`mundo-04.jpg`).

## Construído · decisões em vigor (uma linha por tema, a mais nova; fontes nomeadas)
| Topic | In force | Source (newest wins) |
|---|---|---|
| What it is | On tap = a wall panel's content (UI document) in the world container; place, size, turn, line = the Wall panel class | OT-31, WP-33, WP-98 |
| The one call | `WorldLayer.Of(session).Place(id).Open(PanelAsk)` → `IWorldPanel`; the container owns every world line (lift, rest wave, parallax, line draw-in, entrance and leave, destroy, marker selection, Wall Life share); the place enters `PlaceState.OnTap`; `OnTapHost` has no world line (guard `WorldOwnerGuardTests.OnTapWorldLines`, kit_lint §14 «world line in on tap») | U-CL-WALL-WORLD |
| One panel per place | another content takes the same container (same anchor, side, line) and closes On tap; another place's open closes this one; one «open panel» on the ladder | D8, WP-48, U-CL-WALL-WORLD |
| Panel gestures | 1st finger decides (`ScreenUIHit.Claim`); pinch 0.6-3×, 2-finger drag moves, 1 finger scrolls, double tap home, ⤢ after moving; no `Handle` (pieces only) | `_world-container.md` §3, WP-06/99-102, OT-134, §19c Q4 |
| Edge guide | slides to the edge pulled by the line → 2 m squeezed on the edge the line leaves by, chevron + glow → 4 m bursts into the small panel (gold rim, photo + name, 26 pt chevron); one mechanism (`EdgeGuideRule`), the camera's free area, not the screen; pressed at the edge it keeps the chevron's reach outside it (the chevron outside the panel, beside it, never over its words) and slides along it clear of the laid pieces, then the side rows, then the Azu's spot (taken), then the wall plan; the chevron follows the slid panel; no room left: the Azu steps out at home rather than cover an open panel or a side row (the panel first on the ladder) | D3, D5, AT-34..43, §20d, §20f, U-CL-WALL-WORLD |
| Pointers | `wall.pointers` off: no chevron and no glow on the panel (the squeeze and the small panel stay: they are the panel) | §18, `WallRegistrations`, U-CL-WALL-WORLD Q3 |
| Entrance / exit | the line draws from the marker (`--ts-duration-draw`), the panel waits for it, enters by the style's role (Premium Rise, Playful Bounce from its anchor), buttons one by one; closing = the entrance played back to the anchor; Reduce motion = no motion, line whole, no rest wave, closed at once | OT-39, OT-99, OT-102, OT-124 |
| Depth | flat · raised (Wall panel › In front of the wall, 10 cm, On tap stops at 12) · layered (the panel at the words' plane, picture and buttons slid by the angle seen: `PanelLiftRule`, the panel's one depth owner; `OnTapDepthRule` retired in U-CL-WALL); band 7100 over the pieces, under their controls; one door `WorldLayers.Seat` | OT-36, §20h (U-WORLD-LAYERS-1), 4b, U-CL-WALL-WORLD |
| Rest motion | ≤ 4 pt and 3°, paused while touched and 1 s after (`OnTapDecl.IdleHoldS`) | OT-38 |
| Marker | stays visible and Selected in its category colour while open; never hides under its own panel | OT-128, WP-54 |
| Closing | a tap on empty space closes it (the card's tap outside); a second tap on the marker closes; a button that does not stay closes it | OT-98, OT-11/14 |
| ‹ | an open On tap is a state of the wall page: ‹ closes it before any laid piece (`WorldLayer.ReturnLaid`: move arrows, piece controls, an open On tap by `Asked.IsOpen` whatever the place's state (Lost, Inside with a pinned piece), then the pieces) | §19 R2/R3, U-MD10, U-CL-WALL-WORLD |
| Hidden | an open control over its centre hides it; the anchor stays | WP-54 |
| Wall inert | while a piece is held or placed, marker taps open nothing | `_world-container.md` §11, §12 (`WorldLayer.Hold`) |
| Lost / Away | pointed away (wall known): nothing fades, the edge guide leads, markers stay, the wall plan after 1 s; lost for real ≥ 1 s: the wall's content fades, the open panel freezes on the glass; the question (≥ 2 s, once per place per visit) only for a page being read: a place that only held its On tap freezes with no question | §20d, §19 R7/R8, `PlaceGroupRule.Lost` (OnTap = Frozen), U-CL-WALL-WORLD Q2 |
| Look | OT-01..134 as built, drawn by the kit part `TsPlaceFloat` (L4: Panel and Bunch forms, `PlaceFloat.uss`, `--ts-cmp-place-float-*`); `OnTapView` fills it with words, keys, kinds, the ramp rule and the bunch layout, 0 look lines; the balloon body is `--ts-ontap-balloon-w` wide, words that do not fit drop whole parts (the eyebrow's «·» parts, then the subtitle's «,» parts), the panel's corners `--ts-radius-l`; a running wall_fixed label is never read from behind (`MarkerBillboard` asks `MarkerOrientationResolver` with `readFromFront`), the Editor's preview shows the authored facing | U-CL-WALL-WORLD Q1, U-CL-WALL |

- Rondas: U-CL-WALL (`TsPlaceFloat` L4 + `PlaceFloatRule`; `OnTapDepthRule` saiu), U-CL-WALL-WORLD (On tap pelo contentor), U-ONTAP-SEAT (o Azu ocupa o seu destino ao andar; `WallPanelView.HoldsSeat`; TheFiveStates verde ×5).
- <b style="color:#b91c1c">Aberto:</b> sombra do pé da pesquisa (Premium claro): nos prints da U-CL-WALL não há sombra à parte, só a borda de baixo do volume de vidro do kit. <b style="color:#15803d">Rec.:</b> fechar, salvo se ele ainda a vir no telefone.

Conflicts settled (newest taken): `_world-container.md` §12 (22 Dez) «perdida: On tap esvai» vs §19 R7 (25 Dez) «o painel congela no vidro» → frozen. Round U-CL-WALL-WORLD Acceptance 7 «hints follow `wall.hints`» vs §18 + `WallRegistrations` → `wall.pointers`.

Demo: App › 1.2.8 › On tap in the world (▶ `OnTapWorldDemo`: open, Media open, beside a laid piece, squeezed 2 m, off screen 4 m, away, lost, closed by ‹). Tests: `OnTapWorldSceneTests`, `OnTapFlowTests`, `OnTapSceneTests`, `PanelLiftRuleTests`.
