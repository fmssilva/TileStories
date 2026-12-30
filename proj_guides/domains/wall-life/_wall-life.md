# Vida da parede · plano do domínio por rondas (v9.2, 30 Dez)
Estado: plano · a página de decisão é este doc desenhado tal como está (`wl7/index.html`)

A casa única do domínio: tudo o que ele decidiu e tudo o que ainda decide, por rondas e nas 7 dimensões. Os estudos são só fonte (`study/swarm/`, `study/eras_data.md`, `../world-container/study/device_agnostic.md`, as palavras dele em `study/swarm/dev_inputs_30dez.md`). Onde cada ponto das críticas e auditorias ficou: `study/swarm/rasto_v8.md`. Histórico: v5/v6 em `arquivo/`, v7, v8 e v8.1 no git. Código relativo a `TileStories/Assets/Framework/`.

**Cores:** 🔵 decidido por ele (data) · 🔴 aberto, para ele, com as imagens em que se julga · 🟢 tomado pelo líder (ele pode vetar). **Corrigir:** em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`.
**Imagens:** `v4/` = `study/img/v4/` (o chão) · `refs/` = `study/swarm/refs/` (PD/CC) · `devNN` = `study/refs_dev_30dez/refNN` (alvo) · `so/` = `study/swarm/refs_study_only/` (jogos e filmes, só estudo, nunca na app nem numa página publicada) · `kit` = `TestEvidence/rounds/U-LIFE-KIT-1/recipes_sheet.jpg` (Unity hoje) · `H2`…`H7` = `_4.2_TileStories_Lab/hero/` · `tl/` = `_6.5_Panorama_Dev_Wall/time_layer/` · `BF-n` = beauty frames (`study/img/bf/`) · `cin/` = `study/img/cinema/` · `brk/` = `study/img/break/`.
Estudos desta versão: `study/swarm/cinema.md` (`cin/contact.jpg`), `study/swarm/break_fire.md` (`brk/contact.jpg`). **A correr:** `immersive.md` (profundidade, SP4-SP6), `break_fire_v2.md` (B2-B4, fogo), `flow.md` (o grafo de fluxo, páginas, barra cinemática, sugestões do Guia, barra de fusão). **Até ele escolher, o kit usa a recomendação 🟢 de cada 🔴.**

## Em 10 linhas
1. 🔵 **O dia de 1755, completo e cinemático, é a espinha** (30 Dez): a vida em 1700 → sismo + maremoto + incêndio → reconstrução → hoje, com imagens, vídeo, 3D, simulações, som e háptico. Outras épocas, 360 e street view vêm depois do dia base estar feito e wow.
2. 🔵 **As animações fecham a 10 Jan, wow e completas** (30 Dez, 13:03). Não há «só depois do dia X»: o plano é a melhor sequência e tudo começa assim que pode.
3. 🔵 **Duas bases desde o início, em paralelo:** a parede de mosaicos (os BF-1..5) e a **tela cinemática da parede** (a cidade pintada, viva, com emoção, como `so/dev_cinema_30dez_*`). As animações correm em cima de qualquer uma. A tela tem 4 paragens (azulejos · tingida · pintada · cinema), feitas desde o início, e chega por uma frente que vira a parede azulejo a azulejo; o visitante escolhe a paragem numa «barra cinemática» (SP1).
4. 🔵 **O kit tem quatro níveis:** tokens → elementos → componentes → animações. Uma animação colocada é um uso; um momento é uma lista ordenada de usos.
5. 🔵 **Dois patamares:** a pré-visualização corre quase sozinha e alimenta o Compose; o cinemático é o dia. 🟢 A pré-visualização deriva do cinemático por uma regra.
6. 🔵 **O sismo parte mesmo a parede:** os edifícios são recortados em peças que caem e ficam em escombros no chão; é o inverso da construção. 🔵 **O fogo é um componente com vida** (D10): nasce, propaga, chega ao pico, dá lugar ao fumo e apaga-se.
7. 🔵 **Código + arte feita fora** (D9), com coisas a sair da parede. 🟢 Fumo, brasas e salpicos sobem até ~80 cm acima da moldura, só no cinemático.
8. 🔵 **Licenças até à tese:** nada de frágil trava o wow, desde que fique marcado e com o caminho limpo escrito.
9. 🔵 **Unity em faixas paralelas** (`__AI_Architect.md` §6b): fatias de código em paralelo → um agente compila e tira prints → correções em paralelo → compila e prints → … → testes finais uma vez. 🔵 **Tablet:** provas curtas (≤ 15 min) quando algo novo corre lá, nunca um dia a confirmar o que ainda não é final.
10. **Para ele agora:** nada novo até os 3 estudos chegarem; depois SP3-SP5 e B2-B4 nas suas folhas. 🔵 P6 feito (OneDrive, só a `SourceMedia/`).

## Como funciona
### Os quatro níveis (🔵 30 Dez, 12:00)
| Nível | O que é | Exemplos | No código |
|---|---|---|---|
| **1 · Tokens** | um valor de aspeto, uma vez | âmbar `#FFB347` (🔵), orla, ritmo, profundidades, elevação `on-wall`/`breakout`, grão da cópia, `wall-through`, padrões hápticos, a frente da tela, `pieces-*` (fiada, bloco, fica de pé), `rubble-*`, a cobertura «preenchimento mágico», `fire-life` (8 chaves), `fire-look-bd`, `scorch` | `--ts-mat-life-*` |
| **2 · Elementos** | um material do código ou um leitor de arte feita fora, com o seu gémeo | Superfície (revelar, tingir em rampa, fluir, **placa da tela**), Balanço, Relevo, Luz, Fissura · flipbook (× curva), vídeo, clip, camadas, multidão, modelo 3D, som, **háptico**, **trilho de peças** | 5 materiais + `Kit/Players/` |
| **3 · Componentes** | elementos juntos numa coisa que se reconhece | candeeiro aceso · janela a acender · cortina ao vento · árvore ao vento · bandeira · barco a navegar · gente a andar · gente a fugir · peixe debaixo do rio · fendas · cacos · **peças** (partir / construir; os escombros são o seu estado) · pó num raio · frente da onda · barcos a inclinar · **fogo (vida)** · massa de fumo · brasas · **a tela sobe** · grelha a desenhar-se · arcada a subir · andaime · estátua a chegar | `Kit/Components/` |
| **4 · Animações** | uma **receita** (R1-R14) = um molde de componentes; um **uso** = a receita posta numa parede, zona, lugar ou item, com deixa e anos; um **momento** = uma lista ordenada de usos `{show, at_s, for_s}` | «o sismo» = momento com R4, R9, R13, R14 | receitas + `uses[]` + `moments[]` |
- **Uso = receita × alvo × deixa** (`EffectUse`). O alvo é `LifeTarget` (parede, zona, forma, lugar, item, foto do Compose). A deixa é `cue` + `when` (o relógio do Tempo).
- Entrada única: `WallLife.Play`. Diretor: `EffectDirector` (1 showcase, ≤ 3 loops, guarda de 33 ms).
- 🔵 Um look novo nasce só na biblioteca central (MD-328).
- 🔵 O kit mostra-se na tab App, elemento a elemento, em Unity (29 Dez). O 1.2.7 › Wall life kit passa a uma árvore **Tokens · Elementos · Componentes · Animações**, com ▶ em cada linha (ronda 12). É a resposta aos comentários de 29 Dez («maquetas com todos os bons tokens/efeitos», «mostrar o que o Unity faz»).

### A regra do aspeto (🔵 30 Dez; casa: `__AI_worker.md` §3)
- Elementos, componentes, a demo e os clientes recebem só conteúdo: receita, alvo, deixa e média. Nunca recebem `intensity`, cor ou tamanho por uso, lugar ou parede.
- Cada valor de aspeto vive uma só vez, no seu token.
- 🔵 Os tokens são iguais em Premium e Playful, salvo onde o significado muda.

### A fasquia (🔵 29-30 Dez)
- O alvo é cinema e jogos de topo («quase como um filme high end, Avatar ou Pixar»).
- «Não ter medo de mexer na parede»: cor, 3D, coisas a sair.
- As 5 regras (`refs.md` §0):
  - uma só história de luz (âmbar contra azul);
  - camadas a velocidades e profundidades diferentes;
  - o efeito pertence ao meio (fogo e fumo pintados, a 12 fps);
  - entra, pico, assenta;
  - a verdade tem rótulo.
- 🔵 A parede continua a ler-se por baixo («pontos de transparência»): o fumo afina nas orlas e a espuma deixa ver os azulejos. Isto é o token `wall-through`, nunca regiões lisas translúcidas.

### Dois patamares (🔵 30 Dez) e a regra que os liga (🟢)
| Patamar | Toca com | Forma |
|---|---|---|
| **Pré-visualização** | deixas ambiente (`found`, à vista, hora do relógio); o Compose (melhor fotograma); miniaturas | a forma cinemática **reduzida por regra**: só a 1.ª camada, sem `breakout`, sem som (ou só a cama), 1 loop |
| **Cinemático** | um momento (▶, Explore › Moments, paragem do relógio), um passo do Guia (`step`) | tudo: camadas, profundidade, `breakout`, som, háptico |
- 🟢 Só os componentes ambiente de 1700 têm a pré-visualização afinada à mão; os outros usam a regra.
- 🟢 Os componentes trágicos (R9, R13, R14) **nunca correm sozinhos**. A pré-visualização deles existe só como still (Compose, miniatura do 1.2.7).
- No 1.2.7, o ▶ ganha um interruptor pré-visualização/cinemático, ao lado de Full/Calm/Reduced. As formas `calm/reduced/still` não mudam.

### Licenças até à tese (🔵 D7, 30 Dez; casa única desta regra)
- **Enquanto a app é académica pode usar:**
  - fontes CC BY-SA;
  - vídeo sem licença como entrada de fotogrametria;
  - termos «só pessoal»;
  - a nossa Torre (vídeo do YouTube + fotos CC BY-SA).
