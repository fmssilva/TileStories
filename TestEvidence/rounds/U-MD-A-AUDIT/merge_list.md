# merge_list · bloco A: contradições, ids vencidos e linhas a apagar no fecho do bloco

Fontes: `D` = `proj_guides/domains/media/arquivo/decisions.md`, `M` = `domains/media/_media.md`, `T` = `domains/media/_todo.md`, `P` = `arquivo/media_plano_longo.md`, `F` = `arquivo/media_faseA.md`, `R` = `domains/media/unity/README.md`. Regra: o id mais novo ganha; decisões do dev de 21 Dez (um só vidro, sem etiquetas por omissão, tokens globais, barra de comandos a toda a largura, título do painel) vencem looks antigos.

## A. Contradições vivas (a decidir ou a corrigir no `_media.md`)
| # | Velho | Novo (ganha) | Efeito | Onde |
|---|---|---|---|---|
| C1 | MD-688 / MD-701 «painel de filtros sólido (`TsPanel` solid) enquanto aberto» | Dev 21 Dez «um só vidro por look» (PL .70, PD .88, PlL .60, PlD .88, desfoque 0) | `_media.md` §2 «só é sólido enquanto está aberto (MD-701)» já não é verdade se o painel usa o vidro único. Verificar no código (`TsFilterPanel`) e reescrever a frase | M §2 (Comporta-se); D MD-688, 701 |
| C2 | M §4 «o contador "● N" conta só o que o filtro deixa ver (MD-702)» na galeria com parede | MD-699 (Arq 15 Dez): palavras do Field = «All items (N)»; «● N on the wall» só na cabeça da fita/doca baixa; Unity: doca alta sem ● N | M §4 e a maqueta md-02 («All · 12 · all time · ● 6») estão desatualizadas; a regra MD-702 só vale para a fita | M §4; D MD-388, 637 (vencidos por 699) |
| C3 | M §2 «períodos em poço afundado» / MD-148 (afundado por omissão) | MD-166 (elevado por omissão), MD-185 (teclas elevadas), MD-686 (UM painel com volume) | o poço do When é «elevado»; a palavra «afundado» em §2 vale só como opção do Editor (Well look) | M §2 «Fica» |
| C4 | M §3 «Sem datas, o item vai para o fim» | `TimelineLanesRule`: um registo sem `when` fica em nenhuma faixa (teste `AnUndatedRecord_IsInNoLane`); MD-449 põe os sem data no fim só na ordem Newest | a frase não tem id e o código faz o contrário | M §3 |
| C5 | M §3 «cabeçalho com o ano, o nome e uma linha até ao fim (opção B, AT-226)» | MD-692 (faces de md-11) e o cabeçalho de `TsPeriodHead` (pílula com moldura) | a linha final já não existe no Unity; a decisão B nunca foi revogada | M §3 |
| C6 | M §3 nota PERGUNTA «halo dourado no ano da parede» | Unity já usa a face de acento (`ts-period--cta` → `--ts-period-lit-face`) | pergunta respondida em código; falta o OK do dev e limpar a nota | M §3 Notas |
| C7 | M §1 «`TsMediaTile`» | `MediaTileView` (Media) | nome de peça que não existe com esse nome | M §1 Peças |
| C8 | M §2 «Sub-row, `TsSegmented`, `TsChip`» | código usa `SubRowView`, `TsFilterPanel`, `TsField`, `TsSegmented`; não há `TsChip` | lista de peças incorreta | M §2 Peças |
| C9 | M §2 Código `GalleryOrderRule` em `Media/Runtime/Page/` | `GalleryOrderRule` vive em `Framework/WallTime/Runtime/Rules/Gallery/` (MD-327) | caminho errado | M §2 Código |
| C10 | M §4 «6 pt entre a pega e a linha (MD-650)» | MD-264 (cabeça fina 60 pt, linha de 40 pt) + MD-650 (+6 pt) | compatível; só confirmar o valor do token `--ts-dock-head-gap` | M §4 |
| C11 | M abertura «Escolhas do Arquiteto que ainda não confirmaste»: vídeo alto em 2 filas (§1) · painel baixo numa linha (§5) · barra do filtro sem placa fechada (§2) · contador que segue o filtro (§4) · linha do tempo por períodos (§3) | o dev aceitou «tudo o que não comento fica aprovado» (D 12 Dez) e MD-678/700/701/702/703 já estão em Unity | a lista pode sair do doc depois de o dev confirmar em chat (bloco A fechado) | M linha 15 |

