// U-TOPBAR-D-STUDY2 capture: node capture.js [zoomDir] -> rec.jpg, ar.jpg, page.jpg, dark.jpg beside this file (one Edge, closed at the end)
// with zoomDir: the same sheets at 3x as PNG there (for the 3x text check).
const path = require('path');
const pw = require(process.env.PW || 'C:/Users/franc/Desktop/TileStories/proj_guides/_4.2_TileStories_Lab/lab_src/node_modules/playwright-core');
const zoom = process.argv[2];
(async () => {
  const b = await pw.chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 2300, height: 1400 }, deviceScaleFactor: zoom ? 3 : 2 });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto('file:///' + path.join(__dirname, 'topbar_d2.html').replace(/\\/g, '/'));
  await p.evaluate(() => document.fonts.ready); await p.waitForTimeout(800);
  for (const [id, f] of [['sheet-rec', 'rec'], ['sheet-ar', 'ar'], ['sheet-page', 'page'], ['sheet-dark', 'dark']])
    await p.locator('#' + id).screenshot(zoom ? { path: path.join(zoom, f + '.png') } : { path: path.join(__dirname, f + '.jpg'), type: 'jpeg', quality: 86 });
  console.log(errs.length ? 'PAGE ERRORS ' + errs.join(' | ') : 'ok');
  await b.close();
})().catch(e => { console.log('FAIL ' + e.stack); process.exit(1); });
