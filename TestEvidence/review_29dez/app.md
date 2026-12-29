# Revisão 29 Dez · chave `app` — Guia IA (Azu) + ferramentas e testes + mapa da app inteira
Fontes: git desde 25 Dez, `domains/guide/_guide.md`, BOARD, `_todo_geral.md`, `decisions/detail-card.md` (DC-333..365 do Guia), `_6.0` §4.2-4.3, `kit_use_audit.md`, os lints corridos agora (08:20), o Lab (inventário `lab_src/src`). Sem Unity.

---
## PARTE 1 · Guia IA (Azu)

### 1. Feito desde 25 Dez
- **U-CL-GUIDE-WORLD** (26 Dez, edacc2d): o Azu passou a «pertencer» ao lugar: em casa, ao lado do On tap, ao lado da peça pousada, ou a olhar para o sítio onde se pousa. Quando não há espaço, sai em vez de tapar um painel. A moldura dourada do lugar escolhido segue a marca do lugar. O rasto passou a ter um só relógio, e com isso explicou-se a falha intermitente antiga. O volume da voz muda mesmo a meio da fala. Nova demo: App › 1.2.8 «Azu in the world».
- **U-GUIDE-SCREEN-KIT** (26 Dez, eecc49b): o salto do Azu entre a parede e o painel passou a usar o kit (rasto pelos Helpers, pó do Playful por tokens). Saíram 3 linhas da baseline do kit.
- **U-ONTAP-SEAT** (27 Dez, 962251f): o Azu ao lado do On tap já não persegue o painel a cada fotograma, e o painel não muda de sítio debaixo do dedo. Um toque já não se perde.
- **U-CARD-AUDIO-MINI** (29 Dez, 813bc55; ronda do Cartão que toca o Guia): saiu o bloco «Audio guide» do cartão e a família Guides. O áudio do lugar passou a ser a linha de áudio da Média.
- **U-CARD-TESTS-REPOINT** (29 Dez, 50e539e): os testes de «o Guia mostra» passaram a apontar para a imagem da história e para a página do item da Média: 19 de 20 ficaram verdes.
- **U-CARD-SHOW-FIX** (29 Dez, be9ef6a): uma pista `d:` com a página do item da Média aberta enquadra logo o pormenor. O Guia já aponta os mosaicos da pré-visualização da Média no cartão.

### 2. Prints
- `img/app-01.jpg` · [MAQUETA] dc-12 / [APP UNITY] U-CL-GUIDE-WORLD, 26 Dez · **O que avaliar:** o Azu em casa (canto de baixo à esquerda, acima de «Through time»), a moldura dourada à volta do lugar escolhido e o Azu a andar com o rasto (3.ª coluna). · **Estado:** ~ — casa e moldura como na maqueta. No Playful o Azu vai para junto do lugar (4.ª coluna, por baixo da moldura); na maqueta fica por cima dela. Os marcadores e etiquetas («The Camera» em letra grande) são o aspeto antigo da parede, não do Guia.
- `img/app-08.jpg` · [APP UNITY] U-CL-GUIDE-WORLD, 26 Dez · **O que avaliar:** com o controlo do tempo aberto, o Azu desaparece (não tapa o controlo); ao lado do On tap fica à esquerda do painel. · **Estado:** ✓ igual à regra decidida (não há maqueta).
- `img/app-06.jpg` · [APP UNITY] U-ONTAP-SEAT, 27 Dez · **O que avaliar:** onde o Azu pousa junto ao balão do On tap no Playful (3.ª e 4.ª colunas). · **Estado:** ✗ no Playful **pousa em cima da foto e do título do balão** (no Playful escuro tapa «LISBON…»). No Premium está bem.
- `img/app-07.jpg` · [APP UNITY] (cena de teste OneAzu) U-GUIDE-SCREEN-KIT, 26 Dez · **O que avaliar:** o rasto dourado curto do salto e o pó com 3 linhas só no Playful. · **Estado:** ~ — o rasto está certo. O print está cortado à direita (só ⅓ do painel se vê), portanto o painel não se avalia aqui.
- `img/app-02.jpg` · [MAQUETA] dc-03 / [APP UNITY] U-CL-CARD-3-C, 29 Dez · **O que avaliar:** o painel do Guia depois do herói (cara do Azu com ▶, «TRY ASKING», campo «ask me anything»). · **Estado:** ~ — estrutura e cores certas. Diferenças: no Playful o contorno é fino, sem o traço à mão grosso da maqueta; falta «See it as» por baixo (é do Cartão, R10); as perguntas sugeridas são outras (dados).
- `img/app-03.jpg` · [MAQUETA] dc-04 / [APP UNITY] U-CARD-TESTS-REPOINT, 29 Dez (barra do cartão antiga) · **O que avaliar:** a conversa no painel. · **Estado:** ✗ três defeitos:
  - (a) o painel deixa ver o texto da história por trás das bolhas nos 4 looks;
  - (b) o painel sobe até ~15 % do topo, quando o teto é 40 % (DC-342/362);
  - (c) a cabeça diz «Tap and I'll show you…» e não «Answering you… / About · Quick facts» (DC-365).
