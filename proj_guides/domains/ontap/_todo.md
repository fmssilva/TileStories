# Pontas soltas · ontap
Só o que está aberto, cada uma com dono ou recomendação. Decisões em vigor: `_ontap.md`.
- **On tap:** 🔔 sombra do pé da pesquisa (Premium claro).
- **Skin do `OnTapView`:** as linhas de aspeto que ainda vivem no cliente (moldura, palavras, botões) → ronda U-CL-WALL (BOARD).
- **Print do rebentar a 4 m:** o passeio da U-CL-WALL-WORLD imprime aberto, borda (apertado), ao lado de uma peça e Away; falta o painel pequeno a 4 m nos 4 looks (o teste já o prova). Rec.: junta-se ao passeio de prints da U-CL-WALL.
- **`OnTapDepthRule` só nos testes:** o runtime lê `PanelLiftRule`; o recuo por caber (refit) e a inclinação (lean) só vivem na regra antiga. Rec.: decidir se o contentor os quer; sim → `PanelLiftRule` ganha-os com paridade; não → apagar a regra antiga e os seus testes.
- **Playful: o sobretítulo dá 3 linhas e o título fica sobre a faixa dourada (playful escuro, ilegível):** já assim antes desta ronda (print da U-AR-NOZOOM, 23 Dez) → skin do `OnTapView`, U-CL-WALL.
- **Painel encostado sem sítio livre:** entre a peça assente, o Azu e o plano da parede pode não haver sítio; o painel fica então sobre o mais leve (o plano, depois o Azu, depois a linha lateral, a peça por último); no Playful (balão alto) em Away o balão toma o canto de baixo: o Azu sai e o «Through time» esconde-se por baixo do painel (regra dele). Rec.: o plano da parede assenta fora dos painéis abertos (`WallPlanFlow.Seat`), numa ronda do plano.
- **Fechar durante a saída + outro lugar a abrir:** já provado em `OneCall_…` (fecha, abre o vizinho logo a seguir).


**Decidido 26 Dez (Arquiteto, recomendações aceites):** sem sítio livre na borda → o painel toma a forma pequena (burst), na próxima ronda do On tap; o plano da parede (`WallPlanFlow`) senta-se fora dos painéis abertos, numa ronda do plano da parede; `OnTapDepthRule` sai (só testes) se o contentor não quiser refit/lean — decidir na U-CL-WALL. No Away do Premium claro o painel encosta ao mini-mapa do canto (print) → mesma regra de sítio livre.
