# Refresh do Arquiteto — a única fonte de acompanhamento
Ler depois de cada compactação e sempre que o developer pedir. §0-§7 = resumo da maneira de trabalhar (uma linha por regra; em caso de dúvida ganham as casas: `__AI_Architect.md`, `__AI_worker.md`, `.clinerules/`, skills). §10 = o quadro de tarefas. Sem diário: o registo é o chat.

**Primordial:** eu nunca digo ao worker COMO fazer. O como vive só nas regras, skills, pacotes e docs de estrutura (código, Editor, dados): falha → corrijo essa casa. A ordem da ronda vai para `__AI_worker.md` §9 «And now» (o quê, pacote, prints de referência exatos, testes) e o worker recebe esse doc. Exceção: tarefa nova fora do fluxo normal.

## 0. Ciclo de um domínio (casa: `.clinerules/00` §6)
1. **Maquetas** (skill `design-study`): Premium claro, telemóvel ao alto, só peças da tab App, numa cópia limpa do Lab (nada gravado no src). Recomendado primeiro (a maqueta integrada); as opções são variações dela.
2. **Doc vivo do domínio:** uma só página por domínio, editada e republicada no mesmo link a cada ronda; nunca uma página nova por ronda.
   - Os prints antigos ficam sempre (explicam decisões parciais); os novos entram com nomes novos.
   - Marcas: 🟩 contorno verde = decide agora · ⬛ cinzento escuro + «Visto» = decidido · ⬛ cinzento escuro + «Substituído por …» = vencido, mas fica.
   - Página irmã (ex.: MD4) só se junta depois de a principal estar consolidada.
   - Quatro dimensões em cada página: design · Editor (tab inteira, nível 1 colapsado; tab App vs cliente) · código (pastas desde a raiz) · dados (framework → app → parede → visitante).
3. **Doc final** (base para construir; um agente faz a partir do doc vivo + `decisions/<d>.md`): o fluxo inteiro em Premium claro, as decisões nas 4 dimensões e o plano Unity por blocos. **Ele valida** antes de qualquer build.
4. **Ronda de looks + formatos, no mesmo doc** (antes dos pacotes Unity): ecrãs principais × Premium/Playful × claro/escuro; × telemóvel/tablet × ao alto/deitado só onde o layout muda (pontos de quebra gerais, nunca um aparelho). Ele valida; nada espera por uma sessão no tablet.
5. **Referência = o doc de decisão e as maquetas, nunca o Lab** (o Lab pode estar atrasado; se for preciso, ajusta-se o doc). Tokens novos entram no Unity como «Unity à frente» com o ID da decisão. Por isso Lab ~50 % e Unity 100 % correm em paralelo.
6. **Pacotes de implementação:** o doc validado parte-se em blocos; um ficheiro por bloco em `_6.15_Foundation_Review/plans/<d>/` (ex.: `plans/U-DC/`): brief curto (âmbito, tarefas) + as secções e imagens do doc a ler + as linhas de decisão inteiras + as 4 dimensões (design · código · Editor · dados) + passos, prints (4 looks + formatos que mudam), testes, fora do âmbito. O worker lê as secções e imagens antes do plan gate; nunca só um resumo.
7. **Lab ~50 %:** só o necessário para continuar bom para testar em telemóvel ao alto (tabela §10.2); variantes verificadas automaticamente, só o que muda vai a ele.
8. **Unity 100 %** (motor + todas as boas opções no Editor): plano enviado a ele (SendUserFile); limpezas entre domínios só com o OK dele. Cada bloco = motor (dados, regras puras com testes EditMode e mutação, serviços, linhas do Editor) + pele (vistas). O motor pode avançar antes da ronda de looks; a pele só depois. Sem kits: nunca escrever duas vezes.
9. **Fechar o domínio só quando ele diz** («vamos ao próximo»; skill `domain-review`): `domains/<d>/_<d>.md`, `_todo.md`, arquivo; apagar a info antiga.
- **Ecrãs canónicos:** `design_review/<d>/screens/` guarda um print atual por ecrã + `screens.json` (ecrã → print, IDs, e de que ronda vem cada parte boa). Cada estudo parte deles; uma decisão substitui o print canónico no mesmo dia; o doc final e a folha maqueta | Unity (`tools/sheet.py`) saem daí. Um elemento decidido nunca volta diferente.
- **Líder de domínio (2.º arquiteto) nos domínios grandes:** lê o histórico inteiro e faz o plano final limpo: (a) decisões por ordem cronológica, aceitando substituições parciais (ex.: só a linha de topo de um print); (b) as 4 dimensões, e por peça: local, ou token/elemento/página global partilhado; (c) todos os fluxos de uso. Eu reviso. Depois rondas com referências exatas; os builders recebem o resumo do líder + as linhas citadas, não o histórico todo.
- **Um domínio de cada vez, bem feito uma vez.** Lab à frente: o domínio seguinte decidido antes de o Unity acabar o atual.
- **Limites:** cada ronda tem um domínio; defeitos de outro domínio vão para o quadro desse domínio; uma página nunca mostra o que outro domínio vai refazer.
- **Templates centrais, clientes instanciam:** um esqueleto por funcionalidade na tab App (world container, Media kit, «Lay it on the wall»); os clientes só entregam dados.
- **Estilos = tokens da tab App:** transparência, volume, cor e brilho só nos tokens; nenhum componente afina a sua opacidade.
- **Visual no Lab, motores no Unity:** o aspeto decide-se nas maquetas; motores e regras implementam-se e testam-se logo no Unity, salvo quando vale testar antes no Lab.
- **Componente partilhado = plano inteiro primeiro:** todos os clientes e, por peça, as 4 dimensões; ele confirma; só depois construir.
- **Ordem:** a base antes do conteúdo; no Unity um bloco só arranca se aquilo em que assenta já lá existir.
- **Prioridade:** fazer bem → boa ordem → poucos tokens. As horas são estimativas, nunca metas.
- **Comentários dele:** leio-os uma vez por ronda (`read_all_comments`, nunca os agentes) → cada um vira linha com ID em `decisions/<d>.md`, com as palavras dele, no mesmo dia → «Comentários lidos até <hora UTC>» no topo do ficheiro → a ronda seguinte só lê os mais recentes. Nunca apagar comentários. O que ele não comenta = aprovado (linha aceite no mesmo dia; nunca voltar a perguntar).

