// test12x (about 150 s): node tests/test12x.js -> PASS/FAIL per check. Round P10.1 (call 121, study _4.5.1 §4, §8): the flexible route's
// runner (world/wall-route.js), its interruption and resume (world/route-resume.js) and the way along the wall (world/route-way.js), by
// real clicks and drags, as a visitor (and the developer's Lab tools) plays it.
// [start]    the preview bar's Real length (a real click: 22.5 m, one section a frame); a real drag stands the visitor by the palace; a
//            real tap on Explore's row starts the route there: the palace, the gate just behind, then right (2, 1, 3, 4); its start line
//            says so (no "Now"); the line and its four beads are drawn on the wall's canvas (its pixels at the first bead);
//            From the beginning is on the balloon;
// [begin]    a real tap on From the beginning: the plan from the gate (1, 2, 3, 4), its own start line;
// [far]      a link's edge pointer says the distance ("→ N m") with Real length (a verified stand-in); without it, on an unverified
//            scale, no distance; Places › 3.1's scale Verified shows it again;
// [draw]     a new plan draws in (follow); Reduce Motion: drawn at once;
// [reload]   a real reload mid-stop: Explore's row and the ✦ menu offer "Continue the tour (stop n of 4)"; a real tap continues it, the
//            stop it cut starting with "Where we were: …";
// [editor]   Experiences › 6.1: the Order row (Flexible · from Type: List), each stop's Role in place (a real click on Finale writes it,
//            one Undo step), the From here line, Try from here (a real click: the route from where the preview stands, the Finale last);
// [scene]    the console's wt_flex passes (Real length, the middle, another card and Continue at the sentence, a jump by a marker with the
//            line changed and no "recalculating", a pause past 2 min and Continue with the recap, the next visit, a changed route).
// MUTATE=1 (or a list: plan, detour, offer, save, far): the route always starts at its first stop; a detour ends the route; no offer
//   after a detour; nothing saved; no distance. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['plan', 'detour', 'offer', 'save', 'far'] : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now();
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  const until = async (cond, ms) => { const t0 = Date.now(); while (Date.now() - t0 < (ms || 30000)) { if (await R('!!(' + cond + ')')) return true; await W(150); } return false; };
  const load = async () => { await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
    await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t12x")}P.guide.mute=true;P.introSeen=true;setWall("lisbon");P.profile.length="quick";emit("profileChanged","length");goScreen("main",{stop:"closed"});renderPhone(false);""');
    if (MUT.includes('plan')) { await R('var _rh=rtHere;rtHere=function(){return null};""'); }
    if (MUT.includes('detour')) { await R('rtSuspend=function(){rtEndRoute("mutated")};""'); }
    if (MUT.includes('offer')) { await R('rtOfferShow=function(){};""'); }
    if (MUT.includes('save')) { await R('rtSave=function(){};""'); }
    if (MUT.includes('far')) { await R('wallFar=function(){return""};""'); } };
  await p.goto(labUrl('#probe')); await load();
  MUT.forEach(m => console.log('MUTATION: ' + { plan: 'the route always starts at its first stop (no position)', detour: 'a detour ends the route', offer: 'no offer after a detour', save: 'nothing saved', far: 'no distance' }[m]));
  // a real tap on the phone (the element's centre); a real click anywhere on the page; a real drag of the wall bringing a place to the middle
  const tap = async sel => { const c = await J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  const clickDoc = async sel => { const c = await J(`(function(){var e=document.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"nearest"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  // the Lab's drag of the wall (the developer's own: world/route-scenes.js rfsStand, twDrag's pointer events) stands the visitor in front of a place
  const stand = async id => { await R('rfsStand(' + JSON.stringify(id) + ');""'); await W(400) };
  const explore = async () => { await R('if(G.on)stopTour();goScreen("explore",{stop:"closed"});renderPhone(false);""'); return tap('.xp [data-xproute="wall_tour"]') };
  const endStop = () => R('(function(){var st=D.tour.guideSteps.filter(function(s){return s.act==="end"}).pop();if(st)twStep(st.id)})();""');

  // ---------- [scene] ----------
  const scn = await J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="wt_flex"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note,answer:r.answer}})})()');
  ok('[scene] the console\'s wt_flex passes: ' + (scn && scn.note), scn && scn.ok === true, scn);
  await R('goScreen("main",{stop:"closed"});renderPhone(false);""');

  // ---------- [start] ----------
  const rl = await clickDoc('[data-pt="reallen"]'); await W(400);
  await stand('ribeira_palace'); const here = await J('rtHere()');
  await explore(); await until('ui.route&&G.on&&ui.wt&&ui.route.i>=0', 8000); await W(900);
  const s0 = await J('(function(){var R=ui.route,b=WAY.beads[0],P=b?worldToScreen(b.x,b.y):null;return{real:LAB.realLength,order:R.state.order,why:R.state.why,entry:R.entry,beads:WAY.beads.map(function(x){return x.id}),alpha:P?(function(){var c=document.getElementById("world"),q=c.width/ph.offsetWidth,d=c.getContext("2d").getImageData(Math.round(P.x*q)-2,Math.round(P.y*q)-2,5,5).data,m=0;for(var i=3;i<d.length;i+=4)m=Math.max(m,d[i]);return m/255})():-1,chip:!!ph.querySelector(\'.wt-ball [data-rt="fromstart"]\')}})()');
  ok('[start] Real length (a real click on the preview bar), the visitor stood by the palace (a real drag), Explore\'s row: the palace, the gate just behind, then right (2, 1, 3, 4)',
    rl && s0.real && here > 12.5 && here < 15.5 && s0.order.join() === 'ribeira_palace,arched_gate,twin_tower_church,domed_church' && s0.why === 'nearer end first', { rl, here, s0 });
  ok('[start] the start line says where it starts and what is behind, warmly (the palace here, the gate just behind, then right; never "Now")',
    /Ribeira Palace/.test(s0.entry) && /Arched gate/.test(s0.entry) && /behind/.test(s0.entry) && /right/.test(s0.entry) && !/^Now\b/.test(s0.entry), s0.entry);
  ok('[start] the route line and its four beads are drawn on the wall (pixels at the first bead); From the beginning on the balloon', s0.beads.length === 4 && s0.alpha > 0.3 && s0.chip, s0);

  // ---------- [begin] ----------
  const bg = await tap('.wt-ball [data-rt="fromstart"]'); await until('ui.route&&ui.route.from==="start"&&G.on', 5000);
  const s1 = await J('(function(){var R=ui.route;return{order:R.state.order,entry:R.entry,first:TXT("rt_from_start").split("{0}")[0]}})()');
  ok('[begin] a real tap on From the beginning: the plan from the gate (1, 2, 3, 4), its own start line', bg && s1.order.join() === 'arched_gate,ribeira_palace,twin_tower_church,domed_church' && s1.entry.indexOf(s1.first.trim()) === 0, s1);

  // ---------- [far] ----------
  await stand('arched_gate'); await endStop(); await until('ui.route&&ui.route.phase==="link"', 25000); await W(400);
    const f1 = await J('[ui.wt&&ui.wt.link&&ui.wt.link.far,(ph.querySelector(".wt-dock .wt-dockfar")||ph.querySelector(".wt-ball .wt-ballfar")||{}).textContent||""]');
  await R('rtRealLength(false);""'); await W(300); const f2 = await J('[rtWall().verified,ui.wt&&ui.wt.link&&ui.wt.link.far]');
  await R('ui.tab="places";ui.level=9;ui.op={};renderEditor();""'); await W(300); const sc = await clickDoc('#ed [data-set="@D.wall.scaleOk"][data-v="true"]'); await W(400);
  const f3 = await J('[rtWall().verified,wallFar("domed_church")]');
  ok('[far] a link\'s edge pointer says the distance with Real length ("→ N m"); unverified (Real length off), none; Places › 3.1\'s scale Verified (a real click) shows it again',
    /^[→←] \d+ m$/.test(f1[0] || '') && f1[1] === f1[0] && f2[0] === false && !f2[1] && sc && f3[0] === true && /^[→←] \d+ m$/.test(f3[1] || ''), { f1, f2, sc, f3 });
  await R('undo();rtRealLength(true);""'); await W(300);

  // ---------- [draw] ----------
  await R('rtEndRoute("t12x");if(G.on)stopTour();""'); await W(300); await stand('ribeira_palace');
  await explore(); await until('ui.route&&G.on', 8000); await W(60); const d1 = await R('WAY.at');
  await R('rtEndRoute("t12x");if(G.on)stopTour();P.profile.motion="reduced";LAB.phone.reduce=true;applyTokens();emit("profileChanged","motion");""');
  await explore(); await until('ui.route&&G.on', 8000); await W(60); const d2 = await R('WAY.at');
  await R('rtEndRoute("t12x");if(G.on)stopTour();P.profile.motion="phone";LAB.phone.reduce=false;applyTokens();emit("profileChanged","motion");""');
  ok('[draw] a new plan draws in along the wall (follow: under 1 just after the start); Reduce Motion: drawn at once (1)', d1 < 1 && d2 === 1, { d1, d2 });

  // ---------- [reload] ----------
  await R('D.wall.routes.forEach(function(r){rtDrop(r.id)});""'); await stand('ribeira_palace'); await explore(); await until('ui.route&&G.on&&ui.route.i>=0', 8000); await W(600);
  await R('(function(){var st=D.tour.guideSteps,j=Math.max(1,Math.floor(st.length/2));if(st[j]&&st[j].act==="end")j--;twStep(st[j].id)})();""'); await W(700);
  const cutAt = await J('[D.tour.guideSteps[G.i].id,ui.route.stops[ui.route.i].place]');
  await p.reload(); await load(); await clickDoc('[data-pt="reallen"]'); await W(400); await stand(cutAt[1]);
  await R('goScreen("explore",{stop:"closed"});renderPhone(false);""'); await W(300);
  const rw = await J('(function(){var r=ph.querySelector(\'.xp [data-xproute="wall_tour"]\');return r?[r.textContent,!!r.dataset.xpcont]:null})()');
  await R('goScreen("main",{stop:"closed"});renderPhone(false);fabLayer();""'); await W(300); await tap('.gbtn-wrap:not(.intour) .gbtn'); await W(400);
  const mn = await J('[(ph.querySelector(\'[data-gbgo="rt_cont"]\')||{}).textContent||"",(ph.querySelector(\'[data-gbgo="rt_again"]\')||{}).textContent||""]');
  await R('gbMenu(false);""'); await R('goScreen("explore",{stop:"closed"});renderPhone(false);""'); await tap('.xp [data-xproute="wall_tour"]'); await until('ui.route&&G.on&&ui.route.phase==="stop"', 8000); await W(300);
  const rc = await J('(function(){var R=ui.route;return{place:R.stops[R.i].place,resumed:R.resumed,acts:D.tour.guideSteps.map(function(s){return s.act}),at:D.tour.guideSteps[G.i]&&D.tour.guideSteps[G.i].act}})()');
  ok('[reload] after a real reload mid-stop, Explore\'s row and the ✦ menu offer "Continue the tour (stop n of 4)" (and Start again)', !!rw && rw[1] && /Continue the tour \(stop \d of 4\)/.test(rw[0]) && /Continue the tour \(stop \d of 4\)/.test(mn[0]) && /Start again/.test(mn[1]), { rw, mn });
  ok('[reload] a real tap continues it: the stop it cut, starting with "Where we were: …" (an earlier visit)', rc.place === cutAt[1] && rc.resumed === 'recap' && rc.acts.indexOf('recap') >= 0, { cutAt, rc });
  await R('rtEndRoute("t12x");if(G.on)stopTour();""');

  // ---------- [editor] ----------
  await R('ui.tab="exp";ui.level=1;ui.op={"route:wall_tour":true,"n:6.1":true};renderEditor();""'); await W(400);
  const e1 = await J('(function(){var it=ed.querySelector(\'[data-fo="route:wall_tour"]\'),rows=it?[].map.call(it.querySelectorAll(".row"),function(r){var l=r.querySelector("label");return[l?l.textContent:"",r.textContent]}):[];var g=function(n){var r=rows.filter(function(x){return x[0].indexOf(n)===0})[0];return r?r[1]:""};return{order:g("Order"),from:g("From here"),roles:it?it.querySelectorAll(\'[data-set^="@D.wall.routes.0.roles."]\').length:0,tryHere:!!(it&&it.querySelector("[data-rthere]"))}})()');
  const u0 = await R('(D.wall.routes[0].roles||{}).ribeira_palace||""'); const rc1 = await clickDoc('#ed [data-set="@D.wall.routes.0.roles.ribeira_palace"][data-v="finale"]'); await W(300);
  const u1 = await R('D.wall.routes[0].roles.ribeira_palace'); await R('undo();renderEditor();""'); await W(300); const u2 = await R('(D.wall.routes[0].roles||{}).ribeira_palace||""');
  await clickDoc('#ed [data-set="@D.wall.routes.0.roles.ribeira_palace"][data-v="finale"]'); await W(300);
  await stand('twin_tower_church'); await clickDoc('#ed [data-rthere]'); await until('ui.route&&G.on', 8000); await W(300);
  const e2 = await J('[ui.route.state.order,ui.route.why]');
  await R('rtEndRoute("t12x");if(G.on)stopTour();undo();""'); await W(300);
  ok('[editor] 6.1: the Order row (Flexible · from Type: List), the From here line, each stop\'s Role in place (4), Try from here',
    /^OrderFlexible · from Type: List/.test(e1.order) && /From here/.test(e1.from) && /Ribeira Palace|Arched gate/.test(e1.from) && e1.roles === 16 && e1.tryHere, e1);
  ok('[editor] a real click on the palace\'s Finale writes it (one Undo step back); Try from here (a real click) plays from where the preview stands, the Finale last',
    u0 === '' && rc1 && u1 === 'finale' && e2[0][e2[0].length - 1] === 'ribeira_palace' && e2[0][0] !== 'ribeira_palace' && u2 === '', { u0, u1, e2, u2 });

  } catch (e) { fails++; console.log('FAIL crashed: ' + e.message.split('\n').slice(0, 6).join('\n')); }
  ok('No page errors', errs.length === 0, errs.slice(0, 4));
  await b.close();
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + ' (' + Math.round((Date.now() - T0) / 1000) + ' s)');
  process.exit(fails ? 1 : 0);
})();
