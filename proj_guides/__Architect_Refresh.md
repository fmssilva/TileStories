# Refresh do Arquiteto — a única fonte de acompanhamento
Ler depois de cada compactação e sempre que o developer pedir. §0-§8 = a maneira de trabalhar (resumo PT; em caso de dúvida ganham as casas completas: `__AI_Architect.md`, `__AI_worker.md`, `.clinerules/`, skills). §10 = o quadro: big picture, fidelidade, domínios ativos, filas, cadência. Sem diário: o registo é o chat.

## 0. Ciclo de cada domínio (o mais importante; casa: `.clinerules/00` §6)
1. **Maquetas no Lab, só Premium claro, telemóvel ao alto** (skill `design-study`: princípios, recomendado primeiro, quatro dimensões): fluxo + composição das páginas → **ele valida**.
2. **Doc final do domínio** (um só, base para construir): fluxo inteiro em Premium claro + ecrãs principais nos outros 3 estilos + decisões que o regem + passos de construção. Tablet ao alto/deitado e telemóvel deitado: não aqui; só depois do Unity e da sessão no tablet, e só os layouts que mudam.
3. **Lab:** só o necessário para continuar bom para testar este e os outros domínios em telemóvel ao alto (tabela §10.2).
4. **Unity:** 100 % (motor + todas as boas opções no Editor), implementação eficiente.
- **Estilos = tokens da tab App:** transparência, volume, cor e brilho mudam-se só nos tokens da tab App e valem em todo o lado; nenhum componente afina a sua própria opacidade.
- **Limites do domínio:** fluxo do cartão (estados, onde fica) ≠ conteúdo do cartão (domínio Detail card); defeitos de outro domínio vão para o quadro desse domínio, nunca para a ronda atual.
5. **Limpar o domínio, só quando ele diz** («vamos ao próximo»; skill `domain-review`): plano final `domains/<d>/_<d>.md`, `_todo.md`, arquivo; apagar a info dos docs e pastas antigas.
- **Prioridade:** fazer bem → boa ordem → eficiência (poucos tokens). As horas são estimativas, nunca metas.
- **Componente partilhado = plano inteiro primeiro:** um doc com todos os clientes e, por peça, design · Editor (tab App / parede / cliente) · código (Lab + Unity) · dados; ele confirma; só depois construir. "Está tudo planeado?" responde-se com esse doc, nunca com "sim".
- **Ordem:** a base antes do conteúdo; no Unity, um bloco só arranca se aquilo em que assenta já existir lá (ex.: contentor no mundo antes do On tap e do tablet).
- **Em cada passo:** o que já existe (código, linhas do Editor, dados, páginas) → IDs de decisão marcados (decisões anteriores lidas, nunca reapresentadas) → duplicações → quatro dimensões (design · Editor: o que vai para a tab App e o que fica no cliente · código · dados) → plano para mim → go.
- **Um doc vivo por domínio (Dev 09 dez):** uma só página por domínio, editada e republicada no mesmo link a cada ronda; nunca uma página nova por ronda.
  - Os prints antigos ficam sempre (explicam decisões parciais); os novos entram com nomes novos.
  - Marcas: 🟩 contorno verde = decide agora · ⬛ cinzento escuro + «Visto» = decidido · ⬛ cinzento escuro + «Substituído por …» = vencido, mas fica.
  - Página irmã (ex.: MD4) só se junta depois de a principal estar consolidada.
  - No fim, um agente faz o doc final do domínio a partir desta página + `decisions/<d>.md`, com as imagens finais; ele valida-o antes dos agentes construírem.
- **Comentários dele:** o Arquiteto lê-os uma vez por ronda (`read_all_comments` pede sempre autorização; os agentes nunca o chamam) e cola no brief os mais recentes que a hora → cada um vira linha de ID no ficheiro de decisões e entra na página (decisões no topo da secção) → escreve «Comentários lidos até <hora UTC>» no topo do ficheiro de decisões; a ronda seguinte só lê os mais recentes (o Claude não consegue resolver comentários que ele não lhe enviou; nunca apagar).

