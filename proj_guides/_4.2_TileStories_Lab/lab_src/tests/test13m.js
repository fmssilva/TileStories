// test13m (about 1 s, Node only): node tests/test13m.js -> PASS/FAIL per check. Round P10.7c (call 143 k, call 145 B4, call 141 a, call
// 147 Q1; study _4.6.1 §5.6, §6.1, §9's P10.7c row; _4.6 S4): the search map's arithmetic in world/loupe-plan.js and the filter's rules in
// world/find-plan.js, run as the page runs them (vm), on the real 22.47 x 1.14 m wall (the Lab's places stretched to it) and on the Lab's
// own wall and places (world/places.js), its sections (world/zones.js) and categories with their Also.
// [strip]    the real wall across 358 pt: 18.2 pt tall, 15.9 pt a metre; the Lab's wall a 93 x 64 pt thumbnail, 55 pt a metre;
// [loupe]    the 160 pt loupe at 84 pt a metre on the real wall shows 1.90 m, its band 96 pt, 32 pt label margins, its frame 30 pt on the
//            strip; its default is 84 (the closest pair needs only 64); − / + at 3x and 8x the strip (47.7 and 127 pt a metre); text L's
//            200 pt shows 2.38 m with 52 pt margins;
// [lab]      the Lab's own wall: the closest pair needs 156 pt a metre, the default is 160 (every pair 44 pt apart or more), under 8x;
// [centre]   the loupe's centre stays within 96-297 pt on a 393 pt phone (116-277 at 200 pt), the tail points at the finger;
// [layout]   the keyboard up: the strip 492-516, the loupe 304-464, 185 pt above it; down: 794-818 and 606-766; text L: 264-464, 145 pt;
// [budget]   field + chips + rows + strip: 372 pt at text M (5 rows), 452 at text L, under the 457 free; the two bands would need 476;
// [crop]     the loupe's crop stays on the wall at its ends, a wall shorter than the square keeps its middle;
// [cluster]  at 160 pt a metre no place joins another on the Lab's wall; at the − step two pairs cluster; one cluster holds its places;
// [filter]   a category chip keeps the places in it, its main one or an Also (Military: Castle hill), several add up, a section keeps its
//            places; the chips' counts follow the typed words; a category's name finds its Also places ("military").
// MUTATE=1 (or a list: strip, scale, steps, clamp, layout, cluster, also, filter): the thumbnail cap ignored; the 44 pt scale ignored; −
//   and + not 3x and 8x; the centre not kept on the screen; no gap over the strip; no cluster; Also not read; the filter lets everything
//   through. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['strip', 'scale', 'steps', 'clamp', 'layout', 'cluster', 'also', 'filter'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
let lp = fs.readFileSync(path.join(SRC, 'world', 'loupe-plan.js'), 'utf8'), fp = fs.readFileSync(path.join(SRC, 'world', 'find-plan.js'), 'utf8');
const mut = (k, which, a, b, why) => { if (!MUT.includes(k)) return; const src = which === 'lp' ? lp : fp; if (src.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); if (which === 'lp') lp = lp.split(a).join(b); else fp = fp.split(a).join(b); console.log('MUTATION: ' + why) };
mut('strip', 'lp', 'w=Math.min(o.panelW,o.thumbMax*r)', 'w=o.panelW', 'the thumbnail cap is ignored');
mut('scale', 'lp', 'ppm=need>o.ppm?Math.ceil(need/o.ppmStep)*o.ppmStep:o.ppm', 'ppm=o.ppm', 'the 44 pt scale is ignored');
mut('steps', 'lp', 'return[ppm*s[0]/s[1],ppm,Math.min(ppm*s[2]/s[1],o.maxX*map)]', 'return[ppm/2,ppm,ppm*2]', '− and + are not 3x and 8x');
mut('clamp', 'lp', 'x=Math.max(lo,Math.min(hi,fx))', 'x=fx', 'the centre is not kept on the screen');
mut('layout', 'lp', 'lb=st-o.gap', 'lb=st', 'no gap over the strip');
mut('cluster', 'lp', 'return Math.hypot(p.x-k.x,p.y-k.y)<minPt', 'return false', 'no cluster');
mut('also', 'fp', '[p.category].concat(p.also||[])', '[p.category]', 'Also is not read');
mut('filter', 'fp', 'function facetFilter(e,f){if(!f)return true;', 'function facetFilter(e,f){return true;', 'the filter lets everything through');
// the page's own files in one context: the state, the places, the zones' rules and cut, the finder, the loupe's geometry
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, edPart() {}, COMP: {}, T(en, pt) { return { en, pt } }, wordIn(w, l) { return w && w[l] || '' }, TAud(by) { const w = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { w[l + '|' + a] = by[a][l] })); return w }, ph: null, ed: { addEventListener() {} }, ui: {}, LAB: {} };
vm.createContext(cx);
const load = f => vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), cx, { filename: f });
load('core/state.js'); load('world/places.js'); load('world/zone-plan.js');
{ const z = fs.readFileSync(path.join(SRC, 'world', 'zones.js'), 'utf8'), cut = z.indexOf('/* ----- the Editor:'); vm.runInContext(z.slice(0, cut), cx, { filename: 'world/zones.js' }); }
vm.runInContext(fp, cx, { filename: 'world/find-plan.js' }); vm.runInContext(lp, cx, { filename: 'world/loupe-plan.js' });
const D = cx.D, R = cx.LOUPE_RULES, L = cx.SEARCH_LAYOUT, near = (a, b, e) => Math.abs(a - b) <= (e == null ? 0.05 : e), r1 = x => Math.round(x * 10) / 10;
const pl = D.wall.plane, LABW = { w: pl.w / pl.pxcm / 100, h: pl.w / pl.pxcm / 100 * pl.h / pl.w }, REAL = { w: 22.47, h: 1.14 };
const ptsOn = W => D.wall.pois.map(p => ({ id: p.id, x: p.pos.x / pl.w * W.w, y: p.pos.y / pl.h * W.h }));
ok('[setup] the real fixtures: 7 places, the Lab wall ' + r1(LABW.w * 100) / 100 + ' x ' + r1(LABW.h * 100) / 100 + ' m, the rules (160 / 200 pt, 28 pt, 84 pt a metre, 44 pt, 8x, 3x / 5.3x / 8x)',
  D.wall.pois.length === 7 && near(LABW.w, 1.684, 0.001) && R.size === 160 && R.sizeL === 200 && R.gap === 28 && R.ppm === 84 && R.pair === 44 && R.maxX === 8 && R.steps.join() === '3,5.3,8', { LABW, R });

