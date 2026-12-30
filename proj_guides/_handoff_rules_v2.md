# Relatório para o Arquiteto · troca das regras e como seguir
18 dez, 22h45. Preparado noutra sessão do Claude, a pedido do Francisco. Substitui o relatório das 15h. Lê tudo antes de lançar seja o que for.

## 1. Em que ponto estás
- **As regras novas já estão no disco, por guardar no git.** Foram aplicadas sobre o teu commit `e38d01c`, com o código limpo: os 47 ficheiros `.cs` marcados como alterados só mudam nos fins de linha. Tinhas razão nesse ponto.
- **Nenhum código mudou.** Nenhuma ronda foi lançada.
- **O OK ao plano do kit não vem neste relatório.** Só conta se o Francisco o escrever no chat.

## 2. Faz já, por esta ordem
1. **Relê** `CLAUDE.md`, `__Architect_Refresh.md`, `__AI_Architect.md`, `BOARD.md` e `__AI_worker.md`. O que tens em contexto é a versão antiga.
2. **Vê o diff e critica.** Discordas de uma linha: diz-lhe qual e porquê, antes do commit.
3. **Guarda em dois commits, sempre com `-- <caminhos>`.** O índice tem milhares de ficheiros do Francisco já preparados (`IPCE/` e outros): um `git commit` sem caminhos levava-os todos.
```
D="proj_guides/domains proj_guides/_4.2_TileStories_Lab/design_review/decisions proj_guides/_6.15_Foundation_Review/plans/U-MD tools/doc_check.py tools/sheet.py tools/tests/test_doc_check.py"
git add -- $D && git commit -m "One v1 doc per domain for App tab, Nav bar and Media" -- $D

R="CLAUDE.md DOMAINS.md .clinerules .claude/skills .claude/agents .claude/hooks/round_guard.py .claude/settings.json proj_guides/BOARD.md proj_guides/rounds proj_guides/_archive/rounds_ate_18dez.md proj_guides/_archive/board_ate_18dez.md proj_guides/__AI_worker.md proj_guides/__AI_Architect.md proj_guides/__Architect_Refresh.md tools/ctx_spec.md tools/dec.py tools/round_check.py tools/tests/test_round_check.py"
git add -- $R && git commit -m "Rules v2: one file per round, short worker packet, round check" -- $R
git show --stat HEAD HEAD~1
```
   Os comandos são para Bash. Ficam fora `.claude/settings.local.json`, este relatório e `tools/apply_rules_v2.py`.
4. **Apaga** `tools/apply_rules_v2.py` (já correu, não volta a servir), `.git/stale-index-lock` (um bloqueio vazio, de uma leitura nossa, já sem efeito) e, no fim, este ficheiro.
5. **Prova o hook** com uma ronda de brincar (§6).
6. **Abre um chat novo de Arquiteto** e segue de lá. Este já leva as regras antigas no contexto.

## 3. O que mudou nas regras
| Antes | Agora |
|---|---|
| Ordens no §9 do worker | Um ficheiro por ronda: `proj_guides/rounds/<id>.md`, pelo `_TEMPLATE.md` |
| Quadro no Refresh §10 | `proj_guides/BOARD.md`, com a mesma numeração. É o único sítio do que está aberto |
| O worker lia o histórico e o workspace | Lê o pacote da ronda: decisões em vigor e prints. O histórico, só o líder do domínio; o workspace inteiro, só tu e só ao planear um domínio novo |
| Plano sempre com espera | **S** (um dono, padrão existente) constrói logo · **M** espera o teu go · **L** vai também ao Francisco |
| «Feito» era o relatório | `python tools/round_check.py <id>` a verde, revisor novo (M e L), e tu abres os prints |
| Maqueta pixel a pixel | A maqueta é a linguagem: hierarquia, material, cor, luz. Tamanhos pelos tokens. Estrutura e função ficam |
| Página HTML como doc de decisão | `domains/<d>/_<d>.md`, sempre v1. O HTML só serve para desenhar maquetas |
| Decisões em `design_review/decisions/` | App tab, Nav bar e Média passaram para `domains/<d>/arquivo/decisions.md`. Os outros ficam onde estavam até terem doc |
| Notas de aprendizagem sempre | Só a pedido |

**Entraram também, de hoje à noite:** a prova ao vivo (uma linha e a folha de 30 em 30 minutos, em `rounds/<id>.progress.md`; a primeira folha nos primeiros 45 minutos), os comentários aplicados no lugar, e a linha à mão em todos os elementos do Playful (AT-275).

**Aspeto:** fecha-se por domínio, com o OK dele. Não há congelamento geral.

**Medido:** contexto fixo do worker, de 113 091 para 45 742 caracteres. **Conferido:** nenhuma ordem de ronda nem linha do quadro se perdeu; estão em `proj_guides/_archive/`, para consulta e não para ler por rotina. As decisões dos três domínios são iguais às de antes: 279, 75 e 695 linhas.

