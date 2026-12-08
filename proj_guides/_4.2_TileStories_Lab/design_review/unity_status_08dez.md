# Unity vs design decidido — estado (08 dez)
Auditoria só de leitura. HEAD 98a5a50 (U-OT11) + trabalho por commitar do fluxo do cartão (U-DC1: PoiCardHost, PoiCardSheetView, CardMiniFace, GuideMiniFace, OnTapHost, TsSegmented, CardOnWallView novo).
Legenda: ✅ feito · 🟡 parcial · ❌ falta · ⚠ difere. «n.v.» = não verificado (só pelo código, sem print ou Play).
Raiz do código: `TileStories/Assets/Framework/` (abreviado `F/`).

## 1. Tab App e estilos
| ID | O quê | Unity | Prova | Correção |
|---|---|---|---|---|
| ST-04/05/06 | Premium = Vidro, Playful = Balões; 82 % / 92 %, sem desfoque | ✅ | Theme.default.asset; prints u_ot11/ar_* | — |
| ST-53/55/57 | Volume Premium claro B, escuro A | ✅ | U-OT10b/U-OT11 (7d8f9f6, 98a5a50); u_ot11/ar_premium_* | — |
| Refresh §10.3 | Densidade do vidro Premium escuro (sem desfoque o fundo vê-se) | 🟡 | u_ot11/ar_premium_dark: barra e pesquisa cinza translúcido | 🔔 decidir com prints (opacidade > 0,92 só no Unity?) |
| NB-57/59 | Volume de vidro na barra, pesquisa e painel On tap | ✅ | TsNavBar.cs:141; OnTap.uss:11; `--ts-picture-volume` no asset | — |
| Paridade | ThemeParityTests: só 3 tokens «Unity à frente» | ✅ / ⚠ Lab | ThemeParityTests.cs:136 (`--ts-navbar-cta-ink`, `--ts-glass-volume`, `--ts-glass-drop`); o Lab não tem `--ts-navbar-cta-ink` nem `--ts-picture-volume` | Lab: puxar os 3 + picture-volume (lab_src/src/components/surfaces.css, theme.js); reexportar |
| OT-110 | Lábio dourado do balão principal no tema/material Balão | 🟡 | Balloon.uss:9 ainda local (`--ts-full-balloon-main-lip: var(--ts-wall-mark)`) | passar para o material Balão + export_lab_theme.js |
| AT-43 | Brilhos por estilo × modo (tokens glow) | ✅ | GlowRule.cs, TsHalo.cs (f79f640, 206c1af) | — |
| TsVolume / TsHalo | Volume e halo CTA; halo em pera nos balões (OT-112) | ✅ | TsVolume.cs, TsHalo.cs; u_ot9/held_* | — |
| AT-09 / AT-C1 | Premir: Vidro «Dim and shrink», Balões «Lip down» | 🟡 | Buttons.uss:66 (Vidro scale 0,97 = quase invisível), :138 (Balões lábio a 0 ✓) | 🔔 AT-C1 ainda por confirmar (valor do premir no Vidro) |
| AT-06..15 | Biblioteca de efeitos, 14 papéis, modelos de página | ❌ | Kit de efeitos E3-E9 na fila (Refresh §10.5 item 6) | bloco próprio; AT-C2 (motor próprio vs DOTween) 🔔 |
| AT-21 | Foco/Movimento em 1.5 | 🟡 | drawers mortos looks.focus-ring/motion-level (Refresh §10.9) | revisão de código |
| ⚠ observado | Cartão a meio no Playful escuro com fundo cinza (não o navy do estilo) | ⚠ | u_dc1/half_playful_dark.jpg | restyle M2 do cartão (domínio Cartão) |

