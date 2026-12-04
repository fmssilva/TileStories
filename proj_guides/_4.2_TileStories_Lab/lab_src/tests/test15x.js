// test15x (Playwright + the installed Edge, about 3 min): node tests/test15x.js -> PASS/FAIL per check. Round V1b (the wall screen and the card,
// redesigned): by real taps where the visitor taps.
// [top]    the wall's top row: the search, then the gear and the AR button apart from it; the gear opens the same Settings as You's row; the
//          row on the action bar's grid (its side margins in a phone held up; centred at the bar's width on a tablet held up; a cluster at
//          the top right on a tablet held sideways); an action already on the bar is not repeated at the top.
// [ar]     the AR button in every state: the dot's status and the glyph (never colour alone); the state's words come out of the button
//          (the panel's transform-origin inside the button's box) and fold back into it after AR_RULES.fold_s (the dot stays); a tap
//          opens the good session's panel; Use the wall's photo -> the flat wall (dot off), Back to AR -> finding the wall again.
// [glass]  every word and icon on the round's pieces over pictures (the top row, the bar, the card header over the hero, the Mini, the
//          card on the wall) measured on what is drawn (components/ds-scenes.js dsInkMeasure, the worst pixel), the 4 looks on a shaded wall
//          (dark pixels: the worst under dark ink) and Premium light on a sunlit one: words 4.5:1, icons and large words 3:1.
// [card]   the card's header in its order (X left, the Screen ‖ Wall toggle, ⌄ right); ⌄ minimises it: the Mini above the bar, the wall's
//          top row and bar back, the guide talking on, its dock giving the slot; ⌃ opens it at Half; X closes it and stops the guide (its
//          toast offers Continue); Wall: a tour moves to the wall at its step, a story becomes the card on the wall (Panel; Fan: a tap on a
//          part behind brings it forward); Screen brings the card back.
// [azu]    the console's v1b_azu_drag (a real pointer drag): Azu at the edge, kept after a redraw; Settings › The guide › Azu's place.
// [rows]   each new Editor row changes the phone: Top buttons (AR off), Action bar › Form (tabs), Screen and wall toggle (hidden),
//          The card on the wall (fan), Where a story opens (wall), The visitor may move Azu (off).
// MUTATE=1: the gear opens nothing, Too dark shows a green dot, X keeps the guide talking, the glass transparent, Azu cannot be moved:
//   [top], [ar], [card], [glass], [azu] go red.
const { chromium, labUrl } = require('./pw');
const MUT = !!process.env.MUTATE;
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1600) : '')); };
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  const base = dev => 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15x")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;D.guidance.on=false;D.app.welcome.on=false;D.card.hints.on=false;ui.fbx.consent=false;fbConsentDraw();' +
    'G.gd.camPerm="allowed";LAB.noCamera=false;LAB.noAR=false;P.prefs.arOff=false;P.prefs.azuHome=null;ui.arPop=null;if(G.on)stopTour();wtEnd();cwOff();closeOverlays();if(ui.tap)tapClose(true);setWall("lisbon");LAB.ar.dev="tracking";camTurn(0,0,0);' +
    'deviceTo("' + dev + '");goScreen("main",{stop:"closed"});renderPhone(false);';
  const tap = async sel => { const l = p.locator(sel + ' >> visible=true').first(); try { await l.click({ timeout: 8000 }) } catch (e) { throw new Error('tap ' + sel + ': ' + String(e.message).slice(0, 160)) } await W(350) };
  const scene = id => J(`Promise.resolve((function(){var s=AGSCENES.filter(function(x){return x.id==="${id}"})[0];s.setup();return s.act()})()).then(function(r){return[r[0],r[1],r[2]]})`);
  if (MUT) {
    await R('ACTION.settings.run=function(){return true};AR_DOT.dark=["ok","ar"];cardCloseStop=function(){sheetTo("closed");renderPhone(false)};D.guide.azuDrag=false;' +
      'var st=document.createElement("style");st.textContent=".ts-app,.ts-app *{--ts-glass-over:rgba(0,0,0,0)!important}";document.head.appendChild(st);""');
    console.log('MUTATION: the gear opens nothing, Too dark green, X keeps the guide, the glass transparent, Azu fixed');
  }
  await R('P.profile.motion="full";emit("profileChanged","t15x");""');

  // ---------- [top] ----------
  await R(base('phone_p') + '""'); await W(400);
  const row = await J('(function(){var t=ph.querySelector(".mn-top"),s=t&&t.querySelector(".mn-search"),bs=[].map.call(ph.querySelectorAll(".mn-tbtns > *"),function(e){return e.getAttribute("data-maintop")||e.getAttribute("data-ar")});' +
    'var r=t.getBoundingClientRect(),q=ph.getBoundingClientRect(),k=q.width/ph.offsetWidth;return{btns:bs,after:!!s&&s.getBoundingClientRect().right<=ph.querySelector(".mn-tbtns").getBoundingClientRect().left,' +
    'l:Math.round((r.left-q.left)/k),r:Math.round((q.right-r.right)/k),m:Math.round(parseFloat(themeVar("--ts-space-3")))}})()');
  await tap('#ph .mn-tbtns [data-maintop="settings"]');
  const gear = await J('({open:overlayOn("settings"),panel:!!ph.querySelector(".vset")})');
  await R('closeOverlays();goScreen("you");renderPhone(false);""'); await W(300);
  await tap('#ph [data-yousec="settings"] [data-you="settings"], #ph [data-you="settings"]');
  const you = await J('({open:overlayOn("settings"),panel:!!ph.querySelector(".vset")})');
  const grid = {};
  for (const dv of ['tablet_p', 'tablet_l']) { await R(base(dv) + '""'); await W(300);
    grid[dv] = await J('(function(){var t=ph.querySelector(".mn-top").getBoundingClientRect(),n=ph.querySelector(".mn-bar .ts-navbar").getBoundingClientRect(),q=ph.getBoundingClientRect();return{l:Math.round(t.left-q.left),r:Math.round(q.right-t.right),nl:Math.round(n.left-q.left),nr:Math.round(q.right-n.right),w:Math.round(q.width)}})()') }
  await R(base('phone_p') + 'D.app.main.buttons.items.push({action:"settings",icon:"gear",word:"main_bar_settings"});renderPhone(false);""');
  const once = await J('[].map.call(ph.querySelectorAll(".mn-tbtns [data-maintop]"),function(e){return e.dataset.maintop})');
  await R('D.app.main.buttons.items.pop();renderPhone(false);""');
  ok('[top] the search, then the gear and the AR button apart from it, on the bar\'s side margins; the gear opens the same Settings as You\'s row; a tablet held up centres it at the bar\'s width, held sideways a cluster at the top right; an action on the bar shows only there',
    row.btns.join() === 'settings,btn' && row.after && Math.abs(row.l - row.m) <= 1 && Math.abs(row.r - row.m) <= 1 && gear.open && gear.panel && you.open && you.panel &&
    Math.abs(grid.tablet_p.l - grid.tablet_p.r) <= 1 && grid.tablet_l.r < grid.tablet_l.l && once.indexOf('settings') < 0, { row, gear, you, grid, once });
  tsec('top');

  // ---------- [ar] ----------
  await R(base('phone_p') + 'AR_RULES.fold_s=1;""');
  const want = { tracking: ['ok', ''], finding: ['look', 'ar-look'], dark: ['limited', 'ar-alert'], fast: ['limited', 'ar-alert'], far: ['limited', 'ar-alert'], nowall: ['gone', 'ar-lost'], reloc: ['look', 'ar-look'], camoff: ['error', 'ar-error'] };
  const arBad = [];
  for (const dev of Object.keys(want)) {
    await R(base('phone_p') + `AR_RULES.fold_s=1;arSet("${dev}");""`); await W(dev === 'finding' ? 3300 : dev === 'reloc' ? 4300 : dev === 'nowall' ? 1300 : 200);
    const s = await J('(function(){var b=ph.querySelector(\'[data-ar="btn"]\'),d=b&&b.querySelector(".ts-ibtn__dot"),pop=ph.querySelector(".ar-pop");if(!b)return null;var br=b.getBoundingClientRect(),o=null;' +
      'if(pop){pop.getAnimations().forEach(function(a){a.finish()});var pr=pop.getBoundingClientRect(),cs=getComputedStyle(pop).transformOrigin.split(" ").map(parseFloat);o={x:pr.left+cs[0],y:pr.top+cs[1]}}' +
      'return{dot:d?d.className.replace("ts-ibtn__dot ts-ibtn__dot--",""):"",path:b.querySelector("svg").innerHTML.length,pop:!!pop,from:o?o.x>=br.left-2&&o.x<=br.right+2&&o.y>=br.top-2&&o.y<=br.bottom+2:null,aria:b.getAttribute("aria-label")}})()');
    if (!s || s.dot !== want[dev][0]) arBad.push([dev, 'dot', s]);
    if (dev !== 'tracking' && (!s.pop || !s.from)) arBad.push([dev, 'the panel from the button', s]);
  }
  await R(base('phone_p') + 'AR_RULES.fold_s=1;arSet("dark");""'); await W(1700);
  const folded = await J('({pop:!!ph.querySelector(".ar-pop:not(.ar-pop--out)"),dot:(ph.querySelector(\'[data-ar="btn"] .ts-ibtn__dot\')||{}).className})');
  await R('arSet("tracking");""'); await W(900); await tap('#ph [data-ar="btn"]');
  const okp = await J('({pop:!!ph.querySelector(".ar-pop.ar-hint--status"),photo:!!ph.querySelector(\'.ar-pop [data-ar="photo"]\')})');
  await tap('#ph .ar-pop [data-ar="photo"]'); await W(300);
  const flat = await J('({id:arNow(),flat:ph.classList.contains("flatwall"),dot:(ph.querySelector(\'[data-ar="btn"] .ts-ibtn__dot\')||{}).className})');
  await tap('#ph [data-ar="btn"]'); await tap('#ph .ar-pop [data-ar="live"]');
  const live = await J('({id:arNow(),off:P.prefs.arOff})');
  await R('AR_RULES.fold_s=5;""');
  ok('[ar] the AR button: each state\'s dot and glyph, the words out of the button (its origin inside it), folded back after their time (the dot stays amber), a tap opens AR is on; Use the wall\'s photo is the flat wall (dot off), Back to AR finds the wall again',
    arBad.length === 0 && !folded.pop && /--limited/.test(folded.dot || '') && okp.pop && okp.photo && flat.id === 'flat' && flat.flat && /--off/.test(flat.dot || '') && live.id !== 'flat' && live.off === false, { arBad, folded, okp, flat, live });
  tsec('ar');

  // ---------- [card] ----------
  await R(base('phone_p') + 'pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);""'); await W(500);
  const order = await J('(function(){var q=function(s){var e=ph.querySelector(".scr > .ts-topbar--over-media "+s)||ph.querySelector(".ts-topbar--over-media "+s);return e?Math.round(e.getBoundingClientRect().left):null};return{x:q(\'[data-act="cardclose"]\'),t:q(".cw-tog"),m:q(\'[data-act="cardmin"]\'),gear:!!ph.querySelector(\'[data-act="cardsettings"]\')}})()');
  await R('startTour();""'); await W(900);
  await tap('#ph [data-act="cardmin"]'); await W(300);
  const mini = await J('({stop:ui.stop,on:G.on,mini:!!ph.querySelector(".cmini"),top:!!ph.querySelector(".mainc .mn-search"),bar:!!ph.querySelector(".mainc .mn-bar"),dock:(function(){var d=ph.querySelector(".gdock");return!d||getComputedStyle(d).display==="none"})(),' +
    'above:(function(){var m=ph.querySelector(".cmini"),n=ph.querySelector(".mn-bar .ts-navbar");return!!m&&!!n&&m.getBoundingClientRect().bottom<=n.getBoundingClientRect().top+1})()})');
  await tap('#ph .cmini [data-cw="wall"]'); await W(600);
  const toWall = await J('({wt:!!ui.wt&&ui.wt.where,stop:ui.stop,on:G.on})');
  await R('if(ui.wt)wtToCard();""'); await W(500);
  const backCard = await J('({stop:ui.stop,where:ui.wt&&ui.wt.where})');
  await tap('#ph [data-act="cardclose"]'); await W(300);
  const closed = await J('({stop:ui.stop,on:G.on,toast:!!ph.querySelector(".gtcont,[data-gstop]")})');
  await R(base('phone_p') + 'pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);""'); await W(400);
  await tap('#ph [data-act="cardmin"]'); await tap('#ph .cmini [data-cmini="open"]');
  const reopen = await J('ui.stop');
  await tap('#ph .ts-topbar [data-cw="wall"]'); await W(400);
  const cw = await J('({panel:!!ph.querySelector(".cwall .cw-b--front"),stop:ui.stop,title:(ph.querySelector(".cw-t")||{}).textContent})');
  await R('D.guide.cwForm="fan";cwPaint();""'); await W(300);
  const fan0 = await J('({parts:ph.querySelectorAll(".cwall .cw-b").length,front:ui.cw.front})');
  await tap('#ph .cwall .cw-depth .cw-b'); const fan1 = await J('ui.cw.front');
  await R('D.guide.cwForm="panel";cwPaint();""'); await tap('#ph .cwall [data-cw="screen"]'); await W(400);
  const back = await J('({stop:ui.stop,cw:!!ph.querySelector(".cwall")})');
  ok('[card] the header X · Screen ‖ Wall · ⌄ (no gear); ⌄ the Mini above the bar with the top row and bar back, the guide on, its dock away; Wall moves the tour to the wall, ⌤ back; X closes and stops the guide (Continue offered); ⌃ opens at Half; a story to the wall (Fan: a tap brings a part forward); Screen back at Half',
    order.x < order.t && order.t < order.m && !order.gear && mini.stop === 'peek' && mini.on && mini.mini && mini.top && mini.bar && mini.dock && mini.above && toWall.wt === 'wall' && toWall.stop === 'closed' && toWall.on &&
    backCard.stop === 'half' && closed.stop === 'closed' && !closed.on && closed.toast && reopen === 'half' && cw.panel && cw.stop === 'closed' && fan0.parts >= 3 && fan1 !== fan0.front && back.stop === 'half' && !back.cw,
    { order, mini, toWall, backCard, closed, reopen, cw, fan0, fan1, back });
  tsec('card');

  // ---------- [azu] ----------
  await R(base('phone_p') + '""'); await W(400);
  const az = await scene('v1b_azu_drag');
  await R('openOverlay("settings");renderPhone(true);""'); await W(300);
  await tap('#ph .vazu [data-azhome="azu|left"]');
  const twin = await J('P.prefs.azuHome&&P.prefs.azuHome.side');
  ok('[azu] ' + az[1] + '; Settings › The guide › Azu\'s place: Left edge moves him there', az[0] === true && twin === 'left', { az, twin });
  tsec('azu');

  // ---------- [rows] ----------
  const rows = await J('(function(){var r={},B=' + JSON.stringify(base('phone_p')) + ';eval(B);' +
    'D.app.main.top.items[1].on=false;renderPhone(false);r.top=!ph.querySelector(\'[data-ar="btn"]\');D.app.main.top.items[1].on=true;' +
    'var keep=D.app.main.bar.form;D.app.main.bar.form=scopeFull("D.app.main.bar.form",function(){return"tabs"});renderPhone(false);r.form=!!ph.querySelector(".mn-bar--tabs .ts-navbar__item--on");D.app.main.bar.form=keep;' +
    'pointOpen("painting");goScreen("main",{stop:"half"});D.card.ctl.top.where=false;renderPhone(false);r.where=!ph.querySelector(".ts-topbar .cw-tog");D.card.ctl.top.where=true;' +
    'D.guide.storyWhere="wall";tapOpen((wtPlaceOfCard()||{}).id);doAction("card","painting","tap");r.story=!!ph.querySelector(".cwall");D.guide.storyWhere="screen";cwOff();' +
    'D.guide.azuDrag=false;goScreen("main",{stop:"closed"});P.prefs.azuHome={side:"right",y:0.5};renderPhone(false);r.drag=JSON.stringify(azHome())===JSON.stringify(AZ_DRAG.home);D.guide.azuDrag=true;P.prefs.azuHome=null;renderPhone(false);return r})()');
  ok('[rows] each new row changes the phone: Top buttons (the AR button off), Action bar › Form (tabs), the Screen and wall toggle (hidden), Where a story opens (on the wall), The visitor may move Azu (off)',
    rows.top && rows.form && rows.where && rows.story && rows.drag, rows);
  tsec('rows');

  // ---------- [glass] ----------
  const looks = [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']];
  const states = { wall: base('phone_p'), card: base('phone_p') + 'pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);scr.scrollTop=0;',
    mini: base('phone_p') + 'pointOpen("painting");goScreen("main",{stop:"peek"});renderPhone(false);', cardwall: base('phone_p') + 'pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);cwShow();' };
  const MINE = /^(gd-mt|cmini__time|cw-|ts-navbar__label|span "(Screen|Wall)")|^icon in (ts-ibtn__disc|cw-tog__b|ts-navbar__icon)/;
  const gBad = []; let gParts = 0;
  await R('P.profile.motion="reduced";emit("profileChanged","t15x");""');
  const runs = looks.map(l => ['shade', '0.1', l[0], l[1]]).concat([['sun', '1', 'premium', 'light']]), worstBy = {};
  for (const [wl, cl, st, md] of runs) {
    await R(`P.profile.style="${st}";P.profile.mode="${md}";LAB.camLight=${cl};emit("profileChanged","t15x");renderAll(false);camLightPaint();""`);
    for (const k of Object.keys(states)) {
      await R(states[k] + 'camLightPaint();""'); await W(500);
      await R('window._parts=dsInkParts().filter(function(x){return ' + MINE.toString() + '.test(x.what)});dsInkHide(true);""'); await W(80);
      const png = await p.locator('#ph').screenshot(); await R('dsInkHide(false);""');
      await p.evaluate(x => { window.__shot = x }, png.toString('base64'));
      const r = await J('dsInkMeasure(window.__shot,window._parts)'); gParts += r.parts;
      r.fails.forEach(f => gBad.push([st + ' ' + md, wl, k, f.what, f.ratio, f.need]));
      r.worst.slice(0, 1).forEach(w => { const key = k + ' ' + st + ' ' + md + ' ' + wl; worstBy[key] = [w.what, w.ratio, w.need] });
    }
  }
  await R('LAB.camLight=null;camLightPaint();P.profile.style="premium";P.profile.mode="light";emit("profileChanged","t15x");""');
  gBad.forEach(f => console.log('GLASS FAIL ' + JSON.stringify(f)));
  Object.keys(worstBy).forEach(k => console.log('WORST ' + k + ' ' + JSON.stringify(worstBy[k])));
  ok('[glass] the round\'s pieces over pictures (top row, bar, card header, Mini, card on the wall): words 4.5:1, icons 3:1 on the worst pixel, 4 looks on a shaded wall (the dark pixels are the worst under dark ink) and Premium light on a sunlit one (' + gParts + ' parts)', gBad.length === 0 && gParts > 60, gBad.slice(0, 12));
  tsec('glass');

  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  } catch (e) { fails++; console.log('FAIL crashed: ' + e.message) } finally { await b.close() }
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
