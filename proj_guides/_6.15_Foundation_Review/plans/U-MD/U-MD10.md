# U-MD10 · World page: the flight, the 4 verbs, placing hints and the 10 % snap, the tab in the world, the dock, cues and the win · L · engine after the WC review · skin after LY-MD
Shared rules + names: `_README.md` §1-§5. Depends on U-MD3 (`PageView` + `PagePlace.World`, `CardOnWallView` as host, `TsOrnament`, `OrnamentAnchorRule`), U-MD6 (item page, command lists), U-MD2 (cues `snapped` / `snap_hint`, `CelebrateEffect`).

## Gate · «WC review done (MD-276)»
No engine work starts before the World container review (dono WC) delivers, as WC decisions + code owners, **each item below** (MD-276: «todas as funções de que a Média precisa … e as composições de world containers (um WC por POI com WCs filhos), fáceis de usar por vários clientes»):
1. **Snap aid owner:** `SnapAidRule` (pure, Wall/Runtime/Rules/World; there is no `SnapRule`, `SnapAidRule` or `LayOnWallFitRule` today) — input: the `w:` box projected (`WorldShowFrameRule`), the screen band (`ScreenBandRule`); output: Guide → Target → Snapped at ~10 % of the zone's area visible (`app/world.json › snap.visit.area`, 1.2.11 › Snap aids). Game levels (MD-122) are Games'.
2. **Placing state** of a WC piece: gold border + gold arrow to the spot (`EdgeGuideRule`, exists), dashed gold outline of the spot, flash + corners + light haptic on snap; off screen = the edge guide (AT-24); no `w:` = Float, no hints; 1.2.11 › Placing hints Auto · Off (MD-250).
3. **Compositions:** one WC per POI = «Place in the world» (`PlaceWorldGroup` under the `POIAnchor`, MD-188) with child WCs (identity, On tap, the block pieces, placed media, the Azu's place); `PlaceGroupRule` (state → visible children: rest · On tap · inside · placing · wall animating · lost); `ZoneWorldGroup` planned (MD-189); addresses `w:<place>/<child>` in `WallShowTargets`. Cross-domain: the developer's OK (MD-188/189 ⚠).
4. **Several pieces at once:** the cap 1 Fit + 1 Over + 3 Float + 1 Pass (MD-196) as a WC budget rule; one `WallPanelView` per piece; hide under the dock/controls through `WorldLayer` bands; priority when over the cap.
5. **The 4 verbs:** `WorldMediaRule` (pure: verb Fit · Float · Pass · Over → box, depth 1-3, path, parallax) owned by the WC (1.2.11 › Media in the world); the record's `world {verb, w?, depth?, path?}` is Media's data (U-MD1).
6. **The flight:** `WorldFlyRule` (MD-329, pure: screen origin rect → wall pose over t; 300 ms switch, 400 ms item to item, 450 ms printer; trail; a correction mid-flight moves the target with the XRSpace).
7. **The world piece's API for the tab:** each frame the piece's projected quad (for `OrnamentAnchorRule` PieceBottom) and in-view state; the tab is a screen element (never world-space touch); the 3D's drag/pinch on the floating piece and the then&now handle on the piece = a piece input contract (W2's world-space touch risk).
8. **Lost wall / off the wall** owner: `WallViewRule` (pure: `ArSessionRule` state × view × faces (`WallPlaneData`) → OnWall · Aside · Off · Lost + times) and the relocalising rule Fit → Float until the next success (MD-210); PoseSmoother on the XRSpace (U-MD0 numbers). Used by U-MD11.
9. **Aligned content** (MD-180: the picture aligned to the tiles; homography = medium) and the world «number» marks (MD-183).
10. **Docs:** the WC plan receives the MD-126 list (frame = `TsShowFrame`; Visit 10 %; levels → Games; the Azu speaks; cue Snapped).

