// The blocks' check (merge P6.0, the P6 row's rule: "each block is rebuilt only from P3's components and the tokens; a block with a
// literal of its own fails the build, and a block missing from the reach test fails it too"). node tools/block_check.js [--lower] [--list]
//   [reach]    every kind of the block registry (src/blocks/registry.js, read by tools/block_registry.js) declares its parts for the
//              reach test, with at least one value to read; an entry for a kind the registry does not have fails too.
//   [nest]     (call 68) a block layout (core/state.js D.blocks.patterns) nests blocks no deeper than BLOCK_NEST_MAX (the registry's: a
//              block inside a block), each embedded row a kind the registry has, and no block embeds its own kind (a layout's host, or
//              the embedded block whose children hold it).
//   [literal]  each kind's own CSS rules (its entry's css: file + selector pattern) and its drawing functions (js: KPREV.<kind>, a
//              function's name, renderEl:<element kind>) hold no literal: a colour, a px / em / pt size, a duration, a curve, a number
//              written in an inline style, an SVG styling attribute (width, height, font-size, stroke-width) or an icon's px size
//              (sicon / uiIcon with a number). The LAB ONLY and DATA regions and the comments are left out.
//              tools/block_ratchet.json holds the kinds not rebuilt yet: a count that only goes down (--lower lowers it, never raises);
//              a kind it does not name is strict (0). Written from today's counts only when the file is missing. --list prints each.
//   [reuse]    (call 65 a) a kind re-implements no part App › 1.2 › Components already has: its drawing functions write no control or
//              icon of their own (a <button>, an <input>, a <select>, an inline <svg>: the button, icon button, chip, choice, segmented,
//              switch, slider and the one icon set are compHtml() / uiIcon()), no role="progressbar" / "slider" / "switch" of their own
//              (the Progress, Slider, Switch components), and its own CSS styles no button element. A part no component has (a hotspot's
//              pin, the condition ring) is declared in its entry's own: [[the tag's marker, why]] and not counted. The json's reuse
//              half is the same ratchet, by kind; each offender is named.
// BLOCK_SRC=<dir> reads another copy of src/, BLOCK_TABLE=<file> another table of parts (tests/test12c's mutations).
const fs = require('fs'), path = require('path');
let acorn; try { acorn = require(process.env.ACORN || 'acorn') } catch (e) { console.log('block_check.js needs acorn: npm install in lab_src/. ' + e.message); process.exit(2) }
const LAB = path.join(__dirname, '..'), SRC = process.env.BLOCK_SRC || path.join(LAB, 'src');
const REG = require('./block_registry').readRegistry(SRC), TABLE = process.env.BLOCK_TABLE ? require(process.env.BLOCK_TABLE) : REG;
const JSON_PATH = path.join(__dirname, 'block_ratchet.json');
const strip = s => s.replace(/\/\*\s*LAB ONLY \{[\s\S]*?\}\s*LAB ONLY\s*\*\//g, '').replace(/\/\*\s*DATA \{[\s\S]*?\}\s*DATA\s*\*\//g, '');
// the literals: in a CSS rule's body (its var(--ts-*) taken out first), and in a drawing function's source
const CSS_LIT = /#[0-9a-fA-F]{3,8}\b|\b(?:rgba?|hsla?)\(|(?<![\w.#-])\d*\.?\d+(?:px|em|rem|pt|vw|vh)\b|(?<![\w.#$-])\d*\.?\d+m?s\b(?![-\w])|cubic-bezier/g;
const JS_LIT = [/(?<![&\w#])#(?:[0-9a-fA-F]{8}|[0-9a-fA-F]{6}|[0-9a-fA-F]{3,4})(?![\w#-])/g, /\b(?:rgba?|hsla?)\(/g, /(?<![\w.#$-])\d*\.?\d+(?:px|em|rem|pt)\b/g,
  /(?<![\w.#$-])(?!\d{3}0s\b)(?:\d+\.?\d*|\.\d+)m?s\b(?![-\d.\w])/g, /cubic-bezier\(/g, /style=\\?["'][^"'+]*?\d/g, /\b(?:width|height|font-size|stroke-width)=\\?["']\d/g, /\b(?:sicon|uiIcon)\([^()]*,\s*\d/g];

// a part re-implemented: in a drawing function, a control or an icon written by hand (its tag, up to 120 characters); in a CSS rule, a
// selector that styles a button element
const JS_REUSE = /<(?:button|input|select|svg)\b[^>]{0,120}|\brole=\\?["'](?:progressbar|slider|switch)/g, CSS_BUTTON = /(?:^|[\s>+~,(])button\b/;

// the registry's kinds
const KINDS = REG.map(e => e.kind);

// every function the table names, found in src/ by acorn: KPREV's properties, function declarations, renderEl's cases
const FN = {}, files = [];
(function walk(d) { fs.readdirSync(d).forEach(f => { const p = path.join(d, f); if (fs.statSync(p).isDirectory()) walk(p); else if (/\.js$/.test(f)) files.push(p) }) })(SRC);
files.forEach(p => {
  const s = fs.readFileSync(p, 'utf8'); if (!/KPREV|function /.test(s)) return;
  let ast; try { ast = acorn.parse(s, { ecmaVersion: 'latest', sourceType: 'script', allowReturnOutsideFunction: true }) } catch (e) { return }
  const put = (k, node) => { FN[k] = (FN[k] || '') + s.slice(node.start, node.end) };
  (function visit(n) {
    if (!n || typeof n.type !== 'string') return;
    if (n.type === 'FunctionDeclaration' && n.id) {
      put(n.id.name, n);
      if (n.id.name === 'renderEl') (function cases(m) { if (!m || typeof m.type !== 'string') return; if (m.type === 'SwitchCase' && m.test && typeof m.test.value === 'string') put('renderEl:' + m.test.value, m); for (const k in m) { const v = m[k]; if (Array.isArray(v)) v.forEach(cases); else if (v && typeof v.type === 'string') cases(v) } })(n.body);
    }
    if (n.type === 'VariableDeclarator' && n.id && n.id.name === 'KPREV' && n.init && n.init.type === 'ObjectExpression')
      n.init.properties.forEach(pr => put('KPREV.' + (pr.key.value || pr.key.name), pr.value));
    for (const k in n) { const v = n[k]; if (k === 'parent') continue; if (Array.isArray(v)) v.forEach(visit); else if (v && typeof v.type === 'string') visit(v) }
  })(ast);
});

// one kind's literals: [where, the literal]
function literals(e) {
  const out = [];
  (e.css || []).forEach(([f, pat]) => {
    const fp = path.join(SRC, f); if (!fs.existsSync(fp)) { out.push([f, '(no such file)']); return }
    const re = new RegExp(pat), s = strip(fs.readFileSync(fp, 'utf8')).replace(/\/\*[\s\S]*?\*\//g, '');
    (s.match(/[^{}]+\{[^{}]*\}/g) || []).forEach(rule => { const sel = rule.slice(0, rule.indexOf('{')).trim(); if (!re.test(sel) || /^@|^(from|to|\d+%)/.test(sel)) return;
      const body = rule.slice(rule.indexOf('{') + 1).replace(/var\(--[\w-]+(?:,[^()]*)?\)/g, ''); (body.match(CSS_LIT) || []).forEach(m => out.push([f + ' ' + sel.slice(0, 40), m])) });
  });
  (e.js || []).forEach(name => {
    const src = FN[name]; if (src === undefined) { out.push([name, '(no such function)']); return }
    const s = strip(src).replace(/\/\*[\s\S]*?\*\//g, '');
    JS_LIT.forEach(re => (s.match(re) || []).forEach(m => out.push([name, m])));
  });
  return out;
}
// one kind's re-implemented parts: [where, the tag or the selector]; a tag holding one of the entry's own markers is its own part
function reused(e) {
  const out = [], own = (e.own || []).map(o => o[0]);
  (e.css || []).forEach(([f, pat]) => {
    const fp = path.join(SRC, f); if (!fs.existsSync(fp)) return;
    const re = new RegExp(pat), s = strip(fs.readFileSync(fp, 'utf8')).replace(/\/\*[\s\S]*?\*\//g, '');
    (s.match(/[^{}]+\{[^{}]*\}/g) || []).forEach(rule => { const sel = rule.slice(0, rule.indexOf('{')).trim(); if (!re.test(sel) || /^@/.test(sel)) return;
      sel.split(',').filter(x => re.test(x) && CSS_BUTTON.test(x)).forEach(x => out.push([f, x.trim().slice(0, 50) + ' (styles its own button)'])) });
  });
  (e.js || []).forEach(name => { const src = FN[name]; if (src === undefined) return;
    (strip(src).replace(/\/\*[\s\S]*?\*\//g, '').match(JS_REUSE) || []).forEach(m => { if (!own.some(o => m.indexOf(o) >= 0)) out.push([name, m.slice(0, 60)]) }) });
  return out;
}

const fails = [];
const named = TABLE.map(e => e.kind);
KINDS.filter(k => named.indexOf(k) < 0).forEach(k => fails.push('[reach] ' + k + ': not in the reach test (its parts in src/blocks/registry.js)'));
TABLE.filter(e => KINDS.indexOf(e.kind) < 0).forEach(e => fails.push('[reach] ' + e.kind + ': an entry for a kind the block registry does not have'));
// [nest] the block layouts' rows, read from core/state.js's literal (acorn): an embedded block's depth and its kind
const nestFails = (function () {
  const out = [], st = fs.readFileSync(path.join(SRC, 'core', 'state.js'), 'utf8');
  let pats = null; const lit = n => n.type === 'ArrayExpression' ? n.elements.map(lit) : n.type === 'ObjectExpression' ? Object.fromEntries(n.properties.map(p => [p.key.name || p.key.value, lit(p.value)])) : n.type === 'Literal' ? n.value : undefined;
  (function visit(n) { if (pats || !n || typeof n.type !== 'string') return; if (n.type === 'Property' && (n.key.name || n.key.value) === 'patterns' && n.value.type === 'ArrayExpression') { pats = lit(n.value); return }
    for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(visit); else if (v && typeof v.type === 'string') visit(v) } })(acorn.parse(st, { ecmaVersion: 'latest' }));
  if (!pats) return ['[nest] core/state.js: no D.blocks.patterns found'];
  const depth = (rows, host, where) => 1 + Math.max(0, ...(rows || []).filter(r => r && r.row === 'block').map(r => {
    if (KINDS.indexOf(r.kind) < 0) out.push('[nest] ' + where + ': an embedded block of no registry kind (' + r.kind + ')');
    if (host && r.kind === host) out.push('[nest] ' + where + ': ' + host + ' embeds its own kind');
    return depth(r.children, r.kind, where);
  }));
  pats.forEach(p => { const d = depth(p.rows, p.host, p.id); if (d > REG.nestMax) out.push('[nest] ' + p.id + ': ' + d + ' levels of blocks (allowed ' + REG.nestMax + ')') });
  return out;
})();
nestFails.forEach(f => fails.push(f));
TABLE.filter(e => !(e.c || []).length).forEach(e => fails.push('[reach] ' + e.kind + ': no value for the reach test to read'));
// the two ratchets, by kind: {literal: {kind: n}, reuse: {kind: n}}
const found = { literal: {}, reuse: {} }, counts = { literal: {}, reuse: {} };
TABLE.forEach(e => { found.literal[e.kind] = literals(e); found.reuse[e.kind] = reused(e); ['literal', 'reuse'].forEach(h => { counts[h][e.kind] = found[h][e.kind].length }) });
const nonzero = c => { const j = {}; Object.keys(c).sort().forEach(k => { if (c[k]) j[k] = c[k] }); return j };
if (!fs.existsSync(JSON_PATH)) { fs.writeFileSync(JSON_PATH, JSON.stringify({ literal: nonzero(counts.literal), reuse: nonzero(counts.reuse) }, null, 1) + '\n'); console.log('block check: ' + path.basename(JSON_PATH) + ' was missing: written from today\'s counts') }
let base = JSON.parse(fs.readFileSync(JSON_PATH, 'utf8')); base = { literal: base.literal || {}, reuse: base.reuse || {} };
if (process.argv.includes('--lower')) { ['literal', 'reuse'].forEach(h => { const j = {}; Object.keys(base[h]).sort().forEach(k => { const v = Math.min(base[h][k], counts[h][k] || 0); if (v) j[k] = v }); base[h] = j }); fs.writeFileSync(JSON_PATH, JSON.stringify(base, null, 1) + '\n') }
const lower = [], WORD = { literal: 'literals', reuse: 'parts re-implemented' };
['literal', 'reuse'].forEach(h => Object.keys(counts[h]).forEach(k => { const allowed = base[h][k] || 0, n = counts[h][k];
  if (n > allowed) fails.push('[' + h + '] ' + k + ': ' + n + ' ' + WORD[h] + ' (allowed ' + allowed + '): ' + found[h][k].slice(0, 6).map(x => x[0] + ' ' + x[1]).join('; ')); else if (n < allowed) lower.push(h + ' ' + k) }));
const sum = o => Object.keys(o).reduce((a, k) => a + o[k], 0);
console.log((fails.length ? 'FAIL' : 'ok  ') + ' blocks: ' + KINDS.length + ' kinds, ' + TABLE.length + ' in the reach test; ' + sum(counts.literal) + ' literals in ' + Object.keys(base.literal).length + ' kinds on the ratchet (allowed ' +
  sum(base.literal) + '), ' + TABLE.filter(e => !base.literal[e.kind]).length + ' kinds strict; ' + sum(counts.reuse) + ' parts re-implemented in ' + Object.keys(base.reuse).length + ' kinds on the ratchet (allowed ' + sum(base.reuse) + '), ' +
  TABLE.filter(e => !base.reuse[e.kind]).length + ' kinds strict; ' + fails.length + ' problems, ' + lower.length + ' counts to lower' + (lower.length ? ' (node tools/block_check.js --lower)' : ''));
fails.forEach(f => console.log('  ' + f));
if (process.argv.includes('--list')) ['literal', 'reuse'].forEach(h => Object.keys(found[h]).forEach(k => found[h][k].forEach(x => console.log('  ' + h + ': ' + k + ' | ' + x[0] + ' ' + x[1]))));
process.exit(fails.length ? 1 : 0);
