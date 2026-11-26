// test12w (about 1 s, Node only): node tests/test12w.js -> PASS/FAIL per check. Round P10.1 (call 121, study _4.5.1 §4.2-§4.4): the
// flexible route's pure planner in world/route-plan.js, run as the page runs it (vm), with the study's worked examples as fixtures.
// [metres]  a wall point's metres (x / plane.w x the wall's length); the walk at 0.5 m/s; the order kind derived (Story kept, You, open
//           free, else flexible) and the work plan's names read-only;
// [A]       example A, the Lab's 4 stops on the real 22.5 m wall: from 15 m (by the palace) 2, 1, 3, 4 at 37.4 s ("come left, then go
//           right"); the same visitor on the Lab's short plane (1.68 m): the author's order 1, 2, 3, 4;
// [B]       example B, 8 stops with the palace's Finale: from 12 m 4, 3, 2, 1, 6, 7, 8, 5 at 85 s; after the detour (4 and 3 done) from
//           17 m 7, 8, 6, 2, 1, 5 at 79 s;
// [kept]    a story keeps the author's order wherever the visitor stands; no position (no camera) keeps it too; a jump still goes first;
// [ties]    equal costs: fewer backward links first, then the author's order; the same input always gives the same order;
// [pins]    Opens first, Finale last, Opens and ends first with the walk back to it counted; the sweep above 12 stops (the nearer end,
//           then the other end), with the pins;
// [cut]     routeCutState: done at its show and 70 % heard, fresh under 20 % or only its entry line, partial between (and without its show);
// [reduce]  the one state machine: start plans; a stop's end plans from where the visitor stands; a jump puts its stop next; pause,
//           detour, stopped and walk-off never plan; Continue plans; a walk past the next stop (1.5 m) and a 12 s dwell on another stop
//           plan; a cut stop is done, partial (its step and sentence) or fresh;
// [walk]    routePlan takes the measured walk (metres / 0.5 m/s) when given, else the visit length's token.
// MUTATE=1 (or a list: story, first, pins, tie, cut): no story weight; no first-walk weight; no pins; the tie-break reversed; the cut
//   thresholds swapped. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['story', 'first', 'pins', 'tie', 'cut'] : process.env.MUTATE.split(',')) : [];
const cx = {}; vm.createContext(cx);
let src = fs.readFileSync(path.join(__dirname, '..', 'src', 'world', 'route-plan.js'), 'utf8');
const mut = (k, a, b, why) => { if (!MUT.includes(k)) return; if (src.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); src = src.split(a).join(b); console.log('MUTATION: ' + why) };
mut('story', 'story:2,', 'story:0,', 'no story weight');
mut('first', 'near:1,', 'near:0,', 'no first-walk weight');
mut('pins', 'var opens=force||byIdx.filter(function(s){return s.role==="opens"||s.role==="both"})[0]||null,fin=byIdx.filter(function(s){return s.role==="finale"&&s!==opens}).pop()||null;', 'var opens=force||null,fin=null;', 'no pins');
mut('tie', 'if(x.b!==y.b)return x.b<y.b;', 'if(x.b!==y.b)return x.b>y.b;', 'the tie-break reversed (more backward links first)');
mut('cut', 'done:0.7,fresh:0.2', 'done:0.2,fresh:0.7', 'the cut thresholds swapped');
vm.runInContext(src, cx, { filename: 'route-plan.js' });
const S = (id, idx, m, role) => ({ id, idx, m, role: role || '' }), ids = r => r.order.join(), near = (a, b) => Math.abs(a - b) < 0.05;

// ---------- [metres] ----------
const wall = { plane: { w: 640, h: 441.5, pxcm: 3.8 }, lengthM: 22.5 };
ok('[metres] a wall point\'s metres: the Arched gate (x 267) at 9.4 m, the Domed church (x 579) at 20.4 m of 22.5; 4.5 m walk in 9 s at 0.5 m/s',
  near(cx.routeMetres({ x: 267, y: 0 }, wall), 9.39) && near(cx.routeMetres({ x: 579, y: 0 }, wall), 20.36) && cx.routeWalkSecs(4.5) === 9 && cx.ROUTE_FLEX.pace === 0.5);
