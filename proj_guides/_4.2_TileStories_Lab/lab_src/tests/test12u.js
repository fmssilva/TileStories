// test12u (about 1 s, Node only): node tests/test12u.js -> PASS/FAIL per check. Round P10.0 (call 118, study _4.5 §4 T1-T2, §5.2): a
// route's pure rules in world/route-plan.js and the route record in world/wall-route.js's data, run as the page runs them (vm: core/state.js,
// world/places.js for the wall's places; world/route-plan.js).
// [record]  one route record shape: the automatic "A tour of the wall" first, from the places, Azu leading, at Quick and Classic; who
//           leads declares Azu, You, in order and You, open, all three playing (P10.3, call 126 c);
// [auto]    the automatic route from the Lab's wall: the four places with a card, one stop per card (the Arched gate the Tagus's, the
//           Ribeira Palace its own, the Twin-tower church the square's, the Domed church the Torreão's), left to right; Castle hill (a
//           second place of the palace's card) and the places Coming soon left out; a card's own place wins over one further left; a new
//           place with a card joins by itself; a card the Lab does not have is left out;
// [dir]     the link's way: right or left along the wall, up or down when the climb is larger;
// [trim]    a stop's steps to its budget: the entry and the exit always, the stop's show always (even late), whole steps in order while
//           they fit, the first that does not fit cut at its last sentence end that fits, a step that asks never cut, the rest left out;
//           the show alone over the budget says so;
// [plan]    the plan for Quick and Classic: each stop's budget the visit length's (60 s, 120 s), Quick never longer than Classic, a walk
//           at each of the n - 1 links, the total the stops' and the links' seconds; Deep at its own pace (P10.2, call 121 c: 180 s a stop,
//           a 25 s walk).
// MUTATE=1 (or a list: order, show, cut, pace): the stops keep the places' order; the show is not kept; no step is cut; the budget is
//   ignored. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['order', 'imp'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, ph: null, ed: null, ui: {}, LAB: {} }; vm.createContext(cx);
const load = (f, mut) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (mut) s = mut(s); vm.runInContext(s, cx, { filename: f }) };
load('core/state.js'); load('world/places.js');
load('world/route-plan.js', s => {
  if (MUT.includes('order')) { s = s.replace('.sort(function(a,b){return a.pos.x-b.pos.x||a.pos.y-b.pos.y})', ''); console.log('MUTATION: the stops keep the places\' order') }
  if (MUT.includes('imp')) { s = s.replace('return x.imp-y.imp||', 'return '); console.log('MUTATION: the importance ignored by the fill') }
  return s });
// the route record as world/wall-route.js declares it (its first line of data; the rest of the module needs the page)
const wr = fs.readFileSync(path.join(SRC, 'world/wall-route.js'), 'utf8'), recLine = (wr.match(/^D\.wall\.routes=[\s\S]*?\];/m) || [''])[0];   /* P10.13: since P10.11 the records span two lines (ship_route) */
vm.runInContext(recLine, cx);
const run = s => vm.runInContext(s, cx);
const POINTS = ['painting', 'torreao', 'square', 'river'], known = c => POINTS.indexOf(c) >= 0;

// ---------- [record] ----------
const R = run('D.wall.routes'), r0 = R[0] || {}, who = run('ROUTE_WHO');
ok('[record] the automatic "A tour of the wall" first: from the places, Azu leading, at Quick, Classic and Deep (Deep since P10.2, call 121 c), its name in every language',
  R.length >= 1 && r0.id === 'wall_tour' && r0.from === 'places' && r0.who === 'azu' && JSON.stringify(r0.lengths) === '["quick","classic","deep"]' && r0.name.en === 'A tour of the wall' && !!r0.name.pt && !r0.stops, r0);
ok('[record] who leads: Azu, You, in order and You, open, all three playing (P10.3, call 126 c)',
  JSON.stringify(who.map(w => [w.key, w.plays])) === '[["azu",true],["ordered",true],["open",true]]', who);

// ---------- [auto] ----------
const places = run('D.wall.pois'), auto = cx.routeFromPlaces(places, known);
ok('[auto] the Lab\'s wall: the four places with a card, one stop per card, left to right (the gate, the palace, the twin-tower church, the domed church)',
  JSON.stringify(auto) === JSON.stringify([{ place: 'arched_gate', card: 'river' }, { place: 'ribeira_palace', card: 'painting' }, { place: 'twin_tower_church', card: 'square' }, { place: 'domed_church', card: 'torreao' }]), auto);
