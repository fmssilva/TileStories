// test10r (Node, no browser): node tests/test10r.js -> PASS/FAIL per check. Merge round P2.3b: the motion service,
// services/motion.js, run as the page runs it (core/theme.js, core/profile.js and the service in one context, the page's roots stood in),
// LANG_MOTION_MAP.md §3.2:
// [rule] reduceMotionFor(pick, level, phoneReduce) over the level (follow, calm, reduced) x the visitor (phone, reduced) x the phone (on,
//   off): reduced by the wall's level, the visitor's Reduced, or the phone when the visitor's pick is The phone's; calm is the level
//   Calm; why names the first reason (the wall, the visitor, the phone; Calm alone: the wall; nothing: "");
// [kinds] motionOfFor over every kind and level: every value one of play, fade, cut, still, hold, off; Follow plays everything; Calm stops
//   only the ambient loops, a video's autoplay and a 3D model's spin (the transitions stay); Reduced: a transition, an entrance and a
//   travel and a feedback flash fade (Under Reduce Motion = Fades) or cut (Cuts), a scroll jumps, the loops stop; the visitor's gate only ever picks a quieter
//   form (no level louder than the one before); the six kinds P4.0's effect resolver reads exist (call 18); an unknown kind throws;
// [asked] every motionOf("<kind>") a module of src/ asks names a kind of the table (a kind asked for and missing fails);
// [tokens] the knob's Reduced option keeps a 0.2 s fade on every duration token (call 15, C13) and its cut set puts every one at 0 s,
//   the same names as the theme's own durations (the Fade and Cuts of the phone's CSS); the resolved profile carries {reduce, calm, why};
//   motionEase: Unity's names, and the catalogue's overshoot and spring both out-back (UI Toolkit has no spring).
// MUTATE=1: the phone's setting ignored, Calm stopping the transitions, Cuts ignored, an unknown kind answered "play": [rule], [kinds]
//   turn red.
const fs = require('fs'), path = require('path'), vm = require('vm');
const LAB = path.join(__dirname, '..'), SRC = path.join(LAB, 'src');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
let src = fs.readFileSync(path.join(SRC, 'services', 'motion.js'), 'utf8').replace(/\r\n/g, '\n');
if (process.env.MUTATE) {
  const mut = [['pick==="phone"&&phoneReduce?"the phone"', 'false?"the phone"'],
    ['level:["play","play","reduced"]},\n  "travel"', 'level:["play","off","reduced"]},\n  "travel"'],
    ['return v==="reduced"?(reduced==="cut"?"cut":"fade"):v', 'return v==="reduced"?"fade":v'],
    ['if(!k)throw new Error(', 'if(!k)return"play";if(0)throw new Error(']];
  mut.forEach(m => { if (src.indexOf(m[0]) < 0) { console.log('MUTATION NOT APPLIED: ' + m[0]); process.exit(1) } src = src.replace(m[0], m[1]) });
  console.log('MUTATION: the phone ignored, Calm stopping the transitions, Cuts ignored, an unknown kind played');
}
const cx = { LAB: {}, D: { wall: {}, app: {} }, P: {}, FIELDS: {}, on() {}, emit() {}, window: {}, console };   /* FIELDS: core/catalogues.js's element kinds (scope.js declares their words; none here) */
vm.createContext(cx);
['core/ext.js', 'core/scope.js', 'core/theme.js', 'core/profile.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), cx));
vm.runInContext(src, cx);
const run = s => vm.runInContext(s, cx);
const F = (pick, level, phone) => cx.reduceMotionFor(pick, level, phone);

// ---------- [rule] ----------
const rows = [];
['follow', 'calm', 'reduced'].forEach(level => ['phone', 'reduced'].forEach(pick => [false, true].forEach(phone => {
  const r = F(pick, level, phone), want = level === 'reduced' || pick === 'reduced' || (pick === 'phone' && phone);
  const why = level === 'reduced' ? 'the wall' : pick === 'reduced' ? 'the visitor' : pick === 'phone' && phone ? 'the phone' : level === 'calm' ? 'the wall' : '';
  rows.push([level, pick, phone, r.reduce === want && r.calm === (level === 'calm') && r.why === why, r]);
})));
ok('[rule] the 12 cases (level x the visitor x the phone): reduced by the wall\'s Reduced, the visitor\'s Reduced, or the phone under The phone\'s; calm = the level Calm; why the first reason', rows.every(x => x[3]), rows.filter(x => !x[3]));
ok('[rule] the phone asks, the visitor picked The phone\'s: reduced, "the phone"; the phone does not ask: not reduced, ""', F('phone', 'follow', true).why === 'the phone' && F('phone', 'follow', true).reduce && !F('phone', 'follow', false).reduce && F('phone', 'follow', false).why === '');
ok('[rule] the visitor\'s Reduced wins whatever the phone says ("the visitor"); the wall\'s Reduced wins over both ("the wall")', F('reduced', 'follow', false).why === 'the visitor' && F('reduced', 'reduced', true).why === 'the wall');
ok('[rule] Calm alone is not reduced (the transitions stay) and says "the wall"; Calm with the phone asking is reduced and calm', !F('phone', 'calm', false).reduce && F('phone', 'calm', false).calm && F('phone', 'calm', false).why === 'the wall' && F('phone', 'calm', true).reduce && F('phone', 'calm', true).calm);

// ---------- [kinds] ----------
const KINDS = Object.keys(cx.MOTION_KINDS), VALS = ['play', 'fade', 'cut', 'still', 'hold', 'off'];
const M = { follow: { reduce: false, calm: false }, calm: { reduce: false, calm: true }, reduced: { reduce: true, calm: false } };
const of = (k, lv, red) => cx.motionOfFor(k, M[lv], red || 'fade');
const table = {}; KINDS.forEach(k => { table[k] = ['follow', 'calm', 'reduced'].map(lv => of(k, lv)).concat(of(k, 'reduced', 'cut')) });
ok('[kinds] every kind\'s every value is play, fade, cut, still, hold or off (' + KINDS.length + ' kinds)', KINDS.length >= 15 && KINDS.every(k => table[k].every(v => VALS.includes(v))), table);
ok('[kinds] Follow plays every kind', KINDS.every(k => table[k][0] === 'play'));
const calmStops = KINDS.filter(k => table[k][1] !== 'play').sort();
ok('[kinds] Calm stops only the ambient loops, a video\'s autoplay and a 3D model\'s spin; every other kind (transitions, entrances, travel, scrolls) plays', JSON.stringify(calmStops) === JSON.stringify(['3D auto-spin', 'ambient loop', 'video']), calmStops);
ok('[kinds] Reduced, Fades (the default): a transition, an entrance, a travel and a feedback flash fade; a scroll and the voice\'s glide cut; the loops, a scroll effect, the finger, the hand off; the mascot still; a cue holds (call 25 G17: still for its reading time, then a fade); a progress bar plays',
  ['transition', 'entrance', 'travel', 'feedback'].every(k => table[k][2] === 'fade') && table['scroll to'][2] === 'cut' && table['follow the voice'][2] === 'cut' &&
  ['ambient loop', 'scroll effect', 'follow the finger', 'hand', '3D auto-spin'].every(k => table[k][2] === 'off') && table.mascot[2] === 'still' && table.cue[2] === 'hold' && table.progress[2] === 'play' && table.video[2] === 'still');
ok('[kinds] Reduced, Cuts: the transition, the entrance, the travel and the feedback flash cut; nothing else changes with the option', ['transition', 'entrance', 'travel', 'feedback'].every(k => table[k][3] === 'cut') && KINDS.filter(k => !['transition', 'entrance', 'travel', 'feedback'].includes(k)).every(k => table[k][3] === table[k][2]));
const loud = { play: 3, fade: 2, cut: 1, still: 1, hold: 1, off: 0 };
ok('[kinds] the visitor\'s gate only ever picks a quieter form: Follow >= Calm >= Reduced for every kind (call 18)', KINDS.every(k => loud[table[k][0]] >= loud[table[k][1]] && (table[k][1] === 'play' || loud[table[k][1]] >= loud[table[k][2]])), table);
ok('[kinds] the six kinds P4.0\'s effect resolver reads exist: ambient loop, travel, cue, video, 3D auto-spin, scroll effect', ['ambient loop', 'travel', 'cue', 'video', '3D auto-spin', 'scroll effect'].every(k => KINDS.includes(k)));
let threw = false; try { cx.motionOfFor('sparkle', M.follow, 'fade') } catch (e) { threw = /no motion kind "sparkle"/.test(e.message) }
ok('[kinds] a kind the table lacks is an error (named), never a silent "play"', threw);

// ---------- [asked] ----------
const asked = {}; (function walk(d) { fs.readdirSync(d).forEach(f => { const p = path.join(d, f); if (fs.statSync(p).isDirectory()) walk(p); else if (/\.js$/.test(f)) { const s = fs.readFileSync(p, 'utf8'); let m; const re = /motionOf\("([^"]+)"\)/g; while ((m = re.exec(s))) (asked[m[1]] = asked[m[1]] || new Set()).add(path.relative(SRC, p).replace(/\\/g, '/')) } }) })(SRC);
const missing = Object.keys(asked).filter(k => !KINDS.includes(k));
ok('[asked] every motionOf("<kind>") in src/ names a kind of the table (' + Object.keys(asked).length + ' kinds asked by ' + new Set([].concat(...Object.values(asked).map(s => [...s]))).size + ' modules)', Object.keys(asked).length >= 10 && !missing.length, missing.map(k => k + ' in ' + [...asked[k]].join(', ')));
const decide = []; (function walk(d) { fs.readdirSync(d).forEach(f => { const p = path.join(d, f); if (fs.statSync(p).isDirectory()) walk(p); else if (/\.js$/.test(f) && !/services[\\/]motion\.js$/.test(p)) { const n = (fs.readFileSync(p, 'utf8').match(/reduceMotion\(\)/g) || []).length; if (n) decide.push(path.relative(SRC, p) + ': ' + n) } }) })(SRC);
ok('[asked] no module decides by itself what "reduced" means: no reduceMotion() call outside the service', !decide.length, decide);

// ---------- [tokens] ----------
const red = cx.themeOption('motion', 'reduced'), names = cx.D.theme.shared.durations.map(t => t.name).sort();
ok('[tokens] the knob\'s Reduced option: every duration token 0.2 s (a transition keeps a 0.2 s fade, C13) but the list stagger 0 s (no cascade), each of the theme\'s durations named', JSON.stringify(red.shared.durations.map(t => t.name).sort()) === JSON.stringify(names) && red.shared.durations.every(t => t.value === (t.name === '--ts-stagger' ? '0s' : '0.2s')), red.shared.durations);
ok('[tokens] its cut set (Under Reduce Motion = Cuts): every duration token 0 s, the same names', JSON.stringify(cx.motionCutSet().map(t => t.name).sort()) === JSON.stringify(names) && cx.motionCutSet().every(t => t.value === '0s'));
ok('[tokens] the theme has the fade token (--ts-duration-fade 0.2 s, PROPOSED) and the Calm option (the motion knob: follow, calm, reduced)', cx.D.theme.shared.durations.some(t => t.name === '--ts-duration-fade' && t.value === '0.2s' && t.proposed) && cx.themeOptions('motion').map(o => o.option).join() === 'follow,calm,reduced');
const env = { themes: { premium: 'glass' }, looks: { premium: { picks: {} } }, modes: ['light'], themeMode: 'light', phoneMode: 'light', phoneReduce: true };
const pr = cx.profileResolve(Object.assign(cx.profileDefaults(), { motion: 'phone' }), cx.D.app, () => ({ mode: 'light', style: 'premium', accent: 'heritage', roundness: 'soft', density: 'comfortable', glass: 'blur', motion: 'calm' }), env);
ok('[tokens] profileResolve carries the service\'s answer: the phone asking under Calm -> {reduce: true, calm: true, why: "the phone"}', pr.motion.reduce && pr.motion.calm && pr.motion.why === 'the phone', pr.motion);
ok('[tokens] motionEase: out-cubic, in-out-cubic, out-back by Unity\'s names; the catalogue\'s overshoot and spring are both out-back, inout in-out-cubic, out out-cubic',
  run('motionEase("overshoot")===THEME_EASE["ease-out-back"]&&motionEase("spring")===THEME_EASE["ease-out-back"]&&motionEase("inout")===THEME_EASE["ease-in-out-cubic"]&&motionEase("out")===THEME_EASE["ease-out-cubic"]&&motionEase("linear")==="linear"&&motionEase("in-out-cubic")===THEME_EASE["ease-in-out-cubic"]'));

console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + ' (test10r)');
process.exit(fails ? 1 : 0);
