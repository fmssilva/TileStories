// test10j (Playwright + the installed Edge): node tests/test10j.js -> PASS/FAIL per check. Merge round P1b.2: the one profile bar,
// Settings and Forget on the one profile, and every text at XL (core/profile.js, editor/kit.js's profile bar, phone/settings.js,
// core/theme.js's text steps).
// [bar] by real clicks on the profile bar above the Editor: Look Playful, Mode Dark, Audience Expert, Time, Text XL, Motion Reduced,
//   Language PT: each writes its P.profile field, swaps its one class on the phone through profileChanged and the tokens (the
//   phone's title face, its sheet's colour, a paragraph's size x1.36, the reduce class), takes no Undo step; Expert shows Time
//   locked on Deep (the other two disabled, the tag says why), and the card hides Expert's hidden block;
// [same] Settings (real taps on the card's chrome, then Family, Quick, XL...) writes the same P.profile fields the bar shows
//   pressed; the bar's pick shows pressed in Settings;
// [forget] Detail Card › Saved answers › Forget (a real click): every P.profile field back to a new visitor's, D unchanged, the
//   phone back on the defaults' classes;
// [xl] text XL in Premium and Playful, light: the card at Full scrolled through and the dock in a tour: no text clipped (a box
//   whose words overflow it, cut by overflow or ellipsis), no two texts overlapping, the hero's start button clear of the Locate
//   pin (measured on the page, with the numbers in the message).
// MUTATE=1: the bar writes the Lab's P.vis instead of P.profile, Settings' Family writes nothing, Forget keeps the profile and the
//   hero's button keeps one line and its old room: [bar], [same], [forget] and [xl] turn red.
const { chromium, labUrl } = require('./pw');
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
    await R('setProfile=function(k,v){P.vis[k]=v;emit("profileChanged",k)};var _f=profileForget;profileForget=function(){emit("profileChanged","forget")};' +
      'document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest(\'[data-prof^="audience|"]\');if(b)e.stopImmediatePropagation()},true);' +
      'var st=document.createElement("style");st.textContent=".hero .hact.hs-row{padding-right:0!important}.hero .hact.hs-row .gstart{white-space:nowrap!important}";document.head.appendChild(st);""');
    console.log('MUTATION: the bar writes P.vis, Settings\' Family is lost, Forget keeps the profile, the hero\'s button on one line with no room');
  }
  const reset = 'if(G.on)stopTour();if(G.gd.pages)gdPagesEnd("test",false);gdStop("test");closeOverlays();LAB.previewBar=false;LAB.noCamera=false;D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.lang="en";' +
    'P.profile=profileDefaults();P.profile.asked=true;P.profile.motion="reduced";D.wall.theme={};Object.assign(D.app.theme,{mode:"light",look:"premium",accent:"heritage",roundness:"soft",density:"comfortable",glass:"blur",motion:"follow"});applyTokens();' +
    'pointOpen("painting");goScreen("card",{stop:"half",reset:true});ui.tab="app";ui.level=1;ui.op={};emit("profileChanged","test");renderAll(false);""';
  await R(reset); await W(400);
  const cls = () => R('[].slice.call(ph.classList).filter(function(c){return/^ts-/.test(c)}).join(" ")');
  const undoN = () => R('undoPast.length');
  const u0 = await undoN(), c0 = await cls();
  // ---------- [bar] ----------
  const titleFace = () => R('var t=[].slice.call(ph.querySelectorAll(".hero *")).filter(function(x){return[].some.call(x.childNodes,function(n){return n.nodeType===3&&/Ribeira Palace/.test(n.textContent)})})[0];t?getComputedStyle(t).fontFamily:""');
  await tap('#pbar [data-pf="look|playful"]');
  const cl = await cls(), face = await titleFace();
  ok('[bar] Look › Playful (a real click): P.profile.look, the phone\'s ts-look-playful and its picks (cobalt, round), the rounded titles (Fredoka)', (await R('P.profile.look')) === 'playful' && /ts-look-playful/.test(cl) && /ts-accent-cobalt/.test(cl) && /Fredoka/.test(face), { cl, face });
  await tap('#pbar [data-pf="mode|dark"]');
  const sheet = await R('getComputedStyle(ph).getPropertyValue("--ts-sheet-open").trim()');
  ok('[bar] Mode › Dark: ts-mode-dark, and the phone\'s sheet is Playful\'s dark navy #182050 (W\'s, call 10)', (await R('P.profile.mode')) === 'dark' && /ts-mode-dark/.test(await cls()) && /rgb\(24, 32, 80\)/.test(sheet), sheet);
  await R('goScreen("card",{stop:"full"});renderPhone(false);""'); await W(300);
  const parM = await R('var e=ph.querySelector(".el-par,.bprev p");e?parseFloat(getComputedStyle(e).fontSize):0');
  await tap('#pbar [data-pf="text|xl"]');
  const parXL = await R('var e=ph.querySelector(".el-par,.bprev p");e?parseFloat(getComputedStyle(e).fontSize):0');
  ok('[bar] Text › XL: ts-text-xl, a paragraph of the card x1.36 (every text, not the paragraphs alone)', /ts-text-xl/.test(await cls()) && parM > 0 && Math.abs(parXL / parM - 1.36) < 0.02, { parM, parXL });
  await tap('#pbar [data-pf="motion|reduced"]'); await tap('#pbar [data-pf="motion|phone"]');
  const red0 = await R('ph.classList.contains("ts-motion-reduced")'); await tap('#pbar [data-pf="motion|reduced"]'); const red1 = await R('ph.classList.contains("ts-motion-reduced")');
  ok('[bar] Motion › Reduced: P.profile.motion and the phone still (its ts-motion-reduced class); Phone: moving again', !red0 && red1 && (await R('P.profile.motion')) === 'reduced');
  await tap('#pbar [data-pf="lang|pt"]');
  ok('[bar] Language › PT: langNow().lang, the card in Portuguese', (await R('langNow().lang')) === 'pt' && /Paço|Ribeira/.test(await R('ph.querySelector(".hero").textContent')));
  await tap('#pbar [data-pf="lang|en"]');
  await tap('#pbar [data-pf="audience|expert"]');
  const lock = await R('JSON.stringify([].map.call(document.querySelectorAll(\'#pbar [data-pgrp="time"] button\'),function(b){return b.dataset.pf+(b.disabled?":off":"")+(b.getAttribute("aria-pressed")==="true"?":on":"")}).concat([(document.querySelector(\'#pbar [data-pgrp="time"] .plock\')||{}).textContent]))');
  const quiz = await R('var q=ph.querySelector(\'[data-ref="b:b_quiz"]\');q?getComputedStyle(q).display:"absent"');
  ok('[bar] Audience › Expert: Time locked on Deep (Quick and Classic disabled, the tag says why), the quiz block hidden for Expert', lock === JSON.stringify(['time|quick:off', 'time|classic:off', 'time|deep:on', 'Expert: Deep']) && (quiz === 'none' || quiz === 'absent'), { lock, quiz });
  await tap('#pbar [data-pf="audience|explorer"]'); await tap('#pbar [data-pf="time|quick"]');
  ok('[bar] Explorer › Time › Quick: unlocked, P.profile.time quick', (await R('P.profile.time')) === 'quick' && (await R('timeNow()')) === 'quick');
  ok('[bar] every pick is the visitor\'s: no Undo step taken (P, never D), the bar above the Editor\'s tabs', (await undoN()) === u0 && (await R('!!document.querySelector(".pbar + .utabs")')), await undoN());

  // ---------- [same] ----------
  await R(reset); await W(300);
  await R('var c=[].filter.call(ph.querySelectorAll("[data-act=cardsettings]"),function(i){return i.getClientRects().length&&getComputedStyle(i.closest(".ts-topbar")).visibility!=="hidden"})[0];c&&c.setAttribute("data-t10j","set");""');
  await tap('#ph [data-t10j="set"]');
  await tap('#ph [data-prof="audience|family"]'); await tap('#ph [data-prof="time|deep"]'); await tap('#ph [data-prof="text|l"]'); await tap('#ph [data-prof="mode|dark"]');
  const prof = await R('JSON.stringify(P.profile)'), pressed = await R('JSON.stringify([].map.call(document.querySelectorAll(\'#pbar [aria-pressed="true"]\'),function(b){return b.dataset.pf}))');
  ok('[same] Settings › Family, Deep, L, Dark (real taps): the same P.profile fields, and the bar shows them pressed', /"audience":"family"/.test(prof) && /"time":"deep"/.test(prof) && /"text":"l"/.test(prof) && /"mode":"dark"/.test(prof) &&
    ['audience|family', 'time|deep', 'text|l', 'mode|dark'].every(x => pressed.indexOf(x) >= 0), { prof, pressed });
  await tap('#pbar [data-pf="look|premium"]');
  ok('[same] the bar\'s Premium shows pressed in Settings (one field, two controls)', (await R('(ph.querySelector(\'[data-prof="look|premium"]\')||{}).getAttribute&&ph.querySelector(\'[data-prof="look|premium"]\').getAttribute("aria-checked")')) === 'true');

  // ---------- [forget] ----------
  const dOf = 'JSON.stringify(D)', dBefore = await R(dOf);
  await R('ui.tab="card";ui.level=1;ui.op={s0:true,s0card:true};renderEditor();""'); await W(200);
  await tap('#ed [data-forget]');
  const pf = await R('JSON.stringify(P.profile)'), pd = await R('JSON.stringify(profileDefaults())'), dAfter = await R(dOf);
  ok('[forget] Forget (a real click): every P.profile field back to a new visitor\'s, and D unchanged (D.guidance included: an audience\'s Guidance preset is read, never written)',pf === pd && dAfter === dBefore, { pf });
  ok('[forget] ...the phone back on the defaults\' classes (Premium, light, text M)', /ts-look-premium/.test(await cls()) && /ts-mode-light/.test(await cls()) && /ts-text-m\b/.test(await cls()), await cls());

  // ---------- [xl] measured ----------
  const measure = `(function(root){var vis=function(e){var s=getComputedStyle(e);return s.display!=="none"&&s.visibility!=="hidden"&&+s.opacity>0.05},clip=[],texts=[];
    root.querySelectorAll("*").forEach(function(e){if(!vis(e)||e.closest(".audhidden,#ptool")||(e.closest(".bc")&&!e.closest(".on")))return;var own=[].some.call(e.childNodes,function(n){return n.nodeType===3&&n.textContent.trim().length>1});if(!own)return;
      var s=getComputedStyle(e),r=e.getBoundingClientRect();if(r.width<2||r.height<2)return;
      /* a teaser that fades out by design (a mask: the Story preview's capfade) is cut on purpose, not clipped */
      if((s.webkitMaskImage||s.maskImage||"none")!=="none")return;
      var cutX=(s.overflowX!=="visible"||s.textOverflow==="ellipsis")&&e.scrollWidth>e.clientWidth+1,cutY=s.overflowY!=="visible"&&s.overflowY!=="auto"&&s.overflowY!=="scroll"&&e.scrollHeight>e.clientHeight+2;
      if(cutX||cutY)clip.push((e.className||e.tagName)+": "+e.textContent.trim().slice(0,24)+" ("+e.scrollWidth+"x"+e.scrollHeight+" in "+e.clientWidth+"x"+e.clientHeight+")");
      var rg=document.createRange();rg.selectNodeContents(e);[].forEach.call(rg.getClientRects(),function(q){if(q.width>1&&q.height>1)texts.push({e:e,r:q})})});
    var over=[];for(var i=0;i<texts.length;i++)for(var j=i+1;j<texts.length;j++){var a=texts[i],b=texts[j];if(a.e===b.e||a.e.contains(b.e)||b.e.contains(a.e))continue;
      var w=Math.min(a.r.right,b.r.right)-Math.max(a.r.left,b.r.left),h=Math.min(a.r.bottom,b.r.bottom)-Math.max(a.r.top,b.r.top);if(w>2&&h>2)over.push(a.e.textContent.trim().slice(0,18)+" / "+b.e.textContent.trim().slice(0,18))}
    return JSON.stringify({clip:clip.slice(0,8),over:over.slice(0,8),n:texts.length})})`;
  for (const look of ['premium', 'playful']) {
    await R(reset); await R(`P.profile.text="xl";P.profile.look="${look}";emit("profileChanged","text");goScreen("card",{stop:"full",reset:true});renderAll(false);""`); await W(500);
    const g = await R('var a=ph.querySelector(".hero .gstart"),l=document.querySelector(".ts-locate");if(!a||!l)"none";else{var r=a.getBoundingClientRect(),q=l.getBoundingClientRect();JSON.stringify({btn:[r.left,r.right,r.top,r.bottom].map(Math.round),pin:[q.left,q.right,q.top,q.bottom].map(Math.round),gap:Math.round(q.left-r.right)})}');
    const gj = g === 'none' ? null : JSON.parse(g);
    ok(`[xl] ${look}: the hero's start button clear of the Locate pin (the pin's column kept)`, !!gj && (gj.gap >= 4 || gj.pin[3] <= gj.btn[2] || gj.pin[2] >= gj.btn[3]), g);
    let cl = [], ov = [], n = 0, H = await R('scr.scrollHeight'), V = await R('scr.clientHeight');
    for (let y = 0; y < H; y += Math.round(V * 0.8)) {
      await R(`scr.scrollTop=${y};""`); await W(120);
      const m = JSON.parse(await R(measure + '(scr)')); cl = cl.concat(m.clip); ov = ov.concat(m.over); n += m.n;
    }
    ok(`[xl] ${look}: the card at Full, scrolled through (${H} px): no text clipped`, n > 50 && [...new Set(cl)].length === 0, [...new Set(cl)].slice(0, 6));
    ok(`[xl] ${look}: ...no two texts overlapping`, [...new Set(ov)].length === 0, [...new Set(ov)].slice(0, 6));
    /* the dock at Mini shows glyphs only: the one text box it had was the ±10 s glyph's SVG "10", drawn as lines since merge P3.4a
       (uiIcon). The open dock at XL clips its eyebrow (also before P3.4a): P3.4b's dock geometry */
    await R('goScreen("card",{stop:"half"});renderAll(false);startTour();""'); await W(1500);
    const dk = { clip: [], over: [], n: 0 };
    for (const sel of ['.gdock', '.gbubble', '.gcap']) { const m = await R('var r=ph.querySelector("' + sel + '");r?' + measure + '(r):"{\\"clip\\":[],\\"over\\":[],\\"n\\":0}"'); const j = JSON.parse(m); dk.clip.push(...j.clip); dk.over.push(...j.over); dk.n += j.n }
    ok(`[xl] ${look}: the dock in a tour (its panel, the bubble, the captions): no text clipped, none overlapping (${dk.n} text boxes)`, dk.clip.length === 0 && dk.over.length === 0, dk);
    await R('if(G.on)stopTour();""');
  }
  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})();