// ---------- [strip] ----------
const sR = cx.stripGeom(REAL), sL = cx.stripGeom(LABW);
ok('[strip] the real wall across 358 pt: ' + r1(sR.h) + ' pt tall, ' + r1(sR.ppm) + ' pt a metre (18.2, 15.9); the Lab\'s wall a ' + Math.round(sL.w) + ' x ' + Math.round(sL.h) + ' pt thumbnail, ' + r1(sL.ppm) + ' pt a metre (93 x 64, 55)',
  near(sR.w, 358, 0.01) && near(sR.h, 18.2) && near(sR.ppm, 15.9) && near(sL.h, 64, 0.01) && Math.round(sL.w) === 93 && near(sL.ppm, 55.1, 0.1), { sR, sL });

// ---------- [loupe] ----------
const scR = cx.loupeScale(REAL, ptsOn(REAL)), vR = cx.loupeView(160, 84, REAL, sR.ppm), stR = cx.loupeSteps(scR.ppm, scR.map), vL200 = cx.loupeView(200, 84, REAL, sR.ppm);
ok('[loupe] the real wall at 84 pt a metre: ' + vR.shown.toFixed(2) + ' m shown, band ' + Math.round(vR.band) + ' pt, margins ' + Math.round(vR.margin) + ' pt, frame ' + Math.round(vR.frame) + ' pt (1.90, 96, 32, 30); its default ' + scR.ppm + ' (the closest pair needs ' + r1(scR.need) + '); − / + ' + stR.map(r1).join(' / ') + '; text L 200 pt: ' + vL200.shown.toFixed(2) + ' m, ' + Math.round(vL200.margin) + ' pt margins',
  near(vR.shown, 1.90, 0.005) && near(vR.band, 96, 0.5) && near(vR.margin, 32, 0.5) && near(vR.frame, 30, 0.5) && scR.ppm === 84 && near(scR.need, 63.7, 0.1) &&
  near(stR[0], 47.7, 0.3) && stR[1] === 84 && near(stR[2], 127, 0.5) && stR[2] <= 8 * sR.ppm + 1e-9 && near(vL200.shown, 2.38, 0.005) && near(vL200.margin, 52, 0.5), { scR, vR, stR, vL200 });

