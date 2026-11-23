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
// [glass] (call 15 C10) Glass Solid sets the blur to 0 and leaves the colour to the look: Paper glass's Mini under Playful (which picks
//   Solid) shows Playful's own glass (cream in light, navy in dark) with no blur; under Premium with App › Depth and motion › Glass =
//   Solid (a real click, one Undo step) the blur is 0 and the colour is Premium's, the same as with Blurred camera (blur 28 / 24 px).
//   (the reset puts each style's own glass in its cells: Playful's Solid is its Playful cells since P3.5b3a, call 33 h)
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
      'themeOption("glass","solid").modes[0].tokens.colours=[{name:"--ts-app-glass",value:"#FBFAF7@0.84"}];themeOption("glass","solid").modes[1].tokens.colours=[{name:"--ts-app-glass",value:"#1A1B1E@0.98"}];applyTokens();""');
    console.log('MUTATION: Ink glass paints #1C1A21 of its own; Glass Solid lays its old tint over the look\'s glass');
  }
  const base = 'ui.device="phone_p";DEVICES.phone_p.h=844;if(G.on)stopTour();if(G.gd.pages)gdPagesEnd("test",false);gdBeatClose();gdStop("test");if(G.ga.on)gaEnd("test");G.te.open=false;closeOverlays();' +
    'D.card.hints.on=false;LAB.previewBar=true;LAB.rowDemo=false;P.profile.lang="en";P.guide.mute=true;P.introSeen=true;P.profile.motion="reduced";D.app.theme.glass=scopeFull("D.app.theme.glass",function(c){return themeStyleOwn(c.style,"glass")});D.app.theme.accent=scopeFull("D.app.theme.accent","heritage");applyTokens();' +
    'D.guide.voice.set="device";D.guide.panel="dock";D.guide.dockStart="mini";D.guide.mascot=true;D.app.components.panel.light="aurora";D.guidance.on=true;D.guidance.kinds.forEach(function(k){k.on=false});G.gd.manual=true;' +
    'pointOpen("painting");goScreen("main",{stop:"full",reset:true});ui.tab="app";ui.level=1;ui.op={"ap:depth":true};renderAll(false);""';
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
    await bar(p, 'style', look); await bar(p, 'mode', mode); await W(300);
    const tok = await tokenColours(), prof = look + '/' + mode;
    for (const [name, open, sel] of PARTS) {
      await R(reset); if (typeof open === 'function') await open(); else await R(open); await W(600);
      const got = await paints(sel); if (!got) { stray.push(prof + ' ' + name + ': not drawn'); continue }
      drawn[name] = (drawn[name] || 0) + 1;
      got.filter(x => !tok[x.v]).forEach(x => stray.push(prof + ' ' + name + ' ' + x.el + ' ' + x.k + ' ' + x.v));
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
  await bar(p, 'style', 'playful'); await bar(p, 'mode', 'light'); await R(paperMini); await W(500); const plL = await glassOf();
  await bar(p, 'mode', 'dark'); await R(paperMini); await W(500); const plD = await glassOf();
  ok('[glass] C10: Playful (it picks Glass Solid) shows its own glass on Paper glass\'s Mini (cream #FFF8EC at 96 % in light, navy #182050 at 97 % in dark), with no blur',
    plL.bg === await want('#FFF8EC@0.96') && plD.bg === await want('#182050@0.97') && /blur\(0px\)/.test(plL.blur) && /blur\(0px\)/.test(plD.blur), { plL, plD });
  await bar(p, 'style', 'premium'); await bar(p, 'mode', 'light'); await R('ui.tab="app";ui.op={"ap:depth":true};renderEditor();""'); await R(paperMini); await W(500);
  const blurL = await glassOf(); const s0 = await R('undoPast.length');
  await tap('#ed [data-set="@D.app.theme.glass"][data-v="solid"]'); await R(paperMini); await W(500); const solidL = await glassOf(); const s1 = await R('undoPast.length');
  // each mode is its own cell (call 33): Dark gets its Solid by its own click with the bar on Dark; off the defaults the Editor is view
  // only (P3.5b2a), so Dark is made the visitor's default first (App › 1.1 › The visitor's defaults › Mode, a real click)
  await R('ui.tab="app";ui.op={"ap:look":true};renderEditor();""'); await tap('#ed [data-set="@D.app.theme.mode"][data-v="dark"]');   // the mode a visitor starts on: 1.2 Theme and mode (call 75 d)
  await R('ui.tab="app";ui.op={"ap:depth":true};renderEditor();""'); await tap('#ed [data-set="@D.app.theme.glass"][data-v="solid"]'); await R(paperMini); await W(500); const solidD = await glassOf();
  ok('[glass] C10: under Premium, App › Depth and motion › Glass = Solid (a real click in light and one in dark, one Undo step each) sets the blur to 0 and keeps Premium\'s glass colour (the same as Blurred camera\'s, which blurs 28 px)',
    (await R('pv("D.app.theme.glass")')) === 'solid' && s1 === s0 + 1 && /blur\(28px\)/.test(blurL.blur) && solidL.bg === blurL.bg && solidL.bg === await want('#FBFAF7@0.78') && /blur\(0px\)/.test(solidL.blur) &&
    solidD.bg === await want('#1A1B1E@0.92') && /blur\(0px\)/.test(solidD.blur), { blurL, solidL, solidD, steps: [s0, s1] });
  await R('undo();undo();undo();""'); await R(base);
  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL (error) ' + e.message); process.exit(1) });
