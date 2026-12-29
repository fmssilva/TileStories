// U-MARK-STUDY capture: node capture.js [id ...] — one JPEG per scene × format into ../prints (Edge headless, one browser).
const path = require('path');
const pw = require('C:/Users/franc/Desktop/TileStories/proj_guides/_4.2_TileStories_Lab/lab_src/node_modules/playwright-core');
(async () => {
  const b = await pw.chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--allow-file-access-from-files'] });
  const p = await b.newPage({ viewport: { width: 2600, height: 1000 }, deviceScaleFactor: 1 });
  const errs = []; p.on('pageerror', e => errs.push(e.message)); p.on('requestfailed', r => errs.push('failed ' + r.url()));
  await p.goto('file:///' + path.join(__dirname, 'render.html').replace(/\\/g, '/'));
  const ids = process.argv.slice(2).length ? process.argv.slice(2) : await p.evaluate(() => Object.keys(SCENES));
  for (const id of ids) {
    const only = await p.evaluate(i => !!SCENES[i].only, id);
    for (const fmt of only ? ['phone'] : ['phone', 'tablet']) {
      await p.setViewportSize({ width: 2600, height: 1000 });
      await p.evaluate(([i, f]) => renderSheet(i, f), [id, fmt]);
      const e = await p.$('#stage');
      await e.screenshot({ path: path.join(__dirname, '..', 'prints', `${id}_${fmt}.jpg`), type: 'jpeg', quality: 82 });
    }
  }
  console.log(errs.length ? 'ERRORS ' + errs.slice(0, 5).join(' | ') : 'no page error', ids.length, 'scenes');
  await b.close();
})().catch(e => { console.log('FAIL ' + e.stack); process.exit(1); });
