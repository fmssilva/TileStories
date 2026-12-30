# merge_list · bloco B (item §6–§13): contradições, ids vencidos e linhas a apagar no fecho do bloco

Fontes: `D` = `proj_guides/domains/media/arquivo/decisions.md`, `M` = `domains/media/_media.md`, `T` = `domains/media/_todo.md`, `P` = `arquivo/media_plano_longo.md`, `F` = `arquivo/media_faseA.md`, `R` = `domains/media/unity/README.md`. Regra: o id mais novo ganha; decisões do dev de 21 Dez (um só vidro, sem etiquetas por omissão, tokens globais, barra de comandos a toda a largura, título do painel) vencem looks antigos. Não editei nada: isto é a lista para o fecho.

## A. Contradições vivas (a decidir ou a corrigir no `_media.md`)
| # | Velho | Novo (ganha) | Efeito | Onde |
|---|---|---|---|---|
| C1 | M §6 Nota «por baixo do título o print diz “Video · 0:55”; as decisões põem o caminho» (PERGUNTA) | MD-567 (caminho a partir do 3.º nível) + MD-554 (tipo·data na 1.ª linha do painel) + Unity: `MediaItemPage.LineOf()` põe tipo·data como subtítulo da barra, e md-07/08/09/10/11/12 mostram o caminho | o código faz as duas coisas conforme a profundidade (md-06/md-13 «Photo · 1662»; os outros o caminho); o painel repete tipo·data. Decidir uma regra e apagar a nota | M §6 Notas l.99; D MD-554, 567, 572 |
| C2 | M §6 Nota «o print mostra “0:12 / 0:55” sempre; MD-586 diz só ao arrastar» (PERGUNTA) | MD-586 (maquetas integradas sem tempo) + `_todo` l.6 (4) «seguido: a maqueta» | já feito: md-07 sem tempo; falta o OK do dev para apagar a pergunta | M §6 Notas l.101; T l.6 |
| C3 | M §6 «os 7 tipos» | código: 6 `MediaRecordKinds` (picture, video, audio, model, panorama, animation); «Then & now» = picture com `now` (`MediaKindsRule.ThenNow`) | o número do doc está errado (ou conta then&now à parte) | M §6 Comporta-se l.89 |
| C4 | M §6 «Dados `media/<id>.json`» | `places/<id>.json › media` (MD-109; `PlaceMediaSetDataTests`) | caminho de dados errado | M §6 l.93 |
| C5 | M §6 «Peças: `TsTopBar`…» | `PageView.Bar` = `TsPanelBar` (MD-570) | nome da peça diferente | M §6 l.90 |
| C6 | M §6 «O visitante volta a encontrar velocidade, legendas e ecrã ou parede como deixou (MD-651 a 654, 670)» | código: só `place.last` na sessão (`AppMediaHost.cs:307-333`: «lives for the session only, MD-402») | MD-670 (dev) mandou gravar entre visitas; a frase do doc é a decisão, o Unity não a cumpre | M §6 l.89; D MD-402, 651..654, 670 |
| C7 | M §7 «Ao voltar, pergunta “Continue / From the start”…» e §9/§10 «o tour também se retoma» | nenhum código/palavras (`Media.words.json` sem «continue») | decidido, por construir | M §7 l.107, §10 l.146; D MD-646, 662, 670 |
| C8 | M §7 «Capa no segundo 0:05 por omissão (MD-659)» | `MediaPreview` sem `cover_at`; capa = `PosterOf(Record)` | decidido, por construir | M §7 l.107; D MD-659, 670 |
| C9 | M §10 «o botão Plan abre a planta pequena, com a sala e a direção do olhar (MD-655 a 658)» | Unity: sem botão Plan; canto fixo com bússola+cone (MD-617); MD-642 (botão próprio) e MD-655 (Plan 1.º botão, Selecionado) por fazer | o doc descreve o que ainda não existe; a MD-617 (bússola) é o que existe | M §10 l.146; D MD-617, 642, 655..658 |
| C10 | M §10 Nota «FALTA: um print com a planta aberta» | só existirá depois de C9 | | M §10 l.154 |
| C11 | M §9 Peças `TsDemoHand` | a página do item usa `ModelPiece.Hint` («Drag to turn», MD-614); `TsDemoHand`/`DemoHandRule` só no mosaico (`MediaTileMotionRule`) | peça errada no doc | M §9 l.134 |
| C12 | M §9 «Cada parte tem um disco com número e cor» (MD-663) vs D MD-663 «cor do ponto automática pela ordem, com escolha no Editor (`MediaPoint.color`)» | `MediaPoint` sem `color`; só `MediaPart.color` | metade feita (partes), metade não (pontos) | D MD-663 |
| C13 | M §13 Peças `TsOpenRow` | `TsPictureLink` (MD-582; `MediaItemPanel.cs:500`) | o código não usa `TsOpenRow` na Média | M §13 l.187 |
| C14 | M §13 Nota «no print a moldura ainda é dourada. O que vale é a cor do ponto.» | Unity md-13: moldura na cor de acento do look (azul/branco), não cor por ponto | MD-667/671 feito só à superfície (sem `color` por ponto) | M §13 Notas l.194 |
| C15 | M §12 «Peças `TsAnimatedIcon`» | a Média usa `TsIconButton.Animate(...)` (MD-626); `TsAnimatedIcon` zero refs em `Media/Runtime` | nome da peça | M §12 l.174 |
| C16 | M §7–§13 «Prova: print ao lado deste» (maquetas `screens/md-03..08,16`) | `unity/md-07..13.jpg` são as provas; a numeração difere (maqueta md-03 = Unity md-07, md-04 = md-08, md-05 = md-09, md-06 = md-10, md-07 = md-11, md-08 = md-12, md-16 = md-13) | tabela de correspondência a pôr no doc final | M §7–13 |
| C17 | `T` l.6 (1) «md-23: o kit não tem o estado Selected ✓» e l.7, l.24, l.38 «Selected ✓ espera o dev» | `ButtonStateRule.FormChecked` já em `MediaItemPage.cs:535, 542, 566` (MD-607 fechada no código; não vi em que ronda) | o `_todo` está atrasado | T l.6, 7, 24; D MD-607, 629 |
| C18 | `T` l.6 (2) «See through na linha do antes e agora (md-07 vs MD-230)» | Unity mantém `see_through` em then&now (`KindCommandsRule`) e na foto | pergunta aberta; rec. do `_todo`: tirar. Decidir | T l.6; D MD-230 |
| C19 | M §12 «`AnimationViewRule`… Watch it come alive» e md-08 «luzes» | `Painter` sem pintor (MD-588): a animação fica parada | espera o U-MD9b; confirmar com o dev o que é «tocar» | D MD-588, 632 |

