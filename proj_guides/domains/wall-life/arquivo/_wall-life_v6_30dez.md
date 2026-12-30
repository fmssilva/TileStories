# Vida da parede · plano do domínio por rondas (v6, 30 Dez, swarm) · ARQUIVADO: substituído pelo v7 (`../_wall-life.md`)
Estado: maqueta

A casa única do domínio: o v5 + as cinco pistas do swarm (`study/swarm/`: `refs/refs.md` referências, `howto.md` como fazer, `integration.md` 6 dimensões, `web.md` prática atual, `github.md` repos) + as refs dele de 30 Dez (`study/refs_dev_30dez/`). O v5 inteiro, com o inventário (A.1-A.9), está em `arquivo/_wall-life_v5_30dez.md`. Código relativo a `TileStories/Assets/Framework/`.

**Cores:** 🔵 decidido por ele (id, data) · 🔴 aberto · 🟢 recomendação (tomada até ele responder). **Corrigir:** em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`.
**Imagens:** `v4/` = `study/img/v4/` (maquetas decididas, a língua do estilo) · `refs/` = `study/swarm/refs/` (PD/CC, créditos em `refs.md`) · `devNN` = `study/refs_dev_30dez/refNN` (só alvo de aspeto, créditos desconhecidos) · jogos e filmes só por link (`refs.md` §1-§11).

**Limites.** Tudo o que mexe na parede (parede, zona, região, lugar) e num item da Média, as simulações, o developer a fazê-las e o Compose do visitante. **Não é daqui:** estados da região (Marcadores, `markers/_markers.md` D7, U-REGION-1); o ano (Tempo); página do item, galeria, página Animate (Média: o domínio dá o motor); pousar no mundo (Contentor); o Compose como página (Álbum, MD-78).

## Como funciona
- **Uso = receita × alvo × deixa** (`EffectUse`). Receita = look de `WallLifeLookRule.Parts` (11 partes) com formas `calm/reduced/still`; alvo = `LifeTarget` (parede · forma `WallShape` · lugar · item RT · foto do Compose); deixa = `cue` (found … moment, `EffectKinds.cs:88`) + `when` (o relógio do Tempo). Entrada única `WallLife.Play(recipe, target, cue)`; diretor `EffectDirector` (1 showcase, ≤ 3 loops, guarda 33 ms). 🔵 Um look novo nasce só na biblioteca central (MD-328, 12 Dez).
- **Os 5 níveis do kit:** L1 tokens `--ts-mat-life-*` · L2 5 materiais (Superfície, Balanço, Relevo, Luz pelo `TsLight` modo mundo, Fissura) · L3 superfícies · L4 as 11 partes · L5 receitas. 🔵 Luz = âmbar `#FFB347` (`--ts-mat-life-light`, 30 Dez). 🔵 Tokens iguais em Premium e Playful; mesma receita nos dois estilos (D8, 29 Dez).
- **Factos que mandam:** Android só GLES3 (e a oclusão do ARCore não corre em Vulkan, `web.md` §2.1) → sem VFX Graph, splats, compute; URP sem HDR → sem Bloom, brilho = halos desenhados; 🔵 sem blur (BOARD 29 Dez); sem Alembic, Timeline, Lottie/Rive; 1 descodificador de vídeo; nunca partículas «soft» no Android (fade contra o plano da parede).
- **A fasquia** (🔵 29 Dez: cinema e jogos de topo, nunca regiões transparentes e linhas) em 5 regras (`refs.md` §0): uma só história de luz (âmbar contra o azul); camadas a velocidades diferentes; o efeito pertence ao meio (fogo e fumo pintados a cobalto, a 12 fps); entra, pico, assenta (nada liga/desliga); a verdade tem rótulo.

### As 4 maneiras de a média encontrar a parede (`integration.md` §1)
| Maneira | O visitante vê | Dono | Chamada |
|---|---|---|---|
| **ON** · peça na parede | item emoldurado pousado no seu sítio, com comandos | Contentor + página do item | `world.verb` fit · float · pass · over (MD-196, MD-270) |
| **AS** · a parede muda | os azulejos mudam no sítio (cor, foto de hoje, fendas, água); juntas por cima | Vida da parede + remendos do Tempo (mesmo degrau Repaint) | `WallLife.Play` / `EffectUse.media` |
| **THROUGH** · janela na parede | uma porta ou janela da pintura abre para um 360; Step in envolve | Contentor (peça com corpo janela) + página 360 da Média | `fit` em `w:<lugar>/<região>` |
| **SCREEN** · no telemóvel | página do item, Full, galeria, Animate, Compose | Média (+ Álbum) | `Item.OpenIn(PagePlace.Screen)` |
Transversal: **quando** = o relógio único (`TimeState`, Tempo D2); **por que ordem** = um **momento** (`moments[]`, 6.3).

