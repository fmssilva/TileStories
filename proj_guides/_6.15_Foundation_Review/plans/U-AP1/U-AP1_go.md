# U-AP1 · O caminho da app (the app-wide path history) · L · U-AP1a engine + U-AP1b skin
Owner: **AppShell** (`RouterRule`). Clients: Card, Media and Guide in this block; Stories and Games call `Visit` in their own blocks when they have pages.
Two worker rounds:
- **U-AP1a, the engine (Opus):** it reshapes the router state every screen shares and wires four domains through one port.
- **U-AP1b, the skin (Opus):** the head's path, the list, ‹ in ⌄'s place, the words and the Editor row; prints and PlayMode.
U-AP1b starts only after U-AP1a is committed.

Read it whole first. Then read:
- `decisions/navbar.md` NB-60..84 (the lines below, whole) and the two dev lines;
- `decisions/media.md` MD-546..554 (this block's readings, lead 13 Dec);
- `../U-MD/_ledger.md` (the pieces that already exist).

Worker rules: `__AI_worker.md`. Skills at STEP 1:
- U-AP1a: `unity-test-run`, `round-close`.
- U-AP1b: also `visual-check`, `unity-playmode-fixture`, `editor-rows`.

**ctx** (never bare, never raise a cap):
- `python tools/ctx.py AppShell --focus Runtime/Rules/Router Runtime/Router Runtime/Words Tests/EditMode`
- `python tools/ctx.py Services --focus Runtime/Ui/Screens Runtime/Ui/Show`
- `python tools/ctx.py Card --focus Runtime/Sheet/Screen Runtime/Elements Runtime/Rules/Navigation`
- `python tools/ctx.py Media --focus Runtime/Service`
- `python tools/ctx.py Guide --focus Runtime/Tour`

**Runs after** U-MD6a (de608b7: `MediaService.Followed`, `MediaItemState`). **Runs before** U-MD6b (the item page's head takes the path from here).
`Card/Runtime/Audio/Screen/CardMiniFace.cs` is being edited in the working tree by another owner: never touch it.

## Goal
One path for the whole app, owned by the router:
- **What a line is.** One line = one page (NB-61). State is never a line (NB-62).
- **Visit.** The page's owner calls `IScreenRouter.Visit`. A page already in the path is returned to: the loop is erased (MD-516). The path holds 20 lines, with the root pinned.
- **‹ / Back.** One line back (NB-69). The page's owner gets `PageReturned(address, state)` and shows its page as it was, paused (NB-63).
- **✕.** It empties the path and returns to the base the path started at (NB-71/80).
- **The head (U-AP1b).** Off the bases it always shows «<base> › <place> › … › <previous>» (NB-79/81). The list opens from a tap on the path or a long press on ‹ (NB-70, MD-540/541).
- **Merges.**
  - `TakeoverView._returnTo` merges into the router (NB-73).
  - The system Back has one owner.
  - Media's links reach the router through `MediaService.Followed` (U-MD6a's seam).

**Done =**
- **U-AP1a:** the EditMode fixtures below are green in the copied XML (path, port, Media return, crumb fit). The Lab-script router tests give the same answers. One planted break was seen red. Every PlayMode neighbour is green. No print: nothing changes on screen except ✕ from Explore (NB-71).
- **U-AP1b:** the visual walk (phone portrait, Premium light) is all yes. The Editor row is printed on the dark skin. The PlayMode path tests and the list tests are green.

## Decisions (verbatim; tick each in the plan: applied / later block / [!])
**navbar.md (AP1 + AP1b):**
- [ ] NB-60 · Histórico do caminho = da APP inteira, não da Média: um só dono (AppShell, junta-se ao `RouterRule.History`), o caminho D (MD-539/544) e «Your path history» (MD-540) servem todas as páginas (cartão, Média, Stories, Jogos, Explorar…); a raiz a decidir no estudo AP1 (ex.: a 1.ª página aberta a partir do On tap de um POI, ou Explorar) · Dev 12 dez ✅ · fonte: comentário ao U-MD6a · dono: AppShell
- [ ] NB-61 · Uma linha do histórico = uma PÁGINA (cabeça própria com título e ‹, substitui a anterior): cartão de um lugar, galeria, página do item, Compose, página de bloco/termo/visualizador, história, jogo, álbum, Cidade de hoje, cartão de outro lugar; nunca o lugar, o item ou o link em si; ex.: a mesma imagem → Animate → Compose → na parede = 2 linhas (item + Compose) · rec. · AP1 §1 (pergunta dele) · dono: AppShell
- [ ] NB-62 · Estado, nunca linha: Animate (MD-114), Ecrã ‖ Parede (MD-226), Full, ponto, Partes, Tour 3D, as secções do cartão (barra, abas da doca e os botões About · Media · Stories · Games do On tap); sobreposições, nunca linha: painel do Guia (Ask Azu), Minis, Definições, estado RA, avisos, menus, a própria lista · ⚠ afina MD-517 («páginas da doca» = o que se abre de uma secção): precisa do OK dele · rec. · AP1 §1
- [ ] NB-63 · Estado guardado por linha e devolvido: secção, scroll, degrau, filtro e colunas da galeria, ponto, degrau do painel, see-through, Animate e qual, capítulo/tempo, órbita/zoom/parte do 3D, rumo e sala do 360, rascunho do Compose, capítulo da história; volta em pausa (a reprodução nunca recomeça sozinha, MD-506); não volta: Ecrã ‖ Parede (segue o último lugar, `PagePlaceRule.Open`) e o passo da visita guiada (a visita já avançou) · rec. · AP1 §1
- [ ] NB-64 · Bases = os lugares da barra principal (a parede, Explorar, Tu): nunca linha nem caminho; o ecrã RA nunca mostra caminho; ✕ volta à base · rec. · AP1 §2
- [ ] NB-65 · Raiz = A «a 1.ª página aberta a partir de uma base» (do On tap sempre o cartão do lugar, qualquer botão; de Explorar/Tu a linha tocada); no caminho a raiz diz o lugar dessa página (senão o título); B «Explore ›», C «The wall ›», D nome da 1.ª página («Media ›») = analisadas · rec. · AP1 §2
- [ ] NB-66 · Um caminho de cada vez: começa de novo com um marcador tocado na parede, uma linha aberta em Explorar/Tu, ou depois de ✕; mudar de base pela barra guarda o caminho (o cartão espera em Peek/Mini) · afina MD-517 «esvazia ao sair do lugar» · rec. · AP1 §2
- [ ] NB-67 · O Guia a navegar (mostrar, passo da visita, a mão DC-179) continua o caminho: só a página onde aterra é linha, «Azu showed you»; as páginas por onde a mão passa não; ‹ desfaz o mostrar de uma vez · ⚠ toca DC-179/164: precisa do OK dele · rec. · AP1 §2
- [ ] NB-68 · O caminho D aparece na cabeça de qualquer página cujo caminho até ela tem um salto (link, o Guia, cartão de outro lugar) e nas seguintes; só passos-filhos = o subtítulo (MD-281); afina MD-522 («só quando a atual veio por link»); sempre com ≥ 2 linhas e a partir de uma profundidade = analisadas · rec. · AP1 §3
- [ ] NB-69 · ‹ = uma linha atrás (o Back do sistema igual: sobreposições, degrau, linha; `RouterRule.Back`); em qualquer página com uma linha antes; no cartão que não é raiz ‹ toma o lugar de ⌄ (deslizar para baixo continua a minimizar) · ⚠ muda CA-01 nesse caso: precisa do OK dele · rec. · AP1 §3
- [ ] NB-70 · A lista «Your path history» abre-se tocando no caminho ou com toque longo no ‹ (iOS 14, MD-519), em qualquer página com ≥ 2 linhas · rec. · AP1 §3
- [ ] NB-71 · ✕ = esvazia o caminho e volta à base onde começou (a parede com o marcador Selecionado, OT-128; ou Explorar/Tu); muda o `RouterRule.SheetTo` de hoje (com câmara o cartão aberto de Explorar fechava para a parede) · rec. · AP1 §3
- [ ] NB-72 · Um só dono: `RouterRule` (AppShell) — `RouterState.History` passa de ecrãs a linhas {ecrã, endereço, tipo, salto, de onde, estado}; as bases = linhas sem endereço; puras: Visit (ciclo apagado MD-516; 20 linhas, raiz fixa MD-517), Back, Crumb, List; sem `MediaTrailRule` nem segunda lista; B regra em Services e C `MediaTrailRule` promovido = analisadas · rec. · AP1 §4
- [ ] NB-73 · Os donos das páginas chamam a porta `IScreenRouter.Visit(...)` (Services) e recebem `PageReturned(endereço, estado)`: Média (`MediaService.Open/Follow`; mostra ou reabre o nível), Cartão (`PoiCardHost`, `TakeoverView`), Histórias e Jogos; o Guia só marca a aterragem; o `_returnTo` do `TakeoverView` funde-se no router; eventos ligados no AppShell e deduzir do `AskContext.Here` = analisadas · ⚠ limpeza no Cartão: precisa do OK dele · rec. · AP1 §4
- [ ] NB-74 · Endereço da linha = o caminho ShowTarget (DC-211; ids, nunca nomes; nomes pelo `ShowTargetRegistry`, MD-518); páginas sem alvo (Explorar, Tu, álbum) = a chave do ScreenRegistry · rec. · AP1 §4
- [ ] NB-75 · Editor: nada para editar (sem «máximo de linhas»); 1.2.4 › Panel bar (MD-482) ganha «The path (read only)»; 1.2.12 › General rules «the path» passa a referência · proposta de índice · rec. · AP1 Editor
- [ ] NB-76 · Dados: framework = constantes do `RouterRule` (20 linhas, raiz ≤ 30 %); app/parede = nada; visitante = o caminho só em memória na sessão (nunca numa fatia gravada) · rec. · AP1 dados
- [ ] NB-77 · Palavras do caminho e da lista (MD-541: «Your path history · {n} pages», «You are here: {title}», «Previous pages», «Where you started», «Cancel») + «Azu showed you», «Back one page» passam da Média para `AppShell.words.json` · rec. · AP1
- [ ] NB-78 · Linhas de outros domínios que mudam: MD-517 ⚠, MD-521/522, MD-523 (‹ = router.Back; Close não esvazia), MD-539/541/542/543 (dados, palavras, Editor → router), CA-01 ⚠, DC-179/164 ⚠, `TakeoverView._returnTo` ⚠, `RouterRule.SheetTo`, `PageTopBar` (migalha = subtítulo sem salto); mantêm-se MD-516, 518, 539 D, 540, 544 · registo · AP1 §5
- [x] NB-79 · Caminho = R «<base> › <lugar da raiz> › … › <anterior>» (proposta dele + o lugar quando cabe): a base nunca cortada; o lugar inteiro, senão ≤ 30 % (MD-544) se a anterior couber inteira, senão entra no «…» (o meio cede primeiro); a anterior desvanece no fim só se ainda não couber (o desvanecer só quando corta); a atual nunca; H «Home › … › anterior» e A (AP1) = analisadas · substitui o nome da raiz do NB-65 · design: cabeça de página, caminho D · Editor: nada novo (1.2.4 › Panel bar › The path, só leitura) · código: `RouterRule.Crumb` = {base, lugar, saltadas, anterior}, `PageCrumbFitRule` corta lugar › anterior · dados: nada (sessão) · rec. · AP1b
- [x] NB-80 · A base no caminho = a base onde o caminho começou, a mesma do ✕ (NB-71): «Home» (a parede), «Explore», «You»; «Home» sempre (H literal) = analisada (diz Home e o ✕ volta a Explorar) · design: 1.ª palavra · Editor: nada · código: base = 1.ª linha de `RouterState.History` (NB-72) · dados: nada · rec. · AP1b
- [x] NB-81 · O caminho aparece sempre em todas as páginas fora das bases (passos-filhos e cartão raiz incluídos; no cartão raiz só «Home», com ⌄); substitui NB-68 «só depois de um salto»; o subtítulo tipo · data sai da cabeça (rec.: 1.ª linha do painel do item) · ⚠ afina MD-281/MD-486 (Média): precisa do OK dele · design: uma linha sob o título, sempre · Editor: texto de The path «always shown» · código: `PageTopBar` sem subtítulo · dados: nada · rec. · AP1b
- [x] NB-82 · A parede (ecrã RA) chama-se «Home» / «Início» onde é nomeada: aba da barra na forma Tab bar (`main_bar_wall`, hoje «Wall»/«Parede»), rótulo do ✕ «Back to Home», o caminho; «Wall» fica só no Ecrã ‖ Parede (`cw_wall`): sem duas «Wall» com sentidos diferentes na mesma cabeça · ⚠ ecrã RA + barra: precisa do OK dele · design: palavra · Editor: palavras em 1.3.4 Main AR screen · código: chave de palavra (AppShell) · dados: nada · rec. · AP1b
- [x] NB-83 · Medida (telemóvel ao alto, 3 botões, linha 202 pt): da anterior ficam nítidos R = H 82 pt («The royal proce») contra A 58 pt («The royal pr»); «Home» ~38 pt contra a raiz-lugar ~61 pt; R com o lugar a 30 % num caminho longo deixaria 11 pt («The ») → o lugar entra no «…»; «Home» como ícone ⌂ (−22 pt) = analisado, afinação de tablet se preciso · design: prints ap1b_head_* · Editor: nada · código: testes de `PageCrumbFitRule` com estes casos · dados: nada · registo · AP1b
- [x] NB-84 · Linhas que mudam: NB-65 (nome da raiz), NB-68 (sempre), MD-281/486 ⚠, `main_bar_wall` ⚠, `PageTopBar`/`PageCrumbFitRule` (ordem lugar › anterior, base fixa); mantêm-se NB-61..64, 66, 67, 69..78, MD-539 D, MD-544 · design/Editor/código/dados: ver NB-79..82 · registo · AP1b
- Dev 12 dez (noite): AP1 aceite (NB-61..78, incluindo NB-62, 67, 69, 73) exceto a raiz do caminho: proposta dele «Home › … › atual/anterior» com a página RA principal chamada «Home» → AP1b (NB-79+).
- Dev 13 dez: AP1b aceite (NB-79..84), incluindo NB-81 (subtítulo tipo · data → 1.ª linha do painel do item) e NB-82 (parede = «Home»/«Início»).

**media.md (the path lines, the subtitle, the head):**
- Dev 13 dez: NB-81 aceite → o caminho da app aparece sempre fora das bases; o subtítulo tipo · data (MD-281) passa à 1.ª linha do painel do item; MD-486 substituída por NB-79..81.
- [ ] MD-281 · Subtítulo da página do item = tipo · data; nas médias com tempo + a duração («Photo · 1662», «Video · today · 0:55», «Audio · 1580s · 3:11», «3D model · c. 1700», «360° · c. 1700», «Animation · 1662 · 0:20», «Then & now · c. 1750 · today»); o título diz o que se vê; os capítulos ficam na barra do tempo · afina MD-272 · rec. · LY-MD (12 dez)
- [ ] MD-482 · Novo elemento da tab App «Panel bar» (1.2, de TsTopBar): barra de cima ou de baixo de página, painel ou dock; superfícies Gradient (cima 90 → 0 %, baixo 0 → 90 %) · Opaque · Glass; usos: cabeça da página do item (deixa a cápsula, afina MD-58/95/229), topo do cartão DC (TsTopBar «fade» hoje), cabeça do dock e das páginas cheias (Opaque), Full e aba no mundo (baixo Gradient), barra base dos comuns (baixo Opaque + linha); barra de itens e de navegação ficam com a moldura · rec. · MD18
- [ ] MD-486 · Caminho (breadcrumb) na cabeça só quando se chegou por um link: substitui o subtítulo tipo · data (afina MD-281), uma linha, nunca duas; tocar num nível volta a esse nível; ao voltar, o subtítulo volta · rec. · MD18
- [ ] MD-506 · Som: a voz do Guia entra no `PlaybackRule` como mais um leitor: quando o Azu fala, o vídeo/áudio/Read along pausa (pílula «Paused · Azu is talking») e retoma sozinho no fim se foi ele que pausou; escrever a pergunta não pausa; Animate (mudo) continua · ⚠ Guia + Média: precisa do OK dele · rec. · MD19
- [ ] MD-513 · U-MD15 adapta (lista): teto 40 % ecrã e mundo · Mini no lugar da barra de itens/do cartão · `MascotPresence` com lugar no mundo ao lado da peça (U-DC21) · Botão Guia na barra de itens (M 52) · mostrar na parede e no painel · paragens de média no tour · voz do Guia no `PlaybackRule` · oferta e ajuda nunca juntas · rec. · MD19
- [ ] MD-514 · Caminho = A «‹ From <página anterior>» + contador «n ▾» numa linha, o nome corta no fim; a página atual nunca no caminho (o título já a diz); substitui a forma de MD-486 (continua só quando se chegou por um link) e MD-487 (o modo «Left» do `PageCrumbFitRule` não se faz); B «… › This», C trilho cortado à esquerda, D «Media › … › atual» com degradê à direita, E «Media › ⋯ › anterior» (Carbon) = analisadas · rec. · MD19 · → substituída por MD-539 (D, dev 12 dez noite)
- [ ] MD-515 · Tocar no caminho abre «Your path · n» por baixo da cabeça (precedente: menu de histórico do Back no iOS): List row com miniatura, nome em 2 linhas, tipo · de onde; mais recente em cima, «You're here» marcada; tocar numa linha volta lá; ‹ da cabeça = 1 passo; ✕ = volta ao início · rec. · MD19 · → em parte substituída por MD-540 (a forma da lista)
- [ ] MD-516 · Página que já está no histórico e volta = c) regressar a ela: o ciclo apaga-se, a página volta como estava (ponto, scroll, tempo); nunca 2.ª cópia (a), nunca deixar a lista como estava (b) (Android `popUpTo` em fluxos circulares) · rec. · MD19
- [ ] MD-517 · O que entra: uma linha por página (galeria, página do item, páginas da doca, cartão de outro POI); capítulo, ponto, aba e scroll = estado da linha; 20 linhas, o início fixo (a 21.ª tira a mais antiga depois do início); esvazia com ✕ ou ao sair do lugar; não se guarda entre visitas; as camadas continuam no máx. 4 (MD-101): o link substitui a página e a lista lembra-a (afina MD-114/136) · código `MediaPathRule` novo (puro) no `MediaService` · rec. · MD19
- [ ] MD-518 · Nomes longos: no caminho cortam no fim com «…» (uma linha, nunca duas); na lista inteiros em 2 linhas; sem campo novo «nome curto» · rec. · MD19
- [ ] MD-519 · Pesquisa MD19 (registo): NN/g Breadcrumbs (lugar, não histórico; trilhos de sessão longos e repetidos; telemóvel só os últimos níveis), Carbon Breadcrumb (overflow + 1 no pequeno), Baymard (hierarquia + «Back to results»), Android back stack e circular navigation (`popUpTo`, `launchSingleTop`), iOS 14 menu do Back (Sarunw), LogRocket; não abertas: Apple HIG Navigation bars, Material 3 Understanding navigation (404), NN/g back button (404) · registo · MD19
- [ ] MD-521 · O caminho chama-se `MediaTrailRule` (não `MediaPathRule`: esse nome já é dos ficheiros de média em Services, com o `MediaKind`); um nome por significado · líder Média (MD-517) · U-MD6a
- [ ] MD-522 · `MediaTrailRule`: uma linha por página {caminho, tipo (galeria · item · página da doca · cartão), estado (capítulo, ponto, aba, scroll), veio por link}; o início fixo; visitar uma página que já lá está apaga o ciclo e devolve o estado dela; 20 linhas, a 21.ª tira a mais antiga depois do início; ‹ = uma linha; ✕ ou sair do lugar esvazia; nunca guardado; `Crumb` = só quando a atual veio por link: (raiz = o início, quantas saltadas, a anterior), a atual nunca (MD-514 D); `List` = mais recente primeiro com «You're here» (dados do MD-515; o desenho é do MD20); os nomes leem-se pelo caminho, nunca guardados (MD-518) · líder Média · U-MD6a
- [ ] MD-523 · `MediaService.Follow(path)`: um link substitui o nível de cima (a pilha nunca cresce por um link, MD-517 com MD-114) e o caminho visita-o; um link para um lugar (`poi:` só) fecha a pilha (MD-101); um alvo que o `Nearest` dá em falta abre o nível do item em estado `MediaMissing {alvo, o mais próximo, de onde}` (motor do MD-488); regista `AppMetrics.Log("link", "open" | "missing", de → para)` (primeiro emissor do MD-428); ‹ com 2 ou mais linhas = um passo do caminho, senão o Back de hoje; `Close` esvazia o caminho · líder Média · U-MD6a
- [ ] MD-539 · Caminho = D (decisão dele): «<início do caminho> › … › <página anterior>», uma linha, desvanece à direita (`FadeEdgeRule` Mask End, 36 pt; sem «…» de corte); a atual nunca; «…» só quando há páginas saltadas (2 páginas = «início › anterior»; a anterior = o início → só o início); a linha inteira = um alvo (44 pt de altura) que abre a lista; raiz e anterior tocáveis à parte = variação D3 analisada (3 alvos numa linha de 13 pt); dados = `MediaTrailRule.Crumb` (MD-522); o `PageCrumbFitRule` dá as larguras (o meio já é «…»), o fim desvanece · substitui MD-514 A · Dev 12 dez (noite) · MD20 (comentário 3)
- [ ] MD-540 · «Your path history» (comentário 4) = A «a cabeça desce»: a cabeça (✕ · título · caminho · botões) fica no sítio e é o título do painel, que cresce para baixo dela numa só superfície opaca (Panel bar Top → Opaque, MD-482; Panel solid); por ordem: «Your path history · n pages» · 1.ª linha à parte = List row Selecionado com acento à esquerda «You are here: <título>» (sem chevron, não tocável) · título de secção «Previous pages» · List rows (miniatura, nome em 2 linhas, tipo · de onde; o início marcado «Where you started») · Cancel (Button Secondary, largura toda) fixo em baixo; véu por cima do resto, tocar fora = Cancel; muitas páginas: só a lista rola (o «You are here» e o Cancel ficam), fim desvanece, o painel pára 96 pt antes do fundo para o véu se ver; entra a crescer da cabeça (efeito panel-enter do estilo; Reduzir movimento = esvair) · substitui a forma de MD-515 · B painel solto por baixo da cabeça (repete o título, duas superfícies) e C folha de baixo (polegar, mas longe do caminho que se tocou) = analisadas · Dev 12 dez (noite) · MD20 (comentário 4)
- [ ] MD-541 · Unity da lista: `CardMenuOverlay` (véu + painel, tocar no véu fecha) é o precedente: a lista do caminho = o mesmo padrão com `TsList`/`TsListRow` (chosen) + `TsButton` Secondary; nenhum componente novo; texto «Your path history · {n} pages», «You are here: {title}», «Previous pages», «Where you started», «Cancel» = palavras novas da Média (8.x) · rec. · MD20
- [ ] MD-542 · Editor MD20: nada novo; 7.1 › The guide's panel › Show while talking (ajuda) ganha «‹ folds it into the Guide button»; 1.2.4 › Mini player (ajuda) ganha as saídas (⌃ abre · ‹ dobra · ✕ pára) para os três Minis; 1.2.12 › General rules (só leitura) «the path» passa à forma D e à lista · rec. · MD20
- [ ] MD-543 · Dados MD20: nada novo na framework/app/parede; o caminho = visitante só durante a visita (`MediaTrailRule`, MD-522); dobrar o Mini = estado da sessão (não se guarda) · rec. · MD20
- [ ] MD-544 · Afinação da D (proposta ao lado da decisão dele, MD-539): a raiz cede primeiro: no máx. 30 % da linha com o seu próprio desvanecer, «…», e a anterior com o resto (desvanece no fim só se ainda não couber); no telemóvel com 3 botões na cabeça a D pura deixa a anterior em «The…» (print md20_crumb_d); ordem de corte = raiz › anterior (o `PageCrumbFitRule` já corta por ordem) · rec. · MD20
- [x] MD-545 · O estado da página do item guarda também `PanelScroll` e `At` (tempo), para a página voltar como estava (MD-516); um link para um ponto que não existe abre o item sem ponto (Coming soon só quando falta o item) · Architect (U-MD6a-Q3) · U-MD6a

