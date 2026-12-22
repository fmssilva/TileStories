# U-MD-E-AUDIT · Média bloco E (§20–§25: texto → parede, Guia a mostrar, sair a tocar, ainda não existe, ajuda da 1.ª vez, entradas): decidido vs Unity (22 Dez, só leitura)

Legenda: ✓ feito e provado · ~ parcial · ✗ falta · ? não verificado sem Unity · n/a.
Prova: código em `TileStories/Assets/Framework/` (`M/` = Media, `C/` = Card, `S/` = Services, `G/` = Guide, `W/` = Wall, `AS/` = AppShell); `IT` = `AS/Tests/PlayMode/`. Não corri Unity nem testes: "✓" = existe o código/teste com esse nome (lido por mim).
**Prints Unity** (`proj_guides/domains/media/unity/`, vi md-20, 21, 22, 23, 25): §20 `md-20.jpg` = a página do item com a pílula «On the wall» na **entrada de ponto/painel do item**, **não** o About do cartão; §21 `md-21.jpg` = Mini do Guia por cima da barra do item (só ⌃, sem ‹); §22 `md-22.jpg` = Mini de áudio na parede (capa, «3 of 3 · 0:39», progresso, ⏸, Guia, ⌃, ✕); §23 `md-23.jpg` = Coming soon, 4 looks; §25 `md-25.jpg` = Best of 1+2 depois dos Quick Facts, 4 looks; §24: README «Ainda não construída» (sem print). Maquetas: `screens/md-15-about.jpg`, `md-20-guide`, `md-24-media-mini`, `md-17-not-found`, `md-21-first-help`, `md-25-entries`.
**Achado central:** o bloco E está **quase todo feito** (§22 ✓, §23 ✓, §25 ✓) menos três peças: (1) o **About a ler sozinho e a pílula «on the wall» dentro do texto do cartão** (§20) e o toque que traz a peça à frente dependem da World page da média (**C-M1**); (2) o **Mini do Guia dobra com ‹ no Botão Guia** (§21, MD-531/533) não existe (`GuideShowRule.Moment` não tem `Fold`); (3) a **ajuda da 1.ª vez inteira** (§24, MD-240..242) não existe: nem `TsCountdownPill`, nem o grupo «Page help» no Guidance, nem a linha «Help for the visitor».
**Segundo achado:** várias linhas «Peças/Código» do doc estão erradas (ver `merge_list.md`): §22 usa `TsTransport` mas a Mini da média usa `TsIconButton`+`TsAvatarButton`; §21 e §24 não listam o `TsDemoHand` real; os prints Unity de §20 não mostram o que o §20 diz.

Classes/ficheiros que os docs pedem e **não existem** (grep `--include=*.cs` em `Assets/`, sem resultado): `TsCountdownPill` (`grep -rl --include=*.cs TsCountdownPill TileStories/Assets` → vazio), `GuidanceCatalog` (`grep -rl --include=*.cs GuidanceCatalog TileStories/Assets` → vazio), `Moment.Fold` (`grep -rn --include=*.cs 'Moment.Fold' Framework` → vazio; `enum Moment { Show, SpeechEnded, Up, Down, CardLeft }`, `G/Runtime/Rules/Ask/GuideShowRule.cs:11`), `PageHelp`/`FirstHelp`/`CoachMark` (grep `-E 'PageHelp|FirstHelp|first_help|CoachMark'` → só `PoiEditor` texto de Editor, nada em Runtime).

