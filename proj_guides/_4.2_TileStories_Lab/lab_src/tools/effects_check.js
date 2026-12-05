// The effects check (merge P4.0, core/effects.js): node tools/effects_check.js -> one line per problem, exit 1 on any.
// Every look of the effects foundation (the card's motions and effects in core/state.js, the mascot's gestures in mascot/gestures.js,
// every other look in core/effects.js) declares
// its Calm and Reduced forms, a still, a cost class and a cue; the wall's uses (its own Media here on the wall and its places', world/places.js)
// stay within its budget; every scene of the wall (world/wall-moments.js) declares its parts' forms, its notice, minimum age and lengths;
// the wall's time (world/time-plan.js timeProblems, round B1: the axes' stops in time order, their homes, importance and names; the
// scene's acts as stops of the Years axis in its order, their forms, stills, ticks, times, Quick's 40 s; a picture labelled Today that
// depicts a year before 1800, from the cards' Before and After blocks in core/content.js and the records in core/media.js); the wall's
// georeference (world/geo-plan.js geoProblems, round B2: the fit's own problems, the site, every control point's source, every map
// record's sources (never Google's), credit and licence, every Map layer look's When at Today); the wall's stories (world/story-plan.js
// storyProblems, round B3: each story's kind and how sure, every beat pointing at the wall, at most one choice, cameo and question, a
// cameo labelled, a When naming a stop: the 6.4 stories and every card's Story block); every moment (world/moment-plan.js, round P10.8) has its parts in time order, uses the wall has, its lengths and stills, its cost alone within the budget.
// It runs the two modules as the page runs them (one context, the page's other roots stood in), and effectProblems, the page's own rule.
// EFFECTS_SRC=<dir> reads the modules from another copy of src/ (tests/test11v's [build] mutation).
const fs = require('fs'), path = require('path'), vm = require('vm');
const SRC = process.env.EFFECTS_SRC || path.join(__dirname, '..', 'src');
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, ui: { m: { poi: 'painting' } },
  // the words' roots the cards' content reads at load (core/words.js: its UI words, TAud's cells) stood in
  TAud(by) { const w = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { w[l + '|' + a] = by[a][l] })); return w } };
