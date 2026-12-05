// test10e (Playwright + the installed Edge): node test10e.js -> PASS/FAIL per check. Merge round P1a.2: W's four devices
// (screen/device.js) by real clicks on the device buttons, each with the card's stops and the guide.
// [buttons] the phone button pressed on the phone; a second click turns it (portrait <-> landscape); the tablet's the same;
// [size] each device's logical size (390 x 844, 844 x 390, 820 x 1180, 1180 x 820), its frame scaled to fit the window (never
//   resized), the format classes ts-fmt-land / ts-fmt-wide (round L2e: core/theme.js formatOf); [stops] the card's stops by the test's own arithmetic: portrait Peek H - 64, Half
//   H x (1 - Half max), Full 0, closed below the screen; [land] landscape: a full-height side sheet at the right (360 px) at Peek,
//   Half and Full, closed off the trailing edge (round V1: sideways, never dropped below the screen), no grabber; [guide] the tour from the hero's Start: its dock inside the phone, the card too.
// [type] round L3e: the tablet type scale: on a tablet every title size is the phone's x --ts-fmt-title and every other size x --ts-fmt-body
//   (D.theme.formats), at text M and XL, both styles; the entry keeps its own look (--ts-fmt-type = 1.4 over the body's factor).
// MUTATE=1: landscape never recognised (devLand false): the checks named [land] turn red; the format factors ignored ([type] red).
const { chromium, labUrl } = require('./pw');
const url = labUrl('#probe');
const DEV = { phone_p: [390, 844], phone_l: [844, 390], tablet_p: [820, 1180], tablet_l: [1180, 820] };
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1600, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 90000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 60000 }); await p.evaluate(() => window.LAB.run('setWall("ribeira");""')); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  if (process.env.MUTATE) { await R('devLand=function(){return false};themeFmtK=function(){return{title:1,body:1}};applyTokens();""'); console.log('MUTATION: landscape never recognised; the format factors ignored'); }
  const reset = 'if(G.on)stopTour();if(G.gd.pages)gdPagesEnd("test",false);gdStop("test");closeOverlays();LAB.previewBar=true;LAB.ptoolPos=null;LAB.noCamera=false;D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.lang="en";P.profile.motion="reduced";pointOpen("painting");goScreen("main",{stop:"closed",reset:true});renderAll(false);""';
  await R(reset); await W(400);
  const press = async kind => { await p.click(`#ptool [data-dev="${kind}"]`); await W(450) };
  const devNow = () => R('JSON.stringify({d:ui.device,w:ph.offsetWidth,h:ph.offsetHeight,land:ph.classList.contains("ts-fmt-land"),tab:ph.classList.contains("ts-fmt-wide"),side:parseFloat(getComputedStyle(ph).getPropertyValue("--ts-fmt-side-sheet"))||0,col:getComputedStyle(ph).getPropertyValue("--ts-fmt-column").trim(),k:+((fit.style.transform.match(/scale\\(([\\d.]+)\\)/)||[0,1])[1]),r:(function(){var r=ph.getBoundingClientRect();return[Math.round(r.width),Math.round(r.height),Math.round(r.bottom)]})(),pressed:[].map.call(document.querySelectorAll("#ptool [data-dev]"),function(x){return x.dataset.dev+":"+x.getAttribute("aria-pressed")+(x.classList.contains("land")?":land":"")}),win:innerHeight})').then(JSON.parse);

  const order = [['phone', 'phone_l'], ['phone', 'phone_p'], ['tablet', 'tablet_p'], ['tablet', 'tablet_l'], ['phone', 'phone_p']];
  let d0 = await devNow();
  ok('[buttons] on the phone (portrait, the default): the phone button pressed, upright', d0.d === 'phone_p' && JSON.stringify(d0.pressed) === '["phone:true","tablet:false"]', d0);
  for (let i = 0; i < order.length; i++) {
    const [kind, want] = order[i];
    await press(kind);
    const d = await devNow(), [w, h] = DEV[want], land = w > h;
    ok(`[buttons] a click on the ${kind} button: ${want}`, d.d === want && d.pressed.indexOf(kind + ':true' + (land ? ':land' : '')) >= 0, d);
    ok(`[size] ${want}: ${w} x ${h}, its frame scaled to fit (never resized), ${land ? 'land' : 'portrait'}${d.tab ? ', tablet' : ''}`, d.w === w && d.h === h && d.land === land && d.tab === want.startsWith('tablet') && d.k > 0 && (d.k <= 1 || want === 'phone_p') && Math.abs(d.r[0] - w * d.k) <= 1 && Math.abs(d.r[1] - h * d.k) <= 1 && (d.r[2] <= d.win || want === 'phone_p'), d);   // the phone portrait takes the Lab column's width (call 153 b): the column scrolls
    if (i === order.length - 1) continue;   // the phone again: only the buttons
    // the card's stops (the marker tapped, then each stop)
    await R('goScreen("main",{stop:"closed"});renderPhone(false);""'); await W(300);
    await p.click('#ph [data-marker="painting"]'); await W(500);
    const cfg = JSON.parse(await R('JSON.stringify({half:D.card.cardCfg.halfMax,full:D.card.cardCfg.fullHeight})'));
    const stops = {};
    for (const s of ['peek', 'half', 'full', 'closed']) {
      await R(`sheetTo("${s}");renderPhone(false);""`); await W(500);
      stops[s] = JSON.parse(await R('var g=document.getElementById("grab");var q=ph.getBoundingClientRect(),k=q.height/ph.offsetHeight;JSON.stringify({top:parseFloat(scr.style.top),left:scr.offsetLeft,x:Math.round((scr.getBoundingClientRect().left-q.left)/k),w:scr.offsetWidth,grab:!!g&&g.style.display!=="none"})'));
    }
    if (!land) {
      const want2 = { peek: h - 64, half: Math.round(h * (1 - cfg.half)), full: cfg.full === 'strip' ? 42 : 0 };
      const sw = /px$/.test(d.col) ? parseFloat(d.col) : w;   // the tablet's portrait: the card in the format's reading column, centred
      ok(`[stops] ${want}: Peek ${want2.peek}, Half ${want2.half}, Full ${want2.full} (the test's own arithmetic), closed below the screen, the sheet ${sw} px wide (the format's column), the grabber shown`,
        stops.peek.top === want2.peek && stops.half.top === want2.half && stops.full.top === want2.full && stops.closed.top >= h && stops.peek.w === sw && stops.half.grab, { stops, want2, sw });
    } else {
      const sw = d.side;   // the format's side sheet (--ts-fmt-side-sheet: 360 on a phone, 440 on a tablet)
      ok(`[land] ${want}: a full-height side sheet at the right (top 0, ${sw} px wide, left ${w - sw}) at Half and Full; at Peek (the Mini, V1d) and closed off the trailing edge (left >= ${w}); no grabber`,
        sw >= 360 && ['half', 'full'].every(s => stops[s].top === 0 && stops[s].w === sw && stops[s].left === w - sw && stops[s].x === w - sw && !stops[s].grab) && !stops.peek.grab && stops.peek.x >= w && stops.closed.x >= w, { stops, sw });
    }
    // the guide: the tour from the hero's Start, its dock inside the phone, the card too
    await R('sheetTo("full");renderPhone(false);scr.scrollTop=0;""'); await W(400);
    await p.click('#ph .hero .gstart'); await W(1500);
    const g = JSON.parse(await R('var r=ph.getBoundingClientRect(),d=ph.querySelector(".gdock"),c=scr.getBoundingClientRect(),q=d&&d.getBoundingClientRect(),inn=function(a){return!!a&&a.left>=r.left-1&&a.right<=r.right+1&&a.top>=r.top-1&&a.bottom<=r.bottom+1};JSON.stringify({on:!!G.on,dock:!!d,dockIn:inn(q),cardIn:inn(c),dh:q&&Math.round(q.height)})'));
    ok(`[guide] ${want}: the tour plays from the hero's Start; its dock and the card inside the phone`, g.on && g.dock && g.dockIn && g.cardIn, g);
    if (land) ok(`[land] ${want}: the guide's dock inside the phone's height (${h} px)`, g.dockIn && g.dh <= h, g);
    await R('stopTour();""'); await W(300);
  }
  await R('deviceTo("phone_p");""');
  // ---------- [type] the tablet type scale ----------
  const ty = JSON.parse(await R(`JSON.stringify((function(){var out=[];[["premium","m"],["playful","xl"]].forEach(function(c){P.profile.theme=c[0];P.profile.text=c[1];emit("profileChanged","theme");var v={};["phone_p","tablet_p","tablet_l"].forEach(function(d){deviceTo(d);renderPhone(false);var cs=getComputedStyle(ph);v[d]={title:parseFloat(cs.getPropertyValue("--ts-size-title")),body:parseFloat(cs.getPropertyValue("--ts-size-body")),fmt:+cs.getPropertyValue("--ts-fmt-type")}});
    var F=function(id){return themeFmtK(D.theme.formats.filter(function(f){return f.format===id})[0])},kp=F("tablet-p"),kl=F("tablet-l"),near=function(a,b){return Math.abs(a-b)<=0.15};
    out.push({at:c.join(" "),v:v,ok:kp.title>1&&kp.body>1&&near(v.tablet_p.title,v.phone_p.title*kp.title)&&near(v.tablet_p.body,v.phone_p.body*kp.body)&&near(v.tablet_l.title,v.phone_p.title*kl.title)&&near(v.tablet_l.body,v.phone_p.body*kl.body)&&near(v.tablet_p.fmt*kp.body,1.4)})});
    deviceTo("phone_p");P.profile.theme="premium";P.profile.text="m";emit("profileChanged","theme");return out})())`));
  ok('[type] the tablet type scale: titles x --ts-fmt-title, the rest x --ts-fmt-body over the phone (Premium M, Playful XL); the entry keeps its look', ty.length === 2 && ty.every(x => x.ok), ty);
  ok('No page errors', errs.length === 0, errs.slice(0, 5));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})();