- `img/app-04.jpg` · [MAQUETA] dc-08 / [APP UNITY] U-CARD-SHOW-FIX, 29 Dez · **O que avaliar:** o Mini «SHOWING YOU» com a palavra a dourado, os cantos dourados no pormenor e o Azu. · **Estado:** ~ — Mini e cantos como na maqueta.
  - No Playful escuro o Azu fica colado à borda esquerda e a bolha «Drag me home» fica por cima do texto. Na maqueta está sentado em cima da imagem.
  - Faltam «Watch» e «Tell it on the wall» (dono: Cartão/Guia, R9-R10).
  - Na página do item da Média, a pista `d:` com moldura e número ✓.
- `img/app-05.jpg` · [APP UNITY] U-CARD-SHOW-FIX, 29 Dez · **O que avaliar:** a moldura muda de pormenor a cada pista (palácio, torre, fonte) e marca o 3.º mosaico do «Best of» do cartão. · **Estado:** ✓. Na 1.ª pista a moldura do palácio fica meio tapada pelo ponto 1.

### 3. Decisões a confirmar (Guia)
1. **Azu depois do «show» no cartão: sentado (o cartão deixa espaço) ou de pé.** Hoje fica de pé e o teste está vermelho (exceção 4 da U-HEALTH). Rec.: de pé, porque não mexe no cartão. Print: app-04.
2. **Azu no balão do On tap no Playful:** rec.: contornar o painel e pousar ao lado, nunca sobre a foto ou o título. Print: app-06.
3. **Painel do Guia com conversa:** rec.: superfície opaca (o dono é o kit, como o vidro do `TsPanel` no Playful), teto de 40 % com rolagem por baixo da cabeça e cabeça «Answering you…» (DC-342/362/365). Print: app-03.
4. **Bolha «Drag me home»:** rec.: só aparece fora do conteúdo (nunca sobre o texto ou o crédito). Print: app-04 (Playful escuro).
5. **Tomadas pela recomendação na U-CL-GUIDE-WORLD, nunca vistas por ti:**
   - o Azu é sempre UI do ecrã, sem balão no mundo;
   - sem espaço, sai em vez de tapar;
   - o rasto dura 0,25 s;
   - no Premium fica em casa e olha (DC-197).
   Print: app-01/08.
6. **Sem bloco «Audio guide» no cartão:** o áudio do lugar é a linha de áudio da Média (R3). Rec.: manter.
7. **Aviso no Editor quando duas pistas `d:` ficam a menos de ~4 palavras** (a mão não chega a andar). Rec.: sim, na ronda do Guia/Editor.

### 4. Estado do domínio Guia — **ecrã e mundo: quase · IA: aberto**
Por ordem de importância:
1. **O Ask não responde.** `GuideThread` só guarda a pergunta e não há chamada ao agente. Existem apenas o modelo em `guide.json` e a chave Anthropic no painel dev. Falta todo o M5c: agente Claude, ferramentas (`set_time`…), voz a falar a resposta, pergunta por voz, permissão do micro, guidance/ofertas.
2. **Painel de contexto GU1 (DC-333..365, aceite a 14 Dez) não existe no Unity:**
   - lista «In view» de lugares e zonas com capa;
   - folha ⚙ «Your guide» (profundidade, interesses, `include[]`);
   - perguntas aos poucos;
   - histórico do que foi contado;
   - teto de 40 %.
