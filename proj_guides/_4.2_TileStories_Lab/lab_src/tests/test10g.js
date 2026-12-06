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
// [palette] (V7a) Glass and Balloons each about 25 named colours; the roles that held one point to it and resolve to their old values.
// [rekey] (V7a) an older config's style:... cells read as their Theme's; an empty Theme cell shows its style's own value.
// MUTATE=1: ink-2 light greyed and the plaque's eyebrow paled ([contrast] red); Balloons' own accent heritage ([resolve] red); a role on
//   the wrong palette colour ([palette] red); the rekey without its dimension map ([rekey] red).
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
  D.theme.styles.find(o => o.key === 'balloons').own.accent = 'heritage';
  /* [palette]: one role points at the wrong colour of its palette; [rekey]: the loader forgets the renamed dimension */
  set(D.theme.modes[0].tokens.colours, '--ts-bg', t => t.value = '--ts-pal-glass-grey-50');
  cx.SCOPE_RENAMED_DIMS = {};
  console.log('MUTATION: ink-2 light grey, the plaque eyebrow pale, Balloons own accent heritage, the light ground on white, the rekey without its dimension map');
}

// the component options' Playful values (P3.2; call 33 h, P3.5b1): each option that varies is a declared field, its def one value per
// style (components/*.js), so Playful's own values are its Playful cells; the theme's look options keep none
const defOf = (f, key) => { const m = new RegExp('key:"' + key + '"[^}]*?def:\\{glass:"(\\w+)",balloons:"(\\w+)"\\},varies:"design"').exec(fs.readFileSync(path.join(LAB, 'src', 'components', f), 'utf8')); return m ? m[1] + '/' + m[2] : null };
const pc = { chip: defOf('chips.js', 'selected'), segmented: defOf('controls.js', 'selected'), choice: defOf('talk.js', 'selected'), iconButton: (m => m ? m[1] + '/' + m[2] : null)(/componentDef\("iconButton"[^]*?compMaterialOption\(\[[^\]]*\],\{glass:"(\w+)",balloons:"(\w+)"\}/.exec(fs.readFileSync(path.join(LAB, 'src', 'components', 'buttons.js'), 'utf8'))),   /* V7b: its Surface is its Material */ type: defOf('type.js', 'eyebrow') };
ok('[resolve] Playful\'s own component options are its cells (Premium / Playful: the chip\'s and the segmented\'s Fill, the choice\'s Fill, Solid icon buttons, sentence-case eyebrows); no look option keeps a copy',
  pc.chip === 'tint/fill' && pc.segmented === 'thumb/fill' && pc.choice === 'ring/pastel' && pc.iconButton === 'glass/solid' && pc.type === 'caps/sentence' && !cx.themeStyle("balloons").components && !cx.themeStyle("glass").components, pc);

// ---------- [contrast] in linear light ----------
const BODY = ['--ts-ink', '--ts-ink-2'], OTHER = ['--ts-ink-3', '--ts-accent-text', '--ts-correct', '--ts-wrong'];   /* V7g1: the accent AS TEXT is --ts-accent-text (Marigold's fill is orange 400, 1.8:1 on cream: a fill and a ring, never words); the ring and the fill are measured below as non-text */
const GROUNDS = ['--ts-surface', '--ts-surface-2', '--ts-bg', '--ts-bar', '--ts-sheet-open', '--ts-panel', '--ts-tonal'];
const accents = D.theme.knobs.filter(o => o.knob === 'accent').map(o => o.option);
const bad = [], WHITE = [255, 255, 255, 1], BLACK = [0, 0, 0, 1];
let pairs = 0;
const need = (tag, fg, bg, bar, base) => { pairs++; const r = cx.themeContrast(cx.themeRgba(fg), cx.themeRgba(bg), base); if (!(r >= bar)) bad.push(tag + ' ' + r.toFixed(2) + ' (needs ' + bar + ')') };
/* V7g1: the glass is measured as Unity composes it: its tint at its LINEAR opacity (--ts-glass-opacity), over white or black. The Lab's CSS alpha is that opacity
   re-derived for the browser's gamma blend over white (themeGlassCss); read as a linear alpha it is far too thin (Glass dark: ink 3.0:1 where Unity's 0.92 gives 6.6:1) */
const unityGlass = (v, tok, style, mk) => { const g = cx.themeGlassAt(style, mk); return g && v[tok] === g.css ? g.tint + '@' + g.op : v[tok] };
[['premium', 'glass'], ['playful', 'balloons']].forEach(([look, style]) => ['light', 'dark'].forEach(mk => accents.forEach(acc => {
  const v = cx.themeResolve(mk, { style, accent: acc }), tag = look + '/' + mk + '/' + acc + ': ', glass = unityGlass(v, '--ts-app-glass', style, mk), label = unityGlass(v, '--ts-wall-label', style, mk);
  GROUNDS.forEach(g => need(tag + '--ts-accent-ring on ' + g + ' (non-text 3:1)', v['--ts-accent-ring'] || v['--ts-accent'], v[g], 3));
  GROUNDS.forEach(g => { BODY.forEach(f => need(tag + f + ' on ' + g, v[f], v[g], 7)); OTHER.forEach(f => need(tag + f + ' on ' + g, v[f], v[g], 4.5)) });
  need(tag + '--ts-on-accent on --ts-accent', v['--ts-on-accent'], v['--ts-accent'], 4.5);
  ['--ts-on-scrim', '--ts-on-scrim-2'].forEach(f => need(tag + f + ' on --ts-scrim-hero over white', v[f], v['--ts-scrim-hero'], 7, WHITE));
  need(tag + '--ts-wall-label-ink on --ts-wall-label over white', v['--ts-wall-label-ink'], label, 4.5, WHITE);
  need(tag + '--ts-wall-label-ink on --ts-wall-label over black', v['--ts-wall-label-ink'], label, 4.5, BLACK);
  ['--ts-ink', '--ts-ink-2'].forEach(f => { need(tag + f + ' on --ts-app-glass over white', v[f], glass, 4.5, WHITE); need(tag + f + ' on --ts-app-glass over black', v[f], glass, 4.5, BLACK) });
  // round L2b: On tap's composed bodies, their words on their own ground (the balloon's and the plank's worst side), the line's core on its halo
  [['--ts-ontap-face', ['--ts-ontap-ink', '--ts-ontap-ink-2', '--ts-ontap-eye']], ['--ts-mat-balloon', ['--ts-ontap-ink', '--ts-ontap-ink-2', '--ts-ontap-eye']], ['--ts-mat-wood-2', ['--ts-mat-wood-ink', '--ts-mat-wood-ink-2', '--ts-mat-wood-eye']],
    ['--ts-mat-paper', ['--ts-mat-paper-ink', '--ts-mat-paper-ink-2', '--ts-mat-paper-eye']]].forEach(gw => gw[1].forEach(f => need(tag + f + ' on ' + gw[0], v[f], v[gw[0]], 4.5)));
  need(tag + '--ts-ontap-line on --ts-ontap-halo', v['--ts-ontap-line'], v['--ts-ontap-halo'], 3, WHITE);
})));
ok(`[contrast] linear light: Premium and Playful x light and dark x ${accents.length} accents, ${pairs} pairs: body 7:1, other text 4.5:1`, bad.length === 0 && pairs > 700, [...new Set(bad.map(b => b.replace(/\/(heritage|azulejo|terracotta|garden|cobalt):/, '/*:').replace(/ [0-9.]+ \(needs.*/, '')))]);
// the arithmetic itself (the linear blend, the ratio): black on white is 21:1; 50 % black over white in linear light is not sRGB's grey
const mid = cx.themeOver([0, 0, 0, 0.5], WHITE);
ok('[contrast] the helpers: black on white 21:1, a colour on itself 1:1, 50 % black over white blends in linear light (188, not sRGB\'s 128)',
  Math.abs(cx.themeContrast(BLACK, WHITE) - 21) < 0.01 && Math.abs(cx.themeContrast(WHITE, WHITE) - 1) < 1e-9 && mid[0] === 188, mid);

// ---------- [resolve] ----------
const own = k => cx.scopeFull('D.app.theme.' + k, c => cx.themeOwn(c.theme,k));
const P = cx.P;
D.app.theme.accent = cx.scopeFull('D.app.theme.accent', c => c.theme === 'premium' ? 'garden' : cx.themeOwn(c.theme,'accent'));
D.app.theme.roundness = cx.scopeFull('D.app.theme.roundness', c => c.theme === 'premium' ? 'sharp' : cx.themeOwn(c.theme,'roundness'));
P.profile.theme = 'premium'; P.profile.mode = 'light';
let p = cx.themePicks();
ok('[resolve] Premium (Glass): its cells show (Garden, Sharp)', p.style === 'glass' && p.accent === 'garden' && p.roundness === 'sharp' && cx.themeResolve('light', p)['--ts-accent'] === '#174F33' && cx.themeResolve('light', p)['--ts-radius-m'] === '8px', p);
P.profile.theme = 'playful'; P.profile.mode = 'dark'; p = cx.themePicks();
const pv = cx.themeResolve('dark', p);
ok('[resolve] Playful (Balloons): its cells hold its style\'s own Marigold (the main, V7d), Round; no blur (the Glass knob\'s Solid folded in); its dark accent, radii, glass, face and text sizes', p.style === 'balloons' && p.accent === 'marigold' && p.roundness === 'round' && p.glass === undefined && String(pv['--ts-app-glass-blur']) === '0' &&
  pv['--ts-accent'] === '#FFB14A' && pv['--ts-radius-m'] === '16px' && pv['--ts-app-glass'] === '#262E6B' && pv['--ts-size-body'] === '17px' && pv['--ts-ink'] === '#FFF8EC' &&
  cx.themeStyle("balloons").type.displayFont === 'fredoka_semibold', [p, pv['--ts-accent'], pv['--ts-radius-m'], pv['--ts-app-glass'], pv['--ts-size-body']]);
D.app.theme.accent['theme:playful|mode:dark'] = 'garden'; p = cx.themePicks();
ok('[resolve] ...a Playful cell written Garden shows Garden on Playful (no style pick over a cell)', p.accent === 'garden' && cx.themeResolve('dark', p)['--ts-accent'] === '#8FD19E', [p.accent, cx.themeResolve('dark', p)['--ts-accent']]);
D.app.theme.accent = own('accent'); D.app.theme.roundness = own('roundness'); P.profile.theme = 'premium'; P.profile.mode = 'phone';

// ---------- [palette] (V7a): each style's palette resolves every role to the value it held before (HEAD's values, frozen below) ----------
const FROZEN = { 'light|glass': { '--ts-bg': '#F4F0E8', '--ts-ink': '#14110D', '--ts-ink-2': '#3D362D', '--ts-on-scrim': '#FFFFFF', '--ts-accent': '#1E3A8A', '--ts-status-0': '#2E7D32' },
  'dark|glass': { '--ts-ink': '#F6F1E8', '--ts-accent': '#F2B544' }, 'light|balloons': { '--ts-ink': '#1B1446', '--ts-ink-2': '#3B3272', '--ts-bg': '#F7F2E7', '--ts-sheet-open': '#FFF8EC' },
  'dark|balloons': { '--ts-app-glass': '#262E6B' } };
const palBad = [];
Object.keys(FROZEN).forEach(k => { const [mode, style] = k.split('|'), th = Object.keys(D.app.themes).find(x => D.app.themes[x] === style), r = cx.themeResolve(mode, Object.assign({}, cx.wallThemeAt({ theme: th, mode }), { style }));
  Object.keys(FROZEN[k]).forEach(n => { if (String(r[n]).toUpperCase() !== FROZEN[k][n].toUpperCase()) palBad.push(k + ' ' + n + ' ' + r[n]) }) });
const pals = D.theme.styles.map(s => (s.palette || []).length), refs = JSON.stringify(D.theme.modes).match(/--ts-pal-glass-/g) || [], cross = JSON.stringify(D.theme.styles.find(s => s.key === 'balloons')).match(/"value":"--ts-pal-glass-/g);
ok(`[palette] Glass ${pals[0]} and Balloons ${pals[1]} named colours; ${refs.length} Glass roles point to their palette, none of Balloons to Glass's; every frozen role resolves to its old value`, pals.every(n => n >= 20 && n <= 30) && refs.length > 50 && !cross && palBad.length === 0, palBad);

// ---------- [rekey] (V7a): an older config keyed by Style reads as its Theme; an empty Theme cell shows its style's own value ----------
const old = { 'style:premium|mode:light': 'garden', 'style:premium|mode:dark': 'azulejo', 'style:playful|mode:light': 'terracotta', 'style:playful|mode:dark': '' };
const re = cx.scopeOtherKeys('D.app.theme.accent', old) ? cx.scopeRekey('D.app.theme.accent', old) : old;
D.app.theme.accent = re; P.profile.theme = 'playful'; P.profile.mode = 'dark'; const emptyShows = cx.themePicks().accent; D.app.theme.accent = own('accent'); P.profile.theme = 'premium'; P.profile.mode = 'phone';
ok('[rekey] an older config\'s cells (style:premium|mode:light...) read as their Theme\'s (theme:premium|mode:light) through the loader\'s re-key; the empty Playful dark cell shows Balloons\' own Marigold',
  re['theme:premium|mode:light'] === 'garden' && re['theme:premium|mode:dark'] === 'azulejo' && re['theme:playful|mode:light'] === 'terracotta' && !Object.keys(re).some(k => /^style:/.test(k)) && emptyShows === 'marigold', [re, emptyShows]);
console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
