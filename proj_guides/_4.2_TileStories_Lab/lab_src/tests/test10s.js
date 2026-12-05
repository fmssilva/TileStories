// test10s (Playwright + the installed Edge): node tests/test10s.js -> PASS/FAIL per check. Merge round P2.3b: the motion levels, the
// phone's Reduce Motion and the Editor's motion rows, by real clicks (services/motion.js, core/theme.js's resolved class,
// editor/app-tab.js, editor/kit.js's profile bar, phone/preview-bar.js), LANG_MOTION_MAP.md §4 and §5: the motion's reach test.
// [levels] App › 1.5 Policy › Accessibility and motion › Motion level (moved there by V7d3) (a real click on each option): Follow moves (loops running on the card); Calm puts
//   ts-motion-calm on the phone, no loop runs (no infinite animation on the phone) and the page opening still zooms (a transform
//   animation); Reduced puts ts-motion-reduced, the duration tokens at 0.2 s, and the page opening, a tour step, the dock and the
//   sheet hold only finite opacity animations of at most 0.2 s (nothing travels: the sheet's stop jumps); each click one Undo step,
//   and Undo returns the level and the class;
// [cuts] App › 1.2 Styles › Effects › Under Reduce Motion = Cuts (a real click): one Undo step; its demo opens the Story's page under
//   Reduced and it cuts (no animation at all), the duration tokens at 0 s; Undo: Fades again, the tokens at 0.2 s;
// [phone] the preview bar's Phone motion (real clicks: This computer's -> moving -> Reduce Motion): with the visitor's pick The
//   phone's, the phone follows it (ts-motion-reduced, why "the phone"; the scope bar's Reduce motion stays on Phone), takes no Undo step; the visitor's
//   Reduced wins over a phone that does not ask ("the visitor");
// [bar] the scope bar's Motion › Reduced and › Phone (real clicks): P.profile.motion, the class, no Undo step; Follow with the
//   phone off moves again.
// MUTATE=1: the class ignores the resolved level (always follow), the phone's stand-in ignored, Cuts ignored by the modules:
//   [levels], [phone], [cuts] turn red.
const { chromium, labUrl } = require('./pw');
const { bar, barPressed } = require('./bar');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1250 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const tap = async sel => { await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.click(sel); await W(300) };
  if (process.env.MUTATE) {
    await R('motionLevelOf=function(m){return "follow"};var _pe=profileEnv;profileEnv=function(){var e=_pe();e.phoneReduce=false;return e};motionOf=function(k){return motionOfFor(k,motionNow(),"fade")};""');
    console.log('MUTATION: the class always follow, the phone\'s stand-in ignored, Cuts ignored by the modules');
  }
  const reset = 'if(G.on)stopTour();if(G.gd.pages)gdPagesEnd("test",false);gdStop("test");closeOverlays();LAB.previewBar=true;LAB.noCamera=false;LAB.rowDemo=true;LAB.phone.reduce=false;D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;' +
    'P.profile=profileDefaults();P.profile.asked=true;P.profile.lang="en";D.app.theme.motion=scopeFull("D.app.theme.motion","follow");D.app.motion.reduced="fade";applyTokens();' +
    'pointOpen("painting");goScreen("main",{stop:"half",reset:true});ui.tab="app";ui.level=1;ui.stylesPane="effects";ui.stylesTab="";ui.op={"n:1.5":true,"pol:access":true,"n:1.2":true,"n:1.2.5":true,"ap:motion":true};emit("profileChanged","test");renderAll(false);""';
  await R(reset); await W(500);
  const steps = () => R('undoPast.length');
  const undo = async () => { if (await R('!document.getElementById("undo").disabled')) await tap('#undo'); else await R('undo();""'); await W(300) };
  const level = () => R('[].slice.call(ph.classList).filter(function(c){return/^ts-motion-/.test(c)}).join(" ")');
  const tok = n => R('getComputedStyle(ph).getPropertyValue("' + n + '").trim()');
  // the animations running on the phone now: name, iterations, duration, the properties they move
  const anims = () => R('JSON.stringify(document.getAnimations().filter(function(a){var t=a.effect&&a.effect.target;return t&&ph.contains(t)&&a.playState==="running"}).map(function(a){var t=a.effect.getTiming(),k=a.effect.getKeyframes?a.effect.getKeyframes():[],pr={};k.forEach(function(f){Object.keys(f).forEach(function(x){if(!/^(offset|easing|composite|computedOffset)$/.test(x))pr[x]=1})});if(a.transitionProperty)pr[a.transitionProperty]=1;return{n:a.animationName||a.transitionProperty||"js",inf:t.iterations===Infinity,ms:Math.round(+t.duration||0),p:Object.keys(pr)}}))').then(JSON.parse);
  const quiet = list => list.filter(a => a.inf || a.ms > 200 || a.p.some(x => x !== 'opacity'));
  const openStory = async () => { await R('goScreen("main",{stop:"half"});renderPhone(false);var g=scr.querySelector(\'[data-go="story"]\');if(g)g.scrollIntoView({block:"center"});""'); await W(250); await p.click('#ph [data-go="story"]'); return anims() };
  const back = async () => { await W(700); await R('goScreen("main",{stop:"half"});renderAll(false);""'); await W(300) };

  // ---------- [levels] ----------
  const f0 = await anims();
  ok('[levels] Follow (the phone off): ts-motion-follow, and the card moves (its loops running: the pins\' pulse, the hero\'s pan, the open row\'s nudge)', /ts-motion-follow/.test(await level()) && f0.some(a => a.inf), f0.filter(a => a.inf).map(a => a.n));
  let s0 = await steps(); await tap('#ed [data-set="@D.app.theme.motion"][data-v="calm"]'); await W(400);
  const c0 = await anims();
  ok('[levels] Motion level › Calm (a real click): D.app.theme.motion, ts-motion-calm on the phone, one Undo step, and no loop runs on the phone', (await R('pv("D.app.theme.motion")')) === 'calm' && /ts-motion-calm/.test(await level()) && (await steps()) === s0 + 1 && !c0.some(a => a.inf), c0.filter(a => a.inf).map(a => a.n));
  const cOpen = await openStory();
  ok('[levels] ...Calm keeps the transitions: the Story\'s page still zooms out of its preview (a transform animation, not a fade)', cOpen.some(a => a.p.includes('transform')) && !(await R('!!PO.log[PO.log.length-1].fade')), cOpen.map(a => a.n + ':' + a.p.join('+')));
  await back();
  s0 = await steps(); await tap('#ed [data-set="@D.app.theme.motion"][data-v="reduced"]'); await W(400);
  ok('[levels] Motion level › Reduced (a real click): ts-motion-reduced on the phone, one Undo step, the duration tokens at 0.2 s (a transition keeps a 0.2 s fade, C13)', /ts-motion-reduced/.test(await level()) && (await steps()) === s0 + 1 && (await tok('--ts-duration')) === '0.2s' && (await tok('--ts-duration-slower')) === '0.2s', [await tok('--ts-duration'), await tok('--ts-duration-slower')]);
  const rIdle = await anims(), rOpen = await openStory(), rLog = await R('JSON.stringify(PO.log[PO.log.length-1])');
  ok('[levels] ...Reduced: on the card nothing runs, and the page opening holds only finite opacity animations of at most 0.2 s (a dissolve, no zoom)', !quiet(rIdle).length && rOpen.length > 0 && !quiet(rOpen).length && /"fade":true/.test(rLog), { idle: quiet(rIdle), open: rOpen, log: rLog });
  await back();
  await R('goScreen("main",{stop:"peek"});renderPhone(false);""'); await W(400); await R('sheetTo("full");renderPhone(true);""'); await W(60);
  const sheetTop = await R('scr.offsetTop'), sheetT = await R('getComputedStyle(scr).transitionDuration.split(",").every(function(d){return parseFloat(d)===0})?"none":getComputedStyle(scr).transition');
  ok('[levels] ...Reduced: the sheet\'s stop jumps (Peek to Full: at the top at once, no transition of its top)', sheetTop === 0 && sheetT === 'none', [sheetTop, sheetT]);
  await R('goScreen("main",{stop:"half"});renderAll(false);startTour();""'); await W(1800);
  const rTour = await anims(), dock = await R('!!ph.querySelector(".gdock")');
  ok('[levels] ...Reduced: a tour step with the dock and the mascot holds only finite opacity animations of at most 0.2 s (no loop, no travel)', dock && !quiet(rTour).length, quiet(rTour));
  await R('if(G.on)stopTour();""'); await W(300);
  await undo(); const u1 = await level(); await undo(); const u2 = await level();
  ok('[levels] Undo: Calm again (ts-motion-calm), then Follow the phone (ts-motion-follow)', /ts-motion-calm/.test(u1) && /ts-motion-follow/.test(u2) && (await R('pv("D.app.theme.motion")')) === 'follow', [u1, u2]);

  // ---------- [cuts] ----------
  await R(reset); await W(400);
  s0 = await steps(); await tap('#ed [data-set="@D.app.motion.reduced"][data-v="cut"]'); await W(150);
  const cutAn = await anims(), cutLog = await R('JSON.stringify(PO.log[PO.log.length-1])');
  ok('[cuts] Under Reduce Motion › Cuts (a real click): D.app.motion.reduced, one Undo step; its demo opens the Story\'s page under Reduced and it cuts (no animation at all)', (await R('D.app.motion.reduced')) === 'cut' && (await steps()) === s0 + 1 && (await R('ui.view')) === 'story' && /"cut":true/.test(cutLog) && !cutAn.length, { cutLog, cutAn });
  ok('[cuts] ...the phone\'s duration tokens at 0 s under Reduced (every one: --ts-duration, -slower, -fade)', /ts-motion-reduced/.test(await level()) && (await tok('--ts-duration')) === '0s' && (await tok('--ts-duration-slower')) === '0s' && (await tok('--ts-duration-fade')) === '0s', [await tok('--ts-duration'), await tok('--ts-duration-fade')]);
  await undo();
  ok('[cuts] Undo: Fades again, the tokens back at 0.2 s', (await R('D.app.motion.reduced')) === 'fade' && (await tok('--ts-duration-fade')) === '0.2s' && (await tok('--ts-duration')) === '0.2s', await tok('--ts-duration'));
  await back(); const fOpen = await openStory();
  ok('[cuts] ...and the page opening dissolves again (finite opacity animations of at most 0.2 s)', fOpen.length > 0 && !quiet(fOpen).length, fOpen);

  // ---------- [phone] ----------
  await R(reset.replace('LAB.phone.reduce=false;', 'LAB.phone.reduce=null;')); await W(400);
  s0 = await steps();
  await tap('#ptool [data-pt="phoneReduce"]'); const ph1 = [await R('LAB.phone.reduce'), await level()];
  await tap('#ptool [data-pt="phoneReduce"]'); const ph2 = [await R('LAB.phone.reduce'), await level(), await R('motionNow().why'), (await barPressed(p)).join(' ')];
  ok('[phone] the preview bar\'s Phone motion (real clicks): moving -> follow; Reduce Motion -> ts-motion-reduced, "the phone", the Reduce motion of the scope bar still on Phone; no Undo step', ph1[0] === false && /ts-motion-follow/.test(ph1[1]) && ph2[0] === true && /ts-motion-reduced/.test(ph2[1]) && ph2[2] === 'the phone' && /motion\|phone/.test(ph2[3]) && (await steps()) === s0, { ph1, ph2 });
  const phAn = await anims();
  ok('[phone] ...the phone asking: nothing loops on the card', !phAn.some(a => a.inf), phAn.filter(a => a.inf).map(a => a.n));
  await tap('#ptool [data-pt="phoneReduce"]');
  ok('[phone] ...a third click: this computer\'s own again (null)', (await R('LAB.phone.reduce')) === null);

  // ---------- [bar] ----------
  await R('LAB.phone.reduce=false;emit("profileChanged","phone");renderAll(true);""'); await W(300); s0 = await steps();
  await bar(p, 'motion', 'reduced');
  ok('[bar] the scope bar\'s Motion › Reduced (a real click): P.profile.motion, ts-motion-reduced, "the visitor" over a phone that does not ask, no Undo step', (await R('P.profile.motion')) === 'reduced' && /ts-motion-reduced/.test(await level()) && (await R('motionNow().why')) === 'the visitor' && (await steps()) === s0);
  await bar(p, 'motion', 'phone'); await W(400); const bAn = await anims();
  ok('[bar] ...Motion › Phone with the phone off: Follow, the loops running again', /ts-motion-follow/.test(await level()) && bAn.some(a => a.inf), bAn.filter(a => a.inf).map(a => a.n));

  ok('no page errors', !errs.length, errs.slice(0, 3));
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + ' (test10s, ' + Math.round((Date.now() - T0) / 1000) + ' s)');
  await R(reset.replace('LAB.phone.reduce=false;', 'LAB.phone.reduce=null;')); await b.close(); process.exit(fails ? 1 : 0);
})();