3. **Visita guiada, 2.º nível (M5b), por fazer:** «Tell me more», passos que pedem algo ao visitante, mão demo, gestos, o Azu a espreitar, música. Só existe o `TourRunner` do M5a.
4. **Chegadas marcadas:** guião do tour (5 Jan), modelo 3D do Azu (6 Jan: poses `sit_on`/`point` em falta), vozes (8-10 Jan).
5. **Dívida do kit no Guia:** 18 linhas na baseline (G1-G8): cabeça do painel → `TsTopBar` com avatar, figura do Azu, sombra de carregar, `GuideStrip`/`TourCaption` como subclasses.
6. Defeitos 2-4 do §3. Nada provado no aparelho (voz real, micro, frame rate).

### 5. Próximo sugerido
Ronda U-GUIDE-AI depois de 6 Jan, quando chegam o modelo e o guião. Uma só ronda junta Ask com Claude, o painel GU1 com teto, a conversa opaca e a cabeça da conversa, a limpeza G1-G8 e o Azu sentado. Antes disso, só os defeitos 2-4 de aspeto.

---
## PARTE 2 · Ferramentas e testes (sem prints)

**Mudou:**
- **U-TOOLS-SPEED** (25 Dez, 7a8f218): `round_check` corre as verificações em paralelo (54 → 24 s) e exige as 6 dimensões.
- **U-HEALTH** (27 Dez, 7aa9cba):
  - FULL corrido: EditMode 5257 testes em 25 min, PlayMode 2203 em 105 min, em 8 partes;
  - 134 vermelhos → 6 com dono;
  - 5 erros da app corrigidos;
  - guarda de estado que passa de um teste para o seguinte (`FixtureLeakGuard`);
  - **CORE novo** = categoria `Core`, 247 testes, ~5 min.
- **U-TOOLS-OWNER** (28 Dez, 8b7dd07): `owner_lint` dá vermelho a qualquer cópia nova de uma função que já tem dono (`owners.json`, `--who`), dentro do `round_check`.
- **Regras do processo:** um agente reporta pelo menos a cada 30 min; uma correção confirma-se só com as suas fixtures; o ficheiro da ronda só se apaga depois do relatório.

**Lints agora (29 Dez, 08:20):** kit_lint 0 problemas (249 conhecidos: Cartão 95 · AppShell 51 · Find 40 · Wall 18 · Guia 18 · Tempo 14) · token_lint 0 · owner_lint verde, baseline vazia · settings_lint 0 · test_lint 0.

**Ainda vermelho ou instável no Unity:**
- **Com dono** (`U-HEALTH/exceptions.md`):
  - (1) `NoProfileLiterals` (IconColourDefault);
  - (2) `SubRowLooks` ×2 — **decisão tua:** o badge e as escolhas poço/período, tirar ou repor;
  - (3) chip vizinho da história, `CardTokens` (a R8 deve fechá-lo);
  - (4) `AzuOnCard` Sit — **decisão tua**;
  - (5) `WorldPlacing` haptic ×6, só no 8.º bloco do FULL → U-HEALTH-2.
- **Instáveis ou só pela ordem dos testes:**
  - `PoiCardPlaceInArSceneTests.TheLamp_ARealTap`;
  - `PoiCardNavSceneTests.AJumpToABlock…`;
  - `WorldArrangeSceneTests.TheCardPanel…`;
  - `HelpersOwnerTests` ×2 e `ThemeValuesMatch` Level2 (antigos);
  - a linha do `CueFrame` ganhou folga para a mão da 1.ª pista.
- **Abertos:**
  - **FULL PlayMode a 130 min, acima do teto de 60** (U-TEST-SPEED; `CardGalleryTests` sozinho leva 13,8 min);
  - o hook `test_job_guard` lê um `TestRun` antigo no Editor.log (U-HEALTH-2);
  - falta `.gitattributes` para o CRLF dos JSON;
  - **sem FULL desde 27 Dez**, com ~25 rondas pelo meio (cadência 12-15): já devia ter corrido;
  - Lab: último CORE a 9 Dez, 12 vermelhos antigos.

