const { chromium, labUrl } = require('C:/Users/franc/Desktop/TileStories/proj_guides/_4.2_TileStories_Lab/lab_src/tests/pw');
const path = require('path');
const OUT = 'C:/Users/franc/Desktop/TileStories/TestEvidence/rounds/U-LAB-CATCHUP/raw';
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1600, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 120000 }); await p.waitForTimeout(800);
  const R = s => p.evaluate(x => LAB.run(x), s);
  await R('LAB.rowDemo=false;D.card.hints.on=false;LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;""');
  for (const st of ['premium', 'playful']) for (const md of ['light', 'dark']) {
    await R(`P.profile.theme="${st}";P.profile.mode="${md}";emit("profileChanged","theme");if(G.on)stopTour();goScreen("main",{stop:"half"});renderAll(false);""`);
    await p.waitForTimeout(1800);
    await p.locator('.ph').first().screenshot({ path: `${OUT}/${st}_${md}.png` });
  }
  console.log('errs', errs.slice(0, 3)); await b.close();
})().catch(e => { console.log('crash ' + e.message); process.exit(1) });
