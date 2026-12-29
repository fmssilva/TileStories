# Marcadores e regiões na parede · estudo (29 Dez, v2: rascunho + crítico)

> **29 Dez, âmbito reduzido:** o LOD é um domínio próprio (`domains/lod/study/study.md`). Deste estudo deixam de valer aqui, por estarem lá (e revistos com prints): D4 (prioridade → campo de importância em 3 passos), D5, D6, D7, D10 e §2.3-2.4. Este estudo fica só com o marcador: tamanho, nível, estados, nome, região.

**Âmbito:** o que está desenhado na parede para identificar um lugar: o marcador (tamanho, nível, LOD, cachos, nome, desvio, orientação, anel/selo, efeitos), a região, e a linha. A Vida da parede, o Animate e o Compose ficam para o estudo de animações (BOARD linha 10), mas este estudo deixa a porta de movimento no mundo pronta para eles.

**Fontes lidas:**
- Docs de domínio: `_1.2`, `_2.1`, `_2.2.1`, `_2.2.4`, `_2.3`, `_2.4`, `_2.5`, `_4.1.8`.
- Decisões: `design_review/decisions/wall-markers.md` (WM-01..12, WM-80), `wall-panel.md`, `styles.md`, `time.md`.
- Mundo e kit: `domains/world-container/_world-container.md` (§4, §12, §20g-h), `domains/app-tab/kit_use_audit.md` (W1-W6, lacunas 3-4).
- `BOARD.md` e a revisão `TestEvidence/review_29dez/mundo.md` + `app.md`.
- Código: Lab `world/world.js`, `labels.js`, `loupe-plan.js`, `core/effects.js`; Unity `Wall/Runtime/Markers/**`, `Rules/**`, `Data/**`.
- Pesquisa online (fontes no §7).

**Imagens desta pasta:**
- `01_unity_hoje_cm_grandes.jpg`: Unity hoje, LivingRoom, marcadores a 30 cm e o nome «The Camera» grande.
- `02_unity_hoje_cm_pequenos.jpg`: Unity hoje, Panorama, marcadores a 4-9 cm, ilegíveis.
- `03_maqueta_dc12_linguagem.jpg`: a maqueta decidida dc-12, a linguagem a seguir.
- `size_models.png` / `.svg`: os 3 modelos de tamanho no ecrã.

---

## 1. O que existe

### 1.1 Decidido (papel)
| Tema | Decidido | Fonte |
|---|---|---|
| Tamanho | «cm por nível com mínimo 44 px» (rec.); «só dados, sem desenho novo antes do tablet» | WM-03, WM-10 |
| Tamanho (contradiz) | «tamanho constante no ecrã em pt, preso aos 48 pt de toque; o `size_cm` passa a tamanho do estilo» | `_4.1.8` §2.8 (16 Nov) |
| Toque | aparece de 3 maneiras: 44 px (WM-03), 44 pt (WP-137), 48 pt (`_4.1.8`) | — |
| Nomes | tamanho fixo no ecrã; o nome debaixo de um painel aberto esconde-se | WM-05 |
| LOD | por distância, só nos marcadores | WM-04 |
| Afinar LOD e tamanho | no aparelho; nunca feito | WM-06 (diz «7 jan»; outros dizem 7 dez) |
| Desempate | «o de menor prioridade cede» | WM-03 rec. (o Unity ainda usa `symmetric`) |
| Escada | painel aberto › Azu › marcadores › nomes; linhas e remendos nunca se mexem | WP-48 |
| Playful | nomes e setas levam a bolinha da cor da categoria; pontos de estado proibidos | WM-09, WM-11 (Dev ✅) |
| Estado | ritmo do tracejado do anel, nunca só cor; selo opcional | `_4.1.8` §2.4 |
| On tap | marcador fica visível e «Selected» na cor da categoria; sem anel do On tap | OT-128, OT-C2 |
| Linha | do centro do marcador ao centro do painel, por trás, S suave | WP-59/OT-59 |
| Profundidade | marcador 5 cm à frente da parede; uma peça pousada tapa-o (`SinkUnder`) | §20g, 26 Dez |
| Medalhão | é o disco do marcador (ícone + nome), não uma peça nova | §20g |
| Hierarquia | parede › zona › lugar › peça | MD-188, rec., **sem o OK dele** |
| Regiões | 9 estilos e base «Soft glow» | `_4.1.8` §4 (Lab v17) |
| Movimento | no máximo 2 coisas animadas ao mesmo tempo; Reduce Motion = parado e fades | `_4.1.8` §2.5 |
| Vida da parede | «sem orçamento imposto» (13 Nov) vs «orçamento editável» (WM-01 rec.) | — |

