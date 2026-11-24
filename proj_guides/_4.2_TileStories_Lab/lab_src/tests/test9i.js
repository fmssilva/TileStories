// g5 checks (Playwright + the installed Edge): node test9i.js -> PASS/FAIL per check
// Guidance, round 5 (_3.8 section 8), on merge P3.5b7c's model (call 45): how much the mascot speaks is Overall › Talkativeness, two
// fields by Audience × Visit length, the pace (a tip at most every N s) and the ratio (each kind's weight at the start and at the end of
// the visit); no preset, no Talkativeness multiplier, no audience's Guidance level, no kind's cap or gap.
// 1. The ratio as data: a change moves the score (pure, on gdScore), the kinds' read-backs and its lines follow, the Editor's table
// writes the scope bar's cell by real keys; 2. the pace on the scheduler (pure: from one tip's start, doubled after three ignored) and in
// the Editor (its slider writes the bar's cell only); 3. the audiences: App › Profiles has no Guidance level; Who's exploring and Settings
// (real clicks) put that audience's own cells in force; 4. Simulate a visit: each scripted visitor's timeline against its expected counts
// and order on Expert · Classic (Instant, in the page, no real-time wait), deterministic, the real gdPick; a slower and a faster pace;
// 5. a dot tapped (by the mouse) shows its item on the phone; a drag scrubs; Play; 6. the ×10 demos: a change re-running the simulator and
// naming what moved; the pace's countdown; every Talkativeness row's demo; 7. the three scenes in Ask Azu's console.
// MUTATE=1 node test9i.js runs it with the ratio and the pace ignored (every weight 100, no pace): the checks named [ratio] and [pace]
// turn red.
const { chromium, labUrl } = require('./pw');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 90000 }); await p.waitForTimeout(500);
  const R = src => p.evaluate(s => LAB.run(s), src); const W = ms => p.waitForTimeout(Math.min(ms, 500));
  const until = async (src, ms) => { const t0 = Date.now(); while (Date.now() - t0 < ms) { if (await R(src)) return true; await W(60); } return false; };
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  if (process.env.MUTATE) { await R('gdRatioAt=function(){return 100};gdPace=function(){return 0}'); console.log('MUTATION: the ratio and the pace ignored (every weight 100, no pace)'); }
  const base = 'LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;P.profile.motion="phone";P.profile.mode="phone";P.profile.lang="en";LAB.rowDemo=false;D.guide.gbtn="both";D.guide.mascot=true;D.guide.life="lively";D.poi.solemn=false;D.card.hints.on=true;' +
    'LAB.gdToday="2026-03-10";P.profile.audience="expert";P.profile.length="classic";D.app.onboarding.askAudience="card";P.profile.asked=true;G.gd.manual=true;gdStop("test");gdResetVisitor();G.gd.demo=false;gdChip(null);if(G.on)stopTour();setOverlay("ask",false);setOverlay("settings",false);setOverlay("menu",false);setWall("ribeira");ui.view="main";ui.stop="closed";renderPhone(false);';
  const edOpen = op => R(`ui.tab="guide";ui.level=1;ui.op=${op};renderEditor()`);
  const EC = 'audience:expert|length:classic';

  // ---------- 1. the ratio: data, read by gdScore ----------
  await R(base);
  const rt = await R('var sc=function(kind,s){var it=Object.assign({},gdItems().filter(function(x){return x.kind===kind})[0],{importance:1,along:"kind"});return Math.round(gdScore(it,gdItems(),{visits:1,visit:{at:0,items:{}},ever:{items:{}},used:{}},{tau:120},0,{s:s}).kind*1000)/1000};' +
    'var k="' + EC + '",Rt=D.guidance.ratio,keep=JSON.stringify(Rt),a=[sc("app",0),sc("app",0.5),sc("app",1),sc("content",0),sc("content",1)],d=JSON.stringify([gdRatio("app"),gdRatio("content"),gdRatio("fun")]);' +
    'Rt.app.start[k]=35;Rt.app.end[k]=5;Rt.content.start[k]=40;Rt.content.end[k]=90;var b=[sc("app",0),sc("app",0.5),sc("app",1),sc("content",0),sc("content",1)];D.guidance.ratio=JSON.parse(keep);[a,b,d,typeof GD_MIX,typeof gdMix,"mix" in D.guidance]');
  ok('[ratio] the ratio is data, read for the visitor\'s options: Expert · Classic App 55 → 10, Content 40 → 80, Fun 5 → 10 (a straight line: App 0.325 halfway); a change to its cells moves gdScore (App 35 → 5, Content 40 → 90); no Mix left',
    JSON.stringify(rt[0]) === '[0.55,0.325,0.1,0.4,0.8]' && JSON.stringify(rt[1]) === '[0.35,0.2,0.05,0.4,0.9]' && rt[2] === '[[55,10],[40,80],[5,10]]' && rt[3] === 'undefined' && rt[4] === 'undefined' && rt[5] === false, rt);
  ok('[ratio] ...with the changed cells Content wins on arrival over App (40 against 35: the order across kinds is the ratio)', rt[1][3] > rt[1][0], rt);
  // the Editor's table: a number typed (real keys) in a cell writes the bar's cell; the kind's read-back and the lines follow
  await R(base); await edOpen('{gt4:true,"gd:overall":true,"gd:app":true}'); await W(200);
  const rc0 = await R('JSON.stringify(D.guidance.ratio.app.start)').then(JSON.parse);
  const cell = p.locator('#ed input[data-num="@D.guidance.ratio.app.start"]').first(); await cell.scrollIntoViewIfNeeded(); await cell.click(); await p.keyboard.press('Control+A'); await p.keyboard.type('45'); await p.keyboard.press('Tab'); await W(300);
  const mt = await R('[JSON.stringify(D.guidance.ratio.app.start),(ed.querySelector(\'[data-fo="gd:app"] .note.gdmix\')||{}).textContent,ed.querySelectorAll(\'[data-fo="gd:overall"] .gdratiot input[data-num^="@D.guidance.ratio."]\').length,(ed.querySelector(\'.gdcurve line[stroke="#E2C36B"]\')||{getAttribute:function(){return""}}).getAttribute("y1"),(ed.querySelector(".gdratiot")||{}).textContent]');
  const rc1 = JSON.parse(mt[0]);
  ok('[ratio] Overall › Talkativeness › The ratio: a 3 × 2 table (App, Content, Fun at the start and at the end); 45 typed (real keys) in App at the start writes Expert · Classic\'s cell only; App\'s read-back says 45 %, its line starts at 45',
    rc1[EC] === 45 && Object.keys(rc0).filter(k => k !== EC).every(k => rc1[k] === rc0[k]) && /^Its weight along the visit \(Expert · Classic, Overall › Talkativeness › The ratio\): 45 % at the start, 10 % at the end/.test(mt[1] || '') && mt[2] === 6 && mt[3] === '73.6', mt);
  ok('...Fun\'s row is there and weighs Fun\'s items', /Fun/.test(mt[4] || '') && !!(await R('D.guidance.kinds.some(function(k){return k.id==="fun"})&&gdItems().filter(function(x){return x.kind==="fun"})[0].kindRatio[1]===10')), mt[4]);
  await R('D.guidance.ratio.app.start["' + EC + '"]=55;renderEditor()');

  // ---------- 2. the pace: from one tip's start to the next ----------
  const tp = await R(base + 'var items=gdItems(),V={visits:1,visit:{n:1,at:0,lastEnd:108000,items:{opening:{shown:1,last:0,end:9000}},starts:[0,100000],away:0,ignoredRun:0,breathMul:1,rest:{},fewer:{},cards:0},ever:{items:{}},used:{}},' +
    'ctx=function(p){return Object.assign(gdCtxBase(),{pace:p,onWall:true,marker:{id:"painting",name:"Ribeira Palace",x:200,y:300,middle:true},gbtn:null,central:null,covers:{},stillSince:-Infinity,returning:false,cues:{}})},w=function(p){return gdWhyNot(items,V,ctx(p),120000,"tapmarker")};' +
    'var a=w(15),b=w(30);V.visit.breathMul=2;V.visit.ignoredRun=3;var c=w(15);[a,b,c,gdCtxBase().pace,gdPace({audience:"fun",length:"quick"})]');
  ok('[pace] on the scheduler (pure): 20 s after a tip started, a pace of 15 s lets Tap a marker show; 30 s holds it ("the pace: a tip at most every 30 s: 10 s left"); three ignored double it ("every 30 s (×2: 3 ignored in a row)")',
    /it shows next/.test(tp[0]) && /the pace: a tip at most every 30 s: 10 s left/.test(tp[1]) && /the pace: a tip at most every 30 s \(×2: 3 ignored in a row\): 10 s left/.test(tp[2]), tp);
  ok('[pace] ...the context reads the visitor\'s cell: Expert · Classic 50 s; Fun · Quick 30 s', tp[3] === 50 && tp[4] === 30, tp.slice(3));
  await R(base); await edOpen('{gt4:true,"gd:overall":true}'); await W(150);
  const pc0 = await R('JSON.stringify(D.guidance.pace)').then(JSON.parse);
  const ps = p.locator('#ed input[type="range"][data-num="@D.guidance.pace"]').first(); await ps.scrollIntoViewIfNeeded(); await ps.focus(); await p.keyboard.press('ArrowRight'); await W(300);
  const pr = await R('[JSON.stringify(D.guidance.pace),gdCtxBase().pace,[].map.call(ed.querySelectorAll(\'[data-fo="gd:overall"] .sub2.gdtalkh,[data-fo="gd:overall"] [data-varies]\'),function(x){return x.textContent}),[].map.call(ed.querySelectorAll(\'[data-fo="gd:overall"] .row > label\'),function(l){return l.firstChild.textContent}).slice(0,4)]');
  const pc1 = JSON.parse(pr[0]);
  ok('[pace] Overall › Talkativeness › The pace: a real key on its slider (→) writes Expert · Classic\'s cell only (50 → 55), in force at once; the group named Talkativeness, its rows marked "varies"; Overall reads Guidance, The pace, The ratio, Remember across visits',
    pc1[EC] === 55 && Object.keys(pc0).filter(k => k !== EC).every(k => pc1[k] === pc0[k]) && pr[1] === 55 && /^Talkativeness/.test(pr[2][0] || '') && pr[2].filter(x => x === 'varies').length === 2 && JSON.stringify(pr[3]) === '["Guidance","The pace (s)","The ratio","Remember across visits"]', pr);
  await R('D.guidance.pace["' + EC + '"]=50;renderEditor()');

  // ---------- 3. the audiences: their own cells, no Guidance level of their own ----------
  // merge P6.3 (call 75 d, edit in place): 1.1's Audience is one foldout per audience (aud:expert, aud:fun), its rows inside
  await R(base + 'ui.tab="app";ui.level=1;ui.op={"ap:prof":true,s8look:true,"aud:expert":true,"aud:fun":true};renderEditor()'); await W(200);
  const ar = await R('[].map.call(ed.querySelectorAll(\'[data-fo="s8look"] [data-fo^="aud:"] .row > label\'),function(l){return l.childNodes[0].textContent})');
  ok('App › Profiles › Audience has no Guidance level row (how much the mascot speaks is Guide › 7.4 › Overall › Talkativeness)', ar.indexOf('Guidance level') < 0 && ar.indexOf('The mascot') >= 0, ar);
  await R('ui.tab="guide";ui.level=1;ui.op={};renderEditor()'); await W(500);
  await R(base + 'P.profile.asked=false;ui.view="main";ui.stop="half";renderPhone(false)'); await until('!!ph.querySelector(\'.onb [data-onb="fun"]\')', 3000);
  await p.locator('.onb [data-onb="fun"]').click(); await W(300);
  const af = await R('[audienceNow(),gdCtxBase().pace,gdItems().filter(function(x){return x.kind==="fun"})[0].kindRatio]');
  await R('setOverlay("settings",true);ui.stop="half";renderPhone(false)'); await until('!!ph.querySelector(\'[data-prof="audience|expert"]\')', 2000);
  await p.locator('[data-prof="audience|expert"]').first().click(); await W(300);
  const ae = await R('[audienceNow(),gdCtxBase().pace,gdItems().filter(function(x){return x.kind==="fun"})[0].kindRatio]');
  await R('setOverlay("settings",false);renderAll(true)'); await W(200);
  ok('[aud] Who\'s exploring puts the audience\'s own cells in force: Fun tapped on the first card → Fun · Classic\'s pace 35 s and Fun 20 → 45; Expert in Settings → Expert · Classic\'s 50 s and Fun 5 → 10', JSON.stringify(af) === '["fun",35,[20,45]]' && JSON.stringify(ae) === '["expert",50,[5,10]]', { af, ae });

  // ---------- 4. Simulate a visit: each scripted visitor (Instant, in the page), Expert · Classic ----------
  const sim = await R(base + 'var o={};GD_SIM_SCRIPTS.forEach(function(sc){var r=gdSimulate(sc.id),s=gdSimSum(r,15),t=r.dots.filter(function(d){return!d.cue&&d.t<900000});o[sc.id]={s:[s.tips,s.app,s.content,s.fun,s.cues,s.perMin,s.over,s.first,s.appBefore],order:t.map(function(d){return d.base}),gaps:t.slice(1).map(function(d,i){return d.t-t[i].t}),tours:r.quiet.filter(function(q){return q.cls==="tour"}).length,learned:r.learned.map(function(l){return gdClock(l.t)+" "+l.why}),first:r.dots[0]&&r.dots[0].text,same:JSON.stringify(gdSimulate(sc.id))===JSON.stringify(r)}});o');
  const S5 = (id, arr) => JSON.stringify(sim[id].s) === JSON.stringify(arr);
  const apart = id => Math.min(...sim[id].gaps) >= 50000;
  ok('[pace] Simulate a visit · First visit (Expert · Classic, a tip at most every 50 s): 14 tips in 15 min, App 5, Content 6, Fun 3 (and 6 card cues), at most 2 a minute, none over a sentence; App first (the opening, Tap a marker, Ask about the view), then Content; no two tips closer than 50 s; its one tour whole (Fun is held in a tour)',
    S5('first', [14, 5, 6, 3, 6, 2, 0, 'app', 3]) && JSON.stringify(sim.first.order.slice(0, 4)) === '["opening","tapmarker","askview","inview"]' && apart('first') && sim.first.tours === 1 && sim.first.order.indexOf('water') < 0, sim.first);
  ok('...Fast learner (opens the card at 0:25, hears a tour step): 11 tips, App 3, Content 6, Fun 2 (3 cues); Content from the 2nd tip; two tours (its own, and the Terreiro do Paço\'s from its tapped remark)', S5('fast', [11, 3, 6, 2, 3, 2, 0, 'app', 1]) && sim.fast.order[1] === 'inview' && sim.fast.tours === 2 && apart('fast'), sim.fast);
  ok('...Idle (ignores every tip): 9 tips, App 7, Content 2, no cue; the pace ×2 after three ignored, ×4 after six', S5('idle', [9, 7, 2, 0, 0, 2, 0, 'app', 4]) && /3 ignored in a row: the pace ×2 \(a tip at most every 100 s\)/.test(sim.idle.learned[0] || '') && /6 ignored in a row: the pace ×4 \(a tip at most every 200 s\)/.test(sim.idle.learned[1] || ''), sim.idle);
  ok('...Tour lover (starts tours): 9 tips, App 5, Content 2, Fun 2 (3 cues); four tours on the Quiet lane, whole (Fun is held in a tour)', S5('tour', [9, 5, 2, 2, 3, 2, 0, 'app', 2]) && sim.tour.tours === 4 && sim.tour.order.filter(x => x === 'water' || x === 'cookie').length === 0, sim.tour);
  ok('...Expert (a returning visitor who has used everything): 8 tips, App 1 (Welcome back), Content 6, Fun 1; no App tip after the opening', S5('expert', [8, 1, 6, 1, 3, 2, 0, 'app', 1]) && /^Welcome back/.test(sim.expert.first || '') && sim.expert.order.slice(1).every(x => x === 'inview' || x === 'ptjoke' || x === 'joke'), sim.expert);
  ok('...deterministic: the same script gives the same timeline (each run twice)', Object.keys(sim).every(k => sim[k].same), Object.keys(sim).map(k => k + ' ' + sim[k].same));
  const real = await R(base + 'var n=0,__p=gdPick;gdPick=function(){n++;return __p.apply(null,arguments)};var r;try{r=gdSimulate("first")}finally{gdPick=__p}[n,r.dots.length,String(gdSimRun).indexOf("gdPick(")>0&&!/gd(Gate|Check|All|TourGate)\\(/.test(String(gdSimRun))]');
  ok('...the real scheduler: gdPick is asked at the ticks with nothing showing (thousands over 20 min), no copy of it', real[0] > 3000 && real[1] > 10 && real[2] === true, real);
  const qs = await R(base + 'var k="' + EC + '",keep=D.guidance.pace[k],b=gdSimSum(gdSimulate("first"),15);D.guidance.pace[k]=90;var q=gdSimSum(gdSimulate("first"),15);D.guidance.pace[k]=20;var c=gdSimSum(gdSimulate("first"),15);D.guidance.pace[k]=keep;[b.tips,q.tips,q.perMin,c.tips,c.perMin]');
  ok('[pace] a slower pace (90 s) makes the simulated first visit quieter (fewer tips in 15 min, at most 1 a minute); a faster one (20 s) allows 3 a minute', qs[1] < qs[0] && qs[2] === 1 && qs[4] === 3 && qs[3] > qs[0], qs);

  // ---------- 5. the timeline in the Editor: a dot tapped, a drag, a skip ----------
  await R(base); await edOpen('{gt0:true,"gd:sim":true}'); await R('setOpt("ui.gdSim","first")'); await W(300);
  const tl = await R('var s=ed.querySelector("[data-gdsimsvg]"),lanes=[].map.call(s.querySelectorAll(".gdlab"),function(x){return x.textContent}),g=[].map.call(s.querySelectorAll(".gddot .gdd"),function(c){return[+c.getAttribute("cx"),+c.getAttribute("cy"),+c.getAttribute("r")]}),m=1e9;' +
    'g.forEach(function(a,i){g.forEach(function(b2,j){if(j>i&&a[1]===b2[1])m=Math.min(m,Math.abs(a[0]-b2[0])-a[2]-b2[2])})});[lanes,s.querySelectorAll(".gdq").length,m,s.querySelectorAll(".gddot.many").length,(ed.querySelector("#gdsimsum")||{}).textContent,s.getBoundingClientRect().width<=ed.querySelector(\'[data-fo="gd:sim"] > .inner\').getBoundingClientRect().width]');
  ok('The timeline: lanes App / Content / Fun / Quiet, the quiet spans drawn, the dots apart (never touching: ' + Math.round(tl[2]) + ' px between the closest) or merged into a count; it fits the Editor; the summary under it',
    JSON.stringify(tl[0]) === '["App","Content","Fun","Quiet"]' && tl[1] > 10 && tl[2] >= 3 && tl[3] >= 1 && /^14 tips in 15 min: App 5, Content 6, Fun 3 \(and 6 card cues\); at most 2 a minute; none over a sentence/.test(tl[4]) && tl[5], tl);
  const dot = await R('var res=gdSimNow(),i=res.dots.map(function(d){return d.id}).indexOf("inview:square"),g=ed.querySelector(\'[data-gdsimdot="\'+i+\'"]\');g.scrollIntoView({block:"center"});var r=g.querySelector(".gdd").getBoundingClientRect();[r.left+r.width/2,r.top+r.height/2,i,res.dots[i].text]');
  await p.mouse.click(dot[0], dot[1]); await until('!!(G.gd.cur&&ph.querySelector(".gdbub:not(.gd-out)"))', 2500); await W(400);
  const dt = await R('[G.gd.cur&&G.gd.cur.item.id,G.gd.cur&&G.gd.cur.pull,(ph.querySelector(".gdbub:not(.gd-out)")||{}).textContent,(ph.querySelector(".gdchip")||{}).textContent,(ed.querySelector("#gdsimnow")||{}).textContent,gdOverWords(),(camView().central||{}).id,JSON.stringify(P.gdVisitor.visit.items)]');
  ok('A dot tapped (the mouse on Terreiro do Paço\'s remark at 5:04): the phone turns to that point and shows the remark as it was said, a demo (no memory); the read-out says when, the line and why', dt[0] === 'inview:square' && dt[1] === true && dt[2] === dot[3] && /^Simulated · First visit · 5:04/.test(dt[3]) && /^5:04–5:12 · Content · Terreiro do Paço in the middle/.test(dt[4]) && /why: Terreiro do Paço in the middle, the phone still/.test(dt[4]) && dt[5] === 0 && dt[6] === 'square' && dt[7] === '{}', dt);
  const mg = await R('var g=ed.querySelector("[data-gdsimsvg] .gddot.many");g.scrollIntoView({block:"center"});var r=g.querySelector(".gdd").getBoundingClientRect();[r.left+r.width/2,r.top+r.height/2,g.dataset.gdsimn.split(",").length]');
  await p.mouse.click(mg[0], mg[1]); await W(400);
  const pk = await R('[ed.querySelectorAll("#gdsimpick [data-gdsimpick]").length]'); const cueBtn = await R('var b=[].filter.call(ed.querySelectorAll("#gdsimpick [data-gdsimpick]"),function(x){return/\\(cue\\)/.test(x.textContent)})[0];b?b.dataset.gdsimpick:null');
  if (cueBtn) await p.locator(`#gdsimpick [data-gdsimpick="${cueBtn}"]`).click(); await until('!!(G.gd.cur&&G.gd.cur.cue)', 2500);
  const cq = await R('[G.gd.cur&&G.gd.cur.item.id,G.gd.cur&&G.gd.cur.cue,ui.stop,gdSimNow().dots[' + (cueBtn || 0) + '].id]');
  ok('...a merged count tapped lists its items, each a button; a cue among them shows on the card at its element', pk[0] === mg[2] && pk[0] > 1 && cq[1] === true && cq[0] === cq[3] && /half|full/.test(cq[2]), { mg, pk, cq });
  // a drag along the timeline: the playhead to the tour (quiet), the read-out in the scheduler's own words
  const tx = await R('var s=ed.querySelector("[data-gdsimsvg]"),r=s.getBoundingClientRect(),W=+s.getAttribute("width"),res=gdSimNow(),q=res.quiet.filter(function(x){return x.cls==="tour"})[0],mid=(q.from+q.to)/2,x=70+(W-82)*mid/GD_SIM_MS;s.scrollIntoView({block:"center"});r=s.getBoundingClientRect();[r.left+x*r.width/W,r.top+r.height-20,r.left+(x-40)*r.width/W,mid]');
  await p.mouse.move(tx[2], tx[1]); await p.mouse.down(); await p.mouse.move((tx[0] + tx[2]) / 2, tx[1]); await p.mouse.move(tx[0], tx[1]); await p.mouse.up(); await W(200);
  const sk = await R('[G.gd.sim.t,(ed.querySelector("#gdsimnow")||{}).textContent,gdSimAt(gdSimNow(),G.gd.sim.t).skip.why]');
  ok('...a drag along the timeline scrubs it: in the tour the read-out says nothing shows, quiet: a tour, in the scheduler\'s own words (a step being said: never over a sentence)', Math.abs(sk[0] - tx[3]) < 15000 && /nothing shows \(quiet: a tour\): /.test(sk[1]) && /never over a sentence: the guide is speaking|quiet in a tour/.test(sk[2]) && sk[1].indexOf(sk[2].split(' · ')[0]) > 0, sk);
  // Play at ×30: the playhead moves and each dot reached shows on the phone
  await R('setOpt("ui.gdSpeed","30");G.gd.sim.t=0;G.gd.sim.shown=null'); await W(150); await p.locator('[data-gdsimplay]').click();
  const played = await until('G.gd.sim.t>50000&&!!(G.gd.sim.shown&&G.gd.sim.shown.id==="tapmarker")&&/Simulated · First visit · 0:50 · Tap a marker/.test((ph.querySelector(".gdchip")||{}).textContent||"")', 6000);
  await p.locator('[data-gdsimplay]').click(); const pl = await R('[G.gd.sim.t,G.gd.sim.playI,G.gd.sim.upto===G.gd.sim.t,(ph.querySelector(".gdchip")||{}).textContent]'); await R('setOpt("ui.gdSpeed","instant")');
  ok('...Play at ×30: the playhead runs on the visit\'s clock, the dots appear as it passes and each shows on the phone (Tap a marker at 0:50); Stop stops it', played && pl[1] === 0 && pl[2], pl);

  // ---------- 6. the ×10 demos and every Talkativeness row's demo ----------
  await R(base); await edOpen('{gt0:true,"gd:sim":true,gt4:true,"gd:overall":true,"gd:app":true}'); await W(200);
  const sl2 = p.locator('[data-fo="gd:overall"] input[type=number][data-num="@D.guidance.pace"]'); await sl2.fill('25'); await sl2.dispatchEvent('change'); await W(400);
  const mvd = await R('[(ed.querySelector("#gdsimmoved")||{}).textContent,ed.querySelectorAll("[data-gdsimsvg] .gdring2").length,ed.querySelectorAll("[data-gdsimsvg] .gdghost").length]');
  ok('[x10] A change to the pace re-runs the simulator and names what moved (the pace 25 s, was 50 s), the moved dots ringed and their old places ghosted', /^What moved since the last change \(the pace 25 s, was 50 s\): Tap a marker 0:50 → /.test(mvd[0] || '') && mvd[1] > 2 && mvd[2] > 2, mvd);
  await R('D.guidance.pace["' + EC + '"]=50;renderEditor()'); await W(200);
  await R('window.__chips=[];clearInterval(window.__chI);window.__chI=setInterval(function(){var c=ph.querySelector(".gdchip");if(c&&window.__chips.indexOf(c.textContent)<0)window.__chips.push(c.textContent)},50);document.body.dataset.rowdemo=""');
  await R('var lb=ed.querySelector(\'[data-num="@D.guidance.pace"]\').closest(".row").querySelector("label.rd");lb.click()');
  await until('window.__chips.some(function(c){return/×10 · the pace: \\d+ s/.test(c)})', 6000);
  const old = await R('window.__chips.slice()');
  ok('[x10] The pace\'s own demo: a tip, then the ×10 countdown of the pace in force (Expert · Classic: a tip at most every 50 s), then the next tip', old.some(c => /^×10 · a tip at most every 50 s \(Expert · Classic\)$/.test(c)) && old.some(c => /×10 · the pace: \d+ s/.test(c)), old);
  const newRows = ['D.guidance.pace'].concat(['app', 'content', 'fun'].reduce((a, k) => a.concat(['start', 'end'].map(i => 'D.guidance.ratio.' + k + '.' + i)), []));
  const miss = [], chips = {};
  for (const k of newRows) {
    await R('window.__chips=[];document.body.dataset.rowdemo=""');
    const lb = await R(`var c=ed.querySelector('[data-fo="gt4"] .row [data-set="@${k}"],[data-fo="gt4"] .row [data-sel="@${k}"]'),l=c&&c.closest(".row").querySelector("label.rd");if(l){l.scrollIntoView({block:"center"});var r=l.getBoundingClientRect();[r.left+12,r.top+r.height/2]}else null`);
    if (lb) await p.mouse.click(lb[0], lb[1]); else await R(`showRowDemo("${k}")`);
    const f = await until('/\\|found\\|/.test(document.body.dataset.rowdemo||"")&&window.__chips.some(function(c){return/^×10 · /.test(c)})', 5000);
    if (!f) miss.push(k + ' ' + (await R('document.body.dataset.rowdemo||""'))); chips[k] = await R('window.__chips.slice(0,2)');
  }
  ok('[x10] Every Talkativeness row has its demo: the pace (its countdown) and the six cells of the ratio (each re-runs the simulator and plays its two visit-minutes ×10 on the phone)', miss.length === 0, { miss, sample: chips['D.guidance.ratio.content.start'] });
  // a ratio cell changed with Show each row's demo On: the demo starts where the timeline moved and names each item's move
  await R('LAB.rowDemo=true;window.__chips=[]');
  const rcell = p.locator('#ed input[data-num="@D.guidance.ratio.content.start"]').first(); await rcell.scrollIntoViewIfNeeded(); await rcell.click(); await p.keyboard.press('Control+A'); await p.keyboard.type('90'); await p.keyboard.press('Tab');
  const dm = await until('window.__chips.some(function(c){return/ · was \\d|· new$/.test(c)})&&window.__chips.some(function(c){return/^×10 · Content at the start: 90 · /.test(c)})', 20000); const dmc = await R('window.__chips.slice()');
  await R('LAB.rowDemo=false;D.guidance.ratio.content.start["' + EC + '"]=40;renderEditor()');
  ok('[x10] ...Content at the start typed 90: the demo starts where the timeline moved and names each item\'s move on the phone ("×10 · 2:30 · Ribeira Palace · was 4:10")', dm && dmc.some(c => /^×10 · Content at the start: 90 · \d+:\d\d–\d+:\d\d$/.test(c)) && dmc.some(c => /^×10 · \d+:\d\d · .+ · (was \d+:\d\d|new)$/.test(c)), dmc.slice(0, 5));
  await R('clearInterval(window.__chI)');
  const sd = await R('ui.tab="guide";ui.level=9;ui.op={};renderEditor();var r=rowsWithoutDemo(edTabSecIds("guide"));ui.level=1;ui.tab="card";renderEditor();r.concat(rowsWithoutDemo(["ap:prof"])).map(function(x){return x.key})');
  ok('...and the self-test\'s rule finds no row of the Guide tab or of App › Profiles without a demo', sd.length === 0, sd);

  // ---------- 7. the three scenes in Ask Azu's console, pressed as the developer does ----------
  await R(base + 'ui.level=1;ui.tab="guide";ui.op={gt3:true,s7agent:true};renderEditor();var f=ed.querySelector(\'[data-fo="s7agent"]\');if(f)f.open=true');
  const scenes = await R('AGSCENES.map(function(s,i){return[i,s.id,s.label]}).filter(function(x){return/^gd5_/.test(x[1])})');
  ok('The console lists round 5\'s three guidance scenes (a slower pace; the Fun audience; a first visit simulated)', JSON.stringify(scenes.map(s => s[1])) === JSON.stringify(['gd5_quiet', 'gd5_fun', 'gd5_sim']), scenes.map(s => s[2]));
  for (const [i, id, label] of scenes) {
    await R(`var s=ed.querySelector(".agscsel");s.value="${i}";s.dispatchEvent(new Event("change",{bubbles:true}))`); await W(150);
    const does = await R('ed.querySelector(".agscenes").textContent');
    await p.locator('[data-agscrun]').click();
    await until(`!!AG.sceneRes["${id}"]`, 30000); const r = await R(`AG.sceneRes["${id}"]`);
    ok(`${id === 'gd5_quiet' ? '[pace] ' : ''}Scene "${label}": Set up and ask runs it, ✓`, /Does: nothing:/.test(does) && r && r.ok === true, r && [r.note, r.answer]);
    await R('gdStop("test");G.gd.demo=false;gdChip(null)');
  }
  const back = await R('[gdPace(),audienceNow(),P.profile.asked,D.guidance.pace["' + EC + '"]]');
  ok('...the scenes give back what they found (Expert · Classic\'s pace 50 s, Expert, the first card answered)', JSON.stringify(back) === '[50,"expert",true,50]', back);
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close();
})();
