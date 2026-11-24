// v8j checks (Playwright + the installed Edge): node test8j.js -> PASS/FAIL per check
const { chromium, labUrl } = require('./pw');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 20000 }); await p.waitForTimeout(400);
  const R = src => p.evaluate(s => LAB.run(s), src);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  // round 22 (22.5): the left bar is the default Focus; the spotlight (Dim the rest) is an option: these checks set it
  await R('D.card.hints.on=false;LAB.previewBar=false;P.profile.lang="en";P.guide.mute=true;D.guide.intro="off";D.guide.cue="spotlight";renderAll(false)');
  // helpers in the page: the spotlight's box, the picture's seen box, the view box's centre (as fractions of the picture)
  await R(`window.T8={rel:function(r){var p=ph.getBoundingClientRect();return[r.left-p.left,r.top-p.top,r.width,r.height].map(Math.round)},
    spot:function(){var s=ph.querySelector(".gspot.on"),d=G.fc&&G.fc.cue>=0?4:6;if(!s)return null;var r=T8.rel(s.getBoundingClientRect());return[r[0]+d,r[1]+d,r[2]-2*d,r[3]-2*d]},
    vb:function(){var i=T8.img(),m=(i.style.objectViewBox.match(/[\\d.]+/g)||[]).map(Number),nw=i.naturalWidth,nh=i.naturalHeight;return[m[3]/nw,m[0]/nh,(nw-m[1]-m[3])/nw,(nh-m[0]-m[2])/nh]},
    img:function(){return stepImg(stepEl(D.tour.guideSteps[G.i]))},
    vbc:function(){var i=T8.img(),m=(i.style.objectViewBox.match(/[\\d.]+/g)||[]).map(Number);if(m.length<4)return null;var nw=i.naturalWidth,nh=i.naturalHeight;return[(m[3]+(nw-m[1]-m[3])/2)/nw,(m[0]+(nh-m[0]-m[2])/2)/nh].map(function(v){return Math.round(v*100)/100})}}`);
  const go = async (extra) => { await R(`if(G.on)stopTour();${extra || ''};D.guide.voice.speed=0.7;startTour();G.i=3;runStep()`); await p.waitForTimeout(900); };
  const reach = async (w) => { await p.waitForFunction(w => { const ix = LAB.run('cueIndex(D.tour.guideSteps[3].cues[' + w + '])'); return LAB.run('G.hl.k') >= ix; }, w, { timeout: 15000 }); await p.waitForTimeout(1700); };
  // 1. before a spot: the spotlight rings the block, the rest dimmed
  await go();
  let s = await R('[T8.spot(),T8.rel(visRect(stepEl(D.tour.guideSteps[G.i]))),getComputedStyle(ph.querySelector(".gspot")).boxShadow,Math.max(ph.offsetWidth,ph.offsetHeight),D.guide.scrim]');
  // the dim is the spotlight's last shadow (merge P3.1 / P3.4: on the tokens, 100vmax of --ts-video-letterbox mixed at the scrim, no
  // fixed 2400 px): its spread covers the whole phone and its alpha is the authored scrim (How dark, 0.4)
  const dim = (() => { const m = /(rgba?\([^)]*\)|color\([^)]*\))\s+0px\s+0px\s+0px\s+([\d.]+)px\s*$/.exec(s[2] || ''); if (!m) return null; const n = m[1].match(/[\d.]+/g).map(Number); return { alpha: n.length >= 4 ? n[n.length - 1] : 1, spread: +m[2] } })();
  ok('Spotlight: on the block being told, the rest of the card dimmed', s[0] && s[0].every((v, i) => Math.abs(v - s[1][i]) <= 2) && !!dim && dim.spread >= s[3] && Math.abs(dim.alpha - s[4]) <= 0.01, [s[0], s[1], dim, s[2]]);
  // 2. at "palace", then "tower": the picture zooms to each spot, the spotlight rings the picture, Azu points
  await reach(0);
  s = await R('[T8.vbc(),T8.spot(),T8.rel(visRect(T8.img())),T8.img().classList.contains("gzimg")]');
  ok('"palace": the picture zooms to the palace (the view centred on it)', s[0] && Math.abs(s[0][0] - 0.6) < 0.12 && Math.abs(s[0][1] - 0.52) < 0.12 && s[3], s[0]);
  ok('...and the spotlight rings the picture', s[1] && s[1].every((v, i) => Math.abs(v - s[2][i]) <= 3), s.slice(1, 3));
  // (round 11 review) the 3D model (the default) points with its own animation: no drawn arm beside it; the drawn tile keeps its arm
  const model = await R('var m=ph.querySelector(".mascot");[mascotIsModel(),!m.querySelector(".marm"),m.classList.contains("pointing")]');
  ok('The 3D model points with no drawn arm beside it (the old arm stood beside the model)', model.every(Boolean), model);
  await R('D.guide.azuStyle=scopeFull("D.guide.azuStyle","tile")'); for (let t = 0; t < 40 && !(await R('!!ph.querySelector(".mascot .marm.on")')); t++) await p.waitForTimeout(100);
  const arm = await R('var m=ph.querySelector(".mascot"),a=m.querySelector(".marm.on"),sp=T8.spot();if(!a)null;else{var ar=a.getBoundingClientRect(),mr=m.getBoundingClientRect(),pr=ph.getBoundingClientRect(),tx=pr.left+sp[0]+sp[2]/2,ty=pr.top+sp[1]+sp[3]/2,hx=ar.left,hy=ar.top+ar.height/2,mx=mr.left+mr.width/2,my=mr.top+mr.height/2;[Math.hypot(tx-hx,ty-hy),Math.hypot(tx-mx,ty-my)].map(Math.round)}');
  ok('Azu points (the drawn tile): its hand is nearer the spot than Azu is', arm && arm[0] < arm[1], arm);
  await R('D.guide.azuStyle=scopeFull("D.guide.azuStyle","glb")');
  await reach(1);
  s = await R('[T8.vbc(),T8.vb(),D.tour.guideSteps[3].cues[1].region]');
  ok('"tower": the view moves left, to the whole corner tower', s[0][0] < 0.5 && s[1][0] <= s[2][0] + 0.01 && s[1][0] + s[1][2] >= s[2][0] + s[2][2] - 0.01 && s[1][1] <= s[2][1] + 0.01 && s[1][1] + s[1][3] >= s[2][1] + s[2][3] - 0.01, s);
  // 3. Light the spot: the picture stays; the spotlight closes on the spot inside it
  await go('D.guide.zoom="spot"'); await reach(2);
  s = await R('[T8.vbc(),T8.spot(),T8.rel(visRect(T8.img()))]');
  ok('Light the spot: no zoom; the spotlight closes on the fountain, inside the picture', (!s[0] || (s[0][0] === 0.5 && s[0][1] === 0.5)) && s[1][0] >= s[2][0] && s[1][0] + s[1][2] <= s[2][0] + s[2][2] + 1 && s[1][2] * s[1][3] < 0.5 * s[2][2] * s[2][3], s);
  // 4. Soft ring and None
  await go('D.guide.zoom="zoom";D.guide.cue="ring"');
  ok('Soft ring: the ring without the dimming', await R('var g=ph.querySelector(".gspot.on");!!g&&!/2400px/.test(getComputedStyle(g).boxShadow)'));
  // round 22: Off marks nothing (no spotlight, no bar, the step's own outline hidden too); The left bar: the bar, no spotlight
  await go('D.guide.cue="none"');
  ok('Off: nothing marks the block (no spotlight, no bar, no outline)', await R('!ph.querySelector(".gspot.on")&&!ph.querySelector(".gtold.on")&&ph.classList.contains("gspotting")'));
  await go('D.guide.cue="bar"');
  ok('The left bar (round 22, the default): the bar beside the block, no spotlight', await R('!ph.querySelector(".gspot.on")&&!!ph.querySelector(".gtold.on")'));
  // 5. Reduce Motion: a crossfade, not a glide
  await go('D.guide.cue="spotlight";P.profile.motion="reduced"'); await reach(0);
  ok('Reduce Motion: the picture crossfades to the spot (no glide)', await R('var t=T8.img().style.transition;/opacity/.test(t)&&!/object-view-box/.test(t)'));
  await R('P.profile.motion="phone"');
  // 6. the visitor takes over (pause): the light and the arm step back
  await go(); await R('pauseTour()'); await p.waitForTimeout(200);
  ok('Paused: no spotlight, Azu lowers its arm', await R('!ph.querySelector(".gspot.on")&&!ph.querySelector(".marm.on")'));
  await R('resumeTour()');
  // 7. during a scroll, the light stays on its block, frame by frame
  await R('if(G.on)stopTour();startTour();G.i=4;runStep()'); await p.waitForTimeout(1500);
  await R('scr.scrollTop+=90'); await p.waitForTimeout(60);
  s = await R('[T8.spot(),T8.rel(visRect(stepEl(D.tour.guideSteps[G.i])))]');
  ok('A scroll: the spotlight stays on its block (no lag; 4 px inside the scroller edge)', s[0] && s[0].every((v, i) => Math.abs(v - s[1][i]) <= 4), s);
  // 8. the tour stops: the picture is itself again
  await go(); await reach(0); await R('stopTour()'); await p.waitForTimeout(100);
  ok('Stop: no light, the picture back (no zoom, its scroll effect back)', await R('!ph.querySelector(".gspot")&&!scr.querySelector("img.gzimg")&&!scr.querySelector("img[data-gz]")'));
  // 9. the Editor: Focus after Captions; the Guide script's spots, drawn with the mouse
  // round 19 (21.10): the Editor says "the mascot": Azu points is The mascot points
  ok('Editor: Focus after Tell me more in 7.2 The tour (Captions are 7.1\'s), its four rows (The mascot points, round 19) and a Try', await R('ui.tab="guide";renderEditor();var c=ed.querySelector(\'[data-fo="s7more"]\'),f=ed.querySelector(\'[data-fo="s7focus"]\');!!f&&c.nextElementSibling===f&&!!ed.querySelector(\'[data-fo="s7mascot"] [data-fo="s7cap"]\')&&/The left bar/.test(f.textContent)&&/Dim the rest/.test(f.textContent)&&/Slow zoom/.test(f.textContent)&&/The mascot points/.test(f.textContent)&&!!f.querySelector("[data-fctry]")'));
  await R('ui.tab="places";ui.sel.gstep="g3";ui.op.m3=true;ui.op["gs:g3"]=true;renderEditor()'); await p.waitForTimeout(300);   // the Guide script: one foldout per step (P6.4)
  ok('Guide script: the step names three spots, each on its picture', await R('ed.querySelectorAll("[data-cuepic]").length===3&&ed.querySelectorAll("[data-cuepic] img").length===3'));
  const pic = p.locator('[data-cuepic="g3|0"]'); await pic.scrollIntoViewIfNeeded(); const bx = await pic.boundingBox();
  await p.mouse.move(bx.x + bx.width * 0.1, bx.y + bx.height * 0.1); await p.mouse.down(); await p.mouse.move(bx.x + bx.width * 0.3, bx.y + bx.height * 0.25, { steps: 6 }); await p.mouse.move(bx.x + bx.width * 0.5, bx.y + bx.height * 0.4, { steps: 6 }); await p.mouse.up();
  s = await R('D.tour.guideSteps[3].cues[0].region');
  ok('Drawing on the picture sets the spot', Math.abs(s[0] - 0.1) < 0.03 && Math.abs(s[1] - 0.1) < 0.03 && Math.abs(s[2] - 0.4) < 0.03 && Math.abs(s[3] - 0.3) < 0.03, s);
  await p.locator('select[data-cueat="g3|0"]').selectOption('drawing');
  ok('...and its word is picked from what the guide says', await R('D.tour.guideSteps[3].cues[0].at.en') === 'drawing');
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close();
})();