### 1.2 Construído no Unity (fora do kit)
- **Marcador:** `POI_Marker.prefab` (uGUI em espaço do mundo + TMP Oswald Bold).
  - Tamanho = `size_cm` do nível, em metros na parede. **Sem mínimo nem máximo no ecrã.**
  - LivingRoom: 30/20/15/10/7 cm (5 níveis). Panorama: 9/7/6/5/4 cm.
  - `WorldSizeRule.MinMarkerPx = 44` e a classe Marker existem, mas ninguém as chama.
  - Ver prints 01 e 02: perto é enorme, longe é um ponto. É o problema que o developer viu.
- **LOD** (`LODController`, 872 linhas): cone de visão → distância efetiva (÷ zoom da parede plana) → faixas (<2 m todos, <7 m 15, além 5) → densidade (raio 40 px: encolher ≥ 2 vizinhos, cacho ≥ 5) → teto → visibilidade → desvio. Histerese 0,5 m, avalia a cada 0,2 s, fade 0,3 s.
- **Cachos:** `ClusterGrouping` (union-find a 40 px, encadeia, nunca junta dois troços) + `MarkerClusterView` (tarte + «+N», ×1,2). Um toque aproxima.
- **Nomes e desvio:** `MarkerOverlapResolver` (890 linhas; 3 algoritmos, força por omissão, 40 px, máx. 120 px). Desempate `symmetric`, e `PriorityLadder` existe mas não corre. O Tuck também mexe na etiqueta: **2 donos**.
- **Orientação:** `MarkerBillboard` + `MarkerChildOrientation` + `MarkerOrientationResolver`.
  - 3 modos, override por nível, pitch 80°.
  - Já houve um bug de nomes espelhados (corrigido na U-CL-WALL).
- **Anel e selo:** sprites próprios (`MarkerRingView`), cores em código (`StatusRamp`, `#E3BD72`).
  - O kit já tem `TsRingMark` + `RingMarkRule` com as mesmas 5 linhas, por isso as linhas estão definidas 2×.
- **Efeitos:** Pulse, Ripple, Halo, Beacon, Reveal, por nível. **Não respeitam o Reduce Motion nem o Calm** e não contam no orçamento (W4).
- **Linhas:** `MarkerLeaderLine` (LineRenderer próprio) + `WorldLineView` (On tap): **2 donos de linha** (W6).
- **Regiões:** só dados (`WallShape`, `place.regions`). Usadas para o toque e o encaixe. **Nada as desenha em runtime.**
  - `RegionDrawer` é outra coisa: a gaveta de pontos de média no Editor.
  - A camada «Superfície» está reservada no `WorldStackRule`.
- **Zonas:** `ZoneData` + `WallZoneRule` (lógica pura); o Panorama tem 3 secções.
- **Só demo** (`Wall/Dev`): MarkerGallery, ClusterGallery, OrientationGallery, DisplacementGallery, Outline/EffectsPreview. As cenas reais (LivingRoom, PanoramaDev) usam o `LODController` verdadeiro.

### 1.3 Só no Lab
- Marcadores em **pt fixos no ecrã**: Glass chip 32, Pin dot 16, Tile 36, Medallion 44. Interesse ×1,3/×0,8.
- 3 níveis (Hub, Landmark, Detail), cada um com o seu aspeto.
- **Nomes por posições candidatas:** à direita, depois esquerda, cima, baixo e 4 cantos. Ficam dentro da faixa livre e fogem de modelos, Azu e chrome.
- **Sem LOD.** Os cachos só existem na lupa (líder a 44 pt).
- **9 estilos de região desenhados:** linha, brilho, preenchimento, intro/idle/focus.
- Os efeitos de marcador têm Calm/Reduced = parado.

### 1.4 Diagnóstico
São três sistemas que não concordam:
- Unity em cm puros.
- Lab em pt puros.
- As decisões a meio caminho (WM-03).

O LOD do Unity é pesado (faixas + teto + encolher + cachos + força + Tuck: 6 mecanismos para «não sobrepor») e nunca foi afinado num aparelho. A maqueta decidida (dc-12) mostra outra coisa: discos pequenos com ícone de linha e o nome num chip, sempre do mesmo tamanho.

---

## 2. Modelo recomendado (v2, já com o crítico)

### 2.1 Tamanho: pt constante por nível (avaliação da ideia 25/15/8 cm)

![modelos](size_models.png)

**A ideia do developer (chat de 29 Dez):** tamanho real por nível (25/15/8 cm) + teto no ecrã (1,3/1,0/0,8 cm) + mínimo de 44 px. Contas num iPad 11" com câmara de 60° (painel B):
- **O tamanho real quase nunca manda.**
  - O nível 1 só é «real» entre 4,0 e 6,1 m.
  - O nível 2 só entre 3,1 e 3,7 m.
  - O nível 3 nunca: o teto de 0,8 cm é mais pequeno do que o mínimo de 44 pt (≈ 0,85 cm).
  - No telemóvel a janela é de ~1 mm.
