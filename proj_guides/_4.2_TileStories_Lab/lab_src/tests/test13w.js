// test13w (about 1 s, Node only): node tests/test13w.js -> PASS/FAIL per check. Rounds P10.7f and P10.7g (call 145 b, e, g; study _4.7 v1 §4.1-§4.4,
// §6.6, §6.8): the suggestions' graph and the medals' rules, run as the page runs them (vm: world/suggest-graph.js, world/suggest-plan.js, world/game-plan.js),
// on the study's fixtures (s47/graph.js: the Lab's seven places with their demo facets, its two own links) and on the Lab's real medals
// (screen/album.js D.wall.medals).
// [spec]    a value's specificity on 7 places: held by 2 -> 1.00, by 3 -> 0.68, by 4 -> 0.45, by 1 -> 0;
// [edges]   Expert: 21 pairs, 17 share a facet, 9 proposed at 0.40 or more; the five between places with a card at 0.98, 0.97, 0.94,
//           0.72, 0.55, each with its reason (story, story, people Filippo Terzi, function worship, the 1755 fate damaged) and tier;
//           Castle hill and the Arched gate not proposed (0.32, near);
// [hide]    the gate and the palace's years hidden: 0.98 -> 0.97, its reason stays the story; a hidden pair is struck through, never in
//           the top and never back when a fact changes;
// [top]     each place's Linked places (the top 3: the author's links first, then the proposals by strength) as §4.4's table, the rest
//           "more"; the strength's dots; Fun's confidences make the two churches' reason the domes;
// [medals]  medalsEarned over "a facet, a value and a count": the eleven medals' coverage on the Lab (§6.8: Connoisseur 5 of 5, Religious
//           1 of 2, Royal 1 of 2, Lost in 1755 2 of 2, Survivor of 1755 1 of 1, Still standing 2 of 2, Terzi's Lisbon 2 of 2, Manueline
//           eye 2 of 2, Architecture lover 3 of 4, Sharp eyes 5 finds, Explorer a route); the palace and the twin church give Lost in
//           1755, the gate Survivor of 1755.
// Round P10.7g (calls 145, 166; study _4.7 v1 §4.5, §4.9, §5 F1, §6.1, §6.7): the engine (world/suggest-plan.js) on the same fixtures:
// [rank]    the ranker's top 3 per place (§4.5: the anchor, the level's rank as a prior, MMR, offered at 0.40): the castle the palace (story)
//           and the domed church (1755), the gate the palace, the palace the twin church (the architect), the gate and the castle (MMR puts
//           the gate before the castle), the twin church the palace and the domed church, the domed church the twin church and the castle;
//           Fun's top 1: each church the other (the domes);
// [session] the visit's three steps (§4.5): a look at the castle, the palace heard, the twin church kept; step 3's domed church "worship,
//           from the Twin-tower church"; Fun's step 3 the gate (story); the memory halves every 10 minutes; the gates (§4.9);
// [pace]    the one pace (F1, §6.7): an ambient offer at 3:00 holds the ask until 7:00; two due at once, the ask first; at most three asks;
//           an ask or a look not before the 3rd minute; nothing during a Solemn scene or for 2 minutes after; two ignored double the gap;
//           silence (and Not now) keep the default;
// [gate]    the Lab's Arched gate carries the Economic Also (call 166 b): its edge with the palace reads 0.98 on the Lab's facets too.
// MUTATE=1 (or a list: spec, noisyor, threshold, top, hidden, medal, prior, mmr, memory, order, asks, silence, solemn): the specificity's
//   normalisation dropped (1/n); the strength a mean instead of the noisy-or; the proposal threshold at 0.30; the top's cut ignored; a
//   hidden pair still proposed; a medal's count ignored; the rank's prior dropped; MMR off (lambda 1); the visit's memory ignored; the
//   ambient offer before the ask; the asks never capped; silence taken as a yes; a Solemn scene not waited for. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['spec', 'noisyor', 'threshold', 'top', 'hidden', 'medal', 'prior', 'mmr', 'memory', 'order', 'asks', 'silence', 'solemn'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const mut = (k, s, a, b, why) => { if (!MUT.includes(k)) return s; if (s.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); console.log('MUTATION: ' + why); return s.split(a).join(b) };
const cx = { console, D: { wall: {} }, T(en, pt) { return { en, pt } } };
vm.createContext(cx);
const load = (f, m) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (m) s = m(s); vm.runInContext(s, cx, { filename: f }) };
load('world/suggest-graph.js', s => {
  s = mut('spec', s, 'Math.log(N/n[v])/Math.log(N/2)', '1/n[v]', 'the specificity\'s normalisation dropped (1/n)');
  s = mut('noisyor', s, 'var s=1-ms.reduce(function(q,x){return q*(1-x.e)},1)', 'var s=ms.length?ms.reduce(function(q,x){return q+x.e},0)/ms.length:0', 'the strength a mean, not the noisy-or');
  s = mut('threshold', s, 'propose:0.40', 'propose:0.30', 'the proposal threshold at 0.30');
  s = mut('top', s, 'return{top:all.slice(0,k)', 'return{top:all', 'the top\'s cut ignored');
  s = mut('hidden', s, 'prop=mine.filter(function(e){return!e.own&&!e.hidden&&', 'prop=mine.filter(function(e){return!e.own&&', 'a hidden pair still proposed');
  return s });
