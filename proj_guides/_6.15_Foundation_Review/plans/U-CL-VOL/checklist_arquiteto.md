# U-CL VOL · checklist do Arquiteto (17 dez)
Abri cada imagem do plano ao lado das linhas de decisão (`decisions/app-tab.md`, `decisions/styles.md`). ✅ = está no plano e a imagem mostra-o · ⚠ = está, com nota · ❌ = falta.

## Maquetas decididas mais recentes → no plano?
| Componente | Maqueta decidida (vista por mim) | No plano | |
|---|---|---|---|
| Painel / vidro claro | `v7l/paineis_claro.jpg` B (linha branca em cima + aro dentro do fio escuro) | regra + linha «panel / glass» + imagem embutida | ✅ |
| Painel / vidro escuro | `v7l/paineis_escuro.jpg` A «aro + linha» | regra (números ST-55) + imagem embutida | ✅ |
| Painel na AR | `v7l/ar_claro.jpg` B, `ar_escuro.jpg` | linha «world bar» / «disc» + imagem | ✅ |
| Cartão sólido | `v7l/paineis_claro.jpg` + `opcoes_claro.jpg` B | linha «solid card» + imagem | ✅ |
| Cartão de nível 2 | `at1/u_cl/c4p2_item_zoom.jpg` (B aplicado, 17 dez), `c4_panels_item.jpg` col. B | linha «level-2 card» + imagem | ✅ |
| Botões | `at1/u_cl/c5_ctl_item.jpg` (17 dez) | linha «button» + imagem | ⚠ a folha marca REC = D no Premium escuro; a decisão AT-223 diz A → o plano segue o texto (A). Concordo. |
| Segmento escolhido escuro | `v7l/seg_escuro.jpg` A cinza aceso | linha «button» (ST-54) | ✅ |
| Discos | `c5_ctl_item.jpg`, `v7l/ar_claro.jpg` | linha «disc» | ✅ |
| Barras do mundo | `at1/u_cl/c3_zoom_premium_light.jpg` (sem auréola dourada, AT-216/217) | linha «world bar» + imagem | ✅ |
| Linha à mão Playful | `at1/u_cl/c1_line_a_zoom.jpg` (AT-210) | linha «Playful hand line» + imagem | ✅ |
| Rejeitado | `at1/u_cl/c4p2_study_pl.jpg` (f37 v3: linha cinza + sombra) | marcado «rejected» | ✅ |
| Hoje no Unity | `plans/U-CL-VOL/today_item_4looks.jpg` | imagem «today» | ✅ (vê-se: contorno cinza, sem brilho) |

## Decisões → no plano?
| ID | O que diz (curto) | Onde no plano | |
|---|---|---|---|
| AT-234 | volume = V7l B «linha com brilho», contorno mais grosso, claro em cima / escuro em baixo, todos os looks | regra «One rule» + todas as linhas + opção 2 | ✅ |
| AT-233 | faces planas; relevo só nas bordas | regra «face flat»; prova «face ≤ 2 %» | ✅ |
| ST-53 | claro B: linha 2 px + aro 1,5 px dentro do fio 30 % / 26 %, sombra mais funda | regra (números) | ✅ |
| ST-55 | escuro: sólido 50 + 13 %, vidro 85 + 24 % | regra (números) | ✅ |
| ST-54 | escuro, escolhido #48484E, linha 50 %, aro 20 % | linha «button» | ✅ |
| ST-56 | Unity ≤ 4 camadas | regra «code» | ⚠ o contorno graduado não pode passar das 4 camadas → mostrar a contagem nas folhas |
| ST-57 | «é aplicar no Unity também» | a ronda inteira | ✅ |
| ST-87 | claro suavizado (08 dez) | substituído por AT-234 (mais recente) | ✅ |
| AT-232 | painéis B, kind `nested`, anel aceso Playful | linhas painel / nível 2 / Playful | ✅ |
| AT-224 | B em todos os looks; brilho do lado da sombra; Playful escuro interior com mais brilho | linhas painel / nível 2 | ✅ |
| AT-223 | relevo dos controlos por look (Pl B, Pd A, Yl A + linha de brilho, Yd A) | linha «button» | ✅ (A no Premium escuro, ver acima) |
| AT-230 | controlos: sombra curta, sem sombra interior | linhas botão / disco | ✅ |
| AT-216 / AT-217 | brilho neutro nas barras; dourado só CTA + Guia | linha «world bar» | ✅ |
| AT-206 / AT-210 | Playful = linha à mão, nunca um aro liso | linha Playful: a linha fica o contorno, a luz graduada por dentro | ✅ |
| AT-203 / AT-207 | Premium escuro .94; nível 2 identificável | linhas painel / nível 2 | ✅ |
| AT-194 | sombras do tema tipadas | linha «data» | ✅ |
| Fora (cor, alfa, layout) | AT-221/222/231, ST-82..89, etc. | marcados «out» | ✅ |

## Crítica
- O plano cumpre o §3.5: uma imagem decidida por componente, as 4 dimensões, checklist de IDs, as 5 respostas.
- Um só dono (tokens do tema + `TsVolume`/`VolumeRule`); nenhuma página de domínio é tocada. Cumpre a regra «defeito corrige-se no dono da tab App».
- Falta uma maqueta que junte face plana com contorno grosso graduado (AT-233 + AT-234). O plano assume-o: a opção escolhida passa a ser essa maqueta.
- Notas para o build: (1) contagem de camadas ≤ 4 (ST-56) mostrada nas folhas; (2) o relatório repete a checklist com `[x]/[!]` e o print de cada ID; (3) o estudo f38 é reescrito a partir deste plano, nunca a partir dos valores da ordem anulada.

**Veredicto: aprovado → GO.**
