// U-WC2-STUDY4 capture (page only, never src): node capture.js [lab url] [only,ids]
// Reuses the scene host of U-WC2-STUDY (../wc2/inject.js) and STUDY2 (../wc2b/inject2.js) + this round's pieces (../wc2c/inject3.js) + this round's (inject4.js), over a
// clean copy of HEAD's Lab (design-study §4); prints each scene's phone (390x844 @2x) as JPEG beside this file. Premium light only.
const path = require('path'), fs = require('fs');
const pw = require(process.env.PW || 'C:/wc2d/proj_guides/_4.2_TileStories_Lab/lab_src/node_modules/playwright-core');
const URL = process.argv[2] || 'http://127.0.0.1:8674/lab_src/tilestories-lab.html?wall=short#probe';
const ONLY = (process.argv[3] || '').split(',').filter(Boolean);
const OUT = __dirname;
(async () => {
  const b = await pw.chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--disable-accelerated-2d-canvas'] });
  const p = await b.newPage({ viewport: { width: 1600, height: 1000 }, deviceScaleFactor: 2 });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(URL, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 120000 }); await p.waitForTimeout(800);
  const R = s => p.evaluate(x => LAB.run(x), s);
  await R('LAB.rowDemo=false;D.card.hints.on=false;LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;P.profile.lang="en";P.profile.text="m";P.profile.motion="reduced";ui.device="phone_p";""');
  await R('P.profile.theme="premium";P.profile.mode="light";emit("profileChanged","theme");""');
  const base = 'if(G.on)stopTour();hideStopUi();closeOverlays();if(ui.tap)tapClose(true);LAB.ar.dev="tracking";LAB.ar.lockAt=-1e9;camTurn(0,0,0);goScreen("main",{stop:"closed"});renderAll(false);""';
  await R(base); await p.waitForTimeout(1400);
  await R(['../wc2/inject.js', '../wc2b/inject2.js', '../wc2c/inject3.js', 'inject4.js'].map(f => fs.readFileSync(path.join(__dirname, f), 'utf8')).join(';\n') + ';""');
  const scenes = require('./scenes.js');
  let n = 0;
  for (const sc of scenes) {
    if (ONLY.length && !ONLY.some(o => sc.id.startsWith(o))) continue;
    await R(base); await p.waitForTimeout(300);
    if (sc.pre) { await R('(' + sc.pre.toString() + ')();""'); await p.waitForTimeout(sc.preWait || 900); }
    await R('(' + sc.fn.toString() + ')(window.WC2);""');
    await p.waitForTimeout(sc.wait || 350); await R('WC2.rehide();""');
    const bx = await p.evaluate(() => { const r = document.querySelector('.ph').getBoundingClientRect(); return { x: r.left, y: r.top, width: r.width, height: r.height } });
    await p.screenshot({ clip: bx, path: path.join(OUT, sc.id + '.jpg'), type: 'jpeg', quality: 86, timeout: 60000 });
    n++;
  }
  console.log((errs.length ? 'PAGE ERRORS ' + errs.slice(0, 3).join(' | ') : 'no page error') + ' · ' + n + ' prints');
  await b.close();
})().catch(e => { console.log('FAIL ' + e.stack); process.exit(1); });
