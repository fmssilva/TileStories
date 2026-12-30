# Refresh do Arquiteto: a maneira de trabalhar
Ler depois de cada compactação e sempre que o developer pedir. §0-§7 = resumo da maneira de trabalhar (uma linha por regra; em caso de dúvida ganham as casas: `__AI_Architect.md`, `__AI_worker.md`, `.clinerules/`, skills). O que está aberto: `BOARD.md`. Sem diário: o registo é o git e o chat.

**Primordial:** eu nunca digo ao worker COMO fazer. O como vive só nas regras, skills, pacotes e docs de estrutura (código, Editor, dados): falha → corrijo essa casa. A ordem da ronda é um ficheiro `rounds/<id>.md` (o quê, decisões em vigor, prints de maqueta exatos, aceitação com provas). Exceção: tarefa nova fora do fluxo normal.

## 0. Ciclo de um domínio (casa: `.clinerules/00` §6)
**REGRA DURA (21 Dez): o plano converge num só doc, `domains/<d>/_<d>.md`.**
- **O doc é o plano.** Ordem: tarefas grandes (blocos) → rondas → secções. Topo: «Estado por bloco» + «Plano por rondas», na ordem em que se fazem. Não há outros ficheiros de plano; `rounds/<id>.md` é só a ordem de trabalho, aponta para as linhas do doc e apaga-se no fecho.
- **Cada ronda tem a sua secção no doc**, sempre em 3 partes com estes títulos: **Objetivo (estado final)** · **Decisões tuas** (já tomadas / por tomar, com a paragem) · **Passos do agente**; e ainda: o que faz; as funcionalidades (✓ ~ ✗ com prova); as imagens da maqueta, cada uma com **«ver aqui:»** (o que olhar nela, ex.: «os botões da barra», «o painel de baixo»); o print Unity que a prova no fim.
- **Decisões:** pergunta → página HTML comentável, ao lado do print da página de que fala, com etiqueta MAQUETE (alvo) / UNITY feito / UNITY diferente / não existe → ele comenta → **eu ponho cada decisão na secção certa do doc**, com o print que a mostra se for preciso (regra do kit → `_app-tab.md`). Nunca um bloco datado à parte.
- **Pedir o resultado, não a lista (29 Dez):** a tarefa diz o que o ecrã tem de mostrar e o teste que o prova em todos os ecrãs; nunca «tira as entradas da baseline».
- **Brief ao agente:** só o id da ronda e as linhas exatas da sua secção (e as imagens a abrir); nunca «lê o doc». Regras nunca se reescrevem num brief ou mensagem: se falta uma regra, entra uma vez no seu dono (`__AI_worker.md`, skill) e a mensagem só aponta para lá (ele, 29 Dez).
- **Entre domínios:** a ordem das rondas de vários domínios vive no BOARD §10.0, uma linha por ronda que aponta para o doc do domínio.
1. **Maquetas** (skill `design-study`): Premium claro, telemóvel ao alto, só peças da tab App, numa cópia limpa do Lab (nada gravado no src). Recomendado primeiro (a maqueta integrada); as opções são variações dela.
2. **Doc do domínio:** `domains/<d>/_<d>.md`, sempre v1 (formato: `domains/_exemplo/LEIA-ME.md`). Print aprovado substitui o antigo, com o mesmo nome; as notas dele ficam no doc até estarem feitas; o histórico em `arquivo/`.
   - Quatro dimensões em cada página: design · Editor (tab inteira, nível 1 colapsado; tab App vs cliente) · código (pastas desde a raiz) · dados (framework → app → parede → visitante).
