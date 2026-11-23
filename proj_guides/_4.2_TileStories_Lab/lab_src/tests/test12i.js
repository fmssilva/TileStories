// test12i (Playwright + the installed Edge): node tests/test12i.js -> PASS/FAIL per check. Merge round P6.5: the Media, Guides and AR
// blocks designed anew on one media frame (components/media.js: the kind's tag, ONE play / expand control, the record's caption and
// credit), the old core reds' real bugs, the small fixes, by real input on the phone and on the Editor's own controls. One section per
// block (its design's measurable promises), then:
// [gallery]  each frame of the Peek strip carries the shared Full screen control; under the strip, the picture in view's own caption and
//            credit (its Media Library record); a real scroll of the strip to the second picture changes them; a real tap on the
//            control opens the viewer at that picture, whose words are the same record's.
// [ba]       Before and After: the shared Full screen control (no hand-drawn button), the Then picture's caption and credit under it; a
//            real tap on the control opens its full screen.
// [video]    its tag says what it is ("Vídeo · 0:55"), the one main Play in its middle, its words under it as the frame's caption; at rest
//            the picture drifts (the Slow Zoom look: an animation on its picture) with motion on, still under Reduce Motion; At rest =
//            Still picture (its row on 4.3, a real click) stops it.
// [model]    3D: its tag, the shared Full screen control; the Reconstruction label clear of the tag.
// [pano]     360: its tag, no Play, the shared Full screen control, its frame as wide as the card (bleed); at rest its view sweeps (the
//            yaw moves by itself with motion on, the stage drawn), At rest = Still (a real click on 4.3) holds it.
// [rest]     Video and 360 differ at rest, measured: the video has a Play at its middle and an inset 16:9 frame; the 360 has no Play, a
//            frame the card's width, and a view that turns by itself.
// [audio]    the Audio Guide's cover: the place's picture with the same main Play over it (the media frame's control); a real tap plays
//            (Pause, playing); Cover = None (a real click on 4.3) puts the Play on the panel.
// [main]     one main Button rule: Place In AR's button is the app's main Button and draws the same emphasis as Actions' main (ground,
//            words, corner, height, shadow) in the four looks; no .arfocal anywhere; the [reuse] ratchet at 0 in every kind.
// [wrap]     PT at text L: the Feedback's "Pouco útil" on one line; the guide pill's minutes ("· N min") on one line, never "min" alone.
// [compare]  Compare Points' names are world/places.js's (placeById), in PT; a renamed place reaches the block.
// [story]    a Story is "half read" only when the visitor left its page half read (a real scroll, then Back): Continue reading with the
//            minutes left; a new visitor sees its Open Row (the accent reaches it).
// [editor]   each media block's media in its own foldout on 3.3.7 (the Gallery's pictures, Before and After's, the 3D, the 360, the Audio
//            Guide's cover); 3.3.4 lists them as links (a real click opens the block's foldout); a real click on a cover picture changes
//            the phone's cover; Library › 5.1's Caption (typed) changes the gallery's caption on the phone.
// MUTATE=1 (or a list of the sections): each section's promise broken in the page; each turns its section red.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path');
const LAB = path.join(__dirname, '..');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const ALL = ['gallery', 'ba', 'video', 'model', 'pano', 'rest', 'audio', 'main', 'wrap', 'compare', 'story', 'editor'];
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ALL : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');

  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse);
  // the mutations, in the page
  const M = {
    gallery: 'galleryCapHtml=function(){return"<p data-gcap></p>"};',
    ba: 'var _ch=compareHtml;compareHtml=function(c,o,h){return _ch(c,Object.assign({},o,{full:"off"}),h).replace(/<figcaption[\\s\\S]*?<\\/figcaption>/,"")};',
    video: 'mediaDriftOn=function(){return false};',
    model: 'document.head.insertAdjacentHTML("beforeend","<style>.ts-model > .ts-recon{left:8px!important;right:auto!important}</style>");',
    pano: 'panoSweepKick=function(){};',
    rest: 'var _ph=panoHtml;panoHtml=function(c,o,h){return _ph(c,o,h).replace(/ts-media--bleed/g,"x-bleed").replace("ts-media__ctl--expand","ts-media__ctl--play")};',
    audio: 'audioCoverHtml=function(c,pl){return audioPlayBtn(pl,true)};',
    main: 'document.head.insertAdjacentHTML("beforeend","<style>.placear .ts-btn--main{box-shadow:0 0 0 6px gold!important}</style>");',
    wrap: 'document.head.insertAdjacentHTML("beforeend","<style>.ts-choice--tf .ts-choice__text,.hero .gstart__len{white-space:normal!important}.ts-choice--tf{flex-wrap:nowrap!important}.ts-choice--tf .ts-choice__opt{flex:1 1 0!important;min-width:0!important}</style>");',
    compare: 'comparePlaces=function(){return[{name:T("Ribeira Palace","Ribeira Palace"),status:"lost"},{name:T("Lisbon Cathedral","Sé de Lisboa"),status:"altered"}]};',
    story: 'storyResumes=function(b){return b.kind==="story"};',
    editor: 'BLOCK_MEDIA={};'
  };
  for (const k of MUT) if (M[k]) { await R(M[k] + '""'); console.log('MUTATION: ' + k) }
  const base = 'if(G.on)stopTour();gdStop("test");closeOverlays();D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.asked=true;LAB.previewBar=false;D.guide.mascot=false;ui.device="phone_p";ui.kq={};ui.chosen={};P.storyRead={};D.wall.theme={};';
  const prof = (style, mode, lang, text, motion) => R(base + `P.profile.style="${style}";P.profile.mode="${mode}";P.profile.lang="${lang}";P.profile.text="${text || 'l'}";P.profile.motion="${motion || 'reduced'}";emit("profileChanged","test");""`);
  const demo = async () => { await R('closeOverlays();goScreen("democard",{stop:"full",reset:true});renderAll(false);""'); await W(500) };
  const bid = kind => R(`(LAB.demoCard.filter(function(x){return x.kind===${JSON.stringify(kind)}})[0]||{}).id`);
  const at = async kind => { const id = await bid(kind); await R(`var e=scr.querySelector('[data-ref="b:${id}"]');if(e)scr.scrollTop=Math.max(0,e.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-90);""`); await W(300); return `[data-ref="b:${id}"]` };
  const openEd = async (tab, folds) => { await R(`ui.tab="${tab}";ui.level=1;ui.op={};${JSON.stringify(folds)}.forEach(function(k){ui.op[k]=true});if("${tab}"==="places")ui.m.poi="painting";renderEditor();""`); await W(400) };
  const tapIn = async sel => { const l = p.locator('#ph ' + sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(450); return true };
  const tapEd = async sel => { const l = p.locator('#ed ' + sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(450); return true };
  const rec = id => J(`(function(){var r=mediaRec("media:${id}");return{cap:L(r.caption),credit:mediaCredit(r)}})()`);
  // a frame's shared control: its kind, its place in the frame, and whether the frame holds any other button of its own
  const frame = sel => J(`(function(){var f=scr.querySelector('${sel}');if(!f)return null;var r=f.getBoundingClientRect(),c=f.querySelector(":scope > .ts-media__ctl"),b=c&&c.querySelector(".ts-ibtn"),q=b&&b.getBoundingClientRect(),s=scr.getBoundingClientRect(),t=f.querySelector(":scope > .ts-media__tag");
    return{w:Math.round(r.width),h:Math.round(r.height),scrW:Math.round(s.width),left:Math.round(r.left-s.left),ctl:c?c.className.replace(/.*ts-media__ctl--/,""):"",main:!!(b&&b.classList.contains("ts-ibtn--main")),over:!!(b&&b.classList.contains("ts-ibtn--over-media")),
      dx:q?Math.round(q.left+q.width/2-(r.left+r.width/2)):null,dy:q?Math.round(q.top+q.height/2-(r.top+r.height/2)):null,cr:q?Math.round(r.right-q.right):null,cb:q?Math.round(r.bottom-q.bottom):null,
      own:f.querySelectorAll(":scope > button:not(.ts-recon)").length,tag:t?t.textContent.trim():"",tagBox:t?(function(x){return[x.left,x.top,x.right,x.bottom].map(Math.round)})(t.getBoundingClientRect()):null}})()`);
  await prof('premium', 'light', 'pt'); await demo();

  // ---------- [gallery] ----------
  let s = await at('gallery');
  const g0 = await J(`(function(){var e=scr.querySelector('${s}'),fr=e.querySelectorAll(".el-car > .ts-media"),cp=e.querySelector("[data-gcap]");return{n:fr.length,ctl:[].filter.call(fr,function(f){return f.querySelector(":scope > .ts-media__ctl--expand .ts-ibtn")}).length,cap:cp?cp.textContent:"",refs:[].map.call(fr,function(f){return f.dataset.mref})}})()`);
  const r1 = await rec(g0.refs[0].slice(6)), r2 = await rec(g0.refs[1].slice(6));
  const strip = await p.locator(`#ph ${s} .el-car`).boundingBox();
  await p.mouse.move(strip.x + strip.width * 0.5, strip.y + strip.height * 0.5); await p.mouse.wheel(strip.width * 0.85, 0); await W(900);
  const g1 = await J(`(scr.querySelector('${s} [data-gcap]')||{}).textContent||""`);
  await R(`scr.querySelector('${s} .el-car').scrollLeft=0;""`); await W(400);
  const gv = await tapIn(`${s} .el-car > .ts-media:first-child .ts-media__ctl .ts-ibtn`);
  const g2 = await J('{view:ui.view,at:ui.viewerAt,words:(ph.querySelector(".viewer .vcapt")||{}).textContent||""}');
  ok('[gallery] each frame of the strip carries the shared Full screen control; under it the picture in view\'s own caption and credit (its record\'s); a real scroll of the strip changes them to the next picture\'s; a real tap on the control opens the viewer there, saying the same record\'s words',
    g0.n >= 3 && g0.ctl === g0.n && g0.cap.indexOf(r1.cap) === 0 && g0.cap.indexOf(r1.credit) > 0 && g1.indexOf(r2.cap) === 0 && gv && g2.view === 'viewer' && g2.at === 0 && g2.words.indexOf(r1.cap) === 0 && g2.words.indexOf(r1.credit) > 0, { g0, g1, g2, r1: r1.cap, r2: r2.cap });
  await R('back();""'); await W(300);
  tsec('gallery');

  // ---------- [ba] ----------
  await demo(); s = await at('before_after');
  const ba = await frame(`${s} .ts-compare`), baCap = await J(`(scr.querySelector('${s} .ts-media__caption')||{}).textContent||""`), rb = await rec('paco_before_1755');
  const bo = await tapIn(`${s} .ts-compare .ts-media__ctl .ts-ibtn`); const bv = await R('ui.view');
  ok('[ba] Before and After: the shared Full screen control at the frame\'s corner (no button of its own), its Then picture\'s caption and credit under it; a real tap on the control opens its full screen',
    !!ba && ba.ctl === 'expand' && ba.own === 0 && ba.cr <= 8 && ba.cb <= 8 && baCap.indexOf(rb.cap) === 0 && baCap.indexOf(rb.credit) > 0 && bo && bv === 'compare', { ba, baCap, bv });
  await R('closeOverlays();back();""'); await W(300);
  tsec('ba');

  // ---------- [video] ----------
  await prof('premium', 'light', 'pt', 'l', 'phone'); await demo(); s = await at('video');
  const vid = await frame(`${s} .el-vid`);
  const drift = () => J(`(function(){var i=scr.querySelector('${s} .el-vid > img');return i?getComputedStyle(i).animationName:"(none)"})()`);
  const vd1 = await drift(), vcap = await J(`(scr.querySelector('${s} .ts-media__caption')||{}).textContent||""`);
  await prof('premium', 'light', 'pt', 'l', 'reduced'); await demo(); s = await at('video'); const vd2 = await drift();
  await prof('premium', 'light', 'pt', 'l', 'phone'); await openEd('card', ['s3', 's3b', 'bs:media', 'bd:video']);
  const stillClick = await tapEd('[data-set="@D.card.blockDefs.video.o.rest"][data-v="still"]'); await demo(); s = await at('video'); const vd3 = await drift();
  await R('D.card.blockDefs.video.o.rest="moving";""');
  ok('[video] its tag says what it is ("Vídeo · 0:55"), the one main Play at its middle (over the picture), its words under it as the caption; at rest its picture drifts (motion on), still under Reduce Motion; At rest = Still picture (a real click on 4.3) stops it',
    !!vid && /^Vídeo · 0:55$/.test(vid.tag) && vid.ctl === 'play' && vid.main && vid.over && Math.abs(vid.dx) <= 1 && Math.abs(vid.dy) <= 1 && vid.own === 0 && /^Da praça ao castelo/.test(vcap) &&
    vd1 === 'ts-media-drift' && vd2 === 'none' && stillClick && vd3 === 'none', { vid, vcap, vd1, vd2, vd3 });
  tsec('video');

  // ---------- [model] ----------
  await prof('premium', 'light', 'pt'); await demo(); s = await at('model_3d');
  const md = await frame(`${s} .ts-model`), rc = await J(`(function(){var e=scr.querySelector('${s} .ts-model > .ts-recon');return e?(function(x){return[x.left,x.top,x.right,x.bottom].map(Math.round)})(e.getBoundingClientRect()):null})()`);
  const clear = !rc || !md.tagBox || rc[0] >= md.tagBox[2] || rc[2] <= md.tagBox[0] || rc[1] >= md.tagBox[3] || rc[3] <= md.tagBox[1];
  const mo = await tapIn(`${s} .ts-model .ts-media__ctl .ts-ibtn`); const mv = await R('ui.view');
  ok('[model] 3D: its tag ("Modelo 3D"), the shared Full screen control at its corner (no button of its own), the Reconstruction label clear of the tag; a real tap on the control opens its full screen',
    !!md && md.tag === 'Modelo 3D' && md.ctl === 'expand' && md.own === 0 && clear && mo && mv === 'model', { md, rc, mv });
  await R('closeOverlays();back();""'); await W(300);
  tsec('model');

  // ---------- [pano] [rest] ----------
  await prof('premium', 'light', 'pt', 'l', 'phone'); await demo(); s = await at('panorama_360');
  const pn = await frame(`${s} .ts-pano`);
  const key = await R(`JSON.parse(scr.querySelector('${s} [data-pano]').dataset.cfg).key`);
  await p.waitForFunction(sel => LAB.run(`!!scr.querySelector('${sel} .ts-pano--ready')`), s, { timeout: 30000 }).catch(() => {});
  const y0 = await R(`PANO_STATE["${key}"]?PANO_STATE["${key}"].yaw:-1`); await W(2600); const y1 = await R(`PANO_STATE["${key}"]?PANO_STATE["${key}"].yaw:-1`);
  await openEd('card', ['s3', 's3b', 'bs:media', 'bd:panorama_360']);
  const pStill = await tapEd('[data-set="@D.card.blockDefs.panorama_360.o.rest"][data-v="still"]'); await demo(); s = await at('panorama_360'); await W(1500);
  const y2 = await R(`PANO_STATE["${key}"].yaw`); await W(2000); const y3 = await R(`PANO_STATE["${key}"].yaw`);
  await R('D.card.blockDefs.panorama_360.o.rest="sweep";""');
  const swept = ((y1 - y0 + 360) % 360);
  ok('[pano] 360: its tag ("Vista 360"), no Play, the shared Full screen control, its frame as wide as the card; at rest its view sweeps by itself (motion on, the stage drawn: the yaw moved about 6° a second); At rest = Still (a real click on 4.3) holds it',
    !!pn && pn.tag === 'Vista 360' && pn.ctl === 'expand' && pn.own === 0 && pn.w === pn.scrW && pn.left === 0 && y0 >= 0 && swept > 4 && swept < 30 && pStill && y3 === y2, { pn, y0, y1, y2, y3 });
  ok('[rest] Video and 360 differ at rest, measured (not only the icon): the video\'s frame inset and 16:9 with a Play at its middle; the 360\'s frame the card\'s width with no Play, and its view turning by itself',
    !!vid && !!pn && vid.ctl === 'play' && pn.ctl !== 'play' && vid.left > 0 && Math.abs(vid.w / vid.h - 16 / 9) < 0.03 && pn.w === pn.scrW && pn.w > vid.w && swept > 4, { video: [vid.w, vid.h, vid.left, vid.ctl], pano: [pn.w, pn.h, pn.left, pn.ctl], swept });
  tsec('pano');

  // ---------- [audio] ----------
  await prof('premium', 'light', 'pt'); await demo(); s = await at('audio_guide');
  const au = await frame(`${s} .audio__cover`);
  const ap = await tapIn(`${s} .audio__cover [data-aplay]`); const au2 = await J(`(function(){var a=scr.querySelector('${s} [data-audio]'),b=a.querySelector("[data-aplay]");return{playing:a.classList.contains("playing"),aria:b&&b.getAttribute("aria-label"),inCover:!!b.closest(".audio__cover")}})()`);
  await openEd('card', ['s3', 's3b', 'bs:listen', 'bd:audio_guide']);
  const aNone = await tapEd('[data-set="@D.card.blockDefs.audio_guide.o.cover"][data-v="none"]'); await demo(); s = await at('audio_guide');
  const au3 = await J(`(function(){var a=scr.querySelector('${s} [data-audio]'),b=a&&a.querySelector("[data-aplay]");return{cover:!!a.querySelector(".audio__cover"),over:!!(b&&b.classList.contains("ts-ibtn--over-media")),main:!!(b&&b.classList.contains("ts-ibtn--main"))}})()`);
  await R('D.card.blockDefs.audio_guide.o.cover="picture";""');
  ok('[audio] the Audio Guide\'s cover: the place\'s picture with the same main Play over it (the media frame\'s control); a real tap plays it (Pause, playing); Cover = None (a real click on 4.3) puts the Play on the panel',
    !!au && au.ctl === 'play' && au.main && au.over && ap && au2.playing && au2.aria === 'Pausar' && au2.inCover && aNone && !au3.cover && au3.main && !au3.over, { au, au2, au3 });
  tsec('audio');

  // ---------- [main] ----------
  const emph = sel => J(`(function(){var e=scr.querySelector('${sel}');if(!e)return null;var c=getComputedStyle(e);return[c.backgroundColor,c.color,c.borderTopLeftRadius,Math.round(e.getBoundingClientRect().height),c.boxShadow,c.fontWeight,c.fontSize].join("|")})()`);
  const mains = {};
  for (const [st, md2] of [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']]) {
    await prof(st, md2, 'pt'); await demo();
    const a1 = await at('place_in_ar'), ar = await emph(`${a1} .ts-btn--main`); const a2 = await at('actions'), ac = await emph(`${a2} .apills .ts-btn--main`);
    mains[st + '/' + md2] = { ar, ac };
  }
  const arfocal = await R('!!document.querySelector(".arfocal")||[].some.call(document.styleSheets,function(s){try{return[].some.call(s.cssRules,function(r){return/arfocal/.test(r.selectorText||"")})}catch(e){return false}})');
  const ratchet = JSON.parse(fs.readFileSync(path.join(LAB, 'tools', 'block_ratchet.json'), 'utf8'));
  ok('[main] one main Button rule: Place In AR\'s button is the app\'s main Button and draws the same emphasis as Actions\' main (ground, words, corner, height, shadow, weight, size) in the four looks; no .arfocal anywhere; the [reuse] ratchet at 0 in every kind',
    Object.values(mains).every(x => x.ar && x.ar === x.ac) && !arfocal && Object.keys(ratchet.reuse || {}).length === 0, { mains, arfocal, reuse: ratchet.reuse });
  tsec('main');

  // ---------- [wrap] ----------
  await prof('premium', 'light', 'pt', 'l'); await demo(); s = await at('feedback');
  const lines = sel => J(`(function(){var out=[];scr.querySelectorAll('${sel}').forEach(function(e){var rg=document.createRange();rg.selectNodeContents(e);var tops={};[].forEach.call(rg.getClientRects(),function(r){if(r.width>0.5)tops[Math.round(r.top)]=1});out.push([e.textContent.trim(),Object.keys(tops).length])});return out})()`);
  const fb = await lines(`${s} .ts-choice__text`);
  await R('closeOverlays();goScreen("main",{stop:"full",reset:true});renderAll(false);scr.scrollTop=0;""'); await W(600);
  const pill = await J(`(function(){var e=ph.querySelector(".hero .gstart__len");if(!e)return null;var rg=document.createRange();rg.selectNodeContents(e);var tops={};[].forEach.call(rg.getClientRects(),function(r){if(r.width>0.5)tops[Math.round(r.top)]=1});return[e.textContent,Object.keys(tops).length]})()`);
  ok('[wrap] PT at text L: the Feedback\'s "Pouco útil" (and "Útil") each on one line; the guide pill\'s length ("· N min") on one line, never "min" alone',
    fb.length === 2 && fb.some(x => x[0] === 'Pouco útil') && fb.every(x => x[1] === 1) && !!pill && /min|curta/.test(pill[0]) && pill[1] === 1, { fb, pill });
  tsec('wrap');

  // ---------- [compare] ----------
  await prof('premium', 'light', 'pt'); await demo(); s = await at('compare_points');
  const names = () => J(`[].map.call(scr.querySelectorAll('${s} .cond__name'),function(e){return e.textContent.trim()})`);
  const n0 = await names(), want = await J('comparePlaces({kind:"compare_points"}).map(function(p){return wordIn(p.name,"pt")})');
  await R('placeById("domed_church").name.pt="Igreja da cúpula azul";renderPhone(false);""'); await W(300); s = await at('compare_points'); const n1 = await names();
  await R('placeById("domed_church").name.pt="Igreja da cúpula";renderPhone(false);""');
  ok('[compare] Compare Points\' names are world/places.js\'s (placeById), in PT ("O Paço da Ribeira", "Igreja da cúpula"); a renamed place reaches the block',
    n0.length === 2 && JSON.stringify(n0) === JSON.stringify(want) && n0[0] === 'O Paço da Ribeira' && n1[1] === 'Igreja da cúpula azul', { n0, want, n1 });
  tsec('compare');

  // ---------- [story] ----------
  await prof('premium', 'light', 'en', 'm'); await R('pointOpen("painting");goScreen("main",{stop:"full",reset:true});renderAll(false);""'); await W(400);
  s = '[data-ref="b:b_story"]'; await R(`var e=scr.querySelector('${s}');scr.scrollTop=Math.max(0,e.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-90);""`); await W(300);
  const st0 = await J(`{orow:!!scr.querySelector('${s} .bprev > .ts-openrow'),resume:!!scr.querySelector('${s} .resume')}`);
  await tapIn(`${s} .bprev > .ts-openrow`); const sv = await R('ui.view');
  const box = await p.locator('#ph').boundingBox(); await p.mouse.move(box.x + box.width / 2, box.y + box.height * 0.6);
  const mid = await R('Math.round((scr.scrollHeight-scr.clientHeight)/2)');
  for (let i = 0; i < 12 && (await R('scr.scrollTop')) < mid; i++) { await p.mouse.wheel(0, 120); await W(80); }
  await W(300); await tapIn('[data-go="back"], .ts-topbar [data-back], [data-pgback]').then(async okb => { if (!okb) await R('back();""') }); await W(500);
  await R(`var e=scr.querySelector('${s}');if(e)scr.scrollTop=Math.max(0,e.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-90);""`); await W(300);
  const st1 = await J(`{read:storyReadOf(),orow:!!scr.querySelector('${s} .bprev > .ts-openrow'),words:(scr.querySelector('${s} .resume .ts-btn')||{}).textContent||"",left:storyMinsLeft({kind:"story"})}`);
  await R('P.storyRead={};renderPhone(false);""');
  ok('[story] a new visitor sees the Story\'s Open Row (no Continue reading); its page read about half way (a real scroll) and left: Continue reading with the minutes left, the Open Row gone',
    st0.orow && !st0.resume && sv === 'story' && st1.read > 0.3 && st1.read < 0.95 && !st1.orow && new RegExp('Continue reading · ' + st1.left + ' min left').test(st1.words), { st0, sv, st1 });
  tsec('story');

  // ---------- [editor] ----------
  await prof('premium', 'light', 'en', 'm'); await demo();
  await openEd('places', ['n:3.3', 'poi:painting', 'n:3.3.7', 'mcard', 'cb:b_gal', 'cb:b_ba', 'cb:b_3d', 'cb:b_360', 'cb:b_audio', 'pl:gal', 'pl:media', 'pl:m3d', 'pl:pano', 'pl:audio']);
  const inPlace = await J(`[["cb:b_gal","pl:gal"],["cb:b_ba","pl:media"],["cb:b_3d","pl:m3d"],["cb:b_360","pl:pano"],["cb:b_audio","pl:audio"]].map(function(x){var f=ed.querySelector('[data-fo="'+x[0]+'"] [data-fo="'+x[1]+'"]');return x[1]+":"+(f?f.closest("[data-node]").dataset.node:"none")})`);
  const covers = await J(`[].map.call(ed.querySelectorAll('[data-fo="pl:audio"] [data-cbpic]'),function(b){return b.dataset.cbpic})`);
  const pick = covers.filter(x => /paco_gallery_2/.test(x))[0];
  const cv = pick && await tapEd(`[data-cbpic="${pick}"]`); await W(300); await demo();
  const coverSrc = await R(`var i=null;LAB.demoCard.forEach(function(){});(function(){var b=D.poi.card.filter(function(x){return x.kind==="audio_guide"})[0];return b&&b.c&&b.c.cover})()`);
  await openEd('places', ['n:3.3', 'poi:painting', 'n:3.3.4', 'pl:mediarefs']);
  const refs = await J(`[].map.call(ed.querySelectorAll('[data-fo="pl:mediarefs"] [data-gonode]'),function(b){return b.dataset.gonode})`);
  const gone = await tapEd('[data-fo="pl:mediarefs"] [data-gonode="3.3.7|cb:b_gal"]');
  const opened = await J(`{tab:ui.tab,open:!!(ed.querySelector('[data-fo="cb:b_gal"]')||{}).open,pics:!!ed.querySelector('[data-fo="cb:b_gal"] [data-fo="pl:gal"] [data-gal]')}`);
  // Library › 5.1: a picture's Caption (typed) reaches the gallery's caption on the phone
  await openEd('library', ['ml:all', 'ml:r:paco_gallery_1']);
  const capField = p.locator('#ed [data-mlcap] [data-kw="en"], #ed textarea[data-mlcap], #ed input[data-mlcap]').first();
  let typed = false; if (await capField.count()) { await capField.scrollIntoViewIfNeeded(); await capField.click(); await capField.fill('The royal procession of 1662'); await W(500); typed = true }
  await prof('premium', 'light', 'en', 'm'); await demo(); s = await at('gallery'); const gcap = await J(`(scr.querySelector('${s} [data-gcap]')||{}).textContent||""`);
  ok('[editor] each media block\'s media in its own foldout on 3.3.7 (the Gallery\'s pictures, Before and After, the 3D, the 360, the Audio Guide\'s cover); a real click on a cover picture is that block\'s cover; 3.3.4 lists them as links and a real click opens the block\'s foldout with its pictures; Library › 5.1\'s Caption, typed, is the gallery\'s caption on the phone',
    inPlace.every(x => /:3\.3\.7$/.test(x)) && !!cv && /paco_gallery_2/.test(coverSrc || '') && refs.length === 5 && refs.every(x => /^3\.3\.7\|cb:b_/.test(x)) && gone && opened.open && opened.pics && typed && /^The royal procession of 1662/.test(gcap), { inPlace, cv, coverSrc, refs, opened, typed, gcap });
  tsec('editor');

  ok('no page error', errs.length === 0, errs.slice(0, 5));
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL crash ' + e.message); process.exit(1) });
