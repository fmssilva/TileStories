// test11h (Node, Python and Playwright + the installed Edge): node tests/test11h.js -> PASS/FAIL per check. Merge round P3.4b1: the Lab's
// chrome in LAB ONLY regions, the mascot's art in a DATA region, the dead code gone, a ratchet that counts right and refuses new literals
// (THEME_MAP §1.2 "Regions", README "Build", the ratchets).
// [ratchet] tools/theme_ratchet.py, run on a fixture in a temp copy (never in src/): one literal of each kind is counted and fails,
//   named (the four kinds are 0 everywhere since P3.4b3); a literal in a comment is not; easing:"cubic-bezier(...)" is one curve; a zero
//   duration (0ms, 0s, duration:0) is none; the json holds the regions alone, written only when its file is missing; a json at {} stays
//   strict (nothing is written); a json naming literal counts re-allows none; --lower never raises (per file the smaller region count, a
//   file at 0 leaves, none is added); a new region is an increase; a marker left open fails;
// [regions] on the rendered page, in the phone's states (the wall, the card, Settings, the tour and its dock, the tour's end, a guidance
//   beat with the Editor's chip, the OS alert and OS Settings stand-ins, Who's exploring, the Demo screen): no element inside the phone
//   (#ph's descendants: #ph itself is the device's case) takes a style from a rule inside a LAB ONLY region, unless it sits in a Lab mark
//   (a class or id that only LAB ONLY rules name, on it or an ancestor: the Demo marks, the Test tile, the stand-ins, the ×10 chip, the
//   preview tools); the wall's points named as in the app (D.wall.camCfg.names "middle": "All in view" is a Lab testing mode); and
//   every region pair in src/ is closed;
// [art] mascot/azu2d.js's DATA region holds the palette AZ_ART and builds MASCOT and AZPROPS from it (no colour outside the palette,
//   every colour used, the open mouth's fill read from it); the page's MASCOT and AZPROPS are the region's; and Azu's pixels are the
//   round's start's (f4aae3c, git): every mouth shape (the moods, the visemes, the open fill) and every prop, rasterised, differ by 0 px;
// [dead] the removed code is referenced nowhere (src/, tests/, tools/, build.py, check_structure.js, the built page): .vseg, .gdmove; MASCOT
//   is assigned once; .bt-bar's rule holds no duration and each of its creators sets it inline;
// [lint] tools/unity_lint.py skips LAB ONLY regions and still reads DATA (a fixture), and every rule it skips on today's files (a LAB ONLY
//   rule with a lint item) styles no phone element in the states above.
// MUTATE=1: the ratchet of the round's start (its old behaviours), a phone rule (.scr, the card's scroller) wrapped in LAB ONLY and an open marker, one palette
//   colour changed, .vseg and a second MASCOT and the bar's 4s brought back, the lint of the round's start on the fixture, and a phone rule
//   with a lint item (the phone's focus ring, an outline) moved into LAB ONLY:
//   every check turns red.
const fs = require('fs'), path = require('path'), os = require('os'), vm = require('vm'), { execFileSync, spawnSync } = require('child_process');
const { chromium, labUrl } = require('./pw');
const LABDIR = path.join(__dirname, '..'), SRC = path.join(LABDIR, 'src'), M = !!process.env.MUTATE, PY = process.env.PYTHON || 'python';
const START = 'f4aae3c', REPO_LAB = 'proj_guides/_4.2_TileStories_Lab/lab_src/';
const git = f => execFileSync('git', ['show', START + ':' + REPO_LAB + f], { cwd: LABDIR, encoding: 'utf8', maxBuffer: 1 << 26 });
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
const T0 = Date.now();
const canon = o => JSON.stringify(o, (k, v) => v && typeof v === 'object' && !Array.isArray(v) ? Object.keys(v).sort().reduce((a, x) => (a[x] = v[x], a), {}) : v);
const walk = (d, ext, out = []) => { fs.readdirSync(d, { withFileTypes: true }).forEach(e => { const p = path.join(d, e.name); if (e.isDirectory()) { if (e.name !== 'node_modules' && e.name !== '__pycache__') walk(p, ext, out) } else if (ext.test(e.name)) out.push(p) }); return out };
const rel = p => path.relative(SRC, p).replace(/\\/g, '/');
if (M) console.log('MUTATION: the ratchet of ' + START + ', .scr wrapped in LAB ONLY and an open marker, AZ_ART.cheek changed, .vseg + a second MASCOT + the bar\'s 4s back, the old lint, the phone\'s focus ring moved into LAB ONLY');

