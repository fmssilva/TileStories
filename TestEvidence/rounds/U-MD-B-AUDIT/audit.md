# U-MD-B-AUDIT · Média bloco B (§6–§13, páginas do item): decidido vs Unity (21 Dez, só leitura)

Legenda: ✓ feito e provado · ~ parcial · ✗ falta · ? não verificado sem Unity · n/a.
Prova: código em `TileStories/Assets/Framework/Media/...` (abrev. `M/`; páginas `M/Runtime/Page/`, peças `M/Runtime/Page/Pieces/`, regras `M/Runtime/Rules/`); testes PlayMode em `Framework/AppShell/Tests/PlayMode/`: `MediaItemPageSceneTests` (IP), `MediaItemTimeSceneTests` (IT), `MediaItemPreviewSceneTests` (IV); EditMode em `M/Tests/EditMode`. Prints Unity (4 looks): `proj_guides/domains/media/unity/md-06..13.jpg` (origem `TestEvidence/U-CL-PROP-MEDIA/final/`). Não corri Unity nem testes: "provado" = existe teste com esse nome + print visto por mim.
Nota de método: a coluna Id usa o id mais novo que decide; «§» = secção de `_media.md`.

## §6 Página do item: base e aspeto (md-06.jpg Unity ↔ screens/item-aspeto.jpg)
| Feature / regra | Decidido (id) | Unity | Prova | Nota |
|---|---|---|---|---|
| Uma só página para os 6 tipos (picture · video · audio · model · panorama · animation; then&now é picture com `now`) | MD-247, 475 | ✓ | `MediaItemPage` + `KindCommandsRule`; prints md-06..12 | §6 diz «7 tipos»: o código tem 6 tipos de registo, «Then & now» é variante de picture (`MediaKindsRule.ThenNow`) |
| Cabeça: ✕ · nome · ⊞ (on the wall) · ‹; discos M (44 pt) | MD-577, 569 | ✓ | `view.Bar.SetDiscs("m")`; print md-06 | |
| Sob o título: **caminho** «Home › lugar › Media» a partir do 3.º nível; tipo · data só na 1.ª linha do painel | MD-567, 554, 572 | ~ | `MediaItemPage.LineOf()` = `FirstLine` (tipo · data) como **subtítulo** da barra; prints md-07..12 mostram caminho, md-06 e md-13 mostram «Photo · 1662» | duas coisas na mesma linha segundo a profundidade; a nota PERGUNTA do §6 (caminho vs «Video · 0:55») está por responder. O painel mostra também «Video · today · 0:55» → tipo/data duplicados. Ver gaps Q1 |
| Peça na moldura `TsMediaFrame`, moldura nunca mais achatada que 2:1, altura máx. (token `--ts-media-stage-tallest`) | MD-614, 616, ItemFrameRule | ✓ | `ItemFrameRule`, `ItemFrameRuleTests`; print md-06 | foto larga enche; foto alta usa a altura (md-13) |
| Comandos em dois andares (andar do tipo + barra base «slots») | MD-475, 230, 524 | ✓ | `TsCommandRows`, `KindCommandsRule`, `KindCommandsRuleTests`; prints | |
| **Barra de comandos à largura toda do painel** (TsCommandRows.Fill) | dev 21 Dez | ✓ | `Commands = new TsCommandRows { Fill = true }` (`MediaItemPage.cs:104`); print md-06: pílula larga com ◉ à esquerda e vazio à direita | o andar do tipo da foto tem 1 só botão (ver-através): fica uma pílula quase vazia, a confirmar com o dev (gaps Q2) |
| Slots base: Animate · Compose · On the wall (CTA dourado) · Full / Step in (360) | MD-341, 475, 626 | ✓ | `CommonSlotsRule`, `button.Animate(...)` ; GS IP `Full_ShowsItsCommands…`; print | ícones animados On the wall/Compose (MD-626) ✓ no código; só prova visual estática |
| Painel de texto: cabeça fina com pega e ⌄; título, texto, crédito, About, «On its tiles», «In this picture · N» | MD-478..489, 579, 631 | ✓ | `MediaItemPanel`; IP `AnItemsAboutBlocks_ShowInItsPanel…`; prints | |
| «How we know ›» escondido até haver sobreposição | MD-690 | ✓ | `MediaItemPanel` (sem a ligação) | a maqueta md-05/06 mostra-o; decisão vence |
| Barra de itens `TsItemBar` (miniaturas, «n of N»), deslizar abre o seguinte | MD-475, 520 | ✓ | IP `ASwipeOnTheItemBar_OpensTheNextItem_AndBackGoesOnePageBack` | |
| Passar de item não sai da página; cada item guarda ponto, scroll e tempo | MD-528, 516 | ✓ | `MediaItemState`, `MediaItemState.Copy`; IP `ASwipeOnTheItemBar…` | só sessão (MD-111) |
| Volta a encontrar velocidade, legendas, ecrã ou parede como deixou | MD-651..654, 670 | ✗ | grep `visitor.view` / registo de escolhas no Services: não existe; `AppMediaHost` só guarda `place.last` (ecrã/parede) na sessão | §6 «Comporta-se» promete-o; só ecrã↔parede existe, e só durante a visita (`AppMediaHost.cs:307-333`: «lives for the session only, MD-402») — MD-670 mandou gravar entre visitas. Ver gaps M1 |
| Mini-reprodutor ao sair com o som a tocar; sobe e volta ao mesmo ponto | MD-590, 569 | ✓ | IT `LeavingWhilePlaying_TheMiniHoldsTheSound_AndUpBringsThePageBackAtTheSamePoint` | pertence também ao §22 |
| Ecrã inteiro: comandos escondem-se e um toque traz de volta; ⌃ | MD-595, 523 | ✓ | `FullViewRule`; IP `Full_ShowsItsCommands_HidesThem_AndATouchBringsThemBack` | |
| Palavras do item num ficheiro próprio | MD-584 | ✓ | `M/Runtime/Words/Media.words.json` (90 chaves `md_*`) | |
| Editor 1.2.9 › Item page: Leaving · 3D stage · Point label · Full controls · Captions · Speeds | MD-591, 614 | ~ | `MediaKitRows.cs:70-79` (item-leaving, item-3d-stage, item-point-label, item-full-controls, item-captions, item-speeds) | Captions/Speeds só no nível App (as outras têm também a linha «This wall changes»); `invitations` existe nos dados (`MediaItemSettings`) e na `MediaKitRule` mas não tem linha de Editor (grep em `MediaKitRows.cs`: zero). 1.2.6 › Item page: não conferido |
| Dados `media/<id>.json` | — | ~ | os registos vivem em `places/<id>.json › media` (`MediaRecord`, `PlaceMediaSetDataTests`, `MediaRecordDataTests`) | o caminho do doc §6 está errado: não há `media/<id>.json` |
| Peças: `TsTopBar`, `TsMediaFrame`, `TsCommandRows`, `TsPanel`, `TsItemBar` | — | ~ | `MediaItemPage` usa `PageView.Bar` (`TsPanelBar`), `TsMediaFrame`, `TsCommandRows`, `TsPanel("glass")`, `TsItemBar` | o doc diz `TsTopBar`; o código usa a barra de página `TsPanelBar` via `PageView`. Confirmar nome |
| Código `Framework/Media/Runtime/Page/` (`MediaItemPage`, `MediaItemPanel`) | — | ✓ | ficheiros existem (798 + 541 linhas) | `MediaItemPage.cs` com 798 linhas: acima do que o resto do repo aceita? (a verificar com `code-health`, não aqui) |
| Looks: vidro único, sem cor/alfa próprios na Média | dev 21 Dez; G-E `KitUseGuardTests` | ✓ | prints md-06 nos 4 looks; `KitUseGuardTests` (Media) | |
| §6 Nota «tempos só ao arrastar» (MD-586) vs print «0:12 / 0:55» | MD-586 | ✓ | print md-07 sem tempo à vista; `TimeBar` com legenda ao tocar | feito como MD-586; apagar a pergunta do doc |

