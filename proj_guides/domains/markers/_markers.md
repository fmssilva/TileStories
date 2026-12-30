# Marcadores · plano do domínio (v5, 29 Dez)
Estado: v5 = passagem funda pelas 6 dimensões a partir do que está construído (§3) + D16 com 5 versões (§11) + legenda em duas dimensões com nome (§11). Decididas: D1-D3, D10-D15 e, no geral, D4, D6, D7, D9, D17 (§10). Abertas só: D8 (forma da legenda), D16 (alvos pequenos, 4 pontos), D18 (a marca no ecrã) (§8). Casa única do domínio. Página de decisão v5: https://claude.ai/artifact/LPLLNtAirroyD4NPGyqqqg (fonte e prints: `study/v5/`, `index.html`).

**Limites.** Marcadores = o ponto de cada lugar na parede (disco, símbolo, aro da condição, selo, nome do nível), o seu tamanho, os seus estados, a legenda («Map key») e as regiões no que tocam ao lugar. **Não é deste domínio:** quantos se veem, nomes/etiquetas, clusters, «Places here», linhas guia → **LOD** (`domains/lod/study/`); filtros e pesquisa → `search-games`; o ano do relógio → **Tempo**; o painel aberto → **On tap**; pôr/ordenar no mundo → **World container**.

## 1. Como funciona hoje (CONSTRUÍDO)
1. **Criação:** `WallSession.SpawnPlace(POIData)` instancia `POI_Marker.prefab` → `MarkerView.Initialise(...)` (uGUI no mundo). Não passa por `PlaceWorldGroup.Lay`.
2. **Aspeto:** `MarkerVisualSettings.Resolve(markers.json)` + `WallMarkerStyle` (CategoryPalette, BadgeCategoryPalette, StatusRamp, MarkerHierarchyResolver) → `MarkerVisualResolver.Resolve(POIData)` = face (cor + símbolo da categoria), aro (condição), selo, tamanho do nível.
3. **Mundo:** `MarkerView.StackOn` → `WorldLayers.Seat(canvas, WorldLayerId.Markers, 5 cm, MarkRank 1)`; ordem só em `WorldStackRule`; peça pousada por cima → `SinkUnder`; painel aberto → `SetGivenWay` (escada WP-48).
4. **Densidade:** `LODController` (bandas 2/7 m, corte por prioridade, encolher/cluster) e `MarkerOverlapResolver` → domínio LOD.
5. **Toque:** `MarkerSelectable.OnPointerClick` → (inerte? sai) → `OnTapHost.Tap` → `PlaceWorldGroup.Open(PanelAsk)` → `WallPanelView`; sem receita → `SelectionEventBus.Select` → cartão (`PoiCardHost`), seleção, Wall Life, minimapa, lista.
6. **Guia:** `WallShowTargets` resolve `w:<placeId>` = o marcador (moldura Show em `group.Spot()`, fora do ecrã → `EdgeIndicatorView`); `ChosenPlaceGuide` desenha os cantos.

## 2. Inventário (DECIDIDO · CONSTRUÍDO · CONFLITO · ABERTO)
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

## 3. As 6 dimensões · hoje → alvo → o que falta (passagem v5)
Ponto de partida = o construído no Unity e no Editor (§2). Nada decidido volta a perguntar-se.

