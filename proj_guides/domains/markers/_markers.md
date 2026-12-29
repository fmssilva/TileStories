# Marcadores · plano do domínio (v3, 29 Dez)
Estado: inventário a fundo feito (v4); decisões abertas em §8 (D1-D3 decididas, §10). Este doc é a casa única do domínio: diz o que é agora e o que falta. Fontes antigas ligadas, nunca copiadas. Página de decisão (prints): `markers_v4/index.html` no scratch desta sessão (v3 substituída), a publicar pelo Arquiteto.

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
| **Valores de aspeto escritos mais de uma vez** (regra «uma vez, no token»): tinta do aro #E3BD72, tinta dos efeitos #F2CA71, rácios 0.36/1.18/0.56, giro 60°/s, cor do ícone #F2ECD3, pulso/ripple/halo, cinza #71717A (4×), alfas do tempo 0.3/0.45, cm de omissão 12 | ERRO (bug) → U-MARK-LOOK | `WallConfigData.cs:27-49`; `MarkerVisualSettings.cs:48-60`; `StatusRamp.cs:32,41`; `MarkerRingView.cs:66`; `MarkerCircleGlyphView.cs:14`; `WallRuntimeSettings.cs:58-108`; `Marker{Pulse,Ripple,Halo}Effect.cs`; `PlacePresenceRule.cs:51-52`; `MarkerHierarchyResolver.cs:56`; Lab `world.js:18-19`, `time-wall.js:28` |
| `soon: true` em 35/36 lugares do Panorama: só o Editor lê | CONSTRUÍDO (dados), sem leitor | `LiveSyncFieldMatrixTests.cs:351`; `places.js:162` |

## 3. As 6 dimensões (alvo)
- **Design/kit:** o aspeto do marcador vive só nos defaults do kit (tokens + página demo «Marcador da parede» na tab App, sem argumentos de aspeto); o domínio dá só significado (categoria, condição, nível). Um só desenho do traço: `RingMarkRule` (o `StatusRamp` passa a usá-lo).
- **Código:** `Framework/Wall/Runtime/Markers/` (vista `MarkerView`, uGUI) + `Rules/` (puras: `MarkerVisualResolver`, `MarkerHierarchyResolver`, `StatusRamp`, tamanho por `WorldSizeRule.PxForCm`). Nenhuma regra nova de tamanho.
- **Editor:** 2.1 Categorias · 2.2 Níveis (nome, prioridade, cm, nome visível) · 2.4 Condição (uma tabela) + Through time · 1.2.8 Classes › Marker (≥ 44 · no máximo · à frente da parede). Aspeto: só tab App.
- **Dados:** parede `markers.json` (category_styles, condição, hierarchy_levels, time_markers) · lugar `places/<id>.json` (category, hierarchy_level_key, status, regions) · app `world.json` (classe Marker). Aspeto sai do `markers.json` (migração v5→v6).
- **Settings (visitante):** só chaves do registo: `wall.labels` (LOD), «quanto se vê» (LOD, SE-32/44), `wall.pointers` (fora do ecrã). O domínio não cria chaves.
- **Navegação:** toque → On tap (`OnTapHost`) → cartão (`PathPage` do esqueleto); Back fecha o painel e devolve a parede «como a deixaste». Legenda = página do kit aberta pelos painéis do Tempo e dos Filtros, com caminho próprio.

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
| 2 | U-MARK-LOOK | M | Aspeto → kit: tokens + página demo «Marcador da parede» (níveis × condição × categorias, 4 looks, sem args); `StatusRamp` usa `RingMarkRule`; `markers.json` v6 tira as chaves de aspeto; 2.1/2.3/2.4 ficam só com significado | D3, D4 |
| 3 | U-MARK-SIZE | M | = WC W5 + W9: `MarkerView` lê `WorldSizeRule.PxForCm` (cm do nível + limites da classe), toque ≥ 44 pt, esconde sob controlos; níveis 5→3 (com U-LOD-DATA); cm→m numa regra | D1, D2; LOD |
| 4 | U-MARK-STATES | M | = U-TIME-MARK: tabela Condição única (P14); `PlacePresenceRule` ligado ao marcador; estados de atenção (escolhido, destaque, resultado, alvo, esbatido) e efeitos por estado | D5, D6; Tempo |
| 5 | U-MARK-GUIDE | S | `Enter(Featured)` + endereço de região + estado legível pelo Guia | 4; rondas do Guia 6-13 Jan |
| 6 | U-MAP-KEY | M | Legenda única (página do kit), substitui as 4 parciais | D8, 4 |
| 7 | U-REGION-1 | L | `WorldRegionView` na camada Surface; presença ponto/região/ambos; toque na região ligado | D7; tablet 20 Jan |
| 8 | U-MARK-CLOSE | S | skill `domain-review` | todas |
Tamanhos e números finais afinam-se na sessão de tablet (20 Jan); até lá as rondas usam a recomendação.

