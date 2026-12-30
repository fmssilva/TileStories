# Vida da parede · plano do domínio por rondas (v7, 30 Dez)
Estado: maqueta · página de decisão: `wl7/index.html` (rascunho local do líder; o Architect publica)

A casa única do domínio. Fontes (só leitura): o v6 (`arquivo/_wall-life_v6_30dez.md`, com o v5 e o inventário A.1-A.9 em `arquivo/_wall-life_v5_30dez.md`), as pistas do swarm em `study/swarm/` (`refs/refs.md`, `howto.md`, `integration.md`, `web.md`, `github.md`, `pipelines.md`), a crítica (`critic.md`) e a auditoria (`audit.md`), as 7 entradas dele de 30 Dez (`dev_inputs_30dez.md`, mandam sobre o v6) e o estudo «qualquer aparelho» (`../world-container/study/device_agnostic.md`). A página v4 (artefacto 71TTehRu6DV4JnEKy86SEb) fica só como fonte: a página v7 substitui-a. Código relativo a `TileStories/Assets/Framework/`.

**Cores:** 🔵 decidido por ele (id, data) · 🔴 aberto, para ele · 🟢 recomendação (tomada até ele responder; «🟢 líder» = arrumação técnica que o líder tomou, crítica §13). **Corrigir:** em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`.
**Imagens:** `v4/` = `study/img/v4/` (maquetas decididas: o **chão**, não o alvo) · `refs/` = `study/swarm/refs/` (PD/CC, créditos em `refs.md`) · `devNN` = `study/refs_dev_30dez/refNN` (alvo de aspeto, créditos desconhecidos) · `so/` = `study/swarm/refs_study_only/` (🔵 30 Dez: imagens de jogos e filmes **só para estudo**, nunca na app, no Lab, numa página publicada nem como entrada de um gerador; `README.md` + `credits.json`) · `kit` = `TestEvidence/rounds/U-LIFE-KIT-1/recipes_sheet.jpg` (Unity hoje) · `BF-n` = beauty frames por fazer (ronda 3, passo 0).

## Em 10 linhas
1. O kit de receitas já toca em Unity, mas o pico lê-se como tinta fina ao lado das refs (`kit` vs `dev04`, `dev06`). O plano corrige isto primeiro, antes de alargar.
2. **Passo 0 · beauty frames:** um still pintado sobre o recorte real da parede por momento herói (≈ $1, meio dia). Ele escolhe e passam a ser as maquetas decididas desses efeitos (regra 7); o `v4/` fica o chão.
3. **Três momentos heróis** a esse nível antes de 20 Jan: 1755 (sismo + fogo e fumo + onda), entardecer com janelas acesas, então → agora. O resto fica ao nível do kit (🔴 D11).
4. **Código + arte feita fora** (D9): o código assenta nos azulejos e reage; fogo, fumo, onda, camadas e figuras vêm de fora, cada tipo com **um leitor** no kit, um gémeo em código e um `still`.
5. **Barato primeiro** (🔵 30 Dez): cada tipo de média tem a sua escada: gémeo → rascunho barato → folha de contacto na parede → ele escolhe → final só da escolha, ao tamanho do telemóvel.
6. **Regra do aspeto também aqui** (🔵 30 Dez): a maior peça do kit sem argumentos de aspeto; cada valor só no seu token `--ts-mat-life-*`.
7. **Qualquer aparelho** (🔵 30 Dez): Android + iOS, a mesma receita nos dois; GLES3 só porque o Immersal o exige; oclusão opcional; cada receita também lê sobre a foto (sem AR).
8. **Dois fechos Unity** em vez de um: A depois dos leitores e do palco (prints contra os beauty frames + 10 min no tablet), B depois dos clientes; um dono do `Kit/` do princípio ao fim.
9. Rondas sem Unity correm em paralelo por pasta; contrato do registo congelado em texto na primeira ronda, para ninguém esperar.
10. Para ele: 8 decisões agora (D9, D11, BF-1..5, D10, D7, P2, D3, C10) e 2 depois de 20 Jan (D12, P3) + escolher nas folhas; nada a comprar.

## Como funciona
- **Uso = receita × alvo × deixa** (`EffectUse`). Receita = look de `WallLifeLookRule.Parts` (11 partes) com formas `calm/reduced/still`; alvo = `LifeTarget` (parede · zona · forma `WallShape` · lugar · item RT · foto do Compose); deixa = `cue` (found … moment, `EffectKinds.cs:78`) + `when` (o relógio do Tempo). Entrada única `WallLife.Play(recipe, target, cue)`; diretor `EffectDirector` (1 showcase, ≤ 3 loops, guarda 33 ms). 🔵 Um look novo nasce só na biblioteca central (MD-328, 12 Dez).
- **Os 5 níveis do kit:** L1 tokens `--ts-mat-life-*` · L2 5 materiais (Superfície, Balanço, Relevo, Luz pelo `TsLight` modo mundo, Fissura) · L3 superfícies · L4 as 11 partes · L5 receitas. 🔵 Luz = âmbar `#FFB347` (`--ts-mat-life-light`, 30 Dez). 🔵 Tokens iguais em Premium e Playful; a mesma receita nos dois estilos (D8, 29 Dez).
- **Regra do aspeto** (🔵 30 Dez, `__AI_worker.md` §3): clientes, demo 1.2.7 e leitores chamam a receita só com conteúdo (receita, alvo, deixa, média); nenhum `intensity`, cor ou tamanho por uso, lugar ou parede; cada valor uma vez, no seu token. Um valor novo = um token novo em 1.2.7 › Wall life kit.
- **A fasquia** (🔵 29 Dez: cinema e jogos de topo, nunca regiões transparentes e linhas), 5 regras (`refs.md` §0): uma só história de luz (âmbar contra o azul); camadas a velocidades **e profundidades** diferentes; o efeito pertence ao meio (fogo e fumo pintados, a 12 fps); entra, pico, assenta; a verdade tem rótulo.

### Factos que mandam (corrigidos com `device_agnostic.md` §5, §8)
- **Android só GLES3 porque o Immersal 2.3 o exige** (validação com erro; iOS = Metal). A oclusão do ARCore corre em Vulkan desde o plugin 6.1 (o `web.md` §2.1 leu uma linha antiga). Unity 6.6 → GLES 3.1 mínimo. Sem VFX Graph, splats nem compute (razão: Immersal), revisto se o Immersal sair.
- **Uma só receita para Android e iOS** (nada só-Metal). **A oclusão é opcional por aparelho** (só A1/I1/I2, Mid/High): toda a receita fica bem sem ela; pessoas à frente da parede = bónus quando há.
- **Palcos:** AR ao vivo · a foto com «Look around» (giroscópio) · a foto com o dedo. AS e ON leem também sobre a foto (`FlatWallView` já assenta as camadas do mundo); THROUGH e SCREEN não mudam.
- **Orçamento por patamar** (`DeviceTierRule`): o número do tablet é o Mid; Low corre a forma Calm com 1 loop. Cada receita leva um print Low (forma Calm) na aceitação.
- URP sem HDR → sem Bloom, brilho = halos desenhados; 🔵 sem blur (BOARD 29 Dez); sem Alembic, Timeline, Lottie/Rive; 1 descodificador de vídeo por parede; nunca partículas «soft» (fade contra o plano da parede).
- Fora do domínio: LUT da câmara inteira e filtros de cara (v5).

