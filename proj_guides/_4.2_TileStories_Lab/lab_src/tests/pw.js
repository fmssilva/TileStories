// Playwright for the tests: package.json's devDependency playwright-core (npm install, once, in lab_src/); PW=<path> names another
// copy. The tests launch the installed Edge (executablePath), so no browser is downloaded.
//   const { chromium, labUrl } = require('./pw');  const url = labUrl('#probe');
// labUrl(hash, o): the page over the Lab's local http server (tools/serve.py, http://localhost:$LAB_PORT/lab_src/..., LAB_PORT default 8642: one port per copy of the Lab), started first if it
// is not running: over http the page loads its assets/ (the 3D mascot's models) and can read a picture back from a canvas.
// The wall: the Lab opens on its long wall (world/long-wall.js, call 153 c), but the tests written for today's short wall (its places,
// positions and sections) pin it here, in one place: ?wall=short, unless the test asks for the long wall (o.wall "long").
const path = require('path'), { execFileSync } = require('child_process');
let pw;
try { pw = require(process.env.PW || 'playwright-core') } catch (e) {
  console.log('The tests need Playwright: run "npm install" in ' + path.dirname(__dirname) + ' (package.json), or set PW to a copy of it. ' + e.message);
  process.exit(2);
}
const SERVE = path.join(__dirname, '..', 'tools', 'serve.py'), PORT = Number(process.env.LAB_PORT) || 8642;
let served = false;
function labUrl(hash, o) {
  if (!served) {
    try { execFileSync(process.env.PYTHON || 'python', [SERVE, '--ensure'], { stdio: 'pipe' }) } catch (e) {
      console.log('The Lab server did not start (python tools/serve.py --ensure): ' + String(e.stdout || e.message).trim()); process.exit(2);
    }
    served = true;
  }
  return 'http://localhost:' + PORT + '/lab_src/tilestories-lab.html' + (o && o.wall === 'long' ? '' : '?wall=short') + (hash || '');
}
// The tests' one navigation limit (page.goto, reload, a click that navigates): every page and context a test opens takes it, so no file
// sets its own. 120 s: the Lab's page reaches "load" in about 5 s on this computer (its late arrivals, the voice sets' and the music's
// scripts among them, fold into one Editor redraw after the load event: editor/shell.js's renderEditorLater), and the limit leaves room for
// a slow machine or a busy CPU. A goto with its own timeout keeps it
const NAV_TIMEOUT_MS = 120000;
// The tests' launch args, added to every Edge the tests start (launch and launchPersistentContext, the self-test's walk among them):
// the 2D canvas drawn on the CPU. When the headless Edge has no GPU and WebGL falls to SwiftShader, an accelerated 2D canvas is
// rasterised by that software GPU at each present: the Lisbon panorama's world canvas, redrawn every frame, ran at 1-1.3 fps (a 2 s
// frame), 6 fps with this flag; on this computer's GPU it costs that scene 60 -> 21 fps and nothing else (p70's fps probe).
const LAUNCH_ARGS = ['--disable-accelerated-2d-canvas'];
const withArgs = o => Object.assign({}, o, { args: ((o && o.args) || []).concat(LAUNCH_ARGS.filter(a => !((o && o.args) || []).includes(a))) });
// chromium as Playwright's, but each browser it launches takes LAUNCH_ARGS and sets NAV_TIMEOUT_MS on every page and context it opens
const chromium = Object.create(pw.chromium);
chromium.launchPersistentContext = function (dir, opts) { return pw.chromium.launchPersistentContext(dir, withArgs(opts)) };
chromium.launch = async function (opts) {
  const browser = await pw.chromium.launch(withArgs(opts)), newPage = browser.newPage.bind(browser), newContext = browser.newContext.bind(browser);
  browser.newPage = async function (o) { const page = await newPage(o); page.setDefaultNavigationTimeout(NAV_TIMEOUT_MS); return page };
  browser.newContext = async function (o) { const ctx = await newContext(o); ctx.setDefaultNavigationTimeout(NAV_TIMEOUT_MS); return ctx };
  return browser;
};
// The tour's own landing, the one wait of every placement check on a tour (merge P6.8): resolves true once the tour's scroll for the
// step now told has landed (guide/tour-scroll.js's tourScroll.landed, TS.landedAt, after the step began: G.stepAt), no scroll of the tour
// runs or is due (TS.tw, G.autoScrollTill), the base duration has passed since (the mascot's own wait, guide/dock.js azuScrolling) and
// the mascot stands at its place (its layout top at its set top) for two frames running; false after ms. Polled each frame, never by
// time samples: on a slow page "unchanged for 3 samples" fell between two frames of the scroll (P6.7, probe 5).
async function tourLanded(page, ms) {
  const src = `(function(){var now=performance.now(),m=ph.querySelector(".mascot"),w=window.__tourLanded||(window.__tourLanded={n:0});
    if(!G.on||TS.tw||now<(G.autoScrollTill||0)||!(TS.landedAt>=(G.stepAt||0))||now-TS.landedAt<themeMs("--ts-duration")+300){w.n=0;return false}
    var y=m?m.offsetTop:0,at=m?Math.abs(y-(parseFloat(m.style.top)||y))<.5:true;if(!at||y!==w.y){w.y=y;w.n=0;return false}return ++w.n>=2})()`;
  return page.waitForFunction(s => window.LAB.run(s), src, { polling: 'raf', timeout: ms || 15000 }).then(() => true, () => false);
}
// A guide tip's own landing, the wait of every check that measures a tip's place (merge P6.8): resolves true once the tip showing now
// (G.gd.cur, its id when given) has landed (guidance/present.js's gdTip.placed, c.placedAt: Azu's hop over and the tip placed again
// from where Azu stands), and then the bubble and Azu stand where it put them (their boxes the same for three frames running, no
// animation on Azu: a redraw that places the tip again, a new language, moves them without a hop); false after ms. The hop's frames
// are not a place: a check that measured "no animation on Azu" could read the bubble at the hop's start, over the markers' names (P6.7).
async function tipPlaced(page, ms, id) {
  const src = `(function(){var c=G.gd.cur,w=window.__tipPlaced||(window.__tipPlaced={n:0,k:""});if(!c||!c.placedAt${id ? `||c.item.id!==${JSON.stringify(id)}` : ''}){w.n=0;return false}
    var b=ph.querySelector(".gdbub:not(.gd-out)"),a=ph.querySelector(".azfab"),r=function(e){if(!e)return"";var q=e.getBoundingClientRect();return[q.left,q.top,q.right,q.bottom].map(Math.round).join()};
    if(a&&a.getAnimations&&a.getAnimations().length){w.n=0;return false}var k=r(b)+"|"+r(a);if(k!==w.k){w.k=k;w.n=0;return false}return ++w.n>=3})()`;
  return page.waitForFunction(s => window.LAB.run(s), src, { polling: 'raf', timeout: ms || 8000 }).then(() => true, () => false);
}
module.exports = Object.assign(Object.create(pw), { labUrl, chromium, NAV_TIMEOUT_MS, tourLanded, tipPlaced });