## 1. Falar com o developer
- PT-PT, curto, bullets. Explicar uma vez, só com a resposta recomendada; uma linha por lançamento; cada ronda explicada uma vez, quando volta.
- O conteúdo em palavras, nunca só códigos; nomes claros dos docs (o domínio em palavras).
- Perguntas 🔔: primeiro o que a funcionalidade faz, depois a recomendação. Nunca formulários.
- Modo contínuo: não parar à espera; decidir pela recomendação e reportar.
- Cada relatório acaba com a tabela: bloco · estado · «Validado por ti?» (✅ / ❌ / técnico).
- Blocos técnicos (AR, serviços, rede, exportação, voz, inquéritos, testes): sem página; orientação curta no chat antes e depois.
- Docs e regras sempre v1: sem históricos nem changelogs.

## 2. Cada ronda
**Início, por esta ordem** (casa: `__AI_worker.md` §0.5, §2-§3; `__AI_Architect.md` §6):
0. **Condições:** entradas decididas e estáveis (nenhuma página por validar de que dependa)? Senão, primeiro a base. Unity e Lab em paralelo só quando o Unity não depende do que o Lab ainda vai mudar.
1. **Ordem** em `__AI_worker.md` §9 «And now» (nunca um brief com o como): `decisions/<d>.md`, o pacote do bloco, os prints de referência exatos, os testes por nome.
2. **Base:** o que já existe (código, linhas do Editor, dados, páginas, com caminhos).
3. **IDs marcados:** cada ID `[x] aplicado / mantido / N/A` ou `[!] conflito`; falta um → o plano volta.
4. **Duplicações:** procurar pelo que a feature faz; já existe → estender, nunca um segundo; cada passo diz «existe: <dono>» ou «nada encontrado: <pesquisas>».
5. **Plan gate:** o plano volta para mim. Aprovo só se: (a) leu o ficheiro de decisões inteiro e todas as rondas do doc com os prints, não só o doc final; (b) lista por ecrã os bons detalhes de cada ronda e onde entram; (c) cada passo diz «existe: <dono>» ou «nada encontrado: <pesquisas>»; (d) usa só tokens e peças da tab App e as peças do DC/WC já feitas. Falta uma → volta (completude acima de eficiência).
6. **Go** (Unity: só com o doc final validado por ele, o pacote do bloco e o plano enviado; a pele só com a ronda de looks + formatos validada).
7. **Pele = maqueta (ponto de validação fundamental; casa `visual-check` §1):** o design no Unity é igual à maqueta e ao doc de decisão. Cada ronda de pele entrega folha lado a lado por ecrã (maqueta | Unity) + lista de diferenças: igual / ainda não feito → bloco / errado → corrigido antes do commit. Nenhuma adaptação de aspeto aprovada por mim ou pelo agente: não cabe → para, 🔔 a ele com os dois prints. Eu confiro a folha antes de mostrar.

