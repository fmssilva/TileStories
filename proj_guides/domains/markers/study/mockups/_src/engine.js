// U-MARK-STUDY mockup engine: draws one phone/tablet screen over the Panorama wall photo with the recommended
// marker (study.md §2): pt per level, states, regions. Who shows and «+N» belong to the LOD domain (29 Dez); the
// simple «the less important hides» pass below only keeps the prints clean, it is not the LOD design.
// Page-only code: no kit look is defined here, the looks are kit.css (tokens of valores.md + dc-12 shapes).
(function () {
const I = {
  crown: 'M4 17h16M5 17l-1-9 5 4 3-6 3 6 5-4-1 9',
  church: 'M12 2.5v4M10 4.5h4M7 21v-9l5-4.5 5 4.5v9M5 21h14M10.5 21v-4a1.5 1.5 0 013 0v4',
  tower: 'M6 21V9h12v12M6 9V5h2v2h2V5h4v2h2V5h2v4M10 21v-4a2 2 0 014 0v4M4 21h16',
  house: 'M4 11l8-6 8 6M6 10v10h12V10M10 20v-5h4v5',
  scales: 'M12 4v16M6 7h12M6 7l-3 6h6zM18 7l-3 6h6zM8 20h8',
  fountain: 'M12 4v6M8.5 7c0-3 7-3 7 0M5 14h14l-2 6H7zM8 10h8v4H8',
  tree: 'M12 3a6 6 0 016 6c0 3-3 5-6 5s-6-2-6-5a6 6 0 016-6zM12 14v7M9 21h6',
  chev: 'M9.5 6.5l5.5 5.5-5.5 5.5', down: 'M6 9l6 6 6-6',
  search: 'M10.5 4a6.5 6.5 0 110 13 6.5 6.5 0 010-13zM15.5 15.5L20 20', mic: 'M12 3a3 3 0 013 3v5a3 3 0 01-6 0V6a3 3 0 013-3zM6 11a6 6 0 0012 0M12 17v4',
  sliders: 'M4 7h9M17 7h3M15 5v4M4 17h3M11 17h9M9 15v4', gear: 'M12 9a3 3 0 110 6 3 3 0 010-6zM12 2.5v3M12 18.5v3M2.5 12h3M18.5 12h3M5.3 5.3l2.1 2.1M16.6 16.6l2.1 2.1M5.3 18.7l2.1-2.1M16.6 7.4l2.1-2.1',
  scan: 'M4 8V5a1 1 0 011-1h3M16 4h3a1 1 0 011 1v3M20 16v3a1 1 0 01-1 1h-3M8 20H5a1 1 0 01-1-1v-3M9 9h6v6H9z',
  menu: 'M5 7h14M5 12h14M5 17h14', star: 'M12 3l2.2 6.3L20.5 12l-6.3 2.2L12 20.5l-2.2-6.3L3.5 12l6.3-2.7z', you: 'M12 4a4 4 0 110 8 4 4 0 010-8zM5 21c0-4 3-6 7-6s7 2 7 6',
  x: 'M7 7l10 10M17 7L7 17', flag: 'M6 21V4M6 4h11l-2.5 4L17 12H6', check: 'M5 12.5l4.5 4.5L19 7.5', back: 'M15 5l-7 7 7 7', play: 'M8 5l11 7-11 7z'
};
const ico = (n, cls) => `<svg class="ico ${cls || ''}" viewBox="0 0 24 24"><path d="${I[n]}"/></svg>`;
const CATS = {
  royal_government: { dot: '#FFC786', tok: '#8F672E', icon: 'crown', ql: '#D6E6FF', qd: '#2E5FA8' },
  religious: { dot: '#CB80FF', tok: '#7760B6', icon: 'church', ql: '#CFEFDC', qd: '#1F7A4F' },
  military: { dot: '#E07B7B', tok: '#B25143', icon: 'tower', ql: '#FFE0D2', qd: '#9A3B32' },
  residential: { dot: '#FF9FFC', tok: '#A85084', icon: 'house', ql: '#FBD7F1', qd: '#8E3F78' },
  economic: { dot: '#C08A6A', tok: '#6A742D', icon: 'scales', ql: '#F4E9C8', qd: '#6E5A22' },
  infrastructure: { dot: '#9DDEFF', tok: '#3071B5', icon: 'fountain', ql: '#D5ECFF', qd: '#285E9C' },
  squares_landscape: { dot: '#78C878', tok: '#2F7B5D', icon: 'tree', ql: '#DDF1C9', qd: '#3F7A2A' }
};
const NAMES = { castelo_de_sao_jorge: "St George's Castle", se_de_lisboa: 'Lisbon Cathedral', sao_vicente_de_fora: 'São Vicente de Fora', conceicao_velha: 'Conceição Velha', alfandega_das_sete_casas: 'Customs House', forte_de_sao_joao: 'São João Fort', casa_das_carnes: 'Meat Market', limoeiro: 'Limoeiro Prison', convento_de_santa_monica: 'Santa Mónica', terreiro_do_trigo: 'Wheat Square', chafariz_de_apolo: 'Apollo Fountain', tribunal_da_vedoria: 'Vedoria Court' };
const OLD = { level_1: [1, 9], level_2: [2, 5], level_3: [3, 2], level_4: [3, 1], level_5: [3, 0] }; // 5 levels → 3 + place.priority
const PLACES = Object.entries(window.PLACES_RAW).map(([id, r]) => {
  const xs = r.reg.map(k => k[0]), ys = r.reg.map(k => k[1]);
  return { id, name: NAMES[id], x: r.x, y: r.y, lvl: OLD[r.lvl][0], prio: OLD[r.lvl][1], cat: r.cat, box: [Math.min(...xs), Math.min(...ys), Math.max(...xs), Math.max(...ys)] };
});
const LOOKS = [['pl', 'Premium claro'], ['pd', 'Premium escuro'], ['ql', 'Playful claro'], ['qd', 'Playful escuro']];
const FMT = { phone: { W: 390, H: 844, name: 'telemóvel 390×844' }, tablet: { W: 1180, H: 820, name: 'tablet 1180×820' } };
const NEVER = ['sel', 'feat', 'hit', 'target'];

function el(html) { const t = document.createElement('div'); t.innerHTML = html.trim(); return t.firstChild; }
function catVars(p, look) { const c = CATS[p.cat]; return `--cat:${c.tok};--cattok:${c.tok};--catdot:${c.dot};--qface:${look === 'qd' ? c.qd : c.ql};--qink:${look === 'qd' ? '#fff8ec' : 'rgb(27,20,70)'}`; }

function markHtml(p, st, look, sc) {
  const cls = `pm l${p.lvl} ${st ? 'st-' + st : ''}`, v = catVars(p, look);
  const extra = (st === 'target' ? '<i class="tring"></i>' : '') + (st === 'press' ? '<i class="ripple"></i>' : '');
  if (p.lvl === 1) return `<div class="${cls}" style="${v}">${extra}<div class="medal">${ico(CATS[p.cat].icon)}</div><div class="plate">${p.name}</div></div>`;
  if (p.lvl === 2) return `<div class="${cls}" style="${v}">${extra}<div class="wchip g"><span class="cd"></span>${p.name}<span class="chev">${ico('chev')}</span><i class="foot"></i></div></div>`;
  const named = st === 'sel' || sc.S <= 1.5 || sc.dotNames;
  return `<div class="${cls}" style="${v}">${extra}<div class="dot"></div>${named ? `<div class="dotname g">${p.name}</div>` : ''}</div>`;
}

const inter = (a, b, g = 4) => a.x < b.x + b.w + g && b.x < a.x + a.w + g && a.y < b.y + b.h + g && b.y < a.y + a.h + g;
const R = (x, y, w, h) => ({ x, y, w, h });

function chrome(sc, f) {
  const { W, H } = f, ph = W < 600, out = [];
  const top = ph ? 50 : 22, sx = ph ? 16 : 24;
  const d2 = W - sx - 48, d1 = d2 - 56, sw = ph ? d1 - 8 - sx : 420;
  if (sc.chrome !== 'none') {
    out.push(`<div class="search g" style="left:${sx}px;top:${top}px;width:${sw}px">${ico('search')}${sc.typed ? `<span class="typed">${sc.typed}</span>${ico('x')}` : `<span class="ph">Search or ask</span>${ico('mic')}${ico('sliders')}`}</div>`);
    out.push(`<div class="disc g" style="left:${d1}px;top:${top}px">${ico('gear')}</div><div class="disc g" style="left:${d2}px;top:${top}px">${ico('scan')}<i class="dotlive"></i></div>`);
    const nw = ph ? W - 40 : 440, nx = (W - nw) / 2, ny = H - (ph ? 22 : 20) - 64;
    if (!sc.sheet) out.push(`<div class="nav g" style="left:${nx}px;top:${ny}px;width:${nw}px"><div class="it">${ico('menu')}Explore</div><div class="it"><div class="cta">${ico('star')}</div>Guide</div><div class="it">${ico('you')}You</div></div>`);
    sc._avoid.push(R(0, 0, W, top + 56), R(nx - 6, ny - 30, nw + 12, H - ny + 30));
  }
  if (sc.chips) {
    const cy = top + 58;
    out.push(`<div class="chiprow" style="left:${sx}px;top:${cy}px">${sc.chips.map(c => `<span class="kchip g ${c[1] ? 'on' : ''}">${c[1] ? ico('check') : ''}${c[0]}${c[2] ? ico('x') : ''}</span>`).join('')}</div>`);
    sc._avoid.push(R(0, cy, W, 40));
  }
  if (sc.game) {
    const cy = top + 58;
    out.push(`<div class="gamepill g" style="left:${sx}px;top:${cy}px"><span class="badge">${ico('flag')}</span>${sc.game}</div>`);
    sc._avoid.push(R(0, cy, W, 44));
  }
  return out.join('');
}

function sheetHtml(sc, f) {
  const ph = f.W < 600, h = sc.sheetH || (ph ? 400 : 440), w = ph ? f.W : 430, left = ph ? 0 : f.W - 454;
  sc._sheet = R(left, f.H - h, w, h); sc._avoid.push(sc._sheet);
  const p = PLACES.find(q => q.id === sc.sheetPlace);
  return `<div class="sheetp" style="left:${left}px;right:auto;width:${w}px;height:${h}px"><div class="grab"></div><div class="sh-head"><h3>${p.name}</h3><span class="xdisc">${ico('x')}</span></div><div class="sh-sub">Lisbon · before 1755</div><div class="tabs"><span class="on">About</span><span>Stories</span><span>Media</span><span>Visit</span></div><div class="body">The royal customs house on the river front, where ships paid their dues before landing their goods.</div></div>`;
}

function regionsSvg(sc, f, k, x0, bandTop) {
  if (!sc.regions && !sc.spot) return '';
  const toS = (p) => { const [a, b, c, d] = p.box; return { x: (a - x0) * k, y: bandTop + b * k, w: (c - a) * k, h: (d - b) * k }; };
  let defs = '', body = '';
  if (sc.spot) {
    const r = toS(PLACES.find(p => p.id === sc.spot)), bl = Math.min(40, 8 * k), pad = 2 * k;
    defs += `<filter id="sb" x="-50%" y="-50%" width="200%" height="200%"><feGaussianBlur stdDeviation="${bl / 2}"/></filter><mask id="sm"><rect width="${f.W}" height="${f.H}" fill="#fff"/><rect x="${r.x - pad}" y="${r.y - pad}" width="${r.w + 2 * pad}" height="${r.h + 2 * pad}" rx="${Math.min(r.w, r.h) * .2}" fill="#000" filter="url(#sb)"/></mask>`;
    body += `<rect width="${f.W}" height="${f.H}" fill="rgba(0,0,0,.55)" mask="url(#sm)"/>`;
  }
  for (const [id, style] of Object.entries(sc.regions || {})) {
    const p = PLACES.find(q => q.id === id), r = toS(p), rx = Math.min(r.w, r.h) * .12, inf = 2 * k; // the outline swells 2 cm (tremor)
    const g = { x: r.x - inf, y: r.y - inf, w: r.w + 2 * inf, h: r.h + 2 * inf };
    if (style === 'glow') {
      const c = CATS[p.cat].dot, lw = Math.max(1.2, Math.min(4, .4 * k)), bl = Math.min(18, 2 * k);
      defs += `<filter id="gl${id}" x="-50%" y="-50%" width="200%" height="200%"><feGaussianBlur stdDeviation="${bl / 2}"/></filter>`;
      body += `<rect x="${g.x}" y="${g.y}" width="${g.w}" height="${g.h}" rx="${rx}" fill="${c}" fill-opacity=".18" filter="url(#gl${id})"/><rect x="${g.x}" y="${g.y}" width="${g.w}" height="${g.h}" rx="${rx}" fill="none" stroke="${c}" stroke-width="${lw * 2.4}" stroke-opacity=".6" filter="url(#gl${id})"/><rect x="${g.x}" y="${g.y}" width="${g.w}" height="${g.h}" rx="${rx}" fill="none" stroke="#fff" stroke-width="${lw}"/>`;
    } else if (style === 'hair') {
      const lw = Math.max(1, Math.min(2, .3 * k));
      body += `<rect x="${g.x}" y="${g.y}" width="${g.w}" height="${g.h}" rx="${rx}" fill="none" stroke="#FFF6DF" stroke-width="${lw + 2.5}" stroke-opacity=".35"/><rect x="${g.x}" y="${g.y}" width="${g.w}" height="${g.h}" rx="${rx}" fill="none" stroke="#FFF6DF" stroke-width="${lw}"/>`;
    }
  }
  return `<svg class="regions" width="${f.W}" height="${f.H}"><defs>${defs}</defs>${body}</svg>`;
}

// Size models (D3): A = constant pt per level (rec.), B = real cm per level with a floor and a ceiling, C = A ± 15 % by depth
function scaleFor(sc, p, k) {
  if (sc.sizeMode === 'cm') { const pt = p.lvl === 1 ? Math.min(83, Math.max(44, 25 * k)) : p.lvl === 2 ? Math.min(64, Math.max(44, 15 * k)) : Math.min(51, Math.max(44, 8 * k)); return pt / [44, 32, 20][p.lvl - 1]; }
  if (sc.sizeMode === 'depth') return Math.max(.85, Math.min(1.15, 1 + .15 * (3 - sc.S) / 2));
  return 1;
}

function place(scr, sc, f, look, k, x0, bandTop) {
  const world = scr.querySelector('.world'), sr = scr.getBoundingClientRect();
  const presence = (p) => p.lvl === 1 || (p.lvl === 2 && sc.S <= 6) || (p.lvl === 3 && sc.S <= 2.5);
  const cand = PLACES.map(p => ({ p, sx: (p.x - x0) * k, sy: bandTop + p.y * k, st: (sc.states || {})[p.id] || '' }))
    .filter(c => c.sx > -10 && c.sx < f.W + 10 && c.sy > -10 && c.sy < f.H + 10)
    .filter(c => NEVER.includes(c.st) || presence(c.p));
  const cx = f.W / 2, cy = f.H / 2;
  cand.sort((a, b) => (NEVER.includes(b.st) - NEVER.includes(a.st)) || (a.p.lvl - b.p.lvl) || (b.p.prio - a.p.prio) || (Math.hypot(a.sx - cx, a.sy - cy) - Math.hypot(b.sx - cx, b.sy - cy)));
  const placed = [];
  const rel = (e) => { const r = e.getBoundingClientRect(); return R(r.left - sr.left, r.top - sr.top, r.width, r.height); };
  for (const c of cand) {
    const e = el(markHtml(c.p, c.st, look, sc));
    if (sc.caps) e.style.textTransform = 'uppercase';
    world.appendChild(e);
    const scale = scaleFor(sc, c.p, k);
    const tries = c.p.lvl === 2 ? [[0, 0], [0, -38], [0, 38], [-30, 0], [30, 0]] : [[0, 0]];
    if (sc.leader && c.p.lvl === 2) tries.splice(0, tries.length, [0, -48], [0, 48], [0, -84], [0, 84]);
    let used = [0, 0];
    let ok = false, box = null;
    for (const [dx, dy] of tries) {
      used = [dx, dy];
      e.style.left = (c.sx + dx) + 'px'; e.style.top = (c.sy + dy) + 'px';
      e.style.transformOrigin = c.p.lvl === 1 ? '50% 22px' : '50% 50%';
      e.style.transform = c.p.lvl === 1 ? `translate(-50%,-22px) scale(${scale})` : `translate(-50%,-50%) scale(${scale})`;
      const nm = e.querySelector('.dotname'); if (nm) { nm.style.left = '26px'; nm.style.right = 'auto'; }
      box = rel(c.p.lvl === 3 ? e.querySelector('.dot') : e);
      if (c.p.lvl === 3) box = R(box.x + box.w / 2 - Math.max(22, box.w / 2), box.y + box.h / 2 - Math.max(22, box.h / 2), Math.max(44, box.w), Math.max(44, box.h));
      if (c.p.lvl === 2 && box.h < 44) box = R(box.x, box.y - (44 - box.h) / 2, box.w, 44);
      const over = box.x < 4 ? 4 - box.x : (box.x + box.w > f.W - 4 ? f.W - 4 - box.x - box.w : 0);
      if (over && Math.abs(over) <= 120 && c.p.lvl !== 3) { e.style.left = (c.sx + dx + over) + 'px'; box = R(box.x + over, box.y, box.w, box.h); }
      if (box.x < 0 || box.x + box.w > f.W) continue;
      const hitsAvoid = sc._avoid.some(a => inter(box, a, 0));
      if (hitsAvoid && NEVER.includes(c.st) && sc._sheet && inter(box, sc._sheet, 0)) { // under the panel: tucked at its edge
        e.style.top = (sc._sheet.y - 30) + 'px'; box = rel(e);
        world.insertAdjacentHTML('beforeend', `<div class="edge" style="left:${c.sx - 34}px;top:${sc._sheet.y - 1.5}px;width:68px"></div><svg class="edgechev ico" viewBox="0 0 24 24" style="left:${c.sx}px;top:${sc._sheet.y + 3}px"><path d="${I.down}"/></svg>`);
        ok = true; break;
      }
      if (hitsAvoid) continue;
      if (placed.some(b => inter(box, b)) && !NEVER.includes(c.st)) continue;
      ok = true; break;
    }
    if (!ok) { e.remove(); continue; }
    nmCheck(e, c, placed, sc, rel);
    if (sc.leader && c.p.lvl === 2) world.insertAdjacentHTML('afterbegin', `<svg class="leader" width="${f.W}" height="${f.H}" style="left:0;top:0"><line x1="${c.sx}" y1="${c.sy}" x2="${c.sx + used[0]}" y2="${c.sy + used[1] - Math.sign(used[1]) * 14}" stroke="#fff" stroke-width="2"/><circle cx="${c.sx}" cy="${c.sy}" r="4" fill="#fff" stroke="#1d1a16"/></svg>`);
    const full = rel(e); placed.push(box); if (c.p.lvl !== 2) placed.push(full);
    if (sc.hits) world.insertAdjacentHTML('beforeend', `<div class="hit" style="left:${box.x}px;top:${box.y}px;width:${box.w}px;height:${box.h}px"></div><div class="hitlbl" style="left:${box.x}px;top:${box.y - 13}px">toque ${Math.round(box.h)} pt</div>`);
    if (c.st === 'lost' || c.st === 'notyet') world.insertAdjacentHTML('beforeend', `<div class="yeartag" style="left:${Math.min(full.x + full.w - 14, f.W - 52)}px;top:${full.y - 12}px">${(sc.yearTags || {})[c.p.id] || ''}</div>`);
  }
}
function nmCheck(e, c, placed, sc, rel) { // a level-3 name tries right, then left, else hides (the dot stays)
  const nm = e.querySelector('.dotname'); if (!nm) return;
  for (const side of ['r', 'l']) {
    if (side === 'l') { nm.style.left = 'auto'; nm.style.right = '26px'; }
    const b = rel(nm), W = e.parentNode.parentNode.offsetWidth; if (b.x >= 2 && b.x + b.w <= W - 2 && !placed.some(p => inter(b, p, 2)) && !sc._avoid.some(a => inter(b, a, 0))) { placed.push(b); return; }
  }
  if (c.st !== 'sel') nm.remove();
}

function screen(sc0, look, fmt) {
  const sc = JSON.parse(JSON.stringify(sc0)); sc._avoid = [];
  const f = FMT[fmt], k = f.W / (sc.S * 100), x0 = sc.cx - sc.S * 50;
  const bandTop = f.H * (sc.cyFrac || 0.5) - sc.fy * k;
  const hi = x0 >= 1830 && x0 + sc.S * 100 <= 2070;
  const img = hi ? { src: 'wall_hi.jpg', a: 1830, w: 240 } : { src: 'wall_mid.jpg', a: 1490, w: 901.5 };
  const scr = el(`<div class="screen lk-${look}" style="width:${f.W}px;height:${f.H}px"></div>`);
  scr.innerHTML = `<div class="plaster"></div><div class="band" style="left:${(img.a - x0) * k}px;top:${bandTop}px;width:${img.w * k}px;height:${114 * k}px;background-image:url(../assets/${img.src});background-size:100% 100%"></div>`;
  const o = { scr, sc, f, k, x0, bandTop };
  scr.insertAdjacentHTML('beforeend', regionsSvg(sc, f, k, x0, bandTop));
  scr.insertAdjacentHTML('beforeend', `<div class="world"></div>`);
  if (sc.frame) {
    const p = PLACES.find(q => q.id === sc.frame), [a, b, c, d] = p.box, pad = 8;
    scr.insertAdjacentHTML('beforeend', `<div class="frame" style="left:${(a - x0) * k - pad}px;top:${bandTop + b * k - pad}px;width:${(c - a) * k + 2 * pad}px;height:${(d - b) * k + 2 * pad}px"><i></i><i></i><i></i><i></i></div>`);
  }
  const ch = chrome(sc, f), sh = sc.sheet ? sheetHtml(sc, f) : '';
  scr.insertAdjacentHTML('beforeend', `<div class="chrome">${ch}${sh}</div>`);
  if (sc.azu) {
    const ph = f.W < 600, ay = f.H - (ph ? 196 : 180);
    scr.insertAdjacentHTML('beforeend', `<div class="azu" style="left:${ph ? 6 : 30}px;top:${ay}px"></div><div class="balloon g" style="left:${ph ? 78 : 104}px;top:${ay - 2}px">${sc.azu}</div>`);
    sc._avoid.push(R(0, ay - 6, ph ? 320 : 340, 84));
  }
  return o;
}

// ---- specimen of the states (M3) and the App tab option sheet (M5) ----
const SPEC = [['Rest', ''], ['Pressed', 'press'], ['Selected', 'sel'], ['Featured · Guide', 'feat'], ['Search hit', 'hit'], ['Game target', 'target'], ['Out of the filter', 'off'], ['Inside: the others', 'inside'], ['Inert: placing a piece', 'inert'], ['Lost by this year', 'lost'], ['Not built yet', 'notyet']];
function specimen(look, fmt) {
  const o = screen({ S: fmt === 'phone' ? 1.0 : 1.4, cx: 1950, fy: 57, chrome: 'none' }, look, fmt);
  const w = o.scr.querySelector('.world'), ph = fmt === 'phone';
  const pc = PLACES.find(p => p.id === 'castelo_de_sao_jorge'), p2 = { ...PLACES.find(p => p.id === 'sao_vicente_de_fora') }, p3 = PLACES.find(p => p.id === 'limoeiro');
  if (ph) p2.name = 'São Vicente';
  const sc = { S: 1 };
  SPEC.forEach(([lbl, st], i) => {
    const col = ph ? 0 : (i < 6 ? 0 : 1), row = ph ? i : i % 6;
    const X = ph ? 0 : col * 590, Y = ph ? 22 + row * 74 : 30 + row * 128;
    w.insertAdjacentHTML('beforeend', `<div class="spec-lbl g" style="left:${X + 8}px;top:${Y + (ph ? 20 : 44)}px;${ph ? 'width:96px;white-space:normal;font-size:12px' : 'width:170px'}">${lbl}</div>`);
    const xs = ph ? [160, 262, 352] : [X + 260, X + 420, X + 548];
    const add = (p, x, y) => {
      const e = el(markHtml(p, st, look, sc)); e.style.left = x + 'px'; e.style.top = y + 'px';
      e.style.transform = p.lvl === 1 ? 'translate(-50%,-22px)' : 'translate(-50%,-50%)';
      if (p.lvl === 3) { const n = e.querySelector('.dotname'); if (n) n.remove(); }
      w.appendChild(e);
      if (st === 'lost' || st === 'notyet') w.insertAdjacentHTML('beforeend', `<div class="yeartag" style="left:${p.lvl === 3 ? x - 40 : x + 10}px;top:${y - (p.lvl === 1 ? 30 : 26)}px">${st === 'lost' ? '−1755' : '1629'}</div>`);
    };
    add(pc, xs[0], Y + (ph ? 24 : 46)); add(p2, xs[1], Y + (ph ? 40 : 62)); add(p3, xs[2], Y + (ph ? 40 : 62));
  });
  if (ph) o.scr.querySelectorAll('.pm.l1 .plate').forEach(e => { e.style.fontSize = '12px'; e.textContent = 'St George\'s'; });
  return o.scr;
}
function optionsPage(look, fmt) {
  const f = FMT[fmt], ph = fmt === 'phone';
  const scr = el(`<div class="screen lk-${look}" style="width:${f.W}px;height:${f.H}px"><div class="page"></div></div>`), pg = scr.firstChild;
  const prevW = ph ? f.W : 560, prevH = ph ? 250 : f.H - 80;
  const S = 1.6, cx = 1975, k = prevW / (S * 100), x0 = cx - S * 50, bandTop = prevH * .5 - 40 * k;
  const prev = el(`<div class="screen lk-${look}" style="position:absolute;left:${ph ? 0 : 16}px;top:64px;width:${prevW}px;height:${prevH}px;border-radius:${ph ? 0 : 18}px"><div class="plaster"></div><div class="band" style="left:${(1830 - x0) * k}px;top:${bandTop}px;width:${240 * k}px;height:${114 * k}px;background-image:url(../assets/wall_hi.jpg);background-size:100% 100%"></div><div class="world"></div></div>`);
  pg.insertAdjacentHTML('beforeend', `<div style="display:flex;align-items:center;gap:10px;padding:14px 16px 8px"><span class="disc g" style="position:static;width:40px;height:40px">${ico('back')}</span><b style="white-space:nowrap;font:600 20px ${look[0] === 'q' ? 'Fredoka' : 'Fraunces'}">Place mark</b><span style="flex:1"></span><span class="seg"><span>1 m</span><span class="on">1.6 m</span><span>3 m</span><span>8 m</span></span></div>`);
  pg.appendChild(prev);
  const rows = [
    ['SIZE ON SCREEN (pt · at least = at most)'], ['Level 1 · Hub medallion', '44 pt'], ['Level 2 · Landmark chip, height', '32 pt'], ['Level 3 · Detail dot', '20 pt'], ['Touch area, at least', '44 pt'],
    ['NAMES'], ['Level 1 name', 'below'], ['Level 2 name', 'in the chip'], ['Level 3 name', 'selected or close'],
    ['DEPTH'], ['Grow when closer (± 15 %)', 'tog'],
    ['STATES'], ['Loop at once, at most', '1'], ['Featured halo', 'breathes'],
    ['REGIONS'], ['Style at rest', 'Quiet'], ['Style when selected', 'Soft glow']
  ];
  const list = rows.map(r => r.length === 1 ? `<div class="sec-h">${r[0]}</div>` : `<div class="opt-row"><span class="k">${r[0]}</span>${r[1] === 'tog' ? '<span class="tog"></span><span class="def">default: off</span>' : `<span class="v">${r[1]}</span><span class="def">default</span>`}</div>`).join('');
  const plays = `<div style="display:flex;flex-wrap:wrap;gap:8px;padding:12px 16px 6px">${['3 levels × distance', 'Phone and tablet', 'States', 'Region styles'].map(t => `<span class="play">${ico('play')}${t}</span>`).join('')}</div>`;
  pg.insertAdjacentHTML('beforeend', `<div style="position:absolute;left:${ph ? 0 : 592}px;right:0;top:${ph ? 64 + prevH : 64}px;bottom:0;overflow:hidden">${plays}${list}</div>`);
  scr._prev = { scr: prev, sc: { S, states: { se_de_lisboa: 'sel' }, _avoid: [] }, f: { W: prevW, H: prevH }, k, x0, bandTop };
  return scr;
}

window.MK = { PLACES, LOOKS, FMT, screen, place, specimen, optionsPage, ico };
})();
