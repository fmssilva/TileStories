// test12z (about 120 s): node tests/test12z.js -> PASS/FAIL per check. Round P10.2 (calls 121 c, e, f, 123 d; study _4.5 C2, T6, C6,
// _4.5.1 §4.2, §5): the wall strip (world/wall-strip.js), the moments at a stop's end and Skip (world/route-choices.js), a crowd
// (world/route-crowd.js), the time left, Deep's pace and the measured pace (world/wall-route.js), the route's events in the Lab's log,
// the review notes on P10.1, and the Lab's phone column (phone/lab-column.js, part 10), by real clicks, drags and keys.
// [scene]   the console's wt_time passes (the strip folded and open, Skip with Seen it and Later, Crowd in front, the time short: a stop
//           shrinks, then a named drop is offered; Deep's longer stop);
// [strip]   Settings › Wall mini-map Off (a real click): no strip during a route; Auto: the strip; the Mini's Rest (a real click): the
//           strip opens by itself and a real click on its band glides the photo there (the rest view's mover);
// [choices] Quick (6.0's Go on by itself): the stop's end goes straight to the link, no chips; Classic (Choices): Next along the wall
//           first and highlighted, Skip, another first, End here; a real click on End here ends the route warmly, then What next?;
// [editor]  Experiences › 6.0 › Routes: At each stop and When a stop is blocked; a real click on Ask at the bar's Classic writes the
//           Classic cell only; App › 1.1's visit lengths carry Stops at most and A stop's telling at most, which the planner reads;
// [log]     the Lab's log names route_started, route_stop, route_skipped, route_abandoned with its stop;
// [pace]    a real walk between two stops (Real length, a drag) is measured: the pace leaves 0.5 m/s;
// [review]  Real length keeps the arch model at its real size against the wall (under a tenth of the phone's height); the held route's
//           pointer pill keeps off Azu over the bar's ✦;
// [shell]   at 1366x768 and 1920x1080 the phone takes its column's width (call 153 b, which retired "the phone fits whole": the column
//           scrolls when the phone is taller, the column inside the window); the page never scrolls outside its panels (its scrollHeight
//           equals its clientHeight, round L2); the Preview sits at the Editor's top, above the tabs, and folds (a real click, kept across a
//           reload); a real drag of the column's handle resizes it (kept); the arrows, Ctrl+arrows and + over the phone move it.
// MUTATE=1 (or a list: strip, rest, choices, log, pace, model, shell, keys): no strip; no glide in the rest view; Choices never
//   shown; no log; no measured walk; the model at the plane's scale; the column not fitted; no keys. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['strip', 'rest', 'choices', 'log', 'pace', 'model', 'shell', 'keys'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  const until = async (cond, ms) => { const t0 = Date.now(); while (Date.now() - t0 < (ms || 30000)) { if (await R('!!(' + cond + ')')) return true; await W(150); } return false; };
  const mutate = async () => {
    if (MUT.includes('strip')) await R('wstOn=function(){return false};""');
    if (MUT.includes('rest')) await R('wstGlideTo=function(){};""');
    if (MUT.includes('choices')) await R('rtAtStopRule=function(){return"go"};""');
    if (MUT.includes('log')) await R('rtLog=function(){};""');
    if (MUT.includes('pace')) await R('rtWalkMeasured=function(R){R.walk0=null};""');
    if (MUT.includes('model')) await R('modelWallCm=function(){return D.wall.plane.pxcm};""');
    if (MUT.includes('shell')) await R('labColumnBox=function(){return null};deviceFrame();""');
    if (MUT.includes('keys')) await R('LABKEY_STEP.pan=0;LABKEY_STEP.turn=0;LABKEY_STEP.zoom=1;""'); };
  const load = async () => { await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
    await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t12z")}P.guide.mute=true;P.introSeen=true;setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);""'); await mutate(); };
  await p.goto(labUrl('#probe')); await load();
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const tap = async sel => { const c = await J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"nearest"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  const clickDoc = async sel => { const c = await J(`(function(){var e=document.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"nearest"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  const len = async l => R(`P.profile.length="${l}";emit("profileChanged","length");""`);
  const start = async () => { await R('rtEndRoute("t12z");if(G.on)stopTour();goScreen("explore",{stop:"closed"});renderPhone(false);""'); await tap('.xp [data-xproute="wall_tour"]'); return until('ui.route&&G.on&&ui.wt&&ui.route.i>=0', 8000) };
  const endStop = () => R('(function(){var st=D.tour.guideSteps.filter(function(s){return s.act==="end"}).pop();if(st)twStep(st.id)})();""');

  // ---------- [scene] ----------
  // the scene held to 90 s: a page that stops answering is named with its JavaScript's stack (the DevTools protocol's pause), never a silent hang
  const scn = await Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="wt_time"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 90000))]);
  if (scn === 'TIMEOUT') { const cdp = await p.context().newCDPSession(p); await cdp.send('Debugger.enable'); const pz = new Promise(r => cdp.once('Debugger.paused', r)); await cdp.send('Debugger.pause');
    const ev = await Promise.race([pz, new Promise(r => setTimeout(() => r(null), 15000))]); throw new Error('the scene did not answer in 90 s; the page at: ' + (ev ? ev.callFrames.slice(0, 10).map(f => f.functionName + ' @' + f.location.lineNumber).join(' < ') : 'no pause')) }
  ok('[scene] the console\'s wt_time passes: ' + (scn && scn.note), scn && scn.ok === true, scn);
  await R('goScreen("main",{stop:"closed"});renderPhone(false);""');

  // ---------- [log] (the scene's route, then an End here below) ----------
  const lg0 = await J('G.gd.log.filter(function(l){return l.what==="route"}).map(function(l){return l.why})');

  // ---------- [strip] ----------
  await clickDoc('[data-pt="reallen"]'); await R('window.scrollTo(0,0);""'); await W(300); await len('classic'); await R('rfsStand("ribeira_palace");""');
  await R('openOverlay("settings");renderPhone(true);""'); await W(400);
  await R('var v=ph.querySelector(".vset"),g=v&&v.querySelector(".vminimap");if(v&&g)v.scrollTop=Math.max(0,g.offsetTop-v.clientHeight/2);""'); await W(150);
  const offC = await tap('.vset [data-vpref="minimap|off"]'); await W(200); await R('setOverlay("settings",false);renderPhone(true);""');
  await start(); await W(800); const s0 = await J('[P.prefs.minimap,!!ph.querySelector(".wstrip")]');
  await R('openOverlay("settings");renderPhone(true);""'); await W(300); await R('var v=ph.querySelector(".vset"),g=v&&v.querySelector(".vminimap");if(v&&g)v.scrollTop=Math.max(0,g.offsetTop-v.clientHeight/2);""'); await W(150);
  await tap('.vset [data-vpref="minimap|auto"]'); await W(200); await R('setOverlay("settings",false);renderPhone(true);""');
  await start(); await W(800); const s1 = await J('[P.prefs.minimap,!!ph.querySelector(".wstrip .ws-bar"),ph.querySelectorAll(".wstrip .ws-mk").length]');
  ok('[strip] Settings › Wall mini-map Off (a real click): no strip during a route; Auto: the strip, folded, its beads and You as marks', offC && s0[0] === 'off' && !s0[1] && s1[0] === 'auto' && s1[1] && s1[2] >= 5, { offC, s0, s1 });
  const restB = await tap('.gdock [data-wt="rest"]'); await W(900);
  const r0 = await J('[!!ph.querySelector(".wstrip.is-open.is-rest"),ui.camX]');
  const band = await J('(function(){var e=ph.querySelector(".wstrip .ws-band");if(!e)return null;e.scrollIntoView({block:"nearest"});var q=e.getBoundingClientRect();return[q.left+q.width*0.95,q.top+q.height*0.85]})()');
  if (band) await p.mouse.click(band[0], band[1]); await W(1600); const r1 = await R('ui.camX');
  ok('[strip] the Mini\'s Rest (a real click): the strip opens by itself; a real click on its band\'s right end glides the photo there', restB && r0[0] && !!band && r1 > r0[1] + 0.05, { restB, r0, r1 });
  await R('if(ui.wt){ui.wt.restBtn=false;LAB.lowered=false;wtRestOff()}renderGuide();""');

  // ---------- [choices] ----------
  await len('quick'); await start(); await W(600); await endStop();
  const q1 = await until('ui.route&&(ui.route.phase==="link"||ui.route.choose)', 20000); const q2 = await J('[ui.route.phase,!!ui.route.choose,!!ph.querySelector(".rt-choices")]');
  ok('[choices] Quick (6.0\'s Go on by itself): the stop\'s end goes straight to the link, no chips', q1 && q2[0] === 'link' && !q2[1] && !q2[2], q2);
  await len('classic'); await R('rfsStand("ribeira_palace");""'); await start(); await W(600); await endStop();
  const c1 = await until('ui.route&&ui.route.choose', 20000); await W(300);
  const c2 = await J('(function(){var c=[].map.call(ph.querySelectorAll(".rt-choices .ts-chip"),function(e){return[e.dataset.rtc,e.textContent,e.className.indexOf("on")>=0||e.getAttribute("aria-pressed")==="true"]});return{c:c,said:G.tpText}})()');
  // round P10.7g: a suggestion near the stop may add its own chip second (Add <place>? · about N min, Settings › The guide › Suggestions)
  const c3 = c2.c.filter(x => x[0] !== 'add'), addAt = c2.c.findIndex(x => x[0] === 'add');
  ok('[choices] Classic (Choices): Next along the wall first and highlighted, then (a suggestion\'s Add, when one is near) Skip, another first, End here; Azu asked warmly (never "Now")',
    c1 && c3.length === 4 && c2.c[0][0] === 'next' && c2.c[0][2] && c3.map(x => x[0]).join() === 'next,skip,jump,end' && (addAt < 0 || addAt === 1) && !/^Now\b/.test(c2.said), c2);
  const eh = await tap('.rt-choices [data-rtc="end"]'); const e1 = await until('!ui.route&&ui.wt&&ui.wt.end', 12000);
  const lg1 = await J('G.gd.log.filter(function(l){return l.what==="route"}).map(function(l){return l.why})');
  ok('[choices] a real click on End here: the route ends warmly ("well done"), then What next?', eh && e1 && lg1.some(x => /^route_abandoned · .* · End here at The Ribeira Palace/.test(x)), { eh, e1, last: lg1.slice(-2) });
  await R('if(G.on)stopTour();wtEnd();goScreen("main",{stop:"closed"});renderPhone(false);""');

  // ---------- [log] ----------
  const has = k => lg0.concat(lg1).some(x => x.indexOf(k + ' · ') === 0);
  ok('[log] the Lab\'s log names route_started, route_stop, route_skipped (Seen it, Later), route_abandoned with its stop',
    has('route_started') && has('route_stop') && lg0.some(x => /^route_skipped · .*\(Seen it\)/.test(x)) && lg0.some(x => /^route_skipped · .*\(Later\)/.test(x)) && has('route_abandoned'), lg0.concat(lg1).slice(-12));

  // ---------- [editor] ----------
  await R('ui.tab="exp";ui.level=1;ui.op={"exp:shared":true,"n:6.0":true};renderEditor();""'); await W(400);
  const ed0 = await J('(function(){var it=ed.querySelector(\'[data-fo="exp:shared"]\');return it?[].map.call(it.querySelectorAll(".row > label"),function(l){return l.textContent}):[]})()');
  await R('ui.scopeBar=Object.assign({},ui.scopeBar||{},{length:"classic"});""');
  const askC = await clickDoc('#ed [data-set="@D.wall.routeRules.atStop"][data-v="ask"]'); await W(300);
  const cells = await J('[pv("D.wall.routeRules.atStop",Object.assign(scopeNow(),{length:"classic"})),pv("D.wall.routeRules.atStop",Object.assign(scopeNow(),{length:"quick"}))]');
  await R('undo();renderEditor();""');
  await R('ui.tab="app";ui.level=1;ui.op={"ap:prof":true,"ap:time":true,"len:deep":true};renderEditor();""'); await W(400);
  const ed1 = await J('(function(){var it=ed.querySelector(\'[data-fo="len:deep"]\');return it?[].map.call(it.querySelectorAll(".row > label"),function(l){return l.textContent}):[]})()');
  // round P10.7t (call 143 h): Stops at most and A stop's telling at most retired (no budget, no cap); 1.1's Depth rows are read instead
  const pc = await J('(function(){var a=depthOf("deep");D.app.times.deep.places=2;var b=depthOf("deep");D.app.times.deep.places=0;return[a.th,a.rankPrep,b.rankPrep,depthOf("quick").imp]})()');
  ok('[editor] Experiences › 6.0 › Routes: At each stop and When a stop is blocked; a real click on Ask writes the bar\'s visit length\'s cell only',
    ed0.some(x => /^At each stop/.test(x)) && ed0.some(x => /^When a stop is blocked/.test(x)) && askC && cells[0] === 'ask' && cells[1] === 'go', { ed0, askC, cells });
  ok('[editor] App › 1.1 › Deep: Tells (importance 1-10) and Places, which the Depth reads (every level; ranks 1-3 when set to 2 with one level prepared; Quick\'s cards keep 1-5); no Stops at most nor telling at most (call 143 h)',
    ed1.some(x => /^Tells/.test(x)) && ed1.some(x => /^Places/.test(x)) && !ed1.some(x => /^Stops at most|^A stop's telling at most/.test(x)) && pc[0] === 10 && pc[1] === 99 && pc[2] === 3 && pc[3] === 5, { ed1, pc });

  // ---------- [pace] ----------
  await len('quick'); await R('ui.rtWalks=[];rfsStand("ribeira_palace");""'); await start(); await W(600); await endStop();
  await until('ui.route&&ui.route.phase==="link"', 20000); await W(400);
  const nx = await R('ui.route.stops[ui.route.next].place'); await R('rfsStand(' + JSON.stringify(nx) + ');""');
  await until('ui.route&&ui.route.phase==="stop"&&ui.route.i>=0&&ui.route.stops[ui.route.i].place===' + JSON.stringify(nx), 12000);
  const pw = await J('[ui.rtWalks.length,rtPaceNow()]');
  ok('[pace] a real walk between two stops (Real length, a drag) is measured: one walk, the pace no longer 0.5 m/s', pw[0] === 1 && pw[1] !== 0.5, pw);

  // ---------- [review] ----------
  const md = await J('(function(){var c=ph.querySelector(\'[data-m3dwall="ribeira_palace"]\');return c?[c.offsetHeight,ph.offsetHeight]:null})()');
  await R('rtEndRoute("t12z");if(G.on)stopTour();rfsStand("ribeira_palace");""'); await W(300);
  const md2 = await J('(function(){var c=ph.querySelector(\'[data-m3dwall="ribeira_palace"]\');return c?[c.offsetHeight,ph.offsetHeight]:null})()');
  ok('[review] Real length keeps the arch model at its real size against the wall (under a tenth of the phone\'s height)', !!md2 && md2[0] < md2[1] / 10, { md, md2 });
  await start(); await W(600); await R('rfsMid();""'); await W(300); await R('rfsStand("castle_hill");""'); await W(300);
  // the Castle Hill sits at the wall's edge, under the route's next-stop pills (wt-frow) on the right: the touch goes to the wall itself there
  await R('(function(){var p=placeById("castle_hill"),P=worldToScreen(p.pos.x,p.pos.y),r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth,o={bubbles:true,cancelable:true,composed:true,pointerId:53,pointerType:"touch",isPrimary:true,clientX:r.left+P.x*q,clientY:r.top+P.y*q},el=document.getElementById("camera")||ph;el.dispatchEvent(new PointerEvent("pointerdown",o));el.dispatchEvent(new PointerEvent("pointerup",o));el.dispatchEvent(new MouseEvent("click",o))})();""');
  await until('!!ui.routeHeld&&ui.tap', 3000); await R('tapClose();goScreen("main",{stop:"closed"});renderPhone(false);""'); await until('!!ph.querySelector(".rt-offer")', 5000);
  await R('LAB.rtClock+=9000;rtResumeTick();""'); await W(900);
  const pz = await J('(function(){var nx=routeNext(ui.routeHeld.state),e=ph.querySelector(\'.mn-ptr[data-mainptr="\'+nx+\'"]\'),g=ph.querySelector(".gbtn-wrap");if(!e||!g)return{e:!!e,g:!!g};var a=e.getBoundingClientRect(),c=g.getBoundingClientRect();return{over:a.left<c.right&&a.right>c.left&&a.top<c.bottom&&a.bottom>c.top,a:[a.left,a.top,a.right,a.bottom],c:[c.left,c.top,c.right,c.bottom]}})()');
  ok('[review] the held route\'s pointer pill keeps off Azu over the bar\'s ✦', pz.over === false, pz);
  await R('rtEndRoute("t12z");LAB.rtClock=0;""'); await clickDoc('[data-pt="reallen"]'); await W(300);

  // ---------- [shell] ----------
  const shell = [];
  for (const [w, h] of [[1366, 768], [1920, 1080]]) {
    await p.setViewportSize({ width: w, height: h }); await W(700); await R('renderPhone(false);""'); await W(300);
    // the column scrolled to its end: the bar under the phone comes into view (the column scrolls)
    shell.push(await J('(function(){var se=document.querySelector(".grid .stagebg"),a=ph.getBoundingClientRect(),s=se.getBoundingClientRect(),pv=document.getElementById("labpv"),tb=document.querySelector(".ed .utabs"),o={ph:[a.left,a.top,a.right,a.bottom],st:[s.left,s.top,s.right,s.bottom],H:innerHeight,page:Math.max(document.documentElement.scrollHeight,document.body.scrollHeight),pagec:innerHeight,sh:se.scrollHeight,ch:se.clientHeight,pvInEd:!!(pv&&pv.closest(".ed")),pvAbove:!!(pv&&tb&&pv.getBoundingClientRect().bottom<=tb.getBoundingClientRect().top+1)};return o})()'));
  }
  // the column's width (the default 416 px: the 390 px phone at exactly scale 1, inside the stage), the bar under it; a phone taller than
  // the column scrolls in it: the column itself stays inside the window (it is the column that scrolls, not a phone hung below the
  // window), and scrolled to its end the bar shows inside the column
  const fitOk = s => s.ph[0] >= s.st[0] - 1 && s.ph[2] <= s.st[2] + 1 && Math.abs((s.ph[2] - s.ph[0]) - 390) <= 0.5 && s.ph[1] >= s.st[1] - 1 && s.st[3] <= s.H + 1 &&
    s.page <= s.pagec && s.pvInEd && s.pvAbove;
  ok('[shell] at 1366x768 and 1920x1080 the phone takes its column\'s width (390 px at the default, scale 1); the page never scrolls outside its panels (scrollHeight = clientHeight); the Preview at the Editor\'s top, above the tabs; where the phone is taller than the window its column (inside the window) scrolls (call 153 b)', shell.every(fitOk) && shell[0].sh > shell[0].ch, shell);
  // the Preview opens under #probe (the tests' handle); a real click folds it, kept across a reload; a click opens it again
  const pvOpen = () => J('[document.getElementById("labpv").classList.contains("open"),getComputedStyle(document.getElementById("ptool")).display]');
  const f0 = await pvOpen(); const fold = await clickDoc('#labpvhead'); await W(300); const f1 = await pvOpen();
  await p.reload(); await load(); const f2 = await pvOpen();
  await clickDoc('#labpvhead'); await W(300); const f3 = await pvOpen();
  ok('[shell] the Preview folds by a real click on its head, kept across a reload; a click opens it again', f0[0] && fold && !f1[0] && f1[1] === 'none' && !f2[0] && f3[0] && f3[1] !== 'none', { f0, fold, f1, f2, f3 });
  await R('window.scrollTo(0,0);""'); await W(200);
  const g0 = await J('(function(){var v=document.querySelector(".grid .view").getBoundingClientRect(),g=document.querySelector(".lab-colgrip").getBoundingClientRect();return[v.width,g.left+g.width/2,g.top+80]})()');
  await p.mouse.move(g0[1], g0[2]); await p.mouse.down(); await p.mouse.move(g0[1] + 100, g0[2], { steps: 5 }); await p.mouse.up(); await W(400);
  const g1 = await J('[document.querySelector(".grid .view").getBoundingClientRect().width,(function(){try{return localStorage.getItem("tilestories.lab.column.w")}catch(e){return null}})()]');
  ok('[shell] a real drag of the column\'s handle resizes it by the drag (kept in the browser)', Math.abs(g1[0] - g0[0] - 100) < 6 && +g1[1] > 0, { g0, g1 });
  await R('try{localStorage.removeItem("tilestories.lab.column.w")}catch(e){}LAB.colW=0;renderPhone(false);""');
  await R('setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);""'); await W(300);
  const pc2 = await J('(function(){var q=ph.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()'); await p.mouse.move(pc2[0], pc2[1]);
  const k0 = await J('[ui.camX,ui.camYaw,ui.camZoom]'); await p.keyboard.press('ArrowRight'); await p.keyboard.press('Control+ArrowRight'); await p.keyboard.press('+'); await W(200);
  const k1 = await J('[ui.camX,ui.camYaw,ui.camZoom]');
  ok('[shell] with the pointer over the phone: the arrow pans, Ctrl+arrow turns, + zooms (real keys)', k1[0] > k0[0] && k1[1] > k0[1] && k1[2] > k0[2], { k0, k1 });
  } catch (e) { fails++; console.log('FAIL crashed: ' + e.message.split('\n').slice(0, 6).join('\n')); if (/did not answer/.test(e.message)) { await b.close(); process.exit(1) } }
  try { await p.evaluate(() => { try { localStorage.removeItem('tilestories.lab.column.w'); localStorage.removeItem('tilestories.lab.column.bar') } catch (e) {} }) } catch (e) {}
  ok('No page errors', errs.length === 0, errs.slice(0, 4));
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
