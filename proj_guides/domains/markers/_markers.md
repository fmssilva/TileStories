# Marcadores · plano do domínio (v3, 29 Dez)
Estado: inventário feito; 9 decisões abertas (§8). Este doc é a casa única do domínio: diz o que é agora e o que falta. Fontes antigas ligadas, nunca copiadas. Página de decisão (prints): `markers_v3/index.html` no scratch desta sessão, a publicar pelo Arquiteto.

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
| Regiões: `POIData.regions` (`WallShape`), toque «ponto mais perto senão região menor» | CONSTRUÍDO (dados + regra); **nada desenha, toque não ligado**; 0/26 lugares com região | `WallShape.cs`, `OnTapRule.cs` (`TapCandidate` só em testes) |
| Presença por nível: ponto / região / ambos; receita On tap por nível | CONSTRUÍDO só no Lab | `lab_src/src/world/world.js` `placePresence`, `lv:looks` |
| Guia: endereço `w:<id>`, moldura Show, fora do ecrã | CONSTRUÍDO | DC-272, DC-275, `WallShowTargets`, `ChosenPlaceGuide` |
| Guia: endereço de região `w:<id>/d:<região>`; «em destaque» | ABERTO | DC-275 (à espera); v1 §2.6 |
| Lugares de teste fora da parede | CONSTRUÍDO | WM-12 `WallDataFiles.DropDevFixtures` |
| Legenda | **nada** (4 legendas parciais: `StatusBlockView`, `WallLocatorBlockView`, Lab `csLegend`, `conditionHtml`) → §8 D8 | — |
| Kit: `TsRingMark` + `RingMarkRule` (5 traços) duplicam `MarkerRingView` + `StatusRamp` | CONFLITO (duplicação) → §7 ronda 2 | `Services/Runtime/Ui/Components/Messages/` |
| Aspeto por parede em `markers.json` (forma, cor/tam. do ícone, ratio do aro/selo, fonte, efeitos) | DECIDIDO DH-07, **CONFLITO com a regra do aspeto de 29 Dez** (sem linhas de aspeto por parede) → §8 D3 | 2.1 Marker, 2.3, 2.4 |
| Interesse da visita ×1.3/×0.8 | marcado decidido no índice, não construído; v1 D12 propunha esbater | 2.4 `mk:rank` → fica no domínio Pesquisa |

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

## 8. Decisões abertas (rec. tomada até ele responder)
- **D1 Regra do tamanho:** cm por nível (2.2) com chão e teto no ecrã, toque ≥ 44 pt. Opções: hoje (só cm) · decidido em papel (cm + 44 px) · ideia dele C (20/15/10 + teto) · D (C + chão por nível). → **Rec.: D**, com casas que já existem (cm na 2.2; teto/chão nas células da classe Marker; `WorldSizeRule`).
- **D2 Níveis:** 5 → 3 (Hub/Landmark/Detail) + `importance` do LOD. → **Rec.: 3.**
- **D3 Aspeto por parede vs regra do aspeto:** → **Rec.: aspeto no kit; a parede guarda só significado.**
- **D4 Casa do código:** uGUI `MarkerView` (WC dec. 10) vs peça UI Toolkit nova. → **Rec.: fica uGUI até ao tablet.**
- **D5 Valores da Condição:** «intacto» sem aro; selo desligado (já é a omissão). → **Rec.: sim.**
- **D6 Efeitos por nível vs por estado:** → **Rec.: por estado; só o destaque do Guia respira.**
- **D7 Regiões:** Quiet em repouso · Soft glow no escolhido · Spotlight no destaque. → **Rec.: sim.**
- **D8 Legenda:** um painel «Map key». → **Rec.: sim, aberto pelo Tempo e pelos Filtros.**
- **D9 Pesquisa/período = aro dourado por fora** (Tempo D9 pedia halo). → **Rec.: aro por fora; halo só do Guia.**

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
