// The Lab's theme and Effects library as the JSON Unity imports (APPU A0): theme.json + effects.json in one folder.
// Reads the Lab (src/core/theme.js, components/surfaces.js and registry.js, services/fx-library.js; read only) in a Node sandbox:
//   theme.json    D.theme (shared, card, modes, knobs, type, the styles catalogue with palettes, formats), D.app.themes, the materials
//                 (MATERIALS + D.app.materials' options) and the panels' picks; plus `expected`, what the Lab itself makes of it
//                 (themeResolve for six looks, applyTokens' sheet, the cut set, the light states, each style's glass), Unity's parity fixture
//   effects.json  the Effects library (motion, sound, haptic presets, the 14 roles, each style's defaults, the page templates)
// Unity: Services/Editor/Theme/ThemeTableImport reads theme.json into Theme.default.asset; ThemeParityTests reads `expected`.
// Usage: node export_lab_theme.js <lab src folder> <out folder>   (Unity's: TileStories/Assets/Framework/Services/Editor/Theme/LabExport)
const fs = require('fs'), path = require('path'), vm = require('vm');
const SRC = process.argv[2], OUT = process.argv[3];
if (!SRC || !OUT) throw new Error('usage: node export_lab_theme.js <lab src> <out folder>');
const read = f => fs.readFileSync(path.join(SRC, f), 'utf8');
const sheet = { textContent: '' };
const ctx = {
  D: { app: {}, wall: {} }, on() {}, scopeFull() { return {}; }, scopeDeclare() {}, pipe(n, v) { return v; },
  SCOPE_KNOB_SLOTS: eval(/var SCOPE_KNOB_SLOTS=(\[[^\]]*\])/.exec(read('core/scope.js'))[1]),
  TEXT_STEPS: { s: 0.9, m: 1, l: 1.2, xl: 1.36 },
  document: { getElementById() { return sheet; } }, console,
};
vm.createContext(ctx);
vm.runInContext(read('core/theme.js'), ctx);
const steps = /var TEXT_STEPS=(\{[^}]*\})/.exec(read('core/profile.js'));
if (!steps || JSON.stringify(eval('(' + steps[1] + ')')) !== JSON.stringify(ctx.TEXT_STEPS)) throw new Error('TEXT_STEPS changed in core/profile.js');
vm.runInContext('wallThemeAt=function(){return{}};applyTokens();', ctx);
const T = ctx.D.theme, KINDS = ctx.THEME_KINDS;

// ----- the theme -----
// A token as Unity's importer reads it: its value as the Lab writes it, its standing (unity | approved | awaiting | developer), Lab-only
const tok = t => {
  const o = { name: t.name, value: String(t.value), state: t.awaiting ? 'awaiting' : typeof t.proposed === 'string' ? 'developer' : t.proposed ? 'approved' : 'unity' };
  if (t.lab) o.lab = true;
  return o;
};
const set = s => {
  const out = {};
  Object.keys(s || {}).forEach(k => { if (KINDS.indexOf(k) < 0) throw new Error('unknown token kind ' + k); });
  KINDS.forEach(k => { if (s && s[k] && s[k].length) out[k] = s[k].map(tok); });
  return out;
};
const modes = ms => (ms || []).map(m => ({ key: m.key, tokens: set(m.tokens) }));
const state = o => o.awaiting ? 'awaiting' : typeof o.proposed === 'string' ? 'developer' : o.proposed ? 'approved' : 'unity';
const theme = {
  key: T.key, defaultMode: T.defaultMode, type: T.type,
  shared: set(T.shared), card: set(T.card), modes: modes(T.modes),
  knobs: T.knobs.map(o => {
    const r = { knob: o.knob, option: o.option, style: o.style || '', state: state(o), shared: set(o.shared), modes: modes(o.modes) };
    if (o.cut) r.cut = set(o.cut);
    return r;
  }),
  styles: T.styles.map(s => ({ key: s.key, name: s.name, base: s.base || '', material: s.material || '', state: state(s), own: s.own || {},
    type: s.type || null, palette: (s.palette || []).map(tok), shared: set(s.shared), modes: modes(s.modes) })),
  themes: ctx.D.app.themes,
  glassBright: ctx.THEME_GLASS_BRIGHT,
  formatRule: T.formatRule,
  formats: T.formats.map(f => ({ format: f.format, name: f.name, land: !!f.land, wide: !!f.wide, tokens: set(f.tokens) })),
};