## §7 Vídeo (md-07.jpg ↔ screens/md-03-item-video.jpg)
| Feature | Id | Unity | Prova | Nota |
|---|---|---|---|---|
| Linha de capítulos (segmentos) por baixo da imagem, nomes numerados «1 The river» | MD-557, 561 | ✓ | `SegmentBarRule`+`SegmentBarRuleTests`; IT `ATapOnASegment_SeeksToItsChapter`; print md-07 | o atual mais alto/escuro |
| Comandos: velocidade «1x», ↺10, ▶/❚❚, ↻10, CC (+ ✓ quando ligado) | MD-587, 594, 607, 475 | ✓ | `KindCommandsRule`; IT `Video_PlusAndMinusTenMoveTheTime_OneXStepsTheSpeed_AndCCTogglesTheCaption`; print | forma Checked (✓) feita em `ButtonStateRule.FormChecked` (MD-607 fechada em código; `_todo` ainda diz que espera o dev) |
| Legenda sobre a imagem com CC; começam ligadas por omissão | MD-591 | ✓ | `item.captions`; IT acima; print (legenda na imagem) | |
| Nome do capítulo aparece 1 s | §7 | ~ | `ShowChapter(...)` em `MediaItemPage`; sem teste nomeado nem print | verificar que dura 1 s (não li o valor) |
| Painel: «Video · today · 0:55», «CHAPTER 2 OF 4», título, texto | MD-554, 561 | ✓ | print md-07 | «today» no lugar da data `when` (vem do `MediaWhenRule.HeadDate`) a confirmar |
| Ao voltar: pergunta «Continue / From the start» (>5 s e <95 %) | MD-662, 646, 670 | ✗ | grep: nenhuma palavra `continue`/`from the start` em `Media.words.json`; só `MediaItemState.At` (tempo em sessão) | decidido e não feito. Ver gaps M2 |
| Capa por omissão no segundo 0:05 (`preview.cover_at`) | MD-659, 670 | ✗ | `MediaPreview` só tem `image, from, to`; sem `cover_at` | |
| «Começa em» (`start_at`) | MD-661 | ✗ | sem campo; Editor 5.1 › Starts at não existe | |
| Pré-visualização do vídeo na galeria de–até 3–6 s sem som | MD-660, 698 | ✓ | `MediaPreview.from/to`, `VideoPreviewPool`; Editor «Preview» | |
| Vídeo flutuante ao sair (opção, desligada por omissão) | MD-593 | ✓ | `FloatingVideo`, `item.leaving` | |
| Editor 5.1 › Chapters · Transcript · Preview | MD-659..661 | ~ | `MediaRecordRows` (chapters, transcript, length, preview) | Cover / Starts at por fazer; Preview path (MD-660) não existe |
| Dados `chapters`, `preview` | — | ✓ | `MediaChapter {at, name, part}`, `MediaPreview` | |
| Peças `TsTransport`, `TsCommandRows` | — | ✓ | `TsTransport` na `VideoPiece`; `ItemPlayback` | |
| Código `SegmentBarRule`, `ChapterRule` | — | ✓ | ficheiros + testes | |

