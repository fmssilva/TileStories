# Vida da parede · plano do domínio (v4, 29 Dez: kit de efeitos)

Estado: a casa única do domínio. Começa pelo inventário do que já está DECIDIDO ou CONSTRUÍDO. Os estudos v1 (`study/study.md`, `study/unified_study.md`) e a maqueta M1 (`study/mockups/m1/`) ficam como fonte de maquetas e pesquisa, não como decisão. Página de validação v4 (plano → kit → Editor → Compose → decisões): `walllife_kit/index.html`, a publicar pelo Arquiteto. Código relativo a `TileStories/Assets/Framework/`.

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`. Sem nota = fica como está.

**Limites.** Vida da parede = tudo o que mexe **na parede** (parede inteira, zona, região, lugar) e **num item** da Média (imagem, vídeo, 3D), as simulações (terramoto, a cidade no tempo, o entardecer), o developer a fazê-las e o Compose + partilha do visitante. **Não é deste domínio:** o desenho e os estados da região no que tocam ao lugar (repouso, escolhido, destaque) → **Marcadores** (`markers/_markers.md` §5, D7, U-REGION-1); o ano → **Tempo** (`time/_time.md`); a página do item, a galeria e a página Animate → **Média** (o domínio dá o motor); pousar/ordenar no mundo → **Contentor do mundo**; o Compose como página → **Álbum** (MD-78), com o motor daqui.

## 1. Como funciona: um sistema, alvo × efeito × deixa
- **Efeito = look** (receita): uma das 11 partes de `WallLifeLookRule.Parts` (repaint, flat, hinged, agent, particles, guest, video, flow, layers, sound, glow) + os seus botões + as formas `calm`/`reduced`/`still`. Vive em `wall-life.json › looks`; 17 looks semente em `WallLifeLooks.Seed`. Um look novo nasce só na biblioteca central (MD-328, tu, 12 Dez).
- **Alvo** (onde): o `placement.anchor` de um uso nomeia uma forma `WallShape` do lugar; sem caixa = parede inteira; um item = o `animation.preset` do registo da Média (MD-79, MD-328). A região é uma forma que já existe (`WallShape`), nunca um formato novo.
- **Deixa** (quando): `cue` ∈ found · view · focus · tap · card · step · line · time · button · moment (`EffectKinds.cs:88`) + `when` (a época, pelo Tempo).
- **Uso** = look × alvo × deixa (`EffectUse`), na parede (`wall-life.json › uses`) ou no lugar (`places/<id>.json › on_wall`).
- **Diretor** (feito, corre a cada frame): `EffectDirector` (um por `WallSession`) → `WallLifePlayer` → `WallLifeDirector` (1 showcase, ≤ 3 loops, guarda de 33 ms, pausa com a parede perdida, holofote do lugar contado pelo Guia).
- **Desenhador por parte** (`ILifeTemplate`): **0 implementações** → hoje nada desenha. É o que falta.
- **Superfície:** cada desenhador senta-se no contentor do mundo, nunca por conta própria: repaint/flow/glow na camada **Surface** (degraus `WorldStackRule`: TimeOfDay · Repaint · Patch · FlatAnimation · Highlight), agentes e partículas em **Floating pieces**, peças com dobradiça em **Opaque 3D**. Enquanto a parede anima, o lugar está em `PlaceState.WallAnimating` (Azu escondido; `PlaceGroupRule`).

## 2. Inventário
Marcas: **D** decidido (onde) · **C** construído (ficheiro) · **⚠** conflito · **?** aberto.

### 2.1 Motor, dados, definições
| Peça | Onde | Marca |
|---|---|---|
| Diretor, jogador, regras (gatilhos, holofote, 1 showcase, loops, guarda 33 ms, flashes ≤ 3/s, `life_kinds` × 3 níveis) | `Wall/Runtime/WallLife/EffectDirector.cs`, `WallLifePlayer.cs`; `Wall/Runtime/Rules/WallLife/*`; `Wall/Runtime/Data/EffectPolicy.cs` | C (testes: Director 12, Player 8, LookRule 8, Guard 4, cena 1) |
| `ILifeTemplate` + registo por parte | `EffectDirector.cs:132,143` | C interface, **0 implementações, `Register` sem chamador** |
| `WallLifePlayer.Fire` (deixas step/tap/line/moment) | `WallLifePlayer.cs:98` | C, **sem chamador** |
| `InView`, `CardOpen`, `PlantedFrameMs` | `WallLifePlayer` / `EffectDirector` | C, **nunca postos** (sempre «à vista») |
| Dados: `WallLifeDocument {looks, uses, budget}`, `EffectUse {look, intensity, placement{anchor, box, path, height_cm}, cue, when}`, `PlaceData.on_wall` | `Wall/Runtime/Data/WallLifeDocument.cs`, `PlaceData.cs:102` | C classes; **nenhum `wall-life.json`** nas apps; nenhum `on_wall` preenchido |
| Rascunho LivingRoom: 2 usos + look `map layer`; «The earthquake» = registo `w:` de 40 s com transcrição | MD-633 | D (líder da Média), por fazer |
| Formas: `WallShape {key, type polygon/path/points/point/rect, knots, role, look}`; `ZoneData.shape` | `Wall/Runtime/Data/WallShape.cs:34`, `ZoneData.cs` | C (Panorama tem formas; LivingRoom 0/26 lugares) |
| Papéis de forma: só `window` («Window or door»), lido pelo Entardecer | Lab `world/places.js:80`, `moment-plan.js` | D/C no Lab (`_4.8` l. 106); Unity sem papel |
| Momentos = ordem com nome de usos em segundos (`moments[] {parts:[{use, at_s}]}`) | Lab `world/moment-plan.js` (D11), `_4.5` E2; 6.3 «decided» | D · Unity: `WallMomentDefinition` com Timeline (`_4.11`, `_6.0`) **⚠** pacote não instalado → §7 D5 |
| Remendos do tempo (região pintada numa paragem) | `time.json › patches.world`, `WhatChangedRule` (`TimePatch` PROPOSED); contentor linha 8 | D (Tempo), por desenhar · **⚠** duas casas para «repintar» → resolvido em §4.1 |
| Orçamento: «sem orçamento imposto» (tu, 13 Nov, `_4.1.4`) vs WM-01 editável vs construído (25 pontos no Publish + guarda 33 ms) | `_4.1.4`, `wall-markers.md` WM-01, `EffectBudgetRule`, `WallLifeDocumentRules.cs` | **⚠** → §7 D6 |
| Tipos: K1-K6 (`_4.1.4`) · 7 × 3 níveis (WM-02) · 11 partes (código) · 8 tipos (unified) | — | **⚠** resolvido: **as 11 partes do código** são o vocabulário; WM-02 = `life_kinds` (níveis) |
| Vídeo: 1 descodificador (`_4.1.4`) vs galeria «até 3 à vista» | — | resolvido: **1 vídeo de vida na parede**; a galeria é da Média |
| Pacotes: Timeline, Splines, VFX Graph, 2D Animation, PSD Importer, ProBuilder **não instalados**; há URP + Shader Graph 17.3, ParticleSystem, VideoPlayer. Android só OpenGL ES 3; URP-Performant sem HDR | `Packages/manifest.json`, `ProjectSettings.asset`, `Settings/URP-Performant.asset` | C (factos) |
| Definição `wall.life` (on por omissão) | `Wall/Runtime/WallData/WallRegistrations.cs:21,29` | D/C declarada, **sem leitor** |
| `motion.reduce` = phone · Full · Calm · Reduced; loop não pedido = parado em Calm | `Services/Runtime/Settings/ServicesSettings.cs`, `MotionRule.cs`; `_settings.md` F12 (22 Dez) | D · C (chega ao diretor como `frame.Motion`) |
| Noite: «pintura de noite + janelas acesas, nunca escurecer a câmara»; Entardecer «nunca mais escuro» (call 171 c) | `_4.8` #8 l. 60, l. 1142-1147; R6 §2.9 | D · **⚠** v1/M1 escurecem a parede (LUT) → §7 D2 |

### 2.2 Item, Animate, parede a tocar (Média)
| Peça | Onde | Marca |
|---|---|---|
| Animate no item: não abre página, toca no sítio, rola a «Watch it come alive · N» | MD-139/153; `AnimationViewRule`, `AnimationOverlay`, `MediaItemPage` | D · C (layout); **sem pintor** (`AnimationOverlay.Painter` nunca preenchido, G-D6): a imagem fica parada |
| Botões Animate e Compose do item | `MediaItemPage.cs:549`, `CommonSlotsRule.cs:41` | C desenhados, **sem ação** |
| Página Animate (galeria, segmentado Wall · Pictures · 3D, «Over the wall») | MD-255/263/265; `_media.md:700` «só depois dos blocos A-C» | D · regras C (`AnimateGroupRule`, `AnimateSetSource`, `OverTheWallRule`, só testes); **`AnimatePage` não existe** |
| Bloco Animate do cartão | MD-358; Editor: «Not shown: comes with the Animate page» | D · C linhas, não desenhado |
| Parede a tocar (md-29): comandos na cabeça da doca, frase acesa, pílula da hora | MD-267; G-D5; M1-4 (pílula = `TsChip`) | D · nada construído |
| Cor da família Animate = tijolo | MD-632 | D · **⚠ defeito**: magenta em `ThemeTableImport.cs:127-130` |
| Simulações 3D = sobreposição na página do 3D | MD-49 | D |
| Onde se pede o wow: Card › Animate › Wall → ▶ → doca (md-14 → md-29) | MD-255/267 (11 Dez) | D · `_4.11:571` («só no menu ✦») é mais antigo e sai |

### 2.3 Compose e partilha (Álbum)
| Peça | Onde | Marca |
|---|---|---|
| Compose é do Álbum; Share na 1.9.2; nunca um item da barra; último nível | MD-78, MD-105/114/161 | D |
| Compose em todos os itens (menos 360); nas animações só nos comandos de uma aberta | MD-254, MD-263 | D |
| «Coming soon» (`TsEmptyState`) até depois do contentor v2 e dos testes | MD-489; `_world-container.md:261`; BOARD «só depois domínios novos» | D |
| Postal (moldura de azulejo, Azu, crédito, autocolantes em Fun), selfie com Azu, cartão da visita, postal como história (autocolantes, palavras, pincel), clip de 10 s, desafio do mês | `_4.12` §Álbum («decididos, §8.13, 226(3)», 30 Nov); 1.9.2 (ex-1.3) linhas «decided» | D · Lab C (`screen/capture*.js`, `postcard-story.js`, `clip.js`) · Unity nada |
| Postal = fotograma da **câmara RA** | Lab `capture.js` | D (Lab) · **⚠** v1 F5: crianças → foto da parede → §7 D3 |
| Peças no Compose: `group.Lay(item, PlacingAids.Compose())`, Stay + `Handle` todo; desfazer só aqui | `_world-container.md:341,473`; `_app-tab.md:114`; `SnapAidRule.cs:40` | D · C só a ajuda (testes) |
| Partilha Android | `Plugins/Android/SessionShare.java` + `SessionFileProvider` | C, usada só pela exportação do estudo (`ISessionExport.cs:35`) |
| Instagram Stories precisa de Facebook App ID (só em configuração) | pesquisa v1 | facto |

### 2.4 Guia IA, Histórias, Jogos
| Peça | Onde | Marca |
|---|---|---|
| Endereços filhos `w:paco/anim/fire`, `w:wall/quake`: o Guia «mostra, anima e pousa com o mesmo verbo» | MD-188/189 (tu, 11 Dez) | D |
| Ação única do agente = `show {target, says}`; `list_targets` | DC-211/213 | D · `show` de um endereço de animação = tocar (MD-189) |
| Passo do tour: `on_wall`, `on_wall_at` (start/end/word), `on_wall_word`, `on_wall_time` | `Guide/Runtime/.../GuideScript.cs:88-95` | C dados, **sem leitor** (só `on_wall_time`, `TourPlanRule.cs:91`) |
| Holofote: o Guia conta um lugar → `EffectDirector.Told` | `GuideTourHost.cs:240` | C |
| Animate e loops mudos nunca contam como «a tocar» para a voz | MD-506/527 | D |
| Histórias: batidas disparam usos numa palavra (`onWallWord`) | `_4.9:308` | D (Lab); `Stories/` sem código |
| Jogos, SharedPlay | — | sem código |

### 2.5 Editor
Construído: **5.1 › Animation** (Effect preset, «New look…» escreve `life.looks`), **1.2.9 Media kit › Animate** (4 linhas) e **3.1.8** (a parede herda/muda), **1.2.7 Effects and motion** (papéis de UI), 3.2 Zona (1 de 3), verificação de publicação 9.2 «Looks by kind» (`WallLifeDocumentRules.cs`). **Decidido no índice, a cinza «planned» no Unity:** 3.1.5 On the wall (parede: usos, cena, atos, usos do mapa, orçamento), 3.3.5 On the wall (lugar: cada uso, deixa hora/data, aponta ao conteúdo), 3.3.2 › Region shapes and knots, **5.2 Media looks** (looks by kind, time-of-day looks, map layer looks, wall life parts), **6.3 Moments** (a show, a journey, the morning of 1 November), **1.9.2 Capture and share**. Números do JSON depois da AT-270 (1.2.11→1.2.8, 1.2.12→1.2.9, 1.3→1.9.2); `MediaKitRows.cs:21` ainda diz «1.2.12».

### 2.6 Lab
`world/wall-life.js` (usos + 6 desenhos), `wall-hosts.js` (video/flow/layers/sound), `wall-scene.js` (moldura de cena, «Show me / Just tell me», Reconstruction), `wall-acts.js` (4 atos do terramoto), `wall-show.js` (E2 «A parede ganha vida», E4b Entardecer), `moment-plan.js` (momentos, Entardecer por papel `window`), `core/effects.js` (looks, deixas, formas, custos PROPOSED), `screen/capture*.js`, `postcard-story.js`, `clip.js`, `album.js`, `editor/world-rows.js` (papel da forma, l. 218). Função, nunca aspeto (regra 7).

### 2.7 O que os v1 ignoraram (já decidido ou construído)
1. **A noite já estava decidida** (`_4.8` #8, call 171 c): pintura de noite + janelas, nunca escurecer. M1 e U6 escurecem a parede.
2. **O Compose já tinha conteúdo decidido** (`_4.12` §Álbum, 30 Nov: postal, selfie, cartão da visita, postal como história, clip, desafio; linhas 1.9.2). O v1 redesenhou-o (U8) sem os citar.
3. **O Guia já pode animar** (MD-189 + DC-213: `show` de `w:<lugar>/anim/<id>`), e os passos do tour já têm `on_wall*` (`GuideScript.cs:88`). O v1 dizia «dono a decidir».
4. **Momentos já decididos** no Lab e no índice 6.3; o v1 inventou `sequences[]` com outro nome. Fica o nome **moments** (§7 D5 decide só o motor Unity).
5. **Papel de forma já existe** (`window`, Entardecer construído no Lab); o v1 apresentou os papéis como novos.
6. **«Sem orçamento imposto»** (tu, 13 Nov) contra os 25 pontos do Publish: o v1 não viu.
7. **Remendos do tempo** (`time.json › patches.world`, linha 8 do contentor): o v1 não os viu; são repaint na mesma camada.
8. **O estado `WallAnimating`** do grupo do lugar e os degraus reservados no `WorldStackRule` já existem; o v1 só viu os degraus.
9. **Decidido pelo tempo** e não re-perguntado aqui: um motor para tudo (MD-328), vida ambiente ligada (`wall.life` on), Calm/Reduzido parados (`MotionRule`), onde se pede o wow (MD-255/267), 3D = clips próprios (MD-49). Saem das decisões.

## 3. O kit de efeitos (v4, 29 Dez: o pedido «wow» dele)
Fasquia dele: cinema e jogos de topo, nunca «regiões transparentes e linhas». O que isso exige, pela pesquisa (`research/*.md`): **luz** (orlas douradas, halos, poças de luz, luz de contorno), **profundidade** (a peça sai da parede com sombra de contacto, `research/murals_playful.md` §4), **matéria** (o vidrado e as juntas ficam: nada se pinta por cima das juntas), **ritmo** (entra, respira, assenta; nunca liga/desliga) e **arte a sério** feita fora (camadas, máscaras, fotos, pinturas) que o telemóvel só toca. Um tingido plano por cima de uma região é o anti-padrão.

**Factos que mandam no «como»** (ficheiros do projeto): Android só **OpenGL ES 3** (`ProjectSettings.asset` `m_APIs: 0b000000`) → **VFX Graph e Gaussian splats fora** (precisam de compute/Vulkan); URP 17.3 + Shader Graph + ParticleSystem + VideoPlayer chegam; `URP-Performant.asset` tem **HDR desligado** → nada de Bloom de ecrã: o brilho são halos aditivos desenhados (mais barato e não queima a câmara). Nenhum `WallFx*` existe ainda.

### 3.1 Os 5 níveis (o mesmo desenho do kit da tab App)
| Nível | O que é | Onde vive |
|---|---|---|
| **L1 Tokens** `--ts-life-*` | orla (`life-edge`), luz de candeeiro (`life-light`), relevo (`life-lift`: cm + sombra), ritmo (`life-ease`, `life-breath`, `life-gust`), partícula (`life-particles`), força (calm · normal · forte). Premium e Playful = **valores por estilo** destes tokens (célula de design), nunca receitas diferentes | tema / tabela de tokens, como os da UI |
| **L2 Materiais** (5 Shader Graphs, URP unlit, GLES3) | **Superfície** (modos revelar · tingir · fluir · brilhar; as juntas re-assentes), **Balanço** (vértice: árvores, velas, bandeiras, cortinas), **Relevo** (camada recortada que sobe: escala, sombra de contacto, luz de contorno; a placa por baixo pintada fora), **Luz** (quads aditivos: halo, raio, varrimento, poça), **Fissura** (máscara de fendas que cresce + abanão da cópia da parede) | `Wall/Runtime/WallLife/Shaders/` ao lado dos do kit |
| **L3 Superfícies** (onde se senta) | parede inteira · zona/região (`WallShape` → `RegionMaskRule`) · lugar (a forma do lugar) · item (RenderTexture do item aberto) · Compose (a foto do postal) | contentor do mundo (`WorldLayers.Seat`, degraus do `WorldStackRule`) |
| **L4 Componentes** = as **11 partes** do código (vocabulário único) | repaint→Superfície.revelar · flow→Superfície.fluir · glow→Luz · flat→Balanço · layers/hinged→Relevo · particles · agent · video · sound · guest | `ILifeTemplate` por parte |
| **L5 Receitas** (looks) | as receitas abaixo; um look novo nasce de uma receita, na biblioteca central (MD-328) | `wall-life.json › looks`, 5.2 |

### 3.2 As receitas (catálogo; prints na página `walllife_kit/`)
Custo: **B** barato (1 material, área pequena) · **M** médio (camadas + partículas) · **A** alto (arte grande ou vídeo). Arte: N nossa (shader + máscara), F feita fora (Photoshop/Blender), IA rascunho de IA revisto (D7), P pacote.
| # | Receita | O que se vê (Premium · Playful) | Como (material + parte) | Arte | Custo | Onde |
|---|---|---|---|---|---|---|
| R1 | **A cor volta** | a cor espalha-se a partir do lugar, primeiro pelas linhas do pintor, orla de luz dourada + poeira · tinta com salpicos e estrelas | Superfície.revelar (máscara de ruído a partir de um ponto) · repaint | placa de cor F/IA (aguarela de gravura colorida) | M | parede, zona, lugar, Compose |
| R2 | **Pintar o edifício** · cor viva · imagem real · estilo artístico | a região vira cor, a foto de hoje ou uma pintura (óleo / BD), com varrimento de luz · igual, orla de tinta | Superfície.revelar com 3 fontes; mesma forma | placa F/IA; foto licenciada (crédito, 5.6); estilo IA | M | lugar, item, Compose |
| R3 | **Vento** | árvores e velas a balançar a partir do pé, folhas com rasto, juntas paradas · caracóis de vento desenhados | Balanço (máscara de árvores, rajada) + Partículas | recortes F | B | zona (papel `tree`/`sail`), parede |
| R4 | **Luzes acendem** (janelas, candeeiros) | janelas uma a uma, halo + poça de luz no chão, ao entardecer · sóis com raios | Luz (pontos por papel `window`/`lamp`) + Superfície.tingir | pontos marcados (N) | B | lugar, zona, parede |
| R5 | **Rio e céu** | água a correr com brilhos de sol, nuvens a deslizar · ondinhas desenhadas | Superfície.fluir (mapa de fluxo) + Luz (brilhos) | mapa de fluxo F | B | parede (papéis `river`/`sky`) |
| R6 | **Destaque** | o lugar sobe 0,6 cm com sombra, luz quente só nele, contorno de luz, poeira dourada · autocolante com orla branca e estrelas | Relevo + Luz | recorte do lugar F | B | lugar (o «em destaque» dos Marcadores e do Guia **chama esta receita**) |
| R7 | **Sai da parede** | uma figura/barco descola em 2,5D, sombra, salpicos · autocolante com traços de movimento | Relevo (+ Balanço) + Partículas | recorte + placa por baixo F | M | lugar, item, peça do Compose |
| R8 | **Construção** | o edifício sobe por fiadas: pedra pronta em baixo, fantasma do desenho em cima, andaimes, linha de obra dourada, pó · tijolos a saltar | Superfície.revelar (máscara de ordem) + camada de andaime + Partículas | máscara de ordem + andaime F | M | lugar, item |
| R9 | **Sismo 1755** (simulação) | nível 1: abanão da cópia, fendas a crescer nas juntas, pó com contraluz, cacos a cair, som grave + vibração; Calm = 3 fotogramas parados · nuvens e marcas de tremor (sem onomatopeias: é uma tragédia) | Fissura + Relevo (cacos) + Partículas + som/háptico; nível 2 (azulejos a cair em 3D) = VAT de Blender, depois de um teste no tablet | máscara de fendas F; VAT F (depois) | A | zona/parede, como **momento** (6.3) |
| R10 | **Entardecer** | tom quente, céu rosado, janelas e candeeiros acesos (D2 decide a profundidade) | Superfície.tingir + R4 | — | B | parede |
| R11 | **Celebrar** (Compose) | rebentamento de azulejos-confetes, poeira dourada, som + vibração · confetes coloridos e estrelas | Partículas (2-3 profundidades) | sprites de azulejo F | B | Compose |
Os 17 looks semente (`WallLifeLooks.Seed`) ficam e encaixam: `wl_colour`→R1, `wl_flow_*`→R5, `wl_lanterns`→R4, `wl_curtain`→R3, `wl_window`→R6/R7, `wl_golden`→R10. **Fora:** VFX Graph, Gaussian splats, Alembic, Bloom de ecrã, LUT da câmara inteira (escurece a câmara), filtros de rosto (câmara frontal: outro modo, depois). **Pacotes:** nada a comprar agora; OpenVAT (GPL na ferramenta, MIT no motor) só para o nível 2 do sismo, depois de um teste.

## 4. As 6 dimensões
| Dimensão | O que a Vida da parede tem |
|---|---|
| **Design / kit** | Os 5 níveis de §3.1. **Página demo «Wall life kit» na tab App (1.2.7 › nova)**: cada receita na parede de teste e no item Torre, Premium/Playful × claro/escuro, **sem argumentos**; os valores escolhem-se lá em folhas de opções (regra 8, THE look rule). Clientes (Média, Guia, Marcadores, Histórias, Tempo, Álbum) **nunca desenham um efeito**: pedem uma receita por id ou um endereço. Doca a tocar = cabeça do `TsSheet` + `TsReadAlong` + `TsChip`. Compose = esqueleto L5 do kit (com o Álbum). |
| **Código** | `Wall/Runtime/WallLife/Templates/`: **`SurfaceTemplate`** (repaint/flow/glow-tint + remendos do Tempo), **`LightTemplate`**, **`LiftTemplate`** (layers/hinged), **`SwayTemplate`** (flat), `ParticlesTemplate`, depois `AgentTemplate`, `ClipTemplate`; registados no `EffectDirector` (hoje `Register` sem chamador). Máscara: **uma** `RegionMaskRule` (pura) com a U-REGION-1 dos Marcadores. Item: o mesmo desenhador numa RT, o `Painter` pela AppShell; miniaturas = `still`. Momentos: regra pura `{use, at_s, for_s}` → diretor (D5). Sismo: `QuakeRule` pura (abanão, fendas por segundo, Calm = fotogramas). Nada por frame fora do diretor. |
| **Editor** | §4.2. Linhas já decididas (3.1.5, 3.3.5, 5.2, 6.3, 3.3.2 › Role) + 1 nó novo no kit: **1.2.7 › Wall life kit**. Nada de keyframes nem curvas. |
| **Dados** | Framework: receitas semente (código) + tokens `life-*` (tema). App: `Apps/<App>/Data/wall-life.json {looks, uses, moments, budget}`. Parede: `places/<id>.json › regions[] (role)`, `› on_wall[]`; `w:` do terramoto com transcrição (MD-633). Arte de cada uso = registos de média (`Data/media/*.json` + `Content/Media/`): placa de cor, foto (com crédito), recorte + placa por baixo, mapa de fluxo, máscara de ordem/fendas, pontos de janela. Média: `animation.preset` = id de receita. Visitante: `album.compositions[]` (Álbum). |
| **Definições** | Nenhuma chave nova. `wall.life` passa a ser lida. `motion.reduce`: Full tudo; Calm = loops parados, o pedido toca; Reduced = só `still`, sem abanão, sem partículas, sismo em fotogramas. Flashes ≤ 3/s. Depois: `share.instagram_app_id` só em configuração. |
| **Navegação** | Vida ambiente sem página. Item › Animate = estado da página. Cartão › Animate › Wall → ▶ → doca (md-29); ■/Back devolvem «como a deixaste» (`PathPage`). Compose = último nível `compose/<base>`. Guia: `show w:…/anim/<id>` = o mesmo caminho do ▶. |

### 4.1 No contentor do mundo
- Cada desenhador senta-se por `WorldLayers.Seat` no seu degrau (`WorldStackRule`: TimeOfDay · Repaint · Patch · FlatAnimation · Highlight); Relevo e cacos em **Floating pieces**; nunca uma ordem própria (kit_lint §14).
- Parede inteira a tocar → cada lugar em `Enter(WallAnimating)` (`PlaceGroupRule`); ■ devolve. Parede perdida → o diretor pausa, o desenho esvai-se com o resto.
- Remendo do Tempo e R2 = o mesmo degrau Repaint e o mesmo desenhador; os dados ficam em cada dono.
- **Marcadores:** o estado do lugar é deles (repouso, escolhido, em destaque); o **aspeto** de «em destaque» é a receita R6 daqui (um dono do desenho; `_markers.md` D7 «Spotlight» passa a ser R6).

### 4.2 Como o developer aplica (Editor)
1. **Uma vez por parede:** marca o papel das formas (3.3.2 › Role, desenhador de formas da U-REGION-1): céu, rio, árvore, janela, candeeiro, edifício, caminho, figura (D4).
2. **Num lugar:** 3.3.5 On the wall › **+ Add life** → grelha das receitas (de 5.2) → o alvo já é a forma do lugar, a deixa por omissão é Focus → ▶ toca na parede plana do Play. **3 cliques.** A arte que a receita pede aparece como linha «Art» com «Make media for this use» (linha já decidida).
3. **Numa zona ou na parede:** 3.1.5 On the wall (alvo = a zona ou nada); «Apply to every place with role…» enche a parede (todas as janelas acendem).
4. **Num item:** 1.2.9 Media kit › Animate / o registo do item (`animation.preset` = receita).
5. **Uma simulação:** 6.3 Moments ordena usos em segundos (o sismo = momento + frases `line`).
6. **O aspeto nunca se escolhe aqui:** orla, luz, ritmo e relevo são tokens; mudam-se em **1.2.7 › Wall life kit** e mudam a demo e todas as paredes juntas.

### 4.3 O visitante: Compose e partilha
- Conteúdo já decidido (`_4.12` §Álbum): postal, selfie com Azu, cartão da visita, postal como história, clip 10 s.
- Daqui: **Looks** = R1/R2/R10 marcados `visitor` (Original · Cor viva · Entardecer · Pintura · BD); **Vida** = R3/R4/R5 por papel (rio, céu, lanternas, vento: liga/desliga; dá vida ao clip); **Peças** = recortes da parede com R7 (sombra de contacto) + Azu; **Celebrar** = R11 com som e vibração.
- Partilha v0: PNG 1080 × 1920 pela folha do Android (`SessionShare`); clip + Instagram Stories na v1. Gestos de mão (MediaPipe) só depois, câmara frontal, com teste.
- **Muda:** MD-489 («Coming soon» até depois dos testes) cede ao pedido dele de 29 Dez (Compose no pacote wow); o v0 entra antes de 20 Jan se couber (§5).

### 4.4 O que o Guia IA dispara (uma porta)
- `show w:<lugar>/anim/<id>` ou `w:wall/<id>` (MD-189) → `WallLifePlayer.Fire` (deixa `step`), a mesma porta do ▶. No tour: o passo lê `on_wall*` → `Fire`. Holofote: `Told` (feito) → R6 pelo estado «em destaque» dos Marcadores. Ler: o contexto do Ask leva os nomes das receitas que tocam no lugar à vista. A voz ganha sempre (MD-506/527).

## 5. Plano de ação (rondas por ordem)
Ordem do BOARD (tu, 29 Dez): marcadores + regiões → **vida da parede + Animate + Compose** → Guia IA → percursos + jogos. Parede plana da LivingRoom até 20 Jan; tablet + Immersal depois.

| # | Ronda | Tam. | Faz | Depende |
|---|---|---|---|---|
| 1 | **U-WL-DOCS** | S | linhas WL (receitas R1-R11, níveis, D1-D8) no ficheiro de decisões; índice certo (`MediaKitRows.cs:21`, «Timeline» de `WallLifeDocument.cs:10`, «PROPOSED» de `EffectKinds.cs:46`); 1.2.7 › Wall life kit no `EditorIndex.json`; v1 «substituído» | respostas |
| 2 | **U-MD-ANIMATE-COLOR** | S | família Animate tijolo (MD-632) | — |
| 3 | **U-WL-ART** | S | arte do pacote (sem Unity): papéis em 6 lugares, placa de cor, recortes Torre + barco + placas por baixo, mapa de fluxo, pontos de janela, foto da Torre com crédito, máscara de fendas; registos de média | D1, D4 |
| 4 | **U-WL-KIT-1** | **L** | tokens `life-*`, os 5 materiais, página demo 1.2.7 › Wall life kit (R1, R4, R5, R6, R7 na parede de teste e no item) com folhas de opções; ms medidos | 3; U-KIT-ONE-LOOK |
| 5 | **U-WL-STAGE** | M | `SurfaceTemplate`, `LightTemplate`, `LiftTemplate`, `SwayTemplate`, `ParticlesTemplate` registados; `RegionMaskRule` com os Marcadores; `wall.life` lida; `InView`; dados LivingRoom (`wall-life.json`) | 4; U-REGION-1 |
| 6 | **U-WL-PLAY** | M | ▶ do bloco Animate → `Fire` → doca md-29; `WallAnimating`; ■/Back | 5; Contentor |
| 7 | **U-WL-ITEM** | M | pintor do item (G-D6): R2 imagem real + R7 no item Torre | 5 |
| 8 | **U-WL-QUAKE-1** | M | a simulação do pacote (D1): R9 nível 1 como momento `{use, at_s}` (D5) + `line`; Calm/Reduced | 5; D5 |
| 9 | **U-WL-GUIDE** | S | `on_wall*` → `Fire`; `show` de animação; contexto do Ask | 6; rondas do Guia |
| 10 | **U-AL-COMPOSE-0** | M | Compose v0 (esqueleto L5 com o Álbum): Looks, Vida, Peças, Celebrar → PNG | 4, 5; D3 |
| — | **20 Jan:** tablet, Immersal, ms reais | | | |
| 11 | U-WL-EDITOR | M | 3.1.5, 3.3.5 (+ Add life, Apply by role), 5.2, Role da 3.3.2 | 5; U-REGION-1 |
| 12 | U-WL-MORE | M | R3 vento, R8 construção, R10 entardecer completo, agentes, clip (1 vídeo) | 5 |
| 13 | U-WL-MOMENTS | M | 6.3 completo | 8 |
| 14 | U-MD9b p2 (Média) | M | `AnimatePage` + Over the wall | 6 |
| 15 | U-AL-COMPOSE-1 | L | clip 10 s + Instagram Stories | 10 |
| 16 | U-WL-QUAKE-2 | M | azulejos a cair (VAT de Blender), depois de um teste no tablet | 8 |
| 17 | U-WL-CLOSE | S | `domain-review` | todas |

**Pacote wow até 20 Jan = 1-10.** É muito com os Marcadores ao mesmo tempo: o núcleo é 3-7 (destaques, cor, luzes, rio, item Torre); 8 e 10 são os primeiros a sair se o tempo apertar (D1). Até lá os usos escrevem-se à mão no JSON (o Editor vem na 11).

## 6. Conflitos resolvidos pela regra «a mais nova vale»
- **Onde se pede o wow:** MD-255/267 substitui `_4.11:571`. **Formato:** MD-328 substitui `animate[]` e o tipo «Effect». **Compose no topo / separador Animate:** saem por MD-255/256/263/267. **Looks por parede** (MD-362) cede a MD-328. **Ordem Guia vs Vida:** BOARD (29 Dez). **Plano Unity de datas** (`_6.0:285`) substituído pelo BOARD.
- **Compose «Coming soon» até depois dos testes** (MD-489) cede ao pedido dele de 29 Dez 15:10 (Compose no pacote).
- **«Spotlight» da região** (`_markers.md` D7) = a receita R6 (o estado continua dos Marcadores).
- **v3 §3 Código «um Shader Graph com 4 modos»** cresce para 5 materiais: a profundidade (Relevo), a luz (Luz), o balanço e as fendas não cabem num só shader de superfície.

## 7. Decisões abertas (rec. tomada até responderes)
- **D1 · O pacote wow antes de 20 Jan.** Rec.: **destaque R6 na Torre + 2 lugares, A cor volta R1, Rio e céu R5, Luzes R4 no Paço, Sai da parede R7 (barco), item Torre com Imagem real R2, a simulação = Sismo nível 1 R9 (o tema da parede), Compose v0.** Alternativa: Construção R8 da Torre em vez do sismo (mais leve, positiva).
- **D2 · Profundidade do entardecer** (substitui o D2 v3). `_4.8` (call 171 c): «nunca mais escuro»; mas as luzes só se veem com contraste (print `d2_regra` vs `e4_luzes`). Rec.: **Entardecer profundo só na cópia da parede (até −45 %, mais azul nas sombras), a câmara e a UI intactas; a noite completa continua a ser uma pintura de noite (média).**
- **D3 · A base do postal.** Rec. (v3): foto da parede + peças do visitante; selfie com Azu opcional; sem partilha na build do estudo.
- **D4 · Papéis das formas.** Rec.: **céu, rio, árvore, janela, candeeiro, edifício, caminho, figura**; uma receita por papel enche a parede; o visitante liga/desliga por papel no Compose.
- **D5 · Motor dos momentos.** Rec. (v3, confirmada pela pesquisa): `{use, at_s, for_s}` como dado numa regra pura; Timeline nunca.
- **D6 · Limite.** Rec. (v3): fica a guarda (33 ms, 1 showcase, ≤ 3 loops); os 25 pontos passam a aviso. Alvo a medir no tablet: vida da parede ≤ 6 ms GPU.
- **D7 · Arte de IA e fotos.** Rec.: **permitidas como média offline (placas de cor, estilos, clips pequenos mascarados), rótulo «Reconstrução · IA», revisão histórica item a item, plano pago (licença comercial); fotos de terceiros só com licença e crédito (5.6).** Os direitos do painel para derivados de IA: perguntar ao dono.
- **D8 · Premium vs Playful.** Rec.: **a mesma receita; o estilo muda só tokens** (orla de luz vs tinta e estrelas, sombra suave vs orla branca, ease vs mola); nunca receitas diferentes por estilo.

### Notas

## Pedido dele, 29 Dez 15:10 (comentários na página v3) · respondido em v4
- Pacote «wow» antes de 20 Jan, fasquia cinema/jogos de topo, kit de efeitos com maquetas, onde vive no Editor e como se aplica → §3, §4.2, §5, D1. Referências: `references/`; pesquisa: `research/heritage_realestate.md`, `research/murals_playful.md`, `research/reactions_unity_build.md`.

### 29 Dez — decisões dele (comentários na página v4)
- **Próximo passo:** um «kit de animações» na tab App (página demo), elemento a elemento em Unity, para confirmar o acabamento real de cada efeito antes dos clientes; depois agentes em paralelo aplicam-no na parede final na última semana.
- **Entardecer:** pode ficar mais escuro.
- **Estilos:** os tokens são iguais em Premium e Playful por omissão; só há dois estilos onde fizer mesmo sentido.
- **Pacote wow:** realce de alguns lugares e itens, um Compose fixe e simulações sobre lugar, zona ou parede; nada de linhas e regiões transparentes tipo «paint».
- **Simulação de um dia** (vinda do Tempo, D4): é daqui.
- Ronda seguinte: U-LIFE-KIT-1 (plano agora, construção depois da U-KIT-LAYERS).
- **Ronda escrita:** `proj_guides/rounds/U-LIFE-KIT-1.md` (= a U-WL-KIT-1 da §5, linha 4; L, `Stage: plan`): página demo «Wall life kit» na 1.2.7, 8 fatias material a material (Luz → Relevo → Superfície → Partículas → Fissura → Balanço), um só estilo, custos no Editor, ms do tablet na sessão de 20 Jan.