- **Como fica marcado:** cada registo leva `inputRights {scope: academic, clean: "<caminho limpo>"}` e o crédito diz «só académico, substituir antes de uso comercial». A verificação 9.2 lista-os num relatório e nunca os bloqueia.
- **Fica fora** por razões técnicas, não de licença: Google Street View, 3D Tiles e Earth Studio. Não se podem guardar, usar offline, restilizar nem pôr na parede.
- A arte de IA leva sempre o rótulo «Reconstrução · IA» e uma revisão histórica.
- Depois da tese, se o museu quiser a app, corre-se o caminho limpo de cada item marcado.

### A tela da parede: mosaico ↔ cinema (🔵 30 Dez, 13:03)
- **Duas bases**, construídas desde o início e em paralelo:
  - **mosaico:** a parede de azulejos tal como é, com vida por cima (os BF-1..5, a fatia);
  - **tela cinemática:** a parede passa a uma pintura viva da cidade (luz, gente, barcos, fumo, emoção), sempre com a parede por trás como base de tudo.
- 🔵 Os tokens, elementos, componentes e animações servem as duas: uma animação corre em cima de qualquer uma.
- 🔵 **Espreitar para dentro:** a parede vê-se de frente, mas o visitante pode aproximar-se e olhar de cima para baixo, para dentro da cidade (a reconstrução, os escombros). As simulações começam à face da parede e ganham fundo 2.5D.
- **O espectro** (`cinema.md` F1): 4 paragens na mesma parede, no mesmo registo, com as juntas reais desenhadas por cima de todas:

| Paragem | O visitante vê | Feita por | Imagem |
|---|---|---|---|
| **S0 azulejos** | a parede como é | — | `cin/s0_tiles` |
| **S1 tingida** | o desenho da parede com a cor de volta ao vidrado | código (`LifeSurface`, modo placa) | `cin/s1_tinted` |
| **S2 pintada** | um óleo de época da mesma vista; os azulejos ainda se sentem | placa IA | `cin/s2_painted` |
| **S3 cinema** | matte painting vivo: luz, névoa, gente, fumo, emoção | placa IA + partes vivas por cima | `cin/s3_cinema` |

- S0 → S1 → S2 podem cruzar-se; **S2 → S3 nunca**, porque desenha duas torres (`cin/r1756_fade_ghost`). O S3 chega por uma frente que vira a parede azulejo a azulejo a partir da origem do momento (`cin/ramp_continuous`), ou só numa região (`cin/region_riverside`).
- Em repouso a parede é S0; um momento cinemático sobe até S3, toca e assenta («entra, pico, assenta»). As animações estão sempre por cima: a placa é o degrau Repaint.
- **Feita como:** Nano Banana 2.1 a editar o recorte original (nunca em cadeia), 2-4 tomas, escolha, upscale SeedVR2; registo conferido pelo traço da parede (`cin_overlay.py`). ≈ $0,15 por ato e paragem, ≈ 15 MB as 8 placas. «Hoje» não é IA: é a foto do então-e-agora. No tablet: uma passagem opaca ≈ a Superfície de hoje (< 0,5 ms no Mid).
- **Espreitar para dentro** (`cinema.md` F4): um diorama reprojetado do olho do pintor, atrás da parede, visto pelo painel como janela. De 2 m à frente é igual à placa (`cin/peek_front`); ao subir o telemóvel vê-se o cais de cima (`cin/peek_closer_up`). Janela por estêncil + uma grelha deslocada (~33k vértices) + 2-6 cartões para as coisas altas e perto (sem eles a torre arrasta-se: `cin/peek_above`). Estimativa ≤ 1,5 ms, por provar no tablet. Dono: o Contentor (a maneira THROUGH), na ronda 16.
- 🔵 **SP1** (30 Dez, 14:29): **as 4 paragens estão bem** (`cin/ramp_continuous`), alcançadas pela frente azulejo a azulejo. **O visitante escolhe a paragem numa «barra cinemática»** nos comandos do item da animação (ao lado de ▶ e pausa: um botão abre a barra e ele escolhe o nível de realismo). No futuro a mesma barra pode trazer estilos («Lisboa pelos olhos do cubismo, do expressionismo, da pintura barroca»). O desenho da barra e o grafo de fluxo: `flow.md`.
- 🔵 **SP2** (30 Dez, 14:29): **o visitante nunca posiciona uma animação**; só a toca, escolhe o nível cinemático e filtra as animações pelo tempo. Onde e quando cada uso toca é do developer, em dados (por momento e por alvo).
- 🔴 **SP3** · Quando e como as animações aparecem: em repouso, automáticas ou sugeridas. Ele pede que entre no fluxo: ao mexer no ano, ao entrar na app ou passado algum tempo, o Guia IA sugere («queres ver o que aconteceu neste ano e como era Lisboa?», ou esta zona, ou este lugar); um CTA → o Guia põe as animações a tocar e entra nos lugares a contar e a mostrar a média. **Julgar em:** `cin/s0_tiles`, `cin/s1_tinted` (e as maquetas do `flow.md`, a chegar). 🟢 **Recomendado, até ao estudo: S0 em repouso; S1 só enquanto a pré-visualização de 1700 toca; as sugestões do Guia vêm com o `flow.md`.**
- 🔴 **SP4** · O ponto de vista e a profundidade a cada distância e altura (a 5-6 m uma pintura; a 2 m barcos à volta e a cidade por cima; encostado quase street view; de lado o rio à frente da parede; deitado as fachadas e os peixes, de pé os telhados, alto quase planta; animações à volta do visitante; «entrar na animação»). **Julgar em:** `cin/s3_cinema`, `cin/take_s3_1700_b`, `cin/r1756_cinema`, `cin/take_s3_1756_b` (e as folhas do `immersive.md`, a chegar). 🟢 **Recomendado, até ao estudo: o ponto de vista do painel para a placa; a proximidade pelo espreitar e pelos cartões; toma a para 1700 e para 1756.**
- 🔴 **SP5** · O alcance do espreitar. **Julgar em:** `cin/peek_front`, `cin/peek_closer_up`, `cin/peek_above`. (o `immersive.md` responde se dá para mais 3D e imersivo e leve no telemóvel). 🟢 **Recomendado, até ao estudo: a opção A (estêncil + grelha deslocada + 2-6 cartões), o painel inteiro como janela, primeiro a reconstrução de 1756 e o porto de 1700; dono o Contentor; uma prova ≤ 15 min no fecho 1.**
- 🔵 **SP6** (30 Dez, 14:29): **as juntas ficam**, para manter a parede sempre viva (ténues no S3; placas sem grelha). O `immersive.md` confirma como ficam com animações mais fundas e 3D.

### Factos que mandam
- **Android só GLES3, porque o Immersal o exige** (iOS = Metal). A oclusão do ARCore já corre em Vulkan; a razão é o Immersal. Sem VFX Graph, splats nem compute.
- 🔵 **Testes só no tablet** (30 Dez). Uma receita para Android e iOS (nada só-Metal), oclusão opcional, AS/ON também sobre a foto; as grades de fallback ficam para depois.
- 🔵 **Provas no tablet curtas** (30 Dez, 13:40): ≤ 15 min, só quando algo novo corre lá pela primeira vez (a fatia; o dia inteiro depois do 2.º fecho). O Multithreaded Rendering liga depois da 1.ª prova (U-AR-PKG). Os testes com utilizadores são de 25 a 31 Jan.
- **Orçamento:** o tablet é o Mid; no Low corre Calm com 1 loop. ≤ 6 ms GPU para toda a vida da parede.
- **Peso:** em janeiro vai tudo instalado (teto ≤ 150 MB). A arte do dia ≈ 45 MB:
  - placas ≈ 15 MB;
  - flipbooks ≈ 11 MB;
  - painéis vivos ≈ 6 MB;
  - máscaras e cópia ≈ 5 MB;
  - modelos ≈ 3 MB;
  - multidão, luz e clip ≈ 3 MB;
  - sons ≈ 3 MB.
- **Limites técnicos:** URP sem HDR (o brilho são halos desenhados); 🔵 sem blur; sem Timeline, Alembic, Lottie; 1 descodificador de vídeo por parede; nunca partículas «soft». Fora: LUT da câmara inteira e filtros de cara.

### As 4 maneiras de a média encontrar a parede
| Maneira | O visitante vê | Dono | Chamada |
|---|---|---|---|
| **ON** · peça na parede | o item emoldurado no seu sítio | Contentor + página do item | `world.verb` fit · float · pass · over |
| **AS** · a parede muda | os azulejos mudam no sítio; juntas por cima | Vida da parede (+ remendos do Tempo, mesmo degrau) | `WallLife.Play` |
| **THROUGH** · janela | uma porta/janela da pintura abre para um 360 | Contentor (🔵 MD-216 «360 = janela») | `fit` numa região `window` |
| **SCREEN** · no telemóvel | página do item, Full, galeria, Compose | Média (+ Álbum) | `Item.OpenIn(PagePlace.Screen)` |

### Como chega o acabamento
- 🔵 **D9** · Vias 1 + 2 juntas: o código (o que assenta nos azulejos; é sempre o gémeo) + arte feita fora tocada pelo kit (flipbook, vídeo, clip, camadas, placas, modelos, sprites, som). Via 3 (o filme) depois do dia base.
- **O caminho de um ficheiro:**
  1. `SourceMedia/<Wall>/<casa>/` + `READY.json`;
  2. o conversor `tools/wall_content_build.py`. Faz atlas, ASTC, stacked-alpha, meshopt, Vorbis e hash. A placa sai pré-deformada para unidades da parede, por isso o encaixe `world.match` fica rígido e único;
  3. `Content/Media/<casa>/` + um registo por ficheiro;
  4. Addressables.
- **As fontes de fora** passam por uma escada fixa, com um cartão de fonte por ronda (o quê, que anos, onde, peso). Ganha o primeiro degrau que serve o aspeto:
  1. o que temos;
  2. PD/CC0 (Commons, Rijksmuseum, Europeana);
  3. CC BY (Sketchfab, LiDAR DGT, OSM);
  4. «só académico»;
  5. fazer (Blender, cena-base, IA);
  6. pedir.
- As gravuras ficam a cobalto pelo LUT do conversor, nunca por transferência de estilo.