// ---------- [ratchet] a fixture in a temp copy ----------
(function ratchet() {
  const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'p34b1-ratchet-')), tools = path.join(tmp, 'tools'), src = path.join(tmp, 'src'), json = path.join(tools, 'theme_ratchet.json');
  fs.mkdirSync(tools); fs.mkdirSync(src);
  fs.writeFileSync(path.join(tools, 'theme_ratchet.py'), M ? git('tools/theme_ratchet.py') : fs.readFileSync(path.join(LABDIR, 'tools', 'theme_ratchet.py'), 'utf8'));
  const put = (f, s) => fs.writeFileSync(path.join(src, f), s);
  const run = (...a) => { const r = spawnSync(PY, [path.join(tools, 'theme_ratchet.py'), ...a], { encoding: 'utf8' }); return { code: r.status, out: (r.stdout || '') + (r.stderr || '') } };
  const read = () => fs.existsSync(json) ? JSON.parse(fs.readFileSync(json, 'utf8')) : null;
  const k = (c, t, d, e, r) => ({ colours: c, small_type: t, durations: d, curves: e, regions: r });
  // one literal of each kind, the same four again in a comment
  put('a.css', '.a{color:#123456;font-size:10px;transition:opacity .3s cubic-bezier(.2,.8,.2,1)}\n/* not styling: #abcdef 11px .5s cubic-bezier(0,0,1,1) */\n');
  // an animate()'s duration and its easing:"cubic-bezier(...)": one duration, one curve; a zero duration none
  put('b.js', 'el.animate(f,{duration:300,easing:"cubic-bezier(.2,.8,.2,1)"});el.animate(g,{duration:0,delay:0});\n');
  put('c.css', '.c{transition-delay:0ms;animation-delay:0s;transition:opacity .0s}\n');
  put('d.css', '/* LAB ONLY { */ .lab{color:#fff;font-size:9px} /* } LAB ONLY */\n.d{margin:0}\n');
  const init = run(), j0 = read();
  const lits = ['a.css colours 1', 'a.css small_type 1', 'a.css durations 1', 'a.css curves 1', 'b.js durations 1', 'b.js curves 1'];
  const named = out => lits.every(l => out.indexOf('literal: ' + l + ' ') >= 0) && (out.match(/literal: /g) || []).length === lits.length;
  ok('[ratchet] the json\'s file missing: the first run writes the regions alone (a LAB ONLY region counted, its literals not) and fails on the literals, each named: one of each kind (a colour, a size under 13 px, a duration, a curve), a literal in a comment not, easing:"cubic-bezier(" once, 0ms / 0s / .0s / duration:0 not',
    init.code === 1 && canon(j0) === canon({ 'd.css': { regions: 1 } }) && named(init.out), { code: init.code, json: j0, out: init.out.slice(0, 600) });
  // a json at {} stays strict
  fs.writeFileSync(json, '{}');
  const strict = run();
  ok('[ratchet] a json at {} stays strict: any literal or region fails, and nothing is written (no re-baseline)', strict.code === 1 && fs.readFileSync(json, 'utf8') === '{}' && /literal: a\.css colours 1 /.test(strict.out) && /up: d\.css regions 1 \(allowed 0\)/.test(strict.out), { code: strict.code, json: fs.readFileSync(json, 'utf8').slice(0, 80), out: strict.out.slice(0, 300) });
  // a json naming literals (the old shape) allows none of them
  fs.writeFileSync(json, JSON.stringify({ 'a.css': k(1, 1, 1, 1, 0), 'b.js': k(0, 0, 1, 1, 0), 'd.css': k(0, 0, 0, 0, 1) }));
  const allow = run();
  ok('[ratchet] a json that names literal counts re-allows none: every literal still fails, named', allow.code === 1 && named(allow.out), { code: allow.code, out: allow.out.slice(0, 400) });
  // --lower only lowers the regions
  fs.writeFileSync(json, JSON.stringify({ 'd.css': { regions: 3 }, 'gone.css': { regions: 1 } }));
  const low = run('--lower'), j1 = read();
  ok('[ratchet] --lower never raises: d.css regions 3 -> 1, gone.css (now 0) leaves, a.css and b.js (no region) are not added, and the literals still fail',
    low.code === 1 && named(low.out) && canon(j1) === canon({ 'd.css': { regions: 1 } }), { code: low.code, json: j1 });
  // a new region is an increase
  fs.writeFileSync(json, JSON.stringify({ 'd.css': { regions: 1 } }));
  put('a.css', '.a{margin:0}\n'); put('b.js', 'var b=0;\n');
  put('d.css', '/* LAB ONLY { */ .lab{color:#fff} /* } LAB ONLY */\n.d{margin:0}\n/* DATA { */ var ART="#fff"; /* } DATA */\n');
  const reg = run();
  ok('[ratchet] a new region (a DATA region added to d.css) is an increase: it fails and is named', reg.code === 1 && /up: d\.css regions 2 \(allowed 1\)/.test(reg.out), { code: reg.code, out: reg.out.slice(0, 300) });
  // a marker left open fails
  put('d.css', '/* LAB ONLY { */ .lab{color:#fff} /* } LAB ONLY */\n.d{margin:0}\n');
  put('e.css', '/* LAB ONLY { */ .open{margin:0}\n');
  const open = run();
  ok('[ratchet] a region marker left open fails, named', open.code === 1 && /region marker: e\.css: LAB ONLY \{ never closed/.test(open.out), { code: open.code, out: open.out.slice(0, 300) });
  fs.rmSync(tmp, { recursive: true, force: true });
})();

