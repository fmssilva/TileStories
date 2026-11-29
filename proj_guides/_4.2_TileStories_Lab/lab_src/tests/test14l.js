// test14l (Node, about 2 s): node tests/test14l.js -> PASS/FAIL per check. Round P10.11 (study _4.9 §5.1, §5.9 S5, P3, F6, F9; _4.5 T3;
// _4.5.1 §4.1, §4.3): the story route's plan and the route stack, the pure rules of world/story-plan.js and world/route-plan.js run as the
// page runs them (one context: test14j's files and world/route-plan.js), on the Lab wall's real stories and places.
// [links]    S5's stops are its beats' links (the first beat's place, then each link), never typed: Classic the river (the Arched gate),
//            the square (the Twin-tower church), the palace, the bells (the Domed church); every link beat names its stop; a beat's link
//            taken away drops its stop;
// [lengths]  Quick, Classic and Deep pick the stops by the beats' tags: Quick 3, Classic 4, Deep 5 (Castle Hill), Quick within Classic
//            within Deep, each longer; Fun and Expert, EN and PT;
// [choice]   one dilemma: its beat plans both branches (each its pick's words), the branches are never in the flow, the join line; a
//            second choice and a choice naming a missing branch are the build's problems;
// [cameo]    the captain's cameo: his prop the captain's hat, his voice "other" a man's (cameo_man); a woman's cast is cameo_woman; none
//            without "other";
// [end]      the callback: a find on the river (the palace's River part), Fun then tells it back, Expert not; kept at Quick;
// [stack]    the route stack pushes (a route once, the most recent last), drops the oldest past its max, takes a route off (its record and
//            the rest), finds one;
// [themes]   a topic with at least 3 places with a card is a route (architecture: one stop a card); fewer is not; ranked by the visitor's
//            interests first;
// [problems] the shipped stories (S5 included) have none; a link to no place is one.
// MUTATE=1 (or a list: links, lengths, choice, stack, themes): the links ignored (the stops from every beat's place); every beat at every
//   length; the branches played in the flow; the stack never deduplicated; any topic a route. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['links', 'lengths', 'choice', 'stack', 'themes'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const mut = (k, s, a, b, why) => { if (!MUT.includes(k)) return s; if (s.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); console.log('MUTATION: ' + why); return s.split(a).join(b) };
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, G: {}, ui: { m: { poi: 'painting' } },
  TAud(by) { const w = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { w[l + '|' + a] = by[a][l] })); return w } };
cx.UI = new Proxy({}, { get: (o, k) => ({ en: String(k), pt: String(k) }) });
vm.createContext(cx);
const load = (f, m) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (m) s = m(s); vm.runInContext(s, cx, { filename: f }) };
['core/state.js', 'core/effects.js', 'core/media.js', 'core/content.js', 'world/places.js', 'world/wall-moments.js', 'world/moment-plan.js', 'world/time-plan.js', 'world/geo-osm-lab.js', 'world/geo-plan.js'].forEach(f => load(f));
load('world/story-plan.js', s => {
  s = mut('links', s, 'var s=b.link||(!out.length&&b.where?b.where.place:"");', 'var s=b.where?b.where.place:"";', 'the links ignored: the stops from every beat\'s place');
  s = mut('lengths', s, 'if(storyLenRank(ctx.len||"classic")<storyLenRank(t.len||"quick"))return false;', '', 'every beat at every length');
  s = mut('choice', s, '(story.beats||[]).forEach(function(b){if(br[b.id])return;', '(story.beats||[]).forEach(function(b){', 'the branches played in the flow');
  return s });
load('world/route-plan.js', s => {
  s = mut('stack', s, 'var out=(stack||[]).filter(function(x){return x.id!==rec.id});out.push(rec);', 'var out=(stack||[]).slice();out.push(rec);', 'the stack never deduplicated');
  s = mut('themes', s, '.filter(function(x){return x.stops.length>=(min||ROUTE_FLEX.theme_min)})', '', 'any topic a route');
  return s });