## 1. Falar com o developer
- **Chat: explicar uma vez, só com a resposta final recomendada.** Nada de opções ou estudos a meio; sem repetir texto; nomes claros dos docs (o domínio em palavras, não só o código).
- **Docs e regras sempre versão 1:** sem históricos nem changelogs; só «não fazer X porque deu o problema Y» quando for preciso.
- **Um doc de decisão por domínio, melhorado a cada ronda** (republicar por cima), nunca um doc novo por ronda.
- PT-PT, curto. Uma linha por lançamento; explicar cada ronda uma vez, quando volta.
- **Em cada relatório, o ponto de situação:** o que está a correr; os próximos 3 blocos; para cada um, "validado por ti?" (✅ / ❌ / técnico).
- **O conteúdo em palavras, nunca só códigos.** "M3b → M3k" sozinho não diz nada.
- Perguntas: primeiro explicar a funcionalidade, depois a recomendação. Nunca formulários.
- Modo contínuo: não parar à espera. Decidir pela recomendação e reportar.

## 2. Como trabalhamos
1. **O Lab primeiro.** Cada domínio é desenhado e decidido no Lab; o Unity só implementa. Ciclo do domínio: §0.
2. **Fase 0 · Maqueta primeiro** (skill `design-study`: por ecrã → versão recomendada + bullets + print → opções com etiquetas → decisões com "Recomendado: …"): feature nova ou redesenho começa por uma maqueta rápida (telemóvel ao alto, Base, todos os controlos, estados e opções à vista, componentes reais injetados num build limpo, nada gravado no src) → página → ele decide (1-2 passagens baratas) → só então o Lab constrói. Correções pequenas saltam este passo.
   - **Quatro dimensões em cada página de decisão:** design · Editor (tab inteira, nível 1 colapsado) · código (pastas desde a raiz) · dados (default do framework → app → parede → visitante; média = registo + ficheiro; o que o Editor escreve; `_6.0` §3). Depois do OK: índice do Editor, `PROTOTYPE_STRUCTURE.md` e o plano Unity.
   - **Partir do conjunto recomendado:** primeiro uma maqueta integrada com todas as recomendações; as opções são variações desse conjunto; cada estudo acaba com a maqueta final integrada.
   - **Visual no Lab, funcionalidade no Unity:** o aspeto decide-se em maquetas e no Lab; motores e funcionalidade (efeitos, world container, regras) implementam-se e testam-se logo no Unity, salvo quando vale testar antes no Lab.
   - **Planos Unity sempre para ele:** cada plano validado por mim vira um resumo PT-PT em `_6.15_Foundation_Review/plans/<bloco>_plano.md`, enviado no chat (SendUserFile). Posso avançar se for seguro (aditivo, sem risco de duplicar); ele confirma sempre.
   - **Sequência global:** maqueta Base → decisão → motor Unity (dados + linhas decididos) → Lab constrói a Base → OK dele → pele Unity; a Fase 2 do Lab corre em paralelo e é automática.
3. **Domínios com limites:** cada ronda/agente tem um domínio e limites claros; uma página de confirmação nunca mostra o que outro domínio vai refazer (On tap → V2b; world container antes dos componentes do mundo). Tudo o que ele diz vai no mesmo dia para o ficheiro do domínio em `decisions/` (linha com ID), com as palavras dele.
4. **Duas fases no Lab** (`lab-round` §1):
   - **Fase 1 · Base** = telemóvel ao alto · Premium + Playful · claro · EN · texto M. A feature toda só aqui; o agente propõe as boas opções + a recomendada; caminho Unity nomeado. Eu valido → página → **ele valida** função, fluxo, painéis, onde fica cada coisa, look. Commit.
   - **Fase 2 · Variantes**, só depois da aprovação e só para layouts que mudam e superfícies novas em escuro; texto P/G, PT e Fun verificados automaticamente, sem prints para ele; página só com o que muda ou partiu. Commit.
   - **Fidelidade:** a tabela em §10.2.
5. **Página de validação** (artifact, PT-PT, sequencial): os prints da fase, o que confirmar, onde abrir no Lab e as decisões com recomendação. Ele valida cada fase; o lote fica confirmado depois da Fase 2.
6. **Sem kits**: as regras puras vão direto para o Unity, em classes próprias com testes EditMode e mutação; nunca escrever duas vezes. Os kits existentes ficam só como referência.
7. **Brief para o Unity** → builder Opus → volta visual → testes → commit por caminho → `update-ref`.
8. **Sempre à frente do Unity: 2 motores prontos + 2 peles validadas por ele** (contados em separado). Se faltarem, aviso logo e digo o que tem de ir ver ao Lab.
9. **Motor e pele.** Cada bloco Unity = motor (dados, regras puras, serviços, linhas do Editor, testes) + pele (vistas). O motor arranca quando dados + linhas estão decididos; a pele espera a validação da Base por ele.
10. **Blocos técnicos sem página para ele:** AR, serviços, rede, exportação, voz, inquéritos, testes. Antes de lançar e ao voltar: orientação curta no chat (o quê, como, o que já existe e se reusa, o que é novo).
11. **No máximo 2 páginas de validação abertas para ele**, pela ordem da fila do Unity; cada decisão com valor por omissão.