## As 7 dimensões
| Dimensão | O que muda | Rondas |
|---|---|---|
| Design/kit | árvore de 4 níveis em 1.2.7; tokens novos (elevação `on-wall`/`breakout`, grão, buraco do caco, rampa, `wall-through`, luz de hoje, padrões hápticos) | 5, 5b, 9, 10, 12 |
| Código | `Kit/` com um só dono Unity (rondas 5, 12, 15, 21); leitores, componentes, `Templates/`, `MomentRule` (ronda 11), `QuakeRule`; o conversor | 5, 7, 9-11, 14 |
| Editor | 1.2.7 em árvore + interruptor de patamar; 3.3.5 «+ Add life», importar, e a linha **Momento** | 12, 18 |
| Dados | contrato do registo; `when` em cada uso; `wall-life.json {uses, moments, budget}`; `scenes[]`; uma só casa por registo; LFS + backup | 3, 4, 8, 11 |
| Definições | **nenhuma chave nova**; leem-se `motion.reduce`, `wall.life`, `sound.effects_volume`, **`sound.vibration`, `sound.haptic_strength`**, `media.compare` | 9, 11 |
| Navegação | parede a tocar = estado (md-29); o dia = momentos (Explore › Moments, ▶, paragem do relógio) | 17 |
| **Tempo** | cada uso e registo com `when`; o dia move o relógio (c. 1700 → 1 Nov 1755 → 1758 → hoje); a pré-visualização de 1700 nunca toca depois de 1 Nov 1755, 9h40 | 3, 11, 13-16 |

## Ordem das rondas
- 🔵 **Alvo: as animações fechadas a 10 Jan**, wow e completas. A ordem é a melhor sequência; nenhuma ronda espera por uma data.
- 🔵 **Faixas paralelas** (§6b):
  - as rondas sem Unity correm todas ao mesmo tempo, uma pasta por agente, cada uma com `tools/compile.py`;
  - só se grava em `Assets/` entre corridas do Unity (o lock é por corrida);
  - **um** agente Unity compila, corrige o que parte e tira os prints de tudo o que mudou → correções em paralelo nos donos → compila e prints → … → testes finais uma vez.
- **Onda 1** começa já; **onda 2** começa logo que o contrato dos leitores sai da fatia (2 Jan); os fechos são ciclos, não portões.
| # | Ronda | Tam. | Unity | Onda | Alvo | Depende |
|---|---|---|---|---|---|---|
| 0 | BF-1..5 · os beauty frames | S | não | feito | ✓ 8d765be | — |
| 1 | U-LIFE-KIT-1 · o kit | L | sim | feito | ✓ d5761c4 | — |
| 2 | U-AR-PKG · ARCore 6.4.3 | S | sim | feito | ✓ d35b83d (prova no tablet por fazer) | — |
| 3 | U-WL-DOCS-2 · contrato + tempo | S | não | feito | ✓ cb5d439 | — |
| 4 | U-DATA-LFS · LFS, uma raiz, índice das fontes | S | não | feito | ✓ d5f5ac4 + backup P6 (b34b0d4) | — |
| 6 | U-WL-ART-1755 · a arte do dia, 1.ª passagem | M | não | feito | ✓ d38ad74 | 0 |
| 5 | **U-WL-SLICE-QUAKE · a batida do sismo, a partir a parede** | M | **sim** + prova curta | 1 | 31 Dez-2 Jan | 6 |
| 5b | **U-WL-CANVAS · a tela da parede** | M | não (+ fecho) | 1 | 31 Dez-4 Jan | 11 (`MomentRule`) |
| 6b | U-WL-ART-2 · peças a partir, curva do fogo, pó e gente finais, placas da tela | M | não | 1 | 31 Dez-4 Jan | 6, estudos |
| 7 | U-WL-MEDIA-BUILD · a metade da média do conversor (U-TL-CONVERT, do Tempo, chama-a) | M | não | feito | ✓ eff8a5f | — |
| 8 | U-MD-RECORD-2 (Média) | L | não | construída (relatório na ronda) | testes no fecho 1 | — |
| 11 | U-WL-STAGE · desenhadores, assentos, `MomentRule` | M | não | 1 | 31 Dez-3 Jan | 1 |
| 9 | U-WL-ELEMENTS · nível 2, a partir da fatia | L | não | 2 | 2-5 Jan | 5 |
| 10 | U-WL-COMPONENTS · nível 3 (R8, partir, fogo com vida) | M | não | 2 | 2-5 Jan | 5 |
| 13 | U-WL-DAY-1700 | M | não | 2 | 2-6 Jan | 10, 11 |
| 14 | U-WL-QUAKE-1 · sismo, maremoto, incêndio | L | não | 2 | 2-6 Jan | 5, 10 |
| 16 | U-WL-REBUILD · reconstrução → hoje (+ espreitar) | M | não | 2 | 2-6 Jan | 10, 5b |
| 17 | U-WL-PLAY | M | não | 2 | 2-5 Jan | 11 |
| 18 | U-WL-EDITOR-0 · Add life + Momento | S | não | 2 | 2-4 Jan | 8, 11 |
| 19 | U-WL-ITEM · então → agora num item | M | não | 2 | 3-6 Jan | 8, 11 |
| 20 | U-WL-GUIDE | S | não | 2 | 3-5 Jan | 17 |
| 12 | U-WL-LOOK · fecho 1 (onda 1 + o que já houver da 2) | L | **sim** | ciclo | 3-5 Jan | 5, 5b, 9-11 |
| 15 | U-WL-CLOSE-2 · fecho 2 (o dia inteiro, as duas bases) | L | **sim** + prova curta | ciclo | 6-8 Jan | onda 2 |
| 21 | U-WL-FINAL · correções, prints, testes finais | L | **sim** | ciclo | 9-10 Jan | 15 |
- **Se o fogo ou o partir não chegarem ao wow no fecho 1:** a fatia volta ao ciclo seguinte; nada fica para depois de 10 Jan sem ele dizer.

---

## 0. Os beauty frames do dia · S · sem Unity · ✓ 8d765be
**Feito:** um still pintado sobre o recorte real da parede (v2-A) por ato, 4 tomas cada, numa só folha `study/img/bf/contact.jpg`.
- **BF-1** · a vida em 1700 ao entardecer · **BF-2** · o pico do sismo, fumo acima da moldura · **BF-3** · a frente da onda · **BF-4** · a igreja a arder + a massa de fumo · **BF-5** · a reconstrução → hoje.
- 🔵 **Todos servem** (30 Dez, 13:03): «queremos aquilo tudo para a simulação ao longo do dia… e ainda melhorado depois com componentes». São o alvo da base **mosaico**; a base **tela** tem o seu alvo nas folhas da ronda 5b. O `v4/` fica o chão.
- 🟢 Onde uma ronda precisa de uma só toma, usa a `c` (a fatia: `bf/bf2_c`).
- **7 dim.:** Design: o alvo de 5 receitas · Dados `study/img/bf/` · Tempo: um ano por frame · o resto —.

## 1. U-LIFE-KIT-1 · o kit na tab App · L · ✓ fechada (d5761c4, 30 Dez)
![agora](../../../TestEvidence/rounds/U-LIFE-KIT-1/recipes_sheet.jpg)
**Feito:** mapa das juntas, regiões por contorno, âncoras de face, token da rampa do entardecer, luz nas janelas, linhas 1.2.7 e teste do passeio de prints (EM 57/57, PM 9/9). O acabamento passa para as rondas 5 e 12; a compilação GLES3 passou para a ronda 2.
- **Decidido nesta ronda:**
  - 🔵 Kit na tab App, efeito a efeito em Unity, antes dos clientes (29 Dez).
  - 🔵 Pacote wow (D1): realce de lugares e itens, simulações sobre lugar, zona ou parede; nada de «paint».
  - 🔵 O entardecer pode ficar mais escuro (D2; 30 Dez): só a cópia, até −45 %, sombras azuis; a noite inteira é uma pintura.
  - 🔵 Um dia = R10 + R4, com `Day`/`DayShow`/`Solar` do Tempo.
  - 🔵 Os sons do Lab primeiro.
- 🟢 Limite: guarda de 33 ms, flashes ≤ 3/s; os 25 pontos do Publish passam a aviso.

## 2. U-AR-PKG · ARCore 6.4 · S · Unity (Contentor) · ✓ d35b83d (6.4.3)
**Faz:** AR Foundation, ARCore e ARKit passam de 6.3.5 para **6.4.x** (acaba o soluço da câmara em GLES3 + MT). Também:
- verifica o bloqueio do Immersal no mapa da LivingRoom e a validação do Immersal;
- confirma que só fica GLES3 e compila o kit em GLES3;
- faz um teste curto no tablet;
- volta atrás com `git update-ref` se o Immersal partir.
- 🔵 Sim, numa ronda S logo a seguir à do kit, com teste no tablet (30 Dez). Ficheiro: `rounds/U-AR-PKG.md`.
- **7 dim.:** Código `Packages/` · Tempo n/a · o resto —.

## 3. U-WL-DOCS-2 · o contrato e o tempo em cada uso · S · sem Unity · ✓ cb5d439
![agora](study/img/v4/ed_kit.jpg)
**Faz:**
- **(a) O contrato do registo** (os campos da ronda 8), escrito uma vez no dono, `../media/record_contract.md`, para a arte, o conversor e os elementos lerem o mesmo.
- **(b) O tempo em cada uso:**
  - cada uso e registo leva o `TimeTag` que já existe (`when`): anos ou `{axis, era}` com as chaves das eras do Tempo (`eras.json`). As épocas deste plano são paragens nessa lista, nunca uma 3.ª lista;
  - o validador ganha a regra «uso sem `when`» (aviso) e `always` passa a ser uma forma explícita;
  - a época escolhe o registo por `Overlaps`. Essa regra nasce na U-TIME-PERIOD do Tempo; até lá usa-se o `WhenFits` do `WallLifePlayer`.
