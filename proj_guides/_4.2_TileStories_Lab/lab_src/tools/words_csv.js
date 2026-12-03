// UI words as a Unity string-table CSV with stable keys: node tools/words_csv.js [--check]
// Reads the words' one home (src/core/words.js: REALSTR from realstrings.json + LABSTR, and TXAUD's audience cells) and writes
// ui_words.csv beside this folder: Key, Id (empty: Unity assigns), Shared Comments (its owner part, then where it shows), English(en),
// Portuguese(pt), Domain (the Unity domain that owns the word: DOMAINS below, the Lab's one table of owner part -> domain). A word with an audience's own text adds a row "<key>.expert" (the row's text is Fun's and every other audience's).
// Keys are the words' own ids (lower snake case, never renamed: the Lab, the Editor's Aa bars and Unity's StringTable share them).
// --check: fails (exit 1) on a duplicate key, a key that is not lower snake case, an empty English text, an owner part with no domain,
// or a CSV out of date.
// Unity (M2 kit part 3): the words importer splits it into each domain's own word file by the Domain column (no Localization package).
const fs = require('fs'), path = require('path'), vm = require('vm');
const ROOT = path.join(__dirname, '..'), OUT = path.join(ROOT, 'ui_words.csv');
const src = fs.readFileSync(path.join(ROOT, 'src', 'core', 'words.js'), 'utf8');
const real = JSON.parse(fs.readFileSync(path.join(ROOT, 'src', 'core', 'realstrings.json'), 'utf8'));
// the two literals, run alone (T makes {en, pt}); nothing else of the page is needed
const cut = (from, to) => { const a = src.indexOf(from), b = src.indexOf(to, a); if (a < 0 || b < 0) throw new Error('words.js: ' + from + ' not found'); return src.slice(a, b) };
const box = { T: (en, pt) => ({ en, pt }), TAud: by => { const o = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { o[l + '|' + a] = by[a][l] })); return o } };
const OUT_WALL = path.join(ROOT, 'wall_words.csv');
vm.runInNewContext(cut('var LABSTR=', 'D.words.tx={};') + '\n' + cut('var TXAUD=', 'Object.keys(TXAUD).forEach') + '\nvar D={wall:{}};' + cut('D.wall.words=', '/*wall-words-end*/') + '\nthis.LABSTR=LABSTR;this.TXAUD=TXAUD;this.WALLW=D.wall.words;', box);
const rows = real.concat(box.LABSTR).filter(r => r[1] !== 'retired');
// Which Unity domain owns each owner part's words: an exact part id first, else the longest prefix. A new part with no line fails --check.
const DOMAINS = { exact: {
    's5viewer': 'Services', 'eg:Media': 'Services', 'ap:c:recon': 'Services',
    'm3': 'Guide', 'exp:offers': 'Guide',
    'pl:links': 'Wall', 'wall:time': 'WallTime', 'exp:time': 'WallTime', 'mk:time': 'WallTime', 'wall:geo': 'Geo',
    'gt:stories': 'Stories', 'exp:moments': 'Stories', 'exp:moment': 'Stories',
    'exp:route': 'Routes', 'exp:mine': 'Routes', 'exp:suggest': 'Routes', 'ap:welcome': 'Routes',
    'exp:rally': 'Games', 'exp:hunt': 'Games', 'exp:sort': 'Games', 'exp:puzzle': 'Games', 'exp:family': 'Games', 'exp:quest': 'Games', 'exp:challenge': 'Games', 'pl:questions': 'Games',
    's7end': 'Album', 'ap:capture': 'Album', 'ap:album': 'Album',
    'ap:feedback': 'Feedback', 'exp:sharedplay': 'SharedPlay' },
  prefix: [['bd:', 'Card'], ['el:', 'Card'], ['s1', 'Card'], ['s2', 'Card'], ['s3', 'Card'], ['s5', 'Card'],
    ['s7', 'Guide'], ['gd:', 'Guide'], ['gt:', 'Guide'],
    ['ap:', 'AppShell'], ['s8', 'AppShell'], ['s9', 'AppShell'],
    ['pol:', 'Services'], ['ml:', 'Services'], ['s0', 'DevTools'],
    ['wall:', 'Wall'], ['tap:', 'Wall'], ['g:10', 'Find'], ['wsc:', 'Stories']] };
