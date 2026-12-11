# Formatos: tablet ao alto, tablet deitado, telemóvel deitado (LY)
Comentários lidos até 2026-12-09T07:36:52Z (página LY1 K8nqKBfA2jk5x75rQn4WKq).
Limites: só os layouts que mudam com o formato (onde fica cada peça, larguras, alturas, colunas), do arranque ao guia no cartão. O conteúdo e o aspeto de cada peça são dos seus domínios (entrada → `entry.md`, barras → `navbar.md`/`ar-screen.md`, On tap → `ontap.md`, cartão e Mini → `wall-panel.md`/`card.md`, tamanho no mundo → WP-117..122). O telemóvel ao alto é a referência.
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`.

## Decisões
- [ ] LY-01 · Formatos para estudar e testar: tablet ao alto ~800×1280 dp, tablet deitado ~1280×800, telemóvel deitado ~800×360; regra EN-14 mantém-se (lado curto ≥ 600 = tablet; mais largo que alto = deitado) · rec. · LY1 · screen/device.js DEVICES
- [ ] LY-02 · Só o layout muda por formato; peças, estilos e textos são os mesmos (tokens de formato em 1.2.1 › Formats, só leitura; nenhum componente com valores próprios por formato) · rec. · LY1 · core/theme.js D.theme.formats
- [ ] LY-03 · Letra no tablet ×1,25 títulos / ×1,2 corpo em toda a app (EN-13); o Unity só a aplica na entrada → ler `--ts-fmt-title`/`--ts-fmt-body` em todas as vistas · rec. · LY1 §0 · core/theme.js themeFmtK
- [ ] LY-04 · Entrada: os layouts do Lab ficam (deitado = imagem | palavras em duas colunas; tablet ao alto = coluna de leitura); só ajuste: no tablet deitado o bloco centra-se na vertical; no telemóvel deitado as páginas Estilo/Visita rolam com a rampa do pé (EN-20) · rec. · LY1 §1 · screen/start.css, screen/formats.css
- [ ] LY-05 · Linha de cima e barra: AR-07 mantém-se (telemóvel deitado = barra em coluna à direita; tablet = linha e barra centradas à largura `--ts-fmt-bar-max` 560) · Dev V1 ✅ (AR-07) · LY1 §2 · screen/formats.css
- [ ] LY-06 · Painel do guia (AR-11) por formato: tablet (ao alto e deitado) à largura da barra (560), centrado por cima dela; telemóvel deitado = coluna à largura da pesquisa (360) ao lado da coluna da barra, de baixo da linha de cima até ao pé, a crescer do ✦ (AR-14) · rec. · LY1 §2 · world/guide-button.js gbPanelPlace
- [ ] LY-07 · On tap: como está — telemóvel deitado = peça larga (OT-33) com teto da faixa (WP-63); tablet = peça ao alto a 6 cm (WP-118); L/XL e Guia largo decididos no doc final (OT-132) · rec. · LY1 §3 · on-tap-compose.js
- [ ] LY-08 · Cartão no tablet ao alto: folha centrada à largura da coluna de leitura (640), meio ecrã e ecrã inteiro como no telemóvel; o herói nunca passa de 40 % da altura do ecrã · rec. · LY1 §4 · screen/formats.css, card/hero.js heroH
- [ ] LY-09 · Cartão deitado (telemóvel e tablet): folha lateral à direita, altura toda (CA-07), largura `--ts-fmt-side-sheet` (360 / 440); uma só paragem: o cabeçalho ✕ · Ecrã|Wall (Ecrã escolhido) · ⌄; o ⌄ leva ao Mini; sem meio ecrã · rec. · LY1 §4 · screen/formats.css, phone/sheet.js stopTop
- [ ] LY-10 · Herói na folha lateral: telemóvel deitado ~55 % da altura (≈200 dp) sem sobretítulo (batia no cabeçalho): título, linha, «Start the guide» e o início do bloco seguinte à vista; tablet deitado fica 300 · rec. · LY1 §4 · card/hero.js heroH
- [ ] LY-11 · Tablet na parede + Mini: tablet = Mini centrado à largura da pesquisa (480) no pé; telemóvel deitado = Mini no pé à esquerda (360) e conta como obstáculo (WP-64), não como chão da faixa: o tablet usa a altura toda ao lado dele · rec. · LY1 §5 · world/world.js worldBand, world/wall-panel.js wpObstacles
- [ ] LY-12 · Guia no cartão (WP-123) e opções do guia (↑, WP-125) ficam dentro da caixa do cartão (folha lateral ou coluna), à largura dela, nunca de lado a lado por cima da parede · rec. · LY1 §6 · guide/dock.js, card/
- [ ] LY-13 · Polegares: no telemóvel deitado tudo o que se toca fica à direita (coluna, folha, painel do guia); no tablet os controlos ficam ao centro em baixo (AR-07) e a sessão confirma se chegam com as duas mãos · rec. · LY1 · —
- [ ] LY-14 · Editor: sem linhas novas por formato; os tokens de formato ficam na linha só de leitura 1.2.1 › Formats; falta no índice a linha que o Lab já tem «A phone held sideways» (1.3.4, `D.app.main.landBar`: Rail at the side · Bar at the foot) · rec. · LY1 · editor/app-main.js
- [ ] LY-15 · Unity: ~~só depois da sessão no tablet~~ ❌ Dev 09 dez: nada depende da sessão dele; formatos = pontos de quebra gerais telemóvel/tablet, bom design desde já; um bloco «Formatos» que liga os tokens que já existem e não são lidos (side-sheet, col, ontap-panel, title/body) e a coluna da barra no telemóvel deitado · rec. · LY1 · —
- [ ] LY-16 · Página LY1 aprovada no geral; as LY-01..15 passam de «rec.» a aceites salvo LY-17..19 · Dev 09 dez (comentários LY1; «parece bem no geral») · —
- [ ] LY-17 · Entrada, tablet deitado («A tua visita»): cartões das opções mais estreitos, todos numa linha (ou todos numa coluna), bem separados dos botões «Let's go» e «Skip» · Dev 09 dez (comentários LY1; «parece bem no geral») · entry
- [ ] LY-18 · Tablet ao alto e deitado com o cartão aberto: a barra de pesquisa de cima continua visível (não fica vazio nem sem opções) · Dev 09 dez (comentários LY1; «parece bem no geral») · card, ar-screen
- [ ] LY-19 · Tablet deitado com o cartão aberto: a barra de navegação principal também fica, como num tablet normal, no espaço ao lado do cartão (cartão à direita) · Dev 09 dez (comentários LY1; «parece bem no geral») · navbar, card
- [x] LY2-01 · Um só Azu em todos os ecrãs do cartão: o item Guia da barra e a cara do Mini mostram ✦ quando o Azu está noutro sítio (clientes do MascotPresence, DC-192) · rec. · LY2 · U-DC18
- [x] LY2-02 · Playful: a frase da barra de perguntar passa à curta «Ask me anything» quando não cabe (DC-104); teste que mede a caixa · rec. · LY2 · U-DC13
- [x] LY2-03 · Telemóvel deitado: a conversa ocupa a folha do cabeçalho à barra; o fio rola; sai «You're reading» · rec. · LY2 · Formatos
- [x] LY2-04 · Telemóvel deitado: «Showing you» vai para o pé à esquerda (sítio do Mini, LY-11); a folha fica para a imagem · rec. · LY2 · U-DC15 + Formatos
- [x] LY2-05 · Telemóvel deitado: o herói compacto (LY-10) começa 8 pt abaixo da linha de cima · rec. · LY2 · Formatos
- [x] LY2-06 · AzuPlacement: cabeçalho e barra são obstáculos; sem lugar livre → de pé ao lado da imagem (DC-195) · rec. · LY2 · U-DC20
- [x] LY2-07 · Escuro: a faixa da cabeça da leitura acesa desce (~28 %) até a palavra acesa ter ≥ 4,5:1 nos píxeis; teste no ReadAlongBandRule · rec. · LY2 · U-DC14
- [ ] LY2-08 · Azu no mundo: altura mínima no ecrã 56 pt (a escala do mundo só sobe) · rec. · LY2 · U-DC21
- [x] LY2-09 · Depois do OK, os prints design_review/ly2/ são a fonte do look dos pacotes com pele (U-DC13..21 + Formatos) · rec. · LY2 · todos
- [x] LY2-10 · Ordem de validação: Base claro → formatos → escuro · rec. · LY2 · —
- [x] LY2-11 · Corrigir no print do telemóvel deitado Premium do ecrã 8: mostra ainda o estado antigo (cantos sobre o item Media, imagem fora); o certo é o do Playful ao lado (LY2-04) · Arquiteto · LY2 · —
- [x] LY2-12 · LY2 aprovada no geral; LY2-01..11 aceites; só as notas LY2-13..18 mudam · Dev 10 dez («além das notas, tudo o resto e recomendações parece bem») · —
- [x] LY2-13 · Faixa do topo (0→36 %, DC-183) não pode parecer cortar os botões ✕ · Ecrã|Parede · ⌄: dar margem por baixo dos botões antes de a faixa acabar · Dev 10 dez · U-DC7 acerto · substituída por LY2-38, feita U-DC22 (ded492f)
- [x] LY2-14 · Título do herói sem sombra no texto (ler mais fácil) · Dev 10 dez · U-DC7 acerto
- [x] LY2-15 · A barra de navegação é a que o Unity já tem (deforma com o botão selecionado, o botão sobe); só muda o botão IA · Dev 10 dez · nota em todos os pacotes
- [x] LY2-16 · Barra dourada do bloco lido ~3 mm (≈ 8 pt) afastada do conteúdo · Dev 10 dez · U-DC15
- [x] LY2-17 · Pouca altura (telemóvel deitado): o fio da conversa guarda um mínimo (~3 cm); sai primeiro a linha das perguntas sugeridas, depois a linha de estado («Answering you»); ficam só o botão Azu à esquerda e o ⌄ à direita, sem barra sólida a tapar a conversa · Dev 10 dez · Formatos + U-DC13
- [x] LY2-18 · Painel da conversa na Playful (escuro e claro): mais leve, menos linhas, mais espaço; as perguntas sugeridas não podem parecer os cartões da conversa · Dev 10 dez · maqueta LY2b → U-DC13 pele
- [x] LY2-19 · Faixa de cima (LY2-13): acaba sempre ≥ 6 pt abaixo do ponto mais baixo dos botões (com o relevo), a esvair-se; meio ecrã 36 → 0 % até base + 12 pt (curva suave); ecrã inteiro: fundo cheio até base + 6 pt, depois 22 pt a esvair; o meio da linha (Screen | Wall) nunca recorta o seu contorno · rec. · LY2b · U-DC7 acerto · substituída por LY2-38, feita U-DC22 (ded492f)
- [x] LY2-20 · Título do herói sem sombra nos 4 looks (LY2-14); contraste 12,3-17,4:1 nos píxeis · rec. · LY2b · U-DC7 acerto
- [x] LY2-21 · Barra dourada (LY2-16) a 10 pt da caixa do bloco (Playful: ~7-8 pt do contorno desenhado), 6 pt da borda do ecrã · rec. · LY2b · U-DC15
- [x] LY2-22 · Conversa com pouca altura (LY2-17): sai a linha das sugestões, depois o estado; o Azu e o ⌄ passam para a linha de perguntar (a flutuar no topo tapavam o fio: 76 pt), fio 134-138 pt; sem o ícone de pesquisa e com a frase curta (DC-104) · rec. · LY2b · Formatos + U-DC13
- [x] LY2-23 · Painel da conversa Playful (LY2-18) = A «Leve»: só o contorno do painel; mensagens cheias sem traço nem sombra dura; sugestões = pílula no lavado do acento (opaco sobre o painel) com letra no acento, sem traço; «You're reading» sem caixa; Field «Plain»; 14 pt entre mensagens; = novos defaults Playful na tab App (Bubble de chat, Chip sugestão, Field num painel); Premium igual · rec. · LY2b · U-DC13 pele + tab App
- [x] LY2-24 · Print do ecrã 8 deitado Premium corrigido (LY2-11) · feito · LY2b · —
- [x] LY2-25 · LY2b aprovada no geral: chat Playful versão A «Leve»; medidas em pt (barra 10 pt do bloco; conversa ≥ 85 pt deitado) · Dev 10 dez («tudo o resto parece bem») · U-DC13/15
- [x] LY2-26 · A sombra a tirar era a do texto da fita «Lisbon · c. 1500 to 1755» (Playful): texto limpo, sem sombra nem contorno, sobre a fita · Dev 10 dez · U-DC22 (dono da fita: Estilos)
- [x] LY2-27 · Faixa do topo: confirmar e cumprir 0 → 36 % no máximo, suave e leve (o «depois» parecia opaco cedo, sobretudo o ecrã inteiro Premium) · Dev 10 dez · U-DC22 · substituída por LY2-38, feita U-DC22 (ded492f)
- [x] LY2-28 · Fundo dos painéis do guia: Playful igual ao Premium (as luzes amarelas fluidas com o mesmo movimento, não manchas desenhadas); só o contorno muda com o estilo · Dev 10 dez · U-DC13
- [x] LY2-29 · Chat: mensagens lisas sem linhas OK; perguntas sugeridas e barra de perguntar mais marcadas que as mensagens (sem linhas; volume/brilho), para se ver logo o que é ação · Dev 10 dez · maqueta LY2c → U-DC13
- [x] LY2-30 · Fita da data (Playful): o texto sobre a fita não herda a auréola do herói (--ts-text-halo); regra: texto sobre o seu próprio fundo (fita, pílula, placa) nunca leva auréola; Premium mantém-na (texto branco sobre o véu); contraste 13,9:1 claro / 5,4:1 escuro · rec. · LY2c · U-DC22 (Estilos: fita) · aceite 10 dez
- [x] LY2-31 · Faixa do topo uma só, meio ecrã e ecrã inteiro: 36 % da cor do cartão no topo → 0 a 12 pt abaixo dos botões, curva (1−t)²; o cabeçalho do ecrã inteiro sem fundo próprio (era 100 % até 6 pt abaixo dos botões: a causa do «opaco»); medido 34-36 · 12-14 · 0-1 · 0 % · rec. · LY2c · U-DC22 · ⚠ revisto 10 dez → LY2-35 → substituída por LY2-38
- [x] LY2-32 · Ecrã inteiro: a página corta-se 12 pt abaixo dos botões e entra em 22 pt (o texto nunca passa por trás dos botões); Unity = topo da viewport da ScrollView + rampa FadePainter na cor do próprio fundo do cartão (nunca mais densa que ele) · rec. · LY2c · U-DC22 · aceite 10 dez
- [x] LY2-33 · Luz viva do painel do guia: uma só para os dois estilos (as luzes fluidas desfocadas do Premium, mesmo movimento e cores por modo); sai a variante Playful (manchas lisas); só o contorno muda com o estilo · rec. · LY2c · U-DC13 + tab App · aceite 10 dez
- [x] LY2-34 · Conversa R «Levantadas»: perguntas sugeridas e barra de perguntar na forma levantada do Field (face mais clara, luz em cima, sombra da elevação 2; escuro: face mais clara + sombra do Field levantado escuro), sem contorno; mensagens lisas (LY2-23); também no Premium; V1 brilho e V2 lavado + relevo analisadas · rec. · LY2c · U-DC13 pele + tab App (Chip › sugestão, Field num painel) · aceite 10 dez
- [x] LY2-39 · Telemóvel deitado: o painel principal do guia é uma coluna à direita da largura da pesquisa (`--ts-fmt-search` 360), entre a fila do topo e a barra; a barra de perguntar sempre inteira (teto `RoomCap` + limite `TopLimit`, nunca cortada por percentagem) · rec. · U-DC22 · 11 dez
- [x] LY2-40 · A conversa flutuante nunca passa por cima da fila do topo do cartão no ecrã inteiro (limite = base dos botões) · rec. · U-DC22 · 11 dez
- [x] LY2-41 · LY2-32 com a LY2-38: não chocam; o corte da página começa onde a faixa acaba e usa a cor e o alfa do próprio cartão; sem o corte, os botões da página («Next») apareciam ao lado de Parede (impressão 3b) · rec. · U-DC22 · 11 dez
- [ ] LY2-42 · LY2-30 sem efeito no Unity hoje: o Unity não tem a fita Playful (a data é texto simples, sem auréola); a regra fica para o bloco Estilos (fita) · rec. · U-DC22 → Estilos
- [ ] LY2-43 · Paisagem (telemóvel e tablet): a folha lateral (LY-09) e o carril (LY-05) das maquetas ainda não existem no Unity; até lá a folha de baixo em telemóvel deitado é baixa (meio ecrã ~155 pt, o título do herói sob a faixa) · rec. · bloco Formatos (LY-15)

## Verificar em qualquer aparelho real (não bloqueia nada)
- [ ] LY-S1 · Régua de 6 cm no painel Dev (WP-122) e o tablet na parede a 1, 2 e 4 m
- [ ] LY-S2 · Barra e painel do guia ao centro em baixo: chegam os polegares com o tablet nas duas mãos (ao alto e deitado)?
- [ ] LY-S3 · Folha lateral do tablet deitado (440): lê-se bem à distância de braço? largura certa?
- [ ] LY-S4 · Letra ×1,25 / ×1,2 no tablet: grande demais ao alto?
- [ ] LY-S5 · Rodar com o cartão, o Mini e o guia abertos: nada salta, nada se perde
- [ ] LY-S6 · On tap no tablet: tamanho e Guia compacto vs largo (OT-132)

## Rejeitado / substituído
- (nenhum)

## Conflitos / por confirmar
- [ ] LY-C1 · CA-04 fala em «carril, colunas» para o cartão deitado; a recomendação LY-09 é só a folha lateral (o cartão em duas colunas ficou como opção B) · rec.: folha lateral · LY1 §4 · —
- [x] LY2-35 · Faixa do topo: 0→36 % ficou transparente demais; novo estudo nos 4 looks: 0-36 · 0-50 · 0-70 · 0-80 · 0-45 ondulado a meia altura → 60 no topo; confirmar que nada mais dá opacidade ao rolar o cartão · Dev 10 dez · LY2d → substituída por LY2-38
- [x] LY2-36 · Conversa: perguntas sugeridas e barra de perguntar no mesmo plano (mesmo z); nenhuma sombra cortada por outro elemento nem pelo contentor (espaço para a sombra) · Dev 10 dez · U-DC13
- [x] LY2-37 · Faixa do topo: 0→45 ondulado a meia altura + tampa a 60 % nos 26 pt de cima, acaba 12 pt abaixo dos botões; contraste dos botões Premium 9,8 claro / 10,6 escuro (0→36: 8,7 / 8,8); no ecrã inteiro os 5 gradientes são iguais (cor do cartão sobre o cartão 84-100 %); mais opacidade = o fundo do cartão (84/90/100/100 %) + rampa da página + discos; Unity = FadePainter + textura-máscara ou Painter2D · rec. · LY2d · U-DC22 → substituída por LY2-38
- [x] LY2-38 · Faixa do topo: vai até ~2 mm (12 pt) abaixo da base dos botões ✕ · Ecrã|Parede · ⌄; gradiente linear simples 0 % em baixo → 100 % da cor do cartão no topo; meio ecrã e ecrã inteiro, 4 looks; o ondulado e os tetos 36-80 ficam fora · Dev 11 dez · U-DC22