const kinds = [cx.routeKind({ type: 'story', who: 'azu' }), cx.routeKind({ type: 'list', who: 'open' }), cx.routeKind({ type: 'list', who: 'azu' }), cx.routeKind({ who: 'ordered' })];
const tx = [cx.routeTaxonomy({ type: 'story' }), cx.routeTaxonomy({ type: 'list' })];
ok('[metres] the order kind is derived: Story kept, You, open free, the rest flexible; the work plan\'s names read-only (Story: ordered_strict, visit_in_order; else nearest_flexible, visit_all)',
  kinds.join() === 'kept,free,flexible,flexible' && tx[0].entry_point_strategy === 'ordered_strict' && tx[0].completion_rule === 'visit_in_order' && tx[1].entry_point_strategy === 'nearest_flexible' && tx[1].completion_rule === 'visit_all' && tx[1].traversal_rule === 'bidirectional', [kinds, tx]);

// ---------- [A] ----------
const A = [S(1, 0, 9.4), S(2, 1, 13.9), S(3, 2, 18.8), S(4, 3, 20.4)];
const a15 = cx.routeOrder(A, { here: 15 });
ok('[A] from 15 m on the 22.5 m wall: 2, 1, 3, 4 (the palace here, left to the gate, then right), 37.4 s, 16.6 m',
  ids(a15) === '2,1,3,4' && near(a15.cost, 37.4) && near(a15.walkM, 16.6) && a15.why === 'nearer end first', a15);
const k = 1.684 / 22.5, Ash = A.map(s => S(s.id, s.idx, s.m * k)), aS = cx.routeOrder(Ash, { here: 15 * k });
ok('[A] the same visitor on the Lab\'s short plane (1.68 m): the author\'s order 1, 2, 3, 4 (walking costs almost nothing)', ids(aS) === '1,2,3,4' && aS.why === 'in order', aS);
const aEnd = cx.routeOrder(A, { here: 21 });
ok('[A] from the right end (21 m): the nearest stop first, then the sweep left (4, 3, 2, 1)', ids(aEnd) === '4,3,2,1', aEnd);

// ---------- [B] ----------
const B = [S(1, 0, 1.5), S(2, 1, 4.0), S(3, 2, 6.5), S(4, 3, 9.4), S(5, 4, 13.9, 'finale'), S(6, 5, 15.2), S(7, 6, 18.8), S(8, 7, 20.4)];
const b12 = cx.routeOrder(B, { here: 12 });
ok('[B] 8 stops, the palace the Finale, from 12 m: 4, 3, 2, 1, 6, 7, 8, 5 (the left side told on the way, the right side forwards, the palace last), 85 s, 35.9 m',
  ids(b12) === '4,3,2,1,6,7,8,5' && near(b12.cost, 85) && near(b12.walkM, 35.9) && b12.why === 'back for the finale', b12);
const b17 = cx.routeOrder(B.filter(s => s.id !== 4 && s.id !== 3), { here: 17 });
ok('[B] after the detour (4 and 3 done, 2 partial) from 17 m: 7, 8, 6, 2, 1, 5 (the church here, the Domed church, back to the Torreão, the long walk left, the palace last), 79 s',
  ids(b17) === '7,8,6,2,1,5' && near(b17.cost, 79), b17);
const noPin = cx.routeOrder(B.map(s => S(s.id, s.idx, s.m)), { here: 12 });
ok('[B] without the Finale the closed form of a line: the nearer end first (the right end, 8.4 m away), then the other: (R - L) + min(here - L, R - here) = 27.3 m; the Finale costs 8.6 m more',
  ids(noPin) === '5,6,7,8,4,3,2,1' && near(noPin.walkM, (20.4 - 1.5) + Math.min(12 - 1.5, 20.4 - 12)) && near(b12.walkM - noPin.walkM, 8.6), [ids(noPin), noPin.walkM]);

// ---------- [kept] ----------
const kA = cx.routeOrder(A, { here: 15, kind: 'kept' }), nA = cx.routeOrder(A, { here: null }), jA = cx.routeOrder(A, { here: 15, kind: 'kept', force: 3 }), jN = cx.routeOrder(A, { here: null, force: 3 }), kB = cx.routeOrder(B, { here: 17, kind: 'kept' });
ok('[kept] a story keeps the author\'s order wherever the visitor stands; no position keeps it too; a jump still goes first',
  ids(kA) === '1,2,3,4' && ids(kB) === '1,2,3,4,5,6,7,8' && ids(nA) === '1,2,3,4' && ids(jA) === '3,1,2,4' && jA.why === 'your choice', [ids(kA), ids(kB), ids(nA), ids(jA)]);