## §8 Áudio (md-08.jpg ↔ screens/md-04-item-audio.jpg)
| Feature | Id | Unity | Prova | Nota |
|---|---|---|---|---|
| Mesma página do vídeo; imagem = efeito de ondas · foto · carrossel · vídeo | MD-558, 562 | ✓ | `AudioPictureRule`+tests; `AudioPiece` (`TsIllustration` anéis + `TsVoiceWave`); print md-08 | efeito com disco da imagem (MD-593) ✓ |
| Botão «Words» (não «CC»); a frase lida fica acesa no painel | MD-591, 596 | ✓ | `KindCommandsRule.Words`; IT `Audio_ATapOnATranscriptLine_SeeksThere_AndThatLineLights`; `TsReadAlong` | print md-08 mostra a frase destacada |
| Toque numa linha da transcrição salta lá | MD-596 | ✓ | IT acima | |
| Painel segue a linha acesa quando passa a dobra; transcrição mostra até à acesa | MD-596 | ✓ | `MediaItemPanel` (`LitLine`); `TimeRowsTests` | |
| Em repouso a 1.ª linha do painel mostra o texto inteiro | — | ✓ | IT `Audio_AtRest_ThePanelsFirstLineShowsWhole` | |
| Carrossel muda com o capítulo; sem capítulos divide por igual | MD-562 | ✓ | `AudioPictureRuleTests` | |
| Velocidades «Narration · Wide · Off» (`item.speeds`) | MD-587, 591 | ✓ | `AudioSpeedRule` (via CardAudio), linha de Editor `item-speeds` | |
| Reduzir movimento = efeito parado | MD-558 | ✓ | `AudioPictureRule` | |
| Editor 5.1 › Image of the audio · Transcript | MD-558 | ✓ | `MediaRecordRows` image-of-the-audio, transcript | |
| Dados `registo do áudio` | — | ✓ | `MediaRecord.audio_picture`, `transcript`, `transcript_by_language` | |
| Peças `TsTransport`, `TsReadAlong`, `TsVoiceWave` | — | ✓ | idem | |
| Retomar / Continuar? | MD-646, 662 | ✗ | ver §7 | mesmo gap M2 |

