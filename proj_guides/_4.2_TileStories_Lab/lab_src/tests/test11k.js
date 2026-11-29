// test11k (Node, no browser): node tests/test11k.js -> PASS/FAIL per check. Merge round P3.5b1: the scope core, core/scope.js (call 33),
// run as the page runs it (the module in one context with core/util.js's paths; its data roots stood in: two styles, two modes, two
// languages, the audiences Expert and Fun, three visit lengths; the phone's options are the test's own, scopeNow stood in).
// [declare] what a field varies by: by kind (design = Style · Mode, words = Language · Audience), or the row's own dimensions; a
//   template's "*" matches one key or index; an undeclared path declares nothing;
// [key] a cell key holds only the field's dimensions, in the fixed order (style, mode, lang, audience, length), whatever the order of
//   the declaration or of the options given; no key when an option it needs is missing;
// [read] pv: a field varying by Audience reads the Fun cell for Fun and the Expert cell for Expert; an empty cell ("" or none) is empty,
//   never another option's; a field that does not vary by a dimension ignores it; an undeclared path reads as it is; a plain value in
//   a declared field is an error, never read as a cell;
// [write] scopeSet: For everyone (the default) writes the current cell and copies into the EMPTY cells only, never over a value; later
//   edits reach only the cell edited; Only this option (fill false) writes one cell; "at" writes another option's cell; an undeclared
//   path is written as it is; a field not set yet gets its table; the default fill is "Filling an empty field" (ui.scopeFill: Only this
//   option writes one cell); a clear ("") empties its own cell only, never copied; scopeDims is remembered and a new declaration seen;
// [cells] scopeCells: one cell per combination (2 x 2 for design), each with its key, options and emptiness; the options are data: an
//   audience added to its owner gives every field varying by Audience a new, empty cell; scopeEmptyAll lists every empty cell of the
//   fields that are set (the bar's "n empty");
// [expand] scopeExpandAll: every plain value of a declared field into all its cells (the same value), "*" walking a list; a field
//   already in cells or a wall field not set is left alone; scopeFull fills a table per cell.
// MUTATE=1: an empty cell falls back to another option's value, and the fill copies over cells that have a value: [read] and [write] turn red.
const fs = require('fs'), path = require('path'), vm = require('vm');
const LAB = path.join(__dirname, '..');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
const D = { theme: { knobs: [{ knob: 'style', option: 'premium' }, { knob: 'style', option: 'playful' }, { knob: 'accent', option: 'heritage' }], modes: [{ key: 'light' }, { key: 'dark' }] },
  wall: { langs: { list: [{ code: 'en' }, { code: 'pt' }] }, theme: {} }, app: { audiences: { expert: {}, fun: {} }, times: { quick: {}, classic: {}, deep: {} }, theme: {} }, t: {} };
