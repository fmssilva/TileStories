// test10i (Node, no browser): node tests/test10i.js -> PASS/FAIL per check. Merge round P1b.2: the profile model (core/profile.js's
// profileResolve, run as the page runs it: core/theme.js, core/profile.js and services/motion.js in one context, their D, P, LAB and on
// stood in).
// [expert] Expert forces Deep, whatever time the visitor picked, and says it is locked; the others take the visitor's time, else
//   their own (Family Quick, Explorer Classic); a new audience starts from its own time (setProfile);
// [band] the age band comes from the audience: Family 7-11, Explorer and Expert 12+; an unknown audience is an Explorer;
// [look] auto = the audience's look (Family Playful), else the wall's (Explorer, Expert: the wall's Premium, or Playful when the wall
//   picks it); the visitor's own look wins over both;
// [mode] the visitor's mode (Phone = the phone's own, P3.5b2a), with no pick the wall's Default Mode (follow = the phone's), then the theme's;
// [order] base -> look -> mode -> knobs -> text step: the look's own picks win over the audience's named options, which win over the
//   wall's; the text step multiplies the sizes after the look (Playful's 17 px body at XL is 23.1, Premium's 16 at XL 21.8), the
//   colours come from the mode after the look; Reduce Motion: the visitor's, the phone's, or the wall's Reduced for everyone;
// [forget] profileForget puts every field back to a new visitor's and leaves D as it was.
// MUTATE=1: the resolver lets the visitor's time win over Expert, auto takes the wall's look first, the text step is applied before the
//   look (so the look's sizes overwrite it) and Forget keeps the audience: [expert], [look], [order] and [forget] turn red.
const fs = require('fs'), path = require('path'), vm = require('vm');
const LAB = path.join(__dirname, '..');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
const events = [];
const cx = { LAB: {}, D: { wall: {}, app: {} }, P: {}, ui: {}, on() {}, emit(k, v) { events.push(k + ':' + v) }, window: {}, console };
vm.createContext(cx); ['core/util.js', 'core/scope.js', 'core/theme.js', 'core/profile.js', 'services/motion.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(LAB, 'src', f), 'utf8'), cx));
cx.scopeExpandAll();   /* as core/boot.js does once every module has loaded: the declared fields in their cells */
const D = cx.D, P = cx.P;
if (process.env.MUTATE) {
  vm.runInContext(`var _r=profileResolve;profileResolve=function(prof,app,wall,env){var r=_r(prof,app,wall,env);if(PROFILE_LENGTHS.indexOf(prof.length)>=0)r.length=prof.length;
    if(prof.style==="auto"&&env.looks[wall(null).style])r.style=wall(null).style;return r};
    var _t=themeResolve;themeResolve=function(mode,picks){var o=_t(mode,{style:"premium",accent:picks&&picks.accent,text:picks&&picks.text});if(picks&&picks.style==="playful"){var l=themeOption("style","playful");l.shared.lengths.forEach(function(t){o[t.name]=t.value})}return o};
    profileForget=function(){var a=P.profile.audience;P.profile=profileDefaults();P.profile.audience=a}`, cx);
  console.log('MUTATION: the visitor\'s time over Expert, auto = the wall\'s look first, the text step before the look, Forget keeps the audience');
}
const env = (o) => Object.assign({ looks: { premium: { picks: {} }, playful: { picks: cx.themeOption('style', 'playful').picks } }, modes: ['light', 'dark'], themeMode: 'light', phoneMode: 'light', phoneReduce: false }, o || {});
const wall = (o) => Object.assign({ mode: 'light', style: 'premium', accent: 'heritage', roundness: 'soft', density: 'comfortable', glass: 'blur', motion: 'follow' }, o || {});
const prof = (o) => Object.assign(cx.profileDefaults(), o || {});
const R = (p, w, e) => cx.profileResolve(prof(p), D.app, () => wall(w), env(e));

// ---------- [expert] ----------
const ex = ['', 'quick', 'classic', 'deep'].map(t => R({ audience: 'expert', length: t }));
ok('[expert] Expert forces Deep whatever the visitor picked ("", quick, classic, deep), and says it is locked', ex.every(r => r.length === 'deep' && r.lengthLocked), ex.map(r => r.length));
ok('[expert] Family and Explorer take the visitor\'s time (Quick on an Explorer, Deep on a Family), unlocked',
  R({ audience: 'explorer', length: 'quick' }).length === 'quick' && R({ audience: 'family', length: 'deep' }).length === 'deep' && !R({ audience: 'family' }).lengthLocked);
ok('[expert] ...else their own (a pick of an audience puts the visit length on its own, ""): Family Quick, Explorer Classic (App › Profiles › Audience › Time)', R({ audience: 'family', length: '' }).length === 'quick' && R({ audience: 'explorer', length: '' }).length === 'classic');
P.profile = prof({ audience: 'explorer', length: 'deep' }); cx.setProfile('audience', 'family');
ok('[expert] a new audience starts from its own time (setProfile clears the time) and emits profileChanged once', P.profile.length === '' && R(P.profile).length === 'quick' && events.slice(-1)[0] === 'profileChanged:audience', [P.profile.length, events.slice(-1)]);

// ---------- [band] ----------
ok('[band] the age band: Family 7-11, Explorer 12+, Expert 12+', R({ audience: 'family' }).ageBand === '7-11' && R({ audience: 'explorer' }).ageBand === '12+' && R({ audience: 'expert' }).ageBand === '12+');
ok('[band] an unknown audience is an Explorer (12+, Classic)', R({ audience: 'nobody' }).audience === 'explorer' && R({ audience: 'nobody' }).ageBand === '12+');

// ---------- [look] ----------
ok('[look] auto: Family opens Playful (its look), Explorer and Expert the wall\'s Premium', R({ audience: 'family' }).style === 'playful' && R({ audience: 'explorer' }).style === 'premium' && R({ audience: 'expert' }).style === 'premium');
ok('[look] auto: Explorer follows the wall\'s look when the wall picks Playful; Family keeps Playful when the wall picks Premium', R({ audience: 'explorer' }, { style: 'playful' }).style === 'playful' && R({ audience: 'family' }, { style: 'premium' }).style === 'playful');
ok('[look] the visitor\'s own look wins over the audience\'s and the wall\'s (Premium on a Family, Playful on an Expert)', R({ audience: 'family', style: 'premium' }).style === 'premium' && R({ audience: 'expert', style: 'playful' }, { style: 'premium' }).style === 'playful');

// ---------- [mode] ----------
ok('[mode] the visitor\'s Dark over the wall\'s Light; Phone = the phone\'s own (dark), whatever the wall says; no pick = the wall\'s Default Mode (Dark); follow = the phone\'s (dark)',
  R({ mode: 'dark' }).mode === 'dark' && R({ mode: 'phone' }, { mode: 'light' }, { phoneMode: 'dark' }).mode === 'dark' && R({ mode: '' }, { mode: 'dark' }).mode === 'dark' && R({ mode: '' }, { mode: 'follow' }, { phoneMode: 'dark' }).mode === 'dark' && R({ mode: 'phone' }).mode === 'light');

// ---------- [order] ----------
const pe = R({ audience: 'expert' }), pf = R({ audience: 'family' });
ok('[order] the knobs: Expert\'s named roundness (Sharp) over the wall\'s Soft; Family\'s Playful look picks Round, Cobalt, Solid over both', pe.picks.roundness === 'sharp' && pe.picks.accent === 'heritage' && pf.picks.roundness === 'round' && pf.picks.accent === 'cobalt' && pf.picks.glass === 'solid', [pe.picks, pf.picks]);
const tx = (p, mode) => { const r = R(p); return cx.themeResolve(mode || r.mode, Object.assign({}, r.picks, { text: r.text })) };
const premXL = tx({ text: 'xl' }), playXL = tx({ audience: 'family', text: 'xl' }), playM = tx({ audience: 'family', text: 'm' }), premS = tx({ text: 's' });
ok('[order] the text step after the look: Premium body 16 px at XL = 21.8, S = 14.4; Playful body 17 px (its look) at XL = 23.1, at M 17',
  premXL['--ts-size-body'] === '21.8px' && premS['--ts-size-body'] === '14.4px' && playXL['--ts-size-body'] === '23.1px' && playM['--ts-size-body'] === '17px', [premXL['--ts-size-body'], premS['--ts-size-body'], playXL['--ts-size-body'], playM['--ts-size-body']]);
ok('[order] Phone text previews as M (step 1); every step is precomputed (0.9 / 1 / 1.2 / 1.36)', R({ text: 'phone' }).step === 1 && ['s', 'm', 'l', 'xl'].map(t => R({ text: t }).step).join() === '0.9,1,1.2,1.36');
const darkPlay = tx({ audience: 'family', mode: 'dark' }), darkPrem = tx({ mode: 'dark' });
ok('[order] the colours: the mode after the look (Playful dark: navy sheet #182050, Premium dark: #1C1A17, W\'s App dark, call 10)', darkPlay['--ts-sheet-open'] === '#182050' && darkPrem['--ts-sheet-open'] === '#1C1A17', [darkPlay['--ts-sheet-open'], darkPrem['--ts-sheet-open']]);
ok('[order] Reduce Motion: the visitor\'s Reduced; Phone follows the phone\'s setting; the wall\'s Reduced stills every visitor',
  R({ motion: 'reduced' }).motion.reduce && !R({ motion: 'phone' }).motion.reduce && R({ motion: 'phone' }, {}, { phoneReduce: true }).motion.reduce && R({ motion: 'phone' }, { motion: 'reduced' }).motion.reduce);
// the app's theme classes follow the resolution: one class per dimension
P.profile = prof({ audience: 'family', text: 'xl', mode: 'dark' }); D.wall.theme = wall(); cx.scopeExpandAll();
const cls = cx.themeClasses();
ok('[order] the phone\'s classes: ts-style-playful, ts-mode-dark, ts-text-xl, ts-roundness-round (one per dimension)', /ts-style-playful/.test(cls) && /ts-mode-dark/.test(cls) && /ts-text-xl/.test(cls) && /ts-roundness-round/.test(cls), cls);

// ---------- [forget] ----------
const dBefore = JSON.stringify(D.app) + JSON.stringify(D.wall);
P.profile = prof({ audience: 'expert', length: 'quick', style: 'playful', mode: 'dark', text: 'xl', motion: 'reduced', asked: true });
cx.profileForget();
ok('[forget] Forget: every P.profile field back to a new visitor\'s (Explorer, the audience\'s time, auto, phone, phone, phone, not asked)', JSON.stringify(P.profile) === JSON.stringify(cx.profileDefaults()), P.profile);
ok('[forget] ...and nothing in D changed', JSON.stringify(D.app) + JSON.stringify(D.wall) === dBefore);
console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