// The materials and the panels' picks (components/registry.js + surfaces.js in the same sandbox; their page parts stubbed)
Object.assign(ctx, {
  P: { profile: {} }, G: {}, ui: {}, LAB: {}, ph: { addEventListener() {} }, MutationObserver: class { observe() {} }, ed: { addEventListener() {} }, rowDemos() {}, screenDef() {}, kitScreen() {},
  T(en, pt) { return { en, pt }; }, byId(L, id) { return (L || []).filter(x => x.id === id)[0]; },
  fxPickOption(key, role, label) { return { key, role, label, fx: true, def: 'style' }; },
});
vm.runInContext(read('components/registry.js'), ctx);
vm.runInContext(read('components/surfaces.js'), ctx);
theme.materials = ctx.MATERIALS.map(m => ({ key: m.key, name: m.name, cls: m.cls || '', glass: !!m.glass,
  options: (m.opts || []).map(o => ({ key: o.key, name: o.label, values: o.values || [], names: o.labels || [], slider: o.slider || null,
    def: o.def, when: o.when || null })) }));
vm.runInContext(read('components/frames.js'), ctx);
const handParts = [];
fs.readdirSync(path.join(SRC, 'components')).filter(f => f.endsWith('.css')).sort().forEach(f => {
  const css = read('components/' + f).replace(/\/\*[\s\S]*?\*\//g, ''), rx = /([^{}]+)\{([^}]*)\}/g; let r;
  while ((r = rx.exec(css))) { const d = r[2].split(';').map(x => x.trim()).filter(x => /^--hand[\w-]*:/.test(x)); if (d.length) handParts.push({ file: f, selector: r[1].trim(), decls: d }); }
});
theme.hand = { generator: 'components/frames.js handShape(spec); Unity: TsRoughFrame (Painter2D)', kinds: ctx.HAND_KINDS,
  hand: { lo: 0.62, hi: 1.32, breaks: 1, source: 'Materials > Balloon > lineLo / lineHi / lineBreaks' },
  spec: ['shape', 'w', 'h', 'r', 'seed', 'lw', 'lo', 'hi', 'breaks', 'amp', 'lip', 'lipDx', 'face', 'ink', 'ground', 'inkAlt', 'lipCol', 'shine', 'volume', 'ring', 'ringGap', 'tail', 'band', 'open', 'stitch'],
  parts: handParts };
const PANELS = ['panel', 'sheet', 'dialog'];
theme.panels = PANELS.filter(id => ctx.COMPONENTS[id]).map(id => ({ key: id, name: ctx.COMPONENTS[id].name,
  picks: (ctx.COMPONENTS[id].options || []).map(o => ({ key: o.key, name: o.label, source: o.source || '', role: o.role || '',
    values: o.source || o.fx ? [] : o.values || [], def: o.def })) }));

// ----- what the Lab makes of it: six looks resolved (each knob given: the style's own, or a mix), the sheet, the glass -----
const own = s => Object.assign({ style: s }, ctx.themeStyle(s).own);
const looks = [
  ['premium_light', 'light', Object.assign(own('glass'), { text: 'm' })],
  ['premium_dark', 'dark', Object.assign(own('glass'), { text: 'm' })],
  ['playful_light', 'light', Object.assign(own('balloons'), { text: 'm' })],
  ['playful_dark', 'dark', Object.assign(own('balloons'), { text: 'm' })],
  ['playful_dark_mixed', 'dark', Object.assign(own('balloons'), { accent: 'heritage', roundness: 'sharp', density: 'compact', shadows: 'strong', focus: 'halo', motion: 'reduced', text: 'xl' })],
  ['premium_light_mixed', 'light', Object.assign(own('glass'), { accent: 'terracotta', edges: 'quiet', shadows: 'off', text: 's' })],
];
const rules = [], re = /([^{}]+)\{([^}]*)\}/g;
let m;
while ((m = re.exec(sheet.textContent))) rules.push({ selector: m[1].trim(), decls: m[2].split(';').filter(Boolean) });
const glass = {};
T.styles.forEach(s => T.modes.forEach(md => { const g = ctx.themeGlassAt(s.key, md.key); if (g) (glass[s.key] = glass[s.key] || {})[md.key] = g; }));
const expected = {
  looks: looks.map(([name, mode, picks]) => { const r = ctx.themeResolve(mode, picks); return { name, mode, picks, values: Object.keys(r).map(k => [k, String(r[k])]) }; }),
  sheet: rules,
  cutSet: ctx.themeOption('motion', 'reduced').cut.durations.map(t => t.name + ':' + t.value),
  states: ctx.THEME_STATES,
  glass,
};
fs.mkdirSync(OUT, { recursive: true });
fs.writeFileSync(path.join(OUT, 'theme.json'), JSON.stringify({ source: 'TileStories Lab, src/core/theme.js + components/surfaces.js (tools/export_lab_theme.js)', theme, expected }, null, 1) + '\n');
const cnt = s => KINDS.reduce((a, k) => a + ((s && s[k]) || []).length, 0);
console.log('theme: shared ' + cnt(T.shared) + ', card ' + cnt(T.card) + ', modes ' + T.modes.map(x => x.key + ' ' + cnt(x.tokens)).join(', ') + '; knob options ' + T.knobs.length +
  '; styles ' + T.styles.map(s => s.key + ' (palette ' + (s.palette || []).length + ')').join(', ') + '; materials ' + theme.materials.length + '; panels ' + theme.panels.length +
  '; sheet rules ' + rules.length);

