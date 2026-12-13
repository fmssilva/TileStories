# Auditoria · maqueta vs Unity (13 dez)
Pedido do dev: «o design é pra ser tudo igual à maqueta e doc de decisão» (Refresh §2.7 Pele = maqueta).
- Verdade: a decisão mais recente ganha. Cabeça do cartão = `ap1_card_root/link.jpg` + `ap1b_head_R_*.jpg` + MD-284 (os prints LY2 s02..s12 e DC3 k01/r03/r08 já foram refeitos com esta cabeça; s01 e s13/s14 ainda mostram a antiga).
- Unity: prints mais recentes por ecrã (`TileStories/TestEvidence/`: U-AP1b 13 dez, U-DC11 13 dez, U-DC22 11 dez, U-DC20 12 dez, U-DC18/13/14 10 dez). Sem Unity aberto, sem capturas novas.
- Folhas lado a lado (maqueta | Unity): `C:/Users/franc/AppData/Local/Temp/claude/40339de5183b80ad/2bab6f8c-33fb-4cd2-9e78-7d5d95377279/scratchpad/audit_mu/01..21_*.jpg` (temporárias; refazer na ronda que corrige).
- Classes: **igual** · **não feito** (ainda não feito → bloco) · **errado** (feito diferente da decisão/maqueta). Dados de demo diferentes (nome, minutos, cena de teste da sala) não contam.
- Rondas novas propostas: **U-AP1c · Cabeça certa** (cabeça do cartão e das páginas pela maqueta) · **U-DC23 · Acertos de pele DC** (herói, painel do guia, Mini, barra, conversa, gravador) · **U-DC24 · Corpo do cartão** (Sobre/Factos/blocos).

## 1. Cabeça do cartão (meio ecrã e ecrã inteiro) · folhas 01, 04, 05
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 1.1 | Fila da cabeça | ✕ · título sobre o caminho · botão do outro sítio · ⌄ (raiz) / ‹ (fora da raiz), uma fila | ✕ · pílula Screen\|Wall · ⌄/‹; caminho numa 2.ª fila | errado | NB-79..82, NB-89 rejeitado, MD-226, MD-284 | U-AP1c |
| 1.2 | Título na cabeça | nome da página, serif, 1 linha com «…» | não há título na cabeça | errado | NB-90, ap1_card_root | U-AP1c |
| 1.3 | Caminho | texto no acento sob o título, sem caixa; raiz «Home» | pílula branca com sombra própria, ao recuo do ✕ por baixo da fila (= a adaptação NB-89 rejeitada) | errado | NB-79, 81, 89 | U-AP1c |
| 1.4 | Separadores e «…» | `›` de texto junto às palavras; «…» numa pílula pequena cinzenta | chevrons-ícone com espaço largo; «…» texto solto | errado | NB-79, ap1b_head_R_* | U-AP1c |
| 1.5 | Botão do outro sítio | UM disco levantado (volume CTA) com o ícone do outro sítio | pílula segmentada «Screen · Wall» sem ícones | errado | MD-284, MD-278, MD-226 | U-AP1c |
| 1.6 | Ícone onWall | MD-285/334: seta 45° a entrar nos azulejos (os prints ainda mostram o glifo →\|) | sem ícone | não feito | MD-277, 285, 334 | U-MD2b |
| 1.7 | ✕ | disco claro de vidro com contorno, sempre | disco escuro cheio em U-AP1b 01/06a e U-DC22 2 (claro nos outros) | errado | CA-03, maqueta | U-AP1c |
| 1.8 | ⌄ na raiz, ‹ fora dela | disco claro | disco claro | igual | NB-69 | — |
| 1.9 | Faixa do topo | 0 → 100 % da cor do cartão até 12 pt abaixo dos botões | assim | igual | LY2-38, DC-292 | — |
| 1.10 | Página por trás dos botões (ecrã inteiro rolado) | nunca | «…ext» do botão Next à direita da pílula (U-DC22 3) | errado | LY2-32, LY2-41 | U-AP1c |
| 1.11 | Lista ao tocar no caminho / toque longo no ‹ | abre a lista | abre (07a, 07b) | igual | NB-70 | — |

