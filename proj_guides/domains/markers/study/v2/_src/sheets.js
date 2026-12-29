// Markers study v2: one entry per print (img/<id>.jpg). Frames: {label, rec, rule, fmt, look, sc | kind:'spec'|'chart', ruler:[sizeKey, d]}.
(function () {
const T1756 = { se_de_lisboa: { t: 'damaged' }, castelo_de_sao_jorge: { t: 'damaged' }, conceicao_velha: { t: 'ruin' }, alfandega_das_sete_casas: { t: 'lost' }, casa_das_carnes: { t: 'lost' }, limoeiro: { t: 'damaged' }, convento_de_santa_monica: { t: 'nodate' }, tribunal_da_vedoria: { t: 'lost' }, sao_vicente_de_fora: { t: 'damaged' }, chafariz_de_apolo: { t: 'nodate' } };
const with_ = (base, extra) => { const o = JSON.parse(JSON.stringify(base)); for (const [k, v] of Object.entries(extra)) o[k] = Object.assign(o[k] || {}, v); return o; };
const view = d => ({ d, cx: d >= 8 ? 1945 : d >= 4 ? 1955 : 1962, fy: 50 });
const strip = (key, fmt, rec) => [1, 2, 4, 8].map(d => ({ label: `Opção ${MK2.SIZE[key].name.split(' · ')[0]} · d = ${d} m`, rec, fmt, look: 'pl', sc: Object.assign(view(d), { size: key }), ruler: [key, d] }));
const W = {};
// ---- size ----
for (const [k, r] of [['D', 1], ['C', 0], ['R', 0], ['K', 0]]) { W['size_' + k + '_phone'] = { t: `Tamanho · ${MK2.SIZE[k].name} · telemóvel a 1, 2, 4 e 8 m`, frames: strip(k, 'phone', r) }; W['size_' + k + '_tablet'] = { t: `Tamanho · ${MK2.SIZE[k].name} · tablet a 1, 2, 4 e 8 m`, cols: 2, frames: strip(k, 'tablet', r) }; }
W.chart_phone = { t: 'Tamanho · as 4 regras em números · telemóvel', frames: [{ kind: 'chart', fmt: 'phone', label: 'Gráfico · telemóvel' }] };
W.chart_tablet = { t: 'Tamanho · as 4 regras em números · tablet', frames: [{ kind: 'chart', fmt: 'tablet', label: 'Gráfico · tablet' }] };
W.size_cm_phone = { t: 'Tamanho · valores da parede: 20/15/10 cm (LivingRoom) vs 12/9/6 cm (Panorama, 114 cm de alto)', frames: [
  { label: 'Panorama 20/15/10 cm · d = 1 m', fmt: 'phone', look: 'pl', sc: Object.assign(view(1), { size: 'D', all: 1 }), ruler: ['D', 1] },
  { label: 'Panorama 12/9/6 cm · d = 1 m', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign(view(1), { size: 'D12', all: 1 }), ruler: ['D12', 1] },
  { label: 'Panorama 20/15/10 cm · d = 0,7 m', fmt: 'phone', look: 'pl', sc: Object.assign(view(.7), { size: 'D', all: 1, cx: 1975 }), ruler: ['D', .7] },
  { label: 'Panorama 12/9/6 cm · d = 0,7 m', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign(view(.7), { size: 'D12', all: 1, cx: 1975 }), ruler: ['D12', .7] }] };
W.names_phone = { t: 'Nome · fixo no ecrã vs a escalar com a marca (d = 2,5 m, regra D)', frames: [
  { label: 'Nome fixo 15/13 pt', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign(view(2.5), { size: 'D' }), rule: 'a marca segue a regra; o nome fica sempre 15 pt (N1) / 13 pt (N2, N3)' },
  { label: 'Nome a escalar', fmt: 'phone', look: 'pl', sc: Object.assign(view(2.5), { size: 'D', scaleNames: 1 }), rule: 'o nome encolhe com a marca: N1 28 pt → nome a ~9,5 pt; N2 20 pt → ~8 pt: ilegível' }] };
W.touch_phone = { t: 'Tamanho · área de toque desenhada (≥ 44 pt, a tracejado vermelho)', frames: [
  { label: 'Regra D · d = 2 m · toque', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign(view(2), { size: 'D', hits: 1 }), ruler: ['D', 2] },
  { label: 'Regra D · d = 4 m · toque', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign(view(4), { size: 'D', hits: 1 }), ruler: ['D', 4] }] };
// ---- states ----
const LOOKN = { pl: 'Premium claro', pd: 'Premium escuro', ql: 'Playful claro', qd: 'Playful escuro' };
for (const lk of ['pl', 'pd', 'ql', 'qd']) W['states_sheet_' + lk] = { t: `Estados · folha única (marca N1/N2/N3 + chip fora do ecrã) · ${LOOKN[lk]}`, frames: [{ kind: 'spec', mode: 'A', fmt: { W: 1180, H: 900 }, look: lk, label: `Opção A · uma linguagem · ${LOOKN[lk]}`, rec: 1 }] };
W.states_optB = { t: 'Estados · Opção B · o Tempo com contornos próprios (estudo Tempo v1)', frames: [{ kind: 'spec', mode: 'B', fmt: { W: 1180, H: 900 }, look: 'pl', label: 'Opção B · contorno tracejado/pontilhado à volta da marca + ponto laranja' }] };
W.states_optC = { t: 'Estados · Opção C · só cor (os selos de hoje: verde/amarelo/vermelho/cinza)', frames: [{ kind: 'spec', mode: 'C', fmt: { W: 1180, H: 900 }, look: 'pl', label: 'Opção C · selo de cor, sem aro' }] };
const w1756 = { d: 1, cx: 1968, fy: 52, size: 'D12', year: '1756', states: T1756, l3S: 2 };
W.wall_1756 = { t: 'Estados na parede · ano 1756 (estados de exemplo) · as 3 opções', frames: [
  { label: 'Opção A · uma linguagem (aro)', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, w1756, { mode: 'A' }), rule: 'danificado = traço longo · ruína = médio · perdido = curto + «−1755» · sem data = pontos + ?' },
  { label: 'Opção B · contornos do Tempo v1', fmt: 'phone', look: 'pl', sc: Object.assign({}, w1756, { mode: 'B' }), rule: 'contorno à volta da marca + ponto laranja: 2.ª linguagem ao lado do aro de 1755' },
  { label: 'Opção C · só cor', fmt: 'phone', look: 'pl', sc: Object.assign({}, w1756, { mode: 'C' }), rule: 'selo verde/amarelo/vermelho: só cor (falha daltónicos, sol)' }] };
const s2 = { d: 1.1, cx: 1975, fy: 50, size: 'D12' };
W.attention = { t: 'Estados de atenção na parede · escolhido, destaque, pesquisa, jogo, filtro', frames: [
  { label: 'Escolhido', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, s2, { states: { se_de_lisboa: { a: 'sel' } }, regions: { se_de_lisboa: 'glow' } }), rule: 'face na cor da categoria + Soft glow da região' },
  { label: 'Em destaque (Guia)', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, s2, { states: { castelo_de_sao_jorge: { a: 'feat' } }, azu: 'See the castle up on the hill? Tap it.' }), rule: 'brilho dourado a respirar, 1 por vista' },
  { label: 'Pesquisa «church»', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, s2, { cx: 1955, typed: 'church', states: { se_de_lisboa: { a: 'hit' }, conceicao_velha: { a: 'hit' }, convento_de_santa_monica: { a: 'hit' } }, off: [{ id: 'sao_vicente_de_fora', a: 'hit', side: 'right', pos: 'right:0;top:330px', dist: '1 m' }] }), rule: 'aro dourado; o resultado fora do ecrã vira chip' },
  { label: 'Alvo de jogo', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, s2, { game: 'Find a church · 2/5', states: { conceicao_velha: { a: 'target' } } }), rule: 'aro dourado + bandeira (sem tracejado: o tracejado é do tempo)' },
  { label: 'Filtro «Religious»', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, s2, { chips: [['Religious', 1, 1], ['1756', 1, 1]], states: with_(T1756, { castelo_de_sao_jorge: { a: 'off' }, alfandega_das_sete_casas: { a: 'off' }, casa_das_carnes: { a: 'off' }, limoeiro: { a: 'off' }, terreiro_do_trigo: { a: 'off' }, chafariz_de_apolo: { a: 'off' }, tribunal_da_vedoria: { a: 'off' } }) }), rule: 'fora do filtro = 36 %, sem nome; os de dentro mantêm o estado do tempo' }] };
