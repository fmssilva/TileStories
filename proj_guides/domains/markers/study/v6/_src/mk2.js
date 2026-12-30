// Markers study v2 mockup engine: one phone/tablet screen over the real Panorama wall photo (12 places of «Castelo e Sé»),
// the place mark at a size model × distance, its states (one language for the mark and the off-screen chip), the legend sheet.
// Who shows and «+N» are the LOD domain's; the simple «the less important hides» pass below only keeps the prints clean.
(function () {
const A = 'file:///C:/Users/franc/Desktop/TileStories/proj_guides/domains/markers/study/mockups/assets/';
const I = {
  crown: 'M4 17h16M5 17l-1-9 5 4 3-6 3 6 5-4-1 9', church: 'M12 2.5v4M10 4.5h4M7 21v-9l5-4.5 5 4.5v9M5 21h14M10.5 21v-4a1.5 1.5 0 013 0v4',
  tower: 'M6 21V9h12v12M6 9V5h2v2h2V5h4v2h2V5h2v4M10 21v-4a2 2 0 014 0v4M4 21h16', house: 'M4 11l8-6 8 6M6 10v10h12V10M10 20v-5h4v5',
  scales: 'M12 4v16M6 7h12M6 7l-3 6h6zM18 7l-3 6h6zM8 20h8', fountain: 'M12 4v6M8.5 7c0-3 7-3 7 0M5 14h14l-2 6H7zM8 10h8v4H8',
  tree: 'M12 3a6 6 0 016 6c0 3-3 5-6 5s-6-2-6-5a6 6 0 016-6zM12 14v7M9 21h6', chev: 'M9.5 6.5l5.5 5.5-5.5 5.5', down: 'M6 9l6 6 6-6', up: 'M6 15l6-6 6 6',
  search: 'M10.5 4a6.5 6.5 0 110 13 6.5 6.5 0 010-13zM15.5 15.5L20 20', mic: 'M12 3a3 3 0 013 3v5a3 3 0 01-6 0V6a3 3 0 013-3zM6 11a6 6 0 0012 0M12 17v4',
  sliders: 'M4 7h9M17 7h3M15 5v4M4 17h3M11 17h9M9 15v4', gear: 'M12 9a3 3 0 110 6 3 3 0 010-6zM12 2.5v3M12 18.5v3M2.5 12h3M18.5 12h3M5.3 5.3l2.1 2.1M16.6 16.6l2.1 2.1M5.3 18.7l2.1-2.1M16.6 7.4l2.1-2.1',
  scan: 'M4 8V5a1 1 0 011-1h3M16 4h3a1 1 0 011 1v3M20 16v3a1 1 0 01-1 1h-3M8 20H5a1 1 0 01-1-1v-3M9 9h6v6H9z', menu: 'M5 7h14M5 12h14M5 17h14',
  star: 'M12 3l2.2 6.3L20.5 12l-6.3 2.2L12 20.5l-2.2-6.3L3.5 12l6.3-2.7z', you: 'M12 4a4 4 0 110 8 4 4 0 010-8zM5 21c0-4 3-6 7-6s7 2 7 6',
  x: 'M7 7l10 10M17 7L7 17', flag: 'M6 21V4M6 4h11l-2.5 4L17 12H6', check: 'M5 12.5l4.5 4.5L19 7.5', info: 'M12 3a9 9 0 110 18 9 9 0 010-18zM12 11v6M12 7.5v.5',
  crane: 'M5 21V5h2v16M5 5h14M7 8l4-3M15 5v5M13.5 10h3v3h-3zM3 21h6', back: 'M15 5l-7 7 7 7', clock: 'M12 3a9 9 0 110 18 9 9 0 010-18zM12 7v5l3 2'
};
const ico = (n, c) => `<svg class="ico ${c || ''}" viewBox="0 0 24 24"><path d="${I[n]}"/></svg>`;
const CATS = {
  royal_government: { dot: '#FFC786', tok: '#8F672E', icon: 'crown', en: 'Royal & government' },
  religious: { dot: '#CB80FF', tok: '#7760B6', icon: 'church', en: 'Religious' },
  military: { dot: '#E07B7B', tok: '#B25143', icon: 'tower', en: 'Military' },
  residential: { dot: '#FF9FFC', tok: '#A85084', icon: 'house', en: 'Residential' },
  economic: { dot: '#C08A6A', tok: '#6A742D', icon: 'scales', en: 'Trade' },
  infrastructure: { dot: '#9DDEFF', tok: '#3071B5', icon: 'fountain', en: 'Water & works' },
  squares_landscape: { dot: '#78C878', tok: '#2F7B5D', icon: 'tree', en: 'Squares & landmarks' }
};
const NAMES = { castelo_de_sao_jorge: "St George's Castle", se_de_lisboa: 'Lisbon Cathedral', sao_vicente_de_fora: 'São Vicente de Fora', conceicao_velha: 'Conceição Velha', alfandega_das_sete_casas: 'Customs House', forte_de_sao_joao: 'São João Fort', casa_das_carnes: 'Meat Market', limoeiro: 'Limoeiro Prison', convento_de_santa_monica: 'Santa Mónica', terreiro_do_trigo: 'Wheat Square', chafariz_de_apolo: 'Apollo Fountain', tribunal_da_vedoria: 'Vedoria Court' };
const OLD = { level_1: [1, 9], level_2: [2, 5], level_3: [3, 2], level_4: [3, 1], level_5: [3, 0] };
const PLACES = Object.entries(window.PLACES_RAW).map(([id, r]) => {
  const xs = r.reg.map(k => k[0]), ys = r.reg.map(k => k[1]);
  return { id, name: NAMES[id], x: r.x, y: r.y, lvl: OLD[r.lvl][0], prio: OLD[r.lvl][1], cat: r.cat, box: [Math.min(...xs), Math.min(...ys), Math.max(...xs), Math.max(...ys)] };
});
const P = id => PLACES.find(p => p.id === id);
const FMT = { phone: { W: 390, H: 844, name: 'telemóvel 390×844' }, tablet: { W: 1180, H: 820, name: 'tablet 1180×820' } };
const NEVER = ['sel', 'feat', 'hit', 'target'];

// ---- size models: camera 64° across the screen width (WorldSizeRule.FovDeg), 160 dp an inch = 63 pt per cm on the screen ----
const FOV = 64, DPCM = 160 / 2.54;
const ptPerCm = (d, W) => W / (2 * d * Math.tan(FOV / 2 * Math.PI / 180) * 100);
const SIZE = {
  K: { name: 'A · Constante no ecrã', con: [44, 32, 20] },
  R: { name: 'B · Real 20/15/10 cm, sem limites', cm: [20, 15, 10] },
  C: { name: 'C · Real 20/15/10 cm + teto', cm: [20, 15, 10], cap: [94, 63, 50] },
  D: { name: 'D · Real + teto + chão', cm: [20, 15, 10], cap: [94, 63, 50], floor: [28, 20, 12] },
  D12: { name: 'D · Real 12/9/6 cm + teto + chão', cm: [12, 9, 6], cap: [94, 63, 50], floor: [28, 20, 12] }
};
function sizeOf(key, lvl, d, W) {
  const o = SIZE[key], i = lvl - 1;
  if (o.con) return { pt: o.con[i], why: 'const', real: null };
  const real = o.cm[i] * ptPerCm(d, W); let pt = real, why = 'real';
  if (o.cap && pt > o.cap[i]) { pt = o.cap[i]; why = 'cap'; }
  if (o.floor && pt < o.floor[i]) { pt = o.floor[i]; why = 'floor'; }
  return { pt, why, real };
}
const f1 = n => (Math.round(n * 10) / 10).toString().replace('.', ',');
const f2 = n => (Math.round(n * 100) / 100).toFixed(2).replace('.', ',');
const WHY = { real: 'tamanho real', cap: '<b style="color:#ff7a6e">teto</b>', floor: '<b style="color:#8fb0ff">chão</b>', const: 'fixo' };
function rulerHtml(key, d, W) {
  const o = SIZE[key], S = 2 * d * Math.tan(FOV / 2 * Math.PI / 180);
  let h = `<b>${o.name}</b> · d = ${f1(d)} m · parede vista ${f2(S)} m · ${f1(ptPerCm(d, W))} pt por cm da parede<div class="szr">`;
  for (const l of [1, 2, 3]) {
    const s = sizeOf(key, l, d, W), sc = 1.6, cls = s.why;
    const ticks = (o.cap ? `<em class="t" style="left:${o.cap[l - 1] * sc}px" title="teto"></em>` : '') + (o.floor ? `<em style="left:${o.floor[l - 1] * sc}px;background:#8fb0ff;opacity:.9"></em>` : '') + `<em style="left:${44 * sc}px;background:transparent;border-left:2px dashed #fff"></em>`;
    h += `<span>N${l} ${o.con ? '' : o.cm[l - 1] + ' cm → '}<b>${Math.round(s.pt)} pt</b> = ${f2(s.pt / DPCM)} cm no ecrã · ${WHY[s.why]}${s.why === 'cap' || s.why === 'floor' ? ` (real ${Math.round(s.real)} pt)` : ''}</span><span class="bar" style="width:${Math.min(170, Math.max(100, (o.cap ? o.cap[0] : 100) * sc + 8))}px"><u class="${cls}" style="width:${Math.min(s.pt, 105) * sc}px"></u>${ticks}</span>`;
  }
  return h + `</div><div class="lgd"><span><i style="background:#5fb37a"></i>real</span><span><i style="background:#E8463A"></i>teto</span><span><i style="background:#5b8def"></i>chão</span><span><i style="border:1px dashed #fff;background:none"></i>toque 44 pt (sempre)</span></div>`;
}

function el(html) { const t = document.createElement('div'); t.innerHTML = html.trim(); return t.firstChild; }
function catVars(p) { const c = CATS[p.cat]; return `--cattok:${c.tok};--catdot:${c.dot}`; }

// ---- the ring ladder (RingMarkRule's five lines): how much of the place stands in the year shown ----
const RING = { damaged: 'dash_long', ruin: 'dash_medium', lost: 'dash_short', nodate: 'dotted', planned: 'dotted' };
const PAT = { dash_long: [10, .7], dash_medium: [15, .6], dash_short: [22, .5], dotted: [37, 0] };
const TAG = { lost: '−1755', ruin: 'ruin', after: '1790', planned: '2027', building: '1147–' };
function ringSvg(line, d, lvl, col) {
  const [n, dr] = PAT[line], step = 360 / n, sw = Math.max(1.8, d * .075);
  const r = lvl === 3 ? d / 2 + 3.2 : d / 2 - sw / 2 - 1.6, S = 2 * r + sw + 6;
  const da = dr ? `${step * dr} ${step * (1 - dr)}` : `0 ${step}`, cap = dr ? 'butt' : 'round';
  const c = `cx="${S / 2}" cy="${S / 2}" r="${r}" pathLength="360" stroke-dasharray="${da}" stroke-linecap="${cap}"`;
  const under = lvl === 3 ? `<circle ${c} stroke="#fff" stroke-width="${sw + 2.2}" opacity=".85"/>` : '';
  return `<svg class="ring" width="${S}" height="${S}">${under}<circle ${c} stroke="${col}" stroke-width="${sw}"/></svg>`;
}
// o: {d, lvl, t (time state), a (attention), label: plate|chip|chipL|none, mode: A|B|C, hit, year}
function markHtml(p, o) {
  if (window.MARK4) return window.MARK4(p, o);
  const d = o.d, lvl = o.lvl || p.lvl, t = o.t || 'standing', a = o.a || '', mode = o.mode || 'A';
  let cls = `mk l${lvl} t-${t} ${a ? 'a-' + a : ''}`;
  if (mode === 'B' && ['lost', 'nodate', 'planned'].includes(t)) cls += ' ob-' + t;
  const iconOn = lvl < 3 && d >= 18;
  let inner = `<div class="mface">${iconOn ? ico(CATS[p.cat].icon) : ''}</div>`;
  if (mode === 'A' && RING[t]) {
    const col = t === 'nodate' ? '#71717A' : t === 'planned' ? '#1E3A8A' : (a === 'sel' && lvl < 3 ? '#fff' : (lvl < 3 ? 'var(--ink)' : '#1d1a16'));
    inner += ringSvg(RING[t], d, lvl, col);
  }
  if (mode === 'C') { const sc = { standing: '#67FF90', damaged: '#FFFF9B', ruin: '#D97079', lost: '#D97079', nodate: '#71717A' }[t]; if (sc) inner += `<i class="sdot" style="background:${sc}"></i>`; }
  if (mode === 'B' && t === 'damaged') inner += `<i class="sdot" style="background:#E07A2E"></i>`;
  if (mode !== 'C' || t !== 'nodate') {
    if (t === 'nodate' && mode !== 'C') inner += `<i class="badge q">?</i>`;
    if (t === 'building') inner += `<i class="badge build">${ico('crane')}</i>`;
  }
  if (a === 'target') inner += `<i class="badge flag">${ico('flag')}</i>`;
  const tg = (o.year || TAG[t] || '').trim(), hasLab = o.label && o.label !== 'none', tcls = t === 'after' ? 'after' : t === 'planned' ? 'plan' : '';
  const tgShow = tg && !(t === 'ruin' && mode === 'A');
  if (tgShow && !hasLab) inner += `<i class="ytag ${tcls}">${tg}</i>`;
  const yt = tgShow && hasLab ? `<span class="yt ${tcls}">${tg}</span>` : '';
  if (o.hit) inner += `<i class="hit" style="width:${Math.max(44, d)}px;height:${Math.max(44, d)}px"></i>`;
  const nm = o.name || p.name;
  if (o.label === 'plate') inner += `<div class="plate">${nm}${yt}</div>`;
  else if (o.label === 'chip' || o.label === 'chipL') inner += `<div class="lchip ${o.label === 'chipL' ? 'left' : ''} ${o.nochev ? 'noch' : ''}">${nm}${yt}${o.nochev ? '' : `<span class="chev">${ico('chev')}</span>`}</div>`;
  return `<div class="${cls}" style="--d:${d}px;${catVars(p)}">${inner}</div>`;
}
// the off-screen chip: the same mark small (24 pt), the name, the year tag, the distance, the arrow out
function chipHtml(p, o) {
  const side = o.side || 'right', rot = { right: 0, left: 180, top: -90, bottom: 90 }[side];
  const m = markHtml(p, { d: 24, lvl: Math.min(2, p.lvl), t: o.t, mode: o.mode, year: ' ' });
  const tg = o.year || TAG[o.t];
  return `<div class="oc g ${side === 'right' ? 'right' : ''} ${o.a ? 'a-' + o.a : ''}" style="${catVars(p)};${o.pos || ''}"><span class="arr" style="transform:rotate(${rot}deg)">${ico('chev')}</span><span class="mini">${m}</span><span>${o.name || p.name}</span>${tg && o.t !== 'ruin' ? `<span class="tg ${o.t === 'after' ? 'after' : o.t === 'planned' ? 'plan' : ''}">${tg}</span>` : ''}${o.a === 'target' ? `<span class="tg" style="background:#F2B544;color:#1d1a16">${ico('flag')}</span>` : ''}<span class="dist">${o.dist || '2 m'}</span></div>`;
}

const inter = (a, b, g = 3) => a.x < b.x + b.w + g && b.x < a.x + a.w + g && a.y < b.y + b.h + g && b.y < a.y + a.h + g;
const R = (x, y, w, h) => ({ x, y, w, h });

function chrome(sc, f) {
  const { W, H } = f, ph = W < 600, out = [];
  const top = ph ? 50 : 22, sx = ph ? 16 : 24, d2 = W - sx - 48, d1 = d2 - 56, sw = ph ? d1 - 8 - sx : 420;
  out.push(`<div class="search g" style="left:${sx}px;top:${top}px;width:${sw}px">${ico('search')}${sc.typed ? `<span class="typed">${sc.typed}</span>${ico('x')}` : `<span class="ph">Search or ask</span>${ico('mic')}<span style="${sc.slidersOn ? 'background:#1E3A8A;color:#fff;border-radius:50%;padding:4px;display:flex' : ''}">${ico('sliders')}</span>`}</div>`);
  out.push(`<div class="disc g" style="left:${d1}px;top:${top}px">${ico('gear')}</div><div class="disc g" style="left:${d2}px;top:${top}px">${ico('scan')}<i class="dotlive"></i></div>`);
  const nw = ph ? W - 40 : 440, nx = (W - nw) / 2, ny = H - (ph ? 22 : 20) - 64;
  if (!sc.sheet || sc.sideSheet) out.push(`<div class="nav g" style="left:${nx}px;top:${ny}px;width:${nw}px"><div class="it">${ico('menu')}Explore</div><div class="it"><div class="cta">${ico('star')}</div>Guide</div><div class="it">${ico('you')}You</div></div>`);
  sc._avoid.push(R(0, 0, W, top + 56), R(nx - 6, ny - 30, nw + 12, H - ny + 30));
  if (sc.year && (!sc.sheet || sc.sideSheet)) {
    const ty = ny - 58, ticks = Array.from({ length: 13 }, (_, i) => `<s style="left:${i * 16 - 1}px"></s>`).join('');
    out.push(`<div class="tstrip g" style="top:${ty}px"><div class="line"><i></i>${ticks}<span class="yr">${sc.year}</span></div><span class="up">${ico('up')}</span></div>`);
    sc._avoid.push(R(W / 2 - 130, ty - 4, 260, 52));
  }
  if (sc.chips) { const cy = top + 58; out.push(`<div class="chiprow" style="left:${sx}px;top:${cy}px">${sc.chips.map(c => `<span class="kchip g ${c[1] ? 'on' : ''}">${c[1] ? ico('check') : ''}${c[0]}${c[2] ? ico('x') : ''}</span>`).join('')}</div>`); sc._avoid.push(R(0, cy, W, 40)); }
  if (sc.game) { const cy = top + 58; out.push(`<div class="gamepill g" style="left:${sx}px;top:${cy}px"><span class="badge">${ico('flag')}</span>${sc.game}</div>`); sc._avoid.push(R(0, cy, W, 44)); }
  return out.join('');
}

function regionsSvg(sc, f, k, x0, bandTop) {
  if (!sc.regions && !sc.spot) return '';
  const toS = p => { const [a, b, c, d] = p.box; return { x: (a - x0) * k, y: bandTop + b * k, w: (c - a) * k, h: (d - b) * k }; };
  let defs = '', body = '';
  if (sc.spot) {
    const r = toS(P(sc.spot)), bl = Math.min(40, 8 * k), pad = 2 * k;
    defs += `<filter id="sb" x="-50%" y="-50%" width="200%" height="200%"><feGaussianBlur stdDeviation="${bl / 2}"/></filter><mask id="sm"><rect width="${f.W}" height="${f.H}" fill="#fff"/><rect x="${r.x - pad}" y="${r.y - pad}" width="${r.w + 2 * pad}" height="${r.h + 2 * pad}" rx="${Math.min(r.w, r.h) * .2}" fill="#000" filter="url(#sb)"/></mask>`;
    body += `<rect width="${f.W}" height="${f.H}" fill="rgba(0,0,0,.55)" mask="url(#sm)"/>`;
  }
  for (const [id, style] of Object.entries(sc.regions || {})) {
    const p = P(id), r = toS(p), rx = Math.min(r.w, r.h) * .12, inf = 2 * k, g = { x: r.x - inf, y: r.y - inf, w: r.w + 2 * inf, h: r.h + 2 * inf };
    if (style === 'glow') {
      const c = CATS[p.cat].dot, lw = Math.max(1.2, Math.min(4, .4 * k)), bl = Math.min(18, 2 * k);
      defs += `<filter id="gl${id}" x="-50%" y="-50%" width="200%" height="200%"><feGaussianBlur stdDeviation="${bl / 2}"/></filter>`;
      body += `<rect x="${g.x}" y="${g.y}" width="${g.w}" height="${g.h}" rx="${rx}" fill="${c}" fill-opacity=".18" filter="url(#gl${id})"/><rect x="${g.x}" y="${g.y}" width="${g.w}" height="${g.h}" rx="${rx}" fill="none" stroke="${c}" stroke-width="${lw * 2.4}" stroke-opacity=".6" filter="url(#gl${id})"/><rect x="${g.x}" y="${g.y}" width="${g.w}" height="${g.h}" rx="${rx}" fill="none" stroke="#fff" stroke-width="${lw}"/>`;
    } else if (style === 'hair') {
      const lw = Math.max(1, Math.min(2, .3 * k));
      body += `<rect x="${g.x}" y="${g.y}" width="${g.w}" height="${g.h}" rx="${rx}" fill="none" stroke="#FFF6DF" stroke-width="${lw + 2.5}" stroke-opacity=".35"/><rect x="${g.x}" y="${g.y}" width="${g.w}" height="${g.h}" rx="${rx}" fill="none" stroke="#FFF6DF" stroke-width="${lw}"/>`;
    }
  }
  return `<svg class="regions" width="${f.W}" height="${f.H}" style="position:absolute;inset:0;pointer-events:none"><defs>${defs}</defs>${body}</svg>`;
}

// ---- legend rows (one source: markers.json category_styles + the ring ladder + the attention marks) ----
const sw = (p, o) => `<span class="sw">${markHtml(p, Object.assign({ d: 30, lvl: 1 }, o))}</span>`;
const LEG = {
  kinds: () => Object.entries(CATS).map(([k, c]) => `<div class="lr">${sw({ cat: k, name: '' }, {})}<span class="tx">${c.en}</span></div>`).join(''),
  size: () => `<div class="lr"><span class="sw">${markHtml(P('castelo_de_sao_jorge'), { d: 32, lvl: 1 })}</span><span class="tx">Big · a main landmark<small>about 20 cm on the wall</small></span></div><div class="lr"><span class="sw">${markHtml(P('sao_vicente_de_fora'), { d: 24, lvl: 2 })}</span><span class="tx">Medium · a landmark</span></div><div class="lr"><span class="sw">${markHtml(P('limoeiro'), { d: 14, lvl: 3 })}</span><span class="tx">Small dot · a detail<small>its name shows when you come close</small></span></div>`,
  time: () => {
    const c = P('se_de_lisboa');
    return [['standing', 'Standing', 'no ring'], ['building', 'Being built', 'crane sign + start year'], ['damaged', 'Damaged', 'ring of long dashes'], ['ruin', 'Ruin', 'ring of medium dashes'], ['lost', 'Lost', 'short dashes, faded, the year it went'], ['nodate', 'Date not known', 'grey dots and ?'], ['after', 'Built after the panel', 'its year in blue'], ['planned', 'Planned', 'blue dots, faded, the year']]
      .map(([t, n, s]) => `<div class="lr">${sw(c, { t, year: ' ' })}<span class="tx">${n}${TAG[t] && t !== 'ruin' ? ` <span class="tg2 ${t === 'after' ? 'after' : t === 'planned' ? 'plan' : ''}">${TAG[t]}</span>` : ''}<small>${s}</small></span></div>`).join('') + `<div class="lr" style="opacity:.75"><span class="sw"></span><span class="tx">Not built yet in that year<small>not shown</small></span></div>`;
  },
  marks: () => {
    const c = P('castelo_de_sao_jorge');
    return [['sel', 'Chosen', 'filled with its colour'], ['feat', 'Shown by Azu', 'a soft gold glow'], ['hit', 'Matches your search or period', 'a gold ring'], ['target', 'Your game’s target', 'a gold ring and a flag'], ['off', 'Outside your filter', 'faded']]
      .map(([a, n, s]) => `<div class="lr">${sw(c, { a })}<span class="tx">${n}<small>${s}</small></span></div>`).join('');
  },
  off: () => `<div class="lr" style="flex-direction:column;align-items:flex-start;padding:8px 18px;gap:6px"><span style="position:relative;width:210px;height:40px">${chipHtml(P('se_de_lisboa'), { side: 'left', pos: 'left:0;top:0', dist: '3 m' })}</span><span class="tx"><small>a place you look for, off the screen: the arrow points to it</small></span></div>`
};
const LEGSEC = { kinds: 'Kinds of place', size: 'Size', time: 'Through time · in the year you pick', marks: 'Marks', off: 'Off the screen' };
function legendHtml(sc, f) {
  const ph = f.W < 600, order = sc.legendFrom ? ['time', 'marks', 'off', 'kinds', 'size'].slice(['time', 'marks', 'off', 'kinds', 'size'].indexOf(sc.legendFrom)) : ['kinds', 'size', 'time', 'marks', 'off'];
  const secs = order.map(s => `<div class="sec">${LEGSEC[s]}</div>${LEG[s]()}`);
  if (!ph) return `<div class="sheet2 side" style="width:600px"><div class="hd"><span class="disc g" style="position:static;width:38px;height:38px">${ico('back')}</span><h3>Map key</h3><span class="xdisc">${ico('x')}</span></div><div class="cols"><div>${secs.filter((_, i) => order[i] === 'kinds' || order[i] === 'size' || order[i] === 'off').join('')}</div><div>${secs.filter((_, i) => order[i] === 'time' || order[i] === 'marks').join('')}</div></div></div>`;
  return `<div class="sheet2" style="top:${sc.legendTop || 96}px"><div class="grab"></div><div class="hd">${sc.legendBack ? `<span class="xdisc">${ico('back')}</span>` : ''}<h3>Map key</h3><span class="xdisc">${ico('x')}</span></div>${secs.join('')}</div>`;
}
function timePanelHtml(sc, f) {
  const ph = f.W < 600, w = ph ? '' : 'left:auto;width:520px;right:16px;bottom:16px;border-radius:22px';
  const stops = [[4, '1147'], [22, '1500'], [40, '1640'], [58, '1700'], [76, '1756'], [94, 'today']];
  const ruler = `<div class="ruler"><i></i>${stops.map(([x, y]) => `<s class="${y === sc.year ? 'now' : ''}" style="left:${x}%"></s><em style="left:${x}%">${y}</em>`).join('')}</div>`;
  const l = P('se_de_lisboa'), a = P('alfandega_das_sete_casas');
  return `<div class="sheet2" style="${w}"><div class="grab"></div><div class="hd"><h3>Through time</h3><span class="xdisc">${ico('x')}</span></div><div class="eras"><span>Medieval</span><span>Manueline</span><span>Spanish kings</span><span class="on">1755 earthquake</span><span>Rebuilt</span></div>${ruler}<div class="sec">In ${sc.year} on this wall</div><div class="lr">${sw(a, { t: 'lost', year: ' ' })}<span class="tx">13 lost</span>${sw(l, { t: 'damaged' })}<span class="tx">11 damaged</span></div>${sc.inlineKey ? `<div class="sec">What the rings mean</div>${LEG.time()}` : `<div class="link" style="${sc.tapLink ? 'box-shadow:0 0 0 3px #F2B544' : ''}">${ico('info')}What the marks mean<span style="flex:1"></span>${ico('chev')}</div>`}<div style="height:${ph ? 26 : 10}px"></div></div>`;
}
function filtersHtml(sc, f) {
  const fc = Object.entries(CATS).map(([k, c], i) => `<span class="${i === 1 ? 'on' : ''}"><span class="sw">${markHtml({ cat: k }, { d: 24, lvl: 1 })}</span>${c.en}</span>`).join('');
  const l = P('se_de_lisboa');
  const cond = [['standing', 'Standing'], ['damaged', 'Damaged'], ['lost', 'Lost']].map(([t, n]) => `<span><span class="sw">${markHtml(l, { d: 24, lvl: 1, t, year: t === 'lost' ? ' ' : '' })}</span>${n}</span>`).join('');
  return `<div class="sheet2" style="top:${f.H - 560}px"><div class="grab"></div><div class="hd"><h3>Filters</h3><span style="font:600 14px Atk;opacity:.7">Clear</span><span class="xdisc">${ico('x')}</span></div><div class="sec">Kind of place</div><div class="fchips">${fc}</div><div class="sec">In the year shown</div><div class="fchips">${cond}</div><div class="link" style="${sc.tapLink ? 'box-shadow:0 0 0 3px #F2B544' : ''}">${ico('info')}What the marks mean<span style="flex:1"></span>${ico('chev')}</div></div>`;
}

// ---- one screen ----
function screen(sc0, look, fmt) {
  const sc = Object.assign({}, sc0); sc._avoid = [];
  const f = typeof fmt === 'string' ? FMT[fmt] : fmt, d = sc.d || 2, S = 2 * d * Math.tan(FOV / 2 * Math.PI / 180);
  const k = f.W / (S * 100), x0 = (sc.cx || 1962) - S * 50, bandTop = f.H * (sc.cyFrac || .5) - (sc.fy || 50) * k;
  const hi = x0 >= 1830 && x0 + S * 100 <= 2070, img = hi ? { src: 'wall_hi.jpg', a: 1830, w: 240 } : { src: 'wall_mid.jpg', a: 1490, w: 901.5 };
  const scr = el(`<div class="screen lk-${look}" style="width:${f.W}px;height:${f.H}px"></div>`);
  scr.innerHTML = `<div class="plaster"></div><div class="band" style="left:${(img.a - x0) * k}px;top:${bandTop}px;width:${img.w * k}px;height:${114 * k}px;background-image:url(${A}${img.src});background-size:100% 100%"></div>` + regionsSvg(sc, f, k, x0, bandTop) + `<div class="world"></div>`;
  if (sc.frame) { const [a, b, c, dd] = P(sc.frame).box, pad = 8; scr.insertAdjacentHTML('beforeend', `<div class="frame" style="left:${(a - x0) * k - pad}px;top:${bandTop + b * k - pad}px;width:${(c - a) * k + 2 * pad}px;height:${(dd - b) * k + 2 * pad}px"><i></i><i></i><i></i><i></i></div>`); }
  if (sc.chrome !== false) scr.insertAdjacentHTML('beforeend', `<div class="chrome">${chrome(sc, f)}</div>`);
  if (sc.azu) { const ph = f.W < 600, ay = f.H - (ph ? 250 : 190); scr.insertAdjacentHTML('beforeend', `<div class="azu" style="left:${ph ? 6 : 30}px;top:${ay}px"></div><div class="balloon g" style="left:${ph ? 78 : 104}px;top:${ay - 2}px">${sc.azu}</div>`); sc._avoid.push(R(0, ay - 6, ph ? 320 : 340, 84)); }
  if (sc.sheet === 'legend') scr.insertAdjacentHTML('beforeend', legendHtml(sc, f));
  if (sc.sheet === 'time') scr.insertAdjacentHTML('beforeend', timePanelHtml(sc, f));
  if (sc.sheet === 'filters') scr.insertAdjacentHTML('beforeend', filtersHtml(sc, f));
  if (sc.sheet) { const s = scr.querySelector('.sheet2'); if (s) sc._later = () => { const r = s.getBoundingClientRect(), q = scr.getBoundingClientRect(); sc._avoid.push(R(r.left - q.left, r.top - q.top, r.width, r.height)); }; }
  for (const c of sc.off || []) scr.insertAdjacentHTML('beforeend', chipHtml(P(c.id), Object.assign({ mode: sc.mode }, c)));
  for (const r of sc.runs || []) scr.insertAdjacentHTML('beforeend', `<div class="edgerun" style="${r.pos};transform:rotate(${r.rot || 0}deg)">${ico('chev')}${ico('chev')}${ico('chev')}</div>`);
  for (const t of sc.tips || []) scr.insertAdjacentHTML('beforeend', `<div class="tip g" style="${t.pos}">${t.html}</div>`);
  return { scr, sc, f, k, x0, bandTop, d, S };
}
function place(o) {
  const { scr, sc, f, k, x0, bandTop, d, S } = o; if (sc._later) sc._later();
  const world = scr.querySelector('.world'), sr = scr.getBoundingClientRect();
  const st = id => (sc.states || {})[id] || {};
  const presence = p => p.lvl === 1 || (p.lvl === 2 && S <= 6) || (p.lvl === 3 && S <= (sc.l3S || 2.6));
  const cand = PLACES.map(p => ({ p, sx: (p.x - x0) * k, sy: bandTop + p.y * k, s: st(p.id) }))
    .filter(c => c.sx > 0 && c.sx < f.W && c.sy > 0 && c.sy < f.H && !(c.s.t === 'notyet'))
    .filter(c => NEVER.includes(c.s.a) || presence(c.p) || sc.all);
  const cx = f.W / 2, cy = f.H / 2;
  cand.sort((a, b) => (NEVER.includes(b.s.a) - NEVER.includes(a.s.a)) || (a.p.lvl - b.p.lvl) || (b.p.prio - a.p.prio) || (Math.hypot(a.sx - cx, a.sy - cy) - Math.hypot(b.sx - cx, b.sy - cy)));
  const placed = [], rel = e => { const r = e.getBoundingClientRect(); return R(r.left - sr.left, r.top - sr.top, r.width, r.height); };
  scr.querySelectorAll('.oc,.tip').forEach(e => sc._avoid.push(rel(e)));
  for (const c of cand) {
    const z = sizeOf(sc.size || 'D', c.p.lvl, d, f.W), D = z.pt, T = Math.max(44, D);
    const box = R(c.sx - T / 2, c.sy - T / 2, T, T);
    const never = NEVER.includes(c.s.a);
    if (sc._avoid.some(a => inter(box, a, 0)) && !never) continue;
    if (placed.some(b => inter(box, b, 0)) && !never && !sc.all) continue;
    const near = S <= 1.6 || c.s.a === 'sel';
    const tries = c.p.lvl === 1 ? ['plate'] : c.p.lvl === 2 ? ['chip', 'chipL'] : (near ? ['chip', 'chipL'] : []);
    let e = null, ok = false;
    const opts = lab => ({ d: D, t: c.s.t, a: c.s.a, label: lab, mode: sc.mode, hit: sc.hits, nochev: c.p.lvl === 3, year: c.s.y });
    for (const lab of tries) {
      e = el(markHtml(c.p, opts(sc.noNames ? 'none' : lab))); e.style.left = c.sx + 'px'; e.style.top = c.sy + 'px';
      if (sc.scaleNames) e.style.setProperty('--nm', '1');
      world.appendChild(e);
      if (sc.scaleNames) { const l = e.querySelector('.plate,.lchip'); if (l) { l.style.fontSize = Math.max(4, 15 * D / 44) + 'px'; if (l.classList.contains('lchip')) { l.style.height = Math.max(8, 28 * D / 32) + 'px'; l.style.fontSize = Math.max(4, 13 * D / 32) + 'px'; } } }
      const lb = e.querySelector('.plate,.lchip');
      if (!lb) { ok = true; break; }
      const b = rel(lb);
      if (b.x < 2 || b.x + b.w > f.W - 2 || sc._avoid.some(a => inter(b, a, 0)) || placed.some(q => inter(b, q, 2))) { if (never || c.p.lvl === 1) { ok = true; break; } e.remove(); e = null; continue; }
      placed.push(b); ok = true; break;
    }
    if (!e) { e = el(markHtml(c.p, opts('none'))); e.style.left = c.sx + 'px'; e.style.top = c.sy + 'px'; world.appendChild(e); }
    placed.push(box);
  }
}

// ---- states specimen (the one sheet Time reuses) ----
const SPEC = [
  ['Lugar', null], ['De pé (repouso)', { t: 'standing' }, 'categoria = ícone + cor; sem aro'],
  ['Tempo', null], ['Em obra', { t: 'building' }, 'selo grua + ano de início'], ['Danificado', { t: 'damaged' }, 'aro traço longo (dash_long)'], ['Ruína', { t: 'ruin' }, 'aro traço médio (dash_medium)'],
  ['Perdido', { t: 'lost' }, 'aro traço curto + face esbatida + «−ano»'], ['Sem data', { t: 'nodate' }, 'aro de pontos cinza + «?»'], ['Depois do painel', { t: 'after' }, 'ano a azul (acento)'], ['Planeado', { t: 'planned' }, 'pontos azuis + face esbatida + ano'], ['Ainda não existe', { t: 'notyet' }, 'não se desenha'],
  ['Atenção', null], ['Escolhido', { a: 'sel' }, 'face na cor da categoria'], ['Em destaque (Guia)', { a: 'feat' }, 'brilho dourado a respirar (o único loop)'], ['Resultado (pesquisa/período)', { a: 'hit' }, 'aro dourado por fora'], ['Alvo de jogo', { a: 'target' }, 'aro dourado + bandeira'], ['Fora do filtro', { a: 'off' }, 'esbatido 36 %, sem nome; sem chip'],
  ['Juntos', null], ['Escolhido + Perdido', { a: 'sel', t: 'lost' }, 'cada canal o seu: face, aro, etiqueta'], ['Resultado + Danificado', { a: 'hit', t: 'damaged' }, 'aro dourado por fora, traços por dentro']
];
function specimen(look, f, mode) {
  const scr = el(`<div class="screen lk-${look}" style="width:${f.W}px;height:${f.H}px"></div>`);
  scr.innerHTML = `<div class="plaster"></div><div class="band" style="left:-200px;top:0;width:${f.W + 900}px;height:${f.H}px;background-image:url(${A}wall_hi.jpg);background-size:cover;filter:brightness(.92)"></div><div class="world"></div>`;
  const w = scr.querySelector('.world'), c1 = P('castelo_de_sao_jorge'), c2 = Object.assign({}, P('sao_vicente_de_fora'), { name: 'São Vicente' }), c3 = Object.assign({}, P('limoeiro'), { name: 'Limoeiro' }), c4 = P('se_de_lisboa');
  const X = { lbl: 10, n1: 262, n2: 350, n3: 560, oc: 640, note: 930 };
  w.insertAdjacentHTML('beforeend', ['N1 · 44 pt', 'N2 · 32 pt + nome', 'N3 · 20 pt', 'chip fora do ecrã'].map((t, i) => `<div class="spec-lbl g" style="left:${[X.n1 - 40, X.n2 - 16, X.n3 - 30, X.oc][i]}px;top:8px">${t}</div>`).join(''));
  let y = 46;
  for (const [lbl, s, note] of SPEC) {
    if (!s) { w.insertAdjacentHTML('beforeend', `<div class="spec-lbl" style="left:${X.lbl}px;top:${y}px;background:#1d1a16;color:#fff;font-size:11px;letter-spacing:.08em;text-transform:uppercase">${lbl}</div>`); y += 26; continue; }
    const cy = y + 20;
    w.insertAdjacentHTML('beforeend', `<div class="spec-lbl g" style="left:${X.lbl}px;top:${cy - 13}px;width:200px">${lbl}</div><div class="spec-lbl g" style="left:${X.note}px;top:${cy - 13}px;font-weight:500;font-size:12px;width:${f.W - X.note - 10}px;white-space:normal">${note}</div>`);
    if (s.t === 'notyet') { w.insertAdjacentHTML('beforeend', `<div class="spec-lbl g" style="left:${X.n1 - 20}px;top:${cy - 13}px;font-weight:500">— (escondido; também sem chip)</div>`); y += 44; continue; }
    const put = (p, o, x) => { const e = el(markHtml(p, Object.assign({ mode }, s, o))); e.style.left = x + 'px'; e.style.top = cy + 'px'; w.appendChild(e); };
    put(c1, { d: 44, lvl: 1 }, X.n1); put(c2, { d: 32, lvl: 2, label: 'chip' }, X.n2); put(c3, { d: 20, lvl: 3 }, X.n3);
    if (s.a !== 'off') w.insertAdjacentHTML('beforeend', chipHtml(c4, Object.assign({ mode }, s, { side: 'left', pos: `left:${X.oc}px;top:${cy - 20}px`, dist: '3 m' })));
    else w.insertAdjacentHTML('beforeend', `<div class="spec-lbl g" style="left:${X.oc}px;top:${cy - 13}px;font-weight:500">— (sem chip)</div>`);
    y += 44;
  }
  return scr;
}

// ---- size chart: drawn pt vs distance, one small panel per model ----
function chart(fmt) {
  const f = FMT[fmt], W = 1180, H = 470, pw = 270, ph = 330, keys = ['K', 'R', 'C', 'D'], ds = [];
  for (let d = .5; d <= 8.001; d += .05) ds.push(d);
  const xs = d => 40 + (Math.log2(d) + 1) / 4 * (pw - 50), ys = pt => 40 + ph - 30 - Math.min(pt, 200) / 200 * (ph - 50);
  const cols = ['#B3261E', '#1E3A8A', '#2F7B5D'];
  let svg = `<svg width="${W}" height="${H}" xmlns="http://www.w3.org/2000/svg" style="background:#fff;font-family:Atk">`;
  svg += `<text x="10" y="22" font-size="17" font-weight="700" fill="#1d1a16">Tamanho desenhado no ecrã (pt) × distância à parede (m) · ${f.name} · câmara 64° · 63 pt = 1 cm no ecrã</text>`;
  keys.forEach((key, i) => {
    const ox = 10 + i * (pw + 18), oy = 34;
    svg += `<g transform="translate(${ox},${oy})"><rect x="0" y="0" width="${pw}" height="${ph + 60}" fill="#f7f5f0" rx="8"/><text x="10" y="22" font-size="14" font-weight="700" fill="#1d1a16">${SIZE[key].name}</text>`;
    for (const t of [0, 50, 100, 150, 200]) svg += `<line x1="40" x2="${pw - 10}" y1="${ys(t)}" y2="${ys(t)}" stroke="#ddd"/><text x="34" y="${ys(t) + 4}" font-size="11" text-anchor="end" fill="#666">${t}</text>`;
    for (const d of [.5, 1, 2, 4, 8]) svg += `<line x1="${xs(d)}" x2="${xs(d)}" y1="40" y2="${ys(0)}" stroke="#e6e6e6"/><text x="${xs(d)}" y="${ys(0) + 16}" font-size="11" text-anchor="middle" fill="#666">${String(d).replace('.', ',')} m</text>`;
    svg += `<line x1="40" x2="${pw - 10}" y1="${ys(44)}" y2="${ys(44)}" stroke="#E8463A" stroke-dasharray="4 3"/><text x="${pw - 12}" y="${ys(44) - 4}" font-size="10.5" text-anchor="end" fill="#E8463A">toque 44 pt</text>`;
    [1, 2, 3].forEach(l => { svg += `<path d="${ds.map((d, j) => (j ? 'L' : 'M') + xs(d).toFixed(1) + ' ' + ys(sizeOf(key, l, d, f.W).pt).toFixed(1)).join('')}" fill="none" stroke="${cols[l - 1]}" stroke-width="2.6"/>`; });
    svg += `<text x="10" y="${ph + 40}" font-size="12" fill="#1d1a16"><tspan fill="${cols[0]}" font-weight="700">— N1</tspan>  <tspan fill="${cols[1]}" font-weight="700">— N2</tspan>  <tspan fill="${cols[2]}" font-weight="700">— N3</tspan></text></g>`;
  });
  return el(`<div class="chart" style="width:${W}px;height:${H}px">${svg}</svg></div>`);
}

window.MK2 = { CATS, I, LEG, LEGSEC, ringSvg, catVars, el, PLACES, P, FMT, SIZE, sizeOf, rulerHtml, screen, place, specimen, chart, markHtml, chipHtml, ico, ptPerCm, DPCM };
})();
