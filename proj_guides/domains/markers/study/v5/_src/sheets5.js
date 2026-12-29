// Markers v5: one entry per print (img/<id>.jpg). Frames: {label, rec, rule, fmt, look, sc | spec, post}
(function () {
const M = window.MK2, X = window.MK5, L = window.MK4.LOOKN, W = {};
const LK = ['pl', 'pd', 'ql', 'qd'];
// the far, seated visitor: 5 m from the wall, phone, today's year, no names (LOD at that distance), rule D (floors 28/24/12 pt)
const far = { d: 5, cx: 1975, fy: 46, cyFrac: .4, size: 'D4', all: 1, noNames: 1 };
const TAP = 'casa_das_carnes';
const tapXY = o => X.at(o, TAP);

// ---- D16: the problem, then the versions (each a variation of the same far view) ----
W.v5_d16_versions = { t: 'D16 · visitante longe (5 m, sentado) · pontos pequenos e juntos · 5 versões (telemóvel, Premium claro)', frames: [
  { label: 'Hoje · toque de 44 pt cobre 4 pontos', fmt: 'phone', look: 'pl', sc: Object.assign({}, far), rule: 'a 5 m os 12 lugares cabem em 110 pt; o dedo (44 pt, a vermelho) apanha 4; o Unity hoje: o toque do +N chama <code>SelectCluster</code> e ninguém o ouve', post: o => { const c = tapXY(o); X.tapRing(o, TAP, 44); X.finger(o, c.x + 20, c.y + 30); } },
  { label: 'V1 · «Places here» (lista)', fmt: 'phone', look: 'pl', sc: Object.assign({}, far), rule: 'o mais barato (TsSheet + TsList); mas só nomes: longe da parede não sabes qual é qual no sítio', post: o => { X.tapRing(o, TAP, 44); X.placesHere(o, 'pl', o.f.H - 410); } },
  { label: 'V2 · lupa quadrada no sítio do toque', fmt: 'phone', look: 'pl', sc: Object.assign({}, far), rule: 'a foto da zona, ×3,5, com todos os lugares e nomes; tocas dentro. Tapa a parede por cima; pequena para os nomes; sem lista (leitor de ecrã)', post: o => { X.frameOn(o); X.loupeFloat(o, 'pl', { W: 330 }); } },
  { label: 'V3 · painel «Closer look» com a foto da lupa', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, far), rule: 'um toque ambíguo (2+ pontos no dedo) ou no +N abre o painel do kit: a foto da zona tocada, LOD denso, nomes; a moldura Show marca a zona na parede; puxado para cima = a lista', post: o => { X.frameOn(o); X.zoomPanel(o, 'pl'); } },
  { label: 'V4 · lupa no sítio + lista no painel', fmt: 'phone', look: 'pl', sc: Object.assign({}, far), rule: 'duas superfícies ao mesmo tempo (lupa + folha): fere «um controlo de cada vez»; a lupa fica pequena', post: o => { X.frameOn(o); X.loupeFloat(o, 'pl', { W: 250, y: 150 }); X.placesHere(o, 'pl', o.f.H - 380); } }
] };

// ---- D16 recommended: the flow, 4 frames ----
W.v5_d16_flow = { t: 'D16 · V3 recomendada · o caminho: toque → painel «Closer look» → toque no lugar → On tap (telemóvel, Premium claro)', frames: [
  { label: '1 · toque ambíguo a 5 m', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, far), rule: '2+ pontos debaixo do dedo (ou o +N do LOD) → não escolhe ao calhas', post: o => { const c = tapXY(o); X.tapRing(o, TAP, 44); X.finger(o, c.x + 20, c.y + 30); } },
  { label: '2 · painel a meio (Half)', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, far), rule: 'entra com o preset do kit da folha; a moldura Show (cantos dourados) diz de onde é a foto', post: o => { X.frameOn(o); X.zoomPanel(o, 'pl', { tapIn: 'se_de_lisboa' }); } },
  { label: '3 · puxado para cima (Full): foto + lista', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, far), rule: 'a lista = os mesmos lugares (nome + tipo); é o caminho do leitor de ecrã e de quem não quer apontar', post: o => { X.zoomPanel(o, 'pl', { full: 1, top: 120 }); } },
  { label: '4 · escolhido → On tap', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, far, { states: { se_de_lisboa: { a: 'sel' } } }), rule: 'o painel fecha, o lugar fica «Selected» e abre o On tap dele; Back → volta ao painel «Closer look» como o deixaste', post: o => { X.noNav(o); o.scr.insertAdjacentHTML('beforeend', `<div class="sheet2" style="top:${o.f.H - 190}px"><div class="grab"></div><div class="hd"><h3>Lisbon Cathedral</h3><span class="xdisc">${M.ico('x')}</span></div><div class="lr"><span class="tx">Churches &amp; convents · Standing<small>On tap (o painel do lugar, domínio On tap)</small></span></div></div>`); } }
] };

