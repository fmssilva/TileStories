// test10g (Node, no browser, 1 s): node tests/test10g.js -> PASS/FAIL per check. The Lab's theme table (core/theme.js's D.theme) on its
// own: the Lab -> Unity token contract is Unity's ThemeParityTests' (M2.0, round L2b); this file keeps what only the Lab can say.
// [contrast] composed in linear light (ThemeContrastTests' LinearOver): Premium and Playful x light and dark x every accent option:
//   body text (ink, ink-2) 7:1 on every ground (the dark --ts-surface-2 is Unity's #26231F), other text 4.5:1, the accent's own words on
//   it 4.5:1, the hero's words over its scrim over pure white 7:1, the app glass's words over its glass over white and black 4.5:1; round
//   L2b: On tap's composed bodies (plaque, balloon, plank, note): their title, line and eyebrow 4.5:1 on their ground, the line's core 3:1
//   on its halo; the helpers' arithmetic.
// [resolve] Playful's component options are its cells; each knob is the cell of the phone's style and mode, nothing over it (call 33 h):
//   Premium's cells set to Garden and Sharp show them; Playful's cells hold its own Cobalt, Round, Solid; a Playful cell written Garden
//   shows Garden on Playful.
// MUTATE=1: ink-2 light greyed and the plaque's eyebrow paled ([contrast] red); Playful's own accent heritage ([resolve] red).
const fs = require('fs'), path = require('path'), vm = require('vm');
const LAB = path.join(__dirname, '..'), FW = path.join(LAB, '..', '..', '..', 'TileStories', 'Assets', 'Framework');
const USS = fs.readFileSync(path.join(FW, 'Services', 'Runtime', 'Ui', 'Theme', 'Generated', 'Theme.default.uss'), 'utf8');
const CARD_USS = fs.readFileSync(path.join(FW, 'Card', 'Runtime', 'Sheet', 'Screen', 'CardTokens.uss'), 'utf8');
const ASSET = fs.readFileSync(path.join(FW, 'Services', 'Runtime', 'Resources', 'TileStories', 'Themes', 'Theme.default.asset'), 'utf8');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
const T0 = Date.now();