- **(c)** As linhas WL-21+ no ficheiro de decisões.
- **(d)** Sai do índice a Timeline (`EditorIndex.json` «WallMoment (Timeline)») e o «Portal · Before 1755». A regra do validador passa à ronda 11 (STAGE); as linhas do índice vão num patch aplicado no fecho 1.
- 🟢 Os momentos são uma regra de dados lida pelo diretor; Timeline nunca.
- 🟢 VAT: o OpenVAT (GPL) só como ferramenta; o descodificador é nosso (`VatBaker`, MIT).
- **7 dim.:** Código: a regra do validador (na ronda 11) · Editor: índice 3.1.5, 6.3 (patch no fecho 1) · Dados: o contrato, `when`, WL-21..38 · Tempo: é o assunto · o resto —. Ficheiro: `rounds/U-WL-DOCS-2.md`.

## 4. U-DATA-LFS · onde mora cada média · S · sem Unity (Dados, `data-homes.md`) · ✓ d5f5ac4
**Feito (d5f5ac4):**
- as regras LFS (`.glb`, `.gltf`, `.ktx2`, `.webm`, `.m4a`, `Tracking/*.bytes`) antes do 1.º `.glb`;
- uma só raiz `TileStories/SourceMedia/`;
- `tools/wall_content/sources.json` com os hashes;
- o `_media.md` passa a dizer a casa única (a mudança dos ficheiros é da U-PANO-READY, Unity, DH-23).

**Backup (P6, b34b0d4):** cópia `robocopy /E` para o OneDrive depois de média nova.

**Hoje há 4 versões** de onde vive um registo:
- `places/<id>.json › media`;
- `Data/media/<home>.json`;
- a DH-16;
- os ficheiros soltos no disco.

🟢 **Fica uma, a DH-16** (pasta por dono, alargada a parede, zona e app). Esta ronda escreve-a; a U-PANO-READY move os ficheiros. Ficheiro: `rounds/U-DATA-LFS.md`.
| Nível (o dono mais baixo que a usa sozinho) | Exemplos | Registo (git) | Binário (LFS) | Fonte (backup) |
|---|---|---|---|---|
| **App** | sons comuns, flipbooks genéricos, multidões genéricas | `Apps/AppData/Data/media/` | `Apps/AppData/Content/Media/app/` | `SourceMedia/AppData/` |
| **Parede** | cópia, máscaras, placas do dia, a onda | `Apps/<Wall>/Data/media/wall/` | `…/Content/Media/wall/` | `SourceMedia/<Wall>/wall/` |
| **Zona** | placa da Baixa reconstruída | `…/Data/media/zones/<id>/` | `…/Content/Media/zones/<id>/` | `SourceMedia/<Wall>/zones/<id>/` |
| **Lugar** | Torre: fotos, 360, modelo, recortes | `…/Data/media/places/<id>/` | `…/Content/Media/places/<id>/` | `SourceMedia/<Wall>/places/<id>/…` |
| **Item** | não tem pasta: um registo na casa do seu dono, com os derivados ao lado | | | |
- **O que nunca é pasta:** a época e o momento (estão no `when` e em `moments[]`). As tomas vão para `SourceMedia/…/takes/`, nunca para `Content/`. A arte do Lab (`hero/`) passa para `SourceMedia/` quando vai para o Unity.
- **Editor e runtime:** o Editor lê os registos e mostra o `still`; importar = largar o ficheiro. O runtime pede um id ao Addressables e nunca lê um caminho.
- **Servidor:**
  - 🟢 em janeiro vai tudo instalado;
  - 🟢 depois da PUB: `essential` instalado (código, dados, máscaras, cópia; ≤ 60 MB); `full` (a arte do dia), `showcase` (o filme, os 360) e as vozes descarregam-se por parede;
  - 🟢 servidor Cloudflare R2: grátis até 10 GB, download sem custo.
  - Ele pode vetar qualquer um destes três.
- 🔵 **P6** (30 Dez, feito b34b0d4): `TileStories/SourceMedia` copiada para o OneDrive › `TileStories_backup/SourceMedia` (951 ficheiros, hashes iguais ao `sources.json`); depois de média nova, uma cópia `robocopy /E`; nunca a pasta do projeto no OneDrive (Unity e `.git` não suportam pastas sincronizadas). Casa: `../media/_media.md`.
- **7 dim.:** Código `tools/wall_sources.py`, `.gitattributes` · Editor «Pastas do lugar» · Dados: é o assunto · Tempo: `when` no registo, nunca na pasta · o resto —.

## 5. U-WL-SLICE-QUAKE · a batida do sismo, a partir a parede · M · sem Unity primeiro, depois o fecho + prova curta · onda 1
![agora](study/img/break/row1_break.jpg)
**Faz:** os 16 s do sismo (ronda 14, ato 1) a correr no Panorama, sobre a base mosaico (e sobre a tela quando a 5b tiver a placa), ao nível do BF-2 c:
- as fendas pelas juntas, depois pelo vidrado; no edifício que parte, as fendas saem das bordas das peças (parte onde rachou);
- 🔵 **um edifício da v2-A parte mesmo** (a igreja da cúpula do rascunho): 40-150 peças por fiadas, cortadas uma vez fora do aparelho; um trilho por peça (x, y, ângulo, levantamento) cozido fora e só tocado no tablet; 2.5D, junto à parede, com sombra de contacto; 1 malha, 1 draw call; em repouso aos ~4 s, a pilha fica (escombros). No buraco, o «preenchimento mágico» do que está por trás (B1).
- 🟢 **R5** (Architect, 30 Dez): o `roofline_fall.glb` sai da fatia (a face dele não é a v2-A); o 3D fica para um só desabamento-herói por ato, no cinemático (B3).
- os cacos com o buraco escuro;
- 🔵 **o fogo com vida** lido por um só valor `u` (a curva `fire-life`): uma igreja arde da tomada b (pequena) para a d (pico); coluna de fumo em `breakout`;
- o pó num raio âmbar (flipbook); o estalar das peças ao cair; o abalo e o háptico `quake-rumble` + um pulso por monte que aterra (Reduced = 1 pulso).
- Usa o `MomentRule` e os assentos da ronda 11 (não os escreve). Ficheiro: `rounds/U-WL-SLICE-QUAKE.md`.
- **7 dim.:** Design: tokens `on-wall`/`breakout`, `quake-rumble`, `pieces-*`, `fire-life` · Código: trilho de peças, flipbook × curva, háptico, `LifeCurve`; `tools/wall_pieces_build.py` · Editor: 1.2.7 › «Sismo (fatia)» ▶ com barra de tempo · Dados: o registo `pieceset` + o atlas do fogo · Definições: `sound.vibration`, `sound.haptic_strength`, `motion.reduce` (3 stills: inteiro · fendas · escombros) · Navegação — · Tempo: 1 Nov 1755, 9h40; os escombros ficam até à reconstrução.
- **Prova:** clip `.webp`, prints Premium claro + Calm + Playful, e uma prova curta no tablet (ms, háptico, parede presa). Se passar do orçamento, o fumo fica a 1 camada.

### O partir e o fogo com vida (`break_fire.md`, folha `brk/contact.jpg`)
- **Partir = um componente, «Peças»** `{pieceset, direction: break | build, order: courses | release}`; a direção e a ordem vêm da receita (R9 = partir por queda; R8 = construir por fiadas), nunca do uso. Construir parte da última pose do partir (`brk/row2_rebuild`). Os escombros são essa última pose, mantida pelo relógio até ao momento da reconstrução. Sem física ao vivo no aparelho.
- **O fogo = um componente, «Fogo (vida)»**: atlas de chama + atlas de fumo + luz âmbar + brasas + som, tudo lido de `u`. Por uso dá-se só conteúdo: área, ponto de ignição, início e fim (ou um troço). Num momento `u` vem de `at_s/for_s`; no relógio, da data dentro do `when` (o fogo ardeu de 1 a 6 Nov), por isso um still a 3 Nov mostra «fumo máximo». A queimadura (`scorch`) fica, como os escombros.
- **Ainda cru na folha** (vai para a 6b): o buraco lê-se como estêncil, os escombros são iguais e claros demais, as chamas finas (falta separar chama e fumo), o fumo máximo é uma faixa plana.
- 🔵 **B1** (30 Dez, 14:29): **não ao buraco cinzento da argamassa.** O mosaico é como um vídeo da cidade: quando um edifício cai, vê-se o que está por trás (o mosaico branco à volta, o monte, árvores, outros edifícios), um **«preenchimento mágico»** do que o rodeia. A cobertura passa a ser sempre uma placa de fundo feita da própria parede (o caminho «cidade por trás»), também no lado mosaico. Como fazê-la bem: `break_fire_v2.md`.
- 🔴 **B2** · Separar o partir da reconstrução. **Partir (sismo):** peças grandes e irregulares a cair de forma mais aleatória e destrutiva (talvez com código de simulação de sismos). **Reconstruir:** organizado (gaiola de madeira, depois paredes pouco a pouco e o telhado, limpar escombros, ruas mais largas na Baixa). **Julgar em:** `brk/row1_cuts`, `brk/row2_rebuild` (e as folhas do `break_fire_v2.md`, a chegar). 🟢 **Recomendado, até ao estudo: dois padrões no mesmo componente «Peças»: `break` com peças grandes e irregulares; `build` pelas fases da gaiola pombalina.**
- 🔴 **B3** · 2D ou 3D: decide-o o custo de implementar e de correr no telemóvel, com um **árbitro** que julga cada caso, e boas opções para os dois, mais wow do que esta folha. **Julgar em:** `brk/row1_fall`, `H2/roofline_fall_end_on_wall` (e o `break_fire_v2.md`, a chegar). 🟢 **Recomendado, até ao estudo: 2.5D em todos os edifícios, 3D num herói por ato.**
- 🔴 **B4** · A reconstrução é caso a caso: um edifício não cai nem se reconstrói; outro fica em ruína até hoje; outro desaparece e nasce um bairro novo. Preparar as opções no caso real da parede, em pontos diferentes (Torre de Belém vs Baixa e Palácio da Ribeira vs Castelo); ele imprime depois essas secções da parede para lhes dar enfoque. **Julgar em:** `brk/row2_rebuild`, `H7/act3_plan_1756` (e o `break_fire_v2.md`, a chegar). 🟢 **Recomendado, até ao estudo: um estado por edifício no registo (fica · ruína · reconstruído · substituído) pelo mesmo componente.**
- 🔵 **F1-F3** (30 Dez, 14:29): **a ideia está certa** (a curva de vida `fire-life`, a passagem b → d, os 4 troços), **mas a qualidade tem de ser muito melhor:** fogo e fumo reais e bem integrados, nunca uma mancha cinzenta a fazer de fumo, wow e premium como a tomada a dos frames ou melhor, e leve para correr no telemóvel em AR. Como: `break_fire_v2.md`.