// ---- off-screen chip ----
const ocA = [{ id: 'se_de_lisboa', a: 'sel', side: 'left', pos: 'left:0;top:330px', dist: '2 m' }, { id: 'sao_vicente_de_fora', a: 'feat', t: 'damaged', side: 'right', pos: 'right:0;top:420px', dist: '1 m' }, { id: 'alfandega_das_sete_casas', a: 'hit', t: 'lost', side: 'right', pos: 'right:0;top:480px', dist: '3 m' }];
const offView = { d: 0.6, cx: 1985, fy: 50, size: 'D12', year: '1756', states: with_(T1756, {}), mode: 'A' };
W.offchip = { t: 'Chip fora do ecrã · recomendado (quem não pode desaparecer leva chip na borda, com o seu estado)', frames: [
  { label: 'Opção A · chip com a marca pequena', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, offView, { off: ocA }), rule: 'só escolhido, destaque, resultados, alvo; a marca a 24 pt com aro/etiqueta; seta = lado de saída' },
  { label: 'Opção A · tablet', rec: 1, fmt: 'tablet', look: 'pl', sc: Object.assign({}, offView, { d: 1.2, cx: 1840, off: [{ id: 'castelo_de_sao_jorge', a: 'target', t: 'damaged', side: 'right', pos: 'right:0;top:260px', dist: '1 m' }, { id: 'se_de_lisboa', a: 'sel', t: 'damaged', side: 'right', pos: 'right:0;top:320px', dist: '1 m' }, { id: 'alfandega_das_sete_casas', a: 'hit', t: 'lost', side: 'right', pos: 'right:0;top:380px', dist: '1,8 m' }] }), rule: 'iguais no tablet; empilhados 60 pt; no máximo 3 por borda, o resto «+N»' }] };
