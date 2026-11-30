// test15b (Playwright + the installed Edge, about 2.5 min): node tests/test15b.js -> PASS/FAIL per check. Round 80 → 100 % · Time, part 3
// (calls 178, 211, 213, 214; _4.11 §8.2): play through time and the journeys, through the developer's and the visitor's controls.
// [loupe]  the glass fades in as it opens; its edge arrow on the rim points at the next change (its angle the change's direction on the
//          screen) and goes when the glass is dragged onto it (a real drag); Expert's list under it: the section's name and its changes,
//          each its How we know, a found one ticked; Fun none; the glass stays as a scene starts, a film story closes it;
// [stamp]  the Time detective's own art in the album once held (an SVG, the glass over a clock), the glyph's slot before;
// [day]    A day in 1700's day is data: its shares give the rule's day (the same numbers), a real edit of Morning's share in 6.3 moves the
//          day at 30 % of the show; Expert's top bar names the hour by its bell (Prime · Dawn, Vespers · Dusk), a bell typed in 3.1 › Time ›
//          The day (real keys) reaches it; Fun's guide wakes the city as it begins (its line dy_wake, delighted);
// [m1]     the palace's model sinks into the tiles as the years pass 1755 (its clip going down, then gone), rises again on the way back;
//          Reduce Motion: no sink, a cut; the sink is seen over its whole time (an ease-in-out: a quarter, a half, three quarters);
// [g1]     the timeline sort's fly-back: each card that lands stays on the time control's track as a small card at its year, numbered;
//          the marks have a row of their own, never a highlight's or an era's label's spot (their rectangles measured);
// [j3]     The morning of 1 November is a 6.3 journey over the zoom (its stops the zoom's five hours, no problems), Classic and Expert at
//          Normal and Deep only; Watch the morning (a real tap) plays it; its end: the quiet, then the rebuilding line as the wall reaches 1758;
// [dates]  the year's sounds' rows have their demo (the phone on that date, the bed heard) and their volume reaches the phone's signature.
// MUTATE=1 (or a list: arrow, list, stamp, day, bell, sink, lands, j3, quiet, sinkcurve, landrow): no arrow; no list; no art; the rule's
// day; no bell; a cut; no marks; no journey from the zoom; no quiet; the rise's curve backwards; the marks back on the labels' row.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['arrow', 'list', 'stamp', 'day', 'bell', 'sink', 'lands', 'j3', 'quiet', 'sinkcurve', 'landrow'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15b")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";P.profile.length="classic";emit("profileChanged","audience");if(G.story)storyEnd("t15b");if(G.scene)sceneEnd("aborted");if(ui.sort)sortEnd("t15b",true);if(ui.tc)tcHide();if(ui.tl)tlClose();if(ui.city&&ui.city.on)mlClose();timeGlideStop();timeHome("home");LAB.gdToday="";goScreen("main",{stop:"closed"});renderPhone(false);""';
  await R(base); await W(500);
  if (MUT.includes('arrow')) await R('loupeArrow=function(){return null};""');
  if (MUT.includes('list')) await R('tlList=function(){return null};""');
  if (MUT.includes('stamp')) await R('albumMarkArt=function(){return""};""');
  if (MUT.includes('day')) await R('dayKnots=function(){return null};""');
  if (MUT.includes('bell')) await R('jnBellNow=function(){return""};""');
  if (MUT.includes('sink')) await R('modelWallSinking=function(){return null};""');
  if (MUT.includes('lands')) await R('tcLands=function(){return[]};""');
  if (MUT.includes('sinkcurve')) await R('modelSinkAt=function(t,d){return modelRiseAt(Math.max(0,d-t),d)};""');
  if (MUT.includes('landrow')) await R('var st=document.createElement("style");st.textContent=".ts-slider--lands .ts-slider__land{bottom:calc(50% + var(--ts-space-1))!important}.ts-slider--lands .ts-slider__era{bottom:calc(100% + var(--ts-space-1))!important}";document.head.appendChild(st);""');
  if (MUT.includes('j3')) await R('journeyOfZoom=function(){return null};""');
  if (MUT.includes('quiet')) await R('STORY_RULES.quiet_s=0;var e0=stEnd;stEnd=function(s,a,n){s.plan.end.kind="told";return e0(s,a,n)};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const phBox = await p.locator('#ph').boundingBox(), q = await J('ph.getBoundingClientRect().width/ph.offsetWidth');

  // ---------- [loupe] ----------
  const l0 = await J('(function(){tlOpen({});var T0=ui.tl,el=ph.querySelector(".tlp"),an=el.getAnimations().map(function(a){return a.animationName});var a=tlArrow(),f=tlLeft().filter(function(x){return a&&x.id===a.id})[0],m=f&&worldToScreen((f.box.x0+f.box.x1)/2,(f.box.y0+f.box.y1)/2),ar=ph.querySelector(".tlp__arrow");' +
    'return{an:an,arrow:a,deg:m?Math.round(Math.atan2(m.y-T0.y,m.x-T0.x)*180/Math.PI):null,tx:m&&{x:Math.round(m.x),y:Math.round(m.y)},el:!!ar,rot:ar&&ar.style.rotate,c:{x:T0.x,y:T0.y,r:T0.r},list:(ph.querySelector(".tlp-list")||{}).textContent||""}})()');
  ok('[loupe] the glass fades in as it opens (' + l0.an.join(',') + '); its edge arrow on the rim points at the next change (' + (l0.arrow && l0.arrow.id) + ' at ' + l0.deg + '°, drawn ' + l0.rot + ')',
    l0.an.indexOf('tl-in') >= 0 && !!l0.arrow && l0.el && l0.rot === l0.deg + 'deg', l0);
  ok('[loupe] Expert\'s list: "What changed here · By the river" and the section\'s change with its How we know (' + l0.list.slice(0, 120) + ')',
    /^What changed here · By the river/.test(l0.list) && /The Ribeira Palace · Today/.test(l0.list) && /A photo from the Tagus/.test(l0.list), l0);
  // a real drag of the glass onto the change: the arrow goes (the change is inside), the list ticks it once found
  if (l0.tx) {
    const sx = phBox.x + l0.c.x * q, sy = phBox.y + l0.c.y * q, tx = phBox.x + Math.max(80, l0.tx.x) * q, ty = phBox.y + Math.min(l0.tx.y, 700) * q;
    await p.mouse.move(sx, sy); await p.mouse.down(); for (let i = 1; i <= 12; i++) { await p.mouse.move(sx + (tx - sx) * i / 12, sy + (ty - sy) * i / 12); await W(30); } await p.mouse.up(); await W(500);
  }
  const l1 = await J('{arrow:tlArrow(),inside:tlChanges().map(function(f){return f.id}),c:{x:ui.tl.x,y:ui.tl.y}}');
  await R('tlGame("changed");tlDraw();""'); await W(1800);
  const l2 = await J('{found:ui.tl.game.found,read:[].map.call(ph.querySelectorAll(".tlp-list [data-tlrow]"),function(r){return r.dataset.tlrow+":"+!!r.querySelector(".ts-row__tick--read")}),arrow:tlArrow()}');
  ok('[loupe] dragged onto the change (a real drag) the arrow goes (' + JSON.stringify(l1.arrow) + '); held there it is found and ticked in the list; the arrow then points to the next (' + (l2.arrow && l2.arrow.id) + ')',
    l1.arrow === null && l1.inside.indexOf('patch:today') >= 0 && l2.found.indexOf('patch:today') >= 0 && l2.read.indexOf('patch:today:true') >= 0 && !!l2.arrow && l2.arrow.id !== 'patch:today', { l1, l2 });
  const hw = await J('(function(){var o={};tlFinds("changed","c1700","today",99).forEach(function(f){o[f.id]=tlHow(f,"c1700","today")});return o})()');
  ok('[loupe] How we know: the patch its file\'s evidence, the Twin-tower church "Lost in 1755. Today the Igreja de São Paulo stands in its place."',
    /A photo from the Tagus/.test(hw['patch:today'] || '') && hw['place:twin_tower_church'] === 'Lost in 1755. Today the Igreja de São Paulo stands in its place.', hw);
  await R(base + ';P.profile.audience="fun";emit("profileChanged","audience");tlOpen({});""'); await W(500);
  const lf = await J('{list:!!ph.querySelector(".tlp-list"),arrow:!!ph.querySelector(".tlp__arrow")}');
  await R('wmStart(momentById("day1700"),{why:"t15b"});""'); await W(600); const ls = await J('{tl:!!ui.tl,scene:!!G.scene}');
  await R('sceneEnd("aborted");storyPlay("journey:palace_lives",{way:"film",by:"t15b"});""'); await W(600); const lm = await J('{tl:!!ui.tl,story:!!G.story,way:G.story&&G.story.way}');
  ok('[loupe] Fun: no list, the arrow kept; the glass stays as a scene starts (inside it); a story played as a film on the phone closes it',
    !lf.list && lf.arrow && ls.tl && ls.scene && !lm.tl && lm.story, { lf, ls, lm });

  // ---------- [stamp] ----------
  await R(base); await W(300);
  const st0 = await J('(function(){var it={kind:"medal",m:D.wall.medals.filter(function(m){return m.id==="tm_detective"})[0],entry:"medal:tm_detective"},d=document.createElement("div");d.innerHTML=albumStamp(it,"m");return!!d.querySelector(".ts-stamp__art svg")})()');
  await R('var M=D.wall.medals.filter(function(m){return m.id==="tm_detective"})[0];albumStampAdd("medal:tm_detective",{kind:"medal",m:M,entry:"medal:tm_detective"});goScreen("album");renderPhone(false);""'); await W(700);
  const st1 = await J('(function(){var e=ph.querySelector(\'[aria-label="Time detective"]\');return e?{got:e.classList.contains("ts-stamp--got"),svg:!!e.querySelector(".ts-stamp__art svg circle.ts-stamp__lens"),glyph:!!e.querySelector(":scope > .ts-icon")}:null})()');
  ok('[stamp] the Time detective\'s own art (the glass over a clock) in the album once held; before, its slot (no art)', st0 === false && !!st1 && st1.got && st1.svg && !st1.glyph, { st0, st1 });
  await R('P.found=(P.found||[]).filter(function(x){return x!=="medal:tm_detective"});""');

  // ---------- [day] ----------
  await R(base); await W(300);
  const dk = await J('(function(){var m=momentById("day1700"),A=axisOf("day"),k=dayKnots(m,A,"classic"),q=dayKnots(m,A,"quick"),v=[0,30,42,60,74,92,100].map(function(t){return dayShowV(100,t,{knots:k})}),r=[0,30,42,60,74,92,100].map(function(t){return dayShowV(100,t,{})});return{k:k,q:q,v:v,r:r}})()');
  ok('[day] A day in 1700\'s day is data: its shares (dawn 0, morning 42, dusk 74, night 92 %; Quick 0, 50, 96, no night) give the rule\'s day, the same numbers',
    JSON.stringify(dk.k) === '[[0,0],[0.42,1],[0.74,2],[0.92,3]]' && JSON.stringify(dk.q) === '[[0,0],[0.5,1],[0.96,2]]' && dk.v.join() === dk.r.join(), dk);
  await R('ui.tab="exp";ui.level=9;ui.moment="day1700";Object.keys(ui.op).forEach(function(k){if(k.indexOf("mom:")===0)ui.op[k]=false});ui.op["mom:day1700"]=true;renderAll(false);""'); await W(700);
  const i = await J('D.wall.moments.map(function(m){return m.id}).indexOf("day1700")'), j = await J('momentById("day1700").day.map(function(d){return d.stop}).indexOf("morning")');
  const box = p.locator('#ed input[data-num="@D.wall.moments.' + i + '.day.' + j + '.at"]').first();
  await box.scrollIntoViewIfNeeded(); await box.fill('20'); await box.press('Enter'); await W(500);
  const de = await J('(function(){var m=momentById("day1700"),A=axisOf("day");return{at:m.day[' + j + '].at,v30:dayShowV(100,30,{knots:dayKnots(m,A,"classic")})}})()');
  await p.locator('#undo').first().click(); await W(400); const du = await J('momentById("day1700").day[' + j + '].at');
  ok('[day] 6.3 › A day in 1700 › Morning · at: a real edit to 20 % moves the day at 30 % of the show past the morning (' + de.v30 + ', the rule ' + dk.r[1] + '); one Undo (a real click) back to 42',
    +de.at === 20 && de.v30 > 1 && de.v30 > dk.r[1] && +du === 42, { de, du });
  await R(base + ';wmStart(momentById("day1700"),{why:"t15b"});""'); await W(1500);
  const b0 = await J('(ph.querySelector(".ws-top")||{}).textContent||""'); await R('G.scene.t=60;""'); await W(900); const b1 = await J('(ph.querySelector(".ws-top")||{}).textContent||""');
  ok('[day] Expert\'s top bar names the hour by its bell: "' + b0 + '" at the start, "' + b1 + '" at 60 s', /^Prime · Dawn/.test(b0) && /^Vespers · Dusk/.test(b1), { b0, b1 });
  await R(base + ';ui.tab="places";ui.level=9;["wall:time","tm:day","tms:day:dusk"].forEach(function(k){ui.op[k]=true});renderAll(false);""'); await W(700);
  const bf = p.locator('#ed input[data-path$=".bell.en"]').nth(2);
  const bpath = await bf.getAttribute('data-path'); await bf.scrollIntoViewIfNeeded(); await bf.fill(''); await bf.pressSequentially('Evensong', { delay: 20 }); await W(500);
  await R('wmStart(momentById("day1700"),{why:"t15b"});""'); await W(900); await R('G.scene.t=60;""'); await W(900); const b2 = await J('(ph.querySelector(".ws-top")||{}).textContent||""');
  await R('if(G.scene)sceneEnd("aborted");axisOf("day").stops.filter(function(s){return s.id==="dusk"})[0].bell.en="Vespers";""');
  ok('[day] 3.1 › Time › The day › Dusk › Its bell typed "Evensong" (real keys, ' + bpath + ') reads in the top bar at dusk ("' + b2 + '")', /dusk\.bell\.en$|stops\.2\.bell\.en$/.test(bpath) && /^Evensong · Dusk/.test(b2), { bpath, b2 });
  await R(base + ';P.profile.audience="fun";emit("profileChanged","audience");""');
  const wk = await J('(function(){wmStart(momentById("day1700"),{why:"t15b"});var s=G.scene;return{beat:s&&TXT(s.sc.words.beat),fun:s&&s.plan.version,mood:azMood()}})()');
  ok('[day] Fun: the guide wakes the city as the show begins ("' + (wk.beat || '').slice(0, 40) + '…", delighted: ' + wk.mood + ')', /^Wake up, Lisbon!/.test(wk.beat || '') && wk.fun === 'fun' && wk.mood === 'big', wk);

  // ---------- [m1] ----------
  await R(base + ';modelWallReplay();""'); await W(3200);
  const m0 = await J('{cv:!!ph.querySelector("[data-m3dwall=\\"ribeira_palace\\"]"),rise:(modelNow().rise.ribeira_palace||{}).how}');
  await R('setTime("years",stopIndex("years","rebuild"),"visitor");""'); await W(250);
  const m1 = await J('(function(){var S=modelNow().sink.ribeira_palace;return{cv:!!ph.querySelector("[data-m3dwall=\\"ribeira_palace\\"]"),how:S&&S.how,d:S&&S.d,f:S&&S.f}})()');
  await W(2400); const m2 = await J('{cv:!!ph.querySelector("[data-m3dwall=\\"ribeira_palace\\"]"),sink:Object.keys(modelNow().sink)}');
  await R('setTime("years",stopIndex("years","c1700"),"visitor");""'); await W(400); const m3 = await J('{cv:!!ph.querySelector("[data-m3dwall=\\"ribeira_palace\\"]"),f:(modelNow().rise.ribeira_palace||{}).f}');
  ok('[m1] the palace\'s model, standing at c. 1700, sinks into the tiles as the years pass 1755 (its rise backwards: ' + m1.how + ', ' + m1.d + ' s, now ' + (m1.f && m1.f.toFixed(2)) + '), then is gone; back to c. 1700 it rises again',
    m0.cv && m0.rise === 'rise' && m1.cv && m1.how === 'rise' && m1.d > 0 && m1.f > 0 && m1.f < 1 && !m2.cv && m2.sink.length === 0 && m3.cv, { m0, m1, m2, m3 });
  await R(base + ';LAB.phone=LAB.phone||{};LAB.phone.reduce=true;emit("profileChanged","motion");modelWallReplay();""'); await W(1500);
  await R('setTime("years",stopIndex("years","rebuild"),"visitor");""'); await W(250); const mr = await J('{cv:!!ph.querySelector("[data-m3dwall=\\"ribeira_palace\\"]"),sink:Object.keys(modelNow().sink)}');
  await R('LAB.phone.reduce=false;emit("profileChanged","motion");""');
  ok('[m1] Reduce Motion: no sink, the model goes at once (a cut)', !mr.cv && mr.sink.length === 0, mr);
  // (80 → 100 % · The map, step 0) the sink is seen over its whole time: its clip at a quarter, a half and three quarters of it
  const sc = await J('[0.25,0.5,0.75].map(function(k){return Math.round(modelSinkAt(k*1.6,1.6)*100)/100})');
  ok('[m1] the sink is seen going down over its whole time (an ease-in-out): its clip at a quarter, half and three quarters ' + sc.join(', ') + ' (over 0.75, 0.4-0.6, under 0.25)',
    sc[0] > 0.75 && sc[1] > 0.4 && sc[1] < 0.6 && sc[2] < 0.25, sc);

  // ---------- [g1] ----------
  await R(base); await W(300);
  await R('sortStart("t15b");""'); await W(900); await R('var X=ui.sort;X.order=X.deck.slice();sortFly();""');
  let g = null; for (let k = 0; k < 40; k++) { await W(250); g = await J('(function(){var X=ui.sort;if(!X)return{gone:true};return{landed:X.landed,n:X.deck.length,marks:[].map.call(ph.querySelectorAll(".tc .ts-slider__land"),function(e){return{n:e.textContent,left:parseFloat(e.style.left),label:e.getAttribute("aria-label"),op:getComputedStyle(e).opacity}}),want:(ui.tc&&ui.tc.lands||[]).map(function(l){return Math.round(tcFracOf(timeVOf("years",l.y))*1000)/10})}})()'); if (g.gone || g.landed >= 3 && g.marks.length === g.landed) break; }
  const gh = await J('(function(){var L=[].map.call(ph.querySelectorAll(".tc .ts-slider__land"),function(e){return e.getBoundingClientRect()}),B=[].map.call(ph.querySelectorAll(".tc .ts-slider__band em,.tc .ts-slider__era em"),function(e){return{t:e.textContent,r:e.getBoundingClientRect()}}),hit=[];L.forEach(function(a,i){B.forEach(function(b){var r=b.r;if(r.width&&a.left<r.right&&a.right>r.left&&a.top<r.bottom&&a.bottom>r.top)hit.push((i+1)+" over "+b.t)})});return{marks:L.length,labels:B.length,hit:hit}})()');
  ok('[g1] the fly-back: each card that lands stays on the time control\'s track as a small card at its year, numbered (' + (g.marks || []).map(x => x.n + '@' + x.left + '%').join(' ') + ')',
    !g.gone && g.marks.length >= 2 && g.marks.length === g.landed && g.marks.every((x, k) => x.n === String(k + 1) && Math.abs(x.left - g.want[k]) < 0.11 && /·/.test(x.label) && x.op === '1'), g);
  ok('[g1] the marks and the labels of the highlights and the eras never share a spot (' + gh.marks + ' marks, ' + gh.labels + ' labels' + (gh.hit.length ? ': ' + gh.hit.join(', ') : '') + ')',
    gh.marks >= 3 && gh.labels > 0 && gh.hit.length === 0, gh);
  await R('if(ui.sort)sortEnd("t15b",true);""');

  // ---------- [j3] ----------
  const jp = await J('(function(){var m=momentById("morning_1755"),s=storyOf("journey:morning_1755");return{problems:journeyProblems(D.wall.moments),stops:(m.stops||[]).map(function(x){return x.key}),beats:s?s.beats.map(function(x){return storyBeatWhen(x).zoom.stop}):[],kind:s&&s.kind,sure:s&&s.sure,end:s&&s.end.kind,' +
    'q:!!journeyOfZoom("hl_quake","expert","quick"),f:!!journeyOfZoom("hl_quake","fun","classic"),e:!!journeyOfZoom("hl_quake","expert","deep"),c:!!journeyOfZoom("hl_quake","classic","classic"),tell:!!(axisHighlights("years")[0]||{}).telling}})()');
  ok('[j3] The morning of 1 November is a 6.3 journey over the zoom: its stops the five hours (' + jp.beats.join(' ') + '), no problems, History · medium, its end the quiet; Classic and Expert at Normal and Deep only (never Fun, never Quick); the highlight keeps no telling',
    jp.problems.length === 0 && jp.stops.join() === 'z_morning,z_shock,z_wave,z_fire,z_after' && jp.beats.join() === jp.stops.join() && jp.kind === 'history' && jp.sure === 'medium' && jp.end === 'quiet' && !jp.q && !jp.f && jp.e && jp.c && !jp.tell, jp);
  await R(base + ';tcShow({host:"menu"});var h=axisHighlights("years")[0];setTime("years",hlSpanV("years",h).v0,"visitor");setZoom(h.id,0,"visitor");tcDraw();""'); await W(700);
  const w = p.locator('#ph .tc [data-tc="zwatch"]'); const wn = await w.count();
  if (wn) { await w.first().click(); await W(900); }
  const j1 = await J('{id:G.story&&G.story.id,steps:G.story&&G.story.steps.map(function(x){return x.k}).join(",")}');
  await R('var s=G.story;if(s){var k=s.steps.map(function(x){return x.k}).indexOf("end");stGo(k)}""'); await W(700);
  const j2 = await J('{cap:(ph.querySelector(".st-cap")||{}).textContent||"",stop:axisOf("years").stops[timeStop("years",timeState().years)].id}');
  await W(3200); const j3 = await J('{cap:(ph.querySelector(".st-cap")||{}).textContent||"",stop:axisOf("years").stops[timeStop("years",timeState().years)].id,log:G.story?G.story.log.map(function(l){return l.what}).slice(-3):[]}');
  ok('[j3] Watch the morning (a real tap) plays the journey (' + j1.id + '); at its end the quiet (no words), then the rebuilding line as the wall reaches 1758 ("' + j3.cap.slice(0, 50) + '…", ' + j3.stop + ')',
    wn === 1 && j1.id === 'journey:morning_1755' && /hook/.test(j1.steps) && !/Within three years/.test(j2.cap) && /Within three years, new streets/.test(j3.cap) && j3.stop === 'rebuild', { wn, j1, j2, j3 });
  await R('if(G.story)storyEnd("t15b");""');

  // ---------- [dates] ----------
  await R(base); await W(300);
  const dd = await J('(function(){var k0="D.wall.dateSounds.0.clip",k1="D.wall.dateSounds.0.vol",d0=rowDemoOf(k0),d1=rowDemoOf(k1);if(d0)d0.act();swTick();var n=soundWalkNow()||{};LAB._stKey="@"+k1;var a=modelSig();var x=D.wall.dateSounds[0],v=x.vol;x.vol=10;var b2=modelSig();x.vol=v;LAB._stKey=null;' +
    'return{demo:!!d0&&!!d1,today:LAB.gdToday,date:n.date,g:n.g&&n.g.date,why:n.why,sig:a!==b2}})()');
  ok('[dates] 13 June\'s sound and volume rows have their demo (the phone on ' + dd.today + ', the walk on the date: ' + dd.date + '), and a volume change reaches the phone\'s signature',
    dd.demo && /-06-13$/.test(dd.today) && dd.date === '06-13' && dd.sig, dd);
  await R('LAB.gdToday="";""');

  ok('no page error', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL crashed: ' + (e && e.stack || e)); }
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