### Como chega o acabamento das refs: código + arte feita fora (D9)
O kit está feito (45/45 verificações), mas o pico ainda se lê como tinta fina ao lado das refs (`howto.md` §0.3). O código não pinta fogo, uma onda ou 200 pessoas.
| Via | O quê | Quem |
|---|---|---|
| 1 · código | tudo o que assenta nos azulejos e reage: luz, fluxo, balanço, revelar, fendas, destaque, relevo | agentes, rondas Unity |
| 2 · feito fora, tocado pelo kit | flipbook, vídeo stacked-alpha, clip glTF/VAT, camadas de profundidade, placas, equirect, som; cada tipo tem **um leitor** no kit e um gémeo em código | agentes com Blender/IA nas contas que ele tem; ele escolhe |
| 3 · todo fora | filme linear ou tour 360 = item da Média, no ecrã, nunca registado nos azulejos | ele + agentes |
- 🔴 **D9** · 🟢 Recomendado: vias 1 + 2 juntas para quase tudo; via 3 só para o filme do 1755 (depois de 20 Jan). A arte melhor é a maior alavanca (as placas para R1/R2, os flipbooks para fogo e fumo).

## As 6 dimensões (o que este plano muda)
| Dimensão | O que muda | Ronda |
|---|---|---|
| Design/kit | leitores de arte importada no kit; receitas novas R12 janela, R13 água, R14 fogo e fumo; tokens novos só em 1.2.7 › Wall life kit | U-WL-PLAYERS, U-WL-QUAKE-1, depois |
| Código | `Wall/Runtime/WallLife/Kit/Players/`, `Templates/`, regra pura dos momentos; corpo `PanoramaWindowContent` (depois) | U-WL-PLAYERS, U-WL-STAGE, U-WL-QUAKE-1 |
| Editor | nada de keyframes; 1.2.7 tokens; 3.3.5/3.1.5 + Add life; 5.1 › In the world + Blend on the wall; 6.3 Moments; 3.1.5 A scene | U-WL-EDITOR (depois); índice em U-WL-DOCS-2 |
| Dados | registo da Média: `still, fallback, make, evidence, review, tier`, `world.blend`; `wall-life.json › moments[]`; `regions[].role` | U-MD-RECORD-2, U-WL-STAGE, U-WL-QUAKE-1 |
| Definições | **nenhuma chave nova**: `motion.reduce`, `wall.life`, `sound.*`, `media.place`, `media.compare` | — |
| Navegação | parede a tocar = estado (md-29), não página; janela aberta = estado; Step in = página 360 Full; peça de referência → a página do item | U-WL-PLAY, depois |

## Ordem das rondas
§6b: lanes sem Unity em paralelo (cada uma com os seus `Paths:`; nada salvo em `Assets/` enquanto o Unity tem o lock), **um só fecho Unity**, revisores de prints em paralelo, testes finais uma vez.
| # | Ronda | Tam. | Unity | Grupo | Até 20 Jan | Depende |
|---|---|---|---|---|---|---|
| 1 | U-LIFE-KIT-1 (a corrigir) | L | sim | agora | sim | — |
| 2 | U-WL-DOCS-2 | S | não | A | sim, primeiro | este doc |
| 3 | U-WL-ART | M | não | A | sim | D7 |
| 4 | U-MD-RECORD-2 (Média) | L | não | A | sim | — |
| 5 | U-WL-PLAYERS | L | não | A | sim | 1 |
| 6 | U-WL-STAGE | M | não | A | sim | 1 |
| 7 | U-WL-PLAY | M | não | B | sim | 6 |
| 8 | U-WL-ITEM | M | não | B | sim | 4, 6 |
| 9 | U-WL-QUAKE-1 | L | não | B | sim (1.º a sair, D1) | 5, 6, D5 |
| 10 | U-WL-GUIDE | S | não | B | sim | 7 |
| 11 | U-AL-COMPOSE-0 | M | não | B | se couber (2.º a sair) | 6 |
| 12 | U-WL-UNITY-1 · o fecho | L | **sim, só** | — | sim | 2-11 |
Núcleo se o tempo apertar (D1): 1, 2, 3, 5, 6, 7, 8, 12. Partilhados (o registo no `EffectDirector`, o `EditorIndex.json`): um só agente no fim do grupo.

---

