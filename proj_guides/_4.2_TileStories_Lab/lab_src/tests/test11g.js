// test11g (Playwright + the installed Edge): node tests/test11g.js -> PASS/FAIL per check. Merge round P3.4a2, call 27: where the mascot
// waits while the words scroll (Guide › 7.1 The mascot › Manner, D.guide.azuWait). On a 390 x 712 phone, a tour on the card.
// [azu-place] A, Beside the words (the default): a real tap on the Player Mini's Next scrolls the card to the next step; every frame is
//   recorded: while the card scrolls the mascot's place (its top) and its box do not move; after the scroll lands it moves at most once,
//   and at rest it is over none of the told words. The scroll is the tour's: from the tap until its own landing (guide/tour-scroll.js's
//   tourScroll.landed, TS.landedAt; merge P6.8), a frame scrolling while the tour's scroll runs or is due; a sub-pixel shift of the card
//   after the landing is not the tour scrolling;
//   ...the row: a real click on its Editor row sets B, and the demo's default is A;
//   B, By the ✦: on a step whose told words leave no free height beside them (the block's words fill the column: a long paragraph added
//   to the told block, as a stress fixture), A has the mascot over words (the precondition), and B parks it above the ✦ in the foot
//   band, standing behind the ✦ (its column over the ✦'s, its feet a space-2 down behind the ✦'s row), drawn over the told words' fade
//   (no layer over it), and over none of the told words.
// MUTATE=1: the per-frame placement brought back (the scroll's hold off, the step's own move on): [azu-place] A turns red.
const { chromium, labUrl, tourLanded } = require('./pw');
const url = labUrl('#probe'), M = !!process.env.MUTATE;
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = s => p.evaluate(x => LAB.run(x), s), W = ms => p.waitForTimeout(ms), T0 = Date.now(), J = s => R(s).then(JSON.parse);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1200) : '')); };
  const base = (look, wait) => `if(G.on)stopTour();closeOverlays();LAB.previewBar=false;LAB.rowDemo=false;D.guidance.on=false;D.card.hints.on=false;P.guide={mute:true};P.introSeen=true;P.profile.lang="en";P.profile.motion="phone";
    D.guide.voice.set="device";D.guide.panel="dock";D.guide.mascot=true;D.guide.look="${look}";D.guide.cue="spotlight";D.guide.point=true;D.guide.miniCtl="pausestop";D.guide.azuWait="${wait}";
    pointOpen("painting");ui.device="phone_p";DEVICES.phone_p.h=712;goScreen("main",{stop:"full",reset:true});renderAll(false);""`;
  if (M) { await R('azuScrolling=function(){G.azSt=scr.scrollTop;return false};var __rg=renderGuide;renderGuide=function(t){__rg(t);G.azNew=true};""'); console.log('MUTATION: the mascot placed every frame of the scroll again (no hold, the step\'s own move)'); }
  // the mascot's words cover now (px², the told block's words under its box) and its place
  const cover = 'var m=ph.querySelector(".mascot"),st=D.tour.guideSteps[G.i],el=st&&stepEl(st);m&&el?Math.round(azuCover(m,parseFloat(m.style.top),wordBoxes(el))):-1';

  // ---------- A: a real tap on Next, every frame recorded ----------
  /* g1 -> g2: both on the card (g2 -> g3 travels to the Story page since the guide's hand opens it, guide/demo-hand.js dhTravel: a
     screen change, not the card's scroll; merge P6.8) */
  await R(base('player', 'beside')); await R('startTour({id:"g1"});ui.dockH="mini";renderGuide();""');
  await R('new Promise(function(res){var t0=performance.now();(function f(){if(performance.now()-t0>4000||(!TS.tw&&performance.now()>(G.autoScrollTill||0)+400&&performance.now()-t0>1500))res(1);else requestAnimationFrame(f)})()})');
  await R('stopSpeech();G.paused=false;""');
  /* the first step has landed (its scroll, a placing after it, and the mascot's own move: pw.js tourLanded, merge P6.8) before the tap */
  const landed0 = await tourLanded(p, 15000);
  await R('window.__rec=[];window.__on=true;(function f(){if(!window.__on)return;var m=ph.querySelector(".mascot");__rec.push({t:Math.round(performance.now()),st:Math.round(scr.scrollTop*10)/10,mv:!!TS.tw||performance.now()<(G.autoScrollTill||0),ld:Math.round(TS.landedAt||0),top:m?m.style.top:"",box:m?m.offsetTop:0,i:G.i});requestAnimationFrame(f)})();""');
  const nb = await p.locator('#ph .gd-mnext').boundingBox(); await p.mouse.click(nb.x + nb.width / 2, nb.y + nb.height / 2);
  await W(4200); const rec = await J('window.__on=false;JSON.stringify(__rec)');
  // the scroll's frames: the scroll moved since the frame before, or the tour's glide / placing still runs
  /* the tour's scroll: its glide or placing running or due, or the card moving before the tour's last landing (the landing event) */
  const landT = rec.length ? rec[rec.length - 1].ld : 0;
  const moving = rec.map((r, k) => k > 0 && (r.mv || (r.st !== rec[k - 1].st && r.t <= landT)));
  const firstMove = moving.indexOf(true), lastMove = moving.lastIndexOf(true);
  const during = rec.filter((r, k) => moving[k]), dist = during.length ? Math.abs(rec[lastMove].st - rec[Math.max(0, firstMove - 1)].st) : 0;
  const topsDuring = [...new Set(during.map(r => r.top))], boxDuring = during.length ? Math.max(...during.map(r => r.box)) - Math.min(...during.map(r => r.box)) : -1;
  const after = rec.slice(lastMove + 1), movesAfter = after.filter((r, k) => k > 0 && r.top !== after[k - 1].top).length + (after.length && after[0].top !== rec[lastMove].top ? 1 : 0);
  ok(`[azu-place] A: a real tap on Next scrolled the card (${Math.round(dist)} px over ${during.length} frames; precondition: the step before it landed first)`, landed0 && dist > 60 && during.length > 10, { landed0, dist, frames: during.length, steps: [...new Set(rec.map(r => r.i))] });
  ok('[azu-place] A: while the card scrolls the mascot holds: its place does not change and its box does not move between frames', topsDuring.length === 1 && boxDuring <= 1, { topsDuring: topsDuring.slice(0, 6), boxDuring });
  await W(800); const restA = await R(cover);
  ok('[azu-place] A: after the scroll lands it moves at most once, and at rest it is over none of the told words', movesAfter <= 1 && restA === 0, { movesAfter, restA, lastTop: rec[rec.length - 1].top });

  // the row: a real click on its Editor row (Guide › 7.1 › Manner) sets B; the default is A
  const dflt = await R('JSON.stringify(D.guide.azuWait)');
  await R('ui.tab="guide";ui.op={"gt:manner":true,s7mascot:true};renderEditor();""'); await W(300);
  const sel = '#ed [data-set="@D.guide.azuWait"][data-v="star"]';
  await R(`var b=ed.querySelector('${sel}');for(var d=b&&b.closest("details");d;d=d.parentElement&&d.parentElement.closest("details"))d.open=true;""`);
  let clicked = false; if (await p.$(sel)) { await p.locator(sel).scrollIntoViewIfNeeded(); await p.locator(sel).click(); clicked = true; await W(300) }
  const setB = await R('D.guide.azuWait');
  ok('[azu-place] the row "Where the mascot waits while the words scroll": A (Beside the words) by default, and a real click on its Editor row sets B', dflt === '"beside"' && clicked && setB === 'star', { dflt, clicked, setB });

  // ---------- B: no free room beside the told words ----------
  /* (P8.1, calls 95-96: the edge lean comes before the park: the fixture's words reach both of the phone's edges, so no edge place is
     free either, and the block's top edge has words, so no sit) */
  const fill = 'var st=D.tour.guideSteps[G.i],el=stepEl(st),w="The court moved down to the river, and with it the ships, the merchants, the ambassadors and the whole noise of an empire. ";' +
    'var q=document.createElement("p");q.className="el-par";q.style.margin="0 -20px";q.textContent=Array(14).join(w);el.insertBefore(q,el.firstChild);scr.scrollTop+=q.getBoundingClientRect().top-scr.getBoundingClientRect().top-8;G.wbKey=null;""';
  const park = async wait => {
    await R(base('paper', wait)); await R('startTour({id:"g6"});ui.dockH="compact";renderGuide();""'); await W(2600); await R('stopSpeech();G.paused=false;""');
    await R(fill); await W(1500);
    return J('(function(){var m=ph.querySelector(".mascot"),g=ph.querySelector(".gbtn-wrap .gbtn"),st=D.tour.guideSteps[G.i],el=stepEl(st),r=m.getBoundingClientRect(),q=g?g.getBoundingClientRect():null;' +
      'var band=ph.querySelector(".gbband"),pq=ph.getBoundingClientRect().height/ph.offsetHeight,bt=band&&band.getClientRects().length?(band.getBoundingClientRect().top-ph.getBoundingClientRect().top)/pq:g?(g.getBoundingClientRect().top-ph.getBoundingClientRect().top)/pq-parseFloat(themeVar("--ts-space-5")):1e9;/* the finish: words under the opaque glass of the teleprompter strip (its top 22 px are its mask: guide/teleprompter.css) are not seen */var tl=ph.querySelector(".gtele");if(tl&&tl.getClientRects().length)bt=Math.min(bt,(tl.getBoundingClientRect().top-ph.getBoundingClientRect().top)/pq+22);var seen=wordBoxes(el).filter(function(x){return x.b<=bt});' +
      'var row=g?g.closest(".gbtn-wrap")||g:null,rq=row?row.getBoundingClientRect():null,mz=+getComputedStyle(m).zIndex||0,px=r.left+r.width/2,py=r.top+r.height*.3,hid=[].filter.call(ph.children,function(e){if(e===m||e.contains(m))return false;var c=getComputedStyle(e),z=+c.zIndex;if(c.position==="static"||isNaN(z)||z<=mz||!e.getClientRects().length)return false;var k=e.getBoundingClientRect();return px>=k.left&&px<=k.right&&py>=k.top&&py<=k.bottom}).map(function(e){return e.className.toString().slice(0,24)});' +
      'return JSON.stringify({cover:Math.round(azuCover(m,parseFloat(m.style.top),seen)),park:m.classList.contains("az-park"),column:q?Math.round(Math.abs((r.left+r.right)/2-(q.left+q.right)/2)):null,feet:rq?Math.round(r.bottom-rq.top):null,hid:hid,band:Math.round(bt)})})()');
  };
  const a = await park('beside'), bb = await park('star');
  ok('[azu-place] B: on a step whose told words leave no free height beside them (precondition: A has the mascot over words), B parks it in the foot band standing behind the ✦ (its column over the ✦\'s, its feet 0-12 px down behind the ✦\'s row), seen (no layer drawn over it: the told words\' fade once hid it there) and over none of the told words seen', a.cover > 0 && bb.park && bb.cover === 0 && bb.column <= 2 && bb.feet >= 0 && bb.feet <= 12 && bb.hid.length === 0, { A: a, B: bb });

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL (error) ' + e.message); process.exit(1) });
