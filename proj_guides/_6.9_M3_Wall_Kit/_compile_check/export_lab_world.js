// Throwaway: runs the Lab's own world container functions (src/world/world.js: WORLD_DEF, the layers D.app.world / D.wall.world (all
// empty: the code's values), worldRule, worldClassOf, worldSizePx, worldTurn, worldGivesWay,
// worldGivesWayTo, worldBand, worldDistance; src/world/wall-panel.js: wpSpotSolve, wpNear, wpReachPx, wpLineWidth; src/world/labels.js:
// lbHit; read only) in a Node sandbox on fixed scenes, and writes what they answer as Tests/EditMode/LabWorldExpected.cs, so the kit's
// World rules are checked against the Lab itself (WC-W0). The DOM, the camera and the obstacles are the scene's (stubs: a flat frame of
// the phone's size, the wall filling it). Usage: node export_lab_world.js <lab src folder> <kit folder>. Never copied into Unity.
const fs = require('fs'), path = require('path'), vm = require('vm');
const SRC = process.argv[2], KIT = process.argv[3];
const rd = f => fs.readFileSync(path.join(SRC, f), 'utf8');
const world = rd('world/world.js'), panel = rd('world/wall-panel.js'), labels = rd('world/labels.js');
const pick = (src, re, what) => { const m = re.exec(src); if (!m) throw new Error('not found: ' + what); return m[0]; };
const code = [
  pick(labels, /function lbHit\(a,b,g\)\{[^\n]*\}/, 'lbHit'),
  pick(world, /var WORLD_DEF=\{[\s\S]*?object3d:\{[^\n]*\}\};/, 'WORLD_DEF'),
  pick(world, /var WORLD_RULES_DEF=[^\n]*/, 'WORLD_RULES_DEF'),
  pick(world, /function worldCell\([^\n]*/, 'worldCell'),
  pick(world, /function worldLayer\([^\n]*/, 'worldLayer'),
  pick(world, /D\.app\.world=worldLayer\(\);[^\n]*/, 'D.app.world, D.wall.world'),
  pick(world, /var WORLD_CLIENTS=\[[\s\S]*?\}\];/, 'WORLD_CLIENTS'),
  pick(world, /function worldClient\([^\n]*/, 'worldClient'),
  pick(world, /var WORLD_LEVELS=[^\n]*/, 'WORLD_LEVELS'),
  pick(world, /function worldRule\([\s\S]*?g\(WORLD_RULES_DEF\)\}/, 'worldRule'),
  pick(world, /function worldClassOf\(key,from\)\{[\s\S]*?line_cm\}\}/, 'worldClassOf'),
  pick(world, /function worldClamp\([\s\S]*?return px\}/, 'worldClamp'),
  pick(world, /var WORLD_CLASSES=\[[\s\S]*?\}\];/, 'WORLD_CLASSES'),
  pick(world, /var WORLD_LADDER=[^\n]*/, 'WORLD_LADDER'),
  pick(world, /function worldGivesWay\(a,b\)\{[^\n]*\}/, 'worldGivesWay'),
  pick(world, /function worldGivesWayTo\(a\)\{[\s\S]*?\.join\(", "\)\}/, 'worldGivesWayTo'),
  pick(world, /var WORLD_FOV_DEG=\d+;/, 'WORLD_FOV_DEG'),
  pick(world, /function worldSizeFrac\([^\n]*/, 'worldSizeFrac'),
  pick(world, /function worldSizePx\([^\n]*/, 'worldSizePx'),
  pick(world, /function worldTurn\([^\n]*/, 'worldTurn'),
  pick(world, /function worldDistance\(\)\{[^\n]*/, 'worldDistance'),
  pick(world, /var WORLD_CONTROLS=[^\n]*/, 'WORLD_CONTROLS'),
  pick(world, /var WC_CACHE=[^\n]*/, 'WC_CACHE'),
  pick(world, /function worldControls\(\)\{[^\n]*/, 'worldControls'),
  pick(world, /var WORLD_LOW_SHARE=[^\n]*/, 'WORLD_LOW_SHARE'),
  pick(world, /function worldBand\(o\)\{[\s\S]*?:r\}/, 'worldBand'),
  pick(panel, /var WP_SIDES=[^\n]*/, 'WP_SIDES'),
  pick(panel, /function wpNear\([^\n]*/, 'wpNear'),
  pick(panel, /function wpSpotSolve\([\s\S]*?return best\?Object\.assign\(best,\{A:A\}\):null\}/, 'wpSpotSolve'),
  pick(panel, /function wpReachPx\(c\)\{[^\n]*/, 'wpReachPx'),
  pick(panel, /function wpLineWidth\(\)\{[^\n]*/, 'wpLineWidth'),
  pick(panel, /var WP_FIT_STEP=[^\n]*/, 'WP_FIT_STEP'),
  pick(panel, /function wpSpotFit\([\s\S]*?return null\}/, 'wpSpotFit'),
  pick(panel, /function tcpPath\([\s\S]*?,24\)\}/, 'tcpPath'), pick(panel, /function tcpBez\([^\n]*/, 'tcpBez'),
  pick(panel, /function tcpCoil\([\s\S]*?return out\}/, 'tcpCoil'),
].join('\n');

// ----- the sandbox: the phone's size, a stub DOM of rectangles, a flat camera -----
const W = 390, H = 844;
let clock = 0;
const el = r => ({ r, getClientRects: () => (r ? [1] : []) });
const ctx = { Math, Object, Array, performance: { now: () => (clock += 100) }, LAB: {}, D: { app: {}, wall: { plane: { w: W, h: H, pxcm: 1 } } },
  ph: { offsetWidth: W, offsetHeight: H, rows: {}, bar: null, ctrl: [],
    querySelector(sel) { const r = sel === '.mainc .mn-bar' ? this.bar : this.rows[sel]; return r ? el(r) : null; },
    querySelectorAll() { return this.ctrl.map(el); } },
  phRect: e => e.r, themeVar: n => ({ '--ts-space-2': '8', '--ts-space-4': '16' }[n] || ''), camGeom: () => ({ ox: 0, oy: 0, dw: W, dh: H }),
  camFlat: () => true, camProject: (x, y) => ({ x: x * 0.9 + 20, y: y * 0.9 + 30, behind: y > 720 }), modelWallCm: () => 1, wpObstacles: () => [],
  getPath: p => p.split('.').slice(1).reduce((o, k) => (o == null ? undefined : o[k]), ctx.D) };
vm.createContext(ctx);
vm.runInContext(code, ctx);

const n = v => (v === null || v === undefined ? 'null' : (Math.round(v * 1e6) / 1e6).toString());
const q = s => (s === null || s === undefined ? 'null' : '"' + s + '"');
const R = r => '[' + [r.l, r.t, r.w, r.h].join(',') + ']';
const arr = r => 'new double[] { ' + r.join(', ') + ' }';
const L = [];
const out = (...a) => L.push(...a);

// ----- 1 · the class table (WORLD_DEF under the container's empty layers: worldClassOf by class), the 3D object's (WP-69) included -----
const rows = ['panel', 'azu', 'marker', 'label', 'line', 'patch', 'object3d'].map(k => {
  const w = ctx.worldClassOf(k), z = w.size || {};
  return `            new ClassRow { Key = ${q(k)}, Turn = ${q(w.turn.mode)}, Cap = ${n(w.turn.mode === 'cap' ? w.turn.cap : null)}, Cm = ${n(z.cm)}, Min = ${n(z.min)}, MinUnit = ${q(z.min_u)}, ` +
    `Max = ${n(z.max)}, MaxUnit = ${q(z.max_u)}, Hide = ${q(w.hide)}, LineCm = ${n(k === 'panel' || k === 'object3d' ? w.line_cm : null)} },`;
});
const names = ctx.WORLD_CLASSES.map(c => `            new[] { ${q(c.key)}, ${q(c.name)}, ${q(c.who)} },`);

// ----- 2 · sizes: every class at distances and two screen widths; a marker also with a level's own cm -----
const sizes = [];
const dists = [0.05, 0.3, 0.8, 1, 1.2, 1.5, 2, 2.4, 4, 10], widths = [390, 834];
['panel', 'azu', 'marker', 'label', 'line', 'patch'].forEach(k => widths.forEach(Wd => dists.forEach(d =>
  sizes.push([k, null, d, Wd, ctx.worldSizePx(k, d, Wd)]))));
[3, 8, 20].forEach(cm => {
  const keep = ctx.WORLD_DEF.marker.size.cm; ctx.WORLD_DEF.marker.size.cm = cm;
  widths.forEach(Wd => [0.5, 1, 2, 5].forEach(d => sizes.push(['marker', cm, d, Wd, ctx.worldSizePx('marker', d, Wd)])));
  ctx.WORLD_DEF.marker.size.cm = keep;
});

// ----- 3 · turns -----
const turns = [];
['panel', 'azu', 'marker', 'label', 'line', 'patch'].forEach(k => [-90, -60, -45, -30, 0, 15, 20, 30, 45, 60, 90].forEach(y => turns.push([k, y, ctx.worldTurn(y, k)])));
const cap0 = ctx.D.wall.world.turn.cap;
[0, 20, 45, 90].forEach(c => { ctx.D.wall.world.turn.cap = c; [-60, 0, 20, 45, 60].forEach(y => turns.push(['panel@' + c, y, ctx.worldTurn(y, 'panel')])); });
ctx.D.wall.world.turn.cap = cap0;

// ----- 4 · the band: the screen, its top rows, its bar, its open controls -----
const bar = (w, h, y) => ({ l: 0, t: y, w, h });
const BANDS = [
  // name, W, H, top rows {sel: rect}, bar rect or null, open controls
  ['phone_portrait_plain', 390, 844, {}, null, []],
  ['phone_notch_status_dock', 390, 844, { '.ts-sysdock--top': { l: 0, t: 0, w: 390, h: 47 } }, null, []],
  ['phone_search_on_top', 390, 844, { '.mainc .mn-top': { l: 16, t: 16, w: 358, h: 48 } }, null, []],
  ['phone_notch_and_search', 390, 844, { '.ts-sysdock--top': { l: 0, t: 0, w: 390, h: 47 }, '.mainc .mn-top': { l: 16, t: 55, w: 358, h: 48 } }, null, []],
  ['phone_nav_bar', 390, 844, { '.mainc .mn-top': { l: 16, t: 55, w: 358, h: 48 } }, bar(390, 64, 780), []],
  ['phone_route_strip_search_bar', 390, 844, { '.mainc .mn-top': { l: 16, t: 55, w: 358, h: 48 }, '.wstrip': { l: 16, t: 111, w: 358, h: 40 } }, bar(390, 64, 780), []],
  ['phone_half_sheet', 390, 844, { '.mainc .mn-top': { l: 16, t: 55, w: 358, h: 48 } }, bar(390, 64, 780), [{ l: 0, t: 422, w: 390, h: 422 }]],
  ['phone_mini', 390, 844, { '.mainc .mn-top': { l: 16, t: 55, w: 358, h: 48 } }, bar(390, 64, 780), [{ l: 12, t: 640, w: 366, h: 132 }]],
  ['phone_popover_high_ignored', 390, 844, { '.mainc .mn-top': { l: 16, t: 55, w: 358, h: 48 } }, bar(390, 64, 780), [{ l: 20, t: 120, w: 300, h: 200 }]],
  ['phone_two_controls_the_lowest_wins', 390, 844, {}, bar(390, 64, 780), [{ l: 12, t: 640, w: 366, h: 132 }, { l: 0, t: 500, w: 390, h: 344 }]],
  ['phone_sheet_taller_than_the_screen', 390, 844, { '.mainc .mn-top': { l: 16, t: 55, w: 358, h: 48 } }, null, [{ l: 0, t: 60, w: 390, h: 784 }]],
  ['phone_landscape_rail', 844, 390, { '.mainc .mn-top': { l: 16, t: 16, w: 358, h: 48 } }, { l: 764, t: 0, w: 80, h: 390 }, []],
  ['phone_landscape_rail_and_mini', 844, 390, { '.mainc .mn-top': { l: 16, t: 16, w: 358, h: 48 } }, { l: 764, t: 0, w: 80, h: 390 }, [{ l: 200, t: 250, w: 360, h: 140 }]],
  ['tablet_portrait', 834, 1194, { '.ts-sysdock--top': { l: 0, t: 0, w: 834, h: 24 }, '.mainc .mn-top': { l: 24, t: 32, w: 786, h: 56 } }, bar(834, 72, 1122), []],
  ['tablet_portrait_mini', 834, 1194, { '.mainc .mn-top': { l: 24, t: 32, w: 786, h: 56 } }, bar(834, 72, 1122), [{ l: 187, t: 900, w: 460, h: 200 }]],
  ['tablet_landscape_rail', 1194, 834, { '.mainc .mn-top': { l: 24, t: 24, w: 786, h: 56 } }, { l: 1100, t: 0, w: 94, h: 834 }, []],
  ['tablet_landscape_half_sheet', 1194, 834, { '.mainc .mn-top': { l: 24, t: 24, w: 786, h: 56 } }, { l: 1100, t: 0, w: 94, h: 834 }, [{ l: 297, t: 480, w: 600, h: 354 }]],
  ['tiny_screen_band_never_inverts', 390, 300, { '.mainc .mn-top': { l: 16, t: 16, w: 358, h: 48 } }, bar(390, 64, 236), [{ l: 0, t: 120, w: 390, h: 180 }]],
];
const bandOut = {};
BANDS.forEach(([name, Wd, Hd, top, br, ctl]) => {
  ctx.ph.offsetWidth = Wd; ctx.ph.offsetHeight = Hd; ctx.ph.rows = top; ctx.ph.bar = br; ctx.ph.ctrl = ctl; clock += 1000;
  const b = ctx.worldBand(); bandOut[name] = b;
  console.log('band ' + name + ': ' + [b.x0, b.y0, b.x1, b.y1, b.foot].join(' '));
});
ctx.ph.offsetWidth = W; ctx.ph.offsetHeight = H; ctx.ph.rows = {}; ctx.ph.bar = null; ctx.ph.ctrl = [];

// ----- 5 · the spot: the solver on scenes in the flat frame; the band is a scene's above -----
const own = (x, y, w, h) => ({ x: x - w / 2, y: y - h / 2, w, h, own: true });
const mk = (x, y) => ({ x: x - 24, y: y - 24, w: 48, h: 48 });
const B = 'phone_nav_bar';
// name, band, anchor, own box, obstacles, w, h, look {place, gap, inset, only, near [x,y]}, maxPx, prev, project, ownCb {box, sides}
const SPOTS = [
  ['free_wall', B, [195, 420], own(195, 420, 40, 30), [], 234, 160, {}, 120, null, false, null],
  ['free_wall_sticky_left', B, [195, 420], own(195, 420, 40, 30), [], 160, 90, {}, 120, 'l', false, null],
  ['marker_on_the_right', B, [195, 420], own(195, 420, 40, 30), [mk(300, 420)], 160, 90, {}, 120, null, false, null],
  ['markers_both_sides', B, [195, 420], own(195, 420, 40, 30), [mk(300, 420), mk(90, 420)], 160, 90, {}, 120, null, false, null],
  ['tag_above', B, [195, 420], own(195, 420, 40, 30), [], 160, 90, { place: 'above' }, 120, null, false, null],
  ['tag_below', B, [195, 420], own(195, 420, 40, 30), [], 160, 90, { place: 'below' }, 120, null, false, null],
  ['near_the_right_edge', B, [350, 420], own(350, 420, 40, 30), [], 160, 90, {}, 120, null, false, null],
  ['under_the_search', B, [195, 150], own(195, 150, 40, 30), [], 160, 90, {}, 120, null, false, null],
  ['look_gap_40', B, [195, 420], own(195, 420, 40, 30), [], 160, 90, { gap: 40 }, 120, null, false, null],
  ['inset_12', B, [195, 420], own(195, 420, 40, 30), [], 160, 90, { inset: 12 }, 120, null, false, null],
  ['inset_near_the_edge', B, [350, 420], own(350, 420, 40, 30), [], 160, 90, { inset: 24 }, 120, null, false, null],
  ['only_below', B, [195, 420], own(195, 420, 40, 30), [], 160, 90, { only: 'b' }, 120, null, false, null],
  ['only_left_blocked', B, [195, 420], own(195, 420, 40, 30), [{ x: 20, y: 380, w: 150, h: 100 }], 160, 90, { only: 'l' }, 120, null, false, null],
  ['near_a_kept_box', B, [195, 420], own(195, 420, 40, 30), [], 160, 90, { near: [230, 380] }, 120, null, false, null],
  ['near_pushed_by_a_marker', B, [195, 420], own(195, 420, 40, 30), [mk(300, 380)], 160, 90, { near: [230, 380] }, 120, null, false, null],
  ['small_float', B, [195, 420], own(195, 420, 40, 30), [], 110, 60, {}, 120, null, false, null],
  ['small_float_sticky_right', B, [195, 420], own(195, 420, 40, 30), [], 110, 60, {}, 120, 'r', false, null],
  ['a_big_place', B, [195, 420], own(195, 420, 300, 200), [], 160, 90, {}, 200, null, false, null],
  ['a_big_place_short_line', B, [195, 420], own(195, 420, 300, 200), [], 160, 90, {}, 60, null, false, null],
  ['boxed_in', B, [195, 420], own(195, 420, 40, 30), [mk(195, 330), mk(195, 510), mk(80, 420), mk(310, 420), mk(110, 340), mk(280, 340), mk(110, 500), mk(280, 500)], 160, 90, {}, 120, null, false, null],
  ['only_a_corner_free', B, [195, 420], own(195, 420, 40, 30), [mk(300, 420), mk(90, 420), mk(195, 320), mk(195, 520)], 110, 60, {}, 120, null, false, null],
  ['the_guide_button_and_a_model', B, [195, 600], own(195, 600, 40, 30), [{ x: 300, y: 690, w: 74, h: 74 }, { x: 20, y: 520, w: 120, h: 160 }], 160, 90, {}, 140, null, false, null],
  ['sticky_bottom_when_it_fits', B, [195, 420], own(195, 420, 40, 30), [mk(300, 420)], 160, 90, {}, 120, 'b', false, null],
  ['sticky_side_no_longer_fits', B, [195, 420], own(195, 420, 40, 30), [mk(300, 420)], 160, 90, {}, 140, 'r', false, null],
  ['own_feet_block_the_top', B, [195, 420], own(195, 420, 40, 30), [], 160, 90, {}, 120, null, false, { box: [100, 290, 190, 120], sides: ['t', 'tl', 'tr'] }],
  ['own_feet_on_the_top_side_only', B, [195, 420], own(195, 420, 40, 30), [], 160, 90, {}, 120, null, false, { box: [100, 290, 190, 120], sides: ['t'] }],
  ['inset_blocks_the_only_side', B, [195, 240], own(195, 240, 40, 30), [], 160, 90, { only: 't', inset: 24 }, 120, null, false, null],
  ['no_inset_the_only_side_fits', B, [195, 240], own(195, 240, 40, 30), [], 160, 90, { only: 't' }, 120, null, false, null],
  ['tag_above_no_room', B, [195, 150], own(195, 150, 40, 30), [], 160, 90, { place: 'above' }, 120, null, false, null],
  ['tag_below_no_room', B, [195, 700], own(195, 700, 40, 30), [], 160, 90, { place: 'below' }, 120, null, false, null],
  ['half_sheet_band', 'phone_half_sheet', [195, 330], own(195, 330, 40, 30), [], 160, 90, {}, 120, null, false, null],
  ['half_sheet_band_marker_under', 'phone_half_sheet', [195, 500], own(195, 500, 40, 30), [], 160, 90, {}, 160, null, false, null],
  ['mini_band_low_marker', 'phone_mini', [195, 560], own(195, 560, 40, 30), [], 160, 90, {}, 120, null, false, null],
  ['notch_band_high_marker', 'phone_notch_and_search', [195, 130], own(195, 130, 40, 30), [], 160, 90, {}, 120, null, false, null],
  ['landscape_rail_right_marker', 'phone_landscape_rail', [700, 200], own(700, 200, 40, 30), [], 160, 90, {}, 120, null, false, null],
  ['projected_in_view', B, [195, 420], own(195, 420, 40, 30), [], 160, 90, {}, 120, null, true, null],
  ['projected_corners_behind', B, [195, 640], own(195, 640, 40, 30), [], 160, 90, {}, 160, null, true, null],
  ['projected_sticky_top', B, [195, 420], own(195, 420, 40, 30), [], 160, 90, {}, 120, 't', true, null],
];
const spots = SPOTS.map(([name, bn, a, o, obs, w, h, look, maxPx, prev, proj, ocb]) => {
  const b = bandOut[bn];
  ctx.worldBand = () => b; ctx.wpObstacles = () => [o].concat(obs); ctx.camFlat = () => !proj;
  const lk = { place: look.place || 'auto', gap: look.gap || 0, inset: look.inset || 0 };
  if (look.only) lk.only = look.only;
  if (look.near) lk.near = { x: look.near[0], y: look.near[1] };
  const cb = ocb ? (bx, k) => (ocb.sides.indexOf(k) >= 0 ? [{ x: ocb.box[0], y: ocb.box[1], w: ocb.box[2], h: ocb.box[3] }] : []) : null;
  const r = ctx.wpSpotSolve({ pos: { x: a[0], y: a[1] } }, w, h, lk, maxPx, prev, cb);
  console.log(name + ': ' + (r ? r.side + ' ' + n(r.b.x) + ',' + n(r.b.y) + ' len ' + n(r.len) + ' sc ' + n(r.sc) : 'none: docked'));
  return `            new SpotScene { Name = ${q(name)}, Band = ${q(bn)}, Ax = ${a[0]}, Ay = ${a[1]}, W = ${w}, H = ${h}, Place = ${q(lk.place)}, Gap = ${lk.gap}, ` +
    `Inset = ${lk.inset}, Only = ${q(look.only || null)}, Near = ${look.near ? arr(look.near) : 'null'}, MaxPx = ${maxPx}, Prev = ${q(prev)}, Project = ${proj},\n` +
    `                Own = ${arr([o.x, o.y, o.w, o.h].map(n))}, Obstacles = { ${obs.map(r => arr([r.x, r.y, r.w, r.h].map(n))).join(', ')} },\n` +
    `                OwnBox = ${ocb ? arr(ocb.box) : 'null'}, OwnSides = ${ocb ? 'new[] { ' + ocb.sides.map(q).join(', ') + ' }' : 'null'},\n` +
    `                Side = ${r ? q(r.side) + ', X = ' + n(r.b.x) + ', Y = ' + n(r.b.y) + ', Len = ' + n(r.len) + ', Score = ' + n(r.sc) : 'null'} },`;
});

// ----- 6 · the scale: reach, line width, distance -----
ctx.camFlat = () => true;
const scales = [];
[[1, 390, 390, 60], [0.5, 390, 390, 60], [1, 390, 390, 20], [2, 800, 390, 30], [1.6, 600, 800, 45], [1, 390, 390, 0]].forEach(([upc, dw, pw, line]) => {
  ctx.camGeom = () => ({ ox: 0, oy: 0, dw, dh: H }); ctx.D.wall.plane.w = pw; ctx.modelWallCm = () => upc; ctx.D.card = { onWall: { world: { line_cm: line } } };
  const pxcm = upc * dw / pw;
  scales.push(`            new ScaleCase { Kind = "reach", UnitsPerCm = ${n(upc)}, FrameW = ${dw}, PlaneW = ${pw}, LineCm = ${n(line)}, PxPerCm = ${n(pxcm)}, Reach = ${n(ctx.wpReachPx())}, ` +
    `Distance = ${n(ctx.worldDistance())}, DistanceW = ${n(ctx.ph.offsetWidth)} },`);
  [[0.4, 1], [0.4, 3], [2, 1], [0.1, 1.5], [10, 1]].forEach(([cm, mn]) => {
    ctx.WORLD_DEF.line.size.cm = cm; ctx.WORLD_DEF.line.size.min = mn;
    scales.push(`            new ScaleCase { Kind = "width", UnitsPerCm = ${n(upc)}, FrameW = ${dw}, PlaneW = ${pw}, LineCm = ${n(cm)}, Min = ${n(mn)}, PxPerCm = ${n(pxcm)}, Width = ${n(ctx.wpLineWidth())} },`);
  });
});

// ----- 7 · the ladder -----
const keys = ['panel', 'azu', 'marker', 'label', 'line', 'patch', 'nothing'];
const ladder = [];
keys.forEach(a => keys.forEach(b => ladder.push(`            new[] { ${q(a)}, ${q(b)}, ${ctx.worldGivesWay(a, b)} ? "yes" : "no" },`)));
const to = keys.slice(0, 6).map(k => `            new[] { ${q(k)}, ${q(ctx.worldGivesWayTo(k))} },`);

// ----- the file -----
// ----- 5b · the fit ladder (WP-68): every obstacle, the soft ones giving way, shrunk down to the floor -----
const soft = (x, y) => Object.assign(mk(x, y), { soft: true });
// name, band, anchor, own box, obstacles (soft marked), w, h, maxPx, floorW
const FITS = [
  ['fit_room', B, [195, 420], own(195, 420, 40, 30), [], 234, 160, 120, 78],
  ['fit_soft_give_way', B, [195, 420], own(195, 420, 40, 30), [soft(195, 330), soft(195, 510), soft(80, 420), soft(310, 420), soft(110, 340), soft(280, 340), soft(110, 500), soft(280, 500)], 160, 90, 120, 78],
  ['fit_hard_boxed_in', B, [195, 420], own(195, 420, 40, 30), [mk(195, 330), mk(195, 510), mk(80, 420), mk(310, 420), mk(110, 340), mk(280, 340), mk(110, 500), mk(280, 500)], 160, 90, 120, 78],
  ['fit_shrink_tablet_place', B, [195, 420], own(195, 420, 300, 200), [], 234, 336, 200, 78],
  ['fit_shrink_to_the_floor', B, [195, 420], own(195, 420, 300, 200), [], 234, 336, 200, 220],
  ['fit_wide_panel_narrow_band', 'phone_half_sheet', [195, 300], own(195, 300, 40, 30), [], 300, 200, 160, 78],
];
const fits = FITS.map(([name, bn, a, o, obs, w, h, maxPx, floor]) => {
  const b = bandOut[bn];
  ctx.worldBand = () => b; ctx.wpObstacles = () => [o].concat(obs); ctx.camFlat = () => true;
  const r = ctx.wpSpotFit({ pos: { x: a[0], y: a[1] } }, w, h, { place: 'auto', gap: 32, inset: 0 }, maxPx, null, null, floor);
  console.log(name + ': ' + (r ? r.tier + ' k ' + n(r.k) + ' ' + r.side + ' ' + n(r.b.x) + ',' + n(r.b.y) : 'none'));
  return `            new FitScene { Name = ${q(name)}, Band = ${q(bn)}, Ax = ${a[0]}, Ay = ${a[1]}, W = ${w}, H = ${h}, MaxPx = ${maxPx}, Floor = ${floor}, ` +
    `Own = ${arr([o.x, o.y, o.w, o.h].map(n))}, Hard = { ${obs.filter(r => !r.soft).map(r => arr([r.x, r.y, r.w, r.h].map(n))).join(', ')} }, ` +
    `Soft = { ${obs.filter(r => r.soft).map(r => arr([r.x, r.y, r.w, r.h].map(n))).join(', ')} },\n` +
    `                Tier = ${r ? q(r.tier) + ', K = ' + n(r.k) + ', Side = ' + q(r.side) + ', X = ' + n(r.b.x) + ', Y = ' + n(r.b.y) + ', BoxW = ' + n(r.b.w) + ', BoxH = ' + n(r.b.h) : 'null'} },`;
});

// ----- 5c · the line's points (WP-59): tcpPath, tcpCoil from the anchor's centre to the body's -----
const LINES = [['straight', [100, 300], [260, 180], 1], ['string', [100, 300], [260, 180], 1], ['pencil', [0, 0], [100, 0], 1], ['string', [50, 700], [300, 120], 1.25],
  ['spring', [100, 300], [260, 180], 1], ['rod', [10, 10], [40, 400], 1]];
const lines = LINES.map(([kind, a, e, s]) => {
  const A = { x: a[0], y: a[1] }, E = { x: e[0], y: e[1] }, base = ctx.tcpPath(A, E, kind, s), pts = kind === 'spring' ? ctx.tcpCoil(base, s) : base;
  return `            new LineScene { Kind = ${q(kind)}, A = ${arr(a)}, E = ${arr(e)}, S = ${s}, Pts = ${arr(pts.reduce((o, p) => o.concat([n(p.x), n(p.y)]), []))} },`;
});

const lit = o => o;
out('using System.Collections.Generic;', '', 'namespace TileStories.Editor.Tests', '{',
  '    // GENERATED by _compile_check/export_lab_world.js: what the Lab\'s own world container functions answer (world.js, wall-panel.js,',
  '    // labels.js) on fixed scenes: the class table, sizes, turns, bands, free-side spots, the scale and the ladder. Do not edit by hand.',
  '    public static class LabWorldExpected', '    {',
  '        public sealed class ClassRow { public string Key, Turn, MinUnit, MaxUnit, Hide; public double? Cap, Cm, Min, Max, LineCm; }',
  '        public sealed class SizeCase { public string Class; public double? Cm; public double D, W, Px; }',
  '        public sealed class TurnCase { public string Class; public double Yaw; public double? Turn; }',
  '        public sealed class BandScene { public string Name; public double W, H, X0, Y0, X1, Y1, Foot; public List<double[]> Top = new List<double[]>(); public double[] Bar; public List<double[]> Controls = new List<double[]>(); }',
  '        public sealed class SpotScene',
  '        {',
  '            public string Name, Band, Place, Prev, Only, Side;',
  '            public double Ax, Ay, W, H, Gap, Inset, MaxPx, X, Y, Len, Score;',
  '            public bool Project;',
  '            public double[] Own, Near, OwnBox;',
  '            public string[] OwnSides;',
  '            public List<double[]> Obstacles = new List<double[]>();',
  '        }',
  '        public sealed class FitScene { public string Name, Band, Tier, Side; public double Ax, Ay, W, H, MaxPx, Floor, K, X, Y, BoxW, BoxH; public double[] Own; public List<double[]> Hard = new List<double[]>(), Soft = new List<double[]>(); }',
  '        public sealed class LineScene { public string Kind; public double[] A, E, Pts; public double S; }',
  '        public sealed class ScaleCase { public string Kind; public double UnitsPerCm, FrameW, PlaneW, LineCm, Min, PxPerCm, Reach, Distance, DistanceW, Width; }', '',
  '        // The flat frame\'s projection the "projected" spots use: x * 0.9 + 20, y * 0.9 + 30, behind when y > 720',
  '        public const double ProjectScale = 0.9, ProjectX = 20, ProjectY = 30, BehindAboveY = 720;', '',
  '        public static readonly ClassRow[] Classes = new[]', '        {', ...rows, '        };', '',
  '        public static readonly string[][] ClassNames = new[]', '        {', ...names, '        };', '',
  '        public static List<SizeCase> Sizes() => new List<SizeCase>', '        {',
  ...sizes.map(s => `            new SizeCase { Class = ${q(s[0])}, Cm = ${n(s[1])}, D = ${s[2]}, W = ${s[3]}, Px = ${n(s[4])} },`), '        };', '',
  '        public static List<TurnCase> Turns() => new List<TurnCase>', '        {',
  ...turns.map(t => `            new TurnCase { Class = ${q(t[0])}, Yaw = ${t[1]}, Turn = ${n(t[2])} },`), '        };', '',
  '        public static List<BandScene> Bands() => new List<BandScene>', '        {');
BANDS.forEach(([name, Wd, Hd, top, br, ctl]) => {
  const b = bandOut[name];
  out(`            new BandScene { Name = ${q(name)}, W = ${Wd}, H = ${Hd}, Top = { ${Object.keys(top).map(k => arr([top[k].l, top[k].t, top[k].w, top[k].h])).join(', ')} }, ` +
    `Bar = ${br ? arr([br.l, br.t, br.w, br.h]) : 'null'}, Controls = { ${ctl.map(c => arr([c.l, c.t, c.w, c.h])).join(', ')} },`,
    `                X0 = ${n(b.x0)}, Y0 = ${n(b.y0)}, X1 = ${n(b.x1)}, Y1 = ${n(b.y1)}, Foot = ${n(b.foot)} },`);
});
out('        };', '', '        public static List<SpotScene> Spots() => new List<SpotScene>', '        {', ...spots, '        };', '',
  '        public static List<FitScene> Fits() => new List<FitScene>', '        {', ...fits, '        };', '',
  '        public static List<LineScene> Lines() => new List<LineScene>', '        {', ...lines, '        };', '',
  '        public static List<ScaleCase> Scales() => new List<ScaleCase>', '        {', ...scales, '        };', '',
  '        // a, b, whether a gives way to b ("yes" / "no")', '        public static readonly string[][] Ladder = new[]', '        {', ...ladder, '        };', '',
  '        public static readonly string[][] GivesWayTo = new[]', '        {', ...to, '        };', '    }', '}', '');
fs.writeFileSync(path.join(KIT, 'Tests/EditMode/LabWorldExpected.cs'), L.join('\n'));
console.log('sizes ' + sizes.length + ', turns ' + turns.length + ', bands ' + BANDS.length + ', spots ' + SPOTS.length + ', fits ' + FITS.length + ', lines ' + LINES.length + ', scales ' + scales.length);
