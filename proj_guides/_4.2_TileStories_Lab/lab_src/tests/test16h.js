// test16h (Playwright + the installed Edge, about 2 min): node tests/test16h.js -> PASS/FAIL per check. Round V7f1, the AR screen part 1
// (card/mini-player.js, guide/capsule.js, guide/controls.js's stop sheet, world/guide-button.js's panel, editor/app-main.js's composer).
// [mini]     one Mini, two states by real taps: ⌄ in the card's header minimises it (X · photo and name · Put it on the wall, in the bar's
//            place, the top row kept, no dock); Put it on the wall gives the on-the-wall state (⌄, the panel, the top row); ⌄ back; a tour
//            adds the capsule, -10 s and the caption row; a tap on the name opens the card at Half.
// [capsule]  a tap on the capsule pauses (its glyph turns to play), a second resumes; -10 s goes 10 s back on the tour's timeline.
// [stop]     the guide speaking, X on the Mini: the sheet, the Mini kept, the tour paused; Continue the visit goes on; X then Stop: the tour
//            and the card gone. Silent: X closes at once, no sheet.
// [popout]   minimised on a step whose block has a picture: the pop-out above the Mini; a later step with none (the quiz): gone; its tap opens Half.
// [panel]    the guide panel opened by the AI button and by Azu: the same rect, a full-width sheet above the bar.
// [position] App › 1.3.4 › Composer › Mini position by real clicks: Above the bar puts the capsule in the AI button (the bar back, -10 s
//            in the Mini); Replaces the bar brings it into the Mini; one Undo step.
// [onbar]    round V7h1 (the developer, 06 Dec): a place tapped (On tap open): the bar stays, the AI button in its middle slot (never a lone
//            corner button), the top row gives the top to On tap; the bar's Explore by a real tap goes to Explore; Azu carried over the bar's
//            AI button: the drop halo's accent ring (not the orb's glow).
// [toprow]   round V7h1: the top row at rest on a phone held upright: the filters button in the field, "Search or ask" whole beside it
//            and the mic, Settings a gear (a cog, not rays).
// MUTATE=1 (or a list of the families): one break per family turns its check red. Redo by hand: Ask Azu's console, scenes shell_mini and v1b_cardwall.
const { chromium, labUrl } = require('./pw');
const FAM = ['mini', 'capsule', 'stop', 'popout', 'panel', 'position', 'onbar', 'toprow'];
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? FAM : process.env.MUTATE.split(',')) : [];
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe'), { timeout: 90000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 60000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1200) : '')); };
  const tsec = n => console.log('TIME ' + n + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  const until = async (cond, ms) => { const t = Date.now(); while (Date.now() - t < (ms || 3000)) { if (await R('!!(' + cond + ')')) return true; await W(60) } return false };
  if (MUT.includes('mini')) await R('var _mh=miniHtml;miniHtml=function(){return _mh().replace(/data-cmini="open"/g,"data-cmini=\\"x\\"")};""');
  if (MUT.includes('capsule')) await R('gcapPaused=function(){return false};""');
  if (MUT.includes('stop')) await R('D.guide.stopUndo="toast";""');
  if (MUT.includes('popout')) await R('stepMediaOf=function(){return null};""');
  if (MUT.includes('panel')) await R('var _gp=gbPanelPlace;gbPanelPlace=function(d){_gp(d);if(G.gb.from==="azu"){d.style.bottom="auto";d.style.top="60px"}};""');
  if (MUT.includes('position')) await R('gbCapsuleHere=function(){return false};""');
  if (MUT.includes('onbar')) await R('var _mb=mainBarOn;mainBarOn=function(){return _mb()&&!ui.tap};""');
  if (MUT.includes('toprow')) await R('var st=document.createElement("style");st.textContent=".mainc .fd:not(.fd--open) [data-fdfilter][aria-pressed=false]{display:none!important}";document.head.appendChild(st);""');
  if (MUT.length) console.log('MUTATION: ' + MUT.join(', '));
  if (!MUT.includes('stop')) await R('D.guide.stopUndo="ask";""');
  await R('ui.device="phone_p";if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t16h")}if(G.on)stopTour();closeOverlays();LAB.previewBar=false;P.profile.lang="en";P.profile.text="m";P.profile.motion="reduced";P.guide.mute=true;P.guide.captions=true;P.introSeen=true;P.profile.asked=true;D.guidance.on=false;D.app.welcome.on=false;D.card.hints.on=false;G.gd.camPerm="allowed";P.prefs.azuTip=true;on("unprompted.busy",function(){return"t16h prints"});P.prefs.azuHome=null;D.app.main.miniPlayer="bar";if(LAB.wall!=="lisbon")setWall("lisbon");renderAll(false);""');
  const base = 'if(G.on)stopTour();hideStopUi();if(typeof cwOff==="function")cwOff();closeOverlays();if(ui.tap)tapClose(true);LAB.ar.dev="tracking";camTurn(0,0,0);goScreen("main",{stop:"closed"});renderPhone(false);""';
  const open = async () => { await R(base); await R('pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);""'); await W(400) };
  // a real click at the element's centre; where the Lab's own chrome (its column grip) covers that point, the element's own click
  const tap = async sel => { const r = await J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;var b=e.getBoundingClientRect(),x=b.left+b.width/2,y=b.top+b.height/2,h=document.elementFromPoint(x,y);return{x:x,y:y,own:!!h&&(e===h||e.contains(h))}})()`); if (!r) return false;
    if (r.own) await p.mouse.click(r.x, r.y); else await R(`ph.querySelector(${JSON.stringify(sel)}).click();""`); await W(250); return true };
  const minimise = () => tap('.ts-topbar [data-act="cardmin"]');
  const state = () => J('{mini:ph.querySelectorAll(".cmini").length,wall:!!ph.querySelector(".cmini--wall"),x:!!ph.querySelector(\'.cmini [data-cmini="close"]\'),name:!!ph.querySelector(\'.cmini [data-cmini="open"]\'),toWall:!!ph.querySelector(\'.cmini [data-cmini="wall"]\'),down:!!ph.querySelector(\'.cmini [data-cmini="down"]\'),bar:!!ph.querySelector(".mainc .mn-bar"),top:!!ph.querySelector(".mainc .mn-search"),dock:!!ph.querySelector(".gdock"),cap:!!ph.querySelector(".cmini .gcapsule"),b10:!!ph.querySelector(\'.cmini [data-g="back10"]\'),caption:!!ph.querySelector(".cmini__cap"),panel:!!ph.querySelector(".cwall"),stop:ui.stop}');
  // round L-DC4: a tour opens the card at Full; ⌄ there goes to Half (WP-111), ⌄ at Half to the Mini (WP-110): two steps down
  const tour = async () => { await open(); await R('startTour();""'); await until('G.on', 3000); await W(300); for (let i = 0; i < 2 && !(await R('!!ph.querySelector(".cmini")')); i++) { await minimise(); await W(300) } };

  // ---------- [mini] ----------
  await open(); await minimise(); const m1 = await state();
  await tap('.cmini [data-cmini="open"]'); await tap('.scr .ts-topbar [data-cw="wall"]'); await W(400); const m2 = await state();   // round L-DC3: the card header's Wall toggle puts it on the wall (the Mini has X, name, up only)
  await tap('.cmini [data-cmini="open"]'); await W(300); const m3 = await state();
  await R(base); await tour(); const m4 = await state();
  await tap('.cmini [data-cmini="open"]'); await W(300); const m5 = await J('ui.stop');
  ok('[mini] one Mini, two states: minimised (X, name, up, in the bar\'s place, the top row, no dock), on the wall by the card header\'s Wall (⌄, the panel, the top row), ⌄ back; the guide adds the capsule, -10 s and the caption; the name opens Half',
    m1.mini === 1 && !m1.wall && m1.x && m1.name && !m1.toWall && !m1.bar && m1.top && !m1.dock && m2.mini === 1 && m2.wall && !m2.down && !m2.toWall && m2.panel && m2.top && !m2.bar &&
    m3.mini === 0 && !m3.wall && m3.stop === 'half' && !m3.panel && m4.cap && m4.b10 && m4.caption && !m4.dock && m5 === 'half', { m1, m2, m3, m4, m5 });
  tsec('mini');

  // ---------- [capsule] ----------
  await tour(); await R('G.paused=false;""');
  await tap('.cmini .gcapsule__face'); await W(200); const c1 = await J('{p:G.paused,g:(ph.querySelector(".cmini .gcapsule__face")||{dataset:{}}).dataset.g}');
  await tap('.cmini .gcapsule__face'); await W(200); const c2 = await J('{p:G.paused,g:(ph.querySelector(".cmini .gcapsule__face")||{dataset:{}}).dataset.g}');
  await R('var j=D.tour.guideSteps.findIndex(function(s){return s.id==="g4"});stopSpeech();G.i=j;runStep();""'); await W(1500);
  await tap('.cmini [data-g="back10"]'); await W(200); const c3 = await J('G.seekedTo||null');
  ok('[capsule] a tap pauses (the glyph turns to play), a second resumes; -10 s goes 10 s back on the tour\'s timeline',
    c1.p === true && c1.g === 'play' && c2.p === false && c2.g === 'pause' && !!c3 && c3.by === -10, { c1, c2, c3 });
  tsec('capsule');

  // ---------- [stop] ----------
  await tour(); await tap('.cmini [data-cmini="close"]'); const s1 = await J('{ask:!!ph.querySelector(".gstopask"),mini:!!ph.querySelector(".cmini"),on:G.on,paused:!!G.paused}');
  await tap('.gstopask [data-gstop="no"]'); const s2 = await J('{ask:!!ph.querySelector(".gstopask"),on:G.on,paused:!!G.paused,mini:!!ph.querySelector(".cmini")}');
  await tap('.cmini [data-cmini="close"]'); await tap('.gstopask [data-gstop="yes"]'); const s3 = await J('{on:G.on,mini:!!ph.querySelector(".cmini"),stop:ui.stop}');
  await open(); await minimise(); await tap('.cmini [data-cmini="close"]'); const s4 = await J('{ask:!!ph.querySelector(".gstopask"),mini:!!ph.querySelector(".cmini"),stop:ui.stop}');
  ok('[stop] speaking: X shows "Stop the visit?", the Mini stays, the tour paused; Continue goes on; Stop ends the tour and the card; silent: X closes at once',
    s1.ask && s1.mini && s1.on && s1.paused && !s2.ask && s2.on && !s2.paused && s2.mini && !s3.on && !s3.mini && s3.stop === 'closed' && !s4.ask && !s4.mini && s4.stop === 'closed', { s1, s2, s3, s4 });
  tsec('stop');

  // ---------- [popout] ----------
  await tour(); await R('G.explicitPause=true;pauseTour();G.explicitPause=false;var j=D.tour.guideSteps.findIndex(function(s){return s.id==="g6"});stopSpeech();G.i=j;runStep();G.explicitPause=true;pauseTour();G.explicitPause=false;""'); await W(400);
  const p1 = await J('(function(){var m=ph.querySelector(".mpop"),c=ph.querySelector(".cmini");if(!m||!c)return null;var a=phRect(m),b=phRect(c);return{t:m.textContent,above:a.t+a.h<=b.t+1,sheet:WORLD_CONTROLS.indexOf(".mpop")>=0}})()');
  await tap('.mpop'); await W(300); const p3 = await J('ui.stop');
  await tour(); await R('G.explicitPause=true;pauseTour();G.explicitPause=false;var j=D.tour.guideSteps.findIndex(function(s){return s.id==="g6"});stopSpeech();G.i=j;runStep();""'); await W(300);
  await R('var j=D.tour.guideSteps.findIndex(function(s){return s.id==="g9"});stopSpeech();G.i=j;runStep();G.explicitPause=true;pauseTour();G.explicitPause=false;""'); await W(400);
  const p2 = await J('!!ph.querySelector(".mpop")');
  ok('[popout] a step with a picture: the pop-out above the Mini (a wall sheet); the next step without: gone; its tap opens the card at Half',
    !!p1 && p1.above && p1.sheet && /Azu is showing/.test(p1.t) && p2 === false && p3 === 'half', { p1, p2, p3 });
  tsec('popout');

  // ---------- [panel] ----------
  await R(base); await W(400); await tap('.gbtn-wrap.onwall .gbtn'); await W(400); const r1 = await J('(function(){var g=ph.querySelector(".gbmenu");return g?phRect(g):null})()');
  const bar = await J('(function(){var b=ph.querySelector(".mn-bar .ts-navbar");return b?phRect(b):null})()');
  await R(base); await W(400); await tap('.azfab'); await W(500); const r2 = await J('(function(){var g=ph.querySelector(".gbmenu");return g?phRect(g):null})()');
  const W0 = await J('ph.offsetWidth'), same = r1 && r2 && ['l', 't', 'w', 'h'].every(k => Math.abs(r1[k] - r2[k]) <= 1);
  ok('[panel] the guide panel from the AI button and from Azu: the same rect, a full-width sheet just above the bar',
    same && r1.w >= W0 - 32 && bar && r1.t + r1.h <= bar.t && bar.t - (r1.t + r1.h) <= 16, { r1, r2, bar, W0 });
  tsec('panel');

  // ---------- [position] ----------
  await R(base); await R('LAB.previewBar=true;edGoNode("1.3.4");""'); await W(1000);
  const pick = async v => { const s = `[data-set="@D.app.main.miniPlayer"][data-v="${v}"]`; await R(`var f=ed.querySelector('[data-fo="ap:arcomp"]');if(f&&!f.open)f.querySelector("summary").click();""`); await W(400); await R(`var b=ed.querySelector('${s}');for(var d=b&&b.closest("details");d;d=d.parentElement&&d.parentElement.closest("details"))d.open=true;""`); await W(200); await p.locator(s).scrollIntoViewIfNeeded(); await p.locator(s).click(); await W(300) };
  await pick('above'); const v1 = await J('D.app.main.miniPlayer'); await tour(); const q1 = await J('{btn:!!ph.querySelector(".gbtn-wrap .gb-gcapsule"),mini:!!ph.querySelector(".cmini .gcapsule"),b10:!!ph.querySelector(\'.cmini [data-g="back10"]\'),bar:!!ph.querySelector(".mainc .mn-bar")}');
  await R(base); await pick('bar'); await tour(); const q2 = await J('{btn:!!ph.querySelector(".gbtn-wrap .gb-gcapsule"),mini:!!ph.querySelector(".cmini .gcapsule"),bar:!!ph.querySelector(".mainc .mn-bar")}');
  await R(base); await p.keyboard.press('Control+z'); await W(300); const v3 = await J('D.app.main.miniPlayer');
  ok('[position] Above the bar: the capsule in the AI button, -10 s in the Mini, the bar back; Replaces the bar: the capsule in the Mini, no bar; Undo one step',
    v1 === 'above' && q1.btn && !q1.mini && q1.b10 && q1.bar && !q2.btn && q2.mini && !q2.bar && v3 === 'above', { v1, q1, q2, v3 });
  await R('D.app.main.miniPlayer="bar";' + base);
  tsec('position');

  // ---------- [onbar] ----------
  await R(base); await W(400); await R('var q=D.wall.pois.filter(function(x){return x.card==="painting"&&!x.soon})[0];tapOpen(q.id);""'); await W(900);
  const ob = await J('(function(){var bar=ph.querySelector(".mainc .mn-bar .ts-navbar"),g=ph.querySelector(".gbtn-wrap.onwall .gbtn");if(!bar||!g||!g.getClientRects().length)return{bar:!!bar,gb:!!g,tap:!!ui.tap};var B=phRect(bar),G1=phRect(g),cx=G1.l+G1.w/2,cy=G1.t+G1.h/2;' +
    'return{tap:!!ui.tap,inBar:cx>B.l+B.w*0.3&&cx<B.l+B.w*0.7&&cy>B.t-G1.h/2&&cy<B.t+B.h,top:!!ph.querySelector(".mainc .mn-top")}})()');
  const halo = await J('(function(){var g=ph.querySelector(".gbtn-wrap.onwall .gbtn");if(!g)return null;var r=g.getBoundingClientRect();gbDropHalo({clientX:r.left+r.width/2,clientY:r.top+r.height/2});var sh=getComputedStyle(g).boxShadow,ac=themeRgbaCss(getComputedStyle(ph).getPropertyValue("--ts-accent").trim()),on=g.classList.contains("gb-drop");g.classList.remove("gb-drop");return{on:on,ring:!!ac&&sh.indexOf(ac.slice(0,3).join(", "))>=0,sh:sh.slice(0,160)}})()');
  await tap('.mainc .mn-bar [data-navsec="explore"]'); await W(500); const ex = await J('{view:ui.view,tap:!!ui.tap}');
  ok('[onbar] On tap open: the bar stays with the AI button in its middle slot (no lone corner button), the top row gives the top to On tap; the bar\'s Explore (a real tap) opens Explore; Azu over the AI button: the drop halo\'s accent ring',
    ob && ob.tap && ob.inBar && !ob.top && halo && halo.on && halo.ring && ex.view === 'explore' && !ex.tap, { ob, halo, ex });
  tsec('onbar');

  // ---------- [toprow] ----------
  await R(base); await W(500);
  const tr = await J('(function(){var q=ph.querySelector(".mainc .fd-q"),f=ph.querySelector(".mainc [data-fdfilter]"),m=ph.querySelector(".mainc .fd-mic"),s=document.createElement("span"),cs=getComputedStyle(q);s.textContent=q.placeholder;s.style.font=cs.font;s.style.position="absolute";s.style.whiteSpace="nowrap";ph.appendChild(s);var need=s.getBoundingClientRect().width/(ph.getBoundingClientRect().width/ph.offsetWidth);s.remove();' +
    'var gear=ph.querySelector(\'[data-maintop="settings"] svg\');return{filter:!!f&&!!f.getClientRects().length&&getComputedStyle(f).display!=="none",mic:!!m,ph:q.placeholder,need:Math.round(need),have:Math.round(phRect(q).w),cog:!!gear&&!!gear.querySelector("path")&&gear.querySelector("path").getAttribute("d").split("L").length>=24}})()');
  ok('[toprow] at rest on a phone held upright: the filters button in the field beside the mic, "Search or ask" whole (its width fits), Settings a gear (a cog)',
    tr.filter && tr.mic && tr.ph === 'Search or ask' && tr.have >= tr.need && tr.cog, tr);
  tsec('toprow');

  ok('no page errors', !errs.length, errs.slice(0, 3));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})();