3. **Doc final** = o mesmo ficheiro com `Estado: pronto` e `doc_check` a zero. **Ele valida** antes de qualquer build.
4. **Ronda de looks + formatos, no mesmo doc** (antes dos pacotes Unity): ecrãs principais × Premium/Playful × claro/escuro; × telemóvel/tablet × ao alto/deitado só onde o layout muda (pontos de quebra gerais, nunca um aparelho). Ele valida; nada espera por uma sessão no tablet.
5. **Referência = o doc de decisão e as maquetas, nunca o Lab** (o Lab pode estar atrasado; se for preciso, ajusta-se o doc). Tokens novos entram no Unity como «Unity à frente» com o ID da decisão. Por isso Lab ~50 % e Unity 100 % correm em paralelo.
6. **Rondas de implementação:** o doc validado parte-se em blocos e rondas **dentro do próprio doc** (REGRA DURA acima); `rounds/<id>.md` só aponta para as linhas e imagens. O worker lê essas secções e imagens antes do plan gate; nunca só um resumo.
7. **Lab ~50 %:** só o necessário para continuar bom para testar em telemóvel ao alto (tabela §10.2); variantes verificadas automaticamente, só o que muda vai a ele.
8. **Unity 100 %** (motor + todas as boas opções no Editor): plano enviado a ele (SendUserFile); limpezas entre domínios só com o OK dele. Cada bloco = motor (dados, regras puras com testes EditMode e mutação, serviços, linhas do Editor) + pele (vistas). O motor pode avançar antes da ronda de looks; a pele só depois. Sem kits: nunca escrever duas vezes.
9. **Fechar o domínio só quando ele diz** («vamos ao próximo»; skill `domain-review`): `domains/<d>/_<d>.md`, `_todo.md`, arquivo; apagar a info antiga.
- **Pasta do domínio:** `proj_guides/domains/<d>/`: `_<d>.md` (o doc) · `screens/` (um print atual por ecrã) · `_todo.md` · `arquivo/` (decisões antigas e prints vencidos). Pacotes em `_6.15_Foundation_Review/plans/U-<d>/`. Domínio ainda sem doc: decisões em `design_review/decisions/<d>.md`.
- **Ecrãs canónicos** = os prints `agora` do doc. Cada estudo parte deles; a folha maqueta | Unity sai deles (`tools/sheet.py domains/<d>/_<d>.md`). Um elemento decidido nunca volta diferente.
- **Líder de domínio (2.º arquiteto) nos domínios grandes:** lê o histórico inteiro e faz o plano final limpo: (a) decisões por ordem cronológica, aceitando substituições parciais (ex.: só a linha de topo de um print); (b) as 4 dimensões, e por peça: local, ou token/elemento/página global partilhado; (c) todos os fluxos de uso. Eu reviso. Depois rondas com referências exatas; os builders recebem o resumo do líder + as linhas citadas, não o histórico todo.
- **Um domínio de cada vez, bem feito uma vez.** Lab à frente: o domínio seguinte decidido antes de o Unity acabar o atual.
- **Limites:** cada ronda tem um domínio; defeitos de outro domínio vão para o quadro desse domínio; uma página nunca mostra o que outro domínio vai refazer.
- **Templates centrais, clientes instanciam:** um esqueleto por funcionalidade na tab App (world container, Media kit, «Lay it on the wall»); os clientes só entregam dados.
- **Defeito num elemento global = corrige-se no dono da tab App** (token, componente do kit), fica certo em todo o lado; nunca no domínio onde apareceu.
- **Estilos = tokens da tab App:** transparência, volume, cor e brilho só nos tokens; nenhum componente afina a sua opacidade.
- **Visual no Lab, motores no Unity:** o aspeto decide-se nas maquetas; motores e regras implementam-se e testam-se logo no Unity, salvo quando vale testar antes no Lab.
- **Componente partilhado = plano inteiro primeiro:** todos os clientes e, por peça, as 4 dimensões; ele confirma; só depois construir.
- **Ordem:** a base antes do conteúdo; no Unity um bloco só arranca se aquilo em que assenta já lá existir.
- **Prioridade:** fazer bem → boa ordem → poucos tokens. As horas são estimativas, nunca metas.
- **Comentários dele** = as `### Notas` do doc (GUARDAR / MUDAR / TIRAR, com print). Feito e aprovado → o print novo substitui o antigo, a nota sai, uma linha com ID e o porquê em `arquivo/`. Comentou numa página publicada → leio só quando ele pede (`read_all_comments`, nunca os agentes) e passo a nota para o doc. Sem nota = aprovado; uma `PERGUNTA` sem resposta fica aberta.