load('world/suggest-plan.js', s => {
  s = mut('prior', s, 'prior:0.1,', 'prior:0,', 'the rank\'s prior dropped');
  s = mut('mmr', s, 'm:0.6,lambda:0.7,', 'm:0.6,lambda:1,', 'MMR off (lambda 1)');
  s = mut('memory', s, 'var M=ctx.learn===false?', 'var M=true?', 'the visit\'s memory ignored');
  s = mut('silence', s, 'if(pick==null)return{set:false,outcome:"ignored"}', 'if(pick==null)pick=(ask.answers[0]||[])[0]', 'silence taken as a yes');
  return s;
});
/* the offer pace is the one unprompted manager's (round L2e: services/unprompted-plan.js) */
load('services/unprompted-plan.js', s => {
  s = mut('order', s, 'order:["ask","ambient","look"]', 'order:["ambient","ask","look"]', 'the ambient offer before the ask');
  s = mut('asks', s, 'if(kind==="ask"&&(+st.asks||0)>=P.asks_max)', 'if(false)', 'the asks never capped');
  s = mut('solemn', s, 'if(st.solemnEnd&&now-st.solemnEnd<P.solemn_min*60000)', 'if(false)', 'a Solemn scene not waited for');
  return s });
load('world/game-plan.js', s => mut('medal', s, 'return p.need>0&&p.have>=p.need', 'return p.need>0&&p.have>=1', 'a medal\'s count ignored'));
{ const t = fs.readFileSync(path.join(SRC, 'screen', 'album.js'), 'utf8'), m = /D\.wall\.medals=(\[[^]*?\}\]);\r?\n/.exec(t); vm.runInContext('D.wall.medals=' + m[1], cx); }
const J = o => JSON.parse(JSON.stringify(o)), f2 = v => Math.round(v * 100) / 100;

