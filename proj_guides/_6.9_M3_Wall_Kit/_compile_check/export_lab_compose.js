// Throwaway: runs the Lab's own On-tap composer (src/world/on-tap-compose.js, whole, in a Node sandbox with stubs for the page; read only)
// and the frame guard (src/core/effects.js frameGuardStep, effectGuardForm, EFFECT_GUARD_ORDER), and writes what they answer as
// Tests/EditMode/LabComposeExpected.cs, so OnTapComposeRule, OnTapRouteRule, OnTapArcRule and EffectGuardRule are checked against the
// Lab itself: the registries and recipes as data, a digest of every Body x Buttons place x Line x Sub-buttons x Layers resolved on the
// Plaque and the Balloon bunch at 390 and 844 pt (test15n [compose]), the named warnings, the line's points on fixed scenes, the arc's
// discs, the guard's steps. Usage: node export_lab_compose.js <lab src folder> <kit folder>. Never copied into Unity.
const fs = require('fs'), path = require('path'), vm = require('vm'), crypto = require('crypto');
const SRC = process.argv[2], KIT = process.argv[3];
const compSrc = fs.readFileSync(path.join(SRC, 'world/on-tap-compose.js'), 'utf8'), fx = fs.readFileSync(path.join(SRC, 'core/effects.js'), 'utf8');
const pick = (src, re, what) => { const m = re.exec(src); if (!m) throw new Error('not found: ' + what); return m[0]; };
const nop = () => {};
const ctx = { Math, JSON, Object, Array, String, Number, D: { app: { onTap: {} } }, ui: { tap: null }, TAP_ROW_MAX: 5,
  scopeDeclare: nop, scopeFull: (p, v) => [], on: nop, ph: { addEventListener: nop, offsetWidth: 390, classList: { contains: () => false } },
  document: { addEventListener: nop }, performance: { now: () => 0 }, themeVar: () => '', favOn: () => false, actionRole: () => '',
  compHtml: () => '', uiIcon: () => '', esc: x => x, TXT: x => x };