## B. Decisões vencidas (old → new), relevantes ao item
| Velho | Novo | Nota |
|---|---|---|
| MD-231 (rótulo «0:21 / 0:55» sempre visível) | MD-586 | tempo só na barra, no Mini e na linha da animação |
| MD-486 (cabeça com tipo·data, ex. «Photo · 1662») | MD-554, 567, 572 | prints md-12, md-16, md-17, md-23 antigos lêem-se com a cabeça do md-09 |
| MD-14/MD-472 (planta em palavras) | MD-617 (bússola+cone) → MD-642/655 (botão Plan) → MD-656/657 (planta do autor) | cadeia por construir a partir da 617 |
| MD-415 (toque no 3D/360) | MD-611 (`TapRule`) | |
| MD-469 (cores das partes) | MD-612, 647, 663 | |
| MD-484 vs MD-665 vs MD-667 (realce) | MD-671 (dev: moldura na cor do ponto quando toca; dourada só quando o Guia mostra) | |
| MD-566 (Mini substitui a barra) | MD-569 | |
| MD-501 (Mini substitui a barra de itens) | MD-569 | |
| MD-556 (`ClipLengthReader` em Média/Playback) | MD-563 (fica no Cartão) | |
| MD-478 (rótulos «When they fit») | MD-585 («Always» fixo por agora) | opção «When they fit» e linha 1.2 Buttons › Labels por fazer |
| MD-27/311 (um só leitor de vídeo) | MD-698 (pré-visualização sem som não conta) | |
| MD-613 (modelo das partes: arco de stock numa só malha) | já feito (U-MD8b) | |

