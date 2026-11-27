// test13k (about 1 s, Node only): node tests/test13k.js -> PASS/FAIL per check. Round P10.7b (call 141 a; study _4.6 S1, S10, §5.3 step 1):
// the finder's pure rules in world/find-plan.js, run as the page runs them (vm), on the Lab wall's real fixtures: its places with their
// keywords and categories (world/places.js), its four sections and the hunt's finds (world/zones.js), the Terms' synonym groups
// (card/terms.js), read from their files.
// [fold]     accents and case folded in both languages: "paco" finds O Paço da Ribeira, "IGREJA" the churches, "cupula" the Domed church;
// [prefix]   a word's prefix ranks first ("dom" -> the Domed church before any substring), then a substring of the name ("ower" -> the
//            Twin-tower church), every query word must match ("twin chu" one place, "twin palace" none);
// [typo]     one typo from 5 letters ("chruch" -> the churches, flagged as the typo's rows), never under 5 ("dmo" nothing), never when
//            something matches exactly;
// [keyword]  a place's keywords and the Terms' synonyms find it ("tejo" -> the places by the river; "sé" -> the churches; "1755" -> the
//            places lost in 1755);
// [category] a category's name lists its places ("religious" -> the two churches and the convent), after the names;
// [section]  a section by its name ("by the river" -> the section, its 2 places counted), after the places; details only when asked
//            ("boatman" -> a detail);
// [near]     near you first: "church" from the right end of the wall puts the Twin-tower church first, from the left the same two by
//            distance; your section before the metres; without the camera the level, then the wall's order;
// [hidden]   a game's hidden ids (a zone's id or its find tag) are left out; places stay;
// [marks]    the typed letters' places in the name for the bold ("pal" in "The Ribeira Palace"), accents kept in place ("paco" in "Paço");
// [recent]   Recent keeps the newest first, one of each, at most 6; the agent's "any word" mode ranks by the words matched.
// MUTATE=1 (or a list: fold, prefix, typo, cat, section, near, hidden): accents not folded; the prefix tier ignored; no typo; categories
//   not searched; sections not indexed; near you ignored; hidden ids ignored. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['fold', 'prefix', 'typo', 'cat', 'section', 'near', 'hidden'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
let fp = fs.readFileSync(path.join(SRC, 'world', 'find-plan.js'), 'utf8');
const mut = (k, a, b, why) => { if (!MUT.includes(k)) return; if (fp.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); fp = fp.split(a).join(b); console.log('MUTATION: ' + why) };
mut('fold', '.normalize("NFD").replace(/[\\u0300-\\u036f]/g,"").normalize("NFC")', '', 'accents are not folded');
mut('prefix', 'if(pre(e.f.name))take(FIND_TIERS.name);else if', 'if(false)take(FIND_TIERS.name);else if', 'the name\'s prefix tier is ignored');
mut('typo', 'if(t<0&&typo&&findWordTypo(e,w))', 'if(false)', 'no typo is allowed');
mut('cat', 'if(best<0&&pre(e.f.cat))take(FIND_TIERS.cat);', '', 'categories are not searched');
mut('section', 'secs.forEach(function(s,i){out.push(', 'secs.forEach(function(s,i){if(0)out.push(', 'sections are not indexed');
mut('near', 'var near=ctx.here!=null;got.sort', 'var near=false;got.sort', 'near you is ignored');
mut('hidden', 'var hidden=function(e){return hid.indexOf(e.id)>=0||!!(e.also&&hid.indexOf(e.also)>=0)},', 'var hidden=function(e){return false},', 'hidden ids are ignored');
// the page's own files in one context: the state, the places, the zones' rules and cut, the Terms' list, the finder
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, edPart() {}, COMP: {}, T(en, pt) { return { en, pt } }, wordIn(w, l) { return w && w[l] || '' }, TAud(by) { const w = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { w[l + '|' + a] = by[a][l] })); return w }, ph: null, ed: { addEventListener() {} }, ui: {}, LAB: {} };
vm.createContext(cx);
const load = f => vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), cx, { filename: f });
load('core/state.js'); load('world/places.js'); load('world/zone-plan.js');
// zones.js's data part (its finds, its sections' cut and names), up to its Editor part (which needs the page)
{ const z = fs.readFileSync(path.join(SRC, 'world', 'zones.js'), 'utf8'), cut = z.indexOf('/* ----- the Editor:'); vm.runInContext(z.slice(0, cut), cx, { filename: 'world/zones.js' }); }
{ const t = fs.readFileSync(path.join(SRC, 'card', 'terms.js'), 'utf8'), m = /D\.wall\.terms=(\[[^]*?\}\]);\r?\n/.exec(t); vm.runInContext('D.wall.terms=' + m[1].replace(/page:\[[^]*?\]\}/g, 'page:[]}'), cx); }
vm.runInContext(fp, cx, { filename: 'world/find-plan.js' });
const J = o => JSON.parse(JSON.stringify(o)), D = cx.D;
const secs = vm.runInContext('zoneSections(D.wall.zones)', cx).map(s => ({ id: s.id, name: s.z.name, x0: s.x0, x1: s.x1 }));
const E = cx.findEntriesOf({ places: D.wall.pois, cats: D.wall.cats, plane: D.wall.plane, sections: secs, finds: D.wall.zones.filter(z => z.kind === 'find'), terms: D.wall.terms });
const ids = (q, ctx) => J(cx.findQuery(E, q, Object.assign({ kinds: ['place', 'section', 'detail'] }, ctx || {})).rows.map(r => r.e.id));
const res = (q, ctx) => J(cx.findQuery(E, q, Object.assign({ kinds: ['place', 'section', 'detail'] }, ctx || {})));
const places = ids => ids.filter(id => D.wall.pois.some(p => p.id === id));
ok('[setup] the real fixtures: 7 places with keywords, 4 sections, 10 find zones, the Terms\' synonym groups (palace / paço, church / igreja / sé)',
  D.wall.pois.length === 7 && D.wall.pois.every(p => p.keywords && p.keywords.en && p.keywords.pt) && secs.length === 4 && D.wall.zones.filter(z => z.kind === 'find').length === 10 &&
  D.wall.terms.some(t => /palace/.test(t.words) && /paço/.test(t.words)) && D.wall.terms.some(t => /igreja/.test(t.words) && /sé/.test(t.words)), { n: D.wall.pois.length, secs: secs.length });

