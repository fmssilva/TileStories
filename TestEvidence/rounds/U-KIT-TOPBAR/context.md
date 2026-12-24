# Context: U-KIT-TOPBAR (generated: `python tools/ctx.py --round U-KIT-TOPBAR`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/Media/Runtime/Page": "6b6cf5a133d1", "card:code:TileStories/Assets/Framework/Media/Runtime/Rules": "3d5a49dc1e8c", "card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page": "4aedaae5009e", "card:ed:1.2.9": "acfec072eba7", "card:kit parts": "f07ed27828e5", "pack": "84397157bf97", "proj_guides/domains/media/_media.md#3": "0760f58e57e0"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: proj_guides/domains/media/_media.md S3.
- Owners named: 12; names that resolve to nothing: 0.
- Bytes per card: L0 4519, rules 1771, L1 Media 4345, kit 4055, app-tab rules 6177, code:Framework/Media/Runtime/Page 416, code:Framework/Services/Runtime/Ui/Components/Page 1376, code:Framework/Media/Runtime/Rules 476, kit parts 1272, ed:1.2.9 2004, kit parts in Paths 2759, test fixtures 1104

# L0 project (always; 5 dimensions, one line a node; descend: `ctx.py --level L1 <Domain>`, `--level L2 <id>`)

## code `TileStories/Assets/Framework/<Domain>` (.cs files; ids `code:<path>`)
- Album (0; no asm) the album, keepsakes and What next (M11): today only its interface words
- AppShell (136; AppShell L15) the composition root: what names every owner
- Card (428; Card L8) the card: sheet, blocks, elements, navigation, media viewers, audio, video, preview, AR placement
- DevTools (27; DevTools) assembly TileStories.DevTools (Editor and development builds only, namespace TileStories.DevTools): the...
- Feedback (24; Feedback L14) consent, opinion and corrections, the study's surveys (M13): the questionnaire engine, its rules and words
- Find (40; Find L7) the one finder: the search index, query state, filter, results and the minimap
- Games (0; no asm) the wall's games (M7): today only its interface words
- Geo (4; Geo L6) the city and its map layers (M9); since M4 the wall's georeference record (geo.json) and its site handed...
- Guide (87; Guide L9) the guide (_6.10_Guide_Kit; born in M1 with one tour step): the tour, its voice packs; later the dock, the...
- Media (182; Media L7) the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's...
- PoiEditor (253; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (564; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (83; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
- Wall (312; Wall L4) the painted wall in AR: config, session, tracking, markers, selection
- WallTime (79; WallTime L5) the wall's time (`_6.6_M1_WallTime_Kit`): the axes and stops, the one TimeState, the time control, the...
- Apps/: LivingRoom the only wall with real content; the dev... . Panorama the printed Panorama dev wall (PW1, _6.5_Panorama_Dev_Wall/printed_dev_wall/HANDOFF.md): three...

## editor tabs (ids `ed:<number>`; EditorIndex.json, rules: skill editor-rows)
- 0 Editor tools: Outside the tabs: Undo and Redo, the wall picker and...
- 1 App: The app around every wall: profiles, the design system, the...
- 2 Marker Config: How markers look and behave: the looks every wall shares...
- 3 Places: The wall, its zones and its POIs, one list each,...
- 4 Detail Card: The design every card and page follows. A place's blocks...
- 5 Library: All the wall's media, one record each, the media looks,...
- 6 Experiences: Routes, games, moments and stories across places, in an order...
- 7 Guide: The mascot and everything it says or does on its...
- 8 Languages & Terms: The wall's languages and its shared words. Every other word...
- 9 Publish: Is this wall ready, and what stops a build: every...

## design: the App tab kit (ids `kit:<Part>` or `kit:L<n>`; kit.md; Editor 1.2.2-1.2.6 = L1-L5)
- L5 page skeletons 4 . L4 components 48 . L3 elements 17 . L2 lines and type 10 . L1 surfaces 15
- a page = an L5 skeleton + the largest parts + data; only L1-L2 hold look values (tokens); a missing part goes into the kit first

## data families (ids `data:<family>`; one JSON a document under `Apps/<Wall>/Data/`; [owner])
- app.design=app/design.json [Services] . app.feedback=app/feedback.json [Feedback] . app.media=app/media.json [Media] . app.on-tap=app/on-tap.json [Wall] . app.policy=app/policy.json [Services] . app.profiles=app/profiles.json [Services] . app.screens=app/screens.json [AppShell] . app.world=app/world.json [Wall] . card=card.json [Wall] . card-library=card-library.json [Wall] . eras=eras.json [WallTime] . feedback=feedback.json [Feedback] . geo=geo.json [Geo] . guide=guide.json [Wall] . markers=markers.json [Wall] . media-kit=media-kit.json [Media] . place=places/<id>.json [Wall] . terms=terms.json [Wall] . time=time.json [WallTime] . wall=wall.json [Wall] . wall-life=wall-life.json [Wall] . words=words/card.json [Wall] . world=world.json [Wall]

## settings (ids `set:<key>`; the registry)
- 1 Look and reading [Services]
- 2 The guide [Guide, Services]
- 3 The wall [Wall]
- 4 Sound and motion [Services]
- 5 Media (remembered on their screen) [Media]
- 6 Your visit [Find, Services]

# Rules you will be checked on (round_check, on every file the round changes; generated from its checks)

- paths: every file changed since Base sits inside the round's Paths (a .meta is free; a file another open round's Paths own is a note)
- links: a code file (.cs, .uss, .uxml) added or changed since Base: a header comment, its line 1 at most 12 words (its line in the map)
- links: a new folder with files: its row in tools/notes/<Domain>.tsv (what it holds + what does not go there), at most 40 words (80 for a domain or wall root); a deleted folder: its row deleted
- comments_check: a .cs file changed since Base: comments only in its header (at most 3 lines, before the first type); none after code on a line; `// EXTERNAL:` lines are the one exception
- kit_lint: Kit-use lint without Unity: no colour/alpha/look literal in the kit's components, the demo pages and the domain pages.
- token_lint: Token-name lint without Unity: every `--ts-*` defined once, only allowed prefixes, the old (pre-level) names still in use.
- theme_values: Theme values check without Unity: the theme asset and its generated USS equal valores.md, cell by cell, in the 4 looks.
- settings_lint: Settings lint without Unity: a visitor's value is stored only by its owner, every key asked is declared, keys.md is fresh.
- baseline: a file the round changes that tools/kit_lint.baseline or token_lint.baseline still holds: its lines go, or the round file says `Baseline: kept <file> -- <reason>`
- kit_catalog: kit.md is what the code gives: after changing a kit part run `python tools/kit_catalog.py`
- img: an `img:` proof: each print newer than the round's last .cs/.uss change
- test: a `test:` fixture proof: its TestResults .xml in TestEvidence/rounds/<id>/, newer than the code

# L1 Media (`Framework/Media`; asm Media L7 -> WallTime, Wall, Data, Services, Services.Ui, LookKit)

the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's and the wall's sets, the one playback, the media kit, the gallery and item pages. Kit parts it shows are the App tab's (Services/Runtime/Ui), never Media's own; the visitor's remembered choices belong to the settings registry (U-SETTINGS)

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Media/<folder>`)
- Dev/ (0) Media's dev-only pages (TileStories.DevTools by .asmref); never in a build. Kit demo pages go in Services/Dev/ComponentGallery
- Editor/ (8) Media's Editor rows and checks (TileStories.Editor by .asmref): the media kit, records, points, 3D and 360 rows, the Live Play Mode applier. Not runtime code; the rows' tree is EditorIndex.json
- Runtime/ (104) assembly TileStories.Media (L7): runtime code by feature folder. Editor rows go in Media/Editor, tests in Media/Tests, dev pages in Media/Dev, UI parts in the App tab kit
- Runtime/Data/ (4) the media records and documents (TileStories.Data by .asmref): MediaRecord and its parts, PlaceMediaSet, the media kit document and defaults. Plain data only: no rules, no Unity objects
- Runtime/Page/ (18) Media's pages (the gallery, the item page, its panel and the timeline view): binders that put kit parts and data on a page. No look values, no own UI parts (kit first), no pure rules (Rules/) [sub: Pieces]
- Runtime/Playback/ (9) the one playback: the loop over PlaybackRule and the card's audio and video owners and outputs. A view never owns an AudioSource or VideoPlayer; the Mini's look is the kit's
- Runtime/Preview/ (8) the 3D and 360 preview owner the card and the item page read: one slot per block, the stage camera and lights. Not the item page's pieces (Page/Pieces)
- Runtime/Rules/ (54) Media's pure rules (no Unity objects, EditMode-testable): playback, frames, commands, points, gallery, timeline, kit. Not views (Page/) nor state (Service/) [sub: Preview]
- Runtime/Service/ (5) the media session: MediaService (records, kit, sets, the page stack, playback), its state and the item set. Not pages (Page/) nor pure rules (Rules/)
- Runtime/Sets/ (4) the media sources: a place's (explicit ids or the card's files) and the wall's (media-kit set). Not the records (Data/) nor the gallery's order (Rules/)
- Runtime/Show/ (1) Media's show-target resolver (m:, d:, p: addresses). Not the registry (Services/Runtime/Ui/Show)
- Runtime/Words/ (0) Media's interface words (Media.words.json, md_* keys), written by the words importer. Never words inside code or the place's own texts
- Tests/ (70) Media's tests (the test assemblies by .asmref). Shared fixtures go in TestKit
- Tests/EditMode/ (69) Media's EditMode tests: rules, records, kit files and a place's set as data (TileStories.Editor.Tests by .asmref). Scene and page tests go in PlayMode
- Tests/PlayMode/ (1) Media's PlayMode tests: the service and pages on the real wall (TileStories.Tests.Runtime by .asmref). Pure rules are tested in EditMode

## editor nodes it owns (`ed:<number>`)
- 1.2.9 Media kit (23 rows, decided): how media open, show and play in every place: the gallery, the item page,...
- 3.1.8 The wall's media (23 rows, decided): the whole wall's media in the author's order, and what this wall changes of...
- 3.3.4 Media (2 rows, decided): this place's media, each a link to the block that shows it, each file...

## data families (`data:<family>`)
- owns app.media = app/media.json (AppMediaDocument, App)
- owns media-kit = media-kit.json (MediaKitDocument, Wall)
- reads wall-life=wall-life.json [Wall]

## settings (`set:<key>`)
- 5 Media (remembered on their screen) [Media]

## kit parts its code uses (`kit:<Part>`)
- PageView, SubRowView, TsBadge, TsButton, TsChevron, TsChip, TsCommandRows, TsCompare, TsDemoArc, TsDemoRing, TsDots, TsEmptyState, TsField, TsFilterPanel, TsGrabber, TsIcon, TsIconButton, TsIllustration, TsItemBar, TsListRow, TsMediaFrame, TsMediaGrid, TsMediaTile, TsMiniPlan, TsPanel, TsPanelBar, TsPictureLink, TsPointLayer, TsPointMarker, TsProgress, TsReadAlong, TsScroll, TsScrollPage, TsSegmented, TsSheet, TsShowFrame, TsSlider, TsStatusDot, TsTap, TsText, TsTimeline, TsTopBar, TsTransport, TsVeil, TsVoiceWave

# Kit card (visible work): L5 + L4 name -- what, L3 names (`kit:<Part>` for a full row; L2/L1: `kit:L2`, `kit:L1`)

## L5 page skeletons (4)
- PageView -- A page over its host: head, page area, path...
- PathPage -- One page on the app's path: every page skeleton...
- TsScreen -- The page frame: one full screen of one form.
- TsScrollPage -- The scroll page: a page body that scrolls inside...
## L4 components (48)
- DownloadsView -- Settings' Downloads area: the visit pack's size, state and...
- EdgeIndicatorView -- The screen's edge a line leaves by (EdgeIndicatorView; the...
- FullBalloonView -- The App tab's Full balloon: a balloon, its line...
- PathLineView -- The app's path line under a page title, from...
- PathListView -- "Path history": the path's pages in a glass panel.
- ScrollPaper -- The Sub-row's Scroll layout's paper: a parchment sheet between...
- SubRowArc -- The Sub-row's one top line (SubRowEdgeRule): straight between the...
- SubRowView -- The Sub-row: the second row a client's open button...
- TsAnimatedIcon -- An animated UI icon: its function's frames in a...
- TsBadge -- The Badge: a picture's tag, or a caption on...
- TsBubble -- The Bubble: the guide's signed tip, a tail down,...
- TsChevron -- The Chevron: Primary opens a panel or page, Secondary...
- TsChoice -- The Choice: a list or grid of options, the...
- TsComet -- The App tab effect "Comet": a gold trail along...
- TsCommandRows -- The Command rows: an item's two floors of commands...
- TsCompare -- The compare frame: then over now, cut at a...
- TsDemoArc -- The demo ring's dashed arc: the turn path drawn...
- TsDemoHand -- The App tab's "Demo hand" (1.2.7, DC-218): one layer...
- TsDemoRing -- The Demo hand's drag form (MD-156): a 40 pt...
- TsDots -- Progress as dots, the kit's one dots part (U-CL...
- TsEmptyState -- States > Empty: a target not there yet, with...
- TsFilterPanel -- The Filters panel (KIT-U4A, D2; Media mockup panel): an...
- TsIllustration -- The kit's pictures: empty-state grid, audio disc, camera-off disc.
- TsItemBar -- The Item bar: a bar panel holding the Guide,...
- TsList -- A list: rows with dividers between them, on the...
- TsListRow -- A list row: icon, words, a line and a...
- TsMaskedImage -- A picture clipped to the look's content motif by...
- TsMediaFrame -- The Media frame: every block picture's frame.
- TsMediaGrid -- The media grid (U-CL C7): rows of TsMediaTile, a...
- TsMediaTile -- The media tile: one picture tile for every grid...
- TsMini -- The Mini: the card's small sheet at the screen's...
- TsMiniPlan -- A 360's mini-plan (MD-14, 472; kit since U-CL-PROP-MEDIA, G-P):...
- TsNavBar -- The Navigation bar: one painted bar of items, one...
- TsNotice -- A system notice or toast: the app speaking about...
- TsOpenRow -- The Open Row: a preview's last line that opens...
- TsPeriodHead -- The period section header: date key, name, count, line...
- TsPictureLink -- The Picture link: a link to a media item,...
- TsPointLayer -- The Point layer: numbered points over a picture, model...
- TsPointMarker -- The Point marker: a numbered disc in its number's...
- TsScroll -- The page scroller: no bars, fades its cuts, glides,...
- TsShowFrame -- The App tab's "Show frame": camera corners round what...
- TsStatusRow -- The status row: a state told on its own...
- TsTimeline -- The Timeline: Media's lanes, period grid, or dated story...
- TsTopBar -- The Top bar (AT-65/136/204/214): one 48 pt row, level...
- TsTransfer -- The Transfer: a download's plate with its state and...
- TsTransport -- The transport: one owner of the play, pause, seek...
- TsVoiceRecorder -- The Voice recorder: veil, tap plate, hold pill and...
- TsVoiceWave -- The voice wave: rounded bars following a voice or...
## L3 elements (17)
- TsAvatarButton, TsButton, TsButtonStack, TsChip, TsChipRow, TsField, TsIcon, TsIconButton, TsIcons, TsPeriodKey, TsPressable, TsProgress, TsSegmented, TsSlider, TsStatusDot, TsSwitch, TsTap
- L2 10, L1 15: lines, type and surfaces (look values live only there)

## Regras de todos os ecras
- **Receita para planear uma pagina, uma funcionalidade ou um dominio** (22 Dez; vai em todos os pacotes):
  1. **Esqueleto:** procura no `kit.md` o esqueleto (nivel 5) que serve; a pagina e esse esqueleto + dados. Nao serve -> compoe um esqueleto novo no kit a partir das maiores pecas, com tudo de origem: `PathPage` (abre do botao, fecha para ele, caminho, <, volta como deixaste), movimento pela porta `UiMotion.Of`, toques pelo `TsTap`, rolar pelo `TsScroll`; so depois o usa a pagina.
  2. **Pecas:** dentro do esqueleto, a maior peca do kit que serve (nivel 4 antes de 3, 3 antes de 2); nunca a copia de uma peca numa pagina. Falta uma peca -> entra no kit primeiro, com a sua folha de opcoes.
  2b. **Icones:** uma funcao mostra o icone do registo (`TsIcons`, por id de funcao); falta uma funcao ou um desenho -> entra primeiro no kit; uma pagina nunca nomeia um desenho (guardas `kit_lint` S15/S16 a partir da U-ICONS-1).
  3. **Aspeto:** so tokens; nenhuma cor, alfa ou tamanho na pagina; o grupo que so agrupa nao pinta. Pormenores por decidir -> folha de opcoes no Unity, nao valores inventados.
  4. **Mundo:** o que vai a parede ou ao mundo passa pelo contentor no mundo (`PlaceWorldGroup`, `group.Lay`, pagina do item em `PagePlace.World`).
  5. **Escolhas do visitante:** chaves declaradas no `<Dominio>Registrations` e lidas pelo `AppSettings`; memoria de pagina nao e definicao (vai no `PathPage`).
  6. **Editor e dados:** cada escolha do autor tem a sua linha (skill `editor-rows`); dados no esquema de `places/<id>.json` / `app/*.json`.
  7. **Prova:** prints nos 4 looks; as guardas verdes: `kit_lint` (S10 caminho e Back fora do router, S11 controlos crus do Unity, S12 movimento fora da porta, S13 rolar a mao, S14 mundo a mao), `kit_catalog --check` (esqueleto sem `PathPage`), `settings_lint` (chaves, `PlayerPrefs`), `token_lint`, `MotionGateGuardTests`; um ficheiro que a ronda toca sai da baseline (`round_check`). O plano escreve uma linha por passo: "do esqueleto" / "feito aqui" / "n/a + porque".
- **Cinco niveis:** 1 superficies . 2 linhas e luz . 3 elementos . 4 componentes . 5 paginas. So os niveis 1 e 2 tem valores de aspeto; os outros escolhem (AT-272).
- **Dourado** so em tres sitios: CTA, Guia e a indicacao do caminho para um lugar (AT-217). Excecoes escritas: a moldura do escolhido (abaixo) e a festa do encaixe no Premium, selo + faiscas, 1 s (22 Dez).
- **Acento** (o que esta escolhido): azul nos dois claros; marfim `#E2D8C6` no Premium escuro; azul-ceu `#93B5EE` no Playful escuro (AT-253).
- **Cores dos grupos** (About, Media, Stories...) tem uma so casa, no tema; iguais na barra, no balao e nos botoes (AT-269).
- **Cores de categoria** (21 Dez): uma paleta global de 8 cores com a maior distancia de cor entre elas, para numerar e distinguir coisas (primeiro uso: os pontos da Media); os valores do modo claro valem nos 4 looks; texto sempre branco; cada cor o mais clara e suave que o contraste do texto deixa. Casa: nivel 1 do tema (`--ts-surf-category-1..8`, valores em `valores.md`); escolhida a paleta B (21 Dez). O numero e a identidade (para daltonicos a cor so ajuda). Disco com aro branco nos 4 looks.
- **Moldura do escolhido** (21 Dez): os cantos dourados suaves da maqueta sao a moldura universal do que esta escolhido numa imagem, foto ou 3D (4.o uso do dourado).
- **Playful** tem o mesmo vidro e relevo do Premium, com linha a mao a pincel fino em todos os elementos (AT-275). Playful escuro e azul-marinho, nunca roxo.
- **Azu** e sempre o explorador 3D, tambem onde um print mostra o azulejo antigo (AT-262).
- **Texto** a 5:1 ou mais contra o seu proprio fundo, botoes, icones e formas a 3:1, nos 4 looks e nas duas paredes de teste: normal e interior escuro (AT-264, KIT-FIX).
- **Uma peca por funcao.** Variante sem uso sai (AT-261).
- **Combinacao repetida = peca do kit** (21 Dez): pecas do kit combinadas da mesma maneira em 2 sitios ou mais (ex.: o ponto escolhido = numero + moldura + numero ao lado, na foto, 3D e 360) passam a ser uma peca do nivel 4, com a regra de posicao no kit; o dominio so a chama.
- **Texto que nao cabe num botao** (22 Dez): perde partes inteiras, da menos importante para a mais importante (ex.: "All . N . 1755 " -> "All . N " -> "All "); nunca corta uma palavra nem sai do ecra. Regra do kit, para todos os botoes com resumo.
- **Ponto escolhido: moldura por omissao, o cliente pode pedir a sua** (22 Dez): `TsPointLayer` mostra a moldura dourada por omissao; o cliente passa uma opcao (sem moldura) e recebe o ponto escolhido para o realcar ele mesmo. No 3D o realce e pintar a sub-parte do modelo com uma cor suave e transparente, que vem de um token do kit (nunca um valor do dominio). Uma so opcao na peca e um so token; a peca nunca sabe o que e um modelo 3D.
- **Esqueleto novo de pagina** (22 Dez): compoe um `PathPage` (U-KIT-PAGE). Abre a partir do botao que o abriu, fecha para ele, e o caminho, o < e o regresso "como deixaste" vem de graca; a pagina cliente so junta o seu estado proprio (`Capture`/`Restore`). O `PageView` ja o faz por omissao. Guarda: `kit_lint` S10. O caminho em si (cabeca, lista, router) e do dominio Nav bar (`navbar/_navbar.md` S3).
- **Peca nova do kit** (22 Dez): se mexe, pergunta a porta unica `UiMotion.Of(elemento, tipo)` (nunca um "reduzir movimento" seu); se se toca, responde pelo `TsPressable`/`TsTap` (pressao + som + vibracao); se rola sozinha, usa `TsScroll.GlideTo`. A guarda `MotionGateGuardTests` fica vermelha se nao. A pagina cliente nao faz nada disto: vem com as pecas.
- **Pagina nova ou esqueleto novo:** segue a skill `page-build` (esqueleto do kit primeiro, maiores pecas, movimento/som/vibracao do kit, caminho e estado pelo router, settings, Editor, dados, prints).
- **Desfazer / refazer** (21 Dez): so onde se edita: no runtime, as paginas que criam (Compose e afins), com um padrao partilhado do kit; no Editor offline, o do Editor (`DocumentHistory`). Nunca nas paginas de ver.
- Codigo das pecas: `Framework/Services/Runtime/Ui/Components/`. Valores: `Theme.default.asset`. O Editor passa a 1.2.1 a 1.2.10 pela ordem dos niveis (AT-270); os numeros aqui ja sao os novos.

# L2 code: Framework/Media/Runtime/Page/ (18 .cs; TileStories.Media)
Media's pages (the gallery, the item page, its panel and the timeline view): binders that put kit parts and data on a page. No look values, no own UI parts (kit first), no pure rules (Rules/)

- MediaTimelineView.cs -- The gallery's Timeline view: the grid by the wall's periods.
- (11 more: `ctx.py --level L2 code:Framework/Media/Runtime/Page`)

# L2 code: Framework/Services/Runtime/Ui/Components/Page/ (13 .cs; TileStories.Services.Ui)
the page parts: head, Item bar, Chevron, Point marker, Empty, their tokens and USS

- CommandRowsWidthRule.cs -- The command bar under a world piece: its width and place.
- Page.uss -- The page's App tab parts (Services/Runtime/Ui/Components/Page): the Top bar (TsTopBar).
- PointMarkerPlaceRule.cs -- Where a point's number stands on its picture (TsPointLayer), pure.
- TsChevron.cs -- The Chevron: Primary opens a panel or page, Secondary a row.
- TsCommandRows.cs -- The Command rows: an item's two floors of commands (AT-208, MD-475/476).
- TsEmptyState.cs -- States > Empty: a target not there yet, with its own picture.
- TsIllustration.cs -- The kit's pictures: empty-state grid, audio disc, camera-off disc.
- TsItemBar.cs -- The Item bar: a bar panel holding the Guide, the list's thumbs...
- TsPointLayer.cs -- The Point layer: numbered points over a picture, model or 360.
- TsPointMarker.cs -- The Point marker: a numbered disc in its number's category colour.
- TsScreen.cs -- The page frame: one full screen of one form.
- TsScroll.cs -- The page scroller: no bars, fades its cuts, glides, carries drags.
- TsScrollPage.cs -- The scroll page: a page body that scrolls inside its host.
- TsTopBar.cs -- The Top bar (AT-65/136/204/214): one 48 pt row, level 1's top band.

# L2 code: Framework/Media/Runtime/Rules/ (54 .cs; TileStories.Media)
Media's pure rules (no Unity objects, EditMode-testable): playback, frames, commands, points, gallery, timeline, kit. Not views (Page/) nor state (Service/)

- TimelineClockRule.cs -- The Timeline and the wall's clock, both ways, with no loop.
- TimelineLanesRule.cs -- The Timeline's lanes: Years stops with their records, Undated last.
- (47 more: `ctx.py --level L2 code:Framework/Media/Runtime/Rules`)

# L2 design: the pack's kit parts (kit.md rows)

- TsDivider: file ``Ui/Components/Lists/TsDivider.cs`` . block .ts-divider
- The Divider: the kit's one line between things, across or down.
- options: Form; Down
- demo pages: Levels, V12Page
- TsMediaGrid: file ``Ui/Components/Media/TsMediaGrid.cs`` . block .ts-media-grid
- The media grid (U-CL C7): rows of TsMediaTile, a tall or big tile's column of two beside it, holes that keep a short row's widths.
- options: Dense; BigSpan
- demo pages: -
- TsPeriodHead: file ``Ui/Components/Timeline/TsPeriodHead.cs`` . block .ts-period
- The period section header: date key, name, count, line to the end.
- options: Words
- demo pages: -
- TsScrollPage: file ``Ui/Components/Page/TsScrollPage.cs`` . block .ts-scroll-page
- The scroll page: a page body that scrolls inside its host.
- options: -
- demo pages: Pages
- TsTimeline: file ``Ui/Components/Timeline/TsTimeline.cs`` . block .ts-timeline
- The Timeline: Media's lanes, period grid, or dated story events.
- options: Look; Direction
- demo pages: TapLooks, Timeline
- TsTopBar: file ``Ui/Components/Page/TsTopBar.cs`` . block .ts-topbar
- The Top bar (AT-65/136/204/214): one 48 pt row, level 1's top band.
- options: -
- demo pages: Level4, Pages, Templates, V12Page

# L2 editor: 1.2.9 Media kit [decided] -- how media open, show and play in every place: the gallery, the item page, Animate; who...
unity: AppMediaDocument (app/media.json, family app.media), MediaKitRule (Media/Runtime/Rules), MediaKitRows (Media/Editor)

- Gallery [group, decided] -- 
  - Media Sub-row [row, decided] data `D.app.media.gallery.subrow` -- Whether the card and On tap also show a Sub-row of the...
  - A single item opens directly [row, decided] data `D.app.media.gallery.single_opens` -- When the gallery opens with one item, the item opens at once....
  - Kinds order [row, decided] data `D.app.media.gallery.kinds_order` -- The order of the kinds in the gallery's filter; only the kinds...
  - Columns [row, decided] data `D.app.media.gallery.columns` -- How many columns the gallery's grid starts with, 1 to 6; the...
  - Collapse on scroll [row, decided] data `D.app.media.gallery.collapse` -- When the visitor scrolls the grid, the filter panel folds away and...
  - Scroll to the period [row, decided] data `D.app.media.gallery.scroll_to_period` -- In the Timeline, choosing a period in the filters glides the list...
  - Filter bar look [row, decided] data `D.app.media.gallery.filter_bar_look` -- The filter panel's look. Sub-row: the kinds, the When block and the...
  - Periods look [row, decided] data `D.app.media.gallery.periods.look` -- How the eras stand over the points. Header row: each era a...
  - Periods: second line [row, decided] data `D.app.media.gallery.periods.inner_open` -- A moment's second line (its hours or days under the point). Closed:...
  - Best of: Autoplay [row, decided] data `D.app.media.gallery.autoplay` -- A video or an animation in the card's Best of plays muted...
  - Best of: Hand demo [row, decided] data `D.app.media.gallery.hand_demo` -- Once per card opening, a ring drags across a 3D tile (it...
  - Breakpoints [row, decided] data `D.app.media.gallery.world_breaks` -- In the dock the grid scales with its height: 3 columns when...

# L2 design: kit parts the Paths files use (86, most used first; reuse them, never copy)

- TsText, TsIconButton, TsIcons, TsNavBar, TsButton, TsChevron, TsSurface, TsPanel, TsField, TsListRow, TsIcon, TsSheet, TsPanelBar, TsTap, SubRowView, TsProgress, TsSegmented, TsStatusDot, TsNotice, TsPointMarker, TsVolume, TsChip, TsMediaFrame, TsAvatarButton (+62 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- TsText: file ``Ui/Components/Type/TsText.cs`` . block .ts-type
- A line of words in one type role, on its size token.
- options: Caps; Gold; Quiet; Lead; Words; Role; Weight; UnityBox; Italic; Ellipsis; Align; On; LeadRule; WallDot; Roles: display-xl, display, title, heading, body, open, label, lead, chip, caption, small, tab, eyebrow, stat, ...
- demo pages: Effects, Icons, Level4, Levels, Marks
- TsIconButton: file ``Ui/Components/Buttons/TsIconButton.cs`` . block .ts-ibtn
- The Icon button: the kit's disc in a 48 pt target.
- options: Icon; Kind; Size; Context; OverMedia; Label; Named; Kinds: glass, solid, main, plain; Sizes: s, m, l; Contexts: chrome, field, head; Faces: balloon
- demo pages: Icons, Level4, Levels, Marks, MediaControls
- TsIcons: file ``Ui/Components/Icons/TsIcons.cs`` . block -
- The kit's icons by function: drawing, family, state pair, frames, mood.
- options: -
- demo pages: Icons, Pages
- TsNavBar: file ``Ui/Components/Nav/TsNavBar.cs`` . block .ts-navbar
- The Navigation bar: one painted bar of items, one chosen.
- options: -
- demo pages: Level4, Pages, Templates, V11Page, V12Page
- TsButton: file ``Ui/Components/Buttons/TsButton.cs`` . block .ts-btn
- The Button: main, tonal, glass, outline, text, soft, positive or CTA.
- options: Words; Kind; Size; Icon; Full; Kinds: main, tonal, glass, outline, outline-bold, text, positive, cta; Sizes: s, m
- demo pages: Levels, Pages, Templates, V11Page, V12Page
- TsChevron: file ``Ui/Components/Page/TsChevron.cs`` . block .ts-chevron
- The Chevron: Primary opens a panel or page, Secondary a row.
- options: Form; Direction
- demo pages: Levels, Pages, Templates, V12Page
- TsSurface: file ``Ui/Components/Surfaces/TsSurface.cs`` . block .ts-surface
- TsSurface: the App tab's surfaces.
- options: Kinds: glass, solid, ink, well, stage, card, nested, bar, sheet, stack; Sizes: s, m, l; LevelSizes: s, m, l, round; Hues: about, stories, media, play, visit, guides, community, animate; Inks: about, stories, media, ...
- demo pages: Levels, Pages, V11Page, V12Page
- TsPanel: file ``Ui/Components/Surfaces/TsPanel.cs`` . block .ts-panel
- The Panel: the container that wears a surface kind (TsSurface); lit (CTA), with its head.
- options: Kind; Size; Cta; Sizes: s, m, l
- demo pages: MediaControls, Pages, Templates, V11Page, V12Page

# L2 test fixtures of Media: print harnesses and helpers (reuse them, never copy)

- MediaBestOfPrintsTests (AppShell), MediaPagePrints (AppShell), GalleryFixtures (Media), MediaB1Options (AppShell)
- MediaBestOfPrintsTests.cs (AppShell/Tests/PlayMode) -- Best of prints (Explicit; U-MD12c, MD-676 in U-MD4b): Best of, motion, wow, captions; TestEvidence/U-MD4b/<id>.png at x2; members: Restore, Prints_ExploreAll_Today, Prints_PropMediaG4, Prints_BestOf_AndWow, Prints_BestOf_Tablet, Prints_FourHighlights, Prints_Motion, Prints_ReduceMotion
- MediaPagePrints.cs (AppShell/Tests/PlayMode) -- U-CL-PROP-MEDIA: prints a Media page in a look on a wall The look set as the; members: Look, Wall, Leave, Fit, Shot
- GalleryFixtures.cs (Media/Tests/EditMode) -- The gallery tests' shared set and time (U-MD4a): a Years axis (1700 . 1755 . 1900; members: Time, Eras, Set, Stop, Moment
- MediaB1Options.cs (AppShell/Tests/PlayMode) -- U-MD-B1 option sheets, test-only: (a) item block a1 bare commands + sunk item tier, a2 +; members: Block, PartColour, Fade, Colour, PhotoEffect, ModelEffect, Category, Palette8

- Total 31433 bytes (budget 23771: one section 22000, each more 2500, + the rules block): WARNING over budget by 7662, nothing cut; biggest cards: app-tab rules 6177, L0 4519, L1 Media 4345
