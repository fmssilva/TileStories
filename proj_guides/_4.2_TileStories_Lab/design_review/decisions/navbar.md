# Barra de navegação (NB) — uma só barra (principal e do cartão), componente da tab App 1.2.4
Limites: estados da barra (escolhido, destacado), forma, etiquetas, o ✦ na barra. O que o ✦ abre (painel do guia, Azu) → `ar-screen.md`. Secções do cartão → `card.md`. Mini no lugar da barra → `wall-panel.md`.
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`. `DEC:n` = linha n do DECISIONS.md em c6a687c.

## Decisões
- [ ] NB-01 · Uma só barra de navegação (merge): a barra principal e a do cartão usam o mesmo componente, com a opção «iluminar um botão mais importante» · Dev 07 dez ✅ · DEC:421 · components/nav.js
- [ ] NB-02 · Dois estados independentes: escolhido (a página aberta ou o toque; por omissão nenhum, nunca o 1.º nem o do meio) e destacado · Dev 07 dez ✅ · V7m; DEC:429 · components/nav.js (on, highlight)
- [ ] NB-03 · Destaque = disco aceso com volume, um pouco acima da fila (A); o escolhido ganha por cima (anel); Premium com o volume da tab App, Playful com moldura à mão e balão · rec. A · V7m; DEC:430 · components/nav.css (ts-hi)
- [ ] NB-04 · O ✦ (IA) vive sempre na barra principal (Explorar · ✦ · Tu), nunca sozinho num canto · Dev 06 dez ✅ · V7h1; DEC:147 · world/guide-button.js
- [ ] NB-05 · Barra principal neutra ao abrir, ✦ destacado; barra do cartão abre sem secção escolhida; um dono do aspeto aceso (`ts-hi`), o ✦ flutuante só o veste · rec. · V7m; DEC:431 · components/nav.css
- [ ] NB-06 · Escolhido = a barra deforma-se e sobe no botão escolhido (o aspeto atual da barra do cartão), nas duas barras; o destacado (✦ aceso) é outro estado · Dev 08 dez ✅ (adenda DEC1) · DEC:433 · components/nav.css
- [ ] NB-07 · Cartão: o ✦ acima da barra, no canto livre do seu lado (esquerda por omissão; pino Visitar à direita), aceso · rec. · V7m · world/guide-button.js
- [ ] NB-08 · Editor: 1.2.4 Barra de navegação › Destaque (Nenhum / Um botão) + Aspeto do destaque (A/B); 1.3.4 Barra de ação › Botão aceso (✦ / primeiro / último) · rec. · V7m; DEC:432 · editor/ (1.2.4, 1.3.4)
- [ ] NB-09 · Forma da barra principal: Dock dividido (guia ao meio com anel) por omissão; Pílula e Separadores = opções · Dev V1b «Dock parece bem» ✅ · V1b C; DEC:115 · components/nav.js
- [ ] NB-10 · Etiquetas nunca se tocam: `--ts-navbar-gap`; abaixo dele letra 13 pt e lados `--ts-space-1` (PT L nos dois estilos, PT M no Playful); Unity mede como o Lab · rec. · call 91 a, nav.js · components/nav.js
- [ ] NB-11 · Em XL a coluna da barra mostra só ícones · rec. · V4 #10; DEC:223 · components/nav.css
- [ ] NB-12 · Dados: `D.app.components.navBar` (highlight, hiLook); `D.app.main.bar.highlight` por estilo e modo; visitante `ui.barChosen`, `ui.navChosen` vazios ao abrir; Unity NavBarView.Highlight · rec. · V7m · components/nav.js
- [ ] NB-13 · Playful também deforma a barra (como o Premium), no escolhido e no botão CTA aceso, para se notar melhor · Dev 08 dez ✅ · comentário NB1 · components/nav.css
- [ ] NB-14 · Experimentar a barra a levantar e a afundar (berço) em cada estilo; fica a opção mais wow por estilo (pode ser a mesma nos dois) · Dev 08 dez ✅ · comentário NB1 · NB2
- [ ] NB-18 · Só o escolhido deforma a barra; o CTA aceso não deforma (fica maior, aceso, com volume) · Dev 08 dez ✅ · comentário NB2 · TsNavBar
- [ ] NB-19 · Escolhido = afundar (berço) nos dois estilos · Dev 08 dez ✅ · comentário NB2 · TsNavBar
- [ ] NB-20 · Deformação = um só deslizador −1..1 (−1 afunda, 0 não deforma, 1 eleva), no elemento da tab App; padrão −1; substitui a opção Levantar/Afundar e o NB-17 · Dev 08 dez ✅ · comentário NB2 · TsNavBar, 1.2.4

## Rejeitado / substituído
- [ ] NB-50 · 1.º item do cartão escolhido por omissão; separador «Parede» sempre escolhido · ❌ substituído por NB-02 · V7m · —
- [ ] NB-51 · Escolhido = pílula plana (estado selecionado da tab App), «levantado só no destacado» (V7m rec.) · ❌ substituído por NB-06 (Dev 08 dez) · V7m · —
- [ ] NB-52 · Aspeto próprio do ✦ e brilho local da barra principal · ❌ substituído por NB-05 (`ts-hi`) · V7m · —
- [ ] NB-53 · Destaque aceso à mesma altura (B) · ❌ opção não escolhida (perde a posição «mais acima») · V7m · —
- [ ] NB-54 · 7.º lugar para o ✦ na barra do cartão · ❌ aperta 6 itens a 390 px · V7m · —
- [ ] NB-15 · Deformação Levantar | Afundar, um valor por estilo · ❌ substituído por NB-19 + NB-20 · NB2 · —
- [ ] NB-16 · O CTA aceso deforma a barra em repouso · ❌ substituído por NB-18 (o CTA não deforma; fica maior, aceso, com volume) · NB2 · —
- [ ] NB-17 · «Raised Depth» do cartão passa a 0..1 · ❌ substituído por NB-20 (o cartão não tem profundidade própria; lê a Deformação da tab App) · NB2 · —

## Conflitos / por confirmar
- [ ] NB-C1 · V7m à espera do OK dele (destaque A) · por confirmar · V7m · —
- [ ] NB-C2 · NB-06 (barra sobe no escolhido) e o destaque A (disco aceso acima da fila) no mesmo botão (✦ escolhido): qual sobe? · rec.: um só levantamento; o escolhido deforma a barra, o destaque mantém só a luz e o volume · Dev 08 dez, V7m · —
- [ ] NB-C3 · Build V7m (e44d65d) tirou o «disco levantado como escolhido» do cartão; NB-06 repõe-no nas duas barras · rec.: próxima ronda da barra · e44d65d · components/nav.css

### UAR1 comentários (08 dez)
- [ ] NB-55 · CTA ✦ menos subido: o centro a ~1/3 acima do topo da barra (não a meio do limite) · Dev 08 dez · uar1 rest/states · TsNavBar, Nav.uss
- [ ] NB-56 · Ícone do ✦ dourado dentro do botão (cor no ícone) · Dev 08 dez · uar1 rest · TsNavBar
- [ ] NB-57 · Unity: um pouco mais de volume e luz/brilho nos contornos dos componentes (como o Lab) · Dev 08 dez · uar1 rest · theme (Surface/Glass)
- [ ] NB-58 · Premium claro: o ✦ dourado do CTA num ouro mais escuro (rgb 178,124,22; 3,1:1 no disco creme medido no print; era ~1,6:1); só esse visual, token --ts-navbar-cta-ink · worker U-OT10 08 dez · u_ot10 cta_premium_light · Theme.default.asset, TsNavBar
- [ ] NB-59 · Premium (Glass): a barra e a linha de pesquisa usam o volume de vidro do Lab (--ts-glass-volume + --ts-glass-drop: linha com brilho, sombra no pé, contorno escuro; só a barra direita, sem o sino levantado); o painel On tap só a linha com brilho e o aro por dentro (token novo --ts-picture-volume, sem brilho por cima da imagem); Playful igual · worker U-OT10b 08 dez · u_ot10 rim_* · Theme.default.asset, TsNavBar, TsField, OnTapView
- [ ] NB-60 · Histórico do caminho = da APP inteira, não da Média: um só dono (AppShell, junta-se ao `RouterRule.History`), o caminho D (MD-539/544) e «Your path history» (MD-540) servem todas as páginas (cartão, Média, Stories, Jogos, Explorar…); a raiz a decidir no estudo AP1 (ex.: a 1.ª página aberta a partir do On tap de um POI, ou Explorar) · Dev 12 dez ✅ · fonte: comentário ao U-MD6a · dono: AppShell

### AP1 · O caminho da app (12 dez) · página ap1_caminho_app.html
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
- Dev 12 dez (noite): AP1 aceite (NB-61..78, incluindo NB-62, 67, 69, 73) exceto a raiz do caminho: proposta dele «Home › … › atual/anterior» com a página RA principal chamada «Home» → AP1b (NB-79+).
