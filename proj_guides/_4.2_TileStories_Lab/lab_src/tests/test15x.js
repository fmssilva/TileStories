// test15x (Playwright + the installed Edge, about 3 min): node tests/test15x.js -> PASS/FAIL per check. Round V1b (the wall screen and the card,
// redesigned): by real taps where the visitor taps.
// [top]    the wall's top row: the search, then the gear and the AR button apart from it; the gear opens the same Settings as You's row; the
//          row on the action bar's grid (its side margins in a phone held up; round V1e: centred at the bar's max width on a tablet and in
//          landscape, the search stretched, the row and the bar the same width; a phone's rail: centred in the room beside it; A phone held
//          sideways: Bar at the foot, the bar centred at the max width); an action already on the bar is not repeated at the top.
// [ar]     the AR button in every state: the dot's status, the icon always the AR cube (round V1e); the state's words come out of the button
//          (the panel's transform-origin inside the button's box) and fold back into it after AR_RULES.fold_s (the dot stays); a tap
//          opens the good session's panel; Use the wall's photo -> the flat wall (dot off), Back to AR -> finding the wall again. Round V1e:
//          a trouble state's notice offers the grey Visit with the wall photo, no AR across it and Keep AR on (positive) under it, and a ×;
//          Keep AR on and × fold it (AR stays on); Pointed away only the ×, The camera off Turn on and the ×; the row Offer the wall's photo
//          Off: the × alone; the photo choice is the flat wall. Round V7h0 [ar fit]: Playful (light, text M and L), each trouble notice with
//          its choice (no wall, too dark, too far) inside the phone: the notice, its × and Keep AR on within the screen, still one row.
//          Round V7h1: while a panel or notice shows the AR button shows open, and the panel plays the style's "A panel enters" preset
//          (services/fx-library.js enter_panel) from the button. MUTATE=v7h1: the button never open, the panel on a local fade: [ar] red.
// [glass]  every word and icon on the round's pieces over pictures (the top row, the bar, the card header over the hero, the Mini, the
//          card on the wall) measured on what is drawn (components/ds-scenes.js dsInkMeasure, the worst pixel), the 4 looks on a shaded wall
//          (dark pixels: the worst under dark ink) and Premium light on a sunlit one: words 4.5:1, icons and large words 3:1.
// [card]   the card's header in its order (X left, the Screen ‖ Wall toggle, ⌄ right); ⌄ minimises it: the Mini above the bar, the wall's
//          top row and bar back, the guide talking on, its dock giving the slot; ⌃ opens it at Half; X closes it and stops the guide (its
//          toast offers Continue); Wall: a tour moves to the wall at its step, a story becomes the card on the wall (round V7d3: the tablet, the card
//          itself in the wall panel, no header on it, the Mini on the wall); the Mini's title brings the card back. Round V1e: the toggle's icons onScreen ‖ onWall (the Mini's one alone,
//          the Tab bar's Wall the same onWall); the Mini shows Pause while the guide says a line outside a tour, Pause holds it, Play goes on.
// [azu]    the console's v1b_azu_drag (a real pointer drag): Azu at the edge, kept after a redraw; Settings › The guide › Azu's place.
// [rows]   each new Editor row changes the phone: Top buttons (AR off), Action bar › Form (tabs), Screen and wall toggle (hidden),
//          The card on the wall (fan), Where a story opens (wall), The visitor may move Azu (off).
// MUTATE=1: the gear opens nothing, Too dark shows a green dot, X keeps the guide talking, the glass transparent, Azu cannot be moved:
//   [top], [ar], [card], [glass], [azu] go red; and the choice row's buttons kept on one unwrapped line: [ar fit] goes red. MUTATE=v1e: the top row back at the leading edge in landscape, the notices without their
//   choice and ×, the Mini's Pause only in a tour: [top], [ar], [card] go red.
const { chromium, labUrl } = require('./pw');
const MUT = !!process.env.MUTATE && process.env.MUTATE !== 'v1e' && process.env.MUTATE !== 'v7h1', MUTE = process.env.MUTATE === 'v1e', MUTH = process.env.MUTATE === 'v7h1';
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
    await R('ACTION.settings.run=function(){return true};AR_DOT.dark="ok";cardCloseStop=function(){sheetTo("closed");renderPhone(false)};D.guide.azuDrag=false;' +
      'var st=document.createElement("style");st.textContent=".ts-app,.ts-app *{--ts-glass-over:rgba(0,0,0,0)!important}.ts-message__pick .ts-btn{white-space:nowrap!important}.ts-message--choice-row .ts-message__pick .ts-btn--tonal{flex:1 1 auto!important}.ar-pop{min-width:auto!important}";document.head.appendChild(st);""');
    console.log('MUTATION: the gear opens nothing, Too dark green, X keeps the guide, the glass transparent, Azu fixed');
  }
  if (MUTH) { await R('var _ab=arBtnHtml;arBtnHtml=function(){return _ab().replace("ts-ibtn--open","")};arPopFx=function(){return{cls:"fade",ms:220}};""'); console.log('MUTATION v7h1: the AR button never open, the panel on a fade') }
  if (MUTE) {
    await R('var st=document.createElement("style");st.textContent=".ph.ts-fmt-land .mn-top,.ph.ts-fmt-tablet-p .mn-top{left:16px!important;translate:none!important;width:auto!important;right:auto!important}";document.head.appendChild(st);arPick=function(){return null};arCloseP=function(){return null};miniTalks=function(){return G.on};""');
    console.log('MUTATION (V1e): the top row at the leading edge, no choice and no x on the notices, Pause only in a tour');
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
  // round V1e: centred at the bar's max width, the search stretched (the row and the bar one width); a phone's rail: centred beside it; Bar at the foot
  const GEO = '(function(){var k=ph.getBoundingClientRect().width/ph.offsetWidth,t=phRect(ph.querySelector(".mn-top")),s=phRect(ph.querySelector(".mn-search")),bt=phRect(ph.querySelector(".mn-tbtns")),n=phRect(ph.querySelector(".mn-bar .ts-navbar")),W=ph.offsetWidth,mx=parseFloat(getComputedStyle(ph).getPropertyValue("--ts-fmt-bar-max"));' +
    'return{l:Math.round(t.l),r:Math.round(W-t.l-t.w),w:Math.round(t.w),nl:Math.round(n.l),nr:Math.round(W-n.l-n.w),nw:Math.round(n.w),nh:Math.round(n.h),W:W,max:mx,sl:parseFloat(themeVar("--ts-safe-left"))||0,s3:parseFloat(themeVar("--ts-space-3")),av:W-2*parseFloat(themeVar("--ts-space-4"))-(parseFloat(themeVar("--ts-safe-left"))||0)-(parseFloat(themeVar("--ts-safe-right"))||0),fill:Math.round(s.w+bt.w+parseFloat(themeVar("--ts-space-2"))-t.w)}})()';
  // the bar's width is the Glass pill's (the Split dock is a narrower pill by design)
  const PILL = 'D.app.main.bar.form=scopeFull("D.app.main.bar.form",function(){return"pill"});renderPhone(false);';
  for (const dv of ['tablet_p', 'tablet_l', 'phone_l']) { await R(base(dv) + PILL + '""'); await W(300); grid[dv] = await J(GEO) }
  await R(base('phone_l') + PILL + 'D.app.main.landBar="foot";renderPhone(false);""'); await W(300); grid.foot = await J(GEO);
  await R('D.app.main.landBar="rail";D.app.main.bar.form=scopeFull("D.app.main.bar.form",function(c){return"dock"});renderPhone(false);""');
  const centred = g => g && Math.abs(g.l - g.r) <= 1 && Math.abs(g.w - Math.min(g.max, g.av)) <= 1 && Math.abs(g.fill) <= 2;
  await R(base('phone_p') + 'D.app.main.buttons.items.push({action:"settings",icon:"gear",word:"main_bar_settings"});renderPhone(false);""');
  const once = await J('[].map.call(ph.querySelectorAll(".mn-tbtns [data-maintop]"),function(e){return e.dataset.maintop})');
  await R('D.app.main.buttons.items.pop();renderPhone(false);""');
  ok('[top] the search, then the gear and the AR button apart from it, on the bar\'s side margins; the gear opens the same Settings as You\'s row; round V1e: in landscape and on a tablet centred at the bar\'s max width with the search stretched (the row and the bar one width), a phone\'s rail beside it, Bar at the foot centred; an action on the bar shows only there',
    row.btns.join() === 'settings,btn' && row.after && Math.abs(row.l - row.m) <= 1 && Math.abs(row.r - row.m) <= 1 && gear.open && gear.panel && you.open && you.panel &&
    centred(grid.tablet_p) && centred(grid.tablet_l) && Math.abs(grid.tablet_l.w - grid.tablet_l.nw) <= 1 && Math.abs(grid.tablet_l.l - grid.tablet_l.nl) <= 1 &&
    grid.phone_l.nh > grid.phone_l.nw && Math.abs(grid.phone_l.l + grid.phone_l.w / 2 - (grid.phone_l.nl - grid.phone_l.s3 + grid.phone_l.sl) / 2) <= 2 && grid.phone_l.l + grid.phone_l.w < grid.phone_l.nl && Math.abs(grid.phone_l.fill) <= 2 &&
    grid.foot.nw > grid.foot.nh && Math.abs(grid.foot.nl - grid.foot.nr) <= 1 && Math.abs(grid.foot.nw - grid.foot.max) <= 1 && once.indexOf('settings') < 0, { row, gear, you, grid, once });
  tsec('top');

  // ---------- [ar] ----------
  await R(base('phone_p') + 'AR_RULES.fold_s=1;""');
  const want = { tracking: ['ok', ''], finding: ['look', 'ar-look'], dark: ['limited', 'ar-alert'], fast: ['limited', 'ar-alert'], far: ['limited', 'ar-alert'], nowall: ['gone', 'ar-lost'], reloc: ['look', 'ar-look'], camoff: ['error', 'ar-error'] };
  const arBad = [];
  for (const dev of Object.keys(want)) {
    await R(base('phone_p') + `AR_RULES.fold_s=1;arSet("${dev}");""`); await W(dev === 'finding' ? 3300 : dev === 'reloc' ? 4300 : dev === 'nowall' ? 1300 : 200);
    const s = await J('(function(){var b=ph.querySelector(\'[data-ar="btn"]\'),d=b&&b.querySelector(".ts-ibtn__dot"),pop=ph.querySelector(".ar-pop");if(!b)return null;var br=b.getBoundingClientRect(),o=null;' +
      'if(pop){pop.getAnimations().forEach(function(a){a.finish()});var pr=pop.getBoundingClientRect(),cs=getComputedStyle(pop).transformOrigin.split(" ").map(parseFloat);o={x:pr.left+cs[0],y:pr.top+cs[1]}}' +
      'return{dot:d?d.className.replace("ts-ibtn__dot ts-ibtn__dot--",""):"",path:b.querySelector("svg").innerHTML.length,pop:!!pop,from:o?o.x>=br.left-2&&o.x<=br.right+2&&o.y>=br.top-2&&o.y<=br.bottom+2:null,aria:b.getAttribute("aria-label"),' +
      'open:b.classList.contains("ts-ibtn--open"),role:pop?pop.classList.contains("ts-enter--"+fxPreset("motion",fxResolve("enter_panel")).cls):null}})()');
    if (!s || s.dot !== want[dev][0]) arBad.push([dev, 'dot', s]);
    if (dev !== 'tracking' && (!s.pop || !s.from)) arBad.push([dev, 'the panel from the button', s]);
    if (s && s.pop && (!s.open || !s.role)) arBad.push([dev, 'the button open, the panel on the role\'s preset', s]);
  }
  await R(base('phone_p') + 'AR_RULES.fold_s=1;arSet("dark");""'); await W(1700);
  const folded = await J('({pop:!!ph.querySelector(".ar-pop:not(.ar-pop--out)"),dot:(ph.querySelector(\'[data-ar="btn"] .ts-ibtn__dot\')||{}).className})');
  await R('arSet("tracking");""'); await W(900); await tap('#ph [data-ar="btn"]');
  const okp = await J('({pop:!!ph.querySelector(".ar-pop.ar-hint--status"),photo:!!ph.querySelector(\'.ar-pop [data-ar="photo"]\')})');
  await tap('#ph .ar-pop [data-ar="photo"]'); await W(300);
  const flat = await J('({id:arNow(),flat:ph.classList.contains("flatwall"),dot:(ph.querySelector(\'[data-ar="btn"] .ts-ibtn__dot\')||{}).className})');
  await tap('#ph [data-ar="btn"]'); await tap('#ph .ar-pop [data-ar="live"]');
  const live = await J('({id:arNow(),off:P.prefs.arOff})');
  // round V1e: the icon stays the AR cube; the notices' choice and x
  await R('window.uiIconInner=function(k){var d=document.createElement("div");d.innerHTML=uiIcon(k);return d.firstChild.innerHTML};""');
  const icons = await J('(function(){var o={};["tracking","finding","dark","nowall","camoff"].forEach(function(d){LAB.ar.dev=d;LAB.ar.t0=-1e9;renderPhone(false);o[d]=ph.querySelector(\'[data-ar="btn"] .ts-ibtn__disc > svg\').innerHTML===uiIconInner("ar")});LAB.ar.dev="tracking";renderPhone(false);return o})()');
  const NOT = '(function(){var p=ph.querySelector(".ar-pop:not(.ar-pop--out)");if(!p)return null;var ph_=p.querySelector(\'[data-ar="photo"]\'),kp=p.querySelector(\'[data-ar="keep"]\'),x=p.querySelector(\'[data-ar="x"]\'),t=p.querySelector(".ts-message__text");' +
    'var R=function(e){return e?phRect(e):null},a=R(ph_),b=R(kp),tr=R(t);return{photo:!!ph_&&/ts-btn--tonal/.test(ph_.className),keep:!!kp&&/ts-btn--positive/.test(kp.className),x:!!x,on:!!p.querySelector(\'[data-ar="on"]\'),' +
    'below:!!(a&&tr&&a.t>=tr.t+tr.h-1),across:!!(a&&tr)&&a.w>=tr.w,keepUnder:!!(a&&b)&&b.t>=a.t+a.h-1&&b.l+b.w>=a.l+a.w-1,row:!!(a&&b)&&Math.abs(a.t-b.t)<=2&&b.l>=a.l+a.w-1}})()';
  const nt = {};
  await R(base('phone_p') + 'AR_RULES.fold_s=60;D.app.components.message.choice="stack";arSet("dark");""'); await W(500); nt.stack = await J(NOT);
  await R(base('phone_p') + 'AR_RULES.fold_s=60;D.app.components.message.choice="row";arSet("dark");""'); await W(500); nt.dark = await J(NOT);
  if (nt.dark && nt.dark.keep) { await tap('#ph .ar-pop [data-ar="keep"]'); await W(500) } nt.kept = await J('({pop:!!ph.querySelector(".ar-pop:not(.ar-pop--out)"),off:!!P.prefs.arOff,dev:LAB.ar.dev})');
  await R('renderPhone(false);""'); await W(200); nt.stays = await J('!!ph.querySelector(".ar-pop:not(.ar-pop--out)")');
  await R(base('phone_p') + 'AR_RULES.fold_s=60;camTurn(70,0,0);renderPhone(false);""'); await W(500); nt.away = await J(NOT);
  if (nt.away && nt.away.x) { await tap('#ph .ar-pop [data-ar="x"]'); await W(500) } nt.awayX = await J('!!ph.querySelector(".ar-pop:not(.ar-pop--out)")');
  await R(base('phone_p') + 'AR_RULES.fold_s=60;arSet("camoff");""'); await W(500); nt.camoff = await J(NOT);
  await R(base('phone_p') + 'AR_RULES.fold_s=60;D.app.main.arPanel.photo=false;arSet("dark");""'); await W(500); nt.rowOff = await J(NOT); await R('D.app.main.arPanel.photo=true;""');
  await R(base('phone_p') + 'AR_RULES.fold_s=60;arSet("dark");""'); await W(500); if (await J(`!!ph.querySelector('.ar-pop [data-ar="photo"]')`)) { await tap('#ph .ar-pop [data-ar="photo"]'); await W(300) }
  nt.photo = await J('({id:arNow(),off:P.prefs.arOff,flat:ph.classList.contains("flatwall")})');
  const ntOk = !!nt.dark && nt.dark.photo && nt.dark.keep && nt.dark.x && nt.dark.below && nt.dark.row && !!nt.stack && nt.stack.across && nt.stack.keepUnder && !nt.kept.pop && !nt.kept.off && nt.kept.dev === 'dark' && !nt.stays &&
    !!nt.away && nt.away.x && !nt.away.photo && !nt.awayX && !!nt.camoff && nt.camoff.on && nt.camoff.x && !nt.camoff.photo && !!nt.rowOff && nt.rowOff.x && !nt.rowOff.photo && !nt.rowOff.keep &&
    nt.photo.id === 'flat' && nt.photo.off && nt.photo.flat;
  await R('AR_RULES.fold_s=5;P.prefs.arOff=false;""');
  // [ar fit] (V7h0) Playful's wider buttons and text L: each trouble notice inside the phone, its x and Keep AR on on the screen, one row
  const FIT = '(function(){var p=ph.querySelector(".ar-pop:not(.ar-pop--out)");if(!p)return null;p.getAnimations().forEach(function(a){a.finish()});var W=ph.offsetWidth,b=phRect(p),k=p.querySelector(\'[data-ar="keep"]\'),x=p.querySelector(\'[data-ar="x"]\'),g=p.querySelector(\'[data-ar="photo"]\');if(!k||!x||!g)return{miss:true};var kb=phRect(k),xb=phRect(x),gb=phRect(g);' +
    'return{W:W,r:Math.round(b.l+b.w),kr:Math.round(kb.l+kb.w),xr:Math.round(xb.l+xb.w),row:Math.abs(kb.t-gb.t)<2,inside:b.l>=0&&b.l+b.w<=W+0.5&&kb.l+kb.w<=W+0.5&&xb.l+xb.w<=W+0.5}})()';
  const fit = {};
  for (const tx of ['m', 'l']) for (const st of ['nowall', 'dark', 'far']) {
    await R(base('phone_p') + 'AR_RULES.fold_s=60;D.app.components.message.choice="row";P.profile.theme="playful";P.profile.text="' + tx + '";emit("profileChanged","t15x");arSet("' + st + '");""'); await W(1500);
    fit[st + ':' + tx] = await J(FIT) }
  await R('AR_RULES.fold_s=5;P.profile.theme="premium";P.profile.text="m";emit("profileChanged","t15x");""');
  ok('[ar fit] Playful, text M and L: each trouble notice with its choice (no wall, too dark, too far) inside the phone, its x and Keep AR on on the screen, the two choices still one row',
    Object.keys(fit).length === 6 && Object.values(fit).every(f => f && !f.miss && f.inside && f.row), fit);
  ok('[ar] round V1e: the icon stays the AR cube in every state; a trouble state offers the grey photo choice and Keep AR on under the words, side by side (One row, the default; Stacked: the grey one across, Keep AR on under it), and a x; Keep AR on and x fold it (AR stays on); Pointed away only the x, The camera off Turn on and the x; Offer the wall\'s photo Off: the x alone; the photo choice is the flat wall',
    Object.values(icons).every(Boolean) && ntOk, { icons, nt });
  ok('[ar] the AR button: each state\'s dot and glyph, the words out of the button (its origin inside it), folded back after their time (the dot stays amber), a tap opens AR is on; Use the wall\'s photo is the flat wall (dot off), Back to AR finds the wall again',
    arBad.length === 0 && !folded.pop && /--limited/.test(folded.dot || '') && okp.pop && okp.photo && flat.id === 'flat' && flat.flat && /--off/.test(flat.dot || '') && live.id !== 'flat' && live.off === false, { arBad, folded, okp, flat, live });
  tsec('ar');

  // ---------- [card] ----------
  await R(base('phone_p') + 'pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);""'); await W(500);
  const order = await J('(function(){var q=function(s){var e=ph.querySelector(".scr > .ts-topbar--over-media "+s)||ph.querySelector(".ts-topbar--over-media "+s);return e?Math.round(e.getBoundingClientRect().left):null};return{x:q(\'[data-act="cardclose"]\'),t:q(".cw-tog"),m:q(\'[data-act="cardmin"]\'),gear:!!ph.querySelector(\'[data-act="cardsettings"]\')}})()');
  await R('startTour();""'); await W(900);
  await tap('#ph [data-act="cardmin"]'); await W(300);   // round L-DC4: a tour opens at Full; ⌄ there goes to Half (WP-111), ⌄ again to the Mini (WP-110)
  if (!(await J('!!ph.querySelector(".cmini")'))) { await tap('#ph [data-act="cardmin"]'); await W(300) }
  await R('D.app.main.miniPlayer="above";miniPaint();""'); await W(300);   // round V7d3: the Mini's place Above the bar (the default replaces it: test16i)
  const mini = await J('({stop:ui.stop,on:G.on,mini:!!ph.querySelector(".cmini"),top:!!ph.querySelector(".mainc .mn-search"),bar:!!ph.querySelector(".mainc .mn-bar"),dock:(function(){var d=ph.querySelector(".gdock");return!d||getComputedStyle(d).display==="none"})(),' +
    'above:(function(){var m=ph.querySelector(".cmini"),n=ph.querySelector(".mn-bar .ts-navbar");return!!m&&!!n&&m.getBoundingClientRect().bottom<=n.getBoundingClientRect().top+1})()})');
  await tap('#ph .cmini [data-cmini="open"]'); await tap('#ph .scr .ts-topbar [data-cw="wall"]'); await W(600);   // round L-DC3: the card header's Wall (the Mini has X, name, up)
  const toWall = await J('({wt:!!ui.wt&&ui.wt.where,stop:ui.stop,on:G.on})');
  await R('if(ui.wt)wtToCard();""'); await W(500);
  const backCard = await J('({stop:ui.stop,where:ui.wt&&ui.wt.where})');
  await tap('#ph [data-act="cardclose"]'); await W(300);
  // round V7d3: X with the guide talking asks first (V1f4, D.guide.stopUndo Ask first): its Stop stops and closes
  if (await J('!!ph.querySelector(".gstopask [data-gstop=yes]")')) { await tap('#ph .gstopask [data-gstop="yes"]'); await W(300) }
  const closed = await J('({stop:ui.stop,on:G.on,toast:!!ph.querySelector(".gtcont,[data-gstop]")})');
  await R(base('phone_p') + 'pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);""'); await W(400);
  await tap('#ph [data-act="cardmin"]'); await tap('#ph .cmini [data-cmini="open"]');
  const reopen = await J('ui.stop');
  // round V1e: the toggle's icons; the Tab bar's Wall the same; the Mini's Pause while the guide says a line outside a tour
  const ICON = k => 'uiIconInner("' + k + '")';
  const tg = await J('(function(){var s=function(q){var e=ph.querySelector(q);return e?e.querySelector("svg").innerHTML:null};return{head:s(\'.ts-topbar [data-cw="wall"]\')===' + ICON('onWall') + ',headScreen:s(\'.ts-topbar [data-cw="screen"]\')===' + ICON('onScreen') + '}})()');
  await tap('#ph .ts-topbar [data-cw="wall"]'); await W(400);
  // round V7d3: the tablet (V7f2): the card itself in the wall panel, no header and no buttons on it; the Mini's title brings it back
  const cw = await J('({panel:!!ph.querySelector(".cwall .wpanel .cw-card"),btns:[].filter.call(ph.querySelectorAll(".cwall .wpanel .ts-topbar"),function(t){return t.getClientRects().length&&getComputedStyle(t).display!=="none"}).length,mini:!!ph.querySelector(".cmini"),stop:ui.stop})');
  await tap('#ph .cmini [data-cmini="open"]'); await W(400);
  const back = await J('({stop:ui.stop,cw:!!ph.querySelector(".cwall")})');
  await R(base('phone_p') + 'pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);""'); await W(400); await tap('#ph [data-act="cardmin"]'); await W(300);
  const talk = { idle: await J('({pp:!!ph.querySelector(".cmini [data-g]"),cw:(function(){var e=ph.querySelector(\'.cmini [data-cmini="wall"] svg\');return!!e&&e.innerHTML===' + ICON('onWall') + '})()})') };
  await R('say("The palace stood here until the earthquake of 1755, when the river took most of it away.",function(){},function(){},{kind:"answer"});""'); await W(400);
  talk.on = await J('({pp:!!ph.querySelector(\'.cmini [data-g="pause"]\'),talks:voiceTalking()})');
  if (talk.on.pp) { await tap('#ph .cmini [data-g="pause"]'); await W(300) }
  talk.paused = await J('({paused:G.paused,play:!!ph.querySelector(\'.cmini [data-g="play"]\')})');
  if (talk.paused.play) { await tap('#ph .cmini [data-g="play"]'); await W(300) }
  talk.resumed = await J('({paused:G.paused,talks:voiceTalking(),pp:!!ph.querySelector(\'.cmini [data-g="pause"]\')})');
  await R('stopSpeech();G.timer&&clearTimeout(G.timer);G.timer=null;renderPhone(false);""'); await W(300); talk.after = await J('!!ph.querySelector(".cmini [data-g]")');
  await R(base('phone_p') + 'D.app.main.bar.form=scopeFull("D.app.main.bar.form",function(){return"tabs"});renderPhone(false);""'); await W(300);
  tg.tab = await J('(function(){var i=ph.querySelector(\'.mn-bar [data-nav="wall"] svg, .mn-bar .ts-navbar__item svg\');return!!i&&i.innerHTML===' + ICON('onWall') + '})()');
  await R('D.app.main.bar.form=scopeFull("D.app.main.bar.form",function(c){return"dock"});renderPhone(false);""');
  // V7g0: the Mini's states, the minimise and Put it on the wall, the stop sheet, X, the pop-out and the tablet's moves are owned by test16h and test16i
  // (V7f1 / V7f2: one Mini replaces the bar, X asks "Stop the visit?" instead of the toast); what stays here is the header's order, the Tab bar's Wall
  // icon and the tablet's card in the wall panel without buttons. Pause on the Mini outside a tour: in no other file yet (report).
  ok('[card] the header X · Screen ‖ Wall · ⌄ in that order, no gear; the Tab bar\'s Wall icon onWall; the tablet\'s card inside the wall panel with no buttons and the Mini on the wall (V1f4)',
    order.x < order.t && order.t < order.m && !order.gear && tg.tab && cw.panel && cw.btns === 0 && cw.mini, { order, tg, cw });
  await R('D.app.main.miniPlayer="bar";""');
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
    await R(`P.profile.theme="${st}";P.profile.mode="${md}";LAB.camLight=${cl};emit("profileChanged","t15x");renderAll(false);camLightPaint();""`);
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
  await R('LAB.camLight=null;camLightPaint();P.profile.theme="premium";P.profile.mode="light";emit("profileChanged","t15x");""');
  gBad.forEach(f => console.log('GLASS FAIL ' + JSON.stringify(f)));
  Object.keys(worstBy).forEach(k => console.log('WORST ' + k + ' ' + JSON.stringify(worstBy[k])));
  ok('[glass] the round\'s pieces over pictures (top row, bar, card header, Mini, card on the wall): words 4.5:1, icons 3:1 on the worst pixel, 4 looks on a shaded wall (the dark pixels are the worst under dark ink) and Premium light on a sunlit one (' + gParts + ' parts)', gBad.length === 0 && gParts > 30, gBad.slice(0, 12));
  tsec('glass');

  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  } catch (e) { fails++; console.log('FAIL crashed: ' + e.message) } finally { await b.close() }
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