const domainOf = owner => { if (DOMAINS.exact[owner]) return DOMAINS.exact[owner]; let best = ''; let d = '';
  DOMAINS.prefix.forEach(p => { if (owner.indexOf(p[0]) === 0 && p[0].length > best.length) { best = p[0]; d = p[1] } }); return d };
const q = s => { s = String(s == null ? '' : s); return /[",\r\n]/.test(s) ? '"' + s.replace(/"/g, '""') + '"' : s };
const lines = ['Key,Id,Shared Comments,English(en),Portuguese(pt),Domain'], bad = [], seen = {}, unowned = {};
rows.forEach(r => {
  const [key, owner, where, en, pt] = r;
  if (seen[key]) bad.push('duplicate key ' + key); seen[key] = 1;
  if (!/^[a-z0-9_]+$/.test(key)) bad.push('key not lower snake case: ' + key);
  if (!String(en || '').trim()) bad.push('no English text: ' + key);
  const dom = domainOf(owner); if (!dom) unowned[owner] = (unowned[owner] || 0) + 1;
  lines.push([key, '', owner + ' · ' + where, en, pt, dom].map(q).join(','));
  const a = box.TXAUD[key];
  if (a && a.expert) lines.push([key + '.expert', '', owner + ' · Expert\'s own words (the row above: every other audience)', a.expert.en, a.expert.pt, dom].map(q).join(','));
});
Object.keys(unowned).forEach(o => bad.push('owner part with no domain (tools/words_csv.js DOMAINS): ' + o + ' (' + unowned[o] + ' words)'));
Object.keys(box.TXAUD).forEach(k => { if (!seen[k]) bad.push('audience words for a key with no row: ' + k) });
const csv = lines.join('\r\n') + '\r\n';
// the wall's own words (D.wall.words, round L3d): its word file, the same keys; a word with audience cells: the row is Fun's, "<key>.expert" Expert's
const wl = ['Key,Id,Shared Comments,English(en),Portuguese(pt)'];
Object.keys(box.WALLW).forEach(k => { const v = box.WALLW[k]; if (!seen[k]) bad.push('a wall word for a key with no row: ' + k);
  if (v.en !== undefined) wl.push([k, '', 'the wall\'s own word over the app\'s', v.en, v.pt].map(q).join(','));
  else { wl.push([k, '', 'the wall\'s own word over the app\'s', v['en|fun'], v['pt|fun']].map(q).join(',')); wl.push([k + '.expert', '', 'Expert\'s own words', v['en|expert'], v['pt|expert']].map(q).join(',')) } });
const csvWall = wl.join('\r\n') + '\r\n';
if (process.argv.includes('--check')) {
  const old = fs.existsSync(OUT) ? fs.readFileSync(OUT, 'utf8') : '';
  if (old !== csv) bad.push('ui_words.csv is out of date: run node tools/words_csv.js');
  if ((fs.existsSync(OUT_WALL) ? fs.readFileSync(OUT_WALL, 'utf8') : '') !== csvWall) bad.push('wall_words.csv is out of date: run node tools/words_csv.js');
  bad.forEach(b => console.log('FAIL ' + b));
  console.log((bad.length ? 'FAILED ' : 'ok   ') + 'words csv: ' + rows.length + ' keys, ' + (lines.length - 1 - rows.length) + ' audience rows, ' + bad.length + ' problems');
  process.exit(bad.length ? 1 : 0);
}
if (bad.length) { bad.forEach(b => console.log('FAIL ' + b)); process.exit(1) }
fs.writeFileSync(OUT, csv);
fs.writeFileSync(OUT_WALL, csvWall);
console.log('wrote ' + path.relative(ROOT, OUT) + ': ' + rows.length + ' keys, ' + (lines.length - 1 - rows.length) + ' audience rows');
