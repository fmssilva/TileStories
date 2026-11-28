// test10q (Playwright + the installed Edge): node tests/test10q.js -> PASS/FAIL per check. Merge round P2.3a: the voice's Editor and
// Settings (editor/guide-voice.js's Voice and guide, editor/app-tab.js's App › Settings, world/guide-button.js's Settings › The guide,
// phone/settings.js's Forget), VOICE_MAP.md §5.3:
// [editor] Guide › 1 · The mascot › Voice and guide: its rows in order, every label read whole (none cut), each row with a key has its ▸,
//   Coverage's ▸ on Coverage's own line, Offered to visitors names each set (round P10.7f, call 161 e: one published Azure set, Ryan ·
//   Duarte, offered once every line is rendered; Sonia · Raquel "this computer only", the page's list the same as tools/publish.py
//   HOME_ONLY_SETS), the music under the voice;
// [set] an Editor change of the voice set (a real pick of a complete stand-in set: a set covering every line under other voices, as
//   test9x's stand-in: a file for every recorded line) reaches the phone (the line's voice, Settings' voices) and Undo returns it;
// [offer] App › Settings › The voice Off (a real click): Settings › The guide shows no voices and a visitor's own voice gives way to the
//   author's; Undo: offered again; The visitor may change the language Off: no Language in Settings; Undo;
// [mascot] App › Settings › The mascot On: Settings › The guide offers it; Off there (a real tap): no mascot on the card, the ✦ alone;
//   Forget: the author's mascot back;
// [carry] Don't say it!'s result said once reads "once" in both languages (never "1 times" / "1 vezes"), and both offered sets have it
//   recorded; tools/review/inventory.json no longer lists D.guide.voiceSet.
// MUTATE=1: the mascot's offer ignored (the visitor's choice always read), Undo not putting D back, Don't say it!'s count always
//   "{0} times": [mascot], [set], [carry] turn red.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 700) : '')); };
  const until = async (src, ms) => { const t0 = Date.now(); while (Date.now() - t0 < ms) { if (await R(src)) return true; await W(60); } return false; };
  /* a real click at the element's middle (the mouse, as every guide test taps: Playwright's own click waited after a busy page's input
     for its next frame, past its 4 s, and the file stopped there) */
  const tap = async sel => { const l = p.locator(sel).first(); await l.scrollIntoViewIfNeeded({ timeout: 4000 }).catch(() => {}); const r = await l.boundingBox({ timeout: 4000 }); if (!r) throw new Error('no box to tap: ' + sel); await p.mouse.click(r.x + r.width / 2, r.y + r.height / 2); await W(250) };
  await until('voiceSets().length>=2', 10000);
  if (process.env.MUTATE) {
    await R('guideSetting=function(k){return P.guide[k]!=null?P.guide[k]:D.guide[k]};undo=function(){};var _t=TXT;TXT=function(k){return _t(k==="tour_word_none1"?"tour_word_none":k)};""');
    console.log('MUTATION: the mascot\'s offer ignored, Undo a no-op, the result said once as "{0} times"');
  }
  const BASE = 'if(G.on)stopTour();closeOverlays();LAB.previewBar=false;LAB.rowDemo=false;D.guidance.on=false;D.card.hints.on=false;P.guide={mute:true};P.introSeen=true;P.profile.asked=true;setProfile("lang","en");D.guide.voice.set=VOICE_DEFAULT;pointOpen("painting");goScreen("main",{stop:"half",reset:true});renderAll(false);';

  // ---------- [editor] ----------
  await R(BASE + 'ui.tab="guide";ui.op={s7mascot:true,"gt:voice":true};renderEditor();""'); await W(300);
  const rows = await R('[].map.call(ed.querySelectorAll(\'[data-fo="gt:voice"] > .inner > .row\'),function(r){var l=r.querySelector("label");return{t:l.firstChild?l.firstChild.textContent:"",cut:l.scrollWidth>l.clientWidth+1||l.scrollHeight>l.clientHeight+1,rd:l.classList.contains("rd"),key:rowKey(r)}})');
  const want = ['The voice', 'Visitor may change it', 'Offered to visitors', 'Coverage', 'Speaking now', 'Speeds', 'Speed', 'Visitor may change it', 'A line with no recording', 'Voice in this browser', 'Spoken answer', 'Voice of the answers', 'Music bed', 'Visitor may change it', 'Music volume', 'Under the voice', 'Track', 'Playing now'];
  ok('[editor] Voice and guide holds its rows in order, the music under the voice', JSON.stringify(rows.map(r => r.t)) === JSON.stringify(want), rows.map(r => r.t));
  ok('[editor] every label reads whole (none cut: "A line with no recording", "Voice of the answers")', rows.every(r => !r.cut), rows.filter(r => r.cut).map(r => r.t));
  ok('[editor] every row with a key has its ▸ (its demo)', rows.every(r => !r.key || r.rd), rows.filter(r => r.key && !r.rd).map(r => r.t));
  const cov = await R('var c=ed.querySelector(".vscov"),b=ed.querySelector("[data-vsdemo]"),l=[].filter.call(ed.querySelectorAll(\'[data-fo="gt:voice"] .row > label\'),function(x){return x.textContent==="Coverage"})[0];var rc=c.getBoundingClientRect(),rb=b.getBoundingClientRect(),rl=l.getBoundingClientRect();[Math.round(rb.top-rc.top),Math.round(rb.left-rc.right),Math.round(rl.top-rc.top)]');
  ok('[editor] Coverage\'s ▸ sits on Coverage\'s own line, beside its count, the label level with it', Math.abs(cov[0]) <= 8 && cov[1] >= -2 && cov[1] < 40 && Math.abs(cov[2]) <= 8, cov);
  const off = await R('(ed.querySelector(".gvoffer")||{}).textContent||""');
  const homeOnly = (/HOME_ONLY_SETS = \{([^}]*)\}/.exec(fs.readFileSync(path.join(__dirname, '..', 'tools', 'publish.py'), 'utf8')) || [, ''])[1].replace(/['\s]/g, '').split(',').filter(Boolean).sort().join();
  const pageHome = await R('VOICE_HOME_ONLY.slice().sort().join()');
  ok('[editor] Offered to visitors names each set: Ryan · Duarte offered, Sonia · Raquel this computer only (the page\'s list is publish.py\'s: ' + homeOnly + '), the phone\'s voice always',
    /Ryan · Duarte: offered/.test(off) && /Sonia · Raquel: not offered \(this computer only\)/.test(off) && /phone's voice: always offered/.test(off) && homeOnly === 'azure-sonia-raquel' && pageHome === homeOnly, [off, homeOnly, pageHome]);
  // the complete stand-in set ([set], [offer]): a file for every recorded line of the registry (so it is complete whatever is rendered
  // yet), under other voices; Ryan · Duarte's own recordings stand in for the sound
  await R('var rd=voiceSets().filter(function(s){return s.id==="azure-ryan-duarte"})[0],fl={};voiceLines().forEach(function(x){if(x.how==="live")return;var k=voiceKey(x.lang,x.text,x.recipe);fl[k]=rd.files[k]||{src:"x.mp3",text:x.text,lang:x.lang,words:[]}});' +
    'var zz={id:"zz-full",provider:"azure",label:"Azure Neural · en-GB-Zed / pt-PT-Zoe",voices:{en:"en-GB-ZedNeural",pt:"pt-PT-ZoeNeural"},files:fl,url:rd.url};window.VOICESETS.push(zz);G.vsOffer=null;G.vsMemo=null;renderEditor();""'); await W(300);

  // ---------- [set] ----------
  await p.locator('[data-fo="gt:voice"] [data-sel="@D.guide.voice.set"]').first().selectOption('zz-full'); await W(300);
  const s1 = await R('[D.guide.voice.set,voicePlan("line").label,undoCan?undoCan().undo:null]');
  await R('setOverlay("settings",true);renderPhone(true);""'); const sv = await R('var b=ph.querySelector(\'.vvoice [aria-checked="true"]\');b&&b.textContent');
  await R('closeOverlays();renderPhone(true);""'); await tap('#undo');
  const s2 = await R('[D.guide.voice.set,voicePlan("line").label]');
  ok('[set] The voice set to the stand-in Zed · Zoe (a real pick): the line\'s voice Zed, Settings\' voice pressed; Undo: Ryan · Duarte', s1[0] === 'zz-full' && /Zed/.test(s1[1]) && /Zed/.test(sv || '') && s2[0] === 'azure-ryan-duarte' && /Ryan/.test(s2[1]), [s1, sv, s2]);

  // ---------- [offer] ----------
  // the voice's "Visitor may change it" sits in 7.1 under The voice (P6.4: Settings' switches in their elements)
  await R('P.guide.voice="zz-full";ui.tab="guide";ui.op={s7mascot:true,"gt:voice":true};renderEditor();""');
  const o0 = await R('voicePlan("line").set');
  await tap('[data-set="@D.app.settings.guide.voice"][data-v="false"]');
  await R('setOverlay("settings",true);renderPhone(true);""'); const o1 = await R('[D.app.settings.guide.voice,!ph.querySelector(".vvoice"),voicePlan("line").set]');
  await R('closeOverlays();renderPhone(true);""'); await tap('#undo'); await R('setOverlay("settings",true);renderPhone(true);""');
  const o2 = await R('[D.app.settings.guide.voice,!!ph.querySelector(".vvoice"),voicePlan("line").set]');
  ok('[offer] App › Settings › The voice Off (a real click): no voices in Settings, the visitor\'s stand-in Zed · Zoe gives way to the author\'s Ryan · Duarte; Undo: offered, the visitor\'s again', o0 === 'zz-full' && o1[0] === false && o1[1] && o1[2] === 'azure-ryan-duarte' && o2[0] === true && o2[1] && o2[2] === 'zz-full', [o0, o1, o2]);
  await R('window.VOICESETS=window.VOICESETS.filter(function(x){return x.id!=="zz-full"});G.vsOffer=null;""');
  await R('closeOverlays();P.guide={mute:true};renderAll(true);""');
  await R('ui.tab="words";ui.op={w1:true};renderEditor();""');   // the language's "Visitor may change it" sits in 8.1 Languages (P6.4)
  await tap('[data-set="@D.app.settings.language"][data-v="false"]'); await R('setOverlay("settings",true);renderPhone(true);""');
  const l1 = await R('[D.app.settings.language,!ph.querySelector(".vlang")]'); await R('closeOverlays();renderPhone(true);""'); await tap('#undo'); await R('setOverlay("settings",true);renderPhone(true);""');
  const l2 = await R('[D.app.settings.language,!!ph.querySelector(".vlang")]');
  ok('[offer] The visitor may change the language Off: no Language in Settings; Undo: back', l1[0] === false && l1[1] && l2[0] === true && l2[1], [l1, l2]);

  // ---------- [mascot] ----------
  await R('closeOverlays();renderPhone(true);ui.tab="guide";ui.op={s7mascot:true,"gt:look":true};renderEditor();""');   // the mascot's: 7.1 › Look, under Character (P6.4)
  await tap('[data-set="@D.app.settings.guide.mascot"][data-v="true"]');
  await R('setOverlay("settings",true);renderPhone(true);""'); const m0 = await R('!!ph.querySelector(".vmascot")');
  await tap('.vset [data-gset="mascot|false"]'); await R('closeOverlays();goScreen("main",{stop:"full"});renderAll(false);startTour();""'); await W(800);
  const m1 = await R('[P.guide.mascot,guideSetting("mascot"),!!ph.querySelector(".mascot"),gbAzu()]');
  await R('stopTour();ui.tab="card";ui.op={s0:true,s0card:true};renderEditor();""'); await tap('[data-forget]'); await R('P.profile.asked=true;closeOverlays();renderAll(true);""');
  const m2 = await R('[P.guide.mascot,guideSetting("mascot")]');
  ok('[mascot] App › Settings › The mascot On: Settings offers it; Off there (a real tap): no mascot in the tour, the ✦ alone; Forget: the author\'s mascot back', m0 && m1[0] === false && m1[1] === false && !m1[2] && !m1[3] && m2[0] === undefined && m2[1] === true, [m0, m1, m2]);
  await R('D.app.settings.guide.mascot=false;P.guide.mascot=false;""'); const m3 = await R('guideSetting("mascot")'); await R('P.guide={mute:true};""');
  ok('[mascot] not offered (App › Settings › The mascot Off): a visitor\'s own Off is not read, the author\'s mascot shows', m3 === true, m3);

  // ---------- [carry] ----------
  const once = await R('["en","pt"].map(function(l){return withLang(l,function(){var B={};return TXT("tour_word_none1")})})');
  const reg = await R('var v=voiceLines().filter(function(x){return/Don.t say it! · the result: none caught of 1$/.test(x.where)});[v.map(function(x){return x.lang+"|"+x.text}),v.every(function(x){return vsCovered(x,voiceSets().filter(function(s){return s.id==="azure-ryan-duarte"})[0])&&vsCovered(x,voiceSets().filter(function(s){return s.id==="azure-sonia-raquel"})[0])}),voiceLines().filter(function(x){return/\\b1 (times|vezes)\\b/.test(x.text)}).map(function(x){return x.text})]');
  ok('[carry] Don\'t say it! said once, none caught: "once" in English and "uma vez" in Portuguese, recorded in both offered sets; no line says "1 times" / "1 vezes"', /once/.test(once[0]) && !/times|\{0\}/.test(once[0]) && /uma vez/.test(once[1]) && !/vezes|\{0\}/.test(once[1]) && reg[0].length === 2 && reg[0].every(x => /once|uma vez/.test(x)) && reg[1] && reg[2].length === 0, [once, reg]);
  const inv = fs.readFileSync(path.join(__dirname, '..', 'tools', 'review', 'inventory.json'), 'utf8');
  ok('[carry] tools/review/inventory.json no longer lists D.guide.voiceSet (it lists Voice and guide and App › Settings)', !/voiceSet/.test(inv) && /"gt:voice"/.test(inv) && /"ap:set"/.test(inv));

  ok('no page error', errs.length === 0, errs.slice(0, 5));
  console.log('time ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? fails + ' FAILED' : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
