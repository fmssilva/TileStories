// test13c (about 1 s, Node only): node tests/test13c.js -> PASS/FAIL per check. Round P10.4 (call 129 d; study _4.5 E1, §5.1, Q1 a;
// _4.5.1 §4.3 step 3): the welcome's door order, the notice past the visitor's time (the late joiner's place) and the visit's clock, in world/route-plan.js, run as
// the page runs it (vm).
// [doors]  welcomeDoors: a first visit: Take the tour (with its minutes), Play (soon while no game plays), Watch the wall, Just look around;
//          a route kept: Continue the tour (stop n of m) first, Start again beside it, then the same three; the author's Play and Watch
//          the wall Off leave them out; Just look around always last; a game that plays drops the soon;
// [late]   round P10.7t (call 143 h): the late joiner retired (routeLate gone: no visit minutes to be late against); the visit's clock
//          only informs: past the plan, routeOverNotice says the minutes past once a place, never a cut;
// [clock]  visitClock: the welcome starts the visit's clock (a new visit: it restarts it); a route starts it only when nothing has.
// MUTATE=1 (or a list: doors, late, clock): Continue never first; the notice said twice at one place; the clock left to the first route.
// Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['doors', 'late', 'clock'] : process.env.MUTATE.split(',')) : [];
const cx = {}; vm.createContext(cx);
let src = fs.readFileSync(path.join(__dirname, '..', 'src', 'world', 'route-plan.js'), 'utf8');
const mut = (k, a, b, why) => { if (!MUT.includes(k)) return; if (src.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); src = src.split(a).join(b); console.log('MUTATION: ' + why) };
mut('doors', 'var out=o.saved?', 'var out=false?', 'Continue never first');
mut('late', '||(st.told||[]).indexOf(st.at)>=0)return null', ')return null', 'the notice said twice at one place');
mut('clock', 'return ev==="welcome"?now:t0||now', 'return t0||(ev==="welcome"?0:now)', 'the clock left to the first route');
vm.runInContext(src, cx);
const K = ds => ds.map(d => d.k + (d.beside ? '(beside)' : '') + (d.soon ? '(soon)' : '')).join(',');

// ---------- [doors] ----------
const d1 = cx.welcomeDoors({ saved: null, play: true, watch: true, playReady: false, min: 7 });
ok('[doors] a first visit: Take the tour (7 min), Play (soon), Watch the wall, Just look around', K(d1) === 'tour,play(soon),watch,look' && d1[0].min === 7, K(d1));
const d2 = cx.welcomeDoors({ saved: { n: 2, m: 4 }, play: true, watch: true, min: 7 });
ok('[doors] a route kept: Continue the tour (stop 2 of 4) first, Start again beside it, then Play, Watch the wall, Just look around',
  K(d2) === 'continue,again(beside),play(soon),watch,look' && d2[0].n === 2 && d2[0].m === 4, K(d2));
const d3 = cx.welcomeDoors({ saved: { n: 1, m: 4 }, play: false, watch: false });
ok('[doors] Play and Watch the wall Off leave them out; Just look around stays last', K(d3) === 'continue,again(beside),look', K(d3));
const d4 = cx.welcomeDoors({ play: true, watch: false, playReady: true, min: 4 });
ok('[doors] a game that plays: Play without its soon; no options at all: the defaults', K(d4) === 'tour,play,look' && K(cx.welcomeDoors()) === 'tour,play(soon),watch,look', [K(d4), K(cx.welcomeDoors())]);

// ---------- [late] ----------
ok('[late] the late joiner retired: no routeLate (the start line says the plan\'s real minutes)', typeof cx.routeLate === 'undefined');
const n1 = cx.routeOverNotice({ t0: 1000, planned: 120, at: 'a', told: [] }, 301000), n2 = cx.routeOverNotice({ t0: 1000, planned: 120, at: 'a', told: ['a'] }, 301000), n3 = cx.routeOverNotice({ t0: 1000, planned: 290, at: 'b', told: [] }, 301000);
ok('[late] the clock informs: 3 minutes past the plan at a place\'s end says 3, once a place; 10 s past says nothing; no start, nothing', n1 && n1.min === 3 && n2 === null && n3 === null && cx.routeOverNotice({ t0: 0 }, 5) === null, [n1, n2, n3]);

// ---------- [clock] ----------
const T = 1e12;
ok('[clock] the welcome starts the visit\'s clock, and a new visit\'s welcome starts it again', cx.visitClock(0, 'welcome', T) === T && cx.visitClock(T - 5000, 'welcome', T) === T, [cx.visitClock(0, 'welcome', T), cx.visitClock(T - 5000, 'welcome', T)]);
ok('[clock] a route keeps the clock the welcome started; with none started (a page opened mid-visit) it starts it',
  cx.visitClock(T - 60000, 'route', T) === T - 60000 && cx.visitClock(0, 'route', T) === T, [cx.visitClock(T - 60000, 'route', T), cx.visitClock(0, 'route', T)]);
ok('[clock] the over-time notice reads the clock from the welcome: 22 minutes after it, a 14-minute plan is 8 minutes past (information only)',
  (function () { const t0 = cx.visitClock(0, 'welcome', T), o = cx.routeOverNotice({ t0: t0, planned: 14 * 60, at: 'x', told: [] }, T + 22 * 60000); return o && o.min === 8; })());

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