// ---------- [lab] ----------
const scL = cx.loupeScale(LABW, ptsOn(LABW)), pL = ptsOn(LABW), pairsL = [];
for (let i = 0; i < pL.length; i++) for (let j = i + 1; j < pL.length; j++) pairsL.push(Math.hypot(pL[i].x - pL[j].x, pL[i].y - pL[j].y) * scL.ppm);
ok('[lab] the Lab\'s wall: the closest pair (' + Math.round(cx.pairMin(pL) * 100) + ' cm) needs ' + r1(scL.need) + ' pt a metre; the default ' + scL.ppm + ' keeps every pair ' + r1(Math.min(...pairsL)) + ' pt or more apart (44), at ' + r1(scL.ppm / scL.map) + 'x the thumbnail (at most 8x)',
  scL.ppm === 160 && near(scL.need, 156, 1) && Math.min(...pairsL) >= 44 && scL.ppm <= 8 * scL.map, { scL, min: Math.min(...pairsL) });

// ---------- [centre] ----------
const cs = [0, 30, 96, 200, 297, 360, 393].map(fx => cx.loupeCentre(fx, 160, 393)), c2 = [0, 393].map(fx => cx.loupeCentre(fx, 200, 393));
ok('[centre] on a 393 pt phone the 160 pt loupe\'s centre stays in ' + cs.map(c => Math.round(c.x)).join(', ') + ' (96-297); at 200 pt ' + c2.map(c => Math.round(c.x)).join(', ') + ' (116-277); the tail points at the finger (' + cs.map(c => Math.round(c.tail)).join(', ') + ')',
  cs.every(c => c.x >= 96 && c.x <= 297) && cs[3].x === 200 && cs[3].tail === 0 && cs[0].x === 96 && cs[1].tail === -64 && cs[0].tail === -64 && cs[5].tail === 63 && near(c2[0].x, 116, 0) && near(c2[1].x, 277, 0), cs);

// ---------- [layout] ----------
const lU = cx.searchLayout(L, 160, true), lD = cx.searchLayout(L, 160, false), lB = cx.searchLayout(L, 200, true);
ok('[layout] the keyboard up: the strip ' + lU.strip.join('-') + ', the loupe ' + lU.loupe.join('-') + ', ' + lU.room + ' pt above it; down: ' + lD.strip.join('-') + ', ' + lD.loupe.join('-') + '; text L: ' + lB.loupe.join('-') + ', ' + lB.room + ' pt',
  lU.strip.join() === '492,516' && lU.loupe.join() === '304,464' && lU.room === 185 && lD.strip.join() === '794,818' && lD.loupe.join() === '606,766' && lB.loupe.join() === '264,464' && lB.room === 145, { lU, lD, lB });

// ---------- [budget] ----------
const bM = cx.searchHeight(L, 5, false), bM4 = cx.searchHeight(L, 4, false), bL = cx.searchHeight(L, 5, true), bL4 = cx.searchHeight(L, 4, true), b2 = cx.searchHeight(L, 5, false, 128);
ok('[budget] field + chips + rows + strip: ' + bM.need + ' / ' + bM4.need + ' pt at text M, ' + bL.need + ' / ' + bL4.need + ' at text L (5 / 4 rows), under the ' + bM.free + ' free; the two bands would need ' + b2.need,
  bM.need === 372 && bM4.need === 324 && bL.need === 452 && bL4.need === 388 && bM.free === 457 && [bM, bM4, bL, bL4].every(b => b.need <= b.free) && b2.need === 476 && b2.need > b2.free, { bM, bL, b2 });

