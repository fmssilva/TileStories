# Média · v1
Estado: maqueta, blocos A e B auditados contra o Unity (21 Dez)
A galeria de um lugar, a página de cada item e as suas versões na parede.

**Este é o único doc da Média.** O que as secções 1 a 13 dizem, o que o Unity já tem (✓ feito e provado · ~ parcial · ✗ falta · ? por conferir · n/a), o que está decidido e o que ainda é pergunta, está aqui. Os docs velhos (`arquivo/`) já não guardam nada dos §1–13. Os outros blocos entram aqui um a um.

## Estado por bloco
| Bloco | Secções | Unity (linhas) | Próxima ronda |
|---|---|---|---|
| A · Galeria | §1–5 | 54 ✓ · 5 ~ · 3 ✗ · 1 ? · 1 n/a | U-MD-A-BUILD (M1 e M2 da Linha do tempo, M3 prints, o fio, o «● N», a pega) |
| B · Item | §6–13 | 77 ✓ · 16 ~ · 17 ✗ · 1 n/a | planear a seguir ao A: escolhas do visitante (Settings), continuar/capa, planta do 360, cor por ponto |
| C · Parede | §14–17 | por auditar | auditoria C |
| D · Animate | §18–19 | por auditar | auditoria D (leva as luzes e a cor da família Animate do §12) |
| E · Entradas e Guia | §20–25 | por auditar | auditoria E |
| Parede inteira | §26 | por auditar | no fim do domínio |

## Plano por rondas (por esta ordem)
Cada ronda: o que faz, as secções e as imagens a abrir (com **ver aqui**), e o print que a prova no fim. Dependências de outros domínios entre parênteses (vivem no doc deles).

| # | Ronda | Secções | Faz | Prova no fim | Estado |
|---|---|---|---|---|---|
| 0 | (U-KIT-CLEAN · aba App) | — | nomes antigos fora, cores no kit, catálogo, botões sem etiqueta, contraste | folhas na página de revisão | a correr |
| 1 | U-MD-B1 | §6, 7, 9, 11, 13 | ver abaixo | folhas (a) (b); md-06, 07, 09, 11, 13 | a seguir |
| 2 | U-MD-A-BUILD | §1–5 | sem data no fim, fio do período, vídeo alto + áudio, decisões do §1–5, `feature_check.py` | md-01, 02, 03 | na fila |
| 3 | (U-SETTINGS · global) | — | um dono das escolhas do visitante | testes + Editor | por planear |
| 4 | U-MD-B2 (mais tarde; antes precisa da maqueta da planta do 360, skill `design-study`) | §7, 8, 9, 10, 12, 13 | lembrar escolhas, «Continuar / Do início», capa e início, planta do 360; regiões no tempo no vídeo e na animação (marca na barra, realce enquanto dura: vinda da B1, linha 4b) | md-07 a md-10, md-13 | depois do 3 |
| 5 | auditorias C → D → E | §14–17 · §18–19 · §20–25 | só leitura, como A e B | — | uma de cada vez |

### Ronda 1 · U-MD-B1 · bloco do item e pontos
**Objetivo (estado final):** todas as páginas de item usam um bloco de item com **um só painel de vidro** (palco + comandos, sem painel intermédio, barra do item afundada, botões no vidro normal); os pontos têm cor por número e um efeito de selecionado; §6, 7, 9, 11, 13 ficam como as maquetas naquilo que «ver aqui» indica.

**Decisões tuas:**
- Já tomadas: Q1 caminho desde o 3.º nível (Home = 1) · Q2 barra a toda a largura mesmo com 1 botão · Q3 então e agora sem olho · lista de pontos fechada, tocar abre a secção e seleciona o ponto · «Make it yours» no fim do painel · botões sem etiqueta.
- Tomadas na paragem (folhas `b1_options_a/b`, 21 Dez): (a) bloco **a1** (§6, §7); (b) pontos com cor por número, anel de escolhido, moldura dourada, 3D pintado suave (§13, §9). Detalhe em cada secção.
- Tomada (comentário no print de fecho, 21 Dez noite): aro branco sempre; escolhido = linha azul por fora + brilho branco, igual nos 4 looks; ao escolher, moldura dourada + número ao lado da moldura (§13) → U-MD-B1-FIX: feito numa só peça do kit, `TsPointLayer` (foto, 3D e 360 só a chamam). As regiões no tempo (vídeo) passam para a U-MD-B2.

**Passos do agente:**
1. Folhas de opções (a) e (b), maqueta | 4 looks → **paragem**; o Arquiteto põe-nas na página de revisão; a escolha entra aqui em «Decisões tuas».
2. Kit primeiro: paleta de 8 cores de categoria no tema (`_app-tab.md`, regras de todos os ecrãs) + moldura dourada universal; folha das 8 cores nos 4 looks com o contraste de cada uma → **paragem curta** (ele escolhe a ver).
3. Construir o escolhido no esqueleto do item (§6) e aplicar a §7, 9, 11, 13: §11 texto certo e sem olho; §9 e §7 título + «Make it yours» no fim; lista de pontos fechada + toque abre e seleciona; §13 ligação «3D · The palace in 3D»; caminho na barra de topo; cor por ponto + linha do Editor.
4. Testes em falta (§11 arrastar, §7 nome do capítulo, regiões no tempo, toque no ponto) e linhas de Editor em falta (§6).
5. Prints md-06, 07, 09, 11, 13 nos 4 looks substituem os de `unity/`; linhas ✗ → ✓ nas tabelas das secções.

| Imagem | Ver aqui |
|---|---|
| `screens/item-aspeto.jpg` (§6) | o bloco do item: palco + uma barra de comandos, sem painel à volta das duas barras; o título grande no painel |
| `unity/md-06.jpg` (§6) | hoje: o painel intermédio à volta das duas barras (o que sai) |
| `screens/md-05-item-3d.jpg` (§9) | título «The Ribeira Palace» e o «Make it yours» no fim; sem lista aberta |
| `screens/md-07-item-then-now.jpg` (§11) | Slide/Fade sem olho; o texto do painel do então e agora |
| `screens/md-16-points-links.jpg` (§13) | lista fechada, o ponto 2 aberto, a ligação «3D · The palace in 3D»; a moldura no ponto escolhido |
| `screens/md-03-item-video.jpg` (§7) | «Make it yours» no fim do painel do vídeo |

