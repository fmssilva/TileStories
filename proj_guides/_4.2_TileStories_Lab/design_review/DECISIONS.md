# DECISIONS — registo único das decisões de design e funcionalidade (até 05 dez 2026, 17:30)

Regras de leitura
- Uma linha por decisão: `decisão — página/fonte (data)`. A página mais recente ganha; `(substitui X)` diz o que mudou.
- «Dev» = comentário do developer na página publicada (texto lido como dados). Comentários só existem nas páginas V1, V1f, V1f2 e V1f3 (as outras não têm).
- Fontes: V1 = `v1_validacao`/`v1b_validacao` (V1b-V1e) · V1f/V1f2/V1f3/V1f4 · V2, V3, V4, V6, V7, V7c, V7d, V7d2, V7e, V8, V9 · Eficiência · L2c-L3g (`l*_ok`) · P3-P6 (Nov, EN) · `__Architect_Refresh.md` §10 · `.clinerules/30` §3 · `v7f_items.md`.
- «Recomendado» sem OK explícito do developer vem marcado (rec.). Uma decisão por página não está confirmada se a página não consta como ✅ no Refresh §10.4.

## Processo e regras de design
- **REGRA FUNDAMENTAL de design (Dev 06 dez):** todo o design usa os estilos e elementos definidos na tab App (tokens, elementos, componentes, painéis, materiais, efeitos). Nenhum domínio desenha o seu próprio botão, balão, separador ou estado. Se algo pode ficar melhor, propõe-se como mudança do default na tab App (para todos) ou como override desse elemento, e ele decide. Ex.: o On tap tinha uma receita própria (`TAP_STYLE_RECIPE` + 7 regras `ts-style-*` em on-tap.css) e balões sem o material Balão → mate, sem brilho nem volume.
- **Ordem para cada feature (Dev 06 dez):** 1) usar os elementos da tab App como estão; 2) se for melhor, override de um config desse elemento; 3) se preciso, propor um elemento/esqueleto novo para a tab App (para esta e futuras features). Ele decide 2 e 3.
- **Prioridade (Dev 06 dez):** acabar a tab App (estilos e temas, Playful à mão de verdade, igual aos exemplos em `design_examples/`) e os ecrãs da entrada até ao ecrã RA básico, no Lab e no Unity, só telemóvel ao alto; depois On tap, cartão na parede, Mini; depois as variantes.
- **Código sem comentários (Dev 06 dez):** só a 1.ª linha de cabeçalho de cada ficheiro (o ctx.py usa-a) e, raramente, uma linha para uma restrição externa; nunca comentários que desculpam atalhos — `.clinerules/20` §3.
- **Domínios com limites (Dev 06 dez):** cada agente/ronda tem um domínio e limites claros; uma página de confirmação não mostra o que outro domínio vai refazer (ex.: On tap → V2b); os domínios ajustam-se de vez em quando (agora: world container). Tudo o que o developer diz entra aqui no mesmo dia, com as palavras dele.
- **Guias de decisão mostram sempre o Editor e o código (Dev 06 dez):** onde se configura (nós e linhas pela árvore ATUAL do `EDITOR_INDEX.md`, o fluxo com cliques, prints) e onde se implementa (pastas Lab e Unity, o que nasce/muda/sai); depois da aprovação, atualizar o índice do Editor (`EDITOR_INDEX.md` + `EditorIndex.json`), o `PROTOTYPE_STRUCTURE.md` e a estrutura do plano Unity — skill design-study §2.
- **Forma das secções Editor e código (Dev 06 dez):** cada coisa dita uma só vez na página; Editor = «O que muda e detalhes importantes» + «Estrutura recomendada da tab» (a tab inteira com o nível 1 colapsado e só o nó da feature aberto); código = «O que muda» (fluxo, dados) + «Estrutura de pastas» da raiz até ao nível da feature — skill design-study §2.
- **4.ª dimensão: os dados (Dev 06 dez):** cada página de decisão diz onde e como se guarda cada config e conteúdo: default no framework (`Framework/<Domain>/…`), o que o developer muda na app (`Apps/<App>/Data/app/`) ou na parede (`Data/`), o visitante (perfil), média (registo `Data/media/` + ficheiro `Content/`); o Editor nunca escreve no default do framework; vazio = herda. Segue `_6.0` §3. Skill design-study §2.
- **Por aplicar no índice:** a renumeração da V7 (1.3 Entrada · 1.4 Ecrã RA e câmara · 1.10 Definições e Tu; 6.5 Explorar e Procurar) — vai com a V7g; o «AR screen and camera» ainda é 1.3.4.
- Estados das páginas: V1 ✅ (V1e); V1f substituída pela V1f2; V1f2 ✅; V1f3 ✅ → V1f4; V1f4 ✅ 05 dez; V7c+V7d Premium ok; V2 ✅ → V2b; V3 e V4 absorvidas pela V7f/V7g e V9+V7f; V6, V7 bloco 0, V8, Eficiência, V9 ✅; V7e ✅; V7d2 ✅ com acrescentos; V7d2 construída (`QQw9Lt5ijXNe5MQw3x16a1`) aberta — Refresh §10.4 (05 dez)
- Tabela de níveis do Lab: dados/linhas/palavras 100 %, fluxo 90 %, look 80 % (só Base), tablet/deitado 70 %, movimento 60 %, média 30 %; AR/dispositivo/desempenho = spikes Unity — Eficiência §3 (04 dez) (substitui «Lab a 100 %», «80 %» e «pronto quando decidido»)
- Cada bloco Unity = motor (dados, regras, serviços, linhas do Editor, testes; entra com dados+linhas decididos) + pele (vistas; só depois de validar a Base) — Eficiência §5 (04 dez)
- Blocos técnicos (AR, serviços, rede, exportação, voz, inquéritos, testes) sem página para o developer — Eficiência (04 dez)
- No máximo 2 páginas de decisão abertas para o developer, pela fila Unity; cada decisão com predefinição — Eficiência; Refresh §10.4 (04-05 dez)
- Lab Fase 1 Base (telemóvel ao alto, Premium+Playful, claro, EN, M) até aprovar; Fase 2 só onde o layout muda e superfícies novas no escuro; S/L, PT, Fun por verificação automática — Eficiência §5 (04 dez)
- O Lab é a fonte de dados, palavras, tokens, ícones e regras; o Unity regenera (nunca copia valores à mão) — Eficiência (04 dez)
- Perguntas de dispositivo = spikes no Unity, na sessão de tablet; nunca no Lab — Eficiência (04 dez)
- Ideia nova a meio de um bloco entra na fila do Lab, não no bloco; fluxos repensados vão ao Lab antes do brief Unity — Eficiência (04 dez)
- Decidir de cima para baixo com ecrãs inteiros (espécimes), guardar de baixo para cima (paleta → papéis → materiais → componentes → espécimes) — V7 §1 (04 dez)
- Estilo = desenho (Premium/Vidro, Playful/Balões, claro/escuro); Público = conteúdo (Expert/Fun, profundidade); nunca misturar — V7 §9 (04 dez)
- Um look novo entra primeiro no sistema (material/variante de componente); domínios nunca o definem; ratchet contra regras locais — V7 §12 (04 dez)
- Palavra da dimensão do visitante: «Theme» (Tema); células presas ao Tema, vazia = valor do estilo — V7 tabela decisões 1-2 (rec., 04 dez)
- 1.2 só genérico, painéis de domínio no seu domínio; 1.3 Pages → 1.3 Entry · 1.4 AR screen and camera · 1.10 Settings and You; Explorar e Procurar = 6.5 «Explore and Find» — V7 decisões 4-6 (rec., 04 dez)
- Efeitos como escolhas + interruptores globais (Reduce Motion, Sons, Háptica) no 1.5; modelos ligados («from the template / set here ↺») — V7 decisões 7-8 (04 dez)
- Ordem das rondas V7a → V7g, uma de cada vez — V7 decisão 10 (04 dez)
- Uma só maneira de fazer cada coisa; uma só casa por elemento; sem botão de exceção por campo (modos, não cliques) — V7; V9 (04-05 dez)
- Contraste: regra por letra (95 % dos píxeis de cada letra a 4,5:1, nenhum abaixo de 3:1; pior píxel primeiro); o piso medido avisa, nunca bloqueia — V6 §2 (04 dez)
- «Avisos nunca vidro» (Tinta sólida); folhas, cartão e diálogos = Sólido — V7d2 auditoria (05 dez)
- Escuro «a sério» (peças escuras menos transparentes, volume), nunca peças Premium dentro do Playful (teste `[nomix]`) — Dev V1 (04 dez) + V6
- Design serve o uso: wow nunca custa leitura, facilidade ou velocidade; controlo e liberdade (entrar, sair, voltar, parar, minimizar, uma forma óbvia); estado do sistema sempre visível; um código visual, um significado — `.clinerules/30` §3 (05 dez)
- Efeitos vêm da biblioteca Effects partilhada; partes e modelos escolhem um preset, nunca um efeito local; Reduce Motion = parado, sem molas — `.clinerules/30` §3.3 (05 dez)
- Todos os avisos devem poder fechar: pelo menos «OK» ou «X» — Dev V1 (04 dez) (a confirmar na V7f; ver Abertas)
- Escopo: nomes e política das dimensões da barra de âmbito (Style, Mode, Language, Audience, Visit length), sem «All», cada opção com o seu valor; Audiência = Expert e Fun; «What shows» = tags no conteúdo — Scope bar 1 (20 nov, calls 33-34)
- Valores globais aprovados: P3.3b (12), P3.4 (12), P3.4b (12), P3.4b2/b3 (7, G38 anel segue a forma, G39 sombra sobre média no escuro); P3.2 registo de componentes «as built» — global_styles 1-4, p32_approvals (18-19 nov)

