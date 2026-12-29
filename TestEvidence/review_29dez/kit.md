# Kit / tab App + navegação + Definições · revisão 29 Dez

**Resposta curta:** as páginas do **Cartão, Média, contentor no mundo (On tap, doca, item) e entrada/Explore** já usam a barra de topo do kit (`PageTopGuardTests.Allowed` vazio = nenhuma página pinta o seu próprio topo), os ícones por função (kit_lint §15 vazio, também nas demos) e os Helpers/gestos do kit. **Exceções que faltam:** Find (barras e filtros próprios, `new Button`), Guia (cabeça do painel feita à mão, sem `TsTopBar`), Tempo/TimeControl (botões, vidro e régua próprios), avisos da RA e marcadores da parede (cores e movimento próprios), entrada/Onboarding (.uss com looks próprios). Baseline do kit_lint: **532 → 249 linhas** desde a auditoria de 27 Dez (Cartão 360 → 95; AppShell 51, Find 40, Guia 18, Tempo 14, Parede 14 sem mexer).

## 1. Feito desde 25 Dez
| Ronda | O que mudou | Commit |
|---|---|---|
| U-KIT-TOPBAR-D | barra de topo = um degradê (93 % claro / 94 % escuro), ponto de opacidade automático no elemento mais baixo, espaço igual à volta da linha; 2 linhas no Editor 1.2.2 | 2ad7e8a (25 Dez, 02:31) |
| U-KIT-HELPERS-2 | seta 3D, boneco do visitante + chevrons no chão, setas de mover, contorno Playful | 0dd4f36 |
| U-KIT-HELPERS-3 | festas: encaixe (Rim), re-encaixe, objetivo de jogo (painel + estrelas / medalha / confetti), `TsStars`, Editor 1.2.7 Celebration | 799b22a |
| U-KIT-HELPERS-4 | todo o realce = a mesma moldura dourada (ecrã e parede), nada escurece | 6c4494d |
| U-HELPERS-SHOW → HELPERS-5 | folha final dos Helpers; defeitos corrigidos nos donos (corrida dourada, moldura na parede 5 pt, raios suaves) → página de revisão com 6 escolhas | 9b4726a, 9a5a031, c98a60a |
| U-KIT-ITEM | esqueleto da página do item (`TsItemPage`); Média passa a cliente fino | 999e321 |
| U-KIT-DOCKHEAD | cabeça da doca no mundo = barra de topo do kit; filtros abrem lisos (opção C); ‹ fecha filtros primeiro | 8a46b4b |
| U-CL-CARD-2 | cabeça do cartão (Peek/Half/Full/‹/menu) = barra de topo do kit; o ✕ e a faixa opaca saem | 2008d05 |
| U-KIT-USE-AUDIT | lista de tudo o que ainda é local por domínio (75 linhas) → `domains/app-tab/kit_use_audit.md` | 0ac27d4 |
| U-KIT-DOCK-ROOM | a doca acaba no topo da barra de navegação (disco incluído); cantos de baixo redondos | 62263af |
| U-ICONS-CARD | ícones do cartão só por função; 9 funções novas (time, accessibility, tickets, light, jump_to, grid, timeline, chat, chart) | fc9b46c |
| U-KIT-GESTURE (+ -2) | uma só peça de gestos (deslizar, premir/arrastar, pinça, carregar o Azu); 11 donos locais migrados; cancelar nunca toca; demo Gestures 1.2.7 | 01dd9ba, 242cbf1 |
| U-ICONS-DEMO | as demos pedem ícones por função; 5 funções novas (film, magic, phone, royal, motion) | 29633a9 |
| U-TOOLS-OWNER | `owner_lint`: uma função = um dono; cópia nova fica vermelha | 8b7dd07 |
| (Cartão) U-CL-CARD-3 A…C′ | o cartão passa para peças do kit (blocos, elementos, `TsNavBar` + Contents); kit ganhou TsRingMark, TsReadingLight, TsPageLink, TsAxis, `TsScrollPage.Over`… | a3d10cd…260c1de |
| Navegação / Definições | **nada novo** desde 25 Dez (último: U-NAV-LIST 22 Dez, U-SET1 22 Dez) | — |

