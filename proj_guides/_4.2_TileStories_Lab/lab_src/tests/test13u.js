// test13u (about 3 s, Node only): node tests/test13u.js -> PASS/FAIL per check. Round P10.7e (calls 141 a, 150 b; study _4.6 S4, S8, S9,
// §5.2; _4.6.1 §9; _4.7 §6.6, §9): search everywhere's pure rules, run as the page runs them (vm), on the Lab wall's real fixtures (its
// places, condition scale and categories: world/places.js; its sections and the hunt's finds: world/zones.js; the Terms: card/terms.js).
// [hidden]  S8: a game's answers (the boatman's find tag) are never listed, and the finder counts the ones the words would have found
//           (res.hid: the field's hint row); places and sections still show; outside the game "boat" lists the detail;
// [fate]    the 1755 fate read from the condition scale: the first step Survived, the steps past its middle Lost (Ruin and Lost: round
//           P10.7f, P10.7e's default), every step between Damaged (Altered, Damaged), none
//           without a condition;
// [facet]   facetFilter, the one reader: a category main or Also (Military keeps Castle hill by its Also), several values of a facet add up
//           (any), the facets narrow each other (all: Architecture + Lost is the palace and the twin church); the counts per value with
//           that facet left aside; no filter passes everything. The interests are the page's roll-up of each place's blocks (fixtures);
// [ask]     askMinutes in EN and PT ("a 20-min route", "only 30 more minutes", "meia hora", "só mais 30 minutos", "an hour and a half";
//           a year is no time), and each time's nearest notch (routeNotchFor over the fill's notches: the composition vtTargetNear runs);
//           askPlaces: the places with a story nearest the view's middle, at most the cap;
// [removed] the structure check's count of the names the merge removed (G.cam.route, mainLenses, xpMatch, routeStopTrim, routeFit,
//           routeLate, ROUTE_PACE, rt_drop, make_route) is 0, and facetFilter is declared once, in world/find-plan.js.
// MUTATE=1 (or a list: hid, fate, any, across, also, minutes, more, removed): the hidden answers not counted; the fate's ends swapped;
// a facet's values must all match; the facets add up instead of narrowing; Also ignored; the number before "minutes" not read; "more"
// not heard; G.cam.route put back (in memory). Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm'), { execFileSync } = require('child_process');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['hid', 'fate', 'any', 'across', 'also', 'minutes', 'more', 'removed'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const mut = (k, s, a, b, why) => { if (!MUT.includes(k)) return s; if (s.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); console.log('MUTATION: ' + why); return s.split(a).join(b) };
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, edPart() {}, COMP: {}, T(en, pt) { return { en, pt } }, wordIn(w, l) { return w && w[l] || '' }, TAud(by) { const w = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { w[l + '|' + a] = by[a][l] })); return w }, ph: null, ed: null, ui: {}, LAB: {} };
vm.createContext(cx);
const load = (f, m) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (m) s = m(s); vm.runInContext(s, cx, { filename: f }) };
load('core/state.js');
load('world/places.js', s => mut('fate', s, 'return c.i===0?"fate_survived":c.i>(c.n-1)/2?"fate_lost":"fate_damaged"', 'return c.i===0?"fate_lost":c.i>(c.n-1)/2?"fate_survived":"fate_damaged"', 'the fate\'s ends swapped'));
load('world/zone-plan.js');
{ const z = fs.readFileSync(path.join(SRC, 'world', 'zones.js'), 'utf8'), cut = z.indexOf('/* ----- the Editor:'); vm.runInContext(z.slice(0, cut), cx, { filename: 'world/zones.js' }); }
{ const t = fs.readFileSync(path.join(SRC, 'card', 'terms.js'), 'utf8'), m = /D\.wall\.terms=(\[[^]*?\}\]);\r?\n/.exec(t); vm.runInContext('D.wall.terms=' + m[1].replace(/page:\[[^]*?\]\}/g, 'page:[]}'), cx); }
load('world/find-plan.js', s => {
  s = mut('hid', s, 'if(hid.length)res.hid=', 'if(false)res.hid=', 'the hidden answers not counted');
  s = mut('any', s, 'if(!has.some(function(v){return want.indexOf(v)>=0}))return false', 'if(!want.every(function(v){return has.indexOf(v)>=0}))return false', 'a facet\'s values must all match');
  s = mut('across', s, 'for(var i=0;i<FACETS.length;i++){var k=FACETS[i]', 'var any0=false,set0=false;for(var i=0;i<FACETS.length;i++){var k=FACETS[i]', 'the facets add up instead of narrowing');
  // (P10.13: with 'any' applied too (MUTATE=1) the loop's test is any's; the two mutations were applied to the same words and 'across' threw)
  s = MUT.includes('any') ? mut('across', s, 'var has=facetValues(e,k);if(!want.every(function(v){return has.indexOf(v)>=0}))return false}return true}', 'set0=true;var has=facetValues(e,k);if(want.every(function(v){return has.indexOf(v)>=0}))any0=true}return!set0||any0}', 'the facets add up instead of narrowing')
    : mut('across', s, 'var has=facetValues(e,k);if(!has.some(function(v){return want.indexOf(v)>=0}))return false}return true}', 'set0=true;var has=facetValues(e,k);if(has.some(function(v){return want.indexOf(v)>=0}))any0=true}return!set0||any0}', 'the facets add up instead of narrowing');
  s = mut('also', s, 'return k==="cats"?e.catKeys||[]', 'return k==="cats"?(e.catKeys||[]).slice(0,1)', 'Also ignored');
  return s });
