# Quadro · a única fonte de acompanhamento
Só o que está aberto. Atualizado a cada ronda, no mesmo sítio, sem diário: o que aconteceu está no git e no chat. Ordens de ronda: `rounds/<id>.md`.

## 10. Quadro
### 10.0 Agora (ler primeiro depois de compactar)
- **Ordem das rondas entre domínios (21 Dez):** 1. U-KIT-CLEAN (`domains/app-tab/_app-tab.md`) → 2. U-MD-B1 → 3. U-MD-A-BUILD (`domains/media/_media.md` «Plano por rondas») → 4. U-SETTINGS (global) → 5. U-MD-B2 → auditorias Media C, D, E. O plano de cada domínio vive só no seu doc (Refresh §0, REGRA DURA).
- **Ordem dele (21 Dez):** acabar as páginas atuais e o sistema de tokens globais antes de páginas novas (ex.: §14 «item na parede»). Páginas novas só quando o sistema praticamente impedir maus designs.
- **Regra dele (21 Dez):** em cada ronda o Arquiteto vê os prints, e só depois os põe na página comentável «Rondas · prints para validar» (`domains/rondas/index.html`, artifact `Smaju7vfCh1ED5zKf8Py9f`) e partilha o link. Sub-agentes param por grupo; nunca horas sem folha.
- **Regra dele (21 Dez):** Média = um só doc `_media.md`, bloco a bloco (A galeria §1–5 · B item §6–13 · C parede §14–17 · D Animate §18–19 · E ligações §20–25): auditoria só leitura → lacunas → construir → prints → secção limpa → apagar o fundido das fontes. No máximo 1 bloco em planeamento enquanto o anterior é construído. Esqueletos de página só quando precisos: cada página nova usa um esqueleto do kit; se nenhum serve, compõe um novo com os maiores componentes globais, mete-o no kit e usa-o.
- **Como dividir (21 Dez):** tarefa grande = um bloco do doc do domínio (o doc é o único plano; rondas e auditorias são temporárias e apagam-se). Cada bloco → rondas em fatias verticais por funcionalidade (cada ronda fecha as 5 dimensões: design · código · Editor · dados · settings das suas funcionalidades), ≤ 6 linhas de aceitação, 1 dono de pastas, 1 folha maquete | 4 looks; peça nova do kit ou dono novo (ex.: settings) = ronda própria antes. Fecho de ronda = linhas ✗→✓ no doc do domínio com prova (`feature_check.py`).
- **Estado ao voltar a uma página (21 Dez, confirmado):** já decidido e com motor: NB-60..84 (`RouterRule.History`, 20 linhas, raiz fixa, ciclo apagado MD-516, estado por linha NB-63: secção, scroll, ponto, tempo, órbita 3D, rumo 360…) e `MediaItemState` (MD-528). Falta só: o Cartão dar o seu estado (secção, scroll) → ronda do Cartão; «Continue / From the start» (MD-662) → U-MD-B2. Sem domínio novo.
- **Movimento, sons e vibração do kit (21 Dez):** motor existe (`UiMotion`, `MotionRule` 16 tipos, `UiCueService` 6 sons + vibração, `TsPressable` toca o som no toque); poucas peças o trazem de origem (folha, barra, linha aberta); abrir a partir do botão (cresce dele e volta a ele) não existe no kit. → auditoria só leitura U-KIT-SCAN depois da B1 (aceite 21 Dez): (1) cada peça: movimento, som, vibração, como se configura, o que falta (abrir a partir do botão); (2) o esqueleto de página dá o estado ao router (hoje cada dono chama `Visit`/`PageReturned` à mão; `PageView` só liga a barra do caminho); (3) varrimento total: que domínios/ecrãs usam o kit e quais têm peças próprias (AppShell onboarding e avisos, Guide, Album, Find, Games, Stories, Routes, SharedPlay, Wall, WallTime, Geo, world-container, settings); lista de subdomínios por rever. Skill nova `page-build` = a lista de verificação de cada página nova.
- **Por fechar:** 2 vermelhos do `NavBarShapeRule` (canto da cápsula contra o berço), do fecho da AT-262 → entram no U4.
- **À espera dele:** as perguntas no topo de `domains/{app-tab,navbar,media}/_*.md`.
- **Aspeto:** fecha-se por domínio (PR-38). Abertos: App tab, Nav bar, Média.
- **Fila Unity depois disso:** por reconfirmar pelo Arquiteto a partir do registo antigo, `_archive/board_ate_18dez.md`, entradas 31-34 e «17 dez».
- **Pilotos, medir:** tokens, rondas só de reparação, decisões esquecidas, duplicados, contra uma ronda parecida.
- **A correr (21 Dez, noite):** U-MD-B1 builder `a07466c661a0f5f17` nos passos 3-5 (paleta B escolhida, aro branco, brilho branco e azul no fecho).
- **U-CTX-LEVELS fechada (0142f3b):** contexto por níveis; contexto da ronda ~1/4 do mapa antigo (Média §6: 69,6 KB → 21,5 KB). Falta: 7 nomes no doc sem dono (`TsPointer`, `TsSegmentBar`, `media.plans[]`/`panorama.on_plan`, `points_look`, `TsDialog`, `TsCountdownPill`) → líder da Média, depois `# links: strict` na Média; U-MD-A-BUILD acima do orçamento (35 KB) → estreitar as linhas de dono para «3.1.8 › <grupo>»; frases «o que não vai aqui» só na Média e nas 42 pastas novas; ensaio A/B na U-MD-A-BUILD.
- **Líderes de domínio** (SendMessage): Média a46f86241507b6613 · Guia a2b37a9a9827e99cc · Settings & You a21a18caea4dc89bb · tab App adc1f8d495fa48bf7.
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
