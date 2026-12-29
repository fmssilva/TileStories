// U-MARK-STUDY scenes: one entry per print sheet. S = width of wall seen (m), cx/fy = wall cm at the screen centre.
(function () {
const S1 = { S: 1, cx: 1962, fy: 45 }, S2 = { S: 2, cx: 1975, fy: 50 };
const sel = { se_de_lisboa: 'sel' }, S1r = { S: 1, cx: 1962, fy: 38 };
window.SCENES = {
  m1_far: { s: 'Longe · S 8 m', t: 'M1 · Longe (parede vista S = 8 m): só o nível 1', sc: { S: 8, cx: 1950, fy: 50 } },
  m1_mid: { s: 'Meio · S 3 m', t: 'M1 · Meio (S = 3 m): níveis 1 e 2', sc: { S: 3, cx: 1960, fy: 50 } },
  m1_close: { s: 'Perto · S 1 m', t: 'M1 · Perto (S = 1 m): os 3 níveis, nomes do nível 3', sc: S1 },
  m1_touch: { s: 'Perto · área de toque', t: 'M1 · Perto, com a área de toque desenhada (≥ 44 pt)', sc: { ...S1, hits: true } },
  m1_optB: { t: 'M1 · Opção B · tamanho real 25/15/8 cm + teto + mínimo 44', only: true, variants: [['Longe S = 8 m', { S: 8, cx: 1950, fy: 50, sizeMode: 'cm' }], ['Meio S = 3 m', { S: 3, cx: 1960, fy: 50, sizeMode: 'cm' }], ['Perto S = 1 m', { ...S1, sizeMode: 'cm' }]] },
  m1_optC: { t: 'M1 · Opção C · pt por nível ± 15 % com a distância', only: true, variants: [['Longe S = 8 m (−15 %)', { S: 8, cx: 1950, fy: 50, sizeMode: 'depth' }], ['Meio S = 3 m (0 %)', { S: 3, cx: 1960, fy: 50, sizeMode: 'depth' }], ['Perto S = 1 m (+15 %)', { ...S1, sizeMode: 'depth' }]] },
  m1_rec3: { t: 'M1 · Opção A (recomendada) · pt constante por nível', only: true, variants: [['Longe S = 8 m', { S: 8, cx: 1950, fy: 50 }], ['Meio S = 3 m', { S: 3, cx: 1960, fy: 50 }], ['Perto S = 1 m', S1]] },
  m2_rec: { t: 'M2 · Nomes · recomendado: frase/título, colados ao ponto', only: true, variants: [['Recomendado', S2]] },
  m2_caps: { t: 'M2 · Opção · MAIÚSCULAS no Premium (ST-21)', only: true, variants: [['Maiúsculas', { ...S2, caps: true }]] },
  m2_leader: { t: 'M2 · Opção · nome afastado com linha guia (hoje no Unity)', only: true, variants: [['Linha guia', { ...S2, leader: true }]] },
  m3_spec: { s: 'Estados', t: 'M3 · Os estados, peça a peça (medalhão · chip · ponto)', spec: true },
  m3_sel: { s: 'Escolhido', t: 'M3 · Escolhido: «Selected» na cor da categoria + moldura', sc: { ...S2, states: sel, frame: 'se_de_lisboa' } },
  m3_guide: { s: 'Destaque do Guia', t: 'M3 · Em destaque pelo Guia: halo a respirar (o único loop)', sc: { ...S2, states: { castelo_de_sao_jorge: 'feat' }, azu: 'See the castle up on the hill? Tap it.' } },
  m3_search: { s: 'Resultado da pesquisa', t: 'M3 · Resultado da pesquisa «church»: aro dourado, nunca esconde', sc: { ...S2, typed: 'church', states: { se_de_lisboa: 'hit', sao_vicente_de_fora: 'hit', conceicao_velha: 'hit', convento_de_santa_monica: 'hit' } } },
  m3_game: { s: 'Alvo de jogo', t: 'M3 · Alvo de um jogo: anel tracejado (TsRingMark)', sc: { ...S2, game: 'Go to São Vicente de Fora · 2/5', states: { sao_vicente_de_fora: 'target' } } },
  m3_filter: { s: 'Filtro de interesse', t: 'M3 · Filtro de interesse «Churches»: o que fica fora esbate', sc: { ...S2, chips: [['Churches', 1], ['Palaces'], ['Forts'], ['Markets']], states: { castelo_de_sao_jorge: 'off', alfandega_das_sete_casas: 'off', casa_das_carnes: 'off', limoeiro: 'off', terreiro_do_trigo: 'off', chafariz_de_apolo: 'off', tribunal_da_vedoria: 'off' } } },
  m3_under: { s: 'Escolhido debaixo do painel', t: 'M3 · Escolhido debaixo de um painel: encosta-se à borda', sc: { ...S2, fy: 62, states: { alfandega_das_sete_casas: 'sel' }, sheet: 'card', sheetPlace: 'alfandega_das_sete_casas' } },
  m3_time_lost: { s: 'Tempo 1760 · perdido', t: 'M3 · Tempo: ano 1760, lugar perdido em 1755 (oco, «−1755»)', sc: { ...S2, chips: [['In 1760', 1, 1]], states: { conceicao_velha: 'lost' }, yearTags: { conceicao_velha: '−1755' } } },
  m3_time_notyet: { s: 'Tempo 1600 · ainda não existia', t: 'M3 · Tempo: ano 1600, lugar que ainda não existia (pontilhado, «1629»)', sc: { ...S2, chips: [['In 1600', 1, 1]], states: { sao_vicente_de_fora: 'notyet' }, yearTags: { sao_vicente_de_fora: '1629' } } },
  m4_rest: { s: 'Regiões em repouso', t: 'M4 · Regiões em repouso: Quiet (nada) + Hairline num lugar (por escolha)', sc: { ...S1r, regions: { casa_das_carnes: 'hair' } } },
  m4_sel: { s: 'Escolhido · Soft glow', t: 'M4 · Escolhido com região: Soft glow (sem moldura)', sc: { ...S1r, states: sel, regions: { se_de_lisboa: 'glow', casa_das_carnes: 'hair' } } },
  m4_spot: { s: 'Spotlight do Guia', t: 'M4 · Spotlight: o herói do Guia, o resto escurece', sc: { ...S1r, states: { se_de_lisboa: 'feat' }, spot: 'se_de_lisboa', azu: 'Look: the cathedral and its two towers.' } },
  m4_frame: { t: 'M4 · Opção · escolhido com moldura (o realce de um lugar sem região)', only: true, variants: [['Moldura', { ...S1r, states: sel, frame: 'se_de_lisboa' }]] },
  m5_sheet: { s: 'Folha de opções', t: 'M5 · Folha de opções «Place mark» na tab App (os defaults)', page: true },
  final: { s: 'Final integrada', t: 'Maqueta final integrada: escolhido (Soft glow) + destaque do Guia', sc: { ...S2, states: { se_de_lisboa: 'sel', castelo_de_sao_jorge: 'feat' }, regions: { se_de_lisboa: 'glow' }, azu: 'The castle is next on our walk.' } }
};
})();
