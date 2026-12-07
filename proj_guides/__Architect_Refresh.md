# Refresh do Arquiteto — as regras que não se esquecem
Ler depois de cada compactação e sempre que o developer pedir. Resumo PT das regras; em caso de dúvida, as casas completas ganham (`__AI_Architect.md`, `__AI_worker.md`, `.clinerules/`, skills).

## 1. Falar com o developer
- **Chat: explicar uma vez, só com a resposta final recomendada.** Nada de opções ou estudos a meio; sem repetir texto; nomes claros dos docs (o domínio em palavras, não só o código).
- **Docs e regras sempre versão 1:** sem históricos nem changelogs em lado nenhum; só «não fazer X porque deu o problema Y» quando for preciso.
- **Um doc de decisão por domínio, melhorado a cada ronda** (republicar por cima), em vez de um doc novo por ronda.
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
2. **Fase 0 · Maqueta primeiro** (skill `design-study`: por ecrã → versão recomendada + bullets + print → opções com etiquetas → decisões com "Recomendado: …"): feature nova ou redesenho começa por uma maqueta rápida (telemóvel ao alto, Base, todos os controlos, estados e opções à vista, componentes reais injetados num build limpo, nada gravado no src) → página → ele decide (1-2 passagens baratas) → só então o Lab constrói. Correções pequenas saltam este passo.
   - **Quatro dimensões em cada página de decisão:** design · Editor (tab inteira, nível 1 colapsado) · código (pastas desde a raiz) · dados (default do framework → app → parede → visitante; média = registo + ficheiro; o que o Editor escreve; `_6.0` §3). Depois do OK: índice do Editor, `PROTOTYPE_STRUCTURE.md` e o plano Unity.
   - **Partir do conjunto recomendado:** primeiro uma maqueta integrada com todas as recomendações e o ecrã inteiro bom; as opções são variações desse conjunto; cada estudo acaba com a maqueta final integrada.
   - **Visual no Lab, funcionalidade no Unity:** o aspeto decide-se em maquetas e no Lab; motores e funcionalidade (efeitos, world container, regras) implementam-se e testam-se logo no Unity, salvo quando vale testar antes no Lab.
   - **Planos Unity sempre para ele:** cada plano validado por mim vira um resumo PT-PT em `_6.15_Foundation_Review/plans/<bloco>_plano.md`, enviado no chat (SendUserFile). Posso avançar se for seguro (aditivo, sem risco de duplicar uma pasta já feita); ele confirma sempre.
   - **Sequência global:** maqueta Base → decisão → motor Unity (dados + linhas decididos) → Lab constrói a Base → OK dele → pele Unity; a Fase 2 do Lab corre em paralelo e é automática.
2a. **Domínios com limites:** cada ronda/agente tem um domínio e limites claros; uma página de confirmação nunca mostra o que outro domínio vai refazer (On tap → V2b; world container antes dos componentes do mundo). Tudo o que ele diz vai no mesmo dia para o ficheiro do domínio em `decisions/` (linha com ID), com as palavras dele.
2b. **Duas fases no Lab** (`lab-round` §1):
   - **Fase 1 · Base** = telemóvel ao alto · Premium + Playful · claro · EN · texto M. A feature toda só aqui; o agente propõe as boas opções + a recomendada; caminho Unity nomeado. Eu valido → página → **ele valida** função, fluxo, painéis, onde fica cada coisa, look. Commit.
   - **Fase 2 · Variantes**, só depois da aprovação e só para layouts que mudam e superfícies novas em escuro; texto P/G, PT e Fun verificados automaticamente, sem prints para ele; página só com o que muda ou partiu. Commit.
