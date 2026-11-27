// test13q (about 1 s, Node only): node tests/test13q.js -> PASS/FAIL per check. Round P10.7w (call 153 c): the Lab's long wall
// (world/long-wall.js), built as the page builds it (vm) from the real places (world/places.js), the zones' cut (world/zones.js,
// world/zone-plan.js) and the loupe's geometry (world/loupe-plan.js).
// [layout]  12 places on a 3840-unit wall (six copies of the 640-unit picture): today's seven, each once, and five copies with their own
//           ids and names; every place, knot and part inside the wall; each one on its painted building (its picture's spot in its copy);
//           every copy holds two; a copy has no card point and its Media here its own ids;
// [pair]    the study's 44 pt rule at the loupe's scale: on the long wall in metres (its photo's scale, 10.1 m), the loupe's default
//           scale puts every pair of places 44 pt apart or more, under its 8x cap;
// [cut]     six sections, one a copy (0-640, 640-1280 ...), their warm names and stories; each section's set holds its two places; the
//           eight finds (ten zones) each inside the copy it was set in, spread over five sections;
// [short]   the short wall built back: today's 7 places, 640 units, 4 sections with their names; the long one built again is the same.
// MUTATE=1 (or a list: shift, pair, cut, short): a place's shapes left behind when it moves; a copy put on another place's spot; the cut
//   into 4; the short wall never built back. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['shift', 'pair', 'cut', 'short'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
let lw = fs.readFileSync(path.join(SRC, 'world', 'long-wall.js'), 'utf8');
const mut = (k, a, b, why) => { if (!MUT.includes(k)) return; if (lw.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); lw = lw.split(a).join(b); console.log('MUTATION: ' + why) };
mut('shift', 'p.pos.x+=dx;(p.world.shapes||[])', 'p.pos.x+=dx;([])', 'a place\'s shapes are left behind when it moves');
mut('pair', '{from:"twin_tower_church",id:"twin_tower_church_w",copy:1', '{from:"twin_tower_church",id:"twin_tower_church_w",copy:3', 'a copy is put on another place\'s spot');
mut('cut', 'zonesCutWall(LONG_WALL.copies,LONG_WALL.names)', 'zonesCutWall(4,LONG_WALL.names)', 'the cut makes 4 sections');
mut('short', 'if(!long){D.wall.pois=sw.pois', 'if(false){D.wall.pois=sw.pois', 'the short wall is never built back');
// the page's files in one context (the DOM's few readers stubbed: the long wall opens as the page does, with no ?wall=short)
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, edPart() {}, COMP: {}, T(en, pt) { return { en, pt } }, wordIn(w, l) { return w && w[l] || '' },
  TAud(by) { const w = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { w[l + '|' + a] = by[a][l] })); return w },
  ph: { offsetWidth: 390, offsetHeight: 844 }, ed: { addEventListener() {} }, document: { addEventListener() {} }, ui: { camZoom: 1.1 }, LAB: {}, location: { search: '' },
  WALLS: { lisbon: { w: 1280, h: 883, img() { return 'tile.jpg' } } }, dev() { return { w: 390, h: 844 } }, Image: function () {}, AGSCENES: [] };
vm.createContext(cx);
const load = f => vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), cx, { filename: f });
load('core/state.js'); load('world/places.js'); load('world/zone-plan.js');
{ const z = fs.readFileSync(path.join(SRC, 'world', 'zones.js'), 'utf8'), cut = z.indexOf('/* ----- the Editor:'); vm.runInContext(z.slice(0, cut), cx, { filename: 'world/zones.js' }); }
load('world/loupe-plan.js'); vm.runInContext(lw, cx, { filename: 'world/long-wall.js' });
const D = cx.D, LW = cx.LONG_WALL, SH = cx.LW_SHORT, pl = D.wall.plane, TILE = LW.tile;
const en = w => w && w.en, byShort = {}; SH.pois.forEach(p => { byShort[p.id] = p });
const pois = D.wall.pois, ids = pois.map(p => p.id);
ok('[setup] the long wall opens by default: ' + LAB() + ', ' + pois.length + ' places on ' + pl.w + ' units (' + LW.copies + ' copies of ' + TILE + '), the short wall kept (7 places, 640 units)',
  cx.LAB.wallLen === 'long' && pl.w === 3840 && LW.copies === 6 && SH.pois.length === 7 && SH.w === 640, { len: cx.LAB.wallLen, w: pl.w });
function LAB() { return cx.LAB.wallLen }

// ---------- [layout] ----------
const inside = (x, y) => x >= 0 && x <= pl.w && y >= 0 && y <= pl.h;
const allIn = pois.every(p => inside(p.pos.x, p.pos.y) && p.world.shapes.every(sh => sh.knots.every(k => inside(k.x, k.y))) && (p.world.parts || []).every(q => (!q.at || inside(q.at.x, q.at.y)) && (!q.box || inside(q.box.x0, q.box.y0) && inside(q.box.x1, q.box.y1))));
const origin = SH.pois.map(p => p.id).every(id => ids.filter(x => x === id).length === 1), copies = LW.places.filter(e => e.from);
ok('[layout] 12 places: today\'s seven once each and five copies with their own ids and names; every place, knot and part inside the wall',
  pois.length === 12 && new Set(ids).size === 12 && origin && copies.length === 5 && copies.every(e => ids.includes(e.id) && en(pois.find(p => p.id === e.id).name) !== en(byShort[e.from].name)) && allIn, { ids, allIn });
