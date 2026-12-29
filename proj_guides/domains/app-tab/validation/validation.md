# Kit (tab App) · validação final · domínio 1
29 Dez · sem Unity · só leitura. Fontes: `_app-tab.md`, `kit.md`, `valores.md`, `navbar/_navbar.md`, BOARD, `TestEvidence/review_29dez/`, `TestEvidence/rounds/U-APP-TOUR/raw/`, prints das rondas do kit.

**Como ler.** Uma linha = uma decisão. Confirmas peça a peça: escreve ✔ ou a tua nota por baixo da tabela da secção.
- **Imagens** em `img/`. Cada faixa tem a etiqueta **MAQUETA** (laranja) / **DEMO UNITY** (azul) / **APP UNITY** (verde) / **EDITOR UNITY** (roxo), o look e o estado.
- **Looks:** PL Premium claro · PD Premium escuro · PlL Playful claro · PlD Playful escuro.
- **Estado:** ✅ igual · ❌ defeito (qual) · ⚠ falta print real · ❓ nunca decidido por ti (valor herdado ou rec. do Arquiteto).
- **Atenção aos prints:** os prints da app real são a **1x** (o que o telemóvel mostra). Quase todas as demos e o «home rest» são a **2x**, e a 2x esconde a falha do vidro (auditoria §1).

**Resumo:** 64 decisões · ✅ 21 · ❌ 10 · ⚠ 19 · ❓ 14 (o 1.º símbolo de cada linha; várias linhas ✅ trazem também um ❌ ou ⚠).

---

## 1. Superfícies e vidro
| id | Decisão | Maqueta | Demo | Real | Estado | Ver aqui |
|---|---|---|---|---|---|---|
| S1 · AT-265 ONE GLASS | Um só vidro em todas as faces (barras, pesquisa, painéis, discos), à opacidade do token | [s1](img/s1_vidro_pesquisa.jpg) | [s1](img/s1_vidro_pesquisa.jpg) | [s1](img/s1_vidro_pesquisa.jpg) | ❌ no ecrã real o vidro sai a ~metade do token (PlD 0,55 em vez de 0,88). Falta a correção da luz linear no `TsVolume` | a pesquisa: na maqueta e na demo é quase cheia; na app deixa ver a parede |
| S2 · `--ts-surf-glass-a` | Opacidade por look: PL 0,70 · PD 0,88 · PlL 0,60 · PlD 0,88 | [s1](img/s1_vidro_pesquisa.jpg) | idem | idem | ❓ `valores.md` diz «proposta à espera do developer». Nunca confirmado | só faz sentido julgar depois da U-KIT-GLASS-SEEN (visto = token) |
| S3 · D 21 Dez | Desfoque do vidro = 0 (a parede vê-se nítida por trás) | [superfícies](../screens/superficies-looks.jpg) | [s1](img/s1_vidro_pesquisa.jpg) | [s1](img/s1_vidro_pesquisa.jpg) | ✅ | sem desfoque nas 3 faixas |
| S4 · §1 «Vidro opaco» | Vidro opaco só no palco de média sólido e na tecla escolhida do segmentado Premium | — | — | [s2](img/s2_papel_cartao.jpg) | ❌ o papel do cartão Premium é opaco (remendo R8). Não está na lista. A maqueta dc-13/dc-15 deixa ver a parede | o papel do About: maqueta com vestígio da parede, app sem nenhum |
| S5 · pergunta tua 29 Dez | Regra de 2 papéis: **Vidro** (por omissão) e **Véu** (mais opaco, com vestígio, talvez o degradê da barra de topo) para barras e painéis com conteúdo a rolar por baixo | — | folha `paper_options.jpg` (U-KIT-GLASS-SEEN, por fazer) | — | ❓ aberta | — |
| S6 · §1 | Três profundidades (elevado, plano, afundado); o passo muda luz, aro e sombra, nunca a opacidade | [superfícies](../screens/superficies-looks.jpg) | [U-CL-KIT-FIX](../../../../TestEvidence/rounds/U-CL-KIT-FIX/normal.jpg) | [f1](img/f1_segmentado_pesquisa.jpg) | ⚠ nenhum print real mostra os poços afundados nos 4 looks (painel de filtros da galeria aberto) | os poços dos períodos |
| S7 · 21 Dez | Contentor que só arruma não pinta face nenhuma | — | — | — | ⚠ não se vê num print; só o censo `.tsv` o prova | — |
| S8 · U-VEIL-GLASS 23 Dez | O véu por baixo da lista do caminho e dos filtros é vidro, não opaco | [n3](img/n3_lista_caminho.jpg) | [n3](img/n3_lista_caminho.jpg) | [n3](img/n3_lista_caminho.jpg) | ❌ no PlD o texto da página lê-se através da lista (mesma causa do S1) | a lista no PlD, à direita |
| S9 · §7 vs `valores` | Placa do aviso: §7 diz «placa sólida no tom contrário»; `valores.md` (21 Dez, tu: «nenhum painel opaco») diz vidro | [b4](img/b4_avisos.jpg) | [b4](img/b4_avisos.jpg) | — | ❓ duas linhas em conflito + ⚠ sem print real de nenhum aviso | a placa «You're offline» |

