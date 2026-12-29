# App tab · v1
Estado: maqueta
A linguagem visual e as peças partilhadas por toda a app. Os outros domínios apontam para aqui e não redesenham nada. Os prints são a referência do aspeto; os números estão em `valores.md`.

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`, e cola o print por baixo. Sem nota = fica como está.

**Dois tipos de print.** Os §1 a §7 e o §13 têm o aspeto final. Os §8 a §12 e os §14 a §16 vêm da V11/V12: valem pela forma e pelo conteúdo; a face, o contorno e a linha à mão são os do §1 e §2.

**Pergunta tua:** §7 (botões dos avisos com duas ações).

## Plano por rondas (por esta ordem)
Fonte: auditoria U-KIT-SCAN (21 Dez), `TestEvidence/rounds/U-KIT-SCAN/fixes.md` F1–F20 (motion.md, state.md, domains.md).
| Ronda | O quê | Estado |
|---|---|---|
| U-KIT-MOTION-1 | F3 uma só porta de movimento, F4 Calm mantém as transições, F5 «rolar até» do kit, F7 toques com pressão/som/vibração, F11 toque de seleção | ✓ fechada 22 Dez (30ab7b7); folha das pressões na página de revisão; por fazer noutras rondas: TsField e TsNotice no TsTap, token `--ts-timeline-glide-ms` sem uso, a linha do tempo da Média ainda marca o seu reduzido (F12/U-SET1), «movimento mudou» redesenha as peças (U-SET1) |
| U-KIT-PAGE | F1 página abre a partir do botão e volta a ele (já existe `OpenFromOrigin`/`CloseToOrigin`), F2 `PathPage`: ao voltar a uma página ela aparece como a deixaste (scroll, secção aberta, ponto escolhido…); hoje cada página guarda isso à mão, passa a ser o esqueleto a fazê-lo por omissão (rec. opção B de state.md) | **A ✓ 22 Dez:** `PathPage` no kit, `PageView` usa-o por omissão, vista cheia do Cartão abre/fecha no bloco e volta como deixaste; guarda kit_lint §10 (com aliases). **B ✓ 22 Dez (de78b57):** Média (item, galeria) e o Cartão só pelo `PathPage`; volta como deixaste (lista, filtro, paragem, tempo, ecrã inteiro com comandos); baseline 0. Antes era: página do item e galeria da Média, `CardPath` (ainda liga Visit/Keep à mão, na baseline), `PoiCardSheetView:642` (salto da lista), `BlockFullView.ReturnTo` morto. |
| U-KIT-ITEM | esqueleto do item no kit (22 Dez): ecrã inteiro (estado da mesma página; comandos somem ao fim de 2 s, fica o ⌃; sair repõe os painéis), bloco do item e painel de descrição ajustáveis de forma contínua (item ≥ ~4 cm, 2 ímanes: encostar à base do item, esconder abaixo de ~1 cm), listas que tocam dentro da página (Animate), pontos; sai de `MediaItemPage`/`MediaItemPanel`/`FullViewRule` (`_media.md` §6, §12, §15) | **construída 25 Dez, à espera de revisão:** esqueleto L5 `TsItemPage` (compõe `PathPage`) + `TsItemPanel`, `TsPointList`, `TsPlayList`, `TsStage`, `TsFloatPlayer`, regras `ItemSplitRule`/`ItemFullRule`, estado `ItemPageState`; 3 tokens `--ts-cmp-item-*-cm` (folha de opções no 1.2.6 › Item page, ▶ demo `DemoItem`); Média cliente fino, `MediaPage.uss` apagado; guarda kit_lint §22 «item by hand» + `UiKitGuardTests.NoPageReimplementsTheItemSkeleton`; revisão: ecrã inteiro até à borda e por baixo da cabeça (pílula `Floating`), ⌃ também se puxa, o ⌄ do painel não tapa o ponto aberto, sem espaço para o painel (telefone deitado) o painel descansa escondido |
| U-KIT-TOPBAR (plano: começa por folha de opções no Unity — força da linha, degradê — para ele escolher; depois a opção no `TsTopBar` e a linha de filtros da galeria da Média passa para dentro; pode correr ao lado da U-ICONS-1) | `TsTopBar` aceita uma barra de filtros opcional dentro: altura e degradê ajustam-se, sem o espaço a mais, linha suave com brilho ao centro a separar (22 Dez, `_media.md` §3); folha 4 looks | M, depois da U-KIT-PAGE · **✓ 24 Dez (f3c432d, e58f620):** linha A fina na costura; banda dos filtros no vidro sólido global (`--ts-surf-glass-solid`, exceção na lista «Vidro opaco»); 1.2.3 «Divider, light» move traço + brilho; LATER: largura do brilho e fade (`_todo.md`) |
| U-TOPBAR-AUDIT ✓ 24 Dez (sem Unity) → **U-TOPBAR-PRINTS** | Todas as páginas que existem já têm a cabeça do `TsTopBar` (galeria e item da Média, cartão Half/Full e blocos, Takeover, Explore, entrada); `PageTopGuardTests.Allowed` vazio. **Fora do kit ainda:** ✕ do cartão ao lado da barra e menu do cartão (`NavMenuHeader`) → U-CL-CARD-2; slot de topo da navegação do cartão (separador/chips) — vai para `TsTopBar.Filters`? → U-CL-CARD-2; chips do Takeover → `Bar.Filters` → U-CL-CARD-3; cabeça do painel do Guia → U-CL-GUIDE; cabeça do painel do estado da RA → U-CL-WALL; barras do Find → U-CL-FIND; ~10 das 17 entradas G-H são só nomes de classe (`-head/-top/-band`): renomear nas rondas de cada domínio (Média: `md-item-page__head`, `md-panel__stop-head`; entrada: U-CL-SHELL). Definições (U-SET3) e Animações nascem sobre `TsScrollPage`. **Pergunta dele:** a linha de filtros da doca no mundo (`TsSheet` `DockHead.FilterRow`) passa a usar a mesma faixa `TsTopBar.Filters`? (rec. sim) | **U-TOPBAR-PRINTS ✓ 24 Dez** (`TestEvidence/rounds/U-TOPBAR-PRINTS/topbars.jpg`, 18 páginas × 4 looks): certas — entrada, barra principal no mundo/câmara, galeria e item da Média, filtros dentro da barra (fechados e abertos), Takeover. **Defeitos:** cabeça do cartão (meio/inteiro): ✕ fora da barra e faixa opaca vazia com bordo duro sobre a imagem → U-CL-CARD-2; cabeça da doca no mundo: o mesmo padrão → corrige-se junto na U-CL-CARD-2 (uma só cabeça, rec.); painel do estado da RA no Playful: transparente demais, texto mal se lê e medalhões por cima do texto → U-CL-WALL (ver com a `WorldStackRule`); cabeça do Explore: faixa recortada com bordos visíveis no escuro, sem ✕/‹ → U-CL-SHELL; fila de tipos aberta cortada à direita = pista de scroll (aceite). Antes: `V8SweepPrintsTests` `Sweep_*("after")` nos 4 looks + `MediaGallerySceneTests.Prints_TopBar` + `Prints_Dock` |
| U-KIT-TOPBAR-C (decisão dele, chat 24 Dez, sobre o print `card_full` de `TestEvidence/rounds/U-TOPBAR-PRINTS/topbars.jpg`) | **A regra do esqueleto da barra de topo, antes de qualquer cliente:** (1) ocupa a largura toda do contentor-pai e vai até ao limite de cima dele (sem margens nem cantos a deixar ver o fundo por cima/lado); (2) o fundo é um degradê suave que vai de 0 (em baixo) a 90 % (em cima) ao longo de toda a altura da barra, não uma banda que salta nos últimos mm; (3) tudo o que é da cabeça fica **dentro** da barra, por cima do degradê: ✕ / ‹, título, caminho, botões de ação — nada ao lado nem por fora; (4) os botões são os botões do kit (vidro, estados, toque); (5) com a barra de filtros opcional só muda a altura total e entra a linha separadora (linha A); nada mais muda. Prova: página demo da barra na tab App nos 4 looks (só título; título + caminho; + 2 botões; + filtros), com o caso do cartão Full e da doca reproduzidos na demo; ele aprova os prints **antes** de propagar. Depois: cartão Half/Full + menu (U-CL-CARD-2), doca no mundo (maqueta em curso), Takeover, Explore (U-CL-SHELL) | M, Unity, a seguir |
| U-KIT-TOPBAR-D (decisão dele, página de revisão 24 Dez, sobre os prints finais da TOPBAR-C) | **A curva da barra passa a ter 2 parâmetros dados pelo cliente** (com defaults do tema por look): opacidade máxima (90 % claro; escuro mais alto, ~96 %, a confirmar) e o ponto da altura onde essa opacidade é atingida (do topo até esse ponto fica plana na máxima; daí até à base vai a 0 suave). Default do ponto: o que deixa os botões a flutuar e o texto legível (~50 %, a confirmar). Substitui a pergunta «curva C» (3d). **Antes de construir: maquetas** com fundo de câmara AR e com página de texto + componentes a rolar por baixo, 4 looks, opções de opacidade e de ponto. Código: o mais simples (2 valores no `TsTopBar`, sem curvas nomeadas). **24 Dez noite (página de revisão, sobre a maqueta 93/96/60):** escuro a 96 está opaco demais → ~94. O ponto por omissão passa a ser automático: o meio da altura do elemento mais baixo da barra (só título → meio do título; com caminho → meio do caminho; com filtros → meio da linha de filtros). Novo estudo (U-TOPBAR-D-STUDY2) com câmara RA real (não céu alinhado ao topo) e página de texto a rolar por trás, nas 6 dimensões, propõe a melhor. **Estudo 2 ✓ (`TestEvidence/rounds/U-TOPBAR-D-STUDY2/study.md`, `rec.jpg`), rec.: claro 93 % · escuro 94 % · ponto automático (meio do elemento mais baixo, medido em `TsTopBar.FitBand()`; vazio = auto, % fixo só como opção); `TopBarRule.Bar(ink, max, holdPx, height)`, curvas com nome saem; Editor 1.2.2 Superfícies 2 linhas; sem definições nem navegação. **Decidido 24 Dez (as 4 recs aceites) + espaço caminho→linha = espaço linha→filtros (um só token de espaço nos dois lados da linha). Pronta para ronda (S/M): esqueleto `TsTopBar` + demo da tab App, prints 4 looks antes de passar aos clientes.** **Construída na ronda U-KIT-TOPBAR-D (26 Dez):** tokens de nível 1 `--ts-surf-top-max` (0,93·0,94·0,93·0,94), `--ts-surf-top-hold` (0 = automático), `--ts-surf-top-line-gap` (8 px, acima e abaixo da linha A); `TsTopBar.MaxOpacity`/`HoldPoint` (NaN = tema), `HoldAt`; Editor 1.2.2: «Top bar max opacity», «Top bar hold point» (Auto · Fixed %) + quota fixa + «Top bar shapes» (abre `DemoTopBarsShapes`). Por fazer: a página a rolar do `PageView` desenha o conteúdo por cima da faixa (já na TOPBAR-C). |
| ✓ U-KIT-DOCKHEAD (estudo U-DOCK-WORLD-STUDY, 24 Dez: `TestEvidence/rounds/U-DOCK-WORLD-STUDY/study.md`, `dock_world.jpg`; **decidido 24 Dez: C**; cabeça do cartão + doca juntas na U-CL-CARD-2: sim) | A cabeça da doca (`TsSheet` dock) passa a ser o `TsTopBar` em forma InPanel sem título, com a sua opção Filters: fechada igual a hoje; filtros abertos presos na cabeça da doca, debaixo da linha A (só quando abertos), a doca sobe a Half e volta à altura anterior; a doca baixa usa a mesma faixa; os comandos da página do item no mundo (U-MD10) também. Sai a duplicação: `TsSheet` larga `_row/_filters/_controls/_gap`; `MediaGalleryPage.Seat` e `PageView.SetPlace(World)` com um só caminho; kit_lint impede páginas de mexer em `TsSheet.FilterRow/HeadRow`. Editor: só o texto de 2 linhas da 1.2.6. ‹ fecha primeiro o painel. Prova: TsSheetDockTests, DockSheetSceneTests, DockHeadRuleTests, MediaGallerySceneTests.Prints_Dock, 4 looks, fechado e aberto | S/M, Unity, depois da U-KIT-TOPBAR-C e antes da U-CL-CARD-2 |
| U-CL-CARD-SHEET (da U-CL-CARD-2, 27 Dez) | O cartão deixa a sua `SheetMotion` própria e passa a ser um `TsSheet` do kit (paragens, arrasto, mola), como a doca; o cliente só dá o conteúdo. | M, Unity, depois da U-CL-CARD-2 |
| U-CL-CARD-MOTION (do plano da U-CL-CARD-SHEET, 27 Dez) | O ‹ e o Escape do cartão passam pelo caminho da app (sai `CardInnerBack` e a cadeia NavBackRule → Takeover.GoBack); a bandeira «Reduzir movimento» do cartão (14 ficheiros + MediaGalleryPage + linha do Editor + campo dos dados) sai, e o cartão lê `UiMotion.Of`. Auditoria C2, C4, C6, M1. | M, Unity, logo a seguir à U-CL-CARD-SHEET |
| U-KIT-MAP (só docs) | uma secção por subdomínio do kit que hoje não tem (22 Dez): movimento e efeitos (1.2.7), som e vibração (1.4), esqueletos de página (1.2.6), caminho e router, kit da média (1.2.9), com as 5 dimensões cada (design · código · Editor · dados · settings) e ligações para `world-container/_world-container.md` e `settings/_settings.md` | eu (Arquiteto), a seguir |
| U-KIT-ENTER | F6 grelha/lista a entrar, F8 painéis com entrada/saída, F9 carrossel, F10 sons sem quem os chame | folhas F6, F9 |
| U-KIT-GUARD | F13 kit.md diz o que cada peça traz, F14 kit_lint vê `ts-*` disfarçados, F20 conjuntos montados à mão → peça (C1–C6) + teste de composição repetida | depois das anteriores |
| U-KIT-GUARD2 (sem Unity) | guardas rápidas para todos os donos globais (kit_lint §11 controlos crus, §12 movimento fora da porta, §13 rolar à mão, §10 Back fora do router, §14 mundo à mão; settings_lint `PlayerPrefs`; esqueleto sem `PathPage`; ronda que toca num ficheiro limpa a sua baseline). Fonte: auditoria `TestEvidence/rounds/U-KIT-AUDIT2/findings.md` (22 Dez) | ✓ 22 Dez (d78343f): baseline com razão por linha, só encolhe; ronda que toca um ficheiro da baseline limpa-o ou escreve `Baseline: kept <ficheiro> — <razão>`; TsScreen/TsScrollPage listados para a U-KIT-SKEL |
| U-KIT-SKEL | achados 1–2: `TsScreen` e `TsScrollPage` compõem `PathPage`; TsField e TsNotice no `TsTap`; token `--ts-timeline-glide-ms`; + 2 vermelhos antigos (EditorRowBinding `commands-body`, OnTap OT-22) | ✓ fechada 22 Dez (+ pergaminho sem contorno, linha principal do balão `--ts-balloon-string` 3 px; OT-131/OT-106 substituídas por decisões do kit) |
| U-GLOBALS-S ✓ (fea5313, 878e60b) | achados S fora do Cartão: movimento pela porta (12, 19, 23, 28, 29), toques pelo `TsTap` (13, 17, 20), rolar (14, 30), `ZoomControlView` (26); cada ficheiro sai da baseline; token `--ts-path-fade-width` sem uso desde a U-NAV-CRUMB (sai de valores/tema/baseline); `CardShowTargets.Picture(index)` abre a 1.ª imagem do conjunto e não a do alvo (`m:1/d:tower` → `paco_gallery_2`): confirmar e apertar o teste do Guia; `MediaGalleryMount` (AppShell/Runtime/AppMediaHost.cs:312) ainda monta o seu próprio `PathPage` → usar `Page.Skeleton.Path` (da U-KIT-SKEL); `TsFieldNavBar` 4 vermelhos Premium claro (antigos, já na U-KIT-MOTION-1); Playful escuro: etiquetas do pergaminho (Then & now, Gallery…) creme sobre pergaminho, pouco contraste → tinta do pergaminho | M, Unity Decidido 23 Dez: no Playful o botão que liga/desliga (filtro) leva traço mais grosso quando ligado, no `TsIconButton` (todos os botões de ligar); véu mais escuro por baixo da lista do caminho, no dono do véu do kit. |
| U-NAV-LIST | lista do caminho com a pele nova (`navbar/_navbar.md` §5 notas, 22 Dez): vidro normal, «Path history» + «Current page» / «Previous pages», miniatura 56 pt (token no `TsListRow`), ícone num quadrado igual, desvanecer nas pontas ao rolar; texto da linha 1.2.4 | S, Unity, depois da U-GLOBALS-S |
| U-VEIL-GLASS ✓ 23 Dez | o véu por baixo da lista do caminho e do painel de filtros da galeria volta a vidro (ele, 23 Dez, depois do print: não quer opaco); tirar a forma «panel» do `TsVeil` e o token `--ts-surf-veil-panel` se mais ninguém os usar; prints 4 looks | S, Unity, depois da U-WC2-5 e do reinício |
| U-ICONS-PLAN ✓ 23 Dez | plano único ícones + botões (`TestEvidence/rounds/U-ICONS-PLAN/plan.md`): hierarquia L1 tokens → L2 ícone (`TsIcons` registo de funções: família, pares, fotogramas, mood) → L3 botão (`TsPressable`+`TsTap`: pressão, som, vibração; aceita **id de função**) → L4 linhas/barras → esqueletos; Editor 1.2.4 Level 3 em dois grupos **Icons** e **Buttons** (tabela de funções só de ler, popup de função), tintas ao lado das cores de grupo 1.2.1; guardas kit_lint §15 (ícone pelo nome do desenho, baseline que só encolhe, demos incluídas) e §16 (ícone fora da lista) + `IconRegistryTests`. Rondas por ordem abaixo; respostas: barra de topo começa por folha de opções; zoom sai na U-AR-NOZOOM; ícones do Cartão na U-CL-CARD-2 (aliases `CardIconKeys` já na U-ICONS-1) | — |
| U-ICONS-1 ✓ 23 Dez (95f3a7e; 81 funções em `TsIcons`, pares Action = próxima ação / State = estado atual, negrito só no escolhido, animados param quando escondidos, página «Icons», popup no Editor, kit_lint §15/§16) — **por escolher na página de revisão:** os 4 ícones «proposto» (`scale`, `move`, `reset`, `undo`) e a linha da barra de navegação (traço de hoje ou o traço dos ícones) | registo de ícones no kit (estudo `TestEvidence/rounds/U-ICONS-STUDY/study.md`, opção A): `TsIcons` função → desenho, peças do kit pedem a função; desenhos novos (`history`, `fit`); página «Icons» na tab App nos 4 looks; popup no Editor em vez de texto livre; §17 Ícones gerada; kit_lint §15 + `IconRegistryTests` | M, Unity; antes: maqueta `design_review/icons_pick.html` com as opções por função (Unity, Lab, docs) para ele escolher. Decidido 22 Dez: uma parede nunca muda o ícone de uma função (só escolhe da lista; vazio = o da função); um ícone pode ser desenho fixo ou animado (ex.: Animate, Compose), à escolha do developer Decidido 23 Dez: cada ícone tem peso normal e peso negrito; o escolhido/ligado usa o negrito, tirado do mesmo desenho pelo kit (traço mais grosso), nunca um segundo desenho; nos animados, o escolhido usa o mesmo traço grosso em todos os fotogramas. **Decidido 23 Dez (chat + comentários da maqueta):** Playful por omissão no peso normal (hoje sai negrito a mais e lê-se mal); o negrito fica só para o escolhido; Premium simples e minimalista, Playful pode ter «mood» próprio (ex.: aviso com cor) → estudo U-ICONS-STUDY2; ícones de 2 estados no mesmo botão (play/pause; sol = claro / lua = escuro) → o registo guarda pares de estado; Língua = `langAx`; RA = o símbolo dele + ícones próprios do estado da RA (ex.: scanning, animado); ícones de aviso e offline; animados = movimento suave e contínuo em ciclo infinito, com mais fotogramas se preciso (na parede 3-4 com a seta a aproximar-se, Compose 5-6 com estrelas a crescer e encolher, Animate mais; scanning também pode animar); referências dele em `_4.2_TileStories_Lab/design_review/icons_pick/refs/` (360, antes/depois, fit, tour guiado, vira o telemóvel, CC, About, Stories, Guia ✦, Jogos = cavalo do xadrez, Send, Filtros, Ordenar, Explore, AR, aviso mono e amarelo, offline). **U-ICONS-STUDY2 feito (23 Dez, `TestEvidence/rounds/U-ICONS-STUDY2/study.md`; a mesma maqueta `icons_pick.html` alargada):** faltas no kit que entram aqui — token `--ts-icon-stroke-bold` 2,6 + `TsIcon.Bold` pelo `ButtonStateRule.Strong`; Playful `--ts-icon-stroke` 2 direto (e o disco claro 2,4 → normal; corrigir o cabeçalho do `TsIcon.cs`); caso «desativado + escolhido» (face escolhida a 42 %); `TsIcons.Pair(off,on)`; `TsAnimatedIcon` passa o negrito a todos os fotogramas; `Mood` por look só para estados (aviso, erro, offline, RA limitada/perdida). Ícone por família do cartão (`_3.2` §2.1-2.2): About info · Media image · Listen headphones · Stories livro · AR onWall · Games cavalo · Visit pin · Community people · Sources. **Comentários dele 23 Dez (icons_pick):** Língua = ícone «A + letra japonesa» (langAx), não o globo · pares de 2 estados no mesmo botão: play/pause e sol (claro)/lua (escuro), a lua tem de existir (`TsIcons.Pair`) · estados da RA com ícones próprios (scanning…) além do ícone RA · ícones animados em ciclo suave e contínuo (sem «play de 1 s e pára»), com os fotogramas que forem precisos (na parede 3-4, Compose 5-6, Animate mais) · **Playful mais divertido em TODOS os ícones** (não só o aviso): estudo U-ICONS-PLAYFUL ✓ 23 Dez (`TestEvidence/rounds/U-ICONS-PLAYFUL/study.md`; rec.: duotom — as formas fechadas do desenho levam a cor da família da função, desvio 0,9, traço por cima; família nova violeta `app`; setas/✕ só traço pela regra; tokens `--ts-icon-treat`, `--ts-family-<f>-tint`, `--ts-icon-tint-cta`/`-chosen`, `--ts-icon-fill-offset`; `TsIcons` função → `Family`; `TsIcon.Function` + 2 passagens; Premium não muda; a confirmar no aparelho: azul sobre o disco navy 2,46:1, `fit`/`points` talvez `Fill = none`; CTA Playful = pincel em dourado, `--ts-line-outline-cta` Playful; 5 perguntas na página de revisão) · pergunta: CTA no Playful leva também contorno dourado, como o CTA normal? (rec. sim, se o contraste aguentar; ver na matriz). Escolhas por função: onde não comentou fica o recomendado. **Decidido 23 Dez (ele: «parece bem»):** Playful = duotom em todos os ícones (formas fechadas na cor da família, desvio 0,9), família nova violeta `app`, setas/✕ só traço pela regra, CTA Playful = pincel dourado; escolhas por função = as recomendadas onde não comentou (Língua = langAx). · **funções novas pedidas pelo contentor no mundo (§19, R2/R3):** `scale` (arrastar para crescer/encolher, diferente do `expand` do ecrã inteiro), `move` (eixos 3D), `reset` (Repor); e ação «Undo» no toast `TsNotice` se faltar |
| U-ICONS-2 ✓ 24 Dez | app, Guia, Find, Parede e Média pedem os ícones pela função (143 sítios em 32 ficheiros); um só leitor de nomes antigos (`FunctionOf`, símbolo antigo → ícone da ação); traço Premium 1,5 e barra de navegação no traço normal; desenhos P7-P9 + «move» (desenhado pela descrição: falta a imagem dele) + função nova `camera`, `turn_model`, `style`; Editor 1.2.4 «Show icon labels» + «Icon labels» (`app/icons.json › show_labels, labels`, palavras `ic_*`; precedência: palavras do botão > texto do autor > `ic_*`); texto que não cabe sai inteiro (`TsIconButton.FitLabel`), barras compactas, chevrons, barra de topo, campos e barra de navegação sem texto; regra de proteção = kit_lint §15 + `IconRegistryTests` (só Cartão → U-CL-CARD-2 e demos → U-ICONS-DEMO na lista). Prints: `TestEvidence/rounds/U-ICONS-2/clients.jpg`. LATER: §15 do kit_lint também conta símbolos fora das imagens de conteúdo (U-ICONS-DEMO); `ExploreView.cs:34` passa "camera" como texto (U-CL-SHELL); vermelho antigo `ComponentKitViewTests.Icon_APlainOne…PlayfulDarkThinner` → U-ICONS-DEMO | M, Unity |
| U-KIT-HAPTIC ✓ 23 Dez | `UiCueService.Haptic(cue, kind)` (vibração sem som) e `PlacingAidsView` passa a usá-la (tira a ponte da U-WC2-8a) | S, Unity, já |
| U-ICONS-PLAYFUL-B ✓ 24 Dez | um dono da cor dos ícones (`IconColourRule` + `TsIcon`; omissões em `IconColourDefault`): duotom por família no Playful, véu no escolhido, dourado só no CTA (`HandWeight.Gold`), cor de mood só na parte marcada (offline, aviso, erro, RA); pincel dourado do CTA Playful (degradê do token); caixa «Use icon colour» por estilo (Editor 1.2.4 › Icons, `app/icons.json › color`, Premium desligada, Playful ligada); Premium desligado = 0 px de diferença (teste sempre ligado). Tinta Premium ligada: A_55 (token de hoje). Por provar: aparelho, ícones ≤16 px, sol forte. Prints: `TestEvidence/rounds/U-ICONS-PLAYFUL-B/icons_colour.jpg` | M, Unity |
| U-ICONS-CHECK (estudo, sem Unity, 23 Dez) | (1) confirmar que os desenhos das funções da U-ICONS-1 são os das referências dele (`design_review/icons_pick/refs/`; 360, antes/depois, fit, tour, vira o telemóvel, CC, About, Stories, Guia, Jogos = cavalo, Send, Filtros, Ordenar, Explore, RA, aviso, offline) e corrigir os que não forem; (2) lista de todos os ícones ainda locais nas páginas clientes (nome de desenho em vez de função; baseline kit_lint §15) por domínio → U-ICONS-2; (3) adenda na página de revisão com 3-4 opções boas para cada ícone que ele ainda não viu (micro, seguinte, anterior, desfazer, refazer, −10 s, +10 s, escala, mover, repor…) | S, sem Unity |
| U-ICONS-PRINTS ✓ 24 Dez (`TestEvidence/rounds/U-ICONS-PRINTS/`: icons_page, clients, stroke_options; traço Premium B 1,5 **escolhido por ele 24 Dez** (hoje 2), também na barra do cartão; feito na U-ICONS-2; o traço encolhe com o tamanho do ícone (rec., como hoje); `PoiCardSheetView.cs:95` pede o ícone «Where» pelo desenho → U-CL-CARD-2) | prints da página «Icons» e de páginas clientes (Média, cartão, barra de navegação, Guia) nos 4 looks, com os ícones novos, para a página de revisão | S, Unity · **23 Dez (noite):** ele acha os ícones «bold demais, estilo infantil»: a ronda mede o traço base a 24 px no Premium e propõe 2-3 traços mais finos (minimalista, premium) numa folha de opções; o negrito fica só para escolhido no Playful; P10: a barra de navegação passa ao traço normal |
| U-KIT-SEP ✓ estudo 23 Dez (`TestEvidence/rounds/U-KIT-SEP/separators.html`, `seam.jpg`; ~15 ideias em 5 sítios, a mesma linha desenhada de 3 maneiras) — proposta: família «Separators» = formas do `TsDivider` `track · light · symbol · tiles · flourish` (+ opções Symbol, Pattern, Motion; pintores LookKit; `UiMotion`, Reduced = parado); cromo só níveis 1-2, conteúdo 3-5; Editor = grupo «Separators» na 1.2.3; cartão 7.3 e o elemento Divider escolhem pelo nome (o `DividerElement` e o divisor do `OpenSectionView` passam a usar o `TsDivider`). Rec. às perguntas: costura da barra de topo = nível 2 (2b); braços do nível 3 desvanecem; nível 4 revela com o scroll, Drift só no mosaico e nunca ao lado de texto; nível 5 = volutas + azulejo (5a); mosaico fino 4c para listas longas a confirmar; risco: no Premium claro a linha de luz quase não se vê. À espera da escolha dele na página de revisão; depois ronda Unity U-KIT-SEP-1 (S/M) · **✓ 24 Dez (a931153):** `TsDivider` é a única peça de separador, 5 formas (track · light + Fine · symbol · tiles · flourish); divisores do cartão no kit; nomes e padrões antigos convertem ao carregar; linha de luz com os valores da maqueta (mistura linear do Unity); Editor 1.2.3 Separators; pontas em `_todo.md` | **Separadores** como secção global da tab App (pedido dele): juntar as ideias que já existem (tab do cartão — separadores, mosaicos animados…, Lab, docs de decisão) numa família do kit, do mais simples ao mais artístico: linha simples (base) · linha com símbolo ao centro · linha de mosaico (animada ou não) · linha «importante»; cada um com tokens e onde se usa; a linha da barra de topo com filtros (U-KIT-TOPBAR) passa a ser um destes; folha de opções | S, sem Unity; depois ronda Unity · **Decidido 23 Dez (noite):** família de 5 níveis aceite (P2); **sem regra que limite níveis** — o developer escolhe qualquer nível em qualquer sítio (código mais simples; P3 recusada); por omissão as barras usam a linha de luz de hoje (B) e a costura da barra de topo a A; P4 3a, P5 sim, P6 5a (recomendações) |
| U-KIT-HELPERS ✓ estudo 24 Dez (`TestEvidence/rounds/U-KIT-HELPERS/study.md` + `helpers.html`; na página de revisão, 23 decisões) — rec.: uma família «Helpers», camadas ecrã e mundo; dono único `Helpers.Show(kind, target, owner)`; Premium/Playful diferem só em material e easing; tokens novos `--ts-world-*` e `--ts-cmp-helper-*`; shader `HelperMatcap`; rondas HELPERS-1 (L, absorve a U-WC2-8b2) → 2 (M, antes da 8i) → 3 (M) → 4 (S, antes da 8d) → 5 (M, Compose) → 6 (S, Jogos); a U-WC2-7 encolhe. **Escolhas dele (24 Dez):** recomendações aceites, com estas mudanças — **H1** corrida de luz também no Playful, mais curta; comprimento da corrida é um valor no Editor (por omissão curto, para a peça junto à borda); **H3** seta 3D a sério (aponta também para a frente/trás); **H4** seta mais 3D, clara esq/dir e frente/trás; experimentar os chevrons da corrida em verde; valor de tamanho no Editor, por omissão do tamanho de um botão; **chegada** Premium serve também no Playful; **H5** o Editor guarda todas as formas para o developer (e para os Jogos); o farol serve no minimapa de «fora da parede»; **H6** tubos também no Playful, mais pequenos, mais compactos e grossos, azul claramente frente/trás (não diagonal); **H7** ok, útil também para o Guia IA; **H13** realce = o frame (B) global do kit (`TsShowFrame`), melhorado e igual em todo o lado, sem escurecer o mundo; wow com pouco custo no telemóvel. Por isso Premium e Playful partilham a forma (Q3 = sim, só material). **STUDY2 ✓ 24 Dez** (`TestEvidence/rounds/U-KIT-HELPERS/study2.md` + `helpers2.html` + `captures2/`; na página de revisão, `helpers/helpers2.html`; 18 decisões, rec.: H1 corrida 2 (1-5, um só valor); H3 seta 3D + 2 cópias 1-2-3, face sempre à câmara, frente/trás com 30°; H4 = chevrons verdes da H1 em 3D (o seu tamanho fixo no ecrã, 44 pt, S/M/L); H6 azul atravessa a peça, inclinação 28°/22° só no azul, tubos 26×9 pt, toque 44 pt; festa do encaixe = luz à volta da peça + onda; objetivo de jogo = painel de vidro + 3 estrelas; dourado no painel do objetivo; 1.2.7 Celebration editável; peça nova `TsStars`; minimapa fora da parede = parede em cima + farol + tracejado; H13 = `TsShowFrame` (cantos + luz uma vez), sem escurecer; looks de realce do Lab ficam no Lab; orçamento ≤ 4 draw calls e 40 partículas por festa). Substitui as escolhas H4/H13/H10 do 1.º estudo. **Escolhas dele (24 Dez, «parece bem» + comentários):** as 18 rec. aceites, com estas mudanças — **H3** no Premium a seta é menos transparente e mais cheia, perto do Playful; **H4** chevrons verdes em 3D ficam sempre **deitados no chão** (setas 3D horizontais em perspetiva real, como a versão C), qualquer que seja a direção; e o boneco é a **versão D (anel com ponteiro)**, com o **boneco do Playful** e a **seta do Premium** nos dois estilos (Premium = Playful); **H6** setas de mover: simples, 3D, não redondas, a mesma seta da H4-D; esq/dir e cima/baixo encostadas à peça, frente/trás no centro da peça; nunca a apontar para o visitante a 0°: quando o eixo fica de frente, roda ~15° para a diagonal (snap); frente = azul vivo, trás = azul fantasma. → HELPERS-1 desbloqueada (Unity) | **Secção nova da tab App, «Helpers»**: objetos auxiliares do mundo e do ecrã — setas de direção (mover o visitante, apontar o telemóvel), sequência de chevrons que acendem um a um, pegas e setas de arrastar/mover/escalar/rodar, marcas de destino e de «estás aqui», boneco do visitante, alvos de encaixe, rastos, brilhos de borda — com **aspeto e movimento** modernos, nível jogo top (glow, vidro, 3D suave), estilo próprio no Premium e no Playful; refs dele em `TestEvidence/rounds/U-KIT-HELPERS/refs/`. Inclui use cases além do contentor (Jogos, circuitos, Compose com publicação para Instagram em cena 3D e em ecrã) e o que o Lab já tem; 6 dimensões; opções lado a lado; ferramenta da maqueta livre (Blender opcional) | S/M, sem Unity; depois rondas Unity a planear |
| U-THEME-RENAME (M/L, Unity; ainda por planear) | os ~920 nomes `--ts-*` fora dos prefixos de nível (`tools/token_lint.baseline`) passam aos nomes por nível, por domínio, com migração no tema e nos USS; os ficheiros partilhados do tema (`Theme.default.asset`, `Theme.default.uss`, `LineRule.cs`) ficam com `Baseline: kept … — U-THEME-RENAME` até lá | M/L, Unity |
| U-ICONS-DEMO ✓ 28 Dez (`TestEvidence/rounds/U-ICONS-DEMO/`: demo_before_after, diff_crops) | as páginas de demo Levels, MediaControls, V11 e V12 pedem os ícones pela função; 5 funções novas com o desenho de antes: `film` (media), `magic` (wand, app), `phone` (ar), `royal` (crown, stories), `motion` (app); a grelha de fotogramas da MediaControls lê o desenho do registo (`TsIcons.Of(f).Drawing` + `UiIcons.FrameKey`); baseline §15 vazia | S, Unity · **por fazer:** Pages, Sheet, Level4, Templates ainda nomeiam desenhos em listas que as guardas não leem |
| U-ICONS-CARD ✓ 28 Dez (`TestEvidence/rounds/U-ICONS-CARD/`: icons_new, card_icons) | as palavras do Cartão pedem só funções do registo: 9 funções novas em `TsIcons` com o desenho de antes — `time` (clock), `accessibility` (access), `tickets` (ticket), `light` (sun) na família visit; `jump_to` (jumpTo) e `grid` em nav; `timeline` em stories; `chat` em community; `chart` em about; menu = `read`, star = `rating`; o mapa `CardIconKeys.Icons` é lido pelo kit_lint §15 e pelo `IconRegistryTests`; palavras guardadas iguais | S, Unity · **por decidir:** `timeline` lê-se fraco a 20 pt; `jump_to` quase igual a `download` |
| U-KIT-GESTURE (construída 28 Dez, à espera de revisão; `TestEvidence/rounds/U-KIT-GESTURE/`: gesture_before_after, gestures_*) | uma peça de gestos no kit, porta `Gesture` em `Services/Runtime/Gestures`: `Swipe` (SwipeGrab), `Press` (PressDrag: folha, tamanho da peça), `Pinch` (PinchPan: arrastar/rodar, pinça, toques, Ctrl + roda; era o PreviewSurface da Média), `Carry` (HoldCarry: segurar e levar o Azu; arrastar antes rola); limiares em `GestureRule`; TwoFingerPinch e LongPress mudaram-se para lá; os 6 donos só chamam a peça; guarda kit_lint §25 (captura do ponteiro ou dedos à mão fora da peça); página demo Gestures (1.2.7, ▶); auto-giro também parado no Calm | M, Unity · resto → U-KIT-GESTURE-2 (TimeControlView, TsCompare, TsProgress, TsVoiceRecorder, HelperMarks) |
| U-CL-CARD-1..3 | o Cartão (antiga U-CL-PROPAGATE, maior dívida): 1 movimento pela porta (3, deixa de vir dos dados da parede) + Back/scroll (4, 5, 11); 2 botões e toques do kit (6, 7, 10); 3 elementos → peças do kit + linhas de aspeto (8, 9, .uss) | L, Unity, depois da U-KIT-ITEM |
| U-CL-FIND · U-CL-GUIDE · U-CL-WALL · U-CL-SHELL | resto da antiga U-CL-PROPAGATE por domínio: Find 16 (F18), Guia 22, Parede/On tap 24, 27, Tempo 28 (F17), entrada/Explore 29 + .uss Da U-GLOBALS-S: WALL ← achado 26 (Zoom UXML → `TsIconButton`, religar `_template` nas cenas LivingRoom/Panorama + `LivingRoomSceneWiringTests`) e 28 (botões com texto do TimeControl: `TsIconButton` ou opção de etiqueta no kit); GUIDE ← `GuidePanelPlacesTests.TheAskLine` x2 vermelho desde 22d9fe8 (`GuidePanelView.cs:131` põe sempre a linha curta no lugar Card; DC-104 quer a longa onde cabe): decidir e alinhar; **Services (da U-WC2-8a):** `UiCueService.Haptic(cue, kind)`, vibração sem som, para a festa suave (hoje `PlacingAidsView` chama `UiCueRule.Decide` + `Haptics.Play`); SHELL ← 29 (linhas de aspeto nos .uss do onboarding) e 30 (`SystemNoticeDock` → peça do kit para uma pilha de avisos, se 2 clientes; **da U-WC2-5:** `SystemNoticeDockSceneTests` falhou 1× no Premium claro, disco alfa 0,70 contra ≥ 0,93, sem mudança nesse código: ver se é instável ou real) | nas rondas de cada domínio, cada uma baixa a sua baseline |
| U-HEALTH (substitui U-FULL-N) | `test-suite-review` + `code-health-review` com corrida FULL; vigiar `OnTapSceneTests…InTheFourLooks` «playful dark: the kinds enter» (falhou 1 vez em 5, U-GLOBALS-S) e `MediaGallerySceneTests.Collapse_…VeilCloses…` (falhou 1 vez, U-MD-REDS); testes de contraste sobre vidro passam a ler os renders (`ThemePixelSet.SeenOverBackdrops`), não o `backgroundColor` | depois da fila do Unity |
| U-KIT-TOUCH-TOKEN | `--ts-touch-target` (alvo de toque, fora dos prefixos de nível) passa a um nome com prefixo (`--ts-el-*` ou `--ts-size-*`) e os 5 .cs que o leem mudam juntos; tira-o do `token_lint.baseline` (pedido pela U-WC2-DEPTH: `WorldPiece.cs` ficou com `Baseline: kept`) | S, sem Unity; por planear |
| Por domínio | F15 world-container → v2 (`world-container/_world-container.md` §11), F16 → U-SETTINGS (`settings/_settings.md`), F17 WallTime, F18 Find, F19 Cartão (rondas de área) | nas rondas de cada domínio |

**Da revisão geral 29 Dez (a confirmar / defeitos):**
- Folha final dos Helpers (`domains/rondas/helpers_final.html`, desde 25 Dez), 6 escolhas. Rec.: (a) luz da borda 0,5 dourada em elipse; (b) diagonal do boneco é o teu olho (alternativa seta reta); (c) «Next» = CTA do kit; (d) respirar do frame 0,55/0,14; (e) traço na parede 5 pt; (f) raios do objetivo ficam, provar no tablet. `TestEvidence/review_29dez/img/kit-04.jpg` `TestEvidence/review_29dez/img/kit-05.jpg` `TestEvidence/review_29dez/img/kit-06.jpg`
- Barra de topo sobre página a rolar: texto meio visível por baixo do caminho. Rec.: aceitar (o automático foi decisão tua). `TestEvidence/review_29dez/img/kit-02.jpg`
- Gestos: «carregar o Azu» 0,35 s e menu 0,5 s ficam dois limiares (tomada pela rec.). Confirmar só no tablet. `TestEvidence/review_29dez/img/kit-11.jpg`
- Sub-row: badge do tipo escolhido e escolhas poço/período, tirar ou repor? Por decidir (exceção `SubRowLooks` da U-HEALTH; sem rec.). `TestEvidence/rounds/U-APP-TOUR/tour_card.jpg`
- Defeitos: título do painel quase invisível no Playful claro; seta 3D Premium pálida. `TestEvidence/review_29dez/img/kit-06.jpg`
- Defeito: caixa branca do mini-plano debaixo da cabeça da doca aberta. `TestEvidence/review_29dez/img/kit-03.jpg`

## Regras de todos os ecrãs
- **Receita para planear uma página, uma funcionalidade ou um domínio** (22 Dez; vai em todos os pacotes):
  1. **Esqueleto:** procura no `kit.md` o esqueleto (nível 5) que serve; a página é esse esqueleto + dados. Não serve → compõe um esqueleto novo no kit a partir das maiores peças, com tudo de origem: `PathPage` (abre do botão, fecha para ele, caminho, ‹, volta como deixaste), movimento pela porta `UiMotion.Of`, toques pelo `TsTap`, rolar pelo `TsScroll`; só depois o usa a página.
  2. **Peças:** dentro do esqueleto, a maior peça do kit que serve (nível 4 antes de 3, 3 antes de 2); nunca a cópia de uma peça numa página. Falta uma peça → entra no kit primeiro, com a sua folha de opções.
  2b. **Ícones:** uma função mostra o ícone do registo (`TsIcons`, por id de função); falta uma função ou um desenho → entra primeiro no kit; uma página nunca nomeia um desenho (guardas `kit_lint` §15/§16 a partir da U-ICONS-1).
  3. **Aspeto:** só tokens; nenhuma cor, alfa ou tamanho na página; o grupo que só agrupa não pinta. Pormenores por decidir → folha de opções no Unity (só para escolher o default do kit), não valores inventados. Página cliente e demo sem argumentos de aspeto (`__AI_worker.md` §3).
  4. **Mundo:** o que vai à parede ou ao mundo passa pelo contentor no mundo (`PlaceWorldGroup`, `group.Lay`, página do item em `PagePlace.World`).
  4b. **Camadas do mundo** (U-WC2-DEPTH, 24 Dez; um só dono em código: `WorldStackRule`, lida só para ler na 1.2.8 › World layers, sem dados nem definições). O que está no mundo desenha-se pela **distância real à parede** (certa de qualquer ângulo); faixas fixas só onde a profundidade empata ou mente. O ecrã fica sempre por cima do mundo. Uma só porta: `WorldLayers.Seat(coisa, camada)` põe a ordem (e a marca da camada, `WorldLayerTag`, que o censo `WorldLayerCensusTests` lê); `WorldLayers.Root` dá o anfitrião às linhas de ecrã; `WorldLayers.Place` põe a distância. As linhas são a lista com tipo `WorldLayerId` (U-WORLD-LAYERS-1). Um cliente nunca escreve uma ordem nem um desvio ao longo da normal da parede (`WorldStackGuardTests`, `WorldDepthGuardTests` ficam vermelhas); a distância vem de `WorldDepth`; os documentos de ecrã leem `ScreenStack`.

     | Camada (da frente para trás) | Por | Quem desenha | O número que se muda | Definição que a esconde | Parede perdida | Cede o lugar |
     |---|---|---|---|---|---|---|
     | Sobreposições de dev (`Dev overlays`) | ecrã (`ScreenStack.Dev` 10000) | `FrameTimeReadout` | — | — (só dev) | — | — |
     | Avisos do sistema (`System notices`: uma camada do documento das páginas) | ecrã | `TsNotice` / `ArPopHost` | — | — | ficam | — |
     | Páginas, takeovers, folhas (`Pages, takeovers, sheets`) | ecrã (`ScreenStack.Pages` 10) | `AppScreensHost` | — | — | ficam | — |
     | UI de ecrã (`Screen UI`: barra de topo, doca, navegação, barra do item, controlo do tempo, passo do tour, Azu) | ecrã (`ScreenStack.Ui` 1, `Card` 2) | as páginas; `ScreenSeat` nas cenas | — | — | ficam | — |
     | Camada de ecrã do mundo (`World's screen layer`: chevrons, brilho da borda, ajudas de colocar, controlos da peça ✕ escala mover repor, moldura do lugar escolhido, chevron de guia do painel) | ecrã (`ScreenStack.World` −1, `WorldLayer.WorldRoot`) | `WorldLayers.Root`: `PlacingAidsView`, `PieceControlsView`, `ChosenPlaceGuide`, `WallPanelView` | — | `wall.pointers`, `wall.hints`, `wall.minimap` | as ajudas escondem; cantos de procura | — |
     | Setas da peça no mundo (`Piece controls`: as setas de mover H6, `TsMoveArrows`) | faixa (7200) | `PieceGizmoView` (pede `Helpers.Show(Move)`; não desenha) | — | — | escondem | — |
     | Ajudas 3D (`3D helpers`: seta 3D H3 `TsHelperArrow`, boneco H4-D + chevrons no chão `TsHelperFigure`; U-KIT-HELPERS-2) | faixa (7150) | `Helpers` (pedidas por `PlacingAidsView`; demo `HelpersWorldDemo`); sem distância à parede no censo | — | `wall.hints` | escondem | — |
     | Painel na parede (`Wall panel`: On tap, cartão) | faixa (7100) | `WallPanelView` | 1.2.8 › Classes › Wall panel › In front of the wall (10 cm; o On tap para aos 12) | — | congela no vidro | passo 0 (o foco) |
     | Peça segurada (`Held piece`) | faixa (7000…7009) | `WorldPiece` | — | — | congela | — |
     | Peças a flutuar (`Floating pieces`: e mais tarde os agentes e partículas do Wall Life) | profundidade (10 cm em diante) | `WorldPiece` | 1.2.8 › At once › In front by | `wall.life` (Wall Life) | as outras desvanecem, a ativa congela | — |
     | Peça encaixada (`Laid piece (snapped)`: 1 cm, ordena a 5,5 cm, pele da parede) | profundidade* | `WorldPiece` | — | — | desvanece (não a ativa) | — |
     | Marcadores, clusters, etiquetas (`Markers, clusters, labels`: 5 cm numa parede plana; numa sala 3D o ponto dos dados; a linha guia logo abaixo do seu marcador) | profundidade | `MarkerView`, `MarkerClusterView`, `MarkerLeaderLine` | 1.2.8 › Classes › Marker › In front of the wall (5 cm) | `wall.labels` (etiquetas) | desvanecem | passos 2-3 |
     | Linhas (`Lines`) | faixa (−20 / −19) | `WorldLineView` | — | — | desvanecem | fora da escada |
     | Superfície (`Surface (flush on the wall)`: ordem interna fixa mapa < então e agora < hora do dia < repintar < remendo < animação plana < moldura de destaque < See through; reservada) | superfície (−60…−32, passo 4) | `SeeThroughView` (`PictureQuadContent`, U-WC2-6b); a chegar: Wall Life K1/K2, `WallHighlightView` | — | `wall.life` | desvanece | fora da escada |
     | Fantasma (`Ghost (behind the wall)`: parte atrás da parede) | faixa (na malha da peça) | `PictureQuadContent` | — | — | — | — |
     | Foto da parede (`Wall photo (flat wall)`: parede plana) | faixa (−100) | `FlatWallView` | — | `wall.photo` | — | — |
     | 3D opaco (`Opaque 3D`: modelos (U-MD-3D-WORLD), peças com dobradiça a chegar) | opaco (buffer de profundidade) | `Object3DContent` | — | `wall.life` (dobradiças) | desvanece | fora da escada |

     Cada linha nomeia entre plicas a sua linha de `WorldStackRule.Layers`, pela mesma ordem e com o mesmo «Por» (`python tools/doc_check.py` fica vermelho se a tabela e o código divergirem). Guardas rápidas sem Unity: `kit_lint` §18 (ordem escrita fora de `WorldStackRule`), §19 (desvio ao longo da normal da parede fora de `WorldDepth`), §20 (ordem guardada em cenas e prefabs); cada uma com baseline que só encolhe, cada linha com a ronda que a tira.

     Peça a flutuar empurrada para menos de 5 cm vai para baixo dos marcadores. Entre coisas transparentes não há buffer de profundidade; o 3D opaco escreve-o e liga com o 1.º cliente 3D. As linhas reservadas têm um marcador de lugar no ▶ da 1.2.8 › World layers.
  5. **Escolhas do visitante:** chaves declaradas no `<Domínio>Registrations` e lidas pelo `AppSettings`; memória de página não é definição (vai no `PathPage`).
  6. **Editor e dados:** cada escolha do autor tem a sua linha (skill `editor-rows`); dados no esquema de `places/<id>.json` / `app/*.json`.
  7. **Prova:** prints nos 4 looks; as guardas verdes: `kit_lint` (§10 caminho e Back fora do router, §11 controlos crus do Unity, §12 movimento fora da porta, §13 rolar à mão, §14 mundo à mão, §18-20 ordem e profundidade do mundo à mão, §22 divisor, ecrã inteiro ou Back interno de uma página de item fora de `TsItemPage`), `kit_catalog --check` (esqueleto sem `PathPage`), `settings_lint` (chaves, `PlayerPrefs`), `token_lint`, `MotionGateGuardTests`; um ficheiro que a ronda toca sai da baseline (`round_check`). O plano escreve uma linha por passo: «do esqueleto» / «feito aqui» / «n/a + porquê».
