// test10u (Playwright + the installed Edge): node tests/test10u.js -> PASS/FAIL per check. Merge round P3.1: the guide's reach on the
// phone (COMPONENT_MAP §4 "The guide" rows, §5 P3.1; tests/test10t is the static half). Real clicks on the scope bar switch the look
// (Premium / Playful) and the mode (light / dark); each of the guide's parts is drawn as the visitor sees it and every colour it paints is
// read back from the computed style.
// [reach] in each of the 4 profiles, every colour each part paints (words, grounds, borders) is one of the theme's resolved values for that
//   profile (core/theme.js's themeResolve): no part keeps a value of its own. The parts: the dock in its four Looks (Ink glass, Paper glass,
//   Player sheet, Teleprompter) at Mini and Open, the teleprompter strip, the ✦'s menu, the tour's end panel (the beats, the Stop
//   question and the bubbles are read by tests/test10t's scan; P3.4 adds them here with the dock as a composite);
// [follows] each part's colours change between light and dark (Premium and Playful) and between Premium and Playful (light and dark): the
//   look and the mode reach it through the tokens;
// [glass] (call 15 C10) Playful draws its own solid ground (cream, opaque in light since V7d; opaque deep navy #262E6B in dark since V7d2) on Paper glass's Mini, with no
//   blur (Unity never blurs behind a panel, V6). The Premium half (the Glass knob's Solid) retired with the knob (V7a).
// MUTATE=1: the dock's Ink glass paints a literal near-black, the glass solid option lays its old tint again: [reach] and
//   [glass] turn red.
const { chromium, labUrl } = require('./pw');
const { bar, barSel, barGroup, barPressed, barNote } = require('./bar');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1250 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const tap = async sel => { await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.click(sel); await W(250) };
  const until = async (js, ms) => { const t = Date.now(); while (Date.now() - t < ms) { if (await R(js)) return true; await W(150) } return false };
  if (process.env.MUTATE) {
    await R('var st=document.createElement("style");st.textContent="#ph .gdock.lk-ink.sk-aurora,#ph .gdock.lk-ink.sk-dark,#ph .gdock.lk-ink.sk-light{background-color:#1C1A21!important}";document.head.appendChild(st);' +
      'themeStyle("balloons").modes[0].tokens.colours.push({name:"--ts-app-glass",value:"#FFF8EC@0.84"});applyTokens();""');
    console.log('MUTATION: Ink glass paints #1C1A21 of its own; Balloons\' light glass turns see-through');
  }
  const base = 'ui.device="phone_p";DEVICES.phone_p.h=844;if(G.on)stopTour();if(G.gd.pages)gdPagesEnd("test",false);gdBeatClose();gdStop("test");if(G.ga.on)gaEnd("test");G.te.open=false;closeOverlays();' +
    'D.card.hints.on=false;LAB.previewBar=true;LAB.rowDemo=false;P.profile.lang="en";P.guide.mute=true;P.introSeen=true;P.profile.motion="reduced";D.app.theme.accent=scopeFull("D.app.theme.accent","heritage");applyTokens();' +
    'D.guide.voice.set="device";D.guide.panel="dock";D.guide.dockStart="mini";D.guide.mascot=true;D.app.materials.glass.aurora="on";D.guidance.on=true;D.guidance.kinds.forEach(function(k){k.on=false});G.gd.manual=true;' +
    'pointOpen("painting");goScreen("main",{stop:"full",reset:true});ui.tab="app";ui.level=1;ui.op={"ap:look":true};renderAll(false);""';
  await R(base); await W(500);
  // the theme's resolved colours for the profile the phone shows, as the browser computes them (rgb / rgba strings)
  const tokenColours = () => R(`(function(){var v=themeResolve(themeMode(),Object.assign({},themePicks(),{text:profileNow().text})),s={};Object.keys(v).forEach(function(n){var c=themeRgba(String(v[n]));if(c)s[themeCss(v[n],"colours").replace(/\\s+/g,"")]=n});return JSON.stringify(s)})()`).then(JSON.parse);
  // every colour a part paints: words, grounds, borders, outlines; the mascot's art and the pictures are not theme (skipped)
  const paints = sel => R(`(function(){var root=ph.querySelector(${JSON.stringify(sel)});if(!root)return"null";var out=[],seen={};
    var els=[root].concat([].slice.call(root.querySelectorAll("*")));els.forEach(function(e){if(e.closest(".gd-av,.mascot,.azfab,.azstill,svg,img,canvas,.gd-mstar"))return;var cs=getComputedStyle(e);if(cs.display==="none"||cs.visibility==="hidden")return;
      var add=function(k,v){v=String(v).replace(/\\s+/g,"");if(!v||/rgba\\(\\d+,\\d+,\\d+,0\\)/.test(v)||/\\/0\\)$/.test(v)||v==="transparent")return;
        /* a word's tail: its share of the highlighter's wash (color-mix in the Lab; per-character vertex colours in Unity): the wash's own rgb */
        if(k==="background"&&/^color\\(srgb/.test(v)&&/(^|\\s)(tw|gw|gdw|btw)(\\s|$)/.test(String(e.className))){var hl=themeRgba(String(themeResolve(themeMode(),themePicks())["--ts-highlight"])),q=cs.backgroundColor.match(/[\\d.]+/g).map(Number);
          if(hl&&[0,1,2].every(function(i){return Math.abs(q[i]*255-hl[i])<2}))return}
        var key=k+v;if(seen[key])return;seen[key]=1;out.push({k:k,v:v,el:(e.className&&e.className.baseVal===undefined?String(e.className):e.tagName).slice(0,40)})};
      if(e.childNodes&&[].some.call(e.childNodes,function(n){return n.nodeType===3&&n.textContent.trim()}))add("color",cs.color);
      add("background",cs.backgroundColor);if(parseFloat(cs.borderTopWidth)>0&&cs.borderTopStyle!=="none")add("border",cs.borderTopColor)});
    return JSON.stringify(out)})()`).then(JSON.parse);
  // the parts, each drawn the way the visitor meets it
  const PARTS = [
    ['dock: Ink glass Mini', 'D.guide.look="ink";startTour({id:"g2"});ui.dockH="mini";renderGuide();""', '.gdock'],
    ['dock: Ink glass Open', 'D.guide.look="ink";startTour({id:"g2"});ui.dockH="peek";renderGuide();""', '.gdock'],
    ['dock: Paper glass Mini', 'D.guide.look="paper";startTour({id:"g2"});ui.dockH="mini";renderGuide();""', '.gdock'],
    ['dock: Paper glass Open', 'D.guide.look="paper";startTour({id:"g2"});ui.dockH="peek";renderGuide();""', '.gdock'],
    ['dock: Player sheet Open', 'D.guide.look="player";startTour({id:"g2"});ui.dockH="peek";renderGuide();""', '.gdock'],
    ['dock: Teleprompter Open', 'D.guide.look="prompter";startTour({id:"g2"});ui.dockH="peek";renderGuide();""', '.gdock'],
    ['the teleprompter strip', 'D.guide.look="ink";D.guide.tourWords="tele";startTour({id:"g2"});ui.dockH="mini";renderGuide();""', '.gtele'],
    ['the ✦ and its menu', async () => { await R('goScreen("main",{stop:"closed"});renderAll(false);""'); await until('!!ph.querySelector(".gbtn-wrap .gbtn")', 3000); await R('gbMenu(true);""'); await until('!!ph.querySelector(".gbmenu")', 2000) }, '.gbmenu'],
    ['the tour\'s end', async () => { await R('D.guide.look="ink";startTour();stopSpeech();G.paused=false;G.i=D.tour.guideSteps.length-1;runStep();""'); await until('!!ph.querySelector(".tepanel")', 25000) }, '.tepanel']];
  const reset = 'if(G.on)stopTour();gdBeatClose();G.te.open=false;closeOverlays();renderAll(false);""';
  const PROFILES = [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']];
  const seen = {}, stray = [], drawn = {};
  for (const [look, mode] of PROFILES) {
    await bar(p, 'theme', look); await bar(p, 'mode', mode); await W(300);
    const tok = await tokenColours(), prof = look + '/' + mode;
    for (const [name, open, sel] of PARTS) {
      await R(reset); if (typeof open === 'function') await open(); else await R(open); await W(600);
      const got = await paints(sel); if (!got) { stray.push(prof + ' ' + name + ': not drawn'); continue }
      drawn[name] = (drawn[name] || 0) + 1;
      /* V7d: the same colour within 0.006 of alpha (the browser rounds a derived glass alpha: 0.9450 -> 0.945, 0.658 -> 0.66) */
      const px = s => (/\(([^)]+)\)/.exec(String(s)) || [0, ''])[1].split(',').map(Number), near = v => { const q = px(v); return Object.keys(tok).some(k => { const r = px(k); return r.length >= 3 && r[0] === q[0] && r[1] === q[1] && r[2] === q[2] && Math.abs((r[3] === undefined ? 1 : r[3]) - (q[3] === undefined ? 1 : q[3])) <= 0.006 }) };
      got.filter(x => !tok[x.v] && !near(x.v)).forEach(x => stray.push(prof + ' ' + name + ' ' + x.el + ' ' + x.k + ' ' + x.v));
      seen[name] = seen[name] || {}; seen[name][prof] = got.filter(x => x.k !== 'border').map(x => tok[x.v] || x.v).sort().join(',') + '|' + got.map(x => x.v).sort().join(',');
    }
  }
  await R(reset);
  ok(`[reach] every colour the guide's ${PARTS.length} parts paint, in Premium and Playful x light and dark (real clicks on the scope bar), is a resolved theme value`,
    stray.length === 0 && PARTS.every(([n]) => drawn[n] === 4), { stray: stray.slice(0, 8), n: stray.length, drawn });
  const still = [];
  PARTS.forEach(([n]) => { const s = seen[n] || {};
    [['premium/light', 'premium/dark'], ['playful/light', 'playful/dark'], ['premium/light', 'playful/light'], ['premium/dark', 'playful/dark']].forEach(([a, c]) => { if (!s[a] || s[a] === s[c]) still.push(n + ': ' + a + ' = ' + c) }) });
  ok('[follows] each part\'s colours change with the mode (light / dark) and with the look (Premium / Playful): the profile reaches it through the tokens', still.length === 0, still.slice(0, 8));

  // ---------- [glass] C10 ----------
  const glassOf = () => R('(function(){var d=ph.querySelector(".gdock");if(!d)return"null";var cs=getComputedStyle(d);return JSON.stringify({bg:cs.backgroundColor.replace(/\\s+/g,""),blur:cs.backdropFilter||cs.webkitBackdropFilter,tok:getComputedStyle(ph).getPropertyValue("--ts-app-glass").trim()})})()').then(JSON.parse);
  const want = v => R(`themeCss("${v}","colours").replace(/\\s+/g,"")`);
  const paperMini = 'D.guide.look="paper";if(G.on)stopTour();startTour({id:"g2"});ui.dockH="mini";renderGuide();""';
  await bar(p, 'theme', 'playful'); await bar(p, 'mode', 'light'); await R(paperMini); await W(500); const plL = await glassOf();
  await bar(p, 'mode', 'dark'); await R(paperMini); await W(500); const plD = await glassOf();
  ok('[glass] C10: Playful shows its own solid ground on Paper glass\'s Mini (cream #FFF8EC opaque in light since V7d, opaque deep navy #262E6B in dark since V7d2: Balloons dark is opaque), with no blur',
    plL.bg === await want('#FFF8EC') && plD.bg === await want('#262E6B') && [plL.blur, plD.blur].every(b => !b || b === 'none' || /blur\(0px\)/.test(b)), { plL, plD });
  await bar(p, 'theme', 'premium'); await bar(p, 'mode', 'light'); await R(base);
  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL (error) ' + e.message); process.exit(1) });
