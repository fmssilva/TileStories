# Vida da parede · plano do domínio (v3, 29 Dez)

Estado: a casa única do domínio. Começa pelo inventário do que já está DECIDIDO ou CONSTRUÍDO. Os estudos v1 (`study/study.md`, `study/unified_study.md`) e a maqueta M1 (`study/mockups/m1/`) ficam como fonte de maquetas e pesquisa, não como decisão. Página de validação (plano → prints → decisões abertas): `walllife_v3/index.html`, a publicar pelo Arquiteto. Código relativo a `TileStories/Assets/Framework/`.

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
| Momentos = ordem com nome de usos em segundos (`moments[] {parts:[{use, at_s}]}`) | Lab `world/moment-plan.js` (D11), `_4.5` E2; 6.3 «decided» | D · Unity: `WallMomentDefinition` com Timeline (`_4.11`, `_6.0`) **⚠** pacote não instalado → §6 D5 |
| Remendos do tempo (região pintada numa paragem) | `time.json › patches.world`, `WhatChangedRule` (`TimePatch` PROPOSED); contentor linha 8 | D (Tempo), por desenhar · **⚠** duas casas para «repintar» → resolvido em §3 |
| Orçamento: «sem orçamento imposto» (tu, 13 Nov, `_4.1.4`) vs WM-01 editável vs construído (25 pontos no Publish + guarda 33 ms) | `_4.1.4`, `wall-markers.md` WM-01, `EffectBudgetRule`, `WallLifeDocumentRules.cs` | **⚠** → §6 D6 |
| Tipos: K1-K6 (`_4.1.4`) · 7 × 3 níveis (WM-02) · 11 partes (código) · 8 tipos (unified) | — | **⚠** resolvido: **as 11 partes do código** são o vocabulário; WM-02 = `life_kinds` (níveis) |
| Vídeo: 1 descodificador (`_4.1.4`) vs galeria «até 3 à vista» | — | resolvido: **1 vídeo de vida na parede**; a galeria é da Média |
| Pacotes: Timeline, Splines, VFX Graph, 2D Animation, PSD Importer, ProBuilder **não instalados**; há URP + Shader Graph 17.3, ParticleSystem, VideoPlayer | `Packages/manifest.json` | C (factos) |
| Definição `wall.life` (on por omissão) | `Wall/Runtime/WallData/WallRegistrations.cs:21,29` | D/C declarada, **sem leitor** |
| `motion.reduce` = phone · Full · Calm · Reduced; loop não pedido = parado em Calm | `Services/Runtime/Settings/ServicesSettings.cs`, `MotionRule.cs`; `_settings.md` F12 (22 Dez) | D · C (chega ao diretor como `frame.Motion`) |
| Noite: «pintura de noite + janelas acesas, nunca escurecer a câmara»; Entardecer «nunca mais escuro» (call 171 c) | `_4.8` #8 l. 60, l. 1142-1147; R6 §2.9 | D · **⚠** v1/M1 escurecem a parede (LUT) → §6 D2 |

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
| Postal = fotograma da **câmara RA** | Lab `capture.js` | D (Lab) · **⚠** v1 F5: crianças → foto da parede → §6 D3 |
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
4. **Momentos já decididos** no Lab e no índice 6.3; o v1 inventou `sequences[]` com outro nome. Fica o nome **moments** (§6 D5 decide só o motor Unity).
5. **Papel de forma já existe** (`window`, Entardecer construído no Lab); o v1 apresentou os papéis como novos.
6. **«Sem orçamento imposto»** (tu, 13 Nov) contra os 25 pontos do Publish: o v1 não viu.
7. **Remendos do tempo** (`time.json › patches.world`, linha 8 do contentor): o v1 não os viu; são repaint na mesma camada.
8. **O estado `WallAnimating`** do grupo do lugar e os degraus reservados no `WorldStackRule` já existem; o v1 só viu os degraus.
9. **Decidido pelo tempo** e não re-perguntado aqui: um motor para tudo (MD-328), vida ambiente ligada (`wall.life` on), Calm/Reduzido parados (`MotionRule`), onde se pede o wow (MD-255/267), 3D = clips próprios (MD-49). Saem das decisões.