// ---------- the Lab's table: core/theme.js run as the page runs it (its D, P and on stand in) ----------
const cx = { LAB: {}, D: { wall: {}, app: {} }, P: {}, ui: {}, FIELDS: {}, on() {}, emit() {}, pipe(n, v) { return v }, window: {}, console };   /* FIELDS: core/catalogues.js's element kinds (scope.js declares their words; none here) */
vm.createContext(cx); ['core/util.js', 'core/scope.js', 'core/theme.js', 'core/profile.js', 'services/language.js', 'services/motion.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(LAB, 'src', f), 'utf8'), cx));
cx.scopeExpandAll();   /* as core/boot.js does: the declared fields in their cells */
const D = cx.D;
if (process.env.MUTATE) {
  const set = (list, name, f) => { const t = list.find(x => x.name === name); f(t, list) };
  set(D.theme.modes[0].tokens.colours, '--ts-ink-2', t => t.value = '#999999');
  set(D.theme.modes[0].tokens.colours, '--ts-ontap-eye', t => t.value = '#C9A86A');
  D.theme.knobs.find(o => o.knob === 'style' && o.option === 'playful').own.accent = 'heritage';
  console.log('MUTATION: ink-2 light grey, the plaque eyebrow pale, Playful own accent heritage');
}

// the component options' Playful values (P3.2; call 33 h, P3.5b1): each option that varies is a declared field, its def one value per
// style (components/*.js), so Playful's own values are its Playful cells; the theme's look options keep none
const defOf = (f, key) => { const m = new RegExp('key:"' + key + '"[^}]*?def:\\{premium:"(\\w+)",playful:"(\\w+)"\\},varies:"design"').exec(fs.readFileSync(path.join(LAB, 'src', 'components', f), 'utf8')); return m ? m[1] + '/' + m[2] : null };
const pc = { chip: defOf('chips.js', 'selected'), segmented: defOf('controls.js', 'selected'), choice: defOf('talk.js', 'selected'), iconButton: defOf('buttons.js', 'surface'), type: defOf('type.js', 'eyebrow') };
ok('[resolve] Playful\'s own component options are its cells (Premium / Playful: the chip\'s and the segmented\'s Fill, the choice\'s Fill, Solid icon buttons, sentence-case eyebrows); no look option keeps a copy',
  pc.chip === 'tint/fill' && pc.segmented === 'thumb/fill' && pc.choice === 'ring/pastel' && pc.iconButton === 'glass/solid' && pc.type === 'caps/sentence' && !cx.themeOption('style', 'playful').components && !cx.themeOption('style', 'premium').components, pc);

// ---------- [contrast] in linear light ----------
const BODY = ['--ts-ink', '--ts-ink-2'], OTHER = ['--ts-ink-3', '--ts-accent', '--ts-accent-text', '--ts-correct', '--ts-wrong'];
const GROUNDS = ['--ts-surface', '--ts-surface-2', '--ts-bg', '--ts-bar', '--ts-sheet-open', '--ts-panel', '--ts-tonal'];
const accents = D.theme.knobs.filter(o => o.knob === 'accent').map(o => o.option);
const bad = [], WHITE = [255, 255, 255, 1], BLACK = [0, 0, 0, 1];
let pairs = 0;
const need = (tag, fg, bg, bar, base) => { pairs++; const r = cx.themeContrast(cx.themeRgba(fg), cx.themeRgba(bg), base); if (!(r >= bar)) bad.push(tag + ' ' + r.toFixed(2) + ' (needs ' + bar + ')') };
['premium', 'playful'].forEach(look => ['light', 'dark'].forEach(mk => accents.forEach(acc => {
  const v = cx.themeResolve(mk, { look, accent: acc }), tag = look + '/' + mk + '/' + acc + ': ';
  GROUNDS.forEach(g => { BODY.forEach(f => need(tag + f + ' on ' + g, v[f], v[g], 7)); OTHER.forEach(f => need(tag + f + ' on ' + g, v[f], v[g], 4.5)) });
  need(tag + '--ts-on-accent on --ts-accent', v['--ts-on-accent'], v['--ts-accent'], 4.5);
  ['--ts-on-scrim', '--ts-on-scrim-2'].forEach(f => need(tag + f + ' on --ts-scrim-hero over white', v[f], v['--ts-scrim-hero'], 7, WHITE));
  need(tag + '--ts-wall-label-ink on --ts-wall-label over white', v['--ts-wall-label-ink'], v['--ts-wall-label'], 4.5, WHITE);
  need(tag + '--ts-wall-label-ink on --ts-wall-label over black', v['--ts-wall-label-ink'], v['--ts-wall-label'], 4.5, BLACK);
  ['--ts-ink', '--ts-ink-2'].forEach(f => { need(tag + f + ' on --ts-app-glass over white', v[f], v['--ts-app-glass'], 4.5, WHITE); need(tag + f + ' on --ts-app-glass over black', v[f], v['--ts-app-glass'], 4.5, BLACK) });
  // round L2b: On tap's composed bodies, their words on their own ground (the balloon's and the plank's worst side), the line's core on its halo
  [['--ts-ontap-face', ['--ts-ontap-ink', '--ts-ontap-ink-2', '--ts-ontap-eye']], ['--ts-ontap-balloon', ['--ts-ontap-ink', '--ts-ontap-ink-2', '--ts-ontap-eye']], ['--ts-ontap-wood-2', ['--ts-ontap-wood-ink', '--ts-ontap-wood-ink-2', '--ts-ontap-wood-eye']],
    ['--ts-ontap-note', ['--ts-ontap-note-ink', '--ts-ontap-note-ink-2', '--ts-ontap-note-eye']]].forEach(gw => gw[1].forEach(f => need(tag + f + ' on ' + gw[0], v[f], v[gw[0]], 4.5)));
  need(tag + '--ts-ontap-line on --ts-ontap-halo', v['--ts-ontap-line'], v['--ts-ontap-halo'], 3, WHITE);
})));
ok(`[contrast] linear light: Premium and Playful x light and dark x ${accents.length} accents, ${pairs} pairs: body 7:1, other text 4.5:1`, bad.length === 0 && pairs > 700, [...new Set(bad.map(b => b.replace(/\/(heritage|azulejo|terracotta|garden|cobalt):/, '/*:').replace(/ [0-9.]+ \(needs.*/, '')))]);
// the arithmetic itself (the linear blend, the ratio): black on white is 21:1; 50 % black over white in linear light is not sRGB's grey
const mid = cx.themeOver([0, 0, 0, 0.5], WHITE);
ok('[contrast] the helpers: black on white 21:1, a colour on itself 1:1, 50 % black over white blends in linear light (188, not sRGB\'s 128)',
  Math.abs(cx.themeContrast(BLACK, WHITE) - 21) < 0.01 && Math.abs(cx.themeContrast(WHITE, WHITE) - 1) < 1e-9 && mid[0] === 188, mid);

// ---------- [resolve] ----------
const own = k => cx.scopeFull('D.app.theme.' + k, c => cx.themeStyleOwn(c.style, k));
const P = cx.P;
D.app.theme.accent = cx.scopeFull('D.app.theme.accent', c => c.style === 'premium' ? 'garden' : cx.themeStyleOwn(c.style, 'accent'));
D.app.theme.roundness = cx.scopeFull('D.app.theme.roundness', c => c.style === 'premium' ? 'sharp' : cx.themeStyleOwn(c.style, 'roundness'));
P.profile.style = 'premium'; P.profile.mode = 'light';
let p = cx.themePicks();
ok('[resolve] Premium: its cells show (Garden, Sharp)', p.style === 'premium' && p.accent === 'garden' && p.roundness === 'sharp' && cx.themeResolve('light', p)['--ts-accent'] === '#174F33' && cx.themeResolve('light', p)['--ts-radius-m'] === '8px', p);
P.profile.style = 'playful'; P.profile.mode = 'dark'; p = cx.themePicks();
const pv = cx.themeResolve('dark', p);
ok('[resolve] Playful: its cells hold its own Cobalt, Round, Solid; its dark accent, radii, glass, face and text sizes', p.accent === 'cobalt' && p.roundness === 'round' && p.glass === 'solid' &&
  pv['--ts-accent'] === '#FFC83D' && pv['--ts-radius-m'] === '16px' && pv['--ts-app-glass'] === '#182050@0.97' && pv['--ts-size-body'] === '17px' && pv['--ts-ink'] === '#FFF8EC' &&
  cx.themeOption('style', 'playful').type.displayFont === 'fredoka_semibold', [p, pv['--ts-accent'], pv['--ts-radius-m'], pv['--ts-app-glass'], pv['--ts-size-body']]);
D.app.theme.accent['style:playful|mode:dark'] = 'garden'; p = cx.themePicks();
ok('[resolve] ...a Playful cell written Garden shows Garden on Playful (no style pick over a cell)', p.accent === 'garden' && cx.themeResolve('dark', p)['--ts-accent'] === '#8FD19E', [p.accent, cx.themeResolve('dark', p)['--ts-accent']]);
D.app.theme.accent = own('accent'); D.app.theme.roundness = own('roundness'); P.profile.style = 'premium'; P.profile.mode = 'phone';
console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