## 1. U-LIFE-KIT-1 · o kit de animações na tab App · L
![agora](../../../TestEvidence/rounds/U-LIFE-KIT-1/recipes_sheet.jpg)
**Fim:** em 1.2.7 › Wall life kit cada receita (menos R8) toca a sério em Unity na parede a correr; cada valor de aspeto vive num token. Construída (45/45); a fechar a lista da revisão fresca (`rounds/U-LIFE-KIT-1.md`). O kit fica a base de código e o gémeo de tudo o que vier de fora.
- 🔵 Próximo passo (ele, 29 Dez): kit na tab App, efeito a efeito em Unity, antes dos clientes; depois agentes aplicam-no na parede final.
- 🔵 Pacote wow (D1, 29 Dez): realce de lugares e itens, um Compose fixe, simulações sobre lugar, zona ou parede; nada de «paint».
- 🔵 Entardecer pode ficar mais escuro (D2, 29 Dez): só a cópia da parede, até −45 %, sombras mais azuis; câmara e UI intactas.
- 🔵 Simulação de um dia é daqui (29 Dez) → R10 + R4 por ordem.
- 🔵 Sons: os do Lab (`sfx/quake/*`, `sfx/time/*`), novo só quando falta (30 Dez).
- 🟢 Limite (D6): guarda 33 ms, 1 showcase, ≤ 3 loops, flashes ≤ 3/s; toda a vida da parede ≤ 6 ms GPU no tablet a 20 Jan.

### Catálogo das receitas (custo B/M/A; arte N nossa · F fora · IA rascunho)
| # | Receita | Material + parte | Arte | Prints | Refs a copiar |
|---|---|---|---|---|---|
| R1 | A cor volta | Superfície.revelar · repaint | placa F/IA | `v4/e1_cor_*`, `loop_cor.webp` | Okami (frente de pétalas), Spider-Verse (pincel visível) |
| R2 | Pintar o edifício (cor viva · foto · estilo) | Superfície.revelar, 3 fontes | placa, foto com crédito | `v4/e2_*` | `refs/p01-p05` (então), `refs/n04` (hoje) |
| R3 | Vento | Balanço + Partículas | recortes F | `v4/e3_vento_*` | Ghost of Tsushima: um vento sentido em tudo |
| R4 | Luzes acendem | Luz + Superfície.tingir | pontos N | `v4/e4_luzes_*` | `refs/a04` (Orrery), KCD2 (janelas acesas antes do céu) |
| R5 | Rio e céu | Superfície.fluir + Luz | mapa de fluxo F | `v4/e5_rio_*` | Sea of Thieves (espuma, rampa), fluxo direcional |
| R6 | Destaque | Relevo + Luz | recorte F | `v4/e6_destaque_*` | Pokémon GO (sombra de contacto) |
| R7 | Sai da parede | Relevo (+ Balanço) + Partículas | recorte + placa F | `v4/e7_sai_*` | P-22 a sair do mural, anamórfico (atravessa a moldura) |
| R8 | Construção (depois) | revelar com ordem + andaime | F | `v4/e8_construcao_*` | Snap Lamassu (encaixa e assenta) |
| R9 | Sismo 1755 | Fissura + Relevo + Partículas + som/háptico | máscara H2c | `v4/e9_sismo_*`, `loop_sismo.webp` | `dev05`, `dev06`, `refs/q03`, `refs/q04` |
| R10 | Entardecer | Superfície.tingir + R4 | — | `v4/d2_regra_premium`, `th_entardecer` | Ghost of Yōtei (grade + poucos realces) |
| R11 | Celebrar | Partículas (≤ 4 draws, ≤ 40) | sprites F | `v4/cmp_celebrar_*` | Lumina «Tiles of Portugal» (azulejos viram um a um) |
- Os 17 looks semente encaixam (`wl_colour`→R1 …); a semente nomeia papéis, os botões de aspeto são tokens.

## 2. U-WL-DOCS-2 · a casa certa de cada texto · S · sem Unity
![agora](study/img/v4/ed_kit.jpg)
**Fim:** decisões WL (R1-R14, D1-D10) no ficheiro de decisões; índice sem Timeline; as 4 maneiras em `_media.md`; linhas novas marcadas N.
- Índice: `MediaKitRows.cs:21` «1.2.12», «Timeline» em `WallLifeDocument.cs:10`, «PROPOSED» em `EffectKinds.cs:46`; `_markers.md` diz que «Spotlight» = R6.
- 🔴 **C5** · Timeline ainda no índice (3.1.5 «WallMoment (Timeline)», 6.3 `unityTool`) contra D5. 🟢 o texto passa a «momentos: regra de dados → diretor».
- 🔵 Ao lado: U-MD-ANIMATE-COLOR · S (família Animate tijolo, MD-632; magenta em `ThemeTableImport.cs:127-130`).