### As 4 maneiras de a média encontrar a parede (`integration.md` §1)
| Maneira | O visitante vê | Dono | Chamada |
|---|---|---|---|
| **ON** · peça na parede | item emoldurado no seu sítio, com comandos | Contentor + página do item | `world.verb` fit · float · pass · over (MD-196, MD-270) |
| **AS** · a parede muda | os azulejos mudam no sítio (cor, foto de hoje, fendas, água); juntas por cima | Vida da parede + remendos do Tempo (mesmo degrau Repaint) | `WallLife.Play` / `EffectUse.media` |
| **THROUGH** · janela | uma porta ou janela da pintura abre para um 360; Step in envolve | Contentor (peça janela, 🔵 MD-216 «360 = janela», `_world-container.md` l.241) + página 360 da Média | `fit` em `w:<lugar>/<região>` |
| **SCREEN** · no telemóvel | página do item, Full, galeria, Animate, Compose | Média (+ Álbum) | `Item.OpenIn(PagePlace.Screen)` |
Transversal: **quando** = o relógio único (`TimeState`, Tempo D2); **por que ordem** = um **momento** (`moments[]`, 6.3).

### Como chega o acabamento: código + arte feita fora
| Via | O quê | Quem |
|---|---|---|
| 1 · código | o que assenta nos azulejos e reage: luz, fluxo, balanço, revelar, fendas, destaque, relevo; é sempre o gémeo | agentes, rondas Unity |
| 2 · feito fora, tocado pelo kit | flipbook, vídeo stacked-alpha, clip glTF/VAT, camadas de profundidade, placas, equirect, sprites, som; cada tipo = um leitor (ronda 5) | agentes com Blender/IA nas contas dele; ele escolhe nas folhas |
| 3 · todo fora | filme linear ou tour 360 = item da Média, no ecrã | ele + agentes |
- **Caminho de um ficheiro feito fora** (`howto.md` §4): `SourceMedia/<wall>/` (mestre + `READY.json`) → conversor `tools/wall_content_build.py` (atlas, ASTC, stacked-alpha, meshopt, Vorbis, hash, c2pa) → `Content/Media/<home>/` + um registo por ficheiro (`Data/media/<home>.json`, com `make`) → Addressables `<wall>-s<n>-<tier>` (DH-16..22). Encaixe: o conversor pré-deforma a placa para unidades da parede (a homografia `H` vive só no `make`), por isso `world.match` fica rígido e único (C2).
- 🔴 **D9** · vias 1 + 2 juntas para quase tudo; via 3 só para o filme do 1755 (depois de 20 Jan). **Julgar em:** `kit` (só via 1 hoje) ao lado de `dev04`, `dev06`, `hero/H2/roofline_fall_end_on_wall.png` (via 2, já feita). 🟢 **Recomendado: vias 1 + 2.** A arte melhor é a maior alavanca.

## As 6 dimensões (o que este plano muda)
| Dimensão | O que muda | Ronda |
|---|---|---|
| Design/kit | correções do pico (tabela da ronda 1); leitores de arte importada; tokens novos (grão, buraco do caco, rampa do entardecer, profundidades das camadas, elevação máxima) só em 1.2.7 › Wall life kit; R12-R14 | 1, 5, 7, 10 |
| Código | `Wall/Runtime/WallLife/Kit/` (+ `Players/`, `Shaders/`) de **um só dono** (ronda 7); `Templates/`; regras puras `MomentRule`, `QuakeRule`; corpo `PanoramaWindowContent` (Contentor, depois) | 5, 6, 7, 10 |
| Editor | nada de keyframes; 1.2.7 tokens; 3.3.5 «+ Add life» + importar com encaixe automático (0); depois 3.1.5, 3.2, 5.1 Blend + Review queue, 6.3 | 11, depois |
| Dados | contrato do registo (`still, fallback, make, evidence, review, tier, kind, role, format, timing, inputRights`, `world.blend`); `wall-life.json {looks, uses, moments, budget}`; `scenes[]`; `regions[].role` (escrito pelos Marcadores ou na fixture) | 2, 4, 6, 10 |
| Definições | **nenhuma chave nova**: `motion.reduce`, `wall.life`, `sound.*`, `media.place`, `media.compare`; os palcos da foto usam as chaves do Contentor (`wall.photo`, `wall.gyro`) | — |
| Navegação | parede a tocar = estado (md-29), não página; janela aberta = estado; Step in = página 360 Full; peça de referência → página do item; Explore › **Moments** (`exp.moments`, índice l.12975) começa um momento | 8, 10, depois |

## Ordem das rondas
§6b: rondas sem Unity em paralelo (cada uma com os seus `Paths:`; nada salvo em `Assets/` enquanto o Unity tem o lock); **o `Kit/` e `Kit/Shaders/` só pela ronda 7** (as outras chamam-no, nunca o editam); dois fechos Unity; revisores de prints em paralelo; testes finais uma vez.
| # | Ronda | Tam. | Unity | Grupo | Até 20 Jan | Depende |
|---|---|---|---|---|---|---|
| 1 | U-LIFE-KIT-1 (plano revisto; fecho 2 não fechou) | L | sim | agora | sim | — |
| 2 | U-WL-DOCS-2 (+ contrato do registo) | S | não | A | sim, primeiro | este doc |
| 3 | U-WL-ART (passo 0 = beauty frames) | M | não | A | sim | D7; registos depois do contrato (2) |
| 4 | U-MD-RECORD-2 (Média) | L | não | A | sim | 2 |
| 5 | U-WL-PLAYERS | L | não | A | sim | 1, 2 |
| 6 | U-WL-STAGE | M | não (prints no fecho A) | A | sim | 1 |
| 7 | U-WL-LOOK · fecho A | L | **sim, só** | A | sim | 1, 5, 6, BF escolhidos |
| 8 | U-WL-PLAY | M | não | B | sim | 6 |
| 9 | U-WL-ITEM (herói então → agora) | M | não | B | sim | 4, 6 |
| 10 | U-WL-QUAKE-1 (herói 1755) | L | não | B | sim | 3, 5, 6, 7, D10 |
| 11 | U-WL-EDITOR-0 | S | não | B | sim | 4, 6 |
| 12 | U-WL-GUIDE | S | não | B | se couber (D11) | 8 |
| 13 | U-AL-COMPOSE-0 | M | não | B | se couber (D11) | 6 |
| 14 | U-WL-UNITY-B · fecho B | L | **sim, só** | — | sim | 8-13 |
- Partilhados (o registo no `EffectDirector`, o `EditorIndex.json`): um só agente no fim de cada grupo.
- Fora do domínio, antes de 20 Jan: **U-AR-PKG · S** (Contentor/Base AR: ARCore ≥ 6.4, bloqueio do Immersal verificado; `device_agnostic.md` §11).

---

## 1. U-LIFE-KIT-1 · o kit de animações na tab App · L · Unity
![agora](../../../TestEvidence/rounds/U-LIFE-KIT-1/recipes_sheet.jpg)
**Faz:** em 1.2.7 › Wall life kit cada receita (menos R8) toca a sério em Unity na parede a correr; cada valor de aspeto num token. Estado real: `Stage: plan`, o fecho 2 não fechou (`rounds/U-LIFE-KIT-1.md` §Close 2); fecha a lista da revisão + a tabela abaixo; depois o `Kit/` passa à ronda 7.
- **Design/kit** 11 partes + tokens · **Código** `Wall/Runtime/WallLife/Kit/` · **Editor** 1.2.7 › Wall life kit · **Dados** fixture `Wall/Dev/WallLifeKit/fixture.json` (G11) · **Definições** — · **Navegação** — (demo).
- **Refs:** `dev04`, `dev06` (a fasquia); `so/g_kcd2_02` (janelas), `so/g_ghost_of_yotei_01` (grade), `so/g_sea_of_thieves_01` (água).
- 🔵 Próximo passo (29 Dez): kit na tab App, efeito a efeito em Unity, antes dos clientes. 🔵 Pacote wow (D1, 29 Dez): realce de lugares e itens, um Compose fixe, simulações sobre lugar, zona ou parede; nada de «paint». Conteúdo (WL-13): R6 na Torre + 2 lugares, R1, R5, R4 no Paço, R7 barco, item Torre com R2, R9 nível 1, Compose v0 (alt. R8).
- 🔵 Entardecer mais escuro (D2, 29 Dez): só a cópia da parede, até −45 %, sombras mais azuis; câmara e UI intactas; a noite completa é uma pintura (média).
- 🔵 Simulação de um dia é daqui (29 Dez) → R10 + R4 por ordem, com as regras `Day`/`DayShow`/`Solar` do Tempo. 🔵 Sons do Lab (`sfx/quake/*`, `sfx/time/*`), novo só quando falta (30 Dez).
- 🟢 Limite (D6): guarda 33 ms, 1 showcase, ≤ 3 loops, flashes ≤ 3/s; os 25 pontos do Publish passam a aviso; vida da parede ≤ 6 ms GPU no Mid (tablet), Low = Calm com 1 loop.