Cada secção tem: maqueta e print Unity, **Fica / Comporta-se**, a tabela **Funcionalidades**, **Peças / Código / Editor / Dados / Settings**, **Decidido 21 Dez**, **Por decidir** e `### Notas`. Os prints Unity `unity/md-NN.jpg` mostram os 4 looks (Premium claro e escuro, Playful claro e escuro). Correspondência maqueta ↔ Unity: ver `unity/README.md`.

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`, e cola o print por baixo. Sem nota = fica como está.

**Perguntas tuas:** §16, §18. **Prints em falta:** §1 (vídeo alto e áudio), §2 (2.ª linha aberta), §10 (planta), §26.

Os números 1.2.x do Editor já são os novos (tab App, AT-270).

**Escolhas do Arquiteto que ainda não confirmaste** (sem nota tua, ficam): bloco da Média a seguir aos Quick Facts, com 3 mosaicos, e o toque que abre a galeria (§25).

## 1. Galeria no cartão
![maqueta](screens/md-01-gallery-s.jpg)

![Unity](unity/md-01.jpg)

- **Fica:** Grid ‖ Timeline em palavras e um só botão de filtro; mosaico com a primeira peça grande (o primeiro destaque com estrela, senão o primeiro); vídeo alto ocupa duas filas; 3D e 360 em fundo bege; áudio em linha larga.
- **Comporta-se:** vive dentro do cartão, com ⌄ e não ‹; a faixa de azulejos e a barra ficam. Pinça de 1 a 6 colunas. Ao descer, a linha do filtro fica presa no topo. Os vídeos e animações à vista (até 3) tocam em ciclo sem som. Tocar num mosaico abre o item com a lista filtrada; ‹ volta com o filtro.

| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Grid ‖ Timeline em palavras + um só botão-filtro (`TsField`) | ✓ | `MediaGalleryPage`; print; o Segmented só aparece com 3 ou mais datados | MD-168, 184, 480 |
| Sobrelinha «MEDIA», sem caminho | ✓ | GS `TheGallery_IsTheCardsOwnPage_NoPathLine`; print | MD-567, 638 |
| Vive dentro do cartão com ⌄; faixa e barra ficam | ✓ | GS `TheGalleryPage_PutsTheCardsHead`, `TheBarsMedia_OpensTheGallery`; print | MD-638, 677 |
| 1.ª peça grande (1.º destaque com estrela, senão o 1.º) | ✓ | `GalleryTileRule` Big, `MediaHighlightsRule.Lead`; `TheFirstTile_IsBigAtTwoColumns`; print | MD-131, 681 |
| Vídeo alto = 2 filas com 2 quadrados ao lado (a 2 colunas, 1 vez) | ~ | `Shapes_TheFirstVideoStartingARow…StandsTall_Once`; falta print com vídeo alto | MD-678 |
| 3D e 360 em fundo bege nos 4 looks (o 3D mostra o glifo «spark»: o `UiIcons` não tem cubo) | ✓ | print | MD-679 |
| Áudio em linha larga (miniatura · «AUDIO · 3:11 · 3 CHAPTERS» · título · ▶) | ~ | GS `TheAudioRow_ShowsItsKindLine`; `GalleryTileRule` Wide; sem print (o ▶ por confirmar) | MD-678 |
| Print final do vídeo alto e do áudio nos 4 looks (dados de demonstração com 1 vídeo no início e 1 áudio) | ✗ | nenhuma; é o gap M3 do bloco A | MD-678 |
| Chips de tipo («Video · 0:55», «3D model», «360° view», «Animation · 0:20», «Then & now») | ✓ | `ChipOf()`; print (o chip de vídeo só na maqueta) | MD-131 |
| ↗ (Full) no mosaico grande | ✓ | `tile.FullTapped`; print; fica o Full do item | md-01 |
| Pinça 1–6 colunas, pontos de densidade 1 s, a partir de 4 só a marca | ✓ | `GridDensityRule` + testes; GS `Pinch_TogetherGivesMoreColumns`; `TsDots` Density | MD-133, 323, 338, 451 |
| Linha do filtro presa no topo ao descer | ✓ | `GalleryCollapseRule` + testes; GS `Collapse_ScrollPinsTheLine` | MD-130, 323, 450 |
| Pré-visualização de vídeo/animação em ciclo sem som (≤ 3 à vista; 3D/360 volta lenta) | ✓ | `VideoPreviewPool`; GS `Previews_EveryVideoInViewLoops` | MD-698, 660 |
| Tocar no mosaico abre o item com a lista filtrada; ‹ volta com o filtro | ✓ | GS `ATile_OpensItsItem` | MD-247 |
| Item único = mosaico grande (`single_opens` desligado por omissão) | ✓ | `MediaKitRows` gallery-single-opens | MD-131, 525 |
| Peças `TsMediaGrid`, `MediaTileView` (de Media, não do kit), `TsSegmented`, `TsField` | ✓ | `MediaGalleryPage.cs` | MD-131 |
| Editor 1.2.9 › Gallery (subrow, single, kinds order, columns, collapse, scroll-to-period, filter-bar-look, periods-look, second-line, autoplay, hand-demo, world-breaks) | ✓ | `MediaKitRows.cs` 12 linhas × App + Wall; `EditorIndex.json` (3.1.8 / 3.3.4 = as linhas «changes-*» da parede; numeração impressa não conferida) | MD-129, 131, 133, 134, 147, 464, 641 |
| Dados `places/<id>.json › media` | ✓ | `PlaceMediaSetDataTests` | MD-109 |
| Pontos dourados «wall dot» só no mundo (não no ecrã) | ✓ | `tile.Shape(…, InDock && HasWallPlace)`; md-01 sem pontos, md-04 com | MD-640 |

- **Peças:** `TsMediaGrid`, `MediaTileView`, `TsSegmented`, `TsField`, `TsDots`.
- **Código:** `Framework/Media/Runtime/Page/` (`MediaGalleryPage`, `GalleryFilterBar`), `GalleryTileRule`, `GridDensityRule`, `GalleryCollapseRule`, `VideoPreviewPool`.
- **Editor:** 1.2.9 › Gallery · 3.1.8 · 3.3.4
- **Dados:** `places/<id>.json › media`
- **Settings:** colunas escolhidas com a pinça (`MediaState.ColumnsPinned`, a passar para a fatia `prefs`, MD-654); o filtro nunca se guarda.

**Decidido 21 Dez:** vídeo alto e áudio têm de aparecer no print final dos 4 looks (M3).

**Por decidir:** nada.

### Notas

## 2. Painel de filtros
![maqueta](screens/filtros.jpg)

![Unity](unity/md-02.jpg)

- **Fica:** um só painel, o vidro único do look, com a linha de cima como cabeça («All · 12»); tipos em fila; períodos como teclas elevadas com pontos e a segunda linha por baixo da tecla escolhida; ordem em baixo (AT-255). Fechado, a barra fica nua, sem placa.
- **Comporta-se:** ordem dos tipos: All · 3D · 360° · Animations · Then & Now · Photos · Videos · Audio (MD-683). ⇅ roda entre Story order, Oldest first e Newest first (MD-639). Tocar num período filtra e move o relógio da parede; tocar outra vez volta a All.

| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| UM painel que inclui a linha de cima como cabeça; fechado a barra fica nua | ✓ | `TsFilterPanel` (head = Line); GS `TheOpenFilters_AreOneKitPanel_RoundTheLine`; TS `TheTimeline_KeepsTheGridsOneBar_BareUntilTheFiltersOpen`; passa a ser o vidro único, nunca sólido | MD-481, 686; vence MD-688/701 |
| Botão «All · 12» (Field, texto + ícone), «All items (N)» / «<tipo> (N)» + período | ✓ | `GalleryFilterRule.Summary`, `Field.Lead/Rest`; print (palavras de `md_gal_lead`) | MD-168, 184, 480, 699 |
| 2.ª linha do período com uma linha de acento no topo (MD-483) | ~ | o print não a mostra; recomendação: seguir o print; a linha fica até o developer decidir | MD-483 |
| Estados do Field: premido afunda, escolhido = aro + acento, aberto = ⌃ + halo | ✓ | `Field.Chosen/Open`; prints Playful | MD-184, 627 |
| Tipos em fila com ícone (Selected/CTA no tipo em destaque), ordem acima | ✓ | `MediaKitDefaults.KindsOrder`; GS `TheRail_FollowsTheKitsKindsOrder`; `Rows.Kinds[cta].Cta` | MD-128, 155, 683 |
| Ajuste da fila (6 inteiros + meio com desvanecer; rola em L/XL) | ✓ | `SubRowFitRule`, `MeasureFit`; sem print próprio | MD-128 |
| Períodos: eras como teclas elevadas + pontos (1 linha); escolhido = acento | ✓ | `AddPeriodKey/AddPeriodDot`, `UseKeyLayout(look)`; print | MD-185, 120, 134 |
| 2.ª linha por baixo da tecla escolhida (1755 ⌃), fechada por omissão | ~ | `AddMoment`, `Rows.MomentDot`, inner_open = closed; falta print com a linha aberta | MD-147, 148, 166, 167, 649 |
| Pé: «⇅ Story order» roda Story → Oldest → Newest; «N shown»; ⌃ fechar | ✓ | `StepOrder`, `Panel.SetFoot`; print | MD-639, 449, 483 |
| Painel Over (aberto a partir do colapso, com véu) | ✓ | `TsVeil`; GS `Collapse_…VeilCloses` | MD-130, 450 |
| Tocar num período filtra e move o relógio da parede | ✓ | `MoveClock`; GS `TheField_OpensThePanel…APeriodFiltersAndMovesTheClock` | MD-51, 168 |
| «All» limpa; tocar de novo no tipo/período volta a All | ✓ | `AddKind` toggle, `PeriodBarRule.Tap` | MD-149, 75 |
| Look da barra: Default (subrow) · Titled sections; períodos Header · Tabs | ✓ | `FilterBarLooks`, `PeriodsLooks`; GS `Looks_HeaderSpansTheEraKeys_TabsAndTitledSections` | MD-134, 150, 641 |
| Sub-row com UM desenho (o do DC-82) | ✓ | comentário de `GalleryFilterBar` | MD-649 |
| Dados: só na sessão do visitante (nunca guardado; vive com a pilha) | ✓ | `MediaState.Filter`; `MediaServiceTests` | MD-447, 465 |
| Editor 1.2.9 › Gallery › Kinds order · Periods look | ✓ | rows gallery-kinds-order / periods-look | MD-128, 134 |

- **Peças:** `SubRowView`, `TsFilterPanel`, `TsField`, `TsSegmented` (não há `TsChip`).
- **Código:** `Framework/Media/Runtime/Page/` (`GalleryFilterBar`), `GalleryFilterRule`; `GalleryOrderRule` em `Framework/WallTime/Runtime/Rules/Gallery/` (MD-327).
- **Editor:** 1.2.9 › Gallery › Kinds order · Periods look · Filter bar look
- **Dados:** só na sessão do visitante
- **Settings:** —

![looks](screens/filtros-looks.jpg)

**Decidido 21 Dez:** o trilho dos pontos dos períodos: cinzento pálido do acento (print) ou bege `--ts-progress-track`, decidido no mesmo print final (Q5); o painel aberto é o vidro único do look, sem segunda superfície (Q1); a segunda linha do período fica fechada por omissão e junta-se um print com ela aberta (Q7); o ponto do período escolhido: um só token, decidido no print final (Q5); o Segmented compacto do Playful fica sem traço à mão (Q4).

**Por decidir:** nada.

### Notas

## 3. Linha do tempo
![maqueta](screens/timeline.jpg)

![Unity](unity/md-03.jpg)

- **Fica:** a mesma grelha, agrupada por períodos; cada período tem um cabeçalho com o ano, o nome e a contagem, e uma linha até ao fim (opção B, AT-226). O período em que a parede está fica aberto no topo e aceso com a face do acento, como as outras escolhas.
- **Comporta-se:** é a galeria normal com os itens por data e um separador por período. Escolher um período desliza até ele, se a opção «deslizar até ao período» estiver ligada (por omissão ligada; MD-703, AT-209); desligada, filtra. Sem datas, o item vai para o fim, numa faixa final «Undated». Sem 3 itens datados, a vista mostra «Coming soon».

| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Mesma grelha agrupada por períodos (paragens do eixo Years), um cabeçalho por período | ✓ | `MediaTimelineView`, `TimelineLanesRule`; TS `ThePeriods_AreTheSetsYearsStops_OneGrid`; print (3 colunas quadradas; a maqueta tem 4) | MD-703, 327, 600 |
| Cabeçalho = ano + nome + contagem + linha até ao fim | ✗ | `TsPeriodHead`: pílula com moldura própria, sem a linha; falta o fio no kit (gap M2) | AT-226, MD-692 |
| Período da parede aberto no topo e aceso (face do acento) | ✓ | `ScrollToLane(now)`, `ts-period--cta`; TS `…ClocksPeriodLitAtTheTop` | MD-703, 693 |
| Escolher período desliza até ele (opção ligada); desligada = filtra | ✓ | `ScrollToPeriodOn`; TS `ARealTap_OnAPeriodInTheFilters…`, `ScrollToPeriodOff_…` | MD-703, AT-209 |
| Rolar escreve o relógio da parede; o relógio move a vista; o sweep pára | ✓ | `TimelineClockRule`; TS `ARealDrag_…`, `TheTimeControlMovingTheClock…`, `ARunningSweep_…` | MD-07, 600 |
| Sem datas, o item vai para o fim | ✗ | `TimelineLanesRuleTests.AnUndatedRecord_IsInNoLane` afirma o contrário: o registo desaparece (gap M1) | MD-449 |
| Sem 3 datados → «Coming soon» e separador escondido | ✓ | `ShowView`, `Soon`; `HasTimeline` | MD-19 |
| Editor 1.2.9 › Gallery (scroll-to-period) | ✓ | row gallery-scroll-to-period | MD-703 |
| Dados `when` (TimeTag) | ✓ | `MediaWhenRule`; os 6 registos de teste da LivingRoom não têm `when`: dar datas a alguns rascunhos (Castelo ou LivingRoom) antes dos prints, como as faixas do md-11 | MD-348 |
| Cabeçalho do cartão aberto de uma faixa (About) | n/a | é do tipo «lanes», não da vista por períodos | MD-635 |

- **Peças:** `TsPeriodHead`, `TsMediaGrid`.
- **Código:** `Framework/Media/Runtime/Page/` (`MediaTimelineView`), `TimelineLanesRule`, `TimelineClockRule`.
- **Editor:** 1.2.9 › Gallery
- **Dados:** `when` do registo
- **Settings:** —

**Decidido 21 Dez:** o ano da parede usa a face do acento, não o halo dourado (Q3). M1 e M2 ficam por fazer (✗ acima): fim da lista para os sem data, e o fio no `TsPeriodHead` do kit, nunca na página.

**Por decidir:** nada.

### Notas

## 4. Galeria com a parede à vista
![maqueta](screens/md-02-gallery-wall.jpg)

![Unity](unity/md-04.jpg)

- **Fica:** a mesma galeria num painel por cima da parede, com os pontos dourados dos itens nos azulejos e nos mosaicos.
- **Comporta-se:** puxar a pega mostra mais; a doca não tem altura fixa e assenta num ímã. O contador «● N on the wall» só existe na fita (§5), não na doca alta. 6 pt entre a pega e a linha de botões.

| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Mesma galeria num painel (doca) por cima da parede | ✓ | `MediaGalleryPage.PlaceIn(TsSheet)`; GS `TheCardsDisc_PutsTheSamePage_InTheDock` | MD-107, 226 |
| Pontos dourados dos itens nos azulejos e no mosaico | ✓ | print | MD-640 |
| «● N» conta só o que o filtro deixa ver, mostrado só na fita | ~ | `OnWall(records)` sobre a lista filtrada; a doca alta mostra «All · 13» sem «● N»; a maqueta md-02 ainda o tem (a refazer) | MD-702, 699 |
| Puxar a pega mostra mais; doca sem altura fixa, com ímã | ✓ | `TsSheet`; DS `ASlowDrag_RestsWhereTheFingerLeftIt`, `TheHandleTap_TogglesTheBlocksHeightAndHalf` | MD-248, 400, 450 |
| 6 pt entre a pega e a linha de botões | ? | `.ts-sheet__gap` (`--ts-dock-head-gap`); DS `TheThinHead_Measures`, `ADrag_2PtAboveTheRow_MovesTheDock_NotAButton`; valor do token não conferido | MD-650, 264 |
| Pega visível (traço no topo do painel) | ~ | `TsGrabber` existe; no print pequeno md-04 não se vê | md-02 |
| Mosaicos na doca: só a marca do tipo; mosaico grande 2×2 a 3 colunas | ✓ | `GalleryTileRule.MarkOnly(inDock)`; `InTheDock_AtThreeColumns_TheBigTileIsTwoByTwo` | MD-451, 678 |
| Linha de filtros dentro da doca (Field em `Dock.FilterRow`) | ✓ | `Seat()` | MD-264, 401 |
| Desvanecer da fila cortada na doca | ✓ | `FadeGrid` Mask.Cut | MD-700 |
| Editor 1.2.9 › Breakpoints · 4.3 | ✓ | row gallery-world-breaks; `CardDockRows` | MD-464 |
| Dados `card.json › dock.height_cm` | ✓ | `CardConfigData`, `CardDockDataTests` | MD-418 |

- **Peças:** `TsSheet`, `TsMediaGrid`, `TsGrabber`.
- **Código:** `Framework/Media/Runtime/Page/`, `GridScaleRule`
- **Editor:** 1.2.9 › Breakpoints · 4.3
- **Dados:** `card.json › dock.height_cm`
- **Settings:** —

**Decidido 21 Dez:** o «● N» fica só na fita; sai do §4 e da maqueta (Q2). A pega vê-se no print grande; se faltar, o kit `TsSheet` ganha-a (Q8). Sem «Roomy» na cabeça da doca (Q6).

**Por decidir:** nada.

### Notas

## 5. Galeria com o painel baixo
![maqueta](screens/md-28-dock-shrink.jpg)

![Unity](unity/md-05.jpg)

- **Fica:** quando há pouca altura, a grelha vira uma fita que cabe numa linha, com «N media · ● N on the wall» e o botão de filtros.
- **Comporta-se:** 400 pt ou mais: 3 colunas · 280 a 400 pt: 4 colunas · menos de 280 pt, ou deitado: fita (MD-248/280/700). A pinça do visitante ganha sempre. Tocar no botão da fita sobe a doca com o painel de filtros aberto.

| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| 400 pt ou mais: 3 colunas; 280–400: 4 colunas; menos de 280 ou deitado: fita numa linha | ✓ | `GridScaleRule` + testes; GS `TheDock_ScalesWithItsHeight_ByARealHandleDrag_AndSideways` | MD-248, 268, 280, 463 |
| Fita: «N media · ● N on the wall» + botão de filtros (sliders) | ✓ | `StripHead`, `StripFilter`; print | MD-388, 637, 702 |
| Tocar no botão da fita sobe a doca com o painel aberto | ✓ | `OpenFromStrip`; GS `TheStripsButton_RaisesTheDock_WithThePanelOpen` | MD-248 |
| A pinça do visitante ganha sempre (só fica o ponto fita) | ✓ | `GridScaleRule`; GS `APinch_InTheDock_KeepsItsColumns_LowIsStillTheStrip` | MD-280 |
| A doca pousa onde a fita cabe (ímã), sem vidro por baixo | ✓ | `StripMagnet`, `Dock.Motion.Magnet` | MD-700 |
| Fita: a pré-visualização de vídeo mexe como a grelha | ✓ | `StartMotions` na fita | MD-698 |
| Mosaico da fita (`--ts-media-strip-tile`), pontos dourados | ✓ | `StripTileToken`; print | md-28 |
| Editor 1.2.9 › Breakpoints | ✓ | como o §4 | MD-464 |
| Dados | ✓ | nada novo | — |

- **Peças:** `TsMediaGrid`.
- **Código:** `GridScaleRule`, `GridDensityRule`
- **Editor:** 1.2.9 › Breakpoints
- **Dados:** nada novo
- **Settings:** —

**Decidido 21 Dez:** nada novo.

**Por decidir:** nada.

### Notas

## 6. Página do item: base e aspeto
![maqueta](screens/item-aspeto.jpg)

![Unity](unity/md-06.jpg)

- **Fica:** **esta é a forma de todas as páginas de item** (§7 a §14). Barra de topo, vidro e comandos são os da tab App §1, §4 e §5. Cabeça · peça na moldura · comandos em dois andares (a barra de comandos ocupa a largura toda do painel) · painel de texto · barra de itens.
- **Comporta-se:** a mesma página para os 6 tipos de registo (foto, vídeo, áudio, 3D, 360, animação); «Então e agora» é uma foto com a segunda imagem (MD-247, 475). Passar de item não sai da página; cada um guarda o ponto, o scroll e o tempo, só na sessão. Os tempos só se mostram ao arrastar (MD-586). Ao sair com som a tocar, o Mini guarda o som e volta ao mesmo ponto.

| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Uma só página para os 6 tipos (picture · video · audio · model · panorama · animation; then&now é picture com `now`) | ✓ | `MediaItemPage` + `KindCommandsRule`; prints md-06..12; `MediaKindsRule.ThenNow` | MD-247, 475 |
| Cabeça: ✕ · nome · ⊞ (on the wall) · ‹; discos M (44 pt) | ✓ | `view.Bar.SetDiscs("m")`; print | MD-577, 569 |
| Sob o título: caminho «Home › lugar › Media» a partir do 3.º nível; tipo · data só na 1.ª linha do painel | ✓ | `MediaItemPage.ShowLines()` deixa o subtítulo da barra vazio e põe tipo · data só no painel; o caminho vem do router (`PathCrumbFitRule.ShownFrom = 3`); md-06 e md-13 mostram «Home › Ribeira Palace › Media» (B1) | MD-567, 554, 572 |
| Peça na moldura `TsMediaFrame`, nunca mais achatada que 2:1, altura máxima `--ts-media-stage-tallest` | ✓ | `ItemFrameRule`, `ItemFrameRuleTests`; print (foto larga enche, alta usa a altura) | MD-614, 616 |
| Comandos em dois andares (andar do tipo + barra base de «slots») | ✓ | `TsCommandRows`, `KindCommandsRule`, `KindCommandsRuleTests` | MD-475, 230, 524 |
| Barra de comandos à largura toda do painel (`TsCommandRows.Fill`) | ✓ | `MediaItemPage.cs:104`; print: pílula larga; a foto tem 1 só botão (◉) e fica quase vazia | dev 21 Dez |
| Slots base: Animate · Compose · On the wall (CTA dourado) · Full / Step in (360), com ícones animados | ✓ | `CommonSlotsRule`, `button.Animate(…)`; GS IP `Full_ShowsItsCommands…`; só prova estática | MD-341, 475, 626 |
| Painel de texto: cabeça fina com pega e ⌄; título, texto, crédito, About, «On its tiles», «In this picture · N» | ✓ | `MediaItemPanel`; IP `AnItemsAboutBlocks_ShowInItsPanel`; prints | MD-478..489, 579, 631 |
| «How we know ›» escondido até haver sobreposição | ✓ | `MediaItemPanel` | MD-690 |
| Barra de itens `TsItemBar` (miniaturas, «n of N»); deslizar abre o seguinte | ✓ | IP `ASwipeOnTheItemBar_OpensTheNextItem_AndBackGoesOnePageBack` | MD-475, 520 |
| Passar de item não sai da página; cada item guarda ponto, scroll e tempo (só sessão) | ✓ | `MediaItemState`, `MediaItemState.Copy`; IP acima | MD-528, 516, 111 |
| O visitante volta a encontrar velocidade, legendas e ecrã ou parede como deixou, entre visitas | ✗ | não existe registo de escolhas: `AppMediaHost` só guarda `place.last` na sessão (`AppMediaHost.cs:307-333`); é o gap M1, dono = Settings | MD-651..654, 670 |
| Mini-reprodutor ao sair com som; sobe e volta ao mesmo ponto | ✓ | IT `LeavingWhilePlaying_TheMiniHoldsTheSound_AndUpBringsThePageBackAtTheSamePoint` | MD-590, 569 |
| Ecrã inteiro: comandos escondem-se e um toque traz de volta; ⌃ | ✓ | `FullViewRule`; IP `Full_ShowsItsCommands_HidesThem_AndATouchBringsThemBack` | MD-595, 523 |
| Palavras do item num ficheiro próprio | ✓ | `Media/Runtime/Words/Media.words.json` (90 chaves `md_*`) | MD-584 |
| Editor 1.2.9 › Item page: Leaving · 3D stage · Point label · Full controls · Captions · Speeds · Invitations | ✓ | `MediaKitRows` + `EditorIndex.json`: Invitations (App e parede), Captions at start e Speeds também na parede; ET `MediaKitRowsTests.Invitations_AndTheWallsCaptionsAndSpeeds_WriteOnlyTheirField_ResetInherits` (B1). Fica de fora: 1.2 Buttons › Labels «When they fit» (MD-585, kit) e 1.2.6 › Item page por conferir | MD-591, 614 |
| Dados `places/<id>.json › media` (`MediaRecord`) | ~ | `PlaceMediaSetDataTests`, `MediaRecordDataTests`; não existe `media/<id>.json` | MD-109 |
| Peças `TsPanelBar` (via `PageView.Bar`), `TsMediaFrame`, `TsCommandRows`, `TsPanel("glass")`, `TsItemBar` | ~ | `MediaItemPage`; o nome antigo era `TsTopBar` | MD-570 |
| Código `Framework/Media/Runtime/Page/` (`MediaItemPage` 798 linhas, `MediaItemPanel` 541) | ✓ | ficheiros existem; `MediaItemPage.cs` é grande: a ver na revisão de saúde do código; juntar `ElementMediaRule.FrameAspect` do Cartão com `ItemFrameRule` (mesma regra) | — |
| Look: vidro único, sem cor nem alfa próprios na Média | ✓ | prints nos 4 looks; `KitUseGuardTests` (Media) | dev 21 Dez |
| Tempos só ao arrastar (sem «0:12 / 0:55» sempre à vista) | ✓ | print md-07 sem tempo; `TimeBar` mostra ao tocar | MD-586 |

- **Peças:** `TsPanelBar`, `TsMediaFrame`, `TsCommandRows`, `TsPanel`, `TsItemBar`, `TsMini`.
- **Código:** `Framework/Media/Runtime/Page/` (`MediaItemPage`, `MediaItemPanel`), `ItemFrameRule`, `KindCommandsRule`, `CommonSlotsRule`, `FullViewRule`.
- **Editor:** 1.2.9 › Item page · 1.2.6 › Item page
- **Dados:** `places/<id>.json › media`
- **Settings:** velocidade, legendas, ecrã ou parede e rodar com o telemóvel: chaves `visitor.view.*` do registo único de escolhas (Settings), a página lê «valor do visitante ?? omissão da app»; por registar (M1).

**Decidido 21 Dez:** a barra de comandos ocupa a largura toda, mesmo só com 1 botão (Q2). Barra de topo: o caminho aparece a partir do 3.º nível, contando desde «Home» (Q1); tipo · data só no painel. **Bloco do item** (esqueleto de todas as páginas de item): um só painel de vidro com o palco e os comandos, sem painel intermédio (um contentor que só arruma não pinta nada); a barra dos comandos do item afundada; os botões com o vidro normal; escolhida a **a1** (folha `b1_options_a`, 21 Dez): sem painel à volta dos comandos, o andar do item afundado, os botões base no vidro. Botões sem etiqueta (regra do kit, `_app-tab.md`). As escolhas do visitante pertencem ao dono global das definições, a Média só lê e escreve chaves (M1). Tempos só ao arrastar (MD-586).

**Por decidir:** nada.

### Notas

## 7. Vídeo
![maqueta](screens/md-03-item-video.jpg)

![Unity](unity/md-07.jpg)

- **Fica:** linha de capítulos por baixo da imagem; comandos: velocidade, recuar 10, tocar, avançar 10, CC.
- **Comporta-se:** o nome do capítulo aparece 1 s. As legendas começam ligadas. Ao voltar a um vídeo deixado a meio, pergunta «Continue / From the start» se passaram mais de 5 s e falta mais de 5 % (MD-662); capa no segundo 0:05 por omissão (MD-659); «Começa em» por item (MD-661).

| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Linha de capítulos (segmentos) por baixo da imagem, nomes numerados «1 The river» | ✓ | `SegmentBarRule` + `SegmentBarRuleTests`; IT `ATapOnASegment_SeeksToItsChapter`; print | MD-557, 561 |
| Comandos: velocidade «1x», ↺10, ▶/❚❚, ↻10, CC (+ ✓ quando ligado) | ✓ | `KindCommandsRule`; IT `Video_PlusAndMinusTenMoveTheTime_OneXStepsTheSpeed_AndCCTogglesTheCaption`; forma Checked em `ButtonStateRule.FormChecked` | MD-587, 594, 607, 475 |
| Legenda sobre a imagem com CC; ligadas por omissão | ✓ | `item.captions`; IT acima | MD-591 |
| O nome do capítulo aparece como título do painel, com o número, enquanto toca | ✓ | IT `AChaptersName_ShowsAsThePanelsTitle_WithItsNumber_WhileItPlays` (B1); a duração de 1 s não é medida | §7 |
| Painel: «Video · today · 0:55», «CHAPTER 2 OF 4», título, texto | ✓ | print; «today» vem de `MediaWhenRule.HeadDate`, a confirmar | MD-554, 561 |
| Ao voltar a um vídeo, áudio, animação ou visita 3D/360 deixados a meio: cartão de vidro sobre a média, nada toca até escolher «Continue» (principal) / «From the start» (tonal); só se parou depois de 5 s (ou 5 %) e antes de 95 %; acima de 95 % começa do início; posição por item na fatia `media` (`ts.media.resume.<id>`), limpa por «New visitor»; omissão da app em 1.2.12 › Item page › Ask to continue (Ask · Always go on · Always from the start) | ✗ | sem palavras em `Media.words.json`; só `MediaItemState.At` na sessão (M2) | MD-662, 646, 670 |
| Capa por tipo: vídeo/animação = um momento (omissão 0:05) ou uma imagem; 3D/360 = a vista de entrada ou uma imagem; `preview` ganha `cover_at` (s); Editor 5.1 › Cover | ✗ | `MediaPreview` só tem `image, from, to` (M2) | MD-659, 670 |
| «Começa em»: vídeo/animação/áudio = início · a capa · um momento (`start_at`); 3D/360 = a vista de entrada | ✗ | sem campo; Editor 5.1 › Starts at não existe (M2) | MD-661 |
| Pré-visualização na galeria: vídeo/animação de–até 3–6 s sem som; 3D/360 volta lenta por omissão, ou um caminho de vistas (`preview.path[]`, «+ Add this view») ou uma imagem | ~ | `MediaPreview.from/to`, `VideoPreviewPool`; Editor «Preview» ✓; o caminho de vistas (`preview.path[]`) não existe | MD-660, 698 |
| Vídeo flutuante ao sair (opção, desligada por omissão) | ✓ | `FloatingVideo`, `item.leaving` | MD-593 |
| Editor 5.1 › Chapters · Transcript · Preview | ~ | `MediaRecordRows`; faltam Cover e Starts at; o caminho de pré-visualização (MD-660) não existe | MD-659..661 |
| Dados `chapters`, `preview` | ✓ | `MediaChapter {at, name, part}`, `MediaPreview` | — |
| Peças `TsTransport`, `TsCommandRows` | ✓ | `VideoPiece`, `ItemPlayback` | — |
| Código `SegmentBarRule`, `ChapterRule` | ✓ | ficheiros + testes | — |

- **Peças:** `TsTransport`, `TsCommandRows`, `TsProgress` (forma do tempo, com os capítulos).
- **Código:** `Framework/Media/Runtime/Page/Pieces/` (`VideoPiece`), `SegmentBarRule`, `ChapterRule`
- **Editor:** 5.1 › Chapters · Transcript · Preview · (a fazer) Cover · Starts at
- **Dados:** `chapters`, `preview`
- **Settings:** velocidade e legendas do visitante (`visitor.view.*`); posição por item para «Continue?» na fatia `media` (`ts.media.resume.<id>`), limpa por «New visitor» (MD-662).

**Decidido 21 Dez:** nada novo; M2 (continuar, capa, começa em) fica por fazer.

**Decidido 21 Dez:** entre o vídeo e a barra de comandos não há espaço por omissão; o espaço só aparece quando o autor ou o visitante liga as etiquetas dos capítulos (folha `b1_options_a`, a1).

**Visto no print 21 Dez (a corrigir):** Falta o cartão «Make it yours» da maqueta (visto no print 21 Dez) → B1.

**Por decidir:** nada.

### Notas

## 8. Áudio
![maqueta](screens/md-04-item-audio.jpg)

![Unity](unity/md-08.jpg)

- **Fica:** a mesma página do vídeo; a imagem é o efeito de ondas, uma foto, um carrossel ou um vídeo.
- **Comporta-se:** o botão chama-se «Words», não «CC». A frase lida fica acesa no painel, que a segue quando passa a dobra. Tocar numa linha da transcrição salta lá. Reduzir movimento deixa o efeito parado.

| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Mesma página do vídeo; imagem = efeito de ondas · foto · carrossel · vídeo | ✓ | `AudioPictureRule` + testes; `AudioPiece` (`TsIllustration` anéis + `TsVoiceWave`); print | MD-558, 562, 593 |
| Botão «Words» (não «CC»); a frase lida fica acesa no painel | ✓ | `KindCommandsRule.Words`; IT `Audio_ATapOnATranscriptLine_SeeksThere_AndThatLineLights`; `TsReadAlong` | MD-591, 596 |
| Toque numa linha da transcrição salta lá | ✓ | IT acima | MD-596 |
| O painel segue a linha acesa quando passa a dobra; a transcrição mostra até à acesa | ✓ | `MediaItemPanel` (`LitLine`); `TimeRowsTests` | MD-596 |
| Em repouso a 1.ª linha do painel mostra o texto inteiro | ✓ | IT `Audio_AtRest_ThePanelsFirstLineShowsWhole` | — |
| Carrossel muda com o capítulo; sem capítulos divide por igual | ✓ | `AudioPictureRuleTests` | MD-562 |
| Velocidades «Narration · Wide · Off» (`item.speeds`) | ✓ | `AudioSpeedRule` (via `CardAudio`), linha `item-speeds` | MD-587, 591 |
| Reduzir movimento = efeito parado | ✓ | `AudioPictureRule` | MD-558 |
| Editor 5.1 › Image of the audio · Transcript | ✓ | `MediaRecordRows` image-of-the-audio, transcript | MD-558 |
| Dados: registo do áudio | ✓ | `MediaRecord.audio_picture`, `transcript`, `transcript_by_language` | — |
| Peças `TsTransport`, `TsReadAlong`, `TsVoiceWave` | ✓ | idem | — |
| Retomar / «Continue?» | ✗ | como o §7 (M2) | MD-646, 662 |

- **Peças:** `TsTransport`, `TsReadAlong`, `TsVoiceWave`, `TsIllustration`.
- **Código:** `Framework/Media/Runtime/Page/Pieces/` (`AudioPiece`), `AudioPictureRule`, `AudioSpeedRule`
- **Editor:** 5.1 › Image of the audio · Transcript
- **Dados:** registo do áudio (`audio_picture`, `transcript`)
- **Settings:** velocidade e «Words» do visitante (`visitor.view.*`).

**Decidido 21 Dez:** nada novo.

**Por decidir:** nada.

### Notas

## 9. 3D
![maqueta](screens/md-05-item-3d.jpg)

![Unity](unity/md-09.jpg)

- **Fica:** modelo num palco 4:3 com vidro ver-através ou sólido; «Parts · 4» e «Tour · 4» na linha de cima; «Drag to turn» como botão de vidro.
- **Comporta-se:** um dedo roda, dois aproximam, a roda do rato faz zoom, toque duplo = vista de entrada. Cada parte tem um disco com número e cor; a lista no painel usa os mesmos (MD-663). A visita guiada percorre os passos com as palavras do painel e acaba.

| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Modelo num palco 4:3 (`--md-model-aspect`), vidro ver-através ou sólido (`item.stage_3d`) | ✓ | `ModelPiece`; IV `ADragTurnsTheModel…`; print | MD-614 |
| «Drag to turn» = botão de vidro com glifo `turn3d` (só glifo em Full) | ✓ | `ModelPiece.Hint` (`md_drag_to_turn`); print (`TsDemoHand` não é usado na página do item) | MD-614 |
| Linha de cima «Parts · 4» «Tour · 4» (botões com forma ligada) | ✓ | `KindCommandsRule.Parts/Tour`; `PartsKey/TourKey` `FormChecked`; print | MD-614, 607 |
| Um dedo roda, dois aproximam, roda do rato faz zoom, toque duplo = vista de entrada | ✓ | IV `ADragTurnsTheModel_NeverTheItem_TheWheelZooms_ADoubleTapIsTheEntryView`; `TurntableRule` | MD-14, 611 |
| Cada parte = disco com número e cor; a lista no painel usa os mesmos | ✓ | `PartsOverlayRule` + testes; IV `Parts_PaintsAndNamesEveryPart_ATapOnOneChoosesIt_ThePanelSaysIt`; print | MD-612, 647, 663 |
| Cor do ponto: a cor de categoria do seu número (paleta global B, sem escolha por ponto, decidido 21 Dez) | ✓ | `SurfaceRule.Category(n)` + `TsPointMarker` (`--category-N`); a parte escolhida do 3D pinta-se suave (`ModelPiece.PointTint`, `--ts-surf-category-tint`); IP `APoint_OpensItsRowAndSelectsIt…`; md-09, md-13 (B1) | MD-663 |
| Lista dos pontos fechada; tocar abre a secção e seleciona o ponto | ✓ | `PointOpenRule` + `PointOpenRuleTests`; IV `ThreeD_ItsPoints_AreMarkersOnTheModel_ATapRaisesItsEntry`; md-09 lista fechada (B1) | MD-618 |
| Visita (Tour): passos com as palavras do painel, acaba | ✓ | IV `Tour_StepsThroughItsStops_WithThePanelsWords_AndEnds`; `ModelTourRule` | MD-14, 495 |
| Retomar a visita guiada deixada a meio | ✗ | sem estado de visita guardado (M2) | MD-646, 662, 670 |
| Pontos do modelo (`at`/`part`) = `TsPointMarker` no palco, escondidos atrás do modelo; toque = `PointTapRule` | ✓ | IV `ThreeD_ItsPoints_AreMarkersOnTheModel_ATapRaisesItsEntry` | MD-619 |
| A luz do palco roda com quem olha | ✓ | `IPreviewParts.ViewerLight`; print | MD-615 |
| Linha base: Animate · Compose · On the wall · Full | ✓ | print | MD-341 |
| Convites no painel («On its tiles», «Make it yours» no fim) e `item.invitations` | ✓ | `InviteBlocksRule` + testes; linha Invitations no Editor; md-07 e md-09 mostram «Make it yours» no fim (B1) | MD-L2 |
| Editor 5.1 › 3D model (Entry view · Parts · Tour) · 1.2.9 › 3D stage | ✓ | `MediaModelPanoramaRows`; `item-3d-stage` | — |
| Dados `model` | ✓ | `MediaModel {entry_view, size_m, stands, parts, points, tour}` | — |
| Realce de partes com a moldura de câmara na cor da parte | ~ | `TsShowFrame` existe (`PicturePiece`); no 3D só discos, tinta e fantasma (`PartsOverlayRule`) | MD-667, 671 |
| Modo de realce por item (points_look): substituído pelo realce único decidido (21 Dez, §13): cor por número, linha azul + brilho branco, moldura dourada, parte 3D pintada suave; sem modo por item | ✓ | `TsPointLayer` (kit) + `TsPointMarker`; `PartsOverlayRule` (tinta); U-MD-B1-FIX | MD-647, 665 |

- **Peças:** `TsPointLayer` (os pontos com o escolhido), `TsCommandRows`.
- **Código:** `Framework/Media/Runtime/Page/Pieces/` (`ModelPiece`), `PartsOverlayRule`, `ModelTourRule`, `TurntableRule` (uma só sensibilidade do arrasto: `ModelTurntableBlockView.DegreesPerPixel` e `ModelPiece.DegreesPerUnit` apontam para `TurntableRule.DegreesPerPoint` = 0,3)
- **Editor:** 5.1 › 3D model (Entry view · Parts · Tour) · 1.2.9 › 3D stage
- **Dados:** `model`
- **Settings:** posição da visita guiada (`ts.media.resume.<id>`).

**Decidido 21 Dez:** a lista dos pontos fica fechada; tocar num ponto (no modelo ou na lista) abre a secção desse ponto e seleciona-o no modelo (Q5). No fim do painel, o cartão «Make it yours» (só no fim). Realce dos pontos: ver §13 (folha de opções).

**Visto no print 21 Dez (a corrigir):** Faltam o título «The Ribeira Palace» e o cartão «Make it yours»; a lista aparece sem Parts (Q5) → B1.

**Por decidir:** nada.

### Notas

## 10. 360°
![maqueta](screens/md-06-item-360.jpg)

![Unity](unity/md-10.jpg)

- **Fica:** janela com a sala, nunca preta; «Turn with the phone»; etiquetas para as salas ao lado; mini-planta em baixo à esquerda com a bússola e o cone do olhar.
- **Comporta-se:** arrastar olha, pinça é o campo de visão, toque duplo volta à vista de entrada. «Step in» passa a ecrã inteiro. Decidido e por fazer: o botão «Plan» é o primeiro da linha, começa ligado, fica lembrado, e abre a planta pequena com a sala e a direção do olhar (MD-642, 655 a 657); sem planta o botão não aparece. O tour também se retoma onde ficou.

| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Janela sobre o vidro do palco (`--md-pano-aspect`), nunca preta | ✓ | `PanoramaPiece`; print | MD-616 |
| Arrastar olha, pinça = campo de visão, toque duplo = vista de entrada | ✓ | IV `ThreeSixty_InAWindow_ADragLooksAround…` | MD-616 |
| «Turn with the phone» (botão com rótulo; ligado ✓) + giroscópio | ✓ | `TurnKey` `FormChecked`; IV `TurnWithThePhone_ASimulatedSensorTurnsTheView_StepInIsFull`; `PanoramaGyroRule`; print: pílula larga com o botão à esquerda | MD-616, 607 |
| Etiquetas para as salas ao lado («Chapel ›») | ✓ | `MediaLink`; IV `ThreeSixty_APointRaisesItsText_ThePathPointGoesToItsView`; print | MD-14, 619 |
| Pontos do 360 com número (miniaturas recortadas na direção) | ✓ | `MediaPointRule`; print | MD-619 |
| «Step in» passa a ecrã inteiro | ✓ | `CommonSlotsRule.StepIn`; IV acima | §10 |
| Botão «Plan» (1.º da linha, Selecionado por omissão, lembrado); sem planta o botão não aparece | ✗ | não há `md_plan`; o canto mostra `TsMiniPlan` sempre (M3a, depende de M1) | MD-642, 655 |
| Mini-planta em baixo à esquerda: bússola + cone | ✓ | `TsMiniPlan`, `PanoramaPlanRule.Cone`; `MiniPlanViewTests`; print | MD-617 |
| Planta do autor (`media.plans[] {id, name, image, order}` no lugar, `panorama.on_plan {plan, x, y}`): o vidro em baixo à esquerda mostra a planta com os pontos das vistas e o cone; chips de piso só com 2 ou mais plantas; uma divisão, ala ou praça (4 esquinas) são plantas; uma só vista = bússola; tocar abre a planta grande com nomes; tocar num ponto vai para a vista; escondida no Full | ✗ | nenhum `plans`/`on_plan` nos dados (M3b) | MD-656, 657, 644 |
| Grupos e ordem de vistas («UPPER FLOOR · 1 OF 5»), norte | ✓ | `PanoramaGroupRule` + testes; `MediaModelPanoramaRows` (name, group, order, north); print | MD-14, 495 |
| O tour também se retoma onde ficou | ✗ | M2 | MD-646, 670 |
| `start_heading` sai do bloco e vai para o registo | ✓ | `MediaRecordsMove`; `MediaRecordsMovePanoramaTests` | MD-620 |
| Print com a planta aberta | ✗ | só depois da planta (M3) | §10 |
| Editor 5.1 › 360 view (Name · Group · Order · North) | ✓ | linhas ViewName/Group/Order/North/PanoEntry | — |
| Dados `panorama` | ✓ | `MediaPanorama`; falta `on_plan` | — |

- **Peças:** `TsPointMarker`, `TsMiniPlan`, `TsIconButton`, `TsCommandRows`.
- **Código:** `Framework/Media/Runtime/Page/Pieces/` (`PanoramaPiece`), `PanoramaGroupRule`, `PanoramaPlanRule`, `PanoramaGyroRule`
- **Editor:** 5.1 › 360 view (Name · Group · Order · North) · (a fazer) On plan
- **Dados:** `panorama`; (a fazer) `media.plans[]` e `panorama.on_plan`
- **Settings:** «Plan» ligado e «rodar com o telemóvel» (`visitor.view.*`); posição do tour (`ts.media.resume.<id>`).

**Decidido 21 Dez:** nada novo; a planta fica em duas fatias: botão + estado lembrado (depende de M1), depois dados + planta.

**Por decidir:** nada.

### Notas

## 11. Então e agora
![maqueta](screens/md-07-item-then-now.jpg)

![Unity](unity/md-11.jpg)

- **Fica:** duas imagens com o ano de cada lado; Slide ‖ Fade.
- **Comporta-se:** arrastar a pega compara. Na parede, deita-se por cima dos azulejos (§14). Um só deslizador serve a página do item e o cartão.

| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Duas imagens com o ano de cada lado («1750» · «Today») | ✓ | `ThenNowPiece` (`TsCompare`); print | MD-110 |
| Slide ‖ Fade (`TsSegmented`) | ✓ | `SlideFade`; `ThenNowRule` | MD-110, 581 |
| Arrastar a pega compara | ✓ | IP `ThenAndNow_HasNoEye_AndADragMovesTheLine` (B1) | MD-110 |
| Sem olho «ver através» na linha do antes e agora (Q3) | ✓ | `KindCommandsRule` = `[slide_fade]`; `KindCommandsRuleTests`; IP `ThenAndNow_HasNoEye…`; md-11 (B1) | MD-230 |
| Na parede, deita-se por cima dos azulejos | n/a | é do §14 (bloco C) | MD-15, 575 |
| Um só deslizador entre a página do item e o cartão | ✓ | `ThenNowRule` | MD-581 |
| Editor 5.1 › Now (then & now) | ✓ | `MediaRecordRows` P + «now» | MD-110 |
| Dados: registo com as duas imagens (`then_now.now`) | ✓ | `MediaThenNow {now, …}` | — |
| Ícone «antes e agora» na barra de itens sai minúsculo (glifo de dados) | ~ | por corrigir no kit (U-MD6b parte 2) | MD-577 |
| Prova própria do then&now em teste | ✓ | IP `ThenAndNow_HasNoEye_AndADragMovesTheLine` (B1) | M6 |

- **Peças:** `TsCompare`, `TsSegmented`.
- **Código:** `Framework/Media/Runtime/Page/Pieces/` (`ThenNowPiece`), `ThenNowRule`
- **Editor:** 5.1 › Now (then & now)
- **Dados:** `then_now.now` no registo
- **Settings:** —

**Decidido 21 Dez:** sem o olho («ver através») (Q3).

**Visto no print 21 Dez (a corrigir):** Erro: o painel mostra o texto da foto («The royal procession crosses the square») em vez do seu («The palace stood where the square opens today») → B1.

**Por decidir:** nada.

### Notas

## 12. Animação
![maqueta](screens/md-08-item-animation.jpg)

![Unity](unity/md-12.jpg)

- **Fica:** a animação toca por cima da mesma imagem; só muda a linha de cima dos comandos (barra de tempo + «Style»).
- **Comporta-se:** tocar em Animate arranca a primeira e desliza o painel até «Watch it come alive · N» (MD-139/153). As luzes e a cor da família Animate ficam para o bloco D (Animate): hoje a imagem fica parada.

| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| A animação toca por cima da mesma imagem; só muda a linha de cima: barra de tempo + «Style» | ✓ | `AnimationOverlay`, `AnimationViewRule`; print (▶ + «0:09 / 0:20» + Style); sem pintor o quadro fica parado | MD-116, 139, 588 |
| Tocar em Animate arranca a 1.ª e desliza o painel até «Watch it come alive · N» | ✓ | IT `Animate_PlaysTheFirstOverThePicture_SwapsTheKindRow_AndScrollsThePanelToTheList`; `animate.scrolls_to_list` | MD-139, 153, 560 |
| Lista de animações com ▶/❚❚, «Again», loops / «plays once · 1755» | ✓ | `TsListRow` Expanded/Progress; `AnimationViewRule` | MD-559, 589 |
| Luzes da animação (md-08) | ✗ | adiado: `Painter` sem pintor; bloco D | MD-588, 632 |
| Ícone Animate animado (6 imagens, 0,9 s) | ✓ | `button.Animate(IconOf(…))` | MD-626 |
| Selecionado ✓ no Animate | ✓ | `slot.Strong = AnimateSelected`, `FormChecked` | MD-607 |
| Cor da família `animate` (`--ts-family-animate`) e barra | ✗ | adiada ao bloco D: uma família nova precisa do token e das 6 variantes por modo (tema, contraste 3:1); amostrar do md-14 | MD-623, 632 |
| Editor 1.2.9 › Animate · 5.1 › Animation | ✓ | `animate-plays-first`, `animate-scrolls-to-list`, `animate-filter`, `animate-view`; `AnimateEditorRowsTests` | MD-560 |
| Dados `animation` | ✓ | `MediaAnimation {base, owner, preset, styles, loops}` | — |
| Peças `TsListRow`; ícone animado via `TsIconButton.Animate` (`TsAnimatedIcon` não é usado na Média) | ~ | `TsListRow` ✓ | MD-626 |

- **Peças:** `TsListRow`, `TsIconButton.Animate`, `TsTransport`.
- **Código:** `Framework/Media/Runtime/Page/` (`AnimationOverlay`), `AnimationViewRule`
- **Editor:** 1.2.9 › Animate · 5.1 › Animation
- **Dados:** `animation`
- **Settings:** —

**Decidido 21 Dez:** nada novo.

**Por decidir:**
- Q6 · Luzes da animação: bloco D (Animate). Recomendo manter lá.
- Q8 · Cor da família Animate e pontos no tempo do vídeo/animação (MD-415/437): bloco D. Recomendo manter lá.

### Notas

## 13. Foto, pontos e ligações
![maqueta](screens/md-16-points-links.jpg)

![Unity](unity/md-13.jpg)

- **Fica:** números na imagem iguais aos do texto; o ponto escolhido enche-se e abre a sua entrada no painel; o painel nomeia a ligação pelo nome do ponto, nunca por um id.
- **Comporta-se:** foto larga enche a moldura; foto alta usa a altura toda. A moldura do ponto tem a cor do ponto quando é o visitante que toca; dourada só quando o Guia mostra (MD-667, 671). Um ponto pode levar a outro item e voltar.

| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Números na imagem iguais aos do texto, na cor do número; lista fechada; tocar abre a linha e seleciona (vários abertos, realce no último) | ✓ | `TsPointMarker`, `PointOpenRule`; IP `APoint_OpensItsRowAndSelectsIt_SeveralStayOpen_TheHighlightOnTheLast_TheSameAgainCloses`; md-13 (B1) | MD-467, 664 |
| Foto larga enche a moldura; foto alta usa a altura toda | ✓ | `ItemFrameRule` | MD-614 |
| Moldura do ponto escolhido: sempre a moldura dourada do kit (decidido 21 Dez) | ✓ | `PicturePiece` sem tinta própria; IP `APoint_OpensItsRow…` confere `--ts-wall-mark`; md-13 (B1) | MD-667, 671 |
| Um ponto pode levar a outro item (`opens`) e voltar (backlink) | ✓ | `BacklinkRule`, `PointTapRule`; `MediaPointRuleTests` | MD-336, 489 |
| Ligação cujo destino não existe: nomeia pelo nome do ponto, nunca um id; CTA «See the palace's 11» | ✓ | IP `ComingSoon_NamesTheLinksPoint_NeverAnId_AndItsCtaLandsOnTheGalleryInTheCard`; `short_name` em `PlaceData` (também §23) | MD-523, 689, 605 |
| Regiões em todos os tipos: caixa na foto; caixa + `time` no vídeo e animação; sítio no 360; nós no 3D | ~ | `MediaPoint.rect/time/at/yaw/pitch`; `RegionRectRule`; caixa na foto ✓; sem prova da marca na barra nem do realce no vídeo | MD-664 |
| Cor do ponto pelo número (paleta global B); sem linha Colour no Editor (decidido 21 Dez); «Shown» por fazer | ~ | `SurfaceRule.Category`; a linha Shown não existe (M4) | MD-663, 664 |
| Realce por item (points_look) | ✓ | substituído pelo realce único (decidido 21 Dez): `TsPointLayer` | MD-665 |
| Etiqueta do ponto (1.2.9 › Point label) | ✓ | `item-point-label` | — |
| Editor 5.1 › Points & links (linhas empilhadas) | ~ | `MediaPointRows` (PointsRow, LinkedFromRow); `MediaPointsRowTests`, `MediaPointChecksTests`; por mostrar ao developer | MD-459 |
| Dados `points` | ✓ | `MediaPoint` | — |
| Peças `TsPointLayer` (números + moldura dourada + número ao lado da moldura, uma peça do kit para foto, 3D e 360), `TsPictureLink` (a entrada usa-o; `TsOpenRow` não é usado) | ✓ | `PicturePiece`, `ModelPiece`, `PanoramaPiece` só chamam a peça; `PointMarkerPlaceRuleTests`; U-MD-B1-FIX | MD-582 |
| Pontos no tempo (vídeo/animação) e evento de parte («parte 2» no Mini ou na página) | ✗ | ronda própria (U-MD7b) | MD-415, 437, 11 |

- **Peças:** `TsPointLayer` (com `TsPointMarker` e `TsShowFrame` por dentro), `TsPictureLink`.
- **Código:** `Framework/Media/Runtime/Rules/` (`PointTapRule`, `MediaPointRule`, `BacklinkRule`, `RegionRectRule`), `Page/Pieces/PicturePiece`
- **Editor:** 5.1 › Points & links · 1.2.9 › Point label · (a fazer) Shown (cor fixa pelo número e realce único: sem Colour nem Points look, decidido 21 Dez)
- **Dados:** `points` (`MediaPoint`); a cor vem do número (sem `color`); sem modo de realce por item (decidido 21 Dez)
- **Settings:** —

**Decidido 21 Dez:** a lista dos pontos fica fechada; tocar num ponto (na imagem ou na lista) abre a secção desse ponto e seleciona-o na imagem. No fim do painel, o cartão «Make it yours». Realce (substitui o modo por item, Q4; escolhido na folha `b1_options_b`, 21 Dez):
- **Cor por número:** cada ponto tem a cor de categoria do seu número (paleta global B, escolhida 21 Dez na folha `b1_palette`; `valores.md`); o mesmo número tem a mesma cor no ponto da imagem e na lista. Texto do número sempre branco.
- **Escolhido** (comentário no print de fecho da B1, 21 Dez, noite): o disco do número tem sempre aro branco, claro e escuro. Escolhido = uma 2.ª linha azul por fora do aro branco + brilho branco por trás da linha azul; igual nos 4 looks (azul também no Premium escuro, não o marfim do acento). Sem a placa do chevron.
- **Ao escolher um número:** a) aparece a moldura dourada; b) o número passa para o lado da moldura, para não tapar essa parte da imagem.
- **Moldura:** a moldura do ponto escolhido é sempre a moldura dourada suave da maqueta (cantos), a mesma peça do kit em todo o lado; nunca na cor do ponto.
- **3D (§9):** a parte escolhida pinta-se com a cor do ponto, transparente e suave, para se verem a textura e as peças por baixo; nunca cor cheia.
- **Lista:** abrir um número não muda margens nem espaços do texto, do título e do chevron; só se junta o realce à volta da linha escolhida. Podem estar vários abertos; o realce fica só no último tocado.

**Visto no print 21 Dez:** a ligação «3D · The palace in 3D» no cartão do ponto 2 está feita (B1; abaixo da meia altura do painel, aparece ao deslizar: `b1_sheet.jpg`, linha «o painel desliza»).

**Por decidir:** nada.

### Notas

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
