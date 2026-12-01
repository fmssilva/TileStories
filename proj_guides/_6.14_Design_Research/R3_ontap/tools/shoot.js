// R3 captures: node tools/shoot.js <jobs.json> <outdir>  (run from R3_ontap/; take the heavy lock first).
// jobs.json: [{name, state:{...R3.set keys}, contrast?:true}]. Each job: the phone element as <outdir>/<name>.png; a contrast job
// also writes <name>.boxes.json (each text's box and colour) and <name>.bg.png (the same frame with the words hidden), for contrast.py.
// Playwright: the Lab's playwright-core (lab_src/node_modules), driving the installed Edge (no download).
const path = require('path'), fs = require('fs');
const pw = require(path.resolve(__dirname, '../../../_4.2_TileStories_Lab/lab_src/node_modules/playwright-core'));
const EDGE = 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
(async () => {
  const jobs = JSON.parse(fs.readFileSync(process.argv[2], 'utf8')), out = process.argv[3];
  fs.mkdirSync(out, { recursive: true });
  const b = await pw.chromium.launch({ executablePath: EDGE, headless: true });
  const pg = await b.newPage({ viewport: { width: 760, height: 900 }, deviceScaleFactor: 1 });
  await pg.goto('file:///' + path.resolve(__dirname, '../proto.html').replace(/\\/g, '/') + '?idle=0');
  await pg.waitForFunction(() => window.R3 && document.fonts.status === 'loaded');
  await pg.waitForTimeout(400);
  for (const j of jobs) {
    await pg.evaluate(s => window.R3.set(Object.assign({ idle: 0, tm: 0 }, s)), j.state);
    await pg.waitForTimeout(j.wait || 650);
    const ph = await pg.$('#phone');
    await ph.screenshot({ path: path.join(out, j.name + '.png') });
    if (j.contrast) {
      const boxes = await pg.evaluate(() => {
        const r0 = document.getElementById('phone').getBoundingClientRect();
        return [...document.querySelectorAll('#phone .tx')].filter(e => e.offsetParent && +getComputedStyle(e).opacity !== 0).map(e => {
          // the words' own box (their text nodes), not the element's block: a label's padding or a block's empty width is not behind a glyph
          const rg = document.createRange(), rs = [];
          for (const n of e.childNodes) if (n.nodeType === 3 && n.textContent.trim()) { rg.selectNodeContents(n); rs.push(...rg.getClientRects()); }
          const u = rs.length ? rs.reduce((a, q) => ({ left: Math.min(a.left, q.left), top: Math.min(a.top, q.top), right: Math.max(a.right, q.right), bottom: Math.max(a.bottom, q.bottom) }), { left: 1e9, top: 1e9, right: -1e9, bottom: -1e9 }) : e.getBoundingClientRect();
          const r = { left: u.left, top: u.top, width: u.right - u.left, height: u.bottom - u.top }, cs = getComputedStyle(e);
          return { t: e.textContent.trim().slice(0, 24), x: r.left - r0.left, y: r.top - r0.top, w: r.width, h: r.height, c: cs.color, fs: cs.fontSize };
        }).filter(b => b.w > 2 && b.x > -5 && b.y > -5 && b.x + b.w < r0.width + 5 && b.y + b.h < r0.height + 5);
      });
      fs.writeFileSync(path.join(out, j.name + '.boxes.json'), JSON.stringify(boxes));
      await pg.addStyleTag({ content: '#phone .tx,#phone .tx *{color:transparent!important;text-shadow:none!important}#phone .tx svg{visibility:hidden}' });
      await pg.waitForTimeout(80);
      await ph.screenshot({ path: path.join(out, j.name + '.bg.png') });
      await pg.evaluate(() => { const s = [...document.querySelectorAll('style')].pop(); s.remove(); });
    }
    console.log('shot', j.name);
  }
  await b.close();
})().catch(e => { console.error(e); process.exit(1); });
