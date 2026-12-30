# U-MD-A-AUDIT · Média bloco A (§1–§5): decidido vs Unity (21 Dez, só leitura)

Legenda: ✓ feito e provado · ~ parcial · ✗ falta · ? não verificado sem Unity.
Prova: código em `TileStories/Assets/Framework/Media/...` (abrev. `M/`), testes `MediaGallerySceneTests` (GS, AppShell PlayMode), `MediaTimelineSceneTests` (TS), `DockSheetSceneTests` (DS, Services), regras EditMode em `M/Tests/EditMode`. Prints Unity (4 looks): `proj_guides/domains/media/unity/md-01..05.jpg` (origem U-CL-PROP-MEDIA/final). Não corri Unity nem testes; "provado" = existe teste com esse nome + print visto.

## §1 Galeria no cartão (md-01-gallery-s.jpg ↔ unity/md-01.jpg)
| Feature / regra | Decidido (id) | Unity | Prova | Nota |
|---|---|---|---|---|
| Grid ‖ Timeline em palavras (nunca menu/ícones) + um só botão-filtro (Field) | MD-168, 184, 480 | ✓ | `MediaGalleryPage` (Views `TsSegmented`, Field `TsField("button")`); print md-01 | Segmented só aparece com ≥3 datados (`HasTimeline`) |
| Sobrelinha «MEDIA», sem caminho | MD-567, 638 | ✓ | `Overline`; GS `TheGallery_IsTheCardsOwnPage_NoPathLine…`; print | |
| Vive dentro do cartão com ⌄ (não ‹); faixa de azulejos e barra ficam | MD-638, 677 | ✓ | GS `TheGalleryPage_PutsTheCardsHead…`, `TheBarsMedia_OpensTheGallery…`; print | |
| Mosaico: 1.ª peça grande (= 1.º destaque com estrela, senão o 1.º) | MD-131, 681 | ✓ | `GalleryTileRule` Big; `Records()` usa `MediaHighlightsRule.Lead`; test `TheFirstTile_IsBigAtTwoColumns` | print md-01 mostra a grande (Animation) |
| Vídeo alto = 2 filas, com 2 quadrados ao lado (só a 2 colunas, 1 vez) | MD-678 | ~ | `Shapes_TheFirstVideoStartingARow…StandsTall_Once`; **sem print** com vídeo alto | print final md-01 não tem vídeo na vista; falta prova visual |
| 3D e 360 em fundo bege nos 4 looks | MD-679 | ✓ | print md-01 (3D/360 bege também no escuro) | |
| Áudio em linha larga (miniatura · «AUDIO · 3:11 · 3 CHAPTERS» · título · ▶) | MD-678 | ~ | GS `TheAudioRow_ShowsItsKindLine…`; `GalleryTileRule` Wide | **sem print** (abaixo da dobra no md-01 Unity); o ▶ do print não confirmado |
| Chips de tipo («Video · 0:55», «3D model», «360° view», «Animation · 0:20», «Then & now») | MD-131 (tiles) | ✓ | `ChipOf()`; print md-01 | mockup tem também chip de vídeo; Unity só visível Animation/3D/360/Then&now |
| ↗ (Full) no mosaico grande | md-01 | ✓ | `tile.FullTapped`; print | `_todo` dizia «sem linha» (MD-L5): ficou Full do item |
| Pinça 1–6 colunas, pontos de densidade 1 s, de 4 só a marca | MD-133, 323, 338, 451 | ✓ | `GridDensityRule`+tests; GS `Pinch_TogetherGivesMoreColumns…`; `TsDots` Density | print da pinça n/a |
| Ao descer a linha do filtro fica presa no topo (Pinned) | MD-130, 323, 450 | ✓ | `GalleryCollapseRule`+tests; GS `Collapse_ScrollPinsTheLine…` | |
| Pré-visualização de vídeo/animação em loop sem som (≤3 em vista; 3D/360 volta lenta) | MD-698, 660 | ✓ | `VideoPreviewPool`, GS `Previews_EveryVideoInViewLoops…` | **não está no §1 do _media.md** |
| Toque no tile abre o item com a lista filtrada; ‹ volta com o filtro | MD-247 | ✓ | GS `ATile_OpensItsItem…` | |
| Item único = mosaico grande (`single_opens` Off por omissão) | MD-131, 525 | ✓ | `MediaKitRows` gallery-single-opens | |
| Peças: `TsMediaGrid`, `TsMediaTile`(=MediaTileView), `TsSegmented`, `TsField` | — | ✓ | `MediaGalleryPage.cs` | `MediaTileView` é de Media, não do kit (§1 diz `TsMediaTile`): confirmar nome |
| Editor 1.2.9 › Gallery (subrow, single, kinds order, columns, collapse, scroll-to-period, filter-bar-look, periods-look, second-line, autoplay, hand-demo, world-breaks) | MD-129, 131, 133, 134, 147, 464, 641 | ✓ | `MediaKitRows.cs` 12 linhas × App + Wall; `EditorIndex.json:7871-8138`, `14488-14746` | 3.1.8 / 3.3.4 = as linhas «changes-*» (`places.the-wall.the-wall-s-media`); numeração não conferida |
| Dados `places/<id>.json › media` | MD-109 | ✓ | `PlaceMediaSetDataTests` | |
| Pontos dourados «wall dot» só no mundo (não no ecrã) | MD-640 | ✓ | `tile.Shape(..., InDock && HasWallPlace)`; md-01 sem pontos, md-04 com | |

