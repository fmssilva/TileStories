# U-MD2 · App tab controls for Media · L · engine now · skin after LY-MD
Shared rules + names: `_README.md` §1-§2. Gate: engine open (doc final validated 12 Dec); skin = LY-MD validated. Depends on APP A1 (built: `GlassRule`, theme engine); skin on A2. Independent of U-MD1 (may swap). Every piece is an App tab element, so other domains use it too (MD-145, 203, 223, 262): built once, in Services.Ui/LookKit, never inside Media.

## Goal
The App tab gains the controls the Media pages need, each with its 1.2.x row and a component gallery entry:
- three glass roles;
- the Field as one filter button;
- a compact Segmented;
- the Sub-row's raised well, period keys and inner line;
- an expanded list row;
- an animated icon;
- the picture link and the countdown pill;
- the Celebration effect + the Snapped cue;
- one gesture table;
- one fade rule.

Buttons keep the 4 App tab states, with no new study (MD-155, 169, 187).

**Done =**
- Gallery prints of each element: Premium + Playful, light + dark, phone portrait.
- Editor 1.2.1 / 1.2.3 / 1.2.4 / 1.2.5 / 1.2.12 › Gestures rows in dark-skin prints.
- The fixtures under Tests are green in the copied XML.
- Every element is used by nothing but the gallery until U-MD3/U-MD4 adopt it.

