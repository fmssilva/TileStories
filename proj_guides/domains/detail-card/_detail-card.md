# Cartão de detalhe · plano do domínio (v2, 30 Dez)
O cartão de um lugar: a folha (Peek · Half · Full), a cabeça, o herói, o painel do Guia, os blocos por secções, a barra, o Mini e o cartão na parede. Plano do líder de domínio (28 Dez). R0-R8b construídas; abertas: U-CARD-TIDY, U-CARD-PAGES, U-CARD-AR-3D, R8c, bloco História, R9, R10. Maquetas decididas: `screens/` (17 prints, `screens.json`).

**Como ler.** Secções = rondas, pela ordem. Por funcionalidade: título · 2-4 linhas · prints · a decisão logo por baixo. 🔵 decidido por ele (id, data) · 🔴 aberto · 🟢 recomendação (tomada até ele dizer outra coisa). Ronda feita = secção curta «Construído». Referências e histórico nos Apêndices A e B.

**Regra deste doc (dele, 28 Dez):** o cartão só constrói o que é dele. O que outro domínio já tem (página do item e galeria da Média, Mini, Guia, contentor no mundo, barra, cabeça, esqueletos de página) entra no cartão como **pré-visualização** ou **chamada** para esse dono, nunca como cópia. Nenhuma vista do cartão se porta para o kit sem dizer o dono da sua função (`python tools/owner_lint.py --who "<função>"`).