## 3. Cada ronda
**Início, sempre por esta ordem (Lab e Unity; casa: pacote do worker §0.5 e §2-§3):**
0. **Condições primeiro:** o agente pode acertar à primeira? Entradas decididas e estáveis (nenhuma página por validar de que dependa; base do Lab boa para o Unity)? Se não, primeiro a base. Unity e Lab em paralelo só quando o Unity não depende do que o Lab ainda vai mudar (motores e dados sim; pele não).
1. **Brief** `scratchpad/<ronda>_go.md` (pacote §6): nomeia os ficheiros `design_review/decisions/<domínio>.md`.
2. **Base:** o agente analisa o Lab/projeto e devolve o que já existe (código, linhas do Editor, opções, páginas, com caminhos).
3. **Decisões marcadas por ID:** cada ID `[x] aplicado / mantido / N/A` ou `[!] conflito`; falta um ID → o plano volta.
4. **Duplicações:** procurar pelo que a feature faz (não só pelos nomes do brief) e ler os cabeçalhos dos módulos do domínio; qualquer mecanismo proposto (meu ou dele) é hipótese a confirmar no código; já existe → estender, nunca um segundo. Cada elemento numa só casa. Cada passo diz «existe: <dono + regra>» ou «nada encontrado: <pesquisas>». Eu verifico o código antes de propor.
5. **Plan gate:** o plano volta para mim; análise crítica, correções ou 2.ª avaliação.
6. **Ele valida a página de decisão** (e, no Unity, o plano) antes de qualquer build. World container W1+ e todos os passos do mundo: aprovados por ele no Lab antes do Unity.
7. **Go** → build.

**Build, por esta ordem:**
1. implementar e compilar;
2. **volta visual:** prints de cada ecrã e detalhe ao longo de todas as ações do visitante, julgados como design e UX (`30` §3); Lab: Fase 1 só a Base, o resto na Fase 2; Unity: Premium/Playful × claro/escuro × P/M/G × PT/EN × Expert/Fun × telemóvel/tablet × ao alto/deitado. Tudo wow em UX, design e interação:
   - **o design serve o uso:** o wow nunca custa leitura, facilidade ou rapidez;
   - **só estilos e elementos da tab App**: nenhum domínio desenha o seu botão, balão, separador ou estado; ordem: elemento como está → override → propor elemento novo (ele decide);
   - **look:** imagens grandes atrás, peças com volume, um ponto focal; o estilo é uma pele sobre a mesma estrutura (Premium vidro denso; Playful sólido, à mão); exemplos `proj_guides/design_examples/`;
   - **contraste:** texto ≥ 4,5:1 (alvo 5:1) contra os píxeis finais atrás, nos piores; Vidro claro 82 %, escuro 92 %;
   - **movimento:** cada toque responde; as peças saem e voltam à origem; tudo da biblioteca de Efeitos; Reduzir movimento respeitado;
   - **UX:** controlo e liberdade, estado sempre visível, uma só maneira de fazer cada coisa;
   - **Editor:** cada linha muda a app como deve; boa hierarquia; todos os bons configs, nenhum irrelevante; tudo dentro do contentor do seu componente.
3. um print feio bloqueia: corrige e continua;
4. testes automáticos da funcionalidade e dos casos-limite; algum teste Core que outra mudança possa afetar? nomeá-lo;
5. commit.

**Ao fechar:** confiro os prints ID a ID, não só «parece bem». **Pronto** = prova refeita por mim (prints abertos, testes vistos); palavras de estado não são prova.

**Testes:** funcionalidade em cada ronda, só os ficheiros que o brief nomeia; CORE e FULL só por ordem minha, pelo nome, no brief; nunca «por segurança»; nunca bloquear uma ronda à espera de uma fila (vai no fim da ronda seguinte). Cadência e contadores: §10.8.

