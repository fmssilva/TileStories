// test16c (Node, no browser, 1 s): node tests/test16c.js -> PASS/FAIL per check. Round V7d, the Balloons style (core/theme.js,
// components/frames.js).
// [balloontok] Balloons light is solid and opaque (the app pieces, the sticker over pictures and the camera, the panels: alpha 1), its line
//              2.8 px (V8), its corners big (Round: 30 and 34), its main Marigold (#FFB14A, navy words 4.5:1 and more), its accent as text
//              4.5:1 and its ring 3:1 on the cream grounds; Glass's ring stays its accent.
// [frames]     the generator (V7i, components/frames.js handShape) from plain data: the face in its token, the line as filled ribbons of
//              --ts-outline, the lip under (its outset), the shine stroke; Generated is even (lo = hi), Hand-drawn varies; a clear face draws
//              no lip face; the same spec gives the same SVG (seeded); handBorder paints outside the box (outsets, no layout).
// MUTATE=opaque: Balloons' light pieces see-through -> [balloontok] red. MUTATE=frames: the lip and the shine dropped -> [frames] red.
const fs = require('fs'), path = require('path'), vm = require('vm');
const SRC = path.join(__dirname, '..', 'src');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1200) : '')); };
const T0 = Date.now(), MUT = process.env.MUTATE || '', H = {};
const cx = { LAB: {}, D: { wall: {}, app: {} }, P: {}, ui: {}, FIELDS: {}, on(n, f) { (H[n] = H[n] || []).push(f) }, emit() {}, pipe(n, v) { return v }, compFit() {}, window: {}, console, ph: { addEventListener() {} }, MutationObserver: class { observe() {} } };
vm.createContext(cx); ['core/util.js', 'core/scope.js', 'core/theme.js', 'core/profile.js', 'services/language.js', 'services/motion.js', 'components/shapes.js', 'components/frames.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), cx));
cx.scopeExpandAll();
if (MUT === 'opaque') { vm.runInContext('themeStyle("balloons").modes[0].tokens.colours.push({name:"--ts-app-glass",value:"#FFF8EC@0.9"})', cx); console.log('MUTATION: opaque') }
if (MUT === 'frames') { vm.runInContext('var _hs=handShape;handShape=function(s){return _hs(Object.assign({},s,{lip:0,shine:""}))}', cx); console.log('MUTATION: frames') }
const rgba = v => cx.themeRgba(v), cr = (a, b) => cx.themeContrast(rgba(a), rgba(b));

// ---------- [balloontok] ----------
const B = cx.themeResolve('light', { style: 'balloons' }), G = cx.themeResolve('light', { style: 'glass' });
const solid = ['--ts-app-glass', '--ts-glass-over', '--ts-glass-read', '--ts-panel', '--ts-sheet-open', '--ts-tonal'].map(n => [n, B[n], rgba(B[n]) && rgba(B[n])[3]]);
ok('[balloontok] Balloons light is solid and opaque: the app pieces, the sticker over pictures and the camera, the panels, the sheet (alpha 1)', solid.every(x => x[2] === 1), solid);
ok('[balloontok] its line 2.8 px (V8), its corners Round 30 and 34 (V8: 30-34), its own accent Marigold', B['--ts-outline-width'] === '2.8px' && parseFloat(B['--ts-radius-l']) >= 30 && parseFloat(B['--ts-radius-xl']) >= 30 && cx.themeStyleOwn('balloons', 'accent') === 'marigold',
  [B['--ts-outline-width'], B['--ts-radius-l'], B['--ts-radius-xl'], cx.themeStyleOwn('balloons', 'accent')]);
const ink = [cr(B['--ts-on-accent'], B['--ts-accent']), cr(B['--ts-accent-text'], B['--ts-panel']), cr(B['--ts-accent-text'], B['--ts-bg']), cr(B['--ts-accent-ring'], B['--ts-panel']), cr(B['--ts-accent-ring'], B['--ts-bg'])].map(x => +x.toFixed(2));
ok('[balloontok] Marigold: the main #FFB14A with navy words 4.5:1 and more; as text 4.5:1 and as a ring 3:1 on the cream grounds', B['--ts-accent'] === '#FFB14A' && ink[0] >= 4.5 && ink[1] >= 4.5 && ink[2] >= 4.5 && ink[3] >= 3 && ink[4] >= 3, ink);
ok('[balloontok] Glass\'s ring is its accent (the alias: nothing changes in Premium)', G['--ts-accent-ring'] === G['--ts-accent'], [G['--ts-accent-ring'], G['--ts-accent']]);

// ---------- [frames] ----------
const spec = o => Object.assign({ shape: 'pill', w: 200, h: 56, r: 28, seed: 3, lw: parseFloat(B['--ts-outline-width']), lo: 0.62, hi: 1.32, breaks: 1, amp: parseFloat(B['--ts-wobble']) || 0, lip: parseFloat(B['--ts-lip-m']), lipDx: 3,
  face: B['--ts-accent'], ink: B['--ts-outline'], inkAlt: [B['--ts-shadow-hard'], B['--ts-sheet-open']], lipCol: B['--ts-shadow-hard'], shine: B['--ts-shine'], volume: true }, o);
const hx = v => cx.handPaint(v).slice(0, 15), s0 = spec({}), g0 = cx.handShape(s0), g1 = cx.handShape(spec({})), gc = cx.handShape(spec({ face: '#FFFFFF@0' })), gg = cx.handShape(spec({ lo: 1, hi: 1, breaks: 0 }));
const paths = g => (g.svg.match(/<path /g) || []).length, bd = cx.handBorder(s0);
ok('[frames] the main button from plain data: its face the accent, its line and lip in the line colour, the lip outset under, the shine stroke; seeded (the same SVG twice); a clear face draws no lip face',
  g0.svg.indexOf(hx(B['--ts-accent'])) >= 0 && g0.svg.indexOf(hx(B['--ts-outline'])) >= 0 && g0.svg.indexOf(hx(B['--ts-shine'])) >= 0 && g0.o.b > g0.o.t + s0.lip - 0.5 && g0.svg === g1.svg && paths(gc) < paths(g0) && JSON.stringify(s0) === JSON.stringify(JSON.parse(JSON.stringify(s0))),
  { o: g0.o, paths: [paths(g0), paths(gc)] });
ok('[frames] Generated (lo = hi, no breaks) differs from Hand-drawn; handBorder paints outside the box: the outsets in px, the fill, stretch',
  gg.svg !== g0.svg && /^url\("data:image\/svg\+xml,.*"\) 0 fill \/ 0 \/ [\d.]+px [\d.]+px [\d.]+px [\d.]+px stretch$/.test(bd), bd.slice(-60));

console.log('TIME ' + ((Date.now() - T0) / 1000).toFixed(1) + ' s');
console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
