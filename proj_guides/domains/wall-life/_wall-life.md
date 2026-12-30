# Vida da parede · plano do domínio por rondas (v8, 30 Dez)
Estado: plano · página de decisão = este doc desenhado (`wl7/index.html`, rascunho local do líder; o Architect publica)

A casa única do domínio. Tudo o que ele decidiu e tudo o que ainda decide vive aqui, por rondas e nas 7 dimensões. Os estudos são só fonte e não voltam a ser lidos por ele: `study/swarm/` (refs, howto, integration, web, github, pipelines, sources + auditoria, critic, audit), `study/eras_data.md` + auditoria, `../world-container/study/device_agnostic.md`, e as palavras dele em `study/swarm/dev_inputs_30dez.md` (30 Dez, com a secção 12:00). Histórico: v5 e v6 em `arquivo/`, v7 no git (9f79e0330). Código relativo a `TileStories/Assets/Framework/`.

**Cores:** 🔵 decidido por ele (id, data) · 🔴 aberto, para ele, com as imagens em que se julga · 🟢 recomendação do líder (arrumação técnica, tomada, não perguntada). **Corrigir:** em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`.
**Imagens:** `v4/` = `study/img/v4/` (o chão) · `refs/` = `study/swarm/refs/` (PD/CC) · `devNN` = `study/refs_dev_30dez/refNN` (alvo) · `so/` = `study/swarm/refs_study_only/` (jogos e filmes; só estudo, nunca na app nem numa página publicada) · `kit` = `TestEvidence/rounds/U-LIFE-KIT-1/recipes_sheet.jpg` (Unity hoje) · `H2`…`H7` = `_4.2_TileStories_Lab/hero/` · `tl/` = `_6.5_Panorama_Dev_Wall/time_layer/` · `BF-n` = beauty frames por fazer.
**Ids:** E1-E9 = as experiências do Lab («A parede acorda», «A parede ganha vida», «A cidade no tempo» …); ER1-ER5 = decisões das épocas.

## Em 10 linhas
1. 🔵 **O domínio constrói-se à volta do dia de 1755, completo e cinemático** (30 Dez, 12:00). Começa na vida em 1700, passa pelo sismo, maremoto e incêndio, segue pela reconstrução e acaba em hoje. Leva imagens, vídeo, 3D, simulações, som e háptico. Outras épocas só se houver tempo; 360, panoramas e street view depois.
2. 🔵 **As animações começam já.** São o maior risco e a base de tudo o resto: parede, zonas, lugares, itens, 3D, 360, circuitos, jogos e Compose.
3. 🔵 **O kit tem quatro níveis:** tokens → elementos → componentes → animações/simulações. Sozinhos, os tokens quase não se veem; os elementos e componentes trazem cor, 3D, coisas a sair da parede e emoção.
4. 🔵 **Há dois patamares.** A **pré-visualização** é leve, corre quase sozinha e alimenta o Compose. O **cinemático** são as simulações a sério do dia.
5. 🔵 **Código + arte feita fora** (D9). Cada tipo de arte tem um leitor no kit, um gémeo em código e um `still`.
6. 🔵 **O passo 0 são os beauty frames do dia** (BF-1..5): um still pintado sobre a parede real por ato. Passam a maquetas decididas; o `v4/` fica o chão.
7. 🔵 **Licenças até à tese:** a app é académica, por isso a licença não trava o wow. Cada coisa frágil fica marcada «só académico», com o caminho limpo escrito.
8. 🔵 **Barato primeiro:** gémeo → rascunho → folha na parede → escolha → final ao tamanho do telemóvel. No Meshy, primeiro os modelos grátis dele, depois o fal, sempre prontos a rigar.
9. **Um só dono do `Kit/` em Unity e dois fechos:** A (elementos e componentes contra os BF) e B (o dia inteiro). 🔵 ARCore 6.4 numa ronda S a seguir à U-LIFE-KIT-1. 🔵 Os testes são só no tablet: o código fica pronto para «qualquer aparelho», mas sem as grades agora.
10. **Abertas agora:** ER5 (a ponte no «hoje») e os dados (P6, Q-DH16 com o alargamento, Q-DH19, Q-DH22). **Depois de 20 Jan:** ER1-ER3 (épocas) e D12 (360).

## Como funciona
- **Uso = receita × alvo × deixa** (`EffectUse`).
  - Alvo = `LifeTarget`: parede, zona, forma `WallShape`, lugar, item RT ou foto do Compose.
  - Deixa = `cue` (found … moment, `EffectKinds.cs:78`) + `when` (o relógio do Tempo).
  - Entrada única `WallLife.Play(recipe, target, cue)`; diretor `EffectDirector` (1 showcase, ≤ 3 loops, guarda de 33 ms).
  - 🔵 Um look novo nasce só na biblioteca central (MD-328, 12 Dez).
- **Regra do aspeto** (🔵 30 Dez, `__AI_worker.md` §3). Elementos, componentes, a demo 1.2.7 e os clientes chamam-se só com conteúdo (receita, alvo, deixa, média). Não há `intensity`, cor nem tamanho por uso, lugar ou parede: cada valor vive uma vez, no seu token.
  - 🔵 Os tokens são iguais em Premium e Playful, salvo onde o significado muda (D8, 29 Dez; 30 Dez).
  - 🔵 Luz = âmbar `#FFB347`.
- **A fasquia** (🔵 29 Dez: cinema e jogos de topo, «quase como um filme high end, Avatar ou Pixar»; 🔵 30 Dez: «não ter medo de mexer na parede»). São 5 regras (`refs.md` §0):
  - uma só história de luz;
  - camadas a velocidades e profundidades diferentes;
  - o efeito pertence ao meio (fogo e fumo pintados, a 12 fps);
  - cada efeito entra, chega ao pico e assenta;
  - a verdade tem rótulo.
  - 🔵 **A parede continua a ler-se por baixo** (30 Dez, «pontos de transparência»): o fumo afina nas orlas e a espuma deixa ver os azulejos. Isto é o token `--ts-mat-life-wall-through`, nunca regiões lisas translúcidas.

### Os quatro níveis do kit (🔵 30 Dez, 12:00)
| Nível | O que é | Exemplos | No código (hoje → v8) |
|---|---|---|---|
| **1 · Tokens** | um valor de aspeto, escrito uma vez | âmbar, orla, ritmo, profundidade das camadas, grão da cópia, `wall-through` | `--ts-mat-life-*` (L1) |
| **2 · Elementos** | um material do código **ou** um leitor de arte feita fora, com o seu gémeo | Superfície (revelar, tingir em rampa, fluir), Balanço, Relevo, Luz, Fissura · flipbook, vídeo stacked-alpha, clip glTF/VAT, camadas, multidão, modelo 3D, som | 5 materiais (L2) + `Kit/Players/` (ronda 7) |
| **3 · Componentes** | elementos juntos numa coisa que se reconhece, com duas formas (pré-visualização e cinemático) | candeeiro aceso · cortina ao vento · barco a navegar · gente a fugir · igreja a arder · massa de fumo · frente da onda · telhado a cair · arcada a subir · peixe debaixo do rio | `Parts` (L4) + `Kit/Components/` (ronda 8) |
| **4 · Animações / simulações** | componentes postos numa parede, zona, lugar ou item, com deixa e tempo; um momento põe-nas por ordem | R1-R14 · «a vida em 1700» · «o sismo» · «a reconstrução» | receitas (L5) + `moments[]` |
- As «superfícies» (o antigo L3) deixam de ser um nível: passam a ser o alvo, um parâmetro do uso.
- 🔵 **O kit mostra-se na tab App, elemento a elemento, em Unity** (29 Dez). O 1.2.7 › Wall life kit fica em árvore **Tokens · Elementos · Componentes · Animações**, e cada linha tem ▶ na parede a correr.
  - Isto responde aos dois comentários de 29 Dez: «maquetas com todos os bons tokens/materiais/efeitos» e «as maquetas não mostram o que o Unity faz». As maquetas passam a ser o próprio kit em Unity, mais os beauty frames.

### Dois patamares (🔵 30 Dez, 12:00)
| Patamar | Quando toca | Orçamento | Alimenta |
|---|---|---|---|
| **Pré-visualização** | quase sozinha, com deixas ambiente (`found`, à vista, a hora do relógio) | ≤ 1 loop por zona, sem som ou só a cama baixa; a forma leve de cada componente | a parede viva em repouso; o Compose (o melhor fotograma ou um clip curto) |
| **Cinemático** | num momento: ▶, Guia, Explore › Moments ou uma paragem do relógio | o showcase: todas as camadas, profundidade, som e háptico | o dia de 1755 |
- Não há campo novo: a deixa escolhe a forma do componente (ambiente → `preview`, `moment` → `cinema`). As formas de acessibilidade `calm/reduced/still` não mudam.

### Licenças até à tese (🔵 D7, 30 Dez: «app académica, licença mais folgada»)
- **A regra, escrita uma vez:** até à entrega da tese a app é académica, não comercial. Pode usar fontes de licença frágil, desde que marcadas. Exemplos:
  - fontes CC BY-SA;
  - vídeo sem licença como entrada de fotogrametria, e termos «só uso pessoal»;
  - o nosso modelo da Torre, feito de vídeo do YouTube + fotos CC BY-SA.
  - **A marca:** cada uma leva no registo `inputRights {scope: academic, clean: "<caminho limpo>"}` e, no crédito, «só académico, substituir antes de uso comercial».
- A verificação 9.2 lista estes registos num relatório «a substituir antes de comercial», mas não os bloqueia.
- **Fica fora mesmo assim** (não por licença, mas por razões técnicas): Google Street View, 3D Tiles e Earth Studio não se podem guardar, usar offline, restilizar nem pôr na parede. A arte de IA leva sempre o rótulo «Reconstrução · IA» e a revisão histórica.
- Depois da tese, se o museu quiser a app, corre-se o caminho limpo de cada item marcado.

