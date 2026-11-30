// test14g (Playwright + the installed Edge, about 3 min): node tests/test14g.js -> PASS/FAIL per check. Round B1 (calls 178, 181; study
// _4.8 W1, W3, §5): the wall's time in the page, through the developer's controls.
// [scene]   the console's tm_grow (the ✦ menu's Through time, the track pressed at 1147, 1755 and today: the markers wait, appear, take
//           the Lost look), tm_home (⌂ As painted glides home), tm_fun (Fun's three ticks in words), tm_cue (the palace in depth, cued
//           Time and date until 1755, waits today and plays again at home), tm_editor (Accept 1590 in Places › The wall › Time, its tick
//           on the control, Undo) and ct_acts (P10.9's acts on the Years axis's stops, the control after them) pass;
// [keys]    the control's track by its keys (a real focus and ArrowLeft / End): the wall's time follows, the screen reader's words say
//           the stop and its place ("Time, 1758 · The rebuilding, 6 / 7");
// [card]    the palace's Before and After: its Today is today's photo (h7_act4_today), never the 1757 engraving of the ruins;
// [editor]  Places › The wall › Time (the Years and Day axes, their stops, the Automatic proposals); Marker Config › Markers › Through
//           time (a real click Ghost, one Undo step back); the palace's Lost in (3.3.1) proposed 1755; the ruins' Depicts proposed 1757.
// MUTATE=1 (or a list: grow, home, fun, cue, editor): the markers never follow the time; ⌂ goes nowhere; Fun sees every stop; every
//   When fits; Accept adds nothing. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['grow', 'home', 'fun', 'cue', 'editor'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t14g")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";emit("profileChanged","audience");""'); await W(500);
  if (MUT.includes('grow')) await R('twlPlace=function(){};""');
  if (MUT.includes('home')) await R('tcHome=function(){};""');
  if (MUT.includes('fun')) await R('TIME_RULES.imp_max.fun=3;""');
  if (MUT.includes('cue')) await R('whenFits=function(){return true};""');
  if (MUT.includes('editor')) await R('timeAccept=function(){return""};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 170000))]);

  // ---------- [scene] ----------
  for (const id of ['tm_grow', 'tm_home', 'tm_fun', 'tm_cue', 'tm_editor', 'ct_acts']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await W(400) }

  // ---------- [keys] ----------
  await R('ctsSetup();tmsOpen();""'); await W(1200);
  const tr = p.locator('#ph .tc [data-tc="v"]').first();
  let keys = null;
  if (await tr.count()) {
    await tr.focus(); await p.keyboard.press('End'); await W(400);
    const k0 = await J('({v:timeState().years,aria:ph.querySelector(\'.tc [data-tc="v"]\').getAttribute("aria-valuetext")})');
    await p.keyboard.press('ArrowLeft'); await W(400);
    const k1 = await J('({v:timeState().years,y:timeYear("years",timeState().years),by:timeState().by})');
    keys = { k0, k1 };
  }
  await R('if(ui.tc)tcHide();timeHome("home");ctsPut([true,""]);""'); await W(300);
  ok('[keys] the track by its keys: End takes it to today (the screen reader: "Time, Today, 7 / 7"); ArrowLeft steps back towards 1758, by the visitor',
    !!keys && keys.k0.v === 6 && /^Time, Today, 7 \/ 7$/.test(keys.k0.aria) && keys.k1.v < 6 && keys.k1.v > 5 && keys.k1.y < 2026 && keys.k1.by === 'visitor', keys);

  // ---------- [card] ----------
  await R('closeOverlays();goScreen("main",{stop:"full",reset:true});renderPhone(false);""'); await W(900);
  const ba = await J('(function(){var e=ph.querySelector(\'[data-ref="b:b_ba"]\');return e?[].map.call(e.querySelectorAll("img"),function(i){return i.getAttribute("src")}):null})()');
  await R('goScreen("main",{stop:"closed",reset:true});renderPhone(false);""'); await W(400);
  ok('[card] the palace\'s Before and After: Today is today\'s photo from the Tagus, never the 1757 engraving of the ruins', !!ba && ba.some(s => /act4_today/.test(s)) && !ba.some(s => /paco_gallery_2/.test(s)), ba);

  // ---------- [editor] Places › The wall › Time ----------
  await R('ui.tab="places";ui.level=9;Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["wall:time"]=true;ui.op["tm:years"]=true;ui.op["tm:day"]=true;renderAll(false);""'); await W(600);
  const nprop = await J('tmProposals().map(function(p){return p.id})');
  const tm = await J('(function(){var f=ed.querySelector(\'[data-fo="wall:time"]\');if(!f)return null;return{axes:[].map.call(f.querySelectorAll(\'details[data-fo^="tm:"]\'),function(d){return d.dataset.fo}),stops:f.querySelectorAll(\'details[data-fo^="tms:years:"]\').length,day:f.querySelectorAll(\'details[data-fo^="tms:day:"]\').length,acc:f.querySelectorAll("[data-tmacc]").length,go:f.querySelectorAll("[data-tmgo]").length,text:f.textContent}})()');
  ok('[editor] Places › The wall › Time: the Years axis (7 stops) and the Day axis (dawn, morning, dusk, night), the Automatic proposals with Accept, each stop\'s ▶',
    !!tm && tm.axes.join() === 'tm:rules,tm:years,tm:day,tm:loupe,tm:games' /* P10.13: the loupe's and the games' foldouts since Play and extras (calls 202, 205); the Rules first since 80 → 100 % · The wall and Time (home after a pause, one control on screen) */ && tm.stops === 7 && tm.day === 4 && tm.acc === nprop.length && nprop.indexOf('p1590') >= 0 && nprop.every(id => !/^p20/.test(id)) && tm.go === 11 && /Automatic/.test(tm.text) && /from a place's Built year/.test(tm.text), tm && { axes: tm.axes, stops: tm.stops, day: tm.day, acc: tm.acc, go: tm.go, nprop });
  // ---------- Marker Config › Markers › Through time ----------
  await R('ui.tab="global";ui.level=9;Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["n:2.4"]=true;ui.op["mk:time"]=true;renderAll(false);""'); await W(600);
  const m0 = await J('({v:D.wall.timeMarkers.mode,u:undoCan().undo})');
  const gh = p.locator('#ed details[data-fo="mk:time"] [data-set$="timeMarkers.mode"][data-v="ghost"]').first(); let mc = false;
  if (await gh.count()) { await gh.scrollIntoViewIfNeeded(); await gh.click(); await W(400); mc = true }
  const m1 = await J('({v:D.wall.timeMarkers.mode,u:undoCan().undo})'); await p.locator('#undo').click(); await W(400); const m2 = await J('D.wall.timeMarkers.mode');
  ok('[editor] Marker Config › Markers › Through time: Hide by default; a real click Ghost is one Undo step, Undo puts Hide back', m0.v === 'hide' && mc && m1.v === 'ghost' && m1.u === m0.u + 1 && m2 === 'hide', { m0, mc, m1, m2 });
  // ---------- 3.3.1 Lost in, 5.1 Depicts ----------
  await R('ui.tab="places";ui.level=9;Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["poi:ribeira_palace"]=true;ui.op["n:3.3.1"]=true;ui.op["pl:cats"]=true;renderAll(false);""'); await W(600);
  const lost = await J('(function(){var i=ed.querySelector(\'[data-pllost="ribeira_palace"]\');return i?{ph:i.getAttribute("placeholder"),v:i.value}:null})()');
  await R('ui.tab="library";ui.level=9;Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["ml:all"]=true;ui.op["ml:r:paco_gallery_2"]=true;renderAll(false);""'); await W(600);
  const dep = await J('(function(){var i=D.media.map(function(r){return r.id}).indexOf("paco_gallery_2"),e=ed.querySelector(\'[data-mldepicts="\'+i+\'"]\');return e?{ph:e.getAttribute("placeholder"),v:e.value}:null})()');
  ok('[editor] the palace\'s Lost in (Places › the place › What it is) proposed 1755; the ruins\' Depicts (Library › All media) proposed 1757', !!lost && lost.ph === '1755' && lost.v === '' && !!dep && dep.ph === '1757' && dep.v === '', { lost, dep });
  } catch (e) { ok('the run finished: ' + e.message, false) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