## §20 Texto com ligação para a parede (maqueta md-15)
| Feature / regra | Decidido (id) | Unity | Prova | Nota |
|---|---|---|---|---|
| Pílula-ligação com miniatura da imagem + «on the wall» (peça `TsPictureLink`) | MD-205, 285 | ✓ (peça) · ✗ (no About) | `S/Runtime/Ui/Components/Media/TsPictureLink.cs`; usada só na **entrada de ponto do painel do item** (`M/Runtime/Page/MediaItemPanel.cs:494`) e no teste `MediaItemPageSceneTests.cs:283,489`; `grep -rn --include=*.cs 'TsPictureLink' Card Guide Wall` → nenhum resultado: **o About do cartão não a desenha** | **G-E1** |
| Variantes: só miniatura com ↑ / miniatura na margem; linha do Editor 1.2.4 › Text link › Picture link | MD-205 | ✗ | a peça só tem a forma «Thumbnail + words»; EditorIndex sem «Picture link» (`grep -i 'Picture link' EditorIndex.json` → vazio) | opções, não pedidas: **Q-E1** |
| Glifo `onWall` (seta 45° a entrar nos azulejos) na pílula em vez de ↑ | MD-285 | ~ | `TsPictureLink` usa `TsIcon("next")` (seta ›), glifo `onWall` só em `M/Runtime/Page/MediaItemPage.cs:764` (botão) | G-E1 |
| Tocar na pílula = a peça vem à frente na parede com moldura dourada (`TsShowFrame`, 1,2 s) | MD-206 | ✗ | `W/Runtime/Show/WallShowTargets.cs` só resolve `marker`/`area` (l.17); não há peça de média na parede; `TsShowFrame` ✓ (kit) | depende **C-M1** (World page) |
| Tocar outra vez devolve a peça; fora do ecrã = guia de borda | MD-206 | ✗ | sem consumidor; `EdgeGuideRule` ✓ (C-M4) | **C-M1** + C-M4 |
| About no mesmo painel sobre a parede (doca) | MD-213, 510 | ? | o About do cartão existe (`C/Runtime/Blocks/About`); a pílula não | G-E1 |
| Ler sozinho: ▶ no topo do corpo; o texto rola ao ritmo (palavras/min do perfil; com voz, ao ritmo da voz); frase lida acesa | MD-193 | ✗ (no About) · ✓ (Guia) | `TsReadAlong` ✓ + `ReadAlongBandRule`; usado pela voz do Guia (`G/Runtime/Voice/VoiceReadAlong.cs`), pelo painel do item (`MediaItemPanel.cs:368`); **sem ▶ de leitura sozinha no About** (`grep -rn --include=*.cs -i 'AutoScroll\|ReadToMe\|read_alone' Framework` → vazio) | **G-E2** |
| Dedo na doca = pausa («Paused · let go to go on»), largar = continua 2 s depois (anel); ■ volta ao manual; nunca arranca sozinho (WCAG 2.2.2); Reduzir movimento | MD-193 | ✗ | `grep -rn -i 'let go to go on' --include=*.json Framework` → vazio | G-E2 |
| Carrosséis e legendas avançam com a leitura | MD-193 | ✗ | sem ligação | G-E2 |
| Peças: `TsPictureLink` ✓, `TsReadAlong` ✓ | MD-205, 193 | ✓ | kit.md linhas 67 e 111 | |
| Editor 1.2.6 · 1.2.5 (o doc) | — | ? | índice `ed:1.2.5`/`1.2.6` existem; nenhuma linha própria de «Picture link» ou «Read along (About)» | ver merge B-E2 |
| Dados: nada novo | — | ✓ | — | |
| Prova: `ReadAlongSceneTests`, `ShowPathSceneTests` | — | ~ | `IT/ReadAlongSceneTests.cs` (4 testes: a voz do Guia acende o bloco/Mini) e `ShowPathSceneTests.cs` (7: a mão do Guia percorre o cartão): **nenhum** prova a pílula nem o ler-sozinho do About | prova do doc errada |

