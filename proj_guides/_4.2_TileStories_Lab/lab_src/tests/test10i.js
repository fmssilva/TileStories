// test10i (Node, no browser): node tests/test10i.js -> PASS/FAIL per check. Merge round P1b.2: the profile model (core/profile.js's
// profileResolve, run as the page runs it: core/theme.js, core/profile.js and services/motion.js in one context, their D, P, LAB and on
// stood in).
// [expert] the dimensions are independent (call 36 c): every audience, Expert too, takes the visitor's visit length, unlocked, else the
//   visit length's own visitor default (Classic); a new audience keeps the visit length (setProfile changes one dimension);
// [band] the age band comes from the audience: Fun 7-11, Expert 12+; an unknown audience is the default, Expert;
// [look] the style is its own dimension: every audience opens on the style's visitor default (the wall's Premium, or Playful when the
//   wall picks it), never an audience's own; the visitor's own style wins;
// [mode] the visitor's mode (Phone = the phone's own, P3.5b2a), with no pick the wall's Default Mode (follow = the phone's), then the theme's;
// [order] base -> style -> mode -> knobs -> text step: each knob is the cell of the visitor's style and mode, nothing over it (call 33 h:
//   Playful's Cobalt, Round, Solid are its cells, and a Playful cell written Sharp shows Sharp; call 37 a: Expert has no Sharp of its
//   own); the text step multiplies the sizes after the style (Playful's 17 px body at XL is 23.1, Premium's 16 at XL 21.8), the colours
//   come from the mode after the style; Reduce Motion: the visitor's, the phone's, or the wall's Reduced for everyone;
// [forget] profileForget puts every field back to a new visitor's and leaves D as it was.
// MUTATE=1: Expert locks Deep again, Fun opens Playful, a style's own option wins over the cell (the old precedence) with the
//   text step before the style, and Forget keeps the audience: [expert], [look], [order] and [forget] turn red.
const fs = require('fs'), path = require('path'), vm = require('vm');
const LAB = path.join(__dirname, '..');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
const events = [];
const cx = { LAB: {}, D: { wall: {}, app: {} }, P: {}, ui: {}, FIELDS: {}, on() {}, emit(k, v) { events.push(k + ':' + v) }, pipe(n, v) { return v }, window: {}, console };   /* FIELDS: core/catalogues.js's element kinds (scope.js declares their words; none here) */
vm.createContext(cx); ['core/util.js', 'core/scope.js', 'core/theme.js', 'core/profile.js', 'services/motion.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(LAB, 'src', f), 'utf8'), cx));
cx.scopeExpandAll();   /* as core/boot.js does once every module has loaded: the declared fields in their cells */
const D = cx.D, P = cx.P;
if (process.env.MUTATE) {
  vm.runInContext(`var _r=profileResolve;profileResolve=function(prof,app,wall,env){var r=_r(prof,app,wall,env);if(r.audience==="expert")r.length="deep";
    if(r.audience==="fun"&&!prof.style)r.style="playful";SCOPE_KNOB_SLOTS.forEach(function(k){var o=themeStyleOwn(r.style,k);if(o)r.picks[k]=o});return r};
    var _t=themeResolve;themeResolve=function(mode,picks){var o=_t(mode,{theme:"premium",accent:picks&&picks.accent,text:picks&&picks.text});if(picks&&picks.style==="playful"){var l=themeStyle("balloons");l.shared.lengths.forEach(function(t){o[t.name]=t.value})}return o};
    profileForget=function(){var a=P.profile.audience;P.profile=profileDefaults();P.profile.audience=a}`, cx);
  console.log('MUTATION: Expert locks Deep, Fun opens Playful, a style\'s own option over the cell, the text step before the style, Forget keeps the audience');
}
const env = (o) => Object.assign({ themes: { premium: 'glass', playful: 'balloons' }, modes: ['light', 'dark'], themeMode: 'light', phoneMode: 'light', phoneReduce: false }, o || {});
const wall = (o) => Object.assign({ mode: 'light', theme: 'premium', accent: 'heritage', roundness: 'soft', density: 'comfortable', glass: 'blur', motion: 'follow' }, o || {});
const prof = (o) => Object.assign(cx.profileDefaults(), o || {});
const R = (p, w, e) => cx.profileResolve(prof(p), D.app, () => wall(w), env(e));

// ---------- [expert] ----------
const ex = ['quick', 'classic', 'deep'].map(t => R({ audience: 'expert', length: t }));
ok('[expert] Expert takes the visitor\'s visit length (Quick, Classic, Deep), never locked on Deep (call 36 c)', ex.map(r => r.length).join() === 'quick,classic,deep' && ex.every(r => !r.lengthLocked), ex.map(r => r.length));
ok('[expert] Fun takes the visitor\'s visit length too (Quick and Deep on a Fun), unlocked',
  R({ audience: 'fun', length: 'quick' }).length === 'quick' && R({ audience: 'fun', length: 'deep' }).length === 'deep' && !R({ audience: 'fun' }).lengthLocked);
ok('[expert] ...with no pick, the visit length\'s own visitor default (Classic, App › 1.1) for every audience', ['expert', 'fun'].every(a => R({ audience: a, length: '' }).length === 'classic'), ['expert', 'fun'].map(a => R({ audience: a, length: '' }).length));
P.profile = prof({ audience: 'fun', length: 'deep' }); cx.setProfile('audience', 'expert');
ok('[expert] a new audience keeps the visitor\'s visit length (setProfile changes one dimension) and emits profileChanged once', P.profile.length === 'deep' && R(P.profile).length === 'deep' && events.slice(-1)[0] === 'profileChanged:audience', [P.profile.length, events.slice(-1)]);

// ---------- [band] ----------
ok('[band] the age band: Fun 7-11, Expert 12+', R({ audience: 'fun' }).ageBand === '7-11' && R({ audience: 'expert' }).ageBand === '12+');
ok('[band] an unknown audience is the default, Expert (12+); no family or explorer audience', R({ audience: 'nobody' }).audience === 'expert' && R({ audience: 'nobody' }).ageBand === '12+' && R({ audience: 'family' }).audience === 'expert' && R({ audience: 'explorer' }).audience === 'expert');

// ---------- [look] ----------
ok('[look] every audience opens on the style\'s visitor default, the wall\'s Premium (Fun is not Playful of its own: call 36 c)', ['expert', 'fun'].every(a => R({ audience: a, theme: '' }).theme === 'premium' && R({ audience: a, theme: '' }).style === 'glass'), ['expert', 'fun'].map(a => R({ audience: a, theme: '' }).style));
ok('[look] ...and Playful for every audience when the wall picks Playful', ['expert', 'fun'].every(a => R({ audience: a, theme: '' }, { theme: 'playful' }).theme === 'playful' && R({ audience: a, theme: '' }, { theme: 'playful' }).style === 'balloons'));
ok('[look] the visitor\'s own style wins over the wall\'s (Premium on a Fun, Playful on an Expert)', R({ audience: 'fun', theme: 'premium' }).style === 'glass' && R({ audience: 'expert', theme: 'playful' }, { theme: 'premium' }).style === 'balloons');

// ---------- [mode] ----------
ok('[mode] the visitor\'s Dark over the wall\'s Light; Phone = the phone\'s own (dark), whatever the wall says; no pick = the wall\'s Default Mode (Dark); follow = the phone\'s (dark)',
  R({ mode: 'dark' }).mode === 'dark' && R({ mode: 'phone' }, { mode: 'light' }, { phoneMode: 'dark' }).mode === 'dark' && R({ mode: '' }, { mode: 'dark' }).mode === 'dark' && R({ mode: '' }, { mode: 'follow' }, { phoneMode: 'dark' }).mode === 'dark' && R({ mode: 'phone' }).mode === 'light');

// ---------- [order] ----------
// the knobs resolved on the page's own cells (wallThemeAt: the app's default, each knob the cell of the options), as the phone does
const RC = (p, e) => cx.profileResolve(prof(p), D.app, cx.wallThemeAt, env(e));
const pe = RC({ audience: 'expert' }), pf = RC({ audience: 'fun' }), py = RC({ theme: 'playful' }), pyx = RC({ theme: 'playful', audience: 'expert' });
ok('[order] the knobs: the cell of the visitor\'s style and mode, whatever the audience (Expert and Fun on Premium: Soft, Heritage; no audience Sharp)', ['soft', 'heritage'].join() === [pe.picks.roundness, pe.picks.accent].join() && JSON.stringify(pe.picks) === JSON.stringify(pf.picks), [pe.picks, pf.picks]);
ok('[order] ...Playful\'s cells hold the own Round of Balloons, Marigold (V7d) (for an Expert too: the cell, nothing over it)', py.picks.roundness === 'round' && py.picks.accent === 'marigold' && py.picks.style === 'balloons' && JSON.stringify(py.picks) === JSON.stringify(pyx.picks), [py.picks, pyx.picks]);
const keepR = JSON.stringify(D.app.theme.roundness); D.app.theme.roundness['theme:playful|mode:light'] = 'sharp';
ok('[order] ...a Playful cell written Sharp shows Sharp on Playful (no style pick over a cell, call 33 h)', RC({ theme: 'playful' }).picks.roundness === 'sharp', RC({ theme: 'playful' }).picks.roundness);
D.app.theme.roundness = JSON.parse(keepR);
const tx = (p, mode) => { const r = RC(p); return cx.themeResolve(mode || r.mode, Object.assign({}, r.picks, { text: r.text })) };
const premXL = tx({ text: 'xl' }), playXL = tx({ theme: 'playful', text: 'xl' }), playM = tx({ theme: 'playful', text: 'm' }), premS = tx({ text: 's' });
ok('[order] the text step after the style: Premium body 16 px at XL = 21.8, S = 14.4; Playful body 17 px (its style) at XL = 23.1, at M 17',
  premXL['--ts-size-body'] === '21.8px' && premS['--ts-size-body'] === '14.4px' && playXL['--ts-size-body'] === '23.1px' && playM['--ts-size-body'] === '17px', [premXL['--ts-size-body'], premS['--ts-size-body'], playXL['--ts-size-body'], playM['--ts-size-body']]);
ok('[order] Phone text previews as M (step 1); every step is precomputed (0.9 / 1 / 1.2 / 1.36)', R({ text: 'phone' }).step === 1 && ['s', 'm', 'l', 'xl'].map(t => R({ text: t }).step).join() === '0.9,1,1.2,1.36');
const darkPlay = tx({ theme: 'playful', mode: 'dark' }), darkPrem = tx({ mode: 'dark' });
ok('[order] the colours: the mode after the style (Playful dark: navy sheet #182050, Premium dark: #1C1A17, W\'s App dark, call 10)', darkPlay['--ts-sheet-open'] === '#182050' && darkPrem['--ts-sheet-open'] === '#1C1A17', [darkPlay['--ts-sheet-open'], darkPrem['--ts-sheet-open']]);
ok('[order] Reduce Motion: the visitor\'s Reduced; Phone follows the phone\'s setting; the wall\'s Reduced stills every visitor',
  R({ motion: 'reduced' }).motion.reduce && !R({ motion: 'phone' }).motion.reduce && R({ motion: 'phone' }, {}, { phoneReduce: true }).motion.reduce && R({ motion: 'phone' }, { motion: 'reduced' }).motion.reduce);
// the app's theme classes follow the resolution: one class per dimension (the wall declares no override: the app's cells)
P.profile = prof({ audience: 'expert', theme: 'playful', text: 'xl', mode: 'dark' }); D.wall.theme = {};
const cls = cx.themeClasses();
ok('[order] the phone\'s classes: ts-style-balloons, ts-mode-dark, ts-text-xl, ts-roundness-round (Playful\'s cell, for an Expert: one per dimension)', /ts-style-balloons/.test(cls) && /ts-mode-dark/.test(cls) && /ts-text-xl/.test(cls) && /ts-roundness-round/.test(cls), cls);

// ---------- [forget] ----------
const dBefore = JSON.stringify(D.app) + JSON.stringify(D.wall);
P.profile = prof({ audience: 'expert', length: 'quick', theme: 'playful', mode: 'dark', text: 'xl', motion: 'reduced', asked: true });
cx.profileForget();
ok('[forget] Forget: every P.profile field back to a new visitor\'s (Expert, the audience\'s time, auto, phone, phone, phone, not asked)', JSON.stringify(P.profile) === JSON.stringify(cx.profileDefaults()), P.profile);
ok('[forget] ...and nothing in D changed', JSON.stringify(D.app) + JSON.stringify(D.wall) === dBefore);
console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
