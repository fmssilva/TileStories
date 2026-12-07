# Ecrã RA (AR) — linha de cima, barra com o On tap, painel do guia, Azu, botão RA e avisos RA
Limites: o ecrã principal sobre a câmara e as suas peças fixas. Barra (estados, forma) → `navbar.md`; Mini → `wall-panel.md`; On tap → `ontap.md`; painéis no mundo → `wall-panel.md`; voz e passos do guia → `guide-voice.md`; câmara recusada e entrada → `entry.md`.
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`. `DEC:n` = linha n do DECISIONS.md em c6a687c.

## Decisões
- [ ] AR-01 · Linha de cima ao alto: pesquisa «Search or ask» nas margens da barra, roda dentada e botão RA à direita · rec. · V1b A; DEC:121 · screen/ (top line)
- [ ] AR-02 · Filtros sempre no campo de pesquisa (ecrã RA e Explorar); ferramentas do campo juntas para «Search or ask» caber inteiro · Dev 06 dez ✅ · V7h1; DEC:355 · screen/ (search field)
- [ ] AR-03 · Pesquisa: o ícone dos filtros está sempre no campo (perdeu-se numa versão) · Dev 06 dez ✅ · DEC:149 · screen/
- [ ] AR-04 · Playful: micro e Filtros sem anel, lábio nem fundo próprios (contexto `field` do Botão de ícone); Premium mantém o disco · rec. · V9L2; DEC:368 · components/
- [ ] AR-05 · Definições = roda dentada (ícone `gear`, 8 dentes), não o sol · Dev 06 dez ✅ · DEC:150 · core/ (icons)
- [ ] AR-06 · O menu do ✦ usa a mesma roda dentada para as definições do guia · rec. · V7h1; DEC:356 · guide/
- [ ] AR-07 · Deitado: linha de cima centrada, pesquisa esticada, largura máx. ~620 (≈10 cm), linha e barra da mesma largura; telemóvel deitado: barra em coluna à direita, controlos junto à coluna (A) · Dev V1 ✅ · V1b; DEC:122 · screen/
- [ ] AR-08 · Botão IA na barra = o botão IA normal; o Azu nunca é botão extra: entra no botão IA no lugar da estrela (aro tracejado «larga aqui») ou flutua por cima · Dev V1b + V1f4 ✅ · DEC:116 · world/guide-button.js
- [ ] AR-09 · Azu por omissão em baixo à esquerda, a flutuar por cima da barra, nunca ocupa lugar; arrasto com encaixe na borda mais próxima; o autor escolhe a casa (Flutuante em baixo à esquerda · No botão IA) · ✅ V1f2 · V1b G/H; DEC:117 · world/guide-button.js
- [ ] AR-10 · Azu largado no botão IA substitui a estrela; durante a fala o ícone mexe · Dev V1 ✅ · V1f4; DEC:118 · world/guide-button.js
- [ ] AR-11 · Painel do guia = folha fixa por cima da barra, sempre do mesmo tamanho e no mesmo sítio, aberta pelo botão IA; o que fica por baixo esconde-se · Dev V1 ✅ · V1f4; DEC:119 · guide/
- [ ] AR-12 · Conteúdo do painel do guia = o menu de hoje (Começar/Continuar, Perguntar, Pergunta sobre a vista, o que a parede oferece) até à fase do guia IA · rec. · V1b H; DEC:120 · guide/
- [ ] AR-13 · Botão RA: cubo dentro dos 4 cantos da câmara (AR) / cubo sobre setas (3D); o mesmo cubo em todos os estados, o estado pelo ponto; um toque abre o painel «Estado da RA» (fecha só com toque); letras no ícone ≥ 32 px · rec. · V1b B/C; DEC:123 · world/ar-states.js
- [ ] AR-14 · Painéis e avisos RA saem do botão RA com «A panel enters» do estilo (Vidro Grow · Balões Bounce from its anchor), centro no botão, e voltam a ele; botão RA selecionado enquanto aberto (anel por cima do volume) · Dev 06 dez ✅ · V7h1; DEC:354 · world/ar-states.js
- [ ] AR-15 · Os painéis RA saem do botão RA e voltam a ele; o botão fica selecionado enquanto um está aberto (automático) · Dev 06 dez ✅ · DEC:148 · world/ar-states.js
- [ ] AR-16 · Aviso com duas escolhas: uma linha (cinzento à esquerda, verde à direita), opção do Editor; texto mais claro; «Keep AR on» verde possível · Dev V1b · DEC:124 · world/ar-states.js
- [ ] AR-17 · Escolha cinzenta: «Use the wall photo» / «Usar a foto da parede» (uma linha) · rec. · V7h1; DEC:358 · core/words.js
- [ ] AR-18 · Ícone de aviso RA constante: pulso lento quando vivo, piscar mais forte em aviso/erro; avisos de ≈ 5 s · Dev V1 (a confirmar) · DEC:125 · world/ar-states.js
- [ ] AR-19 · Ordem dos avisos: um de cada vez; a oferta do guia afasta-se com a dica AR; sem AR ≠ sem câmara; começa por «a procurar» e toca «encontrada»; sem AR nunca «Turn on the camera»; «longe demais» esconde os marcadores, os outros avisos mantêm-nos · rec. · V1 §rec.; DEC:127 · world/ar-states.js
- [ ] AR-20 · Estados AR: à procura (4 cantos respiram, frase aos 3 s), encontrada (cantos abrem, só visual), perdida (lado, escuro, rápido, longe; «Um passo atrás» é aviso próprio; reencontrar 4 s), parede plana sem RA (foto arrastável, mín. 45 % da altura) · rec. · L3f; DEC:128 · world/ar-states.js
- [ ] AR-21 · Definições › RA: grupo «RA» (Câmara · Foto da parede) dentro de «Na parede» · rec. · V1b; DEC:126 · screen/ (settings)
- [ ] AR-22 · A barra principal fica com o On tap aberto (Explorar · ✦ · Tu); a linha de cima cede o topo ao leitor do On tap; formas do On tap ao pé ficam acima da barra · Dev 06 dez ✅ · V7h1; DEC:353 · world/on-tap.js
- [ ] AR-23 · Editor: compositor do ecrã RA em App › AR screen and camera (posição da folha/Mini, Azu, painel do guia, sítio da cápsula); conteúdo do Mini no 4.1 (→ WP-32) · ✅ V1f4 · DEC:144 · editor/
- [ ] AR-24 · Editor: 4.x «On the wall» (tamanho, linha, filtro `tags.imp` = Tells do visitante); `D.guide.miniCtl` → 4.1; o slider «Virar para mim» referido no 4.x · ✅ V1f4 · V1f2; DEC:273 · editor/
- [ ] AR-25 · «Guide button side» e «The visitor may move Azu» → App · rec. · v7f_items; DEC:274 · editor/

## Rejeitado / substituído
- [ ] AR-50 · Filtros escondidos até abrir a pesquisa (V1b A, 35c06c0) · ❌ substituído por AR-02 · V7h1 · —
- [ ] AR-51 · Keyframes locais `arPopIn`/`arPopOut` · ❌ substituídos por AR-14 · V7h1 · —
- [ ] AR-52 · Ícone sol para Definições · ❌ substituído por AR-05 · Dev 06 dez · —
- [ ] AR-53 · Painel do guia que se ajustava aos marcadores · ❌ substituído por AR-11 · V1f4 · —
- [ ] AR-54 · Azu como botão extra na barra · ❌ substituído por AR-08 · Dev V1b · —

## Conflitos / por confirmar
- [ ] AR-C1 · Avisos RA com «X/OK» e pulso do ícone (Dev V1): o tamanho fixo do painel do guia e o «Azu dentro/flutuar» já resolvidos; os avisos por confirmar · rec.: X em todos os avisos RA (regra geral «todos os avisos fecham») · DEC:303 · —
- [ ] AR-C2 · Linha de cima nos estados da parede: escondida? · rec. (V1f4): fica, salvo colisão · DEC:299 · —