- **Cinco níveis:** 1 superfícies · 2 linhas e luz · 3 elementos · 4 componentes · 5 páginas. Só os níveis 1 e 2 têm valores de aspeto; os outros escolhem-nos dentro do kit, nunca uma página cliente ou demo (AT-272; `__AI_worker.md` §3).
- **Dourado** só em três sítios: CTA, Guia e a indicação do caminho para um lugar (AT-217). Exceções escritas: a moldura do escolhido (abaixo), a festa do encaixe (Rim: brilho, luz à volta da peça, onda, faíscas e ✓ dourados, 1,2 s) e o painel do objetivo de jogo (estrelas, raios, CTA dourado) (U-KIT-HELPERS-3).
- **Festas (U-KIT-HELPERS-3):** um só dono, `Helpers.Celebrate(kind, target, owner)` (Snap · Resnap · Goal · Route); formas em `app/helpers.json › celebrate{snap, goal}` (Rim/Seal/Burst/Off; Stars/Medal/Confetti), editáveis na 1.2.7 Celebration com ▶ por forma; peça nova `TsStars` (L3, 0-3); Reduzir movimento = formas paradas; orçamento ≤ 4 draw calls, ≤ 40 partículas, sem flash de ecrã inteiro (`TestEvidence/rounds/U-KIT-HELPERS-3/cost.txt`). O painel do objetivo não é um aviso: fica na linha Screen UI do cliente, na placa do kit (`ComponentPicks.Search`, texto ≥ 5:1 sobre a parede nos 4 looks); toda forma de objetivo (Stars, Medal, Confetti) leva a ação do jogo no CTA, apanha os toques e fecha no CTA ou no ‹ (`Helpers.Back`, primeiro passo do Back da app). Valores de aspeto em `--ts-cmp-celebrate-*`; a medalha usa o par estável `--ts-wall-mark` / `--ts-on-wall-mark`.
- **Acento** (o que está escolhido): azul nos dois claros; marfim `#E2D8C6` no Premium escuro; azul-céu `#93B5EE` no Playful escuro (AT-253).
- **Cores dos grupos** (About, Media, Stories…) têm uma só casa, no tema; iguais na barra, no balão e nos botões (AT-269).
- **Cores de categoria** (21 Dez): uma paleta global de 8 cores com a maior distância de cor entre elas, para numerar e distinguir coisas (primeiro uso: os pontos da Média); os valores do modo claro valem nos 4 looks; texto sempre branco; cada cor o mais clara e suave que o contraste do texto deixa. Casa: nível 1 do tema (`--ts-surf-category-1..8`, valores em `valores.md`); escolhida a paleta B (21 Dez). O número é a identidade (para daltónicos a cor só ajuda). Disco com aro branco nos 4 looks.
- **Moldura do escolhido** (21 Dez): os cantos dourados suaves da maqueta são a moldura universal do que está escolhido numa imagem, foto ou 3D (4.º uso do dourado). Na parede (`WallHighlightView`) usa os seus traços: `--ts-cmp-show-frame-wall-stroke` 5 pt, `-wall-under` 1,5 pt, `-wall-glow-width` 14 pt (o ecrã fica nos 3 / 1 / 7); a respiração na parede nunca desce abaixo de `--ts-cmp-show-frame-wall-breath-low` 0,85 (cantos dourados firmes, H13) (U-KIT-HELPERS-5).
- **Moldura das peças no mundo** (U-WC2-7, frame A): foto e vídeo levam aro de vidro de cantos redondos (`--ts-cmp-piece-frame-rim` 3 pt, raio `--ts-radius-s`), linha escura por fora (`-under` 0,75 pt), o contorno do kit e a sombra `--ts-shadow-raised`, com uma luz fraca a correr sobre o aro e a linha, com halo (`--ts-cmp-piece-frame-run-alpha`, `-halo` 2 aros, uma volta em `--ts-duration-piece-frame-lap` 12 s, cada peça na sua fase); a escolhida: aro dourado (`-rim-gold` 0,85), contorno CTA, brilho dourado e luz dourada de cabeça branca (`-run-alpha-chosen` 0,9, `-lap-chosen` 6 s); 3D sem moldura; as tintas do Premium claro nos 4 looks (`ShowFrameRule.Piece`); Reduzir movimento = luz parada. Desenho: `PieceFrameView` (contentor), na malha da peça.
- **Luz suave** (U-KIT-HELPERS-5): o brilho da borda (elipse ou contorno), os raios do objetivo e os brilhos do vidro são uma só malha com alfa por vértice (`SoftFill`): sem bandas; a elipse fica centrada na corrida, a corrida colada à borda da área da câmara; a luz é o dourado da corrida (`--ts-cmp-edge-glow-light` → `--ts-wall-mark`, pico 0,5), a corrida do Toward nunca abaixo de `--ts-cmp-helper-toward-low` 0,85 (≥ 3:1 sobre a parede), o contorno (Rim) numa faixa por dentro da área (`--ts-cmp-edge-rim-spread`); raios a 0,4.
- **Playful** tem o mesmo vidro e relevo do Premium, com linha à mão a pincel fino em todos os elementos (AT-275). Playful escuro é azul-marinho, nunca roxo.
- **Azu** é sempre o explorador 3D, também onde um print mostra o azulejo antigo (AT-262).
- **Texto** a 5:1 ou mais contra o seu próprio fundo, botões, ícones e formas a 3:1, nos 4 looks e nas duas paredes de teste: normal e interior escuro (AT-264, KIT-FIX).
- **Uma peça por função.** Variante sem uso sai (AT-261).
- **Combinação repetida = peça do kit** (21 Dez): peças do kit combinadas da mesma maneira em 2 sítios ou mais (ex.: o ponto escolhido = número + moldura + número ao lado, na foto, 3D e 360) passam a ser uma peça do nível 4, com a regra de posição no kit; o domínio só a chama.
- **Texto que não cabe num botão** (22 Dez): perde partes inteiras, da menos importante para a mais importante (ex.: «All · N · 1755 ⌃» → «All · N ⌃» → «All ⌃»); nunca corta uma palavra nem sai do ecrã. Regra do kit, para todos os botões com resumo.
- **Ponto escolhido: moldura por omissão, o cliente pode pedir a sua** (22 Dez; argumento decidido por ele, a exceção que a regra do aspeto permite, `__AI_worker.md` §3): `TsPointLayer` mostra a moldura dourada por omissão; o cliente passa uma opção (sem moldura) e recebe o ponto escolhido para o realçar ele mesmo. No 3D o realce é pintar a sub-parte do modelo com uma cor suave e transparente, que vem de um token do kit (nunca um valor do domínio). Uma só opção na peça e um só token; a peça nunca sabe o que é um modelo 3D.
- **Esqueleto novo de página** (22 Dez): compõe um `PathPage` (U-KIT-PAGE). Abre a partir do botão que o abriu, fecha para ele, e o caminho, o ‹ e o regresso «como deixaste» vêm de graça; a página cliente só junta o seu estado próprio (`Capture`/`Restore`). O `PageView` já o faz por omissão. Guarda: `kit_lint` §10. O caminho em si (cabeça, lista, router) é do domínio Nav bar (`navbar/_navbar.md` §3).
- **Peça nova do kit** (22 Dez): se mexe, pergunta à porta única `UiMotion.Of(elemento, tipo)` (nunca um «reduzir movimento» seu); se se toca, responde pelo `TsPressable`/`TsTap` (pressão + som + vibração); se rola sozinha, usa `TsScroll.GlideTo`. A guarda `MotionGateGuardTests` fica vermelha se não. A página cliente não faz nada disto: vem com as peças.
- **Página nova ou esqueleto novo:** segue a skill `page-build` (esqueleto do kit primeiro, maiores peças, movimento/som/vibração do kit, caminho e estado pelo router, settings, Editor, dados, prints).
- **Desfazer / refazer** (21 Dez): só onde se edita: no runtime, as páginas que criam (Compose e afins), com um padrão partilhado do kit; no Editor offline, o do Editor (`DocumentHistory`). Nunca nas páginas de ver.
- Código das peças: `Framework/Services/Runtime/Ui/Components/`. Valores: `Theme.default.asset`. O Editor passa a 1.2.1 a 1.2.10 pela ordem dos níveis (AT-270); os números aqui já são os novos.