## Estilos (Premium/Vidro, Playful/Balões)
- **Dev 07 dez (V7i):** «V7i parece bem no playfull light e dark» → Playful à mão aprovado; avança no Unity (APPU-2). As 4 perguntas da página ficam com a recomendação (W congelado até ele dizer retirar).
- **Dev 07 dez (Premium):** «revisão completa do premium em light e dark… no V1 ou V6… d2 já tínhamos decidido coisas um pouco melhores… um pouco de volume nos painéis (sombra nas bordas + linha com brilho talvez às vezes) + bom contraste… 4.5:1 é o mínimo bom mas se possível 5 ou 6 ou até 7:1 se for fácil mantendo bom design premium» → ronda V7j no Lab.
- **Dev 07 dez (V7j, comentários):** «o premium light está muito liso… falta volume, exemplo a linha com brilho como o dark?? dark está mais glass e gloss… branco pode ser tb?? os botões do dark escolhidos não se notam. talvez meter cinza mais claro ou mais luz e gloss… e mesmo para painéis muitas vezes não se percebe com fundo escuro… mais volume ou brilho… quais as melhores opções… confirma que as páginas de boarding até AR estão todas as versões a usar os componentes globais da App tab… e depois fazer e finalizar essa App tab também no Unity» → V7l no Lab (volume claro com brilho, selecionado escuro visível, painéis escuros destacados, auditoria entrada→RA só com componentes da tab App), depois o port no Unity.
- Premium = Vidro; Playful = Balões (um só conjunto Playful em todo o lado; Papel e Madeira ficam como materiais só do On tap; «Sólido» é material, não estilo) — V6 §3, V8 (04 dez)
- Vidro: uma só densidade em tudo o que está sobre a câmara (barra, botões, nomes, etiquetas, Mini, painéis do guia); sem desfoque por trás (Unity não o faz) — V6 §1-2, V7d2 (04-05 dez)
- Vidro claro 82 % (substitui 88 % de V7c/V7d); vidro escuro d2 = 92 % + volume; luz forte = estado automático, vidro 96 % — V7d2 (05 dez)
- Volume claro: aro branco 70 %, anel 40 %, sombra interior 10 %, projetada 22 %; Nuvem e Deriva = opções do material, desligadas por defeito, paradas com Reduzir movimento — V7c/V7d (05 dez)
- Ícone IA no vidro claro = tinta no disco claro (ouro só no escuro); painéis do vidro raio 22; Aurora = opção do vidro escuro — V7d2/V8 (05 dez)
- Nomes na parede = mesmo vidro e densidade das peças (substitui «placas escuras do V4», V1b D) — V6 §2 dec. 2, V7d2 (05 dez)
- Balões claro: sólido e opaco, sem desfoque; traço 2,8, cantos 30-34, lábio duro, brilho oval em cima à esquerda — V7d, V7d2 (05 dez)
- Balões escuro: opaco, balões de cor funda sobre navy, tinta creme (substitui vidro navy a 66 % da call 10) — V7d2 (05 dez)
- Linha do Balões por omissão = Traço à mão (onda + espessura fina-grossa + pequenas falhas); Pincel e Gerada ficam em Materiais › Balão › Contorno (substitui «Gerado por omissão» da V7d); W (17 peças) como opção — V7d2 (05 dez)
- Principal Playful = Marigold #FFB14A com tinta navy (9,4:1); anel de seleção #C25E00 (substitui Cobalto) — V7d, V8 (05 dez)
- 7 cores por papel: Principal laranja, História céu, Guardar menta/verde, Media rosa, Ouvir uva, Guia sol, Apagar vermelho (tinta branca) — V7d2 (05 dez) (Dev V1 pediu cor por tipo de botão e botões Playful nunca misturados com Premium)
- Etiquetas da parede tingidas por tipo de lugar (5 tintas de papel), sem pontos de estado; Mini e etiquetas rodados ±1,4° (só peças soltas; barra e linhas de botões nunca rodam); diálogo −1° — V7d2 (05 dez)
- Realce de pincel só em sobretítulos, etiquetas e citações, um por ecrã; gotas/carinhas = toque opcional desligado — V7d2 (05 dez)
- Fita no cartão na parede (ligada por omissão) e placa de madeira só no lugar escolhido — V7d (05 dez)
- Traço à mão também nas peças das páginas sólidas (botões, cartões, segmentados) — V7d2 (05 dez)
- Playful/Premium dividem estrutura, ordem e tamanhos de leitura; o estilo só veste — `.clinerules/30` §3.2 (05 dez)
- Playful: fonte Fredoka + Atkinson, texto ×1,06, ícones 3 px; Premium: Fraunces + Atkinson, acento Heritage azul, arco, sem overshoot — V7d2 auditoria ✅ (05 dez)
- Etiquetas: maiúsculas no Premium, frase no Playful — V7d2 auditoria (05 dez)
- Premium segmentado: polegar elevado; botões Playful pastel por papel — V7d2 auditoria (05 dez)
- Fim do slider/«Solid», Glass Blur/Solid, 10 `family-*-glass` e 53 tokens sem leitor: saem; Focus ring e Motion level → 1.5; Block cards → Roundness; Luz forte = estado — V8 inventário, V7 P8/P10 (04 dez)
- Auditoria V7d2: 46 decisões, 30 ✅ no estilo global, 16 ❌ a corrigir (~60 looks locais, 6 receitas de vidro, 12 testes JS de estilo) — V7d2 (05 dez)
- Desfoque com a câmara reduzida = spike Unity só se a nuvem não chegar no tablet — V6 (04 dez)

