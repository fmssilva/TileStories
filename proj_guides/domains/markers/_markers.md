# Marcadores · plano do domínio (v6, 30 Dez)
Estado: v6 = inventário por fonte (§2.1: os 10 docs antigos, o código Unity, as linhas do Editor e o Lab, cada um lido inteiro) + D18 respondida a partir dele + fluxo do toque dentro do «Closer look» (§12) + o número do toque (D16d). Decididas: D1-D3, D10-D15 e, no geral, D4, D6, D7, D9, D17 (§10). Abertas: D8, D16 (a-e), D18 (§8). Casa única do domínio. Página de decisão v6 (versão 1798592320-e372): https://claude.ai/artifact/LPLLNtAirroyD4NPGyqqqg (fonte e prints: `study/v6/`; v5 em `study/v5/`).

**Limites.** Marcadores = o ponto de cada lugar na parede (disco, símbolo, aro da condição, selo, nome do nível), o seu tamanho, os seus estados, a legenda («Map key») e as regiões no que tocam ao lugar. **Não é deste domínio:** quantos se veem, nomes/etiquetas, clusters, «Places here», linhas guia → **LOD** (`domains/lod/study/`); filtros e pesquisa → `search-games`; o ano do relógio → **Tempo**; o painel aberto → **On tap**; pôr/ordenar no mundo → **World container**.

## 1. Como funciona hoje (CONSTRUÍDO)
1. **Criação:** `WallSession.SpawnPlace(POIData)` instancia `POI_Marker.prefab` → `MarkerView.Initialise(...)` (uGUI no mundo). Não passa por `PlaceWorldGroup.Lay`.
2. **Aspeto:** `MarkerVisualSettings.Resolve(markers.json)` + `WallMarkerStyle` (CategoryPalette, BadgeCategoryPalette, StatusRamp, MarkerHierarchyResolver) → `MarkerVisualResolver.Resolve(POIData)` = face (cor + símbolo da categoria), aro (condição), selo, tamanho do nível.
3. **Mundo:** `MarkerView.StackOn` → `WorldLayers.Seat(canvas, WorldLayerId.Markers, 5 cm, MarkRank 1)`; ordem só em `WorldStackRule`; peça pousada por cima → `SinkUnder`; painel aberto → `SetGivenWay` (escada WP-48).
4. **Densidade:** `LODController` (bandas 2/7 m, corte por prioridade, encolher/cluster) e `MarkerOverlapResolver` → domínio LOD.
5. **Toque:** `MarkerSelectable.OnPointerClick` → (inerte? sai) → `OnTapHost.Tap` → `PlaceWorldGroup.Open(PanelAsk)` → `WallPanelView`; sem receita → `SelectionEventBus.Select` → cartão (`PoiCardHost`), seleção, Wall Life, minimapa, lista.
6. **Guia:** `WallShowTargets` resolve `w:<placeId>` = o marcador (moldura Show em `group.Spot()`, fora do ecrã → `EdgeIndicatorView`); `ChosenPlaceGuide` desenha os cantos.

## 2. Inventário
### 2.1 Por fonte (v6, 30 Dez · cada fonte lida inteira) · estado: CONSTRUÍDO · DECIDIDO · CONFLITO (com a regra de hoje) · ABERTO · MORTO (sem chamador)
Regra de hoje = §10 (D1-D17) + a regra do aspeto de 29 Dez (aspeto só no kit, sem linhas de aspeto por parede). Nenhum dos 10 docs antigos se diz substituído; todos descrevem aspeto por parede. Caminhos de código nos docs são da estrutura antiga (`Assets/Framework/Runtime/UI/World/Markers/…`); hoje: `Framework/Wall/Runtime/Markers/World/`, `Wall/Runtime/Rules/`, `PoiEditor/Editor/MarkerConfig/`.

