# Vida da parede · plano do domínio por rondas (v5, 30 Dez)

Estado: a casa única do domínio. v5 = o v4 (29 Dez, kit de efeitos) reorganizado por rondas, a começar na U-LIFE-KIT-1 (plano aceite 30 Dez, constrói depois da U-KIT-LAYERS-2); as decisões dele de 29 Dez (página v4) estão dentro da ronda a que pertencem; nenhum facto saiu (inventário, pesquisa e conflitos antigos no **Apêndice**). Página de validação v4: https://claude.ai/artifact/71TTehRu6DV4JnEKy86SEb (plano → kit → Editor → Compose → decisões). Prints: `study/img/v4/` (relativos a esta pasta). Os estudos v1 (`study/study.md`, `study/unified_study.md`) e a maqueta M1 (`study/mockups/m1/`) são só fonte. Código relativo a `TileStories/Assets/Framework/`.

**Cores:** 🔵 decidido por ele (id, data) · 🔴 aberto · 🟢 recomendação (tomada até ele responder).

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`. Sem nota = fica como está.

**Limites.** Vida da parede = tudo o que mexe **na parede** (parede inteira, zona, região, lugar) e **num item** da Média (imagem, vídeo, 3D), as simulações (terramoto, a cidade no tempo, o entardecer, o dia), o developer a fazê-las e o Compose + partilha do visitante. **Não é deste domínio:** o desenho e os estados da região no que tocam ao lugar (repouso, escolhido, destaque) → **Marcadores** (`markers/_markers.md` §5, D7, U-REGION-1); o ano → **Tempo** (`time/_time.md`); a página do item, a galeria e a página Animate → **Média** (o domínio dá o motor); pousar/ordenar no mundo → **Contentor do mundo**; o Compose como página → **Álbum** (MD-78), com o motor daqui.

## Como funciona: um sistema, alvo × efeito × deixa
- **Efeito = look** (receita): uma das 11 partes de `WallLifeLookRule.Parts` (repaint, flat, hinged, agent, particles, guest, video, flow, layers, sound, glow) + os seus botões + as formas `calm`/`reduced`/`still`. Vive em `wall-life.json › looks`; 17 looks semente em `WallLifeLooks.Seed`. 🔵 Um look novo nasce só na biblioteca central (MD-328, ele, 12 Dez).
- **Alvo** (onde): o `placement.anchor` de um uso nomeia uma forma `WallShape` do lugar; sem caixa = parede inteira; um item = o `animation.preset` do registo da Média (MD-79, MD-328). A região é uma forma que já existe (`WallShape`), nunca um formato novo.
- **Deixa** (quando): `cue` ∈ found · view · focus · tap · card · step · line · time · button · moment (`EffectKinds.cs:88`) + `when` (a época, pelo Tempo).
- **Uso** = look × alvo × deixa (`EffectUse`), na parede (`wall-life.json › uses`) ou no lugar (`places/<id>.json › on_wall`).
- **Diretor** (feito, corre a cada frame): `EffectDirector` (um por `WallSession`) → `WallLifePlayer` → `WallLifeDirector` (1 showcase, ≤ 3 loops, guarda de 33 ms, pausa com a parede perdida, holofote do lugar contado pelo Guia).
- **Desenhador por parte** (`ILifeTemplate`): **0 implementações** → hoje nada desenha. É o que falta.
- **Fasquia dele** (29 Dez 15:10): cinema e jogos de topo, nunca «regiões transparentes e linhas». Pela pesquisa: **luz** (orlas douradas, halos, poças de luz, luz de contorno), **profundidade** (a peça sai da parede com sombra de contacto, `research/murals_playful.md` §4), **matéria** (o vidrado e as juntas ficam: nada se pinta por cima das juntas), **ritmo** (entra, respira, assenta; nunca liga/desliga) e **arte a sério** feita fora (camadas, máscaras, fotos, pinturas) que o telemóvel só toca. Um tingido plano por cima de uma região é o anti-padrão.

**Ordem do BOARD** (ele, 29 Dez): marcadores + regiões → **vida da parede + Animate + Compose** → Guia IA → percursos + jogos. Parede plana da LivingRoom até 20 Jan; tablet + Immersal depois.

---

## Ronda U-LIFE-KIT-1 · o kit de animações na tab App · L · `rounds/U-LIFE-KIT-1.md`
(= a U-WL-KIT-1 do v4.) Página demo «Wall life kit» na 1.2.7 Effects and motion: cada receita (menos R8) toca a sério em Unity, uma de cada vez, na parede a correr (lugar, zona, parede, item, foto do Compose). Fatias, aceitação, donos e fixture: no ficheiro da ronda (não se repetem aqui). Base: depois da U-KIT-LAYERS-2 (BOARD l. 148-149). Antes do go: **U-WL-DOCS** (abaixo) põe o nó 1.2.7 › Wall life kit no índice.
- 🔵 **Próximo passo** (ele, 29 Dez, página v4): um kit de animações na tab App (página demo), elemento a elemento em Unity, para confirmar o acabamento real de cada efeito antes dos clientes; depois agentes em paralelo aplicam-no na parede final na última semana.

### Os 5 níveis (o mesmo desenho do kit da tab App)
| Nível | O que é | Onde vive |
|---|---|---|
| **L1 Tokens** `--ts-mat-life-*` (nível material, AT-272) | orla, luz de candeeiro, relevo (cm + sombra), ritmo (ease, respirar, rajada), partícula, força (um valor por receita que precisa, nunca por uso) | bloco «Células só do tema» de `valores.md` + o asset do tema; `KitTheme` é o único leitor |
| **L2 Materiais** (5 Shader Graphs, URP unlit, GLES3) | **Superfície** (revelar · tingir · fluir · brilhar; as juntas re-assentes), **Balanço** (vértice: árvores, velas, bandeiras, cortinas), **Relevo** (camada recortada que sobe: escala, sombra de contacto, luz de contorno; a placa por baixo pintada fora), **Luz** (quads aditivos: halo, raio, varrimento, poça), **Fissura** (máscara de fendas que cresce + abanão da cópia da parede) | `Wall/Runtime/WallLife/Kit/`; a Luz pelo `TsLight` em modo mundo |
| **L3 Superfícies** | parede inteira · zona/região (`WallShape` → `RegionMaskRule`) · lugar (a forma do lugar) · item (RenderTexture do item aberto) · Compose (a foto do postal) | contentor do mundo (`WorldLayers.Seat`, degraus do `WorldStackRule`) |
| **L4 Componentes** = as **11 partes** do código | repaint→Superfície.revelar · flow→Superfície.fluir · glow→Luz · flat→Balanço · layers/hinged→Relevo · particles · agent · video · sound · guest | `ILifeTemplate` por parte (U-WL-STAGE) |
| **L5 Receitas** (looks) | o catálogo abaixo; um look novo nasce de uma receita, na biblioteca central (MD-328) | `wall-life.json › looks`, 5.2 |

- **Factos que mandam no «como»:** Android só **OpenGL ES 3** (`ProjectSettings.asset` `m_APIs: 0b000000`) → **VFX Graph e Gaussian splats fora** (precisam de compute/Vulkan); URP 17.3 + Shader Graph + ParticleSystem + VideoPlayer chegam; `URP-Performant.asset` tem **HDR desligado** → nada de Bloom de ecrã: o brilho são halos aditivos desenhados (mais barato e não queima a câmara). Nenhum `WallFx*` existe ainda. 🔵 Sem blur (BOARD 29 Dez).
- 🟢 Onde vive e quem é dono da luz (Arquiteto, 30 Dez, pergunta 1 da ronda): o kit em `Wall/Runtime/WallLife/Kit/`, uma entrada `WallLife.Play(recipeId, LifeTarget, cue)`; a luz só pelo `TsLight` (modo mundo), nunca um segundo dono.
- 🟢 Valores de aspeto só nos tokens (pergunta 2): o kit nunca lê `EffectUse.intensity` (sai na U-WL-EDITOR); os `looks` de uma parede só juntam receitas de conteúdo; 5.1 «New look…» copia só conteúdo.

### As receitas (catálogo)
Custo: **B** barato (1 material, área pequena) · **M** médio (camadas + partículas) · **A** alto (arte grande ou vídeo). Arte: N nossa (shader + máscara), F feita fora (Photoshop/Blender), IA rascunho de IA revisto (D7), P pacote. Prints em `study/img/v4/` (Premium = a língua do estilo por omissão; Playful ao lado); ritmo: `loop_*.webp`.
| # | Receita | O que se vê (Premium · Playful) | Como (material + parte) | Arte | Custo | Onde | Prints |
|---|---|---|---|---|---|---|---|
| R1 | **A cor volta** | a cor espalha-se a partir do lugar, primeiro pelas linhas do pintor, orla de luz dourada + poeira · tinta com salpicos e estrelas | Superfície.revelar (máscara de ruído a partir de um ponto) · repaint | placa de cor F/IA (aguarela de gravura colorida) | M | parede, zona, lugar, Compose | `e1_cor_premium/playful.jpg`, `loop_cor.webp` |
| R2 | **Pintar o edifício** · cor viva · imagem real · estilo artístico | a região vira cor, a foto de hoje ou uma pintura (óleo / BD), com varrimento de luz · igual, orla de tinta | Superfície.revelar com 3 fontes; mesma forma | placa F/IA; foto licenciada (crédito, 5.6); estilo IA | M | lugar, item, Compose | `e2_vivid_premium/playful.jpg`, `e2_photo_premium.jpg`, `e2_art_premium/playful.jpg` |
| R3 | **Vento** | árvores e velas a balançar a partir do pé, folhas com rasto, juntas paradas · caracóis de vento desenhados | Balanço (máscara de árvores, rajada) + Partículas | recortes F | B | zona (papel `tree`/`sail`), parede | `e3_vento_*.jpg`, `loop_vento.webp` |
| R4 | **Luzes acendem** (janelas, candeeiros) | janelas uma a uma, halo + poça de luz no chão, ao entardecer · sóis com raios | Luz (pontos por papel `window`/`lamp`) + Superfície.tingir | pontos marcados (N) | B | lugar, zona, parede | `e4_luzes_*.jpg`, `loop_luzes.webp` |
| R5 | **Rio e céu** | água a correr com brilhos de sol, nuvens a deslizar · ondinhas desenhadas | Superfície.fluir (mapa de fluxo) + Luz (brilhos) | mapa de fluxo F | B | parede (papéis `river`/`sky`) | `e5_rio_*.jpg`, `loop_rio.webp` |
| R6 | **Destaque** | o lugar sobe 0,6 cm com sombra, luz quente só nele, contorno de luz, poeira dourada · autocolante com orla branca e estrelas | Relevo + Luz | recorte do lugar F | B | lugar (o «em destaque» dos Marcadores e do Guia **chama esta receita**) | `e6_destaque_*.jpg` |
| R7 | **Sai da parede** | uma figura/barco descola em 2,5D, sombra, salpicos · autocolante com traços de movimento | Relevo (+ Balanço) + Partículas | recorte + placa por baixo F | M | lugar, item, peça do Compose | `e7_sai_*.jpg` |
| R8 | **Construção** (fora da U-LIFE-KIT-1 → U-WL-MORE) | o edifício sobe por fiadas: pedra pronta em baixo, fantasma do desenho em cima, andaimes, linha de obra dourada, pó · tijolos a saltar | Superfície.revelar (máscara de ordem) + camada de andaime + Partículas | máscara de ordem + andaime F | M | lugar, item | `e8_construcao_*.jpg` |
| R9 | **Sismo 1755** (simulação) | nível 1: abanão da cópia, fendas a crescer nas juntas, pó com contraluz, cacos a cair, som grave + vibração; Calm = 3 fotogramas parados · nuvens e marcas de tremor (sem onomatopeias: é uma tragédia) | Fissura + Relevo (cacos) + Partículas + som/háptico; nível 2 (azulejos a cair em 3D) = VAT de Blender, depois de um teste no tablet | máscara de fendas F; VAT F (depois) | A | zona/parede, como **momento** (6.3) | `e9_sismo_*.jpg`, `loop_sismo.webp` |
| R10 | **Entardecer** | tom quente, céu rosado, janelas e candeeiros acesos | Superfície.tingir + R4 | — | B | parede | `d2_regra_premium.jpg` + `e4_luzes_premium.jpg` + `th_entardecer.jpg` |
| R11 | **Celebrar** (Compose) | rebentamento de azulejos-confetes, poeira dourada, som + vibração · confetes coloridos e estrelas | Partículas (2-3 profundidades); orçamento da Celebration (≤ 4 draw calls, ≤ 40 partículas) | sprites de azulejo F | B | Compose | `cmp_celebrar_*.jpg` |

- Os 17 looks semente ficam e encaixam: `wl_colour`→R1, `wl_flow_*`→R5, `wl_lanterns`→R4, `wl_curtain`→R3, `wl_window`→R6/R7, `wl_golden`→R10; a semente passa a nomear papéis, os botões de aspeto passam a tokens (fatia 1b da ronda).
- **Fora:** VFX Graph, Gaussian splats, Alembic, Bloom de ecrã, LUT da câmara inteira (escurece a câmara), filtros de rosto (câmara frontal: outro modo, depois). **Pacotes:** nada a comprar agora; OpenVAT (GPL na ferramenta, MIT no motor) só para o nível 2 do sismo, depois de um teste.
- 🔵 **Simulação de um dia** (vinda do Tempo, D4 do v3): é daqui (ele, 29 Dez) → R10 + R4 por ordem, sem motor de momentos.

### Premium vs Playful (D8)
- Prints: cada receita tem `_premium` e `_playful` acima.
- 🔵 **Os tokens são iguais em Premium e Playful por omissão; só há dois estilos onde fizer mesmo sentido** (ele, 29 Dez) → um valor por token nos 4 looks; um segundo valor só depois da decisão dele com prints. Mantém-se a D8: a mesma receita, nunca receitas diferentes por estilo.

### Profundidade do entardecer (D2)
- Prints: `d2_regra_premium.jpg` («nunca mais escuro», `_4.8` call 171 c) vs `e4_luzes_premium.jpg` (as luzes só se veem com contraste); `th_entardecer.jpg`.
- 🔵 **Pode ficar mais escuro** (ele, 29 Dez), só na cópia da parede (até −45 %, mais azul nas sombras); a câmara e a UI intactas; a noite completa continua a ser uma pintura de noite (média). Substitui o D2 do v3 e o «nunca mais escuro» de `_4.8` #8.

### O pacote wow antes de 20 Jan (D1)
- 🔵 O que conta (ele, 29 Dez): realce de alguns lugares e itens, um Compose fixe e simulações sobre lugar, zona ou parede; nada de linhas e regiões transparentes tipo «paint».
- 🟢 O conteúdo: destaque R6 na Torre + 2 lugares, A cor volta R1, Rio e céu R5, Luzes R4 no Paço, Sai da parede R7 (barco), item Torre com Imagem real R2, a simulação = Sismo nível 1 R9 (o tema da parede), Compose v0. Alternativa: Construção R8 da Torre em vez do sismo (mais leve, positiva).

### Limite (D6)
- 🟢 Fica a guarda (33 ms, 1 showcase, ≤ 3 loops, flashes ≤ 3/s); os 25 pontos do Publish passam a aviso. Alvo a medir no tablet: toda a vida da parede ≤ 6 ms GPU (sessão de 20 Jan). Conflito de origem: «sem orçamento imposto» (ele, 13 Nov, `_4.1.4`) vs WM-01 editável vs construído (25 pontos + guarda).

### A página demo e o movimento
- Prints: `ed_kit.jpg` (1.2.7 › Wall life kit).
- Página demo na tab App (1.2.7 › nova): cada receita na parede de teste e no item Torre, **sem argumentos**; os valores escolhem-se lá em folhas de opções (regra 8, THE look rule); linhas = grupos de tokens + um ▶ por receita; nada de keyframes nem curvas. Clientes (Média, Guia, Marcadores, Histórias, Tempo, Álbum) **nunca desenham um efeito**: pedem uma receita por id ou um endereço.
- Definições: nenhuma chave nova. `motion.reduce`: Full tudo; Calm = loops parados, o pedido toca; Reduced = só `still`, sem abanão, sem partículas, sismo em 3 fotogramas. 🟢 Háptico do sismo em Reduced: 1 pulso (Arquiteto, 30 Dez). Som e vibração só pelo `UiCueService`/`IHaptics`.

## Ao lado da U-LIFE-KIT-1 (sem Unity ou sem aspeto)
- **U-WL-DOCS · S** (antes do go da U-LIFE-KIT-1): linhas WL (receitas R1-R11, níveis, D1-D8) no ficheiro de decisões; índice certo (`MediaKitRows.cs:21` ainda diz «1.2.12», «Timeline» de `WallLifeDocument.cs:10`, «PROPOSED» de `EffectKinds.cs:46`); 1.2.7 › Wall life kit no `EditorIndex.json`; v1 «substituído».
- **U-MD-ANIMATE-COLOR · S**: família Animate tijolo (🔵 MD-632); defeito: magenta em `ThemeTableImport.cs:127-130`.

## Ronda U-WL-ART · a arte do pacote (sem Unity) · S
Depende: D1, D4. Usada pela U-LIFE-KIT-1 se existir (senão máscaras das formas do Panorama).
- Papéis em 6 lugares, placa de cor, recortes Torre + barco + placas por baixo, mapa de fluxo, pontos de janela, foto da Torre com crédito, máscara de fendas; registos de média (`Data/media/*.json` + `Content/Media/`). Só rascunhos, nada pago.

### Arte de IA e fotos (D7)
- 🔴 🟢 Permitidas como média offline (placas de cor, estilos, clips pequenos mascarados), rótulo «Reconstrução · IA», revisão histórica item a item, plano pago (licença comercial); fotos de terceiros só com licença e crédito (5.6). Os direitos do painel para derivados de IA: perguntar ao dono.

## Ronda U-WL-STAGE · os desenhadores na parede · M
Depende: U-LIFE-KIT-1; U-REGION-1 (Marcadores).
- `Wall/Runtime/WallLife/Templates/`: **`SurfaceTemplate`** (repaint/flow/glow-tint + remendos do Tempo), **`LightTemplate`**, **`LiftTemplate`** (layers/hinged), **`SwayTemplate`** (flat), `ParticlesTemplate` (depois `AgentTemplate`, `ClipTemplate`), cada um um chamador fino da entrada do kit, registados no `EffectDirector` (hoje `Register` sem chamador). Máscara: **uma** `RegionMaskRule` (pura) com a U-REGION-1. `wall.life` passa a ser lida; `InView` posto. Nada por frame fora do diretor.
- Dados LivingRoom: `Apps/<App>/Data/wall-life.json {looks, uses, moments, budget}`; parede: `places/<id>.json › regions[] (role)`, `› on_wall[]`. Até à U-WL-EDITOR os usos escrevem-se à mão no JSON.
- **No contentor do mundo:** cada desenhador senta-se por `WorldLayers.Seat` no seu degrau (`WorldStackRule`: TimeOfDay · Repaint · Patch · FlatAnimation · Highlight): repaint/flow/glow na **Surface**, agentes e partículas em **Floating pieces**, Relevo e cacos em **Floating pieces**, peças com dobradiça em **Opaque 3D**; nunca uma ordem própria (kit_lint §14). Parede inteira a tocar → cada lugar em `Enter(WallAnimating)` (`PlaceGroupRule`; Azu escondido); ■ devolve. Parede perdida → o diretor pausa, o desenho esvai-se com o resto.
- 🔵 Remendo do Tempo (`time.json › patches.world`) e R2 = o mesmo degrau Repaint e o mesmo desenhador; os dados ficam em cada dono.
- 🟢 Marcadores: o estado do lugar é deles (repouso, escolhido, em destaque); o **aspeto** de «em destaque» é a receita R6 daqui (`_markers.md` D7 «Spotlight» passa a ser R6). Ver Em falta, 2.

### Papéis das formas (D4)
- 🔴 🟢 **céu, rio, árvore, janela, candeeiro, edifício, caminho, figura**; uma receita por papel enche a parede; o visitante liga/desliga por papel no Compose. Hoje só existe `window` («Window or door», Lab `world/places.js:80`, lido pelo Entardecer em `moment-plan.js`; `_4.8` l. 106); Unity sem papel.

## Ronda U-WL-PLAY · a parede a tocar a pedido · M
Depende: U-WL-STAGE; Contentor.
### O fluxo do visitante
1. Cartão › Animate › Wall (md-14) → 2. ▶ → `WallLifePlayer.Fire` → 3. a parede toca; doca md-29 (comandos na cabeça da doca, frase acesa, pílula da hora = `TsChip`; doca = cabeça do `TsSheet` + `TsReadAlong` + `TsChip`) → 4. ■ ou Back devolvem «como a deixaste» (`PathPage`).
- 🔵 Onde se pede o wow: Card › Animate › Wall → ▶ → doca (MD-255/267, 11 Dez); `_4.11:571` («só no menu ✦») sai. Parede a tocar (md-29): MD-267, G-D5, M1-4. Vida ambiente sem página.
- Liga `WallAnimating`; ■/Back. Nada construído hoje.

## Ronda U-WL-ITEM · a vida num item da Média · M
Depende: U-WL-STAGE.
- Prints: `e2_photo_premium.jpg` (R2 imagem real), `e7_sai_*.jpg` (R7).
- Pintor do item (G-D6: `AnimationOverlay.Painter` nunca preenchido, a imagem fica parada): o mesmo desenhador numa RT, o `Painter` pela AppShell; miniaturas = `still`. R2 imagem real + R7 no item Torre. `animation.preset` = id de receita.
- 🔵 Animate no item: não abre página, toca no sítio, rola a «Watch it come alive · N» (MD-139/153; `AnimationViewRule`, `AnimationOverlay`, `MediaItemPage`, layout construído). Item › Animate = estado da página. 🔵 Simulações 3D = sobreposição na página do 3D, clips próprios (MD-49).

## Ronda U-WL-QUAKE-1 · o sismo como momento · M
Depende: U-WL-STAGE; D5.
- Prints: `e9_sismo_premium/playful.jpg`, `loop_sismo.webp`.
- R9 nível 1 como momento `{use, at_s}` + frases `line`; Calm/Reduced. `QuakeRule` pura (abanão, fendas por segundo, Calm = fotogramas). Dados: «The earthquake» = registo `w:` de 40 s com transcrição (🔵 MD-633, líder da Média; por fazer). Cópia da parede (abanão) = a foto do painel pelo contentor; alinhamento em azulejos reais só a 20 Jan.
- 🔵 Momentos = ordem com nome de usos em segundos (`moments[] {parts:[{use, at_s}]}`, Lab `world/moment-plan.js` D11, `_4.5` E2, índice 6.3 «decided»); o nome fica **moments**.

### Motor dos momentos (D5)
- 🔴 🟢 `{use, at_s, for_s}` como dado numa regra pura → diretor; **Timeline nunca** (pacote não instalado; `_4.11`/`_6.0` previam `WallMomentDefinition` com Timeline).

## Ronda U-WL-GUIDE · o que o Guia IA dispara · S
Depende: U-WL-PLAY; rondas do Guia.
- Uma porta: `show w:<lugar>/anim/<id>` ou `w:wall/<id>` → `WallLifePlayer.Fire` (deixa `step`), a mesma do ▶. No tour: o passo lê `on_wall*` (`GuideScript.cs:88-95`: `on_wall`, `on_wall_at` start/end/word, `on_wall_word`, `on_wall_time`; hoje só `on_wall_time` tem leitor, `TourPlanRule.cs:91`) → `Fire`. Holofote: `Told` (feito, `GuideTourHost.cs:240`) → R6 pelo estado «em destaque» dos Marcadores. Ler: o contexto do Ask leva os nomes das receitas que tocam no lugar à vista.
- 🔵 O Guia «mostra, anima e pousa com o mesmo verbo» (MD-188/189, 11 Dez); ação única `show {target, says}` + `list_targets` (DC-211/213). 🔵 A voz ganha sempre: Animate e loops mudos nunca contam como «a tocar» (MD-506/527).
- Histórias (sem código em `Stories/`): batidas disparam usos numa palavra (`onWallWord`, `_4.9:308`, decidido no Lab) → `Fire`.

## Ronda U-AL-COMPOSE-0 · Compose v0 do visitante · M
Depende: U-LIFE-KIT-1, U-WL-STAGE; D3. Esqueleto L5 do kit, com o Álbum.
- Prints: `cmp_base_premium/playful.jpg`, `cmp_looks_premium.jpg`, `cmp_vida_premium/playful.jpg`, `cmp_celebrar_premium/playful.jpg`; looks `th_orig.jpg`, `th_cor.jpg`, `th_entardecer.jpg`, `th_pintura.jpg`, `th_bd.jpg`.
### O fluxo do visitante
1. Item ou postal › Compose (último nível `compose/<base>`) → 2. **Looks** = R1/R2/R10 marcados `visitor` (Original · Cor viva · Entardecer · Pintura · BD) → 3. **Vida** = R3/R4/R5 por papel (rio, céu, lanternas, vento: liga/desliga; dá vida ao clip) → 4. **Peças** = recortes da parede com R7 (sombra de contacto) + Azu → 5. **Celebrar** = R11 com som e vibração → 6. PNG 1080 × 1920 pela folha do Android (`SessionShare`).
- 🔵 Conteúdo já decidido (`_4.12` §Álbum, 30 Nov; linhas 1.9.2): postal (moldura de azulejo, Azu, crédito, autocolantes em Fun), selfie com Azu, cartão da visita, postal como história (autocolantes, palavras, pincel), clip de 10 s, desafio do mês.
- 🔵 Compose é do Álbum; Share na 1.9.2; nunca um item da barra; último nível (MD-78, MD-105/114/161). Em todos os itens (menos 360); nas animações só nos comandos de uma aberta (MD-254, MD-263).
- 🔵 Compose entra no pacote wow (ele, 29 Dez 15:10): cede o «Coming soon» (`TsEmptyState`) até depois dos testes (MD-489; `_world-container.md:261`). O v0 entra antes de 20 Jan se couber.
- Peças: `group.Lay(item, PlacingAids.Compose())`, Stay + `Handle` todo; desfazer só aqui (`_world-container.md:341,473`; `_app-tab.md:114`; só a ajuda construída, `SnapAidRule.cs:40`). Visitante: `album.compositions[]`.

### A base do postal (D3)
- 🔴 🟢 Foto da parede + peças do visitante; selfie com Azu opcional; sem partilha na build do estudo (v3). Hoje o Lab faz o postal do fotograma da câmara RA (`capture.js`); o v1 F5 queria a foto da parede para crianças. Ver Em falta, 6.

---

## 20 Jan · tablet, Immersal, ms reais
A medição do tablet (ms por receita com AR ligado) fica pronta na U-LIFE-KIT-1 e corre na sessão de 20 Jan (skill `device-session`).

## Depois de 20 Jan
- **U-WL-EDITOR · M** (depende U-WL-STAGE; U-REGION-1): 3.1.5, 3.3.5 (+ Add life, Apply by role), 5.2, Role da 3.3.2; limpa 5.1 «New look…» e 1.2.9 Animate; sai `EffectUse.intensity`. Prints: `ed_poi.jpg` (3.3.5 On the wall), `ed_kit.jpg`. O fluxo do developer:
  1. Uma vez por parede: marca o papel das formas (3.3.2 › Role, desenhador de formas da U-REGION-1; D4).
  2. Num lugar: 3.3.5 On the wall › **+ Add life** → grelha das receitas (de 5.2) → o alvo já é a forma do lugar, a deixa por omissão é Focus → ▶ toca na parede plana do Play. **3 cliques.** A arte que a receita pede aparece como linha «Art» com «Make media for this use» (linha já decidida).
  3. Numa zona ou na parede: 3.1.5 On the wall (alvo = a zona ou nada); «Apply to every place with role…» enche a parede (todas as janelas acendem).
  4. Num item: 1.2.9 Media kit › Animate / o registo do item (`animation.preset` = receita).
  5. Uma simulação: 6.3 Moments ordena usos em segundos (o sismo = momento + frases `line`).
  6. O aspeto nunca se escolhe aqui: tokens em **1.2.7 › Wall life kit**, mudam a demo e todas as paredes juntas.
- **U-WL-MORE · M** (dep. U-WL-STAGE): R3 vento, R8 construção, R10 entardecer completo, agentes, clip (🔵 1 vídeo de vida na parede; a galeria «até 3 à vista» é da Média).
- **U-WL-MOMENTS · M** (dep. U-WL-QUAKE-1): 6.3 completo (a show, a journey, the morning of 1 November).
- **U-MD9b p2 · M** (Média; dep. U-WL-PLAY): `AnimatePage` + Over the wall. 🔵 Página Animate (galeria, segmentado Wall · Pictures · 3D, «Over the wall», MD-255/263/265; `_media.md:700` «só depois dos blocos A-C»); regras construídas (`AnimateGroupRule`, `AnimateSetSource`, `OverTheWallRule`, só testes); `AnimatePage` não existe. Bloco Animate do cartão (MD-358): linhas construídas, não desenhado («Not shown: comes with the Animate page»).
- **U-AL-COMPOSE-1 · L** (dep. U-AL-COMPOSE-0): clip 10 s + Instagram Stories (precisa de Facebook App ID: `share.instagram_app_id` só em configuração). Gestos de mão (MediaPipe) só depois, câmara frontal, com teste.
- **U-WL-QUAKE-2 · M** (dep. U-WL-QUAKE-1): azulejos a cair (VAT de Blender), depois de um teste no tablet.
- **U-WL-CLOSE · S**: `domain-review`.

**Pacote wow até 20 Jan:** U-LIFE-KIT-1, U-WL-DOCS, U-MD-ANIMATE-COLOR, U-WL-ART, U-WL-STAGE, U-WL-PLAY, U-WL-ITEM, U-WL-QUAKE-1, U-WL-GUIDE, U-AL-COMPOSE-0. É muito com os Marcadores ao mesmo tempo: o núcleo é kit + arte + stage + play + item (destaques, cor, luzes, rio, item Torre); U-WL-QUAKE-1 e U-AL-COMPOSE-0 são os primeiros a sair se o tempo apertar (D1).

### Notas

---

## Em falta ou contraditório (achado na reorganização, 30 Dez)
1. **A fonte da página v4** (`walllife_kit/index.html`) não está no disco; só a página publicada (BOARD l. 147). Sem fonte não se refaz um print.
2. **Quem desenha a região em destaque:** os Marcadores aceitaram D7 (regiões Quiet / Soft glow / Spotlight, ele, 29 Dez 23h) como aspeto deles; este doc diz «Spotlight = R6, o desenho é daqui». O `_markers.md` ainda não o diz.
3. **Nomes e força dos tokens:** o v4 dizia `--ts-life-*` e força calm · normal · forte por uso; o `study.md` diz `--ts-motion-life-*`; a ronda (30 Dez) diz `--ts-mat-life-*` e um valor por receita. Este doc segue a ronda.
4. **`EffectUse.intensity`** existe nos dados construídos e no 5.1 «New look…» (escreve `life.looks`, valores de aspeto por parede) contra a regra do aspeto; só sai na U-WL-EDITOR, depois de 20 Jan.
5. **Base da U-LIFE-KIT-1:** o v4 dizia «depende de U-KIT-ONE-LOOK»; a ronda diz «depois da U-KIT-LAYERS-2»; o estado da U-KIT-ONE-LOOK não está escrito aqui.
6. **Partilha do Compose v0:** o fluxo dá PNG pela folha do Android, mas a D3 diz «sem partilha na build do estudo».
7. **Dados para a demo:** o Paço não está no Panorama (R4 vai num palácio do Panorama) e a Torre não tem registo de média: o item Torre depende da U-WL-ART.
8. **D6 e D1 conteúdo** aparecem como «em vigor» no pack da U-LIFE-KIT-1, mas não há resposta dele: são recomendações tomadas.
9. **Dia do Tempo:** o eixo Dia, o zoom de 1755 e «Um dia em 1700» vieram para aqui (Tempo), mas nenhuma ronda os constrói além de R10 + R4 na demo.

---

## Apêndice · inventário, pesquisa e o que saiu
Marcas: **D** decidido (onde) · **C** construído (ficheiro) · **⚠** conflito · **?** aberto.

### A.1 Motor, dados, definições
| Peça | Onde | Marca |
|---|---|---|
| Diretor, jogador, regras (gatilhos, holofote, 1 showcase, loops, guarda 33 ms, flashes ≤ 3/s, `life_kinds` × 3 níveis) | `Wall/Runtime/WallLife/EffectDirector.cs`, `WallLifePlayer.cs`; `Wall/Runtime/Rules/WallLife/*`; `Wall/Runtime/Data/EffectPolicy.cs` | C (testes: Director 12, Player 8, LookRule 8, Guard 4, cena 1) |
| `ILifeTemplate` + registo por parte | `EffectDirector.cs:132,143` | C interface, 0 implementações, `Register` sem chamador |
| `WallLifePlayer.Fire` (deixas step/tap/line/moment) | `WallLifePlayer.cs:98` | C, sem chamador |
| `InView`, `CardOpen`, `PlantedFrameMs` | `WallLifePlayer` / `EffectDirector` | C, nunca postos (sempre «à vista») |
| Dados: `WallLifeDocument {looks, uses, budget}`, `EffectUse {look, intensity, placement{anchor, box, path, height_cm}, cue, when}`, `PlaceData.on_wall` | `Wall/Runtime/Data/WallLifeDocument.cs`, `PlaceData.cs:102` | C classes; nenhum `wall-life.json` nas apps; nenhum `on_wall` preenchido |
| Rascunho LivingRoom: 2 usos + look `map layer`; «The earthquake» = registo `w:` de 40 s com transcrição | MD-633 | D (líder da Média), por fazer |
| Formas: `WallShape {key, type polygon/path/points/point/rect, knots, role, look}`; `ZoneData.shape` | `Wall/Runtime/Data/WallShape.cs:34`, `ZoneData.cs` | C (Panorama tem formas; LivingRoom 0/26 lugares) |
| Papéis de forma: só `window` | Lab `world/places.js:80`, `moment-plan.js` | D/C no Lab (`_4.8` l. 106); Unity sem papel → D4 |
| Momentos | Lab `world/moment-plan.js` (D11), `_4.5` E2; 6.3 «decided» | D · Unity: `WallMomentDefinition` com Timeline (`_4.11`, `_6.0`) ⚠ pacote não instalado → D5 |
| Remendos do tempo | `time.json › patches.world`, `WhatChangedRule` (`TimePatch` PROPOSED); contentor linha 8 | D (Tempo), por desenhar; uma casa para «repintar» (U-WL-STAGE) |
| Orçamento | `_4.1.4`, `wall-markers.md` WM-01, `EffectBudgetRule`, `WallLifeDocumentRules.cs` | ⚠ → D6 |
| Tipos: K1-K6 (`_4.1.4`) · 7 × 3 níveis (WM-02) · 11 partes (código) · 8 tipos (unified) | — | resolvido: as 11 partes do código são o vocabulário; WM-02 = `life_kinds` (níveis) |
| Vídeo: 1 descodificador (`_4.1.4`) vs galeria «até 3 à vista» | — | resolvido: 1 vídeo de vida na parede |
| Pacotes: Timeline, Splines, VFX Graph, 2D Animation, PSD Importer, ProBuilder não instalados; há URP + Shader Graph 17.3, ParticleSystem, VideoPlayer. Android só OpenGL ES 3; URP-Performant sem HDR | `Packages/manifest.json`, `ProjectSettings.asset`, `Settings/URP-Performant.asset` | C (factos) |
| Definição `wall.life` (on por omissão) | `Wall/Runtime/WallData/WallRegistrations.cs:21,29` | D/C declarada, sem leitor (U-WL-STAGE) |
| `motion.reduce` = phone · Full · Calm · Reduced; loop não pedido = parado em Calm | `Services/Runtime/Settings/ServicesSettings.cs`, `MotionRule.cs`; `_settings.md` F12 (22 Dez) | D · C (chega ao diretor como `frame.Motion`) |
| Noite: «pintura de noite + janelas acesas, nunca escurecer a câmara»; Entardecer «nunca mais escuro» (call 171 c) | `_4.8` #8 l. 60, l. 1142-1147; R6 §2.9 | D; o «mais escuro» na cópia da parede: D2 (29 Dez) |

### A.2 Item, Animate, parede a tocar (Média)
| Peça | Onde | Marca |
|---|---|---|
| Animate no item | MD-139/153; `AnimationViewRule`, `AnimationOverlay`, `MediaItemPage` | D · C (layout); sem pintor (G-D6) |
| Botões Animate e Compose do item | `MediaItemPage.cs:549`, `CommonSlotsRule.cs:41` | C desenhados, sem ação |
| Página Animate | MD-255/263/265; `_media.md:700` | D · regras C, `AnimatePage` não existe |
| Bloco Animate do cartão | MD-358 | D · C linhas, não desenhado |
| Parede a tocar (md-29) | MD-267; G-D5; M1-4 | D · nada construído |
| Cor da família Animate = tijolo | MD-632 | D · ⚠ magenta em `ThemeTableImport.cs:127-130` |
| Simulações 3D = sobreposição na página do 3D | MD-49 | D |
| Onde se pede o wow | MD-255/267 (11 Dez) | D · `_4.11:571` sai |

### A.3 Compose e partilha (Álbum)
| Peça | Onde | Marca |
|---|---|---|
| Compose do Álbum; Share 1.9.2; último nível | MD-78, MD-105/114/161 | D |
| Compose em todos os itens (menos 360) | MD-254, MD-263 | D |
| «Coming soon» até depois dos testes | MD-489; `_world-container.md:261`; BOARD | D, cede ao pedido de 29 Dez |
| Postal, selfie, cartão da visita, postal como história, clip, desafio | `_4.12` §Álbum («decididos, §8.13, 226(3)», 30 Nov); 1.9.2 (ex-1.3) | D · Lab C (`screen/capture*.js`, `postcard-story.js`, `clip.js`) · Unity nada |
| Postal = fotograma da câmara RA | Lab `capture.js` | D (Lab) · ⚠ v1 F5 → D3 |
| Peças no Compose | `_world-container.md:341,473`; `_app-tab.md:114`; `SnapAidRule.cs:40` | D · C só a ajuda (testes) |
| Partilha Android | `Plugins/Android/SessionShare.java` + `SessionFileProvider` | C, usada só pela exportação do estudo (`ISessionExport.cs:35`) |
| Instagram Stories precisa de Facebook App ID | pesquisa v1 | facto |

### A.4 Guia IA, Histórias, Jogos
| Peça | Onde | Marca |
|---|---|---|
| Endereços filhos `w:paco/anim/fire`, `w:wall/quake` | MD-188/189 (11 Dez) | D |
| `show {target, says}`; `list_targets` | DC-211/213 | D |
| Passo do tour `on_wall*` | `Guide/Runtime/.../GuideScript.cs:88-95` | C dados, sem leitor (só `on_wall_time`, `TourPlanRule.cs:91`) |
| Holofote `EffectDirector.Told` | `GuideTourHost.cs:240` | C |
| A voz ganha | MD-506/527 | D |
| Histórias `onWallWord` | `_4.9:308` | D (Lab); `Stories/` sem código |
| Jogos, SharedPlay | — | sem código |

### A.5 Editor
Construído: **5.1 › Animation** (Effect preset, «New look…» escreve `life.looks`), **1.2.9 Media kit › Animate** (4 linhas) e **3.1.8** (a parede herda/muda), **1.2.7 Effects and motion** (papéis de UI), 3.2 Zona (1 de 3), verificação de publicação 9.2 «Looks by kind» (`WallLifeDocumentRules.cs`). Decidido no índice, a cinza «planned» no Unity: 3.1.5 On the wall (parede: usos, cena, atos, usos do mapa, orçamento), 3.3.5 On the wall (lugar: cada uso, deixa hora/data, aponta ao conteúdo), 3.3.2 › Region shapes and knots, **5.2 Media looks** (looks by kind, time-of-day looks, map layer looks, wall life parts), **6.3 Moments** (a show, a journey, the morning of 1 November), **1.9.2 Capture and share**. Números do JSON depois da AT-270 (1.2.11→1.2.8, 1.2.12→1.2.9, 1.3→1.9.2).

### A.6 Lab (função, nunca aspeto: regra 7)
`world/wall-life.js` (usos + 6 desenhos), `wall-hosts.js` (video/flow/layers/sound), `wall-scene.js` (moldura de cena, «Show me / Just tell me», Reconstruction), `wall-acts.js` (4 atos do terramoto), `wall-show.js` (E2 «A parede ganha vida», E4b Entardecer), `moment-plan.js` (momentos, Entardecer por papel `window`), `core/effects.js` (looks, deixas, formas, custos PROPOSED), `screen/capture*.js`, `postcard-story.js`, `clip.js`, `album.js`, `editor/world-rows.js` (papel da forma, l. 218).

### A.7 Pesquisa e referências
- Referências da fasquia: `references/` (README: cinema/top-game, nunca tinta plana). Pesquisa: `research/heritage_realestate.md` (§3-§4), `research/murals_playful.md` (§2.1-2.2, §4), `research/reactions_unity_build.md` (§3-§5). Cobre 26 dos 29 links dele (wric 403 lido por outra cópia, YouTube sem AR, researchgate e dreamstime não lidos; BOARD l. 147).

### A.8 O que os v1 ignoraram (já decidido ou construído)
1. A noite já estava decidida (`_4.8` #8, call 171 c): pintura de noite + janelas, nunca escurecer. M1 e U6 escurecem a parede.
2. O Compose já tinha conteúdo decidido (`_4.12` §Álbum, 30 Nov; linhas 1.9.2). O v1 redesenhou-o (U8) sem os citar.
3. O Guia já pode animar (MD-189 + DC-213) e os passos do tour já têm `on_wall*`. O v1 dizia «dono a decidir».
4. Momentos já decididos no Lab e no índice 6.3; o v1 inventou `sequences[]`. Fica **moments**.
5. Papel de forma já existe (`window`, Entardecer construído no Lab); o v1 apresentou os papéis como novos.
6. «Sem orçamento imposto» (13 Nov) contra os 25 pontos do Publish: o v1 não viu.
7. Remendos do tempo (`time.json › patches.world`, linha 8 do contentor): são repaint na mesma camada.
8. O estado `WallAnimating` do grupo do lugar e os degraus reservados no `WorldStackRule` já existem.
9. Decidido pelo tempo e não re-perguntado: um motor para tudo (MD-328), vida ambiente ligada (`wall.life` on), Calm/Reduzido parados (`MotionRule`), onde se pede o wow (MD-255/267), 3D = clips próprios (MD-49).

### A.9 Conflitos resolvidos pela regra «a mais nova vale»
- Onde se pede o wow: MD-255/267 substitui `_4.11:571`. Formato: MD-328 substitui `animate[]` e o tipo «Effect». Compose no topo / separador Animate: saem por MD-255/256/263/267. Looks por parede (MD-362) cede a MD-328. Ordem Guia vs Vida: BOARD (29 Dez). Plano Unity de datas (`_6.0:285`) substituído pelo BOARD.
- Compose «Coming soon» até depois dos testes (MD-489) cede ao pedido dele de 29 Dez 15:10.
- «Spotlight» da região (`_markers.md` D7) = a receita R6 (o estado continua dos Marcadores; ver Em falta, 2).
- v3 §3 Código «um Shader Graph com 4 modos» cresce para 5 materiais: a profundidade (Relevo), a luz (Luz), o balanço e as fendas não cabem num só shader de superfície.
- Pedido dele de 29 Dez 15:10 (página v3: pacote wow, fasquia cinema/jogos, kit com maquetas, Editor e aplicação) → respondido no v4 (kit, U-WL-EDITOR, rondas, D1).

- **Architect, 30 Dez:** o aspeto do lugar destacado é dos Marcadores (D7 «Spotlight»); a receita R6 da Vida da parede pede esse estado e só junta o efeito na imagem da parede. Compose v0 «PNG» vs D3 «sem partilha»: pergunta ao developer (recomendado: o PNG fica só gravado no aparelho, sem botão de partilhar, até ele decidir a partilha).

- 🔵 **Cor da luz na parede = âmbar de candeeiro `#FFB347`** como token do material da vida (`--ts-mat-life-light`), separado do dourado da UI (ele, 30 Dez).
- 🔵 **Sons dos efeitos:** usam os sons já feitos no Lab (ElevenLabs, com registo): `_4.2_TileStories_Lab/sfx/quake/*` (sismo), `sfx/time/*` (hora do dia); só se gera um som novo quando não existe (Arquiteto, 30 Dez).
