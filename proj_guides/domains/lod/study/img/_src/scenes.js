// LOD study scenes: the wall width seen S (m) and the place at the screen's centre (cm on the wall)
window.SCENES = {
  far:  { t: 'Longe · S = 9 m (≈ 8 m da parede)', s: 'longe', sc: { S: 9, cx: 1590, wall: 'far' } },
  mid:  { t: 'Meio · S = 3,5 m (≈ 3 m)', s: 'meio', sc: { S: 3.5, cx: 1950, wall: 'mid' } },
  near: { t: 'Perto · S = 1,4 m (≈ 1,2 m)', s: 'perto', sc: { S: 1.4, cx: 1985, wall: 'near' } },
  here: { t: '«Places here» aberta (toque no «+N»)', s: 'Places here', sc: { S: 3.5, cx: 1950, wall: 'mid', sheet: 1, cy: 0.3 } },
  panel: { t: 'Debaixo de um painel (On tap da Sé aberto)', s: 'painel aberto', sc: { S: 3.5, cx: 1950, wall: 'mid', states: { se_de_lisboa: 'sel' },
    panelFor: { phone: { x: 210, y: 296, w: 170, h: 176 }, tablet: { x: 650, y: 214, w: 300, h: 190 } } } },
  opt_plus: { t: 'Opções do «+N» (meio, telemóvel)', only: 1, variants: [['Opção A · pílula no ecrã (RECOMENDADO)', { S: 3.5, cx: 1950, wall: 'mid' }], ['Opção B · «+N» na etiqueta da zona', { S: 3.5, cx: 1950, wall: 'mid', plus: 'zone' }], ['Opção C · disco de cacho (hoje)', { S: 3.5, cx: 1950, wall: 'mid', plus: 'pie' }]] },
  opt_names: { t: 'Opções do nome (meio, telemóvel)', only: 1, variants: [['Opção A · nome curto (RECOMENDADO)', { S: 3.5, cx: 1950, wall: 'mid' }], ['Opção B · nome completo', { S: 3.5, cx: 1950, wall: 'mid', full: 1 }]] }
};
