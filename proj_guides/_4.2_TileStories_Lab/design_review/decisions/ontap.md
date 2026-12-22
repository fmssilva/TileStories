# On tap (OT) — o painel que abre ao tocar num lugar, a Sub-row de Média, a linha até ao marcador e o cacho de balões
Comentários lidos até 2026-12-07T16:29:23Z (página OT, slug 5c11a017): a ronda seguinte lê só os fios mais novos.
Limites: corpo, imagem, palavras, botões, Média e a sua Sub-row, cacho/Balão, entrada, cartão da pesquisa acostado; a linha até ao marcador desenha-se com o componente único do contentor (WP, secção World container). Lugar, tamanho, virar, faixa e solver → `wall-panel.md`. Aspeto dos componentes e estados → `app-tab.md`, `styles.md`. Marcadores e etiquetas → `wall-markers.md`.
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`. `DEC:n` = linha n do DECISIONS.md em c6a687c.

## Decisões
### Painel, botões e cacho
- [ ] OT-01 · Premium abre no Leque (uma peça: imagem até à borda, palavras numa rampa do tom da imagem, fila na mesma superfície); Playful = Cacho de balões; Placa fica receita · Dev ✅ L3b (02 dez) · L3b §10, L3c, V2, V8 #11, V7d2; DEC:175 · world/on-tap-compose.js TAP_RECIPES
- [ ] OT-02 · Receita por estilo = dado do estilo (`onTap`, `themeOnTapOf`); sai `TAP_STYLE_RECIPE`; desenho pelo gerador; ratchet do On tap a 0 · rec. · V2b2, V7i; DEC:379 · components/registry.js
- [ ] OT-03 · Corpo = 1.ª linha de Compor, nunca muda sozinho; opção impossível a cinzento com a razão; só Corpo/Receita mudam outras partes, nomeadas, num Desfazer · Dev ✅ L3b · L3b §1; DEC:176 · on-tap-compose.js tapComposeResolve
- [ ] OT-04 · Rodar o telemóvel nunca muda o corpo; o painel fica e desliza para dentro do ecrã; só Folha, cartão da pesquisa e painel sem lugar acostam · Dev ✅ L3b · L3b §2; DEC:177 · on-tap.js tapSpotKeep
- [ ] OT-05 · Cacho: um só fio principal do marcador ao nó do balão principal (sem nó solto no ar) · Dev ✅ L3b · L3b §3; DEC:178 · wall-panel.js wpLineSvg
- [ ] OT-06 · Cacho preso num ponto: o fio de cada balão pequeno junta-se ao fio principal na «mão» (`TAP_DECL.bunch.hand_pt` sob o nó); os pequenos em leque para cima a partir dela, debaixo do balão principal, fios curvos · Dev ✅ L3b/L3c + Dev V2 «linhas curvas naturais» · L3b §3, L3c (código), V2b · on-tap-compose.js TAP_DECL.bunch, tcpBunchFit
- [ ] OT-07 · Pequenos mais pequenos, juntos, tamanhos ligeiramente diferentes e estáveis (`bunch.sizes`); toque ≥ 44 pt · Dev ✅ L3b · L3b §3 · on-tap-compose.js
- [ ] OT-08 · Cacho assimétrico: Guia em baixo à esquerda; Sobre, Média, Guardar sobem pela direita até à foto; principal ~27 % da largura do balão, outros ~22 % · Dev V2 (04 dez) + V2b rec. · DEC:195 · on-tap-compose.js tcpBunchFit
- [ ] OT-09 · Peça de imagem: no balão, mais um balão com a imagem atrás do ombro (`pic_at`); ao lado de um painel, placa flutuante · Dev ✅ L3b · L3b §5 · on-tap-compose.js tcpBunchItems
- [ ] OT-10 · Imagem cobre sempre a moldura (centrada no lugar, nunca esticada) em todas as receitas · Dev ✅ L3b · L3b §5; DEC:180 · on-tap-compose.js tcpPicturesFit
- [ ] OT-11 · Botões: no máx. 4-5, uma linha que nunca quebra (`TAP_ROW_MAX` 5; mais = aviso no Editor); ordem Guia · Sobre ⓘ · Média · Guardar; sai «Story»; palavra `tap_about` · Dev V2 ✅ · V2, V2b, V2c; DEC:190 · world/on-tap.js
- [ ] OT-12 · Principal = o 1.º botão (Guia), uma ação principal por vista; Premium pílula de acento; Playful balão maior na cor de acento · Dev V2 (pergunta) → V2b/V2c rec. · DEC:412 · on-tap-compose.js tcpBtn
- [ ] OT-13 · Principal sobre a câmara = acento nos dois modos (Botão e Botão de ícone); a tinta escura fica só para Selecionado · rec. · V2b2 §1 · components/ (tab App 1.2.4)
- [ ] OT-14 · Toque na imagem ou no painel = Sobre (cartão a meio) · rec. · V2b dec. 4 · on-tap.js
- [ ] OT-97 · Ícone do sobretítulo = o ícone da categoria tal como o marcador o mostra (Playful: sobretítulo centrado e a quebrar no topo estreito do balão) · rec. U-OT6 · on-tap-compose.js tcpWords · Unity OnTapPlaceWords
- [ ] OT-98 · Toque em espaço vazio fecha o On tap pelo mesmo caminho «tocar fora» do cartão (um só olhar aberto; segue «Tap outside closes» do cartão) · rec. U-OT6 · — · Unity PoiCardHost
- [ ] OT-15 · Média abre a 2.ª linha no mesmo painel = Sub-row da tab App (→ OT-44); Média fica selecionado; os outros continuam ativos; nunca outra página · Dev V2 ✅ · V2, V2b2, V2c; DEC:191 · on-tap-compose.js tcpSub
- [ ] OT-16 · «Sub-buttons open» = Sub-row (Fila · Radial) · Ring turn (só com Arco); saem Inline swap, Arc fan, Float up · rec. · V2c; DEC:413 · on-tap-compose.js TAP_PARTS.sub
- [ ] OT-17 · Escolher um média abre-o; a imagem do painel NÃO muda (nada se toca dentro do painel) · Dev 06 dez ✅ · V2b2; DEC:204 · on-tap-compose.js
- [ ] OT-18 · «2.8 km · Go see it» nunca com o On tap aberto (links no bloco Visitar do cartão) · Dev V2 ✅ · V2, V2c; DEC:192; DEC:416 · on-tap.js
- [ ] OT-19 · Linha guia na cor da face do painel + aresta fina (contraste pela aresta) · Dev V2 ✅ · V2, V2b dec. 8; DEC:193 · world/wall-panel.css
- [ ] OT-20 · Marcador com modelo/região visível por omissão e selecionado enquanto aberto (cor da categoria) — ver Conflito OT-C2 sobre o anel · Dev ✅ L3b · L3b §6 · on-tap-compose.js (marker), world/world.js drawWallPoint
- [ ] OT-21 · Etiqueta clicável → On tap; toque no modelo 3D/região também abre; os três abrem o mesmo painel · Dev V2 ✅ · V2, V2b; DEC:194 · world/world.js
- [ ] OT-22 · Pequenos = cores de papel da tab App (→ ST, V7d2: Guia sol, Sobre céu, Média rosa, Guardar menta); «Cor do corpo» no principal; palavras na tinta do papel ≥ 4,5:1 · Dev ✅ L3b §4 (cores atualizadas pela V7d2) · DEC:179 · on-tap-compose.js TAP_PARTS.tint
- [ ] OT-23 · Ações do cartão no On tap mantêm as cores por papel · Dev ✅ L3b · DEC:168 · on-tap-compose.js
- [ ] OT-24 · Só peças da tab App: Botão (Principal), Botão de ícone, Chip, Sub-row; balões Playful = Botão de ícone com material Balão (volume, brilho, lábio), nada mate nem desenhado pelo On tap · Dev 06 dez ✅ · V2b, V2b2, V2c; DEC:200 · on-tap-compose.js tcpBtn
- [ ] OT-25 · Material por uso: o On tap pede Botão de ícone em Balão (o componente veste o material pedido) · rec. · V2c; DEC:415 · components/registry.js
- [ ] OT-26 · Aberto/Selecionado = um só estado do componente da tab App (Vidro: disco cheio de tinta escura, ícone claro; Balões: carregado no lábio, tom fundo do papel, ícone branco); sai o ✓ · rec. · V2b2 §1 A, V7m · components/ (1.2.4)
- [ ] OT-27 · Guardado = coração cheio + «Saved» (cor → Conflito OT-C1) · Dev V2 ✅ (cheio) · V2, V2c; DEC:418 · on-tap-compose.js tcpBtn
- [ ] OT-28 · Sem Azu a espreitar; um só Azu (o flutuante) · Dev V2 ✅ · DEC:197 · world/guide-button.js
- [ ] OT-29 · Realce atrás do nome = Destaque Pincel da tab App (pintado à mão), nunca peça do On tap · Dev 06 dez ✅ · V2, V2b2, V7i; DEC:205 · components/frames.js
- [ ] OT-30 · Playful escuro «a computador» = causa no estilo global (→ ST, V7k) · Dev 06 dez · DEC:206 · components/frames.js
- [ ] OT-31 · On tap = conteúdo do painel na parede (world container): lugar, tamanho, virar e linha são da classe Painel (→ WP-33) · rec. · V9, V7f2, V2c; DEC:184 · wall-panel.js
- [ ] OT-32 · On tap sem lugar (vindo da pesquisa) usa os mesmos botões do compositor e a Sub-row (sai o 2.º desenho) · rec. · V2c · on-tap-compose.js
- [ ] OT-33 · Deitado: Leque numa peça larga (imagem à esquerda das palavras); cacho ao lado do balão (`land_k`); Média aberto substitui a frase pelos tipos · rec. · L3e §6; DEC:181 · on-tap-compose.js
- [ ] OT-34 · Texto L/XL ao alto: os tipos sobem e saem (`big_from/to`), longe do marcador; tomam o lugar dos outros pequenos · rec. · L3e (código) · on-tap-compose.js tcpBunchFit
- [ ] OT-35 · Leque: véu mínimo para 4,5:1 nos píxeis reais (alvo 4,8); rampa no tom da própria imagem (claro: papel; escuro: fundo) · Dev ✅ L3b §10 · L3b, L3c · on-tap-compose.js tcpRampTone
- [ ] OT-36 · Elevação: plano · elevado (10 cm, máx. 12) · em camadas (imagem, palavras, botões); Leque em camadas por omissão · Dev ✅ L3b §9 · on-tap-compose.js TAP_DECL.lift_cm
- [ ] OT-37 · Todas as Linhas (Reta, Fio, Mola, Haste, Poste, Lápis) com todos os corpos; «À volta» a cinzento para haste e poste · Dev ✅ L3b §7 · on-tap-compose.js TAP_PARTS.line
- [ ] OT-38 · Repouso: ≤ 4 pt e 3°, pausa ao tocar; tocar no centro acerta sempre · Dev ✅ L3b §13 · on-tap-compose.js idle
- [ ] OT-39 · Entrada: a linha desenha-se do marcador, o painel chega pela Entrada da receita, botões um a um; Premium Rise from its anchor, Playful Bounce from its anchor; fechar volta ao marcador; Calm linha parada; Reduzir = fade · rec. · V2b «Movimento», on-tap.js · on-tap.js
- [ ] OT-99 · A linha desenha-se do marcador em --ts-duration-draw; Reduzir = inteira de uma vez · rec. U-OT6 · on-tap.js · Unity WorldLineView.DrawIn
- [ ] OT-100 · Editor 2.7 no Unity: as opções que as partes de cima excluem mostram a razão no menu e são recusadas (o menu do Unity não cinzenta itens); os avisos do plano ficam sob Compor, aberto ou fechado · rec. U-OT7 · editor/world-rows.js · Unity OnTapRows
- [ ] OT-101 · No Unity o Corpo do plano escolhe a vista: Balão = cacho, qualquer outro = painel; as outras partes ficam no plano até a vista as desenhar · rec. U-OT7 · — · Unity OnTapHost.Plan
- [ ] OT-102 · A entrada do painel espera que a linha chegue (--ts-duration-draw), escondido até lá (sem um frame antes da entrada); «Voar do marcador» não espera · rec. U-OT7 · on-tap.js · Unity OnTapHost.EnterAfter
- [ ] OT-40 · Editor 2.7: etiqueta de cada botão no seu item; sub-botões de Média dentro do item Média; «Guardado» no Guardar; sem barra «Aa» · Dev ✅ L3b §11 · editor/ (2.7)
- [ ] OT-41 · V2 rec.: leitor «Go see it» esconde-se com On tap aberto deitado; «No corpo» a cinzento em Balão; no Leque só Cartão se escolhe; a pílula vai ao 1.º botão; a imagem voa já dentro da peça; L/XL → etiquetas numa linha por baixo · rec. · V2; DEC:185 · on-tap-compose.js
- [ ] OT-42 · Cartão da pesquisa acostado em baixo: foto, símbolo, nome, distância, resumo, Sobre · Guardar · Take me there, ✕; o ponteiro nomeia o lugar · rec. · P10.7c/d, on-tap.js · on-tap.js (D.app.onTap.found)
- [ ] OT-43 · As páginas de outros domínios não mostram o On tap (domínio próprio, dentro do world container) · Dev 06 dez ✅ · DEC:198 · —
- [ ] OT-55 · Cacho: o último troço do fio principal (hand_pt) desce a direito do nó até à mão; a mão fica sempre sob o nó, seja qual for a rota da linha · rec. · OT1 (maqueta) · on-tap-compose.js tcpRoute/tcpBunchFit
- [ ] OT-56 · Cacho: lugares por botão `TAP_DECL.bunch.slots` (x, y em partes da largura do balão a partir da mão; d = tamanho, k = semente); saem step_deg/spread_deg no retrato · rec. · OT1 (maqueta) · on-tap-compose.js tcpBunchFit
- [ ] OT-58 · Os fios do cacho usam a pele da linha (face do painel + aresta fina), curvos da base de cada balão até à mão · rec. · OT1 (maqueta) · on-tap-compose.js tcpTiesDraw
- [ ] OT-59 · Linha do marcador ao CENTRO do painel/balão, passa atrás dele (toca a margem num ponto sempre bom) e sai do centro do marcador, atrás dele; S suave ao vento, onda 0,5-2 cm; passa atrás do modelo 3D/região; instância do «Balão completo» (AT-23); substitui OT-05 e OT-55 · Dev 07 dez (comentários OT1) · OT2 · world/wall-panel.js wpLineSvg
- [ ] OT-60 · Fios dos pequenos atam à linha principal ~2 cm abaixo da base do balão principal; cada pequeno roda para a sua linha (mesmo componente); substitui a «mão» de OT-06/OT-58 · Dev 07 dez (comentários OT1) · OT2 · on-tap-compose.js tcpBunchFit
- [ ] OT-61 · Balão principal = balão normal do mesmo componente (volume + brilho), sem fita · Dev 07 dez (comentários OT1) · OT2 · components/frames.js
- [ ] OT-62 · Pequenos levam a fita com o nome do botão atada à linha junto à base · Dev 07 dez (comentários OT1) · OT2 · AT-23
- [ ] OT-63 · Premium: o Guia leva o seu ícone · Dev 07 dez (comentários OT1) · OT2 · on-tap-compose.js tcpBtn
- [ ] OT-64 · Sub-row: botões compactos com ícone em cima e palavra em baixo, numa só linha (corrige OT-47/OT-57) · Dev 07 dez (comentários OT1) · OT2 · components/nav.css
- [ ] OT-65 · Balão: Sub-row em arco radial a sair do balão Média (Média à direita), z acima dos outros balões (layout Radial da Sub-row, OT-48, nunca look local) · Dev 07 dez (comentários OT1) · OT2 · components/nav.js options.layout
- [ ] OT-66 · Fechar a Sub-row: chevron (comparar na linha da Sub-row vs no botão Média; recomendação na página OT2) · Dev 07 dez (comentários OT1) · OT2 · components/nav.js
- [ ] OT-67 · Sem variação acostada: o On tap abre sempre o painel predeterminado, por cima de tudo (modelos 3D incluídos) · Dev 07 dez (comentários OT1) · OT2 · on-tap.js
- [ ] OT-68 · «Azu com um painel aberto» sai do On tap (não é do domínio) · Dev 07 dez (comentários OT1) · OT2 · —
- [ ] OT-69 · Premium: o Guia é compacto como os outros (ícone em cima, palavra em baixo); a pílula larga com palavra só quando a fila cabe à largura toda (tablet) · Dev 07 dez (comentários OT2) · OT3 · on-tap-compose.js tcpBtn
- [ ] OT-70 · Balão aberto: todos os balões de botão à DIREITA, quase uma coluna vertical radial ao lado do balão principal; o balão da imagem à esquerda, mais junto; as linhas passam por trás do principal com um S ligeiro; substitui a disposição de OT-08 · Dev 07 dez (comentários OT2) · OT3 · on-tap-compose.js TAP_DECL.bunch.slots
- [ ] OT-73 · Correções da revisão OT2: a Sub-row do balão nunca tapa Sobre nem a fita de Média; o print espremido sem a costura da parede; a linha a puxar visível no estado espremido · Arq. 07 dez · OT3 · —
- [ ] OT-74 · Balão: o nó onde as linhas se separam fica ~2 cm abaixo do nó do balão principal, para as linhas até aos balões de botão se verem naturalmente (corrige a subida por trás de OT-70) · Dev 07 dez (comentários OT3) · OT4 · on-tap-compose.js tcpBunchFit
- [ ] OT-75 · Premium (escuro e claro): o painel abre pequeno e normal; só cresce quando Média abre a Sub-row · Dev 07 dez (comentários OT3) · OT4 · on-tap-compose.js
- [ ] OT-78 · Correções da revisão OT3: no quadro de estados Playful as palavras sob os botões CTA acesos nunca desbotadas; a ✦ da barra nos prints do On tap mostra o CTA de AT-25 (face normal acesa a dourado) · Arq. 07 dez · OT4 · —
- [ ] OT-79 · Balão aberto: os balões de botão ~40 pt mais perto do balão principal (lugares {134,-112} {150,-40} {150,34} {136,106} pt a partir do centro do principal); as fitas podem tocá-lo; as linhas, a partir do nó de OT-74, passam um pouco por trás dele; a interpolação 2→4 m parte destes lugares · Decidido (Dev 07 dez, comentários OT4) · OT5 · on-tap-compose.js TAP_DECL.bunch.slots
- [ ] OT-80 · Premium (claro e escuro), painel pequeno: as palavras assentam no fundo, logo acima da fila de botões (sem folga: coluna, palavras no fim); a foto ocupa o espaço de cima · Decidido (Dev 07 dez, comentários OT4) · OT5 · on-tap-compose.js

### Sub-row (Linha que abre, componente da tab App 1.2.4, usado por Média)
- [ ] OT-44 · Um botão de uma linha abre uma 2.ª linha por baixo; o botão fica Selecionado; os outros continuam ativos; nunca abre outra página; componente da tab App, nunca desenho de um domínio · Dev 06 dez ✅ · V2b, V2b2, V7i; DEC:378 · components/nav.js COMPONENTS.subRow
- [ ] OT-45 · Opção B exata: traço curto sob o botão aberto + traço longo a toda a largura no topo da 2.ª linha, com a mesma espessura e cor (efeito «separador escolhido» mínimo); Premium e Playful iguais · Dev 06 + 07 dez ✅ · V2b2, V2c; DEC:203 · components/nav.css
- [ ] OT-46 · Botão + traços levantados (z por cima de tudo); podem tapar os vizinhos; um vizinho visível continua tocável · Dev 06 dez ✅ · V2b2 · components/nav.css
- [ ] OT-47 · 2.ª linha: botões compactos, uma só linha; se não cabem, desliza com névoa na margem direita (padrão da tab App, como a fila de chips); nunca duas linhas · Dev 07 dez ✅ · V2c; DEC:424 · components/nav.js (ts-subrow--over)
- [ ] OT-48 · Layout: Fila (omissão) · Radial (arco ao lado do botão aberto; abre para o lado livre); Radial testado no cacho e não recomendado (tapa Sobre e Guia, compete com os balões) · Dev 07 dez pediu o teste → rec. Fila · V2c; DEC:426 · components/nav.js options.layout
- [ ] OT-49 · Aceita os botões do cliente e só a 2.ª linha («alone», margem própria) para o cacho; linha longa na cor do realce · rec. · V2c; DEC:414 · components/nav.js
- [ ] OT-50 · Opção «Lines»: Short + long (omissão) · Long only · rec. · nav.js · components/nav.js options.lines
- [ ] OT-51 · Entra com «A panel enters» do estilo a partir do botão (Vidro Grow · Balões Bounce from its anchor) e volta a ele; Reduzir movimento = aparece já · rec. · V2b2 §2 · core/effects.js
- [ ] OT-52 · Candidatos (sem mudar agora, cada um decide no seu domínio): chips de filtro do Explorar, secção Média do cartão, Definições › Tamanho do texto · rec. · V2b2 §2 · —
- [ ] OT-53 · Nome no índice «Sub-row» (PT «Linha que abre»), não «Opening row» (confunde com o Open Row 4.6) · rec. · V2b2 §2 · EDITOR_INDEX.md 1.2.4
- [ ] OT-54 · Unity: SubRowView (Painter2D, nativo) aceita filhos do cliente · rec. · V2c · —
- [ ] OT-57 · Sub-row: novo tamanho «compacto» da tab App (32 pt à vista, 44 pt ao toque), omissão da 2.ª linha · rec. · OT1 (maqueta) · components/nav.css
- [ ] OT-71 · Premium: a Sub-row é uma fila levantada com volume acima do painel (vidro um nível acima, como um separador); cantos mais redondos mesmo sob o traço grosso do topo; traços mais juntos; chevron suave, de pouco contraste · Dev 07 dez (comentários OT2) · OT3 · components/nav.css
- [ ] OT-72 · Balão: a Sub-row de Média (hoje «muito mau / confuso») estudada em muitas variações (coluna pintada com contorno suave e o balão principal desvia-se; leque a cair de Média; rolo de pergaminho a descer de Média, z acima, botões no rolo, chevron suave no topo); recomendar a mais clara, sem confusão de botões; layout da Sub-row (OT-48), nunca look local · Dev 07 dez (comentários OT2) · OT3 · components/nav.js options.layout
- [ ] OT-76 · Balão: a Sub-row de Média é um rolo de pergaminho a sério, VERTICAL (rolos de madeira com pegas em cima e em baixo, bordas de pergaminho rasgadas), desenhado em SVG (rec.; PNG leve fica opção); sempre dentro do ecrã, nunca tapa Guardar nem a sua fita; chevron mais à direita (ponta direita do rolo de cima) · Dev 07 dez (comentários OT3) · OT4 · components/nav.js options.layout
- [ ] OT-77 · Premium: a Sub-row levantada também arredonda o canto superior direito (claro e escuro) · Dev 07 dez (comentários OT3) · OT4 · components/nav.css
- [ ] OT-120 · Linhas principais em Playful e Premium = S suave, também nos troços retos · Dev 08 dez (comentário ST1) · WorldLineRule
- [ ] OT-121 · Playful com Média: o balão roda para a base assentar sobre a linha (como OT-60) · Dev 08 dez (comentário ST1, «não está a rodar») · OnTapView / OnTapComposeRule
- [x] OT-122 · Para o S de OT-120 se ver num troço reto: onda 36 pt / até 15 % do comprimento (era 24 / 11 %, OT-115), desenhada só no troço visto (marcador → borda do corpo); o balão principal do Playful roda até 30° (como os pequenos) só com Média aberta · rec. (U-DC2) · OnTapDecl.WavePt, WorldLineRule.SeenPoints, OnTapView
- [ ] OT-123 · On tap: o botão Guia é CTA e sem o espaço extra antes do botão seguinte (OT-105) · Dev 08 dez (comentário WP7 On tap Premium escuro) · OnTapView / SubRowView
- [x] OT-124 · Fechar o On tap = a entrada do painel do estilo tocada ao contrário, de volta à âncora (papel enter_panel, UiEffects.Leave; sem segundos locais); a Sub-row do Premium entra pelo mesmo papel · worker U-OT12 08 dez · OnTapHost.Close, OnTapView.OpenMedia
- [x] OT-125 · Toque ≥ 44 pt em todos os botões do On tap (linha, tipos, chevron) sem mudar o desenho: faixa de toque transparente + ContainsPoint (TsIconButton.HitFloor = 44 pt / escala do painel), como o TsChip · worker U-OT12 08 dez · TsIconButton, OnTapView.OnLaid

- [x] OT-126 · Arco à volta do marcador + «Ring turn» (Média troca os botões do anel): fora do Editor do piloto; OnTapArcRule fica para depois · Dev 08 dez («tudo recomendado», 🔔 U-OT12) · — · U-OT13
- [x] OT-127 · Sub-row: os 2 traços (curto sob o botão aberto + longo em cima) com a mesma cor e espessura, como no Lab (fecha o desvio de OT-45 no Unity) · Dev 08 dez («tudo recomendado», 🔔 U-OT12) · Nav.uss · U-OT13
- [x] OT-128 · Marcador com On tap aberto fica visível e Selecionado, na cor da categoria (fecha OT-20) · Dev 08 dez («tudo recomendado», 🔔 U-OT12) · MarkerView / OnTapHost · U-OT13
- [x] OT-129 · Abrir o On tap a partir de um modelo 3D ou de uma região: passa para o domínio dos Modelos (OT-21 sai do On tap) · Dev 08 dez («tudo recomendado», 🔔 U-OT12) · — · U-OT13
- [x] OT-130 · Realce de pincel atrás do nome do lugar: construir com o elemento Pincel da tab App (fecha OT-29) · Dev 08 dez («tudo recomendado», 🔔 U-OT12) · OnTapView · U-OT13
- [x] OT-131 · Coração de guardado: vermelho do papel «Saved» da tab App, nos 2 estilos (fecha OT-C1; papel novo na tab App se faltar) · Dev 08 dez («tudo recomendado», 🔔 U-OT12) · OnTapView, tema · U-OT13
  - Fita «Saved» vermelha no Playful: substituída por AT-250/251/269 a 22 dez (U-KIT-SKEL): toda a fita veste a escolha da fita; o coração vermelho fica.
- [x] OT-132 · Disposição deitada (OT-33), textos L/XL (OT-34) e Guia largo no tablet (OT-69): depois da sessão no tablet · Dev 08 dez («tudo recomendado», 🔔 U-OT12) · — · U-OT13
- [x] OT-133 · Guardado = papel «saved» completo (face/lip/ink): Premium mantém o vidro e o coração vermelho; Playful passa o papel a vermelho com tinta creme (coração vermelho no verde do Save escuro não chega a 4.5:1) · worker U-OT13 08 dez · Buttons.uss, tema
- [x] OT-134 · Painel movido: o ⤢ do Playful sai para a borda de cima do balão, fora do texto; Premium mantém o canto · worker U-OT13 08 dez · WallPanelView.ShowChrome

## Rejeitado / substituído
### Painel, botões e cacho
- [ ] OT-80 · Leque em arco dos tipos a partir do balão Média (Dev V2 «experimentar», V2b rec. 3) · ❌ substituído por OT-15/OT-44 (Dev 06 dez, V2b2) · V2b · —
- [ ] OT-81 · Tipos de Média a florir à volta do balão Média (L3c) · ❌ substituído por OT-15 · L3c · —
- [ ] OT-82 · Funil translúcido / envolvente para a 2.ª linha (V2b rec. 2, V2b2 A) · ❌ substituído por OT-45 (opção B) · V2b, V2b2 · —
- [ ] OT-83 · Inline swap, Arc fan, Float up · ❌ looks locais, saem (V2c) · V2c · —
- [ ] OT-84 · Cores de papel L3b (Guardar coral, Multimédia menta, Jogar uva) · ❌ substituídas pela V7d2 (OT-22) · L3b §4 · —
- [ ] OT-85 · Botão «Story»/História no On tap · ❌ substituído por Sobre ⓘ (OT-11) · V2 · —
- [ ] OT-86 · Tipo escolhido toca na imagem do painel, ⤢ ecrã inteiro (V2b rec. 7) · ❌ substituído por OT-17 · V2b, V2b2 · —
- [ ] OT-87 · Botão aberto = letra mais grossa + anel (L3b §8) · ❌ substituído por OT-26 · L3b · —
- [ ] OT-88 · Receita local `TAP_STYLE_RECIPE` + regras `ts-style-*`; balões mate sem material · ❌ substituído por OT-02/OT-24 · DEC:10 · —
- [ ] OT-89 · Mancha de pincel atrás do nome como peça do On tap (V2b rec. 6) · ❌ substituído por OT-29 · V2b · —
- [ ] OT-90 · Parte «Facing» (Wall · Phone) e `TAP_DECL.hinge_deg` · ❌ substituído por WP-43 · V9 · —
- [ ] OT-94 · Rota «À volta do modelo» (OT-37 «À volta», parte de WP-45) · ❌ substituída por OT-59 (passa atrás) · Dev 07 dez · —
- [ ] OT-95 · Cartão da pesquisa acostado / On tap sem lugar acostado (OT-42, parte de OT-04/OT-32) · ❌ substituído por OT-67 · Dev 07 dez · —
- [ ] OT-96 · Cacho preso numa mão (OT-06, OT-55, OT-58) · ❌ substituído por OT-60 · Dev 07 dez · —

### Sub-row (Linha que abre, componente da tab App 1.2.4, usado por Média)
- [ ] OT-91 · Separador + envolvente à volta da 2.ª linha (V2b2 rec. A) · ❌ Dev escolheu B (06 dez) · V2b2 · —
- [ ] OT-92 · Só sombra (V2b2 C); funil translúcido (V2b) · ❌ substituídos por OT-45 · V2b, V2b2 · —
- [ ] OT-93 · Duas linhas de tipos quando não cabem · ❌ substituído por OT-47 · V2c · —

## Conflitos / por confirmar
### Painel, botões e cacho
- [ ] OT-C1 · Coração guardado: vermelho (Dev V2 Playful; V2b rec. #D7263D nos dois) vs V2c «decidir no papel Guardar da tab App» (build: tinta do papel) · rec.: vermelho = papel «Saved» da tab App, nos dois estilos (pedido dele, um significado) · V2, V2b, V2c; DEC:196 · —
- [ ] OT-C2 · Marcador aberto: Dev V2 «o contorno do marcador não se mexe» (V2b: «sem anéis por cima») vs L3b §6 «anel nos dois tons da linha» (build V2c: anel duplo) · Dev 07 dez ✅: sem anel/contorno do On tap (o marcador tem o seu contorno de categoria/dano) · V2, L3b · —
- [ ] OT-C3 · Guia é Principal (acento, OT-12/13) e papel «Guia sol» (OT-22) · Dev 07 dez ✅: o Guia usa o estilo CTA da tab App (AT-22) · V2b2, V7d2 · —
- [ ] OT-C4 · V2c (On tap + tablet + Mini) à espera do OK dele; V2b substituída pela V2c · por confirmar · DEC:309 · —

### Sub-row (Linha que abre, componente da tab App 1.2.4, usado por Média)
- [ ] OT-C5 · Onde recolher (↑): V2b2 «no fim da 2.ª linha (Vidro) / no balão Média (Balões)» vs V2c sem ↑ (a fila desliza) · Dev 07 dez: chevron, comparar dois lugares → OT-66 · V2b2, V2c · —

### OT7 (08 dez, comentários na OT6; «as opções parecem bem»)
- [ ] OT-103 · Playful + Média: o pergaminho normal da Sub-row ao lado da coluna de botões (Guia → Guardar), palavras 13 pt; o cacho desliza ~50 pt para a esquerda, a linha segue e a ponta do marcador fica; a escolha A/B/C cai (sem coluna de zoom, WP-101) · Dev 08 dez · OT7 rec_med__playful* · components/nav.js
- [ ] OT-104 · Chevron de fechar a Sub-row na própria linha da Sub-row, canto superior direito: Playful na ponta direita do rolo de cima; Premium no fim da linha (a linha para antes); fecha OT-66 e OT-C5; falta hoje no Unity · Dev 08 dez · OT7 sub_* · components/nav.js, SubRowView
- [ ] OT-105 · Premium Média: fila simples, botões alinhados à esquerda com o espaço normal; o que não cabe sai pela direita com névoa suave (desaparece naturalmente); nunca acrescentar espaço só para cortar um botão a meio; a névoa sólida antiga escondia o botão no escuro · Dev 08 dez · OT7 rec_med__premium* · components/nav.js, SubRowView
- [ ] OT-106 · Playful escuro, Sub-row: ícones brancos em disco rosa mais escuro · Dev 08 dez · OT7 sub_playful_dark · Balloon/Sub-row tokens
  - Substituído a 22 dez pelo disco claro da KIT-U4A (creme, ícones escuros; developer): a Sub-row fica como está; o teste guarda o contraste 4.5:1 do ícone.
- [x] OT 22 dez · Playful, pergaminho da Sub-row da Média: sem a linha de contorno à volta (fica a Sub-row como está) · developer 22 dez · Nav.uss (SubRowView, scroll) · U-KIT-SKEL
- [x] OT 22 dez · Playful, fio do balão principal: uma linha simples como os fios dos balões dos botões (tinta dos fios), mais grossa (`--ts-balloon-string` 3 px, 2× os 1,5 px dos fios, `--ts-line-outline-width`); substitui o fio creme com bordo de OT-19/58 no Playful · developer 22 dez · OnTap.uss, OnTapView, tema · U-KIT-SKEL
- [ ] OT-107 · Balão principal: só a linha principal (marcador → centro) lhe chega; sai o troço reto nó → balão do Unity · Dev 08 dez · OT7 str_unity · FullBalloonView
- [ ] OT-108 · Balão principal opção A: volume (gradiente quente, brilho em cima à esquerda, sombra na orla) + lábio dourado por baixo como os botões-balão; um valor no material Balloon da tab App (B e C ficam como opções) · Dev 08 dez · OT7 bala__* · Balloon.uss, theme
- [ ] OT-109 · Fios do cacho em S natural por trás do balão principal, sem o contornar à força; os fios atuais do Lab são a referência para o Unity · Dev 08 dez («estas estão bem, fazer assim no Unity») · OT7 str_lab · FullBalloonRule
- [ ] OT-110 · Lábio dourado do balão principal (OT-108): token --ts-full-balloon-main-lip = --ts-accent no Balloon.uss (grossura --ts-space-1); passar para o tema/material Balão da tab App quando o exportador de tema for portado · worker U-OT8 08 dez · Balloon.uss

### U-OT8 comentários (08 dez)
- [ ] OT-111 · Todas as linhas do cacho com a mesma espessura (a do balão principal estava mais fina) · Dev 08 dez · u_ot8 open_playful_light · OnTapView, FullBalloonRule
- [ ] OT-112 · A luz de agarrado segue a forma real dos balões (por trás de cada balão), nunca um círculo · Dev 08 dez · u_ot8 held_playful · TsHalo, WallPanelView
- [ ] OT-113 · Premium Sub-row: chevron mais acima, mesmo na linha; a linha vai até à ponta da Sub-row; o botão que passa o limite desvanece (fade sobre o botão) · Dev 08 dez · u_ot8 media_premium · SubRowView, Nav.uss
- [ ] OT-114 · Playful: o topo do pergaminho junto ao botão Média; desenrola de Média para baixo · Dev 08 dez · u_ot8 media_playful · OnTapView
- [ ] OT-115 · Linha principal um pouco mais ondulada · Dev 08 dez · OT7 rec_open__playful · WorldLineRule (onda)
- [ ] OT-116 · Balões secundários: balão normal de 2 camadas, sem o «botão» por baixo · Dev 08 dez · OT7 rec_open__playful · FullBalloonView
- [ ] OT-117 · Sub-row: botões mais juntos; o efeito «continua» só na borda do contentor quando não há espaço · Dev 08 dez · OT7 rec_med__premium · SubRowView
- [ ] OT-118 · Playful + Média: o cacho só desliza, não encolhe (escala do corpo Playful perto da do Lab, ~0,78) · Arq. 08 dez (rec., sem objeção) · u_ot8 · WorldClassResolver / OnTapView
- [ ] OT-119 · O ajuste do painel desliza até encostar à faixa do ecrã (meio px de folga) antes de encolher; o cacho Playful com Média fica a 0,78 · worker U-OT10 08 dez · u_ot10 media_playful · WorldSpotRule.Fit (flush)