- **A partir de ~6 m os 3 níveis colam nos 44 pt.** A hierarquia desaparece onde a parede tem mais lugares.
- **Os rácios não batem:** na parede 3,1 : 1,9 : 1, nos tetos 1,6 : 1,25 : 1.
- **As unidades estão erradas.**
  - «44 px» tem de ser 44 pt: no iPad 44 px dá 4 mm.
  - Os cm físicos no ecrã dependem do `Screen.dpi`, que no Android não é fiável.
- **O que fica da ideia:** «um teto e um chão por nível». Isso já é a linha *Classes › Marker › Size (cm · at least · at most)* da 1.2.8, com o `WorldSizeRule.Limit`, que existe e não está ligado aos marcadores.

**Recomendado: tamanho constante por nível, em pt.**
- Na linha Marker da 1.2.8 põe-se *at least = at most* em pt, por nível. É a regra da `_4.1.8` §2.8 e a da maqueta dc-12.
- Não precisa de fórmula nova nem de dado novo de tamanho.
- **A área de toque é sempre ≥ 44 pt**, invisível e separada do desenho.
- O painel C mostra uma variante com ±15 % de profundidade. **Não a recomendo para já**:
  - só mexe entre 2,6 e 3,5 m;
  - as faixas dos níveis cruzam-se (nível 1: 37-51 pt, nível 2: 29-39 pt);
  - a distância do tracking treme, e com ela as caixas e os choques.
  - Se no tablet faltar «sensação de profundidade», liga-se o `Follow` já existente da 1.2.8 sobre a largura vista S, suavizada pelo `SizeCalm` (zona morta de 10 %), nunca sobre d cru.

**Valores iniciais, a afinar no tablet a 20 Jan.** Seguem a dc-12 (prints 03).
| Nível | Forma no repouso | Tamanho do desenho | Nome |
|---|---|---|---|
| 1 Hub | medalhão: disco com ícone de linha | 44 pt | por baixo, letra display 15 pt; Playful: etiqueta com pezinho |
| 2 Marco | **chip = o próprio marcador**: bolinha da categoria + nome + › | altura 32 pt, texto 14 pt | dentro do chip |
| 3 Detalhe | ponto: disco 20 pt com aro | 20 pt (toque 44) | só quando escolhido ou de perto (§2.4) |

- **Telemóvel** (390 pt de largura, ao alto): cabem ~6-10 chips com a barra e a nav. Os mesmos pt; a regra de colocação (§2.3) faz o resto. Os prints do telemóvel são obrigatórios em cada ronda.

### 2.2 Hierarquia: 3 níveis + prioridade por lugar
- **3 níveis** (Hub, Marco, Detalhe), como no Lab e na dc-12. Os 5 do Unity juntam-se: 1→1, 2→2, 3-5→3.
- **Dado novo `place.priority`** (inteiro; vazio = 0). Hoje a prioridade é só por nível (`hierarchy_levels[].priority`). A junção dos níveis 3-5 mexe em 18 de 25 lugares da LivingRoom e 19 de 36 do Panorama.
  - A migração (`WallDataFiles`) escreve `priority` a partir do nível antigo, para a ordem ficar igual.
  - O Editor ganha a coluna «Priority» na tabela de lugares.
- **O nível decide 4 coisas, e só estas:** forma e tamanho, quando aparece (§2.3), quando mostra o nome (§2.4), e quem ganha um choque.
- Os efeitos, os atrasos de entrada e a orientação deixam de ser por nível (§2.6).

### 2.3 LOD + cachos + desvio → uma regra de colocação
Hoje há 6 mecanismos: faixas, teto, encolher, cachos, força e Tuck. Proponho trocá-los por **uma regra pura `MarkerPlaceRule`** (`Rules/World`), corrida no passe único do `WorldLayer.LateUpdate`, depois da pose da câmara. É o modelo dos mapas (Mapbox `symbol-sort-key`).

1. **Presença pela largura de parede vista S**, não pelos metros ao visitante.
   - S já existe no `WorldSizeRule.Follow` e no `SizeCalm`, e serve igual no modo câmara, no modo foto com zoom, no telemóvel e no tablet. Os metros não serviam: o Panorama impresso (troços de 240 × 114 cm, visto a 1-3 m) mostrava sempre tudo.
   - Nível 1: sempre.
   - Nível 2: quando S ≤ 6 m.
   - Nível 3: quando S ≤ 2,5 m.
   - Histerese de 10 % (a do `SizeCalm`).