## §2 Painel de filtros (filtros.jpg ↔ unity/md-02.jpg)
| Feature | Id | Unity | Prova | Nota |
|---|---|---|---|---|
| UM painel que inclui a linha de cima como cabeça; sólido só enquanto aberto; fechado a barra fica nua | MD-481, 686, 688, 701 | ~ | `TsFilterPanel` (head=Line); GS `TheOpenFilters_AreOneKitPanel_RoundTheLine…`; TS `TheTimeline_KeepsTheGridsOneBar_BareUntilTheFiltersOpen` | MD-688/701 dizem «sólido»; a decisão de 21 Dez «um só vidro» (PL .70/PD .88…) pode ter mudado o aspeto — ver merge_list C1 |
| Botão «All · 12» (Field, texto + ícone), «All items (N)» / «<tipo> (N)» + período | MD-168, 184, 480, 637→699 | ✓ | `GalleryFilterRule.Summary`, `Field.Lead/Rest`; print | Unity print diz «All · 13»; palavras vêm de `md_gal_lead` |
| Estados do Field: premido afunda, escolhido = aro + acento, aberto = ⌃ + halo | MD-184, 627 | ✓ | `Field.Chosen/Open` | halo/aro visíveis nos prints Playful |
| Tipos em fila com ícone (Selected/CTA no tipo destaque): All · 3D · 360° · Animations · Then & Now · Photos · Videos · Audio | MD-128, 155, 683 | ✓ | `MediaKitDefaults.KindsOrder`; GS `TheRail_FollowsTheKitsKindsOrder`; print | CTA no tipo do 1.º destaque: `Rows.Kinds[cta].Cta` |
| Ajuste da fila (6 inteiros + meio com desvanecer; rola em L/XL) | MD-128 | ✓ | `SubRowFitRule`, `MeasureFit` | sem print próprio |
| Períodos: eras como teclas elevadas + pontos (1 linha); escolhido = acento | MD-185, 120/134 | ✓ | `AddPeriodKey/AddPeriodDot`, `UseKeyLayout(look)`; print mostra «Manu. / Philippine / Baroque / Pombaline» + pontos | |
| Poço afundado do When com 2.ª linha por baixo da tecla escolhida (1755 ⌃ dourado) | MD-147, 148/166, 167, 649 | ~ | `AddMoment`, `Rows.MomentDot`, inner_open=closed por omissão; print mostra fechado | maqueta mostra aberto; nada prova o aberto em print Unity final; poço «afundado» (§2) ↔ MD-166 «elevado»: ver merge_list C3 |
| Pé: «⇅ Story order» roda Story → Oldest → Newest; «N shown»; ⌃ fechar | MD-639, 449, 483 | ✓ | `StepOrder`, `Panel.SetFoot`; print md-02 | |
| Painel Over (aberto a partir do colapso com véu) | MD-130, 450 | ✓ | `TsVeil`, GS `Collapse_…VeilCloses` | |
| Tocar em período filtra e move o relógio da parede | MD-51, 168 | ✓ | `MoveClock`; GS `TheField_OpensThePanel…APeriodFiltersAndMovesTheClock` | |
| «All» limpa; tocar de novo no tipo/período volta a All | MD-149, 75 | ✓ | `AddKind` toggle, `PeriodBarRule.Tap` | |
| Look da barra: Default (subrow) · Titled sections; períodos Header · Tabs | MD-134, 150, 641 | ✓ | `FilterBarLooks`, `PeriodsLooks`; GS `Looks_HeaderSpansTheEraKeys_TabsAndTitledSections` | `_media.md` diz «Periods look» sem listar |
| Sub-row com UM desenho (DC-82) | MD-649 | ✓ | comentário de `GalleryFilterBar` | |
| Dados: só sessão do visitante (filtro nunca guardado; vive com a pilha) | MD-447, 465 | ✓ | `MediaState.Filter`; `MediaServiceTests` | |
| Editor 1.2.9 › Gallery › Kinds order · Periods look | MD-128, 134 | ✓ | rows gallery-kinds-order / periods-look | |