**card.md / detail-card.md / ontap.md / layouts.md:**
- [x] CA-01 · Cabeçalho do cartão: X à esquerda (fecha e para o guia; com guia a falar pede confirmação), Ecrã ‖ Parede ao meio, ⌄ à direita (minimiza, guia continua); deslizar para baixo = minimizar · decidido (página) · V1b E, `.clinerules/30` §3.4 (04-05 dez); DEC:138 · —
- [x] DC-96 · Linha de cima do cartão (✕ · ecrã|parede · ⌄): faixa de proteção do topo do painel até logo à base dos botões, sem margem extra; de ~50 % opaca em cima a 0 % em baixo; o agente afina para a mais leve e minimalista (a do r02 está de mais: topo todo opaco e desce muito abaixo dos botões) · pedido dele · DC3
- [x] DC-164 · A mão (demo-hand) fica: o Azu navega até ao que quer mostrar como o visitante faria (rola, toca no botão, abre a página), nunca salta de repente; mantém a orientação e ensina a app · pedido dele 10 dez · DC5 · aceite 10 dez
- [x] DC-179 · A mão navega (DC-164): cada mostrar (visita e conversa) chega pelos passos do visitante (barra → rolar → tocar → página abre → barra dourada); ≤ 3 passos, mais = 1.º e último + esmaecer com etiqueta do caminho (~3 s); um toque salta para o fim; substitui DC-159 «mão só para gestos» · rec. · DC5 · OK dele 10 dez
- [x] DC-199 · Conflitos: ordem única visitante › painel aberto › guia a falar › guia a mostrar › oferta › resto; movimento: Reduzir movimento › Calmo/poupança › Estilo; regras novas: pinch do visitante acaba o zoom do guia; a leitura acende o texto à vista (bloco, senão legendas; bolha só no chat); o contorno para enquanto o Azu voa; os cantos ganham ao lugar do Azu; o gravador traz o Azu à cabeça do painel; só o toque longo pega no Azu · rec. · DC6 · aceite 10 dez
- [x] DC-213 · Guia IA: `list_targets` (só leitura; o lugar + o que está à vista; ≤ 60) + ação `show {target, says}`; id errado → responde com os nomes que existem; no M15 · rec. · DC7 · aceite 10 dez
- [x] OT-128 · Marcador com On tap aberto fica visível e Selecionado, na cor da categoria (fecha OT-20) · Dev 08 dez («tudo recomendado», 🔔 U-OT12) · MarkerView / OnTapHost · U-OT13
- [x] LY-05 · Linha de cima e barra: AR-07 mantém-se (telemóvel deitado = barra em coluna à direita; tablet = linha e barra centradas à largura `--ts-fmt-bar-max` 560) · Dev V1 ✅ (AR-07) · LY1 §2 · screen/formats.css · aceite Dev 11 dez («seguir as recomendações»)
- [x] LY-09 · Cartão deitado (telemóvel e tablet): folha lateral à direita, altura toda (CA-07), largura `--ts-fmt-side-sheet` (360 / 440); uma só paragem: o cabeçalho ✕ · Ecrã|Wall (Ecrã escolhido) · ⌄; o ⌄ leva ao Mini; sem meio ecrã · rec. · LY1 §4 · screen/formats.css, phone/sheet.js stopTop · aceite Dev 11 dez («seguir as recomendações»)
- [x] LY-13 · Polegares: no telemóvel deitado tudo o que se toca fica à direita (coluna, folha, painel do guia); no tablet os controlos ficam ao centro em baixo (AR-07) e a sessão confirma se chegam com as duas mãos · rec. · LY1 · — · aceite Dev 11 dez («seguir as recomendações»)
- [x] LY-18 · Tablet ao alto e deitado com o cartão aberto: a barra de pesquisa de cima continua visível (não fica vazio nem sem opções) · Dev 09 dez (comentários LY1; «parece bem no geral») · card, ar-screen · aceite Dev 11 dez («seguir as recomendações»)
- [x] LY-19 · Tablet deitado com o cartão aberto: a barra de navegação principal também fica, como num tablet normal, no espaço ao lado do cartão (cartão à direita) · Dev 09 dez (comentários LY1; «parece bem no geral») · navbar, card · aceite Dev 11 dez («seguir as recomendações»)

