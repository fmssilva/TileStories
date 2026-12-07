# Unity (planos aprovados) (UP)
Limites: ordem, planos e pontas soltas do Unity. Decisões de design ficam no domínio.
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`. `DEC:n` = linha n do DECISIONS.md em c6a687c. Divisão mecânica (DEC1): dono Lab por preencher (—) quando a ronda do domínio o confirmar.

## Decisões
- [ ] UP-01 · World container aprovado (Dev 06 dez): as 12 recomendações do `WC_world_container_plano.md`. W0 (kit) já; W1-W10 depois da sessão de 7 dez; nada nos marcadores antes. Página `AsnaFkC2V1NZrMkGhpb1WS`. · Dev ✅ · DEC:282 · —
- [ ] UP-02 · Build/sessão do tablet adiada (Dev 06 dez) para o fim da semana de 7-11 dez. O Unity avança já: tab App + elementos globais, depois a entrada até ao ecrã RA; o On tap e o tablet no mundo depois do world container. Plano APPU aceite com as recomendações; o aspeto aplica-se já (estilos aprovados), os acertos da 2.ª passagem A+B entram depois como correções. · Dev ✅ · DEC:283 · —
- [ ] UP-03 · APPU-1b (06 dez, Arquiteto): contraste do acento do Balões (marigold) medido pelo papel: on-accent sobre accent ≥ 7, accent-text ≥ 4,5 (regra de texto `30` §3.5); o Balões nunca pinta palavras com `--ts-accent`. Famílias de etiquetas no Playful claro (chrome = system) e contagens fixas do `EditorRowDrawersTests` → passo 0 da APPU-2. Linhas da V7 sem armazenamento no Unity ficam "planeadas M2.1" (sem `field`); `ap:adds` = LAB. `design.json › themes` (premium, playful; vazio = o do tema). · decidido (página) · DEC:284 · —
- [ ] UP-04 · Prioridade Unity (Dev 06 dez): 1) tab App e todos os elementos globais (tokens, estilos, materiais, componentes, efeitos, modelos); 2) a entrada da app até ao ecrã RA; 3) o topo do Editor (E1) no Unity. Plano primeiro, para ele confirmar. · Dev ✅ · DEC:285 · —
- [ ] UP-05 · Sessão no tablet segunda 7 dez; DeviceBuild no próprio dia; FULL verde a 05 dez (4211/0) · decidido (página) · Refresh §10.2 (05 dez); DEC:286 · —
- [ ] UP-06 · Ordem: motor (M3c, M3h, M3k, M4, M5 voz/Ask, M13) antes de peles; peles M2b4-6 e On tap só depois da V7d · decidido (página) · Eficiência #6/#8 (04 dez); DEC:287 · —
- [ ] UP-07 · Port da tab App depois de validada; motores novos parados até aí · decidido (página) · Refresh §10.2 (05 dez); DEC:288 · —
- [ ] UP-08 · World container: plano pronto, só depois da validação dele · decidido (página) · Refresh §10.2 (05 dez); DEC:289 · —
- [ ] UP-09 · Kit de efeitos de UI: plano aprovado E1-E9; FX1 feito (1dae136, só galeria); E3-E9 depois de segunda · decidido (página) · Refresh §10.2 4b (05 dez); DEC:290 · —
- [ ] UP-10 · Views Unity: MiniPlayerView (estado OnWall), GuideCapsuleView (anel Painter2D, onda pelo nível da voz), CardOnWallView/WallPanelView em UIDocument world space, WallPanelSizeRule/TurnRule/WorldSpotRule/ScreenBandRule · decidido (página) · V1f2/V1f3/V9 (05 dez); DEC:291 · —
- [ ] UP-11 · Linha à mão → sprite 9-slice (mesmo SVG rasterizado); sem shader; nuvem/deriva = material UI Shader Graph (spike) · decidido (página) · V6, V7d2 (04-05 dez); DEC:292 · —
- [ ] UP-12 · Pontas soltas: M3c fora do `builtBlocks`; marcadores pequenos sem RA; Adaptive Performance depois de 7 dez; fixar GUIDs dos grupos de voz; FULL PlayMode em grupos ≤15 min · decidido (página) · Refresh §10.2 (05 dez); DEC:293 · —
- [ ] UP-13 · Escala de testes: funcionalidade por ronda, CORE a cada 4-5, FULL a cada 12-15 ou véspera de build · decidido (página) · Refresh §10.6 (05 dez); DEC:294 · —

## Rejeitado / substituído

## Conflitos / por confirmar
