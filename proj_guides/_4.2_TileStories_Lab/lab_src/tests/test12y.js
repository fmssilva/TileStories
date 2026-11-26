// test12y (about 1 s, Node only): node tests/test12y.js -> PASS/FAIL per check. Round P10.2 (calls 121 c, f, 123 d; study _4.5.1 §4.2
// rule 6, §4.4 B, §5): the time-left fit, Skip and Later, the blocked stop, the measured pace and the deep fill, in world/route-plan.js,
// run as the page runs it (vm), with the study's worked example B as the fixture.
// [fit]     example B after the detour (4 and 3 done) from 17 m at Classic: nothing changes with no limit; 13 min shrinks the lowest value
//           first (the convent to Quick); 8 min shrinks every stop to Quick and drops none; 5 min drops the convent and the house, named,
//           the plan 7, 8, 6, 5 (the study's "I'll finish on this side and end at the palace"); the Finale is never dropped;
// [cap]     Quick's 4 stops at most from 12 m: the palace (pinned) and the three of highest value per second, 4, 6, 7, 5 (the study's);
// [kept]    a story never drops: it shrinks, then says how far over it is; with the visitor's Keep them all (noDrop) nothing drops either;
// [reduce]  routeReduce with ctx.fit: the start plans and fits (the budget and the drops on the state); a jump's stop is never dropped;
// [skip]    Seen it marks done, Later keeps it skipped; Later is offered once within one section of where the visitor stands
//           (routeLaterNear), never twice, never farther;
// [blocked] a blocked stop moves to the end of the plan ("blocked later"), before a Finale; after 3 minutes it is tried again; unblocked
//           comes back; a story keeps its order;
// [pace]    routePace: 0.5 m/s until one real walk; the metres over the seconds; walks under 1 m ignored; held between 0.25 and 1.5 m/s;
// [deep]    routeStopTrim fills Classic and Deep with the deeper parts (Tell me more) up to the budget, in order, never Quick's, never a
//           cut step's.
// MUTATE=1 (or a list: drop, shrink, blocked, later, pace, deep): no drop; no shrink; blocked ignored; Later offered far away; the pace
//   fixed; no deep fill. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['drop', 'shrink', 'blocked', 'later', 'pace', 'deep'] : process.env.MUTATE.split(',')) : [];
const cx = {}; vm.createContext(cx);
let src = fs.readFileSync(path.join(__dirname, '..', 'src', 'world', 'route-plan.js'), 'utf8');
const mut = (k, a, b, why) => { if (!MUT.includes(k)) return; if (src.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); src = src.split(a).join(b); console.log('MUTATION: ' + why) };
mut('drop', 'while(!kept&&!ctx.noDrop&&!timeOk())if(!drop())break;', '', 'no drop for time');
mut('shrink', 'budget[c]=ROUTE_LENS[ROUTE_LENS.indexOf(budget[c])-1]}', 'break}', 'no shrink');
mut('blocked', 'return left.filter(function(s){return b[s.id]&&b[s.id]>now&&s.id!==ctx.force})', 'return [].filter(function(s){return b[s.id]&&b[s.id]>now&&s.id!==ctx.force})', 'blocked stops ignored');
mut('later', 'if(d<=(sectionM||ROUTE_FLEX.section_m)&&d<bd)', 'if(d<bd)', 'Later offered however far');
mut('pace', 'return t>0?Math.max(ROUTE_FLEX.pace_min', 'return 0>1?Math.max(ROUTE_FLEX.pace_min', 'the pace never measured');
mut('deep', 'if(o.deep)steps.forEach(', 'if(false)steps.forEach(', 'no deep fill');
vm.runInContext(src, cx, { filename: 'route-plan.js' });
const SECS = { quick: 60, classic: 120, deep: 180 };
const S = (id, idx, m, role, lv) => ({ id, idx, m, role: role || '', secs: SECS, value: cx.routeValue(lv || 2, false, false) });
// example B: 1 convent (level 3), 2 house, 3 hill, 4 gate (level 1), 5 palace (Finale, level 1), 6 Torreão, 7 twin-tower (level 1), 8 domed
const B = [S(1, 0, 1.5, '', 3), S(2, 1, 4.0, '', 2), S(3, 2, 6.5, '', 2), S(4, 3, 9.4, '', 1), S(5, 4, 13.9, 'finale', 1), S(6, 5, 15.2, '', 2), S(7, 6, 18.8, '', 1), S(8, 7, 20.4, '', 2)];
const left = B.filter(s => s.id !== 4 && s.id !== 3), base = { stops: B, len: 'classic', cap: null, kind: 'flexible', here: 17, linkS: 5, walkTok: null };
const fit = L => { const o = cx.routeOrder(left, { here: 17 }); return cx.routeFit(o.order, Object.assign({}, base, { left: L })) };

