# App tab · valores do tema
Só números: que aspeto têm e onde se usam está em `_app-tab.md`. Tirado por script da página que desenha os prints (`design_review/kit_types.html`, `CFG_D`), por isso o que se vê é isto. Mudou um valor → muda-se lá, e este ficheiro volta a ser tirado.
As linhas de nível 2 depois de `--ts-glint-line` foram lidas (U-CL-KIT-U2) do CSS do ecrã de ensaio na mesma página: halo e anéis l. 30-46 e 307-311, linha de luz l. 304-306, divisória l. 311, halo de estado l. 198-199, pincel `brushPath` l. 748-756 e `handsDemo` l. 825-829; as tintas do pincel e a tinta 2 da divisória vêm de `at1/v12/v12_tokens.js` (`--ts-outline`, `--ts-nested-line`, `--ts-ink-2`). «—» = o look não usa o token.
KIT-FIX (19 Dec): os valores das palavras do developer nesse dia (forma do pincel, base n1, vidro das barras, barra de topo) foram escolhidos nas folhas de opções do Unity; `kit_types.html` não foi atualizado.

## Superfícies (nível 1) e linhas (nível 2)
| Token | Nível | O que é | Premium claro | Premium escuro | Playful claro | Playful escuro |
|---|---|---|---|---|---|---|
| `--ts-surf-glass-tint` | 1 | o vidro único (ONE GLASS, 21 Dec): a cor de todas as faces (barras, pesquisa, painéis, placas, poços, discos, fichas); célula `glass` = esta cor a `--ts-surf-glass-a` | `rgb(244,240,232)` | `rgb(0,0,0)` | `rgb(244,240,232)` | `rgb(2,4,20)` |
| `--ts-surf-glass-a` | 1 | o vidro único: a opacidade de todas as faces, uma por look; nenhum passo nem componente tem a sua (21 Dec, por look: o mais transparente em que todo o texto lê, contraste de leitura por palavra: PL .70, PD .88, PlL .60, PlD .88; 29 Dec, decisão dele: o valor que o TsTextPanel mostra, visto no painel de texto sobre a parede, looks escuros +0.02 → .74 / .69 / .64 / .75, decisão A dele) | `0.74` | `0.69` | `0.64` | `0.75` |
| `--ts-surf-glass-chrome` | 1 | o vidro das barras e painéis sobre conteúdo: o passo somado a `--ts-surf-glass-a` (máx. 1), um papel do kit (`TsSurface.ChromeClass`: barra de topo, barra de navegação, painéis sobre conteúdo), nunca de uma página; sobre a câmara ou o mundo o vidro fica como está (decisão dele 30 Dec 01h: c, sem desfoque) | `0.25` | `0.25` | `0.25` | `0.25` |
| `--ts-surf-glass-blur` | 1 | o vidro único: o desfoque; 0 = a parede nítida por trás (D, 21 Dec: o desfoque quebra o «câmara por trás») | `0px` | `0px` | `0px` | `0px` |
| `--ts-surf-glass-solid` | 1 | vidro opaco (célula `solid` = a cor do vidro sem transparência): só nos usos listados em `_app-tab.md` | `solid` | `solid` | `solid` | `solid` |
| `--ts-surf-photo-plate` | 1 | a placa sobre fotografia (etiquetas dos mosaicos e miniaturas, legenda sobre a imagem): a cor do vidro, opaca, para o texto ler sobre qualquer foto | `solid` | `solid` | `solid` | `solid` |
| `--ts-surf-gradient` | 1 | branco no topo da face (0 → 70 %) | `.30` | `.04` | `.30` | `.04` |
| `--ts-surf-saturate` | 1 | saturação do desfoque | `1.5` | `1.3` | `1.5` | `1.3` |
| `--ts-surf-raised-relief` | 1 | relevo: luz em cima, sombra em baixo (dentro) | `inset 0 1.5px 0 rgba(255,255,255,.85), inset 0 -1.5px 0 rgba(20,17,13,.10)` | `inset 0 1.5px 0 rgba(255,255,255,.26), inset 0 -1.5px 0 rgba(0,0,0,.35)` | `inset 0 1.5px 0 rgba(255,255,255,.85), inset 0 -1.5px 0 rgba(20,17,13,.10)` | `inset 0 1.5px 0 rgba(214,226,255,.40), inset 0 -1.5px 0 rgba(0,0,0,.35)` |
| `--ts-surf-raised-n1-shadow` | 1 | sombra n1 | `0 0 0 .75px rgba(20,17,13,.14), 0 14px 26px -12px rgba(20,17,13,.42)` | `0 0 0 1px rgba(0,0,0,.45), 0 14px 26px -10px rgba(0,0,0,.65)` | `0 0 0 .75px rgba(20,17,13,.14), 0 14px 26px -12px rgba(20,17,13,.42)` | `0 6px 14px -4px rgba(0,0,0,.55)` |
| `--ts-surf-raised-n2-shadow` | 1 | sombra n2 | `0 0 0 .75px rgba(20,17,13,.12), 0 10px 18px -8px rgba(20,17,13,.36)` | `0 0 0 1px rgba(0,0,0,.5), 0 12px 22px -8px rgba(0,0,0,.7)` | `0 0 0 .75px rgba(20,17,13,.12), 0 10px 18px -8px rgba(20,17,13,.36)` | `0 12px 22px -8px rgba(0,0,0,.7)` |
| `--ts-surf-raised-n3-shadow` | 1 | sombra n3 e discos | `0 0 0 .75px rgba(20,17,13,.12), 0 3px 6px -1px rgba(20,17,13,.30)` | `0 4px 8px -2px rgba(0,0,0,.75)` | `0 0 0 .75px rgba(20,17,13,.12), 0 3px 6px -1px rgba(20,17,13,.30)` | `0 4px 8px -2px rgba(0,0,0,.75)` |
| `--ts-surf-sunk-shadow-y` | 1 | sombra interior: deslocamento | `9px` | `9px` | `9px` | `9px` |
| `--ts-surf-sunk-shadow-blur` | 1 | sombra interior: desfoque (spread −3 px) | `12px` | `12px` | `12px` | `12px` |
| `--ts-surf-sunk-shadow` | 1 | sombra interior: cor | `rgba(20,17,13,.40)` | `rgba(0,0,0,.95)` | `rgba(20,17,13,.40)` | `rgba(0,0,0,.85)` |
| `--ts-surf-sunk-edge` | 1 | aresta de cima (1,5 px) | `rgba(20,17,13,.42)` | `rgba(0,0,0,.95)` | `rgba(20,17,13,.42)` | `rgba(0,0,0,.85)` |
| `--ts-surf-sunk-ring` | 1 | anel interior 0,75 px | `rgba(20,17,13,.16)` | `rgba(0,0,0,.5)` | `rgba(20,17,13,.16)` | `rgba(0,0,0,.4)` |
| `--ts-surf-sunk-lip` | 1 | lábio de baixo (2 px, dentro) | `rgba(255,255,255,.90)` | `rgba(255,255,255,.36)` | `rgba(255,255,255,.90)` | `rgba(214,226,255,.45)` |
| `--ts-surf-sunk-lip-out` | 1 | lábio de baixo (1,5 px, fora) | `rgba(255,255,255,.70)` | `rgba(255,255,255,.18)` | `rgba(255,255,255,.70)` | `rgba(214,226,255,.22)` |
| `--ts-surf-tone-inverse` | 1 | tom invertido (aviso, b4): a tinta do vidro único no tom do modo contrário; célula `inverse` = a cor do vidro do outro modo, opaca; a face é esta tinta a `--ts-surf-glass-a` deste look (SurfaceRule.TryGlass; U-KIT-ONE-LOOK, 29 Dec: a opacidade só no seu token; tinta `--ts-system-ink`) | `inverse` | `inverse` | `inverse` | `inverse` |
| `--ts-surf-disabled-alpha` | 1 | elemento desativado: tudo a esta opacidade (kit_types §2 «desativado») | `0.42` | `0.42` | `0.42` | `0.42` |
| `--ts-line-outline` | 2 | contorno normal (1,5 px, luz em cima → sombra em baixo) | `linear-gradient(180deg, #fff 0%, rgba(255,255,255,.55) 35%, rgba(20,17,13,.38) 100%)` | `linear-gradient(180deg, rgba(255,255,255,.60) 0%, rgba(255,255,255,.12) 40%, rgba(0,0,0,.55) 100%)` | `linear-gradient(180deg, #fff 0%, rgba(255,255,255,.55) 35%, rgba(20,17,13,.38) 100%)` | `linear-gradient(180deg, rgba(214,226,255,.70) 0%, rgba(214,226,255,.14) 40%, rgba(0,0,0,.5) 100%)` |
| `--ts-line-outline-fine` | 2 | contorno fino (1 px; n2, n3) | `linear-gradient(180deg, rgba(255,255,255,.95), rgba(20,17,13,.26))` | `linear-gradient(180deg, rgba(255,255,255,.45), rgba(0,0,0,.4))` | `linear-gradient(180deg, rgba(255,255,255,.95), rgba(20,17,13,.26))` | `linear-gradient(180deg, rgba(214,226,255,.5), rgba(0,0,0,.4))` |
| `--ts-glint-line` | 2 | linha de luz (esvanece nos cantos: 0 → 22 % → 78 % → 0) | `#fff` | `rgba(255,255,255,.80)` | `#fff` | `rgba(214,226,255,.85)` |
| `--ts-line-outline-width` | 2 | largura do contorno normal (n1) | `1.5px` | `1.5px` | `1.5px` | `1.5px` |
| `--ts-line-outline-fine-width` | 2 | largura do contorno fino (n2, n3) | `1px` | `1px` | `1px` | `1px` |
| `--ts-line-outline-cta` | 2 | contorno CTA (dourado, 2 px; no Playful o pincel CTA pinta-se com este gradiente, U-ICONS-PLAYFUL-B) | `linear-gradient(180deg, #FFF1C8 0%, #F2B544 45%, #B8802C 100%)` | `linear-gradient(180deg, #FFF1C8 0%, #F2B544 45%, #B8802C 100%)` | `linear-gradient(180deg, #FFF1C8 0%, #F2B544 45%, #B8802C 100%)` | `linear-gradient(180deg, #FFF1C8 0%, #F2B544 45%, #B8802C 100%)` |
| `--ts-line-outline-cta-width` | 2 | largura do contorno CTA | `2px` | `2px` | `2px` | `2px` |
| `--ts-line-outline-chosen-width` | 2 | anel do escolhido, por fora (cor = acento) | `2.5px` | `2.5px` | `2.5px` | `2.5px` |
| `--ts-line-outline-chosen-gap` | 2 | ponto escolhido: folga da cor da face n3 antes do anel de acento (anel até 4 px) | `2px` | `2px` | `2px` | `2px` |
| `--ts-line-outline-path-width` | 2 | anel do caminho: disco vazio no dourado da tinta (`--ts-gold-ink`), por dentro (l. 356) | `1.25px` | `1.25px` | `1.25px` | `1.25px` |
| `--ts-glint-line-width` | 2 | linha de luz: altura | `1.5px` | `1.5px` | `1.5px` | `1.5px` |
| `--ts-glint-line-y` | 2 | linha de luz: distância ao topo | `2.5px` | `2.5px` | `2.5px` | `2.5px` |
| `--ts-glint-line-inset` | 2 | linha de luz: margem de cada lado (parte da largura) | `0.09` | `0.09` | `0.09` | `0.09` |
| `--ts-glint-fade` | 2 | linha de luz: esvanecer (posição, opacidade) | `0 0, 0.22 1, 0.78 1, 1 0` | `0 0, 0.22 1, 0.78 1, 1 0` | `0 0, 0.22 1, 0.78 1, 1 0` | `0 0, 0.22 1, 0.78 1, 1 0` |
| `--ts-glint-arc-width` | 2 | luz do disco: arco às 10 h, espessura | `1.6px` | `1.6px` | `1.6px` | `1.6px` |
| `--ts-glint-arc-x` | 2 | luz do disco: início do arco (parte da largura) | `0.18` | `0.18` | `0.18` | `0.18` |
| `--ts-glint-arc-y` | 2 | luz do disco: topo do arco (parte da altura) | `0.12` | `0.12` | `0.12` | `0.12` |
| `--ts-glint-arc-w` | 2 | luz do disco: largura do arco (parte da largura) | `0.34` | `0.34` | `0.34` | `0.34` |
| `--ts-glint-arc-h` | 2 | luz do disco: altura do arco (parte da altura) | `0.30` | `0.30` | `0.30` | `0.30` |
| `--ts-glint-arc-turn` | 2 | luz do disco: rotação (graus) | `-12` | `-12` | `-12` | `-12` |
| `--ts-glint-arc-alpha` | 2 | luz do disco: opacidade | `0.9` | `0.9` | `0.9` | `0.9` |
| `--ts-halo-cta` | 2 | halo CTA: aro escuro 0,75 px + brilho dourado (só CTA) | `0 0 0 .75px rgba(20,17,13,.18), 0 0 14px 1px rgba(242,181,68,.42)` | `0 0 0 .75px rgba(20,17,13,.18), 0 0 14px 1px rgba(242,181,68,.30)` | `0 0 0 .75px rgba(20,17,13,.18), 0 0 14px 1px rgba(242,181,68,.42)` | `0 0 0 .75px rgba(20,17,13,.18), 0 0 14px 1px rgba(240,178,72,.32)` |
| `--ts-halo-point` | 2 | halo do ponto do caminho (anel dourado 2,5 px + brilho; o 1755 da linha do tempo) | `0 0 0 2.5px #F2B544, 0 0 10px 2px rgba(242,181,68,.55)` | `0 0 0 2.5px #F2B544, 0 0 10px 2px rgba(242,181,68,.55)` | `0 0 0 2.5px #F2B544, 0 0 10px 2px rgba(242,181,68,.55)` | `0 0 0 2.5px #F2B544, 0 0 10px 2px rgba(242,181,68,.55)` |
| `--ts-halo-state` | 2 | halo de estado: cor (aviso; o estado do aviso dá a sua) | `#F0894A` | `#F0894A` | `#F0894A` | `#F0894A` |
| `--ts-halo-state-line` | 2 | halo de estado: linha de luz em baixo, altura | `2px` | `2px` | `2px` | `2px` |
| `--ts-halo-state-inset` | 2 | halo de estado: margem da linha (parte da largura; branco ao meio) | `0.14` | `0.14` | `0.14` | `0.14` |
| `--ts-halo-state-glow` | 2 | halo de estado: brilho da linha (desfoque) | `10px` | `10px` | `10px` | `10px` |
| `--ts-halo-state-pool` | 2 | halo de estado: poça de luz por baixo, altura | `26px` | `26px` | `26px` | `26px` |
| `--ts-halo-state-pool-drop` | 2 | halo de estado: a poça desce além da face | `16px` | `16px` | `16px` | `16px` |
| `--ts-halo-state-pool-inset` | 2 | halo de estado: margem da poça (parte da largura) | `0.08` | `0.08` | `0.08` | `0.08` |
| `--ts-halo-state-pool-alpha` | 2 | halo de estado: opacidade da poça | `0.55` | `0.55` | `0.55` | `0.55` |
| `--ts-divider` | 2 | divisória (linha do tempo, régua): cor = tinta 2 a 30 % | `rgba(61,54,45,.30)` | `rgba(217,209,195,.30)` | `rgba(61,54,45,.30)` | `rgba(220,214,245,.30)` |
| `--ts-divider-width` | 2 | divisória: espessura | `2px` | `2px` | `2px` | `2px` |
| `--ts-line-light` | 2 | linha de luz (separador nível 2, `TsDivider light`; a linha por omissão entre barras, opção B, U-KIT-SEP-1; alfas medidos no 2b de separators.jpg e compensados para a mistura linear do Unity): a linha | `rgba(61,54,45,.55)` | `rgba(255,255,255,.25)` | `rgba(61,54,45,.55)` | `rgba(214,226,255,.28)` |
| `--ts-line-light-glow` | 2 | linha de luz: o brilho à volta | `rgba(255,255,255,.90)` | `rgba(255,255,255,.045)` | `rgba(255,255,255,.90)` | `rgba(214,226,255,.05)` |
| `--ts-line-light-width` | 2 | linha de luz: espessura da linha | `1px` | `1px` | `1px` | `1px` |
| `--ts-line-light-glow-width` | 2 | linha de luz: altura do brilho | `10px` | `10px` | `10px` | `10px` |
| `--ts-line-light-fade` | 2 | linha de luz: forte ao centro, some nas pontas (posição, opacidade) | `0 0, 0.5 1, 1 0` | `0 0, 0.5 1, 1 0` | `0 0, 0.5 1, 1 0` | `0 0, 0.5 1, 1 0` |
| `--ts-line-light-fine` | 2 | linha de luz fina (`Fine`; a costura da barra de topo com filtros, opção A escolhida 23 Dez, U-KIT-TOPBAR): a linha | `rgba(61,54,45,.21)` | `rgba(255,255,255,.27)` | `rgba(61,54,45,.21)` | `rgba(214,226,255,.30)` |
| `--ts-line-light-fine-glow` | 2 | linha de luz fina: o brilho | `rgba(255,255,255,.54)` | `rgba(255,255,255,.108)` | `rgba(255,255,255,.54)` | `rgba(214,226,255,.12)` |
| `--ts-line-light-fine-glow-width` | 2 | linha de luz fina: altura do brilho | `6px` | `6px` | `6px` | `6px` |
| `--ts-line-symbol-size` | 2 | separador nível 3 (linha com símbolo, 3a): tamanho do símbolo ao centro | `20px` | `20px` | `20px` | `20px` |
| `--ts-line-symbol-gap` | 2 | linha com símbolo: espaço entre o símbolo e cada braço | `10px` | `10px` | `10px` | `10px` |
| `--ts-line-symbol-arm-width` | 2 | linha com símbolo: espessura dos braços | `1px` | `1px` | `1px` | `1px` |
| `--ts-line-symbol-arm-alpha` | 2 | linha com símbolo: opacidade dos braços (na cor da família) | `0.6` | `0.6` | `0.6` | `0.6` |
| `--ts-line-tiles-size` | 2 | separador nível 4 (linha de azulejos, 4a): lado de cada azulejo | `22px` | `22px` | `22px` | `22px` |
| `--ts-line-tiles-joint` | 2 | linha de azulejos: junta entre azulejos | `1px` | `1px` | `1px` | `1px` |
| `--ts-line-tiles-strip` | 2 | linha de azulejos com imagem própria (Divider Image do cartão): altura da faixa | `24px` | `24px` | `24px` | `24px` |
| `--ts-line-tiles-reveal-time` | 2 | linha de azulejos: segundos do revelar quando ninguém dá o scroll (demo, elemento) | `1.2` | `1.2` | `1.2` | `1.2` |
| `--ts-line-tiles-drift-speed` | 2 | linha de azulejos: deriva (só mosaico e imagem), pontos por segundo | `10` | `10` | `10` | `10` |
| `--ts-line-flourish-height` | 2 | separador nível 5 (linha importante, volutas + azulejo, 5a): altura | `34px` | `34px` | `34px` | `34px` |
| `--ts-line-flourish-stroke` | 2 | linha importante: espessura do traço | `1.6px` | `1.6px` | `1.6px` | `1.6px` |
| `--ts-line-flourish-symbol` | 2 | linha importante: tamanho do símbolo ao centro | `20px` | `20px` | `20px` | `20px` |
| `--ts-line-flourish-wobble` | 2 | linha importante: tremor do traço à mão (Playful), em pontos | `0` | `0` | `0.8` | `0.8` |
| `--ts-line-flourish-draw-time` | 2 | linha importante: segundos do desenhar-se ao entrar | `1.6` | `1.6` | `1.6` | `1.6` |
| `--ts-line-dash` | 2 | linha tracejada sobre uma imagem (arco da demo) | `rgba(255,255,255,.92)` | `rgba(255,255,255,.92)` | `rgba(255,255,255,.92)` | `rgba(255,255,255,.92)` |
| `--ts-line-axis-z` | 2 | eixo z das setas de mover (H6): azul vivo em todos os looks, a frente viva e a de trás fantasma (`--ts-cmp-gizmo-back-alpha`; U-KIT-HELPERS-2) | `rgb(29,94,214)` | `rgb(122,168,255)` | `rgb(29,94,214)` | `rgb(147,181,238)` |
| `--ts-hand-ink` | 2 | pincel: tinta | — | — | `rgb(27,20,70)` | `rgb(255,248,236)` |
| `--ts-hand-ink-fine` | 2 | pincel: tinta fina (n3, afundado, disco leve) | — | — | `rgba(27,20,70,.35)` | `rgba(214,226,255,.45)` |
| `--ts-hand-normal` | 2 | pincel normal | — | — | `1.6px` | `1.6px` |
| `--ts-hand-small` | 2 | pincel normal em faces com menos de 60 px | — | — | `1.4px` | `1.4px` |
| `--ts-hand-fine` | 2 | pincel fino (n3, afundado, disco leve) | — | — | `1.1px` | `1.1px` |
| `--ts-hand-cta` | 2 | pincel CTA | — | — | `2.2px` | `2.2px` |
| `--ts-hand-wobble` | 2 | pincel: ondulação (3, 8, 19 por volta; menos em faces pequenas) | — | — | `1.1px` | `1.1px` |
| `--ts-hand-width-slow` | 2 | pincel: variação lenta da largura (2 por volta) | — | — | `0.42` | `0.42` |
| `--ts-hand-width-fast` | 2 | pincel: variação rápida da largura (11 por volta) | — | — | `0.22` | `0.22` |
| `--ts-hand-taper` | 2 | pincel: pontas afiladas, passos | — | — | `9` | `9` |
| `--ts-hand-taper-floor` | 2 | pincel: largura na ponta (parte da base) | — | — | `0.12` | `0.12` |
| `--ts-hand-step` | 2 | pincel: passo ao longo da linha | — | — | `2px` | `2px` |
| `--ts-hand-overshoot` | 2 | pincel: excesso no fecho | — | — | `10px` | `10px` |
| `--ts-hand-overshoot-drift` | 2 | pincel: o excesso afasta-se da linha até | — | — | `2.4px` | `2.4px` |
| `--ts-hand-soft` | 2 | pincel: bordo suave (desfoque) | — | — | `0.25px` | `0.25px` |
| `--ts-hand-shape-wobble` | 2 | pincel: a forma ondula (contorno, face, vidro e luz juntos; ondas lentas; metade em faces pequenas) | — | — | `2.5px` | `2.5px` |
| `--ts-hand-shape-waves` | 2 | pincel: ondas da forma por volta (mais uma fraca de 2 × + 1) | — | — | `2` | `2` |
| `--ts-hand-corner-jitter` | 2 | pincel: cantos desiguais (parte do raio) | — | — | `0.25` | `0.25` |