3. **Página de validação** (artifact, PT-PT, sequencial): os prints da fase, o que confirmar, onde abrir no Lab e as decisões com recomendação.
4. **O developer valida** cada fase; o lote fica confirmado depois da Fase 2.
5. **Sem kits** (o developer, 07 dez): as regras puras vão direto para o Unity, em classes próprias com testes EditMode e mutação; nunca escrever duas vezes. Os kits existentes ficam só como referência.
6. **Brief para o Unity** → builder Opus → volta visual → testes → commit por caminho → `update-ref`.
7. **Sempre à frente do Unity: 2 motores prontos + 2 peles validadas por ele** (contados em separado). Se faltarem, aviso logo e digo o que tem de ir ver ao Lab.
8. **Motor e pele.** Cada bloco Unity = motor (dados, regras puras, serviços, linhas do Editor, testes) + pele (vistas). O motor arranca quando dados + linhas estão decididos; a pele espera a validação da Base por ele.
9. **Blocos técnicos sem página para ele:** AR, serviços, rede, exportação, voz, inquéritos, testes. Antes de lançar e ao voltar: orientação curta no chat (o quê, como, o que já existe e se reusa, o que é novo).
10. **No máximo 2 páginas de validação abertas para ele**, pela ordem da fila do Unity; cada decisão com valor por omissão.
11. **Fidelidade no Lab** (casa: `lab-round` §1): dados e linhas do Editor 100 %; palavras 100 %; fluxo 90 %; aspeto 80 % na Base; tablet/deitado 70 % (só onde o layout muda); movimento 60 %; média 30 % (rascunhos); AR/dispositivo/desempenho → spikes no Unity; testes do Lab só guardam decisões.

## 4. Cada ronda
**Início, sempre por esta ordem (Lab e Unity; casa: pacote do worker §0.5 e §2-§3):**
0. **Condições primeiro:** o agente pode acertar à primeira? Entradas decididas e estáveis (nenhuma página por validar de que dependa; base do Lab boa para o Unity)? Se não, primeiro a base. Unity e Lab em paralelo só quando o Unity não depende do que o Lab ainda vai mudar (motores e dados sim; pele não).
1. **Brief** `scratchpad/<ronda>_go.md` (pacote §6): nomeia os ficheiros `design_review/decisions/<domínio>.md`.
2. **Base:** o agente analisa o Lab/projeto e devolve o que já existe (código, linhas do Editor, opções, páginas, com caminhos).
3. **Decisões marcadas por ID:** cada ID `[x] aplicado / mantido / N/A` ou `[!] conflito`; falta um ID → o plano volta.
4. **Duplicações:** procurar pelo que a feature faz (não só pelos nomes do brief) e ler os cabeçalhos dos módulos do domínio; qualquer mecanismo proposto (meu ou dele) é hipótese a confirmar no código; já existe → estender, nunca um segundo. Cada elemento numa só casa (pesquisa, Definições, marcadores… foram feitos em vários sítios e só depois unificados). Cada passo diz «existe: <dono + regra>» ou «nada encontrado: <pesquisas>». Eu verifico o código antes de propor.
5. **Plan gate:** o plano volta para mim; análise crítica, correções ou 2.ª avaliação.
6. **Ele valida a página de decisão** (e, no Unity, o plano) antes de qualquer build (08 dez). World container W1+ e todos os passos do mundo: aprovados por ele no Lab antes do Unity.
7. **Go** → build.

**Build, por esta ordem:**
1. implementar e compilar;
2. **volta visual:** prints de cada ecrã e detalhe ao longo de todas as ações do visitante, julgados como design e UX (`30` §3); Lab: Fase 1 só a Base, o resto na Fase 2; Unity: Premium/Playful × claro/escuro × P/M/G × PT/EN × Expert/Fun × telemóvel/tablet × ao alto/deitado. Tudo wow em UX, design e interação:
   - **o design serve o uso:** o wow nunca custa leitura, facilidade ou rapidez;
   - **só estilos e elementos da tab App** (06 dez): nenhum domínio desenha o seu botão, balão, separador ou estado; ordem: elemento como está → override → propor elemento novo (ele decide);
   - **look:** imagens grandes atrás, peças com volume, um ponto focal; o estilo é uma pele sobre a mesma estrutura (Premium vidro denso; Playful sólido, à mão); exemplos `proj_guides/design_examples/`;
   - **contraste:** texto ≥ 4,5:1 (alvo 5:1) contra os píxeis finais atrás, nos piores; Vidro claro 82 %, escuro 92 %;
   - **movimento:** cada toque responde; as peças saem e voltam à origem; tudo da biblioteca de Efeitos; Reduzir movimento respeitado;
   - **UX:** controlo e liberdade, estado sempre visível, uma só maneira de fazer cada coisa;
   - **Editor:** cada linha muda a app como deve; boa hierarquia (configs internos não mudam os principais); todos os bons configs, nenhum irrelevante; tudo dentro do contentor do seu componente.
