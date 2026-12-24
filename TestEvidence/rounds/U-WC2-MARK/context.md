# Context: U-WC2-MARK (generated: `python tools/ctx.py --round U-WC2-MARK`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/Wall/Runtime/FlatWall": "248354e28bd6", "card:code:TileStories/Assets/Framework/Wall/Runtime/Lines": "bc2bea317316", "card:code:TileStories/Assets/Framework/Wall/Runtime/Markers": "7c01389196ee", "card:code:TileStories/Assets/Framework/Wall/Runtime/Panel/World": "5db3a7ce8c7c", "card:code:TileStories/Assets/Framework/Wall/Runtime/Rules": "60dce2c70099", "card:code:TileStories/Assets/Framework/Wall/Tests/EditMode": "42217a6efe48", "card:data:app.world": "876ea8b7383b", "pack": "83324f92fa11", "proj_guides/domains/world-container/_world-container.md#19": "7fdf21883f78"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: proj_guides/domains/world-container/_world-container.md S19.
- Owners named: 5; names that resolve to nothing: 0.
- Bytes per card: L0 4519, rules 1665, L1 Wall 6473, kit 4055, app-tab rules 6177, code:Framework/Wall/Runtime/Rules 3433, code:Framework/Wall/Runtime/Panel/World 546, code:Framework/Wall/Runtime/Markers 711, code:Framework/Wall/Runtime/FlatWall 223, code:Framework/Wall/Runtime/Lines 226, code:Framework/Wall/Tests/EditMode 348, data:app.world 1036, kit parts in Paths 2456, test fixtures 1585

# L0 project (always; 5 dimensions, one line a node; descend: `ctx.py --level L1 <Domain>`, `--level L2 <id>`)

