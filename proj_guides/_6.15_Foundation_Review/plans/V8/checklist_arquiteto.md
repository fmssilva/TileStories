# V8 · checklist do Arquiteto (17 dez)
Abri cada imagem do plano ao lado das linhas de decisão. ✅ = está no plano e a imagem mostra-o · ⚠ = está, com nota.

## Imagens → no plano?
| Imagem | O que mostra | No plano | |
|---|---|---|---|
| As tuas 5 referências `design_examples/glass_panels/` | face plana; aro fino claro e graduado; reflexos nos cantos e no topo; sombra suave | «Base» + receita + opção A | ✅ |
| `v7l/paineis_claro.jpg` B, `paineis_escuro.jpg` A, `opcoes_claro.jpg` | a «linha com brilho» decidida | «Base» + opção B (tal e qual) + números na receita | ✅ |
| `plans/U-CL-VOL/today_item_4looks.jpg` | Unity hoje: contorno cinza, sem brilho | «Today» | ✅ |
| `at1/u_cl/c4p2_item_zoom.jpg` | painéis B e cartão de nível 2 | linhas Painel / Nível 2 | ✅ |
| `at1/u_cl/c1_line_a_zoom.jpg`, `c1_glass_all_light.jpg` | linha à mão a; vidro de leite do Playful | linha Playful (a linha à mão fica o contorno) | ✅ |
| `at1/u_cl/c3_zoom_premium_light.jpg` | barras do mundo (brilho neutro, sem dourado) | linha Barra do mundo | ✅ |
| `at1/u_cl/c4p2_study_pl.jpg` | linha cinza + sombra = rejeitado | «Rejected» | ✅ |

## Decisões → no plano?
| ID | O que diz | Onde | |
|---|---|---|---|
| AT-235 | o estilo das tuas referências; Playful = vidro + cartoon + linha à mão; página primeiro | a página inteira; Playful A com reflexos desenhados à mão | ✅ |
| AT-234 | linha V7l, contorno mais grosso e graduado | receita; opções A/B | ✅ |
| AT-233 | faces planas | receita (todas as opções) | ✅ |
| AT-224 / AT-232 / AT-207 / AT-203 | painéis B; nível 2 identificável; brilho do lado da sombra | linhas Painel / Nível 2 | ✅ |
| AT-206 / AT-210 / AT-211 / AT-213 | linha à mão; vidro Playful | linha Playful | ✅ |
| AT-216 / AT-217 | brilho neutro; dourado só CTA + Guia | Barra do mundo; só o anel do CTA é dourado | ✅ |
| AT-223 / AT-230 | relevo dos controlos; sem sombra interior | linha Botões | ✅ |
| ST-53 / 54 / 55 / 57 | números V7l | receita + opção B | ✅ |
| ST-56 | Unity ≤ 4 camadas | código por linha (aro, linha interior, reflexos, sombra = 4) | ✅ |
| ST-87 | suavizado (08 dez) | substituído pela AT-234 | ✅ |
| ST-05 | sem desfoque por trás | captura sem desfoque (o Unity não o desenha) | ✅ |
| AT-221 / 222 / 227 / 231 | paletas, escada de vidro, Guia | fora (mantidos) | ✅ |

## Crítica
- A pesquisa cobre o histórico todo, de 04 a 17 dez, com linha do tempo. Nenhuma decisão em falta.
- Um só desenho para todas as peças, as 4 dimensões em cada linha, a página entra no doc vivo da tab App (`#v8-vidro`) e não numa página nova.
- ⚠ Código: o contorno graduado já existe no Unity (`VolumeRule`, commit 4ca7187 do VOL). O plano tem de dizer «existe: VolumeRule» em vez de propor bordas por lado.
- ⚠ Ainda não há forma decidida para o reflexo do Playful. Fica como opção na página, e a tua escolha vira uma linha nova.
- As 4 perguntas do worker: aceito as 4 recomendações (secção no AT1, reflexo Playful como opção, `--ts-glass-glint` só como proposta, leitura de nível 2 / sólido).

**Veredicto: aprovado → GO.**