## 2. Cor, tokens, linhas
| id | Decisão | Maqueta | Demo | Real | Estado | Ver aqui |
|---|---|---|---|---|---|---|
| C1 · AT-253 | Acento: azul nos claros, marfim no PD, azul-céu no PlD | [b1](img/b1_estados.jpg) | [f1](img/f1_segmentado_pesquisa.jpg) | [f1](img/f1_segmentado_pesquisa.jpg) | ✅ PL e PlD · ⚠ falta PD e PlL reais | «List» escolhido na pesquisa |
| C2 · AT-217 | Dourado só no CTA, no Guia e no caminho para um lugar (+ moldura do escolhido, festa, objetivo) | [b2](img/b2_cta.jpg) | — | [b2](img/b2_cta.jpg) | ✅ | o ✦ e o painel do Guia; nada mais dourado no cromo |
| C3 · AT-269 | Cores dos grupos numa só casa; iguais na barra, no balão e nos botões | [n2](img/n2_barra_cartao.jpg) | [n2](img/n2_barra_cartao.jpg) | [n2](img/n2_barra_cartao.jpg) | ✅ | About verde-petróleo, Games vermelho, Visit verde |
| C4 · 21 Dez paleta B | 8 cores de categoria, texto branco, aro branco, linha azul no escolhido | [c1](img/c1_categoria.jpg) | — | [c1](img/c1_categoria.jpg) | ✅ PL e PlD · ⚠ falta PD/PlL | os discos numerados sobre a pintura |
| C5 · AT-264 | Texto ≥ 5:1 sobre o seu fundo, ícones ≥ 3:1, nos 4 looks | — | — | [f1](img/f1_segmentado_pesquisa.jpg) | ❌ resultados da pesquisa no PlD ilegíveis (claro sobre claro); a Pesquisa ainda tem barras próprias + falha do vidro | a lista de resultados à direita |
| C6 · AT-275 | Playful = mesmo vidro e relevo do Premium + pincel fino; PlD azul-marinho, nunca roxo | [superfícies](../screens/superficies-looks.jpg) | [s1](img/s1_vidro_pesquisa.jpg) | [n1](img/n1_barra_principal.jpg) | ✅ | o PlD é marinho |
| C7 · U-KIT-SEP-1 23 Dez | Separadores em 5 formas; barras com a linha de luz (B), costura da barra de topo = A | [c2](img/c2_separadores.jpg) | [U-KIT-SEP-1](../../../../TestEvidence/rounds/U-KIT-SEP-1/card/) | [c2](img/c2_separadores.jpg) | ✅ forma · ⚠ falta print real da costura A (galeria com filtros) nos 4 looks | a linha de azulejos do cartão |
| C8 · AT-274 | Contorno com luz em cima e sombra em baixo, 1,5 / 1 / 2,5 / 2 px | [linhas](../screens/linhas-looks.jpg) | [U-CL-KIT-FIX](../../../../TestEvidence/rounds/U-CL-KIT-FIX/normal.jpg) | [s1](img/s1_vidro_pesquisa.jpg) | ✅ | o aro dos discos |

