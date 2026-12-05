// test10n (Playwright + the installed Edge): node tests/test10n.js -> PASS/FAIL per check. Merge round P2.2: the voice's coverage and the
// composed lines (services/voice-coverage.js's registry, each owner's voice.lines, guidance/present.js's split lines, editor/guide-voice.js's
// Coverage row, voicebench/script.json).
// [offer] every voice offered to visitors covers every line in every language (Ryan · Duarte and Sonia · Raquel: 100 %); a set that
//   loses one line leaves the offer (and Settings › The guide stops showing it, by real taps); ElevenLabs and Edge are never offered and
//   the Editor says developer-only.
// [edit] an edited word (a step's After the gesture, typed in the Specific Marker's Guide script, real keys) shows in Coverage at once:
//   missing in the voice in force, with its owner (guide/tour), its language and where, in the Editor's list too; the old words back:
//   covered again.
// [composed] every composed line is listed with how it speaks: the live ones (the answers, the points in view, a year's distance, the
//   false taps past the bound) each with its owner; the bounded counts are recorded lines (the quiz's score for every number of questions,
//   Don't say it!'s result for every slip count, its callback); the quiz's score and the callback are said as two lines, and Don't say it!'s
//   result and its false taps as two (the beat's lines, in order).
// [owners] every line names its owner module; the owners are the guide's modules (no line comes from the coverage itself).
// [script] voicebench/script.json is the registry's recorded lines (export_script.js reads it), each with its owner.
// MUTATE=1: the offer ignores the coverage, the registry forgets owners, the composed lines unlisted: [offer], [edit], [owners] and
//   [composed] turn red.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 600) : '')); };
  const until = async (src, ms) => { const t0 = Date.now(); while (Date.now() - t0 < ms) { if (await R(src)) return true; await W(60); } return false; };
  /* a real click at the element's middle (the mouse, as every guide test taps: Playwright's own click waited after a busy page's input
     for its next frame, past its 4 s, and the file stopped there) */
  const tap = async sel => { const l = p.locator(sel).first(); await l.scrollIntoViewIfNeeded({ timeout: 4000 }).catch(() => {}); const r = await l.boundingBox({ timeout: 4000 }); if (!r) throw new Error('no box to tap: ' + sel); await p.mouse.click(r.x + r.width / 2, r.y + r.height / 2); await W(250) };
  await until('voiceSets().length>=2', 10000);
  if (process.env.MUTATE) {
    await R('voiceOfferWhy=function(s){var c=voiceCoverage(s.id);return{ok:!s.private&&!VOICE_DEV_ONLY[s.provider],c:c,why:""}};' +
      'var _vl=voiceLines;voiceLines=function(o){return _vl(o).map(function(x){x.owner="";return x})};' +
      'var _vc=voiceCoverage;voiceCoverage=function(id){var c=_vc(id);c.composed=[];return c};""');
    console.log('MUTATION: the offer ignores the coverage, the registry forgets owners, the result\'s sentences said as one');
  }
  await R('if(G.on)stopTour();closeOverlays();LAB.previewBar=false;LAB.rowDemo=false;D.guidance.on=false;D.card.hints.on=false;P.guide={mute:true};P.introSeen=true;P.profile.lang="en";D.guide.voice.set=VOICE_DEFAULT;pointOpen("painting");goScreen("main",{stop:"full",reset:true});renderAll(false);""');

  // ---------- [offer] ----------
  const off = await R('voicesOffered().map(function(id){if(id==="device")return[id,1,1];var c=voiceCoverage(id);return[id,c.have,c.all]})');
  ok('[offer] every voice offered to visitors covers every line in every language (and the phone\'s voice is offered)', off.length >= 2 && off.every(x => x[1] === x[2]) && off.some(x => x[0] === 'azure-ryan-duarte') && off.some(x => x[0] === 'device'), off);   // V7d: only Ryan · Duarte is rendered (decided)
  await R('var s=voiceSets().filter(function(x){return x.id==="azure-ryan-duarte"})[0],l=voiceLines({lang:"pt"}).filter(function(x){return x.how!=="live"})[3];window.__k=fnvKey("pt|"+l.text);window.__f=s.files[__k];delete s.files[__k];renderAll(false)');
  const off2 = await R('[voicesOffered().indexOf("azure-ryan-duarte"),voiceOfferWords("azure-ryan-duarte")]');
  await R('if(G.on)stopTour();setOverlay("menu",false);goScreen("main",{stop:"full"});renderAll(false);scr.scrollTop=900;fabLayer()'); await W(400); await tap('#ph .gbtn'); await tap('#ph [data-gbgo="settings"]');
  const shown = await R('[!!ph.querySelector(\'[data-gset="voice|azure-ryan-duarte"]\'),!!ph.querySelector(\'[data-gset="voice|azure-sonia-raquel"]\'),!!ph.querySelector(\'[data-gset="voice|device"]\')]');
  ok('[offer] Ryan · Duarte one line short: it leaves the offer, the Editor says so, and Settings › The guide (real taps) no longer shows it', off2[0] < 0 && /^\d+ of \d+ lines · not offered to visitors/.test(off2[1]) && !shown[0] && !shown[1] && shown[2], { off2, shown });   // Sonia · Raquel is not offered either; the phone's voice stays
  await R('voiceSets().filter(function(x){return x.id==="azure-ryan-duarte"})[0].files[__k]=__f;setOverlay("settings",false);renderAll(false)');
  const dev = await R('voiceSets().filter(function(s){return s.provider==="eleven"||s.private}).map(function(s){return[s.id.slice(0,12),voicesOffered().indexOf(s.id),voiceOfferWords(s.id)]})');
  ok('[offer] ElevenLabs and Edge are never offered; the Editor says developer-only', dev.length >= 1 && dev.every(x => x[1] < 0 && /developer-only, not offered to visitors/.test(x[2])), dev);

  // ---------- [edit] ----------
  const OLD = await R('wordFor(byId(D.tour.guideSteps,"g6").after,"en")'), OLDW = await R('JSON.stringify(byId(D.tour.guideSteps,"g6").after)'), NEW = 'There it is: the palace, and the square that took its place.';
  await R('ui.tab="places";ui.sel.gstep="g6";ui.op.m3=true;ui.op["gs:g6"]=true;renderEditor();""'); await W(300);   // the Guide script: one foldout per step (P6.4)
  const f = p.locator('#ed textarea[data-gafter="g6|en"]').first(); await f.scrollIntoViewIfNeeded().catch(() => {}); await f.click(); await f.fill(''); await p.keyboard.type(NEW); await W(400);
  const ed1 = await R('var m=voiceCoverage("").miss.filter(function(x){return x.text===' + JSON.stringify(NEW) + '});[wordFor(byId(D.tour.guideSteps,"g6").after,"en"),m.length,m[0]&&m[0].owner,m[0]&&m[0].lang,m[0]&&m[0].where]');
  await R('ui.tab="guide";ui.level=9;ui.op={};renderEditor();""'); await W(300);
  const row = await R('var l=ed.querySelector(".vsmiss");l?l.textContent:""');
  ok('[edit] an edited word (a step\'s After the gesture, typed in the Guide script, real keys) shows in Coverage at once: missing in Ryan · Duarte, with its owner (guide/tour), language and where, in the Editor\'s list too', ed1[0] === NEW && ed1[1] >= 1 && ed1[2] === 'guide/tour' && ed1[3] === 'en' && /step \d+( · \w+)? · after the gesture/.test(ed1[4] || '') && row.indexOf('guide/tour') >= 0 && row.indexOf(NEW) >= 0, { ed1, row: row.slice(0, 160) });
  await R('byId(D.tour.guideSteps,"g6").after=JSON.parse(' + JSON.stringify(OLDW) + ');renderEditor();""');
  ok('[edit] ...its old words back: covered again (no line missing)', await R('voiceCoverage("").miss.length') === 0);

  // ---------- [composed] ----------
  const cp = await R('voiceCoverage("").composed.map(function(x){return x.owner+"|"+x.how+"|"+x.where.slice(0,40)})');
  ok('[composed] the live lines are listed with how they speak and their owner: the answers (guide/ask), the points in view and the time left asked, Expert and Fun (world/camera-ask, 3), a year\'s distance and the false taps past the bound (guidance/present)', cp.length === 6 && cp.filter(x => /^world\/camera-ask/.test(x)).length === 3 && cp.every(x => /\|live\|/.test(x)) && cp.some(x => /^guide\/ask/.test(x)) && cp.some(x => /^world\/camera-ask/.test(x)) && cp.filter(x => /^guidance\/present/.test(x)).length === 2, cp);
  const bd = await R('var sc=voiceLines({lang:"en"}),has=function(re){return sc.filter(function(x){return re.test(x.where)&&x.how==="recorded"}).length};[has(/The quiz · the score/),has(/the result: none caught of/),has(/the quiz\'s callback/),has(/false taps$/),has(/Tell me on Guess the year/),has(/the flipped card\'s back/)]');
  ok('[composed] the bounded counts are recorded lines: the quiz\'s score for 2 and 3 questions (7), Don\'t say it!\'s result per slip count, its callback, the false taps 3-12, Tell me on Guess the year, a flipped card\'s back', bd[0] === 7 && bd[1] >= 1 && bd[2] >= 2 && bd[3] === 10 && bd[4] >= 1 && bd[5] >= 1, bd);
  /* the beats said in turn: the quiz's score then the callback; Don't say it!'s result then the false taps (each its own say) */
  const said = await R('window.__said=[];window.__s0=say;say=function(t,w,e,o){__said.push(t);setTimeout(function(){e&&e()},10)};' +
    'G.gd.plan={point:"painting",wordScore:{word:"palace",caught:1,n:2,falses:4}};G.gd.ds=null;var B=G.gd.bt={kind:"finale",item:D.guidance.items.quizfinale,qs:["g1","g3"],right:2,k:2,c:{},clk:{acc:0,at:performance.now()}};gdQuizScore();' +
    'setTimeout(function(){var B2=G.gd.bt={kind:"wordres",item:Object.assign({},D.guidance.items.dontsay,{slipBack:false}),c:{},clk:{acc:0,at:performance.now()}};gdWordResult(B2)},300);""');
  await W(1200); const lines = await R('var x=__said.slice();say=window.__s0;G.gd.bt=null;G.gd.plan=null;gdBeatClose&&gdBeatClose();x');
  ok('[composed] the quiz\'s score and Don\'t say it!\'s callback are two lines; its result and the false taps two more, each one recorded', lines.length >= 4 && /2 out of 2|2 em 2/.test(lines[0]) && /caught me saying/.test(lines[1]) && /You caught 1/.test(lines[2]) && /4 taps/.test(lines[3]) && lines.slice(0, 4).every(t => !!t), lines);
  const rec4 = await R('var sc=voiceLines({lang:"en"});' + JSON.stringify(lines.slice(0, 4)) + '.map(function(t){return sc.some(function(x){return x.text===t&&x.how==="recorded"})})');
  ok('[composed] ...each of the four is in the registry as a recorded line', rec4.every(Boolean), rec4);

  // ---------- [owners] ----------
  const ow = await R('var o={};voiceLines().forEach(function(x){o[x.owner||"(none)"]=(o[x.owner||"(none)"]||0)+1});o');
  ok('[owners] every line names its owner module (the guide\'s modules, the card\'s block for a flipped back)', !ow['(none)'] && ['guide/tour', 'guide/person', 'guide/tell-more', 'guide/saved-place', 'guide/tour-end', 'guide/game-ask', 'guide/mascot-profile', 'guidance/catalog', 'guidance/present'].every(k => ow[k] > 0), ow);

  // ---------- [script] ----------
  const sj = JSON.parse(fs.readFileSync(path.join(__dirname, '..', '..', 'voicebench', 'script.json'), 'utf8'));
  const reg = await R('voiceLines().filter(function(x){return x.how!=="live"}).map(function(x){return x.lang+"|"+x.text})');
  const sset = new Set(sj.map(x => x.lang + '|' + x.text));
  ok('[script] voicebench/script.json is the registry\'s recorded lines (export_script.js), each with its owner', sj.length === reg.length && reg.every(k => sset.has(k)) && sj.every(x => !!x.owner), { script: sj.length, registry: reg.length });

  ok('no page errors', errs.length === 0, errs.slice(0, 4));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