### O que o pico de hoje tem de errado (crítica §3) → lista do fecho
| Receita | Hoje (`kit`) | Correção |
|---|---|---|
| R9 | retângulos cinzentos translúcidos + rabiscos por cima dos azulejos | fendas primeiro pelas juntas, depois pelo vidrado, da máscara H2c; cacos = pedaços amostrados da cópia com **buraco de estuque escuro** (token) e sombra de contacto; nunca um quad cinzento |
| R5 | região toda borrada, juntas a ondular, quadrados de dither | fluxo só dentro da máscara do rio, amplitude de poucos px, `LifeJoints` por cima, orla suave; fluxo direcional (`Scrawk/Tiled-Directional-Flow`, estudo) |
| R7 | barco com halo branco e franja arco-íris; fantasma no buraco | alfa pré-multiplicado + erosão de 1-2 px; buraco tapado por remendo (Qwen-Image-Layered); sombra suave para baixo |
| R10 | multiply malva liso | `Superfície.tingir` ganha **modo rampa** (luminância → 3 paragens: sombras azul-violeta, luzes quentes; amostra 256×1) + queda vertical + R4 |
| R4 | mancha laranja atrás do marcador | a luz lê-se contra a cópia escurecida; brilho dentro das **janelas pintadas** (máscara), não um halo redondo |
| todas | marcadores e etiquetas por cima de cada pico | capturar em `PlaceState.WallAnimating` (`PlaceGroupRule.cs:36`) |
- Provas por receita (revisão G8): luminância das juntas ≤ x % entre fotograma 0 e o pico; sem tinta lisa (dispersão > y no pico); laço sem costura; sombra de contacto em R6/R7; Reduced = 5 fotogramas iguais.

### Catálogo das receitas
Custo **B/M/A** · Arte N nossa · F fora · IA rascunho · **BF** = beauty frame (o alvo; `v4/` = o chão).
| # | Receita | Material + parte | Arte | Custo | Prints (chão) | BF | Refs |
|---|---|---|---|---|---|---|---|
| R1 | A cor volta | Superfície.revelar · repaint | placa F/IA | M | `v4/e1_cor_*`, `loop_cor.webp` | — | Ōkami (`so/g_okami_hd_01`), Spider-Verse |
| R2 | Pintar o edifício (cor viva · foto · estilo) | Superfície.revelar, 3 fontes | placa, foto com crédito | M | `v4/e2_*` | BF-5 | `refs/p01-p05`, `refs/n04`, `dev07` |
| R3 | Vento | Balanço + Partículas | recortes F | B | `v4/e3_vento_*` | — | `so/g_tsushima_03/04` (um vento em tudo) |
| R4 | Luzes acendem | Luz (máscara de janelas) + Superfície.tingir | pontos/máscara N | B | `v4/e4_luzes_*` | BF-4 | `refs/a04`, `so/g_kcd2_01/02` |
| R5 | Rio e céu | Superfície.fluir + Luz | mapa de fluxo F | B | `v4/e5_rio_*` (bom) | — | `so/g_sea_of_thieves_01/02` |
| R6 | Destaque (só o efeito na imagem; o aspeto do lugar é dos Marcadores) | Relevo + Luz | recorte F | B | `v4/e6_destaque_*` | — | Pokémon GO (sombra de contacto) |
| R7 | Sai da parede | Relevo (+ Balanço) + Partículas | camadas + remendo F | M | `v4/e7_sai_*` | — | P-22, anamórfico; `refs/a09` |
| R8 | Construção (depois) | revelar com ordem + andaime | F | M | `v4/e8_construcao_*` | — | Snap Lamassu |
| R9 | Sismo 1755 | Fissura + Relevo + Partículas + som/háptico | máscara H2c, clip glTF H2 | A | `v4/e9_sismo_*` | BF-1 | `dev05`, `dev06`, `refs/q03`, `q04`, `so/g_ac_rogue_1755_01..03` |
| R10 | Entardecer | Superfície.tingir (rampa) + R4 | — (noite inteira = pintura) | B | `v4/d2_regra_premium`, `th_entardecer` | BF-4 | `so/g_ghost_of_yotei_01`, `so/g_kcd2_02` |
| R10+R4 | Um dia (`LifeRecipeRule.cs:69`) | R10 + R4 por ordem | — | M | `kit` linha «day» | — | Pentiment (`so/g_pentiment_02`) |
| R11 | Celebrar | Partículas (≤ 4 draws, ≤ 40) | sprites F | B | `v4/cmp_celebrar_*` | — | Lumina «Tiles of Portugal» |
| R12 | Janela que abre (depois) | Relevo + Luz + Partículas + portal | equirect | A | — (por fazer na ronda do portal) | — | Portal AR, Notre-Dame HistoPad |
| R13 | Água sobe / onda | Superfície.fluir + placa de espuma + Partículas; vídeo = melhoria | placa F, clip IA | A | — | BF-3 | `refs/a01`, `refs/q01`, `so/g_pentiment_01` |
| R14 | Fogo e fumo | flipbook (`depth_cm[]`) + tremura âmbar do `TsLight` + brasas | flipbooks F | A | — | BF-2 | `dev04`, `refs/q05`, `refs/a03`, `so/g_tsushima_01`, `so/g_plague_tale_requiem_01`, `so/f_arcane_01` |
- Os 17 looks semente encaixam (`wl_colour`→R1 …); a semente nomeia papéis, os botões de aspeto são tokens.

## 2. U-WL-DOCS-2 · a casa certa de cada texto + o contrato do registo · S · sem Unity
![agora](study/img/v4/ed_kit.jpg)
**Faz:** (a) o **contrato do registo** em texto (campos e tipos da ronda 4) para ART, RECORD-2 e PLAYERS lerem o mesmo desde o 1.º dia; (b) decisões WL-21+ no ficheiro de decisões (D9-D12, R12-R14, C1-C14, P1-P6, a nota da licença do VAT: OpenVAT GPL só como ferramenta, descodificador nosso a partir de `fuqunaga/VatBaker` MIT); (c) índice: Timeline sai de `EditorIndex.json` l.16969-16970 (3.1.5 `unity`/`unityTool`); «Portal · Before 1755» só existe em `editor_index_audit/A4_planned.md` #73 → sai (C8); (d) as 4 maneiras em `_media.md`.
- Já feito (sai da lista): `MediaKitRows.cs:21` (já 1.2.9), `WallLifeDocument.cs:3` (já «never a Timeline asset»), «PROPOSED» em `EffectKinds.cs` (78e5d847a).
- **Design/kit** — · **Código** — · **Editor** índice 3.1.5, 6.3 · **Dados** contrato (texto) · **Definições** — · **Navegação** —.
- 🟢 líder **C5** · «momentos: regra de dados → diretor» substitui «WallMoment (Timeline)».
- 🔵 Ao lado: U-MD-ANIMATE-COLOR · S (família Animate tijolo, MD-632; magenta em `ThemeTableImport.cs:127-130`).

