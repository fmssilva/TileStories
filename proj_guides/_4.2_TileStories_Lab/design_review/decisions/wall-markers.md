# Parede: marcadores, etiquetas, LOD, vida da parede (WM)
Limites: o que está desenhado na parede. Regras do mundo partilhadas → wall-panel.md (World container).
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`. `DEC:n` = linha n do DECISIONS.md em c6a687c. Divisão mecânica (DEC1): dono Lab por preencher (—) quando a ronda do domínio o confirmar.

## Decisões
- [ ] WM-01 · Orçamento da Vida da parede passa a valor editável; índice sem linhas repetidas (só em Performance e 7.2); cena «Wall Life · how many at once» no Ask Azu · rec. · V2 B (rec., 04 dez); DEC:186 · —
- [ ] WM-02 · Vida da parede = 7 tipos como registos (Repintar, Animação plana, Peça com dobradiça, Agente num caminho, Partículas, Pontos de luz, Convidado no ecrã) com 3 níveis Baixo/Médio/Alto → substituída por WL-01 (vida da parede: `wall-life.md`) · decidido (página) · L3f §4 (03 dez); DEC:187 · —
- [ ] WM-03 · Tamanho do marcador: cm por nível com mínimo 44 px em ambos; desempate «menor prioridade cede» nos dois · rec. · V9 §5 (rec., 05 dez); DEC:214 · —
- [ ] WM-04 · LOD fica por distância nos marcadores (Unity, sessão 7 dez); sem LOD novo para as outras classes · decidido (página) · V9 (05 dez); DEC:215 · —
- [ ] WM-05 · Marcadores: nomes de tamanho fixo no ecrã (como no Lab); um nome sob painel aberto esconde-se (V1f4) · decidido (página) · V4 #1, V1f4 (04-05 dez); DEC:219 · —
- [ ] WM-06 · Selo de estado nos marcadores ligado nos aspetos pequenos; nível apagado = aspeto por omissão + aviso nomeado no Editor; LOD afinada na sessão de 7 jan; 2.5 Deslocamento vivo no Lab · rec. · V4 #2,#4,#5,#8 (rec., 04 dez); DEC:220 · —
- [ ] WM-07 · Etiqueta do modelo 3D respeita as zonas a evitar · rec. · V4 #7 (rec., 04 dez); DEC:221 · —
- [ ] WM-08 · Contraste: a ferramenta do Lab deve medir o pior caso, não o melhor · rec. · V4 #9 (rec., 04 dez); DEC:222 · —
- [ ] WM-09 · Dev 06 dez: no Playful as etiquetas da parede levam a bolinha de cor da categoria do lugar (é categoria, não estado; os pontos de estado continuam proibidos) · Dev ✅ · confirmação A+B; DEC:225 · —
- [ ] WM-10 · Tamanho do marcador: só dados (min 44 px na classe; cm por nível em 2.2), sem desenho novo antes da sessão de tablet · decidido (página) · V7f2; DEC:336 · —
- [ ] WM-11 · Playful: nomes da parede e setas levam a bolinha da cor da categoria, com aro na tinta da etiqueta; opção do material Balão «Category dot on names» (On por omissão); Premium sem mudança (as setas já a tinham) · Dev ✅ · Dev 06 dez (V7h1); DEC:357 · —
- [x] WM-12 · Lugares de teste do dev (`dev_fixture: true` em places/dev_disp_*, dev_marker_*) fora da parede do visitante; só com o interruptor dev «Show dev test places» (Detail Card › Card Container › Test, estado do Editor, nunca no build) · brief U-DC2 08 dez · WallDataFiles.DropDevFixtures

## Rejeitado / substituído
- [ ] WM-80 · V7d2 «etiquetas sem pontos» vs Dev 06 dez «bolinha da categoria no Playful» · ❌ perdeu; ganha o Dev 06 dez (a cor da categoria é um ponto; estado nunca). · Contradições entre páginas; DEC:315 · —

## Conflitos / por confirmar