## B. Decisões vencidas (old → new), relevantes à galeria
| Velho | Novo | Nota |
|---|---|---|
| MD-05 (Mosaic ‖ Timeline, ≥2 tipos) | MD-51 → 168 («Grid»; Field-botão) | |
| MD-07 (chip «In <ano> ×») | MD-168 | |
| MD-51 (cabeça A, palavra «Grid») | MD-155, 184 | |
| MD-75 (pontos dos períodos = iconButton) | MD-168, 185 | |
| MD-99, 115 (Animations com botão na Sub-row) | MD-129, 131 | Animations só filtro |
| MD-120 (período V1 cabeçalho escuro) | MD-134, 185 | |
| MD-127, 150 (painel «pendurado» no aspeto da Sub-row) | MD-481, 688 (um só painel) | vencido também por C1 |
| MD-128 (tipos sem contagens; ordem 3D·360·Anim·T&N·Photos·Videos·Audio) | MD-168 (resumo no Field) e MD-683 (ordem do md-22) | ordem coincide |
| MD-130 (chip «… ×» na linha colapsada) | MD-168 | |
| MD-133 + MD-248 (colunas da doca vs pinça) | MD-271 → MD-280 | pinça do visitante ganha |
| MD-147 (`moments[]` novo) | MD-327 (momento = `TimeHighlight.zoom.stops`) | |
| MD-148 (When afundado por omissão) | MD-166 (elevado) | C3 |
| MD-149 (All no painel; linha 1 «Animations · 3 ×») | MD-168, 699 | |
| MD-388 (Field «All · 12 · all time · ● 6») | MD-637 → MD-699 | C2 |
| MD-480 (barra sem placa) e MD-696 (Timeline sobre a placa do painel) | MD-701 (mesma barra nua; sólido só aberto) | ver C1 |
| MD-627 (Playful sem traço à mão) ↔ prints ly_dock_300_yl | par [!] aberto na folha md-10 | falta decisão do dev |
| MD-637 «N media · ● N on the wall» na fita | continua em vigor (MD-699 só muda o Field) | |
| MD-662 / MD-670 (tempo de retomar) | n/a ao bloco A | |

## C. Linhas das fontes que ficam obsoletas no fecho do bloco A (a apagar quando o §1–5 for reescrito)
| Ficheiro:linha | Linha | Razão |
|---|---|---|
| M:5 | «Dois tipos de print. O §2 tem o aspeto final. Os outros são de peles anteriores…» | o aspeto final passa a vir dos 4 looks Unity de cada bloco; frase muda para o doc novo |
| M:15 | «Escolhas do Arquiteto que ainda não confirmaste…» (5 itens, 4 do bloco A) | resolvidas se o dev responder; C11 |
| M:13 | «Os planos U-MD que citam §2.3 ou §4…» | os planos U-MD já estão no arquivo; nota de arqueologia |
| M:17–83 | §1–§5 inteiros (prints de maqueta `screens/md-01-gallery-s.jpg`, `filtros.jpg`, `timeline.jpg`, `md-02-gallery-wall.jpg`, `md-28-dock-shrink.jpg`) | substituídos por texto limpo + print maqueta + print Unity 4 looks |
| M:57 | `> PERGUNTA:` halo dourado | C6 |
| T:3 | «mostrar-lhe MD-459 (linhas empilhadas nos Pontos)», «ctx Media acima do limite», «ElementMediaRule.FrameAspect = ItemFrameRule» | não são do bloco A; ficam para os blocos do item/Mini |
| T:7 | «U-MD6b-2: merge MediaFrame → TsMediaFrame…» | bloco B (item) |
| T:10, T:13–17 (MD-L3), T:20–27 (U-MD8b), T:29–39 (U-MD2b), T:41–48 (MD-L4/L5) | pontos soltos da galeria: Best of 1+2, `short_name`, Selected ✓, lightbox, disco ~30 pt vs 22, trilho, 2.ª linha, «1755 ⌃», prints ×2, Roomy, `LivingRoom` sem `when`, Playful compact com contagens, «Gold In place chip», «ordem do Story», «Explore all N», pega MD-650 | os que são do bloco A (U-MD2b: disco escolhido ~30 pt; Roomy; Playful Segmented com contagens; LivingRoom sem `when`; U-MD4b: onde fica a galeria, ↗ sem linha, Filter bar look só 2 looks) ou estão resolvidos (MD-638, 641, 637) ou ficam como gap (ver gaps.md). O resto fica para os seus blocos |
| R:5–27 | texto do README de Unity para §1–§5 (prints md-01…05) | passam a viver no doc final; o README fica só a apontar |
| D:44–47, 55, 57–58, 75–80, 99…, 127–134, 147–150, 166–168, 184–186 | linhas «galeria/filtros/períodos» já vencidas | só o arquivo guarda; no fecho nada a apagar do doc ativo, só mover o resumo para o `_media.md` |
| P, F | secções de galeria (U-MD2–U-MD5) | obsoletas por U-MD4b/U-MD5b/U-CL (não lidas linha a linha nesta ronda: ver gaps «não verificado») |

## D. Não verificado
- `media_plano_longo.md` (1129 linhas) e `media_faseA.md` (384) não foram lidos linha a linha; as decisões da galeria foram tiradas de `decisions.md` (que as resume com ids).
- «3.1.8» e «3.3.4» do Editor: confirmei as linhas `places.the-wall.the-wall-s-media.changes-gallery-*` em `EditorIndex.json`, não a numeração impressa.
