// test13c (about 1 s, Node only): node tests/test13c.js -> PASS/FAIL per check. Round P10.4 (call 129 d; study _4.5 E1, §5.1, Q1 a;
// _4.5.1 §4.2 "Late joiner", §4.3 step 3): the welcome's door order, the late joiner and the visit's clock, in world/route-plan.js, run as
// the page runs it (vm).
// [doors]  welcomeDoors: a first visit: Take the tour (with its minutes), Play (soon while no game plays), Watch the wall, Just look around;
//          a route kept: Continue the tour (stop n of m) first, Start again beside it, then the same three; the author's Play and Watch
//          the wall Off leave them out; Just look around always last; a game that plays drops the soon;
// [late]   routeLate: 8 minutes left of Classic's 30 is late (it names 8); 16 left is not; exactly half is not; no time left known or no
//          minutes: never late; under a minute left still says 1;
// [clock]  visitClock: the welcome starts the visit's clock (a new visit: it restarts it); a route starts it only when nothing has.
// MUTATE=1 (or a list: doors, late, clock): Continue never first; never late; the clock left to the first route. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['doors', 'late', 'clock'] : process.env.MUTATE.split(',')) : [];
const cx = {}; vm.createContext(cx);
let src = fs.readFileSync(path.join(__dirname, '..', 'src', 'world', 'route-plan.js'), 'utf8');
const mut = (k, a, b, why) => { if (!MUT.includes(k)) return; if (src.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); src = src.split(a).join(b); console.log('MUTATION: ' + why) };
mut('doors', 'var out=o.saved?', 'var out=false?', 'Continue never first');
mut('late', 'return left<minutes*60*ROUTE_FLEX.late_share?', 'return false?', 'never late');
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
const l8 = cx.routeLate(8 * 60 - 3, 30), l16 = cx.routeLate(16 * 60, 30), l15 = cx.routeLate(15 * 60, 30), l0 = cx.routeLate(20, 30);
ok('[late] 8 minutes left of Classic\'s 30: a late joiner told "about 8"; 16 left and exactly half: not late', l8 && l8.min === 8 && l16 === null && l15 === null, { l8, l16, l15 });
ok('[late] under a minute left still says 1; no time left known, or a length with no minutes: never late',
  l0 && l0.min === 1 && cx.routeLate(null, 30) === null && cx.routeLate(60, 0) === null && cx.routeLate(60, undefined) === null, { l0 });
ok('[late] Quick\'s 10 minutes: 4 left is late, 6 left is not', !!cx.routeLate(4 * 60, 10) && cx.routeLate(6 * 60, 10) === null);

// ---------- [clock] ----------
const T = 1e12;
ok('[clock] the welcome starts the visit\'s clock, and a new visit\'s welcome starts it again', cx.visitClock(0, 'welcome', T) === T && cx.visitClock(T - 5000, 'welcome', T) === T, [cx.visitClock(0, 'welcome', T), cx.visitClock(T - 5000, 'welcome', T)]);
ok('[clock] a route keeps the clock the welcome started; with none started (a page opened mid-visit) it starts it',
  cx.visitClock(T - 60000, 'route', T) === T - 60000 && cx.visitClock(0, 'route', T) === T, [cx.visitClock(T - 60000, 'route', T), cx.visitClock(0, 'route', T)]);
ok('[clock] the late joiner reads the clock from the welcome: 22 minutes after it, Classic has 8 left (late)',
  (function () { const t0 = cx.visitClock(0, 'welcome', T), left = Math.max(0, 30 * 60 - (T + 22 * 60000 - t0) / 1000), l = cx.routeLate(left, 30); return l && l.min === 8; })());

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