### How the lines land here
- **Applied in U-AP1a (engine):**
  - NB-60, 61, 62, 63 (state per line; returned paused; Screen‖Wall and the tour step not returned), 64, 66, 67, 69 (Back order: MD-548), 71, 72, 73, 74, 76, 80 (base = line 0);
  - NB-79 `Crumb` data and NB-83 fit cases as a pure rule;
  - MD-516, 517 (20 lines, root pinned; dock pages per NB-62), 523 (‹ = router Back; `Close` no longer empties anything), 543 (session only), 544 (the root yields first), 545 (Media's state per line);
  - DC-179/164 (the hand's pages are not lines: NB-67), DC-199 (the visitor's Back wins over a show);
  - MD-546..551.
- **Applied in U-AP1b (skin):**
  - NB-70, 75, 77, 79 (the look), 81, 82, 83 (prints);
  - MD-518, 539 (D: FadeEdgeRule Mask End 36 pt, one 44 pt target), 540, 541, 542;
  - CA-01 changed by NB-69 (‹ in ⌄'s place off the root; swipe down still minimises);
  - DC-96 (the top line's fade strip stays);
  - OT-128 (✕ to Home leaves the marker Selected: existing, checked by a print);
  - LY-09 (landscape head: same path line; printed later by LY);
  - MD-552, 553.
- **Later blocks:**
  - MD-281 → the item panel's first line (U-MD6b, `MediaItemPanel`; MD-554).
  - MD-482 Panel bar (U-MD6b; the Editor row moves under it, MD-553).
  - MD-511 General rules text (U-MD6b).
  - MD-513 (U-MD15).
  - Stories and Games `Visit` (their blocks).
  - LY-05/13/18/19: tablet and landscape looks (LY rounds).
- **Superseded, never built:**
  - MD-486 (by NB-79..81).
  - MD-514 form A and MD-515 list form (by MD-539/540).
  - MD-521/522 `MediaTrailRule` (by NB-72: the router owns the path).
  - NB-65 root name (by NB-79).
  - NB-68 (by NB-81).

## What exists (read before planning; «existe: <owner>» / «nada encontrado: <searches>»)
| Step | Finding |
|---|---|
| Path lines | **existe:** `RouterState.History` (screen keys to go back to) + loop erase in `RouterRule.Go` (`AppShell/Runtime/Rules/Router/RouterRule.cs`, 169 lines; the Lab's `screen/router.js` is the same). **nada encontrado:** a page line (grep `PathLine\|PageLine\|Visit(` in `Framework`: none; Lab `visit(`: none, the Lab has the study only). |
| Port | **existe:** `IScreenRouter` (View, Stop, Go, SheetTo, Open, Close, IsOpen, Back; `Services/Runtime/Ui/Screens/ScreenRegistries.cs:227`), `ScreenRouter.Current/Use/ResetStaticState`, `AppRouter` (`AppShell/Runtime/Router/AppRouter.cs`, `Changed` event). **nada encontrado:** `Visit`, `PageReturned`, `Keep`, `Crumb` (grep: none). |
| Media | **existe:** in `MediaService` (`Media/Runtime/Service/MediaService.cs`): `event Followed(from, to, missing)` (:89), `Opened`/`Changed`/`Closed`, `State.Page` (`MediaItemState`, MD-545), `Back()` (level pop), `Follow` (:233), `Close` (:280); `AppMediaHost.Compose` (`AppShell/Runtime/AppMediaHost.cs`, the one place naming Card and Media). **nada encontrado:** a `Followed` subscriber outside `MediaServiceTests` (:203/231/258); a way to show a level from an address and state (`Return`); a page address for a gallery (MD-549). |
| Card back | **existe:** `TakeoverView._returnTo` (`Card/Runtime/Sheet/Screen/TakeoverView.cs` :75 field, :78 `ReturnsToAPage`, :118 set, :226-236 `GoBack`/`Close`); `CardFullViewOpener.ReturnToThePageOpenNow` (:70, the only `returnTo` giver); `CardShowTargets.Here(PoiCardHost)` (the shown address; `AppShowTargets` :24). **Two Back owners on one key:** `AppScreensHost` :129 (Escape → `Router.Back()`) and `PoiCardHost` :458 (Escape → `Sheet.Back()`). |
| Card open | **existe:** `PoiCardHost.ShowAtHalf/ShowOnTheWall/ShowAt/ShowBlock` (:212/219/526/557); `AppScreensHost.HookCard` → `SheetTo` on `StopChanged` (:138-146). The builder greps `Sheet.Open(` for the one place a place's card opens (the root line's `Visit`). |
| ✕ | **existe:** `PoiCardSheetView.CloseButton`; `CardFlowHeader` (✕ · Screen\|Wall · ⌄; `Card/Runtime/Sheet/Screen/CardFlowHeader.cs`, `Down` = `TsIconButton("down")`); `CardFlowRule.DownShown`; `RouterRule.SheetTo` camera-less branch (closing goes to the last screen or Explore). |
| Guide | **existe:** `GuideActions.ShowPath(target, says, out error)` (`Guide/Runtime/Tour/GuideActions.cs:45`, `GuideShowDirector.Play` with the hand, DC-179). **nada encontrado:** a landing mark. |
| Fit rule | **existe:** `PageCrumbFitRule.Widths(natural[], available, floor[])` (point › section › name; the middle cuts first; `Card/Runtime/Rules/Navigation`) + `PageChromeRuleTests` (Card EditMode); `FadeEdgeRule` (U-MD2a, Mask End 36 pt). |
| Head | **existe:** `PageTopBar` (`Card/Runtime/Elements/PageTopBar.cs`: back 44 pt + one-line crumb, `SetBackName`, parts Point/Section/Name, `SectionTapped`); `TsTopBar` (Services; fade · glass · over-media). **nada encontrado:** a subtitle in `PageTopBar` (grep `ubtitle`: none: nothing to drop); a Panel bar (grep `Panel bar\|PanelBar` in Assets: none; MD-482 → U-MD6b). |
| List | **existe:** `CardMenuOverlay` (`Card/Runtime/Navigation/Screen`, veil + panel: MD-541's precedent), `TsList` + `TsListRow` (`Services/Runtime/Ui/Components/Lists`), `TsButton` Secondary (`.../Buttons`). |
| Words | **existe:** in `AppShell.words.json`: `main_bar_wall` (:959, «Wall»/«Parede»), `main_bar_you` (:518), `explore_title` (:161, «Explore»), `explore_wall` (:182, «Back to the wall»). «Back to the wall» also in `soon_back` (Card :1896), `wt_back` (Guide :3296), `st_back` (Stories :538). `card_where_wall` (Card, Screen‖Wall: stays «Wall») and `close` (Card :217, the ✕'s name «Close»). **nada encontrado:** the NB-77 words (grep `path history\|Where you started\|Azu showed you\|Back one page`: none in `*.json`). |
| Editor | **existe:** 1.2.4 Components (`EditorIndex.json:2300`, one list row); 4.6 «Back · Breadcrumb · Top bar · Page chrome» (:12321). **nada encontrado:** «Panel bar», «The path» (grep: none). |
| Data | **existe:** `RouterState` («Nothing of it is saved»); `AppFlowRule` resets on a relaunch (`Go(..., reset: true)`); `StaticStateGuardTests`. Visit log = Feedback's (SU-06): nothing logged here. |

## The engine's shapes (U-AP1a)
```csharp
// AppShell/Runtime/Rules/Router/RouterRule.cs (pure; the Lab names in comments)
public sealed class PathLine { public string Screen = "", Address = "", Kind = "", Jump = "", From = ""; public object State; }
public sealed class RouterState {
    public string View = "", Stop = RouterRule.Closed;
    public List<string> Screens = new List<string>();     // today's History, renamed: the screens to go back to (MD-547)
    public List<PathLine> History = new List<PathLine>();  // the path: [0] = the start base (no address), then pages; last = shown now
    public List<string> Overlays = new List<string>();
    public int GuideAt = -1;                               // a show runs: lines above this index collapse to its landing (MD-551)
}
public const int MaxLines = 20; public const float RootShare = 0.30f;   // NB-76: framework constants, no Editor value
public const string Link = "link", Guide = "guide", PlaceJump = "place";  // PathLine.Jump ("" = a child step)
List<RouterChange> Visit(RouterState s, string address, string kind, string jump, bool start, object state);
void Keep(RouterState s, string address, object state);        // the owner's state at rest, kept on that line
PathLine BackLine(RouterState s, List<RouterChange> changes);    // inside Back; returns the line now shown
List<RouterChange> ReturnTo(RouterState s, string address);    // a list row: truncate to it
List<RouterChange> ClosePath(RouterState s, bool wallPictureOn, ScreenRegistry screens);   // ✕ (NB-71)
PathCrumb Crumb(RouterState s);   // {BaseScreen, Root (address), Skipped (int), Previous (address or ""), Pages}; null on a base
IReadOnlyList<PathLine> List(RouterState s);   // newest first; the start base excluded
void BeginGuide(RouterState s); void EndGuide(RouterState s);
```
- **Port** (`IScreenRouter`, Services):
  - `void Visit(string address, string kind, string jump = "", bool start = false, object state = null)`
  - `void Keep(string address, object state)`
  - `bool ReturnTo(string address)`
  - `void ClosePath()`
  - `PathCrumbNames Crumb()`
  - `IReadOnlyList<PathRow> List()`
  - `void BeginGuide()`, `void EndGuide()`
  - `event Action<string, object> PageReturned`
  - `PathCrumbNames` and `PathRow` are small Services structs holding names, resolved by `AppRouter` through a `Func<string, string> NameOf` set by `AppShowTargets`. The rule: `ShowTargetRegistry.Resolve(address)` last node's `Name`; a screen key → its words (MD-518, NB-74).
- **Rules (NB/MD in brackets):**
  - **Visit** [MD-516/517, NB-66]:
    - `start` (or an empty path) → `[base(View: Main/Explore/You, else Main), page]`.
    - An address already a line → truncate to it (its `State` = the new one if given).
    - The same address as the last line → no change.
    - Else append `{Screen = View, From = last.Address, Jump}`.
    - Pages > 20 → remove index 2 (the root pinned).
    - Changes `Kind = "page"`.
  - **Back** (MD-548): overlays → one line (≥ 2 pages; raises `PageReturned(previous)`, `View = previous.Screen`, stop unchanged) → the root card's sheet (= `ClosePath`) → `Screens` (today).
  - **ClosePath:** empty `History`, `Stop = Closed`, `View = line 0's Screen`. Line 0 = Main without the wall picture → today's fallback (last screen, else Explore).
  - **Go by the bar:** never touches `History` (NB-66). `Go(reset: true)` clears both (a relaunch, Start).
  - **SheetTo(Closed):** no longer decides the screen when a path is open; `ClosePath` does.
  - **Guide** (MD-551): `GuideActions.ShowPath` wraps the show in `BeginGuide/EndGuide`. Visits in between replace the lines above `GuideAt` (only the landing stays, `Jump = guide`). A show inside the same page adds no line. ‹ pops the landing at once (NB-67).
- **`PageCrumbFitRule.Path(base, place, previous, ellipsis, separator, available, hasSkipped)`** (Card, pure, beside `Widths`) [NB-79/83, MD-544]:
  - It returns {base (never cut), place (whole · ≤ 30 % cut · 0 = joins «…»), previous (whole · cut with fade), ellipsis shown}.
  - The order: all whole → else place ≤ `RootShare` if the previous then fits whole → else the place joins «…» and the previous takes the rest (fades only when cut).
  - The current page is never in it.
- **Media wiring** (AppShell `AppMediaHost`, the one place naming both; Media stays below AppShell):
  - `Opened`/level change → `Visit(address, kind)`, where the address is per MD-549 and the kind is `gallery` or `item`.
  - `Followed(from, to, missing)` → `Visit(to, "item"|"card", "link")`.
  - `Changed` at rest → `Keep(address, copy of State.Page)`.
  - `PageReturned(media address, state)` → `MediaService.Return(address, state)`. **New in Media:** it shows or reopens that level with that `MediaItemState`, paused (MD-506, NB-63), and raises no `Followed`.
  - `MediaService.Close` empties nothing (MD-523 by NB-78).
- **Card wiring:**
  - The root line: `Visit("poi:<id>", "card", jump, start)`. `start` = opened by a base's own control: a wall marker, an Explore or You row. A link → `link`; another place's card from a page → `place`.
  - `Keep("poi:<id>", CardPageState {Section, Scroll})` when the card leaves (before it opens another page). `PageReturned` → that section and scroll (NB-62/63; the stop and Screen‖Wall are not returned).
  - `TakeoverView`:
    - `Open` → `Visit(<block path or block/m:n>, "block"|"viewer"|"term")`;
    - `GoBack` → `ScreenRouter.Current.Back()`;
    - `_returnTo`, `ReturnsToAPage` and `ReturnToThePageOpenNow` go: their job is `PageReturned` for the full view's address;
    - no router (dev scenes, tests without AppShell) → `GoBack` closes as today with no return.
  - One system Back: `PoiCardHost`'s Escape → `Router.Back()` when a router is there (else `Sheet.Back()` as today); `AppScreensHost` keeps its call. Never two on one key.

## Data examples (memory only; never in a slice)
```text
marker «Ribeira Palace» tapped → [main | poi:ribeira card]                         crumb: Home (root card: «Home», ⌄)
→ gallery → item → link to Terreiro's 360 →
[main | poi:ribeira card | poi:ribeira/s:media gallery | poi:ribeira/m:rp-1662 item | poi:terreiro/m:pano-1 item(link, from poi:ribeira/m:rp-1662)]
                                                                                   crumb: Home › Ribeira Palace › … › The royal procession
‹ → PageReturned("poi:ribeira/m:rp-1662", MediaItemState{Point:"p:kingsbox", PanelStop:"half", At:21.0}) → paused at 0:21
✕ → [] ; View main, Stop closed, the marker Selected (OT-128)
Explore row «Tile workshop» → [explore | poi:workshop card] ; ✕ → Explore (NB-71: was the wall with the camera)
Azu shows poi:ribeira/b:history while on the gallery → one line «Azu showed you» (jump guide); ‹ → the gallery
```

## Steps
**U-AP1a (engine)**
1. **RouterRule:** rename `History` → `Screens` (every reader; the Lab-script tests read `Screens` with the same expected values). Add `PathLine`, `History`, the constants and the pure functions + `AppShellPathTests`.
   - **Planted break:** `Visit` appends a returning page instead of truncating → the loop case is red; restore.
2. **Port + AppRouter:** the new members; `PageReturned` raised after `Back`/`ReturnTo`; `NameOf`; `ScreenRouter.ResetStaticState` unchanged.
3. **ClosePath and ✕:** `PoiCardSheetView.CloseButton` → `ClosePath()` when a router is there. Update only the test cases that assert «a card opened from Explore with the camera closes to the wall», each citing NB-71 in its message; any other case that changes = stop.
4. **Media:** `MediaService.Return` + `MediaServiceTests` cases (old cases unchanged); `AppMediaHost` wiring + the address rule (MD-549).
5. **Card:** the root `Visit` + `Keep` + return; the `TakeoverView` merge; one system Back.
6. **Guide:** `BeginGuide/EndGuide` around `ShowPath` (the director's `Play` too; End on finish or interrupt, DC-199).
7. **`PageCrumbFitRule.Path`** + the NB-83 fixtures.
8. The feature filter; copy the XML.

**U-AP1b (skin, after U-AP1a committed)**
1. **`PageTopBar`:**
   - the old crumb is replaced by the path line (NB-81: always off the bases; the root card = «Home» only), drawn with `PageCrumbFitRule.Path` + `FadeEdgeRule`;
   - one 44 pt target opens the list (MD-539); a long press on ‹ opens the list when there are ≥ 2 lines (NB-70);
   - `SectionTapped` goes (the sections are state, NB-62), after a grep shows that nothing else reads it;
   - the old `Widths` and its cases go with it (NB-84).
2. **Card head** (`CardFlowHeader` + `CardFlowRule`): the root card keeps ⌄; a non-root card shows ‹ in ⌄'s place (NB-69); swipe down still minimises (the sheet's own drag, unchanged). The ✕ name = `path_close_<base>` (MD-552).
3. **The list** (MD-540/541): the `CardMenuOverlay` pattern (veil + panel) with `TsList`/`TsListRow` and `TsButton` Secondary «Cancel» fixed at the bottom:
   - the title «Your path history · {n} pages»;
   - «You are here: {title}» as the Selected row;
   - «Previous pages», then rows newest first (thumbnail, a 2-line name, type · from, «Azu showed you» on a guide line);
   - «Where you started» on the root;
   - a row tap → `ReturnTo`.
   No new component (MD-541). It opens as an overlay, never a line (NB-62).
4. **Words:**
   - Move the NB-77 words into `AppShell.words.json` (owner `ap:path`).
   - `main_bar_wall` becomes «Home»/«Início».
   - Add `path_close_home|explore|you`.
   - The four «Back to the wall» words become «Back to Home»/«Voltar ao Início» at their owners (MD-552).
   - `card_where_wall` is not touched (NB-82).
5. **Editor:** the read-only row «The path» at 1.2.4 (MD-553); `render_index.py`.
6. The walk, then the tests.

## Visual walk (U-AP1b; `visual-check`; phone portrait, Premium light, EN; one PT print for word length)
Looks decided: phone portrait Premium light only (AP1b prints `ap1b_head_R_*`; MD20 list prints). Playful, dark, tablet, landscape (LY-09) and PT come from the LY rounds: not printed here, never blocking.
1. Root card: title, then the path line «Home» alone, ⌄ at the right; the top fade strip as before (DC-96). Compare `ap1b_head_R_root`. [yes/no]
2. A child step (card → gallery): «Home › Ribeira Palace». Compare `ap1b_head_R_child`. [yes/no]
3. A long path after a link: «Home › … › The royal proce…»; Home never cut; the previous fades only at its end; the current never. Compare `ap1b_head_R_link` and the NB-83 widths. [yes/no]
4. A guide landing: the head as 3; the list row reads «Azu showed you». Compare `ap1b_head_R_guide`. [yes/no]
5. From Explore: «Explore › …»; ✕ returns to Explore. Compare `ap1b_head_R_explore`. [yes/no]
6. A non-root place card: ‹ where ⌄ was; swipe down still minimises (two prints). [yes/no]
7. The list (a tap on the path, and a long press on ‹): Opaque head, title with n, «You are here» Selected, «Previous pages», rows, «Where you started», Cancel fixed at the bottom, the veil. Compare the MD20 list print. [yes/no]
8. The bar's Tab bar form reads «Home»; the ✕'s name is «Back to Home» (from the tooltip or the accessibility name). [yes/no]
9. ✕ to Home: the marker stays Selected (OT-128). [yes/no]
10. PT: «Início › …» fits like the EN line (~42 pt). [yes/no]
11. Editor 1.2.4 «The path» (read only): **dark skin**, at default width and at 620 pt. [yes/no]

An ugly print blocks the commit.

## Tests (feature tier)
- **U-AP1a, EditMode new:** `AppShellPathTests` (AppShell). Its cases:
  - start;
  - append with From;
  - the loop erased;
  - the same address = no change;
  - 21 pages → root pinned, index 2 leaves;
  - Keep;
  - Back = one line + `PageReturned(previous, its state)`;
  - Back on the root = ClosePath;
  - ClosePath to Main/Explore/You and the camera-less fallback;
  - a bar switch keeps the path;
  - a reset clears both lists;
  - the guide collapse (3 Visits → 1 line `guide`; a show in the same page → none);
  - ReturnTo;
  - Crumb (root only · child · long · from Explore · on a base = null);
  - List (newest first, base excluded).
- **More new cases:** `PageChromeRuleTests` + the `Path` cases (all whole; place ≤ 30 %; the place joins «…»; the previous fades; base never cut; the NB-83 numbers: line 202 pt, Home ~38, place ~61, previous R 82 vs A 58, the 11 pt case → joins «…»). `MediaServiceTests` + the `Return` cases (level shown, state set, paused, no `Followed`).
- **Changed (named; same expected values):**
  - `AppShellRouterTests`, `AppShellFlowTests` (`History` → `Screens`);
  - the NB-71 cases only (step 3);
  - the Card tests that passed `returnTo` (grep `returnTo` in `Card/Tests`): they assert the same page returns, now through `PageReturned`.
- **Unchanged, must stay green:** `SheetStopRuleTests`, `CardFlowRuleTests`, `MediaShowTargetsTests`, `ShowNearestTests`, the Guide show tests (grep `GuideShowDirector` in `Guide/Tests`).
- **PlayMode neighbours:** `CardFlowSceneTests` (AppShell PlayMode), `PoiCardNavBarSceneTests`, the takeover/full-view scene tests (grep `Takeover` in `Card/Tests/PlayMode`), `MediaServiceSceneTests`.
- **Guards:**
  - `RulePurityTests` (`RouterRule`, `PageCrumbFitRule` pure);
  - `AssemblyLevelTests` (Card, Media and Guide reach the router only through Services; AppShell names Media only in `AppMediaHost`);
  - `StaticStateGuardTests` (the path is per `AppRouter`, never static);
  - `DomainShapeTests`.
- **U-AP1b:**
  - PlayMode `AppPathSceneTests` (AppShell): the walk's flows on the real head. Root «Home» + ⌄; child; link; ‹ returns paused; ✕ to base; the long press opens the list; a row returns; Cancel closes, with one real test per list button.
  - The `PageTopBar` tests changed for the path.
  - `EditorRowBindingTests` (the new row).
- **Planted break:** U-AP1a step 1; U-AP1b: the path draws the current page → case 1 red. Each seen red once.
- **Run rules:**
  - check each class's namespace on disk; no CORE, no FULL;
  - heavy lock, ≥ 1.5 GB free; restart Unity if it has been up > 12 h;
  - wait on the Editor log's `[TestRun] ended`; copy `TestResults.xml` after each run.

## See first
- `ap1_caminho_app.html`:
  - AP1 §1 (lines vs state: `ap1_lines`), §2 (root, bases: `ap1_root_a..d`), §3 (‹, list, ✕: `ap1_story_child`, `ap1_story_link`, `ap1_story_hist`, `ap1_flow`), §4 (code), §5 (cross-domain);
  - AP1b (`ap1b_page_R/H/A`, `ap1b_head_{R,H,A}_{child,link,guide,explore,root}`, the measure table).
- `md2_media.html` MD20 (the list: `md20_crumb_dfit` and the list prints), MD19 § 4-5 (`md19_crumb_d`, `md19_history`).
- `decisions/card.md` CA-01; `detail-card.md` DC-96, DC-164, DC-179, DC-199, DC-213; `ontap.md` OT-128; `layouts.md` LY-05/09/13/18/19.
- **Code:** every file in «What exists».

## Cross-domain touches (all approved: dev 12 + 13 Dec)
- **Média:**
  - `MediaService.Return` (new);
  - `Close` no longer empties a trail (there is none);
  - the type · date subtitle moves to the item panel's first line (MD-281 → U-MD6b);
  - the NB-77 words leave Media (none were built there).
- **Card:**
  - the `TakeoverView._returnTo` merge;
  - the root `Visit`, `Keep` and return;
  - one system Back;
  - the head: ‹ in ⌄'s place off the root (CA-01 per NB-69); `PageTopBar` path; `PageCrumbFitRule.Path`;
  - `soon_back` words.
- **Guide:** `BeginGuide/EndGuide` around a show (DC-179/164 per NB-67); `wt_back` words.
- **ar-screen / bar:** `main_bar_wall` «Home»/«Início» (NB-82); `explore_wall` words. **Stories:** `st_back` words.

## Out of scope
- **U-MD6b:**
  - the item page and its head (`MediaItemPage`, `MediaItemPanel`);
  - the Panel bar (MD-482) and the row's move under it;
  - MD-281's new place;
  - General rules text (MD-511).
- **Others:**
  - U-MD15: the Guide's Mini exits (MD-531..538).
  - Stories and Games `Visit` (their blocks).
  - Tablet and landscape heads (LY).
  - The visit log (Feedback, SU-06).
  - Any saved path.
- **Not done here:** no new component and no Lab work.

## Stop condition
Stop and report when any of these happens:
- All of the above is green in the copied XML, the walk (U-AP1b) is all yes, and LivingRoom `Data/` is clean.
- A Lab-script router case changes its expected value: revert and report (the rename must not change behaviour).
- An existing test other than the named NB-71 and `returnTo` cases changes its result: revert that step and report.
- A guard goes red and needs a change outside these files: report; do not widen.

## Report
`round-close`, plus:
- the ID checklist;
- the port as built (signatures);
- the line evidence (loop, cap, guide collapse, Back/PageReturned, ClosePath per base);
- the NB-83 fit numbers;
- the Back owners before and after;
- the prints with each walk answer (U-AP1b);
- the planted-break evidence;
- the XML paths;
- tokens used;
- learning notes.

Questions go in the report, each with your recommendation; then go on.