// ---------- [fold] ----------
const f1 = ids('paco'), f2 = places(ids('IGREJA')), f3 = ids('cupula');
ok('[fold] "paco" finds O Paço da Ribeira; "IGREJA" both churches; "cupula" the Domed church', f1[0] === 'ribeira_palace' && f2.indexOf('twin_tower_church') >= 0 && f2.indexOf('domed_church') >= 0 && f3[0] === 'domed_church', { f1, f2, f3 });

// ---------- [prefix] ----------
const p1 = res('dom'), p2 = ids('ower'), p3 = ids('twin chu'), p4 = ids('twin palace');
ok('[prefix] "dom" -> the Domed church first (its name\'s prefix); "ower" -> the Twin-tower church (a substring); "twin chu" one place; "twin palace" none',
  p1.rows[0].e.id === 'domed_church' && p1.rows[0].tier === 0 && p2[0] === 'twin_tower_church' && p3.length === 1 && p3[0] === 'twin_tower_church' && p4.length === 0, { p1: p1.rows.map(r => [r.e.id, r.tier]), p2, p3, p4 });

// ---------- [typo] ----------
const t1 = res('chruch'), t2 = res('dmo'), t3 = res('church');
ok('[typo] "chruch" (a swap) -> the churches, as the typo\'s rows; "dmo" (3 letters) nothing; "church" exact, not the typo\'s',
  t1.typo === true && places(t1.rows.map(r => r.e.id)).indexOf('twin_tower_church') >= 0 && t2.rows.length === 0 && t3.typo === false && t3.rows.length > 0, { t1: [t1.typo, t1.rows.map(r => r.e.id)], t2: t2.rows.length, t3: t3.typo });

// ---------- [keyword] ----------
const k1 = places(ids('tejo')), k2 = places(ids('sé')), k3 = places(ids('1755')), k4 = places(ids('mosteiro'));
ok('[keyword] "tejo" (river\'s synonym) -> the arched gate and the palace; "sé" -> the churches; "1755" -> the palace and the Twin-tower church (keywords); "mosteiro" -> the convent',
  k1.indexOf('arched_gate') >= 0 && k1.indexOf('ribeira_palace') >= 0 && k2.indexOf('twin_tower_church') >= 0 && k2.indexOf('domed_church') >= 0 && k3.indexOf('ribeira_palace') >= 0 && k3.indexOf('twin_tower_church') >= 0 && k4[0] === 'hilltop_convent', { k1, k2, k3, k4 });