## 5b. U-WL-CANVAS · a tela da parede · M · sem Unity primeiro, depois o fecho · onda 1
![agora](study/img/cinema/s3_cinema.jpg)
**Faz:** a segunda base, desde o início (ver «A tela da parede»):
- a placa por paragem e por ato no desenhador que já existe (`LifeSurface` em modo placa, degrau Repaint), com a máscara de azulejos e a frente entre duas placas (≤ 3 amostras);
- o S1 calculado da própria parede; as juntas reais por cima de tudo (ténues no S3);
- o componente «a tela sobe» (frente a partir da origem do momento, presa às juntas) e a parte do momento «tela → paragem»;
- o registo `kind: plate` + `canvas.stop` (campos da Média, já na U-MD-RECORD-2).
- 🔵 Os níveis cinemáticos sobre a parede fazem-se desde o início, e as animações por cima (30 Dez, 14:29). A «barra cinemática» do visitante (SP1) é do `flow.md` e constrói-se no fim do domínio; aqui a paragem vem dos dados e a regra aceita já um nível escolhido. O espreitar é da ronda 16. Ficheiro: `rounds/U-WL-CANVAS.md`.
- **7 dim.:** Design: a frente nos tokens `--ts-mat-life-*`; 1.2.7 › Elementos › Superfície › «Tela» ▶ pelas paragens · Código: `LifeSurface` (modo placa, máscara, frente) · Editor: 1.2.7 · Dados: registos `plate` com `canvas.stop` e `when`; usos `{recipe: canvas, target, record, when}` · Definições: nenhuma nova; `wall.life` off → S0; `motion.reduce` → fade de 1 s até S2, Reduced → corte · Navegação: um estado da parede · Tempo: uma placa por paragem do relógio (c. 1700 · 1 Nov 1755 · 1756-58 · hoje).

## 6. U-WL-ART-1755 · a arte do dia · M · sem Unity · ✓ d38ad74 (1.ª passagem)
![agora](../../_4.2_TileStories_Lab/hero/H2/roofline_fall_end_on_wall.png)
**Feito (d38ad74, $0,94):** as peças da fatia sobre a v2-A (máscara de fendas, atlas do fogo), a folha do fogo a-d (`hero/F1/contact.png`), as folhas de rascunho dos atos 1-3 e 51 entradas `READY.json` com o seu `when`. **Falta (ronda 6b):** o pó e os recortes de gente ainda são rascunhos; os conjuntos de peças e a chama/fumo separados; as placas da tela. A tabela fica como a escada de cada tipo:
| Tipo | Rascunho | Final (só a escolha) | No telemóvel | Componentes |
|---|---|---|---|---|
| Placas e cor | Nano Banana 2.1 1K, 4 tomas ($0,034) | upscale SeedVR2 2048 ($0,004) | 2048 ASTC ≈ 1,9 MB | parede em 1700, reconstrução, remendos |
| Camadas | Qwen-Image-Layered ($0,05) + Depth Anything V2 Small | 2K, 4-8 camadas | 1 atlas, `depth_cm` | barco e figuras a sair |
| Recortes | SAM 3 ($0,005) | à resolução da fonte | no atlas | gente e barcos do painel, gravuras |
| Painéis vivos | Omni Flash 360p, 1.º = último fotograma ($0,14) | upscale 720p ($0,13) | stacked-alpha ≤ 720p, ≤ 8 s | onda, cais |
| Fogo, fumo, pó | Blender Mantaflow ($0) + IA sobre preto ($0,09) | 64 fotogramas, 12 fps | 1 atlas 2048 | igreja a arder, massa de fumo, pó |
| Clips 3D | Blender, corpo rígido ($0); 🔵 `rust-blender-mcp` num ativo (o 2.º edifício a cair) | glTF ≤ 100 nós | ≤ 0,5 MB | telhado a cair |
| Modelos 3D | CC0 → **Meshy grátis dele** → fal (≈ $1,9 com rig) | `add_low_poly`, rig, 1-3 clips | 2-15k triângulos, ≤ 1 MB | cavalo da estátua, carroça, casco de barco |
| Multidões | recortes do painel, 2-4 fotogramas | 6-10 variantes | 1 atlas, 30-60 figuras | gente a andar e a fugir |
| Luz | Blender ortho ($0) | 256-512 px | 1 atlas 1024 | janela, candeeiro, raio |
| Som | Lab + CC0; ElevenLabs 5-6 s | comprimento total | Vorbis | sinos, abalo, mar, fogo, obra |
- 🔵 **P2** (30 Dez): Meshy grátis primeiro, depois o fal; modelos **prontos a rigar**, com braços e pernas afastados do corpo (T/A).
- 🟢 O Meshy não serve para edifícios, árvores do azulejo, água, fogo nem multidões.
- 🔵 **D10** (30 Dez): o fogo e o fumo entram já, dentro do sismo.
- 🔵 **D10 · a folha** (30 Dez, 13:03): **d e b juntos, numa curva de vida.** Fogo b pequeno e fumo leve → expande e propaga, mais fumo → pico de fogo, fumo médio → fogo 50 %, fumo máximo → fogo 10 %, fumo médio → só fumo 30 % → nada. Controla-se com **área + momento inicial + momento final**, ou o cliente escolhe um troço da vida (por ex. só a arder). É um componente do kit (ronda 10); a curva é F1, a passagem b → d é F2.
- 🟢 O vídeo final é o upscale do rascunho escolhido (comparado uma vez com a regeneração a 720p).
- 🟢 As gravuras viram 4-6 registos PD (`when` 1755-1757, prova de época, segurança baixa). Ao lado vai a ciência: Santos et al. 2019 (J. Mar. Sci. Eng.) e Baptista et al. 2011 (NHESS 11:3319) (linha de inundação, horas da onda; segurança alta).
- **7 dim.:** Código `hero/scripts` · Dados: registos com `make`, `evidence`, `inputRights`, `when`; `COSTS.json` antes de cada chamada paga · Tempo: cada registo nasce com o seu `when` · o resto —.

## 6b. U-WL-ART-2 · a arte que falta, para as duas bases · M · sem Unity · onda 1
**Faz:** pela mesma escada barata (ficheiro `rounds/U-WL-ART-2.md`):
- **conjuntos de peças:** máscara do edifício → corte por fiadas → simulação no Blender (corpo rígido, preso à parede como no H2) → trilho + máscara de fendas + a cobertura «preenchimento mágico» (uma placa do que está por trás, feita da própria parede à volta), 2-3 edifícios, ≈ $0,1 cada;
- **fogo:** chama e fumo das tomadas b e d em renders separados ($0); a máscara de tempo de ignição por área;
- o pó e os recortes de gente finais;
- **as placas da tela:** S2 e S3 por ato (1700, pico de 1755, 1756; hoje é a foto), tomas a partir do recorte original, escolha, upscale; profundidade (Depth Anything V2 Small) e 2-6 cartões para o espreitar de 1756 e de 1700; ≈ $1,3;
- o `cin_overlay.py` passa a ser a verificação do registo de cada placa (uma região-chave fora por mais de ½ azulejo → nova toma).
- **7 dim.:** Código `hero/scripts` + `tools/` (verificação do registo) · Dados: `READY.json` + `when` + `sources.json` · Tempo: cada ficheiro com o seu `when` · o resto —.

## 7. U-WL-MEDIA-BUILD (+ U-TL-CONVERT do Tempo) · M · sem Unity · onda 1
**Fez** (✓ eff8a5f): `tools/wall_content/media_build.py`: `SourceMedia/` + `READY.json` → `Content/Media/` + rascunhos de registo (juntados ao correr de novo); atlas de flipbook, stacked-alpha (alfa VP9), verificação GLB, Vorbis e o LUT de cobalto; 20 testes.
- 🟢 Separada em duas (30 Dez): a parte da média é nossa e corre já (`rounds/U-WL-MEDIA-BUILD.md`: `tools/wall_content/media_build.py`, só escreve em `--out` enquanto o Unity está ocupado); a U-TL-CONVERT (lugares, eras, `time.json`) é do Tempo, espera a U-TL-SOURCE e importa este módulo.
- Até a U-TL-CONVERT existir, corre-se o `media_build.py` sozinho.
- Os ficheiros de saída numeram-se `nn` pela ordem dos nomes das fontes; se essa numeração fica fixa entre corridas decide-se no fecho 1.
- 🔵 **GR1** (30 Dez, 14:29): **nem sempre se passa uma imagem ao azul da parede**; também se pode dar vida à parede e iluminá-la até ficar igual à imagem. Na Média, a barra de transparência da imagem sobre a parede passa a **barra de direção da fusão** (foto ↔ parede): de um lado a foto vira azulejo (o LUT de cobalto, com o esticar de níveis por percentis antes, `gr/engraving_02_lut`), do outro a parede ganha a cor e a luz da foto. Dono: Média; o desenho vem com o `flow.md`.
- **7 dim.:** Código `tools/` · Dados: `Content/` + registos · Tempo: `when` passa da fonte ao registo · o resto —.

## 8. U-MD-RECORD-2 · o registo da Média · L · sem Unity (dono: Média) · onda 1 · `rounds/U-MD-RECORD-2.md`
![agora](study/img/v4/e2_photo_premium.jpg)
**Construída** (relatório em `rounds/U-MD-RECORD-2.md`, testes no fecho 1): o registo Unity ganhou os campos do contrato (`record_contract.md`), as linhas 5.1 e as verificações 9.2.
- **Campos:**
  - `still`, `fallback` (a receita gémea), `make`, `evidence {kind, sure, how}`, `review`, `tier`, `inputRights {scope, clean}`;
  - `kind` + `flipbook`, `clip3d`, `layers`, `sprite`, `sound`, `model`, `pieceset`, `plate` (+ `canvas.stop`); `role`; `play` (como se toca: fotogramas, fps, grelha, alfa…; o `format` de topo continua a ser o tipo do documento); `timing`;
  - `world.blend {grout, palette, frame0}`: a orla nunca vem no registo (é token do kit) e `palette` é só o id de uma paleta do kit; `then_now.now` em `panorama` e `video`.