## C. Linhas das fontes que ficam obsoletas no fecho do bloco B (apagar quando o §6–13 for reescrito)
| Ficheiro:linha | O quê | Porquê |
|---|---|---|
| `_media.md`:9 | «Perguntas tuas: §3, §6 (duas)… Prints em falta: §10, §26» | respondidas no fecho do bloco; §10 só depois da planta |
| `_media.md`:99, 101 | duas notas PERGUNTA do §6 | C1, C2 |
| `_media.md`:154 | «FALTA: um print com a planta aberta» | C10 (fica como gap, não como nota) |
| `_media.md`:194 | nota «no print a moldura ainda é dourada» | C14, MD-671 |
| `_media.md`:96 (`item-aspeto-looks.jpg`) | print velho de 4 looks | substituir por `unity/md-06.jpg` |
| `_media.md`:86–88, 104, 117, 130, 143, 157, 170, 183 | os 8 `screens/*.jpg` do bloco | trocar por maqueta | Unity (1 par por tipo) no doc novo |
| `unity/README.md`:25–55 | legendas §6–§13 | manter (são o índice dos prints Unity) |
| `_todo.md`:3 | «mostrar-lhe MD-459… ctx Media acima do limite…» | misto: MD-459 → gaps C1; o resto não é do bloco B |
| `_todo.md`:5 | tinta «Coming soon», cabeça do item vs md-09, ícone «antes e agora» | cabeça/ícone: ver audit §6; pílula é do §17 (bloco C) |
| `_todo.md`:6 (1)(2)(4) | Selected ✓ / See through / tempos | C17, C18, C2 |
| `_todo.md`:7, 9, 10 | U-MD6b-2, U-MD7b, U-MD7c (merge MediaFrame, tipo do painel, «1x» borda) | verificar um a um no fecho; muitos já feitos (MD-577..596) |
| `_todo.md`:8 | U-MD6b-3: `ZoomImage_CtrlWheelZoomsAboutThePointer` vermelho; md-16 painel mais baixo | testes do Cartão: fora do bloco B; a altura do painel em repouso: não verificada (ver gaps Q5) |
| `_todo.md`:11, 13–18 | MD-L3 (14 dez): Best of 1+2, short_name, Selected ✓, Explore all | Best of é §25 (bloco D), short_name ✓ (`PlaceData.short_name`) |
| `_todo.md`:20–27 | U-MD8b: mini-plano (MD-617), start_heading (MD-620), partes (MD-612), «Turn with the phone» stand-in, lista «In this picture» Half, cor Animate | 617/620/612 ✓ feitos; stand-in substituído por `FormChecked`; cor Animate → bloco C |
| `_todo.md`:38 | U-MD12c: sensibilidade do arrasto (`TurntableRule.DegreesPerPoint`) | `ModelPiece.DegreesPerUnit` ainda separada? ver gaps C-check |
| `arquivo/decisions.md`:587..597, 599..601 | MD-554..567 (cabeça/caminho/WORDS) | ids que o doc final cita |
| `arquivo/decisions.md`:603..635 | MD-570..596 (U-MD6b/7b/7c/8b/9a/b/12) | todos «feitos»; passam à secção «Decisões» do doc final por id, o resto some |
| `arquivo/decisions.md`:679..705 | MD-642..668 (estudo MD21) | ver gaps (M2..M5: ainda por fazer) |
| `arquivo/media_plano_longo.md`:17–29, 46–108, 125–133, 159–165 | «Página do item» + md-03..md-09, md-12, md-13, md-16 (texto dos ecrãs) | reescritos no §6–13 do `_media.md` |
| `arquivo/media_plano_longo.md`:391–415, 441–512 | blocos Unity U-MD6/7/8/9 + correções | o que está feito (ver audit) apaga-se; o que falta passa a gaps |
| `arquivo/media_faseA.md`:140–170 | §5.3 visualizador, §5.4 3D, §5.5 360, §5.6 zona | estudo de Fase A, vencido pelas decisões e prints |

## D. Cópias a juntar numa só (consistência para o doc final)
- Tabela «maqueta md-NN ↔ Unity md-NN» (C16) aparece em `_media.md` (screens), `unity/README.md` e `U-CL-PROP-MEDIA/final/`; fica só no README Unity.
- As 4 menções «Selected ✓ / Checked» (D MD-155, 607, 629; T l.6, 7, 24) → uma linha «Selecionado: forma Checked (MD-607), feita».
- Frases de dados: §6 «`media/<id>.json`» vs §7-13 «registo» → uma só: `places/<id>.json › media[]` (MediaRecord).