## §9 3D (md-09.jpg ↔ screens/md-05-item-3d.jpg)
| Feature | Id | Unity | Prova | Nota |
|---|---|---|---|---|
| Modelo num palco 4:3 (`--md-model-aspect`), vidro do palco ver-através ou sólido (`item.stage_3d`) | MD-614 | ✓ | `ModelPiece`; IV `ADragTurnsTheModel…`; print md-09 | |
| «Drag to turn» = botão de vidro com glifo `turn3d` (só glifo em Full) | MD-614 | ✓ | `ModelPiece.Hint` (`md_drag_to_turn`); print | o doc lista `TsDemoHand`: não é usado na página do item |
| Linha de cima «Parts · 4» «Tour · 4» (botões com forma ligada) | MD-614, 607 | ✓ | `KindCommandsRule.Parts/Tour`; `PartsKey/TourKey` `FormChecked`; print | |
| Um dedo roda, dois aproximam, roda do rato faz zoom, toque duplo = vista de entrada | MD-14, 611 | ✓ | IV `ADragTurnsTheModel_NeverTheItem_TheWheelZooms_ADoubleTapIsTheEntryView`; `TurntableRule` | |
| Cada parte = disco com número e cor; a lista no painel usa os mesmos | MD-612, 647, 663 | ✓ | `PartsOverlayRule`+tests; IV `Parts_PaintsAndNamesEveryPart_ATapOnOneChoosesIt_ThePanelSaysIt`; print md-09 (discos ①② na lista) | paleta MD-612 por ordem de secção |
| Cor do ponto automática pela ordem, com escolha no Editor (`MediaPoint.color`) | MD-663 | ✗ | `MediaPoint` não tem `color` (só `MediaPart.color`) | gaps M4 |
| Lista «In this picture» / partes só com Parts ligado | MD-618 | ~ | md-09 mostra a lista «IN THIS PICTURE · 2» com Parts desligado (Parts · 4 sem estado ligado) | o MD-618 diz que só aparece com Parts ligado; o print mostra-a em repouso. Confirmar qual vale |
| Visita (Tour): passos com as palavras do painel, acaba | MD-14, 495 | ✓ | IV `Tour_StepsThroughItsStops_WithThePanelsWords_AndEnds`; `ModelTourRule` | |
| Retomar a visita guiada deixada a meio | MD-646, 662, 670 | ✗ | sem estado de visita guardado | M2 |
| Pontos do modelo (`at`/`part`) = `TsPointMarker` sobre o palco, escondidos atrás do modelo; toque = `PointTapRule` | MD-619 | ✓ | IV `ThreeD_ItsPoints_AreMarkersOnTheModel_ATapRaisesItsEntry` | |
| Luz do palco roda com quem olha | MD-615 | ✓ | `IPreviewParts.ViewerLight`; print md-09 (modelo bem iluminado) | |
| Linha base: Animate · 2 · Compose · On the wall · Full | MD-341 | ✓ | print | a maqueta tem também «MAKE IT YOURS» no painel (convite Compose); Unity mostra «On its tiles / Lay it where it was painted» noutro registo; ver nota convites abaixo |
| Convites no painel («On its tiles», «Make it yours») e `item.invitations` | MD-L2, `InviteBlocksRule` | ~ | `InviteBlocksRule`+tests; md-09 não mostra convite no ecrã visível, md-06/07/08/10/11 mostram «On its tiles» | «Make it yours» da maqueta md-05 só se vê pelo Compose (convite) quando houver; sem print |
| Editor 5.1 › 3D model (Entry view · Parts · Tour) · 1.2.9 › 3D stage | — | ✓ | `MediaModelPanoramaRows` (ModelEntry, ModelSize, ModelStands, ModelParts, ModelTour); `item-3d-stage` | |
| Dados `model` | — | ✓ | `MediaModel {entry_view,size_m,stands,parts,points,tour}` | |
| Realce de partes: moldura de câmara na cor da parte (MD-667/671) | MD-667, 671 | ~ | `TsShowFrame` existe (PicturePiece); no 3D só discos/tinta+fantasma (`PartsOverlayRule`) | confirmar se o 3D deve usar a moldura (MD-667 «no 3D a parte pode ser um sub-modelo com moldura») |
| Modo de realce por item (`points_look`: Automático · Contorno · Sombra · Holofote · Tinta · Brilho · Levantar) | MD-647, 665 | ✗ | sem campo nem linha de Editor | gaps M5 |