**Build:** implementar e compilar → **volta visual** (prints de cada ação, julgados como design; `visual-check`) → print feio bloqueia → testes da funcionalidade → commit.
- O design serve o uso; só elementos da tab App (elemento → override → elemento novo que ele decide); imagens grandes atrás, volume, um ponto focal; contraste de texto ≥ 4,5:1 nos píxeis finais (vidro claro 82 %, escuro 92 %); cada toque responde, Reduzir movimento respeitado; uma só maneira de fazer cada coisa; Editor: cada linha muda a app, tudo dentro do seu componente.

**Fechar:** confiro os prints ID a ID. **Pronto** = prova refeita por mim; palavras de estado não são prova.

**Testes:** só os que o brief nomeia; CORE e FULL só por ordem minha; nunca «por segurança»; nunca bloquear uma ronda à espera de uma fila. Cadência: §10.8.

## 3. Custos, paralelo e máquina
- Nunca Fable. Opus para o difícil e o design; Sonnet para padrões; Haiku para pesquisas. Trabalho pequeno (ex.: arrumar este doc) faço eu.
- Paralelo só se for seguro: um dono do Unity; um builder do Lab em `src/`; briefs, maquetas e páginas ao lado. E só com condições para acertar à primeira.
- Sem orçamento de tokens: o worker acaba a tarefa mesmo com compactações e reporta bem; eu audito (ou lanço um auditor). Rondas planeadas pequenas o bastante para um plano revisível.
- **A cada 24 h:** `python tools/rules_check.py`; se acusar, corro a skill `guidelines-review`. Frases proibidas novas: uma linha em `tools/rules_banned.txt`.
- Uma coisa pesada de cada vez: lock `ts_heavy.lock`, ≥ 1,5 GB livres; nunca apagar o lock de outro. FULL do Unity só com as capturas do Lab paradas (turnos).
- Unity aberto há mais de 12 h → o dono do Unity reinicia-o antes de uma ronda ou de testes pesados (receita: worker §6); nunca pedir ao developer.

## 4. Git e segurança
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
- **Briefs:** `scratchpad/<ronda>_go.md`. Sem tracker partilhado: o que falta = §10.
- **Lab:** https://claude.ai/artifact/7JRP5QuZwQNg3592A59ATc · kits antigos só referência: `_6.8`, `_6.9`, `_6.10`.

## 10. Quadro (só o que falta; atualizado a cada ronda)
Atualizado: 09 dez, tarde.

### 10.1 Big picture até à entrega da tese (março 2027)
- **Calendário** (`_6.0` §4.3; reler de 2 em 2 semanas): lista de conteúdo congelada 18 dez · guião do tour 5 jan · mascote 6 jan · conteúdo pronto 8 jan · vozes 8-10 jan · instrumentos provados até 15 jan · ética aprovada antes de 25 jan · semana de prontidão 18-22 jan · **testes 25-31 jan** (tablet dele, parede impressa) · fevereiro: M2c, Chafariz, PUB · **março 2027: entrega da tese**.
- **Depois dos testes:** M2c Editor e Publicar → M14a Chafariz → PUB (servidor intermédio do Ask) → M12a → M6 momentos → M7 jogos → M8 jogar em grupo → M9 a cidade hoje → M11 álbum → M12b → M14b → M15 lançamento.