## code `TileStories/Assets/Framework/<Domain>` (.cs files; ids `code:<path>`)
- Album (0; no asm) the album, keepsakes and What next (M11): today only its interface words
- AppShell (137; AppShell L15) the composition root: what names every owner
- Card (430; Card L8) the card: sheet, blocks, elements, navigation, media viewers, audio, video, preview, AR placement
- DevTools (27; DevTools) assembly TileStories.DevTools (Editor and development builds only, namespace TileStories.DevTools): the...
- Feedback (24; Feedback L14) consent, opinion and corrections, the study's surveys (M13): the questionnaire engine, its rules and words
- Find (40; Find L7) the one finder: the search index, query state, filter, results and the minimap
- Games (0; no asm) the wall's games (M7): today only its interface words
- Geo (4; Geo L6) the city and its map layers (M9); since M4 the wall's georeference record (geo.json) and its site handed...
- Guide (87; Guide L9) the guide (_6.10_Guide_Kit; born in M1 with one tour step): the tour, its voice packs; later the dock, the...
- Media (182; Media L7) the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's...
- PoiEditor (253; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (569; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (83; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
- Wall (331; Wall L4) the painted wall in AR: config, session, tracking, markers, selection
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
- img: an `img:` proof: each print newer than the round's last .cs/.uss change
- test: a `test:` fixture proof: its TestResults .xml in TestEvidence/rounds/<id>/, newer than the code

# L1 Wall (`Framework/Wall`; asm Wall L4 -> Data, Services, Services.Ui, Immersal.Core)

the painted wall in AR: config, session, tracking, markers, selection

## code folders (.cs files; line = what it holds, what does not go there; ids `code:Wall/<folder>`)
- Dev/ (21) the wall's dev code and galleries (TileStories.DevTools by .asmref): the demo stages and preview grids (WallDemoHost), marker, cluster and orientation harnesses and scenes
- Dev/ClusterGallery/ (0) ClusterGalleryScene.unity: the Phase A cluster gallery
- Dev/MarkerGallery/ (0) MarkerGalleryScene.unity: the Phase A marker gallery, its backdrop and a reference screenshot [sub: Backdrops, Screenshots]
- Dev/OrientationGallery/ (0) OrientationGalleryScene.unity: the Phase A orientation gallery
- Editor/ (12) the wall's Editor tools (TileStories.Editor by .asmref): the cluster prefab wiring
- Runtime/ (167) assembly TileStories.Wall (L4, namespace TileStories.Wall)
- Runtime/Data/ (20) assembly TileStories.Data (L3, namespace TileStories.Data): the wall's config records, WallConfigData (the root) and the marker system's enums and flags; Find's and the card's Data/ join it by .asmref
- Runtime/FlatWall/ (1) the flat wall without AR (a phone without AR): its view [sub: World]
- Runtime/Lines/ (1) the wall's drawn lines: one line from a panel to its place (WorldLineView) [sub: World]
- Runtime/Markers/ (21) the marker pipeline: LODController and MarkerVisualSettings; World/ holds the uGUI marker views [sub: World]
- Runtime/OnTap/ (2) On tap: the float a tap on a place's marker opens on the wall. Not the card (Card) nor the Sub-row part (the kit's SubRowView) [sub: World]
- Runtime/Panel/ (17) the wall panel: any content put on the wall beside a place (world container) [sub: World]
- Runtime/Records/ (11) the Wall kit's plain records the rules read and answer (On tap, AR session, faces, sections, Wall Life); RulePurityTests scans them
- Runtime/Rules/ (68) pure: positions, palettes, hierarchy, orientation, overlap and displacement, visuals, clusters, selection alpha, status ramps, taxonomy names, the wall languages record read (WallLanguageRule) [sub: Copy, Faces, Geometry, OnTap, Sections, Session, Units, WallLife, World]
- Runtime/Selection/ (2) the tap selection: the event bus, the highlight controller
- Runtime/Session/ (6) WallSession (loads, localises and spawns a wall, raises its lifecycle events), its dev hook and its config loader [sub: Screen]
- Runtime/Show/ (1) the wall's show-target resolver (w: a place's marker). Not the registry (Services/Runtime/Ui/Show) nor the player (Guide/Runtime/Show)
- Runtime/Tracking/ (7) localisation (IWallTracker, Immersal, the Editor's mock tracker), the AR wall surface
- Runtime/WallData/ (7) the wall's data files in memory (`_6.3_M1_Data_Kit` steps 1-2): pure
- Runtime/WallLife/ (2) Wall Life: the effect director (EffectDirector) and its player over the rules
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Tests/ (131) the wall's tests
- Tests/EditMode/ (89) EditMode (TileStories.Editor.Tests by .asmref): config, markers, LOD, displacement, the LivingRoom scene wiring
- Tests/PlayMode/ (42) PlayMode (TileStories.Tests.Runtime by .asmref): real markers, LOD, displacement, clusters, selection, tracking

## editor nodes it owns (`ed:<number>`)
- 1.2.8 In the world (29 rows, decided): every piece placed on the wall: the general rules, the classes, guiding to its...
- 2.1 Categories (1 rows, decided): the category table: words, colour, symbol
- 2.2 Hierarchy Levels (1 rows, decided): what shows at each level of the wall, and the looks each level picks
- 2.3 Labels and tags (4 rows, decided): the marker label looks and the tag looks
- 2.4 Markers (8 rows, decided): the marker looks, the condition scale and the marker's time
- 2.5 In the world (25 rows, decided): what this wall changes of the App tab's In the world (1.2.8): the same...
- 2.7 On tap (19 rows, decided): what a tap on a place shows: its looks, its buttons, where it stands
- 3.1 The wall (0 rows, decided): the wall's own: identity and theme, tracking, standing, time, on the wall, questions
- 3.1.1 Identity and theme (7 rows, decided): name and config, its media, its theme over the app's default, rights, sources, a...
- 3.1.2 Tracking (3 rows, decided): the wall's scale and its place in the world, beside the Immersal map
- 3.1.3 Standing (5 rows, decided): where the visitor stands: safe standing spots, the spot to watch the show, the...
- 3.1.5 On the wall (6 rows, decided): the wall's Media here: uses, scenes and acts, map uses, caption anchors, under the...
- 3.2 A zone (4 rows, decided): a shape with no card: a section of the wall or a find
- 3.3 A POI (0 rows, decided): one place: its identity, position, marker look, media, on the wall, card and guide...
- 3.3.1 Identity (13 rows, decided): what the place is, its facts, its interests and its linked places
- 3.3.2 Position and shape (3 rows, decided): position, facing, the Verified lock, region shapes, its painted spot
- 3.3.3 Marker look (4 rows, decided): its picks: layers, point, region and label looks, badge, symbol, On-tap layout
- 3.3.5 On the wall (3 rows, decided): this place's Media here on the wall
- 9.6 Data checks (0 rows, decided): the validator's findings by name, errors then warnings; the config checks

## data families (`data:<family>`)
- owns app.on-tap = app/on-tap.json (OnTapSettings, App)
- owns app.world = app/world.json (AppWorldDocument, App)
- owns card = card.json (WallConfigData node, Wall)
- owns card-library = card-library.json (WallConfigData node, Wall)
- owns guide = guide.json (WallConfigData node, Wall)
- owns markers = markers.json (WallConfigData node, Wall)
- owns place = places/<id>.json (WallConfigData place item, Wall)
- owns terms = terms.json (WallConfigData node, Wall)
- owns wall = wall.json (WallConfigData node, Wall)
- owns wall-life = wall-life.json (WallLifeDocument, Wall)
- owns words = words/card.json (WallConfigData node, Wall)
- owns world = world.json (WorldDocument, Wall)

## settings (`set:<key>`)
- 3 The wall [Wall]

## kit parts its code uses (`kit:<Part>`)
- EdgeIndicatorView, FullBalloonView, PathPage, SubRowView, TsButton, TsChevron, TsChip, TsComet, TsCommandRows, TsHalo, TsIcon, TsIconButton, TsIcons, TsListRow, TsMark, TsMaskedImage, TsMaterial, TsNotice, TsPanel, TsPictureLink, TsScroll, TsShowFrame, TsStatusDot, TsText, TsTextPanel, TsVolume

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

# L2 code: Framework/Wall/Runtime/Rules/ (68 .cs; TileStories.Wall)
pure: positions, palettes, hierarchy, orientation, overlap and displacement, visuals, clusters, selection alpha, status ramps, taxonomy names, the wall languages record read (WallLanguageRule)

- BadgeCategoryPalette.cs -- Resolves optional badge taxonomy keys into badge icon/tint settings: one wall's table...
- BlockMediaRule.cs -- The picture a card block or a story row shows first (the...
- CategoryPalette.cs -- Resolves a wall-defined `category` string into a fill colour and (optionally) an...
- ClusterGrouping.cs -- Pure-static cluster geometry (spec S6.1).
- Copy/ (1) pure rules of the tiled wall copy. No textures loaded, no scene types
- DisplacementStats.cs -- What one displacement cycle decided (MarkerOverlapResolver.ApplyDisplacement), as plain numbers: the POI Editor's...
- DisplacementTieBreakStrategy.cs -- Encapsulates tie-breaking logic for displacement algorithms.
- Faces/ (1) pure rules of the wall's faces: the developed (unrolled) wall-space. No scene types
- FlatWallRule.cs -- The flat wall's framing: extent, fit, pinch zoom, pan bounds
- Geometry/ (1) pure rules of the wall's geometry: a place's position and shape. No scene types
- LodStats.cs -- What the last LOD evaluation decided, counted for a developer The POI...
- MarkerHierarchyResolver.cs -- Wall-configurable hierarchy levels: one wall's table (WallMarkerStyle.From), with TryResolveByKey / TryResolvePriority (priority-ordered).
- MarkerOrientationResolver.cs -- Pure orientation math for markers, labels, badges and clusters (_2.1_Marker_Orientation.md).
- MarkerOverlapResolver.cs -- Screen-space marker/label overlap resolver (spec _2.5).
- MarkerVisualResolver.cs -- The marker visual rules in one pure place (_2.2.1 section 4): category...
- MarkerVisualsParser.cs -- Parses the wall config's marker_shape / badge_shape / marker_outline_mode / badge_corner strings...
- OnTap/ (10) pure rules of On tap: the composer, arc, balloon bunch, depth, idle and exit. Views go in OnTap/World
- PlaceText.cs -- Every read of a place's name or summary (the marker's label, the...
- POIPositionResolver.cs -- Resolves a POI's 3D position: non-null position is used directly, otherwise falls...
- PoiSubtitle.cs -- The one line that places a POI in the wall's taxonomy: "category...
- Sections/ (2) pure rules of the wall's sections and zones. No views
- SelectionAlphaRule.cs -- The one rule for a marker's selection-channel opacity (MarkerView.SetSelectionAlpha), combining the tap...
- Session/ (5) pure rules of the AR session: its state machine, the AR button's status, look-away and return. No AR calls
- StatusRamp.cs -- The single condition palette used everywhere a marker shows destruction status: the...
- TaxonomyNames.cs -- What a visitor reads for a taxonomy key a POI stores: the...
- Units/ (1) the wall's units, cm and metres: the one place a length is converted. No other conversion goes elsewhere
- WallAxisRule.cs -- "Along the wall" (_3.1 Tier 2 group B), pure and defined ONCE:...
- WallLanguageRule.cs -- The wall's languages (8.1, WallConfigData.langs, a WallLanguages record) as their readers ask...
- WallLife/ (6) pure rules of Wall Life: the director, looks, triggers, the flash cap and the frame guard. No views
- World/ (20) pure rules of pieces on the wall and screen: who gives way, scale, panel keep and turn, edge guide, the mascot's spot

# L2 code: Framework/Wall/Runtime/Panel/World/ (17 .cs; TileStories.Wall)
the scene side: WorldLayer (band, rows, world.json, inert, budget), PlaceWorldGroup (a place's state, its one panel), WallPanelView, WallPanel.uss

- PlaceWorldGroup.cs -- One place in the world: state, one panel, laid pieces.
- WorldLayer.cs -- The wall's world layer: band, rows, places, inert count, pieces at once.
- WorldPiece.cs -- A laid piece: dock to spot and back; the visitor handles it.
- (15 more: `ctx.py --level L2 code:Framework/Wall/Runtime/Panel/World`)

# L2 code: Framework/Wall/Runtime/Markers/ (21 .cs; TileStories.Wall)
the marker pipeline: LODController and MarkerVisualSettings; World/ holds the uGUI marker views

- LODController.cs -- The LOD pipeline: which markers show, cluster or shrink Every distance is...
- MarkerVisualSettings.cs -- The wall-level marker look (_2.2.1 / _2.2.2 / _2.2.3), resolved ONCE from...
- WallMarkerStyle.cs -- One wall's marker look tables as one instance: categories, badges, the condition...
- WallSymbolLibraries.cs -- A wall's own symbol libraries (icons, label fonts), loaded by Addressables address.
- World/ (17) world-space uGUI markers: views, labels, clusters, leader lines, prefabs, key libraries, fonts and icons

# L2 code: Framework/Wall/Runtime/FlatWall/ (1 .cs; TileStories.Wall)
the flat wall without AR (a phone without AR): its view

- World/ (1) FlatWallView: the wall's photo, its markers, an orthographic camera, pan and pinch

# L2 code: Framework/Wall/Runtime/Lines/ (1 .cs; TileStories.Wall)
the wall's drawn lines: one line from a panel to its place (WorldLineView)

- World/ (1) the scene side of the lines: LineRenderer views in the markers' layer

# L2 code: Framework/Wall/Tests/EditMode/ (89 .cs; TileStories.Editor.Tests)
EditMode (TileStories.Editor.Tests by .asmref): config, markers, LOD, displacement, the LivingRoom scene wiring

- WorldOwnerGuardTests.cs -- The world container's guard: no world panel made outside it.
- (88 more: `ctx.py --level L2 code:Framework/Wall/Tests/EditMode`)

# L2 data: app.world = `Apps/<Wall>/Data/app/world.json` (record AppWorldDocument; owner Wall; scope App)

- type `AppWorldDocument` (Wall/Runtime/Data/WorldData.cs): fields turn_mode, turn_cap, size_cm, size_min, size_max, size_open_cm, follow, pinch_max, hide, line_cm, guide_squeeze_m, guide_burst_m, IsEmpty, panel, azu, marker, label, line, patch, object3d, IsEmpty, snap_overlap, hold, keep_share, back_share, IsEmpty, ask_after_s, IsEmpty, switch_ms, item_ms
- Editor rows on it: 1.1 Premium (`D.app.themes.premium`); 1.1 Playful (`D.app.themes.playful`); 1.1 Theme a visitor starts on (`D.app.theme.theme`); 1.1 Mode a visitor starts on (`D.app.theme.mode`); 1.1 Audience (`D.app.defaultAudience`); 1.1 Depth (`D.app.defaultLength`); 1.1 The audiences (`D.app.audiences`); 1.1 Play first (`D.app.audiences.*.traits.playFirst`); 1.1 Time in plain words (`D.app.audiences.*.traits.plainTime`); 1.1 Distances (`D.app.audiences.*.traits.distance`); 1.1 Rewards (`D.app.audiences.*.traits.rewards`); 1.1 Depth (`D.app.depth`) (+230)

# L2 design: kit parts the Paths files use (23, most used first; reuse them, never copy)

- EdgeIndicatorView, TsIconButton, TsHalo, TsMaskedImage, TsShowFrame, TsIcon, TsText, TsComet, TsCommandRows, TsPictureLink, PathPage, SubRowView, TsIcons, TsTextPanel, TsButton, TsMaterial, TsNotice, TsRoughFrame, TsScroll, TsSurface, TsVolume, TsMark, TsPanel; the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- EdgeIndicatorView: file ``Ui/Components/Edge/EdgeIndicatorView.cs`` . block .ts-edge-indicator
- The screen's edge a line leaves by (EdgeIndicatorView; the Wall's EdgeGuideRule).
- options: Icon; Pair; Angle
- demo pages: TapLooks, V12Page
- TsIconButton: file ``Ui/Components/Buttons/TsIconButton.cs`` . block .ts-ibtn
- The Icon button: the kit's disc in a 48 pt target.
- options: Icon; Kind; Size; Context; OverMedia; Label; Named; Kinds: glass, solid, main, plain; Sizes: s, m, l; Contexts: chrome, field, head; Faces: balloon
- demo pages: Icons, Level4, Levels, Marks, MediaControls
- TsHalo: file ``Ui/Components/Surfaces/TsHalo.cs`` . block .ts-halo
- The CTA light round a lit part's shape, painted only outside it.
- options: Shape; Radius; Sparks; Edged
- demo pages: V12Page
- TsMaskedImage: file ``Ui/Components/Media/TsMaskedImage.cs`` . block .ts-masked
- A picture clipped to the look's content motif by the TsMaskedImage UI Shader Graph.
- options: Picture; Motif; Reveal; Motifs: soft, arch, scallop, cartouche
- demo pages: Pages
- TsShowFrame: file ``Ui/Components/Show/TsShowFrame.cs`` . block .ts-show-frame
- The App tab's "Show frame": camera corners round what is shown.
- options: Look; Looks: show, scan, target
- demo pages: V12Page
- TsIcon: file ``Ui/Components/Icons/TsIcon.cs`` . block -
- One UI line icon, drawn with Painter2D at the look's icon stroke.
- options: Function; Bold; Filled
- demo pages: Icons, MediaControls, Pages, Sheet
- TsText: file ``Ui/Components/Type/TsText.cs`` . block .ts-type
- A line of words in one type role, on its size token.
- options: Caps; Gold; Quiet; Lead; Words; Role; Weight; UnityBox; Italic; Ellipsis; Align; On; LeadRule; WallDot; Roles: display-xl, display, title, heading, body, open, label, lead, chip, caption, small, tab, eyebrow, stat, ...
- demo pages: Effects, Icons, Level4, Levels, Marks
- TsComet: file ``Ui/Effects/Comet/TsComet.cs`` . block .ts-comet
- The App tab effect "Comet": a gold trail along a path.
- options: Ribbon
- demo pages: -

# L2 test fixtures of Wall: print harnesses and helpers (reuse them, never copy)

- LabComposeExpected (Wall), LabSpotExpected (Wall), LabWallFixture (Wall), LabWorldExpected (Wall), PanoramaFixture (Wall), WorldSceneStage (Wall)
- LabComposeExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_compose.js from the committed Lab at b6799de: src/world/on-tap-compose.js (sha1 6bc017786646), src/world/on-tap.js; members: Parts, Bunches, Scrims, Depths, Arcs
- LabSpotExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_spot.js: what the Lab's own tapSpotSolve answers on fixed scenes (a 390 x 844; members: Scenes
- LabWallFixture.cs (Wall/Tests/EditMode) -- The Lab's own wall, as its Node tests read it (test13e reads src/world/places.js and src/world/zones.js; test11w,; members: Plane, Units, Places, Finds, Find, Section, T, Look
- LabWorldExpected.cs (Wall/Tests/EditMode) -- GENERATED by _compile_check/export_lab_world.js: what the Lab's own world container functions answer (world.js, wall-panel.js, labels.js) on fixed; members: Sizes, Turns, Bands, Spots, Fits, Lines, Scales
- PanoramaFixture.cs (Wall/Tests/EditMode) -- The Panorama dev wall (proj_guides/_6.5_Panorama_Dev_Wall: wall.json, zones/*.json, places/*.json) and the panel's facts (_6.0 section 9: about; members: Plane, Units, Sections, Faces, Face, Places, PlaceOrder, PacoOutline
- WorldSceneStage.cs (Wall/Tests/PlayMode) -- The flat-wall stage for the world container's scene tests and prints; members: Flat, Drag, Fingers, Turn, Hold, Touches, Calm, DoubleTap

- Total 34948 bytes (budget 23665: one section 22000, each more 2500, + the rules block): WARNING over budget by 11283, nothing cut; biggest cards: L1 Wall 6473, app-tab rules 6177, L0 4519
