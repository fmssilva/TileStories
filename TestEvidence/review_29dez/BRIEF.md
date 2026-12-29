# Revisão geral 29 Dez — brief comum (agentes de leitura)
Objetivo: o developer vai avaliar TUDO o que foi feito desde 25 Dez. Tu fazes UM domínio (dito na tua ordem).
Regras: sem Unity (outro agente é dono), sem editar ficheiros versionados, sem commits. Escreves só em `TestEvidence/review_29dez/`. Chaves nunca. Prazo: entrega até às 09:15.

Fontes a ler (completo, não só resumos):
- `git log --since=2026-12-25 --stat` das rondas do teu domínio (mensagens dos commits = o que foi feito).
- O doc do domínio `proj_guides/domains/<d>/_<d>.md` (estado por bloco, plano por rondas, decisões), `_todo.md`, e os docs antigos: `proj_guides/design_review/decisions/`, `proj_guides/domains/<d>/arquivo/`, o BOARD (`proj_guides/BOARD.md`), e o Lab (`proj_guides/_4.2_TileStories_Lab/lab_src`) para ver o que estava planeado e ainda não existe no Unity.
- Prints: `TestEvidence/rounds/<ronda>/` (o print MAIS RECENTE de cada funcionalidade; se uma ronda posterior mudou o aspeto, usa o da posterior) e maquetas em `proj_guides/domains/<d>/screens/`.

Entrega: `TestEvidence/review_29dez/<chave>.md` + imagens `TestEvidence/review_29dez/img/<chave>-NN.jpg` (PIL: largura ≤ 1400 px, JPEG q80; montagens lado a lado quando ajuda: maqueta | Unity). Abre cada imagem antes de a escolher e julga-a como designer.
Formato (PT-PT, conciso ao máximo, sem repetições):
1. **Feito desde 25 Dez** — uma linha por ronda: o que mudou para o visitante/developer (não nomes de classes), commit.
2. **Prints** — por imagem: `img/<chave>-NN.jpg` · etiqueta [MAQUETA] / [DEMO UNITY] (página de demo da tab App) / [APP UNITY] (página real da app) · ronda e data · «O que avaliar:» uma linha (o pormenor: barra de topo, pílula, Guia…) · «Estado:» ✓ igual à maqueta / ~ diferente (diz o quê) / ✗ defeito.
3. **Decisões a confirmar** — as que o Arquiteto tomou pela recomendação e o developer ainda não viu, e as perguntas abertas: uma linha cada, com a recomendação e o print que a mostra.
4. **Estado do domínio** — fechado / quase / aberto; o que falta (comparando doc do domínio, docs de decisão antigos e Lab com o que existe), em linhas curtas, por ordem de importância. Defeitos vistos nos prints.
5. **Próximo sugerido** — 1-3 linhas.
No fim, a tua mensagem final = só o caminho do ficheiro e 3 linhas de resumo.
