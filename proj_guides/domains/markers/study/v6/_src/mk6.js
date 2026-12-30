// Markers v6 mockups over v2 (mk2) + v4 marks (mk4) + v5 Closer look (mk5):
// the Closer look tap flow (a place tapped inside the sheet: B opens it in the sheet, A closes the sheet for the wall's On tap,
// C stacks On tap over the sheet), its cases, and D18 (the mark's two homes: the world container on the wall, the kit mark on screen).
(function () {
const M = window.MK2, X = window.MK5, { ico, P } = M;
const KIND = X.KIND;
const STATE = { standing: 'Standing', damaged: 'Damaged', ruin: 'A ruin', lost: 'Gone', building: 'Being built', future: 'Still to come', nodate: 'Not known' };
const BLURB = { se_de_lisboa: 'The city\u2019s oldest church, begun in 1147 over the old mosque.', casa_das_carnes: 'The meat market by the river, lost in the 1755 earthquake.', castelo_de_sao_jorge: 'The Moorish castle on the hill above the city.', limoeiro: 'A royal palace, later the city\u2019s prison.' };
// the On tap content (kit part TsPlaceFloat, Panel form: photo + eyebrow + name + line + Guide · About · Media · Save), drawn inline
function placePhoto(look, id, W, H) {
  const p = P(id); const S = W > 200 ? 0.7 : 0.22, d = S / (2 * Math.tan(32 * Math.PI / 180));
  const o = M.screen({ d, cx: p.x, fy: p.y, cyFrac: .5, size: 'LP', all: 1, chrome: false, noNames: 1, states: Object.fromEntries(M.PLACES.map(q => [q.id, { t: 'notyet' }])) }, look, { W, H });
  return o;
}
function onTapBody(look, id, o) {
  o = o || {};
  const p = P(id), t = o.t || 'standing';
  return `<div class="otin"><div class="otph" data-ph="${id}"></div><div class="otx">${o.inline ? '' : `<small>${KIND[p.cat]} · ${STATE[t]}${o.year ? ' · ' + o.year : ''}</small><b>${p.name}</b>`}<span>${BLURB[id] || ''}</span></div></div>`
    + `<div class="otb"><span class="cta">${ico('star')}Guide</span><span>${ico('info')}About</span><span>${ico('scan')}Media</span><span>${ico('flag')}Save</span></div>`;
}
function fillPhotos(root, look) {
  root.querySelectorAll('.otph').forEach(ph => { const r = ph.getBoundingClientRect(); const v = placePhoto(look, ph.dataset.ph, Math.round(r.width), Math.round(r.height)); ph.appendChild(v.scr); M.place(v); });
}
// a row of the Closer look list; open = the On tap content inside it (B)
function row(p, o) {
  o = o || {};
  const mk = window.MARK4(p, { d: 26, lvl: Math.min(p.lvl, 2), a: o.on ? 'sel' : o.off ? 'off' : '', t: o.t, year: ' ' });
  const tail = o.card ? ico('chev') : o.open ? `<span class="rot">${ico('down')}</span>` : ico('down');
  return `<div class="lr6 ${o.on ? 'on' : ''} ${o.off ? 'off' : ''}"><div class="lrh"><span class="sw">${mk}</span><span class="tx"><span>${p.name}${o.year ? ` <span class="tg2">${o.year}</span>` : ''}</span><small>${KIND[p.cat]}${o.t && o.t !== 'standing' ? ' · ' + STATE[o.t] : ''}${o.card ? ' · opens its card' : ''}</small></span>${tail}</div>${o.open ? `<div class="lrb">${onTapBody(o.look, p.id, { t: o.t, year: o.year, inline: 1 })}</div>` : ''}</div>`;
}
// the Closer look sheet, v6: photo + list; opt.open = id opened inside (B); opt.rows = ids; opt.top; opt.off = ids outside the filter
function closer(o, look, opt) {
  opt = opt || {}; X.noNav(o);
  const W = (opt.W || o.f.W) - 24, ph = opt.photoH || Math.round(W * X.ZONE.h / X.ZONE.w);
  const ps = X.zonePlaces(), top = opt.top != null ? opt.top : o.f.H - 404;
  const ids = opt.rows || ps.map(p => p.id);
  const st = Object.assign({}, opt.states || {}); if (opt.open || opt.sel) st[opt.open || opt.sel] = Object.assign({}, st[opt.open || opt.sel], { a: 'sel' });
  (opt.off || []).forEach(i => { st[i] = Object.assign({}, st[i], { a: 'off' }); });
  const inside = ids.filter(i => !(opt.off || []).includes(i)), outside = ids.filter(i => (opt.off || []).includes(i));
  const rows = inside.map(i => row(P(i), { on: i === (opt.open || opt.sel), open: i === opt.open, look, t: (opt.states || {})[i] && opt.states[i].t, year: (opt.states || {})[i] && opt.states[i].y, card: (opt.card || []).includes(i) })).join('')
    + (outside.length ? `<div class="sec">Outside your filter · ${outside.length}</div>` + outside.map(i => row(P(i), { off: 1, look })).join('') : '');
  const side = opt.side ? `side zp" style="width:${opt.W}px` : `zp" style="top:${top}px`;
  const sh = M.el(`<div class="sheet2 ${side}">${opt.side ? '' : '<div class="grab"></div>'}<div class="hd">${opt.back ? `<span class="xdisc">${ico('back')}</span>` : ''}<h3>Closer look</h3><span class="cnt">${ps.length} places</span><span class="xdisc">${ico('x')}</span></div>${opt.noPhoto ? '' : `<div class="zphoto" style="width:${W}px;height:${ph}px"></div><div class="zcap">${opt.cap || 'Tap a place in the picture or in the list'}</div>`}<div class="rows6" style="${opt.scroll ? `margin-top:-${opt.scroll}px` : ''}">${rows}</div></div>`);
  o.scr.appendChild(sh);
  let v = null;
  if (!opt.noPhoto) { v = X.loupeView(look, W, ph, Object.assign({ states: st }, opt.hits ? { hits: 1 } : {})); sh.querySelector('.zphoto').appendChild(v.scr); M.place(v); }
  fillPhotos(sh, look);
  return { sh, v };
}
function fingerIn(o, c, id) { const r = c.sh.querySelector('.zphoto').getBoundingClientRect(), q = o.scr.getBoundingClientRect(), a = X.at(c.v, id); X.finger(o, r.left - q.left + a.x + 18, r.top - q.top + a.y + 18); }
// the wall's own On tap (world), a balloon by the marker with its line (A)
function wallOnTap(o, look, id, dy) {
  const c = X.at(o, id), w = 300, x = Math.max(12, Math.min(o.f.W - w - 12, c.x - w / 2)), y = c.y + (dy || 60);
  o.scr.insertAdjacentHTML('beforeend', `<div class="otline" style="left:${c.x}px;top:${c.y + 12}px;height:${y - c.y - 12}px"></div><div class="otw g" style="left:${x}px;top:${y}px;width:${w}px">${onTapBody(look, id)}</div>`);
  fillPhotos(o.scr, look);
}
// a card page stand-in (detail card domain): only its header and the path back
function cardPage(o, look, id) {
  X.noNav(o); const p = P(id);
  o.scr.insertAdjacentHTML('beforeend', `<div class="sheet2 cardpg" style="top:70px"><div class="hd"><span class="xdisc">${ico('back')}</span><span class="crumb">Closer look</span><span style="flex:1"></span><span class="xdisc">${ico('x')}</span></div><div class="otph big" data-ph="${id}"></div><div class="cph"><small>${KIND[p.cat]} · Standing</small><h3>${p.name}</h3><span>${BLURB[id] || ''}</span><div class="cblk">the card (detail-card domain): blocks, media, timeline…</div></div></div>`);
  fillPhotos(o.scr, look);
}

// ---- D18: the two homes of the mark ----
function worldTree() {
  const r = (t, s, k) => `<div class="tr ${k || ''}"><b>${t}</b><span>${s}</span></div>`;
  return `<div class="d18w"><h4>Na parede · o contentor que já existe</h4>
  <div class="trw">
  ${r('PlaceWorldGroup (lugar)', 'camada Markers 5 cm à frente · ordem pelo WorldStackRule · estados do lugar', 'k0')}
  ${r('└ POI_Marker (raiz, Canvas uGUI no mundo)', 'MarkerBillboard = virar: wall_fixed · yaw_only · always_facing_camera (+ por nível) · τ 0,12 s', 'k1 ok')}
  ${r('&nbsp;&nbsp;&nbsp;escala da raiz', 'só o Reveal (0→1) e o LOD Shrink & Fade', 'k1')}
  ${r('&nbsp;&nbsp;&nbsp;tamanho', 'FALTA: cm do nível ÷ 100 m, fixo no mundo; o teto/chão no ecrã (WorldSizeRule.PxForCm) não é chamado', 'k1 miss')}
  ${r('&nbsp;&nbsp;├ Symbol · Ring · Badge', 'face + símbolo · linha (MarkerRingView, PNG) · selo (canto, 0,36)', 'k2')}
  ${r('&nbsp;&nbsp;└ Label', 'MarkerChildOrientation: «para cima» próprio (inherit · world_up · screen_up)', 'k2 ok')}
  </div>
  <div class="d18n">Mundo só: Transform, Camera.main, Canvas em metros. <b>Não desenha no ecrã.</b></div></div>`;
}
function screenUses(look) {
  const se = P('se_de_lisboa'), ca = P('casa_das_carnes'), cs = P('castelo_de_sao_jorge');
  const m = (p, o) => `<span class="sw6">${window.MARK4(p, Object.assign({ d: 30, lvl: 1 }, o))}</span>`;
  return `<div class="d18s"><h4>No ecrã · a marca do kit (D18)</h4>
  <div class="u"><span class="ul">Map key</span><div class="lr">${m(se, { t: 'damaged' })}<span class="tx">Damaged<small>long dashes</small></span></div></div>
  <div class="u"><span class="ul">Closer look</span><div class="lr">${m(ca, { lvl: 2, d: 26, t: 'lost', year: ' ' })}<span class="tx"><span>Meat Market <span class="tg2">−1755</span></span><small>Trade &amp; markets · Gone</small></span></div></div>
  <div class="u"><span class="ul">Filtro (chip)</span><div class="chips6"><span class="kchip6 on">${m(se, { d: 22 })}Churches</span><span class="kchip6">${m(cs, { d: 22 })}Castles</span></div></div>
  <div class="u"><span class="ul">Cartão (título)</span><div class="lr">${m(se, { d: 36 })}<span class="tx" style="font:600 18px Fraunces">Lisbon Cathedral<small style="font:400 12.5px Atk">Churches &amp; convents · Standing</small></span></div></div>
  <div class="u"><span class="ul">Página de média (já existe)</span><div class="lr"><span class="tpm">3</span><span class="tx">TsPointMarker numerado<small>o mesmo disco, com número em vez do símbolo</small></span></div></div>
  <div class="d18n">Uma peça: <b>TsPointMarker</b> (disco na cor, escolhido, brilho) ganha o símbolo e a linha do <b>TsRingMark</b> (RingMarkRule, os 5 traços). Conteúdo só: lugar, número ou símbolo, estado. Sem argumentos de aspeto.</div></div>`;
}
window.MK6 = { closer, row, onTapBody, fillPhotos, fingerIn, wallOnTap, cardPage, worldTree, screenUses, STATE };
})();
