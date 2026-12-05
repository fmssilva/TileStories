// test12r (Playwright + the installed Edge): node tests/test12r.js -> PASS/FAIL per check. The tour on the wall's look (round P9.1's
// [spot] [life] [dock] [flip], split from test12q in round P9.2 to keep each file under 300 s) and the tour's last fixes (round P9.2, call
// 113 c-e: world/pointing.js, world/world-tour.js, guide/tell-more.js), by real mouse clicks and drags on the Lab's phone (the drag of the
// wall stands in for moving the phone, world/wall.js).
// [spot]   the tour on the wall by real clicks: the wall outside the palace dims (its canvas alpha against As is), the loops outside
//          it pause; the balloon close to the palace (a string's gap), its string seen, on no other place's name; Azu beside it,
//          64-96 pt, never on it; App › 1.5's During a tour: As is by a real click: nothing dims.
// [life]   As is: the tram (the Arched gate's) fades out wherever it would cover the palace or its name.
// [dock]   away by a real drag: the pill with Azu, the place's name and an arrow, inside the screen; the longest phone-up: a tip only.
// [ptr]    (call 113 c) the other places' pointers during the tour: dimmed like their markers, kept at their edge (never stepped off the
//          balloon nor hidden by it), drawn under the balloon.
// [azu]    (call 113 e) one Azu: while Azu stands by the balloon, the balloon's Bead shows the step's icon, never Azu's still.
// [tm]     (call 113 e) Tell me more's chip never covers the told place's name or marker, in a step of the tour and while the scene plays.
// [scenes] the console's tw_spot, tw_flip, tw_onwall and tw_word pass (the last two test12q's, run here for time).
// [flip]   the fun fact's step: a tile of the wall glows by the palace, the line says to tap the tile; a real click turns it, the
//          Request done by the visitor, the fact on its back inside the screen; with no Tile marked: the balloon's Panel.
// MUTATE=1 (or a list: spot, life, flip, ptr, azu, tm): the spotlight never dims; nothing keeps off the place; the tile never shows; the
//   pointers step off the balloon again; the Bead shows Azu's still; the chip ignores the name.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['spot', 'life', 'flip', 'ptr', 'azu', 'tm'] : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now();
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(1200);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  // waits end on a state, never on a fixed time (the Architect's machine is slower): polled each 150 ms
  const until = async (cond, ms) => { const t0 = Date.now(); while (Date.now() - t0 < (ms || 30000)) { if (await R('!!(' + cond + ')')) return true; await W(150); } return false; };
  await R('D.app.comfort.phoneUp=900;P.guide.mute=true;""');
  if (MUT.includes('spot')) { await R('Object.defineProperty(D.app.effectPolicy,"tour",{get:function(){return"asis"},set:function(){},configurable:true});""'); console.log('MUTATION: the spotlight never dims'); }
  if (MUT.includes('life')) { await R('lifeAvoid=function(){return[]};""'); console.log('MUTATION: nothing keeps off the place'); }
  if (MUT.includes('flip')) { await R('wsFlipOf=function(){return null};""'); console.log('MUTATION: the tile never shows'); }
  const at = async (x, y) => { const r = await J('(function(){var q=ph.getBoundingClientRect();return[q.left,q.top,q.width/ph.offsetWidth]})()'); return [r[0] + x * r[2], r[1] + y * r[2]]; };
  const clickSel = async (sel, root) => { const c = await J(`(function(){var e=${root || 'ph'}.querySelector('${sel}');if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"center"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true; };
  const drag = async (dx, steps) => { await R('window.scrollTo(0,0);""'); const [x, y] = await at(195, 280), q = (await at(1, 0))[0] - (await at(0, 0))[0], n = steps || 8; await p.mouse.move(x, y); await p.mouse.down(); for (let i = 1; i <= n; i++) await p.mouse.move(x + dx * q * i / n, y); await p.mouse.move(x + dx * q, y); await p.mouse.up(); };
  const start = async () => {
    await R('window.scrollTo(0,0);twSetup();D.app.comfort.phoneUp=900;""'); await W(900);
    const P = await J('(function(){var q=twPlace(),P=worldToScreen(q.pos.x,q.pos.y);return[P.x,P.y]})()'); const [x, y] = await at(P[0], P[1]); await p.mouse.click(x, y);
    await until('ph.querySelector(\'.tapc [data-tapact="tour"]\')', 8000); const t = await clickSel('.tapc [data-tapact="tour"]');
    await until('ui.wt&&ui.wt.ballBox&&G.on', 15000); await W(400); return t;
  };
  const step = async id => { await R(`twStep("${id}");""`); };
  const box = sel => J(`(function(){var e=ph.querySelector('${sel}');if(!e||!e.getClientRects().length)return null;var r=phRect(e);return{l:r.l,t:r.t,r:r.l+r.w,b:r.t+r.h}})()`);
  const hit = (a, c) => !!a && !!c && a.l < c.r && c.l < a.r && a.t < c.b && c.t < a.b;
  const restart = async () => { await R('if(G.on)stopTour();wtEnd();if(overlayOn("howknow"))howKnowClose();window.scrollTo(0,0);""'); const r = await R('Promise.resolve((function(){twSetup();D.app.comfort.phoneUp=900;return twStart()})())'); await until('ui.wt&&ui.wt.ballBox&&G.on', 15000); return r; };
  const put = () => R('if(G.on)stopTour();wtEnd();twMotion("");P.profile.audience="expert";P.profile.length="classic";emit("profileChanged","audience");LAB.deviceTier=2;LAB.lowered=false;D.app.effectPolicy.tour="dim";""');

  // ---------- [spot] ----------
  const t1 = await start();
  const s1 = await J('(function(){var p=twPlace(),pb=wtPlaceBox(p),a=worldToScreen(pb.x0,pb.y0),z=worldToScreen(pb.x1,pb.y1),B={l:Math.min(a.x,z.x),t:Math.min(a.y,z.y),r:Math.max(a.x,z.x),b:Math.max(a.y,z.y)},b=ui.wt.ballBox,az=ui.wt.azu,' +
    'others=(WORLD.placed||[]).filter(function(q){return q.id!==p.id&&!q.hidden&&!q.off}).map(function(q){return{l:q.x,t:q.y,r:q.x+q.w,b:q.y+q.h}});' +
    'return{B:B,ball:b,azu:az,others:others,gap:Math.max(B.l-b.r,b.l-B.r,B.t-b.b,b.t-B.b,0),slen:+ph.querySelector(".wtour").dataset.slen,paused:lifeNow().filter(function(x){return x.paused==="outside the told place"}).length,' +
    'alpha:[twAlpha((B.l+B.r)/2,(B.t+B.b)/2),twAlpha(12,worldBand().y0+12)],spot:ph.classList.contains("wt-spot")}})()');
  const azb = s1.azu ? { l: s1.azu.x - s1.azu.size * 0.4, t: s1.azu.y - s1.azu.size, r: s1.azu.x + s1.azu.size * 0.4, b: s1.azu.y } : null;
  const near = !!s1.azu && !!s1.ball && Math.abs(s1.azu.y - s1.ball.b) <= s1.azu.size * 1.2 + (s1.B.b - s1.B.t) && Math.min(Math.abs(s1.azu.x - s1.ball.l), Math.abs(s1.azu.x - s1.ball.r)) <= s1.azu.size * 1.5;
  ok('[spot] the balloon close to the palace (a string\'s gap, or Azu\'s height and 16 px when Azu stands between), its string seen (16 px or more), on no other place\'s name (the pointers may pass under it, call 113 c); Azu beside it (64-96 pt), never on it',
    !!t1 && s1.gap <= Math.max(72, (s1.azu ? s1.azu.size : 0) + 16) && s1.slen >= 16 && !s1.others.some(o => hit(o, s1.ball)) && !!s1.azu && s1.azu.size >= 64 && s1.azu.size <= 96 && !hit(azb, s1.ball) && near, { gap: s1.gap, slen: s1.slen, ball: s1.ball, azu: s1.azu, others: s1.others.length });
  // App › 1.5 Policy › During a tour: As is (its row by a real click: [editor]; a row's click plays its demo, which ends the tour)
  await R('D.app.effectPolicy.tour="asis";worldKick();""');
  await until('!ph.classList.contains("wt-spot")', 4000); await W(300);
  const s2 = await J(`(function(){var B=${JSON.stringify(s1.B)};return{pol:D.app.effectPolicy.tour,alpha:[twAlpha((B.l+B.r)/2,(B.t+B.b)/2),twAlpha(12,worldBand().y0+12)],spot:ph.classList.contains("wt-spot"),paused:lifeNow().filter(function(x){return x.paused==="outside the told place"}).length}})()`);
  ok('[spot] Dimmed (the default): the wall outside the palace dims (its alpha over As is\'s by 60 or more), inside it not, the loops outside pause; As is: nothing dims, nothing pauses, the tour going on',
    s1.spot && s1.paused >= 3 && s1.alpha[1] - s2.alpha[1] >= 60 && s1.alpha[0] - s2.alpha[0] <= 20 && s2.pol === 'asis' && !s2.spot && s2.paused === 0 && (await R('G.on&&!!ui.wt')), { dim: s1.alpha, asis: s2 });

  // ---------- [life] As is: the tram keeps off the palace and its name ----------
  const st2 = await until('LIFE.run.ag1', 8000);
  // a free loop slot for the tram (the other loops may hold App policy's three)
  await R('window.scrollTo(0,0);G.t12qLoops=D.app.effectPolicy.loops;D.app.effectPolicy.loops=9;LIFE.run.ag1.next=0;G.t12q={seen:0,inside:0,shown:0,t0:performance.now()/1000};worldKick();""');
  await R('(function(){var t0=performance.now();(function f(){var t=WORLD.told,dr=LIFE.drawn.ag1,g=G.t12q;if(t&&dr&&dr.at!==g.last&&dr.at>=g.t0*1000){g.last=dr.at;g.seen++;var hit=[t.box,t.label].some(function(q){return q&&dr.x0<q.x1&&q.x0<dr.x1&&dr.y0<q.y1&&q.y0<dr.y1});if(hit){g.inside++;if(dr.a>0.01)g.shown++}}if(performance.now()-t0<6500)requestAnimationFrame(f)})()})();""');
  await until('LIFE.run.ag1&&LIFE.run.ag1.runStart>=G.t12q.t0&&performance.now()/1000-LIFE.run.ag1.runStart>lifeRunLen(lifeUses().filter(function(x){return x.u.id==="ag1"})[0],effectResolve(lifeUses().filter(function(x){return x.u.id==="ag1"})[0].u))', 12000);
  const l1 = await J('G.t12q'); l1.tour = await J('({on:G.on,wt:!!ui.wt,pol:D.app.effectPolicy.tour})'); await R('D.app.effectPolicy.loops=G.t12qLoops;""');
  ok('[life] As is: the tram runs, and in every frame it would cover the palace or its name it is not drawn', !!st2 && l1.seen > 5 && l1.inside > 0 && l1.shown === 0, l1);
  await R('D.app.effectPolicy.tour="dim";""');

  // ---------- [dock] away by a real drag; the phone-up tip ----------
  // the long drags as the console's scenes dispatch them (twDrag: the palace surely leaves the screen), as test12p's [away]
  await R('twDrag(260,0);""'); await until('ui.wt&&ui.wt.look.state==="away"&&ph.querySelector(".wt-dock .wt-dockn")', 8000);
  const d1 = await J('(function(){var d=ph.querySelector(".wt-dock");if(!d)return{state:ui.wt?ui.wt.look.state:"no tour",on:G.on};var b=phRect(d);return{state:ui.wt.look.state,name:d.querySelector(".wt-dockn").textContent,arrow:!!d.querySelector(".wt-arrow .ts-icon"),l:b.l,r:b.l+b.w,w:b.w,W:ph.offsetWidth,place:L(twPlace().name)}})()');
  ok('[dock] away: the docked pill shows Azu, the place\'s name and an arrow, inside the screen', d1.state === 'away' && d1.name === d1.place && d1.arrow && d1.l >= 0 && d1.r <= d1.W && d1.w >= 120, d1);
  await R('twDrag(-260,0);""'); await until('ui.wt&&ui.wt.look.state==="in_view"', 8000);
  await R('D.app.comfort.phoneUp=1;""'); await W(300); await until('ui.wt.phoneUp>=1', 5000); await step('g1');
  const tip = await until('ph.querySelector(".wtour .wt-tip")', 5000);
  const d2 = await J('({rest:ph.classList.contains("wt-resting"),state:ui.wt.look.state,text:(ph.querySelector(".wt-tip")||{}).textContent||""})');
  ok('[dock] past the longest phone-up: a tip that the phone may come down; the tour stays live (no rest view)', tip && !d2.rest && /lower/i.test(d2.text), d2);
  await R('D.app.comfort.phoneUp=900;""');


  // ---------- [ptr] [azu] [tm] (call 113 c-e) ----------
  if (MUT.includes('ptr')) { await R('var _pf=pointersFit;pointersFit=function(root){var b=ph.querySelector(".wtour .wt-ball");if(b)[].forEach.call(root.querySelectorAll(".mn-ptr"),function(e){e.hidden=true});return _pf(root)};""'); console.log('MUTATION: the pointers step off the balloon and hide'); }
  if (MUT.includes('azu')) { await R('wtStepIcon=function(){return"__azu"};var _ui=uiIcon;uiIcon=function(k,m,p){return k==="__azu"?mascotStill():_ui(k,m,p)};""'); console.log('MUTATION: the Bead shows Azu\'s still'); }
  if (MUT.includes('tm')) { await R('var _fa=firstAnswer;firstAnswer=function(n){return n==="tmChip.avoid"?[]:_fa.apply(null,arguments)};""'); console.log('MUTATION: the chip ignores the name'); }
  // on the tour [dock] left playing (a fresh start's tap on the palace could land on the guide's ✦ label, which sits over the marker here)
  await R('D.app.pointing.others="all";renderPhone(false);""'); const rs0 = await R('G.on'); await W(800);
  const tourOn = await J('(function(){var p=twPlace(),P=worldToScreen(p.pos.x,p.pos.y),r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth,e=document.elementFromPoint(r.left+P.x*q,r.top+P.y*q);return{on:G.on,wt:!!ui.wt,ball:!!(ui.wt&&ui.wt.ballBox),start:' + JSON.stringify(rs0) + ',tap:ui.tap,view:ui.view,stop:ui.stop,ov:ui.overlays,at:e?(e.className||e.tagName)+"|"+(e.parentNode&&e.parentNode.className):"",P:[Math.round(P.x),Math.round(P.y)],top:Math.round(r.top),hit:(worldHit(P.x,P.y)||{}).id,gd:!!(G.gd&&G.gd.cur),scroll:scrollY}})()');
  // the pointers: the other places off the screen point from the edge, dimmed, none hidden, drawn under the balloon's layer
  const pt = await J('(function(){var ps=[].slice.call(ph.querySelectorAll(".mn-ptr"));var m=ph.querySelector(".mainc"),w=ph.querySelector(".wtour");return{n:ps.length,hidden:ps.filter(function(e){return e.hidden}).length,op:ps.map(function(e){return+getComputedStyle(e).opacity}),' +
    'list:pointersList().length,zp:m?+getComputedStyle(m).zIndex:0,zw:w?+getComputedStyle(w).zIndex:0,spot:ph.classList.contains("wt-spot")}})()');
  ok('[ptr] during the tour the other places\' pointers stay at their edge (none hidden, none stepped off the balloon), dimmed like their markers, under the balloon\'s layer',
    pt.n > 0 && pt.n === pt.list && pt.hidden === 0 && pt.op.every(o => o < 0.9) && pt.spot && pt.zp < pt.zw, { pt, tourOn });
  // one Azu: the Bead (the wall acts: Quick facts) shows the step's icon while Azu stands by the place
  await step('g1'); await until('ui.wt&&ui.wt.size==="bead"&&ph.querySelector(".wt-ball--bead .wt-bead")', 8000); await W(500);
  const az = await J('(function(){var b=ph.querySelector(".wt-ball--bead .wt-bead");return{size:ui.wt.size,azu:!!ui.wt.azu,still:!!(b&&b.querySelector(".azstill,img,.mascot-still")),icon:!!(b&&b.querySelector("svg.ts-icon path,svg.ts-icon circle,svg.ts-icon rect")),html:b?b.innerHTML.slice(0,120):""}})()');
  ok('[azu] one Azu: while Azu stands by the place, the balloon\'s Bead shows the step\'s icon, not Azu\'s still', az.size === 'bead' && az.azu && az.icon && !az.still, az);
  // Tell me more: the chip never covers the told place's name or marker (a step with a deep part, then the scene playing)
  const tmBox = async () => J('(function(){var c=ph.querySelector(".gtmore"),p=twPlace(),lb=(WORLD.placed||[]).filter(function(q){return q.id===p.id&&!q.hidden})[0],P=worldToScreen(p.pos.x,p.pos.y),r=24;if(!c||!lb)return{chip:!!c,label:!!lb};var b=phRect(c),C={l:b.l,t:b.t,r:b.l+b.w,b:b.t+b.h},N={l:lb.x,t:lb.y,r:lb.x+lb.w,b:lb.y+lb.h},M={l:P.x-r,t:P.y-r,r:P.x+r,b:P.y+r};' +
    'var hit=function(a,c){return a.l<c.r&&c.l<a.r&&a.t<c.b&&c.t<a.b};return{chip:true,label:true,C:C,N:N,overName:hit(C,N),overMark:hit(C,M)}})()');
  await step('g7'); await until('ph.querySelector(".gtmore")', 8000); await W(400); const tm1 = await tmBox();
  // the scene's offer: what is under the press is read first (the chip itself, or what covers it), then the scene is held in the same
  // evaluation that reads it (a scene can end between two evaluations: the old crash, "setting 'speed' of null"), and why it ended is kept
  await until('G.scene&&G.scene.phase==="offer"&&ph.querySelector(\'[data-ws="show"]\')', 40000);
  const shw = await J('(function(){var e=ph.querySelector(\'[data-ws="show"]\');if(!e)return null;var q=e.getBoundingClientRect(),h=document.elementFromPoint(q.left+q.width/2,q.top+q.height/2);return{own:!!(h&&e.contains(h)),hit:h?String(h.className&&h.className.baseVal!=null?h.className.baseVal:h.className||h.tagName).slice(0,60):"",phase:G.scene&&G.scene.phase}})()');
  await clickSel('[data-ws="show"]'); await until('!G.scene||G.scene.phase==="play"', 5000);
  const qk = await J('(function(){var s=G.scene;if(!s||s.phase!=="play")return{held:false,phase:s&&s.phase,last:G.sceneLast&&{id:G.sceneLast.id,choice:G.sceneLast.choice,log:(G.sceneLast.log||[]).slice(-8)}};s.speed=0;s.t=9;tmChip();return{held:true}})()'); await W(500);
  const tm2 = Object.assign(await tmBox(), { press: shw, scene: qk }); await R('if(G.scene)sceneEnd("aborted");""');
  await R('D.app.pointing.others="top";""');
  ok('[tm] Tell me more\'s chip clear of the told place\'s name and marker: in the 1755 step and while its scene plays', tm1.chip && tm1.label && !tm1.overName && !tm1.overMark && tm2.scene.held && tm2.chip && !tm2.overName && !tm2.overMark, { tm1, tm2 });
  await put();

  // ---------- [flip] ----------
  await restart(); await drag(60); await until('ui.wt.look.state==="in_view"', 5000); await step('g2');
  const f0 = await until('ph.querySelector(".wtour .wt-flip")&&ph.querySelector(".wtour .wt-flip").offsetWidth>0', 8000); await W(300);
  const f1 = await J('(function(){var b=phRect(ph.querySelector(".wtour .wt-flip"));return{stage:ui.wt.stage.stage,line:G.tpText,tile:{l:b.l,r:b.l+b.w,w:b.w},W:ph.offsetWidth,req:!!G.req}})()');
  const fc = await clickSel('.wtour .wt-flip'); await until('G.req&&G.req.done', 5000); await W(900);
  const f2 = await J('(function(){var f=ph.querySelector(".wtour .wt-flip"),bc=phRect(f.querySelector(".bc"));return{on:f.classList.contains("on"),done:G.req?G.req.done:(G.reqLast||""),back:{l:bc.l,r:bc.l+bc.w},fact:f.querySelector(".wt-flipa").textContent}})()');
  ok('[flip] a tile of the wall glows by the palace at its true size, the line says to tap the tile; a real click turns it over, done by the visitor, the fact on its back inside the screen',
    f0 && f1.stage === 'out' && /tile/.test(f1.line) && f1.tile.l >= 0 && f1.tile.r <= f1.W && f1.tile.w >= 48 && fc && f2.on && f2.done === 'visitor' && f2.back.l >= 0 && f2.back.r <= f1.W && /seven months/.test(f2.fact), { f1, f2 });
  await R('G.t12tile=twPlace().world.parts.filter(function(q){return q.role==="tile"})[0];G.t12tile.role="";""'); await step('g2'); await until('ui.wt.i===2&&ui.wt.stage', 5000); await W(400);
  const f3 = await J('({stage:ui.wt.stage.stage,fell:ui.wt.stage.fell,size:ui.wt.size,tile:!!ph.querySelector(".wtour .wt-flip"),panel:!!ph.querySelector(".wt-ball--panel")})');
  await R('G.t12tile.role="tile";""');
  ok('[flip] no Tile marked: the step plays in the balloon\'s Panel (its kind\'s fall), and says it fell', f3.stage === 'balloon' && f3.fell === 'out' && !f3.tile && f3.size === 'panel' && f3.panel, f3);
  await put();

  // ---------- the hand-test scenes, in a page of their own (as the developer opens the Lab and its console) ----------
  // round P10.9: the first page closed first, so its tour's animation no longer shares the frames the spotlight's pixels are measured in
  // (tw_spot green alone in a page of its own, red beside the first page's running tour)
  await p.close();
  const p2 = await b.newPage({ viewport: { width: 1500, height: 1000 } }); p2.on('pageerror', e => errs.push(e.message));
  await p2.goto(labUrl('#probe')); await p2.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p2.waitForTimeout(1200);
  const J2 = src => p2.evaluate(s => LAB.run(s), 'Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  // (the page set up as the first one is: the first run's pages seen and gone, the authored wall; without it the onboarding sat over the
  // spotlight's pixels and tw_spot was red here, green alone)
  await J2('(function(){if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t12r")}P.guide.mute=true;P.introSeen=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);return true})()');
  const sc = [];
  for (const id of ['tw_spot', 'tw_flip', 'tw_onwall', 'tw_word']) sc.push([id].concat(await J2(`Promise.resolve((function(){var s=AGSCENES.filter(function(x){return x.id==="${id}"})[0];s.setup();return s.act()})()).then(function(r){return[r[0],r[1]]})`)));
  ok('[scenes] the hand-test scenes pass from Ask Azu\'s console (tw_spot, tw_flip, and test12q\'s tw_onwall, tw_word)', sc.every(x => x[1] === true), sc.filter(x => x[1] !== true));
  await p2.close();

  } catch (e) { ok('the run reached its end (a section stopped: ' + String(e.message).slice(0, 160) + ')', false); }
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? `FAILED ${fails}` : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