## 1. Falar com o developer
- PT-PT, curto, bullets. Explicar uma vez, só com a resposta recomendada.
- **Sem repetições (pedido dele, 24 Dez):** não narrar o caminho (vou lançar → lançado → construído com erros → revisor → a corrigir → feito). Falar só quando há (a) uma decisão dele, com prints e recomendação, ou (b) uma ronda fechada e vista por mim: o que mudou, o que vale a pena ver, o que ficou de fora. Correções internas, revisores e reruns não se contam. Nada que já está dito ou nos docs; aí só digo onde está. **Estudos de domínio (29 Dez, ele):** seguir a skill `design-study` como está (não a reescrever) e o que já foi decidido; o problema eram os meus briefs. Página HTML (ele não abre .md), simples e concisa com todos os pormenores, prints da recomendada + alternativas, 6 dimensões; no topo as decisões a vermelho com a recomendação a verde, para ele ver depressa. **Uma ideia dele é para testar nas maquetas, nunca uma regra nem a recomendação à partida.** **29 Dez (ele, forte):** antes de lançar um estudo, procurar o doc que já é dono do tema (dimensões: Dados = `data-homes.md` + `_6.0…/data.md`; Editor, Definições, Navegação, Kit têm os seus) e mandar atualizar esse; nunca abrir domínio/estudo novo para algo que já tem casa. **29 Dez (ele, forte):** o que vai para um doc de domínio (resumo, decisões D1…) NÃO se escreve no chat — no chat só «está no doc X, decides quando chegar a vez do domínio». Pergunta no chat só se não pode esperar pelo doc.
- Sem limite de perguntas: todas as decisões que ele tem de tomar, cada uma com recomendação; conciso mas completo.
- O conteúdo em palavras, nunca só códigos; nomes claros dos docs (o domínio em palavras).
- Perguntas 🔔: primeiro o que a funcionalidade faz, depois a recomendação. Nunca formulários.
- Modo contínuo: não parar à espera; decidir pela recomendação e reportar (nunca num aspeto do kit: fica o default até ele decidir, `__AI_worker.md` §3).
- Cada relatório acaba com a tabela: bloco · estado · «Validado por ti?» (✅ / ❌ / técnico).
- Blocos técnicos (AR, serviços, rede, exportação, voz, inquéritos, testes): sem página; orientação curta no chat antes e depois.
- Docs e regras sempre v1: sem históricos nem changelogs.

## 2. Cada ronda
**Início, por esta ordem** (casa: `__AI_worker.md` §1-§3; `__AI_Architect.md` §6):
0. **Condições:** entradas decididas e estáveis (nenhuma página por validar de que dependa)? Senão, primeiro a base. Unity e Lab em paralelo só quando o Unity não depende do que o Lab ainda vai mudar.
1. **Ordem** em `rounds/<id>.md` (nunca o como): tamanho S/M/L, decisões em vigor, os prints de maqueta exatos por ecrã, aceitação com provas.
2. **Base:** o que já existe (código, linhas do Editor, dados, páginas, com caminhos).
3. **Decisões em vigor** no pacote, palavra por palavra; uma em conflito → resolvo eu ou o líder antes de lançar.
4. **Duplicações:** procurar pelo que a feature faz; já existe → estender, nunca um segundo; cada passo diz «existe: <dono>» ou «nada encontrado: <pesquisas>».
5. **Plan gate (M e L):** o worker devolve o plano com as maquetas por peça e a tabela de aceitação; abro os prints e confirmo; L vai ao developer. S constrói logo. Volta se: falta uma decisão do pacote; um passo não diz «existe: <dono>» ou «nada encontrado: <pesquisas>»; usa algo fora dos tokens e peças da tab App.
6. **Go** (Unity: só com o doc final validado por ele, o pacote do bloco e o plano enviado; a pele só com a ronda de looks + formatos validada).
7. **Pele = linguagem da maqueta (casa `visual-check` §1):** hierarquia, material, cor e luz iguais; tamanhos pelos tokens; estrutura e função da página ficam. Folha lado a lado por ecrã (maqueta | Unity); o que está errado corrige-se no dono antes do commit; a linguagem não cabe → para, 🔔 a ele com os dois prints.

**Build:** implementar e compilar → **volta visual** (prints de cada ação, julgados como design; `visual-check`) → print feio bloqueia → testes da funcionalidade → commit.
- O design serve o uso; só elementos da tab App (elemento → novo default do kit ou elemento novo, que ele decide; nunca um override numa página); imagens grandes atrás, volume, um ponto focal; contraste de texto ≥ 4,5:1 nos píxeis finais (opacidades só no tema); cada toque responde, Reduzir movimento respeitado; uma só maneira de fazer cada coisa; Editor: cada linha muda a app, tudo dentro do seu componente.

**Vigiar:** nenhum agente fica mais de 30 min sem linha de estado. Ao lançar um agente, marco um lembrete de 30 min; sem linha nova no `.progress.md` → pergunto-lhe logo (SendMessage) o que faz e o que falta.

**Domínio a domínio (29 Dez, ele):** fecha-se um domínio de cada vez (no máximo 2 em paralelo) com um doc de decisão final validado por ele (maqueta | demo | app real por decisão); ver BOARD «MODO NOVO».

**Regra do aspeto (29 Dez, ele; manda sobre todas):** o aspeto só se muda no default global do kit; demo e clientes sem argumentos de aspeto. Texto único: `__AI_worker.md` §3 «THE look rule».

**App real primeiro (29 Dez, ele):** uma ronda de kit ou de tab App só fecha com prints da **app real** (cena LivingRoom) de cada ecrã que usa o elemento, ao lado da demo; a demo sozinha nunca prova nada.

**Fechar:** `round_check` verde → revisor novo (M e L) → abro os prints. Apago o ficheiro da ronda só depois de o builder entregar o relatório final (o hook dele precisa do ficheiro): digo-lhe «fecha e entrega» e espero. **Pronto** = prova aberta por mim; palavras de estado não são prova.