## §3 Linha do tempo (timeline.jpg ↔ unity/md-03.jpg)
| Feature | Id | Unity | Prova | Nota |
|---|---|---|---|---|
| Mesma grelha agrupada por períodos (paragens do eixo Years), um cabeçalho por período | MD-703, 327, 600 | ✓ | `MediaTimelineView`, `TimelineLanesRule`; TS `ThePeriods_AreTheSetsYearsStops_OneGrid…`; print md-03 | tiles quadrados, a 3 col (MD-703); a maqueta tem 4 por fila |
| Cabeçalho = ano + nome + contagem + **linha até ao fim** (opção B, AT-226) | AT-226 | ✗ | `TsPeriodHead` / `Timeline.uss .ts-period`: pílula com moldura própria; print md-03: «c. 1700 As painted · 3» sem linha até ao fim | cabeçalho foi refeito (MD-692 faces de md-11) e a linha final perdeu-se |
| O período da parede aberto no topo e aceso | MD-703, 693 | ✓ | `ScrollToLane(now)`, `ts-period--cta`; TS `…ClocksPeriodLitAtTheTop` | acesso = face de acento/CTA; ver pergunta do dourado (§3 Notas) |
| Escolher período desliza até ele (opção «deslizar», ligada por omissão); desligada = filtra | MD-703, AT-209 | ✓ | `ScrollToPeriodOn`; TS `ARealTap_OnAPeriodInTheFilters…`, `ScrollToPeriodOff_…` | |
| Rolar escreve o relógio da parede; o relógio move a vista; sweep pára | MD-07, 600 | ✓ | `TimelineClockRule`; TS `ARealDrag_…`, `TheTimeControlMovingTheClock…`, `ARunningSweep_…` | |
| **Sem datas, o item vai para o fim** | §3 do _media.md (sem id) | ✗ | `TimelineLanesRuleTests.AnUndatedRecord_IsInNoLane`: registo sem `when` não aparece em nenhuma faixa | contradição: só a ordem «Newest/Oldest» põe os sem data no fim (MD-449); na Timeline desaparecem |
| Sem ≥3 datados → «Coming soon» / separador escondido | MD-19 | ✓ | `ShowView`, `Soon`; `HasTimeline` | |
| Editor 1.2.9 › Gallery (scroll-to-period) | MD-703 | ✓ | row gallery-scroll-to-period | |
| Dados `when` (TimeTag) | MD-348 | ✓ | `MediaWhenRule` | dados de teste LivingRoom sem `when` (`_todo` U-MD2b): o print md-03 usa outro lugar |
| Cabeçalho do cartão aberto de uma faixa (About) | MD-635 | n/a | — | pertence ao tipo «lanes», não à vista de períodos |