## 1. Superfícies
![agora](screens/superficies.jpg)

- **Fica:** três profundidades: elevado, plano, afundado. Um só vidro (ONE GLASS, 21 Dec): todas as faces (barras, pesquisa, painéis, placas, poços, discos, fichas) são `--ts-surf-glass-tint` a `--ts-surf-glass-a`, sobre uma só cópia desfocada da parede (`--ts-surf-glass-blur`). O passo e a profundidade mudam só a luz, o aro e a sombra, nunca a opacidade (AT-265). As maquetas não decidem a transparência.
- **Botões sem etiqueta** (21 Dez): por omissão nenhum botão mostra etiqueta, em todo o lado; uma página só a mostra pedindo-a pelo nome, para um caso essencial, e essas exceções ficam no catálogo do kit (U-KIT-CLEAN linha 9).
- **Cor por papel no Playful** (21 Dez): os balões do On Tap e os botões da barra do cartão voltam a ter a cor do seu papel (Guia, About, Media, Save) (confirmado na página, 21 Dez); exceção aprovada ao vidro único. Perdeu-se em KIT-U3 (19 Dez); corrige-se no kit (`ButtonStates.Paint`), com folha.
- **Contentor que só arruma** (21 Dez): não pinta face nenhuma (transparência total); só as superfícies pintam o vidro, para não somar opacidade.
- **Vidro opaco:** `--ts-surf-glass-solid` só nos usos listados aqui: o fundo «sólido» do palco de média (`.ts-media-stage--solid`, kit, MD-252) e a tecla escolhida do seletor no Premium (`.ts-segmented__item--on` elevada, 21 Dez: escolhido = cor cheia). (A faixa sólida dos filtros da barra de topo saiu na U-KIT-TOPBAR-C, 24 Dez: os filtros ficam sobre o mesmo degradê da barra.)
- **Comporta-se:** uma face dentro de outra sobe um passo: n1 sobre a parede, n2 sobre n1, n3 dentro de um afundado. Há mais dois tons: CTA (Guia) e invertido (aviso).
- **Peças:** `TsSurface` (profundidade · tom · passo), `TsVolume`.
- **Código:** `1_Surfaces/`
- **Editor:** 1.2.2 Superfícies
- **Dados:** tema, nomes `--ts-surf-*`
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `SurfaceRuleTests` (a criar), `ThemeTokenGuard`