## tab App (estrutura, componentes, efeitos, modelos)
- **V7i-A auditoria (06 dez) → decidido (Arq., recomendações):** Playful escuro com a linha à mão em creme (hoje #060A22, invisível); UM gerador `handShape` para qualquer forma (caixa, círculo, pílula, balão com cauda, anel de estado, colina, Sub-row), a face segue a linha, brilho pintado variado; estados à mão (nunca anéis CSS); realce = pincelada a sério ligada por `mark`; `.ts-drawn` funde-se no gerador; saem os looks locais do On tap. Unity: Painter2D via `TsRoughFrame` (substitui «linha à mão = sprite 9-slice» da V6/V7d2; sprites só se o tablet falhar).
- Árvore: 1.1 Tells/público · 1.2 Styles (Glass, Balloons, Materials, Effects, Templates) · 1.3 Entry/On tap · 1.4 AR screen and camera · 1.5 Policy · 1.10 Settings and You — V7 (rec., 04 dez)
- 1.2 Styles: chip «A ver: <estilo> · <modo>» sempre visível ao lado de Light ‖ Dark — V7d2 (05 dez)
- 1.2.1 Tokens abre com «Style essentials» (opacidade, linha, cantos, rotação, acento, cores por papel, volume, toques divertidos); cada linha é a mesma célula que já existe, sem duplicar — V7d2 (05 dez)
- Material «Balão» escolhível por componente; opções Contorno, Fita, Poste com linhas no índice — V7d2 (05 dez) (por fazer)
- Efeitos: uma biblioteca partilhada D.app.effects {motion, sound, haptic}; o estilo só escolhe os defaults; os looks do cartão (4.4) fundem-se nela — V7e (05 dez)
- 14 papéis de efeito por estilo (1.2.9): entrar, sair, premir, atenção, página, carrossel, parallax, som, háptica; Vidro calmo (Rise, Dim and shrink, Tick), Balões saltitão (Bounce in, Lip down, Pop) — V7e (05 dez)
- Escolha num componente = menu da biblioteca + «From the style» + «+ New…»; «set here ↺» para exceções por tipo — V7e (05 dez)
- Premir: Balões = Lip down (Squash opção); Vidro = Dim and shrink (hoje 3 % quase invisível) — V7e (05 dez)
- Novos presets: Bounce in, Bounce from its anchor, Shrink away, Squash, Wiggle, Pop page, Parallax soft; sons Pop e Boop (rascunho) — V7e (05 dez)
- Háptica só pelo serviço `buzz()`; as 6 cues de UI passam a papéis de som/háptica do estilo; canais e volume no 1.5 — V7e (05 dez)
- Abrir/fechar página: o painel zoom a partir do botão de origem e volta a ele; valores 0,42 s / 0,3 s julgados a olho — V7e; `.clinerules/30` §3.3 (05 dez)
- Modelos de página (1.2.8): 6 genéricos — Sheet page, Full page with hero, List page, Carousel page, Form page, AR screen; zonas com On/Off; parallax = efeito da zona Herói, default no estilo; separador partilhado «Templates» ao lado de Materials e Effects — V7e P2-P4 (05 dez)
- O conteúdo é sempre do domínio; as páginas escolhem modelo (cartão→Sheet; história/termo→Full; Explorar, Tu→List; Definições→Form; RA→AR screen) — V7e (05 dez)
- Efeitos no Unity: simples = USS transitions; vários passos = DOTween; abrir página = DOTween do worldBound; motor robusto no kit de efeitos (E1-E9; FX1 feito) — V7e; Refresh §10.2 4b (05 dez)
- Componente «Painel na parede» (wall panel) reutilizável na tab App, contexto mundo: âncora+linha, regra de tamanho, virar para mim, pinça/arrastar, esconder sob controlos — Dev V1f2 + V9 (05 dez)
- Botões e componentes: o conjunto de botões e painéis Playful decide-se uma vez e usa-se em todo o lado — Dev V1 (04 dez)
- Pele de componentes (contexto mundo): Premium vidro denso, Playful papel; a pele nunca muda regras — V9 (05 dez)
- Paleta de referência pequena por pele; papéis de sistema apontam para ela (Playful de 96-238 valores para paleta + escolhas) — V7 P1 (rec. A, 04 dez)
- Confirmação final da tab App com V1+V2 em telemóvel ao alto × Premium/Playful × claro/escuro — Refresh §10.3 item 6 (05 dez)
- Port da tab App (ThemeAsset, export_lab_theme.js, ThemeParity) só depois de o developer validar toda a tab — Refresh §10.2 (05 dez)

## Entrada e onboarding
- Ordem nova: arranque (≥1,2 s, sem botão) → consentimento → o teu estilo → a tua visita → boas-vindas do Azu → parede com painel da câmara → câmara a encontrar a parede; cinco toques até à parede — L3g (03 dez)
- Start: imagem da parede grande e viva, texto numa faixa da cor da página em rampa; Playful com duas colinas; sem mancha preta — L2f (02 dez)
- Start sem botão «Começar»; «Holds at least» 0,6-3 s (1.3.2) — L3g (03 dez) (substitui o botão da L2f)
- Consentimento: página própria calma; «Podemos recolher métricas de uso para melhorar a app?»; listas «Recolhemos» / «Nunca recolhemos»; Sim (verde, à direita) e Não (esquerda, tinta cheia) do mesmo tamanho; cor diz qual é qual — L3g (03 dez)
- Criança: o adulto decide primeiro (diz porquê: «Para menores de 13 anos, és tu quem decide.», 18 no modo estudo), depois a criança; depois O teu estilo = Playful e A tua visita = Divertido por omissão — L2f, L3g (L3h) (03 dez)
- Saber mais: três grupos curtos, interruptor e Fechar sempre à vista — L3d (03 dez)
- Olá: Azu maior, entrada em fases (barra, Azu, título, frase, botões 0-700 ms); deitado centrado; Olá → Escolhe por fases — L3d, L3e (03 dez)
- Quem explora: título segue o público (Especialista «Faz a visita à tua medida», Diversão «Pronto para explorar Lisboa?»), não o estilo — L3d (03 dez)
- Palavras que dizem cidade/data são da parede (WordTable parede > app > framework); framework sem cidade; PT em «tu» — L3d (03 dez)
- Câmara recusada: um foco (ícone+título), «Abrir definições» principal, «Explorar sem câmara» como texto — L3e (03 dez)
- Boas-vindas da parede: frase do Azu, porta recomendada a toda a largura («Fazer a visita · 6 min»), rota temática contornada, desafio do mês numa linha — L3e (03 dez)
- Ofertas e avisos um de cada vez; «Levas a visita contigo?» sai com On tap aberto e sem rede — L3e (03 dez)
- Escala de letra no tablet: títulos ×1,25, corpo ×1,2 (telemóvel ×1) — L3e (03 dez)
- Formatos: lado menor ≥600 = tablet; mais largo que alto = deitado; tokens por formato; um gestor para tudo o que aparece sem pedir (36 itens, aviso do sistema primeiro, depois um de cada vez) — L2e (02 dez)
- Hierarquia de entrada: perguntas do Escolher, áreas das Definições e secções do Explorar são listas de secções (registo de secções) — L2c (01 dez)
- Dev: a mesma entrada «Onboarding: Make it yours» — onboarding sólido, botão principal azul (Premium) / laranja com traço à mão (Playful), entrada Rise / Bounce in — V7d2 (05 dez)
- Entrada, Definições e Tu refeitas com a V7f depois do Ecrã RA — Refresh §10.3 item 4 (05 dez)

## Ecrã RA (barra, Mini/folha minimizada, guia, Azu, avisos RA)
- Barra: Dock dividido (guia ao meio com anel) por omissão; Pílula e Separadores ficam como opções — V1b C (04 dez); Dev «Dock parece bem»
- Botão IA na barra só é o botão IA normal; o Azu nunca entra na barra como botão extra: pode entrar dentro do botão IA substituindo a estrela (aro tracejado «larga aqui»), ou flutuar por cima — Dev V1b (04 dez) + V1f4 (05 dez)
- Azu por omissão em baixo à esquerda, a flutuar por cima da barra, nunca ocupa lugar; arrasto com encaixe na borda mais próxima; o autor escolhe a casa de partida (Flutuante em baixo à esquerda · No botão IA) — V1b G/H (04 dez), V1f2 (05 dez)
- Azu arrastado para cima do botão IA substitui a estrela; durante a fala o ícone mexe — Dev V1 (05 dez) + V1f4
- Painel do guia = folha fixa por cima da barra, sempre do mesmo tamanho e no mesmo sítio, aberto pelo botão IA (substitui o painel que se ajustava aos marcadores) — Dev V1 + V1f4 (05 dez)
- Painel do guia por agora = o menu de hoje (Começar/Continuar, Perguntar, Pergunta sobre a vista, o que a parede oferece); desenho completo na fase do guia IA — V1b H (04 dez)
- Linha de cima ao alto: pesquisa nas margens da barra, roda e botão RA à direita; filtros escondidos até abrir a pesquisa — V1b A (04 dez)
- Deitado: linha de cima centrada com pesquisa esticada, largura máxima ~620 (≈10 cm), linha e barra com a mesma largura; telemóvel deitado com barra em coluna à direita, controlos juntos junto à coluna — V1b (04 dez) + Dev V1 (opção A)
- Botão RA: cubo dentro dos 4 cantos da câmara (AR) / cubo sobre setas (3D); o mesmo cubo em todos os estados, o estado diz-se pelo ponto; um toque abre o painel «Estado da RA» (fecha só com toque); letras no ícone visíveis ≥32 px — V1b B/C (04 dez); 3D substitui o antigo em todo o lado
- Aviso com duas escolhas: uma linha (cinzento à esquerda, verde à direita), opção do Editor; Dev: texto mais claro («visitar com a imagem da parede, sem localização RA»), possível «Keep AR on» verde — V1b B (04 dez)
- Dev: ícone de aviso RA constante com pulso lento quando vivo e piscar mais forte em aviso/erro; avisos de ≈5 s — V1 comments (04 dez) (a confirmar; ver Abertas)
- Definições › RA: grupo «RA» (Câmara · Foto da parede) dentro de «Na parede» — V1b (04 dez)
- Ordem de avisos: um de cada vez; oferta do guia afasta-se enquanto a dica AR está à vista; sem AR ≠ sem câmara (mantêm-se as duas); começa sempre por «a procurar» e toca «encontrada»; sem AR nunca «Turn on the camera»; «longe demais» esconde os marcadores, os outros avisos mantêm-nos — V1 §rec. (03 dez)
- Estados AR: à procura (4 cantos respiram, frase aos 3 s), encontrada (cantos abrem, só visual), perdida (razões: lado, escuro, rápido, longe; «Um passo atrás» é aviso próprio; a reencontrar 4 s), parede plana sem RA (foto arrastável, mínimo 45 % da altura) — L3f (03 dez)
- Mini (folha minimizada) fica NO LUGAR da barra principal por omissão; X fecha e a barra volta; «por cima da barra» = opção no Editor — V1f2/V1f4 (05 dez) (substitui V1b «folha pequena acima da barra»)
- Um só Mini com duas faces (cartão e guia); o dock deixa de ter Mini de parede; o mini leitor da L2c funde-se nele — V1f2, Dev V1f (05 dez) (substitui L2c §4)
- Mini = linha 1: X · foto+nome (tocar = abre no ecrã) · cápsula do guia + −10 s (à direita do título, longe do X) · «pôr na parede» (minimizado) ou ⌄ (na parede); linha 2: legenda compacta só quando o guia fala — V1f4, Dev V1f2 (05 dez) (substitui cápsula «à esquerda» da V1f2)
- Legenda ao vivo (2 linhas, largura toda, margens pequenas) substitui a linha «Azu is telling…»; sem legendas, a linha do lugar; ⌃ sai da cara do guia — V1f2, Dev (05 dez)
- Cápsula do guia = um componente (cara do Azu, onda ao falar, anel = progresso da visita, toque = pausa/continuar, −10 s) usado no Mini, no botão IA; pode vir a dar para o tablet — V1f2 (05 dez)
- «Por cima da barra» (opção): a cápsula vive no botão IA; −10 s e legenda ficam no Mini; botão IA mantém o anel durante a visita — V1f2/V1f4 (05 dez)
- X com guia a falar → folha pequena «Stop the visit?» [Continue the visit] [Stop] sem bloquear o ecrã; guia calado → fecha logo; o aviso de 5 s com «Continue» passa a opção; `D.guide.stopUndo` por omissão «Ask first» — V1f2/V1f4, Dev V1f (05 dez) (substitui «X para e fecha»)
- Caixa da imagem: o Mini mostra uma caixa extensível quando o passo do guia aponta para um bloco com imagem/vídeo, até ao passo seguinte; toque abre o cartão a meio nesse bloco; automática, sem marca por bloco — V1f2, Dev V1f (05 dez)
- O que fica por baixo de um controlo aberto esconde-se (nomes, marcadores, etiquetas, ponteiros); a âncora do tablet nunca se esconde — V1b H, V1f4 (05 dez) (substitui V4 #3 «sobe com linha fina»)
- Cabeçalho do cartão: X à esquerda (fecha e para o guia; com guia a falar pede confirmação), Ecrã ‖ Parede ao meio, ⌄ à direita (minimiza, guia continua); deslizar para baixo = minimizar — V1b E, `.clinerules/30` §3.4 (04-05 dez)
- Ícones Ecrã/Parede: «ecrã com cartão» / «alvo com seta» (cena no mundo) — V1b E (rec. A, 04 dez); Dev pediu mais claro («world scene») e o ícone «pôr na parede» mais claro — V1 comments, V1f4 (04-05 dez)
- O botão Ecrã ‖ Parede mais suave; linha de topo do cartão mais minimalista e leve — Dev V1f2 (05 dez)
- Mini mostra pausa sempre que o guia fala (não só numa visita) — V1b E (04 dez)
- Modos de ver: Premium = painéis de vidro denso; deitado, tablet — folha lateral, carril, colunas; Mini leitor no tablet — L2e (02 dez)
- Dev V1: ordem X · toggle mundo/ecrã · minimizar bem; toggle mais suave — V1 comments (04 dez)
- Editor: compositor do ecrã RA em App › AR screen and camera (posição da folha, Azu, painel do guia, sítio da cápsula); conteúdo do Mini no 4.1 — V1f4 (05 dez) (substitui 1.3.4 «Mini player's place»)

- **Dev 06 dez (confirmação A+B):**
  - o botão ✦ (IA) vive sempre na barra principal (Explorar · ✦ · Tu), nunca sozinho num canto; as maquetas partem do Lab com as recomendações finais;
  - os painéis RA saem do botão RA e voltam para ele; enquanto um está aberto, o botão RA fica selecionado (automático);
  - pesquisa: o ícone dos filtros está sempre no campo (perdeu-se numa versão);
  - Definições: o ícone é uma roda dentada, não o sol.

## Conceitos e palavras (glossário, 04 dez)
- Casa completa: `proj_guides/_4.12_Decision_Sheets.md` (secção do glossário). Resumo: **Sobre ⓘ** (o On tap abre o cartão em Sobre: título, Ficha técnica, estado, «Sabias que?»); secções do cartão **Sobre · Ler · Ver · Histórias · Jogar · Visitar**; **História** = só narrativas em passos, título próprio + etiqueta **Verídica · Lenda · Insólita · Imaginada**, alcance lugar/vários/zona/parede; «Curiosidade» só no «Sabias que?»; **percurso** com **paragens** (sai rota/volta); o guia = «com o guia» / «Conta-me» com **passos**; «visita» = o teu tempo na parede; sempre «tu» — Dev + Arq (04 dez)

## Cartão (blocos, média, na parede)
- Cartão deitado: folha lateral/centrada, altura Half/Full não aplicável deitado; Opens at Peek deitado abre sempre o painel — V1 (03 dez)
- Blocos: nome do visitante por tipo de bloco (sem nomes do Editor), linha de rótulo por bloco, Open Row words, faixas de swipe — P6.1 (23 nov)
- Os blocos configuram-se só no cartão (cada bloco já tem pré-visualização e página); a parede mostra o mesmo cartão — V1f2 C (05 dez); Dev pediu uma casa só por bloco (preview + página inteira) — ver Abertas
- Cartão na parede = o cartão do telemóvel inteiro (390 px de desenho) escalado como imagem, no contentor do mundo; texto M fixo; só a largura muda as linhas — V1f2/V1f3/V1f4 (05 dez)
- Tablet/painel = só pele do estilo (Premium vidro denso 88 %/92 % [valor pré-V7d2]; Playful painel desenhado à mão); ligado ao marcador por uma linha — V1f2, V1f4 (05 dez) (substitui Painel vs Leque da V1b F: Leque/Painel e `D.guide.cwForm` saem)
- Tablet sem cabeçalho, sem barra do cartão, sem botões, sem pega; imagem do herói até à borda (sem margem); Premium aresta fina com volume e luz, Playful moldura à mão — V1f3/V1f4, Dev V1f3 (05 dez)
- Controlos do tablet vivem no ecrã (o Mini no estado «na parede»): X · lugar (tocar = ecrã) · Ecrã‖Parede/⌄ — V1f3 C (05 dez) (substitui cabeçalho X·Ecrã‖Parede·⌄ no tablet da V1f2)
- Barra de secções do cartão: nenhuma na parede (o tablet rola pelos blocos; secções = tocar no lugar → ecrã) — V1f3 §1 D (05 dez)
- Gestos do tablet: pinça (tamanho), arrastar, rolar, duplo toque repõe; depois de mexer só aparece «Back to its place» no ecrã — V1f3 §2 (05 dez)
- Com o guia: o tablet rola até ao bloco contado; frase acesa no bloco só quando o passo lê o texto do bloco (2 de 12), legenda sempre na 2.ª linha do Mini — V1f3 §4 (05 dez) (substitui legenda dentro do tablet e a opção «linha/palavras/ambas»)
- Dev: andar pelo cartão como no cartão normal (scroll), sem tamanho de ecrã por bloco — Dev V1f3 (05 dez)
- Ecrã do tablet: cartão fixo; a 20 % as letras são pequenas, o visitante aproxima-se ou faz zoom direto — Dev V1f2 (05 dez) (substitui limite inferior 40 %/55 %)
- Ações do cartão (Story/Guia/Guardar/Media) no On tap mantêm as cores por papel — L3b (02 dez)
- Média: 3D é um componente único (cartão, ecrã inteiro, na parede só gira em torno do eixo); 360 com arrasto; modelo stand-in do azulejo até haver modelo patrimonial — P5.1 (22 nov)
- Biblioteca: os stand-ins 3D e o quarto 360 e a voz ElevenLabs em revisão ficam como rascunhos aprovados para o Lab — P5.3 (22 nov)
- O Lab média = só rascunhos baratos; sem finais nem rigor histórico — memória (prototype-media-drafts-only)
- Cartão Half: foto domina, sobretítulo com realce de pincel (Playful), estrutura igual nos dois estilos — V7d2 (05 dez)

## On tap
- Premium ao tocar = Leque; Playful = cacho de balões; propriedade `onTap` em cada estilo (sai o mapa de domínio) — L3b, V2, V8 #11, V7d2 (05 dez)
- Corpo é a primeira linha de Compor e nunca muda sozinho; opções impossíveis ficam a cinzento com a razão — L3b §1 (02 dez)
- Rodar o telemóvel nunca muda o corpo; o painel desliza para dentro do ecrã — L3b §2 (02 dez)
- Balões: um só fio principal do marcador ao balão principal; pequenos amarram-se ao fio, tamanhos ligeiramente diferentes — L3b §3 (02 dez)
- Cores: pequenos balões = cores de papel (História céu, Guia sol, Guardar coral, Multimédia menta, Jogar uva); «Cor do corpo» no balão principal — L3b §4 (02 dez)
- Imagem em todas as receitas enche a moldura; marcador visível e selecionado (cor da categoria + anel); todas as Linhas com todos os corpos; botão aberto/escolhido mais forte — L3b §5-8 (02 dez)
- On tap deitado: Premium Fan-out numa só peça larga; Multimédia aberto substitui a frase pelos tipos — L3e §6 (03 dez)
- Virar para mim: um só slider 0-90° (0 = no plano da parede, 90 = sempre para a câmara), por omissão 30°, é um teto de rotação, partilhado pelo On tap e pelo painel na parede, guardado em App › 1.3 On tap — V1f2/V9 (05 dez) (substitui `Facing` Wall/Phone e `TAP_DECL.hinge_deg`)
- «Line at most» do On tap passa a linha da classe Painel (sai de 2.7) — V9 (05 dez)
- On tap = conteúdo do mesmo painel na parede (world container); final em V2b — V9, Refresh §10.3 (05 dez)
- V2 recomendações (rec., V2 ✅ → V2b): leitor «Go see it» esconde-se enquanto o On tap está aberto deitado; «No corpo» a cinzento em Balão; no Leque só Cartão se escolhe; a pílula vai sempre ao primeiro botão; a imagem voa já dentro da peça; texto L/XL → etiquetas uma linha por baixo — V2 (04 dez)
- Orçamento da Vida da parede passa a valor editável; índice sem linhas repetidas (só em Performance e 7.2); cena «Wall Life · how many at once» no Ask Azu — V2 B (rec., 04 dez)
- Vida da parede = 7 tipos como registos (Repintar, Animação plana, Peça com dobradiça, Agente num caminho, Partículas, Pontos de luz, Convidado no ecrã) com 3 níveis Baixo/Médio/Alto — L3f §4 (03 dez)

- **Dev V2 (04 dez), as notas dele (perdidas até 06 dez; ganham sobre o resto da secção):**
  - botões: no máximo 4-5, numa só linha; ordem **Guia · Sobre · Média · Guardar**; o botão «Story» acabou (glossário: **Sobre ⓘ** abre o cartão); confirmar qual o principal (Guia em vez de Sobre?) e o que abre um toque na imagem/painel;
  - **Média abre uma 2.ª linha no mesmo painel** (Then & now, Galeria, 3D, 360) com um «funil» translúcido ou separador com linha por baixo a juntar os sub-botões, ↑ recolhe; Média fica selecionado e os outros botões principais continuam ativos; nunca abre outra página;
  - **sai o painel «2.8 km · Go see it»** do On tap (demasiado forte; os links vivem no bloco Visitar do cartão);
  - a linha guia na cor do painel; o contorno do marcador (categoria) não se mexe;
  - a etiqueta é clicável → On tap; toque no modelo 3D / região também abre;
  - Playful: os balões pequenos abraçam o principal de forma assimétrica até à foto, linhas curvas naturais; experimentar um leque em arco para o 2.º nível; tamanhos proporcionais (também nos outros corpos);
  - guardado = coração cheio (vermelho no Playful; Premium a decidir); sombra irregular atrás do texto (ver custo);
  - tirar o Azu a espreitar: um só modelo do Azu; a vida da parede depois.
- **Dev 06 dez (confirmação A+B):** «toda a crítica ao On tap para onde foi?»: o On tap só se mostra na V2b (domínio próprio, dentro do world container); as outras páginas não o mostram.

- **Dev 06 dez (V2b maqueta):** o On tap usa os elementos da tab App: o botão «selecionado» vem do componente (só contorno, ou cheio/invertido como o Guia? → decidir na tab App, não no On tap); os balões do Playful com o material Balão (volume, brilho, lábio, vida), nada mate; «carregar num botão abre uma linha por baixo, o botão fica com estilo de separador e uma linha/sombra envolve a 2.ª linha» = um componente novo da tab App (1.2.4), não um desenho do On tap.

- **Dev 06 dez (V2b2):**
  - «Linha que abre» = opção B (sublinhado) com DUAS linhas: uma curta debaixo do botão (Média) e outra longa a toda a largura da tabela; regra geral: a sub-linha logo debaixo do seu botão, botão + sub-linha levantados (z por cima de tudo), podem tapar os vizinhos (o About continua tocável se visível); alternativa a experimentar: abertura radial ao lado, rotação e distância ajustadas ao espaço;
  - escolher um média NÃO muda a imagem do painel do On tap (sem tocar dentro do painel: complexidade a mais); abre como hoje;
  - o realce «tinta atrás das letras» no balão principal é uma elipse a computador: tem de ser pintado à mão;
  - o Playful escuro continua «desenhado a computador»: a causa está no estilo global (tab App), não no On tap.
- **Dev 06 dez: pausa no design dos domínios até a tab App estar feita e validada** (Playful à mão em TODOS os elementos, claro e escuro). Continuam os motores (Unity do tema, estrutura do world container); os builds V2b e V7g esperam.

## Parede e mundo (marcadores, etiquetas, LOD, world container)
- Um world container / «Painel na parede» para On tap e cartão na parede (outros depois); conteúdo com a sua largura de desenho, escalado inteiro — V9, Dev (05 dez)
- Tokens do mundo: tabela por classe de peça (Painel, Azu+balão, Marcador, Etiqueta, Linha, Remendo) com Virar, Tamanho, Cede a, Esconde sob controlos; casa = parede, 2.5 renomeado «No mundo» (opção B); App só tem predefinições do código — V9 §2, Dev (05 dez)
- Escada de prioridade: Painel aberto › Azu › Marcadores › Etiquetas; Linhas e Remendos nunca se mexem; um só solver de lado livre e uma só faixa livre — V9 (05 dez)
- Tamanho do painel: 60 cm reais, entre 20 % e 60 % da largura do ecrã, conteúdo desenhado a 240 px escalado; chão 20 % com pinça (alternativa 45 % rejeitada); linha passiva «legível até ~1,1 m» — V9, Dev V1f2/V1f3 (05 dez)
- Tamanho do marcador: cm por nível com mínimo 44 px em ambos; desempate «menor prioridade cede» nos dois — V9 §5 (rec., 05 dez)
- LOD fica por distância nos marcadores (Unity, sessão 7 dez); sem LOD novo para as outras classes — V9 (05 dez)
- Linhas (fio do cartão, On tap, linhas guia) → um componente de linha, pele no estilo, comprimento na classe — V9 §4 (05 dez)
- Migração: `D.wall.world` no Lab, `WallConfigData.world_classes` no Unity; 9 duplicações, passos W0-W10, 12 decisões — plano `WC_world_container_plano.md`; a validação dele antes de qualquer código — Refresh §10.2 (05 dez)
- Dev: possível «wall settings» na tab App (tokens de direção, tamanho, LOD, prioridades), estudo sem prioridade — Dev V1f3 (05 dez) → V9 (resposta B)
- Marcadores: nomes de tamanho fixo no ecrã (como no Lab); um nome sob painel aberto esconde-se (V1f4) — V4 #1, V1f4 (04-05 dez)
- Selo de estado nos marcadores ligado nos aspetos pequenos; nível apagado = aspeto por omissão + aviso nomeado no Editor; LOD afinada na sessão de 7 jan; 2.5 Deslocamento vivo no Lab — V4 #2,#4,#5,#8 (rec., 04 dez)
- Etiqueta do modelo 3D respeita as zonas a evitar — V4 #7 (rec., 04 dez)
- Contraste: a ferramenta do Lab deve medir o pior caso, não o melhor — V4 #9 (rec., 04 dez)
- Em XL a coluna da barra mostra só ícones — V4 #10 (rec., 04 dez)

- **Dev 06 dez:** no Playful as etiquetas da parede levam a bolinha de cor da categoria do lugar (é categoria, não estado; os pontos de estado continuam proibidos) — confirmação A+B

- **Dev 06 dez (world container, a confirmar a forma):** o contentor tem os configs gerais (faixa, ordem de quem cede, escala, teto por omissão, esconder sob controlos, legibilidade) e cada cliente (Azu e balão, marcadores, etiquetas, painel na parede, linhas, remendos) configura os seus valores no SEU domínio, herdando a omissão do contentor (célula vazia = omissão, como as células do Tema); nunca ir a outra tab para configurar o Azu. Recomendado: 2.5 «In the world» = só as regras gerais + uma tabela só de leitura «quem usa e o que muda» com › para cada cliente; cada cliente ganha uma parte «In the world» no seu nó (Azu → 7.1; marcadores → 2.4; etiquetas → 2.3; painel → 2.7 On tap e 4.9; linhas → onde vive cada linha; remendos → 3.1.4). Muda a decisão 6 do WC e o passo W4; a ordem de quem cede continua uma só, no contentor.

## Tempo
- Controlo do tempo aberto em baixo empurra o Azu para cima; o painel do tempo é uma folha como o Mini — V1b H (04 dez)
- O painel do tempo aberto no tablet não esconde os nomes: sobem com linha fina (rec.; a V1f4 prefere esconder sob folha) — V4 #3 (04 dez) → ver Contradições
- «Tempo em palavras simples» e distâncias em metros/passos como traços de público — L2c §7 (01 dez)
- Pendentes Unity do tempo: ordem do 3.3.1, linha «The axes», looks da hora do dia, dono do `time.grows`; M4 pele à espera da validação — Refresh §10.2 (05 dez)
- Não foram encontradas páginas de design_review dedicadas ao Tempo; verificar `_4.12` / decisões M4

## Guia e voz
- Guia = centro da app; anel do botão IA mostra o que ele faz; Azu com voz mexe quando fala — V1b C, Dev V1f (04-05 dez)
- Uma só folha de minimizar: a do cartão, com ou sem guia a falar; a legenda é a linha de baixo; sem «Azu is telling…» — Dev V1f, V1f2 (05 dez)
- Visita: 12 passos, 10 com frase escrita para a visita, 2 que leem o texto do bloco — V1f3 §4 (05 dez)
- Conteúdo do painel do guia = menu de hoje até à fase do guia IA — V1b H (04 dez)
- Velocidade do guia: 6 segmentos 0.5×-2× contra o kit (2-5): tirar 0.75× ou lista, quando o M5 chegar — V3 #12 (rec., 04 dez)
- Voz do guia: lines novas renderizadas sem perguntar; só Ryan · Duarte desde 2026-11-27 — memória (render-guide-voice-lines-by-default)
- O tom do guia nas ligações das visitas e introduções: caloroso, nunca «Agora + nome do bloco» — memória (guide-words-warm)
- Onde a visita toca (Tablet · Balão) fica no Guia 7.2; tablet e balão são formas do estilo — V1f2 (05 dez)
- Tour: «Azu» fala por público; «Returning visitor» deixa de ser perfil — scope_bar_1 (20 nov)
- Primeira dica depois do arranque um passo depois; abertura não inicia o ritmo; «Fun» numa parede Solemn = 0 dicas Fun — scope_bar_10 (22 nov)
- Dica do primeiro uso (arrastar o Azu) sobre a barra → entrar no botão IA — Dev V1 (05 dez)

## Definições, Explorar, Tu
- Definições = coluna de 560 ao centro mesmo no tablet; duas colunas só depois do piloto — V3 #3 (rec., 04 dez)
- Segmentado demasiado estreito passa a lista (todos os tamanhos); «Português» sem «(Portugal)» quando há só um português — V3 #1-2 (rec., 04 dez)
- «Novo visitante» pergunta no sítio (sem diálogo); acertar o bloco Unity (TsDialog → no sítio); a app recomeça após «Começar de novo» — V3 #4 (rec., 04 dez; L2d)
- 15 linhas «Remembers» numa secção fechada no fim do 1.3.3; Transferências / Som do lugar dentro dos seus itens — V3 #5-6 (rec., 04 dez)
- Tu deitado: painel em coluna esquerda, lista e Definições ao lado; fichas das categorias seguem a Pesquisa; frase própria «Ainda não há lugares para ver aqui.»; «Em breve» sem câmara abre por cima de Explorar escurecido — V3 #8-11 (rec., 04 dez)
- Selo «Em breve» não aperta o nome do lugar — V3 #7 (rec., 04 dez)
- Explorar: 1, 2, 2, 3 colunas por formato; 6.5 Explore and Find com secções dos domínios (Places, Routes, Games, Moments, Stories, My list) — L2e, V7 (rec.) (02-04 dez)
- Estilo e público separados no perfil; Definições mostram o estilo escolhido — scope_bar, V7d2 (nov-dez)
- Tab 6 (Explorar e Procurar) + resto da tab App em V7g — Refresh §10.3 (05 dez)

## Inquéritos e estudo
- Instrumentos do estudo: código de sessão legível (ex. K7M-3PQ) em Definições › Ajuda e sobre, barra de pré-visualização e em cada evento; um ficheiro por sessão (JSON por linha); sem consentimento nada se escreve — L2e §3 (02 dez)
- Lista de eventos v1: sessão, consentimento, perfil, cartão (tempo e blocos), visita, tempo, pesquisa, estado RA e tempo de frame, marca do investigador, coisas sem pedir, erro — L2e §3 (02 dez)
- Consentimento PT com «tu»; adulto diz sim; criança leva ao responsável e depois ao assentimento; modo de estudo (18) — L2e/L3g (02-03 dez)
- Inquéritos (SUS-PT, UEQ-S PT, saída, contexto, conhecimento): conteúdo decidido na semana antes dos testes; motor pronto; M13c com o PUB — Refresh §10.5 (05 dez)
- Licenças em falta avisam, nunca bloqueiam — memória (licences-are-warnings)

## Editor (topo, linhas, índice)
- Editor rápido: modos (barra de âmbito), declarações no código, sinais passivos; nunca botão de exceção por campo — memória (editor-fast-no-per-field-clicks)
- Edição no sítio: lista = o seu acordeão; opções dentro do elemento que configuram; sem tabelas-resumo — memória (editor-edit-in-place)
- Nomes, não ids, em avisos, notas, popups e dropdowns; texto de ajuda agnóstico da app — memória
- E1 Topo do Editor arrumado ✅ — Refresh §10.3 (05 dez)
- Barra de âmbito Editor: cinco dimensões, cada opção com o seu valor, preview partilhado com as Definições; «varies» em cada linha que varia (ponto onde a palavra não cabe) — scope_bar_2-12 (20-22 nov)
- Compositor do ecrã RA em App › AR screen and camera; 4.x «On the wall» (tamanho, linha, filtro de importância `tags.imp` por omissão = Tells do visitante); `D.guide.miniCtl` → 4.1; ref do slider «Virar para mim» no 4.x — V1f2/V1f4 (05 dez)
- «Guide button side» e «The visitor may move Azu» → App — v7f_items (05 dez)
- Editor 2.5 «No mundo» com tabela de classes primeiro, depois LOD·Zoom·Deslocamento — V9 (05 dez)
- Aviso/notice Essenciais do estilo; uma só célula por valor; um Undo — V7d2 (05 dez)
- Auditoria/lab: o `render_index.py` verifica cada chave do índice; Plano Lab→Unity separador só de leitura — L2c (01 dez)
- Escolhas por omissão: «Opens at», altura Half/Full deitado ficam só com ajuda — V1 (03 dez)
- Sem botão por campo; texto guia por elemento; contagem de cliques — memória (editor-*)

## Unity (planos aprovados)
- **World container aprovado (Dev 06 dez): as 12 recomendações do `WC_world_container_plano.md`.** W0 (kit) já; W1-W10 depois da sessão de 7 dez; nada nos marcadores antes. Página `AsnaFkC2V1NZrMkGhpb1WS`.
- **Build/sessão do tablet adiada (Dev 06 dez) para o fim da semana de 7-11 dez.** O Unity avança já: tab App + elementos globais, depois a entrada até ao ecrã RA; o On tap e o tablet no mundo depois do world container. Plano APPU aceite com as recomendações; o aspeto aplica-se já (estilos aprovados), os acertos da 2.ª passagem A+B entram depois como correções.
- **APPU-1b (06 dez, Arquiteto):** contraste do acento do Balões (marigold) medido pelo papel: on-accent sobre accent ≥ 7, accent-text ≥ 4,5 (regra de texto `30` §3.5); o Balões nunca pinta palavras com `--ts-accent`. Famílias de etiquetas no Playful claro (chrome = system) e contagens fixas do `EditorRowDrawersTests` → passo 0 da APPU-2. Linhas da V7 sem armazenamento no Unity ficam "planeadas M2.1" (sem `field`); `ap:adds` = LAB. `design.json › themes` (premium, playful; vazio = o do tema).
- **Prioridade Unity (Dev 06 dez):** 1) tab App e todos os elementos globais (tokens, estilos, materiais, componentes, efeitos, modelos); 2) a entrada da app até ao ecrã RA; 3) o topo do Editor (E1) no Unity. Plano primeiro, para ele confirmar.
- Sessão no tablet segunda 7 dez; DeviceBuild no próprio dia; FULL verde a 05 dez (4211/0) — Refresh §10.2 (05 dez)
- Ordem: motor (M3c, M3h, M3k, M4, M5 voz/Ask, M13) antes de peles; peles M2b4-6 e On tap só depois da V7d — Eficiência #6/#8 (04 dez)
- Port da tab App depois de validada; motores novos parados até aí — Refresh §10.2 (05 dez)
- World container: plano pronto, só depois da validação dele — Refresh §10.2 (05 dez)
- Kit de efeitos de UI: plano aprovado E1-E9; FX1 feito (1dae136, só galeria); E3-E9 depois de segunda — Refresh §10.2 4b (05 dez)
- Views Unity: MiniPlayerView (estado OnWall), GuideCapsuleView (anel Painter2D, onda pelo nível da voz), CardOnWallView/WallPanelView em UIDocument world space, WallPanelSizeRule/TurnRule/WorldSpotRule/ScreenBandRule — V1f2/V1f3/V9 (05 dez)
- Linha à mão → sprite 9-slice (mesmo SVG rasterizado); sem shader; nuvem/deriva = material UI Shader Graph (spike) — V6, V7d2 (04-05 dez)
- Pontas soltas: M3c fora do `builtBlocks`; marcadores pequenos sem RA; Adaptive Performance depois de 7 dez; fixar GUIDs dos grupos de voz; FULL PlayMode em grupos ≤15 min — Refresh §10.2 (05 dez)
- Escala de testes: funcionalidade por ronda, CORE a cada 4-5, FULL a cada 12-15 ou véspera de build — Refresh §10.6 (05 dez)