## 3. Letra e peso
| id | Decisão | Maqueta | Demo | Real | Estado | Ver aqui |
|---|---|---|---|---|---|---|
| T1 · nenhuma | Peso do texto por tamanho | [t1](img/t1_peso_texto.jpg) | — | [t1](img/t1_peso_texto.jpg) | ❓ não há regra: o papel `heading` é sempre negrito; no Playful os valores dos factos ficam pesados → U-KIT-TYPE-WEIGHT | «From c. 1500» no PlD vs a maqueta |
| T2 · §9 | Texto dourado no claro usa a tinta `#7A5A1E` | [b2](img/b2_cta.jpg) | — | [b2](img/b2_cta.jpg) | ⚠ «TRY ASKING» lê-se, mas o valor não foi medido no print real | rótulo «TRY ASKING» no PL |
| T3 · 22 Dez | Texto que não cabe num botão perde partes inteiras, nunca corta uma palavra | — | — | — | ⚠ nenhum print real com um resumo apertado | — |

## 4. Botões e estados
| id | Decisão | Maqueta | Demo | Real | Estado | Ver aqui |
|---|---|---|---|---|---|---|
| B1 · 21 Dez | Botões sem etiqueta; exceções só as do `kit.md` «Labels by opt-in» | — | — | [n1](img/n1_barra_principal.jpg) | ✅ as etiquetas vistas (barras, On tap) estão na lista | — |
| B2 · §3 | Escolhido num disco = anel + ícone no acento; num botão = face cheia | [b1](img/b1_estados.jpg) | [b1](img/b1_estados.jpg) | [n2](img/n2_barra_cartao.jpg) | ✅ | o disco escolhido |
| B3 · U-KIT-MOTION-1 | Cada toque: pressão + som + vibração pelo `TsTap`, por tipo de peça | — | [b1](img/b1_estados.jpg) | — | ⚠ som e vibração não se veem em print; só no tablet | a folha F7 «press look» |
| B4 · AT-266 vs U-ICONS-STUDY2 | Disco leve: sem contorno; ícone mais grosso (AT-266) → **voltou ao normal** (23 Dez) | [b1](img/b1_estados.jpg) | — | — | ❓ duas linhas; vale a mais nova (normal). Confirma | — |
| B5 · AT-247 + 23 Dez | CTA: Premium aro dourado com brilho curto; Playful pincel dourado | [b2](img/b2_cta.jpg) | — | [b2](img/b2_cta.jpg) | ✅ | o ✦ na barra |
| B6 · 23 Dez | Playful: botão de ligar/desligar leva traço mais grosso quando ligado | — | — | — | ⚠ sem print real | — |
| B7 · AT-249 | Segmentado: Premium escolha levantada (vidro opaco); Playful face do acento + ✓ | [f1](img/f1_segmentado_pesquisa.jpg) | [f1](img/f1_segmentado_pesquisa.jpg) | [f1](img/f1_segmentado_pesquisa.jpg) | ✅ | «List» |
| B8 · 21 Dez | Cor por papel no Playful: balão do On tap e botões da barra do cartão | [b3](img/b3_ontap_cor_papel.jpg) | [b3](img/b3_ontap_cor_papel.jpg) | [b3](img/b3_ontap_cor_papel.jpg) | ✅ cor · ❌ o botão **Media** sumiu (OT-11: Guide · About · Media · Save) | as fitas do balão PlD |
| B9 · §7 pergunta | Aviso com duas ações: face neutra nos dois botões | [b4](img/b4_avisos.jpg) | — | — | ❓ pergunta tua desde 18 Dez | — |