## 3. U-WL-ART · a arte do pacote · M · sem Unity
![agora](../../_4.2_TileStories_Lab/hero/H2/roofline_fall_end_on_wall.png)
**Faz:** primeiro os beauty frames; depois a arte que as receitas pedem, pela escada barata (`study/swarm/pipelines.md` §1), um agente por tipo em paralelo, cada um com o seu `READY.json` (método H2-H8 do Lab `hero/`). Até ao contrato (ronda 2) escreve só `SourceMedia/` + `READY.json`; registos depois.
- **Design/kit** — (arte, não aspeto) · **Código** scripts em `hero/scripts` · **Editor** — · **Dados** `SourceMedia/`, `Data/media/*.json` + `Content/Media/` (registo com `make`), `hero/COSTS.json` (linha antes de cada chamada paga) · **Definições** — · **Navegação** —.

### Passo 0 · beauty frames (crítica §1) · meio dia, ≈ $1
- Por momento herói, um still pintado sobre o **recorte real da parede** (Nano Banana Pro, ≈ 4 tomas cada), ao nível de `dev04`, dentro do meio (cobalto + âmbar): **BF-1** pico do sismo · **BF-2** fogo + massa de fumo · **BF-3** frente da onda · **BF-4** entardecer com janelas acesas · **BF-5** então → agora a cruzar.
- 🔴 **BF-1..5** · ele escolhe uma toma por momento numa só folha; passam a maquetas decididas dessas receitas. **Julgar em:** a folha `study/img/bf/contact.jpg` (por fazer) ao lado de `dev04`, `dev06`, `v4/e9_sismo_premium`, `v4/e4_luzes_premium`. 🟢 **Recomendado: fazer o passo já, antes das rondas 5 e 10.**

### A escada por tipo (`pipelines.md` §2; preços medidos ou vistos a 30 Dez)
| Tipo | Rascunho | Final (só a escolha) | No telemóvel | Receitas |
|---|---|---|---|---|
| Placas e cor (2.1, 2.2) | Nano Banana 2.1 1K, 4 tomas ($0,034); Pro só se a 2.1 mexer no desenho | upscale SeedVR2 até 2048 ($0,004); juntas re-assentes, paleta travada | 2048 ASTC ≈ 1,9 MB | R1, R2, remendos |
| Camadas (2.3) | Qwen-Image-Layered 1K ($0,05) + Depth Anything V2 **Small** | o mesmo a 2K, 4-8 camadas; buracos → remendo 2.1 | 1 atlas 2048, `layers.json depth_cm` | R7, cenas |
| Recortes (2.4) | SAM 3 ($0,005) ou BiRefNet v2 | à resolução da fonte | no atlas da cena | figuras, barcos, gravuras |
| Painéis vivos (2.5) | Omni 1.2 Flash 360p, 1.º = último fotograma = a parede ($0,14 por toma) | upscale SeedVR2 720p ($0,13) | stacked-alpha H.264 ≤ 720p, ≤ 8 s | R13, cais |
| Fogo, fumo, pó (2.6) | Blender Mantaflow 32 fotogramas ($0) + comparação IA sobre preto ($0,09) | 48-64 fotogramas, 12 fps aos pares, vetores de movimento | 1 atlas 2048, ≤ 64 fotogramas, ≤ 2 camadas | R9, R14 |
| Clips 3D (2.7) | Blender corpo rígido + fratura ($0); 🔵 **rust-blender-mcp** num ativo: o 2.º edifício a cair, cronometrado contra `h2_blender.py` (P5) | ≤ 100 nós glTF; > 100 → VAT (depois do tablet) | ≤ 0,5 MB | R9 nível 1 |
| Objetos 3D (2.8, §3) | biblioteca CC0 primeiro; TRELLIS.2 ($0,05) | **Meshy 7.5** com `add_low_poly` + rig + 1-3 clips (cavalo, boi, figura, estátua, casco de barco a rodar) | 2-15k triângulos, 1 textura 1024, GLB ≤ 1 MB | lift-outs, fontes das multidões |
| Multidões (2.9) | recortes do painel/gravura (2-4 fotogramas, método H3) ou 1 figura Meshy em traço cobalto | 6-10 variantes × andar/correr | 1 atlas 2048, 30-60 quads | 1755, «um dia» |
| Luz (2.13) | Blender ortho 128 px ($0) | 256-512 px | 1 atlas 1024 | R4, R6, R10, raio do pó |
| Som (2.11) | sons do Lab + Freesound CC0; ElevenLabs SFX 5-6 s | o prompt escolhido em comprimento total; −16 LUFS camas | Vorbis | todas |
- Nada de 4K no telemóvel; mestres em `SourceMedia/`. Meshy não serve para edifícios, árvores do azulejo, água, fogo nem multidões.
- 🟢 líder **P1** · vídeo final = upscale do rascunho escolhido (uma nova geração é outra toma); comparar uma vez com a regeneração a 720p no 1.º painel vivo.
- 🔴 **P2** · Meshy: **pelo fal** (crédito que tem, ≈ $1,9 por modelo com rig) ou Meshy Pro um mês (€19). **Julgar em:** `proj_guides/mascote/3d/meshy/` (as mascotes), `_3.7` §11, a lista de modelos (3-5). 🟢 **Recomendado: fal agora; Pro só se passar de 8 modelos.**
- 🔴 **D10** · fogo e fumo (R14) entram antes de 20 Jan, dentro do sismo, e a fonte do flipbook decide-se numa só folha com 3 tomas: (a) flipbook CC0 da Unity remapeado (marcador), (b) Mantaflow posterizado a 3 bandas + 12 fps + filtro de pincel (Kuwahara) por fotograma, (c) laço de fogo pintado por IA sobre o recorte, cortado em flipbook (absorve P6). **Julgar em:** `hero/F1/contact.png` (por fazer) ao lado de `dev04`, `so/f_arcane_01`, `so/g_tsushima_01`, `so/g_plague_tale_requiem_01`, `refs/a03`. 🟢 **Recomendado: sim, antes de 20 Jan; (b) por omissão se empatar (grátis, controlável); EmberGen só depois da 2.0 e se o Blender ficar fraco.**

### Arte de IA e fotos
- 🔴 **D7** · arte de IA permitida como média offline, rótulo «Reconstrução · IA», revisão histórica item a item, licença comercial; fotos de terceiros só CC0/CC BY com crédito (CC BY-SA nunca: app fechada). Os direitos do painel para derivados de IA: perguntar ao dono. **Julgar em:** `v4/e2_art_premium`, `v4/e2_photo_premium`, `hero/H6` (placas IA já feitas). 🟢 **Recomendado: sim, com rótulo e revisão.**
- 🟢 líder **C14** · as gravuras viram 4-6 registos PD com crédito, `when` 1755-1757, `evidence {kind: period_image, sure: low}` (um só tipo; `record` sai): `refs/q01`, `q03`, `q08`, `q09-q11`, `q14`.
- Também: papéis em 6 lugares, recortes Torre + barco, mapa de fluxo, máscara de janelas, foto da Torre com crédito, máscara de fendas, 10-20 figuras do painel para a fuga (ronda 10).