## Abertas (por decidir ou por confirmar)
- Página V7d2 construída (`QQw9Lt5ijXNe5MQw3x16a1`): 4 colunas Premium/Playful × claro/escuro, aberta para ver — Refresh §10.4
- Tablet com a imagem até à borda ainda não construído (→ V7f2) — V7d2 (05 dez)
- V1f4: «linha de cima escondida nos estados da parede?» (fica, salvo colisão) e ícone «pôr na parede» mais claro — V1f4 (05 dez)
- Dev V1f3: reutilizar o cartão do Mini como base do tablet (diferença?) e símbolo de ecrã no tablet — comentários por responder (05 dez)
- Dev V1f2: um só lugar por bloco para preview + página + flags Mini/mundo (em vez de secção «On the wall» a repetir blocos) — pendente (05 dez)
- Dev V1f2: botão de pausa e −10 s no tablet, legendas como opção no Editor — substituído pela V1f3/V1f4 (tablet sem botões); confirmar
- Dev V1: tamanho fixo do painel do guia (resolvido: folha fixa); Azu «dentro do botão IA» vs «flutuar»: resolvido; avisos RA com «X/OK» e pulso do ícone: por confirmar
- Dev V1: botões de bloco anterior/seguinte no tablet — retirados na V1f3 (sem botões); confirmar
- Abrir página 0,5 s vs ~0,3 s; premir no Vidro quase invisível; LitMotion reavaliar depois de segunda; cubic-bezier duplicado — Refresh §10.2 4b / V7e
- V7d3: ~60 looks de domínio + 12 verificações JS + album.js; Aurora como material; Balão como material escolhível; Foco e Nível de movimento → 1.5 — Refresh §10.3
- V7d2: 11 itens da lista de construção por fazer (Balões escuro opaco, vidro 82 %, linha à mão, rotação, cores, etiquetas tingidas, pincel, tablet, chip+Essenciais, looks locais, material Balão) — V7d2 (05 dez)
- V2 (9 pontos), V3 (12 pontos), V4 (10 pontos): recomendações dadas; V2 → V2b; V3/V4 absorvidas pela V7f/V7g — confirmar item a item
- V2b On tap final (dentro do world container); Palavras; Histórias, secções do cartão e Explorar — Refresh §10.3 item 8
- Minutos dos tours de uma só fonte; 3.ª parte funda do Torreão — Refresh §10.5
- Tabela de testes Lab: vermelhos pendentes (test9t, 11l, 11z, 10p, 10i/10j, 10x) e 1410 «NO EFFECT» do auto-teste — Refresh §10.3
- Variantes (tablet/deitado) e confirmação final de combinações: feitas no Unity — Refresh §10.3 item 9

