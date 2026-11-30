// test13o (about 2 s, Node only): node tests/test13o.js -> PASS/FAIL per check. Round P10.7t (calls 143, 145, 147; study _4.6.1 v1.1 §5,
// §6.2-§6.4, V3, V8, _4.7 §6.6): the visit's time on the developer's numbers. The pure rules run as the page runs them (vm: world/places.js
// levelRank and interestRollup, world/route-plan.js's fill, core/scope.js's M3 rule and its table); the fixtures are the study's (§5): the
// Lab's four tours' step lines and the Azure Ryan set's word times, frozen in tests/fixtures/visit-time-ryan.json (the one estimator's rule: the last word's
// end + 0.7 s, else 170 words a minute), the frame's lines and 12 s a link on the Lab's wall.
// [m3]       M3 "wow first" on the Lab's data (the tours' items read from core/content.js and guide/tour.js): the study's §5.3 table, the
//            heart, the opening words, a game's answer and the guard; Tell me more 7 for pictures, 8 for words;
// [ref]      the wall tour on the Lab's wall: the minimum 2.0, Quick 4.8, Normal 6.2, Deep 7.2 min (Ryan);
// [list]     My list (the palace, the Twin-tower church, the Domed church; the real length's walks): 1.2 / 3.7 / 4.8 / 5.8;
// [notch]    27 notches, Quick at 10, Normal at 20, Deep at 26; the nearest notch (a tie: the shorter); below the minimum: the minimum;
// [order]    the authors' order kept: a place plays its kept blocks in its own order at every notch;
// [bar]      Normal without the Domed church (the place bar): 5.1 min;
// [real]     the 20-place example (§5.7): the 12 places to come 13.7 / 57.7 / 76.6 / 90.0 min, and "only 30 more minutes" 30.1 min
//            (routeRefill from place 9); the hubs keep their wow blocks, the others their heart;
// [rank]     a place's rank is its level's Priority (levelRank): swapping two levels' Priority changes the fill's place order and the
//            finder's tie-break; reordering the level table's rows changes nothing; a place with no level ranks last;
// [interest] the interest bonus fires: the visitor's interests against the place's interests (the roll-up of its blocks', by seconds),
//            never its categories;
// [over]     past the target: the minutes past, once a place (information only).
// Fixture adjusted where M3's content changed (call 145 c): none of the study's numbers. The three Deep blocks added to the stand-in cards
// (t_deep, q_deep, v_deep) are new content, not in the study's lines: [m3] checks they are Deep only (9); the browser test times them.
// The blocks added to the stand-in cards since the study (the square's Story block, round Stories S1; the Practical Info rows of Go see
// it, round 80 → 100 % · The map) are new content too: the stand-ins are read as the study's blocks plus the Deep ones, each card up to
// the next card's key (80 → 100 % · The map, part 3: a card's own blocks, never the next card's).
// MUTATE=1 (or a list: m3, fill, notch, order, rank, interest, scene, refill): the heart not picked; the place's rank ignored; the notch
// rounded down; the kept blocks in the fill's order; the level's row position as its rank; interests compared with the categories; every
// scene at Quick's length; the refill over every place. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['m3', 'fill', 'notch', 'order', 'rank', 'interest', 'scene', 'refill'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, ph: null, ed: null, ui: {}, LAB: {} }; vm.createContext(cx);
const mut = (k, s, a, b, why) => { if (!MUT.includes(k)) return s; if (s.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); console.log('MUTATION: ' + why); return s.split(a).join(b) };
const load = (f, m) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (m) s = m(s); vm.runInContext(s, cx, { filename: f }) };
load('core/state.js');
load('world/places.js', s => mut('rank', s, 'return+l.priority>0?Math.round(+l.priority):k', 'return k', 'the level\'s row position as its rank'));
load('world/route-plan.js', s => {
  s = mut('fill', s, '||(+v(x).rank||99)-(+v(y).rank||99)', '', 'the place\'s rank ignored');
  s = mut('notch', s, 'if(Math.abs(ns[k]-secs)<Math.abs(ns[best]-secs)-1e-9)best=k', 'if(ns[k]<=secs)best=k', 'the notch rounded down');
  s = mut('order', s, 'if(u.of)more.push(u.of);else keep.push(u.id)});', 'if(u.of)more.push(u.of);else keep.push(u.id)});keep.reverse();', 'the kept blocks out of the author\'s order');
  s = mut('scene', s, 'u.scene[tell.level]||u.scene.classic', 'u.scene.quick', 'every scene at Quick\'s length');
  s = mut('refill', s, 'var rest=stops.slice(from);', 'var rest=stops.slice(0);from=0;', 'the refill over every place');
  return s });