## 2. Herói · folhas 04, 05
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 2.1 | Sobretítulo Premium | MAIÚSCULAS espaçadas «LISBON · C. 1500 TO 1755» | «Lisbon · c. 1500 to 1755» caixa normal | errado | DC-01, LY2 s01 | U-DC23 |
| 2.2 | Sobretítulo Playful | sobre a fita amarela | texto simples | não feito | LY2-30, LY2-42 | Estilos (fita) |
| 2.3 | Linha da categoria | ícone da categoria (coroa) + «Royal Government · Lost» | «Royal palace, lost in 1755» sem ícone (subtítulo) | errado | DC-01 | U-DC23 |
| 2.4 | Título Premium | serif, sem sombra | serif, sem sombra | igual | LY2-14/20 | — |
| 2.5 | Título Playful | letra arredondada negrita, peso médio | face mais pesada/«bolha», muito mais negra | errado | LY2 s01 Playful | U-DC23 |
| 2.6 | Linha de cima RA visível com o cartão a meio | a maqueta não a desenha | visível | igual (por decisão) | WP-115, WP-126 | — |
| 2.7 | Campo «Search or ask» | micro + filtros dentro | só filtros, sem micro | errado | DC-58, DC-68, LY2 s06/s11/s12 | U-DC23 (ecrã RA) |
| 2.8 | Herói com o painel a seguir (altura Half, cabeça a 96 pt) | assim | assim | igual | DC-125 | — |

## 3. Painel do guia no cartão (repouso) · folhas 06, 19
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 3.1 | Cabeça | Azu M + ▶ · «Tap and I'll show you …» sublinhado dourado · «N min · Azu, your guide» | igual | igual | DC-67, DC-290 | — |
| 3.2 | Rótulo «TRY ASKING» | sim | não (U-DC13 3; U-DC18 full_panel) | errado | LY2 s03, DC3 k01 | U-DC23 |
| 3.3 | «You're reading» no painel em repouso | não existe | existe (em caixa cinzenta no U-DC18) | errado | LY2 s03, DC-291 | U-DC23 |
| 3.4 | Perguntas sugeridas | 2 pílulas levantadas inteiras | 1 pílula; ou a 2.ª cortada «What happened in» | errado | DC-283, LY2-34 | U-DC23 |
| 3.5 | Frase da barra de perguntar (Premium) | «…or ask me anything and we'll chat» (cabe) | «Ask me anything» | errado | DC-58, DC-68, DC-104 | U-DC23 |
| 3.6 | Barra de perguntar levantada quase branca + micro | sim | sim | igual | DC-100, DC-163 | — |
| 3.7 | «SEE IT AS» logo a seguir ao painel | linha de filtros | não aparece nos prints | needs a capture (lugar com lentes) | DC-04 | U-DC23 |
| 3.8 | Cometa/luzes Live, ✦ Playful na cabeça do cometa | sim | sim | igual | DC-150..153 | — |

## 4. Corpo do cartão (ecrã inteiro) · folhas 05, 17, 19
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 4.1 | Rótulo de secção | «— ABOUT» traço e palavra na mesma linha | traço numa linha, «ABOUT» na de baixo | errado | CA-08, DC-11 | U-DC24 |
| 4.2 | Factos | «QUICK FACTS»: linhas rótulo ↔ valor serif com filete + «ITS LIFE» built · lost · today | «At a glance» (título serif) + grelha 2 colunas Category/Built, sem linha de vida | errado | DC-11, DC-12 | U-DC24 |
| 4.3 | «DID YOU KNOW?» + «Tap to reveal» | cartão | não visto | needs a capture | DC3 b01 | U-DC24 |
| 4.4 | Friso entre secções, cor da secção | sim | sim | igual | — | — |
| 4.5 | Fundo vidro folha (a parede atrás) | sim | sim | igual | DC-10 | — |
| 4.6 | Imagens nos blocos «Side by side» e «Condition» | imagens | anéis dourados vazios | errado | DC-11 | U-DC24 |
| 4.7 | Imagem do bloco História (prints U-DC20) | o desenho de 1662 | retângulo cinzento sem imagem | errado | f05_stories | U-DC24 |
| 4.8 | Bloco História: ações | «Watch» · «Tell it on the wall» + «Read the story ›» | só «Read the story · 4 min ›» | não feito | DC-98 (Histórias) | domínio Histórias |
| 4.9 | Bloco de imagem «The tiles, close up» | imagem à largura do bloco | imagem estreita ao centro, faixas creme dos lados | errado | MD-321, DC-11 | U-MD12 |
| 4.10 | Nome do marcador do mundo («Ribeira Pa…») através da folha | nunca | visível | errado | DC-C1 (aberto) | World container |