![looks](screens/superficies-looks.jpg)

### Notas

## 2. Linhas e luz
![agora](screens/linhas.jpg)

- **Fica:** contorno com luz em cima e sombra em baixo, em todos os looks (AT-274); linha de luz que esvanece nos cantos. No Playful, pincel fino, suave e irregular, com pontas afiladas.
- **Comporta-se:** normal 1,5 px · fino 1 px · escolhido 2,5 px · CTA 2 px. O halo só existe no CTA e no estado do aviso.
- **Peças:** `TsRoughFrame`, `HandPenRule`, `TsGlint`, `TsHalo`.
- **Código:** `2_Lines/`
- **Editor:** 1.2.3 Linhas e luz
- **Dados:** tema, nomes `--ts-line-*`, `--ts-hand-*`, `--ts-glint-*`, `--ts-halo-*`
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `HandPenRuleTests`, `GlintRuleTests`

![looks](screens/linhas-looks.jpg)

![pincel a 2x](screens/pincel.jpg)

### Notas

## 3. Elementos
![agora](screens/elementos.jpg)

- **Fica:** discos, botões, fichas, campo, segmentado, teclas e pontos. Escolhido num disco = anel e ícone no acento; num botão ou ponto = face cheia do acento.
- **Comporta-se:** o disco leve é um estado, sem contorno e com ícone mais grosso (AT-266). O chevron tem a cor da linha de onde abre: acento, ou dourado com disco transparente (AT-277).
- **Peças:** `TsIconButton`, `TsButton`, `TsChip`, `TsField`, `TsSegmented`, `TsPeriodKey`, `TsAvatarButton`.
- **Código:** `3_Elements/`
- **Editor:** 1.2.4 Elementos
- **Dados:** escolhas, nunca valores
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `ButtonStateRuleTests` (a criar)