3. um print feio bloqueia: corrige e continua;
4. testes automáticos da funcionalidade e dos casos-limite; algum teste Core que outra mudança possa afetar? nomeá-lo;
5. commit.

**Ao fechar:** confiro os prints ID a ID, não só «parece bem». **Pronto** = prova refeita por mim (prints abertos, testes vistos); palavras de estado não são prova.

**Cadência dos testes:**
- funcionalidade em cada ronda, só os ficheiros que o brief nomeia;
- **CORE a cada 4–5 rondas** (Unity ≤ 15 min; um EditMode inteiro conta como CORE; Lab ficheiro a ficheiro, lock por ficheiro);
- **FULL a cada 12–15 rondas**, ou na véspera de uma build para o tablet (partes de ≤ 15 min, lock por parte);
- CORE e FULL só por ordem minha, pelo nome, no brief; nunca «por segurança»; nunca bloquear uma ronda à espera de uma fila (vai no fim da ronda seguinte). Contadores: §10.6.

## 5. Custos e paralelo
- **Nunca Fable.** Opus para o difícil e o design; Sonnet para seguir padrões; Haiku para pesquisas.
- **O máximo de paralelo que for seguro:**
  - um só dono do Unity;
  - um só builder do Lab em `src/`;
  - briefs, páginas e validações correm ao lado.
- Rondas até ~350 mil tokens; parar um worker a ~450 mil.
- **Unity aberto há mais de 12 h** → reiniciar antes de uma ronda ou de testes pesados (pacote §6).
- **Eficiência do processo, pelo menos 1× por dia:** linha do tempo das rondas, tempo por fase (plano · build · volta visual · testes · espera do lock), tokens, testes globais não pedidos, rondas só de reparação, pistas paradas. Uma correção por problema, nas regras e no chat; data no diário.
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
- **Plano:** `_6.0_Unity_Implementation_Plan.md` §4. **Planos Unity para ele:** `_6.15_Foundation_Review/plans/`.
- **Briefs:** `scratchpad/<ronda>_go.md` (pacote §6); auditorias e listas em `_6.15_Foundation_Review/`.
- **Decisões:** `_4.2_TileStories_Lab/design_review/decisions/<domínio>.md` (índice e regras `_index.md`; uma linha por decisão, ID + [ ]). `_4.12` = folhas antigas, só fonte.
- **Tracker:** `__curr_plan_tracker.md` - para registo de todas as tarefas a fazer e servir de check list para não ficar nenhuma tarefa para tras - ir limpando o ficheiro para ter as tarefas que faltam fazer - não precisa ter o historico tudo.
- **Diário:** `__night_diary.md` - o que aconteceu e as decisões tomadas (também quando o developer manda continuar de forma autónoma); quando ele pede resumo, dar-lhe os detalhes e decisões importantes e limpar o ficheiro.
- **Lab:** https://claude.ai/artifact/7JRP5QuZwQNg3592A59ATc
- **Kits antigos (só referência):** `_6.8` (Serviços), `_6.9` (Parede), `_6.10` (Guia).
- **Páginas de validação:** `_4.2_TileStories_Lab/design_review/`, publicadas como artifact. Sequenciais: por cada conjunto de prints, o que estamos a ver → prints → pormenores a analisar → decisões desse conjunto (formato em `lab-round` §2). Concisas: bullets simples, nunca prosa densa nem manual.

