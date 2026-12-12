# Refresh do Arquiteto — a única fonte de acompanhamento
Ler depois de cada compactação e sempre que o developer pedir. §0-§7 = a maneira de trabalhar (cada regra uma só vez; em caso de dúvida ganham as casas completas: `__AI_Architect.md`, `__AI_worker.md`, `.clinerules/`, skills). §10 = o quadro de tarefas. Sem diário: o registo é o chat.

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
- **Um domínio de cada vez, bem feito uma vez** (Dev 08 dez). Lab à frente: o domínio seguinte decidido antes de o Unity acabar o atual.
- **Limites:** cada ronda tem um domínio; defeitos de outro domínio vão para o quadro desse domínio; uma página nunca mostra o que outro domínio vai refazer.
- **Templates centrais, clientes instanciam:** um esqueleto por funcionalidade na tab App (world container, Media kit, «Lay it on the wall»); os clientes só entregam dados.
- **Estilos = tokens da tab App:** transparência, volume, cor e brilho só nos tokens; nenhum componente afina a sua opacidade.
- **Visual no Lab, motores no Unity:** o aspeto decide-se nas maquetas; motores e regras implementam-se e testam-se logo no Unity, salvo quando vale testar antes no Lab.
- **Componente partilhado = plano inteiro primeiro:** todos os clientes e, por peça, as 4 dimensões; ele confirma; só depois construir.
- **Ordem:** a base antes do conteúdo; no Unity um bloco só arranca se aquilo em que assenta já lá existir.
- **Prioridade:** fazer bem → boa ordem → poucos tokens. As horas são estimativas, nunca metas.
- **Comentários dele:** leio-os uma vez por ronda (`read_all_comments`, nunca os agentes) → cada um vira linha com ID em `decisions/<d>.md`, com as palavras dele, no mesmo dia → «Comentários lidos até <hora UTC>» no topo do ficheiro → a ronda seguinte só lê os mais recentes. Nunca apagar comentários.

## 1. Falar com o developer
- PT-PT, curto, bullets. Explicar uma vez, só com a resposta recomendada; uma linha por lançamento; cada ronda explicada uma vez, quando volta.
- O conteúdo em palavras, nunca só códigos; nomes claros dos docs (o domínio em palavras).
- Perguntas 🔔: primeiro o que a funcionalidade faz, depois a recomendação. Nunca formulários.
- Modo contínuo: não parar à espera; decidir pela recomendação e reportar.
- Cada relatório acaba com a tabela: bloco · estado · «Validado por ti?» (✅ / ❌ / técnico).
- Blocos técnicos (AR, serviços, rede, exportação, voz, inquéritos, testes): sem página; orientação curta no chat antes e depois.
- Docs e regras sempre v1: sem históricos nem changelogs.

## 2. Cada ronda
**Início, por esta ordem** (casa: pacote do worker §0.5, §2-§3, §6):
0. **Condições:** entradas decididas e estáveis (nenhuma página por validar de que dependa)? Senão, primeiro a base. Unity e Lab em paralelo só quando o Unity não depende do que o Lab ainda vai mudar.
1. **Brief** `scratchpad/<ronda>_go.md`: nomeia `decisions/<d>.md`, as secções e imagens do doc de decisão a ver, e os testes que o agente corre; num bloco Unity, aponta o pacote do bloco (§0.6).
2. **Base:** o que já existe (código, linhas do Editor, dados, páginas, com caminhos).
3. **IDs marcados:** cada ID `[x] aplicado / mantido / N/A` ou `[!] conflito`; falta um → o plano volta.
4. **Duplicações:** procurar pelo que a feature faz; já existe → estender, nunca um segundo; cada passo diz «existe: <dono>» ou «nada encontrado: <pesquisas>».
5. **Plan gate:** o plano volta para mim. Aprovo só se: (a) leu o ficheiro de decisões inteiro e todas as rondas do doc com os prints, não só o doc final; (b) lista por ecrã os bons detalhes de cada ronda e onde entram; (c) cada passo diz «existe: <dono>» ou «nada encontrado: <pesquisas>»; (d) usa só tokens e peças da tab App e as peças do DC/WC já feitas. Falta uma → volta (dev 12 dez: completude acima de eficiência nestas rondas).
6. **Go** (Unity: só com o doc final validado por ele, o pacote do bloco e o plano enviado; a pele só com a ronda de looks + formatos validada).