### Factos que mandam (`device_agnostic.md` §5, §8)
- **Android só GLES3, porque o Immersal 2.3 o exige** (iOS = Metal). A oclusão do ARCore corre em Vulkan desde o plugin 6.1. O Unity 6.6 pede GLES 3.1 no mínimo. Sem VFX Graph, splats nem compute (razão: Immersal).
- 🔵 **Os testes de 25-31 Jan são só no tablet** (30 Dez). O código fica pronto para «qualquer aparelho» (uma receita para Android e iOS, nada só-Metal, oclusão opcional, AS/ON também sobre a foto), mas as grades de fallback ficam para depois. Testes curtos no tablet até 5 Jan; os maiores a 20 Jan.
- O orçamento segue o patamar do aparelho (`DeviceTierRule`): o tablet é o Mid; no Low corre a forma Calm com 1 loop.
- **O peso:** em janeiro vai tudo instalado (DH-19, teto ≤ 150 MB). A arte do dia soma ≈ 45 MB:
  - 6 placas ≈ 15 MB;
  - 6 atlas de flipbook ≈ 11 MB;
  - 4 painéis vivos ≈ 6 MB;
  - máscaras e cópia ≈ 5 MB;
  - 3 modelos ≈ 3 MB;
  - multidão, luz e clip ≈ 3 MB;
  - sons ≈ 3 MB.
  As épocas novas, os 360 e o filme não entram em janeiro.
- URP sem HDR → sem Bloom; o brilho são halos desenhados. 🔵 Sem blur. Sem Alembic, Timeline, Lottie/Rive. 1 descodificador de vídeo por parede. Nunca partículas «soft». Fora: LUT da câmara inteira e filtros de cara.

### As 4 maneiras de a média encontrar a parede
| Maneira | O visitante vê | Dono | Chamada |
|---|---|---|---|
| **ON** · peça na parede | o item emoldurado no seu sítio | Contentor + página do item | `world.verb` fit · float · pass · over (MD-196, MD-270) |
| **AS** · a parede muda | os azulejos mudam no sítio, com as juntas por cima | Vida da parede + remendos do Tempo (degrau Repaint) | `WallLife.Play` / `EffectUse.media` |
| **THROUGH** · janela | uma porta ou janela da pintura abre para um 360 | Contentor (🔵 MD-216 «360 = janela») + página 360 | `fit` em `w:<lugar>/<região>` |
| **SCREEN** · no telemóvel | página do item, Full, galeria, Animate, Compose | Média (+ Álbum) | `Item.OpenIn(PagePlace.Screen)` |

### Como chega o acabamento
- **As três vias:**
  - **via 1 · código:** o que assenta nos azulejos e reage; é sempre o gémeo;
  - **via 2 · feito fora, tocado pelo kit:** flipbook, vídeo, clip, camadas, placas, modelos, sprites, som;
  - **via 3 · todo fora:** o filme de 1755, no ecrã, depois de 20 Jan.
  - 🔵 **D9** (30 Dez): vias 1 + 2 juntas («tokens básicos de código com elementos muito mais wow e vivos vindos de fora»).
- **O caminho de um ficheiro:**
  1. `SourceMedia/<Wall>/<casa>/`: o mestre + `READY.json`.
  2. O conversor `tools/wall_content_build.py`: atlas, ASTC, stacked-alpha, meshopt, Vorbis, hash. A placa sai pré-deformada para unidades da parede, por isso `world.match` fica rígido (C2).
  3. `Content/Media/<casa>/` + um registo por ficheiro.
  4. Addressables `<wall>-s<n>-<tier>`.
- **Fontes de fora** (`sources.md`): uma escada fixa, com um cartão de fonte por ronda (o quê, que anos, onde na parede, peso máximo). Ganha o primeiro degrau que serve o aspeto:
  1. o que já temos;
  2. PD/CC0 (Commons PD-Art, Rijksmuseum, Europeana open);
  3. CC BY (Sketchfab, LiDAR da DGT, OSM);
  4. «só académico» (CC BY-SA, a Torre de teste);
  5. fazer (Blender, cena-base, IA);
  6. pedir (BNP, Arquivo Municipal, Museu de Lisboa, Cidade 3D pré-terramoto, DGPC).
  As gravuras são tingidas a cobalto pelo LUT do conversor (3 paragens, $0), nunca por transferência de estilo neuronal.

## As 7 dimensões (o que este plano muda)
| Dimensão | O que muda | Rondas |
|---|---|---|
| Design/kit | os 4 níveis no 1.2.7; as correções do pico; os elementos de arte de fora; componentes com 2 formas; tokens novos (grão, buraco do caco, rampa, profundidades, `wall-through`, elevação máxima, a luz de hoje), só em 1.2.7 | 1, 7, 8, 10 |
| Código | `Kit/` (+ `Players/`, `Components/`, `Shaders/`) com um só dono (ronda 10); `Templates/`; regras puras `MomentRule`, `QuakeRule`; a regra «uso sem `when`» no validador | 3, 7-10, 12 |
| Editor | o 1.2.7 em árvore de 4 níveis; 3.3.5 «+ Add life» + importar com encaixe automático; depois 3.1.5, 3.2, 5.1 e 6.3 | 1, 16, depois |
| Dados | o contrato do registo (+ `inputRights.scope`); `when` em cada uso; `wall-life.json {looks, uses, moments, budget}`; `scenes[]`; uma só casa por registo; LFS + backup | 3, 4, 6, 11-13 |
| Definições | **nenhuma chave nova**: `motion.reduce`, `wall.life`, `sound.*`, `media.place`, `media.compare` | — |
| Navegação | a parede a tocar é um estado (md-29); o dia = momentos (Explore › Moments, ▶, paragem do relógio); a peça de referência → a página do item | 11-14 |
| **Tempo** (7.ª, d3656dd) | cada uso e registo com `TimeTag` (`when`); o dia move o relógio (c. 1700 → 1 Nov 1755 → 1758 → hoje); a pré-visualização segue a hora; nada de «hoje» num relógio de 1755 | 3, 11-13 |

## Ordem das rondas
- **Como corre (§6b):** as rondas sem Unity correm em paralelo, cada uma com os seus `Paths:`; nada se salva em `Assets/` enquanto o Unity tem o lock.
- O `Kit/` só é tocado pela ronda 10.
- Dois fechos Unity; depois, revisores de prints em paralelo e testes finais uma vez.
- Os ficheiros partilhados (o registo no `EffectDirector`, o `EditorIndex.json`) ficam com um só agente, no fim de cada grupo.
| # | Ronda | Tam. | Unity | Grupo | Até 20 Jan | Depende |
|---|---|---|---|---|---|---|
| 1 | U-LIFE-KIT-1 (o fecho 2 está por fechar) | L | sim | agora | sim | — |
| 2 | U-AR-PKG · ARCore 6.4 + teste no tablet (Contentor) | S | sim + tablet | agora | sim | 1 |
| 3 | U-WL-DOCS-2 · contrato + tempo em cada uso | S | não | A | sim, primeiro | este doc |
| 4 | U-DATA-LFS · backup, LFS, a casa de cada registo (Dados) | S | não | A | sim | P6, Q-DH16 |
| 5 | U-WL-ART-1755 · os BF primeiro, depois a arte do dia | M | não | A | sim | 3 (registos) |
| 6 | U-MD-RECORD-2 (Média) | L | não | A | sim | 3 |
| 7 | U-WL-ELEMENTS · os leitores de arte de fora | L | não | A | sim | 1, 3 |
| 8 | U-WL-COMPONENTS · os componentes com 2 formas | M | não | A | sim | 1, 7 |
| 9 | U-WL-STAGE · os desenhadores na parede | M | não | A | sim | 1 |
| 10 | U-WL-LOOK · fecho A | L | **sim, só** | A | sim | 7, 8, 9, os BF escolhidos |
| 11 | U-WL-DAY-1700 · a vida antes | M | não | B · o dia | sim | 8, 9, 10 |
| 12 | U-WL-QUAKE-1 · sismo, maremoto, incêndio | L | não | B · o dia | sim | 5, 8, 9, 10 |
| 13 | U-WL-REBUILD · da reconstrução a hoje | M | não | B · o dia | sim | 5, 8, 9 |
| 14 | U-WL-PLAY · tocar o dia a pedido | M | não | B | sim | 9 |
| 15 | U-WL-ITEM · vida num item, então → agora | M | não | B | se couber | 6, 9 |
| 16 | U-WL-EDITOR-0 | S | não | B | sim | 6, 9 |
| 17 | U-WL-GUIDE | S | não | B | se couber | 14 |
| 18 | U-WL-UNITY-B · fecho B | L | **sim, só** | — | sim | 11-17 |
- **Se o tempo apertar:** fazem-se 1-14, 16 e 18 (o dia completo); a 15 e a 17 só se couberem. O Compose fica parado (secção própria).

---