const cx = { D, P: {}, ui: {}, LAB: {}, pipe(n, v) { return v }, console };
vm.createContext(cx);
/* core/scope.js declares the content's words from the element kinds' fields (core/catalogues.js FIELDS): none here */
cx.FIELDS = {};
['core/util.js', 'core/scope.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(LAB, 'src', f), 'utf8'), cx));
let now = { style: 'premium', mode: 'light', lang: 'en', audience: 'expert', length: 'classic' };
cx.scopeNow = () => Object.assign({}, now);
if (process.env.MUTATE) {
  vm.runInContext(`var _pv=pv;pv=function(path,ctx){var v=_pv(path,ctx);if(v===""&&scopeDims(path)){var t=getPath(path)||{};for(var k in t)if(!scopeEmpty(t[k]))return t[k]}return v};
    var _set=scopeSet;scopeSet=function(path,v,opts){_set(path,v,opts);if(scopeDims(path)&&!(opts&&opts.fill===false))scopeCells(path).forEach(function(c){getPath(path)[c.key]=v})}`, cx);
  console.log('MUTATION: an empty cell falls back to another option\'s value; the fill copies over cells that have a value');
}
const S = cx, run = s => vm.runInContext(s, cx);
S.scopeDeclare('D.t.aud', ['audience']); S.scopeDeclare('D.t.design', 'design'); S.scopeDeclare('D.t.words', 'words');
S.scopeDeclare('D.t.mixed', ['audience', 'style']); S.scopeDeclare('D.t.list.*.v', 'design'); S.scopeDeclare('D.t.bad', 'nosuchkind');
const set = (p, v, o) => S.scopeSet(p, v, o), pv = (p, c) => S.pv(p, c);

// ---------- [declare] ----------
ok('[declare] by kind: design = style, mode; words = lang, audience', JSON.stringify(S.scopeDims('D.t.design')) === '["style","mode"]' && JSON.stringify(S.scopeDims('D.t.words')) === '["lang","audience"]', [S.scopeDims('D.t.design'), S.scopeDims('D.t.words')]);
ok('[declare] a row\'s own dimensions, put in the fixed order (audience, style -> style, audience)', JSON.stringify(S.scopeDims('D.t.mixed')) === '["style","audience"]', S.scopeDims('D.t.mixed'));
ok('[declare] "*" matches one key or index (D.t.list.3.v), not two (D.t.list.3.x.v)', !!S.scopeDims('D.t.list.3.v') && !S.scopeDims('D.t.list.3.x.v') && !S.scopeDims('D.t.list.v'));
ok('[declare] an undeclared path declares nothing (null)', S.scopeDims('D.t.plain') === null && S.scopeDims('D.app.theme.mode') === null);
let threw = false; try { S.scopeDims('D.t.bad') } catch (e) { threw = /unknown kind/.test(e.message) } ok('[declare] an unknown kind is an error', threw);
ok('[declare] the shipped declarations: the theme\'s 9 knobs (app and wall) design, the card\'s named looks design too (Style · Mode, call 37 a), the mascot\'s character by audience',
  ['accent', 'roundness', 'density', 'glass', 'motion', 'edges', 'cards', 'shadows', 'focus'].every(k => JSON.stringify(S.scopeDims('D.app.theme.' + k)) === '["style","mode"]' && JSON.stringify(S.scopeDims('D.wall.theme.' + k)) === '["style","mode"]') &&
  ['D.card.secCfg.start', 'D.card.sections.2.start', 'D.card.cardCfg.topBand'].every(p => JSON.stringify(S.scopeDims(p)) === '["style","mode"]' && S.scopeIsDesign(p)) &&
  JSON.stringify(S.scopeDims('D.guide.azuModel')) === '["audience"]' && S.scopeDims('D.guide.azuStyle') === null &&
  S.scopeDims('D.app.theme.style') === null && S.scopeDims('D.card.secCfg.look') === null);

// ---------- [key] ----------
ok('[key] the fixed order, whatever the order of the options given', S.scopeKey('D.t.mixed', { audience: 'fun', style: 'playful' }) === 'style:playful|audience:fun' && S.scopeKey('D.t.words', { audience: 'fun', lang: 'pt', mode: 'dark' }) === 'pt|fun');
ok('[key] a word\'s key is its options alone (merge P3.5b5: "pt|fun"; an interface word, kind ui, its language: "pt", so {en, pt} is its cells)', (S.scopeDeclare('D.t.ui', 'ui'), S.scopeKey('D.t.ui', { lang: 'pt', audience: 'fun' }) === 'pt'));
ok('[key] only the field\'s dimensions (the others given are ignored)', S.scopeKey('D.t.aud', now) === 'audience:expert' && S.scopeKey('D.t.design', now) === 'style:premium|mode:light');
ok('[key] no key when an option it needs is missing or empty', S.scopeKey('D.t.design', { style: 'premium' }) === null && S.scopeKey('D.t.aud', { audience: '' }) === null);
ok('[key] an undeclared path has no key', S.scopeKey('D.t.plain', now) === null);

// ---------- [read] ----------
D.t.aud = { 'audience:expert': 'dense', 'audience:fun': 'playful words' };
ok('[read] a field varying by Audience reads the Fun cell for Fun', pv('D.t.aud', { audience: 'fun' }) === 'playful words');
ok('[read] ...and the Expert cell for Expert (the phone\'s options when none are given)', pv('D.t.aud') === 'dense' && pv('D.t.aud', { audience: 'expert' }) === 'dense');
D.t.aud = { 'audience:expert': 'dense', 'audience:fun': '' };
ok('[read] an empty cell ("") is empty, never another option\'s', pv('D.t.aud', { audience: 'fun' }) === '', pv('D.t.aud', { audience: 'fun' }));
D.t.aud = { 'audience:expert': 'dense' };
ok('[read] a cell that is not there is empty too', pv('D.t.aud', { audience: 'fun' }) === '', pv('D.t.aud', { audience: 'fun' }));
ok('[read] a field not set at all reads empty', pv('D.t.words', { lang: 'en', audience: 'fun' }) === '');
D.t.design = S.scopeFull('D.t.design', c => c.style + '-' + c.mode);
ok('[read] a field that does not vary by a dimension ignores it (design: audience, lang, length change nothing)',
  ['expert', 'fun'].every(a => ['en', 'pt'].every(l => ['quick', 'deep'].every(n => pv('D.t.design', { style: 'playful', mode: 'dark', audience: a, lang: l, length: n }) === 'playful-dark'))));
D.t.plain = 7; ok('[read] an undeclared path reads as it is', pv('D.t.plain') === 7);
D.t.aud = 'plain'; threw = false; try { pv('D.t.aud') } catch (e) { threw = /plain value/.test(e.message) }
ok('[read] a plain value in a declared field is an error, never read as a cell', threw);

// ---------- [write] ----------
D.t.aud = { 'audience:expert': '', 'audience:fun': 'kept' }; now.audience = 'expert';
set('D.t.aud', 'new');
ok('[write] For everyone (the default): the current cell written', D.t.aud['audience:expert'] === 'new', D.t.aud);
ok('[write] ...and a cell that has a value is never touched by the copy', D.t.aud['audience:fun'] === 'kept', D.t.aud);
D.t.words = { 'en|expert': 'Hello' }; now = { style: 'premium', mode: 'light', lang: 'en', audience: 'expert', length: 'classic' };
set('D.t.words', 'Hi');
ok('[write] For everyone copies a word into the EMPTY cells of its language only (en: expert and fun "Hi"; pt stays empty, never another language)', D.t.words['en|expert'] === 'Hi' && D.t.words['en|fun'] === 'Hi' && !D.t.words['pt|expert'] && !D.t.words['pt|fun'], D.t.words);
now.lang = 'pt'; set('D.t.words', 'Olá');
ok('[write] a later edit in another language fills that language\'s empty cells; the en cells keep "Hi"', D.t.words['pt|expert'] === 'Olá' && D.t.words['pt|fun'] === 'Olá' && ['en|expert', 'en|fun'].every(k => D.t.words[k] === 'Hi'), D.t.words);
now.audience = 'fun'; set('D.t.words', 'Oi');
ok('[write] a later edit reaches only the cell edited (pt·fun "Oi"; the 3 others keep theirs)', D.t.words['pt|fun'] === 'Oi' && D.t.words['pt|expert'] === 'Olá' && ['en|expert', 'en|fun'].every(k => D.t.words[k] === 'Hi'), D.t.words);
D.t.design = {}; now.lang = 'en';
set('D.t.design', 'round', { fill: false });
ok('[write] Only this option (fill false) writes one cell; the other three stay empty', D.t.design['style:premium|mode:light'] === 'round' && S.scopeCells('D.t.design').filter(c => c.empty).length === 3, D.t.design);
set('D.t.design', 'sharp', { at: { style: 'playful', mode: 'dark' }, fill: false });
ok('[write] "at" writes the cell of the options given (Playful · dark), not the phone\'s', D.t.design['style:playful|mode:dark'] === 'sharp' && D.t.design['style:premium|mode:light'] === 'round', D.t.design);
delete D.t.mixed; set('D.t.mixed', 'tiles');
ok('[write] a field not set yet gets its table, every cell filled (2 styles x 2 audiences)', S.scopeCells('D.t.mixed').length === 4 && S.scopeCells('D.t.mixed').every(c => c.value === 'tiles'), D.t.mixed);
set('D.t.plain2', 5); ok('[write] an undeclared path is written as it is', D.t.plain2 === 5);
D.t.aud = 'plain'; threw = false; try { set('D.t.aud', 'x') } catch (e) { threw = /plain value/.test(e.message) }
ok('[write] writing into a declared field holding a plain value is an error', threw);
D.t.aud = {}; now.audience = 'expert'; set('D.t.aud', 'A', { fill: false }); now.audience = 'fun';
ok('[write] Only this option: Fun\'s cell stays empty and reads empty, Expert\'s reads A', pv('D.t.aud') === '' && pv('D.t.aud', { audience: 'expert' }) === 'A', D.t.aud);
D.t.aud = {}; now.audience = 'expert'; cx.ui.scopeFill = 'one'; set('D.t.aud', 'B'); cx.ui.scopeFill = 'everyone';
ok('[write] "Filling an empty field" (ui.scopeFill) is the default fill: Only this option writes the one cell (Fun stays empty)', D.t.aud['audience:expert'] === 'B' && pv('D.t.aud', { audience: 'fun' }) === '', D.t.aud);
set('D.t.aud', 'C');
ok('[write] ...and For everyone (the default) fills Fun\'s empty cell', D.t.aud['audience:fun'] === 'C', D.t.aud);
D.t.words = { 'en|expert': 'Hi', 'pt|expert': 'Olá' }; now = { style: 'premium', mode: 'light', lang: 'en', audience: 'expert', length: 'classic' };
set('D.t.words', '');
ok('[write] a clear ("") empties its own cell only and is never copied: the empty cells stay empty, Olá stays', D.t.words['en|expert'] === '' && D.t.words['pt|expert'] === 'Olá' && S.scopeCells('D.t.words').filter(c => c.empty).length === 3, D.t.words);
ok('[write] scopeDims is remembered per path, and a new declaration is seen at once', S.scopeDims('D.t.late') === null && (S.scopeDeclare('D.t.late', ['audience']), JSON.stringify(S.scopeDims('D.t.late')) === '["audience"]'));

// ---------- [cells] ----------
const dc = S.scopeCells('D.t.design');
ok('[cells] one cell per combination: design 2 styles x 2 modes = 4, each with its key and options', dc.length === 4 && dc.every(c => c.key === 'style:' + c.ctx.style + '|mode:' + c.ctx.mode), dc.map(c => c.key));
ok('[cells] each cell says whether it is empty (design: 2 written, 2 empty)', dc.filter(c => c.empty).length === 2, dc.map(c => c.empty));
ok('[cells] the language comes from the wall\'s languages (words: en, pt x 2 audiences = 4)', S.scopeCells('D.t.words').length === 4 && S.scopeOptions('lang').join() === 'en,pt');
D.app.audiences.kids = {};
ok('[cells] the options are data: an audience added to its owner adds an empty cell to a field varying by Audience', S.scopeCells('D.t.aud').length === 3 && S.scopeCells('D.t.aud').filter(c => c.ctx.audience === 'kids')[0].empty && pv('D.t.aud', { audience: 'kids' }) === '');
delete D.app.audiences.kids;
ok('[cells] an undeclared path has no cells', S.scopeCells('D.t.plain').length === 0);
const ea = S.scopeEmptyAll().map(e => e.path + '#' + e.key);
ok('[cells] scopeEmptyAll lists every empty cell of the fields that are set (design\'s 2), never a field not set (D.t.mixed set full: none), never a word (the words are counted by the one word list, editor/words-tab.js wordsEmptyAll, merge P3.5b5)',
  ea.filter(k => /^D\.t\.design#/.test(k)).length === 2 && ea.filter(k => /^D\.t\.words#/.test(k)).length === 0 && !ea.some(k => /^D\.t\.mixed#/.test(k)) && !ea.some(k => /^D\.app\.theme/.test(k)), ea);

// ---------- [expand] ----------
D.app.theme = { mode: 'light', style: 'premium', accent: 'heritage', roundness: { 'style:premium|mode:light': 'soft', 'style:premium|mode:dark': 'x' } };
D.wall.theme = { glass: 'solid' }; D.t.list = [{ v: 'a' }, { v: 'b' }];
const n = S.scopeExpandAll();
ok('[expand] a plain value of a declared field goes into every cell (accent: 4 x heritage)', S.scopeCells('D.app.theme.accent').every(c => c.value === 'heritage'), D.app.theme.accent);
ok('[expand] a field already in cells is left as it is (roundness keeps its two cells)', Object.keys(D.app.theme.roundness).length === 2 && D.app.theme.roundness['style:premium|mode:dark'] === 'x');
ok('[expand] a wall field set plain is expanded; a wall field not set stays absent (D23: the app\'s)', S.scopeCells('D.wall.theme.glass').every(c => c.value === 'solid') && !('accent' in D.wall.theme));
ok('[expand] an undeclared slot stays plain (the wall\'s look and mode)', D.app.theme.mode === 'light' && D.app.theme.style === 'premium');
ok('[expand] "*" walks a list (D.t.list.0.v, D.t.list.1.v)', pv('D.t.list.1.v', { style: 'playful', mode: 'dark' }) === 'b' && pv('D.t.list.0.v', { style: 'premium', mode: 'light' }) === 'a');
ok('[expand] it counts what it expanded, and a second run expands nothing', n >= 4 && S.scopeExpandAll() === 0, n);
ok('[expand] scopeFull: one value per cell from a function of the options (a component option\'s def per style)', JSON.stringify(S.scopeFull('D.t.design', c => c.style === 'playful' ? 'fill' : 'tint')) === JSON.stringify({ 'style:premium|mode:light': 'tint', 'style:premium|mode:dark': 'tint', 'style:playful|mode:light': 'fill', 'style:playful|mode:dark': 'fill' }));

console.log(fails ? 'FAILED: ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
