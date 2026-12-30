// Markers v4 mockups: the v4 mark language (one contour in the category colour, its pattern = how much of the place stands),
// over the v2 engine (mk2.js: wall photo, size rule D, chrome, legend sheet). One entry per print in SHEETS4 (img/<id>.jpg).
(function () {
const M = window.MK2, { CATS, ico, el, P } = M;
const ICON_MIN = 24;
M.SIZE.D4 = { name: 'D · real + teto + chão (N2 ≥ 24, N3 ≤ 20)', cm: [20, 15, 10], cap: [94, 63, 20], floor: [28, 24, 12] };                       // drawn pt under which the icon mark becomes a dot (recommended threshold)
const PNG = { royal_government: 'IconRoyal_Government', religious: 'IconReligious', military: 'IconMilitary', residential: 'IconNobel_PrivateResidence', economic: 'IconIndustry_Trade', infrastructure: 'IconInfrastructures', squares_landscape: 'IconAnchor' };
M.I.clockf = 'M18.5 9.5A7 7 0 1 0 19 13M19.5 5v4.5H15M12 8.5V12l2.5 1.6';
const PAT = { damaged: [10, .7], ruin: [15, .6], lost: [22, .5] };
const TAG = { lost: '−1755', building: '1147–', future: '1790', after: '1790' };
// the contour: solid (stands), dashes (damaged / ruin / lost), thin wave (not known), none (being built, still to come)
function ring(line, d, lvl, col) {
  if (!line) return '';
  const sw = Math.max(1.8, d * .075), wave = line === 'wave';
  const w = wave ? Math.max(1.2, sw * .6) : sw;
  const r = lvl === 3 ? d / 2 + 3.2 : d / 2 - w / 2 - .4, S = 2 * r + w + 10, c = S / 2;
  const under = lvl === 3 ? 'stroke="#fff" opacity=".85"' : '';
  let shape;
  if (wave) {
    const k = Math.max(8, Math.round(d / 4)), a = Math.max(.9, w * .7);
    let dd = ''; for (let i = 0; i <= 120; i++) { const t = i / 120 * 2 * Math.PI, rr = r + a * Math.sin(k * t); dd += (i ? 'L' : 'M') + (c + rr * Math.cos(t)).toFixed(2) + ' ' + (c + rr * Math.sin(t)).toFixed(2); }
    shape = s => `<path d="${dd}Z" ${s}/>`;
  } else if (line === 'solid') shape = s => `<circle cx="${c}" cy="${c}" r="${r}" ${s}/>`;
  else { const [n, dr] = PAT[line], st = 360 / n; shape = s => `<circle cx="${c}" cy="${c}" r="${r}" pathLength="360" stroke-dasharray="${st * dr} ${st * (1 - dr)}" ${s}/>`; }
  return `<svg class="ring" width="${S}" height="${S}">${lvl === 3 ? shape(`fill="none" stroke="#fff" stroke-width="${w + 2.2}" opacity=".85"`) : ''}${shape(`fill="none" stroke="${col}" stroke-width="${w}"`)}</svg>`;
}
const LINE4 = { standing: 'solid', after: 'solid', damaged: 'damaged', ruin: 'ruin', lost: 'lost', nodate: 'wave', building: null, future: null };
const LINE3 = { standing: null, after: null, damaged: 'damaged', ruin: 'ruin', lost: 'lost', nodate: 'dotted', building: null, future: 'dotted' };
function iconSvg(p, lk) {
  const c = CATS[p.cat], fill = `<path d="${M.I[c.icon]}" fill="var(--cattok)" fill-opacity=".35" stroke="none" transform="translate(.9 .9)"/>`;
  return `<svg class="ico" viewBox="0 0 24 24">${lk === 'fill' ? fill : ''}<path d="${M.I[c.icon]}"/></svg>`;
}
// o: {d, lvl, t, a, label, hit, year, name, nochev, lang: 'v4'|'v3', icons: 'vec'|'png'|'fill', iconMin, badge: 'ratio'|'fixed'}
window.MARK4 = function (p, o) {
  const d = o.d, lvl = o.lvl || p.lvl, t = o.t || 'standing', a = o.a || '', lang = o.lang || 'v4';
  const iconOn = lvl < 3 && d >= (o.iconMin == null ? ICON_MIN : o.iconMin);
  const dot = lvl === 3 || !iconOn;
  let cls = `mk ${dot ? 'l3' : 'l' + lvl} t-${t} ${a ? 'a-' + a : ''}`;
  const icon = !iconOn ? '' : o.icons === 'png' ? `<img class="png" src="../img/u/${PNG[p.cat]}.png">` : iconSvg(p, o.icons);
  let inner = `<div class="mface">${icon}</div>`;
  const line = lang === 'v3' ? LINE3[t] : (dot ? LINE3[t] : LINE4[t]);
  const col = a === 'sel' && !dot ? '#fff' : lang === 'v3' ? (t === 'nodate' ? '#71717A' : dot ? '#1d1a16' : 'var(--ink)') : (dot ? 'var(--cattok)' : 'var(--cattok)');
  if (line === 'dotted') inner += M.ringSvg('dotted', d, 3, lang === 'v3' && t === 'future' ? '#1E3A8A' : col);
  else inner += ring(line, d, dot ? 3 : lvl, col);
  const bsz = o.badge === 'fixed' ? 17 : Math.round(Math.max(15, d * .36));
  const badgeOk = o.badge === 'fixed' || !dot;
  const bst = `style="width:${bsz}px;height:${bsz}px"`;
  if (badgeOk) {
    if (t === 'nodate') inner += `<i class="badge q" ${bst}>?</i>`;
    if (t === 'building') inner += `<i class="badge build" ${bst}>${ico('crane')}</i>`;
    if (t === 'future') inner += `<i class="badge fut" ${bst}>${ico('clockf')}</i>`;
  }
  if (a === 'target') inner += `<i class="badge flag">${ico('flag')}</i>`;
  const tg = (o.year || TAG[t] || '').trim(), hasLab = o.label && o.label !== 'none', tcls = t === 'after' ? 'after' : t === 'future' ? 'fut' : '';
  if (tg && !hasLab) inner += `<i class="ytag ${tcls}">${tg}</i>`;
  const yt = tg && hasLab ? `<span class="yt ${tcls === 'fut' ? 'plan' : tcls}">${tg}</span>` : '';
  if (o.hit) inner += `<i class="hit" style="width:${Math.max(44, d)}px;height:${Math.max(44, d)}px"></i>`;
  const nm = o.name || p.name;
  if (o.label === 'plate') inner += `<div class="plate">${nm}${yt}</div>`;
  else if (o.label === 'chip' || o.label === 'chipL') inner += `<div class="lchip ${o.label === 'chipL' ? 'left' : ''} ${o.nochev ? 'noch' : ''}">${nm}${yt}${o.nochev ? '' : `<span class="chev">${ico('chev')}</span>`}</div>`;
  return `<div class="${cls}" style="--d:${d}px;${M.catVars(p)}">${inner}</div>`;
};

// ---- legend: «Through time» rows in the v4 language ----
M.LEG.time = () => {
  const c = P('se_de_lisboa'), sw = (o) => `<span class="sw">${window.MARK4(c, Object.assign({ d: 30, lvl: 1, year: ' ' }, o))}</span>`;
  return [['standing', 'Standing', 'full line in its colour'], ['building', 'Being built or repaired', 'no line, crane sign'], ['damaged', 'Damaged', 'long dashes'], ['ruin', 'Ruin', 'medium dashes'], ['lost', 'Lost', 'short dashes, faded, the year it went'], ['nodate', 'Not known', 'thin wavy line and ?'], ['future', 'Still to come', 'faded, clock sign, the year it is built']]
    .map(([t, n, s]) => `<div class="lr">${sw({ t })}<span class="tx">${n}${TAG[t] ? ` <span class="tg2 ${t === 'future' ? 'plan' : ''}">${TAG[t]}</span>` : ''}<small>${s}</small></span></div>`).join('');
};
M.LEG.size = () => `<div class="lr"><span class="sw">${window.MARK4(P('castelo_de_sao_jorge'), { d: 32, lvl: 1 })}</span><span class="tx">Main landmark<small>its real size on the wall</small></span></div><div class="lr"><span class="sw">${window.MARK4(P('sao_vicente_de_fora'), { d: 26, lvl: 2 })}</span><span class="tx">Landmark</span></div><div class="lr"><span class="sw">${window.MARK4(P('limoeiro'), { d: 14, lvl: 3 })}</span><span class="tx">Detail · a dot<small>its name shows when you come close</small></span></div>`;

// ---- a table on the wall photo: rows = states, cols = marks ----
function table(look, f, rows, cols, o) {
  o = o || {};
  const scr = el(`<div class="screen lk-${look}" style="width:${f.W}px;height:${f.H}px"></div>`);
  scr.innerHTML = `<div class="plaster"></div><div class="band" style="left:-200px;top:0;width:${f.W + 900}px;height:${f.H}px;background-image:url(${o.bg || 'file:///C:/Users/franc/Desktop/TileStories/proj_guides/domains/markers/study/mockups/assets/wall_hi.jpg'});background-size:cover;filter:brightness(.92)"></div><div class="world"></div>`;
  const w = scr.querySelector('.world'), X0 = o.x0 || 210, noteX = o.noteX;
  cols.forEach(c => w.insertAdjacentHTML('beforeend', `<div class="cellh" style="left:${c.x}px;top:8px">${c.h}</div>`));
  let y = 44;
  for (const r of rows) {
    if (r.sec) { w.insertAdjacentHTML('beforeend', `<div class="spec-lbl" style="left:10px;top:${y}px;background:#1d1a16;color:#fff;font-size:11px;letter-spacing:.08em;text-transform:uppercase">${r.sec}</div>`); y += 26; continue; }
    const rh = r.h || 58, cy = y + rh / 2;
    w.insertAdjacentHTML('beforeend', `<div class="rowh g" style="left:10px;top:${cy - 14}px;width:${X0 - 22}px;overflow:hidden">${r.label}</div>`);
    if (noteX && r.note) w.insertAdjacentHTML('beforeend', `<div class="note g" style="left:${noteX}px;top:${cy - 14}px;width:${f.W - noteX - 10}px">${r.note}</div>`);
    for (const c of cols) {
      const html = c.cell(r, look);
      if (!html) continue;
      const e = el(html); if (e.classList.contains('mk') || e.classList.contains('cl')) { e.style.left = c.x + 'px'; e.style.top = cy + 'px'; } else { e.style.left = c.x - 40 + 'px'; e.style.top = cy - 10 + 'px'; }
      w.appendChild(e);
    }
    y += rh;
  }
  return scr;
}
const CAT_IDS = { royal_government: 'castelo_de_sao_jorge', religious: 'se_de_lisboa', military: 'forte_de_sao_joao', residential: 'casa_das_carnes', economic: 'alfandega_das_sete_casas', infrastructure: 'chafariz_de_apolo', squares_landscape: 'terreiro_do_trigo' };
const catP = k => Object.assign({}, P(CAT_IDS[k]) || {}, { cat: k });
const STATES = [
  { sec: 'No tempo · quanto do lugar está de pé no ano escolhido' },
  { t: 'standing', label: 'De pé · intacto', note: 'contorno cheio na cor da categoria' },
  { t: 'building', label: 'Em obra / reparação', note: 'sem linha + selo grua + ano de início' },
  { t: 'damaged', label: 'Danificado', note: 'traço longo' },
  { t: 'ruin', label: 'Ruína', note: 'traço médio' },
  { t: 'lost', label: 'Perdido', note: 'traço curto + meio transparente + «−ano»' },
  { t: 'nodate', label: 'Não se sabe', note: 'linha fina ondulada + «?» (data ou dano não conhecidos)' },
  { t: 'future', label: 'A construir no futuro', note: 'meio transparente + selo relógio ↻ + ano (= «planeado»)' },
  { t: 'after', label: 'Depois do painel', note: 'contorno cheio + ano a azul' },
  { sec: 'Atenção · o que a app te mostra agora' },
  { a: 'sel', label: 'Escolhido', note: 'face cheia na cor; sem véu na parede' },
  { a: 'feat', label: 'Em destaque (Guia)', note: 'brilho dourado a respirar: o único efeito em ciclo' },
  { a: 'hit', label: 'Resultado / período', note: 'aro dourado por fora; o contorno fica' },
  { a: 'target', label: 'Alvo de jogo', note: 'aro dourado + bandeira' },
  { a: 'off', label: 'Fora do filtro', note: 'esbatido, sem nome' }
];
const SHORT = { royal_government: 'Royal', religious: 'Relig.', military: 'Milit.', residential: 'Resid.', economic: 'Trade', infrastructure: 'Water', squares_landscape: 'Squares' };
const LOOKN = { pl: 'Premium claro', pd: 'Premium escuro', ql: 'Playful claro', qd: 'Playful escuro' };
function statesTable(look, lang, icons) {
  const keys = Object.keys(CATS), x0 = 200;
  const cols = keys.map((k, i) => ({ x: x0 + 26 + i * 56, h: SHORT[k], cell: r => window.MARK4(catP(k), { d: 40, lvl: 1, t: r.t, a: r.a, lang, icons: icons || (look[0] === 'q' ? 'fill' : 'vec') }) }));
  const xn = x0 + 26 + keys.length * 56;
  cols.push({ x: xn + 14, h: 'N2', cell: r => window.MARK4(catP('religious'), { d: 30, lvl: 2, t: r.t, a: r.a, lang, icons: look[0] === 'q' ? 'fill' : 'vec' }) });
  cols.push({ x: xn + 66, h: 'N3', cell: r => window.MARK4(catP('military'), { d: 14, lvl: 3, t: r.t, a: r.a, lang }) });
  return table(look, { W: 1180, H: 44 + 13 * 58 + 2 * 26 + 14 }, STATES, cols, { x0, noteX: xn + 104 });
}
// ---- categories: Unity PNG vs the icon registry's vector (Premium stroke, Playful filled stamp) ----
function iconsSheet(look) {
  const keys = Object.keys(CATS), rows = [{ k: 'png', label: 'PNG (Unity hoje)' }, { k: 'vec', label: 'Vetor · traço' }, { k: 'fill', label: 'Vetor · cheio (Playful)' }];
  const cols = keys.map((k, i) => ({ x: 200 + 30 + i * 48, h: SHORT[k], cell: r => window.MARK4(catP(k), { d: 40, lvl: 1, icons: r.k }) }));
  keys.forEach((k, i) => cols.push({ x: 200 + 30 + keys.length * 48 + 20 + i * 34, h: i ? '' : '28 pt', cell: r => window.MARK4(catP(k), { d: 28, lvl: 2, icons: r.k }) }));
  return table(look, { W: 900, H: 44 + 3 * 54 + 10 }, rows.map(r => Object.assign(r, { h: 54 })), cols, { x0: 200 });
}
// ---- real-scale panel (App tab demo page «Marcador da parede»): every mark at its drawn size, rule D, phone 390 pt ----
function scalePanel(look, mode) {
  const ds = [.7, 1, 2, 4, 6], rows = ds.map(d => ({ d, label: `d = ${String(d).replace('.', ',')} m`, h: 104 }));
  const sz = (l, d) => Math.round(M.sizeOf(mode === 'old' ? 'D' : 'D4', l, d, 390).pt);
  const old = mode === 'old';
  const cols = [
    { x: 250, h: 'N1', cell: r => window.MARK4(catP('royal_government'), { d: sz(1, r.d), lvl: 1, t: 'building', iconMin: old ? 0 : null, badge: old ? 'fixed' : 'ratio', year: ' ' }) },
    { x: 360, h: 'N2', cell: r => window.MARK4(catP('religious'), { d: sz(2, r.d), lvl: 2, t: 'nodate', iconMin: old ? 0 : null, badge: old ? 'fixed' : 'ratio' }) },
    { x: 450, h: old ? 'N3 (com ícone)' : 'N3', cell: r => old ? window.MARK4(catP('military'), { d: sz(3, r.d), lvl: 2, iconMin: 0, t: 'nodate', badge: 'fixed' }) : window.MARK4(catP('military'), { d: sz(3, r.d), lvl: 3, t: 'nodate' }) },
    { x: 530, h: '+N (LOD)', cell: r => `<div class="cl" style="width:${Math.max(20, Math.min(sz(2, r.d), 32))}px;height:${Math.max(20, Math.min(sz(2, r.d), 32))}px">+3</div>` },
    { x: 640, h: 'pt desenhados', cell: r => `<div class="note g" style="width:150px">${sz(1, r.d)} · ${sz(2, r.d)} · ${sz(3, r.d)}</div>` }
  ];
  const scr = table(look, { W: 760, H: 44 + ds.length * 104 + 6 }, rows, cols, { x0: 170 });
  return scr;
}
window.MK4 = { statesTable, iconsSheet, scalePanel, table, catP, LOOKN, ICON_MIN };
})();