2. **Ordem:** nunca esconder › nível › `place.priority` › mais perto do centro do ecrã. É a escada WP-48 com o `PriorityLadder`, que passa a correr; o `symmetric` sai.
3. **Nunca se escondem:**
   - o escolhido;
   - o fixado;
   - o «em destaque» (Guia, próxima paragem do percurso);
   - os resultados da pesquisa;
   - o alvo de um jogo.
   - Se um deles calhar debaixo de uma zona a evitar (painel, Azu, barra), **encosta-se à borda** com o indicador de borda dos Helpers, em vez de desaparecer.
   - O nível 1 só cede a estes.
4. **Colocar:** por essa ordem, cada marcador ocupa a sua caixa de toque de 44 pt.
   - Se chocar com uma caixa já posta, esconde-se (fade de 250 ms). Nunca encolhe, nunca é empurrado: o marcador é o sítio.
5. **Estabilidade:**
   - quem estava visível ganha 15 % de folga;
   - uma mudança só vale ao fim de 2 ciclos (~0,4 s);
   - o nome tenta primeiro o lado onde estava.
6. **Agregar o que fica escondido:** «+N» sem tarte e sem saltos.
   - Com zonas (`ZoneData`), o «+N» vai na etiqueta da zona.
   - Sem zonas (a LivingRoom não tem), vai como selo «+N» no marcador visível mais próximo do mesmo troço que o escondeu.
   - Um toque no «+N» pede para se aproximar (pílula dos Helpers) ou faz zoom (parede plana), e abre a lista «Lugares aqui» (fallback acessível).
   - Num jogo **Find**, o «+N» não conta as zonas do jogo: não dá a resposta.
   - Sobre a pesquisa: agregar ajuda (Köppel 2021: «super labels» deram 90 % vs 73 % e 22 s vs 52 s). O que a pesquisa critica é o cacho geométrico que salta com o tremor (Azuma 2003). Por isso fica uma agregação semântica e estável, e sai o disco de cacho.
- **O que se apaga:**
  - `ClusterGrouping`, `MarkerClusterView` e `MarkerClusterSelectable` (o `WorldLayer.Hold` deixa de as nomear);
  - o modo de encolher e o teto por faixa;
  - o `MarkerOverlapResolver` (3 algoritmos);
  - o Tuck sobre a etiqueta;
  - o `DisplacementTieBreakStrategy`.
- **A projeção:**
  - pontos atrás da câmara (z ≤ 0) e troços de costas ou rasantes (`WallFaces`) são cortados;
  - parede perdida ou Away: segue o `PlaceGroupRule.Lost` (esvai 300 ms, ancorado).

### 2.4 Nomes
- **Quando há nome:**
  - nível 1: sempre;
  - nível 2: é o próprio chip;
  - nível 3: só o ponto, a não ser que esteja escolhido ou S ≤ 1,5 m.
  - Com o texto a 200 % muitos nomes não cabem; o escolhido e o nível 1 nunca perdem o nome.
- **Posição** (posições candidatas do Lab), primeiro a anterior:
  - Hub: por baixo › direita › esquerda › cima;
  - chip: centrado no ponto › desvia até 1 caixa e volta.
  - Sem sítio livre → o nome esconde-se e o ponto fica.
- **Sem linha guia.** O nome está sempre colado ao seu ponto, e a `MarkerLeaderLine` sai. O «pezinho» da etiqueta Playful da dc-12 é desenho do chip (token), não uma linha.
- **Aspeto:**
  - chip dc-12: vidro (Premium) ou balão com contorno da tinta (Playful);
  - bolinha da categoria (WM-11);
  - › em todos os chips, como na maqueta.
  - **ST-21 (maiúsculas no Premium) contradiz a dc-12** (frase/título): decisão D9.
- **Dono único:** a `MarkerPlaceRule`. O Tuck passa só a declarar zonas a evitar.

### 2.5 Casa do marcador (D1, 3 opções)
| | A · como hoje: canvas uGUI no mundo | **B · UI Toolkit no mundo (rec.)** | C · camada de ecrã do mundo |
|---|---|---|---|
| Como | `POI_Marker.prefab` + TMP, cm | documento UI Toolkit `WorldSpace` (a porta que o `WallPanelView` já usa para o On tap), escalado a cada frame para os pt do nível, sentado com `WorldLayers.Seat(Markers, MarkerCm)` | `ScreenStack.World` (−1), por cima de tudo o que é mundo |
| Kit / tokens | não (W1-W4 ficam) | sim: as peças do kit e o `UiMotion` diretos | sim |
| Profundidade decidida (§20g-h, 24 Dez) | mantém | **mantém**: a peça pousada tapa o marcador, o painel por cima | **parte**: os marcadores ficam por cima das peças, do painel e do 3D, e os toques do marcador roubam gestos das peças |
| Orientação | 3 classes, 3 modos | vira-se para a câmara, um só modo (o do On tap) | nenhuma |
| Custo | — | 1 documento por marcador: medir 40 marcadores no telemóvel (orçamento na ronda) | o mais leve |

