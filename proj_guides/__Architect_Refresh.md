# Refresh do Arquiteto — as regras que não se esquecem
Ler depois de cada compactação e sempre que o developer pedir. Em caso de dúvida, os ficheiros de regras completos ganham (`__AI_Architect.md`, `__AI_worker.md`, `.clinerules/`).

## 1. Falar com o developer
- PT-PT, curto. Uma linha por lançamento; explicar cada ronda uma vez, quando volta.
- **Em cada relatório, o ponto de situação:**
  - o que está a correr;
  - os próximos 3 blocos;
  - para cada um, "validado por ti?" (✅ / ❌ / técnico).
- **O conteúdo em palavras, nunca só códigos.** "M3b → M3k" sozinho não diz nada.
- Perguntas: primeiro explicar a funcionalidade, depois a recomendação. Nunca formulários.
- Modo contínuo: não parar à espera. Decidir pela recomendação e reportar.

## 2. A ordem dos domínios
- **Até aos testes** (25–31 jan, no tablet dele e na parede impressa), por ordem:
  1. Fundações ✓
  2. M2 · serviços e ecrãs
  3. M3 · parede e On tap
  4. M4 · tempo
  5. M5 · guia de IA: tour, Azu, Ask
  6. M10 · percursos e pesquisa
  7. M13 · inquéritos e estudo
  8. PR · semana de prontidão (18–22 jan)
- **Depois dos testes:** M2c Editor e Publicar → M14a Chafariz (fevereiro) → PUB, o servidor intermédio do Ask → M12a → M6 momentos → M7 jogos → M8 jogar em grupo → M9 a cidade hoje → M11 álbum → M12b → M14b → M15 lançamento.

## 3. Como trabalhamos (a big picture)
1. **O Lab primeiro.** Cada domínio é desenhado e decidido no Lab, e o Unity só implementa.
2. **Fase 0 · Maqueta primeiro** (o developer, 2026-12-05; como: skill `design-study`, com a minuta fixa: por ecrã → versão recomendada + bullets + print → opções com etiquetas → decisões com "Recomendado: …"): feature nova ou redesenho começa por uma maqueta rápida (telemóvel ao alto, Base, todos os controlos, estados e opções à vista, componentes reais injetados num build limpo, nada gravado no src) → página → ele decide (1-2 passagens baratas) → só então o Lab constrói. Correções pequenas saltam este passo. **Quatro dimensões em cada página de decisão (o developer, 06 dez): design · Editor (tab inteira, nível 1 colapsado) · código (pastas desde a raiz) · dados (onde e como se guarda cada config e conteúdo: default do framework → app → parede → visitante; média = registo + ficheiro; o que o Editor escreve; `_6.0` §3).** Depois do OK, atualizar índice do Editor, `PROTOTYPE_STRUCTURE.md` e o plano Unity. **Partir do conjunto recomendado:** primeiro uma maqueta integrada com todas as recomendações juntas e o ecrã inteiro bom; as opções de cada pergunta são variações desse conjunto, nunca do estado básico de hoje; cada estudo acaba com a maqueta final integrada.
   **Visual no Lab, funcionalidade no Unity** (o developer, 05 dez): o aspeto decide-se em maquetas e no Lab (rápido); os motores e a funcionalidade (efeitos, world container, regras) implementam-se e testam-se logo no Unity, salvo quando vale testar antes no Lab ou num Lab local.
   **Planos Unity sempre para ele:** cada plano que um agente devolve e eu valido vira um resumo PT-PT em `_6.15_Foundation_Review/plans/<bloco>_plano.md`, enviado no chat (SendUserFile). Posso avançar se for seguro (aditivo, sem risco de duplicar uma pasta já feita); ele confirma sempre.
   **Sequência global mais rápida:** maqueta Base → decisão → motor Unity pode arrancar (dados + linhas decididos) → Lab constrói a Base → OK dele → pele Unity; a Fase 2 do Lab corre em paralelo e é automática.
2a. **Domínios com limites** (o developer, 06 dez): cada ronda/agente tem um domínio e limites claros; uma página de confirmação nunca mostra o que outro domínio vai refazer (On tap → V2b; world container antes dos componentes do mundo); ajustar os domínios de vez em quando. **Tudo o que ele diz vai para o ficheiro do seu domínio em `decisions/` no mesmo dia (linha com ID), com as palavras dele** (as notas do On tap de 04 dez perderam-se: só as minhas recomendações tinham entrado). As maquetas e confirmações partem do Lab com as recomendações finais.
2b. **Duas fases no Lab** (o developer, 2026-12-04; `lab-round` §1):
   - **Fase 1 · Base** = telemóvel ao alto · Premium + Playful · claro · EN · texto M. A feature toda (painéis, páginas, estados, linhas do Editor) só aqui; o agente propõe as boas opções de design para o framework + a recomendada por omissão; caminho Unity nomeado. Eu valido (prints, cada linha do Editor, limpo) → página → **ele valida** função, fluxo, painéis, onde fica cada coisa, look. Commit.
   - **Fase 2 · Variantes**, só depois da aprovação e só para layouts que mudam e superfícies novas em escuro; texto P/G, PT e Fun verificados automaticamente (cortes, contraste), sem prints para ele (o Unity percorre cada variante); página só com o que muda ou partiu. Commit.
