// test12a (Playwright + the installed Edge, WebGL by SwiftShader, three.js 0.160.0 from jsdelivr): node tests/test12a.js -> PASS/FAIL
// per check. Merge round P5.1: 3D (media/model.js) and 360 (media/panorama.js) on the stage (media/stage.js), On tap's one row of buttons
// with 3D and 360 (world/on-tap.js, call 60 a), the Locate pin under a full-screen medium (card/peek.js, call 60 b). Real clicks, drags
// and the wheel wherever there is a screen; an Editor edit by its own control.
// [3d]     one configuration, three hosts: the card's 3D Model block (inline), its full screen (its ⤢) and the model standing on the wall at
//          the Ribeira Palace each draw the model (pixels on their canvas), the model parsed once; an edit of Starting angle on Places › 3.3.7 (the block's foldout)
//          (its own number field) reaches all three (their pixels change, the one state's yaw is the new value); a real drag on the wall's
//          model turns it, yaw only (the pitch stays 0, the wall does not pan), and the card shows the same yaw.
// [rise]   the showcase place's look (The lost building rises) plays its clip (the model's drawn pixels grow over the rise), a place whose
//          use picks Stands shows it at once (no clip), and the gate lowers it: Calm a fade, Reduce Motion the model at once.
// [360]    a real drag turns the panorama, inline (across: the yaw and the pixels change, the pitch holds) and full screen (both ways).
// [ontap]  On tap on the Ribeira Palace's place: 3D and 360 are round buttons in the one row with Story, Tour, Ask and Save; a real click
//          on each opens its full-screen host, the close goes back to the wall; App › 1.3 › On tap › 3D Off hides that button.
// [locate] the Locate pin shows on the card at Half and hides under every full-screen medium (Compare, the viewer, 3D, 360), back on
//          their close.
// MUTATE=1 (or a list: 3d, rise, 360, ontap, locate): the wall keeps its own start yaw; the rise ignores the gate; a drag never turns
//   the panorama; On tap without the 3D and 360 buttons; the pin shown over the full screen.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['3d', 'rise', '360', 'ontap', 'locate'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse), T0 = Date.now();
  const until = async (src, ms) => { const t0 = Date.now(); while (Date.now() - t0 < ms) { if (await R(src)) return true; await W(150); } return false; };
  if (MUT.includes('3d')) { await R('var _mw=modelWallOf;modelWallOf=function(id){var m=_mw(id);if(m)m.cfg=Object.assign({},m.cfg,{key:"wallcopy",start_yaw:0});return m};""'); console.log('MUTATION: the wall keeps its own copy of the configuration') }
  if (MUT.includes('rise')) { await R('effectGate=function(){return{form:"full",how:"play"}};""'); console.log('MUTATION: the rise ignores the gate') }
  if (MUT.includes('360')) { await R('panoView=function(st){return{yaw:st.yaw,pitch:st.pitch,fov:st.fov}};""'); console.log('MUTATION: a drag never turns the panorama') }
  if (MUT.includes('ontap')) { await R('TAP_MEDIA=TAP_MEDIA.filter(function(m){return m.a!=="model_screen"&&m.a!=="pano"});""'); console.log('MUTATION: On tap without 3D and 360') }
  if (MUT.includes('locate')) { await R('var _ms=document.createElement("style");_ms.textContent="#ph .ts-locate{display:flex!important}";document.head.appendChild(_ms);""'); console.log('MUTATION: the pin shown over the full screen') }
  await R('P.gdVisitor&&(P.gdVisitor.prefs.tips="off");if(typeof gdStop==="function")gdStop("test");D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;LAB.previewBar=false;D.guide.mascot=false;ui.device="phone_p";""');
  // a canvas's drawn pixels: their count (alpha over 0) and a hash of their colours
  const pix = sel => J(`(function(){var c=ph.querySelector(${JSON.stringify(sel)});if(!c||!c.width)return null;var d=c.getContext("2d").getImageData(0,0,c.width,c.height).data,n=0,h=0;for(var i=0;i<d.length;i+=16){if(d[i+3]>0)n++;h=(h*31+d[i]+d[i+1]*7+d[i+2]*13)%1000000007}return{n:n,h:h}})()`);
  // a part on top where the visitor taps it: scrolled into view, then the card wheeled until nothing (the Locate pin, a bar) covers its middle
  const box = async sel => { const l = p.locator('#ph ' + sel).first(); if (!(await l.count())) return null; await l.scrollIntoViewIfNeeded({ timeout: 4000 }).catch(() => {});
    for (let i = 0; i < 10; i++) { const bb = await l.boundingBox({ timeout: 4000 }).catch(() => null); if (!bb) return null;
      const top = await p.evaluate(([s, x, y]) => { const e = document.querySelector(s), t = document.elementFromPoint(x, y); return !!(e && t && e.contains(t)) }, ['#ph ' + sel, bb.x + bb.width / 2, bb.y + bb.height / 2]);
      if (top) return bb; const ph = await p.locator('#ph').boundingBox(); await p.mouse.move(ph.x + ph.width / 2, ph.y + ph.height * 0.45); await p.mouse.wheel(0, bb.y + bb.height / 2 > ph.y + ph.height * 0.5 ? 160 : -160); await W(300) }
    return l.boundingBox({ timeout: 4000 }).catch(() => null) };
  const drag = async (bb, dx, dy) => { const x = bb.x + bb.width / 2, y = bb.y + bb.height / 2; await p.mouse.move(x, y); await p.mouse.down(); await p.mouse.move(x + dx, y + dy, { steps: 10 }); await p.mouse.up(); await W(400) };
  const click = async sel => { const bb = await box(sel); if (!bb) return false; await p.mouse.click(bb.x + bb.width / 2, bb.y + bb.height / 2); return true };
  const wall = async () => { await R('if(ui.view!=="main")goScreen("main",{stop:"closed"});if(LAB.wall!=="lisbon")setWall("lisbon");sheetTo("closed");if(ui.tap)tapClose();ui.camZoom=1;ui.camX=0.5;ui.camY=0.5;renderPhone(false);""'); await W(600) };
  const card3d = async id => { await R(`goScreen("main",{stop:"full"});renderPhone(false);""`); await W(400); await R(`var e=scr.querySelector('[data-ref="b:${id}"]');if(e)e.scrollIntoView({block:"center"});""`); await W(300) };

  // ---------- [3d] one configuration, three hosts ----------
  await card3d('b_3d');
  const inOk = await until('!!scr.querySelector(\'[data-ref="b:b_3d"] [data-m3d].ts-model--ready\')', 30000);
  const i1 = await pix('[data-ref="b:b_3d"] [data-m3d] canvas');
  await click('[data-ref="b:b_3d"] [data-m3dfull]'); await W(400);
  const fuOk = await until('ui.view==="model"&&!!ph.querySelector(\'[data-m3d="full"].ts-model--ready\')', 20000); const f1 = await pix('[data-m3d="full"] canvas');
  await click('[data-mvclose]'); await W(300); await wall();
  const waOk = await until('!!ph.querySelector(\'[data-m3dwall="ribeira_palace"]\')&&(MODEL_RISE.ribeira_palace||{}).f===1', 20000); await W(300); const w1 = await pix('[data-m3dwall="ribeira_palace"]');
  ok('[3d] the card\'s block, its full screen and the wall each draw the one model (pixels on each canvas), parsed once', inOk && fuOk && waOk && i1 && i1.n > 50 && f1 && f1.n > 50 && w1 && w1.n > 50 && (await R('STAGE.parses')) === 1, { inOk, fuOk, waOk, i1, f1, w1, parses: await R('STAGE.parses') });
  // the Editor's own control: Places › 3.3.7 Card › the 3D Model block's foldout › 3D › Starting angle (its number field; P6.5 moved each
  // media block's media into its block's foldout, 3.3.4 lists them as links), a real fill and Enter
  await R('ui.tab="places";ui.level=1;ui.op={"n:3.3":true,"n:3.3.7":true,"mcard":true,"cb:b_3d":true,"pl:m3d":true};ui.op["poi:"+(ui.m.poi||"painting")]=true;ui.sel.cblock="b_3d";renderEditor();""'); await W(1200);
  const yawSel = await R('var i=D.poi.card.findIndex(function(b){return b.id==="b_3d"});\'input[type="number"][data-num="@D.poi.card.\'+i+\'.c.start_yaw"]\'');
  const fld = p.locator('#ed ' + yawSel).first(); let edited = false;
  if (await fld.count()) { await fld.scrollIntoViewIfNeeded().catch(() => {}); await fld.fill('210'); await fld.press('Enter'); await W(300); await fld.press('Tab').catch(() => {}); edited = true }
  await W(800); await wall(); await W(800); const w2 = await pix('[data-m3dwall="ribeira_palace"]');
  await card3d('b_3d'); await until('!!scr.querySelector(\'[data-ref="b:b_3d"] [data-m3d].ts-model--ready\')', 15000); await W(500); const i2 = await pix('[data-ref="b:b_3d"] [data-m3d] canvas');
  await click('[data-ref="b:b_3d"] [data-m3dfull]'); await until('!!ph.querySelector(\'[data-m3d="full"].ts-model--ready\')', 15000); await W(400); const f2 = await pix('[data-m3d="full"] canvas');
  const st2 = await J('[D.poi.card.filter(function(b){return b.id==="b_3d"})[0].c.start_yaw,MODEL_STATE.b_3d&&MODEL_STATE.b_3d.start,undoCan&&undoCan()]');
  await click('[data-mvclose]'); await W(300);
  ok('[3d] an edit of Starting angle on Places › 3.3.7, in the 3D Model block\'s foldout (its own field) reaches all three hosts (each one\'s pixels change; the one state\'s yaw is 210)', edited && st2[0] === 210 && st2[1] === 210 && w2 && i2 && f2 && w2.h !== w1.h && i2.h !== i1.h && f2.h !== f1.h, { edited, st2, w: [w1 && w1.h, w2 && w2.h], i: [i1 && i1.h, i2 && i2.h], f: [f1 && f1.h, f2 && f2.h] });
  await wall(); await W(1200); await R('window.__t12res=MODEL_RESUME;MODEL_RESUME=1e9;""');
  const cam0 = await J('[ui.camX,ui.camY]'), y0 = await J('[MODEL_STATE.b_3d.yaw,MODEL_STATE.b_3d.pitch]'), wb = await box('[data-m3dwall="ribeira_palace"]');
  if (wb) await drag(wb, 60, 40); await W(400);
  const y1 = await J('[MODEL_STATE.b_3d.yaw,MODEL_STATE.b_3d.pitch]'), cam1 = await J('[ui.camX,ui.camY]');
  /* P10.5 triage: the card's inline model resumes its auto-spin MODEL_RESUME (2 s) after the last touch (media/model.js, 12 deg/s), and
     the steps from the drag to the card's read take about 2-2.5 s on this page: the spin's pause is the test's for this check (time is
     the test's, 40-testing 4.2.4b 5), put back after it; the spin itself is not what this check is about */
  await card3d('b_3d'); const ycA = await R('JSON.stringify([MODEL_STATE.b_3d.yaw,Math.round(performance.now()-MODEL_STATE.b_3d.touched),MODEL_RESUME])').then(JSON.parse), yc = ycA[0];
  await wall(); await W(300); const w3 = await pix('[data-m3dwall="ribeira_palace"]');
  ok('[3d] a real drag on the wall\'s model turns it, yaw only (the pitch stays 0, the wall does not pan), and the card shows the same yaw', !!wb && y1[0] !== y0[0] && y1[1] === 0 && cam1[0] === cam0[0] && cam1[1] === cam0[1] && w3 && w3.h !== (w2 && w2.h) && yc === y1[0], { y0, y1, cam0, cam1, yc: ycA });
  await R('MODEL_RESUME=window.__t12res;""');

  // ---------- [rise] the showcase's clip, a place that stands, the gate ----------
  // P10.5 triage: the drawn pixels are sampled in the page, every frame of the replay (na the fewest drawn on any frame), not read by the
  // test's clock 250 ms after it: under the P10 wall the page's frames took about 220 ms each, so the clock's read landed at f 0.84-0.95
  // (the rise nearly done) and the check went red with the clip playing (the clock made deterministic, never loosened: item 117)
  const riseRun = async (setup) => { await R(setup + 'modelWallReplay();""'); await wall();
    await R(`window.__t12r=[];var __t12t=performance.now();modelWallReplay();(function lp(){var c=ph.querySelector('[data-m3dwall="ribeira_palace"]'),Q=MODEL_RISE.ribeira_palace;
      if(c&&c.width&&Q){var d=c.getContext("2d").getImageData(0,0,c.width,c.height).data,n=0;for(var i=0;i<d.length;i+=16)if(d[i+3]>0)n++;__t12r.push({n:n,r:{form:Q.form,how:Q.how,t0:Q.t0,d:Q.d,f:Q.f}})}
      if(performance.now()-__t12t<2300)requestAnimationFrame(lp)})();""`);
    await W(2450); const s = await J('__t12r'), pb = await pix('[data-m3dwall="ribeira_palace"]'), c = await J('MODEL_RISE.ribeira_palace||null');
    return { start: s.length ? s[0].r : null, end: c, na: s.length ? Math.min.apply(null, s.map(x => x.n)) : null, nb: pb && pb.n, frames: s.length, op: await R('(ph.querySelector(\'[data-m3dwall="ribeira_palace"]\')||{style:{}}).style.opacity') } };
  const U = 'var u=D.wall.pois.filter(function(q){return q.id==="ribeira_palace"})[0].world.onWall[0];';
  const r1 = await riseRun(U + 'u.look="m3_rise";P.profile.motion="phone";LAB.phone.reduce=false;D.app.theme.motion=scopeFull("D.app.theme.motion","follow");');
  const r2 = await riseRun(U + 'u.look="m3_stand";');
  ok('[rise] the showcase place (The lost building rises) plays its clip: the model\'s drawn pixels grow over the rise; a use that picks Stands shows it at once', r1.start && r1.start.how === 'rise' && r1.start.form === 'full' && r1.na < r1.nb * 0.8 && r2.start && r2.start.how === 'none' && r2.na >= r2.nb * 0.95, { r1, r2 });
  const r3 = await riseRun(U + 'u.look="m3_rise";D.app.theme.motion=scopeFull("D.app.theme.motion","calm");');
  const r4 = await riseRun(U + 'u.look="m3_rise";D.app.theme.motion=scopeFull("D.app.theme.motion","follow");P.profile.motion="reduced";');
  await R(U + 'u.look="m3_rise";P.profile.motion="phone";D.app.theme.motion=scopeFull("D.app.theme.motion","follow");""');
  ok('[rise] the gate lowers it: Calm a fade (no clip), Reduce Motion the model at once (its still)', r3.start && r3.start.form === 'calm' && r3.start.how === 'fade' && r4.start && r4.start.form === 'still' && r4.start.how === 'none' && r4.na >= r4.nb * 0.95, { r3, r4 });

  // ---------- [360] a real drag turns it, inline and full screen ----------
  await card3d('b_360'); const pOk = await until('!!scr.querySelector(\'[data-ref="b:b_360"] [data-pano].ts-pano--ready\')', 30000);
  const q0 = await J('[PANO_STATE.b_360.yaw,PANO_STATE.b_360.pitch]'), pa = await pix('[data-ref="b:b_360"] [data-pano] canvas'), pbx = await box('[data-ref="b:b_360"] [data-pano]');
  if (pbx) await drag(pbx, -120, 0); const q1 = await J('[PANO_STATE.b_360.yaw,PANO_STATE.b_360.pitch]'), pb = await pix('[data-ref="b:b_360"] [data-pano] canvas');
  await click('[data-ref="b:b_360"] [data-panofull]'); const pfOk = await until('ui.view==="pano"&&!!ph.querySelector(\'[data-pano="full"].ts-pano--ready\')', 15000);
  const fb = await box('[data-pano="full"]'); if (fb) await drag(fb, 100, 80); const q2 = await J('[PANO_STATE.b_360.yaw,PANO_STATE.b_360.pitch]');
  await click('[data-mvclose]'); await W(300);
  ok('[360] a real drag turns the panorama: inline across (the yaw and the pixels change, the pitch holds), full screen both ways', pOk && pfOk && q1[0] !== q0[0] && q1[1] === q0[1] && pa && pb && pa.h !== pb.h && q2[0] !== q1[0] && q2[1] !== q1[1], { pOk, pfOk, q0, q1, q2 });

  // ---------- [ontap] the 3D and 360 buttons ----------
  const tapRib = async () => { await wall(); await R('tapOpen("ribeira_palace");""'); await W(700) };
  await tapRib();
  const acts = await J('[].map.call(ph.querySelectorAll(".tapc [data-tapact]:not(.tap-tag)"),function(b){return[b.dataset.tapact,b.classList.contains("ts-ibtn"),b.parentElement===ph.querySelector(".tapc button[data-tapact=\\"card\\"]").parentElement]})');
  ok('[ontap] On tap on the Ribeira Palace: 3D and 360 are round buttons in the one row with Story, Tour, Ask and Save', ['model_screen', 'pano', 'card', 'tour', 'ask', 'save'].every(k => acts.some(a => a[0] === k && a[1] && a[2])), acts);
  /* the row scrolls sideways past 6 buttons (call 60 a's 8 in one row): the visitor swipes it to the button, then taps */
  const inRow = a => R(`var b=ph.querySelector('.tapc button[data-tapact="${a}"]');if(b)b.scrollIntoView({block:"nearest",inline:"nearest"});""`);
  await inRow('model_screen'); await W(300); await click('.tapc [data-tapact="model_screen"]'); const o1 = await until('ui.view==="model"&&!!ph.querySelector(\'[data-m3d="full"].ts-model--ready\')', 15000); const o1b = await J('[ui.model&&ui.model.from,ui.model&&ui.model.key]');
  await click('[data-mvclose]'); await W(400); const o2 = await J('[ui.view,ui.stop]');
  await tapRib(); await inRow('pano'); await W(300); await click('.tapc [data-tapact="pano"]'); const o3 = await until('ui.view==="pano"&&!!ph.querySelector(\'[data-pano="full"].ts-pano--ready\')', 15000);
  await click('[data-mvclose]'); await W(400); const o4 = await J('[ui.view,ui.stop]');
  await R('D.app.onTap.model_screen="off";""'); await tapRib(); const o5 = await J('[].map.call(ph.querySelectorAll(".tapc [data-tapact]"),function(b){return b.dataset.tapact})'); await R('D.app.onTap.model_screen="auto";tapClose();""');
  ok('[ontap] a real click on 3D and on 360 opens its full-screen host (the place\'s block by its key), the close goes back to the wall; 3D Off hides that button', o1 && o1b[0] === 'tap' && o1b[1] === 'b_3d' && o2[0] === 'main' && o2[1] === 'closed' && o3 && o4[0] === 'main' && o5.indexOf('model_screen') < 0 && o5.indexOf('pano') >= 0, { o1, o1b, o2, o3, o4, o5 });

  // ---------- [locate] the pin under a full-screen medium ----------
  const pinShown = () => R('(function(){var l=ph.querySelector(".ts-locate");if(!l)return false;var r=l.getBoundingClientRect();return getComputedStyle(l).display!=="none"&&r.width>0})()');
  const rows = [];
  for (const [nm, open, back] of [['compare', 'compareOpen("painting","card")', '[data-mvclose]'], ['viewer', 'galleryOpen("painting",0,"card")', '[data-vback]'], ['model', 'modelOpen("painting","card")', '[data-mvclose]'], ['pano', 'panoOpen("painting","card")', '[data-mvclose]']]) {
    await R('goScreen("main",{stop:"half"});renderPhone(false);""'); await W(500); const before = await pinShown();
    await R(open + ';""'); await W(600); const during = await pinShown(); await click(back); await W(600); const after = await J('[ui.view,ui.stop]'); const again = await pinShown();
    rows.push({ nm, before, during, after, again });
  }
  ok('[locate] the Locate pin shows at Half and hides under every full-screen medium (Compare, the viewer, 3D, 360), back on their close', rows.every(r => r.before && !r.during && r.after[0] === 'main' && r.again), rows);

  ok('No page error', errs.length === 0, errs.slice(0, 5));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? `FAILED ${fails}` : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.error(e); process.exit(2); });