## 10. Quadro de trabalho (só o que falta; atualizado a cada ronda)
Atualizado: 08 dez. O que aconteceu vai para o diário.

### 10.0 Foco (o developer, 08 dez)
**A tab App está feita; melhora só quando um domínio precisa. Um domínio de cada vez, bem feito uma vez: doc de decisão do domínio (com a lista de IDs) → ele valida no Lab → build.** Docs: barra de navegação · On tap + Sub-row + linha + Balão · tablet no mundo + Mini.

### 10.1 A correr / à espera dele (08 dez, tarde)
- **NB3 · barra de navegação final** (Unity, o agente da NB2 retomado; brief na mensagem): NB-18 só o escolhido deforma, o CTA não (maior, aceso); NB-19 afundar nos 2 estilos; NB-20 um deslizador −1..1 (−1 afunda, 0 nada, 1 eleva) no elemento 1.2.4, padrão −1, o cartão lê o mesmo. Linhas do Editor 1.2.4/1.3.4 + render_index --check. Na árvore sem commit: APPU-2g + NB2 + NB3 → eu vejo os prints `design_review/nb2/final_*.jpg` e faço o commit. Páginas: barra única Lab `XbvP8JjfiqaJCNHYfCxVa6` (V7m, ✅ ele «pode ficar assim no Lab»), NB1 `7dCVy7i7rbPrMTBxet3gXx`, NB2 `FppodhQhxwtaCrBuC9i9mL` (✅ aprovado com os 3 comentários).
- **OT1 · doc final do On tap + Sub-row + linha + Balão** (Lab, Opus, maqueta em cópia limpa, `scratchpad/ot1_go.md`): parte 1 feita (cacho preso na mão da linha, assimétrico, Guia acento, linha na cor do painel, sem anel); parte 2 a correr → página `ot1_on_tap.html` → publicar → OK dele → build no Lab.
- **Skill guidelines-review reescrita** (hierarquia: Refresh = esquema de topo → papéis → .clinerules → skills → docs do domínio; CLAUDE.md só ponteiro) → mostrar-lhe → depois um agente limpa as regras com ela.
- **Propostas a ele:** CLAUDE.md reduzido a ponteiro (é lido por todos os agentes automaticamente); apagar `__curr_plan_tracker.md` (cada agente guarda o plano no relatório e no seu scratch).
- **A seguir:** doc tablet no mundo + Mini (WP; pergunta da foto no Mini; WP-02/54, 04, 20, 28, 19). A V2c (página «Ecrã RA em pormenor») fica substituída pelo OT1 e pelo doc do tablet + Mini.
- **Unity CORE de 08 dez** (c6a687c, XML `scratchpad/core_unity_1208.xml`): 8 cliques IMGUI «probe saw no rect» (Hierarchy 5, LodZoom 1, Taxonomy 3) → ronda à parte; PlayMode por correr.
- **Lab, vermelhos por triar:** test15k [tail] (cauda do balão 13,5 px), test15nb (faixa/Main), test15j/15i/12a (outros domínios ou desatualizados) → baseline HEAD de 15k/15nb/15c.
- **Densidade do vidro Premium escuro no Unity** (sem desfoque deixa ver o fundo; opacidade = Lab 0,92) → decidir com prints.