3. **Página de validação** (artifact, PT-PT, sequencial): os prints da fase, o que confirmar, onde abrir no Lab e as decisões com recomendação.
4. **O developer valida** cada fase; o lote fica confirmado depois da Fase 2.
5. **Sem kits** (o developer, 07 dez): as regras puras vão direto para o Unity, em classes próprias com testes EditMode e mutação; nunca escrever duas vezes. Os kits existentes ficam só como referência.
6. **Brief para o Unity** → builder Opus → volta visual → testes → commit por caminho → `update-ref`.
7. **Sempre à frente do Unity: 2 motores prontos + 2 peles validadas por ele** (contados em separado). Se faltarem, aviso logo e digo o que tem de ir ver ao Lab.
8. **Motor e pele.** Cada bloco Unity = motor (dados, regras do kit, serviços, linhas do Editor, testes) + pele (vistas). O motor arranca quando dados + linhas estão decididos (verificação técnica do Arquiteto); a pele espera a validação da Base por ele.
9. **Blocos técnicos sem página para ele:** AR, serviços, rede, exportação, voz, inquéritos, testes. Mas antes de lançar e ao voltar: orientação curta no chat (o quê, como, o que já existe e se reusa, o que é novo). Simples, sem duplicação, sem exageros.
10. **No máximo 2 páginas de validação abertas para ele**, pela ordem da fila do Unity; cada decisão com valor por omissão.
11. **Tabela de fidelidade no Lab** (substitui "100 %", "80 %" e "pronto quando decidido"):
   - dados e linhas do Editor 100 %; palavras 100 %;
   - fluxo 90 %;
   - aspeto 80 % na Base;
   - tablet/deitado 70 %, só nos ecrãs cujo layout muda;
   - movimento 60 %;
   - regras puras 100 % nos kits;
   - média 30 % (rascunhos);
   - AR/dispositivo/desempenho ~0 % no Lab: vão para spikes iniciais no Unity;
   - testes do Lab só guardam decisões.


## 4. Cada ronda
- **Decisões com caixa (Dev 08 dez):** cada brief nomeia os ficheiros `design_review/decisions/<domínio>.md`; o plano volta com a base de partida (o que existe, com caminhos) + a lista de IDs marcada; sem todos os IDs não há go. Ao fechar, confiro os prints ID a ID, não só «parece bem».
- **World container W1+ e todos os passos do mundo: aprovados por ele no Lab antes do Unity** (Dev 08 dez).
**Antes de lançar qualquer agente (o developer, 06 dez):** o agente tem as condições para fazer bem à primeira? As entradas estão decididas e estáveis (nenhuma página por validar de que dependa; a base do Lab boa o suficiente para o Unity)? Se não, primeiro a base, depois o agente. Unity e Lab em paralelo só quando o Unity não depende do que o Lab ainda vai mudar (motores e dados sim; pele não).
Cada passo de mandar um agente implementar uma ronda no lab ou no unity, seguir esta sequencia: 
- Dar-lhe o briefingue do worker com a tarefa a fazer para ele ler regras contexto e analisar estrutura de lab ou projeto unity consoante onde vai implementar e pedir para: 
  a) analisar lab/projeto e ver o melhor plano de implementaçao dessas features
  b) confirmar bem estrutura e se há duplicações de alguma feature ou elemento ou funcçoes ou componentes que possa depois causar confusao - exemplo o dominio search, a pagina de definições, os markers, etc - várias coisas foram sendo implementadas em vários sitios e só mais tarde se reparou que devia ser tudo unificado e remover duplicações - e este trabalho de confirmar que já se limpou bem duplicações ainda precisa de ser feito e muito bem confirmado antes de implementar cada conjunto de features - então avaliar bem isto: essas features já tem um codigo limpo e bem organizado e no sitio certo e sem duplicações e divissao de responsabilidades que não deviam existir??  
  b.1) comportamento que já existe primeiro: procurar pelo que a feature faz (não só pelos nomes do brief), ler os cabeçalhos dos módulos do domínio; qualquer mecanismo proposto (meu ou do developer) é uma hipótese a confirmar no código; se já existe → estender, nunca um segundo; cada passo do plano diz "existe: <dono + regra>" ou "nada encontrado: <pesquisas>" (ex.: a paragem de 2-3 passos proposta quando o tempo já é gerido por importância dos blocos e prioridade dos lugares). Eu também verifico o código antes de propor.
  c) retornar esse plano ao arquiteto para confirmação e análise crítica (o "plan gate" do pacote §3.5, também nas rondas do Lab; a auditoria de duplicações está no pacote §3.2)