## 5. Ícones
| id | Decisão | Maqueta | Demo | Real | Estado | Ver aqui |
|---|---|---|---|---|---|---|
| I1 · U-ICONS-1/2 | Ícone pedido pela função (`TsIcons`); página nunca nomeia desenho | — | [i1](img/i1_icones.jpg) | — | ✅ (kit_lint §15 vazio, também nas demos) | — |
| I2 · 24 Dez (tua escolha B) | Traço Premium 1,5 · Playful 2; a barra de navegação usa o traço normal | [i1](img/i1_icones.jpg) | [i1](img/i1_icones.jpg) | [i1](img/i1_icones.jpg) | ✅ | ícones da barra do cartão |
| I3 · 23 Dez | Negrito só no escolhido (2,6), tirado do mesmo desenho | — | [i1](img/i1_icones.jpg) | [n2](img/n2_barra_cartao.jpg) | ✅ | o «i» do About escolhido |
| I4 · 23 Dez («parece bem») | Playful: duotom, as formas fechadas na cor da família | [icons_pick](../../rondas/icons_pick/pf_kit.jpg) | [i1](img/i1_icones.jpg) | [i1](img/i1_icones.jpg) | ⚠ no PlL da página Icons e da barra real o enchimento quase não se vê; ver a 1x ao lado da maqueta | os ícones PlL |
| I5 · 23 Dez | Pares de 2 estados (play/pause, sol/lua), Língua = langAx, ícones animados em ciclo | — | [U-ICONS-PRINTS](../../../../TestEvidence/rounds/U-ICONS-PRINTS/icons_page.jpg) | — | ⚠ sem print real (Definições não existe) | — |
| I6 · U-ICONS-CARD | `timeline` e `jump_to` | — | [kit-09](../../../../TestEvidence/review_29dez/img/kit-09.jpg) | — | ❓ `timeline` fraco a 20 pt; `jump_to` ≈ `download` | — |
| I7 · U-ICONS-1 | 4 ícones «proposto»: `scale`, `move`, `reset`, `undo` | — | [icons_pick](../../rondas/icons_pick.html) | — | ❓ nunca escolhidos por ti (o `move` foi desenhado pela descrição) | — |

## 6. Fichas e campos
| id | Decisão | Maqueta | Demo | Real | Estado | Ver aqui |
|---|---|---|---|---|---|---|
| F1 · `--ts-cmp-search` | Pesquisa = campo de vidro n1 com discos ao lado | [s1](img/s1_vidro_pesquisa.jpg) | [s1](img/s1_vidro_pesquisa.jpg) | [s1](img/s1_vidro_pesquisa.jpg) | ❌ vidro a metade (S1) | — |
| F2 · `--ts-el-chip` | Ficha n2; ligada = escolhido + ✓ | [b1](img/b1_estados.jpg) | [tb1](img/tb1_barra_topo.jpg) | [b2](img/b2_cta.jpg) | ✅ fichas «TRY ASKING» · ⚠ falta ficha ligada real (filtros da galeria) | as fichas das perguntas |
| F3 · `--ts-el-field-button` | Campo-botão «All · 12»; aberto = anel escolhido | [b1](img/b1_estados.jpg) | [f1](img/f1_segmentado_pesquisa.jpg) | — | ⚠ sem print real aberto | — |

