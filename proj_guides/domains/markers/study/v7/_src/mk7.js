// Markers v7 mockups over v2 (mk2) + v4 marks (mk4) + v5 Closer look (mk5) + v6 rows (mk6):
// the On tap piece as decided (TsPlaceFloat Panel, ot5 Premium: picture behind, title in front, round buttons below),
// the same piece indented inside the opened Closer look row, and the Map key with «Place category» / «Place state».
(function () {
const M = window.MK2, X = window.MK5, Y = window.MK6, { ico, P, CATS } = M;
const KIND = X.KIND, STATE = Y.STATE;
const BLURB = { se_de_lisboa: 'The city\u2019s oldest church, begun in 1147 over the old mosque.', casa_das_carnes: 'The meat market by the river, lost in the 1755 earthquake.', castelo_de_sao_jorge: 'The Moorish castle on the hill above the city.', limoeiro: 'A royal palace, later the city\u2019s prison.' };
// the kit's On tap piece, Panel form
function otPanel(id, o) {
  o = o || {}; const p = P(id), t = o.t || 'standing';
  const b = (n, l, g) => `<span class="${g ? 'g' : ''}"><i>${ico(n)}</i>${l}</span>`;
  return `<div class="otp7" style="${o.W ? `width:${o.W}px` : ''}"><div class="otph" data-ph="${id}"></div><div class="veil"></div><div class="otc"><small>${ico(CATS[p.cat].icon)}${KIND[p.cat]}${t !== 'standing' ? ' · ' + STATE[t] : ''}</small><b>${p.name}${o.year ? `<span class="tg2">${o.year}</span>` : ''}</b><span class="ln">${BLURB[id] || ''}</span><div class="bt">${b('star', 'Guide', 1)}${b('info', 'About')}${b('scan', 'Media')}${b('flag', 'Save')}</div></div></div>`;
}
// a Closer look row; open = the On tap piece indented under its chevron
function row(p, o) {
  o = o || {};
  const mk = window.MARK4(p, { d: 26, lvl: Math.min(p.lvl, 2), a: o.on ? 'sel' : o.off ? 'off' : '', t: o.t, year: ' ' });
  const tail = o.card ? ico('chev') : o.open ? `<span class="rot">${ico('down')}</span>` : ico('down');
  const sub = o.open ? '' : `<small>${KIND[p.cat]}${o.t && o.t !== 'standing' ? ' · ' + STATE[o.t] : ''}${o.card ? ' · opens its card' : ''}</small>`;
  return `<div class="lr6 ${o.on ? 'on' : ''} ${o.off ? 'off' : ''}"><div class="lrh"><span class="sw">${mk}</span><span class="tx"><span>${p.name}</span>${sub}</span>${tail}</div>${o.open ? `<div class="lrb7">${otPanel(p.id, { t: o.t, year: o.year })}</div>` : ''}</div>`;
}
function closer(o, look, opt) {
  opt = opt || {}; X.noNav(o);
  const W = (opt.W || o.f.W) - 24, ph = opt.photoH || Math.round(W * X.ZONE.h / X.ZONE.w);
  const ps = X.zonePlaces(), top = opt.top != null ? opt.top : o.f.H - 404;
  const ids = opt.rows || ps.map(p => p.id), sts = opt.states || {};
  const st = Object.assign({}, sts); if (opt.open) st[opt.open] = Object.assign({}, st[opt.open], { a: 'sel' });
  const rows = ids.map(i => row(P(i), { on: i === opt.open, open: i === opt.open, t: sts[i] && sts[i].t, year: sts[i] && sts[i].y })).join('');
  const sh = M.el(`<div class="sheet2 zp" style="top:${top}px"><div class="grab"></div><div class="hd"><h3>Closer look</h3><span class="cnt">${ps.length} places</span><span class="xdisc">${ico('x')}</span></div><div class="zphoto" style="width:${W}px;height:${ph}px"></div><div class="zcap">Tap a place in the picture or in the list</div><div class="rows6">${rows}</div></div>`);
  o.scr.appendChild(sh);
  const v = X.loupeView(look, W, ph, { states: st }); sh.querySelector('.zphoto').appendChild(v.scr); M.place(v);
  Y.fillPhotos(sh, look);
  return { sh, v };
}
// the On tap on the wall: the same piece above the marker, with its line
function wallOnTap(o, look, id, W) {
  const c = X.at(o, id); W = W || 270; const x = Math.max(12, Math.min(o.f.W - W - 12, c.x - W / 2));
  const box = M.el(`<div class="otw7" style="left:${x}px;width:${W}px">${otPanel(id, { W })}</div>`); o.scr.appendChild(box);
  const h = box.getBoundingClientRect().height, y = c.y - 40 - h; box.style.top = y + 'px';
  o.scr.insertAdjacentHTML('beforeend', `<div class="otline" style="left:${c.x}px;top:${y + h}px;height:${c.y - 16 - y - h}px"></div>`);
  Y.fillPhotos(box, look);
}
function step(o, txt, top) { o.scr.insertAdjacentHTML('beforeend', `<div class="step7" style="${top != null ? `top:${top}px` : 'bottom:14px'}">${txt}</div>`); }

// ---- Map key v7: the two names the visitor keeps, and what each colour says ----
const SE = () => P('se_de_lisboa');
function remember() {
  const big = window.MARK4(SE(), { d: 58, lvl: 1, t: 'damaged' });
  return `<div class="rem"><h4>Two things to remember</h4><div class="remr"><div class="am" style="position:relative;width:78px;height:72px;flex:none">${big}</div><div class="al"><div><b class="n1">1</b><span><b>Place category</b> = the colour and the symbol</span></div><div><b class="n2">2</b><span><b>Place state</b> = the line round it, in the year you see</span></div><div class="dim">A sign in the corner adds a detail: ? · crane · clock</div></div></div></div>`;
}
function kinds() {
  return `<div class="kgrid">${Object.keys(CATS).map(k => { const p = window.MK4.catP(k); return `<div class="kc"><span class="sw">${window.MARK4(p, { d: 30, lvl: 1 })}</span><span class="tx">${KIND[k]}<small><i class="cdot" style="background:${CATS[k].tok}"></i><b>${X.COL[k][0]}</b></small></span></div>`; }).join('')}</div>`;
}
function appMarks() {
  const c = P('castelo_de_sao_jorge'), m = a => `<span class="sw">${window.MARK4(c, { d: 26, lvl: 1, a })}</span>`;
  return `<div class="amk"><span>${m('sel')}Filled<small>the place you chose</small></span><span>${m('hit')}Gold ring<small>the app shows it to you</small></span><span>${m('off')}Faded<small>outside your filter</small></span></div>`;
}
function mapKey(opt) {
  opt = opt || {};
  const head = `<div class="grab"></div><div class="hd">${opt.back ? `<span class="xdisc">${ico('back')}</span>` : ''}<h3>Map key</h3><span class="xdisc">${ico('x')}</span></div>`;
  const s1 = `<div class="sec2"><b class="n1">1</b>Place category<span>· colour + symbol</span></div>${kinds()}<div class="rulel">Each colour is one category. <b>It never changes with the state or the year.</b></div>`;
  const s2 = `<div class="sec2"><b class="n2">2</b>Place state<span>· the line round it</span></div>${X.statesList()}<div class="rulel">The line takes the category\u2019s colour: <b>only its pattern tells the state.</b> Not built yet in that year → not shown.</div>`;
  const s3 = `<div class="sec">Also on the wall · the app, not the place</div>${appMarks()}`;
  const body = opt.from === 'state' ? s2 + s1 + s3 : remember() + s1 + s2 + s3;
  return `<div class="sheet2 mk5 mk7" style="top:${opt.top != null ? opt.top : 60}px">${head}${body}</div>`;
}
window.MK7 = { otPanel, row, closer, wallOnTap, step, mapKey };
})();