- Dar-lhe a análise critica do plano e correçoes necessárias ou 2ª avaliações para confirmar melhores opções e mandar avançar com implementação, seguindo a seguinte **Ordem:**
  1. implementar e compilar;
  2. volta visual: 
    a) Prints ao ecra para avaliar UX e design em todos os ecras e detalhes importantes das features implementadas e avaliar bom design e usability de cada parte constituinte ao longo de todo o fluxo de ações possíveis pelo user nessas features e avaliar bom design e funcionalidades em premium e playfull * light e dark * tamanho s, l, g * PT e ingles, expert e fun * telem e tablet * vertical e horizontal (no Lab, por fase: Fase 1 só a Base; o resto na Fase 2, §3.2); tudo tem que ser wow em termos de UX, design e interação; avaliar: 
      **Princípio: o design serve o uso.** O wow nunca custa leitura, facilidade ou rapidez; o próprio uso tem de ser satisfatório e interessante. Regra completa, com exemplos: `30` §3.
      a.0) **Regra fundamental (o developer, 06 dez): usar sempre os estilos e elementos da tab App.** Nenhum domínio desenha o seu botão, balão, separador ou estado; melhorias propõem-se como default novo na tab App ou override do elemento, e ele decide.
      a.1) **Look moderno, imersivo, minimalista, com profundidade:** imagens grandes atrás; peças por cima com volume (vidro, contorno fino, sombra suave ajustada à peça, nunca um retângulo preto); um ponto focal; Premium calmo vs Playful vivo, mas **o estilo é uma pele sobre a mesma estrutura** (ex.: cartão na parede = painel de vidro no Premium, painel desenhado no Playful, com a mesma leitura). **Premium:** vidro denso com volume. **Playful:** sólido, desenhado à mão (painéis irregulares, traço a pincel de grossura variável, algumas peças rodadas), mais cor com significado, toques divertidos de vez em quando, sem bolinhas que pareçam estado. Exemplos: `proj_guides/design_examples/` (Playful: `playful_balloons/`). Regra completa: `30` §3.
      a.2) **Contraste com camadas (vidro):** entre o texto/ícone e os píxeis finais atrás dele, nos piores (azulejo branco ao sol); camadas intermédias sem contraste entre si; texto ≥ 4,5:1 (alvo 5:1), texto grande e ícones ≥ 3:1; sobre imagens, uma densidade por modo: o token de opacidade do estilo (Vidro: claro 88 %, talvez ~82 %; escuro 92 %), com o mínimo medido letra a letra.
      a.3) **Movimento vivo:** cada toque responde (escala, vibração, som); as peças saem e voltam ao sítio de onde vêm (abrir a partir da origem = um efeito pronto: origem + destino, o resto automático); profundidade, 3D, parallax; curto e interrompível; Reduzir movimento respeitado. Todos os efeitos vêm da biblioteca de Efeitos (V7e); modelos e peças só escolhem um preset.
      a.4) **Boa UX:** eficaz, eficiente, satisfatória; intuitiva, affordances claras; controlo e liberdade (entrar, sair, voltar, anular, parar, minimizar; o destrutivo longe do frequente); estado do sistema sempre visível; descobrível; uma só maneira de fazer cada coisa.
    b) garantir que Editor tab funciona corretamente: cada mudança em cada linha de config tem a correta execução na app? temos boa hierarquia de configs e os configs internos não mudam configs principais? e temos todos os bons configs a disponibilizar ao developer mas sem configs irrelevantes? e temos tudo bem domain centric e com boa hierarquia, sem ter inner components ou labels fora do contentor do componente, etc;
  3. um print feio bloqueia, e corrige e continua depois;
  4. testes automáticos da funcionalidade e dos casos-limite - e pensar se é necessário algum teste Core que pode ser afetado por outras implementações e é fundamental ir sendo verificado? 
  5. commit.
- **Cadência:**
  - testes da funcionalidade em cada ronda;
  - **CORE a cada 4–5 rondas**;
  - **FULL a cada 12–15 rondas**, ou na véspera de uma build para o tablet.
  - Nunca "um CORE" por defeito. Contar no diário as rondas desde o último CORE e o último FULL.
- **Pronto** = prova refeita por mim (prints abertos, testes vistos). Palavras de estado não são prova.

## 5. Custos e paralelo
- **Nunca Fable.** Opus para o difícil e o design; Sonnet para seguir padrões; Haiku para pesquisas.
- **O máximo de paralelo que for seguro:**
  - um só dono do Unity;
  - um só builder do Lab em `src/`;
  - kits, briefs e validações correm ao lado.
- Rondas até ~350 mil tokens; parar um worker a ~450 mil.
- **Unity aberto há mais de 12 h** → reiniciar antes de uma ronda ou de testes pesados (pacote §6).
- **Eficiência do processo, pelo menos 1× por dia:** linha do tempo das rondas, tempo por fase (plano · build · volta visual · testes · espera do lock), tokens, testes globais não pedidos, rondas só de reparação, pistas paradas. Uma correção por problema, nas regras e no chat; data no diário.
- **CORE e FULL proibidos aos agentes:** só eu os mando, pelo nome, no brief.
- **Decisões por domínio:** `design_review/decisions/ (one file per domain, IDs + [ ])` (uma linha por decisão, com a página e os comentários dele). Cada brief manda ler a secção do domínio; cada ronda acrescenta as suas decisões. 1.ª versão a 05 dez (~240 linhas; ~20 páginas antigas lidas só por cima e o Tempo fino): o agente da 1.ª ronda de cada domínio completa a sua secção a partir das páginas inteiras desse domínio (Tempo: `_4.12` e kits M4).
- **Testes só os do brief, nomeados.** Um EditMode inteiro conta como CORE. Nunca um CORE "na mesma ronda" por segurança; nunca bloquear uma ronda à espera de uma fila de testes: vão no fim da ronda seguinte.
- **Uma coisa pesada de cada vez:** o lock `ts_heavy.lock`, ≥ 1,5 GB livres. Nunca dois testes pesados ao mesmo tempo.

## 6. Git e segurança
- **Git:**
  - `git add` e `git commit -m "…" -- <caminhos>`, nunca `add -A`;
  - nunca push;
  - com o Unity aberto, nunca mudar de branch: `git update-ref refs/heads/master HEAD`, nunca `git push .`.
- **Chaves:** nunca imprimir, commitar ou publicar uma chave. Antes de cada commit e de cada publicação, procurar chaves.
- **Não tocar:** `___todo.md`, `___oliv.md`, `.claude/settings.local.json`, `IPCE/`, `__cond.md`.

## 7. Média
- **Vozes:** Azure F0, Ryan · Duarte, é grátis. Gravar sem perguntar e dizer os caracteres gastos.
- **Outros média pagos:** perguntar antes.
- **No Lab:** só rascunhos, escolhidos pelo efeito "uau".

## 8. Factos fixos (nunca voltar a perguntar)
- Parede impressa: é a final. Testes no tablet Android dele.
- Formatos: telemóvel e tablet, ao alto e deitado.
- Línguas: PT (por "tu") e EN.
- Média todos dentro da app.
- Ficheiros de sessão exportados sem fios.
- O Ask com o Claude entra nos testes (chaves podem ir na app).