## 4. U-MD-RECORD-2 · o registo da Média que a parede pede · L · sem Unity (dono: Média)
![agora](study/img/v4/e2_photo_premium.jpg)
**Faz:** o registo Unity ganha os campos do contrato (ronda 2); linhas 5.1; verificações 9.2 passivas.
- **Design/kit** — · **Código** `Media/Runtime/Data/*` · **Editor** 5.1 (campos novos só leitura até à ronda 11) · **Dados** `still`, `fallback` (a receita gémea), `make {how, tool, model, prompt, takes, picked, cost}`, `evidence {kind, sure, how}`, `review` (só Approved sai), `tier`, `inputRights`; `kind` + `flipbook`, `clip3d`, `layers`, `sprite`, `sound`; `role` (plate, living, cutout, mask, fire, smoke, debris, crowd, cover, then, now, bed…); `format` por tipo; `timing {at_s, for_s, loop, hold_last, cue}`; `world.blend {feather_cm, grout, palette, frame0}`; `then_now.now` também em `panorama` e `video` · **Definições** — · **Navegação** —.
- Verificações: ficheiro sem registo, sem crédito, a mexer sem gémeo, flipbook > 2048 px, clip > 8 s, 2 vídeos num uso, caixa fora da parede, licença NC/ND/SA, direitos desconhecidos, reconstrução sem «Como sabemos», portal 360 numa região sem papel `window`.
- 🟢 líder **C3** · esta ronda, antes da U-WL-ITEM; a Média é dona.
- 🟢 líder **C2** · `world.match` (3 pares de pontos, rígido) é o único «onde fica»; os acabamentos AS em `world.blend`; a placa em perspetiva chega pré-deformada pelo conversor; um remendo nomeia um registo, nunca uma caixa.

## 5. U-WL-PLAYERS · o kit toca arte feita fora · L · sem Unity
![agora](study/img/v4/e7_sai_premium.jpg)
**Faz:** cada tipo de arte tem um leitor no kit (parte existente de `Parts`), com o mesmo alvo, deixa, guarda e orçamento, um gémeo em código e um `still`; cada um toca primeiro na demo 1.2.7 (prints no fecho A). Código em `Kit/Players/` entregue à ronda 7 para compilar.
| Leitor (parte) | Toca | Notas |
|---|---|---|
| `particles` + flipbook | atlas `{cols, rows, fps, loop, mv?}` em cartões com **`depth_cm[]` por camada** | fogo na pedra (z ≈ 0); pluma de fumo 2-3 cartões a profundidades crescentes (token, limitado pelo token de elevação máxima no exterior); brasas e pó a profundidades misturadas; cartões de raio inclinados para fora da parede |
| `video` = painel vivo | stacked-alpha H.264 numa região, orla, juntas por cima | onda, cais |
| `hinged`/guest = clip | glTF (glTFast) ou VAT, cm, plano z = 0 | queda do telhado H2 (40 nós) |
| `layers` | `layers.json` + RGBA, `depth_cm` | R7, cenas pintadas |
| `agent` = multidão | atlas + `path` da forma | fuga de 1755 (10-20 figuras do painel); gente, barcos, aves depois |
- **Design/kit** leitores = partes do kit, sem argumentos de aspeto; tokens novos de profundidade · **Código** `Wall/Runtime/WallLife/Kit/Players/` · **Editor** demo 1.2.7 · **Dados** lê o contrato (ronda 2) · **Definições** — · **Navegação** —.
- Gémeos: fumo pseudo-volumétrico em esferas (`web.md`); R13 = placa de espuma Hokusai empurrada pela máscara do rio + fluxo + partículas (`howto.md` F4 via 1).
- 🟢 VAT: descodificador nosso a partir de `fuqunaga/VatBaker` (MIT), só depois do teste no tablet. 🟢 Tweens do kit; LitMotion (MIT) só se faltar; `MeatMotion` (tweens que se podem arrastar = percorrer um momento) a estudar. 🟢 Fogo pintado: gradiente da paleta sobre a densidade, passos de 12 fps; «interior mapping» nos vidros = TRY para R10. Estudo: `unity-mesh-fracture` (cacos em runtime), `rigby2d`, Wan-Alpha (MIT, clips com alfa).

## 6. U-WL-STAGE · os desenhadores na parede · M · sem Unity
![agora](study/img/v4/e4_luzes_premium.jpg)
**Faz:** `Wall/Runtime/WallLife/Templates/` (Surface, Light, Lift, Sway, Particles), chamadores finos do kit registados no `EffectDirector`; `wall.life` lida; `InView`, `CardOpen`, `PlantedFrameMs` postos (hoje nunca); dados LivingRoom `wall-life.json {looks, uses, moments, budget}`; `places/<id>.json › on_wall[]` à mão até à ronda 11.
- **Design/kit** — · **Código** `Templates/` · **Editor** — · **Dados** `wall-life.json`; **lê** `regions[].role` (escrito pelos Marcadores na U-REGION-1, ou na fixture da ronda 1) · **Definições** `wall.life`, `motion.reduce` · **Navegação** parede inteira a tocar → cada lugar em `WallAnimating`.
- Degraus do `WorldStackRule` (TimeOfDay · Repaint · Patch · FlatAnimation · Highlight) por `WorldLayers.Seat`. Assentos por parte: repaint/fluxo/brilho = Surface; partículas/agentes/Relevo/cacos = Floating pieces; hinged = Opaque 3D; corpo do portal = Opaque 3D + luz derramada em Floating (kit_lint §14).
- Parede perdida → o diretor pausa e o desenho desvanece com o Contentor (1 s, U-WC2-8d). O desenhador Repaint lê `media` + `world.match` + `world.blend`: foto de hoje, R2 e o remendo do Tempo são um só desenhador (🔵 mesmo degrau, v5). Também desenha sobre a foto (palco sem AR).
- 🟢 Não espera pela U-REGION-1: usa `WallShape` + `RegionMaskRule`, que já existem (os Marcadores sabem: `_markers.md` Ronda 7).
- 🟢 líder **B1** · o aspeto do lugar destacado é dos Marcadores (D7 Spotlight, 🔵 29 Dez); a R6 só junta o efeito na imagem da parede.
- 🟢 líder **D4** · papéis = os do código (`LifeRecipeRule.cs:39`: `window, lamp, river, sky, tree, sail, piece`; `outline` em `LifeShapes.cs:13`) + novos `building, path, figure`; uma receita por papel enche a parede. O visitante não liga papéis no v0 (ronda 13).
- 🟢 líder **C11** · um só papel `window` com o rótulo «Janela ou porta» (o portal precisa de porta).
- 🟢 líder **C4** · usos da zona em `wall-life.json › uses` (`anchor` = chave da zona); nenhum campo novo no ficheiro da zona.

## 7. U-WL-LOOK · fecho A · o dono do `Kit/` · L · Unity, só
![agora](../../../TestEvidence/rounds/U-LIFE-KIT-1/four_looks.jpg)
**Faz:** um dono Unity, do princípio ao fim, de `Kit/` e `Kit/Shaders/`: compila as rondas 5-6, afina receita a receita com prints contra o seu BF, aplica a tabela da ronda 1 aos leitores novos. Acaba com uma folha por receita e leitor (Unity | BF | v4) e ele escolhe.
- **Design/kit** tokens novos (grão da cópia, buraco do caco, rampa, profundidades) · **Código** `Kit/`, `Kit/Shaders/` · **Editor** 1.2.7 · **Dados** fixture · **Definições** — · **Navegação** —.
- **A cópia contra a câmara** (crítica §4): exposição e tom da cópia seguem a estimativa de luz do ARCore/ARKit a cada fotograma (2 uniforms); token de grão igual ao ruído da câmara; orla da cópia com `world.blend.feather_cm`. Um print **«cópia sobre a câmara»** por receita herói (a cópia sobre uma foto do painel tirada no tablet).
- Prints por receita: Premium + Playful × claro + escuro, o print Low (Calm) e o palco da foto (sem AR); as provas G8.
- **Sonda no tablet (10 min, skill `device-session`):** um APK, só o pico mais pesado (cópia da parede + fumo a 2 camadas + 1 vídeo + câmara); acima do orçamento → fumo a 1 camada e vídeo a 540p antes da ronda 10.