## §21 O Guia a mostrar uma peça (maqueta md-20-guide)
| Feature / regra | Decidido (id) | Unity | Prova | Nota |
|---|---|---|---|---|
| Moldura dourada na peça mostrada (cantos `TsShowFrame`); o Mini diz o que mostra («SHOWING YOU» + frase) | MD-502, 537 | ✓ | `S/Runtime/Ui/Components/Show/TsShowFrame.cs`; `M/Runtime/Page/Pieces/PicturePiece.cs:21`; print `unity/md-21.jpg`; IT `GuideShowSceneTests` (`AShow_FoldsThePanelIntoTheMini_LightsThePoint…`, l.113) | |
| Resolver dos alvos de média `m:`/`d:`/`p:`; mostrar item = abre o item; ponto = a página vai ao ponto | MD-326, 411, 425 | ✓ | `M/Runtime/Show/MediaShowTargets.cs`; `Media/Tests/EditMode/MediaShowTargetsTests.cs` (4 testes) | |
| Mostrar uma **peça na parede** (nos azulejos) | MD-502, 206 | ✗ | `MediaShowTargets` não resolve nada na parede; só `WallShowTargets` (marcador/área) | **C-M1** |
| Mini do Guia: ⌃ abre a conversa | MD-531, 534 | ✓ | `GuideShowRule.Moment.Up` (`G/Runtime/Rules/Ask/GuideShowRule.cs:18`); `GuideShowDirector`; IT `…UpBringsTheChatBack` (`GuideShowSceneTests.cs:113`); print md-21 | |
| Mini do Guia: **‹ recolhe no Botão Guia** (a barra volta; Azu continua a falar no botão; cantos ficam) | MD-531, 533, 532 | ✗ | enum `Moment { Show, SpeechEnded, Up, Down, CardLeft }` sem `Fold`; print md-21 mostra só ⌃; MD-531 diz «⚠ precisa do OK do DC» | **G-E3** (dono Guide) |
| No ecrã o Mini fica **por cima da barra de itens**; no painel sobre a parede no **lugar dela** | MD-569 (vence MD-501 e MD-566) | ~ | `AS/Runtime/Rules/Router/RouterRule.cs:343-360` (`MiniReplacesBar`, `MiniInBar`/`MiniAbove`); `AS/Runtime/Data/AppShellSettings.cs:112` `miniPlayer = "bar"` (por omissão: no lugar da barra); IT `MiniSceneTests.AboveTheBar_TheBarStays…` (l.205). O doc/MD-569 pedem «por cima da barra de itens» **nas páginas da Média no ecrã**; o código decide por uma definição global (`main.miniPlayer`), não por página | **Q-E2** |
| Mini nunca tapa a peça nem os comandos; painel desce se tapar o alvo | MD-501, 502 | ? | `SheetStopRule` (do Cartão); não verificado na Média | |
| Peças `TsMini` ✓, `TsShowFrame` ✓ | — | ✓ | kit.md l.61, 71 | |
| Código `Media/Runtime/Show/` (`MediaShowTargets`) | — | ✓ | idem | |
| Editor 7.1 (Show while talking · «‹ folds it into the Guide button»; Mini position) | MD-542, 511 | ~ | `G/Runtime/Data/GuideDocument.cs:202` (Show while talking: Mini ‖ Stay); índice 7.1 «Mini position» (`EditorIndex.json`); a frase «‹ folds it…» só com **G-E3** | com G-E3 |
| Prova: `GuideShowSceneTests`, `MiniSceneTests` | — | ✓ | `GuideShowSceneTests` (7 testes, incl. prints em 4 looks l.263), `MiniSceneTests` (9) | |

