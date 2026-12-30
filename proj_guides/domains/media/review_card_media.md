# Revisão Cartão ↔ Média (30 Dez, só leitura)

Pergunta: o cartão cumpre a decisão de 28 Dez (só blocos de pré-visualização da Média; tocar abre a página da Média; as vistas antigas do cartão apagadas)? Lido: `__AI_worker.md`, `_media.md` §1/§25/28 Dez, `detail-card/_detail-card.md` (R1-R8), BOARD, e o código em `Framework/Card/Runtime`, `Framework/Media/Runtime`, `AppShell/Runtime/AppMediaHost.cs`. Sem Unity, sem prints.

**Resposta curta:** sim, no essencial. Todas as entradas de média do cartão abrem a Média pelo `MediaService` e pelo caminho do router. Já não há nenhuma vista cheia própria: nem imagem em ecrã inteiro, nem controlos de vídeo, nem lupa, nem galeria. Sobram restos mortos (palavras, ajuda, uma regra no domínio errado), uma 2.ª via de 3D (`place_in_ar`) e um buraco na prova demo = app.

## 1. Onde o cartão mostra média e o que acontece ao tocar
| Entrada | Código | Abre | Volta |
|---|---|---|---|
| Best of / faixa / uau: um mosaico | `Card/Runtime/Blocks/Media/MediaPreviewView.cs:193` → `BlockBindContext.OpenMedia` → `PoiCardHost.cs:320-321,458-459` → `MediaService.Open(set, record, MediaOrigin(CardShowTargets.Here, tile, CardBlock))` | a página do item (`MediaPageMount`, `AppMediaHost.cs:195-213`, na camada de páginas da app, com morada `View.Open(..., line.Address, ..., _under)`) | ‹ pelo `PathPage` → o cartão no mesmo sítio e no mesmo scroll (`MediaEntriesSceneTests:102,119`) ✓ |
| O resto do bloco e «Explore all» | `MediaPreviewView.cs:129,138-145` (`OpenMedia("")`, tipo SeeAll) | a galeria na ranhura do cartão (`AppMediaHost.cs:366-383` `sheet.PageSlot.Add`) | ⌄ do cartão (`MediaEntriesSceneTests:173,196,220`) ✓ |
| O botão Média da barra | `PoiCardHost.cs:461-469` (`CardBar`) | a mesma galeria | outro botão fecha (`:141`) ✓ |
| Imagem, par ou carrossel de uma história | `Elements/ItemTap.cs:12-25`; `PictureElement.cs:44`, `PicturePairElement.cs:60`, `CarouselElement.cs:50` | a página do item do registo do ficheiro; sem registo não abre nada; só na página da história (`Surface == Page`) | ‹ → a página da história no mesmo scroll ✓ |
| Vídeo de uma história | `Elements/VideoElement.cs:73,94-111`: mosaico da Média em ciclo mudo, que abre o item | a página do item | `PoiCardPageChromeSceneTests:312` ✓ |
| O Guia: um `d:` ou um registo | `Show/CardShowTargets.cs:204,237` | a página do item com a moldura | ✓ |
| Os botões de média do On tap | `Sheet/CardActions.cs:65-72` | a galeria ou o item | o botão Media do On tap ainda falta: já está no BOARD (U-ONTAP-MEDIA) |

Não há nenhum caminho próprio para a média. O `OpenTakeover` e o tipo «viewer» do `CardPath` já não existem (`grep` vazio).

## 2. Uma 2.ª versão de alguma vista?
- **Não há** visualizador de imagem, zoom ou pan, controlos de vídeo, lupa ou pontos, nem galeria própria no cartão. `ZoomPanSurface`, `VideoPanel`, `PictureViewer`, `HotspotPinRule` e as 8 vistas de bloco foram apagados. `CardShowMark.cs` só desenha cantos ou anel, sem zoom. `RetiredMediaBlocks.cs` só guarda nomes, para saltar ao ler e para o `MediaRecordsMove`.
- **2.ª via de 3D (defeito, já conhecido):** o bloco `place_in_ar` (`Blocks/Ar/PlaceInArBlockView.cs`, `ArPlacement/ArPlacementService.cs`, `PlacedModelChipView.cs`) tem o seu próprio ficheiro de modelo, a sua escala, o seu afastamento e o seu chip. A Média já faz isto pela página do item 3D, com «On the wall». A pergunta 3 do cartão foi decidida: abrir a página 3D da Média. A R2 adiou-a. Dados: `Apps/LivingRoom/Data/places/lamp.json:5207`, `painting.json:3381`.
- **Restos mortos das vistas apagadas:**
  - 15 constantes de `CardStrings` sem uso: `VideoFullScreen`, `VideoChapters`, `Model3DHint`, `Model3DLoading`, `Panorama360*Hint/Loading`, `KindZoomImage`, `KindHotspotImage`, `KindBeforeAfter`, `KindGallery`, `KindVideo`, `KindModel3D`, `KindPanorama360`, `KindAudioGuide`. Ficam em `Services/Runtime/Words/CardStrings.cs:208-215`.
  - 23 palavras em `Card/Runtime/Words/Card.words.json` cujo dono é um bloco apagado (`bd:zoom_image`, `bd:video`…).
  - `CaptionsStartOptions/Labels` sem uso (`Blocks/Media/BuiltInBlocks.Media.cs:13-14`). A `PictureHelp` desse mesmo ficheiro é usada pelos blocos Play e Visit: muda-se para `BuiltInBlocks.cs`.