## 8. U-WL-PLAY · a parede a tocar a pedido · M · sem Unity
![agora](study/img/v4/e5_rio_premium.jpg)
**Faz:** Cartão › Animate › Wall (md-14) → ▶ → `WallLifePlayer.Fire` → a parede toca com a doca md-29 (cabeça do `TsSheet` + `TsReadAlong` + `TsChip`) → ■ ou ‹ devolvem «como a deixaste».
- **Design/kit** `TsSheet`, `TsReadAlong`, `TsChip` sem argumentos · **Código** `WallLifePlayer` · **Editor** — · **Dados** `uses` · **Definições** `wall.life` · **Navegação** estado da parede (`PathPage`), nunca página; o relógio fica no último ato até ⌂.
- 🔵 Onde se pede o wow: Card › Animate › Wall → ▶ → doca (MD-255/267, 11 Dez); vida ambiente sem página.

## 9. U-WL-ITEM · a vida num item da Média + então → agora · M · sem Unity
![agora](study/img/v4/e2_photo_premium.jpg)
**Faz:** o pintor do item (G-D6: `AnimationOverlay.Painter` nunca preenchido) = o mesmo desenhador numa RT; `animation.preset` = id de receita; R2 foto real + R7 no item Torre; miniaturas = `still`. Herói **então → agora** ao nível do BF-5.
- **Design/kit** — · **Código** `AnimationOverlay`, desenhador Repaint · **Editor** — · **Dados** `world.match`, `then_now` · **Definições** `media.compare` · **Navegação** Card › Animate › Wall «Then & now» + passo do tour.
- 🔵 Animate no item toca no sítio, rola «Watch it come alive · N» (MD-139/153). 🔵 Simulações 3D = sobreposição na página do 3D (MD-49).
- Um registo, combinado uma vez, duas formas: **ON** (a peça com a linha de arrastar, Média) e **AS** (a parede vira a foto de hoje dentro da máscara). Três gestos, um motor: o relógio (arrastar para Hoje → todas as AS cruzam), a lupa do Tempo («Lupa, jogos · L», depois), o varrimento (Superfície.revelar com origem em linha). Refotografia: «fica aqui» (`d_best_seen_from_stand_here`, Contentor).
- **Refs:** `refs/q07`, Streetmuseum (fantasma a 50 %), `dev07-dev09`, `refs/n04`. Ordem por lugar: azulejo c. 1700 → gravura 1755 → foto de hoje.
- 🟢 líder **C13** · U-MD-THENNOW-WALL (Média, S) antes de julgar a forma AS; antes de 20 Jan se couber.

## 10. U-WL-QUAKE-1 · 1755 como momento · L · sem Unity
![agora](study/img/v4/e9_sismo_premium.jpg)
**Faz:** «The earthquake» (registo `w:` de 40 s com transcrição, 🔵 MD-633) toca como um momento dentro da moldura de cena (Show me / Just tell me, Reconstrução + Como sabemos, Skip, humor solene, aviso sensível + idade mínima, 3.1.5): **três atos que se sobrepõem** e ficam (o fumo nunca «acaba»), ao nível dos BF-1..3. Sai com os gémeos em código se a arte se atrasar.
- **Design/kit** receitas R4, R9, R13, R14 sem argumentos · **Código** regras puras `MomentRule` (`{show, at_s, for_s}` → diretor) e `QuakeRule` (abanão, fendas por segundo, fotogramas Calm); a cópia da parede = a foto do painel pelo Contentor; alinhamento com os azulejos em AR só a 20 Jan · **Editor** 3.1.5 › A scene (à mão até depois) · **Dados** `wall-life.json › moments[]`; `scenes[] {told_at, scope, sensitive, min_age, acts[{stop, media, line, calm_still}]}` · **Definições** `motion.reduce`, `sound.*` · **Navegação** o relógio anda com os atos (`TimeState.SetTime`, mover de cena; marcadores e galeria seguem).
- 🔵 Momentos = ordem com nome de usos em segundos; o nome fica **moments** (Lab D11, índice 6.3). 🔵 Tragédia: sem onomatopeias, Playful = nuvens e marcas de tremor; 🟢 háptico em Reduced = 1 pulso.
- 🟢 líder **D5** · dados `{at_s, for_s}` numa regra pura → diretor; Timeline nunca (pacote não instalado).
- 🟢 líder **C6** · a parte é `{show: endereço, at_s, for_s}`, endereço = uso (`w:wall/quake`), item (`m:<id>`) ou paragem do relógio (`t:<id>`); um id de uso continua válido; o mesmo verbo do Guia (MD-188/189).

### A sequência (40 s; tempos reais na voz)
| s | Ato | Na parede | Relógio | Refs |
|---|---|---|---|---|
| 0-16 | **Sismo**: 9h40, missa de Todos-os-Santos, velas e sinos → o abalo, fendas pelas juntas, cacos, o telhado cai → o pó assenta num raio âmbar | R4 no Carmo e na Sé + `sfx/time` → R9 + `quake_rumble` + háptico; clip H2 se o tablet deixar → flipbook de pó + cartão de raio | 1 Nov 1755 · 9h40 | `dev05`, `dev06`, `refs/q03`, `q04`, `a04`, `so/g_ac_rogue_1755_01..03` |
| 14-26 | **Água**: o mar recua, a frente da onda entra, barcos inclinam; a gente foge para o Terreiro do Paço | R13 (gémeo: placa de espuma + fluxo; vídeo = melhoria) + 10-20 figuras do painel num `path` | ~10h20 | `refs/a01`, `q01`, `q14`, `so/g_pentiment_01`, `so/g_kcd2_03` |
| 22-36 | **Fogo**: as velas pegam fogo às igrejas; a massa de fumo cresce, iluminada por baixo, e fica | R14 flipbook 12 fps a camadas de profundidade + tremura âmbar do `TsLight` + brasas | tarde → dias | `dev04`, `refs/q05`, `a03`, `so/g_tsushima_01`, `so/g_plague_tale_requiem_01` |
| 36-40 | **Hoje**: reconstrução, a foto de hoje cruza no sítio | R2 (Repaint) | hoje | `refs/n04`, `dev07` |
| depois | **«Como sabemos»** (coda ou toque no chip) | gravuras como peças Float ao lado da zona (`group.Lay`), 4-6 s cada, crédito + chip «Gravura · 1757 · feita de relatos, exagera a onda» (`sure: low`); toque → página do item | — | `refs/q08`, `q09-q11`, `a07`, `q01` |
- Calm/Reduced: 3 fotogramas parados: as velas, as ruínas debaixo do fumo, hoje. Uma cena conta sozinha no orçamento; ≤ 1 descodificador.
- 🟢 Verdade: tempos de Santos et al. 2019 e da Wikipedia (`refs.md` §A); onda ~40 min depois (modelo ~60), fogo das velas.

## 11. U-WL-EDITOR-0 · o developer põe vida sem JSON · S · sem Unity
![agora](study/img/v4/ed_poi.jpg)
**Faz:** 3.3.5 «+ Add life» = receita (miniatura do `still`) → alvo → deixa → ▶, 3 cliques; **importar** = largar um ficheiro → registo + encaixe automático pela homografia (`hero/source/registration.json`); «Match 3 points» (0.5 Scene view, construído, U-WC2-6) só se o automático falhar. Skill `editor-rows`.
- **Design/kit** linhas do Editor do kit · **Código** `Wall/Editor`, `PoiEditor` · **Editor** 3.3.5 · **Dados** escreve `wall-life.json › uses` e o registo · **Definições** — · **Navegação** —.
- O aspeto nunca se escolhe aqui (1.2.7). O resto vem na U-WL-EDITOR (depois).