---
## PARTE 3 · Mapa da app inteira
Estados: **fechado** · **quase** (feito, faltam acertos/decisões) · **aberto** (parte feita, falta muito) · **não começado** (sem código Unity).

| Domínio | Estado | O que falta (curto) | Depende de |
|---|---|---|---|
| Tab App · kit (Helpers, gestos, ícones, esqueletos) | quase | clientes fora do kit (Find, Guia, Tempo, entrada, Parede); U-KIT-WORLD-MARK; U-THEME-RENAME (~900 tokens); folha final dos Helpers por escolher | escolhas tuas (Helpers, anel, luz de leitura) |
| Cartão de detalhe | quase (~75 %) | R8/R8b a correr; bloco História dc-14 (Watch / Tell it on the wall); R9 herói até à faixa; R10 «See it as» | Guia (Watch), Média |
| Média | quase | bloco B (17 ✗: escolhas, capa, planta 360); D Animate ✗; E entradas ~; título do item = nome do ficheiro; capa do Mini em branco; capítulos md-03 | Definições (escolhas); Vida da parede (Animate) |
| Contentor no mundo | quase | aplicar as tuas 6 escolhas da pele; sessão no tablet (R12); fecho do domínio (doc de 127 KB) | aparelho |
| On tap | quase | ronda de aspeto Playful (faixa 🔔, tamanho do balão); toque real no tablet | decisão da faixa |
| Nav bar + caminho | quase | pílula dc-15 (R8); perguntas §1 (lista de secções, contraste 4,5:1) e §2 (altura do ✦) | decisões tuas |
| Formatos (tablet/deitado) | fechado no cartão | telemóvel deitado no item da Média; folha lateral em paisagem | — |
| Guia: ecrã + mundo | quase | §3 acima | modelo 3D (6 Jan) |
| **Guia IA** (Ask, contexto GU1, M5b/M5c) | **aberto** | §4 acima: o Ask não responde | guião (5 Jan), vozes (8-10 Jan), chave no tablet |
| Definições | aberto | registo ✓ (40 chaves); Editor 1.3.3 (U-SET2) ✗; página + «New visitor» (U-SET3) ✗; ~17 chaves sem leitor | maqueta `st1_settings` |
| **Marcadores** (aspeto, LOD, deslocamento, hierarquia, efeitos) | aberto | código antigo funciona mas é anterior ao kit (etiquetas Oswald, cores e anéis próprios); `wall-markers.md` 2/13 ✅; estilos 4.1.8 só no Lab; cm por nível a afinar | **U-KIT-WORLD-MARK** primeiro |
| **Regiões / zonas** | aberto | dados e regras (`ZoneData`, `WallZoneRule`) sem camada visível nem aspeto; malha da região (4.1.8) por fazer | U-KIT-WORLD-MARK |
| **Vida da parede / animações** (MD-68) | aberto | `WallLifePlayer` / `EffectDirector` antigos; atos, momentos e «wall show» do Lab ✗; Animate da Média | marcadores + regiões |
| Tempo (Through time, eras, 1755) | aberto | controlo ✓ (fora do kit, T1-T4); lupa do tempo, dia/noite, cena 1755, jogos do tempo ✗; `time.md` 0/12 ✅ | kit; Vida da parede (cena 1755) |
| Ecrã RA: parede encontrada/perdida, avisos | quase | 8d ✓; AR-C1/C2 por fazer; afinar no aparelho | aparelho |
| Entrada / onboarding | quase | ecrãs ✓ (Start, Hello, consent, privacy, camera, Choose); `entry.md` quase nada confirmado; .uss fora do kit (A1-A7) | — |
| Pesquisa / Find + Explore | aberto | pesquisa, voz, filtros e minimapa ✓ (40 linhas fora do kit); guiar ao marcador (5 estilos em `search-games/`); 51 linhas SE por confirmar | U-KIT-WORLD-MARK (seta ao marcador) |
| Tu (You) / My list | não começado | só existe a palavra no router; o motor do perfil existe | Percursos (My list) |
| **Percursos / circuitos** (M10) | não começado | tudo (planeador, executor, linha, My list); o Lab tem ~12 ficheiros | marcadores + regiões (linha na parede) |
| **Jogos** (M7) | não começado | tudo (caça, quiz, Guess the year…); sai do cartão (DC-98) | marcadores, regiões, Guia |
| Histórias / momentos (M6) | não começado | tudo | Vida da parede, Tempo |
| Inquéritos / estudo (M13) | aberto | motor + ficheiro de sessão + consentimento ✓; **sem página de inquérito para o visitante** (SUS, UEQ-S, saída, conhecimento) | conteúdo dos inquéritos (semana antes) |
| Cidade hoje (M9) | aberto (mínimo) | TodayMap no cartão ✓; ecrã da cidade e camadas ✗ | após os testes |
| Álbum (M11) · Jogar em grupo (M8) · Partilha (MD-67) | não começado | tudo | após os testes |
| Editor (Places, Marker, Publish) | quase | aba Experiences ✗ (depende dos Percursos/Jogos); aba Guia sem tab própria; M2c velocidade + New wall (depois dos testes) | — |
| Ferramentas / testes | quase | FULL, U-HEALTH-2, U-TEST-SPEED (Parte 2) | — |