// ---------- [crop] ----------
const k0 = cx.loupeCrop({ x: 0, y: 0.5 }, 160, 84, REAL), k1 = cx.loupeCrop({ x: REAL.w, y: 0.5 }, 160, 84, REAL), k2 = cx.loupeCrop({ x: 10, y: 0.5 }, 160, 84, REAL), k3 = cx.loupeCrop({ x: 0.84, y: 0.58 }, 160, 160, LABW);
ok('[crop] at the wall\'s left end the crop starts at 0, at its right end it ends there (' + r1(k1.x0 + k1.s) + ' m), mid-wall it is centred; the real wall (1.14 m) keeps its middle in the square (' + k0.y0.toFixed(3) + ' m); the Lab\'s 1 m square inside its wall',
  k0.x0 === 0 && near(k1.x0 + k1.s, REAL.w, 1e-9) && near(k2.x0, 10 - k2.s / 2, 1e-9) && near(k0.y0, (REAL.h - k0.s) / 2, 1e-9) && k3.y0 >= 0 && k3.y0 + k3.s <= LABW.h + 1e-9 && near(k3.s, 1, 1e-9), { k0, k1, k3 });

// ---------- [cluster] ----------
const inPt = ppm => pL.map(p => ({ id: p.id, x: p.x * ppm, y: p.y * ppm })), cl160 = cx.loupeClusters(inPt(160), 44), stL = cx.loupeSteps(scL.ppm, scL.map), clMin = cx.loupeClusters(inPt(stL[0]), 44);
let apart = Infinity; for (let i = 0; i < clMin.length; i++) for (let j = i + 1; j < clMin.length; j++) apart = Math.min(apart, Math.hypot(clMin[i].x - clMin[j].x, clMin[i].y - clMin[j].y));
const once = [].concat(...clMin.map(c => c.ids)).sort().join() === D.wall.pois.map(p => p.id).sort().join();
ok('[cluster] the Lab\'s wall at 160 pt a metre: ' + cl160.length + ' clusters of one (7); at the − step (' + r1(stL[0]) + ' pt a metre) ' + clMin.length + ' clusters (' + clMin.map(c => c.ids.length).join(' + ') + '), each place in one, their badges ' + r1(apart) + ' pt apart or more (44)',
  cl160.length === 7 && cl160.every(c => c.ids.length === 1) && clMin.length > 1 && clMin.length < 7 && once && apart >= 44, { cl160: cl160.length, clMin, apart });

// ---------- [filter] ----------
const secs = vm.runInContext('zoneSections(D.wall.zones)', cx).map(s => ({ id: s.id, name: s.z.name, x0: s.x0, x1: s.x1 }));
const E = cx.findEntriesOf({ places: D.wall.pois, cats: D.wall.cats, plane: D.wall.plane, sections: secs, finds: [], terms: [] });
const q = (s, f) => JSON.parse(JSON.stringify(cx.findQuery(E, s, { kinds: ['place'], n: 99, filter: f }).rows.map(r => r.e.id)));
const all = f => JSON.parse(JSON.stringify(cx.findNear(E, { filter: f }, 99).map(e => e.id)));
const mil = all({ cats: ['category_3'], sec: '' }), eco = all({ cats: ['category_5'], sec: '' }), two = all({ cats: ['category_2', 'category_3'], sec: '' }), cnt0 = cx.findFacetCounts(E, '', {}, 'cats'), cntC = cx.findFacetCounts(E, 'church', {}, 'cats');
const sec4 = secs[secs.length - 1].id, inSec = all({ cats: [], sec: sec4 }), relSec = all({ cats: ['category_2'], sec: sec4 }), word = q('military', null), none = q('castle', { cats: ['category_2'], sec: '' });
ok('[filter] Military keeps ' + mil.join() + ' (its Also); Economic ' + eco.join() + '; Religious + Military add up (' + two.length + '); the last section keeps ' + inSec.join() + ', with Religious ' + relSec.join() + '; counts ' + JSON.stringify(cnt0) + ', for "church" ' + JSON.stringify(cntC) + '; "military" finds ' + word.join() + '; "castle" under Religious finds nothing',
  mil.join() === 'castle_hill' && eco.slice().sort().join() === 'arched_gate,ribeira_palace' && two.length === 4 && inSec.length >= 1 && inSec.every(id => E.find(e => e.id === id).sec === sec4) && relSec.every(id => D.wall.pois.find(p => p.id === id).category === 'category_2') &&
  cnt0.category_1 === 2 && cnt0.category_2 === 3 && cnt0.category_3 === 1 && cnt0.category_5 === 2 && cntC.category_2 === 2 && !cntC.category_1 && word.join() === 'castle_hill' && none.length === 0, { mil, eco, two, inSec, relSec, cnt0, cntC, word, none });

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
