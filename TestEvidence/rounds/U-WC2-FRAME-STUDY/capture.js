// U-WC2-FRAME-STUDY capture (page only): node capture.js — prints each figure of frames.html beside this file and the frames.jpg sheet (Edge headless, one browser).
const path = require('path');
const pw = require(process.env.PW || 'C:/Users/franc/Desktop/TileStories/proj_guides/_4.2_TileStories_Lab/lab_src/node_modules/playwright-core');
const IDS = ['REC4', 'TIGHT', 'STRIP', 'OA', 'OB', 'OC', 'OD', 'FINAL'];
(async () => {
  const b = await pw.chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--allow-file-access-from-files'] });
  const p = await b.newPage({ viewport: { width: 1380, height: 1000 }, deviceScaleFactor: 2 });
  const errs = []; p.on('pageerror', e => errs.push(e.message)); p.on('requestfailed', r => errs.push('failed ' + r.url()));
  await p.goto('file:///' + path.join(__dirname, 'frames.html').replace(/\\/g, '/'));
  await p.waitForTimeout(2600); // let the laps move off 0 so the comets sit at different places
  await p.evaluate(() => document.body.classList.add('freeze'));
  for (const id of IDS) { const e = await p.$('#' + id); await e.screenshot({ path: path.join(__dirname, 'shots', id + '.png') }); }
  // The sheet: options A-D in 4 looks + the strip + the tight case, on one page
  await p.evaluate(() => {
    const s = document.createElement('div'); s.id = 'SHEET'; s.style.cssText = 'background:#F4F1EC;padding:16px;width:1300px';
    const add = (t, id) => { const h = document.createElement('div'); h.style.cssText = 'font:700 15px Segoe UI;margin:10px 0 6px'; h.textContent = t; s.appendChild(h); s.appendChild(document.getElementById(id).cloneNode(true)); };
    add('Opção A · Vidro + luz que corre — RECOMENDADO', 'OA'); add('Opção A · 40 % tapada', 'TIGHT'); add('Opção A · a luz a correr (escolhida, 6 s)', 'STRIPROW');
    add('Opção B · Aresta fina + sombra', 'OB'); add('Opção C · Bisel dourado', 'OC'); add('Opção D · Só a escolhida', 'OD');
    s.querySelectorAll('[id]').forEach(e => e.removeAttribute('id')); s.id = 'SHEET';
    document.body.prepend(s);
  });
  const sh = await p.$('#SHEET'); await sh.screenshot({ path: path.join(__dirname, 'shots', 'sheet.png') });
  console.log(errs.length ? 'ERRORS ' + errs.slice(0, 5).join(' | ') : 'no page error', IDS.length, 'prints');
  await b.close();
})().catch(e => { console.log('FAIL ' + e.stack); process.exit(1); });
