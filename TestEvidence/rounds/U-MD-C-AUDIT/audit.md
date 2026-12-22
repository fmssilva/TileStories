# U-MD-C-AUDIT · Média bloco C (§14–§17, a parede): decidido vs Unity (22 Dez, só leitura)

Legenda: ✓ feito e provado · ~ parcial · ✗ falta · ? não verificado sem Unity · n/a.
Prova: código em `TileStories/Assets/Framework/` (abrev. `M/` = Media, `W/` = Wall, `S/` = Services, `C/` = Card); testes PlayMode em `AppShell/Tests/PlayMode/` (`MediaItemPageSceneTests` = IP, `ShowPathSceneTests`, `ChosenPlaceGuideSceneTests`, `AzuOnWallSceneTests`) e `Services/Tests/PlayMode/CelebrateEffectTests` (CE). Não corri Unity nem testes: "✓" = existe o código/teste com esse nome (lido por mim).
**Prints:** `proj_guides/domains/media/unity/` não tem nenhum print de §14–17 (README acaba no §13); só as maquetas `screens/md-13-item-wall-video`, `md-27-item-wall-3d`, `md-23`, `md-26`, `md-31`. Logo nenhuma linha de §14, 16, 17 tem prova visual em Unity.
**Achado central:** a página do item **no mundo** («World page», MD-226/227/229/249: o mesmo item pousado nos azulejos, cápsula, doca, ajudas, parede perdida) **não existe**. Só existem os pedaços sem ligação: `FullViewRule`, `SeeThroughRule` (no ecrã), `CelebrateEffect` (só tocado por testes), `EdgeGuideRule`/`EdgeIndicatorView`/`LookAwayRule` (usados pelo painel do cartão e por On tap, não por média). O botão «On the wall» do item é criado (`MediaItemPage.cs:562`, CTA, ícone animado) mas **sem clique** (handler `null`), e `MediaShowTargets` abre o item no ecrã. Classes pedidas pelos docs e **sem ficheiro nenhum**: `WallLostRule`, `WallViewRule`, `SnapAidRule`, `WorldFlyRule`, `WorldCommandsRule`, `WorldItemPage`, `SnapHintVoice`, `TsDialog`, `TsOrnament`.

## §14 Item na parede (maqueta md-13 / md-27)
| Feature / regra | Decidido (id) | Unity | Prova | Nota |
|---|---|---|---|---|
| «On the wall» (CTA) em todos os itens leva o bloco ao mundo; com `w:` encaixa, sem `w:` flutua | MD-226, 227, 229, 270 | ~ | botão: `CommonSlotsRule.cs:42` + `MediaItemPage.cs:562`; `HasWallPlace` = `world.verb` não vazio | o botão só aparece se o registo tem `world.verb`; **sem clique**: não há voo, nem página no mundo (G1) |
| A peça deita-se nos azulejos (a imagem pousada no sítio) | MD-173, 249 | ✗ | nenhum cliente de média no `WorldLayer`; só painel de cartão (`C/Runtime/OnWall/World/CardOnWallView.cs`) | |
| Cápsula de comandos por baixo da peça (40 pt, mesma ordem do ecrã; por tipo no mundo) | MD-230, 251, 208 | ✗ | `TsCommandRows` existe (ecrã); `WorldCommandsRule` não existe | |
| Painel de texto em baixo = a doca (mesmo painel do ecrã, com «On its tiles» do convite) | MD-249, 237, 194 | ✗ | `InviteBlocksRule` dá «On its tiles» quando há `world.verb` (✓ regra); a doca na parede não existe | |
| Linha do tempo corre no bordo da peça | MD-231 | ✗ | `TsTimeline` existe (ecrã) | |
| 3D flutua sobre um anel | maqueta md-27, MD-332 | ✗ | `MediaModel.stands` (ground/wall/float) existe nos dados; sem vista no mundo | |
| Registo: `world {verb fit·float·pass·over, w, depth, path}` | MD-196, 270 | ✓ | `M/Runtime/Data/MediaKinds.cs:21,83` (`MediaWorld`, `MediaWorldVerbs`); linha 5.1 «In the world» (`EditorIndex.json:17733`) | a lógica de cada verbo (Pass, Over) não tem consumidor |
| Altura da doca por bloco (Media 3 cm) / `card.blocks[i].dock_cm` | MD-194 | ✗ | | |
| Impressora (a imagem sai da doca e voa) / voo ecrã→parede 300/400/450 ms | MD-195, 325, 329 | ✗ | `WorldFlyRule` não existe | já descrito como «porta do U-MD10/11» |
| Item a item sem sair (‹ ›) com a seguinte a voar ao seu sítio | MD-160→247, 250 | ~ | barra de itens no ecrã (`TsItemBar`, IP `ASwipeOnTheItemBar_OpensTheNextItem…`); no mundo ✗ | |
| ✕ sai do lugar; «On the wall ✓» volta ao ecrã; uma aba abre no último lugar (`place.last`) | MD-243, 301 | ~ | `place.last` na sessão (`AppMediaHost`, ver B) ; sem fluxo de mundo | |
| Barra do cartão = barra da página no mundo; sem ícone de parede na cabeça | MD-228, 229 | ✗ | | |
| Editor 1.2.8 In the world · 5.1 › In the world | — | ~ | 1.2.8 tem band/turn/hide/classes/guide (`WorldData.cs`) mas **não** «Placing hints», «Wall lost», «The guide speaks», altura da doca; 5.1 › In the world existe | doc pede 1.2.11 (nome antigo) |
| Dados `spot`, `world` | — | ✓ | `MediaWorld`, `MediaRecord.spot` (5.1 «Where it was taken») | |
| Prova `MediaItemPageSceneTests` | — | ✗ | nenhum teste do IP trata a parede (`SeeThrough_…`, `Full_…` são do ecrã) | |