// ---------- the study's fixtures (s47/graph.js; the Lab's keys): seven places, their demo facets, their metres on the real 22.5 m wall ----------
const M = x => x / 640 * 22.5, sec = x => 'sec_' + (Math.min(3, Math.floor(x / 160)) + 1);
const PL = [
  ['hilltop_convent', 149, true, { category: ['category_2'], style: ['st_gothic'], era: ['er_medieval'], fn: ['fn_worship', 'fn_home'], interest: ['faith', 'daily'], motif: ['mo_people', 'mo_bells', 'mo_faith'] }],
  ['arcaded_house', 160, true, { category: ['category_4'], fn: ['fn_home'], interest: ['daily'] }],
  ['castle_hill', 252, false, { category: ['category_1', 'category_3'], people: ['pe_manuel'], style: ['st_medieval'], era: ['er_medieval'], fate: ['fate_damaged'], today: ['standing'], fn: ['fn_royal', 'fn_defence'], interest: ['politics', 'architecture'] }],
  ['arched_gate', 267, false, { category: ['category_6', 'category_5'], style: ['st_manueline'], era: ['er_manueline'], fate: ['fate_survived'], fn: ['fn_trade', 'fn_wayin'], interest: ['sea', 'daily'], motif: ['mo_ships'] }],
  ['ribeira_palace', 395, false, { category: ['category_1', 'category_5'], people: ['pe_manuel', 'pe_philip', 'pe_terzi'], style: ['st_manueline', 'st_mannerist'], era: ['er_manueline', 'er_philippine'], fate: ['fate_lost'], fn: ['fn_royal', 'fn_trade'], interest: ['politics', 'architecture', 'sea', 'quake', 'art'], motif: ['mo_faith', 'mo_river', 'mo_people', 'mo_ships'] }],
  ['twin_tower_church', 536, false, { category: ['category_2'], people: ['pe_terzi'], style: ['st_mannerist'], era: ['er_philippine'], fate: ['fate_lost'], fn: ['fn_worship'], interest: ['faith', 'quake', 'architecture'], motif: ['mo_river', 'mo_domes'] }],
  ['domed_church', 579, false, { category: ['category_2'], style: ['st_baroque'], era: ['er_baroque'], fate: ['fate_damaged'], today: ['standing'], fn: ['fn_worship'], interest: ['faith', 'architecture'], motif: ['mo_river', 'mo_domes'] }]];
const places = PL.map(([id, x, soon, vals]) => ({ id, m: M(x), soon, vals: Object.assign({ section: [sec(x)] }, vals) }));
const LINKS = [{ a: 'castle_hill', b: 'ribeira_palace', why: 'The court moved down from the castle to the river, around 1500.', state: 'own' },
  { a: 'arched_gate', b: 'ribeira_palace', why: 'The goods came up from the river, where the crown lived.', state: 'own' }];
const G = cx.graphOf(places, LINKS, 'expert'), edge = (g, a, b) => g.filter(e => e.a === a && e.b === b || e.a === b && e.b === a)[0];
const P = cx.SUGGEST_RULES.propose, prop = G.filter(e => e.s >= P).sort((x, y) => y.s - x.s);

// ---------- [spec] ----------
const S = J(cx.facetSpec(places));
ok('[spec] on 7 places a value held by 2 counts 1.00 (Filippo Terzi), by 3 0.68 (Religious), by 4 0.45 (Architecture), by one alone 0 (Baroque)',
  f2(S.people.pe_terzi) === 1 && f2(S.category.category_2) === 0.68 && f2(S.interest.architecture) === 0.45 && S.style.st_baroque === 0, { terzi: S.people.pe_terzi, rel: S.category.category_2, arch: S.interest.architecture, bar: S.style.st_baroque });

// ---------- [edges] ----------
ok('[edges] Expert: 17 of the 21 pairs share a facet, 9 are proposed at 0.40 or more', G.length === 17 && prop.length === 9, { pairs: G.length, proposed: prop.map(e => e.a + '-' + e.b + ' ' + f2(e.s)) });
const FIVE = [['arched_gate', 'ribeira_palace', 0.98, 'story', 'own'], ['castle_hill', 'ribeira_palace', 0.97, 'story', 'own'], ['ribeira_palace', 'twin_tower_church', 0.94, 'people', 'glance', 'pe_terzi'],
  ['twin_tower_church', 'domed_church', 0.72, 'fn', 'glance', 'fn_worship'], ['castle_hill', 'domed_church', 0.55, 'fate', 'skip', 'fate_damaged']];
const got5 = FIVE.map(([a, b]) => { const e = edge(G, a, b); return e ? [f2(e.s), e.why, e.tier, e.ms[0].v] : null });
ok('[edges] the five between places with a card: 0.98, 0.97, 0.94, 0.72, 0.55', FIVE.every((x, i) => got5[i] && got5[i][0] === x[2]), got5);
ok('[edges] ...their reasons and tiers: the two own links (story, the author\'s), Same architect Filippo Terzi (glance), worship (glance), damaged in 1755 (skip)',
  FIVE.every((x, i) => got5[i] && got5[i][1] === x[3] && got5[i][2] === x[4] && (!x[5] || got5[i][3] === x[5])), got5);