const J = src => JSON.parse(vm.runInContext('JSON.stringify(' + src + ')', cx));
const plan = (o, id) => J('storyPlan(storyOf("' + (id || 's5_ship') + '"),' + JSON.stringify(o || {}) + ')');
const ids = p => p.beats.map(b => b.id);

// ---------- [links] ----------
const c = plan({ len: 'classic' }), links = c.beats.filter(b => b.link);
const noL3 = J('(function(){var s=JSON.parse(JSON.stringify(storyOf("s5_ship")));s.beats.forEach(function(b){if(b.id==="l3")delete b.link});return storyPlan(s,{len:"classic"}).stops})()');
ok('[links] S5\'s stops are its links: Classic the Arched gate, the Twin-tower church, the Ribeira Palace, the Domed church; each link beat names its stop and plays at it; a link taken away drops its stop',
  c.stops.join() === 'arched_gate,twin_tower_church,ribeira_palace,domed_church' && links.map(b => b.id + '>' + b.link).join() === 'l1>twin_tower_church,l2>ribeira_palace,l3>domed_church' &&
  links.every(b => c.stops[b.stop] === b.link) && c.beats[0].stop === 0 && noL3.join() === 'arched_gate,twin_tower_church,ribeira_palace', { stops: c.stops, links: links.map(b => [b.id, b.link, b.stop]), noL3 });

// ---------- [lengths] ----------
const q = plan({ len: 'quick' }), d = plan({ len: 'deep' }), sub = (a, b) => a.every(x => b.includes(x));
const fun = plan({ len: 'classic', aud: 'fun' }), pt = plan({ len: 'classic', lang: 'pt' });
ok('[lengths] Quick 3 stops (t1, l1, l2, t4), Classic 4, Deep 5 with Castle Hill; Quick within Classic within Deep, each longer; Fun\'s words, PT\'s',
  q.stops.length === 3 && ids(q).join() === 't1,l1,l2,t4' && c.stops.length === 4 && d.stops.length === 5 && d.stops[4] === 'castle_hill' && sub(ids(q), ids(c)) && sub(ids(c), ids(d)) && q.len_s < c.len_s && c.len_s < d.len_s &&
  /never seen so many masts/.test(fun.beats[0].line) && !/busiest/.test(fun.beats[0].line) && /busiest/.test(c.beats[0].line) && /Tejo/.test(pt.beats[0].line) && /inventado/.test(pt.kind_text) && c.kind_line === 'st_kind_imagined_line',
  { q: [ids(q), q.stops], c: [ids(c), c.stops], d: [ids(d), d.stops], s: [q.len_s, c.len_s, d.len_s], fun: fun.beats[0].line, pt: pt.beats[0].line });

// ---------- [choice] ----------
const t3 = c.beats.filter(b => b.id === 't3')[0] || {};
const two = J('(function(){var s=JSON.parse(JSON.stringify(storyOf("s5_ship")));s.beats.filter(function(b){return b.id==="t4"})[0].choice={a:"t3a",b:"t3b"};var x=JSON.parse(JSON.stringify(storyOf("s5_ship")));x.beats.filter(function(b){return b.id==="t3"})[0].choice.b="nope";return{two:storyProblems([s]),miss:storyProblems([x])}})()');
ok('[choice] the one dilemma: t3 plans both branches (The cargo, The market) with the join line; t3a and t3b are never in the flow; two choices, or a missing branch, are the build\'s problems',
  t3.choice && t3.choice.a.id === 't3a' && t3.choice.b.id === 't3b' && t3.choice.a.pick === 'The cargo' && t3.choice.b.pick === 'The market' && /Both were real/.test(t3.choice.join) &&
  !ids(c).includes('t3a') && !ids(c).includes('t3b') && !ids(d).includes('t3a') && two.two.some(x => /2 choices/.test(x)) && two.miss.some(x => /branch/.test(x)), { t3, ids: ids(c), two });