## §10 360° (md-10.jpg ↔ screens/md-06-item-360.jpg)
| Feature | Id | Unity | Prova | Nota |
|---|---|---|---|---|
| Janela sobre o vidro do palco (`--md-pano-aspect`), nunca preta | MD-616 | ✓ | `PanoramaPiece`; print md-10 | |
| Arrastar olha, pinça = campo de visão, toque duplo = vista de entrada | MD-616 | ✓ | IV `ThreeSixty_InAWindow_ADragLooksAround…` | |
| «Turn with the phone» (botão com rótulo; ligado ✓) + giroscópio | MD-616, 607 | ✓ | `TurnKey` `FormChecked`; IV `TurnWithThePhone_ASimulatedSensorTurnsTheView_StepInIsFull`; `PanoramaGyroRule` | print: pílula larga com o botão à esquerda e o resto vazio |
| Etiquetas para as salas ao lado («Chapel ›») | MD-14, 619 | ✓ | `MediaLink`; IV `ThreeSixty_APointRaisesItsText_ThePathPointGoesToItsView`; print | |
| Pontos do 360 com número (miniaturas recortadas na direção) | MD-619 | ✓ | `MediaPointRule`; print | |
| «Step in» passa a ecrã inteiro | §10 | ✓ | `CommonSlotsRule.StepIn`; IV acima | |
| Botão **Plan** (1.º da linha, Selecionado por omissão, lembrado); sem planta o botão não aparece | MD-642, 655 | ✗ | grep `md_plan`/`Plan` botão: nada; o canto mostra `TsMiniPlan` (bússola com cone) sempre | o §10 («o botão Plan abre a planta pequena») não está feito; gaps M3 |
| Mini-planta em baixo à esquerda: bússola + cone | MD-617 | ✓ | `TsMiniPlan`, `PanoramaPlanRule.Cone`; `MiniPlanViewTests`; print md-10 (canto esq.) | |
| Planta do autor (`media.plans[]`, `panorama.on_plan {plan,x,y}`), chips de piso, tocar abre a grande | MD-656, 657, 644 | ✗ | grep `plans`/`on_plan`: nenhum | M3 |
| Grupos/ordem de vistas («UPPER FLOOR · 1 OF 5»), norte | MD-14, 495 | ✓ | `PanoramaGroupRule`+tests; `MediaModelPanoramaRows` (name, group, order, north); print | |
| O tour também se retoma onde ficou | MD-646, 670 | ✗ | M2 | |
| `start_heading` sai do bloco e vai para o registo | MD-620 | ✓ | `MediaRecordsMove`; `MediaRecordsMovePanoramaTests` | |
| Print com a planta aberta | §10 Nota | ✗ | n/a — depende da planta (M3) | |
| Editor 5.1 › 360 view (Name · Group · Order · North) | — | ✓ | linhas ViewName/Group/Order/North/PanoEntry | |
| Dados `panorama` | — | ✓ | `MediaPanorama` | falta `on_plan` |