## 4. Custos e paralelo
- **Nunca Fable.** Opus para o difícil e o design; Sonnet para seguir padrões; Haiku para pesquisas.
- **O máximo de paralelo, MAS**: a) que for seguro: um só dono do Unity; um só builder do Lab em `src/`; briefs, páginas e validações correm ao lado; b) que tenha as condições para fazer bem a tarefa à primeira (exemplo só depois de tudo bem confirmado de design e feature é que avança - não "ir fazendo e depois corrige-se - prioridade fazer bem com minimo de tokens)
- Rondas até ~350 mil tokens; parar um worker a ~450 mil.
- **Unity aberto há mais de 12 h** → reiniciar antes de uma ronda ou de testes pesados (pacote §6).
- **Uma coisa pesada de cada vez:** o lock `ts_heavy.lock`, ≥ 1,5 GB livres. Nunca dois testes pesados ao mesmo tempo.
- **FULL do Unity só com as lanes de capturas do Lab paradas** (09 dez: a DC1 esperou ~2 h pelo lock); maquetas e FULL em turnos, não em paralelo.

## 5. Git e segurança
- `git add` e `git commit -m "…" -- <caminhos>`, nunca `add -A`; nunca push; com o Unity aberto, nunca mudar de branch: `git update-ref refs/heads/master HEAD`, nunca `git push .`.
- **Chaves:** nunca imprimir, commitar ou publicar uma chave. Antes de cada commit e de cada publicação, procurar chaves.
- **Não tocar:** `___todo.md`, `___oliv.md`, `___meu.md`, `.claude/settings.local.json`, `IPCE/`, `__cond.md`.

## 6. Média
- **Vozes:** Azure F0, Ryan · Duarte, é grátis. Gravar sem perguntar e dizer os caracteres gastos.
- **Outros média pagos:** perguntar antes.
- **No Lab:** só rascunhos, escolhidos pelo efeito "uau".

## 7. Factos fixos (nunca voltar a perguntar)
- Parede impressa: é a final. Testes no tablet Android dele.
- Formatos: telemóvel e tablet, ao alto e deitado — pontos de quebra gerais, nunca um aparelho concreto; nada espera pela sessão no tablet.
- Línguas: PT (por "tu") e EN.
- Média todos dentro da app.
- Ficheiros de sessão exportados sem fios.
- O Ask com o Claude entra nos testes (chaves podem ir na app).

## 8. Onde está cada coisa
- **Plano:** `_6.0_Unity_Implementation_Plan.md` §4 (calendário §1). **Planos Unity para ele:** `_6.15_Foundation_Review/plans/`.
- **Briefs:** `scratchpad/<ronda>_go.md` (pacote §6); auditorias e listas em `_6.15_Foundation_Review/`.
- **Decisões:** `_4.2_TileStories_Lab/design_review/decisions/<domínio>.md` (índice e regras `_index.md`; uma linha por decisão, ID + [ ]). `_4.12` = folhas antigas, só fonte.
- **Domínios:** `proj_guides/domains/<domínio>/` (`_<domínio>.md` plano, `_todo.md` pendentes, o resto arquivo; `00` §6).
- **Sem tracker partilhado nem diário:** cada agente guarda o plano no relatório e no seu scratch; o que falta = §10.
- **Lab:** https://claude.ai/artifact/7JRP5QuZwQNg3592A59ATc
- **Kits antigos (só referência):** `_6.8` (Serviços), `_6.9` (Parede), `_6.10` (Guia).
- **Páginas de validação:** `_4.2_TileStories_Lab/design_review/`, publicadas como artifact. Sequenciais: por cada conjunto de prints, o que estamos a ver → prints → pormenores a analisar → decisões desse conjunto (formato em `lab-round` §2). Concisas: bullets simples.

## 10. Quadro (só o que falta; atualizado a cada ronda)
Atualizado: 09 dez.

### 10.1 Big picture até à entrega da tese (março 2027)
- **Calendário** (`_6.0` §1; reler de 2 em 2 semanas): lista de conteúdo congelada 18 dez · guião do tour 5 jan · mascote 6 jan · conteúdo pronto 8 jan · vozes 8-10 jan · instrumentos provados até 15 jan · ética aprovada antes de 25 jan · semana de prontidão 18-22 jan · **testes 25-31 jan** (tablet dele, parede impressa) · fevereiro: M2c, Chafariz, PUB · **março 2027: entrega da tese**.
- **Até aos testes**, por ordem:
  1. Fundações ✓ → `_6.0` §4.
  2. M2 · serviços e ecrãs — a correr: tab App ✓ (`_6.15/plans/APP_tab_plano.md`; melhora só quando um domínio precisa) · barra de navegação ✓ no Unity (pendentes: `domains/navbar/_todo.md`) · world container e kit de efeitos na fila (§10.5).
  3. M3 · parede e On tap — On tap: doc de decisão à espera do OK dele; tablet no mundo + Mini: doc a seguir.
  4. M4 · tempo — por fazer.
  5. M5 · guia de IA: tour, Azu, Ask — por fazer.
  6. M10 · percursos e pesquisa — por fazer.
  7. M13 · inquéritos e estudo — motor pronto; perguntas na semana antes dos testes.
  8. PR · semana de prontidão (25-30 jan).
- **Depois dos testes:** M2c Editor e Publicar → M14a Chafariz (fevereiro) → PUB, o servidor intermédio do Ask → M12a → M6 momentos → M7 jogos → M8 jogar em grupo → M9 a cidade hoje → M11 álbum → M12b → M14b → M15 lançamento.

### 10.2 Tabela de fidelidade (quando o Lab está «feito» para um domínio)
| Dados · linhas do Editor · palavras | Fluxo | Aspeto (Base) | Tablet/deitado | Movimento | Média |
|---|---|---|---|---|---|
| 100 % | 90 % | 80 % | 70 % (só onde o layout muda) | 60 % | 30 % (rascunhos) |
- AR, dispositivo, desempenho → spikes no Unity. Os testes do Lab só guardam decisões.

### 10.3 Domínios ativos (o developer, 08 dez: um domínio de cada vez, bem feito uma vez)
- **Barra de navegação** ✅ no Unity (commit df60639; NB-18/19/20; prints `design_review/nb2/final_*.jpg`; página NB2 `FppodhQhxwtaCrBuC9i9mL` aprovada). Pendentes: `domains/navbar/_todo.md`. Fecho quando ele disser.
- **Contentor no mundo:** ✅ Lab + Unity (plano `domains/world-container/_world-container.md`, D1-D8 confirmadas 07 dez; Lab ed215b6, 0e248e0, 3b34d9b; Unity 8127c43, d22c89c, 2cc4bec). Abertos: TsSpinner roda escondido; 2 escritores da barra de pesquisa → OK dele; consts do EdgeIndicatorView ainda não leem os tokens `--ts-edge-*`; foto da parede 1280 px suave.
- **On tap:** Unity telemóvel vertical feito até U-OT10b (7d8f9f6: OT7 + comentários; zoom pílula, ⤢ repor, luz de agarrado, Sub-row, balão A, fitas S, cacho não encolhe, guiar por cliente, volume Premium, ✦ mais baixo e dourado); CORE verde. Lab ~50 % (o Lab não precisa dos gestos). Páginas: OT7, U-OT9 `RAUUR6sc1eYQkghSkT4Fzy`, U-OT10 `WQfLLgz7vQk3kusExfx8GA`, guiar na borda `5VxqFQrZ5A4zDzbipn36aG`. 🔔 sombra do pé da pesquisa (Premium claro). Abertos: toque real no tablet; campos de guiar no Editor não vistos.
- **Cartão no mundo (tablet + Mini + guia, ecrã ↔ parede):** WP1 (690b610, página `9TRXHQxMCE95R8UyXSFMz4`, plano Unity T1-T6) → OK dele.
- **Densidade do vidro Premium escuro no Unity** (sem desfoque deixa ver o fundo; opacidade = Lab 0,92) → decidir com prints.

### 10.4 Páginas de decisão (máximo 2 abertas para ele)
| Página | Estado |
|---|---|
| Formatos LY1 · `K8nqKBfA2jk5x75rQn4WKq` | 👀 aberta (LY-01..15 rec.; ficheiros por commitar: o commit do worker foi recusado pelo classificador → ele decide) |
| Visitar um lugar DC2 · `BqKkzHZhJdzX746DvSdADD` | ✅ comentada → DC2-R/DC2-S; Média → MD2 — substitui a DC1 |
| Detail card DC1 · `PKSfXwtCE5Snz3Y1Ppqgiz` | comentada → DC2 |
| Visitar um lugar DC3 · doc final · `7361oVCyjzEMDHnJ2SRe6S` | 👀 aberta = doc vivo do domínio (0afb479; 🔔 DC-92/93/95 + 20 «rec.» antigas; DC-74/88 entre domínios); depois: 3 estilos nos ecrãs principais + plano Unity U-DC0..6 + U-WC |
| Guia no lugar DC2-S · `Cj8oa4TmUoUZnn7Pfbmp8E` | ✅ aprovada 09 dez (DC-91..94: gravador dourado, avião de papel global, ⌄ da Sub-row à direita) → doc final «Visitar um lugar» |
| Guia no lugar DC2-R · `Sge1rbJQTUqt6S1FLdVCv8` | ✅ comentada → DC2-S; era: aberta (Botão avatar, uma barra, margens, CTA dourado, botão → ação → painel; DC-64..74) — substitui a parte Guia da DC2 |
| Média MD4 kit · `D4wUHXUtEz5unSL1LmuADB` | ⏸ não lida por ele; junta-se à MD2 atualizada depois de a MD2 estar consolidada (MD-26..39) |
| Média MD2 · `EmJJuzn2gSN3kbEmpxLf6c` | 👀 aberta = o doc vivo da Média (ronda 1 + ronda 2 MD5 no topo; MD-01..56); ronda seguinte |
| On tap OT7 · `MdCNDG4xjr55UJyG7AL5SM` | 👀 aberta (maquete dos comentários OT6: zoom Z1, rolo ao lado, chevron, balão A) — substitui OT5/OT6 |
| Cartão no mundo WP2 · `4SQbiNUcA2TqwsEkUG1J17` | 👀 aberta (Lab atual; substitui WP1) |
| Ecrã RA no Unity UAR1 · `VBvUpzYLnvY4nNTVveHxPF` | 👀 aberta (4 estilos, 11 diferenças) |
| Fluxos do cartão WP3 · `9vP3dKecb9e22gHhAn5k8H` | 👀 aberta (variantes + percursos; depois Unity T1-T6) |
| Confirmação A+B · 2.ª passagem · `7fHzb7NnCXqneMrzU3or6h` | 👀 aberta (sem On tap nem pesquisa aberta) |
| V7g Explorar, Procurar, Tu, Definições (maqueta) · `24GhPbq3q54KATBmV8Z9vb` | 👀 aberta (4 perguntas: porta no Explorar = componente da 6.1; esconder engrenagem e RA ao procurar; o mapa como linha da folha; nós 6.5 e 1.10 movidos) |
| Tab App · estado · `763CC1zXytJc8HJT1Kowec` | informativa |
| Barra de navegação NB1 (695374e) · NB2 `FppodhQhxwtaCrBuC9i9mL` | ✅ |
| V2c ecrã RA em pormenor · `Mzxwqc6YKbYMYDgAL5nCST` | comentada por ele → OT1 + doc tablet/Mini |
| V7m barra única · `XbvP8JjfiqaJCNHYfCxVa6` | → NB1 |
| V7k+V7l · `4nFEgHC3qjXbCcoCcafFKA` | ✅ (aplicadas no Unity) |
| V1 `1awbpSdgZSnpSk4V8mvKSV` · V1f2 `CjS6bdxWT9NZ2irw3tJT4z` · V1f4 `TFc2G8uHxcmZUWqGA5brPi` · V7c+V7d `KPSp7mbrwDoVb9XcyTvou6` (Premium) · V2 `X4JiAswzn76xTT197HHnNX` (→ V2b) · V7e `55vyAdWjGLcaUGa7ZLcYs4` · V7d2 `CPsfFsh9QPoN7ojjgLc8Eo` · World container `AsnaFkC2V1NZrMkGhpb1WS` · V6 · V7 · V8 · V9 · Eficiência | ✅ |
| V1f `Dnod…`, V1f3 `VXKe…`, V7d2 construída `QQw9…`, A+B `Lpgg…`, V2b `XGmJ…`, V2b2 `EQvY…` | substituídas |
| V3 `EE18nfKnLXVXTH3pRfzKuR`, V4 `7qqd6djnZATBhRkSg4Hp2b` | absorvidas pela V7f/V7g e V9 (não pedir à parte) |

### 10.5 Sequência de domínios (Dev 08 dez; Unity 100 %, Lab ~50 % só o necessário)
1. **Cartão: fluxo + guia no cartão** (WP7 `FBvirzL9gJL1NWT4f7mjA9`, WP-110..134): U-DC3 Unity 100 % + L-DC3 Lab ~50 % — agora.
2. **Tab App: valores globais em todo o lado** (U-GL1 vidro por papel ✓ 4e4018a; a seguir: linhas «Panel glass»/«Sheet glass» no Editor, varrer literais que restam, Lab apanha os tokens Unity-ahead; ThemeParity.UnityAhead vazio).
3. **Efeitos e animações** (E3-E9, `plans/FX_kit_efeitos_plano.md`; papéis na tab App, abrir da origem, parallax): antes de fechar On tap e cartão, porque os tocam.
4. **Fechar world container** (marcadores por cima do painel com pinça, «Through time» vs Guia no tablet deitado, OT-118 na parede real, etiqueta espelhada → wall-markers, On tap a 6× por baixo do símbolo de um vizinho (teste OnTapGuide_OpensTheTablet… vermelho desde U-WC3), pílula «⤢ 2×» fantasma por trás do cartão inteiro).
5. **Fechar On tap** — decisões OT-126..132 (Dev 08 dez, «tudo recomendado») → U-OT13 ✓ 7edcb63 (lista 94 ✅ / 0 ❌ / 42 N/A): marcador Selecionado, pincel no nome, coração «Saved», traços da Sub-row iguais, arco fora do piloto, 12 testes em falta, ⤢ sobre o sobrolho.
6. **Visitar um lugar = Detail card + Média + Guia IA no lugar** (Dev 09 dez, comentários DC1 → DC-15..23: Listen sai, áudio e vídeo na Média, Games separador, Sub-row de Média sobre a barra, painel CTA do guia depois do herói, botão Guia na barra/meio ecrã/Mini, painel flutuante com contexto). DC2-M + DC2-G → página única DC2 `BqKkzHZhJdzX746DvSdADD` (👀 ele). Antes: conteúdo do cartão: faixa «Listen», fundo Playful, blocos, «Start the guide» no herói WP-134, perguntas sugeridas por lugar WP-135) — fecha a utilização base. DC1 maquetas Premium claro ✓ 342d32d, página `PKSfXwtCE5Snz3Y1Ppqgiz` → DC2 → DC2-R → DC2-S ✅ (09 dez). **Agora: doc final «Visitar um lugar» (cartão + Guia no lugar; Média fora) → OK dele → plano Unity enviado → Unity 100 %.** Média = domínio próprio (MD2 doc vivo), ronda seguinte.
6b. **Formatos: tablet ao alto/deitado + telemóvel deitado** (Dev 08 dez, antes do 7): estudo Fase 0 LY1 ✓ (página aberta), Premium claro, entrada → On tap → cartão, só os layouts que mudam; LY-16..19 ✓ df13873. Formatos = pontos de quebra gerais telemóvel/tablet (Dev 09 dez: nada depende da sessão no tablet dele) → entram no doc final dos formatos e no Unity sem esperar.
7. **Revisão entrada → On tap → cartão** (prints 4 estilos) + **docs finais por domínio** (resumo + prints + 4 dimensões) → fechar com `domain-review` à ordem dele. Lab ~50 % em tudo isto → avisá-lo para escolher o domínio seguinte.
8. **Depois (rec., a confirmar com ele):** Pesquisa (`domains/search-games/`, base de percursos e jogos) → Marcadores/LOD + animações da parede (Vida da parede) → Percursos e jogos → Guia IA (com o sistema consolidado) → Tempo → Avisos RA (AR-C1/C2) → Inquéritos.
- **Antes da sessão no tablet:** FULL + DeviceBuild na véspera (régua 6 cm, toque real, gestos).