// ---------- [cameo] ----------
const t2 = c.beats.filter(b => b.id === 't2')[0] || {}, rc = J('[storyCameoRecipe({who:"x",voice:"other",cast:"woman"}),storyCameoRecipe({who:"x",voice:"other",cast:"man"}),storyCameoRecipe({who:"x"})]');
ok('[cameo] the captain: his prop the captain\'s hat, as he might have said, a man\'s cameo voice (cameo_man); a woman\'s cast is cameo_woman; none without the other voice; at most one cameo',
  t2.cameo && t2.cameo.prop === 'captain_hat' && t2.cameo.quote === 'as_said' && t2.cameo.recipe === 'cameo_man' && JSON.stringify(rc) === '["cameo_woman","cameo_man",""]' && c.beats.filter(b => b.cameo).length === 1, { t2: t2.cameo, rc });

// ---------- [end] ----------
const fe = plan({ len: 'classic', aud: 'fun' }).end, ee = c.end, qe = q.end;
ok('[end] the callback: a find on the river (the palace\'s River part); Fun then tells it back, Expert not; kept at Quick',
  ee.kind === 'callback' && ee.find && ee.find.by === 'part' && ee.find.place === 'ribeira_palace' && /Find it again on the river/.test(ee.line) && ee.tell === '' && fe.kind === 'callback' && /Tell your grown-up/.test(fe.tell) && qe.kind === 'callback', { ee, fe, qe });

// ---------- [stack] ----------
const st = J('(function(){var a=routeStackPush([],{id:"a"},3);a=routeStackPush(a,{id:"b"},3);a=routeStackPush(a,{id:"a",v:2},3);var full=routeStackPush(routeStackPush(a,{id:"c"},3),{id:"d"},3);var t=routeStackTake(full,"c");return{a:a,full:full,take:t,find:routeStackFind(full,"d"),none:routeStackTake(full,"zz").rec}})()');
ok('[stack] a route once, the most recent last (a re-push moves it up); past the max the oldest leaves; take gives the record and the rest; find; a route not there takes nothing',
  st.a.map(x => x.id).join() === 'b,a' && st.a[1].v === 2 && st.full.map(x => x.id).join() === 'a,c,d' && st.take.rec.id === 'c' && st.take.rest.map(x => x.id).join() === 'a,d' && st.find.id === 'd' && st.none === null, st);

// ---------- [themes] ----------
const th = J('routeThemes(D.wall.pois,function(p){return p.ints||[]},function(c){return!!POINTS[c]},3)'), th2 = J('routeThemes(D.wall.pois,function(p){return p.ints||[]},function(c){return!!POINTS[c]},2).map(function(x){return x.topic})');
const rk = J('routeThemesRank([{topic:"a",stops:[1,2,3,4]},{topic:"b",stops:[1,2,3]},{topic:"c",stops:[1,2,3,4,5]}],["b"]).map(function(x){return x.topic})');
ok('[themes] architecture gathers 3 places with a card (one stop a card: the square\'s, the Torreão\'s, the palace\'s), so it is a route; faith (2) is not at 3, and is at 2; ranked: the visitor\'s interest first, then more stops',
  th.length === 1 && th[0].topic === 'architecture' && th[0].stops.map(s => s.card).sort().join() === 'painting,square,torreao' && th2.includes('faith') && rk.join() === 'b,c,a', { th, th2, rk });

// ---------- [problems] ----------
const pr = J('storyProblems()'), bad = J('(function(){var s=JSON.parse(JSON.stringify(storyOf("s5_ship")));s.beats[2].link="nowhere";return storyProblems([s])})()');
ok('[problems] the shipped stories (S5 included) have none; a link to no place is one', pr.length === 0 && J('storyList().map(function(s){return s.id})').includes('s5_ship') && bad.some(x => /link names no place/.test(x)), { pr, bad });

console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
