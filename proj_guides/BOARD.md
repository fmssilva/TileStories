# Quadro · a única fonte de acompanhamento
Só o que está aberto: a ordem dos ramos, as perguntas a ele, o feito há pouco. As decisões e o pormenor de cada ronda vivem no doc do domínio (`domains/<d>/_<d>.md`, secção da ronda); aqui só a linha e o ponteiro. Ordens de ronda: `rounds/<id>.md`. O texto antigo deste quadro: `arquivo/board_history.md` (movido tal como estava, 30 Dez). Estados vistos no `git log` e em `rounds/` a 30 Dez.

## 10. Quadro
### 10.0 Ramos por ordem
Formato: id · tamanho · estado · o quê · → onde. Estados: ▶ a correr · ⏭ a seguir · 🔴 por fazer · ⏸ espera por ele/data · ✓ feito.

**A. Fila do Unity (um dono, uma ronda de cada vez; plano e go antes de M/L)**
1. U-KIT-LAYERS-2 · M · ✅ fechada (632c9fe + 623002b): EM 367/367, PM final 224/15 (reds herdados: ComponentKitView, GlassSeen, OneGlassCensus → U-ONE-SURFACE; LivePanel; MediaGallery order; PoiCardNav dados → U-CARD-MEDIA-PREVIEW). Caudas: AzuOnCard Playful senta-se → dono do herói; barra fixa corta as linhas a direito (3d) → U-KIT-TOPBAR-E; `--ts-recorder-blur` sem uso → U-THEME-RENAME; IconColourPixel: refazer as imagens de referência (eu vejo antes); véu do gravador deixa ver o painel → pergunta a ele
2. U-LIFE-KIT-1 · L · ✅ fechada como prova do mecanismo (d5761c4): kit, Editor 1.2.7, tokens, teste de prints; EM 57/57, PM 9/9 · o acabamento → U-WL-LOOK (v8), GLES3 → U-AR-PKG · → `rounds/U-LIFE-KIT-1.md`
2a. U-AR-PKG · S · ✅ fechada: AR 6.4.3, Immersal igual, build Android ok · ⏸ prova no tablet (5 passos, `TestEvidence/rounds/U-AR-PKG/tablet_probe.md`) na próxima sessão dele · Multithreaded Rendering fica desligado · nota: o links check de `ctx_levels.py` deve ignorar pastas git-ignored (U-TOOLS-HEALTH)
2b. Vida da parede **v9** (0ecc38e) · o dia de 1755 · **fecha a 10 Jan**, ondas em paralelo (§6b) · ✓ ronda 0 (8d765be) · ✓ U-WL-DOCS-2 (cb5d439) · ✓ U-DATA-LFS (d5f5ac4) · ✓ P6 backup OneDrive (b34b0d4) · ✓ U-WL-ART-1755 1.ª passagem (d38ad74) · ✓ estudos cinema + partir/fogo (v9.1) · ▶ estudos 30 Dez tarde: imersivo (`immersive.md`), partir/fogo v2 (`break_fire_v2.md`), fluxo (`flow.md`) · ▶ U-MD-RECORD-2 fecho Unity · ▶ U-WL-STAGE código pronto, revisão; fecho 1 = U-WL-LOOK · ⏭ 5 SLICE-QUAKE, 5b CANVAS, 6b ART-2 depois dos estudos · ✓ push diário (Refresh) · caudas STAGE: token `--ts-mat-life-lost-fade-s` + fade no LifeHandle (kit); AppShell liga `EffectDirector.CardOpen`; WallTimeHost liga ClockYear/CutYear/MomentStop (Tempo); `WallRegistrations` leitor «Wall Life (later)»; `EffectUse.intensity` sai em U-WL-EDITOR; compile.py não pode correr em 2 lanes ao mesmo tempo → lock no compile.py (U-TOOLS)
2c. Qualquer aparelho (30 Dez, ele) · 🔵 testes com o NOSSO tablet Android: código pronto para qualquer aparelho, sem as proteções agora; testes curtos no tablet até 5 Jan, maiores a 20 Jan · U-AR-PKG (S, depois da U-LIFE-KIT-1: ARCore 6.3.5 → 6.4.x, reversível no manifesto, teste no tablet do bloqueio do Immersal + câmara) → depois dos testes U-DEV-CAPS, U-VIEW-MODE, U-LOOK-AROUND, U-STORE-REACH · iOS em fev. · `world-container/study/device_agnostic.md`
3. U-CARD-PAGES · M · 🔴 decidido 30 Dez, sem ficheiro de ronda · galeria e vista cheia na camada de páginas da app (no caminho); tocar no herói abre o item da Média · → `detail-card/_detail-card.md` §12, `navbar/_navbar.md` «Ronda U-CARD-PAGES»
4. U-KIT-SKELETONS · M/L · 🔴 sem ficheiro de ronda (escrever quando a LAYERS-2 fechar) · peças do kit que as fatias listaram + elementos do Cartão no kit · → `app-tab/_app-tab.md` «Ronda U-KIT-SKELETONS»
5. U-KIT-DEMO-DEDUP · S · 🔴 · uma demo canónica por variante · → `app-tab/_app-tab.md` «Rondas a seguir»
6. U-ONE-SURFACE · M · 🔴 plano da parte A (aa46640) · censo das superfícies + `OneSurfaceSweepTests` · → `rounds/U-ONE-SURFACE.plan.md`, `app-tab/_app-tab.md` «Rondas a seguir»
7. Guia Ask no Unity: U-GUIDE-ASK-KIT (M) → U-GUIDE-ASK-1 → U-GUIDE-ASK-SHOW (S) · ⏸ 6-13 Jan (D7), depois do proxy · → `guide/_guide.md` «Rondas do Ask até 20 Jan»
8. Depois, por planear e encaixar (cada uma S salvo nota), por domínio:
   - Kit: U-KIT-TOPBAR-E (S/M) · U-KIT-TYPE-WEIGHT · U-KIT-HELPERS-FIX · U-TOOLS-REALPRINT (M) · U-KIT-REALPRINT-1 · U-THEME-RENAME (M/L) · U-KIT-TOUCH-TOKEN · U-KIT-ENTER/GUARD/MAP · U-CL-FIND/SHELL/WALL · → `app-tab/_app-tab.md` «Rondas a seguir»
   - Cartão: U-CARD-TIDY · U-CARD-AR-3D (M) · R8c U-CL-CARD-3-D3 (M) · bloco História dc-14 · R9/R10 U-DC29 (M) · → `detail-card/_detail-card.md` §11-§17
   - Média: U-MD-TIDY (S/M) · U-MD-ANIMATE-COLOR · U-MD-B2 (M, depois das Definições) · fecho do bloco C · bloco D Animate · → `media/_media.md` «Rondas» §5-§11
   - On tap: U-ONTAP-MEDIA (S, aberta) · aspeto Playful (S/M) · sítio livre · → `ontap/_ontap.md`
   - Navegação: U-NAV-CRADLE · U-NAV-PATH · → `navbar/_navbar.md`
   - Definições: U-SET2 (M) → U-SET3 (M) · → `settings/_settings.md`
   - Contentor no mundo: escolhas da pele U-WC2-7b · U-WALL-BACKDROP · R12 tablet (≥ 20 Jan) · `domain-review` · → `world-container/_world-container.md` «Índice das rondas», R11, R12
   - Saúde/ferramentas (sem doc de domínio): **U-TEST-SPEED-2** (S, `test-suite-review`: FULL 130 min > 60, CardGalleryTests sozinho 13,8 min; a 1.ª U-TEST-SPEED ✓ a229cc2 foi a 24 Dez) · **U-HEALTH-2** (S: `test_job_guard.py` lê só a última sessão do Editor.log; vibração do encaixe a 0 pelo próximo FULL; `.gitattributes` eol=lf para os `.json` dos dados, Unity aberto = sem checkout) · **U-ICONS-DEMO-2** (S: Level4, Pages, Sheet, Templates ainda nomeiam desenhos em listas → alargar kit_lint §15) · pormenor em `arquivo/board_history.md` (linhas 7, 30, 65 do BOARD antigo) e `domains/_todo_geral.md`

