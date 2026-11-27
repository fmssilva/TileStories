// test13s (about 1 s, Node only): node tests/test13s.js -> PASS/FAIL per check. Round P10.7d (calls 141 a, 143 h; study _4.6 S5-S7,
// §5.5, _4.6.1 V5-V7): the visitor's own route and the time left, on world/route-plan.js's pure rules run as the page runs them (vm). The
// fixtures are the study's worked examples: the real-length wall (22.5 m), the visitor at 12.0 m, the Ribeira Palace at 13.9 m, the
// Twin-tower church at 18.8 m and the Domed church at 20.4 m, the pace 0.5 m/s and the first walk counted double.
// [plan]    S5: hearted twin, domed, palace, the tie order is the wall's: the plan is palace, twin, domed; 8.4 m of walking, the cost 20.6;
//           starting at the twin church costs 27.2 for the first walk alone;
// [mine]    S6: the Domed church moved first keeps the visitor's order (order "mine" reads as kept): domed, palace, twin; 19.8 m, about 11 m
//           more than the plan (routeOrderExtraM), and the plan never changes it;
// [one]     S7: one place is a route of one stop (its order, its plan, nothing dropped); the visitor's order with one place is the plan;
// [long]    a long list (14 places): every place once (the sweep past 12), and the visitor's order kept as given wherever they stand;
// [copy]    §5.5 Make it mine: routeCopyStops keeps each place once, in the route's order, with its Role (a finale stays a finale);
// [fun]     Fun's buttons: the notch nearest one minute away, at least one notch; the ends hold;
// [refill]  V7: the time left changed at the second place: only the places still to come are refilled (fewer blocks for less time, more
//           for more), the place playing and the one done are not in it; "out" (the place bar) re-plans with the place playing kept first.
// MUTATE=1 (or a list: kept, extra, notchby, copy, refill, out): the visitor's order not read as kept; the extra walking counted from the
// plan; Fun's step allowed to stay put; Make it mine drops the roles; the refill over every place; the place bar's out ignored. Each turns
// its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['kept', 'extra', 'notchby', 'copy', 'refill', 'out'] : process.env.MUTATE.split(',')) : [];
let src = fs.readFileSync(path.join(__dirname, '..', 'src', 'world', 'route-plan.js'), 'utf8');
const mut = (k, a, b, why) => { if (!MUT.includes(k)) return; if (src.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); src = src.split(a).join(b); console.log('MUTATION: ' + why) };
mut('kept', 'route&&route.order==="mine"?"kept":"flexible"', 'route&&route.order==="mine"?"flexible":"flexible"', 'the visitor\'s order is not read as kept');
mut('extra', 'var a=routeOrder(left,Object.assign({},ctx,{kind:"kept"}))', 'var a=routeOrder(left,Object.assign({},ctx,{kind:"flexible"}))', 'the extra walking counted from the plan');
mut('notchby', 'if(dS<0?j>=k:j<=k)continue;', 'if(dS<0?j>k:j<k)continue;', 'Fun\'s step may stay put');
mut('copy', 'return{place:s.place,role:r==="opens"||r==="finale"||r==="both"?r:""}', 'return{place:s.place,role:""}', 'Make it mine drops the roles');
mut('refill', 'var rest=stops.slice(from);', 'var rest=stops.slice(0);from=0;', 'the refill over every place');
mut('out', 'case"out":s.out=(ev.out||[])', 'case"out":s.out=[]||(ev.out||[])', 'the place bar\'s out ignored');
const cx = { console }; vm.createContext(cx); vm.runInContext(src, cx, { filename: 'route-plan.js' });
const run = s => vm.runInContext(s, cx), near = (a, b, e) => Math.abs(a - b) <= (e || 0.05);

// ---------- the study's places (metres along the 22.5 m wall), in the wall's order (left to right): the tie order ----------
const M = { ribeira_palace: 13.9, twin_tower_church: 18.8, domed_church: 20.4 };
const stops = ids => ids.map((id, i) => ({ id, idx: i, m: M[id], role: '' }));
const wallOrder = ['ribeira_palace', 'twin_tower_church', 'domed_church'];

// ---------- [plan] ----------
const pl = run('routeOrder')(stops(wallOrder), { kind: run('routeKind')({ order: 'plan', who: 'azu', type: 'list' }), here: 12.0 });
const twinFirst = run('routeLinkCost')(null, { id: 'twin_tower_church', m: 18.8, idx: 1 }, { here: 12.0 });
ok('[plan] S5: the plan from 12.0 m is the palace, the twin church, the domed church; 8.4 m of walking, the cost 20.6; the twin church first costs 27.2 for its first walk alone',
  pl.order.join() === wallOrder.join() && near(pl.walkM, 8.4) && near(pl.cost, 20.6) && near(twinFirst, 27.2), { pl, twinFirst });

// ---------- [mine] ----------
const mineIds = ['domed_church', 'ribeira_palace', 'twin_tower_church'], rec = { order: 'mine', who: 'azu', type: 'list' };
const mo = run('routeOrder')(stops(mineIds), { kind: run('routeKind')(rec), here: 12.0 }), ex = run('routeOrderExtraM')(stops(mineIds), { here: 12.0 });
ok('[mine] S6: the Domed church moved first keeps the visitor\'s order (kept): domed, palace, twin; 19.8 m, about 11 m more than the plan\'s 8.4',
  run('routeKind')(rec) === 'kept' && mo.order.join() === mineIds.join() && near(mo.walkM, 19.8) && near(ex.mine, 19.8) && near(ex.plan, 8.4) && Math.round(ex.extra) === 11, { mo, ex });