**A · Docs antigos (`proj_guides/`)**
| Fonte | O que diz / decide / constrói | Estado |
|---|---|---|
| `_1.2_Marker_Positioning` §2-3 | uma posição `POIData.position` (nula → origem); `position_verified` só no Editor; `POIPositionResolver.TryResolvePosition` | CONSTRUÍDO (`Wall/Runtime/Rules/POIPositionResolver.cs`) |
| `_1.2` §4-6 | Editor: tranca do verificado volta à última posição aceite (`_lastVerifiedPositions`); ordem Rotação → XYZ → Verificado; `CapturePositions`, `IsRigInSyncWithConfig`, Clear Rig seguro, apagar POI com confirmação | CONSTRUÍDO |
| `_1.2` §7 | saem `x_norm/y_norm`, rascunho/preciso, âncoras de calibração | DECIDIDO |
| `_2.0_Labels_And_Fonts` :23-34 | por parede `label_gap_ratio`, `label_font_size_ratio`, `label_font_key`; por nível `override_label_style` (botão «Aa») | CONSTRUÍDO; CONFLITO (aspeto por parede/nível) |
| `_2.0` :35-59, 79-85 | `FontKeyLibrary` por parede (substitui a do framework); «Add font»; 7 chaves (Liberation, Roboto, Oswald, Fraunces, Atkinson ×3); omissão `liberation_sans` | CONSTRUÍDO; CONFLITO (fontes = kit) |
| `_2.0` :93-103, 232-238 | espaço e letra = rácios do diâmetro do símbolo; letra = `SizeCm/100 × rácio` | CONSTRUÍDO |
| `_2.0` :3-12 | ecrã (UI Toolkit) só «amanhã» e só para o cartão; nada de marca no ecrã | DECIDIDO (velho) → D18 |
| `_2.0` :177, 336-343 | «5 níveis» no config; adiados: rostos por parede, .ttf no Editor, etiqueta por POI | CONFLITO (D17: 3 níveis) |
| `_2.2.1_Marker_Design` :25-36, 120-152 | `marker_shape` por parede (círculo, quadrado arred., hexágono, losango, estrela, nenhum); `category_styles` opcional, sem lista = cor por hash; símbolo próprio por POI | CONSTRUÍDO; CONFLITO (D3, D14) |
| `_2.2.1` :42-49 | anel e selo `raycastTarget=false`; `MarkerSelectable` na **raiz** recebe o toque; o símbolo é a âncora de oclusão | CONSTRUÍDO |
| `_2.2.1` :56-60, 91-95, 172-182 | espessura do aro nos PNG; `icon_color_hex` #F2ECD3, `icon_size_ratio` 0,56; `MarkerVisualResolver` puro → `MarkerVisualState`; `SpriteKeyLibrary` para ícones, formas e traços | CONSTRUÍDO; CONFLITO (D13: vetor, PNG saem) |
| `_2.2.1` :240-244, 377-378 | adiado: `AppTheme`/`DesignTokens.cs` («cores dos marcadores são dados do domínio, não token») | CONFLITO direto com D3/D14 → substituído |
| `_2.2.1` :326-371 | tabelas com chave gerada + rótulo (`category_N`, `outline_N`, `badge_N`); `TaxonomyRowKeys.RepairKeys` | CONSTRUÍDO; fica |
| `_2.2.2_Badge_Design` :3-42 | selo = 2.º eixo; `marker_use_badge`, `badge_shape`, `badge_corner` (4 cantos, omissão top_right), `badge_size_ratio` 0,20-0,50 (0,36); tabela `badge_categories`; 4 regras de precedência (oculto → «?» → categoria → cor do estado) | CONSTRUÍDO; CONFLITO (P14: uma Condição; aspeto no kit) |
| `_2.2.2` :88-94, 205-206 | selo e símbolo usam `MarkerCircleGlyphView`; «cores do selo = dados do domínio, nunca token» | CONSTRUÍDO; CONFLITO (D14) |
| `_2.2.3_Outline_Design` :37-51, 152-171 | 3 modos de cor do aro: `uniform` (#E3BD72), `same_hue` (escurece a face e esbate o ícone), `per_type` | CONSTRUÍDO; CONFLITO (D10: linha na cor da categoria) |
| `_2.2.3` :111-131 | `outline_levels` sem limite de linhas; 5 traços (solid, dash_long, dash_medium, dash_short, dotted) em PNG; `ring_size_ratio` 1,00-1,35 (1,18); giro 0-360°/s (60) | CONSTRUÍDO; CONFLITO (escala fixa, D10/D11; aspeto no kit) |
| `_2.2.3` :116-119, 147-150 | «estado desconhecido» = selo «?» cinza + aro pontilhado cinza; `StatusRamp` = a paleta única da condição (6 passos) | CONSTRUÍDO; CONFLITO (D11: linha ondulada na cor) |
| `_2.2.4_Markers_Effects` :25-26, 71-91 | 6 efeitos (Pulse, Ripple Rings/Discs, Halo Ring/Disc, Beacon) **por nível**, empilháveis; `effects_enabled` (chamado «reduce motion», não lê o do sistema) | CONSTRUÍDO; CONFLITO (D6: por estado; Reduce Motion) |
| `_2.2.4` :125-141, 274 | matemática dos efeitos; tamanhos em diâmetros do símbolo (logo seguem um teto/chão do símbolo); limites medidos 1,17-1,83 raios | CONSTRUÍDO |
| `_2.2.4` :148-149, 170-186 | Reveal (fade + escala da raiz 0→1); Rotate por nível; `effect_defaults` com `tint_color_hex` #F2CA71 por bloco; LivingRoom: todos os 5 níveis em ciclo | CONSTRUÍDO; CONFLITO (D6, D17, aspeto no kit) |
| `_2.2.4` :307-309 | halo dourado mal se vê em paredes claras; adiados: shimmer, bob, multiplicador de velocidade | ABERTO (velho) |
| `_2.3_Marker_Hierarchy` :3-6, 46-68 | níveis livres («quantos quiser»): chave, nome, prioridade, `size_cm`, label, efeitos, rotate, reveal, `facing_mode_override`, palavras | CONSTRUÍDO; CONFLITO (D17) |
| `_2.3` :32-33, 557 | **fora do âmbito:** compensar o tamanho no ecrã pela distância; «`size_cm` é o tamanho real, ponto» | DECIDIDO (velho) → substituído por D1 |
| `_2.3` :169-186, 529-551 | Reveal escreve `localScale` da **raiz**; contrato «acaba em 1 e larga»; «a escala da raiz é o único multiplicador e fica 1» | CONSTRUÍDO; restrição para o tamanho (§12) |
| `_2.3` :250-260, 297-319 | Facing por nível (o topo vira para a câmara, os outros deitados na parede); grelha de demonstração só pan/zoom porque `MarkerBillboard` segue `Camera.main` | CONSTRUÍDO |
| `_2.3` :388-402 | LivingRoom 30/20/15/10/7 cm, pulso + rotate em todos | CONSTRUÍDO (dados); CONFLITO (D6, D17) |
| `_2.4_Marker_LOD` :5, 182-195 | zoom da câmara AR **retirado 23 Dez** (U-AR-NOZOOM); parede plana mantém pinça 1-6× e os marcadores mantêm o tamanho no ecrã | DECIDIDO; :308, 383, 392, 448-449 ainda falam do zoom (velho) |
| `_2.4` :38-45, 495 | «expandir o cluster ao toque e a lupa local = futuro domínio seleção/zoom» | ABERTO → é a D16 (Closer look) |
| `_2.4` :62-140 | pipeline cada 0,2 s; bandas 2/7 m; aglomerado 40 px; 5 respostas (Shrink & Fade escreve escala + alfa da **raiz**, chão 0,4) | CONSTRUÍDO (domínio LOD) |
| `_2.4` :147-174 | clusters Pie/Dominante/Contagem «+N», cores fixas; tamanho em metros; **≥ 44 px** medido em teste, sem chão em runtime; sempre virados à câmara; o raycast segue o estado final do fade | CONSTRUÍDO; CONFLITO (aspeto no kit; 44 sem chão) |
| `_2.5_Marker_Displacement` :3-36 | afasta sobreposições depois do LOD; fora do âmbito: toque/lupa, pesquisa | CONSTRUÍDO |
| `_2.5` :27, 293-297 | limiar fixo 40 px cego ao tamanho; proposta: limiar por par a partir das pegadas projetadas | ABERTO (velho; muda com o teto/chão da D1) |
| `_2.5` :59-60, 81-87, 109-122 | Marker/Both movem a **posição da raiz**; Label only compensa o roll e `lossyScale`; linhas guia (reta/tracejada/cotovelo) na cor da categoria × opacidade | CONSTRUÍDO |
| `_2.1_Marker_Orientation` §2, §4 | duas perguntas independentes: «para cima» (`world_up` · `screen_up`, + `up_reference`) e Facing (`wall_fixed` · `yaw_only` · `always_facing_camera`, `facing_basis`); pitch 80° fixo; suavização 0,12 s fixa | CONSTRUÍDO |
| `_2.1` §4.3, §6.3-6.4 | Facing por nível; Label e Badge com «para cima» próprio (`MarkerChildOrientation`, só roda Z); clusters sempre à câmara | CONSTRUÍDO |
| `_2.1` §4.4, §10 | `update_mode` every_frame (omissão); escrita só em `LateUpdate`; o deslocamento da etiqueta compensa o roll da raiz | CONSTRUÍDO |
| `_2.1` §8, §9, §13.5 | Editor 2.5 Orientation (4 sub-secções), Facing X/Y/Z por POI com tranca; pré-visualização em Scene; tudo ao vivo em Play | CONSTRUÍDO |
| `_2.1` §12, :811 | fora: tamanho pela distância (→ LOD), gestor central, override por POI; referência WCAG 2.5.5 «44 px» | DECIDIDO (velho) |
| `_2.1` §13.4 | teste no aparelho (rodar para paisagem) | ABERTO |

**B · Código Unity (`Framework/`)**
| Fonte | O que faz | Estado |
|---|---|---|
| `Wall/.../World/POI_Marker.prefab` | raiz = Canvas uGUI no mundo + `MarkerView`, `MarkerBillboard`, `MarkerRevealEffect`, `CanvasGroup`, `MarkerSelectable`, `LineRenderer` + `MarkerLeaderLine`; filhos Label (+`MarkerChildOrientation`), Symbol, Ring, Badge (+`MarkerChildOrientation`); efeitos e Halo/Ripple/Icon criados em runtime | CONSTRUÍDO = **o contentor exterior** (vira; não dimensiona) |
| `POI_Cluster.prefab` · `MarkerClusterView` · `MarkerClusterSelectable` | disco +N (pie/dominante/contagem), diâmetro = maior membro × rácio; toque → `SelectionEventBus.SelectCluster` | CONSTRUÍDO; toque MORTO (ninguém subscreve) |
| `MarkerView.cs` | `Initialise`, `ApplyVisuals` (símbolo = `SizeCm/100` m, :181), efeitos, deslocamentos, `Face/StandOn/StackOn/SinkUnder`, `SetDensityFactor` → escala da raiz; comentário «prefab sem efeitos não anima» é falso | CONSTRUÍDO; `LabelWords`, `HasLabelOffset`, `LabelRect`, `LabelTextEnabled` sem chamador |
| `MarkerBillboard.cs` · `MarkerChildOrientation.cs` · `Rules/MarkerOrientationResolver.cs` | virar a raiz em `LateUpdate` (3 modos + por nível), filhos por nome «Label»/«Badge» | CONSTRUÍDO (só mundo) |
| `MarkerLayout.cs` | rácios aro 1,18 · selo 0,36 em (0,7, 0,7) · espaço 0,075; `ScreenPixelsToWorld` | CONSTRUÍDO; rácios repetidos 4× (prefab, `MarkerVisualSettings`, `MarkerView.GetVisualRadiusWorld`) |
| `MarkerRingView.cs` · `MarkerCircleGlyphView.cs` · `MarkerCircleSpriteFactory.cs` | aro por PNG (5 chaves) + giro; forma + ícone; sprites gerados | CONSTRUÍDO; chaves do traço repetidas em `MarkerVisualsParser` e `RingMarkRule` |
| `Marker{Pulse,Ripple,Halo,Reveal}Effect.cs` · `MarkerEffect.cs` | efeitos; tinta #F2CA71 repetida em `EffectDefaults` | CONSTRUÍDO; CONFLITO (D6) |
| `MarkerLeaderLine.cs` | linha guia do deslocado | CONSTRUÍDO |
| `LODController.cs` | bandas, aglomerado, respostas, clusters, displacement | CONSTRUÍDO (LOD); `GetNeighborCount` só testes |
| `MarkerVisualSettings.cs` · `WallMarkerStyle.cs` · `WallSymbolLibraries.cs` | aspeto da parede a partir de `markers.json`; paletas; bibliotecas Addressables por parede | CONSTRUÍDO; CONFLITO (D3) |
| `Rules/MarkerVisualResolver` · `StatusRamp` · `MarkerHierarchyResolver` · `CategoryPalette` · `BadgeCategoryPalette` · `MarkerVisualsParser` | estado visual puro; rampa da condição; níveis (omissão 12 cm); cor por hash | CONSTRUÍDO; `ParseShape`, `ParseOutlineMode`, `StatusRamp.ActiveLevels` só testes |
| `Rules/ClusterGrouping` · `MarkerOverlapResolver` | union-find duplicado (`<` vs `<=`) | CONSTRUÍDO; duplicação |
| `Rules/World/WorldSizeRule.cs` | `Frac`, `PxForCm` (cm a d m → px com limites da classe), `MinMarkerPx = 44` (**px**, não pt) | CONSTRUÍDO; para marcadores só testes |
| `Records/WorldRecords.cs:83-84` (`WorldClasses.Marker`) | Up, mín. 44 px, esconde sob controlos; Editor «Planned W5» | DECIDIDO; MORTO no runtime (só `lift_cm`) |
| `Rules/World/WorldDepth` · `Panel/World/WorldLayers` · `WorldStackRule` | 5 cm à frente, `MarkRank 1` | CONSTRUÍDO |
| `Rules/OnTap/OnTapRule.cs` · `OnTapRecords.TapCandidate` | `Hit` (ponto mais perto em meio toque, senão região menor); `PlacementOf` Docked/Anchored | só testes; o toque real é uGUI `MarkerSelectable` |
| `OnTap/World/OnTapHost.cs` · `Panel/World/PlaceWorldGroup.cs` | `Tap` → `Open(PanelAsk)`; o painel pode ir à doca (`PlaceSeen.Dock`) | CONSTRUÍDO |
| `Session/WallSession.cs` | `SpawnPlace` (instancia sob `MarkerSpawnRoot`), `ConfigureBillboard`, `ReconcileMarkers`; `InitialiseMarker` sem chamador | CONSTRUÍDO; 1 MORTO |
| `WallTime/.../PlacePresenceRule.cs` · `Data/TimeMarkersSettings.cs` | alfa/ghost/hollow/ano no marcador | só testes + linha do Editor (MORTO no runtime) |
| `Services/.../Messages/TsRingMark.cs` + `RingMarkRule.cs` | aro UI Toolkit (5 traços, Painter2D) no cartão (Status, Collect, Compare Points) | CONSTRUÍDO (kit L3) |
| `Services/.../Page/TsPointMarker.cs` | disco numerado na cor da categoria, escolhido, brilho, modo caminho; usado por `TsPointLayer`/`TsPointList`, média, onboarding | CONSTRUÍDO (kit) |
| `Services/Runtime/Ui/Shared/UIAccessibility.cs:57-60` | `MinTapTarget = 44` («dp, nenhum token o move») | CONSTRUÍDO; CONFLITO com `--ts-touch-target` 48 |
| `Wall/Dev/*Gallery*`, `*PreviewSpawner*`, `DemoField*`, `DisplacementDemo*` | galerias e grelhas de demonstração (só Editor) | CONSTRUÍDO (dev) |
| Testes | 26 EditMode + 25 PlayMode em `Wall/Tests`, + `WallTimePresenceTests`, `MarkerDesignAuthoringTests` | CONSTRUÍDO |

**C · Linhas do POI Editor (Unity) · `PoiEditor/Editor/MarkerConfig/`**
| Fonte | Linha · colunas → `markers.json ›` | Estado |
|---|---|---|
| `MarkerDesign.cs:46-63` (part `cat:table`, nó 2.1) | Background shape · Icon color · Icon size · biblioteca de ícones → `marker_shape`, `icon_color_hex`, `icon_size_ratio` | CONSTRUÍDO; sem linha no índice; CONFLITO (aspeto) |
| `MarkerDesign.cs:74-102` + `Kit/DefaultCategoryStyles.cs` | Categorias: rótulo, notas, Symbol (PNG), Color (hex), Line symbol, palavras; nomes por língua; sementes 6 (#D97706…) → `category_styles` | CONSTRUÍDO; CONFLITO (D13/D14) |
| `GlobalScene.cs:83-323` (`g:6`, nó 2.2) | Níveis: nome, prioridade (≥ 1), detalhes, cm, label, Aa, Ripple/Halo/Pulse, Spin, Reveal, Facing, palavras; + Add (12 cm); grelha de teste → `hierarchy_levels` | CONSTRUÍDO; CONFLITO (D6, D17) |
| `LabelsAndFonts.cs` (`g:0`, nó 2.3) | espaço, tamanho, fonte, Add font, override por nível → `label_*` | CONSTRUÍDO; CONFLITO (aspeto) |
| `MarkerDesign.cs:145-199` + `DefaultBadgeCategories.cs` (`cond:table`, 2.4) | Badge: ligar, forma, canto, tamanho, tabela (4: intact, partial_damage, destroyed, unknown_damage) | CONSTRUÍDO; CONFLITO (P14) |
| `MarkerDesign.cs:223-414` + `DefaultOutlineLevels.cs` (`cond:table`, 2.4) | Outline: modo de cor, cor, tamanho do aro, giro, tabela (4: intact solid · partial_damage dash_long · destroyed dash_short · unknown dotted) | CONSTRUÍDO; CONFLITO (P14, D10, D11) |
| `Effects.cs` + `EffectsTest.cs` + `EffectUsageSummary.cs` (`mk:looks`, 2.4) | Enable effects + 6 blocos (período, amplitude, alfas, tinta), «Used by» → `effect_defaults` | CONSTRUÍDO; CONFLITO (D6) |
| `WallTime/Editor/MarkerTimeRow.cs` (`mk:time`, 2.4) | Before built Hide/Ghost/Always · Gone Hollow/Faded · ano Short/Full/On focus → `time_markers` | CONSTRUÍDO (Editor); sem leitor |
| `Wall/Editor/WorldRows.cs:659-660` (`wc:labels`, `wc:markers`) | «Planned W5» | ABERTO |
| `Orientation.cs` (`g:2`, 2.5) | Vertical Alignment, Facing, Update Cost, Test → `orientation_settings` | CONSTRUÍDO |
| `LodZoom.cs` + `LodEditorRules.cs` (`g:7`, 2.5) | LOD (sem secção Zoom, apesar do nome) → `lod_settings`, `demo_field` | CONSTRUÍDO |
| `Displacement.cs` (`g:9`, 2.5) | deslocamento + linhas guia → `displacement_settings` | CONSTRUÍDO |
| `SearchFilter.cs` (`g:10`) | facetas Categoria/Badge/Status/Nível → `select_filter_search` | CONSTRUÍDO (domínio Pesquisa) |
| `*Help.cs`, `DemoGridExclusivity.cs` | ajudas (i) e uma grelha de cada vez | CONSTRUÍDO |
| `EDITOR_INDEX.md` 2.1-2.5, 1.2.8 | índice: 2.2 Hub/Landmark/Detail + camadas + receita On tap (o Unity não tem); 2.3 Shown/chip/halo/posição (o Unity só tem espaço/tamanho/fonte); 2.4 `default_label_look` (não existe), «Through time lido por `PlacePresenceRule`» (não é); sem linhas para aro/selo/forma | CONFLITO → U-MARK-DOCS |

**D · Páginas de marcadores do Lab (`lab_src/src/`)**
| Fonte | O que mostra / decide | Estado |
|---|---|---|
| `world/places.js:21-60` | 6 categorias `category_1..6` (Color32, ícone UI); `also` (até 2 extra); traços full/dashed/short/dotted/broken; cores = `--ts-status-0..5`; **uma** escala de 5 (intact, altered, damaged, ruin, lost); `placeFate` | Lab; CONFLITO com as 2 tabelas do Unity (→ P14, D11) |
| `world/places.js:85-93` | níveis Hub/Landmark/Detail (camadas ponto/região/label, aspetos, receita On tap, reveal); prioridade 0 = posição | Lab; CONFLITO (Unity ≥ 1, outras colunas) |
| `world/world.js:25-105` | presença ponto/região/ambos; esbatidos (foco 0,55, filtro 0,3); alfa do tempo; interesse ×1,3/×0,8 | Lab só |
| `world/world.js:201-281` | `drawWallPoint` (forma, anel = linha da condição, selo, efeitos, perdido, escolhido); etiquetas placa/chip/halo | Lab só |
| `world/world.js:297-326, 407, 452-467` | classe Marker (up, ≥ 44 px, esconde); toque: ponto em meio alvo, senão região menor; alfa < 0,5 não toca; arrasto ≥ 10 px não é toque | DECIDIDO; Unity por ligar |
| `core/effects.js:198-224, 292` | aspetos de ponto (Glass chip, Pin dot, Medallion, Tile, Tile disc), 9 de região, 6 efeitos mk_*; omissão pt_glass/rg_soft/mk_pin | Lab só; «Classic» do índice não existe |
| `world/markers.js` | marcadores da Ribeira, Pin/Found, esconder sob controlo, teste do arrasto | Lab |
| `world/time-wall.js:23-81` | `timeMarkers` hide/hollow/short; ghost 0,3, faded 0,45; linha `mk:time`; «Lost in» 3.3.1 | espelha o Unity (ordem das linhas e o traço «-»/«–» diferem) |
| `world/place-numbers.js` · `world/labels.js` | números (off), interesse `mk:rank`; deslocamento com os nomes do Unity | Lab; `mk:rank` sem Unity |
| `editor/world-rows.js:17-145, 390` | `cat:table` (sem palavras nem notas), `cond:table` (Nome, Traço 1-5, Selo, Cor), `lv:looks`, `mk:looks`, `wc:*` | DECIDIDO no Lab; CONFLITO com as colunas do Unity |
| `editor/global-tab.js`, `editor/tree.js:126-130` | secções `g:0..g:10` vazias como no Unity + `g:8` Zoom (não existe no Unity) | CONFLITO (Zoom sai) |
| `world/city-screen.js:97-99` | legenda da cidade a partir da escala de condição | Lab só (→ Map key, D8) |

**Achados do inventário v6 (entram nas rondas; §7):** (1) o contentor exterior **existe** e vira (raiz `POI_Marker` + `MarkerBillboard`), mas **não dimensiona**: a escala da raiz é do Reveal e do LOD, o tamanho é `SizeCm/100` fixo; o teto/chão (`PxForCm`) nunca é chamado → U-MARK-SIZE escreve o diâmetro do símbolo (não a escala da raiz). (2) `MinMarkerPx = 44` está em **px** e o `UIAccessibility.MinTapTarget = 44` diz «dp»: num telemóvel de 460 dpi, 44 px ≈ 2,4 mm → o toque tem de ser em pt/dp convertido (D16d). (3) Os 10 docs antigos continuam a dizer «cor = dados do domínio» (`_2.2.1:240`, `_2.2.2:205`) e «sem compensar tamanho» (`_2.3:32`): ficam marcados «substituído por `_markers.md`» na U-MARK-DOCS e arquivados na U-MARK-CLOSE. (4) Duplicações: rácios 4×, traços 3×, tinta 2×, union-find 2×, fade 2× (`MarkerClusterView` copia `MarkerView`). (5) Mortos: `InitialiseMarker`, `PlacePresenceRule.At/Alpha`, `OnTapRule.Hit`, `WorldClasses.Marker`, `ParseShape/ParseOutlineMode`, `SelectCluster` sem ouvinte. (6) O índice tem 4 linhas que o Unity não tem e o Unity 9 que o índice não tem (C, última linha).

### 2.2 Por tema (v5, mantido)
| Tema | Estado | Onde |
|---|---|---|
| 6 categorias (rótulo por língua, cor, símbolo, «Line symbol», palavras) | CONSTRUÍDO | Editor 2.1 `cat:table` (`MarkerDesign.cs`), `markers.json › category_styles`, seeds `Kit/DefaultCategoryStyles.cs`; DC-311/317 |
| Contorno = categoria; ponto de cor da categoria nos nomes Playful | DECIDIDO | c3cd5ba22; WM-09, WM-11 (Dev ✅) |
| Estados = **dois eixos independentes**: aro (condição, 5 traços, cor Uniform/SameHue/PerType, ratio 1.18, giro 60°/s) e selo (tabela `badge_categories`, canto, ratio 0.36, desligado por omissão) | CONSTRUÍDO | Editor 2.4 Badge + Outline; `MarkerRingView`, `StatusRamp`, `DefaultOutlineLevels.cs`, `DefaultBadgeCategories.cs`; `_2.2.2`, `_2.2.3` |
| Condição = **uma só escala** (alimenta aro, selo, Status do cartão, Compare Points, mapa da cidade); Badge + Outline do Unity viram as linhas Condition | DECIDIDO, por construir | EDITOR_INDEX 2.4 `cond:table` (P14) |
| Estado nunca só por cor (traço do aro + glifo) | DECIDIDO | `_4.1.8:27-29` |
| Níveis: tabela com Nome, Prioridade, **Size (cm)**, Show label, Aa, Ripple/Halo/Pulse, Spin ring, Reveal, Facing, Keywords | CONSTRUÍDO | Editor 2.2 `g:6` (`GlobalScene.cs`), `HierarchyLevelEntry` |
| Tamanhos: LivingRoom 30/20/15/10/7 cm (5 níveis), Panorama 9/7/6/5/4; omissão 12 cm | CONSTRUÍDO (dados) | `Apps/*/Data/markers.json › hierarchy_levels` |
| Tamanho = cm por nível (casa 2.2) + mínimo 44 px na classe Marker | DECIDIDO, por ligar (W5) | WM-10, WC plano dec. 7; `WorldClasses.Marker` (Min 44 px, Max vazio); `WorldSizeRule.PxForCm` já existe, ninguém chama |
| 3 níveis Hub/Landmark/Detail (Lab, índice) vs 5 no Unity | CONFLITO → ABERTO §8 D2 | EDITOR_INDEX 2.2; LOD Q5 (`importance`) |
| Efeitos escolhidos por nível (Ripple/Halo/Pulse/Beacon) | CONSTRUÍDO; CONFLITO com «efeitos por estado» (v1 D11, v2) → §8 D6 | 2.2; `MarkerEffect*` |
| Tempo no marcador: Before built Hide/Ghost/Always · Gone Hollow/Faded · ano | CONSTRUÍDO + linha Editor DECIDIDA; **não ligado** (`PlacePresenceRule.At` sem chamador) | 2.4 Through time `MarkerTimeRow.cs`; `TimeMarkersSettings`; `PlacePresenceRule` |
| Marcadores 5 cm à frente; camada Markers; ordem só no `WorldStackRule`; sob peça afundam | CONSTRUÍDO | U-WC2-MARK, U-WC2-DEPTH, U-WORLD-LAYERS-1, U-MD11 |
| Escada painel › Azu › marcadores › etiquetas; cedem sob painel | CONSTRUÍDO | WP-48, WP-137 `WallPanelView.GiveWay` |
| Classe Marker: vira «Up», ≥ 44 px, esconde sob controlos | DECIDIDO, por ligar (W5) | `WorldRecords.cs`, 1.2.8 (`WorldRows.cs` diz «Planned W5») |
| Marcadores ficam uGUI | DECIDIDO (WC dec. 10); v1 D1 propunha UI Toolkit → §8 D4 | `WC_world_container_plano.md:175` |
| Toque → On tap; marcador fica visível e «Selected» na cor da categoria; 2.º toque fecha; vazio fecha | CONSTRUÍDO | OT-128, OT-98, WP-54; `MarkerSelectable`, `OnTapHost` |
| Estados do lugar (repouso, On tap, Dentro, a pousar, a animar, perdido, a mexer) com a região por estado | CONSTRUÍDO (regra) / região sem desenho | `PlaceGroupRule`, `_world-container.md` §12 |
| Regiões: `POIData.regions` (`WallShape`), toque «ponto mais perto senão região menor» | CONSTRUÍDO (dados + regra); **nada desenha, toque não ligado**; LivingRoom 0/26 com região, Panorama 36/36 | `WallShape.cs`, `OnTapRule.cs` (`TapCandidate` só em testes) |
| Presença por nível: ponto / região / ambos; receita On tap por nível | CONSTRUÍDO só no Lab | `lab_src/src/world/world.js` `placePresence`, `lv:looks` |
| Guia: endereço `w:<id>`, moldura Show, fora do ecrã | CONSTRUÍDO | DC-272, DC-275, `WallShowTargets`, `ChosenPlaceGuide` |
| Guia: endereço de região `w:<id>/d:<região>`; «em destaque» | ABERTO | DC-275 (à espera); v1 §2.6 |
| Lugares de teste fora da parede | CONSTRUÍDO | WM-12 `WallDataFiles.DropDevFixtures` |
| Legenda | **nada** (4 legendas parciais: `StatusBlockView`, `WallLocatorBlockView`, Lab `csLegend`, `conditionHtml`) → §8 D8 | — |
| Kit: `TsRingMark` + `RingMarkRule` (5 traços) duplicam `MarkerRingView` + `StatusRamp` | CONFLITO (duplicação) → §7 ronda 2 | `Services/Runtime/Ui/Components/Messages/` |
| Aspeto por parede em `markers.json` (forma, cor/tam. do ícone, ratio do aro/selo, fonte, efeitos) | DECIDIDO DH-07, **CONFLITO com a regra do aspeto de 29 Dez** (sem linhas de aspeto por parede) → §8 D3 | 2.1 Marker, 2.3, 2.4 |
| Interesse da visita ×1.3/×0.8 | CONSTRUÍDO só no Lab (`lab_src/src/world/place-numbers.js:8,22`); não no Unity; v1 D12 propunha esbater | 2.4 `mk:rank` → fica no domínio Pesquisa |
| **Cores das categorias: 3 conjuntos** (dados #FFC786…, sementes do Editor #D97706…, kit `--ts-surf-category-1..8`) + cor por hash se faltar | CONFLITO → §8 D14 | `Apps/LivingRoom/Data/markers.json:73-158`; `PoiEditor/Editor/Kit/DefaultCategoryStyles.cs:33-73`; `app-tab/valores.md` (cores de categoria); `Wall/Runtime/Rules/CategoryPalette.cs:98-101` |
| Símbolos: **dois conjuntos** — marcador = PNG «fotorrealistas» por `icon_key` (`Markers/World/Icons/`, biblioteca por parede); cartão = vetor por `symbol`. Lab só vetor. Nenhum muda por look | CONFLITO → §8 D13 | `MarkerView.cs:200-275`; `HeroLineRule.cs:36`; `lab_src/src/world/world.js:218` |
| Chaves `crown/shield/columns/bridge/leaf` das bibliotecas de ícones apontam para PNG inexistentes; o Panorama usa `anchor` em 2 categorias (7.ª `squares_landscape`) | ERRO | `Markers/World/IconLibrary.asset:18-29`; `Apps/LivingRoom/Content/Symbols/living_room_IconLibrary.asset`; `Apps/Panorama/Data/markers.json:173-189` |
| Duas escalas de condição: Unity intact/partial_damage/destroyed/lost/unknown (selo sem `lost`); Lab intact/altered/damaged/ruin/lost; `unknown` = dano não avaliado (23 lugares LivingRoom) ≠ «sem data» do Tempo, mesmo aro | CONFLITO → P14, §8 D11 | `markers.json:4-69,246-327`; `lab_src/src/world/places.js:48-50`; `domains/time/_time.md:46,62` |
| Estados do tempo: «em obra», «depois do painel», «planeado», «ainda não existe»; «a construir no futuro» só aqui (§10) + `references/state_future_build_clock.png`, sem campo nem código | ABERTO → §8 D12 | `_time.md:45-54`; `study/v2/_src/mk2.js:264-265` |
| `_time.md` pede `TsPlaceMark` (7 estados) e tira o Ghost; aqui `TsPlaceMark` sai e o Ghost está construído | CONFLITO entre domínios (resolve-se na U-MARK-STATES) | `_time.md:45,47,53,78`; `TimeMarkersSettings.cs` |
| `markers.json` é **v4** (não v5); nenhuma parede tem `time_markers` (omissão Hide/Hollow/Short); `default_label_look` do índice 2.4 não existe nos dados | CORRIGIR | `markers.json:3`; `WallDataFileMap.cs:55`; `EDITOR_INDEX.md:1364` |
| Escolhido com 3 aspetos: Unity face na cor; Lab `--ts-ontap-halo/line`; kit `TsPointMarker` linha azul `--ts-surf-category-chosen` | CONFLITO (kit decide, D3) | `MarkerVisualResolver.cs:117-129`; `world.js:228`; `Ui/Components/Page/TsPointMarker.cs` |
| `TsPointMarker` (kit: disco numerado na cor de categoria) = 2.ª peça «marcador» no kit | CONSTRUÍDO | `kit.md:91` |
| Predefinições de ponto do Lab (Glass chip 32, Pin dot 16, Medallion 44, Tile 36, Tile disc 40); Hub = Medallion+halo, Landmark = só região, Detail = Pin dot; `_4.1.8` diz tamanho fixo em pt + toque 48 e «Storybook» | CONSTRUÍDO só no Lab; `_4.1.8` velho (CONFLITO com D1) | `lab_src/src/core/effects.js:198-206`; `places.js:85-87`; `_4.1.8:33-49` |
| Efeitos: por nível (pulso ligado nos 5 níveis da LivingRoom); nenhum por estado/filtro/CTA; **não leem Reduce Motion/Calm** (o Lab para-os) | CONSTRUÍDO; ERRO (motion) → §8 D6 | `MarkerView.cs:339-381`; `Markers/World/Marker*Effect.cs`; `effects.js:221-224` |
| Toque: alvo = o símbolo (`SizeCm/100`), sem chão; Min 44 px da classe não lido; **44 vs 48** (`UIAccessibility.MinTapTarget` 44, token `--ts-touch-target` 48; Lab 44 e 48); sem limiar ícone→ponto; sem lupa; cluster Unity 40 px ≥ 5 vizinhos | CONFLITO → §8 D15, D16 | `MarkerView.cs:181`; `WorldRecords.cs:83-84`; `UIAccessibility.cs:59`; `Theme.default.asset:365`; `world.js:403,424,452`; `lod/study/study.md:30-46` |
| Toque no +N (cluster): `MarkerClusterSelectable` → `SelectionEventBus.SelectCluster(ids)`; **ninguém subscreve** em runtime (só testes); «zoom-on-select» só num comentário | ERRO (toque morto) → D16 liga aqui | `Wall/Runtime/Markers/World/MarkerClusterSelectable.cs:19`; `Selection/SelectionEventBus.cs:7,15,40` |
| «Places here» (lista do toque ambíguo) | nada no Unity (só no estudo LOD) | `lod/study/study.md:43,46` |
| Lupa / zoom de uma zona | nada; parede plana tem pinça 1-6× (`FlatWallRule.MaxZoom 6`), moldura Show tem `MaxZoom 4` (dois tetos de zoom) | `FlatWall/World/FlatWallView.cs:166,233`; `Rules/FlatWallRule.cs:12`; `Ui/Components/Show/ShowFrameRule.cs:16` |
| Raio de aglomerado 40 px no Editor do LOD («Crowding Radius (px)») | CONSTRUÍDO (LOD) | `PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.LodZoom.cs:208`; `WallRuntimeSettings.cs:138` |
| Marca desenhada no ecrã (legenda, listas, chips): só `TsRingMark` (aro), `TsPointMarker` (disco numerado), `TsStatusDot`, `TsListRow` WallDot; nenhuma tem face + símbolo + linha + selo | ABERTO → §8 D18 | `kit.md:73,91,119,123` |
| Legenda do Localizador no cartão (2 itens: este lugar, tu) feita à mão com `TsGrid` + `TsBeside` | CONSTRUÍDO; sai para a Map key (D8) | `Card/Runtime/Blocks/Visit/WallLocatorBlockView.cs:54-56,169-171` |
| **Valores de aspeto escritos mais de uma vez** (regra «uma vez, no token»): tinta do aro #E3BD72, tinta dos efeitos #F2CA71, rácios 0.36/1.18/0.56, giro 60°/s, cor do ícone #F2ECD3, pulso/ripple/halo, cinza #71717A (4×), alfas do tempo 0.3/0.45, cm de omissão 12 | ERRO (bug) → U-MARK-LOOK | `WallConfigData.cs:27-49`; `MarkerVisualSettings.cs:48-60`; `StatusRamp.cs:32,41`; `MarkerRingView.cs:66`; `MarkerCircleGlyphView.cs:14`; `WallRuntimeSettings.cs:58-108`; `Marker{Pulse,Ripple,Halo}Effect.cs`; `PlacePresenceRule.cs:51-52`; `MarkerHierarchyResolver.cs:56`; Lab `world.js:18-19`, `time-wall.js:28` |
| `soon: true` em 35/36 lugares do Panorama: só o Editor lê | CONSTRUÍDO (dados), sem leitor | `LiveSyncFieldMatrixTests.cs:351`; `places.js:162` |

## 3. As 6 dimensões · hoje → alvo → o que falta (passagem v5, revista v6)
Ponto de partida = o construído no Unity e no Editor (§2). Nada decidido volta a perguntar-se.

| Dim. | Hoje (construído) | Alvo | Falta · ronda |
|---|---|---|---|
| **Design / kit** | Aspeto no domínio: `MarkerVisualSettings` + `markers.json` (forma, cores, rácios, giro, efeitos); PNG por `icon_key`; 3 conjuntos de cores; marca do ecrã inexistente (só `TsRingMark` aro, `TsPointMarker` número) | Aspeto só no kit: tokens (cores de categoria 1-8, linha, selo, halo, opacidade do perdido), símbolos do registo `TsIcons`, uma marca de ecrã (D18) usada por Map key, «Closer look», chips, filtros, cartão; página demo «Marcador da parede» (níveis × estados × categorias, «Escala real») sem argumentos | U-MARK-LOOK (D3, D10, D13-D15, D18); painéis sobre a parede usam a superfície «sobre conteúdo» do kit (valor: U-KIT-LAYERS) |
| **Código** | `MarkerView` (uGUI) + `MarkerVisualResolver` + `StatusRamp` (duplica `RingMarkRule`); `PlacePresenceRule` sem chamador; `WorldSizeRule.PxForCm` sem chamador; toque no +N morto; `TapCandidate` só em testes | Uma regra do traço (`RingMarkRule`) para as duas vistas: mundo (`MarkerRingView` deixa os PNG e o `StatusRamp`, D4) e ecrã (`TsPointMarker` + `TsRingMark`, D18); tamanho: o `MarkerView` escreve o **diâmetro do símbolo** a partir de `PxForCm` + teto/chão (nunca a escala da raiz, que é do Reveal e do LOD); toque em pt convertido pelo dpi (D16d); estado por `PlaceMarkState` (tempo + condição + atenção); `SelectCluster` e o toque ambíguo → «Closer look» (D16) | U-MARK-LOOK · U-MARK-SIZE · U-MARK-STATES · U-MARK-CLOSER (nova, D16) |
| **Editor** | 2.1 `global.categories` (cor, PNG, símbolo por parede) · 2.2 `global.hierarchy-levels` (nome, prioridade, label, Ripple/Halo/Pulse/Spin/Reveal/Facing, keywords; 5 níveis) · 2.4 `global.markers` (forma, cor/tam. do ícone, selo, contorno, Through time) · 1.2.8 Classe Marker (W5 «Planned») · LOD: «Crowding Radius (px)» | 2.1 = nome por língua, símbolo (do registo), **nº da cor 1-8** · 2.2 = 3 níveis: nome, prioridade, cm, teto/chão (D1, D15, D17) · 2.4 = só Condição (uma tabela) + Through time · 1.2.8 Marker = ≥ toque, à frente da parede; **D16 sem linha nova** (o zoom do painel calcula-se: a zona tal que cada ponto ≥ toque) · aspeto só na tab App | U-MARK-DOCS (índice) + cada ronda as suas linhas (skill `editor-rows`) |
| **Dados** | `markers.json` v4 (format, version, badge_categories, badge_shape, category_styles, effect_defaults, hierarchy_levels, label_font_*, label_gap_ratio, marker_outline_mode, orientation_settings, outline_levels); nenhum `time_markers` | v6: ficam `category_styles` (nome, símbolo, nº da cor), `condition` (= badge_categories + outline_levels numa tabela), `hierarchy_levels` (3: nome, prio, cm, teto/chão), `time_markers`; saem `badge_shape`, `effect_defaults`, `label_font_*`, `label_gap_ratio`, `marker_outline_mode`, cores e PNG; legenda e «Closer look» **sem dados** (leem categorias + estados) | migração v4→v6 na U-MARK-LOOK |
| **Settings** | registo `WallRegistrations`: `wall.labels` (leitor «later»), `wall.pointers`, `wall.life`, `wall.minimap`, `wall.photo`, `wall.hints`; `MotionReduce`, `LookText`; nenhuma chave de densidade/toque | Nenhuma chave nova: «Closer look» é comportamento fixo; os efeitos em ciclo leem `MotionReduce` (D6); o tamanho do texto da legenda e do painel segue `LookText` | ligar `MotionReduce` aos efeitos na U-MARK-STATES |
| **Navegação** | toque → `OnTapHost.Tap` → painel/cartão (`PathPage`, `Services/Runtime/Ui/Screens/PathPage.cs:68`); nenhuma página «Map key»; +N sem destino | Map key = página do kit com caminho próprio (aberta pelo Tempo na secção 2, pelos Filtros na 1; Back volta a quem a abriu); «Closer look» = folha do kit (`TsSheet` Half/Full; Side no tablet) no caminho: toque num lugar → **abre dentro da folha** (D16e B: a linha abre o conteúdo On tap); About/Media/Guide → página do dono, Back volta à folha como a deixaste; Back fecha a linha, depois a folha; ✕ fecha tudo | U-MAP-KEY · U-MARK-CLOSER |

**Achados novos da passagem (entram nas rondas):** (1) o toque no +N não faz nada hoje (sem subscritor) — corrige-se com D16; (2) não há marca de ecrã: a legenda, as listas e os chips precisam de uma (D18); (3) dois tetos de zoom (`FlatWallRule` 6, `ShowFrameRule` 4) — o «Closer look» não cria um 3.º (o zoom calcula-se); (4) as folhas sobre a parede (Map key, «Closer look», Places here) mostram a parede por trás com o vidro de 0,70: pedem a superfície «sobre conteúdo» do kit (U-KIT-LAYERS), nunca um valor do domínio. (5) v6: os achados do inventário por fonte estão no fim do §2.1 (contentor que vira mas não dimensiona, 44 em px, docs antigos a substituir, duplicações, mortos).

## 4. No contentor do mundo (nunca desenhado por clientes)
- Cada lugar tem um `PlaceWorldGroup` (`WorldLayer.Of(session).Place(id)`); o marcador é a **identidade** desse grupo (MD-188: marcador + nome · região · modelo). Hoje nasce no `WallSession`; passa a ser registado no grupo, que o põe por `WorldLayers.Seat` na camada **Markers** (região: camada **Surface**, reservada).
- O estado do lugar decide o marcador por uma regra pura (`PlaceGroupRule`): repouso, escolhido, Dentro (outros esbatidos), a pousar (inerte), a animar (escondido), perdido (esvai), **em destaque** (novo, para o Guia) e **resultado** (pesquisa/período).
- Clientes (On tap, Cartão, Tempo, Pesquisa, Jogos, Guia, Wall Life) só pedem: `Place(id).Enter(estado)` ou um endereço `w:<id>`. Nunca instanciam, pintam ou movem um marcador (kit_lint §14, §18-20).

## 5. Marcadores vs regiões
- **Marcador** = o ponto tocável (sempre ≥ 44 pt de toque). **Região** = a forma do lugar no painel (`WallShape`), sem toque próprio em repouso.
- Presença por lugar: ponto / região / ambos (o Lab já faz; no Unity entra com a 1.ª região desenhada). Toque na região → mesma porta `OnTapHost.Tap` (`OnTapRule` já escolhe; falta construir o `TapCandidate` em runtime).
- Aspeto da região por estado: §8 D7.

## 6. O que o Guia IA precisa (uma API)
- Uma porta só: o resolvedor Show (`IShowResolver`, `WallShowTargets`) com endereços `w:<id>` (lugar), `w:<id>/d:<região>` (região, falta), `w:<id>@x,y,w,h` (área).
- Verbos: **apontar** (moldura Show; fora do ecrã → borda), **destacar** (`Enter(Featured)`: o único laço que respira), **escolher** (= toque), **ler o estado** (categoria, condição no ano, nível, se está à vista: lista «In view», DC-340).
- O Guia nunca mexe em `MarkerView`; tudo passa pelo grupo do lugar.

## 7. Plano de ação (rondas, por ordem)
| # | Ronda | Tam. | O quê | Depende |
|---|---|---|---|---|
| 1 | U-MARK-DOCS | S | Este doc → linhas MK no `decisions/wall-markers.md`; índice 2.1-2.5/1.2.8 corrigido (as 4 linhas que o Unity não tem, as 9 que o índice não tem, `g:8` Zoom sai do Lab; §2.1 C); BOARD + DOMAINS; v2 e os 10 docs antigos (`_1.2`, `_2.0`, `_2.1`, `_2.2.1`-`_2.2.4`, `_2.3`-`_2.5`) com uma linha no topo «substituído por `domains/markers/_markers.md` nos pontos de §2.1» | respostas §8 |
| 2 | U-MARK-LOOK | M | Aspeto → kit: tokens + página demo «Marcador da parede» (níveis × condição × categorias, «Escala real», 4 looks, sem args); `MarkerRingView`/`StatusRamp` usam `RingMarkRule` (os PNG do traço saem); a marca de ecrã = `TsPointMarker` com símbolo e a linha do `TsRingMark` (D18); rácios, traços e tinta escritos uma vez (§2.1 achado 4); símbolos `TsIcons` (D13), cores 1-8 (D14), limiar ícone→ponto (D15); `markers.json` v6 tira as chaves de aspeto; 2.1/2.3/2.4 ficam só com significado | D3, D4, D10, D13-D15, D18 |
| 3 | U-MARK-SIZE | M | = WC W5 + W9: `MarkerView` lê `WorldSizeRule.PxForCm` (cm do nível + limites da classe) e escreve o diâmetro do símbolo (a raiz fica com o Reveal e o LOD; `_2.3:169-186`), toque ≥ o token em pt × dpi (`MinMarkerPx` deixa de ser px), esconde sob controlos; o `MarkerBillboard` (Facing) fica como está; níveis 5→3 (com U-LOD-DATA); cm→m numa regra | D1, D2; LOD |
| 4 | U-MARK-STATES | M | = U-TIME-MARK: tabela Condição única (P14); `PlacePresenceRule` ligado ao marcador; estados de atenção (escolhido, destaque, resultado, alvo, esbatido) e efeitos por estado | D5, D6; Tempo |
| 5 | U-MARK-GUIDE | S | `Enter(Featured)` + endereço de região + estado legível pelo Guia | 4; rondas do Guia 6-13 Jan |
| 6 | U-MAP-KEY | M | Legenda única (página do kit, 2 dimensões com nome, §11), substitui as 4 parciais e a do Localizador; caminho próprio | D8, D18, 4 |
| 6b | U-MARK-CLOSER | M | D16: toque ambíguo (2+ pontos no toque: `OnTapRule.Hit` ligado ao runtime) e +N (subscritor de `SelectCluster`) → folha «Closer look» (foto congelada da zona + `TsPointLayer` com as marcas D18 + nomes; lista em Full; Side no tablet); moldura Show na zona; toque num lugar → a linha abre o conteúdo On tap (`TsPlaceFloat` Panel pelo `OnTapView`, sem linha nem âncora no mundo) e o lugar fica Selected na parede; sem receita → cartão; Back por passos (§12) | D16, D18, LOD (Places here) |
| 7 | U-REGION-1 | L | `WorldRegionView` na camada Surface; presença ponto/região/ambos; toque na região ligado | D7; tablet 20 Jan |
| 8 | U-MARK-CLOSE | S | skill `domain-review` | todas |
Tamanhos e números finais afinam-se na sessão de tablet (20 Jan); até lá as rondas usam a recomendação.

## 8. Decisões abertas (rec. tomada até ele responder; prints na página v6, §12)
- **Decididas, não voltam:** D1-D3, D10-D15; aceites no geral (29 Dez 23h): D4 (uGUI no grupo), D6 (efeitos por estado), D7 (regiões Quiet/Soft glow/Spotlight), D9 (aro dourado por fora), D17 (3 níveis fixos). D5 = D10 + D11. Ver §10. O plano inicial (§7) teve o «parece bem» dele (30 Dez 00h).
- **D8 Forma da legenda «Map key»:** A = uma folha com o «como se lê» em cima e duas secções numeradas (1 · tipo de lugar = cor + símbolo, com o nome da cor; 2 · estado = a linha), mais 3 marcas da app (escolhido, dourado, esbatido); o Tempo abre-a na secção 2, os Filtros na 1 · B = duas abas. → **Rec.: A** (o visitante vê as duas dimensões juntas; B esconde metade).
- **D16 Pontos pequenos e juntos (visitante longe):**
  - (a) versão: V1 «Places here» · V2 lupa quadrada no sítio · **V3 folha «Closer look» com a foto da zona** · V4 lupa + lista. → **Rec.: V3.**
  - (b) quando abre: 2+ pontos debaixo do dedo, ou o +N do LOD; com 1 ponto vai direto ao On tap na parede. → **Rec.: sim.**
  - (c) a foto: congelada (fotograma recortado à zona) vs ao vivo vs imagem da parede. → **Rec.: congelada**, marcas redesenhadas por cima.
  - (d) **o número do toque.** Hoje: `UIAccessibility.MinTapTarget` 44 («dp»), token `--ts-touch-target` 48, `WorldSizeRule.MinMarkerPx` 44 **px**, Lab 44 e 48. Boas práticas: Apple HIG 44 × 44 pt (mínimo de um controlo); WCAG 2.2 SC 2.5.5 (AAA) 44 × 44 px CSS (= pt/dp) e SC 2.5.8 (AA) 24 × 24 com espaçamento; Material 48 × 48 dp (≈ 9 mm); estudo de polegar numa mão: 9,2-9,6 mm (Parhi, Karlson & Bederson, MobileHCI 2006). 44 pt ≈ 7 mm cumpre Apple e WCAG AAA; os 48 dp do Material são recomendação, não mínimo, e o +2 mm vem pelo «toque mais largo que a marca» (`OnTapRule.Hit`: meio alvo à volta do centro) e pela D16 (zonas densas). → **Rec.: um só token `--ts-touch-target` = 44 pt** (default global); `UIAccessibility.MinTapTarget` lê o token; no mundo, pt → px pelo dpi do ecrã (`WorldSizeRule.DpPerCm` já existe), nunca px crus.
  - (e) **tocar num lugar dentro do «Closer look»** (§12, `v6_tap_*`): A fecha a folha e abre o On tap na parede (v5) · **B abre dentro da folha: a lista rola até ele, a linha fica escolhida e abre o conteúdo On tap (Guide · About · Media · Save)** · C On tap por cima da folha. → **Rec.: B** (a zona e os vizinhos ficam à vista; uma superfície; a 5 m o painel no ecrã lê-se melhor que um balão nascido de um ponto de 12 pt; o leitor de ecrã segue a lista; a peça é a do kit `TsPlaceFloat`, o `OnTapView` só a enche).
- **D18 A marca: tem duas casas** (inventário §2.1 B; `v6_d18.jpg`).
  - **Na parede já existe o contentor exterior:** a raiz `POI_Marker` (Canvas uGUI no mundo) com `MarkerBillboard` = virar (wall_fixed · yaw_only · always_facing_camera, por nível; Label e Badge com «para cima» próprio), dentro do `PlaceWorldGroup` (camada, 5 cm). **Falta-lhe dimensionar:** o tamanho é `SizeCm/100` fixo e a escala da raiz é do Reveal e do LOD. → **Rec.: fica como está; a U-MARK-SIZE dá-lhe o tamanho (diâmetro do símbolo por `PxForCm` + teto/chão), sem peça nova.**
  - **No ecrã (Map key, «Closer look», chips, cartão) o contentor do mundo não serve** (Transform, `Camera.main`, metros). Hoje: `TsPointMarker` (disco na cor da categoria, escolhido, brilho; usado nas páginas de média) e `TsRingMark` (só o aro, 5 traços). → **Rec.: `TsPointMarker` ganha o símbolo (`TsIcons`) e a linha do `TsRingMark` (mesma `RingMarkRule` que o mundo passa a usar) e o selo; conteúdo só (lugar, número ou símbolo, estado), sem argumentos de aspeto. Nenhuma peça nova.** (Muda a rec. da v5, que fazia crescer o `TsRingMark`: o `TsPointMarker` já é o disco que o `TsPointLayer` do «Closer look» desenha.)

## 9. Do estudo v2 (MK-1..10): o que fica, o que sai
- Fica (como opção a decidir): MK-1/2 (→ D1), MK-7 (→ D9), MK-8 (fora do ecrã: estende o `EdgeIndicatorView`, não um chip novo), MK-9 (→ D8), MK-10 (→ D7).
- Sai ou muda: `TsPlaceMark` e `MarkSizeRule` novos (existem `MarkerView` e `WorldSizeRule.PxForCm`); linhas novas de tamanho na 1.2.8 (o cm já vive na 2.2); «tirar `TimeMarkersSettings`» (linha Editor decidida e construída: liga-se, não se tira); MK-4 «uma linguagem» já é a P14 (Condição única); MK-5/MK-6 são valores da tabela, não desenho novo; MK-3 (nomes) é do LOD.

## 10. Decisões dele e trabalho v4 (29 Dez, comentários na página v3)
**Decidido:**
- D1 = D: tamanho real na parede por nível + teto mín/máx no ecrã. Os tetos são campos do Editor, na secção da hierarquia (junto ao tamanho por nível).
- D2: 3 níveis em todo o lado; os níveis de POI são globais (uma definição, tudo a usa). Nunca confundir com os níveis dos blocos de conteúdo (que também contam para tempos de tours e seleção de POIs). Confirmar se «o developer adiciona níveis» vale a pena manter.
- D3 = ok (aspeto do marcador no kit + página demo).
- Números (cm por nível): parâmetros do Editor por parede; nada de «LivingRoom vs Panorama».
- Véu do escolhido: quase inexistente ou nenhum; nunca tapar a parede.
- Estado «a construir no futuro»: meio transparente como o perdido + badge relógio com seta para a frente (`references/state_future_build_clock.png`, só referência).
**Propostas dele a mostrar em maqueta (não são regra):**
- Contorno cheio = intacto/construído; sem linha + badge = em obra/reparação; «sem data»: linha fina ondulada; «planeado no futuro»: que linha?
- Clarificar «sem data» (sem data de construção ou sem nível de destruição?) e «ainda não existe» (para que serve?).
- Categorias: PNG no Playful, ícones desenhados no Premium?
- Tabela completa símbolos × categorias × estados nos 4 looks; mudar entre looks só onde faz sentido.
**Trabalho v4 (agente):**
1. Inventário a fundo: `_2.2.1`..`_2.2.5`, `_2.3_Marker_Hierarchy.md`, Lab, docs de decisão, Unity e o Editor atual (PNG das categorias, contorno, badge, hierarquia, defaults). A página diz em cada print se é Lab, Unity ou maqueta.
2. Legenda global da app: uma para Marcadores + Tempo (categorias e cores, estados, efeitos). Diz onde entram os efeitos (níveis, estados, filtros, CTA, escolhido) e de onde vêm as cores de categoria (kit/App tab).
3. Painel «escala real»: todos os marcadores e símbolos em tamanho real lado a lado; um ícone-bola nunca mais visível que um marcador de nível superior.
4. Alvos pequenos: tamanho abaixo do qual o botão com ícone passa a ponto; ponto < 44 pt → cenários (lupa/zoom na zona, toque amplo, lista «Lugares aqui») com a melhor UX.
5. D4 explicado: o marcador uGUI dentro do contentor do mundo, a ordem/distância pela regra de camadas (WorldStackRule) e o LOD entre uGUI e contentores.
6. Ligações a outros domínios: Tempo, LOD, Pesquisa/filtros, On tap, Guia, contentor do mundo.
7. Atualizar este doc com as decisões finais só depois de ele rever as maquetas finais.

### Decidido 29 Dez, 23h (recomendações da v4 aceites; o conteúdo vive aqui)
- **D4:** o marcador fica uGUI (`MarkerView`) dentro do `PlaceWorldGroup`; camada e distância pelo `WorldStackRule`; o LOD fala com o grupo, nunca com o Canvas; revê-se no tablet.
- **D6:** efeitos por estado, não por nível: repouso quieto; escolhido = face cheia + 1 ondulação; destaque do Guia = o único ciclo; resultado/alvo = aro dourado; filtro = esbatido; CTA só nos botões; Reduce Motion/Calm param o ciclo; as colunas de efeito saem da 2.2.
- **D7:** regiões Quiet em repouso · Soft glow no escolhido · Spotlight no destaque.
- **D9:** pesquisa/período = aro dourado por fora; halo só do Guia.
- **D10:** uma linha na cor da categoria; o padrão = quanto está de pé: cheio (de pé) · traço longo (danificado) · médio (ruína) · curto (perdido) · nenhum (em obra, ainda por vir).
- **D11:** «sem data» e «dano não avaliado» = um estado «Não se sabe»: linha fina ondulada + «?».
- **D12:** «planeado» = «a construir no futuro» (sem linha, meio transparente, selo relógio, ano); «ainda não existe» = valor Hide da linha «Before built» (Ghost = desenho do futuro); Hide por omissão.
- **D13:** símbolos = vetor do registo (`TsIcons`) em todos os looks (Premium traço, Playful carimbo cheio do kit); os PNG saem; um só conjunto (o `symbol` do cartão).
- **D14:** cores = paleta global do kit `--ts-surf-category-1..8`; a categoria guarda só o número da cor (2.1).
- **D15:** limiar ícone→ponto 24 pt; N1/N2 sempre com ícone (chão 28/24 pt), N3 sempre ponto (teto 20 pt); selo = 0,36 × marca e só com ícone; valores nas células do Editor da D1.
- **D17:** 3 níveis fixos e globais (nome, prioridade, cm, teto/chão editáveis); o developer não acrescenta níveis.

### 29 Dez, 23h — comentários dele na página v4 (tratados na v5: §3, §8, §11)
- Concorda com as recomendações em geral; **D10-D15 aceites**.
- **D16 (pontos < 44 pt) não fecha:** mais estudo. O visitante pode estar longe (sentado num banco) e ver os marcadores pequenos e juntos; pede uma «lupa» quadrada ou num painel que amplia essa parte da parede, com LOD mais denso e mais labels lá dentro; juntar a opção painel + «foto da lupa no sítio do toque». Várias versões, UX simples, fácil de implementar.
- **Legenda global:** foca no que o visitante tem de decorar. Duas dimensões com nome claro: 1.ª **categoria do lugar** (cores e símbolos), 2.ª **estado do lugar** (o que cada linha/aro significa). Uso das cores explícito.
- Próximo: v5 — passagem funda pelas 6 dimensões (design/kit, código, Editor, dados, settings, navegação) + D16 + legenda revista.

## 11. Estudo v5 (29 Dez, 23h40) · D16 e legenda · prints em `study/v5/img/`
**D16 · visitante longe (5 m, sentado).** A 5 m os 12 lugares da zona Castelo e Sé cabem em ~110 pt; o toque de 44 pt apanha 4. Versões (todas variações da mesma vista): `v5_d16_versions.jpg` (hoje, V1-V4), `v5_d16_flow.jpg` (V3: toque → Half → Full → On tap), `v5_d16_looks.jpg` (V3, 4 looks), `v5_d16_tablet.jpg` (V3 Side).
- **V3 «Closer look» (recomendada):** folha do kit (`TsSheet` Half; Full mostra a lista; Side no tablet) com a foto congelada da zona tocada; dentro, LOD denso: todos os lugares, nomes ligados, marcas compactas (≤ 30 pt) e cada uma com toque ≥ 44 pt (a zona escolhe-se para isso: zoom calculado, sem número no Editor). A moldura Show (`TsShowFrame`) marca a zona na parede. Toque num lugar → a folha fecha, o lugar fica «Selected», abre o On tap; Back → volta à folha como a deixaste.
- **Custo (barato):** peças do kit que existem (`TsSheet`, `TsMediaFrame` para a foto, `TsPointLayer` para os pontos por cima, `TsList`/`TsListRow`, `TsShowFrame`) + a marca de ecrã (D18). Código novo: subscritor de `SelectCluster` + o toque ambíguo (`OnTapRule` já escolhe «ponto mais perto»; falta o caso 2+), o recorte do fotograma, a projeção dos lugares na foto (as posições já existem no `PlaceWorldGroup`). Sem câmara extra, sem render texture ao vivo.
- **Porque não as outras:** V1 só nomes (longe não sabes qual é qual no sítio); V2 tapa a parede por cima e é pequena para nomes, sem lista; V4 = duas superfícies ao mesmo tempo (fere «um controlo de cada vez»).
- Ligações: LOD (o +N e o raio de aglomerado são dele; «Places here» do LOD passa a ser a lista do «Closer look»), On tap (destino), contentor do mundo (posições), Guia (pode abrir o «Closer look» de uma zona: endereço `w:@x,y,w,h`).

**Legenda «Map key» v5.** Foco no que o visitante tem de decorar: duas dimensões com nome. `v5_key.jpg` (A, A aberta pelo Tempo, B abas), `v5_key_looks.jpg` (A, 4 looks), `v5_key_tablet.jpg`.
- Topo «como se lê»: uma marca com 1 · cor + símbolo = que tipo de lugar; 2 · a linha à volta = como está, no ano que vês; o selo no canto junta um detalhe (?, grua, relógio).
- **1 · Tipo de lugar (cor + símbolo):** 7 tipos com o nome da cor — Palácios e tribunais = Ocre (cor 5), Igrejas e conventos = Violeta (7), Castelos e muralhas = Vermelho (1), Casas = Magenta (4), Comércio e mercados = Oliva (6), Água e obras = Azul (3), Praças e jardins = Verde (2); cores = paleta do kit `--ts-surf-category-1..8` (D14). Regra escrita: a cor só diz o tipo; nunca muda com o estado.
- **2 · Estado do lugar (a linha):** de pé = linha cheia · danificado = traço longo · ruína = traço médio · perdido = traço curto, meio transparente, ano em que se perdeu · em obra/reparação = sem linha + grua · ainda por vir = meio transparente + relógio + ano · não se sabe = linha fina ondulada + ?; «ainda não construído nesse ano» não se mostra. **Partilhada com o Tempo:** os mesmos 7 estados do `PlaceTimeRule` (+ «planeado» = «ainda por vir»).
- **Também na parede:** escolhido (face cheia) · dourado (a app mostra-te: Guia, pesquisa, jogo) · esbatido (fora do teu filtro).
- Dimensões: kit (página + marca D18) · código (lê categorias e a escala de estados; sem dados próprios) · Editor (nenhuma linha: nomes de categoria e cores vêm da 2.1) · dados (nenhum) · settings (`LookText`) · navegação (caminho próprio; Tempo → secção 2, Filtros → secção 1, Back volta).

### 30 Dez 00h — comentários dele na página v5
- **Plano inicial parece bem**, mas a análise do que já existe continua incompleta: v6 com inventário obrigatório e um auditor que confirma a completude.
- **Closer look:** tocar num lugar dentro da lupa — abre o On tap por cima, ou rola a lista até esse lugar, marca-o e abre o seu chevron com o painel On tap (Premium) lá dentro (Guide, About…)? Estudar o fluxo completo.
- **Toque mínimo:** um só token; 44 pt como default global se as boas práticas o confirmarem.
- **D18 não percebido:** provavelmente já existe o contentor exterior do marcador (resize, orientação parede vs câmara). Análise funda do código Unity e dos docs antigos `_1.2_Marker_Positioning`, `_2.0_Labels_And_Fonts_Design`, `_2.1_Marker_Orientation`, `_2.2.1`-`_2.2.4`, `_2.3_Marker_Hierarchy`, `_2.4_Marker_LOD`, `_2.5_Marker_Displacement`.
- **Tratado na v6 (30 Dez, 01h):** inventário por fonte §2.1 (auditável: cada linha nomeia a fonte e a linha); D18 §8; fluxo do toque no «Closer look» §12; toque 44 pt §8 D16d.

## 12. Estudo v6 (30 Dez, 01h) · o toque dentro do «Closer look» · prints em `study/v6/img/`
**Pergunta dele:** tocar num lugar dentro da lupa abre o On tap por cima, ou rola a lista até ele, marca-o e abre o seu chevron com o painel On tap lá dentro? Prints: `v6_tap_options.jpg` (A, B, C), `v6_tap_flow.jpg` (B, 5 passos), `v6_tap_cases.jpg` (casos a-e), `v6_tap_looks.jpg` (B nos 4 looks), `v6_d18.jpg`.

**B recomendada · todos os casos**
| Caso | O que acontece |
|---|---|
| Toque na parede com 0 pontos | nada (fecha o que estiver aberto, como hoje) |
| 1 ponto debaixo do dedo | sem folha: On tap na parede, direto (hoje) |
| 2+ pontos ou o +N | folha «Closer look» em Half: foto congelada da zona, moldura Show na parede |
| Toque numa marca da foto (Half) | a folha sobe a Full; a lista rola até ao lugar; a linha fica escolhida e abre o conteúdo On tap (foto, linha, Guide · About · Media · Save); o lugar fica Selected na foto e na parede |
| Toque numa linha da lista (Full) | o mesmo |
| Toque noutro lugar | o aberto fecha, o novo abre (um de cada vez = «um painel por lugar» do On tap) |
| Toque na cabeça da linha aberta | fecha-a; o lugar volta ao repouso |
| Lugar com estado no ano (perdido, em obra, por vir, não se sabe) | a marca da linha e da foto mostram o estado e o ano (mesma marca D18) |
| Filtro ligado | fora do filtro: esbatidos na foto e no fim da lista («Outside your filter · N»); continuam tocáveis |
| Lugar sem receita On tap | a linha mostra › em vez de ⌄ e abre o cartão (`SelectionEventBus.Select`, o caminho de hoje) |
| About · Media · Guide | abrem a página do dono no caminho (cartão, média, Guia); o ‹ diz «Closer look»; Back volta à folha como a deixaste (linha aberta, posição da lista) |
| Save | fica na folha (aviso curto do kit) |
| Back (‹ do sistema) | um passo de cada vez: página → folha com a linha aberta → linha fechada → parede (a moldura sai) |
| ✕ | fecha tudo; o lugar volta ao repouso |
| Câmara perde a parede com a folha aberta | a foto é congelada: a folha continua a servir; a moldura esconde-se; ao fechar volta a regra «Lost» do On tap |
| Reduce Motion | a folha e a linha abrem sem movimento (presets do kit) |
| Leitor de ecrã | a lista é a ordem de leitura; cada marca da foto é um botão com o nome; as mesmas ações |
| Tablet | folha lateral (`TsSheet` Side); a parede e o lugar escolhido ficam à vista |
| Guia abre uma zona (`w:@x,y,w,h`) | a mesma folha, sem toque |
| Alvo de cada marca na foto | ≥ o token do toque (44 pt); a zona escolhe-se para nenhum alvo se sobrepor (zoom calculado, sem linha no Editor) |

**Porque não A e C:** A perde a zona e os vizinhos, e a 5 m o balão nasce de um ponto de 12 pt (duas superfícies que se revezam). C empilha duas folhas e tapa a foto que serve para escolher.
**Dimensões:** kit = `TsSheet`, `TsMediaFrame`, `TsPointLayer` + a marca D18, `TsList`/`TsListRow` (linha que abre), `TsPlaceFloat` (Panel) · código = `OnTapView` enche o `TsPlaceFloat` numa linha da folha (sem linha ao marcador nem âncora no mundo; o lugar entra em Chosen pelo `PlaceWorldGroup`), subscritor de `SelectCluster`, `OnTapRule.Hit` com o caso 2+ · Editor = nenhuma linha nova (a receita On tap do nível diz os botões) · dados = nenhum · settings = `MotionReduce`, `LookText` · navegação = folha no caminho (`PathPage`), Back por passos como acima.