## §15 Ecrã inteiro e transparência (md-23)
| Feature / regra | Decidido (id) | Unity | Prova | Nota |
|---|---|---|---|---|
| Full: imagem de ponta a ponta, zoom/pan, pontos ficam | MD-251, 286 | ✓ | `ToggleFull`, `IsFull` (`MediaItemPage.cs`), `ZoomPanRule`; IP `Full_ShowsItsCommands_HidesThem…` | sem print Unity de Full |
| Aos 0 s cabeça + UMA linha de comandos (Full Selecionado) + barra de itens; ao fim de 2 s só ⌃; toque devolve; Reduzir movimento = corte; o Guia sai com eles | MD-72, 286, 507, 529 | ✓ | `FullViewRule` + `FullViewRuleTests.TheCommands_ShowForTheKitsSeconds_ATouchRestarts_ReduceMotionCuts`; `MediaItemPage.cs:676` | «o Mini do Guia que fala fica em baixo» (MD-507): não vi cliente (?) |
| `item.full_controls_s` 1–3 s (vazio = 2) | MD-529 | ✓ | `MediaKitDefaults.FullControlsS`; linha 1.2.9 › Full screen commands | `_todo` 12 dez: a linha mostra «2» sem «s» |
| Full **no mundo** = o visualizador de ecrã inteiro (✕ volta ao mundo) | MD-243 | ✗ | sem mundo | depende de §14 |
| See through: a linha vira régua no mesmo sítio, a 50 %; ✓ / toque na peça / 4 s = botão Selecionado; outra vez = 100 % | MD-233, 529 | ✓ | `SeeThroughRule` + `SeeThroughRuleTests`; `SeeThroughRuler` (peça); IP `SeeThrough_OpensItsRulerAtHalf_AndTheCheckClosesIt` | |
| See through no ecrã = a imagem sobre a câmara | MD-233 | ~ | `Picture.SeeThrough(amount)` altera a opacidade (`MediaItemPage.cs:613`); não verifiquei se mostra a câmara real (?) | a «câmara» no ecrã de Média é a cena AR por baixo |
| Valor de See through por item (sessão): `see_through[item]` | MD-233 | ✓ | `MediaItemState.SeeThrough` | só sessão (as «escolhas lembradas» são o U-SETTINGS) |
| «See through» só em foto, então e agora (✗ olho), animação | MD-230, B Q3 | ✓ | `KindCommandsRule` (ver B) | |
| Peças `TsCommandRows`, `TsSlider` | — | ~ | `TsCommandRows` ✓; a régua é `SeeThroughRuler` (peça de Media, não `TsSlider`?) | verificar: se a régua é peça própria, viola «kit primeiro» (C1) |
| Editor 1.2.9 › Full screen commands | — | ✓ | `D.app.media.item.full_controls_s` | |