## 2. Prints
- `img/kit-01.jpg` · **[MAQUETA] | [DEMO UNITY]** · U-KIT-TOPBAR-D, 25 Dez · O que avaliar: o degradê da barra de topo (só título · título+caminho · +2 botões · +filtros) nos 4 looks, sobre câmara · Estado: ✓ igual à maqueta rec.
- `img/kit-02.jpg` · **[DEMO UNITY]** · U-KIT-TOPBAR-D · O que avaliar: barra de topo sobre uma lista a rolar · Estado: ~ o texto que rola («1 November 1755») vê-se meio por baixo da linha do caminho (a barra chega a 0 em baixo). Decide se é aceitável.
- `img/kit-03.jpg` · **[MAQUETA C] / [APP UNITY]** alternados · U-KIT-DOCKHEAD + DOCK-ROOM, 27 Dez · O que avaliar: a cabeça da doca = barra de topo; filtros abertos presos por baixo; a doca acaba no topo da barra de navegação · Estado: ~ estrutura igual; a grelha não tem o mosaico grande da maqueta (Média); aberta, uma caixa branca do mini-plano aparece debaixo dos botões de topo à direita.
- `img/kit-04.jpg` · **[APP UNITY]** (parede Panorama) · U-KIT-HELPERS-5, 25 Dez · O que avaliar: a corrida de chevrons dourados + luz da borda (elipse vs contorno) e a moldura na parede (5 pt) · Estado: ~ a luz da borda ainda é discreta; a moldura na parede lê-se bem.
- `img/kit-05.jpg` · **[MAQUETA] em cima | [DEMO UNITY] em baixo** · U-KIT-HELPERS-3 · O que avaliar: painel do objetivo de jogo e o botão «Next» · Estado: ~ «Next» é o CTA do kit (contorno dourado), a maqueta tem pílula dourada cheia (escolha 3).
- `img/kit-06.jpg` · **[APP UNITY]** · U-KIT-HELPERS-5 · O que avaliar: setas 3D, boneco (esq. e diagonal) com chevrons no chão, chegada dourada, setas de mover · Estado: ~ seta 3D Premium pálida/achatada; diagonal do boneco lê-se mal (escolha 2); ✗ no Playful claro, o título do painel «St George's Castle» quase invisível (última linha).
- `img/kit-07.jpg` · **[DEMO UNITY]** página 1.2.5 Helpers · O que avaliar: as formas da luz da borda (0,25/0,35/0,5) e comprimentos da corrida lado a lado · Estado: ✓ é a folha de opções.
- `img/kit-08.jpg` · **[MAQUETA] | [DEMO UNITY + parede]** · U-KIT-HELPERS-4 · O que avaliar: a moldura de realce (cantos dourados, luz que corre uma vez, respirar), sem escurecer · Estado: ✓ forma; na parede o traço foi subido para 5 pt depois (ver kit-04).
- `img/kit-09.jpg` · **[DEMO UNITY]** página Icons · U-ICONS-CARD, 28 Dez · O que avaliar: cada palavra do cartão → o seu ícone, 4 looks (Playful em duotom) · Estado: ~ `timeline` fraco a 20 pt; `jump_to` quase igual a `download`.
- `img/kit-10.jpg` · **[DEMO UNITY]** antes|depois · U-ICONS-DEMO · O que avaliar: nada deve mudar (só o código) · Estado: ✓ igual.
- `img/kit-11.jpg` · **[APP UNITY]** antes|depois · U-KIT-GESTURE-2 · O que avaliar: aspeto igual; a mudança é de comportamento (arrastar comparador, gravador, régua do tempo) → só se avalia no tablet · Estado: ✓ igual.
- `img/kit-12.jpg` · **[MAQUETA] em cima | [APP UNITY] Média** · U-KIT-ITEM, 25 Dez · O que avaliar: esqueleto do item (painel ajustável, ecrã inteiro com ⌃, pontos, Animate) · Estado: ~ a avaliar no domínio Média (mesmo esqueleto).