// the M3 rule and its table, as core/scope.js holds them (the rest of scope.js needs the page)
const SC = fs.readFileSync(path.join(SRC, 'core/scope.js'), 'utf8'), grab = (a, b) => { const i = SC.indexOf(a), j = SC.indexOf(b, i); if (i < 0 || j < 0) throw new Error('scope.js: no ' + a); return SC.slice(i, j) };
let m3src = grab('var IMP_M3=', '/* a card block\'s or story row\'s class') + grab('function impClassOf(it)', '/* one place\'s items for scopeImpM3');
m3src = mut('m3', m3src, 'if(fresh!==false){heart=', 'if(false){heart=', 'the heart not picked');
vm.runInContext(m3src, cx);
const run = s => vm.runInContext(s, cx);

// ---------- the Lab's tours as items (the content's own data) ----------
const CT = fs.readFileSync(path.join(SRC, 'core/content.js'), 'utf8'), TR = fs.readFileSync(path.join(SRC, 'guide/tour.js'), 'utf8');
const cardOf = key => { const i = CT.indexOf('\n ' + key + ':{'), nx = CT.slice(i + 3).search(/\n \w+:\{/), end = CT.indexOf('function pointOpen', i), seg = CT.slice(i, nx >= 0 ? Math.min(end, i + 3 + nx) : end);
  const out = []; const re = /pointBlock\("(\w+)","(\w+)"/g; let m; while ((m = re.exec(seg))) { const rest = seg.slice(m.index, seg.indexOf('pointBlock(', m.index + 5) > 0 ? seg.indexOf('pointBlock(', m.index + 5) : seg.length);
    out.push({ id: m[1], kind: m[2], tags: /tags:\{len:"deep"\}/.test(rest) ? { len: 'deep' } : undefined, ans: (rest.match(/\{ans:"(\w+)"\}/) || [])[1] }) } return out };
const STAND = { arched_gate: cardOf('river'), twin_tower_church: cardOf('square'), domed_church: cardOf('torreao') };
const STUDY = { arched_gate: /^v_(text|facts|time|gal|quiz|deep)$/, twin_tower_church: /^q_(facts|text|gal|time|quiz|deep)$/, domed_church: /^t_(facts|text|time|gal|quiz|deep)$/ };
Object.keys(STAND).forEach(k => { STAND[k] = STAND[k].filter(b => STUDY[k].test(b.id)) });
const itemsOf = blocks => blocks.map(b => ({ id: b.id, cls: run('impClassOf')(b), moves: b.kind === 'model_3d', len: b.tags && b.tags.len || '', ans: b.ans || '', head: false }));
// the palace's written tour: each step's class from itself and the item it shows (g4's and g7's wall moments, g9 a quiz, g2 / g6 requests)
const steps = [...TR.matchAll(/\{id:"(g\d+x?)",view:"(\w+)",ref:"([^"]*)",act:"(\w+)"([^\n]*)/g)].map(m => ({ id: m[1], ref: m[3], act: m[4], rest: m[5] }));
const ROWCLS = { 'r:r1': 'V', 'r:r2': 'T', 'r:r5': 'T', 'r:r6': 'W', 'r:r9': 'T', 'b:b_facts': 'T', 'b:b_fun': 'W', 'b:b_gal': 'V', 'b:b_quiz': 'G' };
const palItems = steps.filter(s => !/^(teaser|end)$/.test(s.act)).map(s => { const ow = /onWall:"(?!none)/.test(s.rest), kind = (s.rest.match(/kind:"(\w+)"/) || [])[1], it = ROWCLS[s.ref] || 'T';
  const cls = ow ? 'W' : kind === 'quiz' ? 'G' : kind === 'request' ? (it === 'W' ? 'W' : 'G') : s.act === 'open' ? 'T' : it;
  return { id: s.id, cls, moves: ow, len: (s.rest.match(/tags:\{len:"(\w+)"\}/) || [])[1] || '', ans: (s.rest.match(/ans:"(\w+)"/) || [])[1] || '', head: false } });
const M3 = { ribeira_palace: run('scopeImpM3')(palItems, true) };
Object.keys(STAND).forEach(k => { M3[k] = run('scopeImpM3')(itemsOf(STAND[k]), true) });
const moreImp = cls => run('IMP_M3').more[cls === 'V' ? 'V' : 'T'];

// ---------- [m3] the study's §5.3 table ----------
const TABLE = { ribeira_palace: { g1: 3, g2: 2, g3: 5, g4: 1, g5: 6, g6: 2, g7: 2, g7x: 9, g8: 5, g9: 2 },
  arched_gate: { v_text: 1, v_facts: 5, v_time: 4, v_gal: 4, v_quiz: 2 }, twin_tower_church: { q_facts: 1, q_text: 3, q_gal: 4, q_time: 4, q_quiz: 3 },
  domed_church: { t_facts: 1, t_text: 3, t_time: 4, t_gal: 4, t_quiz: 3 } };
const diff = []; Object.keys(TABLE).forEach(p => Object.keys(TABLE[p]).forEach(id => { const got = (M3[p][id] || {}).imp; if (got !== TABLE[p][id]) diff.push(p + '.' + id + ' ' + got + '!=' + TABLE[p][id]) }));
ok('[m3] M3 on the Lab\'s data gives the study\'s table: the hearts (the ships on the wall, each card\'s first block), the wow blocks and games 2, the opening words and the quizzes\' answers 3, the pictures 4, the words 5, From Classic 4-6, Deep only 7-9', diff.length === 0, diff);
ok('[m3] the guard: a quiz never more important than its answer (the Twin-tower church\'s and the Domed church\'s quizzes 3, after their texts at 3; the gate\'s 2 after its heart)',
  M3.twin_tower_church.q_quiz.imp >= M3.twin_tower_church.q_text.imp && M3.domed_church.t_quiz.imp === 3 && M3.arched_gate.v_quiz.imp === 2);
ok('[m3] Tell me more: 7 after a picture (the galleries), 8 after words (the Torreão\'s text, the earthquake\'s more); the new Deep blocks Deep only (9)',
  moreImp(run('impClassOf')({ kind: 'gallery' })) === 7 && moreImp(run('impClassOf')({ kind: 'inline' })) === 8 && M3.domed_church.t_deep.imp === 9 && M3.twin_tower_church.q_deep.imp === 9 && M3.arched_gate.v_deep.imp === 9);

// ---------- the study's arithmetic inputs (voicebench) ----------
// the study's inputs frozen (tests/fixtures/visit-time-ryan.json: voicebench/script.json and the Ryan set as committed at c19591e, the
// study _4.6.1 §5's own data, scratchpad s461/base.js), so a re-render of the voice sets never moves the planner's fixtures
const FX = require(path.join(__dirname, 'fixtures', 'visit-time-ryan.json'));
const norm = t => String(t || '').replace(/\s+/g, ' ').trim();
const secs = t => { if (!t) return 0; const e = FX.ends[norm(t)]; if (e != null) return e + 0.7; return Math.max(1, (String(t).match(/\S+/g) || []).length) * 60 / 170 + 0.7 };
const line = w => { if (!(w in FX.lines)) throw new Error('fixture: no line ' + w); return FX.lines[w] };
const W = 'The written tour of The Ribeira Palace', TT = n => 'The tour of ' + n + ' (from its card)';
const TOUR = { ribeira_palace: { steps: ['g1', 'g2', 'g3', 'g4', 'g5', 'g6', 'g7', 'g7x', 'g8', 'g9'].map((id, i) => ({ id, w: W + ' · step ' + (i + 2) })),
    ask: { g2: 1, g6: 1, g9: 1 }, after: { g2: W + " · step 3 · the flipped card's back (the card's words)", g6: W + ' · step 7 · after the gesture', g9: W + ' · step 11 · after the gesture' },
    more: { g7: W + ' · step 8 · Tell me more' }, scene: { g7: { quick: 20, classic: 40, deep: 60 } }, moreCls: { g7: 'T' } },
  arched_gate: { card: 'The Tagus and its ships', ids: ['v_text', 'v_facts', 'v_time', 'v_gal', 'v_quiz'], more: { v_gal: 5 } },
  twin_tower_church: { card: 'Terreiro do Paço', ids: ['q_facts', 'q_text', 'q_gal', 'q_time', 'q_quiz'], more: { q_gal: 4 } },
  domed_church: { card: 'The Torreão', ids: ['t_facts', 't_text', 't_time', 't_gal', 't_quiz'], more: { t_text: 3, t_gal: 5 } } };
const CLS = { v_gal: 'V', q_gal: 'V', t_gal: 'V', t_text: 'T' };
// a stop's told steps, the way world/wall-route.js rtInfos gives them (routeUnits' shape); k scales each block's time (the real-wall estimate)
function stepsOf(place, k) { k = k || 1; const t = TOUR[place];
  if (place === 'ribeira_palace') return t.steps.map(s => ({ id: s.id, act: '', imp: M3[place][s.id].imp, secs: (secs(line(s.w)) + (k !== 1 && t.ask[s.id] ? 8 : 0)) * k, ask: k === 1 && !!t.ask[s.id], after: (t.after[s.id] ? secs(line(t.after[s.id])) : 0) * k,
    scene: t.scene[s.id] || null, more: t.more[s.id] ? { imp: moreImp(t.moreCls[s.id]), secs: secs(line(t.more[s.id])) * k } : null }));
  // the real-wall estimate scales each block's whole time, its answer's 8 s included (the study's s461/fill.js): folded into its seconds
  return t.ids.map((id, i) => ({ id, act: '', imp: M3[place][id].imp, secs: (secs(line(TT(t.card) + ' · step ' + (i + 2))) + (k !== 1 && /_quiz$/.test(id) ? 8 : 0)) * k, ask: k === 1 && /_quiz$/.test(id), after: 0, scene: null,
    more: t.more[id] ? { imp: moreImp(CLS[id]), secs: secs(line(TT(t.card) + ' · step ' + t.more[id] + ' · Tell me more')) * k } : null })) }
// the frame: the route's start (the first stop's entry), each arrival, each link and the end; walks 12 s a link (the Lab's wall) or the metres
const ENT = { first: 'Routes · A tour of the wall · the start (Classic, Expert)', ribeira_palace: 'Routes · A tour of the wall · the arrival at The Ribeira Palace (Expert)',
  twin_tower_church: 'Routes · A tour of the wall · the arrival at Twin-tower church (Expert)', domed_church: 'Routes · A tour of the wall · the arrival at Domed church (Expert)' };
const LINK = { 'arched_gate>ribeira_palace': 'Routes · A tour of the wall · the link to The Ribeira Palace (Expert)', 'ribeira_palace>twin_tower_church': 'Routes · A tour of the wall · the link to Twin-tower church (Expert)' };
const exitLine = (a, b) => { if (!b) return line('Routes · A tour of the wall · the end (Expert)'); if (a === 'twin_tower_church' && b === 'domed_church') return line('Routes · A tour of the wall · the link to Domed church (Expert) #2'); return LINK[a + '>' + b] ? line(LINK[a + '>' + b]) : null };
const M = { arched_gate: 267 / 640 * 22.5, ribeira_palace: 395 / 640 * 22.5, twin_tower_church: 536 / 640 * 22.5, domed_church: 579 / 640 * 22.5 };
const RANK = { ribeira_palace: 1, twin_tower_church: 1, domed_church: 2, arched_gate: 3 };
function plan(order, want, walk) { const stops = order.map(p => ({ place: p, card: p })), vals = {}; order.forEach(p => { vals[p] = { rank: RANK[p], value: 0 } });
  return cx.routePlan(stops, want, { steps: st => stepsOf(st.place), vals, entry: i => secs(line(i === 0 ? ENT.first : ENT[order[i]])), link: i => secs(exitLine(order[i], order[i + 1])),
    walk: i => i < order.length - 1 ? (walk === 'real' ? Math.abs(M[order[i + 1]] - M[order[i]]) / 0.5 : null) : 0 }) }
const mn = s => +(s / 60).toFixed(1), LAB = ['arched_gate', 'ribeira_palace', 'twin_tower_church', 'domed_church'];

// ---------- [ref] [notch] ----------
const P0 = plan(LAB, { level: 'classic' }), L0 = P0.levels;
ok('[ref] the wall tour on the Lab\'s wall (12 s a link, Ryan): the minimum 2.0, Quick 4.8, Normal 6.2, Deep 7.2 min', mn(L0.min) === 2.0 && mn(L0.quick) === 4.8 && mn(L0.classic) === 6.2 && mn(L0.deep) === 7.2, [mn(L0.min), mn(L0.quick), mn(L0.classic), mn(L0.deep)]);
ok('[notch] 27 notches, one block each: Quick at 10, Normal at 20, Deep at 26', L0.n === 27 && L0.notch.quick === 10 && L0.notch.classic === 20 && L0.notch.deep === 26, [L0.n, L0.notch]);
const ns = cx.routeNotches(P0.order, P0.frame), nAt = t => cx.routeNotchFor(P0.order, t, P0.frame);
ok('[notch] the nearest notch: 4.75 min is Quick\'s (4.84, nearer than 4.57); a tie between two notches takes the shorter; 1 min (below the minimum) is the minimum, said as under',
  nAt(4.75 * 60).k === 10 && nAt((ns[9] + ns[10]) / 2).k === 9 && nAt(60).k === 0 && nAt(60).under === true, [nAt(4.75 * 60), nAt((ns[9] + ns[10]) / 2).k, nAt(60)]);
ok('[notch] every step one block, the time never going down; one block less from Quick (4.6: the Domed church\'s quiz out), one more (4.9: the Twin-tower church\'s gallery)',
  ns.every((t, i) => !i || t > ns[i - 1]) && mn(ns[9]) === 4.6 && mn(ns[11]) === 4.9 && P0.order[cx.routeMinCount(P0.order) + 9].id === 't_quiz' && P0.order[cx.routeMinCount(P0.order) + 10].id === 'q_gal',
  [mn(ns[9]), mn(ns[11]), P0.order[cx.routeMinCount(P0.order) + 9].id]);
ok('[notch] the scene grows with the level the notch sits in: 20 s below Normal, 40 s once every 6 is in (Normal 6.2 against the notch under it 5.7), 60 s at Deep',
  mn(ns[19]) === 5.7 && mn(ns[20]) === 6.2 && mn(ns[25]) === 6.8 && mn(ns[26]) === 7.2, [mn(ns[19]), mn(ns[20]), mn(ns[25]), mn(ns[26])]);

// ---------- [order] ----------
const PQ = plan(LAB, { notch: 7 }), pal = PQ.stops[1].keep, idx = id => TOUR.ribeira_palace.steps.findIndex(s => s.id === id);
const inOrder = PQ.stops.every(st => st.keep.every((id, i) => !i || (st.place === 'ribeira_palace' ? idx(id) > idx(st.keep[i - 1]) : TOUR[st.place].ids.indexOf(id) > TOUR[st.place].ids.indexOf(st.keep[i - 1]))));
ok('[order] the authors\' order kept: at notch 7 the palace plays g1, g2, g4, g6, g7, g9 in its own order (importance only selects), every stop the same', inOrder && pal.join() === 'g1,g2,g4,g6,g7,g9', pal);
ok('[order] at Quick each stop keeps its references\' blocks (the study\'s §5.4): the gate s2 + its quiz, the palace g1 g2 g4 g6 g7 g9, the churches their facts, text and quiz',
  plan(LAB, { level: 'quick' }).stops.map(s => s.keep.join(' ')).join(' | ') === 'v_text v_quiz | g1 g2 g4 g6 g7 g9 | q_facts q_text q_quiz | t_facts t_text t_quiz', plan(LAB, { level: 'quick' }).stops.map(s => s.keep.join(' ')));

// ---------- [list] [bar] ----------
const PL = plan(['ribeira_palace', 'twin_tower_church', 'domed_church'], { level: 'classic' }, 'real').levels;
ok('[list] My list (the palace, the Twin-tower church, the Domed church; the real length\'s walks): 1.2 / 3.7 / 4.8 / 5.8 min', mn(PL.min) === 1.2 && mn(PL.quick) === 3.7 && mn(PL.classic) === 4.8 && mn(PL.deep) === 5.8, [mn(PL.min), mn(PL.quick), mn(PL.classic), mn(PL.deep)]);
const PB = plan(['arched_gate', 'ribeira_palace', 'twin_tower_church'], { level: 'classic' });
ok('[bar] the wall tour without the Domed church (the place bar): Normal 5.1 min (Quick 3.9, Deep 5.9)', mn(PB.secs) === 5.1 && mn(PB.levels.quick) === 3.9 && mn(PB.levels.deep) === 5.9, [mn(PB.secs), mn(PB.levels.quick), mn(PB.levels.deep)]);

// ---------- [real] the 20-place example (§5.7) ----------
const SH = ['arched_gate', 'ribeira_palace', 'twin_tower_church', 'domed_church'];
function realWall(k) { const pois = []; for (let i = 0; i < 20; i++) pois.push({ id: SH[i % 4] + '#' + (i + 1), b: SH[i % 4], m: (i + 0.5) * 22.5 / 20 });
  const stops = pois.map(p => ({ place: p.id, card: p.b })), vals = {}; pois.forEach(p => { vals[p.id] = { rank: RANK[p.b], value: 0 } });
  const ent = i => secs(i === 0 ? line(ENT.first) : line(ENT[pois[i].b] || ENT.ribeira_palace));
  const lk = i => { const a = pois[i], b = pois[i + 1]; return secs(b ? (exitLine(a.b, b.b) || exitLine('arched_gate', 'ribeira_palace')) : exitLine(a.b, null)) };
  const o = { steps: st => stepsOf(st.card, k), vals, entry: ent, link: lk, walk: i => i < 19 ? (pois[i + 1].m - pois[i].m) / 0.5 : 0 };
  return { stops, o } }
const deepOf = (R, from) => cx.routeRefill(R.stops, 1e9, from, R.o).levels.deep;
let k = 1; for (let it = 0; it < 40; it++) { const R = realWall(k); k *= 5400 / deepOf(R, 8) }
const RW = realWall(k), F = cx.routeRefill(RW.stops, 30 * 60, 8, RW.o), FL = F.levels;
ok('[real] the 12 places to come (9-20) on the real wall: the minimum 13.7, Quick 57.7, Normal 76.6, Deep 90.0 min, 79 notches', mn(FL.min) === 13.7 && mn(FL.quick) === 57.7 && mn(FL.classic) === 76.6 && mn(FL.deep) === 90.0 && FL.n === 79,
  [mn(FL.min), mn(FL.quick), mn(FL.classic), mn(FL.deep), FL.n]);
ok('[real] "only 30 more minutes" at place 8: the places to come refilled to 30.1 min (the notch under it is 28.2); places 10 and 14 keep their heart and four wow blocks, 18 its heart, the flip and the before/after, the others their heart',
  mn(F.secs) === 30.1 && F.stops.length === 12 && F.stops[1].keep.join() === 'g2,g4,g6,g7,g9' && F.stops[5].keep.join() === 'g2,g4,g6,g7,g9' && F.stops[9].keep.join() === 'g2,g4,g6' && F.stops[0].keep.join() === 'v_text' && F.stops[2].keep.join() === 'q_facts',
  [mn(F.secs), F.stops.map(s => s.place.split('#')[1] + ':' + s.keep.join(' '))]);
const ns12 = cx.routeNotches(F.order, F.frame);
const atOrUnder = t => Math.max.apply(null, ns12.filter(x => x <= t + 1e-9));
ok('[real] other targets for the same 12 places (the study\'s table: the notch at or under each): 20 min 18.5, 45 min 44.0, 60 min 59.5 (Quick and 3 of the 4s); 10 min is below the minimum: the control stops at 13.7 (under)',
  mn(atOrUnder(1200)) === 18.5 && mn(atOrUnder(2700)) === 44.0 && Math.abs(atOrUnder(3600) / 60 - 59.5) < 0.15 && cx.routeNotchFor(F.order, 600, F.frame).under === true && mn(cx.routeNotchFor(F.order, 600, F.frame).secs) === 13.7,
  [1200, 2700, 3600].map(t => mn(atOrUnder(t))));

// ---------- [rank] the level's Priority ----------
const D = run('D'), lv0 = JSON.parse(JSON.stringify(D.wall.levels)), places = D.wall.pois;
const rankOf = id => cx.levelRank(places.filter(p => p.id === id)[0]);
const r0 = [rankOf('ribeira_palace'), rankOf('domed_church'), rankOf('arched_gate')];
D.wall.levels.reverse(); const r1 = [rankOf('ribeira_palace'), rankOf('domed_church'), rankOf('arched_gate')]; D.wall.levels.reverse();
ok('[rank] a place\'s rank is its level\'s Priority (Hub 1, Landmark 2, Detail 3); reordering the level table\'s rows changes nothing', r0.join() === '1,2,3' && r1.join() === '1,2,3', [r0, r1]);
const swap = () => { const a = D.wall.levels[0].priority; D.wall.levels[0].priority = D.wall.levels[2].priority; D.wall.levels[2].priority = a };
const fillPlaces = () => { const vals = {}; LAB.forEach(p => { vals[p] = { rank: rankOf(p), value: 0 } });
  const order = cx.routeFillOrder([].concat(...LAB.map((p, i) => cx.routeUnits(stepsOf(p), p, i))), vals); return order.filter(u => u.imp === 2).map(u => u.stop).filter((x, i, a) => a.indexOf(x) === i).join() };
const f0 = fillPlaces(); swap(); const f1 = fillPlaces(); swap();
ok('[rank] swapping Hub\'s and Detail\'s Priority changes the fill\'s place order: the 2s of the palace first, then the gate\'s; swapped, the gate\'s first', f0 === 'ribeira_palace,arched_gate' && f1 === 'arched_gate,ribeira_palace', [f0, f1]);
load('world/find-plan.js'); load('world/zone-plan.js');
const tie = () => { const E = cx.findEntriesOf({ places, cats: D.wall.cats, plane: D.wall.plane, sections: [], finds: [], terms: [] }); return cx.findQuery(E, 'church', { kinds: ['place'] }).rows.map(m => m.e.id).join() };
const t0 = tie(); swap(); const t1 = tie(); swap();
ok('[rank] the finder\'s tie-break reads the same rank: "church" without the camera lists the Twin-tower church (Hub) first; with Hub and Detail swapped, the Domed church (Landmark) first', /^twin_tower_church,domed_church/.test(t0) && /^domed_church/.test(t1), [t0, t1]);
ok('[rank] a place with no level, or a deleted one, ranks last (99); a level with Priority 0 (unset) stands at its row\'s position', cx.levelRank({ level: '' }) === 99 && cx.levelRank({ level: 'gone' }) === 99 &&
  (function () { D.wall.levels[1].priority = 0; const r = cx.levelRank({ level: 'level_2' }); D.wall.levels[1].priority = 2; return r === 2 })());

// ---------- [interest] the bonus fires ----------
let rv = 'function placeIntsHit(ints,p,blocks){var mine=interestRollup(blocks).map(function(x){return x.id});return mine.some(function(i){return ints.indexOf(i)>=0})}';
rv = mut('interest', rv, 'var mine=interestRollup(blocks).map(function(x){return x.id})', 'var mine=[p.category].concat(p.also||[])', 'interests compared with the categories');
run(rv);
const palace = places.filter(p => p.id === 'ribeira_palace')[0], blocks = [{ interests: ['architecture', 'politics'], secs: 30 }, { interests: ['architecture'], secs: 20 }, { interests: ['quake'], secs: 40 }, { interests: [], secs: 10 }];
const roll = cx.interestRollup(blocks), hit = cx.placeIntsHit(['architecture'], palace, blocks), miss = cx.placeIntsHit(['faith'], palace, blocks);
ok('[interest] a place\'s interests are its blocks\' rolled up by their seconds (Architecture 50 s, The earthquake 40, Power 30)', roll.map(x => x.id + ':' + x.secs).join() === 'architecture:50,quake:40,politics:30', roll);
ok('[interest] the bonus fires: a visitor with Architecture gives the palace its +1 (routeValue 1.5 against 0.5); Faith does not', hit && !miss && cx.routeValue(1, hit, false) === 1.5 && cx.routeValue(1, miss, false) === 0.5, { hit, miss });

// ---------- [over] ----------
const o1 = cx.routeOverNotice({ t0: 1000, planned: 300, at: 'ribeira_palace', told: [] }, 1000 + 480000), o2 = cx.routeOverNotice({ t0: 1000, planned: 300, at: 'ribeira_palace', told: ['ribeira_palace'] }, 1000 + 480000), o3 = cx.routeOverNotice({ t0: 1000, planned: 300, at: 'x', told: [] }, 1000 + 330000);
ok('[over] past the target: 3 minutes past at the palace\'s end (said once a place); under a minute past, nothing', o1 && o1.min === 3 && o2 === null && o3 === null, [o1, o2, o3]);

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