## 2. Barras de navegação
| ID | O quê | Unity | Prova | Correção |
|---|---|---|---|---|
| NB-01 | Uma só barra (principal + cartão) | ✅ | TsNavBar.cs (df60639) | — |
| NB-02 | Abre sem escolhido | 🟡 | principal ✅; cartão: em curso (U-DC1 por commitar, PoiCardHost FlowChanged «NB-02»); u_dc1/half_* sem escolhido | commitar U-DC1 |
| NB-18/19/20 | Só o escolhido deforma, berço, deslizador −1..1 | ✅ | NavBarShapeRule.cs:61 (Deformation, AppDepth) | captura do Editor da linha Deformation (navbar _todo) |
| NB-55 | ✦ CTA 1/3 acima da barra | ✅ | TsNavBar.cs:26, :504; u_ot9/nav_rest_* | — |
| NB-56/58 | Ícone ✦ dourado; ouro escuro no Premium claro | ✅ | TsNavBar.cs:370-372; u_ot10/cta_premium_light | — |
| AT-25 | Selecionado = forte; CTA = brilho dourado | ✅ | ButtonStates no item aceso (f79f640) | — |
| NB-03 | Destaque = disco aceso com volume | ✅ | u_ot11/ar_* | — |
| NB-C2 / NB-C3 | Qual sobe com o ✦ escolhido; disco do cartão | 🟡 | navbar _todo aberto | 🔔 fechar NB-C2/C3 (rec.: o escolhido deforma, o destaque só luz) |
| NB-10/11 | Etiquetas sem tocar; XL só ícones | n.v. | — | ver nos formatos L/XL |

## 3. Botões (estados)
| ID | O quê | Unity | Prova | Correção |
|---|---|---|---|---|
| AT-25 | Normal / CTA / Selecionado / CTA+Sel. | ✅ | ButtonStateRule.cs:28-34; ButtonStates.cs | — |
| AT-32 | Matiz por papel; Selecionado = mesmo matiz forte | ✅ | ButtonStateRule.cs:9-12, Face/StrongOf | — |
| CTA tamanho | CTA maior e levantado | ✅ | Buttons.uss:91, :137, :221, :242 | — |
| UAR1 #10a | Playful CTA+Selecionado sem o aro escuro grosso do Lab | ❌ | Buttons.uss: não há regra `--cta.--strong` com `--hand-ring` | regra `.ts-style-balloons .ts-btn--cta.ts-btn--strong > .ts-frame { --hand-ring }` (+ ibtn) |
| UAR1 #10b | Playful escuro: Guia Normal quase igual ao CTA (castanho) | ❌ | Buttons.uss:129/245 (face = `--ts-role-guide`); uar1/states_playful_dark | aclarar `--ts-role-guide` no Playful escuro (Theme.default.asset) ou o halo mais forte |
| UAR1 #11 | Premium escuro: Selecionado dourado = CTA dourado | ⚠ (igual ao Lab) | uar1/states_premium_dark | 🔔 confirmar que serve |
| Premido | Movimento, não se vê em print | n.v. | Buttons.uss:66/138/186/249 | ver no tablet |