const SOON4 = [['hilltop_convent', 'arcaded_house', 0.59], ['hilltop_convent', 'twin_tower_church', 0.49], ['hilltop_convent', 'domed_church', 0.49], ['hilltop_convent', 'castle_hill', 0.40]];
ok('[edges] ...the other four touch the Coming soon convent (0.59, 0.49, 0.49, 0.40), marked soon', SOON4.every(([a, b, s]) => { const e = edge(G, a, b); return e && f2(e.s) === s && e.soon }), SOON4.map(([a, b]) => { const e = edge(G, a, b); return e && [f2(e.s), e.soon] }));
const cg = edge(G, 'castle_hill', 'arched_gate');
ok('[edges] Castle hill and the Arched gate, 0.5 m apart and sharing nothing else, are not proposed (0.32, near)', cg && f2(cg.s) === 0.32 && cg.why === 'near' && cg.s < P && cx.linkState(cg) === '', cg && [f2(cg.s), cg.why]);

// ---------- [hide] ----------
const GH = cx.graphOf(places, LINKS.concat([{ a: 'arched_gate', b: 'ribeira_palace', state: 'hidden', facet: 'era' }]), 'expert'), gp = edge(GH, 'arched_gate', 'ribeira_palace');
ok('[hide] the gate and the palace\'s years hidden: 0.98 -> 0.97, its reason stays the story, the era left out', gp && f2(edge(G, 'arched_gate', 'ribeira_palace').s) === 0.98 && f2(gp.s) === 0.97 && gp.why === 'story' && !gp.ms.some(m => m.f === 'era'), gp && [f2(gp.s), gp.why]);
const hideCD = LINKS.concat([{ a: 'castle_hill', b: 'domed_church', state: 'hidden' }]), GD = cx.graphOf(places, hideCD, 'expert'), tC = J(cx.topLinks('castle_hill', GD)), tC0 = J(cx.topLinks('castle_hill', G));
const ids = t => t.top.map(e => cx.linkOther(e, 'castle_hill'));
ok('[hide] the domed church hidden on the castle: struck through (in hidden, state hidden), out of the castle\'s top, the castle\'s top changes',
  tC.hidden.length === 1 && cx.linkOther(tC.hidden[0], 'castle_hill') === 'domed_church' && cx.linkState(tC.hidden[0]) === 'hidden' && ids(tC).indexOf('domed_church') < 0 && ids(tC).join() !== ids(tC0).join(), { before: ids(tC0), after: ids(tC), hidden: tC.hidden.length });
// a fact changes (the castle becomes Baroque, sharing a style with the domed church): the hidden pair still never comes back
const pl2 = J(places); pl2.find(p => p.id === 'castle_hill').vals.style = ['st_baroque'];
const G2 = cx.graphOf(pl2, hideCD, 'expert'), cd2 = edge(G2, 'castle_hill', 'domed_church');
ok('[hide] ...a fact changed later (the castle made Baroque too: the pair grows stronger), the hidden pair still never comes back', cd2 && cd2.s > edge(GD, 'castle_hill', 'domed_church').s && cd2.hidden && ids(J(cx.topLinks('castle_hill', G2))).indexOf('domed_church') < 0, cd2 && [f2(cd2.s), cd2.hidden]);

// ---------- [top] ----------
const TOP = { castle_hill: ['ribeira_palace', 'domed_church', 'hilltop_convent'], arched_gate: ['ribeira_palace'], ribeira_palace: ['arched_gate', 'castle_hill', 'twin_tower_church'],
  twin_tower_church: ['ribeira_palace', 'domed_church', 'hilltop_convent'], domed_church: ['twin_tower_church', 'castle_hill', 'hilltop_convent'] };