## 3. As 6 dimensões
| Dimensão | O que a Vida da parede tem |
|---|---|
| **Design / kit** | O aspeto dos efeitos vive no kit: presets na biblioteca de efeitos (PR-30), tokens `--ts-motion-life-*` (ritmo, força) e a tinta da parede (#E3BD72 / #F2CA71) nas orlas e luzes. **Página demo nova na tab App «Vida da parede»**: cada look numa parede e foto de teste, nos 4 looks, sem argumentos; é aí que se escolhem os valores (regra 8). Clientes (Média, Guia, Histórias, Tempo, Álbum) **nunca desenham um efeito**: pedem um look por id ou um endereço. Doca a tocar = cabeça do `TsSheet` (`ControlRow`, `Progress`) + `TsReadAlong` + pílula = `TsChip`. Compose = esqueleto L5 do kit (a fazer com o Álbum). |
| **Código** | Um desenhador por parte, todos em `Wall/Runtime/WallLife/Templates/`: **`SurfaceTemplate`** (um Shader Graph `WallFxSurface` com modos grade · reveal · flow · glow; repaint/flow/glow e os remendos do Tempo registam-se nele; 1 desenho por região), depois `ParticlesTemplate`, `AgentTemplate`, `ClipTemplate`. Máscara: **uma** `RegionMaskRule` (pura, `WallShape` → máscara suave) partilhada com a U-REGION-1 dos Marcadores (o mesmo dono, a mesma camada Surface). Item: o mesmo desenhador numa RenderTexture só para o item aberto; a AppShell compõe o `Painter`; miniaturas = `still`. Momentos: regra pura que dá passos `{use, at_s}` ao diretor (§6 D5). Shaders ao lado dos do kit. Nada por frame fora do diretor. |
| **Editor** | Desenhar as linhas **já decididas** (skill `editor-rows`): 3.1.5, 3.3.5, 5.2 (Looks by kind, Time-of-day looks, Wall life parts), 6.3, 3.3.2 › formas (o desenhador de formas é o da U-REGION-1; a Vida da parede junta só a célula **Role**). ▶ em cada linha toca na parede plana do Play. Depois dos testes: 1.9.2 com o Álbum. Nada de keyframes nem curvas. |
| **Dados** | Framework: looks semente (código). App: `Apps/<App>/Data/wall-life.json {looks, uses, moments, budget}`. Parede: `places/<id>.json › regions[] (role)`, `› on_wall[]`; registos `w:` com transcrição (terramoto). Tempo: `time.json › patches.world` (casa do Tempo; desenha o `SurfaceTemplate`). Média: `animation.preset` = id de look. Visitante: `album.compositions[]` (Álbum, local). Arte feita fora (mapa de fluxo, camada de cor, pintura de noite, clip) = registos de média. |
| **Definições** | Nenhuma chave nova. `wall.life` passa a ser lida (desligada = nada ambiente; o que se pede toca). `motion.reduce`: Full = tudo; Calm = loops não pedidos parados, o pedido toca; Reduced = só `still`/fundidos, sem tremer, sem partículas. Flashes ≤ 3/s sempre. Mais tarde (Álbum): `share.instagram_app_id` só em configuração. |
| **Navegação** | A vida ambiente não tem página. Item › Animate = estado da página (não empilha). Cartão › Animate › Wall → ▶ → a parede toca (doca md-29); ■ ou Back param e devolvem a parede «como a deixaste» (`PathPage`). Compose = último nível, caminho `compose/<base>`, entra pelo botão do item, pelos comandos da animação aberta e pelo Álbum. Guia: `show w:…/anim/<id>` = mesmo caminho que o ▶. |

### 3.1 No contentor do mundo
- Cada desenhador senta-se por `WorldLayers.Seat` na camada e degrau do `WorldStackRule` (nunca uma ordem própria; kit_lint §14).
- Ao tocar a parede inteira, cada lugar entra em `Enter(WallAnimating)` (regra pura `PlaceGroupRule`: Azu escondido, marcadores conforme o estado); ■ devolve o estado anterior.
- Parede perdida → o diretor pausa (feito) e o desenho esvai-se com o resto (`_world-container.md:416`).
- Remendo do Tempo e repaint da Vida da parede = o mesmo degrau Repaint, o mesmo desenhador; os dados ficam em cada dono.

### 3.2 Como o developer faz um «wow» fácil
1. **Escolhe 3 coisas, não desenha:** alvo (uma forma pelo nome ou pelo papel), look (da biblioteca, 5.2), deixa. ▶ mostra-o já na parede plana.
2. **Receitas por papel** (§6 D4): marca uma vez o papel das formas (céu, rio, edifício, janela, caminho) e um look enche a parede toda («Entardecer»: todas as janelas acendem).
3. **Momentos** (6.3): ordena usos em segundos; o terramoto é um momento + frases (`line`) de um registo `w:`.
4. **A arte faz-se fora** e entra como média: mapa de fluxo à mão (PNG RG), camada de cor, pintura de noite (rascunho IA no «Make media», `_4.4` §5), clip.
5. **O aspeto (ritmo, orla, força) não se escolhe por parede:** escolhe-se uma vez na página demo «Vida da parede».

### 3.3 O visitante: Compose e partilha (depois dos testes)
- O conteúdo é o de `_4.12` §Álbum (já decidido): postal, selfie com Azu, cartão da visita, postal como história, clip de 10 s.
- Acrescenta-se só o que este domínio dá: **os looks marcados `visitor`** como filtros e «Bring to life» (rio, céu, lanternas), que são usos por papel e funcionam em qualquer parede com esses papéis.
- Partilha v0 pela folha de partilha do Android (`SessionShare`, PNG 1080 × 1920); Instagram Stories e vídeo na v1 (App ID em configuração).
- A base do postal (câmara ou foto da parede): §6 D3.

### 3.4 O que o Guia IA pode disparar (uma porta)
- **Tocar:** `show w:<lugar>/anim/<id>` ou `w:wall/<id>` (MD-189) → a mesma porta que o ▶ (`WallLifePlayer.Fire`, deixa `step`); fora do tour, com o pedido do visitante.
- **No tour:** o passo lê `on_wall`/`on_wall_at`/`on_wall_word` (dados já existem) → `Fire`.
- **Holofote:** `Told` (feito). **Ler:** o contexto do Ask leva «o que pode tocar aqui» (nomes dos usos e momentos do lugar à vista) e se a parede está a tocar.
- A voz do Guia ganha sempre: o som da parede baixa (MD-506/527).

## 4. Plano de ação (rondas por ordem)
Ordem do BOARD (tu, 29 Dez): marcadores + regiões → **vida da parede + Animate + Compose** → Guia IA antes dos inquéritos → percursos + 2-3 jogos. Parede plana da LivingRoom até 20 Jan; tablet + Immersal a partir de 20 Jan.

| # | Ronda | Tam. | Faz | Depende |
|---|---|---|---|---|
| 1 | **U-WL-DOCS** | S | linhas WL no ficheiro de decisões; índice certo (`MediaKitRows.cs:21`, comentário «Timeline» de `WallLifeDocument.cs:10`, «PROPOSED» de `EffectKinds.cs:46`); um só vocabulário (11 partes); v1 marcado «substituído» | respostas §6 |
| 2 | **U-MD-ANIMATE-COLOR** | S | defeito: família Animate tijolo (MD-632), contraste ≥ 7:1 | — |
| 3 | **U-WL-DATA** | S | `wall-life.json` LivingRoom: looks flow_river, flow_sky, colour (reveal), dusk (glow + tom quente); usos ambiente (rio, céu); formas com papel (céu, rio, janela) em 3-4 lugares; registo `w:` do terramoto com transcrição (MD-633); arte: mapa de fluxo e camada de cor | D1, D4 |
| 4 | **U-WL-STAGE** | M | `SurfaceTemplate` + `WallFxSurface` (flow, reveal, glow, tom quente) sentado no degrau certo; `RegionMaskRule` partilhada com os Marcadores; `wall.life` lida; `InView`; página demo «Vida da parede» na tab App (4 looks, sem argumentos); prints deterministas na parede plana; ms medidos | 3; U-KIT-ONE-LOOK |
| 5 | **U-WL-PLAY** | M | o ▶ do bloco Animate do cartão (G-D5) → `Fire` → doca a tocar (md-29: `DockHeadRule`, `TsReadAlong`, pílula `TsChip`), `Enter(WallAnimating)`, ■/Back devolvem; Compose desativado | 4; Contentor |
| 6 | **U-WL-GUIDE** | S | leitor de `on_wall*` nos passos; `show` de endereço de animação = `Fire`; «o que pode tocar aqui» no contexto do Ask | 5; rondas do Guia (6-13 Jan) |
| — | **20 Jan:** tablet, Immersal, o que entra no estudo (inclui o terramoto) | | | |
| 7 | U-WL-MOMENTS | M | motor dos momentos (§6 D5) + 6.3; o terramoto = momento + `line` | D5; 20 Jan |
| 8 | U-WL-ITEM | M | pintor do item (G-D6): mesmo desenhador numa RT, `Painter` pela AppShell | 4 |
| 9 | U-MD9b p2 (Média) | M | `AnimatePage` + Over the wall (G-D1/D2) | 5 |
| 10 | U-WL-EDITOR | M | 3.1.5, 3.3.5, 5.2, célula Role da 3.3.2 (linhas decididas) | 4; U-REGION-1 |
| 11 | U-WL-MORE | M | glow em lugares, partículas, agente num caminho, clip (1 vídeo) | 4 |
| 12 | Álbum: U-KIT-MAKER + U-AL-COMPOSE-0 | M + M | esqueleto do Compose no kit; postal + história + looks `visitor` → PNG por `SessionShare`; 1.9.2 | D3; testes |
| 13 | U-AL-COMPOSE-1 | L | clip 10 s + Instagram Stories | 12 |
| 14 | flat / layers / hinged | L | pacotes (PSD Importer, 2D Animation, ProBuilder) | depois |
| 15 | U-WL-CLOSE | S | skill `domain-review` | todas |

**Até 20 Jan:** 1, 2, 3, 4, 5, 6. O resto depois dos testes. Números (ms, força, quantos loops) afinam-se no tablet.

## 5. Conflitos resolvidos pela regra «a mais nova vale»
- **Onde se pede o wow:** MD-255/267 (11 Dez, Animate no cartão → doca) substitui `_4.11:571` («só no menu ✦»).
- **Formato das animações:** MD-328 (12 Dez) substitui `animate[]` (MD-217/236) e o tipo «Effect» (MD-46/55).
- **Compose no topo / separador Animate:** MD-199/236 saem por MD-255/256/263/267.
- **Looks «desta parede, por agora»** (MD-362, Arquiteto) cede a MD-328 («só na biblioteca central», tu): o `wall-life.json` da app é essa biblioteca; a parede só tem usos.
- **Ordem Guia vs Vida da parede:** BOARD (tu, 29 Dez) põe a Vida da parede antes do Guia; o D7 do estudo do Guia sai.
- **Plano Unity de datas** (`_6.0:285`, «7 Jan On tap, Wall Life») substituído pelo BOARD.

## 6. Decisões abertas (só estas; rec. tomada até responderes)
- **D1 · O que entra antes de 20 Jan.** Rec.: **rio + céu a correr (ambiente, calmo), «A cor volta» (reveal a partir do lugar aberto, M1-2) e o Entardecer (janelas por papel)**, na parede plana. O terramoto decide-se a 20 Jan.
- **D2 · A noite.** `_4.8` (call 171 c) diz pintura de noite + janelas, nunca escurecer; M1/U6 escurecem a parede. Rec.: **manter a regra: Entardecer quente «nunca mais escuro» + janelas; a noite só com uma pintura de noite (média), depois de 20 Jan.**
- **D3 · A base do postal.** `_4.12`/Lab: fotograma da câmara RA. v1: foto da parede (sem pessoas de passagem, crianças). Rec.: **foto da parede + as peças pousadas pelo visitante; a selfie com Azu fica opcional (já decidida); sem partilha na build do estudo.**
- **D4 · Papéis das formas e receitas por papel.** Hoje só `window`. Rec.: **+ céu, rio, edifício, caminho, figura; um look por papel enche a parede; o visitante liga/desliga por papel no Compose.**
- **D5 · Motor dos momentos.** 6.3 e `_4.11` dizem Timeline (não instalado, não é dado, o Compose não o lê). Rec.: **os `moments` do Lab como dado (`{use, at_s, for_s}`) numa regra pura que alimenta o diretor; Timeline nunca como formato.**
- **D6 · Limite.** Tu (13 Nov): sem orçamento imposto; construído: 25 pontos bloqueiam o Publish + guarda de 33 ms. Rec.: **fica a guarda (33 ms, 1 showcase, ≤ 3 loops: protege o telemóvel); os 25 pontos passam a aviso, nunca bloqueiam.**
- **D7 · Clips de IA como «foto viva».** Rec.: **permitidos como média offline, com o rótulo «Reconstrução · IA» e revisão histórica item a item.**

### Notas

## Pedido dele, 29 Dez 15:10 (comentários na página v3)
- Quer um pacote «wow» a sério já antes de 20 Jan: alguns lugares e itens em destaque, um Compose fixe, uma simulação sobre um lugar, zona ou parede. Nada de regiões transparentes e linhas («paint dos anos 2000»); a fasquia são jogos de topo e cinema (Pixar, Disney, Avatar).
- Exemplos dele: vento, árvores, cortinas nas janelas, candeeiros a acender, o sismo, pintar o edifício (cor viva, imagem real, estilo artístico), a construção do prédio.
- Um KIT de efeitos (tokens, materiais, superfícies, componentes) com maquetas, igual para parede, lugar, item e Compose; onde vive no Editor e como se aplica.
- Referências visuais: `references/` (20 imagens). Pesquisa online (lista de sites dele) em `research/`.
- A correr: plano profundo, que atualiza este doc (não abre doc novo).
