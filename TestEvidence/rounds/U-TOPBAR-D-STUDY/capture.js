// U-TOPBAR-D-STUDY capture: node capture.js  -> rec.jpg, ar.jpg, page.jpg beside this file (one Edge, closed at the end)
const path = require('path');
const pw = require(process.env.PW || 'C:/Users/franc/Desktop/TileStories/proj_guides/_4.2_TileStories_Lab/lab_src/node_modules/playwright-core');
(async () => {
  const b = await pw.chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1800, height: 1200 }, deviceScaleFactor: 2 });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto('file:///' + path.join(__dirname, 'topbar_d.html').replace(/\\/g, '/'));
  await p.evaluate(() => document.fonts.ready); await p.waitForTimeout(600);
  for (const [id, f] of [['sheet-rec', 'rec'], ['sheet-ar', 'ar'], ['sheet-page', 'page']])
    await p.locator('#' + id).screenshot({ path: path.join(__dirname, f + '.jpg'), type: 'jpeg', quality: 88 });
  console.log(errs.length ? 'PAGE ERRORS ' + errs.join(' | ') : 'ok');
  await b.close();
})().catch(e => { console.log('FAIL ' + e.stack); process.exit(1); });
