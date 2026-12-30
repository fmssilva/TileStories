# Context: U-AR-BLUR (generated: `python tools/ctx.py --round U-AR-BLUR`; never edit by hand)
<!-- ctx-fingerprint {"card:code:TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Glass": "6f2f6a4f91d6", "card:kit parts": "83029929b481", "pack": "02b8baa1f6c5"} -->

- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).
- Sources: none named with a section.
- Owners named: 1; names that resolve to nothing: 0.
- Bytes per card: L0 4937, rules 1456, L1 AppShell 3503, L1 DevTools 1257, kit 3955, app-tab rules 2585, code:Framework/Services/Runtime/Ui/Components/Surfaces/Glass 441, kit parts 326, kit parts in Paths 2778, test fixtures 753

# L0 project (always; 5 dimensions, one line a node; descend: `ctx.py --level L1 <Domain>`, `--level L2 <id>`)

## code `TileStories/Assets/Framework/<Domain>` (.cs files; ids `code:<path>`)
- Album (0; no asm) the album, keepsakes and What next (M11): today only its interface words
- AppShell (132; AppShell L15) the composition root: what names every owner
- Card (430; Card L8) the card: sheet, blocks, elements, navigation, media viewers, audio, video, preview, AR placement
- DevTools (27; DevTools) assembly TileStories.DevTools (Editor and development builds only, namespace TileStories.DevTools): the...
- Feedback (24; Feedback L14) consent, opinion and corrections, the study's surveys (M13): the questionnaire engine, its rules and words
- Find (40; Find L7) the one finder: the search index, query state, filter, results and the minimap
- Games (0; no asm) the wall's games (M7): today only its interface words
- Geo (4; Geo L6) the city and its map layers (M9); since M4 the wall's georeference record (geo.json) and its site handed...
- Guide (87; Guide L9) the guide (_6.10_Guide_Kit; born in M1 with one tour step): the tour, its voice packs; later the dock, the...
- Media (180; Media L7) the media of a place and of the wall: the record (picture, video, audio, 3D, 360, animation), the place's...
- PoiEditor (252; Editor) the POI Editor: the Editor assembly's home
- Routes (0; no asm) routes, My list and suggestions (M10): today only its interface words
- Services (543; Services L1) the shared ground every domain reads (words, media, audio, saves, metrics, speech, paths, the theme)...
- SharedPlay (0; no asm) several phones (M8): today only its interface words
- Stories (0; no asm) stories, moments and the wall's scenes (M6): today only its interface words
- TestKit (82; Editor.Tests) the test assemblies' homes: shared fixtures and the architecture guards
- Wall (287; Wall L4) the painted wall in AR: config, session, tracking, markers, selection, the zoom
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
- L5 page skeletons 3 . L4 components 46 . L3 elements 17 . L2 lines and type 10 . L1 surfaces 15
- a page = an L5 skeleton + the largest parts + data; only L1-L2 hold look values (tokens); a missing part goes into the kit first

## data families (ids `data:<family>`; one JSON a document under `Apps/<Wall>/Data/`; [owner])
- app.design=app/design.json [Services] . app.feedback=app/feedback.json [Feedback] . app.media=app/media.json [Media] . app.on-tap=app/on-tap.json [Wall] . app.policy=app/policy.json [Services] . app.profiles=app/profiles.json [Services] . app.screens=app/screens.json [AppShell] . app.world=app/world.json [Wall] . card=card.json [Wall] . card-library=card-library.json [Wall] . eras=eras.json [WallTime] . feedback=feedback.json [Feedback] . geo=geo.json [Geo] . guide=guide.json [Wall] . markers=markers.json [Wall] . media-kit=media-kit.json [Media] . place=places/<id>.json [Wall] . terms=terms.json [Wall] . time=time.json [WallTime] . wall=wall.json [Wall] . wall-life=wall-life.json [Wall] . words=words/card.json [Wall] . world=world.json [Wall]

