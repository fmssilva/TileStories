// U-WC2-STUDY2 capture (page only, never src): node capture.js [lab url] [only,ids]
// Reuses U-WC2-STUDY's scene host (../wc2/inject.js) + this round's pieces (inject2.js) over a clean copy of HEAD's Lab
// (design-study §4) and prints each scene's phone (390x844 @2x) as JPEG beside this file. looks: pl · pd · yl · yd.
const path = require('path'), fs = require('fs');
const pw = require(process.env.PW || 'C:/wc2b/proj_guides/_4.2_TileStories_Lab/lab_src/node_modules/playwright-core');
const URL = process.argv[2] || 'http://127.0.0.1:8672/lab_src/tilestories-lab.html?wall=short#probe';
const ONLY = (process.argv[3] || '').split(',').filter(Boolean);
const OUT = __dirname;
const LOOK = { pl: ['premium', 'light'], pd: ['premium', 'dark'], yl: ['playful', 'light'], yd: ['playful', 'dark'] };
(async () => {
  const b = await pw.chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--disable-accelerated-2d-canvas'] });
  const p = await b.newPage({ viewport: { width: 1600, height: 1000 }, deviceScaleFactor: 2 });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(URL, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 120000 }); await p.waitForTimeout(800);
  const R = s => p.evaluate(x => LAB.run(x), s);
  await R('LAB.rowDemo=false;D.card.hints.on=false;LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;P.profile.lang="en";P.profile.text="m";P.profile.motion="reduced";ui.device="phone_p";""');
  const base = 'if(G.on)stopTour();hideStopUi();closeOverlays();if(ui.tap)tapClose(true);LAB.ar.dev="tracking";camTurn(0,0,0);goScreen("main",{stop:"closed"});renderAll(false);""';
  const look = async k => { await R(`P.profile.theme="${LOOK[k][0]}";P.profile.mode="${LOOK[k][1]}";emit("profileChanged","theme");` + base); await p.waitForTimeout(1400); };
  await look('pl');
  await R(fs.readFileSync(path.join(__dirname, '..', 'wc2', 'inject.js'), 'utf8') + ';' + fs.readFileSync(path.join(__dirname, 'inject2.js'), 'utf8') + ';""');
  const scenes = require('./scenes.js');
  let n = 0;
  for (const sc of scenes) {
    if (ONLY.length && !ONLY.some(o => sc.id.startsWith(o))) continue;
    for (const k of sc.looks || ['pl']) {
      await look(k);
      await R('(' + sc.fn.toString() + ')(window.WC2,"' + k + '");""');
      await p.waitForTimeout(sc.wait || 350); await R('WC2.rehide();""');
      const bx = await p.evaluate(() => { const r = document.querySelector('.ph').getBoundingClientRect(); return { x: r.left, y: r.top, width: r.width, height: r.height } });
      await p.screenshot({ clip: bx, path: path.join(OUT, sc.id + (sc.looks ? '_' + k : '') + '.jpg'), type: 'jpeg', quality: 86, timeout: 60000 });
      n++;
    }
  }
  console.log((errs.length ? 'PAGE ERRORS ' + errs.slice(0, 3).join(' | ') : 'no page error') + ' · ' + n + ' prints');
  await b.close();
})().catch(e => { console.log('FAIL ' + e.stack); process.exit(1); });