// ----- the Effects library (src/services/fx-library.js, read after the motion service) -> effects.json, the data Unity's EffectLibrary takes
// (field names EffectLibraryRecords.cs's, camelCase)
ctx.D.app.motion = ctx.D.app.motion || {};
['services/motion.js', 'services/fx-library.js', 'components/templates.js'].forEach(f => vm.runInContext(read(f), ctx));
const FXL = ctx.D.app.effects, cap = s => s ? s.charAt(0).toUpperCase() + s.slice(1) : '';
const HAPTIC_KIND = { selection: 'Selection', double: 'Double' };
const fx = {
  source: 'TileStories Lab, src/services/fx-library.js (round V7e)',
  motion: FXL.motion.map(x => ({ key: x.id, name: x.name, family: cap(x.family) || null, motionKind: x.motionKind || null, reduced: ctx.fxReducedOf(x),
    keyframes: (x.keyframes || []).map(k => ({ at: k.at, opacity: k.opacity, x: k.x, y: k.y, scaleX: k.scaleX, scaleY: k.scaleY == null ? k.scaleX : k.scaleY, rotateDeg: k.rotateDeg })),
    durationToken: x.durationToken || '', easeToken: x.easeToken || '', unit: x.unit === 'element' ? 'Element' : 'Distance', distanceToken: x.distanceToken || '',
    tiltToken: x.tiltToken || '', staggerToken: x.staggerToken || '', atAnchor: !!x.atAnchor, alternates: !!x.alternates, loop: x.motionKind === 'ambient loop', factor: x.factor || 0,
    provisional: !!x.provisional, card: x.type ? { type: x.type, from: x.from, dist: x.dist, durMs: x.dur, ease: x.ease, style: x.style } : null })),
  sound: FXL.sound.map(s => ({ key: s.id, name: s.name, clip: s.file ? path.basename(s.file).replace(/\.\w+$/, '') : '', file: s.file || '', volume: s.vol, provisional: !!s.provisional })),
  haptic: FXL.haptic.filter(h => h.id !== 'none').map(h => ({ key: h.id, name: h.name, kind: HAPTIC_KIND[h.id] || cap(h.id), ms: h.ms })),
  roles: ctx.FX_ROLES.map(r => ({ key: r[0], name: r[1], channel: cap(r[2]), family: cap(r[3]) || null })),
  defaults: ctx.FX_STYLE_DEFAULTS,
  templates: ctx.D.app.templates.map(t => ({ key: t.id, name: t.name, zones: t.zones.map(z => ({ key: z.id, name: z.name, part: z.pick, on: z.on })), effects: t.effects,
    pages: ctx.TPL_PAGES.filter(p => p[1] === t.id).map(p => p[0]) })),
};
fs.writeFileSync(path.join(OUT, 'effects.json'), JSON.stringify(fx, null, 1) + '\n');
console.log('effects: ' + fx.motion.length + ' motion, ' + fx.sound.length + ' sound, ' + fx.haptic.length + ' haptic presets; ' + fx.roles.length + ' roles; ' + fx.templates.length + ' templates');
