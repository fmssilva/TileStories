// v8g checks with real input (Playwright + the installed Edge): node test8g.js  ->  PASS/FAIL per check
const { chromium, labUrl } = require('./pw');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 20000 }); await p.evaluate(() => window.LAB.run('setWall("ribeira");""')); await p.waitForTimeout(400);
  const R = src => p.evaluate(s => LAB.run(s), src);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const click = async sel => { const bx = await p.locator(sel).first().boundingBox(); await p.mouse.click(bx.x + bx.width / 2, bx.y + bx.height / 2); await p.waitForTimeout(500); };
  const view = () => R('ui.view');

  // 1. the demo: tile -> Demo Components -> demo card; X and Back return
  await R('ui.view="main";ui.stop="full";LAB.test.on=true;LAB.previewBar=false;renderAll(false)'); await p.waitForTimeout(600);
  const tile = await R('var t=scr.querySelector(".testtile");t?[t.dataset.go,t.querySelector("strong").textContent]:null');
  ok('the card\'s tile says Demo Components and opens that page', tile && tile[0] === 'demo' && tile[1] === 'Demo Components', tile);
  await R('var t=scr.querySelector(".testtile");scr.scrollTop+=t.getBoundingClientRect().top-scr.getBoundingClientRect().top-200'); await p.waitForTimeout(300);
  await click('.scr .testtile');
  ok('tap the tile -> Demo Components', await view() === 'demo');
  const btn = await R('var t=scr.querySelector(".demoopen");t?[t.dataset.go,t.querySelector("strong").textContent,t.getBoundingClientRect().top-scr.getBoundingClientRect().top<160]:null');
  ok('its first thing is the Demo card button', btn && btn[0] === 'democard' && btn[1] === 'Demo card' && btn[2], btn);
  await click('.scr .demoopen');
  ok('tap it -> the full demo card, with no tile of its own', await view() === 'democard' && await R('!scr.querySelector(".testtile")'));
  await click('.scr [data-act="cardclose"]');
  ok('demo card X -> back to Demo Components', await view() === 'demo');
  await click('.scr .ts-topbar [data-go]');
  ok('Demo Components Back -> the card, at its stop', await view() === 'main' && await R('ui.stop') === 'full');
  await R('LAB.test.on=false;renderPhone(true)');
  ok('Tile on every card Off -> no tile', await R('!scr.querySelector(".testtile")'));
  await R('LAB.test.on=true;renderAll(true)');
  const edrows = await R('var f=ed.querySelector(\'[data-fo="s0card"] > .inner\');[!!ed.querySelector(\'[data-fo="s0tile"]\'),Array.prototype.map.call(f.querySelectorAll(":scope > .row > label"),function(l){return l.firstChild.textContent.trim()}).join("|"),(TXO.s0card||[]).indexOf("test_tile_title")>=0]');
  ok('Editor: one Demo card component (no tile foldout, no On marker), the tile\'s words owned by it', !edrows[0] && /^Tile on every card\|Demo Components\|Demo card/.test(edrows[1]) && !/On marker/.test(edrows[1]) && edrows[2], edrows);

  // 2. hints: each at its moment, one at a time, Off and Reduce Motion respected. Round 4: they are the cues of Guide › Guidance › App ›
  // The card, shown by the scheduler (their memory is the guidance's; Card Controls > Hints is a view that links there). The ✦'s 25 s idle
  // tip on the card now takes turns with them: it is kept off here, so each cue's own moment is checked alone.
  await R('D.guidance.items.gbhint.on=false');
  const hview = await R('var f=ed.querySelector(\'[data-fo="s5hints"]\');f?[].map.call(f.querySelectorAll(\'[data-goto^="gd:i:"]\'),function(b){return b.textContent.trim()+"|"+b.dataset.goto}):null');
  ok('Editor: the Hints component is a view: each hint reads Edited in Azu speaks up (round 14) and links to its cue', hview && hview.length === 6 && hview.every(v => /^Edited in The mascot speaks up ›\|gd:i:/.test(v)), hview);
  // a cue tried: its memory forgotten, the phone where it shows (the Locate label counted as seen, so it does not take its turn)
  const cue = id => R(`gdStop("test");var v=P.gdVisitor.visit.items,e=P.gdVisitor.ever.items;delete v["${id}"];delete e["${id}"];gdVM("label").shown=1;cuePlace("${id}")`);
  await cue('navbar'); await p.waitForTimeout(1600);
  const tip = await R('var t=ph.querySelector(".hinttip"),nb=document.getElementById("navbar");t?[t.textContent,Math.round(nb.getBoundingClientRect().top-t.getBoundingClientRect().bottom)]:null');
  ok('Navigation Bar: the tip "Jump to any part" sits over the bar', tip && tip[0] === 'Jump to any part' && tip[1] > 4, tip);
  await p.waitForTimeout(3200);
  ok('...and goes after about 3 s', await R('!ph.querySelector(".hinttip")'));
  await R('scr.scrollTop=0'); await p.waitForTimeout(500); await R('scr.scrollTop=scr.querySelector(".hero").offsetHeight+80'); await p.waitForTimeout(2600);
  ok('Once a visit: not again when the bar comes back', await R('!ph.querySelector(".hinttip")'));
  await R('D.guidance.items.navbar.on=false'); await cue('navbar'); await p.waitForTimeout(2600);
  ok('Off: no tip', await R('!ph.querySelector(".hinttip")')); await R('D.guidance.items.navbar.on=true;gdVM("navbar").shown=1');
  await cue('strip'); await p.waitForTimeout(1800);
  ok('Swipe strips: the first strip in view slides once', await R('gdVisitOf(P.gdVisitor,"strip").shown===1'));
  await cue('ba'); const x0 = await R('var e=scr.querySelector("[data-compare]");e?e.style.getPropertyValue("--x"):"none"');
  await R('window.__x=[];var t0=performance.now();(function f(){var e=scr.querySelector("[data-compare]");if(e)window.__x.push(parseFloat(e.style.getPropertyValue("--x")));if(performance.now()-t0<3600)requestAnimationFrame(f)})()'); await p.waitForTimeout(3700);
  const xs = await p.evaluate(() => window.__x); const span = Math.max(...xs) - Math.min(...xs);
  ok('Before / After: the slider sweeps about 12% each way and returns', x0 !== 'none' && span > 20 && Math.abs(xs[xs.length - 1] - parseFloat(x0)) < 0.5, { x0, span: Math.round(span), end: xs[xs.length - 1] });
  await cue('term'); await p.waitForTimeout(1900);
  ok('Underlined words: the first one glows once', await R('gdVisitOf(P.gdVisitor,"term").shown===1'));
  await R('P.profile.motion="reduced"'); await cue('strip'); await p.waitForTimeout(2000);
  ok('Reduce Motion: the strip hint is skipped', await R('gdVisitOf(P.gdVisitor,"strip").shown===0&&/skipped under Reduce Motion/.test(gdWhyNot(gdItems(),P.gdVisitor,gdContext(),gdNow(),"strip"))')); await R('P.profile.motion="phone"');
  // one at a time: the Locate label is showing -> the bar's tip waits until it folds
  await R('gdStop("test");var v=P.gdVisitor.visit.items;delete v.label;delete v.navbar;gdVM("nudge").shown=1;ui.locFolded=false;ui.locShown=0;ui.view="main";ui.stop="closed";renderPhone(false)'); await p.waitForTimeout(300);
  await R('ph.querySelector("[data-marker]").click()'); await p.waitForTimeout(800); await R('scr.scrollTop=scr.querySelector(".hero").offsetHeight'); await p.waitForTimeout(2000);
  const LS = 'var lb=locLabel(),ls=!!lb&&!lb.classList.contains("ts-locate__label--fold")&&lb.style.visibility!=="hidden";';
  const w1 = await R(LS + '[ls,!!ph.querySelector(".hinttip"),getComputedStyle(document.getElementById("navbar")).display!=="none"]');
  await p.waitForTimeout(4500);
  const w2 = await R(LS + '[ls,gdVisitOf(P.gdVisitor,"navbar").shown===1]');
  ok('one at a time: the bar\'s tip waits while the label shows, then comes', w1[0] && !w1[1] && w1[2] && !w2[0] && w2[1], { during: w1, after: w2 });

  // 3. How to use the card: from the settings panel only; the Guide's tour on the card's own controls
  await R('ui.view="main";ui.stop="half";setOverlay("settings",true);renderPhone(false)'); await p.waitForTimeout(400);
  ok('the settings panel ends with How to use the card', await R('var b=ph.querySelector(".vset .vhow");b?b.textContent.indexOf("How to use the card")===0:false'));
  // round 7: Settings has the guide's group (voice, speed, captions), so the panel scrolls to its last button
  await R('ph.querySelector(".vset .vhow").scrollIntoView({block:"nearest"})'); await click('.vset .vhow'); await p.waitForTimeout(400);
  const t1 = await R('[G.on,D.tour.guideSteps[G.i].id,!!ph.querySelector("#grab.gfocus"),ui.stop,!ph.querySelector(".vset")]');
  ok('it starts the tour at the grabber (marked), full, settings closed', t1[0] && t1[1] === 'how0' && t1[2] && t1[3] === 'full' && t1[4], t1);
  await R('next()'); await p.waitForTimeout(400);
  ok('step 2 marks the Screen and wall toggle (round V1b: the settings mark went)', await R('!!ph.querySelector(".cw-tog.gfocus")&&!ph.querySelector("#grab.gfocus")'));
  await R('stopTour()'); await p.waitForTimeout(200);
  ok('stopping restores the card\'s own guide steps', await R('!G.on&&D.tour.guideSteps[0].id==="g0"'));
  await R('gdGroupById("howto").inSettings=false;setOverlay("settings",true);renderPhone(true)');
  ok('How to use Hidden -> no button', await R('!ph.querySelector(".vhow")')); await R('gdGroupById("howto").inSettings=true;setOverlay("settings",false);renderPhone(true)');

  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close();
})();
