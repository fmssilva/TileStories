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
- **Pasta do domínio = a casa do plano final:** `proj_guides/domains/<d>/`: `_<d>.md` (plano final, .md com as imagens embutidas `![](screens/<id>.jpg)` + legenda + IDs; vê-se no VS Code com Ctrl+Shift+V) · `screens/` · `_todo.md`. Decisões ficam em `design_review/decisions/<d>.md`; pacotes em `_6.15_Foundation_Review/plans/U-<d>/`. Comentários dele continuam no doc vivo publicado.
- **Ecrãs canónicos:** `domains/<d>/screens/` guarda um print atual por ecrã + `screens.json` (ecrã → print, IDs, e de que ronda vem cada parte boa). Cada estudo parte deles; uma decisão substitui o print canónico no mesmo dia; o doc final e a folha maqueta | Unity (`tools/sheet.py`) saem daí. Um elemento decidido nunca volta diferente.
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
- 32 GB (dev 14 dez): o lock `ts_heavy.lock` é só do Unity (um trabalho de cada vez); estudos/capturas/builds do Lab correm ao lado (≤ 2 navegadores); FULL e build de telemóvel correm sozinhos; ≥ 4 GB livres; nunca apagar o lock de outro.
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
Atualizado: 14 dez, tarde.
### 10.0 EM CURSO AGORA (ler primeiro depois de compactar)
- **Unity:** U-FX6 ✓ 5f1959f. U-MD12 em STEP 1 (plano → GO → «lock free»). Fila: U-MD9b p1 → U-MD4b p1/p2 (+MD-649/650/667) → U-MD5b → U-MD9b p2 → U-DC29 p1 → U-DC27.
- **DA1 publicado:** https://claude.ai/artifact/We52V14TBiR7Sc825TvoMA (slug f006057f-35d4-468c-a843-677e39feba31; DH-01..15; 🔔 Q1 regra B AppData, Q2 voz por app). Blocos DA1-1/DA1-2 depois do U-FX7. Fila Unity: U-FX7 (tap da barra) depois do U-MD12.
- **14 dez (tarde):** U-MD12 p1 ✓ 45cf142 · p2 a correr (motion, short_name nó+linha, Explore→Galeria, MD-671) · decisões b974c50 (MD-671 ✓, DA1 DH-01..15 ✓, DC-352..366 ✓, NB-101 barra −1 ✓, DC-367 🔔) · a correr: ST1b (líder Settings), GU1c (líder Guia), AT1 = líder da tab App (adc1f8d495fa48bf7; auditoria de elementos globais + ordem dos tabs do Editor; re-chamar a cada ~3 dias).
- **14 dez (tarde, 2):** AT1 publicado 7b6bc82 (https://claude.ai/artifact/DNsE2CRRAFD8Ks56BW6qph; AT-44..60, ED-12..17) · 🔔 Q1 ordem A · Q2 código pelo id (U-AT2) · Q3 Open row → 1.2.4 · Q4 16 blocos nas filas · ainda 🔔 DC-367 B, «Guide settings» · U-MD12 p2 a correr (relatório pedido de novo).
- **14 dez (tarde, 3):** U-FX7 ✓ 5eb7061 (NavController anuncia de novo; NavBarView relê após rebind). 2 vermelhos antigos para a revisão de testes: PoiCardNavBarSceneTests.AMergedGroupLandsOnEitherFamily (block_5 vs media_best_of), CardFlowSceneTests.TheGuideOnTheCard_StripAndOptions (palavra sublinhada). AT1/ST1b/DC-367 A aceites (b09ab5a) · ST1c a correr · fila Unity: U-MD12c → U-MD4b p1 → U-MD9b p1 → U-AT2 → U-MD5b → U-MD9b p2 → U-DC29 → U-DC27 → DA1-1/2.
- **14 dez (tarde, 4):** U-MD12c ✓ 32f25aa (Best of motion, TsDemoRing, captions_start, wow). Folhas publicadas em MD2 «Revisão Unity». MD-676 provisória (3 mosaicos como a maqueta, giro do 3D, Expandable) entra no U-MD4b p1. Líder da Média: verifica U-MD12c vs parte 3 + secção MD-676 no U-MD4b_go → depois lanço o worker U-MD4b p1 (§9 escrito). Notas: barra do cartão nos prints ainda é a antiga (Visit no fim); Playful escuro tem RA + ⌄ apertados no topo. 🔔 ST1c: 1× na parede, Most used, forma A. Fila: U-MD4b p1 → U-MD9b p1 → U-AT2 → U-MD5b → U-MD9b p2 → U-DC29 → U-DC27 → DA1-1/2.
- **14 dez (tarde, 5):** Líder verificou U-MD12c (2400641): faltam diff lists (o worker do U-MD4b p1 preenche), TurntableRule editado (aceite, fica só leitura), prints em falta (About no painel, linha Short name, Explore). Novo plano U-MD6c_go (aspeto da página do item: md-04/06/17) → §9 depois do U-MD4b p1, nunca junto com U-MD9b p1. Barra: Animate = U-MD9b p1; ordem + Visit fora = U-MD15. Worker U-MD4b p1 lançado (ab11800569cf7724a), STEP 1 plano. Fila: U-MD4b p1 → U-MD6c → U-MD9b p1 → U-AT2 → U-MD5b → U-MD9b p2 → U-DC29 → U-DC27 → DA1-1/2.
- **14 dez (noite):** U-MD4b p1 parcial ✓ 8833ed2 (galeria no cartão, painel de filtros, Best of 3 mosaicos + 45°, dados datados, cubo). Folhas em MD2 «Revisão Unity». MD-677..679 provisórias. Falta → U-MD4b p1b (worker a8043759e4dbcbe59, STEP 1 plano): passo 5 (fecho/pinch/previews), passo 7 (linhas Editor), ⌄ + faixa compacta, disco 30 pt, pista do momento, ⇅, moldura Playful, UiKitGuard vermelho, Guia mostra ✦ em vez do Azu. Depois: CORE. Fila: U-MD4b p1b → U-MD6c → U-MD9b p1 → U-AT2 → U-MD5b → U-MD9b p2 → U-DC29 → U-DC27 → DA1-1/2.
- **14 dez (noite, 2):** p1b GO dado (Q6: tokens de tema via UnityAdds, nunca mover para fora do guard). MD-680..682 provisórias. Em paralelo, só docs: líder do Guia → plans/U-GU/ (go-plans GU1/b/c); líder das Definições → plans/U-ST/ (ST1/b; ST1c «pending dev»); líder da Média → revê go-plans em fila (U-MD6c, U-MD9b, U-MD5b, U-MD4b p2) com MD-669..682.
- **14 dez (noite, 3):** Líder da Média MD-L6 ✓ 877cc66 (go-plans U-MD4b p2, U-MD9b, U-MD5b, U-MD6c atualizados; ledger: próximos MD-683, DC-368). Nova fila Unity: U-MD4b p1b → U-MD9b p1 → U-MD6c → U-MD5b → U-AT2 → U-MD4b p2 → U-MD9b p2 → U-DC29 → U-DC27 → DA1-1/2 (um de cada vez). Q aceites: vídeo alto só a 2 colunas; datas dos dados mantêm-se; registo 3D do arco no U-MD9b p2.
- **14 dez (noite, 4):** Líder das Definições ✓ 46cc7f4 plans/U-ST/ (U-ST1..7 + screens.json). Ordem: depois de U-AT2: U-ST1 → U-ST2 → U-ST3 → (U-ST6 logo após U-MD6c) → U-ST4 → U-ST5 → U-ST7. Q aceites: U-ST1 constrói o registo de escolhas (MD-651; Média cliente em U-ST6); include[] em U-ST1; mascote «may change» Off; usa ts.guide.mascot; linhas do Guia escritas por U-ST4 no ficheiro do Guia; folha ⚙ do painel (DC-343) + troca de mascote = blocos do Guia. ST1c (a)(b)(c) marcados «pending dev».
- **14 dez (noite, 5):** Líder do Guia ✓ 8957832 plans/U-GU/ (U-GU1..8, screens_gu.json; Minis = opção A, print novo dc3/gu1c_10b_mini_show_optA.jpg visto ✓; prints B no #gu1b ainda por trocar). U-GU9 (fundir GuideCardStrip no GuideMiniFace) = aceite no GU1 (“parece bem”). Q aceites: top_min=40 em AppShellSettings.main.guidePanel (DC a corrigir); 7.1 «may choose» = U-GU7b (U-ST5 só lê); asked true → as 3; zona sem capa = capa do lugar mais alto; mascotes extra só caras; ⚙ RA abre Settings até U-GU7; pílulas sem motor escondidas. **FILA MESTRA Unity (um de cada vez):** U-MD4b p1b → U-MD9b p1 → U-MD6c → U-MD5b → U-AT2 → U-ST1 → U-GU1 → U-GU2 → U-ST2 → U-ST3 → U-ST6 → U-GU3 → U-MD4b p2 → U-MD9b p2 → U-GU6 → U-GU5 → U-DC29 → U-DC27 → U-GU4a/b → U-ST4 → U-GU7a → U-ST5 → U-GU7b → U-GU8 → U-ST7 → U-GU9 → DA1-1/2.
- **14 dez (noite, 6):** U-MD4b p1b ✓ 2ec74c2 (galeria completa: fecho, pinch, previews, linhas 1.2.12/3.1.8, MD-677..682, UiKitGuard verde). Folhas em MD2 «Revisão Unity» (8eca061). Notas: «MEDIA» em cor de destaque no escuro/Playful → U-MD9b; arco do 3D fraco no bege (dev vê); LiteralGuardSpec não lê Media/Runtime/Page → U-AT2. A correr: CORE-14 (af60a5f46285605ad, Sonnet) e U-MD9b p1 STEP 1 (a1c11f834523a29ff); GO do U-MD9b só depois do CORE.
- **14 dez (noite, 7):** CORE-14: PlayMode Core 93/93 · EditMode completo 4214/4244, **17 vermelhos** (maioria das rondas Média de hoje: ida-e-volta dos JSON de média, defaults_pinned, Debug.Log, glifo ●, fixtures que contam registos) + EditMode demora 36,5 min (skill diz 7) → U-FX8 (§9) logo após U-MD9b p1. VoicePack → DA1-1; PanoramaDeviceBuild = Content não commitado do dev. U-MD9b p1 GO dado (a1c11f834523a29ff), avisado dos 17. Cor Animate ≈ Games (ΔE 0,014) → folha para o dev.
- **14 dez (noite, 8):** Dev: ST1c + U-MD4b p1b comentados → MD-683..687, AT-61/62, SE-47..49 (6b30519). PRIORIDADE tab App: líder adc1f8d a escrever U-AT3 (defaults globais = maqueta, Sub-row DC-82, rótulos, contorno, painel; folhas × 4 looks). Líder Definições a21a18c: settings_ontology.md [SIM]/[X] + U-ST simples (ontologia final perto do fim da v1). Líder Média a46f862: MD-683..686 nos planos. **Fila Unity:** U-MD9b p1 (a correr) → U-FX8 → **U-AT3** → U-MD6c → U-MD5b → U-AT2 → resto como antes.
- **14 dez (noite, 9):** Líder da Média MD-L7 ✓ 50731dc: U-MD4c (MD-683..686) novo bloco curto, depois do U-AT3. Anéis (MD-685) passam para o U-AT3. **Fila Unity:** U-MD9b p1 (a correr) → U-FX8 → U-AT3 → U-MD4c → U-MD6c → U-MD5b → U-MD4b p2 → U-AT2 → resto.
- **14 dez (noite, 10):** U-MD9b p1 ✓ 5a0f222 (Animate family InNav off, Checked form, kind animate, New look, crowding warning); folhas no MD2 (1797283774-6037). U-AT3 plano ✓ 1027ebf. U-FX8 worker a9aa432 lançado (STEP 1). 🔔 dev: cor Animate ≈ Games (ΔE 0.014).
- **14 dez (noite, 11) · NOITE, dev a dormir:** (1) U-FX8 worker a9aa432 GO (a correr) → commit + CORE depois. (2) Líder tab App adc1f8d: estudo AT2 = cores da barra (AT-63, proposta Arq: Guide dourado, About azul-petróleo, Media azul, Animate magenta, Stories sépia, Games coral, Visit verde), contornos Playful (AT-64), topo do Editor (ED-18/19) + **barra de topo AT-65** (degradê/transparência/volume sobre várias imagens e página a rolar) → publicar no AT1 (643b3c2b); eu aceito provisório «Arq 15 dez» e sigo. (3) Depois: U-AT3 parte 1 (com AT2 + AT-65) → folhas × 4 looks no AT1 para o dev de manhã → U-MD4c → U-AT3b → U-MD6c → U-MD5b → U-MD4b p2. 🔔 de manhã: AT2 escolhas, cor Animate resolvida por AT-63, ficheiro settings_ontology.md, conteúdo Panorama (LFS).
- **14 dez (noite, 12):** AT2 ✓ b98544f publicado no AT1 (v 1797285554-0e39): cores AT-66, contorno Playful A AT-67, barra de topo E0 AT-68, Editor topo ED-20/21; aceites provisório Arq 15 dez (prints vistos: bar_colours, contour_rec, topbar_phones). U-AT3_go atualizado (E0 + E13). Próximo Unity: U-FX8 (a correr) → U-AT3a.
- **15 dez (madrugada, 1):** U-FX8 ✓ 576de3c (EditMode 4241/4257, 2 vermelhos nomeados: VoicePackImporter → DA1-1; PanoramaDeviceBuild → conteúdo Panorama fora do git, 🔔 dev). Skill unity-test-run §3 +2 linhas (84c66e5). Nota para test-suite review: drag intermitente `RealDragsToEachGroupInTurn`; fixtures IMGUI 1800×900 maiores que o ecrã (Q-A); CORE ~16 min fresco > 15. **U-AT3a worker af05cc1 STEP 1 (plano)** → rever, GO, folhas ×4 looks no AT1 para o dev de manhã. Fila depois: U-MD4c → U-AT3b → U-MD6c → U-MD5b → U-MD4b p2 → U-AT2 → U-ST1 → U-GU1 → DA1-1/2.
- **15 dez (madrugada, 2):** U-AT3a plano ✓ → GO (af05cc1) com notas: disco «outro lugar» na cabeça = simples por omissão (md-22/md-01, provisório Arq, opção do cliente); Q-A/C/D/E aceites (EditorIndex 1.2.10 normal/bold, 4.6 → 1.2.4); **checkpoint depois do passo 3** (guarda + E0 barra de topo + E13 traço Playful): folhas ×4 + lista do guarda → rever antes de «continue». Decisões novas = AT-70+.
- **15 dez (madrugada, 3):** U-AT3a checkpoint visto (guarda 55 linhas, E0, E13; EditMode 108/108). Folhas e0/e13 vistas: E13 ok; **E0 ainda não é a maqueta** (discos pequenos e planos vs M44 com volume; título menor) → «continue» com correção E0 antes de E1–E7; Q1 sim (ajuda 1.2.4), Q2 lábio nada. Nada guardado ainda.
- **15 dez (madrugada, 4):** U-AT3a ✓ 29d7474 (barra de topo medida S36/M44, E13, Sub-row chevron, painel raised, anel 0,55, guarda; AT-70..78). Folhas e0×4 + e13×2 publicadas no AT1 (#u-at3a, v 1797295891-24f6). **U-AT3a2 worker a5cdbf4 STEP 1** (E5 cores/berço/rótulos, E4 barra, E3 estados, E2 chevrons, caminho Playful navy 13 bold, subrow-close 26). 🔔 manhã: disco «outro lugar» simples ou dourado (AT-70). Q5 vermelhos não meus: CardGallery «animate», CardTopFormats.Prints_ChosenPlace → test-suite review.
- **15 dez (madrugada, 5):** U-AT3a2 plano ✓ → GO (a5cdbf4). Q2: rótulo Guide no claro = dourado escuro ≥ 7:1 (pedido dev 14 dez + NB-99), não 3,75. Q1 26 · Q3 valores da página · Q4 TsListRow (folhas «built from lines»). Sem paragem; relatório final com folhas ×4.
- 15 dez (madrugada, 6): U-AT3a2 ✓ 490925f, sheets on AT1 #u-at3a2 (v 1797302086-0620). AT-87..89 provisional. U-AT3a3 (close part 1: pale light-mode labels, Playful disc, r13 gaps, 3 chevrons, Media key halo, missing sheets) launched, STEP 1 plan → review → GO. Then U-MD4c.
- 15 dez (madrugada, 7): U-AT3a3 plan approved, GO (AT-90/91 provisional). Queued after it: a glyph block — bar icons (Media, Stories…) drawn as the mockup, not the Lab.
- 15 dez (manhã, 8): U-AT3a3 ✓ 8b84f03 (Premium bars match; Playful balloons egg-shaped, glyphs differ). U-AT3a4 (glyphs + round discs + AT-94/95 inks + Lamp 57) launched. Animate compact-row red → Média lead with U-MD4c. Then U-MD4c.
- 15 dez (manhã, 9): U-AT3a3 sheets on AT1 #u-at3a3 (v 1797306075-6bb6). U-AT3a4 GO (items 1-8: kit glyphs app-wide incl. CardIcons info/book/picture/location, TsIcon local stroke, round Playful discs, AT-94/95 inks, Lamp 57, Playful kinds clip, no double line on CTA+Sel; AT-96 pending in its report).
- 15 dez (manhã, 10): U-AT3a4 ✓ 10a01e0, sheets on AT1 #u-at3a4 (v 1797309342-ed75). AT-96..99 provisional. Left for U-AT3b: Playful icon-button discs still wobble (--hand-wobble on TsIconButton), TsIcon reads the look stroke at attach (plain icons draw 2 in Playful light, not 3). U-MD4c launched (+ All·12 double line, animate compact-row red).
- 15 dez (manhã, 11): U-MD4c GO (MD-683 order already right on disk → verify; MD-685 ring already 0.55; one solid filter panel, MD-688 provisional; TsField open = one line + halo; animate red = shrink-only exception; Best of whole tap).
- 15 dez (manhã, 12): U-MD4c ✓ 92ca659, sheets on MD2 #rev-unity (v 1797313181-138d). MD-688 provisional. U-AT3b launched (part 2 + 7 leftovers incl. gallery top bar in picture mode). Then U-MD6c → U-MD5b → U-MD4b p2 → U-AT2.
- 15 dez (manhã, 13): U-AT3b GO (guard 51→33; TsVeil new; TsShowFrame Tint + Scan; chips→TsChip; entry language chip → kit segmented; card head over-picture fix first; AT-100..104 provisional). Checkpoint after E8-E10 by SendMessage.
- 15 dez (manhã, 14): U-AT3b ✓ fcfa363 (guard 51→34; TsVeil; TsShowFrame scan; TsChip; AT-100..104 prov.); AT1 #u-at3b published (2215f8d, v 1797319274-0728). Reds left: GeneratedSheetSpec (Lab theme.json order → theme round), LivePanel low-screen 53<85 (Guide round, 8eb4f8e..HEAD), Azu order flake. TsDots done-state deferred. U-MD6c §9 written, worker STEP 1 (plan). Queue after: U-MD5b → U-MD4b p2 → U-AT2 → U-ST1 → U-GU1 → DA1-1/2.
- 15 dez (manhã, 15): U-MD6c ✓ f5f8588 (heading, inline ①, info rows, glass invites, Coming soon by point name, CTA → card gallery); MD2 #rev-unity U-MD6c (08be8a2, v 1797322337-37c0); MD-689..691 prov. Open: AppShell round (SeeAll from a page raises the card; card head ⌄ on landing), kit outline weight 1pt --ts-line vs 2px ink + Story order kind + pill width (App-tab Q), link target name/kind (Média engine). U-FX9 STEP 1 (4 EditMode reds). Queue after: U-MD5b → U-MD4b p2 → U-AT2 → U-ST1 → U-GU1 → DA1-1/2.
- 15 dez (manhã, 16): dev: keep implementing App tab, Guide, Média, Settings by recommendation for 10:00 review; rule 'kit defect fixed at its App-tab owner' added (e217b21). AT-105..108 prov. (outline hairline, pill width, plain other-place disc = closes the 🔔, raised well). U-FX9 GO (effects roles + --ts-picture-volume lost by ImportShipped; Unity-only font decl). Unity queue: U-FX9 → U-AT3c (AT-105..108 at the kit, ×4 sheets on md-04/md-17/md-22) → U-MD5b → U-MD4b p2 → U-AT2 → U-ST1 → U-GU1 → U-ST2.. / U-GU2.. → DA1-1/2.
- 15 dez (manhã, 17): U-FX9 ✓ 8d0a7e9 (import keeps effects + --ts-picture-volume, NB-57 rim back; Unity-only font decl; new no-row-lost test). EditMode half 4248/4253, only VoicePack (DA1-1). Restart recipe = direct OpenProject. U-AT3c STEP 1.
- **GU1b ✓** publicado em DC3 #gu1b (210b6ba; DC-359..365) · 🔔 Q1 lista vertical (277 pt de parede livre) · Q2 zona sem capa usa a capa do lugar mais importante · linhas EDITOR_INDEX (capa 3.2/3.3.1, 7.5 «Rows shown») depois do OK.
- **ST1 ✓** publicado: https://claude.ai/artifact/TJCSBgZk8WwRF8UkSmQ7Xn (slug d4f44bbb-a471-44b6-af66-e75ec36c0609; 2991979; SE-10..25) · 🔔 drop? as 3 (Exploring together, Tips stay, Azu's place) · EditorIndex 1.2.4/1.3.3 depois do OK · ⚠ alinhar com GU1b: «What I include» ainda mostra «Then and now» à parte (DC-361 junta-o à Media) → o líder Settings corrige na próxima ronda.
- **(antigo) Estudos a correr:** ST1 Settings & You (MD-668; página nova st1_settings.html para publicar).
- **Cada bloco de aspeto:** publicar as folhas maqueta|Unity no doc MD2 numa secção «Revisão Unity»; decidir pela maqueta sem parar; marcar o provisório.
- **🔔 ao dev:** MD21 (MD-402 lembrar ecrã/parede; MD-484 cantos dourados só do Guia; capa de vídeo 0:05; retomar no tour 3D, não no 360) · U-FX6 Q-A (tap real da barra) e Q-B (grupo de voz por parede, rec. (a)).
- **Regra 32 GB (14 dez):** lock só do Unity; estudos/capturas ao lado (≤ 2 navegadores); FULL e build de telemóvel sozinhos; ≥ 4 GB.
- **Pontas soltas:** `_todo_geral` (EditorIndex lab.node; sobras U-FX6) · pastas C:/tsgu1 e C:/tsmd21 para o dev apagar · Panorama LFS só com OK.
- **Líderes de domínio (sub-arquitetos, retomar por SendMessage):** Média = a46f86241507b6613 · Guia = a2b37a9a9827e99cc (GU1b) · Settings & You = a21a18caea4dc89bb (ST1). Cada líder planeia os go-plans do seu domínio; eu aprovo; os construtores implementam; líder + eu verificamos.
- **IDs livres:** MD-672 · DC-359 · NB-101 · SU-07 · TI-13.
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
| **Média** (MD) · pista 2 | doc MD2 `EmJJuzn2gSN3kbEmpxLf6c` · media.md até MD-650 (MD-Q respondidas pelo dev 14 dez: MD-642..650; q04/q11 só explicação) · Unity: U-FX6 ⏳ → U-MD12 → U-MD9b p1 → U-MD4b (aplicar MD-649 Sub-row DC-82 + MD-650 cabeça) → U-MD5b/U-MD9b p2 · estudo MD21 ✓ publicado (MD-651..666, 4 perguntas ao dev) · REGRA dev 14 dez: cada bloco de aspeto → publicar as folhas maqueta|Unity no doc MD2 (secção «Revisão Unity») para o dev confirmar; nunca parar por escolhas locais, decidir pela maqueta e marcar | ⏳ |
| **Guia** (GU) | DC-333..338 (dev 14 dez): painel de contexto, definições, perguntas aos poucos, histórico, RA primeiro · estudo GU1 ✓ publicado no DC3 (DC-339..351; perguntas: include[], fundir GuideCardStrip) | 🔔 |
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

### 10.9 Pontas soltas
- Vivem no `_todo.md` de cada domínio (`proj_guides/domains/<d>/_todo.md`; transversais: `domains/_todo_geral.md`). Leio o do domínio antes de planear a ronda dele.