ok('[auto] Castle hill (a second place of the palace\'s card) and the places Coming soon are left out', !auto.some(s => s.place === 'castle_hill' || s.place === 'hilltop_convent' || s.place === 'arcaded_house'), auto.map(s => s.place));
const P = (id, card, x, o) => Object.assign({ id, card, pos: { x, y: 100 } }, o || {});
const own = cx.routeFromPlaces([P('a', 'k1', 10), P('b', 'k1', 50, { point: 'k1' }), P('c', 'k2', 30)], () => true);
ok('[auto] a card\'s own place (its point) wins over one further left; the stops still left to right', JSON.stringify(own) === JSON.stringify([{ place: 'c', card: 'k2' }, { place: 'b', card: 'k1' }]), own);
const grow = cx.routeFromPlaces(places.concat([P('new_place', 'square2', 300)]), c => known(c) || c === 'square2');
ok('[auto] a new place with a card joins by itself, in its place along the wall', grow.length === 5 && grow[1].place === 'new_place', grow.map(s => s.place));
const unknown = cx.routeFromPlaces([P('x', 'nocard', 5), P('y', 'k1', 9), P('z', 'k2', 1, { soon: true })], c => c === 'k1' || c === 'k2');
ok('[auto] a card the Lab does not have, and a place Coming soon, are left out', JSON.stringify(unknown) === JSON.stringify([{ place: 'y', card: 'k1' }]), unknown);

// ---------- [dir] ----------
const A = { pos: { x: 100, y: 300 } }, d = [cx.routeLinkDir(A, { pos: { x: 200, y: 320 } }), cx.routeLinkDir(A, { pos: { x: 20, y: 260 } }), cx.routeLinkDir(A, { pos: { x: 130, y: 120 } }), cx.routeLinkDir(A, { pos: { x: 90, y: 420 } })];
const real = [0, 1, 2].map(i => cx.routeLinkDir(places.find(p => p.id === auto[i].place), places.find(p => p.id === auto[i + 1].place)));
ok('[dir] right, left, up, down (up or down when the climb is larger than the walk); the Lab\'s route: right, right, up', d.join() === 'right,left,up,down' && real.join() === 'right,right,up', [d, real]);

// ---------- [trim] retired (round P10.7t, call 143 h): routeStopTrim, ROUTE_PACE and ROUTE_LENS are gone; no budget, no sentence cut ----------
ok('[trim] retired: no stop budget, no sentence cut, no visit-length pace (routeStopTrim, ROUTE_PACE, ROUTE_LENS are gone)', run('typeof routeStopTrim') === 'undefined' && run('typeof ROUTE_PACE') === 'undefined' && run('typeof ROUTE_LENS') === 'undefined');
// ---------- [plan] the plan block by block (the full fixtures: test13o) ----------
const U = (id, imp, secs, o) => Object.assign({ id, act: '', imp, secs, ask: false, after: 0, scene: null, more: null }, o || {});
const steps = [U('t', 1, 9, { act: 'teaser' }), U('a', 1, 20), U('b', 3, 20), U('c', 5, 20), U('q', 2, 20, { ask: true }), U('w', 8, 10, { more: { imp: 9, secs: 6 } }), U('e', 1, 7, { act: 'end' })];
const stops = [{ place: 'p1', card: 'k1' }, { place: 'p2', card: 'k2' }, { place: 'p3', card: 'k3' }];
const o = { steps: () => steps, entry: () => 5, link: () => 6, vals: { p1: { rank: 2 }, p2: { rank: 1 }, p3: { rank: 3 } } };
const q = cx.routePlan(stops, { level: 'quick' }, o), c = cx.routePlan(stops, { level: 'classic' }, o), dp = cx.routePlan(stops, { level: 'deep' }, o);
ok('[plan] each Depth level keeps the blocks of its importances, in the author\'s order (Quick 1-3: a, b, q; Normal 1-6 adds c; Deep everything, w and its Tell me more), the frame\'s steps never units',
  q.stops[0].keep.join() === 'a,b,q' && c.stops[0].keep.join() === 'a,b,c,q' && dp.stops[0].keep.join() === 'a,b,c,q,w' && dp.stops[0].more.join() === 'w' && !q.stops[0].keep.includes('t'), [q.stops[0].keep, c.stops[0].keep, dp.stops[0].keep]);
ok('[plan] the times are the real sums: Quick < Normal < Deep; a step that asks gets its answer\'s 8 s; a walk of 12 s at each of the n - 1 links (ROUTE_FLEX.walk_s), none after the last',
  q.secs < c.secs && c.secs < dp.secs && q.stops[0].secs === 5 + 20 + 20 + 28 && q.links.map(l => l.walk).join() === '12,12,0' && q.min === Math.max(1, Math.round(q.secs / 60)), [q.secs, c.secs, dp.secs, q.stops[0].secs, q.links]);
const t1 = cx.routePlan(stops, { notch: 1 }, o), t2 = cx.routePlan(stops, { notch: 2 }, o);
ok('[plan] one notch more adds one block: the 2s of the place whose level ranks highest first (p2, then p1, then p3)', t1.stops[1].keep.join() === 'a,q' && t1.stops[0].keep.join() === 'a' && t2.stops[0].keep.join() === 'a,q' && t2.stops[2].keep.join() === 'a', [t1.stops.map(x => x.keep), t2.stops.map(x => x.keep)]);
ok('[plan] retired: the shrink, the drop, the stops cap and the floor (routeFit, routeFitSecs); a story is told the same way (nothing to drop)', run('typeof routeFit') === 'undefined' && run('typeof routeFitSecs') === 'undefined');


console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