### 10.2 Tabela de fidelidade (quando o Lab está «feito» para um domínio)
| Dados · linhas do Editor · palavras | Fluxo | Aspeto (Base) | Tablet/deitado | Movimento | Média |
|---|---|---|---|---|---|
| 100 % | 90 % | 80 % | 70 % (só onde o layout muda) | 60 % | 30 % (rascunhos) |
- AR, dispositivo, desempenho → spikes no Unity. Os testes do Lab só guardam decisões.

### 10.3 Tarefas (por ordem)
| Tarefa | Planeamento | Lab | Unity | Próximo passo | Espera por |
|---|---|---|---|---|---|
| **Visitar um lugar** (DC) · pista 1 | ✓ fechado: DC3..7 + LY2/LY2b; pacotes U-DC11..22 com notas LY2 (2d8096a) | ~50 % depois | ✓ U-DC12 5a58b6e · motores U-DC13 92200aa, U-DC14 a5fe80d, U-DC15 da7551e · ✓ U-DC16 502c120 · U-DC17 58a80db · U-DC18 11db2fb · U-DC19 9f2ac3a · ✓ pele U-DC15 0f0c0c7 (+ Mini corrigido) · ✓ pele U-DC14 392eeb5 · ✓ U-DC20 4aa1527 · ✓ U-DC11 84a555a (Locate fora) · ✓ limpeza 734b571 (DefaultsPinned verde, palavras Locate fora) · ✓ pele U-DC13 0edb178 · ✓ correção aabb203 · ✓ U-DC22 ded492f + U-DC22b e2043c5 · auditoria DC-01..299 feita, decisões marcadas (772805b) · ✓ U-DC21 95200ba (poses 2D; modelo 3D 6 jan entra pelo contrato: walk/point/look/idle, rig head+body, luzes quentes) · DC 100 % | a seguir: pele U-DC13 (após OK LY2c) → U-DC21 (modelo 3D, 6 jan) → U-DC22 + Formatos | ✓ LY2c (exceto faixa) · ✓ LY2-38 (11 dez) |
| **Média** (MD) · pista 2 | doc MD2 `EmJJuzn2gSN3kbEmpxLf6c` (v 1797114346-0c54) · media.md até MD-545 · ✓ doc final + rondas até MD20 aceites (12 dez; MD-531..544 + 5 linhas DC) · lead persistente `a84f4aa40b3be1b64` + `plans/U-MD/_ledger.md` | — | ✓ U-MD1a/1b, 2a, 3a, 16a, 16b, 4a, 8a (e0f3bf9), 6a motor (de608b7) | lead: próximo pacote (ordem em `U-MD_media_plano.md`); peles U-MD2b/3b/4b/6b depois do LY-MD validado; U-MD15 = adaptação do Guia (MD-513 + MD-531..538) | 👀 LY-MD `DNwwevj3DfvbmFoLVkuePH` (notas dele aplicadas?) |
| **Caminho da app** (NB-60) | histórico do caminho é da app; dono AppShell (`RouterRule.History` = lista {ecrã, endereço, estado} + o `Followed` da Média; `TakeoverView._returnTo` funde, NB-73) · ✓ AP1 aceite (NB-61..78) menos a raiz · ✓ AP1b aceite 13 dez (NB-79..84) · ✓ pacote `plans/U-AP1/U-AP1_go.md` (caf17d8; MD-547..552 aceites) · ✓ U-AP1a motor (00070d0; EM 164/164, PM vizinhos verdes isolados) · ✓ U-MD7a motor (6250fb1; som/vídeo → Media/Playback, um só MediaPlayback, 3 regras, «Scrolls to the list») · ✓ U-AP1b pele (3492475; prints TestEvidence/U-AP1b, mostrar 06a ao dev) · ❌ NB-89 rejeitado (topo do cartão = maqueta) · ✓ auditoria 8a115a7 (`plans/AUDIT_maqueta_vs_unity.md` + `plans/audit_mu/`: 44 errado, 13 não feito, 34 igual, 8 sem print) → U-AP1c cabeça (espera print AP1c meio ecrã + OK dele) · ✓ U-DC24 corpo 9438b0e (= maqueta; + bloqueio do TimeSweepRunner corrigido; resta: chip do tempo abaixo do painel do Azu? vs maqueta; «Show On The Wall» duplicado no quadro; célula `card.blocks.quick-facts-its-life-line` do índice; letra display Playful → pergunta) · ✓ AP1c prints publicados (🔔 A/B) · U-DC23 acertos DC (espera P2-P4 dele: cores da barra, barra com Mini, ✦) · ✓ revisão das regras dbf5e09 (🔔 F1-F4: orçamento, Refresh mais curto, arquivar _7.0/__AI_models, 4 memórias) · ✓ U-FX1 d8e716b (cantos dourados fora das páginas, 5 reds verdes, arrastar 6b, endereço 0-based; resta: ecrãs da app como Control row → ronda AppShell; DC-01 herói a Full → ronda de aspeto do cartão) · depois U-MD7b: rec. R «Home › lugar › … › anterior» (NB-79/80), caminho sempre visível fora das bases (NB-81 ⚠ subtítulo tipo·data → 1.ª linha do painel do item, Média MD-281/486), parede AR = «Home»/«Início» (NB-82 ⚠ ar-screen + navbar) | — | U-AP1 após eu rever o pacote | ✓ |
| **Formatos** (LY) | LY1 `K8nqKBfA2jk5x75rQn4WKq` (LY-01..19) · LY2 ✓ no geral + LY2b ✓ (LY2-12..25) · 👀 LY2c publicada (LY2-26..34: fita sem sombra, faixa 0→36 % real, fundo do painel Playful = Premium, ações do chat marcadas) | — | ✓ bloco Formatos dfe5ad9 · 1c2fcb6 · f7d0ccd · 3e3fd37 · 67114df · ✓ fix 3 ebd976d (faixa no lugar do painel; ao alto em Half fica no pé) (LY-01..19 aceites 11 dez; folha lateral, carril, tablet, Mini, linha 1.3.4) | LY2c → ele valida → pele U-DC13 | 🔔 LY2c; OK LY1 |
| **Tab App · valores globais** (AT/GL) | ✅ `APP_tab_plano.md` | ✅ L-AT1 | U-GL1-3 ✓ | linhas «Panel glass»/«Sheet glass» no Editor; varrer literais; entram as peças do DC3 (Botão avatar, Voice recorder, «Gold ink», ícone send) | doc final DC3 |
| **Efeitos** (FX) | ✅ `FX_kit_efeitos_plano.md` | — | E1-E5 ✓ (U-FX3) | E6 parallax do cartão · E7 modelos de página · E8 etiquetas da parede · E9 | — |
| **Contentor no mundo** (WC) | ✅ `domains/world-container/` | ✅ | ✅ U-WC4 | novo cliente «o lugar escolhido a meio ecrã» (DC-88); abertos em §10.9 | OK dele em DC-88 |
| **On tap** (OT) | ✅ OT-126..132 | ~50 % ✓ | U-OT13 ✓ | toque real no tablet; campos de guiar no Editor por ver | aparelho |
| **Cartão: fluxo + guia no cartão** (WP) | ✅ WP7 | ✅ L-DC3..5 | ✅ U-DC2/3 | restos em §10.9 | — |
| **Barra de navegação** (NB) | ✅ NB2 | ✅ | ✅ df60639 | `domains/navbar/_todo.md`; fechar | ordem dele |
| **Revisão entrada → On tap → cartão** (4 estilos) + docs finais + `domain-review` | — | — | — | depois de Visitar um lugar e Formatos | — |
| **Seguintes** (rec., a confirmar com ele) | Pesquisa (`domains/search-games/`) → Marcadores/LOD + Vida da parede (com as Animações da MD-68) → Percursos e jogos (Jogos sai do cartão, DC-98) → Guia IA → Tempo → Avisos RA (AR-C1/C2) → Inquéritos · novos: Partilha («compor/partilhar», MD-67), Visitar/«Learn more» (DC-98) | | | | ele escolhe |

