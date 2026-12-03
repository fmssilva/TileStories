// Throwaway: runs the Lab's own AR-session layer (src/world/ar-states.js, whole, in a Node sandbox with stubs for the page; read only) and
// the wall's welcome wait (wlReady in src/world/wall-welcome.js), and writes what they answer as Tests/EditMode/LabArExpected.cs, so
// ArStateRule and WallWelcomeRule are checked against the Lab itself: AR_STATES and AR_RULES as data, arNow over every input, arContent over
// every input and time in the state, arHintHtml (words, mark or none; its icon, title, line, action, tone) over every state, time, App
// hint switch and first-pages flag, arStartSession (the one timer), wlReady over every fact, and where the session starts
// (arStartSession's call sites in guidance/service.js). Take the COMMITTED Lab (git archive HEAD), never a working tree.
// Usage: node export_lab_ar.js <lab src folder> <kit folder> <lab commit>. Never copied into Unity.
const fs = require('fs'), path = require('path'), vm = require('vm'), crypto = require('crypto');
const SRC = process.argv[2], KIT = process.argv[3], COMMIT = process.argv[4] || '?';
const rd = f => fs.readFileSync(path.join(SRC, f), 'utf8');
const arSrc = rd('world/ar-states.js'), wlSrc = rd('world/wall-welcome.js'), svcSrc = rd('guidance/service.js');

// ----- the AR layer in a sandbox: the page's globals as stubs the cases set -----
let NOW = 10_000_000;
const C = { cam: true, perm: 'allowed', noAR: false, away: false, back: false, hints: true, pages: false };
const timers = [];
const sb = {
  console, Error, Math, Date, JSON, Object, Array, RegExp, String, Number, Promise, clearTimeout: () => {}, document: { addEventListener() {}, getElementById() { return null; }, createElement() { return { firstChild: null }; } },
  setTimeout: (f, ms) => { timers.push({ f, ms }); return timers.length; },
  performance: { now: () => NOW },
  on() {}, emit() {}, T: (a, b) => a, TXT: k => k, TXH: k => k, esc: s => s, feedback() {}, gdCamAgain() {}, mainPaint() {}, worldKick() {}, renderAll() {}, renderPhone() {},
  AGSCENES: [], gsWait() {}, appTapDemo() {}, tapClose() {}, camTurn() {}, goScreen() {}, closeOverlays() {}, curWall() { return { w: 1, h: 1 }; }, camGeom() { return {}; }, sigWant() { return false; },
  ph: { addEventListener() {}, querySelector() { return null; }, offsetWidth: 390, offsetHeight: 844, classList: { toggle() {} } },
  LAB: {}, ui: { view: 'main', ss: { back: false }, stop: 'closed' }, G: { gd: { camPerm: 'allowed', pages: null }, on: false },
  D: { app: { main: { hints: { tracking: true } } } },
  compHtml: (k, o) => '@@' + JSON.stringify({ k, form: o.form, tone: o.tone, icon: o.icon, text: o.text, sub: o.sub || '', compact: !!o.compact,
    actions: o.actions ? o.actions.map(a => a.label) : [] }) + '@@',
  cameraOn: () => C.cam, camAway: () => C.away,
};
vm.createContext(sb);
vm.runInContext(arSrc, sb, { filename: 'ar-states.js' });
const R = s => vm.runInContext(s, sb);
R('arPaint=function(){}'); // the drawing (the scan frame, the phone's classes) is the view's: arSet's state and timers are the rule's
const set = (dev, sinceMs, lockAgeMs) => { R('LAB.ar.dev=' + JSON.stringify(dev)); R('LAB.ar.t0=' + (NOW - sinceMs)); R('LAB.ar.lockAt=' + (NOW - lockAgeMs));
  R('LAB.noAR=' + C.noAR); sb.G.gd.camPerm = C.perm; sb.G.gd.pages = C.pages ? { x: 1 } : null; sb.ui.ss.back = C.back; sb.D.app.main.hints.tracking = C.hints; };

const AR_RULES = R('AR_RULES'), STATES = R('AR_STATES'), DEVS = R('AR_DEVS');
const field = o => ['id', 'name', 'words', 'after', 'visual', 'markers', 'icon', 'title', 'line', 'action', 'unity'].map(k => o[k] == null ? '' : o[k]).join('|');