const tops = {}; Object.keys(TOP).forEach(id => { tops[id] = J(cx.topLinks(id, G)).top.map(e => cx.linkOther(e, id)) });
ok('[top] each place\'s Linked places, the author\'s links first then by strength, at most 3 (§4.4: the palace: the gate, the castle, the twin church)', Object.keys(TOP).every(id => tops[id].join() === TOP[id].join()), tops);
const tP = J(cx.topLinks('ribeira_palace', G)), tw = tP.top[2];
ok('[top] ...the palace\'s third row is to glance at (a glance-tier proposal), the first two the author\'s own; a confirm takes the mark away',
  cx.linkState(tP.top[0]) === 'own' && cx.linkState(tw) === 'glance' && cx.linkState(J(cx.topLinks('ribeira_palace', cx.graphOf(places, LINKS.concat([{ a: 'ribeira_palace', b: 'twin_tower_church', state: 'confirmed', facet: 'people' }]), 'expert'))).top[2]) === 'confirmed', [cx.linkState(tP.top[0]), cx.linkState(tw)]);
const tT = J(cx.topLinks('twin_tower_church', G, 1));
ok('[top] ...with k 1 the twin church keeps the palace and folds 2 more (its weaker proposals)', tT.top.length === 1 && tT.more.length === 2, { top: tT.top.length, more: tT.more.length });
ok('[top] the strength\'s quiet mark: 3 dots at 0.94, 2 at 0.72, 1 at 0.55, none under 0.40', cx.linkDots(0.94) === 3 && cx.linkDots(0.72) === 2 && cx.linkDots(0.55) === 1 && cx.linkDots(0.32) === 0, [0.94, 0.72, 0.55, 0.32].map(cx.linkDots));
const GF = cx.graphOf(places, LINKS, 'fun'), fc = edge(GF, 'twin_tower_church', 'domed_church'), fpt = edge(GF, 'ribeira_palace', 'twin_tower_church'), fcg = edge(GF, 'castle_hill', 'arched_gate');
ok('[top] Fun\'s confidences: the two churches climb on the domes (0.83), the palace and the twin church are linked by the river first (0.78), the castle and the gate join on near (0.53)',
  fc && f2(fc.s) === 0.83 && fc.why === 'motif' && fc.ms[0].v === 'mo_domes' && fpt && f2(fpt.s) === 0.78 && fpt.why === 'motif' && fpt.ms[0].v === 'mo_river' && fcg && f2(fcg.s) === 0.53 && fcg.why === 'near',
  [fc && [f2(fc.s), fc.why, fc.ms[0].v], fpt && [f2(fpt.s), fpt.why, fpt.ms[0].v], fcg && [f2(fcg.s), fcg.why]]);

// ---------- [medals] ----------
const MD = cx.D.wall.medals, md = id => MD.find(m => m.id === id), cov = id => { const m = md(id); return m.of === 'places' ? cx.medalNeed(m, places) + ' of ' + cx.medalAvail(m, places).length : m.of + ' ' + m.count };
const COV = { connoisseur: '5 of 5', religious: '1 of 2', royal: '1 of 2', lost1755: '2 of 2', survivor: '1 of 1', standing: '2 of 2', terzi: '2 of 2', manueline: '2 of 2', architecture: '3 of 4', sharp_eyes: 'finds 5', explorer: 'routes 1' };
ok('[medals] the eleven medals and their coverage on the Lab (§6.8)', MD.length === 11 && Object.keys(COV).every(id => md(id) && cov(id) === COV[id]), Object.keys(COV).map(id => id + ': ' + (md(id) ? cov(id) : 'missing')));
const earn = (pl, fi, ro) => J(cx.medalsEarned(MD, { places: pl, finds: fi || [], routes: ro || [] }, places)).sort().join();
ok('[medals] the palace alone gives Royal Power only; the palace and the twin church give Lost in 1755 (and Religious Lisbon)', earn(['ribeira_palace']) === 'royal' && earn(['ribeira_palace', 'twin_tower_church']) === 'lost1755,religious,royal,terzi', [earn(['ribeira_palace']), earn(['ribeira_palace', 'twin_tower_church'])]);
ok('[medals] the gate gives Survivor of 1755; a Coming soon place counts for nothing; 4 finds are not Sharp eyes, 5 are; Explorer once a route is done',
  earn(['arched_gate']) === 'survivor' && earn(['hilltop_convent']) === '' && earn([], ['a', 'b', 'c', 'd']) === '' && earn([], ['a', 'b', 'c', 'd', 'e']) === 'sharp_eyes' && earn([], [], ['wall_tour']) === 'explorer',
  [earn(['arched_gate']), earn(['hilltop_convent']), earn([], ['a', 'b', 'c', 'd'])]);