## 4. On tap (OT-1..119)
| Grupo | IDs | Unity | Prova |
|---|---|---|---|
| Painel Premium (Leque, rampa, fila compacta, palavras em baixo, cresce com Média) | OT-01, 11, 12, 35, 63, 69, 75, 80 | ✅ | OnTapView.cs, OnTapScrimRule; u_ot11/ar_premium_* |
| Cacho Playful (pera, nó separado, lugares, fitas, linhas iguais, S por trás, balão A + lábio) | OT-60..62, 74, 79, 107-109, 111, 116 | ✅ | OnTapView.cs, FullBalloonView; u_ot9/open_*, u_ot11/ar_playful_* |
| Sub-row Premium (fila, chevron na linha, fade, botões juntos) | OT-44, 45, 47, 64, 71, 77, 104, 105, 113, 117 | ✅ | SubRowView.cs (206c1af); u_ot9/media_premium_* |
| Pergaminho Playful (ao lado, desenrola de Média, só desliza 0,78) | OT-76, 103, 114, 118, 119 | ✅ | OnTapView.cs; u_ot10/media_playful_* |
| OT-106 Playful escuro Sub-row ícones brancos em rosa fundo | OT-106 | ✅ (código) | 1 ref; print n.v. |
| Fluxos (About → cartão, Guia, Média, Guardar, toque vazio fecha, entrada espera a linha) | OT-14, 15, 17, 98, 99, 102 | ✅ | OnTapHost.cs:18-20, :159, :234 |
| Guardado = coração cheio + «Saved» | OT-27 | ✅ / 🔔 cor | OnTapView.cs:195-202; OT-C1 (vermelho?) aberto |
| Repouso (≤ 4 pt, 3°) | OT-38 | 🟡 | OnTapIdleRule existe, nenhuma vista o usa |
| Elevação em camadas (10 cm) | OT-36 | 🟡 | OnTapDepthRule sem leitor |
| Ring turn / Radial | OT-16, 48, 65 | 🟡 | OnTapArcRule sem leitor (Radial não recomendado: OK) |
| Saída de volta ao marcador | OT-39 | 🟡 | OnTapExitRule sem leitor; OnTapHost LeaveS 0,3 s |
| Outras linhas (Mola, Haste, Poste, Lápis) e corpos | OT-37, 101 | 🟡 | WorldLineRule desenha «spring»; OT-101: vista = Balão ou painel |
| Deitado / L-XL | OT-33, 34 | 🟡 | OnTapBunchRule tem a banda deitada; print n.v. |
| Marcador selecionado com cor enquanto aberto | OT-20 / OT-C2 | n.v. | 0 refs |
| On tap sem lugar (pesquisa) | OT-32 | ❌ | — (OT-95 rejeitou a versão acostada) |
| Editor 2.7 (23 linhas) | OT-40, 100 | ✅ | 263373f |
| ⚠ observado | Foto do painel Premium desbota para cinza claro no topo | ⚠ n.v. | u_ot11/ar_premium_dark (topo da imagem quase branco) — rampa a mais? |