// ---------- [category] ----------
const c1 = places(ids('religious', { n: 9 })), c2 = res('relig', { n: 9 });
ok('[category] "religious" -> the two churches and the convent (the category\'s name), at the category\'s tier', c1.length === 3 && ['twin_tower_church', 'domed_church', 'hilltop_convent'].every(id => c1.indexOf(id) >= 0) && c2.rows.every(r => r.tier === 4), { c1, c2: c2.rows.map(r => [r.e.id, r.tier]) });

// ---------- [section] ----------
const s1 = res('by the river'), s2 = ids('river', { n: 9 }), s3 = ids('boatman'), s4 = ids('boatman', { kinds: ['place', 'section'] });
const sec = s1.rows.filter(r => r.e.kind === 'section')[0];
ok('[section] "by the river" -> the section By the river with its places counted; "river" puts the places first, then the section; "boatman" a detail, none when details are not asked',
  !!sec && sec.e.id === 'sec_3' && sec.e.n >= 1 && s2.indexOf('sec_3') > s2.indexOf('arched_gate') && s3[0] === 'zf_boatman' && s4.length === 0, { s1: s1.rows.map(r => [r.e.id, r.e.kind, r.e.n]), s2, s3, s4 });

// ---------- [near] ----------
const right = cx.findQuery(E, 'church', { kinds: ['place'], here: 560 / 640, sec: 'sec_4' }).rows.map(r => r.e.id), left = cx.findQuery(E, 'church', { kinds: ['place'], here: 0.05, sec: 'sec_1' }).rows.map(r => r.e.id);
const none = cx.findQuery(E, 'church', { kinds: ['place'] }).rows.map(r => r.e.id), nr = J(cx.findNear(E, { here: 395 / 640, sec: 'sec_3' }, 3)).map(e => e.id), nh = J(cx.findNear(E, {}, 3)).map(e => e.id);
ok('[near] "church" at the right end (560): the Domed church (579) before the Twin-tower church (536); at the left: the Twin-tower church first; no camera: the level (the Twin-tower church, level 1); Near you by the palace: the palace first; Highlights: the level-1 places',
  right[0] === 'domed_church' && left[0] === 'twin_tower_church' && none[0] === 'twin_tower_church' && nr[0] === 'ribeira_palace' && nh.slice(0, 2).sort().join() === 'ribeira_palace,twin_tower_church', { right, left, none, nr, nh });

// ---------- [hidden] ----------
const h1 = ids('boatman', { hidden: ['zf_boatman'] }), h2 = ids('cross', { hidden: ['cross'] }), h3 = places(ids('river', { hidden: ['zf_boatman', 'boatman'], n: 9 }));
ok('[hidden] a hidden zone id leaves the boatman out; a hidden find tag leaves both stone crosses out; places stay', h1.length === 0 && h2.filter(id => /^zf_cross/.test(id)).length === 0 && h3.length >= 2, { h1, h2, h3 });

// ---------- [marks] ----------
const m1 = J(cx.findMarks('The Ribeira Palace', 'pal')), m2 = J(cx.findMarks('O Paço da Ribeira', 'paco')), m3 = J(cx.findMarks('Twin-tower church', 'ower'));
ok('[marks] "pal" marks Palace\'s first 3 letters (12, 3); "paco" marks Paço (2, 4); "ower" a substring of tower', m1.join() === '12,3' && m2.join() === '2,4' && m3.join() === '6,4', { m1, m2, m3 });

// ---------- [recent] ----------
let r = []; ['a', 'b', 'c', 'd', 'e', 'f', 'g'].forEach(q => { r = cx.findRecentAdd(r, { q }) }); r = cx.findRecentAdd(r, { q: 'C' }); r = cx.findRecentAdd(r, { id: 'ribeira_palace' }); r = cx.findRecentAdd(r, { id: 'ribeira_palace' });
const tg = [{ id: 'b1', title: 'The palace before 1755' }, { id: 'b2', title: 'The earthquake' }, { id: 'b3', title: 'Palace library' }].map((t, i) => cx.findEntry({ id: t.id, kind: 'target', names: [t.title], order: i, level: 1 }));
const an = J(cx.findQuery(tg, 'the palace library of 1755', { mode: 'any' }).rows.map(x => x.e.id));
ok('[recent] newest first, one of each, at most 6 (the palace, then "C"); the agent\'s any-word mode: "the palace library of 1755" -> the palace before 1755 (3 words: the, palace, 1755) before Palace library (2)',
  r.length === 6 && r[0].id === 'ribeira_palace' && r[1].q === 'C' && r.filter(x => x.id).length === 1 && r.filter(x => x.q && x.q.toLowerCase() === 'c').length === 1 && an[0] === 'b1' && an[1] === 'b3', { r, an });

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