![looks](screens/elementos-looks.jpg)

### Notas

## 4. Barra de topo
![agora](screens/barra-topo.jpg)

- **Fica:** toda a largura do ecrã, sem cápsula: o degradê do topo da página, de 90 % a 0 em 132 px, com desfoque que também esvanece (AT-273).
- **Comporta-se:** ✕ à esquerda, título, até 3 botões à direita; botões e título assentam no degradê. O caminho por baixo do título é do doc da Nav bar, §3.
- **Peças:** `TsTopBar`, `TsFade`, `TsIconButton`.
- **Código:** `4_Components/Page/`
- **Editor:** 1.2.5 Componentes · 1.2.2 › Barra de topo
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `TopBarPrintsTests`

![looks](screens/barra-topo-looks.jpg)

### Notas

## 5. Comandos em dois andares
![agora](screens/comandos.jpg)

- **Fica:** em cima os comandos próprios do item, num afundado; em baixo os comuns. Sem linha a dividir; 132 px de altura ao todo (AT-276).
- **Comporta-se:** sem palavras por baixo dos ícones, por omissão (AT-226). O que não se aplica esconde-se.
- **Peças:** `TsCommandRows`, `TsIconButton`, `TsTransport`.
- **Código:** `4_Components/Page/`
- **Editor:** 1.2.5 Componentes
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `CommandRowsLayoutTests` (a criar)