## 5. Barra de navegação do cartão · folhas 05, 15, 19
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 5.1 | Escolhido | disco no berço (afunda) | disco levantado que deforma a barra | igual (por decisão) | DC-118, LY2-15 | — |
| 5.2 | Ordem | Guide · About · Media · Animate · Stories · Games (LY-MD); Visit sai | Guide · About · Stories · Media · Games · Visit | não feito | MD-228 | U-MD15 (+ Animate U-MD9) |
| 5.3 | Item Guia | cara do Azu + ▶ + aro; ✦ com o Azu noutro sítio | assim | igual | LY2-01, DC-192 | — |
| 5.4 | Etiqueta do item aceso | «Guide» negrito no acento | cinzenta normal | errado | LY2 s01..s08 | U-DC23 |
| 5.5 | Cor dos ícones | cor da secção (Stories roxo, Media azul, Games vermelho, Visit roxo) | cinzento até ser escolhido | errado ⚠ | maqueta vs LY2-15 «a barra do Unity» | U-DC23 (pergunta 2) |
| 5.6 | Barra com o Mini do guia à vista | fica; o Mini por cima dela | sai | errado ⚠ | LY2 s07/s08, g6_final (LY2-09) vs DC-141 | U-DC23 (pergunta 3) |
| 5.7 | Barra só no ecrã inteiro | sim | sim | igual | WP-114 | — |

## 6. Botão Guia · Botão avatar · folhas 12, 13, 15
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 6.1 | ✦ da barra principal (Premium) | disco azul-marinho, ✦ branco, aro dourado, etiqueta «Guide» | disco creme, ✦ dourado, sem etiqueta | errado ⚠ | LY2 s11/s12 vs NB-56/58 | U-DC23 (pergunta 4) |
| 6.2 | ✦ Selecionado com o painel aberto | azul-marinho | azul-marinho | igual | DC-192 | — |
| 6.3 | Forma do dock (Explore · ✦ · You) | dock dividido | dock dividido | igual | NB-09, LY2-15 | — |
| 6.4 | Guia a flutuar no meio ecrã (cara 52, baixo-esquerda) | sim | sim | igual | DC-44 | — |
| 6.5 | Azu salta para a cabeça do painel; casa vazia | sim | sim | igual | DC-192 | — |

## 7. Conversa (painel a flutuar) · folha 07
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 7.1 | Cabeça a responder «Answering you…» + ❚❚ | sim | print mostra a cabeça de repouso | needs a capture (mesmo estado) | DC-291 | U-DC23 |
| 7.2 | «YOU'RE READING» + contexto | sim | sim | igual | DC-291 | — |
| 7.3 | Mensagens lisas (visitante acento, Azu surface-2) | sim | sim | igual | DC-285, DC-288 | — |
| 7.4 | Seguimentos | 2 pílulas de seguimento | 1 pílula que repete a pergunta já feita | errado | DC-41 | U-DC23 |
| 7.5 | Seguimentos vindos da resposta | do agente | — | não feito | DC-41 | M15 (Ask) |
| 7.6 | Frase da barra de perguntar | longa | curta | errado | DC-104 | U-DC23 |
| 7.7 | Barra por baixo da conversa | visível | a conversa desce até ao fundo, sem barra | errado | LY2 s04 | U-DC23 |

## 8. Gravador + véu vivo · folha 08
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 8.1 | Véu claro fosco, placas de vidro, dourado (sem vermelho fora do 🗑) | sim | sim | igual | DC-92, 99, 155 | — |
| 8.2 | Luz dourada atrás do Azu | bem visível | quase nenhuma | errado | DC-155 | U-DC23 |
| 8.3 | Borda esquerda do véu | alinhada com o painel | degrau a meia altura | errado | — | U-DC23 |
| 8.4 | Onda | alturas da voz | barras regulares | needs a capture (com voz) | DC-108 | — |

