# SYS1 · Auditoria do sistema de regras (HEAD 695374e)
Legenda: **F** = corrigido nesta ronda · **Q** = pergunta ao developer (relatório) · **R** = ronda própria proposta.

## 1. Factos velhos
- F · Kits retirados (55c1a93) mas ainda pedidos: Architect §5 («kit holds C# records + pure rules»), §5 paralelo/«kit port», §8 «Kits may come earlier»; Refresh §3.8 «regras do kit», §3.11 e `lab-round` §1 «pure rules 100 % in kits»; Refresh §5 «kits correm ao lado»; `domain-planning` → `kit-making`; worker §8 mapa; `_6.0` §5. → regras puras no Unity com testes EditMode; kits antigos = só referência.
- F · «decision sheet (`_4.12`)» como spec (00 §2.9, 30 cabeçalho, Architect §1, worker §0.3/§8, `domain-planning`) → a casa das decisões é `design_review/decisions/<domínio>.md` (IDs + [ ]); `_4.12` = folhas antigas (fonte histórica).
- F · Refresh §5 «Decisões por domínio» descrevia a 1.ª versão do DECISIONS.md (05 dez) → aponta para `decisions/` + `_index.md`.
- F · Vidro claro «88 %, talvez ~82 % (V7d2)» (30 §3.5, Refresh §3) → 82 % decidido (ST-06).
- F · `10` §2: Geo (L6), Guide (L9), Feedback (L14) já existem (asmdefs + `AssemblyLevelTests`), estavam «planned» / ausentes. `10` §3: `Chafariz/`, `Mural/`, `TestWall/` não existem (só LivingRoom + Panorama).
- F · Dispositivo «à quinta» (Architect §8, `device-session`) → a sessão já não é fixa à quinta.
- F · Architect §8 «Decision sheets page … ArtifactData `verdicts`»: página perdida (memória) → removido.
- F · Worker packet guardava dois `And now` velhos (L3h, T3; semanas atrás); os briefs vivem em `scratchpad/<ronda>_go.md` → regra alinhada (Architect §6, worker cabeçalho).
- F · `__Architect_Todo.md` = histórico de 01 dez (M2.0b, L2c, quinta 3 dez…) mas é leitura obrigatória (CLAUDE.md 1, Architect §1) → reduzido à cadência recorrente; os itens ainda abertos foram para o Refresh §10.7.
- F · `_6.15/plans/APP_tab_plano.md` «para confirmares» → aceite 06 dez.
- F · Lab `README.md` + `PROTOTYPE_STRUCTURE.md` apontam para `skills/Feature_Prototyping.md` (não existe) → skill `lab-round`.
- R · `_6.0` §4.2 estados muito atrasados (F0 «running F0a», M2a/M2b/M3/M4/M5/M13 «planned» com motores já feitos: M3c/h/k, M4e1-2, M5a1-2, M13a-b, APPU) e §5 tabela de rondas L1-L15 (o Lab vai nas V*). Uma passagem Sonnet com `git log`.
- R · `PROTOTYPE_STRUCTURE.md` 584 k caracteres, cada linha com histórico «(round V1e: …)(round V1d: …)» contra `00` §5 → limpeza v1 (Sonnet, sem tocar `src/`).
- Q · `__Architect_Handoff.md` (54 k, 07 nov, protótipo do cartão `_3.3`) ainda é a porta de um domínio novo (Architect §1, `domain-review`).
- Q · `kit-making` retirada mas listada e carregada.
- Q · `10` §0: fallback «archived tree (until the trial ends)» + Todo «delete `_archive/10-structure_tree_archive.md` after»: o ensaio acabou?
- Nota · `EditorIndex.json` (árvore de trabalho, APPU-2g) `counts` 796/692 vs 799/695 → `render_index.py --check` falha; é da ronda Unity, não destes docs.
- Nota · `ctx.py --check` WARN 1351 (migração das descrições por fazer; já na fila).

## 2. Contradições
- F · Briefs: Architect §6 «substituir só o `And now`» vs prática (ficheiros no scratchpad). Alinhado à prática.
- Q · Build do tablet: memória + `device-session` = «na véspera à noite»; Refresh §10.2 = «no próprio dia, depois de um FULL».
- Q · `00` §5 proíbe notas datadas, mas regras e skills têm dezenas de «(the developer, 2026-12-0x)».
- Nota · Refresh = resumo PT das regras (duplica de propósito); a casa de cada regra continua nos pacotes / `.clinerules` / skills (Refresh linha 2).

## 3. Uma regra em duas casas
- F · Fidelidade do Lab em 3 sítios (Refresh §3.11, Architect §5, `lab-round` §1) → casa `lab-round` §1; Architect aponta; Refresh resume.
- F · Escala de testes no Refresh em 3 sítios (§4 Cadência, §5, §10.6) → §4 fica; §10.6 só contadores.
- F · Decisões por domínio no Refresh §2a, §4, §5 → uma linha em §4 (início da ronda) + §9 (onde está).
- F · O início da ronda estava espalhado (Refresh §4 texto longo; worker §2-§3; Architect §6) → sequência única numerada: Refresh §4 (resumo), worker §2-§3 (casa), CLAUDE.md linha 11 (ponteiro).

## 4. Regras que ninguém segue
- R/Q · Tracker: «replace the last» (worker §4) mas tem 16 trackers empilhados (17 k; alterado agora por outra pista: não mexi).
- F · `__Architect_Todo.md` «tick each session»: parado desde 01 dez (ver §1).
- Nota · «Domain briefing em `_7.0_Domain_Briefings/`» (Architect §8): a prática são as páginas de decisão em `design_review/`; mantido (memória diz para fazer) → Q se ainda vale.

## 5. Quadro §10 vs git log
- F · §10 dizia «atualizado 2026-12-05» e misturava feito + fila. Feito (APPU-2d/e/f, B1-B4, V7k/l, V2c, V7m, DEC1, NB1 695374e) → diário. Fica: APPU-2g parada à espera do OK dele (página da barra NB1), V2d, triagem dos 8 IMGUI, PlayMode CORE, B5 + C1-C4, WC W1+, FX E3-E9, sessão no tablet.
- F · 10.0 passos 1-3 feitos → foco reescrito com o que falta.
- Nota · 10.4: 3 páginas abertas (A+B 2.ª passagem, V7g maqueta, NB1 barra) > máximo 2.

## 6. Estruturas vs repo
- Código: árvore `_6.0` §1 = pastas de `Assets/Framework` (17 domínios) ✓; níveis → ver §1 (corrigido em `10` §2).
- Editor: 10 tabs, nós de nível 1 de `EditorIndex.json` = `EDITOR_INDEX.md` §4 ✓ (só os counts, nota acima).
- Dados: `_6.0` §3 (framework → app → parede → visitante) coerente com as 4 dimensões das páginas ✓.
- Lab: tabela de domínios do README = pastas `src/` ✓.
