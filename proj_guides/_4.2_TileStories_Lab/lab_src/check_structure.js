// The Lab's structure check (PROTOTYPE_STRUCTURE.md, "Rules"): node check_structure.js [--write-baseline]
// Counts, over the modules in build.py's order:
//   wraps     - a function saved and replaced by one that calls it (var fOld=f; f=function(){...fOld()...})
//   replaces  - a function assigned again by a later module
//   redeclared - a function declared in more than one module
//   defaults  - a value of a state root (D, P, ui, LAB: STATE_MAP.md) set at the top level of more than one module
//   sRefs     - references to the old one root S (S.x, S[k], S itself): the state lives in its four roots, none left
//   langRefs  - references to the old field P.lang: the visitor's language is P.profile.lang, read through the language service (langNow)
//   langCompares - a language code compared to a literal (lang === "pt", l !== "en") outside src/services/language.js: a word goes in the
//              word table, a locale comes from langLocale(), a grammar rule from a pack (langPack): LANG_MOTION_MAP.md §3.1
//   screenWrites - writes of the router's state (ui.view, ui.stop, ui.history, ui.overlays, ui.device) outside src/screen/: every
//              change of what the phone shows goes through the router (go, sheetTo, setOverlay, back; screen/router.js)
//   widgets  - an Editor widget built outside src/editor/kit.js (the one kit: THEME_MAP.md §4): a string literal holding a control
//              (<select, <textarea, an <input, a <details foldout) or the kit's own markup (class="row", class="seg", class="badge",
//              class="prop", data-help=); a visitor's own field on the phone (the Ask box, the music's volume) carries data-visitor
//   reduceClass - the old Reduce Motion class: a .reduce selector (a style, or a selector string in a module), a "reduce" class set or
//              read (classList), or the @media (prefers-reduced-motion) bypass in a style. The resolved motion is the theme's class
//              ts-motion-<follow|calm|reduced> and a module asks motionOf(kind): LANG_MOTION_MAP.md §3.2
//   unplaced - a foldout no node of the Editor's tree places (editor/tree.js, EDITOR_MIGRATION_MAP §4.1): a literal id passed to fo() at
//              depth 1 (the top of its tab's document) or to edPart(), that is neither a node's foldout nor a part of ED_PLAN (an id made
//              at run time, "sec:"+id, is placed with its parent)
//   sectionNumbers - a section number written in a module (a string that starts "3 · ", or a heading's "<span class="acct">2 · "):
//              the engine (editor/plan.js) writes every node's number from the registry, no module writes one
//   oldFinders - round P10.7b (study _4.6 §2.4, §5.2): one finder (world/find-plan.js findQuery) and one place row (world/places.js
//              placeRow). Counts a matcher or a row builder the merge removed, by its name (mainResults, mainResultsHtml, xpMatch,
//              xpPlaceRows, ui.mainQ, ui.xpQ: declared, assigned or read), a findQuery or placeRow declared anywhere but its home or
//              more than once, and the agent's find not running findQuery
//   removed - round P10.7e (study _4.6 §5.2, _4.6.1 §9): what the search and the visit's time merged away, by its name (identifiers, a
//              member's name and string literals; comments not counted): G.cam.route (Ask's numbered route), mainLenses, xpMatch,
//              routeStopTrim, routeFit, routeLate, ROUTE_PACE, rt_drop (its word), make_route (the agent's tool, now list_add); round
//              P10.7f's migrations: D.guide.tePicks (tePicks) and KWORDS.related.hand (now the places' Linked places), D.wall.badges and
//              badgesEarned (now D.wall.medals, medalsEarned); and one filter reader: facetFilter declared once, in world/find-plan.js
//   unsliced - round L2d (_6.0 §3, services/slices.js): a visitor key or a browser store no save slice declares: a P.<key> (the root P, never
//              a function's own variable P) whose path no slice, SESSION_STATE or LAB entry names, or a localStorage key (getItem, setItem,
//              removeItem: a literal, a constant, a prefix + id, a wrapper's argument) that no slice's stores nor LAB_STORES starts it
// and one rule: no module or style is named after a version (v3.js, v8b.css...), so the layers cannot come back.
//   lookReads - a look's values read outside the effects foundation (merge P4.0): motionById / effectById called, or D.blocks.motions /
//              D.blocks.effects read, in a module other than core/effects.js (the resolver), core/catalogues.js and core/state.js (where
//              they are defined) and the Editor (src/editor/: it edits the looks); D.effects.looks read there too, and in a world module
//              (src/world/: the wall's drawing, merge P4.1) a look read straight (effectLook(s), effectKnobs, effectMerge). A played
//              effect's values come from effectResolve
//   effectGates - an old Reduce Motion gate on an effect: motionOf / reduceMotion / motionCalm asked in an effect's module (card/motion.js,
//              card/effects.js, world/markers.js), or a .ts-motion-reduced / .ts-motion-calm rule on an effect's class (an entrance .mv,
//              .drift, .shine, .pulse, .floatpin, a marker .mk, a picture's .self-zoom / .self-pan) in a style: the visitor gate is
//              core/effects.js effectGate, and a style keys a quieter form on the class the resolver sets (.fx-still, .fx-reduced)
// structure_baseline.json holds the allowed counts: a count may only go down (all are 0).
const fs = require('fs'), path = require('path');
// acorn: package.json's devDependency (npm install, once, in this folder); ACORN=<path> names another copy
let acorn; try { acorn = require(process.env.ACORN || 'acorn') } catch (e) { console.log('check_structure.js needs acorn: run "npm install" in ' + __dirname + ' (package.json), or set ACORN to a copy of it. ' + e.message); process.exit(2) }
const D = __dirname, BASE = path.join(D, 'structure_baseline.json');
const py = fs.readFileSync(path.join(D, 'build.py'), 'utf8');
const pyList = name => JSON.parse(py.match(new RegExp(name + ' = (\\[[\\s\\S]*?\\])'))[1].replace(/'/g, '"'));
const MODULES = pyList('MODULES'), STYLES = pyList('STYLES');
const versioned = MODULES.concat(STYLES).filter(f => /^v\d/.test(path.basename(f)));
const fn = {}, st = {}, errors = [];
const F = n => (fn[n] = fn[n] || { def: [], wrap: [], replace: [] });
const mpath = n => n.type === 'Identifier' ? n.name : n.type === 'MemberExpression' && !n.computed ? ((o => o && o + '.' + n.property.name)(mpath(n.object))) : null;
const isFn = n => n && (n.type === 'FunctionExpression' || n.type === 'ArrowFunctionExpression');
// the modules share one function scope (the first opens it, the last closes it): parse the joined code, then attribute by offset
let joined = '', starts = [];
// tests only (MUTATE, tests/test13u): STRUCT_MUT="<module>|<text>|<new text>" changes one module's text in memory, never on disk
const SMUT = process.env.STRUCT_MUT ? process.env.STRUCT_MUT.split('|') : null;
MODULES.forEach(m => { starts.push([joined.length, m]); let t = fs.readFileSync(path.join(D, m), 'utf8'); if (SMUT && SMUT[0] === m) t = t.split(SMUT[1]).join(SMUT[2]); joined += t + '\n' });
const owner = pos => { let o = starts[0][1]; for (const [s, m] of starts) { if (s <= pos) o = m; else break } return o };
let ast; try { ast = acorn.parse(joined, { ecmaVersion: 'latest', sourceType: 'script', allowReturnOutsideFunction: true }) } catch (e) { console.log('PARSE ERROR', e.message, 'in', owner(e.pos)); process.exit(2) }
let body = ast.body; const iife = body.find(s => s.type === 'ExpressionStatement' && s.expression.type === 'CallExpression' && isFn(s.expression.callee));
if (iife) body = iife.expression.callee.body.body;
const saved = {}, screenWrites = [];
const ROUTED = /^ui\.(view|stop|history|overlays|device)$/;
const visit = list => list.forEach(s => {
  const m = owner(s.start);
  if (s.type === 'FunctionDeclaration') { F(s.id.name).def.push(m); return }
  if (s.type === 'VariableDeclaration') s.declarations.forEach(d => {
    if (d.init && d.init.type === 'Identifier' && d.id.name !== d.init.name && d.id.name.indexOf(d.init.name) === 0) saved[d.init.name] = m;
    if (isFn(d.init)) F(d.id.name).def.push(m) });
  if (s.type === 'ExpressionStatement') (s.expression.type === 'SequenceExpression' ? s.expression.expressions : [s.expression]).forEach(x => {
    if (x.type === 'CallExpression' && isFn(x.callee) && x.callee.body.type === 'BlockStatement') { visit(x.callee.body.body); return }
    if (x.type !== 'AssignmentExpression' || x.operator !== '=') return; const p = mpath(x.left); if (!p) return;
    if (x.left.type === 'Identifier' && isFn(x.right)) { if (saved[p]) { F(p).wrap.push(m); delete saved[p] } else F(p).replace.push(m); return }
    if (/^(D|P|ui|LAB)\./.test(p)) (st[p] = st[p] || new Set()).add(m) });
});
visit(body);
// the old root: every identifier S that is not a property name (x.S, {S: 1})
const sRefs = [];
(function walk(n, parent, key) {
  if (!n || typeof n.type !== 'string') return;
  if (n.type === 'Identifier' && n.name === 'S' && !(parent && ((parent.type === 'MemberExpression' && key === 'property' && !parent.computed) || (parent.type === 'Property' && key === 'key' && !parent.computed && !parent.shorthand)))) sRefs.push(owner(n.start));
  for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(x => walk(x, n, k)); else if (v && typeof v.type === 'string') walk(v, n, k) }
})(ast, null, null);
// the old field P.lang, and a language code compared to a literal outside the language service (a pattern id's p[0]==="pt" is not one;
// Greek's "el" is left out: it is the element kind's name)
const langRefs = [], langCompares = [], LANG_CODE = /^(en|pt|fr|es|de|it|nl|sv|da|nb|fi|pl|cs|hu|ro|tr|ru|uk|hi|ja|ko|ca|gl|eu|zh)(-[A-Za-z]+)?$/;
(function walk(n) {
  if (!n || typeof n.type !== 'string') return;
  if (n.type === 'MemberExpression' && !n.computed && n.object.type === 'Identifier' && n.object.name === 'P' && n.property.name === 'lang') langRefs.push(owner(n.start));
  if (n.type === 'BinaryExpression' && /^[=!]==?$/.test(n.operator) && owner(n.start) !== 'src/services/language.js') {
    const lit = [n.left, n.right].find(x => x.type === 'Literal' && typeof x.value === 'string' && LANG_CODE.test(x.value)), other = lit === n.left ? n.right : n.left;
    if (lit && !(other.type === 'MemberExpression' && other.computed && other.property.type === 'Literal' && typeof other.property.value === 'number')) langCompares.push(owner(n.start) + ': ' + joined.slice(n.start, n.end).slice(0, 60));
  }
  for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(walk); else if (v && typeof v.type === 'string') walk(v) }
})(ast);
// an Editor widget outside the kit: every string literal (and template quasi) of a module but kit.js
const WIDGET = /<select\b|<textarea\b|<details\b|class="(row|seg|badge|prop)[\s"]|data-help=|<input\b(?![^]*data-visitor)/, widgets = [];
(function walk(n) {
  if (!n || typeof n.type !== 'string') return;
  const txt = n.type === 'Literal' && typeof n.value === 'string' ? n.value : n.type === 'TemplateElement' ? n.value.cooked : null;
  if (txt !== null && WIDGET.test(txt) && owner(n.start) !== 'src/editor/kit.js') widgets.push(owner(n.start) + ': ' + txt.slice(0, 60));
  for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(walk); else if (v && typeof v.type === 'string') walk(v) }
})(ast);
// the Editor's tree: every foldout at the top of a document, and every part drawn alone, placed on a node; no module writes a number
const TREE = (() => { const src = fs.readFileSync(path.join(D, 'src/editor/tree.js'), 'utf8'); return new Function('LAB_ONLY', '__EDINDEX__', 'console', src + ';return {ED_TABS, ED_NODES, ED_PLAN, ED_ROOTS}')(['lab', 'LAB ONLY'], { tabs: {}, nodes: {} }, { warn() {} }) })();
// (the index is build.py's to embed: the placement check needs only the Lab's own tree)
const PLACED = new Set(Object.values(TREE.ED_ROOTS)); TREE.ED_NODES.forEach(n => PLACED.add(n.fo || 'n:' + n.id));
TREE.ED_TABS.forEach(t => (t.head || []).concat(t.tail || []).forEach(q => q.part && PLACED.add(q.part)));
(function walk(parts) { (parts || []).forEach(q => { if (!q || typeof q !== 'object') return; ['fo', 'all', 'part'].forEach(k => { if (typeof q[k] === 'string') PLACED.add(q[k]) }); walk(q.parts); walk(q.add) }) })([].concat(...Object.values(TREE.ED_PLAN)));
const unplaced = [], sectionNumbers = [], NUMBERED = /^\d{1,2}(\.\d+)* · |<span class="acct">\d{1,2}(\.\d+)* · /;
(function walk(n) {
  if (!n || typeof n.type !== 'string') return;
  if (n.type === 'CallExpression' && n.callee.type === 'Identifier' && n.arguments[0] && n.arguments[0].type === 'Literal' && typeof n.arguments[0].value === 'string' && owner(n.start) !== 'src/editor/plan.js') {
    const id = n.arguments[0].value, dep = n.arguments[4];
    if ((n.callee.name === 'fo' && dep && dep.type === 'Literal' && dep.value === 1 || n.callee.name === 'edPart') && !PLACED.has(id)) unplaced.push(owner(n.start) + ': ' + id);
  }
  const txt = n.type === 'Literal' && typeof n.value === 'string' ? n.value : n.type === 'TemplateElement' ? n.value.cooked : null;
  if (txt !== null && NUMBERED.test(txt) && owner(n.start) !== 'src/editor/plan.js') sectionNumbers.push(owner(n.start) + ': ' + txt.slice(0, 50));
  for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(walk); else if (v && typeof v.type === 'string') walk(v) }
})(ast);
// the old Reduce Motion class and the media-rule bypass: in the styles, in a module's strings, and in a classList call
const reduceClass = [], OLD_REDUCE = /(?<![\w-])\.reduce(?![\w-])/g;
STYLES.forEach(f => { const css = fs.readFileSync(path.join(D, f), 'utf8'); (css.match(OLD_REDUCE) || []).forEach(() => reduceClass.push(f + ': .reduce'));
  (css.match(/@media[^{]*prefers-reduced-motion/g) || []).forEach(() => reduceClass.push(f + ': @media (prefers-reduced-motion)')) });
(function walk(n) {
  if (!n || typeof n.type !== 'string') return;
  const txt = n.type === 'Literal' && typeof n.value === 'string' ? n.value : n.type === 'TemplateElement' ? n.value.cooked : null;
  if (txt !== null && OLD_REDUCE.test(txt)) reduceClass.push(owner(n.start) + ': ' + txt.slice(0, 60)); OLD_REDUCE.lastIndex = 0;
  if (n.type === 'CallExpression' && n.callee.type === 'MemberExpression' && n.callee.object.type === 'MemberExpression' && !n.callee.object.computed && n.callee.object.property.name === 'classList' &&
    n.arguments.some(a => a.type === 'Literal' && a.value === 'reduce')) reduceClass.push(owner(n.start) + ': classList "reduce"');
  for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(walk); else if (v && typeof v.type === 'string') walk(v) }
})(ast);
// a look's values read outside the effects foundation, and an old Reduce Motion gate on an effect (merge P4.0)
const lookReads = [], effectGates = [], LOOK_HOMES = /^src\/(editor\/|core\/(effects|catalogues|state)\.js$)/, EFFECT_MODULES = /^src\/(card\/(motion|effects)|world\/markers)\.js$/;
const EFFECT_GATE_CSS = /\.ts-motion-(reduced|calm)[^{},]*\.(mv|drift|shine|pulse|floatpin|mk|self-zoom|self-pan)(?![\w-])/g;
STYLES.forEach(f => { const css = fs.readFileSync(path.join(D, f), 'utf8'); (css.match(EFFECT_GATE_CSS) || []).forEach(m => effectGates.push(f + ': ' + m)) });
(function walk(n) {
  if (!n || typeof n.type !== 'string') return;
  const o = owner(n.start);
  if (n.type === 'CallExpression' && n.callee.type === 'Identifier') {
    if (/^(motionById|effectById)$/.test(n.callee.name) && !LOOK_HOMES.test(o)) lookReads.push(o + ': ' + n.callee.name + '()');
    if (/^(effectLooks?|effectKnobs|effectMerge)$/.test(n.callee.name) && /^src\/world\//.test(o)) lookReads.push(o + ': ' + n.callee.name + '()');
    if (/^(motionOf|reduceMotion|motionCalm)$/.test(n.callee.name) && EFFECT_MODULES.test(o)) effectGates.push(o + ': ' + n.callee.name + '()');
  }
  if (n.type === 'MemberExpression' && /^D\.(blocks\.(motions|effects)|effects\.looks)$/.test(mpath(n) || '') && !LOOK_HOMES.test(o)) lookReads.push(o + ': ' + mpath(n));
  for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(walk); else if (v && typeof v.type === 'string') walk(v) }
})(ast);
// the router's state written outside src/screen/ (any assignment or ++/--, at any depth)
(function walk(n) {
  if (!n || typeof n.type !== 'string') return;
  const t = n.type === 'AssignmentExpression' ? n.left : n.type === 'UpdateExpression' ? n.argument : null;
  if (t) { const p = mpath(t); if (p && ROUTED.test(p) && !/^src\/screen\//.test(owner(n.start))) screenWrites.push(owner(n.start)) }
  for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(walk); else if (v && typeof v.type === 'string') walk(v) }
})(ast);
const list = k => Object.keys(fn).filter(n => k(fn[n]));
// round P10.7b: the old matchers and row builders, by name; the one finder and the one row at their homes, once; the agent's find on it
const OLD_FINDERS = ['mainResults', 'mainResultsHtml', 'xpMatch', 'xpPlaceRows'], oldFinders = [];
(function walk(n) {
  if (!n || typeof n.type !== 'string') return;
  if (n.type === 'Identifier' && OLD_FINDERS.includes(n.name)) oldFinders.push(owner(n.start) + ': ' + n.name);
  if (n.type === 'MemberExpression' && !n.computed && n.object.type === 'Identifier' && n.object.name === 'ui' && (n.property.name === 'mainQ' || n.property.name === 'xpQ')) oldFinders.push(owner(n.start) + ': ui.' + n.property.name);
  for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(walk); else if (v && typeof v.type === 'string') walk(v) }
})(ast);
[['findQuery', 'src/world/find-plan.js'], ['placeRow', 'src/world/places.js']].forEach(([f, home]) => { const d = (fn[f] || { def: [] }).def; if (d.length !== 1 || d[0] !== home) oldFinders.push(f + ' declared in ' + (d.join(', ') || 'no module') + ' (its home: ' + home + ')') });
{ const tools = fs.readFileSync(path.join(D, 'src/agent/tools.js'), 'utf8'), a = tools.indexOf('add("find",'), b = tools.indexOf('add("show_links",', a); if (a < 0 || b < 0 || tools.slice(a, b).indexOf('findQuery(') < 0) oldFinders.push('src/agent/tools.js: the agent\'s find does not run findQuery') }
// round P10.7e: the names the merge removed (identifiers, members, string literals), and the one facet reader at its home
// round P10.7f (study _4.7 §4.3, §6.8): the old pick fields migrated to the places' links, the badges to the medals
const REMOVED = ['mainLenses', 'xpMatch', 'routeStopTrim', 'routeFit', 'routeLate', 'ROUTE_PACE', 'rt_drop', 'make_route', 'tePicks', 'badgesEarned'], removed = [];
(function walk(n) {
  if (!n || typeof n.type !== 'string') return;
  if (n.type === 'Identifier' && REMOVED.includes(n.name)) removed.push(owner(n.start) + ': ' + n.name);
  if (n.type === 'Literal' && typeof n.value === 'string' && REMOVED.includes(n.value)) removed.push(owner(n.start) + ': "' + n.value + '"');
  if (n.type === 'MemberExpression' && !n.computed && n.property.name === 'route' && mpath(n) === 'G.cam.route') removed.push(owner(n.start) + ': G.cam.route');
  if (n.type === 'Property' && n.key && (n.key.name === 'make_route' || n.key.value === 'make_route')) removed.push(owner(n.start) + ': make_route (a key)');
  if (n.type === 'MemberExpression' && !n.computed && n.property.name === 'badges' && mpath(n) === 'D.wall.badges') removed.push(owner(n.start) + ': D.wall.badges');
  if (n.type === 'Property' && n.key && (n.key.name === 'related' || n.key.value === 'related') && n.value && n.value.type === 'ObjectExpression' && n.value.properties.some(q => q.key && (q.key.name === 'hand' || q.key.value === 'hand'))) removed.push(owner(n.start) + ': KWORDS.related.hand');
  for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(walk); else if (v && typeof v.type === 'string') walk(v) }
})(ast);
{ const d = (fn.facetFilter || { def: [] }).def; if (d.length !== 1 || d[0] !== 'src/world/find-plan.js') removed.push('facetFilter declared in ' + (d.join(', ') || 'no module') + ' (its home: src/world/find-plan.js)') }
// the save slices: the declared keys and stores (read from services/slices.js's code), then every root P.<key> and storage key
const unsliced = [];
{
  const SLICES = 'src/services/slices.js', declared = new Set(), stores = [], labStores = [];
  const strs = (n, out) => { if (n && n.type === 'ArrayExpression') n.elements.forEach(e => e && e.type === 'Literal' && typeof e.value === 'string' && out.push(e.value)) };
  const prop = (o, k) => (o.properties || []).find(q => q.key && (q.key.name === k || q.key.value === k));
  (function walk(n) {
    if (!n || typeof n.type !== 'string') return;
    if (n.type === 'VariableDeclarator' && n.id.name && owner(n.start) === SLICES && n.init && n.init.type === 'ArrayExpression') {
      n.init.elements.forEach(e => { if (!e || e.type !== 'ObjectExpression') return; const kk = [];
        if (n.id.name === 'SAVE_SLICES') { const a = prop(e, 'keys'), b = prop(e, 'stores'), c = prop(e, 'session'); a && strs(a.value, kk); c && strs(c.value, kk); b && strs(b.value, stores) }
        const k = prop(e, 'key'); if (k && k.value.type === 'Literal') { if (n.id.name === 'SESSION_STATE') kk.push(k.value.value); if (n.id.name === 'LAB_STORES') labStores.push(k.value.value) }
        kk.forEach(x => declared.add(x)) });
    }
    for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(walk); else if (v && typeof v.type === 'string') walk(v) }
  })(ast);
  if (!declared.size) unsliced.push('no SAVE_SLICES table read from ' + SLICES);
  const okKey = p => declared.has(p) || [...declared].some(d => d.indexOf(p + '.') === 0 || p.indexOf(d + '.') === 0);
  // the names a function declares (its params, its var / let / const, its inner function declarations; not its nested functions')
  const isFnNode = x => x && /^(FunctionDeclaration|FunctionExpression|ArrowFunctionExpression)$/.test(x.type);
  const declares = f => { const names = new Map(); const pat = (q, init) => { if (!q) return; if (q.type === 'Identifier') names.set(q.name, init === undefined ? null : init); else if (q.type === 'AssignmentPattern') pat(q.left); else if (q.type === 'ObjectPattern') q.properties.forEach(x => pat(x.value || x.argument)); else if (q.type === 'ArrayPattern') q.elements.forEach(x => pat(x)); else if (q.type === 'RestElement') pat(q.argument) };
    f.params.forEach(q => pat(q)); const params = new Set(names.keys());
    (function walk(n) { if (!n || typeof n.type !== 'string') return; if (n !== f.body && isFnNode(n)) { if (n.type === 'FunctionDeclaration' && n.id) names.set(n.id.name, null); return }
      if (n.type === 'VariableDeclarator') pat(n.id, n.init || null);
      for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(walk); else if (v && typeof v.type === 'string') walk(v) } })(f.body);
    return { names, params, fn: f.id ? f.id.name : null } };
  // the top scope (the modules' one shared function): its names are the roots (P among them); its functions' params, for a wrapper's calls
  const top = iife ? declares(iife.expression.callee) : { names: new Map(), params: new Set() }, topFns = {}, calls = {};
  (function walk(n) { if (!n || typeof n.type !== 'string') return; if (n.type === 'FunctionDeclaration' && n.id) topFns[n.id.name] = n;
    if (n.type === 'CallExpression' && n.callee.type === 'Identifier') (calls[n.callee.name] = calls[n.callee.name] || []).push(n);
    for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(walk); else if (v && typeof v.type === 'string') walk(v) } })(ast);
  // a storage key: a literal, a constant, a prefix + id (its prefix), or a wrapper's parameter (each call's argument); null when unknown
  const keyOf = (n, stack, depth) => { if (!n || depth > 6) return [null];
    if (n.type === 'Literal' && typeof n.value === 'string') return [n.value];
    if (n.type === 'BinaryExpression' && n.operator === '+') return keyOf(n.left, stack, depth + 1);
    if (n.type === 'Identifier') { for (let i = stack.length - 1; i >= 0; i--) { const sc = stack[i]; if (!sc.names.has(n.name)) continue;
        if (sc.params.has(n.name) && sc.fn && topFns[sc.fn]) { const ix = topFns[sc.fn].params.findIndex(q => q.type === 'Identifier' && q.name === n.name);
          return [].concat(...(calls[sc.fn] || []).map(c => c.arguments[ix] ? keyOf(c.arguments[ix], [top], depth + 1) : [null])) }
        const init = sc.names.get(n.name); return init ? keyOf(init, stack.slice(0, i + 1), depth + 1) : [null] }
      const g = top.names.get(n.name); return g ? keyOf(g, [top], depth + 1) : [null] }
    return [null] };
  const okStore = k => k !== null && (stores.concat(labStores)).some(d => k.indexOf(d) === 0 || d.indexOf(k) === 0);
  (function walk(n, stack) {
    if (!n || typeof n.type !== 'string') return;
    if (isFnNode(n) && !(iife && n === iife.expression.callee)) stack = stack.concat([declares(n)]);
    const shadowed = name => stack.some(sc => sc.names.has(name));
    if (n.type === 'MemberExpression' && n.object.type === 'Identifier' && n.object.name === 'P' && !n.computed && !shadowed('P')) {
      const p = 'P.' + n.property.name; if (!okKey(p)) unsliced.push(owner(n.start) + ': ' + p) }
    if (n.type === 'CallExpression' && n.callee.type === 'MemberExpression' && !n.callee.computed && /^(getItem|setItem|removeItem)$/.test(n.callee.property.name) && owner(n.start) !== SLICES)
      keyOf(n.arguments[0], stack, 0).forEach(k => { if (!okStore(k)) unsliced.push(owner(n.start) + ': storage key ' + (k === null ? '(unknown)' : k)) });
    for (const k in n) { const v = n[k]; if (Array.isArray(v)) v.forEach(x => walk(x, stack)); else if (v && typeof v.type === 'string') walk(v, stack) }
  })(ast, []);
}
const now = {
  wraps: list(f => f.wrap.length).reduce((a, n) => a + fn[n].wrap.length, 0),
  replaces: list(f => f.replace.length).reduce((a, n) => a + fn[n].replace.length, 0),
  redeclared: list(f => f.def.length > 1).length,
  defaults: Object.keys(st).filter(p => st[p].size > 1).length,
  sRefs: sRefs.length,
  langRefs: langRefs.length,
  langCompares: langCompares.length,
  screenWrites: screenWrites.length,
  widgets: widgets.length,
  reduceClass: reduceClass.length,
  unplaced: unplaced.length,
  sectionNumbers: sectionNumbers.length,
  lookReads: lookReads.length,
  effectGates: effectGates.length,
  oldFinders: oldFinders.length,
  removed: removed.length,
  unsliced: unsliced.length,
};
if (process.argv.includes('--write-baseline')) { fs.writeFileSync(BASE, JSON.stringify(now, null, 1) + '\n'); console.log('baseline written', JSON.stringify(now)); process.exit(0) }
const base = Object.assign({ wraps: 0, replaces: 0, redeclared: 0, defaults: 0, sRefs: 0, langRefs: 0, langCompares: 0, screenWrites: 0, widgets: 0, reduceClass: 0, unplaced: 0, sectionNumbers: 0, lookReads: 0, effectGates: 0, oldFinders: 0, removed: 0, unsliced: 0 }, fs.existsSync(BASE) ? JSON.parse(fs.readFileSync(BASE, 'utf8')) : {});
let bad = 0;
console.log((versioned.length ? 'FAIL ' : 'ok   ') + 'named after a version: ' + (versioned.join(' ') || 'none')); if (versioned.length) bad++;
const NAME = { sRefs: 'references to S.', langRefs: 'references to P.lang', langCompares: 'language compared to a literal', screenWrites: 'screen writes outside the router', widgets: 'Editor widgets outside the kit', reduceClass: 'the old .reduce class', unplaced: 'foldouts the Editor tree does not place', sectionNumbers: 'section numbers written in a module', lookReads: 'look values read outside the resolver', effectGates: 'old Reduce Motion gates on an effect', oldFinders: 'matchers and place rows besides the one finder and the one row', removed: 'names the merge removed (the Ask route, the old lenses and matcher, the time cuts, make_route) and the one facetFilter' };
for (const k in now) { const up = now[k] > base[k]; if (up) bad++; console.log((up ? 'FAIL ' : 'ok   ') + (NAME[k] || k).padEnd(11) + ' ' + now[k] + ' (allowed ' + base[k] + ')') }
if (process.argv.includes('--list')) {
  list(f => f.def.length + f.wrap.length + f.replace.length > 1).forEach(n => console.log('  ' + n + ': def[' + fn[n].def + '] wrap[' + fn[n].wrap + '] replace[' + fn[n].replace + ']'));
  Object.keys(st).filter(p => st[p].size > 1).forEach(p => console.log('  ' + p + ' set in ' + [...st[p]].join(' ')));
  [...new Set(sRefs)].forEach(m => console.log('  S referenced in ' + m + ' (' + sRefs.filter(x => x === m).length + ')'));
  [...new Set(screenWrites)].forEach(m => console.log('  the router state written in ' + m + ' (' + screenWrites.filter(x => x === m).length + ')'));
  widgets.forEach(w => console.log('  widget outside the kit: ' + w));
  [...new Set(langRefs)].forEach(m => console.log('  P.lang referenced in ' + m + ' (' + langRefs.filter(x => x === m).length + ')'));
  langCompares.forEach(c => console.log('  a language compared to a literal: ' + c));
  reduceClass.forEach(c => console.log('  the old Reduce Motion class: ' + c));
  unplaced.forEach(c => console.log('  not placed on a node: ' + c));
  sectionNumbers.forEach(c => console.log('  a section number in a module: ' + c));
  lookReads.forEach(c => console.log('  a look read outside the resolver: ' + c));
  effectGates.forEach(c => console.log('  an old Reduce Motion gate on an effect: ' + c));
  oldFinders.forEach(c => console.log('  a second matcher or row: ' + c));
  removed.forEach(c => console.log('  a name the merge removed: ' + c));
  [...new Set(unsliced)].forEach(c => console.log('  no save slice declares: ' + c));
}
if (bad) console.log('The structure got worse: a wrapper, a re-assignment, a second declaration, a default set twice, a reference to the old root S or to P.lang, a language compared to a literal, a screen write outside the router, an Editor widget outside editor/kit.js, the old .reduce class, a look read outside the resolver or an old Reduce Motion gate on an effect was added, or a file is named after a version. See PROTOTYPE_STRUCTURE.md, "Rules", and STATE_MAP.md.');
process.exit(bad ? 1 : 0);