## §16 Pousar na parede (md-26)
| Feature / regra | Decidido (id) | Unity | Prova | Nota |
|---|---|---|---|---|
| Encaixa sozinho com ~10 % da área da zona à vista (`SnapAidRule` + área visível) | MD-121, 270 | ✗ | `SnapAidRule` não existe (nem `SnapRule`, `LayOnWallFitRule`) | MD-276: «revisão do World container» nunca fechou isto |
| `app/world.json › snap.visit.area` | MD-121 | ✗ | `WorldDocument` (`WorldData.cs`) só tem band_margin, turn_cap, hide, guide_*, classes; **sem `snap`** | |
| Ajudas automáticas à chegada com `w:`: borda dourada + seta até ao sítio, contorno tracejado, clarão + cantos + toque leve; fora do ecrã = guia de borda; sem `w:` flutua | MD-250 | ✗ | só o guia de borda existe (`EdgeGuideRule`, `ChosenPlaceGuide`), ligado a painéis de cartão | |
| Moldura de câmara = `TsShowFrame` (alvo `w:`) como ajuda Fácil | MD-121 | ~ | `TsShowFrame` ✓ (kit); sem chamada de média | |
| O Guia é a interface do encaixe: voz + balão (`SnapHintVoice`), «Show me» = TsDemoHand + TsShowFrame; linhas 7.4 Snap hints | MD-123, 162 | ✗ | `SnapHintVoice` não existe; `AzuOnWallSceneTests` é o Azu perto do marcador, não o encaixe | MD-123 diz «a voz = Guia» (plano C21) |
| Vitória: Premium selo dourado que se desenha + brilho + 10 faíscas lentas + «In place» (1 s); Playful 34 confetes + «Yes!» (1,2 s) | MD-144, 305, 315, 624 | ✓ (efeito) | `CelebrateEffect.cs` (palavras `celebrate_in_place`, `celebrate_yes`); `CelebrateEffectTests.PremiumGoldSeal_StrokeGlowSparks_InPlace_OneSecond`, `PlayfulConfetti_…_OnePointTwoSeconds`; `EffectRoles.Celebrate`, `ConfettiRule` | **ninguém o chama no encaixe** (só testes e a galeria do kit) (G2) |
| Reduzir movimento: brilho parado e «In place»; Off = nada | MD-144 | ✓ | `CelebrateEffectTests.ReduceMotion_AStillShine_InPlace_NoPieces`, `Off_NothingSeen_DoneOnce` | |
| Papel `celebrate` no ThemeAsset por estilo (Gold seal · Confetti pop · Off); sem `app/effects.json` | MD-315, 394 | ✓ | `EffectLibraryDefaults.cs:97-145`; `CelebrateRoleTests`; Editor `app.design-system.motion.celebration` (só leitura) | o doc diz 1.2.7 › Celebration; o índice tem-no sob Motion |
| Cues «Snapped» e «Snap hint» (som + háptico) com defeitos | MD-124, 384, 394 | ✓ | `UiCueRule.Snapped` usado em `CelebrateEffect.cs:20`; `UiCue.Defaults` | `Snap hint` não verifiquei (?) |
| Fora da parede = **uma só pergunta**: «You’re not pointing at the wall.» + [See it on screen] + ✕ | MD-234, 207 | ✗ | sem palavra nem `TsDialog` (o doc §16 pede «novo:TsDialog», não existe) | ver gap G4 |
| Jogo de pousar (níveis Fácil/Médio/Difícil) | MD-122 → 227, 270 | n/a | passa para o domínio Jogos («Put it in place») | tirar de Média |
| Dados do chip «In place»; contraste dourado sobre dourado | `_todo` l.15 | ? | por medir | |
| PERGUNTA do doc: selo/faíscas dourados como exceção à regra do dourado | `_media.md` §16 Notas | ? | o código desenha-os dourados (`CelebrateEffect`); sem decisão | Q1 |

## §17 Peça ao lado ou parede perdida (md-31)
| Feature / regra | Decidido (id) | Unity | Prova | Nota |
|---|---|---|---|---|
| Peça fora da vista (Ao lado) = seta no bordo com nome e ano | MD-207 | ~ | `EdgeIndicatorView` + `EdgeGuideRule` (`W/Runtime/Rules/World`), usados pelo painel do cartão e `ChosenPlaceGuide` (`ChosenPlaceGuideSceneTests.AtHalf_TheChosenPlaceIsAlwaysGuided…`); a **peça de média** não os chama | «nome e ano»: o painel de bordo mostra foto e nome (`edge-small`); o ano não vi (?) |
| Vista da parede (`WallViewRule`: Na parede · Ao lado · Fora ≥ 1 s · Fora ≥ 4 s) | MD-207, 234 | ✗ | `WallViewRule` e `WallLostRule` não existem; só `LookAwayRule` (`LookState` InView/Edging/Away/Lowered/Lost) e `EdgeStage` | o estado «perdido» já tem fonte (LookAwayRule), falta ligá-lo à média |
| Parede perdida: peças esvaem-se (a doca fica), texto continua a ler-se; nunca salta sozinho para o ecrã | MD-207, 234 (vence MD-175) | ✗ | | |
| Aviso «Point at the wall to see it there» + guia de borda | MD-175 → 234; doc §17 | ✗ | a palavra não existe em nenhum `*.words.json` | |
| Ao reencontrar, voltam (300 ms + toque leve) | MD-207 | ✗ | | |
| ✕ do aviso = não volta neste lugar na visita; espera o fim da frase do Azu | MD-207 | ✗ | | |
| Rastreio perdido segue o mesmo caminho | MD-207 | ~ | `LookAwayRule` (Lost); sem peça | |
| Peças `EdgeIndicatorView`, `TsNotice` | — | ✓ | ambos no kit; `CompositionTests` os lista | |
| Editor 1.2.8 › Guiding to the place (Squeezed from · Bursts at) | — | ✓ | linhas `D.app.world.guide.squeeze_m / burst_m` | o doc cita «Wall lost (fade after 1 s · dock to Half)» (MD-175): não existe nem deve (MD-207 mudou os tempos) |
| Prova `ShowPathSceneTests` | — | ✗ | `ShowPathSceneTests` é do caminho do Guia (mão, rolar, retrocesso), não de parede perdida | prova trocada: ver merge C9 |

## Não verificado
- Sem Unity: nenhum teste corrido. Não abri o corpo de `WallPanelView`/`ChosenPlaceGuide` para saber se algum aceita conteúdo de média (só vi que o cartão e On tap o usam). Não confirmei que `SeeThroughRuler` seja só lógica sobre o kit (cf. regra «kit primeiro»). Não vi `Snap hint`/`Snapped` na lista de cues além de `Snapped`.