// ---------- [ties] ----------
const T2 = [S('p', 0, 0), S('q', 1, 10)], tFree = cx.routeOrder(T2, { here: 5, kind: 'free' }), tFree2 = cx.routeOrder(T2.slice().reverse(), { here: 5, kind: 'free' });
ok('[ties] equal costs (the visitor midway, a free route): fewer backward links first (p, q), whatever the input\'s order', ids(tFree) === 'p,q' && ids(tFree2) === 'p,q' && near(tFree.cost, cx.routeOrder(T2, { here: 5, kind: 'free', force: 'q' }).cost), [ids(tFree), ids(tFree2)]);
const T3 = [S('a', 0, 5), S('b', 1, 5), S('c', 2, 5)], t3 = cx.routeOrder(T3, { here: 5, kind: 'free' }), t3b = cx.routeOrder([T3[2], T3[0], T3[1]], { here: 5, kind: 'free' });
ok('[ties] three stops at one spot: the author\'s order (a, b, c), deterministic', ids(t3) === 'a,b,c' && ids(t3b) === 'a,b,c', [ids(t3), ids(t3b)]);
const rep = [0, 1, 2].map(() => ids(cx.routeOrder(B, { here: 12 })));
ok('[ties] the same input gives the same order every time', rep.every(x => x === rep[0]), rep);

// ---------- [pins] ----------
const P1 = cx.routeOrder([S(1, 0, 1), S(2, 1, 5, 'opens'), S(3, 2, 9), S(4, 3, 12)], { here: 12 });
ok('[pins] a stop that Opens comes first, wherever the visitor stands', ids(P1).split(',')[0] === '2', ids(P1));
const hub = [S(1, 0, 1), S(2, 1, 4), S(3, 2, 8, 'both'), S(4, 3, 12), S(5, 4, 15)], H1 = cx.routeOrder(hub, { here: 15, hubM: 8 }), H0 = cx.routeOrder(hub, { here: 15 });
ok('[pins] Opens and ends: first, and the walk back to it is counted (the hub\'s loop costs more than ending at the far end)', ids(H1).split(',')[0] === '3' && H1.cost > H0.cost && near(H1.walkM - H0.walkM, Math.abs(8 - (hub.find(s => s.id === +ids(H1).split(',').pop()) || {}).m)), [ids(H1), H1.cost, H0.cost]);
const big = []; for (let i = 0; i < 15; i++) big.push(S(i + 1, i, i * 1.5)); const sw = cx.routeOrder(big, { here: 12 }), swF = cx.routeOrder(big.map((s, i) => i === 3 ? S(s.id, s.idx, s.m, 'finale') : s), { here: 12 });
ok('[pins] above 12 stops the sweep: the nearer end first, telling the stops on the way, then the other end; a Finale still last',
  ids(sw) === '10,11,12,13,14,15,9,8,7,6,5,4,3,2,1' && ids(swF).split(',').pop() === '4' && swF.order.length === 15, [ids(sw), ids(swF)]);

// ---------- [cut] ----------
const C = r => cx.routeCutState(r);
ok('[cut] done at its show and 70 % heard; fresh under 20 % or only its entry line; partial between, and at 90 % without its show',
  C({ show: true, heard: 70, kept: 100 }) === 'done' && C({ show: true, heard: 69, kept: 100 }) === 'partial' && C({ show: true, heard: 19, kept: 100 }) === 'fresh' &&
  C({ show: true, heard: 21, kept: 100 }) === 'partial' && C({ show: false, heard: 90, kept: 100 }) === 'partial' && C({ show: true, heard: 40, kept: 100, entryOnly: true }) === 'fresh',
  ['70', '69', '19', '21', 'noshow', 'entry'].map((x, i) => C([{ show: true, heard: 70, kept: 100 }, { show: true, heard: 69, kept: 100 }, { show: true, heard: 19, kept: 100 }, { show: true, heard: 21, kept: 100 }, { show: false, heard: 90, kept: 100 }, { show: true, heard: 40, kept: 100, entryOnly: true }][i])));

