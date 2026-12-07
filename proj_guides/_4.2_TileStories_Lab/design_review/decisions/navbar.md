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
- [ ] NB-15 · Deformação da barra no escolhido e no CTA: Levantar | Afundar (berço), um valor por estilo (1.2.4 Barra de navegação › Deformação); rec. Levantar nos dois (o CTA fica mais alto; no Afundar o disco tapa o berço) · rec. NB2 · NB2 prints · components/nav.css
- [ ] NB-16 · O CTA aceso deforma a barra em repouso; disco do CTA maior que o escolhido (+8, `--ts-navbar-hi-grow`), à mesma profundidade; escolhido noutro = duas deformações; CTA escolhido = uma + anel · Arq. 07 dez (nota NB2) · NB2 · components/nav.css
- [ ] NB-17 · Por confirmar: «Raised Depth» do cartão passa a 0..1 (a direção é a Deformação); até lá um valor negativo afunda · rec. ronda futura do cartão · NB2 · —
- [ ] NB-18 · Só o escolhido deforma a barra; o CTA aceso não deforma (fica maior, aceso, com volume) · Dev 08 dez ✅ · comentário NB2 · TsNavBar
- [ ] NB-19 · Escolhido = afundar (berço) nos dois estilos · Dev 08 dez ✅ · comentário NB2 · TsNavBar
- [ ] NB-20 · Deformação = um só deslizador −1..1 (−1 afunda, 0 não deforma, 1 eleva), no elemento da tab App; padrão −1; substitui a opção Levantar/Afundar e o NB-17 · Dev 08 dez ✅ · comentário NB2 · TsNavBar, 1.2.4

## Rejeitado / substituído
- [ ] NB-50 · 1.º item do cartão escolhido por omissão; separador «Parede» sempre escolhido · ❌ substituído por NB-02 · V7m · —
- [ ] NB-51 · Escolhido = pílula plana (estado selecionado da tab App), «levantado só no destacado» (V7m rec.) · ❌ substituído por NB-06 (Dev 08 dez) · V7m · —
- [ ] NB-52 · Aspeto próprio do ✦ e brilho local da barra principal · ❌ substituído por NB-05 (`ts-hi`) · V7m · —
- [ ] NB-53 · Destaque aceso à mesma altura (B) · ❌ opção não escolhida (perde a posição «mais acima») · V7m · —
- [ ] NB-54 · 7.º lugar para o ✦ na barra do cartão · ❌ aperta 6 itens a 390 px · V7m · —

## Conflitos / por confirmar
- [ ] NB-C1 · V7m à espera do OK dele (destaque A) · por confirmar · V7m · —
- [ ] NB-C2 · NB-06 (barra sobe no escolhido) e o destaque A (disco aceso acima da fila) no mesmo botão (✦ escolhido): qual sobe? · rec.: um só levantamento; o escolhido deforma a barra, o destaque mantém só a luz e o volume · Dev 08 dez, V7m · —
- [ ] NB-C3 · Build V7m (e44d65d) tirou o «disco levantado como escolhido» do cartão; NB-06 repõe-no nas duas barras · rec.: próxima ronda da barra · e44d65d · components/nav.css