load('world/route-plan.js');
load('world/ask-plan.js', s => {
  s = mut('minutes', s, 'else if(mm)min=val(mm[1]);', 'else if(false)min=val(mm[1]);', 'the number before "minutes" not read');
  s = mut('more', s, 'more:/ (more|another|extra|left|mais|outros|outras|restam|resta) /.test(t)', 'more:false', '"more" not heard');
  return s });
const J = o => JSON.parse(JSON.stringify(o)), D = cx.D, run = s => vm.runInContext(s, cx);

// ---------- the wall's entries, as world/find.js passes them (each place's interests: the page's roll-up of its blocks, fixtures) ----------
const INTS = { ribeira_palace: ['architecture', 'daily', 'politics'], castle_hill: ['architecture', 'daily', 'politics'], twin_tower_church: ['daily', 'architecture', 'quake'], arched_gate: ['sea', 'politics'], domed_church: ['architecture', 'politics', 'art'] };
const secs = run('zoneSections(D.wall.zones)').map(s => ({ id: s.id, name: s.z.name, x0: s.x0, x1: s.x1 }));
const places = D.wall.pois.map(p => Object.assign({}, p, { ints: INTS[p.id] || [], fate: cx.placeFate(p) }));
const E = cx.findEntriesOf({ places, cats: D.wall.cats, plane: D.wall.plane, sections: secs, finds: D.wall.zones.filter(z => z.kind === 'find'), terms: D.wall.terms });
const K = ['place', 'section', 'detail'], q = (t, ctx) => J(cx.findQuery(E, t, Object.assign({ kinds: K }, ctx || {})));
const rowIds = r => r.rows.map(x => x.e.kind + ':' + x.e.id);

// ---------- [hidden] ----------
const h1 = q('boat', { hidden: ['boatman'] }), h0 = q('boat'), h2 = q('river', { hidden: ['boatman', 'cross'] });
ok('[hidden] the hunt on: "boat" lists no boatman, and 1 hidden answer is counted (the hint row is offered)', !rowIds(h1).some(x => /zf_boatman/.test(x)) && h1.hid === 1, { h1: rowIds(h1), hid: h1.hid });
ok('[hidden] ...outside the game "boat" lists the detail (nothing hidden, nothing counted)', rowIds(h0).includes('detail:zf_boatman') && h0.hid === 0, { h0: rowIds(h0), hid: h0.hid });
ok('[hidden] ...places and sections still show during the game ("river": the places by the river and its section, no hidden count)', h2.rows.some(x => x.e.kind === 'place') && h2.rows.some(x => x.e.kind === 'section') && h2.hid === 0, { h2: rowIds(h2), hid: h2.hid });