## 9. Mini na parede + painel por cima · folha 09
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 9.1 | Mini | ✕ · miniatura · título negrito + «Lisbon · c. 1500 to 1…» · cara/✦ · ⌃ | sem a 2.ª linha | errado | LY2 s06, DC3 r09 | U-DC23 |
| 9.2 | Cara do Mini = ✦ com o Azu no painel | sim | sim | igual | DC-192 | — |
| 9.3 | Rótulo «TRY ASKING» no painel sobre o Mini | não | sim | errado | LY2 s06 | U-DC23 |
| 9.4 | Frase da barra de perguntar | longa | curta | errado | DC-104 | U-DC23 |
| 9.5 | Sublinhado da cabeça | — | print de 10 dez anterior ao DC-290 | needs a capture | DC-290 | U-DC23 |

## 10. O guia lê um bloco · mostra um pormenor · zoom · folhas 10, 11, 17
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 10.1 | Barra dourada a 10 pt do bloco | sim | sim | igual | LY2-21, DC-221 | — |
| 10.2 | Leitura acesa no texto | sim | sim | igual | DC-175, DC-264 | — |
| 10.3 | «SHOWING YOU» Playful | MAIÚSCULAS | «Showing you» | errado | g6_final, LY2 s07 | U-DC23 |
| 10.4 | Aro do tempo da visita no Mini | arco de progresso visível | só o aro dourado | errado | DC-57 | U-DC23 |
| 10.5 | Cantos de câmara, ✕ do zoom 32 pt | sim | sim | igual | DC-173, 196, 295 | — |
| 10.6 | Azu sentado / de pé / Premium olha | sim | sim | igual | DC-194, 195, 268 | — |
| 10.7 | A mão navega | s10_hand | sem print | needs a capture | DC-179 | U-DC23 |

