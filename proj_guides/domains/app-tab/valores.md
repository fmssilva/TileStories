# App tab · valores do tema
Só números: que aspeto têm e onde se usam está em `_app-tab.md`. Tirado por script da página que desenha os prints (`design_review/kit_types.html`, `CFG_D`), por isso o que se vê é isto. Mudou um valor → muda-se lá, e este ficheiro volta a ser tirado.

## Superfícies (nível 1) e linhas (nível 2)
| Token | Nível | O que é | Premium claro | Premium escuro | Playful claro | Playful escuro |
|---|---|---|---|---|---|---|
| `--ts-surf-raised-n1-face` | 1 | face elevada, nível 1 (sobre a parede) | `rgba(244,240,232,.66)` | `rgba(18,19,22,.72)` | `rgba(244,240,232,.66)` | `rgba(6,10,36,.84)` |
| `--ts-surf-raised-n2-face` | 1 | face elevada, nível 2 | `rgba(255,255,255,.82)` | `rgba(84,85,93,.86)` | `rgba(255,255,255,.82)` | `rgba(44,56,134,.88)` |
| `--ts-surf-raised-n3-face` | 1 | face elevada, nível 3 (dentro do afundado) | `rgba(255,255,255,.92)` | `rgba(84,85,92,.86)` | `rgba(255,255,255,.92)` | `rgba(40,52,128,.88)` |
| `--ts-surf-raised-light-face` | 1 | disco leve | `rgba(255,255,255,.42)` | `rgba(255,255,255,.12)` | `rgba(255,255,255,.42)` | `rgba(214,226,255,.14)` |
| `--ts-surf-flat-face` | 1 | plano | `rgba(251,250,247,.35)` | `rgba(26,27,30,.40)` | `rgba(251,250,247,.35)` | `rgba(17,26,72,.40)` |
| `--ts-surf-gradient` | 1 | branco no topo da face (0 → 70 %) | `.30` | `.06` | `.30` | `.07` |
| `--ts-surf-blur` | 1 | desfoque das faces n1 e da barra de navegação | `22px` | `22px` | `22px` | `22px` |
| `--ts-surf-top-blur` | 1 | desfoque da barra de topo | `14px` | `14px` | `14px` | `14px` |
| `--ts-surf-saturate` | 1 | saturação do desfoque | `1.5` | `1.3` | `1.5` | `1.3` |
| `--ts-surf-raised-relief` | 1 | relevo: luz em cima, sombra em baixo (dentro) | `inset 0 1.5px 0 rgba(255,255,255,.85), inset 0 -1.5px 0 rgba(20,17,13,.10)` | `inset 0 1.5px 0 rgba(255,255,255,.26), inset 0 -1.5px 0 rgba(0,0,0,.35)` | `inset 0 1.5px 0 rgba(255,255,255,.85), inset 0 -1.5px 0 rgba(20,17,13,.10)` | `inset 0 1.5px 0 rgba(214,226,255,.40), inset 0 -1.5px 0 rgba(0,0,0,.35)` |
| `--ts-surf-raised-n1-shadow` | 1 | sombra n1 | `0 0 0 .75px rgba(20,17,13,.14), 0 14px 26px -12px rgba(20,17,13,.42)` | `0 0 0 1px rgba(0,0,0,.45), 0 14px 26px -10px rgba(0,0,0,.65)` | `0 0 0 .75px rgba(20,17,13,.14), 0 14px 26px -12px rgba(20,17,13,.42)` | `0 6px 14px -4px rgba(0,0,0,.55)` |
| `--ts-surf-raised-n2-shadow` | 1 | sombra n2 | `0 0 0 .75px rgba(20,17,13,.12), 0 10px 18px -8px rgba(20,17,13,.36)` | `0 0 0 1px rgba(0,0,0,.5), 0 12px 22px -8px rgba(0,0,0,.7)` | `0 0 0 .75px rgba(20,17,13,.12), 0 10px 18px -8px rgba(20,17,13,.36)` | `0 12px 22px -8px rgba(0,0,0,.7)` |
| `--ts-surf-raised-n3-shadow` | 1 | sombra n3 e discos | `0 0 0 .75px rgba(20,17,13,.12), 0 3px 6px -1px rgba(20,17,13,.30)` | `0 4px 8px -2px rgba(0,0,0,.75)` | `0 0 0 .75px rgba(20,17,13,.12), 0 3px 6px -1px rgba(20,17,13,.30)` | `0 4px 8px -2px rgba(0,0,0,.75)` |
| `--ts-surf-sunk-face` | 1 | fundo do afundado | `rgba(20,17,13,.15)` | `rgba(0,0,0,.52)` | `rgba(20,17,13,.15)` | `rgba(2,5,26,.60)` |
| `--ts-surf-sunk-shadow-y` | 1 | sombra interior: deslocamento | `9px` | `9px` | `9px` | `9px` |
| `--ts-surf-sunk-shadow-blur` | 1 | sombra interior: desfoque (spread −3 px) | `12px` | `12px` | `12px` | `12px` |
| `--ts-surf-sunk-shadow` | 1 | sombra interior: cor | `rgba(20,17,13,.40)` | `rgba(0,0,0,.95)` | `rgba(20,17,13,.40)` | `rgba(0,0,0,.85)` |
| `--ts-surf-sunk-edge` | 1 | aresta de cima (1,5 px) | `rgba(20,17,13,.42)` | `rgba(0,0,0,.95)` | `rgba(20,17,13,.42)` | `rgba(0,0,0,.85)` |
| `--ts-surf-sunk-ring` | 1 | anel interior 0,75 px | `rgba(20,17,13,.16)` | `rgba(0,0,0,.5)` | `rgba(20,17,13,.16)` | `rgba(0,0,0,.4)` |
| `--ts-surf-sunk-lip` | 1 | lábio de baixo (2 px, dentro) | `rgba(255,255,255,.90)` | `rgba(255,255,255,.36)` | `rgba(255,255,255,.90)` | `rgba(214,226,255,.45)` |
| `--ts-surf-sunk-lip-out` | 1 | lábio de baixo (1,5 px, fora) | `rgba(255,255,255,.70)` | `rgba(255,255,255,.18)` | `rgba(255,255,255,.70)` | `rgba(214,226,255,.22)` |
| `--ts-surf-tone-inverse` | 1 | tom invertido (aviso) | `rgba(31,29,26,.94)` | `rgba(244,239,230,.96)` | `rgba(26,31,77,.94)` | `rgba(255,248,236,.96)` |
| `--ts-surf-tone-cta-frost` | 1 | tom CTA: vidro sobre as luzes do Guia | `rgba(253,250,243,.86)` | `rgba(12,11,10,.70)` | `rgba(253,250,243,.86)` | `rgba(10,20,64,.70)` |
| `--ts-line-outline` | 2 | contorno normal (1,5 px, luz em cima → sombra em baixo) | `linear-gradient(180deg, #fff 0%, rgba(255,255,255,.55) 35%, rgba(20,17,13,.38) 100%)` | `linear-gradient(180deg, rgba(255,255,255,.60) 0%, rgba(255,255,255,.12) 40%, rgba(0,0,0,.55) 100%)` | `linear-gradient(180deg, #fff 0%, rgba(255,255,255,.55) 35%, rgba(20,17,13,.38) 100%)` | `linear-gradient(180deg, rgba(214,226,255,.70) 0%, rgba(214,226,255,.14) 40%, rgba(0,0,0,.5) 100%)` |
| `--ts-line-outline-fine` | 2 | contorno fino (1 px; n2, n3) | `linear-gradient(180deg, rgba(255,255,255,.95), rgba(20,17,13,.26))` | `linear-gradient(180deg, rgba(255,255,255,.45), rgba(0,0,0,.4))` | `linear-gradient(180deg, rgba(255,255,255,.95), rgba(20,17,13,.26))` | `linear-gradient(180deg, rgba(214,226,255,.5), rgba(0,0,0,.4))` |
| `--ts-glint-line` | 2 | linha de luz (esvanece nos cantos: 0 → 22 % → 78 % → 0) | `#fff` | `rgba(255,255,255,.80)` | `#fff` | `rgba(214,226,255,.85)` |