// ---------- [fate] ----------
const fateOf = st => cx.placeFate({ status: st });
ok('[fate] the condition scale: Intact survived; Ruin and Lost lost (P10.7e\'s default); Altered and Damaged damaged; no condition no fate',
  fateOf('intact') === 'fate_survived' && fateOf('lost') === 'fate_lost' && fateOf('ruin') === 'fate_lost' && ['altered', 'damaged'].every(s => fateOf(s) === 'fate_damaged') && fateOf('') === '' && fateOf('nope') === '',
  ['intact', 'altered', 'damaged', 'ruin', 'lost', ''].map(fateOf));
ok('[fate] ...on the Lab wall: the palace and the twin church lost, Castle hill and the domed church damaged, the arched gate survived, the two Coming soon places none',
  JSON.stringify(D.wall.pois.map(p => p.id + ':' + cx.placeFate(p))) === JSON.stringify(['twin_tower_church:fate_lost', 'domed_church:fate_damaged', 'arched_gate:fate_survived', 'castle_hill:fate_damaged', 'hilltop_convent:', 'arcaded_house:', 'ribeira_palace:fate_lost']),
  D.wall.pois.map(p => p.id + ':' + cx.placeFate(p)));

// ---------- [facet] ----------
const pass = f => E.filter(e => e.kind === 'place' && cx.facetFilter(e, f)).map(e => e.id).sort().join();
ok('[facet] a category, main or Also: Military keeps Castle hill (its Also); Economic keeps the gate and the palace (each its Also, call 166 b)', pass({ cats: ['category_3'] }) === 'castle_hill' && pass({ cats: ['category_5'] }) === 'arched_gate,ribeira_palace', [pass({ cats: ['category_3'] }), pass({ cats: ['category_5'] })]);
ok('[facet] several values of one facet add up: The sea and trade or Art and tiles is the arched gate and the domed church', pass({ ints: ['sea', 'art'] }) === 'arched_gate,domed_church', pass({ ints: ['sea', 'art'] }));
ok('[facet] the facets narrow each other: Architecture + Lost is the palace and the twin church; Religious + Survived is none',
  pass({ ints: ['architecture'], fates: ['fate_lost'] }) === 'ribeira_palace,twin_tower_church' && pass({ cats: ['category_2'], fates: ['fate_survived'] }) === '', [pass({ ints: ['architecture'], fates: ['fate_lost'] }), pass({ cats: ['category_2'], fates: ['fate_survived'] })]);
ok('[facet] no filter, or one with nothing chosen, passes every place', pass(null).split(',').length === 7 && pass({ cats: [], ints: [], fates: [], sec: '' }).split(',').length === 7, pass(null));
const cF = J(cx.findFacetCounts(E, '', { filter: { ints: ['architecture'], fates: ['fate_lost'] } }, 'fates')), cI = J(cx.findFacetCounts(E, '', { filter: { ints: ['architecture'], fates: ['fate_lost'] } }, 'ints'));
ok('[facet] the counts leave their own facet aside: with Architecture + Lost on, the fates count the architecture places (Lost 2, Damaged 2) and the interests the lost ones (Architecture 2, Daily life 2, The earthquake 1)',
  cF.fate_lost === 2 && cF.fate_damaged === 2 && !cF.fate_survived && cI.architecture === 2 && cI.daily === 2 && cI.quake === 1 && !cI.sea, { cF, cI });
const cC = J(cx.findFacetCounts(E, 'church', {}, 'cats'));
ok('[facet] ...and follow the typed words: "church" counts Religious 2 (the two churches), nothing else', cC.category_2 === 2 && Object.keys(cC).length === 1, cC);

