// test15y (Playwright + the installed Edge, about 1.5 min): node tests/test15y.js -> PASS/FAIL per check. Round V1c (the developer's notes on
// V1b): by real taps where the visitor taps.
// [icons]  AR = the cube in its corner brackets with "AR", 3D = the cube on three axis arrows with "3D": the AR button draws ar (round V1e: in every state; the state glyphs gone), On tap's 3D
//          and the 3D viewer's action draw model3d; each AR state its own glyph (never colour alone).
// [dots]   each status's dot is its --ts-dot-* token (green, orange, red, dark red, grey) and 3:1 on its solid ring. Round V1e: never colour
//          alone: ok filled and pulsing, looking half-filled turning, limited half-filled still, lost with ! blinking, error with x, off a
//          hollow grey ring; still under Reduce Motion and Calm; --ts-status-dot wide, clear of the AR cube's corner bracket.
// [open]   a button that opens a panel shows it: the AR button with its panel, the AI button with its menu lift and
//          wear a halo outside them (an accent ring outside a gap), never the outline; closed, they are back.
// [panel]  a tap on the AR button opens the AR status panel out of it: the state's head, Camera, Tracking, Connection (read from the network
//          and the packs: offline and the visit pack shown), Use the wall's photo, Find the wall again, Settings › AR; the camera refused:
//          Open settings; Find the wall again: Relocalising, then the lock; Settings › AR: Settings at its group; a tap on the wall folds it.
//          Its Editor rows: The state's words only, Connection off, Find the wall again off.
// [azu]    the AI button alone in the bar's middle, the mascot apart; a tap on either opens the same AI panel, growing out of the tapped one;
//          no "hey" poke; the mascot dropped on the AI button rests in it, a drag out of it brings him out; Settings › Azu's place › In ✦.
// [mini]   a tour with the card minimised keeps one AI button after many redraws (no hidden copies left).
// [one-azu] round V1d: one Azu shown in every state (the wall, the Mini, a tour at Half and minimised after 8 redraws, the AR panel, the AI
//          panel from the button and from him, resting in the AI button).
// [sheet]  round V1d: with the Mini, Azu's home stands above it (his box clear of it) and comes back once it closes; no wall name
//          shows under it (a place under it hides its name); a phone held sideways keeps the AI button and Azu with the Mini. Round V1e: no
//          marker under it either (its touch box), on a phone and a tablet held up.
// [tabs]   round V1d: the Tab bar: every tab shows its word, the chosen Wall too, in the four formats.
// [ink]    the contrast checker counts the icons (their own aria-hidden no reason), the empty fields' placeholders and the wall's
//          labels (the world's canvas lets taps through: asked with taps on for that moment).
// MUTATE=1: Too dark shows a green dot, the open state the old inset ring, the panel without Connection, the mascot back inside the AI
//   button's group (the listener keeps its own reference: [azu] stays green, open item), fabLayer leaving the old copies: [dots], [open],
//   [panel], [mini] go red. Round V1d: the tour's figure shown with the Mini, no bottom sheet seen by Azu's home or the names, the
//   Wall tab's word hidden: [one-azu], [sheet], [tabs] go red. MUTATE=v1e: one dot shape for every status, markers drawn under the Mini:
//   [dots], [sheet] go red.
const { chromium, labUrl } = require('./pw');
const MUT = !!process.env.MUTATE && process.env.MUTATE !== 'v1e', MUTE = process.env.MUTATE === 'v1e';
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  const base = (dev, st, md) => 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15y")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;P.prefs.azuTip=true;D.guidance.on=false;D.app.welcome.on=false;D.card.hints.on=false;ui.fbx.consent=false;fbConsentDraw();' +
    'P.profile.theme="' + (st || 'premium') + '";P.profile.mode="' + (md || 'light') + '";P.profile.motion="reduced";emit("profileChanged","t15y");' +
    'G.gd.camPerm="allowed";G.gd.camLater=false;LAB.noCamera=false;LAB.noAR=false;LAB.phone.net=null;P.packs.full="none";P.prefs.arOff=false;P.prefs.azuHome=null;ui.arPop=null;if(G.on)stopTour();wtEnd();cwOff();closeOverlays();if(ui.tap)tapClose(true);setWall("lisbon");' +
    'clearTimeout(LAB.ar.tm);clearTimeout(LAB.ar.st);LAB.ar.dev="tracking";LAB.ar.lockAt=-1e9;camTurn(0,0,0);deviceTo("' + (dev || 'phone_p') + '");goScreen("main",{stop:"closed"});renderAll(false);';
  const tap = async sel => { const l = p.locator(sel + ' >> visible=true').first(); try { await l.click({ timeout: 8000 }) } catch (e) { throw new Error('tap ' + sel + ': ' + String(e.message).slice(0, 160)) } await W(350) };
  if (MUT) {
    await R('AR_DOT.dark="ok";D.app.main.arPanel.net=false;var st=document.createElement("style");st.textContent=".ts-app .ts-ibtn.ts-ibtn--open .ts-ibtn__disc,.ts-app .gbtn.gbtn--open{translate:none!important;box-shadow:inset 0 0 0 2px var(--ts-accent)!important}";document.head.appendChild(st);' +
      'azHomePlace=function(){};var fl=fabLayer;fabLayer=function(){var k=[].slice.call(ph.querySelectorAll(".gbtn-wrap.gb-mintour"));fl();k.forEach(function(x){if(!x.isConnected){x.style.display="none";ph.appendChild(x)}})};""');
    console.log('MUTATION: Too dark green, the inset ring, no Connection, the mascot inside the group, copies left');
    await R('var st2=document.createElement("style");st2.textContent=".ph.card-min .mascot{display:block!important}.mn-bar--tabs .ts-navbar__item--on .ts-navbar__label{display:none!important}";document.head.appendChild(st2);wallSheetTop=function(){return null};""');
    console.log('MUTATION (V1d): the tour figure with the Mini, no bottom sheet, the Wall tab without its word');
  }
  if (MUTE) { await R('statusDotHtml=function(st){return\'<i class="ts-ibtn__dot ts-ibtn__dot--\'+st+\'" aria-hidden="true"></i>\'};var st=document.createElement("style");st.textContent=".ts-app .ts-ibtn__dot{animation:none!important}";document.head.appendChild(st);wallUnderSheet=function(){return false};""');
    console.log('MUTATION (V1e): one dot shape, still, markers under the Mini') }
  // ---------- [icons] ----------
  await R(base());
  const ic = await J('(function(){var g=function(k){return UI_ICONS[k]||""};return{ar:/M2 6V2h4/.test(g("ar"))&&(g("ar").match(/ts-icon__fine/g)||[]).length===2,m3:/M12 6V1\\.8/.test(g("model3d")),' +
    'act:ACTION.model_screen.icon,ontap:D.app.onTap.media.filter(function(m){return m.action==="model_screen"})[0].icon,gone:["ar-look","ar-alert","ar-lost","ar-off","ar-error"].filter(function(k){return k in UI_ICONS}).length,btn:/M2 6V2h4/.test(arBtnHtml())}})()').catch(e => ({ err: String(e) }));
  ok('[icons] AR = brackets, cube, "AR" (fine letters); 3D = cube, axis arrows; the 3D viewer\'s action draws model3d; the AR button the cube, the state glyphs gone (V1e)', ic.ar && ic.m3 && ic.act === 'model3d' && ic.ontap === 'model3d' && ic.gone === 0 && ic.btn, ic);
  // On tap's media: the 3D button's glyph on the phone
  await R(base() + 'appTapDemo(0);""'); await W(900);
  const tap3 = await J('(function(){var b=ph.querySelector(\'[data-tap-act="model_screen"],[data-act="model_screen"],[data-tapgo="model_screen"]\');return b?/M12 6V1\\.8/.test(b.innerHTML):null})()');
  ok('[icons] On tap\'s 3D button draws the 3D model glyph (where On tap shows it)', tap3 !== false, tap3);
  tsec('icons');
  // ---------- [dots] ----------
  const dots = {}; const DEV = { ok: '', look: 'arSet("finding");', limited: 'arSet("dark");', gone: 'arSet("nowall");', error: 'arSet("camoff");', off: 'LAB.noAR=true;' };
  for (const k of Object.keys(DEV)) {
    await R(base() + DEV[k] + 'ui.arPop=null;renderPhone(false);""'); await W(200);
    dots[k] = await J('(function(){var d=ph.querySelector(\'[data-ar="btn"] .ts-ibtn__dot\');if(!d)return null;var c=dsInkRgba(getComputedStyle(d).backgroundColor),ring=dsInkRgba(themeVar("--ts-dot-ring")),tok=dsInkRgba(themeVar("--ts-dot-' + (k === 'look' || k === 'limited' ? 'look' : k === 'gone' ? 'lost' : k) + '"));' +
      'var cs=getComputedStyle(d),h=d.querySelector(".ts-ibtn__dot-half"),bc=dsInkRgba(cs.borderTopColor),fill=h?dsInkRgba(getComputedStyle(h).backgroundColor):(parseFloat(cs.borderTopWidth)>0?bc:c);' +
      'var tc=dsInkRgba(themeVar("--ts-dot-' + (k === 'look' || k === 'limited' ? 'look' : k === 'gone' ? 'lost' : k) + '"));' +
      'return{st:d.className.replace("ts-ibtn__dot ts-ibtn__dot--",""),tok:Math.abs(fill[0]-tc[0])+Math.abs(fill[1]-tc[1])+Math.abs(fill[2]-tc[2])<4,ratio:Math.round(dsInkRatio(fill,ring)*100)/100,' +
      'shape:(h?"half":parseFloat(cs.borderTopWidth)>0?"ring":"fill")+(d.querySelector(".ts-ibtn__dot-mark")?"+"+(d.querySelector(".ts-ibtn__dot-mark").querySelector("path").getAttribute("d").indexOf("l")>=0?"x":"!"):""),w:Math.round(phRect(d).w)}})()');
  }
  const dbad = Object.keys(DEV).filter(k => !dots[k] || dots[k].st !== (k === 'limited' ? 'limited' : k) || !dots[k].tok || dots[k].ratio < 3);
  // round V1e: the shapes and marks, the motions (full motion; Reduce Motion and Calm still), the size, the bracket clear
  const SHAPE = { ok: 'fill', look: 'half', limited: 'half', gone: 'fill+!', error: 'fill+x', off: 'ring' };
  const mo = {};
  for (const [k, code] of [['ok', ''], ['look', 'arSet("finding");'], ['gone', 'arSet("nowall");'], ['limited', 'arSet("dark");']]) for (const lv of ['full', 'reduced', 'calm']) {
    await R(base() + code + 'P.profile.motion="' + (lv === 'calm' ? 'full' : lv) + '";emit("profileChanged","t15y");' + (lv === 'calm' ? 'ph.classList.add("ts-motion-calm");' : '') + 'ui.arPop=null;renderPhone(false);' + (lv === 'calm' ? 'ph.classList.remove("ts-motion-follow");ph.classList.add("ts-motion-calm");' : '') + '""'); await W(150);
    mo[k + '_' + lv] = await J('(function(){var d=ph.querySelector(\'[data-ar="btn"] .ts-ibtn__dot\');return getComputedStyle(d).animationName})()') }
  await R(base() + 'ui.arPop=null;renderPhone(false);""');
  const clear = await J('(function(){var b=ph.querySelector(\'[data-ar="btn"]\'),sv=b.querySelector(".ts-ibtn__disc > svg"),d=b.querySelector(".ts-ibtn__dot"),sr=phRect(sv),dr=phRect(d),u=sr.w/24,sw=parseFloat(getComputedStyle(sv.querySelector("path")).strokeWidth)||2,ring=2*parseFloat(themeVar("--ts-line-width"));' +
    'var cx=dr.l+dr.w/2,cy=dr.t+dr.h/2,px=sr.l+22*u,py=sr.t+2*u;return{gap:Math.round((Math.hypot(cx-px,cy-py)-dr.w/2-ring-sw*u/2)*10)/10,w:Math.round(dr.w),tok:parseFloat(themeVar("--ts-status-dot"))}})()');
  const sbad = Object.keys(SHAPE).filter(k => !dots[k] || dots[k].shape !== SHAPE[k] || dots[k].w !== clear.tok);
  const mbad = Object.keys(mo).filter(k => { const lv = k.split('_')[1], st = k.split('_')[0], want = lv !== 'full' || st === 'limited' ? 'none' : { ok: 'tsDotPulse', look: 'tsDotTurn', gone: 'tsDotBlink' }[st]; return mo[k] !== want });
  ok('[dots] round V1e: never colour alone: ok filled, looking and limited half-filled, lost with !, error with x, off a hollow ring, each --ts-status-dot wide; ok pulses, looking turns, lost blinks (limited still), all still under Reduce Motion and Calm; the dot clear of the AR cube\'s corner bracket',
    !sbad.length && !mbad.length && clear.gap >= 1, { sbad, mbad, dots, mo, clear });
  ok('[dots] ok green, looking and limited orange, lost red, error dark red, off grey: each its token, 3:1 on its ring', !dbad.length, { dbad, dots });
  tsec('dots');
  // ---------- [open] ----------
  const openOf = sel => J('(function(){var e=ph.querySelector(' + JSON.stringify(sel) + ');if(!e)return null;var cs=getComputedStyle(e),t=cs.translate;return{lift:t!=="none"&&parseFloat(t.split(" ")[1]||"0")<0,halo:/rgb/.test(cs.boxShadow)&&cs.boxShadow.indexOf("inset")<0&&(cs.boxShadow.match(/rgb/g)||[]).length>=2}})()');
  await R(base()); await tap('#ph [data-ar="btn"]'); await W(300);
  const oAr = await openOf('[data-ar="btn"] .ts-ibtn__disc');
  await tap('#ph [data-ar="btn"]'); await W(500); const cAr = await openOf('[data-ar="btn"] .ts-ibtn__disc');
  await R(base()); await tap('#ph .gbtn-wrap.onwall .gbtn'); await W(300); const oAi = await openOf('.gbtn-wrap.onwall .gbtn');
  // (the gear's Settings is a full sheet over the wall: the top row is not drawn under it, nothing to mark)
  ok('[open] the AR button with its panel, the AI button with its menu: lifted, a halo outside; closed: back', oAr && oAr.lift && oAr.halo && cAr && !cAr.lift && oAi && oAi.lift && oAi.halo, { oAr, cAr, oAi });
  tsec('open');
  // ---------- [panel] ----------
  await R(base()); await tap('#ph [data-ar="btn"]'); await W(500);
  const pn = await J('(function(){var p=ph.querySelector(".ar-pop .ar-panel"),b=ph.querySelector(\'[data-ar="btn"]\');if(!p)return null;var pop=p.closest(".ar-pop");pop.getAnimations().forEach(function(a){a.finish()});var pr=pop.getBoundingClientRect(),br=b.getBoundingClientRect(),o=getComputedStyle(pop).transformOrigin.split(" ").map(parseFloat),ox=pr.left+o[0],oy=pr.top+o[1];' +
    'var rows=[].map.call(p.querySelectorAll(".ts-row"),function(r){return r.textContent.trim().replace(/\\s+/g," ")});return{head:(p.querySelector(".ar-panel__words b")||{}).textContent,rows:rows,from:ox>=br.left-2&&ox<=br.right+2&&oy>=br.top-2&&oy<=br.bottom+2,' +
    'one:[].every.call(p.querySelectorAll(".ts-row"),function(r){return r.getBoundingClientRect().height<=parseFloat(themeVar("--ts-touch-target"))*1.5}),inBar:p.getBoundingClientRect().bottom<=ph.querySelector(".mn-bar .ts-navbar").getBoundingClientRect().top+1}})()');
  const has = (w) => pn && pn.rows.some(r => r.indexOf(w) >= 0);
  ok('[panel] a tap opens "AR status" out of the button: the state, Camera, Tracking, Connection, Visit with the wall photo, no AR, Find the wall again, Settings › AR; one line a row, above the bar', pn && pn.from && pn.one && pn.inBar && /found/i.test(pn.head || '') && ['Camera', 'Tracking', 'Connection', "Visit with the wall photo, no AR", 'Find the wall again', 'Settings › AR'].every(has), pn);
  await R(base() + 'LAB.phone.net="offline";P.packs.full="done";renderPhone(false);""'); await tap('#ph [data-ar="btn"]');
  const net = await J('(function(){var r=[].filter.call(ph.querySelectorAll(".ar-panel .ts-row"),function(x){return/Connection/.test(x.textContent)})[0];return r?r.textContent:null})()');
  ok('[panel] Connection reads the network and the packs (offline, the visit on the phone)', net && /Offline/.test(net) && /visit on your phone/.test(net), net);
  await R(base() + 'arSet("camoff");ui.arPop=null;renderPhone(false);""'); await tap('#ph [data-ar="btn"]');
  const ref = await J('({open:!!ph.querySelector(\'.ar-panel [data-ar="phoneset"]\'),st:(ph.querySelector(".ar-panel__words b")||{}).textContent,dot:(ph.querySelector(".ar-panel__st .ts-ibtn__dot")||{}).className})');
  await tap('#ph .ar-panel [data-ar="phoneset"]'); await W(300); const refAfter = await J('arNow()');
  ok('[panel] the camera refused: Open settings (the error\'s dark red dot); pressed: the camera back, finding the wall again', ref.open && /error/.test(ref.dot || '') && refAfter === 'reloc', [ref, refAfter]);
  await R(base() + 'AR_RULES.start_ms=600;""'); await tap('#ph [data-ar="btn"]'); await tap('#ph .ar-panel [data-ar="again"]');
  const ag1 = await J('arNow()'); await W(900); const ag2 = await J('LAB.ar.dev'); await R('AR_RULES.start_ms=1800;""');
  ok('[panel] Find the wall again: Relocalising, then the lock', ag1 === 'reloc' && ag2 === 'tracking', [ag1, ag2]);
  await R(base()); await tap('#ph [data-ar="btn"]'); await tap('#ph .ar-panel [data-ar="settings"]'); await W(300);
  const set = await J('(function(){var v=ph.querySelector(".vset"),g=v&&v.querySelector(".var");return{open:overlayOn("settings"),grp:!!g,seen:!!g&&g.getBoundingClientRect().top>=(v.querySelector("[class*=ts-sheet__head]")||v).getBoundingClientRect().bottom-1&&g.getBoundingClientRect().bottom<=v.getBoundingClientRect().bottom+1}})()');
  ok('[panel] Settings › AR: Settings opened at its AR group (the visitor\'s camera ‖ the wall\'s photo)', set.open && set.grp && set.seen, set);
  await R(base()); await tap('#ph [data-ar="btn"]'); await W(300);
  await p.mouse.click(...(await p.evaluate(() => { const r = document.querySelector('#ph').getBoundingClientRect(); return [r.left + r.width * 0.3, r.top + r.height * 0.74] }))); await W(500);
  const fold = await J('({pop:!!ph.querySelector(".ar-pop:not(.ar-pop--out) .ar-panel"),open:!!(ui.arPop&&ui.arPop.asked&&!ui.arPop.fold)})');
  ok('[panel] a tap on the wall folds it back into the button', !fold.pop && !fold.open, fold);
  // its Editor rows by their values
  const rowsEff = await J('(function(){var r={},q=function(){ui.arPop={id:arNow(),t0:0,asked:true};var h=arPanelWords()[0];ui.arPop=null;return h};D.app.main.arPanel.form="state";r.state=q().indexOf("ar-panel")<0;D.app.main.arPanel.form="status";' +
    'D.app.main.arPanel.net=false;r.net=q().indexOf(TXT("ar_row_net"))<0;D.app.main.arPanel.net=true;D.app.main.arPanel.again=false;r.again=q().indexOf("data-ar=\\"again\\"")<0;D.app.main.arPanel.again=true;return r})()');
  ok('[panel] its rows: The state\'s words only, Connection off, Find the wall again off each change the panel', rowsEff.state && rowsEff.net && rowsEff.again, rowsEff);
  tsec('panel');
  // ---------- [azu] ----------
  await R(base()); await W(400);
  const az0 = await J('(function(){var w=ph.querySelector(".gbtn-wrap.onwall"),a=ph.querySelector(".azfab");return{inWrap:!!(w&&a&&w.contains(a)),free:!!(a&&a.classList.contains("az-free")),kids:w?w.children.length:-1,poke:POKES.indexOf("hey")}})()');
  ok('[azu] the AI button alone in the bar\'s middle, the mascot apart; no "hey" poke', az0.kids === 1 && !az0.inWrap && az0.free && az0.poke < 0, az0);
  await tap('#ph .azfab.az-free'); await W(450);
  const fromAz = await J('(function(){var m=ph.querySelector(".gbmenu"),a=ph.querySelector(".azfab.az-free");if(!m||!a)return{m:!!m};var o=m.style.transformOrigin.split(" ").map(parseFloat),mr=m.getBoundingClientRect(),ar=a.getBoundingClientRect(),k=mr.width/m.offsetWidth||1;var ox=mr.left+o[0]*k,oy=mr.top+o[1]*k;return{m:true,rows:m.querySelectorAll(".ts-row").length,near:ox>=ar.left-4&&ox<=ar.right+4&&oy>=ar.top-4&&oy<=ar.bottom+4,from:G.gb.from,inside:mr.top>=ph.getBoundingClientRect().top-1}})()');
  await R('gbMenu(false)'); await W(200); await tap('#ph .gbtn-wrap.onwall .gbtn'); await W(450);
  const fromBtn = await J('(function(){var m=ph.querySelector(".gbmenu"),g=ph.querySelector(".gbtn-wrap.onwall .gbtn");if(!m)return{m:false};var o=m.style.transformOrigin.split(" ").map(parseFloat),mr=m.getBoundingClientRect(),gr=g.getBoundingClientRect(),k=mr.width/m.offsetWidth||1,ox=mr.left+o[0]*k,oy=mr.top+o[1]*k;return{m:true,rows:m.querySelectorAll(".ts-row").length,near:ox>=gr.left-4&&ox<=gr.right+4&&oy>=gr.top-4&&oy<=gr.bottom+4,from:G.gb.from}})()');
  ok('[azu] a tap on the mascot or on the AI button opens the same AI panel, growing out of the one tapped', fromAz.m && fromBtn.m && fromAz.rows === fromBtn.rows && fromAz.near && fromBtn.near && fromAz.from === 'azu' && fromBtn.from === 'btn' && fromAz.inside, { fromAz, fromBtn });
  await R('gbMenu(false)'); await W(200);
  // the drop on the AI button: he jumps in and rests there; a drag out brings him out
  const dragTo = async (from, to) => { await p.mouse.move(from[0], from[1]); await p.mouse.down(); for (let i = 1; i <= 8; i++) await p.mouse.move(from[0] + (to[0] - from[0]) * i / 8, from[1] + (to[1] - from[1]) * i / 8); await p.mouse.up(); await W(900) };
  const ctr = sel => p.evaluate(s => { const e = document.querySelector('#ph ' + s); if (!e) return null; const r = e.getBoundingClientRect(); return [r.left + r.width / 2, r.top + r.height / 2] }, sel);
  const a0 = await ctr('.azfab.az-free'), g0 = await ctr('.gbtn-wrap.onwall .gbtn');
  if (!a0 || !g0) console.log('DIAG ' + JSON.stringify([a0, g0, await J('({az:[].map.call(ph.querySelectorAll(".azfab"),function(a){return a.className}),w:[].map.call(ph.querySelectorAll(".gbtn-wrap"),function(a){return a.className}),menu:overlayOn("menu"),view:ui.view,stop:ui.stop})')]));
  await dragTo(a0, g0);
  const rest = await J('({rest:!!ph.querySelector(".gbtn.gb-rest .azstill"),free:!!ph.querySelector(".azfab"),home:P.prefs.azuHome})');
  const g = await ctr('.gbtn.gb-rest'); if (g) await dragTo(g, [g[0] - 160, g[1] - 200]);
  const out = await J('({rest:!!ph.querySelector(".gbtn.gb-rest"),free:!!ph.querySelector(".azfab.az-free"),side:P.prefs.azuHome&&P.prefs.azuHome.side})');
  ok('[azu] dropped on the AI button he rests in it (no mascot on the wall); a drag out of it brings him back to an edge', rest.rest && !rest.free && out.free && !out.rest && out.side !== 'btn', { rest, out });
  await R('openOverlay("settings");renderPhone(true);""'); await W(300); await tap('#ph .vazusel [data-azhome="azu|fab"]'); await W(300);
  const st = await J('({home:P.prefs.azuHome,rest:!!ph.querySelector(".gbtn.gb-rest")})'); await R('closeOverlays();renderPhone(false);""'); await W(300);
  const st2 = await J('!!ph.querySelector(".gbtn.gb-rest")');
  ok('[azu] Settings › Azu\'s place › In ✦: he rests in the AI button', st.home && st.home.side === 'btn' && st2, [st, st2]);
  tsec('azu');
  // ---------- [mini] ----------
  await R(base() + 'pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);startTour();""'); await W(1600);
  await R('var m=null;[].forEach.call(ph.querySelectorAll(\'[data-act="cardmin"]\'),function(b){var t=b.closest(".ts-topbar");if(b.getClientRects().length&&(!t||getComputedStyle(t).visibility!=="hidden"))m=m||b});if(m)m.click();""'); await W(900);
  for (let i = 0; i < 8; i++) { await R('renderPhone(false);fabLayer();""'); await W(80) }
  const mini = await J('(function(){var w=[].map.call(ph.querySelectorAll(".gbtn-wrap"),function(x){return{cls:x.className,shown:x.getClientRects().length>0&&getComputedStyle(x).display!=="none"}});return{min:!!ph.querySelector(".cmini"),on:G.on,w:w}})()');
  ok('[mini] a tour with the card minimised: one AI button after 8 redraws, shown in the bar (no hidden copies)', mini.min && mini.on && mini.w.length === 1 && mini.w[0].shown, mini);
  await R('if(G.on)stopTour();""');
  tsec('mini');
  // ---------- [one-azu] ----------
  const MINC = 'var m=null;[].forEach.call(ph.querySelectorAll(\'[data-act="cardmin"]\'),function(b){var t=b.closest(".ts-topbar");if(b.getClientRects().length&&(!t||getComputedStyle(t).visibility!=="hidden"))m=m||b});if(m)m.click();""';
  const AZN = 'JSON.stringify([].filter.call(ph.querySelectorAll(".azfab,.mascot,.azwalker,.st-guide,.azpeek-in,.gbtn.gb-rest"),function(e){if(!e.getClientRects().length)return false;for(var x=e;x&&x!==ph;x=x.parentElement){var c=getComputedStyle(x);if(c.display==="none"||c.visibility==="hidden"||+c.opacity<0.05)return false}return true}).map(function(e){return String(e.className).split(" ")[0]}))';
  const OPEN = 'pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);';
  const azs = {};
  const azAt = async (k, code, wait, then) => { await R(base() + code + '""'); await W(wait || 600); if (then) { await R(then); await W(900) } azs[k] = JSON.parse(await R(AZN)) };
  await azAt('wall', '');
  await azAt('mini', OPEN, 900, MINC);
  await azAt('tour half', OPEN + 'startTour();', 1600);
  await R(MINC); await W(900); for (let i = 0; i < 8; i++) { await R('renderPhone(false);fabLayer();""'); await W(80) } azs['tour mini x8'] = JSON.parse(await R(AZN)); await R('if(G.on)stopTour();""');
  await azAt('AR panel', 'var b=ph.querySelector(\'[data-ar="btn"]\');if(b)b.click();', 700);
  await azAt('AI panel (button)', 'var g=ph.querySelector(".gbtn-wrap.onwall .gbtn");if(g)g.click();', 700);
  await azAt('AI panel (Azu)', 'azuTapDo(azuTapAct());', 700);
  await azAt('resting in the AI button', 'P.prefs.azuHome={side:"btn"};renderPhone(false);', 700);
  ok('[one-azu] one Azu shown in every state (wall, Mini, tour at Half, tour minimised after 8 redraws, AR panel, AI panel x2, resting)', Object.keys(azs).length === 8 && Object.values(azs).every(v => v.length === 1), azs);
  tsec('one-azu');
  // ---------- [sheet] ----------
  const SH = 'JSON.stringify((function(){var az=ph.querySelector(".azfab.az-free"),mi=ph.querySelector(".cmini"),A=az&&az.getClientRects().length?phRect(az):null,M=mi?phRect(mi):null;' +
    'return{a:A&&[Math.round(A.l),Math.round(A.t),Math.round(A.w),Math.round(A.h)],m:M&&[Math.round(M.l),Math.round(M.t),Math.round(M.w),Math.round(M.h)],gb:!!ph.querySelector(".gbtn-wrap.onwall .gbtn"),' +
    'clash:!!(A&&M&&A.l<M.l+M.w&&A.l+A.w>M.l&&A.t<M.t+M.h&&A.t+A.h>M.t),under:M?(WORLD.placed||[]).filter(function(L){return!L.hidden&&L.y+L.h>M.t&&L.y<M.t+M.h&&L.x+L.w>M.l&&L.x<M.l+M.w}).map(function(L){return L.text}):[]}})())';
  const sh = {};
  await R(base()); await W(500); sh.before = JSON.parse(await R(SH));
  await R(base() + OPEN + '""'); await W(900); await R(MINC); await W(900); sh.mini = JSON.parse(await R(SH));
  const MK = 'JSON.stringify((function(){var M=phRect(ph.querySelector(".cmini")),r=Math.max(22,parseFloat(themeVar("--ts-touch-target"))/2),drawn=[],under=[];D.wall.pois.forEach(function(p){if(!scopeShown(p,scopeNow()))return;var P=worldToScreen(p.pos.x,p.pos.y),u=P.x+r>M.l&&P.x-r<M.l+M.w&&P.y+r>M.t&&P.y-r<M.t+M.h;if(u)under.push(p.id);if(u&&firstAnswer("world.placeMarker",p)!=="hide")drawn.push(p.id)});return{under:under,drawn:drawn}})())';
  sh.mk = JSON.parse(await R(MK));
  await R('var c=ph.querySelector(\'[data-cmini="close"]\');if(c)c.click();""'); await W(900); sh.after = JSON.parse(await R(SH));
  // round V1e: a tablet held up, the wall turned so a marker stands under the Mini (the crown met its top edge)
  await R(base('tablet_p') + OPEN + '""'); await W(900); await R(MINC); await W(900); sh.mkTab = JSON.parse(await R(MK));
  // a phone held sideways: the Mini at the leading foot, the rail keeps the AI button, Azu clear of the Mini
  await R(base('phone_l') + OPEN + '""'); await W(900); await R(MINC); await W(900); sh.land = JSON.parse(await R(SH));
  ok('[sheet] with the Mini Azu stands above it (clear of it) and is back at his height once it closes; no wall name under it; sideways the AI button and Azu stay',
    sh.mini.m && sh.mini.a && !sh.mini.clash && sh.mini.a[1] + sh.mini.a[3] <= sh.mini.m[1] && sh.after.a && sh.before.a && sh.after.a[1] === sh.before.a[1] && sh.mini.a[1] < sh.before.a[1] &&
    !sh.mini.under.length && sh.land.m && sh.land.gb && sh.land.a && !sh.land.clash && !sh.land.under.length, sh);
  ok('[sheet] round V1e: no marker drawn under the Mini (its touch box), on a phone and a tablet held up (at least one place stands under it)', sh.mk.under.length + sh.mkTab.under.length > 0 && !sh.mk.drawn.length && !sh.mkTab.drawn.length, { mk: sh.mk, mkTab: sh.mkTab });
  tsec('sheet');
  // ---------- [tabs] ----------
  const tb = {};
  await R('D.app.main.bar.form=scopeFull("D.app.main.bar.form",function(){return"tabs"});""');
  for (const f of ['phone_p', 'phone_l', 'tablet_p', 'tablet_l']) { await R(base(f)); await W(500);
    tb[f] = JSON.parse(await R('JSON.stringify([].map.call(ph.querySelectorAll(".mn-bar .ts-navbar__item:not([data-navsec=menu])"),function(i){var l=i.querySelector(".ts-navbar__label");return l&&l.getClientRects().length&&getComputedStyle(l).display!=="none"?l.textContent:""}))')) }
  await R('D.app.main.bar.form=scopeFull("D.app.main.bar.form",function(){return"dock"});renderPhone(false);""');
  ok('[tabs] the Tab bar: every tab shows its word (Wall, Explore, You), in the four formats', Object.values(tb).every(v => v.length >= 3 && v.every(Boolean) && v[0] === 'Wall'), tb);
  tsec('tabs');
  // ---------- [ink] ----------
  await R(base()); await W(500);
  const ink = await J('(function(){var P=dsInkParts();return{icons:P.filter(function(x){return x.kind==="icon"}).length,ph:P.filter(function(x){return/^placeholder/.test(x.what)}).length,labels:P.filter(function(x){return/^wall label/.test(x.what)}).length}})()');
  ok('[ink] the contrast checker counts the icons, the search\'s placeholder and the wall\'s labels', ink.icons >= 4 && ink.ph >= 1 && ink.labels >= 1, ink);
  tsec('ink');
  } catch (e) { fails++; console.log('FAIL crashed: ' + (e && e.stack || e)); }
  ok('no page errors', !errs.length, errs.slice(0, 5));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
