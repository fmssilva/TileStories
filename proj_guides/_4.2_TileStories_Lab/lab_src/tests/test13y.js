// test13y (Playwright + the installed Edge, about 3 min): node tests/test13y.js -> PASS/FAIL per check. Round P10.7g (calls 145, 164, 166;
// study _4.7 v1 §4.5-§4.9, §5 W1 W3 W4 W5 A1-A3 F1 X1 T1, §6.7, §9): the suggestions' moments, the one pace and the in-tour asks in the
// page, through the developer's controls.
// [scene]   the console's sg_stop (the palace's end offers Add the Castle hill with the court's line, its honest minutes; Add), ask_quiz
//           (the second stop's end: "Sorry to interrupt…", Yes, a question at a next stop, Settings: At stops), ask_pace (an ambient
//           offer at 3:00 holds the interests ask until 7:00; nothing during the earthquake or for 2 min after) and sg_fun (Fun: one chip
//           and a motif line, the memory learns) pass;
// [foryou]  W4 and W5: a tour heard to its end on the wall, What next?'s For you names the twin church with its reason and a real tap
//           opens it; the search's empty field (a real click) shows For you before Highlights;
// [settings] Settings › The guide › Suggestions Off (a real tap) leaves What next? and the search with no For you; From this visit brings
//           them back;
// [editor]  App › 1.3 › Onboarding: Where to ask for How long (At the start, a real click: Choose asks how long; Undo); Experiences › 6.0 ›
//           Azu's offers: How often Rarely (a real click) is one Undo step and the pace waits 8 min.
// MUTATE=1 (or a list: add, pace, ask, fun, foryou): Add does nothing; the pace always lets an offer speak; an ask never shows; Fun gets
//   Expert's chips; What next? has no For you. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['add', 'pace', 'ask', 'fun', 'foryou'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t13y")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";emit("profileChanged","audience");""'); await W(500);
  if (MUT.includes('add')) await R('sgAddToRoute=function(){return null};""');
  if (MUT.includes('pace')) await R('offerPace=function(){return{ok:true,why:""}};""');
  if (MUT.includes('ask')) await R('askShow=function(){return false};""');
  if (MUT.includes('fun')) await R('sgAud=function(){return"expert"};""');
  if (MUT.includes('foryou')) await R('extPoint("te.top").length=0;""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const click = async (sel, ms) => { const l = p.locator(sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(ms || 300); return true };
  const tapPh = async (sel, ms) => { const ok0 = await R('var e=ph.querySelector(' + JSON.stringify(sel) + ');if(e)gsTouch(e);!!e'); await W(ms || 400); return ok0 };
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 180000))]);

  // ---------- [scene] ----------
  for (const id of ['sg_stop', 'ask_quiz', 'ask_pace', 'sg_fun']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await W(400) }

  // ---------- [foryou] W4: What next? at a tour's end on the wall; W5: the search's empty field ----------
  const fresh = 'twSetup();P.suggest=sgMemNew();sgMem().t0=rtNow()-5*60000;P.asksDone={};P.profile.interests=["architecture"];D.wall.offers.often="off";setWall("lisbon");';
  await R(fresh + 'var p=placeById("ribeira_palace");doAction("tour",p.card,"t13y",p.id);""'); await W(2500);
  await R('rtsEnd();""'); await p.waitForFunction(() => window.LAB.run('!!(ui.wt&&ui.wt.end)'), null, { timeout: 25000 }).catch(() => {}); await W(800);
  const fy = await J('(function(){var r=ph.querySelector(".wt-ball--end .sg-foryou");return r?[].map.call(r.querySelectorAll("[data-sgfor]"),function(b){return b.dataset.sgfor+"|"+b.textContent.replace(/\\s+/g," ").trim()}):null})()');
  ok('[foryou] What next? at the palace\'s tour end on the wall: For you first, the twin church "By the same architect, Filippo Terzi" (then the gate and the castle, the author\'s links)', !!fy && fy.length >= 1 && /^twin_tower_church\|.*By the same architect, Filippo Terzi/.test(fy[0]), fy);
  await tapPh('.wt-ball--end [data-sgfor="twin_tower_church"]', 900);
  const op = await J('[ui.tap&&ui.tap.id,!!(ui.wt&&ui.wt.end)]');
  ok('[foryou] ...a real tap on it opens the twin church (its On tap), What next? closed: one tap', op[0] === 'twin_tower_church' && !op[1], op);
  await R('tapClose();goScreen("main",{stop:"closed"});renderPhone(false);""'); await W(300);
  await click('#ph .fd[data-fdhost="main"] .fd-q', 800);
  const sr = await J('(function(){var eyes=[].map.call(ph.querySelectorAll(".fd-eye"),function(x){return x.textContent});return{eyes:eyes,rows:[].map.call(ph.querySelectorAll(".fd-row"),function(x){return x.textContent.replace(/\\s+/g," ").trim()}).slice(0,4),open:!!ui.find}})()');
  ok('[foryou] the search\'s empty field (a real click into it, the visit with signals): For you before Highlights, each row with its reason', sr.eyes[0] === 'For you' && sr.eyes.indexOf('For you') < Math.max(0, sr.eyes.length - 1) + 1 && sr.rows.length && /Because you liked|By the same|A story they share|The same/.test(sr.rows.join(' ')), sr);

  // ---------- [settings] Suggestions Off / From this visit (real taps in Settings › The guide) ----------
  await R('if(typeof findClose==="function")findClose();goScreen("main",{stop:"closed"});setOverlay("settings",true);renderPhone(false);""'); await W(400);
  const offB = await tapPh('.vsuggest [data-vpref="suggest|off"]', 400);
  const off = await J('[P.prefs.suggest,suggestFor("end","ribeira_palace").length,(pipe("te.top","","painting").match(/sg-foryou/g)||[]).length,pipe("find.forYou","",function(p){return{title:p.id}}).length]');
  ok('[settings] Settings › The guide › Suggestions: Off (a real tap) leaves What next? and the search with no For you', offB && off[0] === 'off' && off[1] === 0 && off[2] === 0 && off[3] === 0, { offB, off });
  await tapPh('.vsuggest [data-vpref="suggest|visit"]', 400);
  const on2 = await J('[P.prefs.suggest,suggestFor("end","ribeira_palace").length>0,pipe("te.top","","painting").indexOf("sg-foryou")>=0]');
  ok('[settings] ...From this visit (a real tap) brings them back', on2[0] === 'visit' && on2[1] && on2[2], on2);
  await R('setOverlay("settings",false);twPut(true);D.wall.offers.often="sometimes";""'); await W(300);

  // ---------- [editor] Where to ask; How often ----------
  await R('ui.tab="app";Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["n:1.3"]=true;ui.op["ap:onb"]=true;renderAll(false);""'); await W(500);
  const u0 = await J('undoCan().undo'); const ws = await click('#ed [data-set="@D.app.onboarding.askLength"][data-v="start"]', 400);
  const wq = await J('[D.app.onboarding.askLength,chooseQs(true).join(),undoCan().undo]');
  ok('[editor] App › 1.3 › Onboarding › How long · Where to ask: At the start (a real click) puts How long back in Choose, one Undo step', ws && wq[0] === 'start' && wq[1].indexOf('length') >= 0 && wq[2] === u0 + 1, { ws, wq, u0 });
  await click('#undo', 400); const wu = await J('[D.app.onboarding.askLength,chooseQs(true).join()]');
  ok('[editor] ...Undo: In the tour again (the default), Choose asks the look only', wu[0] === 'tour' && wu[1] === 'style', wu);
  await R('ui.tab="exp";Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["n:6.0"]=true;ui.op["exp:offers"]=true;renderAll(false);""'); await W(500);
  const u1 = await J('undoCan().undo'); const hc = await click('#ed [data-set="@D.wall.offers.often"][data-v="rarely"]', 400);
  const hq = await J('[D.wall.offers.often,undoCan().undo,offerPace({often:D.wall.offers.often,t0:0,last:0},7*60000,"look").ok,offerPace({often:D.wall.offers.often,t0:0,last:0},8*60000,"look").ok]');
  ok('[editor] Experiences › 6.0 › Azu\'s offers › How often: Rarely (a real click) is one Undo step, and the pace waits 8 min', hc && hq[0] === 'rarely' && hq[1] === u1 + 1 && hq[2] === false && hq[3] === true, { hc, hq, u1 });
  await click('#undo', 400);
  ok('[editor] ...Undo: Sometimes again', (await J('D.wall.offers.often')) === 'sometimes');
  } catch (e) { ok('the test ran to its end: ' + e.message, false) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})();
