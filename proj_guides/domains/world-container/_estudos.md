# Contentor no mundo · onde estão os estudos e o porquê
Ler antes de mexer no contentor, no tablet, no On tap ou em qualquer cliente do mundo. Decisões = `design_review/decisions/wall-panel.md` (WP-33..69). Plano Unity = `_6.15_Foundation_Review/plans/WC_world_container_plano.md`.

## Estudos (por ordem)
- `design_review/world_1.html` + `wc_decisoes.html` (`wc_dec/`): o contentor nasce: âncora + linha, tamanho, virar, gestos; página World container `AsnaFkC2V1NZrMkGhpb1WS` ✅.
- `v1f2_folhas_minimizadas.html`, `v1f3_tablet_parede.html`, `v1f4_maqueta_final.html`: o tablet na parede, gestos (WP-06), Mini como faixa de controlos (WP-27/28/29).
- `v9_mundo_tokens.html`: classes do mundo, escada de prioridade (WP-35/48), faixa livre (WP-49), 2.5 «In the world».
- `ot1_on_tap.html` + `ot2..ot5/` (scripts `ot5/src/inject*.js`): On tap dentro do contentor; linha ao centro, por trás (OT-59/WP-59); Balão completo (AT-23/33); apontar para o lado (AT-34..43).
- `wp1_tablet_mini.html` (`wp1/`): tablet + Mini + guia + ecrã → parede (WP-61/62).
- Unity: prints `design_review/u_ot1/wc_*.png`, Editor `TileStories/TestEvidence/Editor/wc4_*.png`.

## Como funciona (o racional)
- **Um contentor para tudo** (WP-33/50): âncora no lugar, uma linha, um solver de lugar, uma faixa livre, uma escada. Clientes: On tap, tablet; depois Azu (balão), marcadores, etiquetas, remendos, modelo 3D (WP-69).
- **Onde vive** (WP-67, 07 dez): definido na tab App (1.2.11 «No mundo»: regras gerais + classes); a parede só tem uma alteração opcional (2.5); cada cliente muda o seu nó (On tap 2.7, cartão 4.9). Quem ganha: cliente › parede › tab App › código.
- **Tamanho** (WP-40..42): 60 cm no mundo, 20-60 % do ecrã, mínimo de toque 44 pt; conteúdo desenhado a 390 px e escalado inteiro; nunca mais alto que a faixa (WP-63).
- **Virar** (WP-43/44): para a câmara até 30° (0 = chapado, 90 = de frente).
- **Lugar** (WP-52/53/68): o lado com mais parede livre dentro do alcance da linha, longe do próprio lugar e das peças do ecrã (WP-64); mantém o lado; sem espaço: os outros cedem, depois o painel encolhe até ao mínimo; nunca tapa o seu lugar.
- **Escada** (WP-48): painel aberto › Azu › marcadores › etiquetas; linhas e remendos nunca se mexem.
- **Gestos** (WP-06/28): pinça = tamanho (à volta do centro, com limites); arrastar com 2 dedos = mover no plano da parede; 1 dedo rola o conteúdo; duplo toque = volta ao lugar; depois de mexido, «Voltar ao seu lugar» no Mini. O zoom da câmara e o pan da parede não roubam estes toques (o painel reclama a sua caixa).
- **Esconder** (WP-54): sob um controlo aberto sobre o seu centro esconde-se; a âncora fica.
- **Linha do contentor vs linhas do balão** (WP-45/59, OT-59/60/74, AT-23/33): a linha do contentor vai do centro do marcador ao centro do painel (ou do balão principal), em S suave, por trás do marcador, do modelo e do painel; pele do estilo. As linhas dos balões dos botões são do componente Balão completo: atam a ~2 cm abaixo do nó do balão principal e são desenhadas dentro do conteúdo, com a mesma geometria (uma regra de linha, dois desenhos).
- **Apontar para o lado** (AT-34..42): chevron e brilho na margem por onde a linha sai; aperto 2→4 m contra essa margem; aos 4 m rebenta → painel pequeno com aro dourado e chevron a piscar. Componente geral da tab App, não só do On tap.

## Em aberto
- WP-69 (rec.): o modelo 3D como cliente: o contentor leva um objeto 3D em vez de um documento de UI, com as mesmas regras (lugar, tamanho pela classe, virar, escada, gestos); só muda o «adaptador de conteúdo».
- W7 no Unity: conteúdos (On tap, cartão), scroll de 1 dedo, Voltar no Mini, moldura ao tamanho do ecrã.