// ----- arNow and arContent over every input -----
// order: cam, perm, dev, noAR, lock age (699 fresh, 700 old), back, away; then each time in the device's state
const SINCE = [0, 900, 1000, 2900, 3000, 3900, 4000, 10000];
const nowIds = [], contentCodes = [];
const A = (b) => b ? 1 : 0;
let combos = 0;
for (const cam of [true, false]) for (const perm of ['allowed', 'ask']) for (const dev of DEVS) for (const noAR of [false, true])
  for (const lock of [699, 700]) for (const back of [false, true]) for (const away of [false, true]) {
    Object.assign(C, { cam, perm, noAR, back, away });
    set(dev, 0, lock);
    nowIds.push(R('arNow()') || '-');
    let code = '';
    for (const s of [0, 900, 1000, 3000]) { set(dev, s, lock); const c = R('arContent()'); code += c === 'hidden' ? 'H' : c === 'ghost' ? 'G' : 'S'; }
    contentCodes.push(code); combos++;
  }
// ----- arHintHtml over every state, time, switch and pages flag (the state reached by its own inputs) -----
const REACH = {
  finding: () => { set('finding', 0, 1e9); }, found: () => { set('tracking', 0, 0); }, away: () => { C.away = true; set('tracking', 0, 1e9); },
  dark: () => set('dark', 0, 1e9), fast: () => set('fast', 0, 1e9), far: () => set('far', 0, 1e9), close: () => { C.back = true; set('tracking', 0, 1e9); },
  nowall: () => set('nowall', 0, 1e9), reloc: () => set('reloc', 0, 1e9), flat: () => { C.noAR = true; set('tracking', 0, 1e9); },
  camoff: () => set('camoff', 0, 1e9), nocam: () => { C.perm = 'ask'; set('tracking', 0, 1e9); },
};
const hintRows = [];
for (const s of STATES) for (const since of SINCE) for (const hints of [true, false]) for (const pages of [false, true]) {
  Object.assign(C, { cam: true, perm: 'allowed', noAR: false, away: false, back: false, hints, pages });
  REACH[s.id](); R('LAB.ar.t0=' + (NOW - since));
  const id = R('arNow()'); if (id !== s.id) throw new Error('could not reach ' + s.id + ' (got ' + id + ')');
  const h = R('arHintHtml()'), html = h[0], cls = h[1];
  let row = 'none';
  if (html) { const m = /@@(.*)@@/.exec(html); const j = JSON.parse(m[1]); const kind = /mn-flat/.test(cls) ? 'mark' : 'words';
    row = [kind, j.icon, j.text, j.sub, j.actions.join(','), j.tone || '', /ts-sysdock__item--wide/.test(cls) ? 'wide' : ''].join('~'); }
  hintRows.push(s.id + '|' + since + '|' + A(hints) + '|' + A(pages) + '=' + row);
}
// ----- arFitZoom (the flat wall's whole-wall zoom, never under flat_min of the screen's height) over screens and walls -----
const fitRows = [];
for (const [W, H] of [[390, 844], [844, 390], [820, 1180], [1180, 820], [360, 640]]) for (const [ww, wh] of [[1700, 480], [2393.4, 114], [400, 300], [300, 600], [1000, 1000], [4000, 100]]) {
  sb.ph.offsetWidth = W; sb.ph.offsetHeight = H; R('curWall=function(){return {w:' + ww + ',h:' + wh + '}}');
  fitRows.push(W + ',' + H + ',' + ww + ',' + wh + '=' + R('arFitZoom()'));
}
sb.ph.offsetWidth = 390; sb.ph.offsetHeight = 844;
// ----- arStartSession: one timer of start_ms, finding then tracking and the lock; none on a phone without AR -----
Object.assign(C, { noAR: false, perm: 'allowed' }); timers.length = 0; set('tracking', 0, 1e9);
R('arStartSession()');
const started = { dev: R('LAB.ar.dev'), ms: timers.length ? timers[timers.length - 1].ms : -1 };
NOW += 1800; timers[timers.length - 1].f(); const after = { dev: R('LAB.ar.dev'), lock: R('performance.now()-LAB.ar.lockAt < AR_RULES.lock_ms') };
// the timer does nothing once the device left Finding
R('LAB.noAR=false'); R('arSet("finding")'); R('arStartSession()'); R('arSet("dark")'); timers[timers.length - 1].f(); const left = R('LAB.ar.dev');
R('LAB.noAR=true'); R('arSet("tracking")'); R('arStartSession()'); const noAr = R('LAB.ar.dev');
R('LAB.noAR=false');
// ----- where the session starts: arStartSession's call sites -----
const fnOf = (src, name) => { const i = src.indexOf('function ' + name + '('); if (i < 0) throw new Error('not found ' + name); const j = src.indexOf('\nfunction ', i + 1); return src.slice(i, j < 0 ? undefined : j); };
const sites = ['gdCamAnswer', 'gdCamLater', 'gdCamAgain', 'gdCamBack', 'gdCamOffGo', 'gdCamAsk', 'gdCamRetry', 'gdPagesEntry'].filter(n => /arStartSession\(\)/.test(fnOf(svcSrc, n)));
const allSites = (svcSrc.match(/arStartSession\(\)/g) || []).length;
// ----- wlReady over every fact (the AR notice stubbed to each id) -----
const body = (() => { const i = wlSrc.indexOf('function wlReady('), j = wlSrc.indexOf("\n/* round L3g: the first pages' answer", i); return wlSrc.slice(i, j); })();
const wb = { LAB: {}, ui: {}, G: { gd: {} }, ph: { querySelector: () => null }, cameraOn: () => true, camAway: () => false, rtFree: () => true, arNow: () => '' };
vm.createContext(wb); vm.runInContext(body, wb);
const W = s => vm.runInContext(s, wb);
const wakeLine = wlSrc.slice(wlSrc.indexOf('var WL_WAKE='), wlSrc.indexOf('\n', wlSrc.indexOf('var WL_WAKE=')));
const WAKE = vm.runInContext('(' + wakeLine.replace('var WL_WAKE=', '').replace(/;\s*$/, '') + ')', wb);
let h = 2166136261 >>> 0, ready = 0, wlCombos = 0;
const NOTICES = ['', ...STATES.map(s => s.id)];
for (const lisbon of [true, false]) for (const main of [true, false]) for (const stop of [true, false]) for (const pages of [false, true]) for (const cam of [true, false]) for (const away of [false, true])
  for (const tour of [false, true]) for (const route of [false, true]) for (const free of [true, false]) for (const offer of [false, true]) for (const n of NOTICES) {
    W('LAB.wall=' + JSON.stringify(lisbon ? 'lisbon' : 'other') + ';ui.view=' + JSON.stringify(main ? 'main' : 'explore') + ';ui.stop=' + JSON.stringify(stop ? 'closed' : 'open') + ';G.gd.pages=' + (pages ? '{x:1}' : 'null') +
      ';cameraOn=function(){return ' + cam + '};camAway=function(){return ' + away + '};G.on=' + tour + ';ui.route=' + (route ? '{x:1}' : 'null') + ';rtFree=function(){return ' + free + '};ph.querySelector=function(){return ' + (offer ? '{}' : 'null') + '};arNow=function(){return ' + JSON.stringify(n) + '}');
    const r = !!W('wlReady()'); h = Math.imul(h ^ (r ? 49 : 48), 16777619) >>> 0; if (r) ready++; wlCombos++;
  }