### 10.4 Páginas abertas para ele
| Página | Estado |
|---|---|
| Visitar um lugar DC3 · `7361oVCyjzEMDHnJ2SRe6S` | ✅ aprovada; ly2.html: LY2 ✓, LY2b ✓, 👀 LY2c publicada |
| Média MD2 · `EmJJuzn2gSN3kbEmpxLf6c` | ✓ U-MD1a/1b, U-MD2a, U-MD3a, U-MD16a, U-MD16b, U-MD4a, U-MD8a (e0f3bf9) · 👀 MD18 publicado (MD-475..492) · ✓ MD18 + MD19 aceites (MD-514 → D) · 👀 MD20 publicado (MD-531..544; v 1797114346-0c54) · ✓ U-MD6a motor (de608b7; histórico fora → app, NB-60) · ⏳ AP1 caminho da app · U-MD6a espera MD18 · peles U-MD2b/3b/4b esperam MD18 · 👀 LY-MD `DNwwevj3DfvbmFoLVkuePH` · MD-459 (linhas empilhadas nos Pontos) mostrar-lhe | 🔔 MD18 (5) |
| Formatos LY1 · `K8nqKBfA2jk5x75rQn4WKq` | 👀 por validar |
| Média MD4 · `D4wUHXUtEz5unSL1LmuADB` | ⏸ não ler; junta-se à MD2 consolidada |
- **Antigas ainda 👀, por arrumar** (§10.9): OT7 `MdCNDG4xjr55UJyG7AL5SM`, WP2 `4SQbiNUcA2TqwsEkUG1J17`, WP3 `9vP3dKecb9e22gHhAn5k8H`, UAR1 `VBvUpzYLnvY4nNTVveHxPF`, A+B 2.ª `7fHzb7NnCXqneMrzU3or6h`, V7g `24GhPbq3q54KATBmV8Z9vb`. Informativa: tab App `763CC1zXytJc8HJT1Kowec`.
- **Arquivo** (✅, comentadas ou substituídas): DC1 `PKSfXwtCE5Snz3Y1Ppqgiz`, DC2 `BqKkzHZhJdzX746DvSdADD`, DC2-R `Sge1rbJQTUqt6S1FLdVCv8`, DC2-S `Cj8oa4TmUoUZnn7Pfbmp8E`, NB2 `FppodhQhxwtaCrBuC9i9mL`, V2c `Mzxwqc6YKbYMYDgAL5nCST`, V7m `XbvP8JjfiqaJCNHYfCxVa6`, V7k+V7l `4nFEgHC3qjXbCcoCcafFKA`, V1 `1awbpSdgZSnpSk4V8mvKSV`, V1f2 `CjS6bdxWT9NZ2irw3tJT4z`, V1f4 `TFc2G8uHxcmZUWqGA5brPi`, V7c+V7d `KPSp7mbrwDoVb9XcyTvou6`, V2 `X4JiAswzn76xTT197HHnNX`, V7e `55vyAdWjGLcaUGa7ZLcYs4`, V7d2 `CPsfFsh9QPoN7ojjgLc8Eo`, World container `AsnaFkC2V1NZrMkGhpb1WS`, V3 `EE18nfKnLXVXTH3pRfzKuR`, V4 `7qqd6djnZATBhRkSg4Hp2b`, WP7 `FBvirzL9gJL1NWT4f7mjA9`; substituídas V1f, V1f3, V7d2 construída, A+B, V2b, V2b2.

