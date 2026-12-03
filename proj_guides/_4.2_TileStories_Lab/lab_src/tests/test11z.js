// test11z (Playwright + the installed Edge): node tests/test11z.js -> PASS/FAIL per check. Merge round P5.0: Compare (media/compare.js:
// B's Before / After and W's Then & now as one component, two sources, inline and full screen), the gallery (media/gallery.js: Peek strip,
// One at a time, the viewer), On tap's media buttons (world/on-tap.js), and call 57's ride-alongs: Start on a later launch, Settings ›
// Sound and motion's two switches, the first pages' foldout on App › 1.3 › Onboarding. Real clicks, drags and swipes wherever there is a screen.
// [compare] the wipe's rule holds 0.02-0.98; a real drag moves the wipe inline (the card's Before and After block) and full screen (its ⤢),
//           stopping at 0.02 and 0.98, with both sources (Two pictures; The tiles on the wall), Then's box as wide as the wipe, no
//           clip-path; B's former Before / After (.ba, [data-ba]) is gone.
// [gallery] the card's Gallery opens as a Peek strip (the next picture peeking at the edge); One at a time pages by a real swipe (and a
//           tap opens the viewer at that picture); the viewer pages by a real swipe.
// [ontap]   On tap on the Ribeira Palace's place: Media (a real click) opens its chooser, Then & now and Gallery round buttons in it
//           (round M2); a real click on each opens its full-screen host (Compare; the viewer with the place's pictures), the close goes
//           back to the wall; a place with no Before and After block offers no Then & now; App › 1.3 › On tap › Media without Gallery
//           leaves it out.
// [start]   a first run shows Start with its button; a later launch shows Start with no button and it hands over to the wall by itself.
// [sound]   Settings › Sound and motion shows Sounds and Vibration (App › 1.4's channels On); a real tap on each turns off its channel of
//           feedback() and only that one.
// [onb]     the first pages' foldout is on App › 1.3 › Onboarding; Guide › 7.4 has none of it, only its link, which goes there.
// MUTATE=1 (or a list: compare, gallery, ontap, start, sound, onb): the wipe unclamped; a swipe never turns; On tap with no media row;
//   Start always with its button; the switches ignored; the first pages placed back on 7.4.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['compare', 'gallery', 'ontap', 'start', 'sound', 'onb'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse), T0 = Date.now();
  await R('D.app.welcome.on=false;""'); // round P10.4: Start the app is followed by the wall's welcome (world/wall-welcome.js); this file tests the guidance's own start, whose first words are the Opening message with the welcome Off
  if (MUT.includes('compare')) { await R('compareWipe=function(x,w){return x/w};compareSet=function(el,f){el.style.setProperty("--x",(f*100)+"%");el.dataset.pos=f.toFixed(3);return f};""'); console.log('MUTATION: the wipe unclamped') }
  if (MUT.includes('gallery')) { await R('GALLERY_SWIPE=1e6;""'); console.log('MUTATION: a swipe never turns') }
  if (MUT.includes('ontap')) { await R('tapMedia=function(){return[]};""'); console.log('MUTATION: On tap with no media row') }
  if (MUT.includes('start')) { await R('var _ss=startShow;startShow=function(n,f){return _ss(n,true)};""'); console.log('MUTATION: Start always with its button') }
  if (MUT.includes('sound')) { await R('P.vis={};var _cv=visDefaults;visDefaults=function(){return{}};ph.addEventListener("click",function(e){if(e.target.closest&&e.target.closest(".vsounds,.vvibration"))setTimeout(function(){P.vis={}},0)},true);""'); console.log('MUTATION: the switches ignored') }
  if (MUT.includes('onb')) { await R('ED_PLAN["1.3"][1].parts.pop();ED_PLAN["7.4"]=[{part:"gd:g:pages"}];ED_PLACED=null;ED_PATHS=null;""'); console.log('MUTATION: the first pages placed back on 7.4') }
  await R('P.gdVisitor&&(P.gdVisitor.prefs.tips="off");if(typeof gdStop==="function")gdStop("test");D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;LAB.previewBar=false;""');
  // a part in the phone's open area (no bar or title over its middle), its box; a real drag across it to f (0-1) of its width
  const see = async sel => { const loc = p.locator(sel).first(); if (!(await loc.count())) return null; await loc.scrollIntoViewIfNeeded({ timeout: 4000 }).catch(() => {});
    for (let i = 0; i < 10; i++) { const bb = await loc.boundingBox(); if (!bb) return null; const top = await p.evaluate(([s, x, y]) => { const e = document.querySelector(s), t = document.elementFromPoint(x, y); return !!(e && t && e.contains(t)) }, [sel, bb.x + bb.width / 2, bb.y + bb.height / 2]);
      if (top) return bb; const ph = await p.locator('#ph').boundingBox(); await p.mouse.move(ph.x + ph.width / 2, ph.y + ph.height * 0.45); await p.mouse.wheel(0, bb.y + bb.height / 2 > ph.y + ph.height * 0.5 ? 160 : -160); await W(250) }
    return await loc.boundingBox() };
  const drag = async (bb, f, y) => { await p.mouse.move(bb.x + bb.width * 0.5, bb.y + bb.height * (y || 0.6)); await p.mouse.down(); await p.mouse.move(bb.x + bb.width * f, bb.y + bb.height * (y || 0.6), { steps: 8 }); await p.mouse.up(); await W(250) };
  const swipe = async (bb, dir) => { const y = bb.y + bb.height * 0.5; await p.mouse.move(bb.x + bb.width * (dir > 0 ? 0.8 : 0.2), y); await p.mouse.down(); await p.mouse.move(bb.x + bb.width * (dir > 0 ? 0.2 : 0.8), y, { steps: 8 }); await p.mouse.up(); await W(900) };
  const click = async sel => { const bb = await see('#ph ' + sel); if (!bb) return false; await p.mouse.click(bb.x + bb.width / 2, bb.y + bb.height / 2); return true };
  const home = () => R('if(G.gd.pages)gdPagesEnd("test",false);if(ui.fbx&&ui.fbx.consent)fbConsent("no");G.gd.camPerm="allowed";G.gd.camLater=false;if(ui.tap)tapClose();closeOverlays();ui.compare=null;ui.gallery=null;setWall("lisbon");goScreen("main",{stop:"closed",reset:true});renderPhone(false);""');
  const card = () => R('if(ui.tap)tapClose();closeOverlays();goScreen("main",{stop:"full",reset:true});renderPhone(false);""');
  const BA = 'D.poi.card.filter(function(b){return b.kind==="before_after"})[0]';

  // ---------- [compare] ----------
  const rule = await J('[compareWipe(-40,350),compareWipe(0,350),compareWipe(175,350),compareWipe(350,350),compareWipe(900,350)]');
  ok('[compare] the wipe\'s rule (CompareWipeRule): a finger at x of a frame w wide puts it at x / w, held 0.02-0.98', JSON.stringify(rule) === '[0.02,0.02,0.5,0.98,0.98]', rule);
  for (const src of ['pictures', 'tiles']) {
    await home(); await R(BA + '.c.source="' + src + '";""'); await card(); await W(700);
    const sel = '#ph [data-ref="b:b_ba"] [data-compare="inline"]', bb = await see(sel); const got = [];
    for (const f of [-0.2, 0.5, 1.2]) { await drag(bb, f < 0 ? 0 : f > 1 ? 1 : f); got.push(await J('(function(){var e=ph.querySelector(\'' + sel.slice(4) + '\'),t=e.querySelector(".ts-compare__then"),r=e.getBoundingClientRect();return[+e.dataset.pos,Math.round(t.getBoundingClientRect().width/r.width*100)/100]})()')) }
    /* the picture's width against the frame's, both in CSS px (the frame's page box is scaled with the phone column: P10.2 part 10's 1.0103 made
       350 px read 353.6 and failed this; the rule is 100cqw = the frame's own width at any scale) */
    const shape = await J('(function(){var e=ph.querySelector(\'' + sel.slice(4) + '\');return[e.dataset.src,!!e.querySelector(".ts-compare__tiles"),getComputedStyle(e.querySelector(".ts-compare__then")).clipPath,getComputedStyle(e.querySelector(".ts-compare__thenpic")).width===getComputedStyle(e).width]})()');
    ok(`[compare] inline, ${src === 'pictures' ? 'Two pictures' : 'The tiles on the wall'}: a real drag moves the wipe (0.5 in the middle) and stops it at 0.02 and 0.98; Then's box as wide as the wipe, its picture the frame's width, no clip-path`,
      got[0][0] === 0.02 && Math.abs(got[1][0] - 0.5) < 0.03 && got[2][0] === 0.98 && got.slice(0, 3).every(g => Math.abs(g[0] - g[1]) <= 0.02) && shape[0] === src && shape[1] === (src === 'tiles') && shape[2] === 'none' && shape[3], [got, shape]);
    await click('[data-ref="b:b_ba"] [data-cmpfull]'); await W(600);
    const fsel = '#ph [data-compare="full"]', fb = await see(fsel); const gf = [await R('ui.view')];
    if (fb) for (const f of [0, 0.5, 1]) { await drag(fb, f, 0.5); gf.push(await J('+ph.querySelector(\'[data-compare="full"]\').dataset.pos')) }
    const fsrc = await R('(ph.querySelector(\'[data-compare="full"]\')||{dataset:{}}).dataset.src');
    ok(`[compare] full screen (a real click on ⤢), ${src === 'pictures' ? 'Two pictures' : 'The tiles on the wall'}: the same Compare fills the phone and a real drag stops at 0.02 and 0.98`,
      gf[0] === 'compare' && gf[1] === 0.02 && Math.abs(gf[2] - 0.5) < 0.03 && gf[3] === 0.98 && fsrc === src, [gf, fsrc]);
  }
  await R(BA + '.c.source="pictures";""');
  const gone = await J('[!!document.querySelector("#ph [data-ba], #ph .ba"),[].some.call(document.styleSheets,function(s){try{return[].some.call(s.cssRules,function(r){return/(^|[ ,])\\.ba([ .:,{>]|$)/.test(r.selectorText||"")})}catch(e){return false}}),typeof dragX==="function"]');
  ok('[compare] B\'s former Before / After is gone: no .ba or [data-ba] on the phone, no .ba rule (W\'s Then & now was never ported: one component)', !gone[0] && !gone[1], gone);

  // ---------- [gallery] ----------
  await home(); await R('D.card.blockDefs.gallery.o.look="st20";""'); await card(); await W(600);
  const gb = await see('#ph [data-ref="b:b_gal"] .ts-gallery');
  const peek = await J('(function(){var g=ph.querySelector(\'[data-ref="b:b_gal"] .ts-gallery\'),c=g.querySelector(".el-car"),f=c?c.querySelectorAll(".fr"):[],cr=c&&c.getBoundingClientRect(),r1=f[1]&&f[1].getBoundingClientRect();return[g.className,!!c,f.length,r1?[Math.round(r1.left-cr.left),Math.round(cr.right-r1.left)]:null,c&&c.scrollWidth>c.clientWidth]})()');
  ok('[gallery] the card\'s Gallery opens as a Peek strip: a swipe strip, the next picture peeking at the edge', /ts-gallery--peek/.test(peek[0]) && peek[1] && peek[2] >= 3 && peek[3] && peek[3][1] > 8 && peek[3][1] < 200 && peek[4], peek);
  await R('D.card.blockDefs.gallery.o.look="st27";""'); await card(); await W(700);
  const tb = await see('#ph [data-ref="b:b_gal"] .trv') || { x: 0, y: 0, width: 1, height: 1 };
  const i0 = await R('(ph.querySelector(\'[data-ref="b:b_gal"] .trv\')||{dataset:{i:ui.view}}).dataset.i'); await swipe(tb, 1); const i1 = await R('(ph.querySelector(\'[data-ref="b:b_gal"] .trv\')||{dataset:{i:ui.view}}).dataset.i');
  await swipe(tb, 1); const i2 = await R('(ph.querySelector(\'[data-ref="b:b_gal"] .trv\')||{dataset:{i:ui.view}}).dataset.i'); await swipe(tb, -1); const i3 = await R('(ph.querySelector(\'[data-ref="b:b_gal"] .trv\')||{dataset:{i:ui.view}}).dataset.i'); const v0 = await R('ui.view');
  ok('[gallery] One at a time pages by a real swipe: left to the next, right to the one before, the card stays', i0 === '0' && i1 === '1' && i2 === '2' && i3 === '1' && v0 === 'main', [i0, i1, i2, i3, v0]);
  const tb2 = await see('#ph [data-ref="b:b_gal"] .trv') || { x: 0, y: 0, width: 1, height: 1 }; await p.mouse.click(tb2.x + tb2.width / 2, tb2.y + tb2.height / 2); await W(600);
  const vw = await J('[ui.view,ui.viewerAt,ui.gallery&&ui.gallery.from]');
  ok('[gallery] ...a tap on the frame opens the viewer (full screen) at that picture', vw[0] === 'viewer' && vw[1] === 1 && vw[2] === 'card', vw);
  const vb = await see('#ph .viewer .vpic') || { x: 0, y: 0, width: 1, height: 1 }; await swipe(vb, 1); const va1 = await R('ui.viewerAt'); await swipe(vb, -1); const va2 = await R('ui.viewerAt');
  ok('[gallery] the viewer pages by a real swipe', va1 === 2 && va2 === 1, [va1, va2]);
  await R('D.card.blockDefs.gallery.o.look="st20";""');

  // ---------- [ontap] ----------
  const tapOn = async q => { await home(); await R(`var q=D.wall.pois.filter(function(x){return ${q}})[0];tapOpen(q.id);""`); await W(900); if (await R('!!ph.querySelector(".tapc [data-tapact=\\"media\\"]")')) { await click('.tapc [data-tapact="media"]'); await W(400) } };
  await tapOn('x.card==="painting"&&!x.soon');
  /* each button: its action, whether it is a round icon button, its row (the one row: the same parent for all) */
  const acts = await J('[].map.call(ph.querySelectorAll(".tapc .tap-media [data-tapact]"),function(b){return[b.dataset.tapact,b.classList.contains("ts-ibtn")||!!b.querySelector(".ts-ibtn")||!!b.closest(".ts-ibtn")]})');
  ok('[ontap] On tap on the Ribeira Palace\'s place: Media (a real click) opens its chooser, Then & now and Gallery round buttons in it', ['then_now', 'gallery'].every(k => acts.some(a => a[0] === k && a[1])), acts);
  await click('.tapc [data-tapact="then_now"]'); await W(700);
  const t1 = await J('[ui.view,!!ph.querySelector(".ts-media-view [data-compare=\\"full\\"]"),ui.compare&&ui.compare.from,!ui.tap]');
  await click('[data-mvclose]'); await W(500); const t2 = await J('[ui.view,ui.stop]');
  ok('[ontap] a real click on Then & now opens the place\'s Compare full screen; its close goes back to the wall', t1[0] === 'compare' && t1[1] && t1[2] === 'tap' && t1[3] && t2[0] === 'main' && t2[1] === 'closed', [t1, t2]);
  await tapOn('x.card==="painting"&&!x.soon'); await click('.tapc [data-tapact="gallery"]'); await W(700);
  const t3 = await J('[ui.view,ui.gallery&&ui.gallery.from,ph.querySelectorAll(".viewer .vchips button").length,galleryPics("painting").length]');
  await click('[data-vback]'); await W(500); const t4 = await R('ui.view');
  ok('[ontap] a real click on Gallery opens the viewer with the place\'s pictures; its back goes to the wall', t3[0] === 'viewer' && t3[1] === 'tap' && t3[2] === t3[3] && t3[3] > 1 && t4 === 'main', [t3, t4]);
  await R('window._ba=D.poi.card.splice(D.poi.card.indexOf(' + BA + '),1)[0];""'); await tapOn('x.card==="painting"&&!x.soon');
  const t5 = await J('[ui.tap&&ui.tap.id,[].map.call(ph.querySelectorAll(".tapc [data-tapact]"),function(b){return b.dataset.tapact})]'); await R('D.poi.card.splice(3,0,_ba);""');
  await R('window._md=D.app.onTap.media.slice();D.app.onTap.media=D.app.onTap.media.filter(function(x){return x.action!=="gallery"});""'); await tapOn('x.card==="painting"&&!x.soon');
  const t6 = await J('[].map.call(ph.querySelectorAll(".tapc [data-tapact]"),function(b){return b.dataset.tapact})'); await R('D.app.onTap.media=_md;""');
  ok('[ontap] a place with no Before and After offers no Then & now (its Gallery stays); App › 1.3 › On tap › Media without Gallery leaves it out', t5[1].indexOf('then_now') < 0 && t5[1].indexOf('gallery') >= 0 && t6.indexOf('then_now') >= 0 && t6.indexOf('gallery') < 0, [t5, t6]);

  // ---------- [start] ----------
  await home(); await R('if(G.gd.pages)gdPagesEnd("test",false);gdResetVisitor();G.gd.camPerm="allowed";D.app.start.on=true;D.app.start.hold=1.5;gdLaunch("first");""'); await W(500);
  const s1 = await J('[ui.view,!!ph.querySelector(".st [data-start]"),!!ph.querySelector(".st .ts-state")]');
  ok('[start] a first run shows Start with its loader and no button (round L3g: it hands over by itself)', s1[0] === 'start' && !s1[1] && s1[2], s1);
  await home(); await R('gdLaunch("later");""'); await W(500);
  const s2 = await J('[ui.view,!!ph.querySelector(".st [data-start]"),!!ph.querySelector(".st .ts-state"),!!ph.querySelector(".st .st-t")]'); await W(1600); const s3 = await R('ui.view');
  ok('[start] a later launch shows Start as a loading screen (the name, the loader, no button) that hands over to the wall by itself', s2[0] === 'start' && !s2[1] && s2[2] && s2[3] && s3 === 'main', [s2, s3]);

  // ---------- [sound] ----------
  await home(); await R('D.app.cues.sound=true;D.app.cues.haptics=true;P.vis=visDefaults();goScreen("you");openOverlay("settings");renderPhone(true);""'); await W(500);
  const sw = await J('[!!ph.querySelector("[data-varea=sound] .vsounds .ts-switch"),!!ph.querySelector("[data-varea=sound] .vvibration .ts-switch")]');
  const fb = () => J('(feedback("jump"),[ui.fbLast.hap,ui.fbLast.snd])');
  const f0 = await fb(); await click('.vsounds .ts-switch'); await W(300); const f1 = await fb(); await click('.vvibration .ts-switch'); await W(300); const f2 = await fb();
  await click('.vsounds .ts-switch'); await W(300); const f3 = await fb();
  ok('[sound] Settings › Sound and motion: Sounds and Vibration; a real tap on Sounds silences only the sounds, on Vibration only the vibration', sw[0] && sw[1] && JSON.stringify(f0) === '["selection","tick"]' && JSON.stringify(f1) === '["selection",null]' && JSON.stringify(f2) === '[null,null]' && JSON.stringify(f3) === '[null,"tick"]', [sw, f0, f1, f2, f3]);
  await R('D.app.cues.sound=false;P.vis=visDefaults();closeOverlays();""');
  // (M2, 2026-12-01) on a wall with no sounds of its own (the sound walk's beds stubbed away: P10.8's Sounds also shows for them, and Sound of the place with them)
  await R('window.__swS=swSections;swSections=function(){return[]};D.app.cues.sound=false;D.app.cues.haptics=false;openOverlay("settings");renderPhone(true);""'); await W(300);
  const sw2 = await J('[!!ph.querySelector(".vsounds"),!!ph.querySelector(".vvibration"),!!ph.querySelector("[data-varea=sound] .vreduce"),!!ph.querySelector(".vambience")]'); await R('swSections=window.__swS;D.app.cues.haptics=true;closeOverlays();""');
  ok('[sound] ...each switch shows only while App › 1.4 uses its channel (both Off: none; Reduce motion always)', !sw2[0] && !sw2[1] && sw2[2] && !sw2[3], sw2);

  // ---------- [onb] ----------
  await home(); await R('ui.tab="app";ui.level=1;ui.op={"n:1.3":true,"n:onb":true};renderEditor();""'); await W(400);
  const o1 = await J('(function(){var f=ed.querySelector(\'[data-fo="gd:g:pages"]\');return[!!f,f?(f.closest("[data-node]")||{dataset:{}}).dataset.node:null,!!(f&&f.closest(\'[data-fo="n:onb"]\')),f?f.querySelectorAll("[data-fo^=\\"gd:i:pg_\\"]").length:0]})()');
  await R('ui.tab="guide";ui.level=1;ui.op={gt4:true};renderEditor();""'); await W(400);
  const o2 = await J('(function(){var n=ed.querySelector(\'[data-node="7.4"]\'),r=n&&[].filter.call(n.querySelectorAll(".row.ref"),function(x){return/First pages/.test(x.textContent)})[0];return[!!ed.querySelector(\'[data-fo="gd:g:pages"]\'),!!r]})()');
  await R('var n=ed.querySelector(\'[data-node="7.4"]\'),r=[].filter.call(n.querySelectorAll(".row.ref"),function(x){return/First pages/.test(x.textContent)})[0];r&&r.querySelector("button").click();""'); await W(500);
  const o3 = await J('[ui.tab,!!ed.querySelector(\'[data-fo="gd:g:pages"]\')]');
  ok('[onb] the first pages\' foldout (its pages) is on App › 1.3 › Onboarding; Guide › 7.4 has only its link, which opens it there', o1[0] && /^1\.3(\.2)?$/.test(o1[1]) && o1[2] && o1[3] >= 3 && !o2[0] && o2[1] && o3[0] === 'app' && o3[1], [o1, o2, o3]);

  ok('no page error', !errs.length, errs.slice(0, 5));
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + ' (' + Math.round((Date.now() - T0) / 1000) + ' s)');
  await b.close(); process.exit(fails ? 1 : 0);
})();
