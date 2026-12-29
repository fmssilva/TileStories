# Cartão de detalhe · v1
Estado: plano do líder de domínio (28 Dez), por validar. Maquetas decididas: `screens/` (17 prints, `screens.json`).
O cartão de um lugar: a folha (Peek · Half · Full), a cabeça, o herói, o painel do Guia, os blocos por secções, a barra, o Mini e o cartão na parede.

**Regra deste doc (dele, 28 Dez):** o cartão só constrói o que é dele. O que outro domínio já tem (página do item e galeria da Média, Mini, Guia, contentor no mundo, barra, cabeça, esqueletos de página) entra no cartão como **pré-visualização** ou **chamada** para esse dono, nunca como cópia. Nenhuma vista do cartão se porta para o kit sem primeiro dizer quem é o dono da sua função (`python tools/owner_lint.py --who "<função>"`).

**Este é o único doc do Cartão.** As decisões vêm de `_4.2_TileStories_Lab/design_review/decisions/detail-card.md` (DC), `card.md` (CA), `wall-panel.md` (WP), `domains/media/_media.md` + `domains/media/arquivo/decisions.md` (MD), `domains/navbar/` (NB) e `domains/guide/_guide.md`; a mais recente ganha (também em parte). A auditoria de 28 Dez passou para `arquivo/merge_audit.md`; as correções a ela estão no §3.3.

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`, e cola o print por baixo. Sem nota = fica como está.

## Estado por bloco
| # | Bloco | Dono | Unity hoje | Próxima ronda |
|---|---|---|---|---|
| 1 | Folha e paragens (Peek · Half · Full) | kit `TsSheet` (o cartão é cliente) | ✓ U-CL-CARD-SHEET, U-CL-CARD-MOTION | R8 (papel → `TsSurface` sheet) |
| 2 | Cabeça (✕ · título/caminho · Ecrã‖Parede · ⌄) | kit `TsTopBar`; caminho = Nav bar | ✓ U-CL-CARD-2 | — |
| 3 | Herói (`header`) | cartão | ✓ DC-325; até à faixa (DC-329) ✗ | R9 (U-DC29 p1) |
| 4 | Painel do Guia depois do herói | Guia (`GuidePanelHost`, AppShell) | ✓ U-DC4..28 | — (domínio Guia) |
| 5 | «See it as» | cartão (interesses da parede) | ✗ | R10 (U-DC29 p2) |
| 6 | About: factos, «Its life», texto, «Did you know?», citação, estado, passos, amostras, ações | cartão | ✓ no kit (B1) | R8 (px → tokens) |
| 7 | **Pré-visualização da Média** (Best of · faixa · uau) | Média (regra `MediaHighlightsRule`) · vista no cartão (`MediaPreviewView`) | ✓ U-MD12, U-MD4b | R2 (passa a ser o único bloco de média) |
| 8 | Blocos de média do autor (galeria ×4, zoom, pontos, vídeo, antes/depois, 3D, 360) | **Média** (página do item, galeria) | duplicados; portados em B3b1/B3b2 | R1 dados → R2 apagar |
| 9 | Guia áudio (`audio_guide`) | **Média** (registo áudio, página, Mini) | duplicado (B2, B3b1) | R3 |
| 10 | Histórias (story, timeline, person, capítulos, comparar, diálogo) + «Stories here» | cartão (não há domínio Histórias) | ✓ no kit (B2, E1, E2a); prateleira ? por conferir | R4, R5 |
| 11 | Imagens e vídeo dentro das histórias (elementos) | cartão (ilustração); o toque é da Média | adaptadores (E1); o toque abre um visualizador próprio | R4 |
| 12 | Vista cheia de um bloco (Takeover) | cartão, sobre o esqueleto `TsScrollPage` | `PageView` + `TsScroll` + arrasto próprios | R6 |
| 13 | Jogos (pergunta, sondagem, recolher) + «Was this useful?» | cartão até ao domínio Jogos (DC-98) | ✓ no kit (B1, B2) | R8 (só px) |
| 14 | Visitar (info prática, onde na parede, mapa de hoje, relacionados) | cartão até ao domínio Visitar (DC-98) | ✓ no kit (B3a, B3b) | R8 (só px) |
| 15 | Ar (`show_on_wall`, `place_in_ar`) | chamadas ao contentor no mundo / 3D da Média | ✓ no kit (B3a) | R2 + pergunta 3 |
| 16 | Pé: «Learn more» · Fontes · «Suggest a correction» | cartão | Fontes ✓; «Learn more» ? por conferir | R8 |
| 17 | Barra do cartão | Nav bar (`TsNavBar`) | ✓ `NavBarView` já é `TsNavBar` | R7 |
| 18 | Outros elementos de navegação (7 + 3 bases) e o menu | — (sem maqueta, sem linha do Editor) | código «kept for a later rebuild» | R7 (pergunta 2) |
| 19 | Mini do cartão | kit `TsMini`; o som que toca = Média | `CardMiniFace` com ramo de áudio próprio | R3 |
| 20 | Cartão na parede (tablet) | contentor no mundo | ✓ U-CL-CARD-WORLD; ainda abre o visualizador de imagem por `OpenTakeover` | R6 |
| 21 | O Guia a mostrar no cartão | Guia + kit (`TsShowFrame`); alvos = `CardShowTargets` | ✓; zoom de pormenor dentro do cartão (`CardShowMark`) | R6 |
| 22 | Tamanhos e cores (`CardTokens.uss`) | tab App (tema) | 91 nomes | R8 (apagado) |

## Plano por rondas (por esta ordem)
| # | Ronda | Tam. | Faz | Prova no fim | Depende |
|---|---|---|---|---|---|
| R0 | U-TOOLS-OWNER | — | ✓ feito: `tools/owner_lint.py`, `tools/owners.json`, `tools/owner_lint.baseline`; falta só renomear as etiquetas da baseline (§3.4) | `owner_lint` verde | — |
| R1 | **U-CARD-MEDIA-DATA** | M | o que os blocos de média guardam passa para os registos da Média; cada lugar ganha a lista `media.items` explícita | página do item de cada registo movido, 4 looks; galeria do lugar igual antes/depois | — |
| R2 | **U-CARD-MEDIA-PREVIEW** | M | o cartão fica só com a pré-visualização da Média (Best of · faixa · uau); os 7 tipos de bloco de média e as suas vistas saem; Média na barra abre a galeria mesmo sem blocos | cartão da Ribeira com o Best of (md-25), toque → item → ‹ no mesmo sítio, 4 looks | R1 |
| R3 | **U-CARD-AUDIO-MINI** | M | o bloco Guia áudio sai (é um registo); o Mini do cartão mostra o som da Média; leitura `Card*` → `Media*` | md-24 Mini, md-04 áudio, dc-06, 4 looks | R1 (∥ R2: ficheiros diferentes) |
| R4 | **U-CARD-ELEMENT-TAPS** | S | imagens das histórias: toque → página do item (se têm registo); o visualizador do cartão sai | dc-14 → item → ‹ na mesma página da história | R2 |
| R5 | U-CL-CARD-3 E2b | S | texto das histórias: lista → `TsList`, nota → `TsNotice`/`TsPanel`, `ElementMotion` → `UiMotion.Enter`, capitular em tokens | dc-14, 4 looks | — (válida como está) |
| R6 | **U-CARD-FULLVIEW-PAGE** | M | vista cheia de um bloco no esqueleto `TsScrollPage` + `TsTopBar.Filters` + `TsPageLink`; `OpenTakeover` sai de todos os anfitriões (folha, parede); o zoom de pormenor do Guia vai para a página do item | uma história em vista cheia, chips, pé; ‹ «como deixaste»; 4 looks | R4 |
| R7 | U-CL-CARD-3 **C′** (navegação) | M | barra/cromo/chip do tempo/`FloatingSlot` no kit; os elementos de navegação sem decisão saem (pergunta 2) | dc-15, dc-02, 4 looks | R2, pergunta 2 |
| R8 | U-CL-CARD-3 **D′** (folha e fecho) | M | papel → `TsSurface` sheet, luz do aro → `TsReadingLight`, estilos de secção, `CardTextView`, px → tokens do que fica; `CardTokens.uss` apagado | montagem final `card_blocks.jpg` ao lado de dc-02/13/14/15 | R2..R7 |
| R8b | U-CL-CARD-3-D2 (lavagem de secção e limpeza) | M | `TsWash` novo no kit (com a onda como início), estilos de secção pelo kit, `CardParts`/`PoiCard`/`Media`/`Visit`/`Components`/`Navigation.uss` fora da baseline | `card_blocks.jpg` 4 looks | R8 |
| R8c | U-CL-CARD-3-D3 (moldura e texto sobre imagem no kit) | M | aro/elevação do bloco, texto sobre imagem, capitular, sombra da secção como opções do kit; `PoiCard.uss` e `Media.uss` fora da baseline | antes/depois 4 looks | R8b |
| R9 | U-DC29 parte 1 (herói até à faixa) | M | DC-329: a imagem do herói continua por trás do painel do Guia até à faixa de azulejos | dc-03 lado a lado, 4 looks | R8 |
| R10 | U-DC29 parte 2 («See it as») | M | DC-04, DC-331/332: a fila de interesses que filtra o cartão | print novo (maqueta por fazer) | R9; DC-332 e maqueta |

R1 é a primeira por uma razão dura: o conjunto de média de um lugar hoje é **implícito** (MD-302/363: os ficheiros dos blocos do cartão; nenhum lugar da LivingRoom tem `media.items`). Apagar os blocos antes de escrever a lista apagava a Média do lugar.

## 1. O que o cartão é (depois das decisões)

### 1.1 Paragens e cromo
| Peça | O que é | Dono | Decisões |
|---|---|---|---|
| Folha | Peek · Half · Full; deitado = folha lateral | kit `TsSheet` forma «paragens» | CA-07, WP-111, U-CL-CARD-SHEET |
| Cabeça | ✕ · título (Full; entra quando o do herói passa) / caminho · disco Ecrã‖Parede (um botão com o ícone do outro sítio) · ⌄; faixa 36 % → 0 só até à base dos botões | kit `TsTopBar` · caminho = Nav bar `PathLineView` | CA-01, DC-96/183/292, DC-312, DC-320, MD-284, NB-79..98, U-CL-CARD-2 |
| Barra | Guia (1.º, aceso, não deforma) · secções; neutra no topo; acende a secção que segura a linha de leitura | Nav bar `TsNavBar` | DC-43, DC-59, DC-97, DC-118, DC-318/319, DC-351, NB-01..20 |
| Mini | ✕ · miniatura · texto · ↺10/❚❚ · ‹ · Azu S · ⌃ (a mesma ordem nos 4 Minis) | kit `TsMini`; a cara do lugar = cartão; o som = Média; o Azu = Guia | WP-20..29, MD-389/491/501/508, DC-364/367 (GU1c) |
| Na parede (tablet) | o mesmo cartão num painel do contentor | contentor no mundo (`Place(id).Open(PanelAsk)`) | MD-171/226/227, D8, U-CL-CARD-WORLD |

### 1.2 O corpo, pela ordem (DC-04, DC-16, DC-323, MD-669)
1. **Herói** (cartão): imagem do lugar, sobretítulo · título · linha da categoria (DC-311); parallax e palavras que sobem (DC-03/296/299); altura por paragem (DC-324/325).
2. **Painel do Guia** (Guia): cabeça «Tap and I'll show you …» = a entrada da visita (DC-40/54), «TRY ASKING», campo (DC-41/313).
3. **«See it as»** (cartão, por construir): filtra o cartão inteiro (DC-04, DC-331/332).
4. **About** (cartão): factos «Rows» + «Its life» (DC-306/307), **pré-visualização da Média logo a seguir aos factos** (MD-669, md-25), «Did you know?» Flip (DC-308), texto, citação, estado, passos, amostras, ações.
5. **Stories** (cartão): o bloco História (DC-323), depois «Stories here» (DC-05), linha do tempo, pessoas, capítulos, comparar, diálogo.
6. **Media** (Média): **não tem blocos no corpo**. O botão Média da barra abre a galeria da Média dentro do cartão, com ⌄ (MD-638/677, md-01).
7. **Animate** (Média, mais tarde): o botão abre a página Animate (MD-68/358, Média §18). Hoje o bloco é um esboço que não desenha nada.
8. **Games** (cartão até ao domínio Jogos, DC-98): pergunta, sondagem, recolher; «Was this useful?» junta-se aqui (Community → Play).
9. **Visit** (cartão até ao domínio Visitar, DC-98): info prática, onde na parede, mapa de hoje, relacionados. (A MD-228 quer o Visit fora da barra, no fim do About: pergunta aberta na Nav bar §1, pergunta 5.)
10. **Pé**: «Learn more» + «Suggest a correction» · «Add something» (DC-14); as Fontes fecham o cartão.

Estados vazios: secção sem blocos não aparece; a barra só com ≥ 2 secções; lugar pobre = herói + painel + About + prateleira + pé, sem barra (DC-13, DC-49, DC-128). Uma só foto = a do herói, sem Média (DC-32). O print `dc-17-poor-place.jpg` é mais antigo que DC-40 (sai «Start the guide» do herói) e DC-88 (sai o pino): vale só a estrutura.

### 1.3 Pré-visualizações e chamadas (o que o cartão mostra de outro dono)
| No cartão | Dono da função | Peça | Toque abre | O cartão guarda | Decisões |
|---|---|---|---|---|---|
| **Best of** (1 grande + 2, «MEDIA · 12», frase, «Explore all 12 ›») | Média | `MediaPreviewView` + `MediaTileView` (kit `TsMediaTile`) em `TsMediaGrid`; `MediaHighlightsRule.Pick` | mosaico → página do item (`OpenMedia(key)`); resto do bloco e «Explore all» → galeria (`OpenMedia("")`) | nada: lê o conjunto do lugar | MD-141, 156, 602, 676, 669, 681, 684, 697; Média §1 e §25 (22 Dez) |
| **Faixa** (lugar pobre, < 4 médias) | Média | `MediaPreviewView` forma «strip» | idem | nada | MD-142 |
| **Bloco «uau»** (no máx. 1: «Comes alive · 3»; ≥ 2 do mesmo tipo; cartão ≤ 6 blocos) | Média | `MediaPreviewView` forma «wow» + `TsAnimatedIcon` | idem | nada | MD-142, `ly_best_c2` |
| Média na barra | Média | `MediaGalleryPage` montada na ranhura do cartão (`MediaGalleryMount`, `AppMediaHost.cs`) | a galeria, ⌄ do cartão, sem caminho | nada | MD-107, 638, 677, 567 |
| Imagens das histórias | Média (página do item) | elementos `PictureElement`/`PicturePairElement`/`CarouselElement` (ficam: ilustração) | página do item desse registo | a imagem no texto | Média §21 (22 Dez), 28 Dez |
| Vídeo das histórias | Média | `VideoElement` como cartaz em ciclo mudo (`MediaTileMotion`) | página do item | o cartaz | 28 Dez, MD-698 |
| Mini com som | Média (`MiniPlayerRule`, `MediaService.Held`) | `TsMini` | volta ao item no mesmo ponto | a cara do lugar | Média §22, MD-389/491 |
| Painel do Guia | Guia | `GuidePanelView` em `GuidePanelHost` | — | a ranhura depois do herói | DC-41, DC-349 |
| O Guia mostra um pormenor `d:` | Média (página do item) + kit `TsShowFrame` | — | a página do item, moldura no pormenor | os cantos no bloco à vista | DC-245, Média §21 (22 Dez), DC-173/196 |
| «See it here in 3D» (`place_in_ar`) | Média 3D + contentor (`group.Lay`) | botão do cartão | página do item 3D na parede (pergunta 3) | o botão | U-MD-3D-WORLD |
| «Show on the wall» (`show_on_wall`) | contentor (`ChosenPlaceGuide`) | botão do cartão | baixa a folha a Peek; o contentor guia | o botão | DC-88, DC-272 |

## 2. Cada bloco nas 6 dimensões

### 2.1 Pré-visualização da Média (o único bloco de média do cartão)
- **Design/kit:** `TsMediaGrid` + `TsMediaTile` (por `MediaTileView`), `TsText` eyebrow e título, `TsListRow` «Explore all», `TsAnimatedIcon` (uau); vídeo/animação em ciclo mudo e 3D/360 em volta lenta (`MediaTileMotion`, ≤ 3, parado com Reduzir movimento, MD-698). Maqueta `domains/media/screens/md-25-entries.jpg` (**ver aqui:** só o painel da esquerda: «ITS LIFE», «— MEDIA · 12», a frase, o mosaico grande «Playing» + «Comes alive · 3», os dois pequenos 3D · 360°, «Explore all 12 ›»); looks `_4.2_TileStories_Lab/design_review/md2_media/ly_best_*.jpg`. Segue o modo do cartão (Expandable quando todos os outros o são, MD-676).
- **Código:** ficam `Card/Runtime/Blocks/Media/MediaPreviewView.cs`, `BlockStackBuilder.AddMediaBlocks`, `Media/Runtime/Rules/MediaHighlightsRule.cs`, `MediaTileView`, `MediaTileMotion`. O GalleryBlockView perde as 4 formas do autor e a caixa de luz: fica só como invólucro do `MediaPreviewView`, ou o `MediaPreviewView` passa a ser a vista do bloco (o plano escolhe; **nunca** uma 2.ª vista nova). O tipo «gallery» fica só com «best_of», «strip», «wow», sempre sintetizados.
- **Editor:** ficam 3.3.4 «Media blocks on the card» (Auto · Best of only · None), 5.1 › Highlight ☆, 1.2.9 › Gallery. Saem 3.3.6 «A media block's media», «Before and After · Two stops», «Media here cells», as formas de galeria em 5.2 («The presentation › Gallery layout», «Carousel · Order», «Picture viewer») e 4.6 «Picture viewer · Video player».
- **Dados:** `places/<id>.json › media` (`items` explícito depois da R1; `blocks` ""/best_of/none); media/<id>.json › highlight. O cartão não guarda nada.
- **Settings:** nenhuma no cartão (as do visitante são da Média: `media.place`, `media.speed`, `sound.captions`).
- **Navegação:** mosaico → página do item na camada de páginas, caminho «Home › lugar › Media», lista All, ‹ volta ao cartão no mesmo scroll (`PathPage`, MD-326); resto do bloco → galeria com ⌄ do cartão; outro botão da barra fecha a galeria (MD-677).

### 2.2 Blocos de média do autor (saem todos)
«gallery» (carousel · grid · filmstrip · stack), `zoom_image`, `hotspot_image`, `video` (inline · chapters), `before_after`, `model_3d`, `panorama_360`.
- **Design/kit:** nenhum. As vistas cheias já existem na Média (página do item §6-§13: `TsItemPage`, `PicturePiece`, `VideoPiece`, `ThenNowPiece`, `ModelPiece`, `PanoramaPiece`, pontos `TsPointLayer`).
- **Código (apagar):** GalleryBlockView (formas do autor + caixa de luz), ZoomImageBlockView, ZoomPanSurface, HotspotImageBlockView, HotspotPinRule, VideoBlockView, `VideoPanel`, BeforeAfterBlockView, ModelTurntableBlockView, PanoramaBlockView, `PreviewBlockView`, as definições em `BuiltInBlocks.Media.cs` (menos a `gallery` sintetizada), as partes de `Media.uss` do cartão; `RegionRectRule`/`EquirectRule` do Cartão se ficarem sem clientes (já delegam na Média, MD-434/473). `ZoomPanRule` já é da Média (MD-530).
- **Editor:** saem as linhas do §2.1 e 4.3 «Video · Captions on at start» (a omissão é 1.2.9 › Item page › Captions, App e parede); 4.3 «In the world» deixa de listar estes tipos; EditorIndex regenerado.
- **Dados:** os campos passam aos registos na R1; depois o cartão salta estes tipos ao ler e a gravação tira-os.
- **Settings:** `captions_start` por bloco → omissão da app/parede (1.2.9) + escolha do visitante `sound.captions`; a MD-674 (três vias por bloco) cai com os blocos.
- **Navegação:** nenhuma; o caminho até à média é a pré-visualização (§2.1) ou a barra.

### 2.3 Guia áudio e Mini
- **Design/kit:** nenhum bloco. O áudio é um registo `audio`: linha larga na galeria e no Best of (capa, «AUDIO · 3:11 · 3 CHAPTERS», ▶ só desenhado: o toque abre o item), página md-04, Mini md-24. O «Listen» já saiu do herói e não é secção (DC-02, DC-15, DC-16): o dc-01 não o mostra. Maquetas: `domains/media/screens/md-04-item-audio.jpg` (**ver aqui:** «Words», a frase acesa), `md-24-media-mini.jpg` (**ver aqui:** capa, capítulo, progresso, ❚❚), `screens/dc-06-mini.jpg` (**ver aqui:** a 2.ª linha do Mini = sobretítulo do herói, DC-315).
- **Código:** apagar Blocks/Guides/AudioGuideBlockView.cs, BuiltInBlocks.Guides.cs e a junção Guides → Media em `NavBarRule.DefaultJoins`. `CardMiniFace` fica com a cara do lugar (foto, nome, toque abre o cartão, ✕) e o ↺10 do Guia (DC-364); o ramo de áudio do cartão sai (o som é sempre o `MediaService.Held`). CardAudioCoordinator sai («Keep Audio Playing» = 1.2.9 › Leaving while playing). **Mover/renomear:** Card/Runtime/Video/Screen/CardVideoPlayer.cs → Média; CardAudioService, CardVideoService, ICardAudio, ICardVideo, CardAudioPlayer, CardPreviewService/Stage → `Media*` (já vivem em `Media/Runtime/`, só o nome é do cartão).
- **Editor:** saem 4.3 «Audio guide · Captions on at start» e «Audio guide · Speeds» (ficam 1.2.9 › Item page › Captions, Speeds); 4.1 «Mini player» perde «Keep Audio Playing».
- **Dados:** já movidos na U-MD7b (`MediaRecordsMove` AudioGuide: m_lamp_3, m_lamp_economic_1, m_lamp_military_1 com `transcript`); falta tirar os blocos e card_settings.container.keep_audio_on_close.
- **Settings:** `media.speed`, `sound.captions` (Média).
- **Navegação:** linha de áudio → página do áudio; sair com som → Mini; ⌃/toque no Mini → item no mesmo ponto (Média §22).

### 2.4 Histórias e os seus elementos de média
- **Design/kit:** o bloco História é a pré-visualização da história (imagem, sobretítulo, título, 3 linhas, «Watch», «Tell it on the wall», «Read the story ›»); `screens/dc-14-stories-block.jpg` (**ver aqui:** a imagem na coluna, os dois botões tonais, «Read the story ›», «STORIES HERE» em lista). Texto em `TsText`/`TsList`/`TsNotice` (E2a ✓, E2b R5); imagens em `TsMediaFrame` Plain (B3b2 ✓); pé `TsPageLink` (E1 ✓).
- **Código:** ficam Elements/* (adaptadores da E1). `PictureElement`, `PicturePairElement`, `CarouselElement`: o toque passa a OpenMedia(key) do registo do ficheiro. `VideoElement` perde o leitor no sítio e passa a cartaz em ciclo mudo que abre o item. **Apagar:** Elements/PictureViewer.cs; o tipo «visualizador» de CardPath (ViewerKind/ViewerAddress).
- **Editor:** a opção «Tap» dos elementos de imagem fica «Opens the item» · «None»; ajuda: «abre a página do item quando a imagem tem ficha na Média».
- **Dados:** nada novo. Uma imagem de história só abre o item se o seu ficheiro tiver registo (nasce também com o 1.º pormenor desenhado, DC-241); sem registo o toque não faz nada (pergunta 4, só confirmar).
- **Settings:** nenhuma.
- **Navegação:** imagem → item → ‹ volta à mesma página da história, ao mesmo scroll. «Read the story ›» → vista cheia (§2.5). «Tell it on the wall» → contentor (cenas pousadas, MD-173/238; por construir lá). «Watch»: o plano da R4 diz o que abre hoje e o dono (vídeo = registo da Média; visita = Guia).

### 2.5 Vista cheia de um bloco (Takeover)
- **Design/kit:** esqueleto `TsScrollPage` (L5) + `TsTopBar.Filters` (chips dos irmãos, opção decidida 22 Dez) + `TsPageLink` no pé. A função é do cartão: o bloco aberto na sua página (DC-11, CA-09).
- **Código:** `TakeoverView`, `BlockFullView`, `CardFullViewOpener` compõem o `TsScrollPage` (saem o `PageView`, o `TsScroll` e o `SwipeGrab` próprios); os chips → `View.Bar.Filters(...)`; `CardPath` fica (é o `PathPage` do cartão). OpenTakeover sai de `IBlockView`, `CardFullViewOpener`, `PoiCardSheetView` e `CardOnWallView` quando a R4 lhe tirar os últimos clientes.
- **Editor:** 4.6 «Back · Breadcrumb · Top bar · Page chrome» sem mudança.
- **Dados:** nenhum. **Settings:** nenhuma.
- **Navegação:** `PathPage` do esqueleto: ‹ volta ao bloco como o deixaste (U-KIT-PAGE); voltar do telemóvel pelo `PathPage.BackLast`.

### 2.6 Barra e navegação
- **Design/kit:** `TsNavBar` (já em `NavBarView`); `screens/dc-15-card-navbar.jpg` (**ver aqui:** Guia 1.º com o Azu, secção escolhida em disco cheio, palavras na cor da secção) e `domains/navbar/screens/barra-cartao.jpg`.
- **Código:** ficam `NavBarView`, `NavController`, `CardLayoutView`, `CardNavModel`, `NavBarRule`, `NavContentsBlockView`. **Mudar:** `NavBarRule.Entries` dá o botão Média quando o conjunto do lugar tem ≥ 1 registo, mesmo sem blocos da família (hoje só há botão para famílias com blocos: sem isto a R2 apagava o botão Média). **Apagar (pergunta 2):** BarSheetNavView, DrawerTreeNavView, NextUpNavView, ProgressMapNavView, FamilyPagerNavView, IconTabsChipsNavView, KindChipsNavView, BuiltInNavElements, e as suas bases BottomBarNavView, TabsNavView, IconTabsNavView (só servem estes); o `CardMenuOverlay` só se o glossário e a folha de conteúdos não o usarem (o plano verifica; se usarem, passam a `TsSheet` + `TsVeil`).
- **Editor:** 4.2 Sections e 4.6 «Navigation bar · Section pager · Open Row · Expand Row» ficam; 4.2 «Next Up» = DC-06 (pergunta 2).
- **Dados:** `card.json › card_settings.navigation` (uma chave de elemento apagado cai na barra).
- **Settings:** nenhuma.
- **Navegação:** tocar = saltar para a secção (Média = abrir a galeria); a escolhida segue a linha de leitura (DC-319).

### 2.7 Herói, cabeça, painel do Guia, «See it as»
- **Herói** (cartão): `HeaderBlockView`, `HeroWordsOnPicture`, `HeroRule`; formas `image_parallax`, `video_loop`, `model_turntable`, `split_then_now` ficam (é a cara do lugar, DC-01/325; modelo e clip em ciclo usam o palco e o leitor da Média). Editor 3.3.6 «Header», 4.3. Dados `card.blocks[header]` (a sua imagem conta no conjunto, MD-363). Prints `screens/dc-01-half-card.jpg`, `dc-02-full-card-top.jpg`, `dc-03-guide-panel-rest.jpg` (**ver aqui:** no dc-03 a imagem continua por trás do painel até à faixa, DC-329; o título na fila de cima do dc-03 é mais antigo que a DC-312 e não se constrói, DC-330).
- **Cabeça:** feita (U-CL-CARD-2).
- **Painel do Guia:** dono Guia; o cartão dá a ranhura e o `CardGuideButton` (só entrada, DC-349).
- **«See it as»:** cartão; `LensBarView` sobre `TsChipRow`/`TsChip`, interesses = termos `interest` da parede (DC-331/332, provisória), lidos por `ShownRule.FitsLens`; Editor 4.7; dados `card.json › lens {on, story, min}`; settings `guide.interests` (o «What you like» do Guia, DC-343). R10.

### 2.8 Blocos que são do cartão (só limpeza de kit)
| Blocos | Design/kit (feito) | Código | Editor | Dados | Settings | Navegação |
|---|---|---|---|---|---|---|
| About: `quick_facts`, `rich_text`, `fun_fact`, `pull_quote`, `status`, `process_steps`, `swatches`, `actions` | B1 ✓ (`TsListRow.Value`, `TsGrid`, `TsPanel`, `TsRingMark`, `TsStatusDot`); `screens/dc-13-about-body.jpg` (**ver aqui:** factos em linhas, «ITS LIFE», «DID YOU KNOW?» + «Tap to reveal») | ficam; R8 só px → tokens | 3.3.6, 4.3 (Its life line) | `card.blocks[]` | — | «Its life» move a parede (`TimeState`) |
| Stories: `story`, `timeline`, `person`, `story_chapters`, `compare_points`, `dialogue` | B2 ✓ (`TsPager`, `TsBubble`, `TsAvatarButton` Initials, `TsChoice`) | ficam | 3.3.6 | `card.blocks[]` | — | vista cheia (§2.5) |
| Games: `knowledge_check`, `poll`, `collect`; `feedback` | B1/B2 ✓ | ficam até o domínio Jogos decidir (DC-98) | 3.3.6 | `card.blocks[]`; respostas em `ts.card.*` (memória) | — | — |
| Visit: `practical_info`, `wall_locator`, `today_map`, `related` | B3a/B3b ✓ (`TsAxis`, `TsPictureLink`, mapa lado a lado) | ficam até o domínio Visitar decidir (DC-98) | 3.3.6, 4.3 | `card.blocks[]` | `visit.maps` (Geo) | vizinho → abre esse lugar |
| Meta: `sources`; pé «Learn more» | B1 ✓; «Learn more» por conferir | ficam | 3.3.6 «Learn more» | `place.learnMore` | — | ligação externa |

### 2.9 Ar (`show_on_wall`, `place_in_ar`)
- Hoje juntam-se à secção Média (`NavBarRule.DefaultJoins` Ar → Media). Depois da R2 a Média não tem blocos no corpo: a família precisa de outra casa (pergunta 3).
- `show_on_wall`: chamada ao contentor (baixa a folha a Peek; o `ChosenPlaceGuide` enquadra o marcador, DC-272); fica do cartão.
- `place_in_ar`: o mesmo que «On the wall» da página do item 3D (`group.Lay`, U-MD-3D-WORLD); passa a chamar a página do item 3D aberta na parede (pergunta 3).

### 2.10 Cartão na parede e o Guia a mostrar
- **Na parede:** `CardOnWallView` é cliente fino do contentor (U-CL-CARD-WORLD); a ordem de desenho já é só do `WorldStackRule`. Só lhe sai o OpenTakeover (R6).
- **Mostrar:** `CardShowTargets` regista os alvos do cartão; os cantos e a barra dourada vêm do kit (`TsShowFrame`, Helpers). O zoom de pormenor dentro do cartão (`CardShowMark` `Mark.Picture` + glide do `ZoomPanRule`) sai: um `d:` abre a página do item com a moldura no pormenor (DC-245, Média §21 22 Dez). O aspeto do `screens/dc-09-zoom.jpg` (**ver aqui:** cantos dourados, ✕ suave) continua a valer, agora na página do item.

## 3. O que se apaga e o que fica

### 3.1 Código apagado, por ronda
- **R2:** GalleryBlockView (formas do autor, caixa de luz), ZoomImageBlockView, ZoomPanSurface, HotspotImageBlockView, HotspotPinRule, VideoBlockView, `VideoPanel`, BeforeAfterBlockView, ModelTurntableBlockView, PanoramaBlockView, `PreviewBlockView`, definições em `BuiltInBlocks.Media.cs`, partes de `Media.uss`; testes que só provam estas vistas (`CardVideoGalleryTests`, `PoiCardVideoSceneTests`, `PoiCardModel3DSceneTests`, `PoiCardPanoramaSceneTests`, `PanoramaBlockViewTests`, `ModelTurntableGalleryTests`, os casos Media de `CardGalleryTests`, `PoiCardNavSceneTests.Hotspot`, a parte de zoom de `PoiCardTapZoomTests`).
- **R3:** AudioGuideBlockView, BuiltInBlocks.Guides.cs, CardAudioCoordinator, ramo de áudio do `CardMiniFace`; CardAudioGalleryTests e PoiCardAudioSceneTests passam ao Mini da Média.
- **R4:** `PictureViewer`, o leitor no sítio do `VideoElement`, `CardPath.ViewerKind/ViewerAddress`.
- **R6:** `OpenTakeover` (interface e 4 anfitriões); `PageView`/`TsScroll`/`SwipeGrab` próprios do `TakeoverView`; `Mark.Picture` do `CardShowMark`.
- **R7:** os 7 elementos de navegação, as 3 bases, BuiltInNavElements, talvez `CardMenuOverlay`.
- **R8:** `CardTokens.uss` (+ o campo serializado do `PoiCardHost` e a linha de `LivingRoomBlocksTests`), restos de px.

### 3.2 U-CL-CARD-3: o que fica e o que se deita fora
| Fatia (commit) | Fica | Deita-se fora |
|---|---|---|
| A (a3d10cd) | tudo: `TsRingMark`, `TsReadingLight`, `TsListRow.Value`, casa no tema dos tamanhos, demos, linhas 1.2.3/1.2.4; folha `kit_gaps.jpg` à espera dele | — |
| B1 (691603b) | tudo (About, Meta, Community) | — |
| B2 (e89fc20) | Stories, Play; `AudioScrubber` apagado (certo) | o `AudioGuide` em `TsTransport` + `TsListRow` (o bloco sai na R3) |
| B3a (47e6e13) | tudo (Ar, PracticalInfo, WallLocator, NavContents, `TsAxis`) | — |
| B3b1 (57de659) | TodayMap; o que entrou no kit (`TsProgress` tempo, teclas do `TsTransport`, `TsStatusDot` point) | Video/VideoPanel, ZoomImage, AudioGuide nas peças do kit (os blocos saem) |
| B3b2 (ba522e1) | `CardImage` em `TsMediaFrame` Plain (herói, histórias, Related, perguntas com imagem); `SpotlightCropRule` no kit; Related em `TsPictureLink`; mosaico do Best of em `TsMediaGrid` Fill | as 4 formas da galeria, a lupa do Hotspot. `TsMediaFrame.Crop` fica no kit pela demo e pela lupa futura do ponto na página do item (MD-484) |
| E1 (aece241) | `TsPageLink`, adaptadores dos elementos, toques em `TsTap.Hook` | o leitor do `VideoElement` no sítio (R4) |
| E2a (d80ed6e) | tudo | — |
| E2b, C, D (por fazer) | E2b como está (R5); C → C′ (R7); D → D′ (R8) | em C: elementos de navegação sem decisão, chips do Takeover (vão para R6); em D: px de takeover, vídeo, zoom, pontos, antes/depois (apagados, não tokenizados) e «pinos do Hotspot → `TsPointLayer`» |

### 3.3 Correções à auditoria de 28 Dez (`arquivo/merge_audit.md`)
- **A pré-visualização já existe e tem forma decidida:** Best of / faixa / uau (`MediaPreviewView`, `MediaHighlightsRule.Blocks`, sintetizada em About depois dos factos; MD-141/142/156/602/669/676/684/697; U-MD12, U-MD4b). A auditoria propunha uma vista nova `MediaPreviewBlockView` «um mosaico + legenda» por bloco do autor: não se cria (pergunta 1).
- **Os dados não vão para um script novo:** o movimento do Editor `Media/Editor/MediaRecordsMove.cs` (MD-303/580) já existe e já correu para o Guia áudio, o antes/depois (`m_lamp_2.then_now`) e o rumo do 360 (`m_lamp_4.entry_view`). A R1 estende-o; nada de `tools/card_media_migrate.py`. Os registos vivem em `media/<id>.json` (DC-241); em `places/<id>.json › media` só está a lista.
- **Faltava a lista:** com os blocos fora, o conjunto implícito fica vazio; a R1 escreve `media.items` (muda a MD-580).
- **Faltava o botão Média:** `NavBarRule.Entries` só dá botão a famílias com blocos.
- **`opens_block` já tem destino:** `MediaPoint.opens` é um caminho ShowTarget, `poi:<lugar>/b:<bloco>` incluído (MD-351/403).
- **`TsMediaFrame.Crop`:** só o Hotspot o usa (e uma demo); o On tap usa outra regra (`OnTapPictureRule.Crop`).
- **`CardOnWallView.cs:64`:** o laço de `sortingOrder` já não existe no código; a linha sai.
- **Perguntas já decididas:** antes/depois no cartão (Q1) = a lista dele de 28 Dez nomeia «antes/depois»; «Listen» do dc-01 (Q2) = já saiu do herói (DC-02/15/16); zoom do Guia (Q3) = DC-245 + Média §21. Fica só a Q4, e sem apagar o Next Up às cegas: a DC-06 guarda-o como opção (pergunta 2).

### 3.4 `owner_lint`: etiquetas da baseline → rondas deste doc
`tools/owner_lint.baseline` marca cada cópia com a ronda provisória da auditoria. Passam a:
| Ficheiro(s) | Etiqueta hoje | Ronda deste doc |
|---|---|---|
| `Blocks/Media/*` (BeforeAfter, Gallery, Hotspot, ModelTurntable, Panorama, Preview, Video, ZoomImage) | M1 | R2 |
| `Blocks/Media/VideoPanel.cs`, `Sheet/Screen/ZoomPanSurface.cs` | M3 | R2 (saem com os blocos) |
| `Audio/Screen/CardAudioCoordinator.cs`, Blocks/Guides/AudioGuideBlockView.cs | M2 | R3 |
| `Elements/PictureElement.cs`, `PicturePairElement.cs`, `PictureViewer.cs`, `VideoElement.cs` | M3 | R4 |
| `OnWall/World/CardOnWallView.cs`, `Sheet/Screen/CardFullViewOpener.cs`, `IBlockView.cs`, `PoiCardSheetView.cs` (`OpenTakeover`) | M3 | R6 |
| `Sheet/Screen/TakeoverView.cs` | M4 | R6 |
| `Navigation/Screen/BottomBarNavView.cs`, `TabsNavView.cs`, `IconTabsNavView.cs` | U-CL-CARD-3 | R7 (apagadas com os elementos, pergunta 2) |

## 4. Rondas

### R0 · U-TOOLS-OWNER · feita
**Objetivo (estado final):** `python tools/owner_lint.py --who "<função>"` diz o dono; o `round_check` acusa uma cópia nova; a baseline usa as rondas R2-R7 (§3.4).
**Decisões tuas:** já tomadas: regra «Owner first, never a port» (28 Dez, `__AI_worker.md`). Por tomar: nenhuma.
**Passos do agente:** só mudar as etiquetas da baseline (§3.4), na primeira ronda que tocar no ficheiro.

### R1 · U-CARD-MEDIA-DATA · M
**Objetivo (estado final):** cada lugar com blocos de média tem `places/<id>.json › media.items` explícito, pela ordem que o cartão mostra hoje (`CardMediaFilesRule`, herói incluído); o que os blocos guardavam está nos registos; a galeria e cada página do item mostram o mesmo que antes. Os blocos ainda estão no cartão.
**Decisões tuas:**
- Já tomadas: um registo por média (`media/<id>.json`, DC-241, MD-302/363); o movimento único do Editor (MD-303, MD-580); pontos com `opens` = caminho ShowTarget (MD-351/403); o Hotspot duplica os pontos (MD-414, coberto pelos 28 Dez); `start_heading`, Guia áudio e antes/depois já movidos (U-MD8b, U-MD7b, U-MD6b).
- Por tomar (rec. tomada se nada disseres): **escrever `media.items`** (muda a MD-580; sem ela o conjunto morre com os blocos) · **campos sem casa no registo saem**: `fit` e `auto_spin` do 3D (a página e a pré-visualização têm a sua regra), `before_label`/`after_label` (a página mostra os anos do `when`) · uma legenda já escrita no registo ganha à do bloco.
**Passos do agente:**
1. `MediaRecordsMove.Moves` ganha `Gallery`, `ZoomImage`, `Hotspot`, `Video`, `Model`, `Panorama`, `Items`:

| Do bloco | Para o registo |
|---|---|
| `gallery.pictures[].caption/credit` | `caption`/`credit` do registo do ficheiro (só se vazio) |
| `zoom_image.caption` | `caption` |
| `hotspot_image.spots[] {x, y, title, text, opens_block}` | `regions[]` (`MediaPoint`: `at` [x, y], `name`, `text`, `opens` = `poi:<lugar>/b:<bloco>`) |
| `video.chapters[] {t, label}` · `captions` · `poster` · `title` | `chapters[] {at, name}` · `transcript` (+ `transcript_by_language`) · `preview.image` · `name` |
| `model_3d.title` · `fallback` | `name` · `preview.image` |
| `panorama_360.title` · `fallback` | `name` · `preview.image` |
| a ordem do cartão | `places/<id>.json › media.items` (todos os ficheiros do conjunto implícito) |

2. Plano a seco (`Plan`, linhas em palavras) para LivingRoom e Panorama → **paragem curta**: o Arquiteto lê as linhas; depois `Apply`.
3. Testes EditMode do movimento por tipo; `MediaRecordDataTests`, `PlaceMediaSetDataTests`, `CardConfigRoundTripTests`.
- **6 dimensões:** design — nada; código — `Media/Editor/MediaRecordsMove.cs`; Editor — 5.1 mostra os valores movidos, 3.3.4 deixa de dizer «· from a card»; dados — a tabela; settings — nada; navegação — nada.
- **Prova:** página do item de cada registo mexido e a galeria do lugar, antes e depois, mesmo estado, 4 looks, ao lado de `domains/media/screens/md-03-item-video.jpg` (**ver aqui:** capítulos, título) e `md-16-points-links.jpg` (**ver aqui:** a lista dos pontos, o ponto 2 aberto).

### R2 · U-CARD-MEDIA-PREVIEW · M
**Objetivo (estado final):** o corpo do cartão não tem nenhum bloco de média do autor; a Média aparece no cartão só pela pré-visualização (Best of ou faixa, + no máx. 1 uau) em About depois dos factos, e pelo botão Média da barra; tocar num mosaico abre a página do item e ‹ volta ao mesmo sítio do cartão; o resto do bloco abre a galeria.
**Decisões tuas:**
- Já tomadas: 28 Dez (só pré-visualizações; as vistas cheias do cartão apagam-se); MD-141/156/602/676 (forma), MD-669 (lugar), MD-684/697 (toques), MD-142 (uau e faixa), MD-638/677 (galeria no cartão), MD-244 («Media preview block = Best of»), Média §1 22 Dez (uma regra, duas vistas).
- Por tomar: pergunta 1 (rec. sem blocos de média do autor); pergunta 3 (casa da família Ar, rec. Visit).
**Passos do agente:**
1. `owner:` de cada vista apagada (`owner_lint --who`); nada novo no kit.
2. `NavBarRule.Entries`: botão Média com o conjunto ≥ 1 registo; `DefaultJoins` sem Guides; Ar → a casa da pergunta 3.
3. Apagar o §3.1 R2; o `MediaPreviewView` (ou o seu invólucro) é a única vista de média do cartão; a Block Library deixa de oferecer os tipos; cartão antigo: esses blocos saltam ao ler e saem ao gravar.
4. Editor (§2.1/§2.2); `EditorIndex` regenerado; `DetailCardEditorTabTests`.
5. Prints antes/depois no **mesmo estado** (LivingRoom, cartão da Ribeira, About à vista; Half e Full), 4 looks; mosaico → item → ‹; «Explore all» → galeria → ⌄.
- **6 dimensões:** §2.1, §2.2; `md-25-entries.jpg` (**ver aqui:** painel da esquerda), `md-01-gallery-s.jpg` (**ver aqui:** «MEDIA», Grid ‖ Timeline, ⌄ do cartão, a barra do cartão em baixo).
- **Prova:** `card_media_before_after.jpg` + item aberto do mosaico + o cartão depois de ‹ no mesmo scroll.

**Decidido no plano (28 Dez, recomendações do plano):** o tipo da pré-visualização passa a `media_preview` (MD-244), não oferecido na Library; herói `model_turntable` desenhado pelo mosaico e movimento da Média (sem rodar com o dedo); dados: saltar ao ler, largar ao gravar, as duas paredes gravadas uma vez; «See it here in 3D» → página 3D da Média fica numa ronda seguinte (modelo como registo + reformar `ArPlacementService`); aspeto da pré-visualização limpo pelo kit (`TsOpenRow`, opção de altura no `TsMediaGrid`); `VideoPanel`/ZoomPanSurface ficam até à R4; junção Guides → Media sai só na R3.

### R3 · U-CARD-AUDIO-MINI · M
**Objetivo (estado final):** não há bloco Guia áudio; o áudio do lugar é a linha de áudio da Média e a sua página; ao sair com som o Mini do cartão mostra o som da Média e volta ao item no mesmo ponto; com o cartão minimizado o Mini mostra a cara do lugar; a leitura deixa de dizer «Card» nos nomes.
**Decisões tuas:**
- Já tomadas: DC-02, DC-15, DC-16, DC-29, Média §8 e §22, MD-389/491/501/508, DC-364/367, MD-303.
- Por tomar: nenhuma.
**Passos do agente:** §2.3; Editor 4.1/4.3; prints md-24, md-04, dc-06 nos 4 looks.
- **Prova:** `screens/dc-06-mini.jpg` e `domains/media/screens/md-24-media-mini.jpg` ao lado do Unity, 4 looks; `MiniSceneTests`, `OneAzuSceneTests`.

**Plano aceite (29 Dez):** passos 0–8 do plano do agente. Perguntas pela recomendação: (1) Paths alargados aos ficheiros nomeados; (2) cartão minimizado com som guardado → ganha a cara do som da Média (md-24), ⌃ abre o item e o ‹ do item volta ao cartão; (3) a família Guides fica sem tipos → apaga-se nesta ronda (AT-261). Também: CardAudioState/CardVideoState → `Media*`; código morto (ClipLengthField, ClipLengthReader, ramo do clip em `ReadingTimeRule`) sai; 3.3.6 «A media block's media» sai. Ficam para o fecho das Definições da Média: `audio_when_another_starts` e `audio_android_output_poll` (ainda em card_settings).

### R4 · U-CARD-ELEMENT-TAPS · S
**Objetivo (estado final):** tocar numa imagem de uma história abre a página do item desse registo (sem registo, nada); o vídeo de uma história é um cartaz em ciclo mudo que abre o item; o visualizador de imagens do cartão já não existe.
**Decisões tuas:**
- Já tomadas: Média §21 (22 Dez: uma imagem com ficha abre a página do item, a única), 28 Dez.
- Por tomar: pergunta 4 (só confirmar).
**Passos do agente:** §2.4; o plano diz o que o «Watch» abre hoje e o seu dono antes de lhe mexer.
- **Prova:** `screens/dc-14-stories-block.jpg` (**ver aqui:** a imagem da história) → item → ‹ na mesma página, 4 looks; `CardStoryMediaGalleryTests`.

**Da revisão geral 29 Dez (a confirmar / defeitos):**
- Defeito: o `BlockMediaRule` ainda lê `zoom_image` (vista apagada). Rec.: limpar na próxima ronda do cartão. `TestEvidence/review_29dez/img/cartao-09.jpg`

### R5 · U-CL-CARD-3 E2b · S
**Objetivo (estado final):** o texto das histórias só com peças do kit (`TsList`, `TsNotice`/`TsPanel`); a entrada dos elementos por `UiMotion.Enter`; a capitular em tokens.
**Decisões tuas:** já tomadas: plano U-CL-CARD-3 (28 Dez). Por tomar: nenhuma.
**Passos do agente:** `TestEvidence/rounds/U-CL-CARD-3/plan.md` §2 E, só texto; imagens e vídeo ficam na R4.
- **Prova:** dc-14, 4 looks.

### R6 · U-CARD-FULLVIEW-PAGE · M
**Objetivo (estado final):** a vista cheia de um bloco é um `TsScrollPage` com a cabeça do kit e os chips dos irmãos na barra de filtros; ‹ volta ao cartão como o deixaste; não existe `OpenTakeover`; o Guia, ao mostrar um pormenor, abre a página do item com a moldura.
**Decisões tuas:**
- Já tomadas: DC-11, CA-09, U-KIT-PAGE (`PathPage`), `TsTopBar.Filters` (22 Dez), DC-245 + Média §21.
- Por tomar: nenhuma.
**Passos do agente:** §2.5, §2.10; `AppPathSceneTests` passa a usar `OpenFullView`.
- **Prova:** uma história em vista cheia (chips, pé `TsPageLink`) e o regresso, 4 looks; `PoiCardFullViewSiblingsSceneTests`, `ShowPathSceneTests`.

**Plano aceite (29 Dez):** passos 1–8 do plano do agente, perguntas pela recomendação: (1) o kit ganha `TsScrollPage.Over(layer, rootName, overline, owner)` — o `PageView` nasce no kit, como `TsItemPage.NewView`; nenhum domínio compõe esqueleto; (2) o deslizar entre irmãos fica, como opção do kit `TsScrollPage.Turns(can, turn)` (dono dos gestos: `Services/Runtime/Gestures`); o cartão deixa de ter `SwipeGrab` próprio; (3) Paths alargados a `Services/*`, `kit.md` e `render_index.py`. Mostrar: só `d:` abre a página do item com a moldura (DC-245); `m:`, `@area` e pontos ficam com os cantos na imagem do cartão, sem zoom.

**Da revisão geral 29 Dez (a confirmar / defeitos):**
- Defeito: a vista cheia fica sem título na barra. Rec.: título + caminho na cabeça do `TsScrollPage.Over`. `TestEvidence/review_29dez/img/cartao-08.jpg`

### R7 · U-CL-CARD-3 C′ (navegação) · M
**Objetivo (estado final):** barra, cromo, chip do tempo e `FloatingSlot` são peças do kit; a navegação do cartão é a barra + o bloco «Contents»; o chip do modelo posto assenta pelo topo visto a meio ecrã.
**Decisões tuas:**
- Já tomadas: DC-59/97/118, DC-318/319, DC-06.
- Por tomar: pergunta 2 (rec. apagar), pergunta 5 (lista da barra, da Nav bar).
**Passos do agente:** plano U-CL-CARD-3 §2 C menos os elementos apagados e menos os chips do Takeover (R6); CardTimeChip → `TsChip`; follow-up 1 (`FloatingSlot` lê o topo visto).
- **Prova:** `screens/dc-15-card-navbar.jpg`, `dc-02-full-card-top.jpg` ao lado do Unity, 4 looks; `PoiCardNavBarSceneTests`, NavFacetRuleTests.

**Plano aceite (29 Dez):** plano do agente (`TestEvidence/rounds/U-CL-CARD-3-C/plan.md`); o botão Média já existia desde a R2, passa só para `NavBarRule.Entries` (contagem dos registos do lugar). Apaga também o que só servia os 7 elementos (NavChipRow, NavFacetBar, NavElementRegistry, NavSlotRule, NextUpRule, ProgressMapRule, BarSheetRule, NavFacetRule, NavLabelRule, botão de menu da cabeça). Perguntas pela recomendação: (A) Tabs/Pages com a barra desligada leem como Scroll; (B) só se tiram os campos (ficheiro antigo com elemento apagado → barra; barra desligada de propósito fica desligada); (C) e (F) Paths alargados (TimeControlSceneTests, `Services/Runtime/Words` para as palavras mortas `nav_next_up*`); (E) a linha PointerUp crua do `CardChromeView` vai para a R8/kit (forma nova de `Gesture`). Corrige também os testes já partidos que procuram `Nav_text_tabs_big` e o `CardNavGalleryDefinitions` com tipos apagados na R2. Prova NavFacetRuleTests sai (a regra apaga-se).

**Da revisão geral 29 Dez (a confirmar / defeitos):**
- Defeito (a confirmar com a linha de leitura): a barra acende a secção errada com a História à vista. `TestEvidence/review_29dez/img/cartao-07.jpg`
- Defeito: no Full escuro «Media» às vezes falta na barra. Rec.: investigar antes de fechar a navegação. `TestEvidence/rounds/U-APP-TOUR/tour_card.jpg`

### R8 · U-CL-CARD-3 D′ (folha e fecho) · M
**Objetivo (estado final):** o papel do cartão é a superfície `sheet` do kit, a luz do aro é a `TsReadingLight`, os estilos de secção vêm das cores de família do kit, e não há `CardTokens.uss`; o que fica no cartão está fora das baselines do kit_lint, dos tokens e do owner_lint.
**Decisões tuas:**
- Já tomadas: DC-10, plano U-CL-CARD-3 D.
- Por tomar: as 2 escolhas da folha `TestEvidence/rounds/U-CL-CARD-3/kit_gaps.jpg` (já perguntadas; rec. anel 0,1, luz mais larga + cor da família).
**Passos do agente:** plano U-CL-CARD-3 §2 D menos os px das vistas apagadas e menos «pinos → `TsPointLayer`»; montagem final.
- **Prova:** `card_blocks.jpg` ao lado de dc-02, dc-13, dc-14, dc-15, 4 looks.

**Acrescento (29 Dez, da R3):** cartão quase vazio (lamp_economic: só cabeça + Média · 1) — a Half, o painel Ask Azu tapa o herói e o nome «Feira da Ladra» fica fantasma e cortado sob os botões; o abridor «About» aparece sem conteúdo. Corrigir no dono (folha/herói/abridor), com print a Half e Full nos 4 looks.

**Pergunta ao developer (29 Dez, da R7):** secção escolhida na barra do cartão — hoje disco saliente («raised»); a opção «pill» do Unity é uma cápsula escura cortada que não bate com a maqueta; o dc-15 mostra uma pílula clara (tom da secção) com o disco e a palavra dentro. Rec.: seguir o dc-15 — corrigir a opção «pill» no dono (`TsNavBar`, kit) e fazê-la a escolhida do cartão, nesta R8. Print: `scratchpad/barra_escolhida.jpg` (raw em `TileStories/TestEvidence/rounds/U-CL-CARD-3-C/raw/after_2_about_*` e `pill_2_about_*`).

**Plano aceite (29 Dez):** plano do agente, partido em dois. **R8 (D1):** S1 papel (o `.ts-sheet__paper`/`.ts-surface--sheet` do kit leem o vidro Sheet da tab App, `looks.sheet-glass`; DC-10 passa para o kit; saem as 2 regras do `PoiCard.uss`; print do `TsTopBar` «sheet» na demo Pages), S2 luz (`TsReadingLight.Light`, anel 0,1, banda mais larga + cor da família, valores no tema), S4 `CardTokens.uss` apagado (25 nomes mortos saem; os 2 overrides da barra saem e ganha o tema, print antes/depois; o resto → `--ts-cmp-card-*` em `valores.md` + asset, aos valores de hoje, lidos pela raiz do tema), S6 pílula escolhida no kit `TsNavBar` como dc-15 (pílula clara no tom do acento escolhido, igual para todas as secções, com o disco na cor da secção e a palavra; o cartão usa «pill»), S7 cartão quase vazio nos donos (`HeroRule`: sem imagem o painel não sobe sobre o herói; abridor sem blocos não aparece), S8 forma nova `Gesture.Watch(area, down, up)` para o PointerUp cru do `CardChromeView`. Perguntas pela recomendação: (1) Paths + `Theme.default.asset`, `valores.md`, `FrameworkPaths.cs`, `LivingRoomSceneWiringTests.cs`; (2) S3 + S5 vão para a **R8b U-CL-CARD-3-D2**; (3) a onda é um início do `TsWash`; (4) cor da pílula = maqueta; (5) `CardMenuOverlay.cs` (alterações por commitar que não são destas rondas) fica com `Baseline: kept` → U-CL-CARD-3-D2; (6) `SizeComparison.uss` não se toca, o comentário velho vai no relatório.

**Prints da R8 vistos (29 Dez):** (a) a pílula não bate com dc-15 (o disco está em teal e não na cor da secção, e a lavagem não envolve a palavra) → corrige-se no kit `TsNavBar`; (b) com o papel e a barra no vidro único (0,7), lê-se o texto da página através deles → decisão minha pela recomendação, **a confirmar pelo developer**: as superfícies de papel (a folha do cartão e a barra sobre conteúdo) usam o vidro Sheet da tab App (`looks.sheet-glass`); kit_lint §7 passa a nomear dois níveis de vidro (o vidro único para peças flutuantes e o vidro Sheet para o papel).

**R8 fechada (29 Dez, 1fcac25):** papel e barra no vidro Sheet (Premium opaco, porque a mistura em luz linear deixava a parede ver-se mesmo a 0,97), pílula dc-15 como retângulo lavado com o disco na cor da secção, cartão quase vazio certo, `CardTokens.uss` apagado (nomes → `--ts-cmp-card-*`), `Gesture.Watch`. **Para a R8b (U-CL-CARD-3-D2), além de S3+S5:** (1) vermelhos: `LivingRoomSceneWiring` (a cena aponta para uma folha apagada em 4b2ebe6), `PoiCardSectionsSceneTests` (espera secção Media; a pré-visualização vive no About desde a R2), `LivingRoomBlocks`/`FamilyIconAndWords` (tipo da app fora do registo), `ThemePipelineTests` vista cheia (fundo Premium vs fundo por omissão, causa por provar); (2) `TestEvidence.PathFor` passou a escrever `rounds/` na raiz: testes de rondas antigas reescrevem prints commitados (97 repostos à mão) → testes de rondas fechadas escrevem em `raw/` ou fora do git; (3) campo órfão `tokens:` com `CardTokens.uss` em `EditorIndex.json` e nas cenas Panorama, CardGallery, CardNavGallery; comentários velhos (`SizeComparison.uss`, `CardMenuOverlay.cs:50`); (4) «today» cortado em «Its life». **Perguntas ao developer:** vidro Sheet opaco em todas as superfícies Premium de papel (Pesquisa, faixa do Guia, `TsPanelBar`)? rec. sim; cor da família About: teal (tema) ou castanho (dc-15)? rec. a da maqueta.

**R8b plano aceite (29 Dez):** plano do agente (`TestEvidence/rounds/U-CL-CARD-3-D2/plan.md`), opção B: `TsWash` (nível 1, Editor 1.2.2 «Wash», início plano/fade/bands/wave/tiles), todos os seguimentos da R8, blocos mortos fora; `Navigation`, `Visit`, `CardParts`, `Components.uss`, `SectionStyleRule` e `OpenSectionView` saem das baselines; blocos só de layout ficam como classes de domínio permitidas pelo nome. Causas certas dos vermelhos: cenas com `Guides.uss` apagado + campo `tokens:` órfão; teste à espera da secção Media (não existe desde md-25); `media_preview` fora de `Ordered`; limiar de contagem; vista cheia em papel desde e58f5b3 (o teste está velho, o tema fica). «Media» que some: o teardown deixa o `MediaService` com lista vazia → corrige-se no serviço. «today» cortado → opção Fit no `TsTimeline`. `PathFor`: só rondas com ficheiro aberto escrevem na pasta seguida. Diagnostica também ThemeParity, GlassRoleGuard, OneGlassCensus e PoiCardLiveUpdate. **Nova R8c U-CL-CARD-3-D3:** `PoiCard.uss` e `Media.uss` fora da baseline com opções novas do kit (aro e elevação da moldura do bloco, texto sobre imagem, capitular, sombra da secção).

**Da revisão geral 29 Dez (a confirmar / defeitos):**
- Defeito: o título «Ribeira Palace» lê-se através do painel do Guia sobre o cartão. Rec.: superfície opaca no dono (ver `guide/_guide.md`). `TestEvidence/rounds/U-APP-TOUR/tour_guide.jpg`

### R9 · U-DC29 parte 1 · M
**Objetivo (estado final):** em repouso a imagem do herói continua por trás do painel do Guia até ao topo da faixa de azulejos e esvai-se no papel; palavras e painel no sítio (cabeça a ~387 pt).
**Decisões tuas:** já tomadas: DC-324/325, DC-329, DC-330. Por tomar: nenhuma.
**Passos do agente:** `_6.15_Foundation_Review/plans/U-DC/U-DC29_go.md` parte 1; um só dono `HeroRule`.
- **Prova:** `screens/dc-03-guide-panel-rest.jpg` (**ver aqui:** onde a imagem acaba) lado a lado, 4 looks + tablet/deitado.

### R10 · U-DC29 parte 2 «See it as» · M
**Objetivo (estado final):** a fila «See it as» logo a seguir ao herói filtra os blocos do cartão pelos interesses da parede.
**Decisões tuas:** já tomadas: DC-04, DC-331. Por tomar: DC-332 (casa dos interesses = termos `interest`, provisória do Arquiteto 14 Dez) e a maqueta da fila (não há print decidido), antes da ronda.
**Passos do agente:** `U-DC29_go.md` parte 2, depois da maqueta.

## 5. Perguntas para o developer
1. **Blocos de média do autor.** Hoje o autor pode pôr no cartão uma galeria, um vídeo, um 3D, etc., cada um com o seu visualizador. Decidiste que o cartão só tem pré-visualizações. **Recomendo:** o cartão deixa de ter blocos de média escritos pelo autor; a Média aparece só no Best of (ou faixa) + no máx. 1 «uau», que já existem, e o autor escolhe o que lá vai com a ☆ (5.1) e a linha 3.3.4 «Media blocks on the card». Uma só maneira (MD-244). Alternativa: um bloco «um item» que o autor põe onde quer (mais um tipo para manter).
2. **Outros elementos de navegação do cartão.** Há 7 (folha da barra, árvore em gaveta, «Up next», mapa de progresso, páginas por família, chips de tipo, separadores com chips) guardados «para refazer mais tarde»; o Editor não oferece nenhum e nenhuma maqueta os mostra. **Recomendo:** apagar os 7 (e o menu, se só eles o usam); a barra + o bloco «Contents» chegam. O «Up next» (DC-06, desligado por omissão) fica como linha «mais tarde» no Editor, para refazer de uma maqueta se o quiseres.
3. **Botões «Show on the wall» e «See it here in 3D».** Hoje vivem na secção Média, que deixa de ter blocos. **Recomendo:** passam para a secção Visit (onde está «onde na parede»); «See it here in 3D» passa a abrir a página do item 3D já na parede (a mesma ação do «On the wall» da Média) em vez de ter caminho próprio.
4. *(só confirmar)* **Imagens das histórias sem ficha na Média.** **Recomendo:** sem ficha, a imagem não abre nada; com ficha (ou com um pormenor desenhado) abre a página do item.
5. **Secções da barra** (aberta na Nav bar §1): o print tem Guide · About · Stories · Media · Games · Visit; a MD-228 diz Guide · About · Media · Animate · Stories · Games, com o Visit no fim do About. **Recomendo** a da MD-228 quando o Animate existir (bloco D da Média); até lá fica a do print.

### Notas

## Em aberto (sem ronda)
- Bloco História como dc-14: «Watch», «Tell it on the wall» e «Stories here» não existem no Unity e não têm ronda. Rec.: uma ronda S antes da R9/R10. `TestEvidence/review_29dez/img/cartao-07.jpg`
- «Watch» do bloco História: o que abre, o vídeo da Média ou a visita do Guia? Por decidir. `TestEvidence/review_29dez/img/cartao-07.jpg`
- Pé: «Learn more» e «Suggest a correction» continuam por conferir (DC-14; a R8 fechou sem os ver). Rec.: conferir na R8b/R8c. `TestEvidence/review_29dez/img/cartao-01.jpg`