## settings (ids `set:<key>`; no registry yet (U-SETTINGS): groups from settings_ontology.md, keys planned)
- 1 O visitante e o aspeto (Look and reading) [Services > perfil]
- 2 O guia (Guide settings) [Guide]
- 3 A parede (Wall settings, o  da Home) [Wall / ecra RA]
- 4 Som e movimento (Sound and motion) [Services (sinais) + Media...]
- 5 A Media (escolhas lembradas: mudam-se no seu ecra,... [Media]
- 6 A tua visita (Your visit) [Services (packs), Geo, Find]
- 7 Ajuda e sobre (Help and about) [AppShell / Services]
- 8 Tu (You) [AppShell]
- 9 Memoria e estado (nunca nas Definicoes; o Editor...
- 10 So do autor (Editor; nunca do visitante)

# Rules you will be checked on (round_check, on every file the round changes; generated from its checks)

- paths: every file changed since Base sits inside the round's Paths (a .meta is free; a file another open round's Paths own is a note)
- links: a code file (.cs, .uss, .uxml) added or changed since Base: a header comment, its line 1 at most 12 words (its line in the map)
- links: a new folder with files: its row in tools/notes/<Domain>.tsv (what it holds + what does not go there), at most 40 words (80 for a domain or wall root); a deleted folder: its row deleted
- comments_check: a .cs file changed since Base: comments only in its header (at most 3 lines, before the first type); none after code on a line; `// EXTERNAL:` lines are the one exception
- kit_lint: Kit-use lint without Unity: no colour/alpha/look literal in the kit's components, the demo pages and the domain pages.
- token_lint: Token-name lint without Unity: every `--ts-*` defined once, only allowed prefixes, the old (pre-level) names still in use.
- theme_values: Theme values check without Unity: the theme asset and its generated USS equal valores.md, cell by cell, in the 4 looks.
- kit_catalog: kit.md is what the code gives: after changing a kit part run `python tools/kit_catalog.py`
- img: an `img:` proof: each print newer than the round's last .cs/.uss change
- test: a `test:` fixture proof: its TestResults .xml in TestEvidence/rounds/<id>/, newer than the code

# L1 AppShell (`Framework/AppShell`; asm AppShell L15 -> Feedback, Card, Guide, Find, Media, Geo, WallTime, Wall, Data, Services.Ui, Services, LookKit, Lofelt.NiceVibrations)

the composition root: what names every owner

## code folders (.cs files; line = what it holds, what does not go there; ids `code:AppShell/<folder>`)
- Editor/ (13) the app's build checks (TileStories.Editor by .asmref)
- Editor/Build/ (9) build guards: dev features and the POI Editor rig never ship
- Editor/Onboarding/ (1) Start's Editor lists: the pictures Start can stand on (App > 1.3.2)
- Runtime/ (56) assembly TileStories.AppShell (L15, namespace TileStories.AppShell): StaticState, every mutable runtime static's reset
- Runtime/Data/ (1) AppShell records in TileStories.Data (by .asmref): the screens document
- Runtime/Explore/ (1) Explore, the no-camera home: its screen view and sheet (the head and the camera row today; its list is M2b6's) [sub: Screen]
- Runtime/Format/ (1) the screen format host: size, dpi and safe area to root classes and panel scale
- Runtime/Haptics/ (1) the device's haptics plugin behind IHaptics (Nice Vibrations)
- Runtime/Main/ (4) the main AR screen chrome: top buttons, action bar, the Mini place, the guide panel
- Runtime/Notices/ (4) the system notices' dock under the search on the screens' notices layer, its host, and the network's notice drawn in it (M2a6)
- Runtime/Onboarding/ (13) the launch: its preset and its host [sub: Screen]
- Runtime/Router/ (2) the app router, the screens host document and its sheet
- Runtime/Rules/ (2) pure AppShell rules, one sub-folder per feature [sub: Onboarding, Router]
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Tests/ (63) the composition root's tests
- Tests/EditMode/ (26) EditMode (TileStories.Editor.Tests by .asmref): StaticState's resets
- Tests/PlayMode/ (37) PlayMode (TileStories.Tests by .asmref): the screens host and Start on the real scene

## editor nodes it owns (`ed:<number>`)
- 1.3 Screens (0 rows, decided): the screens around the wall: the actions, Start and the first run, Settings and...
- 1.3.2 Start and first run (15 rows, decided): Start, and the first run: Choose's questions, who's exploring and where it is asked,...
- 1.3.3 Settings and You (16 rows, decided): what Settings shows (each switched in its element), its areas and words, and You
- 1.3.4 Main AR screen (20 rows, decided): the wall in the camera: the composer (the Mini, the AI button, Azu, the...
- 1.3.6 Explore and Today's city (5 rows, decided): the non-AR path: its sections in order, and the city map

## data families (`data:<family>`)
- owns app.screens = app/screens.json (AppScreensSettings, App)
- reads app.design=app/design.json [Services] . app.feedback=app/feedback.json [Feedback] . app.policy=app/policy.json [Services] . app.profiles=app/profiles.json [Services] . feedback=feedback.json [Feedback]

## settings (`set:<key>`)
- 7 Ajuda e sobre (Help and about) [AppShell / Services] (keys planned, U-SETTINGS)
- 8 Tu (You) [AppShell] (keys planned, U-SETTINGS)

## kit parts its code uses (`kit:<Part>`)
- DownloadsView, PageView, PathListView, TsBackdrop, TsBubble, TsButton, TsButtonStack, TsChevron, TsChip, TsChoice, TsDots, TsFade, TsGlassSource, TsHills, TsIcon, TsIconButton, TsIllustration, TsLight, TsNavBar, TsNotice, TsPanelBar, TsReadAlong, TsScreen, TsScroll, TsSegmented, TsSheet, TsShowFrame, TsSurface, TsSwitch, TsText, TsTiles, TsTopBar, TsVoiceRecorder, TsVoiceWave

# L1 DevTools (`Framework/DevTools`; asm DevTools -> Wall, Card, WallTime, Media, Geo, Guide, Feedback, Find, Data, Services.Ui, Services, LookKit, AppShell, Immersal.Core)

assembly TileStories.DevTools (Editor and development builds only, namespace TileStories.DevTools): the dev hooks' registration and shared dev doubles; every domain's Dev/ joins it by .asmref

## code folders (.cs files; line = what it holds, what does not go there; ids `code:DevTools/<folder>`)
- Device/ (20) the dev build's device tools: frame time, settings, tablet-session measures, media spike (temporary)
- Runtime/ (0) DevTools' runtime side: today only its interface words. Dev galleries and preview tools stay in each domain's Dev/ folder; nothing here ships in a build
- Runtime/Words/ (0) the domain's interface words, written by the words importer
- Spikes/ (1) throw-away cost spikes (U-DC12: the living guide panel); delete the folder when done

## editor nodes it owns (`ed:<number>`)
- 0.7 Unity's developer chrome (4 rows, Unity-only): project-wide machinery that never ships to visitors

## data families (`data:<family>`)
- owns none

## settings (`set:<key>`)
- none owned

## kit parts its code uses (`kit:<Part>`)
- DownloadsView, TsLight, TsPanel, TsSurface

# Kit card (visible work): L5 + L4 name -- what, L3 names (`kit:<Part>` for a full row; L2/L1: `kit:L2`, `kit:L1`)

## L5 page skeletons (3)
- PageView -- A page over its host (the card's TakeoverView, the...
- TsScreen -- The page frame: one full screen of one form,...
- TsScrollPage -- The scroll page: a page body that scrolls inside...
## L4 components (46)
- DownloadsView -- Settings' Downloads area: the visit pack's size, its state...
- EdgeIndicatorView -- The screen's edge a line leaves by (EdgeIndicatorView; the...
- FullBalloonView -- The App tab's Full balloon: a balloon, its line...
- PathLineView -- The app's path under a page's title (NB-79..81, MD-539/544):...
- PathListView -- "Your path history" (MD-540/541, NB-70): the head that opened...
- ScrollPaper -- The Sub-row's Scroll layout's paper: a parchment sheet between...
- SubRowArc -- The Sub-row's one top line (SubRowEdgeRule): straight between the...
- SubRowView -- The Sub-row: the second row a client's open button...
- TsAnimatedIcon -- An animated UI icon: its frames played once on...
- TsBubble -- The Bubble: the guide's signed tip, a tail down,...
- TsChoice -- The Choice: a list or grid of options, the...
- TsComet -- The App tab effect "Comet" as a trail: a...
- TsCommandRows -- The Command rows: an item's two floors of commands...
- TsCompare -- The compare frame: then over now, cut at a...
- TsDemoArc -- The demo ring's dashed arc: the turn path drawn...
- TsDemoHand -- The App tab's "Demo hand" (1.2.7, DC-218): one layer...
- TsDemoRing -- The Demo hand's drag form (MD-156): a 40 pt...
- TsDots -- Progress as dots (the Lab's components/messages.js "progress", form dots),...
- TsEmptyState -- States > Empty: a target not there yet, with...
- TsFilterPanel -- The Filters panel (KIT-U4A, D2; Media mockup panel): an...
- TsIllustration -- The kit's pictures: the empty state's azulejo grid, an...
- TsItemBar -- The Item bar: a bar panel holding the Guide,...
- TsList -- A list: rows with dividers between them, on the...
- TsListRow -- A list row: a leading icon, words, a line...
- TsMaskedImage -- A picture clipped to the look's content motif by...
- TsMediaFrame -- The Media frame: every block picture's frame.
- TsMediaGrid -- The media grid (U-CL C7): rows of TsMediaTile, a...
- TsMediaTile -- The media tile: one picture tile for every media...
- TsMini -- The Mini: the card's small sheet at the screen's...
- TsMiniPlan -- A 360's mini-plan (MD-14, 472; kit since U-CL-PROP-MEDIA, G-P):...
- TsNavBar -- The Navigation bar: one painted bar of items, neutral...
- TsNotice -- A system notice or toast: the app speaking about...
- TsOpenRow -- The Open Row: a preview's last line that opens...
- TsPeriodHead -- The period section header: date key, name, count, line...
- TsPictureLink -- The Picture link: a link to a media item...
- TsPointLayer -- The Point layer: numbered points over a picture, model...
- TsPointMarker -- The Point marker: a numbered disc in its number's...
- TsScroll -- The page scroller: vertical (or a sideways strip), no...
- TsShowFrame -- The App tab's "Show frame" (1.2.7; DC-173, DC-174, DC-196,...
- TsStatusRow -- The status row (V12d settings, AT-255, G-A D42): a...
- TsTimeline -- The Timeline (MD-06, 21, 600; AT-209): one element, three...
- TsTopBar -- The Top bar (AT-65/136/204/214): one 48 pt row (the...
- TsTransfer -- The Transfer (U-CL KIT-U4B M7, transferencias print): a download's...
- TsTransport -- The transport: one owner of the play, pause, seek...
- TsVoiceRecorder -- The Voice recorder: the veil over its panel, the...
- TsVoiceWave -- The voice wave: rounded bars, a voice's pattern while...
## L3 elements (17)
- TsAvatarButton, TsBadge, TsButton, TsButtonStack, TsChevron, TsChip, TsChipRow, TsField, TsIcon, TsIconButton, TsPeriodKey, TsPressable, TsProgress, TsSegmented, TsSlider, TsStatusDot, TsSwitch
- L2 10, L1 15: lines, type and surfaces (look values live only there)

## Regras de todos os ecras
- **Cinco niveis:** 1 superficies . 2 linhas e luz . 3 elementos . 4 componentes . 5 paginas. So os niveis 1 e 2 tem valores de aspeto; os outros escolhem (AT-272).
- **Dourado** so em tres sitios: CTA, Guia e a indicacao do caminho para um lugar (AT-217).
- **Acento** (o que esta escolhido): azul nos dois claros; marfim `#E2D8C6` no Premium escuro; azul-ceu `#93B5EE` no Playful escuro (AT-253).
- **Cores dos grupos** (About, Media, Stories...) tem uma so casa, no tema; iguais na barra, no balao e nos botoes (AT-269).
- **Cores de categoria** (21 Dez): uma paleta global de 8 cores com a maior distancia de cor entre elas, para numerar e distinguir coisas (primeiro uso: os pontos da Media); os valores do modo claro valem nos 4 looks; texto sempre branco; cada cor o mais clara e suave que o contraste do texto deixa. Casa: nivel 1 do tema (`--ts-surf-category-1..8`, valores em `valores.md`); escolhida a paleta B (21 Dez). O numero e a identidade (para daltonicos a cor so ajuda). Disco com aro branco nos 4 looks.
- **Moldura do escolhido** (21 Dez): os cantos dourados suaves da maqueta sao a moldura universal do que esta escolhido numa imagem, foto ou 3D (4.o uso do dourado).
- **Playful** tem o mesmo vidro e relevo do Premium, com linha a mao a pincel fino em todos os elementos (AT-275). Playful escuro e azul-marinho, nunca roxo.
- **Azu** e sempre o explorador 3D, tambem onde um print mostra o azulejo antigo (AT-262).
- **Texto** a 5:1 ou mais contra o seu proprio fundo, botoes, icones e formas a 3:1, nos 4 looks e nas duas paredes de teste: normal e interior escuro (AT-264, KIT-FIX).
- **Uma peca por funcao.** Variante sem uso sai (AT-261).
- **Combinacao repetida = peca do kit** (21 Dez): pecas do kit combinadas da mesma maneira em 2 sitios ou mais (ex.: o ponto escolhido = numero + moldura + numero ao lado, na foto, 3D e 360) passam a ser uma peca do nivel 4, com a regra de posicao no kit; o dominio so a chama.
- **Pagina nova ou esqueleto novo:** segue a skill `page-build` (esqueleto do kit primeiro, maiores pecas, movimento/som/vibracao do kit, caminho e estado pelo router, settings, Editor, dados, prints).
- **Desfazer / refazer** (21 Dez): so onde se edita: no runtime, as paginas que criam (Compose e afins), com um padrao partilhado do kit; no Editor offline, o do Editor (`DocumentHistory`). Nunca nas paginas de ver.
- Codigo das pecas: `Framework/Services/Runtime/Ui/Components/`. Valores: `Theme.default.asset`. O Editor passa a 1.2.1 a 1.2.10 pela ordem dos niveis (AT-270); os numeros aqui ja sao os novos.

# L2 code: Framework/Services/Runtime/Ui/Components/Surfaces/Glass/ (2 .cs; TileStories.Services.Ui)
the glass surface's blur: the world behind the glass and its blur plan. Not the glass kind's tokens (Theme) nor the shader (Resources/TileStories/Ui/Glass)

- GlassBlurRule.cs -- The glass blur's plan: halvings that bring a blur token's sigma to...
- TsGlassSource.cs -- The world behind the glass (AT-263): shows a picture in place and...

# L2 design: the pack's kit parts (kit.md rows)

- TsGlassSource: file ``Ui/Components/Surfaces/Glass/TsGlassSource.cs`` . block .ts-glass-source
- The world behind the glass (AT-263): shows a picture in place and keeps one blurred copy per blur token for the level-1 faces over it.
- options: -
- demo pages: Levels, V12Page

# L2 design: kit parts the Paths files use (54, most used first; reuse them, never copy)

- TsText, TsButton, TsIconButton, TsNotice, TsLight, TsChoice, TsPointMarker, TsBackdrop, TsNavBar, TsTopBar, PathListView, TsBubble, TsScreen, SubRowView, TsChip, TsReadAlong, TsShowFrame, TsTiles, DownloadsView, TsSegmented, TsSurface, TsAvatarButton, TsSheet, TsPanel (+30 more); the full rows of the first 8 below, the rest `--level L2 kit:<Part>`
- TsText: file ``Ui/Components/Type/TsText.cs`` . block .ts-type
- A line of words in one type role, on its size token.
- options: Caps; Gold; Quiet; Lead; Words; Role; Weight; UnityBox; Italic; Ellipsis; Align; On; LeadRule; WallDot; Roles: display-xl, display, title, heading, body, open, label, lead, chip, caption, small, tab, eyebrow, stat, ...
- demo pages: Effects, Level4, Levels, Marks, MediaControls
- TsButton: file ``Ui/Components/Buttons/TsButton.cs`` . block .ts-btn
- The Button: main, tonal, glass, outline (hairline or bold), text, soft, positive or CTA.
- options: Words; Kind; Size; Icon; Full; Kinds: main, tonal, glass, outline, outline-bold, text, positive, cta; Sizes: s, m
- demo pages: Levels, Pages, Templates, V11Page, V12Page
- TsIconButton: file ``Ui/Components/Buttons/TsIconButton.cs`` . block .ts-ibtn
- The Icon button: the kit's disc in a 48 pt target; the on-the-wall glyph lights it (CTA) by default (AT-124).
- options: Icon; Kind; Size; Context; OverMedia; Label; Named; Kinds: glass, solid, main, plain; Sizes: s, m, l; Contexts: chrome, field, head; Faces: balloon
- demo pages: Level4, Levels, Marks, MediaControls, Pages
- TsNotice: file ``Ui/Components/Messages/TsNotice.cs`` . block .ts-message
- A system notice or toast: the app speaking about itself.
- options: Words; Kind; Status; Sub; Icon; Compact; Wide; Stack; Below; Look; Kinds: system, toast; Statuses: info, warn, ok; Looks: disc, edge, tile
- demo pages: Level4, Marks, Pages, V12Page
- TsLight: file ``Ui/Components/Surfaces/Light/TsLight.cs`` . block -
- The App tab's moving light (DC-160; born as the card's light, _3.3 P4.4c2, R11, R8 S4): the ONE owner of the UI Shader Graph
- options: -
- demo pages: V11Page
- TsChoice: file ``Ui/Components/Talk/TsChoice.cs`` . block .ts-choice
- The Choice: a list or grid of options, the picked one marked.
- options: Layout; Layouts: list, grid
- demo pages: Pages, V12Page
- TsPointMarker: file ``Ui/Components/Page/TsPointMarker.cs`` . block .ts-pointmarker
- The Point marker: a numbered disc in its number's category colour.
- options: Number; Chosen; Path
- demo pages: Pages
- TsBackdrop: file ``Ui/Components/Surfaces/TsBackdrop.cs`` . block .ts-backdrop
- The picture backdrop: the wall's picture drifting, a drawn veil, Playful's hills.
- options: -
- demo pages: Templates

# L2 test fixtures of AppShell, DevTools: print harnesses and helpers (reuse them, never copy)

- MediaPagePrints (AppShell), LabAppShellFixture (AppShell), MediaB1Options (AppShell)
- MediaPagePrints.cs (AppShell/Tests/PlayMode) -- U-CL-PROP-MEDIA: one way to print a Media page -- the look set as the visitor sets; members: Look, Wall, Leave, Fit, Shot
- LabAppShellFixture.cs (AppShell/Tests/EditMode) -- GENERATED by _compile_check/export_lab_appshell.js from the committed Lab (2026-12-03): do not edit; members: readonly
- MediaB1Options.cs (AppShell/Tests/PlayMode) -- U-MD-B1 option sheets, test-only: (a) item block a1 bare commands + sunk item tier, a2 +; members: Block, PartColour, Fade, Colour, PhotoEffect, ModelEffect, Category, Palette8

- Total 22827 bytes (budget 23456: one section 22000, each more 2500, + the rules block)
