// The lists' check (call 72 R1, EDITOR_INDEX E7: a wall's vocabularies are definitions, one home each). node tools/vocab_check.js
// The wall's lists live in src/world/places.js (their one home): the categories (D.wall.cats, Marker Config › 2.1), the hierarchy levels
// (D.wall.levels, 2.2) and the condition scale (D.wall.conditions, 2.4 › Condition). Every other block, card, media, screen or world
// module reads a row by its key, through the lookups (wallCat, placeLevel, conditionStep), and keeps no copy of a list:
//   [keys]    no string literal or property name equal to a row's key (a mapping of its own: {intact: …}, step === "lost", a step group
//             ["ruin", "lost"]), but a pick: the value of a field that holds a key (category, status, step, steps, level), the way a place
//             or a block names its row. A word that is another vocabulary's in one module (the card's state "lost": the wall not found) is
//             declared in OTHER, with its reason
//   [words]   no string literal equal to a row's words in any language (its own words for a category, a level or a step)
//   [colours] no colour equal to a category's: a Color32 array [r, g, b] or its hex
// A copy fails the build, named by its file and line. Strict: no ratchet (call 72 brought the copies to 0). VOCAB_SRC=<dir> reads another
// copy of src/ (tests/test12f's [copy]).
const fs = require('fs'), path = require('path'), vm = require('vm');
let acorn; try { acorn = require(process.env.ACORN || 'acorn') } catch (e) { console.log('vocab_check.js needs acorn: npm install in lab_src/. ' + e.message); process.exit(2) }
const SRC = process.env.VOCAB_SRC || path.join(__dirname, '..', 'src'), HOME = path.join('world', 'places.js');
const SCANNED = ['blocks', 'card', 'media', 'screen', 'world'];
// a row's key that a module uses for another vocabulary of its own: [file, word, why]
const OTHER = [['card/states.js', 'lost', 'the card state Wall not found: the camera lost the wall (Card Controls › Loading & states), not the condition'],
  ['screen/main.js', 'lost', "the minimap's At: shown while the wall is lost (App › Screens › Main AR screen), not the condition"],
  ['world/wall-strip.js', 'lost', "the minimap's At, read where the mini-map is drawn (one element with the wall strip), not the condition"],
  ['world/edge-guide.js', 'lost', 'the look-away state Lost: tracking lost while the phone still points (LookAwayRule, call 106 c), not the condition']];
// the fields that hold a row's key: a pick, never a copy (value: a medal's rule picks a facet's value, round P10.7f)
const PICKS = /^(category|status|step|steps|level|value)$/;

// the lists, read by running their home in a sandbox (its tables only need T)
const box = { D: { wall: {} }, ui: {}, T: (en, pt) => ({ en, pt }), on() {} };
vm.runInNewContext(fs.readFileSync(path.join(SRC, HOME), 'utf8'), box, { filename: HOME });
const W = box.D.wall, LISTS = [['category', W.cats, 'Marker Config › 2.1'], ['level', W.levels, 'Marker Config › 2.2'], ['condition step', W.conditions, 'Marker Config › 2.4 › Condition']];
const keys = new Map(), words = new Map(), colours = new Map();
LISTS.forEach(([what, rows, home]) => (rows || []).forEach(r => {
  keys.set(r.key, `the ${what} key "${r.key}" (${home})`);
  Object.keys(r.name || {}).forEach(l => { const w = String(r.name[l] || '').trim(); if (w.length > 2) words.set(w, `the ${what} ${l.toUpperCase()} words "${w}" (${home})`) });
  if (Array.isArray(r.color)) { colours.set(r.color.join(','), `the ${what} colour [${r.color.join(', ')}] (${home})`); colours.set('#' + r.color.map(v => (v < 16 ? '0' : '') + v.toString(16)).join('').toLowerCase(), `the ${what} colour (${home})`) }
}));

// every node of a tree (acorn's, plain objects), with its parent
function walk(n, f, up) { if (!n || typeof n.type !== 'string') return; f(n, up); for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(c => c && typeof c.type === 'string' && walk(c, f, n)); else if (v && typeof v.type === 'string' && k !== 'loc') walk(v, f, n) } }
// a literal that is a pick: the value of a key-holding field, or an item of an array that is one
const pickName = p => p && p.type === 'Property' && !p.computed && PICKS.test(p.key.name || p.key.value || '');
const copies = [];
function scan(file) {
  const rel = path.relative(SRC, file), src = fs.readFileSync(file, 'utf8');
  let ast; try { ast = acorn.parse(src, { ecmaVersion: 2022, locations: true }) } catch (e) { copies.push([rel, 0, 'does not parse: ' + e.message]); return }
  const other = OTHER.filter(o => o[0] === rel.split(path.sep).join('/')).map(o => o[1]), parents = new Map();
  walk(ast, (n, up) => {
    parents.set(n, up);
    const at = n.loc ? n.loc.start.line : 0;
    if (n.type === 'Literal' && typeof n.value === 'string') {
      const v = n.value.trim(), pick = (pickName(up) && up.value === n) || (up && up.type === 'ArrayExpression' && pickName(parents.get(up)));
      if (keys.has(v)) { if (!pick && other.indexOf(v) < 0) copies.push([rel, at, keys.get(v)]) }
      else if (words.has(v)) copies.push([rel, at, words.get(v)]);
      else if (colours.has(v.toLowerCase())) copies.push([rel, at, colours.get(v.toLowerCase())]);
    }
    if (n.type === 'Property' && !n.computed && n.key && n.key.type === 'Identifier' && keys.has(n.key.name) && other.indexOf(n.key.name) < 0) copies.push([rel, at, 'a property named after ' + keys.get(n.key.name)]);
    if (n.type === 'ArrayExpression' && n.elements.length === 3 && n.elements.every(e => e && e.type === 'Literal' && typeof e.value === 'number')) {
      const c = n.elements.map(e => e.value).join(','); if (colours.has(c)) copies.push([rel, at, colours.get(c)]);
    }
  });
}
let files = 0;
SCANNED.forEach(dir => { const d = path.join(SRC, dir); if (!fs.existsSync(d)) return;
  (function rec(x) { fs.readdirSync(x).sort().forEach(f => { const q = path.join(x, f); if (fs.statSync(q).isDirectory()) rec(q); else if (f.endsWith('.js') && path.relative(SRC, q) !== HOME) { files++; scan(q) } }) })(d) });
copies.forEach(c => console.log(`  [lists] src/${c[0].replace(/\\/g, '/')}:${c[1]} keeps its own copy: ${c[2]}`));
console.log((copies.length ? 'FAIL' : 'ok  ') + ` lists: ${W.cats.length} categories, ${W.levels.length} levels, ${W.conditions.length} condition steps, one home (src/${HOME.replace(/\\/g, '/')}); ${copies.length} copies in ${files} modules (allowed 0)`);
process.exit(copies.length ? 1 : 0);
