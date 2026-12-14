# Editor (topo, linhas, índice) (ED)
Limites: regras do Editor e do índice. Linhas de um domínio ficam no domínio.
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`. `DEC:n` = linha n do DECISIONS.md em c6a687c. Divisão mecânica (DEC1): dono Lab por preencher (—) quando a ronda do domínio o confirmar.

## Decisões
- [ ] ED-01 · Editor rápido: modos (barra de âmbito), declarações no código, sinais passivos; nunca botão de exceção por campo · decidido (página) · memória (editor-fast-no-per-field-clicks); DEC:268 · —
- [ ] ED-02 · Edição no sítio: lista = o seu acordeão; opções dentro do elemento que configuram; sem tabelas-resumo · decidido (página) · memória (editor-edit-in-place); DEC:269 · —
- [ ] ED-03 · Nomes, não ids, em avisos, notas, popups e dropdowns; texto de ajuda agnóstico da app · decidido (página) · memória; DEC:270 · —
- [ ] ED-04 · E1 Topo do Editor arrumado ✅ · decidido (página) · Refresh §10.3 (05 dez); DEC:271 · —
- [ ] ED-05 · Barra de âmbito Editor: cinco dimensões, cada opção com o seu valor, preview partilhado com as Definições; «varies» em cada linha que varia (ponto onde a palavra não cabe) · decidido (página) · scope_bar_2-12 (20-22 nov); DEC:272 · —
- [ ] ED-06 · Aviso/notice Essenciais do estilo; uma só célula por valor; um Undo · decidido (página) · V7d2 (05 dez); DEC:276 · —
- [ ] ED-07 · Auditoria/lab: o `render_index.py` verifica cada chave do índice; Plano Lab→Unity separador só de leitura · decidido (página) · L2c (01 dez); DEC:277 · —
- [ ] ED-08 · Escolhas por omissão: «Opens at», altura Half/Full deitado ficam só com ajuda · decidido (página) · V1 (03 dez); DEC:278 · —
- [ ] ED-09 · Sem botão por campo; texto guia por elemento; contagem de cliques · decidido (página) · memória (editor-*); DEC:279 · —
- [ ] ED-10 · Um separador de 1.2 com um só nó (Materials, Effects, Templates) abre-o sozinho (Aurora a 3 cliques) · decidido (página) · V7h0 ponto aberto (V7h1); DEC:359 · —
- [ ] ED-11 · A tab 1 App edita `Apps/AppData/` (partilhada por todas as paredes), as outras a parede aberta; override vazio = «da App: <valor>» · rec. · DA1 → `data-homes.md` DH-14 · —
- [x] ED-12 · Ordem das tabs = proposta dele: 1 App · 2 Marker Config · 3 Detail Card · 4 Places · 5 Experiences · 6 Guide · 7 Library · 8 Languages & Terms · 9 Publish (esqueletos → conteúdo → o que atravessa → palavras → publicar); B (Library antes de Places) e C (Detail Card antes de Marker Config) analisadas · rec. · AT1 · editor/tree.js
- [x] ED-13 · O código chama os nós pelo id (`card.on-the-wall`), nunca pelo número (~45 sítios hoje: MediaKitRows, WorldRows, GuideRegistrations, EffectKinds, WallTimeRegistrations, fixtures); o número é só etiqueta e caixa de procura; guarda nova · rec. · AT1 · PoiEditor/Editor/Shell/EditorIndex.cs
- [x] ED-14 · Renumerar: troca da ordem e dos `number` em EditorIndex.json (Arquiteto) + EDITOR_INDEX.md regenerado + casas `node:` da Lab pelo id; decisões e planos antigos ficam com os números antigos; correspondência: 3→4 Places, 4→3 Detail Card, 5→7 Library, 6→5 Experiences, 7→6 Guide · rec. · AT1 · —
- [x] ED-15 · Antes de criar qualquer peça, o líder corre a lista da AT1 §C (procurar na tab App; «existe: <dono>» ou «nada encontrado: <pesquisas>»; 2.º cliente sobe, nunca se copia; sem estados, chevrons, fades ou cantos locais) · rec. · AT1 · —
- [x] ED-16 · Open row: a casa passa de 4.6 para 1.2.4 (AT-48); 4.6 fica com a referência · proposta de índice · rec. · AT1 · —
- [x] ED-17 · Índice: 5.2 e o visualizador do 4.6 → referências para 1.2.12 (MD-31, AT-60) · proposta de índice · rec. · AT1 · —
- [ ] ED-18 · Dev 14 dez: as tabs do Editor perdem as cores fortes (ou ficam muito neutras); a tab escolhida tem de se distinguir claramente das outras.
- [ ] ED-19 · Dev 14 dez: ao abrir o Editor, no topo e no mínimo de linhas: à esquerda a tab DEV (carregar a parede), aberta por omissão; ao meio o modo/perfil do Editor; à direita a pré-visualização (modo de jogo). Por baixo, as tabs que configuram a app. Compacto é critério principal.
- [ ] ED-20 · Tabs do Editor (ED-18) = A, separador ligado ao painel: tabs em texto cinzento sem cor própria; a escolhida tem a face do painel, letra branca a negrito e linha azul de 2 pt em cima; a moldura do painel fica neutra · rec., aceite provisório pelo Arquiteto 14 dez · AT2 (`at2/at2_editor_tabs.jpg`) · U-AT2 adenda (`plans/U-AT/U-AT2_editor_top.md`)
- [ ] ED-21 · Topo do Editor (ED-19) = A, uma linha: ▾ DEV à esquerda (aberta por omissão; linha Wall · Load · Clear · ⋯) · resumo «Edit as» ao meio (um clique abre as opções) · ↶ ↷ Save + ▶ Preview ▾ + ⚙ à direita; 3 linhas até às tabs (hoje 8) · rec., aceite provisório 14 dez · AT2 (`at2/at2_editor_top.jpg`) · U-AT2 adenda; nós 0.1, 0.2, 0.4, 0.6, 0.7, 0.10

## Rejeitado / substituído

## Conflitos / por confirmar