## 4. Os docs de domínio
| Doc | Estado |
|---|---|
| `domains/app-tab/_app-tab.md` | 16 pontos. §1 a §7 e §13 com os prints `r3` desta noite; os outros vêm da V11/V12 e valem pela forma |
| `domains/app-tab/valores.md` | Os valores finais por look, as medidas e o mapa de nomes, tirados por script do `CFG_D` |
| `domains/navbar/_navbar.md` | 5 pontos |
| `domains/media/_media.md` | 26 pontos. Só os filtros têm o aspeto final |

- **O worker lê estes docs, não o `kit_types.html`.** A página tem 171 mil caracteres, muito mais do que precisa. Muda um valor na página: volta a tirar o `valores.md`.
- **Notas dele:** `GUARDAR`, `MUDAR`, `TIRAR`, com print. Print novo em `### Proposta`; com o OK, substitui o antigo com o mesmo nome e a nota sai.
- **Verifica:** `python tools/doc_check.py <doc>`. Folha maqueta | Unity: `python tools/sheet.py proj_guides/domains/<d>/_<d>.md`.
- **Confere-os.** Conheces as decisões melhor do que quem os escreveu. O que estiver errado entra como nota `> PERGUNTA:`, nunca como mudança calada.

## 5. O plano do kit: o que corrigir antes de construir
1. **O U6 vem cedo demais.** Apaga `TsPanel`, `TsPanelBar`, `TsMaterial` e `TsTextPanel`, mas cerca de 39 ficheiros `.cs` fora da pasta do kit ainda os mencionam. Ordem certa: U1 a U5, PROPAGATE por grupos, U6, FULL.
2. **Margem contra mínimo.** O U1 aceita «Unity dentro de −10 %», mas n2 contra n1 está a 1,27 nos claros; com −10 % dá 1,14, abaixo do mínimo de 1,25. O mínimo ganha.
3. **Contraste na barra.** A NB-99 pede 7:1 nas palavras. Nos claros medi cerca de 4 a 5,5:1 nos prints. É uma estimativa sobre JPG; a tua medição dá 4,52 no pior texto. A pergunta está na Nav bar §1. Decide-se antes do U4.
4. **Print com defeito.** Em `r3_navbar.jpg` vê-se o retângulo do desfoque nos cantos da cápsula. É da captura. Usa os prints da Nav bar §1, que estão limpos.
5. **Custo do desfoque.** Ninguém mediu 22 px de desfoque em várias superfícies com a câmara ligada. A ordem do U1 pede essa medida. Se for caro no telemóvel, é melhor saber antes do U2.
6. **Dois vermelhos por fechar** no `NavBarShapeRule` (AT-262): estão no quadro, para o U4.
7. **A ordem da KIT-AUDIT foi arquivada**, porque o plano do kit a substitui. Confirma se algum 🔴 da `ontology_dev.md` ficou sem resposta e passa-o para o doc.

## 6. Como seguir
**Ronda de brincar (hook).** Ronda S com uma linha de aceitação impossível, lançada com o agente `builder`. Esperado: ao acabar, o agente é travado e recebe a lista do que falta. Testei o hook como script; dentro do Claude Code ainda não. Se falhar, tira o bloco `SubagentStop` do `.claude/settings.json`. O resto funciona sem ele.

**U1.** A ordem está escrita em `rounds/U-CL-KIT-U1.md`. Falta-te preencher `Base:` com o commit da troca e dar nome às provas das linhas 7 e 8. É L: o plano vai ao Francisco. Só arranca com o OK dele ao plano do kit.

**U2 a U5.** Uma ronda por nível, escrita quando a anterior estiver aceite. Os passos, testes e medidas estão no `kit_types.html` §9.4; passa para a ordem só o que a ronda usa.

**PROPAGATE.** A ordem em `rounds/` é a antiga e mete tudo numa ronda. Reescreve-a no modelo, um grupo por ronda. O 1.º grupo é a ronda piloto, M: compara tokens, reparações, decisões esquecidas e duplicados com uma ronda parecida.

**Um grupo só arranca** quando os pontos de que precisa não têm notas nem perguntas abertas. Não esperes pelos três docs completos.

**Cada domínio seguinte** passa ao formato novo quando chegar a vez dele, não antes.

## 7. Perguntas que esperam por ele
- **Nav bar:** Animate ou Visit na barra do cartão · contraste das palavras · altura do ✦ (29 pt no Unity, 8 pt na maqueta).
- **App tab:** face dos botões nos avisos com duas ações.
- **Média:** halo dourado no ano da parede · caminho ou tipo por baixo do título · tempo sempre visível ou só ao arrastar · dourado no selo de «pousar» · página Animate, que depende da 1.ª.

Para o U1 nenhuma bloqueia. O U4 precisa das três da Nav bar e da da App tab.

## 8. Limites conhecidos
- O `round_check` prova que os prints são mais novos do que o código, não que estão bons. Tira os comentários do código **antes** dos prints finais, senão ficam velhos.
- `python tools/dec.py stale` ainda aponta 47 decisões vencidas sem marca. Resolve-as por domínio, quando escreveres o doc.
- Os números 1.2.x do Editor nos docs já são os novos. No Editor só mudam no U5.

## 9. Responde ao Francisco, curto
1. O que encontraste errado nas regras ou nos três docs.
2. Os dois commits feitos e o resultado da ronda de brincar.
3. O plano do U1, para ele aprovar.
