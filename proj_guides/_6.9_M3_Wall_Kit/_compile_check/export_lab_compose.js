// Throwaway: runs the Lab's own On-tap composer (src/world/on-tap-compose.js, whole, in a Node sandbox with stubs for the page; read only),
// the pieces of src/world/on-tap.js the kit ports (tapPictureCrop, tapClampFlat, tapDepth, tapExit), the theme's colour maths and the frame
// guard (src/core/effects.js), and writes what they answer as Tests/EditMode/LabComposeExpected.cs, so OnTapComposeRule, OnTapRouteRule,
// OnTapArcRule, OnTapBunchRule, OnTapScrimRule, OnTapDepthRule, OnTapPictureRule, OnTapSpotRule.Clamp, OnTapRowRule, OnTapExitRule and
// EffectGuardRule are checked against the Lab itself: the registries and recipes as data, a digest of every Body x Layers x Picture x
// Buttons place x Line x Sub-buttons x Lift on the 12 recipes at 390 and 844 pt with the roles told apart or not, the named warnings, the
// greyed options (tapOptionWhy), the cascades (tapCascade), the bunch on a fake page (tcpBunchFit), the ramp on planted pixels
// (tcpScrimFit), the depth (tapDepth), the crop, the clamp, the row's fit (tcpFit), the exit, the line's points, the arc's discs, the
// guard's steps. Take the COMMITTED Lab (git archive HEAD), never a working tree.
// Usage: node export_lab_compose.js <lab src folder> <kit folder> <lab commit>. Never copied into Unity.
const fs = require('fs'), path = require('path'), vm = require('vm'), crypto = require('crypto');
const SRC = process.argv[2], KIT = process.argv[3], COMMIT = process.argv[4] || '?';
const rd = f => fs.readFileSync(path.join(SRC, f), 'utf8');
const compSrc = rd('world/on-tap-compose.js'), tapSrc = rd('world/on-tap.js'), fx = rd('core/effects.js'), theme = rd('core/theme.js'),
  css = rd('world/on-tap-compose.css');
const pick = (src, re, what) => { const m = re.exec(src); if (!m) throw new Error('not found: ' + what); return m[0]; };
// a top-level function: its first line and every indented line after it
const fn = (src, name) => { const ls = src.split('\n'), i = ls.findIndex(l => l.startsWith('function ' + name + '(')); if (i < 0) throw new Error('not found: ' + name);
  const o = [ls[i]]; for (let j = i + 1; j < ls.length && /^\s/.test(ls[j]); j++) o.push(ls[j]); return o.join('\n'); };
const line = (src, re, what) => pick(src, re, what);

// ----- a fake page: boxes with classes, offsets and the few selectors the Lab's fit functions use -----
class El {
  constructor(o = {}) {
    Object.assign(this, { cls: new Set(o.cls || []), kids: [], parent: null, w: o.w || 0, h: o.h || 0, x: o.x || 0, y: o.y || 0, attrs: o.attrs || {}, o });
    const st = {}; st.setProperty = (k, v) => { st[k] = v; }; this.style = st; this.dataset = {};
    this.classList = { contains: c => this.cls.has(c), add: (...c) => c.forEach(z => this.cls.add(z)), remove: (...c) => c.forEach(z => this.cls.delete(z)) };
  }
  add(k) { k.parent = this; this.kids.push(k); return k; }
  get offsetWidth() { return this.w; } get offsetHeight() { return typeof this.h === 'function' ? this.h(this) : this.h; }
  get offsetLeft() { return this.x; } get offsetTop() { return this.y; } get offsetParent() { return this.parent; } get parentElement() { return this.parent; }
  get scrollWidth() { return this.o.sw(this); } get clientWidth() { return this.o.cw; } get firstChild() { return null; }
  getBoundingClientRect() { return this.o.rect(this); }
  insertBefore() {} insertAdjacentHTML() {} remove() {}
  all() { const o = [], walk = e => e.kids.forEach(k => { o.push(k); walk(k); }); walk(this); return o; }
  querySelectorAll(sel) { const ps = sel.split(',').map(s => s.trim()); return this.all().filter(e => ps.some(p => matchSel(e, p, this))); }
  querySelector(sel) { return this.querySelectorAll(sel)[0] || null; }
}
function matchOne(e, c) {
  const nots = [], attrs = [];
  c = c.replace(/:not\(([^)]*)\)/g, (_, x) => { nots.push(x); return ''; }).replace(/\[([\w-]+)="([^"]*)"\]/g, (_, k, v) => { attrs.push([k, v]); return ''; });
  return c.split('.').filter(Boolean).every(x => e.cls.has(x)) && attrs.every(([k, v]) => e.attrs[k] === v) && nots.every(n => !matchOne(e, n));
}
function matchSel(e, sel, root) {
  if (sel.startsWith(':scope >')) return e.parent === root && matchOne(e, sel.slice(8).trim());
  const segs = sel.split(/\s+/).filter(s => s !== '>'); if (!matchOne(e, segs[segs.length - 1])) return false;
  let i = segs.length - 2, a = e.parent; while (i >= 0 && a) { if (matchOne(a, segs[i])) i--; a = a.parent; } return i < 0;
}

const nop = () => {};
const ctx = { Math, JSON, Object, Array, String, Number, isNaN, parseFloat, D: { app: { onTap: {} }, wall: { plane: { w: 1000, h: 600 } } }, ui: { tap: null }, TAP_ROW_MAX: 5,
  scopeDeclare: nop, scopeFull: () => [], on: nop, ph: { addEventListener: nop, offsetWidth: 390, classList: { contains: () => false }, getBoundingClientRect: () => ({ left: 0, top: 0, width: 390 }) },
  document: { addEventListener: nop, createElement: () => new El() }, performance: { now: () => 0 }, themeVar: () => '', favOn: () => false, actionRole: () => '',
  compHtml: () => '', uiIcon: () => '', esc: x => x, TXT: x => x, themeMode: () => 'light', profileNow: () => ({ text: 'm' }), P: { profile: { style: 'premium' } },
  placeById: () => ({ id: 'p' }), placeBox: () => ({ x0: 400, y0: 200, x1: 460, y1: 280 }), themeCss: x => x, getComputedStyle: e => ({ color: e.o.color, marginTop: e.o.mt }),
  camGeom: () => ({ dw: 390 }), modelWallCm: () => 8, camFlat: () => true, camFocal: () => 800, setTimeout: nop, motionNow: () => ({ reduce: false }), motionMs: () => 170 };