## Goal
- **The World page = the same page** (U-MD3 `PagePlace.World`): the head with Screen ‖ Wall, the same rows, the item bar; the sheet goes down to the dock; the media flies from its frame to the tiles (`WorldFlyRule`, 300 ms).
- **Arrival:** with `w:` = the WC's placing hints and the snap at ~10 % (flash, corners, light haptic, cue `snapped`, the win: Premium gold seal / Playful confetti pop, Reduce Motion = a still glow + «In place»); without `w:` = Float, no hints.
- **Per kind in the world** (MD-216/230 rows): photo Fit; video Fit (timeline on the piece's edge); audio = its picture Fit with 🎧, Words lit in the dock; then & now Fit with the handle on the piece; 3D Float on a shadow ring (drag turns, pinch = size); 360 Fit as a window (drag inside looks; Step in); animation Over/Pass.
- **The tab under the piece** (`TsOrnament` Tab, MD-251) with the two command lists; the timeline ON the piece's bottom edge; the dock = the same panel (with «Watch it come alive · N»; a row plays over the piece, MD-249).
- **Buttons → results in the world (MD-243):** Full = the full-screen viewer (✕ back to the tiles); On the wall ✓ = back to the screen page; a tab opens in the last place used (`place.last`, U-MD3); item to item = the next flies (400 ms; edge guide if off screen); ✕ = leave the place (marker Selected).
- **Gold dots** for records with a spot and «● 6 of 12 have their own spot on the wall» over the gallery's dock (MD-235 → 248 live part; `m16_med_w`).
- The Guide's voice for hints (`SnapHintVoice`, MD-123) is the Guide's: this block only raises the events.

**Done =**
- **Prints/strips:** arrival with hints (`m15_fit_1` → `m15_fit_2`), the tab under a photo / video / 3D / 360 / animation in the world, the gallery in the dock with gold dots, item to item, Full in the world, On the wall ✓ back; the win × Premium/Playful/RM. Editor test scene (WC test wall) + the tablet if a session exists.
- **Fixtures** green in the copied XML.

## Decisions (verbatim, ticked)
- [x] MD-54 · «Lay it on the wall» = 3 passos (guiar → alvo → pousado); contrato `{content, anchor, size_cm, snap_tolerance, controls}`; casa na tab App 1.2.11, ao lado do world container · rec. · MD5 · → em parte substituída por MD-121, MD-227 (chegada da World page; fica a casa 1.2.11 das ajudas)
- [x] MD-85 · «Lay it on the wall» com 2 modos: (a) Jogo: a média fica parada ao centro e o visitante aponta e ajusta; níveis de ajuda (nenhuma · borda dourada + seta · média a deformar na borda · moldura de câmara na posição e tamanho certos · ajuste automático nos últimos ~10 cm / ~2°, ou mistura); (b) Visita: todas as ajudas, encaixe imediato mal uma ponta da zona aparece. A média vai dentro do world container; as ajudas são do world container, configuráveis e reusáveis noutros cenários · pedido dele · MD2 r3 · → em parte substituída por MD-121, MD-227, MD-250 (Visita = chegada; Jogo → Jogos)
- [x] MD-104 · Lay it on the wall: registo Off · Visita · Jogo; Visita encaixa ao primeiro canto; Jogo = média fixa ao centro, pistas borda → inclinar → moldura, «Show me», encaixe a 10 cm / 2°; as ajudas vivem no world container (1.2.11 › Snap aids, `SnapAidRule`, substitui `LayOnWallFitRule`) · rec. · MD7 · → em parte substituída por MD-121, MD-227, MD-270 (10 % da área; o jogo nos Jogos; sai o campo) · [!] com MD-227/230/250: ganha a mais recente → MD-270
- [x] MD-121 · Lay it on the wall a partir da Média = Visita com todas as ajudas; encaixa quando ~10 % da área da zona está à vista (sai «1.º canto»); a moldura de câmara = TsShowFrame (DC-200, alvo w:), sai o SnapFrameView do MD7; a moldura fica como ajuda do nível Fácil · Editor 1.2.11 › Snap aids › Visit: snaps at 10 % · código `SnapAidRule` + área visível · dados `app/world.json › snap.visit.area` · rec. · MD8 (muda MD-104; comentário dele)
- [x] MD-124 · Encaixe sem olhar: um toque leve (háptico Success) + som suave; pista = Selection tick; falhar sem som; cue novo «Snapped» (+ «Snap hint») em 1.4; Premium = brilho dourado + carrilhão + frase calma; Playful = estrelas das cores dos papéis + «pop» + frase alegre; som desligado = só háptico; Reduzir movimento = sem estrelas · Editor 1.4 › The cues · código `CueRegistry` (já existe) · dados `app/sound.json › cues[]` · rec. · MD8 (comentário dele) · → em parte substituída por MD-144 (o visual da vitória)
- [x] MD-161 · Sair: ✕ ou ‹ = a imagem levanta-se dos azulejos e volta à moldura da página do item (300 ms; Reduzir movimento = corte); Compose = o último nível (MD-114), ✕ volta à página na parede · rec. · MD10 (comentário 8) · → em parte substituída por MD-221, MD-243 (✕ sai do lugar; On the wall ✓ volta ao ecrã)
- [x] MD-171 · Um só modo na parede: «On the wall» (CTA) leva o bloco à vista do cartão para a parede; sai o tablet no mundo como modo (Ecrã|Parede); voltar = ícone «no ecrã» ou puxar a doca · rec. · MD11 (comentário 6) · ⚠ entre domínios (DC/WP: CA-01/02, WP-01..16, WP-27/29, WP-112): precisa do OK dele · → em parte substituída por MD-226, MD-229 (interruptor Screen ‖ Wall na cabeça; On the wall na linha comum) · [!] com MD-226: ganha MD-226 (interruptor na cabeça)
- [x] MD-173 · Forma de cada bloco na parede: herói = imagem pousada no sítio + See through; About/revista = cantos dourados + ① ② nos sítios que o texto nomeia (a leitura acesa acende o número); Stories = as cenas pousadas por ordem com tracejado dourado (a atual cheia, as outras fantasma); Media = Lay it on the wall (MD-157..163); Guia = o Azu de pé ao lado da coisa + cantos; Jogos = o alvo a encontrar/encaixar; Factos/tempo = a parede muda de ano; Visit/mapa = só ecrã · Editor 4.3 Blocks › cada tipo › On the wall (Stage (default) · Pins only · Screen only) · dados `places/<id>.json › card.blocks[i].on_wall?` · rec. · MD11
- [x] MD-179 · Migração (com o OK dele): botão Ecrã|Parede do cabeçalho → um só «On the wall» (CTA; «no ecrã» na parede); `Card/Runtime/OnWall/World/CardOnWallView` passa a «World card» do Editor, desligado; Mini WP-27/29: «pôr na parede» abre a doca; On tap «On the wall» = o mesmo modo; Editor 4.6 e 4.9 mudam · rec. · MD11 · → DC/WP · → em parte substituída por MD-226, MD-227 (o interruptor Screen ‖ Wall fica na cabeça; «World card» Off fica) · [!] com MD-226/227: ganha MD-226/227
- [x] MD-196 · Cada domínio dá a forma das suas médias no mundo com 4 verbos da tab App: Encaixar (no `w:`, alinhada) · Flutuar (perto do lugar, profundidade 1-3) · Passar (atravessa a parede num caminho, ex. a procissão) · Sobrepor (animação por cima da imagem encaixada); várias ao mesmo tempo (no máx. 1 encaixada + 1 sobreposta + 3 a flutuar + 1 a passar) · Editor 5.2 Media looks › In the world (Fit · Float · Pass · Over) por registo · código `WorldMediaRule` (puro: verbo → caixa, profundidade, caminho) · dados `media/<home>.json › world {verb, w?, depth?, path?}` · rec. · MD12 (comentários 10, 15)
- [x] MD-216 · Tipos no mundo: foto/gravura Encaixar; vídeo Encaixar (barra e legendas na doca); áudio = a sua imagem encaixada com selo 🎧, palavras acesas na doca; então e agora Encaixar com a linha a arrastar (pega de 40 pt do ecrã); 3D Flutuar sobre anel de sombra (arrastar gira, pinçar = tamanho); 360 Encaixar como janela (arrastar dentro olha; «Step in» = ecrã inteiro); animação Sobrepor/Passar · código `WorldMediaRule` (MD-196) · rec. · MD13 (comentário 6)
- [x] MD-221 · Caminhos (grafo m13_flow): trocar de aba = tocar/deslizar a fila (as peças da anterior voltam à doca, cruzado 300 ms); ‹ = um passo; ✕ = sair do lugar (marcador Selecionado); Screen = o mesmo sítio no ecrã; ao lado/fora/perdida = MD-207; Reduzir movimento = cortes · rec. · MD13 (comentário 6) · → em parte substituída por MD-228
- [x] MD-229 · Página do item no mundo: a mesma cabeça (sem o ícone da parede, nos dois lugares: um só botão = o «On the wall» da linha comum, muda MD-58/76 nas páginas do item), o carrossel no topo no mesmo sítio, a peça nos azulejos, as duas linhas do ecrã na borda de baixo da peça como duas cápsulas (esquerda = a linha do tipo, direita = a linha comum, a mesma ordem), o mesmo painel de descrição em baixo (espreita 210 pt), o Botão Guia a flutuar como no ecrã · muda MD-208/209 (cápsula só do tipo) e o item da MD-214 · código `WorldItemPage` = `MediaPage` com `PagePlace.World` + `TsOrnament` ×2 (`OrnamentAnchorRule` com lado) · rec. · MD14 (comentário c) · → em parte substituída por MD-247, MD-251 (barra de itens; aba de botões)
- [x] MD-243 · Tabela botão → resultado (R11·4) decidida; painéis novos só 3: a régua do See through (estado da cápsula), a página do plano do Guia (uma Sheet page com elementos que existem) e a pílula de contagem; fluxos que mudam: Full no mundo = o visualizador de ecrã inteiro (✕ volta ao mundo), On the wall ✓ no mundo = volta à página no ecrã, uma aba abre no último lugar usado · rec. · MD14
- [x] MD-249 · Item no mundo = a mesma página (comentário 3): a doca mostra o mesmo painel do ecrã, com a lista «Watch it come alive · N»; tocar numa linha = a animação toca sobre a peça nos azulejos (no ecrã sobre a moldura), a linha a tocar com ❚❚ e progresso, nos dois lugares · código um só `MediaItemPanel` para `PagePlace.Screen/World` · Editor nada novo · rec. · MD15 (comentário 3)
- [x] MD-250 · Ajudas de pousar automáticas (comentário 4): em qualquer página do item no mundo cujo registo tem sítio (`w:`), a peça chega com as ajudas do world container sem pedir: borda dourada + seta dourada até ao sítio (contorno tracejado dourado), encaixe a ~10 % (clarão + cantos + toque leve, MD-121); sítio fora do ecrã = guia de borda (AT-24); sem sítio = Flutuar, sem ajudas · Editor 1.2.11 In the world › Placing hints (Auto (default) · Off) · código `WorldItemPage` chama o estado «placing» do WC (`SnapRule`, `EdgeGuideRule`, existem) · rec. · MD15 (comentário 4)
- [x] MD-276 · Rever e melhorar o domínio World container antes do bloco do mundo (U-MD10): todas as funções de que a Média precisa (encaixe, ajudas, perder a parede, Lugar no mundo, várias peças) e as composições de world containers (um WC por POI com WCs filhos), fáceis de usar por vários clientes · Dev 12 dez · dono WC
- [x] MD-329 · Voo para a parede: o «FX FlyToWorld (E5)» do MD-195 não existe (o FX só tem efeitos de ecrã); o voo ecrã → sítio na parede (300 ms do interruptor, 400 ms item a item, 450 ms da impressora) = regra pura nova do world container `WorldFlyRule` (Wall/Runtime/Rules/World), entregue pela revisão do WC (MD-276) · rec. · U-MD packets (auditoria) · U-MD10
Cited (homes U-MD2 / U-MD3):
- [x] MD-144 · Vitória do encaixe: Premium = selo dourado que se desenha à volta da peça + um brilho que a atravessa + 10 faíscas douradas lentas (1,0 s) + «In place»; Playful = «pop» + confetes das cores dos papéis com gravidade + carimbo «Yes!» (1,2 s, `--ts-duration-celebrate`); Reduzir movimento = um brilho parado + «In place»; háptico Success + som (MD-124) · Editor 1.2.5 Effects › Celebration (por estilo; Off) · código `Services/Runtime/Ui/Effects/Celebrate/CelebrateEffect` + `ConfettiRule` (puro: velocidade, gravidade, rotação), peças UITK em pool (ou ParticleSystem no world container) · dados `app/effects.json › celebration {premium, playful}` · rec. · MD9 (comentário 11; muda o visual do MD-124)
- [x] MD-251 · Aba de botões (comentário 5): recomendado A: os botões ficam SEMPRE por baixo da borda de baixo da peça, numa aba `--ts-glass-over` com os cantos de cima retos e encostados à peça e os de baixo redondos (18), da largura da peça; grupo do tipo à esquerda, grupo comum à direita; não cabem numa linha → 2 linhas (a comum por baixo, à direita); linha do tempo EM CIMA da borda de baixo da peça (vídeo, áudio, animação); botões = os normais claros da tab App (`TsIconButton` Glass: face branca, glifo de tinta), 40 pt / 44 ao toque, Selecionado = face de acento, CTA = aro dourado; B cápsulas 2/3 abaixo da borda e C cápsulas por baixo com folga = analisadas · Editor 1.2.4 Components › Ornament › Placement (Tab under the piece (default) · Capsules 2/3 below · Capsules below) + Buttons (App buttons (default)) · código `TsOrnament` + `OrnamentPlacement.Tab`; `OrnamentAnchorRule` (encostado, largura = peça) · dados `design.json › theme.cells[ornament.placement]` · rec. · MD15 (comentário 5; muda MD-229 duas cápsulas e MD-232 discos de tinta)

### ID checklist
- **Applied here:** MD-121 (Visit with all hints; ~10 % area; the camera frame = `TsShowFrame`) + MD-250 (automatic hints with `w:`); MD-124 firing (cues `snapped`, `snap_hint`; ids are U-MD2's; data `design.json › cues`, not `app/sound.json`); MD-144/305 firing (`CelebrateEffect` at the piece; ParticleSystem only if the piece is world-space, U-MD2 note); MD-196 + MD-216 (verbs and kinds in the world, via the WC's `WorldMediaRule`); MD-229 live parts (the same head, the piece on the tiles, the same panel; the Guide button = the item bar's first) + MD-251 (the tab); MD-243 (world results); MD-249 (one panel, the list plays over the piece); MD-161/221 live parts (leaving: the piece lifts back to the frame 300 ms; ‹ = one step; ✕ = leave the place); MD-173 Media part (Media's own form on the wall = the World page item); MD-54 live part (1.2.11 is the home of the hints); MD-276 (the gate); MD-329 (the flight owner).
- **N/A: superseded parts:** MD-54/85/104 «Lay it on the wall» modes, the Game, `lay_on_wall` (→ MD-121, 227, 270); MD-171/179 one mode (→ MD-226/227: the switch stays; «World card» Off stays an option of `CardOnWallView`); MD-229 two capsules / no wall icon (→ MD-251, 278).
- **Kept elsewhere:** MD-123 voice (Guide); MD-122 levels (Games); MD-188/189 (WC, via the gate).

## Depends on (built)
- WC (built): `Wall/Runtime/Panel/World/WallPanelView.cs`, `IWallPanelContent`, `UiDocumentContent`, `WorldLayer` (bands; one pass per frame), `ChosenPlaceGuide` (edge guide for the chosen place; Show frame on `w:`), `Wall/Runtime/Rules/World/EdgeGuideRule.cs`, `WorldShowFrameRule.cs`, `Wall/Runtime/Show/WallShowTargets.cs` (`w:` resolver), `Wall/Runtime/Rules/Session/ArSessionRule.cs`, `Wall/Runtime/Tracking/ImmersalWallTracker.cs`; `Card/Runtime/Rules/ArPlacement/ArPlacementRule.cs` (the wall's frame for a standing model).
- U-MD3: `CardOnWallView` grown into the World page host; `PageView.SetPlace`; `TsOrnament` + `OrnamentAnchorRule` (PieceBottom from the projected quad); `place.last`.
- U-MD2: `UiCueRule` ids `snapped`, `snap_hint` (`design.json › cues`), `CelebrateEffect` + `ConfettiRule`, `EffectRoles` `celebrate`.
- U-MD6/7/8: the item pieces and command lists; U-MD4: gallery in the dock.
- DC (MD-275): `TsShowFrame`, `ShowTargetRegistry`, `MascotPresence` (the Azu's place is U-MD15/DC).

## See first
Look source: «LY-MD prints when validated; until then the doc final + the round prints named».
- **Doc final:** a steps 6-10 (`m16_med_w`, `m15_fit_1`, `m15_fit_2`, `m15_it_wide_w`, `m15_ani_item`); b world column (`m15_it_wide_w`, `m15_it_video_w`, `mf_it_audio_w`, `mf_it_then_w`, `mf_it_m3d_w`, `mf_it_pano_w`, `m15_it_anim_w`, `m15_cap_photo`); c rows «World container (uma peça) + ajudas de pousar», «Lugar no mundo · Zona no mundo · 4 verbos»; g «Peça no mundo vs world container vs Lugar no mundo».
- **R12** («R12 · 3 · A peça no mundo: ajudas de pousar e a aba de botões»): `m15_fit_1`, `m15_fit_2`, `m15_it_wide_w`, `m15_cap_photo`, `m15_cap_video`.
- **R11** («2 · … 7 tipos», «R11 · 4 · Todos os botões»): the `_w` prints `m14_it_*_w`; the buttons table (world column).
- **R10** («R10 · 3 · A cápsula compacta» kinds table; «R10 · 4 · Com o Immersal»; «R10 · 6 · Media»): `m13_m_item`, `m13_m_video`, `m13_m_then`, `m13_m_3d`, `m13_m_360`, `m13_flow`.
- **R9** («As imagens saem da doca», verbs table; «R9 · 3 · … uma árvore»): `m12_d_media`, `m12_d_multi`, `m12_tree`.
- **R7** («R7 · 6 · ESTUDO FUNDO · Lay it on the wall como 2.ª página»): `m10_ar_rec`, `m10_ar_f1..f5`.
- **R6** («R6 · 6 · A vitória do encaixe»): `m9_w_pl`, `m9_w_yl`, `m9_w_rm`.
- **R5** («R5 · 4 · Lay it on the wall a partir da Média», «R5 · 5 · O Guia como interface do encaixe»): `m8_l_visit10`, `m8_l_easy`, `m8_l_snap_pl`, `m8_l_snap_yl`.
- **R4/R3/R2** (record): `m7_l_visit`, `m7_l_g0..g4`, `m7_g_lay`, `m6_w_two`, `m6_w_portal`, `m6_w_transp`, `m5_lay_1_guide`, `m5_lay_2_target`, `m5_lay_3_placed`.

## Lab source to port
- None saved (the Lab has no world placement for media; mockups).

## Unity today
- **Exists, reuse:** WC pieces above; `CardOnWallView` (as U-MD3 grew it); `WallShowTargets` + `TsShowFrame` (the camera frame on `w:`); `EdgeGuideRule` (gold arrow / edge guide); `UiCueService.Play` (cues); `CelebrateEffect` (U-MD2).
- **New in Media** (nada encontrado: `class WorldItemPlacer|WorldPieceHost|SpotDotsRule|WorldCommandsRule` under `Framework/**`):
  - `Media/Runtime/Page/World/WorldPieceHost.cs`: per item, asks the WC for a piece (`WallPanelView` with the item's content: picture, video surface, audio picture, then&now, 360 window, 3D on its ring), its verb from the record (`WorldMediaRule`), the flight (`WorldFlyRule`), the placing state (`SnapAidRule`); raises `Snapped` / `HintChanged` (the Guide listens, MD-123).
  - `Media/Runtime/Rules/WorldCommandsRule.cs` (pure, MD-230 → 254): `(kind, the item page's two lists) → kind group | common group` for the world tab (one list per kind, read from `MediaItemPage`; drops 1× speed; 360 without Compose).
  - `Media/Runtime/Rules/SpotDotsRule.cs` (pure): `(set, hasW) → dots + «N of M have their own spot»`.
- **New in Wall (from the WC review; listed in the gate, owned by WC):** `SnapAidRule`, `WorldMediaRule`, `WorldFlyRule`, `PlaceWorldGroup` + `PlaceGroupRule`, `WallViewRule`; this block uses them.

## Data
- **F:** snap 10 %; switch flight 300 ms; item to item 400 ms; win 1.0 s Premium / 1.2 s Playful (`--ts-duration-celebrate`); cap 1 + 1 + 3 + 1.
- **A:** `app/world.json › snap.visit.area`, `placing_hints` (WC's file, 1.2.11); `design.json › cues[snapped, snap_hint]` (U-MD2); ThemeAsset `celebrate` role.
- **P:** the record's `world {verb, w?, depth?, path?}` (U-MD1).
- **V (session):** `place.last`, the placed items.

## Editor
- **1.2.11 In the world** (WC node, rows owned by the WC review): Snap aids › Visit: snaps at (%) · Placing hints (Auto · Off) · Media in the world (verbs, read only) · Place states (read only).
- **5.1 a record › In the world** (verb, place: U-MD1 row) now previews the verb.
- **Index change:** the WC review's rows under `app.design-system.in-the-world.*`; none in 1.2.12 (no duplicate of the WC's options).

## Steps
1. Gate check: the WC review's 10 items exist (rules + tests green on the WC side).
2. **Engine:** `WorldCommandsRule`, `SpotDotsRule` + tests; `WorldPieceHost` wiring to the WC rules.
3. **Skin A:** the switch Screen → Wall on a photo item: flight, hints, snap, cue, win; the tab under the piece; the dock panel.
4. **Skin B:** the other kinds (video timeline on the edge, audio 🎧, then&now handle, 3D ring, 360 window, animation Over).
5. **Skin C:** the gallery in the dock with gold dots; item to item; Full in the world; On the wall ✓ back; ✕ leaves the place.
6. Visual walk, then tests.

## Visual walk
1. Switch to Wall: the media flies (300 ms) to its spot; gold border + arrow; at ~10 % it snaps (flash, corners, light haptic, cue in the log); the win per style; RM = still glow. [strips ×3]
2. No `w:`: Floats near the place, no hints. [print]
3. The tab under each kind: square top corners on the piece, 18 pt bottom corners, the piece's width; one/two rows by `CommandRowsRule`; timeline on the edge. [prints ×7]
4. Dock = the same panel; a list row plays over the piece (MD-249). [print]
5. Item to item: next flies 400 ms; off screen → edge guide. [strip]
6. Full in the world → full-screen viewer; ✕ back to the tiles. On the wall ✓ → back to the screen page; the next tab opens in the last place. [yes/no ×3]
7. Gallery in the dock: gold dots on the wall + «● 6 of 12 have their own spot». [print]

## Tests (feature tier)
- **EditMode, new:** `WorldCommandsRuleTests`, `SpotDotsRuleTests` (+ the WC's own: `SnapAidRuleTests`, `WorldMediaRuleTests`, `WorldFlyRuleTests`, `PlaceGroupRuleTests`, from the review).
- **EditMode, kept green:** `WorldShowFrameRuleTests`, `WallEdgeGuideRuleTests`, `ShowFrameRuleTests`, `ShowTargetRegistryTests`, `WallPanelContentTests`, `ArPlacementTests`, `RulePurityTests`, `AssemblyLevelTests`.
- **PlayMode, new:** `WorldPageSceneTests` (a test wall: real tap on Screen ‖ Wall; the piece flies and snaps when the simulated view shows 10 %; the tab's buttons by real taps; On the wall ✓ back; item to item).
- **PlayMode, kept green:** `WallPanelSceneTests`, `ChosenPlaceGuideSceneTests`, `ShowFrameSceneTests`, `OnTapSceneTests`, `PageViewPlacesSceneTests` (U-MD3).
- **Planted break, seen red once:** snap at the first corner (old MD-104) → `WorldPageSceneTests` (or `SnapAidRuleTests`) red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.WorldCommandsRuleTests","TileStories.Editor.Tests.SpotDotsRuleTests","TileStories.Editor.Tests.SnapAidRuleTests","TileStories.Editor.Tests.WorldMediaRuleTests","TileStories.Editor.Tests.WorldFlyRuleTests","TileStories.Editor.Tests.PlaceGroupRuleTests","TileStories.Editor.Tests.WorldShowFrameRuleTests","TileStories.Editor.Tests.WallEdgeGuideRuleTests","TileStories.Editor.Tests.ShowFrameRuleTests","TileStories.Editor.Tests.ShowTargetRegistryTests","TileStories.Editor.Tests.WallPanelContentTests","TileStories.Editor.Tests.ArPlacementTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.AssemblyLevelTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.WorldPageSceneTests","TileStories.Tests.WallPanelSceneTests","TileStories.Tests.ChosenPlaceGuideSceneTests","TileStories.Tests.ShowFrameSceneTests","TileStories.Tests.OnTapSceneTests","TileStories.Tests.PageViewPlacesSceneTests"]`

## Risks / traps
- The gate is real: without the WC review the block would invent `SnapRule` & co. inside Media (a second WC). Media never owns snap, verbs, flight or lost wall.
- Only one dock (the card's sheet in the World place, MD-228); never a Media sheet.
- World-space touch on the tablet is unproven (W2): every button is in the screen tab; gestures on pieces go through the WC's input contract.
- Performance: the cap 1 + 1 + 3 + 1 at 60 fps is U-MD0's number; until measured, keep the cap as data.

## Out of scope
- Off the wall, relocalising, the printer, picture links (U-MD11). The Guide's voice lines (Guide). The game «Put it in place» (Games). The DC adaptations (Mini on the dock, Azu beside the piece: U-MD15).

## Report
round-close + ID checklist + visual-walk table + the gate's 10 items with their WC paths + prints `TestEvidence/U-MD10/` + XML.

## LY-MD notes
- Tab and dock on sunlit/shaded walls (`--ts-glass-tab`); the win per style; every head shows Screen ‖ Wall (MD-278).

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- New lines here: MD-340 world part (the «● 6 of 13 have their own spot» line in the dock's top row, MD-359), MD-332 `model.size_m` + `stands` (a 3D placed at real scale, on the ground / against the wall / floating; `world.verb` still says where it goes, MD-356), MD-354 `spot.w` of a 360 view (its window on the wall).

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-13, md-26, md-27, md-28, md-29. Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).

## Update 14 Dec · MD-L3
- Takes from U-MD3b (MD-599): `TsOrnament` + `OrnamentAnchorRule` (anchors `PieceBottom` · `DockHead`) + `CommandRowsRule` (world tab only; MD-475 rules the screen) and the World host (`CardOnWallView` → `PageView` in `PagePlace.World`). Re-read MD-229, 251, 253, 256, 267 against MD-475/482 when its go-plan is written.
