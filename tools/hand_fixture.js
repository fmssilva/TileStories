// The hand generator fixture for HandShapeRuleTests. usage: node tools/hand_fixture.js <lab src (a HEAD copy)> <out json>
const fs = require('fs'), path = require('path'), vm = require('vm');
const SRC = process.argv[2], OUT = process.argv[3];
const hex = c => { const m = /^#([0-9a-f]{6})$/i.exec(c || ''); if (m) { const n = parseInt(m[1], 16); return [n >> 16 & 255, n >> 8 & 255, n & 255, 1]; }
  const r = /^rgba?\(([^)]+)\)$/.exec(c || ''); if (r) { const p = r[1].split(',').map(Number); return [p[0], p[1], p[2], p.length > 3 ? p[3] : 1]; } return null; };
const ctx = { Math, JSON, Object, Array, String, parseFloat, isNaN, console, themeRgba: hex, compFit() {}, on() {}, ph: { addEventListener() {} },
  MutationObserver: class { observe() {} }, materialOpts() { return {}; } };
vm.createContext(ctx);
const themeJs = fs.readFileSync(path.join(SRC, 'core/theme.js'), 'utf8');
['themeLin', 'themeGamma', 'themeLum', 'themeOver', 'themeContrast'].forEach(n => { const m = new RegExp('function ' + n + '\\([^\\n]*\\n(?:  [^\\n]*\\n)*').exec(themeJs); vm.runInContext(m[0], ctx); });
vm.runInContext(fs.readFileSync(path.join(SRC, 'components/shapes.js'), 'utf8'), ctx);
vm.runInContext(fs.readFileSync(path.join(SRC, 'components/frames.js'), 'utf8'), ctx);
const base = { lw: 2, lo: 0.62, hi: 1.32, breaks: 1, lip: 0, lipDx: 0, ink: '#1a1f3a', inkAlt: [], lipCol: '', shine: '', volume: false, ring: '', ringGap: 3, tail: null, band: 0, open: '', stitch: false };
const specs = [
  Object.assign({}, base, { shape: 'pill', w: 120, h: 44, r: 0, seed: 3, amp: 1.5, lip: 2, lipDx: 2, face: '#f5b82e', lipCol: '#5a3d00', shine: 'rgba(255,255,255,0.6)', volume: true }),
  Object.assign({}, base, { shape: 'circle', w: 44, h: 44, r: 0, seed: 1, amp: 1.2, face: '#fff8e7', ring: '#ff8800' }),
  Object.assign({}, base, { shape: 'box', w: 240, h: 90, r: 18, seed: 5, amp: 1.5, face: '#1a1f3a', ink: '#1a1f3a', inkAlt: ['#f5efe0'], tail: { side: 'b', pos: 60, depth: 12, half: 9.6, inside: false } }),
  Object.assign({}, base, { shape: 'hill', w: 360, h: 280, r: 0, seed: 4, amp: 1.5, face: '#fdf6e8', lw: 2.4 }),
  Object.assign({}, base, { shape: 'pill', w: 120, h: 44, r: 0, seed: 2, amp: 1.5, lip: 2, lipDx: 2, face: '#e8c25a', ink: '#f5efe0', inkAlt: ['#1a1f3a'], ground: '#100f0d', lipCol: '#5a3d00', volume: true }),
  Object.assign({}, base, { shape: 'box', w: 200, h: 80, r: 16, seed: 6, amp: 1.5, lip: 2, lipDx: 2, face: '#1c2a4a', ink: '#f5efe0', inkAlt: ['#1a1f3a'], ground: '#100f0d', lipCol: '#5a3d00' }),
];
const r3 = v => Math.round(v * 1000) / 1000;
const out = specs.map(s => {
  const R = ctx.handRnd(s.seed), P = ctx.handOutline(s, s.step || 3), G = ctx.handCentre(s, P, R, s.amp || 0), gaps = ctx.handGaps(s, G, R), g = ctx.handShape(s);
  return { spec: s, C: G.C.map(c => [r3(c[0]), r3(c[1])]), W: G.W.map(r3), gaps: gaps.map(q => q.map(r3)), o: [r3(g.o.t), r3(g.o.r), r3(g.o.b), r3(g.o.l)], ink: g.ink, lip: ctx.handLip(s) };
});
fs.writeFileSync(OUT, JSON.stringify({ source: 'lab_src/src/components/frames.js handShape at HEAD', specs: out }) + '\n');
console.log(out.map(o => o.spec.shape + ' ' + o.C.length + ' points, ' + o.gaps.length + ' gaps, ink ' + o.ink).join('; '));
