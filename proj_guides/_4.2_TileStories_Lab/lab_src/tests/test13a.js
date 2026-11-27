// test13a (about 1 s, Node only): node tests/test13a.js -> PASS/FAIL per check. Round P10.3 (call 126; study _4.5.1 §4.1, §4.2 rules 6
// and 8, _4.5 C4): You, open's nearest, the wake's 1.2 s, the time left's floor and a story's no-drop and start, in world/route-plan.js,
// run as the page runs it (vm), with the study's worked example B as the fixture.
// [nearest] You, open (free): the nearest place not yet seen first, then the nearest from there (from 12 m: 4, 3, 2, 1, 6, 7, 8, with
//           the Finale pin still last); two places woken out of order; ties by the author's order; no position: the author's order;
// [wake]    routeWake: a place held in the middle wakes at 1.2 s, not at 1.1 s; another place restarts the clock; none resets it; the
//           ambient pivot's 12 s with the same rule; routeWakeable: in order only the plan's next, open every place not yet seen;
// [floor]   retired (round P10.7t, call 143 a, h): no floor and no fit; the minimum is every place's heart (test13o);
// [story]   a story (kept) never reorders (routeOrder keeps the author's order wherever the visitor stands);
// [start]   rule 8: routeKeptStart sends the visitor to the first stop left (its signed metres) when away from it; null at it (within
//           half a section) or with no position.
// MUTATE=1 (or a list: nearest, wake, story, start): the free order searched like a list's; the wake at once; a story
// reordered; a story starts where the visitor stands. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['nearest', 'wake', 'story', 'start'] : process.env.MUTATE.split(',')) : [];
const cx = {}; vm.createContext(cx);
let src = fs.readFileSync(path.join(__dirname, '..', 'src', 'world', 'route-plan.js'), 'utf8');
const mut = (k, a, b, why) => { if (!MUT.includes(k)) return; if (src.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); src = src.split(a).join(b); console.log('MUTATION: ' + why) };
mut('nearest', 'var free=ctx.kind==="free",', 'var free=false,', 'the free order searched like a list');
mut('wake', 'woke:now-w.t>=(s||ROUTE_FLEX.wake_s)*1000?id:null', 'woke:id', 'the wake at once');
mut('story', 'if(ctx.kind==="kept"||ctx.here==null&&!force)', 'if(ctx.here==null&&!force)', 'a story reordered');
mut('start', 'return Math.abs(d)<=(sectionM||ROUTE_FLEX.section_m)/2?null:{walkTo:f.id,m:d}', 'return null', 'a story starts where the visitor stands');
vm.runInContext(src, cx);
const ids = r => r.order.join(',');
// example B (the study's §4.4): 8 stops on the 22.5 m wall, the palace a Finale
const S = (id, idx, m, role, secs, value) => ({ id: String(id), idx, m, role: role || '', secs: secs || { quick: 50, classic: 110, deep: 170 }, value: value || 2 });
const B = [S(1, 0, 1.5, '', null, 1), S(2, 1, 4.0), S(3, 2, 6.5), S(4, 3, 9.4, '', null, 3), S(5, 4, 13.9, 'finale', null, 3), S(6, 5, 15.2), S(7, 6, 18.8, '', null, 3), S(8, 7, 20.4)];