const fromFar = run('routeOrder')(stops(mineIds), { kind: 'kept', here: 1.0 });
ok('[mine] the visitor\'s order holds wherever they stand (from 1.0 m too), and the plan\'s order is not theirs', fromFar.order.join() === mineIds.join() && pl.order.join() !== mineIds.join(), fromFar);

// ---------- [one] ----------
const one = run('routeOrder')(stops(['domed_church']), { kind: 'flexible', here: 12.0 });
const units1 = [{ id: 's1', act: 'show', imp: 1, secs: 20 }, { id: 's2', act: 'show', imp: 4, secs: 30 }, { id: 's3', act: 'show', imp: 8, secs: 40 }];
const opts = steps => ({ steps: (st, i) => steps[i] || steps[0], entry: () => 5, link: () => 4, walk: () => 12, th: { quick: 3, classic: 6, deep: 10 } });
const plan1 = run('routePlan')([{ place: 'domed_church', card: 'torreao' }], { level: 'quick' }, opts([units1]));
const exOne = run('routeOrderExtraM')(stops(['domed_church']), { here: 12.0 });
ok('[one] S7: one place is a route of one stop: its order, its plan (Quick keeps its heart), nothing dropped; the visitor\'s order of one is the plan (no extra walking)',
  one.order.join() === 'domed_church' && plan1.stops.length === 1 && plan1.stops[0].keep.join() === 's1' && near(exOne.extra, 0), { one, plan1: plan1.stops, exOne });

// ---------- [long] ----------
const L14 = Array.from({ length: 14 }, (_, i) => ({ id: 'p' + i, idx: i, m: (i * 7) % 22 + 0.5, role: '' }));
const lf = run('routeOrder')(L14, { kind: 'flexible', here: 11 }), lk = run('routeOrder')(L14, { kind: 'kept', here: 11 });
ok('[long] 14 places: the plan holds every place once (the sweep past 12), and the visitor\'s order is kept as given',
  lf.order.length === 14 && new Set(lf.order).size === 14 && lk.order.join() === L14.map(s => s.id).join() && lf.order.join() !== lk.order.join(), { lf: lf.order, lk: lk.order });

// ---------- [copy] ----------
const cp = run('routeCopyStops')({ roles: { domed_church: 'finale', ribeira_palace: 'opens' } }, [{ place: 'ribeira_palace' }, { place: 'twin_tower_church' }, { place: 'domed_church' }, { place: 'twin_tower_church' }]);
ok('[copy] Make it mine: each place once, in the route\'s order, its Role kept (the palace opens, the domed church stays the finale)',
  JSON.stringify(cp) === JSON.stringify([{ place: 'ribeira_palace', role: 'opens' }, { place: 'twin_tower_church', role: '' }, { place: 'domed_church', role: 'finale' }]), cp);

// ---------- [fun] ----------
const ns = [91, 106, 126, 157, 175, 191, 198, 214, 231, 243, 259, 265, 271, 276, 282, 288, 292, 304, 308, 313, 341, 348, 357, 365, 370, 376, 385, 393, 411, 420, 452];
const by = run('routeNotchBy');
ok('[fun] A bit more from 341 s goes to the notch nearest 401 s (393, notch 27); A bit less from 341 s to the nearest 281 s (282, notch 14); one block at least (91 -> 106 for +1 s); the ends hold',
  by(ns, 20, 60) === 27 && by(ns, 20, -60) === 14 && by(ns, 0, 1) === 1 && by(ns, 30, 60) === 30 && by(ns, 0, -60) === 0, [by(ns, 20, 60), by(ns, 20, -60), by(ns, 0, 1), by(ns, 30, 60), by(ns, 0, -60)]);

// ---------- [refill] ----------
const U = k => [{ id: k + '1', act: 'show', imp: 1, secs: 20 }, { id: k + '2', act: 'show', imp: 3, secs: 25 }, { id: k + '3', act: 'show', imp: 5, secs: 30 }, { id: k + '4', act: 'show', imp: 9, secs: 35 }];
const seq = ['a', 'b', 'c', 'd'].map(p => ({ place: p, card: p })), S = { a: U('a'), b: U('b'), c: U('c'), d: U('d') };
const ro = { steps: st => S[st.place], entry: () => 4, link: () => 3, walk: () => 12, th: { quick: 3, classic: 6, deep: 10 } };
const full = run('routeRefill')(seq, 1e9, 2, ro), less = run('routeRefill')(seq, 150, 2, ro);
const kept = p => p.stops.map(s => s.place + ':' + s.keep.length).join();
ok('[refill] at the second place (from 2): only the places to come (c, d) are refilled: more time keeps all their blocks, less keeps fewer; the done place (a) and the one playing (b) are not touched',
  full.stops.map(s => s.place).join() === 'c,d' && kept(full) === 'c:4,d:4' && less.stops.map(s => s.place).join() === 'c,d' && less.stops.every(s => s.keep.length < 4) && less.secs < full.secs, { full: kept(full), less: kept(less), secs: [full.secs, less.secs] });
const st0 = { id: 'r', done: ['a'], skipped: [], partial: {}, at: 'b', phase: 'stop', order: ['b', 'c', 'd'], out: [] };
const pst = [{ id: 'a', idx: 0, m: 1 }, { id: 'b', idx: 1, m: 5 }, { id: 'c', idx: 2, m: 9 }, { id: 'd', idx: 3, m: 13 }];
const s1 = run('routeReduce')(st0, { type: 'out', out: ['c', 'b'] }, { stops: pst, kind: 'flexible', here: 5, now: 10 });
ok('[refill] the place bar during a tour (out c, and b which is playing): c leaves the plan, the place playing stays first and is never taken out',
  s1.out.join() === 'c' && s1.order.join() === 'b,d' && s1.at === 'b', s1);

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