## 8. Decisões abertas (rec. tomada até ele responder; prints em `markers_v4/index.html`)
- **D1, D2, D3:** decididas (§10).
- **D4 Casa do código:** uGUI `MarkerView` dentro do `PlaceWorldGroup` (camada pelo `WorldStackRule`; o LOD fala com o grupo, nunca com o Canvas) vs peça UI Toolkit nova. → **Rec.: fica uGUI até ao tablet.**
- **D5:** substituída pela D10 + D11.
- **D6 Efeitos:** por estado, não por nível: repouso quieto; escolhido = face cheia + 1 ondulação; destaque do Guia = o único ciclo; resultado/alvo = aro dourado; filtro = esbatido; CTA só nos botões; Reduce Motion/Calm param o ciclo. → **Rec.: sim; colunas de efeito saem da 2.2.**
- **D7 Regiões:** Quiet em repouso · Soft glow no escolhido · Spotlight no destaque. → **Rec.: sim.**
- **D8 Legenda global (Marcadores + Tempo):** um painel «Map key» (tipos · tamanho · no tempo · marcas · fora do ecrã), página do kit, aberto pelo Tempo e pelos Filtros; substitui as 4 parciais. → **Rec.: sim.**
- **D9 Pesquisa/período = aro dourado por fora.** → **Rec.: aro por fora; halo só do Guia.**
- **D10 Linha do estado:** contorno cheio = de pé (proposta dele) vs sem aro (v3). Uma linha na cor da categoria; o padrão = quanto está de pé (cheio · longo · médio · curto · nenhum). → **Rec.: contorno cheio.**
- **D11 «Sem data» + «dano não avaliado»:** um estado «Não se sabe» = linha fina ondulada + «?». → **Rec.: sim.**
- **D12 Planeado / a construir no futuro / ainda não existe:** planeado = a construir no futuro (sem linha, meio transparente, selo relógio, ano); «ainda não existe» = valor Hide da linha «Before built» (Ghost = desenho do futuro). → **Rec.: juntar; Hide por omissão.**
- **D13 Símbolos:** PNG (`icon_key`, não muda por look/estado, a âncora some nos looks claros) vs vetor do registo (`TsIcons`; Premium traço, Playful carimbo cheio do kit). → **Rec.: vetor em todos os looks; PNG saem; um só conjunto de símbolos (o `symbol` do cartão).**
- **D14 Cores das categorias:** dados vs sementes vs kit. → **Rec.: paleta global do kit `--ts-surf-category-1..8`; a categoria guarda só o número da cor.**
- **D15 Ícone ou ponto:** limiar 24 pt; N1/N2 sempre com ícone (chão 28/24 pt), N3 sempre ponto (teto 20 pt); selo = 0,36 × marca e só com ícone. → **Rec.: sim (valores nas células do Editor da D1).**
- **D16 Pontos < 44 pt:** A toque largo 44 pt, centro mais perto · B «Places here» quando 2+ no toque · C lupa. Um só número no token `--ts-touch-target` (hoje 44 no código, 48 no token). → **Rec.: A + B; sem lupa; o número é dele (fica o token 48 até decidir).**
- **D17 Níveis acrescentáveis pelo developer:** → **Rec.: não; 3 fixos e globais (nome, prioridade, cm, teto/chão editáveis).**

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

### 29 Dez, 23h — comentários dele na página v4
- Concorda com as recomendações em geral; **D10-D15 aceites**.
- **D16 (pontos < 44 pt) não fecha:** mais estudo. O visitante pode estar longe (sentado num banco) e ver os marcadores pequenos e juntos; pede uma «lupa» quadrada ou num painel que amplia essa parte da parede, com LOD mais denso e mais labels lá dentro; juntar a opção painel + «foto da lupa no sítio do toque». Várias versões, UX simples, fácil de implementar.
- **Legenda global:** foca no que o visitante tem de decorar. Duas dimensões com nome claro: 1.ª **categoria do lugar** (cores e símbolos), 2.ª **estado do lugar** (o que cada linha/aro significa). Uso das cores explícito.
- Próximo: v5 — passagem funda pelas 6 dimensões (design/kit, código, Editor, dados, settings, navegação) + D16 + legenda revista.