## Escolhas (nível 3)
Cada elemento só escolhe uma superfície (profundidade · passo · tom) e marcas de linha (`+cta`, `+chosen`, `+bare`, `+path`); nenhum valor (AT-272). Passo `auto` = o do sítio onde assenta. Lido do §2 de `kit_types.html` (tabela dos estados do disco e dos elementos).
| Token | Nível | O que é | Premium claro | Premium escuro | Playful claro | Playful escuro |
|---|---|---|---|---|---|---|
| `--ts-el-disc-normal` | 3 | disco normal | `raised n2` | `raised n2` | `raised n2` | `raised n2` |
| `--ts-el-disc-light` | 3 | disco leve (sem contorno, ícone bold) | `raised light` | `raised light` | `raised light` | `raised light` |
| `--ts-el-disc-coloured` | 3 | disco colorido (ícone e rótulo na cor do grupo) | `raised n2` | `raised n2` | `raised n2` | `raised n2` |
| `--ts-el-disc-chosen` | 3 | disco Escolhido (acento, ou a cor do grupo) | `raised n2 chosen` | `raised n2 chosen` | `raised n2 chosen` | `raised n2 chosen` |
| `--ts-el-disc-cta` | 3 | disco CTA | `raised n2 +cta` | `raised n2 +cta` | `raised n2 +cta` | `raised n2 +cta` |
| `--ts-el-disc-cta-chosen` | 3 | disco CTA + Escolhido (✦ do Guia aberto) | `raised n2 chosen +cta` | `raised n2 chosen +cta` | `raised n2 chosen +cta` | `raised n2 chosen +cta` |
| `--ts-el-disc-path` | 3 | disco do caminho (seta da borda): a face escolhida no dourado da parede (matiz path), ícone escuro, sem contorno Playful | `raised n2 chosen` | `raised n2 chosen` | `raised n2 chosen` | `raised n2 chosen` |
| `--ts-el-chevron-accent` | 3 | chevron de uma linha de acento (ícone de acento) | `raised light` | `raised light` | `raised light` | `raised light` |
| `--ts-el-chevron-cta` | 3 | chevron de uma linha dourada (disco transparente, anel e ícone dourados) | `raised light +path` | `raised light +path` | `raised light +path` | `raised light +path` |
| `--ts-el-button-main` | 3 | botão principal | `raised auto chosen` | `raised auto chosen` | `raised auto chosen` | `raised auto chosen` |
| `--ts-el-button-glass` | 3 | botão vidro | `raised n2` | `raised n2` | `raised n2` | `raised n2` |
| `--ts-el-button-tonal` | 3 | botão tonal (face opaca) | `raised n3` | `raised n3` | `raised n3` | `raised n3` |
| `--ts-el-button-positive` | 3 | botão positivo (verde) | `raised auto chosen` | `raised auto chosen` | `raised auto chosen` | `raised auto chosen` |
| `--ts-el-chip` | 3 | ficha | `raised n2` | `raised n2` | `raised n2` | `raised n2` |
| `--ts-el-chip-on` | 3 | ficha ligada (+ ✓) | `raised n2 chosen` | `raised n2 chosen` | `raised n2 chosen` | `raised n2 chosen` |
| `--ts-el-field-button` | 3 | campo-botão («All · 12»; aberto = anel escolhido) | `raised n2` | `raised n2` | `raised n2` | `raised n2` |
| `--ts-el-field-content` | 3 | campo dentro de um painel | `sunk` | `sunk` | `sunk` | `sunk` |
| `--ts-el-segmented-well` | 3 | segmentado: poço | `sunk` | `sunk` | `sunk` | `sunk` |
| `--ts-el-switch-track` | 3 | interruptor: trilho desligado | `sunk` | `sunk` | `sunk` | `sunk` |
| `--ts-el-switch-on` | 3 | interruptor: trilho ligado | `sunk chosen` | `sunk chosen` | `sunk chosen` | `sunk chosen` |
| `--ts-el-switch-knob` | 3 | interruptor: botão | `raised n3` | `raised n3` | `raised n3` | `raised n3` |
| `--ts-el-slider-track` | 3 | deslizador: trilho | `sunk` | `sunk` | `sunk` | `sunk` |
| `--ts-el-slider-fill` | 3 | deslizador: parte cheia | `flat chosen` | `flat chosen` | `flat chosen` | `flat chosen` |
| `--ts-el-slider-knob` | 3 | deslizador: botão | `raised n3` | `raised n3` | `raised n3` | `raised n3` |
| `--ts-el-azu` | 3 | Azu (disco do Guia) | `raised n2 +cta` | `raised n2 +cta` | `raised n2 +cta` | `raised n2 +cta` |
| `--ts-el-dot` | 3 | ponto (estado · tempo) | `raised n3 +bare` | `raised n3 +bare` | `raised n3 +bare` | `raised n3 +bare` |
| `--ts-el-status-disc` | 3 | disco de estado (aviso: a cor do estado, o ícone em tinta clara) | `raised n2 chosen` | `raised n2 chosen` | `raised n2 chosen` | `raised n2 chosen` |
| `--ts-el-period-key` | 3 | tecla de período | `raised n3` | `raised n3` | `raised n3` | `raised n3` |
| `--ts-el-period-key-on` | 3 | tecla de período escolhida | `raised n3 +chosen` | `raised n3 +chosen` | `raised n3 +chosen` | `raised n3 +chosen` |
| `--ts-el-badge` | 3 | selo | `raised n3 chosen` | `raised n3 chosen` | `raised n3 chosen` | `raised n3 chosen` |
| `--ts-el-progress-track` | 3 | progresso: poço | `sunk` | `sunk` | `sunk` | `sunk` |
| `--ts-el-progress-fill` | 3 | progresso: parte cheia | `flat chosen` | `flat chosen` | `flat chosen` | `flat chosen` |
| `--ts-el-segmented-key` | 3 | segmentado: tecla escolhida dentro do poço = cor de destaque cheia com a sua tinta (`--ts-on-accent`), nos 4 looks (decisão dele 30 Dec 00h: «escolhido no poço» opção 3; o Playful já o fazia, + ✓) | `raised n3 chosen` | `raised n3 chosen` | `raised n3 chosen` | `raised n3 chosen` |