## Medidas
| Medida | Valor | Onde |
|---|---|---|
| --ts-surf-top-fade | 90 % → 70 % a 42 % → 0 % em 132 px; desfoque esvanece com máscara 45 % → 0 | barra de topo (a toda a largura) |
| --ts-surf-tone-cta-lights | as 3 luzes do Live (V11) por baixo do vidro CTA | painel do Guia |
| --ts-line-outline-width · -fine · -chosen · -cta | 1,5 · 1 · 2,5 · 2 px | contorno |
| --ts-glint-fade | 0 → 22 % → 78 % → 0 (horizontal), 1,5 px, a 2,5 px do topo | linha de luz |
| --ts-hand-normal · -fine · -cta | 1,6 · 1,1 · 2,2 px (Playful; = 2 × 0,8 · 2 × 0,55 · 2,6 × 0,85) | pincel |
| --ts-hand-wobble · -taper · -overshoot · -soft | ondulação 1,1 px em 3 frequências (3, 8, 19 por volta); variação de largura ±35 % lenta + ±22 % rápida; pontas afiladas em 9 passos de 2 px até 12 %; excesso 10 px; desfoque 0,25 px | pincel (HandPenRule) |
| --ts-navbar-height · --ts-navbar-chosen · --ts-disc-label-gap · --ts-navbar-icon · --ts-navbar-guide | 56 · 50 · 2 · 20 · 38 px | barra de navegação |
| --ts-commands-well · -disc · -play · -row2 · -cta · -gap | 48 · 38 · 44 · 44 · 42 · 8 px; sem divisória; altura total 132 | linhas de comando |
| --ts-disc-light-icon-stroke | 2,4 | disco leve (ícone bold) |
| --ts-disc-s · -m · -l | 36 · 44 · 56 | discos |

