// otl_rules (plain Node, under 1 s): node tests/otl_rules.js -> PASS/FAIL per check. Round OT-L's pure rules, read from the source as
// they are (world/on-tap-compose.js, components/frames.js), no page:
// [tie]   tcpTieS (OT-74/79): the small line leaves the split knot rising and ends at the balloon's centre coming up from below (the
//         last control point under the centre), toward the balloon (the first control point between knot and balloon).
// [rib]   tcpCubicAt: the ribbon's point d back along the line from the balloon's centre, below the centre, and the knot when d is past it.
// [knot]  tcpKnotAt: the split knot lies knot_pt along the main line past the main balloon's foot, never inside the balloon.
// [pill]  tcpPillFits (OT-69): a phone's panel (WP design width) never takes the wide pill with 4 buttons; a wide panel does.
// [pear]  handPear (AT-26): wider at the top than at the bottom quarter, its knot under it reaching the bottom, every point inside its box.
// MUTATE=1 flips the pill rule's comparison: [pill] turns red.
const fs = require('fs'), path = require('path'), vm = require('vm');
const SRC = path.join(__dirname, '..', 'src');
const read = f => fs.readFileSync(path.join(SRC, f), 'utf8');
const grab = (src, head) => { const i = src.indexOf(head); if (i < 0) throw new Error('missing ' + head); let k = i, depth = 0, seen = false;
  for (; k < src.length; k++) { const c = src[k]; if (c === '{') { depth++; seen = true } else if (c === '}') { depth--; if (seen && depth === 0) { k++; break } } } return src.slice(i, k) + (src[k] === ';' ? ';' : '') };
const C = read('world/on-tap-compose.js'), Fr = read('components/frames.js');
let code = grab(C, 'var TAP_DECL=') + '\n' + ['function tcpTieAt(', 'function tcpKnotAt(', 'function tcpTieS(', 'function tcpCubicPt(', 'function tcpCubicAt(', 'function tcpPillFits('].map(h => grab(C, h)).join('\n') +
  '\nvar HAND_PEAR=0.17;\n' + grab(Fr, 'function handPear(');
if (process.env.MUTATE) code = code.replace('w-R.pad_pt>=', 'w-R.pad_pt<');
const ctx = { Math }; vm.createContext(ctx); vm.runInContext(code + '\nthis.API={TAP_DECL,tcpTieS,tcpCubicPt,tcpCubicAt,tcpKnotAt,tcpPillFits,handPear};', ctx);
const A = ctx.API; let fails = 0; const ok = (n, c, i) => { if (!c) fails++; console.log((c ? 'PASS ' : 'FAIL ') + n + (i !== undefined && !c ? '  ' + JSON.stringify(i) : '')) };
// [tie] a knot under and left of a balloon up the right
const K = { x: 100, y: 300 }, Cb = { x: 220, y: 150 }, P = A.tcpTieS(K, Cb);
ok('[tie] rises from the knot, comes into the balloon from below, toward it', P[1].y < K.y && P[2].y > Cb.y && P[1].x > K.x && P[1].x < Cb.x && P[3] === Cb, P);
// [rib]
const q = A.tcpCubicAt(P, 40), far = A.tcpCubicAt(P, 1e6);
ok('[rib] the ribbon point 40 px back from the centre, below it; past the knot = the knot', q.y > Cb.y && Math.abs(Math.hypot(q.x - Cb.x, q.y - Cb.y) - 40) < 6 && far.x === K.x && far.y === K.y, { q, far });
// [knot] main line straight up from a marker at y 600 to a balloon centre at y 200 whose foot is at y 300
const pts = []; for (let y = 600; y >= 200; y -= 10) pts.push({ x: 50, y });
const kn = A.tcpKnotAt(pts, 300, A.TAP_DECL.bunch.knot_pt);
ok('[knot] knot_pt under the main balloon\'s foot, not inside the balloon', Math.abs(kn.y - (300 + A.TAP_DECL.bunch.knot_pt)) < 0.5, kn);
// [pill] the WP design width (390) holds the panel; 4 buttons
ok('[pill] a phone panel (300 pt) keeps the Guide compact; a 500 pt panel gives it the pill', !A.tcpPillFits(4, 300) && A.tcpPillFits(4, 500));
// [pear]
const pr = A.handPear(44, 54, 3), w = (y0, y1) => { const s = pr.filter(p => p[1] >= y0 && p[1] <= y1).map(p => p[0]); return Math.max(...s) - Math.min(...s) };
ok('[pear] wider at the top half than at the low quarter, its knot reaching the bottom, inside its box', w(10, 20) > w(30, 38) && Math.max(...pr.map(p => p[1])) > 53 && pr.every(p => p[0] >= -0.01 && p[0] <= 44.01 && p[1] >= -0.01 && p[1] <= 54.01));
console.log(fails ? 'FAIL ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