## Contradições entre páginas (o que ganha)
- V7d2 «etiquetas sem pontos» vs Dev 06 dez «bolinha da categoria no Playful» → ganha o Dev 06 dez (a cor da categoria é um ponto; estado nunca).
- Mini «acima da barra» (V1b) vs «no lugar da barra» (V1f2/V1f4) — ganha V1f4
- Cápsula à esquerda (V1f2) vs à direita do título (Dev V1f2, V1f4) — ganha V1f4
- Painel/Leque escolha do Editor (V1b F) vs forma vem do estilo (V1f2, V9) — ganha V1f2/V9
- Limite de tamanho 40 %/55 % (V1f2) vs 20-60 % + pinça (Dev V1f2, V9, V1f4) — ganha V9/V1f4
- Cabeçalho X·Ecrã‖Parede·⌄ no tablet e barra do cartão (V1f2) vs tablet sem botões, controlos no Mini (V1f3/V1f4) — ganha V1f4
- Dois botões Ecrã e Parede + cápsula (V1f3) vs um só «pôr na parede»/⌄ (V1f4) — ganha V1f4
- Nome sob painel aberto sobe com linha fina (V4 #3) vs esconde-se (V1b H, V1f4) — ganha V1f4
- Vidro claro 88 % (V1b, V7c, V7d) vs 82 % (V7d2); Balões escuro vidro navy 66 % (call 10) vs opaco (V7d2); contorno Gerado (V7d) vs Traço à mão (V7d2); principal Cobalto vs Marigold (V7d/V8) — ganha V7d2
- Nomes na parede placas escuras (V1b D) vs mesmo vidro (V6/V7d2) — ganha V7d2
- Mini leitor à parte (L2c §4) vs um Mini com duas faces (V1f2) — ganha V1f2
- Níveis «Lab a 100 %» / «80 %» / «pronto quando decidido» vs tabela 100/90/80/70/60/30 (Eficiência) — ganha a tabela

## V7f2 (05 dez, construída no Lab; rec. até ao OK)
- Tabela de classes do mundo `D.wall.world` (Painel, Azu+balão, Marcador, Etiqueta, Linha, Remendo) em Marker Config › 2.5 «In the world», cada classe uma linha recolhida; «Cede a» só leitura — V7f2 (rec.)
- Uma faixa livre `worldBand` (substitui wallLabelBand, wallUnderSheet, tapBand, wtTopBand/wtFootBand) e controlos abertos `WORLD_CONTROLS` (Mini, folhas, painel do guia, pop-out, pergunta de parar, dock, palavras do guia) — V7f2 (rec.)
- Um solver `wpSpotSolve` para o On tap e o tablet; o do balão do Azu (wtHomeSolve) fica para a ronda seguinte — V7f2 (rec.)
- Escala única do painel (60 cm ↔ 390 px) com piso de toque de 44 pt para o On tap (no telemóvel fica sempre a 0,92) — V7f2 (rec.; pergunta)
- Tablet: página de 560 px de desenho; um dedo rola, dois dedos/rato movem e redimensionam, duplo toque repõe; esconde-se só quando um controlo lhe tapa o meio — V7f2 (rec.)
- Linha de história contada (r:) no tablet: as palavras por baixo da abertura do bloco História, frase acesa (no Unity abre a página da história) — V7f2 (rec.)
- Nó novo 4.9 «On the wall» antes do 4.8 Test (numeração a decidir) — V7f2 (rec.)
- Tamanho do marcador: só dados (min 44 px na classe; cm por nível em 2.2), sem desenho novo antes da sessão de tablet — V7f2

## V7d3 (05 dez, limpeza dos estilos; rec. até ao OK)
- Um domínio nunca pergunta em que estilo está: usa um componente, um material ou um token de papel, e o estilo decide; ratchet em `tools/theme_ratchet.py` (seletores `.ts-style-` fora de components/ e verificações de estilo nos scripts dos domínios: só descem; ficam 10 e 4, todos do On tap e do serviço de efeitos) — V7d3 (rec.)
- Peças sobre a câmara: partes do material Vidro que o estilo veste (`--outline` toggle e Mini, `--straight` pesquisa e barra, `__item`/`__pick` o escolhido do toggle); peça sólida elevada `--lip`/`--lip-s`; moldura do tablet `ts-mat-frame` — V7d3 (rec.)
- Colinas da entrada = forma em components/shapes.css, mostradas pelo token `--ts-hills` (0 Premium, 1 Playful); linhas na parede por papel: `--ts-wall-string` (fio do balão, linha do On tap) e `--ts-wall-route` (rota, faixa da parede, boas-vindas) — V7d3 (rec.)
- Álbum = conteúdo: «Só Diversão» (público Fun) por omissão, nunca pelo estilo (substitui «Só Playful») — V7d3 (rec.)
- Aurora = opção do material Vidro (Materiais › Vidro › Aurora, ligada por omissão; sai a opção do Painel); por agora aplica-se aos painéis do guia em todos os estilos, como antes — V7d3 (rec.; pergunta)
- Balão = material escolhível por componente (classe `ts-mat-balloon`: face do balão, linha e lábio do estilo); omissões iguais (Balões → Sólido) — V7d3 (rec.)
- Anel de foco e Nível de movimento passam para 1.5 Política › Acessibilidade e movimento (índice: `moved`, ids mantidos) — V7d3 (V8 #9, V7 #7)
- Um solver: o lugar do balão do Azu vem do wpSpotSolve, os pés do Azu como obstáculos por candidato (substitui wtHomeSolve próprio) — V7d3 (rec.)
- Linha do tablet: chips e nomes de modelos que ela cruza escondem-se; nomes da parede afastam-se dela (a escada) — V7d3 (rec.)
- Aresta do tablet Premium: 1 px de vidro denso + aro + luz no topo + sombra (≤ 3 px visíveis, sem margem branca) — V7d3 (Dev V7f2)
- Linha de história contada no tablet: fica como substituto do Lab sob o bloco História; no Unity o toque abre a página da história — V7d3 (Dev V7f2)
- Aurora = só uma opção do material Vidro; Balões escuro fica opaco, sem Aurora (resposta à pergunta da V7d3) — Architect (05 dez, V7g0)

## V7h1 (06 dez, comentários da confirmação A+B construídos no Lab; rec. até ao OK)
- Barra principal fica com o On tap aberto (Explorar · ✦ · Tu): o ✦ nunca fica sozinho num canto; a linha de cima cede o topo ao leitor do On tap; formas do On tap ao pé ficam acima da barra — Dev 06 dez (V7h1)
- Painéis e avisos RA saem do botão RA com o papel de efeito «A panel enters» do estilo (Vidro: Grow; Balões: Bounce from its anchor), centro no botão; voltam a ele com o mesmo preset ao contrário; botão RA selecionado enquanto aberto (também no Vidro, anel por cima do volume) — Dev 06 dez (V7h1) (substitui os keyframes locais arPopIn/arPopOut)
- Filtros sempre no campo de pesquisa (ecrã RA e Explorar): perdeu-se na V1b (35c06c0, regra que os escondia em repouso no telemóvel ao alto); ferramentas do campo juntas para «Search or ask» caber inteiro — Dev 06 dez (V7h1) (substitui V1b A «filtros escondidos até abrir a pesquisa»)
- Definições = roda dentada (ícone `gear` desenhado como roda de 8 dentes, já não raios de sol); o menu do ✦ usa o mesmo ícone para as definições do guia — Dev 06 dez (V7h1)
- Playful: nomes da parede e setas levam a bolinha da cor da categoria, com aro na tinta da etiqueta; opção do material Balão «Category dot on names» (On por omissão); Premium sem mudança (as setas já a tinham) — Dev 06 dez (V7h1)
- Escolha cinzenta dos avisos RA: «Use the wall photo» / «Usar a foto da parede» (uma linha) — V7h0 ponto aberto (V7h1)
- Um separador de 1.2 com um só nó (Materials, Effects, Templates) abre-o sozinho (Aurora a 3 cliques) — V7h0 ponto aberto (V7h1)
- O balão da dica acompanha o salto do Azu: quando o seu lado sairia do ecrã passa para o outro lado da cabeça (cauda virada) até caber — test9z [bubble] (V7h1)

## V9L2 (06 dez, world container: cada cliente no seu domínio; rec. até ao OK)
- 2.5 «In the world» = só «General rules» (margem da faixa, quem cede só leitura, teto de virar por omissão, sob um controlo aberto por omissão, «legível até ~1,1 m») + lista só de leitura «quem usa e o que muda» com › para cada cliente; as linhas sem célula própria nomeadas com a sua casa (linha do On tap → 2.7, linhas guia → 2.5 Displacement, fio do balão → 7.2, rotas → 6.1) — Dev 06 dez (V9L2)
- Cada cliente tem «In the world» no seu nó: On tap 2.7 (`D.app.onTap.world`), cartão na parede 4.9 (`D.card.onWall.world`, com «Its line» dentro: `.line`), Azu 7.1 (`D.guide.azu.world`), marcadores 2.4, etiquetas 2.3, remendos 3.1.4; campo vazio herda (cliente › contentor › código), mostrado a cinzento; valor posto com «Own · Reset» (a marca do Tema da parede) — V9L2 (rec.)
- Um resolvedor `worldClassOf` (Lab) = `WorldClasses` + world.json + o ficheiro do dono (Unity); omissões só no código (`WORLD_DEF`), nunca editadas — V9L2
- Dados no Lab: `D.card.onWall.world` (não `D.card.onTheWall`): o objeto do 4.9 já existia; no Unity a chave do ficheiro é `card.json › onTheWall.world` — V9L2 (rec.; pergunta)
- Teto de virar: só a classe «cap» o usa; vem do contentor (30); Azu/marcador/linha/remendo deixam de ter teto próprio (kit: `WorldClasses` com `null`) — V9L2
- Playful: as ferramentas do campo de pesquisa (micro, Filtros) sem anel, lábio nem fundo próprios (contexto `field` do Icon button); Premium mantém o disco — V7h1 rec. b (V9L2)

## V7i (06 dez, Tab App: Playful desenhado à mão em todos os elementos, claro e escuro; rec. até ao OK)
- Playful escuro: linha em creme (`--ts-outline` = stone-50), ≥ 3:1 em todas as faces; numa face clara o gerador troca para a tinta escura do estilo — Architect V7i (V7i)
- Um só gerador `handShape` (components/frames.js) para todas as formas Playful: caixa, círculo, pílula, balão com cauda, anel, colina, faixa, pincel, lado aberto; linha de largura variável com quebras, face segue a linha, lábio, volume, brilho pintado com semente — Architect V7i
- Spec do gerador = dados simples (JSON, sem DOM); exportado em theme.json › `hand` (partes, tipos de linha, campos); o Unity desenha com Painter2D em `TsRoughFrame` a partir dos mesmos campos — Architect V7i
- Estados Playful (premido, foco, aberto, selecionado) = anéis ou faces do mesmo gerador, nunca anéis CSS; premido só desloca (sem refluxo); áreas de toque e layout iguais ao Premium — Architect V7i
- Hand-drawn W congelado: o gerador é a omissão; W fica só como recurso 9-slice quando escolhido (pergunta na página: retirar) — Architect V7i
- Material Balão: linhas «Line thin / thick / breaks» (Hand-drawn) e «Volume» (On por omissão) — Architect V7i
- Destaque Pincel (Type › Highlight): traço pintado pelo gerador, ligado pelo `mark` do Type, na cor Guia — Architect V7i
- Novo componente Sub-row (1.2.4, nav): traço curto sob o botão aberto + traço longo ao longo da fila, levantado; nos dois estilos — DECISIONS V2b2 opção B (V7i)
- On tap sem looks locais: receita por estilo no registo do estilo (`onTap`, `themeOnTapOf`), desenho pelo gerador; ratchet do On tap a 0 — Architect V7i
- Avisos de sistema passam a desenhados no Playful (linha na cor do tom) — V7i rec. (pergunta: contradiz L1b «nunca desenhados»)
- Peças desenhadas pintam fora da caixa (lábio, anel, ondulação): vizinhos precisam de folga ≥ lábio + linha (kit Playful com mais folga sob cada estado); uma pílula com mais de 72 px de altura passa a caixa arredondada — V7i

## V7j (07 dez, Tab App: Premium revisto, claro e escuro; rec. até ao OK; página `v7j_premium.html`)
- Volume claro do Vidro: linha branca em cima (100 %, 1 px), brilho suave por baixo (90 %), sombra no pé (#14110D 20 %), fio escuro à volta (20 %), sombra de contacto + ambiente (18 % + 38 %) (substitui aro 70 % / anel 40 % / interior 10 % / projetada 22 % da V7c/V7d: o aro branco não se via no vidro claro) — V7j (rec. A)
- Volume escuro do Vidro: linha com brilho 70 % (era 38 %), anel claro 16 %, brilho 16 %, pé 55 %, fio preto 50 % + contacto 40 % + ambiente 60 % — V7j (rec. A)
- Peças sólidas do Premium sobre a imagem (painéis, folhas, diálogos, painel da câmara) com o mesmo volume (`--ts-solid-volume` + `--ts-solid-drop`), debaixo do único interruptor Volume (1.2.10); o Painel Vidro (1.2.7) e o toast passam a ter o volume (tinham só um anel) — V7j (rec.)
- Premium escuro com profundidade: elevação 1-3 = preto 45/55/60 % só no estilo Glass (substitui «sombras do escuro a 0 %», call 24 G6; o Playful não muda) — V7j (rec.)
- Camadas no Unity (≤ 4 por peça): linha e fio = cores do border (nativo); brilho + pé = um sprite em gradiente; contacto + ambiente = um sprite 9-slice desfocado — V7j
- Tinta do vidro escuro #F6F1E8 → #FCFAF5 (`--ts-pal-glass-stone-25`): palavras e ícones no vidro escuro de 6,65 para 7,2:1 no pior píxel; densidades 82 %/92 % iguais — V7j (rec.)
- Verde do «Sim» no Premium claro #2F7A4B → #1F6038 (5,2 → 7,5:1), ainda verde ao lado das cores de papel — V7j (rec. A; opção B = manter)
- Contraste medido (foto, sol, sombra): corpo ≥ 6,3:1 em tudo; abaixo de 7 ficam o sobretítulo do arranque (6,6), o corpo do Painel Vidro escuro (6,3, tinta secundária) e o dourado do escuro (7,0); «Open the story» 2,6 = só a amostra Desativado — V7j
- Para a ronda da entrada: faixa de ~15 px à direita (screen/start.css, st-drift) e fim duro da faixa acima do botão do pé (guidance/present.css) — V7j (fora de âmbito)

## V7k (07 dez, Tab App: Playful escuro com a linha sempre visível + 3 pontas da entrada; página `v7k_linha_escuro.html`)
- Playful escuro: a linha de fora mede-se contra o FUNDO (`--ts-bg`, campo `ground` da spec), fica creme em todas as faces; o lábio sob uma face clara = tom mais fundo dessa face (`handDeep`: a mesma cor, luz a metade), nunca o azul-noite; o claro não muda (a linha continua medida contra a face) — Architect V7k (dev 07 dez «confirma se a linha está visível»)
- Interruptor «off» do Playful claro: a linha escura fica (`--hand-ink-swap: off` no trilho), em vez de trocar para creme e sumir no fundo creme — V7k (rec.)
- Fundo da entrada (Início, consentimento, estilo, visita, boas-vindas, câmara) = a foto única da parede (`WALLS.lisbon.tileImg`); a parede longa repete a foto e mostrava a costura (~15 px à direita) — V7k
- Rampa acima do pé das páginas «O teu estilo» / «A tua visita»: a toda a largura e até ao fundo do ecrã, sem caixa de pontas duras — V7k
- Unity: HandShapeRule ganha o campo `ground` + `handDeep`; `export_lab_theme.js` exporta `ground` (reexportar o theme.json no port) — V7k

## V7l (07 dez, Tab App: Premium com volume no claro, escolhido e painéis no escuro, entrada só com peças da tab App; página `v7l_premium_volume.html`)
- Premium claro = opção B (mais forte): linha branca 2 px em cima + aro branco 1,5 px por dentro do fio escuro 30 % (a «linha com brilho»), brilho forte sob o topo, corpo a escurecer para o pé (30 % vidro, 14 % sólido); fio dos sólidos 26 %, sombra mais funda — Architect V7l (noite; dev «muito liso»: A quase igual à V7j no telefone)
- Premium escuro, segmento escolhido = cinza aceso #48484E (`--ts-chosen-face`) com linha com brilho 50 %, aro 20 % e elevação (`--ts-chosen-volume`); palavras 8,7:1 — V7l (rec. A; B = invertido creme; C = anel dourado)
- Premium escuro, painéis: sólidos com linha com brilho 50 % + aro claro 13 % + brilho 8 %; vidro com linha 85 % e aro 24 % (era 70 % / 16 %) — V7l (rec. A; B = face mais clara #34312C)
- Camadas Unity (≤ 4): fio = border; linha + aro = border de um filho; brilho + sombra do pé = um sprite em gradiente; contacto + ambiente = um sprite 9-slice — V7l
- Entrada até à RA só com peças da tab App: chip de língua = Segmented (era local), Saltar = botão Texto (era local), pontos = Progress dots (era local, agora com «1 de 3»), etiqueta da demo da câmara = material sólido; ficam figuras (Azu, azulejo, câmara, colinas) e o pedido do sistema (desenhado como o do telefone) — V7l
- Botão Outline no Playful: a tab App pinta pelo papel quando o botão leva papel (Cores dos botões «Suave por papel»), por isso o «Não» do consentimento (papel História) sai azul; sem papel = face clara + linha. O «Não» do consentimento fica sem papel (Outline neutro ao lado do «Sim» verde) — Architect V7l (noite)
- Progresso da entrada = o da tab App: o passo atual uma pílula da largura `--ts-space-5` na cor de destaque, os outros pontos, mais «1 de 3» (Contagem em palavras On); sem estado «feito» — V7l (confirmado no dono)

## V2c (07 dez, Ecrã RA em pormenor: On tap + tablet + Mini no world container, só peças da tab App; rec. até ao OK; página `v2c_ecra_ra_pormenor.html`)
- World container confirmado com um só caminho: uma linha `wpLineSvg` (On tap e tablet; eram 3 desenhos), um encaixe na faixa `wpClampBand`/`wpFit` (eram 2), uma caixa vista `wpSeenBox` (eram 2); o On tap encaixado usa os botões do compositor e a Sub-row (sai o 2.º desenho) — V2c
- On tap: Guia · Sobre ⓘ · Média · Guardar; o 1.º botão é o Principal; palavra nova `tap_about` (sai «Story» do On tap) — Dev V2 (V2c)
- Média abre a Sub-row da tab App (V2b2 B) nos dois estilos; no cacho a 2.ª linha fica por baixo; Sub-buttons open = Sub-row · Ring turn (só Arco); saem Inline swap, Arc fan e Float up (looks locais) — V2c (rec.)
- Sub-row (1.2.4): aceita os botões do cliente e só a 2.ª linha («alone», com margem própria); linha longa na cor do realce — V2c (rec.)
- Material por uso: um componente pode pedir um material que veste (On tap: Botão de ícone em Balão) — V2c (rec.)
- «2.8 km · Go see it» nunca com o On tap aberto (os links vivem no bloco Visitar) — Dev V2 (V2c)
- Linha do tablet = a linha única (anel no marcador, largura da classe Linha) — V2c (rec.)
- Por decidir: coração guardado vermelho no Playful (papel Guardar da tab App) — V2c (pergunta)

## Dev 07 dez (manhã, notas ao relatório da noite; palavras dele, resumidas)
- **Barra de navegação:** «o estado inicial da barra tem de permitir um estado neutro sem nenhum botão selecionado (é o que acontece na barra principal)… podemos ter um estado "mais importante" de um botão (na barra principal o botão IA mais iluminado, com volume e mais acima)… fazer já merge de modo a termos apenas a barra de navegação única, com opção de "iluminar um botão mais importante"… não vamos obrigar a ter um botão selecionado: só quando o clicamos ou estamos na sua página.»
- **V7l:** «vi os prints e parecem bem as opções recomendadas. É aplicar no Unity também.» (claro B, escuro A, «Não» neutro)
- **World container:** confirmar que está bem feito no Lab, para todos os componentes do mundo o usarem no Lab e no Unity.
- **Sub-row:** linha sob o botão selecionado (ex.: Média, pintado selecionado) + mais uma linha igual sobre a linha dos botões da sub-row = «tab selecionada» minimalista, Premium e Playful iguais. Playful com balões no On tap: experimentar a sub-row com botões radiais para o lado do «Média» (mais verticais). Botões da sub-row mais compactos, numa só linha; se não couberem, nevoeiro/transparência à direita como affordance de deslizar.
- **Processo:** briefs Unity levam a página de decisão do Lab; sequenciar melhor, lançar só quando a base está decidida («bem feito à primeira»), menos tokens.
- Sub-row (notas 07 dez): opção B exata, traço sob o botão escolhido = traço do topo da fila; tipos numa linha compacta, desliza com névoa à direita; Layout Radial testado no cacho Playful, recomendada a fila (o radial tapa Sobre e Guia) — V2c (rec.)

## V7m (07 dez, Barra de navegação única: estado neutro + botão destacado; rec. até ao OK; página `v7m_barra_navegacao.html`)
- Uma só barra, dois estados independentes: escolhido (a página aberta ou o toque; por defeito nenhum, nunca o 1.º nem o do meio) e destacado (a opção «iluminar um botão mais importante») — Dev 07 dez (V7m)
- Destaque = disco aceso com volume, um pouco acima da fila (A, rec.); B = aceso à mesma altura; o escolhido ganha por cima (anel); Premium com volume da tab App, Playful com moldura à mão e balão — V7m (rec. A)
- A barra principal destaca o ✦ (Explorar · ✦ · Tu, neutra ao abrir); a barra do cartão abre sem secção escolhida; um dono do aspeto (`ts-hi`), o ✦ flutuante só o veste — V7m (rec.)
- Editor: 1.2.4 Barra de navegação › Destaque (Nenhum / Um botão) + Aspeto do destaque; 1.3.4 Barra de ação › Botão aceso (✦ / primeiro / último) — V7m
- Escolhido = estado selecionado da tab App (pílula, disco cheio, palavra mantida), plano; levantado + brilho só do destacado; cartão: ✦ acima da barra no lado livre (rec.; alternativa: 7.º lugar na barra) — V7m (rec.)