**B. Ramos de planeamento (sem Unity; cada plano = agente + auditor de completude: Lab, docs de decisão antigos, docs de plano, Unity, maquetas antigas)**
1. Marcadores v7 · tudo decidido (30 Dez 02h30) menos `also[]` · U-MARK-DOCS (S) → U-MARK-LOOK (M) → U-MARK-SIZE (L) → U-MARK-STATES (M, = U-TIME-MARK) → U-MARK-GUIDE (S) → U-MAP-KEY (M) → U-MARK-CLOSER (M) → U-REGION-1 (L, tablet 20 Jan) → U-MARK-CLOSE (S) · → `markers/_markers.md` Rondas 1-8
2. Pesquisa + Filtros v4 · ⏸ D1-D7 com rec.; ele pediu revisão de completude contra o já feito (maquetas antigas com minimapa, linha de filtros direta, Lab, docs antigos) · U-TIME-PERIOD (M) → U-FILTER-CORE (M) → U-KIT-FILTERS (L) → U-FIND-1 (L) → U-FIND-2 (M) → U-FIND-EDITOR (S/M) · → `search-games/_search-games.md` Rondas 0-5, página YQG5LxdwqQ4QhqfMHcXehQ
3. Tempo v5 (corre dentro da Pesquisa) · U-TIME-PERIOD = Ronda 0 da Pesquisa; U-FIND-2 leva o WHEN; próprias: U-TIME-GUIDE (S) · U-KIT-TIMEBAR (L) · U-TIME-BAR (M) · U-TIME-WALL (M) · U-TIME-CARD (S) · U-TIME-TODAY (S) · dados do Panorama (`time/panorama_strategy.md`) · → `time/_time.md` «Ordem e o que entra até 20 Jan»
4. Vida da parede v8 · ordem das rondas: ver `wall-life/_wall-life.md` (grupo A sem Unity → fecho A U-WL-LOOK → o dia de 1755 em 4 atos → fecho B)
5. Contentor no mundo · motor R0-R11 e todos os clientes ✓ (U-CL-CARD-WORLD 7a8dc81); falta só o da fila A §8 · → `world-container/_world-container.md` «Índice das rondas»
6. Cartão e Média · rondas por ordem nos dois docs (fila A §3 e §8) · → `detail-card/_detail-card.md` «Rondas», `media/_media.md` «Rondas», `media/review_card_media.md`
7. Guia Ask sem Unity · U-GUIDE-PROXY (S, 30 Dez-3 Jan) → U-GUIDE-EVAL (S, 2-5 Jan) · ⏸ chave Anthropic (D2) · → `guide/_guide.md` rondas 1-2
8. Por estudar depois (sem doc de domínio ainda): LOD (`domains/lod/study/study.md`) · Dados (lacunas DH-16..23, `_4.2_TileStories_Lab/design_review/decisions/data-homes.md`) · Panorama (`time/panorama_strategy.md`, troca do mapa a 20 Jan) · Jogos e percursos mínimos para os testes