![looks](screens/comandos-looks.jpg)

### Notas

## 6. Sub-row
![agora](screens/sub-row.jpg)

- **Fica:** linha em cima na cor do acento, que esvanece nas pontas; chevron num disco leve, da mesma cor; períodos num afundado.
- **Comporta-se:** um período com mais datas abre uma segunda linha, com o chevron por baixo da tecla escolhida (AT-255).
- **Peças:** `SubRowView`, `TsTimeline`, `TsIconButton`.
- **Código:** `4_Components/Nav/`, `4_Components/Timeline/`
- **Editor:** 1.2.5 Componentes
- **Dados:** períodos do domínio Tempo
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `TimelineGalleryTests`

![looks](screens/sub-row-looks.jpg)

### Notas

## 7. Avisos do sistema
![agora](screens/alertas.jpg)

- **Fica:** placa sólida no tom contrário ao modo; a cor do estado só no disco e no halo de baixo (AT-268). Nunca dourado.
- **Comporta-se:** entra por baixo da pesquisa. Só fechar, uma ação ou duas ações.
- **Peças:** `TsNotice`, `TsStatusDot`.
- **Código:** `4_Components/`
- **Editor:** 1.2.5 Componentes
- **Dados:** textos dos avisos da app
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `SystemNoticeDockSceneTests`