- **Verificações** (avisam, nunca bloqueiam): sem crédito · a mexer sem gémeo · flipbook > 2048 px · clip > 8 s · 2 vídeos num uso · reconstrução sem «Como sabemos» · portal sem região `window` · sem `when` · académico → relatório.
- 🟢 Antes de qualquer cliente; a Média é dona.
- 🟢 `world.match` é o único «onde fica».
- **7 dim.:** Código `Media/Runtime/Data/*` · Editor 5.1 (só leitura até à ronda 18) · Dados: é o assunto · Tempo: `when` é o único campo de anos · o resto —.

## 9. U-WL-ELEMENTS · nível 2 · L · sem Unity · onda 2
![agora](study/img/v4/e7_sai_premium.jpg)
**Faz:** generaliza os leitores da fatia: um por tipo de arte, todos com o mesmo alvo, deixa, guarda e orçamento, um gémeo e um `still`.
| Elemento | Toca | Notas |
|---|---|---|
| flipbook | atlas em cartões com `depth_cm[]` | fogo na pedra; fumo a 2 / 6 / 12 cm (`on-wall`) e, no cinemático, colunas até ~80 cm acima da moldura e ~30 cm para fora (`breakout`) |
| vídeo | stacked-alpha numa região, orla, juntas por cima | onda, cais; os salpicos da onda passam a moldura em `breakout` |
| clip | glTF ou VAT (VAT só depois do tablet) | telhado a cair |
| camadas | `layers.json`, `depth_cm` (também negativos) | barco e figuras a sair |
| multidão | atlas + `path` | gente a fugir |
| modelo 3D | GLB rigado, luz do kit, material de vidrado | cavalo, carroça |
| som | Vorbis por componente, cama por época | sinos, abalo, mar, fogo |
| **háptico** | padrões em tokens (`quake-rumble`, `aftershock`, `wave-hit`; Reduced = 1 pulso), pelo caminho háptico do kit (`UiCueService`) | lê `sound.vibration`, `sound.haptic_strength` |
- **Gémeos:** fumo em esferas; onda = placa de espuma Hokusai empurrada pelo rio.
- **Estudo:** `MeatMotion` (para arrastar um momento), `unity-mesh-fracture`, «interior mapping» para os vidros.
- **7 dim.:** Design: sem argumentos de aspeto; tokens de profundidade e hápticos · Código `Kit/Players/` · Editor 1.2.7 › Elementos · Dados: o contrato (ou ficheiros crus até à ronda 7) · Definições: `sound.*`, `motion.reduce` · Navegação — · Tempo: toca o registo cujo `when` cabe.

## 10. U-WL-COMPONENTS · nível 3 · M · sem Unity · onda 2
![agora](study/img/v4/e3_vento_premium.jpg)
**Faz:** os componentes da tabela dos níveis, como dados do kit (`Kit/Components/*.json`: elementos + papéis + tokens).
- Cada um tem a forma cinemática e a pré-visualização pela regra (só os de 1700 afinados à mão).
- **A R8 «Construção» entra aqui**: grelha a desenhar-se, arcada a subir por fiadas, andaime, pó.
- 🔵 **«Peças»** (partir e construir; ver «O partir e o fogo com vida», ronda 5): generaliza o trilho da fatia; a R8 «arcada a subir por fiadas» é este componente em `build`.
- 🔵 **«Fogo (vida)»**: um componente, a curva `fire-life` (F1), com área + ignição + início + fim, ou um troço (F3); um avaliador `LifeCurve` para todos os fogos.
- **«A tela sobe»** (da 5b) é também um componente deste nível.
- Todos correm sobre as duas bases (mosaico e tela).
- Construídos ao nível dos BF escolhidos.
- **7 dim.:** Design: componente = elementos + tokens · Código `Kit/Components/` · Editor 1.2.7 › Componentes · Dados: do kit, nunca por parede · Definições: `motion.reduce` · Navegação — · Tempo: a pré-visualização segue a hora (velas à noite).

## 11. U-WL-STAGE · desenhadores, assentos e momentos · M · sem Unity · onda 1 · `rounds/U-WL-STAGE.md`
![agora](study/img/v4/e4_luzes_premium.jpg)
**Faz:**
- **Desenhadores:** `Templates/` (Surface, Light, Lift, Sway, Particles, Model), chamadores finos do kit no `EffectDirector`.
- **`MomentRule`:** a lista `{show, at_s, for_s}` → diretor; o endereço é um uso, um item (`m:`) ou uma paragem (`t:`), o mesmo verbo do Guia.
- **Leitura e sinais:** `wall.life` lida; `InView`, `CardOpen` e `PlantedFrameMs` postos.
- **Dados da LivingRoom:** `wall-life.json {uses, moments, budget}`.
- **Os assentos do dia, pela porta `WorldLayers.Seat`:**
  - **à frente** (Floating, até `on-wall`);
  - **acima** (Floating, `breakout`, só no cinemático: fumo, brasas, salpicos sobre a moldura);
  - **em baixo** (apontar abaixo da linha do rio abre a água: peixes, a quilha do barco da época, destroços depois da onda; porta do `under-river.js` do Lab, agora deste domínio);
  - depois do dia base: **atrás** (o rio como janela, com o estêncil do portal), **pontas** (oceano a oeste) e **à volta** (360 no ecrã, do Contentor).
- **Onde assenta cada coisa:** repaint/fluxo/brilho → Surface; partículas/cacos → Floating; clip/modelo → Opaque 3D.
- **Parede perdida:** pausa e desvanece em 1 s.
- **Repaint:** um só desenhador (foto de hoje, R2, remendo do Tempo; 🔵 v5); também desenha sobre a foto.
- 🟢 Os papéis são os do código (`window, lamp, river, sky, tree, sail, piece`, `outline`) + `building, path, figure`. Um só `window` para portas e janelas. São escritos pelos Marcadores (U-REGION-1) ou pela fixture; esta ronda só os lê.
- 🟢 O aspeto do lugar destacado é dos Marcadores (Spotlight, 🔵 29 Dez); a R6 só junta o efeito.
- **7 dim.:** Design — · Código `Templates/`, `MomentRule`, a porta do rio · Editor 3.1 › On the wall › «Under the river» (On · Off) · Dados `wall-life.json`, `regions[].role` · Definições `wall.life`, `motion.reduce` · Navegação: parede a tocar → lugares em `WallAnimating` · Tempo: **a pré-visualização de 1700 nunca toca depois de 1 Nov 1755, 9h40**; cada assento e camada com `when`.

## 12. U-WL-LOOK · fecho 1 · L · Unity · ciclo, 3-5 Jan
![agora](../../../TestEvidence/rounds/U-LIFE-KIT-1/four_looks.jpg)
**Faz:** o agente Unity compila tudo o que a onda 1 e a onda 2 já tiverem (5, 5b, 9-11 e o que houver), corrige o que parte, tira os prints de tudo o que mudou e manda as correções para os donos em paralelo. Afina **só o que a fatia não afinou**, componente a componente contra o BF (mosaico) e a folha da 5b (tela). Também:
- monta a árvore de 4 níveis no 1.2.7, com o interruptor de patamar;
- acaba numa folha por componente (Unity | BF | v4).

**O que tem de ficar bem** (a lista de correções do kit; crítica de 30 Dez):
| Receita | Kit hoje | Correção |
|---|---|---|
| R9 | retângulos cinzentos + rabiscos | fendas pelas juntas, depois pelo vidrado; cacos da cópia com buraco escuro e sombra |
| R5 | juntas a ondular | fluxo só no rio, poucos px, juntas por cima, direcional |
| R7 | halo branco, fantasma | alfa pré-multiplicado, remendo, sombra |
| R10 | malva liso | rampa (sombras azul-violeta, luzes quentes) + janelas |
| R4 | mancha laranja | luz nas janelas pintadas, contra a cópia escurecida |
| todas | marcadores por cima | capturar em `WallAnimating` |
- **A cópia contra a câmara:** exposição e tom seguem a luz estimada do ARCore; grão igual ao da câmara; orla suave. Um print «cópia sobre a câmara» por ato.
- **Prints:** Premium + Playful × claro + escuro, Low, palco da foto, pré-visualização e cinemático. Provas: juntas paradas, sem tinta lisa, laço sem costura, sombra de contacto, Reduced parado.
- **7 dim.:** Design: os tokens novos · Código `Kit/**` · Editor 1.2.7 (árvore + interruptor) · Dados: fixture · Definições: `sound.vibration` · Tempo: a fixture toca 1700, 1755 e hoje · o resto —.

---

## O dia de 1755
- 🔵 O dia completo, cinemático, com todos os critérios wow (30 Dez). É o E3 «A cidade no tempo» do Lab (c.1700 → 1755 → 1758 → hoje), feito a sério no Unity.
- **A cena:** `scenes[] {told_at, sensitive, min_age, acts[{stop, media, line, calm_still}]}` encadeia 4 momentos.
- **A moldura:** Show me / Just tell me, Reconstrução + Como sabemos, Skip, humor solene, aviso sensível + idade mínima.
- **O relógio** anda com os atos, e os marcadores e a galeria seguem-no.
- **A porta para uma data** é o E9 «Uma data na parede».
- 🔵 Os momentos chamam-se **moments** (Lab, índice 6.3).
- 🔵 Tragédia: sem onomatopeias; em Playful, nuvens e marcas de tremor. 🟢 Em Reduced, o háptico é 1 pulso.

## 13. U-WL-DAY-1700 · a vida antes · M · sem Unity · onda 2
![agora](study/img/v4/e5_rio_premium.jpg)
**Faz:** o 1.º ato, ao nível do BF-1: «um dia em 1700».
- **Na parede:**
  - luz R10+R4 do dia para a noite;
  - janelas e candeeiros, cortinas e árvores ao vento;
  - barcos no rio e gente do painel a andar (só cobalto);
  - a Ribeira das Naus, com um navio a descer à água;
  - a Ópera do Tejo acesa (estreia a 31 Mar 1755);
  - peixes debaixo do rio.