## Escolhas (nível 4)
Cada parte de uma barra ou linha escolhe uma superfície do nível 1 (com as linhas do nível 2); os elementos dentro dela usam as escolhas do nível 3 (KIT-U4A; avisos, Guia e peças pequenas: KIT-U4B).

| Token | Nível | O que é | Premium claro | Premium escuro | Playful claro | Playful escuro |
|---|---|---|---|---|---|---|
| `--ts-cmp-divider-symbol` | 4 | separadores (U-KIT-SEP-1): o símbolo dos níveis 3 e 5 (um nome de `TsIcons.Symbols`) | `azulejo` | `azulejo` | `azulejo` | `azulejo` |
| `--ts-cmp-divider-arms` | 4 | separadores: os braços do nível 3 (`fade` esvanecem nas pontas, 3a · `solid`) | `fade` | `fade` | `fade` | `fade` |
| `--ts-cmp-divider-pattern` | 4 | separadores: o padrão do nível 4 (`tile-row` 4a · `mosaic` 4d · `mosaic-fine` 4c) | `tile-row` | `tile-row` | `tile-row` | `tile-row` |
| `--ts-cmp-divider-tiles-motion` | 4 | separadores: o movimento do nível 4 (`reveal` com o scroll · `still` · `drift`, só no mosaico) | `reveal` | `reveal` | `reveal` | `reveal` |
| `--ts-cmp-divider-flourish-motion` | 4 | separadores: o movimento do nível 5 (`draw` desenha-se ao entrar · `still`) | `draw` | `draw` | `draw` | `draw` |
| `--ts-cmp-navbar-body` | 4 | corpo das barras de navegação (principal e do cartão), ao longo do berço | `raised n1` | `raised n1` | `raised n1` | `raised n1` |
| `--ts-cmp-filters-body` | 4 | painel de filtros: corpo («— Media») | `raised n1` | `raised n1` | `raised n1` | `raised n1` |
| `--ts-cmp-filters-inner` | 4 | painel de filtros: caixa de dentro (segmentado, tipos, períodos, ordem); no escuro um plano sobre o vidro preto da base, que fica à vista (KIT-FIX) | `raised auto` | `flat` | `raised auto` | `flat` |
| `--ts-cmp-page-panel` | 4 | painel de página sobre a parede (item da Media: placa e painel; U-CL-PROP-MEDIA): vidro n1 com desfoque, a parede vê-se; texto ≥ 5:1 pelo desfoque e tinta, não pela opacidade | `raised n1` | `raised n1` | `raised n1` | `raised n1` |
| `--ts-cmp-subrow-body` | 4 | sub-row: corpo | `raised n1` | `raised n1` | `raised n1` | `raised n1` |
| `--ts-cmp-subrow-well` | 4 | sub-row e filtros: poço dos períodos | `sunk` | `sunk` | `sunk` | `sunk` |
| `--ts-cmp-subrow-day` | 4 | sub-row e filtros: a segunda linha (o dia, debaixo da tecla escolhida) | `raised auto` | `raised auto` | `raised auto` | `raised auto` |
| `--ts-cmp-commands-item` | 4 | linhas de comando: andar de cima (os comandos do item) | `sunk` | `sunk` | `sunk` | `sunk` |
| `--ts-cmp-topbar-disc` | 4 | barra de topo: os discos em repouso (fechar, voltar, mapa, os da direita); desde U-KIT-ONE-LOOK (29 Dec) já não é lido: em repouso não têm face, a banda é a sua superfície (`ButtonStateRule.NoFace`); escolhido, CTA e com cor ficam nos do nível 3 | `raised n1` | `raised n1` | `raised n1` | `raised n1` |
| `--ts-cmp-search` | 4 | barra de pesquisa sobre a câmara, glass (KIT-FIX; era `--ts-el-field-search`) | `raised n1` | `raised n1` | `raised n1` | `raised n1` |
| `--ts-cmp-search-disc` | 4 | discos ao lado da pesquisa em repouso, glass (KIT-FIX) | `raised n1` | `raised n1` | `raised n1` | `raised n1` |
| `--ts-cmp-notice-plate` | 4 | aviso do sistema: placa no tom contrário ao modo (a cor do estado só no disco e no halo de baixo, AT-268) | `raised n1 inverse` | `raised n1 inverse` | `raised n1 inverse` | `raised n1 inverse` |
| `--ts-cmp-toast-plate` | 4 | aviso leve (toast): placa | `raised n1` | `raised n1` | `raised n1` | `raised n1` |
| `--ts-cmp-guide-body` | 4 | painel do Guia (em repouso e na conversa): vidro no tom CTA, com as luzes, a nuvem e o cometa | `raised n1 cta +cta` | `raised n1 cta +cta` | `raised n1 cta +cta` | `raised n1 cta +cta` |
| `--ts-cmp-guide-chip` | 4 | painel do Guia: fichas de sugestão (TRY ASKING), neutras sobre o painel aceso | `raised n2` | `raised n1` | `raised n2` | `raised n1` |
| `--ts-cmp-bubble-mine` | 4 | conversa: mensagem do visitante, lisa no acento | `flat chosen +bare` | `flat chosen +bare` | `flat chosen +bare` | `flat chosen +bare` |
| `--ts-cmp-bubble-guide` | 4 | conversa: mensagem do Azu, lisa, um tom ao lado | `raised n1 +bare` | `raised n1 +bare` | `raised n1 +bare` | `raised n1 +bare` |
| `--ts-cmp-choice` | 4 | cartão de escolha | `raised n2` | `sunk` | `raised n2` | `sunk` |
| `--ts-cmp-choice-on` | 4 | cartão de escolha escolhido (contorno no acento + ✓) | `raised n2 +chosen` | `flat +chosen` | `raised n2 +chosen` | `flat +chosen` |
| `--ts-cmp-mini-body` | 4 | Mini do Guia: vidro no tom CTA, contorno dourado | `raised n1 cta +cta` | `raised n1 cta +cta` | `raised n1 cta +cta` | `raised n1 cta +cta` |
| `--ts-cmp-transfer-plate` | 4 | transferência: placa (a mesma das Definições: clara em n2, escura afundada) | `raised n2` | `sunk` | `raised n2` | `sunk` |
| `--ts-cmp-transfer-action` | 4 | transferência: a ação (pílula cheia; escura nos escuros, palavras claras) | `raised n2` | `sunk` | `raised n2` | `sunk` |
| `--ts-cmp-balloon-body` | 4 | balão do On tap e balão pequeno: corpo na cor da categoria (AT-250/269) | `raised n2 chosen` | `raised n2 chosen` | `raised n2 chosen` | `raised n2 chosen` |
| `--ts-cmp-balloon-tape` | 4 | balão: fitas dos botões (claras no claro, escuras no escuro); a fita do nome veste o material `--ts-mat-paper-tape` | `raised n3` | `raised n3` | `raised n3` | `raised n3` |
| `--ts-cmp-pin-face` | 4 | balão: cara dos pinos, derivada da cor do grupo (a mesma matiz; saturação e valor por look: clara no claro, funda no escuro; AT-269) | `hsv 0.26 0.97` | `hsv 0.62 0.78` | `hsv 0.26 0.97` | `hsv 0.62 0.78` |
| `--ts-cmp-openrow-plate` | 4 | texto que abre («Read the whole story»): placa | `raised n2` | `raised n1` | `raised n2` | `raised n1` |
| `--ts-cmp-animate-disc` | 4 | ícone Animate sobre a parede: o disco (escuro opaco nos escuros) | `raised n2` | `raised n1` | `raised n2` | `raised n1` |