### 10.6 Lab: só o necessário
- Cada domínio fechado no Unity → o Lab só leva os estados/tokens precisos para os domínios seguintes.
- Vermelhos antigos e reconfirmações: só quando um domínio os tocar (lista em §10.8 e §10.9).

### 10.7 Conteúdo que ele decide
- **Inquéritos** (SUS-PT, UEQ-S PT, saída, contexto, conhecimento): na semana antes dos testes. O motor está pronto.
- **Minutos dos tours de uma só fonte** (passo 0 da V7g). Uma 3.ª parte funda no Torreão: intencional?

### 10.8 Cadência recorrente (com a última vez)
- **CORE** a cada 4-5 rondas (Unity ≤ 15 min; um EditMode inteiro conta como CORE; Lab ficheiro a ficheiro, lock por ficheiro). **FULL** a cada 12-15 rondas, depois de blocos fundidos (à noite ou com ele fora) e na véspera de uma build para um aparelho (≤ 60 min, partes de ≤ 15 min, lock por parte). Um bloco que passe um teto corrige-o no mesmo bloco.
  - **Unity:** último CORE 08 dez em c6a687c (EditMode 3311, 13 vermelhos → 4 na APPU-2g + 8 IMGUI; PlayMode por correr). Último FULL 09 dez, noite (EditMode 3455/0; PlayMode 1325, 15 vermelhos reais + 6 flakes de toque → U-RED ✓ 93b8d2e); Card 1 passa os 15 min → partir em dois.
  - **Lab:** último CORE 09 dez, noite (c1e7a55): 41 ficheiros, 29 verdes, 12 vermelhos de testes velhos, entregues ao domínio que os tocar: Detail card 10b, 10e · guia 8o, 9dd, 10n (voz) · tab App/tema 10h, 10r, 10u, 10v, 10w, 11c, 11l. FULL do Lab por marcar.
