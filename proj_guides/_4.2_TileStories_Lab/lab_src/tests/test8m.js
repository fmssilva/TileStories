// v8m checks (Playwright + the installed Edge): node test8m.js -> PASS/FAIL per check
const { chromium, labUrl } = require('./pw');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 20000 }); await p.waitForTimeout(400);
  const R = src => p.evaluate(s => LAB.run(s), src);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  await R('D.card.hints.on=false;LAB.previewBar=false;P.profile.lang="en";P.guide.mute=true;ui.view="main";ui.stop="full";P.lens="";renderAll(false)');
  const shown = () => R('[].filter.call(scr.querySelectorAll("[data-ref]"),function(e){return/^[rb]:/.test(e.dataset.ref)&&e.getClientRects().length>0}).map(function(e){return e.dataset.ref})');
  // 1. the chips: under the hero, Everything first, then the interests this card's blocks carry (round P10.7t, call 145 g: the topics are
  //    the wall's interests, Terms › 8.2; Court life became Daily life, Politics Power and politics)
  ok('The chips under the hero: See it as · Everything, Architecture, Daily life, Power and politics', await R('var b=scr.querySelector(".lensbar");!!b&&b.previousElementSibling===scr.querySelector(".hero")&&[].map.call(b.querySelectorAll("[data-lens]"),function(x){return x.textContent}).join(",")==="Everything,Architecture,Daily life,Power and politics"&&b.getAttribute("aria-label")===TXT("lens_label")'));
  const all = await shown();
  // 2. a chip: the other topics' blocks step aside, the core stays, the lens's own get a badge; the order stays
  await p.locator('#ph [data-lens="daily"]').click(); await p.waitForTimeout(200);
  const court = await shown();
  ok('Daily life: the Before/After (Architecture) steps aside; the fun fact (Daily life) and the core stay', court.indexOf('b:b_ba') < 0 && court.indexOf('b:b_fun') >= 0 && court.indexOf('b:b_facts') >= 0 && court.indexOf('b:b_quiz') >= 0, court);
  ok('...the order of what stays is unchanged', JSON.stringify(court) === JSON.stringify(all.filter(r => court.indexOf(r) >= 0)));
  ok('...the fun fact carries the "Daily life" badge', await R('var e=scr.querySelector(\'[data-ref="b:b_fun"] .lensbadge\');!!e&&e.textContent==="Daily life"'));
  ok('...and the chip is pressed', await R('scr.querySelector(\'[data-lens="daily"]\').getAttribute("aria-checked")') === 'true');
  // 3. the first block in view stays where it was on the screen
  await p.locator('#ph [data-lens=""]').click(); await R('var q=scr.querySelector(\'[data-ref="b:b_quiz"]\');scr.style.overflowAnchor="none";scr.scrollTop+=q.getBoundingClientRect().top-scr.getBoundingClientRect().top-160'); await p.waitForTimeout(200);
  const before = await R('var top=scr.getBoundingClientRect().top,a=[].filter.call(scr.querySelectorAll("[data-ref]"),function(e){var r=e.getBoundingClientRect();return/^[rb]:/.test(e.dataset.ref)&&r.bottom>top+60&&!(D.wall.tags[e.dataset.ref]||[]).length&&e.getClientRects().length})[0];[a.dataset.ref,Math.round(a.getBoundingClientRect().top)]');
  await R('var c=scr.querySelector(\'[data-lens="politics"]\');c.click()'); await p.waitForTimeout(200);
  const after = await R(`Math.round(scr.querySelector('[data-ref="${before[0]}"]').getBoundingClientRect().top)`);
  ok('A lens change with hidden blocks above: the first core block in view stays where it was (no jump)', before[0] !== 'b:b_guide' && Math.abs(after - before[1]) <= 1 && await R('scr.querySelector(\'[data-ref="b:b_ba"]\').classList.contains("lenshidden")'), [before, after]);
  // 4. the story page: the same chips; a heading goes with its rows
  await R('P.lens="architecture";ui.view="story";renderAll(false);scr.scrollTop=0'); await p.waitForTimeout(300);
  const st = await shown();
  ok('Story, Architecture: the drawing, the additions and Then and now stay; What was inside (Daily life) and the move (Power and politics) step aside', st.indexOf('r:r1') >= 0 && st.indexOf('r:r4') >= 0 && st.indexOf('r:r6') >= 0 && st.indexOf('r:r5') < 0 && st.indexOf('r:r2') < 0 && !!(await R('scr.querySelector(".lensbar")')), st);
  await R('window.KT=JSON.stringify(D.wall.tags);["r:r9","r:r10","r:r11"].forEach(function(k){D.wall.tags[k]=["daily"]});P.lens="politics";renderAll(false)'); const st2 = await shown();
  ok('...a heading whose rows all step aside goes with them ("One morning in November")', st2.indexOf('r:r8') < 0 && st2.indexOf('r:r9') < 0 && st2.indexOf('r:r3') >= 0, st2);
  await R('D.wall.tags=JSON.parse(KT);renderAll(false)');
  // 5. the guide plays the core steps and the lens's own
  await R('P.lens="politics";ui.view="main";renderAll(false);startTour()');
  const ids = await R('D.tour.guideSteps.map(function(s){return s.id}).join(",")');
  ok('The guide with Power and politics: no Daily life step (g5) nor Architecture step (g6)', !/g5|g6/.test(ids) && /g4/.test(ids), ids);
  await R('stopTour();P.lens=""');
  // 6. below the minimum, no chips
  await R('D.card.lensCfg.min=4;var keep=JSON.stringify(D.wall.tags);window.KEEPT=keep;D.wall.tags={"b:b_fun":["daily"],"b:b_ba":["architecture"],"r:r5":["daily"]};ui.view="main";renderAll(false)');
  ok('Fewer tagged blocks than "Shown from": no chips', await R('!scr.querySelector(".lensbar")'));
  await R('D.wall.tags=JSON.parse(KEEPT);D.card.lensCfg.min=2;renderAll(false)');
  // 7. the chips' words: 4.5:1 or more, light and dark (pressed and not)
  for (const dark of [false, true]) {
    await R(`P.profile.mode="${(dark) ? 'dark' : 'phone'}";P.lens="politics";renderAll(false)`);
    const c = await R('var px=function(c){var m=c.match(/[\\d.]+/g).map(Number),k=c.indexOf("color(")===0?255:1;return[m[0]*k,m[1]*k,m[2]*k]},lum=function(a){return a.map(function(v){v/=255;return v<=.03928?v/12.92:Math.pow((v+.055)/1.055,2.4)}).reduce(function(s,v,i){return s+v*[.2126,.7152,.0722][i]},0)},min=99;scr.querySelectorAll(".lensbar .ts-chip,.lensbadge .ts-badge").forEach(function(e){var a=lum(px(getComputedStyle(e).color)),bg=getComputedStyle(e).backgroundColor,al=(bg.match(/[\\d.]+/g)||[]).map(Number),ga=al.length>3?al[3]:1,gr=px(getComputedStyle(scr).backgroundColor),bc=px(bg).map(function(v,i){return v*ga+gr[i]*(1-ga)}),b=lum(bc),r=(Math.max(a,b)+.05)/(Math.min(a,b)+.05);if(r<min)min=r});Math.round(min*100)/100');
    ok(`${dark ? 'dark' : 'light'}: the chips and badges at 4.5:1 or more`, c >= 4.5, c);
  }
  await R('P.profile.mode="phone";P.lens="";renderAll(false)');
  // 8. the Editor: Lenses (with its words); Specific Marker > 5 · Lenses: names, tags, a new topic
  ok('Editor: Lenses in Detail Card › 6 · See it as, three rows, its words', await R('var l=ed.querySelector(\'[data-fo="s8lens"]\');!!l&&!!l.closest(\'[data-fo="s8"]\')&&/On the story page too/.test(l.textContent)&&/Shown from/.test(l.textContent)&&(TXO.s8lens||[]).length===2'));
  await R('ui.tab="places";ui.op.m5=true;renderEditor()');
  // the topics' names: one box per topic in the scope bar's language (merge P3.5b4, 3ab77cc): 3; a topic's Yes / No carry data-topic (P3.5b9)
  // merge P6.3 (call 75 d, edit in place): 3.3.10 lists what is tagged, each a link to its Topics row in its own foldout (3.3.7, 3.3.8)
  ok('Places › 3.3.10 Lenses: what is tagged (cards, story rows and guide steps), each a link to its Interests row; the interests in Languages & Terms › 8.2 (seven), 4.7 pointing there (call 145 g)', await R('var m=ed.querySelector(\'[data-fo="m5"]\'),t0=ui.tab;ui.tab="words";ui.level=1;ui.op.w2=true;renderEditor();var nt=ed.querySelectorAll(\'[data-fo="w2"] [data-fo^="lens:"]\').length;ui.tab="card";ui.level=9;renderEditor();var pt=/Languages & Terms › 8.2/.test((ed.querySelector(\'[data-fo="s8topics"]\')||{}).textContent||"");ui.tab=t0;ui.level=1;renderEditor();m=ed.querySelector(\'[data-fo="m5"]\');!!m&&nt===7&&pt&&m.querySelectorAll(\'[data-goloc^="cb:"]\').length>0&&m.querySelectorAll(\'[data-goloc^="story:"]\').length>0&&m.querySelectorAll(\'[data-goloc^="gstep:"]\').length>0'));
  // the quiz's Topics row, in its block's foldout on 3.3.7 (P6.3): a real click on its Politics chip
  await R('ui.op["poi:"+(ui.m.poi||"painting")]=true;ui.op["n:3.3.7"]=true;ui.op.mcard=true;ui.op["cb:b_quiz"]=true;renderEditor();""'); await p.waitForTimeout(200);
  await p.locator('[data-topic="b:b_quiz|politics"][aria-pressed="false"]').scrollIntoViewIfNeeded(); await p.locator('[data-topic="b:b_quiz|politics"][aria-pressed="false"]').click(); await p.waitForTimeout(200);
  ok('Ticking an interest (the quiz block\'s Interests row): the quiz now belongs to Power and politics', await R('(D.wall.tags["b:b_quiz"]||[]).indexOf("politics")>=0'));
  // round P10.7t (call 145 g): the interests are the wall's Terms of kind Interest, Languages & Terms › 8.2: + Add an interest, its name, Remove
  await R('ui.tab="words";ui.level=1;ui.op={w2:true};renderEditor()');
  await p.locator('[data-lensadd]').click(); await p.waitForTimeout(200);
  ok('+ Add an interest (8.2): an eighth interest, offered in every block\'s Interests row', await R('wallInterests().length===8&&(kTopicsRow("b:b_quiz").match(/data-topic=/g)||[]).length===8'));
  await R('ui.op["lens:"+wallInterests()[7].id]=true;renderEditor();""'); await p.waitForTimeout(200);
  const ni = await R('D.wall.terms.indexOf(wallInterests()[7])');
  await p.locator(`input[data-lensn="${ni}|en"]`).fill('Military'); await p.waitForTimeout(500);
  ok('...its name, typed, in the Interests rows', await R('lensName(wallInterests()[7].id)==="Military"&&/Military/.test(kTopicsRow("b:b_quiz"))'));
  await p.locator(`[data-lensdel="${ni}"]`).click(); await p.waitForTimeout(200);
  ok('...Remove: gone', await R('wallInterests().length===7'));
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close();
})();