## 3. U-WL-ART · a arte do pacote · M · sem Unity
![agora](study/img/v4/e1_cor_premium.jpg)
**Fim:** a arte que as receitas pedem, como registos da Média (`Data/media/*.json` + `Content/Media/`), rascunhos escolhidos por ele numa folha de contacto; nada pago fora das contas que ele tem. Cada tipo de arte = um agente em paralelo, cada um com o seu `READY.json` (método H2-H8 do Lab `hero/`).

### Placas (R1, R2)
- Nano Banana Pro (H6): cor que volta, estilos (óleo, BD), foto de hoje com crédito; registadas pixel a pixel pela homografia (`hero/source/registration.json`).
- Refs: Spider-Verse/Puss in Boots (pincel visível), `refs/p01-p05`.
- 🟢 A placa é a maior alavanca de R1/R2; tons travados na paleta do painel.

### Pacote de luz (R4, R6, R10)
- 4-6 cartões de halo/raio/brilho de janela (Blender ortho, RGBA) + poeira em flipbook; raios = 2-3 cartões aditivos inclinados com ruído, nunca uma passagem de ecrã.
- Refs: `dev01` (raios com poeira, mais claros na orla), `refs/a04`.

### Fogo, fumo, pó (R9, R14)
- Flipbooks do Blender Mantaflow (grátis, já com scripts), em cinzento → remapeados pela paleta no shader (um sim serve azul-cobalto e âmbar); vetores de movimento a meia resolução (metade dos fotogramas); flipbooks CC0 da Unity como marcadores até lá; `Cyanilux/BakeShader` (MIT) para assar o gémeo de código.
- Refs: `dev04` (línguas de fogo, pluma maior), Arcane (fogo à mão a 12 fps), `refs/q05`, `refs/a03` (fumo iluminado por baixo), `dev03` (colunas de fumo).
- 🔴 **D10** · fogo e fumo (R14) entram no pacote antes de 20 Jan. 🟢 Sim, dentro do sismo (U-WL-QUAKE-1); EmberGen só se o print do Blender ficar fraco, e depois da 2.0.

### Camadas, recortes, profundidade (R7, peças, remendos)
- 🟢 Experimentar primeiro **Qwen-Image-Layered** (fal, $0,05/imagem, Apache-2.0): camadas RGBA com o fundo já preenchido → fica no lugar de SAM 3 + remendo Nano Banana se ganhar. Profundidade: Depth Anything V2 **Small** (as outras são NC) ou DA3 depois de ver a licença; recortes BiRefNet (MIT). Juntas re-assentes por cima.
- Refs: `refs/a09` (maqueta de Lisboa em relevo), H3 (palácio em 4 camadas).

### Onda (rascunho)
- Um clip stacked-alpha ≤ 8 s, 720p, sobre a máscara do rio: Blender ou vídeo IA com **1.º = último fotograma = o recorte da parede** (laço sem ping-pong); prompt só do movimento («câmara fixa, os azulejos não mexem»); alfa como cor + matte → stacked; nunca ecrã verde. Bake-off curto antes de usar (os líderes mudaram).
- Refs: `refs/a01` Hokusai (garras de espuma em dois azuis), `refs/q01`.

### Média de referência (C14)
- 🔴 **C14** · as gravuras (Le Bas, folhas de 1755) não são registos nas apps. 🟢 4-6 registos PD com crédito, `when` 1755-1757, `evidence {kind: period_image, sure: low}`: `refs/q01`, `q03`, `q08`, `q09-q11`, `q14`.
- Também: papéis em 6 lugares, recortes Torre + barco, mapa de fluxo, pontos de janela, foto da Torre com crédito, máscara de fendas.

### Arte de IA e fotos (D7)
- 🔴 **D7** · 🟢 permitidas como média offline, rótulo «Reconstrução · IA», revisão histórica item a item, licença comercial; fotos de terceiros só CC0/CC BY com crédito (CC BY-SA nunca, app fechada). Os direitos do painel para derivados de IA: perguntar ao dono.