- **Antes de uma sessão num aparelho:** FULL + DeviceBuild na véspera (régua 6 cm, toque real, gestos); só quando há sessão marcada.
- **Eficiência do processo**, 1× por dia (`__AI_Architect.md` §8): tempo por fase, tokens, testes não pedidos, rondas só de reparação, pistas paradas. Última: 06 dez.
- **Auto-revisão do sistema** a cada 4-5 rondas (`guidelines-review` SELF). Última: 09 dez (este Refresh arrumado).
- **Manutenção** a cada 12-15 rondas e antes de um fecho: `test-suite-review` → `code-health-review` → `guidelines-review` FULL. Último guidelines FULL: 08 dez.
- **Calendário** relido de 2 em 2 semanas (`_6.0` §1). Próxima: 16 dez.
- **Antes da publicação na loja:** a revisão «Before publishing» de créditos e licenças (`30` §2).

### 10.9 Pontas soltas (cada uma com dono ou recomendação)
- **Páginas antigas 👀** (OT7, WP2, WP3, UAR1, A+B 2.ª, V7g): rec. fechar OT7/WP2/WP3 (substituídas por OT-126..132 e WP7); UAR1, A+B e V7g → perguntar-lhe se ainda têm perguntas abertas (V7g: 4 perguntas do Explorar/Procurar/Tu → domínio Pesquisa).
- **Densidade do vidro Premium escuro no Unity** (sem desfoque vê-se o fundo; Lab 0,92) → tab App, decidir com prints.
- **Contentor no mundo:** TsSpinner roda escondido; 2 escritores da barra de pesquisa (OK dele); consts do EdgeIndicatorView não leem `--ts-edge-*`; foto da parede 1280 px suave.
- **On tap:** 🔔 sombra do pé da pesquisa (Premium claro).
- **Cartão (Detail card):** faixa escura vazia por baixo de «Listen» no meio ecrã (some com o DC3) · fundo cinzento do cartão a meio no Playful (DC-10) · sobretítulo «ABOUT» encostado à esquerda no tablet na parede · `card-audio__words` 17 px numa linha de 48 → flake de 1 px no LocateFab (some com DC-88).
- **Média (12 dez):** PtPerCm×3 limpeza (OK dele) · bloco Feedback SU-06 (registo da visita) · port das Eras do Tempo antes do U-MD4b · revisão do World container (MD-276) antes do U-MD10 · linhas tap_point (MD-415) com as peles · aplicar o movimento `start_heading` no U-MD8b · mostrar-lhe MD-459 (linhas empilhadas nos Pontos) · Editor: «Full screen commands» mostra «2» sem «s» · ctx Media acima do limite (--focus) · teste [Explicit] da caminhada fica para os prints do U-MD6b · `ElementMediaRule.FrameAspect` (Card) = mesma regra que `ItemFrameRule` → juntar no U-MD6b
- Reds fora dos blocos (desde U-DC7?): PM NavBar `StickyActionShown`, `TheDefaultBar_Floats` («picture never held still»); Card nav `ALiveEdit` (sem secção Ar), `ASwitchToAnotherPoint` (5 vs 4), `AFamilyOfOne` (sem Guides) → ronda curta Sonnet do dono Card.
- **Média:** MD-C1 (Botão Guia antigo nos prints MD5, corrigido no MD6); contraste do «1580s» na barra do tempo 4,11-4,53 (domínio Tempo).
- **Visitar um lugar (do Unity):** print do Editor (escuro) da linha Scroll Depth (próxima ronda de prints do Editor) · teste PlayMode do «Off» do Scroll Depth (PoiCardHeroSceneTests) · folha lateral/carril em paisagem LY2-43 (bloco Formatos) · fita Playful inexistente no Unity LY2-42 (Estilos) · «Seven months of opera» 2,2:1 no tablet Premium (pele U-DC13) · ▶ por foldout no Editor não existe (ronda de ferramentas do Editor) · apontar do Azu quase igual ao parado (pedir clip na revisão do modelo) · luzes próprias da figura 3D (U-DC20) · renomear imagem corta os pormenores (Média) · SubRow da «More» (quando existir) · ctx Guide/Card acima do limite (ctx/--focus) · `GuideCardStrip` ainda com `Marked` (pele U-DC13) · ReadAlongSceneTests no tier Guide · modelo do Azu sem pose `sit_on` nem `point` real (pedir na revisão do modelo) · luzes quentes da figura só com o rig 3D (U-DC21) · DC-219 cometa do lado da coisa (pele U-DC13) · valores do toque longo/largar no `DropHomeRule` até haver mapa de gestos (Média) · véu do gravador desfocado ao vivo → congelado numa ronda de performance · chip que não cabe fica escondido (sem linha a rolar por agora) · alvo maior que a área da câmara pode passar a banda · CTX Guide, Wall e Services acima do limite (decidir ctx/--focus/dividir) · regiões da foto da parede `w:…/d:` (Média) · som `card.card.sound.locate` a renomear (ronda de som) · DiscShare 0,66 medido → ler do sprite (ronda dos marcadores) · print do Editor 7.1 «Walks to what it shows» (escuro) por tirar · U-DC21 só fotos LivingRoom (sol/sombra por testar) · ✓ imagens de referência: as 19 apagadas de vez (dev, 80687c0)
- **Unity:** DC-119 ✓ (tolerância 1 no `TsAvatarButton`: aplicar no próximo bloco Unity, guarda verde depois) · DC-120/121 limpeza · `CardGalleryTests` ~27 min (DC-124) · próximo CORE: + UiKit/LiteralGuard/DomainCategory guards e CardFlowSceneTests (U-DC5 tocou-lhes) · voz real no Botão avatar (DC-108) · gravação real do micro (RECORD_AUDIO) com o M15 Ask · a pesquisa (Find) adota o avião/micro do TsField (DC-93) na sua ronda · TaxonomyTableClickTests.OutlineLabelCell · drawers mortos looks.focus-ring/motion-level · o guarda de literais conta transformações calculadas · M3c fora do `builtBlocks` · marcadores pequenos na parede sem RA · Tempo: ordem do 3.3.1, linha «The axes», port dos looks da hora do dia, dono do `time.grows` · Adaptive Performance provider (com o aparelho) · README do kit do guia: linhas da voz do telemóvel (`_6.10` §3 l79, §5 Q6 l128-129, §6 l152 e l164) · GUIDs dos grupos de voz (`__mixed_TODOs`) · M13c (com o PUB) · FULL: partir a PlayMode da Framework em grupos de ≤ 15 min.
- **Lab:** test15c/geo-way · ponto «off» fraco no botão branco · painel RA corta em telemóvel deitado (→ Formatos) · «Use the wall photo» só na sessão · reencontrar a parede · SystemNotice/Taxonomy antigos · Aurora a 5 cliques · vermelhos antigos: test9t, test11l [one], test11z [ontap], test10p, test10i/10j, test10x · receita da cópia do CORE: juntar `Services/Runtime/Ui/Theme/Generated/` ao `git archive` · `export_lab_theme.js` parte desde a V7a · auto-teste com 1410 «NO EFFECT» → triagem · testes talvez desatualizados pelo E1: test11n, test9y, test13d, test9l, test9k.
- **Antigos, por confirmar:** descrições com mais de 15 palavras (953) → STRICT · renomes pequenos (POISearchIndex → SearchIndex…) · regravar `rt_ambient` · Places tab só linhas visíveis · Sentry · `TsMediaFrame`/`TsMaskedImage` (→ Média) · kit M3 depois da L2c (kits só referência: largar?).