## Cores dos grupos
A única casa das cores dos grupos é o tema (AT-269): a barra, o balão e os botões leem estas. Lidas de `kit_types.html` l. 385 (`ROLE`); Guias, Comunidade e Animar ficam com as cores de hoje do tema.
| Token | Nível | O que é | Premium claro | Premium escuro | Playful claro | Playful escuro |
|---|---|---|---|---|---|---|
| `--ts-family-about` | 3 | cor do grupo About (ícone, rótulo, face escolhida) (D, 21 Dec: nos escuros mais claros, ≥ 5:1 sobre a parede clara a .70) | `#063533` | `#B9ECE7` | `#063533` | `#CCF1EE` |
| `--ts-family-stories` | 3 | cor do grupo Stories (ícone, rótulo, face escolhida) (D, 21 Dec: nos escuros mais claros, ≥ 5:1 sobre a parede clara a .70) | `#412A11` | `#F1E1CC` | `#412A11` | `#F7ECDC` |
| `--ts-family-media` | 3 | cor do grupo Media (ícone, rótulo, face escolhida) (D, 21 Dec: nos escuros mais claros, ≥ 5:1 sobre a parede clara a .70) | `#0E2E5C` | `#CEE0F9` | `#0E2E5C` | `#DDE9FB` |
| `--ts-family-play` | 3 | cor do grupo Games (ícone, rótulo, face escolhida) (D, 21 Dec: nos escuros mais claros, ≥ 5:1 sobre a parede clara a .70) | `#5B1611` | `#FACECA` | `#5B1611` | `#FCDDD9` |
| `--ts-family-visit` | 3 | cor do grupo Visit (ícone, rótulo, face escolhida) (D, 21 Dec: nos escuros mais claros, ≥ 5:1 sobre a parede clara a .70) | `#0B351A` | `#C3EACC` | `#0B351A` | `#D7F1DD` |
| `--ts-family-media-tint` | 3 | enchimento duotom dos ícones da família Media, RA e Guias (U-ICONS-PLAYFUL-B; só com «Use icon colour» ligado; Premium = véu suave, folha de opções) | `rgba(168,203,246,.55)` | `rgba(63,127,208,.55)` | `#A8CBF6` | `#3F7FD0` |
| `--ts-family-about-tint` | 3 | enchimento duotom dos ícones da família About (U-ICONS-PLAYFUL-B; só com «Use icon colour» ligado; Premium = véu suave, folha de opções) | `rgba(158,224,214,.55)` | `rgba(28,140,129,.55)` | `#9EE0D6` | `#1C8C81` |
| `--ts-family-stories-tint` | 3 | enchimento duotom dos ícones da família Stories (U-ICONS-PLAYFUL-B; só com «Use icon colour» ligado; Premium = véu suave, folha de opções) | `rgba(246,207,140,.55)` | `rgba(168,118,31,.55)` | `#F6CF8C` | `#A8761F` |
| `--ts-family-play-tint` | 3 | enchimento duotom dos ícones da família Games e Comunidade (U-ICONS-PLAYFUL-B; só com «Use icon colour» ligado; Premium = véu suave, folha de opções) | `rgba(249,180,168,.55)` | `rgba(201,78,64,.55)` | `#F9B4A8` | `#C94E40` |
| `--ts-family-visit-tint` | 3 | enchimento duotom dos ícones da família Visit (U-ICONS-PLAYFUL-B; só com «Use icon colour» ligado; Premium = véu suave, folha de opções) | `rgba(174,226,184,.55)` | `rgba(46,138,80,.55)` | `#AEE2B8` | `#2E8A50` |
| `--ts-family-navigation-tint` | 3 | enchimento duotom dos ícones da família navegação (procurar, mapa, voltar…) (U-ICONS-PLAYFUL-B; só com «Use icon colour» ligado; Premium = véu suave, folha de opções) | `rgba(214,229,154,.55)` | `rgba(111,138,34,.55)` | `#D6E59A` | `#6F8A22` |
| `--ts-family-app-tint` | 3 | enchimento duotom dos ícones da família app (tu, definições, língua, texto, modo, descarregar) (U-ICONS-PLAYFUL-B; só com «Use icon colour» ligado; Premium = véu suave, folha de opções) | `rgba(211,198,245,.55)` | `rgba(122,99,198,.55)` | `#D3C6F5` | `#7A63C6` |