## 12. U-WL-GUIDE · o que o Guia dispara · S · sem Unity · se couber
![agora](study/img/v4/e6_destaque_premium.jpg)
**Faz:** uma porta, `show w:<lugar>/anim/<id>`, `w:wall/<id>` ou `w:<lugar>/portal` → `WallLifePlayer.Fire` (deixa `step`), a mesma do ▶; o passo do tour lê `on_wall*` (`GuideScript.cs:88-95`; hoje só `on_wall_time` tem leitor); holofote `Told` → R6; Histórias `onWallWord` → `Fire`; o contexto do Ask leva os nomes das receitas a tocar no lugar à vista.
- **Design/kit** — · **Código** `Guide/.../GuideScript.cs` · **Editor** — · **Dados** `on_wall*` · **Definições** — · **Navegação** o passo do tour.
- 🔵 O Guia mostra, anima e pousa com o mesmo verbo (MD-188/189, DC-211/213). 🔵 A voz ganha sempre (MD-506/527).

## 13. U-AL-COMPOSE-0 · Compose v0 do visitante · M · sem Unity (página do Álbum, motor daqui) · se couber
![agora](study/img/v4/cmp_base_premium.jpg)
**Faz:** Item ou postal › Compose → **Looks** (R1/R2/R10 `visitor`: Original · Cor viva · Entardecer · Pintura · BD; «Cor viva» = a placa R1, não o tingido de código) → **Peças** (recortes com R7, gravuras de referência, Azu) → **Celebrar** (R11, som + vibração) → PNG 1080 × 1920, com a vida congelada no seu melhor fotograma. Sem passo «Vida» nem papéis para o visitante (voltam com o clip de 10 s).
- **Design/kit** passos do kit · **Código** peças = `group.Lay(item, PlacingAids.Compose())`, Stay + Handle, desfazer só aqui (`SnapAidRule.cs:40`); reusa `SessionShare` · **Editor** — · **Dados** `album.compositions[] {base, crop, looks, stickers, text, made_at}` (uma composição = usos por papel, repete-se em qualquer parede) · **Definições** — · **Navegação** página do Álbum (MD-78).
- 🔵 Compose do Álbum, último nível, nunca na barra (MD-78, MD-105/114/161); em todos os itens menos 360 (MD-254, MD-263); entra no pacote wow e cede o «Coming soon» (29 Dez). 🔵 Conteúdo (`_4.12` §Álbum, 30 Nov): postal, selfie com Azu, cartão da visita, postal como história, clip de 10 s, desafio do mês.
- 🔴 **D3** · base do postal: foto da parede + peças; selfie com Azu opcional (câmara da frente → caras desfocadas, privacidade); PNG só gravado no aparelho, sem botão de partilhar. **Julgar em:** `v4/cmp_base_premium`, `v4/cmp_looks_premium`, `v4/cmp_celebrar_premium`. 🟢 **Recomendado: assim, até decidires a partilha.**
- 🟢 Base então e agora: o par cortado onde o visitante deixou a pega; o ano e o crédito gravados.
- 🔴 **C10** · um fotograma da tragédia como postal. **Julgar em:** `v4/e9_sismo_premium` ao lado de `v4/cmp_celebrar_premium`. 🟢 **Recomendado: sim, solene: R11 desligado, carimbo «Lisboa · 1 Nov 1755», sem autocolantes.**

## 14. U-WL-UNITY-B · fecho B · L · Unity, só
![agora](study/img/v4/loop_sismo.webp)
**Faz:** um dono abre o Unity depois do grupo B: uma compilação, correções, prints de cada ecrã tocado nos 4 looks + a app real + o palco da foto; revisores de prints em paralelo (sem Unity) por parte da app contra BF, refs e decisões → correções nos donos → testes finais uma vez.
- No tablet a 20 Jan: `ARAnchor` na pose da imagem com limiar; várias imagens de referência por painel comprido; `arcoreimg` ≥ 75 + teste em cinzento; ms por receita.

---

## O âmbito até 20 Jan
- 🔴 **D11** · três momentos heróis ao nível dos BF (1755; entardecer com janelas acesas; então → agora); o resto do pacote D1 ao nível do kit; Guia (12) e Compose v0 (13) só se couber, atrás do item. Muda o D1 (o Compose estava no pacote). **Julgar em:** `kit` (o kit largo de hoje) ao lado de `dev04` e da folha BF. 🟢 **Recomendado: sim, 3 heróis.** Espalhado por 11 receitas o wow fica fino; 21 dias.

## Depois de 20 Jan
### U-WL-PORTAL-1 · a janela que abre para um 360 · M (R12)
- Depois de 20 Jan porque nenhum dos 3 heróis o pede e o palco (ronda 6) fecha tarde.
- Uma porta/janela da pintura brilha em repouso; toque → «Look through» abre (R12: moldura sobe 0,3 cm, luz âmbar no peitoril, pó) e mostra o 360 com paralaxe; pinça 1,6× = Step in → página 360 Full (`WorldFlyRule`); escolha de época 1700 · 1755 · hoje; Calm = 2 stills, Reduced = corte. Estêncil, 1 equirect 2048 × 1024 ASTC, 1 portal aberto.
- **Refs:** Portal AR, TimePortals, Notre-Dame HistoPad. O lado 1700 = 360 pintado ou recorte do painel num cilindro.
- 🟢 líder **C1** · o portal é a peça janela de 🔵 MD-216 numa região `window` (Contentor, `PanoramaWindowContent`); o acabamento é R12 (daqui); a Média muda a sua linha «360 fica no ecrã» quando a ronda chegar. 🟢 líder **C8** · R12 com o lado «então»; o nome «Portal · Before 1755» sai.
- 🟢 líder **C12** · o portal usa o `spot` do registo; degraus: Street View ao vivo → foto aberta (Commons CC0/CC BY só; Mapillary não) → still. Nunca guardado.
- **C9** · o tour 360 da Torre (DGPC, 77 nós) é «só teste» → ele pergunta à DGPC (fora, 5); até lá `m_lamp_4` da LivingRoom e um 360 do Blender de uma maqueta com fontes. «Então» melhor: Skybox AI ou World Labs Marble, um mês, só se o Blender ficar fraco.
- 🔴 **D12** · «então → agora contínuo» no 360 (pedido dele): (a) **viagem pelo relógio** (`TimeSweepRunner`, o 360 cruza quando o relógio passa) ou (b) **avançar sozinho pelos nós** do tour (`tour_graph.json`). **Julgar em:** `refs/q07`, `dev07`, `dev10` (o mesmo sítio então e agora); prints por fazer na ronda. 🟢 **Recomendado: (a), o mesmo relógio de toda a app; (b) depois, como modo do tour.** Segue U-MD-360-THENNOW (S).