## 3. Decisões a confirmar
1. **Folha final dos Helpers** (página de revisão `domains/rondas/helpers_final.html`, à espera desde 25 Dez): (a) luz da borda 0,5 · dourado · elipse (rec.); (b) diagonal do boneco — o teu olho, alternativa seta reta (kit-06); (c) «Next» = CTA do kit, não pílula cheia (rec., kit-05); (d) respirar do frame 0,55/0,14 manter (rec.); (e) traço na parede 5 pt (rec., kit-04); (f) raios do objetivo: manter, provar no tablet.
2. Ícones `timeline` e `jump_to`: desenhos novos (rec. sim, numa folha) — kit-09.
3. Barra de topo sobre página a rolar: aceitar o texto meio visível por baixo do caminho, ou subir o ponto de opacidade nas páginas de texto (rec. aceitar; o automático foi decisão tua) — kit-02.
4. Gestos: «carregar o Azu» 0,35 s ≠ menu 0,5 s ficam dois limiares (Arquiteto, Q1-Q5 pela rec.) — só no tablet.
5. Sub-row: badge do tipo escolhido e escolhas poço/período — tirar ou repor (BOARD, U-HEALTH, ainda aberta).
6. Barra principal: ✦ sobe 16 pt com «Guide» visível (decidido pelo Arquiteto 19 Dez, «confirma de manhã» nunca confirmado) — `navbar/_navbar.md` §2.
7. Barra do cartão: lista das secções (Guide·About·Stories·Media·Games·Visit vs MD-228 com Animate) e contraste 4,5:1 em vez de 7:1 (rec.) — `_navbar.md` §1. Pílula escolhida dc-15 vs «raised» → no relatório do Cartão.
8. Aviso com duas ações: face neutra nos dois botões (rec.) — `_app-tab.md` §7.
9. Folhas pendentes do Cartão que são do kit: traço do anel 0,1 (rec.) e luz de leitura mais larga + cor da família (rec.) — `TestEvidence/rounds/U-CL-CARD-3/kit_gaps.jpg`.

## 4. Estado do domínio
- **Kit (tab App): quase.** Esqueletos (página, item, folha, barra de topo, doca), ícones, Helpers, festas, moldura, gestos, separadores: feitos. Falta, por importância:
  1. Clientes que ainda não usam o kit: **Find** (F1-F5), **Guia** (cabeça do painel → `TsTopBar` com avatar, figura do Azu, sombra de carregar), **Tempo** (T1-T4: botões/régua/vidro), **entrada/Explore** (A1-A7, .uss com looks), **Parede** (marcadores, halo, linhas) → precisa primeiro de **U-KIT-WORLD-MARK** (peça de marcador + linha + porta de movimento no mundo; ainda não existe).
  2. **U-THEME-RENAME** (~900 nomes de tokens fora dos prefixos) — por planear.
  3. Sobras pequenas: U-ICONS-DEMO-2 (Pages/Sheet/Level4/Templates), `TsChipRow` espaço para sombra, desvanecer do `TsItemPanel`, etiquetas das teclas do `TsCommandRows`, telemóvel deitado no item, Playful `TsPanel` deixa ver através, ícones por língua, U-KIT-TOUCH-TOKEN.
  4. Não provado no aparelho: multi-toque, Helpers (custo das setas 26 ms no Editor), raios do objetivo, luz da borda ao sol.
  5. Vermelhos antigos com dono U-HEALTH-2 (HelpersOwnerTests ×2, ThemeValuesMatch, ComponentKitView ícone).
- **Navegação (barra + caminho): quase.** Caminho, lista do caminho, PathPage único escritor: feitos (22 Dez). Barra do cartão passou ao `TsNavBar` (C′, 29 Dez). Falta: as 2 perguntas do §1, ✦ do §2, `_todo.md` (Deformação ao vivo na barra do cartão, aro duplo Premium, NB-C2/C3), «results» do Find no caminho (com a Pesquisa).
- **Definições: aberto.** Só o registo de chaves (U-SET1, 40 chaves). **Sem Editor (U-SET2) e sem página (U-SET3)**; ~17 chaves sem leitor (Guia, Parede, voz, música). Prevista no plano global depois do Guia IA.
- **Defeitos vistos nos prints:** título do painel quase invisível no Playful claro (kit-06); caixa branca do mini-plano debaixo da cabeça da doca aberta (kit-03); seta 3D Premium pálida (kit-06); texto a rolar visível sob o caminho (kit-02, decisão).

## 5. Próximo sugerido
1. Tu respondes à folha dos Helpers (5 min) → fecha o domínio Helpers.
2. **U-KIT-WORLD-MARK** (marcador, linha e movimento no mundo no kit) — é a base natural do domínio «marcadores, regiões e animações no mundo» e desbloqueia U-CL-WALL.
3. Depois, as rondas U-CL-FIND / U-CL-GUIDE (cabeça) / Tempo / U-CL-SHELL para a baseline do kit_lint chegar a 0; U-SET2 → U-SET3 quando o Guia IA fechar.