// ----- write -----
const q = s => '"' + String(s).replace(/\\/g, '\\\\').replace(/"/g, '\\"') + '"';
const chunk = (arr, n) => { const o = []; for (let i = 0; i < arr.length; i += n) o.push(arr.slice(i, i + n)); return o; };
let o = 'using System.Collections.Generic;\n\nnamespace TileStories.Editor.Tests\n{\n';
o += '    // GENERATED by _compile_check/export_lab_ar.js from the committed Lab ' + COMMIT + ' (ar-states.js sha1 ' + crypto.createHash('sha1').update(arSrc).digest('hex').slice(0, 12) +
  ', wall-welcome.js sha1 ' + crypto.createHash('sha1').update(wlSrc).digest('hex').slice(0, 12) + '): what the Lab\'s own AR layer answers. Do not edit by hand.\n';
o += '    public static class LabArExpected\n    {\n';
o += '        public const string Commit = ' + q(COMMIT) + ';\n';
o += '        // AR_RULES: find_words_s, lost_fade_s, again_words_s, lock_ms, flat_min, start_ms\n';
o += '        public static readonly double[] Rules = { ' + ['find_words_s', 'lost_fade_s', 'again_words_s', 'lock_ms', 'flat_min', 'start_ms'].map(k => AR_RULES[k]).join(', ') + ' };\n';
o += '        // AR_STATES: id|name|words|after|visual|markers|icon|title|line|action|unity\n';
o += '        public static readonly string[] States =\n        {\n' + STATES.map(s => '            ' + q(field(s)) + ',').join('\n') + '\n        };\n';
o += '        public static readonly string[] Devices = { ' + DEVS.map(q).join(', ') + ' };\n';
o += '        // arNow over camera on, permission (allowed, ask), device, no AR, lock age (699, 700 ms), standing spot back, pointed away: ' + combos + ' combinations ("-" = none)\n';
o += '        public static readonly string[] Now =\n        {\n' + chunk(nowIds, 16).map(c => '            ' + c.map(q).join(', ') + ',').join('\n') + '\n        };\n';
o += '        // arContent at 0, 0.9, 1 and 3 s in the device\'s state, for the same combinations (S shown, G ghost, H hidden)\n';
o += '        public static readonly string[] Content =\n        {\n' + chunk(contentCodes, 16).map(c => '            ' + c.map(q).join(', ') + ',').join('\n') + '\n        };\n';
o += '        public static readonly int[] Since = { ' + SINCE.join(', ') + ' };\n';
o += '        // arHintHtml: id|ms in the state|App hint switch|first pages open=kind~icon~title~line~action~tone~wide\n';
o += '        public static readonly string[] Hints =\n        {\n' + hintRows.map(r => '            ' + q(r) + ',').join('\n') + '\n        };\n';
o += '        // arFitZoom: screen W,H, wall w,h = zoom\n';
o += '        public static readonly string[] FitZoom =\n        {\n' + fitRows.map(r => '            ' + q(r) + ',').join('\n') + '\n        };\n';
o += '        public const double ZoomMax = 3.2; // cam.zoomRange: [min(1, fit), 3.2]\n';
o += '        // arStartSession: the state it sets, its timer (ms), the state and the lock the timer gives, the state after the device left Finding, on a phone without AR\n';
o += '        public static readonly string[] Start = { ' + [started.dev, started.ms, after.dev, after.lock, left, noAr].map(x => q(x)).join(', ') + ' };\n';
o += '        // the Lab functions that call arStartSession (' + allSites + ' call sites in guidance/service.js)\n';
o += '        public static readonly string[] StartSites = { ' + sites.map(q).join(', ') + ' };\n';
o += '        public const int StartCallSites = ' + allSites + ';\n';
o += '        // wlReady over ' + wlCombos + ' fact sets (wall is Lisbon, main screen, stop closed, first pages open, camera on, pointed away, tour, route, route free, offer shown, AR notice): FNV-1a of the answers\n';
o += '        public static readonly string[] Notices = { ' + NOTICES.map(q).join(', ') + ' };\n';
o += '        public const uint WelcomeDigest = ' + h + 'u;\n        public const int WelcomeReady = ' + ready + ', WelcomeCombinations = ' + wlCombos + ';\n';
o += '        // WL_WAKE: the wake\'s seconds, the sweep\'s share, Reduce Motion\'s seconds\n';
o += '        public static readonly double[] Wake = { ' + [WAKE.s, WAKE.sweep, WAKE.rm_s].join(', ') + ' };\n';
o += '    }\n}\n';
fs.writeFileSync(path.join(KIT, 'Tests/EditMode/LabArExpected.cs'), o);
console.log('wrote LabArExpected.cs: ' + combos + ' arNow/arContent combinations, ' + hintRows.length + ' hint rows, start ' + JSON.stringify(started) + ' ' + JSON.stringify(after) + ' left=' + left + ' noAR=' + noAr + ', sites ' + sites + ' of ' + allSites + ', wlReady ' + ready + '/' + wlCombos + ' h ' + h);