## 1. U-LIFE-KIT-1 · o kit na tab App · L · Unity · agora
![agora](../../../TestEvidence/rounds/U-LIFE-KIT-1/recipes_sheet.jpg)
**Faz:** cada receita (menos R8) toca a sério em 1.2.7 › Wall life kit, na parede a correr, e cada valor vive num token.
- **Estado:** `Stage: plan`; o fecho 2 não fechou (`rounds/U-LIFE-KIT-1.md`).
- **Para fechar:** a lista da revisão + a tabela abaixo. Depois passa o `Kit/` à ronda 10.
- **7 dim.:** Design 11 partes + tokens · Código `Kit/` · Editor 1.2.7 · Dados fixture `Wall/Dev/WallLifeKit/fixture.json` (G11) · Definições — · Navegação — · Tempo: a fixture ganha `when` (R9, R13, R14 = 1755; R2 hoje ≥ 2026).
- **Decidido e mantido:**
  - 🔵 Kit na tab App, efeito a efeito em Unity, antes dos clientes; depois agentes em paralelo na parede final (29 Dez).
  - 🔵 Pacote wow D1 (29 Dez): realce de lugares e itens, simulações sobre lugar, zona ou parede; nada de «paint».
  - 🔵 O entardecer pode ser mais escuro (D2, 29 Dez; 30 Dez): só na cópia da parede, até −45 %, com sombras mais azuis. A noite inteira é uma pintura.
  - 🔵 Um dia = R10 + R4, com as regras `Day`/`DayShow`/`Solar` do Tempo.
  - 🔵 Os sons do Lab primeiro.
- 🟢 **Limite (D6):** guarda de 33 ms, 1 showcase, ≤ 3 loops, flashes ≤ 3/s. Os 25 pontos do Publish passam a aviso. ≤ 6 ms GPU no Mid.

### O pico de hoje → a lista do fecho (crítica §3)
| Receita | Hoje (`kit`) | Correção |
|---|---|---|
| R9 | retângulos cinzentos + rabiscos | fendas primeiro pelas juntas, depois pelo vidrado (máscara H2c); cacos amostrados da cópia, com **buraco de estuque escuro** (token) e sombra de contacto |
| R5 | região borrada, juntas a ondular | fluxo só na máscara do rio, poucos px, `LifeJoints` por cima, fluxo direcional |
| R7 | halo branco, franja, fantasma no buraco | alfa pré-multiplicado + erosão de 1-2 px; um remendo no buraco; sombra suave |
| R10 | multiply malva liso | `Superfície.tingir` em **rampa** (sombras azul-violeta, luzes quentes) + queda vertical + R4 |
| R4 | mancha laranja | a luz dentro das **janelas pintadas**, contra a cópia escurecida |
| todas | marcadores por cima dos picos | capturar em `PlaceState.WallAnimating` (`PlaceGroupRule.cs:36`) |
- **Provas por receita (G8):** juntas paradas; nada de tinta lisa; laço sem costura; sombra de contacto em R6/R7; em Reduced, os 5 fotogramas iguais.

### Catálogo das receitas
Custo **B/M/A** · Arte: N nossa · F fora · **BF** = o alvo (o `v4/` é o chão) · Ato = onde entra no dia.
| # | Receita | Componentes | Arte | Custo | Prints (chão) | BF | Ato | Refs |
|---|---|---|---|---|---|---|---|---|
| R1 | A cor volta | revelar | placa F/IA | M | `v4/e1_cor_*` | BF-5 | reconstrução | Ōkami, Spider-Verse |
| R2 | Pintar o edifício (cor · foto · estilo) | revelar, 3 fontes | placa, foto | M | `v4/e2_*` | BF-5 | hoje | `refs/p01-p05`, `n04`, `dev07` |
| R3 | Vento | árvore, cortina, vela, bandeira | recortes F | B | `v4/e3_vento_*` | BF-1 | 1700 | `so/g_tsushima_03/04` |
| R4 | Luzes acendem | janela a acender, candeeiro | máscara N | B | `v4/e4_luzes_*` | BF-1 | 1700, sismo | `refs/a04`, `so/g_kcd2_01/02` |
| R5 | Rio e céu | água a correr, barco a navegar | fluxo F | B | `v4/e5_rio_*` | BF-1 | 1700 | `so/g_sea_of_thieves_01` |
| R6 | Destaque (só o efeito; o aspeto do lugar é dos Marcadores) | relevo + luz | recorte F | B | `v4/e6_destaque_*` | — | todos | Pokémon GO |
| R7 | Sai da parede | camadas, figura, barco | camadas F | M | `v4/e7_sai_*` | — | todos | `refs/a09`, P-22 |
| R8 | Construção | arcada a subir, andaime | F | M | `v4/e8_construcao_*` | BF-5 | reconstrução | `H7/act3_plan_1756`, Snap Lamassu |
| R9 | Sismo | fendas, cacos, telhado a cair | H2c, glTF H2 | A | `v4/e9_sismo_*` | BF-2 | sismo | `dev05`, `dev06`, `refs/q03`, `so/g_ac_rogue_1755_*` |
| R10 | Entardecer | rampa + R4 | — | B | `v4/d2_regra_premium` | BF-1 | 1700 | `so/g_ghost_of_yotei_01` |
| R10+R4 | Um dia (`LifeRecipeRule.cs:69`) | R10 + R4 por ordem | — | M | `kit` «day» | BF-1 | 1700 | `so/g_pentiment_02` |
| R11 | Celebrar | confetes de azulejo | sprites F | B | `v4/cmp_celebrar_*` | — | (Compose) | Lumina |
| R12 | Janela que abre | portal | equirect | A | — | — | depois | Portal AR, HistoPad |
| R13 | Água sobe / onda | frente da onda, espuma, barcos a inclinar | placa + clip | A | — | BF-3 | sismo | `refs/a01`, `q01`, `so/g_pentiment_01` |
| R14 | Fogo e fumo | igreja a arder, massa de fumo, brasas | flipbooks F | A | — | BF-4 | sismo | `dev04`, `refs/q05`, `a03`, `so/f_arcane_01`, `so/g_tsushima_01` |

## 2. U-AR-PKG · ARCore 6.4 · S · Unity + tablet (dono: Contentor/Base AR)
**Faz:** passa AR Foundation, ARCore e ARKit de 6.3.5 para 6.5.x (≥ 6.4 acaba com o soluço da câmara em GLES3 + MT).
- **Verifica:** o bloqueio do Immersal no mapa da LivingRoom e a validação do Immersal. Mantém só GLES3.
- **Prova:** DeviceBuild e um teste curto no tablet.
- **Se o Immersal partir:** a ronda corre num ramo próprio e volta atrás com `git update-ref`.
- 🔵 Sim, numa ronda S logo a seguir à atual, com teste no tablet (30 Dez).
- **7 dim.:** Design — · Código `Packages/manifest.json` · Editor — · Dados — · Definições — · Navegação — · Tempo n/a.

## 3. U-WL-DOCS-2 · o contrato do registo e o tempo em cada uso · S · sem Unity
![agora](study/img/v4/ed_kit.jpg)
**Faz quatro coisas:**
- **(a) O contrato do registo:** os campos e tipos da ronda 6, escritos para as rondas de arte, registo e elementos lerem o mesmo desde o 1.º dia.
- **(b) O tempo em cada uso:**
  - Cada uso e registo leva o `TimeTag` que já existe (`when`). Pode ter anos ou `{axis, era}`, com as chaves das 9 eras da D3 do Tempo (`eras.json`).
  - As «épocas» deste plano são paragens do relógio nessa lista, nunca uma 3.ª lista.
  - Regra nova no validador (`Wall/Editor/WallLifeDocumentRules.cs`): um uso sem `when` dá o aviso «toca em todas as épocas».
  - `always` passa a ser uma forma explícita do `TimeTag`; hoje, lista vazia = sempre.
  - A época escolhe o registo por `Overlaps` (a regra D2 da galeria). Essa regra ainda não existe: nasce na U-TIME-PERIOD do Tempo, e até lá a ronda usa o `WhenFits` do `WallLifePlayer`.
  - Ao atravessar uma paragem, os usos que saem desvanecem pelo diretor.