**Um só doc do Cartão.** Fontes: `_4.2_TileStories_Lab/design_review/decisions/detail-card.md` (DC), `card.md` (CA), `wall-panel.md` (WP), `domains/media/_media.md` + `domains/media/arquivo/decisions.md` (MD), `domains/navbar/` (NB), `domains/guide/_guide.md`; a mais recente ganha (também em parte). **Cartão ↔ Média:** o que o cartão faz com a Média (rondas R1-R4, R6, U-CARD-*) vive aqui; o que a Média mostra (Best of, galeria, página do item, Mini) vive em `../media/_media.md` (§10.6 Best of, §1 galeria, §2 item, §10.3 Mini). Revisão de 30 Dez: `../media/review_card_media.md`.

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`, e cola o print por baixo. Sem nota = fica como está.

## 0. O fluxo do visitante
1. Toca num lugar → o cartão abre em **Half**: herói (imagem, sobretítulo, título, categoria) e o painel do Guia («Tap and I'll show you …»).
2. Sobe para **Full**: a cabeça (✕ · título/caminho · Ecrã‖Parede · ⌄) e a **barra** (Guia 1.º · secções); a secção acesa segue a linha de leitura.
3. **About:** factos, «Its life» (move a parede no tempo), o **Best of** da Média (toca num mosaico → página do item; ‹ volta ao mesmo scroll), «Did you know?», texto…
4. **Stories:** o bloco História → «Read the story ›» abre a **vista cheia** (chips dos irmãos, deslizar entre eles); uma imagem da história com ficha → página do item.
5. Botão **Media** da barra → galeria da Média; **Visit** → info prática, «Show on the wall», «See it here in 3D».
6. ⌄ baixa a Peek; ✕ fecha; sair com som → Mini (cara do som; sem som, a do lugar); na parede (tablet) o mesmo cartão num painel do contentor.
- Muda com 🔵 30 Dez (U-CARD-PAGES): galeria e vista cheia passam a páginas novas no caminho; tocar no herói abre a página do item.

## O cartão hoje
### Paragens e cromo
| Peça | O que é | Dono | Decisões |
|---|---|---|---|
| Folha | Peek · Half · Full; deitado = folha lateral | kit `TsSheet` forma «paragens» | CA-07, WP-111, U-CL-CARD-SHEET |
| Cabeça | ✕ · título (Full; entra quando o do herói passa) / caminho · disco Ecrã‖Parede (um botão com o ícone do outro sítio) · ⌄; faixa 36 % → 0 só até à base dos botões | kit `TsTopBar` · caminho = Nav bar `PathLineView` | CA-01, DC-96/183/292, DC-312, DC-320, MD-284, NB-79..98, U-CL-CARD-2 |
| Barra | Guia (1.º, aceso, não deforma) · secções; neutra no topo; acende a secção que segura a linha de leitura | Nav bar `TsNavBar` | DC-43, DC-59, DC-97, DC-118, DC-318/319, DC-351, NB-01..20 |
| Mini | ✕ · miniatura · texto · ↺10/❚❚ · ‹ · Azu S · ⌃ (a mesma ordem nos 4 Minis) | kit `TsMini`; a cara do lugar = cartão; o som = Média; o Azu = Guia | WP-20..29, MD-389/491/501/508, DC-364/367 (GU1c) |
| Na parede (tablet) | o mesmo cartão num painel do contentor | contentor no mundo (`Place(id).Open(PanelAsk)`) | MD-171/226/227, D8, U-CL-CARD-WORLD |

### O corpo, pela ordem (DC-04, DC-16, DC-323, MD-669)
1. **Herói** (cartão): imagem do lugar, sobretítulo · título · linha da categoria (DC-311); parallax e palavras que sobem (DC-03/296/299); altura por paragem (DC-324/325).
2. **Painel do Guia** (Guia): cabeça «Tap and I'll show you …» = a entrada da visita (DC-40/54), «TRY ASKING», campo (DC-41/313).
3. **«See it as»** (cartão, por construir, §16).
4. **About** (cartão): factos «Rows» + «Its life» (DC-306/307), **Best of da Média logo a seguir aos factos** (MD-669, `_media.md` §10.6), «Did you know?» Flip (DC-308), texto, citação, estado, passos, amostras, ações.
5. **Stories** (cartão): o bloco História (DC-323), «Stories here» (DC-05), linha do tempo, pessoas, capítulos, comparar, diálogo.
6. **Media** (Média): sem blocos no corpo; o botão da barra abre a galeria da Média (MD-638/677, md-01).
7. **Animate** (Média, mais tarde): o botão abre a página Animate (MD-68/358, `_media.md` §9.1). Hoje o bloco `animate` (`Blocks/Animate/*`) é um esboço que não desenha nada (`ShowsFor` sempre falso).
8. **Games** (cartão até ao domínio Jogos, DC-98): pergunta, sondagem, recolher; «Was this useful?» junta-se aqui (Community → Play).
9. **Visit** (cartão até ao domínio Visitar, DC-98): info prática, onde na parede, mapa de hoje, relacionados, «Show on the wall», «See it here in 3D».
10. **Pé:** «Learn more» + «Suggest a correction» · «Add something» (DC-14); as Fontes fecham o cartão.

Estados vazios: secção sem blocos não aparece; a barra só com ≥ 2 secções; lugar pobre = herói + painel + About + prateleira + pé, sem barra (DC-13, DC-49, DC-128). Uma só foto = a do herói, sem Média (DC-32). O `dc-17-poor-place.jpg` é mais antigo que DC-40 (sai «Start the guide» do herói) e DC-88 (sai o pino): vale só a estrutura.

### Pré-visualizações e chamadas (o que o cartão mostra de outro dono)
| No cartão | Dono da função | Peça | Toque abre | O cartão guarda | Decisões |
|---|---|---|---|---|---|
| Best of · faixa · «uau» | Média (`_media.md` §10.6) | `MediaPreviewView` + `MediaTileView` em `TsMediaGrid`; `MediaHighlightsRule.Pick` | mosaico → página do item (`OpenMedia(key)`); resto e «Explore all» → galeria (`OpenMedia("")`) | nada: lê o conjunto do lugar | MD-141/142/156/602/669/676/681/684/697 |
| Média na barra | Média | `MediaGalleryPage` na ranhura do cartão (`MediaGalleryMount`, `AppMediaHost.cs`) | a galeria, ⌄ do cartão, sem caminho (→ U-CARD-PAGES) | nada | MD-107, 638, 677, 567 |
| Imagens das histórias | Média (página do item) | `PictureElement`/`PicturePairElement`/`CarouselElement` (ilustração do cartão) | página do item desse registo | a imagem no texto | `_media.md` §10.2 (22 Dez), 28 Dez |
| Vídeo das histórias | Média | `VideoElement` = mosaico da Média em ciclo mudo (`MediaTileMotion`) | página do item | o cartaz | 28 Dez, MD-698 |
| Mini com som | Média (`MiniPlayerRule`, `MediaService.Held`) | `TsMini` | o item no mesmo ponto | a cara do lugar | `_media.md` §10.3, MD-389/491 |
| Painel do Guia | Guia | `GuidePanelView` em `GuidePanelHost` | — | a ranhura depois do herói e o `CardGuideButton` (só entrada) | DC-41, DC-349 |
| O Guia mostra um pormenor `d:` | Média (página do item) + kit `TsShowFrame` | — | página do item, moldura no pormenor | os cantos no bloco à vista | DC-245, DC-173/196, `_media.md` §10.2 |
| «See it here in 3D» (`place_in_ar`) | Média 3D + contentor (`group.Lay`) | bloco do cartão com caminho próprio (→ U-CARD-AR-3D) | o modelo na parede | o botão | U-MD-3D-WORLD |
| «Show on the wall» (`show_on_wall`) | contentor (`ChosenPlaceGuide`) | botão do cartão | baixa a folha a Peek; o contentor enquadra o marcador | o botão | DC-88, DC-272 |

### Blocos que são do cartão
| Blocos | Kit (feito) | Editor | Dados | Settings | Navegação |
|---|---|---|---|---|---|
| About: `quick_facts`, `rich_text`, `fun_fact`, `pull_quote`, `status`, `process_steps`, `swatches`, `actions` | B1 ✓ (`TsListRow.Value`, `TsGrid`, `TsPanel`, `TsRingMark`, `TsStatusDot`); `screens/dc-13-about-body.jpg` (ver aqui: factos em linhas, «ITS LIFE», «DID YOU KNOW?» + «Tap to reveal») | 3.3.6, 4.3 (Its life line) | `card.blocks[]` | — | «Its life» move a parede (`TimeState`) |
| Stories: `story`, `timeline`, `person`, `story_chapters`, `compare_points`, `dialogue` | B2 ✓ (`TsPager`, `TsBubble`, `TsAvatarButton` Initials, `TsChoice`) | 3.3.6 | `card.blocks[]` | — | vista cheia (§7) |
| Games: `knowledge_check`, `poll`, `collect`; `feedback` | B1/B2 ✓ (ficam até o domínio Jogos decidir, DC-98) | 3.3.6 | `card.blocks[]`; respostas em `ts.card.*` (memória) | — | — |
| Visit: `practical_info`, `wall_locator`, `today_map`, `related` | B3a/B3b ✓ (`TsAxis`, `TsPictureLink`, mapa lado a lado; até o domínio Visitar, DC-98) | 3.3.6, 4.3 | `card.blocks[]` | `visit.maps` (Geo) | vizinho → abre esse lugar |
| Meta: `sources`; pé «Learn more» | B1 ✓; «Learn more» 🔴 por conferir | 3.3.6 «Learn more» | `place.learnMore` | — | ligação externa |

## Rondas
| § | Ronda | Tam. | Faz | Estado |
|---|---|---|---|---|
| 1 | R0 U-TOOLS-OWNER | — | `owner_lint` + `owners.json` + baseline | ✓ (falta renomear as etiquetas da baseline) |
| 2 | R1 U-CARD-MEDIA-DATA | M | dados dos blocos de média → registos; `media.items` explícito | ✓ 4a09609 |
| 3 | R2 U-CARD-MEDIA-PREVIEW | M | só o Best of; 8 vistas do autor apagadas | ✓ 6456dba |
| 4 | R3 U-CARD-AUDIO-MINI | M | sem Guia áudio; Mini da Média | ✓ (29 Dez) |
| 5 | R4 U-CARD-ELEMENT-TAPS | S | imagens das histórias → página do item | ✓ (29 Dez) |
| 6 | R5 U-CL-CARD-3 E2b | S | texto das histórias no kit | ✓ 6a0a836 |
| 7 | R6 U-CARD-FULLVIEW-PAGE (+ U-CARD-TESTS-REPOINT, U-CARD-SHOW-FIX) | M | vista cheia no `TsScrollPage.Over`; `OpenTakeover` fora | ✓ (29 Dez; 50e539e) |
| 8 | R7 U-CL-CARD-3 C′ | M | navegação = `TsNavBar` + «Contents» | ✓ (29 Dez) |
| 9 | R8 U-CL-CARD-3 D′ | M | papel, luz, `CardTokens.uss` apagado, pílula | ✓ 1fcac25 |
| 10 | R8b U-CL-CARD-3-D2 | M | `TsWash`, limpeza dos ficheiros do cartão | ✓ 3bc8340 |
| 11 | **U-CARD-TIDY** | S | restos mortos, ajuda errada, `RegionRectRule` → Média | 🔴 a seguir |
| 12 | **U-CARD-PAGES** | M | galeria e vista cheia na camada de páginas da app; toque no herói | 🔴 depois da U-KIT-LAYERS-2 |
| 13 | **U-CARD-AR-3D** | M | «See it here in 3D» = página do item 3D na parede | 🔴 |
| 14 | R8c U-CL-CARD-3-D3 | M | `PoiCard.uss` e `Media.uss` fora da baseline | 🔴 depois das rondas da auditoria app real vs kit (BOARD) |
| 15 | Bloco História como dc-14 | S | «Watch», «Tell it on the wall», «Stories here» | 🔴 sem id; 🟢 antes da R9/R10 |
| 16 | R9 U-DC29 parte 1 | M | herói até à faixa | 🔴 |
| 17 | R10 U-DC29 parte 2 | M | «See it as» | 🔴 espera DC-332 + maqueta |

## 1. R0 · U-TOOLS-OWNER · ✓ construída
**Construído:** `tools/owner_lint.py --who "<função>"` diz o dono; o `round_check` acusa uma cópia nova; `tools/owners.json`, `tools/owner_lint.baseline`. 🔵 28 Dez: regra «Owner first, never a port» (`__AI_worker.md`).
- 🔴 Falta: renomear as etiquetas da baseline para as rondas deste doc, na 1.ª ronda que tocar no ficheiro:

| Ficheiro(s) | Etiqueta hoje | Ronda |
|---|---|---|
| `Blocks/Media/*` (BeforeAfter, Gallery, Hotspot, ModelTurntable, Panorama, Preview, Video, ZoomImage) | M1 | R2 |
| `Blocks/Media/VideoPanel.cs`, `Sheet/Screen/ZoomPanSurface.cs` | M3 | R2 |
| `Audio/Screen/CardAudioCoordinator.cs`, `Blocks/Guides/AudioGuideBlockView.cs` | M2 | R3 |
| `Elements/PictureElement.cs`, `PicturePairElement.cs`, `PictureViewer.cs`, `VideoElement.cs` | M3 | R4 |
| `OnWall/World/CardOnWallView.cs`, `Sheet/Screen/CardFullViewOpener.cs`, `IBlockView.cs`, `PoiCardSheetView.cs` (`OpenTakeover`) | M3 | R6 |
| `Sheet/Screen/TakeoverView.cs` | M4 | R6 |
| `Navigation/Screen/BottomBarNavView.cs`, `TabsNavView.cs`, `IconTabsNavView.cs` | U-CL-CARD-3 | R7 |

(Os ficheiros já foram quase todos apagados nas R2-R7: a limpeza pode ser só tirar as linhas mortas.)

## 2. R1 · U-CARD-MEDIA-DATA · ✓ construída
**Construído (4a09609):** 5 lugares com `places/<id>.json › media.items` explícito, pela ordem que o cartão mostrava (`CardMediaFilesRule`, herói incluído); 11 registos novos; o que os blocos guardavam está nos registos (`Media/Editor/MediaRecordsMove.cs` ganhou `Gallery`, `ZoomImage`, `Hotspot`, `Video`, `Model`, `Panorama`, `Items`; tabela no Apêndice A1); plano a seco lido para LivingRoom e Panorama, depois `Apply`. Primeira por uma razão dura: o conjunto de média era **implícito** (MD-302/363; nenhum lugar da LivingRoom tinha `media.items`): apagar os blocos antes apagava a Média do lugar.
- 🔵 Já tomadas: um registo por média (DC-241, MD-302/363); o movimento único do Editor (MD-303, MD-580); pontos com `opens` = caminho ShowTarget (MD-351/403); o Hotspot duplicava os pontos (MD-414, coberto pelos 28 Dez); `start_heading`, Guia áudio e antes/depois já movidos (U-MD8b, U-MD7b, U-MD6b).
- 🟢 Tomadas: escrever `media.items` (muda a MD-580); campos sem casa saem (`fit` e `auto_spin` do 3D, `before_label`/`after_label`: a página mostra os anos do `when`); uma legenda já no registo ganha à do bloco.
- Prova: página do item de cada registo mexido e a galeria, antes/depois, 4 looks, ao lado de `../media/screens/md-03-item-video.jpg` (ver aqui: capítulos, título) e `md-16-points-links.jpg` (ver aqui: lista dos pontos, ponto 2 aberto). Editor: 5.1 mostra os valores movidos; 3.3.4 deixou de dizer «· from a card».
- Seguimentos → Média (`_media.md` §5 U-MD-TIDY): título = nome do ficheiro quando não há nome nem legenda curta; fila de capítulos do md-03; nome por língua. Dados Panorama: células sem língua (`"|expert"`) e legendas do Castle Keep (`_media/_todo.md`).

## 3. R2 · U-CARD-MEDIA-PREVIEW · ✓ construída
**Construído (6456dba, 29 Dez):** o corpo do cartão não tem nenhum bloco de média do autor; a Média aparece só pelo Best of (ou faixa, + no máx. 1 «uau») em About depois dos factos e pelo botão Media da barra (`NavBarRule.Entries` dá o botão com ≥ 1 registo no conjunto, mesmo sem blocos). As 8 vistas do autor e os seus testes apagados (Apêndice A2); dados antigos saltam ao ler e saem ao gravar (as duas paredes gravadas uma vez); Ar → Visit; kit `TsMediaTile` Flush/Corner (o vivo esconde a foto) e `TsMediaGrid` Height; garantia nova `PlaceMediaSourceTests` («cada ficheiro que um lugar mostra existe»).
- 🔵 28 Dez (ele): o cartão só tem pré-visualizações da Média; tocar abre a página da Média e acaba aí; todas as vistas cheias antigas do cartão apagam-se (imagem/zoom, controlos do vídeo, lupa e pontos, áudio, 3D/360, antes/depois). Também MD-141/156/602/676 (forma), MD-669 (lugar), MD-684/697 (toques), MD-142 (uau e faixa), MD-638/677, MD-244 («Media preview block = Best of»), `_media.md` §1.1 (uma regra, duas vistas).
- 🟢 Pergunta 1 (tomada): sem blocos de média do autor; o autor escolhe com a ☆ (5.1) e 3.3.4 «Media blocks on the card»; uma só maneira (MD-244). Alternativa recusada: um bloco «um item» onde o autor quiser.
- 🟢 Pergunta 3 (tomada, 1.ª parte): «Show on the wall» e «See it here in 3D» passam para Visit. 2.ª parte → U-CARD-AR-3D (§13).
- 🟢 Plano 28 Dez (tomadas): tipo `media_preview` (MD-244), não oferecido na Library; herói `model_turntable` desenhado pelo mosaico e movimento da Média (sem rodar com o dedo); aspeto limpo pelo kit (`TsOpenRow`, opção de altura no `TsMediaGrid`); `VideoPanel`/`ZoomPanSurface` ficaram até à R4; junção Guides → Media saiu na R3.
- Editor: saíram 3.3.6 «A media block's media», «Before and After · Two stops», «Media here cells», as formas de galeria em 5.2 («Gallery layout», «Carousel · Order», «Picture viewer»), 4.6 «Picture viewer · Video player», 4.3 «Video · Captions on at start» (omissão = 1.2.9 › Item page › Captions); 4.3 «In the world» deixou de listar estes tipos. `captions_start` por bloco → omissão da app/parede + `sound.captions`; a MD-674 caiu com os blocos.
- Prints: `../media/screens/md-25-entries.jpg` (ver aqui: o painel da esquerda), `md-01-gallery-s.jpg`; prova `card_media_before_after.jpg` + item aberto + cartão depois de ‹ no mesmo scroll.
- Seguimentos: `BlockMediaRule` (Parede) ainda lê `zoom_image` → próxima ronda da Parede (`TestEvidence/review_29dez/img/cartao-09.jpg`); `EDITOR_INDEX.md` por re-render; m_lamp_11 fora da lista (scan só Editor) → `_media.md` §8; o botão Media do On tap desapareceu aqui → **U-ONTAP-MEDIA** (S, domínio On tap; OT-11 = Guide · About · Media · Save).

## 4. R3 · U-CARD-AUDIO-MINI · ✓ construída
**Construído (29 Dez):** sem bloco Guia áudio nem família Guides (AT-261); o áudio do lugar é a linha de áudio da Média → página md-04; sair com som → Mini da Média (md-24), ⌃ volta ao mesmo ponto; minimizado com som ganha a cara do som, sem som a do lugar (dc-06, DC-315); leitores renomeados `Media*` (CardAudioService, CardVideoService, ICardAudio, ICardVideo, CardAudioPlayer, CardPreviewService/Stage, CardAudioState/CardVideoState; `CardVideoPlayer` → Média); `CardAudioCoordinator` saiu («Keep Audio Playing» = 1.2.9 › Leaving while playing); `CardMiniFace` fica com a cara do lugar e o ↺10 do Guia (DC-364); código morto (ClipLengthField, ClipLengthReader, ramo do clip em `ReadingTimeRule`) fora; dados já movidos na U-MD7b (m_lamp_3, m_lamp_economic_1, m_lamp_military_1 com `transcript`), blocos e `card_settings.container.keep_audio_on_close` fora; settings `media.speed`, `sound.captions` (Média); bug corrigido: `MediaItemPage.ShowTime` antes da barra.
- 🔵 DC-02, DC-15, DC-16, DC-29, MD-389/491/501/508, DC-364/367, MD-303; o «Listen» já saíra do herói (o dc-01 não o mostra).
- 🟢 Plano aceite 29 Dez (passos 0-8), perguntas pela rec.: Paths alargados; minimizado com som → cara do som, ⌃ abre o item e o ‹ do item volta ao cartão; a família Guides apaga-se.
- Editor: saíram 4.3 «Audio guide · Captions on at start» e «Speeds», 3.3.6 «A media block's media»; 4.1 «Mini player» perdeu «Keep Audio Playing».
- Prints: `screens/dc-06-mini.jpg` (ver aqui: 2.ª linha do Mini = sobretítulo do herói), `../media/screens/md-24-media-mini.jpg`, `md-04-item-audio.jpg`; `MiniSceneTests`, `OneAzuSceneTests`.
- Seguimentos: cartão quase vazio → R8 (feito); capa do Mini sem poster, `MediaService.Holding`, linha de áudio sem duração → `_media.md` §5; `card_settings.container.audio_when_another_starts` e `audio_android_output_poll` → Definições da Média no fecho; chaves mortas do CardStrings → §11.

## 5. R4 · U-CARD-ELEMENT-TAPS · ✓ construída
**Construído (29 Dez):** imagem/par/carrossel de uma história → página do item do registo do ficheiro (sem registo: nada; só na página da história), ‹ volta ao mesmo scroll; vídeo da história = mosaico da Média em ciclo mudo que abre o item; `PictureViewer`, `ZoomPanSurface`, `VideoPanel`, o tipo visualizador do `CardPath` (ViewerKind/ViewerAddress) e `OpenTakeover` apagados; Editor Tap = «Opens the item» · «None» (ajuda: «abre a página do item quando a imagem tem ficha na Média»).
- 🔵 `_media.md` §10.2 (22 Dez: uma imagem com ficha abre a página do item, a única); 28 Dez.
- 🟢 Pergunta 4 (tomada, 29 Dez R4): sem ficha a imagem não abre nada; com ficha (ou com um pormenor desenhado, DC-241) abre o item. `TestEvidence/review_29dez/img/media-07.jpg`
- Prints: `screens/dc-14-stories-block.jpg` (ver aqui: a imagem da história) → item → ‹; `CardStoryMediaGalleryTests`.
- Seguimentos → §11 (`open_viewer`/`play_in_place` em painting.json, EditorIndex 4.6/5.2); «Watch» do dc-14 → §15.

## 6. R5 · U-CL-CARD-3 E2b · ✓ construída
**Construído (6a0a836):** texto das histórias no kit: `TsList` (Marker), `TsListPoint`, nota em `TsPanel` «well», `TsTones`, `TsDivider` Strong, barras 4 px, C30 px → tokens; a capitular segue o tamanho do texto; entrada por `UiMotion.Enter`. Plano `TestEvidence/rounds/U-CL-CARD-3/plan.md` §2 E. Prova dc-14, 4 looks.

## 7. R6 · U-CARD-FULLVIEW-PAGE · ✓ construída
**Construído (29 Dez):** vista cheia de um bloco = kit `TsScrollPage.Over(layer, rootName, overline, owner)` (papel; o `PageView` nasce no kit, como `TsItemPage.NewView`) + chips dos irmãos fixos na barra (`TsTopBar.Filters`) + deslizar entre irmãos `Turns(can, turn)` (`SwipePageRule` → `Services/Runtime/Gestures`; o cartão perdeu o `SwipeGrab` próprio) + pé `TsPageLink`; `CardPath` fica (é o `PathPage` do cartão); ‹ volta ao bloco como o deixaste (U-KIT-PAGE), voltar do telemóvel pelo `PathPage.BackLast`; `d:` do Guia → página do item da Média com cantos dourados; `CardShowMark` sem zoom; painting.json taps → `open_item`; kit `TsChipRow.Reveal`, `TsScroll.ShowAcross`, `PageView.Content`. Depois: **U-CARD-TESTS-REPOINT** ✓ 50e539e (19/20 verdes de novo, nenhum apagado: testes do Guia apontam para `b:<MediaMainKey>/m:<record>`) e **U-CARD-SHOW-FIX** ✓ (`d:` com o item aberto no registo vai direto; `ShowBlock` aceita as chaves da pré-visualização; `@area` sob `m:<record>` marca esse mosaico).
- Mostrar: `CardShowTargets` regista os alvos do cartão; cantos e barra dourada vêm do kit (`TsShowFrame`, Helpers).
- 🔵 DC-11, CA-09, U-KIT-PAGE (`PathPage`), `TsTopBar.Filters` (22 Dez), DC-245 + `_media.md` §10.2.
- 🟢 Plano aceite 29 Dez (Paths alargados a `Services/*`, `kit.md`, `render_index.py`): só `d:` abre a página do item com a moldura (DC-245); `m:`, `@area` e pontos ficam com os cantos na imagem do cartão, sem zoom. O aspeto do `screens/dc-09-zoom.jpg` (ver aqui: cantos dourados, ✕ suave) vale agora na página do item.
- Editor: 4.6 «Back · Breadcrumb · Top bar · Page chrome» sem mudança.
- Prova: uma história em vista cheia e o regresso, 4 looks; `PoiCardFullViewSiblingsSceneTests`, `ShowPathSceneTests`, `AppPathSceneTests` (usa `OpenFullView`).
- 🔴 Seguimentos → kit: (a) Premium escuro, 2.º print da demo mostra o título da 1.ª página na barra; (b) vista cheia parada: barra só com ✕ e ‹, sem título → 🟢 título + caminho na cabeça (entra na §12). `TestEvidence/review_29dez/img/cartao-08.jpg`. Palavra `viewer_position` dona do índice apagado → ronda de palavras. A 1.ª pista ainda anda a mão até à imagem (~1,4 s, DC-179). → ronda do Guia/Editor: aviso na linha de pistas quando dois `d:` numa página fechada ficam a menos de ~4 palavras; `media_wow_*` não corrido.

## 8. R7 · U-CL-CARD-3 C′ · Navegação · ✓ construída
**Construído (29 Dez; plano `TestEvidence/rounds/U-CL-CARD-3-C/plan.md`):** navegação = `TsNavBar` + bloco «Contents»; os 7 elementos (folha da barra, árvore em gaveta, «Up next», mapa de progresso, páginas por família, chips de tipo, separadores com chips), as 3 bases (BottomBar, Tabs, IconTabs), `BuiltInNavElements` e o que só os servia (NavChipRow, NavFacetBar, NavElementRegistry, NavSlotRule, NextUpRule, ProgressMapRule, BarSheetRule, NavFacetRule, NavLabelRule, botão de menu da cabeça) apagados; botão Média pelos registos do lugar; chip do tempo = `TsChip`; chip do modelo posto pelo topo visto (`FloatingSlot`); chaves antigas → barra; 4.2 Next Up «later»; erro corrigido: o salto da barra nas páginas abria a página nova no fim do scroll (contava como lida); corrigidos os testes partidos que procuravam `Nav_text_tabs_big` e o `CardNavGalleryDefinitions` com tipos apagados na R2; `NavFacetRuleTests` saiu com a regra. Ficam `NavBarView`, `NavController`, `CardLayoutView`, `CardNavModel`, `NavBarRule`, `NavContentsBlockView`; Editor 4.2 Sections e 4.6 «Navigation bar · Section pager · Open Row · Expand Row»; dados `card.json › card_settings.navigation`. Tocar = saltar para a secção (Média = abrir a galeria).
- 🔵 DC-59/97/118, DC-318/319, DC-06.
- 🟢 Pergunta 2 (tomada): apagar os 7; «Up next» (DC-06, desligado) fica como linha «mais tarde» no Editor. Perguntas do plano pela rec.: (A) Tabs/Pages com a barra desligada leem como Scroll; (B) só se tiram os campos (ficheiro antigo com elemento apagado → barra; barra desligada de propósito fica); (C)/(F) Paths alargados; (E) o PointerUp cru do `CardChromeView` → R8 (`Gesture.Watch`).
- Prints: `screens/dc-15-card-navbar.jpg` (ver aqui: Guia 1.º com o Azu, secção escolhida em disco cheio, palavras na cor da secção), `dc-02-full-card-top.jpg`, `../navbar/screens/barra-cartao.jpg`; `PoiCardNavBarSceneTests`.
- 🔴 Pergunta 5 (dona Nav bar §1): o print tem Guide · About · Stories · Media · Games · Visit; a MD-228 diz Guide · About · Media · Animate · Stories · Games, com o Visit no fim do About. 🟢 a da MD-228 quando o Animate existir; até lá a do print.
- 🔴 Defeito (a confirmar com a linha de leitura): a barra acende a secção errada com a História à vista. `TestEvidence/review_29dez/img/cartao-07.jpg`
- `CardMenuOverlay.cs`: fica só se o glossário e a folha de conteúdos o usarem (aí → `TsSheet` + `TsVeil`); tem alterações por commitar de outros → `Baseline: kept` → R8c.

## 9. R8 · U-CL-CARD-3 D′ · Folha e fecho · ✓ construída
**Construído (1fcac25, 29 Dez):** papel e barra no vidro Sheet da tab App (`looks.sheet-glass`; Premium opaco, porque a mistura em luz linear deixava a parede ver-se mesmo a 0,97); luz `TsReadingLight.Light` (anel 0,1, banda mais larga + cor da família); pílula escolhida no kit `TsNavBar` como dc-15 (retângulo lavado no tom do acento, igual para todas as secções, disco na cor da secção + palavra; o cartão usa «pill»); cartão quase vazio certo (`HeroRule`: sem imagem o painel não sobe sobre o herói; abridor sem blocos não aparece); `CardTokens.uss` apagado (25 nomes mortos fora; overrides da barra fora; o resto → `--ts-cmp-card-*` em `valores.md`); `Gesture.Watch(area, down, up)`.
- 🔵 DC-10 (passa para o kit), plano U-CL-CARD-3 D.
- 🟢 Folha `TestEvidence/rounds/U-CL-CARD-3/kit_gaps.jpg` (tomada no plano): anel 0,1; luz mais larga + cor da família.
- 🟢 Plano aceite 29 Dez, perguntas pela rec.: Paths + `Theme.default.asset`, `valores.md`, `FrameworkPaths.cs`, `LivingRoomSceneWiringTests.cs`; S3 + S5 → R8b; a onda é um início do `TsWash`; cor da pílula = maqueta; `SizeComparison.uss` não se toca.
- Prova: `card_blocks.jpg` ao lado de dc-02, dc-13, dc-14, dc-15, 4 looks.
- 🔴 → ele: vidro Sheet opaco em todas as superfícies Premium de papel (Pesquisa, faixa do Guia, `TsPanelBar`)? Hoje coberto pela **U-KIT-GLASS-SEEN** (o vidro corrigido no dono, o remendo «Premium opaco» revisto) e pelo 🔵 30 Dez «c» (+0,25 só em barras e painéis sobre conteúdo, U-KIT-LAYERS-2). 🟢 fechar a pergunta por aí.
- 🔴 → ele: cor da família About, teal (tema) ou castanho (dc-15)? 🟢 a da maqueta (folha f25 da R8b).
- 🔴 Defeito: o título «Ribeira Palace» lê-se através do painel do Guia. 🟢 superfície no dono (`guide/_guide.md`, kit). `TestEvidence/rounds/U-APP-TOUR/tour_guide.jpg`

## 10. R8b · U-CL-CARD-3-D2 · Lavagem e limpeza · ✓ construída
**Construído (3bc8340, 29 Dez; plano `TestEvidence/rounds/U-CL-CARD-3-D2/plan.md`, opção B):** `TsWash` no kit (nível 1, Editor 1.2.2 «Wash», início plano/fade/bands/wave/tiles) + `WashRule`; o cartão só passa família e quantidade; `Navigation`, `Visit`, `CardParts`, `Components.uss`, `SectionStyleRule`, `OpenSectionView` fora das baselines (blocos só de layout ficam como classes de domínio); `TsTimeline` Fit («today» inteiro em «Its life»); seguimentos da R8: cenas com `Guides.uss` apagado + campo `tokens:` órfão, teste à espera da secção Media, `media_preview` fora de `Ordered`, limiar de contagem, vista cheia em papel; «Media» que sumia da barra no Full escuro = o teardown deixava o `MediaService` com lista vazia → corrigido no serviço; `PathFor`: só rondas com ficheiro aberto escrevem na pasta seguida (97 prints repostos à mão antes); kit_lint `@import`. Papel transparente e cores das famílias → GLASS-SEEN e folha f25.
- Prova: `card_blocks.jpg`, `card_wash.jpg`, `card_wash_paper_1to1.jpg`, 4 looks.
- Seguimentos: `PoiCardLiveUpdate` scroll vermelho desde a B3a; baselines `kept` → R8c / U-THEME-RENAME.

## 11. U-CARD-TIDY · Restos mortos · 🔴 a seguir (S)
Dono Cartão (+ Média para a regra). Fonte: `../media/review_card_media.md` §2, §5; R3, R4.
1. 15 constantes de `CardStrings` sem uso (`VideoFullScreen`, `VideoChapters`, `Model3DHint`, `Model3DLoading`, `Panorama360*Hint/Loading`, `KindZoomImage`, `KindHotspotImage`, `KindBeforeAfter`, `KindGallery`, `KindVideo`, `KindModel3D`, `KindPanorama360`, `KindAudioGuide`; `Services/Runtime/Words/CardStrings.cs:208-215`) e as do Guia áudio (FamilyGuides, AudioSpeed, AudioQueued, AudioUnavailable): mexe no `CardStringsTests` (contagem 183 e lista Retired).
2. 23 palavras em `Card/Runtime/Words/Card.words.json` cujo dono é um bloco apagado (`bd:zoom_image`, `bd:video`…).
3. `CaptionsStartOptions/Labels` sem uso (`Blocks/Media/BuiltInBlocks.Media.cs:13-14`); a `PictureHelp` desse ficheiro (usada por Play e Visit) → `BuiltInBlocks.cs`.
4. Ajuda do herói 3D sem «draggable» (`Blocks/About/BuiltInBlocks.About.cs:126`; o herói 3D é o mosaico da Média, `HeaderBlockView.cs:316-326`).
5. `Card/Runtime/Rules/Show/RegionRectRule.cs` → `Media/Runtime/Rules` (só a Média e o Editor a usam: `MediaPointRows.cs`, `MediaRecordsMove.cs`, `RegionDrawer.cs`); `EquirectRule` do Cartão se ficar sem clientes.
6. painting.json: `open_viewer` (4) e `play_in_place` (1), lidos como «Opens the item»; EditorIndex 4.6 «Picture viewer · Video player» e 5.2 «Picture viewer/Picture tap/Pair tap/Video tap» descrevem o que saiu (a R6 já mudou parte: conferir).
7. Etiquetas da baseline do `owner_lint` (§1).

## 12. U-CARD-PAGES · Páginas novas no caminho · 🔴 depois da U-KIT-LAYERS-2 (M)
Hoje há 3 sítios para uma página sobre o cartão: a ranhura (galeria, `PoiCardSheetView.PageSlot`, `AppMediaHost.cs:380-383`; na parede numa doca dentro da ranhura, `:369-377`; fora do caminho, `:333`), a camada do cartão (vista cheia, `TsScrollPage.Over`, `TakeoverView.cs:53`, `PoiCardSheetView.cs:219`, com `PathPage` `poi:x/b:y`) e a camada de páginas da app (página do item, `MediaPageMount`, `AppMediaHost.cs:195-213,242-247`, `Cover`/`HideUnderPages`). Só as duas últimas entram no caminho.

### 12.1 Galeria e vista cheia na camada de páginas da app
Ambas passam a páginas novas do router, no caminho (breadcrumb): um só sítio para páginas, ‹ sempre igual; o cartão fica escondido mas ligado por baixo, como com o item.
- Prints: 🔴 por fazer, antes/depois nos 4 looks (galeria a partir do Best of e da barra; uma história em vista cheia; ‹ de volta). Referência de hoje: `../media/screens/md-01-gallery-s.jpg`, `../media/unity/md-01.jpg`.
- 🔵 30 Dez (ele): sim às duas. Vence MD-638/677 («vive dentro do cartão com ⌄, sem caminho») e MD-567 (sobrelinha sem caminho).
- 🟢 A vista cheia ganha título + caminho na cabeça (defeito da R6, `cartao-08.jpg`). 🔴 O que faz o ⌄ do cartão e «outro botão da barra fecha a galeria» (MD-677) quando a galeria é página da app: 🟢 ‹ volta ao cartão; o botão Media da barra abre a página da galeria.

### 12.2 Tocar no herói abre a página do item
A imagem ou o modelo do herói abre a página do item da Média desse registo (a imagem do herói conta no conjunto, MD-363); hoje não faz nada.
- Prints: `screens/dc-01-half-card.jpg`, `dc-02-full-card-top.jpg` (o herói); 🔴 print do item aberto a partir do herói.
- 🔵 30 Dez (ele): sim.

### 12.3 Cartão na parede
O `CardOnWallView` (`OnWall/World/CardOnWallView.cs:39,116`) reaproveita o `OpenMedia` e a vista cheia da folha do ecrã; a galeria aberta a partir dele vai para a ranhura da folha escondida. 🔴 Falta um teste («Explore all» e um mosaico a partir do cartão na parede); 🟢 entra aqui (antes era S na próxima ronda do Cartão).

## 13. U-CARD-AR-3D · «See it here in 3D» pela página 3D · 🔴 (M)
O bloco `place_in_ar` (`Blocks/Ar/PlaceInArBlockView.cs`, `ArPlacement/ArPlacementService.cs`, `PlacedModelChipView.cs`) tem ficheiro de modelo, escala, afastamento e chip próprios: uma 2.ª via de 3D. A Média já faz isto pela página do item 3D com «On the wall» (`_media.md` §4, U-MD-3D-WORLD; o `ArPlacementService` já é cliente fino de `group.Lay`, guarda `ArPlacementLines`).
- Faz: «See it here in 3D» abre a página do item 3D já na parede (a mesma ação do «On the wall»); o modelo do `place_in_ar` passa a registo (`MediaRecordsMove`); `PlaceInArBlockView` + `ArPlacementService` + `PlacedModelChipView` ficam cliente fino ou saem; dados `Apps/LivingRoom/Data/places/lamp.json:5207`, `painting.json:3381`. Dono: Média (página 3D); o cartão só tem o botão.
- Prints: `../media/screens/md-27-item-wall-3d.jpg`.
- 🟢 Pergunta 3, 2.ª parte (tomada): abrir a página 3D da Média, sem caminho próprio. Adiada pela R2.
- 🔴 Flake `PoiCardPlaceInArSceneTests.TheLamp_ARealTap` (U-HEALTH).

## 14. R8c · U-CL-CARD-3-D3 · Moldura e texto sobre imagem no kit · 🔴 (M)
`PoiCard.uss` e `Media.uss` fora da baseline com opções novas do kit: aro e elevação da moldura do bloco, texto sobre imagem, capitular, sombra da secção. `CardMenuOverlay.cs` (§8). Elementos do cartão (`.ts-el*`/`.ts-composed*`, 78 seletores) → kit como peças (U-KIT-SKELETONS, `rounds/U-KIT-LAYERS-2.md` C1). Prova: antes/depois, 4 looks.
- 🔴 Pé «Learn more» e «Suggest a correction» por conferir (DC-14; a R8 fechou sem os ver). 🟢 conferir aqui. `TestEvidence/review_29dez/img/cartao-01.jpg`

## 15. Bloco História como dc-14 · 🔴 sem id (S)
O bloco História é a pré-visualização da história: imagem, sobretítulo, título, 3 linhas, «Watch», «Tell it on the wall», «Read the story ›»; «STORIES HERE» em lista. «Watch», «Tell it on the wall» e «Stories here» não existem no Unity.
- Prints: `screens/dc-14-stories-block.jpg` (ver aqui: a imagem na coluna, os dois botões tonais, «Read the story ›», «STORIES HERE» em lista). `TestEvidence/review_29dez/img/cartao-07.jpg`
- 🟢 Uma ronda S antes da R9/R10. «Tell it on the wall» → contentor (cenas pousadas, MD-173/238; por construir lá).
- 🔴 «Watch» abre o quê: o vídeo da Média (registo) ou a visita do Guia? 🟢 vídeo = registo da Média; visita = Guia.

## 16. R9 · U-DC29 parte 1 · Herói até à faixa · 🔴 (M)
Em repouso a imagem do herói continua por trás do painel do Guia até ao topo da faixa de azulejos e esvai-se no papel; palavras e painel no sítio (cabeça ~387 pt). Um só dono `HeroRule`; passos em `_6.15_Foundation_Review/plans/U-DC/U-DC29_go.md` parte 1.
- Herói hoje: `HeaderBlockView`, `HeroWordsOnPicture`, `HeroRule`; formas `image_parallax`, `video_loop`, `model_turntable`, `split_then_now` ficam (é a cara do lugar, DC-01/325; modelo e clip usam o palco e o leitor da Média); Editor 3.3.6 «Header», 4.3; dados `card.blocks[header]`.
- Prints: `screens/dc-03-guide-panel-rest.jpg` (ver aqui: onde a imagem acaba; o título na fila de cima é mais antigo que a DC-312 e não se constrói, DC-330), `dc-01-half-card.jpg`, `dc-02-full-card-top.jpg`; prova lado a lado, 4 looks + tablet/deitado.
- 🔵 DC-324/325, DC-329, DC-330.

## 17. R10 · U-DC29 parte 2 · «See it as» · 🔴 (M)
A fila «See it as» logo a seguir ao herói filtra os blocos do cartão pelos interesses da parede. `LensBarView` sobre `TsChipRow`/`TsChip`, interesses = termos `interest` da parede, lidos por `ShownRule.FitsLens`; Editor 4.7; dados `card.json › lens {on, story, min}`; settings `guide.interests` (o «What you like» do Guia, DC-343). Passos `U-DC29_go.md` parte 2.
- Prints: 🔴 não há maqueta decidida.
- 🔵 DC-04, DC-331. 🔴 DC-332 (casa dos interesses = termos `interest`, provisória do Arquiteto 14 Dez) e a maqueta, antes da ronda.

### Notas

# Apêndice A · Referência
## A1. R1: do bloco para o registo
| Do bloco | Para o registo |
|---|---|
| `gallery.pictures[].caption/credit` | `caption`/`credit` do registo do ficheiro (só se vazio) |
| `zoom_image.caption` | `caption` |
| `hotspot_image.spots[] {x, y, title, text, opens_block}` | `regions[]` (`MediaPoint`: `at` [x, y], `name`, `text`, `opens` = `poi:<lugar>/b:<bloco>`) |
| `video.chapters[] {t, label}` · `captions` · `poster` · `title` | `chapters[] {at, name}` · `transcript` (+ `transcript_by_language`) · `preview.image` · `name` |
| `model_3d.title` · `fallback` | `name` · `preview.image` |
| `panorama_360.title` · `fallback` | `name` · `preview.image` |
| a ordem do cartão | `places/<id>.json › media.items` (todos os ficheiros do conjunto implícito) |
Testes: EditMode do movimento por tipo; `MediaRecordDataTests`, `PlaceMediaSetDataTests`, `CardConfigRoundTripTests`.

## A2. Código apagado, por ronda
- **R2:** GalleryBlockView (formas do autor carousel · grid · filmstrip · stack, caixa de luz), ZoomImageBlockView, HotspotImageBlockView, HotspotPinRule, VideoBlockView (inline · chapters), BeforeAfterBlockView, ModelTurntableBlockView, PanoramaBlockView, `PreviewBlockView`, definições em `BuiltInBlocks.Media.cs` (menos a `gallery` sintetizada: «best_of», «strip», «wow»), partes de `Media.uss`; testes só dessas vistas (`CardVideoGalleryTests`, `PoiCardVideoSceneTests`, `PoiCardModel3DSceneTests`, `PoiCardPanoramaSceneTests`, `PanoramaBlockViewTests`, `ModelTurntableGalleryTests`, os casos Media de `CardGalleryTests`, `PoiCardNavSceneTests.Hotspot`, a parte de zoom de `PoiCardTapZoomTests`). `RetiredMediaBlocks.cs` só guarda os nomes (saltar ao ler; `MediaRecordsMove`). `ZoomPanRule` já era da Média (MD-530).
- **R3:** AudioGuideBlockView, BuiltInBlocks.Guides.cs, a junção Guides → Media em `NavBarRule.DefaultJoins`, CardAudioCoordinator, o ramo de áudio do `CardMiniFace`; CardAudioGalleryTests e PoiCardAudioSceneTests passaram ao Mini da Média.
- **R4:** `PictureViewer`, `ZoomPanSurface`, `VideoPanel`, o leitor no sítio do `VideoElement`, `CardPath.ViewerKind/ViewerAddress`, `OpenTakeover`.
- **R6:** `PageView`/`TsScroll`/`SwipeGrab` próprios do `TakeoverView`; `Mark.Picture` do `CardShowMark` (o zoom de pormenor + glide do `ZoomPanRule`).
- **R7:** os 7 elementos de navegação, as 3 bases, BuiltInNavElements e as regras que só os serviam (§8).
- **R8:** `CardTokens.uss` (+ o campo serializado do `PoiCardHost` e a linha de `LivingRoomBlocksTests`).
- Verificado a 30 Dez (`review_card_media.md` §1-§2): `grep` vazio para `OpenTakeover` e o tipo «viewer»; nenhuma vista cheia própria no cartão.

## A3. U-CL-CARD-3: o que ficou e o que se deitou fora
| Fatia (commit) | Fica | Deita-se fora |
|---|---|---|
| A (a3d10cd) | tudo: `TsRingMark`, `TsReadingLight`, `TsListRow.Value`, casa no tema dos tamanhos, demos, linhas 1.2.3/1.2.4; folha `kit_gaps.jpg` | — |
| B1 (691603b) | tudo (About, Meta, Community) | — |
| B2 (e89fc20) | Stories, Play; `AudioScrubber` apagado | o `AudioGuide` em `TsTransport` + `TsListRow` (saiu na R3) |
| B3a (47e6e13) | tudo (Ar, PracticalInfo, WallLocator, NavContents, `TsAxis`) | — |
| B3b1 (57de659) | TodayMap; o que entrou no kit (`TsProgress` tempo, teclas do `TsTransport`, `TsStatusDot` point) | Video/VideoPanel, ZoomImage, AudioGuide nas peças do kit |
| B3b2 (ba522e1) | `CardImage` em `TsMediaFrame` Plain (herói, histórias, Related, perguntas com imagem); `SpotlightCropRule` no kit; Related em `TsPictureLink`; mosaico do Best of em `TsMediaGrid` Fill | as 4 formas da galeria, a lupa do Hotspot. `TsMediaFrame.Crop` fica no kit pela demo e pela lupa futura do ponto na página do item (MD-484) |
| E1 (aece241) | `TsPageLink`, adaptadores dos elementos, toques em `TsTap.Hook` | o leitor do `VideoElement` no sítio |
| E2a (d80ed6e) | tudo | — |
| E2b, C, D | E2b (R5); C → C′ (R7); D → D′ (R8) | em C: elementos sem decisão, chips do Takeover (foram para a R6); em D: px de takeover, vídeo, zoom, pontos, antes/depois (apagados, não tokenizados) e «pinos do Hotspot → `TsPointLayer`» |

## A4. Correções à auditoria de 28 Dez (`arquivo/merge_audit.md`)
- A pré-visualização já existia com forma decidida (Best of / faixa / uau, `MediaPreviewView`, `MediaHighlightsRule.Blocks`; U-MD12, U-MD4b): a vista nova `MediaPreviewBlockView` proposta não se criou.
- Os dados não foram para um script novo: o movimento do Editor `MediaRecordsMove.cs` (MD-303/580) já tinha corrido para o Guia áudio, o antes/depois (`m_lamp_2.then_now`) e o rumo do 360 (`m_lamp_4.entry_view`); nada de `tools/card_media_migrate.py`.
- Faltavam a lista `media.items` e o botão Média em `NavBarRule.Entries`.
- `opens_block` já tinha destino: `MediaPoint.opens` é um caminho ShowTarget (MD-351/403).
- `TsMediaFrame.Crop`: só o Hotspot o usava (e uma demo); o On tap usa `OnTapPictureRule.Crop`.
- `CardOnWallView.cs:64`: o laço de `sortingOrder` já não existe; a ordem de desenho é só do `WorldStackRule`.
- Perguntas já decididas então: antes/depois no cartão (Q1) = a lista dele de 28 Dez; «Listen» do dc-01 (Q2) = DC-02/15/16; zoom do Guia (Q3) = DC-245 + `_media.md` §10.2; Q4 sem apagar o Next Up às cegas (DC-06).

# Apêndice B · Histórico
- **Estado por bloco (28 Dez):** 22 blocos; dívidas de então: herói até à faixa ✗ (R9), «See it as» ✗ (R10), blocos de média duplicados (R1→R2), Guia áudio duplicado (R3), visualizador próprio das imagens (R4), vista cheia com `PageView` + `TsScroll` + arrasto próprios (R6), 7 elementos de navegação «kept for a later rebuild» (R7), `CardMiniFace` com ramo de áudio (R3), cartão na parede a abrir o visualizador por `OpenTakeover` (R6), zoom de pormenor do Guia dentro do cartão (`CardShowMark`, R6), `CardTokens.uss` com 91 nomes (R8). Todos fechados nas R1-R8.
- **Plano de 28 Dez, R2 passo 2:** `DefaultJoins` sem Guides; Ar → a casa da pergunta 3 (Visit).
- **R8, prints vistos (29 Dez):** (a) a pílula não batia com dc-15 (disco teal, lavagem sem envolver a palavra) → corrigido no kit; (b) com papel e barra no vidro único (0,7) lia-se o texto através → vidro Sheet para o papel; kit_lint §7 passou a nomear dois níveis de vidro (único para o que flutua, Sheet para o papel).
- **Acrescento da R3 à R8 (29 Dez):** cartão quase vazio (lamp_economic: só cabeça + Média · 1): o painel Ask Azu tapava o herói, «Feira da Ladra» fantasma e cortado, abridor «About» vazio → corrigido na R8 (S7).
- **Pergunta da R7 (29 Dez):** escolhida «raised» vs a «pill» do Unity (cápsula escura cortada) vs dc-15 (pílula clara) → 🟢 seguir o dc-15, feito na R8 (S6). Print `scratchpad/barra_escolhida.jpg`; raw em `TestEvidence/rounds/U-CL-CARD-3-C/raw/after_2_about_*`, `pill_2_about_*`.
- **R8b, causas certas dos vermelhos:** `LivingRoomSceneWiring` (a cena apontava para uma folha apagada em 4b2ebe6), `PoiCardSectionsSceneTests` (esperava a secção Media), `LivingRoomBlocks`/`FamilyIconAndWords` (tipo da app fora do registo), `ThemePipelineTests` vista cheia (papel desde e58f5b3; o teste estava velho). Diagnosticados também ThemeParity, GlassRoleGuard, OneGlassCensus.
- **Revisão de 29 Dez «tomadas pela rec.» (`_media.md` §25 antigo):** o cartão já não tem blocos de média do autor; «Show on the wall» e «See it here in 3D» passam para Visit (R2); imagem de história sem registo não abre nada (R4). `TestEvidence/review_29dez/img/media-02.jpg`, `media-07.jpg`
- **30 Dez, perguntas da revisão Cartão ↔ Média:** (a) página cheia = página nova no caminho → 🔵 sim (§12.1); (b) toque no herói → 🔵 sim (§12.2); (c) o bloco Animate fica como página da Média → já é a MD-68/358 (`_media.md` §9.1).

# Em falta ou contraditório (30 Dez, reorganização)
1. **U-CARD-PAGES sem maqueta:** página nova pede print decidido por ecrã (`__AI_worker.md` §1); falta o antes/depois da galeria e da vista cheia no caminho, e o que fazem o ⌄ do cartão e o «outro botão fecha a galeria» (MD-677) depois.
2. **R8, vidro Sheet opaco:** a pergunta dele ficou sem resposta escrita; dou-a por coberta pela U-KIT-GLASS-SEEN e pelo 🔵 30 Dez «c» (+0,25 em barras e painéis sobre conteúdo): confirmar.
3. **Cor da família About** (teal do tema vs castanho do dc-15): aberta desde a R8.
4. **«Watch» do bloco História:** sem decisão; o bloco dc-14 não tem ronda nem id.
5. **Baseline do `owner_lint`:** as etiquetas por renomear (§1) referem ficheiros já apagados; conferir o que resta no `tools/owner_lint.baseline`.
6. Sem dono de ronda: `BlockMediaRule` (Parede) ainda lê `zoom_image`; barra que acende a secção errada com a História à vista (por confirmar); título lido através do painel do Guia.
7. «Media» que sumia da barra no Full escuro: causa corrigida na R8b no `MediaService`, sem print que o prove.
8. Pergunta 5 (secções da barra, Nav bar §1): a MD-228 e o print discordam; aberta.
9. Estes factos vivem agora só aqui (antes também no `_media.md`): 28 Dez (só pré-visualizações), 30 Dez (U-CARD-PAGES, toque no herói), U-CARD-AR-3D, U-CARD-TIDY; o `_media.md` §12 aponta para cá. O Best of vive só no `_media.md` §10.6.