## §11 Então e agora (md-11.jpg ↔ screens/md-07-item-then-now.jpg)
| Feature | Id | Unity | Prova | Nota |
|---|---|---|---|---|
| Duas imagens com o ano de cada lado («1750» · «Today») | MD-110 | ✓ | `ThenNowPiece` (`TsCompare`); print md-11 | |
| Slide ‖ Fade (`TsSegmented`) | MD-110, 581 | ✓ | `SlideFade`; `ThenNowRule` | |
| Arrastar a pega compara | MD-110 | ✓ | `TsCompare` | sem teste nomeado nas três suites de item (procurar em testes do kit `TsCompare`) |
| Botão «ver através» na linha do antes e agora | MD-230 vs maqueta | ~ | `KindCommandsRule` põe `[slide_fade, see_through]`; print md-11 mostra ◉ | `_todo` (linha 6, Q2): a maqueta não o mostra, rec. tirar. Por fechar |
| Na parede, deita-se por cima dos azulejos | MD-15, 575 | n/a | pertence ao §14 (bloco C) | |
| Um só deslizador entre página do item e cartão | MD-581 | ✓ | `ThenNowRule` | |
| Editor 5.1 › Now (then & now) | MD-110 | ✓ | `MediaRecordRows` P+"now" | |
| Dados: registo com as duas imagens (`then_now.now`) | — | ✓ | `MediaThenNow {now,…}` | |
| Prova própria do then&now em teste | — | ~ | só prints (`Prints_*`) e `MediaItemPageSceneTests` genérico; sem teste «Compare» nomeado | |

## §12 Animação (md-12.jpg ↔ screens/md-08-item-animation.jpg)
| Feature | Id | Unity | Prova | Nota |
|---|---|---|---|---|
| A animação toca por cima da mesma imagem; só muda a linha de cima: barra de tempo + «Style» | MD-116, 139, 588 | ✓ | `AnimationOverlay`, `AnimationViewRule`; print md-12 (▶ + scrubber «0:09 / 0:20» + Style) | desenho por costura `Painter`: sem pintor o quadro fica parado (MD-588): em Unity o que se vê é a imagem parada |
| Tocar em Animate arranca a 1.ª e desliza o painel até «Watch it come alive · N» | MD-139, 153, 560 | ✓ | IT `Animate_PlaysTheFirstOverThePicture_SwapsTheKindRow_AndScrollsThePanelToTheList`; print | opção `animate.scrolls_to_list` ✓ |
| Lista de animações com ▶/❚❚, «Again», loops/«plays once · 1755» | MD-559, 589 | ✓ | `TsListRow` Expanded/Progress; `AnimationViewRule` | |
| Luzes da animação (md-08) | MD-588, 632 | ✗ | adiado para U-MD9b (`Painter` sem pintor) | gap «check»: o que o dev quer ver |
| Ícone Animate animado (6 frames, 0,9 s) | MD-626 | ✓ | `button.Animate(IconOf(...))` | |
| Selecionado ✓ no Animate | MD-607 | ✓ | `slot.Strong = AnimateSelected`, `FormChecked` | md-12 mostra um ✓ pequeno no disco de Animate |
| Cor da família `animate` (`--ts-family-animate`) e barra | MD-623, 632 | ✗ | `_todo` U-MD8b: adiado ao U-MD9b | pertence ao bloco C/Animate |
| Editor 1.2.9 › Animate · 5.1 › Animation | MD-560 | ✓ | `animate-plays-first`, `animate-scrolls-to-list`, `animate-filter`, `animate-view`; `AnimateEditorRowsTests` | |
| Dados `animation` | — | ✓ | `MediaAnimation {base,owner,preset,styles,loops}` | |
| Peças `TsAnimatedIcon`, `TsListRow` | — | ~ | `TsListRow` ✓; `TsAnimatedIcon` não é referenciado na Média (o `TsIconButton.Animate` faz o papel) | nome do doc |