### 10.2 Unity (fila)
1. **DeviceBuild + sessão no tablet:** fim da semana de 7-11 dez, depois de um FULL (a chave colada uma vez no painel; `_6.15/T4_monday_checklist.md`).
2. **Tab App** (`plans/APP_tab_plano.md`, aceite 06 dez): B5 + C1-C4; página de estado `763CC1zXytJc8HJT1Kowec`; listas `V7a_unity_followup.md` e V7b.
3. **Barra neutra + destaque** (APPU-2g) → Sub-row da V2c; On tap/tablet só depois do world container W1+.
4. **World container W1-W10** (`plans/WC_world_container_plano.md`; W0 = kit 823545f): a seguir à tab App, cada passo aprovado por ele no Lab; reexportar `export_lab_world.js` depois da V9L2.
5. **Kit de efeitos E3-E9** (`plans/FX_kit_efeitos_plano.md`). Perguntas abertas: abrir página 0,42 s vs ~0,3 s; premir no Vidro quase invisível; LitMotion; cubic-bezier duplicado (Services pode usar LookKit?).
6. **Peles à espera da validação dele:** avisos da RA (M3c), Vida da parede (M3h), On tap (V2b), tempo (M4), tour + voz (M5a), inquéritos (M13).
7. **Motores novos:** parados até a tab App ficar validada.

### 10.3 Lab (fila)
1. **V2d** (acima).
2. **V7g · Explorar, Procurar, Tu, Definições:** maqueta `24GhPbq3q54KATBmV8Z9vb` → OK dele → build. Notas para o build: Playful, folha da pesquisa creme; espaço entre a porta e «Places». Passo 0: duração dos tours = um número de uma fonte (`guide/autotour.js`; 6 vs 3 min); test11i [darkpanels]; test9z [bubble] 165 px; vermelhos do CORE de 05 dez (`scratchpad/core_1205.md`); pesquisa Playful com teclado (painel sobrepõe, 2 linhas de foco; `find.css`/`find.js`); A3 Playful pouco espaço entre «Let's go» e o tamanho do texto.
3. **Confirmação da tab App com o V1 e o V2** (telemóvel ao alto × Premium/Playful × claro/escuro): (a) entrada → ecrã RA; (b) ecrã RA em pormenor (On tap, tablet no mundo, guia IA).
4. **V2b · On tap final** (dentro do world container); **Palavras**; **Histórias, secções do cartão e Explorar**.
5. **V3 e V4** pelo processo normal (maqueta → OK → Lab → variantes).
6. **Variantes** (Fase 2) só onde o layout muda; a confirmação final de todas as combinações é no Unity.
7. **Reconfirmar docs antigos** com os estilos finais (`design_review/`, só o que mudou): C cartão e blocos (blocks_1…7, media_1-2, library_1, depois da V7f); D Definições, Ajuda, Explorar, Tu (v3); E marcadores e portas (v4 + v9, dentro do world container).

### 10.4 Páginas de decisão (máximo 2 abertas para ele)
| Página | Estado |
|---|---|
| Barra de navegação NB1 (695374e) | 👀 aberta · bloqueia a APPU-2g |
| Confirmação A+B · 2.ª passagem · `7fHzb7NnCXqneMrzU3or6h` | 👀 aberta (sem On tap nem pesquisa aberta) |
| V7g Explorar, Procurar, Tu, Definições (maqueta) · `24GhPbq3q54KATBmV8Z9vb` | 👀 aberta (4 perguntas: porta no Explorar = componente da 6.1; esconder engrenagem e RA ao procurar; o mapa como linha da folha; nós 6.5 e 1.10 movidos) |
| Tab App · estado · `763CC1zXytJc8HJT1Kowec` | informativa |
| V2c ecrã RA em pormenor · `Mzxwqc6YKbYMYDgAL5nCST` | commitada 9ed9c29; comentada por ele → V2d |
| V7m barra única · `XbvP8JjfiqaJCNHYfCxVa6` | commitada e44d65d → NB1 |
| V7k+V7l · `4nFEgHC3qjXbCcoCcafFKA` | ✅ (recomendadas ok; aplicadas no Unity) |
| V1 `1awbpSdgZSnpSk4V8mvKSV` · V1f2 `CjS6bdxWT9NZ2irw3tJT4z` · V1f4 `TFc2G8uHxcmZUWqGA5brPi` · V7c+V7d `KPSp7mbrwDoVb9XcyTvou6` (Premium) · V2 `X4JiAswzn76xTT197HHnNX` (→ V2b) · V7e `55vyAdWjGLcaUGa7ZLcYs4` · V7d2 `CPsfFsh9QPoN7ojjgLc8Eo` · World container `AsnaFkC2V1NZrMkGhpb1WS` · V6 · V7 · V8 · V9 · Eficiência | ✅ |
| V1f `Dnod…`, V1f3 `VXKe…`, V7d2 construída `QQw9…`, A+B `Lpgg…`, V2b `XGmJ…`, V2b2 `EQvY…` | substituídas (V1f2/V1f4, confirmação A+B, 2.ª passagem, V2c) |
| V3 `EE18nfKnLXVXTH3pRfzKuR`, V4 `7qqd6djnZATBhRkSg4Hp2b` | absorvidas pela V7f/V7g e V9 (não pedir à parte) |

