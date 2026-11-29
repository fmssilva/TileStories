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
['core/state.js', 'core/effects.js', 'core/media.js', 'core/content.js', 'world/places.js', 'world/wall-moments.js', 'world/moment-plan.js', 'world/time-plan.js', 'world/time-play-plan.js', 'mascot/gestures.js', 'world/geo-osm-lab.js', 'world/geo-plan.js', 'world/story-plan.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), cx, { filename: f }));
// the wall's scenes (round P9.1, world/wall-moments.js): every part's forms and still, the notice, the minimum age, the lengths, under 3
// flashes a second, the cost within the budget (a scene plays alone)
const r = vm.runInContext('var MU = effectWallUses().map(function (u) { var l = effectLook(u.look); return { id: u.id, cost: l ? l.cost : "", points: !!u.points, x: 0 } });({looks: effectLooks(), problems: effectProblems(effectLooks(), effectWallUses(), D.wall.budget).concat(sceneProblems(D.wall.scenes, D.wall.budget, EFFECT_COSTS)).concat(timeProblems({scenes: D.wall.scenes, qlen: scenePlan(D.wall.scenes[0], {aud: "expert", len: "quick", tier: 2}).len_s, cards: [{where: "the card of the Ribeira Palace", blocks: D.poi.card}].concat(Object.keys(POINTS).filter(function (k) { return POINTS[k].card }).map(function (k) { return {where: "the card of " + POINTS[k].label, blocks: POINTS[k].card} })), media: D.media})).concat(momentProblems(D.wall.moments, MU, D.wall.budget, EFFECT_COSTS)).concat(journeyProblems(D.wall.moments)).concat(geoProblems(D.wall.geo, D.media, effectLooks())).concat(storyProblems()), stories: storyList().length, city: effectWallUses().filter(function (u) { return effectAlone(u, effectLook(u.look)) }).reduce(function (n, u) { return n + EFFECT_COSTS[effectLook(u.look).cost] }, 0), moments: (D.wall.moments || []).map(function (m) { return (m.name.en || m.id) + " " + momentCost(m, MU, EFFECT_COSTS) }).join(", "), cost: effectCost(effectWallUses()), budget: D.wall.budget, scenes: (D.wall.scenes || []).length, sceneCosts: (D.wall.scenes || []).map(function (s) { return (s.name || s.id) + " " + EFFECT_COSTS[s.cost] }).join(", ")})', cx);
r.problems.forEach(p => console.log('FAIL effects: ' + p));
console.log((r.problems.length ? 'FAIL' : 'ok  ') + ' effects: ' + r.looks.length + ' looks, ' + r.scenes + ' scenes, ' + r.problems.length + ' problems (allowed 0); the wall\'s uses cost ' + r.cost + ' of its budget ' + r.budget + (r.scenes ? '; each scene counted alone (it suspends the rest): ' + r.sceneCosts + ' of ' + r.budget : '') + (r.moments ? '; each moment alone: ' + r.moments : '') + '; Today’s city alone (its group while on): ' + r.city + '; the georeference and the map layers checked (never Google’s); ' + r.stories + ' stories checked');
process.exit(r.problems.length ? 1 : 0);