## 4. U-MD-RECORD-2 · o registo da Média que a parede pede · L · sem Unity (dono: Média)
![agora](study/img/v4/e2_photo_premium.jpg)
**Fim:** o registo Unity tem os campos do Lab que a arte importada e a honestidade precisam; linhas 5.1; verificações 9.2 passivas.
- Campos: `still`, `fallback` (a receita gémea), `make {how, tool, prompt, cost}`, `evidence {kind, sure, how}`, `review` (só Approved sai), `tier`; tipos novos `flipbook`, `clip3d`; `then_now.now` também em `panorama` e `video`.
- Verificações: ficheiro sem registo, sem crédito, a mexer sem gémeo, flipbook > 2048 px, clip > 8 s, 2 vídeos num uso, caixa fora da parede, licença NC/ND/SA, direitos desconhecidos.
- 🔴 **C3** · o registo Unity não tem os campos de honestidade e de pipeline. 🟢 esta ronda, antes de U-WL-ITEM; a Média é dona.
- 🔴 **C2** · dois «onde fica» (`world.match` vs `fits` do Lab vs `patches.world`). 🟢 `world.match` é o único; os acabamentos AS vão para `world.blend {feather_cm, grout, palette, frame0}`; um remendo nomeia um registo, nunca uma caixa.

## 5. U-WL-PLAYERS · o kit toca arte feita fora · L · sem Unity
![agora](study/img/v4/e7_sai_premium.jpg)
**Fim:** cada tipo de arte tem um leitor no kit (parte existente de `Parts`), com o mesmo alvo, deixa, guarda e orçamento, um gémeo em código e um `still`; cada um toca primeiro na demo 1.2.7.
| Leitor (parte) | Toca | Notas |
|---|---|---|
| `particles` + flipbook | atlas `{cols, rows, fps, loop, mv?}` em cartões no plano da parede | fogo, fumo, pó, confetes |
| `video` = painel vivo | stacked-alpha H.264 numa região, orla, juntas por cima | onda, painéis vivos |
| `hinged`/guest = clip | glTF (glTFast) ou VAT, cm, plano z = 0 | queda do telhado H2 (40 nós, sem VAT) |
| `layers` | `layers.json` + RGBA, `depth_cm` | R7, cenas pintadas |
| `agent` = multidão | atlas + `path` da forma (depois de 20 Jan) | gente, barcos, aves |
- 🟢 VAT: o add-on OpenVAT é GPL e o `openvat-unity` não tem licença → o descodificador é nosso, a partir de `fuqunaga/VatBaker` (MIT); só depois do teste no tablet.
- 🟢 Tweens: o movimento vem do kit; LitMotion (MIT) só se faltar (PrimeTween e DOTween não são abertos).
- 🟢 Fogo pintado: gradiente da paleta sobre a densidade, passos de 12 fps; vidros de janela com «interior mapping» (um quad, um atlas) = TRY para R10.

## 6. U-WL-STAGE · os desenhadores na parede · M · sem Unity
![agora](study/img/v4/e4_luzes_premium.jpg)
**Fim:** `Wall/Runtime/WallLife/Templates/` (Surface, Light, Lift, Sway, Particles) chamadores finos do kit, registados no `EffectDirector`; `wall.life` lida; `InView` posto; dados LivingRoom `wall-life.json {looks, uses, moments, budget}` e `places/<id>.json › regions[] (role)`, `› on_wall[]` (à mão até U-WL-EDITOR).
- Degraus do `WorldStackRule` (TimeOfDay · Repaint · Patch · FlatAnimation · Highlight) por `WorldLayers.Seat`; nunca uma ordem própria. Parede inteira a tocar → cada lugar em `WallAnimating`.
- O desenhador Repaint lê `media` + `world.match` + `world.blend`: a foto de hoje, R2 e o remendo do Tempo são um só desenhador (🔵 mesmo degrau, v5).
- 🟢 Não espera pela U-REGION-1 (Marcadores, tablet 20 Jan): usa `WallShape` + `RegionMaskRule`, que já existem; o desenho das formas no Editor vem com eles.
- 🟢 Marcadores: o estado «em destaque» é deles; o aspeto é R6 daqui.

### Papéis das formas (D4)
- 🔴 **D4** · 🟢 céu, rio, árvore, janela, candeeiro, edifício, caminho, figura; uma receita por papel enche a parede; o visitante liga/desliga por papel no Compose. Hoje só `window` (Lab).
- 🔴 **C11** · o portal precisa de porta. 🟢 um só papel `window` com o rótulo «Janela ou porta» (como no Lab).

### Vida de uma zona (C4)
- 🔴 **C4** · o alvo pode ser uma zona, mas 3.2 «Its Media · On the wall» está «later». 🟢 usos da zona em `wall-life.json › uses` (`anchor` = chave da zona); a linha 3.2 entra na U-WL-EDITOR; nenhum campo novo no ficheiro da zona.