### 10.5 Conteúdo que ele decide
- **Inquéritos** (SUS-PT, UEQ-S PT, saída, contexto, conhecimento): na semana antes dos testes. O motor está pronto.
- **Minutos dos tours de uma só fonte** (passo 0 da V7g). Uma 3.ª parte funda no Torreão: intencional?

### 10.6 Contadores de testes
- **Unity:** último CORE 08 dez em c6a687c (EditMode 3311, 13 vermelhos → 4 na APPU-2g + 8 IMGUI; PlayMode por correr). Último FULL 05 dez (4211/0); desde então ~15 rondas (APPU-1…2f, B1-B4) → FULL devido antes da DeviceBuild.
- **Lab:** último CORE 05 dez, noite (cópia da 7fecfa2): 22 verdes, 17 vermelhos → passo 0 da V7g; desde então ~8 rondas (V7h0…V7m) → CORE devido. FULL do Lab por marcar.

### 10.7 Pontas soltas
- **Unity:** TaxonomyTableClickTests.OutlineLabelCell (palpite: célula abaixo dos 900 px do host) · drawers mortos looks.focus-ring/motion-level (revisão de código) · o guarda de literais conta transformações calculadas (revisão de testes) · M3c fora do `builtBlocks` · marcadores pequenos na parede sem RA · Tempo: a ordem do 3.3.1, a linha «The axes», o port dos looks da hora do dia, o dono do `time.grows` · Adaptive Performance provider: depois da sessão no tablet · README do kit do guia: as linhas da voz do telemóvel (`_6.10` §3 l79, §5 Q6 l128-129, §6 l152 e l164) · GUIDs dos grupos de voz (`__mixed_TODOs`) · M13c (correções, experiências, envio): com o PUB · FULL: partir a PlayMode da Framework em grupos de ≤ 15 min.
- **Lab:** test15c/geo-way (a V2c mexeu no gwFocusId) · ponto «off» fraco no botão branco · painel RA corta em telemóvel deitado · «Use the wall photo» só na sessão (fatia prefs planeada) · reencontrar a parede (planeado) · SystemNotice/Taxonomy antigos · Aurora a 5 cliques · vermelhos antigos: test9t (minutos por língua; [intro]; [one fact]), test11l [one], test11z [ontap], test10p («label», [locale] 2 vs 3 linhas), test10i/10j (Marigold), test10x (3 linhas Materials › Balloon) · receita da cópia do CORE: juntar `Services/Runtime/Ui/Theme/Generated/` ao `git archive` · exportação do tema (`export_lab_theme.js`) parte desde a V7a: portar para os registos de estilo · auto-teste com 1410 «NO EFFECT» → uma ronda de triagem · testes talvez desatualizados pelo E1: test11n, test9y, test13d, test9l, test9k.
- **Antigos do Todo, por confirmar:** migração das descrições (953 com mais de 15 palavras) → STRICT · os renomes pequenos (POISearchIndex → SearchIndex…) · voz: regravar o `rt_ambient` · Places tab: desenhar só as linhas visíveis · ligação Sentry · moldura de média do cartão (`TsMediaFrame`/`TsMaskedImage`) · reexportar o kit M3 depois da L2c (kits só referência: largar?).