![looks](screens/alertas-looks.jpg)

### Notas
> PERGUNTA: o aviso final só mostra um «OK». Na V12, com duas ações, «Try again» era verde e «Download» preto. Recomendo a mesma face neutra nos dois, para a cor ficar só no estado.

## 8. Controlos
![agora](screens/controlos.jpg)

- **Fica:** segmentado e deslizador dentro de um poço afundado; trilho do deslizador sempre visível; interruptor com o acento quando ligado (AT-249). Print da V12.
- **Comporta-se:** no segmentado, a escolha é uma peça levantada no Premium e a face do acento com ✓ no Playful. Palavra que não cabe passa a lista de linhas.
- **Peças:** `TsSegmented`, `TsSwitch`, `TsSlider`, `TsButton`, `TsChip`, `TsListRow`.
- **Código:** `3_Elements/`
- **Editor:** 1.2.4 Elementos
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks; `KitV12GalleryTests`, `ButtonStatesSceneTests`

![looks](screens/controlos-looks.jpg)

### Notas

## 9. CTA e Guia aceso
![agora](screens/cta.jpg)

- **Fica:** print da V11, com o Azu antigo. Premium = aro dourado com brilho quente e curto. Playful = linha à mão forte com brilho dourado e os três riscos, sem aro (AT-247).
- **Comporta-se:** CTA + Selecionado = face do acento com a luz do CTA. O texto a dourado no claro usa a tinta `#7A5A1E`, para se ler.
- **Peças:** `TsAvatarButton`, `TsButton`, `TsHalo`, `TsNavBar`.
- **Código:** `3_Elements/`, `2_Lines/`
- **Editor:** 1.2.3 · 1.2.4
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks; `ButtonStatesSceneTests`, `GuideV11GalleryTests`

