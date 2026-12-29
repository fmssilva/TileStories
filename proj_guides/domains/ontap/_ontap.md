# On tap · decisions in force
State: built (look OT-01..134, `ontap_close_check.md`); in the world through the container since U-CL-WALL-WORLD. One line per topic, the newest decision; sources named. Open items: `_todo.md`.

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

Conflicts settled (newest taken): `_world-container.md` §12 (22 Dez) «perdida: On tap esvai» vs §19 R7 (25 Dez) «o painel congela no vidro» → frozen. Round U-CL-WALL-WORLD Acceptance 7 «hints follow `wall.hints`» vs §18 + `WallRegistrations` → `wall.pointers`.

Demo: App › 1.2.8 › On tap in the world (▶ `OnTapWorldDemo`: open, Media open, beside a laid piece, squeezed 2 m, off screen 4 m, away, lost, closed by ‹). Tests: `OnTapWorldSceneTests`, `OnTapFlowTests`, `OnTapSceneTests`, `PanelLiftRuleTests`.

## Em aberto (revisão geral 29 Dez; detalhe em `_todo.md`)
- Faixa dourada do título no Playful. Rec.: seguir a maqueta ot5, sem faixa. `TestEvidence/review_29dez/img/mundo-03.jpg`
- Balão Playful mais pequeno que a ot5 e sem subtítulo. Rec.: ronda de aspeto do On tap, pelos tokens `--ts-cmp-place-float-*`. `TestEvidence/review_29dez/img/mundo-01.jpg`
- Defeito: em Away o mini-mapa tapa o canto do painel (`WallPlanFlow.Seat`). `TestEvidence/review_29dez/img/mundo-02.jpg`
- Azu em cima do título do balão no Playful: decisão em `../guide/_guide.md`. `TestEvidence/review_29dez/img/mundo-04.jpg`

**Auditoria 29 Dez:** o botão Media caiu na R2 U-CARD-MEDIA-PREVIEW (6456dba): a oferta lê o conjunto de média do cartão (`CardActions.cs:35,58-63`) e `OnTapPlace.Facts` nunca é preenchido (`OnTapRecords.cs:61`). OT-11 continua (Guide · About · Media · Save). Ronda U-ONTAP-MEDIA (S). Prova: `TestEvidence/review_29dez/img/audit-04.jpg`.
