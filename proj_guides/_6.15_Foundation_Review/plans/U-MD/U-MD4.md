# U-MD4 · The gallery (Media page): grid, filter field + panel, periods, collapse, pinch, the grid that scales with the dock · L · engine now · skin after LY-MD
Shared rules + names: `_README.md` §1-§5. Gate: engine open; skin = LY-MD validated. Depends on U-MD1 (`MediaSet`, `MediaState`, `MediaService`, `CarouselRule`, `MediaKindsRule`), U-MD2 (`TsField` button mode, `TsSegmented` Compact, `SubRowView` well + period keys + inner line, `FadeEdgeRule`, `GestureMap`), U-MD3 (`PageView` Sheet page, `TsSheet` thin head + `HeightChanged`, `DockHeadRule`, `PagePlace`).

## Goal
- **One gallery page** (`MediaGalleryPage`) = the Media section's page in both places: head (U-MD3) · the filter row (Grid ‖ Timeline + the filter Field-button) · the grid (mixed, with the big tile). Every kind is the same grid filtered; Animations is only a filter.
- **One filter control:** the Field-button shows «number + what»; a tap opens the panel hanging under the row: the kinds rail (All first) · the When block (eras as keys, points as raised discs, a moment's second line) · the order.
- **Scroll collapses** the panel; **pinch** sets 1-4 columns in both places; in the dock the **grid scales with the dock's height** until the visitor pinches (MD-280); below 280 pt or landscape = layout C (one row + one filter button).
- Tapping a period filters the gallery and moves the wall's clock (`TimeState`).
- The Timeline view behind Grid ‖ Timeline is U-MD5; here the toggle and its rule (≥ 3 dated records).

**Done =**
- **Prints:** gallery on screen (All, a filter, the panel open, 1755 with its second line, scrolled/collapsed, pinched to 1 and 4); in the dock at 440 / 300 / < 280 pt and landscape (layout C + panel already open). Premium light phone portrait first; × 4 looks after LY-MD.
- **Editor:** 1.2.12 › Gallery rows in dark skin (default + 620 pt).
- **Fixtures** under Tests green in the copied XML.

## Decisions (verbatim, ticked)
- [x] MD-05 · Galeria com Mosaic ‖ Timeline; filtros Kind (≥ 2 tipos) + When; Timeline com ≥ 3 registos datados · rec. · → em parte substituída por MD-51, MD-168 («Grid»; a cabeça = Field-botão)
- [x] MD-51 · Cabeça da galeria = A, palavra «Grid»: tipos e ordem no botão de filtros; tocar um período filtra a galeria e move o relógio da parede; dourado = período da parede, azul = o escolhido · rec. · MD5 · → em parte substituída por MD-155, MD-184 (4 estados; Field-botão)
- [x] MD-75 · Pontos dos períodos com os tokens do iconButton (normal · Selecionado · CTA = período da parede · CTA + Selecionado); o chip ao lado mostra o filtro; tocar de novo volta a All · rec. · MD6 · → em parte substituída por MD-168, MD-185 (Field-botão; teclas elevadas)
- [x] MD-99 · Animações sem botão na cabeça da galeria: tipo «Animations» nos filtros + chip na Sub-row · rec. · MD7 · → em parte substituída por MD-129, MD-131 (sai a Sub-row; Animations é só um filtro)
- [x] MD-103 · Períodos = pontos (paragens) + intervalos (eras); com escolha, All fica a cinzento normal; o intervalo acende-se na linha; um ponto com destaque abre a barra interior (régua de zoom do Tempo) · rec. · MD7
- [x] MD-107 · Estrutura: uma página da Média (a secção do cartão = a galeria de tudo, grelha mista, Grid ‖ Timeline, filtros por tipo, períodos) + uma página do item comum aos 7 tipos (carrossel misto; só a linha do tipo muda); sai «uma página por tipo»; fotos, vídeos e áudios não são 3 páginas · Editor 1.2.8 + Media gallery, + Media page · código `Media/Runtime/Page/MediaGallery`, `MediaPage` · dados nada novo (o conjunto do lugar) · rec. · MD8
- [x] MD-115 · Animações: tipo nos filtros da galeria + botão normal da Sub-row, nunca na cabeça da galeria (palavras dele; MD-99 fica) · rec. · MD8 · → em parte substituída por MD-129 (sem botão da Sub-row)
- [x] MD-120 · Períodos V1: as eras numa linha de cabeçalho mais escura (a escolhida azul cheio, acesa na linha) + os pontos por baixo; ponto com barra interior = chevron ao lado do ano; aberta = no estilo da Sub-row (linha azul em cima, entalhe, fundo branco, ⌃ à direita); V2 separadores e V3 chavetas = opções · Editor 1.2.12 › Gallery › Periods › Look (Header row · Tabs · Brackets) · código pele do elemento Timeline; barra interior = `SubRowView` · dados `app/media.json › periods.look` · rec. · MD8 (comentário dele) · → em parte substituída por MD-134, MD-185
- [x] MD-127 · Barra de filtros da galeria = UM componente no aspeto da Sub-row (V-A): linha 1 numa placa (Grid ‖ Timeline · All/filtro ativo · Filters); aberto, o Filters fica «open» e a sua 2.ª linha pende por baixo (linha azul + entalhe): tipos · períodos · ordem · ⌃ · Editor 1.2.12 › Gallery › Filter bar look (Sub-row bar (default) · Tabs · Dark header); 1.2.4 Sub-row › Filter bar (ro) · código `Media/Runtime/Page/FilterBar` (pele do `SubRowView`) + `GalleryFilterRule` (puro) · dados `app/media.json › gallery.filter_bar.look` · rec. · MD9 (pedido dele: comentário 4) · → em parte substituída por MD-150, MD-168, MD-184, MD-264 (linha 1 = Field-botão; sem placa)
- [x] MD-128 · Tipos na barra = coluna ícone + palavra (o estilo da Sub-row), pela ordem «uau» 3D · 360° · Animations · Then & now · Photos · Videos · Audio (a ordem dele, confirmada), só os presentes, sem contagens (o filtro ativo mostra «3D · 1 ×»); no telemóvel ao alto M cabem 6 inteiros + o 7.º sob o desvanecer; L/XL rola com desvanecer · Editor 1.2.12 › Gallery › Kinds order (lista, arrastar) · código `GalleryFilterRule.Kinds(set)` · dados `gallery.kinds_order[]` · rec. · MD9 (comentário 1) · → em parte substituída por MD-168 (o filtro ativo no resumo do Field-botão)
- [x] MD-129 · Sai a Sub-row da Média no cartão e no On tap (duplicava os tipos da barra); fica opção do Editor Off por omissão · Editor 1.2.12 › Gallery › Media Sub-row (Off · On) — substitui «Sub-row kinds» do MD-108 · código `MediaKindsRule` deixa de dar botões à barra quando Off · dados `gallery.subrow:false` · rec. · MD9 (muda MD-108, MD-115; comentário 1)
- [x] MD-130 · Ao rolar a grelha a barra colapsa sozinha: só a linha 1 fica fixa no topo (com o filtro ativo como chip «… ×»); Filters reabre a barra inteira por cima da página com um véu; tocar no véu ou rolar fecha · Editor 1.2.12 › Gallery › Collapse on scroll (On) · código `GalleryCollapseRule` (puro: rolagem + estado → aberta · colapsada · por cima) · dados nada (sessão) · rec. · MD9 (comentário 2) · → em parte substituída por MD-168 (sem chip «… ×»)
- [x] MD-131 · Animations é só um filtro; cada tipo = a mesma grelha filtrada (3D, 360 e vídeos também); sai «um só item → abre-o logo» por omissão (o item único fica um mosaico grande; 1 toque abre) · Editor 1.2.12 › Gallery › A single item opens directly: Off (era On) · código `GalleryFilterRule` · rec. · MD9 (muda MD-108; comentários 3 e 7)
- [x] MD-133 · Pinça na galeria = densidade da grelha: 1 · 2 (omissão) · 3 · 4 colunas; a 4 colunas só a marca do tipo fica; volta com pinça ao contrário; Reduzir movimento = corte · Editor 1.2.12 › Gallery › Columns (default 2, min 1, max 4) · código `GridDensityRule` (puro: escala → colunas) + `GestureMap` pinch · dados sessão `MediaState.columns` · rec. · MD9 (comentário 5) · [!] com MD-248: na doca as colunas seguem a altura → MD-271
- [x] MD-134 · Períodos: V1 cabeçalho (por omissão) e V2 separadores ficam os dois como opção do Editor, também dentro da barra de filtros · Editor 1.2.12 › Gallery › Periods › Look (Header row · Tabs) · dados `periods.look` · rec. · MD9 (confirma MD-120 com V2; comentário 4)
- [x] MD-147 · Períodos no painel: o momento que abre uma 2.ª linha = ponto CTA dourado + chevron (⌄ fechado, ⌃ aberto); os de um só nível ficam simples (sai o dourado do 1700); a 2.ª linha fechada por omissão, abre com um toque no ponto, pendurada dentro do bloco When (linha azul + entalhe) · Editor 1.2.12 › Gallery › Periods › Second line (Closed (default) · Open) · código `PeriodBarRule.HasInner(moment)` + pele CTA do ponto · dados `periods.inner_open:false`; um momento com `moments[]` tem 2.ª linha · rec. · MD10 (comentário 1)
- [x] MD-149 · Tocar «All» também abre o painel; no painel «All» é o 1.º do trilho de tipos (Selected) → All e os tipos leem-se como uma só escolha; escolher um tipo tira o ✓ do All e a linha 1 diz «Animations · 3 ×» · código `GalleryFilterRule` (All = nenhum tipo) · rec. · MD10 (comentário 3) · → em parte substituída por MD-168
- [x] MD-150 · Painel de filtros: recomendado A2 = linha 1 (Grid ‖ Timeline · All · Filters) + trilho com All + bloco When afundado + ordem; D2 (separadores com títulos Kind · When · Order) = look do Editor «Titled sections»; G (dois poços), H (ordem na linha 1), I (linha 1 em frase) = analisadas · Editor 1.2.12 › Gallery › Filter bar look (+ Titled sections) · rec. · MD10 (comentário 3; atualiza MD-127)
- [x] MD-248 · Doca baixa e pontos de quebra (comentário 2): a grelha da Media escala com a altura da doca, a mesma grelha com mosaico grande: página no ecrã 2 colunas (100 %) · doca ≥ 400 pt 3 colunas (~60 %) · doca 280-400 pt 4 colunas (~45 %) · doca < 280 pt ou telemóvel deitado = layout C: uma fila de 74 pt que rola para o lado, a linha de filtros sai e fica UM botão de filtro na cabeça da doca; tocar = a doca sobe com o painel de filtros já aberto · Editor 1.2.12 Media kit › World view = «Scales with the dock (default)» + linha Breakpoints (400 · 280 pt) · código `GridScaleRule` (puro: altura, largura, orientação → colunas, mosaico, layout) · dados `media.json › gallery.world_breaks` (omissão no framework) · rec. · MD15 (comentário 2; muda MD-235 Tall/Low → regra automática)
- [x] MD-268 · Confirmado (comentário 5): a grelha da Media escala com a doca (3 colunas ≥ 400 pt, 4 colunas 280-400 pt) e passa à fila de 74 pt abaixo de 280 pt ou deitado (MD-248 fica, sem prints novos) · MD16 (comentário 5)
- [x] MD-280 · Pinça na grelha nos dois sítios (ecrã e doca); quando o visitante usa a pinça, as colunas deixam de seguir a altura da doca (o zoom dele manda) e só fica o ponto de quebra grelha → fita abaixo de 280 pt · substitui MD-271 · Dev 12 dez
- [x] MD-322 · Trilho de tipos: mostra os tipos que cabem inteiros + o seguinte meio sob o desvanecer; o número sai da largura (R6: 5 + o 6.º em 334 px; o MD-128 dizia 6 + 7.º), nunca fixo; tablet = todos · rec. · U-MD packets (colheita R6·1) · U-MD4
- [x] MD-323 · Pinça e colapso da galeria: a pinça encaixa no n.º de colunas mais perto e uns pontos (1 · 2 · 3 · 4) mostram onde se está durante 1 s; ao rolar, a 2.ª linha da barra sobe e some (Rise 200 ms) e a linha 1 fica fixa sob a cabeça; rolar até ao topo reabre; o véu fecha ao toque; colunas mudam num cruzado de 200 ms (R12·2); Reduzir movimento = corte · rec. · U-MD packets (colheita R6·1, R12·2) · U-MD4
- [x] MD-327 · Dados dos períodos = os do Tempo (existem): pontos = `TimeStop` do eixo Years (com `imp`); eras = Terms kind Era (MD-300); momento com 2.ª linha = `TimeHighlight` com `zoom.stops`; sai o `moments[]` novo do MD-147; a ordem por tempo = `GalleryOrderRule.ByDate` (WallTime) · rec. · U-MD packets (auditoria) · U-MD4
Cited, home elsewhere (U-MD2 skins this block uses):
- [x] MD-168 · Um só controlo de filtros: linha 1 = Grid ‖ Timeline + o Field da tab App (forma de pesquisa) em modo botão: «número + o quê» («All · 12 · all time · story order», «3 Animations · 1755»), o número primeiro, o resto esvai-se por alfa sob o ícone de filtros dentro do Field; tocar em qualquer sítio abre o painel (ícone «open», entalhe); escolhido ≠ All = aro de escolhido; limpar = «All» no trilho do painel; saem o chip «… ×» e o botão Filters à parte · Editor 1.2.4 Fields › Filter field (novo modo, ro) · código `TsField` modo button + `GalleryFilterRule.Summary(state)` · rec. · MD11 (comentário 3; muda a linha 1 do MD-127/149/150)
- [x] MD-184 · Filtros = UM botão: o Field inteiro (texto + ícone) é o alvo e mostra o estado: premido = o Field todo encolhe a 97 % e afunda (`--ts-surface-2` + sombra interior); escolhido = aro de escolhido e texto + ícone em acento no Field todo; aberto = escolhido + halo + ícone ⌃ + entalhe; o ícone perde o disco e o aro próprios · Editor 1.2.4 Fields › Filter field (sem linha nova) · código `TsField` modo button: o estado vive no contentor (`ButtonStateRule` aplicado ao Field) · rec. · MD12 (comentário 1; afina MD-168)
- [x] MD-185 · Períodos tocáveis numa só linha: cada era = tecla elevada (face `--ts-action-button`, luz em cima `--ts-glass-over-edge`, sombra curta, 2 pt entre teclas), a escolhida com face de acento; cada ponto = disco elevado de 22 pt (a mesma luz e sombra), o escolhido em acento com aro; o momento com 2.ª linha mantém a luz CTA dourada (MD-147); sublinhado com brilho e pílulas de contorno = opções · Editor 1.2.4 Sub-row › Period keys (Raised (default) · Glow underline · Outline) · código pele do `SubRowView` + `PeriodBarRule` (`TsVolume` raised) · dados `design.json › theme.cells[period.look]` · rec. · MD12 (comentário 2)

### ID checklist
- **Applied here:**
  - MD-107 (one gallery page, `Media/Runtime/Page/MediaGalleryPage`).
  - MD-127/150 live parts: the panel hangs under the row (blue line + notch), kinds · When · order · ⌃; looks Sub-row bar (default) · Tabs · Dark header · Titled sections.
  - MD-128 + MD-322 (kinds order, only those present, no counts; the rail fits by width).
  - MD-129 (Media Sub-row Off: `MediaKindsRule` gives the bar no buttons).
  - MD-130 + MD-323 (collapse on scroll; Rise 200 ms; veil).
  - MD-131 (Animations = a filter; a single item = a big tile; «A single item opens directly» Off).
  - MD-133 + MD-280 + MD-323 (pinch 1-4 in both places; the visitor's pinch overrides the dock's columns; only the grid → row break at 280 pt stays).
  - MD-134/120 live part (periods look Header row (default) · Tabs; the inner bar in the Sub-row style).
  - MD-103/147 + MD-327 (points + eras; a moment's second line = a `TimeHighlight` with zoom stops; closed by default, CTA gold point + chevron).
  - MD-149 (All = the rail's first, Selected; a kind removes All's ✓).
  - MD-51/75 live parts (tap a period = filter + wall clock; gold = the wall's period as CTA, the chosen as Selected; tap again = All).
  - MD-248/268 (`GridScaleRule`: ≥ 400 pt 3 columns · 280-400 pt 4 · < 280 pt or landscape = layout C; one filter button in the dock head opens the dock with the panel already open).
  - MD-05 live part (Grid ‖ Timeline; Kind with ≥ 2 kinds; Timeline with ≥ 3 dated records).
- **Kept as is / cited:** MD-99/115 (no Animations button in the head; the kind lives in the filters). MD-168/184/185 are U-MD2's skins; `GalleryFilterRule.Summary` (the Field-button's text) is built here.
- **N/A: superseded parts:** MD-75 «chip ao lado» (→ MD-168); MD-127 «linha 1 numa placa» (→ MD-264: no plate); MD-130 «chip … ×» (→ MD-168); MD-133 conflict (→ MD-271 → MD-280).
- **[!] Fixed in U-MD1:** U-MD1 had `single_opens = true` / «On default»; MD-131 (later) says Off. U-MD1's packet now says Off (edited in this phase).

## Depends on (built)
- U-MD1: `MediaSet`, `MediaState {List, Item, Columns}`, `MediaService.Open/Go`, `CarouselRule.ListFor` (the item's list = the gallery's filtered list, MD-111), `MediaKindsRule.KindOf/Counts`, `AppMediaDocument.gallery`, `MediaKitDocument.changes`.
- U-MD2: `TsField` button mode (states in the container, `ButtonStateRule`), `TsSegmented` Compact 40, `SubRowView` well look Raised + period keys + inner line with ⌃ disc on `--ts-glass-tab`, `TsListRow`, `FadeEdgeRule` + `FadePainter`, `GestureMap` (pinch → columns), `TsAnimatedIcon` (the Animations kind's icon).
- U-MD3: `PageView` Sheet page (head · one row · content), `TsSheet` (`HeightChanged`, thin head, `DockHeadRule` FilterRow), `PagePlace`.
- WallTime (built, the Time domain's): `TimeState.SetTime(axis, v, TimeMover.Visitor)`, `TimeStop {date, name, imp, scene}`, `TimeHighlight {span, zoom {from, to, unit, stops}}` (`WallTime/Runtime/Data/`), `DepictsRule` (record `depicts` → a date), `GalleryOrderRule.ByDate/Years` (`WallTime/Runtime/Rules/Gallery/GalleryOrderRule.cs`, `WallTimeGalleryOrderRuleTests`).
- Services.Ui/Shared `PinchRule` (25 lines: spread → scale, double tap).
- Terms kind Era (8.2, MD-300).

## See first
Look source: «LY-MD prints when validated; until then the doc final + the round prints named».
- **Doc final:** a (step 3 `m14_gal_s`, step 4 `m12_f_open`, step 6 `m16_med_w`); b rows «Página Media (galeria)», «Painel de filtros» (`m12_f_open`, `m15_low_cf`), «Doca que encolhe» (`m15_low_440`, `m15_low_300`, `m15_low_c`); d rows 1.2.12 › Gallery; g «Pinça: grelha vs foto…».
- **R13** («R13 · 0»): `m16_head`, `m16_med_w` (the row on the dock glass, no plate; «Media · 12» label gone).
- **R12** («R12 · 2 · A doca que encolhe · pontos de quebra»): `m14_gal_s`, `m15_low_440`, `m15_low_300`, `m15_low_c`, `m15_low_cf` (columns change in a 200 ms cross-fade).
- **R11** («1 · A galeria da Media ↔ a aba Media no mundo»): `m14_gal_s`, `m14_gal_w`, `m14_gal_c` (C «Low», superseded by MD-248).
- **R9** («R9 · 1 · Filtros»): `m12_f_board`, `m12_f_sel`, `m12_f_open`, `m12_f_closed`, `m12_f_pressed`, `m12_f_rec`, Playful `m12_f_rec_yl`, `m12_f_closed_yl`, `m12_f_board_yl`.
- **R8** («R8 · 1 · O bloco When elevado e a 2.ª linha», «R8 · 2 · Um só controlo de filtros»): `m11_f_rec`, `m11_f_open`, `m11_f_rec_yl`, `m11_f_rec_pd`, `m11_w_looks`, `m11_f_closed`, `m11_f_closed_anim`, `m11_f_sel`.
- **R7** («R7 · 1 · O painel de filtros com o tempo», options): `m10_f_rec`, `m10_f_open`, `m10_f_closed`, `m10_f_sel`, `m10_w_looks`, `m10_f_d2` (Titled sections), `m10_f_g`, `m10_f_h`, `m10_f_i`.
- **R6** («R6 · 1 · A galeria: a barra de filtros num só componente», «Quantos tipos cabem numa linha», «Filtrar: todos os tipos são a mesma grelha · pinça»): `m9_g_rec`, `m9_g_scroll`, `m9_g_over`, `m9_g_b..f`, `m9_g_3d`, `m9_g_anim`, `m9_g_z1`, `m9_g_z4`.
- **R5** («R5 · 1 · A estrutura da Média», «R5 · 3 · Períodos · três estilos»): `m8_a_all`, `m8_a_anim`, `m8_a_3d`, `m8_a_photo`, `m8_a_bento`, `m8_p_v1`, `m8_p_v1era`, `m8_p_v2`, `m8_p_v3`.
- **R4** («R4 · 6 · Períodos»): `m7_p_rec`, `m7_p_inner`, `m7_p_range`.
- **R3** («R3 · 3 · Cabeça da galeria A com os estados dos períodos»): `m6_gh_1755`, `m6_gh_1700`, `m6_gh_zoom`.
- **R2/R1** (record): `m5_gh_a..d`, `01_media_card`, `16_poor` (poor place: no Timeline with < 3 dated, MD-19).

## Lab source to port
- None saved in `lab_src` (the rounds were injected mockups, doc final j). Numbers from the lines above.

## Unity today
- **Exists, reuse (never copy):**
  - WallTime: `TimeStop` (points, `imp`), `TimeHighlight.zoom.stops` (a moment's second line), `GalleryOrderRule.ByDate` (time order), `DepictsRule` (a record's date), `TimeState.SetTime` (the wall clock). MD-327: no `moments[]` field.
  - Services.Ui: `PinchRule`, `ScreenBandRule`, and U-MD2/U-MD3 pieces above.
  - Card: `GalleryBlockView` (247 lines, 4 looks + `PictureViewer` lightbox) stays the card's block; it is not the gallery page (the Best of look is U-MD12).
- **New** (nada encontrado: `class MediaGalleryPage|GalleryFilterRule|PeriodBarRule|GalleryCollapseRule|GridDensityRule|GridScaleRule|GalleryFilterBar` under `Framework/**`):
  - `Media/Runtime/Page/MediaGalleryPage.cs` (a `PageView` Sheet page client; places Screen and World):
    - row = `TsSegmented` Compact (Grid ‖ Timeline, shown only when `GalleryFilterRule.HasTimeline(set)`) + `TsField` button («number + what» from `GalleryFilterRule.Summary`; selected ring when ≠ All);
    - content = the grid (`GridView` inside the page: mixed tiles, the big tile first, type marks from `CarouselRule.Mark`; at 4 columns only the mark stays);
    - a tile tap = `MediaService.Open(set, item, origin: gallery_tile)` with the filtered list (MD-111/326); in World the tile flies (U-MD10);
    - writes `MediaState.Columns` and the session filter.
  - `Media/Runtime/Page/GalleryFilterBar.cs`: the panel's content handed to `SubRowView`'s inner line (MD-145: the Filter bar is the App tab's Sub-row variant; this file only fills it): kinds rail (icon + word, All first) · When block (`SubRowView` well, period keys from `PeriodBarRule`) · order (Story order · Oldest first · Newest first) · ⌃.
  - `Media/Runtime/Rules/GalleryFilterRule.cs` (pure):
    - `Kinds(set, order)` → present kinds in the app's order (MD-128), Animations included when present;
    - `Apply(set, FilterState)` → the list (All = no kind; period = era range or point; order via `GalleryOrderRule`);
    - `Summary(state, count)` → «All · 12 · all time · story order» / «3 Animations · 1755» (number first; words from 8.2 Terms);
    - `HasTimeline(set)` (≥ 3 dated), `ShowsKindFilter(set)` (≥ 2 kinds, MD-05; the dock head row rule `> 6 items` is `DockHeadRule`'s);
    - `Fits(widths[], width)` → whole count + the half one (MD-322).
  - `Media/Runtime/Rules/PeriodBarRule.cs` (pure): `Eras(terms)` (kind Era, MD-300) · `Points(axis)` (`TimeStop`s with records in the set) · `HasInner(point)` (a `TimeHighlight` with zoom stops) · `States(wallPeriod, chosen)` → Normal · Selected · CTA (the wall's period) · CTA + Selected (MD-155).
  - `Media/Runtime/Rules/GalleryCollapseRule.cs` (pure): `(scrollY, lastY, state) → Open · Collapsed · Over` (veil).
  - `Media/Runtime/Rules/GridDensityRule.cs` (pure): `(pinchScale, columns) → 1..4`, nearest snap; `Pinned` true once pinched (session).
  - `Media/Runtime/Rules/GridScaleRule.cs` (pure): `(dockHeightPt, widthPt, landscape, pinned, breaks{400,280}) → columns 2|3|4, layout Grid|Row`; pinned keeps the visitor's columns, only `< 280 pt or landscape → Row` stays (MD-280).
  - Layout C (Row): a 74 pt row that scrolls sideways (`FadeEdgeRule` ends) + one filter icon button in the dock head (`DockHeadRule` state FilterRow with `compact = true`); its tap raises the dock with the panel already open.

## Data
- **F:** columns 2 (1-4); breaks 400 / 280 pt; collapse On; periods look Header row; second line Closed; kinds order 3D · 360° · Animations · Then & now · Photos · Videos · Audio; filter bar look Sub-row bar.
- **A:** `app/media.json › gallery {filter_bar_look, kinds_order[], periods {look, inner_open}, world_breaks[], collapse, subrow, single_opens}` (U-MD1 document; `columns` default joins it: `gallery.columns`, int 2).
- **P:** none new (the place's set; eras from `terms.json`, points from `time.json`).
- **V (session):** `MediaState.Columns`, `columns_pinned`, the filter state `{kind, period, order}`, the collapse state.

## Editor
- **1.2.12 Media kit › Gallery** (U-MD1 made the node and Sub-row / single / kinds order rows):
  - Filter bar look (`field: app.media:gallery.filter_bar_look`, Sub-row bar (default) · Tabs · Dark header · Titled sections);
  - Columns (`gallery.columns`, range 1-4, default 2);
  - Periods › Look (`gallery.periods.look`, Header row (default) · Tabs) · Second line (`gallery.periods.inner_open`, Closed (default) · Open);
  - Collapse on scroll (`gallery.collapse`, On);
  - World view › Breakpoints (`gallery.world_breaks`, two numbers 400 · 280 pt; label «Scales with the dock»).
  - Each row's demo = the gallery page in the component gallery (MediaGallery demo with the LivingRoom set).
- **3.1.8 This wall changes:** the same rows through the inherit helper (empty = 1.2.12).
- **Index change:** ids `app.design-system.media-kit.gallery-filter-bar-look`, `.gallery-columns`, `.gallery-periods-look`, `.gallery-periods-second-line`, `.gallery-collapse`, `.gallery-world-breaks`; counts + EDITOR_INDEX.md.

## Steps
1. **Engine:** `GalleryFilterRule`, `PeriodBarRule`, `GalleryCollapseRule`, `GridDensityRule`, `GridScaleRule` + EditMode tests; `gallery.columns` field; Editor rows.
2. **Skin A:** `MediaGalleryPage` on screen in the component gallery with the LivingRoom set: row, grid, panel, collapse, pinch.
3. **Skin B:** the same page in the dock (U-MD3 World place with a test dock): heights 440 / 300 / < 280, landscape, layout C.
4. **Wiring:** the card bar's Media opens it (`MediaService.Open`, origin `card_bar`); a period tap writes `TimeState`.
5. Visual walk, then tests.

## Visual walk
1. Row: Grid ‖ Timeline Compact 44 × 40 + the Field-button on the sheet glass (no plate); Timeline hidden with < 3 dated. [yes/no ×2]
2. Field-button text «All · 12 · all time · story order» then «3 Animations · 1755»; chosen ≠ All = selected ring; pressed = 97 % + sunk; open = halo + ⌃ + notch. [frames ×4]
3. Panel: rail All first Selected; kinds fit by width + the half one under the fade (M phone portrait, then L). [measured]
4. When: eras as raised keys, points as 22 pt discs, the wall's period CTA gold, chosen accent; 1755 with chevron opens its second line (raised, 4 corners round, ⌃ disc on the blue line). [yes/no per state]
5. Period tap: the grid filters and the wall's clock moves (TimeState value in the log). [log line]
6. Scroll: second line rises away in 200 ms, row 1 stays; scroll to top reopens; veil closes. [strip]
7. Pinch: 1 · 2 · 3 · 4 columns, nearest snap, the dots for 1 s; at 4 only the type mark. [prints ×4]
8. Dock: 440 → 3 columns, 300 → 4, 260 → row + one filter button; landscape → row; after a pinch the height no longer changes columns, but < 280 still gives the row. [prints + measured]
9. Editor rows change the page at once (dark skin, default + 620 pt). [yes/no per row]

## Tests (feature tier)
- **EditMode, new:** `GalleryFilterRuleTests` (kinds order, only present, Apply by kind / era / point / order, Summary words, HasTimeline, Fits), `PeriodBarRuleTests` (eras from Terms, points, HasInner from a highlight with zoom stops, the 4 states), `GalleryCollapseRuleTests`, `GridDensityRuleTests` (nearest snap, 1-4, pinned), `GridScaleRuleTests` (400/280 breaks, landscape, pinned keeps columns but not below 280).
- **EditMode, kept green:** `WallTimeGalleryOrderRuleTests`, `WallTimeDepictsRuleTests`, `WallTimeStateTests`, `PinchRuleTests`, `MediaRulesTests`, `EditorRowBindingTests`, `RulePurityTests`, `UiKitGuardTests`, `LiteralGuardSpecTests`, `AssemblyLevelTests`.
- **PlayMode, new:** `MediaGallerySceneTests` (real taps: Field-button opens the panel; a kind filters; a period filters and moves `TimeState`; real scroll collapses; a two-finger pinch changes columns; dock heights 440/300/260 by a real handle drag).
- **Planted break, seen red once:** `GridScaleRule` ignores `pinned` → `GridScaleRuleTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.GalleryFilterRuleTests","TileStories.Editor.Tests.PeriodBarRuleTests","TileStories.Editor.Tests.GalleryCollapseRuleTests","TileStories.Editor.Tests.GridDensityRuleTests","TileStories.Editor.Tests.GridScaleRuleTests","TileStories.Editor.Tests.WallTimeGalleryOrderRuleTests","TileStories.Editor.Tests.WallTimeDepictsRuleTests","TileStories.Editor.Tests.WallTimeStateTests","TileStories.Editor.Tests.PinchRuleTests","TileStories.Editor.Tests.MediaRulesTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.UiKitGuardTests","TileStories.Editor.Tests.LiteralGuardSpecTests","TileStories.Editor.Tests.AssemblyLevelTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.MediaGallerySceneTests"]`

## Risks / traps
- The periods are the Time domain's data: read `TimeStop` / `TimeHighlight` / Terms Era, never a media copy (MD-300, MD-327).
- One owner per mechanism: filter = `GalleryFilterRule`; columns = `GridScaleRule` (dock) + `GridDensityRule` (pinch); the pinch maths = `PinchRule` via `GestureMap`.
- The Filter bar skeleton is the App tab's `SubRowView` variant (MD-145, U-MD2): this block fills it, never draws a second bar.
- Words («All», «all time», «story order», kind names) from 8.2 Terms; numbers formatted, never literals.

## Out of scope
- The Timeline view (U-MD5). Tile flight and gold dots on the wall (U-MD10). The item page (U-MD6). Animate's segmented by group (U-MD9). First-time help on the filter and the pinch (U-MD14).

## Report
round-close + ID checklist + visual-walk table + prints `TestEvidence/U-MD4/` + XML + the GridScaleRule table as measured (height → columns).

## LY-MD notes
- Compare the panel, the When block and the period keys with the LY-MD prints (Premium/Playful × light/dark); Playful Grid ‖ Timeline = icons (MD-186).
- Tablet: all kinds fit (MD-322); landscape = layout C.

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- New lines here: MD-337 (sticky filter row flush to the bar, with MD-283), MD-338 (pinch 1-6 columns, the <280 pt strip break stays; `GridDensityRule` range 1-6, `MediaKitDefaults` max 6), MD-340 («6 of 13 have their own spot on the wall» moves up into the top row beside the total + filter button, never above the tiles), MD-346/352 (list tiles play the `preview` range: video/animation from-to seconds, 3D a turn, 360 a pan; Reduce Motion = the still `preview.image`).
- **[!] Gate gap (MD-349):** Unity has no Era terms (`terms.json` = the card glossary only). `PeriodBarRule.Eras(terms)` cannot read «Terms kind Era». Rec.: U-MD4 waits for the Time/Words port of the Lab's `terms.js` eras (`{id, kind:"era", name, short, from, to}`), or ships points + moments first with eras as the second step of the same block. The Architect decides; ask the developer only if the port is not scheduled.
- Records filter by period through `TimeTagRule.Fits` against a reading at the chosen period (MD-348); a record with no `when` shows only under All.

## Update 12 Dec (3) · Média lead (the split; MD-446..452; binding over this packet where they differ)
- **U-MD4a engine (now, `U-MD4a_go.md`, Sonnet):** `GalleryFilterRule` (kinds = `MediaKindsRule.Counts`, no copy; kind · period · order; `HasTimeline`, `ShowsKindFilter`, `IsAll`), `PeriodBarRule` (points + moments, `Reading`, `State`, `Tap`; **no eras**), `GalleryCollapseRule`, `GridDensityRule` (1-6, `MarkOnly`), `GridScaleRule`, `MediaPreviewRule.Range`, `MediaState.Filter` / `ColumnsPinned`, `MediaService.Filter`; `CarouselRule.ListFor` goes through the one filter (closes MD-368); 1.2.12 / 3.1.8 rows «Collapse on scroll» and «Breakpoints».
- **Found in code:** `TimeTagRule.Fits` reads a tag with axis "" as always fitting, while Media reads axis "" as the Years axis (`MediaWhenRule`) → one `MediaWhenRule.Tags` normaliser before any `Fits` (MD-448).
- **Period = a `TimeTag`** (stop or moment), never a new date type (MD-447); eras arrive as a `TimeTag` era after the Time/Words port (MD-349, MD-362).
- **U-MD4b skin (after LY-MD 2b + MD-388):** the page, the bar, every word (Summary waits MD-388), period keys, the rail's fit by width (MD-322, the Sub-row's rule), MD-323 timings, MD-337, MD-340/388, the look rows, tile previews' image, PlayMode scene tests, a period tap moving `TimeState`.
- Packet text superseded: `Summary` moves to U-MD4b; `Fits(widths, width)` moves to the Sub-row (U-MD4b); `GridDensityRule` range 1-6 (not 1-4); `GridScaleRule` signature per MD-451.

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-01, md-02, md-22. Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).

## Update 14 Dec · MD-L5 (go-plan; binding over this packet where they differ)
- Go-plan: `U-MD4b_go.md`, two parts: the page on the screen (md-01, md-22) and in the dock (md-02, md-10, md-28). Gate MD-565 closed (MD-598: LY-MD 2b is no longer a gate); hard gate U-MD12 (`MediaOrigin.Kind`, `MediaEntryRule`); soft gate U-MD9b part 1 (Checked «All»); step 0 = `U-MD5b_go.md` step 1 (dated draft records) if not run.
- Superseded here: the panel hanging under the row (→ MD-481, one panel with the top line); Playful icons-only Grid ‖ Timeline (→ MD-480); «story order» in the Field's words (→ MD-637); the old walk's «notch» and «blue line» (→ MD-481/483). Eras: ported (fea7f31); the bar lists them through `PeriodBarRule.Eras` (new).
- New lines: MD-636 (split, order), MD-637 (the Field's words per place), MD-638 (the gallery inside the card on the screen; question 1), MD-639 (the panel's foot), MD-640 (gold dots only in the world), MD-641 (Filter bar look = the two printed looks).
