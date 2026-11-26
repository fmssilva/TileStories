// The effects check (merge P4.0, core/effects.js): node tools/effects_check.js -> one line per problem, exit 1 on any.
// Every look of the effects foundation (the card's motions and effects in core/state.js, the mascot's gestures in mascot/gestures.js,
// every other look in core/effects.js) declares
// its Calm and Reduced forms, a still, a cost class and a cue; the wall's uses (its own Media here on the wall and its places', world/places.js)
// stay within its budget; every scene of the wall (world/wall-moments.js) declares its parts' forms, its notice, minimum age and lengths.
// It runs the two modules as the page runs them (one context, the page's other roots stood in), and effectProblems, the page's own rule.
// EFFECTS_SRC=<dir> reads the modules from another copy of src/ (tests/test11v's [build] mutation).
const fs = require('fs'), path = require('path'), vm = require('vm');
const SRC = process.env.EFFECTS_SRC || path.join(__dirname, '..', 'src');
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } } };
vm.createContext(cx);
['core/state.js', 'core/effects.js', 'world/places.js', 'world/wall-moments.js', 'mascot/gestures.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), cx, { filename: f }));
// the wall's scenes (round P9.1, world/wall-moments.js): every part's forms and still, the notice, the minimum age, the lengths, under 3
// flashes a second, the cost within the budget (a scene plays alone)
const r = vm.runInContext('({looks: effectLooks(), problems: effectProblems(effectLooks(), effectWallUses(), D.wall.budget).concat(sceneProblems(D.wall.scenes, D.wall.budget, EFFECT_COSTS)), cost: effectCost(effectWallUses()), budget: D.wall.budget, scenes: (D.wall.scenes || []).length, sceneCosts: (D.wall.scenes || []).map(function (s) { return (s.name || s.id) + " " + EFFECT_COSTS[s.cost] }).join(", ")})', cx);
r.problems.forEach(p => console.log('FAIL effects: ' + p));
console.log((r.problems.length ? 'FAIL' : 'ok  ') + ' effects: ' + r.looks.length + ' looks, ' + r.scenes + ' scenes, ' + r.problems.length + ' problems (allowed 0); the wall\'s uses cost ' + r.cost + ' of its budget ' + r.budget + (r.scenes ? '; each scene counted alone (it suspends the rest): ' + r.sceneCosts + ' of ' + r.budget : ''));
process.exit(r.problems.length ? 1 : 0);