- **Pré-visualização:** o mesmo conjunto corre quando a parede está à vista e o relógio está entre 1700 e o momento do sismo.
- 🟢 A «manhã de 1 de Novembro» é a viagem pelas horas do zoom do Tempo; a régua fica do Tempo.
- **Refs:** `refs/a06`, `refs/a09`, `so/g_pentiment_02`, `so/g_kcd2_02`, `so/g_ghost_of_yotei_01`.
- **7 dim.:** Design: componentes de 1700 sem argumentos · Código: — (`MomentRule` é da ronda 11) · Editor: a linha Momento (ronda 18) · Dados: `moments[]` «A vida em 1700» + `uses[]` ambiente · Definições: `wall.life`, `sound.*` · Navegação: Explore › Moments, ▶ · Tempo: c. 1700 → 31 Out 1755 ao entardecer.

## 14. U-WL-QUAKE-1 · sismo, maremoto, incêndio · L · sem Unity · onda 2
**Faz:** «The earthquake» (registo `w:` de 40 s com transcrição, 🔵 MD-633). A fatia (ronda 5) cresce para três atos sobrepostos que ficam (os escombros e o fumo não acabam), ao nível dos BF-2..4, sobre as duas bases. Se a arte se atrasar, sai com os gémeos.
| s | Ato | Na parede | Relógio | Refs |
|---|---|---|---|---|
| 0-16 | **Sismo:** missa, velas, sinos → abalo, fendas, cacos, **edifícios partem e caem em escombros** → pó num raio âmbar; fumo acima da moldura | a fatia (ronda 5) + «partir» | 9h40 | `dev05`, `dev06`, `refs/q03`, `so/g_ac_rogue_1755_01` |
| 14-26 | **Água:** o mar recua, a onda entra no Terreiro do Paço, salpicos passam a moldura, barcos inclinam, gente foge; destroços e peixes debaixo do rio | R13 (gémeo: espuma + fluxo; vídeo = melhoria) + multidão + háptico `wave-hit` | ~10h20 | `refs/a01`, `refs/q01`, `refs/q14` |
| 22-36 | **Fogo:** as velas pegam fogo às igrejas; cada fogo vive a sua curva (pequeno → pico → fumo); a massa de fumo cresce, iluminada por baixo, e fica | «fogo com vida» + `breakout` + tremura âmbar + brasas | tarde → dias | `dev04`, `refs/q05`, `refs/a03`, `so/g_plague_tale_requiem_01` |
| depois | **Como sabemos** (coda, ou toque no chip) | gravuras ao lado, 4-6 s, com o chip «Gravura · 1757 · exagera a onda» e o estudo de 2019 | — | `refs/q08`, `refs/q09`, `refs/a07` |
- **Calm/Reduced:** 3 fotogramas (velas, onda, ruínas debaixo do fumo). A cena conta sozinha no orçamento; ≤ 1 descodificador.
- 🟢 **Verdade:** os tempos de Santos et al. 2019 (J. Mar. Sci. Eng.) e de Baptista et al. 2011 (NHESS 11:3319).
- **7 dim.:** Design: R4, R9, R13, R14 sem argumentos · Código: `QuakeRule` (abanão, fendas por segundo, fotogramas Calm) · Editor: a linha Momento · Dados: `moments[]`, `scenes[]` · Definições: `motion.reduce`, `sound.*`, `sound.vibration` · Navegação: o relógio anda com os atos · Tempo: 1 Nov 1755, 9h40 → dias.

## 15. U-WL-CLOSE-2 · fecho 2 (o dia inteiro, as duas bases) · L · Unity + prova curta · ciclo, 6-8 Jan
**Faz:** compila a onda 2 e as correções do fecho 1, corrige o que parte, prints do dia inteiro nos 4 looks, nas duas bases, + o palco da foto. Revisores de prints em paralelo → correções nos donos em paralelo. Uma prova curta no tablet com o pico mais pesado (≤ 15 min).
- **7 dim.:** Código: compilação · Tempo: os quatro atos movem o relógio · o resto: prints.

## 16. U-WL-REBUILD · reconstrução → hoje · M · sem Unity · onda 2
![agora](../../_4.2_TileStories_Lab/hero/H7/act3_plan_1756.jpg)
**Faz:** o 3.º e o 4.º atos, ao nível do BF-5 e das folhas da tela.
- 🔵 **Espreitar para dentro** (30 Dez, 13:03): a reconstrução vê-se de frente, mas o visitante aproxima-se e olha de cima para dentro da cidade a crescer.
- **Sub-fatia do Contentor, `U-WL-REBUILD.PEEK`** (dentro desta ronda, com Paths próprios em `Wall/Runtime/Panel/World/`): a janela por estêncil (URP Render Objects, refs 0-15), `DioramaContent` (grelha deslocada 256 × 128 + 2-6 cartões), a profundidade «atrás» só para o conteúdo da janela, e no Editor o conteúdo da região `window` passa a 360 · **diorama**. Sem AR, o giroscópio move o olho. `motion.reduce` Reduced → só a vista de frente. Confirmar no fecho 1 o bug do portal branco com a oclusão ligada. Conforme SP5.
- **Reconstrução:**
  - a grelha das plantas de 1756 desenha-se sobre as ruínas;
  - as arcadas sobem por fiadas (R8, da ronda 10; paragem 1758);
  - a cor volta (R1);
  - a estátua de D. José chega em 1775 (o cavalo Meshy).
- **Hoje:**
  - a foto de hoje cruza no sítio (R2);
  - as janelas passam à **luz de hoje** (token);
  - 🟢 a ponte 25 de Abril (1966; «Ponte Salazar» até 1974) aparece na faixa do rio, como ele pediu («se o ano for hoje»). É um recorte com crédito até haver a cena-base, e uma exceção à ordem do Tempo, combinada com ele. O aspeto julga-se no BF-5.
- **Refs:** `H7/act3_arrival_statue_1775`, `H7/act4_today_*`, `refs/n04`, `dev07`, `tl/preview_wall_by_year.jpg`.
- **7 dim.:** Design: R8, R1, R2; o token da luz de hoje · Código: o leitor da luz de hoje (ano → token) · Editor: a linha Momento · Dados: `moments[]` «A reconstrução», registos `H7/act3_*`, `act4_today_*` · Definições: `media.compare` · Navegação: a última paragem fica até ⌂ · Tempo: 1756 → 1758 → 1775 → hoje.

## 17. U-WL-PLAY · o dia a pedido · M · sem Unity · onda 2
**Faz:**
- **O caminho:** Cartão › Animate › Wall (md-14) → ▶ → `WallLifePlayer.Fire` → a parede toca com a doca md-29 (`TsSheet` + `TsReadAlong` + `TsChip`) → ■ ou ‹ devolvem a parede «como a deixaste».
- Explore › **Moments** abre os 4 atos.
- Fora de um momento corre a pré-visualização.
- 🔵 Onde se pede o wow: Card › Animate › Wall → ▶ → doca (MD-255/267); a vida ambiente não tem página.
- **7 dim.:** Design: kit sem argumentos · Código: `WallLifePlayer` · Dados: `uses`, `moments` · Definições: `wall.life` · Navegação: um estado da parede (`PathPage`), nunca uma página; o relógio fica no último ato até ⌂ · Tempo: uma paragem do relógio abre o seu momento · Editor —.

## 18. U-WL-EDITOR-0 · Add life + Momento · S · sem Unity · onda 2
![agora](study/img/v4/ed_poi.jpg)
**Faz:**
- **«+ Add life» (3.3.5):** receita (miniatura) → alvo → deixa → anos → ▶, em 3 cliques.
- **Importar:** largar um ficheiro → registo + encaixe automático pela homografia; «Match 3 points» só se falhar.
- **A linha Momento:** uma lista ordenada `{show, at_s, for_s}`, com ▶ a partir de qualquer linha. É o compositor mais barato, e assim ele compõe animações sem JSON.
- O aspeto nunca se escolhe aqui (fica no 1.2.7).
- **7 dim.:** Design: linhas do kit · Código: `Wall/Editor`, `PoiEditor` · Editor: 3.3.5, Momento · Dados: `uses`, `moments`, registo · Tempo: «Anos: 1755 · da paragem» · o resto —.

## 19. U-WL-ITEM · então → agora num item · M · sem Unity · onda 2
**Faz:**
- O pintor do item (`AnimationOverlay.Painter`) é o mesmo desenhador numa RT.
- `animation.preset` = id de receita; R2 + R7 no item Torre.
- **Então → agora:** ON (a peça com a linha de arrastar) e AS (a parede vira a foto de hoje). Três gestos: o relógio, a lupa do Tempo e o varrimento.
- 🔵 Animate no item toca no sítio (MD-139/153); as simulações 3D sobrepõem-se à página do 3D (MD-49).
- 🟢 O print do então-e-agora ON da Média vem antes de se julgar o AS.
- **7 dim.:** Código: `AnimationOverlay` · Dados: `world.match`, `then_now` · Definições: `media.compare` · Navegação: Card › Animate › Wall «Then & now» · Tempo: o par segue o relógio · o resto —.

## 20. U-WL-GUIDE · o que o Guia dispara · S · sem Unity · onda 2
**Faz:**
- uma só porta (`w:<lugar>/anim/<id>`, `w:wall/<id>`) → `WallLifePlayer.Fire` com a deixa `step` (forma cinemática);
- o tour lê `on_wall*`;
- o holofote `Told` → R6;
- o Ask leva as receitas que estão a tocar.
- 🔵 O Guia mostra, anima e pousa com o mesmo verbo (MD-188/189); 🔵 a voz ganha sempre (MD-506/527).
- **7 dim.:** Código: `GuideScript.cs` · Dados: `on_wall*` · Navegação: o passo do tour · Tempo: o passo pode mover o relógio · o resto —.

