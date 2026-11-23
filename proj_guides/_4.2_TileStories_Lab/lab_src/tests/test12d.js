// test12d (Playwright + the installed Edge): node tests/test12d.js -> PASS/FAIL per check. Merge round P6.1: the blocks' shared rules on
// the demo card (every kind once), by real input wherever there is a screen; an Editor edit by its own control.
// [names]    M3: no Editor name on the phone, EN and PT: Up next, a page's top bar (opened by a real click on its Open Row), its page chips
//            and the Contents block's rows (Every block, set by its control) say each kind's visitor word (the registry's kind_<key>),
//            never its key nor its Editor name where the two differ; Inline has its word.
// [label]    M7: each block's label row follows its option: Auto its heading (Status "Condition", Practical Info "Visiting") or its name,
//            None on Header, Story and Inline; Status set to None (its control) drops it; Own words (its control and its words box) shows them.
// [openrow]  M8: each page kind's Open Row says its own words ("Read the story", "See all 4 pictures"…), each Open Row is 44 pt or more,
//            its arrow its own element that stays still under Reduce Motion; a real click on the Gallery's opens the gallery.
// [strip]    M1: a real wheel across the Timeline's strip snaps a card to the inset (the gutter), never to x = 0; the Gallery's dots follow
//            its scroll.
// [chosen]   M2 / M6: a real tap on a Poll's answer leaves it chosen (aria-checked) with its Thank you; a Feedback's thumb the same; its
//            stars (set by its control) light up to the one tapped; Practical Info's See more says See less with its chevron turned, and
//            back; Collect's button takes its done state ("In your story"); Poll, Feedback and the quiz share one question role.
// [scale]    call 67 a / b: the step bar, five joined segments filled to the step (Lost five, Damaged three), its word under it, nothing
//            that looks like a button; the marker's outline drawn from the same steps (each step's dash its outline level's, Ruin and
//            Lost the same, four levels).
// [audio]    the audio bar: at 0:00 its fill is empty and its track has its own tone (not the plate's), 3:1 or more between fill and track
//            in the four looks; a real tap on Play grows the fill.
// [nest]     call 68: the Story embeds the Knowledge Check (Story close: a quiz): a real tap inside the embedded block (its label, an answer)
//            never opens the Story's page, the answer is marked; the Story's Open Row opens it. The build's [nest]: the tree passes; a
//            copy nesting a block three deep fails it, named; a copy where a story's layout embeds a story fails it.
// MUTATE=1 (or a list: names, label, openrow, strip, chosen, scale, audio, nest): the Editor's names reach the phone; the label ignores
//   its option; the Open Row says Open everywhere; the strip snaps to x = 0 and the dots stay; no chosen state, See less never shown;
//   the bar fills only its step and Lost draws its own outline; the track the fill's colour; the nest's tap goes to its host and the
//   build's depth is not checked. Each turns its section red.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path'), os = require('os'), { spawnSync } = require('child_process');
const LAB = path.join(__dirname, '..');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const ALL = ['names', 'label', 'openrow', 'strip', 'chosen', 'scale', 'audio', 'nest'];
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ALL : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');

  // ---------- [nest] the build's check, in Node, on the tree and on copies ----------
  const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'p61-'));
  let tool = fs.readFileSync(path.join(LAB, 'tools', 'block_check.js'), 'utf8');
  if (MUT.includes('nest')) tool = tool.replace('nestFails.forEach(f => fails.push(f));', '');
  fs.writeFileSync(path.join(tmp, 'block_check.js'), tool.replace("path.join(__dirname, '..')", JSON.stringify(LAB)).replace("path.join(__dirname, 'block_ratchet.json')", JSON.stringify(path.join(LAB, 'tools', 'block_ratchet.json'))).replace("require('./block_registry')", 'require(' + JSON.stringify(path.join(LAB, 'tools', 'block_registry.js')) + ')'));
  const check = env => spawnSync('node', [path.join(tmp, 'block_check.js')], { env: Object.assign({}, process.env, { ACORN: path.join(LAB, 'node_modules', 'acorn') }, env), encoding: 'utf8' });
  const srcCopy = (name, from, to) => { const d = path.join(tmp, name); fs.cpSync(path.join(LAB, 'src'), d, { recursive: true }); const f = path.join(d, 'core', 'state.js'), s = fs.readFileSync(f, 'utf8'); if (s.indexOf(from) < 0) throw new Error('no ' + from); fs.writeFileSync(f, s.replace(from, to)); return d };
  const PT9 = '{row:"block",kind:"knowledge_check"}';
  const nTree = check({}), nDeep = check({ BLOCK_SRC: srcCopy('deep', PT9, '{row:"block",kind:"knowledge_check",children:[{row:"block",kind:"poll"}]}') }), nSelf = check({ BLOCK_SRC: srcCopy('self', PT9, '{row:"block",kind:"story"}') });
  fs.rmSync(tmp, { recursive: true, force: true });

  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse);
  if (MUT.includes('names')) { await R('kindName=function(k){return blockKindName(k)};""'); console.log('MUTATION: the Editor\'s names reach the phone') }
  if (MUT.includes('label')) { await R('blockLabelHtml=function(b){var d=BLOCK_KIND[b.kind]||{};return d.labelKey?compHtml("type",{role:"eyebrow",text:TXT(d.labelKey),hook:"bt blabel"}):""};""'); console.log('MUTATION: the label ignores its option') }
  if (MUT.includes('openrow')) { await R('openWords=function(){return L(UI.open)};""'); console.log('MUTATION: the Open Row says Open everywhere') }
  if (MUT.includes('strip')) { await R('var _ms=document.createElement("style");_ms.textContent="#ph .hstrip,#ph .el-car{scroll-padding-inline:0!important}";document.head.appendChild(_ms);galleryDotsFollow=function(){};""'); console.log('MUTATION: the strip snaps to x = 0, the dots stay') }
  if (MUT.includes('chosen')) { await R('chosenOf=function(){return -1};D.words.tx.open_row_collapse=D.words.tx.open_row_expand;""'); console.log('MUTATION: no chosen state; See less never shown') }
  if (MUT.includes('scale')) { await R('var _ch=conditionHtml;conditionHtml=function(s,l,n){var h=_ch(s,l,n),i=0;return l==="ring"?h:h.replace(/cond__seg cond__seg--on/g,function(m){return i++?"cond__seg":m})};D.wall.conditions[4].line="short";""'); console.log('MUTATION: the bar fills only its first step; Lost draws Damaged\'s outline') }
  if (MUT.includes('audio')) { await R('var _ma=document.createElement("style");_ma.textContent="#ph .ts-progress__track{background:var(--ts-accent)!important}";document.head.appendChild(_ma);""'); console.log('MUTATION: the track takes the fill\'s colour') }
  if (MUT.includes('nest')) { await R('nestKeeps=function(){return false};nestHasBlock=function(){return false};""'); console.log('MUTATION: a tap in an embedded block goes to its host; the depth is not checked') }
  const base = 'if(G.on)stopTour();gdStop("test");closeOverlays();D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.asked=true;LAB.previewBar=false;D.guide.mascot=false;ui.device="phone_p";ui.kq={};ui.chosen={};D.wall.theme={};';
  const prof = (style, mode, lang, text, motion) => R(base + `P.profile.style="${style}";P.profile.mode="${mode}";P.profile.lang="${lang}";P.profile.text="${text}";P.profile.motion="${motion || 'reduced'}";emit("profileChanged","test");""`);
  const demo = async () => { await R('closeOverlays();goScreen("democard",{stop:"full",reset:true});renderAll(false);""'); await W(500) };
  const bid = kind => R(`(LAB.demoCard.filter(function(x){return x.kind===${JSON.stringify(kind)}})[0]||{}).id`);
  const at = async (kind, sub) => { const id = await bid(kind); await R(`var e=scr.querySelector('[data-ref="b:${id}"]');if(e)scr.scrollTop=Math.max(0,e.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-90);""`); await W(250); return `[data-ref="b:${id}"]` + (sub ? ' ' + sub : '') };
  const box = async sel => J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e)return null;var k=ph.getBoundingClientRect().width/ph.offsetWidth,r=e.getBoundingClientRect();return{x:r.left,y:r.top,w:r.width,h:r.height,pw:r.width/k,ph:r.height/k}})()`);
  const click = async sel => { await R(`var _e=ph.querySelector(${JSON.stringify(sel)});if(_e&&scr.contains(_e)){var _r=_e.getBoundingClientRect(),_s=scr.getBoundingClientRect();if(_r.top<_s.top+40||_r.bottom>_s.bottom-80)scr.scrollTop+=_r.top-_s.top-200}""`); await W(150); const bb = await box(sel); if (!bb) return false; await p.mouse.click(bb.x + bb.w / 2, bb.y + bb.h / 2); await W(400); return true };
  const edit = async (fold, pathKey, v) => { await R(`ui.tab="card";ui.level=1;${JSON.stringify(["n:4.3", "s3", "s3b", fold])}.forEach(function(k){ui.op[k]=true});renderEditor();""`); await W(500);
    const l = p.locator(`#ed [data-set="@${pathKey}"][data-v="${v}"]`).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(500); return true };
  const lum = c => { const m = c.match(/[\d.]+/g).map(Number); return m.slice(0, 3).map(v => { v /= 255; return v <= 0.03928 ? v / 12.92 : Math.pow((v + 0.055) / 1.055, 2.4) }).reduce((a, v, i) => a + v * [0.2126, 0.7152, 0.0722][i], 0) };
  const cr = (a, bg) => { const x = lum(a), y = lum(bg); return (Math.max(x, y) + 0.05) / (Math.min(x, y) + 0.05) };

  // ---------- [names] M3 ----------
  const names = {};
  for (const lang of ['en', 'pt']) {
    await prof('premium', 'light', lang, 'm');
    await R('D.card.blockDefs.nav_contents.o.rows="every";""');
    const words = await J('(function(){var o={};BLOCK_KINDS.forEach(function(d){o[d.key]=[TXT(d.nameKey),d.name]});return o})()');
    await R('goScreen("main",{stop:"full"});renderAll(false);""'); await W(300);
    const up = await J('(function(){var x=ph.querySelector(".ts-nextup");return x?x.textContent:""})()');
    await demo(); const sc = await at('nav_contents'); const rows = await J(`[].map.call(scr.querySelectorAll('${sc} .cblock > div'),function(d){return d.textContent.replace(/\\s*✓$/,"").trim()})`);
    const cards = await J('LAB.demoCard.slice(0,6).map(function(b){return b.kind})');
    await at('timeline'); await click(`[data-ref="b:${await bid('timeline')}"] .ts-openrow`);
    const pg = await J('{view:ui.view,top:(scr.querySelector(".ts-topbar b")||{}).textContent||"",chips:[].map.call(scr.querySelectorAll(".card-pagechips .ts-chip"),function(c){return c.textContent.trim()}),kinds:D.poi.card.concat(LAB.demoCard).map(function(b){return b.kind})}');
    await R('D.card.blockDefs.nav_contents.o.rows="sections";""');
    const keys = Object.keys(words), leak = s => keys.some(k => s.indexOf(k) >= 0 || (words[k][1] !== words[k][0] && new RegExp('(^|[^\\w])' + words[k][1].replace(/[.*+?^${}()|[\]\\]/g, '\\$&') + '($|[^\\w])').test(s)));
    names[lang] = { up, pg, rows, inline: words.inline[0], leaks: [up, pg.top].concat(pg.chips, rows).filter(leak), rowsOk: rows.every((r, j) => r === words[cards[j]][0]), topOk: pg.view === 'kpage' && pg.top === words.timeline[0] };
  }
  ok('[names] M3: Up next, the page\'s top bar (a real click on the Timeline\'s Open Row), its chips and Contents\' rows say the visitor words, no key and no Editor name, in EN and PT; Inline has its word',
    ['en', 'pt'].every(l => names[l].leaks.length === 0 && names[l].rowsOk && names[l].topOk && names[l].up.length > 0) && names.pt.pg.top === 'Cronologia' && names.en.inline === 'Text' && names.pt.inline === 'Texto', names);
  tsec('names');

  // ---------- [label] M7 ----------
  await prof('premium', 'light', 'en', 'm'); await demo();
  const lab = async kind => J(`(function(){var e=scr.querySelector('[data-ref="b:${await bid(kind)}"] .bprev > .blabel');return e?e.textContent:null})()`);
  const l1 = { status: await lab('status'), practical: await lab('practical_info'), gallery: await lab('gallery'), header: await J('!!scr.querySelector(".hero .blabel")'), story: await lab('story'), inline: await lab('inline') };
  const eNone = await edit('bd:status', 'D.card.blockDefs.status.label', 'none'); await demo(); const l2 = await lab('status');
  const eOwn = await edit('bd:status', 'D.card.blockDefs.status.label', 'own');
  const box1 = p.locator('#ed [data-path="D.card.blockDefs.status.labelText.en"]').first(); let typed = false;
  if (await box1.count()) { await box1.scrollIntoViewIfNeeded(); await box1.fill('Its state today'); await box1.press('Tab'); typed = true; await W(400) }
  await demo(); const l3 = await lab('status');
  await R('D.card.blockDefs.status.label="auto";D.card.blockDefs.status.labelText=T("Worth knowing","A saber");renderAll(false);""');
  ok('[label] M7: Auto says the heading (Status "Condition", Practical Info "Visiting") or the name (Gallery), none on Header, Story, Inline; None (its control) drops it; Own words (its control and its box) shows them',
    l1.status === 'Condition' && l1.practical === 'Visiting' && l1.gallery === 'Gallery' && !l1.header && l1.story === null && l1.inline === null && eNone && l2 === null && eOwn && typed && l3 === 'Its state today', { l1, eNone, l2, eOwn, typed, l3 });
  tsec('label');

  // ---------- [openrow] M8 ----------
  // P6.2: a Story the visitor left half read shows Continue reading in place of its Open Row (test12e [story]); its Open Row is read with it Off
  await R('D.card.blockDefs.story.o.resume="false";""'); await demo();
  const or = await J(`(function(){var k=ph.getBoundingClientRect().width/ph.offsetWidth;return LAB.demoCard.map(function(b){var e=scr.querySelector('[data-ref="b:'+b.id+'"] .bprev > .ts-openrow');if(!e)return null;var d=BLOCK_KIND[b.kind],w=e.querySelector(".ts-openrow__words"),ic=e.querySelector(":scope > .ts-icon, :scope > .ts-openrow__mark");
    return{kind:b.kind,words:w&&w.textContent,want:d.openKey?fmt(TXT(d.openKey),b.kind==="gallery"?4:0):L(UI.open),h:Math.round(e.getBoundingClientRect().height/k),own:!!ic&&ic!==w,still:ic?getComputedStyle(ic).animationName:""}}).filter(Boolean)})()`);
  const gOk = await click(`[data-ref="b:${await bid('gallery')}"] .bprev > .ts-openrow`); const gv = await R('ui.view'); await R('D.card.blockDefs.story.o.resume="true";""');
  ok('[openrow] M8: each Open Row says its kind\'s words (Read the story, See all 4 pictures, …), 44 pt or more, its arrow its own element and still under Reduce Motion; a real click on the Gallery\'s opens the gallery',
    or.length >= 10 && or.every(o => o.words === o.want && o.h >= 44 && o.own && o.still === 'none') && or.some(o => o.words === 'See all 4 pictures') && or.some(o => o.words === 'Read the story') && gOk && gv === 'gallery', { or: or.map(o => [o.kind, o.words, o.h, o.own, o.still]), gv });
  tsec('openrow');

  // ---------- [strip] M1 ----------
  await demo(); const ts = await at('timeline', '.hstrip');
  const sb = await box(ts); await p.mouse.move(sb.x + sb.w / 2, sb.y + sb.h / 2); await p.mouse.wheel(260, 0); await W(1200);
  const snap = await J(`(function(){var s=scr.querySelector('${ts}'),r=s.getBoundingClientRect(),k=ph.getBoundingClientRect().width/ph.offsetWidth,g=parseFloat(getComputedStyle(s).paddingLeft),best=1e9;[].forEach.call(s.children,function(c){var d=c.getBoundingClientRect().left-r.left;if(d>-2&&d<best)best=d});return{left:s.scrollLeft,first:best/k,gutter:g}})()`);
  const gs = await at('gallery', '.el-car'); const gb = await box(gs);
  const dots0 = await J(`[].map.call(scr.querySelectorAll('${gs} ~ .cmarks i'),function(i){return i.classList.contains("on")?1:0}).join("")`);
  await p.mouse.move(gb.x + gb.w / 2, gb.y + gb.h / 2); await p.mouse.wheel(gb.w * 0.8, 0); await W(1200);
  const dots1 = await J(`[].map.call(scr.querySelectorAll('${gs} ~ .cmarks i'),function(i){return i.classList.contains("on")?1:0}).join("")`);
  ok('[strip] M1: a real wheel across the Timeline\'s strip snaps a card to the inset (its gutter), never to x = 0; the Gallery\'s dots follow its scroll',
    snap.left > 0 && Math.abs(snap.first - snap.gutter) <= 1.5 && snap.gutter >= 12 && dots0 === '1000' && dots1 !== dots0 && dots1.indexOf('1') > 0, { snap, dots0, dots1 });
  tsec('strip');

  // ---------- [chosen] M2 / M6 ----------
  await demo(); let ps = await at('poll');
  await click(`${ps} .ts-choice__opt:nth-child(2)`); ps = await at('poll');
  const c1 = await J(`(function(){var e=scr.querySelector('${ps}');return{checked:[].map.call(e.querySelectorAll(".ts-choice__opt"),function(o){return o.getAttribute("aria-checked")}).join(","),line:(e.querySelector(".chosen__line")||{}).textContent||""}})()`);
  let fs1 = await at('feedback'); await click(`${fs1} .ts-choice__opt:nth-child(1)`); fs1 = await at('feedback');
  const c2 = await J(`(function(){var e=scr.querySelector('${fs1}');return{checked:[].map.call(e.querySelectorAll(".ts-choice__opt"),function(o){return o.getAttribute("aria-checked")}).join(","),line:(e.querySelector(".chosen__line")||{}).textContent||""}})()`);
  const eStars = await edit('bd:feedback', 'D.card.blockDefs.feedback.o.answer', 'stars'); await R('ui.chosen={};""'); await demo(); fs1 = await at('feedback');
  await click(`${fs1} .stars > :nth-child(4)`); fs1 = await at('feedback');
  const c3 = await J(`[].map.call(scr.querySelectorAll('${fs1} .stars > *'),function(s){return s.getAttribute("aria-pressed")==="true"?1:0}).join("")`);
  await R('D.card.blockDefs.feedback.o.answer="thumbs";""');
  const pi = await at('practical_info'); const piw = () => J(`(function(){var e=scr.querySelector('${pi} .ts-openrow--expand'),i=e&&e.querySelector(".ts-icon");return{w:e&&e.querySelector(".ts-openrow__words").textContent,rot:i&&getComputedStyle(i).rotate,open:!!e&&!!e.closest(".opened")}})()`);
  const x0 = await piw(); await click(`${pi} .ts-openrow--expand`); const x1 = await piw(); await click(`${pi} .ts-openrow--expand`); const x2 = await piw();
  let cs = await at('collect'); const k0 = await J(`(scr.querySelector('${cs} .ts-btn')||{}).textContent`); await click(`${cs} .ts-btn`); cs = await at('collect');
  const k1 = await J(`(function(){var e=scr.querySelector('${cs} .ts-btn');return e?{t:e.textContent,done:/ts-btn--done/.test(e.className)}:null})()`);
  const qf = await J(`[".poll .kq__q",".fbk .kq__q",".kq .kq__q"].map(function(s){var e=scr.querySelector(s);return e?getComputedStyle(e).font:""})`);
  ok('[chosen] M2 / M6: a real tap leaves a Poll\'s answer chosen with "Thank you for voting", a Feedback\'s thumb with its thanks, its stars (set by its control) lit to the fourth; See more says See less, its chevron turned, and back; Collect\'s button done ("In your story"); one question role for Poll, Feedback and the quiz',
    c1.checked === 'false,true,false' && /Thank you for voting/.test(c1.line) && c2.checked === 'true,false' && /Thank you/.test(c2.line) && eStars && c3 === '11110' &&
    x0.w === 'See more' && !x0.open && x1.w === 'See less' && x1.open && x1.rot !== x0.rot && x2.w === 'See more' && /Add to my story/.test(k0) && k1 && /In your story/.test(k1.t) && k1.done && qf[0] && qf[0] === qf[1] && qf[1] === qf[2], { c1, c2, c3, x: [x0, x1, x2], k0, k1, qf });
  tsec('chosen');

  // ---------- [scale] call 67 a / b ----------
  // call 72 R2: As on the markers is the default now (test12f [card]); the bar is the Scale look, set by its control here
  await edit('bd:status', 'D.card.blockDefs.status.o.look', 'scale');
  await demo(); let ss = await at('status');
  const bar = async () => J(`(function(){var e=scr.querySelector('${ss}'),segs=e.querySelectorAll(".cond__seg"),r=[].map.call(segs,function(s){return s.getBoundingClientRect()}),k=ph.getBoundingClientRect().width/ph.offsetWidth,gap=0;for(var i=1;i<r.length;i++)gap=Math.max(gap,(r[i].left-r[i-1].right)/k);
    return{n:segs.length,on:e.querySelectorAll(".cond__seg--on").length,word:(e.querySelector(".cond__word")||{}).textContent,gap:gap,btn:e.querySelectorAll("button,[role=button],[role=listitem]").length,said:(e.querySelector(".cond--scale")||{getAttribute:function(){return""}}).getAttribute("aria-label")}})()`);
  const s1 = await bar();
  await R(`var _b=LAB.demoCard.filter(function(x){return x.kind==="status"})[0];_b.c=Object.assign({},_b.c||{},{step:"damaged"});renderAll(false);""`); await W(300); ss = await at('status'); const s2 = await bar();
  await R(`var _b=LAB.demoCard.filter(function(x){return x.kind==="status"})[0];delete _b.c.step;renderAll(false);""`);
  const ol = await J(`(function(){var c=document.createElement("canvas");c.width=c.height=120;var x=c.getContext("2d"),seen=[],sd=x.setLineDash;x.setLineDash=function(d){if(d&&d.length)seen.push(d.join(","));else seen.push("solid");return sd.call(this,d)};
    return D.wall.conditions.map(function(s){seen=[];drawWallPoint(x,60,60,1,Object.assign({},D.wall.pois[0],{status:s.key}),effectResolve({look:"pt_medallion"}),{a:1});return[s.key,seen[0]||"",conditionStep(s.key).line.dash.join(",")||"solid"]})})()`);
  await R('D.card.blockDefs.status.o.look="marker";renderAll(false);""');
  const lv = new Set(ol.map(o => o[1]));
  ok('[scale] call 67 a: the step bar: five joined segments filled to the step (Lost 5, Damaged 3), the word under it, said as a step, nothing like a button',
    s1.n === 5 && s1.on === 5 && s1.word === 'Lost' && s1.gap <= 2 && s1.btn === 0 && /step 5 of 5/.test(s1.said) && s2.on === 3 && s2.word === 'Damaged', { s1, s2 });
  ok('[scale] call 67 b: the marker\'s outline from the same scale (call 72: its line style): each step\'s dash is its outline level\'s, Ruin and Lost share the last, four levels',
    ol.every(o => o[1] && o[1] === (o[2] === 'solid' ? 'solid' : o[2])) && ol[3][1] === ol[4][1] && lv.size === 4, ol);
  tsec('scale');

  // ---------- [audio] ----------
  const looks = [];
  for (const [st, md] of [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']]) {
    await prof(st, md, 'en', 'm', 'phone'); await demo(); const as = await at('audio_guide');
    looks.push(await J(`(function(){var t=scr.querySelector('${as} .ts-progress__track'),f=t.querySelector(".ts-progress__fill"),pl=scr.querySelector('${as} .audio');f.style.transition="none";var w0=f.getBoundingClientRect().width;f.style.width="40%";var fc=getComputedStyle(f).backgroundColor;f.style.width="0%";
      return{look:"${st} ${md}",w0:w0,track:getComputedStyle(t).backgroundColor,fill:fc,plate:getComputedStyle(pl).backgroundColor}})()`));
  }
  const as = await at('audio_guide'); const fw0 = await J(`scr.querySelector('${as} .ts-progress__fill').getBoundingClientRect().width`);
  await click(`${as} [data-aplay]`); await W(1500); const fw1 = await J(`scr.querySelector('${as} .ts-progress__fill').getBoundingClientRect().width`); await click(`${as} [data-aplay]`);
  looks.forEach(l => { l.cr = Math.round(cr(l.fill, l.track) * 100) / 100 });
  ok('[audio] the bar at 0:00 is empty and its track has its own tone (not the plate\'s); fill against track 3:1 or more in the four looks; a real tap on Play grows the fill',
    looks.every(l => l.w0 < 1 && l.cr >= 3 && l.track !== l.plate) && fw1 > fw0 + 0.5, { looks, fw0, fw1 });
  tsec('audio');

  // ---------- [nest] call 68 ----------
  // the Story's opener is its Open Row with Continue reading Off (P6.2: with it On, the Continue reading Button, test12e [story])
  await prof('premium', 'light', 'en', 'm'); await R('D.card.blockDefs.story.o.resume="false";""'); await demo(); const sto = await at('story');
  const n0 = await J(`(function(){var e=scr.querySelector('${sto}');return{nest:!!e.querySelector('[data-nest="knowledge_check"] .kq'),whole:e.querySelector(".bprev").hasAttribute("data-go"),orow:!!e.querySelector('.bprev > .ts-openrow[data-go="story"]')}})()`);
  await click(`${sto} [data-nest] .blabel`); const v1 = await R('ui.view');
  await click(`${sto} [data-nest] .ts-choice__opt:nth-child(2)`); const v2 = await R('ui.view'); const marked = await J(`!!scr.querySelector('${sto} [data-nest] .ts-choice__opt--wrong')`);
  await click(`${sto} .bprev > .ts-openrow`); const v3 = await R('ui.view'); await R('D.card.blockDefs.story.o.resume="true";""');
  ok('[nest] call 68: the Story embeds the Knowledge Check; a real tap on its label and on an answer never opens the Story\'s page (the answer marked); only the Story\'s Open Row opens it',
    n0.nest && !n0.whole && n0.orow && v1 === 'democard' && v2 === 'democard' && marked && v3 === 'story', { n0, v1, v2, marked, v3 });
  ok('[nest] the build: the tree passes; a block nested three deep fails it, named (pt9: 3 levels, allowed 2); a story layout embedding a story fails it',
    nTree.status === 0 && nDeep.status === 1 && /\[nest\] pt9: 3 levels of blocks \(allowed 2\)/.test(nDeep.stdout) && nSelf.status === 1 && /\[nest\] pt9: story embeds its own kind/.test(nSelf.stdout),
    [nTree.stdout.trim().split('\n')[0], nDeep.stdout.trim().split('\n').slice(1, 3), nSelf.stdout.trim().split('\n').slice(1, 3)]);
  tsec('nest');

  ok('no page error', errs.length === 0, errs.slice(0, 4));
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL crash ' + e.message); process.exit(1) });
