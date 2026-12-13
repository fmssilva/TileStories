# Média de um lugar (MD) · estudo, Fase A (v1)
Pesquisa + inventário + grafo + proposta. Base: `design_review/decisions/detail-card.md` DC-24..35, DC-63; `time.md`; `styles.md` ST-84..89; `app-tab.md` AT-25/43; `ontap.md` OT-15/64; `navbar.md` NB-06. Fase B = maquetas (§6).

## 0. Palavras dele (09 dez) que regem tudo
- Visualizadores Premium/Playful com o design normal da app; **nunca fundo preto**: vidro transparente, mais que o normal; «nunca se esquecer que está a visitar uma parede e não um site».
- Melhores funções por tipo; filtros + **Timeline** (fotos, vídeos, 3D por tempo) a partir do domínio Tempo.
- 3D ↔ divisões com 360 (à Matterport/Zillow); «ver no mapa na parede» = 3D da zona (OSM), não só o edifício.
- Grafo de fluxos, funções e interfaces completo.

## 1. Inventário (o que já existe)
| Tipo | Lab (`_4.2_TileStories_Lab/lab_src/src/`) | Unity (`TileStories/Assets/Framework/`) |
|---|---|---|
| Registos | `core/media.js` (D.media: kind, file, caption, credit, evidence, AI record, depicts) · `media/library.js` (5.1, «How we know») | `Services` MediaRecord · `Services/Editor/Media/CardMediaLibraryGenerator.cs` |
| Fotos | `media/gallery.js` (faixa, Peek/One/Grid…, visualizador `viewerScreen`) · `card/blocks.js` | `Card/Runtime/Blocks/Media/GalleryBlockView.cs`, `ZoomImageBlockView.cs`, `HotspotImageBlockView.cs` · `Card/Runtime/Elements/PictureViewer.cs`, `MediaFrame.cs`, `PictureElement.cs`, `PictureLuminance.cs` |
| Vídeo | bloco Video (`card/blocks.js`), página da história | `Blocks/Media/VideoBlockView.cs`, `VideoPanel.cs` · `Card/Runtime/Video/` (CardVideoService, UnityVideoOutput, `Screen/CardVideoPlayer.cs`) · `Elements/VideoElement.cs` |
| Áudio + capítulos | bloco Audio Guide, capítulos em List rows (`card/blocks.js` ~l.254) · Mini (`card/mini-player.js`, MediaPopOut) | `Blocks/Guides/AudioGuideBlockView.cs`, `AudioScrubber.cs` · `Card/Runtime/Audio/` (CardAudioService, `Screen/CardAudioPlayer.cs`, `CardAudioCoordinator.cs`, `CardMiniFace.cs`) |
| Antes/depois | `media/compare.js` (2 fotos ou azulejos da parede; Then & now na parede) | `Blocks/Media/BeforeAfterBlockView.cs` · `Elements/PicturePairElement.cs` |
| 3D | `media/model.js` (inline, ecrã inteiro **sempre escuro**, de pé na parede, rise) · `media/stage.js` (three.js único) | `Blocks/Media/ModelTurntableBlockView.cs` · `Card/Runtime/Preview/` (CardPreviewStage, RenderTexture) · `Card/Runtime/ArPlacement/ArPlacementService.cs` |
| 360 | `media/panorama.js` (esfera, arrastar, ecrã inteiro **sempre escuro**) | `Blocks/Media/PanoramaBlockView.cs` · `Preview/DeviceAttitude.cs` (giroscópio já existe) |
| Fundo do visualizador | `media/media.css` l.4-5: «always dark», `--ts-video-letterbox` | `Blocks/Media/Media.uss` (card-gallery__full*) |
| Tempo | `world/time-plan.js` (eixos, paragens, `parseDate`), `time-control.js` (o relógio único da parede), `time-card.js` (chip «In 1758 ×»), `time-wall.js` (When das peças, Depicts do registo), `time-play-plan.js` `galleryByDate/galleryYears`, `time-journey.js` (o modelo do Paço em 3 vidas), `time-loupe.js` | `WallTime/Runtime/` (TimeState, TimeControlRule, `Rules/Depicts/DepictsRule.cs`, `Rules/Gallery/GalleryOrderRule.cs`, `Rules/When/TimeTagRule.cs`, Loupe, WhatChanged) · `Card/Runtime/Time/Screen/CardTimeChip.cs` |
| Timeline (cartão) | bloco `timeline` (Stories; Rail/Cards/Vertical, `card/blocks.js` l.315-328) · 5.2 Carousel › Order «By date» + faixa de anos | GalleryOrderRule.Years (a faixa de anos) |
| Mapa / zona | `world/geo-plan.js` (georreferência), `geo-osm-lab.js` (OSM), `geo-heights-lab.js`, `geo-rise.js` (cidade 3D a subir dos azulejos, imagem pré-feita), `geo-oldmap.js` (planta de 1650 por cima), `geo-way.js` («You are here»), `map-layers.js`, `city-screen.js` (Today's city) | `Geo/Runtime/` (WallGeoreference, GeoSiteHost) · `Find/Runtime/Rules/MinimapLayout.cs` |
| Entradas | Sub-row 1.2.4 (só para baixo), On tap Média (OT-15) | `Services/Runtime/Ui/Components/Nav/` (SubRowView, NavBar*) |
- **Nada encontrado** (pesquisas `floor ?plan|dollhouse|room.*360|matterport`, `timeline` em media/): divisões ligadas a 360, Timeline de média, mapa com média, vidro de Média.
- **Duplicações a fundir:** (a) dois leitores de áudio (Audio Guide + Mini) e dois «tocar vídeo» → um visualizador (DC-28, mantém-se); (b) **três «linhas do tempo»**: bloco Timeline (Stories), Carousel › By date (faixa de anos), a nova Timeline da Média → um só elemento **Timeline** da tab App, com fontes diferentes (eventos escritos | registos de média por Depicts); (c) regra «sempre escuro» em `media.css` + `Media.uss` → sai (MD-03).
- Nota: `design_review/tokl_map.md` (indicado no brief) é o mapa de tokens TOK-L, não o mapa da zona; o mapa vive em `world/geo-*.js` + `city-screen.js`.

## 2. Pesquisa (as melhores ideias, por tipo)
[V] = confirmado nesta ronda por pesquisa; [U] = conhecimento, link de produto não aberto.
- **Fotos**
  - Apple Fotos: níveis Anos → Meses → Dias com scrubber; filtros por tipo por cima da grelha [U] https://support.apple.com/guide/iphone/welcome/ios
  - Google Arts & Culture: «Explore by time» e por cor sobre a mesma coleção; zoom gigapixel com histórias [V] https://apps.apple.com/app/id1050970557 · [U] https://artsandculture.google.com/
  - Historypin: foto antiga pousada sobre a câmara com fade para comparar (apps fechadas em 2015; só web + Street View) [V] https://en.wikipedia.org/wiki/Historypin
- **Vídeo**
  - YouTube capítulos: barra partida em segmentos, título do capítulo ao arrastar, gráfico «mais revisto» [V] https://support.google.com/youtube/answer/12825599 · https://support.google.com/youtube/answer/9884579
  - Legendas ligadas por omissão + PiP (o vídeo continua sobre a câmara) [U] https://developer.apple.com/design/human-interface-guidelines/playing-video
- **Áudio com capítulos**
  - Apple Podcasts: transcrição sincronizada, palavra acesa, tocar numa linha salta; capítulos = cabeçalhos da transcrição [V] https://support.apple.com/en-ca/127831
  - Capítulos tocáveis em lista [V] https://podcasters.apple.com/support/5545-enhance-episodes-with-chapters-links-more
  - Mini-player persistente (Spotify, Podcasts) + guias de museu por paragens (Smartify, Bloomberg Connects) [U] https://www.smartify.org/ · https://bloombergconnects.org/
- **Antes/depois**
  - JuxtaposeJS: divisor arrastável com etiquetas e créditos [V] https://juxtapose.knightlab.com/
  - Fade por opacidade (melhor sobre a câmara: a parede real é o «depois») + refotografia (Historypin Lens) [V] https://en.wikipedia.org/wiki/Historypin
  - Street View «máquina do tempo»: o mesmo sítio em datas, slider com só as datas que existem [V] https://support.google.com/earth/answer/148094
- **3D**
  - Smithsonian Voyager: anotações (pontos) + artigos + tours (animações de câmara) ligados entre si [V] https://3d.si.edu/how-use-3d-viewer
  - Sketchfab: cada anotação guarda a câmara; tocar voa; tour passo a passo; a UI não passa para o AR → desenhar a nossa [V] https://sketchfab.com/blogs/community/want-your-models-to-tell-a-story-meet-our-new-annotations-feature
  - Matterport: Dollhouse (corte 3D com seletor de piso, nomes das divisões), Floor plan, Mattertags (média no modelo), Highlight reel (auto-tour) [V] https://matterport.com/blog/dollhouse-view-just-got-upgrade
- **Divisões ↔ 360**
  - Zillow 3D Home: planta clicável, cada foto/360 no sítio onde foi tirada, fotos agrupadas por divisão [V] https://www.zillow.com/3d-home/floor-plans/ · https://www.zillow.com/tech/zillow-showcase-is-transforming-home-shopping/
  - Photo Sphere Viewer: giroscópio, marcadores, mapa com a posição e o cone de vista, tour virtual entre panoramas, planeta pequeno à entrada [V] https://photo-sphere-viewer.js.org/api/index.html · https://www.npmjs.com/package/@photo-sphere-viewer/virtual-tour-plugin
  - Matterport walk-through: discos no chão, voo + fade entre nós, dollhouse → mergulho no nó tocado [U] https://support.matterport.com
- **Mapa / zona**
  - Google Earth histórico: slider com marcas só nas datas com dados [V] https://developers.google.com/maps/documentation/earth/historical-imagery
  - OSM Buildings / F4 Map: prédios OSM extrudidos, dia/noite [U] https://osmbuildings.org · https://demo.f4map.com
  - Planta antiga por cima com opacidade (Allmaps, David Rumsey) [U] https://allmaps.org
- **Filtros (padrão comum):** tipo · época (bandas ou slider de 2 pegas) · tema/pessoa, em chips por cima da grelha.

## 3. Grafo de fluxos
```mermaid
flowchart LR
  subgraph Entradas
    NB[Barra do cartão · Média] --> SR[Sub-row ↑ tipos]
    BL[Bloco no cartão]
    OT[On tap · Média]
    GU[Guia: paragem do tour / «mostra-me»]
    TC[Relógio da parede · Through time]
    WR[Região da parede tocada]
    MP[Pino no mapa]
    P3[Ponto no 3D]
  end
  subgraph Vistas
    MO[Mosaico + filtros]
    TL[Timeline]
    MV[Visualizador · foto/vídeo/áudio]
    TN[Antes e agora]
    M3[3D sobre a câmara]
    DH[3D · divisões]
    PA[360 janela]
    AR[Zona no mapa da parede]
  end
  SR --> MO & TN & M3 & PA
  NB --> MO
  BL --> MV & TN & M3 & PA
  OT --> SR
  GU --> MV & M3 & TL
  TC --> TL
  WR --> MV
  MO <--> TL
  MO --> MV
  TL --> MV & M3
  TL <-->|move o relógio| TC
  MV -->|Find it on the wall| WR
  MV -->|Lay it on the wall| TN
  MV -->|Where it was taken| AR
  M3 --> P3 --> MV
  M3 <--> DH --> PA
  PA -->|hotspot| PA
  PA -->|hotspot de média| MV
  M3 -->|afastar · See the area| AR
  AR --> MP --> MV
  AR -->|tocar o edifício| M3
```
- **Regras do grafo:**
  - Toda a vista fecha de volta à peça de onde veio (AT «as peças saem e voltam à origem»); ⌄ / ✕ sempre no mesmo sítio.
  - Um só visualizador (DC-28) por tipo de média solta; 3D, 360, mapa = três «palcos» que partilham a mesma moldura (barra de cima, placa de legenda, ações, faixa).
  - Uma só Timeline: entra pela Média (vista) ou pelo relógio da parede; as duas mexem o mesmo relógio (`time-control.js`, TimeState).
  - O guia lê sempre onde se está (DC-46 `media{id,kind,caption,year}`, + `room`, `stop`).
  - Escada de escala no 3D: divisão (360) ← edifício (3D) → zona (mapa) — um gesto contínuo (pinça) + botões.

## 4. Vidro RA: papel «Media glass»
- **Hoje (ST-84..89):** bar 50 % (Premium claro, U-GL3), panel 82 / 78 %, sheet 84 / 90 %, stack 96 %; Playful opaco; Bright light 96 %. Nenhum componente com alfa próprio (GlassRoleGuardTests).
- **Proposta:** papel novo `--ts-glass-media` (linha 1.2.1 «Media glass», ao lado de Panel/Sheet/Stacked, ST-89):
  - Premium claro **40 %**, Premium escuro **48 %** (o fundo do visualizador; vê-se a parede/câmara);
  - Playful: **papel com recorte** (moldura sólida à mão à volta da média, câmara visível fora dela; nunca opaco a ecrã inteiro);
  - Bright light (estado automático): 70 %.
- **Legibilidade ≥ 4,5:1 (alvo 5:1):** nenhuma palavra pousa no Media glass.
  - Palavras e ícones só em **placas locais** com o papel existente `--ts-glass-over` / `--ts-glass-read` (já feito para «parágrafo sobre imagem»): legenda, título, controlos, capítulos.
  - Unity mede os píxeis da câmara atrás de cada placa (`PictureLuminance.cs` já existe; amostra da câmara a ~4 Hz) e sobe o alfa da placa até ao pior píxel dar ≥ 5:1, dentro de [82 %, 96 %]; Lab: valor fixo do pior caso (sol) + teste de contraste dos prints.
  - Controlos com o volume do vidro (ST-42/53) para se lerem como peças por cima da parede.
- **Molduras:** a média (foto, vídeo) fica opaca numa moldura com volume e raio 22 (ST-08); à volta, Media glass; 3D e mapa desenhados **sobre a câmara** (fundo transparente do RenderTexture); 360 numa **janela** com 12-16 px de câmara à volta.

## 5. Recomendado integrado + variações
Cada peça: **Design · Editor · Código · Dados**. Camadas de dados: framework → app (`Apps/<App>/Data/app/…`) → parede/lugar (`Data/…`, `places/<id>.json`) → visitante.

### 5.1 A secção Média (mosaico + Timeline + filtros)
- **Design:** DC-24 mantém-se (mosaico, Then & now, 3D, 360) + interruptor na cabeça da Galeria **Mosaic ‖ Timeline** (Segmented da tab App); filtros chips: tipo (só ≥ 2 tipos, DC-24) + **When** (as paragens do eixo Years presentes na média); a Timeline só com ≥ 3 registos com data.
- **Editor:** 5.2 › Media elements › Presentation: «Views» (Mosaic + Timeline · Mosaic only), «Filters» (Kind · When · Off); a ordem do mosaico continua 3.3.4/3.3.6.
- **Código:** Lab `media/gallery.js` (mosaico) + novo `media/timeline.js`; Unity GalleryBlockView + `GalleryOrderRule` (já ordena por Depicts).
- **Dados:** framework defaults das opções; app `media_looks` (views, filters); lugar `places/<id>.json › media[]` (DC-34); visitante: a última vista escolhida.

### 5.2 A Timeline (elemento único da tab App)
- **Design:** vertical (telemóvel ao alto): faixas de época = paragens do eixo Years da parede (ex. c. 1500 · 1580s · 1755 · today), cada média uma miniatura no seu ano (fotos, vídeos, áudios, 3D com «3 lives»); **rolar a Timeline move o relógio da parede** e a parede muda por trás do Media glass (o wow RA); chip «In 1755 ×» (time-card) volta a casa; tocar miniatura → visualizador; Depicts incerto («c. 1700») = traço em vez de ponto.
- **Editor:** 1.2.3 Elements › **Timeline** (o elemento: Rail · Cards · Vertical, já do bloco Stories); 3.1.4 The wall's time (os eixos, já); 5.1 › registo › Depicts (já).
- **Código:** Lab um só componente `card/blocks.js` timeline rail → extraído para elemento lido também por `media/timeline.js`; fonte `galleryByDate` (`time-play-plan.js`); relógio `time-control.js` setTime. Unity: elemento Timeline em `Card/Runtime/Elements/` + `GalleryOrderRule`, `DepictsRule`, `TimeState`.
- **Dados:** registo `depicts` (já); eixos `D.wall.time` (já); nada novo no lugar; visitante: nada (o relógio é da visita).
- **Variação B:** faixa horizontal por baixo do mosaico (TimelineJS) — porquê não: em retrato cabe ~4 anos; não move a parede com o polegar.

### 5.3 O visualizador (foto · vídeo · áudio · antes/depois)
- **Design comum:** fundo Media glass; barra de cima em placa (✕, nome do lugar, «3 of 9»); média na moldura; placa de baixo: legenda + crédito + ano (chip → Timeline) + ações **Find it on the wall · Ask Azu · Where it was taken**; faixa de miniaturas (DC-28); deslizar = seguinte.
- **Foto:** pinça/zoom (ZoomPanSurface), etiqueta de reconstituição → «How we know» (já); **Lay it on the wall**: a foto pousa sobre a câmara no sítio da parede, slider de fade (refotografia).
- **Vídeo:** barra com **capítulos em segmentos** + título ao arrastar; legendas ligadas; ±10 s; lista de capítulos numa folha; **PiP → Mini** ao fechar (o Mini segura, DC-29).
- **Áudio:** capa + capítulos em lista (DC-15/29) + **transcrição sincronizada** (toca numa linha → salta); cada capítulo com `part` acende essa parte da parede enquanto fala; Mini segura ao sair.
- **Antes e agora:** divisor (compare.js) + modo fade; anos dos dois lados (Depicts); «On the wall» (já, Then & now na parede).
- **Editor:** 4.6 «Media viewer» (DC-28: Shown, palavras); 5.2 Presentation: Captions (já), Video tap (já), Speed (já), novo «Transcript» (On · Off), «Lay it on the wall» (On · Off); 5.1 registo › Chapters, Transcript, Spot taken.
- **Código:** Lab novo `media/viewer.js` (sai `viewerScreen` de gallery.js; vídeo e áudio entram) + `media.css` sem «always dark»; Unity `PictureViewer` → `MediaViewer` (lê CardVideoService, CardAudioService, AudioScrubber).
- **Dados:** registo + `chapters[] {t, title, part?}` (DC-34) + `transcript` (ficheiro .vtt, novo) + `spot {lat, lon, heading}` (novo); visitante: capítulos ouvidos, legendas on/off, posição de reprodução.

### 5.4 3D sobre a câmara, pontos, divisões, tempo
- **Design:** o modelo desenha-se **sobre a câmara** (sem palco escuro), sombra de contacto; pontos numerados com média + «Tour the model · N stops» (DC-30); botão **Rooms** → corte dollhouse com nomes das divisões e seletor de piso; tocar divisão → voo + fade para o 360 dela; **3 lives**: o modelo no relógio da parede (`time-journey.js`) com o mesmo controlo do tempo; «Stand it on the wall» (já, model on wall via world container).
- **Editor:** 3.3.6 › 3D Model: Media inside (DC-30), Tour, **Rooms** (lista: nome, nó do modelo, piso, 360), **Through time** (fases: paragem do eixo → variante/nó); 5.2 Visitor may turn/zoom (já).
- **Código:** Lab `media/model.js` + novo `media/rooms.js`; Unity ModelTurntableBlockView + CardPreviewStage (limpeza transparente) + novas regras puras `RoomsRule` (divisão ↔ nó ↔ 360), fases lidas de `TimeState`.
- **Dados:** registo do modelo; bloco `model_3d`: `points[]` (DC-34), `rooms[] {id, name, node, floor, pano}`, `phases[] {stop, node}`.
- **Variação B:** 3D só de pé na parede (world container) — porquê não por omissão: obriga a parede à vista e ancoragem; fica como ação.

### 5.5 360 por divisão
- **Design:** **janela** com câmara à volta; giroscópio «magic window» (DeviceAttitude) + arrastar; mini-planta no canto com **cone de vista**; hotspots para divisões vizinhas e média; «Step in» = janela cresce a ecrã inteiro com rebordo fino de câmara; entrada com planeta pequeno (opção, Reduzir movimento: sem); chip de data quando há 360 antigo e novo da mesma divisão.
- **Editor:** 3.3.6 › 360 Panorama: Links (para divisão | média, yaw/pitch), North, Room; 5.2: «Turn with the phone» (On · Off), «Little planet intro» (Off por omissão).
- **Código:** Lab `media/panorama.js`; Unity PanoramaBlockView + DeviceAttitude; regra `PanoLinkRule`.
- **Dados:** bloco `panorama_360`: `room`, `north`, `links[] {to, yaw, pitch}`; visitante: divisões visitadas.
- **Variação B:** ecrã inteiro logo à entrada — porquê não: perde-se a sensação RA; fica «Step in».

### 5.6 A zona no mapa da parede
- **Design:** no 3D, afastar (pinça) ou **See the area**: o edifício encolhe e a zona (prédios OSM extrudidos, `geo-rise`) sobe dos azulejos/da mesa; «You are here» (geo-way); **pinos de média onde foi tirada** com cone de direção; tocar pino → a foto voa para o visualizador; planta de 1650 por cima (geo-oldmap) e o relógio da parede (cidade cresce, `time-wall.js`); tocar o edifício volta ao 3D.
- **Editor:** 1.3.6 Today's city (já) · 3.1.7 Georeference (já) · 5.2 Map layer looks (já) · 3.3.6 › 3D Model › «Show the area» (On · Off) · 5.1 › Spot taken.
- **Código:** Lab `world/geo-rise.js`, `geo-way.js`, `geo-oldmap.js`, `map-layers.js` + novo `media/area.js` (só a ligação Média ↔ mapa); Unity `Geo/Runtime` + MapLayerAsset (malhas) + ArPlacementService.
- **Dados:** georreferência da parede (já), `spot` dos registos (novo); app: a look do mapa.
- **Variação B:** «Map» como 5.º tipo da Sub-row — porquê não: Sub-row com 5 corta (DC-33 B); o mapa é escala do 3D, não um tipo; lugar sem 3D → «See the area» na placa do visualizador e em Visit.

### 5.7 Média glass: variação
- **Variação B:** visualizador com o Panel glass normal (82 %) — porquê não: lê-se bem mas parece «site»; contraria as palavras dele.

## 6. Maquetas para a Fase B (Premium claro, telemóvel ao alto, ≤ 16)
1. Secção Média aberta: mosaico + Mosaic ‖ Timeline + filtros.
2. Timeline a meio: faixas de época, parede em 1755 por trás do vidro.
3. Timeline: chip «In 1755 ×» e miniatura de vídeo e de 3D.
4. Foto no visualizador (Media glass, placas, ações).
5. Foto «Lay it on the wall» (fade sobre a câmara).
6. Vídeo: capítulos em segmentos + legendas.
7. Vídeo fechado → PiP no Mini.
8. Áudio: capítulos + transcrição; a parte da parede acesa.
9. Antes e agora: divisor + anos.
10. 3D sobre a câmara: pontos + Tour.
11. 3D Rooms (dollhouse, pisos, nomes).
12. Divisão → 360 em janela: mini-planta com cone, hotspots.
13. 3D → zona: prédios OSM a subir, You are here, pinos de média.
14. Pino tocado → foto voa; planta de 1650 + relógio.
15. 3D «3 lives» no relógio da parede.
16. Lugar pobre (só fotos: mosaico, sem Timeline nem Sub-row).

## 7. Linhas propostas (para `design_review/decisions/media.md`)
- [ ] MD-01 · Domínio Média = vistas + visualizadores + Timeline + 3D/360/zona; a organização DC-24..35 mantém-se · rec.
- [ ] MD-02 · Papel novo da tab App «Media glass» `--ts-glass-media`: Premium claro 40 %, escuro 48 %, Bright light 70 %; Playful = moldura sólida com câmara à volta · rec. · Dev 09 dez
- [ ] MD-03 · Nenhum visualizador com fundo preto: sai «always dark» (`media.css`, `Media.uss`, model/pano ecrã inteiro); 3D e mapa sobre a câmara; 360 em janela · Dev 09 dez
- [ ] MD-04 · Palavras só em placas `--ts-glass-over`; Unity sobe o alfa da placa até ≥ 5:1 no pior píxel da câmara (PictureLuminance) · rec.
- [ ] MD-05 · Galeria com Mosaic ‖ Timeline; filtros Kind (≥ 2 tipos) + When; Timeline com ≥ 3 registos datados · rec.
- [ ] MD-06 · Uma só Timeline (elemento da tab App) para o bloco Stories, a faixa By date e a Média; fonte = Depicts dos registos; faixas = eixo Years da parede · rec.
- [ ] MD-07 · Rolar a Timeline move o relógio da parede (TimeState); chip «In <ano> ×» volta a casa · rec.
- [ ] MD-08 · Visualizador: placa de baixo com Find it on the wall · Ask Azu · Where it was taken; ano → Timeline · rec.
- [ ] MD-09 · Foto «Lay it on the wall» (fade sobre a câmara no sítio da parede) · rec.
- [ ] MD-10 · Vídeo: capítulos em segmentos, legendas on, ±10 s, PiP → Mini · rec.
- [ ] MD-11 · Áudio: transcrição sincronizada (tocar salta) + capítulo com `part` acende a parede · rec.
- [ ] MD-12 · 3D sobre a câmara; Rooms (dollhouse, pisos) → 360 da divisão com voo + fade · rec. · Dev 09 dez
- [ ] MD-13 · 3D através do tempo: fases do modelo no relógio da parede (3 lives) · rec.
- [ ] MD-14 · 360 em janela + giroscópio + mini-planta com cone + hotspots; Step in; planeta pequeno Off · rec.
- [ ] MD-15 · Zona: afastar do 3D / See the area → prédios OSM, You are here, pinos de média onde foi tirada, planta antiga, relógio · rec. · Dev 09 dez
- [ ] MD-16 · Mapa não é tipo da Sub-row (Sub-row fica Gallery · Then & now · 3D · 360°) · rec.
- [ ] MD-17 · Dados novos: registo `spot`, `transcript`; `model_3d.rooms[]`, `phases[]`; `panorama_360.room`, `north`, `links[]` · rec.
- [ ] MD-18 · Código: casa própria `Framework/Media/Runtime/` (MediaViewer, Timeline, Rooms, Area); blocos ficam em Card, registos em Services, regras do tempo em WallTime · por confirmar (limpeza entre domínios)
- [ ] MD-19 · Lugar pobre: sem Timeline com < 3 datados; sem Rooms sem divisões; sem See the area sem georreferência · rec.

## 8. O padrão do world container, aplicado à Média
- **Como o world container foi feito** (`domains/world-container/_world-container.md` §1-§6):
  - **Tab App define:** um nó próprio (1.2.11 In the world) com regras gerais + tabela de classes + «Who uses it» (só leitura, uma vez).
  - **Parede só altera:** o nó 2.5 tem os mesmos campos; vazio = o da tab App.
  - **Cliente muda o seu nó:** uma célula no ficheiro do dono.
  - **Peças da tab App:** Balão completo, Indicador de borda, Efeitos. Nenhum cliente desenha a sua.
  - **Código:** regras puras em `Wall/Runtime/Rules/World/`, vistas em `Services/Runtime/Ui/Components/`, um adaptador de conteúdo (`IWallPanelContent`).
  - **Dados:** framework (código) → `app/world.json` → `world.json` da parede → célula do cliente → visitante (sessão).
- **A Média com o mesmo padrão:**
  - tab App 1.2.12 **Media kit** define;
  - a parede só altera (3.1.8);
  - o **sujeito** (lugar, percurso, zona, parede) entrega um **conjunto de média**;
  - o **anfitrião** (cartão, Mini, tablet, parede, On tap) só diz de onde abre e com que apresentação;
  - o kit faz vistas, visualizadores, Timeline, palcos, efeitos, lugar pobre e contexto do guia.

## 9. Esqueleto: Media kit, serviço, contrato do cliente
### 9.1 Media kit (tab App)
- **Tokens (1.2.1):**
  - `--ts-glass-media`: 40 / 48 %, Bright light 70 % (MD-02);
  - placas = Panel glass 82 % (MD-20);
  - moldura da média: raio 22 + volume do estilo;
  - realce na parede: brilho dourado (`--ts-glow-*`, AT-43);
  - cone de vista: acento a 42 %.
- **Elementos (1.2.3):** **Timeline** (um só: bloco Stories, Carousel By date, Média; MD-06).
- **Componentes (1.2.4), novos salvo onde diz:**
  - Media plate: a placa de cima, com ✕, título e «n of N»; e a de baixo, com legenda e ações;
  - Thumbnail strip;
  - Media pin (disco de 44 com a foto + número);
  - Chapter scrubber: o Slider com marcas, sem componente novo;
  - Hotspot;
  - Room label;
  - Mini-plan com cone;
  - You are here;
  - Lit region (a parte da parede acesa);
  - Small player: o MediaPopOut, que já existe.
- **Vistas e palcos do kit:** Mosaico · Timeline · Visualizador (foto, vídeo, áudio, antes e agora) · 3D · Rooms · 360 em janela · Zona.
- **1.2.12 Media kit [novo]:**
  - **Regras gerais:** Views (Mosaic + Timeline · Mosaic only) · Filters (Kind · When · Off) · Shown from (2 tipos para a Sub-row, 3 datados para a Timeline; MD-19) · Close returns to its origin (fixo) · Opening effect (papel 1.2.9).
  - **Apresentações** (tabela, uma linha cada):
    | Apresentação | Vidro | Vistas permitidas |
    |---|---|---|
    | Na folha | Sheet glass | Mosaico, blocos |
    | Sobre a câmara | Media glass; palcos sem vidro (MD-22) | todas |
    | No mundo (classe «3D object» / «Wall panel» do world container) | — | 3D de pé, Then & now na parede, Lay it on the wall, zona |
    | Pequena | Small player (MD-23) | vídeo, áudio |
  - **Visualizador:** Transcript · Lay it on the wall · Captions at start · Speed · Video tap. Vêm de 5.2 › The presentation e de 4.6 › Media viewer (uma casa).
  - **Palcos:** Turn with the phone · Little planet intro · Tour pace · Show the area.
  - **Who uses it** (só leitura, › para cada anfitrião e sujeito).
### 9.2 O serviço da Média (um fluxo)
- `MediaService`:
  - `Open(set, entry, origin, presentation)`: abre a vista certa, crescendo da peça de origem (OpenFromOrigin);
  - `Go(next | prev | view | stage)`: deslizar, Mosaic ‖ Timeline, escada de escala 360 ← 3D → zona;
  - `Back()`: uma pilha;
  - `Close()`: volta à origem pelo mesmo caminho.
- **Uma só reprodução** (vídeo ou áudio) por app: fechar a tocar passa-a ao Small player ou ao Mini (DC-29, MD-10).
- **Relógio:** a Timeline e as três vidas escrevem `TimeState` com `by:"visitor"` (MD-07); nenhum relógio próprio.
- **Eventos:** `MediaOpened`, `MediaChanged`, `MediaClosed {set, item, view, stage}` → o contexto do guia (DC-46) e as métricas.
### 9.3 O contrato do cliente
- **O sujeito entrega um `MediaSet`:**
  - `subject {kind: place | route | zone | wall, id}`;
  - `items[]`, por ordem: registo + `part` (região da parede) + `stop` (percurso) + `spot` (vem do registo);
  - `stages`: `model` (chave do bloco 3D), `rooms[]`, `panos[]`, `area` on/off;
  - `axis`: o eixo da Timeline (`years`).
- **O anfitrião entrega:** a caixa de origem (para abrir e fechar), as apresentações permitidas e a faixa livre (`ScreenBandRule`, do world container).
- **O kit faz o resto:** vistas, filtros, lugar pobre, efeitos, Reduzir movimento, contraste das placas, contexto do guia. Nenhum anfitrião desenha uma peça da Média.
### 9.4 Editor (desde a raiz)
```
▾ 1 App
  ▾ 1.2 Styles
    ▸ 1.2.1 Tokens        + Media glass
    ▸ 1.2.3 Elements      + Timeline (um só)
    ▸ 1.2.4 Components    + Media plate · Thumbnail strip · Media pin · Hotspot · Room label · Mini-plan · You are here · Lit region
    ▾ 1.2.12 Media kit [novo]
        General rules · Presentations (table) · Viewer · Stages · Who uses it (ro)
▾ 3 Places
  ▾ 3.1 The wall
      + 3.1.8 The wall's media    o conjunto da parede inteira + «This wall changes» (os campos da 1.2.12, vazio = tab App)
  ▾ 3.2 A zone › Its media        (era «later · M14») o conjunto da zona
  ▾ 3.3 A POI
      ~ 3.3.4 Media               passa de vista a casa do conjunto do lugar (ordem, parte, paragem); os blocos do cartão leem-no
      ~ 3.3.6 Card                3D Model › Media inside · Tour · Rooms · Through time · Show the area; 360 › Room · North · Links
▾ 4 Detail Card
  ~ 4.6 Card Controls             fica a Media Sub-row; «Media viewer» passa para 1.2.12
▾ 5 Library
  ~ 5.1 All media                 registo › Depicts · Chapters · Transcript · Spot taken
  ~ 5.2 Media looks               fica «Looks by kind» e «Map layer looks»; «The presentation» passa para 1.2.12
▾ 6 Experiences
  ~ 6.1 Routes › a route          + Its media (o conjunto do percurso: média das paragens por ordem + a sua)
```
- **Cliques:**
  - mudar o vidro de Média para todas as paredes: 1.2.1 › Media glass (2);
  - pôr uma média num percurso: 6.1 › o percurso › Its media › + (3).
### 9.5 Dados («conjunto de média» por sujeito)
| Camada | Ficheiro › chave | Escreve |
|---|---|---|
| framework | código `MediaKitDefaults` (Lab `D.app.media` por omissão) | ninguém |
| app | `Apps/<App>/Data/app/media.json` (**novo**, família «media», âmbito App) › `views`, `filters`, `shown_from`, `presentations`, `viewer`, `stages`; tokens no tema › `glass.media` | 1.2.12, 1.2.1 |
| parede | `Data/media.json` (só o que muda; sem ficheiro = app) + o conjunto da parede › `set[]` | 3.1.8 |
| sujeito | lugar `places/<id>.json › media[]` (DC-34) + `card.blocks` 3D/360 · zona `zones/<id>.json › media[]` · percurso `routes/<id>.json › media[]` (+ as paragens herdam a dos lugares) · registos `Data/media/<home>.json` (`depicts`, `chapters`, `transcript`, `spot`) | 3.3.4/3.3.6 · 3.2 · 6.1 · 5.1 |
| visitante | sessão `MediaState {set, item, view, stage, pos}` + perfil (legendas, transcrição) | o visitante |
- **Regra:** um item do conjunto é sempre `media:<id>` (nunca um ficheiro); o percurso não copia a média dos lugares: lê-a.
- **Migração:**
  - o Audio Guide e o vídeo da história passam a registos (DC-34);
  - `5.2 › The presentation` e `4.6 › Media viewer` passam para `app/media.json`, num passo único.

## 10. Matriz anfitriões × sujeitos
- Cada célula: **o que se vê · entrada · apresentação**.
- ★ = piloto; ○ = planeado; — = não se aplica.
- A apresentação é sempre uma de quatro: **folha**, **sobre a câmara**, **no mundo**, **pequena**.

| Anfitrião \ Sujeito | Um lugar | Um percurso | Uma zona / área | A parede inteira |
|---|---|---|---|---|
| **Cartão inteiro** | ★ secção Média (mosaico, Then & now, 3D, 360) · barra + Sub-row, bloco · folha → visualizador sobre a câmara | ○ cartão do percurso › «Along the route»: média das paragens por ordem + Timeline · secção do percurso · folha → sobre a câmara | — (a zona não tem cartão) | ○ página da parede (Explore › The wall): Timeline de todos os lugares · Explore · sobre a câmara |
| **Meio cartão** | ★ faixa da Galeria + Sub-row compacta · rolar · folha; toque → sobre a câmara | ○ faixa «Along the route» · folha | — | ○ faixa «The wall's media» · folha |
| **Mini** | ★ o áudio ou vídeo a tocar (Small player, capítulo atual) · ▶ da Galeria / fechar a tocar · pequena | ○ a média da paragem atual (1 toque abre) · passo do tour · pequena | ○ o som da secção (3.2 › Its sound) · ao entrar na secção · pequena | — |
| **Tablet na parede** | ★ o cartão inteiro na parede com a secção Média; o visualizador abre como painel central (60 % da largura) com Media glass à volta · como no telemóvel · sobre a câmara | ○ como no cartão inteiro | — | ○ como no cartão inteiro |
| **Parede (no mundo)** | ★ 3D de pé, Then & now, Lay it on the wall, parte acesa pelo áudio · ações do visualizador / bloco · no mundo | ○ a linha do percurso com pinos de média nas paragens · Explore › percurso · no mundo | ○ a zona aberta: média da secção nos seus azulejos + Its sound · tocar a secção · no mundo | ★ a zona da cidade em 3D, planta de 1650, You are here (já existe: geo-rise, geo-oldmap, geo-way) + pinos de média · Today's city / See the area · no mundo |
| **On tap** | ★ Sub-row Média (Then & now · Gallery · 3D · 360°, OT-15) · Média no On tap · sobre a câmara ou no mundo (Then & now) | ○ On tap de uma paragem: «Media on this route» · tocar a paragem · sobre a câmara | ○ On tap de uma secção ou achado: a sua média · tocar a zona · sobre a câmara | — |
- **Piloto:** a coluna «um lugar» inteira + «parede inteira × parede». O resto fica planeado, no Editor e nos dados, sem Lab.

## 11. Código: 3 ONDE × 3 COMO, fronteiras, migração
### 11.1 ONDE
| Opção | Prós | Contras |
|---|---|---|
| **A · `Framework/Media/Runtime/` (assembly `TileStories.Media`)** → Services, Services.Ui, Data, Wall, WallTime, Geo; Card → Media | dono mais baixo que serve todos os anfitriões; setas para baixo (Services < Wall < WallTime < Geo < Media < Card) | um assembly a mais |
| B · `Card/Runtime/Media/` | sem assembly novo | o On tap (Wall), a parede e os percursos teriam de chegar ao Card: setas ao contrário |
| C · `Services/Runtime/Media/` | o mais baixo | não vê WallTime nem Geo: a Timeline e a zona teriam de descer, partindo os domínios do Tempo e do Geo |
- **Escolha: A** (aprovada por ele, MD-18).
- **Fronteiras:**
  - Services fica com os registos e as fontes (`CardMediaLibrary`, `IMediaSource`) e com os componentes visuais do kit (`Ui/Components/Media/`, como o Balão);
  - WallTime fica com as datas (`DepictsRule`, `TimeState`);
  - Geo com a georreferência;
  - Wall com o world container (a Média entrega `Object3DContent` ou `UiDocumentContent`);
  - Card só com os blocos (anfitriões finos).
### 11.2 COMO
| Opção | Prós | Contras |
|---|---|---|
| **A · Serviço + contrato:** `IMediaSetSource` por sujeito; anfitriões chamam `MediaService.Open`; os assemblies de baixo (On tap em Wall) chamam a porta `IMediaPort` (interface em Services, implementada por Media, ligada no AppShell) | rastreável, testável em EditMode, uma só porta | uma interface a mais |
| B · Evento «MediaRequested» no bus | solto | difícil de seguir e testar; abrir/fechar fora de ordem |
| C · Cada anfitrião compõe as vistas | — | duplica o fluxo 6 vezes; contra MD-24 |
- **Escolha: A.**
### 11.3 Migração (sai do Card / fica)
- **Sai para `Media/Runtime/`:**
  - `Elements/PictureViewer` → `Viewer/MediaViewer`;
  - `Preview/` (CardPreviewStage, ICardPreview, IPreviewStage, DeviceAttitude, CardPreviewService) → `Stage/` (fundo transparente);
  - `Video/` (CardVideoService, UnityVideoOutput, IVideoOutput, CardSoundCoordinator) e `Audio/` (CardAudioService, ClipLengthReader) → `Playback/` (uma reprodução);
  - `Blocks/Guides/AudioScrubber` → componente Chapter scrubber;
  - `ArPlacement/ArPlacementService` → `World/` (adaptador do world container);
  - `WallTime/Rules/Gallery/GalleryOrderRule` → `Media/Runtime/Rules/` (ordena média; as datas ficam em WallTime).
- **Novo:** `Service/MediaService` + `IMediaPort` (Services) · `Sets/` (MediaSet, sources por sujeito) · `Timeline/` · `Rooms/RoomsRule` · `Pano/PanoLinkRule` · `Area/` · `Editor/MediaKitRows` (1.2.12, 3.1.8).
- **Fica no Card:**
  - `Blocks/Media/*` (vistas de bloco, finas, leem o conjunto e chamam o serviço);
  - `Audio/Screen/` (CardAudioPlayer, CardMiniFace, CardAudioCoordinator: UI do Mini e voz do guia);
  - `Elements/MediaFrame`, `PictureElement`, `PicturePairElement` (elementos do cartão e das histórias);
  - `Time/Screen/CardTimeChip`.
- **Lab:**
  - `media/` ganha `flow.js` (o serviço), `set.js` (`mediaSetOf(subject)`), `viewer.js`, `timeline.js`, `rooms.js`, `area.js`;
  - os blocos de `card/blocks.js` passam a ler o conjunto.
- **Ordem:** (1) serviço + contrato + conjunto do lugar; (2) mudar o Card para anfitrião fino (testes de bloco verdes); (3) visualizador + Timeline; (4) palcos; (5) sujeitos planeados.
### 11.4 Maquetas para a MD4 (≤ 12, a matriz em prints-chave)
1. Lugar × meio cartão: faixa + Sub-row.
2. Lugar × Mini: áudio a tocar com o capítulo atual.
3. Lugar × tablet: o cartão na parede; o visualizador abre como painel central.
4. Lugar × parede: o 3D de pé com os pinos de média nos azulejos.
5. Lugar × On tap: a Sub-row abre o 360 em janela a partir do balão.
6. Percurso × cartão: «Along the route» com média por paragem + Timeline.
7. Percurso × parede: a linha do percurso com pinos de média.
8. Zona × On tap: secção tocada → a sua média sobre a câmara.
9. Zona × parede: a média da secção nos seus azulejos.
10. Parede inteira × sobre a câmara: a Timeline de todos os lugares a mexer o relógio da parede.
11. Parede inteira × parede: a zona da cidade com todos os pinos de média.
12. Editor: 1.2.12 Media kit (a tab inteira, nível 1 colapsado).