// ---------- [nearest] ----------
const o1 = cx.routeOrder(B, { kind: 'free', here: 12 }), o2 = cx.routeOrder(B, { kind: 'free', here: 19 });
ok('[nearest] You, open from 12 m: the nearest unseen first, then the nearest from there, the Finale still last (4, 3, 2, 1, 6, 7, 8, 5)', ids(o1) === '4,3,2,1,6,7,8,5' && o1.why === 'nearest first', [ids(o1), o1.why]);
ok('[nearest] from 19 m: 7, 8, 6, 4, 3, 2, 1, 5 (the church here, the Domed church 1.6 m on, back to the Torreão, then the gate onwards)', ids(o2) === '7,8,6,4,3,2,1,5', ids(o2));
const B2 = B.filter(s => s.id !== '7' && s.id !== '4'), o3 = cx.routeOrder(B2, { kind: 'free', here: 18.8 });
ok('[nearest] two places woken out of order (the church and the gate seen): from the church the nearest unseen is the Domed church', o3.order[0] === '8', ids(o3));
const T = [S('a', 0, 5), S('b', 1, 7), S('c', 2, 3)], oT = cx.routeOrder(T, { kind: 'free', here: 5 + 0 }), oT2 = cx.routeOrder([S('a', 0, 4), S('b', 1, 6)], { kind: 'free', here: 5 });
ok('[nearest] ties by the author\'s order (4 m and 6 m from 5 m: a first); a stop here first', oT2.order.join() === 'a,b' && oT.order[0] === 'a', [oT2.order, oT.order]);
const oN = cx.routeOrder(B, { kind: 'free', here: null });
ok('[nearest] no position (the rest view): the author\'s order', ids(oN) === '1,2,3,4,5,6,7,8', ids(oN));

// ---------- [wake] ----------
let w = cx.routeWake(null, 'p', 1000); const w1 = cx.routeWake(w, 'p', 2100), w2 = cx.routeWake(w, 'p', 2200), w3 = cx.routeWake(w1, 'q', 2300), w4 = cx.routeWake(w1, null, 2300);
ok('[wake] held in the middle 1.1 s: not yet; 1.2 s: it wakes', !w.woke && !w1.woke && w2.woke === 'p', [w, w1, w2]);
ok('[wake] another place starts its own clock; none resets it', w3.id === 'q' && w3.t === 2300 && !w3.woke && w4.id === null && !w4.woke, [w3, w4]);
const a1 = cx.routeWake(cx.routeWake(null, 'p', 0), 'p', 11900, 12), a2 = cx.routeWake(cx.routeWake(null, 'p', 0), 'p', 12000, 12);
ok('[wake] the ambient pivot\'s 12 s by the same rule (11.9 s: not yet; 12 s: yes)', !a1.woke && a2.woke === 'p', [a1, a2]);
const st = { order: ['6', '7', '8'], done: ['4', '3'] };
ok('[wake] in order only the plan\'s next may wake; open every place not yet seen (one kept for Later included)',
  cx.routeWakeable(st, 'flexible', B).join() === '6' && cx.routeWakeable(st, 'kept', B).join() === '6' && cx.routeWakeable(st, 'free', B).join() === '1,2,5,6,7,8', [cx.routeWakeable(st, 'free', B)]);

// ---------- [floor] ----------
ok('[floor] retired: no routeFit, no floor (the minimum is every place\'s heart; nothing is cut for time)', typeof cx.routeFit === 'undefined');
const F0 = { stops: B.slice(0, 4), len: 'classic', kind: 'flexible', here: 1.5, pace: 0.5, linkS: 4, walkTok: 12 };

// ---------- [story] ----------
const k2 = cx.routeOrder(B, { kind: 'kept', here: 15 });
ok('[story] a story never reorders (from 15 m: 1 to 8 in the author\'s order)', ids(k2) === '1,2,3,4,5,6,7,8', ids(k2));

// ---------- [start] ----------
const ks1 = cx.routeKeptStart(B, 13.9, 2.8), ks2 = cx.routeKeptStart(B, 2.5, 2.8), ks3 = cx.routeKeptStart(B, null, 2.8), ks4 = cx.routeKeptStart(B.slice(2), 1.5, 2.8);
ok('[start] by the palace (13.9 m) a story starting at the convent (1.5 m) sends the visitor 12.4 m to the left', ks1 && ks1.walkTo === '1' && Math.abs(ks1.m + 12.4) < 1e-9, ks1);
ok('[start] within half a section of its first stop, or with no position: it starts there (null)', ks2 === null && ks3 === null, [ks2, ks3]);
ok('[start] the first stop LEFT (1 and 2 done: the castle hill at 6.5 m, 5 m to the right)', ks4 && ks4.walkTo === '3' && Math.abs(ks4.m - 5) < 1e-9, ks4);

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
