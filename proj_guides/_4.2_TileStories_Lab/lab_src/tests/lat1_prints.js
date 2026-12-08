// lat1_prints (Playwright + Edge, ~1 min): node tests/lat1_prints.js -> round L-AT1's four whole phone screens (main AR, card Half, the
// guide's options over the card, On tap) in Premium light and dark, design_review/l_at1/<name>_<mode>.png, to set beside design_review/u_at1/.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path');
const OUT = path.join(__dirname, '..', '..', 'design_review', 'l_at1'); fs.mkdirSync(OUT, { recursive: true });
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1600, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 120000 }); await p.waitForTimeout(800);
  const R = s => p.evaluate(x => LAB.run(x), s), W = ms => p.waitForTimeout(ms);
  const shot = async n => { await p.locator('.ph').first().screenshot({ path: path.join(OUT, n) }); };
  await R('LAB.rowDemo=false;D.card.hints.on=false;LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;P.profile.lang="en";P.profile.text="m";P.profile.motion="reduced";ui.device="phone_p";""');
  const base = 'if(G.on)stopTour();hideStopUi();if(typeof cwOff==="function")cwOff();closeOverlays();if(ui.tap)tapClose(true);LAB.ar.dev="tracking";camTurn(0,0,0);goScreen("main",{stop:"closed"});renderAll(false);""';
  for (const md of ['light', 'dark']) {
    await R(`P.profile.theme="premium";P.profile.mode="${md}";emit("profileChanged","theme");` + base); await W(1200); await shot(`1_main_${md}.png`);
    await R('pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);""'); await W(900); await shot(`2_half_${md}.png`);
    await R('startTour();""'); await W(2200); await p.locator('.gdock [data-dock="cycle"]').first().click({ force: true }); await W(1000); await shot(`3_options_${md}.png`);
    await R(base); await R('appTapDemo(0);""'); await W(1800); await shot(`4_ontap_${md}.png`);
  }
  console.log(errs.length ? 'FAIL errors ' + errs.slice(0, 3) : 'DONE no page error'); await b.close();
})().catch(e => { console.log('FAIL crash ' + e.message); process.exit(1); });
