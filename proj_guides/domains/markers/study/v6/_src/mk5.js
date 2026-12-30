// Markers v5 mockups over the v2 engine (mk2.js) + the v4 mark language (mk4.js):
// D16 «far visitor, small dots together» (tap ring, Places here, square loupe, zoom panel with the loupe's photo)
// and the global Map key reworked into two named dimensions (kind of place = colour + symbol; state = the line).
(function () {
const M = window.MK2, K = window.MK4, { CATS, ico, P } = M;
M.SIZE.LP = { name: 'lupa (marcas compactas, LOD denso)', con: [30, 26, 16] };
// kit palette (valores.md --ts-surf-category-1..8) by category; the name of its colour, said in the key
const COL = { military: ['Red', 1], squares_landscape: ['Green', 2], infrastructure: ['Blue', 3], residential: ['Magenta', 4], royal_government: ['Ochre', 5], economic: ['Olive', 6], religious: ['Violet', 7] };
const KIND = { military: 'Castles & walls', religious: 'Churches & convents', royal_government: 'Palaces & courts', residential: 'Houses', economic: 'Trade & markets', infrastructure: 'Water & works', squares_landscape: 'Squares & gardens' };

const noNav = o => o.scr.querySelectorAll('.nav,.tstrip').forEach(e => e.remove());
const at = (o, id) => { const p = P(id); return { x: (p.x - o.x0) * o.k, y: o.bandTop + p.y * o.k }; };
const atXY = (o, x, y) => ({ x: (x - o.x0) * o.k, y: o.bandTop + y * o.k });
function tapRing(o, id, dia) { const c = at(o, id); o.scr.insertAdjacentHTML('beforeend', `<div class="tapring" style="left:${c.x}px;top:${c.y}px;width:${dia}px;height:${dia}px"></div>`); }
function finger(o, x, y) { o.scr.insertAdjacentHTML('beforeend', `<div class="finger" style="left:${x}px;top:${y}px"></div>`); }
// the zone of the wall the loupe shows: centre (cm) and size (cm)
const ZONE = { cx: 1972, cy: 42, w: 100, h: 66 };
function zoneBox(o) { const a = atXY(o, ZONE.cx - ZONE.w / 2, ZONE.cy - ZONE.h / 2), b = atXY(o, ZONE.cx + ZONE.w / 2, ZONE.cy + ZONE.h / 2); return { x: a.x, y: a.y, w: b.x - a.x, h: b.y - a.y }; }
function frameOn(o, cls) { const z = zoneBox(o), pad = 4; o.scr.insertAdjacentHTML('beforeend', `<div class="frame ${cls || ''}" style="left:${z.x - pad}px;top:${z.y - pad}px;width:${z.w + 2 * pad}px;height:${z.h + 2 * pad}px;z-index:7"><i></i><i></i><i></i><i></i></div>`); }
// the loupe's picture: the same wall, the zone filling W×H, every place shown, names on (denser LOD), compact marks
function loupeView(look, W, H, extra) {
  const S = ZONE.w / 100, d = S / (2 * Math.tan(32 * Math.PI / 180));
  const sc = Object.assign({ d, cx: ZONE.cx, fy: ZONE.cy, cyFrac: .5, size: 'LP', all: 1, chrome: false, l3S: 9 }, extra || {});
  const o = M.screen(sc, look, { W, H });
  return o;
}
function inZone(p) { return Math.abs(p.x - ZONE.cx) <= ZONE.w / 2 && Math.abs(p.y - ZONE.cy) <= ZONE.h / 2; }
const zonePlaces = () => M.PLACES.filter(inZone).sort((a, b) => a.lvl - b.lvl || b.prio - a.prio);
function rowOf(p, o) { o = o || {}; return `<div class="lr ${o.on ? 'on' : ''}"><span class="sw">${window.MARK4(p, { d: 26, lvl: Math.min(p.lvl, 2), a: o.on ? 'sel' : '' })}</span><span class="tx">${p.name}<small>${KIND[p.cat]}</small></span>${ico('chev')}</div>`; }

// ---- D16 V2: square loupe floating above the finger ----
function loupeFloat(o, look, opt) {
  opt = opt || {};
  const z = zoneBox(o), W = opt.W || 300, H = Math.round(W * ZONE.h / ZONE.w), x = Math.max(12, Math.min(o.f.W - W - 12, z.x + z.w / 2 - W / 2)), y = opt.y != null ? opt.y : z.y - H - 26;
  const v = loupeView(look, W, H);
  const box = document.createElement('div'); box.className = 'sqloupe g'; box.style.cssText = `left:${x}px;top:${y}px;width:${W}px;height:${H}px`;
  box.appendChild(v.scr); o.scr.appendChild(box);
  box.insertAdjacentHTML('beforeend', `<span class="lx">${ico('x')}</span>`);
  M.place(v);
  if (opt.tail !== false) o.scr.insertAdjacentHTML('beforeend', `<div class="lstem" style="left:${z.x + z.w / 2}px;top:${y + H}px;height:${z.y - y - H}px"></div>`);
  return v;
}
// ---- D16 V3 (recommended): the zoom panel, a kit sheet: the loupe's photo, then the places in it ----
function zoomPanel(o, look, opt) {
  opt = opt || {}; noNav(o);
  const W = o.f.W - 24, H = Math.round(W * ZONE.h / ZONE.w), top = opt.top || (o.f.H - (opt.full ? 700 : 404));
  const ps = zonePlaces();
  const sh = M.el(`<div class="sheet2 zp" style="top:${top}px"><div class="grab"></div><div class="hd"><h3>Closer look</h3><span class="cnt">${ps.length} places</span><span class="xdisc">${ico('x')}</span></div><div class="zphoto" style="width:${W}px;height:${H}px"></div><div class="zcap">Tap a place in the picture</div>${(opt.full ? ps : ps.slice(0, 2)).map(p => rowOf(p, { on: opt.sel === p.id })).join('')}</div>`);
  o.scr.appendChild(sh);
  const v = loupeView(look, W, H, opt.sel ? { states: { [opt.sel]: { a: 'sel' } } } : {});
  sh.querySelector('.zphoto').appendChild(v.scr); M.place(v);
  if (opt.tapIn) { const c = at(v, opt.tapIn), r = sh.querySelector('.zphoto').getBoundingClientRect(), q = o.scr.getBoundingClientRect(); finger(o, r.left - q.left + c.x + 20, r.top - q.top + c.y - 16); }
  return v;
}
// ---- D16 V4: the loupe stays on the wall, the list in a sheet ----
function placesHere(o, look, top) {
  noNav(o);
  const ps = zonePlaces();
  o.scr.insertAdjacentHTML('beforeend', `<div class="sheet2" style="top:${top}px"><div class="grab"></div><div class="hd"><h3>Places here</h3><span class="cnt">${ps.length}</span><span class="xdisc">${ico('x')}</span></div>${ps.map(p => rowOf(p)).join('')}</div>`);
}

// ---- the Map key, reworked: 1 · kind of place (colour + symbol) · 2 · state (the line) · the app's own marks ----
const SE = () => P('se_de_lisboa');
const STATE_ROWS = [
  ['standing', 'Standing', 'a full line round it'],
  ['damaged', 'Damaged', 'long dashes'],
  ['ruin', 'A ruin', 'medium dashes'],
  ['lost', 'Gone', 'short dashes, faded · the year it went'],
  ['building', 'Being built or repaired', 'no line · a crane'],
  ['future', 'Still to come', 'faded · a clock · the year it is built'],
  ['nodate', 'Not known', 'a thin wavy line · a ?']
];
const TAGS = { lost: '−1755', future: '1790', building: '1147–' };
function anatomy() {
  const p = SE();
  const big = window.MARK4(p, { d: 58, lvl: 1, t: 'damaged' });
  return `<div class="anat"><div class="am">${big}</div><div class="al"><div><b class="n1">1</b><span><b>Colour + symbol</b> = what kind of place</span></div><div><b class="n2">2</b><span><b>The line round it</b> = how it stands, in the year you see</span></div><div class="dim">A sign in the corner adds a detail: ? · crane · clock</div></div></div>`;
}
function kindsGrid() {
  return `<div class="kgrid">${Object.keys(CATS).map(k => { const p = Object.assign({}, K.catP(k)); return `<div class="kc"><span class="sw">${window.MARK4(p, { d: 30, lvl: 1 })}</span><span class="tx">${KIND[k]}<small><i class="cdot" style="background:${CATS[k].tok}"></i>${COL[k][0]}</small></span></div>`; }).join('')}</div>`;
}
function statesList() {
  const p = SE();
  return STATE_ROWS.map(([t, n, s]) => `<div class="lr"><span class="sw">${window.MARK4(p, { d: 30, lvl: 1, t, year: ' ' })}</span><span class="tx">${n}${TAGS[t] ? ` <span class="tg2 ${t === 'future' ? 'plan' : ''}">${TAGS[t]}</span>` : ''}<small>${s}</small></span></div>`).join('');
}
function appMarks() {
  const c = P('castelo_de_sao_jorge'), m = a => `<span class="sw">${window.MARK4(c, { d: 26, lvl: 1, a })}</span>`;
  return `<div class="amk"><span>${m('sel')}Chosen<small>filled</small></span><span>${m('hit')}Gold<small>the app shows it to you</small></span><span>${m('off')}Faded<small>outside your filter</small></span></div>`;
}
function mapKey(sc, f, variant) {
  const ph = f.W < 600;
  const head = `<div class="grab"></div><div class="hd">${sc.legendBack ? `<span class="xdisc">${ico('back')}</span>` : ''}<h3>Map key</h3><span class="xdisc">${ico('x')}</span></div>`;
  const s1 = `<div class="sec2"><b class="n1">1</b>Kind of place<span>· colour + symbol</span></div>${kindsGrid()}<div class="rulel">The colour only says the kind. It never changes with the state.</div>`;
  const s2 = `<div class="sec2"><b class="n2">2</b>State of the place<span>· the line round it</span></div>${statesList()}<div class="rulel">Not built yet in that year → not shown.</div>`;
  const s3 = `<div class="sec">Also on the wall</div>${appMarks()}`;
  let body;
  if (variant === 'tabs') body = `<div class="seg"><span class="${sc.tab === 2 ? '' : 'on'}">1 · Kind of place</span><span class="${sc.tab === 2 ? 'on' : ''}">2 · State</span></div>${sc.tab === 2 ? s2.replace(/<div class="sec2">.*?<\/div>/, '') : s1.replace(/<div class="sec2">.*?<\/div>/, '')}${s3}`;
  else body = (sc.legendFrom === 'state' ? s2 + s1 : anatomy() + s1 + s2) + s3;
  if (!ph) return `<div class="sheet2 side mk5" style="width:560px">${head}<div style="overflow:hidden">${anatomy()}<div class="cols"><div>${s1}${s3}</div><div>${s2}</div></div></div></div>`;
  return `<div class="sheet2 mk5" style="top:${sc.legendTop || 60}px">${head}${body}</div>`;
}
window.MK5 = { noNav, at, tapRing, finger, frameOn, zoneBox, loupeView, loupeFloat, zoomPanel, placesHere, zonePlaces, mapKey, anatomy, kindsGrid, statesList, COL, KIND, ZONE };
})();