**Rec. B.** Guarda a decisão de profundidade dele e põe o marcador no kit. Se B falhar o orçamento no telemóvel, cai para C apenas para os pontos de nível 3.

### 2.6 Estados e efeitos (por estado, não por nível)
| Estado do lugar / da parede (§12) | Marcador | Toques | Ocupa caixa? |
|---|---|---|---|
| Repouso | parado (sem pulse, ripple nem contorno a rodar) | sim | sim |
| Em destaque (1 por vista: Guia, próxima paragem) | halo a respirar = **o único loop** | sim | sim, nunca esconde |
| Toque | sobe 14 % + sombra + 1 ripple (≤ 400 ms) | — | — |
| Escolhido (On tap aberto) | «Selected» na cor da categoria (OT-128) | sim | sim, nunca esconde |
| Dentro (página no mundo): os outros lugares | esbatidos a 40 % | não | não |
| A pousar / a mexer numa peça | inerte (`WorldLayer.Hold`) | não | sim |
| Parede a animar | escondidos | não | não |
| Fora do período (tempo) | fantasma / «Hollow −1755» (`time/_time.md`) | sim | sim |
| Filtro de interesse | fora do filtro = esbatido (o ×1,3/×0,8 do Lab sai: tamanho é hierarquia) | sim | sim |
| «Olha aqui» | `Helpers.Show(Beacon)` (W5) | — | — |

- **Orçamento:** 1 loop + no máximo 2 transitórios. Reduce Motion: fades, sem escala. Calm: sem loop.
- **Porta:** na opção B o marcador anima pelo `UiMotion` (já tem a porta). O `WorldMotion` (lacuna 3) fica só para as regiões e as linhas, que não são UI Toolkit.

### 2.7 Regiões: 4 estilos v1
| v1 | Para | Valores (`_4.1.8`) |
|---|---|---|
| **Soft glow** | o lugar escolhido que tem região | linha 0,4 cm (1,2-4 px), cantos 0,5, brilho 2 cm, tinta 0,18 esbatida 2 cm, sombra de contacto |
| **Hairline** | cornijas e contornos finos (por escolha) | 0,3 cm, brilho 0,4, sem tinta |
| **Quiet** | **por omissão**: nada em repouso | — |
| **Spotlight** | 1 herói por vista (Guia) | escurece 0,55, esbatido 8 cm, uma máscara; medir o custo no telemóvel |

- **Os outros 5 vão para os seus donos:**
  - Focus brackets = a moldura H13 dos Helpers.
  - Route = Percursos.
  - Wash, Inner light e Media window = Vida da parede / Animate (camada Superfície).
- **Um só realce para «escolhido».** Lugar com região: Soft glow, e a moldura do lugar escolhido não se desenha. Lugar sem região: a moldura.
- **Uma região invisível (Quiet) não recebe toques.** O toque é do marcador.
- **Tremor:** o contorno incha 2 cm e a borda é suave.
- **Desenho:** `WorldRegionView` faz uma malha a partir do `WallShape` + um shader, na camada Superfície. Não leva chave nova do visitante: as regiões mostram-se pelo estado (escolhido, Guia).

### 2.8 Linha
- Uma peça do kit, **`TsWorldLine`** (lacuna 4): reta, S suave ou mola, núcleo sobre halo, ≤ 6 px.
- O On tap passa a usá-la. A `MarkerLeaderLine` sai.

### 2.9 Simplificações em resumo
| Sai | Entra |
|---|---|
| faixas + teto + encolher + cachos + força + Tuck na etiqueta | 1 regra de colocação + «+N» estável |
| presença em metros | presença pela largura vista S |
| 5 níveis com prioridade por nível | 3 níveis + `place.priority` |
| efeitos por nível (4 + atrasos) | efeitos por estado, 1 loop |
| uGUI + TMP + 3 classes de orientação | UI Toolkit do kit no mundo |
| 2 linhas | 1 linha |
| 2 anéis | `TsRingMark` |
| 9 estilos de região | 4 estilos + donos |

---

## 3. As 6 dimensões por peça
Nó do Editor: **1.2.8 In the world** (a numeração atual; a 1.2.11 é antiga).