// ---------- [ask] ----------
const am = t => J(cx.askMinutes(t)), AM = [['Make me a 20-min route', 20, false], ['Make me a 20-minute route', 20, false], ['only 30 more minutes', 30, true], ['Faz-me um percurso de 20 min', 20, false],
  ['só mais 30 minutos', 30, true], ['meia hora', 30, false], ['half an hour', 30, false], ['an hour and a half', 90, false], ['twenty minutes, please', 20, false], ['just 10 extra mins', 10, true], ['2 hours', 120, false]];
const amBad = AM.filter(([t, m, more]) => { const r = am(t); return !r || r.min !== m || r.more !== more });
ok('[ask] the time asked, EN and PT: ' + AM.map(a => '"' + a[0] + '" ' + a[1] + (a[2] ? ' more' : '')).join(', '), !amBad.length, amBad.map(a => [a[0], am(a[0])]));
ok('[ask] ...a year or a question is no time ("1755", "What fell in 1755?", "What am I looking at?")', ['1755', 'What fell in 1755?', 'What am I looking at?'].every(t => am(t) === null), ['1755', 'What fell in 1755?'].map(am));
// the nearest notch: a fill of ten blocks of a minute (two hearts), no frame: notches at 2, 3, ..., 10 min
const order = cx.routeFillOrder(cx.routeUnits(Array.from({ length: 10 }, (_, i) => ({ id: 's' + i, imp: i < 2 ? 1 : i + 1, secs: 60 })), 'p', 0), {});
const ns = J(cx.routeNotches(order, 0)), near = t => { const m = cx.askMinutes(t); return m ? J(cx.routeNotchFor(order, m.min * 60, 0)).secs : null };
ok('[ask] each time\'s nearest notch (the notches ' + ns.map(s => s / 60).join(', ') + ' min): "only 3 more minutes" 3 min, "a 5-minute walk" 5 min, "half an hour" the top (10 min: never stretched), "only 1 more minute" the shortest (2 min: never cut below the hearts)',
  ns.length === 9 && near('only 3 more minutes') === 180 && near('a 5-minute walk') === 300 && near('half an hour') === 600 && near('only 1 more minute') === 120, { ns, n3: near('only 3 more minutes'), n5: near('a 5-minute walk'), h: near('half an hour'), one: near('only 1 more minute') });
const view = [{ id: 'a', d: 300, ok: true }, { id: 'b', d: 40, ok: true }, { id: 'c', d: 120, ok: false }, { id: 'd', d: 90, ok: true }, { id: 'e', d: Infinity, ok: true }];
ok('[ask] askPlaces: the places with a story, nearest the view\'s middle first, at most the cap (3 offline, ' + run('ASK_RULES.listMax') + ' for the agent)',
  J(cx.askPlaces(view, 3)).join() === 'b,d,a' && J(cx.askPlaces(view)).join() === 'b,d,a,e', [J(cx.askPlaces(view, 3)), J(cx.askPlaces(view))]);

// ---------- [removed] ----------
const env = Object.assign({}, process.env); if (MUT.includes('removed')) { env.STRUCT_MUT = 'src/world/camera-ask.js|G.cam.lit=[];G.cam.hunt=null;G.cam.offer=null;camLayer();|G.cam.route=[];G.cam.lit=[];G.cam.hunt=null;G.cam.offer=null;camLayer();'; console.log('MUTATION: G.cam.route put back (in memory)') }
let out = ''; try { out = execFileSync('node', [path.join(__dirname, '..', 'check_structure.js'), '--list'], { env, encoding: 'utf8' }) } catch (e) { out = String(e.stdout || '') }
const line = out.split('\n').filter(l => /names the merge removed/.test(l))[0] || '', n = /\) and the one facetFilter (\d+) \(allowed/.exec(line);
ok('[removed] the names the merge removed count 0 (G.cam.route, mainLenses, xpMatch, routeStopTrim, routeFit, routeLate, ROUTE_PACE, rt_drop, make_route), facetFilter declared once at its home', !!n && +n[1] === 0, { line, listed: out.split('\n').filter(l => /a name the merge removed/.test(l)).slice(0, 5) });

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
