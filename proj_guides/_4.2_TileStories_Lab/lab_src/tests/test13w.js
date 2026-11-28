// test13w (about 1 s, Node only): node tests/test13w.js -> PASS/FAIL per check. Round P10.7f (call 145 b, e, g; study _4.7 v1 §4.1-§4.4,
// §6.6, §6.8): the suggestions' graph and the medals' rules, run as the page runs them (vm: world/suggest-graph.js, world/game-plan.js),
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
// MUTATE=1 (or a list: spec, noisyor, threshold, top, hidden, medal): the specificity's normalisation dropped (1/n); the strength a mean
//   instead of the noisy-or; the proposal threshold at 0.30; the top's cut ignored; a hidden pair still proposed; a medal's count ignored.
//   Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['spec', 'noisyor', 'threshold', 'top', 'hidden', 'medal'] : process.env.MUTATE.split(',')) : [];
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

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