## 7. Barra de topo
| id | Decisão | Maqueta | Demo | Real | Estado | Ver aqui |
|---|---|---|---|---|---|---|
| TB1 · TOPBAR-C 24 Dez | Largura toda, até ao topo; ✕, título, caminho e botões **dentro** da barra | [tb1](img/tb1_barra_topo.jpg) | [tb1](img/tb1_barra_topo.jpg) | [tb1](img/tb1_barra_topo.jpg) | ✅ estrutura | nada fora da barra |
| TB2 · TOPBAR-D 24 Dez | Degradê: claro 93 %, escuro 94 %, plano até ao ponto, depois a 0 | [tb1](img/tb1_barra_topo.jpg) | [tb1](img/tb1_barra_topo.jpg) | [tb2](img/tb2_sobre_texto.jpg) | ✅ sobre página · ⚠ sobre câmara só há prints 2x | a barra do About |
| TB3 · TOPBAR-D | Ponto automático = meio do elemento mais baixo | [tb1](img/tb1_barra_topo.jpg) | [tb1](img/tb1_barra_topo.jpg) | [tb1](img/tb1_barra_topo.jpg) | ❌ sem título (cartão Full) o ponto cai no meio dos botões: os botões ficam meio fora do degradê → U-KIT-TOPBAR-E | ✕ e botões no topo do cartão |
| TB4 · `--ts-topbar-over-media` | Barra sobre a imagem: escura nos 4 looks (U-AT3a, 15 Dez) | **nenhuma** | [tb1](img/tb1_barra_topo.jpg) | [tb1](img/tb1_barra_topo.jpg) | ❓ nunca decidido; nos looks claros sai cinzento/roxo escuro. A demo repete o erro | 2.ª barra da demo e cartão PL/PlL |
| TB5 · kit-02 | Texto a rolar meio visível por baixo do caminho | — | [tb2](img/tb2_sobre_texto.jpg) | [tb2](img/tb2_sobre_texto.jpg) | ❓ rec.: aceitar (o automático foi decisão tua) | «…and we'll chat» por trás da barra PlD |
| TB6 · §4 vs TOPBAR-D | O texto do §4 ainda diz «90 % → 0 em 132 px, com desfoque» | — | — | — | ❓ texto velho; vale a TOPBAR-D (93/94, desfoque 0). Corrigir o doc | — |
| TB7 · U-KIT-DOCKHEAD (C, 24 Dez) | Cabeça da doca = barra de topo sem título; filtros abertos presos por baixo | [tb3](img/tb3_doca.jpg) | — | [tb3](img/tb3_doca.jpg) | ✅ fechada · ❌ aberta: caixa branca do mini-plano debaixo dos botões ([kit-03](../../../../TestEvidence/review_29dez/img/kit-03.jpg)) | a cabeça da doca |
| TB8 · TOPBAR-C | Filtros dentro da barra, sem faixa sólida; linha A, 8 px de cada lado | [tb1](img/tb1_barra_topo.jpg) | [tb1](img/tb1_barra_topo.jpg) | — | ⚠ falta print real (galeria com filtros, 4 looks, 1x) | 1.ª barra da demo |

## 8. Peças da navegação no kit
| id | Decisão | Maqueta | Demo | Real | Estado | Ver aqui |
|---|---|---|---|---|---|---|
| N1 · NB-18/55/56 | Barra principal: ✦ maior, dourado, sobe; a barra **não** deforma | [n1](img/n1_barra_principal.jpg) | [n1](img/n1_barra_principal.jpg) | [n1](img/n1_barra_principal.jpg) | ❓ forma = maqueta, mas «confirma de manhã» (19 Dez) nunca confirmado; hoje disseste «devia ser opaca e deformar» | o ✦ e a barra |
| N2 · NB ✦ altura | ✦ sobe 16 pt (`valores`); o `_todo` diz ~29 pt, maqueta ~8 pt | [n1](img/n1_barra_principal.jpg) | — | [n1](img/n1_barra_principal.jpg) | ❓ três números | quanto o ✦ sai da barra |
| N3 · AT-267 | Corpo das barras = vidro n1 | [n1](img/n1_barra_principal.jpg) | [n1](img/n1_barra_principal.jpg) | [n1](img/n1_barra_principal.jpg) | ❌ vidro a metade (S1); por isso a vês «fraca» | a barra PL sobre a parede |
| N4 · NB-101 (navbar §1) vs dc-15 (R8) | Barra do cartão: a escolhida sobe num disco cheio e a barra **afunda** (NB-101). A R8 trocou para a pílula dc-15 (rec. Arquiteto «a confirmar») | [n2](img/n2_barra_cartao.jpg) | [n2](img/n2_barra_cartao.jpg) | [n2](img/n2_barra_cartao.jpg) | ❌ a demo afunda (NB-101), a app real não (pílula). É o que viste. Falta a tua escolha | as 4 faixas: só a demo afunda |
| N5 · NB-02 | Barra do cartão: Guide · About · Stories · Media · Games · Visit | [n2](img/n2_barra_cartao.jpg) | [n2](img/n2_barra_cartao.jpg) | [i1](img/i1_icones.jpg) | ❌ **Media** some no Full PD e PlD (R8b, não é kit) | a última faixa do i1 |
| N6 · U-NAV-LIST 22 Dez | Lista do caminho: «Path history», «Current page» / «Previous pages», miniatura 56 pt | [n3](img/n3_lista_caminho.jpg) | [n3](img/n3_lista_caminho.jpg) | [n3](img/n3_lista_caminho.jpg) | ✅ forma · ❌ transparência PlD (S8) | — |