- **Ajuda que já não é verdade:** `Blocks/About/BuiltInBlocks.About.cs:126` diz «Model auto-spinning and **draggable**». A R2 decidiu que o herói 3D é o mosaico da Média, sem rodar com o dedo (`HeaderBlockView.cs:316-326`).
- **Regra no domínio errado:** `Card/Runtime/Rules/Show/RegionRectRule.cs` (o retângulo de um pormenor da imagem) só é usada pela Média e pelo Editor (`Media/Editor/MediaPointRows.cs`, `MediaRecordsMove.cs`, `PoiEditor/Editor/Places/RegionDrawer.cs`). O dono certo é a Média.
- **A confirmar:** o bloco `animate` (`Blocks/Animate/*`) é um esboço vazio (`ShowsFor` dá sempre falso). Quando vier o kit de animações, a lista tem de ser a pré-visualização ou a página Animate da Média, e não uma lista do cartão.
- **A confirmar:** tocar no herói (imagem ou modelo) não abre nada. A imagem do herói conta no conjunto de média do lugar (MD-363), mas ninguém decidiu o que o toque faz.

## 3. A vista cheia (Takeover) e a ranhura do cartão
- A **galeria** abre na ranhura do próprio cartão (`PoiCardSheetView.PageSlot`, `AppMediaHost.cs:380-383`; na parede, numa doca dentro da ranhura, `:369-377`). Como decidido (MD-638/677), não fica no caminho (`AppMediaHost.cs:333`).
- A **página do item** abre na camada de páginas da app, como página nova do router: o cartão fica escondido mas ligado (`Cover`, `AppMediaHost.cs:242-247`; `HideUnderPages`) e o ‹ devolve-o. Também é como está decidido (`_detail-card.md` §2.1 Navegação).
- A **vista cheia de um bloco** é `TsScrollPage.Over` sobre a camada do cartão (`TakeoverView.cs:53`, `PoiCardSheetView.cs:219`), com o seu próprio `PathPage` (`poi:x/b:y`). Não é a `PageSlot`. Uma imagem tocada dentro dela abre o item na camada de páginas, e o ‹ volta à vista cheia no mesmo scroll ✓.
- **Ponto para o developer** (a pergunta dele sobre «página cheia»): hoje há 3 sítios para uma página sobre o cartão: a ranhura (galeria), a camada do cartão (vista cheia) e a camada da app (item). Só as duas últimas entram no caminho (breadcrumb). Se ele quiser «abrir uma página nova» de verdade, a vista cheia e a galeria passam para a camada de páginas da app, no caminho. Isto é uma decisão dele, com prints antes e depois, e não um defeito.
- Por provar: o cartão na parede (`OnWall/World/CardOnWallView.cs:39,116`) reaproveita o `OpenMedia` e a vista cheia da folha do ecrã. A galeria aberta a partir do cartão na parede vai para a ranhura da folha escondida. Falta um teste.

## 4. Demo vs app
- Na demo do cartão (`Card/Dev/CardGalleryHarness.cs:136-142`) passa-se pela mesma `BlockStackBuilder.AddMedia` → `MediaPreviewView`, sem argumentos de aspeto ✓. O `OpenMedia` da demo só regista o toque e não abre a página.
- A demo da tab App (`Services/Dev/ComponentGallery/ComponentGalleryPages.cs:669-690`) **monta à mão** o Best of: `TsMediaTile` crus, chip «Video» escrito, e `t.style.height = StyleKeyword.Null` (um estilo na página de demo). O cartão usa `MediaTileView` + `MediaPreviewView`, com sobrelinha, frase e «Explore all». Ou seja, a demo não é o que a app mostra.
- `DemoEqualsAppSceneTests.cs:38` não tem a parte Best of/mosaico: não há prova demo = app para ela.
- No cliente: `MediaPreviewView.cs:75,85,93` escolhe `Mosaic.Height`, e `:109-110,151-153` escolhe `Shape`/`Corner`/`Chip.Icon`. A altura foi decidida na R2 (opção do kit) ✓; o resto entra na auditoria sem argumentos. `VideoElement.cs:101-103` usa `Flush = true` + `style.position = Absolute` na página.

## 5. Rondas
| Ronda | Tam. | Dono | Faz |
|---|---|---|---|
| **U-CARD-TIDY** (já no BOARD, alargar) | S | Cartão (+ Média para a regra) | as 15 constantes e as 23 palavras mortas saem; `CaptionsStartOptions/Labels` saem e a `PictureHelp` vai para `BuiltInBlocks.cs`; a ajuda do herói 3D sem «draggable»; `RegionRectRule` → `Media/Runtime/Rules`; o que já lá estava (`open_viewer`/`play_in_place` em painting.json, EditorIndex 4.6/5.2) |
| **U-CARD-AR-3D** | M | Média (página 3D, «On the wall»); o cartão só tem o botão | «See it here in 3D» passa a abrir a página do item 3D já na parede (pergunta 3); o modelo do `place_in_ar` passa a registo (`MediaRecordsMove`); `PlaceInArBlockView` + `ArPlacementService` + `PlacedModelChipView` passam a cliente fino ou saem; dados de lamp e painting |
| **U-KIT-LAYERS-2** (já na fila, acrescentar) | — | kit / tab App | a demo do Best of passa a ser a mesma fábrica do cartão (ou o Best of entra no kit como peça); parte `media_preview` no `DemoEqualsAppSceneTests`; sai o `style.height` da demo; `Shape`/`Corner`/`Flush` do cliente revistos |
| teste do cartão na parede → Média | S (na próxima ronda do Cartão) | Cartão | «Explore all» e um mosaico a partir do `CardOnWallView`: para onde vai a galeria |
| Perguntas ao developer | — | Arquiteto | (a) página cheia = página nova no caminho, para a galeria e para a vista cheia? (b) o toque no herói abre o item? (c) o bloco Animate fica como página da Média |
