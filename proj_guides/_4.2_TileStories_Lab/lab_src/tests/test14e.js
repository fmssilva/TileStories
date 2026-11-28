// test14e (Playwright + the installed Edge, about 5 min): node tests/test14e.js -> PASS/FAIL per check. Round P10.10 (calls 118 Q9, 177;
// study _4.5 E6, E7): the end's keepsakes in the page, through the developer's controls.
// [scene]   the console's end_postcard (a tour's end, the show's Not now, the photo's offer at What next?'s top, the postcard with Azu, the
//           frame and its credit line, Share handing a PNG to the share sheet), end_selfie (the stand-in front camera, Azu beside, the
//           panel behind; the honesty line said and shown, the label on the picture), end_card (a detour and a stop skipped: the path as
//           walked; Expert's score, then Fun's stamps) and end_editor (The frame's change redraws the postcard in place) pass;
// [share]   with no share sheet (a desktop browser) Share saves the picture instead: a real download of a PNG, the status line says so;
// [private] nothing leaves the phone and nothing is written to it: no upload off this computer (nothing sent; the 3D stage's library is
//           the only fetch off it, a script) and no storage key from the keepsakes;
//           the visit keeps the photo only;
// [motion]  Calm: no flash on the freeze; the sheet at text L stacks its buttons, and the visit card lists fewer names;
// [editor]  App › 1.3 › Capture and share in place: its rows (where it is offered, the postcard, the selfie, the frame, Fun's stickers,
//           the credit line, the visit card and its rows); a real click on Only in What next?, one Undo step;
// [spot]    call 177 c: Places › 3.1 › The leash's spot to watch the show; the route planner gets its metres while the finale is a show;
//           the show On the wall at a tour's end starts its good-spot guide from the spot.
// MUTATE=1 (or a list: offer, share, flash, spot): no offer at the route's end; no download fallback; the flash at Calm; the good spot
//   not from the spot. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['offer', 'share', 'flash', 'spot'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 }, acceptDownloads: true });
  const errs = [], offsite = []; p.on('pageerror', e => errs.push(e.message));
  // an upload: any request off this computer that sends something (a method other than GET, a body) or fetches what is not code (the 3D
  // stage's library comes from its CDN as a script)
  p.on('request', r => { const u = r.url(); if (/^(https?:\/\/(localhost|127\.0\.0\.1)(:\d+)?\/|data:|blob:|about:)/.test(u)) return; if (r.method() !== 'GET' || r.postData() || !/^(script|stylesheet|font)$/.test(r.resourceType())) offsite.push(r.method() + ' ' + r.resourceType() + ' ' + u.slice(0, 120)) });
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  const until = async (cond, ms) => { const t0 = Date.now(); while (Date.now() - t0 < (ms || 20000)) { if (await R('!!(' + cond + ')')) return true; await W(150) } return false };
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t14e")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";emit("profileChanged","audience");""'); await W(500);
  if (MUT.includes('offer')) await R('captureOfferDue=function(){return{ok:false,why:"mutated"}};""');
  if (MUT.includes('share')) await R('capShare=function(){return Promise.resolve(null)};""');
  if (MUT.includes('flash')) await R('capFlash=function(){ui.cap.flash=1;var f=document.createElement("div");f.className="cap-flash";ph.appendChild(f);setTimeout(function(){f.remove()},300)};""');
  if (MUT.includes('spot')) await R('wchFromSpot=function(){return false};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const store0 = await J('(function(){var k=[];try{for(var i=0;i<localStorage.length;i++)k.push(localStorage.key(i))}catch(e){}var s=[];try{for(var j=0;j<sessionStorage.length;j++)s.push(sessionStorage.key(j))}catch(e){}return{l:k,s:s}})()');
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 170000))]);

  // ---------- [scene] ----------
  for (const id of ['end_postcard', 'end_selfie', 'end_card', 'end_editor']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await W(400) }

  // ---------- [share] no share sheet: a download ----------
  await R('capClose();ui.cap.kept={};ui.cap.pics={};navigator.canShare=function(){return false};if(G.on)stopTour();goScreen("main",{stop:"closed"});renderPhone(false);capOpen("postcard","t14e");""');
  await until('ui.cap.pics.postcard&&!ui.cap.busy&&ph.querySelector(".cap-sheet [data-cap=share]")', 20000); await W(300);
  const dl = p.waitForEvent('download', { timeout: 10000 }).catch(() => null);
  const shareBtn = p.locator('.cap-sheet [data-cap="share"]').first(); if (await shareBtn.count()) await shareBtn.click();
  const d = await dl; await W(700);
  const sh = await J('({shared:ui.cap.shared,status:(ph.querySelector(".cap-sheet .cap-status")||{}).textContent||""})');
  ok('[share] with no share sheet, Share (a real click) saves the postcard: a real download of a PNG, the status line says so',
    !!d && /\.png$/.test(d.suggestedFilename()) && sh.shared && sh.shared.how === 'download' && sh.status === 'Saved to your downloads', { file: d && d.suggestedFilename(), sh });

  // ---------- [private] ----------
  const store1 = await J('(function(){var k=[];try{for(var i=0;i<localStorage.length;i++)k.push(localStorage.key(i))}catch(e){}var s=[];try{for(var j=0;j<sessionStorage.length;j++)s.push(sessionStorage.key(j))}catch(e){}return{l:k,s:s,kept:Object.keys(ui.cap.kept),vals:[].concat(k.map(function(x){return localStorage.getItem(x)||""}),s.map(function(x){return sessionStorage.getItem(x)||""})).filter(function(v){return/data:image|capOffered|cap_|postcard|selfie/.test(v)}).length}})()');
  const newKeys = store1.l.filter(k => store0.l.indexOf(k) < 0).concat(store1.s.filter(k => store0.s.indexOf(k) < 0)).filter(k => /cap|photo|selfie|postcard|visit/i.test(k));
  ok('[private] nothing left this computer (no request off it) and the keepsakes wrote nothing to the phone\'s storage; the visit keeps the photo only',
    offsite.length === 0 && newKeys.length === 0 && store1.vals === 0 && store1.kept.join() === 'photo', { offsite: offsite.slice(0, 5), newKeys, vals: store1.vals, kept: store1.kept });

  // ---------- [motion] Calm: no flash; text L ----------
  await R('capClose();twMotion("calm");capOpen("postcard","t14e");""'); await W(120);
  const calm = await J('({flash:ui.cap.flash,el:!!ph.querySelector(".cap-flash")})'); await until('!ui.cap.busy', 20000);
  await R('capClose();twMotion("");capOpen("postcard","t14e");""'); await W(60); const full = await J('({flash:ui.cap.flash})'); await until('!ui.cap.busy', 20000);
  await R('capClose();P.profile.text="l";emit("profileChanged","text");ui.capVisit={route:"wall_tour",walked:D.wall.pois.slice(0,8).map(function(p){return{id:p.id,how:"stop"}}),t0:rtNow()-1500000,t1:rtNow(),quiz:{right:1,n:2}};capOpen("card","t14e");""');
  await until('ui.cap.pics.card&&!ui.cap.busy&&ph.querySelector(".cap-sheet img")', 20000); await W(300);
  const tl = await J('(function(){var a=ph.querySelector(".cap-sheet .cap-acts");return{l:!!ph.querySelector(".cap-sheet--l"),dir:a?getComputedStyle(a).flexDirection:"",model:vcModelNow()}})()');
  await R('P.profile.text="m";emit("profileChanged","text");capClose();""'); const tm = await J('vcModelNow()');
  ok('[motion] Calm: no flash on the freeze (the full motion flashes once)', calm.flash === 0 && !calm.el && full.flash === 1, { calm, full });
  ok('[motion] text L: the sheet stacks its buttons, the visit card lists 3 names (6 at the default size)', tl.l && tl.dir === 'column' && tl.model.names.length === 3 && tm.names.length === 6 && tl.model.minutes === 25, { tl: { l: tl.l, dir: tl.dir, names: tl.model.names.length, min: tl.model.minutes }, tm: tm.names.length });

  // ---------- [editor] App › 1.3 › Capture and share ----------
  await R('ui.tab="app";ui.level=9;Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["n:1.3"]=true;ui.op["ap:capture"]=true;renderAll(false);""'); await W(600);
  const e0 = await J('({rows:[].map.call(ed.querySelectorAll(\'details[data-fo="ap:capture"] .row > label\'),function(l){return l.textContent.trim()}),v:D.app.capture.offer,u:undoCan().undo})');
  const ec = p.locator('#ed details[data-fo="ap:capture"] [data-set$="capture.offer"][data-v="next"]').first(); let clicked = false; if (await ec.count()) { await ec.scrollIntoViewIfNeeded(); await ec.click(); clicked = true } await W(500);
  const e1 = await J('({v:D.app.capture.offer,u:undoCan().undo})'); await p.locator('#undo').click(); await W(400); const e2 = await J('D.app.capture.offer');
  const want = ['Capture and share', 'Where it is offered', 'The postcard', 'The selfie composite', 'The frame', 'Fun\'s stickers and find count', 'The credit line', 'The visit card', 'The visit card · The wall strip and the path', 'The visit card · Expert\'s quiz score', 'Try'];
  ok('[editor] App › 1.3 › Capture and share in place: where it is offered, the postcard, the selfie, the frame, Fun\'s stickers, the credit line, the visit card and its rows; Only in What next? by a real click, one Undo step back',
    want.every(w => e0.rows.some(r => r === w || r.indexOf(w) === 0)) && e0.v === 'end' && clicked && e1.v === 'next' && e1.u === e0.u + 1 && e2 === 'end', { rows: e0.rows, e0v: e0.v, clicked, e1, e2 });

  // ---------- [spot] call 177 c ----------
  await R('ui.tab="places";ui.level=9;Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["wall:leash"]=true;renderAll(false);""'); await W(500);
  const sr = await J('[].map.call(ed.querySelectorAll(\'details[data-fo="wall:leash"] .row > label\'),function(l){return l.textContent.trim()})');
  await R('wmsSetup();sgMem().showWay="wall";""'); await W(300);
  await R('rtStart("wall_tour",{why:"t14e",from:"start",pose:true});""'); await until('ui.route&&ui.route.phase==="stop"&&G.on', 15000);
  const ctx = await J('(function(){var R=ui.route;return{spot:rtCtx(R,rtHere()).spot,want:Math.round(routeMetres({x:D.wall.showSpot.x},rtWall())*100)/100}})()');
  await R('var R=ui.route,cur=R.stops[R.i].place;R.stops.forEach(function(s){if(s.place!==cur)R.state=routeReduce(R.state,{type:"skip",id:s.place,how:"seen"},rtCtx(R,rtHere()))});rtsEnd();""');
  await until('G.scene&&G.scene.sc.kind==="show"&&G.scene.phase==="offer"', 20000); await R('gsTap(\'[data-ws="show"]\');""');
  await until('G.scene&&G.scene.hold==="spot"', 6000); await W(300);
  const sp = await J('(function(){var s=G.scene,v=wchView(),x=D.wall.showSpot.x;return{from:s&&s.spot&&s.spot.from,mid:Math.round((v.x0+v.x1)/2),x:x,z:Math.round(ui.camZoom*100)/100}})()');
  await R('wmsPut([true,""]);""');
  ok('[spot] Places › 3.1 › The leash: the spot to watch the show (along the wall, from the wall); the planner gets its metres while the finale is a show; On the wall the good spot\'s guide starts from it (the view centred on it, stepped back)',
    sr.includes('A spot to watch the show · along the wall') && sr.includes('A spot to watch the show · from the wall') && ctx.spot != null && Math.abs(ctx.spot - ctx.want) < 0.01 &&
    sp.from === 'the show\'s spot' && Math.abs(sp.mid - sp.x) < 25 && sp.z < 1, { sr, ctx, sp });
  } catch (e) { ok('the run finished: ' + e.message, false) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