## Decisions (verbatim, ticked)
- [x] MD-02 · Papel novo da tab App «Media glass» `--ts-glass-media`: Premium claro 40 %, escuro 48 %, Bright light 70 %; Playful = moldura sólida com câmara à volta · rec. · Dev 09 dez
- [x] MD-04 · Palavras só em placas `--ts-glass-over`; Unity sobe o alfa da placa até ≥ 5:1 no pior píxel da câmara (PictureLuminance) · rec. · → em parte substituída por MD-20 (a placa = Panel glass 82 %; fica a regra ≥ 5:1)
- [x] MD-20 · Placas por trás das palavras = Panel glass 82 % (Premium claro); o Media glass fica 40 % · rec. · MD2 (MD-04 ajustado)
- [x] MD-100 · Gestos como no Fotos: com zoom, 1 ou 2 dedos movem; na borda resiste e depois passa à seguinte; uma tabela para todos os tipos; lista «Gestures» na tab App só de leitura, gerada do `GestureMap` · rec. · MD7
- [x] MD-124 · Encaixe sem olhar: um toque leve (háptico Success) + som suave; pista = Selection tick; falhar sem som; cue novo «Snapped» (+ «Snap hint») em 1.4; Premium = brilho dourado + carrilhão + frase calma; Playful = estrelas das cores dos papéis + «pop» + frase alegre; som desligado = só háptico; Reduzir movimento = sem estrelas · Editor 1.4 › The cues · código `CueRegistry` (já existe) · dados `app/sound.json › cues[]` · rec. · MD8 (comentário dele) · → em parte substituída por MD-144 (o visual da vitória)
- [x] MD-137 · Ícone Animate novo = bola a saltar numa moldura de filme (6 fotogramas, 0,9 s, 2 voltas e para no 3.º; Reduzir movimento = fotograma parado); usado no botão Animate, no filtro Animations, nas miniaturas e na lista (em vez de ▶) · Editor 1.2.3 Elements › UI icons › Animate (animated, ro) · código `Services/Runtime/Ui/Components/Icons/TsAnimatedIcon` (folha de sprites ou fotogramas vetoriais em `UiIcons`) · dados nenhum · rec. · MD9 (comentário 8)
- [x] MD-144 · Vitória do encaixe: Premium = selo dourado que se desenha à volta da peça + um brilho que a atravessa + 10 faíscas douradas lentas (1,0 s) + «In place»; Playful = «pop» + confetes das cores dos papéis com gravidade + carimbo «Yes!» (1,2 s, `--ts-duration-celebrate`); Reduzir movimento = um brilho parado + «In place»; háptico Success + som (MD-124) · Editor 1.2.5 Effects › Celebration (por estilo; Off) · código `Services/Runtime/Ui/Effects/Celebrate/CelebrateEffect` + `ConfettiRule` (puro: velocidade, gravidade, rotação), peças UITK em pool (ou ParticleSystem no world container) · dados `app/effects.json › celebration {premium, playful}` · rec. · MD9 (comentário 11; muda o visual do MD-124)
- [x] MD-148 · Períodos + momentos = um só bloco «When» no aspeto da Sub-row dentro do painel: cantos redondos, linha azul em cima, look afundado (sombra interior) por omissão; elevado e brilho = opções · Editor 1.2.4 Sub-row › Well look (Sunk (default) · Raised · Glow) · código `TsVolume` com camadas inset (`--vol: well`, `VolumeRule` já lê inset) · dados `app/design.json › theme.cells[well.look]` · rec. · MD10 (comentário 2) · → em parte substituída por MD-166 (elevado por omissão)
- [x] MD-154 · Cada linha da lista colapsada: pré-visualização · título · duração · ▶; se a animação tem descrição própria, chevron à direita (⌄/⌃); tocar no chevron ou na linha abre-a; a que toca fica marcada (fundo + barra de progresso) · Editor 5.1 uma animação › About (opcional) · código `TsListRow` + estado novo «expanded» (elemento da tab App, 1.2.4 List and row) · dados `animation.about?` · rec. · MD10 (comentário 5)
- [x] MD-155 · Comandos e trilho de tipos usam só os 4 estados globais da tab App: Normal · Selected (✓ + palavras mais fortes) · CTA (luz dourada) · CTA + selected; usos: On the wall = CTA (CTA + selected quando a imagem está na parede), Animate a tocar = Selected; tipos: All = Selected por omissão, o tipo destaque do lugar = CTA (1 por vista), escolhido = CTA + selected · código `TsIconButton` kind cta × state selected (`ButtonStateRule`, existem) · rec. · MD10 (comentário 6)
- [x] MD-166 · Bloco When = elevado por omissão: a linha elevada da Sub-row da tab App (OT-71/77): face `--ts-sheet-open`, `--ts-radius-l`, linha `--ts-accent`, `--ts-shadow-raised` + aresta de luz `--ts-glass-over-edge` (forma levantada do Field, LY2-34); o painel aberto fica no vidro da barra (sem 2.ª placa branca), por isso o When é a superfície mais clara e alta; afundado e brilho = opções · Editor 1.2.4 Sub-row › Well look (Raised (default) · Sunk · Glow) · código `SubRowView` look raised · dados `design.json › theme.cells[well.look]=raised` · rec. · MD11 (comentário 1; muda o omissão do MD-148)
- [x] MD-167 · 2.ª linha de um momento (1755 aberto): a mesma linha elevada, 4 cantos redondos; o ⌃ num disco de vidro `--ts-glass-over` (36 pt, alvo 44) centrado na linha azul do topo, no canto direito, a linha vê-se por trás · código pele do `SubRowView` (inner) · rec. · MD11 (comentário 2; afina MD-147)
- [x] MD-168 · Um só controlo de filtros: linha 1 = Grid ‖ Timeline + o Field da tab App (forma de pesquisa) em modo botão: «número + o quê» («All · 12 · all time · story order», «3 Animations · 1755»), o número primeiro, o resto esvai-se por alfa sob o ícone de filtros dentro do Field; tocar em qualquer sítio abre o painel (ícone «open», entalhe); escolhido ≠ All = aro de escolhido; limpar = «All» no trilho do painel; saem o chip «… ×» e o botão Filters à parte · Editor 1.2.4 Fields › Filter field (novo modo, ro) · código `TsField` modo button + `GalleryFilterRule.Summary(state)` · rec. · MD11 (comentário 3; muda a linha 1 do MD-127/149/150)
- [x] MD-169 · Botões: só os 4 estados da tab App (`TsIconButton` kind glass/cta × state selected, `ButtonStateRule`), confirmado sem estudo novo; as maquetas da R8 só com tokens (`--ts-glass-panel`, `--ts-sheet-open`, `--ts-shadow-raised`, `--ts-surface-2`, `--ts-glass-over(-edge)`); a pele local das maquetas R5-R7 (`.md2-plate`, `.m9-pan`, `.m8-inner`, `.m10-when`) fica só como registo; referência dos pacotes = R8 · rec. · MD11 (comentário 4; confirma MD-155)
- [x] MD-170 · Banda branca (regra da tab App): um desvanecer só na borda real de quem rola (`FadePainter` na viewport), na cor do fundo real com o mesmo alfa (nunca mais denso); sobre vidro ou câmara esvai-se o conteúdo por alfa; nunca uma peça solta; auditoria: maquetas R6 `.m6-fade` (corrigida), R7 `.m10-pf/.m10-tf` (tinta 97 % sobre vidro 82 %, corrigida na R8); Unity (só leitura) `.ts-composed__fade` tinta `--ts-surface` por omissão, `TsChipRow` `--ts-chiprow-fade` = chão do ecrã, névoa do `SubRowView` cai em `--ts-surface` opaco, `TsTopBar` `--ts-top-fade` cor fixa, `OpenSectionView` (por medir); cartão LY2-31/32/38 e faixa do guia LY-28 sem risco · rec. · MD11 (comentário 5) · → notas para DC/tab App, não feitas aqui
- [x] MD-184 · Filtros = UM botão: o Field inteiro (texto + ícone) é o alvo e mostra o estado: premido = o Field todo encolhe a 97 % e afunda (`--ts-surface-2` + sombra interior); escolhido = aro de escolhido e texto + ícone em acento no Field todo; aberto = escolhido + halo + ícone ⌃ + entalhe; o ícone perde o disco e o aro próprios · Editor 1.2.4 Fields › Filter field (sem linha nova) · código `TsField` modo button: o estado vive no contentor (`ButtonStateRule` aplicado ao Field) · rec. · MD12 (comentário 1; afina MD-168)
- [x] MD-185 · Períodos tocáveis numa só linha: cada era = tecla elevada (face `--ts-action-button`, luz em cima `--ts-glass-over-edge`, sombra curta, 2 pt entre teclas), a escolhida com face de acento; cada ponto = disco elevado de 22 pt (a mesma luz e sombra), o escolhido em acento com aro; o momento com 2.ª linha mantém a luz CTA dourada (MD-147); sublinhado com brilho e pílulas de contorno = opções · Editor 1.2.4 Sub-row › Period keys (Raised (default) · Glow underline · Outline) · código pele do `SubRowView` + `PeriodBarRule` (`TsVolume` raised) · dados `design.json › theme.cells[period.look]` · rec. · MD12 (comentário 2)
- [x] MD-186 · Playful: Grid ‖ Timeline = o Segmented da tab App na forma compacta: uma linha, dois ícones (grelha · linhas), 44 × 40 pt, o escolhido com face de acento; nunca empilhado; sem traço à mão (no Playful as linhas desenhadas só nas peças principais) · Editor 1.2.4 Segmented › Compact (Playful: icons (default)) · rec. · MD12 (comentário 3; fecha a nota «Segmented empilhado» da R8)
- [x] MD-187 · Os 4 estados: confirmado outra vez, sem estudo novo: só `TsIconButton` kind × state da tab App (MD-155/169); a R9 usa-os também no Field-botão, nas teclas dos períodos e nas abas da doca · rec. · MD12 (comentário 4)
- [x] MD-205 · Link «↑ on the wall» = pílula no texto (30 pt, 44 ao toque): miniatura 38 × 26 pt da própria imagem + ↑ + «on the wall»; só miniatura com ↑ e miniatura na margem = opções · Editor 1.2.4 Components › Text link › Picture link (Thumbnail + words (default) · Thumbnail only · Margin) · código `TsPictureLink` (Services/Runtime/Ui/Components/Text, novo elemento da tab App) · dados `design.json › theme.cells[picture_link.look]` · rec. · MD13 (comentário 1; afina MD-195)
- [x] MD-241 · Pílula de contagem = elemento novo da tab App (1.2.4 «Countdown pill»): anel que esvazia + «Closes in N» + [Keep open] (tonal); some ao fim, com Keep open ou com qualquer toque no painel; Reduzir movimento = só o número · código `Services/Runtime/Ui/Components/Messages/TsCountdownPill` · rec. · MD14 (comentário e)
- [x] MD-264 · Cabeça fina da doca (comentário 2): zona da pega 12 pt (pega 36 × 4 pt a 4 pt do topo) + UMA linha de 40 pt (44 ao toque) + 8 pt = o conteúdo começa a 60 pt do topo da doca (R12: Media 103 pt, Animate 168 pt); sem placa nem caixa à volta da linha (os controlos assentam no vidro da doca); lados 16 pt; sem etiqueta «Media · 12» / «Animate · 5» (a barra do cartão já diz a aba; a contagem vai no Field-botão); sem linha (sem filtros nem comandos) = só a pega, conteúdo a 16 pt; o mesmo em Media, Animate, About, Stories, Games, no ecrã e no mundo · Editor 1.2.8 Page templates › Sheet page › Head (Thin (default) · Roomy) · 1.2.4 Components › Segmented e Field button › Size (Compact 40 pt, novo; o ✓ do selecionado escondido = a opção «Selected: thumb» que existe) · código `TsSheet` (existe, Components/Surfaces) ganha a cabeça fina (pega + uma linha) + `TsSegmented` (existe) tamanho Compact + `DockHeadRule` (puro: estado da página → FilterRow · PageControls · None) · dados `design.json › theme.cells[sheet.head]` · rec. · MD16 (comentário 2; muda MD-248/255 linha de filtros dentro de placa)
- [x] MD-277 · Ícones Ecrã ‖ Parede: um só par em toda a app, sempre os mesmos; se «On the wall» usa seta, a seta fica a 45° para não parecer um «A» · Dev 12 dez · dono tab App (ícones)
- [x] MD-305 · Vitória Playful = 34 confetes; o selo Premium desenha-se com um traço animado (afina MD-144) · rec. · U-MD packets (colheita R6·6, m9_w_pl/yl) · U-MD2
- [x] MD-306 · Desvanecer das pontas de uma fita: 26-30 pt, só do lado que tem mais (`FadeEdgeRule` + `FadePainter`; afina MD-65) · rec. · U-MD packets (colheita R3, m6_thumbs_zoom) · U-MD2
- [x] MD-307 · Linhas do `GestureMap` (afina MD-60, MD-100): duplo toque = 1× ↔ 2× na foto e vista inicial no 3D/360; deslizar para cima abre o painel; voltar do sistema = um nível; pinça = colunas na grelha, zoom na média, tamanho do 3D no mundo (MD-280) · rec. · U-MD packets (colheita R3/R4·3, m6_gest, m7_g_edge) · U-MD2
- [x] MD-308 · Ícone novo da tab App «Compose» (lápis +), ao lado do par Ecrã ‖ Parede (MD-277) · rec. · U-MD packets (colheita R4) · U-MD2
- [x] MD-312 · Vidro da aba de botões e do disco ⌃: papel novo `--ts-glass-tab` (valor do vidro «over»); `--ts-glass-over` fica vidro cru (o `GlassRoleGuardTests` não abre); `--ts-glass-media` e `--ts-glass-stage` entram nos papéis (afina MD-167, MD-251) · rec. · U-MD packets (Q3, OK do Arquiteto) · U-MD2
- [x] MD-315 · Vitória nos dados = papel de efeito `celebrate` no ThemeAsset (por estilo: Gold seal · Confetti pop · Off) + escolha no `design.json`; não existe `app/effects.json` no Unity (muda a parte «dados» do MD-144) · rec. · U-MD packets (Q7, OK do Arquiteto) · U-MD2
- [x] MD-316 · Tabela «Gestures» (só leitura, gerada do `GestureMap`) vive em 1.2.12 Media kit › Gestures; 1.2.11 In the world › Gestures = ligação (MD-100) · rec. · U-MD packets (Q6, OK do Arquiteto; R7) · U-MD2