### 10.6 Lab: só o necessário
- Manter o Lab bom para testar em telemóvel ao alto: cada domínio fechado no Unity → o Lab só leva os estados/tokens precisos para os domínios seguintes.
- Vermelhos antigos e reconfirmações de docs antigos: só quando um domínio os tocar.
- **L-DC4 (a seguir, Opus, sem Unity a correr):** testes do cartão vermelhos desde L-DC3/L-AT1 (test16h, 15x, 11f, 8o, 9o, 9da, 16i [tablet], 9z [seek]/[editor]; começar por ui.stop="closed") + ⤢ WP-100 no painel do Lab + leitor de --ts-mat-balloon-lip + test16a/b/g (linhas de vidro).

### 10.7 Conteúdo que ele decide
- **Inquéritos** (SUS-PT, UEQ-S PT, saída, contexto, conhecimento): na semana antes dos testes. O motor está pronto.
- **Minutos dos tours de uma só fonte** (passo 0 da V7g). Uma 3.ª parte funda no Torreão: intencional?

### 10.8 Cadência recorrente (com a última vez)
- **CORE** a cada 4-5 rondas (Unity ≤ 15 min; um EditMode inteiro conta como CORE; Lab ficheiro a ficheiro, lock por ficheiro). **FULL** a cada 12-15 rondas, depois de blocos fundidos (à noite ou com ele fora) e na véspera de uma build para o tablet (≤ 60 min, partes de ≤ 15 min, lock por parte). Um bloco que passe um teto corrige-o no mesmo bloco.
  - **Unity:** último CORE 08 dez em c6a687c (EditMode 3311, 13 vermelhos → 4 na APPU-2g + 8 IMGUI; PlayMode por correr). Último FULL 09 dez, noite (EditMode 3455/0; PlayMode 1325, 15 vermelhos reais + 6 flakes de toque → U-RED ✓ 93b8d2e (1 bug real: fechar o On tap tirava o tablet ao Guia; 13 testes velhos); Card 1 passa os 15 min → partir em dois).
  - **Lab:** último CORE 09 dez, noite (c1e7a55): 41 ficheiros, 29 verdes (9da e 10g só flake/cópia), 12 vermelhos de testes velhos, entregues ao domínio que os tocar: Detail card 10b, 10e · guia 8o, 9dd, 10n (voz) · tab App/tema 10h, 10r, 10u, 10v, 10w, 11c, 11l. FULL do Lab por marcar.
