# Processo e regras de design (PR)
Limites: como se decide e trabalha (regra fundamental, ordem, níveis do Lab, páginas, contraste geral). Decisões de um domínio ficam no seu ficheiro.
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`. `DEC:n` = linha n do DECISIONS.md em c6a687c. Divisão mecânica (DEC1): dono Lab por preencher (—) quando a ronda do domínio o confirmar.

## Decisões
- [ ] PR-01 · Ordem para cada feature (Dev 06 dez): 1) usar os elementos da tab App como estão; 2) se for melhor, override de um config desse elemento; 3) se preciso, propor um elemento/esqueleto novo para a tab App (para esta e futuras features). Ele decide 2 e 3. · Dev ✅ · DEC:11 · —
- [ ] PR-02 · Prioridade (Dev 06 dez): acabar a tab App (estilos e temas, Playful à mão de verdade, igual aos exemplos em `design_examples/`) e os ecrãs da entrada até ao ecrã RA básico, no Lab e no Unity, só telemóvel ao alto; depois On tap, cartão na parede, Mini; depois as variantes. · Dev ✅ · DEC:12 · —
- [ ] PR-03 · Código sem comentários (Dev 06 dez): só a 1.ª linha de cabeçalho de cada ficheiro (o ctx.py usa-a) e, raramente, uma linha para uma restrição externa; nunca comentários que desculpam atalhos · Dev ✅ · `.clinerules/20` §3.; DEC:13 · —
- [ ] PR-04 · Domínios com limites (Dev 06 dez): cada agente/ronda tem um domínio e limites claros; uma página de confirmação não mostra o que outro domínio vai refazer (ex.: On tap → V2b); os domínios ajustam-se de vez em quando (agora: world container). Tudo o que o developer diz entra aqui no mesmo dia, com as palavras dele. · Dev ✅ · DEC:14 · —
- [ ] PR-05 · Guias de decisão mostram sempre o Editor e o código (Dev 06 dez): onde se configura (nós e linhas pela árvore ATUAL do `EDITOR_INDEX.md`, o fluxo com cliques, prints) e onde se implementa (pastas Lab e Unity, o que nasce/muda/sai); depois da aprovação, atualizar o índice do Editor (`EDITOR_INDEX.md` + `EditorIndex.json`), o `PROTOTYPE_STRUCTURE.md` e a estrutura do plano Unity · Dev ✅ · skill design-study §2.; DEC:15 · —
- [ ] PR-06 · Forma das secções Editor e código (Dev 06 dez): cada coisa dita uma só vez na página; Editor = «O que muda e detalhes importantes» + «Estrutura recomendada da tab» (a tab inteira com o nível 1 colapsado e só o nó da feature aberto); código = «O que muda» (fluxo, dados) + «Estrutura de pastas» da raiz até ao nível da feature · Dev ✅ · skill design-study §2.; DEC:16 · —
- [ ] PR-07 · 4.ª dimensão: os dados (Dev 06 dez): cada página de decisão diz onde e como se guarda cada config e conteúdo: default no framework (`Framework/<Domain>/…`), o que o developer muda na app (`Apps/<App>/Data/app/`) ou na parede (`Data/`), o visitante (perfil), média (registo `Data/media/` + ficheiro `Content/`); o Editor nunca escreve no default do framework; vazio = herda. Segue `_6.0` §3. Skill design-study §2. · Dev ✅ · DEC:17 · —
- [ ] PR-08 · Por aplicar no índice: a renumeração da V7 (1.3 Entrada · 1.4 Ecrã RA e câmara · 1.10 Definições e Tu; 6.5 Explorar e Procurar) · decidido (página) · vai com a V7g; o «AR screen and camera» ainda é 1.3.4.; DEC:18 · —
- [ ] PR-09 · Estados das páginas: V1 ✅ (V1e); V1f substituída pela V1f2; V1f2 ✅; V1f3 ✅ → V1f4; V1f4 ✅ 05 dez; V7c+V7d Premium ok; V2 ✅ → V2b; V3 e V4 absorvidas pela V7f/V7g e V9+V7f; V6, V7 bloco 0, V8, Eficiência, V9 ✅; V7e ✅; V7d2 ✅ com acrescentos; V7d2 construída (`QQw9Lt5ijXNe5MQw3x16a1`) aberta · decidido (página) · Refresh §10.4 (05 dez); DEC:19 · —
- [ ] PR-10 · Tabela de níveis do Lab: dados/linhas/palavras 100 %, fluxo 90 %, look 80 % (só Base), tablet/deitado 70 %, movimento 60 %, média 30 %; AR/dispositivo/desempenho = spikes Unity · decidido (página) · Eficiência §3 (04 dez) (substitui «Lab a 100 %», «80 %» e «pronto quando decidido»); DEC:20 · —
- [ ] PR-11 · Cada bloco Unity = motor (dados, regras, serviços, linhas do Editor, testes; entra com dados+linhas decididos) + pele (vistas; só depois de validar a Base) · decidido (página) · Eficiência §5 (04 dez); DEC:21 · —
- [ ] PR-12 · Blocos técnicos (AR, serviços, rede, exportação, voz, inquéritos, testes) sem página para o developer · decidido (página) · Eficiência (04 dez); DEC:22 · —
- [ ] PR-13 · No máximo 2 páginas de decisão abertas para o developer, pela fila Unity; cada decisão com predefinição · decidido (página) · Eficiência; Refresh §10.4 (04-05 dez); DEC:23 · —
- [ ] PR-14 · Lab Fase 1 Base (telemóvel ao alto, Premium+Playful, claro, EN, M) até aprovar; Fase 2 só onde o layout muda e superfícies novas no escuro; S/L, PT, Fun por verificação automática · decidido (página) · Eficiência §5 (04 dez); DEC:24 · —
- [ ] PR-15 · O Lab é a fonte de dados, palavras, tokens, ícones e regras; o Unity regenera (nunca copia valores à mão) · decidido (página) · Eficiência (04 dez); DEC:25 · —
- [ ] PR-16 · Perguntas de dispositivo = spikes no Unity, na sessão de tablet; nunca no Lab · decidido (página) · Eficiência (04 dez); DEC:26 · —
- [ ] PR-17 · Ideia nova a meio de um bloco entra na fila do Lab, não no bloco; fluxos repensados vão ao Lab antes do brief Unity · decidido (página) · Eficiência (04 dez); DEC:27 · —
- [ ] PR-18 · Decidir de cima para baixo com ecrãs inteiros (espécimes), guardar de baixo para cima (paleta → papéis → materiais → componentes → espécimes) · decidido (página) · V7 §1 (04 dez); DEC:28 · —
- [ ] PR-19 · Estilo = desenho (Premium/Vidro, Playful/Balões, claro/escuro); Público = conteúdo (Expert/Fun, profundidade); nunca misturar · decidido (página) · V7 §9 (04 dez); DEC:29 · —
- [ ] PR-20 · Um look novo entra primeiro no sistema (material/variante de componente); domínios nunca o definem; ratchet contra regras locais · decidido (página) · V7 §12 (04 dez); DEC:30 · —
- [ ] PR-21 · Palavra da dimensão do visitante: «Theme» (Tema); células presas ao Tema, vazia = valor do estilo · rec. · V7 tabela decisões 1-2 (rec., 04 dez); DEC:31 · —
- [ ] PR-22 · 1.2 só genérico, painéis de domínio no seu domínio; 1.3 Pages → 1.3 Entry · 1.4 AR screen and camera · 1.10 Settings and You; Explorar e Procurar = 6.5 «Explore and Find» · rec. · V7 decisões 4-6 (rec., 04 dez); DEC:32 · —
- [ ] PR-23 · Efeitos como escolhas + interruptores globais (Reduce Motion, Sons, Háptica) no 1.5; modelos ligados («from the template / set here ↺») · decidido (página) · V7 decisões 7-8 (04 dez); DEC:33 · —
- [ ] PR-24 · Ordem das rondas V7a → V7g, uma de cada vez · decidido (página) · V7 decisão 10 (04 dez); DEC:34 · —
- [ ] PR-25 · Uma só maneira de fazer cada coisa; uma só casa por elemento; sem botão de exceção por campo (modos, não cliques) · decidido (página) · V7; V9 (04-05 dez); DEC:35 · —
- [ ] PR-26 · Contraste: regra por letra (95 % dos píxeis de cada letra a 4,5:1, nenhum abaixo de 3:1; pior píxel primeiro); o piso medido avisa, nunca bloqueia · decidido (página) · V6 §2 (04 dez); DEC:36 · —
- [ ] PR-27 · «Avisos nunca vidro» (Tinta sólida); folhas, cartão e diálogos = Sólido · decidido (página) · V7d2 auditoria (05 dez); DEC:37 · —
- [ ] PR-28 · Escuro «a sério» (peças escuras menos transparentes, volume), nunca peças Premium dentro do Playful (teste `[nomix]`) · Dev ✅ · Dev V1 (04 dez) + V6; DEC:38 · —
- [ ] PR-29 · Design serve o uso: wow nunca custa leitura, facilidade ou velocidade; controlo e liberdade (entrar, sair, voltar, parar, minimizar, uma forma óbvia); estado do sistema sempre visível; um código visual, um significado · decidido (página) · `.clinerules/30` §3 (05 dez); DEC:39 · —
- [ ] PR-30 · Efeitos vêm da biblioteca Effects partilhada; partes e modelos escolhem um preset, nunca um efeito local; Reduce Motion = parado, sem molas · decidido (página) · `.clinerules/30` §3.3 (05 dez); DEC:40 · —
- [ ] PR-31 · Todos os avisos devem poder fechar: pelo menos «OK» ou «X» · por confirmar · Dev V1 (04 dez) (a confirmar na V7f; ver Abertas); DEC:41 · —
- [ ] PR-32 · Escopo: nomes e política das dimensões da barra de âmbito (Style, Mode, Language, Audience, Visit length), sem «All», cada opção com o seu valor; Audiência = Expert e Fun; «What shows» = tags no conteúdo · decidido (página) · Scope bar 1 (20 nov, calls 33-34); DEC:42 · —
- [ ] PR-33 · Valores globais aprovados: P3.3b (12), P3.4 (12), P3.4b (12), P3.4b2/b3 (7, G38 anel segue a forma, G39 sombra sobre média no escuro); P3.2 registo de componentes «as built» · decidido (página) · global_styles 1-4, p32_approvals (18-19 nov); DEC:43 · —
- [ ] PR-34 · Dev 06 dez: pausa no design dos domínios até a tab App estar feita e validada (Playful à mão em TODOS os elementos, claro e escuro). Continuam os motores (Unity do tema, estrutura do world container); os builds V2b e V7g esperam. · Dev ✅ · DEC:207 · —
- [ ] PR-35 · Processo: briefs Unity levam a página de decisão do Lab; sequenciar melhor, lançar só quando a base está decidida («bem feito à primeira»), menos tokens. · decidido (página) · DEC:425 · —
- [x] PR-36 · O workspace inteiro só se lê ao planear um domínio novo, e só o Arquiteto; o histórico de decisões, só o líder do domínio; o worker recebe as decisões em vigor e os prints das maquetas decididas, um por ecrã (página ou peça nova sem print = não arranca) · Dev ✅ 18 dez · `__AI_worker.md` §1 · —
- [x] PR-37 · Rondas S (um dono, padrão existente) constroem logo; M e L esperam o OK do plano · Dev ✅ 18 dez · `__AI_worker.md` §2 · —
- [x] PR-38 · O aspeto fecha-se por domínio (`Estado: pronto` no doc, com o OK dele), nunca para a app toda; comentário novo a um domínio fechado = uma nota no doc, feita na ronda seguinte desse domínio · Dev ✅ 18 dez · `__AI_Architect.md` §5 · —
- [x] PR-39 · Notas de aprendizagem só a pedido · Dev ✅ 18 dez · skill `round-close` · —
- [x] PR-40 · Um doc v1 por domínio, `domains/<d>/_<d>.md`: só o que é agora, um print por ecrã, notas dele no próprio doc; decisões antigas em `arquivo/` · Dev ✅ 18 dez · `.clinerules/00` §6 · —

## Rejeitado / substituído
- [ ] PR-80 · Níveis «Lab a 100 %» / «80 %» / «pronto quando decidido» vs tabela 100/90/80/70/60/30 (Eficiência) · ❌ perdeu; ganha a tabela · Contradições entre páginas; DEC:326 · —

## Conflitos / por confirmar
- [ ] PR-C1 · V2 (9 pontos), V3 (12 pontos), V4 (10 pontos): recomendações dadas; V2 → V2b; V3/V4 absorvidas pela V7f/V7g · por confirmar · confirmar item a item; DEC:308 · —
- [ ] PR-C2 · Tabela de testes Lab: vermelhos pendentes (test9t, 11l, 11z, 10p, 10i/10j, 10x) e 1410 «NO EFFECT» do auto-teste · por confirmar · Refresh §10.3; DEC:311 · —
- [ ] PR-C3 · Variantes (tablet/deitado) e confirmação final de combinações: feitas no Unity · por confirmar · Refresh §10.3 item 9; DEC:312 · —