| Peça | Design + kit (esqueleto, tokens) | Código (dono) | Editor | Dados | Settings | Navegação |
|---|---|---|---|---|---|---|
| **Marca do lugar** (medalhão / ponto) | **`TsPlaceMark`** novo no kit (disco, ícone de linha, aro, sombra, `TsRingMark`, selo off, estados); tokens `--ts-cmp-place-mark-*` (size por nível, rim, shadow, lift); cores das categorias = tokens de tema (W3). O kit não sabe o que é uma parede | contentor: `PlaceWorldGroup` cria-a no documento do mundo (opção B), `WorldLayers.Seat` | 1.2.8 › Classes › Marker: Size *at least = at most* em pt **por nível** (a célula passa a ter 3 valores) · 2.2 Levels (3) · 2.5 «esta parede muda» | `markers.json` levels: `size_pt`, `shows_at_m` (S); `size_cm` lido e migrado | nenhuma nova; Reduce Motion e Calm; escala de texto | toque → On tap (router, `PlaceSelect`) |
| **Chip / nome** | **`TsChip` alargado** (bolinha + › já existem, `IconAtEnd`; falta o pezinho Playful e a variante «na parede»); tokens `--ts-cmp-chip-wall-*` | `MarkerPlaceRule` decide o lado e mostra/esconde; o kit desenha | 1.2.8 › Classes › Label (tamanho, folga 6 pt) · 2.3 | `level.label`: always / chip / when_near | `wall.labels` (existe) | igual |
| **Colocação** | — (regra) | `MarkerPlaceRule` (pura, EditMode) + `PriorityLadder`; o `LODController` fica só com o corte por cone e a cadência; saem `MarkerOverlapResolver`, `ClusterGrouping`, `DisplacementTieBreakStrategy` | 2.5 › Placement: «Shows when the wall seen is ≤ (m)» por nível, histerese, ciclo · ▶ «Who shows» | `place.priority` (novo), `lod_settings` → por nível | — | — |
| **«+N» e «Lugares aqui»** | selo «+N» = `TsRingMark`/badge do kit; lista = `TsList` | regra conta por zona ou troço | 3 Places › Zones (existe) | `zone.id` opcional | — | toque → pílula «Aproxime-se» (Helpers) ou zoom; lista → On tap do lugar |
| **Estados/efeitos** | estados no `TsPlaceMark`; `UiMotion` | `PlaceGroupRule` (estados §12) → marca | 1.2.9 Effect defaults › Marker (só leitura: estados) | «em destaque» é runtime (como o `WorldItem.Pinned`), não é dado | Reduce Motion, Calm | — |
| **Região** | `WorldRegionView` (malha + shader), 4 estilos; tokens `--ts-cmp-region-*` | contentor, camada Superfície pela `WorldLayers.Seat`; `WorldMotion` (lacuna 3) | 2.4 Region style (4) · 3 Places › region (a forma existe) | `place.regions` (existe), `region.style` | nenhuma | toque só quando visível |
| **Linha** | `TsWorldLine` (lacuna 4) | o On tap chama; `WorldLineView` migra | 1.2.8 › Classes › Line (existe) | — | — | — |

**Demos (tab App, regra 8):** uma folha de opções «Marca do lugar» sobre o Panorama impresso, com estes ▶:
- 3 níveis × S = 1 / 3 / 8 m;
- telemóvel e tablet;
- muitos lugares (quem se mostra e o «+N»);
- os que nunca escondem;
- os estados do §2.6;
- os 4 estilos de região.

As galerias do `Wall/Dev` (Marker, Cluster, Orientation, Displacement) saem quando a folha existir. Cada ronda fecha com **prints da app real** (LivingRoom + Panorama, telemóvel + tablet, 4 looks), e não só com a demo (BOARD l.16).

---

## 4. O crítico: o que disse e como o plano responde
| # | Achado | Resposta |
|---|---|---|
| 1 | **Bloqueador:** pôr os marcadores na camada de ecrã desfaz a profundidade decidida a 24 Dez (painel, peças e 3D por baixo; toques roubados) | Nova opção **B (UI Toolkit no mundo, já usada pelo On tap)** = rec.; a camada de ecrã só como recurso (§2.5, D1) |
| 2 | **Bloqueador:** o WM-10 diz «sem desenho novo antes do tablet»; o raio de mudança é enorme (46 ficheiros de teste, 65 de runtime, 32 assets) | Fases: até 20 Jan as rondas de kit e tamanho (com prints reais), a regra de colocação como dado e EditMode; a troca grande só com o teu OK (D2, §6) |
| 3 | Não segue a dc-12: o nível 2 é um chip sem disco, o nome do Hub vai por baixo, › em todos | Corrigido (§2.1, §2.4); ST-21 vs dc-12 → D9 |
| 4 | Presença em metros não serve (Panorama impresso, zoom da foto, telemóvel ≠ tablet) | Presença pela largura vista S (`SizeCalm`) (§2.3) |
| 5 | ±15 % quase um degrau; «as faixas nunca se cruzam» é falso; o tremor do d | p = 0 recomendado; profundidade só pelo `Follow` sobre S, se o tablet pedir (§2.1) |
| 6 | A 1.2.8 › Classes › Marker já tem at least / at most; numeração 1.2.11 errada | Usada em vez da fórmula nova; numeração 1.2.8 (§2.1, §3) |
| 7 | Esconder no choque pode sumir o importante; Guia `Spot()` precisa da caixa | Lista «nunca esconde» + encosto à borda + «Lugares aqui» (§2.3) |
| 8 | A pesquisa citada apoia agregar, não o contrário | Corrigido: fica «+N» estável e semântico; sai o cacho geométrico (§2.3) |
| 9 | Projeção: 1 frame de atraso, z ≤ 0, troços de costas, perdida | LateUpdate do `WorldLayer`, cortes, `PlaceGroupRule.Lost` (§2.3) |
| 10 | Faltavam os estados §12, o tempo, os jogos e o filtro | Tabela de estados (§2.6); Find sem «+N» (§2.3) |
| 11 | Migração por especificar; não há `place.priority` | Campo novo, migrador, coluna no Editor (§2.2) |
| 12 | `TsWallLabel` duplica o `TsChip`; «Wall» no kit; `UiMotion` já serve | `TsChip` alargado, `TsPlaceMark`; `WorldMotion` só regiões e linhas (§2.6, §3) |
| 13 | Dois realces para «escolhido»; o spotlight tem custo; região invisível com toque | Um realce só; medir o spotlight; Quiet sem toques (§2.7) |
| 14 | `wall.regions` contra «nenhuma chave nova»; `featured` não é dado | Chave retirada; «em destaque» é runtime (§2.7, §3) |
| 15 | Falta o telemóvel; a ideia 25/15/8 sem fonte | Telemóvel em §2.1 e nos prints; fonte = chat de 29 Dez |
| 16 | Texto a 200 %; leitor de ecrã | Nível 1 e escolhido nunca perdem o nome; «Lugares aqui» + UI Toolkit acessível (§2.3-2.4) |
| 17 | Tamanho das rondas | L partida em fatias (§6) |