**C. Só depois dos testes:** domínios novos (Lay it on the wall, Compose completo, Find, jogos); ordem em §10.1.

### 10.1 Perguntas abertas para ele (uma linha; a rec. vale até ele responder)
- Pesquisa D1-D7 + os comentários dele no doc e na página v4 → `search-games/_search-games.md` (D1 l.29 … D5 l.173)
- Marcadores: `also[]` no marcador (uma cor ou várias; rec. só a principal) → `markers/_markers.md` Ronda 2
- Tempo: `TimeMarkersSettings` e a linha 2.4 «Through time» ficam ou saem → `time/_time.md` «Ronda U-MARK-STATES»
- Vida da parede v8: as decisões dele de 30 Dez estão a azul no doc (dia de 1755 primeiro, D9, D10, D7 académico, Meshy grátis primeiro, Compose em espera) → `wall-life/_wall-life.md`
- Guia D1-D9 (chaves só no servidor, chave + teto de gasto, modelo, textos do Panorama até 5 Jan, ordem do Unity) → `guide/_guide.md`; Azu sentado ou de pé depois do «show» → `guide/_guide.md` «Defeitos e escolhas»
- Prints do fecho da LAYERS-2 (`ts-media-stage--solid`, discos `SetDiscs`, pílula md-03, entrada do cartão na parede, véu do menu, face do aviso Playful) → `app-tab/_app-tab.md` «O que a ronda corrige»
- Folha final dos Helpers a-f; sub-row; ícones `timeline`/`jump_to` + 4 propostos; aviso com duas ações; disco leve; 3 escolhas app≠demo ainda «pending» no `rounds/U-KIT-ONE-LOOK.md` → `app-tab/_app-tab.md` «Por decidir com prints»
- Barra de topo sobre imagem (seguir o modo?) → `app-tab/_app-tab.md` U-KIT-TOPBAR-E
- Cartão: traço do anel 0,06 | 0,035 | 0,1 (rec. 0,1) e luz de leitura (rec. mais larga + cor da família) → `TestEvidence/rounds/U-CL-CARD-3/kit_gaps.jpg` (sem casa no `_detail-card.md` ainda)
- Navegação P1, P3, P4, P5, P7, NB-99 → `navbar/_navbar.md` «Por decidir»
- On tap Playful: faixa do título, tamanho do balão, maqueta dos botões → `ontap/_ontap.md`
- Contentor: 6 escolhas da folha da pele → `world-container/_world-container.md` R11
- Definições: ~17 chaves sem leitor → `settings/_settings.md` U-SET2
- O que entra no estudo de 25-31 Jan (circuitos mínimos? Ask com IA? rec. sim aos dois), decide-se a 20 Jan → `arquivo/board_history.md` (BOARD antigo l.28-29)
- Dados DH-16..23 (3 perguntas no topo) → `data-homes.md`; LFS do Panorama (PW1) e páginas antigas 👀 → `domains/_todo_geral.md`
- Conteúdo dele: inquéritos (semana antes dos testes); minutos dos tours de uma só fonte (3.ª parte no Torreão intencional?) → §10.7