## 9. Onde está cada coisa
- **Plano:** `_6.0_Unity_Implementation_Plan.md` §4.
- **Briefs:** `_6.15_Foundation_Review/`.
- **Tracker:** `__curr_plan_tracker.md` - para registo de todas as tarefas a fazer e servir de check list para não ficar nenhuma tarefa para tras - ir limpando o ficheiro para ter as tarefas que faltam fazer - não precisa ter o historico tudo.  
- **diario de noite**: `__night_diary.md` - para anotar o que se vai fazendo e decisões tomadas quando o admin manda continuar de forma autónoma - quando admin pede resumo do que se passou, dar-lhe resumo dos detalhes e decisoes importantes e limpar o ficheiro.
- **Lab:** https://claude.ai/artifact/7JRP5QuZwQNg3592A59ATc
- **Kits:** `_6.8` (Serviços), `_6.9` (Parede), `_6.10` (Guia).
- **Páginas de validação:** `_4.2_TileStories_Lab/design_review/v*_validacao.html`, publicadas como artifact. Sequenciais: por cada conjunto de prints, o que estamos a ver → prints → pormenores a analisar → decisões desse conjunto (formato em `lab-round` §2). Concisas: bullets simples com as ideias importantes, nunca prosa densa nem manual.

## 10. Quadro de trabalho (a casa única das filas; atualizado a cada ronda)
Atualizado: 2026-12-05. O diário diz o que aconteceu; este quadro diz o que falta. O `__Architect_Todo.md` aponta para aqui.

### 10.0 FOCO ÚNICO (o developer, 06 dez) — ler primeiro
**Acabar a tab App e os ecrãs da entrada até ao ecrã RA básico, no Lab e no Unity, telemóvel ao alto. Mais nada até estar tudo bem nas 4 dimensões (design · Editor · código · dados).** Sem On tap, cartão na parede, Mini extras, V7g, world container (W1+), variantes.
Sequência:
1. Lab V7i (brief `scratchpad/v7i_go.md`; plano para mim primeiro): o gerador à mão para todas as formas, escuro em creme, estados à mão, pincel, Sub-row, sair os looks locais do On tap → página da tab App inteira + entrada até ao ecrã RA (4 colunas) → **OK dele**.
2. Unity APPU-1b (a correr: só o motor do tema) → CORE (por mim) → commit.
3. Unity APPU-2: a pele da tab App (Painter2D via TsRoughFrame = o mesmo gerador; componentes, materiais, efeitos E3/E4, modelos E7) depois do OK do passo 1.
4. Lab: ecrãs da entrada até ao ecrã RA com a tab App final (verificar; já existem) · Unity: B1-B5 do plano APPU (entrada → ecrã RA básico) + C1-C4 topo do Editor → página Unity 4 colunas → OK dele.
5. Depois: revisão dos docs (conciso, uma casa por regra), código sem comentários (`20` §3), e só então world container W1+, On tap, cartão, V7g, variantes.
Regras novas de 06 dez: ordem de cada feature (tab App como está → override → propor elemento); verificar as condições do agente antes de lançar; 4 dimensões nas páginas; uma ideia uma vez; domínios com limites; palavras dele no ficheiro do domínio no mesmo dia.

### 10.1 A correr (atualizado 08 dez manhã)
- Feito (noite 07→08): Unity APPU-2d 96712ab · B1 entrada a93936a · B2 ecrã RA host 2b2207d · B3 botão RA 61f006d · B4 Mini 38c78f6 · 2e Premium final ff48f97 · 2f volume nas peças sobre a imagem 3074545. Lab V7k+V7l 0dab71b (página `4nFEgHC3qjXbCcoCcafFKA`; Dev: recomendadas ok, aplicar no Unity = feito).
- Lab: **V2c** ✅ 9ed9c29 (página `Mzxwqc6YKbYMYDgAL5nCST`; Sub-row opção B exata, uma linha com névoa, radial = opção C, fila recomendada). Vermelhos por triar: test15k [tail] (cauda do balão 13,5 px, meu), test15nb (faixa/Main, talvez antigos), test15j/15i/12a de outros domínios ou desatualizados → baseline HEAD de 15k/15nb/15c depois da V7m.
- Lab: **V7m** ✅ e44d65d+c6a687c (página `XbvP8JjfiqaJCNHYfCxVa6`; neutra, ✦ aceso e levantado, escolhido = pílula plana com palavra, ✦ do cartão acima da barra; runtest8 app bad=0).
- CORE Unity 08 dez (c6a687c): EditMode 3311, 13 vermelhos → 4 na APPU-2g (rota menu, categorias, builtBlocks, LivePlayModeNavigationBar) + 8 cliques IMGUI «probe saw no rect» (Hierarchy 5, LodZoom 1, Taxonomy 3 → ronda à parte). XML `scratchpad/core_unity_1208.xml`. PlayMode por correr.
- Docs a correr: **DEC1** decisões por domínio pequeno com ID e [ ] (`scratchpad/dec1_go.md`, Opus) + auditoria da V2c (o cacho do Playful perdeu o «preso num ponto da linha» da L3c; comentário dele na página V2c). Depois: V2d corrige a V2c com a lista marcada.
- Unity **APPU-2g** parada (Dev 08 dez), sem commit: (b) neutra + botão aceso (TsNavBar Highlight/HiLook, barLit, 3 linhas Editor, testes) + os 4 vermelhos do CORE corrigidos; Sub-row revertida (vai com o On tap). Dev 08 dez: (a) a barra que deforma do cartão = elemento da tab App (as definições do cartão → padrão da tab App), (b), (c) aplicar ao cartão e à barra principal; propostas minhas: a barra sobe pouco sob o ✦, Playful afunda no berço. **Nada corre sem ele validar o plano + a página.** Docs de decisão por domínio: barra · On tap+Sub-row+linha · tablet+Mini; DECISIONS.md apagado (DEC1: 365/365 linhas mapeadas).
- A seguir, por ordem (só quando a base anterior estiver commitada):
  1. Lab **V7m · barra de navegação única** (estado neutro sem selecionado; opção «destacar um botão» = ✦ na barra principal; o cartão e a barra principal usam o mesmo componente) — Dev 07 dez manhã.
  2. Unity: barra neutra + destaque (TsNavBar) + Sub-row da V2c + On tap/tablet só depois do world container W1+ (Unity tem só o kit W0).
  3. CORE Unity (8+ rondas desde 06 dez; ≥ 1,5 GB) e CORE Lab.
  4. Densidade do vidro Premium escuro no Unity (sem desfoque deixa ver o fundo; opacidade = Lab 0,92) → decidir com prints.
