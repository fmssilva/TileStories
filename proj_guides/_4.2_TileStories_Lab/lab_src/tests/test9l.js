// g8 checks (Playwright + the installed Edge): node test9l.js -> PASS/FAIL per check
// Guidance, round 8 (_3.8 section 8), on round L3g's order (the choices, Azu's welcome, the camera's panel over the wall's photo): the first
// pages (the Page form), Start the app, Who's exploring's Where to ask. The scheduler's gate and the pages' data alone (pure: the order's
// three rules, a first run's pages); the run in order by real taps (Start the app on the preview bar, Choose with the language and Fun, Let's
// go, Azu's welcome and its two ways in, the camera's panel and the phone's request, the wall with the Opening message's short line, then Tap
// a marker as round 1); Skip on the choices (never past the welcome), Continue without camera; Guide me remembered; the camera refused (the
// panel says so, never the wall's guide while it shows), Continue with the photo (the flat wall, or Explore), Open Settings; 44 px, 4.5:1
// and 0 px over the words, light and dark; Where to ask's three values with the first card asking or not; a later launch (no pages, Welcome
// back) and Remember across visits Off (the pages again); Reduce Motion and Mascot Off; Start the app in Preview & Test and the visitor's
// line; + Add guidance's Page template (before the camera) and the drags within the rules; every new row's demo; the four scenes in Ask
// Azu's console. Start Off here (test15q [flow] owns Start and the consent). MUTATE=1 node test9l.js lets a refused camera go on to the
// wall: the checks named [camera] turn red.
const { chromium, labUrl } = require('./pw');
const url = labUrl('#probe');
(async () => {
  const t00 = Date.now();
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src); const W = ms => p.waitForTimeout(ms);
  await R('D.app.welcome.on=false;""'); // round P10.4: Start the app is followed by the wall's welcome (world/wall-welcome.js); this file tests the guidance's own start, whose first words are the Opening message with the welcome Off
  const until = async (src, ms) => { const t0 = Date.now(); while (Date.now() - t0 < ms) { if (await R(src)) return true; await W(60); } return false; };
  const lap = n => { if (process.env.TIMING) console.log('TIME ' + n + ' ' + Math.round((Date.now() - t00) / 1000) + ' s'); };
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  if (process.env.MUTATE) { await R('var __ca=gdCamAnswer;gdCamAnswer=function(ok){if(!ok&&G.gd.pages){G.gd.camPerm="denied";gdPagesNext();return}return __ca(ok)}'); console.log('MUTATION: a refused camera goes on to the wall'); }
  await R('window.__g0=JSON.stringify(D.guidance);window.__onb0=JSON.stringify(D.app.onboarding)');
  const base = 'if(G.gd.pages)gdPagesEnd("test",false);D.guidance=JSON.parse(window.__g0);D.card.hints.on=false;LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;P.profile.motion="phone";P.profile.mode="phone";P.profile.lang="en";LAB.rowDemo=false;LAB.gdSR=false;LAB.gdToday="2026-03-10";D.poi.solemn=false;P.profile.audience="expert";P.profile.length="";D.app.onboarding.askAudience="card";D.app.onboarding.askStyle=false;D.app.onboarding.askMode=false;D.app.onboarding.askText=false;D.app.onboarding.askLang=false;D.app.onboarding.askLength=false;D.app.onboarding.askInterests=false;D.app.onboarding.layout="one";D.app.start.on=false;D.app.main.noCam="flat";G.gd.camLater=false;LAB.noAR=false;P.profile.asked=true;D.guide.life="lively";D.guide.gbtn="both";D.guide.mascot=true;G.gd.demo=false;G.gd.camPerm="allowed";gdChip(null);';
  /* the guidance's other kinds rest (only The start speaks), a first visit on the wall, the clock by hand */
  const fresh = async (extra) => { await R(base + 'gdGroupById("inview").on=false;D.guidance.items.gbhint.on=false;gdGroupById("card").on=false;gdKindById("fun").on=false;if(G.on)stopTour();stopSpeech();G.cam={answer:"",busy:false,lit:[],route:[],hunt:null};setOverlay("ask",false);setOverlay("settings",false);setOverlay("menu",false);setWall("ribeira");ui.camZoom=1;ui.view="main";ui.stop="closed";renderPhone(false);G.gd.manual=true;gdStop("test");gdResetVisitor();G.gd.movedAt=null;G.gd.touchAt=null;' + (extra || '')); await W(100); };
  // round 14: an item's groups are folded: an item opened here shows its groups open too (each by its id, as the author opens them)
  const editor = async (tab, ops) => { await R(`ui.tab="${tab}";ui.level=1;ui.op=${JSON.stringify(ops)};Object.keys(ui.op).forEach(function(k){var m=/^gd:i:(.+)$/.exec(k),it=m&&ui.op[k]&&D.guidance.items[m[1]];if(it)gdFormOf(it).groups.forEach(function(g){if(g)ui.op["gd:f:"+m[1]+":"+g.k]=true})});renderEditor()`); await W(120); };
  const page = () => R('var L=ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)");L?L.dataset.page+(L.dataset.cam?":"+L.dataset.cam:""):""');
  /* a real click on a page's control (a missing control: false, never a crash, so a broken run fails its checks) */
  const tap = async sel => { const ok1 = await p.locator('#ph .gdpages:not(.gd-out):not(.ent-ghost) ' + sel).first().click({ timeout: 2500 }).then(() => true, () => false); await W(80); return ok1; };
  const at = (pg, ms) => until(`(function(){var L=ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)");return!!L&&L.dataset.page+(L.dataset.cam?":"+L.dataset.cam:"")==="${pg}"})()`, ms || 2500);
  const launch = async kind => { await R('LAB.previewBar=true;renderPhone(false)'); await p.locator(`#ptool [data-gdlaunch="${kind}"]`).click(); await W(120); };
  const opening = 'G.gd.cur&&!G.gd.cur.pull&&G.gd.cur.item.id==="opening"';

  lap('before 1');
  // ---------- 1. alone: the gate, the order's three rules, the run's pages, the short line ----------
  const pure = await R(`["askStyle","askMode","askText","askLang","askLength","askInterests"].forEach(function(k){D.app.onboarding[k]=false});D.app.onboarding.layout="one";var C={on:true,pages:"the first pages"},C2={on:true,pages:"a page shown by the Editor"},o=[gdGate(C,0),gdGate(C2,0),gdGate({on:true,pages:null,demo:false,tips:"all"},0)];
    o.push(gdPagesRule(["pg_choose","pg_hello","pg_camera","pg_wall"]),gdPagesRule(["pg_hello","pg_choose","pg_camera","pg_wall"]),gdPagesRule(["pg_choose","pg_camera","pg_hello","pg_wall"]),gdPagesRule(["pg_choose","pg_hello","pg_wall","pg_camera"]));
    var run=function(w,cam,seen){D.app.onboarding.askAudience=w;P.profile.asked=seen;G.gd.camPerm=cam;return gdPagesRun().join(",")};o.push(run("start","ask",false),run("card","ask",false),run("never","ask",false),run("start","allowed",false),run("start","ask",true));
    D.guidance.items.pg_camera.on=false;o.push(run("card","ask",false));D.guidance.items.pg_camera.on=true;gdGroupById("pages").on=false;o.push(run("card","ask",false),run("card","allowed",false));gdGroupById("pages").on=true;
    var op=D.guidance.items.opening;o.push(gdLineKey(op,false,{pagesLine:"gd_pg_wall"}),gdLineKey(op,true,{pagesLine:"gd_pg_wall"}),gdLineKey(op,false,{}));
    D.app.onboarding.askAudience="start";o.push(gdPagesSecs(gdPagesPlan()),gdPagesPlan().map(function(x){return x.id}).join(","));D.app.onboarding.askAudience="card";G.gd.camPerm="allowed";P.profile.asked=true;o`);
  ok('The scheduler is quiet while the first pages run (a gate, in words; a page the Editor shows too); none otherwise', /quiet while the first pages run \(the app's start\)/.test(pure[0]) && /quiet while a page shown by the Editor shows/.test(pure[1]) && pure[2] === null, pure.slice(0, 3));
  ok('The order\'s three rules (in words): Azu\'s welcome after the choices, the camera the last page, Straight to the wall last; the default order keeps them',
    pure[3] === '' && /^Azu's welcome comes after the choices/.test(pure[4]) && /^The camera stays the last page/.test(pure[5]) && /^Straight to the wall stays last/.test(pure[6]), pure.slice(3, 7));
  ok('A first run\'s pages: the choices first (Who\'s exploring only when asked at the app\'s start: not on the first card, not Never, not once answered), then Azu\'s welcome, then the camera only while not allowed; its page Off: the phone\'s request alone; the group Off: the request only when needed',
    pure[7] === 'pg_choose,pg_hello,pg_camera' && pure[8] === 'pg_hello,pg_camera' && pure[9] === 'pg_hello,pg_camera' && pure[10] === 'pg_choose,pg_hello' && pure[11] === 'pg_hello,pg_camera' && pure[12] === 'pg_hello,pg_camera:direct' && pure[13] === 'pg_camera:direct' && pure[14] === '', pure.slice(7, 15));
  ok('The Opening message right after the pages says Straight to the wall\'s short line (a returning visitor: Welcome back; otherwise its own line)', pure[15] === 'gd_pg_wall' && pure[16] === 'gd_opening_back' && pure[17] === 'gd_opening', pure.slice(15, 18));
  ok('The whole run takes under 30 s (Choose, Azu\'s welcome, the camera: read at 4 words a second, 1.5 s to act)', pure[18] > 5 && pure[18] < 30 && pure[19] === 'pg_choose,pg_hello,pg_camera', pure.slice(18));

  lap('before 2');
  // ---------- 2. the run in order, by real taps: Start the app, Choose (the language, Fun), Let's go, Azu's welcome, On my own, the camera's panel, Allow, the wall ----------
  const foot = 'var L=ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)");L?[].map.call(L.querySelectorAll(".gdpg-foot [data-gdpg]"),function(b){return b.dataset.gdpg}).join(","):""';
  const noSkip = '!ph.querySelector(\'.gdpages:not(.gd-out):not(.ent-ghost) [data-gdpg="skip"]\')';
  const toWall = () => until('(gdAdvance(200),' + opening + ')', 8000);
  await fresh('D.app.onboarding.askAudience="start";D.app.onboarding.askLang=true;');
  await launch('first'); const a0 = await at('choose');
  const r1 = await R('var L=ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)");[!!L,P.gdVisitor.visits,G.gd.camPerm,P.profile.asked,L&&L.dataset.q,L?L.querySelectorAll(".gdpg-dots i").length:-1,!!(L&&L.querySelector(\'[data-chs="audience|fun"]\')),!!(L&&L.querySelector(\'[data-chs="lang|pt"]\'))]');
  const f1 = await R(foot);
  ok('Start the app (the preview bar, a real click): a first visit, the camera not yet allowed, the audience not yet asked; the choices first (Who\'s exploring and the language on one page), 2 pages counted (the camera is a panel, not a page), Let\'s go and Skip',
    a0 && r1[0] && r1[1] === 1 && r1[2] === 'ask' && r1[3] === false && r1[4] === 'aud,lang' && r1[5] === 2 && r1[6] && r1[7] && f1 === 'next,skip', [a0, r1, f1]);
  await R('gdAdvance(3000)');
  ok('...the scheduler quiet meanwhile (3 s of the visit: no tip; Why: the first pages)', await R('!G.gd.cur&&!!G.gd.last&&/quiet while the first pages run/.test(G.gd.last.why)'), await R('G.gd.last&&G.gd.last.why'));
  await p.locator('#ph .gdpages:not(.gd-out):not(.ent-ghost) [data-chs="lang|pt"]').click({ timeout: 2500 }).catch(() => {}); await W(200);
  const pt = await R('[langNow().lang,(ph.querySelector(\'.gdpages:not(.gd-out):not(.ent-ghost) [data-gdpg="next"]\')||{}).textContent,(ph.querySelector(\'.gdpages:not(.gd-out):not(.ent-ghost) [data-entlang="pt"]\')||{getAttribute:function(){return null}}).getAttribute("aria-pressed"),(document.getElementById("ptool")||{}).textContent]');
  await p.locator('#ph .gdpages:not(.gd-out):not(.ent-ghost) [data-chs="lang|en"]').click({ timeout: 2500 }).catch(() => {}); await W(200);
  ok('The language (a real click on Português): the app\'s language is Portuguese at once (the page, its buttons, its chip, the app around it); English back', pt[0] === 'pt' && /Vamos lá/.test(pt[1]) && pt[2] === 'true' && /Iniciar a app/.test(pt[3]) && await R('langNow().lang') === 'en', pt);
  await p.locator('#ph .gdpages:not(.gd-out):not(.ent-ghost) [data-chs="audience|fun"]').click({ timeout: 2500 }).catch(() => {}); await W(120);
  await tap('[data-gdpg="next"]'); const a1 = await at('hello');
  const r2 = await R('var L=ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)"),tx=function(s){return((L&&L.querySelector(s))||{}).textContent||""};[P.profile.audience,P.profile.asked,gdCtxBase().pace,gdPace({audience:"fun",length:lengthNow()}),tx(".gdpg-t"),tx(".gdpg-l")===TXT("gd_pg_hello"),tx(".gdpg-ask")===TXT("gd_pg_ask"),L?[].map.call(L.querySelectorAll(".gdpg-ways [data-gdpg]"),function(b){return b.dataset.gdpg}).join(","):"",L?[].indexOf.call(L.querySelectorAll(".gdpg-dots i"),L.querySelector(".gdpg-dots i.on")):-1]');
  const n2 = await R(noSkip);
  ok('Fun and Let\'s go (real clicks) set the audience, and with it Fun\'s own Talkativeness in force; then Azu\'s welcome, page 2 of 2: his title, his line, his question, two ways in (Guide me, On my own), no Skip',
    a1 && r2[0] === 'fun' && r2[1] === true && r2[2] === r2[3] && r2[2] > 0 && /^Hi! I'm \S/.test(r2[4]) && r2[4].indexOf('{') < 0 && r2[5] && r2[6] && r2[7] === 'guided,own' && r2[8] === 1 && n2, [a1, r2, n2]);
  await tap('[data-gdpg="own"]'); const a2 = await at('camera');
  const r3 = await R('var L=ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)"),tx=function(s){return((L&&L.querySelector(s))||{}).textContent||""};[!!L&&L.classList.contains("gdpg-panel"),ui.view,tx(".gdpg-t"),tx(".gdpg-t")===TXT("gd_pg_cam_t"),tx(".gdpg-l")===TXT("gd_pg_cam"),L?L.querySelectorAll(".gdpg-dots i,.gdpg-lang,.ent-pic").length:-1]');
  const f3 = await R(foot), n3 = await R(noSkip);
  ok('On my own (a real click): the camera\'s panel over the wall\'s photo (the main screen; no backdrop, dots or chip): its title (“See the stories on the real wall”) and line, Turn on the camera and Continue without camera, no Skip',
    a2 && r3[0] && r3[1] === 'main' && r3[2] === 'See the stories on the real wall' && r3[3] && r3[4] && r3[5] === 0 && f3 === 'camera,later' && n3, [a2, r3, f3, n3]);
  await tap('[data-gdpg="camera"]'); const a3 = await at('camera:prompt');
  const r4 = await R('[!!ph.querySelector(".gdpages .gdpg-alert"),(ph.querySelector(".gdpages .gdpg-alert p")||{}).textContent,(ph.querySelector(".gdpages .gdpg-standin")||{}).textContent,G.gd.camPerm]');
  ok('Turn on the camera (a real click): the phone\'s own request (a stand-in, said so), with the app\'s line', a3 && r4[0] && r4[1] === 'To see the tiles you point at. Nothing is recorded.' && /stand-in/.test(r4[2]) && r4[3] === 'ask', r4);
  await tap('[data-gdpg="sys:allow"]'); const gone = await until('!ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)")', 1500);
  await toWall();
  const r5 = await R(`[G.gd.camPerm,${opening},G.gd.cur&&G.gd.cur.text,!!P.gdVisitor.pages,P.gdVisitor.visit.pages,ui.view,ui.stop,(P.gdVisitor.pages||{}).entry]`);
  ok('Allow: the pages end on the wall; the Opening message says the short line “Point at the tiles and tap a glowing marker.”; the visitor\'s memory says the pages were seen, On my own',
    gone && r5[0] === 'allowed' && r5[1] && r5[2] === 'Point at the tiles and tap a glowing marker.' && r5[3] && r5[4] === true && r5[5] === 'main' && r5[6] === 'closed' && r5[7] === 'own', r5);
  const log = await R('G.gd.log.filter(function(l){return l.what==="event"&&/first pages|Azu\'s welcome:/.test(l.why)}).map(function(l){return l.why})');
  ok('The run in order (the Log): Choose → Azu\'s welcome → The camera → the wall; the welcome answered On my own', /Choose → Azu's welcome → The camera → the wall/.test(log[0] || '') && log.some(l => /Azu's welcome done/.test(l)) && log.some(l => /Azu's welcome: On my own/.test(l)) && log.some(l => /The camera done/.test(l)), log);
  // up to 75 s of the visit: Fun's pace (Talkativeness, merge P3.5b7c) holds the next tip after the opening's start
  await R('gdAdvance(9000);gdStop("test");G.gd.movedAt=null;for(var i=0;i<300&&!(G.gd.cur&&G.gd.cur.item.id==="tapmarker");i++)gdAdvance(250)');
  const tm = await R('[G.gd.cur&&G.gd.cur.item.id,Math.round(((G.gd.cur&&G.gd.cur.at)-gdVisitOf(P.gdVisitor,"opening").last)/1000)]');
  ok('Then Tap a marker, as round 1 does (at least 20 s after the Opening message, beside the nearest marker)', tm[0] === 'tapmarker' && tm[1] >= 20, tm);
  await R('ui.view="main";ui.stop="half";renderPhone(false)');
  ok('Asked at the app\'s start: the first card does not ask again', await R('!ph.querySelector(".onb")'));

  lap('before 3');
  // ---------- 3. Skip on the choices (never past the welcome), Continue without camera; Who's exploring alone; the camera already allowed ----------
  await fresh('D.app.onboarding.askAudience="start";D.app.onboarding.askLang=true;'); await launch('first'); await at('choose');
  await tap('[data-gdpg="skip"]'); const s1 = await at('hello');
  const sk = await R('[P.profile.asked,P.profile.audience,!!G.gd.pages&&G.gd.pages.skipped]'), skn = await R(noSkip);
  await tap('[data-gdpg="own"]'); const s1b = await at('camera'); const skc = await R(noSkip);
  await tap('[data-gdpg="later"]'); const s1c = await until('!ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)")', 1500); await W(300);
  const sk2 = await R('[ui.view,G.gd.camPerm,G.gd.camLater,!!ph.querySelector(\'.ar-hint--nocam [data-ar="cam"]\'),!!(P.gdVisitor.pages&&P.gdVisitor.pages.skipped)]');
  await R('ui.view="main";ui.stop="half";renderPhone(false)'); const sk3 = await R('!ph.querySelector(".onb")'); await R('ui.stop="closed";renderPhone(false)');
  ok('Skip on the choices (a real click): their defaults stand (Expert, answered) and Azu\'s welcome still comes, with no Skip (nor on the camera\'s panel); Continue without camera (a real click): the wall\'s photo with its Turn on the camera mark, the camera not asked; the first card asks nothing',
    s1 && sk[0] && sk[1] === 'expert' && sk[2] && skn && s1b && skc && s1c && sk2[0] === 'main' && sk2[1] === 'ask' && sk2[2] === true && sk2[3] && sk2[4] && sk3, [s1, sk, skn, s1b, skc, s1c, sk2, sk3]);
  await fresh('D.app.onboarding.askAudience="start";'); await launch('first'); const s2a = await at('choose');
  const s2q = await R('[!!ph.querySelector(".gdpages .gdpg-stage .onb.onb-start"),ph.querySelectorAll(".gdpages .onb [data-onb]").length,(ph.querySelector(".gdpages .onb-t")||{}).textContent]');
  await p.locator('#ph .gdpages .onb [data-onb="skip"]').click({ timeout: 2500 }).catch(() => {}); const s2 = await at('hello'); const s2b = await R('[P.profile.audience,P.profile.asked]');
  ok('Who\'s exploring alone: the first card\'s own screen in the pages (one home: two choices and Skip); its own Skip (a real click): Expert, answered, then Azu\'s welcome', s2a && s2q[0] && s2q[1] === 3 && s2q[2] === "Who's exploring?" && s2 && s2b[0] === 'expert' && s2b[1], [s2a, s2q, s2, s2b]);
  await fresh('D.guidance.remember=false;'); await launch('later'); const s4a = await at('hello'); const s4r = await R('G.gd.pages?G.gd.pages.run.join(","):""'); await tap('[data-gdpg="own"]');
  const s4 = await until('!ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)")', 1500);
  ok('The camera already allowed (a later launch, Remember across visits Off): Azu\'s welcome alone, no camera\'s panel; On my own: straight to the wall', s4a && s4r === 'pg_hello' && s4 && await R('G.gd.camPerm==="allowed"&&!!P.gdVisitor.pages'), [s4a, s4r, s4]);

  lap('before 4');
  // ---------- 4. Guide me: the answer kept for the wall's welcome ----------
  await fresh(); await launch('first'); await at('hello'); await tap('[data-gdpg="guided"]'); const gm1 = await at('camera'); await tap('[data-gdpg="camera"]'); await at('camera:prompt'); await tap('[data-gdpg="sys:allow"]');
  const gm0 = await until('!ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)")', 1500);
  const gm = await R('[(P.gdVisitor.pages||{}).entry,G.gd.camPerm,G.gd.log.some(function(l){return/Azu\'s welcome: Guide me/.test(l.why)})]');
  ok('Guide me (a real click): the camera\'s panel next, then the wall; the visitor\'s memory keeps Guide me for the wall\'s welcome (its tour: test15q [flow]), the Log says so', gm1 && gm0 && gm[0] === 'guided' && gm[1] === 'allowed' && gm[2], [gm1, gm0, gm]);

  lap('before 5');
  // ---------- 5. the camera: refused, the panel says so; never the wall's guide while it shows; Continue with the photo; Open Settings; the look ----------
  await fresh(); await launch('first'); await at('hello'); await tap('[data-gdpg="own"]'); await at('camera'); await tap('[data-gdpg="camera"]'); await at('camera:prompt');
  await tap('[data-gdpg="sys:deny"]'); const c1 = await at('camera:refused');
  const cr = await R('[G.gd.camPerm,(ph.querySelector(".gdpages .gdpg-t")||{}).textContent,(ph.querySelector(".gdpages .gdpg-l")||{}).textContent===TXT("gd_pg_off")]');
  const crf = await R(foot), crn = await R(noSkip);
  ok('[camera] Don\'t Allow (a real click): the panel says “No camera for now” and what happens, Continue with the photo and Open Settings, no Skip', c1 && cr[0] === 'denied' && cr[1] === 'No camera for now' && cr[2] && crf === 'offgo,settings' && crn, [c1, cr, crf, crn]);
  await R('gdAdvance(30000)');
  ok('[camera] Never the wall\'s guide while the panel shows: 30 s later still the panel, no tip, no Opening message', await R('!!ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)")&&!G.gd.cur&&!P.gdVisitor.visit.pages&&gdVisitOf(P.gdVisitor,"opening").shown===0'));
  const t2 = await tap('[data-gdpg="offgo"]'); const c2 = await until('!ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)")', 1500); await W(250);
  const cf = await R('[ui.view,arNow(),!!ph.querySelector(\'.ar-hint--nocam [data-ar="cam"]\'),!!P.gdVisitor.pages]');
  ok('[camera] Continue with the photo (a real click): the pages end on the wall\'s photo (the flat wall, its Turn on the camera mark)', t2 && c2 && cf[0] === 'main' && cf[1] === 'nocam' && cf[2] && cf[3], [t2, c2, cf]);
  await fresh('D.app.main.noCam="explore";'); await R('gdLaunch("first")'); await at('hello'); await R('gdPagesNext()'); await at('camera'); await R('gdCamAsk();gdCamAnswer(false)'); await at('camera:refused');
  const t3 = await tap('[data-gdpg="offgo"]'); const c3 = await until('!ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)")&&ui.view==="explore"', 1500);
  ok('[camera] ...with App › 1.3.4 › Without the camera = Explore: Continue with the photo (a real click) opens Explore', t3 && c3, [t3, await R('[ui.view,!!G.gd.pages]')]);
  await fresh(); await R('gdLaunch("first")'); await at('hello'); await R('gdPagesNext()'); await at('camera'); await tap('[data-gdpg="camera"]'); await at('camera:prompt'); await tap('[data-gdpg="sys:deny"]'); await at('camera:refused');
  await tap('[data-gdpg="settings"]'); const c4 = await at('camera:settings');
  const sw0 = await R('var w=ph.querySelector(".gdpages .gdpg-sw");w?w.getAttribute("aria-checked"):null');
  await tap('[data-gdpg="back"]'); const c5 = await at('camera:refused');
  await tap('[data-gdpg="settings"]'); await at('camera:settings'); await tap('[data-gdpg="switch"]');
  const sw1 = await R('var w=ph.querySelector(".gdpages .gdpg-sw");[w?w.getAttribute("aria-checked"):null,G.gd.camPerm]');
  await tap('[data-gdpg="back"]'); const c6 = await until('!ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)")', 1500); const c7 = await toWall();
  ok('[camera] Open Settings (a real click): the phone\'s Settings (a stand-in), Camera Off; Back with it Off: refused still; the switch On and Back: the wall and the Opening message', c4 && sw0 === 'false' && c5 && sw1[0] === 'true' && sw1[1] === 'allowed' && c6 && c7, [c4, sw0, c5, sw1, c6, c7]);
  // the look, light and dark: 44 px targets, 4.5:1, 0 px over the words
  const LOOK = `(function(){var px=function(c){var m=c.match(/[\\d.]+/g).map(Number),k=c.indexOf("color(")===0?255:1;return{r:m[0]*k,g:m[1]*k,b:m[2]*k,a:m.length>3?m[3]:1}},lum=function(c){return[c.r,c.g,c.b].map(function(v){v/=255;return v<=.03928?v/12.92:Math.pow((v+.055)/1.055,2.4)}).reduce(function(a,v,i){return a+v*[.2126,.7152,.0722][i]},0)},over=function(f,b){return{r:f.r*f.a+b.r*(1-f.a),g:f.g*f.a+b.g*(1-f.a),b:f.b*f.a+b.b*(1-f.a),a:1}},
    bg=function(el){var st=[];while(el){var c=px(getComputedStyle(el).backgroundColor);if(c.a>0)st.push(c);if(c.a>=1)break;el=el.parentElement}var b={r:255,g:255,b:255,a:1};for(var i=st.length-1;i>=0;i--)b=over(st[i],b);return b},L=ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)"),min=99,small=[],ov=0;if(!L)return[0,["no page"],-1];
    L.querySelectorAll(".gdpg-t,.gdpg-l,.gdpg-ask,.gdpg-b,.gdpg-skip,.gdpg-lang button,.gdpg-alert b,.gdpg-alert p,.gdpg-abtn button,.gdpg-standin,.gdpg-setback,.gdpg-setrow span").forEach(function(e){var a=lum(px(getComputedStyle(e).color)),z=lum(bg(e)),r=(Math.max(a,z)+.05)/(Math.min(a,z)+.05);if(r<min)min=r});
    L.querySelectorAll("button").forEach(function(e){var r=e.getBoundingClientRect(),q=ph.getBoundingClientRect().height/ph.offsetHeight;if(r.height/q<44-0.5||r.width/q<44-0.5)small.push((e.dataset.gdpg||e.className)+" "+Math.round(r.width/q)+"x"+Math.round(r.height/q))});
    var els=[].slice.call(L.querySelectorAll(".gdpg-t,.gdpg-l,.gdpg-ask,.gdpg-b,.gdpg-skip,.gdpg-lang,.gdpg-dots,.gdpg-art,.gdpg-cam"));for(var i=0;i<els.length;i++)for(var j=i+1;j<els.length;j++){var a=els[i].getBoundingClientRect(),c=els[j].getBoundingClientRect(),x=Math.min(a.right,c.right)-Math.max(a.left,c.left),y=Math.min(a.bottom,c.bottom)-Math.max(a.top,c.top);if(x>0.5&&y>0.5&&!els[i].contains(els[j])&&!els[j].contains(els[i]))ov+=x*y}
    return[Math.round(min*100)/100,small,Math.round(ov)]})()`;
  const looks = [];
  for (const dark of [false, true]) {
    for (const st of ['hello', 'camera', 'prompt', 'refused', 'settings']) {
      await fresh(`P.profile.mode="${(dark) ? 'dark' : 'phone'}";renderAll(true);`); await R('gdLaunch("first")'); await at('hello');
      if (st !== 'hello') { await R('gdPagesNext()'); await at('camera'); }
      if (st === 'prompt' || st === 'refused' || st === 'settings') { await R('gdCamAsk()'); }
      if (st === 'refused' || st === 'settings') { await R('gdCamAnswer(false)'); }
      if (st === 'settings') { await R('gdCamSettings()'); }
      await W(450); looks.push([dark ? 'dark' : 'light', st].concat(await R(LOOK)));
    }
  }
  ok('The look, light and dark (Azu\'s welcome, the camera\'s panel, its request, refused, Settings): words 4.5:1 or more, every button 44 px or more, 0 px over the words', looks.every(l => l[2] >= 4.5 && l[3].length === 0 && l[4] === 0), looks);

  lap('before 6');
  // ---------- 6. Where to ask: each of the three, the first card asking or not (real clicks on the row) ----------
  await fresh(); await R('LAB.rowDemo=true'); await editor('app', { 'ap:prof': true, s8onb: true });
  const where = {};
  for (const w of ['start', 'card', 'never']) {
    await R('document.body.dataset.rowdemo=""'); await p.locator(`[data-set="@D.app.onboarding.askAudience"][data-v="${w}"]`).click();
    await until('/\\|(found|missing)\\|/.test(document.body.dataset.rowdemo||"")', 3000); await W(200);
    where[w] = await R('[D.app.onboarding.askAudience,document.body.dataset.rowdemo,!!ph.querySelector(".gdpages .onb-start"),!!ph.querySelector(".onb:not(.onb-start)"),(ph.querySelector(".gdchip")||{}).textContent||""]');
    await R('if(G.gd.pages)gdPagesEnd("test",false)');
    await R(`gdStop("test");LAB.rowDemo=false;G.gd.camPerm="allowed";gdLaunch("first");`); if (await page()) { await R('while(G.gd.pages){var n=gdPageNow();if(n.it&&n.it.page==="choose"){window.__askedStart=1;P.profile.audience="expert";P.profile.asked=true;emit("audience.asked","expert",false)}else gdPagesNext()}'); }
    await R('ui.view="main";ui.stop="half";renderPhone(false)'); where[w].push(await R('!!window.__askedStart'), await R('!!ph.querySelector(".onb:not(.onb-start)")'), await R('P.profile.audience'), await R('gdCtxBase().pace===gdPace({audience:"expert",length:lengthNow()})'));
    await R('window.__askedStart=0;ui.stop="closed";LAB.rowDemo=true;renderPhone(false)');
  }
  ok('Where to ask = At the app\'s start (a real click): its demo shows Who\'s exploring in the first pages; a first run asks it there (Expert: Expert\'s own pace in force) and the first card does not', where.start[0] === 'start' && /\|found\|/.test(where.start[1]) && where.start[2] && where.start[5] && !where.start[6] && where.start[7] === 'expert' && where.start[8] === true, where.start);
  ok('Where to ask = On the first card (today\'s, the default): its demo shows the card\'s screen; a first run does not ask, the first card does', where.card[0] === 'card' && where.card[3] && !where.card[5] && where.card[6], where.card);
  ok('Where to ask = Never: its demo says so; neither asks (Expert)', where.never[0] === 'never' && /Never/.test(where.never[4]) && !where.never[5] && !where.never[6] && where.never[7] === 'expert', where.never);
  await R('LAB.rowDemo=false;D.app.onboarding.askAudience="card";P.profile.asked=true');

  lap('before 7');
  // ---------- 7. a later launch; Remember across visits Off ----------
  await fresh(); await R('gdLaunch("first");gdPagesSkip();gdCamAnswer(true);gdAdvance(9000);gdStop("test")'); await W(250);
  await launch('later'); await R('gdAdvance(1000)');
  const lt = await R(`[!ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)"),P.gdVisitor.visits,${opening},G.gd.cur&&G.gd.cur.text]`);
  ok('Later launch (the preview bar, a real click): no pages; the Opening message says “Welcome back! Tap a marker to begin.”', lt[0] && lt[1] === 2 && lt[2] && lt[3] === 'Welcome back! Tap a marker to begin.', lt);
  await R('gdStop("test");D.guidance.remember=false'); await launch('later'); const lt2 = await at('hello');
  ok('Remember across visits Off: every launch is a first: the pages again, from Hello (a first visit)', lt2 && await R('P.gdVisitor.visits===1&&!P.gdVisitor.pages'));

  lap('before 8');
  // ---------- 8. Reduce Motion and Mascot Off ----------
  await fresh(); await R('gdLaunch("first")'); await at('hello');
  const mo = await R('var a=ph.querySelector(".gdpages .gdpg-art");[a&&a.dataset.azu,a?a.querySelector(".gdpg-tile").getAnimations().length:0,a?a.querySelector(".gdpg-azu").getAnimations().length:0,!!ph.querySelector(".gdpages .gdpg-azu img,.gdpages .gdpg-azu svg")]');
  await fresh('P.profile.motion="reduced";renderPhone(false);'); await R('gdLaunch("first")'); await at('hello');
  const rd = await R('var a=ph.querySelector(".gdpages .gdpg-art");[a&&a.dataset.azu,a?getComputedStyle(a.querySelector(".gdpg-tile")).opacity:"",a?a.querySelector(".gdpg-azu").getAnimations().length:-1,ph.querySelector(".gdpages .gdpg-body").getAnimations().length,(ph.querySelector(".gdpages .gdpg-t")||{}).textContent]');
  await fresh('D.guide.mascot=false;'); await R('gdLaunch("first")'); await at('hello');
  const mf = await R('[!ph.querySelector(".gdpages .gdpg-art"),(ph.querySelector(".gdpages .gdpg-t")||{}).textContent,ph.querySelectorAll(".gdpages .gdpg-ways [data-gdpg]").length]');
  ok('Azu\'s welcome: Azu forms from a tile (the tile turns in and dissolves) and waves (its animations run)', mo[0] === 'form' && mo[1] >= 1 && mo[2] >= 2 && mo[3], mo);
  ok('Reduce Motion: Azu appears (no tile, no wave, no entrance); the words stay', rd[0] === 'still' && rd[1] === '0' && rd[2] === 0 && rd[3] === 0 && /^Hi! I'm \S/.test(rd[4]), rd);
  ok('Mascot Off: Azu\'s welcome without Azu, its words and its two ways in stay', mf[0] && /^Hi! I'm \S/.test(mf[1]) && mf[2] === 2, mf);

  lap('before 9');
  // ---------- 9. Start the app in Preview & Test, and the visitor's line ----------
  await fresh(); await R('LAB.rowDemo=true'); await editor('guide', { gt0: true });
  const v0 = await R('ed.querySelector("#gdpgseen").textContent');
  await p.locator('[data-set="@LAB.gdLaunch"][data-v="first"]').click(); const pv1 = await at('hello', 3000);
  const v1 = await R('ed.querySelector("#gdpgseen").textContent');
  await R('gdPagesSkip();gdCamAnswer(true)'); await W(150); const v2 = await R('ed.querySelector("#gdpgseen").textContent');
  await p.locator('[data-set="@LAB.gdLaunch"][data-v="later"]').click(); await until('/\\|(found|missing)\\|/.test(document.body.dataset.rowdemo||"")', 3000);
  const pv2 = await R('[!ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)"),P.gdVisitor.visits,/Welcome back/.test((ph.querySelector(".gdchip")||{}).textContent||"")]');
  ok('Preview & Test › Start the app (real clicks): a first run (the pages from Azu\'s welcome: nothing to choose here) and a later launch (no pages, Welcome back); The visitor says whether the first pages were seen',
    /not seen yet/.test(v0) && pv1 && /running now, Azu's welcome/.test(v1) && /seen at visit 1, skipped/.test(v2) && pv2[0] && pv2[1] === 2 && pv2[2], [v0, v1, v2, pv2]);
  await R('LAB.rowDemo=false;gdChip(null)');

  lap('before 10');
  // ---------- 10. the Editor: Sequences, + Add guidance's Page template, the drag within the rules ----------
  // the first pages' foldout is App › 1.3 › Onboarding's (call 57 c); How to use the card stays in the Guide's Sequences
  await fresh(); await editor('guide', { gt4: true, 'gd:seq': true });
  const sq0 = await R('var s=ed.querySelector(\'[data-fo="gd:seq"]\');[!!s,!!s&&!!s.querySelector(\'[data-fo="gd:g:howto"]\'),!ed.querySelector(\'[data-fo="gd:app"] [data-fo="gd:g:howto"]\'),!ed.querySelector(\'[data-fo="gd:g:pages"]\')]');
  await editor('app', { 'n:1.3': true, 'n:onb': true, 'gd:g:pages': true });
  const sq1 = await R('[!!ed.querySelector(\'[data-fo="n:onb"] [data-fo="gd:g:pages"]\'),[].map.call(ed.querySelectorAll(\'[data-fo="gd:g:pages"] details[data-fo^="gd:i:"]\'),function(d){return d.dataset.fo.slice(5)}).join(","),(ed.querySelector("#gdpgrun")||{}).textContent]');
  const sq = [sq0[0], sq0[1], sq1[0], sq0[2] && sq0[3], sq1[1], sq1[2]];
  ok('Guide › 4 · Guidance › Sequences: How to use the card (moved from App); First pages on App › 1.3 › Onboarding (call 57 c), not here, its four pages in order (the choices, Azu\'s welcome, the camera, the wall), the run now and its time', sq[0] && sq[1] && sq[2] && sq[3] && sq[4] === 'pg_choose,pg_hello,pg_camera,pg_wall' && /under 30 s/.test(sq[5]), sq);
  await p.locator('[data-gdadd="pages"]').click(); await W(150);
  const tpl = await R('[].map.call(ed.querySelectorAll(".gdtpl [data-gdtpl]"),function(b){return b.textContent}).join("|")');
  await p.locator('[data-gdtpl="pages|page"]').click(); await W(300);
  const np = await R('var g=gdGroupById("pages"),id=g.items.filter(function(x){return x.indexOf("gdn")===0})[0],it=D.guidance.items[id];[g.items.join(","),it&&it.form,it&&TXT(it.title),it&&TXT(it.says),it&&it.buttons.length,it&&TXT(it.buttons[0].word),TXOWN[it.title],gdPagesPlan().map(function(x){return x.id}).join(","),id]');
  ok('+ Add guidance in First pages offers the Page template only (real clicks); a new page (a title, a line, one button) goes before the camera (the camera\'s panel stays the last page), its words its own, in the run',
    tpl === 'Page' && np[1] === 'page' && np[2] === 'A new page' && np[3] === 'A short line under the title.' && np[4] === 1 && np[5] === 'Next' && np[6] === 'gd:i:' + np[8] && /,gdn\d+,pg_camera,pg_wall$/.test(np[0]) && np[7].indexOf(np[8]) > 0, [tpl, np]);
  const nid = np[8];
  const pv = await R(`gdPagesPreview("${nid}");var L=ph.querySelector(".gdpages");[L&&L.dataset.page,(L.querySelector(".gdpg-t")||{}).textContent,L.querySelectorAll(".gdpg-foot button").length]`);
  ok('...the new page on the phone: its title, line, its button and Skip', pv[0] === 'custom' && pv[1] === 'A new page' && pv[2] === 2, pv);
  await R('if(G.gd.pages)gdPagesEnd("test",false)');
  // drags that would break the order's rules (Azu's welcome above the choices, the new page below the camera, the wall up), and one within them
  await editor('app', { 'n:1.3': true, 'n:onb': true, 'gd:g:pages': true });   // the first pages on App › 1.3 › Onboarding (call 57 c)
  const drag = async (id, toId, before) => { const h = p.locator(`[data-gddrag="${id}"]`); await h.scrollIntoViewIfNeeded(); const a = await h.boundingBox(), t = await p.locator(`[data-fo="gd:i:${toId}"] > summary`).boundingBox();
    await p.mouse.move(a.x + a.width / 2, a.y + a.height / 2); await p.mouse.down(); await p.mouse.move(a.x + a.width / 2, t.y + (before ? 4 : t.height - 4), { steps: 8 }); await W(80);
    const ln = await R('var l=ed.querySelector(".gddropline");l?[l.classList.contains("no"),l.dataset.why||""]:null'); await p.mouse.up(); await W(250); return ln; };
  const order = () => R('gdGroupById("pages").items.join(",")');
  const dl1 = await drag('pg_hello', 'pg_choose', true);
  const o1 = await R('[gdGroupById("pages").items.join(","),(ed.querySelector(".gdpgrule")||{}).textContent||""]');
  ok('Azu\'s welcome dragged above the choices (a real drag): the drop line says why while it would break the order; the drop is undone, the field says “Azu\'s welcome comes after the choices”', dl1 && dl1[0] && /after the choices/.test(dl1[1]) && o1[0] === np[0] && /after the choices.*undone/.test(o1[1]), [dl1, o1]);
  const dl2 = await drag(nid, 'pg_hello', true);
  const o2 = await R('[gdGroupById("pages").items.join(","),!ed.querySelector(".gdpgrule")]');
  ok('A drag within the rules (the new page above Azu\'s welcome, a real drag): the order changes, no warning', dl2 && !dl2[0] && new RegExp('^pg_choose,' + nid + ',pg_hello,pg_camera,pg_wall$').test(o2[0]) && o2[1], [dl2, o2]);
  const dl4 = await drag(nid, 'pg_camera', false); const o4 = await order();
  ok('The new page dragged below the camera (a real drag): undone, “The camera stays the last page”', dl4 && dl4[0] && /camera stays the last page/.test(dl4[1]) && o4 === o2[0], [dl4, o4]);
  const dl3 = await drag('pg_wall', 'pg_hello', false);
  ok('Straight to the wall dragged up (a real drag): undone, “Straight to the wall stays last”', dl3 && dl3[0] && /stays last/.test(dl3[1]) && await R('gdGroupById("pages").items[gdGroupById("pages").items.length-1]==="pg_wall"'), dl3);

  lap('before 11');
  // ---------- 11. every new row's demo ----------
  await R('if(G.gd.pages)gdPagesEnd("test",false);LAB.rowDemo=false;gdChip(null);gdStop("test")');
  const keys = await R(`[gdGroupPath("pages")+"on","D.guidance.items.pg_hello.on","D.guidance.items.pg_hello.azu","D.guidance.items.pg_hello.langChip","D.guidance.items.pg_choose.on","D.guidance.items.pg_camera.on","D.guidance.items.pg_wall.on","D.guidance.items.${nid}.on","D.guidance.items.${nid}.azu","D.guidance.items.${nid}.buttons.0.act","D.app.onboarding.askAudience","LAB.gdLaunch"]`);
  const shown = [], miss = [];
  for (const k of keys) {
    await R('document.body.dataset.rowdemo=""'); await R(`showRowDemo("${k}")`);
    let v = ''; const t0 = Date.now(); while (Date.now() - t0 < 3000) { v = await R('document.body.dataset.rowdemo||""'); if (v) break; await W(60); }
    (/\|found\|/.test(v) ? shown : miss).push(k + ' ' + v.split('|').slice(1).join(' '));
  }
  ok('Every new row\'s demo shows its part on the phone (the group, each page with its value, Where to ask, Start the app)', miss.length === 0 && shown.length === keys.length, { miss, shown });
  await R('if(G.gd.pages)gdPagesEnd("test",false);gdStop("test")');
  const real = [];
  await R(base + 'LAB.rowDemo=true'); await editor('app', { 'n:1.3': true, 'n:onb': true, 'gd:g:pages': true, 'gd:i:pg_hello': true });
  await p.locator('[data-fo="gd:i:pg_hello"] [data-set="@D.guidance.items.pg_hello.azu"][data-v="appear"]').click(); real.push(await until('!!ph.querySelector(\'.gdpages .gdpg-art[data-azu="appear"]\')', 3000));
  await p.locator('[data-fo="gd:i:pg_hello"] [data-set="@D.guidance.items.pg_hello.langChip"][data-v="false"]').click(); real.push(await until('!!ph.querySelector(".gdpages")&&!ph.querySelector(".gdpages .gdpg-lang")', 3000));
  await p.locator('[data-fo="gd:i:pg_hello"] [data-set="@D.guidance.items.pg_hello.on"][data-v="false"]').click(); real.push(await until('!ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)")&&/Off: the first run skips Azu.s welcome/.test((ph.querySelector(".gdchip")||{}).textContent||"")', 3000));
  await p.locator('[data-gdshow="pg_camera"]').click(); real.push(await until('!!ph.querySelector(\'.gdpages[data-page="camera"]\')', 3000));
  ok('...pressed by real clicks: Azu Appears, the chip Hidden, Hello Off, ▸ Show now on the camera: each on the phone at once', real.every(Boolean), real);
  await R('LAB.rowDemo=false;if(G.gd.pages)gdPagesEnd("test",false);gdChip(null);D.guidance=JSON.parse(window.__g0)');
  // a page's words are content words (Language · Audience, merge P3.5b7): its PT read through its cell
  const wo = await R('[TXOWN.gd_pg_hello,TXOWN.gd_pg_cam,TXOWN.gd_pg_wall,TXOWN.gd_pg_skip,TXOWN.pbar_start,wordFor(D.words.tx.gd_pg_off,"pt").length>0,!!TX_DOM.gd_pg_hello,guidePath("gd:i:pg_hello").join(">")]');
  ok('The words and their owners: each page\'s own (Languages & Terms), Skip the group\'s, the bar\'s Start the app', wo[0] === 'gd:i:pg_hello' && wo[1] === 'gd:i:pg_camera' && wo[2] === 'gd:i:pg_wall' && wo[3] === 'gd:g:pages' && wo[4] === 's0bar' && wo[5] && wo[6] && wo[7] === 'n:1.3>n:1.3.2>n:onb>gd:g:pages>gd:i:pg_hello>gd:f:pg_hello:says', wo);

  lap('before 12');
  // ---------- 12. the four scenes in Ask Azu's console, pressed as the developer does ----------
  await R(base + 'D.app.onboarding=JSON.parse(window.__onb0);G.gd.manual=false;G.gd.rate=1;ui.level=1;ui.tab="guide";ui.op={gt3:true,s7agent:true};renderEditor();var f=ed.querySelector(\'[data-fo="s7agent"]\');if(f)f.open=true');
  const scenes = await R('AGSCENES.map(function(s,i){return[i,s.id,s.label]}).filter(function(x){return/^gd8_/.test(x[1])})');
  ok('The console lists the four new scenes', scenes.length === 4 && JSON.stringify(scenes.map(s => s[1])) === JSON.stringify(['gd8_first', 'gd8_skip', 'gd8_camera', 'gd8_later']), scenes.map(s => s[2]));
  for (const [i, id, label] of scenes) {
    await R(`var s=ed.querySelector(".agscsel");s.value="${i}";s.dispatchEvent(new Event("change",{bubbles:true}))`); await W(150);
    await p.locator('[data-agscrun]').click();
    await until(`!!AG.sceneRes["${id}"]`, 30000); const r = await R(`AG.sceneRes["${id}"]`);
    ok(`${id === 'gd8_camera' ? '[camera] ' : ''}Scene "${label}": Set up and ask runs it, ✓`, r && r.ok === true, r && [r.note, r.answer]);
    await R('gdStop("test");G.gd.rate=1;if(G.gd.pages)gdPagesEnd("test",false)');
  }
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log((fails ? `${fails} FAILED` : 'ALL PASS') + ` (${Math.round((Date.now() - t00) / 1000)} s)`);
  await b.close();
})();
