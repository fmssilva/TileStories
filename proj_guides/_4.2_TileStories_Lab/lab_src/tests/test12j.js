// test12j (Playwright + the installed Edge, and the build's check in Node): node tests/test12j.js -> PASS/FAIL per check. Merge round
// P6.6, closing P6: every kind's parts in the reach table, the whole demo card in the matrix, and call 81's small fixes, by real input on
// the phone and on the Editor's own controls.
// [reach]    the build's [reach] (tools/block_check.js): the tree's every kind complete (its css, its js, its classes as its drawing has
//            them: 28 complete, 0 incomplete); a copy of the table with one part missing fails, naming the kind and the part (the Gallery
//            without galleryCapHtml, the Poll's css pointing at no rule, Sources without .fmt). Its Editor rows: each kind's foldout on
//            Detail Card › 4.3 opens on a real click and draws a row for each of its options (KOPT) and its Label row (but the Header).
// [matrix]   the whole demo card in the four looks (Premium and Playful, light and dark) at text M and L, PT and EN, re-themed in one
//            page by the profile: every block drawn; no two blocks overlap (each block's content ends above the next block); nothing
//            crosses the card's edges but what is meant to bleed (a bleed frame reaches them, a strip scrolls inside them); no text
//            clipped by its own box (a meant cut: the Story's fade, a line clamp, an ellipsis); no text under 13 px. Each ▶ of each
//            kind's 4.3 rows (a real click on the row's label) reaches its part: the ring found, in view on the phone (Premium light EN
//            M and Playful dark PT L).
// [ar]       Place In AR's frame shows the still of the model it places (the 3D model's record's still, Library › 5.1: the arch, not the
//            palace painting), as the 3D Model block's frame does under its canvas; a real pick of another Still on the model's record
//            (5.1) changes Place In AR's frame: it reads the record, at its owner.
// [credit]   a record's credit in the visitor's language: the Gallery's first picture "Anónimo, 1662" in PT and "Anonymous, 1662" in EN
//            under the strip, Before and After's "Anónimo" (a record, never a block's words); How we know (a real tap on the Reconstruction
//            label) says it in PT; Library › 5.1's Credit (typed, a real field) reaches the phone.
// [compares] Compare Points' Compares row (Places › 3.3.7, inside its block's foldout): a Compare Points block added by + Add block (a real
//            click) compares this place with the Domed church by default; a real pick of Castle hill makes the phone compare with it
//            (EN and PT names); the pick is the block's own (b.c.with), the kind's default unchanged.
// MUTATE=1 (or a list of the sections): each section's promise broken; each turns its section red.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path'), os = require('os'), { spawnSync } = require('child_process');
const LAB = path.join(__dirname, '..');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const ALL = ['reach', 'matrix', 'ar', 'credit', 'compares'];
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ALL : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');

  // ---------- [reach]: the build's check, on the tree and on copies of the table ----------
  const REG = require('../tools/block_registry');
  const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 't12j-'));
  const table = (name, edit) => { const t = JSON.parse(JSON.stringify(REG.map(e => ({ kind: e.kind, at: e.at, c: e.c, css: e.css, js: e.js, own: e.own })))); edit(t); const f = path.join(tmp, name + '.json'); fs.writeFileSync(f, JSON.stringify(t)); return f };
  const check = tbl => spawnSync('node', [path.join(LAB, 'tools', 'block_check.js')], { encoding: 'utf8', env: Object.assign({}, process.env, tbl ? { BLOCK_TABLE: tbl } : {}) });
  const kindOf = (t, k) => t.filter(e => e.kind === k)[0];
  const noCap = table('nocap', t => { const g = kindOf(t, 'gallery'); g.js = g.js.filter(n => n !== 'galleryCapHtml') });
  const stale = table('stale', t => { kindOf(t, 'poll').css = [['card/blocks.css', '\\.pollx']].concat(kindOf(t, 'poll').css.slice(1)) });
  const noFmt = table('nofmt', t => { const s = kindOf(t, 'sources'); s.css = [['card/blocks.css', '\\.srcs|\\.srcn']] });
  const tree = check(MUT.includes('reach') ? noCap : null), c1 = check(noCap), c2 = check(stale), c3 = check(noFmt);
  ok('[reach] the build\'s [reach]: every kind of the registry complete on the tree (28 complete, 0 incomplete; exit 0); a copy with one part missing fails, naming the kind and the part: the Gallery without galleryCapHtml, the Poll\'s css at no rule, Sources without .fmt',
    tree.status === 0 && / 28 complete \(0 incomplete, allowed 0\)/.test(tree.stdout) && c1.status === 1 && /\[reach\] gallery: incomplete.*galleryCapHtml/.test(c1.stdout) &&
    c2.status === 1 && /\[reach\] poll: incomplete.*\\\.pollx styles no rule/.test(c2.stdout) && c3.status === 1 && /\[reach\] sources: incomplete.*class \.fmt/.test(c3.stdout),
    { tree: tree.stdout.split('\n').slice(0, 3), c1: c1.stdout.split('\n')[1], c2: c2.stdout.split('\n')[1], c3: c3.stdout.split('\n')[1] });
  fs.rmSync(tmp, { recursive: true, force: true });
  tsec('reach (build)');

  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse);
  const M = {
    matrix: 'document.head.insertAdjacentHTML("beforeend","<style>#ph .poll{margin-bottom:-90px!important}#ph .qf{width:140%!important}#ph .cblock .ts-row__trail small{font-size:11px!important}</style>");',
    ar: 'modelStill=function(){return"media:paco_before_1755"};',
    credit: 'mediaCredit=function(r){return r&&r.credit?wordIn(r.credit,"en"):""};',
    compares: 'comparePlaces=function(b){return[pointPlace(),placeById("domed_church")]};'
  };
  for (const k of MUT) if (M[k]) { await R(M[k] + '""'); console.log('MUTATION: ' + k) }
  if (MUT.includes('reach')) console.log('MUTATION: reach (the tree\'s check run on the copy without galleryCapHtml)');
  const base = 'if(G.on)stopTour();gdStop("test");closeOverlays();D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.asked=true;LAB.previewBar=false;D.guide.mascot=false;ui.device="phone_p";DEVICES.phone_p.h=844;ui.kq={};ui.chosen={};D.wall.theme={};';
  const prof = (style, mode, lang, text, motion) => R(base + `P.profile.style="${style}";P.profile.mode="${mode}";P.profile.lang="${lang}";P.profile.text="${text || 'l'}";P.profile.motion="${motion || 'reduced'}";emit("profileChanged","test");""`);
  const demo = async () => { await R('closeOverlays();goScreen("democard",{stop:"full",reset:true});renderAll(false);""'); await W(500) };
  const bid = kind => R(`(LAB.demoCard.filter(function(x){return x.kind===${JSON.stringify(kind)}})[0]||{}).id`);
  const at = async kind => { const id = await bid(kind); await R(`var e=scr.querySelector('[data-ref="b:${id}"]');if(e)scr.scrollTop=Math.max(0,e.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-90);""`); await W(300); return `[data-ref="b:${id}"]` };
  const openEd = async (tab, folds) => { await R(`ui.tab="${tab}";ui.level=1;ui.op={};${JSON.stringify(folds)}.forEach(function(k){ui.op[k]=true});if("${tab}"==="places")ui.m.poi="painting";renderEditor();""`); await W(400) };
  const tapIn = async sel => { const l = p.locator('#ph ' + sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(450); return true };
  const tapEd = async sel => { const l = p.locator('#ed ' + sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(450); return true };
  const KOPT = await J('(function(){var o={};BLOCK_KINDS.forEach(function(r){o[r.key]=(KOPT[r.key]||[]).map(function(x){return x[1]})});return o})()');
  const SEC = await J('(function(){var o={};BLOCK_KINDS.forEach(function(r){o[r.key]=secOfKind(r.key)});return o})()');

  // ---------- [reach]: each kind's Editor rows on 4.3 (a real click opens its foldout) ----------
  await prof('premium', 'light', 'en', 'm');
  const edMiss = {};
  await openEd('card', ['s3', 's3b'].concat([...new Set(Object.values(SEC))].map(x => 'bs:' + x)));
  for (const k of Object.keys(KOPT)) {
    const sum = p.locator(`#ed [data-fo="bd:${k}"] > summary`).first();
    if (!(await sum.count())) { edMiss[k] = 'no foldout'; continue }
    await sum.scrollIntoViewIfNeeded(); await sum.click(); await W(250);
    // a row's label: its option's name, then its marks (a proposal's tag)
    const labels = await J(`[].map.call(ed.querySelectorAll('[data-fo="bd:${k}"] .row > label'),function(l){return l.textContent.trim()})`);
    const want = KOPT[k].concat(k === 'header' ? [] : ['Label']), miss = want.filter(w => !labels.some(l => l === w || l.indexOf(w + ' ') === 0));
    if (miss.length) edMiss[k] = miss;
  }
  ok('[reach] each kind\'s Editor rows: its foldout on Detail Card › 4.3 opens on a real click and draws a row for each of its options (KOPT) and its Label row (the Header has none), the 28 kinds (call 229: Learn more the 28th)',
    Object.keys(KOPT).length === 28 && Object.keys(edMiss).length === 0, edMiss);
  tsec('reach (Editor)');

  // ---------- [matrix]: the demo card in the four looks, M and L, PT and EN ----------
  // the card's blocks measured in the page: their boxes, what crosses the card's edges, clipped text, text under 13 px
  const MEASURE = `(function(){var S=scr.getBoundingClientRect(),out={n:0,overlap:[],edge:[],clip:[],small:[],missing:[]};
    var items=[].filter.call(scr.querySelectorAll('.item[data-ref^="b:"]'),function(it){var r=it.getBoundingClientRect();return r.height>0&&getComputedStyle(it).display!=="none"});
    LAB.demoCard.forEach(function(b){if(b.kind!=="header"&&!scr.querySelector('.item[data-ref="b:'+b.id+'"]'))out.missing.push(b.kind)});
    var kindOf=function(it){var id=it.dataset.ref.slice(2),b=LAB.demoCard.filter(function(x){return x.id===id})[0];return b?b.kind:id};
    var vis=function(e){var c=getComputedStyle(e);return c.visibility!=="hidden"&&c.display!=="none"&&parseFloat(c.opacity)>0.01};
    var clipsX=function(c){return c.overflowX!=="visible"},clipsY=function(c){return c.overflowY!=="visible"};
    var meant=function(e){return!!e.closest(".capfade,[aria-hidden=true],.sr-only")};
    items.sort(function(a,b){return a.getBoundingClientRect().top-b.getBoundingClientRect().top});
    items.forEach(function(it,i){out.n++;var k=kindOf(it),R=it.getBoundingClientRect(),next=items[i+1]&&items[i+1].getBoundingClientRect(),bottom=R.bottom;
      (function walk(e,cut){[].forEach.call(e.children,function(c){if(!vis(c))return;var cs=getComputedStyle(c),r=c.getBoundingClientRect(),fixed=cs.position==="fixed";
        if(r.width>0&&r.height>0&&!fixed){if(!cut){bottom=Math.max(bottom,r.bottom);if(r.left<S.left-0.5||r.right>S.right+0.5)out.edge.push(k+" "+(c.className&&c.className.baseVal==null?String(c.className).split(" ")[0]:c.tagName)+" "+Math.round(r.left-S.left)+".."+Math.round(r.right-S.left)+"/"+Math.round(S.width))}
          var own=[].some.call(c.childNodes,function(n){return n.nodeType===3&&n.textContent.trim()});
          if(own&&!meant(c)){var fs=parseFloat(cs.fontSize);if(fs<12.95)out.small.push(k+" "+c.tagName+" "+fs+"px “"+c.textContent.trim().slice(0,24)+"”");
            if(cs.textOverflow!=="ellipsis"&&cs.webkitLineClamp==="none"&&(clipsX(cs)&&c.scrollWidth>c.clientWidth+1||clipsY(cs)&&c.scrollHeight>c.clientHeight+1))out.clip.push(k+" “"+c.textContent.trim().slice(0,24)+"” "+c.scrollWidth+"/"+c.clientWidth+" "+c.scrollHeight+"/"+c.clientHeight)}}
        walk(c,cut||clipsX(cs)||clipsY(cs))})})(it,false);
      if(next&&bottom>next.top+1)out.overlap.push(k+" ends "+Math.round(bottom-next.top)+" px into "+kindOf(items[i+1]))});
    return out})()`;
  const LOOKS = [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']];
  const mx = {}, mxBad = [];
  for (const [st, md] of LOOKS) for (const text of ['m', 'l']) for (const lang of ['pt', 'en']) {
    await prof(st, md, lang, text); await demo();
    const H = await R('scr.scrollHeight'), vh = await R('scr.clientHeight'), seen = { n: 0, overlap: [], edge: [], clip: [], small: [], missing: [] };
    // page by page down the card (a block drawn as it nears the view: the 3D, the 360), each page measured
    for (let y = 0; y < H; y += Math.round(vh * 0.8)) { await R('scr.scrollTop=' + y + ';""'); await W(120); const m = await J(MEASURE); seen.n = Math.max(seen.n, m.n); ['overlap', 'edge', 'clip', 'small', 'missing'].forEach(f => m[f].forEach(x => { if (seen[f].indexOf(x) < 0) seen[f].push(x) })) }
    const tag = st + '/' + md + '/' + text + '/' + lang; mx[tag] = seen.n;
    ['overlap', 'edge', 'clip', 'small'].forEach(f => seen[f].forEach(x => mxBad.push(tag + ' [' + f + '] ' + x)));
    if (seen.missing.length) mxBad.push(tag + ' [missing] ' + seen.missing.join(','));
  }
  const nBlocks = await R('LAB.demoCard.filter(function(b){return b.kind!=="header"}).length');
  ok(`[matrix] the whole demo card (${nBlocks} blocks and the hero) in the four looks at text M and L, PT and EN (16 profiles, one page re-themed): every block drawn, no two blocks overlap, nothing past the card's edges but a bleed, no text clipped by its box, no text under 13 px`,
    Object.keys(mx).length === 16 && Object.values(mx).every(n => n >= nBlocks) && mxBad.length === 0, { bad: mxBad.slice(0, 10), n: mxBad.length, blocks: mx });
  tsec('matrix');

  // each ▶ of each kind's rows on 4.3 (a real click on the row's label): its ring found, in view on the phone
  const playBad = [], playN = {};
  // one kind's foldout open at a time (the Editor kept small); its own rows (not a nested foldout's: an element look, a link), each label
  // marked by its place; motion reduced (the ring, not a motion, is what is read)
  const mark = k => `(function(){var ls=[].filter.call(ed.querySelectorAll('[data-fo="bd:${k}"] .row > label.rd'),function(l){return l.closest("[data-fo]").dataset.fo==="bd:${k}"});
    ls.forEach(function(l,i){l.dataset.t12j=i});return JSON.stringify(ls.map(function(l){return l.textContent.trim()}))})()`;
  for (const [st, md, lang, text] of [['premium', 'light', 'en', 'm'], ['playful', 'dark', 'pt', 'l']]) {
    await prof(st, md, lang, text); let n = 0;
    for (const k of Object.keys(KOPT)) {
      const path = ['s3', 's3b', 'bs:' + SEC[k], 'bd:' + k], tk = Date.now();
      await openEd('card', path); const keys = JSON.parse(await R(mark(k)));
      for (let j = 0; j < keys.length; j++) {
        if (!(await p.locator(`#ed label[data-t12j="${j}"]`).count())) { await openEd('card', path); await R(mark(k)) }
        const lb = p.locator(`#ed label[data-t12j="${j}"]`).first();
        if (!(await lb.count())) { playBad.push(`${st}/${md} ${k} › ${keys[j]}: its label gone`); continue } await R('delete document.body.dataset.rowdemo;""');
        try { await lb.scrollIntoViewIfNeeded({ timeout: 3000 }); await lb.click({ timeout: 3000 }) } catch (e) { playBad.push(`${st}/${md} ${k} › ${keys[j]}: its label not clickable (${String(e.message).slice(0, 80)})`); continue }
        n++; let r = null;
        for (let w = 0; w < 8; w++) { await W(200); r = await J(`(function(){var d=(document.body.dataset.rowdemo||"").split("|"),e=ph.querySelector(".pfocus"),P=ph.getBoundingClientRect(),q=e&&e.getBoundingClientRect();
          return{state:d[1]||"none",sel:d[2]||"",inView:!!q&&q.bottom>P.top&&q.top<P.bottom&&q.right>P.left&&q.left<P.right}})()`); if (r.state !== 'none' && r.inView) break }
        if (r.state !== 'found' || !r.inView) playBad.push(`${st}/${md} ${k} › ${keys[j]}: ${r.state} ${r.sel} ${r.inView ? '' : '(not in view)'}`);
      }
      if (Date.now() - tk > 15000) console.log('SLOW ▶ ' + k + ' ' + keys.length + ' rows ' + (Date.now() - tk) + ' ms');
    }
    playN[st + '/' + md] = n; tsec('▶ ' + st + '/' + md);
  }
  ok('[matrix] each ▶ of each kind\'s 4.3 rows (a real click on its label) reaches its part: the ring found and in view on the phone (Premium light EN M, Playful dark PT L)',
    Object.values(playN).every(n => n >= 40) && playBad.length === 0, { playN, bad: playBad.slice(0, 8), n: playBad.length });
  tsec('matrix ▶');

  // ---------- [ar] ----------
  await prof('premium', 'light', 'pt', 'l'); await demo();
  const still = await J('(function(){var r=mediaRec("media:azulejo_arch"),s=mediaRec(r.still);return{still:r.still,file:s?s.file:"",kind:s?s.kind:"",recon:mediaIsRecon(s)}})()');
  let s = await at('place_in_ar');
  const ar0 = await J(`(function(){var i=scr.querySelector('${s} .arstill img');return i?i.getAttribute("src"):""})()`);
  s = await at('model_3d');
  const m3 = await J(`(function(){var i=scr.querySelector('${s} .ts-model__fallback');return i?i.getAttribute("src"):""})()`);
  // a real pick of another Still on the model's record (Library › 5.1)
  const ri = await R('D.media.findIndex(function(r){return r.id==="azulejo_arch"})');
  await openEd('library', ['ml:all', 'ml:r:azulejo_arch']);
  const stSel = `#ed select[data-sel="@D.media.${ri}.still"]`;
  let picked = false; if (await p.locator(stSel).count()) { await p.locator(stSel).scrollIntoViewIfNeeded(); await p.selectOption(stSel, 'media:paco_gallery_3'); await W(500); picked = true }
  await demo(); s = await at('place_in_ar');
  const ar1 = await J(`(function(){var i=scr.querySelector('${s} .arstill img');return i?i.getAttribute("src"):""})()`);
  if (picked) { await openEd('library', ['ml:all', 'ml:r:azulejo_arch']); await p.selectOption(stSel, still.still); await W(400) }
  const back = await R(`mediaRec("media:azulejo_arch").still`);
  ok('[ar] Place In AR\'s frame shows the model\'s still (its record\'s, Library › 5.1: the arch, a picture of the model, a reconstruction), the same as the 3D Model\'s frame under its canvas, never the palace painting; a real pick of another Still on the model\'s record changes Place In AR\'s frame',
    still.still === 'media:azulejo_arch_still' && still.kind === 'picture' && still.recon && ar0 === still.file && m3 === still.file && !/paco_before/.test(ar0) && picked && /paco_gallery_3/.test(ar1) && back === still.still,
    { still, ar0, m3, picked, ar1, back });
  tsec('ar');

  // ---------- [credit] ----------
  const credits = async lang => { await prof('premium', 'light', lang, 'l'); await demo(); const g = await at('gallery'), gc = await J(`(function(){var e=scr.querySelector('${g} [data-gcap] small');return e?e.textContent.trim():""})()`);
    const ba = await at('before_after'), bc = await J(`(function(){var e=scr.querySelector('${ba} .ts-media__caption small, ${ba} figcaption small');return e?e.textContent.trim():""})()`); return { gc, bc, ba } };
  const cPt = await credits('pt');
  const hk = await tapIn(`${cPt.ba} .ts-recon`); const how = await J('(function(){var h=ph.querySelector(".ts-howknow__src");return h?h.textContent:""})()'); await R('if(typeof howKnowClose==="function")howKnowClose();closeOverlays();""');
  const cEn = await credits('en');
  // Library › 5.1: the first picture's Credit, typed in PT
  await prof('premium', 'light', 'pt', 'l');
  await openEd('library', ['ml:all', 'ml:r:paco_gallery_1']);
  const cf = p.locator('#ed [data-mlcredit][data-kw="pt"]').first(); let typed = false;
  if (await cf.count()) { await cf.scrollIntoViewIfNeeded(); await cf.click(); await cf.fill('Autor desconhecido, 1662'); await W(500); typed = true }
  await demo(); let g2 = await at('gallery'); const gcT = await J(`(function(){var e=scr.querySelector('${g2} [data-gcap] small');return e?e.textContent.trim():""})()`);
  await R('var r=mediaRec("media:paco_gallery_1");r.credit=T("Anonymous, 1662","Anónimo, 1662");renderAll(false);""');
  ok('[credit] a record\'s credit in the visitor\'s language: the Gallery\'s first picture "Anónimo, 1662" (PT) / "Anonymous, 1662" (EN) under the strip, Before and After\'s "Anónimo" / "Anonymous"; How we know (a real tap on the Reconstruction label) says "Anónimo"; 5.1\'s Credit typed in PT (a real field) reaches the phone',
    cPt.gc === 'Anónimo, 1662' && cEn.gc === 'Anonymous, 1662' && cPt.bc === 'Anónimo' && cEn.bc === 'Anonymous' && hk && /Anónimo/.test(how) && !/Anonymous|Unknown/.test(how) && typed && gcT === 'Autor desconhecido, 1662',
    { cPt, cEn, hk, how, typed, gcT });
  tsec('credit');

  // ---------- [compares] ----------
  await prof('premium', 'light', 'en', 'm');
  await openEd('places', ['n:3.3', 'poi:painting', 'n:3.3.7', 'mcard']);
  const n0 = await R('D.poi.card.length'); const added = await tapEd('[data-cadd="compare_points"]');
  const nb = await J('(function(){var b=D.poi.card[D.poi.card.length-1];return{id:b.id,kind:b.kind}})()');
  const names = async () => { await R('closeOverlays();goScreen("main",{stop:"full"});renderAll(false);""'); await W(300); await R(`var e=scr.querySelector('[data-ref="b:${nb.id}"]');if(e)scr.scrollTop=Math.max(0,e.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-90);""`); await W(250);
    return J(`[].map.call(scr.querySelectorAll('[data-ref="b:${nb.id}"] .cond__name'),function(e){return e.textContent.trim()})`) };
  const before = await names();
  await openEd('places', ['n:3.3', 'poi:painting', 'n:3.3.7', 'mcard', 'cb:' + nb.id]); await R(`ui.sel.cblock="${nb.id}";""`);
  const cs = `#ed [data-fo="cb:${nb.id}"] select[data-sel="cb.c.with"]`;
  const row = await J(`(function(){var s=ed.querySelector('[data-fo="cb:${nb.id}"] select[data-sel="cb.c.with"]');if(!s)return null;var r=s.closest(".row");return{label:(r.querySelector("label")||{}).textContent,node:(s.closest("[data-node]")||{dataset:{}}).dataset.node,opts:[].map.call(s.options,function(o){return o.value}),cur:s.value}})()`);
  let pickedC = false; if (row) { await p.locator(cs).scrollIntoViewIfNeeded(); await p.selectOption(cs, 'castle_hill'); await W(500); pickedC = true }
  const after = await names(); await prof('premium', 'light', 'pt', 'm'); const afterPt = await names();
  const own = await J(`(function(){var b=byId(D.poi.card,"${nb.id}");return{c:b.c||null,kind:KWORDS.compare_points.with}})()`);
  await R(`D.poi.card=D.poi.card.filter(function(b){return b.id!=="${nb.id}"});renderAll(false);""`);
  ok('[compares] Compare Points\' Compares row sits inside its block\'s foldout on 3.3.7 (a block added by + Add block, a real click): this place and the Domed church by default; a real pick of Castle hill makes the phone compare with it (EN "Castle Hill", PT "A Colina do Castelo", call 170 b); the pick is the block\'s own (b.c.with), the kind\'s default unchanged',
    added && nb.kind === 'compare_points' && JSON.stringify(before) === JSON.stringify(['The Ribeira Palace', 'The Domed church']) && !!row && row.label === 'Compares' && row.node === '3.3.7' && row.cur === 'domed_church' &&
    row.opts.indexOf('castle_hill') >= 0 && row.opts.indexOf('ribeira_palace') < 0 && pickedC && JSON.stringify(after) === JSON.stringify(['The Ribeira Palace', 'Castle Hill']) &&
    JSON.stringify(afterPt) === JSON.stringify(['O Paço da Ribeira', 'A Colina do Castelo']) && own.c && own.c.with === 'castle_hill' && own.kind === 'domed_church', { n0, added, nb, before, row, after, afterPt, own });
  tsec('compares');

  ok('no page error', errs.length === 0, errs.slice(0, 5));
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL crash ' + e.message); process.exit(1) });