## §22 Sair com a média a tocar (maqueta md-24-media-mini)
| Feature / regra | Decidido (id) | Unity | Prova | Nota |
|---|---|---|---|---|
| Mini com capa, marca, nome, «n of N · tempo», progresso com capítulos, ⏸/▶ | MD-274, 287, 389, 590 | ✓ | `C/Runtime/Audio/Screen/CardMiniFace.cs` (`_play` l.99, `_bar` l.111, `MediaLine` l.166); `M/Runtime/Rules/MiniPlayerRule.cs` (`MediaShows`, `MediaLine`); `Card/Tests/EditMode/CardMiniFaceMediaTests.cs` (3: `ItShowsTheCoverMarkTitleLine_PlayPauseUp_AndTheChapterMarks`); print `unity/md-22.jpg` | |
| A Mini só aparece sem página nem cartão abertos (por baixo do cartão continua sem Mini) | MD-274, 287, 491 | ✓ | `MiniPlayerRule.MediaShows`; `ItWantsTheMiniOnlyWhileTheMediaSoundShows_AndSomethingIsHeld` | |
| Tocar reabre no mesmo ponto | MD-590, 569 | ✓ | IT `MediaItemTimeSceneTests.LeavingWhilePlaying_TheMiniHoldsTheSound_AndUpBringsThePageBackAtTheSamePoint` (l.270) | |
| ✕ para | MD-590 | ~ | `CardMiniFace.OnClose` (l.210) + `CloseRequested`; sem teste do ✕ da Mini **de média** (os de `MiniSceneTests` são do cartão e da visita) | S, **G-E5** (prova) |
| Vídeo flutuante ao sair (opção, desligada por omissão) | MD-593 | ✓ | `FloatingVideo`, `item.leaving` (já no bloco B) | |
| Editor 1.2.9 › Leaving while playing | MD-590, 593 | ✓ | índice `app.design-system.media-kit.item-leaving` (decided); linhas `MediaKitRows` (bloco B) | |
| Peça `TsTransport` (doc) | — | n/a | a Mini da média usa `TsIconButton`+`TsAvatarButton` (`CardMiniFace.cs:99,101`); `TsTransport` só no Mini do Guia (`GuideMiniFace.cs:125,133`) | doc a corrigir (merge B-E3) |
| Código `MiniPlayerRule` | — | ✓ | `M/Runtime/Rules/MiniPlayerRule.cs` | |
| Dados «só na sessão» | MD-543 | ✓ | `MediaItemState`/estado da página, nada em disco | |
| Prova: `MiniSceneTests` (doc) | — | ~ | `MiniSceneTests` é do Mini do cartão/Guia; a da média é `MediaItemTimeSceneTests` + `CardMiniFaceMediaTests` | merge B-E3 |

## §23 Ainda não existe (maqueta md-17-not-found)
| Feature / regra | Decidido (id) | Unity | Prova | Nota |
|---|---|---|---|---|
| Página «Coming soon»: pílula dourada, ilustração do azulejo em falta, título «<nome> is still on its way», frase com o que há perto, CTA «See the palace's N» + Back, «The link came from …» | MD-488, 489, 509 | ✓ | `M/Runtime/Page/MediaItemPage.cs:448-475` (`DrawSoon`); palavras `md_soon_*` em `Media.words.json:182+`; IT `MediaItemPageSceneTests.ComingSoon_NamesTheLinksPoint_NeverAnId_AndItsCtaLandsOnTheGalleryInTheCard` (l.291) + 614; print `unity/md-23.jpg` (4 looks) | |
| Nunca um ecrã vazio; uma ligação para algo em falta abre o mais próximo | MD-409, 488, 523 | ✓ | `MediaService.Follow` → `MediaMissing` (`M/Runtime/Service/MediaService.cs:225-270`, `MediaState.cs:47`) | |
| Ligações partidas avisadas no Editor | MD-523 | ✓ | `LinkCheckRule.Broken` + `Media/Editor/MediaPointChecks.cs:52`; `MediaShowTargetsTests.Backlinks_AndBrokenLinks_ReadTheRegistry` (l.118) | |
| O Botão Guia fica, sem nota; se perguntas, responde com o que há perto | MD-509 | ? | `G` não verificado | |
| Peças `TsEmptyState`, `TsIllustration`, `TsBadge` (forma «Coming soon» de `States › Empty`, MD-489) | MD-489 | ~ | `TsIllustration` usado direto (`MediaItemPage.cs:453`), `Panel.ShowSoon` (`MediaItemPanel`) usa `TsEmptyState`; a pílula é `TsBadge`? (`TsBadge` não aparece em `DrawSoon`) | confirmar com o print: a pílula «COMING SOON» existe; origem por ler (**?**) |
| Cor do texto da pílula «Coming soon» (md-17 ≈ rgb 88,61,0 vs `--ts-gold-ink`) | — | ✗ | `_todo.md:5` («falta token `--ts-soon-ink`») | **Q-E3** (já aberto no `_todo`) |
| Editor 1.2.6 › States › Empty · 9.6 | MD-489 | ✓ | índice «States › Empty» com a forma «Coming soon» (`EditorIndex.json`, procurar «Coming soon»); 9.6 `MediaPointChecks` | |
| Prova: `MediaItemPageSceneTests` | — | ✓ | linhas 291, 360, 614 | |