## Cor dos ícones (nível 3)
O `TsIcon` enche as formas fechadas do desenho com a tinta da família da função, desviada, e traça por cima (U-ICONS-PLAYFUL-B, decidido 23 Dez). Liga-se por estilo no Editor › Icons «Use icon colour» (`app/icons.json`; por omissão Premium desligado, Playful ligado): estes valores só pintam com a caixa ligada. Ordem: escolhido > CTA > família; os ícones de estado pintam só a parte marcada do desenho com a cor de mood.
| Token | Nível | O que é | Premium claro | Premium escuro | Playful claro | Playful escuro |
|---|---|---|---|---|---|---|
| `--ts-icon-tint-cta` | 3 | enchimento do ícone num CTA (o ✦ do Guia, Enviar): ganha à família | `#F7D27A` | `#A87424` | `#F7D27A` | `#A87424` |
| `--ts-icon-tint-chosen` | 3 | enchimento sobre a face forte (escolhido): um véu da face, ganha ao CTA | `rgba(255,255,255,.30)` | `rgba(20,26,74,.16)` | `rgba(255,255,255,.30)` | `rgba(20,26,74,.16)` |
| `--ts-icon-fill-offset` | 3 | desvio do enchimento, em unidades da grelha 24 (0 = duotom limpo; Playful = carimbo à mão) | `0` | `0` | `0.9` | `0.9` |
| `--ts-icon-mood-warn` | 3 | parte marcada de um ícone de aviso (≥ 3:1 na face) | `#A86A10` | `#F5C063` | `#A86A10` | `#F5C063` |
| `--ts-icon-mood-offline` | 3 | parte marcada do ícone sem rede (o traço) | `#C2531A` | `#F6A06A` | `#C2531A` | `#F6A06A` |
| `--ts-icon-mood-error` | 3 | parte marcada de um ícone de erro | `#C0392B` | `#F28B82` | `#C0392B` | `#F28B82` |