- Compose v0: PNG só gravado no aparelho, sem partilhar, até ele decidir a partilha (rec.) → `wall-life/_wall-life.md`
- Opções de aspeto por bloco no Cartão (ElementStyle tom/tamanho/alinhamento/largura/moldura, ListPoint, ênfases): sem id de decisão; rec. tirar numa ronda S (campos, linhas do Editor, dados, testes) → `rounds/U-KIT-LAYERS-2.C1.md`

### 10.2 Feito há pouco
- a23b99d · a91508a · 7b2ccdb · 0717f78 · da1b2fb · a06692e: docs de domínio reorganizados por rondas (Contentor; tab App, Nav, On tap, Definições, Guia; Média + Cartão; Tempo + Vida da parede; Marcadores v7; Pesquisa v4)
- 0b0e6cb … 1613f8a: U-KIT-LAYERS-2, 7 fatias de código e caudas do fecho; b523899 + d6d049c auditorias (~110 kit+demo, 89 clientes)
- 632c9fe + 623002b: U-KIT-LAYERS-2 fechada (revisão em `rounds/U-KIT-LAYERS-2.review.md` resolvida)
- 1f634db: U-KIT-LAYERS W4 (checkpoint; o PlayMode final passou para a LAYERS-2); f72e008 GLASS-SEEN absorvida
- 3b309ef: plano U-LIFE-KIT-1 revisto · 9668d74: revisão Cartão ↔ Média · 79a9860: decisões dele 30 Dez (cromo c, páginas do cartão na camada da app + toque no herói)
- 6d29392 U-KIT-REAL-VS-DEMO · c90fc3b U-KIT-DEMO-SHEET · 4e62723 U-KIT-ONE-LOOK-CLIENTS (absorvida pela LAYERS)
- 3bc8340 R8b U-CL-CARD-3-D2 · 1fcac25 R8 · 260c1de R7 · be9ef6a U-CARD-SHOW-FIX · 50e539e U-CARD-TESTS-REPOINT · 7a8dc81 U-CL-CARD-WORLD
- Arrumar em `rounds/` (ficheiros de rondas já construídas ou absorvidas): U-CARD-AUDIO-MINI, U-CARD-ELEMENT-TAPS, U-CL-CARD-3, U-KIT-GLASS-SEEN, U-KIT-ONE-LOOK(+kit_changes), U-KIT-ONE-LOOK-CLIENTS → apagar no fecho da LAYERS-2, depois de passar os «pending» ao `_app-tab.md`

