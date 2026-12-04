// test12jb (Playwright + the installed Edge, about 2-5 min): node tests/test12jb.js -> PASS/FAIL per check. test12j's ▶ walk, Premium light EN M.
// [matrix]'s ▶ walk: each ▶ of each kind's Detail Card › 4.3 rows (a real click on the row's label) reaches its part: the ring found,
//            in view on the phone, every kind's rows (at least 40 presses), in one profile; the other profile in its twin file.
// test12j's split (decision pass, step 1, each file under 300 s): test12j [reach], [matrix]'s measure, [ar], [credit], [compares];
// test12jb the ▶ walk in Premium light EN M; test12jc the ▶ walk in Playful dark PT L. No mutation (the walk never had one).
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path'), os = require('os'), { spawnSync } = require('child_process');
const LAB = path.join(__dirname, '..');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = []; // the ▶ walk is not mutated (as in test12j before its split)
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');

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
  const base = 'if(G.on)stopTour();gdStop("test");closeOverlays();D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.asked=true;LAB.previewBar=false;D.guide.mascot=false;ui.device="phone_p";DEVICES.phone_p.h=844;ui.kq={};ui.chosen={};D.wall.theme={};';
  const prof = (style, mode, lang, text, motion) => R(base + `P.profile.theme="${style}";P.profile.mode="${mode}";P.profile.lang="${lang}";P.profile.text="${text || 'l'}";P.profile.motion="${motion || 'reduced'}";emit("profileChanged","test");""`);
  const demo = async () => { await R('closeOverlays();goScreen("democard",{stop:"full",reset:true});renderAll(false);""'); await W(500) };
  const bid = kind => R(`(LAB.demoCard.filter(function(x){return x.kind===${JSON.stringify(kind)}})[0]||{}).id`);
  const at = async kind => { const id = await bid(kind); await R(`var e=scr.querySelector('[data-ref="b:${id}"]');if(e)scr.scrollTop=Math.max(0,e.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-90);""`); await W(300); return `[data-ref="b:${id}"]` };
  const openEd = async (tab, folds) => { await R(`ui.tab="${tab}";ui.level=1;ui.op={};${JSON.stringify(folds)}.forEach(function(k){ui.op[k]=true});if("${tab}"==="places")ui.m.poi="painting";renderEditor();""`); await W(400) };
  const tapIn = async sel => { const l = p.locator('#ph ' + sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(450); return true };
  const tapEd = async sel => { const l = p.locator('#ed ' + sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(450); return true };
  const KOPT = await J('(function(){var o={};BLOCK_KINDS.forEach(function(r){o[r.key]=(KOPT[r.key]||[]).map(function(x){return x[1]})});return o})()');
  const SEC = await J('(function(){var o={};BLOCK_KINDS.forEach(function(r){o[r.key]=secOfKind(r.key)});return o})()');

  // each ▶ of each kind's rows on 4.3 (a real click on the row's label): its ring found, in view on the phone
  const playBad = [], playN = {};
  // one kind's foldout open at a time (the Editor kept small); its own rows (not a nested foldout's: an element look, a link), each label
  // marked by its place; motion reduced (the ring, not a motion, is what is read)
  const mark = k => `(function(){var ls=[].filter.call(ed.querySelectorAll('[data-fo="bd:${k}"] .row > label.rd'),function(l){return l.closest("[data-fo]").dataset.fo==="bd:${k}"});
    ls.forEach(function(l,i){l.dataset.t12j=i});return JSON.stringify(ls.map(function(l){return l.textContent.trim()}))})()`;
  for (const [st, md, lang, text] of [['premium', 'light', 'en', 'm']]) {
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
  ok('[matrix] each ▶ of each kind\'s 4.3 rows (a real click on its label) reaches its part: the ring found and in view on the phone (Premium light EN M; Playful dark PT L is test12jc\'s)',
    Object.keys(playN).length === 1 && Object.values(playN).every(n => n >= 40) && playBad.length === 0, { playN, bad: playBad.slice(0, 8), n: playBad.length });
  tsec('matrix ▶');

  ok('no page error', errs.length === 0, errs.slice(0, 5));
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL crash ' + e.message); process.exit(1) });
