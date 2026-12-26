# Pontas soltas · ontap
Só o que está aberto, cada uma com dono ou recomendação. Decisões em vigor: `_ontap.md`.
- **On tap:** sombra do pé da pesquisa (Premium claro): nos prints da U-CL-WALL não há sombra à parte; só a borda de baixo do volume de vidro do kit, igual à das teclas redondas. Rec.: fechar, salvo se o programador ainda a vir no telefone.
- **Playful, faixa dourada do título:** OT-130 pede o pincel Highlight; a maqueta ot5 não tem faixa (título creme no balão azul). Está atrás de um interruptor no `TsPlaceFloat`. 🔔 ao programador (página de revisão, com `TestEvidence/rounds/U-CL-WALL/band_compare.jpg`). Rec.: seguir a maqueta, sem faixa.
- **Playful, tamanho do balão:** o balão é bem mais pequeno que o da ot5 e esconde o subtítulo (cai por partes inteiras até sumir). Rec.: ronda de aspeto do On tap a seguir à decisão da faixa: o balão cresce para caber sobretítulo + título + subtítulo como na ot5, pelos tokens `--ts-cmp-place-float-*`.
- **Painel encostado sem sítio livre:** entre a peça assente, o Azu e o plano da parede pode não haver sítio; o painel fica então sobre o mais leve (o plano, depois o Azu, depois a linha lateral, a peça por último); no Playful (balão alto) em Away o balão toma o canto de baixo: o Azu sai e o «Through time» esconde-se por baixo do painel (regra dele). Rec.: o plano da parede assenta fora dos painéis abertos (`WallPlanFlow.Seat`), numa ronda do plano.
- **Fechar durante a saída + outro lugar a abrir:** já provado em `OneCall_…` (fecha, abre o vizinho logo a seguir).


**Decidido 26 Dez (Arquiteto, recomendações aceites):** sem sítio livre na borda → o painel toma a forma pequena (burst), na próxima ronda do On tap; o plano da parede (`WallPlanFlow`) senta-se fora dos painéis abertos, numa ronda do plano da parede; `OnTapDepthRule` saiu na U-CL-WALL (o contentor não quer refit/lean). No Away do Premium claro o painel encosta ao mini-mapa do canto (print) → mesma regra de sítio livre.
