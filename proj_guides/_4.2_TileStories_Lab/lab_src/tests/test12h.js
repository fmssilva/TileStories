// test12h (Playwright + the installed Edge): node tests/test12h.js -> PASS/FAIL per check. Merge round P6.4: the Play and Community blocks
// designed anew (Knowledge Check, Poll, Collect, Feedback), the Editor's in-place leftovers (call 75 d) and the wall's 3D under the card, by
// real input on the phone and on the Editor's own controls. One section per block (its design's measurable promises), then:
// [kc]       the Knowledge Check: its question in the Question role, one Progress segment per question (the first lit); a real tap on an
//            answer marks it (✓ / ✗ and the line that explains it), Next question lights the second segment.
// [poll]     a real tap on an answer turns the answers into the results: each answer's share as a bar (its fill as wide as its percent,
//            the percents summing to 100), the visitor's answer chosen with its ✓, and the line with how many voted.
// [collect]  no picture of its own (the Stamp component, the [reuse] ratchet without Collect, no `own` part); a real tap on Add turns the
//            stamp to the place's tile of the wall with its seal and the button to its done state; Open the album (a real tap) opens it.
// [feedback] Thumbs are Choice answers with the set's line icons (no colour emoji); a real tap chooses one and leaves the thank-you line.
// [question] one question type and one chosen state across the four: the Knowledge Check's, the Poll's and the Feedback's question share
//            the Question role's face and size; the Poll's and the Feedback's chosen answers share Choice's selected ring.
// [inplace]  Topics in a block's foldout (3.3.7), by real clicks: the topic is the block's on the phone (See it as's chip keeps it, with
//            its badge); 3.3.10 shows the tagged count with a link to that foldout; the in-place check: 0 tables with a picked row's slot
//            in the tree, and a copy that draws one fails, named.
// [settings] 7.1's "Visitor may change it" under The voice (a real click: No) takes the voice off the phone's Settings › The guide, Yes
//            puts it back; 1.3's Settings shows it read only, a link to 7.1.
// [stage]    the wall's 3D (the lost building and its Reconstruction label) is drawn under the card: with the card at Half, no wall 3D
//            element is the topmost at any point of the card's top band (its first part: Stories here since round 80 % Stories).
// MUTATE=1 (or a list of the sections): each section's promise broken in the page or the tool; each turns its section red.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path'), os = require('os'), { spawnSync } = require('child_process');
const LAB = path.join(__dirname, '..');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const ALL = ['kc', 'poll', 'collect', 'feedback', 'question', 'inplace', 'settings', 'stage'];
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ALL : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');

  // ---------- [inplace] the check, in Node, on the tree and on a copy of src/ with a slot table ----------
  const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'p64-'));
  let tool = fs.readFileSync(path.join(LAB, 'tools', 'inplace_check.js'), 'utf8');
  if (MUT.includes('inplace')) { tool = tool.replace('process.exit(twice.length || slots.length ? 1 : 0);', 'process.exit(twice.length ? 1 : 0);'); console.log('MUTATION: the in-place check lets a slot table pass') }
  fs.writeFileSync(path.join(tmp, 'inplace_check.js'), tool);
  const check = src => spawnSync('node', [path.join(tmp, 'inplace_check.js')], { env: Object.assign({}, process.env, { ACORN: path.join(LAB, 'node_modules', 'acorn'), INPLACE_SRC: src || path.join(LAB, 'src') }), encoding: 'utf8' });
  const cp = path.join(tmp, 'slot'); fs.cpSync(path.join(LAB, 'src'), cp, { recursive: true });
  fs.appendFileSync(path.join(cp, 'guide', 'tour.js'), '\nfunction slotTable(){return\'<table class="tbl"><tbody><tr class="pick"><td>1</td></tr><tr class="slot"><td>x</td></tr></tbody></table>\'}\n');
  const k0 = check(), k1 = check(cp);
  ok('[inplace] the in-place check: 0 tables with a picked row\'s slot in the tree; a copy with one fails, named by its file',
    k0.status === 0 && /0 tables with a picked row's slot \(allowed 0\)/.test(k0.stdout) && k1.status === 1 && /src\/guide\/tour\.js:\d+/.test(k1.stdout), { k0: k0.stdout.trim().slice(-200), k1: k1.stdout.trim().slice(-200) });

  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse);
  // the mutations, in the page
  const M = {
    kc: 'var _kq=kqHtml;kqHtml=function(w,id,qt){return _kq(w,id,qt).replace(/ts-progress--segments/g,"x-seg").replace(/ts-choice__line/g,"x-line")};',
    poll: 'var _pp=KPREV.poll;KPREV.poll=function(b){var k=ui.chosen;ui.chosen={};try{var h=_pp(b)}finally{ui.chosen=k}return h};',
    collect: 'var _pc=KPREV.collect;KPREV.collect=function(b){return _pc(b).replace(/<span class="ts-stamp[^"]*"[^>]*>/,"<span class=\\"stamp\\">"+TILE)};',
    feedback: 'var _pf=KPREV.feedback;KPREV.feedback=function(b){return _pf(b).replace(/<span class="ts-choice__icon">[\\s\\S]*?<\\/svg><\\/span>/g,"").replace(/(Útil|Pouco útil)</g,"\\uD83D\\uDC4D $1<")};',
    question: 'document.head.insertAdjacentHTML("beforeend","<style>.poll .kq__q{font-family:serif!important;font-size:15px!important}</style>");',
    settings: 'var _as=appSetRow;appSetRow=function(k){return k==="guide.voice"?"":_as(k)};',
    stage: 'var _mwp=modelWallPlace;modelWallPlace=function(){_mwp();ph.querySelectorAll("[data-m3dwall],[data-m3dlabel]").forEach(function(e){ph.appendChild(e)})};'
  };
  for (const k of MUT) if (M[k]) { await R(M[k] + '""'); console.log('MUTATION: ' + k) }
  const base = 'if(G.on)stopTour();gdStop("test");closeOverlays();D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.asked=true;LAB.previewBar=false;D.guide.mascot=false;ui.device="phone_p";ui.kq={};ui.chosen={};ui.opened={};P.found=[];D.wall.theme={};';
  const prof = (style, mode, lang, text) => R(base + `P.profile.theme="${style}";P.profile.mode="${mode}";P.profile.lang="${lang}";P.profile.text="${text || 'l'}";P.profile.motion="reduced";emit("profileChanged","test");""`);
  const demo = async () => { await R('closeOverlays();goScreen("democard",{stop:"full",reset:true});renderAll(false);""'); await W(500) };
  const bid = kind => R(`(LAB.demoCard.filter(function(x){return x.kind===${JSON.stringify(kind)}})[0]||{}).id`);
  const at = async kind => { const id = await bid(kind); await R(`var e=scr.querySelector('[data-ref="b:${id}"]');if(e)scr.scrollTop=Math.max(0,e.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-90);""`); await W(300); return `[data-ref="b:${id}"]` };
  const openEd = async (tab, folds) => { await R(`ui.tab="${tab}";ui.level=1;ui.op={};${JSON.stringify(folds)}.forEach(function(k){ui.op[k]=true});if("${tab}"==="places")ui.m.poi="painting";renderEditor();""`); await W(400) };
  const tapIn = async sel => { const l = p.locator('#ph ' + sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(400); return true };
  const tapEd = async sel => { const l = p.locator('#ed ' + sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(450); return true };
  await prof('premium', 'light', 'pt'); await demo();

  // ---------- [kc] ----------
  let s = await at('knowledge_check');
  const segs = () => J(`(function(){var g=scr.querySelector('${s} .kq__prog');return g?{n:g.querySelectorAll(".ts-progress__segs i").length,on:[].map.call(g.querySelectorAll(".ts-progress__segs i"),function(i){return i.className}),count:(g.querySelector(".ts-progress__count")||{}).textContent}:null})()`);
  const kc0 = await segs();
  const tA = await tapIn(s + ' [data-kqa="1"]');
  const kc1 = await J(`(function(){var b=scr.querySelector('${s}');return{wrong:!!b.querySelector(".ts-choice__opt--wrong .ts-choice__mark--wrong"),right:!!b.querySelector(".ts-choice__opt--correct .ts-choice__mark--correct"),line:(b.querySelector(".ts-choice__line")||{}).textContent||""}})()`);
  await tapIn(s + ' [data-kqnext]'); const kc2 = await segs();
  ok('[kc] one Progress segment per question (the first lit, "Pergunta 1 de 3"); a real tap on a wrong answer marks it ✗ and the right one ✓ with the line that explains it; Next lights the second segment',
    !!kc0 && kc0.n === 3 && /ts-progress__on/.test(kc0.on[0]) && kc0.on[1] === '' && /Pergunta 1 de 3/.test(kc0.count) && tA && kc1.wrong && kc1.right && /^Na verdade/.test(kc1.line) && !!kc2 && /read/.test(kc2.on[0]) && /ts-progress__on/.test(kc2.on[1]), { kc0, kc1, kc2 });
  tsec('kc');

  // ---------- [poll] ----------
  await R('ui.chosen={};renderPhone(false);""'); await W(200); s = await at('poll');
  const tP = await tapIn(s + ' [data-pick="1"]');
  const pl = await J(`(function(){var b=scr.querySelector('${s}');return{opts:[].map.call(b.querySelectorAll(".ts-choice__opt"),function(o){var f=o.querySelector(".ts-choice__fill"),pc=o.querySelector(".ts-choice__pct");return{w:f?f.getBoundingClientRect().width/o.getBoundingClientRect().width:-1,pct:pc?parseFloat(pc.textContent):-1,on:o.getAttribute("aria-checked"),mark:!!o.querySelector(".ts-choice__mark--on")}}),line:(b.querySelector(".chosen__line")||{}).textContent||""}})()`);
  ok('[poll] a real vote turns the answers into the results: each a bar as wide as its percent, the percents summing to 100, the vote chosen with its ✓ and the line with how many voted',
    tP && pl.opts.length === 3 && pl.opts.every(o => o.pct >= 0 && Math.abs(o.w * 100 - o.pct) < 3) && Math.abs(pl.opts.reduce((a, o) => a + o.pct, 0) - 100) <= 2 && pl.opts[1].on === 'true' && pl.opts[1].mark && pl.opts.filter(o => o.mark).length === 1 && /\d+ votos, incluindo o seu/.test(pl.line), pl);
  tsec('poll');

  // ---------- [collect] ----------
  s = await at('collect');
  const rat = JSON.parse(fs.readFileSync(path.join(LAB, 'tools', 'block_ratchet.json'), 'utf8'));
  const reg = fs.readFileSync(path.join(LAB, 'src', 'blocks', 'registry.js'), 'utf8').split('\n').filter(l => /blockKind\("collect"/.test(l) || /KPREV\.collect/.test(l)).join('\n');
  const c0 = await J(`(function(){var b=scr.querySelector('${s} .collect');return{stamp:!!b.querySelector(".ts-stamp"),got:!!b.querySelector(".ts-stamp--got"),own:b.querySelectorAll("svg:not(.ts-icon)").length,btn:(b.querySelector(".ts-btn")||{}).textContent}})()`);
  const tC = await tapIn(s + ' [data-pick="0"]');
  const c1 = await J(`(function(){var b=scr.querySelector('${s} .collect'),st=b.querySelector(".ts-stamp");return{got:!!st&&st.classList.contains("ts-stamp--got"),seal:!!b.querySelector(".ts-stamp__seal"),bg:st?getComputedStyle(st).backgroundImage:"",want:/url\\(/.test(tapPicture(pointPlace())),done:!!b.querySelector(".ts-btn--done"),album:!!b.querySelector('[data-album="open"]')}})()`);
  const tAl = await tapIn(s + ' [data-album="open"]'); const v1 = await R('ui.view'); await R('back();renderPhone(false);""'); await W(200);
  ok('[collect] no picture of its own: the Stamp component, no own part, off the [reuse] ratchet', c0.stamp && !c0.got && c0.own === 0 && !/own:/.test(reg) && !(rat.reuse || {}).collect, { c0, reg: reg.slice(0, 160) });
  ok('[collect] a real tap on Add turns the stamp to the place\'s tile of the wall with its seal and the button to done; Open the album (a real tap) opens the album',
    tC && c1.got && c1.seal && /url\(/.test(c1.bg) && c1.want && c1.done && c1.album && tAl && v1 === 'album', { c1, v1 });
  tsec('collect');

  // ---------- [feedback] ----------
  await demo(); s = await at('feedback');
  const f0 = await J(`(function(){var b=scr.querySelector('${s} .fbk');return{opts:[].map.call(b.querySelectorAll(".ts-choice__opt"),function(o){var i=o.querySelector(".ts-choice__icon svg.ts-icon");return{icon:!!i,html:i?i.innerHTML:"",text:o.textContent}}),up:UI_ICONS.thumbUp,down:UI_ICONS.thumbDown}})()`);
  const tF = await tapIn(s + ' [data-pick="0"]');
  const f1 = await J(`(function(){var b=scr.querySelector('${s} .fbk');return{on:(b.querySelector('[aria-checked="true"]')||{}).textContent||"",line:(b.querySelector(".chosen__line")||{}).textContent||"",tick:!!b.querySelector(".chosen__line svg.ts-icon")}})()`);
  const norm = h => h.replace(/<(path|circle|rect)([^>]*?)\/>/g, '<$1$2></$1>');
  ok('[feedback] Thumbs: two Choice answers, each with its line icon of the set (thumb up, thumb down), no colour emoji',
    f0.opts.length === 2 && f0.opts.every(o => o.icon) && norm(f0.opts[0].html) === norm(f0.up) && norm(f0.opts[1].html) === norm(f0.down) && f0.opts.every(o => !/[\u{1F300}-\u{1FAFF}]/u.test(o.text)), f0.opts.map(o => o.text));
  ok('[feedback] a real tap chooses Útil and leaves the thank-you line with its ✓ (M2)', tF && /Útil/.test(f1.on) && /Obrigado/.test(f1.line) && f1.tick, f1);
  tsec('feedback');

  // ---------- [question] one question type, one chosen state ----------
  await R('ui.chosen={};renderPhone(false);""'); await W(200);
  const qs = await J(`(function(){var out={};["knowledge_check","poll","feedback"].forEach(function(k){var id=(LAB.demoCard.filter(function(x){return x.kind===k})[0]||{}).id,q=scr.querySelector('[data-ref="b:'+id+'"] .kq__q'),cs=q&&getComputedStyle(q);out[k]=q?{role:q.classList.contains("ts-type--question"),f:cs.fontFamily,s:cs.fontSize,w:cs.fontWeight}:null});out.lede=themeVar("--ts-size-lede");return out})()`);
  s = await at('poll'); await tapIn(s + ' [data-pick="0"]'); const sP = s; s = await at('feedback'); await tapIn(s + ' [data-pick="1"]');
  const ch = await J(`(function(){var a=scr.querySelector('${sP} .ts-choice__opt--on'),b=scr.querySelector('${s} .ts-choice__opt--on');return{a:a&&getComputedStyle(a).boxShadow,b:b&&getComputedStyle(b).boxShadow,am:!!(a&&a.querySelector(".ts-choice__mark--on")),bm:!!(b&&b.querySelector(".ts-choice__mark--on"))}})()`);
  const Q = ['knowledge_check', 'poll', 'feedback'].map(k => qs[k]);
  ok('[question] one question type: the Knowledge Check, the Poll and the Feedback ask in the Question role, one face, one size (the lede\'s), one weight',
    Q.every(q => q && q.role) && new Set(Q.map(q => q.f + '|' + q.s + '|' + q.w)).size === 1 && Q[0].s === qs.lede, qs);
  ok('[question] one chosen state: the Poll\'s and the Feedback\'s chosen answers draw Choice\'s selected ring and ✓, the same', !!ch.a && ch.a === ch.b && ch.am && ch.bm && ch.a !== 'none', ch);
  tsec('question');

  // ---------- [inplace] Topics in a block's foldout, by real clicks, reaching the phone ----------
  await prof('premium', 'light', 'en');
  await R('D.wall.tags["b:b_quiz"]=[];renderAll(false);""');
  await openEd('places', ['n:3.3', 'poi:painting', 'n:3.3.7', 'mcard', 'cb:b_quiz']);
  const tT = await tapEd('[data-fo="cb:b_quiz"] [data-topic="b:b_quiz|politics"]');
  const tags = await J('D.wall.tags["b:b_quiz"]||[]');
  await R('closeOverlays();goScreen("main",{stop:"full"});renderAll(false);""'); await W(500);
  await tapIn('.lensbar [data-lens="politics"]'); await W(300);
  const lp = await J(`(function(){var e=scr.querySelector('[data-ref="b:b_quiz"]');return{shown:!!e&&!e.classList.contains("lenshidden")&&e.getBoundingClientRect().height>0,badge:!!e&&!!e.querySelector(".lensbadge")}})()`);
  await openEd('places', ['n:3.3', 'poi:painting', 'n:3.3.10', 'm5']);
  const m5 = await J(`(function(){var f=ed.querySelector('[data-fo="m5"]');return{tables:f?f.querySelectorAll("table").length:-1,link:!!(f&&f.querySelector('[data-goloc="cb:b_quiz"]')),refs:f?[].map.call(f.querySelectorAll("[data-gonode]"),function(x){return x.dataset.gonode}):[]}})()`);
  const tL = await tapEd('[data-fo="m5"] [data-goloc="cb:b_quiz"]'); const opened = await J('!!ed.querySelector(\'[data-fo="cb:b_quiz"][open] [data-topic="b:b_quiz|politics"][aria-pressed="true"]\')');
  await R('P.lens="";D.wall.tags["b:b_quiz"]=[];renderAll(false);""');
  ok('[inplace] 3.3.7: the quiz block\'s Topics row (a real click: Politics) tags it; on the phone See it as › Politics keeps it with its badge',
    tT && tags.indexOf('politics') >= 0 && lp.shown && lp.badge, { tags, lp });
  ok('[inplace] 3.3.10: no matrix (no table); the lenses read from 4.7; the tagged block a link that opens its own foldout on its Topics row',
    m5.tables === 0 && m5.link && m5.refs.some(r => /^4\.7/.test(r)) && tL && opened, { m5, opened });
  tsec('inplace');

  // ---------- [settings] ----------
  await openEd('guide', ['n:7.1', 's7mascot', 'gt:voice']);
  const yesNo = v => `[data-fo="gt:voice"] [data-set$="D.app.settings.guide.voice"][data-v="${v}"]`;
  const tN = await tapEd(yesNo('false'));
  const vs = async () => { await R('setOverlay("settings",true);renderPhone(true);""'); await W(400); const r = await J('!!ph.querySelector(".vset .vvoice")'); await R('setOverlay("settings",false);renderPhone(false);""'); return r };
  const off = await vs(); const tY = await tapEd(yesNo('true')); const on1 = await vs();
  await openEd('app', ['n:1.3', 'n:setyou', 'ap:set']);
  const ro = await J(`(function(){var f=ed.querySelector('[data-fo="ap:set"]');return{ctl:f?f.querySelectorAll("[data-set],[data-sel]").length:-1,link:!!(f&&f.querySelector('[data-gonode^="7.1"]'))}})()`);
  ok('[settings] 7.1 › Visitor may change it under The voice (real clicks): No takes the voice off the phone\'s Settings › The guide, Yes puts it back',
    tN && tY && off === false && on1 === true, { tN, tY, off, on1 });
  ok('[settings] 1.3 › Settings shows: read only (no control), the voice a link to 7.1', ro.ctl === 0 && ro.link, ro);
  tsec('settings');

  // ---------- [stage] the wall's 3D under the card at Half ----------
  await prof('premium', 'light', 'pt');
  await R('closeOverlays();goScreen("main",{stop:"closed"});renderAll(false);""'); await W(1200);
  await R('tapOpen("ribeira_palace");""'); await W(900);
  const btn = await p.$('#ph [data-act="story"], #ph .tapq [data-a="story"], #ph [data-tapbtn="story"]');
  if (btn) await btn.click(); else await R('goScreen("main",{stop:"half"});renderPhone(false);""');
  await W(2600);
  // (80 → 100 % · The map, part 3) the card's top band, whatever its first part: since round 80 % Stories (P6) the card at Half from a
  // place's tap shows Stories here above the hero, so the hero is no longer the card's top
  const stg = await J(`(function(){var h=scr,m=ph.querySelectorAll("[data-m3dwall],[data-m3dlabel]");if(!h)return{hero:false,n:m.length};var r=h.getBoundingClientRect(),hits=[],tot=0;
    for(var y=r.top+2;y<r.top+Math.min(140,r.height);y+=6)for(var x=r.left+4;x<r.right-4;x+=8){tot++;var e=document.elementFromPoint(x,y);if(e&&e.closest&&e.closest("[data-m3dwall],[data-m3dlabel]"))hits.push(Math.round(x)+","+Math.round(y))}
    var over=[].some.call(m,function(e){var b=e.getBoundingClientRect();return b.bottom>r.top&&b.top<r.top+140&&b.right>r.left&&b.left<r.right});return{hero:true,stop:ui.stop,n:m.length,over:over,tot:tot,hits:hits.length,first:hits.slice(0,3)}})()`);
  ok('[stage] the card at Half on the palace: the wall\'s 3D and its Reconstruction label are on the phone and reach into the card\'s top band, yet no point of that band is theirs (the card covers them)',
    stg.hero && stg.n >= 1 && stg.over && stg.tot > 100 && stg.hits === 0, stg);
  tsec('stage');

  ok('no page error', errs.length === 0, errs.slice(0, 5));
  await b.close(); fs.rmSync(tmp, { recursive: true, force: true });
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL crash ' + e.message); process.exit(1) });