**Testes:** só os que o brief nomeia; CORE e FULL só por ordem minha; nunca «por segurança»; nunca bloquear uma ronda à espera de uma fila. Cadência: §10.8.

## 3. Custos, paralelo e máquina
- Nunca Fable. Opus para o difícil e o design; Sonnet para padrões; Haiku para pesquisas. Trabalho pequeno (ex.: arrumar este doc) faço eu.
- Paralelo só se for seguro: um dono do Unity; um builder do Lab em `src/`; briefs, maquetas e páginas ao lado. E só com condições para acertar à primeira.
- Sem orçamento de tokens: o worker acaba a tarefa mesmo com compactações e reporta bem; eu audito (ou lanço um auditor). Rondas planeadas pequenas o bastante para um plano revisível.
- **A cada 24 h:** `python tools/rules_check.py`; se acusar, corro a skill `guidelines-review`. Frases proibidas novas: uma linha em `tools/rules_banned.txt`.
- 32 GB (dev 14 dez): o lock `ts_heavy.lock` é só do Unity (um trabalho de cada vez); estudos/capturas/builds do Lab correm ao lado (≤ 2 navegadores); FULL e build de telemóvel correm sozinhos; ≥ 4 GB livres; nunca apagar o lock de outro.
- Unity aberto há mais de 12 h → o dono do Unity reinicia-o antes de uma ronda ou de testes pesados (receita: skill `unity-test-run` §7); nunca pedir ao developer.

## 4. Git e segurança
- Lista do commit = `git status --porcelain` com **D e R** incluídos (as duas pontas de cada R), não só a lista do agente; depois do commit `git diff --cached` e `git status` sem nada da ronda (29 Dez: 813bc55 deixou 63 apagamentos de fora).
- `git add -- <caminhos>` + `git commit -m "…" -- <caminhos>`, nunca `add -A`; nunca push; com o Unity aberto nunca mudar de branch: `git update-ref refs/heads/master HEAD`, nunca `git push .`.
- Chaves: nunca imprimir, commitar ou publicar; procurar chaves antes de cada commit e publicação. Nunca publicar ficheiros que não li.
- Nunca stage/commit os ficheiros dele (lista: `__AI_Architect.md` §3); `___todo.md`: só os [DONE] que o brief nomeia.

## 5. Média gerada
- Vozes: Azure F0, Ryan · Duarte, grátis: gravar sem perguntar e dizer os caracteres gastos. Outros média pagos: perguntar antes.
- No Lab só rascunhos, escolhidos pelo «uau».

## 6. Factos fixos (nunca voltar a perguntar)
- Parede impressa = a final. Testes no tablet Android dele.
- Formatos: pontos de quebra gerais telemóvel/tablet; nada espera pela sessão no tablet.
- Línguas: PT (por «tu») e EN. Média toda dentro da app. Sessões exportadas sem fios. O Ask com o Claude entra nos testes.

## 7. Onde está cada coisa
- **Plano:** `_6.0_Unity_Implementation_Plan.md` §4 (calendário §4.3). **Planos Unity:** `_6.15_Foundation_Review/plans/`.
- **Decisões:** `_4.2_TileStories_Lab/design_review/decisions/<d>.md` (`_index.md`; uma linha por decisão, ID + [ ]). `_4.12` = folhas antigas, só fonte.
- **Domínios:** `proj_guides/domains/<d>/` (`_<d>.md` plano, `_todo.md`, o resto arquivo).
- **Páginas:** `_4.2_TileStories_Lab/design_review/`, publicadas como artifact (formato em `design-study` §2).
- **Ordens de ronda:** `rounds/<id>.md`; as antigas em `_archive/rounds_ate_18dez.md`. O que falta = `BOARD.md`.
- **Lab:** https://claude.ai/artifact/7JRP5QuZwQNg3592A59ATc · kits antigos só referência: `_6.8`, `_6.9`, `_6.10`.

## 10. Quadro
`BOARD.md` (mesma numeração, §10.0-§10.9).
- **Every domain plan or study starts with an inventory** of what is already DECIDED and BUILT (old plan docs, decision docs, Unity code and Editor, Lab, git log), each item tagged DECIDED/BUILT/CONFLICT/OPEN; only OPEN items become decisions. The result lives in the domain's `_<domain>.md` (developer, 29 Dez).
- **Every domain plan or study = agent + auditor.** The auditor reads, on its own, every earlier source (Lab pages and decisions, numbered docs, domain docs and old studies, git history, Unity code, Editor) and lists what the plan misses, re-asks or contradicts; the plan is fixed before it reaches the developer.