### ID checklist
- **Applied here:**
  - MD-02, 20, 312 (glass roles).
  - MD-04: kept as is. The ≥ 5:1 plate rule exists in `Card/Runtime/Elements/PictureLuminance.cs`; the plate fill becomes `--ts-glass-panel` (MD-20).
  - MD-100, 307, 316 (`GestureMap` + 1.2.12 › Gestures).
  - MD-137, 308 (icons).
  - MD-144, 305, 315 (Celebration).
  - MD-124: cue ids «Snapped» + «Snap hint» only; firing them on a snap is U-MD10. Data home = `design.json › cues` (built `UiCueSettings`), not `app/sound.json` (MD-124 «dados»: [!] superseded by the built home).
  - MD-148/166 (well Raised default).
  - MD-167 (inner line; the ⌃ disc on `--ts-glass-tab`, MD-312).
  - MD-168/184 (Field button; `GalleryFilterRule.Summary` is U-MD4).
  - MD-185 (period keys skin; `PeriodBarRule` is U-MD4).
  - MD-186 + MD-264 «Segmented e Field button › Size (Compact 40 pt)».
  - MD-154 (row expanded).
  - MD-205 (element only; its tap → U-MD11, MD-206).
  - MD-241 (pill).
  - MD-170, 306 (fade rule).
  - MD-277 (one Screen ‖ Wall icon pair).
