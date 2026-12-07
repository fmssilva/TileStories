# Tab App (estrutura, componentes, efeitos, modelos) (AT)
Limites: árvore 1.x, componentes, efeitos, modelos de página. Barra de navegação → navbar.md; Sub-row → ontap.md.
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`. `DEC:n` = linha n do DECISIONS.md em c6a687c. Divisão mecânica (DEC1): dono Lab por preencher (—) quando a ronda do domínio o confirmar.

## Decisões
- [ ] AT-01 · V7i-A auditoria (06 dez) → decidido (Arq., recomendações): Playful escuro com a linha à mão em creme (hoje #060A22, invisível); UM gerador `handShape` para qualquer forma (caixa, círculo, pílula, balão com cauda, anel de estado, colina, Sub-row), a face segue a linha, brilho pintado variado; estados à mão (nunca anéis CSS); realce = pincelada a sério ligada por `mark`; `.ts-drawn` funde-se no gerador; saem os looks locais do On tap. Unity: Painter2D via `TsRoughFrame` (substitui «linha à mão = sprite 9-slice» da V6/V7d2; sprites só se o tablet falhar). · decidido (página) · DEC:73 · —
- [ ] AT-02 · Árvore: 1.1 Tells/público · 1.2 Styles (Glass, Balloons, Materials, Effects, Templates) · 1.3 Entry/On tap · 1.4 AR screen and camera · 1.5 Policy · 1.10 Settings and You · rec. · V7 (rec., 04 dez); DEC:74 · —
- [ ] AT-03 · 1.2 Styles: chip «A ver: <estilo> · <modo>» sempre visível ao lado de Light ‖ Dark · decidido (página) · V7d2 (05 dez); DEC:75 · —
- [ ] AT-04 · 1.2.1 Tokens abre com «Style essentials» (opacidade, linha, cantos, rotação, acento, cores por papel, volume, toques divertidos); cada linha é a mesma célula que já existe, sem duplicar · decidido (página) · V7d2 (05 dez); DEC:76 · —
- [ ] AT-05 · Material «Balão» escolhível por componente; opções Contorno, Fita, Poste com linhas no índice · decidido (página) · V7d2 (05 dez) (por fazer); DEC:77 · —
- [ ] AT-06 · Efeitos: uma biblioteca partilhada D.app.effects {motion, sound, haptic}; o estilo só escolhe os defaults; os looks do cartão (4.4) fundem-se nela · decidido (página) · V7e (05 dez); DEC:78 · —
- [ ] AT-07 · 14 papéis de efeito por estilo (1.2.9): entrar, sair, premir, atenção, página, carrossel, parallax, som, háptica; Vidro calmo (Rise, Dim and shrink, Tick), Balões saltitão (Bounce in, Lip down, Pop) · decidido (página) · V7e (05 dez); DEC:79 · —
- [ ] AT-08 · Escolha num componente = menu da biblioteca + «From the style» + «+ New…»; «set here ↺» para exceções por tipo · decidido (página) · V7e (05 dez); DEC:80 · —
- [ ] AT-09 · Premir: Balões = Lip down (Squash opção); Vidro = Dim and shrink (hoje 3 % quase invisível) · decidido (página) · V7e (05 dez); DEC:81 · —
- [ ] AT-10 · Novos presets: Bounce in, Bounce from its anchor, Shrink away, Squash, Wiggle, Pop page, Parallax soft; sons Pop e Boop (rascunho) · decidido (página) · V7e (05 dez); DEC:82 · —
- [ ] AT-11 · Háptica só pelo serviço `buzz()`; as 6 cues de UI passam a papéis de som/háptica do estilo; canais e volume no 1.5 · decidido (página) · V7e (05 dez); DEC:83 · —
- [ ] AT-12 · Abrir/fechar página: o painel zoom a partir do botão de origem e volta a ele; valores 0,42 s / 0,3 s julgados a olho · decidido (página) · V7e; `.clinerules/30` §3.3 (05 dez); DEC:84 · —
- [ ] AT-13 · Modelos de página (1.2.8): 6 genéricos — Sheet page, Full page with hero, List page, Carousel page, Form page, AR screen; zonas com On/Off; parallax = efeito da zona Herói, default no estilo; separador partilhado «Templates» ao lado de Materials e Effects · decidido (página) · V7e P2-P4 (05 dez); DEC:85 · —
- [ ] AT-14 · O conteúdo é sempre do domínio; as páginas escolhem modelo (cartão→Sheet; história/termo→Full; Explorar, Tu→List; Definições→Form; RA→AR screen) · decidido (página) · V7e (05 dez); DEC:86 · —
- [ ] AT-15 · Efeitos no Unity: simples = USS transitions; vários passos = DOTween; abrir página = DOTween do worldBound; motor robusto no kit de efeitos (E1-E9; FX1 feito) · decidido (página) · V7e; Refresh §10.2 4b (05 dez); DEC:87 · —
- [ ] AT-16 · Botões e componentes: o conjunto de botões e painéis Playful decide-se uma vez e usa-se em todo o lado · Dev ✅ · Dev V1 (04 dez); DEC:89 · —
- [ ] AT-17 · Pele de componentes (contexto mundo): Premium vidro denso, Playful papel; a pele nunca muda regras · decidido (página) · V9 (05 dez); DEC:90 · —
- [ ] AT-18 · Paleta de referência pequena por pele; papéis de sistema apontam para ela (Playful de 96-238 valores para paleta + escolhas) · rec. · V7 P1 (rec. A, 04 dez); DEC:91 · —
- [ ] AT-19 · Confirmação final da tab App com V1+V2 em telemóvel ao alto × Premium/Playful × claro/escuro · decidido (página) · Refresh §10.3 item 6 (05 dez); DEC:92 · —
- [ ] AT-20 · Port da tab App (ThemeAsset, export_lab_theme.js, ThemeParity) só depois de o developer validar toda a tab · decidido (página) · Refresh §10.2 (05 dez); DEC:93 · —
- [ ] AT-21 · Anel de foco e Nível de movimento passam para 1.5 Política › Acessibilidade e movimento (índice: `moved`, ids mantidos) · decidido (página) · V7d3 (V8 #9, V7 #7); DEC:345 · —
- [ ] AT-22 · Três estados de botão bem distintos: CTA (realce, `.ts-hi`: acento aceso + brilho) · Selecionado (neutro: face tingida lisa, ícone na tinta, letra grossa; nunca acento) · CTA+Selecionado (CTA + anel com folga); o Guia usa o CTA; a barra de navegação do Unity adota-o quando o On tap for para o Unity · Dev 07 dez (comentários OT1) · OT2 · components/nav.css .ts-hi, components/buttons.css
- [ ] AT-23 · Componente «Balão completo» na tab App (1.2) = Balão + Linha + Fita, cada parte opcional, configurado na tab App e instanciado no On tap: balão com um só aspeto (volume + brilho) para o principal e os pequenos, roda para a base bater na linha; linha de um objeto/ponto ao CENTRO do objeto final (nunca a borda), S simples ao vento, onda 0,5-2 cm pelo comprimento, z configurável para passar atrás do marcador, do modelo 3D/região e do painel/balão; sem contornar o modelo; fita de pano atada à linha junto à base do balão · Dev 07 dez (comentários OT1) · OT2 · world/wall-panel.js wpLineSvg, components/frames.js
- [ ] AT-24 · Estados gerais «apontar para o lado / guiar ao marcador» (tab App, reutilizáveis fora do On tap): à vista → desliza para a borda puxado pela linha → ~2 m (na parede, desde a âncora): espremido contra a borda → ~4 m: rebenta numa etiqueta CTA acesa (imagem + nome + seta a pulsar para o marcador); estende look-away.js + balloon-leash.js + pointing.js, sem 2.º mecanismo · Dev 07 dez (comentários OT1) · OT2 · world/look-away.js, world/balloon-leash.js, world/pointing.js

## Rejeitado / substituído

## Conflitos / por confirmar
- [ ] AT-C1 · Abrir página 0,5 s vs ~0,3 s; premir no Vidro quase invisível; LitMotion reavaliar depois de segunda; cubic-bezier duplicado · por confirmar · Refresh §10.2 4b / V7e; DEC:305 · —
