// test14c (Playwright + the installed Edge, about 5 min): node tests/test14c.js -> PASS/FAIL per check. Round P10.9 (calls 118 Q8, 173,
// 174; study _4.5 E3, E2): the city through time and the show for everyone in the page, through the developer's controls.
// [scene]   the console's ct_acts (the 1755 step's scene: c. 1700, the quake, the rebuilding, today on the palace, labelled; the slider back
//           to c. 1700 by a press on its track; Calm's four stills), ws_film (the tour's end: the two ways and Not now; On your phone: the
//           whole wall, then the ships, the bells and the square, ending on the palace), ws_ar (the ✦ menu asks the way; On the wall: the good
//           spot by the zoom-out and arrow keys; the aim target on the ships, then the bells), ws_quick (a Quick tour ends with the 45 s
//           show) and hero_wall (the living quay, the door over its cover patch, the palace's colour along the grid, each labelled) pass;
// [notnow]  Not now (a real click) closes the offer: no end line, the show in the ✦ menu, never offered again this visit;
// [editor]  Places › 3.1 › On the wall › the scene: its Acts in place (each act's forms, act 3's and 4's file and label, the slider);
//           Experiences › 6.3 › the show: How to watch (a real click, one Undo step), the good spot and the tour's end; Make media's
//           Source in the library-first order (Code look · Stock · Upload · Blender · Capture · Generate).
// MUTATE=1 (or a list: acts, film, spot, aim, notnow, hero): no acts; the film held on the whole wall; the good spot never satisfied; no
//   aim target; Not now saying the end line and offering again; the drafts held off the wall. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['acts', 'film', 'spot', 'aim', 'notnow', 'hero'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', { wall: 'long' })); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t14c")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";emit("profileChanged","audience");""'); await W(500);
  if (MUT.includes('acts')) await R('actsPlan=function(sc,qp){return qp};""');
  if (MUT.includes('film')) await R('filmAt=function(path){var a=path[0];return{cx:a.cx,cy:a.cy,span:a.span,shot:-1,u:1}};""');
  if (MUT.includes('spot')) await R('spotGuide=function(){return{fit:0,want:0.7,wide:0,off:0,side:"",say:"back"}};""');
  if (MUT.includes('aim')) await R('wchAimTick=function(){};""');
  if (MUT.includes('notnow')) await R('on("ws.chips",function(s){if(s.sc.kind)return compHtml("chip",{label:TXT("ws_show_me"),attrs:\' data-ws="show"\'})+compHtml("chip",{label:TXT("ws_just_tell"),attrs:\' data-ws="tell"\'})});var _wc=wsChoose;wsChoose=function(c,w){var s=G.scene;if(c==="tell"&&s&&s.sc.kind){s.phase="lines";wsSay(s,[wsWord(s.sc,"end")],function(){sceneEnd("just tell me")});sgMem().pace={};return}return _wc(c,w)};""');
  if (MUT.includes('hero')) await R('MEDIA_PROTOTYPE=false;""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const click = async (sel, ms) => { const l = p.locator(sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(ms || 300); return true };
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 170000))]);

  // ---------- [scene] ----------
  for (const id of ['ct_acts', 'ws_film', 'ws_ar', 'ws_quick', 'hero_wall']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await W(400) }

  // ---------- [notnow] ----------
  await R('ctsSetup();sgMem().showWay="film";""'); await W(300);
  const off = await J('ctsTourEnd()');
  const nn0 = await J('({chips:ctsChips(),said:G.scene?Object.keys(G.scene.said).length:0})');
  const nnc = await click('.wtour [data-ws="tell"]', 1500);
  const nn1 = await J('({scene:!!G.scene,last:G.sceneLast&&{choice:G.sceneLast.choice,said:G.sceneLast.said},pace:sgPace("show"),route:!!ui.route})');
  await R('if(G.on)stopTour();wtEnd();goScreen("main",{stop:"closed"});renderPhone(false);""'); await W(400);
  const menu = await J('(function(){gbMenu(true);var b=!!ph.querySelector(\'[data-gbgo="mo:alive"]\');gbMenu(false);return b})()');
  await R('ctsPut([true,""]);""');
  ok('[notnow] the offer reads Show me · Not now (the way kept); Not now (a real click) closes it with no end line, never offered again this visit; the show stays in the ✦ menu',
    off === true && nn0.chips === 'show,tell' && nnc && !nn1.scene && nn1.last && nn1.last.choice === 'tell' && nn1.last.said.length === nn0.said && !nn1.pace.ok && /one show a visit/.test(nn1.pace.why) && menu, { off, nn0, nnc, nn1, menu });

  // ---------- [editor] Places › 3.1 › On the wall › the scene's Acts ----------
  await R('ui.tab="places";ui.level=9;ui.op={};ui.op["wall:onwall"]=true;ui.op["wsc:quake1755"]=true;renderEditor();""'); await W(500);
  const acts = await J('(function(){var f=ed.querySelector(\'[data-fo="wsc:quake1755"]\');if(!f)return null;var L=[].map.call(f.querySelectorAll(".row"),function(r){var l=r.querySelector("label");return l?l.textContent.trim():""});var s3=f.querySelector(\'select[data-sel$="acts.2.media"]\'),s4=f.querySelector(\'select[data-sel$="acts.3.media"]\');return{labels:L.filter(function(x){return/^Act|^Acts|time slider/.test(x)}),s3:s3&&s3.value,s3n:s3&&s3.options.length,s4:s4&&s4.value,text:f.textContent}})()');
  ok('[editor] Places › 3.1 › On the wall › the scene: its Acts in place (each act\'s forms and seconds, act 3\'s and 4\'s file, their labels, act lines) and the time slider',
    !!acts && acts.labels.includes('Acts · for this visit') && acts.labels.some(l => /^Act 1 · c\. 1700/.test(l)) && acts.labels.includes('Act 3 plays') && acts.labels.includes('Act 4 plays') && acts.labels.includes('The time slider') &&
    acts.s3 === 'media:h7_act3_ai_take1' && acts.s3n >= 3 && acts.s4 === 'media:h7_act4_today' && /Reconstruction · AI/.test(acts.text) && /Jakub Hałun/.test(acts.text), acts && { labels: acts.labels, s3: acts.s3, s3n: acts.s3n, s4: acts.s4 });
  // ---------- 6.3 › the show: How to watch ----------
  await R('ui.tab="exp";ui.level=1;Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["n:6.3"]=true;ui.moment="alive";ui.op["mom:alive"]=true;renderAll(false);""'); await W(500);
  const w0 = await J('({v:momentById("alive").watch,u:undoCan().undo,rows:[].map.call(ed.querySelectorAll(\'details[data-fo="mom:alive"] .row > label\'),function(l){return l.textContent.trim()})})');
  const wc = await click('#ed details[data-fo="mom:alive"] [data-set$="moments.1.watch"][data-v="film"]', 500);
  const w1 = await J('({v:momentById("alive").watch,u:undoCan().undo})'); await click('#undo', 400); const w2 = await J('momentById("alive").watch');
  ok('[editor] Experiences › 6.3 › the show: How to watch (the visitor\'s choice; a real click On the phone, one Undo step back), The good spot and The tour\'s end beside it',
    w0.v === 'choice' && w0.rows.includes('How to watch') && w0.rows.includes('The good spot') && w0.rows.includes('The tour\'s end') && wc && w1.v === 'film' && w1.u === w0.u + 1 && w2 === 'choice', { w0, wc, w1, w2 });
  // ---------- Make media's sources ----------
  const src = await J('(function(){mkOpen({home:"ribeira_palace",kind:"repaint"});return{order:MEDIA_SOURCES.map(function(x){return x[0]}),repaint:mediaSourcesOf(mediaMakeKind("repaint")),start:mkState().src,living:mediaSourceStart(mediaMakeKind("living")),model:mediaSourcesOf(mediaMakeKind("model"))}})()');
  ok('[editor] Make media\'s sources in the library-first order (Code look · Stock · Upload · Blender · Capture · Generate); a repaint starts on Stock, a living panel (made from the wall) on Generate',
    src.order.join() === 'code,stock,upload,blender,capture,generate' && src.repaint.join() === 'code,stock,upload,generate' && src.start === 'stock' && src.living === 'generate' && src.model[0] === 'stock', src);
  } catch (e) { ok('the run finished: ' + e.message, false) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