### Ordem proposta (com o calendário em cima da mesa)
⚠ O plano `_6.0` §4.3 marca os **testes com utilizadores para 25-31 Jan**, com a semana de prontidão de 18 a 22 Jan. Faltam ~3 semanas. O estudo mede três coisas: **inquéritos na app**, **conclusão de circuitos** (RQ3) e **o tour com voz**. Nenhuma das três está pronta. O plano «acabar bem a app atual antes de domínios novos» (27 Dez) consumiu os dias desde 25 Dez em kit e cartão.
1. **Já (≤ 1 dia):** fechar a R8/R8b do Cartão, correr o FULL + U-HEALTH-2 e decidir as exceções 2 e 4. *Porquê:* chão estável antes de domínios novos; o FULL está atrasado.
2. **Marcadores + regiões + vida da parede (~4-5 dias, com limite):** U-KIT-WORLD-MARK → marcadores no kit (aspeto 4.1.8, LOD) → regiões visíveis → animações MD-68 só as já decididas. *Porquê:* é a primeira coisa que cada visitante vê, e hoje é o aspeto mais antigo da app (app-01). Circuitos, jogos, «show» do Guia e a seta da Pesquisa apontam todos para marcadores e regiões: feitos primeiro, ninguém refaz depois. **Concordo com a tua ideia.**
3. **Inquéritos na app + modo estudo (M13, 1.ª parte, ~2 dias) + Definições U-SET2/3 (~2 dias):** *Porquê:* os instrumentos têm de estar provados até 15 Jan com 2-3 amigos; o motor já existe. As Definições dão «New visitor», língua, texto e som, precisos em cada sessão de teste.
4. **Guia IA (depois de 6 Jan, ~4 dias):** Ask com Claude + voz ao vivo, painel GU1, visita guiada com o guião final e o modelo 3D. *Porquê:* as entradas (guião, modelo, vozes) só chegam a 5-10 Jan; antes disso seria trabalho refeito.
5. **Circuitos, versão mínima (M10, ~3-4 dias):** um percurso com paragens na parede, o executor e a linha sobre os marcadores novos. Fica sem planeador completo nem My list. *Porquê:* é o RQ3. Se não couber, **decide já** que o estudo corre sem circuitos (alavanca 3 do `_6.0`).
6. **18-22 Jan:** FULL + DeviceBuild + sessão no tablet (R12 do contentor, toque real, voz real).
7. **Depois dos testes:** Jogos (M7), Tempo completo (M4: lupa, dia, cena 1755), Histórias (M6), Pesquisa no kit, Tu/My list, Cidade, Álbum, Partilha.

**Decisão que só tu podes tomar hoje:** o que entra no estudo de 25 Jan (circuitos sim/não; Ask com IA sim/não). A ordem acima parte de «sim» aos dois, com circuitos mínimos.
