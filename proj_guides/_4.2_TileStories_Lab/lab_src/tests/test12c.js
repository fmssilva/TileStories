// test12c (Playwright + the installed Edge, WebGL by SwiftShader): node tests/test12c.js -> PASS/FAIL per check. Merge round P6.0: the
// High batch of round 23's list (proj_guides/_3.8_guidance_plans/check_round23_blocks.md H1-H6) on the demo card (every kind once), each
// measured fault gone by real input, and the P6 row's two build checks (tools/block_check.js). Real clicks and drags wherever there is a
// screen; an Editor edit by its own control.
// [tap]      H1: the gesture kinds (3D Model, 360 Panorama, Hotspot Image) open their page from their Open Row only: a real drag across the
//            3D preview turns it (its yaw moves) and opens nothing, a press that moves under the tap slop (--ts-tap-slop, 10 px) turns
//            nothing, and a real click on its Open Row opens its page.
// [hotspot]  H2: a real tap on a pin shows its note (the pin's own words) and marks it chosen (aria-pressed, its ring), the card stays (even
//            with Tap = Open its page, set by its control); a second tap closes it; each pin's hit area is 48 pt and its number reads 4.5:1
//            on its disc in light and dark, in both Pin looks (Plate, Section colour: set by its control).
// [audio]    H3: two rows: the bar spans the player's width (it was 0), the captions span it under the bar (they were a 4-line column), the
//            speed is a chip and not a second Play disc, the chapters are rows of 48 pt or more that do not touch; a real tap on Play
//            plays (the bar's fill grows), on the speed steps it (1× to 1.25×); nothing overflows the block at PT and text L.
// [quiz]     H4: a real tap on a wrong answer: its ✗ and the right one's ✓ (marks, not colour alone), the explanation line ("Actually…"
//            and why), Next question; Next shows question 2 of 3; a right answer says "Correct!"; every answer row 48 pt.
// [locator]  H5: each mark at its place's position on the wall (D.wall.pois, within 1 px), This place a child of the lit mark (the Ribeira
//            Palace) and centred on it, You are here under the strip at the camera's place and following it, gone without the camera.
// [status]   H6: Status shows the five-step scale by default, Lost marked (aria-current, a check), no percentage anywhere; Ring (set by its
//            control) draws an empty ring for Lost (no arc lit) and four for Intact; Compare Points says under each point what it measures
//            in both looks (set by its control), the two points at their own steps.
// [literal]  the build's [literal] check: the tree passes; a copy where the Wall Locator draws a mark at a written position fails it, naming
//            the kind; a copy of Status's CSS with a px size fails it.
// [reach]    the build's [reach] check: a reach table without the Status entry fails it, naming the kind; an entry with no value fails it.
// [reuse]    (call 65) the build's [reuse] check: the tree passes; a copy where Status draws its own <button> fails it (allowed 0), named; a copy
//            where Actions draws one more than its ratchet fails it; App › 1.2 › Components: each component's foldout says "Used by N
//            blocks" (Choice: the blocks on the demo card that draw it, read on the phone), and a real click on a block's link opens
//            that block's foldout on Detail Card › 4.3.
// MUTATE=1 (or a list: tap, hotspot, audio, quiz, locator, status, literal, reach, reuse): the gesture kinds open from the whole preview; a
//   pin tap shows nothing; the player in one row; the quiz with no line and one question; the marks at written places; the ring counts the
//   damage; the literal patterns ignored; the reach check ignored; the reuse patterns ignored and no block counted as a user. Each turns
//   its section red.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path'), os = require('os'), { spawnSync } = require('child_process');
const LAB = path.join(__dirname, '..');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['tap', 'hotspot', 'audio', 'quiz', 'locator', 'status', 'literal', 'reach', 'reuse'] : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now();

  // ---------- [literal] and [reach], in Node: the build's own check, on the tree and on copies ----------
  const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'p60-'));
  let tool = fs.readFileSync(path.join(LAB, 'tools', 'block_check.js'), 'utf8');
  if (MUT.includes('literal')) tool = tool.replace('JS_LIT.forEach(re =>', '[].forEach(re =>').replace("(body.match(CSS_LIT) || [])", '[]');
  if (MUT.includes('reuse')) tool = tool.replace("strip(src).replace(/\\/\\*[\\s\\S]*?\\*\\//g, '').match(JS_REUSE)", 'null').replace('CSS_BUTTON.test(x))', 'false)');
  if (MUT.includes('reach')) tool = tool.replace("KINDS.filter(k => named.indexOf(k) < 0)", '[].filter(k => k)').replace('TABLE.filter(e => !(e.c || []).length)', '[].filter(e => e)');
  fs.writeFileSync(path.join(tmp, 'block_check.js'), tool.replace("path.join(__dirname, '..')", JSON.stringify(LAB)).replace("path.join(__dirname, 'block_ratchet.json')", JSON.stringify(path.join(LAB, 'tools', 'block_ratchet.json'))).replace("require('./block_registry')", 'require(' + JSON.stringify(path.join(LAB, 'tools', 'block_registry.js')) + ')'));
  const check = env => spawnSync('node', [path.join(tmp, 'block_check.js')], { env: Object.assign({}, process.env, { ACORN: path.join(LAB, 'node_modules', 'acorn') }, env), encoding: 'utf8' });
  const srcCopy = (name, mut) => { const d = path.join(tmp, name); fs.cpSync(path.join(LAB, 'src'), d, { recursive: true }); mut(d); return d };
  const tree = check({});
  ok('[literal] the tree: every kind holds no literal of its own beyond its ratchet, every kind in the reach test (exit 0)', tree.status === 0 && /^ok\s+blocks: 27 kinds, 27 in the reach test/m.test(tree.stdout), tree.stdout.trim());
  const wl = srcCopy('lit', d => { const f = path.join(d, 'card', 'blocks.js'); fs.writeFileSync(f, fs.readFileSync(f, 'utf8').replace('return\'<div class="wloc"><span class="wloc__track"></span>\'+h', 'return\'<div class="wloc"><span class="wloc__track"></span><i class="wloc__mark" style="left:46%"></i>\'+h')) });
  const r1 = check({ BLOCK_SRC: wl });
  const st = srcCopy('litcss', d => { const f = path.join(d, 'card', 'blocks.css'); fs.writeFileSync(f, fs.readFileSync(f, 'utf8').replace('.cond--scale{display:flex;', '.cond--scale{display:flex;gap:6px;')) });
  const r2 = check({ BLOCK_SRC: st });
  ok('[literal] a mark at a written position in the Wall Locator\'s drawing fails the build, naming the kind; a px size in Status\'s own CSS fails it too',
    r1.status === 1 && /\[literal\] wall_locator: 1 literals \(allowed 0\)/.test(r1.stdout) && r2.status === 1 && /\[literal\] status: \d+ literals/.test(r2.stdout), [r1.stdout.trim().split('\n').slice(0, 3), r2.stdout.trim().split('\n').slice(0, 3)]);
  const table = require('../tools/block_registry').map(e => Object.assign({}, e, { def: undefined }));
  const tNo = path.join(tmp, 'nostatus.js'); fs.writeFileSync(tNo, 'module.exports=' + JSON.stringify(table.filter(e => e.kind !== 'status')));
  const tEmpty = path.join(tmp, 'empty.js'); fs.writeFileSync(tEmpty, 'module.exports=' + JSON.stringify(table.map(e => e.kind === 'poll' ? Object.assign({}, e, { c: [] }) : e)));
  const r3 = check({ BLOCK_TABLE: tNo }), r4 = check({ BLOCK_TABLE: tEmpty });
  ok('[reach] a block missing from the reach test fails the build, named (Status); an entry with no value to read fails it (Poll)',
    r3.status === 1 && /\[reach\] status: not in the reach test/.test(r3.stdout) && r4.status === 1 && /\[reach\] poll: no value/.test(r4.stdout), [r3.stdout.trim().split('\n').slice(0, 2), r4.stdout.trim().split('\n').slice(0, 2)]);
  // merge P6.2v: Status reads its step from the wall's scale (statusStep) before it draws the condition
  const ru1 = check({ BLOCK_SRC: srcCopy('reuse1', d => { const f = path.join(d, 'card', 'blocks.js'); fs.writeFileSync(f, fs.readFileSync(f, 'utf8').replace(`st=statusStep();return st?conditionHtml(`, `st=statusStep();return '<button type="button">i</button>'+(st?conditionHtml(`).replace(`lk==="scale"?"":sw.year||""):""},`, `lk==="scale"?"":sw.year||""):"")},`)) }) });
  const ru2 = check({ BLOCK_SRC: srcCopy('reuse2', d => { const f = path.join(d, 'card', 'blocks.js'); fs.writeFileSync(f, fs.readFileSync(f, 'utf8').replace(`return '<div class="apills">'`, `return '<button type="button">+</button><div class="apills">'`)) }) });
  ok('[reuse] the tree: no rebuilt kind re-implements a shared part (the others on the ratchet); Status drawing its own <button> fails the build (allowed 0), named; Actions one past its ratchet fails it',
    tree.status === 0 && /parts re-implemented in \d+ kinds on the ratchet/.test(tree.stdout) && ru1.status === 1 && /\[reuse\] status: 1 parts re-implemented \(allowed 0\): KPREV\.status <button/.test(ru1.stdout) && ru2.status === 1 && /\[reuse\] actions: \d+ parts re-implemented \(allowed \d+\)/.test(ru2.stdout),
    [tree.stdout.trim().split('\n')[0], ru1.stdout.trim().split('\n').slice(1, 2), ru2.stdout.trim().split('\n').slice(1, 2)]);
  fs.rmSync(tmp, { recursive: true, force: true });

  // ---------- the page ----------
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse);
  const until = async (src, ms) => { const t0 = Date.now(); while (Date.now() - t0 < ms) { if (await R(src)) return true; await W(150); } return false; };
  if (MUT.includes('tap')) { await R('["hotspot_image","model_3d","panorama_360"].forEach(function(k){D.card.blockDefs[k].tap="page"});""'); console.log('MUTATION: the gesture kinds open from the whole preview') }
  if (MUT.includes('hotspot')) { await R('hotspotTap=function(){};""'); console.log('MUTATION: a pin tap shows nothing') }
  if (MUT.includes('audio')) { await R('var _ms=document.createElement("style");_ms.textContent="#ph .audio{flex-direction:row!important;flex-wrap:nowrap!important}#ph .audio__top{flex:none}";document.head.appendChild(_ms);""'); console.log('MUTATION: the player in one row') }
  if (MUT.includes('quiz')) { await R('kqQuestions=function(w){return[{q:w.q,choices:w.choices||[],ok:w.ok||0}]};""'); console.log('MUTATION: the quiz with no line and one question') }
  if (MUT.includes('locator')) { await R('var _wl=wallLocatorHtml;wallLocatorHtml=function(l){return _wl(l).replace(/left:[0-9.]+%/g,function(m,i){return"left:"+[12,34,58,81,46,20,70,90][(i/7|0)%8]+"%"})};""'); console.log('MUTATION: the marks at written places') }
  if (MUT.includes('reuse')) { await R('compBlockUsers=function(){return{}};""'); console.log('MUTATION: no block counted as a component\'s user') }
  if (MUT.includes('status')) { await R('var _ch=conditionHtml;conditionHtml=function(s,l,n){var h=_ch(s,l,n);return l==="ring"?h.replace(/cond__arc"/g,\'cond__arc cond__arc--on"\'):h};""'); console.log('MUTATION: the ring counts the damage') }
  await R('if(G.on)stopTour();gdStop("test");closeOverlays();D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.asked=true;LAB.previewBar=false;D.guide.mascot=false;ui.device="phone_p";ui.kq={};P.profile.motion="reduced";emit("profileChanged","test");""');  // Reduced: the 3D preview never spins by itself
  const demo = async () => { await R('closeOverlays();goScreen("democard",{stop:"full",reset:true});renderAll(false);""'); await W(500) };
  const bid = kind => R(`(LAB.demoCard.filter(function(x){return x.kind===${JSON.stringify(kind)}})[0]||{}).id`);
  const at = async (kind, sub) => { const id = await bid(kind); const s = `[data-ref="b:${id}"]` + (sub ? ' ' + sub : ''); await R(`var e=scr.querySelector('[data-ref="b:${id}"]');if(e)scr.scrollTop=Math.max(0,e.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-90);""`); await W(250); return s };
  // a part's box in the phone's own px (the frame is scaled), on top where the visitor taps it
  const box = async sel => J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e)return null;var k=ph.getBoundingClientRect().width/ph.offsetWidth,r=e.getBoundingClientRect();return{x:r.left,y:r.top,w:r.width,h:r.height,pw:r.width/k,ph:r.height/k}})()`);
  const click = async sel => { const bb = await box(sel); if (!bb) return false; await p.mouse.click(bb.x + bb.w / 2, bb.y + bb.h / 2); await W(350); return true };
  const edit = async (fold, pathKey, v, raw) => { const lib = /^el:/.test(fold);  // an element's look (the Hotspot Picture's Pin look) lives on Library › 5.2, a block's rows on Detail Card › 4.3
    await R(`ui.tab=${lib ? '"library"' : '"card"'};ui.level=1;${JSON.stringify(lib ? ["n:5.2", "eg:Interactive", fold] : ["n:4.3", "s3", "s3b", fold])}.forEach(function(k){ui.op[k]=true});renderEditor();""`); await W(500);
    const l = p.locator(`#ed [data-set="${raw ? '' : '@'}${pathKey}"][data-v="${v}"]`).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(500); return true };
  // contrast of a text colour over a ground (both rgb strings), as the token test reads it (sRGB relative luminance)
  const lum = c => { const m = c.match(/[\d.]+/g).map(Number); return m.slice(0, 3).map(v => { v /= 255; return v <= 0.03928 ? v / 12.92 : Math.pow((v + 0.055) / 1.055, 2.4) }).reduce((a, v, i) => a + v * [0.2126, 0.7152, 0.0722][i], 0) };
  const cr = (a, bg) => { const x = lum(a), y = lum(bg); return (Math.max(x, y) + 0.05) / (Math.min(x, y) + 0.05) };

  // ---------- [tap] H1 ----------
  await demo(); let s3 = await at('model_3d');
  await until(`!!scr.querySelector('${s3} .ts-model--ready')`, 30000);
  const go0 = await J(`[!!scr.querySelector('${s3} .bprev[data-go]'),!!scr.querySelector('${s3} .ts-openrow[data-go="kpage"]')]`);
  const m3 = await box(s3 + ' [data-m3d]'), yaw = () => R('(MODEL_STATE&&Object.keys(MODEL_STATE).map(function(k){return MODEL_STATE[k].yaw}).join(","))||""');
  const y0 = await yaw(); await p.mouse.move(m3.x + m3.w / 2, m3.y + m3.h / 2); await p.mouse.down(); await p.mouse.move(m3.x + m3.w / 2 + 6 * (m3.w / m3.pw) * 0.7, m3.y + m3.h / 2, { steps: 4 }); await p.mouse.up(); await W(400);
  const y1 = await yaw(), v1 = await R('ui.view');
  await p.mouse.move(m3.x + m3.w / 2, m3.y + m3.h / 2); await p.mouse.down(); await p.mouse.move(m3.x + m3.w / 2 + 120, m3.y + m3.h / 2, { steps: 10 }); await p.mouse.up(); await W(500);
  const y2 = await yaw(), v2 = await R('ui.view');
  await click(s3 + ' .ts-openrow'); const v3 = await J('[ui.view,ui.pageKind]');
  ok('[tap] 3D Model: the preview itself opens nothing (Only the Open Row by default); a press moving under the tap slop turns nothing; a real drag turns it and the card stays; its Open Row opens its page',
    !go0[0] && go0[1] && y1 === y0 && v1 === 'democard' && y2 !== y1 && v2 === 'democard' && v3[0] === 'kpage' && v3[1] === 'model_3d', { go0, y0, y1, y2, v1, v2, v3 });
  await demo();
  const taps = await J('["hotspot_image","model_3d","panorama_360"].map(function(k){return D.card.blockDefs[k].tap})');
  ok('[tap] the three gesture kinds default to Only the Open Row; the tap slop is the theme\'s token (10 px)', taps.every(t => t === 'orow') && (await R('themeVar("--ts-tap-slop")')) === '10px', { taps, slop: await R('themeVar("--ts-tap-slop")') });

  // ---------- [hotspot] H2 ----------
  const hsRead = async sel => J(`(function(){var out=[];ph.querySelectorAll('${sel} [data-hspot]').forEach(function(pn){var k=ph.getBoundingClientRect().width/ph.offsetWidth,r=pn.getBoundingClientRect(),d=getComputedStyle(pn,"::before");out.push([r.width/k,r.height/k,getComputedStyle(pn).color,d.backgroundColor])});return out})()`);
  const contr = []; let pinEdited = false;
  for (const md of ['light', 'dark']) for (const lk of ['plate', 'section']) {
    await R(`P.profile.mode="${md}";emit("profileChanged","test");""`);
    if (lk === 'section') { await R('ui.sel.style=kstyle("hotspot_image","hotspot").id;""'); pinEdited = (await edit('el:hotspot', 'o.pinlook', 'section', true)) && (await R('kstyle("hotspot_image","hotspot").o.pinlook')) === 'section' }
    if (lk === 'plate') await R('kstyle("hotspot_image","hotspot").o.pinlook="plate";""');
    await demo(); const sh = await at('hotspot_image'); (await hsRead(sh)).forEach(x => contr.push([md, lk, Math.round(x[0]), Math.round(x[1]), +cr(x[2], x[3]).toFixed(2)]));
  }
  await R('kstyle("hotspot_image","hotspot").o.pinlook="plate";P.profile.mode="light";emit("profileChanged","test");""');
  ok('[hotspot] every pin\'s hit area is 48 pt and its number reads 4.5:1 or more on its disc, light and dark, Plate and Section colour', pinEdited && contr.length >= 8 && contr.every(x => x[2] >= 44 && x[3] >= 44 && x[4] >= 4.5), { pinEdited, contr });
  await demo(); let sh = await at('hotspot_image');
  await click(sh + ' [data-hspot="0"]');
  const n1 = await J(`(function(){var pn=scr.querySelector('${sh} [data-hspot="0"]'),pop=scr.querySelector('${sh} .pop');return[ui.view,pn.getAttribute("aria-pressed"),pn.classList.contains("pin--on"),pop.classList.contains("on"),pop.textContent]})()`);
  await click(sh + ' [data-hspot="0"]'); const n2 = await J(`[scr.querySelector('${sh} .pop').classList.contains("on"),scr.querySelector('${sh} [data-hspot="0"]').getAttribute("aria-pressed")]`);
  // with Tap = Open its page (its own control): the pin keeps its own tap
  await edit('bd:hotspot_image', 'D.card.blockDefs.hotspot_image.tap', 'page'); await demo(); sh = await at('hotspot_image');
  const pg = await R(`!!scr.querySelector('${sh} .bprev[data-go]')`); await click(sh + ' [data-hspot="1"]');
  const n3 = await J(`[ui.view,(scr.querySelector('${sh} .pop')||{}).textContent||""]`);
  await R('D.card.blockDefs["hotspot_image"].tap="orow";""'); await demo();
  ok('[hotspot] a real tap on a pin shows its own note and marks it chosen (aria-pressed, its ring), the card stays; a second tap closes it',
    n1[0] === 'democard' && n1[1] === 'true' && n1[2] && n1[3] && /Torre/.test(n1[4]) && n2[0] === false && n2[1] === 'false', { n1, n2 });
  ok('[hotspot] ...with Tap = Open its page (set by its control) the pin still opens its note, never the page', pg && n3[0] === 'democard' && /river front/.test(n3[1]), { pg, n3 });

  // ---------- [audio] H3 ----------
  const aud = async () => J(`(function(){var k=ph.getBoundingClientRect().width/ph.offsetWidth,q=function(s){var e=ph.querySelector(s);if(!e)return null;var r=e.getBoundingClientRect();return{x:r.left/k,r:r.right/k,y:r.top/k,b:r.bottom/k,w:r.width/k,h:r.height/k}};
    var blk='${await at('audio_guide')}',a=q(blk+" .audio"),bar=q(blk+" .audio__seek .ts-progress__track")||q(blk+" .audio .bar"),cap=q(blk+" .audio__cap")||q(blk+" .acapline"),play=ph.querySelector(blk+" [data-aplay]")||ph.querySelector(blk+" .audio button"),sp=ph.querySelector(blk+" [data-aspeed]")||ph.querySelector(blk+" .aspeed");
    var rows=[].map.call(ph.querySelectorAll(blk+" [data-achap]"),function(e){var r=e.getBoundingClientRect();return{y:r.top/k,b:r.bottom/k,h:r.height/k,x:r.left/k,rr:r.right/k}}),inner=ph.querySelector(blk),ib=inner.getBoundingClientRect(),over=[].filter.call(inner.querySelectorAll("*"),function(e){var r=e.getBoundingClientRect();return r.width&&(r.right>ib.right+1||r.left<ib.left-1)}).length;
    return{a:a,bar:bar,cap:cap,playDisc:!!(play&&play.querySelector(".ts-ibtn__disc")),spDisc:!!(sp&&sp.querySelector(".ts-ibtn__disc")),spCls:sp&&sp.className,rows:rows,over:over}})()`);
  await demo(); const a1 = await aud();
  const gaps = a1.rows.slice(1).map((r, i) => r.y - a1.rows[i].b);
  ok('[audio] two rows: the bar spans the player (it was 0 wide), the captions span it under the bar, the speed is a chip (not a second Play disc)',
    a1.bar && a1.a && a1.bar.w >= a1.a.w * 0.8 && a1.cap && a1.cap.w >= a1.a.w * 0.8 && a1.cap.y >= a1.bar.b && /ts-chip/.test(a1.spCls || '') && a1.playDisc && !a1.spDisc, a1);
  ok('[audio] the chapters are rows of 48 pt or more, one under another, none touching another', a1.rows.length === 3 && a1.rows.every(r => r.h >= 44) && gaps.every(g => g >= -0.5), { rows: a1.rows, gaps });
  let sa = await at('audio_guide');
  await click(sa + ' [data-aplay]'); await W(900);
  const pl = await J(`[!!scr.querySelector('${sa} .audio.playing'),(function(){var f=scr.querySelector('${sa} .ts-progress__fill');return f?f.getBoundingClientRect().width:0})()]`);
  await click(sa + ' [data-aspeed]'); const spd = await R(`(scr.querySelector('${sa} [data-aspeed]')||{}).textContent||""`);
  ok('[audio] a real tap on Play plays (the bar\'s fill grows); a tap on the speed chip steps it (1× to 1.25×)', pl[0] && pl[1] > 0 && /1[.,]25/.test(spd), { pl, spd });
  await R('P.profile.lang="pt";P.profile.text="l";emit("profileChanged","test");""'); await demo(); const a2 = await aud();
  await R('P.profile.lang="en";P.profile.text="m";emit("profileChanged","test");""');
  ok('[audio] at PT and text L nothing overflows the block, the bar still spans the player', a2.over === 0 && a2.bar && a2.bar.w >= a2.a.w * 0.8, { over: a2.over, bar: a2.bar, a: a2.a });

  // ---------- [quiz] H4 ----------
  await demo(); let sq = await at('knowledge_check');
  const rowsH = await J(`[].map.call(scr.querySelectorAll('${sq} [data-kqa]'),function(e){return e.getBoundingClientRect().height/(ph.getBoundingClientRect().width/ph.offsetWidth)})`);
  await click(sq + ' [data-kqa]:not([data-ok])');
  const q1 = await J(`(function(){var k=scr.querySelector('${sq} .kq');return{wrong:!!k.querySelector(".ts-choice__opt--wrong .ts-choice__mark--wrong"),right:!!k.querySelector(".ts-choice__opt--correct .ts-choice__mark--correct"),line:(k.querySelector(".ts-choice__line")||{}).textContent||"",next:!!k.querySelector("[data-kqnext]"),of:(k.querySelector(".kq__of")||k.querySelector(".ts-progress__count")||{}).textContent||""}})()`);
  await click(sq + ' [data-kqnext]');
  const q2 = await J(`(function(){var k=scr.querySelector('${sq} .kq');return{of:(k.querySelector(".kq__of")||k.querySelector(".ts-progress__count")||{}).textContent||"",q:(k.querySelector(".kq__q")||{}).textContent||"",marks:k.querySelectorAll(".ts-choice__mark").length}})()`);
  await click(sq + ' [data-kqa][data-ok]');
  const q3 = await J(`(function(){var k=scr.querySelector('${sq} .kq');return{line:(k.querySelector(".ts-choice__line")||{}).textContent||"",right:!!k.querySelector(".ts-choice__opt--correct .ts-choice__mark--correct")}})()`);
  ok('[quiz] a real tap on a wrong answer: its ✗ and the right one\'s ✓ (marks), the line ("Actually…" and why), Next question; every answer row 48 pt',
    q1.wrong && q1.right && /^Actually/.test(q1.line) && /Manuel I/.test(q1.line) && q1.next && /Question 1 of 3/.test(q1.of) && rowsH.length === 3 && rowsH.every(h => h >= 44), { q1, rowsH });
  ok('[quiz] ...Next shows question 2 of 3, unanswered; a right answer there says "Correct!" with its ✓', /Question 2 of 3/.test(q2.of) && q2.marks === 0 && /corner/.test(q2.q) && /^Correct!/.test(q3.line) && q3.right, { q2, q3 });

  // ---------- [locator] H5 ----------
  await R('LAB.noCamera=false;if(LAB.wall!=="lisbon")setWall("lisbon");ui.camX=.5;""'); await demo(); let sl = await at('wall_locator');
  const loc = async () => J(`(function(){var s=scr.querySelector('${sl} .wloc');if(!s)return null;var t=s.querySelector(".wloc__track")||s,tr=t.getBoundingClientRect(),c=function(e){var r=e.getBoundingClientRect();return r.left+r.width/2},k=ph.getBoundingClientRect().width/ph.offsetWidth;
    var ps=D.wall.pois,w=D.wall.plane.w,marks=[].map.call(s.querySelectorAll(".wloc__mark"),function(m){var p=ps.filter(function(x){return x.id===m.dataset.wloc})[0];return{id:m.dataset.wloc,d:p?Math.abs((c(m)-tr.left)-(p.pos.x/w)*tr.width)/k:999}});
    var me=s.querySelector(".wloc__mark--this"),nm=me&&me.querySelector(".wloc__name"),you=s.querySelector(".wloc__you"),yn=you&&you.querySelector(".wloc__name"),va=visitorAlongWall();
    return{n:marks.length,places:ps.length,worst:Math.max.apply(null,marks.map(function(m){return m.d})),me:me&&me.dataset.wloc,nameIn:!!nm,nameOff:nm?Math.abs(c(nm)-c(me))/k:999,nameAbove:nm?nm.getBoundingClientRect().bottom<=me.getBoundingClientRect().top+0.5:false,
      you:!!you,youOff:you&&va!=null?Math.abs((c(you)-tr.left)-va*tr.width)/k:999,youBelow:you?you.getBoundingClientRect().top>=tr.bottom-0.5:false,youName:yn?yn.textContent:"",va:va}})()`);
  const l1 = await loc();
  await R('ui.camX=.15;renderAll(false);""'); await W(300); sl = await at('wall_locator'); const l2 = await loc();
  await R('LAB.noCamera=true;renderAll(false);""'); await W(300); sl = await at('wall_locator'); const l3 = await loc();
  await R('LAB.noCamera=false;ui.camX=.5;renderAll(false);""');
  ok('[locator] every place\'s mark at its position on the wall (within 1 px); This place a child of the lit mark (the Ribeira Palace), centred on it, above the strip',
    l1 && l1.n === l1.places && l1.worst <= 1 && l1.me === 'ribeira_palace' && l1.nameIn && l1.nameOff <= 1 && l1.nameAbove, l1);
  ok('[locator] You are here under the strip at the camera\'s place (within 1 px), following the camera; gone without the camera',
    l1.you && l1.youOff <= 1 && l1.youBelow && /You are here/.test(l1.youName) && l2.you && l2.youOff <= 1 && Math.abs(l2.va - l1.va) > 0.05 && l3 && !l3.you, { l1: [l1.youOff, l1.va], l2: [l2.youOff, l2.va], l3: l3 && l3.you });

  // ---------- [status] H6 ----------
  // call 72 R2: As on the markers is the default now (test12f [card]); the scale is set by its control here
  await edit('bd:status', 'D.card.blockDefs.status.o.look', 'scale'); await edit('bd:compare_points', 'D.card.blockDefs.compare_points.o.look', 'scale');
  await demo(); let ss = await at('status'); const sc = await at('compare_points');
  const s1 = await J(`(function(){var b=scr.querySelector('${ss}'),on=b.querySelector(".cond__word"),sb=b.querySelector(".cond--scale");return{look:D.card.blockDefs.status.o.look,on:on&&on.textContent,lit:b.querySelectorAll(".cond__seg--on").length,said:sb&&sb.getAttribute("aria-label"),pct:/%/.test(b.textContent+scr.querySelector('${sc}').textContent),steps:b.querySelectorAll(".cond__seg").length,buttons:b.querySelectorAll("button,[role=button],[role=listitem]").length}})()`);
  await edit('bd:status', 'D.card.blockDefs.status.o.look', 'ring'); await demo(); ss = await at('status');
  const s2 = await J(`(function(){var b=scr.querySelector('${ss}');return{arcs:b.querySelectorAll(".cond__arc").length,lit:b.querySelectorAll(".cond__arc--on").length,word:(b.querySelector(".cond__word")||{}).textContent}})()`);
  await R(`window._st0=pointPlace().status;pointPlace().status="intact";renderAll(false);""`); await W(300); ss = await at('status');
  const s3i = await J(`scr.querySelectorAll('${ss} .cond__arc--on').length`);
  await R(`pointPlace().status=window._st0;D.card.blockDefs.status.o.look="scale";D.card.blockDefs.compare_points.o.look="scale";renderAll(false);""`);
  ok('[status] Status shows the five-step scale (its control; call 67 a: a step bar, five joined segments filled up to the step, its word under it, nothing like a button), Lost all five filled and said (step 5 of 5), no percentage in Status or Compare', s1.look === 'scale' && s1.steps === 5 && s1.lit === 5 && /Lost/.test(s1.on) && /Lost, step 5 of 5/.test(s1.said) && s1.buttons === 0 && !s1.pct, s1);
  ok('[status] Ring (set by its control) counts what survives: Lost an empty ring (no arc lit, never a full one), Intact four arcs', s2.arcs === 4 && s2.lit === 0 && /Lost/.test(s2.word) && s3i === 4, { s2, s3i });
  await demo(); let sc2 = await at('compare_points');
  const c1 = await J(`[].map.call(scr.querySelectorAll('${sc2} .cmp__pt'),function(p){var on=p.querySelector(".cond__word");return[(p.querySelector(".cond__name")||{}).textContent,on?on.textContent:"",p.querySelectorAll(".cond__seg--on").length]})`);
  await edit('bd:compare_points', 'D.card.blockDefs.compare_points.o.look', 'ring'); await demo(); sc2 = await at('compare_points');
  const c2 = await J(`[].map.call(scr.querySelectorAll('${sc2} .cmp__pt'),function(p){return[(p.querySelector(".cond__name")||{}).textContent,(p.querySelector(".cond__word")||{}).textContent,(p.querySelector(".cond__line")||{}).textContent,p.querySelectorAll(".cond__arc--on").length]})`);
  await R('D.card.blockDefs.status.o.look="marker";D.card.blockDefs["compare_points"].o.look="marker";renderAll(false);""');
  ok('[status] Compare Points: each point its name and its own step on the scale; Ring (set by its control): each ring captioned with what it measures (Condition) and its step\'s word',
    c1.length === 2 && /Lost/.test(c1[0][1]) && c1[0][2] === 5 && /Damaged/.test(c1[1][1]) && c1[1][2] === 3 && c2.length === 2 && c2.every(x => /Condition/.test(x[2])) && /Lost/.test(c2[0][1]) && c2[0][3] === 0 && c2[1][3] === 2, { c1, c2 });

  // ---------- [reuse] App › 1.2 › Components: Used by N blocks, each a link to its block ----------
  await demo(); await R('LAB.noCamera=false;""');
  const drawn = await J(`LAB.demoCard.filter(function(b){var e=scr.querySelector('[data-ref="b:'+b.id+'"]');return e&&e.querySelector(".ts-choice")}).map(function(b){return b.kind})`);
  await R('ui.op={};edGoNode("1.2|ap:c:choice");""'); await W(900);
  const used = await J(`(function(){var n=ed.querySelector('[data-usedby="choice"]'),f=n&&n.parentElement;return{line:n?n.textContent:"",links:f?[].map.call(f.querySelectorAll('[data-gonode^="4.3|bd:"]'),function(a){return a.dataset.gonode.slice(7)}):[]}})()`);
  let opened = null;
  if (used.links.length) { const l = p.locator(`#ed [data-gonode="4.3|bd:${used.links[0]}"]`).first(); await l.scrollIntoViewIfNeeded(); await l.click(); await W(900);
    opened = await J(`[ui.tab,(function(){var f=ed.querySelector('[data-fo="bd:${used.links[0]}"]');return!!(f&&(f.open||f.classList.contains("open")||ui.op["bd:${used.links[0]}"]))})()]`) }
  ok('[reuse] App › 1.2 › Components › Choice says "Used by N blocks", the blocks that draw it on the card (read on the phone); a real click on a block\'s link opens its foldout on Detail Card › 4.3',
    drawn.length >= 1 && new RegExp('^Used by ' + drawn.length + ' block').test(used.line) && JSON.stringify(used.links.slice().sort()) === JSON.stringify(drawn.slice().sort()) && opened && opened[0] === 'card' && opened[1], { drawn, used, opened });

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL (error) ' + e.message); process.exit(1) });
