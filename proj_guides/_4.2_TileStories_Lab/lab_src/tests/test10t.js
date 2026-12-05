// test10t (Node, no browser): node tests/test10t.js -> PASS/FAIL per check. Merge round P3.1: the guide's palettes onto the theme's roles
// (COMPONENT_MAP §5 P3.1, THEME_MAP §2.2 rows 5-10): a static scan of the guide's own files, the half of the guide's reach test that
// reads the code (tests/test10u is the half that reads the phone).
// [palettes] no palette of its own is declared or read in the guide's files: the dock's (--ink, --ink2, --faded, --acc, --onacc, --acctx,
//   --hl, --hltx, --trk, --chip, --line, --field, --surf, --surfsolid, --edge, --grab, --tpun, --card, --sq, --bar, --fade, --cap, --tab),
//   the beats' --bt-*, the teleprompter's --tl* colours, the skins' --sk*, the highlighter's --hlc / --hla / --hlln / --hlt (no alias layer:
//   every use reads a --ts-* role);
// [literals] no colour literal in a guide file outside its LAB ONLY regions (read from the region-stripped text: the regions are the one
//   list of the Lab's parts, THEME_MAP §1.2), and the guide's share of the theme ratchet is 0;
// [roles] every var() a guide file reads is a --ts-* token or one of the named non-colour slots (fonts, positions, sizes, the highlighter's
//   word inks, a word's tail share), and every --ts-* it reads exists in the table (core/theme.js) or is a font token;
// [darks] (DESIGN_REVIEW I12, call 10) no visitor file keeps B's old dark grounds (#0F1012, #221D45, #141312, #1C1A21, #16181C, #26232B,
//   #1F1D1A, #1C1B19, #2C2834) outside the LAB ONLY regions (the phone's bezel is one: base.css's .ph);
// [glass] (V7d2, Glass one density at 82 % without blur: Unity never blurs behind a panel) no guide file draws a backdrop blur; the
//   glass is a density, never a radius.
// MUTATE=1: a palette variable declared back in the dock, a literal in the teleprompter, an unknown --ts- name in the ✦'s CSS, B's old
//   #1C1A21 in the beats, a blur planted in the panels: every check turns red.
const fs = require('fs'), path = require('path'), vm = require('vm');
const SRC = path.join(__dirname, '..', 'src');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
const T0 = Date.now();
// the guide's files (COMPONENT_MAP §5 P3.1): the guide, the guidance's look, the ✦ and Ask about the view, the agent's visitor parts
const FILES = ['guide/autotour.css', 'guide/controls.css', 'guide/demo-hand.css', 'guide/dock.css', 'guide/focus.css', 'guide/game-ask.css', 'guide/hero-start.css',
  'guide/highlight.css', 'guide/mascot-profile.css', 'guide/panel-look.css', 'guide/person.css', 'guide/readalong.css', 'guide/saved-place.css',
  'guide/teleprompter.css', 'guide/tell-more.css', 'guide/tour-end.css', 'guide/tour-scroll.css', 'guide/tour.css', 'guide/voice-test.css',
  'guidance/present.css', 'world/camera-ask.css', 'world/guide-button.css', 'agent/agent.css', 'guide/dock.js', 'guide/panel-look.js',
  'world/guide-button.js', 'guidance/present.js'];