vm.createContext(ctx);
vm.runInContext(compSrc, ctx);
vm.runInContext([line(rd('core/profile.js'), /var TEXT_STEPS=[^\n]*/, 'TEXT_STEPS'), line(rd('components/ds-scenes.js'), /function themeRgbaCss\([^\n]*/, 'themeRgbaCss'),
  line(rd('world/labels.js'), /function lbClamp\([^\n]*/, 'lbClamp'), ...['themeLin', 'themeGamma', 'themeLum', 'themeOver', 'themeContrast'].map(k => fn(theme, k)),
  line(tapSrc, /var TAP_SCALE=[^\n]*/, 'TAP_SCALE'), line(tapSrc, /var TAP_PIC_UNITS_PX=[^\n]*/, 'TAP_PIC_UNITS_PX'),
  ...['tapPictureCrop', 'tapClampFlat', 'tapDepth', 'tapExit', 'tapGone'].map(k => fn(tapSrc, k)),
  pick(fx, /var EFFECT_GUARD_ORDER=[^\n]*/, 'EFFECT_GUARD_ORDER'), pick(fx, /function frameGuardStep\([\s\S]*?return o\}/, 'frameGuardStep'),
  pick(fx, /function effectGuardForm\([^\n]*/, 'effectGuardForm')].join('\n'), ctx);
const R = s => vm.runInContext(s, ctx);
const PARTS = R('TAP_PARTS'), ORDER = R('TAP_PART_ORDER'), RECIPES = R('TAP_RECIPES'), DECL = R('TAP_DECL');
const resolve = (r, o, w, roles) => R('tapComposeResolve')(r, o, { width: w, roles });
const q = s => s == null ? 'null' : '"' + String(s).replace(/\\/g, '\\\\').replace(/"/g, '\\"') + '"';
const n = v => (Math.round(v * 1e6) / 1e6).toString();
const nums = a => 'new double[] { ' + a.map(n).join(', ') + ' }';
const needStr = x => x.any ? 'any(' + x.any.map(needStr).join('|') + ')' : x.env ? (x.eq != null ? x.env + '=' + x.eq : x.env + '>=' + x.min) : x.part + (x.not ? '!' + x.not.join(',') : '=' + x.in.join(','));
const overStr = o => Object.entries(o).map(([a, b]) => a + '=' + b).join(',');
const opt = k => PARTS[k].opts.map(o => o.key);
const planStr = x => ORDER.map(k => x.plan[k]).join(',');

// ----- the digest: every pickable combination on every recipe, both widths, the roles told apart or not, in the C# test's order -----
let h = 2166136261 >>> 0, count = 0; const warnCount = {}, unusedCount = {};
const feed = s => { for (let i = 0; i < s.length; i++) { h ^= s.charCodeAt(i); h = Math.imul(h, 16777619) >>> 0; } };
for (const r of RECIPES) for (const width of [390, 844]) for (const roles of [true, false]) for (const body of opt('body')) for (const layers of opt('layers'))
  for (const picture of opt('picture')) for (const place of opt('place')) for (const line of opt('line')) for (const sub of opt('sub')) for (const lift of opt('lift')) {
    const x = resolve(r.key, { body, layers, picture, place, line, sub, lift }, width, roles);
    feed(r.key + '|' + width + '|' + roles + '|' + planStr(x) + '|' + x.warns.map(w => w.text).join(';') + '|' + x.unused.join(',') + '\n'); count++;
    x.warns.forEach(w => warnCount[w.text] = (warnCount[w.text] || 0) + 1); x.unused.forEach(u => unusedCount[u] = (unusedCount[u] || 0) + 1);
  }

// ----- the named warnings: recipe, overrides, width, roles -----
const named = [['balloon', { line: 'none' }, 390, true], ['plaque', { place: 'arc', marker: 'hide' }, 390, true], ['constellation', {}, 390, true], ['constellation', {}, 820, true],
  ['plaque', { body: 'none' }, 390, true], ['plaque', { body: 'sheet', line: 'spring' }, 390, true], ['plaque', { body: 'cardonly' }, 844, false],
  ['plaque', { picture: 'arch', body: 'balloon' }, 390, true], ['ring', { sub: 'inline', body: 'none' }, 390, true], ['plaque', { layers: 'pyramid', look: 'glass' }, 390, true],
  ['nosuch', {}, 390, true], ['plaque', { body: 'recipe' }, 390, true], ['fan', {}, 390, true], ['fan', {}, 390, false], ['fan', { tint: 'story' }, 390, false],
  ['balloon', { tint: 'guide' }, 390, true], ['plaque', { lift: 'layered' }, 390, true], ['plaque', { lift: 'layered', picture: 'piece' }, 390, true],
  ['ring', { look: 'chips' }, 390, true], ['balloon', { look: 'chips' }, 390, true], ['plaque', { body: 'lectern', layers: 'fan', lift: 'layered' }, 844, true],
  ['bubble', { route: 'around', line: 'none', body: 'card' }, 390, true], ['signpost', { route: 'around' }, 390, true], ['constellation', { body: 'balloon' }, 390, true]];

// ----- the greyed options: every option on six plans (tapOptionWhy; the width ignored) -----
const whyPlans = [['plaque', {}, 390, true], ['balloon', {}, 390, true], ['fan', {}, 390, false], ['plaque', { body: 'none' }, 390, true],
  ['plaque', { body: 'sheet' }, 390, true], ['ring', {}, 844, true], ['signpost', { line: 'none' }, 390, true]];
const optionWhy = R('tapOptionWhy');
const whyOut = whyPlans.map(([r, o, w, roles]) => { const x = resolve(r, o, w, roles), env = { width: w, roles };
  return [r, overStr(o), String(w), String(roles), ORDER.map(k => PARTS[k].opts.map(d => k + '.' + d.key + '=' + optionWhy(k, d.key, x.plan, env)).join(';')).join(';')]; });

// ----- the cascades: every Body on every recipe (roles told apart and not) and picked scenes with several overrides -----
const cascade = R('tapCascade');
const casc = [];
for (const r of RECIPES) for (const roles of [true, false]) for (const body of opt('body')) casc.push([r.key, { body }, 390, roles]);
casc.push(['plaque', { body: 'balloon', picture: 'arch' }, 390, true], ['plaque', { body: 'none', place: 'inbody', sub: 'inline' }, 390, true],
  ['fan', { body: 'signpost', tint: 'story' }, 390, true], ['ring', { body: 'balloon', sub: 'inline' }, 390, true], ['plaque', { body: 'sheet', line: 'spring' }, 390, true],
  ['ring', { place: 'inbody', sub: 'ringturn' }, 390, true], ['constellation', {}, 390, true], ['balloon', { tint: 'story', body: 'plaque' }, 390, false],
  ['plaque', { lift: 'layered', body: 'card' }, 390, true], ['fan', { body: 'lectern' }, 390, true], ['plaque', { picture: 'nosuch', body: 'card' }, 390, true],
  ['balloon', { body: 'card', look: 'minis', picture: 'round' }, 390, true], ['fan', { body: 'bubble', tint: 'media', lift: 'layered' }, 844, true]);
const cascOut = casc.map(([r, o, w, roles]) => { const x = cascade(r, o, { width: w, roles });
  return [r, overStr(o), String(w), String(roles), overStr(x.over), x.changes.map(c => c.part + ':' + c.from + '>' + c.to).join(',')]; });

// ----- the bunch (tcpBunchFit) on a fake page: n buttons (Media the 4th), the picture balloon, Media's kinds -----
const B = DECL.bunch;
function bunchScene(name, nb, ball, land, big, pic, kinds) {
  ctx.ui.tap = { land, media: kinds > 0 }; ctx.profileNow = () => ({ text: big ? 'xl' : 'm' });
  const f = new El({ cls: ['tcp'] }), bu = f.add(new El({ cls: ['tcp-bunch'] })), cw = ball ? 150 : 240, ch = ball ? 170 : 130, items = [];
  const core = bu.add(new El({ cls: ['tcp-bunch__core'], w: cw, h: ch }));
  const mk = (kind, w, hh, bx, by, bw, bh, media) => { const it = bu.add(new El({ cls: ['tcp-bunch__item'].concat(kind ? ['tcp-bunch__item--' + kind] : []), w, h: hh }));
    it.add(new El({ cls: [kind === 'pic' ? 'tcp-piece' : 'tcp-mini__ball'], x: bx, y: by, w: bw, h: bh, attrs: media ? { 'data-tapact': 'media' } : {} }));
    items.push({ it, kind, w, h: hh, bx, by, bw, bh, media }); };
  for (let i = 0; i < nb; i++) { const z = B.sizes[i % B.sizes.length], bw = Math.round(48 * z), bh = Math.round(56 * z); mk('', bw + 16, bh + 22, 8, 0, bw, bh, i === 3); }
  if (pic) mk('pic', 58, 58, 0, 0, 58, 58, false);
  for (let j = 0; j < kinds; j++) mk('kind', 50, 62, 7, 0, 36, 42, false);
  R('tcpBunchFit')(f, { body: ball ? 'balloon' : 'card' });
  const px = s => parseFloat(s);
  return { name, ball, land, big, cw, ch, items: items.map(t => ({ kind: t.kind, w: t.w, h: t.h, bx: t.bx, by: t.by, bw: t.bw, bh: t.bh, media: t.media,
      at: [px(t.it.style.left), px(t.it.style.top)], hub: t.it.cls.has('tcp-bunch__item--hub'), gone: t.it.cls.has('tcp-bunch__gone') })),
    core: [px(core.style.left), px(core.style.top)], size: [px(bu.style.width), px(bu.style.height)] };
}
const bunchOut = [];
for (let nb = 1; nb <= 5; nb++) for (const [tag, land, big] of [['portrait', false, false], ['landscape', true, false], ['xl', false, true]])
  bunchOut.push(bunchScene('balloon_' + nb + '_' + tag, nb, true, land, big, false, 0));
bunchOut.push(bunchScene('panel_3', 3, false, false, false, false, 0), bunchScene('panel_5', 5, false, false, false, false, 0),
  bunchScene('balloon_4_pic', 4, true, false, false, true, 0), bunchScene('balloon_4_pic_landscape', 4, true, true, false, true, 0), bunchScene('panel_4_pic', 4, false, false, false, true, 0),
  bunchScene('bloom_portrait', 4, true, false, false, true, 4), bunchScene('bloom_landscape', 4, true, true, false, true, 4), bunchScene('bloom_xl', 4, true, false, true, true, 4),
  bunchScene('bloom_xl_no_pic', 4, true, false, true, false, 4), bunchScene('bloom_panel', 4, false, false, false, false, 4), bunchScene('bloom_hub_the_picture', 2, true, false, false, true, 3),
  bunchScene('bloom_one_kind', 5, true, false, false, false, 1));
ctx.ui.tap = null; ctx.profileNow = () => ({ text: 'm' });
// the tie points on a main string (tcpTieAt)
const tieAt = R('tcpTieAt'), mainString = [{ x: 100, y: 400 }, { x: 120, y: 330 }, { x: 150, y: 260 }, { x: 160, y: 200 }];
const tieOut = [0, 16, 26, 34, 60, 98, 130, 400].map(d => [d, tieAt(mainString, d)]);

// ----- the ramp (tcpScrimFit) on planted pixels: three pictures x the two Modes, and Fan-out on a landscape band -----
const W0 = 40, H0 = 30;
const pics = {
  dark: (x, y) => [40 + (x * 3) % 50, 35 + (y * 2) % 40, 30 + (x + y) % 30],
  light: (x, y) => [200 + x % 40, 190 + y % 50, Math.min(255, 170 + (x * y) % 60)],
  mixed: (x, y) => ((x >> 2) + (y >> 2)) % 2 ? [230, 220, 200] : [50, 60, 80] };
const inksOf = { light: ['rgb(31, 27, 24)', 'rgb(87, 80, 72)', 'rgb(120, 60, 30)'], dark: ['rgb(250, 246, 240)', 'rgb(214, 208, 200)'] };
const rampTone = R('tcpRampTone');
const scrimOut = [];
for (const [pk, mode, land] of [['dark', 'light', false], ['dark', 'dark', false], ['light', 'light', false], ['light', 'dark', false], ['mixed', 'light', false], ['mixed', 'dark', false], ['mixed', 'dark', true]]) {
  const data = new Uint8ClampedArray(W0 * H0 * 4); for (let y = 0; y < H0; y++) for (let x = 0; x < W0; x++) { const c = pics[pk](x, y), o = (y * W0 + x) * 4; data[o] = c[0]; data[o + 1] = c[1]; data[o + 2] = c[2]; data[o + 3] = 255; }
  const S = R('TCP_SCRIM'); S.data = data; S.w = W0; S.h = H0; S.cache = {}; ctx.D.wall.plane = { w: W0 * 25, h: H0 * 25 }; ctx.placeBox = () => ({ x0: 300, y0: 200, x1: 420, y1: 330 });
  ctx.themeMode = () => mode; ctx.ui.tap = { id: 'p' }; let cap = null; ctx.tcpRampTone = (smp, kind) => { const t = rampTone(smp, kind); cap = { smp, kind, t }; return t; };
  const f = new El({ cls: ['tcp', 'tcp--p-bleed'].concat(land ? ['tcp--land', 'tcp--ly-fan'] : []) }), bl = f.add(new El({ cls: ['tap-bleed'] }));
  bl.add(new El({ cls: ['tap-bleed__pic'], w: land ? 560 : 300, h: land ? 260 : 380 })); const wd = f.add(new El({ cls: ['tcp-words'], x: 230, y: 210 }));
  inksOf[mode].forEach((c, i) => wd.add(new El({ cls: [['tcp-title', 'tcp-lede', 'tcp-eye'][i]], color: c })));
  R('tcpScrimFit')(f); const c0 = Object.values(S.cache)[0];
  const stops = [...f.style['--tcp-ramp'].matchAll(/transparent\) ([\d.]+)(px|%)/g)].map((m, i) => [+m[1], m[2]]),
    alphas = [...f.style['--tcp-ramp'].matchAll(/tint\) ([\d.]+)%/g)].map(m => +m[1]);
  scrimOut.push({ name: pk + '_' + mode + (land ? '_landscape' : ''), mode, land, y0: land ? 230 : 210, extent: land ? 560 : 380, inks: inksOf[mode].map(s => R('themeRgbaCss')(s)),
    smp: cap.smp.map(v => v.slice(0, 3)), kind: cap.kind, tint: cap.t, a: c0.a, ground: c0.ground.slice(0, 3), stops: stops.map((s, i) => [s[1] === '%' ? -1 : s[0], alphas[i]]) });
}
ctx.tcpRampTone = rampTone; ctx.themeMode = () => 'light'; ctx.ui.tap = null; ctx.D.wall.plane = { w: 1000, h: 600 };

// ----- the depth (tapDepth): a float of 280 x 300 at (50, 100) whose seen box grows by g px a px of z; band 8..382 x 60..780 -----
ctx.tapBand = () => ({ x0: 8, y0: 60, x1: 382, y1: 780 });
const depthOut = [];
for (const [lift, g, yaw, facing] of [['flat', 0.5, 20, 'wall'], ['lifted', 0.5, 20, 'wall'], ['lifted', 2, 20, 'wall'], ['lifted', 4, 20, 'wall'], ['lifted', 100, 20, 'wall'],
  ['layered', 0.5, 20, 'wall'], ['layered', 2, 20, 'wall'], ['layered', 4, 20, 'wall'], ['layered', 100, 20, 'wall'], ['lifted', 0.5, 45, 'wall'], ['layered', 0.5, -45, 'wall'],
  ['lifted', 0.5, -60, 'phone'], ['lifted', 0.5, 0, 'wall'], ['flat', 0.5, 45, 'phone']]) {
  ctx.ui.tap = { spot: {} }; ctx.ui.camYaw = yaw; ctx.themeVar = k => ({ '--ts-lean': '0.5', '--ts-lean-max': '25', '--ts-ontap-recess': '0' })[k] || '';
  const zOf = e => { const m = /translateZ\(([-\d.]+)px\)/.exec(e.style.transform || ''); return m ? +m[1] : 0; };
  const f = new El({ cls: ['tcp'], w: 280, rect: e => { const z = lift === 'layered' ? zOf(btns) : zOf(e); return { left: 50 - z * g, top: 100 - z * g, width: 280 + 2 * z * g, height: 300 + 2 * z * g }; } });
  f.add(new El({ cls: ['tcp-plate--pic'] })); f.add(new El({ cls: ['tcp-plate--words'] })); const btns = f.add(new El({ cls: ['tcp-plate--btns'] }));
  const joint = R('tapDepth')(new El(), f, { b: { x: 50, y: 100, w: 280, h: 300 } }, { x: 0, y: 0 }, 1, { lift, facing, body: 'card' }), d = ctx.ui.tap.spot.depth;
  depthOut.push({ lift, g, yaw, facing, joint, z: d ? d.px : 0, want: d ? d.want : 0, lean: d ? -d.lean : 0, hinge: ctx.ui.tap.spot.hinge,
    pieces: lift === 'layered' ? f.kids.map(zOf) : [] });
}
ctx.ui.tap = null; ctx.ui.camYaw = 0; ctx.themeVar = () => '';

// ----- the picture's crop (tapPictureCrop): the place's box, the frame, the wall plane -----
const cropOut = [[[400, 200, 460, 280], 300, 380, 1000, 600], [[400, 200, 460, 280], 560, 260, 1000, 600], [[10, 10, 30, 30], 58, 58, 1000, 600], [[900, 500, 990, 590], 300, 200, 1000, 600],
  [[100, 100, 700, 500], 300, 380, 1000, 600], [[0, 0, 1000, 600], 800, 100, 1000, 600], [[480, 280, 520, 320], 2000, 3000, 1000, 600], [[480, 280, 520, 320], 40, 40, 1000, 600], [[480, 280, 520, 320], 600, 400, 1000, 600]]
  .map(([b, w, hh, pw, ph]) => { ctx.placeBox = () => ({ x0: b[0], y0: b[1], x1: b[2], y1: b[3] }); ctx.D.wall.plane = { w: pw, h: ph }; return { b, w, h: hh, pw, ph, c: R('tapPictureCrop')({}, w, hh) }; });
ctx.D.wall.plane = { w: 1000, h: 600 };

// ----- the clamp (tapClampFlat): from the front (lbClamp), and turned through a planted pose (seen = 1.1 x + 5, 0.9 y - 3) -----
const seen = b => ({ x: 1.1 * b.x + 5, y: 0.9 * b.y - 3, w: 1.1 * b.w, h: 0.9 * b.h });
const clampOut = [];
for (const flat of [true, false]) for (const b of [[100, 200, 200, 150], [-30, 200, 200, 150], [300, 700, 200, 150], [100, 20, 200, 150], [0, 0, 500, 900], [350, 760, 100, 100]]) {
  ctx.camFlat = () => flat; ctx.tapSeenBox = seen; ctx.camProject = (x, y) => ({ x: 1.1 * x + 5, y: 0.9 * y - 3 }); ctx.camUnproject = (x, y) => ({ x: (x - 5) / 1.1, y: (y + 3) / 0.9 });
  const r = R('tapClampFlat')({ x: b[0], y: b[1], w: b[2], h: b[3] }); clampOut.push({ flat, b, r: [r.b.x, r.b.y, r.b.w, r.b.h], wall: r.wall, moved: r.moved });
}
ctx.camFlat = () => true; ctx.tapSeenBox = () => null; clampOut.push((() => { ctx.camFlat = () => false; const r = R('tapClampFlat')({ x: 100, y: 200, w: 200, h: 150 }); ctx.camFlat = () => true;
  return { flat: false, b: [100, 200, 200, 150], r: [r.b.x, r.b.y, r.b.w, r.b.h], wall: r.wall, moved: r.moved, behind: true }; })());

// ----- the row's fit and the clear picture (tcpFit, the balloon, the bunch, the pictures and the ramp left out) -----
const tcpFitLab = R('tcpFit'); ctx.tcpBunchFit = nop; ctx.tcpPicturesFit = nop; ctx.tcpScrimFit = nop;
const rowOut = [];
for (const [rowW, tightW, bodyW, floatH, margin, bleed, land] of [[300, 260, 320, 500, 120, true, false], [330, 300, 320, 500, 120, true, false], [330, 321, 320, 500, 120, true, false],
  [321, 300, 320, 800, 120, true, false], [400, 380, 320, 900, 150, true, false], [300, 260, 320, 900, 120, false, false], [300, 260, 320, 900, 120, true, true], [300, 260, 320, 760, 90, true, false]]) {
  const f = new El({ cls: ['tcp'].concat(bleed ? ['tcp--p-bleed'] : [], land ? ['tcp--land'] : []), h: floatH }), on = f.add(new El({ cls: ['tcp-plate--on'], h: 64 }));
  const rw = on.add(new El({ cls: ['tcp-row'], cw: bodyW, sw: e => e.cls.has('tcp-row--tight') ? tightW : rowW })), pc = f.add(new El({ cls: ['tcp-plate--words'] }));
  const pw = pc.add(new El({ cls: ['tcp-words'], mt: margin + 'px' }));
  tcpFitLab(f, { body: 'card' });
  rowOut.push({ rowW, tightW, bodyW, floatH, margin, bleed, land, fit: rw.cls.has('tcp-row--wrap') ? 'wrap' : rw.cls.has('tcp-row--tight') ? 'tight' : 'normal',
    pad: parseFloat(pc.style.paddingBottom), clear: pw.style.marginTop ? parseFloat(pw.style.marginTop) : margin });
}

// ----- the exit (tapExit; on-tap-compose.css tcpOut): at once for a button's action, Reduce Motion, no float -----
const exitKf = pick(css, /@keyframes tcpOut\{[^\n]*/, 'tcpOut'), exitShare = +/var\(--fx\) \* ([\d.]+)/.exec(exitKf)[1], exitScale = +/to\{[^}]*scale:([\d.]+)/.exec(exitKf)[1];
const exitOut = [[false, false, true], [true, false, true], [false, true, true], [false, false, false]].map(([now, reduce, float]) => {
  ctx.motionNow = () => ({ reduce }); let removed = false; const l = new El(); l.remove = () => { removed = true; }; if (float) l.add(new El({ cls: ['tap-float'] }));
  ctx.ph.querySelectorAll = () => []; R('tapExit')(l, now); return [now, reduce, float, removed]; });
ctx.motionNow = () => ({ reduce: false });

// ----- the line's points, the arc, the guard (unchanged since L2b) -----
const S = [
  ['straight_around_right_up', [100, 300], [260, 180], 'straight', 'around', [150, 200, 60, 120], 1, 12],
  ['string_around_right_up', [100, 300], [260, 180], 'string', 'around', [150, 200, 60, 120], 1, 12],
  ['spring_around_right_up', [100, 300], [260, 180], 'spring', 'around', [150, 200, 60, 120], 1, 12],
  ['pencil_direct_through', [100, 300], [260, 180], 'pencil', 'direct', [150, 200, 60, 120], 1, 12],
  ['rod_direct_through', [100, 300], [260, 180], 'rod', 'direct', [150, 200, 60, 120], 1, 12],
  ['straight_around_left_up', [300, 300], [120, 150], 'straight', 'around', [200, 180, 60, 150], 1, 27],
  ['straight_no_model', [100, 300], [260, 180], 'straight', 'around', null, 1, 12],
  ['spring_direct_no_model_scaled', [100, 300], [260, 180], 'spring', 'direct', null, 1.25, 15],
  ['straight_around_down', [100, 150], [260, 330], 'straight', 'around', [150, 160, 60, 150], 1, 12],
  ['straight_around_joint_at_the_clearance', [100, 300], [230, 150], 'straight', 'around', [150, 160, 60, 150], 1, 12],
  ['string_around_model_missed', [100, 300], [260, 180], 'string', 'around', [20, 20, 30, 30], 1, 12],
  ['straight_around_scaled', [100, 300], [260, 180], 'straight', 'around', [150, 200, 60, 120], 1.25, 15],
];
const route = R('tcpRoute'), coil = R('tcpCoil');
const routeOut = S.map(([name, a, e, kind, rt, m, s, ring]) => {
  const A = { x: a[0], y: a[1] }, E = { x: e[0], y: e[1] }, M = m && { x: m[0], y: m[1], w: m[2], h: m[3] };
  const dx = E.x - A.x, dy = E.y - A.y, len = Math.hypot(dx, dy) || 1, A0 = { x: A.x + dx / len * ring, y: A.y + dy / len * ring };
  const base = route(A0, E, kind, rt, M, s), pts = kind === 'spring' ? coil(base, s) : base;
  return { name, a, e, kind, rt, m, s, ring, pts };
});
const arc = R('tcpArc');
const A_ = [['five_under', 195, 400, 5], ['four_under', 195, 400, 4], ['one_under', 195, 400, 1], ['two_under', 120, 300, 2], ['five_over', 195, 700, 5], ['three_over', 195, 620, 3], ['six_ring_turn', 195, 400, 6]];
const arcOut = A_.map(([name, x, y, cnt]) => {
  const ring = name === 'six_ring_turn', btns = [];
  if (ring) { const kinds = []; for (let i = 0; i < cnt; i++) kinds.push({ a: 'k' + i, icon: '', word: '' }); btns.push({ a: 'media', icon: '', word: '', media: kinds }); }
  else for (let i = 0; i < cnt; i++) btns.push({ a: 'b' + i, icon: '', word: '' });
  ctx.ui.tap = ring ? { media: true } : null;
  const r = arc({ id: 'p' }, { look: 'roles', sub: ring ? 'ringturn' : 'inline' }, btns, { x, y }, { y1: 764 }, 1, { x: 0, y: 0 });
  ctx.ui.tap = null;
  const cs = [...r.html.matchAll(/left:([-\d.]+)px;top:([-\d.]+)px/g)].map(m => [+m[1], +m[2]]).slice(0, cnt);
  return { name, x, y, cnt, box: r.box, down: r.down, cs };
});
const step = R('frameGuardStep'), form = R('effectGuardForm'), cfg = { budget_ms: 33, over_s: 2, back_s: 10 };
const blocks = [[50, 41], [16, 198], [16, 4], [50, 45], [50, 40], [50, 400], [34, 10], [33, 30], [16, 100]];
let st = { steps: 0, over: 0, under: 0 }; const guardOut = blocks.map(([ms, ticks]) => { for (let t = 0; t < ticks; t++) st = step(st, ms, 0.05, cfg); return [ms, ticks, st.steps, st.over, st.under]; });
const floors = R('EFFECT_GUARD_ORDER').map(k => [k, [0, 1, 2, 3, 4, 5, 6, 7].map(s => form(k, s))]);

// ----- TAP_DECL flattened: "bunch.kinds.r_pt", "bunch.sizes[0]" -----
const declNum = {}, declStr = {};
(function flat(o, p) { for (const [k, v] of Object.entries(o)) { const key = p + k; if (Array.isArray(v)) v.forEach((x, i) => declNum[key + '[' + i + ']'] = x);
  else if (typeof v === 'object') flat(v, key + '.'); else if (typeof v === 'number') declNum[key] = v; else declStr[key] = String(v); } })(DECL, '');

const L = ['using System.Collections.Generic;', '', 'namespace TileStories.Editor.Tests', '{',
  '    // GENERATED by _compile_check/export_lab_compose.js from the committed Lab at ' + COMMIT + ': src/world/on-tap-compose.js (sha1 ' + crypto.createHash('sha1').update(compSrc).digest('hex').slice(0, 12) + '),',
  '    // src/world/on-tap.js (sha1 ' + crypto.createHash('sha1').update(tapSrc).digest('hex').slice(0, 12) + '), on-tap-compose.css\'s exit, src/core/theme.js\'s colour maths and src/core/effects.js\'s frame guard. Do not edit by hand.',
  '    public static class LabComposeExpected', '    {',
  '        public sealed class Def { public string Key, Name, Unity, Cost, Unused; public string[] Needs, Uses; }',
  '        public sealed class Part { public string Key, Name, Help; public Def[] Options; }', '',
  '        public const string LabCommit = ' + q(COMMIT) + ';',
  '        public static readonly string[] Order = { ' + ORDER.map(q).join(', ') + ' };', '',
  '        public static List<Part> Parts() => new List<Part>', '        {'];
ORDER.forEach(k => { const P = PARTS[k];
  L.push('            new Part { Key = ' + q(k) + ', Name = ' + q(P.name) + ', Help = ' + q(P.help) + ', Options = new[]', '            {');
  P.opts.forEach(o => L.push('                new Def { Key = ' + q(o.key) + ', Name = ' + q(o.name) + ', Unity = ' + q(o.unity) + ', Cost = ' + q(o.cost) + ', Unused = ' + q(o.unused || '') +
    ', Uses = ' + (o.uses ? 'new string[] { ' + o.uses.map(q).join(', ') + ' }' : 'null') + ', Needs = new string[] { ' + (o.needs || []).map(x => q(needStr(x) + '|' + x.why)).join(', ') + ' } },'));
  L.push('            } },'); });
L.push('        };', '', '        // key, name, focus, the parts in Order', '        public static readonly string[][] Recipes =', '        {');
RECIPES.forEach(r => L.push('            new[] { ' + q(r.key) + ', ' + q(r.name) + ', ' + q(r.focus) + ', ' + q(ORDER.map(k => r.parts[k]).join(',')) + ' },'));
L.push('        };', '', '        public static readonly Dictionary<string, string> StyleRecipe = new Dictionary<string, string> { ' + Object.entries(R('TAP_STYLE_RECIPE')).map(([a, b]) => '[' + q(a) + '] = ' + q(b)).join(', ') + ' };');
L.push('        // TAP_DECL flattened ("bunch.kinds.r_pt", "bunch.sizes[0]")');
L.push('        public static readonly Dictionary<string, double> DeclNum = new Dictionary<string, double>', '        {');
Object.entries(declNum).forEach(([a, b]) => L.push('            [' + q(a) + '] = ' + n(b) + ','));
L.push('        };', '        public static readonly Dictionary<string, string> DeclStr = new Dictionary<string, string> { ' + Object.entries(declStr).map(([a, b]) => '[' + q(a) + '] = ' + q(b)).join(', ') + ' };', '');
L.push('        // every Body x Layers x Picture x Buttons place x Line x Sub-buttons x Lift on every recipe at 390 and 844 pt, the roles told apart and',
  '        // not: FNV-1a 32 of "recipe|width|roles|the plan in Order|the warnings;|the unused,\\n" per resolution, in that loop order',
  '        public const int ComboCount = ' + count + ';', '        public const uint ComboDigest = ' + h + 'u;',
  '        public static readonly Dictionary<string, int> ComboUnused = new Dictionary<string, int> { ' + Object.keys(unusedCount).sort().map(k => '[' + q(k) + '] = ' + unusedCount[k]).join(', ') + ' };',
  '        public static readonly Dictionary<string, int> ComboWarnings = new Dictionary<string, int>', '        {');
Object.keys(warnCount).sort().forEach(k => L.push('            [' + q(k) + '] = ' + warnCount[k] + ','));
L.push('        };', '', '        // recipe, overrides "part=key,...", width, roles -> the recipe taken, the plan in Order, the warnings, the unused', '        public static readonly string[][] Named =', '        {');
named.forEach(([r, o, w, roles]) => { const x = resolve(r, o, w, roles);
  L.push('            new[] { ' + [r, overStr(o), String(w), String(roles), x.recipe, planStr(x), x.warns.map(z => z.text).join(';'), x.unused.join(',')].map(q).join(', ') + ' },'); });
L.push('        };', '', '        // recipe, overrides, width, roles -> every option "part.key=why" on the resolved plan ("" = it can be picked)', '        public static readonly string[][] OptionWhy =', '        {');
whyOut.forEach(r => L.push('            new[] { ' + r.map(q).join(', ') + ' },'));
L.push('        };', '', '        // recipe, overrides, width, roles -> the overrides kept, the changes "part:from>to"', '        public static readonly string[][] Cascades =', '        {');
cascOut.forEach(r => L.push('            new[] { ' + r.map(q).join(', ') + ' },'));
L.push('        };', '', '        // an item: kind ("" a button, "pic", "kind"), its box, its ball inside it, Media; then where tcpBunchFit put it, and hub / gone',
  '        public sealed class BunchItem { public string Kind; public double W, H, BallX, BallY, BallW, BallH, X, Y; public bool Media, Hub, Gone; }',
  '        public sealed class BunchScene { public string Name; public bool Balloon, Land, Big; public double CoreW, CoreH, CoreX, CoreY, W, H; public BunchItem[] Items; }', '',
  '        public static List<BunchScene> Bunches() => new List<BunchScene>', '        {');
bunchOut.forEach(b => { L.push('            new BunchScene { Name = ' + q(b.name) + ', Balloon = ' + b.ball + ', Land = ' + b.land + ', Big = ' + b.big + ', CoreW = ' + b.cw + ', CoreH = ' + b.ch +
  ', CoreX = ' + n(b.core[0]) + ', CoreY = ' + n(b.core[1]) + ', W = ' + n(b.size[0]) + ', H = ' + n(b.size[1]) + ', Items = new[]', '            {');
  b.items.forEach(t => L.push('                new BunchItem { Kind = ' + q(t.kind) + ', W = ' + t.w + ', H = ' + t.h + ', BallX = ' + t.bx + ', BallY = ' + t.by + ', BallW = ' + t.bw + ', BallH = ' + t.bh +
    ', Media = ' + t.media + ', X = ' + n(t.at[0]) + ', Y = ' + n(t.at[1]) + ', Hub = ' + t.hub + ', Gone = ' + t.gone + ' },'));
  L.push('            } },'); });
L.push('        };', '', '        // tcpTieAt on the main string 100,400 120,330 150,260 160,200 (marker to body): d -> x, y',
  '        public static readonly double[] TieString = { 100, 400, 120, 330, 150, 260, 160, 200 };', '        public static readonly double[][] Ties =', '        {');
tieOut.forEach(([d, p]) => L.push('            new double[] { ' + d + ', ' + n(p.x) + ', ' + n(p.y) + ' },'));
L.push('        };', '', '        // planted pixels under the words (the Lab\'s 20 x 10 samples), the inks; tcpRampTone\'s tone, the alpha and the worst ground, the ramp\'s stops (px; -1 the foot at 100 %, alpha %)',
  '        public sealed class ScrimScene { public string Name, Mode, Kind; public bool Land; public double Y0, Extent, Alpha; public int[] Samples, Tint, Ground; public double[][] Inks, Stops; }', '',
  '        public static List<ScrimScene> Scrims() => new List<ScrimScene>', '        {');
scrimOut.forEach(s => L.push('            new ScrimScene { Name = ' + q(s.name) + ', Mode = ' + q(s.mode) + ', Kind = ' + q(s.kind) + ', Land = ' + s.land + ', Y0 = ' + s.y0 + ', Extent = ' + s.extent + ', Alpha = ' + n(s.a) +
  ', Tint = new[] { ' + s.tint.join(', ') + ' }, Ground = new[] { ' + s.ground.join(', ') + ' },', '                Inks = new[] { ' + s.inks.map(nums).join(', ') + ' },',
  '                Stops = new[] { ' + s.stops.map(nums).join(', ') + ' },', '                Samples = new[] { ' + s.smp.map(v => v.join(', ')).join(', ') + ' } },'));
L.push('        };', '', '        // lift, g (the seen box grows g px a px of z), yaw, facing -> the joint\'s z, the z after the refits, the z wanted, the lean, the hinge, the pieces\' z (layered: picture, words, buttons)',
  '        public sealed class DepthScene { public string Lift, Facing; public double G, Yaw, Joint, Z, Want, Lean, Hinge; public double[] Pieces; }', '',
  '        public static List<DepthScene> Depths() => new List<DepthScene>', '        {');
depthOut.forEach(d => L.push('            new DepthScene { Lift = ' + q(d.lift) + ', Facing = ' + q(d.facing) + ', G = ' + n(d.g) + ', Yaw = ' + n(d.yaw) + ', Joint = ' + n(d.joint) + ', Z = ' + n(d.z) +
  ', Want = ' + n(d.want) + ', Lean = ' + n(d.lean) + ', Hinge = ' + n(d.hinge) + ', Pieces = ' + nums(d.pieces) + ' },'));
L.push('        };', '', '        // place box x0 y0 x1 y1, frame w h, plane w h -> crop x0 y0 cw ch sc', '        public static readonly double[][] Crops =', '        {');
cropOut.forEach(c => L.push('            new double[] { ' + c.b.concat([c.w, c.h, c.pw, c.ph, c.c.x0, c.c.y0, c.c.cw, c.c.ch, c.c.sc]).map(n).join(', ') + ' },'));
L.push('        };', '', '        // flat (1) or turned (0, seen = 1.1 x + 5, 0.9 y - 3; behind: no seen box), box x y w h -> box x y w h, wall, moved; band 8 60 382 780',
  '        public static readonly double[][] Clamps =', '        {');
clampOut.forEach(c => L.push('            new double[] { ' + [c.flat ? 1 : 0, c.behind ? 1 : 0].concat(c.b, c.r, [c.wall ? 1 : 0, c.moved ? 1 : 0]).map(n).join(', ') + ' },'));
L.push('        };', '', '        // row width, tight row width, the body\'s width, the float\'s height, the words\' margin, bleed, landscape -> fit, the words\' bottom pad, the clear picture (band 720 pt, the row plate 64)',
  '        public static readonly string[][] Rows =', '        {');
rowOut.forEach(r => L.push('            new[] { ' + [r.rowW, r.tightW, r.bodyW, r.floatH, r.margin, r.bleed, r.land, r.fit, r.pad, r.clear].map(v => q(String(v))).join(', ') + ' },'));
L.push('        };', '', '        // the exit: on-tap-compose.css tcpOut\'s share of the way back and its scale; tapExit: now, reduce, a float -> gone at once',
  '        public const double ExitShare = ' + exitShare + ', ExitScale = ' + exitScale + ';', '        public static readonly bool[][] Exits =', '        {');
exitOut.forEach(e => L.push('            new[] { ' + e.join(', ') + ' },'));
L.push('        };', '', '        public sealed class RouteScene { public string Name, Kind, Route; public double[] A, E, Model, Pts; public double S, Ring; }', '',
  '        public static List<RouteScene> Routes() => new List<RouteScene>', '        {');
routeOut.forEach(r => L.push('            new RouteScene { Name = ' + q(r.name) + ', A = new double[] { ' + r.a.join(', ') + ' }, E = new double[] { ' + r.e.join(', ') + ' }, Kind = ' + q(r.kind) + ', Route = ' + q(r.rt) +
  ', Model = ' + (r.m ? 'new double[] { ' + r.m.join(', ') + ' }' : 'null') + ', S = ' + n(r.s) + ', Ring = ' + n(r.ring) + ',',
  '                Pts = new double[] { ' + r.pts.map(p => n(p.x) + ', ' + n(p.y)).join(', ') + ' } },'));
L.push('        };', '', '        public sealed class ArcScene { public string Name; public double X, Y, BoxX, BoxY, BoxW, BoxH; public int N; public bool Down; public double[] Centres; }', '',
  '        // band foot 764, s 1; the centres as the Lab writes them (0.1 px)', '        public static List<ArcScene> Arcs() => new List<ArcScene>', '        {');
arcOut.forEach(a => L.push('            new ArcScene { Name = ' + q(a.name) + ', X = ' + a.x + ', Y = ' + a.y + ', N = ' + a.cnt + ', Down = ' + a.down + ', BoxX = ' + n(a.box.x) + ', BoxY = ' + n(a.box.y) +
  ', BoxW = ' + n(a.box.w) + ', BoxH = ' + n(a.box.h) + ', Centres = new double[] { ' + a.cs.map(c => c.join(', ')).join(', ') + ' } },'));
L.push('        };', '', '        // frame ms, ticks at 0.05 s, then steps, over s, under s (budget 33 ms, over 2 s, back 10 s)', '        public static readonly double[][] Guard =', '        {');
guardOut.forEach(g => L.push('            new double[] { ' + g.map(n).join(', ') + ' },'));
L.push('        };', '', '        // each kind (lowest priority first) and its floor at 0..7 steps ("" none)', '        public static readonly string[][] Floors =', '        {');
floors.forEach(([k, f]) => L.push('            new[] { ' + q(k) + ', ' + f.map(x => q(x || '')).join(', ') + ' },'));
L.push('        };', '    }', '}', '');
const out = L.join('\n');
fs.writeFileSync(path.join(KIT, 'Tests/EditMode/LabComposeExpected.cs'), out);
console.log('wrote LabComposeExpected.cs (sha1 ' + crypto.createHash('sha1').update(out).digest('hex').slice(0, 12) + '): ' + count + ' combinations, digest ' + h + ', ' +
  Object.keys(warnCount).length + ' warning texts, ' + named.length + ' named, ' + whyOut.length + ' x 63 option whys, ' + cascOut.length + ' cascades, ' + bunchOut.length + ' bunches, ' +
  scrimOut.length + ' ramps, ' + depthOut.length + ' depths, ' + cropOut.length + ' crops, ' + clampOut.length + ' clamps, ' + rowOut.length + ' rows, ' + exitOut.length + ' exits, ' +
  routeOut.length + ' routes, ' + arcOut.length + ' arcs');