// each place on its painted building: its position and its shapes are its source's, moved by its copy's width
const onBuilding = LW.places.every(e => { const p = pois.find(x => x.id === e.id), s = byShort[e.from || e.id], dx = e.copy * TILE;
  return p.pos.x === s.pos.x + dx && p.pos.y === s.pos.y && p.world.shapes.every((sh, i) => sh.knots.every((k, j) => k.x === s.world.shapes[i].knots[j].x + dx && k.y === s.world.shapes[i].knots[j].y)) });
const perCopy = [0, 1, 2, 3, 4, 5].map(k => pois.filter(p => Math.floor(p.pos.x / TILE) === k).length);
ok('[layout] each place on its painted building (its picture\'s spot and shapes, moved by its copy) and every copy holds two: ' + perCopy.join(' '), onBuilding && perCopy.every(n => n === 2), { perCopy });
const cp = pois.filter(p => copies.some(e => e.id === p.id)), useIds = [].concat(...pois.map(p => (p.world.onWall || []).map(u => u.id)));
ok('[layout] a copy carries no card point, keeps its source\'s card, and its Media here have their own ids (no id twice on the wall)',
  cp.every(p => !p.point && p.card === byShort[copies.find(e => e.id === p.id).from].card) && new Set(useIds).size === useIds.length && pois.filter(p => p.point === 'painting').length === 1, { useIds });

// ---------- [pair] ----------
const Wm = { w: pl.w / pl.pxcm / 100, h: pl.w / pl.pxcm / 100 * pl.h / pl.w }, pts = pois.map(p => ({ id: p.id, x: p.pos.x / pl.w * Wm.w, y: p.pos.y / pl.h * Wm.h }));
const sc = cx.loupeScale(Wm, pts), minPt = cx.pairMin(pts) * sc.ppm;
ok('[pair] the 44 pt rule at the loupe\'s scale on the long wall (' + Wm.w.toFixed(1) + ' m): the default ' + sc.ppm + ' pt a metre (under its cap ' + Math.round(8 * sc.map) + ') puts every pair ' + minPt.toFixed(0) + ' pt apart or more',
  Wm.w > 10 && Wm.w < 10.2 && sc.need <= cx.LOUPE_RULES.maxX * sc.map && minPt >= cx.LOUPE_RULES.pair - 1e-9, { ppm: sc.ppm, need: sc.need, map: sc.map, minPt });

// ---------- [cut] ----------
const secs = cx.wallSections(), names = secs.map(s => en(s.z.name)), want = Object.keys(LW.names).map(k => en(LW.names[k]));
ok('[cut] six sections, one a copy (' + secs.map(s => Math.round(s.x0) + '-' + Math.round(s.x1)).join(', ') + '), their warm names and stories',
  secs.length === 6 && secs.every((s, k) => s.x0 === k * TILE && s.x1 === (k + 1) * TILE) && names.join('|') === want.join('|') && secs.every(s => s.z.story && s.z.story['en|fun'] && s.z.story['en|expert']), { names });
const finds = cx.wallFinds(), zs = D.wall.zones.filter(z => z.kind === 'find'), sets = cx.zoneSetsOf(secs, cx.zonePlaces(), finds);
const findIn = zs.every(z => { const k = (LW.finds[z.id] || {}).copy, m = cx.zoneMid(z); return k != null && m.x >= k * TILE && m.x <= (k + 1) * TILE && z.box.x0 === SH.zones.find(o => o.id === z.id).box.x0 + k * TILE });
const findSecs = new Set(finds.map(f => Math.floor(cx.zoneMid(f.home).x / TILE))).size;
ok('[cut] each section\'s set holds its two places; the 8 finds (10 zones) each inside the copy it was set in, spread over ' + findSecs + ' sections',
  sets.every(s => s.places.length === 2) && finds.length === 8 && zs.length === 10 && findIn && findSecs >= 5, { sets: sets.map(s => s.places.join('+')), findSecs });

// ---------- [short] ----------
const long1 = JSON.stringify({ p: D.wall.pois, z: D.wall.zones });
cx.LAB.wallLen = 'short'; cx.longWallApply('short');
const sNames = cx.wallSections().map(s => en(s.z.name)).join('|');
ok('[short] the short wall built back: today\'s 7 places on 640 units, 4 sections (' + sNames + ')',
  D.wall.pois.length === 7 && D.wall.plane.w === 640 && cx.wallSections().length === 4 && sNames === 'Up on the hill|At the castle\'s feet|By the river|Towers and domes' && cx.WALLS.lisbon.copies === 1, { n: D.wall.pois.length, w: D.wall.plane.w, sNames });
cx.LAB.wallLen = 'long'; cx.longWallApply('long');
ok('[short] the long wall built again is the same wall (its places and zones)', JSON.stringify({ p: D.wall.pois, z: D.wall.zones }) === long1 && D.wall.plane.w === 3840 && cx.WALLS.lisbon.copies === 6);

console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