![looks](screens/cta-looks.jpg)

### Notas

## 10. Painel do Guia
![agora](screens/guia.jpg)

- **Fica:** print da V11, com o Azu antigo. Chão em nuvem suave, branco para dourado, a mexer devagar; sem grão, sem fitas, sem linhas; um cometa corre no bordo (AT-245/247).
- **Comporta-se:** em repouso mostra o convite, «TRY ASKING», perguntas e o campo. Com Reduzir movimento, a nuvem e o cometa param.
- **Peças:** `TsSurface` no tom CTA, `TsLight`, `TsComet`, `TsAvatarButton`, `TsField`.
- **Código:** `1_Surfaces/Light/`, `Ui/Effects/Comet/`
- **Editor:** 1.2.5 › Painel do Guia
- **Dados:** perguntas do lugar
- **Prova:** print ao lado deste nos 4 looks; `LivePanelViewTests`, `GuideV11GalleryTests`

![looks](screens/guia-looks.jpg)

### Notas

## 11. Conversa com o Guia
![agora](screens/conversa.jpg)

- **Fica:** print da V11, com o Azu antigo. Mensagens lisas, sem contorno: a do visitante no acento, a do Azu um tom ao lado; a frase a ser lida acesa a dourado (DC-288, AT-247).
- **Comporta-se:** a cabeça diz «Answering you…» com pausa; uma pergunta já feita não volta como sugestão (DC-313).
- **Peças:** `TsBubble`, `TsReadAlong`, `TsChip`, `TsField`.
- **Código:** `4_Components/Talk/`, `3_Elements/Type/`
- **Editor:** 1.2.5 · 7.1
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks; `GuideV11GalleryTests`

![looks](screens/conversa-looks.jpg)

### Notas

## 12. Cartões de escolha
![agora](screens/escolhas.jpg)

- **Fica:** print da V12, com o Azu antigo. Cartão escolhido = contorno no acento e ✓ no canto; o resto fica neutro. Um só botão cheio, em baixo.
- **Comporta-se:** tocar escolhe sem sair do ecrã; «Let's go» avança.
- **Peças:** `TsChoice`, `TsSegmented`, `TsButton`, `TsDots`.
- **Código:** `4_Components/Talk/`
- **Editor:** 1.2.5
- **Dados:** `VisitorProfile`
- **Prova:** print ao lado deste nos 4 looks; `KitV12GalleryTests`

![looks](screens/escolhas-looks.jpg)

### Notas

## 13. Mini do Guia
![agora](screens/mini.jpg)

- **Fica:** vidro no tom CTA, com contorno dourado; cara do Azu, o que está a mostrar e um botão.
- **Comporta-se:** ⌃ abre a conversa. O que o Mini diz e quando aparece é do domínio Guia.
- **Peças:** `TsMini`, `TsAvatarButton`.
- **Código:** `4_Components/Mini/`
- **Editor:** 1.2.5 Componentes
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `MiniSceneTests`

![looks](screens/mini-looks.jpg)

### Notas

## 14. Transferências
![agora](screens/transferencias.jpg)

- **Fica:** print da V12. Uma placa com nome, tamanho, estado e uma ação; progresso dentro de um poço.
- **Comporta-se:** a mesma placa muda de estado: por transferir, à espera de Wi-Fi, a transferir, em pausa, pronta.
- **Peças:** `TsSurface`, `TsProgress`, `TsButton`.
- **Código:** `3_Elements/Messages/`
- **Editor:** 1.2.4 · 1.2.5
- **Dados:** pacote da visita
- **Prova:** print ao lado deste nos 4 looks; `PackPanelSceneTests`

![looks](screens/transferencias-looks.jpg)

### Notas

## 15. Balão do On tap (Playful)
![agora](screens/balao.jpg)

- **Fica:** print da V12; as cores dos quatro botões passam às dos grupos (AT-269). O balão guarda a cor da categoria; nome numa fita; fitas dos botões claras no claro e escuras no escuro; tudo com linha à mão (AT-250/251).
- **Comporta-se:** só o aspeto é decidido aqui. Que botões aparecem, e por que ordem, é do domínio On tap.
- **Peças:** `FullBalloonView`, `novo:TsPointer`.
- **Código:** `4_Components/Balloon/`
- **Editor:** 1.2.5 › Balão
- **Dados:** cor da categoria do lugar
- **Prova:** print ao lado deste nos 2 looks Playful; `FullBalloonSceneTests`

![looks](screens/balao-looks.jpg)

### Notas

## 16. Peças pequenas
![agora](screens/pecas.jpg)

- **Fica:** print da V12, com o Azu antigo. 1 balão pequeno · 2 seta de bordo para um lugar fora do ecrã · 3 ícones Animate · 4 texto que abre («Read the whole story») · 5 arco da mão que ensina o gesto · 6 moldura de «é aqui» · 7 Mini do Guia (o atual é o §13).
- **Comporta-se:** a seta de bordo é dourada porque indica caminho. A moldura é dourada quando é o Guia a mostrar; quando é o visitante que toca, usa a cor do ponto (MD-667).
- **Peças:** `EdgeIndicatorView`, `TsAnimatedIcon`, `TsOpenRow`, `TsDemoArc`, `TsShowFrame`, `TsMini`.
- **Código:** `4_Components/`, `3_Elements/Icons/`
- **Editor:** 1.2.5 Componentes
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks; `KitV12GalleryTests`, `ShowFrameSceneTests`

![looks](screens/pecas-looks.jpg)

### Notas

**Auditoria 29 Dez (`TestEvidence/review_29dez/audit_real_vs_kit.md`):** (1) vidro de `TsVolume` fora de `VolumeRule.Seen` → no ecrã sai a metade do token → U-KIT-GLASS-SEEN; o remendo do papel Premium opaco da R8 é revisto aí. (2) `--ts-topbar-over-media` escuro nos 4 looks sem decisão dele → U-KIT-TOPBAR-E. (3) Peso do texto sem limite pelo tamanho → U-KIT-TYPE-WEIGHT. (4) Provas: só páginas de demo, 18 caminhos de print → U-TOOLS-REALPRINT.

**U-KIT-GLASS-SEEN plano aceite (29 Dez):** opção B: o painel da UI mistura como o navegador (`PanelSettings.forceGammaRendering`), um só predicado `UiBlend` em vez de 5 leituras do espaço de cor; validado por um teste rápido (alfa visto, tempo de frame, fotos e gravura ±3, painéis no mundo), senão opção A (corrigir no `TsVolume`, papel e vidro em USS passam para faces do `TsVolume`). Um só caminho de print a 1x (`ScreenPrint`, `kit_lint` §23). Teste `GlassSeenSceneTests` mede o alfa visto na app real. Folha do papel: opaco | 0,97 | dc-13, para ele escolher. Custo no aparelho fica por verificar até à sessão no tablet. Plano: `TestEvidence/rounds/U-KIT-GLASS-SEEN/plan.md`.

**Validação final do Kit (29 Dez, `validation/validation.md`, página https://claude.ai/artifact/Bxsx22dvnDo3timXB3SDAa):** 64 decisões: 21 ✅ · 10 ❌ · 19 ⚠ (sem print real) · 14 ❓ (valores herdados que ele nunca decidiu). Rondas novas propostas: U-KIT-NAVBAR-SHAPE, U-KIT-HELPERS-FIX, caixa branca da doca, U-KIT-DOCS-SYNC, U-KIT-REALPRINT-1 (prints reais a 1x depois da GLASS-SEEN). À espera das respostas dele.
