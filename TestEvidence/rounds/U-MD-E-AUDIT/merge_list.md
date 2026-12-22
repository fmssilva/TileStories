# merge_list · bloco E (§20–25): contradições, ids vencidos e linhas a apagar no fecho do bloco

Fontes: `D` = `domains/media/arquivo/decisions.md`, `M` = `domains/media/_media.md`, `T` = `_todo.md`, `R` = `unity/README.md`. Regra: o id mais novo ganha. Não editei nada.

## A. Contradições vivas (a corrigir no `_media.md` ao escrever o §20–25)
| # | Velho | Novo (ganha) | Efeito | Onde |
|---|---|---|---|---|
| B-E1 | M §20 Fica «About no mesmo painel… pílula no texto» e R §20 `md-20.jpg` como print do §20 | o print `unity/md-20.jpg` é a **página do item** (pílula na entrada de ponto), não o About do cartão | o §20 mostra uma prova que não é a dele; as peças ✓ mas o About não as usa (G-E1) | M §20 imagem «agora»; R §20 |
| B-E2 | M §20 Editor «1.2.6 · 1.2.5»; MD-205 «Editor 1.2.4 Components › Text link › Picture link»; MD-193 (leitura sozinha) sem linha de Editor | índice atual: 1.2.4 → 1.2.5 (Componentes) / 1.2.6 (Páginas) (AT-270); «Picture link» e «Read along (About)» não têm linha | números e linhas em falta | M §20 Editor; D MD-205 |
| B-E3 | M §22 Peças `TsTransport`; Prova `MiniSceneTests` | a Mini da média (`CardMiniFace`) usa `TsIconButton` + `TsAvatarButton` + `TsProgress`; `TsTransport` é do Mini do Guia; o teste da média é `MediaItemTimeSceneTests.LeavingWhilePlaying_…` (l.270) + `CardMiniFaceMediaTests` | peça e prova erradas | M §22 |
| B-E4 | M §21 Fica «‹ recolhe no botão do Guia, ⌃ abre a conversa» com Unity ✓ implícito | MD-531/533: ‹ dobra no Botão Guia — **não construído** (`Moment` sem `Fold`); o print md-21 só tem ⌃ | texto descreve o que ainda não existe | M §21 Comporta-se |
| B-E5 | M §21 «No ecrã, o Mini fica por cima da barra de itens» (MD-569) vs `AppShellSettings.miniPlayer = "bar"` por omissão (Mini no lugar da barra, MD-501) | MD-569 vence MD-501 e MD-566 (já «substituída por MD-569»); o código tem as duas, escolhidas por uma definição global | falta uma regra única de posição pela página (Q-E2) | M §21; D MD-501, 566, 569; `AppShellSettings.cs:112` |
| B-E6 | M §24 «Código: ainda não existe; é do domínio Guidance»; «Prova: teste a criar» | continua certo, mas o §24 só tem dois pontos de contacto com a Média (a mão e a pílula): a lista MD-242 é de **várias** páginas; M não diz que `TsCountdownPill` é kit novo para o App tab, com a linha «Countdown pill» já decidida no índice | classificar como pedido ao kit (G-E6a) e ao Guidance | M §24 Peças |
| B-E7 | M §23 Peças `TsEmptyState`, `TsIllustration`, `TsBadge` | o código usa `TsIllustration` em `DrawSoon` e `TsEmptyState` pelo `Panel.ShowSoon`; a pílula «COMING SOON» por conferir | só confirmar a origem da pílula | M §23 |
| B-E8 | `_todo.md:5` «pílula Coming soon: falta token `--ts-soon-ink`» (13 dez) | ainda aberto; sem decisão nova | pergunta ao dev (Q-E3) | T l.5 |
| B-E9 | `_todo.md:10` «md-25 = 1 grande + 2, MD-156 = 1 + 3»; M §25 «3 mosaicos (1 + 2)» | MD-602 (Arq 14 dez) e MD-676 «3 mosaicos, não 4» ganham sobre MD-156 («1 + 3») | linha do `_todo` obsoleta | T l.10 |
| B-E10 | `_todo.md:11` «Explore all N abre a caixa de luz de imagens até o U-MD4b» (MD-597) | `MediaEntriesSceneTests.ExploreAll_OpensMediasGallery_AsASeeAllEntry` (l.138): abre a galeria | provavelmente superada; confirmar e apagar | T l.11 |
| B-E11 | M §25 Peças `TsMediaGrid`, `TsDemoHand` | o bloco do cartão usa `GalleryBlockView` + `GalleryMediaLook`; `TsMediaGrid` é também da galeria | lista de peças curta (+ `TsMediaTile`?) | M §25 |
| B-E12 | M «Estado por bloco» E: «auditoria a correr» | auditoria feita (esta) | actualizar a linha | M l.14 |

## B. Decisões vencidas (id velho → novo): não ler no fecho
| Velho | Novo |
|---|---|
| MD-195, 197 (link no texto; cápsula) | MD-205 (pílula), MD-208 (cápsula); MD-222 já o regista |
| MD-406 (rótulo de ponto) | MD-484 (nenhum rótulo; entrada elevada) |
| MD-408 (nota no sítio) | MD-488 (Coming soon) |
| MD-501 (Mini no lugar da barra nas páginas da Média), MD-566 | MD-569 |
| MD-156 «1 + 3» tiles | MD-602, 676 «1 + 2» |
| MD-514/515 (caminho) | MD-539/540 (não é do bloco E) |
| Visita «Visit · stop n of m» (MD-503) | MD-532 «Step n of m» |

## C. Linhas das fontes a apagar no fecho do bloco (quando o §20–25 for reescrito)
| Fonte:linha | O quê | Porquê |
|---|---|---|
| `D` MD-205, 206, 240..242, 488, 489, 505, 509, 531..536, 569, 590, 669, 676, 697 | ids do bloco E | passam para o §20–25 limpo |
| `T` l.5, 10, 11 | pílula Coming soon (→ Q-E3 no §23), md-25 1+2, Explore all | B-E8, B-E9, B-E10 |
| `T` l.7 | «Mini por cima da barra de navegação vs maqueta que a substitui → MD-569/U-MD15» | B-E5 |
| `R` §20–25 | títulos e prints do bloco | substituídos pelos prints 4 looks novos |
| `M` §20–25 «Notas» e «### Notas» (md-25 «o print junta 3 entradas») | nota do print | passa a haver uma folha por entrada |
| `M` §24 | `novo:TsCountdownPill` como peça de página | kit (G-E6a) |
| `P` (`arquivo/media_plano_longo.md`) e `arquivo/media_faseA.md` | não li o resto: só as linhas de §20–25 por apagar no fecho | por conferir no fecho |

## D. Não verificado
- Não abri `arquivo/media_plano_longo.md` nem `media_faseA.md` linha a linha para o bloco E: o fecho deve fazer `grep -n 'md-15\|md-20\|md-21\|md-24\|md-25\|md-17' arquivo/*.md` antes de apagar.
