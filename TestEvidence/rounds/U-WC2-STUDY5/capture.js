// U-WC2-STUDY5 capture (page only): node capture.js — prints each figure of study5.html as PNG beside this file (Edge headless, one browser).
const path = require('path');
const pw = require(process.env.PW || 'C:/Users/franc/Desktop/TileStories/proj_guides/_4.2_TileStories_Lab/lab_src/node_modules/playwright-core');
const IDS = ['A1', 'A2a', 'A2b', 'A2c', 'A3', 'B1_phone_p', 'B1_phone_l', 'B1_tab_p', 'B1_tab_l', 'B2', 'B3a', 'B3b', 'B3c', 'C1', 'C2', 'F1'];
(async () => {
  const b = await pw.chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--allow-file-access-from-files'] });
  const p = await b.newPage({ viewport: { width: 1560, height: 1000 }, deviceScaleFactor: 2 });
  const errs = []; p.on('pageerror', e => errs.push(e.message)); p.on('requestfailed', r => errs.push('failed ' + r.url()));
  await p.goto('file:///' + path.join(__dirname, 'study5.html').replace(/\\/g, '/'));
  await p.waitForTimeout(1500);
  for (const id of IDS) { const e = await p.$('#' + id); await e.screenshot({ path: path.join(__dirname, id + '.png') }); }
  console.log(errs.length ? 'ERRORS ' + errs.slice(0, 5).join(' | ') : 'no page error', IDS.length, 'prints');
  await b.close();
})().catch(e => { console.log('FAIL ' + e.stack); process.exit(1); });
