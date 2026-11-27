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
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['order', 'show', 'cut', 'pace'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, ph: null, ed: null, ui: {}, LAB: {} }; vm.createContext(cx);
const load = (f, mut) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (mut) s = mut(s); vm.runInContext(s, cx, { filename: f }) };
load('core/state.js'); load('world/places.js');
load('world/route-plan.js', s => {
  if (MUT.includes('order')) { s = s.replace('.sort(function(a,b){return a.pos.x-b.pos.x||a.pos.y-b.pos.y})', ''); console.log('MUTATION: the stops keep the places\' order') }
  if (MUT.includes('show')) { s = s.replace('if(!show&&s.show&&!own(s))', 'if(false)'); console.log('MUTATION: the show is not kept') }
  if (MUT.includes('cut')) { s = s.replace('if(!s.ask&&cs.length>1)while', 'if(false)while'); console.log('MUTATION: no step is cut') }
  if (MUT.includes('pace')) { s = s.replace('if(secs+c<=budget){', 'if(true){'); console.log('MUTATION: the budget is ignored') }
  return s });
// the route record as world/wall-route.js declares it (its first line of data; the rest of the module needs the page)
const wr = fs.readFileSync(path.join(SRC, 'world/wall-route.js'), 'utf8'), recLine = (wr.match(/^D\.wall\.routes=.*$/m) || [''])[0];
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

// ---------- [trim] ----------
// a stop's steps: the teaser, five steps of 20 s (the third has three sentences of 6, 6 and 8 s; the fourth asks), the show last of
// all, the end
const S = (id, secs, o) => Object.assign({ id, act: 'show', secs, cuts: [secs], show: false, ask: false }, o || {});
const steps = [S('t', 9, { act: 'teaser' }), S('a', 20), S('b', 20), S('c', 20, { cuts: [6, 12, 20] }), S('q', 20, { ask: true, cuts: [8, 20] }), S('d', 20), S('w', 30, { show: true }), S('e', 7, { act: 'end' })];
const t60 = cx.routeStopTrim(steps, 60, { entry: 5 });
// entry 5 + the show 30 = 35; a (20) -> 55; b does not fit (75): cut? one sentence of 20 > 5 left: dropped, and the rest out
ok('[trim] 60 s: the entry and the exit, the show (even last), the first step that fits; the rest out; 55 s planned',
  t60.keep.join() === 't,a,w,e' && Object.keys(t60.cut).length === 0 && t60.secs === 55 && !t60.over, t60);
const t80 = cx.routeStopTrim(steps, 80, { entry: 5 });
// 35, a -> 55, b -> 75, c (20) does not fit: its first sentence (6) does not fit either (81): dropped
ok('[trim] 80 s: whole steps in order while they fit (a, b), the next out when not even its first sentence fits', t80.keep.join() === 't,a,b,w,e' && t80.secs === 75, t80);
const t90 = cx.routeStopTrim(steps, 90, { entry: 5 });
// 75, c: 6 fits (81), 12 fits (87), 20 does not (95): c cut to its first 2 sentences; then nothing more
ok('[trim] 90 s: the first step that does not fit is cut at its last sentence end that fits (c: 2 of 3 sentences), the rest out', t90.keep.join() === 't,a,b,c,w,e' && t90.cut.c === 2 && t90.secs === 87, t90);
const ask = cx.routeStopTrim([S('t', 9, { act: 'teaser' }), S('q', 20, { ask: true, cuts: [8, 20] }), S('e', 7, { act: 'end' })], 20, { entry: 0 });
ok('[trim] a step that asks is never cut (its answer is the visitor\'s): out when it does not fit whole (with its answer\'s 8 s)', ask.keep.join() === 't,e' && !ask.cut.q, ask);
const over = cx.routeStopTrim([S('t', 9, { act: 'teaser' }), S('w', 70, { show: true }), S('e', 7, { act: 'end' })], 60, { entry: 5 });
ok('[trim] the show alone over the budget: kept, and the trim says so', over.keep.join() === 't,w,e' && over.over === true, over);

// ---------- [plan] ----------
const stops = [{ place: 'p1', card: 'k1' }, { place: 'p2', card: 'k2' }, { place: 'p3', card: 'k3' }];
const o = { steps: () => steps, entry: () => 5, link: () => 6 };
const q = cx.routePlan(stops, 'quick', o), c = cx.routePlan(stops, 'classic', o), dp = cx.routePlan(stops, 'deep', o);
const sum = p => p.stops.reduce((a, s) => a + s.secs, 0) + p.links.reduce((a, l) => a + l.secs, 0);
ok('[plan] each stop\'s budget is its visit length\'s (Quick 60 s, Classic 120 s), Quick never longer than Classic',
  q.stops.every(s => s.budget === 60) && c.stops.every(s => s.budget === 120) && q.secs <= c.secs && q.stops.every(s => s.secs <= 60), [q.stops.map(s => s.secs), c.stops.map(s => s.secs)]);
ok('[plan] a walk at each of the n - 1 links (Quick 12 s, Classic 20 s), the line at each; the total the stops\' and the links\' seconds, in minutes',
  q.links.length === 3 && q.links[0].secs === 18 && q.links[2].secs === 6 && q.links[2].to === null && c.links[0].secs === 26 && q.secs === sum(q) && c.secs === sum(c) && q.min === Math.round(q.secs / 60), [q.links, q.secs, q.min]);
ok('[plan] Deep at its own pace (P10.2, call 121 c): each stop\'s budget Deep\'s (180 s), a 25 s walk at each link, Classic never longer than Deep',
  !dp.later && dp.stops.length === 3 && dp.stops.every(s => s.budget === 180 && s.secs <= 180) && dp.links[0].secs === 31 && dp.links[0].walk === 25 && dp.links[2].to === null && c.secs <= dp.secs && dp.secs === sum(dp), dp);

console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