**Build:** implementar e compilar → **volta visual** (prints de cada ação, julgados como design; `visual-check`) → print feio bloqueia → testes da funcionalidade → commit.
- O design serve o uso; só elementos da tab App (elemento → override → elemento novo que ele decide); imagens grandes atrás, volume, um ponto focal; contraste de texto ≥ 4,5:1 nos píxeis finais (vidro claro 82 %, escuro 92 %); cada toque responde, Reduzir movimento respeitado; uma só maneira de fazer cada coisa; Editor: cada linha muda a app, tudo dentro do seu componente.

**Fechar:** confiro os prints ID a ID. **Pronto** = prova refeita por mim; palavras de estado não são prova.

**Testes:** só os que o brief nomeia; CORE e FULL só por ordem minha; nunca «por segurança»; nunca bloquear uma ronda à espera de uma fila. Cadência: §10.8.

## 3. Custos, paralelo e máquina
- Nunca Fable. Opus para o difícil e o design; Sonnet para padrões; Haiku para pesquisas. Trabalho pequeno (ex.: arrumar este doc) faço eu.
- Paralelo só se for seguro: um dono do Unity; um builder do Lab em `src/`; briefs, maquetas e páginas ao lado. E só com condições para acertar à primeira.
- Rondas até ~350 mil tokens; parar um worker a ~450 mil.
- Uma coisa pesada de cada vez: lock `ts_heavy.lock`, ≥ 1,5 GB livres; nunca apagar o lock de outro. FULL do Unity só com as capturas do Lab paradas (turnos).
- Unity aberto há mais de 12 h → reiniciar antes de uma ronda ou de testes pesados.

## 4. Git e segurança
- `git add -- <caminhos>` + `git commit -m "…" -- <caminhos>`, nunca `add -A`; nunca push; com o Unity aberto nunca mudar de branch: `git update-ref refs/heads/master HEAD`, nunca `git push .`.
- Chaves: nunca imprimir, commitar ou publicar; procurar chaves antes de cada commit e publicação. Nunca publicar ficheiros que não li.
- Não tocar: `___todo.md`, `___oliv.md`, `___meu.md`, `__cond.md`, `.claude/settings.local.json`, `IPCE/`.

## 5. Média gerada
- Vozes: Azure F0, Ryan · Duarte, grátis: gravar sem perguntar e dizer os caracteres gastos. Outros média pagos: perguntar antes.
- No Lab só rascunhos, escolhidos pelo «uau».

## 6. Factos fixos (nunca voltar a perguntar)
- Parede impressa = a final. Testes no tablet Android dele.
- Formatos: pontos de quebra gerais telemóvel/tablet; nada espera pela sessão no tablet.
- Línguas: PT (por «tu») e EN. Média toda dentro da app. Sessões exportadas sem fios. O Ask com o Claude entra nos testes.

## 7. Onde está cada coisa
- **Plano:** `_6.0_Unity_Implementation_Plan.md` §4 (calendário §1). **Planos Unity:** `_6.15_Foundation_Review/plans/`.
- **Decisões:** `_4.2_TileStories_Lab/design_review/decisions/<d>.md` (`_index.md`; uma linha por decisão, ID + [ ]). `_4.12` = folhas antigas, só fonte.
- **Domínios:** `proj_guides/domains/<d>/` (`_<d>.md` plano, `_todo.md`, o resto arquivo).
- **Páginas:** `_4.2_TileStories_Lab/design_review/`, publicadas como artifact (formato em `design-study` §2).
- **Briefs:** `scratchpad/<ronda>_go.md`. Sem tracker partilhado: o que falta = §10.
- **Lab:** https://claude.ai/artifact/7JRP5QuZwQNg3592A59ATc · kits antigos só referência: `_6.8`, `_6.9`, `_6.10`.

## 10. Quadro (só o que falta; atualizado a cada ronda)
Atualizado: 09 dez, tarde.