## 21. U-WL-FINAL · correções, prints, testes finais · L · Unity · ciclo, 9-10 Jan
**Faz:**
1. Compila as últimas correções.
2. O dia inteiro nos 4 looks, nas duas bases + a app real + o palco da foto.
3. Revisores de prints em paralelo → últimas correções nos donos.
4. Testes finais, uma vez.

Para a sessão com utilizadores (tablet): `ARAnchor` na pose da imagem, várias imagens de referência, `arcoreimg` ≥ 75, ms por componente.

---

## Compose do visitante · parado
![agora](study/img/v4/cmp_base_premium.jpg)
- 🔵 **D3** (30 Dez): fica como está, sem mais tempo agora. Antes de o implementar, confirma-se se cresce:
  - integrar as simulações, animações e tokens, para o visitante compor;
  - stickers, música e localização, como numa story ou reel.
- 🔵 **C10** (30 Dez): o visitante recebe **praticamente todo o conjunto** de itens, componentes e simulações para compor; um fotograma da tragédia pode ser postal.
- 🟢 Nos fotogramas de 1755 a forma é solene: sem Celebrar, com o carimbo «Lisboa · 1 Nov 1755», sem autocolantes. Nos outros, stickers e música à vontade.
- 🟢 **A forma de uma composição = um momento** (`{show, at_s, for_s}[]`) + os extras do Compose (base, recorte, stickers, música, localização, texto). Assim, dar-lhe o conjunto inteiro sai de graça e nada nas rondas 9-17 muda.
- 🔵 O Compose fica no Álbum, último nível, nunca na barra; em todos os itens menos o 360. O conteúdo é o de `_4.12`: postal, selfie com Azu, cartão da visita, clip de 10 s, desafio do mês.

## Depois do dia base
🔵 **ER2, ER3 e D12 avaliam-se depois de o dia base estar feito e wow** (30 Dez, 13:03); as recomendações ficam escritas para essa altura.
### Outras épocas
- **Uma época muda conteúdo, nunca código:** outro registo pela mesma receita, outros usos ambiente, outra luz e outro som.
- Cada época é uma paragem nas eras do Tempo. As paragens novas (1807, 1910, 1962-66, 1974) entram no `time.json` do Tempo.
- **Falta ainda:** 1974-1998.
| Época | Parede | Zona | Lugar | Item |
|---|---|---|---|---|
| c. 1800 | 29 Nov 1807: a frota da corte enche o rio e sai | Belém: a frota passa a Torre | 1834: os conventos mudam de estado | gravura do embarque |
| 1910 | 4 Out: os cruzadores disparam sobre o Palácio das Necessidades | Aterro: vapores e elétrico | Paços do Concelho, 5 Out: a bandeira sobe | fotos de Benoliel (PD) |
| Estado Novo | 1962-66: a ponte cresce | Belém 1940: a Exposição; o Padrão em pedra em 1960 | Carmo, 25 Abr 1974: cravos | só texto e fotos |
- 🟢 **Luz e som por época:** chama até 1848 · gás de 1848 a c. 1930 · elétrica depois. São tokens `light-{flame,gas,electric}` e o uso nunca escolhe. O aspeto de cada faixa vê-se em prints na ronda das épocas; até lá, chama, e a luz de hoje no fim do dia.
- **ER2** · Por que ordem entram as épocas novas. **Julgar em:** a folha BF-E1..E3 (por fazer, ≈ $0,60) ao lado de `refs/n03_lisbon_1919_view.jpg`, `refs/n01_aerial_belem.jpg`. 🟢 **Recomendado: 1807 (reusa os navios do painel) → a ponte do Estado Novo → 1910.**
- **ER3** · Os momentos sensíveis (regicídio, guerra colonial, repressão) ficam só ao nível do item: texto, foto, humor solene. O 25 de Abril pode ser festa (cravos; nunca a gravação de «Grândola»). **Julgar em:** `v4/e9_sismo_premium` ao lado de `v4/cmp_celebrar_premium`. 🟢 **Recomendado: sim.**

### O mundo à volta (casa única do Cristo Rei, da cena-base e dos marcos)
- 🟢 **A cena-base de Lisboa** é o único caminho para «hoje», para as ruas e para «à volta». É uma cena Blender feita com:
  - LiDAR DGT (CC BY) + OSM/Overture;
  - mapas históricos georreferenciados (CML 1780, Folque 1856-58, Silva Pinto 1904-11, Harvard 1785/1871, Museu de Lisboa antes de 1755 sobre 1758);
  - batimetria EMODnet e ortofotos de 25 cm.
  
  Dá a linha do céu do olho do pintor, as ruas por época a desembocar entre fachadas (nunca um mapa colado), a parede a deitar-se e virar mapa por 3-4 s, o oceano a oeste e massas «então» por ano.
- **À volta, atrás do visitante:** Almada, Caparica e o **Cristo Rei** (1959), só como 360 no ecrã, nunca pintado sobre a sala. Dono: Contentor. O Cristo Rei sai da faixa do rio na `tl/` (fica com o Tempo).
- 🟢 **Os marcos** (o `when` de cada um esconde-o antes de existir):
  - Torre: a nossa, só académico (caminho limpo: as 74 fotos CC0/CC BY/PD + captura própria);
  - Cristo Rei e Carmo: Sketchfab CC BY;
  - Padrão: Sketchfab CC BY dizimado (efémero 1940-43, em pedra 1960);
  - ponte: feita no Blender (nome e tabuleiro de 1999 mudam com o relógio).
- **As gravuras de época** ficam numa reserva indexada pelas eras do Tempo.
- 🟢 Google só, no máximo, numa vista ao vivo «hoje, de cima» no ecrã, com rede (ver «Licenças»).

### O portal · uma janela que abre para um 360 (R12) · M
- **Como funciona:** uma porta ou janela brilha. Toque → «Look through» → o 360 com paralaxe; pinça = Step in → 360 Full. Escolha de época: 1700 · 1755 · hoje.
- O mesmo estêncil serve o assento «atrás».
- 🟢 O portal é a peça janela de 🔵 MD-216, numa região `window` (Contentor). O acabamento é daqui.
- 🟢 Street View só ao vivo, nunca guardado. O tour DGPC da Torre (79 nós) precisa de licença (fora 6).
- **D12** · «Então → agora contínuo» no 360: (a) uma viagem pelo relógio (o 360 cruza quando o relógio passa) ou (b) avançar pelos nós do tour. **Julgar em:** `refs/q07_before_after_1755.jpg`, `dev10`, `refs/n04_aerial_praca_comercio_baixa.jpg`. 🟢 **Recomendado: (a); (b) depois, como modo do tour.**

### Outras rondas
- U-WL-DEPTH · M (os assentos atrás, pontas e à volta).
- U-WL-MOMENTS · M (6.3; E1 «A parede acorda»; E2 «A parede ganha vida» e o show por época).
- U-WL-EDITOR · M (3.1.5, 3.2, Make media, 5.1 Blend + Review queue; sai `EffectUse.intensity`).
- U-WL-WATER · U-WL-MORE (🔵 1 vídeo de vida na parede) · U-WL-QUAKE-2 (VAT) · U-CITY-BANDS (Tempo) · U-AL-COMPOSE-0/1 · U-WL-CLOSE.
- **O filme 1755** (60-90 s): animática → aprovação → planos → upscale. 🟢 720p num pacote remoto. 🟢 A música é domínio público numa gravação CC0; os termos do Eleven Music excluem filme.

## Limites
É deste domínio: tudo o que mexe na parede (parede, zona, região, lugar) e num item, as simulações, o developer a fazê-las, o motor do Compose e o «debaixo do rio».
**Não é daqui:**
- estados e aspeto do lugar destacado (Marcadores);
- o ano, a lupa e as faixas (Tempo);
- as páginas da Média;
- pousar no mundo, os palcos sem AR e o 360 «à volta» (Contentor);
- a página do Compose (Álbum);
- as camadas do mapa de hoje (Geo);
- o passeio sonoro (Lab, sem dono: o Architect nomeia).

## O que o developer faz fora
1. **Nada a comprar.** Usa as contas que tem: ElevenLabs Creator, Azure F0, Gemini, fal, Blender 5.2 + MCPs. O Meshy começa pelos modelos grátis dele, em pose T/A.
2. **Custo estimado:** ≈ $8-12 + ~2.100 créditos ElevenLabs, com teto de $10/mês por fornecedor.
3. **Ver e corrigir:** os prints de cada fecho (3-5 Jan, 6-8 Jan, 9-10 Jan) e as folhas da tela (5b) e do partir/fogo quando os estudos chegarem.
4. **Backup:** depois de média nova, `robocopy /E` da `TileStories/SourceMedia` para o OneDrive › `TileStories_backup/SourceMedia` (P6).
5. **Tablet:** ligar para as provas curtas (≤ 15 min): a de U-AR-PKG (`TestEvidence/rounds/U-AR-PKG/tablet_probe.md`), a da fatia e a do fecho 2. Tirar uma foto do painel no tablet, e as fotos do rio a partir do ferry.
6. **Cartas, em fevereiro:**
   - BNP;
   - Arquivo Municipal/CML (fotos de 1933-60, termos dos mapas);
   - Museu de Lisboa (maqueta);
   - Cidade 3D pré-terramoto;
   - DGPC (tour da Torre);
   - o dono do painel (derivados de IA).
   
   Uma visita ao Quake. Se quiser a Torre limpa, um dia de captura.
7. **`rust-blender-mcp`** num só ativo, quando o líder pedir. O Sculta fica fora; o Rust3D revê-se em 6 meses. As chaves só em `.secrets/keys.env`.

## Em falta
1. A fonte da página v4 não está no disco.
2. `EffectUse.intensity` e o 5.1 «New look…» guardam aspeto por parede até à U-WL-EDITOR.
3. O Paço não está no Panorama e a Torre não tem registo: dependem da ronda 6b.
5. Por medir no tablet: a frente da tela, o diorama do espreitar, a deriva do Immersal na borda da janela, o alinhamento da cópia nos azulejos reais.
6. O Nano Banana 3 (máscaras, camadas) vem de uma só fonte secundária: experimentar na 6b antes de contar com ele.
4. O Cristo Rei está na faixa do rio da `tl/`; o dono é o Tempo.

### Notas