## §4 Galeria com a parede à vista (md-02-gallery-wall.jpg ↔ unity/md-04.jpg)
| Feature | Id | Unity | Prova | Nota |
|---|---|---|---|---|
| Mesma galeria num painel (doca) por cima da parede | MD-107, 226 | ✓ | `MediaGalleryPage.PlaceIn(TsSheet)`; GS `TheCardsDisc_PutsTheSamePage_InTheDock…` | |
| Pontos dourados dos itens nos azulejos (parede) e no tile (ponto) | MD-640 | ✓ | print md-04 (pontos dourados em tiles e na parede) | |
| «● N» do contador conta só o que o filtro deixa ver | MD-702 | ~ | `onWall = OnWall(records)` (lista filtrada) mas só mostrado na **fita**; doca alta mostra «All · 13» sem «● N» | `_media.md` §4 e maqueta md-02 têm «All · 12 · all time · ● 6» na doca alta; MD-699 (mais novo) manteve o ● N só na cabeça baixa. §4 do doc está desatualizado ou falta |
| Puxar a pega mostra mais; doca sem altura fixa (3–? cm, magnete) | MD-248, 400, 450 | ✓ | `TsSheet`, DS `ASlowDrag_RestsWhereTheFingerLeftIt…`, `TheHandleTap_TogglesTheBlocksHeightAndHalf` | |
| 6 pt entre a pega e a linha de botões | MD-650, 264 | ? | `.ts-sheet__gap` (`--ts-dock-head-gap`); DS `TheThinHead_Measures`, `ADrag_2PtAboveTheRow_MovesTheDock_NotAButton` | valor do token não conferido; em md-04 a pega nem se vê (4 looks) |
| Pega visível na maqueta (traço no topo do painel) | md-02 | ~ | unity/md-04.jpg não mostra a pega; kit tem `TsGrabber`/Sheet handle | confirmar com print maior |
| Tiles na doca: só a marca do tipo (sem chip de texto); tile grande 2×2 a 3 col | MD-451, 678 | ✓ | `GalleryTileRule.MarkOnly(inDock)`, test `InTheDock_AtThreeColumns_TheBigTileIsTwoByTwo…` | |
| Linha de filtros dentro da doca (Field em `Dock.FilterRow`) | MD-264, 401 | ✓ | `Seat()` | |
| Fade da fila cortada na doca | MD-700 | ✓ | `FadeGrid` Mask.Cut | |
| Editor 1.2.9 › Breakpoints · 4.3 | MD-464 | ✓ | row gallery-world-breaks; `CardDockRows` | |
| Dados `card.json › dock.height_cm` | MD-418 | ✓ | `CardConfigData`, `CardDockDataTests` | |

## §5 Galeria com o painel baixo (md-28-dock-shrink.jpg ↔ unity/md-05.jpg)
| Feature | Id | Unity | Prova | Nota |
|---|---|---|---|---|
| ≥400 pt: 3 colunas; 280–400: 4 col; <280 ou deitado: fita numa linha | MD-248, 268, 280, 463 | ✓ | `GridScaleRule`+tests; GS `TheDock_ScalesWithItsHeight_ByARealHandleDrag_AndSideways` | |
| Fita: «N media · ● N on the wall» + botão de filtros (sliders) | MD-388, 637, 702 | ✓ | `StripHead`, `StripFilter`; print md-05 | |
| Tocar no botão da fita = doca sobe com o painel de filtros aberto | MD-248 | ✓ | `OpenFromStrip`; GS `TheStripsButton_RaisesTheDock_WithThePanelOpen…` | |
| Pinça do visitante ganha sempre (só fica o ponto fita) | MD-280 | ✓ | `GridScaleRule`; GS `APinch_InTheDock_KeepsItsColumns_LowIsStillTheStrip` | |
| Doca pousa onde a fita cabe (ímã), sem vidro por baixo | MD-700 | ✓ | `StripMagnet`, `Dock.Motion.Magnet` | |
| Fita: pré-visualização de vídeo mexe como a grelha | MD-698 | ✓ | `StartMotions` na fita | |
| Tile da fita (--ts-media-strip-tile), pontos dourados | md-28 | ✓ | `StripTileToken`; print md-05 | |
| Editor 1.2.9 › Breakpoints | MD-464 | ✓ | idem §4 | |
| Dados | — | ✓ | nada novo | |

## Resumo
§1: 18 linhas, 15 ✓, 3 ~ (vídeo alto sem print, áudio sem print, nome `TsMediaTile`), 0 ✗; o código tem mais do que o §1 diz (pré-visualização em loop, MD-698).
§2: 15 linhas, 13 ✓, 2 ~ (painel sólido vs vidro único de 21 Dez; 2.ª linha aberta sem print).
§3: 10 linhas, 7 ✓, 2 ✗ (linha do cabeçalho até ao fim; «sem datas vai para o fim»), 1 n/a.
§4: 11 linhas, 8 ✓, 2 ~ (contador ● N na doca alta; pega visível), 1 ? (6 pt).
§5: 9 linhas, 9 ✓.