// ---------- the CSS rules of the LAB ONLY regions (one home: the regions themselves) ----------
const cssFiles = walk(SRC, /\.css$/);
const text = {}; cssFiles.forEach(p => { text[rel(p)] = fs.readFileSync(p, 'utf8') });
if (M) {
  text['core/base.css'] = text['core/base.css'].replace(/^(\.scr\{[^\n]*\})$/m, '/* LAB ONLY { */\n$1\n/* } LAB ONLY */');
  text['card/hints.css'] = text['card/hints.css'] + '\n/* LAB ONLY { */\n';
}
const REGION = /\/\*\s*LAB ONLY \{[\s\S]*?\}\s*LAB ONLY\s*\*\//g, ANY_REGION = /\/\*\s*LAB ONLY \{[\s\S]*?\}\s*LAB ONLY\s*\*\/|\/\*\s*DATA \{[\s\S]*?\}\s*DATA\s*\*\//g;
const MARK = /\/\*\s*(LAB ONLY|DATA) \{|\}\s*(LAB ONLY|DATA)\s*\*\//g;
const unclosed = s => { const bad = []; let open = null; for (const m of s.matchAll(MARK)) { if (m[1]) { if (open) bad.push(m[1] + ' inside ' + open); open = m[1] } else if (open !== m[2]) bad.push('} ' + m[2] + ' closes nothing'); else open = null } if (open) bad.push(open + ' never closed'); return bad };
// a CSS text's rules: no comments, no @keyframes, @media opened (its rules kept), then selector{body}
const rulesOf = s => { s = s.replace(/\/\*[\s\S]*?\*\//g, '').replace(/@keyframes[^{]*\{(?:[^{}]*\{[^{}]*\})*[^{}]*\}/g, '').replace(/@media[^{]*\{/g, ''); return [...s.matchAll(/([^{}]+)\{([^{}]*)\}/g)].map(m => ({ sel: m[1].trim(), body: m[2] })) };
const splitSel = sel => { const out = []; let d = 0, cur = ''; for (const ch of sel) { if (ch === '(') d++; if (ch === ')') d--; if (ch === ',' && !d) { out.push(cur); cur = '' } else cur += ch } out.push(cur); return out.map(x => x.trim()).filter(Boolean) };
// a selector as it could ever match: no pseudo-element, no state (hover, focus, active)
const anyState = s => s.replace(/::?(before|after|first-letter|first-line|marker|placeholder|selection|backdrop|-webkit-[\w-]+)\b/g, '').replace(/:(hover|focus-visible|focus-within|focus|active)\b/g, '').trim() || '*';
const labRules = [], names = { lab: new Set(), out: new Set() };
const tokens = sel => (sel.match(/[.#][A-Za-z_][\w-]*/g) || []);
Object.entries(text).forEach(([f, s]) => {
  (s.match(REGION) || []).forEach(r => rulesOf(r).forEach(x => { labRules.push({ f, sel: x.sel, body: x.body }); tokens(x.sel).forEach(t => names.lab.add(t)) }));
  rulesOf(s.replace(ANY_REGION, '')).forEach(x => tokens(x.sel).forEach(t => names.out.add(t)));
});
// a Lab mark: a class or id only LAB ONLY rules name
const LABMARKS = [...names.lab].filter(t => !names.out.has(t));
const labSels = []; labRules.forEach(r => splitSel(r.sel).forEach(x => labSels.push({ f: r.f, sel: anyState(x), whole: x })));
const openMarks = []; walk(SRC, /\.(css|js)$/).forEach(p => { const r = rel(p); unclosed(text[r] !== undefined ? text[r] : fs.readFileSync(p, 'utf8')).forEach(b => openMarks.push(r + ': ' + b)) });
ok(`[regions] every region pair in src/ is closed (${walk(SRC, /\.(css|js)$/).length} files)`, openMarks.length === 0, openMarks.slice(0, 5));

// ---------- [lint] the fixture, and the rules it skips today ----------
const oldLint = M ? fs.mkdtempSync(path.join(os.tmpdir(), 'p34b1-oldlint-')) : null;
if (M) fs.writeFileSync(path.join(oldLint, 'unity_lint.py'), git('tools/unity_lint.py'));
const lintPy = `import sys, json, re, os
sys.path.insert(0, ${JSON.stringify(M ? oldLint : path.join(LABDIR, 'tools'))})
import unity_lint as u
print(json.dumps(u.lint(sys.argv[1])))`;
const lintOf = file => JSON.parse(execFileSync(PY, ['-c', lintPy, file], { encoding: 'utf8' }));
const fx = path.join(fs.mkdtempSync(path.join(os.tmpdir(), 'p34b1-lint-')), 'fixture.css');
fs.writeFileSync(fx, '/* LAB ONLY { */\n.lab{outline:1px solid red;clip-path:inset(0)}\n/* } LAB ONLY */\n/* DATA { */\n.art{outline:1px solid red}\n/* } DATA */\n.ph-part{clip-path:inset(0)}\n');
const fxItems = lintOf(fx);
ok('[lint] the Unity lint skips a LAB ONLY region and still reads DATA and the rest (a fixture: the LAB rule\'s outline and clip-path skipped, the DATA rule\'s outline and the plain rule\'s clip-path read)',
  JSON.stringify(fxItems.map(i => i[0] + ' ' + i[1].trim().split(/\s+/).pop()).sort()) === JSON.stringify(['clip-path .ph-part', 'outline .art']), fxItems);
fs.rmSync(path.dirname(fx), { recursive: true, force: true });
// today's LAB rules that carry a lint item (the items the lint now skips): one rule at a time through the lint
const lintTmp = fs.mkdtempSync(path.join(os.tmpdir(), 'p34b1-lintrules-'));
let lintRules = labRules.map((r, i) => ({ r, file: path.join(lintTmp, i + '.css') }));
if (M) { const g = rulesOf(text['core/base.css'].replace(ANY_REGION, '')).find(x => /:where\(\.ts-app\) button:focus-visible/.test(x.sel)); if (g) lintRules.push({ r: { f: 'core/base.css', sel: g.sel, body: g.body }, file: path.join(lintTmp, 'm.css') }) }
lintRules.forEach(x => fs.writeFileSync(x.file, x.r.sel + '{' + x.r.body + '}'));
const lintPyMany = `import sys, json
sys.path.insert(0, ${JSON.stringify(path.join(LABDIR, 'tools'))})
import unity_lint as u
print(json.dumps([len(u.lint(f)) for f in sys.argv[1:]]))`;
const nItems = JSON.parse(execFileSync(PY, ['-c', lintPyMany, ...lintRules.map(x => x.file)], { encoding: 'utf8', maxBuffer: 1 << 24 }));
const lintSkipped = lintRules.filter((x, i) => nItems[i] > 0).map(x => x.r);
fs.rmSync(lintTmp, { recursive: true, force: true });
const lintSels = []; lintSkipped.forEach(r => splitSel(r.sel).forEach(x => lintSels.push({ f: r.f, sel: anyState(x), whole: x })));

// ---------- [dead] ----------
(function dead() {
  const files = walk(SRC, /\.(css|js)$/).concat(walk(path.join(LABDIR, 'tests'), /\.js$/).filter(p => !/test11h\.js$/.test(p)), walk(path.join(LABDIR, 'tools'), /\.(py|js)$/),
    ['build.py', 'check_structure.js', 'tilestories-lab.html'].map(f => path.join(LABDIR, f)).filter(f => fs.existsSync(f)));
  const body = {}; files.forEach(p => { body[p] = fs.readFileSync(p, 'utf8') });
  const az = path.join(SRC, 'mascot', 'azu2d.js'), pc = path.join(SRC, 'guidance', 'present.css'), bc = path.join(SRC, 'core', 'base.css'), pj = path.join(SRC, 'guidance', 'present.js');
  if (M) { body[bc] += '\n.vseg{display:flex}'; body[pj] += '\nvar __v=\'<div class="vseg"></div>\';'; body[az] += '\nMASCOT=\'<svg></svg>\';'; body[pc] = body[pc].replace('animation:bt-drain linear forwards', 'animation:bt-drain 4s linear forwards') }
  const refs = []; files.forEach(p => { (body[p].match(/\b(vseg|gdmove)\b/g) || []).forEach(m => refs.push(path.relative(LABDIR, p) + ': ' + m)) });
  ok(`[dead] .vseg (the POI Editor's verdict segments) and .gdmove (the timeline's moved line) are referenced nowhere: src/, tests/, tools/, build.py, check_structure.js, the built page (${files.length} files)`, refs.length === 0, refs.slice(0, 6));
  const assigns = (body[az].match(/(^|[^.\w])MASCOT\s*=(?!=)/g) || []).length, others = walk(SRC, /\.js$/).filter(p => p !== az && /(^|[^.\w])MASCOT\s*=(?!=)/.test(fs.readFileSync(p, 'utf8'))).map(rel);
  ok('[dead] MASCOT is assigned once (azu2d.js\'s DATA region: the old first drawing, overwritten before use, is gone) and nowhere else', assigns === 1 && others.length === 0, { assigns, others });
  const bar = (body[pc].match(/\.bt-bar\{[^}]*\}/) || [''])[0], makers = []; walk(SRC, /\.js$/).forEach(p => { const s = p === pj ? body[pj] : fs.readFileSync(p, 'utf8'); (s.match(/<i class="bt-bar"[^>]*>/g) || []).forEach(m => makers.push({ f: rel(p), inline: /animation-duration:/.test(m) })) });
  ok('[dead] .bt-bar\'s rule holds no duration (both of its creators set it inline: the 4s was never read)', bar && !/\d(\.\d+)?m?s\b/.test(bar.replace(/bt-drain/, '')) && makers.length >= 2 && makers.every(m => m.inline), { bar, makers });
})();

// ---------- the browser: [art], [regions], [lint] ----------
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe'), { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = s => p.evaluate(x => LAB.run(x), s), W = ms => p.waitForTimeout(ms);

  // ---------- [art] ----------
  const azNew = fs.readFileSync(path.join(SRC, 'mascot', 'azu2d.js'), 'utf8'), azOld = git('src/mascot/azu2d.js');
  let region = (azNew.match(/\/\*\s*DATA \{[\s\S]*?\}\s*DATA\s*\*\//) || [''])[0];
  if (M) region = region.replace('cheek:"#E79AB7"', 'cheek:"#D88AA6"');
  const cx = {}; vm.createContext(cx); vm.runInContext(region, cx);
  const ox = {}; vm.createContext(ox); vm.runInContext('var ' + azOld.match(/\nMASCOT='[\s\S]*?<\/svg>';/)[0].trim() + azOld.match(/var AZPROPS=\{[\s\S]*?<\/svg>'\};/)[0], ox);
  const oldFill = (azOld.match(/setAttribute\("fill",open\?"(#[0-9A-Fa-f]+)"/) || [])[1];
  const leaves = []; (function lv(o, k) { Object.entries(o).forEach(([n, v]) => typeof v === 'object' ? lv(v, k + n + '.') : leaves.push([k + n, v])) })(cx.AZ_ART || {}, '');
  const COL = /(?<![&\w#])#(?:[0-9a-fA-F]{8}|[0-9a-fA-F]{6}|[0-9a-fA-F]{3,4})(?![\w#-])|\b(?:rgba?|hsla?)\(/g;
  const outside = (region.replace(/var AZ_ART=\{[\s\S]*?\}\};/, '').replace(/\/\*[\s\S]*?\*\//g, '').match(COL) || []);
  const drawn = cx.MASCOT + Object.values(cx.AZPROPS || {}).join(''), unused = leaves.filter(([n, v]) => n !== 'mouthOpen' && !drawn.includes('"' + v + '"')).map(x => x[0]);
  ok(`[art] azu2d.js's DATA region holds the palette AZ_ART (${leaves.length} colours) and builds MASCOT and AZPROPS from it: no colour outside the palette, every colour drawn, the open mouth's fill read from it (azMouth2d)`,
    leaves.length >= 20 && outside.length === 0 && unused.length === 0 && /open\?AZ_ART\.mouthOpen:"none"/.test(azNew) && !/#7A2333/.test(azNew.replace(region, '')), { outside, unused, mouth: /AZ_ART\.mouthOpen/.test(azNew) });
  const live = await R('JSON.stringify([MASCOT,AZPROPS,AZ_ART.mouthOpen])').then(JSON.parse);
  ok('[art] the page\'s MASCOT, AZPROPS and mouth fill are the region\'s', live[0] === cx.MASCOT && JSON.stringify(live[1]) === JSON.stringify(cx.AZPROPS) && live[2] === cx.AZ_ART.mouthOpen, { same: [live[0] === cx.MASCOT, JSON.stringify(live[1]) === JSON.stringify(cx.AZPROPS)] });
  // rasterised: the region's drawing (with the page's azMouth2d) against the round's start's (its mouth set as the old azMouth2d did)
  // the region's drawing in each mouth shape, set by the page's own azMouth2d (its fill the region's palette's)
  const mouths = await R(`(function(){var keep=AZ_ART.mouthOpen,out={};AZ_ART.mouthOpen=${JSON.stringify(cx.AZ_ART.mouthOpen)};Object.keys(MOUTH).forEach(function(k){var a=document.createElement("div");a.innerHTML=${JSON.stringify(cx.MASCOT)};azMouth2d(a,k);out[k]=a.innerHTML});AZ_ART.mouthOpen=keep;return JSON.stringify({MOUTH:MOUTH,svg:out})})()`).then(JSON.parse);
  const px = await p.evaluate(async ({ mouths, old, oldFill, nwProps, oldProps }) => {
    const raster = svg => new Promise(res => { const host = document.createElement('div'); host.innerHTML = svg; const d = host.querySelector('svg'), vb = d.getAttribute('viewBox').split(' ').map(Number);
      d.setAttribute('width', vb[2] * 4); d.setAttribute('height', vb[3] * 4); const img = new Image();
      img.onload = () => { const c = document.createElement('canvas'); c.width = vb[2] * 4; c.height = vb[3] * 4; const g = c.getContext('2d'); g.drawImage(img, 0, 0); res(g.getImageData(0, 0, c.width, c.height).data) };
      img.onerror = () => res(null); img.src = 'data:image/svg+xml;charset=utf-8,' + encodeURIComponent(new XMLSerializer().serializeToString(d)) });
    const diff = (a, b) => { if (!a || !b) return -2; if (a.length !== b.length) return -1; let n = 0; for (let i = 0; i < a.length; i += 4) if (a[i] !== b[i] || a[i + 1] !== b[i + 1] || a[i + 2] !== b[i + 2] || a[i + 3] !== b[i + 3]) n++; return n };
    const out = {};
    for (const shape of Object.keys(mouths.MOUTH)) {
      const o = document.createElement('div'); o.innerHTML = old; const op = o.querySelector('.mouth'), d = mouths.MOUTH[shape], open = /Z$/.test(d);
      op.setAttribute('d', d); op.setAttribute('fill', open ? oldFill : 'none'); op.setAttribute('stroke-width', open ? '2' : '3');
      out['mouth ' + shape] = diff(await raster(mouths.svg[shape]), await raster(o.innerHTML));
    }
    for (const k of Object.keys(oldProps)) out['prop ' + k] = nwProps[k] ? diff(await raster(nwProps[k]), await raster(oldProps[k])) : -1;
    return out;
  }, { mouths, old: ox.MASCOT, oldFill, nwProps: cx.AZPROPS, oldProps: ox.AZPROPS });
  const pxBad = Object.entries(px).filter(([, n]) => n !== 0);
  ok(`[art] Azu's pixels are the round's start's (${START}): ${Object.keys(px).length} drawings rasterised at 4x (every mouth shape: the moods, the visemes, the open fill; every prop), 0 px apart`, Object.keys(px).length >= 14 && pxBad.length === 0 && !!oldFill, pxBad.length ? pxBad : Object.keys(px));

  // ---------- [regions] and [lint]: the phone's states ----------
  const BASE = 'ui.device="phone_p";DEVICES.phone_p.h=740;if(G.on)stopTour();if(G.gd.pages)gdPagesEnd("test",false);gdBeatClose();gdStop("test");if(G.ga.on)gaEnd("test");G.te.open=false;closeOverlays();' +
    'D.guidance.on=false;D.card.hints.on=false;LAB.previewBar=true;LAB.rowDemo=false;P.guide.mute=true;P.introSeen=true;P.profile.motion="reduced";P.profile.lang="en";D.guide.voice.set="device";D.wall.camCfg.names="middle";' +
    'pointOpen("painting");goScreen("main",{stop:"closed",reset:true});renderAll(false);""';
  const STATES = [
    ['the wall', '""', 600],
    ['the card (Full)', 'goScreen("main",{stop:"full"});renderAll(false);""', 700],
    ['Settings', 'goScreen("main",{stop:"half"});openOverlay("settings");renderAll(false);""', 700],
    ['the tour and its dock (Mini, the mascot)', 'goScreen("main",{stop:"full"});renderAll(false);D.guide.look="ink";D.guide.mascot=true;startTour({id:"g2"});ui.dockH="mini";renderGuide();""', 2200],
    ['the tour\'s end', 'goScreen("main",{stop:"full"});renderAll(false);D.guide.look="ink";startTour();stopSpeech();G.paused=false;G.i=D.tour.guideSteps.length-1;runStep();""', 3500],
    ['a guidance beat with the Editor\'s ×10 chip', 'goScreen("main",{stop:"full"});renderAll(false);D.guidance.on=true;gdDemoShow(D.guidance.items.water,60000);""', 2200],
    ['the OS alert stand-in', 'gdPagesPreview("pg_camera");G.gd.pages.cam="prompt";gdPagePaint(false);""', 900],
    ['the OS Settings stand-in', 'gdPagesPreview("pg_camera");G.gd.pages.cam="settings";gdPagePaint(false);""', 900],
    ['Who\'s exploring', 'gdPagesPreview("pg_choose");""', 900],
    ['the Demo screen', 'goScreen("demo",{stop:"full"});renderAll(false);""', 900]];
  const probe = (sels, marks) => R(`(function(){var sels=${JSON.stringify(sels)},marks=${JSON.stringify(marks)},bad=[],exempt=0,matched=0,bySel={};
    var isMark=function(e){for(var x=e;x&&x!==ph;x=x.parentElement){if(x.id&&marks.indexOf("#"+x.id)>=0)return true;for(var i=0;i<x.classList.length;i++)if(marks.indexOf("."+x.classList[i])>=0)return true}return false};
    sels.forEach(function(s){var els;try{els=ph.querySelectorAll(s.sel)}catch(e){return}[].forEach.call(els,function(e){if(e===ph)return;matched++;if(isMark(e)){exempt++;return}
      if(!bySel[s.f+" "+s.whole]){bySel[s.f+" "+s.whole]=1;bad.push(s.f+": "+s.whole+" -> "+(e.tagName+"."+String(e.className&&e.className.baseVal!==undefined?e.className.baseVal:e.className).trim().split(/\\s+/).join(".")).slice(0,60))}})});
    return JSON.stringify({n:ph.querySelectorAll("*").length,matched:matched,exempt:exempt,bad:bad})})()`).then(JSON.parse);
  const regBad = [], lintBad = [], seen = []; let exempt = 0;
  for (const [name, js, wait] of STATES) {
    await R(BASE); await W(250); await R(js); await W(wait);
    const r = await probe(labSels, LABMARKS), l = await probe(lintSels, LABMARKS);
    seen.push(name + ' ' + r.n); exempt += r.exempt;
    r.bad.forEach(x => regBad.push(name + ': ' + x)); l.bad.forEach(x => lintBad.push(name + ': ' + x));
  }
  await R(BASE);
  ok(`[regions] in ${STATES.length} phone states no element inside the phone takes a style from a LAB ONLY rule (${labSels.length} selectors from ${labRules.length} rules), but inside a Lab mark (${LABMARKS.length} classes and ids only LAB ONLY rules name; ${exempt} marked elements matched: the walk reaches them)`,
    regBad.length === 0 && exempt > 0 && seen.every(s => +s.split(' ').pop() > 20), { bad: regBad.slice(0, 8), seen });
  ok(`[lint] every rule the Unity lint skips today (${lintSkipped.length} LAB ONLY rules carrying a lint item) styles no phone element in those states`, lintSkipped.length > 0 && lintBad.length === 0, lintBad.slice(0, 6));

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL (error) ' + e.message); process.exit(1) });
