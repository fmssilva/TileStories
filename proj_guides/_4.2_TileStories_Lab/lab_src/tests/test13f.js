// test13f (about 2.5 min, Edge over the local server): node tests/test13f.js -> PASS/FAIL per check. Round P10.5 (calls 118 b and e, 132;
// study _4.5 C5, G1, G7, §5.1, §5.3, Q6 a, Q11 a; _4.5.1 §6's P10.5 row): the wall's sections, the hunt, the album by looking, Experiences
// › 6.0 and 6.2, and the two P10.4 marks, by real clicks, drags and taps on the Lab page.
// [scene]    the console's wt_hunt passes (Play on the welcome, a crop then a riddle, the ring held, a tap, the ladder, a set's story, the
//            strip's chapters);
// [editor]   Places › 3.1 The wall's sections: Cut into 5 sections (a real click) cuts five bands, Undo puts the four back; 3.2 Zones a list
//            node of 14 zones, a zone's line opened (a real click) becomes the current one and the phone's wall draws the sections;
//            Experiences › 6.0's Games (three passive rows); 6.2 the automatic hunt (8 finds, each in place), its Try (a real click) plays it;
// [ways]     Explore's Games row and the ✦ menu's Find it on the wall start the hunt;
// [hold]     a real drag puts the stone cross in the ring: found after 1.2 s still, its glint and its detail stamp;
// [tap]      a real click on the boatman finds it; a click on the wall elsewhere costs nothing; open order: another find tapped counts;
// [ladder]   A hint (real clicks) climbs to I'll show you: Azu beside the find, no stamp; held in the ring after that, found by looking;
// [pause]    Ask about the view open: the hunt's clock stands still;
// [looks]    Reduce Motion: the ring does not pulse; text L: the crop is taller;
// [still]    no camera (the preview bar's Camera): the photo and the finds as tiles to tick; a real click on the carriage on the photo finds it;
// [album]    a place's stamp when its card opens, a detail's only by looking; Expert's You says Places seen n of 13;
// [marks]    the welcome: the palace's name label keeps off Azu at home; the three smaller doors are buttons (tonal), no dots.
// MUTATE=1 (or a list: cut, hold, tap, stamp, ladder, still, marks, chapters): the cut does nothing; the hold never settles; a tap never
//   finds; no detail stamp; A hint does nothing; the rest view keeps the ring; Azu no obstacle for the labels; the strip has no chapters.
//   Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['cut', 'hold', 'tap', 'stamp', 'ladder', 'still', 'marks', 'chapters'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  const until = async (cond, ms) => { const t0 = Date.now(); while (Date.now() - t0 < (ms || 30000)) { if (await R('!!(' + cond + ')')) return true; await W(120); } return false; };
  const mutate = async () => {
    if (MUT.includes('cut')) await R('zonesCutWall=function(){};""');
    if (MUT.includes('hold')) await R('huntSettled=function(){return false};""');
    if (MUT.includes('tap')) await R('huntTap=function(){return false};""');
    if (MUT.includes('stamp')) await R('albumLook=function(){return false};""');
    if (MUT.includes('ladder')) await R('huntHint=function(){};""');
    if (MUT.includes('still')) await R('huntStill=function(){return false};""');
    if (MUT.includes('marks')) await R('wlAzuBoxes=function(){return[]};""');
    if (MUT.includes('chapters')) await R('wstChapters=function(){return[]};""'); };
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t13f")}P.guide.mute=true;P.introSeen=true;setWall("lisbon");P.profile.length="classic";emit("profileChanged","length");goScreen("main",{stop:"closed"});renderPhone(false);""'); await mutate();
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const box = async sel => J(`(function(){var e=document.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"nearest"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`);
  const clickDoc = async sel => { const c = await box(sel); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  const tap = async sel => { const c = await J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"nearest"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  // a zone's middle on the page (the phone's px to the page's)
  const zonePt = async zid => J(`(function(){var m=zoneMid(zoneById("${zid}")),s=worldToScreen(m.x,m.y),pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth;return[pr.left+s.x*q,pr.top+s.y*q,s.x,s.y]})()`);
  const ringPt = async () => J('(function(){var c=gdFindC(),pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth;return[pr.left+c.x*q,pr.top+c.y*q]})()');
  // real drags on the wall (the wall follows the finger), from the ring's middle, at most 140 px a stroke (a finger stays on the phone),
  // until the zone's middle is in the middle of the ring
  const aim = async zid => { for (let k = 0; k < 12; k++) { const z = await zonePt(zid), c = await ringPt(), dx = Math.max(-140, Math.min(140, c[0] - z[0])), dy = Math.max(-140, Math.min(140, c[1] - z[1]));
    if (Math.hypot(c[0] - z[0], c[1] - z[1]) < 6) return; await p.mouse.move(c[0], c[1]); await p.mouse.down(); for (let i = 1; i <= 8; i++) await p.mouse.move(c[0] + dx * i / 8, c[1] + dy * i / 8); await p.mouse.up(); await W(60); } };
  const fresh = (aud, style) => R(`if(ui.hunt)huntEnd("t13f",true);rtEndRoute("t13f");if(G.on)stopTour();wlClose("t13f");setOverlay("ask",false);P.found=[];P.profile.audience="${aud || 'fun'}";emit("profileChanged","audience");setProfile("theme","${style || 'playful'}");setProfile("text","m");twMotion("");LAB.noCamera=false;ui.camZoom=1.1;goScreen("main",{stop:"closed"});renderPhone(false);rfsStand("ribeira_palace");""`);
  // ---------- [scene] ----------
  const scn = await Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="wt_hunt"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 90000))]);
  ok('[scene] the console\'s wt_hunt passes: ' + (scn && scn.note), scn && scn.ok === true, scn);

  // ---------- [editor] ----------
  await fresh(); await R('ui.tab="places";ui.level=1;ui.op={"n:3.1":true,"wall:lisbon":true,"wall:sections":true};D.wall.sectionsN=5;renderEditor();""'); await W(300);
  const c5 = await clickDoc('#ed [data-zcut]'); await W(400); const n5 = await J('wallSections().map(function(s){return Math.round(s.x1)})');
  await R('D.wall.sectionsN=5;""'); await clickDoc('#ed [data-zcut]'); await W(200); await p.keyboard.press('Control+z'); await W(400);
  const un = await J('wallSections().length');
  ok('[editor] 3.1 The wall\'s sections: Cut into 5 sections (a real click) cuts five equal bands; Undo puts the four back', c5 && n5.join() === '128,256,384,512,640' && un === 4, { c5, n5, un });
  await R('ui.op={"n:3.2":true};renderEditor();""'); await W(300);
  const z0 = await J('[ed.querySelectorAll(\'[data-node="3.2"] details[data-fo^="zone:"]\').length]');
  const zo = await clickDoc('#ed details[data-fo="zone:zf_carriage"] > summary'); await W(700);
  const z1 = await J('[ui.zone,ui.zonesOnWall,!!ed.querySelector(\'details[data-fo="zone:zf_carriage"][data-cur] .row\'),(ed.querySelector(\'details[data-fo="zone:zf_carriage"]\')||{}).textContent.indexOf("The find tag")>=0]');
  ok('[editor] 3.2 Zones: a list node of 14 zones; the carriage\'s line opened (a real click) is the current zone, its rows in place (its find tag), the wall draws the sections', z0[0] === 14 && zo && z1[0] === 'zf_carriage' && z1[1] && z1[2] && z1[3], { z0, z1 });
  await R('ui.tab="exp";ui.op={"n:6.0":true,"exp:gamerules":true,"n:6.2":true,"game:hunt":true};renderEditor();""'); await W(300);
  const e6 = await J('[(ed.querySelector(\'[data-fo="exp:gamerules"]\')||{}).textContent||"",ed.querySelectorAll(\'[data-fo="exp:gamerules"] .row\').length,(ed.querySelector(\'[data-fo="game:hunt"] > summary\')||{}).textContent||"",ed.querySelectorAll(\'[data-fo^="hf:"]\').length]');
  const tr = await clickDoc('#ed [data-hunttry]'); const tryOn = await until('!!ui.hunt&&!!ph.querySelector(".hunt-card")', 3000);
  ok('[editor] 6.0 Games: found by (1.2 s, a tap), the hints\' pace, the reward, passive; 6.2: the automatic hunt (8 finds, each in place); Try (a real click) plays it',
    /1\.2 s/.test(e6[0]) && /pace/.test(e6[0]) && /stamp/.test(e6[0]) && e6[1] >= 3 && /Automatic · from the finds · 8 finds/.test(e6[2]) && e6[3] === 8 && tr && tryOn, { e6, tr, tryOn });

  // ---------- [ways] ----------
  await fresh(); await R('goScreen("explore",{stop:"closed"});renderPhone(false);""'); await W(300);
  const xr = await tap('.xp [data-xphunt]'); const xOn = await until('!!ui.hunt&&ui.view==="main"', 3000);
  await fresh(); await tap('.gbtn'); await W(400); const gm = await J('!!ph.querySelector(\'[data-gbgo="hunt"]\')'); await tap('[data-gbgo="hunt"]'); const gOn = await until('!!ui.hunt', 3000);
  ok('[ways] Explore\'s Games row and the ✦ menu\'s Find it on the wall start the hunt (real clicks)', xr && xOn && gm && gOn, { xr, xOn, gm, gOn });

  // ---------- [hold] ----------
  await fresh(); await R('huntStart("t13f");""'); await W(500);
  await aim('zf_cross'); const t0 = Date.now(); const held = await until('!!(ui.hunt&&ui.hunt.found.cross)', 5000); const hs = (Date.now() - t0) / 1000;
  const hd = await J('[albumFound("zone:zf_cross"),!!ph.querySelector(".gdfound"),ui.hunt&&ui.hunt.found.cross]');
  ok('[hold] a real drag puts the stone cross in the ring: found after 1.2 s still (' + hs.toFixed(1) + ' s), its glint and its detail stamp', held && hs >= 1.1 && hd[0] && hd[1] && hd[2] === 'zf_cross', { held, hs, hd });

  // ---------- [tap] ----------
  await until('ui.hunt&&huntCur().id==="boatman"&&ui.hunt.state==="seek"', 12000);
  await aim('zf_boatman'); await W(300); const miss = await ringPt(); await p.mouse.click(miss[0] - 120, miss[1] - 160); await W(300);
  const m1 = await J('[!!ui.hunt.found.boatman,Object.keys(ui.hunt.found).length]');
  const bt = await zonePt('zf_boatman'); await p.mouse.click(bt[0], bt[1]); const tg = await until('!!ui.hunt.found.boatman', 2000);
  const pr = await zonePt('zf_procession'); const vis = pr[2] > 0 && pr[2] < 390 && pr[3] > 120 && pr[3] < 640; if (vis) await p.mouse.click(pr[0], pr[1]); await W(300);
  const op = await J('[albumFound("zone:zf_boatman"),!!ui.hunt.found.procession]');
  ok('[tap] a click on the wall elsewhere costs nothing; a real click on the boatman finds it (its stamp); open order: another find clicked counts too', !m1[0] && m1[1] === 1 && tg && op[0] && (!vis || op[1]), { m1, tg, op, vis });

  // ---------- [ladder] ----------
  await fresh(); await R('huntStart("t13f");huntShowFind(2);""'); await W(400);
  const rungs = []; for (let i = 0; i < 5 && (await R('ui.hunt.rung')) !== 'show'; i++) { await tap('.hunt-card [data-hunt="hint"]'); await W(500); rungs.push(await R('ui.hunt.rung')); }
  const ld = await J('[ui.hunt.shown,!!ph.querySelector(".azwalker.az-wall"),!!ph.querySelector(".gdfound"),albumFound("zone:zf_procession")]');
  await aim('zf_procession'); const lf = await until('!!ui.hunt.found.procession', 5000); const ls = await J('albumFound("zone:zf_procession")');
  ok('[ladder] A hint (real clicks) climbs ' + rungs.join(', ') + ': I\'ll show you brings Azu beside the find, its glint, no stamp; held in the ring after, found by looking (its stamp)',
    rungs[rungs.length - 1] === 'show' && rungs[0] === 'remind' && ld[0] && ld[1] && ld[2] && !ld[3] && lf && ls, { rungs, ld, lf, ls });

  // ---------- [pause] ----------
  await fresh(); await R('huntStart("t13f");""'); await W(600); const k0 = await R('ui.hunt.clock'); await R('setOverlay("ask",true);renderPhone(true);""'); await W(1500); const k1 = await R('ui.hunt.clock');
  await R('setOverlay("ask",false);renderPhone(true);""'); await W(1000); const k2 = await R('ui.hunt.clock');
  ok('[pause] Ask about the view open: the hunt\'s clock stands still, and goes on when it closes', Math.abs(k1 - k0) < 200 && k2 - k1 > 500, { k0, k1, k2 });

  // ---------- [looks] ----------
  await fresh(); await R('twMotion("reduced");huntStart("t13f");""'); await W(500); const rm = await J('[(ph.querySelector(".gdseek")||{}).className,getComputedStyle(ph.querySelector(".gdseek i")).animationName]');
  await fresh(); await R('huntStart("t13f");""'); await W(400); const hm = await J('ph.querySelector(".hunt-crop").getBoundingClientRect().height');
  await R('huntEnd("t13f",true);setProfile("text","l");renderAll(true);huntStart("t13f");""'); await W(400); const hl = await J('ph.querySelector(".hunt-crop").getBoundingClientRect().height');
  ok('[looks] Reduce Motion: the ring does not pulse; text L: the crop is taller (' + Math.round(hm) + ' -> ' + Math.round(hl) + ' px)', /still/.test(rm[0]) && rm[1] === 'none' && hl > hm * 1.3, { rm, hm, hl });

  // ---------- [still] ----------
  await fresh(); await R('LAB.previewBar=true;renderAll(true);""'); await W(200); await clickDoc('#ptool [data-pt="camera"]'); await W(500);
  await R('goScreen("main",{stop:"closed"});renderPhone(false);huntStart("t13f");""'); await W(600);
  const sf = await J('[huntStill(),ph.querySelectorAll(".hunt-card .hunt-tile").length,!!ph.querySelector(".gdseek"),wallPictureOn()]');
  await aim('zf_carriage'); await W(400);
  const cg = await zonePt('zf_carriage'); await p.mouse.click(cg[0], cg[1]); const sg = await until('!!(ui.hunt&&ui.hunt.found.carriage)', 2000);
  const sh = await J('[albumFound("zone:zf_carriage"),ui.hunt&&ui.hunt.found.carriage]');
  await clickDoc('#ptool [data-pt="camera"]'); await W(300);
  ok('[still] no camera: the photo and the 8 finds as tiles to tick, no ring; a real click on the carriage on the photo finds it (its stamp)', sf[0] && sf[1] === 8 && !sf[2] && sf[3] && sg && sh[0], { sf, sg, sh });

  // ---------- [album] ----------
  await fresh(); await R('albumFind("castle_hill");huntStart("t13f");huntShowFind(3);for(var i=0;i<6;i++)huntHint();""'); await W(800);
  const al = await J('[P.found.filter(function(x){return!/^(route|badge):/.test(x)}),albumFound("zone:zf_dome")]');
  await R('huntEnd("t13f",true);P.profile.audience="expert";emit("profileChanged","audience");goScreen("you");renderPhone(false);""'); await W(400);
  const you = await J('(ph.querySelector(".you-stats")||{}).textContent||""');
  ok('[album] a place\'s stamp when its card opens (the castle, and the medal it completes: Royal Power, call 145 b); I\'ll show you gives no detail stamp; Expert\'s You says Places seen 1 of 13', al[0].join() === 'castle_hill,medal:royal' && !al[1] && /Places seen/.test(you) && /13/.test(you), { al, you });

  // ---------- [marks] ----------
  await fresh('expert', 'premium'); await R('wlPlay("t13f");wlDoorsShow();""'); await until('ui.wl.phase==="doors"', 6000); await W(1500);
  const mk = await J('(function(){var lb=(WORLD.placed||[]).filter(function(q){return q.id==="ribeira_palace"})[0],a=phRect(ph.querySelector(".azfab.onwall")),qs=[].map.call(ph.querySelectorAll(".wl-doors .ts-message__quiet .ts-btn"),function(b){return b.className}),dots=[].filter.call(ph.querySelectorAll(".wl-doors .ts-message__dot"),function(d){return getComputedStyle(d).display!=="none"}).length;' +
    'var over=lb&&!lb.hidden?Math.max(0,Math.min(lb.x+lb.w,a.l+a.w)-Math.max(lb.x,a.l))*Math.max(0,Math.min(lb.y+lb.h,a.t+a.h)-Math.max(lb.y,a.t)):-1;return{over:over,label:lb&&[Math.round(lb.x),Math.round(lb.y)],qs:qs,dots:dots}})()');
  await R('wlClose("t13f");""');
  ok('[marks] the welcome: the palace\'s name label keeps off Azu at home (no overlap); the three smaller doors are one quiet row of words (round L3e: text buttons), no dots', mk.over === 0 && mk.qs.length === 3 && mk.qs.every(c => /ts-btn--text/.test(c)) && mk.dots === 0, mk);

  // ---------- [chapters] ----------
  await fresh(); await R('rtStart("wall_tour",{why:"t13f"});""'); await until('ui.route&&ui.route.phase==="stop"', 6000); await R('ui.wstOpen=true;WST.html="";wstPaint();""'); await W(300);
  const ch = await J('[ph.querySelectorAll(".wstrip .ws-sec").length,ph.querySelectorAll(".wstrip .ws-chn").length,(ph.querySelector(".wstrip .ws-chname")||{}).textContent||""]');
  await R('ui.wstOpen=false;WST.html="";wstPaint();""'); await W(200); const cf = await J('ph.querySelectorAll(".wstrip .ws-cut").length'); await R('rtEndRoute("t13f");""');
  ok('[chapters] the strip\'s chapters are the sections: open, 3 edges, 4 numbers and You\'s section named (' + ch[2] + '); folded, 3 cuts', ch[0] === 3 && ch[1] === 4 && /^3\. /.test(ch[2]) && cf === 3, { ch, cf });

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  } finally { await b.close(); }
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
