# Média · v1
Estado: maqueta
A galeria de um lugar, a página de cada item e as suas versões na parede.

**Dois tipos de print.** O §2 tem o aspeto final. Os outros são de peles anteriores: valem pela estrutura, pelo conteúdo e pela ordem; o aspeto é o da tab App, e os comandos são os do §5 de lá.

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`, e cola o print por baixo. Sem nota = fica como está.

**Perguntas tuas:** §3, §6 (duas), §16, §18. **Prints em falta:** §10, §26.

Os números 1.2.x do Editor já são os novos (tab App, AT-270).

Os planos U-MD que citam «§2.3» ou «§4» falam do plano longo, em `arquivo/media_plano_longo.md`.

**Escolhas do Arquiteto que ainda não confirmaste** (sem nota tua, ficam): bloco da Média a seguir aos Quick Facts, com 3 mosaicos, e o toque que abre a galeria (§25) · vídeo alto em duas filas (§1) · painel baixo numa só linha (§5) · barra do filtro sem placa quando está fechada (§2) · contador que segue o filtro (§4) · linha do tempo como grelha por períodos (§3).

## 1. Galeria no cartão
![agora](screens/md-01-gallery-s.jpg)

- **Fica:** Grid ‖ Timeline e um só botão de filtro; mosaico com a primeira peça grande; vídeo alto ocupa duas filas; 3D e 360 em fundo bege; áudio em linha larga (MD-678/679).
- **Comporta-se:** vive dentro do cartão, com ⌄ e não ‹ (MD-638). Pinça de 1 a 6 colunas. Ao descer, a linha do filtro fica presa no topo.
- **Peças:** `TsMediaGrid`, `TsMediaTile`, `TsSegmented`, `TsField`.
- **Código:** `Framework/Media/Runtime/Page/` (`MediaGalleryPage`, `GalleryFilterBar`)
- **Editor:** 1.2.9 › Gallery · 3.1.8 · 3.3.4
- **Dados:** `places/<id>.json › media`
- **Prova:** print ao lado deste; `MediaGallerySceneTests`

### Notas

## 2. Painel de filtros
![agora](screens/filtros.jpg)

- **Fica:** um só painel com a linha de cima, com o botão «All · 12»; tipos em fila; períodos em poço afundado com a segunda linha por baixo da tecla escolhida; ordem em baixo (AT-255).
- **Comporta-se:** ordem dos tipos: All · 3D · 360° · Animations · Then & Now · Photos · Videos · Audio (MD-683). ⇅ roda entre Story order, Oldest first e Newest first (MD-639). O painel só é sólido enquanto está aberto (MD-701).
- **Peças:** Sub-row, `TsSegmented`, `TsChip` da tab App.
- **Código:** `Framework/Media/Runtime/Page/` (`GalleryFilterBar`), `GalleryFilterRule`, `GalleryOrderRule`
- **Editor:** 1.2.9 › Gallery › Kinds order · Periods look
- **Dados:** só na sessão do visitante
- **Prova:** print ao lado deste; `MediaGallerySceneTests`

![looks](screens/filtros-looks.jpg)

### Notas

## 3. Linha do tempo
![agora](screens/timeline.jpg)

- **Fica:** a mesma grelha, agrupada por períodos; cabeçalho com o ano, o nome e uma linha até ao fim (opção B, AT-226).
- **Comporta-se:** é a galeria normal, com os itens por data e um separador por período. Escolher um período desliza até ele, se a opção «deslizar até ao período» estiver ligada (por omissão ligada; MD-703, AT-209). Sem datas, o item vai para o fim.
- **Peças:** `TsPeriodHead`, `TsMediaGrid`.
- **Código:** `Framework/Media/Runtime/Page/` (`MediaTimelineView`), `TimelineLanesRule`
- **Editor:** 1.2.9 › Gallery
- **Dados:** `when` do registo
- **Prova:** print ao lado deste; `MediaTimelineSceneTests`

### Notas
> PERGUNTA: o ano em que a parede está tem halo dourado, mas o dourado é só para CTA, Guia e caminho. Recomendo a face do acento, como nas outras escolhas.

## 4. Galeria com a parede à vista
![agora](screens/md-02-gallery-wall.jpg)

- **Fica:** a mesma galeria num painel por cima da parede, com os pontos dos itens nos azulejos.
- **Comporta-se:** o contador «● N» conta só o que o filtro deixa ver (MD-702). Puxar a pega mostra mais. 6 pt entre a pega e a linha (MD-650).
- **Peças:** `TsSheet`, `TsMediaGrid`, `TsGrabber`.
- **Código:** `Framework/Media/Runtime/Page/`, `GridScaleRule`
- **Editor:** 1.2.9 › Breakpoints · 4.3
- **Dados:** `card.json › dock.height_cm`
- **Prova:** print ao lado deste; `MediaGallerySceneTests`, `DockSheetSceneTests`

### Notas

## 5. Galeria com o painel baixo
![agora](screens/md-28-dock-shrink.jpg)

- **Fica:** quando há pouca altura, a grelha vira uma fita que cabe numa linha.
- **Comporta-se:** 440 pt: 3 colunas · 280 a 400 pt: 4 colunas · menos de 280 pt: fita (MD-248/280/700). A pinça do visitante ganha sempre.
- **Peças:** `TsMediaGrid`.
- **Código:** `GridScaleRule`, `GridDensityRule`
- **Editor:** 1.2.9 › Breakpoints
- **Dados:** nada novo
- **Prova:** print ao lado deste; `MediaGallerySceneTests`

### Notas

## 6. Página do item: base e aspeto
![agora](screens/item-aspeto.jpg)

- **Fica:** **esta é a forma de todas as páginas de item** (§7 a §14). Print da V12: barra de topo, vidro e comandos são os da tab App §1, §4 e §5. Cabeça · peça na moldura · comandos em dois andares · painel de texto · barra de itens.
- **Comporta-se:** a mesma página para os 7 tipos (MD-247). Passar de item não sai da página; cada um guarda o ponto, o scroll e o tempo. O visitante volta a encontrar velocidade, legendas e ecrã ou parede como deixou (MD-651 a 654, 670).
- **Peças:** `TsTopBar`, `TsMediaFrame`, `TsCommandRows`, `TsPanel`, `TsItemBar` da tab App.
- **Código:** `Framework/Media/Runtime/Page/` (`MediaItemPage`, `MediaItemPanel`)
- **Editor:** 1.2.9 › Item page · 1.2.6 › Item page
- **Dados:** `media/<id>.json`
- **Prova:** print ao lado deste; `MediaItemPageSceneTests`

![looks](screens/item-aspeto-looks.jpg)

### Notas
> PERGUNTA: por baixo do título o print diz «Video · 0:55»; as decisões põem aí o caminho, e o tipo e a data na 1.ª linha do painel (MD-554/567). Recomendo o caminho: é o que diz ao visitante onde está.

> PERGUNTA: o print mostra «0:12 / 0:55» sempre; a MD-586 diz que os tempos só aparecem ao arrastar. Recomendo só ao arrastar, e o espaço fica para a velocidade e as legendas.

## 7. Vídeo
![agora](screens/md-03-item-video.jpg)

- **Fica:** linha de capítulos por baixo da imagem; comandos: velocidade, recuar, tocar, avançar, CC.
- **Comporta-se:** o nome do capítulo aparece 1 s. Ao voltar, pergunta «Continue / From the start» se passaram mais de 5 s e faltar mais de 5 % (MD-662). Capa no segundo 0:05 por omissão (MD-659).
- **Peças:** `TsTransport`, `TsCommandRows`.
- **Código:** `Framework/Media/Runtime/Page/``Pieces/`, `SegmentBarRule`, `ChapterRule`
- **Editor:** 5.1 › Chapters · Transcript · Preview
- **Dados:** `chapters`, `preview`
- **Prova:** print ao lado deste; `MediaItemPageSceneTests`, `MediaItemTimeSceneTests`

### Notas

## 8. Áudio
![agora](screens/md-04-item-audio.jpg)

- **Fica:** a mesma página do vídeo; a imagem é o efeito de ondas, uma foto ou um carrossel.
- **Comporta-se:** chama-se «Words», não «CC». A frase lida fica acesa no painel.
- **Peças:** `TsTransport`, `TsReadAlong`, `TsVoiceWave`.
- **Código:** `Framework/Media/Runtime/Page/``Pieces/`, `AudioPictureRule`
- **Editor:** 5.1 › Image of the audio · Transcript
- **Dados:** registo do áudio
- **Prova:** print ao lado deste; `MediaItemPageSceneTests`

### Notas

## 9. 3D
![agora](screens/md-05-item-3d.jpg)

- **Fica:** modelo num palco; «Parts» e «Tour» na linha de cima.
- **Comporta-se:** um dedo roda, dois aproximam. Cada parte tem um disco com número e cor; a lista no painel usa os mesmos (MD-663).
- **Peças:** `TsPointMarker`, `TsDemoHand`.
- **Código:** `Framework/Media/Runtime/Page/``Pieces/ModelPiece`, `PartsOverlayRule`, `ModelTourRule`
- **Editor:** 5.1 › 3D model (Entry view · Parts · Tour) · 1.2.9 › 3D stage
- **Dados:** `model`
- **Prova:** print ao lado deste; `MediaItemPageSceneTests`

### Notas

## 10. 360°
![agora](screens/md-06-item-360.jpg)

- **Fica:** janela com a sala; «Turn with the phone»; etiquetas para as salas ao lado.
- **Comporta-se:** o botão Plan abre a planta pequena, com a sala e a direção do olhar (MD-655 a 658). «Step in» passa a ecrã inteiro. O tour também se retoma onde ficou.
- **Peças:** `TsPointMarker`, `TsIconButton`.
- **Código:** `Framework/Media/Runtime/Page/``Pieces/`, `PanoramaGroupRule`, `PanoramaPlanRule`
- **Editor:** 5.1 › 360 view (Name · Group · Order · North)
- **Dados:** `panorama`
- **Prova:** print ao lado deste; `MediaItemPageSceneTests`

### Notas
> FALTA: um print com a planta aberta.

## 11. Então e agora
![agora](screens/md-07-item-then-now.jpg)

- **Fica:** duas imagens com o ano de cada lado; Slide ‖ Fade.
- **Comporta-se:** arrastar a pega compara. Na parede, deita-se por cima dos azulejos.
- **Peças:** `TsCompare`, `TsSegmented`.
- **Código:** `Framework/Media/Runtime/Page/``Pieces/`
- **Editor:** 5.1 › Now (then & now)
- **Dados:** registo com as duas imagens
- **Prova:** print ao lado deste; `MediaItemPageSceneTests`

### Notas

## 12. Animação
![agora](screens/md-08-item-animation.jpg)

- **Fica:** a animação toca por cima da mesma imagem; só muda a linha de cima dos comandos.
- **Comporta-se:** tocar em Animate arranca a primeira e desliza o painel até «Watch it come alive · N» (MD-139/153).
- **Peças:** `TsAnimatedIcon`, `TsListRow`.
- **Código:** `Framework/Media/Runtime/Page/`, `AnimationViewRule`
- **Editor:** 1.2.9 › Animate · 5.1 › Animation
- **Dados:** `animation`
- **Prova:** print ao lado deste; `MediaItemPageSceneTests`

### Notas

## 13. Foto, pontos e ligações
![agora](screens/md-16-points-links.jpg)

- **Fica:** números na imagem iguais aos do texto; o ponto escolhido enche-se e abre a sua entrada no painel.
- **Comporta-se:** foto larga enche a moldura; foto alta usa a altura toda. A moldura do ponto tem a cor do ponto quando é o visitante que toca (MD-667). Um ponto pode levar a outro item.
- **Peças:** `TsPointMarker`, `TsShowFrame`, `TsOpenRow`.
- **Código:** `PointTapRule`, `MediaPointRule`, `BacklinkRule`
- **Editor:** 5.1 › Points & links · 1.2.9 › Point label
- **Dados:** `points`
- **Prova:** print ao lado deste; `MediaItemPageSceneTests`

### Notas
> Nota: no print a moldura ainda é dourada. O que vale é a cor do ponto.

## 14. Item na parede
![agora](screens/md-13-item-wall-video.jpg)

- **Fica:** a peça deita-se nos azulejos; cápsula de comandos por baixo; painel de texto em baixo.
- **Comporta-se:** mesma ordem de comandos do ecrã (MD-230). A linha do tempo corre no bordo da peça. O 3D flutua sobre um anel.
- **Peças:** `TsCommandRows`, `TsPanel`, `TsItemBar`.
- **Código:** `Card` (`CardOnWallView`), `Media/Runtime/Show/`
- **Editor:** 1.2.8 In the world · 5.1 › In the world
- **Dados:** `spot`, `world`
- **Prova:** print ao lado deste; `MediaItemPageSceneTests`

![3D](screens/md-27-item-wall-3d.jpg)

### Notas

## 15. Ecrã inteiro e transparência
![agora](screens/md-23-full-see-through.jpg)

- **Fica:** imagem de bordo a bordo, comandos numa cápsula, barra de itens em baixo.
- **Comporta-se:** os comandos somem ao fim de 2 s; um toque traz de volta. «See through» vira uma régua no mesmo sítio e começa em 50 % (MD-233).
- **Peças:** `TsCommandRows`, `TsSlider`.
- **Código:** `FullViewRule`, `SeeThroughRule`, `ZoomPanRule`
- **Editor:** 1.2.9 › Full screen commands
- **Dados:** nada novo
- **Prova:** print ao lado deste; `MediaItemPageSceneTests`

### Notas

## 16. Pousar na parede
![agora](screens/md-26-lay-on-wall.jpg)

- **Fica:** encaixa sozinho quando cerca de 10 % da zona está à vista (MD-121). Premium: selo dourado que se desenha. Playful: confetes e «Yes!».
- **Comporta-se:** com Reduzir movimento, um brilho parado e «In place». Fora da parede, uma só pergunta: ver no ecrã ou continuar.
- **Peças:** `CelebrateEffect`, `TsDialog`.
- **Código:** `Services/Runtime/Ui/Effects/Celebrate/`, `Wall`
- **Editor:** 1.2.7 › Celebration · 1.2.8
- **Dados:** `app/world.json › snap.visit.area`
- **Prova:** print ao lado deste; `CelebrateEffectTests`

### Notas
> PERGUNTA: o selo e as faíscas do Premium são dourados, e a regra só deixa o dourado para CTA, Guia e caminho. Recomendo aceitar como exceção escrita: é uma recompensa rara e dura 1 s.

## 17. Peça ao lado ou parede perdida
![agora](screens/md-31-wall-lost.jpg)

- **Fica:** a peça fora da vista tem uma seta no bordo com o nome e o ano.
- **Comporta-se:** parede perdida: as peças esvaem-se ao fim de 1 s e o texto continua a ler-se; aviso «Point at the wall to see it there». Ao reencontrar, voltam. Nunca salta sozinho para o ecrã.
- **Peças:** `EdgeIndicatorView`, `TsNotice`.
- **Código:** `Wall/Runtime/Rules/World/`
- **Editor:** 1.2.8 › Guiding to the place
- **Dados:** nada novo
- **Prova:** print ao lado deste; `ShowPathSceneTests`

### Notas

## 18. Página Animate
![agora](screens/md-14-animate.jpg)

- **Fica:** animações por grupo: primeiro a parede, depois o que se põe por cima dela.
- **Comporta-se:** a que está a tocar fica marcada. Filtro por sítio e por época.
- **Peças:** `TsListRow`, `TsSegmented`, `TsAnimatedIcon`.
- **Código:** `AnimateGroupRule`, `OverTheWallRule`
- **Editor:** 1.2.9 › Animate (Filter · View)
- **Dados:** `animation`
- **Prova:** print ao lado deste; `MediaItemPageSceneTests`

### Notas
> PERGUNTA: só existe como página própria se o Animate estiver na barra do cartão (Nav bar §1).

## 19. Animação a tocar na parede
![agora](screens/md-29-wall-playing.jpg)

- **Fica:** a parede toda anima; a hora da história aparece em cima; os comandos ficam na cabeça do painel.
- **Comporta-se:** a frase lida fica acesa. Parar devolve a parede ao normal.
- **Peças:** `TsTransport`, `TsReadAlong`, `TsListRow`.
- **Código:** `AnimationViewRule`, `PlaybackRule`
- **Editor:** nenhum
- **Dados:** nada novo
- **Prova:** print ao lado deste; `MediaItemPageSceneTests`

### Notas

## 20. Texto com ligação para a parede
![agora](screens/md-15-about.jpg)

- **Fica:** o About no mesmo painel sobre a parede; uma pílula no texto com miniatura e «on the wall» (MD-205).
- **Comporta-se:** tocar na pílula traz a peça à frente; tocar outra vez devolve-a (MD-206). Ler sozinho: o texto rola e a frase acende; um dedo no painel faz pausa (MD-193).
- **Peças:** `TsPictureLink`, `TsReadAlong`.
- **Código:** `Media/TsPictureLink.cs`, `Wall` (`WallShowTargets`)
- **Editor:** 1.2.6 · 1.2.5
- **Dados:** nada novo
- **Prova:** print ao lado deste; `ReadAlongSceneTests`, `ShowPathSceneTests`

### Notas

## 21. O Guia a mostrar uma peça
![agora](screens/md-20-guide.jpg)

- **Fica:** moldura dourada na peça, porque é o Guia que mostra; o Mini diz o que está a mostrar.
- **Comporta-se:** ‹ recolhe no botão do Guia, ⌃ abre a conversa. No ecrã, o Mini fica por cima da barra de itens; no painel sobre a parede, fica no lugar dela (MD-569).
- **Peças:** `TsMini`, `TsShowFrame`.
- **Código:** `Media/Runtime/Show/` (`MediaShowTargets`)
- **Editor:** 7.1
- **Dados:** nada novo
- **Prova:** print ao lado deste; `GuideShowSceneTests`, `MiniSceneTests`

### Notas

## 22. Sair com a média a tocar
![agora](screens/md-24-media-mini.jpg)

- **Fica:** Mini com capa, capítulo, progresso e pausa.
- **Comporta-se:** tocar reabre no mesmo ponto. ✕ para.
- **Peças:** `TsMini`, `TsTransport`.
- **Código:** `MiniPlayerRule`
- **Editor:** 1.2.9 › Leaving while playing
- **Dados:** só na sessão
- **Prova:** print ao lado deste; `MiniSceneTests`

### Notas

## 23. Ainda não existe
![agora](screens/md-17-not-found.jpg)

- **Fica:** «Coming soon», uma frase calma e uma saída para o que já existe. Nunca um ecrã vazio.
- **Comporta-se:** uma ligação para algo em falta abre o mais próximo que existe (MD-488/489).
- **Peças:** `TsEmptyState`, `TsIllustration`, `TsBadge`.
- **Código:** `LinkCheckRule`
- **Editor:** 1.2.6 › States › Empty · 9.6
- **Dados:** nada novo
- **Prova:** print ao lado deste; `MediaItemPageSceneTests`

### Notas

## 24. Ajuda da primeira vez
![agora](screens/md-21-first-help.jpg)

- **Fica:** uma mão mostra o gesto no próprio sítio; uma pílula conta e fecha sozinha.
- **Comporta-se:** uma vez por visita e duas no total; nunca por cima de uma frase do Guia (MD-240).
- **Peças:** `TsDemoHand`, `TsCountdownPill`.
- **Código:** ainda não existe; é do domínio Guidance
- **Editor:** 7.4 Guidance
- **Dados:** nada novo
- **Prova:** print ao lado deste; teste a criar com o ecrã

### Notas

## 25. Entradas para a Média
![agora](screens/md-25-entries.jpg)

- **Fica:** no cartão: bloco com 3 mosaicos (1 + 2), logo a seguir aos Quick Facts (MD-669/676).
- **Comporta-se:** tocar em qualquer parte do bloco abre a galeria (MD-697). Só o primeiro mosaico toca sozinho.
- **Peças:** `TsMediaGrid`, `TsDemoHand`.
- **Código:** `Card` (`GalleryBlockView`), `MediaHighlightsRule`
- **Editor:** 1.2.9 › Best of · 3.3.4
- **Dados:** `highlight`
- **Prova:** print ao lado deste; `MediaEntriesSceneTests`, `MediaBestOfPrintsTests`

### Notas
> Nota: o print junta três entradas. Só a da esquerda é deste doc: a do meio é do On tap e a da direita é o §20, e as duas estão na forma antiga.

## 26. Parede inteira
![agora](screens/md-30-whole-wall.jpg)

- **Fica:** a zona da cidade com um pino por item, no sítio onde foi feito.
- **Comporta-se:** cursor do tempo em baixo; «Media · 14» abre a galeria da parede.
- **Peças:** `TsSlider`, `TsSegmented`, `TsPointMarker`.
- **Código:** `RegionLookupRule`, `MediaSets`
- **Editor:** 3.1.8
- **Dados:** `spot`
- **Prova:** print ao lado deste; teste a criar com o ecrã

### Notas
> FALTA: print novo com o aspeto atual (MD-568). Recomendo deixar para o fim do domínio.