## Cores de categoria (nível 1)
Uma paleta global de 8 cores para numerar e distinguir coisas (`_app-tab.md`, regras de todos os ecrãs; 1.º uso: os pontos da Média). Os valores do modo claro valem nos 4 looks; texto sempre branco. Cada cor é a mais clara em que o branco lê a 5:1 (5,05–5,11:1), croma OKLCH 0,13; as 8 matizes têm a maior distância mínima entre si (CIEDE2000 17,5) e vêm por ordem: cada número o mais longe dos anteriores (1, 2, 3 distinguem-se primeiro). Escolhida a paleta B (21 Dez, U-MD-B1 paragem 2); aro branco nos 4 looks.
| Token | Nível | O que é | Premium claro | Premium escuro | Playful claro | Playful escuro |
|---|---|---|---|---|---|---|
| `--ts-surf-category-1` | 1 | cor de categoria 1: vermelho tijolo (branco 5,06:1) | `#B25143` | `#B25143` | `#B25143` | `#B25143` |
| `--ts-surf-category-2` | 1 | cor de categoria 2: verde (branco 5,11:1) | `#2F7B5D` | `#2F7B5D` | `#2F7B5D` | `#2F7B5D` |
| `--ts-surf-category-3` | 1 | cor de categoria 3: azul (branco 5,05:1) | `#3071B5` | `#3071B5` | `#3071B5` | `#3071B5` |
| `--ts-surf-category-4` | 1 | cor de categoria 4: magenta (branco 5,07:1) | `#A85084` | `#A85084` | `#A85084` | `#A85084` |
| `--ts-surf-category-5` | 1 | cor de categoria 5: ocre (branco 5,06:1) | `#8F672E` | `#8F672E` | `#8F672E` | `#8F672E` |
| `--ts-surf-category-6` | 1 | cor de categoria 6: oliva (branco 5,06:1) | `#6A742D` | `#6A742D` | `#6A742D` | `#6A742D` |
| `--ts-surf-category-7` | 1 | cor de categoria 7: violeta (branco 5,08:1) | `#7760B6` | `#7760B6` | `#7760B6` | `#7760B6` |
| `--ts-surf-category-8` | 1 | cor de categoria 8: azul-petróleo (branco 5,11:1) | `#347783` | `#347783` | `#347783` | `#347783` |
| `--ts-surf-category-ink` | 1 | o número e o aro sobre uma cor de categoria: branco nos 4 looks (o anel azul do escolhido lê-se contra ele) | `#FFFFFF` | `#FFFFFF` | `#FFFFFF` | `#FFFFFF` |
| `--ts-surf-category-chosen` | 1 | a linha do ponto escolhido, por fora do aro branco: azul nos 4 looks (também no Premium escuro, não o marfim do acento), com brilho branco por trás (U-MD-B1-FIX, 21 Dez) | `#1E3A8A` | `#1E3A8A` | `#1E3A8A` | `#1E3A8A` |
| `--ts-surf-category-glow-alpha` | 1 | o brilho branco por trás da linha azul do ponto escolhido: opacidade, igual nos 4 looks (U-MD-B1-FIX) | `0.45` | `0.45` | `0.45` | `0.45` |
| `--ts-surf-category-glow-size` | 1 | o brilho branco do ponto escolhido: desfoque | `3px` | `3px` | `3px` | `3px` |
| `--ts-surf-category-glow-down` | 1 | o brilho branco do ponto escolhido: descida | `2px` | `2px` | `2px` | `2px` |
| `--ts-surf-category-tint` | 1 | parte 3D do ponto escolhido: a cor do ponto misturada com branco nesta parte (suave, a textura vê-se; nunca cor cheia) | `0.45` | `0.45` | `0.45` | `0.45` |
| `--ts-surf-top-max` | 1 | barra de topo: era a opacidade máxima do degradê (U-KIT-TOPBAR-D); desde U-KIT-ONE-LOOK (29 Dec) já não é lido: a banda é o vidro único, `--ts-surf-glass-tint` a `--ts-surf-glass-a`, plana até ao ponto de segurar | `0.93` | `0.94` | `0.93` | `0.94` |
| `--ts-surf-top-hold` | 1 | barra de topo: o ponto de segurar; 0 = automático, o meio do elemento mais baixo da barra (filtros, senão caminho, senão título / título grande / pesquisa; um título em 2 linhas: o elemento inteiro); um número 0,1-0,9 = fixo, essa parte da altura (U-KIT-TOPBAR-D; um cliente: `TsTopBar.HoldPoint`) | `0` | `0` | `0` | `0` |
| `--ts-surf-top-line-gap` | 1 | barra de topo: o espaço acima e abaixo da linha A (caminho → linha = linha → filtros, um só token dos dois lados; U-KIT-TOPBAR-D) | `8px` | `8px` | `8px` | `8px` |