## 5. World container (WP)
| ID | O quê | Unity | Prova | Correção |
|---|---|---|---|---|
| WP-33/35/39/67 | Contentor, classes, resolvedor cell > wall > app > code | ✅ | WorldClassResolver.cs, WorldRows.cs (8127c43) | — |
| WP-40/42/63/68 | Tamanho 20-60 %, piso 44 pt, encolhe em passos, sem espaço | ✅ | WorldSizeRule, WallPanelView.cs (Capped, WP-63/68) | WP-C6 🔔 ainda «por confirmar» |
| WP-43 | Virar (teto 30°) | ✅ (código) | WallPanelTurnRule.cs | print n.v. |
| WP-45/59/106 | Linha ao centro, por trás, onda; tablet = mesma linha | ✅ | WorldLineRule.cs:11-29; CardOnWallView (U-DC1, por commitar) | — |
| WP-48/64 | Escada; peças do ecrã como obstáculos | ✅ | PriorityLadder.cs; WallPanelView (WP-64) | — |
| WP-54 | Esconde sob controlos | ✅ | WallPanelView `Hidden` | — |
| WP-72/AT-42 | Guiar na borda 2 m / 4 m, desliza, espreme | ✅ | EdgeGuideRule.cs:58-62; WallPanelView:465-473 | — |
| AT-28/34 | Espremer por estilo (ondas Premium, debaixo de água Playful) e rebentar (luz + voo em S) | ❌ | só aperto genérico (SquashX/Y); sem «shock/burst» FX | kit de efeitos |
| AT-41/39 | Chevron a piscar ~1,2 s; brilho Playful pisca | ❌ n.v. | EdgeIndicatorView.cs sem blink | adicionar fade |
| — | Consts do EdgeIndicatorView não leem `--ts-edge-*` | 🟡 | EdgeIndicatorView.cs:21-31 | ler tokens (Refresh §10.3) |
| WP-71 | Toque no painel pequeno abre o cartão a meio | ❌ n.v. | sem handler de toque no EdgeIndicatorView | ligar a ShowAtHalf (U-DC1) |
| WP-73 / D8 | Um painel por lugar | ✅ | OnTapHost.cs:20 «it takes the panel, D8» | — |
| WP-99/102 | Gestos para todos (pinça, mover, duplo toque), dono do 1.º dedo | ✅ | WallPanelView.cs:29-34 | toque real no tablet n.v. |
| WP-100/104 | ⤢ repor no canto; luz de agarrado na forma | ✅ | WallPanelView.cs:200-228; u_ot9/held_* | tooltip «Back to its place» fixo no código (palavras → words) |
| WP-101/103 | Zoom: None + pílula (omissão) · canto · coluna | ✅ | WallRuntimeSettings.cs:184-225; ZoomControlView.cs:9-49; u_ot11 pílula «2×» | — |
| WP-105 | Guiar por cliente (células Own · Reset) | ✅ código / n.v. Editor | WorldRows.cs, WorldData.cs | ver os campos no Editor (Refresh: «não vistos») |
| WP-65 | Herdado a cinzento, «Own · Reset» | ✅ código | WorldRows.cs | print do Editor n.v. |
| WP-107 | Mini sem «Back to its place» | ✅ | nenhum leitor de `MovedChanged` no Mini | apagar o comentário WorldRecords.cs:103 |
| WP-108 | −10 s à esquerda do guia no Mini | 🟡 | GuideMiniFace.cs:124 (por commitar, U-DC1) | commitar |
| WP-110 | Fluxo do cartão (On tap · meio · inteiro · tablet + Mini · Mini) | 🟡 em curso | PoiCardHost diff (CardFlowRule, OnWall); prints u_dc1/* | terminar + CORE do cartão |
| WP-62 | Ecrã → parede: tablet voa do botão | ❌ | sem «fly/grow from» | depois de WP-110 |
| WP-01..16 | Tablet = cartão inteiro escalado, rola, sem barra | 🟡 | CardOnWallView novo (U-DC1); u_dc1/tablet_* | validar prints |
| WP-17..32 | Mini (faces, legenda, «Stop the visit?», caixa da imagem) | 🟡 | GuideMiniFace.cs, MiniRule.cs, MainScreenHost.cs | n.v. em print |

## 6. Ecrã RA — diferenças UAR1 (uar1_ecra_ra.html)
| # | Diferença | Hoje | Prova |
|---|---|---|---|
| 1 | Azu flutuante não aparece | ❌ | sem vista Azu flutuante no código; u_ot11/ar_* (bloco M5) |
| 2 | Marcadores pequenos, sem etiqueta com nome | ❌ | u_ot11/ar_* (pontos minúsculos, sem pílula) |
| 3 | Pesquisa sem micro | 🟡 | SearchOverlayView.cs:51 cria o micro, :84 esconde-o sem voz disponível (rig sem chave/transcritor); n.v. no tablet |
| 4 | Botões de zoom ligados por omissão | ✅ | omissão None + pílula (WallRuntimeSettings.cs:225); u_ot11 só a pílula «2×» com zoom 1,4. A pílula «Through time» continua (Lab: «Reconstruction») ⚠ |
| 5 | Ícone RA só o cubo | ❌ | UiIcons.cs:66 `["ar"]` = cubo; u_ot11 |
| 6 | Lab difere no ✦ Premium claro | ⚠ Lab | Lab nav.css por acompanhar AT-25 |
| 7 | Cartão a meio com «About» escolhido | 🟡 em curso | U-DC1 (NB-02 em FlowChanged); u_dc1/half_* sem escolhido |
| 8 | Título repetido no cabeçalho a meio | 🟡 | u_dc1/half_playful_dark: cabeçalho = Screen \| Wall, sem título repetido; outros looks n.v. |
| 9 | Foto da parede some ao abrir o cartão (sem RA) | 🟡 n.v. | u_dc1/half_playful_dark: foto visível; confirmar no tablet |
| 10 | Playful CTA+Sel. sem aro; Guia Normal escuro ≈ CTA | ❌ | Buttons.uss (sem regra) |
| 11 | Premium escuro Sel. dourado = CTA | ⚠ igual ao Lab | 🔔 confirmar |

## Correções necessárias (mais visível primeiro)
1. Fluxo do cartão WP-110 + NB-02 + −10 s (U-DC1): terminar, ver os prints, commitar — PoiCardHost.cs, PoiCardSheetView.cs, CardOnWallView.cs, CardMiniFace.cs, GuideMiniFace.cs, OnTapHost.cs, TsSegmented.cs. Já.
2. 🔔 Densidade do vidro Premium escuro no Unity (barra e pesquisa translúcidas sem desfoque) — Theme.default.asset (GlassRule.Opacity escuro).
3. Marcadores sem etiqueta com nome no ecrã RA (UAR1 #2) — domínio Marcadores/parede (LOD das etiquetas). 🔔 quando abrir o domínio.
4. Playful CTA+Selecionado com o aro escuro grosso (UAR1 #10a) — Buttons.uss (`--cta.--strong` → `--hand-ring`, btn + ibtn). Já.
5. Playful escuro: Guia Normal mais claro que o CTA (UAR1 #10b) — Theme.default.asset `--ts-role-guide` (Playful escuro) + export_lab_theme.js. Já (valor no Lab primeiro).
6. Ícone RA = cubo dentro dos 4 cantos (AR-13, UAR1 #5) — UiIcons.cs:66. Já.
7. Azu flutuante no ecrã RA (UAR1 #1, AR-09) — bloco M5 Guia. Espera o M5.
8. Painel pequeno na borda: toque abre o cartão a meio (WP-71) + chevron a piscar ~1,2 s (AT-41/39) + consts → tokens `--ts-edge-*` — EdgeIndicatorView.cs, WallPanelView.cs:564-571. Já.
9. 🔔 Pílula «Through time» em repouso vs a etiqueta «Reconstruction» do Lab (UAR1 #4, resto) — domínio Tempo (M4).
10. Repouso, elevação em camadas e saída ao marcador no On tap (OT-38/36/39): ligar OnTapIdleRule, OnTapDepthRule, OnTapExitRule às vistas — OnTapView.cs, OnTapHost.cs. Já (movimento 60 %).
11. Espremer/rebentar por estilo (AT-28/34) — kit de efeitos E3-E9 (FX_kit_efeitos_plano.md). 🔔 AT-C2 motor próprio vs DOTween.
12. 🔔 Premir no Vidro quase invisível (AT-09/AT-C1) — Buttons.uss:66/186.
13. Lab acompanha o Unity: `--ts-navbar-cta-ink`, `--ts-glass-volume/drop` (U-OT11), `--ts-picture-volume`; ✦ Premium claro (UAR1 #6) — lab_src/src/components/surfaces.css, nav.css, core/theme.js; depois ThemeParityTests.UnityAhead vazio.
14. Lábio do balão principal para o material Balão (OT-110) — Balloon.uss:9 → tema.
15. Foto do painel On tap Premium desbota no topo (u_ot11/ar_premium_dark) — verificar a rampa OnTapScrimRule/OnTap.uss. n.v.
16. 🔔 Coração guardado vermelho? (OT-C1); 🔔 Premium escuro Sel. = CTA dourados (UAR1 #11); 🔔 NB-C2/C3; 🔔 WP-C6 escala única.
17. Captura do Editor: linha Deformation (1.2.4) e campos de guiar por cliente (WP-105/65) — WorldRows.cs, App tab 1.2.4. Só print.