// ---- D16 recommended in the 4 looks ----
W.v5_d16_looks = { t: 'D16 · V3 «Closer look» nos 4 looks', frames: LK.map(lk => ({ label: 'Closer look · ' + L[lk], rec: 1, fmt: 'phone', look: lk, sc: Object.assign({}, far), post: o => { X.frameOn(o); X.zoomPanel(o, lk); } })) };

// ---- D16: the picture source (what the «photo of the loupe» is) ----
W.v5_d16_tablet = { t: 'D16 · V3 no tablet (painel lateral, a parede fica à vista)', frames: [
  { label: 'Tablet · Closer look ao lado', rec: 1, fmt: 'tablet', look: 'pl', sc: Object.assign({}, far, { d: 4 }), rule: 'no tablet a folha é lateral (TsSheet Side); a parede e a moldura ficam à vista', post: o => { X.noNav(o);
    X.frameOn(o);
    const sh = M.el(`<div class="sheet2 side zp" style="width:440px"><div class="hd"><h3>Closer look</h3><span class="cnt">${X.zonePlaces().length} places</span><span class="xdisc">${M.ico('x')}</span></div><div class="zphoto" style="width:416px;height:${Math.round(416 * X.ZONE.h / X.ZONE.w)}px"></div><div class="zcap">Tap a place in the picture</div>${X.zonePlaces().slice(0, 5).map(p => `<div class="lr"><span class="sw">${window.MARK4(p, { d: 26, lvl: Math.min(p.lvl, 2) })}</span><span class="tx">${p.name}<small>${X.KIND[p.cat]}</small></span>${M.ico('chev')}</div>`).join('')}</div>`);
    o.scr.appendChild(sh); const v = X.loupeView('pl', 416, Math.round(416 * X.ZONE.h / X.ZONE.w)); sh.querySelector('.zphoto').appendChild(v.scr); M.place(v);
  } }] };

// ---- Map key v5 ----
const lg = { d: 1.6, cx: 1975, fy: 40, size: 'D4' };
const sheetOnly = (sc, lk, variant) => ({ spec: () => { const f = { W: 390, H: sc.H || 844 }; const s = M.el(`<div class="screen lk-${lk}" style="width:${f.W}px;height:${f.H}px"></div>`); s.innerHTML = `<div class="plaster"></div>` + X.mapKey(Object.assign({ legendTop: 16 }, sc), f, variant); return s; } });
W.v5_key = { t: 'Legenda «Map key» v5 · duas dimensões com nome: 1 · tipo de lugar (cor + símbolo) · 2 · estado (a linha) · telemóvel, Premium claro', frames: [
  Object.assign(sheetOnly({ H: 1000 }, 'pl'), { fmt: { W: 390 }, label: 'A · uma folha, duas secções numeradas (conteúdo inteiro)', rec: 1, rule: 'em cima, o «como se lê» (1 marca com as 2 dimensões); depois 1 · tipo (7, com o nome da cor), 2 · estado (7 linhas), e as 3 marcas da app' }),
  { label: 'A · aberta pelo Tempo (começa no 2 · estado)', rec: 1, fmt: 'phone', look: 'pl', sc: Object.assign({}, lg, { year: '1756', sheet: 'none' }), rule: 'o Tempo («Legend ›») abre a mesma página na secção 2; os Filtros abrem na 1; Back volta a quem a abriu', post: o => { o.scr.insertAdjacentHTML('beforeend', X.mapKey({ legendTop: 70, legendFrom: 'state', legendBack: 1 }, o.f)); } },
  Object.assign(sheetOnly({ H: 844, tab: 1 }, 'pl', 'tabs'), { fmt: { W: 390 }, label: 'B · duas abas (1 · tipo | 2 · estado)', rule: 'mais curta, mas esconde metade: o visitante não vê as 2 dimensões juntas' })
] };
W.v5_key_looks = { t: 'Legenda «Map key» v5 · A recomendada · 4 looks (conteúdo inteiro)', frames: LK.map(lk => Object.assign(sheetOnly({ H: 1000 }, lk), { fmt: { W: 390 }, label: 'Map key · ' + L[lk], rec: 1 })) };
W.v5_key_tablet = { t: 'Legenda «Map key» v5 · tablet (painel lateral, 2 colunas)', frames: [{ label: 'Tablet · Map key', rec: 1, fmt: 'tablet', look: 'pl', sc: Object.assign({}, lg, { sheet: 'none' }), post: o => { o.scr.querySelectorAll('.disc').forEach(e => e.remove()); o.scr.insertAdjacentHTML('beforeend', X.mapKey({}, o.f)); } }] };
window.SHEETS5 = W;
})();