const text = {}; FILES.forEach(f => { text[f] = fs.readFileSync(path.join(SRC, f), 'utf8') });
if (process.env.MUTATE) {
  text['guide/dock.css'] = text['guide/dock.css'].replace('.gdock{', '.gdock{--ink:#F4F1EA;');
  text['guide/teleprompter.css'] = text['guide/teleprompter.css'].replace('color:var(--ts-ink)}', 'color:#F4F1EA}');
  text['world/guide-button.css'] = text['world/guide-button.css'].replace('var(--ts-accent)', 'var(--ts-accent-gold)');
  text['guidance/present.css'] = text['guidance/present.css'].replace('.gdbeat p{margin:0}', '.gdbeat p{margin:0;background:#1C1A21}');
  text['guide/panel-look.css'] += '.gdock{backdrop-filter:blur(22px)}';
  console.log('MUTATION: --ink declared in the dock, a literal in the teleprompter, --ts-accent-gold in the ✦, #1C1A21 in the beats, a blur planted in the panels');
}
const COL = /(?<![&\w])#(?:[0-9a-fA-F]{8}|[0-9a-fA-F]{6}|[0-9a-fA-F]{3,4})(?![\w-])|\b(?:rgba?|hsla?)\(/g;
// one CSS rule (or one JS line) per item, with the selector, so a LAB part is named by its selector
const rules = (f, s) => f.endsWith('.css') ? s.replace(/\/\*[\s\S]*?\*\//g, '').split('}').map(r => r.trim()).filter(Boolean) : s.split('\n');

// ---------- [palettes] ----------
const PALETTE = ['ink', 'ink2', 'faded', 'acc', 'onacc', 'acctx', 'hl', 'hltx', 'trk', 'chip', 'line', 'field', 'fieldedge', 'surf', 'surfsolid', 'edge', 'grab', 'tpun',
  'card', 'sq', 'bar', 'fade', 'fade0', 'cap', 'capink', 'tab', 'hlc', 'hla', 'hlln', 'hlt', 'tlbg', 'tlglow', 'tlink', 'tlink2', 'tlun', 'tlacc', 'pgtint', 'pgedge', 'pgdot'];
const isPal = n => PALETTE.includes(n) || /^bt-/.test(n) || /^sk[a-z]*$/.test(n);
const pal = [];
FILES.forEach(f => { const s = text[f];
  (s.match(/(?:^|[;{\s])--([a-z][\w-]*)\s*:/g) || []).forEach(m => { const n = m.replace(/^[;{\s]*--/, '').replace(/\s*:$/, ''); if (isPal(n)) pal.push(f + ' declares --' + n) });
  (s.match(/var\(--([a-z][\w-]*)/g) || []).forEach(m => { const n = m.slice(6); if (isPal(n)) pal.push(f + ' reads --' + n) }) });
ok(`[palettes] no palette of its own in the guide's ${FILES.length} files: the dock's, --bt-*, --tl*, --sk*, --hl* are neither declared nor read`, pal.length === 0, pal.slice(0, 8));

// ---------- [literals] ----------
// the LAB ONLY regions (and DATA, the art) are the Lab's parts: never the app's colours, each region with its reason in its opening comment
const REGIONS = /\/\*\s*LAB ONLY \{[\s\S]*?\}\s*LAB ONLY\s*\*\/|\/\*\s*DATA \{[\s\S]*?\}\s*DATA\s*\*\//g;
const bare = s => s.replace(REGIONS, '');
const lits = [];
FILES.forEach(f => rules(f, bare(text[f])).forEach(r => { const n = (r.match(COL) || []).length; if (n) lits.push(f + ': ' + r.slice(0, 90)) }));
ok('[literals] no colour literal in the guide\'s files outside their LAB ONLY regions (the stand-ins, the Editor\'s chip and tables: the regions name them)', lits.length === 0, lits.slice(0, 6));
const ratchet = JSON.parse(fs.readFileSync(path.join(__dirname, '..', 'tools', 'theme_ratchet.json'), 'utf8'));
const share = FILES.reduce((a, f) => a + ((ratchet[f] || {}).colours || 0), 0);
ok(`[literals] the guide's share of the theme ratchet is 0 (${share} colour literals; about 830 before P3.1): every colour left is in a LAB ONLY region`, share === 0, share);

// ---------- [roles] ----------
const cx = { LAB: {}, D: { wall: {}, app: {} }, P: {}, on() {}, emit() {}, window: {}, console };
// core/scope.js first (with the element kinds' fields it declares words from): the theme's knob slots and their cells are the scope's
// (SCOPE_KNOB_SLOTS, scopeFull: merge P3.5b1), read as theme.js loads
cx.FIELDS = {}; vm.createContext(cx); vm.runInContext(fs.readFileSync(path.join(SRC, 'core', 'scope.js'), 'utf8'), cx); vm.runInContext(fs.readFileSync(path.join(SRC, 'core', 'theme.js'), 'utf8'), cx);
const known = new Set(['--ts-font-body', '--ts-font-display', '--ts-font-body-halo', '--ts-font-display-halo', '--ts-text-step']);
const walk = set => cx.THEME_KINDS.forEach(k => (set && set[k] || []).forEach(t => known.add(t.name)));
walk(cx.D.theme.shared); walk(cx.D.theme.card); cx.D.theme.modes.forEach(m => walk(m.tokens)); cx.D.theme.knobs.forEach(o => { walk(o.shared); (o.modes || []).forEach(m => walk(m.tokens)) });
// the format table's own tokens (core/theme.js D.theme.formats: --ts-fmt-type, the column, the bar's width ...)
cx.D.theme.formats.forEach(f => walk(f.tokens));
// the named non-colour slots a guide file may read: fonts, the dock's and the strip's positions and sizes, the highlighter's word inks
// (each set to a --ts-* ink), a word's tail share, the band's measured ground, the spotlight's authored dim, the card's family wash,
// and the Editor's own colours its LAB ONLY tables read (--u-*: the dim words, the edges, the buttons, and since merge P3.5b6 the ⚠ of
// a made step kept whole over the limit, call 42 b), and the reach of Less's hit area (--less-u, -r, -d: lengths gdLessAt measures), and --x (a share the page sets inline: the compare wipe's, a tip tag's place; a length, never a colour)
const SLOTS = ['body', 'display', 'mono', 'gd-bt-top', 'ga-top', 'tlh', 'tlb', 'tlpl', 'tlpr', 'tly', 'hlun', 'hlink', 't', 'gbband', 'scrim', 'famtint', 'u-dim', 'u-edge', 'u-btn', 'u-warn', 'i', 'less-u', 'less-r', 'less-d', 'x'];
// the --ts-* lengths the screen's own code writes on the phone (not the theme's): the device's safe-area insets (screen/device.js) and the guide panel's measured height (world/guide-button.js gbPanelPlace)
['--ts-safe-top', '--ts-safe-right', '--ts-safe-bottom', '--ts-safe-left', '--ts-guide-panel-h'].forEach(n => known.add(n));
const unknown = [], other = [];
FILES.forEach(f => (text[f].match(/var\(--([\w-]+)/g) || []).forEach(m => { const n = '--' + m.slice(6); if (/^--ts-/.test(n)) { if (!known.has(n)) unknown.push(f + ' ' + n) } else if (!SLOTS.includes(n.slice(2))) other.push(f + ' ' + n) }));
ok('[roles] every --ts-* a guide file reads is in the table (or a font token)', unknown.length === 0, [...new Set(unknown)].slice(0, 6));
ok('[roles] every other var() is a named non-colour slot (fonts, positions, the highlighter\'s word inks)', other.length === 0, [...new Set(other)].slice(0, 6));

// ---------- [darks] ----------
const OLD = /#(0F1012|221D45|141312|1C1A21|16181C|26232B|1F1D1A|1C1B19|2C2834)\b/i, darks = [];
const visitor = [];
(function list(d) { fs.readdirSync(d, { withFileTypes: true }).forEach(e => { const p = path.join(d, e.name); if (e.isDirectory()) { if (e.name !== 'editor') list(p) } else if (/\.(css|js)$/.test(e.name)) visitor.push(path.relative(SRC, p).replace(/\\/g, '/')) }) })(SRC);
visitor.forEach(f => { const s = text[f] || fs.readFileSync(path.join(SRC, f), 'utf8');
  rules(f, bare(s)).forEach(r => { if (OLD.test(r)) darks.push(f + ': ' + r.slice(0, 80)) }) });
ok(`[darks] no visitor file (${visitor.length}) keeps B's old dark grounds (I12: the dark is call 10's, on the tokens) outside its LAB ONLY regions`, darks.length === 0, darks.slice(0, 6));

// ---------- [glass] ----------
const glassRules = [];
FILES.filter(f => f.endsWith('.css')).forEach(f => text[f].split('}').forEach(r => { if (/backdrop-filter\s*:\s*blur/.test(r)) glassRules.push(f + ': ' + r.trim().slice(0, 80)) }));
ok('[glass] no guide file draws a backdrop blur (V7d2: the glass is one density, 82 % light, without blur; Unity never blurs behind a panel)', glassRules.length === 0, glassRules.slice(0, 4));
console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