cx.UI = new Proxy({}, { get: (o, k) => ({ en: String(k), pt: String(k) }) });
vm.createContext(cx);
['core/state.js', 'services/fx-library.js', 'core/effects.js', 'core/media.js', 'core/content.js', 'world/places.js', 'world/wall-moments.js', 'world/moment-plan.js', 'world/time-plan.js', 'world/time-play-plan.js', 'mascot/gestures.js', 'world/geo-osm-lab.js', 'world/geo-plan.js', 'world/story-plan.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), cx, { filename: f }));
// the wall's scenes (round P9.1, world/wall-moments.js): every part's forms and still, the notice, the minimum age, the lengths, under 3
// flashes a second, the cost within the budget (a scene plays alone)
const r = vm.runInContext('var MU = effectWallUses().map(function (u) { var l = effectLook(u.look); return { id: u.id, cost: l ? l.cost : "", points: !!u.points, x: 0 } });({looks: effectLooks(), problems: effectProblems(effectLooks(), effectWallUses(), D.wall.budget).concat(sceneProblems(D.wall.scenes, D.wall.budget, EFFECT_COSTS)).concat(timeProblems({scenes: D.wall.scenes, qlen: scenePlan(D.wall.scenes[0], {aud: "expert", len: "quick", tier: 2}).len_s, cards: [{where: "the card of the Ribeira Palace", blocks: D.poi.card}].concat(Object.keys(POINTS).filter(function (k) { return POINTS[k].card }).map(function (k) { return {where: "the card of " + POINTS[k].label, blocks: POINTS[k].card} })), media: D.media})).concat(momentProblems(D.wall.moments, MU, D.wall.budget, EFFECT_COSTS)).concat(journeyProblems(D.wall.moments)).concat(geoProblems(D.wall.geo, D.media, effectLooks())).concat(storyProblems()), stories: storyList().length, city: effectWallUses().filter(function (u) { return effectAlone(u, effectLook(u.look)) }).reduce(function (n, u) { return n + EFFECT_COSTS[effectLook(u.look).cost] }, 0), moments: (D.wall.moments || []).map(function (m) { return (m.name.en || m.id) + " " + momentCost(m, MU, EFFECT_COSTS) }).join(", "), cost: effectCost(effectWallUses()), budget: D.wall.budget, scenes: (D.wall.scenes || []).length, sceneCosts: (D.wall.scenes || []).map(function (s) { return (s.name || s.id) + " " + EFFECT_COSTS[s.cost] }).join(", ")})', cx);
// the Effects library (round V7e, services/fx-library.js): one record a name and an id per channel; every style's 14 roles named, each a
// preset of its channel (a motion role: of its family); the styles here are the two of core/theme.js (FX_STYLE_DEFAULTS, read in this context)
const L = vm.runInContext(`(function () { var out = [], E = D.app.effects; ['motion', 'sound', 'haptic'].forEach(function (ch) { var ids = {}, names = {};
  E[ch].forEach(function (p) { if (ids[p.id]) out.push(ch + ' preset id twice: ' + p.id); if (names[p.name]) out.push(ch + ' preset name twice: ' + p.name); ids[p.id] = names[p.name] = 1 }) });
  Object.keys(FX_STYLE_DEFAULTS).forEach(function (s) { FX_ROLES.forEach(function (r) { var id = FX_STYLE_DEFAULTS[s][r[0]], p = E[r[2]].filter(function (x) { return x.id === id })[0];
    if (!id) out.push(s + ': no default for the role ' + r[0]); else if (!p) out.push(s + ': ' + r[0] + ' names ' + id + ', no ' + r[2] + ' preset');
    else if (r[3] && p.family !== r[3]) out.push(s + ': ' + r[0] + ' names ' + id + ', a ' + p.family + ' preset (wants ' + r[3] + ')') }) });
  return { problems: out, n: E.motion.length + E.sound.length + E.haptic.length } })()`, cx);
// the effect literals (a ratchet that only goes down: tools/effects_ratchet.json): a vibration outside phone/feedback.js's buzz, a press's motion
// in a component's CSS outside the press presets (services/motion.css), a keyframe outside the library's CSS
const walk = d => fs.readdirSync(d, { withFileTypes: true }).flatMap(e => e.isDirectory() ? walk(path.join(d, e.name)) : [path.join(d, e.name)]);
const all = walk(SRC), rel = f => path.relative(SRC, f).replace(/\\/g, '/');
const lit = { vibrate: 0, press: 0, keyframes: 0 }, where = { vibrate: [], press: [], keyframes: [] };
all.forEach(f => { const s = fs.readFileSync(f, 'utf8'), r = rel(f);
  if (/\.js$/.test(r) && r !== 'phone/feedback.js') (s.match(/navigator\.vibrate\s*\(/g) || []).forEach(() => { lit.vibrate++; where.vibrate.push(r) });
  if (/^components\/.*\.css$/.test(r)) (s.match(/\.ts-btn:active[^{]*\{[^}]*\b(scale|translate)\s*:\s*(?!1\b|none)/g) || []).forEach(() => { lit.press++; where.press.push(r) });
  if (/\.css$/.test(r) && r !== 'services/motion.css') (s.match(/@keyframes\s/g) || []).forEach(() => { lit.keyframes++; where.keyframes.push(r) }) });
const RAT = path.join(__dirname, 'effects_ratchet.json'), allowed = JSON.parse(fs.readFileSync(RAT, 'utf8'));
Object.keys(lit).forEach(k => { if (lit[k] > allowed[k]) L.problems.push('effect literals: ' + lit[k] + ' ' + k + ' outside the library (allowed ' + allowed[k] + '): ' + [...new Set(where[k])].join(', ')) });
if (process.argv.includes('--lower')) { fs.writeFileSync(RAT, JSON.stringify(lit, null, 1) + '\n'); console.log('effects_ratchet.json lowered to ' + JSON.stringify(lit)) }
r.problems.push(...L.problems);
r.problems.forEach(p => console.log('FAIL effects: ' + p));
console.log((L.problems.length ? 'FAIL' : 'ok  ') + ' library: ' + L.n + ' presets, ' + Object.keys(lit).map(k => lit[k] + ' ' + k + ' literals (allowed ' + allowed[k] + ')').join(', '));
console.log((r.problems.length ? 'FAIL' : 'ok  ') + ' effects: ' + r.looks.length + ' looks, ' + r.scenes + ' scenes, ' + r.problems.length + ' problems (allowed 0); the wall\'s uses cost ' + r.cost + ' of its budget ' + r.budget + (r.scenes ? '; each scene counted alone (it suspends the rest): ' + r.sceneCosts + ' of ' + r.budget : '') + (r.moments ? '; each moment alone: ' + r.moments : '') + '; Today’s city alone (its group while on): ' + r.city + '; the georeference and the map layers checked (never Google’s); ' + r.stories + ' stories checked');
process.exit(r.problems.length ? 1 : 0);