---

## 5. Decisões do developer
*(rec. = o que sigo se não responderes)*

1. **D1 · Casa do marcador:**
   - A. Fica como hoje.
   - **B. UI Toolkit no mundo (rec.).**
   - C. Camada de ecrã.
   - Mantém-se a profundidade real de 24 Dez? **rec.: sim, por isso B.**
2. **D2 · WM-10 «sem desenho novo antes do tablet».** **rec.: anular em parte:**
   - antes de 20 Jan: as rondas 1-3 do §6 (kit, tamanho em pt, regra de colocação), para o tablet ter o que afinar;
   - depois de 20 Jan: as regiões e a limpeza final.
3. **D3 · Tamanho:**
   - **rec.: pt constante por nível (44 / chip 32 / 20), toque ≥ 44 pt.**
   - A ideia 25/15/8 cm + teto sai, pelas contas do §2.1.
   - A profundidade (`Follow` sobre S) fica desligada até ao tablet.
4. **D4 · 3 níveis + `place.priority`.** **rec.: sim.** A migração guarda a ordem de hoje.
5. **D5 · Cachos.** **rec.: sai o disco de cacho**; fica o «+N» na zona ou no vizinho + «Lugares aqui».
6. **D6 · Quem nunca se esconde.** **rec.:** escolhido, fixado, em destaque, resultado da pesquisa, alvo de jogo. Debaixo de um painel encostam-se à borda.
7. **D7 · Presença.** **rec.: pela largura vista S** (nível 2 ≤ 6 m, nível 3 ≤ 2,5 m), não por metros ao visitante.
8. **D8 · Regiões.**
   - **rec.: Quiet em repouso; 4 estilos v1; um realce só para «escolhido»; sem chave nova.**
9. **D9 · Maiúsculas.** A ST-21 pede maiúsculas no Premium; a dc-12 usa frase/título nos chips. **rec.: seguir a maqueta (regra 7) e retirar a ST-21 dos nomes da parede.**
10. **D10 · Linha guia.** **rec.: sai.** O pezinho Playful é desenho do chip.
11. **D11 · Efeitos por estado** (1 loop, sem efeitos por nível). **rec.: sim**: quem escolhe o destaque são o Guia e os Percursos, não o nível.
12. **D12 · Filtro de interesse.** **rec.: esbater o que fica fora** em vez de ×1,3/×0,8 (o tamanho fica para a hierarquia).

---

## 6. Rondas (por esta ordem)
Regras de todas as rondas:
- Cada ronda abre com a folha de opções na tab App, e cada kit novo entra no kit primeiro (regra 8).
- Fecha com prints da **app real**: LivingRoom + Panorama, telemóvel + tablet, 4 looks.
- O Unity tem um dono.