## §13 Foto, pontos e ligações (md-13.jpg ↔ screens/md-16-points-links.jpg)
| Feature | Id | Unity | Prova | Nota |
|---|---|---|---|---|
| Números na imagem iguais aos do texto; o escolhido enche-se e abre a sua entrada no painel | MD-467, 664 | ✓ | `TsPointMarker`; IP `APoint_ChoosesIt_AndTheSamePointAgainLetsItGo`; print md-13 (② enchido + entrada «2 OF 2 The Torreão») | |
| Foto larga enche a moldura; foto alta usa a altura toda | MD-614 | ✓ | `ItemFrameRule` | |
| Moldura do ponto escolhido na **cor do ponto** quando é o visitante que toca; dourada só quando o Guia mostra | MD-667, 671 | ~ | `PicturePiece.Chosen` = `TsShowFrame`; print md-13: moldura azul (cor Premium) | sem cor por ponto (`MediaPoint.color` ✗, MD-663): a «cor do ponto» é a automática por ordem. Print Premium escuro: moldura branca |
| Um ponto pode levar a outro item (`opens`) e voltar (backlink) | MD-336, 489 | ✓ | `BacklinkRule`, `PointTapRule`; `MediaPointRuleTests` | |
| Ligação cujo destino não existe: nomeia a página pelo nome do ponto, nunca um id; CTA «See the palace's 11» | MD-523, 689, 605 | ✓ | IP `ComingSoon_NamesTheLinksPoint_NeverAnId_AndItsCtaLandsOnTheGalleryInTheCard`; `short_name` em `PlaceData` | pertence ao §17 também |
| Regiões em todos os tipos: caixa na foto; caixa + `time` no vídeo/animação; sítio no 360; nós no 3D | MD-664 | ~ | `MediaPoint.rect/time/at/yaw/pitch`; `RegionRectRule`; marca na barra de tempo não vista | a caixa na foto ✓ (print md-13); `time` nos dados ✓, sem prova de «marcado na barra» nem do realce no vídeo |
| Cor do ponto escolhida no Editor (5.1 › Points & links › Colour · Shown) | MD-663, 664 | ✗ | `MediaPointRows` sem Colour/Shown | M4 |
| `points_look` por item | MD-665 | ✗ | idem §9 | M5 |
| Etiqueta do ponto (1.2.9 › Point label) | — | ✓ | `item-point-label` | |
| Editor 5.1 › Points & links (linhas empilhadas, MD-459) | MD-459 | ~ | `MediaPointRows` (PointsRow, LinkedFromRow); `MediaPointsRowTests`, `MediaPointChecksTests` | `_todo` linha 3: «mostrar-lhe MD-459» |
| Dados `points` | — | ✓ | `MediaPoint` | |
| Peças `TsPointMarker`, `TsShowFrame`, `TsOpenRow` | MD-582 | ~ | `TsPointMarker` ✓, `TsShowFrame` ✓, **`TsOpenRow` não usado**: a entrada usa `TsPictureLink` (`MediaItemPanel.cs:500`) | nome do doc a corrigir |
| Pontos do tempo (vídeo/animação) MD-415/437 | MD-415, 437 | ✗ | `_todo` U-MD7b: «ronda própria» | |

## Resumo
§6: 19 linhas, 12 ✓, 5 ~ (subtítulo do caminho, comandos de 1 botão, nome `TsTopBar`, `media/<id>.json`, Editor Captions/Speeds), 1 ✗ (preferências do visitante), 1 n/a-ish.
§7: 13 linhas, 8 ✓, 1 ~, 3 ✗ (Continuar?, `cover_at`, `start_at`).
§8: 12 linhas, 11 ✓, 1 ✗ (retomar).
§9: 16 linhas, 10 ✓, 3 ~, 3 ✗ (cor de ponto, `points_look`, retomar a visita).
§10: 15 linhas, 9 ✓, 6 ✗ (botão Plan, planta do autor + dados, retomar, print da planta).
§11: 9 linhas, 6 ✓, 2 ~, 1 n/a.
§12: 10 linhas, 7 ✓, 1 ~, 2 ✗ (luzes, cor da família: bloco C).
§13: 12 linhas, 6 ✓, 4 ~, 3 ✗ (cor do ponto no Editor, `points_look`, pontos no tempo).
Fora de §6–13 mas tocado: Plan, Continuar?, preferências do visitante, cover/start → falta o `Words` correspondente.
