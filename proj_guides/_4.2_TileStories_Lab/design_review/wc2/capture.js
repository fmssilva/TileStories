// U-WC2-STUDY capture (page only, never src): node capture.js <lab url> [only,ids] [looks]
// Loads a clean copy of the Lab (design-study §4), injects inject.js + scenes.js and prints each scene's phone (390x844 @2x) as JPEG
// beside this file. looks: pl (Premium light, default) · pd · yl (Playful light) · yd; a scene names the looks it needs.
const path = require('path'), fs = require('fs');
const pw = require(process.env.PW || 'C:/wc2s/proj_guides/_4.2_TileStories_Lab/lab_src/node_modules/playwright-core');
const URL = process.argv[2] || 'http://localhost:8671/lab_src/tilestories-lab.html?wall=short#probe';
const ONLY = (process.argv[3] || '').split(',').filter(Boolean);
const OUT = __dirname, AZU = process.env.AZU_OUT;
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
  if (AZU) { await p.locator('.azfab').first().screenshot({ path: AZU }); }
  await R(fs.readFileSync(path.join(__dirname, 'inject.js'), 'utf8') + ';""');
  const scenes = require('./scenes.js');
  let n = 0;
  for (const sc of scenes) {
    if (ONLY.length && !ONLY.some(o => sc.id.startsWith(o))) continue;
    for (const k of sc.looks || ['pl']) {
      await look(k);
      await R('(' + sc.fn.toString() + ')(window.WC2,"' + k + '");""');
      await p.waitForTimeout(sc.wait || 350); await R('WC2.rehide();""'); if (process.env.DBG) console.log(sc.id, k, await p.evaluate(() => [...document.querySelectorAll('.ph')].map(e => e.className + ' ' + e.offsetWidth + 'x' + e.offsetHeight).join(' / ')));
      const bx = await p.evaluate(() => { const r = document.querySelector('.ph').getBoundingClientRect(); return { x: r.left, y: r.top, width: r.width, height: r.height } });
      await p.screenshot({ clip: bx, path: path.join(OUT, sc.id + (sc.looks ? '_' + k : '') + '.jpg'), type: 'jpeg', quality: 86, timeout: 60000 });
      n++;
    }
    if (sc.editor) { /* Editor prints: the scene draws into the Editor column itself and names the box to print */ }
  }
  if (!ONLY.length || ONLY.includes('editor')) { // the Editor mockup (editor.html, a page of its own) -> editor.jpg here + the round's proof
    const e = await b.newPage({ viewport: { width: 1170, height: 900 }, deviceScaleFactor: 1.5 });
    await e.goto('file:///' + path.join(__dirname, 'editor.html').replace(/\\/g, '/')); await e.waitForTimeout(600);
    await e.screenshot({ path: path.join(OUT, 'editor.jpg'), type: 'jpeg', quality: 88, fullPage: true });
    if (process.env.EVIDENCE) fs.copyFileSync(path.join(OUT, 'editor.jpg'), path.join(process.env.EVIDENCE, 'editor.jpg'));
  }
  console.log((errs.length ? 'PAGE ERRORS ' + errs.slice(0, 3).join(' | ') : 'no page error') + ' · ' + n + ' prints');
  await b.close();
})().catch(e => { console.log('FAIL ' + e.stack); process.exit(1); });