- Pontas: test15c/geo-way (V2c mexeu no gwFocusId); ponto «off» fraco no botão branco; painel RA corta em telemóvel deitado; «Use the wall photo» só na sessão (fatia prefs planeada); reencontrar a parede planeado; SystemNotice/Taxonomy antigos.
- Processo (Dev 07 dez manhã): sequenciar, lançar só com base decidida; briefs Unity levam a página de decisão do Lab + prints; minimo de tokens.

### 10.2 Unity (fila)
1. **DeviceBuild + sessão no tablet:** adiada (Dev 06 dez) para o fim da semana de 7-11 dez; a build no próprio dia, depois de um FULL (a chave colada uma vez no painel; `_6.15/T4_monday_checklist.md`).
3. **Port da tab App = prioridade 1, JÁ** (sessão adiada) (Dev 06 dez: tab App e elementos globais → entrada até ao ecrã RA → topo do Editor E1); plano APPU ✅ feito e enviado (`_6.15/plans/APP_tab_plano.md`: A0 exportação já → A1-A8 motor do tema → B1-B5 ecrã RA → C1-C4 topo do Editor; 12 decisões) → aceite com as recomendações (06 dez); A0+A1 a correr (APPU-1); o aspeto aplica-se já, sem esperar a 2.ª passagem A+B; página de estado `763CC1zXytJc8HJT1Kowec`. Inclui o ThemeAsset (estilos, paletas, materiais), `export_lab_theme.js`, o Style → Theme, ThemeParity dos tokens da V7c e as listas `V7a_unity_followup.md` e V7b.
4. **World container** ✅ aprovado 06 dez (12 recomendações; W0 kit ✅ 823545f (159 verdes, 28 mutações; paridade com o Lab por `export_lab_world.js`, reexportar depois da V9L2); W1-W10 a seguir à tab App). (V9): inventário de tudo o que já existe (LOD, orientação, tamanho, colocação, linhas, prioridade) e o plano de limpeza → `plans/WC_world_container_plano.md` (pronto, enviado; 9 duplicações, passos W0-W10, 12 decisões) → **validação dele antes de qualquer código**.
4b. **Kit de efeitos de UI (motor; pedido do developer, 05 dez; plano aprovado: E1-E9; FX1 = E1 + E2 + correção do UiMotion ✅ 1dae136, só na galeria; E3-E9 depois de segunda. Perguntas abertas: abrir página 0,5 s vs ~0,3 s (o Lab decide na V7e); premir no Vidro quase invisível; LitMotion reavaliar depois de segunda; cubic-bezier duplicado (Services pode usar LookKit?)):** uma API pronta a usar (abrir a partir da origem: o botão + o painel, o resto automático; aparecer suave; parallax; carrossel; som e vibração por papel), presets da biblioteca da V7e, os modelos de página (UXML + PageTemplate) validados em páginas reais (cartão, etiquetas, painéis, o Mini), testes PlayMode + capturas, robusto para não ter de voltar a testar. No Lab fica só a biblioteca, as linhas e presets simples (movimento a 60 %). Plano primeiro.
5. **Peles à espera da tua validação:** avisos da RA (M3c), Vida da parede (M3h: parte das linhas + modelos), On tap (depois da V2b), tempo (M4), tour + voz (M5a), inquéritos (M13).
6. **Motores novos:** parados até a tab App ficar validada (decisão de 05 dez).

**Pontas soltas no Unity:**
- APPU-1c ✅ db61a63 (EditMode 3257/3262; PlayMode tema+galeria verdes menos o TheThreeLabelFamilies → APPU-2). Fica: TaxonomyTableClickTests.OutlineLabelCell (antigo; palpite: célula abaixo dos 900 px do host) · a dobra 0.10 Preferências do Editor por construir (topo do Editor, C1-C4; o ScopeBar passa a 7 grupos) · drawers mortos looks.focus-ring/motion-level (revisão de código) · o guarda de literais conta transformações calculadas (revisão de testes).
- M3c fora do `builtBlocks`.
- Marcadores pequenos na parede sem RA.
- Tempo:
  - a ordem do 3.3.1;
  - a linha «The axes»;
  - o port dos looks da hora do dia;
  - o dono do `time.grows`.
- Adaptive Performance provider: depois da sessão de 7 dez.
- README do kit do guia: reescrever as linhas da voz do telemóvel (`_6.10` §3 l79, §5 Q6 l128-129, §6 l152 e l164).
- Fixar os GUIDs dos grupos de voz (`__mixed_TODOs`).
- M13c (correções, experiências, envio): com o PUB.
- FULL: partir a PlayMode da Framework em grupos de ≤ 15 min.

