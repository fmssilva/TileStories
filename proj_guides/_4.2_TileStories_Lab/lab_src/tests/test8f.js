// v8f checks with real input (Playwright + the installed Edge): node test8f.js  ->  prints PASS/FAIL per check
const { chromium, labUrl } = require('./pw');
const { bar, barSel } = require('./bar');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 20000 }); await p.evaluate(() => window.LAB.run('setWall("ribeira");""')); await p.waitForTimeout(400);
  const R = src => p.evaluate(s => LAB.run(s), src);
  await R('D.app.components.sheet.grabber="on";renderPhone(false);""');   // round L-DC3: the grabber is Off by default (WP-112); this test is of its gestures
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const open = async (stop, y) => { await R(`ui.view="main";ui.stop="${stop}";setOverlay("settings",false);renderAll(false)`); await p.waitForTimeout(700); if (y) { await R(`scr.scrollTop=${y}`); await p.waitForTimeout(300); } };
  const stop = () => R('ui.stop'), view = () => R('ui.view');
  const box = async sel => p.locator(sel).first().boundingBox();

  // 0. the first card opened at Half nudges once; the next one does not; never with Reduce Motion
  const nudge = async () => {
    await R('ui.view="main";ui.stop="closed";D.card.cardCfg.openAt="half";renderPhone(false)'); await p.waitForTimeout(500);
    await R('window.__n=0;var t0=performance.now();(function f(){var tr=(getComputedStyle(scr).translate||"").split(" ");window.__n=Math.min(window.__n,parseFloat(tr[1])||0);if(performance.now()-t0<1500)requestAnimationFrame(f)})();ph.querySelector("[data-marker]").click()');
    await p.waitForTimeout(1600); return p.evaluate(() => window.__n);
  };
  const n1 = await nudge(), n2 = await nudge();
  await R('ui.nudged=false;P.profile.motion="reduced"'); const n3 = await nudge(); await R('P.profile.motion="phone"');
  ok('first open at Half nudges 8 px once; the second and Reduce Motion do not', n1 <= -7 && n2 === 0 && n3 === 0, { first: n1, second: n2, reduced: n3 });

  // 0b. the grabber keeps no focus ring after a tap
  await R('ui.view="main";ui.stop="half";renderPhone(false)'); await p.waitForTimeout(500);
  let g0 = await box('#grab'); await p.mouse.click(g0.x + 48, g0.y + 16); await p.waitForTimeout(400);
  ok('a tap leaves no focus ring on the grabber', await R('document.activeElement!==document.getElementById("grab")'));

  // 0c. the Locate Button rests at the foot; the Navigation Bar lifts it
  const pin = () => R('var lp=ph.querySelector(".ts-locate"),nb=document.getElementById("navbar"),pr=ph.getBoundingClientRect(),k=pr.height/ph.offsetHeight;[Math.round((pr.bottom-lp.getBoundingClientRect().bottom)/k),getComputedStyle(nb).display!=="none",Math.round(lp.getBoundingClientRect().bottom-nb.getBoundingClientRect().top)]');
  await R('ui.view="main";ui.stop="half";D.card.ctl.sticky="off";renderPhone(false);scr.scrollTop=0'); await p.waitForTimeout(500);
  const pa = await pin();
  ok('no bar shown: the pin sits at the foot (22 px)', !pa[1] && pa[0] >= 18 && pa[0] <= 26, pa);
  await R('ui.stop="full";renderPhone(true);scr.scrollTop=1000'); await p.waitForTimeout(700);
  const pb = await pin();
  ok('the bar comes: the pin rides above it (12 px gap)', pb[1] && pb[2] <= -10 && pb[2] >= -14, pb);
  await R('scr.scrollTop=0'); await p.waitForTimeout(700);
  const pc = await pin();
  ok('the bar goes: the pin settles back to the foot', !pc[1] && pc[0] >= 18 && pc[0] <= 26, pc);

  // 0d. the label: Once a visit = 4 s or a scroll, then folded for the visit; Every card = until a scroll, again on each card
  const folded = () => R('var l=ph.querySelector(".ts-locate__label");l?l.classList.contains("ts-locate__label--fold"):"none"');
  const openFromWall = async () => { await R('ui.view="main";ui.stop="closed";renderPhone(false)'); await p.waitForTimeout(300); await R('ph.querySelector("[data-marker]").click()'); await p.waitForTimeout(500); };
  const seen = () => R('var l=ph.querySelector(".ts-locate__label");l&&l.style.visibility!=="hidden"&&!l.classList.contains("ts-locate__label--fold")');
  const inkHit = () => R('var a=ph.querySelector(".ts-locate__label").getBoundingClientRect();Array.prototype.some.call(scr.querySelectorAll(".hero .w small,.hero .w h2,.hero .w p,.hero .w button"),function(el){var c;if(el.tagName==="BUTTON")c=el.getBoundingClientRect();else{var rg=document.createRange();rg.selectNodeContents(el);c=rg.getBoundingClientRect()}return c.width&&!(a.right<c.left||a.left>c.right||a.bottom<c.top||a.top>c.bottom)})');
  await R('D.card.ctl.locate.label="visit";ui.locSeen=false;ui.locFolded=false;ui.locShown=0');
  // round 19 (the developer: "keep it as it is"): the hero's words rose one row, so at Half the label has room and shows at once
  await openFromWall(); await p.waitForTimeout(600);
  const v0 = [await seen(), await inkHit()];
  ok('Once a visit: at Half the label shows beside the hero words (round 19: they rose one row), over no word', v0[0] === true && v0[1] === false, v0);
  await R('scr.scrollTop=260'); await p.waitForTimeout(400);
  const v1 = [await seen(), await inkHit()];
  ok('a scroll keeps it shown, over no word (a scroll never folds it)', v1[0] === true && v1[1] === false, v1);
  await p.waitForTimeout(4300); const v2 = await folded(); await openFromWall(); const v3 = await folded();
  ok('Once a visit: folded after 4 s seen, still folded on the next card', v2 === true && v3 === true, [v2, v3]);
  await R('D.card.ctl.locate.label="open";ui.locSeen=false;ui.locFolded=false;ui.locShown=0'); await openFromWall(); await R('scr.scrollTop=260'); await p.waitForTimeout(4600);
  const e1 = await folded(); await openFromWall(); const e2 = await folded(); const e3 = await R('ui.locShown');
  ok('Every card: folded after 4 s seen, open again (time reset) on the next card', e1 === true && e2 === false && e3 === 0, [e1, e2, e3]);
  await openFromWall(); await R('scr.scrollTop=260'); await p.waitForTimeout(300);
  const pl = await box('.ts-locate__pin'); await p.mouse.click(pl.x + pl.width / 2, pl.y + pl.height / 2); await p.waitForTimeout(300);
  ok('a tap on the pin counts as read', await R('ui.locFolded') === true);
  await R('D.card.ctl.locate.label="visit";D.card.ctl.sticky="auto"');

  // 1. close and settings stay at the sheet's top while the content scrolls
  for (const st of ['half', 'full']) {
    await open(st, 0);
    const a = await R('[scr.querySelector(":scope > .ts-topbar--over-media .ts-ibtn").getBoundingClientRect().top-scr.getBoundingClientRect().top]');
    await R('scr.scrollTop=200'); await p.waitForTimeout(300);
    const c = await R('[scr.querySelector(":scope > .ts-topbar--over-media .ts-ibtn").getBoundingClientRect().top-scr.getBoundingClientRect().top, getComputedStyle(scr.querySelector(":scope > .ts-topbar--over-media")).visibility, scr.scrollTop]');
    ok(`close/settings pinned at ${st} (scrolled 200, under the top band's start)`, Math.abs(a[0] - c[0]) < 1 && c[1] === 'visible' && c[2] === 200, { before: a[0], after: c[0], vis: c[1], scrollTop: c[2] });
  }
  await R('scr.scrollTop=900'); await p.waitForTimeout(300);
  ok('top band shows: the pinned pair hides (no double)', await R('[document.getElementById("topband").style.display!=="none", getComputedStyle(scr.querySelector(":scope > .ts-topbar--over-media")).visibility].join()') === 'true,hidden');

  // 2. the hero keeps one action
  await open('full', 0);
  ok('hero has the guide button and no Listen pill', await R('!!scr.querySelector(".hero .gstart")&&!scr.querySelector(".hlisten")'));
  ok('Header options no longer offer Listen', await R('KOPT.header.every(function(o){return o[0]!=="listen"})&&!("listen" in D.card.blockDefs.header.o)'));

  // 3. the grabber: tap = one stop; short drag = one stop its way; keyboard
  await open('half', 0);
  let g = await box('#grab'); await p.mouse.click(g.x + g.width / 2, g.y + g.height / 2); await p.waitForTimeout(500);
  ok('tap grabber: half -> full', await stop() === 'full');
  ok('grabber names itself Collapse at full', await R('document.getElementById("grab").getAttribute("aria-label")') === 'Collapse card');
  g = await box('#grab'); await p.mouse.click(g.x + g.width / 2, g.y + g.height / 2); await p.waitForTimeout(500);
  ok('tap grabber: full -> half', await stop() === 'half');
  g = await box('#grab'); await p.mouse.move(g.x + 48, g.y + 16); await p.mouse.down(); await p.mouse.move(g.x + 48, g.y - 10, { steps: 4 }); await p.mouse.move(g.x + 48, g.y - 44, { steps: 4 }); await p.mouse.up(); await p.waitForTimeout(500);
  ok('short drag up (60px): half -> full', await stop() === 'full');
  g = await box('#grab'); await p.mouse.move(g.x + 48, g.y + 16); await p.mouse.down(); await p.mouse.move(g.x + 48, g.y + 76, { steps: 6 }); await p.mouse.up(); await p.waitForTimeout(500);
  ok('short drag down (60px): full -> half', await stop() === 'half');
  g = await box('#grab'); await p.mouse.move(g.x + 48, g.y + 16); await p.mouse.down(); await p.mouse.move(g.x + 48, g.y + 36, { steps: 3 }); await p.mouse.up(); await p.waitForTimeout(500);
  ok('tiny drag (20px) stays at half', await stop() === 'half');
  await p.focus('#grab'); await p.keyboard.press('Enter'); await p.waitForTimeout(400);
  ok('Enter on the grabber: half -> full', await stop() === 'full');
  await open('half', 0);
  const h = await box('.scr .hero'); await p.mouse.click(h.x + h.width * 0.75, h.y + 60); await p.waitForTimeout(500);
  ok('tap the half card picture: half -> full', await stop() === 'full');
  await open('peek', 0);
  const pr = await box('.cmini [data-cmini="open"].cmini__line'); await p.mouse.click(pr.x + pr.width / 2, pr.y + pr.height / 2); await p.waitForTimeout(500);
  ok('tap the Mini\'s line (the card at Peek is the Mini, V1b): peek -> half', await stop() === 'half');
  await open('full', 0);
  const hf = await box('.scr .hero'); await p.mouse.click(hf.x + hf.width * 0.75, hf.y + 120); await p.waitForTimeout(400);
  ok('a tap on the full card picture does nothing', await stop() === 'full');

  // 4. the demo card closes back to where it came from; its settings open
  await open('full', 0);
  await R('ui.view="democard";renderPhone(false)'); await p.waitForTimeout(600);
  let x = await box('.scr [data-act="cardclose"]'); await p.mouse.click(x.x + 17, x.y + 17); await p.waitForTimeout(500);
  ok('demo card X -> back to the card at full', (await view()) === 'main' && (await stop()) === 'full');
  await open('closed', 0);
  await R('ui.view="democard";renderPhone(false)'); await p.waitForTimeout(600);
  x = await box('.scr [data-act="cardmin"]'); await p.mouse.click(x.x + 17, x.y + 17); await p.waitForTimeout(400);
  ok('demo card ⌄ (round V1b: the card has no Settings; it took the place of the gear) -> back to the wall, as X', (await view()) === 'main' && (await stop()) === 'closed');
  await R('ui.view="democard";renderPhone(false)'); await p.waitForTimeout(600);
  x = await box('.scr [data-act="cardclose"]'); await p.mouse.click(x.x + 17, x.y + 17); await p.waitForTimeout(500);
  ok('demo card X (opened from the wall) -> the wall', (await view()) === 'main' && (await stop()) === 'closed');
  await open('full', 900);
  const tx = await box('#topband [data-act="cardclose"]'); await p.mouse.click(tx.x + 10, tx.y + 10); await p.waitForTimeout(400);
  ok('top band X closes the card', await stop() === 'closed');

  // 5. a change redraws in place: scroll, hero and what is shown stay
  for (const [name, k, v] of [['light/dark', 'mode', 'dark'], ['language', 'lang', 'pt'], ['motion', 'motion', 'reduced']]) {
    await open('full', 700);
    const s0 = await R('[scr.scrollTop,scr.querySelector(".hero").offsetHeight,scr.querySelectorAll(".mv.in").length,themeMode(),langNow().lang,reduceMotion()]');
    await R('window.__s=[];var t0=performance.now();(function f(){window.__s.push([scr.scrollTop,scr.querySelector(".hero").offsetHeight]);if(performance.now()-t0<900)requestAnimationFrame(f)})()');
    await bar(p, k, v, 1000);
    const s = await p.evaluate(() => window.__s), s1 = await R('[scr.scrollTop,scr.querySelector(".hero").offsetHeight,scr.querySelectorAll(".mv.in").length,themeMode(),langNow().lang,reduceMotion()]');
    const moved = s.filter(r => r[0] !== s0[0] || r[1] !== s0[1]).length;
    ok(`${name}: the setting changed and nothing moved`, s0.slice(3).join() !== s1.slice(3).join() && moved === 0 && s1[2] >= s0[2], { before: s0, after: s1, framesMoved: moved });
  }
  await open('full', 0);
  const darkMs = await R('var a=performance.now();document.querySelector(\'' + barSel('mode', 'light') + '\').click();Math.round(performance.now()-a)');
  ok('light/dark repaints without rebuilding the editor (< 150 ms)', darkMs < 150, { ms: darkMs });
  ok('editor previews follow dark (the one mode class on every marked root)', await R('(themeMode()==="dark")===ed.querySelector(".cv").classList.contains("ts-mode-dark")'));

  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close();
})();