- **Kept as is:** MD-155, 169, 187. `TsIconButton` kind × state via `ButtonStateRule.State {Normal, Cta, Selected, CtaSelected}` exists (`Services/Runtime/Ui/Components/Buttons/`): no new state.
- **N/A here:** MD-264 apart from the Compact size (the thin head is U-MD3); MD-170's audit outside Media (DC / App tab notes, master plan «Fora»).

## Depends on (built)
- Glass:
  - `GlassRule` (`Services/Runtime/Ui/Theme/Rules/GlassRule.cs`).
  - `GlassRows` (`Services/Editor/Design/GlassRows.cs`, 1.2.1 rows Glass opacity · Panel · Sheet · Stacked).
  - `GlassRoleGuardTests` (Roles bar/panel/sheet/stack/read; RawGlass `--ts-app-glass`, `--ts-glass-over`).
- Components (`Services/Runtime/Ui/Components/…`):
  - `TsField` (Fields/; kinds text/search, forms, contexts, materials, states focus/error/disabled/loading, lifts raised).
  - `TsSegmented` (Controls/; selections thumb/fill/auto).
  - `SubRowView` (Nav/; lines both/long, layout row/scroll; `AppComponentPicks.subRow`).
  - `TsListRow` (Lists/, 83 lines, no states).
  - `TsIconButton` + `ButtonStateRule` (Buttons/).
  - `TsVolume` + `VolumeRule` (Surfaces/, inset layers).
  - `UiIcons` / `TsIcon` (Icons/; no compose, no wall/screen arrow; `phone`, `tablet`, `grid`, `lines` exist).
  - `TsNotice`, `TsProgress`, `TsDots` (Messages/); `TsRing` (Components/).
- Look kit: `FadePainter` (`Services/LookKit/Fade.cs`).
- Effects:
  - `UiEffects` (`Play`, `Enter`, `Exit`, `Press`, `Attention`, `Feedback`, `OpenFromOrigin`).
  - `EffectRoles` (`Services/Runtime/Rules/Effects/`: enter_*, exit, press, attention, page, carousel_turn, parallax, tap/open/success sounds, press/success haptics).
  - `TsComet` (`Ui/Effects/Comet/`, the effect-folder precedent).
