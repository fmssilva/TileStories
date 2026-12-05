// test16c (Node, no browser, 1 s): node tests/test16c.js -> PASS/FAIL per check. Round V7d, the Balloons style (core/theme.js,
// components/frames.js).
// [balloontok] Balloons light is solid and opaque (the app pieces, the sticker over pictures and the camera, the panels: alpha 1), its line
//              2.8 px (V8), its corners big (Round: 30 and 34), its main Marigold (#FFB14A, navy words 4.5:1 and more), its accent as text
//              4.5:1 and its ring 3:1 on the cream grounds; Glass's ring stays its accent.
// [frames]     the drawn frames come from the tokens: each piece's face its token; Generated: the line --ts-outline stroked at 2 x
//              --ts-outline-width; Hand-drawn (V7d2, the default): the line as filled ribbons of --ts-outline; a lip straight under (its slices and
//              its outset at the lip), the shine oval in the corner; the line sprites carry no fill; written per mode (light and dark); with
//              Outline Hand-drawn W nothing is written (W's variables stay).
// MUTATE=opaque: Balloons' light pieces see-through -> [balloontok] red. MUTATE=frames: the lip and the shine dropped -> [frames] red.
const fs = require('fs'), path = require('path'), vm = require('vm');
const SRC = path.join(__dirname, '..', 'src');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1200) : '')); };
const T0 = Date.now(), MUT = process.env.MUTATE || '', H = {};
const cx = { LAB: {}, D: { wall: {}, app: {} }, P: {}, ui: {}, FIELDS: {}, on(n, f) { (H[n] = H[n] || []).push(f) }, emit() {}, pipe(n, v) { return v }, compFit() {}, window: {}, console };
vm.createContext(cx); ['core/util.js', 'core/scope.js', 'core/theme.js', 'core/profile.js', 'services/language.js', 'services/motion.js', 'components/shapes.js', 'components/frames.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), cx));
cx.scopeExpandAll();
if (MUT === 'opaque') { vm.runInContext('themeStyle("balloons").modes[0].tokens.colours.push({name:"--ts-app-glass",value:"#FFF8EC@0.9"})', cx); console.log('MUTATION: opaque') }
if (MUT === 'frames') { vm.runInContext('var _fs=frameSprite;frameSprite=function(T,g,up,line){return _fs(Object.assign({},T,{"--ts-shine":"#FFFFFF@0"}),Object.assign({},g,{lip:null}),up,line)}', cx); console.log('MUTATION: frames') }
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
const piece = k => cx.FRAME_GEN.filter(g => g.k === k)[0], dec = u => decodeURIComponent(u.slice(u.indexOf(',') + 1, -2));
const up = cx.frameSprite(B, piece('btn'), true, false, 'gen'), flat = cx.frameSprite(B, piece('btn'), false, false, 'gen'), svgU = dec(up.uri), svgF = dec(flat.uri);
const hand = dec(cx.frameSprite(B, piece('btn'), true, false, 'hand').uri);
const lw = parseFloat(B['--ts-outline-width']) * 2, lip = parseFloat(B['--ts-lip-m']) * 2;
ok('[frames] the main button\'s sprite (Generated): its face the accent, its line --ts-outline at 2 x the line width (2x sprites), its lip under (a second path, the sprite taller by the lip), the shine oval in the corner; Hand-drawn: the line as filled ribbons of --ts-outline, the same face and shine',
  svgU.indexOf('fill="' + B['--ts-accent'].toLowerCase() + '"') >= 0 && svgU.indexOf('stroke="' + B['--ts-outline'].toLowerCase() + '" stroke-width="' + lw.toFixed(1) + '"') >= 0 && (svgU.match(/<path /g) || []).length === 2 &&
  (svgF.match(/<path /g) || []).length === 1 && up.L === lip && /<ellipse /.test(svgU) && /<ellipse /.test(svgF) &&
  hand.indexOf('fill="' + B['--ts-accent'].toLowerCase() + '"') >= 0 && hand.indexOf('fill="' + B['--ts-outline'].toLowerCase() + '"') >= 0 && !/stroke-width/.test(hand) && /<ellipse /.test(hand),
  { L: up.L, paths: [(svgU.match(/<path /g) || []).length, (svgF.match(/<path /g) || []).length] });
const bu = cx.frameBundle('V', up), bl = cx.frameBundle('V', cx.frameSprite(B, { k: 'pill', w: 200, h: 112, r: 56, lip: '--ts-lip-m' }, true, true, 'hand'), true);
ok('[frames] its bundle: the slices s s s+lip s, the widths half, the outset the lip below; a line sprite carries no fill and an outset all round',
  bu === 'V ' + up.s + ' ' + up.s + ' ' + (up.s + lip) + ' ' + up.s + ' fill / ' + up.s / 2 + 'px ' + up.s / 2 + 'px ' + (up.s + lip) / 2 + 'px ' + up.s / 2 + 'px / 0px 0px ' + (lip / 2) + 'px 0px stretch' && up.s === 56 + up.o && !/ fill /.test(bl) && /\/ [1-9][0-9.]*px [1-9]/.test(bl), [bu, bl]);
const rules = o => { cx.D.app.materials = { balloon: { outline: o } }; vm.runInContext('materialOpts=function(k){return D.app.materials[k]||null}', cx); return H['theme.rules'].reduce((c, f) => f(c, '.R'), '') };
cx.themeStyleMaterial = cx.themeStyleMaterial;   // core/theme.js reads the style's material (Balloons: balloon)
const gen = rules('gen'), hd = rules('hand'), w = rules('w');
ok('[frames] Outline Generated and Hand-drawn write the pieces\' variables per mode, light and dark (and the accent pieces per Accent option); Hand-drawn W writes none (W\'s stay)',
  /\.R\.ts-style-balloons\.ts-mode-light\{--k-btn2:url/.test(gen) && /\.R\.ts-style-balloons\.ts-mode-dark\{--k-btn2:url/.test(gen) && /\.ts-mode-dark\{--k-btn2:url/.test(hd) && hd !== gen && /\.ts-accent-marigold\{--k-btn:url/.test(gen) && /--kg-pill-up-l:/.test(gen) && !/ts-style-glass/.test(gen) && w === '', { gen: gen.length, w: w.length });

console.log('TIME ' + ((Date.now() - T0) / 1000).toFixed(1) + ' s');
console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
