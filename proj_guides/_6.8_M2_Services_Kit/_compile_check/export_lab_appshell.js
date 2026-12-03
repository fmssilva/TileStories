// Exports the Lab's own answers for part 4's tests (K4: the app shell: the four formats, the router, the screens' registries, the
// first pages). Run it on a COMMITTED copy of the Lab (git archive HEAD into a scratch folder; never the working tree another round is
// editing). Usage:
//   node export_lab_appshell.js <lab_src folder> <kit Tests/EditMode folder>
// Writes LabAppShellFixture.cs. Every answer is the Lab's own code run in a vm (core/theme.js formatOf and formatClasses,
// screen/device.js DEVICES, screen/router.js, screen/start.js, screen/choose.js, guidance/service.js's first pages, feedback.js's
// consent gate, the sectionDef statements of src/); the stubs stand only for the drawing, the log and the guide's memory object.
const fs = require('fs'), path = require('path'), vm = require('vm');
const [LAB, OUT] = process.argv.slice(2);
if (!LAB || !OUT) throw new Error('usage: node export_lab_appshell.js <lab_src> <tests dir>');
const read = p => fs.readFileSync(path.join(LAB, p), 'utf8');
const cut = (s, from, to) => { const a = s.indexOf(from), b = s.indexOf(to, a); if (a < 0 || b < 0) throw new Error(from + ' not found'); return s.slice(a, b) };
// one balanced (...) or {...} from the first opener at or after `at` (strings, template strings and comments skipped)
const balanced = (s, at, open) => { const close = open === '(' ? ')' : '}'; let i = s.indexOf(open, at), d = 0, q = null;
  for (; i < s.length; i++) { const c = s[i];
    if (q) { if (c === '\\') { i++; continue } if (c === q) q = null; continue }
    if (c === '"' || c === "'" || c === '`') { q = c; continue }
    if (c === '/' && s[i + 1] === '/') { i = s.indexOf('\n', i); continue }
    if (c === '/' && s[i + 1] === '*') { i = s.indexOf('*/', i) + 1; continue }
    if (c === open) d++; else if (c === close && --d === 0) return i } throw new Error('unclosed at ' + at) };