// ---------- [reduce] ----------
const R = (st, ev, here, now) => cx.routeReduce(st, ev, { stops: A, here, now: now || 0 });
let s0 = R({}, { type: 'start' }, 15, 1000);
ok('[reduce] start plans from where the visitor stands: 2, 1, 3, 4, the palace now, phase stop', s0.order.join() === '2,1,3,4' && s0.at === 2 && s0.phase === 'stop' && s0.plans === 1, s0);
let s1 = R(s0, { type: 'stopEnded', id: 2 }, 13.9, 2000);
ok('[reduce] a stop\'s end: done, the plan again from there (1, 3, 4), the link to the gate', s1.done.join() === '2' && s1.order.join() === '1,3,4' && s1.phase === 'link' && s1.plans === 2, s1);
const quiet = ['pause', 'resume', 'detour', 'stopped', 'walkoff'].map(t => R(s1, { type: t, kind: 'card' }, 20, 3000));
ok('[reduce] pause, resume, detour, stopped and walk-off never plan (no "recalculating" mid-stop); a detour, Stop and a walk-off hold the route',
  quiet.every(q => q.plans === 2 && q.order.join() === '1,3,4') && quiet[2].held.kind === 'detour' && quiet[3].held.kind === 'stopped' && quiet[4].held.kind === 'walkoff' && !!quiet[0].paused && !quiet[1].paused, quiet.map(q => [q.plans, q.held, q.paused]));
const cont = R(quiet[2], { type: 'continue' }, 20, 4000);
ok('[reduce] Continue plans again from where the visitor now stands (20 m: 4, 3, then the long walk back to 1)', !cont.held && cont.order.join() === '4,3,1' && cont.plans === 3, cont);
const jmp = R(s1, { type: 'jump', id: 4 }, 13.9, 5000);
ok('[reduce] a jump puts its stop next, the rest planned from there (4, 3, 1)', jmp.order.join() === '4,3,1' && jmp.at === 4 && jmp.phase === 'link' && jmp.why === 'your choice', jmp);
const mvA = R(s1, { type: 'moved' }, 8.5, 6000), mvB = R(s1, { type: 'moved' }, 7.5, 6000);
ok('[reduce] during a link a walk past the next stop on its far side by more than 1.5 m plans again; within 1.5 m it does not', mvA.plans === 2 && mvB.plans === 3, [mvA.plans, mvB.plans]);
const dw1 = R(s1, { type: 'dwell', id: 4, s: 11 }, 20, 7000), dw2 = R(s1, { type: 'dwell', id: 4, s: 12 }, 20, 7000);
ok('[reduce] a dwell of 12 s on another stop of the route makes it next (the ambient pivot); 11 s does not', dw1.plans === 2 && dw2.order[0] === 4 && dw2.plans === 3, [dw1.order, dw2.order]);
const cutP = R(s0, { type: 'stopCut', id: 2, run: { show: true, heard: 50, kept: 100, step: 'g3', k: 7 } }, 15, 8000), cutD = R(s0, { type: 'stopCut', id: 2, run: { show: true, heard: 80, kept: 100 } }, 15, 8000), cutF = R(s0, { type: 'stopCut', id: 2, run: { show: false, heard: 10, kept: 100 } }, 15, 8000);
ok('[reduce] a cut stop: partial keeps its step and sentence (and stays in the plan, not forced next), done ticks it, fresh plays it again',
  cutP.partial[2] && cutP.partial[2].step === 'g3' && cutP.partial[2].k === 7 && cutP.order.indexOf(2) >= 0 && cutD.done.join() === '2' && cutD.order.indexOf(2) < 0 && !cutF.partial[2] && cutF.order.indexOf(2) >= 0, [cutP.partial, cutD.done, cutF.order]);
const skp = R(s1, { type: 'skip', id: 3, how: 'later' }, 13.9, 9000), skn = R(s1, { type: 'skip', id: 3, how: 'seen' }, 13.9, 9000);
ok('[reduce] a skip: Later leaves it out as skipped, Seen it as done', skp.skipped.join() === '3' && skp.order.indexOf(3) < 0 && skn.done.indexOf(3) >= 0, [skp.order, skn.done]);
const end = [1, 3, 4].reduce((st, id) => R(st, { type: 'stopEnded', id }, 20, 10000), s1);
ok('[reduce] the last stop\'s end: nothing left, the route\'s end', end.order.length === 0 && end.phase === 'end' && end.at === null, end);

// ---------- [walk] ----------
const stops = [{ place: 'p1', card: 'k1' }, { place: 'p2', card: 'k2' }], o = { steps: () => [], entry: () => 0, link: () => 0 };
const tok = cx.routePlan(stops, 'quick', o), mea = cx.routePlan(stops, 'quick', Object.assign({ walk: i => cx.routeWalkSecs(4.5) }, o));
ok('[walk] routePlan: the measured walk (4.5 m: 9 s) once the scale is known, else the visit length\'s token (Quick 12 s)', tok.links[0].walk === 12 && mea.links[0].walk === 9 && mea.links[1].walk === 0, [tok.links, mea.links]);

console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
