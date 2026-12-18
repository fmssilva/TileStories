# U-MD6b · The item page, the skin: the page's App tab parts (part 1), then the item page for pictures (part 2) · L · skin (two worker rounds)
Brief for **two** worker rounds, one after the other (**Opus** both: part 1 moves the card's page head and page shell down to Services.Ui under every card fixture; part 2 builds the first Média page on screen and runs a data move on LivingRoom). Part 2 starts only when part 1 is committed.

Read it whole first. Then read:
- `U-MD6.md` (the packet, with its 12 and 13 Dec updates: binding where they differ; this brief is binding over both);
- `U-MD3.md` «Unity today» (the 3b pieces this block takes: `PageView`, `TsItemBar`; MD-570);
- `_ledger.md`;
- `proj_guides/domains/media/arquivo/decisions.md`: the lines below and MD-569..576 (this round's);
- `U-MD6a_go.md` (built de608b7: `MediaItemState`, `KindCommandsRule`, `CommonSlotsRule`, `PointTapRule`, `SeeThroughRule`, `FullViewRule`, `ItemFrameRule`, `InviteBlocksRule`, `MediaAddressRule`);
- `../U-AP1/` go-plans (built 00070d0, 3492475, 2d30a49: the path line and list, `AppMediaHost`, `MediaPathLink`).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1: Unity skin = the mockup; side-by-side sheet + diff list), `editor-rows` (the App tab rows), `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:**
- part 1: `python tools/ctx.py Card --focus Runtime/Elements Runtime/Sheet/Screen` · `python tools/ctx.py Services --focus Runtime/Ui` · `python tools/ctx.py AppShell --focus Runtime`
- part 2: `python tools/ctx.py Media --focus Runtime/Rules Runtime/Service Runtime/Page Editor` · `python tools/ctx.py Services --focus Runtime/Ui/Components` · `python tools/ctx.py Card --focus Runtime/Elements Runtime/Rules/Elements`

Never a bare `ctx.py Media`; never raise a cap.

**Runs after** U-MD7a (6250fb1) and U-AP1c (2d30a49). One Unity owner at a time; nothing else in Unity while it runs.

## Look reference (`tools/sheet.py`; the mockup is the skin, never the Lab)
- Canonical prints (`proj_guides/domains/media/screens/screens.json`): **md-09** (wide picture: the base page, the head), **md-12** (tall photo), **md-07** (then and now), **md-16** (points and the entry card), **md-17** (Coming soon), **md-19** (path list on an item), **md-23** (Full view and See through).
- Sheet: `python tools/sheet.py proj_guides/domains/media/screens/screens.json --unity-dir <your prints> --out <scratch> --only md-09,md-12,md-07,md-16,md-17,md-19,md-23`. Each sheet + its diff list goes in the report.
- **Heads (MD-572):** md-12, md-16, md-17 and md-23 carry the old head («Photo · 1662» as a subtitle; md-17 a D-form path). Read their head as md-09's: ✕ · the title over «Home › <place> › Media» (level 3+) · Screen ‖ Wall · ‹; type · date on the panel's 1st line. The rest of each print stands.
- Looks + formats: `_media.md` §1 per screen (`ly_is_wide_*`, `ly_is_then_*`, `ly_full_*`). Premium light phone portrait first; the four looks after.
- **No current print:** the See through ruler state (md-23 shows Full only); the tablet 60 % column (MD-33/390); the Coming soon page in the world (MD-490, U-MD10). Build those from the lines; their walk answer is «no print: lines X» and the report lists them.

## Goal
**Part 1 · the page's App tab parts (no change on the card):**
- `PageTopBar` moves down to Services.Ui and becomes the **Panel bar**'s head form (MD-482; gradient top 90 → 0 %, opaque, glass); the card's pages stay its client. Precedent: AP1b moved `PathLineView` down for the same reason.
- The generic shell of `TakeoverView` (head + page area + the path list + held media) becomes **`PageView`** (Services.Ui, MD-226); `TakeoverView` keeps the card's chips strip and words and is `PageView`'s client.
- **`TsItemBar` + `ItemBarRule`** (MD-247/272): the 66 pt bar: Guide button 1st · thumbs (current ringed) · «n of N» (the open list; filtered = «2 of 5»); tap/swipe = next item.
- **Chevron** family (MD-483), **States › Empty «Coming soon»** (MD-489), **Point marker** (MD-405, the hotspot pin promoted).
- Each new part gets its App tab row (1.2.x) and its Component Gallery page.

**Part 2 · the item page:**
- `MediaItemPage` + `MediaItemPanel` (Media/Runtime/Page): two floors (MD-475), base bar with four fixed slots (MD-476), labels always shown (MD-478), panel 1st line = type · date (MD-554/281), the head per MD-567.
- Kinds this round: photo (wide, tall), then and now (Slide ‖ Fade), points + the raised entry card (MD-484/485), Full (MD-529 rules), the See through ruler, Coming soon (MD-488).
- Opened by AppShell (`AppMediaHost`, MD-571). The card gallery keeps `PictureViewer` until U-MD12.
- Merges (MD-311, MD-530): `MediaFrame` → client of `TsMediaFrame`; `ZoomPanSurface`'s pinch → `PinchRule`; `ElementMediaRule.FrameAspect` → delegates to `ItemFrameRule` (same numbers).
- The **before_after** `MediaRecordsMove` run on LivingRoom (MD-303): dry run, run, diff.
- Editor: the 1.2.4 «The path» row moves under Panel bar (MD-553); 1.2.12 General rules gains «the path» and «a page that comes back» (MD-511).

**Not here:** the time kinds (U-MD7b), 3D/360 (U-MD8b), the gallery skin (U-MD4b), the sheet/dock page and `TsOrnament` (U-MD3b), Lay it on the wall / world page (U-MD10), the Guide's Mini position (MD-569, U-MD15), the card's entries to Média (U-MD12).

**Done =**
- part 1: every card page fixture green and identical before/after (prints of the card's full-screen pages: same pixels within the sheet's threshold); the new parts in the Component Gallery with their rows;
- part 2: the sheets for md-09, 12, 07, 16, 17, 19, 23 with diff lists all «matches» or a named [!]; the walk all yes; the before_after diff on LivingRoom; fixtures green in the copied XML.

## Decisions (verbatim; tick each in the plan: applied / later block / [!])
- [ ] MD-570 · O U-MD6b leva a parte «página do item» do U-MD3b (nada dela está construído: `PageView`, `TsItemBar`, Panel bar, Chevron) e parte-se em duas rondas num só `U-MD6b_go.md`: **parte 1 peças da tab App** (sem mudança no cartão: o `PageTopBar` desce do Card para o Services.Ui como forma de cabeça da Panel bar, MD-482, o cartão cliente, como o `PathLineView` no U-AP1b; o casco genérico do `TakeoverView` = `PageView` no Services.Ui, MD-226, o `TakeoverView` do cartão cliente com os chips e as palavras do cartão; `TsItemBar` + `ItemBarRule`, MD-247/272; a família Chevron, MD-483; States › Empty «Coming soon», MD-489; Point marker, MD-405) · **parte 2 a página** (`MediaItemPage` + `MediaItemPanel` na Média; foto larga/alta, então e agora, pontos e entrada, Full, régua See through, Coming soon; as fusões `MediaFrame`→`TsMediaFrame`, `ZoomPanSurface`→`PinchRule`, `ElementMediaRule.FrameAspect`→`ItemFrameRule`; o movimento before_after, MD-303); o U-MD3b fica com a página da folha, a doca, a cabeça fina do `TsSheet`, o lugar no mundo e o `TsOrnament` · líder Média (MD-L2) · U-MD6b
- [ ] MD-571 · A página do item no ecrã é aberta pelo AppShell (`AppMediaHost`, que já liga o porto e o caminho): `MediaService.Open` → o host monta a `MediaItemPage` (dona: Média); o cartão nunca a hospeda; o bloco galeria do cartão mantém o `PictureViewer` até ao U-MD12 (entradas) · líder Média (MD-L2) · U-MD6b
- [ ] MD-572 · Prints de referência com a cabeça antiga (md-12, md-16, md-17, md-23: «Photo · 1662» na cabeça, caminho D no md-17) leem-se com a cabeça do md-09 (caminho «Home › lugar › Media» a partir do 3.º nível, tipo · data na 1.ª linha do painel; MD-554, MD-567, que ganham ao MD-486); o resto de cada print vale tal como está · líder Média (MD-L2) · U-MD6b/7b/8b
- [ ] MD-226 · Pares «página no ecrã ↔ página no mundo»: recomendado A «Uma página, dois lugares»: o mesmo modelo de página nos dois sítios, com a mesma cabeça (✕ · Screen ‖ Wall · ⌄), as mesmas linhas na mesma ordem (filtro, carrossel) e a mesma barra em baixo; só a média muda de sítio (moldura ↔ azulejos) e a folha desce. B = a doca própria da R10 (abas no topo da doca, fita, cápsula) e C = «a página sem a moldura» (as linhas todas na doca) = analisadas · Editor 1.2.8 Page templates › cada modelo › Places (Screen · World) · código `PageView` + `PagePlace {Screen, World}` (Services/Runtime/Ui/Screens) · rec. · MD14 (pedido principal dele)
- [ ] MD-247 · Barra de itens (comentário 1): recomendado A «a barra de itens em baixo», no lugar e com a altura da barra do cartão (66 pt): Botão Guia 1.º · miniaturas (o atual com aro) · «n of 12»; tocar/deslizar = item seguinte; na página do item substitui a barra do cartão (‹ na cabeça volta à lista e a barra do cartão volta); a mesma no ecrã e no mundo; B carrossel no topo (R11), C só ‹ n of 12 ›, D fita debaixo da média = analisadas · Editor 1.2.4 Components › Item bar (novo, = moldura da Nav bar) · 1.2.8 Page templates › Item page › Item bar (Bottom (default) · Top · Arrows only) · código `TsItemBar` (Services/Runtime/Ui/Components/Nav) + `ItemBarRule` (puro: itens, atual, janela visível) · dados nada novo (a lista = o conjunto da página); visitante (sessão) `item_at` · rec. · MD15 (comentário 1; muda MD-229 carrossel no topo)
- [ ] MD-272 · Página do item: a cabeça diz tipo · data («Photo · 1662»); a barra de itens conta a lista aberta («3 of 12», com filtro «2 of 5»); o nome do filtro só no Field-botão da galeria (sai o subtítulo «All · 1700 · 3 of 12» do MD-136) · rec. · MD-FINAL (conflito MD-136 ↔ MD-247)
- [ ] MD-482 · Novo elemento da tab App «Panel bar» (1.2, de TsTopBar): barra de cima ou de baixo de página, painel ou dock; superfícies Gradient (cima 90 → 0 %, baixo 0 → 90 %) · Opaque · Glass; usos: cabeça da página do item (deixa a cápsula, afina MD-58/95/229), topo do cartão DC (TsTopBar «fade» hoje), cabeça do dock e das páginas cheias (Opaque), Full e aba no mundo (baixo Gradient), barra base dos comuns (baixo Opaque + linha); barra de itens e de navegação ficam com a moldura · rec. · MD18
- [ ] MD-483 · Nova família «Chevron» da tab App (1.2), definida uma vez: Primary (disco, aresta, raised: abrir/fechar painel ou página) · Secondary (face 40 %, sem aresta nem sombra: abrir uma linha, os filtros; = MD-336/392) · Alert (anel dourado + brilho que respira 1,6 s: direção do contentor do mundo); a Sub-row reutiliza-se por variantes Raised (aberta, linha de acento) e Sunk (dentro de outra), com o chevron Secondary · rec. · MD18
- [ ] MD-489 · Novo elemento da tab App States › Empty, forma «Coming soon» (pílula dourada clara + ilustração do tema); serve a Média e qualquer alvo ainda por publicar · rec. · MD18
- [ ] MD-405 · Marcador = novo elemento da tab App «Point marker» (1.2.4) = o pino do bloco hotspot promovido: disco numerado na cor da Secção, anel branco, alvo 44 pt; com link = o distintivo (seta do `HotspotPinRule`); escolhido = anel accent; igual na foto, vídeo (no seu momento), 360, 3D e parede; 360 → 360 do mesmo grupo = forma caminho (seta + nome) automática · rec. · MD17
- [ ] MD-475 · Página do item, dois andares (versão R «painel base com linha», dev 12 dez): em cima a média e os comandos dela (barra de tempo, capítulos, transporte, See through, Parts, Tour); uma linha em degradê; em baixo a barra base com os comuns (Animate, Compose, On the wall, Full); afina MD-387 (B fica a base), substitui MD-253/254 «uma linha quando cabe» · rec. · MD18
- [ ] MD-476 · Barra base = 4 lugares fixos encostados à direita: On the wall e Full nunca mudam de sítio; o que falta deixa o lugar vazio (afina MD-98); premium: placa com --ts-glass-volume + sombra funda, discos raised, On the wall anel dourado + brilho; V1..V5 só registadas, sem opção no Editor · rec. · MD18
- [ ] MD-478 · Rótulos dos botões sempre visíveis (NN/g Icon usability); nunca escondidos ao fim de 15 s; opção «When they fit» só nos casos estreitos (5+ botões, coluna de tablet): ícone + palavra no toque longo, a ajuda da 1.ª vez dá-lhes nome (MD-242); Editor 1.2 Buttons › Labels: Always (default) · When they fit · rec. · MD18
- [ ] MD-484 · Tocar num ponto (substitui MD-406): nenhum rótulo por cima; o número fica Selected, cantos dourados na área (DC-173), o painel rola (300 ms, mola) até «In this picture · N» e abre a entrada como cartão elevado opaco (raised) com lupa (recorte), nome, texto e a pílula do link (MD-205); painel em baixo sobe a meio; 2.º toque fecha; tocar na entrada centra o ponto; igual no mundo (painel debaixo da peça) · rec. · MD18
- [ ] MD-485 · As listas «In this picture» / «On the model» = List row da tab App com número + lupa; `item.point_label` (MD-433) ganha o valor «entry» (default); controls · point · panel ficam opções do 1.2.12 Media kit · rec. · MD18
- [ ] MD-488 · «Ainda não existe» (substitui MD-408 nota no sítio; MD-409 Nearest fica): abre a página do alvo; a média mostra V1 «O azulejo em falta» (grelha de azulejos com um lugar dourado tracejado e um azulejo a chegar, 1,2 s de 6 em 6 s, parado com Reduce motion); o painel: COMING SOON · «<nome> is still on its way» · o que há perto · CTA para o pai mais próximo + Back · «The link came from …»; V2 «O Azu procura» e V3 «Moldura à espera» registadas · rec. · MD18
- [ ] MD-281 · Subtítulo da página do item = tipo · data; nas médias com tempo + a duração («Photo · 1662», «Video · today · 0:55», «Audio · 1580s · 3:11», «3D model · c. 1700», «360° · c. 1700», «Animation · 1662 · 0:20», «Then & now · c. 1750 · today»); o título diz o que se vê; os capítulos ficam na barra do tempo · afina MD-272 · rec. · LY-MD (12 dez)
- [ ] MD-554 · MD-281 (tipo · data) vai para a 1.ª linha do `MediaItemPanel` no U-MD6b; o `PageTopBar` de hoje não tem subtítulo (nada a tirar); o U-MD6b nunca põe subtítulo na cabeça · líder Média · U-MD6b
- [ ] MD-567 · Caminho na Média (NB-95): a galeria (nível 2) não tem caminho; o item (nível 3+) mostra «Home › lugar › Media» na cabeça; o tipo · data fica na 1.ª linha do painel (MD-554) · líder MD-F · U-MD6b
- [ ] NB-95 · O caminho só aparece a partir do 3.º nível: cartão (1) e secção/página da secção (2, ex.: Media) sem caminho; um item ou página dentro dela (3+) mostra-o. Afina NB-81 («sempre») e NB-68.
- [ ] MD-553 · Editor do caminho: a linha só de leitura «The path» entra no U-AP1b em 1.2.4 (sempre fora das bases · 20 páginas · o início fixo ≤ 30 % · só esta visita); muda para debaixo da Panel bar quando o U-MD6b a construir (MD-482); a referência em 1.2.12 › General rules = U-MD6b (MD-511) · líder Média · U-AP1b
- [ ] MD-511 · Editor: nada novo; a Média lê 1.3.4 Mini position e 4.3 The guide on a card; 1.2.12 Media kit › General rules (read only) ganha «the path» e «a page that comes back»; teto 40 % = `guide.json › panel.world_max` (U-MD15) também no ecrã · rec. · MD19
- [ ] MD-311 · Regra «reutilizar e fundir» (Dev 12 dez) aplicada aos duplicados do código: moldura = `TsMediaFrame` (o `MediaFrame` do cartão passa a cliente, DC-224, U-MD6); pinça = `PinchRule` (o `ZoomPanSurface`/`ZoomPanRule` leem-no, U-MD6); reprodução = `MediaService` (o `CardSoundRule` passa a `PlaybackRule` no U-MD1, os coordenadores entram no U-MD7); cartão na parede = o `CardOnWallView` cresce para anfitrião da World page (U-MD3); folha = `TsSheet` (U-MD3) · rec. · U-MD packets (Dev 12 dez) · U-MD1/U-MD3/U-MD6/U-MD7
- [ ] MD-530 · O `ZoomPanRule` passa do Card para a Média (mesma API, os seus testes mudam de casa sem mudar); a pinça do `ZoomPanSurface` para o `PinchRule` e o `MediaFrame` cliente do `TsMediaFrame` ficam para o U-MD6b, atrás de prints antes/depois · líder Média (MD-311) · U-MD6a/U-MD6b
- [ ] MD-303 · Audio Guide e Antes/depois → registos num movimento único do Editor (`MediaRecordsMove`, como o `WorldDocumentMove`), corrido no bloco que muda a vista (U-MD6 então e agora, U-MD7 áudio), nunca antes; o U-MD1 dá só o esquema e o ensaio (o `WallDataMigrator` migra um ficheiro de cada vez e não cria registos) · rec. · U-MD packets (auditoria; afina MD-110 e o plano) · U-MD1
- [ ] MD-33 · Tablet: o visualizador abre num painel central a 60 % de largura com Media glass à volta (ponto de quebra geral, sem esperar sessão) · rec. · MD3
- [ ] MD-390 · Tablet ao alto, página do item: a página do telemóvel ×1,2 (letra e controlos, LY-03) na coluna de 480 pt (MD-33); o painel acaba onde acabam as palavras, nunca passa a barra de itens · rec. · LY-MD (12 dez)
- [ ] MD-569 · O Mini do Guia nas páginas da Média = o Mini e os painéis do domínio Guia/DC, sem esqueleto novo. Posição pelo espaço: página no ecrã com espaço → o Mini assenta acima da barra (a barra fica); página no mundo / doca com pouco espaço → o Mini fica sobre a barra principal (toma o lugar dela). Regra única de posição, dona = o anfitrião do painel do guia (GuidePanelHost) · dev 13 dez · U-MD15
- [x] DC-310 · Com o Mini do guia (ou o painel a flutuar) sobre o cartão, a barra do cartão fica e o Mini/painel assenta por cima dela; a barra não se esconde com o scroll enquanto o guia flutua (LY2 s04/s07/s08, LY2-09; substitui DC-141) · Arquiteto GO Q3 · U-DC23

### How the lines land here
- **Card hero (DC-324, dev 13 Dec):** this block does not change the card's hero or its Half height; part 1's before/after card prints are taken on the card as it is at the round's start (if U-DC27 lands first, its new ~388 pt head is the «before»).
- **Applied, part 1:** MD-570 (split), MD-482 (head form only; bottom form = `TsItemBar`'s surface), MD-226 (`PageView`), MD-247/272 (`TsItemBar`), MD-483, MD-489, MD-405.
- **Applied, part 2:** MD-571, MD-572, MD-475/476/478, MD-484/485, MD-488, MD-281 → MD-554 (panel line), MD-567 + NB-95 (head path), MD-553, MD-511, MD-311 + MD-530 (merges), MD-303 (before_after), MD-33/390 (tablet).
- **Later:** MD-569 wiring (U-MD15); MD-490 (Coming soon in the world, U-MD10); the time rows (U-MD7b); 3D/360 stage (U-MD8b); MD-486/487 read as overridden by MD-567 (no subtitle; the path is AppShell's line, its own fit).
- **MD-569 (dev 13 Dec; replaces MD-566 and the «replaces the bar» of MD-501):** the Guide's Mini on Média pages = the Guide/DC Mini and panels, no new skeleton; position by space, one rule, owner = the guide panel's host (`GuidePanelHost`), wired in U-MD15. Impact here:
  - the screen item page has room → the Mini will sit **above** `TsItemBar` (the bar stays): `TsItemBar` never hides itself and the panel's lowest stop is computed from one bottom inset the host sets (bar top, or bar top − Mini height when the Guide floats); MD-390's «never passes the item bar» holds;
  - this round builds no Mini logic and no Guide code; only that one inset value, so U-MD15 plugs in without touching the page.

## What exists (read before planning; «existe: <owner>» / «nada encontrado: <searches>»)
| Piece | State |
|---|---|
| `PageTopBar` (102 lines: ✕ · title over `PathLineView` · Where disc · ‹/⌄) | existe: Card/Runtime/Elements; uses only Services → moves clean |
| `TakeoverView` (296: head, chips strip, own `ScopedMediaSource`, path lines) + `ITakeoverPage`/`TakeoverPageDrawer` (IBlockView.cs) | existe: Card/Runtime/Sheet/Screen; Card deps = chips, `CardStrings`, `CardIcons`, `CardTokens`, `CardPath`, `BlockFullView` |
| `PathLineView`, `PathListView` | existe: Services/Runtime/Ui/Path (U-AP1b) |
| `TsTopBar` (fade/glass/over-media), `TsNavBar`, `TsListRow`, `TsList`, `TsButton`, `TsNotice`, `TsMediaFrame` (96) | existe: Services.Ui |
| `MediaFrame` (101), `PictureViewer` (51), `ZoomPanSurface`, `ElementMediaRule` (34) | existe: Card |
| `PinchRule`; `ZoomPanRule` | existe: Services; Media (MD-530) |
| U-MD6a rules, `MediaItemState`, `MediaService.Open/Follow`, `MediaRecordsMove` (142) | existe: Media |
| `AppMediaHost` (124), `MediaPathLink` | existe: AppShell |
| `HotspotPinRule` (the pin's arrow badge) | existe: Card |
| `PageView`, `TsItemBar`, `ItemBarRule`, `TsPanelBar`, Chevron, Point marker, Coming soon/Empty, `MediaItemPage`, `MediaItemPanel` | nada encontrado: `class PageView\|TsItemBar\|ItemBarRule\|TsPanelBar\|TsChevron\|TsPointMarker\|TsEmptyState\|MediaItemPage\|MediaItemPanel` under `Framework/**` |
| App tab rows: Item bar, Panel bar, Chevron, Point marker, States › Empty | nada encontrado in `EditorIndex.json` (1.2.4 has the-path, mini-player, show-frame, read-along, avatar-button) |

## Files
**Part 1**
- move: `Card/Runtime/Elements/PageTopBar.cs` → `Services/Runtime/Ui/Components/Page/PageTopBar.cs` (namespace `TileStories.Services.Ui`; .meta GUID kept). Card call sites change their `using` only.
- create: `Services/Runtime/Ui/Components/Page/PageView.cs` (the shell: head = `PageTopBar`, page area, `PathListView`, held media count); `TsPanelBar.cs` (surfaces Gradient · Opaque · Glass, top/bottom); `TsItemBar.cs`; `TsChevron.cs` (Primary · Secondary · Alert); `TsPointMarker.cs`; `TsEmptyState.cs` (form «Coming soon»); `Services/Runtime/Ui/Rules/ItemBarRule.cs` (pure: list, current, filter → thumbs window, «n of N», next/previous).
- change: `Card/Runtime/Sheet/Screen/TakeoverView.cs` → builds on `PageView` (chips + card words stay); `Card/Runtime/Rules/.../HotspotPinRule` reads the marker's shape from `TsPointMarker` (one shape).
- Editor: App tab rows for each part (`editor-rows`), Component Gallery pages (`Services/Dev/ComponentGallery`).

**Part 2**
- create: `Media/Runtime/Page/MediaItemPage.cs` (floors, base bar, kind row, head), `MediaItemPanel.cs` (stops, 1st line, invites, «In this picture · N» list, entry card), `Media/Runtime/Page/Pieces/PicturePiece.cs` (wide/tall in `TsMediaFrame` by `ItemFrameRule`), `ThenNowPiece.cs`, `SeeThroughRuler.cs`, `ComingSoonPiece.cs` (V1 grid).
- change: `AppShell/Runtime/AppMediaHost.cs` (mount the page on Open; Back/✕ through the router as today); `Card/Runtime/Elements/MediaFrame.cs` (client of `TsMediaFrame`); `Card/Runtime/Sheet/Screen/ZoomPanSurface.cs` (pinch from `PinchRule`); `Card/Runtime/Rules/Elements/ElementMediaRule.cs` (`FrameAspect` delegates to `ItemFrameRule`, constants kept).
- data run: LivingRoom before_after blocks → records (`MediaRecordsMove`, MD-303).
- Editor: 1.2.4 «The path» row moves under Panel bar (index node + counts); 1.2.12 General rules text (MD-511).

## Shapes
```csharp
// Services.Ui
public static class ItemBarRule {
    public readonly struct Bar { public readonly int First, Count, Current; public readonly string Words; } // Words = «3 of 12»
    public static Bar Of(int listCount, int current, int thumbsThatFit);
    public static int Next(int current, int count, int step); // clamps, never wraps
}
// Media
public sealed class MediaItemPage {               // one per stack level; reads MediaItemState, never holds its own copy
    public MediaItemPage(MediaService media, MediaRecord record, MediaItemState state, PageView view);
}
```

## Steps
**Part 1**
1. Prints of every card full-screen page before (the full view, the takeover pages in `CardGalleryTests.*` and `PoiCardFullViewSiblingsSceneTests`).
2. Move `PageTopBar`; `PageView` from `TakeoverView`; card prints after: identical. Card EditMode + PlayMode green **before** any new part.
3. `ItemBarRule` + tests; `TsItemBar`, `TsPanelBar`, `TsChevron`, `TsPointMarker`, `TsEmptyState`; gallery pages + rows.
4. Commit point (the Architect commits). Report part 1.

**Part 2**
1. `MediaItemPage` + panel on `PageView`, opened by `AppMediaHost`; photo wide → sheet md-09 first; then tall (md-12), then and now (md-07), points (md-16), Full + See through (md-23), Coming soon (md-17), path list (md-19).
2. Merges (`MediaFrame`, `ZoomPanSurface`, `ElementMediaRule`) with card prints before/after.
3. before_after move: dry run, run, diff (`Data/` touched only by the move).
4. Editor rows; tablet 60 % column.
5. Visual walk, then tests.

## Visual walk (`visual-check`; Premium light phone portrait first)
1. md-09: head ✕ · title over «Home › The Ribei › Media» · Screen ‖ Wall · ‹; two floors; base bar four slots right-aligned, On the wall gold ring; panel 1st line «Photo · 1662». [sheet]
2. The gallery (level 2) shows no path; the item (3) shows it. [prints ×2]
3. md-12 tall: frame by `ItemFrameRule`, blur fills. [sheet]
4. md-07: years, handle, Slide ‖ Fade; See through ruler at 50 %; ✓ / tap / 4 s close it. [sheet + frames]
5. md-16: a point tap → Selected + gold corners, panel scrolls (300 ms) to «In this picture · 2», raised entry card; same point again = none. [sheet + frames]
6. md-23: Full, commands 2 s then hide; tap shows them. [sheet + frames]
7. md-17: Coming soon, V1 grid 1.2 s every 6 s; Reduce Motion = still. [sheet]
8. md-19: the path list on an item. [sheet]
9. Item bar «3 of 12», filtered «2 of 5»; swipe = next. [prints]
10. Card full-screen pages before/after part 1 and the merges: identical. [diff]
11. Four looks + tablet portrait (column 480 pt, MD-390). [prints]

## Tests (feature tier)
- **EditMode, new:** `ItemBarRuleTests`, `MediaItemPanelTests` (1st line words per kind, stops), `MediaRecordsMoveBeforeAfterTests` (the LivingRoom dry-run lines).
- **EditMode, kept:** `BlockFullViewTests`, `FullViewSiblingsSheetTests`, `ElementMotionRuleTests`, `ItemFrameRuleTests`, `ZoomPanRuleTests`, `PointTapRuleTests`, `SeeThroughRuleTests`, `FullViewRuleTests`, `MediaRecordsMoveTests`, `MediaServiceTests`, `RenderTargetGuardTests`, `RulePurityTests`, `AssemblyLevelTests`, `EditorRowBindingTests`.
- **PlayMode, new:** `MediaItemPageSceneTests` (real taps: point, same point, See through ✓, Full show/hide, item bar swipe, ‹ back through the router).
- **PlayMode, kept:** `PoiCardFullViewSiblingsSceneTests`, `CardStoryMediaGalleryTests`, `PoiCardTapZoomTests`, `AppPathSceneTests`, `DcScreensPrintsTests`, `ComponentKitViewTests`, `MediaServiceSceneTests`.
- **Planted break, seen red once:** `ItemBarRule.Of` counts the unfiltered list → `ItemBarRuleTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.ItemBarRuleTests","TileStories.Editor.Tests.MediaItemPanelTests","TileStories.Editor.Tests.MediaRecordsMoveBeforeAfterTests","TileStories.Editor.Tests.BlockFullViewTests","TileStories.Editor.Tests.FullViewSiblingsSheetTests","TileStories.Editor.Tests.ElementMotionRuleTests","TileStories.Editor.Tests.ItemFrameRuleTests","TileStories.Editor.Tests.ZoomPanRuleTests","TileStories.Editor.Tests.PointTapRuleTests","TileStories.Editor.Tests.SeeThroughRuleTests","TileStories.Editor.Tests.FullViewRuleTests","TileStories.Editor.Tests.MediaRecordsMoveTests","TileStories.Editor.Tests.MediaServiceTests","TileStories.Editor.Tests.RenderTargetGuardTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.EditorRowBindingTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.MediaItemPageSceneTests","TileStories.Tests.PoiCardFullViewSiblingsSceneTests","TileStories.Tests.CardStoryMediaGalleryTests","TileStories.Tests.PoiCardTapZoomTests","TileStories.Tests.AppPathSceneTests","TileStories.Tests.DcScreensPrintsTests","TileStories.Tests.ComponentKitViewTests","TileStories.Tests.MediaServiceSceneTests"]`
  - Check each name's namespace in its file before the run; a test that does not exist under that name = fix the filter, never drop it.

## Out of scope
U-MD7b (video, audio, animation pieces, the Mini's Media face), U-MD8b (3D/360), U-MD3b (sheet page, dock, `TsOrnament`, world place), U-MD4b (gallery), U-MD10 (Lay it on the wall, world page, MD-490), U-MD12 (card entries, `PictureViewer` retirement), U-MD15 (MD-569 wiring, the Guide in Média).

## Stop condition
- Part 1: stop and report when the card prints are identical and the new parts are in the gallery with rows; any card fixture that changes result = revert that step and report (never edit a case to pass).
- Part 2: stop and report when the seven sheets, walk, move diff and XML are done.
- A print cannot be matched (look adaptation needed) = stop that screen, ask (`visual-check` §1), go on with the others.
- A merge changes a card number = leave that merge, note it, go on.

## Report
`round-close`, plus: the ID checklist; the move table (from → to, GUID kept); the card prints before/after; per screen its sheet path and diff list; screens built with no print; the before_after diff; the planted-break evidence; the XML paths; learning notes.

## Open questions (recommendation taken; go on)
1. `PageView` home: Services.Ui (rec.; every domain's page) vs AppShell. Rec. Services.Ui, as `PathLineView`.
2. `TsItemBar` thumbs past the screen: window around the current (rec.) vs a scroll strip. Rec. window (`ItemBarRule.Of`).
