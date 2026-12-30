// Markers v7: one entry per print (img/<id>.jpg). Frames: {label, rec, rule, fmt, look, sc | spec, post}
(function () {
const M = window.MK2, X = window.MK5, Y = window.MK6, Z = window.MK7, W = {};
const far = { d: 5, cx: 1975, fy: 46, cyFrac: .4, size: 'D4', all: 1, noNames: 1 };
const SE = 'se_de_lisboa', CA = 'casa_das_carnes';
const zone = () => X.zonePlaces().map(p => p.id);
const first = id => [id].concat(zone().filter(i => i !== id));
const sc = extra => Object.assign({}, far, extra || {});
const fingerOn = (o, id) => { const c = X.at(o, id); X.tapRing(o, id, 44); X.finger(o, c.x + 20, c.y + 30); };
const fingerIn = (o, c, id) => { const r = c.sh.querySelector('.zphoto').getBoundingClientRect(), q = o.scr.getBoundingClientRect(), a = X.at(c.v, id); X.finger(o, r.left - q.left + a.x + 18, r.top - q.top + a.y + 18); };

// ---- the Closer look, end to end ----
W.v7_closer_e2e = { t: 'Closer look · de ponta a ponta: toque ambíguo → Half → a linha abre com o On tap → About → ‹ → ‹ → parede (telemóvel, Premium claro)', frames: [
  { label: '1 · toque com 2+ pontos', rec: 1, fmt: 'phone', look: 'pl', sc: sc(), rule: 'a 5 m o dedo (44 pt, a vermelho) apanha 4 pontos: não escolhe ao calhas. Com 1 só ponto o On tap abre direto na parede', post: o => { fingerOn(o, CA); Z.step(o, '<b>Toque</b> na parede: 2+ pontos debaixo do dedo, ou o +N', 240); } },
  { label: '2 · Closer look (Half)', rec: 1, fmt: 'phone', look: 'pl', sc: sc(), rule: 'a folha do kit abre a meio: a imagem da zona (zoom calculado: cada marca ≥ 44 pt); a moldura Show marca a zona na parede', post: o => { X.frameOn(o); const c = Z.closer(o, 'pl', {}); fingerIn(o, c, SE); Z.step(o, '<b>Toque</b> na marca da Lisbon Cathedral (ou na linha)'); } },
  { label: '3 · sobe; a linha abre com o On tap', rec: 1, fmt: 'phone', look: 'pl', sc: sc(), rule: 'a lista rola até ao lugar; debaixo do chevron, recuada, a MESMA peça On tap (imagem por trás, título à frente, botões em baixo); o lugar fica Selected na imagem e na parede', post: o => { X.frameOn(o); Z.closer(o, 'pl', { open: SE, top: 96, rows: first(SE) }); Z.step(o, '<b>Toque</b> About'); } },
  { label: '4 · About → cartão', rec: 1, fmt: 'phone', look: 'pl', sc: sc(), rule: 'About, Media e Guide abrem a página do dono no caminho; o ‹ diz «Closer look». Save fica na folha (aviso curto do kit)', post: o => { Y.cardPage(o, 'pl', SE); Z.step(o, '<b>‹</b> volta à folha'); } },
  { label: '5 · ‹ → a folha como a deixaste', rec: 1, fmt: 'phone', look: 'pl', sc: sc(), rule: 'a linha continua aberta, a lista no mesmo sítio. Tocar outro lugar fecha esta linha e abre a dele (um de cada vez)', post: o => { X.frameOn(o); Z.closer(o, 'pl', { open: SE, top: 96, rows: first(SE) }); Z.step(o, '<b>‹</b> (ou toque na cabeça da linha) fecha a linha'); } },
  { label: '6 · ‹ → a linha fecha', rec: 1, fmt: 'phone', look: 'pl', sc: sc(), rule: 'o lugar volta ao repouso; a folha fica, com a imagem e a lista', post: o => { X.frameOn(o); Z.closer(o, 'pl', { top: 96, rows: first(SE) }); Z.step(o, '<b>‹</b> fecha a folha · <b>✕</b> em qualquer passo fecha tudo'); } },
  { label: '7 · ‹ ou ✕ → a parede', rec: 1, fmt: 'phone', look: 'pl', sc: sc(), rule: 'a folha desce, a moldura sai, nada fica escolhido. Reduce Motion: tudo sem movimento (presets do kit)', post: o => { Z.step(o, 'de volta à parede, como antes do toque', 240); } }
] };

// ---- On tap inside the row = the same piece ----
W.v7_row_ontap = { t: 'On tap dentro da linha = a MESMA peça On tap Premium (TsPlaceFloat, painel), recuada debaixo do chevron · sem painel duplicado', frames: [
  { label: 'a · On tap na parede (a peça do kit)', rec: 1, fmt: 'phone', look: 'pl', sc: { d: 1.6, cx: 1950, fy: 34, size: 'D4', all: 1, states: { [SE]: { a: 'sel' } } }, rule: 'o On tap de hoje com 1 ponto no dedo: a peça <code>TsPlaceFloat</code> (Panel) com a linha ao marcador', post: o => { X.noNav(o); Z.wallOnTap(o, 'pl', SE); } },
  { label: 'b · a mesma peça na linha aberta', rec: 1, fmt: 'phone', look: 'pl', sc: sc(), rule: 'igual, sem linha ao marcador: o <code>OnTapView</code> enche a mesma peça, posta na linha da lista, recuada à largura do texto. Sem argumentos de aspeto', post: o => { X.frameOn(o); Z.closer(o, 'pl', { open: SE, top: 96, rows: first(SE) }); } },
  { label: 'c · outro lugar: o estado vem na peça', rec: 1, fmt: 'phone', look: 'pl', sc: sc(), rule: 'Meat Market, perdido em 1755: a marca da linha e da imagem mostram o estado; o sobretítulo da peça diz «Gone» e o ano', post: o => { X.frameOn(o); Z.closer(o, 'pl', { open: CA, top: 96, rows: first(CA), states: { [CA]: { t: 'lost', y: '−1755' } } }); } }
] };

// ---- Map key ----
const lg = { d: 1.6, cx: 1975, fy: 40, size: 'D4' };
const keyOnly = (H, from) => ({ spec: () => { const s = M.el(`<div class="screen lk-pl" style="width:390px;height:${H}px"></div>`); s.innerHTML = `<div class="plaster"></div>` + Z.mapKey({ top: 16, from }); return s; } });
W.v7_key = { t: 'Legenda «Map key» · «Categoria do lugar» (cor + símbolo) e «Estado do lugar» (a linha) · o que o visitante decora e o que cada cor diz (telemóvel, Premium claro)', frames: [
  Object.assign(keyOnly(1150), { label: 'A · aberta pelos Filtros (começa no 1)', rec: 1, fmt: { W: 390 }, rule: 'em cima, as 2 coisas a decorar; 1 · Categoria do lugar: cada cor tem nome e nunca muda com o estado; 2 · Estado do lugar: a linha tem a cor da categoria, só o padrão diz o estado; no fim, o que a app junta (cheio, dourado, esbatido)' }),
  { label: 'A · aberta pelo Tempo (começa no 2)', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, lg, { year: '1756', sheet: 'none' }), rule: 'a mesma página, na secção 2; Back volta a quem a abriu', post: o => { o.scr.insertAdjacentHTML('beforeend', Z.mapKey({ top: 70, from: 'state', back: 1 })); } }
] };
window.SHEETS7 = W;
})();
