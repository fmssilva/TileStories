// test12y (about 1 s, Node only): node tests/test12y.js -> PASS/FAIL per check. Round P10.2 (calls 121 c, f, 123 d; study _4.5.1 §4.2
// rule 6, §4.4 B, §5): the time-left fit, Skip and Later, the blocked stop, the measured pace and the deep fill, in world/route-plan.js,
// run as the page runs it (vm), with the study's worked example B as the fixture.
// [retired] round P10.7t (call 143 h): the time-left fit (routeFit's shrink and drop, the stops cap, the floor, routeFitSecs), routeReduce's
//           fit path and its keepAll, and routeStopTrim's deep fill are gone: the visitor's time is theirs, filled block by block (test13o);
// [skip]    Seen it marks done, Later keeps it skipped; Later is offered once within one section of where the visitor stands
//           (routeLaterNear), never twice, never farther;
// [blocked] a blocked stop moves to the end of the plan ("blocked later"), before a Finale; after 3 minutes it is tried again; unblocked
//           comes back; a story keeps its order;
// [pace]    routePace: 0.5 m/s until one real walk; the metres over the seconds; walks under 1 m ignored; held between 0.25 and 1.5 m/s;
// MUTATE=1 (or a list: blocked, later, pace): blocked ignored; Later offered far away; the pace fixed. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['blocked', 'later', 'pace'] : process.env.MUTATE.split(',')) : [];
const cx = {}; vm.createContext(cx);
let src = fs.readFileSync(path.join(__dirname, '..', 'src', 'world', 'route-plan.js'), 'utf8');
const mut = (k, a, b, why) => { if (!MUT.includes(k)) return; if (src.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); src = src.split(a).join(b); console.log('MUTATION: ' + why) };
mut('blocked', 'return left.filter(function(s){return b[s.id]&&b[s.id]>now&&s.id!==ctx.force})', 'return [].filter(function(s){return b[s.id]&&b[s.id]>now&&s.id!==ctx.force})', 'blocked stops ignored');
mut('later', 'if(d<=(sectionM||ROUTE_FLEX.section_m)&&d<bd)', 'if(d<bd)', 'Later offered however far');
mut('pace', 'return t>0?Math.max(ROUTE_FLEX.pace_min', 'return 0>1?Math.max(ROUTE_FLEX.pace_min', 'the pace never measured');
vm.runInContext(src, cx, { filename: 'route-plan.js' });
const SECS = { quick: 60, classic: 120, deep: 180 };
const S = (id, idx, m, role, lv) => ({ id, idx, m, role: role || '', secs: SECS, value: cx.routeValue(lv || 2, false, false) });
// example B: 1 convent (level 3), 2 house, 3 hill, 4 gate (level 1), 5 palace (Finale, level 1), 6 Torreão, 7 twin-tower (level 1), 8 domed
const B = [S(1, 0, 1.5, '', 3), S(2, 1, 4.0, '', 2), S(3, 2, 6.5, '', 2), S(4, 3, 9.4, '', 1), S(5, 4, 13.9, 'finale', 1), S(6, 5, 15.2, '', 2), S(7, 6, 18.8, '', 1), S(8, 7, 20.4, '', 2)];
const left = B.filter(s => s.id !== 4 && s.id !== 3), base = { stops: B, len: 'classic', cap: null, kind: 'flexible', here: 17, linkS: 5, walkTok: null };

// ---------- [retired] ----------
ok('[retired] no automatic cut for time: routeFit, routeFitSecs, routeStopTrim and the late joiner are gone; routeReduce plans no fit and keeps no keepAll',
  ['routeFit', 'routeFitSecs', 'routeStopTrim', 'routeLate'].every(f => typeof cx[f] === 'undefined') && (function () { const st = cx.routeReduce({ id: 'r' }, { type: 'start' }, { stops: left, here: 17, now: 1 }); return !('dropped' in st) && !('budget' in st) && !('keepAll' in st) && st.order.length === left.length })());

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

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