vm.createContext(ctx);
vm.runInContext(compSrc, ctx);
vm.runInContext([pick(fx, /var EFFECT_GUARD_ORDER=[^\n]*/, 'EFFECT_GUARD_ORDER'),
  pick(fx, /function frameGuardStep\([\s\S]*?return o\}/, 'frameGuardStep'),
  pick(fx, /function effectGuardForm\([^\n]*/, 'effectGuardForm')].join('\n'), ctx);
const R = s => vm.runInContext(s, ctx);
const PARTS = R('TAP_PARTS'), ORDER = R('TAP_PART_ORDER'), RECIPES = R('TAP_RECIPES'), DECL = R('TAP_DECL');
const resolve = (r, o, w) => R('tapComposeResolve')(r, o, { width: w });
const q = s => s == null ? 'null' : '"' + String(s).replace(/\\/g, '\\\\').replace(/"/g, '\\"') + '"';
const n = v => (Math.round(v * 1e6) / 1e6).toString();
const needStr = x => x.env ? x.env + '>=' + x.min : x.part + (x.not ? '!' + x.not.join(',') : '=' + x.in.join(','));

// the digest: every combination on both recipes and both widths, in the C# test's order
const opt = k => PARTS[k].opts.map(o => o.key);
let h = 2166136261 >>> 0, count = 0; const warnCount = {};
const feed = s => { for (let i = 0; i < s.length; i++) { h ^= s.charCodeAt(i); h = Math.imul(h, 16777619) >>> 0; } };
for (const recipe of ['plaque', 'balloon']) for (const width of [390, 844]) for (const body of opt('body')) for (const place of opt('place'))
  for (const line of opt('line')) for (const sub of opt('sub')) for (const layers of opt('layers')) {
    const x = resolve(recipe, { body, place, line, sub, layers }, width);
    feed(recipe + '|' + width + '|' + ORDER.map(k => x.plan[k]).join(',') + '|' + x.warns.map(w => w.text).join(';') + '\n'); count++;
    x.warns.forEach(w => warnCount[w.text] = (warnCount[w.text] || 0) + 1);
  }

// the named warnings (test15n [fallback])
const named = [['balloon', { line: 'none' }, 390], ['plaque', { place: 'arc', marker: 'hide' }, 390], ['constellation', {}, 390], ['plaque', { body: 'none' }, 390],
  ['constellation', {}, 820], ['plaque', { picture: 'arch', body: 'balloon' }, 390], ['ring', { sub: 'inline', body: 'none' }, 390], ['plaque', { layers: 'pyramid', look: 'glass' }, 390],
  ['nosuch', {}, 390], ['plaque', { body: 'recipe' }, 390]];

// the line's points (tcpRoute through tcpLineSvg's start and coil): A, E, kind, route, model, s, ring radius
const S = [
  ['straight_around_right_up', [100, 300], [260, 180], 'straight', 'around', [150, 200, 60, 120], 1, 12],
  ['string_around_right_up', [100, 300], [260, 180], 'string', 'around', [150, 200, 60, 120], 1, 12],
  ['spring_around_right_up', [100, 300], [260, 180], 'spring', 'around', [150, 200, 60, 120], 1, 12],
  ['pencil_direct_through', [100, 300], [260, 180], 'pencil', 'direct', [150, 200, 60, 120], 1, 12],
  ['rod_direct_through', [100, 300], [260, 180], 'rod', 'direct', [150, 200, 60, 120], 1, 12],
  ['straight_around_left_up', [300, 300], [120, 150], 'straight', 'around', [200, 180, 60, 150], 1, 27],
  ['straight_no_model', [100, 300], [260, 180], 'straight', 'around', null, 1, 12],
  ['spring_direct_no_model_scaled', [100, 300], [260, 180], 'spring', 'direct', null, 1.25, 15],
  ['straight_around_down', [100, 150], [260, 330], 'straight', 'around', [150, 160, 60, 150], 1, 12],
  ['straight_around_joint_at_the_clearance', [100, 300], [230, 150], 'straight', 'around', [150, 160, 60, 150], 1, 12],
  ['string_around_model_missed', [100, 300], [260, 180], 'string', 'around', [20, 20, 30, 30], 1, 12],
  ['straight_around_scaled', [100, 300], [260, 180], 'straight', 'around', [150, 200, 60, 120], 1.25, 15],
];
const route = R('tcpRoute'), coil = R('tcpCoil');
const routeOut = S.map(([name, a, e, kind, rt, m, s, ring]) => {
  const A = { x: a[0], y: a[1] }, E = { x: e[0], y: e[1] }, M = m && { x: m[0], y: m[1], w: m[2], h: m[3] };
  const dx = E.x - A.x, dy = E.y - A.y, len = Math.hypot(dx, dy) || 1, A0 = { x: A.x + dx / len * ring, y: A.y + dy / len * ring };
  const base = route(A0, E, kind, rt, M, s), pts = kind === 'spring' ? coil(base, s) : base;
  return { name, a, e, kind, rt, m, s, ring, pts };
});

// the arc (tcpArc with no float open): marker, n, band foot, s -> its discs' centres (parsed, 0.1 px), box, down
const arc = R('tcpArc');
// six_ring_turn: Ring turn open with six kinds (the row's cap no longer applies; the close on the marker is left out)
const A_ = [['five_under', 195, 400, 5], ['four_under', 195, 400, 4], ['one_under', 195, 400, 1], ['two_under', 120, 300, 2], ['five_over', 195, 700, 5], ['three_over', 195, 620, 3], ['six_ring_turn', 195, 400, 6]];
const arcOut = A_.map(([name, x, y, cnt]) => {
  const ring = name === 'six_ring_turn', btns = [];
  if (ring) { const kinds = []; for (let i = 0; i < cnt; i++) kinds.push({ a: 'k' + i, icon: '', word: '' }); btns.push({ a: 'media', icon: '', word: '', media: kinds }); }
  else for (let i = 0; i < cnt; i++) btns.push({ a: 'b' + i, icon: '', word: '' });
  ctx.ui.tap = ring ? { media: true } : null;
  const r = arc({ id: 'p' }, { look: 'roles', sub: ring ? 'ringturn' : 'inline' }, btns, { x, y }, { y1: 764 }, 1, { x: 0, y: 0 });
  ctx.ui.tap = null;
  const cs = [...r.html.matchAll(/left:([-\d.]+)px;top:([-\d.]+)px/g)].map(m => [+m[1], +m[2]]).slice(0, cnt);
  return { name, x, y, cnt, box: r.box, down: r.down, cs };
});

// the guard: blocks of frame times at dt 0.05 s (the steps, over and under after each block) and the floors for 0..7 steps
const step = R('frameGuardStep'), form = R('effectGuardForm'), cfg = { budget_ms: 33, over_s: 2, back_s: 10 };
const blocks = [[50, 41], [16, 198], [16, 4], [50, 45], [50, 40], [50, 400], [34, 10], [33, 30], [16, 100]];
let st = { steps: 0, over: 0, under: 0 }; const guardOut = blocks.map(([ms, ticks]) => { for (let t = 0; t < ticks; t++) st = step(st, ms, 0.05, cfg); return [ms, ticks, st.steps, st.over, st.under]; });
const floors = R('EFFECT_GUARD_ORDER').map(k => [k, [0, 1, 2, 3, 4, 5, 6, 7].map(s => form(k, s))]);

const L = ['using System.Collections.Generic;', '', 'namespace TileStories.Editor.Tests', '{',
  '    // GENERATED by _compile_check/export_lab_compose.js from the Lab\'s own src/world/on-tap-compose.js (sha1 ' + crypto.createHash('sha1').update(compSrc).digest('hex').slice(0, 12) + ') and',
  '    // src/core/effects.js\'s frame guard. Do not edit by hand.',
  '    public static class LabComposeExpected', '    {',
  '        public sealed class Def { public string Key, Name, Unity, Cost, Fallback; public string[] Needs; }',
  '        public sealed class Part { public string Key, Name, Help; public Def[] Options; }', '',
  '        public static readonly string[] Order = { ' + ORDER.map(q).join(', ') + ' };', '',
  '        public static List<Part> Parts() => new List<Part>', '        {'];
ORDER.forEach(k => { const P = PARTS[k];
  L.push('            new Part { Key = ' + q(k) + ', Name = ' + q(P.name) + ', Help = ' + q(P.help) + ', Options = new[]', '            {');
  P.opts.forEach(o => L.push('                new Def { Key = ' + q(o.key) + ', Name = ' + q(o.name) + ', Unity = ' + q(o.unity) + ', Cost = ' + q(o.cost) + ', Fallback = ' + q(o.fallback || '') +
    ', Needs = new string[] { ' + (o.needs || []).map(x => q(needStr(x) + '|' + x.why)).join(', ') + ' } },'));
  L.push('            } },'); });
L.push('        };', '', '        // key, name, the parts in Order', '        public static readonly string[][] Recipes =', '        {');
RECIPES.forEach(r => L.push('            new[] { ' + q(r.key) + ', ' + q(r.name) + ', ' + q(ORDER.map(k => r.parts[k]).join(',')) + ' },'));
L.push('        };', '', '        public static readonly Dictionary<string, string> StyleRecipe = new Dictionary<string, string> { ' + Object.entries(R('TAP_STYLE_RECIPE')).map(([a, b]) => '[' + q(a) + '] = ' + q(b)).join(', ') + ' };');
L.push('        public static readonly Dictionary<string, double> Decl = new Dictionary<string, double> { ' + Object.entries(DECL).filter(([, v]) => typeof v === 'number').map(([a, b]) => '[' + q(a) + '] = ' + n(b)).join(', ') + ' };');
L.push('        public static readonly Dictionary<string, double> LinePt = new Dictionary<string, double> { ' + Object.entries(DECL.line_pt).map(([a, b]) => '[' + q(a) + '] = ' + n(b)).join(', ') + ' };', '');
L.push('        // every Body x Buttons place x Line x Sub-buttons x Layers on the Plaque and the Balloon bunch at 390 and 844 pt: FNV-1a 32 of',
  '        // "recipe|width|the plan in Order|the warnings;\\n" per resolution, in that loop order', '        public const int ComboCount = ' + count + ';', '        public const uint ComboDigest = ' + h + 'u;',
  '        public static readonly Dictionary<string, int> ComboWarnings = new Dictionary<string, int>', '        {');
Object.keys(warnCount).sort().forEach(k => L.push('            [' + q(k) + '] = ' + warnCount[k] + ','));
L.push('        };', '', '        // recipe, overrides "part=key,...", width -> the plan in Order and the warnings', '        public static readonly string[][] Named =', '        {');
named.forEach(([r, o, w]) => { const x = resolve(r, o, w);
  L.push('            new[] { ' + q(r) + ', ' + q(Object.entries(o).map(([a, b]) => a + '=' + b).join(',')) + ', ' + q(String(w)) + ', ' + q(x.recipe) + ', ' + q(ORDER.map(k => x.plan[k]).join(',')) + ', ' + q(x.warns.map(z => z.text).join(';')) + ' },'); });
L.push('        };', '', '        public sealed class RouteScene { public string Name, Kind, Route; public double[] A, E, Model, Pts; public double S, Ring; }', '',
  '        public static List<RouteScene> Routes() => new List<RouteScene>', '        {');
routeOut.forEach(r => L.push('            new RouteScene { Name = ' + q(r.name) + ', A = new double[] { ' + r.a.join(', ') + ' }, E = new double[] { ' + r.e.join(', ') + ' }, Kind = ' + q(r.kind) + ', Route = ' + q(r.rt) +
  ', Model = ' + (r.m ? 'new double[] { ' + r.m.join(', ') + ' }' : 'null') + ', S = ' + n(r.s) + ', Ring = ' + n(r.ring) + ',',
  '                Pts = new double[] { ' + r.pts.map(p => n(p.x) + ', ' + n(p.y)).join(', ') + ' } },'));
L.push('        };', '', '        public sealed class ArcScene { public string Name; public double X, Y, BoxX, BoxY, BoxW, BoxH; public int N; public bool Down; public double[] Centres; }', '',
  '        // band foot 764, s 1; the centres as the Lab writes them (0.1 px)', '        public static List<ArcScene> Arcs() => new List<ArcScene>', '        {');
arcOut.forEach(a => L.push('            new ArcScene { Name = ' + q(a.name) + ', X = ' + a.x + ', Y = ' + a.y + ', N = ' + a.cnt + ', Down = ' + a.down + ', BoxX = ' + n(a.box.x) + ', BoxY = ' + n(a.box.y) +
  ', BoxW = ' + n(a.box.w) + ', BoxH = ' + n(a.box.h) + ', Centres = new double[] { ' + a.cs.map(c => c.join(', ')).join(', ') + ' } },'));
L.push('        };', '', '        // frame ms, ticks at 0.05 s, then steps, over s, under s (budget 33 ms, over 2 s, back 10 s)', '        public static readonly double[][] Guard =', '        {');
guardOut.forEach(g => L.push('            new double[] { ' + g.map(n).join(', ') + ' },'));
L.push('        };', '', '        // each kind (lowest priority first) and its floor at 0..7 steps ("" none)', '        public static readonly string[][] Floors =', '        {');
floors.forEach(([k, f]) => L.push('            new[] { ' + q(k) + ', ' + f.map(x => q(x || '')).join(', ') + ' },'));
L.push('        };', '    }', '}', '');
fs.writeFileSync(path.join(KIT, 'Tests/EditMode/LabComposeExpected.cs'), L.join('\n'));
console.log('wrote LabComposeExpected.cs: ' + count + ' combinations, digest ' + h + ', ' + Object.keys(warnCount).length + ' warning texts, ' + routeOut.length + ' routes, ' + arcOut.length + ' arcs');