## §24 Ajuda da primeira vez (maqueta md-21-first-help)
| Feature / regra | Decidido (id) | Unity | Prova | Nota |
|---|---|---|---|---|
| Grupo «Page help» do Guidance (7.4, kind App): um item por funcionalidade escondida; cada modelo de página declara os seus passos (alvo, gesto da mão, balão, frase do Azu) | MD-240, 242 | ✗ | `grep -rl --include=*.cs GuidanceCatalog TileStories/Assets` → vazio; só existe a fatia `ts.guidance.*` das visitas e das primeiras páginas (`G/Runtime/GuideRegistrations.cs:20-34`); `_3.8_guidance_plans` | **G-E6** (dono Guidance/Guia) |
| Mão que mostra o gesto no próprio sítio | MD-240 | ~ | `TsDemoHand` ✓ (kit.md l.48; `S/Runtime/Ui/Components/Show/TsDemoHand.cs`); usada pelo Guia (`GuideShowDirector`) e no Best of; sem passos de «Page help» | G-E6 |
| Pílula «Closes in N · Keep open» (anel que esvazia; some ao fim, com Keep open ou qualquer toque; Reduzir movimento = só o número) | MD-241 | ✗ | `grep -rl --include=*.cs TsCountdownPill TileStories/Assets` → vazio; EditorIndex tem «Countdown pill» (decided, mark «new (U-MD2b)»), kit.md sem a linha | **G-E6a** (peça do kit nova) |
| Quando: 1.ª abertura da página, depois de 1,5 s parado; 1× por visita e 2× para sempre; nunca sobre uma frase do Guia; nível de Tips (All · Essentials · Off) | MD-240, 505, 536 | ✗ | sem regra nem chave (`ts.guidance.*` não tem contadores por página; `grep -rn --include=*.cs 'tips_level\|TipLevel'` → vazio) | G-E6 |
| Lista inicial (filtro, pinça, arrastar então/agora, rodar 3D, Turn with the phone, See through, pega da folha, Read along, link com miniatura, Screen‖Wall) | MD-242 | ✗ | cada item existe como funcionalidade, nenhum como passo | G-E6 |
| Ordem DC-199: tu › painel aberto › Guia a falar › a mostrar › **ajuda da 1.ª vez** › oferta | MD-536 | ✗ | MD-536 «⚠ muda DC-199: precisa do OK dele» | **Q-E4** |
| Editor 7.4 (grupo Page help; «The coach mark» = *later*) e 1.2.8 › cada modelo › «Help for the visitor» (vista) | MD-240 | ✗ | `EditorIndex.json` 7.4 tem «The coach mark [later]»; `grep -i 'Help for the visitor' EditorIndex.json` → vazio | G-E6 |
| Peças `TsDemoHand` ✓ + `novo:TsCountdownPill` ✗ | — | ~ | ver acima | |
| Prova: «teste a criar com o ecrã» | — | ✗ | n/a | |