## Nome antigo → nome novo
| Hoje | Novo |
|---|---|
| --ts-glass-panel · --ts-navbar-glass · --ts-glass-bar · --ts-glass-narrow · glass-plate · app-glass | --ts-surf-raised-n1-face |
| --ts-glass-nested · --ts-chip-face · stack-1/2-face · --ts-button-glass · --ts-glass-over · chrome-glass · glass-read · glass-firm | --ts-surf-raised-n2-face |
| lvS (sub-painel) · --ts-period-key-face · subrow-key-face | --ts-surf-raised-n3-face |
| --ts-chevron-light-face/-alpha · TsChevron face | --ts-surf-raised-light-face |
| --ts-well-face · commands-item-face · stack-well-face · track-floor | --ts-surf-sunk-face (+ -shadow*, -edge, -ring, -lip*) |
| --ts-glass-volume · --ts-nested-volume · --ts-control-drop · --ts-glass-drop · --vol raised/stack-*/control/chosen | --ts-surf-raised-relief + --ts-surf-raised-n1/n2/n3-shadow |
| --ts-panel · --ts-solid-* · notice plate · chrome-band | --ts-surf-tone-inverse |
| Live frost (V11 --fLive) | --ts-surf-tone-cta-frost |
| --ts-outline (Premium rim) · --ts-nested-line · --ts-cta-line · --ts-chosen-border | --ts-line-outline · -fine · (cor CTA / escolhido nas larguras de 9.2) |
| --ts-glint-* (AT-258 banda) | --ts-glint-line + --ts-glint-fade |
| --ts-cta-halo · --ts-halo-rim · topbar-glow · notice-light-* | --ts-halo-cta · --ts-halo-state |
| --ts-hand-bold | --ts-hand-cta |
| --ts-role-* | --ts-family-* (colorido = cor do grupo) |
| TsPanel · TsPanelBar · TsMaterial · TsTextPanel | TsSurface (apagar os 4) |
| nós 1.2.1/.3/.4/.7/.9/.8/.10/.5/.11/.12/.6 | 1.2.1 … 1.2.10 (tabela §5) |