## 11. Ecrã principal · parede · lugar escolhido · oferta · lugar pobre · folhas 12, 13, 15, 16, 18
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 11.1 | Painel do ✦: rótulo «TRY ASKING» | não | sim | errado | LY2 s11 | U-DC23 |
| 11.2 | Painel do ✦: 3.ª pergunta | fora | espreita «(» na borda | errado | DC-283 | U-DC23 |
| 11.3 | Painel do ✦: frase da barra | longa | curta | errado | DC-104 | U-DC23 |
| 11.4 | Moldura na parede, Azu Premium em casa, Playful ao lado | sim | sim | igual | DC-197, 214 | — |
| 11.5 | Lugar escolhido: moldura à vista, seta na borda fora | sim | sim | igual | DC-272 | — |
| 11.6 | Oferta: «Not now» | texto simples em tinta | texto no acento azul | errado | DC-143 | U-DC23 |
| 11.7 | Oferta: bolha, ✦ Azu, pílula | sim | sim | igual | DC-48, 72 | — |
| 11.8 | Lugar pobre: cabeça «Ask me about …» | sim | sim | igual | DC-128 | — |
| 11.9 | Lugar pobre: perguntas genéricas + ecrã inteiro | p_full | só meio ecrã | needs a capture | DC-49 | U-DC23 |

## 12. Cabeças de página (fora da raiz) · folha 02
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 12.1 | Título | serif da app («The tiled pillars») | sans negrito («In pictures») | errado | ap1b_head_R_*, NB-90 | U-AP1c |
| 12.2 | Fila | ✕, título e caminho, ‹ numa fila de 48 pt, centrados | título encostado ao topo, ✕/‹ mais abaixo; cabeça ~2× mais alta | errado | ap1b_head_R_* | U-AP1c |
| 12.3 | Caminho (separadores, «…» em pílula) | como 1.4 | como 1.4 | errado | NB-79 | U-AP1c |
| 12.4 | Botão do outro sítio | sim | não | não feito | MD-278, 284, NB-90 | U-MD3b |
| 12.5 | Pé da página | barra de itens (Guia · miniaturas · «n of 12») | barra de irmãos («In pictures» + ícones) + cartão «Next» | não feito | MD-247, NB-91 | U-MD3b / U-MD6b |
| 12.6 | Página com título grande próprio (história): cabeça só com o caminho | sim | sim (04) | igual | NB-90 | — |

## 13. Lista «O teu caminho» · folha 03
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 13.1 | Painel cresce da cabeça, uma superfície, véu, Cancel fixo | sim | sim | igual | MD-540 | — |
| 13.2 | Linha «You are here» | face branca + acento à esquerda | face bege mais escura que o painel + acento | errado | MD-540 | U-AP1c |
| 13.3 | Linhas (miniatura, nome, tipo · de onde, «Where you started», «Azu showed you») | sim | sim | igual | NB-92, 93 | — |
| 13.4 | Palavras PT | «O teu caminho · n páginas», «Estás aqui», «Cancelar» | assim | igual | NB-93 | — |

## 14. Média (páginas) · folha 21
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 14.1 | Galeria (Grid ‖ Timeline + Field-botão, mosaico, áudio largo) | ly_gal_* | página antiga do bloco «In pictures» (carrossel + pontos) | não feito | MD-247, 248, 264, 282, 283 | U-MD3b, U-MD4b |
| 14.2 | Página do item (moldura + aba de botões + painel + barra de itens) | ly_is_* | não há | não feito | MD-229, 247, 251, 281, 286 | U-MD6b, U-MD7b, U-MD8b |
| 14.3 | Cabeça da doca fina | m16_head | não há | não feito | MD-264, 266, 267 | U-MD3b |
| 14.4 | Página «Pictures come next» com linhas «not built yet» | — | existe (Card/Story media_page_light) | errado (marcador de obra à vista) | — | U-MD3b |
| 14.5 | Subtítulo tipo · data → 1.ª linha do painel do item | sim | — | não feito | MD-554 | U-MD6b |

## 15. Formatos (telemóvel deitado, tablet)
| # | elemento | maqueta | Unity | classe | decisão | bloco |
|---|---|---|---|---|---|---|
| 15.1 | Folha lateral + carril deitado | ly2 *_pl/_tl | folha de baixo baixa | não feito | LY2-43, LY-09, 22, 25 | Formatos |
| 15.2 | Letra do tablet, herói máx. | — | — | não feito | LY-20, 24 | Formatos |
| 15.3 | Comparação visual dos formatos | ly2 *_pl/_tl/_tp | Formats/, U-DC22 *_phoneland/_tablet | needs a capture (não auditado aqui) | LY2-09 | U-DC23 |

## Contagens
- 99 linhas: errado **44** · não feito **13** · igual **34** · needs a capture **8**.
- ⚠ = a maqueta contradiz uma decisão escrita: 5.5, 5.6, 6.1 (perguntas abaixo).

## Lista de correções por ronda (nada se perde)
1. **U-AP1c · Cabeça certa** (Opus, a seguir): 1.1–1.5, 1.7, 1.10, 12.1–12.3, 13.2. Uma só cabeça (`PageTopBar`) para o cartão e as páginas: ✕ · título · caminho · disco do outro sítio · ⌄/‹; tira a pílula Screen|Wall e a pílula do caminho (`CardFlowHeader.Path`). O disco usa o ícone atual até ao U-MD2b.
2. **U-DC23 · Acertos de pele DC** (Opus): 2.1, 2.3, 2.5, 2.7, 3.2–3.5, 5.4–5.6, 6.1, 7.4, 7.6, 7.7, 8.2, 8.3, 9.1, 9.3, 9.4, 10.3, 10.4, 11.1–11.3, 11.6 + as capturas 3.7, 7.1, 8.4, 9.5, 10.7, 11.9, 15.3.
3. **U-DC24 · Corpo do cartão** (Opus): 4.1, 4.2, 4.3 (captura), 4.6, 4.7.
4. Blocos existentes: 1.6 → U-MD2b · 12.4, 12.5, 14.1, 14.3, 14.4 → U-MD3b · 14.2, 14.5, 12.5 → U-MD6b/7b/8b · 4.9 → U-MD12 · 5.2 → U-MD15 (+ U-MD9) · 2.2 → Estilos (fita) · 4.8 → Histórias · 7.5 → M15 · 4.10 → World container (DC-C1) · 15.1, 15.2 → Formatos.

## Perguntas ao dev (com recomendação)
1. Cabeça no meio ecrã: a maqueta AP1 só tem o ecrã inteiro. Rec.: a mesma fila (título + «Home» por cima do herói, que repete o nome) — ou só o caminho sem título no meio ecrã? Precisa de um print da maqueta antes do U-AP1c.
2. Cores dos ícones da barra do cartão (5.5): a maqueta pinta cada secção; LY2-15 diz «a barra do Unity». Rec.: seguir a maqueta (cores por secção).
3. Barra com o Mini do guia (5.6): DC-141 tira-a, a LY2 mantém-na. Rec.: a LY2 (mais recente, LY2-09).
4. ✦ da barra principal (6.1): NB-56/58 (✦ dourado no disco creme) vs LY2 s11/s12 (disco azul-marinho, ✦ branco, etiqueta «Guide»). Rec.: a LY2.
