// test17a (Playwright + the installed Edge, about 2 min): node tests/test17a.js -> PASS/FAIL per check. Round L-DC3, the card's flow and the guide's
// panel in the card (WP-110..114, 123..126, 131, 132; card/chrome.js, card/chrome-pinned.js, card/mini-player.js, card/controls.js,
// guide/card-strip.js, guide/dock.js).
// [header]  Half: the header is ✕ · Screen | Wall (none picked) · chevron, no grabber; Full: Screen picked; the section bar only at Full and
//           only after the hero scrolled (never at Half).
// [flow]    by real taps: Half Screen → Full; Full chevron → Half; Half chevron → the Mini only; the Mini's ↑ → Half; Half Wall → the tablet
//           and the Mini (the card closed); the Mini's ↑ → Half on the screen, the tablet gone; the Mini's ✕ closes.
// [strip]   guiding at Half: the panel (caption line, ↺, Azu in its ring, bars, ⏸, ↑), no ⌄ hide tab, no other Azu; Azu's tap pauses as ⏸ does;
//           at Full over the section bar; ↑ opens the options trimmed (no handle, no "Azu · stop n of m", no Aa, no Read all, the chevron
//           first in the panel) and the chevron closes them back to the panel.
// MUTATE=1 (or a list of the families): one break per family turns its check red. Redo by hand: the Lab, a card at Half, then Start the guide.
const { chromium, labUrl } = require('./pw');
const FAM = ['header', 'flow', 'strip'];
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
  if (MUT.includes('header')) await R('D.card.ctl.bar.showAt="both";var _cp=cardPinnedPair;cardPinnedPair=function(){return _cp().replace(/ cw-tog__b--on/g,"")};""');
  if (MUT.includes('flow')) await R('var _cw=cardWhere;cardWhere=function(k){if(k==="screen"&&ui.stop==="half")return;_cw(k)};""');
  if (MUT.includes('strip')) await R('gsOn=function(){return false};""');
  if (MUT.length) console.log('MUTATION: ' + MUT.join(', '));
  await R('ui.device="phone_p";if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t17a")}if(G.on)stopTour();closeOverlays();LAB.previewBar=false;P.profile.lang="en";P.profile.text="m";P.profile.motion="reduced";P.guide.mute=true;P.guide.captions=true;P.introSeen=true;D.guidance.on=false;D.card.hints.on=false;D.app.welcome.on=false;D.app.main.miniPlayer="bar";D.guide.stopUndo="ask";D.guide.look="ink";D.guide.panel="dock";D.guide.tourWords="balloon";""');
  const base = 'if(G.on)stopTour();hideStopUi();if(typeof cwOff==="function")cwOff();closeOverlays();if(ui.tap)tapClose(true);LAB.ar.dev="tracking";camTurn(0,0,0);goScreen("main",{stop:"closed"});renderPhone(false);""';
  const open = async () => { await R(base); await R('pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);""'); await W(400) };
  // a real click at the element's centre; where the Lab's own chrome covers that point, the element's own click
  const tap = async sel => { const r = await J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;var b=e.getBoundingClientRect(),x=b.left+b.width/2,y=b.top+b.height/2,h=document.elementFromPoint(x,y);return{x:x,y:y,own:!(h&&(e===h||e.contains(h)))}})()`);
    if (!r) return false; if (r.own) await R(`ph.querySelector(${JSON.stringify(sel)}).click();""`); else await p.mouse.click(r.x, r.y); await W(300); return true };
  const stop = () => J('ui.stop'), cw = () => J('!!ui.cw'), has = sel => J(`!!ph.querySelector(${JSON.stringify(sel)})&&ph.querySelector(${JSON.stringify(sel)}).getClientRects().length>0`);

  // ---------- [header] ----------
  await open();
  const h1 = await J('(function(){var t=ph.querySelector(".scr .ts-topbar--over-media")||ph.querySelector(".scr .ts-topbar");var g=document.getElementById("grab");return{btn:t?t.querySelectorAll("button").length:-1,close:!!(t&&t.querySelector(\'[data-act="cardclose"]\')),min:!!(t&&t.querySelector(\'[data-act="cardmin"]\')),screen:!!(t&&t.querySelector(\'[data-cw="screen"]\')),wall:!!(t&&t.querySelector(\'[data-cw="wall"]\')),picked:t?t.querySelectorAll(".cw-tog__b--on").length:-1,grab:!!g&&g.style.display!=="none",nav:!!document.getElementById("navbar")&&document.getElementById("navbar").style.display!=="none"}})()');
  await R('scr.scrollTop=900;scr.dispatchEvent(new Event("scroll"));""'); await W(300);
  const h2 = await J('{nav:!!document.getElementById("navbar")&&document.getElementById("navbar").style.display!=="none"}');
  await R('goScreen("main",{stop:"full"});renderPhone(false);""'); await W(500);
  await R('if(!document.getElementById("t17pad"))scr.insertAdjacentHTML("beforeend","<div id=t17pad style=height:1200px></div>");""');
  const h3 = await J('(function(){var t=ph.querySelector(".scr .ts-topbar--over-media")||ph.querySelector(".scr .ts-topbar");var on=t&&t.querySelector(".cw-tog__b--on");return{picked:on?on.dataset.cw:null,nav:!!document.getElementById("navbar")&&document.getElementById("navbar").style.display!=="none"}})()');
  await R('scr.scrollTop=900;scr.dispatchEvent(new Event("scroll"));""'); await W(400);
  const h4 = await J('{nav:!!document.getElementById("navbar")&&document.getElementById("navbar").style.display!=="none"}');
  ok('[header] Half: ✕ · Screen | Wall (none picked) · chevron, four buttons, no grabber, no section bar even scrolled; Full: Screen picked, the bar only once scrolled',
    h1.btn === 4 && h1.close && h1.min && h1.screen && h1.wall && h1.picked === 0 && !h1.grab && !h1.nav && !h2.nav && h3.picked === 'screen' && !h3.nav && h4.nav, { h1, h2, h3, h4 });
  tsec('header');

  // ---------- [flow] ----------
  await open();
  await tap('.scr .ts-topbar [data-cw="screen"]'); const f1 = await stop();
  await tap('.scr .ts-topbar [data-act="cardmin"]'); const f2 = await stop();
  await tap('.scr .ts-topbar [data-act="cardmin"]'); const f3 = await stop();
  const f3m = await has('.cmini');
  await tap('.cmini [data-cmini="open"]'); const f4 = await stop();
  await tap('.scr .ts-topbar [data-cw="wall"]'); await W(500); const f5 = { stop: await stop(), cw: await cw(), mini: await has('.cmini--wall'), tablet: await has('.cwall .wpanel') };
  await tap('.cmini [data-cmini="open"]'); await W(300); const f6 = { stop: await stop(), cw: await cw(), mini: await has('.cmini') };
  await tap('.scr .ts-topbar [data-act="cardmin"]'); await tap('.cmini [data-cmini="close"]'); const f7 = { stop: await stop(), mini: await has('.cmini') };
  ok('[flow] Half Screen → Full; Full ↓ → Half; Half ↓ → the Mini only; the Mini ↑ → Half; Wall → the tablet and the Mini (card closed); the Mini ↑ → Half, the tablet gone; the Mini ✕ closes',
    f1 === 'full' && f2 === 'half' && f3 === 'peek' && f3m && f4 === 'half' && f5.stop === 'closed' && f5.cw && f5.mini && f5.tablet && f6.stop === 'half' && !f6.cw && !f6.mini && f7.stop === 'closed' && !f7.mini, { f1, f2, f3, f3m, f4, f5, f6, f7 });
  const f8 = await J('(function(){var m=0;return 1})()');
  tsec('flow');

  // ---------- [strip] ----------
  await open(); await R('startTour();""'); await until('G.on', 3000); await W(900);
  const s1 = await J('(function(){var d=ph.querySelector(".gdock"),vis=function(s){var e=ph.querySelector(s);return!!e&&getComputedStyle(e).visibility!=="hidden"&&e.getClientRects().length>0};return{strip:!!d&&d.classList.contains("gd-strip"),cap:!!(d&&d.querySelector(".gs-cap .tp-now")),b10:!!(d&&d.querySelector(\'[data-g="back10"]\')),ring:!!(d&&d.querySelector(".gd-ring .azstill,.gd-ring img,.gd-ring svg")),bars:!!(d&&d.querySelector(".gd-bars")),pause:!!(d&&d.querySelector(\'[data-g="pause"]\')),up:!!(d&&d.querySelector(\'[data-dock="cycle"]\')),hide:!!(d&&d.querySelector(".gd-hide")),azu:vis(".mascot")||vis(".azfab")||vis(".hsazu"),tele:!!ph.querySelector(".gtele:not(.tl-out)"),x:d?Math.round(d.getBoundingClientRect().width/(ph.getBoundingClientRect().width/ph.offsetWidth)):0,W:ph.offsetWidth}})()');
  await R('G.explicitPause=false;""'); await tap('.gdock .gd-ring'); const s2 = await J('!!G.paused'); await tap('.gdock [data-g="play"]'); const s3 = await J('!!G.paused');
  await R('goScreen("main",{stop:"full"});renderPhone(false);""'); await W(700); await R('if(!document.getElementById("t17pad"))scr.insertAdjacentHTML("beforeend","<div id=t17pad style=height:1200px></div>");scr.scrollTop=900;scr.dispatchEvent(new Event("scroll"));""'); await W(600);
  const s4 = await J('(function(){var d=ph.querySelector(".gdock"),n=document.getElementById("navbar");if(!d||!n||n.style.display==="none")return{d:!!d,n:!!n&&n.style.display!=="none"};return{d:true,n:true,above:d.getBoundingClientRect().bottom<=n.getBoundingClientRect().top+1}})()');
  await R('goScreen("main",{stop:"half"});renderPhone(false);""'); await W(600);
  await tap('.gdock [data-dock="cycle"]'); await W(700);
  const s5 = await J('(function(){var d=ph.querySelector(".gdock");return{open:!!d&&d.dataset.h!=="mini",handle:!!d&&!!d.querySelector(".gd-handle"),eye:!!d&&!!d.querySelector(".gd-eye"),aa:!!d&&!!d.querySelector(".gd-aa"),all:!!d&&!!d.querySelector(".gd-all"),head:!!d&&!!d.querySelector(".gd-head"),first:!!d&&d.firstElementChild&&d.firstElementChild.className.indexOf("gd-small")>=0,speed:!!d&&!!d.querySelector(".gd-speed"),seek:!!d&&!!d.querySelector(".gd-seek"),ask:!!d&&!!d.querySelector("#gq")}})()');
  await tap('.gdock .gd-small'); await W(600); const s6 = await J('(function(){var d=ph.querySelector(".gdock");return{strip:!!d&&d.classList.contains("gd-strip")}})()');
  ok('[strip] guiding at Half: the panel (caption, ↺, Azu ring, bars, ⏸, ↑) full width, no hide tab, no other Azu, no teleprompter strip; Azu\'s tap pauses and ⏸ resumes',
    s1.strip && s1.cap && s1.b10 && s1.ring && s1.bars && s1.pause && s1.up && !s1.hide && !s1.azu && !s1.tele && s1.x > s1.W - 40 && s2 === true && s3 === false, { s1, s2, s3 });
  ok('[strip] at Full the panel stands above the section bar', s4.d && s4.n && s4.above === true, s4);
  ok('[strip] ↑ opens the options trimmed (no handle, no "Azu · stop n of m", no Aa, no Read all; the chevron first; speed, seek and Ask stay); the chevron returns to the panel',
    s5.open && !s5.handle && !s5.eye && !s5.aa && !s5.all && !s5.head && s5.first && s5.speed && s5.seek && s5.ask && s6.strip, { s5, s6 });
  tsec('strip');
  await R(base);
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? 'FAIL ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})();
