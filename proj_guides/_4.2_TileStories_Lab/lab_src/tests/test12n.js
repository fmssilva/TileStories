// test12n (Playwright + the installed Edge): node tests/test12n.js -> PASS/FAIL per check. Azu's attention (P8.3, _3.9_Azu_Alive_Study.md
// §3.2-§3.3, §5.3; mascot/attention.js, mascot/idle.js, editor/guide-ladder.js, guide/demo-hand.js's dhDo), measured by this file's own
// arithmetic, on the Ribeira Palace's flip card step (g2) made a Request (a tap on the flip card), its ladder shortened (seconds, not
// tens of seconds) so the file stays short.
// [request] a real click elsewhere does not complete the step (the ladder pauses: its clock holds); a real click on the flip card does:
//           the step is done by the visitor, celebrate is decided, and the tour goes on.
// [ladder]  Fun: Ask, Remind, Come closer, Knock, I'll show you, in that order at their clock times; Expert: Remind, then I'll show you
//           (no Come closer, no knock); under Reduce Motion each rung plays its still form and the figure never grows; a touch elsewhere
//           ends the rung in play and holds the clock.
// [knock]   Fun only: two ripples (.azknock) at the hand and the haptic called once (navigator.vibrate, its double pattern); the knock clip
//           in every model's GLB; named apart from azFall (its own record, event and words).
// [show]    the hand does the action through the element's own event (the flip card turns, an untrusted click), never while a finger is
//           on the screen, and the tour goes on; the console's scene (Ask Azu's test console) passes.
// [idle]    never while the visitor reads, never in a place's first seconds, within its budget; Expert, Reduce Motion: none.
// [editor]  the Request's rows (Kind, Asks the visitor to, On) and their marks; the ladder's rungs in 7.1 for Fun and Expert.
// MUTATE=1 (or a list): the target ignored (any touch completes), the stop ignored, no knock effects, the hand never acts, no idle rule,
// no marks.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const ALL = ['request', 'ladder', 'knock', 'show', 'idle', 'editor'];
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ALL : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse);
  const until = async (cond, ms) => { const t = Date.now(); while (Date.now() - t < ms) { if (await R(cond)) return true; await W(100) } return false };
  const box = sel => J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e)return null;var r=e.getBoundingClientRect();return{x:r.left+r.width/2,y:r.top+r.height/2}})()`);
  const clickAt = async pt => { await p.mouse.click(pt.x, pt.y) };
  // the shortened ladders (Fun and Expert), the flip card step as a Request
  const LAD = 'var F={remind_s:1.5,closer_s:3,knock_s:4.5,show_s:7,stop:"knock"},E={remind_s:1.5,closer_s:3,knock_s:4.5,show_s:3.5,stop:"remind"};["remind_s","closer_s","knock_s","show_s","stop"].forEach(function(k){D.guide.ladder[k]=scopeFull("D.guide.ladder."+k,function(c){return(c.audience==="expert"?E:F)[k]})});';
  const base = (aud, o) => `ui.device="phone_p";DEVICES.phone_p.h=844;if(G.on)stopTour();gdStop("test");D.guidance.on=false;D.card.hints.on=false;LAB.previewBar=false;LAB.rowDemo=false;P.profile.lang="en";P.guide.mute=false;P.introSeen=true;P.profile.motion="${o && o.reduce ? 'reduced' : 'phone'}";LAB.phone=LAB.phone||{};LAB.phone.reduce=false;D.app.theme.motion=scopeFull("D.app.theme.motion","follow");P.profile.audience="${aud}";D.guide.life="lively";D.guide.mascot=true;D.guide.hand="shown";D.guide.voice.set="device";D.guide.azuModel=scopeFull("D.guide.azuModel","explorer");emit("profileChanged","motion");gestureReset();DH.log=[];G.knocks=[];window.__dec=[];window.__vib=[];${LAD}` +
    'var st=D.tour.guideSteps[2];st.kind="request";st.request={act:"tap",on:"flip"};st.act="show";delete st.asks;';
  const startReq = async (aud, o, slow) => { await R(base(aud, o) + (slow ? 'D.guide.ladder.remind_s=scopeFull("D.guide.ladder.remind_s",30);' : '') + 'setWall("ribeira");goScreen("main",{stop:"full"});renderPhone(false);startTour({id:"g2"});""'); return until('!!G.req&&G.req.t0>0', 30000) };
  const log = () => J('G.req?G.req.log.map(function(e){return[e.rung,e.act,e.why,e.clock]}):null');
  await R('window.__S2=JSON.stringify(D.tour.guideSteps[2]);window.__L0=JSON.stringify(D.guide.ladder);on("gesture.decided",function(e){window.__dec.push({id:e.id,act:e.act,form:e.form,why:e.why})});navigator.vibrate=function(pt){window.__vib.push(pt);return true};""');
  const restore = 'if(G.on)stopTour();D.tour.guideSteps[2]=JSON.parse(window.__S2);D.guide.ladder=JSON.parse(window.__L0);P.profile.motion="phone";emit("profileChanged","motion");""';
  await R(base('fun') + 'goScreen("main");sheetTo("half");renderPhone(false);startTour();pauseTour();""');
  ok('[setup] the explorer drawn live', await until('Azu3D.state().ready&&!!Azu3D.canvas()', 60000));
  await R('stopTour();""');

  // ---------- [request] ----------
  if (MUT.includes('request')) await R('attnTarget=function(){return ph};""');
  ok('[request] the step held for the visitor after its line (the ladder\'s clock started)', await startReq('fun', null, true));
  const elsewhere = await box('[data-ref="b:b_facts"]');
  await clickAt(elsewhere); await W(400);
  const c1 = await J('{done:G.req&&G.req.done,clock:G.req&&G.req.clock,log:G.req&&G.req.log.map(function(e){return e.rung+":"+e.act})}'); await W(1000);
  const c2 = await J('{done:G.req&&G.req.done,clock:G.req&&G.req.clock}');
  ok('[request] a real click elsewhere (Quick facts) does not complete the step; the ladder pauses (its clock holds within the quiet time)', !c1.done && !c2.done && c1.log.includes('touch:pause') && Math.abs(c2.clock - c1.clock) < 1, { c1, c2 });
  const flip = await box('[data-ref="b:b_fun"] [data-flip]');
  await clickAt(flip); await W(300);
  const c3 = await J('{done:G.req&&G.req.done,cel:window.__dec.filter(function(e){return e.id==="celebrate"}).map(function(e){return e.act+":"+e.why})}');
  ok('[request] a real click on the flip card completes the step, by the visitor; celebrate is decided', c3.done === 'visitor' && c3.cel.some(s => /^play:a Request/.test(s)), c3);
  ok('[request] then the tour goes on (the next step runs)', await until('G.i>2', 25000), await J('{i:G.i,on:G.on}'));
  await R(restore); tsec('request');

  // ---------- [ladder] ----------
  if (MUT.includes('ladder')) await R('var _ap=attnPlan;attnPlan=function(L,o){return _ap(Object.assign({},L,{stop:"knock"}),{life:"lively"})};""');
  const run = async (aud, o) => { await startReq(aud, o); let grow = 1; for (let i = 0; i < 200; i++) { const s = await J('{d:!G.req||!!G.req.done,g:Azu3D.stance().grow}'); grow = Math.max(grow, s.g); if (s.d) break; await W(100) } return { log: await log(), grow } };
  const lf = await run('fun');
  const order = lf.log.filter(e => e[1] === 'play').map(e => e[0]), at = id => (lf.log.find(e => e[0] === id && e[1] === 'play') || [])[3];
  ok('[ladder] Fun: Ask, Remind, Come closer, Knock, I\'ll show you, in order, each at its clock time (1.5, 3, 4.5, 7 s; within 0.3 s)', order.join() === 'ask,remind,closer,knock,show' &&
    Math.abs(at('remind') - 1500) < 300 && Math.abs(at('closer') - 3000) < 300 && Math.abs(at('knock') - 4500) < 300 && Math.abs(at('show') - 7000) < 300 && lf.log.some(e => e[0] === 'done' && e[1] === 'hand'), lf.log);
  ok('[ladder] Fun: Come closer and the knock grow the figure toward the glass (to more than 1.1, at most 1.25)', lf.grow > 1.1 && lf.grow <= 1.25 + 1e-6, lf.grow);
  await R(restore);
  const le = await run('expert');
  const oe = le.log.filter(e => e[1] === 'play').map(e => e[0]);
  ok('[ladder] Expert: Remind, then I\'ll show you (Come closer and the knock skipped: the ladder stops at Remind)', oe.join() === 'ask,remind,show' && le.log.some(e => e[0] === 'closer' && e[1] === 'skip') && le.log.some(e => e[0] === 'knock' && e[1] === 'skip') && le.log.some(e => e[0] === 'done' && e[1] === 'hand'), le.log);
  await R(restore);
  const lr = await run('fun', { reduce: true });
  const forms = lr.log.filter(e => e[1] === 'play' && ['remind', 'closer', 'knock'].includes(e[0])).map(e => e[0] + ':' + e[2]);
  ok('[ladder] Reduce Motion: each rung plays its still form (a pose) and the figure never grows', forms.length === 3 && forms.every(f => /:still$/.test(f)) && lr.grow <= 1.0001, { forms, grow: lr.grow });
  await R(restore);
  await startReq('fun');
  await until('G.req&&G.req.log.some(function(e){return e.rung==="remind"&&e.act==="play"})', 8000); await W(200);
  await clickAt(elsewhere); await W(250);
  const t1 = await J('{g:G.req.g,cur:gestureNow()&&gestureNow().id,clock:G.req.clock,dec:window.__dec.filter(function(e){return e.id==="remind"}).map(function(e){return e.act})}'); await W(900);
  const t2 = await J('{clock:G.req.clock,closer:G.req.log.some(function(e){return e.rung==="closer"})}');
  ok('[ladder] a touch elsewhere ends the rung in play (Remind cancelled) and holds the clock (no Come closer meanwhile)', !t1.g && t1.cur !== 'remind' && t1.dec.some(a => a === 'cancel' || a === 'end') && Math.abs(t2.clock - t1.clock) < 1 && !t2.closer, { t1, t2 });
  await R(restore); tsec('ladder');

  // ---------- [knock] ----------
  if (MUT.includes('knock')) await R('attnKnock=function(){};""');
  await startReq('fun'); await until('!G.req||!!G.req.done', 20000);
  const kf = await J('{k:G.knocks,vib:window.__vib.filter(function(v){return JSON.stringify(v)==="[14,90,14]"}),ph:[ph.offsetWidth,ph.offsetHeight]}');
  ok('[knock] Fun: two ripples on the glass, inside the phone, and the knock haptic called once (its double pattern [14, 90, 14]; the other events own haptics aside)', kf.k.length === 2 && kf.k.every(k => k.x > 0 && k.y > 0 && k.x < kf.ph[0] && k.y < kf.ph[1] && !k.still) &&
    kf.vib.length === 1 && JSON.stringify(kf.vib[0]) === '[14,90,14]', kf);
  await R(restore);
  await startReq('expert'); await until('!G.req||!!G.req.done', 20000);
  const ke = await J('{k:G.knocks.length,vib:window.__vib.filter(function(v){return JSON.stringify(v)==="[14,90,14]"}).length}');
  ok('[knock] Expert: no knock, no ripple, no haptic', ke.k === 0 && ke.vib === 0, ke);
  await R(restore);
  const models = await J('AZ3D_MODELS.map(function(m){return m.id})'), have = {};
  for (const m of models) { await R(`D.guide.azuModel=scopeFull("D.guide.azuModel","${m}");Azu3D.sync();""`); await until(`Azu3D.state().model==="${m}"&&!Azu3D.state().swapping`, 60000); have[m] = await J('Azu3D.state().info.clips') }
  await R('D.guide.azuModel=scopeFull("D.guide.azuModel","explorer");Azu3D.sync();""'); await until('Azu3D.state().model==="explorer"&&!Azu3D.state().swapping', 60000);
  ok('[knock] the knock clip in every model\'s GLB (the eleven others kept)', models.length === 5 && models.every(m => ['knock', 'celebrate', 'shrug', 'whisper', 'sit', 'idle', 'talk', 'listen', 'think', 'point', 'walk', 'wave'].every(c => have[m].includes(c))), have);
  const apart = await J('{rec:gestureOf("knock").what,ev:(byId(D.card.fb.events,"knock")||{}).ev,fall:typeof azFall,src:attnKnockFx.toString().indexOf("azFall")}');
  ok('[knock] named apart from azFall: its own record ("Knock on the glass", which names the fall as another thing), its own feedback event, no call to azFall', /Not the long press that knocks the mascot over/.test(apart.rec) && /knocks on the glass/.test(apart.ev) && apart.fall === 'function' && apart.src < 0, apart);
  tsec('knock');

  // ---------- [show] ----------
  if (MUT.includes('show')) await R('dhDo=function(a,el,done){done(true)};""');
  await startReq('expert');
  const cls0 = await R('ph.querySelector(\'[data-ref="b:b_fun"] [data-flip]\').className');
  await until('G.req&&G.req.log.some(function(e){return e.rung==="show"})', 10000);
  await p.mouse.move(elsewhere.x, elsewhere.y); await p.mouse.down(); await W(1600);
  const held = await J('{taps:DH.log.slice(DH.log.findIndex(function(e){return e.show})+1).filter(function(e){return e.tap}).length,show:DH.log.some(function(e){return e.show}),done:G.req&&G.req.done}');
  await p.mouse.up();
  await until('!G.req||!!G.req.done', 15000);
  const sh = await J('{done:G.req&&G.req.done,taps:DH.log.filter(function(e){return e.tap}).length,shows:DH.log.filter(function(e){return e.show}).length,cls:ph.querySelector(\'[data-ref="b:b_fun"] [data-flip]\').className}');
  ok('[show] never while a finger is on the screen: no tap of the hand while the visitor holds a finger down', (!held.show || held.taps === 0) && !held.done, held);
  ok('[show] the hand does the action once, through the flip card\'s own click (the card turns; the in-use demo leaves a Request\'s block alone), then the step is done by the hand', sh.done === 'hand' && sh.taps === 1 && sh.shows === 1 && sh.cls !== cls0, { sh, cls0 });
  ok('[show] the tour goes on', await until('G.i>2', 25000), await J('{i:G.i}'));
  await R(restore);
  const sc = await R('(function(){var s=AGSCENES.filter(function(x){return x.id==="az_req_expert"})[0];if(!s)return Promise.resolve(["no scene"]);' + base('expert').replace(/var st=.*$/, '') + 'if(G.on)stopTour();s.setup();return s.act()})()');
  ok('[show] Ask Azu\'s console scene "a Request on the flip card (Expert)" passes', Array.isArray(sc) && sc[0] === true, sc);
  await R(restore); tsec('show');

  // ---------- [idle] ----------
  if (MUT.includes('idle')) await R('idleRule=function(){return{ok:true,why:""}};""');
  await R(base('fun') + 'setWall("ribeira");goScreen("main",{stop:"full"});renderPhone(false);startTour({id:"g1"});pauseTour();IDLE.chance=1;IDLE.gap_s=0;IDLE.log=[];""');
  await until('!!Azu3D.canvas()&&Azu3D.canvas().isConnected', 15000); await W(400);
  const i1 = await J('(function(){IDLE.place="";IDLE.first_s=20;if(gestureNow())gestureEnd(gestureNow().id,"test");var r=idleTick();return r&&r.why})()');
  const i2 = await J('(function(){IDLE.first_s=0;G.gs.handAt=performance.now();var r=idleTick();G.gs.handAt=-1e9;return r&&r.why})()');
  const i3 = await J('(function(){var out=[];for(var k=0;k<8;k++){var r=idleTick(performance.now()+1);if(gestureNow())gestureEnd(gestureNow().id,"test");out.push(r&&r.ok)}return{plays:IDLE.log.length,ids:IDLE.log.map(function(e){return e.id}),out:out,skips:G.gs.log.filter(function(e){return(e.id==="shift"||e.id==="around")&&e.act==="skip"}).map(function(e){return e.why})}})()');
  ok('[idle] never in a place\'s first seconds (20 s)', /first 20 s/.test(i1 || ''), i1);
  ok('[idle] never while the visitor reads (their own scroll just now)', /the visitor reads/.test(i2 || ''), i2);
  ok('[idle] within its budget: in eight back-to-back chances, one weight shift and one look around (then each waits its 45 s cooldown)', i3.plays === 2 && i3.ids.sort().join() === 'around,shift' && i3.skips.some(w => /cooldown/.test(w)), i3);
  const i4 = await J('(function(){P.profile.audience="expert";var a=idleTick();P.profile.audience="fun";P.profile.motion="reduced";emit("profileChanged","motion");var r=idleTick();P.profile.motion="phone";emit("profileChanged","motion");return[a&&a.why,r&&r.why]})()');
  ok('[idle] Expert: none (Fun only); Reduce Motion: none', /Fun only/.test(i4[0]) && /Reduce Motion/.test(i4[1]), i4);
  await R('IDLE.chance=0.06;IDLE.first_s=20;IDLE.gap_s=25;stopTour();""'); tsec('idle');

  // ---------- [editor] ----------
  if (MUT.includes('editor')) await R('attnMarks=function(){return[]};lgMarks=function(){return[]};""');
  const er = await J('(function(){' + base('expert').replace(/;$/, '') + ';var st=D.tour.guideSteps[2],h=pipe("gstep.first","",st,2),w=pipe("gstep.words","",st,2),l=pipe("gstep.line","",st);P.profile.motion="reduced";emit("profileChanged","motion");var hr=pipe("gstep.first","",st,2);P.profile.motion="phone";emit("profileChanged","motion");' +
    'var d=document.createElement("div");d.innerHTML=h;return{labels:[].map.call(d.querySelectorAll(".row > label"),function(x){return x.textContent.trim()}),marks:[].map.call(d.querySelectorAll("[data-expmark]"),function(x){return x.dataset.expmark}),red:/poses only/.test(hr),words:(w.match(/data-gask="g2\\|(\\w+)\\|/g)||[]).length,line:/REQUEST/.test(l)}})()');
  ok('[editor] the Request\'s rows in place (Kind, Asks the visitor to, On), its rung lines after Says, REQUEST on its line; marks: For Expert "stops at Remind", Reduce Motion "poses only"', ['Kind', 'Asks the visitor to', 'On'].every(x => er.labels.some(l => l.indexOf(x) === 0)) && er.marks.includes('stops at Remind') && er.red && er.words >= 4 && er.line, er);
  const lad = {};
  for (const aud of ['fun', 'expert']) {
    await R(base(aud) + 'goScreen("main");renderPhone(false);ui.tab="guide";ui.op={};ui.op["7.1"]=true;ui.op["gt:ladder"]=true;renderEditor();""');
    await until('!!document.querySelector(\'[data-fo="gt:ladder"] [data-fo="lg:knock"]\')', 10000);
    lad[aud] = await J('[].map.call(document.querySelectorAll(\'[data-fo="gt:ladder"] [data-fo^="lg:"] > summary\'),function(s){return s.textContent.replace(/\\s+/g," ").trim()+"|"+[].map.call(s.querySelectorAll("[data-lgsig]"),function(b){return b.textContent}).join("/")})');
  }
  ok('[editor] 7.1 › Asking the visitor: five rungs, each with both audiences\' times (Fun 1.5 / 3 / 4.5 / 7 s; Expert not played at Come closer and Knock), marked "not for Expert" only for Expert',
    lad.fun.length === 5 && lad.expert.length === 5 && /Fun 1\.5 s/.test(lad.fun[1]) && /Expert not played/.test(lad.fun[3]) && !/not for/.test(lad.fun.join()) && /not for Expert/.test(lad.expert[3]) && /not for Expert/.test(lad.expert[2]), lad);
  await R(restore); tsec('editor');

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  if (MUT.length) console.log('MUTATION: ' + MUT.join(', '));
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.error(e); process.exit(1) });