const fnText = (s, head) => { const a = s.indexOf(head); if (a < 0) throw new Error(head + ' not found'); return s.slice(a, balanced(s, a, '{') + 1) };
const callText = (s, a) => s.slice(a, balanced(s, a, '(') + 1);
const cs = v => '"' + String(v == null ? '' : v).replace(/\\/g, '\\\\').replace(/"/g, '\\"').replace(/\n/g, '\\n') + '"';
const arr = l => 'new[] { ' + l.map(cs).join(', ') + ' }';
const walkJs = (d, f) => fs.readdirSync(d, { withFileTypes: true }).forEach(e => { const p = path.join(d, e.name); if (e.isDirectory()) return walkJs(p, f); if (/\.js$/.test(e.name)) f(p, fs.readFileSync(p, 'utf8')) });
const SRC = path.join(LAB, 'src'), rel = p => path.relative(SRC, p).replace(/\\/g, '/');

// ---------- 1 · the four formats (core/theme.js, screen/device.js) ----------
const theme = read('src/core/theme.js'), device = read('src/screen/device.js');
const fx = { D: { theme: {} }, cur: null };
vm.runInNewContext(cut(theme, 'D.theme.formatRule=', '// The format the phone shows now') + '\n' + fnText(theme, 'function formatClasses(') +
  '\nfunction formatNow(){return cur}\n' + cut(device, 'var DEVICES=', 'ui.device=') + '\nthis.DEVICES=DEVICES;this.formatOf=formatOf;this.formatClasses=formatClasses;', fx);
const formats = fx.D.theme.formats;
const SIZES = [[390, 844], [844, 390], [820, 1180], [1180, 820], [360, 640], [640, 360], [412, 915], [915, 412], [599, 900], [900, 599],
  [599, 599], [600, 960], [960, 600], [600, 600], [768, 1024], [1024, 768], [800, 1280], [1280, 800], [1024, 1366], [1366, 1024], [599.5, 1000], [1, 1]];
const sizes = SIZES.map(([w, h]) => { const f = fx.formatOf(w, h); fx.cur = f; return [w, h, f.format, fx.formatClasses().trim()] });

// ---------- 2 · the screens' registries (every screenDef, overlayDef, sectionDef, actionDef of src/) ----------
const screens = [], overlays = [], sectionStmts = [], actions = [];
walkJs(SRC, (p, t) => {
  let m, re = /screenDef\("([^"]+)",\{name:"((?:[^"\\]|\\.)*)"/g;
  while ((m = re.exec(t))) { const stmt = callText(t, m.index); screens.push([m[1], JSON.parse('"' + m[2] + '"'), /over:"main"/.test(stmt) ? 'main' : '', rel(p)]) }
  re = /^overlayDef\("([^"]+)",\{name:"((?:[^"\\]|\\.)*)"/gm;
  while ((m = re.exec(t))) overlays.push([m[1], JSON.parse('"' + m[2] + '"'), rel(p)]);
  re = /^sectionDef\("(\w+)","(\w+)"/gm;
  while ((m = re.exec(t))) sectionStmts.push({ host: m[1], key: m[2], text: callText(t, m.index), module: rel(p) });
  re = /^actionDef\("(\w+)",\{/gm;
  while ((m = re.exec(t))) { const a = callText(t, m.index), f = k => (new RegExp('[{,]' + k + ':"((?:[^"\\\\]|\\\\.)*)"').exec(a) || [, ''])[1], sc = /scopes:\[([^\]]*)\]/.exec(a);
    if (sc) actions.push([m[1], JSON.parse('"' + f('name') + '"'), f('icon'), f('word'), sc[1].replace(/"/g, ''), rel(p)]) }
});
screens.sort((a, b) => a[0] < b[0] ? -1 : 1);
const router = read('src/screen/router.js');
const routerCode = cut(router, 'var SCREEN={},OVERLAY={},ACTION={},SECTION={};', '/* place: the wall\'s place the visitor opened it from');
const getPath = 'function getPath(path){var p=path.split("."),o={D:D,P:P,LAB:LAB,ui:ui}[p[0]];for(var i=1;i<p.length;i++){if(o==null)return undefined;o=o[isNaN(p[i])?p[i]:+p[i]]}return o}';
// the sections' contexts: the real sectionDef statements with their offers (the draws and rows are never called)
const secBox = () => { const b = { D: { app: { onboarding: {}, settings: {}, explore: {} } }, P: { profile: { asked: false } }, LAB: { wall: 'lisbon', noCamera: false, noAR: false }, G: {}, ui: {},
  stShelfHtml: function () {}, emit: function () {}, renderPhone: function () {}, wallPictureOn: function () { return true }, ints: [],
  wallInterests: function () { return b.ints }, cameraOn: function () { return !b.LAB.noCamera } };
  vm.createContext(b); vm.runInContext(routerCode + '\n' + getPath + '\nvar CHS_ROW_WHERE=function(){};\n' + sectionStmts.map(s => s.text).join(';\n') + ';', b); return b };
const sb0 = secBox();
const sections = sectionStmts.map(s => { const d = sb0.SECTION[s.host][s.key];
  return [s.host, s.key, d.name || '', d.line || '', d.on || '', d.fixed || '', !!d.offers, d.at ? d.at[2] || '' : '', s.module] });

// the default lists: Choose's questions and quick icons, Settings' areas, Explore's order per audience, the action bar
const choose = read('src/screen/choose.js'), explore = read('src/screen/explore.js'), state = read('src/core/state.js'), main = read('src/screen/main.js');
const dbox = { D: { app: { explore: {}, main: {} } }, scopeDeclare: function () {}, scopeFull: function (p, f) { return { expert: f({ audience: 'expert' }), fun: f({ audience: 'fun' }) } } };
vm.runInNewContext(cut(choose, 'D.app.onboarding=', '/* the start\'s Depth lines') + '\n' + cut(explore, 'var XP_ORDER=', 'D.app.explore.sections=') +
  '\nthis.XP=XP_ORDER;' + cut(main, 'D.app.main={', '/* the action bar\'s look') + '\n' + cut(main, 'var MAIN_BAR_MAX=', ';') + ';this.MAX=MAIN_BAR_MAX;' +
  '\nvar _app=' + (a => state.slice(a + 9, balanced(state, a, '{') + 1))(state.indexOf('settings:{areas:')) + ';this.SET=_app;', dbox);
const ON = dbox.D.app.onboarding, SET = dbox.SET, XP = dbox.XP, BAR = dbox.D.app.main.buttons.items, MAX = dbox.MAX;

// Choose's questions over the where-to-ask grid (the real sectionsOf over the real onboarding sections; chooseQs / chooseRun)
const chooseQs = fnText(choose, 'function chooseQs('), chooseRun = fnText(choose, 'function chooseRun(');
const ORDERS = { def: ['style', 'aud', 'length', 'interests'], rev: ['length', 'interests', 'aud', 'style'] };
const chooseCases = [];
const cb = secBox(); vm.runInContext(chooseQs + '\n' + chooseRun, cb);
for (const ord of ['def', 'rev', 'off']) for (const st of [true, false]) for (const au of ['start', 'card', 'never']) for (const le of ['start', 'tour', 'never'])
  for (const it of ['start', 'tour', 'never']) for (const asked of [false, true]) for (const ints of [0, 2]) for (const all of [false, true]) {
    const qs = (ord === 'rev' ? ORDERS.rev : ORDERS.def).map(k => ord === 'off' && k === 'length' ? { section: k, on: false } : { section: k });
    cb.D.app.onboarding = { askStyle: st, askAudience: au, askLength: le, askInterests: it, layout: 'each', questions: qs };
    cb.P.profile.asked = asked; cb.ints = ints ? ['a', 'b'] : [];
    const q = cb.chooseQs(all), each = cb.chooseRun(all); cb.D.app.onboarding.layout = 'one'; const one = cb.chooseRun(all);
    chooseCases.push([ord, st ? 1 : 0, au, le, it, asked ? 1 : 0, ints, all ? 1 : 0].join(',') + '=' + q.join(',') + '|' + each.join(',') + '|' + one.join(','));
  }
// Settings' areas over the area switches, the author's order and an area Off (Look and reading: never off, the Lab's "fixed")
const settingsCases = [];
for (const v of ['def', 'soundFirst', 'lookOff']) for (const w of [true, false]) for (const h of [true, false]) for (const dl of [true, false]) {
  const areas = SET.areas.map(a => Object.assign({}, a)); if (v === 'soundFirst') { const j = areas.findIndex(a => a.section === 'sound'); areas.unshift(areas.splice(j, 1)[0]) }
  if (v === 'lookOff') areas.find(a => a.section === 'look').on = false;
  sb0.D.app.settings = { wall: w, help: h, downloads: dl };
  settingsCases.push([v, w ? 1 : 0, h ? 1 : 0, dl ? 1 : 0].join(',') + '=' + vm.runInContext('sectionsOf("settings",' + JSON.stringify(areas) + ',{})', sb0).join(','));
}
// Explore's sections per audience over the switches, the camera and the wall
const exploreCases = [];
for (const au of ['expert', 'fun']) for (const pl of [true, false]) for (const to of [true, false]) for (const sto of [true, false]) for (const cam of [true, false]) for (const wall of ['lisbon', 'demo']) {
  sb0.D.app.explore = { places: pl, tours: to, stories: sto }; sb0.LAB.noCamera = !cam; sb0.LAB.wall = wall;
  exploreCases.push([au, pl ? 1 : 0, to ? 1 : 0, sto ? 1 : 0, cam ? 1 : 0, wall].join(',') + '=' + vm.runInContext('sectionsOf("explore",' + JSON.stringify(XP[au].map(k => ({ section: k }))) + ',{})', sb0).join(','));
}

// ---------- 3 · the router (screen/router.js) over scripted taps ----------
const rbox = () => { const b = { ui: {}, D: {}, P: {}, LAB: {}, ev: [], wall: true };
  b.emit = function (k, d) { if (k === 'screenChanged') b.ev.push([d.kind, d.from || '', d.to || '', d.stop || '', d.was || '', d.id || '', d.back ? 'back' : ''].join(':')) };
  b.renderPhone = function () {}; b.wallPictureOn = function () { return b.wall };
  vm.createContext(b); vm.runInContext(routerCode + '\n' + screens.map(s => 'screenDef(' + cs(s[0]) + ',{name:' + cs(s[1]) + (s[2] ? ',over:"main"' : '') + '});').join('\n') + '\n' +
    overlays.map(o => 'overlayDef(' + cs(o[0]) + ',{name:' + cs(o[1]) + '});').join('\n'), b); return b };
const ROUTER_SCRIPTS = {
  'the card from Explore and back': ['go:main', 'go:explore', 'go:main|full', 'back', 'back', 'back'],
  'a screen already in the history': ['go:main', 'go:explore', 'go:you', 'go:album', 'go:explore', 'back', 'back'],
  'a reset': ['go:main', 'go:explore', 'go:start|closed|reset', 'back', 'go:main|closed|reset', 'back'],
  'overlays stack, back closes the top': ['go:main', 'open:settings', 'open:credits', 'open:settings', 'back', 'close:menu', 'back', 'back'],
  'close every overlay': ['go:main', 'open:menu', 'open:ask', 'open:try', 'closeAll', 'back'],
  'the sheet without the camera': ['wall:0', 'go:explore', 'go:main|full', 'sheet:half', 'sheet:closed', 'go:you', 'go:main|full', 'back', 'go:main|full', 'back'],
  'the sheet with the camera': ['go:main', 'sheet:peek', 'sheet:peek', 'sheet:full', 'back', 'back'],
  'the same screen, a new stop': ['go:main|closed', 'go:main|half', 'go:main|half', 'go:main', 'go:explore|full', 'back'],
  'nothing to go back to': ['back', 'go:main', 'back'],
  'an open sheet and an overlay': ['go:main|half', 'open:howknow', 'back', 'back', 'back'],
  'pages over the main frame': ['go:main', 'go:kpage', 'go:viewer', 'back', 'go:term', 'back', 'back'],
};
const routerScripts = Object.keys(ROUTER_SCRIPTS).map(name => { const b = rbox(), after = [];
  ROUTER_SCRIPTS[name].forEach(op => { b.ev = []; const a = op.split(/[:|]/); let ret = '';
    if (a[0] === 'go') vm.runInContext('goScreen(' + cs(a[1]) + ',{stop:' + (a[2] ? cs(a[2]) : 'undefined') + ',reset:' + (a[3] === 'reset') + '})', b);
    else if (a[0] === 'sheet') vm.runInContext('sheetTo(' + cs(a[1]) + ')', b);
    else if (a[0] === 'open') ret = String(vm.runInContext('openOverlay(' + cs(a[1]) + ')', b));
    else if (a[0] === 'close') ret = String(vm.runInContext('closeOverlay(' + cs(a[1]) + ')', b));
    else if (a[0] === 'closeAll') vm.runInContext('closeOverlays()', b);
    else if (a[0] === 'back') { const r = vm.runInContext('back()', b); ret = r == null ? 'null' : r }
    else if (a[0] === 'wall') b.wall = a[1] === '1';
    const u = b.ui; after.push([u.view || '', u.stop, u.history.join(','), u.overlays.join(','), vm.runInContext('topOverlay()', b) || '', ret, b.ev.join(' ')].join('|')) });
  return [name, ROUTER_SCRIPTS[name], after] });

// the main screen's chrome: mainOn over the router's state, the camera, a scene, a tour, an open place, the overlays
const chromeCases = [];
{ const b = rbox(); b.G = { on: false }; b.LAB = { noCamera: false, noAR: false, screen: 'phone' }; b.D = { app: { main: { noAR: 'flat' } } };
  vm.runInContext(fnText(explore, 'function cameraOn(') + '\n' + fnText(main, 'function mainOn('), b);
  for (const view of ['main', 'explore']) for (const stop of ['closed', 'half']) for (const cam of [true, false]) for (const scene of [false, true]) for (const tour of [false, true])
    for (const tap of [false, true]) for (const ov of ['', 'ask', 'settings', 'contents', 'menu', 'try', 'credits']) {
      b.ui.view = view; b.ui.stop = stop; b.ui.overlays = ov ? [ov] : []; b.LAB.noCamera = !cam; b.LAB.screen = scene ? 'scene' : 'phone'; b.G.on = tour; b.ui.tap = tap ? { id: 'x' } : null;
      chromeCases.push([view, stop, cam ? 1 : 0, scene ? 1 : 0, tour ? 1 : 0, tap ? 1 : 0, ov].join(',') + '=' + (vm.runInContext('mainOn()', b) ? 1 : 0)) } }

// ---------- 4 · the first pages (screen/start.js, guidance/service.js, screen/choose.js, feedback.js's consent gate) ----------
const start = read('src/screen/start.js'), service = read('src/guidance/service.js'), catalog = read('src/guidance/catalog.js'), fb = read('src/feedback/feedback.js');
const grp = /\{id:"pages",name:"First pages",mode:"order",launch:true,seq:true,on:true,items:\[([^\]]*)\]\}/.exec(catalog);
const pageItems = {}; { let m, re = /(pg_\w+):\{id:"\1",label:"([^"]*)",on:(true|false),kind:"app",group:"pages",form:"page",page:"(\w+)"/g; while ((m = re.exec(catalog))) pageItems[m[1]] = { id: m[1], label: m[2], on: m[3] === 'true', page: m[4] } }
const pageOrder = grp[1].replace(/"/g, '').split(',');
const flowCode = cut(start, 'D.app.start={on:true', 'function startHtml(') + '\n' + fnText(start, 'function onbAgain(') + '\n' +
  cut(service, 'G.gd.pages=null;G.gd.camPerm="allowed";', '/* Who\'s exploring answered on its page') + '\n' +
  cut(choose, 'D.app.onboarding=', '/* the start\'s Depth lines') + '\n' + chooseQs + '\n' + chooseRun + '\n' + fnText(choose, 'function chooseDone(') + '\n' +
  fnText(explore, 'function cameraOn(') + '\n' + fnText(catalog, 'function gdGroupById(') + '\n' + fnText(catalog, 'function gdPageDefs(') + '\n' +
  fnText(fb, 'function fbCfg(') + '\n' + fnText(fb, 'function fbIs(') + '\n' + fnText(fb, 'function fbMetricsOn(') + '\n' + fnText(fb, 'function fbConsentDue(') + '\n' +
  'on("start.done",function(){if(fbConsentDue())fbConsentShow()});\n' + sectionStmts.filter(s => s.host === 'onboarding').map(s => s.text).join(';\n') + ';';
const fbox = () => { const b = { ev: [], timer: null, noDraw: false, ints: [] };
  Object.assign(b, { ui: {}, LAB: { noCamera: false, noAR: false }, G: { gd: { t: 0, cur: null }, on: false, demoSeq: 0 },
    D: { app: { main: { noAR: 'flat' }, feedback: { metrics: true, study: false } }, guidance: { remember: true, kinds: [{ groups: [{ id: 'pages', on: true, items: pageOrder.slice() }] }], items: JSON.parse(JSON.stringify(pageItems)) } },
    P: { profile: { asked: false, audience: 'expert', length: 'classic', interests: [] }, gdVisitor: { visits: 0, pages: null, visit: {} }, fb: { consent: null } },
    AUDN: { expert: 'Expert', fun: 'Fun' }, H: {} });
  b.on = function (k, f) { (b.H[k] = b.H[k] || []).push(f) };
  b.emit = function (k, d) { if (k === 'start.shown' || k === 'start.done') b.ev.push(k); (b.H[k] || []).forEach(f => f(d)) };
  b.renderPhone = b.gdLog = b.gdPagePaint = b.gdPagesUnpaint = b.feedback = b.uiEnterArm = b.gdStop = b.gdChip = b.stopTour = b.hideStopUi = b.say = function () {};
  b.ph = { querySelectorAll: function () { return [] } }; b.wallPictureOn = function () { return true };
  b.profileDefaults = function () { return { audience: 'expert', length: 'classic' } };
  b.gdNow = function () { return b.G.gd.t };
  // the guide's memory object (gdNewMemory / gdVisitMem: dozens of fields this flow never reads): its visits and pages only
  b.gdVisitStart = function (returning) { if (b.G.gd.pages) b.gdPagesEnd('a new visit', false); const keep = returning && b.D.guidance.remember !== false;
    if (keep) { b.P.gdVisitor.visits++; b.P.gdVisitor.visit = {} } else b.P.gdVisitor = { visits: 1, pages: null, visit: {} } };
  // Show me how it works: the walk on the wall (guidance's) records it, and says nothing here
  b.gdWalk = function () { b.ev.push('how'); return false };
  b.fbConsentShow = function () { b.ui.consent = true; b.ev.push('consent') };
  b.setProfile = function (k, v) { b.P.profile[k] = v };
  b.wallInterests = function () { return b.ints };
  b.setTimeout = function (f) { b.timer = f; return 1 }; b.clearTimeout = function () { b.timer = null };
  vm.createContext(b); vm.runInContext(routerCode + '\n' + screens.map(s => 'screenDef(' + cs(s[0]) + ',{name:' + cs(s[1]) + '});').join('\n') + '\n' +
    overlays.map(o => 'overlayDef(' + cs(o[0]) + ',{name:' + cs(o[1]) + '});').join('\n') + '\n' + getPath + '\nvar CHS_ROW_WHERE=function(){};\n' + flowCode, b);
  b.ui.view = null; return b };
const FLOW_SCRIPTS = {
  'a first run, the camera allowed': ['launch:first', 'startgo', 'consent:yes', 'next', 'next', 'cam', 'answer:yes'],
  'a first run, the camera refused, Explore': ['launch:first', 'startgo', 'consent:no', 'next', 'next', 'cam', 'answer:no', 'explore'],
  'the camera refused, then allowed in Settings': ['launch:first', 'startgo', 'consent:yes', 'next', 'next', 'cam', 'answer:no', 'settings', 'back', 'settings', 'switch', 'back'],
  'the camera refused, Try again': ['launch:first', 'startgo', 'consent:yes', 'next', 'next', 'cam', 'answer:no', 'retry', 'answer:yes'],
  'Skip on Hello: the camera still asked': ['launch:first', 'startgo', 'consent:yes', 'skip', 'cam', 'answer:yes'],
  'Show me how it works': ['launch:first', 'startgo', 'consent:yes', 'how', 'next', 'cam', 'answer:yes'],
  "Who's exploring at the start, one page": ['cfg:askAudience=start', 'launch:first', 'startgo', 'consent:yes', 'next', 'pick:audience=fun', 'next', 'cam', 'answer:yes'],
  "Who's exploring at the start, skipped": ['cfg:askAudience=start', 'launch:first', 'startgo', 'consent:yes', 'next', 'skip', 'answer:yes'],
  'one question a page': ['cfg:askAudience=start', 'cfg:askLength=start', 'cfg:layout=each', 'launch:first', 'startgo', 'consent:yes', 'next', 'next', 'next', 'next', 'cam', 'answer:yes'],
  'one question a page, Who\'s exploring skipped by Let\'s go': ['cfg:askAudience=start', 'cfg:layout=each', 'launch:first', 'startgo', 'consent:yes', 'next', 'next', 'next', 'cam', 'answer:yes'],
  'no Choose question: Choose left out': ['cfg:askStyle=false', 'launch:first', 'startgo', 'consent:yes', 'next', 'cam', 'answer:yes'],
  "the camera's page Off: its request alone": ['cfg:pg_camera=off', 'launch:first', 'startgo', 'consent:yes', 'next', 'next', 'answer:yes'],
  'the first pages Off': ['cfg:pages=off', 'launch:first', 'startgo', 'consent:yes', 'answer:yes'],
  'a later launch: no pages, Start holds': ['launch:first', 'startgo', 'consent:yes', 'next', 'next', 'cam', 'answer:yes', 'launch:later', 'hold'],
  'a later launch, Remember across visits Off': ['cfg:remember=false', 'launch:first', 'startgo', 'consent:yes', 'next', 'next', 'cam', 'answer:yes', 'launch:later', 'startgo', 'next', 'next'],
  'a later launch, the camera refused before': ['launch:first', 'startgo', 'consent:yes', 'next', 'next', 'cam', 'answer:no', 'explore', 'launch:later', 'hold'],
  'Start Off': ['cfg:start=off', 'launch:first', 'consent:yes', 'next', 'next', 'cam', 'answer:yes'],
  'no metrics: no consent': ['cfg:metrics=false', 'launch:first', 'startgo', 'next', 'next', 'cam', 'answer:yes'],
  'the consent unanswered, a later launch asks again': ['launch:first', 'startgo', 'next', 'next', 'cam', 'answer:yes', 'launch:later', 'hold'],
  'See the welcome again': ['launch:first', 'startgo', 'consent:yes', 'next', 'next', 'cam', 'answer:yes', 'again', 'next', 'next'],
  "See the welcome again, Who's exploring asked again": ['cfg:askAudience=start', 'launch:first', 'startgo', 'consent:yes', 'next', 'pick:audience=fun', 'next', 'cam', 'answer:yes', 'again', 'next'],
  "Who's exploring at the start, its question Off: the default stands": ['cfg:askAudience=start', 'cfg:questions=style,length', 'launch:first', 'startgo', 'consent:yes', 'next', 'next', 'cam', 'answer:yes'],
};
const flowScripts = Object.keys(FLOW_SCRIPTS).map(name => { const b = fbox(), after = [];
  FLOW_SCRIPTS[name].forEach(op => { b.ev = []; const a = op.split(':'), V = s => vm.runInContext(s, b);
    if (a[0] === 'cfg') { const [k, v] = a[1].split('=');
      if (k === 'pg_camera') b.D.guidance.items.pg_camera.on = false; else if (k === 'pages') b.D.guidance.kinds[0].groups[0].on = false;
      else if (k === 'questions') b.D.app.onboarding.questions = v.split(',').map(q => ({ section: q }));
      else if (k === 'remember') b.D.guidance.remember = false; else if (k === 'start') b.D.app.start.on = false; else if (k === 'metrics') b.D.app.feedback.metrics = false;
      else b.D.app.onboarding[k] = v === 'true' ? true : v === 'false' ? false : v }
    else if (a[0] === 'launch') V('gdLaunch(' + cs(a[1]) + ')');
    else if (a[0] === 'startgo') V('startGo()');
    else if (a[0] === 'hold') { const t = b.timer; b.timer = null; if (t) t() }
    else if (a[0] === 'consent') { b.P.fb.consent = a[1]; b.ui.consent = false }
    else if (a[0] === 'next') V('gdPagesNext()');
    else if (a[0] === 'how') V('gdPagesNext(true)');
    else if (a[0] === 'skip') V('gdPagesSkip()');
    // a pick on Choose: the click handler's two lines (screen/choose.js: "audience" answers Who's exploring; setProfile)
    else if (a[0] === 'pick') { const [k, v] = a[1].split('='); if (k === 'audience') b.P.profile.asked = true; b.setProfile(k, v) }
    else if (a[0] === 'cam') V('gdCamAsk()');
    else if (a[0] === 'answer') V('gdCamAnswer(' + (a[1] === 'yes') + ')');
    else if (a[0] === 'settings') V('gdCamSettings()');
    else if (a[0] === 'switch') V('gdCamSwitch()');
    else if (a[0] === 'back') V('gdCamBack()');
    else if (a[0] === 'retry') V('gdCamRetry()');
    else if (a[0] === 'explore') V('gdCamExplore()');
    else if (a[0] === 'again') V('onbAgain()');
    const Pl = b.G.gd.pages, n = V('gdPageNow()'), mem = b.P.gdVisitor.pages;
    after.push([b.ui.view || '', b.ui.history.join(','), Pl ? Pl.run.join(',') + '@' + Pl.i + (Pl.cam ? '/' + Pl.cam : '') + (Pl.how ? '/how' : '') + (Pl.skipped ? '/skipped' : '') : '',
      n ? n.id : '', b.G.gd.camPerm, b.P.profile.asked ? 1 : 0, b.P.profile.audience, b.ui.consent ? 1 : 0, mem ? mem.visit + (mem.how ? '/how' : '') + (mem.skipped ? '/skipped' : '') : '',
      b.ui.view === 'start' ? (b.ui.startFirst ? 'button' : 'holds') : '', b.timer ? 1 : 0, b.ev.join(' ')].join('|')) });
  return [name, FLOW_SCRIPTS[name], after] });

// ---------- the fixture ----------
const tuple = l => '(' + l.map(v => typeof v === 'boolean' ? String(v) : typeof v === 'number' ? (Number.isInteger(v) ? v + 'f' : v + 'f') : cs(v)).join(', ') + ')';
let o = '// GENERATED by _compile_check/export_lab_appshell.js from the committed Lab (' + new Date().toISOString().slice(0, 10) + '): do not edit.\n' +
  '// The Lab\'s own answers for part 4 (K4): core/theme.js formatOf / formatClasses and D.theme.formats, screen/device.js DEVICES, every\n' +
  '// screenDef / overlayDef / sectionDef / actionDef (scopes) of src/, the default lists, sectionsOf over Choose\'s, Settings\' and Explore\'s\n' +
  '// cases, screen/router.js over scripted taps, main.js mainOn, and the first pages (start.js, guidance/service.js, choose.js, the consent\'s gate).\n' +
  '// A state line is view|history|overlays|top|return|changes (router) or view|history|pages run@i/cam|page|camera|asked|audience|consent|\n' +
  '// memory|start|start timer|events (first pages).\n' +
  'namespace TileStories.Editor.Tests\n{\n    public static class LabAppShellFixture\n    {\n' +
  '        public const int TabletMinShort = ' + fx.D.theme.formatRule.tabletMinShort + ';\n\n' +
  '        public static readonly (string Format, string Name, bool Land, bool Wide, (string Name, string Value)[] Lengths, (string Name, string Value)[] Numbers)[] Formats =\n        {\n' +
  formats.map(f => '            (' + cs(f.format) + ', ' + cs(f.name) + ', ' + f.land + ', ' + f.wide + ', ' + ['lengths', 'numbers'].map(k => 'new (string, string)[] { ' + (f.tokens[k] || []).map(t => '(' + cs(t.name) + ', ' + cs(t.value) + ')').join(', ') + ' }').join(', ') + '),').join('\n') + '\n        };\n\n' +
  '        public static readonly (float W, float H, string Format, string Classes)[] Sizes =\n        {\n' + sizes.map(s => '            ' + tuple(s) + ',').join('\n') + '\n        };\n\n' +
  '        public static readonly (string Id, string Label, float W, float H, string Kind, float Top, float Right, float Bottom, float Left)[] Devices =\n        {\n' +
  Object.keys(fx.DEVICES).map(k => { const d = fx.DEVICES[k]; return '            ' + tuple([k, d.label, d.w, d.h, d.kind, d.safe.top, d.safe.right, d.safe.bottom, d.safe.left]) + ',' }).join('\n') + '\n        };\n\n' +
  '        public static readonly (string Id, string Name, string Over, string Module)[] Screens =\n        {\n' + screens.map(s => '            ' + tuple(s) + ',').join('\n') + '\n        };\n\n' +
  '        public static readonly (string Id, string Name, string Module)[] Overlays =\n        {\n' + overlays.map(s => '            ' + tuple(s) + ',').join('\n') + '\n        };\n\n' +
  '        public static readonly (string Host, string Key, string Name, string Line, string On, string Fixed, bool Offers, string Node, string Module)[] Sections =\n        {\n' +
  sections.map(s => '            ' + tuple(s) + ',').join('\n') + '\n        };\n\n' +
  '        // the app-scope actions (actionDef with scopes): key, name, icon, word, scopes, module\n' +
  '        public static readonly (string Key, string Name, string Icon, string Word, string Scopes, string Module)[] Actions =\n        {\n' + actions.map(s => '            ' + tuple(s) + ',').join('\n') + '\n        };\n\n' +
  '        public static readonly string[] OnboardingQuestions = ' + arr(ON.questions.map(q => q.section)) + ';\n' +
  '        public static readonly (string Action, string Icon, string Word)[] QuickIcons = { ' + ON.quickIcons.map(q => tuple([q.action, q.icon, q.word])).join(', ') + ' };\n' +
  '        public const string AskAudience = ' + cs(ON.askAudience) + ', AskLength = ' + cs(ON.askLength) + ', AskInterests = ' + cs(ON.askInterests) + ', Layout = ' + cs(ON.layout) + ';\n' +
  '        public const bool AskStyle = ' + ON.askStyle + ';\n' +
  '        public static readonly string[] SettingsAreas = ' + arr(SET.areas.map(a => a.section)) + ';\n' +
  '        public static readonly string[] ExploreExpert = ' + arr(XP.expert) + ', ExploreFun = ' + arr(XP.fun) + ';\n' +
  '        public static readonly (string Action, string Icon, string Word)[] MainBar = { ' + BAR.map(q => tuple([q.action, q.icon, q.word])).join(', ') + ' };\n' +
  '        public const int MainBarMax = ' + MAX + ';\n' +
  '        public static readonly string[] PageOrder = ' + arr(pageOrder) + ';\n' +
  '        public static readonly (string Id, string Label, bool On, string Page)[] Pages = { ' + pageOrder.map(k => tuple([k, pageItems[k].label, pageItems[k].on, pageItems[k].page])).join(', ') + ' };\n' +
  '        public const float StartHold = ' + vm.runInNewContext(cut(start, 'D.app.start=', ';') + ';D.app.start.hold', { D: { app: {} } }) + 'f;\n\n' +
  '        // order,askStyle,askAudience,askLength,askInterests,asked,interests,all = the questions | the run, one a page | the run, one page\n' +
  '        public static readonly string[] ChooseCases =\n        {\n' + chooseCases.map(c => '            ' + cs(c) + ',').join('\n') + '\n        };\n\n' +
  '        // variant,wall,help,downloads = the areas shown\n        public static readonly string[] SettingsCases = ' + arr(settingsCases) + ';\n\n' +
  '        // audience,places,tours,stories,camera,wall = the sections shown\n        public static readonly string[] ExploreCases =\n        {\n' + exploreCases.map(c => '            ' + cs(c) + ',').join('\n') + '\n        };\n\n' +
  '        // view,stop,camera,scene,tour,tap,overlay = the chrome shows (mainOn)\n        public static readonly string[] ChromeCases =\n        {\n' + chromeCases.map(c => '            ' + cs(c) + ',').join('\n') + '\n        };\n\n' +
  '        public static readonly (string Name, string[] Ops, string[] After)[] RouterScripts =\n        {\n' +
  routerScripts.map(r => '            (' + cs(r[0]) + ',\n                ' + arr(r[1]) + ',\n                ' + arr(r[2]) + '),').join('\n') + '\n        };\n\n' +
  '        public static readonly (string Name, string[] Ops, string[] After)[] FlowScripts =\n        {\n' +
  flowScripts.map(r => '            (' + cs(r[0]) + ',\n                ' + arr(r[1]) + ',\n                ' + arr(r[2]) + '),').join('\n') + '\n        };\n    }\n}\n';
fs.writeFileSync(path.join(OUT, 'LabAppShellFixture.cs'), o);
console.log('formats ' + formats.length + ', sizes ' + sizes.length + ', screens ' + screens.length + ', overlays ' + overlays.length + ', sections ' + sections.length +
  ', actions ' + actions.length + ', choose ' + chooseCases.length + ', settings ' + settingsCases.length + ', explore ' + exploreCases.length + ', chrome ' + chromeCases.length +
  ', router scripts ' + routerScripts.length + ', flow scripts ' + flowScripts.length);
