// test13t (about 3 min): node tests/test13t.js -> PASS/FAIL per check. Round P10.7d (calls 141 a, 143 a, f-h, j, 156; study _4.6 S5-S7,
// §5.5, _4.6.1 V1, V5-V7, §6.5): Go, your own route, the time panel and the time left, on the long wall, by real clicks and keys where the
// visitor presses them.
// [scene]  the console's fs_go, fs_reorder, vt_panel and vt_left pass (My list's planner's order, its line and Go; the drag, Move down and
//          Let the guide order it; the wall tour's panel, a place out, the slider at about 4 min and Go; at the second stop less time for the
//          places to come only, the notice once, Change the time);
// [pill]   Main AR's My list pill (a real click) opens the sheet over the wall, the line drawn on the wall in the sheet's order; a row's
//          Move up reached by the keyboard (Tab to it, Enter) keeps the visitor's order; I'll explore them myself (a real click) starts
//          it as You, open;
// [panel]  Explore › Tours' clock (a real click): Quick (a real click) puts the time on Quick's notch and Azu's word; the slider's track
//          dragged by the mouse moves the notch and its finish time; ArrowLeft on the slider one notch less (aria-valuetext says the
//          minutes); a place chip clicked out turns transparent and dashed, and the last place in cannot go (Azu says so);
// [fun]    Fun: two big buttons, no slider; A bit more (a real click) moves one minute's worth, at least one block;
// [take]   On tap's Take me there (enabled, a real click) far from the place: the lead to it (Azu's way line, the place named), and on
//          arrival (the place held in view) its tour begins;
// [left]   during a tour the Mini's Stops head says the time left and its finish time, the start balloon its Change the time;
// [lines]  the new voice lines registered: Your route's starts, Take me there, the visitor's order, Let the guide order it, Make it mine,
//          less and more time left, the notice; each in EN and PT, Fun and Expert;
// [editor] Experiences › 6.1's read-only item "Your own route (the visitor's)" with its rows (the list still counts 1 route); 6.0 ›
//          Routes' "The visitor's time" passive line.
// MUTATE=1 (or a list: order, bar, slider, fun, take): a move keeps the plan's order; the place bar ignores a tap; the slider ignores the
// drag; Fun's buttons do nothing; Take me there does nothing. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['order', 'bar', 'slider', 'fun', 'take'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', { wall: 'long' })); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t13t")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("length","classic","settings");P.profile.audience="expert";emit("profileChanged","audience");D.wall.scaleOk=true;goScreen("main",{stop:"closed"});renderAll(true);""');
  if (MUT.includes('order')) await R('mineMove=function(){minePaint()};""');
  if (MUT.includes('bar')) await R('vtToggle=function(){};""');
  if (MUT.includes('slider')) await R('vtNotch=function(){};""');
  if (MUT.includes('fun')) await R('vtFunStep=function(){};""');
  if (MUT.includes('take')) await R('mineGo=function(){return false};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const click = async (sel, ms) => { const l = p.locator(sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(ms || 300); return true };
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 150000))]);
  const fresh = () => R('rtEndRoute("t13t");if(G.on)stopTour();vtSheetClose(true);mineSheetClose(true);rtLeadHide();vtOverHide();tapClose();findReset();P.routeTime={};P.myRoute={order:"plan",ids:[],roles:{}};P.favourites=[];ui.mine.said="";ui.vt.said="";if(P.profile.audience!=="expert"){P.profile.audience="expert";emit("profileChanged","audience")}goScreen("main",{stop:"closed"});renderAll(true);""');

  // ---------- [scene] ----------
  for (const id of ['fs_go', 'fs_reorder', 'vt_panel', 'vt_left']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await fresh(); await W(300) }

  // ---------- [pill] ----------
  await R('P.favourites=["domed_church","ribeira_palace","twin_tower_church"];emit("favourites.changed");rfsStand("castle_hill");renderAll(true);""'); await W(400);
  const opened = await click('.mn-search [data-mine="open"]', 500);
  const s0 = await J('[[].map.call(ph.querySelectorAll(".mine-sheet [data-mineplace]"),function(e){return e.dataset.mineplace}),rtWayState()?rtWayState().R.state.order:null,minePlan().order]');
  ok('[pill] My list\'s pill (a real click) opens the sheet over the wall in the planner\'s order, the line on the wall in the same order', opened && s0[0].length === 3 && s0[0].join() === s0[2].join() && s0[1] && s0[1].join() === s0[0].join(), s0);
  await R('var b=ph.querySelector(\'.mine-sheet [data-mine="up"][data-minei="2"]\');if(b)b.focus();""'); await p.keyboard.press('Enter'); await W(400);
  const s1 = await J('[P.myRoute.order,[].map.call(ph.querySelectorAll(".mine-sheet [data-mineplace]"),function(e){return e.dataset.mineplace})]');
  ok('[pill] the last row\'s Move up, reached by the keyboard (focused, Enter), moves it one place and keeps the visitor\'s order', s1[0] === 'mine' && s1[1][1] === s0[0][2] && s1[1][2] === s0[0][1], s1);
  const self = await click('.mine-sheet [data-mine="self"]', 800);
  const s2 = await J('[ui.route&&ui.route.id,ui.route&&rtRoute(ui.route.id).who,ui.route&&ui.route.phase,routeKind(rtRoute("mine"))]');
  ok('[pill] I\'ll explore them myself (a real click) starts Your route as You, open (the visitor leads)', self && s2[0] === 'mine' && s2[1] === 'open' && s2[2] === 'lead', s2);
  await fresh();

  // ---------- [panel] ----------
  await R('goScreen("explore",{stop:"closed"});renderPhone(false);""'); await W(300);
  const sheet = await click('[data-xproute="wall_tour"] [data-vtopen]', 500);
  await click('.vt-sheet [data-vt="lvl|quick"]', 400);
  const q = await J('(function(){var M=vtModel("wall_tour");return{k:M.k,quick:M.plan.levels.notch.quick,said:ui.vt.said,sel:(ph.querySelector(".vt-levels")||{dataset:{}}).dataset.vtlevel}})()');
  ok('[panel] Explore › Tours\' clock (a real click) opens the sheet; Quick (a real click) puts the time on Quick\'s notch with Azu\'s word', sheet && q.k === q.quick && q.sel === 'quick' && q.said === await R('TXT("vt_say_quick")'), q);
  const tr = await p.locator('.vt-sheet [data-vtslide]').boundingBox(), n = await R('vtModel("wall_tour").ns.length');
  await p.mouse.move(tr.x + tr.width * q.k / (n - 1), tr.y + tr.height / 2); await p.mouse.down(); await p.mouse.move(tr.x + tr.width * 0.9, tr.y + tr.height / 2, { steps: 8 }); await p.mouse.up(); await W(400);
  const d1 = await J('(function(){var M=vtModel("wall_tour");return{k:M.k,time:(ph.querySelector(".vt-sheet [data-vttime]")||{}).textContent||""}})()');
  ok('[panel] the slider\'s track dragged by the mouse moves the notch (' + q.k + ' -> ' + d1.k + ', ' + d1.time + ')', d1.k > q.k + 5 && /until/.test(d1.time), d1);
  await R('var s=ph.querySelector(".vt-sheet [data-vtslide]");if(s)s.focus();""'); await p.keyboard.press('ArrowLeft'); await W(400);
  const d2 = await J('(function(){var M=vtModel("wall_tour"),s=ph.querySelector(".vt-sheet [data-vtslide]");return{k:M.k,vt:s?s.getAttribute("aria-valuetext"):"",now:s?s.getAttribute("aria-valuenow"):""}})()');
  ok('[panel] ArrowLeft on the slider: one notch less; its aria-valuetext says the minutes and what it keeps', d2.k === d1.k - 1 && +d2.now === d2.k && /min/.test(d2.vt) && /parts/.test(d2.vt), d2);
  const ids = await J('vtModel("wall_tour").bar');
  await click('.vt-sheet [data-vt="place|' + ids[ids.length - 1] + '"]', 400);
  const o1 = await J('(function(){var c=ph.querySelector(\'.vt-sheet [data-vt="place|' + ids[ids.length - 1] + '"]\'),cs=c?getComputedStyle(c):null;return{out:vtModel("wall_tour").out,op:cs?+cs.opacity:1,ol:cs?cs.outlineStyle:"",pressed:c?c.getAttribute("aria-checked"):""}})()');
  ok('[panel] a place chip clicked out turns transparent and dashed (not by opacity alone), unchecked', o1.out.indexOf(ids[ids.length - 1]) >= 0 && o1.op < 0.6 && o1.ol === 'dashed' && o1.pressed === 'false', o1);
  for (const id of ids.slice(1, -1)) await click('.vt-sheet [data-vt="place|' + id + '"]', 300);
  // the last place in is aria-disabled: Playwright's click waits for an enabled control, so the tap is forced, as a finger's tap is
  await p.locator('.vt-sheet [data-vt="place|' + ids[0] + '"]').click({ force: true }); await W(300);
  const o2 = await J('[vtModel("wall_tour").out.length,ui.vt.said,(ph.querySelector(\'.vt-sheet [data-vt="place|' + ids[0] + '"]\')||{getAttribute:function(){return""}}).getAttribute("aria-disabled")]');
  ok('[panel] the last place in cannot go out: Azu says so and its chip is disabled', o2[0] === ids.length - 1 && o2[1] === await R('TXT("vt_say_last")') && o2[2] === 'true', o2);
  await fresh();

  // ---------- [fun] ----------
  await R('P.profile.audience="fun";emit("profileChanged","audience");goScreen("explore",{stop:"closed"});renderPhone(false);""'); await W(300);
  await click('[data-xproute="wall_tour"] [data-vtopen]', 500);
  const f0 = await J('(function(){var M=vtModel("wall_tour");return{k:M.k,s:M.ns[M.k],slider:!!ph.querySelector(".vt-sheet [data-vtslide]"),btns:ph.querySelectorAll(\'.vt-sheet [data-vt="less"], .vt-sheet [data-vt="more"]\').length}})()');
  await click('.vt-sheet [data-vt="more"]', 400);
  const f1 = await J('(function(){var M=vtModel("wall_tour");return{k:M.k,s:M.ns[M.k],said:ui.vt.said}})()');
  ok('[fun] Fun: two big buttons and no slider; A bit more (a real click) moves about a minute (' + Math.round(f0.s) + ' -> ' + Math.round(f1.s) + ' s), at least one block, Azu glad',
    !f0.slider && f0.btns === 2 && f1.k > f0.k && Math.abs(f1.s - f0.s - 60) <= 30 && f1.said === await R('TXT("vt_say_more")'), [f0, f1]);
  await fresh();

  // ---------- [take] ----------
  // the summary card (docked: the place off the screen, picked in search) carries Take me there
  await R('rfsStand("ribeira_palace");tapOpen("twin_tower_church_e",{find:true});""'); await W(500);
  const tk = await J('(function(){var b=ph.querySelector(\'.tapc [data-tapact="take"]\');return b?{dis:b.disabled||b.getAttribute("aria-disabled")==="true"}:null})()');
  const tclick = await click('.tapc [data-tapact="take"]', 600);
  const t1 = await J('[ui.route&&ui.route.id,ui.route&&ui.route.phase,(ph.querySelector(".rt-lead")||{}).textContent||""]');
  ok('[take] On tap\'s Take me there is on; a real click away from the place leads there (Azu names it and the way)', tk && !tk.dis && tclick && t1[0] === 'take' && t1[1] === 'lead' && t1[2].indexOf('Twin-tower church (east)') >= 0, [tk, t1]);
  await R('rfsStand("twin_tower_church_e");""');
  const arrived = await p.waitForFunction(() => window.LAB.run('ui.route&&ui.route.id==="take"&&ui.route.phase==="stop"&&G.on'), null, { timeout: 15000 }).then(() => true, () => false);
  ok('[take] held in view on arrival, the place wakes and its tour begins', arrived, await J('[ui.route&&ui.route.phase,G.on]'));
  await fresh();

  // ---------- [left] ----------
  await R('rfsStand("ribeira_palace");rtStart("wall_tour",{why:"t13t"});""');
  const ball = await p.waitForFunction(() => window.LAB.run('!!ph.querySelector(\'.wtour [data-vt="left"]\')'), null, { timeout: 10000 }).then(() => true, () => false);
  await R('gsTap("[data-rt=list]");""'); await W(400);
  const lh = await R('(ph.querySelector(".rt-list .vt-lefthead")||{}).textContent||""');
  ok('[left] during a tour: the start balloon carries Change the time, the Mini\'s Stops head says the time left and its finish ("' + lh + '")', ball && /left/.test(lh) && /until/.test(lh), lh);
  await fresh();

  // ---------- [lines] ----------
  const ln = await J('(function(){var L=voiceLines().filter(function(l){return l.owner==="world/route-mine"||l.owner==="world/time-panel"});return{n:L.length,kinds:["Your route · the start with","Your route · in your order","Take me there ·","Your route · your first place","Your route · your order kept","Your route · Let the guide order it","Your route · Make it mine","The time left · less time","The time left · more time","past the time picked"].map(function(k){var o={};L.forEach(function(l){if((l.where||"").indexOf(k)>=0)o[l.lang+"|"+(/\\(Fun\\)$/.test(l.where)?"fun":/\\(Expert\\)$/.test(l.where)?"expert":"?")]=1});return k+": "+Object.keys(o).sort().join(",")})}})()');
  ok('[lines] the new voice lines registered (' + ln.n + '): each kind in EN and PT for Fun and Expert (the notice: Fun with no number, Expert at each minute)',
    ln.n > 100 && ln.kinds.every(k => /en\|expert,en\|fun,pt\|expert,pt\|fun$/.test(k)), ln);

  // ---------- [editor] ----------
  await R('ui.tab="exp";ui.level=1;ui.op=Object.assign(ui.op||{},{"route:mine":true,"exp:shared":true});renderAll(true);""'); await W(400);
  const ed1 = await J('(function(){var f=ed.querySelector(\'[data-fo="route:mine"]\'),sh=ed.querySelector(\'[data-fo="exp:shared"]\');return{item:!!f,rows:f?[].map.call(f.querySelectorAll(".row"),function(r){return r.textContent.slice(0,14)}):[],segs:f?f.querySelectorAll(".seg,select,input[type=range]").length:-1,counted:ED_LISTS["exp:routes"]().filter(function(i){return!i.ro}).length===D.wall.routes.length,shared:sh?/The visitor\'s time/.test(sh.textContent):false}})()');
  ok('[editor] 6.1 holds the read-only item "Your own route (the visitor\'s)" with its rows and no setting, the list still counts its routes; 6.0 › Routes says "The visitor\'s time"',
    ed1.item && ed1.rows.length >= 4 && /^Made from/.test(ed1.rows[0]) && ed1.segs === 0 && ed1.counted && ed1.shared, ed1);
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL (crash) ' + String(e.message).slice(0, 300)) } finally { await b.close() }
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