- **(c)** As decisões WL-21+ no ficheiro de decisões.
- **(d)** Sai do índice a Timeline (`EditorIndex.json` l.16969-16970) e «Portal · Before 1755» (`A4_planned.md` #73).
- **7 dim.:** Design — · Código: a regra nova do validador · Editor índice 3.1.5, 6.3 · Dados: o contrato; `uses[].when`, `records[].when` · Definições — · Navegação — · Tempo: é o assunto da ronda.
- 🟢 **C5** · «momentos: regra de dados → diretor» substitui «WallMoment (Timeline)».
- 🟢 **VAT:** o OpenVAT (GPL) só serve como ferramenta; o descodificador é nosso, a partir de `fuqunaga/VatBaker` (MIT).
- 🔵 Ao lado: U-MD-ANIMATE-COLOR · S (a família Animate em tijolo, MD-632).

## 4. U-DATA-LFS · onde mora cada média · S · sem Unity (dono: Dados, `data-homes.md`)
**Faz:** a dimensão dados de ponta a ponta (🔵 DH-01..15, 14 Dez):
- o backup dos 2,2 GB de `TileStories/SourceMedia/` (hoje é a única cópia), com `tools/wall_content/sources.json` e os hashes;
- as regras LFS da DH-18 (`.glb`, `.gltf`, `.ktx2`, `.webm`, `.m4a`, `Tracking/*.bytes`), antes do 1.º `.glb` da vida da parede;
- uma só raiz `TileStories/SourceMedia/` (sai a raiz vazia do repositório);
- uma só casa para os registos.

**Hoje há 4 versões de onde vive um registo:**
- `_media.md` §101/§106 diz `places/<id>.json › media`;
- o v7 dizia `Data/media/<home>.json`;
- a DH-16 diz `Data/media/places/<id>/m_*.json`;
- no disco estão soltos (`Data/media/m_lamp_*.json`).

🟢 Fica **uma**: a DH-16 (pasta por dono). A ronda move os ficheiros do disco e corrige a linha do `_media.md`. O alargamento a `wall/`, `zones/` e `app/` muda pastas de 3 domínios, por isso é dele (Q-DH16).
| Nível (o dono mais baixo que a usa sozinho) | Exemplos | Registo (git) | Binário (LFS) | Fonte (backup) |
|---|---|---|---|---|
| **App** (2+ paredes) | sons comuns, flipbooks genéricos (fumo, pó, brasas), multidões genéricas | `Apps/AppData/Data/media/` (DH-03: sem `app/`) | `Apps/AppData/Content/Media/app/` (DH-02) | `SourceMedia/AppData/` |
| **Parede** | cópia da parede, máscaras (fendas, rio, janelas), placas do dia, a onda | `Apps/<Wall>/Data/media/wall/` | `…/Content/Media/wall/` | `SourceMedia/<Wall>/wall/` |
| **Zona** | placa da Baixa reconstruída | `…/Data/media/zones/<id>/` | `…/Content/Media/zones/<id>/` | `SourceMedia/<Wall>/zones/<id>/` |
| **Lugar** | Torre: fotos, 360, modelo, recortes | `…/Data/media/places/<id>/` | `…/Content/Media/places/<id>/` | `SourceMedia/<Wall>/places/<id>/{media,model_3d,tour_360,video,audio}/` |
| **Item** | não tem pasta: é um registo na casa do seu dono; os derivados ficam ao lado, com sufixo | | | |
- **O que nunca é pasta:** a época e o momento. Os anos estão no `when`; o momento está em `wall-life.json › moments[]`.
- **Rascunhos:** as tomas vão para `SourceMedia/…/takes/` + `make.takes`, nunca para `Content/`. A arte do Lab (`hero/`, 99 MB no git sem LFS) passa para `SourceMedia/` quando a escolha vai para o Unity.
- **Editor e runtime:**
  - O Editor lê os registos e mostra o `still`.
  - Importar = largar o ficheiro → `SourceMedia/` → conversor → `Content/` + registo.
  - O runtime nunca lê um caminho: pede o id ao Addressables (DH-09).
- **Servidor:** em janeiro vai tudo instalado. Depois da PUB, `essential` fica instalado e `full`, `showcase` e as vozes descarregam-se por parede (R2, `wall_manifest.json`). Na vida da parede:
  - receitas e gémeos: no código;
  - máscaras e cópia: `essential`;
  - flipbooks, painéis e camadas do dia: `full`;
  - o filme e os 360: `showcase`.
- **7 dim.:** Design — · Código `tools/wall_sources.py`, `.gitattributes` · Editor: «Pastas do lugar» abre as 3 árvores · Dados: é o assunto · Definições — · Navegação — · Tempo: o `when` vive no registo, nunca na pasta.

**Decisões abertas:**
- 🔴 **P6** · Backup das fontes (a única cópia) para o disco na nuvem dele, com `rclone sync` depois de cada fonte nova. **Julgar em:** — (não há imagem: é o destino). 🟢 **Recomendado: sim, já.**
- 🔴 **Q-DH16** · A mesma pasta por dono nas 3 árvores (dados, binários, fontes): `places/<id>/`, alargada a `wall/`, `zones/<id>/` e app. Uma pasta física única não dá: o Unity importaria ~1 GB de fontes. **Julgar em:** a tabela acima. 🟢 **Recomendado: sim, com o alargamento.**
- 🔴 **Q-DH19** · O que vai dentro da app: código, dados de todas as paredes e o tier `essential` (≤ 60 MB). O que se descarrega por parede: `full` + `showcase` + vozes. Os testes de janeiro levam tudo instalado (≈ 45 MB do dia, ver «Factos»). **Julgar em:** a linha «Servidor». 🟢 **Recomendado: assim.**
- 🔴 **Q-DH22** · O servidor da média é o Cloudflare R2: grátis até 10 GB, sem pagar o tráfego de download, o mesmo para Android e iOS. **Julgar em:** — (custo). 🟢 **Recomendado: R2, depois da PUB.**

## 5. U-WL-ART-1755 · os beauty frames e a arte do dia · M · sem Unity
![agora](../../_4.2_TileStories_Lab/hero/H2/roofline_fall_end_on_wall.png)
**Faz:** primeiro os BF; depois a arte do dia pela escada barata (`pipelines.md` §1-§2), um agente por tipo, cada um com o seu `READY.json`. Até haver contrato (ronda 3) escreve só `SourceMedia/` + `READY.json`.
- **7 dim.:** Design — (arte) · Código scripts em `hero/scripts` · Editor — · Dados: `SourceMedia/`; registos com `make`, `evidence`, `inputRights`, `when`; `hero/COSTS.json` antes de cada chamada paga · Definições — · Navegação — · Tempo: cada registo nasce com o seu `when` (1700, 1755, 1758, hoje).

### Passo 0 · os beauty frames do dia (🔵 BF-1..5, 30 Dez: «começar pelo dia do sismo e tsunami e implementar tudo bem»)
Um still pintado sobre o **recorte real da parede** por ato, com o Nano Banana Pro e ≈ 4 tomas cada (≈ $1 ao todo). Ele escolhe numa folha (`study/img/bf/contact.jpg`) e a escolha passa a maqueta decidida.
- **BF-1** · a vida em 1700 ao entardecer: janelas e candeeiros acesos, barcos, gente, cortinas ao vento.
- **BF-2** · o pico do sismo.
- **BF-3** · a frente da onda.
- **BF-4** · a igreja a arder + a massa de fumo.
- **BF-5** · a reconstrução a subir → hoje.
- Refs ao lado: `dev04`, `dev06`, `v4/e9_sismo_premium`, `v4/e4_luzes_premium`, `H7/act3_plan_1756`.

### A escada por tipo (preços de 30 Dez)
| Tipo | Rascunho | Final (só a escolha) | No telemóvel | Componentes |
|---|---|---|---|---|
| Placas e cor | Nano Banana 2.1 1K, 4 tomas ($0,034) | upscale SeedVR2 2048 ($0,004) | 2048 ASTC ≈ 1,9 MB | parede em 1700, reconstrução, remendos |
| Camadas | Qwen-Image-Layered 1K ($0,05) + Depth Anything V2 Small | 2K, 4-8 camadas | 1 atlas 2048, `depth_cm` | sai da parede |
| Recortes | SAM 3 ($0,005) / BiRefNet | à resolução da fonte | no atlas da cena | gente e barcos do painel, gravuras |
| Painéis vivos | Omni Flash 360p, 1.º = último fotograma ($0,14) | upscale 720p ($0,13) | stacked-alpha ≤ 720p, ≤ 8 s | onda, cais |
| Fogo, fumo, pó | Blender Mantaflow ($0) + IA sobre preto ($0,09) | 64 fotogramas, 12 fps aos pares, vetores de movimento | 1 atlas 2048 | igreja a arder, massa de fumo, pó |
| Clips 3D | Blender, corpo rígido + fratura ($0); 🔵 `rust-blender-mcp` num ativo (o 2.º edifício a cair) | glTF ≤ 100 nós; VAT só depois do tablet | ≤ 0,5 MB | telhado a cair |
| Modelos 3D | biblioteca CC0 → **Meshy grátis dele** → fal (TRELLIS.2 $0,05 em rascunho; Meshy 7.5 ≈ $1,9 com rig) | `add_low_poly`, rig, 1-3 clips | 2-15k triângulos, 1 textura 1024, ≤ 1 MB | o cavalo da estátua, carroça, figuras, casco de barco |
| Multidões | recortes do painel (2-4 fotogramas, H3) ou 1 figura Meshy em traço cobalto | 6-10 variantes × andar/correr | 1 atlas, 30-60 figuras | gente a andar ou a fugir |
| Luz | Blender ortho ($0) | 256-512 px | 1 atlas 1024 | janela, candeeiro, raio do pó |
| Som | sons do Lab + CC0; ElevenLabs 5-6 s | o prompt escolhido em comprimento total | Vorbis | sinos, abalo, mar, fogo, obra |

**Decidido nesta ronda:**
- 🔵 **P2** (30 Dez): o Meshy começa pelos modelos grátis mensais dele, e só depois vai pelo fal.
  - Os modelos fazem-se **prontos a rigar**, com braços e pernas afastados do corpo (pose em T ou A). Foi o erro das mascotes.
  - O Meshy nunca serve para edifícios, árvores do azulejo, água, fogo ou multidões.
- 🔵 **D10** (30 Dez): o fogo e o fumo entram já, dentro do sismo. A fonte escolhe-se numa folha com 3 tomas (`hero/F1/contact.png`):
  - (a) flipbook CC0 remapeado;
  - (b) Mantaflow posterizado + 12 fps + pincel;
  - (c) laço de fogo pintado por IA.
  - A recomendação de partida é (b). EmberGen só depois da 2.0.
- 🟢 **P1** · O vídeo final é o upscale do rascunho escolhido. Compara-se uma vez com a regeneração a 720p.
- 🟢 **C14** · As gravuras viram 4-6 registos PD, com `when` 1755-1757 e `evidence {kind: period_image, sure: low}` (`refs/q01`, `q03`, `q08`, `q09-q11`, `q14`). Ao lado vai a ciência, com `evidence {kind: study, sure: high}`: Baptista et al. 2019 (*JMSE* 7:208) e 2022 (*Geosciences* 12:286), com a linha de inundação e as horas de chegada da onda.
- **Também a fazer:**
  - papéis em 6 lugares e a máscara de janelas;
  - recortes da Torre e do barco;
  - o mapa de fluxo e a máscara de fendas;
  - 10-20 figuras do painel;
  - o plano de 1756 (PD) e a estátua de 1775 (`H7/act3_*`).

## 6. U-MD-RECORD-2 · o registo da Média que a parede pede · L · sem Unity (dono: Média)
![agora](study/img/v4/e2_photo_premium.jpg)
**Faz:** o registo Unity ganha os campos do contrato, as linhas 5.1 e as verificações 9.2 passivas.
- **7 dim.:** Design — · Código `Media/Runtime/Data/*` · Editor 5.1 (os campos novos só leitura até à ronda 16) · Dados: os campos abaixo · Definições — · Navegação — · Tempo: `when` (TimeTag, MD-348) é o único campo de anos; não há `years`.
- **Campos novos:**
  - origem e prova: `still`, `fallback` (a receita gémea), `make {how, tool, model, prompt, takes, picked, cost}`, `evidence {kind, sure, how}`, `review` (só Approved sai), `tier`, `inputRights {scope: academic|commercial, clean}`;
  - forma: `kind` + `flipbook`, `clip3d`, `layers`, `sprite`, `sound`, `model`; `role`; `format`; `timing {at_s, for_s, loop, hold_last, cue}`;
  - na parede: `world.blend {feather_cm, grout, palette, frame0}`; `then_now.now` também em `panorama` e `video`.
- **Verificações** (avisam, nunca bloqueiam):
  - ficheiro sem registo; registo sem crédito; coisa a mexer sem gémeo;
  - flipbook > 2048 px; clip > 8 s; 2 vídeos num uso; caixa fora da parede;
  - reconstrução sem «Como sabemos»; portal numa região sem `window`;
  - uso ou registo sem `when`;
  - `scope: academic` → entra no relatório «a substituir antes de comercial».
- 🟢 **C3** · Esta ronda vem antes de qualquer cliente; a Média é dona.
- 🟢 **C2** · `world.match` (rígido) é o único «onde fica»; os acabamentos AS vão em `world.blend`; um remendo nomeia um registo.

## 7. U-WL-ELEMENTS · nível 2: cada arte de fora tem um leitor · L · sem Unity
![agora](study/img/v4/e7_sai_premium.jpg)
**Faz:** um leitor por tipo de arte. Todos têm o mesmo alvo, deixa, guarda e orçamento, um gémeo em código e um `still`. Cada um toca primeiro na demo 1.2.7 › Elementos (os prints vêm no fecho A).
| Elemento (leitor) | Toca | Notas |
|---|---|---|
| flipbook | atlas `{cols, rows, fps, loop, mv?}` em cartões com **`depth_cm[]`** | fogo na pedra (z ≈ 0); fumo em 2-3 cartões a 2 / 6 / 12 cm (token, limitado pela elevação máxima); brasas e pó a profundidades misturadas; raios inclinados |
| vídeo (painel vivo) | stacked-alpha H.264 numa região, com orla e juntas por cima | onda, cais |
| clip | glTF (glTFast) ou VAT, em cm | telhado a cair (H2, 40 nós) |
| camadas | `layers.json` + RGBA, `depth_cm` (também negativos: «atrás») | sai da parede, cenas pintadas |
| multidão | atlas + `path` da forma | gente a fugir (10-20 figuras do painel) |
| modelo 3D | GLB com rig e 1-3 clips, iluminado pela luz do kit, com material de vidrado | o cavalo da estátua, carroça, casco de barco |
| som | Vorbis por componente; cama por época | sinos, abalo, mar, fogo |
- **7 dim.:** Design: os elementos não levam argumentos de aspeto; tokens de profundidade · Código `Kit/Players/` · Editor 1.2.7 › Elementos · Dados: lê o contrato · Definições `sound.*`, `motion.reduce` · Navegação — · Tempo: cada elemento toca o registo cujo `when` cabe no relógio.
- **Gémeos:** o fumo é pseudo-volumétrico, em esferas. O R13 é a placa de espuma Hokusai empurrada pela máscara do rio + fluxo + partículas.
- 🟢 **VAT:** descodificador nosso, só depois do teste no tablet.
- 🟢 **Tweens:** os do kit; LitMotion (MIT) só se faltarem. `MeatMotion` (arrastar um momento) a estudar.
- 🟢 **Vidros com «interior mapping»:** a experimentar para R10.
- **Para estudo:** `unity-mesh-fracture`, `rigby2d`, Wan-Alpha (MIT).

## 8. U-WL-COMPONENTS · nível 3: coisas que se reconhecem, em 2 formas · M · sem Unity
![agora](study/img/v4/e3_vento_premium.jpg)
**Faz:** os componentes do dia, como dados do kit em `Kit/Components/` (um ficheiro por componente: elementos + papéis + tokens).
- **Formas de cada componente:** `preview` (leve, corre quase sozinha) e `cinema` (completa, com som, háptico e profundidade), mais `calm/reduced/still`.
- Cada um toca na demo 1.2.7 › Componentes.
- **Os componentes do dia:**
  - 1700: candeeiro aceso · janela a acender · cortina ao vento · árvore ao vento · bandeira · barco a navegar · gente a andar · peixe debaixo do rio (Fun);
  - sismo: fendas · cacos · telhado a cair · pó num raio;
  - água: frente da onda · barcos a inclinar · gente a fugir;
  - fogo: igreja a arder · massa de fumo · brasas;
  - reconstrução: a grelha de 1756 a desenhar-se · arcada a subir · andaime · a estátua chega (cavalo Meshy).
- **7 dim.:** Design: componente = elementos + tokens, sem argumentos · Código `Kit/Components/`, `WallLifeLookRule.Parts` · Editor 1.2.7 › Componentes · Dados `Kit/Components/*.json` (são do kit, nunca por parede) · Definições `motion.reduce` · Navegação — · Tempo: a forma `preview` segue a hora do relógio (velas acesas à noite).

## 9. U-WL-STAGE · os desenhadores na parede · M · sem Unity
![agora](study/img/v4/e4_luzes_premium.jpg)
**Faz:** `Wall/Runtime/WallLife/Templates/` (Surface, Light, Lift, Sway, Particles, Model): chamadores finos do kit, registados no `EffectDirector`. Também:
- lê `wall.life`;
- põe `InView`, `CardOpen` e `PlantedFrameMs`;
- dados da LivingRoom: `wall-life.json {looks, uses, moments, budget}`;
- `on_wall[]` escrito à mão até à ronda 16.
- **7 dim.:** Design — · Código `Templates/` · Editor — · Dados: `wall-life.json`; **lê** `regions[].role` (escrito pelos Marcadores na U-REGION-1, ou na fixture) · Definições `wall.life`, `motion.reduce` · Navegação: parede a tocar → cada lugar em `WallAnimating` · Tempo: os usos ambiente têm `when`.
- **Onde assenta cada coisa** (degraus do `WorldStackRule`, por `WorldLayers.Seat`):
  - repaint, fluxo, brilho → Surface;
  - partículas, agentes, Relevo, cacos → Floating;
  - clip e modelo → Opaque 3D;
  - portal → Opaque 3D + luz em Floating.
- **Parede perdida:** o diretor pausa e o desenho desvanece com o Contentor (1 s).
- **O Repaint é um só desenhador** para a foto de hoje, o R2 e o remendo do Tempo (🔵 v5). Também desenha sobre a foto (palco sem AR).
- 🟢 Não espera pela U-REGION-1: usa `WallShape` + `RegionMaskRule`.
- 🟢 **B1** · O aspeto do lugar destacado é dos Marcadores (D7 Spotlight, 🔵 29 Dez); a R6 só junta o efeito.
- 🟢 **D4** · Os papéis são os do código (`window, lamp, river, sky, tree, sail, piece`, `outline`) + `building, path, figure`.
- 🟢 **C11** · Um só papel `window`, com o rótulo «Janela ou porta».
- 🟢 **C4** · Os usos da zona vão em `wall-life.json › uses` (`anchor` = a zona).

## 10. U-WL-LOOK · fecho A · o dono do `Kit/` · L · Unity, só
![agora](../../../TestEvidence/rounds/U-LIFE-KIT-1/four_looks.jpg)
**Faz:** um só dono Unity de `Kit/`, `Kit/Players/`, `Kit/Components/` e `Kit/Shaders/`, do princípio ao fim. Compila as rondas 7-9 e afina elemento a elemento e componente a componente contra o seu BF. Acaba com uma folha por componente (Unity | BF | v4), e ele escolhe.
- **A cópia contra a câmara:**
  - a exposição e o tom seguem a luz estimada pelo ARCore;
  - o grão é igual ao da câmara;
  - a orla usa `feather_cm`;
  - há um print «cópia sobre a câmara» por ato, numa foto do painel tirada no tablet.
- **Prints:** Premium + Playful × claro + escuro, Low (Calm), o palco da foto e as duas formas (preview e cinema), mais as provas G8.
- **Tablet:** testes curtos até 5 Jan, com o pico mais pesado (cópia + fumo a 2 camadas + 1 vídeo + câmara). Se passar do orçamento: fumo a 1 camada e vídeo a 540p, antes do grupo B.
- **7 dim.:** Design: tokens novos · Código `Kit/**` · Editor 1.2.7 · Dados: fixture · Definições — · Navegação — · Tempo: a fixture toca 1700, 1755 e hoje.

---

## O dia de 1755 (grupo B)
🔵 30 Dez: o dia completo, cinemático, com todos os critérios wow; as outras épocas ficam para depois. É o E3 «A cidade no tempo» do Lab (4 atos: c.1700 → 1755 → 1758 → hoje, `wall-acts.js`), agora feito a sério no Unity.
- **A cena:** `scenes[] {told_at, scope, sensitive, min_age, acts[{stop, media, line, calm_still}]}` encadeia 4 momentos.
- **A moldura:** Show me / Just tell me, Reconstrução + Como sabemos, Skip, humor solene, aviso sensível + idade mínima (3.1.5).
- **O relógio** anda com os atos (`TimeState.SetTime`), e os marcadores e a galeria seguem-no.
- **Como se escolhe a época:** o E9 «Uma data na parede» é a porta (o momento começa a 1 Nov).
- **Decidido:**
  - 🔵 Momentos = uma ordem, com nome, de usos em segundos. O nome é **moments** (Lab D11, índice 6.3).
  - 🟢 **D5** · `{at_s, for_s}` numa regra pura → diretor; Timeline nunca.
  - 🟢 **C6** · Cada parte é `{show: endereço, at_s, for_s}`. O endereço é um uso (`w:wall/quake`), um item (`m:<id>`) ou uma paragem (`t:<id>`): o mesmo verbo do Guia (MD-188/189).

### Profundidade no dia (🔵 30 Dez: «brincar com o rio, barcos e tsunami, peixes debaixo de água»)
Cinco assentos, todos pela porta `WorldLayers.Seat`, cada um com o seu `when`:
- **À frente:** fumo, brasas, espuma ao pé, dentro do token de elevação.
- **Em baixo:** apontar abaixo da linha do rio abre a água, com peixes, a quilha do barco da época e destroços depois da onda. Vem da porta do Lab `under-river.js`; 🟢 o dono passa a ser este domínio.
- **Atrás:** a região `river` abre como janela e a onda vem do mar alto, com paralaxe. Também as naus de 1700 a −0,5 m. Precisa do estêncil do portal.
- **Para lá das pontas:** o oceano a oeste. Precisa de uma faixa `edge_west` no `tl/` (dono: Tempo).
- **À volta:** atrás do visitante ficam Almada, Caparica e o Cristo Rei (1959). Só como 360 no ecrã, nunca pintado sobre a sala (regra de segurança). O dono é o Contentor/360.
- 🟢 **ER4 (do líder)** · Antes de 20 Jan entram «à frente» e «em baixo» (este já está feito no Lab e é barato). «Atrás» é o primeiro depois de 20 Jan, ou antes se o estêncil couber; as pontas e «à volta» vêm depois. Imagens: `tl/preview_wall_by_year.jpg`, `refs/a01_hokusai_great_wave.jpg`, `refs/n01_aerial_belem.jpg`, `dev04`.

## 11. U-WL-DAY-1700 · a vida antes · M · sem Unity
![agora](study/img/v4/e5_rio_premium.jpg)
**Faz:** o 1.º ato, ao nível do BF-1: «Um dia em 1700».
- **Na parede:**
  - a luz R10+R4, do dia para a noite;
  - janelas e candeeiros, cortinas e árvores ao vento;
  - barcos no rio e gente do painel a andar (recortes de 2-4 fotogramas, só cobalto);
  - a Ribeira das Naus, com um navio a descer à água;
  - a Ópera do Tejo acesa (estreia a 31 Mar 1755).
- **Fora de um momento:** o mesmo conjunto corre em **pré-visualização** sempre que a parede está à vista e o relógio está entre 1700 e 1755.
- **7 dim.:** Design: componentes do dia, sem argumentos · Código: `TimeTag` `always` explícito (ronda 3) · Editor 3.1.5 (à mão até depois) · Dados `moments[]` «A vida em 1700», `uses[]` ambiente · Definições `wall.life`, `sound.*` · Navegação: Explore › Moments e ▶ · Tempo: da paragem c. 1700 a 31 Out 1755 ao entardecer.
- 🟢 **C7** · A «manhã de 1 de Novembro» é a viagem pelas horas do zoom do Tempo; a régua fica do Tempo.
- **Refs:** `refs/a06`, `so/g_pentiment_02`, `so/g_kcd2_02`, `so/g_ghost_of_yotei_01`, `refs/a09` (a maqueta antes de 1755).

## 12. U-WL-QUAKE-1 · sismo, maremoto, incêndio · L · sem Unity
![agora](study/img/v4/e9_sismo_premium.jpg)
**Faz:** «The earthquake» (registo `w:` de 40 s com transcrição, 🔵 MD-633), ao nível dos BF-2..4, em três atos sobrepostos que ficam (o fumo nunca «acaba»). Se a arte se atrasar, sai com os gémeos.
- **7 dim.:** Design R4, R9, R13, R14 sem argumentos · Código `MomentRule`; `QuakeRule` (abanão, fendas por segundo, fotogramas Calm); a cópia da parede = a foto do painel, pelo Contentor · Editor 3.1.5 · Dados `moments[]`, `scenes[]` · Definições `motion.reduce`, `sound.*` · Navegação: o relógio anda com os atos · Tempo: 1 Nov 1755, 9h40 → tarde → dias.
- 🔵 **Tragédia:** sem onomatopeias; em Playful, nuvens e marcas de tremor. 🟢 Em Reduced, o háptico é 1 pulso.

| s | Ato | Na parede | Relógio | Refs |
|---|---|---|---|---|
| 0-16 | **Sismo:** missa, velas, sinos → abalo, fendas pelas juntas, cacos, o telhado do Carmo cai → pó num raio âmbar | R4 + `sfx/time` → R9 + `quake_rumble` + háptico; clip H2 → flipbook de pó + raio | 9h40 | `dev05`, `dev06`, `refs/q03`, `q04`, `a04`, `so/g_ac_rogue_1755_*` |
| 14-26 | **Água:** o mar recua, a onda entra no Terreiro do Paço, os barcos inclinam, a gente foge; destroços e peixes debaixo do rio | R13 (gémeo: espuma + fluxo; o vídeo é a melhoria) + multidão num `path` | ~10h20 | `refs/a01`, `q01`, `q14`, Baptista 2019 |
| 22-36 | **Fogo:** as velas pegam fogo às igrejas; a massa de fumo cresce, iluminada por baixo, e fica | R14 em camadas de profundidade + tremura âmbar + brasas | tarde → dias | `dev04`, `refs/q05`, `a03`, `so/g_tsushima_01`, `so/g_plague_tale_requiem_01` |
| depois | **Como sabemos** (coda, ou toque no chip) | gravuras como peças Float, 4-6 s cada, com crédito + o chip «Gravura · 1757 · exagera a onda»; o estudo de 2019 ao lado | — | `refs/q08`, `q09-q11`, `a07` |
- **Calm/Reduced:** 3 fotogramas (as velas, a onda, as ruínas debaixo do fumo). Uma cena conta sozinha no orçamento; ≤ 1 descodificador.
- 🟢 **Verdade:** os tempos vêm de Santos et al. 2019 + Baptista 2019/2022: a onda ~40 min depois do abalo; o fogo começou nas velas.

## 13. U-WL-REBUILD · da reconstrução a hoje · M · sem Unity
![agora](../../_4.2_TileStories_Lab/hero/H7/act3_plan_1756.jpg)
**Faz:** o 3.º e o 4.º atos, ao nível do BF-5.
- **Reconstrução:**
  - a grelha das plantas de 1756 desenha-se sobre as ruínas (R8 + o plano PD);
  - as arcadas pombalinas sobem por fiadas, com andaime e pó (paragem 1758);
  - a cor volta (R1);
  - a estátua de D. José chega em 1775 (cavalo Meshy rigado, Opaque 3D).
- **Hoje:**
  - a foto de hoje cruza no sítio (R2, o desenhador Repaint);
  - as janelas passam à luz de hoje, com um token `--ts-mat-life-light-today`: o fim não acaba com luz de vela.
- **7 dim.:** Design R8, R1, R2 sem argumentos; o token da luz de hoje · Código — · Editor 3.1.5 · Dados `moments[]` «A reconstrução», os registos `H7/act3_*` e `act4_today_*` · Definições `media.compare` · Navegação: a última paragem fica até ⌂ · Tempo: 1756 → 1758 → 1775 → hoje.
- 🟢 **Um só caminho para «hoje» e «à volta»:** a cena-base do Blender (ver «O mundo à volta»), que serve qualquer ano. Até ela existir usam-se recortes de fotos com crédito.
- 🔴 **ER5** · No fim do «hoje», a ponte 25 de Abril (1966; «Ponte Salazar» até 1974) aparece na faixa do rio como uma peça (da cena-base, ou um recorte com crédito até lá). O Cristo Rei não entra aqui: fica atrás do visitante, para «à volta», depois. É ≤ 1 dia e uma exceção à ordem do Tempo (a U-CITY-BANDS depende da U-TIME-LIFE), por isso combina-se com o dono do Tempo. **Julgar em:** `tl/preview_wall_by_year.jpg`, `refs/n02_aerial_lisbon.jpg`, `dev07`. 🟢 **Recomendado: sim, se a folha BF-5 o mostrar bem;** senão, vai com a U-CITY-BANDS.
- **Refs:** `H7/act3_arrival_statue_1775`, `H7/act4_today_*`, `refs/n04`, `dev07-dev09`, `refs/q07`.

## 14. U-WL-PLAY · o dia a pedido · M · sem Unity
![agora](study/img/v4/e5_rio_premium.jpg)
**Faz:**
- **O caminho:** Cartão › Animate › Wall (md-14) → ▶ → `WallLifePlayer.Fire` → a parede toca com a doca md-29 (cabeça do `TsSheet` + `TsReadAlong` + `TsChip`) → ■ ou ‹ devolvem a parede «como a deixaste».
- Explore › **Moments** (`exp.moments`) abre os 4 atos do dia.
- Fora de um momento, corre a pré-visualização.
- **7 dim.:** Design: `TsSheet`, `TsReadAlong`, `TsChip` sem argumentos · Código `WallLifePlayer` · Editor — · Dados `uses`, `moments` · Definições `wall.life` · Navegação: é um estado da parede (`PathPage`), nunca uma página; o relógio fica no último ato até ⌂ · Tempo: cada paragem do relógio abre o seu momento.
- 🔵 Onde se pede o wow: Card › Animate › Wall → ▶ → doca (MD-255/267, 11 Dez). A vida ambiente não tem página.

## 15. U-WL-ITEM · vida num item, então → agora · M · sem Unity · se couber
![agora](study/img/v4/e2_photo_premium.jpg)
**Faz:** o pintor do item é o mesmo desenhador, numa RT (G-D6: hoje o `AnimationOverlay.Painter` nunca é preenchido).
- `animation.preset` = o id de uma receita;
- R2 com a foto real + R7 no item Torre;
- as miniaturas são o `still`.
- **Então → agora:** um registo, duas formas: **ON** (a peça com a linha de arrastar, da Média) e **AS** (a parede vira a foto de hoje). Três gestos: o relógio, a lupa do Tempo («Lupa, jogos · L») e o varrimento. Refotografia: «fica aqui».
- **7 dim.:** Design — · Código `AnimationOverlay` · Editor — · Dados `world.match`, `then_now` · Definições `media.compare` · Navegação: Card › Animate › Wall «Then & now» · Tempo: o par segue o relógio.
- **Decidido:**
  - 🔵 Animate no item toca no sítio (MD-139/153).
  - 🔵 As simulações 3D são uma sobreposição na página do 3D (MD-49).
  - 🟢 **C13** · A U-MD-THENNOW-WALL (Média, S) vem antes de se julgar a forma AS.

## 16. U-WL-EDITOR-0 · o developer põe vida sem JSON · S · sem Unity
![agora](study/img/v4/ed_poi.jpg)
**Faz:**
- **Pôr vida:** em 3.3.5 «+ Add life» escolhe receita (miniatura do `still`) → alvo → deixa → anos («da paragem») → ▶, em 3 cliques.
- **Importar:** larga um ficheiro → registo + encaixe automático pela homografia. «Match 3 points» (0.5, já construído) só entra se o automático falhar.
- Skill `editor-rows`.
- **7 dim.:** Design: linhas do kit · Código `Wall/Editor`, `PoiEditor` · Editor 3.3.5 · Dados `uses`, registo · Definições — · Navegação — · Tempo: a linha mostra «Anos: 1755 · da paragem».
- O aspeto nunca se escolhe aqui (fica no 1.2.7).

## 17. U-WL-GUIDE · o que o Guia dispara · S · sem Unity · se couber
![agora](study/img/v4/e6_destaque_premium.jpg)
**Faz:** uma só porta (`show w:<lugar>/anim/<id>`, `w:wall/<id>`, `w:<lugar>/portal`) → `WallLifePlayer.Fire` (deixa `step`).
- o passo do tour lê `on_wall*` (`GuideScript.cs:88-95`);
- o holofote `Told` → R6;
- o contexto do Ask leva as receitas que estão a tocar.
- **7 dim.:** Design — · Código `GuideScript.cs` · Editor — · Dados `on_wall*` · Definições — · Navegação: passo do tour · Tempo: o passo pode mover o relógio (`t:<id>`).
- **Decidido:**
  - 🔵 O Guia mostra, anima e pousa com o mesmo verbo (MD-188/189, DC-211/213).
  - 🔵 A voz ganha sempre (MD-506/527).

## 18. U-WL-UNITY-B · fecho B · L · Unity, só
![agora](study/img/v4/loop_sismo.webp)
**Faz:**
1. Uma compilação e as correções.
2. Prints de cada ecrã nos 4 looks + a app real + o palco da foto. O dia inteiro corre no tablet a 20 Jan.
3. Revisores de prints em paralelo, contra BF, refs e decisões → correções nos donos.
4. Testes finais, uma vez.
- **No tablet a 20 Jan:** `ARAnchor` na pose da imagem; várias imagens de referência por painel comprido; `arcoreimg` ≥ 75; ms por componente.

---

## Compose do visitante · parado
![agora](study/img/v4/cmp_base_premium.jpg)
- 🔵 **D3** (30 Dez): fica como está por agora, sem gastar mais tempo. Antes de implementar, confirma-se se cresce, conforme o tempo:
  - integrar melhor as simulações, animações e tokens, para o visitante compor a sua animação;
  - stickers, música, localização e o resto, como numa story ou reel de Instagram ou TikTok.
  - A base até lá: foto da parede + peças; selfie com Azu opcional (caras desfocadas); o PNG só é gravado no aparelho, sem partilha.
- 🔵 **C10** (30 Dez): um fotograma da tragédia pode ser postal, mas solene (sem Celebrar, com o carimbo «Lisboa · 1 Nov 1755», sem autocolantes). O visitante recebe **praticamente todo o conjunto** de itens, componentes e simulações para compor.
- 🔵 Compose do Álbum: o último nível, nunca na barra (MD-78, MD-105/114/161); em todos os itens menos o 360 (MD-254, MD-263).
- 🔵 Conteúdo (`_4.12`, 30 Nov): postal, selfie com Azu, cartão da visita, postal como história, clip de 10 s, desafio do mês.
- **Quando voltar** (U-AL-COMPOSE-0, M, o motor é daqui):
  - os passos são Looks → Peças → Celebrar → PNG, com a vida congelada no melhor fotograma (a forma `preview`);
  - «Cor viva» = a placa R1;
  - as peças = `group.Lay(item, PlacingAids.Compose())`;
  - os dados: `album.compositions[] {base, crop, looks, stickers, text, made_at}`;
  - depois vem a U-AL-COMPOSE-1: clip de 10 s + Instagram (precisa de um Facebook App ID) e «Eu em 1755».

## Depois de 20 Jan
### Outras épocas (🔵 só se houver tempo)
- **Uma época muda conteúdo, nunca código:** a mesma receita com outro registo (nau em 1700, vapor em 1910, cacilheiro hoje), outros usos ambiente, outra luz e outro som.
- **Não é uma lista nova:** cada época é uma paragem do relógio nas eras do Tempo (D3, `eras.json`), através do `TimeTag`.
- **O que falta ao Tempo:** as paragens novas (1807, 1910, 1962-66, 1974) entram no `time.json` dele; a `tl/` precisa de `built_start 1962` na ponte.
- **Falta ainda** 1974-1998 (a democracia).
| Época | Parede | Zona | Lugar | Item |
|---|---|---|---|---|
| c. 1800 | 29 Nov 1807: a frota da corte enche o rio e sai | Belém: a frota passa a Torre | 1834: os conventos mudam de estado (só o marcador) | gravura do embarque (PD) |
| 1910 | 4 Out: os cruzadores disparam sobre o **Palácio** das Necessidades | Aterro: vapores e elétrico (1901) | Paços do Concelho, 5 Out: a bandeira republicana sobe (o desenho nacional é de 1911) | fotos de Benoliel (PD, Commons) |
| Estado Novo | 1962-66: a ponte cresce | Belém 1940: a Exposição sobe e desaparece; o Padrão volta em pedra em 1960 | Carmo, 25 Abr 1974: cravos | só texto e fotos |
- 🔴 **ER1** · A luz do R4/R10 e a cama de som seguem o período do relógio, em 3 tokens: **chama** até 1848 · **gás** de 1848 a c. 1930 (em 1909 ~90 % da luz pública era a gás) · **elétrica** depois (`--ts-mat-life-light-{flame,gas,electric}`). O uso nunca escolhe. Precisa de uma regra ano → token (código novo). Até 20 Jan: chama, mais a luz de hoje no fim do dia. **Julgar em:** `v4/e4_luzes_premium` (chama), `refs/n03_lisbon_1919_view.jpg` (gás), `so/g_kcd2_02`, e uma tira de 3 stills por fazer. 🟢 **Recomendado: sim** (o Tempo confirma as datas).
- 🔴 **ER2** · A ordem das épocas novas. **Julgar em:** a folha BF-E1..E3 (por fazer, ≈ $0,60) ao lado de `refs/n03` e `refs/n01`. 🟢 **Recomendado: 1807 (reusa os navios do painel) → Estado Novo, a ponte → 1910.** Os BF-E fazem-se antes de qualquer código.
- 🔴 **ER3** · Os momentos sensíveis (regicídio de 1908, guerra colonial, repressão) ficam só ao nível do item: texto, foto, humor solene, sem animação. O 25 de Abril pode ser festa (cravos; nunca a gravação de «Grândola»). **Julgar em:** `v4/e9_sismo_premium` ao lado de `v4/cmp_celebrar_premium`. 🟢 **Recomendado: sim.**

### O mundo à volta e as fontes de fora (`sources.md` + auditoria)
- 🟢 **S2 · A cena-base de Lisboa** (um só caminho para «hoje», as ruas e «à volta»; vem depois do dia). É uma cena Blender feita com:
  - o LiDAR da DGT (CC BY 4.0) + OSM/Overture (ODbL);
  - mapas históricos georreferenciados na mesma grelha: CML 1780, Folque 1856-58, Silva Pinto 1904-11; Harvard 1785 e 1871; o mapa do Museu de Lisboa com as ruas de antes de 1755 sobre o plano de 1758;
  - a batimetria EMODnet (o leito do rio) e os ortofotos DGT de 25 cm.
  
  **O que dá:**
  - a linha do céu vista do olho do pintor;
  - **as ruas por época**, a desembocar entre as fachadas (nunca o mapa colado na pintura);
  - a parede a deitar-se e a virar mapa por 3-4 s;
  - o oceano a oeste;
  - Almada, Caparica, o Cristo Rei e a ponte em 360 «à volta»;
  - as massas «então», ano a ano.
- 🟢 **S3 · Os marcos** (o `when` de cada GLB esconde-o quando ainda não existia):
  - **Torre:** a nossa (só académico). O caminho limpo é refazê-la com as 74 fotos CC0/CC BY/PD + captura própria, ou usar a rafapages CC BY 85k.
  - **Cristo Rei:** Sketchfab CC BY (ver o modelo antes).
  - **Padrão:** Sketchfab CC BY, dizimado (efémero em 1940-43, em pedra desde 1960).
  - **Ponte:** feita no Blender; o nome e o tabuleiro ferroviário (1999) mudam com o relógio.
  - **Carmo:** o portal CC BY.
- **Gravuras de época:** passam pelo LUT do conversor. A reserva de estudo indexa-se pelas eras do Tempo (D3), nunca por períodos próprios.
- 🟢 **S1** (regra, não pergunta): Google Street View, 3D Tiles e Earth Studio nunca vão para a parede, nem se guardam, nem se restilizam. No máximo, uma vista ao vivo «hoje, de cima», no ecrã, se o tablet tiver rede.
- 🟢 **S5:** o share-alike é permitido até à tese, marcado «só académico».

### U-WL-PORTAL-1 · a janela que abre para um 360 · M (R12)
- **Como funciona:** uma porta ou janela brilha em repouso. Toque → «Look through» (R12: a moldura sobe 0,3 cm, luz âmbar, pó) → o 360 com paralaxe. Pinça 1,6× = Step in → página 360 Full. Escolha de época: 1700 · 1755 · hoje.
- O mesmo estêncil serve o assento «atrás» do rio.
- 🟢 **C1** · O portal é a peça janela de 🔵 MD-216, numa região `window` (Contentor, `PanoramaWindowContent`); o acabamento é o R12.
- 🟢 **C8** · «Portal · Before 1755» sai.
- 🟢 **C12** · A escada da vista: Street View ao vivo → foto aberta (Commons; SA só académico) → still. Nunca se guarda.
- **C9** · O tour DGPC da Torre tem **79** nós (`tour_graph.json`); é preciso pedir licença (fora, ponto 6).
- 🔴 **D12** · «Então → agora contínuo» no 360: (a) uma viagem pelo relógio (o 360 cruza quando o relógio passa) ou (b) avançar pelos nós do tour. **Julgar em:** `refs/q07`, `dev10` (então), `refs/n04` (hoje). 🟢 **Recomendado: (a); (b) depois, como modo do tour.**

### Outras rondas
- **U-WL-DEPTH · M:** os assentos «atrás», as pontas e «à volta».
- **U-WL-MOMENTS · M:** o 6.3, mais as experiências do Lab E1 «A parede acorda», E2 «A parede ganha vida» (show de 60-90 s, `wall-show.js`, `show-watch.js`) e o show por época.
- **U-WL-EDITOR · M:** 3.1.5, 3.2, 3.3.4 › + Make media, 3.3.5 › «Make media for this use», Apply by role, 5.1 Blend + «Crop from the wall» + Review queue, 6.3. Sai `EffectUse.intensity`.
- **Mais rondas:**
  - **U-WL-WATER · M**;
  - **U-WL-MORE · M** (R3 completo, aves `nvjob-boids`, `unity-3d-to-sprite-baker`; 🔵 1 vídeo de vida na parede);
  - **U-WL-QUAKE-2 · M** (VAT);
  - **U-CITY-BANDS · M** (do Tempo, depois da U-TIME-LIFE);
  - **Lupa, jogos · L** (do Tempo);
  - **U-MD9b p2 · M**;
  - **U-MD-360-THENNOW · S**;
  - experimentar o mesmo conteúdo sobre um print do painel;
  - **U-WL-CLOSE · S**.
- **O filme 1755** (via 3, 60-90 s): animática → aprovação → planos Omni 360p → upscale; montagem em DaVinci Resolve.
  - 🟢 **P4** · 720p, num pacote remoto.
  - 🟢 **P3** · A música é uma peça de domínio público numa gravação CC0. O Eleven Music só em rascunhos: os seus termos excluem filme, e isso não muda por a app ser académica.

## Limites
É deste domínio tudo o que mexe na parede (parede, zona, região, lugar) e num item da Média, as simulações, o developer a fazê-las, o motor do Compose e o «debaixo do rio».

**Não é daqui:**
- os estados e o aspeto do lugar destacado (Marcadores D7, U-REGION-1);
- o ano, a lupa e as faixas da cidade (Tempo);
- a página do item, a galeria e a página Animate (Média);
- pousar no mundo, os palcos sem AR e o 360 «à volta» (Contentor);
- o Compose como página (Álbum);
- as camadas do mapa de hoje (`_4.10`/Geo);
- o passeio sonoro (E5: existe só no Lab, sem dono; o Architect nomeia).

## O que o developer faz fora
1. **Nada a comprar.** Já tem ElevenLabs Creator, Azure F0, Gemini, crédito fal e Blender 5.2 + MCPs. O Meshy usa primeiro os modelos grátis dele, sempre em pose T/A.
2. **Custo estimado:** ≈ $8-12 + ~2.100 créditos ElevenLabs, com teto de $10/mês por fornecedor.
3. **Escolher nas folhas:** primeiro os BF-1..5; depois fogo e fumo (a folha do D10), placas, onda, modelos e sons.
4. **Fotos:** o rio a partir do ferry (uma por zona) e uma foto do painel no tablet.
5. **Tablet:** testes curtos até 5 Jan; a sessão grande a 20 Jan.
6. **Cartas, em fevereiro (S4), uma a cada:**
   - BNP;
   - Arquivo Municipal/CML (as fotos de 1933-1960 e os termos dos mapas históricos);
   - Museu de Lisboa (a maqueta);
   - Cidade 3D pré-terramoto (`lisbon-pre-1755-earthquake.org`);
   - DGPC (o tour da Torre);
   - o dono do painel (os derivados de IA).
   
   Também: uma visita ao Quake (a referência local do 1755) e, se quiser o modelo limpo da Torre, um dia de captura lá.
7. **Ferramentas:** `rust-blender-mcp` num só ativo (P5), quando o líder pedir. O Sculta (CAD sem animação) fica fora; o Rust3D revê-se daqui a 6 meses. As chaves ficam só em `.secrets/keys.env`.
8. **Responder:** agora P6, Q-DH16, Q-DH19, Q-DH22 e ER5; depois de 20 Jan, ER1, ER2, ER3 e D12.

## Em falta
1. A fonte da página v4 (`walllife_kit/index.html`) não está no disco; só existe a publicada.
2. `EffectUse.intensity` e o 5.1 «New look…» guardam aspeto por parede até à U-WL-EDITOR (contra a regra do aspeto).
3. O Paço não está no Panorama e a Torre não tem registo: o item Torre depende da ronda 5.
4. As tiras da crítica (`kit_r5_2`, `kit_r7_2`, `kit_r9_wall_2`, `kit_r10_3`) já não estão no disco; os defeitos leem-se na folha `kit`.
5. O conversor `wall_content_build.py` (U-TL-CONVERT) ainda não existe, e os elementos (ronda 7) dependem dele.
6. Na `tl/time_layer.json`, o Cristo Rei está na faixa do rio; tem de passar para «à volta» (dono: Tempo) antes da U-CITY-BANDS.

## Rasto (onde cada ponto ficou)
- **As palavras dele (30 Dez, 12:00):**
  - o dia de 1755 → «O dia» + rondas 11-13;
  - os 4 níveis → «Os quatro níveis» + rondas 7-8;
  - os 2 patamares → «Dois patamares» + ronda 8;
  - D9, D10, D7, P2, D3, C10, BF → 🔵, cada um no seu sítio;
  - a transparência → «A fasquia»;
  - rio, peixes, Almada, ponte → «Profundidade no dia», ER5, «O mundo à volta»;
  - as épocas → «Outras épocas»; os dados → ronda 4; as fontes → «O mundo à volta»;
  - ARCore 6.4 → ronda 2; só tablet → «Factos»;
  - os comentários de 29 Dez → o 1.2.7 em árvore + ronda 10.
- **Crítica do v6:** §1 → ronda 5 · §2 → rondas 10 e 18 · §3 → ronda 1 · §4 → ronda 10 · §5 → ronda 12 · §6 → ronda 7 · §7 → ordem, rondas 3 e 9 · §8 → o dia · §9 → D10 · §10 → ronda 16 · §11 → Compose · §12 → ronda 10 · §13 → os 🟢 do líder.
- **Auditoria do v6:** como no «Rasto» do v7 (git 9f79e0330). O que muda no v8:
  - A12 → E3 = o dia;
  - A17-A20 → o Compose parado;
  - A34 → «debaixo do rio» deste domínio;
  - B5 → D12.
- **`eras_data.md` + auditoria:**
  - os §1-§7 → as rondas 3, 4, 13, «Outras épocas» e «Profundidade no dia»;
  - B1 → ER1-ER5;
  - B2 → o Cristo Rei «à volta» (+ «Em falta» 6);
  - B3 → a cena-base como um só caminho;
  - B5 → as épocas como paragens do `TimeTag`;
  - B6 → «Código» nas rondas 3, 11 e ER1;
  - B7 → ronda 4 (uma só casa; o alargamento na Q-DH16);
  - B8 → ER5, como exceção;
  - A1-A4 → 1910, `Overlaps` (U-TIME-PERIOD), luz a gás, 1758;
  - C1 → a luz de hoje (ronda 13); C2 → «Outras épocas»; C3 → E9 como porta; C4 → as naus em «atrás»; C5 → dono; C6 → o peso;
  - E4 → 🟢 ER4.
- **`sources.md` + auditoria:**
  - §0-§2 → «Como chega» e «O mundo à volta»;
  - S1 e S5 → regras; S2 e S3 → 🟢; S4 → fora, ponto 6;
  - A1 → «Licenças» + marcos; A2, A5 → marcos; A3 → ronda 6; A4 → «Outras épocas»;
  - B1 → fora, ponto 6; B2, B4, B5 → a cena-base; B3 → ronda 5;
  - C1 → as gravuras pelas eras; C2 → ronda 13 (a foto real no herói); C3 → C9; C4 → «à volta» = Contentor.

### Notas
