# gaps · bloco A (galeria §1–§5): o que falta, por prioridade

Tamanho: S = 1 dono, padrão existente; M = feature dentro de padrões; L = peça nova do kit / dado novo.

## MUST (decidido e a faltar)
| # | Gap | Decidido em | Recomendação | Tam. |
|---|---|---|---|---|
| M1 | Timeline: registos sem data desaparecem (nenhuma faixa). O doc §3 diz «sem datas, vai para o fim» | `_media.md` §3 (sem id); MD-449 só para a ordem | Fim da lista: faixa final «Undated» (ou «Elsewhere») só quando houver sem data; teste em `TimelineLanesRuleTests` (hoje afirma o contrário) | S |
| M2 | Cabeçalho de período sem a linha até ao fim (opção B, AT-226) | `_media.md` §3, AT-226 | Acrescentar o fio a `TsPeriodHead` (kit, App tab), nunca na página. Se o dev prefere a pílula atual (MD-692), apagar a frase no doc em vez | S |
| M3 | Vídeo alto (2 filas) e áudio em linha larga sem print final nos 4 looks | MD-678 | Mostrar os dois no md-01 (dados do lugar de demo com ≥1 vídeo no início e 1 áudio) | S (só prints) |

## CHECK com o dev (ambíguo ou depende dele)
| # | Pergunta | Rec. | Tam. |
|---|---|---|---|
| Q1 | Painel de filtros aberto: sólido (MD-688/701) ou o vidro único de 21 Dez? | vidro único do look, sem 2.ª superfície; apagar «sólido» do doc | S |
| Q2 | Contador «● N» na doca alta (maqueta md-02): voltar ou ficar só na fita (MD-699)? | ficar só na fita; tirar do §4 e da maqueta | S |
| Q3 | Halo dourado vs face de acento no ano da parede na Timeline (nota §3) | face de acento, como já está | S |
| Q4 | Playful: Segmented compacto com traço à mão (print ly_dock_300_yl) ou sem (MD-186/627) | sem traço (decisão mais nova) | S |
| Q5 | `_todo` U-MD2b: disco do período escolhido ~30 pt (print) vs 22 pt (MD-185); trilho pálido vs bege | 22 pt (token único) ou ler da maqueta md-22; decidir no print final 4 looks | S |
| Q6 | «Roomy» na cabeça da doca (MD-264) | largar (sem print) | S |
| Q7 | 2.ª linha do período (1755 ⌃) fechada por omissão (MD-147) e maqueta mostra-a aberta | manter fechada por omissão; juntar um print «aberta» ao §2 | S |
| Q8 | Pega do painel (md-02) não se vê no print Unity 4 looks (`unity/md-04.jpg`) | confirmar no print grande; se falta, kit `TsSheet` | S |
| Q9 | O que acontece a «Explore all N» e ao «bloco Best of» fora do bloco A (ligações do §1 ao About) | tratar no bloco do cartão | — |

## DROP (vencido; limpar no fecho)
| # | Item | Porquê |
|---|---|---|
| D1 | «Escolhas do Arquiteto» da linha 15 do `_media.md` (vídeo alto, painel baixo numa linha, barra sem placa, contador, grelha por períodos) | já em Unity e aprovadas por omissão (D 12 Dez) |
| D2 | `TsMediaTile`, `TsChip`, `GalleryOrderRule` em `Media/…/Page/` no §1–§2 | nomes errados (merge_list C7–C9) |
| D3 | Linhas MD-127/148/150/130/149/388 etc. | vencidas por 168/184/481/699 |
| D4 | «Period keys» sublinhado com brilho / pílulas de contorno (MD-185 opções) | só se o Editor as tiver; não há linha de Editor (ver não verificado) |

## Não verificado (honestidade)
- Sem Unity: nenhum teste corrido; «✓» = existe teste/regra com esse nome + print visto.
- Editor 1.2.4 › Sub-row › **Well look** e **Period keys** (Raised/Glow/Outline) e Segmented › Compact (MD-185/166/186): há nós `sub-row-well-look` e `sub-row-period-keys` no índice (`EditorIndex.json:5952, 5980`), mas não abri os handlers.
- Pontos de quebra, token `--ts-dock-head-gap` (6 pt): não conferi o valor.
- `compile.py`/`kit_lint` não corridos (nada foi editado).