### Outras
- **U-WL-WATER · M** (R13 completo, sem onda 3D realista) · **U-WL-MORE · M** (R3, R8, R10 completo com «sons do ano, camas do dia» do Tempo, multidões em sprites, aves `nvjob-boids`, `unity-3d-to-sprite-baker` MIT; 🔵 1 vídeo de vida na parede).
- **U-WL-MOMENTS · M** (6.3 completo + as experiências do Lab por nome: **E1** «A parede acorda» (chegada), **E2** «A parede ganha vida» (o show, 60-90 s, Quick 45; `wall-show.js`, `show-watch.js`), **E3** «A cidade no tempo» (4 atos c.1700 → 1755 → 1758 → hoje; `wall-acts.js`; 3.1.5 › The scene's acts), **E9** «Uma data na parede» (o momento começa a 1 Nov)). 🟢 líder **C7** · «A manhã de 1 de Novembro» = viagem pelas horas do zoom do Tempo, cada paragem com a sua gravura como peça; a régua fica do Tempo; «um dia em 1700» com barcos, carroça e lavadeiras cortados do painel, 2-4 fotogramas, só cobalto (`refs/a06`, `so/g_pentiment_02`).
- **U-WL-EDITOR · M**: 3.1.5 A scene, 3.2 vida da zona, 3.3.4 › + Make media, 3.3.5 › Plays › «Make media for this use», Apply by role, 5.1 Blend on the wall + «Crop from the wall» + Review queue, 6.3; sai `EffectUse.intensity`. Prints `v4/ed_poi.jpg`, `ed_kit.jpg`.
- **Lupa, jogos · L** (Tempo, sobre o desenhador Repaint) · **U-WL-QUAKE-2 · M** (azulejos a cair em VAT, teste no tablet) · **U-AL-COMPOSE-1 · L** (clip 10 s + Instagram: precisa de um Facebook App ID, `share.instagram_app_id`; gestos MediaPipe depois; «Eu em 1755», a selfie recortada no painel) · **U-MD9b p2 · M** (página Animate, Média) · o mesmo conteúdo sobre **um print do painel** (TRY) · **U-WL-CLOSE · S**.
- **O filme 1755** (via 3, 60-90 s): animática de 10-14 stills → ele aprova → planos Omni 360p → upscale; DaVinci Resolve. 🟢 líder **P4** · 720p ~1,5-2 Mb/s (11-22 MB) num pacote remoto; mestre 1080p em `SourceMedia/`.
- 🔴 **P3** · música do filme: Eleven Music (os termos de autosserviço excluem filme, segundo relatos) ou **uma peça de domínio público numa gravação CC0** (Musopen). **Julgar em:** — (licença). 🟢 **Recomendado: gravação CC0; Eleven Music só em rascunhos.**

## Limites
Tudo o que mexe na parede (parede, zona, região, lugar) e num item da Média, as simulações, o developer a fazê-las e o Compose do visitante (motor). **Não é daqui:** estados e aspeto do lugar destacado (Marcadores D7, U-REGION-1); o ano e a lupa (Tempo); página do item, galeria, página Animate (Média; o domínio dá o motor); pousar no mundo e os palcos sem AR (Contentor, `device_agnostic.md`); o Compose como página (Álbum, MD-78); «A cidade de hoje nos azulejos» (camadas do mapa, forma AS, dono `_4.10`/Geo, U-GEO-1..4, depois de 20 Jan).

## O que o developer faz fora
1. **Nada a comprar antes de 20 Jan.** Contas que tem (🔵 30 Dez): ElevenLabs Creator, Azure Speech F0, Gemini pago, crédito fal, Blender 5.2 + MCPs `blender`, `elevenlabs`, `UnityMCP`. Meshy pelo fal (P2); outra conta só se um print mostrar que faz falta (Skybox/World Labs para «então» 360, depois de 20 Jan).
2. **Custo estimado do pacote:** ≈ $8-12 + ~2.100 créditos ElevenLabs (`pipelines.md` §5): Gemini ≈ $3-6, fal ≈ $7-11. Teto $10/mês por fornecedor: com 5 modelos Meshy o fal pode passar → dividir por dois meses ou subir o teto de janeiro (pergunta-se na altura). Carregar Gemini/fal quando pedido.
3. **Escolher** nas folhas: BF-1..5 primeiro; depois placas, fogo/fumo (D10), onda, modelos, sons. Rascunhos sempre antes.
4. **Fotos do rio** (ferry Cacilhas–Cais do Sodré), uma por zona da demo, para o «hoje»; **uma foto do painel no tablet** para o print «cópia sobre a câmara» (ronda 7).
5. **Perguntar** à DGPC pelo tour da Torre (C9, até 15 Jan) e ao dono do painel pelos derivados de IA (D7); opcional: UMinho pelo modelo do Carmo.
6. **10 min no tablet** no fecho A (sonda de custo); **escolher 2-3 portas/janelas** para portais (10 min, depois).
7. **Ferramentas Blender:** 🔵 `rust-blender-mcp` (Apache-2.0) num só ativo (o 2.º edifício a cair, P5), instalado quando o líder pedir. «Blender em Rust»: **Sculta** = modelador CAD sem animação nem simulações → fora (no máximo esboços de volumes, sem ganho sobre o Blender); **Rust3D** (v0.1.0, modela + anima + render) → rever daqui a 6 meses; vork precisa de NVIDIA. Chaves só em `.secrets/keys.env`.
8. **Responder** às 🔴: D9, D11, BF-1..5, D10, P2, D7, D3, C10; depois de 20 Jan: D12, P3.

## Em falta
1. A fonte da página v4 (`walllife_kit/index.html`) não está no disco; só a publicada.
2. `EffectUse.intensity` e 5.1 «New look…» guardam aspeto por parede até à U-WL-EDITOR (contra a regra do aspeto; sai lá).
3. O Paço não está no Panorama e a Torre não tem registo: o item Torre depende da U-WL-ART.
4. A página pública de 20 Jan usa a foto do Panorama como câmara na LivingRoom (BOARD): os papéis e as formas vão para essa parede.
5. As tiras da crítica (`strips/kit_r5_2`, `kit_r7_2`, `kit_r9_wall_2`, `kit_r10_3`) já não estão no disco; os defeitos leem-se na folha `kit`.
6. Passeio sonoro (E5, `sound-walk.js`) e «Debaixo do rio» (`under-river.js`): construídos só no Lab, sem dono → o Architect nomeia (BOARD B.8).

## Rasto da auditoria e da crítica (onde cada ponto ficou)
- **Crítica:** §1 → ronda 3 passo 0 + coluna BF · §2 → rondas 7 e 14 · §3 → ronda 1 tabela · §4 → ronda 7 · §5 → ronda 10 · §6 → ronda 5 · §7 → ordem das rondas, ronda 2, ronda 6 · §8 → D11 · §9 → D10 · §10 → ronda 11 · §11 → ronda 13 · §12 → ronda 7 · §13 → «🟢 líder» e «O que o developer faz fora» 8.
- **Auditoria A:** A1 fora 1 + ronda 3 · A2 ronda 3 · A3 factos · A4 cada 🔴 · A5 «Como chega» · A6 ronda 4 · A7 U-WL-EDITOR · A8 ronda 11 · A9 ronda 4 · A10-A11 ronda 10 · A12 U-WL-MOMENTS · A13 navegação · A14-A15 ronda 6 · A16 ronda 10 · A17-A19 ronda 13 · A20 U-AL-COMPOSE-1 · A21 ronda 12 · A22 ronda 9 · A23 limites · A24 ronda 1 · A25-A27 ronda 1 · A28 factos · A29 ronda 6 · A30 ronda 7 (luz), factos (oclusão), ronda 5 (elevação, fumo em esferas), ronda 6 (parede perdida), Depois (print do painel, Marble/Skybox) · A31 fora 7 · A32 ronda 5 · A33 portal · A34 em falta 6 · A35 U-AL-COMPOSE-1 · A36 cabeçalho.
- **B:** B1 ronda 6 · B2 cabeçalho · B3 factos · B4 «Como chega» + C2 · B5 D12 · B6 portal · B7 C12 · B8 D4 · B9 ronda 2 · B10 C14 · B11 ronda 10 · B12 ronda 1 · B13 ordem · B14 fora 7 · B15 ronda 6 + `_markers.md`. **C:** C1-C3, C7 ronda 2 · C4 «Como funciona» · C5 B1 · C6 «Lupa, jogos» · C8 BOARD · C9 ficheiro de decisões · C10 cabeçalho · C11 catálogo · C12 `_media.md` + portal.

### Notas
