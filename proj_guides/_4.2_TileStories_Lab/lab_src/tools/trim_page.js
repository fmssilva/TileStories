// trim_page.js: build.py's last step on the page's script (stdin -> stdout). Takes out what a browser never needs and a size cap counts:
// block comments, // comments (whole lines or line ends), blank lines, each line's indentation and trailing spaces. Lines inside a template literal or a multi-line string are never
// touched. Proof it changes no code: the token stream (comments aside) of the input and the output is compared, and a difference exits 1.
let acorn; try { acorn = require(process.env.ACORN || 'acorn') } catch (e) { console.error('trim_page.js needs acorn: npm install in lab_src/. ' + e.message); process.exit(2) }
const orig = require('fs').readFileSync(0, 'utf8');
const OPT = { ecmaVersion: 'latest', sourceType: 'script', allowReturnOutsideFunction: true };
// stage 1: block comments go (one that spans lines leaves a newline, so no statement ends differently)
const blocks = [], tokens = []; const tk = t => t.type.label + '|' + (t.value === undefined ? '' : String(t.value));
acorn.parse(orig, Object.assign({ onToken: t => tokens.push(tk(t)), onComment: (block, text, start, end) => { if (block) blocks.push([start, end, text.includes('\n')]) } }, OPT));
let src = orig; for (let i = blocks.length - 1; i >= 0; i--) src = src.slice(0, blocks[i][0]) + (blocks[i][2] ? '\n' : ' ') + src.slice(blocks[i][1]);
const lineOf = [0]; for (let i = 0; i < src.length; i++) if (src[i] === '\n') lineOf.push(i + 1);
const lineAt = pos => { let lo = 0, hi = lineOf.length - 1; while (lo < hi) { const m = (lo + hi + 1) >> 1; if (lineOf[m] <= pos) lo = m; else hi = m - 1 } return lo };
const keep = new Set(), openLine = new Set(), lineComments = new Map();
acorn.parse(src, Object.assign({
  onToken: t => {
    const a = lineAt(t.start), b = lineAt(t.end - 1);
    if (b > a && (t.type.label === 'template' || t.type.label === 'string' || t.type.label === 'regexp')) { openLine.add(a); for (let l = a + 1; l <= b; l++) keep.add(l) }
  },
  onComment: (block, text, start) => { if (!block) lineComments.set(lineAt(start), start - lineOf[lineAt(start)]) }
}, OPT));
const out = src.split('\n').map((line, i) => {
  if (keep.has(i)) return line;
  if (lineComments.has(i)) { line = line.slice(0, lineComments.get(i)); if (line.trim() === '') return null }
  const t = openLine.has(i) ? line.trimStart() : line.trim();
  return t === '' ? null : t;
}).filter(l => l !== null).join('\n');
const again = []; acorn.parse(out, Object.assign({ onToken: t => again.push(tk(t)) }, OPT));
if (again.length !== tokens.length || again.some((t, i) => t !== tokens[i])) { console.error('trim_page.js: the trimmed script differs in its tokens'); process.exit(1) }
process.stdout.write(out);