## 7. U-WL-PLAY · a parede a tocar a pedido · M · sem Unity
![agora](study/img/v4/e5_rio_premium.jpg)
**Fim:** Cartão › Animate › Wall (md-14) → ▶ → `WallLifePlayer.Fire` → a parede toca com a doca md-29 (cabeça do `TsSheet` + `TsReadAlong` + `TsChip`) → ■ ou ‹ devolvem «como a deixaste» (`PathPage`).
- 🔵 Onde se pede o wow: Card › Animate › Wall → ▶ → doca (MD-255/267, 11 Dez); vida ambiente sem página.
- Navegação: estado da parede, nunca página; o relógio fica no último ato até ⌂.

## 8. U-WL-ITEM · a vida num item da Média · M · sem Unity
![agora](study/img/v4/e2_photo_premium.jpg)
**Fim:** o pintor do item (G-D6: `AnimationOverlay.Painter` nunca preenchido) = o mesmo desenhador numa RT; `animation.preset` = id de receita; R2 foto real + R7 no item Torre; miniaturas = `still`.
- 🔵 Animate no item toca no sítio, rola «Watch it come alive · N» (MD-139/153). 🔵 Simulações 3D = sobreposição na página do 3D (MD-49).

### Então e agora na parede
- Um registo, combinado uma vez (`world.match`), duas formas: **ON** (a peça com a linha de arrastar, Média) e **AS** (a parede vira a foto de hoje dentro da máscara, R2). Três gestos, um motor: o relógio (arrastar para Hoje → todas as AS cruzam), a lupa (Tempo, depois), o varrimento (Surface.revelar com origem em linha).
- Refs: `refs/q07` (mesmo ponto de vista, intacta sobre a arder), Streetmuseum (fantasma a 50 %), `dev07-dev09` (hoje do rio). Ordem por lugar: azulejo c. 1700 → gravura 1755 → foto de hoje do rio.
- 🔴 **C13** · o então e agora ON não tem print (Média §8). 🟢 U-MD-THENNOW-WALL (Média, S) antes de julgar a forma AS; antes de 20 Jan se couber.

## 9. U-WL-QUAKE-1 · 1755 como momento · L · sem Unity
![agora](study/img/v4/e9_sismo_premium.jpg)
**Fim:** «The earthquake» (registo `w:` de 40 s com transcrição, 🔵 MD-633) toca como um momento dentro da moldura de cena (Show me / Just tell me, Reconstrução + Como sabemos, Skip, humor solene, aviso sensível + idade mínima, 3.1.5); partes AS (receitas), ON (gravuras ao lado) e paragens do relógio.
- 🔵 Momentos = ordem com nome de usos em segundos; o nome fica **moments** (Lab D11, índice 6.3).
- 🔵 Tragédia: sem onomatopeias, Playful = nuvens e marcas de tremor; 🟢 háptico em Reduced = 1 pulso.
- 🔴 **D5** · motor. 🟢 dados `{at_s, for_s}` numa regra pura → diretor; Timeline nunca (pacote não instalado).
- 🔴 **C6** · a parte `{use, at_s, for_s}` não mostra uma gravura nem move o relógio. 🟢 `{show: endereço, at_s, for_s}` com endereço = uso (`w:wall/quake`), item (`m:<id>`) ou paragem (`t:<id>`); um id de uso continua válido. O mesmo verbo do Guia (MD-188/189).
- 🟢 A gravura de referência = peça Float pousada ao lado da zona (`group.Lay`), 4-6 s, com crédito e chip «Gravura · 1757 · feita de relatos, exagera a onda» (`sure: low`); toque → a página do item. A parede mostra a nossa versão medida; a peça mostra como a Europa a imaginou.

### A sequência, batida a batida (40 s; tempos reais na voz)
| s | Batida | Na parede | Via | Refs |
|---|---|---|---|---|
| 0-5 | 9h40, missa de Todos-os-Santos: velas acesas nas igrejas, sinos | R4 no Carmo e na Sé + `sfx/time` | AS | `refs/a04`, `q12`, `q13`, `p05` |
| 5-14 | o abalo (3,5-6 min reais): abanão da cópia, fendas pelas juntas, torres inclinam antes de cair, cacos | R9 nível 1 + `quake_rumble` + háptico; queda do telhado H2 (glTF) se o tablet deixar | AS (+ clip) | `dev05`, `dev06`, `q03`, `q04`, H2c |
| 14-18 | o pó assenta num raio de luz: «acabou» | flipbook de pó + cartão de raio âmbar | AS | `dev01`, Quake (Belém) |
| 18-22 | a gente corre para o Terreiro do Paço | gravura de Glama pousada ao lado (multidão em textura depois de 20 Jan) | ON | `q08`, `a08`, `a06` |
| 22-28 | o mar recua e vem a onda (~40 min depois) | painel vivo sobre o rio, barcos a inclinar; sem clip → gravura `q01` + mapa `q14` | AS / ON | `a01`, `q01`, `q14` |
| 28-34 | o fogo das velas: horas de incêndio, fumo iluminado por baixo | R14 flipbook 12 fps + tremura âmbar do `TsLight` + brasas | AS | `dev04`, `q05`, `a03`, `q02` |
| 34-37 | as ruínas | Le Bas pousado ao lado do lugar, parede no último fotograma | ON | `q09`, `q10`, `q11`, `a07` |
| 37-40 | reconstrução e hoje | linha de reconstrução + a foto de hoje cruza no sítio | AS | `n04`, `dev07` |
- Calm/Reduced: 3 fotogramas parados (batidas 0, 6, 7). Uma cena conta sozinha no orçamento; ≤ 1 descodificador.
- 🟢 Verdade: tempos de Santos et al. 2019 e da Wikipedia (`refs.md` §A); onda ~40 min (modelo ~60), fogo das velas.

