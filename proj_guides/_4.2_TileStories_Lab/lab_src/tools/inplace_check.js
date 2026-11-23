// The Editor's "edit in place" check (call 75 d, EDITOR_INDEX §0.1). node tools/inplace_check.js
// A list of things is drawn as its accordion directly: each collapsed row is the table's line, and opening it edits that thing right
// there. So no Editor drawing draws the same list twice, once as a table's rows and once as foldouts: within one drawing (a function,
// an edPart, a joiner), a list walked by .map / .forEach whose step writes a table row ("<tr") and walked again by a step that makes a
// foldout (fo(...)) is a summary table above its accordion, and fails the build, named by its file and line. Strict, 0 allowed.
// It also fails a table whose picked row opens a slot under it ("<tr class=\"slot\""): the older pattern the Editor folded into
// accordions (EDITOR_INDEX §0.1); 0 allowed, each named by its file and line. INPLACE_SRC=<dir> reads another copy of src/
// (tests/test12g's [inplace]).
const fs = require('fs'), path = require('path');
let acorn; try { acorn = require(process.env.ACORN || 'acorn') } catch (e) { console.log('inplace_check.js needs acorn: npm install in lab_src/. ' + e.message); process.exit(2) }
const SRC = process.env.INPLACE_SRC || path.join(__dirname, '..', 'src');

function walk(n, f) { if (!n || typeof n.type !== 'string') return; f(n); for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(c => c && typeof c.type === 'string' && walk(c, f)); else if (v && typeof v.type === 'string' && k !== 'loc') walk(v, f) } }
// what a step writes: a table row (a string holding "<tr") and / or a foldout (a call of fo)
function stepDraws(fn) {
  const out = { row: false, fold: false };
  walk(fn.body, n => {
    if (n.type === 'Literal' && typeof n.value === 'string' && /<tr[\s>]/.test(n.value)) out.row = true;
    if (n.type === 'TemplateElement' && /<tr[\s>]/.test(n.value.raw)) out.row = true;
    if (n.type === 'CallExpression' && n.callee.type === 'Identifier' && n.callee.name === 'fo') out.fold = true;
  });
  return out;
}
// the shared scope's two halves (core/open.js opens it, core/boot.js closes it) parse only together and draw nothing of the Editor
const SCOPE_HALVES = ['core/open.js', 'core/boot.js'];
const twice = [], slots = [];
let files = 0, drawings = 0;
function scan(file, src, ast) {
  const rel = path.relative(SRC, file).split(path.sep).join('/');
  if (!ast) { twice.push([rel, 0, 'does not parse']); return }
  const lineOf = i => src.slice(0, i).split('\n').length;
  let m; const re = /<tr class=\\?"slot/g; while ((m = re.exec(src))) slots.push([rel, lineOf(m.index)]);
  // each drawing: a function whose own body walks lists (a nested function is its own drawing, so a table and an accordion drawn by two
  // different parts of one module are two drawings)
  walk(ast, fn => {
    if (!/Function/.test(fn.type)) return;
    const lists = new Map();
    (function own(n) {
      if (!n || typeof n.type !== 'string') return;
      if (n !== fn && /Function/.test(n.type) && !isStep(n)) return;
      if (n.type === 'CallExpression' && n.callee.type === 'MemberExpression' && !n.callee.computed && /^(map|forEach)$/.test(n.callee.property.name) && n.arguments[0] && /Function/.test(n.arguments[0].type)) {
        const list = src.slice(n.callee.object.start, n.callee.object.end).replace(/\s+/g, ''), d = stepDraws(n.arguments[0]);
        const e = lists.get(list) || { row: 0, fold: 0 };
        if (d.row) e.row = e.row || n.loc.start.line; if (d.fold && !d.row) e.fold = e.fold || n.loc.start.line; lists.set(list, e);
      }
      for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(c => c && typeof c.type === 'string' && own(c)); else if (v && typeof v.type === 'string' && k !== 'loc') own(v) }
    })(fn.body);
    drawings++;
    lists.forEach((e, list) => { if (e.row && e.fold) twice.push([rel, e.row, `draws ${list} twice: as a table's rows (line ${e.row}) and as foldouts (line ${e.fold}); draw the accordion only, its collapsed line the table's`]) });
  });
  // a step of a .map / .forEach belongs to the drawing that walks the list
  function isStep(n) { return stepParents.has(n) }
}
// the functions passed to .map / .forEach (found first, so a drawing reads its own steps)
const stepParents = new Set();
function steps(ast) { walk(ast, n => { if (n.type === 'CallExpression' && n.callee.type === 'MemberExpression' && !n.callee.computed && /^(map|forEach)$/.test(n.callee.property.name) && n.arguments[0] && /Function/.test(n.arguments[0].type)) stepParents.add(n.arguments[0]) }) }
(function rec(x) {
  fs.readdirSync(x).sort().forEach(f => {
    const q = path.join(x, f);
    if (fs.statSync(q).isDirectory()) rec(q);
    else if (f.endsWith('.js') && SCOPE_HALVES.indexOf(path.relative(SRC, q).split(path.sep).join('/')) < 0) { files++; const src = fs.readFileSync(q, 'utf8'); let ast = null; try { ast = acorn.parse(src, { ecmaVersion: 2022, locations: true }) } catch (e) { } if (ast) steps(ast); scan(q, src, ast) }
  });
})(SRC);
twice.forEach(c => console.log(`src/${c[0]}:${c[1]} ${c[2]}`));
console.log(`${twice.length || slots.length ? 'FAIL' : 'ok  '} in place: ${twice.length} lists drawn twice (a table and its accordion) in ${drawings} drawings of ${files} modules (allowed 0); ${slots.length} tables with a picked row's slot (allowed 0)` +
  (slots.length ? ` (${slots.map(s => 'src/' + s[0] + ':' + s[1]).join(', ')})` : ''));
process.exit(twice.length || slots.length ? 1 : 0);
