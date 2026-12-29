// LOD study mockups: the recommended placement rule (study.md §3) on the real Panorama wall.
// Look = kit.css (copied from the markers study, = the kit tokens of valores.md + the dc-12 marker shapes). Only the LOD logic is new here.
(function () {
const I = {
  crown: 'M4 17h16M5 17l-1-9 5 4 3-6 3 6 5-4-1 9', church: 'M12 2.5v4M10 4.5h4M7 21v-9l5-4.5 5 4.5v9M5 21h14M10.5 21v-4a1.5 1.5 0 013 0v4',
  tower: 'M6 21V9h12v12M6 9V5h2v2h2V5h4v2h2V5h2v4M10 21v-4a2 2 0 014 0v4M4 21h16', house: 'M4 11l8-6 8 6M6 10v10h12V10M10 20v-5h4v5',
  scales: 'M12 4v16M6 7h12M6 7l-3 6h6zM18 7l-3 6h6zM8 20h8', fountain: 'M12 4v6M8.5 7c0-3 7-3 7 0M5 14h14l-2 6H7zM8 10h8v4H8',
  tree: 'M12 3a6 6 0 016 6c0 3-3 5-6 5s-6-2-6-5a6 6 0 016-6zM12 14v7M9 21h6', chev: 'M9.5 6.5l5.5 5.5-5.5 5.5', down: 'M6 9l6 6 6-6',
  search: 'M10.5 4a6.5 6.5 0 110 13 6.5 6.5 0 010-13zM15.5 15.5L20 20', mic: 'M12 3a3 3 0 013 3v5a3 3 0 01-6 0V6a3 3 0 013-3zM6 11a6 6 0 0012 0M12 17v4',
  sliders: 'M4 7h9M17 7h3M15 5v4M4 17h3M11 17h9M9 15v4', gear: 'M12 9a3 3 0 110 6 3 3 0 010-6zM12 2.5v3M12 18.5v3M2.5 12h3M18.5 12h3M5.3 5.3l2.1 2.1M16.6 16.6l2.1 2.1M5.3 18.7l2.1-2.1M16.6 7.4l2.1-2.1',
  scan: 'M4 8V5a1 1 0 011-1h3M16 4h3a1 1 0 011 1v3M20 16v3a1 1 0 01-1 1h-3M8 20H5a1 1 0 01-1-1v-3M9 9h6v6H9z', menu: 'M5 7h14M5 12h14M5 17h14',
  star: 'M12 3l2.2 6.3L20.5 12l-6.3 2.2L12 20.5l-2.2-6.3L3.5 12l6.3-2.7z', you: 'M12 4a4 4 0 110 8 4 4 0 010-8zM5 21c0-4 3-6 7-6s7 2 7 6',
  x: 'M7 7l10 10M17 7L7 17', pin: 'M12 21s-6-5.5-6-10a6 6 0 0112 0c0 4.5-6 10-6 10zM12 8.5a2.5 2.5 0 110 5 2.5 2.5 0 010-5z',
  book: 'M5 4h9a3 3 0 013 3v13H8a3 3 0 01-3-3zM5 17a3 3 0 013-3h9', img: 'M4 5h16v14H4zM4 15l5-5 4 4 3-3 4 4', play: 'M8 5l11 7-11 7z'
};
const ico = (n) => `<svg class="ico" viewBox="0 0 24 24"><path d="${I[n]}"/></svg>`;
const CATS = {
  royal_government: { dot: '#FFC786', tok: '#8F672E', icon: 'crown', ql: '#D6E6FF', qd: '#2E5FA8' },
  religious: { dot: '#CB80FF', tok: '#7760B6', icon: 'church', ql: '#CFEFDC', qd: '#1F7A4F' },
  military: { dot: '#E07B7B', tok: '#B25143', icon: 'tower', ql: '#FFE0D2', qd: '#9A3B32' },
  residential: { dot: '#FF9FFC', tok: '#A85084', icon: 'house', ql: '#FBD7F1', qd: '#8E3F78' },
  economic: { dot: '#C08A6A', tok: '#6A742D', icon: 'scales', ql: '#F4E9C8', qd: '#6E5A22' },
  infrastructure: { dot: '#9DDEFF', tok: '#3071B5', icon: 'fountain', ql: '#D5ECFF', qd: '#285E9C' },
  squares_landscape: { dot: '#78C878', tok: '#2F7B5D', icon: 'tree', ql: '#DDF1C9', qd: '#3F7A2A' }
};
// The wall name = place.short_name (the field exists, empty on all 36 places today); these are mockup drafts for the data round
const SHORT = {
  castelo_de_sao_jorge: 'Castelo de S. Jorge', se_de_lisboa: 'Sé de Lisboa', sao_vicente_de_fora: 'São Vicente de Fora', conceicao_velha: 'Conceição Velha',
  alfandega_das_sete_casas: 'Alfândega', forte_de_sao_joao: 'Forte de S. João', casa_das_carnes: 'Casa das Carnes', limoeiro: 'Limoeiro',
  convento_de_santa_monica: 'Santa Mónica', terreiro_do_trigo: 'Terreiro do Trigo', chafariz_de_apolo: 'Chafariz de Apolo', tribunal_da_vedoria: 'Vedoria',
  palacio_almada_carvalhais: 'Almada-Carvalhais', noviciado_da_cotovia: 'Cotovia', baluarte_da_porta_do_po: 'Porta do Pó',
  casas_de_salvador_correia_de_sa: 'Casas Correia de Sá', armazens_da_companhia_geral_do_comercio: 'Armazéns', palacio_dos_sousa_calhariz: 'Sousa Calhariz',
  mosteiro_de_sao_bento_da_saude: 'São Bento', palacio_dos_duques_de_aveiro: 'Duques de Aveiro', convento_da_esperanca: 'Esperança'
};
// 5 old levels -> 3 levels (look) + importance (order inside a level): old 3/4/5 -> level 3 high/normal/low (study §3.2)
const MAP = { 1: [1, 1], 2: [2, 1], 3: [3, 0], 4: [3, 1], 5: [3, 2] };
const LVL = ['', 'Hub', 'Landmark', 'Detail'];
const PLACES = Object.entries(window.PLACES).map(([id, r], i) => ({ id, full: r.name, name: (window.FULLNAMES ? r.name : SHORT[id] || r.name), x: r.x, y: r.y, lvl: MAP[r.old][0], imp: MAP[r.old][1], cat: r.cat }))
  .sort((a, b) => a.x - b.x); // the stable last key = wall.json place_order (west -> east)
PLACES.forEach((p, i) => p.order = i);
const LOOKS = [['pl', 'Premium claro'], ['pd', 'Premium escuro'], ['ql', 'Playful claro'], ['qd', 'Playful escuro']];
const FMT = { phone: { W: 390, H: 844, name: 'telemóvel 390×844' }, tablet: { W: 1180, H: 820, name: 'tablet 1180×820' } };
const WALL = { far: ['wall_far.jpg', 1000, 1391.5], mid: ['wall_mid.jpg', 1700, 500], near: ['wall_near.jpg', 1880, 220] };
const NEVER = ['sel', 'hit'];
const R = (x, y, w, h) => ({ x, y, w, h });
const hit = (a, b, g) => a.x < b.x + b.w + g && b.x < a.x + a.w + g && a.y < b.y + b.h + g && b.y < a.y + a.h + g;
const el = (h) => { const t = document.createElement('div'); t.innerHTML = h.trim(); return t.firstChild; };
const cv = (p, lk) => { const c = CATS[p.cat]; return `--cat:${c.tok};--cattok:${c.tok};--catdot:${c.dot};--qface:${lk === 'qd' ? c.qd : c.ql};--qink:${lk === 'qd' ? '#fff8ec' : 'rgb(27,20,70)'}`; };

// The rule's defaults (study §3): presence by the wall width seen S, a 4 pt gap, the cap per screen class, names
const RULE = { shows: { 1: Infinity, 2: Infinity, 3: 2.5 }, detailNames: 1.5, gap: 4, cap: { phone: 12, tablet: 20 }, tap: 44 };

function chrome(sc, f, A) {
  const ph = f.W < 600, top = ph ? 50 : 22, sx = ph ? 16 : 24, d2 = f.W - sx - 48, d1 = d2 - 56, sw = ph ? d1 - 8 - sx : 420;
  const nw = ph ? f.W - 40 : 440, nx = (f.W - nw) / 2, ny = f.H - (ph ? 22 : 20) - 64;
  A.push(R(0, 0, f.W, top + 56));
  let h = `<div class="search g" style="left:${sx}px;top:${top}px;width:${sw}px">${ico('search')}<span class="ph">Search or ask</span>${ico('mic')}${ico('sliders')}</div>` +
    `<div class="disc g" style="left:${d1}px;top:${top}px">${ico('gear')}</div><div class="disc g" style="left:${d2}px;top:${top}px">${ico('scan')}<i class="dotlive"></i></div>`;
  if (!sc.sheet) { h += `<div class="nav g" style="left:${nx}px;top:${ny}px;width:${nw}px"><div class="it">${ico('menu')}Explore</div><div class="it"><div class="cta">${ico('star')}</div>Guide</div><div class="it">${ico('you')}You</div></div>`; A.push(R(nx - 6, ny - 30, nw + 12, f.H - ny + 30)); }
  return { h, navTop: ny };
}

function markHtml(p, st, lk, form, named) {
  const cls = `pm l${form} ${st ? 'st-' + st : ''}`, v = cv(p, lk);
  if (form === 1) return `<div class="${cls}" style="${v}"><div class="medal">${ico(CATS[p.cat].icon)}</div>${named ? `<div class="plate">${p.name}</div>` : ''}</div>`;
  if (form === 2) return `<div class="${cls}" style="${v}"><div class="wchip g"><span class="cd"></span>${p.name}<span class="chev">${ico('chev')}</span><i class="foot"></i></div></div>`;
  return `<div class="${cls}" style="${v}"><div class="dot"></div>${named ? `<div class="dotname g">${p.name}</div>` : ''}</div>`;
}

// The one placement pass (LodPlaceRule): who shows, in which form, with or without a name, and the «+N»
function place(o, lk) {
  const { scr, sc, f, k, x0, top, A } = o, world = scr.querySelector('.world'), sr = scr.getBoundingClientRect();
  const rel = (e) => { const r = e.getBoundingClientRect(); return R(r.left - sr.left, r.top - sr.top, r.width, r.height); };
  const fmt = f.W < 600 ? 'phone' : 'tablet', cap = RULE.cap[fmt];
  const inView = PLACES.map(p => ({ p, sx: (p.x - x0) * k, sy: top + p.y * k, st: (sc.states || {})[p.id] || '' }))
    .filter(c => c.sx > 0 && c.sx < f.W && c.sy > 0 && c.sy < f.H);
  const under = (c) => (sc.panel && hit(R(c.sx - 1, c.sy - 1, 2, 2), sc.panel, 0));
  const never = (c) => NEVER.includes(c.st);
  const cand = inView.filter(c => never(c) || (!under(c) && sc.S <= RULE.shows[c.p.lvl]));
  cand.sort((a, b) => (never(b) - never(a)) || (a.p.lvl - b.p.lvl) || (a.p.imp - b.p.imp) || (a.p.order - b.p.order));
  const placed = [], shown = [];
  const fits = (b) => b.x >= 2 && b.x + b.w <= f.W - 2 && !A.some(a => hit(b, a, 0)) && !placed.some(q => hit(b, q, RULE.gap));
  // the collision box = the drawn mark, at least 24 pt (WCAG 2.5.8 spacing); the 44 pt touch goes to the nearest centre, it does not collide
  const tapBox = (b) => R(Math.min(b.x, b.x + b.w / 2 - 12), Math.min(b.y, b.y + b.h / 2 - 12), Math.max(24, b.w), Math.max(24, b.h));
  for (const c of cand) {
    if (shown.length >= cap && !never(c)) continue;
    const forms = c.p.lvl === 2 ? [2, 3] : [c.p.lvl]; // a Landmark whose chip finds no room shows as its dot (the name drops, the place stays)
    let done = false;
    for (const form of forms) {
      const named = form === 1 || c.st === 'sel' || (form === 3 && c.p.lvl === 3 && sc.S <= RULE.detailNames);
      const e = el(markHtml(c.p, c.st, lk, form, false)); world.appendChild(e);
      e.style.left = c.sx + 'px'; e.style.top = c.sy + 'px';
      e.style.transform = form === 1 ? 'translate(-50%,-22px)' : 'translate(-50%,-50%)';
      const box = tapBox(rel(form === 1 ? e.querySelector('.medal') : form === 2 ? e.querySelector('.wchip') : e.querySelector('.dot')));
      if (!(fits(box) || (never(c) && box.x >= 0))) { e.remove(); continue; }
      placed.push(box); shown.push(c); done = true; c.form = form; c.e = e; c.named = named; break;
    }
  }
  // names after every mark: candidate sides, the last side first (the mockup has no last frame: the first side); no room -> the name drops
  for (const c of shown) {
    if (!c.named || c.form === 2) continue;
    const nm = el(c.form === 1 ? `<div class="plate" style="position:absolute;white-space:nowrap">${c.p.name}</div>` : `<div class="dotname g">${c.p.name}</div>`);
    c.e.appendChild(nm);
    const sides = c.form === 1 ? [['b'], ['t'], ['r'], ['l']] : [['r'], ['l']];
    let ok = false;
    for (const [s] of sides) {
      nm.style.cssText = 'position:absolute;white-space:nowrap;margin:0;transform:none;top:auto;left:auto;right:auto;bottom:auto';
      if (c.form === 1) {
        if (s === 'b') { nm.style.top = '50px'; nm.style.left = '50%'; nm.style.transform = 'translateX(-50%)'; }
        if (s === 't') { nm.style.bottom = '50px'; nm.style.left = '50%'; nm.style.transform = 'translateX(-50%)'; }
        if (s === 'r') { nm.style.left = '50px'; nm.style.top = '11px'; }
        if (s === 'l') { nm.style.right = '50px'; nm.style.top = '11px'; }
      } else { nm.style.top = '50%'; nm.style.transform = 'translateY(-50%)'; if (s === 'r') nm.style.left = '26px'; else nm.style.right = '26px'; }
      const b = rel(nm);
      if (fits(b)) { placed.push(b); ok = true; break; }
    }
    if (!ok && c.st !== 'sel') nm.remove();
  }
  const hidden = inView.filter(c => !shown.includes(c) && !under(c));
  o.hidden = hidden; o.shown = shown; o.inView = inView;
  if (sc.plus !== 'none' && hidden.length) plusN(o, hidden, lk);
}

// «+N» option A (rec.): one screen pill above the nav bar = kit TsChip, kind suggestion, with a value; it opens «Places here»
function plusN(o, hidden, lk) {
  const { scr, sc, f } = o, n = hidden.length;
  if (sc.plus === 'zone') { // option B: the count on the zone's label on the wall
    const z = el(`<div class="zone g" style="left:${f.W / 2}px;top:${o.top - 26}px">Castelo e Sé<span class="plusn">+${n}</span></div>`); scr.querySelector('.world').appendChild(z); return;
  }
  if (sc.plus === 'pie') { // option C: today's cluster disc at the hidden ones' centre
    const gx = hidden.reduce((s, c) => s + c.sx, 0) / n, gy = hidden.reduce((s, c) => s + c.sy, 0) / n;
    scr.querySelector('.world').appendChild(el(`<div class="cluster" style="left:${gx}px;top:${gy}px"><span>+${n}</span></div>`)); return;
  }
  const y = sc.sheet ? 0 : o.navTop - 52;
  if (sc.sheet) return;
  scr.querySelector('.chrome').insertAdjacentHTML('beforeend', `<div class="kchip g lodpill" style="position:absolute;left:50%;transform:translateX(-50%);top:${y}px;height:38px;padding:0 8px 0 14px">${ico('pin')}<b>+${n}</b>&nbsp;places here<span class="chev2">${ico('chev')}</span></div>`);
}

function panelHtml(sc, f) {
  const p = sc.panel;
  return `<div class="g otp" style="left:${p.x}px;top:${p.y}px;width:${p.w}px;height:${p.h}px"><div class="otp-t">Sé de Lisboa</div><div class="otp-s">Cathedral · 1147</div>` +
    `<div class="otp-b"><span>${ico('book')}About</span><span>${ico('img')}Media</span><span>${ico('play')}Stories</span></div></div>`;
}

function sheetHtml(o) {
  const { f } = o, ph = f.W < 600, h = ph ? 470 : 520, w = ph ? f.W : 430, left = ph ? 0 : f.W - 454;
  o.A.push(R(left, f.H - h, w, h));
  return { h, w, left };
}
function fillSheet(o) {
  const { f, scr } = o, s = o.sheetBox, all = o.inView.slice().sort((a, b) => (a.p.lvl - b.p.lvl) || (a.p.imp - b.p.imp) || (a.p.order - b.p.order));
  const rows = all.slice(0, f.W < 600 ? 6 : 7).map(c => `<div class="lrow" style="${cv(c.p, 'pl')}"><span class="cd"></span><span class="nm">${c.p.name}</span><span class="lv">${LVL[c.p.lvl]}</span>${ico('chev')}</div>`).join('');
  scr.querySelector('.chrome').insertAdjacentHTML('beforeend', `<div class="sheetp" style="left:${s.left}px;right:auto;width:${s.w}px;height:${s.h}px"><div class="grab"></div><div class="sh-head"><h3>Places here</h3><span class="xdisc">${ico('x')}</span></div><div class="sh-sub">${all.length} in view · ${o.shown.length} on the wall · come closer to see more</div>${rows}</div>`);
}

function screen(sc0, lk, fmt) {
  const sc = JSON.parse(JSON.stringify(sc0)), f = FMT[fmt], k = f.W / (sc.S * 100), x0 = sc.cx - sc.S * 50;
  const top = f.H * (sc.cy || 0.47) - (sc.fy == null ? 57 : sc.fy) * k, A = [];
  const [src, a, w] = WALL[sc.wall];
  const scr = el(`<div class="screen lk-${lk}" style="width:${f.W}px;height:${f.H}px"></div>`);
  scr.innerHTML = `<div class="plaster"></div><div class="band" style="left:${(a - x0) * k}px;top:${top}px;width:${w * k}px;height:${114 * k}px;background-image:url(assets/${src});background-size:100% 100%"></div><div class="world"></div>`;
  const ch = chrome(sc, f, A);
  if (sc.panelFor && sc.panelFor[fmt]) { sc.panel = sc.panelFor[fmt]; A.push(sc.panel); }
  scr.insertAdjacentHTML('beforeend', `<div class="chrome">${ch.h}${sc.panel ? panelHtml(sc, f) : ''}</div>`);
  const o = { scr, sc, f, k, x0, top, A, navTop: ch.navTop };
  if (sc.sheet) o.sheetBox = sheetHtml(o);
  return o;
}

window.LOD = { LOOKS, FMT, screen, place, fillSheet, RULE };
})();