// ---------- [fit] ----------
const f0 = fit(null), f13 = fit(13 * 60), f8 = fit(8 * 60), f5 = fit(5 * 60);
ok('[fit] no limit: the plan as ordered (7, 8, 6, 2, 1, 5), every stop at Classic, nothing dropped', f0.order.join() === '7,8,6,2,1,5' && Object.values(f0.budget).every(v => v === 'classic') && !f0.dropped.length, f0);
ok('[fit] 13 minutes: the stop of lowest value shrinks first (the convent to Quick), the rest stay Classic, nothing dropped, it fits',
  f13.budget[1] === 'quick' && [2, 5, 6, 7, 8].every(id => f13.budget[id] === 'classic') && !f13.dropped.length && f13.secs <= 13 * 60, f13);
ok('[fit] 8 minutes: every stop shrinks to Quick and none is dropped (shrink first, call 121 c)', Object.values(f8.budget).every(v => v === 'quick') && !f8.dropped.length && f8.secs <= 480, f8);
ok('[fit] 5 minutes: the convent and the house are dropped, named; the plan 7, 8, 6, 5 ends at the palace (the study\'s example)',
  f5.order.join() === '7,8,6,5' && f5.dropped.slice().sort().join() === '1,2' && f5.secs <= 300 && f5.over === 0, f5);
const f1 = fit(60);
ok('[fit] even one minute never drops the Finale (pinned): the palace stays, over says by how much', f1.order.indexOf(5) >= 0 && f1.over > 0, f1);

// ---------- [cap] ----------
const oc = cx.routeOrder(B, { here: 12 }), fc = cx.routeFit(oc.order, Object.assign({}, base, { len: 'quick', left: null, cap: 4, here: 12 }));
ok('[cap] Quick at 4 stops at most from 12 m: the palace (pinned) and the three of highest value per second: 4, 6, 7, 5', fc.order.join() === '4,6,7,5' && fc.dropped.length === 4, fc);

// ---------- [kept] ----------
const fk = cx.routeFit([1, 2, 3], Object.assign({}, base, { kind: 'kept', left: 100, here: 1 }));
ok('[kept] a story never drops: all three stops kept, each shrunk to Quick, and it says how far over (about 1 s for every second past)',
  fk.order.join() === '1,2,3' && !fk.dropped.length && Object.values(fk.budget).every(v => v === 'quick') && fk.over > 0, fk);
const fn = cx.routeFit(cx.routeOrder(left, { here: 17 }).order, Object.assign({}, base, { left: 300, noDrop: true }));
ok('[kept] Keep them all (noDrop): every stop stays, shrunk, the plan runs over', fn.order.length === 6 && !fn.dropped.length && fn.over > 0, fn);

// ---------- [reduce] ----------
const ctxR = (here, extra) => Object.assign({ stops: B, here, now: 0, fit: { len: 'classic', left: 5 * 60, cap: null, linkS: 5, walkTok: null } }, extra || {});
let st = cx.routeReduce({}, { type: 'start' }, ctxR(17));
ok('[reduce] the start plans and fits: 5 minutes from 17 m keep a shorter plan, its drops and budgets on the state, its seconds within the time',
  st.dropped.length > 0 && st.secs <= 300 && st.order.every(id => !!st.budget[id]) && st.order.indexOf(5) === st.order.length - 1, st);
const sj = cx.routeReduce(st, { type: 'jump', id: st.dropped[0] }, ctxR(17));
ok('[reduce] a jump to a dropped stop: the visitor\'s choice comes first and is never dropped', sj.order[0] === st.dropped[0] && sj.dropped.indexOf(st.dropped[0]) < 0, sj);
const sk = cx.routeReduce(st, { type: 'keepAll' }, ctxR(17));
ok('[reduce] keepAll: the same plan keeps every stop (none dropped)', sk.keepAll && !sk.dropped.length && sk.order.length === 8, sk);