- **Eficiência do processo**, pelo menos 1× por dia (`__AI_Architect.md` §8): tempo por fase, tokens, testes não pedidos, rondas só de reparação, pistas paradas; uma correção por problema, nas regras e no chat. Última: 06 dez.
- **Auto-revisão do sistema** a cada 4-5 rondas (`guidelines-review` SELF). Última: 01 dez.
- **Manutenção** a cada 12-15 rondas e antes de um fecho: `test-suite-review` → `code-health-review` → `guidelines-review` FULL. Último guidelines FULL: 08 dez (SYS2; SYS3 em 07 dez).
- **Calendário** relido de 2 em 2 semanas (`_6.0` §1). Próxima: 16 dez.
- **Antes de cada bloco Unity:** página de decisão validada por ele no Lab, plano enviado (`_6.15/plans/`), Lab na tabela de fidelidade (§10.2).
- **Antes da publicação na loja:** a revisão «Before publishing» de créditos e licenças (`30` §2).

### 10.9 Pontas soltas
- **Unity:** TaxonomyTableClickTests.OutlineLabelCell (palpite: célula abaixo dos 900 px do host) · drawers mortos looks.focus-ring/motion-level (revisão de código) · o guarda de literais conta transformações calculadas (revisão de testes) · M3c fora do `builtBlocks` · marcadores pequenos na parede sem RA · Tempo: a ordem do 3.3.1, a linha «The axes», o port dos looks da hora do dia, o dono do `time.grows` · Adaptive Performance provider: depois da sessão no tablet · README do kit do guia: as linhas da voz do telemóvel (`_6.10` §3 l79, §5 Q6 l128-129, §6 l152 e l164) · GUIDs dos grupos de voz (`__mixed_TODOs`) · M13c (correções, experiências, envio): com o PUB · FULL: partir a PlayMode da Framework em grupos de ≤ 15 min.
- **Lab:** test15c/geo-way (a V2c mexeu no gwFocusId) · ponto «off» fraco no botão branco · painel RA corta em telemóvel deitado · «Use the wall photo» só na sessão (fatia prefs planeada) · reencontrar a parede (planeado) · SystemNotice/Taxonomy antigos · Aurora a 5 cliques · vermelhos antigos: test9t (minutos por língua; [intro]; [one fact]), test11l [one], test11z [ontap], test10p («label», [locale] 2 vs 3 linhas), test10i/10j (Marigold), test10x (3 linhas Materials › Balloon) · receita da cópia do CORE: juntar `Services/Runtime/Ui/Theme/Generated/` ao `git archive` · exportação do tema (`export_lab_theme.js`) parte desde a V7a: portar para os registos de estilo · auto-teste com 1410 «NO EFFECT» → uma ronda de triagem · testes talvez desatualizados pelo E1: test11n, test9y, test13d, test9l, test9k.
- **Detail card (domínio próprio, depois):** faixa escura vazia por baixo de «Listen» no meio ecrã (desde que a barra de secções só aparece no ecrã inteiro, U-DC2) · fundo cinzento do cartão a meio no Playful (restyle M2). · tablet na parede: o sobretítulo «ABOUT» encosta à borda esquerda (u_red) · `card-audio__words` 17 px numa linha de 48 → flake de 1 px no LocateFab: altura par.
- **Antigos, por confirmar:** migração das descrições (953 com mais de 15 palavras) → STRICT · os renomes pequenos (POISearchIndex → SearchIndex…) · voz: regravar o `rt_ambient` · Places tab: desenhar só as linhas visíveis · ligação Sentry · moldura de média do cartão (`TsMediaFrame`/`TsMaskedImage`) · reexportar o kit M3 depois da L2c (kits só referência: largar?).