W.offchip_opts = { t: 'Chip fora do ecrã · opções', frames: [
  { label: 'Opção A · chip com a marca pequena', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, offView, { off: ocA }) },
  { label: 'Opção B · só a seta dourada', fmt: 'phone', look: 'pl', sc: Object.assign({}, offView, { runs: [{ pos: 'left:6px;top:340px', rot: 180 }, { pos: 'right:6px;top:430px' }, { pos: 'right:6px;top:490px' }] }), rule: 'diz «há algo», não diz o quê nem o estado' },
  { label: 'Opção C · contagem por borda', fmt: 'phone', look: 'pl', sc: Object.assign({}, offView, { tips: [{ pos: 'left:0;top:330px;border-radius:0 20px 20px 0', html: '‹ 1 more' }, { pos: 'right:0;top:440px;border-radius:20px 0 0 20px', html: '2 more ›' }] }), rule: 'conta, mas não diz o quê; precisa de toque extra' }] };
// ---- legend ----
const lg = { d: 1.6, cx: 1975, fy: 40, size: 'D12', year: '1756', states: T1756 };
W.legend = { t: 'Legenda · painel «Map key» (telemóvel: folha; tablet: painel lateral)', frames: [
  { label: 'Telemóvel · aberta (topo)', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, lg, { sheet: 'legend', legendTop: 70 }) },
  { label: 'Telemóvel · rolada (tempo e marcas)', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, lg, { sheet: 'legend', legendTop: 70, legendFrom: 'time' }) },
  { label: 'Tablet · painel lateral, 2 colunas', rec: 1, fmt: 'tablet', look: 'pl', sc: Object.assign({}, lg, { sheet: 'legend', sideSheet: 1 }) }] };
W.legend_looks = { t: 'Legenda · 4 looks', frames: ['pl', 'pd', 'ql', 'qd'].map(lk => ({ label: 'Map key · ' + LOOKN[lk], rec: 1, fmt: 'phone', look: lk, sc: Object.assign({}, lg, { sheet: 'legend', legendTop: 70, legendFrom: 'time' }) })) };
W.legend_from_time = { t: 'Legenda · entrada 1: pelo painel do Tempo (o painel é do estudo do Tempo)', frames: [
  { label: '1 · faixa do tempo fechada', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, lg, { fy: 50 }), rule: 'toque em ⌃ abre o painel' },
  { label: '2 · painel do Tempo', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, lg, { sheet: 'time', tapLink: 1 }), rule: 'linha «What the marks mean ›» no fim' },
  { label: '3 · legenda, aberta em «Through time»', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, lg, { sheet: 'legend', legendTop: 70, legendFrom: 'time', legendBack: 1 }), rule: '‹ volta ao painel do Tempo' }] };
