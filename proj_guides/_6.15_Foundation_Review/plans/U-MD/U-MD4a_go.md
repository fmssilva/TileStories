# U-MD4a · A galeria, the engine: one filter (kinds, period, order), the period points, collapse, pinch columns 1-6, the grid that scales with the dock · M · engine (no skin)
Brief for one worker round (**Sonnet**: pure rules on data and services that exist, two Editor rows on a built pattern).

Read it whole first. Then read:
- `U-MD4.md` (the packet, with its «Update 12 Dec» and «Update 12 Dec (3)» sections: binding where they differ);
- `_ledger.md`;
- `proj_guides/domains/media/arquivo/decisions.md`: the lines below and MD-446..452 (this round's).

Worker rules: `__AI_worker.md`. Skills, at STEP 1: `editor-rows` (two rows), `visual-check` (Editor rows only), `unity-playmode-fixture` (the rows' real-click test), `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Media --focus Runtime/Rules Runtime/Service Runtime/Data Editor`;
- `python tools/ctx.py WallTime --focus Runtime/Rules/When Runtime/Rules/Gallery Runtime/Rules/Axes Runtime/Rules/Zoom Runtime/Data`;
- `python tools/ctx.py Services --focus Runtime/Rules/Gestures Runtime/Ui/Shared Runtime/Ui/Components/Surfaces`.

Never a bare `ctx.py Media`; never raise a cap.

## Goal
Everything the gallery page decides, as pure rules and session state, before its skin:
- **One filter:** which kinds a set has (in the kit's order), the chosen kind (All = none), the chosen period (a point or a moment of the Time domain), the order (story · oldest first · newest first). The item page's list reads the same filter (MD-111, MD-368: the filter arrives now).
- **The period points:** the Years stops the set's records fit, by rank, with «has a second line» (a moment) and the four states (normal · selected · the wall's period · both).
- **Collapse on scroll:** open · collapsed · over (the veil).
- **Columns:** a pinch snaps to 1-6 and pins the visitor's choice; in the dock the grid follows the dock's height (400 / 280 pt) until the visitor pinches; below 280 pt or in landscape it is the strip.
- **Preview range** of a list tile (MD-346/352): seconds or degrees, 0/0 = the framework's.
- **Two Editor rows** on 1.2.12 and 3.1.8: Collapse on scroll, Breakpoints.

**No words** (the Field-button's «All · 12 · all time · ● 6» waits for MD-388 and LY-MD 2b), **no eras** (MD-349: Unity has no Era terms yet), **no page**.

**Done =**
- **Rules:** `GalleryFilterRule`, `PeriodBarRule`, `GalleryCollapseRule`, `GridDensityRule`, `GridScaleRule`, `MediaPreviewRule` with fixtures; `RulePurityTests` green.
- **One filter:** `CarouselRule.ListFor` delegates to `GalleryFilterRule` (no second kind filter); `CarouselRuleTests` pass **unchanged**.
- **State:** `MediaState.Filter` + `ColumnsPinned`; `MediaService.Filter(…)` sets the gallery's list and raises `Changed`.
- **Editor:** the two rows on 1.2.12 and 3.1.8 (inherit greyed, «Own · Reset»), a real-click test each, dark-skin prints at default width and 620 pt.
- **Checks:** LivingRoom `Data/` is clean after an Editor load and save; the planted break was seen red once.

## Decisions (verbatim; tick each in the plan: applied / later block / [!])
- [ ] MD-05 · Galeria com Mosaic ‖ Timeline; filtros Kind (≥ 2 tipos) + When; Timeline com ≥ 3 registos datados · rec. · → em parte substituída por MD-51, MD-168 («Grid»; a cabeça = Field-botão)
- [ ] MD-103 · Períodos = pontos (paragens) + intervalos (eras); com escolha, All fica a cinzento normal; o intervalo acende-se na linha; um ponto com destaque abre a barra interior (régua de zoom do Tempo) · rec. · MD7
- [ ] MD-107 · Estrutura: uma página da Média (a secção do cartão = a galeria de tudo, grelha mista, Grid ‖ Timeline, filtros por tipo, períodos) + uma página do item comum aos 7 tipos (carrossel misto; só a linha do tipo muda); sai «uma página por tipo»; fotos, vídeos e áudios não são 3 páginas · Editor 1.2.8 + Media gallery, + Media page · código `Media/Runtime/Page/MediaGallery`, `MediaPage` · dados nada novo (o conjunto do lugar) · rec. · MD8
- [ ] MD-111 · Carrossel do item = a lista da galeria ao abrir (com o filtro); de fora da galeria (bloco, guia, On tap, parede, Sub-row 3D/360) = All; miniaturas com a marca do tipo (0:55 · 3D · 360° · ⇆ · ✦ · ♪); deslizar só nos tipos sem arrastar próprio · código `CarouselRule` (puro) · dados sessão `MediaState {list, item}` · rec. · MD8 · → em parte substituída por MD-247 (o carrossel = a barra de itens)
- [ ] MD-128 · Tipos na barra = coluna ícone + palavra (o estilo da Sub-row), pela ordem «uau» 3D · 360° · Animations · Then & now · Photos · Videos · Audio (a ordem dele, confirmada), só os presentes, sem contagens (o filtro ativo mostra «3D · 1 ×»); no telemóvel ao alto M cabem 6 inteiros + o 7.º sob o desvanecer; L/XL rola com desvanecer · Editor 1.2.12 › Gallery › Kinds order (lista, arrastar) · código `GalleryFilterRule.Kinds(set)` · dados `gallery.kinds_order[]` · rec. · MD9 (comentário 1) · → em parte substituída por MD-168 (o filtro ativo no resumo do Field-botão)
- [ ] MD-130 · Ao rolar a grelha a barra colapsa sozinha: só a linha 1 fica fixa no topo (com o filtro ativo como chip «… ×»); Filters reabre a barra inteira por cima da página com um véu; tocar no véu ou rolar fecha · Editor 1.2.12 › Gallery › Collapse on scroll (On) · código `GalleryCollapseRule` (puro: rolagem + estado → aberta · colapsada · por cima) · dados nada (sessão) · rec. · MD9 (comentário 2) · → em parte substituída por MD-168 (sem chip «… ×»)
- [ ] MD-131 · Animations é só um filtro; cada tipo = a mesma grelha filtrada (3D, 360 e vídeos também); sai «um só item → abre-o logo» por omissão (o item único fica um mosaico grande; 1 toque abre) · Editor 1.2.12 › Gallery › A single item opens directly: Off (era On) · código `GalleryFilterRule` · rec. · MD9 (muda MD-108; comentários 3 e 7)
- [ ] MD-133 · Pinça na galeria = densidade da grelha: 1 · 2 (omissão) · 3 · 4 colunas; a 4 colunas só a marca do tipo fica; volta com pinça ao contrário; Reduzir movimento = corte · Editor 1.2.12 › Gallery › Columns (default 2, min 1, max 4) · código `GridDensityRule` (puro: escala → colunas) + `GestureMap` pinch · dados sessão `MediaState.columns` · rec. · MD9 (comentário 5) · [!] com MD-248: na doca as colunas seguem a altura → MD-271
- [ ] MD-149 · Tocar «All» também abre o painel; no painel «All» é o 1.º do trilho de tipos (Selected) → All e os tipos leem-se como uma só escolha; escolher um tipo tira o ✓ do All e a linha 1 diz «Animations · 3 ×» · código `GalleryFilterRule` (All = nenhum tipo) · rec. · MD10 (comentário 3) · → em parte substituída por MD-168
- [ ] MD-155 · Comandos e trilho de tipos usam só os 4 estados globais da tab App: Normal · Selected (✓ + palavras mais fortes) · CTA (luz dourada) · CTA + selected; usos: On the wall = CTA (CTA + selected quando a imagem está na parede), Animate a tocar = Selected; tipos: All = Selected por omissão, o tipo destaque do lugar = CTA (1 por vista), escolhido = CTA + selected · código `TsIconButton` kind cta × state selected (`ButtonStateRule`, existem) · rec. · MD10 (comentário 6)
- [ ] MD-248 · Doca baixa e pontos de quebra (comentário 2): a grelha da Media escala com a altura da doca, a mesma grelha com mosaico grande: página no ecrã 2 colunas (100 %) · doca ≥ 400 pt 3 colunas (~60 %) · doca 280-400 pt 4 colunas (~45 %) · doca < 280 pt ou telemóvel deitado = layout C: uma fila de 74 pt que rola para o lado, a linha de filtros sai e fica UM botão de filtro na cabeça da doca; tocar = a doca sobe com o painel de filtros já aberto · Editor 1.2.12 Media kit › World view = «Scales with the dock (default)» + linha Breakpoints (400 · 280 pt) · código `GridScaleRule` (puro: altura, largura, orientação → colunas, mosaico, layout) · dados `media.json › gallery.world_breaks` (omissão no framework) · rec. · MD15 (comentário 2; muda MD-235 Tall/Low → regra automática)
- [ ] MD-268 · Confirmado (comentário 5): a grelha da Media escala com a doca (3 colunas ≥ 400 pt, 4 colunas 280-400 pt) e passa à fila de 74 pt abaixo de 280 pt ou deitado (MD-248 fica, sem prints novos) · MD16 (comentário 5)
- [ ] MD-280 · Pinça na grelha nos dois sítios (ecrã e doca); quando o visitante usa a pinça, as colunas deixam de seguir a altura da doca (o zoom dele manda) e só fica o ponto de quebra grelha → fita abaixo de 280 pt · substitui MD-271 · Dev 12 dez
- [ ] MD-323 · Pinça e colapso da galeria: a pinça encaixa no n.º de colunas mais perto e uns pontos (1 · 2 · 3 · 4) mostram onde se está durante 1 s; ao rolar, a 2.ª linha da barra sobe e some (Rise 200 ms) e a linha 1 fica fixa sob a cabeça; rolar até ao topo reabre; o véu fecha ao toque; colunas mudam num cruzado de 200 ms (R12·2); Reduzir movimento = corte · rec. · U-MD packets (colheita R6·1, R12·2) · U-MD4
- [ ] MD-327 · Dados dos períodos = os do Tempo (existem): pontos = `TimeStop` do eixo Years (com `imp`); eras = Terms kind Era (MD-300); momento com 2.ª linha = `TimeHighlight` com `zoom.stops`; sai o `moments[]` novo do MD-147; a ordem por tempo = `GalleryOrderRule.ByDate` (WallTime) · rec. · U-MD packets (auditoria) · U-MD4
- [ ] MD-338 · Pinça na grelha: de 1 a 6 colunas (rec.; 1 = uma média por linha, 6 = vista geral); o corte <280 pt para fita mantém-se (MD-280) · dev 12 dez (pergunta) · rec. · U-MD5
- [ ] MD-346 · Pré-visualização a mexer nas listas (animações, vídeo, 3D a rodar, 360 a deslizar); no Editor o autor escolhe a imagem de capa e o intervalo de pré-visualização (início/fim) de vídeo, animação, 3D e 360 (`preview {image, from, to}`) · dev 12 dez · rec. · U-MD1 (dados) + U-MD5
- [ ] MD-348 · Datas da Média = `List<TimeTag>` do WallTime (o tipo «When on content» que já existe em TileStories.Data; precedente `EffectUse.when`): paragem `{axis, stops}` · ano ou intervalo `{axis, from, to}` (um ano = from = to) · momento `{zoom, stops}`; sem tipo de data novo. O registo tem um só campo de data, `when` (é o `depicts` do MD-300); o `DepictsSource.Depicts` do WallTime enche-se a partir dele (`MediaWhenRule`, U-MD1b); vazio = o `DepictsRule` propõe pela legenda/nome/crédito; o `when` de uma vista 360 = o do seu registo (uma casa); as partes do 3D têm `when` próprio · rec. · líder Média (MD-333) · U-MD1a
- [ ] MD-349 · Eras: no Unity não há Terms kind Era (`terms.json` = só glossário do cartão; o Lab tem `terms.js` kind era {from, to, short}); até o domínio Tempo/Palavras as portar, uma era no `when` = intervalo `{from, to}`; depois o `TimeTag` ganha `era` (dono WallTime) e os períodos do U-MD4 leem-nas · rec. · líder Média · U-MD4 (porta)
- [ ] MD-352 · `preview {image, from, to}`: vídeo, áudio e animação em segundos; 3D e 360 em graus de yaw do varrimento; 0/0 = o da framework (3 s do início; uma volta lenta); imagem vazia = a própria imagem, o poster do vídeo ou o fallback do bloco 3D/360 (lido, nunca copiado) · rec. · líder Média (MD-346) · U-MD1a (dados) + U-MD4/U-MD12 (listas)
- [ ] MD-362 · Respostas do Arquiteto (12 dez) às Q1-Q4 do líder: eras entram pela porta Tempo/Palavras antes do U-MD4 (MD-349); «New look…» cria o look no `wall-life.json` desta parede por agora (os looks são da parede, MD-357); no índice as linhas do registo (5.1) passam a dono `media` e as de direitos ficam com `services`, o nó 5.1 fica na tab Library; os campos de direitos ficam com a Biblioteca/créditos (MD-353); a Média passou o teto de 70k do ctx: os construtores usam `ctx.py Media --focus <pastas>`, o teto não sobe · Arquiteto · U-MD1b
- [ ] MD-368 · `MediaState` ainda sem filtro: vindo de uma galeria o carrossel guarda a lista da galeria; o filtro chega com o U-MD4 · Arquiteto (D4) · U-MD1b
- [ ] MD-446..452 (this round, in `media.md`): copy them here from the file when you start; they are the lead's answers in «How the lines land».
- [ ] Dev 12 Dec (binding): «completeness over speed · see what exists, no duplicates; merge duplicates · same skeletons screen ↔ world and across domains · data fields are a framework · dates from WallTime · dark-skin Editor prints».

### How the lines land here (the plan repeats this with [x] per ID)
- **Applied (engine):**
  - MD-05 / 131 / 149 → `GalleryFilterRule` (`Kinds`, `ShowsKindFilter` ≥ 2 kinds, `HasTimeline` ≥ 3 dated, All = no kind, Animations only a filter, a single item stays a tile: `single_opens` is read by the page, U-MD4b);
  - MD-111 / 368 → `CarouselRule.ListFor` through the one filter; `MediaState.Filter`;
  - MD-128 → `Kinds` = `MediaKindsRule.Counts` in the kit's order (reuse, MD-446);
  - MD-103 / 327 / 348 → `PeriodBarRule.Points` / `HasInner` / `States` + the period filter through `TimeTagRule.Fits` (MD-447, 448);
  - MD-130 / 323 (state part) → `GalleryCollapseRule` (MD-450);
  - MD-133 / 338 / 280 / 323 (snap) → `GridDensityRule` (MD-451);
  - MD-248 / 268 / 280 → `GridScaleRule` (MD-451);
  - MD-346 / 352 (range part) → `MediaPreviewRule.Range` (MD-452);
  - MD-248's Editor part (Breakpoints) + MD-130's (Collapse on scroll) → the two rows.
- **Later (U-MD4b, skin, after LY-MD 2b + MD-388):** MD-107 `MediaGalleryPage`, `GalleryFilterBar`, the Field-button and its words (MD-168/184/388), the period keys (MD-185), MD-120/134/147 looks rows, MD-322 (the rail fits by width: the Sub-row's rule), MD-323 timings (Rise 200 ms, dots 1 s, 200 ms cross-fade), MD-337 (sticky row), MD-340/388 («● 6 on the wall»), MD-346/352 image part (poster/fallback read from the card), the PlayMode scene tests.
- **Gate (MD-349, MD-362):** eras wait for the Time/Words port; `PeriodBarRule` gets `Eras` and the filter gets `TimeTag.era` then. Nothing here blocks it: a period is a `TimeTag`.
- **Elsewhere:** MD-326 (entries, U-MD12), MD-339 (Timeline, U-MD5), MD-383 grid row (built in U-MD2a: grid pinch = columns, tap opens).

## What exists (read before planning; «existe: <owner>» / «nada encontrado: <searches>»)
| Step | Finding |
|---|---|
| New names | nada encontrado: `class (GalleryFilterRule|GridDensityRule|GridScaleRule|PeriodBarRule|GalleryCollapseRule|MediaGalleryPage|MediaPreviewRule|GalleryFilter)` under `Framework/**`. |
| Kit values | existe: `Media/Runtime/Data/MediaKitData.cs` `MediaGallerySettings {subrow, single_opens, kinds_order, filter_bar_look, periods {look, inner_open}, world_breaks float[], collapse, columns int}` (inherit "", -1, []); `MediaKitDefaults` (`KindsOrder` 3D · 360 · Animations · then_now · picture · video · audio; `WorldBreaks {400, 280}`; `Collapse = On`; `Columns 2, ColumnsMin 1, ColumnsMax 6`). `MediaKitRule.Resolve(app, kit)` (columns clamped 1-6, world_breaks keeps two values), `Where`, `IsSet`, `Fields` (all gallery paths listed). |
| Kinds | existe: `Media/Runtime/Rules/MediaKindsRule.cs` `KindOf(r)` (a picture with `now` = then_now), `Counts(set, kindsOrder)` (present only, in order; others after), `Count(set, kind)`. |
| Item list | existe: `CarouselRule.ListFor(set, filterKind, fromGallery)` (:18: its own kind filter), `KeyOf`, `Next`, `Position`, `Mark`. `MediaService.Open(set, item, origin)` (:129: from a gallery level the item keeps `State.List`, else All), `Go`, `State`; `MediaState {List, Item, Columns}` (`Media/Runtime/Service/MediaState.cs`). |
| Dates | existe: `MediaWhenRule` (`Depicts`, `Date`, `Source(r, time)` → `DepictsSource`, `HeadDate`; reads axis "" as the Years axis, :32). `WallTime/Runtime/Rules/Gallery/GalleryOrderRule.cs` `ByDate<T>(items, recordOf, nowYear)` (dated by year, undated after, ties keep the author's order), `Years`. `WallTime/Runtime/Rules/When/TimeTagRule.cs` `Fits(time, tags, reading)` (**a tag with axis "" always fits**, :73: a media `when` must be read with the Years axis id first), `ITimeReading`, `TimePoint(values, zoom)`, `ZoomPosition`. `TimeRule` (`YearsAxis`, `YearsId`, `StopsOf`, `StopIndex`, `StopAt`, `Visible(axis, audience, length)`, `Highlights(axis)`, `HighlightSpanOn(axis, h)`, `Highlight(id)`). `TimeStop {id, date, name, imp, scene, …}`, `TimeHighlight {id, name, span, scene, zoom {from, to, unit, stops}}`, `TimeTag {axis, stops, from, to, zoom}`. **Eras: nada encontrado** (no Era kind in Unity; MD-349). |
| Wall clock | existe: `TimeState.SetTime(axis, v, TimeMover.Visitor)` (a period tap moves it: the page's, U-MD4b). |
| Pinch | existe: `Services/Runtime/Ui/Shared/PinchRule.cs` `Zoom(z0, span0, span, min, max)`, `Move`, `DoubleTap`; `Services/Runtime/Rules/Gestures/GestureMap.cs` (grid: pinch = `columns`, tap = `open_item`; `GestureMapTests:21`). |
| Dock | existe: `Services/Runtime/Ui/Components/Surfaces/DockHeightRule.cs` (cm ↔ pt, `Clamp`, `Toggle`, `DefaultCm`), `DockHeadRule`; `FadeEdgeRule` (`Services/LookKit`). The dock's height in pt is what `GridScaleRule` reads. |
| Preview | existe: `MediaPreview {image, from, to}` (`Media/Runtime/Data/MediaKinds.cs:63`). Card's `ElementPreviewRule` / `PreviewFitRule` are the Editor element previews and the preview block's fit: not this. **A list tile's range rule: nada encontrado.** |
| Editor | existe: `Media/Editor/MediaKitRows.cs` (`AppPrefix`, `WallChanges`; `Choice(…)` for on/off rows, :74; `Columns(…)` with `Inherit.Number`, :112; `Inherited(ctx, l, field)`); index `app.design-system.media-kit.gallery*` (:3675-3790) and `places.the-wall.the-wall-s-media.changes-gallery-*` (:9934-10030). **Rows `gallery-collapse`, `gallery-world-breaks`: nada encontrado.** |

## Files
**Change:**
- `Media/Runtime/Rules/MediaWhenRule.cs`: `public static List<TimeTag> Tags(MediaRecord r, TimeRule time)` = the record's `when` with axis "" read as `time.YearsId` (copies, never writes the record). `Depicts` uses it too (one place for the «"" = Years» reading).
- `Media/Runtime/Rules/CarouselRule.cs`: `ListFor(set, filter, fromGallery, time = null, nowYear = 0)`: from a gallery = `GalleryFilterRule.Apply(…)` keys; else All. The old `(set, filterKind, fromGallery)` overload goes (its callers pass `new GalleryFilter {kind = …}`); `CarouselRuleTests` keep their cases.
- `Media/Runtime/Service/MediaState.cs`: `+ GalleryFilter Filter = new GalleryFilter();` `+ bool ColumnsPinned;` (`Columns` stays: 0 = not yet set).
- `Media/Runtime/Service/MediaService.cs`: `Filter(GalleryFilter filter, TimeRule time, int nowYear)`: on a gallery level, `State.Filter = filter`, `State.List = CarouselRule.ListFor(top set, filter, true, time, nowYear)`, raises `Changed`; refused (false) when no gallery level is open. `Open` from a gallery keeps today's behaviour.
- `Media/Editor/MediaKitRows.cs`: rows `gallery-collapse` (`Choice`, on · off, field `gallery.collapse`) and `gallery-world-breaks` (two `Inherit.Number` cells «Grid to 4 columns below» and «Strip below», pt, 120-800, step 10; the pair is saved only when the first is greater than the second, else a notice «The strip's height must be lower than the 4-column height» and nothing is written), for App and This wall.
- `PoiEditor/EditorIndex.json` (owner media, part `ap:media` / the 3.1.8 part, mark «MD-130/248, U-MD4a»):
  - `app.design-system.media-kit.gallery-collapse`: «Collapse on scroll», data `D.app.media.gallery.collapse`, options On (default) · Off, help «When the visitor scrolls the grid, the filter panel folds away and only its first row stays; scrolling to the top opens it again. Empty: On.»;
  - `app.design-system.media-kit.gallery-world-breaks`: «Breakpoints», data `D.app.media.gallery.world_breaks`, help «In the dock the grid scales with its height: 3 columns when tall, 4 below the first height, one sideways strip below the second (or in landscape). After the visitor pinches, only the strip break stays. Empty: 400 · 280 pt.»;
  - the same two under `places.the-wall.the-wall-s-media.changes-gallery-*` (help «… for this wall; empty inherits the App tab's»);
  - then `render_index.py`.

**Create:**
- `Media/Runtime/Service/MediaState.cs` (same file): `public sealed class GalleryFilter {string Kind = ""; TimeTag Period = null; string Order = GalleryFilterRule.Story;}` (session only, never saved).
- `Media/Runtime/Rules/GalleryFilterRule.cs` (pure): `Story = "story"`, `Oldest = "oldest"`, `Newest = "newest"`;
  - `Kinds(set, kindsOrder)` → `MediaKindsRule.Counts` (one source; no copy);
  - `ShowsKindFilter(set)` (≥ 2 kinds present), `HasTimeline(set, time)` (≥ 3 records with `MediaWhenRule.Date` ≠ "");
  - `Apply(set, filter, time, nowYear)` → records: kind (`KindOf`; "" = All) → period (below) → order (Story = the set's order; Oldest = `GalleryOrderRule.ByDate(items, r => MediaWhenRule.Source(r, time), nowYear)`; Newest = the dated ones of that list reversed, the undated after in the author's order);
  - `Fits(record, period, time)`: no period = true; a record with no `when` = false; else `TimeTagRule.Fits(time, MediaWhenRule.Tags(r, time), PeriodBarRule.Reading(period, time))`;
  - `IsAll(filter)` (no kind, no period: the Field-button's selected ring reads it in U-MD4b).
- `Media/Runtime/Rules/PeriodBarRule.cs` (pure):
  - `Points(set, time, audience, length)` → the Years axis's `TimeRule.Visible` stops that at least one record of the set fits, in axis order;
  - `HasInner(stop, time)` → the axis has a `TimeHighlight` with zoom stops whose `HighlightSpanOn` holds the stop's value;
  - `Reading(TimeTag period, time)` → a stop tag `{axis, stops:[id]}` = `TimePoint {axis: StopIndex}`; a moment tag `{zoom, stops:[id]}` = a `TimePoint` with `ZoomPosition(zoom, the stop's v)`; any other shape = null (all time). Eras (a span) come with the port (MD-349);
  - `State(stopId, wallStopId, chosenStopId)` → `Normal · Selected · Wall · WallSelected` (MD-155: gold = the wall's period, accent = chosen);
  - `Tap(filter, period)` → the new filter: the same period again = all time (MD-75 live part).
- `Media/Runtime/Rules/GalleryCollapseRule.cs` (pure): `enum Bar {Open, Collapsed, Over}`; `Next(Bar now, bool collapseOn, float scrollY, float lastY, Event e)` with `Event {Scroll, FieldTap, VeilTap}`: collapse off = Open; Open + a scroll down (more than 1 pt, `FadeEdgeRule`'s slack) = Collapsed; any state at scrollY ≤ 0 = Open; Collapsed + FieldTap = Over; Over + VeilTap or a scroll = Collapsed.
- `Media/Runtime/Rules/GridDensityRule.cs` (pure): `Columns(startColumns, scale)` = `round(startColumns / scale)` clamped 1-6 (spread = fewer, larger tiles; nearest snap); `MarkOnly(columns)` = columns ≥ 4 (MD-133: only the kind mark on small tiles).
- `Media/Runtime/Rules/GridScaleRule.cs` (pure): `enum Layout {Grid, Strip}`; `Of(bool inDock, float dockPt, bool landscape, int kitColumns, int pinned, float[] breaks)` → (Layout, columns):
  - on screen: Grid, `pinned > 0 ? pinned : kitColumns`;
  - in the dock: `landscape || dockPt < breaks[1]` → Strip; else `pinned > 0` → pinned; else `dockPt >= breaks[0]` → 3, else 4 (`DockTall = 3`, `DockLow = 4`, MD-248);
  - a pair that is not first > second reads as the framework's (400, 280).
- `Media/Runtime/Rules/MediaPreviewRule.cs` (pure): `Range(r)` → (from, to, unit): video/audio/animation = seconds, 0/0 = 0-3 s; model/panorama = yaw degrees, 0/0 = one slow turn 0-360; picture = none.
- **Tests** (`Media/Tests/EditMode/`): `GalleryFilterRuleTests`, `PeriodBarRuleTests`, `GalleryCollapseRuleTests`, `GridDensityRuleTests`, `GridScaleRuleTests`, `MediaPreviewRuleTests`; `MediaServiceTests` (+ Filter cases); `MediaWhenRuleTests` (+ `Tags`); `MediaKitRowsTests` (+ the two rows, real click).

## Data examples
- **Set (fixture):** `m1` picture `when [{"axis":"","stops":["s1755"]}]`; `m2` video `when [{"axis":"","from":"1700","to":"1760"}]`; `m3` animation, no `when`; `m4` picture with `then_now.now`; `m5` model `when [{"zoom":"h_quake","stops":["z0940"]}]`.
  - `Kinds` (kit order) = model 1 · animation 1 · then_now 1 · picture 1 · video 1.
  - Period `{"axis":"years","stops":["s1755"]}` → m1, m2 (1755 inside 1700-1760); m3 never (no `when`); m5 only with the moment `{"zoom":"h_quake","stops":["z0940"]}`.
  - Order Oldest → m2 (1700), m1 (1755), then m3, m4 (undated, the author's order); Newest → m1, m2, then m3, m4.
- **Scale:** dock 440 → Grid 3; 300 → Grid 4; 260 → Strip; landscape 500 → Strip; pinned 1 at 300 → Grid 1; pinned 1 at 260 → Strip; screen, kit 2 → 2; screen, pinned 5 → 5.
- **Density:** start 2, scale 2.0 → 1; scale 0.5 → 4; scale 0.25 → 6 (clamped 8 → 6); scale 1.1 → 2.
- **Kit:** `app/media.json` `{"gallery":{"collapse":"off","world_breaks":[420,260]}}` → Resolve: collapse off, breaks 420/260; a wall change `[300,320]` → notice, nothing written.
- **LivingRoom:** no `app/media.json` gallery keys and no records: a load and save writes nothing.

## Steps
1. **`MediaWhenRule.Tags`** + tests (the «"" = Years» reading in one place).
2. **Filter:** `GalleryFilter`, `GalleryFilterRule`, `PeriodBarRule` + fixtures; `CarouselRule.ListFor` through it (`CarouselRuleTests` unchanged).
3. **Columns + collapse + preview:** `GridDensityRule`, `GridScaleRule`, `GalleryCollapseRule`, `MediaPreviewRule` + fixtures.
   - **Planted break:** `GridScaleRule` ignores `pinned` → `GridScaleRuleTests` red; restore.
4. **State:** `MediaState.Filter` / `ColumnsPinned`, `MediaService.Filter` + `MediaServiceTests`.
5. **Editor rows + index**, `render_index.py`; the real-click tests; the walk.
6. The whole filter; copy the XML.

## Visual walk (Editor; **dark skin**; default width and 620 pt; `visual-check`)
1. 1.2.12 › Gallery: «Collapse on scroll» (On greyed as inherited) and «Breakpoints» (two cells, 400 · 280 greyed, pt) under «Columns». [yes/no]
2. Setting Breakpoints to 420 · 260 writes only `gallery.world_breaks [420, 260]` to `app/media.json` (diff shown), shows «Own · Reset», one Undo removes it. [yes/no]
3. 3.1.8 This wall changes: the same rows greyed with «inherits · the App tab»; 300 · 320 shows the notice and writes nothing. [yes/no]
4. At 620 pt: no clipped labels, the two cells and the (i) column aligned. [yes/no]

An ugly print blocks the commit.

## Tests (feature tier)
- **EditMode new:** `GalleryFilterRuleTests` (kinds order, only present, All, kind, period by stop / moment, no `when` only under all time, the three orders, `HasTimeline`, `ShowsKindFilter`), `PeriodBarRuleTests` (points by rank and fit, `HasInner` from a highlight with zoom stops, `Reading`, the four states, `Tap` again = all time), `GalleryCollapseRuleTests`, `GridDensityRuleTests`, `GridScaleRuleTests` (the table above), `MediaPreviewRuleTests`.
- **EditMode changed:** `MediaServiceTests` (+ Filter: the list, `Changed`, refused without a gallery), `MediaWhenRuleTests` (+ `Tags`), `MediaKitRowsTests` (+ the two rows by real click: set, Reset, the bad pair notice).
- **EditMode unchanged, must stay green:** `CarouselRuleTests`, `MediaKindsRuleTests`, `MediaKitRuleTests`, `WallTimeGalleryOrderRuleTests`, `GestureMapTests`, `PinchRuleTests`, `DockHeightRuleTests`.
- **Guards:** `RulePurityTests`, `AssemblyLevelTests` (Media → WallTime is downward: allowed), `DomainShapeTests`, `EditorRowBindingTests`, `StaticStateGuardTests`, `LiveSyncFieldMatrixTests` (the two kit fields: the Live push proven in U-MD3a carries them; add rows or reasons as MD-418/422).
- **Planted break:** step 3. Seen red once.
- **Filters:** check each class's namespace on disk (`TileStories.Editor.Tests.<Class>`); no CORE, no FULL.
- **Run rules:** heavy lock, ≥ 1.5 GB free; restart Unity if it has been up > 12 h; wait on the Editor log's `[TestRun] ended`; copy `TestResults.xml` after each run.

## See first
- `md2_media.html`: R6 («Filtrar: todos os tipos são a mesma grelha · pinça»: `m9_g_z1`, `m9_g_z4`), R12 («A doca que encolhe · pontos de quebra»: `m15_low_440`, `m15_low_300`, `m15_low_c`), R7/R8 (the When block: `m10_f_open`, `m11_f_open`), the doc final b rows «Painel de filtros», «Doca que encolhe» and d rows 1.2.12 › Gallery. Only for the numbers and states: no skin is built here.
- `decisions/time.md` (or the Time domain's decision file): stops, highlights and zoom stops as the Time domain defines them.
- **Code:** every file in «What exists».

## Out of scope
- **U-MD4b (skin, after LY-MD 2b + MD-388):** `MediaGalleryPage`, `GalleryFilterBar`, the Field-button and every word («All», «all time», «story order», «● 6 on the wall»), the period keys, the rail's fit by width (MD-322), timings and Reduce Motion (MD-323), sticky row (MD-337), the look rows (filter bar look, periods look, second line), the tile previews' image, the PlayMode scene tests, a period tap moving `TimeState`.
- **Eras** (MD-349: the Time/Words port first).
- **Timeline view** (U-MD5), **entries** (U-MD12), **tile flight** (U-MD10).

## Stop condition
Stop and report when any of these happens:
- All of the above is green in the copied XML, the walk is all yes, and LivingRoom `Data/` is clean.
- `CarouselRuleTests` or `WallTimeGalleryOrderRuleTests` change a result: revert and report (never edit an existing case to pass).
- The period filter needs a field on `TimeTag` or a new date type: stop and report it as a `[!]` (MD-348: no new date type).
- A guard goes red and needs a change outside these files: report it; do not widen.

## Report
`round-close`, plus:
- the ID checklist;
- the `GridScaleRule` table as built (height/landscape/pinned → layout, columns);
- the period reading per tag shape as built;
- the dark-skin print paths with each walk answer;
- the planted-break evidence;
- the XML paths;
- tokens used;
- learning notes.

Questions go in the report, each with your recommendation; then go on.