// ---------- [skip] ----------
const A = [S('g', 0, 9.4), S('p', 1, 13.9), S('t', 2, 18.8), S('d', 3, 20.4)];
let sa = cx.routeReduce({}, { type: 'start' }, { stops: A, here: 15, now: 0 });
const seen = cx.routeReduce(sa, { type: 'skip', id: 'g', how: 'seen' }, { stops: A, here: 13.9, now: 1 }), later = cx.routeReduce(sa, { type: 'skip', id: 'g', how: 'later' }, { stops: A, here: 13.9, now: 1 });
ok('[skip] Seen it: done (never offered again); Later: skipped (a hollow bead), out of the plan', seen.done.indexOf('g') >= 0 && seen.order.indexOf('g') < 0 && later.skipped.indexOf('g') >= 0 && later.order.indexOf('g') < 0 && later.done.indexOf('g') < 0, { seen, later });
const nearAt = cx.routeLaterNear(later, A, 11, 2.8), farAt = cx.routeLaterNear(later, A, 18.8, 2.8), offered = cx.routeReduce(later, { type: 'laterOffered', id: 'g' }, { now: 2 }), again = cx.routeLaterNear(offered, A, 11, 2.8);
ok('[skip] Later is offered once within one section (2.8 m) of where the visitor stands: at 11 m yes, at 18.8 m no, never twice', nearAt === 'g' && farAt === null && again === null, { nearAt, farAt, again });

// ---------- [blocked] ----------
let sb = cx.routeReduce(sa, { type: 'stopEnded', id: 'p' }, { stops: A, here: 13.9, now: 1000 });
const nxt = sb.order[0], bl = cx.routeReduce(sb, { type: 'blocked', id: nxt }, { stops: A, here: 13.9, now: 2000 });
ok('[blocked] a crowd at the next stop: it moves to the end of the plan ("blocked later") for 3 minutes', bl.order[bl.order.length - 1] === nxt && bl.order[0] !== nxt && bl.why === 'blocked later' && bl.blocked[nxt] === 2000 + 180000, { sb: sb.order, bl });
const ex = cx.routeReduce(bl, { type: 'detourEnded' }, { stops: A, here: 13.9, now: 2000 + 181000 }), ub = cx.routeReduce(bl, { type: 'unblocked', id: nxt }, { stops: A, here: 13.9, now: 3000 });
ok('[blocked] after 3 minutes it is tried again, and unblocked comes back to its place', ex.order[0] === nxt && ub.order[0] === nxt, { ex: ex.order, ub: ub.order });
const Af = [S('g', 0, 9.4), S('p', 1, 13.9, 'finale'), S('t', 2, 18.8), S('d', 3, 20.4)], of = cx.routeOrder(Af, { here: 9.4, blocked: { g: 9e9 }, now: 0 });
ok('[blocked] a blocked stop goes last but before a Finale', of.order[of.order.length - 1] === 'p' && of.order[of.order.length - 2] === 'g', of);
const ok2 = cx.routeOrder(A, { kind: 'kept', here: 15, blocked: { g: 9e9 }, now: 0 });
ok('[blocked] a story keeps its order (it offers the picture or a wait instead)', ok2.order.join() === 'g,p,t,d', ok2);

// ---------- [pace] ----------
ok('[pace] 0.5 m/s until one real walk is measured', cx.routePace([]) === 0.5 && cx.routePace([{ m: 0.4, s: 9 }]) === 0.5, cx.routePace([]));
ok('[pace] the metres over the seconds (4.5 m in 6 s and 3 m in 4 s: 0.75 m/s), held between 0.25 and 1.5 m/s',
  Math.abs(cx.routePace([{ m: 4.5, s: 6 }, { m: -3, s: 4 }]) - 0.75) < 1e-9 && cx.routePace([{ m: 10, s: 2 }]) === 1.5 && cx.routePace([{ m: 2, s: 60 }]) === 0.25, [cx.routePace([{ m: 4.5, s: 6 }, { m: -3, s: 4 }])]);

// ---------- [deep] ----------
const steps = [{ id: 't', act: 'teaser', secs: 5 }, { id: 'a', act: 'read', secs: 20, deep: 15 }, { id: 'b', act: 'show', secs: 20, deep: 30 }, { id: 'c', act: 'read', secs: 20, deep: 10 }, { id: 'e', act: 'end', secs: 5 }];
const tq = cx.routeStopTrim(steps, 60, { deep: false }), tc = cx.routeStopTrim(steps, 110, { deep: true }), tt = cx.routeStopTrim(steps, 90, { deep: true });
ok('[deep] Quick never fills with deeper parts; Classic fills them in order while they fit (60 s of steps: at 110 s a and b, 105 s; at 90 s a, then c since b no longer fits, 85 s)',
  !tq.deep.length && tc.deep.join() === 'a,b' && tc.secs === 105 && tt.deep.join() === 'a,c' && tt.secs === 85, { tq, tc, tt });

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