### 10.3 Calendário (reler de 2 em 2 semanas, `_6.0` §4.3)
- Guião do tour 5 Jan · mascote 6 Jan · conteúdo pronto 8 Jan · vozes 8-10 Jan · instrumentos provados até 15 Jan · tablet + mapa Immersal a partir de 20 Jan · ética antes de 25 Jan · prontidão 18-22 Jan (FULL + tablet) · **testes 25-31 Jan** · Fevereiro: M2c, Chafariz, PUB · **março 2027: entrega da tese**.
- Depois dos testes: M2c Editor e Publicar → M14a Chafariz → PUB → M12a → M6 → M7 jogos → M8 → M9 → M11 → M12b → M14b → M15.
- Até 20 Jan: LivingRoom com a foto do Panorama como câmara; os POIs finais do Panorama já na LivingRoom.

### 10.7 Conteúdo que ele decide
- Inquéritos (SUS-PT, UEQ-S PT, saída, contexto, conhecimento): na semana antes dos testes; o motor está pronto.
- Minutos dos tours de uma só fonte (passo 0 da V7g); uma 3.ª parte funda no Torreão: intencional?

### 10.8 Cadência (com a última vez)
- **CORE** no fim de cada domínio (Unity ≤ 15 min; categoria `Core`, 247 testes, ~5 min). **FULL** a cada 12-15 rondas e na véspera de um build de aparelho (≤ 60 min, partes ≤ 15 min; reiniciar o Unity antes). Último FULL: U-HEALTH 7aa9cba, 27 Dez (EditMode 5257, PlayMode 2203 em 8 partes, 105 min > teto → U-TEST-SPEED-2 por fazer, fila A §8). Lab: último CORE 09 Dez (c1e7a55).
- Eficiência do processo 1×/dia: última 06 Dez · auto-revisão (`guidelines-review` SELF) a cada 4-5 rondas: última 09 Dez · manutenção (`test-suite-review` → `code-health-review` → `guidelines-review` FULL) a cada 12-15 rondas: último FULL 08 Dez · calendário: releitura em atraso (marcada 16 Dez). As quatro estão em atraso.
- Antes de uma sessão no aparelho: FULL + DeviceBuild na véspera. Antes da loja: revisão de créditos e licenças (`30` §2).

### 10.9 Pontas soltas
- Vivem no `_todo.md` de cada domínio (transversais: `domains/_todo_geral.md`); leio o do domínio antes de planear a ronda dele.
- Ficheiros de outros por guardar (nunca commitar): `CardMenuOverlay.cs`, `NavBarRuleTests.cs`, testes PoiEditor, `EDITOR_INDEX.md`, PNGs do Lab em `design_review/{otl,wcl2}`, `lab_src/EDITOR_INDEX.md` regenerado.
- Regras em vigor: só nas suas casas (`CLAUDE.md`, `__AI_worker.md` §3, `__AI_Architect.md` §6/§6b); o BOARD não as repete.