| # | Ronda | Tam. | O quê | Depende |
|---|---|---|---|---|
| 0 | **U-MARK-STUDY** (maquetas, sem Unity) | S | as maquetas M1-M5 abaixo; respostas D1-D12 | — |
| 1 | **U-KIT-WORLD-MARK** | M | **`TsPlaceMark`** (disco, aro, sombra, `TsRingMark`, selo, estados) + **`TsChip` alargado** (variante parede, bolinha, ›, pezinho) + **`TsWorldLine`** + **`WorldMotion`** (porta de movimento para o que não é UI Toolkit, com o Reduce Motion/Calm e o orçamento 1 + 2); tokens; folha de opções «Marca do lugar»; o On tap passa a desenhar a linha com o `TsWorldLine` (W6); o Beacon para `Helpers.Show` (W5) | 0 |
| 2 | **U-MARK-1** · marca do lugar na app | M | opção B: o `PlaceWorldGroup` desenha a marca do kit no documento do mundo; tamanho em pt por nível pela Classes › Marker (`WorldSizeRule.Limit` ligado); toque ≥ 44 pt; efeitos por estado (§2.6) pelo `UiMotion`; o `MarkerView` fica só âncora; sai a `MarkerLeaderLine`; W1-W4 a 0; orçamento medido: 40 marcadores no telemóvel | 1 |
| 3 | **U-MARK-PLACE** · regra de colocação | L (2 fatias) | **3a (M):** `MarkerPlaceRule` pura + testes EditMode; presença por S; ordem com o `PriorityLadder`; nunca esconde + encosto à borda; «+N» + «Lugares aqui»; nomes por posições candidatas. **3b (M):** liga a regra na app; `place.priority` + migração 3 níveis (61 ficheiros) + coluna do Editor; apagar `ClusterGrouping`/`MarkerClusterView`/`MarkerClusterSelectable`/`MarkerOverlapResolver`/`DisplacementTieBreakStrategy`/as galerias do Dev; voltar a apontar os ~46 ficheiros de teste | 2 |
| 4 | **R12 tablet** (20 Jan) | — | afinar os tamanhos, os S de presença, a folga, a profundidade on/off, o custo; Immersal no Panorama | 3 |
| 5 | **U-REGION-1** · regiões em runtime | M | `WorldRegionView` (malha + shader), 4 estilos, camada Superfície, `WorldMotion`, inchar 2 cm, spotlight com uma máscara; realce único para «escolhido» | 1 |
| 6 | **U-MARK-STATES** | S | o que faltar da tabela §2.6 (tempo fantasma/Hollow, filtro esbatido, Dentro esbatido) com prints | 3 |

O estudo grande «animações + Vida da parede + Animate + Compose» (`domains/wall-life/study/`) usa a porta `WorldMotion` e a camada Superfície da ronda 1/5. Não as duplica.

**Maquetas a fazer (ronda 0, `design-study`, 4 looks, telemóvel + tablet, sobre a foto do Panorama):**
- **M1 · Os 3 níveis** (medalhão / chip / ponto) a S = 1, 3 e 8 m, ao lado da dc-12, com a área de toque desenhada.
- **M2 · Parede cheia:** quem se mostra; «+N» na zona e no vizinho; «Lugares aqui»; um escolhido debaixo do painel encostado à borda.
- **M3 · Estados:** repouso, destaque (halo), toque, escolhido, Dentro esbatido, inerte, fantasma do tempo, filtro.
- **M4 · Regiões:** Soft glow, Hairline, Spotlight, Quiet; «escolhido» com região vs com moldura.
- **M5 · Folha de opções** da tab App: tamanho por nível, S de presença, folga, profundidade on/off.
- **M6 · Contas ao vivo** (opcional): a figura `size_models.png` com os valores finais.

---

## 7. Fontes externas
- Apple visionOS HIG, spatial layout (escala dinâmica; escala fixa só para o não interativo; alvos ≥ 60 pt entre centros): developer.apple.com/design/human-interface-guidelines/spatial-layout
- Microsoft Mixed Reality, tipografia e alvos (texto ≥ 0,35-0,4°, confortável 0,6-0,75°; alvos 1-2°): learn.microsoft.com/windows/mixed-reality/design/typography
- Mapbox, colocação de etiquetas (`symbol-sort-key`, colisão = esconder, âncora variável que tenta a anterior primeiro): docs.mapbox.com/help/troubleshooting/optimize-map-label-placement/
- Köppel et al. 2021, LOD e agregação de POIs em AR móvel (3 níveis por ângulo; «super labels» 90 % vs 73 %, 22 s vs 52 s): arxiv.org/abs/2102.07735
- Park et al. 2025, agrupamento de etiquetas em AR (14,0 s vs 16,5 s; ajuda só em grupos do mesmo tipo e próximos): arxiv.org/html/2507.00198v1
- Azuma & Furmanski 2003, gestão de vista em AR (resolver choques em 2D deixa a disposição instável): cs.unc.edu/~azuma/ismar2003.pdf
- Cesium, LOD por erro em pixels: community.cesium.com/t/maximumscreenspaceerror-does-not-work/8662
- WCAG 2.2: 2.5.8 alvo 24 px (AA), 2.5.5 alvo 44 px (AAA); 2.2.2 pausar movimento com mais de 5 s.
