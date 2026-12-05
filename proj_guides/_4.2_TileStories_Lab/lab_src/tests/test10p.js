// test10p (Playwright + the installed Edge): node tests/test10p.js -> PASS/FAIL per check. Merge round P2.3a: the language by real input
// (services/language.js, phone/settings.js, phone/preview-bar.js, editor/words-tab.js), LANG_MOTION_MAP.md §5:
// [click] Settings › Português (a real tap) changes every speaker and every label: P.profile.lang through setProfile, the phone's lang
//   attribute pt-PT, the Settings panel's words, a step's caption, a tip, the card's words, the tour's end, the speed chip's "1,5×", the
//   recognition's and the AI's locale (read through the probe: the agent's and the view's context, the AI's language);
// [forget] Forget (Detail Card › 0 · Preview & Test, a real click) brings the opening language back (the default: Phone);
// [phone] the preview bar's phone language (real taps) at pt-BR with Opens in = The phone's: a first open is in Portuguese ("phone, another
//   region"); Same language, another region = The fallback (a real click in Languages & Terms): English; Undo: Portuguese again; 1.1 › Language (Opens in, its one home)
//   = The fallback: English, Undo back;
// [locale] a language's locale (Languages & Terms, a real pick): pt-BR is the phone's lang attribute, the AI's and the recognition's
//   locale; Undo: pt-PT; each language Ready for visitors (EN, PT);
// [nopack] French added in the Editor (a real pick and click): its locale fr-FR, Ready for visitors says Not ready and no grammar pack;
//   in French a point's name mid-sentence keeps its article as written (never English's lower-cased "the"), a list is written French's
//   way ("et"), the speed chip French's ("1,5"); right-to-left languages are not in the Add list;
// [sweep] the Portuguese sweep: the card at each stop, the story page, Contents, Settings, Explore, a tour step, a tip, the tour's end,
//   drawn in Portuguese: no visible text whose words are all on an English list.
// MUTATE=1: numbers in the computer's form (fmtNum ignores the language), English's pack for a language without one, Same language another
//   region ignored, the card's UI words read in English: [click], [nopack], [phone], [sweep] turn red.
const { chromium, labUrl } = require('./pw');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message + ' @ ' + String(e.stack).split('\n').slice(1, 4).map(x => x.trim()).join(' | ')));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 700) : '')); };
  const until = async (src, ms) => { const t0 = Date.now(); while (Date.now() - t0 < ms) { if (await R(src)) return true; await W(60); } return false; };
  /* a real click at the element's middle (the mouse, as every guide test taps: Playwright's own click waited after a busy page's input
     for its next frame, past its 4 s, and the file stopped there) */
  const tap = async sel => { const l = p.locator(sel).first(); await l.scrollIntoViewIfNeeded({ timeout: 4000 }).catch(() => {}); const r = await l.boundingBox({ timeout: 4000 }); if (!r) throw new Error('no box to tap: ' + sel); await p.mouse.click(r.x + r.width / 2, r.y + r.height / 2); await W(250) };
  if (process.env.MUTATE) {
    await R('fmtNum=function(n){return String(n)};langPack=function(part,lang){var q=langPacks()[part];if(!q)return undefined;return q.by.hasOwnProperty(lang)?q.by[lang]:q.by.en};' +
      'var _lr=langResolve;langResolve=function(pick,langs,env){var l=JSON.parse(JSON.stringify(langs||{}));l.near="use";return _lr(pick,l,env)};' +
      'var _tx=TXT;TXT=function(k){var o=D.words.tx[k];return o?(o.en||k):k};""');
    console.log('MUTATION: numbers in one form, English\'s pack for French, another region always used, the UI words in English');
  }
  const BASE = 'if(G.on)stopTour();closeOverlays();LAB.previewBar=true;LAB.rowDemo=false;D.guidance.on=false;D.card.hints.on=false;P.guide={mute:true};P.introSeen=true;P.profile.asked=true;';
  await R(BASE + 'profileForget();P.profile.asked=true;LAB.phone.lang="en-GB";pointOpen("painting");goScreen("main",{stop:"half",reset:true});renderAll(false);""');
  ok('[click] the start: the default pick Phone, an en-GB phone: English, the phone\'s', await R('var n=langNow();n.lang==="en"&&n.why==="phone"&&P.profile.lang==="phone"&&ph.getAttribute("lang")==="en-GB"'), await R('[langNow(),ph.getAttribute("lang")]'));

  // ---------- [click] ----------
  await R('setOverlay("settings",true);renderPhone(true);""'); await until('!!ph.querySelector(".vset .vlang")', 3000);
  await tap('.vset .vlang [data-vis="lang|pt"]'); await until('!!ph.querySelector(".vset")', 2000);
  const c1 = await R('[P.profile.lang,langNow().why,ph.getAttribute("lang"),(ph.querySelector(".vset .ts-sheet__head b")||{}).textContent,withLang("pt",function(){return TXT("settings_title")})]');
  ok('[click] Settings › Português (a real tap): P.profile.lang pt, "picked", the phone\'s lang pt-PT, the panel\'s title in Portuguese', c1[0] === 'pt' && c1[1] === 'picked' && c1[2] === 'pt-PT' && c1[3] === c1[4] && c1[3] !== 'Card settings', c1);
  await tap('.vset [data-gset="speed|1.5"]');
  const sp = await R('[].map.call(ph.querySelectorAll(".vset .vspeed button"),function(b){return b.textContent}).join(" ")');
  ok('[click] the speeds in Settings are written Portuguese\'s way (1,5×)', /1,5×/.test(sp) && !/1\.5×/.test(sp), sp);
  await R('setOverlay("settings",false);renderPhone(true);""'); await W(200);
  const cw = await R('var t=ph.querySelector(".hero");[t&&t.textContent,withLang("pt",function(){return L(D.poi.hero.title)})]');
  ok('[click] the card\'s words in Portuguese (the hero\'s title)', cw[0] && cw[0].indexOf(cw[1]) >= 0 && /Paço/.test(cw[1]), cw);
  await tap('.gstart'); await until('G.on', 6000); await W(900); await R('ui.dockH="full";renderGuide();""'); await W(300);
  const st = await R('var s=D.tour.guideSteps[G.i];[(ph.querySelector(".gd-speed")||{}).textContent,ph.textContent.replace(/\\s+/g," "),withLang("pt",function(){return stepText(s)}).slice(0,40)]');
  ok('[click] a tour step (started by a real tap): the speed chip 1,5×, its caption in Portuguese', st[0] === '1,5×' && st[1] && st[1].indexOf(st[2].slice(0, 20)) >= 0, [st[0], st[2]]);
  await R('stopTour();goScreen("main",{stop:"half"});D.guidance.on=true;renderAll(false);gdDemoItem("gbhint");""'); await until('!!ph.querySelector(".gdbub,.gbubble,.gd-bub")', 3000); await W(300);
  const tip = await R('var e=ph.querySelector(".gdbub,.gbubble,.gd-bub");[e&&e.textContent.replace(/\\s+/g," ").trim(),langNow().lang]');
  ok('[click] a tip in Portuguese', tip[0] && /Toca|toca|Toque|toque/.test(tip[0]), tip);   // PT-PT: Toca (tu)
  await R('D.guidance.on=false;' + 'goScreen("main",{stop:"full"});renderAll(false);startTour();firstAnswer("tourEnd.answer",D.tour.guideSteps[D.tour.guideSteps.length-1]);""'); await until('!!ph.querySelector(".tepanel")', 4000); await W(400);
  const te = await R('var e=ph.querySelector(".tepanel");[e&&e.textContent.replace(/\\s+/g," ").slice(0,300),withLang("pt",function(){return TXT("te_ask_ph")}).split("{")[0].trim().slice(0,12)]');
  ok('[click] the tour\'s end in Portuguese', te[0] && /Pergunte|Visita|Começar/.test(te[0]), te);
  const loc = await R('[langLocale(),agContext("card").language,camContext().language,aiLanguage()]');
  ok('[click] the recognition\'s and the AI\'s locale (the probe): pt-PT, the agent\'s and the view\'s context, the AI\'s language European Portuguese', loc[0] === 'pt-PT' && loc[1] === 'pt-PT' && loc[2] === 'pt-PT' && /European Portuguese/.test(loc[3]), loc);

  // ---------- [forget] ----------
  await R('if(G.on)stopTour();closeOverlays();firstAnswer("teClose.answer");ui.tab="card";ui.op={s0:true,s0card:true};renderEditor();""');
  await tap('[data-forget]'); await W(300);
  const fg = await R('[P.profile.lang,langNow().lang,langNow().why,ph.getAttribute("lang")]');
  ok('[forget] Forget (a real click): the default pick Phone, the opening language back (English, the phone\'s), the phone\'s lang en-GB', fg[0] === 'phone' && fg[1] === 'en' && fg[2] === 'phone' && fg[3] === 'en-GB', fg);

  // ---------- [phone] ----------
  await R(BASE + 'goScreen("main",{stop:"half",reset:true});renderAll(false);""');
  await tap('#ptool [data-pt="phoneLang"]'); await tap('#ptool [data-pt="phoneLang"]');
  const ph1 = await R('[LAB.phone.lang,langNow().lang,langNow().why,(ph.querySelector(".hero")||{}).textContent,(document.querySelector("#ptool [data-pt=phoneLang]")||{}).textContent]');
  ok('[phone] the preview bar\'s phone at pt-BR (real taps), Opens in = The phone\'s: a first open in Portuguese, "phone, another region"', ph1[0] === 'pt-BR' && ph1[1] === 'pt' && ph1[2] === 'phone, another region' && /Paço/.test(ph1[3]) && /pt-BR/.test(ph1[4]), ph1);
  await R('ui.tab="words";ui.op={w1:true};renderEditor();""');
  await tap('[data-set="@D.wall.langs.near"][data-v="fallback"]');
  const ph2 = await R('[D.wall.langs.near,langNow().lang,langNow().why,/Ribeira Palace/.test((ph.querySelector(".hero")||{}).textContent)]');
  ok('[phone] Same language, another region = The fallback (a real click): English', ph2[0] === 'fallback' && ph2[1] === 'en' && ph2[2] === 'fallback' && ph2[3], ph2);
  await tap('#undo'); const ph3 = await R('[D.wall.langs.near,langNow().lang]');
  ok('[phone] Undo: Use it again, Portuguese', ph3[0] === 'use' && ph3[1] === 'pt', ph3);
  const ref = await R('!!ed.querySelector(\'.row.ref [data-gonode^="1.1"]\')');
  await R('ui.tab="app";ui.op={"ap:prof":true,"ap:defaults":true};renderEditor();""'); await W(200);
  await tap('[data-set="@D.wall.langs.opensIn"][data-v="fallback"]'); await R('ui.tab="words";ui.op={w1:true};renderEditor();""'); await W(200);
  const ph4 = await R('[D.wall.langs.opensIn,langNow().lang,!ed.querySelector(\'[data-set="@D.wall.langs.near"]\')]');
  await tap('#undo'); const ph5 = await R('[D.wall.langs.opensIn,langNow().lang]');
  ok('[phone] Languages & Terms shows Opens in as a reference to 1.1 (its one home)', ref);
  ok('[phone] Opens in = The fallback: English (and the region row hides); Undo: the phone\'s, Portuguese', ph4[0] === 'fallback' && ph4[1] === 'en' && ph4[2] && ph5[0] === 'phone' && ph5[1] === 'pt', [ph4, ph5]);

  // ---------- [locale] ----------
  await R('LAB.phone.lang="pt-PT";setProfile("lang","pt");renderAll(true);""');
  // 8.1 draws one foldout per language (call 75 d): its locale and its Ready for visitors inside it
  await R('ui.op["lang:en"]=true;ui.op["lang:pt"]=true;renderEditor();""'); await W(200);
  await p.locator('[data-sel="@D.wall.langs.list.1.locale"]').first().selectOption('pt-BR'); await W(300);
  const lc = await R('[D.wall.langs.list[1].locale,ph.getAttribute("lang"),langLocale(),agContext("card").language]');
  await tap('#undo'); const lc2 = await R('[D.wall.langs.list[1].locale,ph.getAttribute("lang")]');
  ok('[locale] Portuguese\'s locale pt-BR (a real pick): the phone\'s lang, the recognition\'s and the AI\'s locale; Undo: pt-PT', lc.every(x => x === 'pt-BR') && lc2[0] === 'pt-PT' && lc2[1] === 'pt-PT', [lc, lc2]);
  const rd = await R('[].map.call(ed.querySelectorAll(".row"),function(r){var l=r.querySelector("label");return l&&/^Ready for visitors$/.test(l.textContent)?l.textContent+": "+r.textContent.replace(/\\s+/g," ").slice(0,60):null}).filter(Boolean)');
  ok('[locale] Ready for visitors: English and Portuguese Ready (every word, a voice at 100 %, their packs)', rd.length === 2 && rd.every(x => /visitorsReady/.test(x.replace(/\s/g, '')) && !/Not ready/.test(x)), rd);

  // ---------- [nopack] ----------
  const pick = await R('[].map.call(document.querySelectorAll("#langpick option"),function(o){return o.value})');
  ok('[nopack] the Add list: no right-to-left language (Arabic, Hebrew), French offered', pick.indexOf('ar') < 0 && pick.indexOf('he') < 0 && pick.indexOf('fr') >= 0, pick.length);
  await p.locator('#langpick').selectOption('fr'); await tap('[data-langadd]');
  await tap('[data-fo="lang:fr"] > summary');   // its own foldout (8.1, call 75 d)
  const fr = await R('var l=D.wall.langs.list.filter(function(x){return x.code==="fr"})[0],r=[].filter.call(ed.querySelectorAll(\'[data-fo="lang:fr"] .row\'),function(r){var b=r.querySelector("label");return b&&/^Ready for visitors$/.test(b.textContent)})[0];[l&&l.locale,r&&r.textContent.replace(/\\s+/g," ")]');
  ok('[nopack] French added (a real pick and click): fr-FR, Ready for visitors Not ready, no grammar pack', fr[0] === 'fr-FR' && /Not ready/.test(fr[1]) && /grammar pack: none/.test(fr[1]), fr);
  await R('setOverlay("settings",true);renderPhone(true);""'); await tap('.vset .vlang [data-vis="lang|fr"]');
  const fx = await R('[langNow().lang,nameIn("On y voit {point} au loin.","{point}","The Torreão"),nameIn("Look at {point} there.","{point}","The Torreão","en"),fmtList(["A","B","C"]),spd(1.5),ph.getAttribute("lang")]');
  ok('[nopack] in French: a name mid-sentence as written (never English\'s "the"), English keeps its rule, a list with "et", 1,5, the phone fr-FR', fx[0] === 'fr' && /voit The Torreão/.test(fx[1]) && /at the Torreão/.test(fx[2]) && fx[3] === 'A, B et C' && fx[4] === '1,5' && fx[5] === 'fr-FR', fx);
  const at = await R('closeOverlays();var f=["Lost","1 November 1755"],W=function(k){return wordIn(D.words.tx[k],"en")},id=function(x){return x};[atOneFact(f,"fr",id,W),atOneFact(f,"en",id,W),atPicPhrase("a painting of the palace","fr"),atPicPhrase("a painting of the palace","en")]');
  ok('[nopack] the automatic tour in French (no pack): a fact read plainly ("Lost: …"), a caption as written; English reads them its way', at[0] === 'Lost: 1 November 1755' && at[1] !== at[0] && at[2] === 'a painting of the palace' && at[3] !== at[2], at);

  // ---------- [sweep] ----------
  await R(BASE + 'D.wall.langs.list=D.wall.langs.list.filter(function(x){return x.code!=="fr"});setProfile("lang","pt");pointOpen("painting");goScreen("main",{stop:"half",reset:true});renderAll(false);""');
  const EN = 'the and of with your you tap open close settings guide tour story stories more read play listen visit about next previous back start stop ask explore here what who where when how this that show hide full script media search done save answer level guess caught times nope heard try again now later skip continue resume welcome hello settings card contents gallery picture photo video audio facts quick timeline status intact altered damaged ruin lost fun fact before after on off yes no step steps map share menu wall camera view nearby points point things to do sound music captions speed voice phone look mode text motion reduced light dark follow system language who\'s exploring family explorer expert time classic deep'.split(' ');
  const SWEEP = `(function(){var EN=${JSON.stringify(EN)},bad=[];var w=document.createTreeWalker(ph,NodeFilter.SHOW_TEXT);var n;while((n=w.nextNode())){var e=n.parentElement;if(!e||e.closest("#ptool,.lab,[data-lab],.testtile,.demoblk,.st-test"))continue;var r=e.getBoundingClientRect();if(!r.width||!r.height||getComputedStyle(e).visibility==="hidden")continue;
    var ws=(n.textContent.toLowerCase().match(/[a-zà-ú']+/g)||[]).filter(function(x){return x.length>1});if(ws.length&&ws.every(function(x){return EN.indexOf(x)>=0}))bad.push(n.textContent.trim().slice(0,40))}return bad})()`;
  const seen = {}, put = (where, list) => { list.forEach(t => { (seen[t] = seen[t] || []).push(where) }) };
  for (const [where, prep] of [['the card at Half', 'goScreen("main",{stop:"half"});renderAll(false)'], ['the card at Full', 'goScreen("main",{stop:"full"});renderAll(false);scr.scrollTop=600'], ['the card at Peek', 'goScreen("main",{stop:"peek"});renderAll(false)'],
    ['the story page', 'goScreen("story");renderAll(false)'], ['Contents', 'goScreen("main",{stop:"full"});setOverlay("contents",true);renderPhone(false)'], ['Settings', 'closeOverlays();setOverlay("settings",true);renderPhone(true)'],
    ['Explore', 'closeOverlays();goScreen("explore");renderAll(false)'], ['a tour step', 'closeOverlays();goScreen("main",{stop:"full"});renderAll(false);startTour()'], ['a tip', 'stopTour();goScreen("main",{stop:"half"});D.guidance.on=true;renderAll(false);gdDemoItem("gbhint")'],
    ['the tour\'s end', 'D.guidance.on=false;goScreen("main",{stop:"full"});renderAll(false);startTour();firstAnswer("tourEnd.answer",D.tour.guideSteps[D.tour.guideSteps.length-1])']]) {
    await R(prep + ';""'); await W(where === 'a tour step' || where === 'the tour\'s end' ? 1500 : 500); put(where, await R(SWEEP));
  }
  const left = Object.keys(seen).map(t => t + ' (' + seen[t].join(', ') + ')');
  ok('[sweep] the Portuguese sweep (the card at each stop, the story page, Contents, Settings, Explore, a tour step, a tip, the tour\'s end): no text left all in English', left.length === 0, left);

  ok('no page error', errs.length === 0, errs.slice(0, 5));
  console.log('time ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? fails + ' FAILED' : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
