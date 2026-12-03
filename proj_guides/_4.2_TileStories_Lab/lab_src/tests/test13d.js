// test13d (about 2.5 min, Edge over the local server): node tests/test13d.js -> PASS/FAIL per check. Round P10.4 (call 129; study _4.5
// E1, §5.1, Q1 a; _4.5.1 §4.2 "Late joiner", §4.3 step 3, §5): the wall's welcome, the ambient offer's switch, the drop line's minutes,
// You, open's icon beads and the three marks of the P10.3 review, by real clicks and taps on the Lab page.
// [scene]    the console's wt_welcome passes (the wall wakes and the four doors, Continue first, a later start's real minutes, the ambient offer Off);
// [editor]   App › 1.3 › Main AR screen › The wall's welcome (The welcome, The wake, Play, Watch the wall, Try): The wake None a real click,
//            one Undo step; 6.0's The ambient offer (On / Off) and Look for; 6.1's The welcome line names the doors and the tour's real minutes;
// [wake]     the preview bar's Start the app, Start, Skip, Allow: the wall wakes (its light drawn on the wall), a tap skips to the doors;
//            the doors Take the tour · its minutes, Play, Watch the wall, Just look around; guidance quiet, no Opening message;
// [clock]    the visit's clock starts at the welcome, before any route (information only: the visit minutes retired, call 143 h);
// [doors]    Play: games come soon, the doors stay; Watch the wall: the chrome steps back, a tap brings it back; Just look around: the
//            doors go, nothing plays;
// [continue] a stop played, then Start the app (a later launch): Continue the tour (stop 2 of 4) first, Start again beside it; Continue
//            goes on with the next stop;
// [late]     the late joiner retired (call 143 h): Just look around, +2 min 11 times, Explore › Tours: the start line says the plan's real
//            minutes, never a time left, and every stop keeps its blocks;
// [ambient]  6.0's The ambient offer Off: 13 s on the palace, no offer; On with Look for 6 s (typed): the offer after about 6 s;
// [drop]     the drop offer and the stops cap retired (call 143 h): a stop's end goes on to the link, never a drop offer, every stop kept;
// [icons]    You, open: the strip's places not seen show their small icon on a light disc, the seen one its tick;
// [marks]    a pointer keeps off the told place's name on the wall; an offer by Azu over the wall is an avoid box for Wall Life.
// MUTATE=1 (or a list: wake, continue, clock, late, ambient, drop, icons, told, offer): no light drawn; Continue never first; the clock left
//   to the first route; the start line says the time left; the ambient rule ignored; the clock drops the last stop; no icons; the told name no obstacle;
//   the offer no avoid box. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['wake', 'continue', 'clock', 'late', 'ambient', 'drop', 'icons', 'told', 'offer'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  const until = async (cond, ms) => { const t0 = Date.now(); while (Date.now() - t0 < (ms || 30000)) { if (await R('!!(' + cond + ')')) return true; await W(120); } return false; };
  const mutate = async () => {
    if (MUT.includes('wake')) await R('wlSweep=function(e,t){var s=wlSpan(e);return{sp:s,w:s.x1-s.x0,bw:0,cx:-1e9}};""');
    if (MUT.includes('continue')) await R('welcomeDoors=function(o){return[{k:"tour",min:o.min},{k:"play",soon:true},{k:"watch"},{k:"look"}]};""');
    if (MUT.includes('clock')) await R('visitClock=function(t0,ev,now){return ev==="welcome"?t0:(t0||now)};""');
    if (MUT.includes('late')) await R('var _rsl=rtStartLine;rtStartLine=function(R,m){return"We have about 8 minutes left. "+_rsl(R,m)};""');
    if (MUT.includes('ambient')) await R('ambRule=function(){return{on:true,s:ROUTE_FLEX.pivot_s}};""');
    if (MUT.includes('drop')) await R('var _rae=rtAfterStop;rtAfterStop=function(R){if(R&&R.state&&R.state.order.length>1)R.state.order.pop();return _rae(R)};""');
    if (MUT.includes('icons')) await R('wstBeads=(function(f){return function(R){return f(R).map(function(b){b.icon="";return b})}})(wstBeads);""');
    if (MUT.includes('told')) await R('ptrToldBoxes=function(){return[]};""');
    if (MUT.includes('offer')) await R('lifeOfferBoxes=function(){return[]};""'); };
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  // test-owned time (round L2e): the day's real-hour offer (dusk, night) never comes by this computer's clock during the run
  await p.evaluate(() => LAB.run('var A=axisOf("day");if(A)A.realHour="off";""'));
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t13d")}P.guide.mute=true;P.introSeen=true;setWall("lisbon");P.profile.length="classic";emit("profileChanged","length");goScreen("main",{stop:"closed"});renderPhone(false);""'); await mutate();
  // P10.5 (call 118, G1): the hunt plays from Play (test13f, the console's wt_hunt); this file checks Play's gentle soon on a wall with no game
  // to play: every game's Shown set to Never (Experiences › 6.2; round P10.7: the rally and the sort are games too)
  await R('D.wall.games.forEach(function(g){g.shown="never"});""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const tap = async sel => { const c = await J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"nearest"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  // a control scrolled to the middle of the Editor, never under a node's sticky heading (round P10.7: 6.0 grew shorter by its done todo)
  const clickDoc = async sel => { const c = await J(`(function(){var e=document.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"center"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  // the doors: the four (round P10.11: then up to ROUTE_FLEX.welcome_max topic routes, route:theme:<topic>, ranked by the interests)
  // round L3e: the themed routes stand as outlined doors right under the recommended one (before the quiet row of words)
  const core = d => d.filter(k => !/^route:/.test(k)).join(',') === 'tour,play,watch,look' && d.filter(k => /^route:/.test(k)).length <= 3 && d[0] === 'tour';
  // round L3e (the old red of [ambient] and [marks]): an offer already in the slot (a story offer) and its pace hold the ambient one: the
  // setup clears the slot and the visit's offer pace, so the check measures from a free slot
  const freeSlot = 'ambHide();(function(){var s=unpromptedShowing(),r=s&&UNPROMPTED[s];if(r&&r.el)ph.querySelectorAll(r.el).forEach(function(x){x.remove()});ui.unp.showing=null;ui.unp.offer={}})();';
  const doors = () => J('[].map.call(ph.querySelectorAll(".wl-doors [data-wl]"),function(b){return b.dataset.wl})');
  const said = () => J('(ph.querySelector(".wl-doors .ts-message__text")||{}).textContent||""');
  const fresh = () => R('rtEndRoute("t13d");if(G.on)stopTour();ambHide();rtLeadHide();wlClose("t13d");D.wall.routes.forEach(function(r){rtDrop(r.id)});ui.rtVisitT0=0;LAB.rtClock=0;D.wall.routes[0].who="azu";D.wall.routes[0].type="list";goScreen("main",{stop:"closed"});renderPhone(false);""');
  // Start the app from the preview bar, as the developer does: Start, then Skip and Allow on the first pages
  const launch = async kind => { await R('LAB.previewBar=true;renderAll(true);""'); await W(200); const c = await clickDoc(`#ptool [data-gdlaunch="${kind}"]`); await W(300);
    // the first run's steps, as a visitor meets them: Start, the first pages (Skip, Allow) and the metrics consent (No), which may open
    // over the first pages or after them, on the wall (round L2b: dismissed wherever it comes, so the wall's wake is what is checked)
    // round L3g: Start hands over by itself; Skip on the choices, Azu's welcome left unanswered (the welcome's own doors are checked), the camera's panel, Allow
    await W(1500); await R('if(gdPageNow()&&gdPageNow().it&&gdPageNow().it.page==="hello")gdPagesNext();""');
    const steps = [['[data-fbconsent="no"]', 300], ['.gdpages [data-gdpg="skip"]', 400], ['.gdpages[data-page="hello"] .gdpg-ways', 0], ['.gdpages [data-gdpg="camera"]', 300], ['.gdpages [data-gdpg="sys:allow"]', 300]];
    for (let round = 0; round < 3; round++) for (const [sel, ms] of steps) if (await R('!!ph.querySelector(' + JSON.stringify(sel) + ')')) { if (!ms) { await R('gdPagesNext();""'); await W(400); continue } await tap(sel); await W(ms) }
    // round L2c (the cause of [continue], [ambient] and [marks] red since L2b): a later launch has no Start button; its loading screen
    // holds about 2 s, then the consent opens on the wall and the welcome waits under it: the steps go on until the welcome begins (8 s)
    for (const t0 = Date.now(); Date.now() - t0 < 8000;) { let any = false; for (const [sel, ms] of steps) if (await R('!!ph.querySelector(' + JSON.stringify(sel) + ')')) { if (!ms) await R('gdPagesNext();""'); else await tap(sel); await W(ms || 400); any = true }
      if (!any && await R('!!ui.wl.phase')) break; await W(150) }
    return c };
  const startAt = async at => { await R(`rtEndRoute("t13d");if(G.on)stopTour();ambHide();rtLeadHide();goScreen("main",{stop:"closed"});renderPhone(false);rfsStand("${at}");goScreen("explore",{stop:"closed"});renderPhone(false);""`); await tap('.xp [data-xproute="wall_tour"]'); };

  // ---------- [scene] ----------
  const scn = await Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="wt_welcome"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 120000))]);
  ok('[scene] the console\'s wt_welcome passes: ' + (scn && scn.note), scn && scn.ok === true, scn);
  await fresh(); await R('P.profile.length="classic";emit("profileChanged","length");D.app.welcome.on=true;D.wall.routeRules.ambient.on=true;D.wall.routeRules.ambient.s=12;""');

  // ---------- [editor] ----------
  await R('ui.tab="app";ui.level=1;ui.op={"n:1.3":true,"ap:main":true,"ap:welcome":true};renderEditor();""'); await W(400);
  const rows1 = await J('(function(){var it=ed.querySelector(\'[data-fo="ap:welcome"]\');return it?[].map.call(it.querySelectorAll(".row > label"),function(l){return l.textContent}):[]})()');
  const wk = await clickDoc('#ed [data-set="@D.app.welcome.wake"][data-v="none"]'); await W(250); const wk1 = await J('D.app.welcome.wake'); await R('undo();renderEditor();""'); await W(200); const wk2 = await J('D.app.welcome.wake');
  ok('[editor] 1.3 › Main AR screen › The wall\'s welcome: its rows; The wake None a real click, one Undo step back',
    ['The welcome', 'The wake', 'Play', 'Watch the wall', 'Try'].every(x => rows1.includes(x)) && wk && wk1 === 'none' && wk2 === 'wake', { rows1, wk, wk1, wk2 });
  await R('ui.tab="exp";ui.level=1;ui.op={"exp:shared":true,"n:6.0":true};renderEditor();""'); await W(400);
  const rows6 = await J('(function(){var it=ed.querySelector(\'[data-fo="exp:shared"]\');return it?[].map.call(it.querySelectorAll(".row > label"),function(l){return l.textContent}):[]})()');
  await R('ui.tab="exp";ui.level=1;ui.op={"route:wall_tour":true,"n:6.1":true};renderEditor();""'); await W(400);
  const wl61 = await J('(function(){var it=ed.querySelector(\'[data-fo="route:wall_tour"]\')||ed,r=[].filter.call(it.querySelectorAll(".row"),function(x){var l=x.querySelector("label");return l&&l.textContent==="The welcome"})[0];return r?r.textContent:""})()');
  ok('[editor] 6.0: The ambient offer and Look for; 6.1: The welcome line names the doors and the tour\'s real minutes, no time left (call 143 h)',
    rows6.includes('The ambient offer') && rows6.includes('Look for') && /Take the tour/.test(wl61) && /Just look around/.test(wl61) && /the tour about \d+ min/.test(wl61) && !/min left/.test(wl61), { rows6, wl61 });

  // ---------- [wake] ----------
  const before = await J('Date.now()');
  await launch('first');
  const wk0 = await until('ui.wl.phase==="wake"', 6000); await until('wlWakeT()>=0.25', 3000);
  // the light on the wall: a row of the world canvas (the wall's picture and what is drawn on it) brighter while the wall wakes than after
  const rowSum = '(function(){var c=document.getElementById("world"),d=c.getContext("2d").getImageData(0,Math.round(c.height*0.4),c.width,1).data,s=0;for(var i=0;i<d.length;i+=4)s+=d[i]+d[i+1]+d[i+2];return s})()';
  const lit0 = await J(rowSum);
  await tap('.mainc'); const skip = await until('ui.wl.phase==="doors"&&!!ph.querySelector(".wl-doors")', 900); await W(300); const lit1 = await J(rowSum), lit = Math.round((lit0 / lit1 - 1) * 1000) / 10;
  const dk = await doors(), d1 = await said(), gate = await J('gdGate(gdContext(),gdNow())||""'), opening = await J('!!(G.gd.cur&&G.gd.cur.item.id==="opening")');
  ok('[wake] Start the app: the wall wakes (the row ' + lit + ' % brighter in its light), a tap skips to the doors; Take the tour · its minutes, Play, Watch the wall, Just look around; guidance quiet, no Opening message',
    wk0 && lit > 3 && skip && core(dk) && /about \d+ min/.test(d1) && /welcome/.test(gate) && !opening, { wk0, lit, skip, dk, d1, gate, opening });
  const ck = await J('[ui.rtVisitT0,!!ui.route,typeof rtLeft,D.app.times.classic.minutes]');
  ok('[clock] the visit\'s clock starts at the welcome, before any route; it only informs (no visit minutes, no time left: call 143 h)', ck[0] >= before && !ck[1] && ck[2] === 'undefined' && ck[3] == null, { ck, before });

  // ---------- [doors] ----------
  await tap('.wl-doors [data-wl="play"]'); await W(300); const pl = [await said(), (await doors()).join(',')];
  await tap('.wl-doors [data-wl="watch"]'); await W(900);
  const wa = await J('[ph.classList.contains("wl-watch"),getComputedStyle(ph.querySelector(".mainc")).opacity,!!ph.querySelector(".wl-doors")]');
  await tap('.mainc'); await W(300); const wb = await J('[ph.classList.contains("wl-watch"),ui.wl.phase]');
  await clickDoc('#ptool'); await R('ui.tab="app";ui.level=1;ui.op={"n:1.3":true,"ap:main":true,"ap:welcome":true};renderEditor();""'); await W(300);
  await clickDoc('#ed [data-wltry]'); await until('ui.wl.phase==="doors"', 7000);
  await tap('.wl-doors [data-wl="look"]'); await W(300); const lk = await J('[ui.wl.phase,!!ph.querySelector(".wl-doors"),!!ui.route]');
  ok('[doors] Play: games come soon and the doors stay; Watch the wall: the chrome steps back, a tap brings it back; Just look around: the doors go, nothing plays',
    /soon/.test(pl[0]) && core(pl[1].split(',')) && wa[0] && wa[1] === '0' && !wa[2] && !wb[0] && wb[1] === null && lk[0] === null && !lk[1] && !lk[2], { pl, wa, wb, lk });

  // ---------- [continue] ----------
  await clickDoc('#ed [data-wltry]'); await until('ui.wl.phase==="doors"', 7000); await tap('.wl-doors [data-wl="tour"]');
  const t1 = await until('ui.route&&ui.route.phase==="stop"&&G.on', 6000); const first = await J('ui.route.stops[ui.route.i].place');
  await R('rtsEnd();""'); await until('ui.route&&(ui.route.phase==="link"||ui.route.choose)', 20000);
  // round L3e: an offer already in the slot (a story offer at the place held in view) keeps the welcome from framing the wall: cleared first
  await R(freeSlot + '""');
  await launch('later'); const c0 = await until('ui.wl.phase==="doors"', 9000);
  const cd = await doors(), cs = await said(), beside = await J('!!ph.querySelector(\'.wl-doors .ts-message__acts [data-wl="again"]\')');
  await tap('.wl-doors [data-wl="continue"]'); const c1 = await until('ui.route&&ui.route.phase==="stop"&&G.on', 8000);
  const cn = await J('ui.route?[ui.route.stops[ui.route.i].place,ui.route.state.done.length]:null');
  ok('[continue] a later launch with the route kept: Continue the tour (stop 2 of 4) first, Start again beside it; Continue goes on with the next stop',
    t1 && c0 && cd.join(',') === 'continue,again,play,watch,look' && beside && /2/.test(cs) && /4/.test(cs) && c1 && cn && cn[0] !== first && cn[1] >= 1, { t1, c0, cd, cs, beside, c1, cn, first });

  // ---------- [late] ----------
  await R('rtEndRoute("t13d");if(G.on)stopTour();""'); await clickDoc('#ed [data-wltry]'); await until('ui.wl.phase==="doors"', 7000); await tap('.wl-doors [data-wl="look"]'); await W(200);
  await R('renderAll(true);""'); let presses = 0; for (let i = 0; i < 11; i++) { if (await clickDoc('[data-pt="rtclock"]')) presses++; else await R('LAB.rtClock+=120000;""'); await W(60); }
  await startAt('ribeira_palace'); await until('ui.route&&ui.route.phase==="stop"&&G.on', 6000);
  const le = await J('[ui.route?ui.route.entry:"no route ("+ui.view+")",ui.route?ui.route.plan.min:0,ui.route?ui.route.plan.stops.map(function(s){return s.keep.length}):[],Math.round((rtNow()-ui.rtVisitT0)/60000)]');
  ok('[late] the late joiner retired (call 143 h): 22 minutes into the visit, the tour\'s start line says the plan\'s ' + le[1] + ' minutes, never a time left; every stop keeps its blocks',
    le[3] >= 22 && new RegExp('\\b' + le[1] + ' min').test(le[0]) && !/left/.test(le[0]) && le[2].length === 4 && le[2].every(n => n > 0), le);

  // ---------- [ambient] ----------
  // the Lab's Real length (as wt_lead): a place held in the middle of the view, as on the real wall
  await fresh(); await R('if(!LAB.realLength)rtRealLength(true);ui.tab="exp";ui.level=1;ui.op={"exp:shared":true,"n:6.0":true};renderEditor();""'); await W(300);
  const aOff = await clickDoc('#ed [data-set="@D.wall.routeRules.ambient.on"][data-v="false"]'); await W(200); await R('ui.amb.seen={};rfsStand("ribeira_palace");""');
  const none = !(await until('!!ph.querySelector(".rt-amb")', 13000));
  await clickDoc('#ed [data-set="@D.wall.routeRules.ambient.on"][data-v="true"]'); await W(200);
  const inp = p.locator('#ed input.u[data-num="@D.wall.routeRules.ambient.s"]'); await inp.scrollIntoViewIfNeeded(); await inp.fill('6'); await inp.press('Enter'); await W(250);
  const sv = await J('[D.wall.routeRules.ambient.on,D.wall.routeRules.ambient.s]');
  // the palace not heard in this visit (a heard place offers its look instead: P10.7g W3; the palace is looked at in the central band, call 170 c)
  await R('P.suggest=sgMemNew();ui.amb.seen={};' + freeSlot + 'stopSpeech();rfsStand("domed_church");""'); await W(300); await R('rfsStand("ribeira_palace");""'); const at0 = Date.now();
  // round L3e: the wake's offer is the ambient one or, when a story is due at that place, the story's (world/story-shelf.js amb.woke): either counts
  const came = await until('!!ph.querySelector(".rt-amb,.st-ask")', 11000); const secs = (Date.now() - at0) / 1000;
  ok('[ambient] 6.0 The ambient offer Off: none in 13 s; On with Look for 6 s typed: the offer after about 6 s (' + secs.toFixed(1) + ' s)',
    aOff && none && sv[0] === true && +sv[1] === 6 && came && secs >= 5 && secs < 9.5, { aOff, none, sv, came, secs, why: came ? null : await J('({slot:unpromptedSlot(),free:ambFree(),rt:rtFree(),route:!!ui.route,on:G.on,offer:!!ph.querySelector(".rt-offer")})') });
  await R('ambHide();""');

  // ---------- [marks] the offer is an avoid box for Wall Life ----------
  // the visit's memory again: the pace held the palace's second offer within its gap (P10.7g's one pace)
  await R('stopSpeech();P.suggest=sgMemNew();ui.amb.seen={};' + freeSlot + 'ui.amb.w=null;rfsStand("ribeira_palace");""'); const oc = await until('!!ph.querySelector(".rt-amb")', 16000);
  const of = await J('(function(){LIFE.offB=null;var b=lifeOfferBoxes(),m=b[0];if(!m)return{n:0,came:' + oc + '};var c={x0:(m.x0+m.x1)/2-1,y0:(m.y0+m.y1)/2-1,x1:(m.x0+m.x1)/2+1,y1:(m.y0+m.y1)/2+1};return{n:b.length,k:lifeAvoidK(c,lifeAvoid({o:{p:null}}))}})()');
  ok('[marks] an offer by Azu over the wall (the ambient offer) is an avoid box: Wall Life fades out under it (the tram\'s yellow block)', of.n === 1 && of.k === 0, of);
  await R('ambHide();D.wall.routeRules.ambient.s=12;""');

  // ---------- [drop] ----------
  await fresh(); await startAt('ribeira_palace'); await until('ui.route&&ui.route.phase==="stop"&&G.on', 6000);
  const n0 = await J('ui.route.state.order.length'); await R('rtsEnd();""'); const dr = await until('ui.route&&(ui.route.phase==="link"||ui.route.choose)', 20000); await W(200);
  const dl = await J('[ui.route&&ui.route.choose?ui.route.choose.kind:"",ui.route?ui.route.state.order.length:0,!!ph.querySelector(\'[data-rtchoose="drop"]\')]');
  ok('[drop] the drop offer and the stops cap retired (call 143 h): the stop\'s end goes on, no drop offer, every stop still to play kept (' + n0 + ' -> ' + dl[1] + ')',
    dr && dl[0] !== 'drop' && !dl[2] && dl[1] === n0 - 1, { n0, dl });

  // ---------- [icons] ----------
  await fresh(); await R('D.wall.routes[0].who="open";if(!LAB.realLength)rtRealLength(true);""'); await startAt('twin_tower_church'); await until('ui.route&&ui.route.phase==="stop"&&G.on', 6000);
  await R('rtsEnd();""'); await until('ui.route&&ui.route.phase==="lead"', 20000); await R('ui.wstOpen=true;WST.html="";wstPaint();""'); await W(300);
  const ic = await J('[].map.call(ph.querySelectorAll(".wstrip .ws-bead"),function(b){var m=getComputedStyle(b).backgroundColor.match(/\\d+(\\.\\d+)?/g)||[0,0,0],l=(+m[0]*0.3+(+m[1])*0.59+(+m[2])*0.11)/255;return{t:b.textContent,svg:!!b.querySelector("svg.ts-icon"),l:Math.round(l*100)/100}})');
  ok('[icons] You, open: the strip\'s places not seen show their small icon on a light disc, the seen one its tick',
    ic.length === 4 && ic.filter(x => x.t === '\u2713' && !x.svg).length === 1 && ic.filter(x => x.svg).length === 3 && ic.filter(x => x.svg).every(x => x.l > 0.5), ic);
  await R('ui.wstOpen=false;D.wall.routes[0].who="azu";""');

  // ---------- [marks] the told place's name is an obstacle for the pointers ----------
  await fresh(); await startAt('arched_gate'); await until('ui.route&&ui.route.phase==="stop"&&G.on&&!!WORLD.told', 6000); await W(900);
  const tb = await J('(function(){var t=WORLD.told,lb=(WORLD.placed||[]).filter(function(q){return t&&q.id===t.id&&!q.hidden&&!q.off})[0],bx=ptrToldBoxes();var L=lb?{l:lb.x,t:lb.y,r:lb.x+lb.w,b:lb.y+lb.h}:null;var hit=[].filter.call(ph.querySelectorAll(".mn-ptr.placed:not([hidden])"),function(e){var r=phRect(e);return L&&r.l<L.r&&r.l+r.w>L.l&&r.t<L.b&&r.t+r.h>L.t}).length;return{label:!!L,has:!!L&&bx.some(function(b){return Math.abs(b.l-L.l)<1&&Math.abs(b.t-L.t)<1}),hit:hit}})()');
  ok('[marks] during a tour on the wall the told place\'s name is an obstacle: no pointer lies over it', tb.label && tb.has && tb.hit === 0, tb);
  } catch (e) { ok('the run finished: ' + e.message, false) }
  try { await R('rtEndRoute("t13d");wlClose("t13d");D.wall.routes[0].who="azu";D.wall.routes[0].type="list";D.wall.routeRules.ambient.on=true;D.wall.routeRules.ambient.s=12;if(LAB.realLength)rtRealLength(false);""') } catch (e) {}
  ok('No page errors', errs.length === 0, errs.slice(0, 4));
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