## §25 Entradas para a Média (maqueta md-25-entries)
| Feature / regra | Decidido (id) | Unity | Prova | Nota |
|---|---|---|---|---|
| No cartão: bloco com 3 mosaicos (1 grande + 2), logo a seguir aos Quick Facts (senão a seguir ao cabeçalho); wow a seguir ao Best of | MD-669, 676, 602 | ✓ | `C/Runtime/Blocks/BlockStackBuilder.cs:28,151`; `BlockStackBuilderTests.TheBestOf_SitsInAbout_RightAfterQuickFacts` (l.535), `WithoutQuickFacts_…` (546), `TwoOfAWowKind_AddTheWowBlock…` (568); `MediaHighlightsRuleTests` (9, incl. `Pick_TheLivingRoomPaintingSet_GivesExactlyThree`); print `unity/md-25.jpg` | |
| A frase «Discover every video, animation, 3D model and more about <place>»; «Explore all N» | MD-156 | ✓ | print md-25; `C/Runtime/Blocks/Media/GalleryBlockView.cs`; `MediaEntriesSceneTests.ExploreAll_OpensMediasGallery_AsASeeAllEntry` (l.138) | |
| Tocar em qualquer parte do bloco abre a galeria; um mosaico abre o seu item | MD-697, 684 | ✓ | `MediaEntriesSceneTests.TheWholeBestOf_OpensTheGallery_ATileOnlyItsItem` (l.163), `TheWholeStrip_…` (188) | |
| Só o primeiro (grande) toca sozinho; 3D/360 mostram o gesto da mão uma vez e descansam; fora do ecrã pausa; Reduzir movimento = parados | MD-156, 676 | ✓ | `MediaEntriesSceneTests.The3DAnd360Tiles_GetTheRingOnce…` (226), `OffScreen_TheRingPauses…` (259), `ReduceMotion_KeepsEveryTileStill…` (282); `Prints_Motion`, `Prints_ReduceMotion` (`MediaBestOfPrintsTests` l.223, 246) | |
| O Guia mostra o mosaico e abre-o | MD-537, 156 | ✓ | `MediaEntriesSceneTests.TheGuidesShow_OfABestOfRecord_WalksTheCardToTheTile_AndItsGoOpensIt` (l.209) | |
| «Best of» — destaques escolhidos pelo autor (`highlight`) primeiro, depois por tipo | MD-676 | ✓ | `M/Runtime/Data/MediaRecords.cs:36` `public bool highlight`; `MediaHighlightsRule` + testes | |
| Peças `TsMediaGrid` ✓, `TsDemoHand` ✓ | — | ✓ | kit.md l.48, 59; `GalleryBlockView` | |
| Editor 1.2.9 › Best of (Autoplay · Hand demo) · 3.3.4 | MD-156 | ✓ | `M/Editor/MediaKitRows.cs` (Hand demo), `MediaRecordRows.cs:22` (3.3.4), `MediaKitRowsTests`; índice «Best of: Autoplay» | |
| Print Unity nos 4 looks | — | ✓ | `unity/md-25.jpg` (4 looks, visto) + `MediaBestOfPrintsTests` (8 prints) | |
| «Explore all N» abre a caixa de luz de imagens até ao U-MD4b (N conta toda a média) | MD-597 | ? | `_todo.md:11`; a galeria já abre (`ExploreAll_OpensMediasGallery…`): pode estar superada | confirmar no merge (B-E5) |
| Nota do doc: o print junta 3 entradas; do meio (On tap) e da direita (§20) estão na forma antiga | — | n/a | `_media.md` §25 Notas | o print do §20 precisa de nova maqueta — G-E1 |

## Não verificado (honestidade)
- Sem Unity: nenhum teste corrido; «✓» = existe teste/regra com esse nome (grep em `*.cs`). Ausência = o nome não aparece em `Assets/`.
- Não li por dentro `GuidePanelHost`, `GuideMiniFace`, `CardMiniFace` (só as linhas citadas); a posição do Mini nas páginas da Média (MD-569) fica «~» até ver um print em página de ecrã com barra.
- Não verifiquei os 4 looks de md-20/21/22 contra a maqueta (só vi o que cada print mostra).
