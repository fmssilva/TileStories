// v8n checks (Playwright + the installed Edge): node test8n.js -> PASS/FAIL per check
const { chromium, labUrl } = require('./pw');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 20000 }); await p.waitForTimeout(400);
  const R = src => p.evaluate(s => LAB.run(s), src);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  await R('D.guide.voice.set="device";D.card.hints.on=false;LAB.previewBar=false;P.profile.lang="en";D.guide.panel="captions";ui.view="main";ui.stop="full";renderAll(false);window.CAP=function(){var c=ph.querySelector(".gcap");if(!c)return"";c=c.cloneNode(true);c.querySelectorAll(".gnovoice,em").forEach(function(x){x.remove()});return c.textContent.trim()}');
  // 1. the page: nothing above the phone; the phone is the device's own size (W's phone, 390 x 844), its frame scaled to the window's height
  const pg = await R('var h=document.querySelector(".wrap > header"),r=ph.getBoundingClientRect();[h?getComputedStyle(h).display:"none",Math.round(r.top),Math.round(r.height),ph.offsetWidth,ph.offsetHeight]');
  ok('The page: no title above the phone; the phone is 390 x 844 and its frame fits the window (900 - 48 >= 844: at its size)', pg[0] === 'none' && pg[1] < 40 && pg[3] === 390 && pg[4] === 844 && pg[2] === 844, pg);
  await p.setViewportSize({ width: 1400, height: 760 }); await p.waitForTimeout(900);
  const sh = await R('var c=labColumnBox(),st=document.querySelector(".grid.lab-col .stagebg");[ph.offsetHeight,Math.round(ph.getBoundingClientRect().height),c&&Math.round(c.h),!!st&&st.scrollHeight>st.clientHeight]');
  // P10.2 part 10 (merge plan item 124 h): the phone fits its column (the window under the page's top, the stage's room, the bar under it)
  ok('...a shorter window: the same 844 px phone at its column\'s width (call 153 b: scale 1 at the default width), the column scrolling (its room under 844)', sh[0] === 844 && sh[1] === 844 && sh[2] > 0 && sh[2] < 844 && sh[3] === true, sh);
  await p.setViewportSize({ width: 1400, height: 900 }); await p.waitForTimeout(400);
  // 2. the introduction: first tour only, with the point's name; Azu walks in
  await R('P.guide.mute=true;startTour()'); await p.waitForTimeout(150);
  const intro = await R('[D.tour.guideSteps[0].id,L(D.tour.guideSteps[0].text),!!ph.querySelector(".mascot.enter")]');
  ok('First tour: the mascot walks in and introduces itself (round 19: its name, and the control to ask that the visitor sees, the panel\'s arrow)', intro[0] === 'intro' && /I'm Azu/.test(intro[1]) && /the Ask button at the bottom/.test(intro[1]) && intro[2], intro);
  await R('stopTour();startTour()'); await p.waitForTimeout(100);
  ok('...not on the next tour (First tour)', await R('D.tour.guideSteps[0].id') !== 'intro');
  await R('stopTour()');
  // 3. the voice survives a pause: pausing stops it at its word; going on speaks again from that word; a failure retries once, then goes on by time
  await R('window.SPK=[];var sp0=speechSynthesis.speak.bind(speechSynthesis);speechSynthesis.speak=function(u){SPK.push(u.text);sp0(u)};P.guide.mute=false;P.introSeen=true;startTour()'); await p.waitForTimeout(1800);
  const v1 = await R('[!!G.utter,SPK.length]');
  if (!v1[0]) console.log('NOTE: no voice in this browser; the voice checks run on the timed words');
  await R('window.K0=G.hl.k;pauseTour()'); await p.waitForTimeout(300);
  const ps = await R('[G.paused,!!G.utter,voiceHeld(),K0]');
  ok('Pause: the voice stops and the guide keeps its word', !v1[0] || (ps[0] && !ps[1] && ps[2] === true && ps[3] >= 0), ps);
  await R('resumeTour()'); await p.waitForTimeout(300);
  const rs = await R('[!!G.utter,SPK[SPK.length-1],G.words[K0]&&G.words[K0].w,G.hl.k]');
  ok('Resume: it speaks again from that word (not from the start, not silent)', !v1[0] || (rs[0] && rs[1].indexOf(rs[2]) === 0 && rs[3] >= ps[3]), rs);
  if (v1[0]) {
    await R('var ev=new Event("error");ev.error="synthesis-failed";G.utter.dispatchEvent(ev)'); await p.waitForTimeout(300);
    const r1 = await R('[!!G.utter,voiceLine().retries,SPK.length]');
    await R('var ev=new Event("error");ev.error="synthesis-failed";G.utter&&G.utter.dispatchEvent(ev)'); await p.waitForTimeout(300);
    const r2 = await R('[!!G.utter,!!G.timer,voiceLine().retries]');
    ok('A voice failure: one retry from its word, then the words go on by time (never silent and stuck)', r1[0] && r1[1] === 1 && !r2[0] && r2[1], [r1, r2]);
  }
  await R('stopTour();P.guide.mute=true');
  // 4. a step of Kind Quiz (g9: the visitor's own answer, call 100 d) answered while the guide still asks: it stops, the mascot
  //    celebrates the right answer, the step's After words are said, and it carries on by itself
  await R('gdPrefs().games="off";ui.kq={};DH.log=[];startTour({id:"g9"})'); await p.waitForTimeout(900);
  const gi = await R('G.i');
  const hint = await R('[D.tour.guideSteps[G.i].id,D.tour.guideSteps[G.i].kind,(ph.querySelector(".gcoach")||{}).textContent||"",TXT("guide_coach_answer")]');
  ok('A Quiz step: the hint chip at the quiz while the guide asks (Quiz hint)', hint[0] === 'g9' && hint[1] === 'quiz' && hint[2].indexOf(hint[3]) >= 0, hint);
  await p.locator('#ph .gfocus .kq button[data-ok]').first().click(); await p.waitForTimeout(1000);
  const af = await R('[CAP(),G.i,G.gs.log.filter(function(e){return e.id==="celebrate"&&e.act==="play"}).length]');
  ok('Answered right while the guide was asking: the mascot celebrates and the step\'s After words are said', /Manuel the First/.test(af[0] || '') && af[1] === gi && af[2] > 0, af);
  await p.waitForFunction(g => LAB.run('G.i') !== g, gi, { timeout: 30000 });
  ok('...and carries on to the next step by itself (no Resume)', await R('!G.paused&&G.i>' + gi));
  await R('stopTour()');
  // 5. not answered: it asks again twice (new words each time), says it is fine and moves on; the guide's hand never answers it
  await R('D.guide.insistAfter=1;ui.kq={};DH.log=[];renderPhone(false);startTour({id:"g9"})');
  const seen = []; const t0 = Date.now();
  while (Date.now() - t0 < 25000) { const c = await R('[CAP(),G.i]'); if (c[1] !== gi) break; if (seen[seen.length - 1] !== c[0]) seen.push(c[0]); await p.waitForTimeout(150); }
  const want = await R('[TXT("guide_nudge_answer_1"),TXT("guide_nudge_answer_2"),TXT("guide_try_moveon")]');
  const hand = await R('[DH.log.some(function(e){return e.show}),Object.keys(ui.kq||{}).some(function(k){return ui.kq[k].sel>=0})]');
  ok('Not answered: it asks again twice (new words each time), says it is fine, and moves on; no hand, the quiz left unanswered', want.every(w => seen.some(s => s.indexOf(w) === 0)) && await R('G.i>' + gi) && !hand[0] && !hand[1], [seen.map(s => s.slice(0, 26)), hand]);
  await R('stopTour();D.guide.insistAfter=5;gdPrefs().games="on"');
  // 6. a scroll by the visitor: the guide keeps talking; when its block leaves the screen, it moves on to the block in view
  // (with no games: since round 13 a promised quiz takes the card's "Test yourself" step out of the tour, and that block is
  // the one at the bottom; the check after this one scrolls to it with the quiz on)
  await R('gdPrefs().games="off";D.guide.voice.speed=0.7;startTour();G.i=1;runStep()'); await p.waitForTimeout(1400);
  const box = await p.locator('#ph').boundingBox(); await p.mouse.move(box.x + box.width / 2, box.y + 300);
  await p.mouse.wheel(0, 60); await p.waitForTimeout(500);
  ok('A small scroll: the guide keeps going (not paused)', await R('G.on&&!G.paused&&G.i===1'));
  // wheel until the step's block has just left the free space (the card's blocks grew in P6: a fixed 2400 px could pass every step's block)
  for (let i = 0; i < 16; i++) { await p.mouse.wheel(0, 200); await p.waitForTimeout(120); if (await R('var e=stepEl(D.tour.guideSteps[G.i]),f=freeHeight();!e||e.getBoundingClientRect().bottom<f.top-8')) break; }
  await p.waitForFunction(() => LAB.run('G.i!==1||G.paused'), null, { timeout: 8000 }).catch(() => {});
  const mv = await R('[G.i,G.paused,CAP()]');
  ok('Its block scrolled away: "Moving on", and the guide tells the block now in view', mv[0] !== 1 && !mv[1] && (mv[2].indexOf(await R('TXT("guide_moving_on")')) === 0 || mv[0] > 1), mv);
  await R('stopTour();gdPrefs().games="on"');
  // ...the quiz on: the block at the bottom is "Test yourself", out of the tour (Azu's quiz replaces it); no told block in
  // view, so it pauses where it is, as with any block it does not tell, and Resume plays on
  await R('startTour();G.i=1;runStep()'); await p.waitForTimeout(1400);
  const sk = await R('(G.gd.skipped||[]).map(function(x){return x.st.id})');
  for (let i = 0; i < 7; i++) { await p.mouse.wheel(0, 400); await p.waitForTimeout(120); }
  await p.waitForFunction(() => LAB.run('G.i!==1||G.paused'), null, { timeout: 8000 }).catch(() => {});
  const qv = await R('[G.i,G.paused]');
  ok('...the quiz promised: scrolled to "Test yourself" (out of the tour): it pauses where it is, as with any block it does not tell', sk.length === 1 && qv[0] === 1 && qv[1], [sk, qv]);
  await R('stopTour();D.guide.voice.speed=1');
  await R('D.guide.onScroll="pause";startTour();G.i=1;runStep()'); await p.waitForTimeout(900); await p.mouse.wheel(0, 120); await p.waitForTimeout(300);
  ok('"Pauses": a scroll pauses, as before', await R('G.paused'));
  await R('stopTour();D.guide.onScroll="follow"');
  // 7. the block being told: placed in the free height above the guide panel (a short one at a third, a tall one near the top)
  for (const [id, kind] of [['g1', 'short'], ['g3', 'tall']]) {
    await R(`startTour();G.i=D.tour.guideSteps.findIndex(function(s){return s.id==="${id}"});runStep()`); await p.waitForTimeout(1600);
    const pl = await R('var st=D.tour.guideSteps[G.i],e=stepEl(st),r=e.getBoundingClientRect(),f=freeHeight();[Math.round(r.top-f.top),Math.round(r.height),Math.round(f.bottom-f.top),Math.round(f.bottom-r.bottom)]');
    const good = kind === 'short' ? Math.abs(pl[0] - (pl[2] - pl[1]) / 3) < 24 && pl[3] > 0 : pl[0] >= 0 && pl[0] < 40;
    ok(`A ${kind} block: ${kind === 'short' ? 'at a third of the free height, clear of the guide panel' : 'near the top'}`, good, pl);
    await R('stopTour()');
  }
  // 8. the Editor
  ok('Editor: A quiz\'s wait (Quiz hint, Insists, Waits), When the visitor scrolls, Introduction', await R('ui.tab="guide";renderEditor();["Quiz hint","Insists","Waits","When the visitor scrolls","Introduction"].every(function(t){return ed.textContent.indexOf(t)>=0})'));
  await R('ui.tab="places";ui.sel.gstep="g6";renderEditor()');
  ok('Guide script: a Request\'s After the gesture words (g6, the before and after); g9 marked QUIZ', await R('!!ed.querySelector(\'textarea[data-gafter="g6|en"]\')&&ed.querySelector(\'textarea[data-gafter="g6|en"]\').value.indexOf("square")>0&&/QUIZ/.test(ed.querySelector(\'[data-fo="gs:g9"] summary\').textContent)'));
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close();
})();