W.legend_from_filters = { t: 'Legenda · entrada 2: pelo painel de Filtros (o painel é do estudo Pesquisa)', frames: [
  { label: '1 · barra de pesquisa · filtros', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, lg, { fy: 50, slidersOn: 1 }), rule: 'toque no ícone de filtros' },
  { label: '2 · painel de Filtros', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, lg, { sheet: 'filters', tapLink: 1 }), rule: 'os chips já usam as mesmas marcas; «What the marks mean ›» no fim' },
  { label: '3 · legenda, aberta em «Kinds of place»', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, lg, { sheet: 'legend', legendTop: 70, legendBack: 1 }), rule: '‹ volta aos Filtros' }] };
W.legend_opts = { t: 'Legenda · opções', frames: [
  { label: 'Opção A · um painel «Map key»', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, lg, { sheet: 'legend', legendTop: 70, legendFrom: 'time' }) },
  { label: 'Opção B · cada painel com a sua legenda', fmt: 'phone', look: 'pl', sc: Object.assign({}, lg, { sheet: 'time', inlineKey: 1 }), rule: 'repetida no Tempo, nos Filtros, no cartão, no mapa da cidade' },
  { label: 'Opção C · toque longo numa marca', fmt: 'phone', look: 'pl', sc: Object.assign({}, lg, { fy: 50, tips: [{ pos: 'left:150px;top:300px', html: '<b>Lost in 1755</b>Short dashes: nothing of it stands after that year.' }] }), rule: 'escondido: ninguém descobre o toque longo' }] };
// ---- regions ----
const rg = { d: 1, cx: 1962, fy: 38, size: 'D12' };
W.regions = { t: 'Regiões · repouso, escolhido, em destaque', frames: [
  { label: 'Repouso · Quiet (nada)', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, rg) },
  { label: 'Escolhido · Soft glow', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, rg, { states: { se_de_lisboa: { a: 'sel' } }, regions: { se_de_lisboa: 'glow' } }) },
  { label: 'Em destaque · Spotlight', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, rg, { states: { se_de_lisboa: { a: 'feat' } }, spot: 'se_de_lisboa', azu: 'Look: the cathedral and its two towers.' }) }] };
W.regions_opts = { t: 'Regiões · opções', frames: [
  { label: 'Opção B · Hairline em repouso', fmt: 'phone', look: 'pl', sc: Object.assign({}, rg, { regions: { se_de_lisboa: 'hair', castelo_de_sao_jorge: 'hair', casa_das_carnes: 'hair', limoeiro: 'hair', convento_de_santa_monica: 'hair', conceicao_velha: 'hair', terreiro_do_trigo: 'hair', tribunal_da_vedoria: 'hair' } }), rule: 'todas as linhas em repouso: a pintura fica riscada' },
  { label: 'Opção C · escolhido com moldura', fmt: 'phone', look: 'pl', sc: Object.assign({}, rg, { states: { se_de_lisboa: { a: 'sel' } }, frame: 'se_de_lisboa' }), rule: 'a moldura só para um lugar sem região' }] };
// ---- final ----
const fin = { d: 1.1, cx: 1958, fy: 50, size: 'D12', year: '1756', states: with_(T1756, { se_de_lisboa: { a: 'sel' } }), regions: { se_de_lisboa: 'glow' }, azu: 'Next: São Vicente, to your right.', off: [{ id: 'sao_vicente_de_fora', a: 'feat', t: 'damaged', side: 'right', pos: 'right:0;top:226px', dist: '1 m' }] };
W.final = { t: 'Maqueta final integrada · telemóvel, 4 looks', frames: ['pl', 'pd', 'ql', 'qd'].map(lk => ({ label: 'Final · ' + LOOKN[lk], rec: 1, fmt: 'phone', look: lk, sc: fin })) };
W.final_tablet = { t: 'Maqueta final integrada · tablet', frames: [{ label: 'Final · Premium claro', rec: 1, fmt: 'tablet', look: 'pl', sc: Object.assign({}, fin, { cx: 1975, off: [{ id: 'forte_de_sao_joao', a: 'feat', side: 'left', pos: 'left:0;top:330px', dist: '1 m' }], azu: 'Next: the São João Fort, to your left.' }) }] };
window.SHEETS = W;
})();