ok('[medals] Connoisseur needs every place with a card (5); Architecture lover 3 of its 4', earn(['castle_hill', 'arched_gate', 'ribeira_palace', 'twin_tower_church']).indexOf('connoisseur') < 0 &&
  earn(['castle_hill', 'arched_gate', 'ribeira_palace', 'twin_tower_church', 'domed_church']).indexOf('connoisseur') >= 0 && earn(['castle_hill', 'ribeira_palace']).indexOf('architecture') < 0 && earn(['castle_hill', 'ribeira_palace', 'domed_church']).indexOf('architecture') >= 0,
  earn(['castle_hill', 'ribeira_palace', 'domed_church']));

// ---------- [rank] (round P10.7g: the engine on the graph, §4.5) ----------
const RANK = { hilltop_convent: 3, arcaded_house: 3, castle_hill: 2, arched_gate: 3, ribeira_palace: 1, twin_tower_church: 1, domed_church: 2 };
const pool = places.map(p => ({ id: p.id, rank: RANK[p.id], soon: p.soon, motifs: p.vals.motif || [] }));
const rk = (g, a, o) => J(cx.suggestRank(a, o && o.mem || null, pool, Object.assign({ graph: g, aud: 'expert', k: 3, now: 0 }, o || {})));
const show = l => l.map(x => x.id + ' ' + f2(x.score) + ' ' + x.why.f + (x.why.from ? ' from ' + x.why.from : ''));
const TOP3 = { castle_hill: [['ribeira_palace', 1.07, 'story'], ['domed_church', 0.62, 'fate']], arched_gate: [['ribeira_palace', 1.08, 'story']],
  ribeira_palace: [['twin_tower_church', 1.04, 'people'], ['arched_gate', 1.01, 'story'], ['castle_hill', 1.04, 'story']],
  twin_tower_church: [['ribeira_palace', 1.04, 'people'], ['domed_church', 0.78, 'fn']], domed_church: [['twin_tower_church', 0.82, 'fn'], ['castle_hill', 0.62, 'fate']] };
const got3 = {}; Object.keys(TOP3).forEach(a => { got3[a] = rk(G, a) });
ok('[rank] the top 3 per place (Expert, nothing seen), offered at 0.40 or more, each with its score and reason (§4.5)', Object.keys(TOP3).every(a => got3[a].length === TOP3[a].length && TOP3[a].every((x, i) => got3[a][i].id === x[0] && f2(got3[a][i].score) === x[1] && got3[a][i].why.f === x[2])),
  Object.keys(got3).map(a => a + ': ' + show(got3[a]).join(' | ')));
const all = rk(G, 'castle_hill', { all: true });
ok('[rank] ...under the threshold nothing is offered: the castle\'s third (the gate, 0.36, near) is left out unless all are asked for', all.length === 3 && all[2].id === 'arched_gate' && f2(all[2].score) === 0.36 && all[2].why.f === 'near', show(all));
const fun1 = ['twin_tower_church', 'domed_church'].map(a => J(cx.suggestRank(a, null, pool, { graph: GF, aud: 'fun', k: 1, now: 0 }))[0]);
ok('[rank] Fun\'s top 1 (its confidences, offered at 0.45): each church the other, on the domes (0.90, 0.93)', fun1[0].id === 'domed_church' && fun1[1].id === 'twin_tower_church' && fun1.every(x => x.why.f === 'motif' && x.why.v === 'mo_domes') && f2(fun1[0].score) === 0.9 && f2(fun1[1].score) === 0.93, fun1.map(x => [x.id, f2(x.score), x.why.f]));