- Cues: `UiCueRule` (Ids tap/open/found/collect/wrong/page; haptic kinds incl. selection, light, success), `UiCueService`, `UiCueSettings` (`design.json › cues`).
- Show: `TsDemoHand` / `DemoHandRule` (DC, used by the pill's help flow later).

## See first
Look source: «LY-MD prints when validated; until then the doc final + the round prints named». Rounds:
- **Doc final:**
  - c · «(a) Usado por 2+ clientes → um só componente» and «Estilos locais nas maquetas (não copiar)»
  - d · «Linhas da Média»
  - best print 4 `m12_f_open` (types with All, When raised, 1755 with 2nd line)
  - `m14_help_2` (countdown pill)
- **R1 §5 «Vidro de Média · Opções também analisadas»:** `v_glass_82` (Panel glass 82 % plates, MD-20); `04_photo` (media glass 40 %, words on plates).
- **R3:**
  - `m6_thumbs_zoom` (strip ends fade, MD-65/306)
  - `m6_gest` (pinch = zoom · swipe = next · double tap = fit, MD-60/307)
  - `m6_gh_1700` / `m6_gh_zoom` (CTA + Selected on a period)
- **R4** («R4 · 3 · Gestos», «R4 · 6 · Períodos»):
  - `m7_g_edge` (with zoom 1 finger moves; at the edge goes on to the next)
  - `m7_p_rec`, `m7_p_inner`, `m7_p_range`
- **R5** («R5 · 3 · Períodos · três estilos»; «R5 · 5 · O Guia como interface do encaixe»):
  - `m8_p_v1`, `m8_p_v1era`, `m8_p_v2`, `m8_p_v3`
  - `m8_l_snap_pl` / `m8_l_snap_yl` (snap cue look, superseded by MD-144 in the visual only)
- **R6:**
  - `m9_icon_pl` / `m9_icon_yl` (Animate icon, 6 frames)
  - `m9_w_pl` / `m9_w_yl` / `m9_w_rm` (Gold seal · Confetti pop · Reduce Motion)
  - `m9_g_rec` / `m9_g_scroll` / `m9_g_over` (filter bar as the Sub-row variant)
- **R7:**
  - `m10_f_rec` / `m10_f_open` / `m10_f_closed` / `m10_f_sel` (sunk When, 2nd line, «All» opens the panel)
  - `m10_s_pl` / `m10_s_yl` (the 4 states)
  - `m10_i_band` (the white band, MD-170)
  - `m10_a_exp` (row expanded)
- **R8** (the reference for tokens, MD-169):
  - `m11_f_rec` / `m11_f_rec_yl` / `m11_f_rec_pd` (When raised)
  - `m11_f_open` (1755 open, ⌃ disc)
  - `m11_f_closed` / `m11_f_closed_anim` / `m11_f_sel` (the Field button)
  - `m11_s_pl` / `m11_s_yl` (4 states with tokens)
  - «R8 · 4 · A banda branca» (the audit list)
- **R9:**
  - `m12_f_board` (Field button in 4 states · periods a/b/c · compact toggle)
  - `m12_f_pressed`, `m12_f_sel`, `m12_f_closed` / `m12_f_closed_yl`
  - `m12_f_rec` / `m12_f_rec_yl` (Playful compact Grid ‖ Timeline)
- **R10:** `m13_lk_rec` / `m13_lk_tap` / `m13_lk_board` (picture link A · B thumbnail only · C margin).
- **R11:** `m14_help_1..4` (hand → panel → balloon + voice → pill).
- **R13:** `m16_head` (Compact 40 pt controls in the thin head).

## Unity today
- **Exists, change:**
  - `GlassRule` + Theme.default.asset (ThemeAsset) + `GlassRows`: three Unity-ahead role tokens, per style × mode as the four existing glass rows.
    - `--ts-glass-media` (MD-02): Premium light .40 · dark .48 · Bright light .70; Playful = no glass role, the solid hand frame with the camera around it (the style's own).
    - `--ts-glass-stage` (MD-252): .30, both modes.
    - `--ts-glass-tab` (MD-312): the over-glass value (`--ts-glass-over`), for the button tab and the ⌃ disc.
    - Add the three to `GlassRoleGuardTests.Roles`; `RawGlass` stays whole.
    - Add them to `ThemeTableImport.UnityAdds` + `design_review/unity_ahead_tokens.md` (MD IDs).
  - `TsField`: kind `button`.
    - The whole Field (text + icon) is one target; the text is «number + what» («All · 12 · all time · story order», «3 Animations · 1755»).
    - The text fades by an alpha mask under the filter icon (no ellipsis, no loose fade piece: `FadeEdgeRule`).
    - The state lives on the container through `ButtonStateRule`:
      - pressed = the Field shrinks to 97 % and sinks (`--ts-surface-2` + inner shadow);
      - chosen (≠ All) = the chosen ring (`--ts-chosen-border`, accent) + accent text and icon;
      - open = chosen + halo (`TsHalo`) + ⌃ icon + notch.
    - The icon loses its own disc and ring (MD-184).
    - `Size` `regular` | `compact` (40 pt, MD-264).
  - `TsSegmented`: `Size` `compact`.
    - One row, icon segments, 44 × 40 pt drawn (40 pt in the thin head), the chosen with the accent face; never stacked.
    - Playful: no hand stroke on it (MD-186).
    - The existing «Selected: thumb» keeps the ✓ hidden.
  - `SubRowView`:
    - (a) **Well look** `raised` (default) · `sunk` · `glow`. Raised = face `--ts-sheet-open`, `--ts-radius-l`, top line `--ts-accent`, `--ts-shadow-raised` + `--ts-glass-over-edge` light edge, through `TsVolume` raised (inset layers exist in `VolumeRule`). The open panel stays on the bar's glass (no second white plate, MD-166).
    - (b) **Inner line**: the same raised line, 4 round corners; the ⌃ in a `--ts-glass-tab` disc (36 pt, 44 hit), centred on the accent top line at the right corner (MD-167).
    - (c) **Period keys** `raised` (default) · `glow_underline` · `outline` (MD-185):
      - each era is a raised key (face `--ts-action-button`, top light `--ts-glass-over-edge`, short shadow), 2 pt between keys;
      - the chosen key has the accent face;
      - each point is a raised disc of 22 pt, the chosen in accent with a ring;
      - a moment with a 2nd line keeps the CTA gold light.
    - Picks in `AppComponentPicks`: `wellLook = "raised"`, `periodLook = "raised"`.
    - Its mist (MD-170 audit: «cai em `--ts-surface` opaco») is redrawn by `FadeEdgeRule` / `FadePainter` at the real ground.
  - `TsListRow`: state `expanded` (MD-154).
    - Collapsed: preview · title · duration · ▶ (the Animate icon in place of ▶ in animation lists); a chevron ⌄/⌃ only when the item has its own about.
    - Tapping the chevron or the row opens it; the playing row is marked (face + `TsProgress` bar).
  - `UiIcons`:
    - `compose` (pencil +, MD-308);
    - `to-wall` / `to-screen`: one pair app-wide; the arrow at 45° so it never reads as an «A» (MD-277);
    - `animate` (the still frame of the animated icon).
    - Lab icon parity: Unity-ahead.
  - `UiCueRule`: ids `snapped` («Snapped», «a piece snaps into its place on the wall»: haptic success, a soft chime) and `snap_hint` («Snap hint», «the guide's hint while placing a piece»: haptic selection, no sound). Plus `UiCue.Defaults()`. Sound off = haptic only (MD-124).
  - `EffectRoles`: `celebrate`. ThemeAsset role picks: Glass = `gold_seal`, Balloons = `confetti_pop`; `off` is an option (MD-315).
- **New** (nada encontrado: `class TsAnimatedIcon|TsPictureLink|TsCountdownPill|CelebrateEffect|ConfettiRule|GestureMap|FadeEdgeRule` under `Framework/**`; no folder `Components/Text`, no `Ui/Gestures`):
  - `Services/Runtime/Ui/Components/Icons/TsAnimatedIcon.cs` (`[UxmlElement]`):
    - 6 frames (vector frames in `UiIcons` or a sprite strip), 0.9 s, 2 loops, then it stops on frame 3. Reduce Motion = the still frame.
    - Used by the Animate button, the Animations filter, thumbs and lists (MD-137).
  - `Services/Runtime/Ui/Components/Type/TsPictureLink.cs` (MD-205):
    - an inline pill, 30 pt high (44 hit): a 38 × 26 pt thumbnail of the image itself + ↑ + «on the wall» (words from 8.2);
    - looks `thumb_words` (default) · `thumb` · `margin` (`AppComponentPicks.pictureLink`);
    - event `Tapped` (the behaviour is U-MD11).
  - `Services/Runtime/Ui/Components/Messages/TsCountdownPill.cs` (MD-241):
    - a ring that empties (`TsRing`) + «Closes in N» + [Keep open] (tonal `TsButton`);
    - it goes at the end, on Keep open, or on any tap in its panel (an event for the host);
    - Reduce Motion = the number only.
  - `Services/Runtime/Ui/Effects/Celebrate/CelebrateEffect.cs` + `ConfettiRule.cs` (pure: velocity, gravity, rotation, life):
    - Premium «Gold seal»: the seal draws round the piece (animated stroke, `Painter2D`), a shine crosses it, 10 slow gold sparks, «In place», 1.0 s.
    - Playful «Confetti pop»: 34 pieces in the roles' colours with gravity + «Yes!» stamp, 1.2 s, `--ts-duration-celebrate`.
    - Reduce Motion = a still shine + «In place».
    - Haptic success + the `snapped` cue.
    - Pooled UITK pieces (a ParticleSystem only for a world piece, later in U-MD10).
    - Called as `UiEffects.Play(el, EffectRoles.Celebrate)`.
  - `Services/Runtime/Ui/Gestures/GestureMap.cs` (pure, MD-100/307), a table (surface, gesture) → action:
    - Surfaces: picture · then_now · video · audio · model · panorama · animation · grid · dock · world_piece.
    - Photos-like rows:
      - zoomed = 1 or 2 fingers move; at the edge it resists, then goes on to the next;
      - double tap = 1× ↔ 2× (picture), initial view (3D/360);
      - swipe up = open the panel;
      - system back = one level.
    - Own drags: then_now's handle, 3D turns, 360 looks; changing item on them goes through the item bar (MD-111/132/247).
    - Pinch on the grid = columns, on the media = zoom, on a 3D in the world = size (MD-280).
    - Read by Media pages (U-MD4+) and the WC; `PinchRule` stays the pinch maths.
  - `Services/LookKit/FadeEdgeRule.cs` (pure, MD-65/170/306), per scroller:
    - which edges have more content;
    - fade width 26-30 pt (strip) or the component's own;
    - ink = the real ground colour at the same alpha (never denser);
    - over glass or camera = content alpha (mask), never a painted band.
    - `FadePainter` draws it on the viewport.

## Data
- **F:** frame counts, timings and sizes above; the gesture table.
- **A** (`app/design.json`):
  - `components {wellLook, periodLook, pictureLink}` (`AppComponentPicks`).
  - `cues[]` (+ snapped, snap_hint).
  - Theme roles `celebrate` per style (ThemeAsset, the effect library).
- **Glass:** ThemeAsset own values per style × mode (`GlassRows`).
- **P / V:** none.

## Editor
- **1.2.1 Tokens › Glass:** rows «Media glass», «Stage glass», «Tab glass» after Stacked sheet glass. They are bound like Panel glass (`GlassRows`, style × mode cells). Help: «The see-through behind media on the camera (40 %), the 3D stage (30 %), the button tab under a piece (over glass).»
- **1.2.3 Elements › UI icons:** Animate (animated, read only, ▶ plays it), Compose, Screen ‖ Wall (one pair).
- **1.2.4 Components:**
  - «Text field and search box» › Filter field (button mode, read only description + ▶).
  - «Segmented» › Size (Regular · Compact).
  - «Sub-row» › Well look (Raised default · Sunk · Glow, `field: app.design:components.wellLook`) and Period keys (Raised default · Glow underline · Outline, `components.periodLook`).
  - «List row» › Expanded (read only + ▶).
  - «Picture link» (new; Thumbnail + words default · Thumbnail only · Margin, `components.pictureLink`).
  - «Countdown pill» (new, read only + ▶).
- **1.2.5 Effects › Celebration:** a cell per style (Gold seal · Confetti pop · Off), read from the effect library; ▶ plays it on the gallery piece.
- **Cues** (where the cue rows live today, `design.json › cues`): rows Snapped, Snap hint.
- **1.2.12 Media kit › Gestures:** read-only table generated from `GestureMap`. 1.2.11 In the world › Gestures = a link to it.
- **Index change:** the rows above (ids `app.design-system.looks.media-glass` / `.stage-glass` / `.tab-glass`; `app.design-system.ui-components.filter-field`, `.segmented-size`, `.sub-row-well-look`, `.sub-row-period-keys`, `.list-row-expanded`, `.picture-link`, `.countdown-pill`; `app.design-system.motion.celebration`; `app.design-system.media-kit.gestures`). Counts and EDITOR_INDEX.md regenerated.

## Steps
1. **Engine A:** `FadeEdgeRule`, `ConfettiRule`, `GestureMap` + tests.
2. **Engine B:** glass roles (theme asset, `GlassRows`, guard roles); cue ids; the effect role; `AppComponentPicks` fields; Editor rows.
3. **Skin A** (component gallery, Phase A): TsField button, TsSegmented compact, SubRowView looks, TsListRow expanded.
4. **Skin B:** TsAnimatedIcon + icons, TsPictureLink, TsCountdownPill, CelebrateEffect.
5. **Visual walk**, then tests.

## Visual walk
1. Field button in 4 states (normal · pressed 97 % sunk · chosen ring · open with halo, ⌃ and notch). Does the text fade under the icon by alpha, never a band? [yes/no ×4]
2. Segmented Compact: 44 × 40 pt, one row, accent face on the chosen; in Playful no hand stroke. [measured size]
3. Sub-row raised well: the lightest and highest surface on the bar glass (no second white plate). The inner line has 4 round corners, with the ⌃ disc centred on the top line. [yes/no]
4. Period keys: 2 pt gaps, 22 pt dots, the chosen in accent, the moment with the 2nd line in CTA gold. [measured]
5. List row expanded: preview · title · duration · ▶; chevron only with its own about; the playing row marked. [yes/no]
6. Animate icon: 0.9 s, 2 loops, stops on frame 3; Reduce Motion still. [frames counted]
7. Picture link: 30 pt pill, 44 hit, 38 × 26 thumbnail, in the three looks. [measured]
8. Countdown pill: the ring empties over N s; Keep open is tonal; a tap in the panel removes it. [yes/no]
9. Celebration: Premium seal 1.0 s with 10 sparks; Playful 34 confetti 1.2 s; Reduce Motion still shine. [frame strips]
10. Glass: media 40/48/70 %, stage 30 %, tab = over. Do words on plates reach ≥ 4.5:1 on a bright and a dark camera picture (`PictureLuminance`)? [ratios]
11. Fade: the strip's ends fade only on the side that has more; on glass by alpha. [yes/no]
12. Editor rows (dark skin, default + 620 pt): each row changes the gallery at once. [yes/no per row]

## Tests (feature tier)
- **EditMode, new:**
  - `FadeEdgeRuleTests` (edges with more; width; ink = ground alpha; glass → mask).
  - `ConfettiRuleTests` (34 pieces Playful; gravity; life ≤ 1.2 s; RM = none).
  - `GestureMapTests` (each MD-100/307 row; pinch per surface; no surface without back).
  - `FieldButtonStateTests` (state → classes through `ButtonStateRule`; compact size).
  - `SubRowLooksTests` (picks → modifiers; default raised).
- **EditMode, changed:**
  - `GlassRuleTests`, `GlassRowsTests` (three rows after Stacked), `GlassRoleGuardTests` (new roles in `Roles`; `--ts-glass-over` still raw).
  - `UiCueTests` (ids + defaults incl. snapped).
  - `EffectRoleRuleTests` / `EffectRoleThemeTests` (`celebrate` per style).
  - `ThemeTokenGuardTests`, `ThemeParityTests` (Unity-ahead adds).
- **PlayMode, new** (component gallery, real clicks):
  - `MediaControlsGalleryTests`: Field button press/chosen/open by a real tap; Segmented compact size; Sub-row well and keys measured; list row expands on chevron tap; countdown pill closes on a tap.
  - `CelebrateEffectTests`: a strip at 0 / 0.5 / 1 s, Premium and Playful; Reduce Motion.
- **PlayMode, changed:** `ComponentKitViewTests` (new entries), `TsFieldNavBarTests` (the Field's old kinds unchanged).
- **Guards:** `UiKitGuardTests`, `LiteralGuardSpecTests`, `RulePurityTests`, `EditorRowBindingTests`, `AssemblyLevelTests`.
- **Planted break, seen red once:** the fade painted as an opaque band → `FadeEdgeRuleTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.FadeEdgeRuleTests","TileStories.Editor.Tests.ConfettiRuleTests","TileStories.Editor.Tests.GestureMapTests","TileStories.Editor.Tests.FieldButtonStateTests","TileStories.Editor.Tests.SubRowLooksTests","TileStories.Editor.Tests.GlassRuleTests","TileStories.Editor.Tests.GlassRowsTests","TileStories.Editor.Tests.GlassRoleGuardTests","TileStories.Editor.Tests.UiCueTests","TileStories.Editor.Tests.EffectRoleRuleTests","TileStories.Editor.Tests.EffectRoleThemeTests","TileStories.Editor.Tests.ThemeTokenGuardTests","TileStories.Editor.Tests.ThemeParityTests","TileStories.Editor.Tests.UiKitGuardTests","TileStories.Editor.Tests.LiteralGuardSpecTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.AssemblyLevelTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.MediaControlsGalleryTests","TileStories.Tests.CelebrateEffectTests","TileStories.Tests.ComponentKitViewTests","TileStories.Tests.TsFieldNavBarTests"]`

## Risks / traps
- `--ts-glass-over` stays raw: the tab and the ⌃ disc use `--ts-glass-tab` (MD-312). The guard must not be loosened.
- One fade owner: the SubRowView mist and the Field's text fade use `FadeEdgeRule` / `FadePainter`; no new USS gradient band. The other users in the MD-170 audit (`.ts-composed__fade`, `TsChipRow`, `TsTopBar`, `OpenSectionView`) are listed for the DC / App tab lane and not touched here.
- The 4 states are `ButtonStateRule`'s: no local face colours (MD-169).
- Words («In place», «Yes!», «Closes in N», «Keep open», «on the wall») go to the words files (Services or the domain's), never literals (`LiteralGuardSpecTests`).
- New tokens are Unity-ahead: no Lab work to make parity pass.

## Out of scope
- Using these elements in pages (U-MD3/U-MD4).
- `GalleryFilterRule.Summary` / `PeriodBarRule` (U-MD4).
- The picture link's behaviour (U-MD11).
- Firing Snapped / Snap hint (U-MD10).
- The guide's snap voice lines (Guide, MD-123).
- The MD-170 audit outside Media.

## Report
round-close + ID checklist + visual-walk table + gallery prints `TestEvidence/U-MD2/` + XML + the token table as built (role, style × mode values).

## LY-MD notes
- The skin waits for the LY-MD validated prints (Premium/Playful × light/dark × phone/tablet); until then the R8/R9 prints named above (MD-169: R8 is the token reference).

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- New lines here: MD-334 (on-screen icon with an arrow, the pair of MD-277/285), MD-341 (animated icons On the wall + Compose, still with Reduce Motion: `TsAnimatedIcon` gains the two), MD-345 (360 «Turn with the phone» icon, label when room), MD-335 (only App tab states/tokens) and MD-336 (Playful light secondary controls: chevrons, sub-row, open/close transparent; opaque only on main pieces) for every skin.
- Skin look source: LY-MD 2a (accepted overall) + LY-MD 2b (3 looks + these notes) when validated.

## Update 12 Dec (2) · Média lead
- Split (MD-381): **U-MD2a** engine = `U-MD2a_go.md` (FadeEdgeRule, GestureMap + 1.2.12 Gestures + 1.2.11 link, AnimatedIconRule, ConfettiRule, cues snapped/snap_hint, glass roles media/stage/tab + 1.2.1 rows); **U-MD2b** skin = the rest of this packet, after LY-MD 2b prints.
- Moved homes: `GestureMap` → `Services/Runtime/Rules/Gestures/`; `ConfettiRule` → `Services/Runtime/Rules/Effects/` (pure rules under Rules/). The `celebrate` role comes with `CelebrateEffect` in U-MD2b.
- MD-382..386 fix the fade, the gesture table, the cue fallback, the glass values, the icon and confetti maths.

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-10, md-16, md-22, md-28 + the component table `_media.md` §2.1. Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).

## Update 14 Dec · MD-L3 (binding over this packet)
- Go-plan: `U-MD2b_go.md`. Skin gate = MD-565 (MD-598). Pieces built since by U-MD6b/7b/2a are not redone (MD-608). Selected «Checked» form (MD-607, [!] for the developer). Runs after U-MD8b-2, before U-MD3b (MD-606).