| Dim. | Hoje (construído) | Alvo | Falta · ronda |
|---|---|---|---|
| **Design / kit** | Aspeto no domínio: `MarkerVisualSettings` + `markers.json` (forma, cores, rácios, giro, efeitos); PNG por `icon_key`; 3 conjuntos de cores; marca do ecrã inexistente (só `TsRingMark` aro, `TsPointMarker` número) | Aspeto só no kit: tokens (cores de categoria 1-8, linha, selo, halo, opacidade do perdido), símbolos do registo `TsIcons`, uma marca de ecrã (D18) usada por Map key, «Closer look», chips, filtros, cartão; página demo «Marcador da parede» (níveis × estados × categorias, «Escala real») sem argumentos | U-MARK-LOOK (D3, D10, D13-D15, D18); painéis sobre a parede usam a superfície «sobre conteúdo» do kit (valor: U-KIT-LAYERS) |
| **Código** | `MarkerView` (uGUI) + `MarkerVisualResolver` + `StatusRamp` (duplica `RingMarkRule`); `PlacePresenceRule` sem chamador; `WorldSizeRule.PxForCm` sem chamador; toque no +N morto; `TapCandidate` só em testes | Uma regra do traço (`RingMarkRule`) para as duas vistas: mundo (`MarkerView`, uGUI, D4) e ecrã (D18, UI Toolkit); tamanho por `PxForCm` + teto/chão; estado por `PlaceMarkState` (tempo + condição + atenção); `SelectCluster` e o toque ambíguo → «Closer look» (D16) | U-MARK-LOOK · U-MARK-SIZE · U-MARK-STATES · U-MARK-CLOSER (nova, D16) |
| **Editor** | 2.1 `global.categories` (cor, PNG, símbolo por parede) · 2.2 `global.hierarchy-levels` (nome, prioridade, label, Ripple/Halo/Pulse/Spin/Reveal/Facing, keywords; 5 níveis) · 2.4 `global.markers` (forma, cor/tam. do ícone, selo, contorno, Through time) · 1.2.8 Classe Marker (W5 «Planned») · LOD: «Crowding Radius (px)» | 2.1 = nome por língua, símbolo (do registo), **nº da cor 1-8** · 2.2 = 3 níveis: nome, prioridade, cm, teto/chão (D1, D15, D17) · 2.4 = só Condição (uma tabela) + Through time · 1.2.8 Marker = ≥ toque, à frente da parede; **D16 sem linha nova** (o zoom do painel calcula-se: a zona tal que cada ponto ≥ toque) · aspeto só na tab App | U-MARK-DOCS (índice) + cada ronda as suas linhas (skill `editor-rows`) |
| **Dados** | `markers.json` v4 (format, version, badge_categories, badge_shape, category_styles, effect_defaults, hierarchy_levels, label_font_*, label_gap_ratio, marker_outline_mode, orientation_settings, outline_levels); nenhum `time_markers` | v6: ficam `category_styles` (nome, símbolo, nº da cor), `condition` (= badge_categories + outline_levels numa tabela), `hierarchy_levels` (3: nome, prio, cm, teto/chão), `time_markers`; saem `badge_shape`, `effect_defaults`, `label_font_*`, `label_gap_ratio`, `marker_outline_mode`, cores e PNG; legenda e «Closer look» **sem dados** (leem categorias + estados) | migração v4→v6 na U-MARK-LOOK |
| **Settings** | registo `WallRegistrations`: `wall.labels` (leitor «later»), `wall.pointers`, `wall.life`, `wall.minimap`, `wall.photo`, `wall.hints`; `MotionReduce`, `LookText`; nenhuma chave de densidade/toque | Nenhuma chave nova: «Closer look» é comportamento fixo; os efeitos em ciclo leem `MotionReduce` (D6); o tamanho do texto da legenda e do painel segue `LookText` | ligar `MotionReduce` aos efeitos na U-MARK-STATES |
| **Navegação** | toque → `OnTapHost.Tap` → painel/cartão (`PathPage`, `Services/Runtime/Ui/Screens/PathPage.cs:68`); nenhuma página «Map key»; +N sem destino | Map key = página do kit com caminho próprio (aberta pelo Tempo na secção 2, pelos Filtros na 1; Back volta a quem a abriu); «Closer look» = folha do kit (`TsSheet` Half/Full; Side no tablet) no caminho: toque num lugar → On tap; **Back → volta ao «Closer look» como o deixaste**; ✕/Back no painel → parede | U-MAP-KEY · U-MARK-CLOSER |

