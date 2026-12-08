// test16a (Node, no browser, 1 s): node tests/test16a.js -> PASS/FAIL per check. Round V7c, the Glass style (core/theme.js, components/surfaces.css).
// [linalpha] the glass's opacity is linear (Unity's alpha as is); the Lab's CSS alpha gives the same pixel over the ink's worst ground
//            (themeGlassCss): V1d's pair (linear 0.86 -> 0.646) again, d2 (0.92) and the dense light glass (0.88), always rising.
// [glass]    Glass draws its glass from its tint and its opacity per mode (0.5 light since L-AT1 / ST-85, was 0.82 at V7d2; 0.92 dark: the decisions); the resolved
//            --ts-glass-over and --ts-glass-read are the one derived colour; Balloons draws none (its sticker); Bright light a floor, never lower.
// [cell]     the opacity is a design cell per Theme and Mode (D.app.theme.glassOpacity): a written cell drives its style's glass in that mode
//            only; an empty cell shows the style's own.
// [overlays] every light translucent token (light colour, alpha under 0.5) is painted only as a line or a rim (a border, an inset ring),
//            never as a ground under words on the glass; composed in linear light over the glass it could not keep the ink at 4.5:1.
// [onedensity] no glass piece makes a density of its own: no rule pairs the glass token with opacity, a color-mix or a second alpha.
// MUTATE=lin: the CSS alpha taken as the linear one -> [linalpha] red. MUTATE=overlay: a light overlay (white at 13 %) as a chip's ground
//   -> [overlays] red. MUTATE=density: a glass piece at its own alpha -> [onedensity] red.
const fs = require('fs'), path = require('path'), vm = require('vm');
const LAB = path.join(__dirname, '..'), SRC = path.join(LAB, 'src');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1600) : '')); };
const T0 = Date.now(), MUT = process.env.MUTATE || '';
const cx = { LAB: {}, D: { wall: {}, app: {} }, P: {}, ui: {}, FIELDS: {}, on() {}, emit() {}, pipe(n, v) { return v }, window: {}, console };
vm.createContext(cx); ['core/util.js', 'core/scope.js', 'core/theme.js', 'core/profile.js', 'services/language.js', 'services/motion.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), cx));
cx.scopeExpandAll();
if (MUT === 'lin') { vm.runInContext('themeGlassCss=function(t,op){return String(t).slice(0,7)+"@"+op}', cx); console.log('MUTATION: lin') }
const A = (t, op) => cx.themeRgba(cx.themeGlassCss(t, op))[3];

// ---------- [linalpha] ----------
const a86 = A('#1A1B1E', 0.86), a92 = A('#1A1B1E', 0.92), l88 = A('#FBFAF7', 0.88), l30 = A('#FBFAF7', 0.30);
ok('[linalpha] the dark glass: linear 0.86 -> CSS 0.646 (V1d\'s pair, over white), 0.92 (d2) -> about 0.747', Math.abs(a86 - 0.646) <= 0.003 && Math.abs(a92 - 0.747) <= 0.004, { a86, a92 });
ok('[linalpha] the light glass over black: linear 0.88 -> about 0.943, 0.30 -> about 0.59; rising with the opacity', Math.abs(l88 - 0.943) <= 0.004 && Math.abs(l30 - 0.59) <= 0.01 && [0.5, 0.6, 0.7, 0.8, 0.9, 1].every((v, i, a) => !i || A('#1A1B1E', v) >= A('#1A1B1E', a[i - 1])), { l88, l30 });

// ---------- [glass] ----------
const gl = cx.themeGlassAt('glass', 'light'), gd = cx.themeGlassAt('glass', 'dark'), gb = cx.themeGlassAt('balloons', 'dark');
ok('[glass] Glass: light 0.5 on #FBFAF7 (ST-85, L-AT1), dark 0.92 on #1A1B1E (V7c); Balloons draws no glass (its sticker)', gl && gl.op === 0.5 && gl.tint === '#FBFAF7' && gd && gd.op === 0.92 && gd.tint === '#1A1B1E' && gb === null, { gl, gd, gb });
const rs = cx.themeResolve('dark', Object.assign({}, cx.themePicks ? {} : {}, { style: 'glass' }));
ok('[glass] the resolved --ts-glass-over and --ts-glass-read in Glass dark are the one derived colour', rs['--ts-glass-over'] === gd.css && rs['--ts-glass-read'] === gd.css, [rs['--ts-glass-over'], rs['--ts-glass-read'], gd.css]);
ok('[glass] Bright light: a floor (0.96), never lower than the glass', cx.themeRgba(gd.bright)[3] >= cx.themeRgba(gd.css)[3] && gd.bright === cx.themeGlassCss('#1A1B1E', Math.max(0.92, cx.THEME_GLASS_BRIGHT)), [gd.css, gd.bright]);

// ---------- [cell] ----------
const key = cx.scopeKey('D.app.theme.glassOpacity', { theme: 'premium', mode: 'dark' });
cx.D.app.theme.glassOpacity[key] = 0.7;
const c1 = cx.themeGlassAt('glass', 'dark').op, c2 = cx.themeGlassAt('glass', 'light').op;
cx.D.app.theme.glassOpacity[key] = '';
const c3 = cx.themeGlassAt('glass', 'dark').op;
ok('[cell] Premium · Dark written 0.70: Glass dark draws 0.70, Glass light keeps 0.5 (ST-85); emptied: the style\'s own 0.92', c1 === 0.7 && c2 === 0.5 && c3 === 0.92, { c1, c2, c3, key });

// ---------- the CSS (components, screens, world, card, guide) ----------
const css = []; (function walk(d) { fs.readdirSync(d).forEach(f => { const p = path.join(d, f); if (fs.statSync(p).isDirectory()) walk(p); else if (/\.css$/.test(f)) css.push([path.relative(SRC, p).replace(/\\/g, '/'), fs.readFileSync(p, 'utf8')]) }) })(SRC);
if (MUT === 'overlay') { css.push(['planted.css', '.ts-chip--over-media{background:var(--ts-glass-hi)}']); console.log('MUTATION: overlay') }
if (MUT === 'density') { css.push(['planted.css', '.ts-pointer{background:var(--ts-glass-over);opacity:.8}']); console.log('MUTATION: density') }
const rules = []; css.forEach(([f, t]) => t.replace(/\/\*[\s\S]*?\*\//g, '').replace(/([^{}]+)\{([^{}]*)\}/g, (m, sel, body) => { rules.push([f, sel.trim(), body]); return m }));

// ---------- [overlays] ----------
const light = new Set(); cx.D.theme.modes.concat(...cx.D.theme.styles.map(s => s.modes || [])).forEach(m => ((m.tokens || {}).colours || []).forEach(t => { const c = cx.themeRgba(String(t.value)); if (c && c[3] < 0.5 && cx.themeLum(c) > 0.5) light.add(t.name) }));
/* a ground under words (a background or a fill, never a line, a rim or a glow), composed in linear light over the worst glass of each dark mode
   (the dark glass at its opacity over a sunlit white tile) under that mode's ink: 4.5:1 at least. Marks with no words: the hold's progress
   ring, the demo hand's trail and ripple, the tour's progress segments, the mascot's knock */
const NOWORDS = /\.hold \.ring|\.dhtrail|\.dhripple|\.gseg i|\.azknock/, grounds = [], weak = [];
rules.forEach(([f, sel, body]) => body.split(';').forEach(dec => { const m = /^\s*(background(?:-color)?|fill)\s*:(.*)$/.exec(dec); if (!m || NOWORDS.test(sel)) return; [...light].forEach(n => { if (m[2].indexOf('var(' + n + ')') >= 0) grounds.push([f + ' ' + sel.slice(0, 50), n]) }) }));
['glass', 'balloons'].forEach(st => { const r = cx.themeResolve('dark', { style: st }), ink = cx.themeRgba(String(r['--ts-ink'])), base = cx.themeOver([26, 27, 30, 0.92], [255, 255, 255, 1]);
  grounds.forEach(([w, n]) => { const c = cx.themeRgba(String(r[n])); if (!c) return; const q = cx.themeContrast(ink, cx.themeOver(c, base)); if (q < 4.5) weak.push(st + ' ' + w + ' ' + n + ' ' + r[n] + ' ' + q.toFixed(2)) }) });
const lg = [26, 27, 30, 0.92].map((v, i) => i < 3 ? v : v), worst = cx.themeOver([255, 255, 255, 0.13], cx.themeOver(lg, [255, 255, 255, 1]));
ok('[overlays] the ' + light.size + ' light translucent tokens: a line, a rim or a glow, or a ground light enough (a 13 % white ground on the dark glass over a white tile, composed linearly, reads ' + Math.round(cx.themeContrast([246, 241, 232, 1], worst) * 100) / 100 + ':1 under the light ink): each of the ' + grounds.length + ' grounds under words keeps 4.5:1 composed linearly', grounds.length > 0 && weak.length === 0, weak);

// ---------- [onedensity] ----------
const glassSel = /ts-mat-glass|ts-pointer|ts-ibtn--over-media|ts-btn--over-media|ts-chip--over-media|cw-tog|cmini/;
const local = rules.filter(([f, sel, body]) => glassSel.test(sel) && /var\(--ts-glass-(over|read)\)/.test(body) && (/(^|;)\s*opacity\s*:/.test(body) || /color-mix\([^)]*--ts-glass-(over|read)/.test(body))).map(r => r[0] + ' ' + r[1].slice(0, 70));
ok('[onedensity] no glass piece makes a density of its own (opacity or a color-mix on the glass token)', local.length === 0, local);

console.log('TIME ' + (Date.now() - T0) + ' ms');
console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
