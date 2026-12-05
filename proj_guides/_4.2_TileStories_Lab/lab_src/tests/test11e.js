// test11e (Playwright + the installed Edge): node tests/test11e.js -> PASS/FAIL per check. Merge round P3.4a: call 25's global styles
// (G13-G24), the guide's groups in Settings by named slot, the guide's text at 13 at Text S, the guide's files on the tokens and its icons
// on uiIcon(). Real input: the scope bar (look, mode, text, motion), the Editor's rows (the page chips' Section dot, the components'
// options), the card's settings disc and every guide group's own segment or switch in Settings, a swipe of a chip row.
// [chips] G13: the chosen page chip shows a ✓ and no dot (the use's Section dot, Hide by default; Show by a real click brings it back); the
//   kit's filter chips keep their dot; G14: an overflowing row fades at its edge and pads its end, a row that fits does not, the fade goes
//   at the row's end;
// [fade] G15: --ts-fade-card ends on the card's ground and the card's top band reads it (not --ts-top-fade), Premium light and dark;
// [cues] G16: --ts-tint-cue is 60 and the bar's ring reads it; G17: the motion table's cue row holds under Reduced, and the ring stands
//   still (no animation) at full strength while the tip shows, then fades; G18: the tip is Ink (the ink as its ground), a status toast Glass;
// [loaders] G19: the skeleton's shapes on --ts-hair; G20: the Tiles option (a real click) switches the tiles between Azulejo and Plain;
//   G21: the done state is tonal with its ✓ and its words;
// [segmented] G22: at Text XL no segment's word is broken or cut, and a group whose word does not fit is a list of rows with a ✓;
//   G24: Premium's chosen segment has the control edge, 3:1 or more on the rendered pixel in Clear;
// [labels] G23: Settings' group labels are the Label caps role: capitals in Premium, sentence case in Playful;
// [settings-guide] the guide's groups sit in the named slots (settingsSlot.guide, settingsSlot.help), each on the segmented or the switch,
//   and a real tap on each changes its value; no module finds words in the sheet any more;
// [dock] every file of the guide's panels holds no colour, type size, duration or curve literal outside LAB ONLY, and no old font alias;
//   the dock's Play, panel and words read their tokens in the four looks;
// [floor] at Text S the hero's Start and the Guide block's small text are 13 px or more;
// [icons] the guide's files draw no inline <svg> icon outside uiIcon() (the mascot's face, the two progress rings and the hero's pointer are
//   art or geometry, named); every glyph they ask uiIcon() for is in UI_ICONS.
// MUTATE=1: the page chips' dot shown, the band on --ts-top-fade, the tip on glass, the skeleton on the surface, a segment narrowed to
//   40 px with its words kept whole, labels forced to capitals, a literal put back in the dock's CSS, the guide slot emptied, the Start
//   at 12 px, an inline <svg> in dock.js: every group turns red.
const { chromium, labUrl } = require('./pw');
const { bar, barSel, barGroup, barPressed, barNote } = require('./bar');
const fs = require('fs'), path = require('path');
const url = labUrl('#probe'), SRC = path.join(__dirname, '..', 'src'), M = !!process.env.MUTATE;
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = s => p.evaluate(x => LAB.run(x), s), W = ms => p.waitForTimeout(ms), T0 = Date.now(), J = s => R(s).then(JSON.parse);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const tap = async sel => { await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.locator(sel).first().click(); await W(300) };
  const reset = 'if(G.on)stopTour();closeOverlays();LAB.previewBar=false;LAB.rowDemo=false;D.guidance.on=false;D.card.hints.on=false;P.guide={mute:true};P.introSeen=true;P.profile.asked=true;P.profile.lang="en";' +
    'P.profile.motion="phone";LAB.phone=LAB.phone||{};LAB.phone.reduce=false;P.profile.text="m";P.profile.theme="auto";P.profile.mode="phone";P.profile.audience="expert";D.wall.theme={};' +
    'Object.assign(D.app.theme,{mode:"light",theme:"premium"});SCOPE_KNOB_SLOTS.forEach(function(k){D.app.theme[k]=scopeFull("D.app.theme."+k,function(c){return themeOwn(c.theme,k)})});scopeExpandAll();' +
    'applyTokens();pointOpen("painting");ui.device="phone_p";DEVICES.phone_p.h=844;goScreen("main",{stop:"full",reset:true});ui.tab="card";ui.level=9;renderAll(false);""';
  await R(reset); await W(500);
  if (M) {
    await R('var st=document.createElement("style");st.textContent=".ts-topbar--band-fade{background:linear-gradient(0deg,var(--ts-top-fade),var(--ts-clear))!important}.ts-message--cue{background:var(--ts-app-glass)!important}' +
      '.ts-state__skel i{background:var(--ts-surface-2)!important}.ts-seg__item{flex:none!important;width:40px!important}.ts-seg__item span{overflow-wrap:anywhere!important}.ts-type--labelCaps{text-transform:uppercase!important}.gstart{font-size:12px!important}";' +
      'document.head.appendChild(st);D.card.ctl.pageChipDot="show";extPoint("settingsSlot.guide").length=0;""');
    console.log('MUTATION: page chips with their dot; the band on --ts-top-fade; the tip on glass; the skeleton on the surface; segments 40 px breaking words; labels in capitals; the guide slot emptied; Start 12 px; a literal and an <svg> in the scanned files');
  }
  const LOOKS = [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']];
  const prof = async (look, mode, text) => { await bar(p, 'theme', look); await bar(p, 'mode', mode); if (text) await bar(p, 'text', text) };
  const tok = (prop, name) => R(`(function(){var e=document.createElement("div");e.style.setProperty(${JSON.stringify(prop)},"var(${name})");ph.appendChild(e);var v=getComputedStyle(e).getPropertyValue(${JSON.stringify(prop)});e.remove();return v})()`);
  const cs = (sel, prop, pseudo) => R(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});return e?getComputedStyle(e${pseudo ? ',' + JSON.stringify(pseudo) : ''}).getPropertyValue(${JSON.stringify(prop)}):"(none)"})()`);
  const has = sel => R(`!!ph.querySelector(${JSON.stringify(sel)})`);
  const rgbOf = name => tok('color', name);
  const editorRow = async (op) => { await R(`ui.tab="card";ui.level=9;ui.op=${JSON.stringify(op)};renderEditor();""`); await W(200) };

  // ---------- [chips] ----------
  await prof('premium', 'light');
  await R('ui.pageKind="video";goScreen("kpage",{stop:"full"});renderAll(false);scr.scrollTop=0;""'); await W(500);
  const pc = await J('(function(){var on=ph.querySelector(".card-pagechips .ts-chip--on");return JSON.stringify({def:D.card.ctl.pageChipDot,check:!!(on&&on.querySelector("svg.ts-icon")),dots:ph.querySelectorAll(".card-pagechips .ts-chip__dot").length,row:(ph.querySelector(".card-pagechips .ts-chiprow")||{}).className||""})})()');
  const fade = await J('(function(){var r=ph.querySelector(".card-pagechips .ts-chiprow"),i=r&&r.querySelector(".ts-chiprow__in"),a=r&&getComputedStyle(r,"::after");return JSON.stringify({over:r&&r.classList.contains("ts-chiprow--over"),bg:a&&a.backgroundImage,pad:i&&getComputedStyle(i).paddingRight,sw:i&&i.scrollWidth,cw:i&&i.clientWidth})})()');
  await R('var i=ph.querySelector(".card-pagechips .ts-chiprow__in");i.scrollLeft=i.scrollWidth;""'); await W(400);
  const end = await J('(function(){var r=ph.querySelector(".card-pagechips .ts-chiprow");return JSON.stringify({end:r.classList.contains("ts-chiprow--end"),op:getComputedStyle(r,"::after").opacity})})()');
  await editorRow({ s5pagechrome: true }); await tap('#ed [data-set="@D.card.ctl.pageChipDot"][data-v="show"]'); await R('ui.pageKind="video";goScreen("kpage",{stop:"full"});renderPhone(false);""'); await W(300);
  const shown = await R('ph.querySelectorAll(".card-pagechips .ts-chip__dot").length');
  await tap('#ed [data-set="@D.card.ctl.pageChipDot"][data-v="hide"]');
  await R('ui.kit.all=true;goScreen("kit");renderAll(false);""'); await W(400);
  const kit = await J('(function(){var c=ph.querySelector(\'.ts-kit__comp[data-comp="chip"]\'),rows=[].slice.call(ph.querySelectorAll(\'.ts-kit__comp[data-comp="chipRow"] .ts-chiprow\'));return JSON.stringify({dots:c?c.querySelectorAll(".ts-chip__dot").length:0,fits:rows.filter(function(r){return!r.classList.contains("ts-chiprow--over")&&r.classList.contains("ts-chiprow--scroll")}).length})})()');
  ok('[chips] G13: the chosen page chip shows its ✓ and no section dot (the use\'s Section dot: Hide by default); a real click on Show brings the dots back; the kit\'s filter chips keep theirs', pc.def === 'hide' && pc.check && pc.dots === 0 && shown > 0 && kit.dots >= 4, { pc, shown, kitDots: kit.dots });
  ok('[chips] G14: the page\'s overflowing row fades at its edge (a gradient) with its end padded; a row that fits has no fade; at the row\'s end the fade goes', fade.over && /gradient/.test(fade.bg || '') && parseFloat(fade.pad) >= 24 && kit.fits >= 1 && end.end && +end.op === 0, { fade, end, fits: kit.fits });

  // ---------- [fade] ----------
  const fadeRes = [];
  for (const mode of ['light', 'dark']) {
    await prof('premium', mode); await R('goScreen("main",{stop:"full"});renderAll(false);scr.scrollTop=900;""'); await W(700);
    const sheet = await rgbOf('--ts-sheet-open'), top = await rgbOf('--ts-top-fade'), role = await tok('--x', '--ts-fade-card');
    const band = await cs('.ts-topbar--band-fade', 'background-image');
    fadeRes.push({ mode, sheet, top, role: role.trim(), band: band.slice(0, 160), ok: band.indexOf(sheet) >= 0 && band.indexOf(top) < 0 && /sheet-open|rgb/.test(role) });
  }
  ok('[fade] G15: the card\'s top band fades on --ts-fade-card into the card\'s ground (not --ts-top-fade), Premium light and dark', fadeRes.every(f => f.ok) && fadeRes[0].sheet !== fadeRes[0].top, fadeRes);

  // ---------- [cues] ----------
  await prof('premium', 'light');
  const cueTint = await R('themeResolve("light",{})["--ts-tint-cue"]');
  await bar(p, 'motion', 'reduced');
  await R('goScreen("main",{stop:"full"});renderAll(false);scr.scrollTop=600;""'); await W(500);
  await R('hintNavbar(document.getElementById("navbar"));""'); await W(900);
  const want = await R('(function(){var e=document.createElement("div");e.style.boxShadow="0 0 0 var(--ts-chosen-border) color-mix(in srgb,var(--ts-accent) calc(var(--ts-tint-cue) * 1%),transparent)";ph.appendChild(e);var v=getComputedStyle(e).boxShadow;e.remove();return v})()');
  const held = await J('(function(){var nb=document.getElementById("navbar"),t=ph.querySelector(".hinttip .ts-message");return JSON.stringify({hold:motionOf("cue"),ring:getComputedStyle(nb).boxShadow,anims:nb.getAnimations().length,tipBg:t&&getComputedStyle(t).backgroundColor,tipCls:t&&t.className})})()');
  const ink = await rgbOf('--ts-ink');
  await W(2700);
  const after = await J('(function(){var nb=document.getElementById("navbar");return JSON.stringify({ring:getComputedStyle(nb).boxShadow,tip:!!ph.querySelector(".hinttip")})})()');
  await bar(p, 'motion', 'phone');
  await R('ui.kit.toast=true;ui.kit.all=true;goScreen("kit");renderAll(false);""'); await W(400);
  const toastBg = await cs('.ts-kit__screen .ts-message--toast', 'background-color'), glass = await tok('background-color', '--ts-app-glass');
  ok('[cues] G16: --ts-tint-cue is 60 and the bar\'s ring is the accent at that tint', +cueTint === 60 && held.ring === want, { cueTint, ring: held.ring, want });
  ok('[cues] G17: under Reduced the cue holds (the motion table\'s cue row): the ring stands still at full strength while the tip shows (no animation), then it fades out with the tip', held.hold === 'hold' && held.anims === 0 && held.ring === want && !after.tip && after.ring.indexOf(' 0px 0px 0px 2px') < 0, { held, after });
  ok('[cues] G18: the hint tip is Ink (the ink as its ground) and a status toast stays Glass', held.tipBg === ink && /ts-message--cue-ink/.test(held.tipCls || '') && toastBg === glass && toastBg !== ink, { tip: held.tipBg, ink, toastBg, glass });

  // ---------- [loaders] ----------
  await R('ui.kit.all=true;goScreen("kit");renderAll(false);""'); await W(300);
  const hair = await tok('background-color', '--ts-hair'), skel = await cs('.ts-kit__comp[data-comp="states"] .ts-state__skel i', 'background-color');
  await R('ui.tab="app";ui.level=1;ui.op={"ap:comp":true,"ap:c:states":true};renderEditor();""'); await W(300);
  await tap('#ed [data-set="@D.app.components.states.tiles"][data-v="plain"]'); await R('ui.kit.all=true;goScreen("kit");renderAll(false);""'); await W(300);
  const plain = await J('(function(){var t=ph.querySelector(\'.ts-kit__comp[data-comp="states"] .ts-state__tiles i\'),cs=t&&getComputedStyle(t);return JSON.stringify({img:cs&&cs.backgroundImage,bg:cs&&cs.backgroundColor,cls:t&&t.closest(".ts-state").className})})()');
  await tap('#ed [data-set="@D.app.components.states.tiles"][data-v="azulejo"]'); await R('ui.kit.all=true;goScreen("kit");renderAll(false);""'); await W(300);
  const azul = await J('(function(){var t=ph.querySelector(\'.ts-kit__comp[data-comp="states"] .ts-state__tiles i\');return JSON.stringify({img:t&&getComputedStyle(t).backgroundImage})})()');
  const accent = await rgbOf('--ts-accent');
  await R('ui.kit.done=true;ui.kit.all=true;goScreen("kit");renderAll(false);""'); await W(200);
  const done = await J('(function(){var d=ph.querySelector(\'.ts-kit__comp[data-comp="button"] .ts-btn--done\');return JSON.stringify({has:!!d,mark:!!(d&&d.querySelector(".ts-btn__mark svg")),words:d&&d.textContent.trim(),bg:d&&getComputedStyle(d).backgroundColor})})()');
  const tonal = await tok('background-color', '--ts-tonal');
  ok('[loaders] G19: the skeleton\'s shapes are --ts-hair', skel === hair, { skel, hair });
  ok('[loaders] G20: the Tiles option (real clicks) draws Plain as the accent\'s squares and Azulejo as the accent\'s azulejo (a pattern)', plain.img === 'none' && plain.bg === accent && /tiles-plain/.test(plain.cls) && /gradient/.test(azul.img || ''), { plain, azul, accent });
  ok('[loaders] G21: the done state is tonal (no success colour) with its ✓ and its words', done.has && done.mark && !!done.words && done.bg === tonal, { done, tonal });

  // ---------- [segmented] and [labels] ----------
  const openSet = async () => { await R('closeOverlays();goScreen("main",{stop:"closed"});renderAll(false);""'); await W(300); await tap('.mn-tbtns [data-maintop="settings"]'); await W(400) };
  await prof('premium', 'light', 'xl'); await openSet();
  const xl = await J('(function(){var g=[].slice.call(ph.querySelectorAll(".vset .ts-seg"));return JSON.stringify({n:g.length,cut:g.filter(function(s){return!s.classList.contains("ts-seg--list")&&[].some.call(s.querySelectorAll(".ts-seg__item span"),function(x){return x.scrollWidth>x.clientWidth+1})}).map(function(s){return s.parentNode.className}),broken:g.filter(function(s){return[].some.call(s.querySelectorAll(".ts-seg__item span"),function(x){var w=x.textContent.split(/\\s+/);var r=document.createRange();r.selectNodeContents(x);return x.getClientRects().length&&[].some.call(w,function(word){return false})&&getComputedStyle(x).overflowWrap!=="normal"})}).length,lists:g.filter(function(s){return s.classList.contains("ts-seg--list")}).map(function(s){return{p:s.parentNode.className,dir:getComputedStyle(s).flexDirection,check:!!s.querySelector(".ts-seg__item--on svg.ts-icon")}})})})()');
  ok('[segmented] G22: at Text XL no segment\'s word is cut or broken (words wrap only at a space), and a group whose word does not fit is a list of rows with a ✓', xl.n >= 8 && !xl.cut.length && !xl.broken && xl.lists.length >= 1 && xl.lists.every(l => l.dir === 'column' && l.check), xl);
  await bar(p, 'text', 'm'); await W(300);
  const px = async (sel) => {
    const r2 = await J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});e.scrollIntoView({block:"center"});var b=e.getBoundingClientRect();return JSON.stringify({x:b.left,y:b.top,w:b.width,h:b.height})})()`); await W(150);
    const png = (await p.screenshot({ clip: { x: Math.floor(r2.x) - 6, y: Math.floor(r2.y + r2.h / 2) - 2, width: 12, height: 4 } })).toString('base64');
    return J(`new Promise(function(res){var i=new Image();i.onload=function(){var c=document.createElement("canvas");c.width=i.width;c.height=i.height;var x=c.getContext("2d");x.drawImage(i,0,0);
      var d=x.getImageData(0,0,c.width,c.height).data,at=function(px){var o=(2*c.width+px)*4;return[d[o],d[o+1],d[o+2]]},lum=function(v){v=v.map(function(q){q/=255;return q<=0.04045?q/12.92:Math.pow((q+0.055)/1.055,2.4)});return 0.2126*v[0]+0.7152*v[1]+0.0722*v[2]};
      var g=at(2),best=0,edge=null;for(var k=4;k<8;k++){var e=at(k),l1=lum(e),l2=lum(g),r=(Math.max(l1,l2)+0.05)/(Math.min(l1,l2)+0.05);if(r>best){best=r;edge=e}}res(JSON.stringify({ground:g,edge:edge,ratio:Math.round(best*100)/100}))};i.src="data:image/png;base64,${png}"})`);
  };
  await openSet();
  const thumb = await cs('.vset .vgrp:not(.vlang) .ts-seg__item--on', 'box-shadow'), edge = await rgbOf('--ts-control-edge');
  const g24 = await px('.vset .vgrp:not(.vlang) .ts-seg__item--on');
  ok('[segmented] G24: Premium\'s chosen segment (the raised thumb) has the control edge, 3:1 or more against its track on the rendered pixel in Clear', thumb.indexOf(edge) >= 0 && g24 && g24.ratio >= 3, { thumb: thumb.slice(0, 120), edge, g24 });
  const lab = [];
  for (const [l, m] of LOOKS) {
    await prof(l, m); await openSet();
    lab.push(await J(`(function(){var s=[].slice.call(ph.querySelectorAll(".vset small.ts-type--labelCaps"));return JSON.stringify({look:"${l}",n:s.length,tt:s.map(function(x){return getComputedStyle(x).textTransform}).filter(function(v,i,a){return a.indexOf(v)===i}),plain:[].filter.call(ph.querySelectorAll(".vset small:not(.ts-type):not(.vsub):not(.vcredit)"),function(x){return!x.closest(".vlink")&&!x.closest(".ts-sheet__head")&&!x.closest(".vdown")}).map(function(x){return x.className+":"+x.textContent.slice(0,20)})})})()`));
  }
  // V7b2: the visit pack's row (services/packs.js .vdown) carries its state on a small line: a value, not a group label
  ok('[labels] G23: every group label of Settings is the Label caps role: capitals in Premium, sentence case in Playful', lab.every(x => x.n >= 10 && !x.plain.length && x.tt.length === 1 && x.tt[0] === (x.look === 'premium' ? 'uppercase' : 'none')), lab);

  // ---------- [settings-guide] ----------
  await prof('premium', 'light'); await openSet();
  const slots = await J('(function(){var v=ph.querySelector(".vset"),g=function(s){return!!v.querySelector(s)};return JSON.stringify({slot:extPoint("settingsSlot.guide").length,help:extPoint("settingsSlot.help").length,old:extPoint("settingsPanel.html").length,'
    + 'voice:g(".vvoice .ts-seg"),speed:g(".vspeed .ts-seg"),cc:g(".vcc .ts-switch"),music:g(".vmus .ts-seg"),tips:g(".vtipsel .ts-seg"),stay:g(".vstay .ts-switch"),games:g(".vgamesel .ts-switch"),vo:v.querySelectorAll(".vo").length,'
    + 'order:[".vvibration",".vguide",".vhow"].map(function(s){var e=v.querySelector(s);return e?[].indexOf.call(v.querySelectorAll("*"),e):-1})})})()');
  const src = ['phone/settings.js', 'world/guide-button.js', 'guidance/present.js'].map(f => fs.readFileSync(path.join(SRC, f), 'utf8')).join('\n');
  ok('[settings-guide] the guide\'s groups sit in the named slots, the voice, the speed, the music and the tips on the segmented, the captions, the tips staying and the games on the switch; the guide after Sound and motion (its Vibration switch: merge P4.3, the areas), How to use the card after it; no module finds words in the sheet', slots.slot >= 4 && slots.help >= 1 && slots.old === 0 && slots.voice && slots.speed && slots.cc && slots.music && slots.tips && slots.stay && slots.games && slots.vo === 0 &&
    slots.order[0] >= 0 && slots.order[0] < slots.order[1] && slots.order[1] < slots.order[2] && !/indexOf\("<small>"/.test(src) && !/settingsPanel\.html/.test(src), slots);
  const taps = [];
  const tapSet = async (sel, read) => { const b4 = await R(read); if (!(await has('.vset ' + sel))) { taps.push([sel, 'missing']); return false } await tap('.vset ' + sel); await W(300); if (!(await has('.vset'))) await openSet(); const af = await R(read); taps.push([sel, b4, af]); return b4 !== af };
  const t1 = await tapSet('[data-gset="speed|1.25"]', 'String(guideSpeed())');
  const t2 = await tapSet('.vcc .ts-switch', 'String(guideSetting("captions"))');
  const t3 = await tapSet('[data-gset="voice|device"]', 'voicePlan("line").set');
  // the tours' music is on by default (the Explorer track, 2026-11-28): the visitor's tap on Off changes it
  const t4 = await tapSet('.vmus .ts-seg__item:nth-child(1)', 'String(musicPick())');
  const t5 = await tapSet('[data-gdpref="tips|essentials"]', 'gdPrefs().tips');
  const t6 = await tapSet('.vstay .ts-switch', 'String(!!gdPrefs().stay)');
  const t7 = await tapSet('.vgamesel .ts-switch', 'gdPrefs().games||"on"');
  await R('P.guide={mute:true};gdResetVisitor();musicSet&&musicSet(false);""');
  ok('[settings-guide] a real tap on each guide group changes its value (speed, captions, voice, music, tips, tips staying, games)', [t1, t2, t3, t4, t5, t6, t7].every(Boolean), taps);

  // ---------- [dock] ----------
  const FILES = fs.readdirSync(path.join(SRC, 'guide')).filter(f => /\.css$/.test(f)).map(f => 'guide/' + f).concat(['world/guide-button.css', 'world/camera-ask.css', 'agent/agent.css', 'agent/scenes.css']);
  const lits = [];
  FILES.forEach(f => {
    let s = fs.readFileSync(path.join(SRC, f), 'utf8').replace(/\/\*\s*LAB ONLY \{[\s\S]*?\}\s*LAB ONLY\s*\*\//g, '').replace(/\/\*[\s\S]*?\*\//g, '');
    if (M && f === 'guide/dock.css') s += '\n.gd-play{transition:opacity .3s;color:#FFD98A}';
    (s.match(/#[0-9a-fA-F]{3,8}\b|rgba?\(/g) || []).forEach(x => lits.push(f + ' colour ' + x));
    (s.match(/font(-size)?:[^;}]*?\b\d+(\.\d+)?px/g) || []).forEach(x => lits.push(f + ' size ' + x));
    (s.match(/(?<![\w.#$-])(\d+\.?\d*|\.\d+)m?s\b(?![-\d.])/g) || []).forEach(x => lits.push(f + ' duration ' + x));
    (s.match(/cubic-bezier\(/g) || []).forEach(x => lits.push(f + ' curve'));
    (s.match(/var\(--(body|display)\)/g) || []).forEach(x => lits.push(f + ' old font ' + x));
  });
  const dk = [];
  for (const [l, m] of LOOKS) {
    await prof(l, m);
    await R('closeOverlays();goScreen("main",{stop:"full"});D.guide.panel="dock";D.guide.look="paper";P.guide.mute=true;D.guide.voice.set="device";startTour({id:"g2"});ui.dockH="peek";renderGuide();""'); await W(900);
    // the Play is the main icon button since merge P3.4 (f4aae3c): its disc holds the accent and its ink
    const r = await J('(function(){var pl=ph.querySelector(".gd-play"),pd=pl&&pl.querySelector(".ts-ibtn__disc"),d=ph.querySelector(".gdock"),c=function(e,k){return e?getComputedStyle(e).getPropertyValue(k):"(none)"};return JSON.stringify({play:c(pd,"background-color"),playInk:c(pd,"color"),ink:c(d,"color"),font:c(d,"font-family").slice(0,30),icon:!!(pl&&pl.querySelector("svg.ts-icon--fill"))})})()');
    const want = { play: await tok('background-color', '--ts-accent'), playInk: await tok('color', '--ts-on-accent'), ink: await tok('color', '--ts-ink'), font: (await tok('font-family', '--ts-font-body')).slice(0, 30) };
    dk.push({ look: l, mode: m, r, ok: r.play === want.play && r.playInk === want.playInk && r.ink === want.ink && r.font === want.font && r.icon });
    await R('stopTour();""');
  }
  ok('[dock] the guide\'s panels hold no colour, type size, duration or curve literal outside LAB ONLY, and no old font alias (' + FILES.length + ' files)', !lits.length, lits.slice(0, 12));
  ok('[dock] the dock\'s Play (the accent, its words, its filled uiIcon), its words and its face read their tokens in the four looks', dk.every(x => x.ok), dk.filter(x => !x.ok));

  // ---------- [floor] ----------
  await prof('premium', 'light', 's'); await R('closeOverlays();goScreen("main",{stop:"full"});renderAll(false);scr.scrollTop=0;""'); await W(400);
  const floor = await J('(function(){var f=function(s){var e=scr.querySelector(s);return e?parseFloat(getComputedStyle(e).fontSize):null};var gb=scr.querySelector(".gblock");if(gb)gb.scrollIntoView({block:"center"});return JSON.stringify({start:f(".gstart"),small:f(".gblock small"),b:f(".gblock b")})})()');
  await bar(p, 'text', 'm');
  ok('[floor] at Text S the hero\'s Start and the Guide block\'s words are 13 px or more', floor.start >= 13 - 0.01 && floor.small >= 13 - 0.01 && floor.b >= 13, floor);

  // ---------- [icons] ----------
  const ART = { 'world/guide-button.js': 2, 'guide/dock.js': 1, 'guide/hero-start.js': 1 };
  const svgs = [], asked = new Set();
  fs.readdirSync(path.join(SRC, 'guide')).filter(f => /\.js$/.test(f)).map(f => 'guide/' + f).concat(['world/guide-button.js', 'world/camera-ask.js']).forEach(f => {
    let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (M && f === 'guide/dock.js') s += "\nvar X='<svg viewBox=\"0 0 24 24\"><path d=\"M5 5h14\"/></svg>';";
    const n = (s.match(/<svg\b/g) || []).length; if (n > (ART[f] || 0)) svgs.push(f + ' ' + n + ' (art ' + (ART[f] || 0) + ')');
    (s.match(/uiIcon\("([a-z0-9]+)"/g) || []).forEach(x => asked.add(x.slice(8, -1)));
  });
  const missing = await J('JSON.stringify(' + JSON.stringify([...asked]) + '.filter(function(k){return!UI_ICONS[k]}))');
  ok('[icons] the guide\'s files draw no inline <svg> icon outside uiIcon() (art and geometry named: the mascot\'s face, the two progress rings, the hero\'s pointer), and every glyph they ask for is in UI_ICONS (' + asked.size + ')', !svgs.length && !missing.length, { svgs, missing });

  ok('no page errors', !errs.length, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'SOME FAILED (' + fails + ')' : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('ERR ' + e.message); process.exit(1) });