**Achados novos da passagem (entram nas rondas):** (1) o toque no +N não faz nada hoje (sem subscritor) — corrige-se com D16; (2) não há marca de ecrã: a legenda, as listas e os chips precisam de uma (D18); (3) dois tetos de zoom (`FlatWallRule` 6, `ShowFrameRule` 4) — o «Closer look» não cria um 3.º (o zoom calcula-se); (4) as folhas sobre a parede (Map key, «Closer look», Places here) mostram a parede por trás com o vidro de 0,70: pedem a superfície «sobre conteúdo» do kit (U-KIT-LAYERS), nunca um valor do domínio.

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
| 1 | U-MARK-DOCS | S | Este doc → linhas MK no `decisions/wall-markers.md`; índice 2.2/2.4/1.2.8 corrigido; BOARD + DOMAINS; v2 marcado «substituído em parte» | respostas §8 |
| 2 | U-MARK-LOOK | M | Aspeto → kit: tokens + página demo «Marcador da parede» (níveis × condição × categorias, «Escala real», 4 looks, sem args); `StatusRamp` usa `RingMarkRule`; a marca de ecrã (D18); símbolos `TsIcons` (D13), cores 1-8 (D14), limiar ícone→ponto (D15); `markers.json` v6 tira as chaves de aspeto; 2.1/2.3/2.4 ficam só com significado | D3, D4, D10, D13-D15, D18 |
| 3 | U-MARK-SIZE | M | = WC W5 + W9: `MarkerView` lê `WorldSizeRule.PxForCm` (cm do nível + limites da classe), toque ≥ 44 pt, esconde sob controlos; níveis 5→3 (com U-LOD-DATA); cm→m numa regra | D1, D2; LOD |
| 4 | U-MARK-STATES | M | = U-TIME-MARK: tabela Condição única (P14); `PlacePresenceRule` ligado ao marcador; estados de atenção (escolhido, destaque, resultado, alvo, esbatido) e efeitos por estado | D5, D6; Tempo |
| 5 | U-MARK-GUIDE | S | `Enter(Featured)` + endereço de região + estado legível pelo Guia | 4; rondas do Guia 6-13 Jan |
| 6 | U-MAP-KEY | M | Legenda única (página do kit, 2 dimensões com nome, §11), substitui as 4 parciais e a do Localizador; caminho próprio | D8, D18, 4 |
| 6b | U-MARK-CLOSER | M | D16: toque ambíguo (2+ pontos no toque) e +N (`SelectCluster`) → folha «Closer look» (foto da zona + LOD denso + nomes; lista em Full; Side no tablet); moldura Show na zona; toque → `OnTapHost.Tap`; Back volta à folha | D16, D18, LOD (Places here) |
| 7 | U-REGION-1 | L | `WorldRegionView` na camada Surface; presença ponto/região/ambos; toque na região ligado | D7; tablet 20 Jan |
| 8 | U-MARK-CLOSE | S | skill `domain-review` | todas |
Tamanhos e números finais afinam-se na sessão de tablet (20 Jan); até lá as rondas usam a recomendação.

## 8. Decisões abertas (rec. tomada até ele responder; prints na página v5, §11)
- **Decididas, não voltam:** D1-D3, D10-D15; aceites no geral (29 Dez 23h): D4 (uGUI no grupo), D6 (efeitos por estado), D7 (regiões Quiet/Soft glow/Spotlight), D9 (aro dourado por fora), D17 (3 níveis fixos). D5 = D10 + D11. Ver §10.
- **D8 Forma da legenda «Map key»:** A = uma folha com o «como se lê» em cima e duas secções numeradas (1 · tipo de lugar = cor + símbolo, com o nome da cor; 2 · estado = a linha), mais 3 marcas da app (escolhido, dourado, esbatido); o Tempo abre-a na secção 2, os Filtros na 1 · B = duas abas. → **Rec.: A** (o visitante vê as duas dimensões juntas; B esconde metade).
- **D16 Pontos pequenos e juntos (visitante longe):**
  - (a) versão: V1 «Places here» (lista) · V2 lupa quadrada no sítio · **V3 folha «Closer look» com a foto da zona** · V4 lupa no sítio + lista. → **Rec.: V3** (uma superfície do kit; foto + nomes dizem qual é qual; a lista em Full serve o leitor de ecrã).
  - (b) quando abre: toque com 2+ pontos debaixo do dedo, ou toque no +N do LOD; com 1 ponto vai direto ao On tap. → **Rec.: sim** (sem gesto novo).
  - (c) a foto: congelada (o fotograma da câmara no momento do toque, recortado à zona) vs ao vivo (treme 3,5×) vs a imagem da parede (só onde existe: Panorama). → **Rec.: congelada**, com as marcas redesenhadas por cima (nítidas a qualquer distância).
  - (d) o número do toque: `UIAccessibility.MinTapTarget` 44 vs token `--ts-touch-target` 48. → **Rec.: um só número, no token; o valor é teu (fica 48 até decidires).**
- **D18 A marca no ecrã (legenda, «Closer look», chips, filtros, cartão):** fazer crescer o `TsRingMark` do kit (L3) para face + símbolo + linha + selo, desenhado pela mesma `RingMarkRule` que o `MarkerView` usa no mundo · ou uma peça nova `TsPlaceMark`. → **Rec.: crescer o `TsRingMark`** (já existe, já tem os 5 traços; uma regra, duas vistas; nenhuma peça nova).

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
