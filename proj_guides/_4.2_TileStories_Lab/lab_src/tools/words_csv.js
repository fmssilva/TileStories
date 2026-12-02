// UI words as a Unity string-table CSV with stable keys: node tools/words_csv.js [--check]
// Reads the words' one home (src/core/words.js: REALSTR from realstrings.json + LABSTR, and TXAUD's audience cells) and writes
// ui_words.csv beside this folder: Key, Id (empty: Unity assigns), Shared Comments (its owner part, then where it shows), English(en),
// Portuguese(pt). A word with an audience's own text adds a row "<key>.expert" (the row's text is Fun's and every other audience's).
// Keys are the words' own ids (lower snake case, never renamed: the Lab, the Editor's Aa bars and Unity's StringTable share them).
// --check: fails (exit 1) on a duplicate key, a key that is not lower snake case, an empty English text, or a CSV out of date.
// Unity (M2 kit part 3): the words importer splits it into each domain's own word file by the owner part (no Localization package).
const fs = require('fs'), path = require('path'), vm = require('vm');
const ROOT = path.join(__dirname, '..'), OUT = path.join(ROOT, 'ui_words.csv');
const src = fs.readFileSync(path.join(ROOT, 'src', 'core', 'words.js'), 'utf8');
const real = JSON.parse(fs.readFileSync(path.join(ROOT, 'src', 'core', 'realstrings.json'), 'utf8'));
// the two literals, run alone (T makes {en, pt}); nothing else of the page is needed
const cut = (from, to) => { const a = src.indexOf(from), b = src.indexOf(to, a); if (a < 0 || b < 0) throw new Error('words.js: ' + from + ' not found'); return src.slice(a, b) };
const box = { T: (en, pt) => ({ en, pt }) };
vm.runInNewContext(cut('var LABSTR=', 'D.words.tx={};') + '\n' + cut('var TXAUD=', 'Object.keys(TXAUD).forEach') + '\nthis.LABSTR=LABSTR;this.TXAUD=TXAUD;', box);
const rows = real.concat(box.LABSTR).filter(r => r[1] !== 'retired');
const q = s => { s = String(s == null ? '' : s); return /[",\r\n]/.test(s) ? '"' + s.replace(/"/g, '""') + '"' : s };
const lines = ['Key,Id,Shared Comments,English(en),Portuguese(pt)'], bad = [], seen = {};
rows.forEach(r => {
  const [key, owner, where, en, pt] = r;
  if (seen[key]) bad.push('duplicate key ' + key); seen[key] = 1;
  if (!/^[a-z0-9_]+$/.test(key)) bad.push('key not lower snake case: ' + key);
  if (!String(en || '').trim()) bad.push('no English text: ' + key);
  lines.push([key, '', owner + ' · ' + where, en, pt].map(q).join(','));
  const a = box.TXAUD[key];
  if (a && a.expert) lines.push([key + '.expert', '', owner + ' · Expert\'s own words (the row above: every other audience)', a.expert.en, a.expert.pt].map(q).join(','));
});
Object.keys(box.TXAUD).forEach(k => { if (!seen[k]) bad.push('audience words for a key with no row: ' + k) });
const csv = lines.join('\r\n') + '\r\n';
if (process.argv.includes('--check')) {
  const old = fs.existsSync(OUT) ? fs.readFileSync(OUT, 'utf8') : '';
  if (old !== csv) bad.push('ui_words.csv is out of date: run node tools/words_csv.js');
  bad.forEach(b => console.log('FAIL ' + b));
  console.log((bad.length ? 'FAILED ' : 'ok   ') + 'words csv: ' + rows.length + ' keys, ' + (lines.length - 1 - rows.length) + ' audience rows, ' + bad.length + ' problems');
  process.exit(bad.length ? 1 : 0);
}
if (bad.length) { bad.forEach(b => console.log('FAIL ' + b)); process.exit(1) }
fs.writeFileSync(OUT, csv);
console.log('wrote ' + path.relative(ROOT, OUT) + ': ' + rows.length + ' keys, ' + (lines.length - 1 - rows.length) + ' audience rows');