## 10. U-WL-GUIDE · o que o Guia dispara · S · sem Unity
![agora](study/img/v4/e6_destaque_premium.jpg)
**Fim:** uma porta, `show w:<lugar>/anim/<id>` ou `w:wall/<id>` → `WallLifePlayer.Fire` (deixa `step`), a mesma do ▶; o passo do tour lê `on_wall*` (`GuideScript.cs:88-95`; hoje só `on_wall_time` tem leitor); holofote `Told` → R6; Histórias `onWallWord` → `Fire`.
- 🔵 O Guia mostra, anima e pousa com o mesmo verbo (MD-188/189, DC-211/213). 🔵 A voz ganha sempre (MD-506/527).

## 11. U-AL-COMPOSE-0 · Compose v0 do visitante · M · sem Unity (página do Álbum, motor daqui)
![agora](study/img/v4/cmp_base_premium.jpg)
**Fim:** Item ou postal › Compose → Looks (R1/R2/R10 `visitor`: Original · Cor viva · Entardecer · Pintura · BD) → Vida (R3/R4/R5 por papel) → Peças (recortes com R7 + Azu) → Celebrar (R11, som + vibração) → PNG 1080 × 1920.
- Prints: `v4/cmp_looks_premium`, `cmp_vida_*`, `cmp_celebrar_*`, `th_*`. Refs: Pokémon GO Snapshot (Azu como «photobomb»), Snap Cinderella (brilho dentro da paleta).
- 🔵 Compose do Álbum, último nível, nunca na barra (MD-78, MD-105/114/161); em todos os itens menos 360 (MD-254, MD-263); entra no pacote wow e cede o «Coming soon» (ele, 29 Dez).
- 🔵 Conteúdo decidido (`_4.12` §Álbum, 30 Nov): postal, selfie com Azu, cartão da visita, postal como história, clip de 10 s, desafio do mês.
- 🔴 **D3** · base do postal. 🟢 foto da parede + peças; selfie com Azu opcional; PNG só gravado no aparelho, sem botão de partilhar, até ele decidir.
- 🟢 Base então e agora: o par cortado onde o visitante deixou a pega; o ano e o crédito gravados.
- 🔴 **C10** · um fotograma da tragédia como postal. 🟢 sim, solene: R11 desligado, carimbo «Lisboa · 1 Nov 1755», sem autocolantes.

## 12. U-WL-UNITY-1 · o único fecho em Unity · L
![agora](study/img/v4/loop_sismo.webp)
**Fim:** um dono abre o Unity depois do grupo B: uma compilação, correções, prints de cada ecrã tocado nos 4 looks + a app real; depois revisores de prints em paralelo (sem Unity) por parte da app contra refs e decisões → correções nos donos → testes finais uma vez.
- Antes de 20 Jan, no tablet (fora do domínio, para Base AR): ARCore XR ≥ 6.4.0 (fim do soluço GLES3 + MT); `ARAnchor` na pose da imagem com limiar; várias imagens de referência por painel comprido; `arcoreimg` ≥ 75 + teste em cinzento; ms por receita.

---