### 10.1 Big picture até à entrega da tese (março 2027)
- **Calendário** (`_6.0` §1; reler de 2 em 2 semanas): lista de conteúdo congelada 18 dez · guião do tour 5 jan · mascote 6 jan · conteúdo pronto 8 jan · vozes 8-10 jan · instrumentos provados até 15 jan · ética aprovada antes de 25 jan · semana de prontidão 18-22 jan · **testes 25-31 jan** (tablet dele, parede impressa) · fevereiro: M2c, Chafariz, PUB · **março 2027: entrega da tese**.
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
| **Média** (MD) · pista 2 | doc vivo MD2 `EmJJuzn2gSN3kbEmpxLf6c`; ronda 4 MD7 (MD-95..106 rec.); ✓ MD8 ronda 5 publicada (MD-107..126): fluxo e estrutura (página Média única? página «ver 1 item» comum? sub-row?), grafo de entidades 1:N/N:N, vista Animação, linha de períodos (estilos), Lay it on the wall Visita = encaixe a ~10 %, guia/som/háptica no WC, grafo desde o botão Média | — | — | MD8 → ele comenta → consolidar → juntar MD4 → doc final → looks+formatos → pacotes | 👀 MD9 ronda 6 (1796939755-9aa7, MD-127..146) · 🔔 MD10 ronda 7 publicada (1796965869-34ab, MD-147..165; filtros/tempo, C2 um só painel, Animate na lista, bloco Best of, Lay it on the wall como 2.ª página do item em RA) · 🔔 MD11 ronda 8 publicada 1796971030-640b, MD-166..183, 65d2915 (When elevado, um só botão de filtro, tokens da tab App, banda branca na app, «see it on the wall» = o modo Parede? cartão inteiro imersivo em RA, apps de referência) · 🔔 MD12 ronda 9 publicada 1796992729-99f9, MD-184..204, 47dc52e (18 coment. de 11 dez: o cartão no mundo — 1 world container por POI, doca = mini-página com auto-leitura/altura livre/abas que recolhem, imagens que voam para o mundo, ≥5 variantes, Animate como aba, fluxo desde o marcador; botão de filtro inteiro, afordância do When) |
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
| Média MD2 · `EmJJuzn2gSN3kbEmpxLf6c` | 🔔 MD11 + MD12 publicadas · ✓ MD-01..269 aceites · ✓ doc final validado 12 dez (MD-01..280; MD-275..280 dos comentários de 12 dez) · ✓ uma só folha (TsSheet dona, cartão cliente; fundir duplicados) · ⏳ LY-MD 2a (Premium claro + formatos; IDs MD-281..299) · ✓ pacotes 2a 380d0c9 (_README, U-MD1..3, plano mestre corrigido, MD-300..318) · ✓ pacotes 2b aab4d92 (U-MD0, 4..15; MD-319..329; lista do que a revisão WC entrega no topo do U-MD10) · 🔔 2 cruzadas: animações = Wall Life (MD-328), família «animate» na ordem do cartão · U-MD1: plano aprovado, prints vistos, parado antes do código (compactação) → novo worker em 2 rondas U-MD1a (dados) / U-MD1b (regras, serviço, Editor) com scratchpad/umd1_handoff.md, depois de o developer reiniciar o Unity (aberto desde 11 dez 12:20) · por corrigir no doc final após LY-MD: linhas 293 (testes existem), 280/330 (MD-271→280), 246 (Type/), 266 (celebrate), 268 (media-kit.json) · revisão WC (MD-276) antes do U-MD10 · ✓ MD-01..262 aceites 11 dez · MD15 publicada 1797024415-915d, MD-247..262, 8bd9e47 (barra de itens em baixo, separador de botões sob a peça, doca que escala, Animate = Média + item, outras abas, painel do Guia sobre a doca; ronda de adaptação DC listada MD-260) · MD14 ronda 11 publicada 1797008199-398c, MD-226..246, 0612f4b: pares página no ecrã ↔ página no mundo, todos os botões → resultado/painéis, nota-pergunta, cápsula desenhada, comandos por tipo, Guia = visita toda, ajuda da 1.ª vez, árvore de esqueletos no Editor · 🔔 MD13 ronda 10 publicada 1796999948-345d, MD-205..225, 379dd17 (só telemóvel Premium claro): doca por aba no mundo, On tap com as abas (Enter → Guia), miniatura no link, cápsula compacta, parede perdida → «ver no ecrã?», Immersal |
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
- **Média:** MD-C1 (Botão Guia antigo nos prints MD5, corrigido no MD6); contraste do «1580s» na barra do tempo 4,11-4,53 (domínio Tempo).
- **Visitar um lugar (do Unity):** print do Editor (escuro) da linha Scroll Depth (próxima ronda de prints do Editor) · teste PlayMode do «Off» do Scroll Depth (PoiCardHeroSceneTests) · folha lateral/carril em paisagem LY2-43 (bloco Formatos) · fita Playful inexistente no Unity LY2-42 (Estilos) · «Seven months of opera» 2,2:1 no tablet Premium (pele U-DC13) · ▶ por foldout no Editor não existe (ronda de ferramentas do Editor) · apontar do Azu quase igual ao parado (pedir clip na revisão do modelo) · luzes próprias da figura 3D (U-DC20) · renomear imagem corta os pormenores (Média) · SubRow da «More» (quando existir) · ctx Guide/Card acima do limite (ctx/--focus) · `GuideCardStrip` ainda com `Marked` (pele U-DC13) · ReadAlongSceneTests no tier Guide · modelo do Azu sem pose `sit_on` nem `point` real (pedir na revisão do modelo) · luzes quentes da figura só com o rig 3D (U-DC21) · DC-219 cometa do lado da coisa (pele U-DC13) · valores do toque longo/largar no `DropHomeRule` até haver mapa de gestos (Média) · véu do gravador desfocado ao vivo → congelado numa ronda de performance · chip que não cabe fica escondido (sem linha a rolar por agora) · alvo maior que a área da câmara pode passar a banda · CTX Guide, Wall e Services acima do limite (decidir ctx/--focus/dividir) · regiões da foto da parede `w:…/d:` (Média) · som `card.card.sound.locate` a renomear (ronda de som) · DiscShare 0,66 medido → ler do sprite (ronda dos marcadores) · print do Editor 7.1 «Walks to what it shows» (escuro) por tirar · U-DC21 só fotos LivingRoom (sol/sombra por testar) · ✓ imagens de referência: as 19 apagadas de vez (dev, 80687c0)
- **Unity:** DC-119 ✓ (tolerância 1 no `TsAvatarButton`: aplicar no próximo bloco Unity, guarda verde depois) · DC-120/121 limpeza · `CardGalleryTests` ~27 min (DC-124) · próximo CORE: + UiKit/LiteralGuard/DomainCategory guards e CardFlowSceneTests (U-DC5 tocou-lhes) · voz real no Botão avatar (DC-108) · gravação real do micro (RECORD_AUDIO) com o M15 Ask · a pesquisa (Find) adota o avião/micro do TsField (DC-93) na sua ronda · TaxonomyTableClickTests.OutlineLabelCell · drawers mortos looks.focus-ring/motion-level · o guarda de literais conta transformações calculadas · M3c fora do `builtBlocks` · marcadores pequenos na parede sem RA · Tempo: ordem do 3.3.1, linha «The axes», port dos looks da hora do dia, dono do `time.grows` · Adaptive Performance provider (com o aparelho) · README do kit do guia: linhas da voz do telemóvel (`_6.10` §3 l79, §5 Q6 l128-129, §6 l152 e l164) · GUIDs dos grupos de voz (`__mixed_TODOs`) · M13c (com o PUB) · FULL: partir a PlayMode da Framework em grupos de ≤ 15 min.
- **Lab:** test15c/geo-way · ponto «off» fraco no botão branco · painel RA corta em telemóvel deitado (→ Formatos) · «Use the wall photo» só na sessão · reencontrar a parede · SystemNotice/Taxonomy antigos · Aurora a 5 cliques · vermelhos antigos: test9t, test11l [one], test11z [ontap], test10p, test10i/10j, test10x · receita da cópia do CORE: juntar `Services/Runtime/Ui/Theme/Generated/` ao `git archive` · `export_lab_theme.js` parte desde a V7a · auto-teste com 1410 «NO EFFECT» → triagem · testes talvez desatualizados pelo E1: test11n, test9y, test13d, test9l, test9k.
- **Antigos, por confirmar:** descrições com mais de 15 palavras (953) → STRICT · renomes pequenos (POISearchIndex → SearchIndex…) · regravar `rt_ambient` · Places tab só linhas visíveis · Sentry · `TsMediaFrame`/`TsMaskedImage` (→ Média) · kit M3 depois da L2c (kits só referência: largar?).