## Células só do tema (KIT-FIX)
Duas células do tema que não vêm da maqueta: escolhidas no tema na KIT-FIX (19 Dec) e escritas aqui para `tools/theme_values.py` as guardar. O Unity não as lê (nível `asset`), exceto as `--ts-mat-life-*` (U-LIFE-KIT-1): um só valor nos 4 looks, no conjunto `shared` do tema, lidas só pelo `KitTheme`. «—» = não guardada aqui.
| Token | Nível | O que é | Premium claro | Premium escuro | Playful claro | Playful escuro |
|---|---|---|---|---|---|---|
| `--ts-ink-2` | asset | tinta 2 (texto secundário) no Premium escuro e no Playful escuro (B+: mais clara no Playful escuro para 5:1 sobre o vidro) | — | `#e6dfd3` | — | `#eeebfb` |
| `--ts-guide-label` | asset | rótulo do Guia (texto sobre o painel aceso) nos claros (B+: mais escuro para 5:1 sobre o vidro); nos escuros claro (D) | `#3F2E0D` | `#FFE3A8` | `#3F2E0D` | `#FFE3A8` |
| `--ts-mat-life-light` | asset | luz: a cor da luz de candeeiro (halo, poça, varrimento, orla); âmbar de material, não o dourado da UI (decisão dele com prints) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `#FFB347` | `#FFB347` | `#FFB347` | `#FFB347` |
| `--ts-mat-life-light-peak` | asset | luz: o pico aditivo de um halo ou poça (≤ 2 camadas aditivas por pixel) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.9` | `0.9` | `0.9` | `0.9` |
| `--ts-mat-life-halo-cm` | asset | luz: o raio de um halo de janela ou candeeiro, em cm na parede (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `4` | `4` | `4` | `4` |
| `--ts-mat-life-pool-cm` | asset | luz: a largura da poça de luz no chão sob um candeeiro, em cm (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `5` | `5` | `5` | `5` |
| `--ts-mat-life-sweep-s` | asset | luz: a duração de um varrimento de luz sobre o lugar (s) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `2.2` | `2.2` | `2.2` | `2.2` |
| `--ts-mat-life-edge-cm` | asset | orla: a largura da frente de uma revelação, em cm (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `1.5` | `1.5` | `1.5` | `1.5` |
| `--ts-mat-life-edge-light` | asset | orla: o brilho da frente de uma revelação (alfa aditivo) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.7` | `0.7` | `0.7` | `0.7` |
| `--ts-mat-life-edge-grain` | asset | orla: o irregular da frente (0 = reta; ruído, nunca desfoque) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.35` | `0.35` | `0.35` | `0.35` |
| `--ts-mat-life-lift-cm` | asset | relevo: quanto a peça sobe da parede (cm); lido só por WorldDepth (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.6` | `0.6` | `0.6` | `0.6` |
| `--ts-mat-life-shadow` | asset | relevo: a escuridão da sombra de contacto sob a peça (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.6` | `0.6` | `0.6` | `0.6` |
| `--ts-mat-life-shadow-cm` | asset | relevo: o desvio da sombra de contacto, em cm (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `1.5` | `1.5` | `1.5` | `1.5` |
| `--ts-mat-life-rim` | asset | relevo: a luz de contorno na borda da peça (alfa aditivo) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `1.5` | `1.5` | `1.5` | `1.5` |
| `--ts-mat-life-reveal-s` | asset | ritmo: o tempo de uma revelação a atravessar a região (s; era o wipe_s da semente) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `3.2` | `3.2` | `3.2` | `3.2` |
| `--ts-mat-life-enter-s` | asset | ritmo: a entrada de um efeito (s, ease-out) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `1.2` | `1.2` | `1.2` | `1.2` |
| `--ts-mat-life-settle` | asset | ritmo: o assentar no fim da entrada (parte do salto) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.3` | `0.3` | `0.3` | `0.3` |
| `--ts-mat-life-breath-s` | asset | ritmo: um respirar de um efeito em laço (s) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `6` | `6` | `6` | `6` |
| `--ts-mat-life-breath` | asset | ritmo: a amplitude do respirar (parte da luz) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.12` | `0.12` | `0.12` | `0.12` |
| `--ts-mat-life-gust-s` | asset | ritmo: uma rajada de vento (s) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `4` | `4` | `4` | `4` |
| `--ts-mat-life-flow-s` | asset | ritmo: um ciclo do fluxo da água e do céu (s) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `4` | `4` | `4` | `4` |
| `--ts-mat-life-lamp-step-s` | asset | ritmo: o passo entre janelas que acendem uma a uma (s) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.35` | `0.35` | `0.35` | `0.35` |
| `--ts-mat-life-dust` | asset | partículas: a cor da poeira dourada (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `#FFE2B0` | `#FFE2B0` | `#FFE2B0` | `#FFE2B0` |
| `--ts-mat-life-dust-count` | asset | partículas: grãos de poeira de um efeito (≤ 40 com os outros) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `24` | `24` | `24` | `24` |
| `--ts-mat-life-dust-cm` | asset | partículas: o tamanho de um grão de poeira, em cm (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.6` | `0.6` | `0.6` | `0.6` |
| `--ts-mat-life-leaf-count` | asset | partículas: folhas de uma rajada (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `24` | `24` | `24` | `24` |
| `--ts-mat-life-shard-count` | asset | partículas: cacos de azulejo do Celebrar e do sismo (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `12` | `12` | `12` | `12` |
| `--ts-mat-life-shard-cm` | asset | partículas: o tamanho de um caco ou de uma folha de ouro a cair, em cm (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `1.6` | `1.6` | `1.6` | `1.6` |
| `--ts-mat-life-leaf-cm` | asset | partículas: o tamanho de uma folha ao vento, em cm (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `1.8` | `1.8` | `1.8` | `1.8` |
| `--ts-mat-life-drift-cm` | asset | partículas: quanto o pó e as lascas derivam num tempo de entrada, em cm (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `4` | `4` | `4` | `4` |
| `--ts-mat-life-colour` | asset | força: o quanto a cor volta (R1, R2) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `1` | `1` | `1` | `1` |
| `--ts-mat-life-fill` | asset | cor: quanto a cor de um papel (água, árvores, céu) enche o vidrado claro (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.45` | `0.45` | `0.45` | `0.45` |
| `--ts-mat-life-paint-light` | asset | cor: quanto da luz da própria pintura a cor guarda, para as pinceladas se lerem (0 = cor chapada) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.75` | `0.75` | `0.75` | `0.75` |
| `--ts-mat-life-dusk-dark` | asset | força: o escurecer do entardecer, só na cópia da parede (até −45 %, D2) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.5` | `0.5` | `0.5` | `0.5` |
| `--ts-mat-life-dusk-mid` | asset | força: ao entardecer a cor vai da sombra do entardecer à luz quente pelo brilho da imagem e pela altura (o vidrado claro no alto aquece); este brilho é o meio da rampa (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.5` | `0.5` | `0.5` | `0.5` |
| `--ts-mat-life-dusk-tint` | asset | força: quanto as cores do entardecer tingem a imagem; o resto guarda a cor da imagem, para o desenho continuar legível (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.6` | `0.6` | `0.6` | `0.6` |
| `--ts-mat-life-dusk-shade` | asset | força: o azul das sombras ao entardecer (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `#2F3E6B` | `#2F3E6B` | `#2F3E6B` | `#2F3E6B` |
| `--ts-mat-life-dusk-warm` | asset | força: o tom quente das luzes ao entardecer (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `#F2A06E` | `#F2A06E` | `#F2A06E` | `#F2A06E` |
| `--ts-mat-life-quake-cm` | asset | força: a amplitude do abanão do sismo nível 1, em cm (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.6` | `0.6` | `0.6` | `0.6` |
| `--ts-mat-life-quake-hz` | asset | força: a frequência do abanão do sismo (Hz) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `7` | `7` | `7` | `7` |
| `--ts-mat-life-crack-s` | asset | força: o tempo das fendas a crescer pelas juntas (s) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `2.5` | `2.5` | `2.5` | `2.5` |
| `--ts-mat-life-joint-cm` | asset | força: a largura de uma junta que fica sempre a da parede (nenhum efeito a pinta, dobra ou abana), em cm (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.4` | `0.4` | `0.4` | `0.4` |
| `--ts-mat-life-crack-cm` | asset | força: a largura de uma junta aberta em fenda no sismo, em cm (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.35` | `0.35` | `0.35` | `0.35` |
| `--ts-mat-life-chip-cm` | asset | força: o tamanho de um canto de azulejo partido no sismo, em cm (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `1.2` | `1.2` | `1.2` | `1.2` |
| `--ts-mat-life-crack-share` | asset | força: a parte dos azulejos cujas juntas abrem no sismo (metade leva fratura ou canto partido) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.45` | `0.45` | `0.45` | `0.45` |
| `--ts-mat-life-crack` | asset | força: a tinta das fendas (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `#2A2118` | `#2A2118` | `#2A2118` | `#2A2118` |
| `--ts-mat-life-sway-cm` | asset | força: o balanço no topo de uma árvore ou vela, em cm (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `2` | `2` | `2` | `2` |
| `--ts-mat-life-flow-cm` | asset | força: o alcance do fluxo da água, em cm (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `0.5` | `0.5` | `0.5` | `0.5` |
| `--ts-mat-life-ink` | asset | pintura: a tinta castanha da placa de cor (rascunho até à U-WL-ART) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `#5A3A1E` | `#5A3A1E` | `#5A3A1E` | `#5A3A1E` |
| `--ts-mat-life-ground` | asset | cor: o creme das zonas claras (rascunho até à U-WL-ART) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `#F1E3BC` | `#F1E3BC` | `#F1E3BC` | `#F1E3BC` |
| `--ts-mat-life-paint` | asset | cor: o tom médio da terra (verde-ocre) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `#A9B65A` | `#A9B65A` | `#A9B65A` | `#A9B65A` |
| `--ts-mat-life-water` | asset | cor: o tom médio da água (papel river) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `#3E9DB0` | `#3E9DB0` | `#3E9DB0` | `#3E9DB0` |
| `--ts-mat-life-leaf` | asset | cor: o tom médio das árvores (papel tree) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `#4C8A34` | `#4C8A34` | `#4C8A34` | `#4C8A34` |
| `--ts-mat-life-sky` | asset | cor: o tom médio do céu (papel sky) (wall-side, one value in 4 looks, U-LIFE-KIT-1) | `#E3E0A6` | `#E3E0A6` | `#E3E0A6` | `#E3E0A6` |

## Medidas
| Medida | Valor | Onde |
|---|---|---|
| --ts-surf-top-fade-height · --ts-surf-top-blur-mask | 132 px; um só degradê do topo do contentor-pai ao pé da barra (regra dele, 24 Dez): plano no vidro único (`--ts-surf-glass-a`) até ao ponto `--ts-surf-top-hold`, depois suave a 0 no pé (`TopBarRule`, U-KIT-TOPBAR-D, 25 Dez); na barra de topo a altura vai do topo do contentor-pai ao pé do conteúdo (com filtros, ao pé dos filtros) + `--ts-topbar-fade-tail` (D, 21 Dec: sem desfoque o caminho escuro caía para 3.3:1 sobre a parede nítida); desfoque esvanece com máscara 45 % → 0 | barra de topo (a toda a largura) |
| --ts-surf-tone-cta-lights | as 3 luzes do Live (V11) por baixo do vidro CTA | painel do Guia |
| --ts-line-outline-width · -fine · -chosen · -cta | 1,5 · 1 · 2,5 · 2 px | contorno |
| --ts-glint-fade | 0 → 22 % → 78 % → 0 (horizontal), 1,5 px, a 2,5 px do topo | linha de luz |
| --ts-hand-normal · -fine · -cta | 1,6 · 1,1 · 2,2 px (Playful; = 2 × 0,8 · 2 × 0,55 · 2,6 × 0,85) | pincel |
| --ts-hand-wobble · -taper · -overshoot · -soft | ondulação 1,1 px em 3 frequências (3, 8, 19 por volta); variação de largura ±42 % lenta + ±22 % rápida; pontas afiladas em 9 passos de 2 px até 12 %; excesso 10 px; desfoque 0,25 px; a forma ondula 2,5 px em 2 ondas (+ 5 fracas), cantos ±25 % do raio (KIT-FIX) | pincel (HandPenRule) |
| --ts-navbar-height · --ts-navbar-chosen · --ts-disc-label-gap · --ts-navbar-icon · --ts-navbar-guide | 56 · 50 · 2 · 20 · 38 px | barra de navegação |
| --ts-navbar-bump-half · --ts-navbar-hi-rise · --ts-navbar-hi-size | 60 · 16 · 48 px | barra de navegação: meia largura do berço (NB-101; o berço é mais largo do que o disco de 50) · quanto o ✦ da barra principal sobe acima da barra · o disco do ✦ (maqueta barra-principal: 0,84 e 0,29 da altura da barra; a palavra «Guide» fica à vista) |
| --ts-commands-well · -disc · -play · -row2 · -cta · -gap | 48 · 38 · 44 · 44 · 42 · 8 px; sem divisória; altura total 132 | linhas de comando |
| --ts-topbar-fade-tail | 20 px | barra de topo: o degradê acaba esta medida abaixo do pé do conteúdo (linha, título grande, pesquisa ou filtros: a mesma; U-KIT-TOPBAR-C) |
| --ts-icon-stroke | 1,5 Premium · 2 Playful | traço base dos ícones (U-ICONS-2: Premium B 1,5, era 2; a barra de navegação usa este traço, P10) |
| --ts-icon-stroke-bold | 2,6 | ícone escolhido ou ligado: o mesmo desenho em negrito (U-ICONS-1; o disco leve volta ao normal) |
| --ts-disc-s · -m · -l | 36 · 44 · 56 | discos |
| --ts-disc-point | 16 px | ponto da linha do tempo por escolher (E18; o escolhido é --ts-subrow-dot-chosen; maquetas sub-row e filtros: metade do escolhido) |
| --ts-el-ring-mark-m · -s · -stroke · -reach | 56 · 28 px; traço 0,1 do lado (U-CL-CARD-3-D, escolha kit_gaps); borda de fora a 0,9 do lado (as imagens dos anéis dos marcadores) | marca de anel `TsRingMark` (U-CL-CARD-3, C31) |
| --ts-el-swatch | 44 px | amostra de cor `TsStatusDot` sample (bloco swatches, U-CL-CARD-3) |
| --ts-el-step-number | 32 px | disco numerado `TsBadge` count (bloco process_steps, U-CL-CARD-3) |
| --ts-el-postcard-tilt | -1.5 deg | `TsPanel` Tilted: o postal do fun_fact, todos os looks (U-CL-CARD-3) |
| --ts-cmp-helper-chevron · -gap · -stroke · -beacon · -ripple · --ts-cmp-edge-rim-width · -rim-reach · --ts-cmp-helper-run-length · -rest · -still · -glow-low · -pop · -ripples · --ts-duration-helper-step · --ts-cmp-edge-glow-peak | 22 · 6 · 4 · 12 · 14 · 2,6 · 170 px; pico da luz da borda 0,35 (elipse por baixo da peça e aro; opções 0,25 · 0,35 · 0,5 na página de demo); corrida 2 · repouso 0,14 · parado 0,42 · luz mínima 0,5 · salto 0,18 · 2 ondas; passo 0,18 s no pulso de 1,8 s (U-KIT-HELPERS-1: corrida de luz, Calmo uma corrida e parado, Reduzido parado 42/100) | ajudas de direção (Helpers, EdgeIndicatorView, HelperBeacon) |
| --ts-cmp-arrow-cm · -lean · -echo · -glass · -shadow · -shadow-drop · -face-shine · --ts-cmp-standing-size · -s · -l · -alpha · -check-rise · --ts-cmp-gizmo-len · -tube · -snap · -back-alpha · -min-seen · -alpha · --ts-cmp-helper-light · -rim · -shine · -outline | seta 3D 12 cm no mundo, inclina 30° para a frente/trás, 2 cópias de eco, enchimento Premium 0,88, sombra 0,4 da sombra de vidro caída 0,6 do afastamento para baixo-direita, face Premium ouro 0,3 para o brilho · boneco 44 pt no ecrã (= --ts-disc-m), S 36 · L 56, quase cheio 0,94, o ✓ sobe 0,3 da altura · setas de mover 26 × 9 pt, eixo de frente roda 15° para a diagonal (alonga-se até 1/0,3 para se ver), a de trás a 0,35, cor cheia em repouso (abrem a subir de 0,55) · luz das ajudas 3D: piso 0,62, aro 0,35, brilho potência 24, contorno Playful a tinta 0,06 do tamanho (U-KIT-HELPERS-2: H3, H4-D, H6) | ajudas 3D (Helpers: TsHelperArrow, TsHelperFigure, TsMoveArrows) |

## Nome antigo → nome novo
Os nomes de «Hoje» já não existem (U-KIT-CLEAN): `tools/token_lint.py` fica vermelho se um voltar. Entre parênteses, o nome de nível que guardou o valor de hoje até o desenho passar para o «Novo».
| Hoje | Novo |
|---|---|
| --ts-glass-panel · --ts-navbar-glass · --ts-glass-bar · --ts-glass-narrow · glass-plate · app-glass | --ts-surf-glass-tint (U-KIT-CLEAN, value kept: --ts-surf-glass-panel, --ts-surf-glass-bar) |
| --ts-glass-nested · --ts-chip-face · stack-1/2-face · --ts-button-glass · --ts-glass-over · chrome-glass · glass-read · glass-firm | --ts-surf-glass-tint (U-KIT-CLEAN: the old ones deleted) |
| lvS (sub-painel) · --ts-period-key-face · subrow-key-face | --ts-surf-glass-tint (U-KIT-CLEAN: --ts-period-key-face deleted) |
| --ts-chevron-light-face/-alpha · TsChevron face | --ts-surf-glass-tint (U-KIT-CLEAN: -face deleted) |
| --ts-well-face · commands-item-face · stack-well-face · track-floor | --ts-surf-glass-tint (+ --ts-surf-sunk-shadow*, -edge, -ring, -lip*) (U-KIT-CLEAN: --ts-well-face deleted) |
| --ts-glass-volume · --ts-nested-volume · --ts-control-drop · --ts-glass-drop · --vol raised/stack-*/control/chosen | --ts-surf-raised-relief + --ts-surf-raised-n1/n2/n3-shadow (U-KIT-CLEAN, value kept: every `--vol` kind's shadows are --ts-surf-<kind>-volume / -drop) |
| --ts-panel · --ts-solid-* · notice plate · chrome-band | --ts-surf-tone-inverse (U-KIT-CLEAN, value kept: --ts-surf-panel) |
| Live frost (V11 --fLive) | --ts-surf-glass-tint |
| --ts-surf-raised-n1-face · --ts-surf-raised-n2-face · --ts-surf-raised-n3-face · --ts-surf-raised-light-face · --ts-surf-flat-face · --ts-surf-sunk-face · --ts-surf-tone-cta-frost | --ts-surf-glass-tint at --ts-surf-glass-a, read by SurfaceRule.TryGlass (U-KIT-ONE-LOOK, 29 Dec: the glass opacity written once, in its token) |
| --ts-outline (Premium rim) · --ts-nested-line · --ts-cta-line · --ts-chosen-border | --ts-line-outline · -fine · (cor CTA / escolhido nas larguras de 9.2) (U-KIT-CLEAN, value kept: --ts-line-ink, --ts-line-cta-ink, --ts-line-mark-width; --ts-nested-line deleted) |
| --ts-glint-* (AT-258 banda) | --ts-glint-line + --ts-glint-fade (U-KIT-CLEAN, value kept: --ts-glint → --ts-line-glint) |
| --ts-cta-halo · --ts-halo-rim · topbar-glow · notice-light-* | --ts-halo-cta · --ts-halo-state (U-KIT-CLEAN, value kept: --ts-line-cta-halo, --ts-line-halo-rim) |
| --ts-hand-bold | --ts-hand-cta (U-KIT-CLEAN, value kept: --ts-line-hand-bold) |
| --ts-role-* | --ts-family-* (colorido = cor do grupo) (U-KIT-CLEAN, value kept: --ts-el-role-*; role ≠ family in value, merge open) |
| TsPanel · TsPanelBar · TsMaterial · TsTextPanel | TsSurface (apagar os 4) |
| nós 1.2.1/.3/.4/.7/.9/.8/.10/.5/.11/.12/.6 | 1.2.1 … 1.2.10 (tabela §5) |

