// test16g (Playwright + the installed Edge, about 2 min): node tests/test16g.js -> PASS/FAIL per check. Round V7d2, the right styles
// (core/theme.js's Glass and Balloons, components/frames.js, components/nav.css, components/surfaces.css, editor/app-tab.js's essentials).
// [onedensity]  Premium light and dark on the AR screen with the Mini: every glass piece over the camera (the pointers, the bar, the search,
//               the Mini, the translucent discs on the camera; a filled disc is Solid) paints the one --ts-glass-over; --ts-app-glass, --ts-chrome-glass, --ts-navbar-glass, --ts-tag
//               and --ts-wall-label resolve to it; nothing blurs behind; the light glass is 50 % (ST-85, L-AT1; was 82 %).
// [balloonsdark] Playful dark, the same screen: every piece over the camera opaque (alpha 1, or its drawn frame's fill), --ts-glass-over opaque.
// [roles]       Playful light and dark: the seven role colours (Main, Story, Save, Media, Play, Guide, Destructive) each with its ink at 4.5:1 at
//               least, the seven distinct; a button of each role (the kit's buttons) paints its role colour.
// [tilt]        Playful: the pointers, the Mini and a dialog's panel rest tilted (0.3-2 degrees), a dialog's buttons straight, the bar, the
//               sheet and a row of buttons never; Premium: nothing tilts.
// [shine]       Playful light and dark: the generator (components/frames.js handShape) paints the shine stroke on a lip-under button, a solid panel and a chip.
// [catdot]      Playful (Balloon's Category dot, on by default; the developer, 06 Dec): every tag tinted by its kind (a role tint, not the
//               glass) carries its category's colour dot, ringed in the tag's ink, and the wall's names make room for theirs; Off: none;
//               Premium keeps the dot on its pointers.
// [essentials]  App › 1.2.1 Tokens › Style essentials by real clicks: on Balloons its Line (Brush) writes Materials › Balloon's outline (the one
//               cell 1.2.10 shows) in one Undo step; the chip says what the phone shows and follows Light ‖ Dark; on Glass the opacity row.
// MUTATE=1 (or a list: onedensity, balloonsdark, roles, tilt, shine, catdot, essentials): one break per family turns its check red.
const { chromium, labUrl } = require('./pw');
const { bar } = require('./bar');
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['onedensity', 'balloonsdark', 'roles', 'tilt', 'shine', 'catdot', 'essentials'] : process.env.MUTATE.split(',')) : [];
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe'), { timeout: 90000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 60000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1200) : '')); };
  const tsec = n => console.log('TIME ' + n + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  const css = t => R('var st=document.createElement("style");st.textContent=' + JSON.stringify(t) + ';document.head.appendChild(st);""');
  if (MUT.includes('onedensity')) await css('.ts-style-glass .ts-navbar{background:rgba(250,248,244,.72)!important}');
  if (MUT.includes('balloonsdark')) await css('.ts-style-balloons.ts-mode-dark .ts-navbar{background:rgba(24,32,80,.66)!important;border-image:none!important}');
  if (MUT.includes('roles')) await R('themeOptions("buttons").filter(function(o){return o.option==="soft"})[0].modes[0].tokens.colours.forEach(function(t){if(t.name==="--ts-role-destructive-ink")t.value="#1B1446"});applyTokens();""');
  if (MUT.includes('tilt')) await css('.ts-style-balloons .ts-navbar{rotate:1deg!important}');
  if (MUT.includes('shine')) await R('handShine=function(){return""};HAND_CACHE={};""');
  if (MUT.includes('catdot')) await css('.ts-touch-catdot .ts-pointer__dot{display:none!important}');
  if (MUT.includes('essentials')) await R('D.app.v7fake={outline:"hand"};var _e=appEssentials;appEssentials=function(){return _e().replace(/D\\.app\\.materials\\.balloon\\.outline/g,"D.app.v7fake.outline")};""');
  if (MUT.length) console.log('MUTATION: ' + MUT.join(', '));
  await R('ui.device="phone_p";DEVICES.phone_p.h=844;if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t16g")}if(G.on)stopTour();closeOverlays();LAB.previewBar=false;P.profile.lang="en";P.profile.text="m";P.guide.mute=true;P.introSeen=true;P.profile.asked=true;D.guidance.on=false;D.app.welcome.on=false;D.card.hints.on=false;G.gd.camPerm="allowed";renderAll(false);""');
  // the AR screen with the Mini (the card opened at Half, then minimised by its real button)
  const arMini = async () => { await R('closeOverlays();if(ui.tap)tapClose(true);LAB.ar.dev="tracking";pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);""'); await W(700);
    await R('var m=null;[].forEach.call(ph.querySelectorAll(\'[data-act="cardmin"]\'),function(b){var t=b.closest(".ts-topbar");if(b.getClientRects().length&&(!t||getComputedStyle(t).visibility!=="hidden"))m=m||b});if(m)m.click();""'); await W(900) };
  const ON_CAM = '.ts-pointer:not(.ts-pointer--look-dot):not(.ts-pointer--look-arrow),.ts-navbar,.cmini,.mn-search .ts-panel,.ts-ibtn--over-media .ts-ibtn__disc';
  const pieces = () => J(`(function(){var out=[];ph.querySelectorAll(${JSON.stringify(ON_CAM)}).forEach(function(e){var r=e.getBoundingClientRect();if(!e.getClientRects().length||r.width<8)return;var cs=getComputedStyle(e);
      out.push({k:String(e.className).split(" ")[0],bg:cs.backgroundColor,a:themeRgbaCss(cs.backgroundColor)[3],frame:/data:image\\/svg/.test(cs.borderImageSource||""),bf:cs.backdropFilter||"none"})});return out})()`);
  const tok = n => R('getComputedStyle(ph).getPropertyValue("' + n + '").trim()');

  // ---------- [onedensity] ----------
  await bar(p, 'theme', 'premium'); const od = {};
  for (const m of ['light', 'dark']) {
    await bar(p, 'mode', m); await arMini();
    const g = await tok('--ts-glass-over'), gn = await J(`themeRgbaCss(getComputedStyle(ph).getPropertyValue("--ts-glass-over").trim()||"rgba(0,0,0,0)")`), pc = await pieces();
    const toks = await J(`["--ts-app-glass","--ts-chrome-glass","--ts-navbar-glass","--ts-tag","--ts-wall-label"].map(function(n){var v=getComputedStyle(ph).getPropertyValue(n).trim();return[n,v]})`);
    const same = c => { const x = c.match(/[\d.]+/g).map(Number), y = gn; return Math.abs(x[0] - y[0]) < 1.5 && Math.abs(x[1] - y[1]) < 1.5 && Math.abs(x[2] - y[2]) < 1.5 && Math.abs((x[3] == null ? 1 : x[3]) - y[3]) < 0.01 };
    od[m] = { g, n: pc.length, off: pc.filter(x => (x.k !== 'ts-ibtn__disc' || x.a < 0.999) && !same(x.bg)).map(x => x.k + ' ' + x.bg), blur: pc.filter(x => /blur\((?!0px)/.test(x.bf)).map(x => x.k), toks: toks.filter(t => !same(t[1] || 'rgba(0,0,0,0)')).map(t => t.join('=')) };
  }
  const opL = await J('themeGlassAt("glass","light").own');
  ok('[onedensity] Premium light and dark: every glass piece over the camera paints --ts-glass-over, the five glass tokens resolve to it, nothing blurs behind; light glass 50 % (ST-85)',
    ['light', 'dark'].every(m => od[m].n >= 4 && !od[m].off.length && !od[m].blur.length && !od[m].toks.length) && Math.abs(opL - 0.5) < 1e-9, { od, opL });
  tsec('onedensity');

  // ---------- [balloonsdark] ----------
  await bar(p, 'theme', 'playful'); await bar(p, 'mode', 'dark'); await arMini();
  const bd = await pieces(), bdo = await J('themeRgbaCss(getComputedStyle(ph).getPropertyValue("--ts-glass-over").trim())');
  const seeThrough = bd.filter(x => !(x.a >= 0.999 || (x.a < 0.01 && x.frame)));
  ok('[balloonsdark] Playful dark on the AR screen: every piece over the camera opaque (alpha 1 or its drawn frame), --ts-glass-over opaque, no glass',
    bd.length >= 4 && !seeThrough.length && bdo[3] >= 0.999 && !bd.some(x => /blur\((?!0px)/.test(x.bf)), { n: bd.length, seeThrough, bdo });
  tsec('balloonsdark');

  // ---------- [roles] ----------
  const ROLES = '[["main","--ts-accent","--ts-on-accent"],["story","--ts-role-story","--ts-role-story-ink"],["save","--ts-role-save","--ts-role-save-ink"],["media","--ts-role-media","--ts-role-media-ink"],["play","--ts-role-play","--ts-role-play-ink"],["guide","--ts-role-guide","--ts-role-guide-ink"],["destructive","--ts-role-destructive","--ts-role-destructive-ink"]]';
  const rl = {};
  for (const m of ['light', 'dark']) {
    await bar(p, 'mode', m);
    rl[m] = await J(`(function(){var T=themeResolve("${m}",Object.assign({},themePicks(),{style:"balloons",buttons:"soft"}));return ${ROLES}.map(function(r){var f=themeRgba(T[r[1]]||""),k=themeRgba(T[r[2]]||"");return{r:r[0],f:T[r[1]],c:f&&k?+themeContrast(k,f).toFixed(2):0}})})()`);
    rl[m + 'Btn'] = await J(`(function(){var o={},h=document.createElement("div");h.innerHTML=["story","save","media","play","guide"].map(function(k){return compHtml("button",{label:k,kind:"tonal",role:k})}).join("")+compHtml("button",{label:"x",kind:"destructive"});ph.appendChild(h);
      var n=function(v){var c=themeRgba(v)||themeRgbaCss(v);return c?c.slice(0,3).join(","):v};
      var fc=function(e){var cs=getComputedStyle(e),h=cs.getPropertyValue("--hand").trim(),f=cs.getPropertyValue("--hand-face").trim();return h&&h!=="none"&&f&&f!=="auto"?f:cs.backgroundColor};[].forEach.call(h.children,function(e,i){var k=["story","save","media","play","guide","destructive"][i];o[k]=n(fc(e))===n(getComputedStyle(ph).getPropertyValue("--ts-role-"+k).trim())});h.remove();return o})()`);
  }
  const rolesOk = m => rl[m].length === 7 && rl[m].every(x => x.c >= 4.5) && new Set(rl[m].map(x => x.f)).size === 7;
  const btnOk = m => Object.keys(rl[m + 'Btn']).length === 6 && Object.values(rl[m + 'Btn']).every(Boolean);
  ok('[roles] Playful light and dark: the seven role colours each with its ink at 4.5:1 or more, all distinct; a button of each role (the button component) paints its colour',
    rolesOk('light') && rolesOk('dark') && btnOk('light') && btnOk('dark'), rl);
  tsec('roles');

  // ---------- [tilt] ----------
  const rotOf = sel => J(`[].map.call(ph.querySelectorAll(${JSON.stringify(sel)}),function(e){if(!e.getClientRects().length)return null;var r=getComputedStyle(e).rotate;return r==="none"?0:parseFloat(r)}).filter(function(v){return v!==null})`);
  const tilt = {};
  for (const s of ['playful', 'premium']) {
    await bar(p, 'theme', s); await bar(p, 'mode', 'light'); await arMini();
    tilt[s] = { ptr: await rotOf('.ts-pointer'), mini: await rotOf('.cmini'), bar: await rotOf('.ts-navbar') };
    await R('var s=COMPONENTS.dialog.sample({kind:"normal",state:"normal"});s.inline=false;var w=document.createElement("div");w.className="t16g-dlg";w.innerHTML=compHtml("dialog",s);ph.appendChild(w);""'); await W(400);
    tilt[s].dlg = await rotOf('.t16g-dlg .ts-dialog'); tilt[s].acts = await rotOf('.t16g-dlg .ts-dialog__actions');
    await R('ph.querySelectorAll(".t16g-dlg").forEach(function(x){x.remove()});""');
    await R('pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);""'); await W(800);
    tilt[s].sheet = await rotOf('.ts-sheet'); tilt[s].row = await rotOf('.ts-sheet .ts-btn');
  }
  const loose = v => v.length > 0 && v.every(d => Math.abs(d) >= 0.3 && Math.abs(d) <= 2), still = v => v.every(d => Math.abs(d) < 0.01);
  const pl = tilt.playful, pm = tilt.premium;
  // a dialog's buttons straight: their own turn undoes the panel's
  const actsStraight = pl.dlg.length && pl.acts.length && Math.abs(pl.dlg[0] + pl.acts[0]) < 0.01;
  ok('[tilt] Playful: the pointers, the Mini and a dialog\'s panel tilted 0.3-2 degrees, its buttons straight; the bar, the sheet and its buttons never; Premium: nothing tilts',
    loose(pl.ptr) && loose(pl.mini) && loose(pl.dlg) && actsStraight && still(pl.bar) && still(pl.sheet) && still(pl.row) && Object.values(pm).every(still), tilt);
  tsec('tilt');

  // ---------- [shine] ----------
  const sh = {};
  await bar(p, 'theme', 'playful');
  for (const m of ['light', 'dark']) {
    await bar(p, 'mode', m);
    await R('kitSpecOpen("a");""'); await W(800);
    sh[m] = await J(`(function(){var one=function(sel){var e=[].filter.call(ph.querySelectorAll(sel),function(x){return x.offsetWidth>20&&x.offsetHeight>20})[0];if(!e)return 0;var s=handSpec(e,getComputedStyle(e));if(!s||!s.shine)return 0;var g=handShape(s);return g.svg.indexOf(handPaint(s.shine))>=0?1:0};
      return{pill:one(".ts-btn--lip-under.ts-btn--main"),chip:one(".ts-chip")}})()`);
    await R('kitSpecOpen("b");""'); await W(800);
    sh[m].panel = await R(`(function(){var e=[].filter.call(ph.querySelectorAll(".ts-panel--solid:not(.ts-panel--nested)"),function(x){return x.offsetWidth>20})[0];if(!e)return 0;var s=handSpec(e,getComputedStyle(e));return s&&s.shine&&handShape(s).svg.indexOf(handPaint(s.shine))>=0?1:0})()`);
  }
  ok('[shine] Playful light and dark: the generator paints the shine stroke (--ts-shine) on a lip-under button, a solid panel and a chip',
    ['light', 'dark'].every(m => sh[m].pill && sh[m].panel && sh[m].chip), sh);
  tsec('shine');

  // ---------- [catdot] ----------
  const dots = {};
  for (const s of ['playful', 'premium', 'off']) {
    if (s === 'off') await R('D.app.materials.balloon.catdot="off";renderAll(false);""');
    await bar(p, 'theme', s === 'off' ? 'playful' : s); await bar(p, 'mode', 'light'); await arMini(); await W(400);
    dots[s] = await J(`(function(){var fc=function(e){var cs=getComputedStyle(e),h=cs.getPropertyValue("--hand").trim(),f=cs.getPropertyValue("--hand-face").trim();return h&&h!=="none"&&f&&f!=="auto"?f:cs.backgroundColor};var o={dots:0,ringed:0,cat:0,ptr:0,tints:[],names:0,room:0};ph.querySelectorAll(".ts-pointer").forEach(function(e){if(!e.getClientRects().length)return;o.ptr++;
      var d=e.querySelector(".ts-pointer__dot");if(d&&d.getClientRects().length&&getComputedStyle(d).display!=="none"&&d.offsetWidth>=8){o.dots++;if(/rgb/.test(getComputedStyle(d).boxShadow))o.ringed++;var p=placeById(e.dataset.mainptr),t=document.createElement("i");if(p){t.style.color=c32(wallCat(p).color,1);ph.appendChild(t);if(getComputedStyle(t).color===getComputedStyle(d).backgroundColor)o.cat++;t.remove()}}o.tints.push(fc(e))});
      /* the wall's names: a plate's words start past its dot (their lead over the padding), read from where they landed */
      (WORLD.placed||[]).forEach(function(q){if(q.hidden||q.off||!q.fam||!q.tb)return;o.names++;if((q.tb.x-q.x)/q.px>1.2)o.room++});
      var n=function(v){var c=themeRgba(v)||themeRgbaCss(v);return c?c.slice(0,3).join(","):v};o.tints=o.tints.map(n);o.roleTints=["story","save","guide","media","play"].map(function(k){return n(getComputedStyle(ph).getPropertyValue("--ts-role-"+k).trim())});return o})()`);
  }
  const dp = dots.playful, df = dots.off;
  await R('D.app.materials.balloon.catdot="on";renderAll(false);""');
  ok('[catdot] Playful: each tag tinted by its kind (one of the five role tints) carries its category\'s colour dot, ringed; the wall\'s names make room for theirs; Off: none; Premium keeps its dots',
    dp.ptr >= 2 && dp.dots === dp.ptr && dp.ringed === dp.ptr && dp.cat === dp.ptr && dp.tints.every(t => dp.roleTints.includes(t)) && dp.names >= 1 && dp.room === dp.names &&
    df.ptr >= 2 && df.dots === 0 && df.room === 0 && dots.premium.ptr >= 2 && dots.premium.dots === dots.premium.ptr && dots.premium.room === 0, dots);
  tsec('catdot');

  // ---------- [essentials] ----------
  await bar(p, 'theme', 'playful'); await bar(p, 'mode', 'light');
  await R('ui.tab="app";ui.level=1;ui.stylesPane="style";ui.stylesTab="";ui.op=Object.assign(ui.op||{},{"n:1.2":true,"n:1.2.1":true,"ap:look":true});renderAll(false);""'); await W(500);
  const e0 = await J('{chip:(ed.querySelector("[data-seeing]")||{}).textContent||"",ess:!!ed.querySelector("[data-essentials=balloons]"),u:undoPast.length,v:D.app.materials.balloon.outline}');
  const brush = '#ed [data-essentials] [data-set="@D.app.materials.balloon.outline"][data-v="brush"]';
  if (await p.locator(brush).count()) { await p.locator(brush).first().scrollIntoViewIfNeeded(); await p.click(brush); await W(500) }
  const e1 = await J('{v:D.app.materials.balloon.outline,u:undoPast.length,cls:handLine().lo===HAND_KINDS.brush.lo}');
  await R('ui.stylesPane="materials";ui.op=Object.assign(ui.op||{},{"ap:mat:balloon":true});renderAll(false);""'); await W(400);
  const e2 = await J('(function(){var b=ed.querySelector(\'[data-fo="ap:mat:balloon"] [data-set="@D.app.materials.balloon.outline"][data-v="brush"]\');return!!b&&(b.classList.contains("on")||b.getAttribute("aria-pressed")==="true"||b.getAttribute("aria-checked")==="true")})()');
  await R('undo();""'); await W(300); const e3 = await R('D.app.materials.balloon.outline');
  await R('ui.stylesPane="style";renderAll(false);""'); await W(300);
  await p.click('#ed [data-edmode="dark"]'); await W(600); const chipDark = await R('(ed.querySelector("[data-seeing]")||{}).textContent||""');
  await bar(p, 'theme', 'premium'); await bar(p, 'mode', 'light'); await R('ui.stylesPane="style";ui.stylesTab="";renderAll(false);""'); await W(400);
  const eg = await J('{ess:!!ed.querySelector("[data-essentials=glass]"),op:!!ed.querySelector(\'[data-essentials] [data-num="@D.app.theme.glassOpacity"]\'),chip:(ed.querySelector("[data-seeing]")||{}).textContent||""}');
  ok('[essentials] 1.2.1 Style essentials: on Balloons its Line › Brush (a real click) writes Materials › Balloon\'s outline (1.2.10 shows Brush) in one Undo step, Undo puts Hand-drawn back; the chip says Balloons · Light, then Dark; on Glass the opacity row',
    e0.ess && /Showing: Balloons · Light/.test(e0.chip) && e0.v === 'hand' && e1.v === 'brush' && e1.u === e0.u + 1 && e1.cls && e2 && e3 === 'hand' && /Balloons · Dark/.test(chipDark) && eg.ess && eg.op && /Glass · Light/.test(eg.chip), { e0, e1, e2, e3, chipDark, eg });
  tsec('essentials');

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL (error) ' + e.message); process.exit(1) });
