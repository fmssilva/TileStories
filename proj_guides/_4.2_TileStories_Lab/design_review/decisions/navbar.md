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