## 9. Helpers
| id | Decisão | Maqueta | Demo | Real | Estado | Ver aqui |
|---|---|---|---|---|---|---|
| H1 · STUDY2 24 Dez | Seta 3D: Premium mais cheia, perto do Playful | [helpers2](../../rondas/helpers_final.html) | — | [h1](img/h1_helpers.jpg) | ❌ a seta 3D Premium sai pálida e achatada | setas no PL |
| H2 · U-KIT-HELPERS-3 | Painel do objetivo: vidro + 3 estrelas, CTA dourado | [h1](img/h1_helpers.jpg) | [h1](img/h1_helpers.jpg) | [h1](img/h1_helpers.jpg) | ❌ no PlL o título do painel («St George's Castle») quase invisível | última linha |
| H3 · folha final (a–f) | (a) luz da borda 0,5 dourada em elipse · (b) diagonal do boneco · (c) «Next» = CTA do kit · (d) respirar 0,55/0,14 · (e) traço na parede 5 pt · (f) raios ficam | [helpers_final](../../rondas/helpers_final.html) | [kit-07](../../../../TestEvidence/review_29dez/img/kit-07.jpg) | [kit-04](../../../../TestEvidence/review_29dez/img/kit-04.jpg) | ❓ à espera desde 25 Dez | «Next»: pílula cheia na maqueta, contorno na demo |
| H4 · H13 | Realce = a moldura dourada do kit (`TsShowFrame`), sem escurecer | [kit-08](../../../../TestEvidence/review_29dez/img/kit-08.jpg) | [kit-08](../../../../TestEvidence/review_29dez/img/kit-08.jpg) | [kit-04](../../../../TestEvidence/review_29dez/img/kit-04.jpg) | ✅ | os cantos dourados |

## 10. Movimento, som, vibração, gestos
| id | Decisão | Maqueta | Demo | Real | Estado | Ver aqui |
|---|---|---|---|---|---|---|
| M1 · U-KIT-MOTION-1 | Uma porta de movimento `UiMotion.Of`; Calmo mantém as transições; Reduzir = parado | — | — | — | ⚠ só testes (`MotionGateGuardTests`); vê-se no tablet | — |
| M2 · U-KIT-HAPTIC | Vibração sem som pela `UiCueService.Haptic` | — | [e1](img/e1_editor.jpg) | — | ⚠ só no aparelho | — |
| M3 · U-KIT-GESTURE | Uma peça de gestos; «carregar o Azu» 0,35 s e menu 0,5 s | — | [kit-11](../../../../TestEvidence/review_29dez/img/kit-11.jpg) | — | ❓ ronda «à espera de revisão»; limiares tomados pela rec. · ⚠ tablet | — |
| M4 · U-KIT-HELPERS-3 | Festas: ≤ 4 draw calls, ≤ 40 partículas, sem flash; Reduzir = parado | — | [celebrate](../../../../TestEvidence/rounds/U-KIT-HELPERS-3/celebrate.jpg) | — | ⚠ custo por provar no tablet | — |

## 11. Esqueletos de página
| id | Decisão | Maqueta | Demo | Real | Estado | Ver aqui |
|---|---|---|---|---|---|---|
| P1 · U-KIT-PAGE | `PathPage`: abre do botão, fecha para ele, volta como deixaste | — | — | — | ⚠ comportamento; só testes | — |
| P2 · U-KIT-ITEM | Esqueleto do item: painel ajustável, ecrã inteiro com ⌃, pontos | [kit-12](../../../../TestEvidence/review_29dez/img/kit-12.jpg) | — | [kit-12](../../../../TestEvidence/review_29dez/img/kit-12.jpg) | ❓ construída 25 Dez, «à espera de revisão» | — |
| P3 · AT-276 | Comandos em 2 andares, sem linha, 132 px | [p1](img/p1_comandos.jpg) | — | [p1](img/p1_comandos.jpg) | ⚠ print real só PL/PlD; julgar no domínio Média | os comandos em baixo |
| P4 · sub-row | Badge do tipo escolhido e escolhas poço/período | [sub-row](../screens/sub-row-looks.jpg) | — | [tour_card](../../../../TestEvidence/rounds/U-APP-TOUR/tour_card.jpg) | ❓ tirar ou repor, sem rec. | — |
| P5 · U-SET3 / Explore | Página Definições; Explore | — | — | [tour_home](../../../../TestEvidence/rounds/U-APP-TOUR/tour_home.jpg) | ⚠ não existem (Explore é só título) | — |

## 12. Linhas do Editor
| id | Decisão | Print | Estado |
|---|---|---|---|
| E1 · 1.2.2 | «Top bar max opacity», «Top bar hold point» (Auto · Fixed %), «Top bar shapes» ▶ | — | ⚠ sem print do Editor |
| E2 · 1.2.3 | Separators (5 formas) | — | ⚠ sem print do Editor |
| E3 · 1.2.4 | Icons + Buttons; «Show icon labels», «Icon labels», «Use icon colour» (Premium off, Playful on) | — | ⚠ sem print do Editor |
| E4 · 1.4 | Som e vibração por tipo de toque | [e1](img/e1_editor.jpg) | ✅ existe (22 Dez) |
| E5 · 1.2.7 | Helpers, Celebration, Gestures ▶ | [e1](img/e1_editor.jpg) | ✅ existe (25 Dez) |
| E6 · 1.2.2 (U-KIT-GLASS-SEEN) | Linhas do vidro com «visto 0,87 · data» | — | ⚠ por fazer (ronda a correr) |

---

## Prints da app real que faltam (ronda só de prints, 1x, um só caminho `ScreenPrint`)
Todos na LivingRoom, parede fixa, zoom fixo, 390×844, **depois** da U-KIT-GLASS-SEEN.
| Ecrã | Estado | Looks em falta |
|---|---|---|
| home | repouso (o «home rest» de hoje é 2x) | os 4 a 1x |
| barra principal | ✦ aberto (Guia escolhido) | 4 |
| On tap | lugar com Média (4 botões) | PD, PlL (e PL/PlD depois do U-ONTAP-MEDIA) |
| cartão Half / Full | barra de topo sobre a imagem | já há 4; refazer depois da TOPBAR-E |
| cartão About / Stories | barra do cartão, About escolhido, Media escolhida | PD, PlL |
| galeria da Média | filtros abertos (costura A, fichas ligadas, campo-botão aberto, poços) | 4 |
| doca | aberta com filtros | 4 |
| pesquisa | resultados | PD, PlL |
| lista do caminho | 4 páginas | PD, PlL |
| aviso do sistema | 1 ação e 2 ações | 4 |
| toast com «Undo» | — | 4 |
| painel do Guia sobre o cartão | — | PD, PlL |
| Mini do Guia | — | 4 |
| item | ecrã inteiro com comandos | PD, PlL |
| Helpers | seta 3D, boneco, painel do objetivo | 4 a 1x |
| estado da RA | painel | PD, PlL |
| botão desativado e desativado + escolhido | qualquer ecrã real | 4 |
| Editor | 1.2.2 · 1.2.3 · 1.2.4 | 1 cada |

## Correções em rondas (dono no kit)
| # | Bloco | Dono | Ronda |
|---|---|---|---|
| 1 | Vidro visto = token (S1, S8, N3, F1, C5 em parte); papel do cartão (S4, S5) | `PanelSettings.asset`, `Ui/Shared/UiBlend.cs`, `TsVolume.cs`, `VolumeRule.cs`, `TsGlassSource.cs` | **U-KIT-GLASS-SEEN (a correr)** |
| 2 | Barra sobre a imagem segue o modo (TB4); ponto automático sem título = base dos botões (TB3) | `TsTopBar.cs`, `Theme.default.uss` (`--ts-topbar-over-media`) | **U-KIT-TOPBAR-E** |
| 3 | Botão Media do On tap (B8) | `Card/Runtime/Sheet/CardActions.cs`, `OnTapRecords.cs` (domínio, não kit) | **U-ONTAP-MEDIA** |
| 4 | Peso do texto por papel e tamanho + guarda (T1) | `Components/Type/Type.uss`, tema | **U-KIT-TYPE-WEIGHT** |
| 5 | Prova real em cada ronda, `kit_lint` §26, `token_lint` escuro-no-claro | `tools/round_check.py`, `tools/kit_lint.py`, `tools/token_lint.py`, TestKit `ScreenPrint` | **U-TOOLS-REALPRINT** |
| 6 | Barra do cartão: afundar (NB-101) ou pílula (N4), depois da tua escolha | `4_Components/Nav/TsNavBar.cs` | **nova:** U-KIT-NAVBAR-SHAPE (S) |
| 7 | Seta 3D Premium pálida (H1); título do painel do objetivo no PlL (H2) | `TsHelperArrow` (`--ts-cmp-arrow-glass`, `-face-shine`); tinta do título da placa do objetivo (`CelebrateEffect` / `ComponentPicks.Search`) | **nova:** U-KIT-HELPERS-FIX (S) |
| 8 | Caixa branca do mini-plano debaixo da cabeça da doca aberta (TB7) | `TsSheet` dock head (a confirmar: vista do mini-plano) | **nova:** junta à 7 ou à TOPBAR-E (S) |
| 9 | Docs: §4 da barra (TB6), §7 placa (S9), `glass-a` «proposta» (S2), disco leve (B4), altura do ✦ (N2) | `_app-tab.md`, `valores.md`, `navbar/_navbar.md` | **nova, sem Unity:** U-KIT-DOCS-SYNC (Arquiteto), depois das tuas respostas |
| 10 | Ronda só de prints (lista acima) | TestKit `ScreenPrint` + um teste de tour | **nova:** U-KIT-REALPRINT-1, depois de 1-2 |
| — | Pesquisa PlD (C5): barras e filtros próprios | Find (U-CL-FIND) | fora do kit; rever depois da 1 |

## Perguntas abertas (com recomendação)
1. **S2 vidro 0,70/0,88/0,60/0,88:** rec. confirmar só ao ver os prints 1x da U-KIT-GLASS-SEEN.
2. **S4/S5 papel e Véu:** rec. 2 papéis: Vidro por omissão; Véu = o material do degradê da barra de topo, para barras e painéis com conteúdo a rolar por baixo. Valor do papel escolhido na `paper_options.jpg`.
3. **N4 barra do cartão:** rec. NB-101 (afunda): é o que pedes, e a demo já o faz.
4. **N1 barra principal:** rec. não deformar (NB-18) até veres a barra com o vidro corrigido.
5. **N2 altura do ✦:** rec. 16 pt (`valores.md`); confirmar no print real.
6. **TB4 barra sobre a imagem:** rec. seguir o modo (claro nos claros), numa folha da U-KIT-TOPBAR-E.
7. **TB5 texto sob o caminho:** rec. aceitar.
8. **S9 placa do aviso:** rec. vidro (a tua palavra mais nova, 21 Dez); o §7 corrige-se.
9. **B9 aviso com 2 ações:** rec. face neutra nos dois.
10. **B4 disco leve:** rec. ícone normal (decisão mais nova).
11. **H3 folha dos Helpers (a–f):** rec. as 6 recomendações da folha.
12. **I6/I7 ícones:** rec. uma folha com `timeline`, `jump_to`, `scale`, `move`, `reset`, `undo`.
13. **P2 / M3 item e gestos:** rec. revês nos prints do domínio Média e no tablet.
14. **P4 sub-row:** sem rec. do Arquiteto; rec. minha: decidir a ver o próximo print real da galeria.

Imagens feitas com `scratchpad/specs.py` + `crops.py` (fora do repo).