// ---------- [session] the visit's memory (§4.5's three steps, §4.8) ----------
let mem = cx.memoryAdd(null, { id: 'castle_hill', kind: 'look', w: 1, t: 0 });
const s1 = rk(G, 'castle_hill', { mem, all: true });
mem = cx.memoryAdd(mem, { id: 'ribeira_palace', kind: 'heard', w: 2, t: 0 });
const s2 = rk(G, 'ribeira_palace', { mem, all: true, gate: { done: ['castle_hill'] } });
mem = cx.memoryAdd(mem, { id: 'twin_tower_church', kind: 'kept', w: 3, t: 0 });
const s3 = rk(G, 'ribeira_palace', { mem, all: true, gate: { done: ['castle_hill'], kept: ['twin_tower_church'] } });
const ids3 = l => l.map(x => x.id + ':' + x.why.f + (x.why.from ? '<' + x.why.from : '')).join(' ');
ok('[session] step 1, a look at the castle: the palace (story), the domed church (1755), the gate (near)', ids3(s1) === 'ribeira_palace:story domed_church:fate arched_gate:near', ids3(s1));
ok('[session] step 2, the palace heard (the castle done): the twin church (the architect), the gate (story), the domed church (motifs)', ids3(s2) === 'twin_tower_church:people arched_gate:story domed_church:motif', ids3(s2));
ok('[session] step 3, the twin church kept (never suggested): the gate (story), the domed church "worship, from the Twin-tower church"', ids3(s3).indexOf('arched_gate:story domed_church:fn<twin_tower_church') === 0 && s3.every(x => x.id !== 'twin_tower_church'), ids3(s3));
const f3 = J(cx.suggestRank('ribeira_palace', mem, pool, { graph: GF, aud: 'fun', k: 1, now: 0, gate: { done: ['castle_hill'], kept: ['twin_tower_church'] } }));
ok('[session] Fun learns too (call 145 f): its step 3 is the gate (story), one suggestion', f3.length === 1 && f3[0].id === 'arched_gate' && f3[0].why.f === 'story', f3);
const half = J(cx.memoryAt(mem, 10 * 60000)), quart = J(cx.memoryAt(mem, 20 * 60000));
ok('[session] the memory halves every 10 minutes (the palace heard: 2 -> 1 -> 0.5)', f2(half.places.ribeira_palace) === 1 && f2(quart.places.ribeira_palace) === 0.5, [half.places, quart.places]);
const gt = (c, g, now) => cx.suggestGate(c, g, now || 0);
ok('[session] the gates (§4.9): the anchor, Coming soon, done, a stop ahead, kept, Never, hidden, dismissed, Not now for 10 min, offered in the last 10 min, more than 10 m away (not at the end)',
  gt({ id: 'a' }, { anchor: 'a' }) === 'anchor' && gt({ id: 'a', soon: true }, {}) === 'soon' && gt({ id: 'a' }, { done: ['a'] }) === 'done' && gt({ id: 'a' }, { ahead: ['a'] }) === 'ahead' && gt({ id: 'a' }, { kept: ['a'] }) === 'kept' &&
  gt({ id: 'a' }, { never: ['a'] }) === 'never' && gt({ id: 'a' }, { edge: { hidden: true } }) === 'hidden' && gt({ id: 'a' }, { dismissed: ['a'] }) === 'dismissed' && gt({ id: 'a' }, { notNow: { a: 5 } }, 1) === 'not now' && gt({ id: 'a' }, { notNow: { a: 5 } }, 6) === '' &&
  gt({ id: 'a' }, { offered: { a: 0 } }, 9 * 60000) === 'offered' && gt({ id: 'a' }, { offered: { a: 0 } }, 11 * 60000) === '' && gt({ id: 'a' }, { far: { a: 12 } }) === 'far' && gt({ id: 'a' }, { far: { a: 12 }, farOk: true }) === '', 'a gate failed');
const nk = rk(G, 'castle_hill', { notKind: { story: true } });
ok('[session] Not this kind (A3): the castle\'s story reason x0.3 for the visit, the palace falls from the top', nk.length && nk[0].id === 'domed_church', show(nk));