### 10.3 Lab (fila)
1. **E1 · Topo do Editor arrumado** ✅ 357d291 (patch do índice aplicado na V7e, passo 0).
00. **V7h1 · comentários A+B** ✅ db7194c (✦ fica na barra com o On tap; painéis RA saem do botão RA e ele fica selecionado; filtros no campo; roda dentada; bolinha da categoria no Playful (opção do material Balão); «Use the wall photo»; Materiais abre sozinho, Aurora a 3 cliques).
0. **V7h0 · Limpar antes de mostrar** ✅ c9c8d76 (avisos RA cabem; o vidro esconde nomes; Azu inteiro; linha «Looking for the tiles»; linha do tablet; uma só duração dos tours; onboarding Playful) · **Confirmação A+B publicada** `LpggXKXXx7U9FbFyzKje52` (24 ecrãs × 4 looks). Fica: test9z [bubble] (tempo do salto da bolha, `guidance/present.js`) → passo 0 do build da V7g; Aurora a 5 cliques (abrir a dobra sozinha); palavras «Use the wall photo».
1a. **V7g1 · bugs reais** ✅ 13956c7 (dica e sentar do Azu: causas reais eram a cena e a opacidade; texto de acento = `--ts-accent-text` 5,9:1, o anel #C25E00 só em ícones (4,1:1); test11l e test10g liam chaves mortas (`style`, `look`) e foram corrigidos). **Para o passo 0 do build da V7g:** duração dos tours = UM número para todas as línguas, de uma só fonte (a V7g1 deixou cada língua com a sua, contra a regra da V7d); test11i pára em [darkpanels] (linha Aurora em ap:mat); test9z [bubble] 165 px.
1b. **V7g0 · Correções do CORE** ✅ 0010eae (página 8,2 → 6,6 MB com `tools/trim_page.js`; erro «label» = nextUp com palavra vazia; Aurora só no Vidro; 2.5 título; test15x no V1f4; 14 testes verdes; o resto → V7g1).
2. **V7d3 · Limpeza** ✅ 15dac89 (catraca 65→10 seletores e 12→4 verificações; Aurora opção do Vidro; Balão escolhível; Foco e Movimento na 1.5 `pol:access`; um solver com os pés do Azu; a linha do tablet esconde chips; borda Premium 1 px; prints `design_review/v7d3/`).
2b. **V7d2 · Estilos certos** ✅ 93d07a7 (página construída `QQw9Lt5ijXNe5MQw3x16a1`); faltam: tablet com a imagem até à borda (→ V7f2), os ~60 looks de domínio + 12 verificações JS + album.js (→ V7d3 limpeza), Aurora como material, Balão como material escolhível, Foco e Nível de movimento para a 1.5 (→ V7d3) · aprovada 05 dez (+ brilho/bolhas de volume no claro e no escuro; escuro também Playful, opaco e colorido; um pouco mais de cor; a barra fica no ecrã RA) → build a seguir à V7e (brief `scratchpad/v7d2_go.md`). Página `CPsfFsh9QPoN7ojjgLc8Eo` (auditoria: 46 decisões, 30 ✅, 16 ❌; Balões à mão + 7 cores por papel; Vidro claro 82 %; Balões escuro opaco; tablet sem margens; chip «A ver» + Essenciais do estilo) → build (lista de 11; a seguir ao E1).
3. **V7e · Efeitos e modelos** ✅ 57d4c7c (biblioteca, 14 papéis, picks, premir por classes, vibração só pelo buzz, 6 modelos numa tab partilhada, mestres na 1.5, `effects.json` para o Unity; abrir página 0,42 s / fechar 0,3 s por julgar a olho) · maqueta aprovada (05 dez; ele afina os valores no Editor) → build leve no Lab: biblioteca, linhas, presets simples, modelos (lista de 12; Modelos numa tab partilhada). O motor robusto e os testes dos efeitos ficam no Unity (kit de efeitos).
4. **V7f · Ecrã RA** ✅ V7f1 d4422c3 (Mini em 2 estados no lugar da barra, cápsula, parar, miniatura, painel fixo, halo do Azu, compositor em 1.3.4; página `design_review/v7f1_validacao.html`); ✅ V7f2 7fecfa2 (tabela 2.5 «No mundo», uma faixa + um solver, painel de parede 60 cm / 20–60 % / teto 30° / pinça e arrastar, tablet com o cartão a sério sem botões, On tap como conteúdo (mínimo 0,92 para os toques de 44 pt), 4.9 «Na parede»; página `design_review/v7f2_validacao.html`) (world container no Lab, tablet, tabela 2.5 «No mundo», On tap como conteúdo) · ✅ V1f4 aprovada (os 2 pontos: linha de cima fica; ícone "pôr na parede" mais claro) + V9 world container → build. Depois Entrada, Definições e Tu.
4b. **A seguir à V7h1 (src):** V9L2 · clientes do world container no seu domínio (2.5 só regras gerais + tabela só de leitura; Azu → 7.1, marcadores → 2.4, etiquetas → 2.3, painel → 2.7/4.9, remendos → 3.1.4; célula vazia = omissão) — Dev 06 dez.
5. **V7g · Tab 6** (Explorar e Procurar, 6.5) + Definições e Tu (absorve a V3): maqueta ✅ feita (página `24GhPbq3q54KATBmV8Z9vb`) → OK dele → build no Lab (ferramentas de captura em `scratchpad/v7g/`). Notas minhas para o build: Playful, a folha da pesquisa tem de ser creme (não branca); espaço entre a porta e «Places» no Explorar.
6. **Confirmação da tab App com o V1 e o V2** (decisão de 05 dez): páginas no telemóvel ao alto × Premium/Playful × claro/escuro: (a) da entrada ao ecrã RA principal; (b) o ecrã RA em pormenor: On tap, tablet no mundo, guia IA. Tudo a usar as fontes da tab App (elementos, componentes, painéis, modelos).
7. **V3 e V4 pelo processo normal:** maqueta ao alto → OK → Lab → variantes.
8. **V2b · On tap final** (dentro do world container); **Palavras** + **Histórias, secções do cartão e Explorar**.
9. **Variantes (tablet, deitado):** a Fase 2 do Lab só onde o layout muda; a confirmação final de todas as combinações é feita no Unity (capturas + tablet).

**Verificações pendentes no Lab:**
- Da 2.ª passagem A+B: duração do tour 6 min (boas-vindas do Azu) vs 3 min (menu ✦ «Start the tour») → uma fonte (guide/autotour.js); pesquisa aberta no Playful com teclado: o painel sobrepõe e 2 linhas de foco laranja → no build da V7g (find.css/find.js); A3 Playful pouco espaço entre «Let's go» e o tamanho do texto.
- Passo 0 da V7g: os vermelhos do CORE de 05 dez (`scratchpad/core_1205.md`).
- Receita da cópia do CORE: juntar `TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/` ao `git archive`.
- Vermelhos que ficaram após a V7d: test9t (minutos por língua → regra única; [intro] linha repetida entre dois tours; [one fact]); test11l [one]; test11z [ontap] (L3h); test10p erro antigo "label" + [locale] espera 2 linhas "Ready for visitors" e agora há 3 (desatualizado); test10i/10j mudados para Marigold, por correr no próximo CORE; test10x pode querer as 3 linhas Materials › Balloon.
- O Torreão tem uma 3.ª parte funda: é intencional?
- O FULL do Lab: depois da V7e, à noite.
- Exportação do tema (`export_lab_theme.js`, metade do tema) parte desde a V7a (`themeOption('style')`): portar para os registos de estilo na próxima ronda de kit.
- **Auto-teste do Lab com 1410 «NO EFFECT»** (places, library, exp; já existiam a 30 nov / 1 dez; ~259 novos em `D.wall.time.*`, `captions.place`, `underRiver`): uma ronda de triagem (o self-test não vê o efeito ou a linha não faz nada?). Testes antigos talvez desatualizados pelo E1: test11n, test9y, test13d, test9l, test9k.
- Lab republicado: v34 (V7f1 + V7f2 + V7d3 + V7g0), 05 dez, noite.

### 10.4 Páginas de decisão em mãos (no máximo 2 abertas para ele)
| Página | Estado |
|---|---|
| V1 ecrã da parede · `1awbpSdgZSnpSk4V8mvKSV` | ✅ decidida (V1e) |
| V1f · `Dnod2yGTvuzyZKsrqmfLd5` | ✅ substituída pela V1f2 |
| V1f2 · `CjS6bdxWT9NZ2irw3tJT4z` | ✅ com os 5 comentários (no `v7f_items.md`); falta o tablet |
| V1f3 tablet na parede · `VXKea7iP5oFVgm6CqQyjT3` | ✅ comentada → V1f4 |
| V1f4 maqueta final integrada · `TFc2G8uHxcmZUWqGA5brPi` | ✅ 05 dez (tablet: Premium sem margem branca, borda com volume e luz; Playful sem margem, moldura à mão) |
| V7c + V7d Vidro + Balões · `KPSp7mbrwDoVb9XcyTvou6` | ✅ Premium ok (claro um pouco mais transparente); Balões → refazer à mão na V7d2 |
| V2 On tap + Vida da parede · `X4JiAswzn76xTT197HHnNX` | ✅ → V2b |
| V3 Definições, Ajuda, Explorar, Tu · `EE18nfKnLXVXTH3pRfzKuR` | absorvida pela V7f/V7g (não pedir à parte) |
| V4 marcadores na parede real + portas · `7qqd6djnZATBhRkSg4Hp2b` | absorvida pela V9 + V7f (não pedir à parte) |
| V7e efeitos + modelos (maqueta) · `55vyAdWjGLcaUGa7ZLcYs4` | ✅ 05 dez |
| V7d2 estilos certos (auditoria + maqueta) · `CPsfFsh9QPoN7ojjgLc8Eo` | ✅ 05 dez, com acrescentos |
| V7d2 construído (4 colunas: Premium/Playful × claro/escuro) · `QQw9Lt5ijXNe5MQw3x16a1` | substituída pela confirmação A+B |
| Confirmação da tab App A+B · `LpggXKXXx7U9FbFyzKje52` | comentada 06 dez → substituída pela 2.ª passagem |
| Confirmação A+B · 2.ª passagem · `7fHzb7NnCXqneMrzU3or6h` | 👀 aberta (sem On tap nem pesquisa aberta) |
| World container · decisões · `AsnaFkC2V1NZrMkGhpb1WS` | ✅ 06 dez (página refeita: Editor e código com a tab inteira e as pastas da raiz) |
| Tab App · estado · `763CC1zXytJc8HJT1Kowec` | 👀 informativa |
| V2b On tap final (maqueta) · `XGmJNuv69PbFAmCmS63DTZ` | comentada 06 dez → substituída pela V2b2 |
| V2b2 On tap só com elementos da tab App · `EQvYbRdE3SKWSd7MWXhAMX` | comentada 06 dez (Sub-row B com 2 linhas, levantada; sem média dentro do painel; realce e Playful escuro a computador → tab App primeiro) · antes: aberta (selecionado = cheio/invertido; componente «Sub-row»; Balão › Volume por omissão; um só padrão nos 2 estilos; nota minha: no cacho do Playful faltou a linha à mão) |
| V7g Explorar, Procurar, Tu, Definições (maqueta) · `24GhPbq3q54KATBmV8Z9vb` | 👀 aberta (4 perguntas: porta no Explorar = componente da 6.1; esconder engrenagem e RA ao procurar; o mapa como linha da folha; nós 6.5 e 1.10 movidos) |
| V6 estilos · V7 bloco 0 · V8 catálogo · Eficiência · V9 mundo | ✅ |

### 10.5 Conteúdo que ele decide
- **Inquéritos** (SUS-PT, UEQ-S PT, saída, contexto, conhecimento): na semana antes dos testes. O motor está pronto.
- **Minutos dos tours de uma só fonte:** V7d passo 0. Uma 3.ª parte funda no Torreão: a confirmar.

### 10.6 Escala de testes
- **Funcionalidade:** em cada ronda, só os ficheiros que o brief nomeia.
- **CORE:** a cada 4–5 rondas.
  - Unity ≤ 15 min. Um EditMode inteiro conta como CORE.
  - Lab: ficheiro a ficheiro, com o lock por ficheiro.
- **FULL:** a cada 12–15 rondas, ou na véspera de uma build para o tablet. Em partes de ≤ 15 min, com o lock por parte.
- **Nunca:**
  - um CORE «por segurança»;
  - uma ronda à espera de uma fila de testes (a fila vai no fim da ronda seguinte);
  - dois testes pesados ao mesmo tempo.
- **Contadores:**
  - Unity: CORE 06 dez em 9ee061e (PlayMode 94/94; EditMode 3237/3261, 20 vermelhos → APPU-1c). Último FULL a 05 dez, 05:41 (4211/0); 1 ronda desde (FX1, + guardas de estado estático, pureza e tokens verdes).
  - Lab: último CORE a 05 dez, noite (cópia da 7fecfa2): 22 verdes, 17 vermelhos = 4 reais (página 8,2 MB > 8 MB; 2.5 título repetido; 2 cores do painel do guia fora da tabela; erro «label») + 12 desatualizados pelas V7f1/V7f2/V7d2/E1 + 1 ambiente (test10g quer o Theme.default.uss na cópia) → passo 0 da V7g. 0 rondas desde. FULL do Lab por marcar.

### 10.7 Revisão diária da eficiência
- 06 dez: a APPU-1b correu só uma seleção nomeada e deixou 14 vermelhos que o CORE apanhou (ScopeBar, StaticState, UiKitGuard, EditorPartRegistry…) → nos briefs de motor de tema/índice, nomear também os testes de quem lê o que mudou (scope bar, registo de partes, guardas). Ronda APPU-1c a corrigir.
Última: 05 dez (fila do CORE parada; regras dos testes; Fase 0 maqueta).
- 06 dez: APPU-1 usou 550k (limite 450k) e parou com 5 vermelhos; o renome Style → Theme (~60 ficheiros) pesou. Correção: rondas Unity grandes partidas em 2 desde o brief (motor / renome+Editor).
- 06 dez: V7g0 e V7g1 (testes) ~370k cada, acima dos briefs (200-220k): cada teste desatualizado pede ciclos de reexecução. Correção: testes desatualizados vão no passo 0 da ronda de build do domínio (o builder já os percorre), não em rondas só de testes; orçamento com paragem dura.
- 05 dez, noite: o agente do CORE do Lab voltou 2× antes do fim sem triagem → o CORE do Lab corre num script meu em segundo plano (cópia + lock por ficheiro) e a triagem é minha (~10 min com os .json); sem agente.

### 10.8 Antigos do Todo, por confirmar
- Migração das descrições (953 com mais de 15 palavras) → depois STRICT.
- Reexportar o kit M3 depois da L2c (`LabComposeExpected.cs`).
- Os renomes pequenos (POISearchIndex → SearchIndex…).
- Voz: regravar o `rt_ambient`.
- Places tab: desenhar só as linhas visíveis.
- Ligação Sentry.

### 10.9 Docs de validação · reconfirmar com os estilos finais (depois da tab App)
Tudo está em `_4.2_TileStories_Lab/design_review/`. Cada grupo é reconfirmado numa página nova, com os estilos finais (telemóvel ao alto × Premium/Playful × claro/escuro), e só mostra o que mudou ou partiu.
| Grupo | Docs de origem | Quando | Estado |
|---|---|---|---|
| A · Da entrada ao ecrã RA | l2e_ok, l2f_ok, l3d_ok, l3e_ok, l3g_ok, screens_1, main_ar_1, v1_validacao, v1b_validacao | confirmação V1 (a) | 👀 página `LpggXKXXx7U9FbFyzKje52` |
| B · O ecrã RA em pormenor | v1f…v1f4, v2 (On tap + Vida da parede), l3b_ok (toque), l3f_ok (estados RA), world_1, v4 (marcadores), v9 | confirmação V2 (b) | 👀 mesma página |
| C · O cartão e os blocos | blocks_1…7, media_1, media_2, library_1 | depois da V7f (página "o cartão com os estilos finais") | ⏳ |
| D · Definições, Ajuda, Explorar, Tu | v3 | processo normal V3 (maqueta primeiro) | ⏳ |
| E · Marcadores e portas no mundo | v4 + v9 | processo normal V4 (dentro do world container) | ⏳ |
| F · Fundações, absorvidas pela tab App (não reconfirmar) | theme_proposals, component_options, global_styles 1-4, p32_approvals, effects_1, l2c_ok, v6, v7, v8, v7c, v7d, v7e, eficiencia | já decididas; a V7d2 audita os defaults | histórico |
| G · Editor e dados (sem aspeto a reconfirmar) | scope_bar 1-12, vocabularies 1-2 | só se o E1 mudar a barra de cima | histórico |
