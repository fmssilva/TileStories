// Markers v6: one entry per print (img/<id>.jpg). Frames: {label, rec, rule, fmt, look, sc | spec, post}
(function () {
const M = window.MK2, X = window.MK5, Y = window.MK6, W = {};
const far = { d: 5, cx: 1975, fy: 46, cyFrac: .4, size: 'D4', all: 1, noNames: 1 };
const SE = 'se_de_lisboa', CA = 'casa_das_carnes';
const zone = () => X.zonePlaces().map(p => p.id);
const first = id => [id].concat(zone().filter(i => i !== id));   // the list scrolled to it
const sc = extra => Object.assign({}, far, extra || {});

// ---- the question: a place tapped inside the Closer look ----
W.v6_tap_options = { t: 'Closer look · tocar num lugar dentro da folha · 3 opções (telemóvel, Premium claro)', frames: [
  { label: 'B · abre dentro da folha', rec: 1, fmt: 'phone', look: 'pl', sc: sc({ states: { [SE]: { a: 'sel' } } }), rule: 'a lista rola até ao lugar, a linha fica escolhida e abre por baixo o conteúdo do On tap (a mesma peça do kit <code>TsPlaceFloat</code>: foto, nome, Guide · About · Media · Save); na foto e na parede o lugar fica «Selected»; a zona e os vizinhos continuam à vista', post: o => { X.frameOn(o); Y.closer(o, 'pl', { open: SE, top: 96, rows: first(SE) }); } },
  { label: 'A · On tap na parede (v5)', fmt: 'phone', look: 'pl', sc: sc({ states: { [SE]: { a: 'sel' } } }), rule: 'perdes a zona e os vizinhos; a 5 m o balão nasce num ponto de 12 pt e a linha é curta; Back reabre a folha (2 superfícies que se revezam)', post: o => { X.noNav(o); Y.wallOnTap(o, 'pl', SE); } },
  { label: 'C · On tap por cima da folha', fmt: 'phone', look: 'pl', sc: sc({ states: { [SE]: { a: 'sel' } } }), rule: 'duas folhas empilhadas: tapa a foto que serve para escolher o vizinho; fere «um controlo de cada vez»', post: o => { X.frameOn(o); const c = Y.closer(o, 'pl', { sel: SE, top: 96 }); o.scr.insertAdjacentHTML('beforeend', `<div class="otdock" style="top:300px">${Y.onTapBody('pl', SE)}</div>`); Y.fillPhotos(o.scr, 'pl'); } }
] };

// ---- B, the whole path ----
W.v6_tap_flow = { t: 'Closer look · B recomendada · o caminho completo: toque → abre na folha → About → Back → fecho (telemóvel, Premium claro)', frames: [
  { label: '1 · toque na foto (Half)', rec: 1, fmt: 'phone', look: 'pl', sc: sc(), rule: 'a foto congelada da zona; cada marca tem ≥ 44 pt de toque (o zoom é calculado para isso)', post: o => { X.frameOn(o); const c = Y.closer(o, 'pl', {}); Y.fingerIn(o, c, SE); } },
  { label: '2 · sobe e a linha abre', rec: 1, fmt: 'phone', look: 'pl', sc: sc({ states: { [SE]: { a: 'sel' } } }), rule: 'um só aberto de cada vez; tocar outro lugar (foto ou lista) fecha este e abre o outro; tocar a cabeça da linha aberta fecha-a', post: o => { X.frameOn(o); Y.closer(o, 'pl', { open: SE, top: 96, rows: first(SE) }); } },
  { label: '3 · outro lugar', rec: 1, fmt: 'phone', look: 'pl', sc: sc({ states: { [CA]: { a: 'sel', t: 'lost', y: '−1755' } } }), rule: 'o estado do ano vem com ele (aqui perdido em 1755: linha curta, esbatido, ano); os botões são os do On tap', post: o => { X.frameOn(o); Y.closer(o, 'pl', { open: CA, top: 96, rows: first(CA), states: { [CA]: { t: 'lost', y: '−1755' } } }); } },
  { label: '4 · About → cartão', rec: 1, fmt: 'phone', look: 'pl', sc: sc(), rule: 'About, Media e Guide abrem a página do dono (cartão, média, Guia) no caminho; o ‹ diz «Closer look»', post: o => { Y.cardPage(o, 'pl', SE); } },
  { label: '5 · ‹ como a deixaste', rec: 1, fmt: 'phone', look: 'pl', sc: sc({ states: { [SE]: { a: 'sel' } } }), rule: 'Back um passo de cada vez: cartão → folha com a linha aberta → linha fechada → parede. ✕ fecha tudo de uma vez; o lugar volta ao repouso', post: o => { X.frameOn(o); Y.closer(o, 'pl', { open: SE, top: 96, rows: first(SE) }); o.scr.insertAdjacentHTML('beforeend', `<div class="note6" style="top:40px">‹ ‹ → a linha fecha · ‹ → a parede (a moldura sai)</div>`); } }
] };

// ---- B, the other cases ----
W.v6_tap_cases = { t: 'Closer look · B · os outros casos (telemóvel, Premium claro; tablet)', frames: [
  { label: 'a · só 1 ponto no dedo', rec: 1, fmt: 'phone', look: 'pl', sc: { d: 1.6, cx: 1950, fy: 34, size: 'D4', all: 1, states: { [SE]: { a: 'sel' } } }, rule: 'sem folha: o On tap abre direto na parede (como hoje). A folha só abre com 2+ pontos no toque ou no +N', post: o => { X.noNav(o); Y.wallOnTap(o, 'pl', SE, 200); } },
  { label: 'b · com um filtro ligado', rec: 1, fmt: 'phone', look: 'pl', sc: sc(), rule: 'fora do filtro = esbatidos na foto e no fim da lista («Outside your filter»); continuam tocáveis', post: o => { X.frameOn(o); const z = zone(), off = z.filter(i => M.P(i).cat !== 'religious' && M.P(i).cat !== 'military'); Y.closer(o, 'pl', { top: 96, off, rows: z.filter(i => !off.includes(i)).concat(off) }); } },
  { label: 'c · sem receita On tap', rec: 1, fmt: 'phone', look: 'pl', sc: sc(), rule: 'a linha mostra › em vez de ⌄: tocar abre o cartão (o caminho de hoje sem receita: <code>SelectionEventBus.Select</code>)', post: o => { X.frameOn(o); const z = zone(); Y.closer(o, 'pl', { top: 330, card: [z[2], z[4]].filter(Boolean) }); } },
  { label: 'd · toque de 44 pt', rec: 1, fmt: 'phone', look: 'pl', sc: sc(), rule: 'a tracejado o toque de cada marca (token <code>--ts-touch-target</code> = 44 pt); a zona escolhe-se para nenhum se sobrepor', post: o => { X.frameOn(o); Y.closer(o, 'pl', { hits: 1 }); } },
  { label: 'e · tablet: folha lateral, abre na folha', rec: 1, fmt: 'tablet', look: 'pl', sc: Object.assign({}, far, { d: 4, states: { [SE]: { a: 'sel' } } }), rule: 'igual ao telemóvel; a parede, a moldura e o lugar escolhido ficam à vista ao lado', post: o => { X.noNav(o); X.frameOn(o); Y.closer(o, 'pl', { side: 1, W: 440, open: SE, rows: first(SE), photoH: 230 }); } }
] };
W.v6_tap_looks = { t: 'Closer look · B · a linha aberta nos 4 looks', frames: ['pl', 'pd', 'ql', 'qd'].map(lk => ({ label: 'B · ' + window.MK4.LOOKN[lk], rec: 1, fmt: 'phone', look: lk, sc: sc({ states: { [SE]: { a: 'sel' } } }), post: o => { X.frameOn(o); Y.closer(o, lk, { open: SE, top: 96, rows: first(SE) }); } })) };

// ---- D18 ----
W.v6_d18 = { t: 'D18 · a marca tem duas casas: na parede (o contentor que já existe) e no ecrã (uma peça do kit)', frames: [
  { label: 'D18 · recomendado: parede = POI_Marker de hoje + tamanho; ecrã = TsPointMarker com símbolo e linha', rec: 1, fmt: { W: 1192 }, spec: () => { const s = M.el(`<div class="lk-pl" style="width:1192px"><div class="d18">${Y.worldTree()}${Y.screenUses('pl')}</div></div>`); return s; } }
] };
window.SHEETS6 = W;
})();