## Depois de 20 Jan
### U-WL-PORTAL-1 · a janela que abre para um 360 · M (R12)
- Uma porta/janela da pintura abre (R12: moldura sobe 0,3 cm, luz âmbar no peitoril, pó) e mostra o 360 com paralaxe real; Step in → página 360 Full (`WorldFlyRule`); Step out fecha. Estêncil, 1 equirect 2048 × 1024 ASTC, 1 portal aberto.
- Refs: Portal AR (a porta mostra o outro mundo antes de entrar), TimePortals (então e agora por estação), Notre-Dame HistoPad (época dentro do 360).
- 🔴 **C1** · 360 na parede (MD-216 «janela» vs Média «fica no ecrã» vs `_4.3` D5 «depois»). 🟢 o portal é a peça janela de MD-216 numa região janela/porta (Contentor); o acabamento é R12 (daqui); a Média muda a sua linha quando a ronda chegar.
- 🔴 **C8** · «Portal · Before 1755» no índice duplica o conceito. 🟢 R12 com o lado «então»; o nome sai.
- 🔴 **C9** · o tour 360 da Torre (DGPC, 77 nós) é «só teste». 🟢 ele pergunta à DGPC; até lá, `m_lamp_4` da LivingRoom e um 360 do Blender de uma maqueta com fontes.
- 🔴 **C12** · o «sítio de hoje» (`today.at`) não existe em Unity. 🟢 o portal usa o `spot` do registo; Street View só como 3.º degrau, ao vivo, nunca guardado.
- Seguem: U-MD-360-THENNOW (S, o par segue o relógio; viagem então → agora).

### Outras
- **U-WL-WATER · M** (R13 a água sobe pelo rio com garras de espuma de Hokusai; sem onda 3D realista) · **U-WL-MORE · M** (R3 vento, R8 construção, R10 completo, multidões em sprites cortados do painel ou de figuras 3D assadas, `unity-3d-to-sprite-baker` MIT; aves `nvjob-boids`; 🔵 1 vídeo de vida na parede).
- **U-WL-MOMENTS · M** (6.3 completo). 🔴 **C7** · o zoom de 1755 e «Um dia em 1700» vieram do Tempo sem ronda. 🟢 «A manhã de 1 de Novembro» = viagem pelas horas do zoom, cada paragem com a sua gravura como peça; a régua fica do Tempo. Refs «um dia»: barcos a remar, carroça, lavadeiras cortados do próprio painel, 2-4 fotogramas, só cobalto (Bruegel `a06`, Pentiment).
- **U-WL-EDITOR · M**: 3.3.5/3.1.5 + Add life (3 cliques), Apply by role, 3.2 vida da zona, 5.1 Blend on the wall + «Crop from the wall», 6.3; sai `EffectUse.intensity`; o aspeto nunca se escolhe aqui (1.2.7). Prints `v4/ed_poi.jpg`, `ed_kit.jpg`.
- **U-TIME-LOUPE · M** (a lupa do Tempo sobre o desenhador Repaint) · **U-WL-QUAKE-2 · M** (azulejos a cair em VAT, teste no tablet) · **U-AL-COMPOSE-1 · L** (clip 10 s + Instagram) · **U-MD9b p2 · M** (página Animate, Média) · **o filme 1755** (via 3, 60-90 s, DaVinci Resolve com os mesmos assets) · **U-WL-CLOSE · S**.

## O que o developer faz fora
1. **Nada a comprar antes de 20 Jan** (tem ElevenLabs Creator, Azure Speech F0, Gemini pago, crédito fal, Blender 5.2 + MCPs `blender`, `elevenlabs`, `UnityMCP`), salvo se um print mostrar que é preciso (EmberGen só depois da 2.0).
2. **Escolher** nas folhas de contacto: placas, fogo/fumo, onda, sons. Rascunhos primeiro.
3. **Carregar** Gemini/fal quando pedido; teto de $10/mês por fornecedor.
4. **Fotos do rio** (ferry Cacilhas–Cais do Sodré), uma por zona da demo, para o «hoje».
5. **Perguntar** à DGPC pelo tour da Torre (C9, até 15 Jan) e ao dono do painel pelos derivados de IA (D7); opcional: UMinho pelo modelo do Carmo.
6. **Escolher 2-3 portas/janelas** para portais (10 min).
7. **Opcional:** instalar `rust-blender-mcp` (Apache-2.0, Blender real, tools tipadas) e o Blender MCP oficial quando o líder pedir. O «Blender em Rust» (Sculta) é um modelador CAD sem animação nem simulações: fica de fora; vork precisa de NVIDIA. Chaves só em `.secrets/keys.env`.
8. **Responder** às 🔴: D3, D4, D5, D7, D9, D10, C1-C14.

## Em falta
1. A fonte da página v4 (`walllife_kit/index.html`) não está no disco; só a publicada.
2. `EffectUse.intensity` e 5.1 «New look…» guardam aspeto por parede até à U-WL-EDITOR.
3. O Paço não está no Panorama e a Torre não tem registo: o item Torre depende da U-WL-ART.
4. A página pública de 20 Jan usa a foto do Panorama como câmara na LivingRoom (BOARD): os papéis D4 e as formas vão para essa parede.

### Notas