// ---------- [pace] the one pace of every unprompted offer (F1, §6.7) ----------
const MIN = 60000, pace = (st, t, k) => J(cx.offerPace(st, t * MIN, k));
let st = { often: 'sometimes', t0: 0 };
st = J(cx.paceAfter(st, 'ambient', 'shown', 3 * MIN));
const a4 = pace(st, 4, 'ask'), a7 = pace(st, 7, 'ask');
ok('[pace] an ambient offer at 3:00: the interests ask waits until 7:00 (one every 4 min)', !a4.ok && a4.why === 'the gap' && a4.at === 7 * MIN && a7.ok, [a4, a7]);
ok('[pace] two due at once: the ask first, then the ambient offer, then a look', cx.offerFirst(['look', 'ambient', 'ask']) === 'ask' && cx.offerFirst(['look', 'ambient']) === 'ambient', cx.offerFirst(['look', 'ambient', 'ask']));
let s3a = { often: 'sometimes', t0: 0 }; [3, 8, 13].forEach(t => { s3a = J(cx.paceAfter(s3a, 'ask', 'shown', t * MIN)) });
ok('[pace] at most three asks a visit (a look may still come)', !pace(s3a, 30, 'ask').ok && pace(s3a, 30, 'ask').why === 'three asks' && pace(s3a, 30, 'look').ok, [pace(s3a, 30, 'ask'), pace(s3a, 30, 'look')]);
ok('[pace] an ask or a look not before the visit\'s 3rd minute; the ambient offer (the visitor\'s own lingering) at once', !pace({ t0: 0 }, 2, 'ask').ok && !pace({ t0: 0 }, 2, 'look').ok && pace({ t0: 0 }, 0.5, 'ambient').ok && pace({ t0: 0 }, 3, 'ask').ok, [pace({ t0: 0 }, 2, 'ask'), pace({ t0: 0 }, 0.5, 'ambient')]);
const sol = { t0: 0, solemn: true }, solE = { t0: 0, solemnEnd: 10 * MIN };
ok('[pace] nothing during a Solemn scene (the earthquake) or for 2 minutes after it', !pace(sol, 10, 'ask').ok && !pace(sol, 10, 'ambient').ok && !pace(solE, 11, 'ask').ok && !pace(solE, 11, 'ambient').ok && pace(solE, 12, 'ask').ok, [pace(sol, 10, 'ask'), pace(solE, 11, 'ask'), pace(solE, 12, 'ask')]);
let ig = { t0: 0 }; ig = J(cx.paceAfter(ig, 'look', 'shown', 5 * MIN)); ig = J(cx.paceAfter(ig, 'look', 'ignored', 5 * MIN)); ig = J(cx.paceAfter(ig, 'look', 'ignored', 5 * MIN));
ok('[pace] two ignored in a row double the gap (8 min); Rarely is every 8 min; Off never', !pace(ig, 12, 'look').ok && pace(ig, 13, 'look').ok && !pace({ t0: 0, often: 'rarely', last: 5 * MIN }, 12, 'look').ok && !pace({ t0: 0, often: 'off' }, 30, 'ask').ok, [pace(ig, 12, 'look'), pace(ig, 13, 'look')]);
const ASK = { answers: [['stops', 'ask_yes'], ['off', 'ask_no']] }, sil = J(cx.askOutcome(ASK, null)), nn = J(cx.askOutcome(ASK, 'notnow')), yes = J(cx.askOutcome(ASK, 'stops'));
ok('[pace] silence keeps the default (nothing set, counted as ignored); Not now sets nothing; an answer sets its value', sil.set === false && sil.outcome === 'ignored' && nn.set === false && nn.outcome === 'notnow' && yes.set === true && yes.value === 'stops', [sil, nn, yes]);

// ---------- [gate] the Lab's Arched gate (call 166 b) ----------
{ const t = fs.readFileSync(path.join(SRC, 'world', 'places.js'), 'utf8'), g = /\{id:"arched_gate",[^\n]*\n[^\n]*/.exec(t);
  ok('[gate] the Lab\'s Arched gate is Infrastructure with the Economic Also (its edge with the palace 0.98, as the fixture\'s)', !!g && /category:"category_6",also:\["category_5"\]/.test(g[0]) && f2(edge(G, 'arched_gate', 'ribeira_palace').s) === 0.98, g && g[0].slice(0, 200)); }

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
