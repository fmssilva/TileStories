// test9x (Playwright + the installed Edge): node test9x.js -> PASS/FAIL per check. Guidance round 19: one mascot, one voice
// (guide/mascot-profile.js, guide/voice-script.js, guide/hero-start.js, guide/voice.js's default set, editor/guide-tab.js's 1 · The mascot,
// guidance/present.js's beat card at the hero, the tail on the head and Guess the year's time, card/locate.js's room for its label).
// [settings] 1 · The mascot's foldouts in order (Who, Look, Voice, Speech on screen, Manner, Moments), each row's ▸ demo by a real click.
// [name] a new name (typed in Who › Name, real keys) shows everywhere the visitor reads it, EN and PT (the panel, its ask field, a game's
//   card, the ✦'s name, the first introduction, Ask about the view's pill), and nowhere in the Editor does "Azu" remain (the Guide tab's
//   text and its help, every foldout open).
// [voice] the default set is Ryan · Duarte by its id, not by its count; every line of the script for the Ribeira Palace has a recording,
//   the Coverage list empty but for the live lines; the first introduction and the quiz promise are said by the recorded source
//   (voiceNow().src; the audio stubbed: play() resolves, "ended" follows).
// [audit] no module but the voice service (services/voice.js) touches the device voice or picks a voice (speechSynthesis, getVoices, a voice's name or id).
// [intro] the new words, warm (no "Now", no "tap Ask"), EN and PT, about 8 s (its recording), naming a control on the screen at that moment.
// [promise] the quiz promise's card covers neither the hero's title nor its line (the card's top below the line's bottom), EN and PT.
// [tap here] the wall's Tap here.: its tail's tip meets the mascot's head (within 4 px, the test's own measure of the figure as it shows: its
//   opaque pixels inside the phone), the mascot
//   pointing at the marker; the bubble beside the head when a side of it is free, above it only when neither is (round 19.7's rule): at
//   the wall's own pan (the Torreão case: P8.1's edge lean gives it a side, the bubble inward from the right edge) and panned to a free side. [card] the Ribeira Palace opened by a real tap on its marker at 390 px: the mascot in sight beside Start the
//   guide, left of it, nothing over anything (the hero's words, the mascot, Start, Find it on the wall, the pin), each text whole, each
//   target 44 px; Start's glow once the card has settled, gone after a real tap. [guess] Guess the year waits 14 s, 18 s the first time in a
//   visit; its two Editor rows. [reduced motion] the glow without its pulse; Tap here. at the same places with no hop.
// MUTATE=1: the set picked by its count, the old introduction, no room for the hero's words under a beat card, no mascot at the hero, the
//   bubble's tail off the head, Guess the year at 8 s: the checks named [voice], [intro], [promise], [card], [tap here] and [guess] turn red.
const { chromium, labUrl, tipPlaced } = require('./pw');
const { bar } = require('./bar');
const fs = require('fs'), path = require('path');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 150000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src); const W = ms => p.waitForTimeout(ms);
  const until = async (src, ms) => { const t0 = Date.now(); while (Date.now() - t0 < ms) { if (await R(src)) return true; await W(60); } return false; };
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 700) : '')); };
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  await until('voiceSets().length>0', 8000);
  const MUT = 'var _gv=guideVoiceFor;guideVoiceFor=function(c){return _gv(Object.assign({},c,{voice:Object.assign({},c.voice,{set:""})}))};' +
    'D.words.tx.guide_intro={en:"Hi! I\'m {name}, and I\'ll be your guide. Ask me anything, at any time: just tap Ask. Now, let\'s meet {0}!",pt:"Olá! Sou o {name} e vou ser o seu guia. Basta tocar em Perguntar. Agora, vamos conhecer {0}!"};' +
    'freeHeight=function(){var box=scr.getBoundingClientRect(),lo=box.bottom;[".gcap",".gbar",".gdock",".gbubble",".gbtn-wrap.intour",".gtmore"].forEach(function(s){var e=ph.querySelector(s);if(e){var r=e.getBoundingClientRect();if(r.height)lo=Math.min(lo,r.top)}});return{top:box.top,bottom:lo}};heroWords=function(){return null};hsOn=function(){return false};GD_TIP=-40;gdGuessWait=function(){return 8};""';
  if (process.env.MUTATE) { await R(MUT); console.log('MUTATION: the set by its count, the old introduction, no room under a beat card, no mascot at the hero, the tail off the head, the guess at 8 s'); }
  /* the audio stubbed: a recorded line "plays" at once and ends 300 ms later (no sound, no file read) */
  await R('HTMLMediaElement.prototype.play=function(){var a=this;clearTimeout(a._stubT);a._stubT=setTimeout(function(){try{a.dispatchEvent(new Event("ended"))}catch(e){}},window.__stubMs||300);return Promise.resolve()};""');
  const base = (o) => `ui.device="phone_p";DEVICES.phone_p.h=844;if(G.on)stopTour();gdBeatClose();if(G.gd.sc12)gd12Done([true,"",""]);gdStop("test");D.card.hints.on=false;LAB.previewBar=false;P.profile.lang="${o && o.lang || 'en'}";P.guide.mute=true;P.introSeen=true;P.profile.motion="${(o && o.reduce)?"reduced":"phone"}";P.profile.mode="phone";D.app.theme.mode="light";LAB.rowDemo=false;LAB.gdSR=false;P.guide.speed=null;P.profile.audience="expert";D.guide.voice.set=VOICE_DEFAULT;D.guide.panel="dock";D.guide.look="ink";D.guide.dockStart="mini";D.guide.mascot=true;D.guide.gbtn="both";D.guidance.on=false;`;
  const box = async sel => p.locator('#ph ' + sel).first().boundingBox({ timeout: 2500 }).catch(() => null);
  const tapEl = async sel => { const r = await box(sel); if (!r) return false; await p.mouse.click(r.x + r.width / 2, r.y + r.height / 2); return true; };

  // ---------- [settings] 1 · The mascot: the foldouts in order, each row's ▸ ----------
  await R('ui.tab="guide";ui.level=2;ui.op={};ui.op.s7mascot=true;renderEditor();""');
  const fos = await R('[].map.call(ed.querySelectorAll(\'[data-fo="s7mascot"] > .inner > details[data-fo]\'),function(d){return d.dataset.fo+"|"+d.querySelector("summary").textContent.split(" · ")[0]})');
  ok('[settings] 7.1 The mascot holds its global settings, one foldout each, in this order: Who, Look, Voice and guide, Speech on screen, Captions (call 4, merge P3.5a), Manner, Gestures (P8.0), Asking the visitor (P8.3, call 99 b: the insistence ladder), The mascot\'s moments',
    JSON.stringify(fos) === JSON.stringify(['s7who|Who', 'gt:look|Look', 'gt:voice|Voice and guide', 'gt:speech|Speech on screen', 's7cap|Captions', 'gt:manner|Manner', 'gt:gestures|Gestures', 'gt:ladder|Asking the visitor', "gt:moments|The mascot's moments"]), fos);
  // merge P6.3 (call 75 d, edit in place): each Visitor may change it beside what it offers (the voice, the speed, the music)
  const want = { s7who: ['Name', 'First introduction', 'Where the name shows'], 'gt:voice': ['The voice', 'Visitor may change it', 'Offered to visitors', 'Coverage', 'Speaking now', 'Speeds', 'Speed', 'Visitor may change it', 'A line with no recording', 'The cameo voice', 'Voice in this browser', 'Spoken answer', 'Voice of the answers', 'Music bed', 'Visitor may change it', 'Music volume', 'Under the voice', 'Track', 'Playing now'],
    'gt:speech': ['Highlight what is read', 'Highlight style', 'Trail', 'Glide', 'Words during a tour', 'Its height', "A tip's bubble", 'The panels in dark mode', 'Try'], 'gt:manner': ['Size', 'Liveliness', 'Mouth', 'How it moves', 'Moods', 'Where the mascot waits while the words scroll', 'Tap on the mascot', 'Try'], 'gt:moments': ['Introduction', 'Walks to the wall', 'Try'] };
  const rows = await R(`var W=${JSON.stringify(want)},o={};Object.keys(W).forEach(function(id){var f=ed.querySelector('[data-fo="'+id+'"] > .inner');o[id]=f?[].map.call(f.querySelectorAll(":scope > .row > label"),function(l){return l.firstChild?l.firstChild.textContent:""}):null});o`);
  ok('[settings] ...each foldout holds its rows (the voice and the highlight borrowed from Narration, Ask and Captions)', Object.keys(want).every(k => JSON.stringify(rows[k]) === JSON.stringify(want[k])), rows);
  const links = await R('[!ed.querySelector(\'[data-fo="s7voice"]\'),!!rowEl(ed,"s7ask","The answers\' voice"),!!rowEl(ed,"s7cap","Highlight"),!rowEl(ed,"gt:voice","Sources"),!rowEl(ed,"s7cap","Highlight style")]');
  ok('[settings] ...where the rows were: one link row each (Ask\'s answers, Captions), the rows themselves gone from there; the Music foldout taken apart into Voice and guide', links.every(Boolean), links);
  /* every row of the section: its ▸ (the label's, or the row's own) shows its demo on the phone */
  await R('ui.level=9;ui.op={};renderEditor();""');
  const demos = await R('[].map.call(ed.querySelectorAll(\'[data-fo="s7mascot"] .row\'),function(r,i){var l=r.querySelector("label"),k=rowKey(r),pl=r.querySelector("[data-mpdemo],[data-vsdemo],.atplay");return{i:i,label:l?l.textContent:"",key:k,rd:!!(l&&l.classList.contains("rd")),play:!!pl}})');
  const noPlay = demos.filter(d => !d.rd && !d.play && !/^(Try|Import…|Generate from a picture|Play a clip|3D model|Highlight|The panels in dark mode)$/.test(d.label));
  ok('[settings] ...every row has its ▸ demo (a pressable label, or a ▸ of its own) and its ? help', noPlay.length === 0 && await R('[].every.call(ed.querySelectorAll(\'[data-fo="s7mascot"] .row\'),function(r){return!!r.querySelector(".help")||/Try|Import|Generate|Play a clip|3D model/.test(r.textContent)})'), { noPlay, n: demos.length });
  const pressed = [];
  for (const d of demos.filter(x => x.rd || x.play).slice(0, 40)) {
    await R('document.body.dataset.rowdemo="";if(G.on)stopTour();""');
    const sel = `[data-fo="s7mascot"] .row >> nth=${d.i}`;
    const row = p.locator('#ed [data-fo="s7mascot"] .row').nth(d.i);
    await row.scrollIntoViewIfNeeded().catch(() => {});
    if (d.rd) await row.locator('label').first().click({ timeout: 2000 }).catch(() => {}); else await row.locator('[data-mpdemo],[data-vsdemo],.atplay').first().click({ timeout: 2000 }).catch(() => {});
    const got = await until('!!document.body.dataset.rowdemo', 3500);
    pressed.push([d.label, got ? await R('document.body.dataset.rowdemo.split("|").slice(0,2).join("|")') : 'none']);
  }
  ok('[settings] ...each ▸ pressed by a real click shows its demo on the phone (the part ringed)', pressed.length >= 15 && pressed.every(x => /\|found$/.test(x[1])), pressed.filter(x => !/\|found$/.test(x[1])).concat([pressed.length]));
  await R('if(G.on)stopTour();""');
  tsec('settings');

  // ---------- [name] a new name everywhere the visitor reads it, EN and PT; "Azu" nowhere in the Editor ----------
  await R('ui.tab="guide";ui.level=2;ui.op={s7mascot:true,s7who:true};renderEditor();""');
  /* a word is one box in the scope bar's language (P3.5b4): the bar on each language by a real click, the name typed in its box */
  for (const l of ['en', 'pt']) { await bar(p, 'lang', l); await R('ui.tab="guide";ui.level=2;ui.op={s7mascot:true,s7who:true};renderEditor();""'); const i = p.locator(`#ed [data-tx="mascot_called|${l}"]`).first(); await i.scrollIntoViewIfNeeded(); await i.click({ clickCount: 3 }); await p.keyboard.type('Lumi'); await i.dispatchEvent('change'); }
  await bar(p, 'lang', 'en');
  const nm = {};
  for (const l of ['en', 'pt']) {
    await R(base({ lang: l }) + 'D.guide.look="paper";ui.view="main";ui.stop="full";renderPhone(false);startTour();""'); await W(400);
    const mini = await R('(ph.querySelector(".gd-stop")||{}).textContent||""');
    await R('ui.dockH="peek";renderGuide();""'); await W(200);
    const open = await R('[(ph.querySelector(".gd-who b")||{}).textContent||"",(ph.querySelector("#gq")||{}).placeholder||""]');
    await R('stopTour();D.guide.look="player";ui.view="main";renderPhone(false);startTour();ui.dockH="peek";renderGuide();""'); await W(200);
    const eye = await R('(ph.querySelector(".gd-eye")||{}).textContent||""');
    await R(base({ lang: l }) + 'D.guidance.on=true;gd12Keep();gd12Only(["quizpromise","quizfinale"]);P.introSeen=false;ui.view="main";ui.stop="full";renderPhone(false);startTour();""');
    await until('gd12Kind("promise")', 30000);
    const beat = await R('(ph.querySelector(".gdbeat .bt-eye")||{}).textContent||""');
    await R(base({ lang: l }) + 'gd12Keep();setWall("ribeira");ui.view="main";ui.stop="closed";renderPhone(false);""'); await W(200);
    const fab = await R('[(ph.querySelector(".azfab")||{getAttribute:function(){return""}}).getAttribute("aria-label"),TXT("cam_ask"),introLine(langNow().lang,"x","intro_ask_arrow"),TXT("te_len_view")]');
    nm[l] = { mini, open, eye, beat, fab };
  }
  const isL = s => /\bLumi\b/.test(s) && !/\bAzu\b/.test(s);
  ok('[name] a new name, typed in Who › Name (real keys): the panel (Mini, Open), its ask field, the player\'s eyebrow, a game\'s card, the ✦\'s name, Ask about the view\'s pill, the first introduction, What next?\'s offer, EN and PT',
    ['en', 'pt'].every(l => { const x = nm[l]; return isL(x.mini) && isL(x.open[0]) && isL(x.open[1]) && /^LUMI · /.test(x.eye) && /^LUMI · /.test(x.beat) && x.fab.every(isL); }) && /Ask Lumi anything/.test(nm.en.open[1]) && /Pergunte ao Lumi/.test(nm.pt.open[1]), nm);
  const azu = await R('ui.tab="guide";ui.level=9;ui.op={};LAB.ownAll=true;renderEditor();var out=[],w=document.createTreeWalker(ed,NodeFilter.SHOW_TEXT);while(w.nextNode())if(/\\bAzu\\b/.test(w.currentNode.nodeValue))out.push(w.currentNode.nodeValue.trim().slice(0,90));' +
    'ed.querySelectorAll("*").forEach(function(e){["title","data-help","aria-label","placeholder","alt"].forEach(function(a){var v=e.getAttribute(a);if(v&&/\\bAzu\\b/.test(v))out.push(a+": "+v.slice(0,90))})});LAB.ownAll=false;out');
  const sz = await R('ed.textContent.length');
  ok('[name] ...and nowhere in the Editor does "Azu" remain: the Guide tab\'s text, help, labels and placeholders, every foldout open (the name is Lumi now)', azu.length === 0 && sz > 50000, { azu: azu.slice(0, 8), sz });
  await R('D.words.tx.mascot_called={en:"Azu",pt:"Azu"};ui.level=2;renderEditor();""');
  tsec('name');

  // ---------- [voice] the default set by its id; the coverage; the recorded source ----------
  const v1 = await R('var s=voiceSets(),fake={id:"zz-more",provider:"azure",label:"Azure Neural · en-GB-Zed / pt-PT-Zed",voices:{en:"en-GB-ZedNeural",pt:"pt-PT-ZedNeural"},files:{},url:""};for(var i=0;i<9000;i++)fake.files["f"+i]={src:"x.mp3",text:"x"+i,lang:"en",words:[]};window.VOICESETS.push(fake);' +
    'var a=[D.guide.voice.set,VOICE_DEFAULT,currentSet().id,voiceSetName(currentSet())];D.guide.voice.set="";a.push(currentSet().id);D.guide.voice.set=VOICE_DEFAULT;window.VOICESETS=window.VOICESETS.filter(function(x){return x!==fake});a');
  ok('[voice] the default is Ryan · Duarte (Azure) by its id: a set with more lines does not take its place (Best available would)', v1[0] === 'azure-ryan-duarte' && v1[1] === 'azure-ryan-duarte' && v1[2] === 'azure-ryan-duarte' && v1[3] === 'Ryan · Duarte (Azure)' && v1[4] === 'zz-more', v1);
  const cov = await R('var c=voiceCoverage(""),rib=voiceLines().filter(function(x){return x.how!=="live"&&/Ribeira/.test(x.where)});[c.all,c.have,c.miss.map(function(x){return x.where+" · "+x.lang+" · "+x.text.slice(0,50)}).slice(0,6),rib.length,rib.filter(function(x){return!vsCovered(x,currentSet())}).length,c.composed.length]');
  ok(`[voice] every line of the script for the Ribeira Palace has its recording (${cov[3]} lines), and the Coverage list is empty but for the live lines (${cov[1]} of ${cov[0]} lines recorded, ${cov[5]} live)`, cov[3] > 100 && cov[4] === 0 && cov[0] > 400 && cov[1] === cov[0] && cov[2].length === 0 && cov[5] >= 2, cov);
  await R('ui.tab="guide";ui.level=9;ui.op={};renderEditor();""');
  const covRow = await R('var r=ed.querySelector(\'[data-fo="gt:voice"] .vscov\'),l=ed.querySelector(\'[data-fo="gt:voice"] .vslive\');[r&&r.textContent,l&&l.textContent,!!ed.querySelector(\'[data-fo="gt:voice"] .vsmiss\')]');
  ok('[voice] ...the Editor says it: "N of N lines recorded in Ryan · Duarte (Azure)", the live lines named, no list of lines for the device voice', /^(\d+) of \1 lines recorded in Ryan · Duarte \(Azure\)/.test(covRow[0] || '') && /Answers to the visitor/.test(covRow[1] || '') && !covRow[2], covRow);
  await R(base() + 'P.introSeen=false;ui.view="main";ui.stop="full";renderPhone(false);startTour();""');
  const in1 = await until('G.on&&D.tour.guideSteps[G.i]&&D.tour.guideSteps[G.i].act==="intro"&&voiceNow()&&voiceNow().src', 4000) && await R('[voiceNow().src,voiceNow().by,voiceNow().text]');
  await R(base() + 'D.guidance.on=true;gd12Keep();gd12Only(["quizpromise","quizfinale"]);P.introSeen=false;ui.view="main";ui.stop="full";renderPhone(false);startTour();""');
  const pr0 = await until('gd12Kind("promise")&&voiceNow()&&voiceNow().text===TXT("tour_promise")', 30000) && await R('[voiceNow().src,voiceNow().by,voiceNow().text]');
  ok('[voice] the first introduction and the quiz promise are said by the recorded source, Ryan · Duarte (voiceNow().src)', in1 && in1[0] === 'recorded' && in1[1] === 'Ryan · Duarte (Azure)' && pr0 && pr0[0] === 'recorded', { in1, pr0 });
  tsec('voice');

  // ---------- [audit] the voice in one place ----------
  const srcDir = path.join(__dirname, '..', 'src'), hits = [];
  for (const a of fs.readdirSync(srcDir)) for (const f of fs.readdirSync(path.join(srcDir, a)).filter(x => /\.js$/.test(x))) {
    const name = a + '/' + f; if (name === 'services/voice.js' || name === 'editor/guide-voice.js') continue;
    const s = fs.readFileSync(path.join(srcDir, a, f), 'utf8').replace(/\/\*[\s\S]*?\*\//g, '');
    const re = /(^|[^.\w$])speechSynthesis\b|getVoices|SpeechSynthesisUtterance|[A-Za-z]+Neural["']|elevenPT|elevenEN|\bvoicesFor\(|\bvoiceFor\(/g; let m;
    while ((m = re.exec(s))) hits.push(name + ': ' + s.slice(Math.max(0, m.index - 30), m.index + 40).replace(/\s+/g, ' '));
  }
  ok('[audit] no module but the voice service (services/voice.js, and its Editor rows listing the device voices) touches the device voice or picks a voice (speechSynthesis, getVoices, an utterance, a voice\'s name or id): every line goes through say()', hits.length === 0, hits.slice(0, 8));
  const live = await R('(function(){var k=langNow().lang,o=[];["en","pt"].forEach(function(l){P.profile.lang=l;o.push(voicePlan("answer").order.filter(function(s){return s.src==="live"})[0].voice)});P.profile.lang=k;return o})()');
  ok('[audit] ...the live voice speaks in the chosen voice (Azure: Ryan and Duarte, no longer Sonia and Raquel)', live[0] === 'en-GB-RyanNeural' && live[1] === 'pt-PT-DuarteNeural', live);

  // ---------- [intro] the new words, warm, naming a control on the screen ----------
  const iw = await R('var o=D.words.tx.guide_intro,set=currentSet(),dur=function(l){var t=introLine(l,"x","intro_ask_arrow"),f=set&&set.files[fnvKey(l+"|"+t)];return f&&f.words&&f.words.length?f.words[f.words.length-1][1]:null};[wordFor(o,"en"),wordFor(o,"pt"),dur("en"),dur("pt")]');
  const warm = t => !/\bNow\b|\bAgora\b|tap Ask|tocar em Perguntar|toque em Perguntar/.test(t) && /\{name\}/.test(t) && /\{ask\}/.test(t) && (t.match(/[.!?]/g) || []).length >= 2 && t.split(/\s+/).length <= 22;
  ok('[intro] the first introduction: warm, in the mascot\'s name, two short sentences, never "Now" nor "tap Ask", EN and PT; about 8 s aloud (its recording)', warm(iw[0]) && warm(iw[1]) && iw[2] > 4 && iw[2] <= 9.5 && iw[3] > 4 && iw[3] <= 9.5, iw);
  const ctl = [];await R('window.__stubMs=6000;""');
  for (const [nmc, set, wantK, sel] of [['ink, Mini', 'D.guide.look="ink";D.guide.dockStart="mini";', 'intro_ask_arrow', '.gdock .gd-openb'], ['player, Mini', 'D.guide.look="player";D.guide.dockStart="mini";', 'intro_ask_face', '.gdock .gd-avb'], ['ink, Compact', 'D.guide.look="ink";D.guide.dockStart="compact";', 'intro_ask_star', '.gbtn.tour']]) {
    await R(base() + set + 'P.introSeen=false;ui.view="main";ui.stop="full";renderPhone(false);startTour();""');
    await until('G.on&&D.tour.guideSteps[G.i]&&D.tour.guideSteps[G.i].act==="intro"', 3000); await W(500);
    ctl.push([nmc, await R(`var t=stepText(D.tour.guideSteps[G.i]),e=ph.querySelector('${sel}'),r=e&&e.getBoundingClientRect(),P=ph.getBoundingClientRect();[t.indexOf(TXT("${wantK}"))>=0,!!r&&r.width>20&&r.top>=P.top&&r.bottom<=P.bottom+1&&getComputedStyle(e).visibility!=="hidden",t.slice(-48)]`)]);
  }
  ok('[intro] ...it names the control the visitor sees at that moment: the panel\'s arrow at Mini, the mascot\'s face (Player sheet), the ✦ at Compact', ctl.every(c => c[1][0] && c[1][1]), ctl);
  await R('D.guide.dockStart="mini";D.guide.look="ink";window.__stubMs=300;""');
  tsec('intro');

  // ---------- [promise] the card never covers the hero's title or line ----------
  const prm = {};await R('window.__stubMs=6000;""');
  for (const l of ['en', 'pt']) {
    await R(base({ lang: l }) + 'D.guidance.on=true;gd12Keep();gd12Only(["quizpromise","quizfinale"]);P.introSeen=false;ui.view="main";ui.stop="full";renderPhone(false);startTour();""');
    await until('gd12Kind("promise")&&!!ph.querySelector(".gdbeat")', 30000);
    /* the card is placed and the card's scroll settles (the guide's smooth scroll): until the hero's line is clear, at most 4 s */
    await until('var b=ph.querySelector(".gdbeat"),q=ph.querySelector(".hero .w p");!!b&&!!q&&b.getBoundingClientRect().top>=q.getBoundingClientRect().bottom', 8000); await W(400);
    prm[l] = await R('var bb=ph.querySelector(".gdbeat");if(!bb){["no card"]}else{var b=bb.getBoundingClientRect(),t=ph.querySelector(".hero .w h2").getBoundingClientRect(),q=ph.querySelector(".hero .w p").getBoundingClientRect(),e=ph.querySelector(".hero .w small").getBoundingClientRect();[Math.round(b.top),Math.round(t.bottom),Math.round(q.bottom),Math.round(e.top),D.tour.guideSteps[G.i].ref,D.tour.guideSteps[G.i].act,Math.round(scr.scrollTop),Math.round((G.autoScrollTill||0)-performance.now()),Math.round(freeHeight().bottom),scr.scrollHeight-scr.clientHeight,ui.stop,ui.dockH,(ph.querySelectorAll(".gdbeat")).length]}');
  }
  await R('window.__stubMs=300;""');
  ok('[promise] the quiz promise\'s card leaves the hero\'s title and line clear: its top below the line\'s bottom (the test\'s arithmetic), EN and PT', ['en', 'pt'].every(l => prm[l][4] === 'hero' && prm[l][0] >= prm[l][2] && prm[l][0] >= prm[l][1] && prm[l][3] > 40), prm);
  tsec('promise');

  // ---------- [tap here] the tail on the head; beside the head when a side is free ----------
  /* round 19.7's rule (call 89 e): the bubble sits beside Azu's head when a side of the head has room, and above the head (the `down`
     tail, measured by the same 4 px) only when neither side has. At the wall's own pan the Ribeira Palace's marker has no place beside
     it whose bubble has a side (the phone's edge right of the head, the Torreão's marker left of it): P8.1's edge lean (mascot/placement.js)
     gives it one, Azu partly past the right edge, its bubble inward beside the head; panned to 0.5 the head has room on its right, so there
     the bubble is beside it too. A side's room is the test's own arithmetic: the bubble's own box beside the head (the tail's reach
     GD_TIP), centred on it, inside the phone's gutters (GD_GUT), over neither the marker's ring (GD_RING) nor any marker's or point's
     dot or name on the wall. */
  const tapHere = async (reduce, camX) => {
    await R(base({ reduce }) + 'D.guidance.on=true;D.guidance.items.gbhint.on=false;gdGroupById("inview").on=false;D.guidance.pace=scopeFull("D.guidance.pace",5);G.gd.demo=false;gdChip(null);setOverlay("ask",false);setOverlay("menu",false);setWall("ribeira");' + (camX != null ? `ui.camX=${camX};` : '') + 'ui.view="main";ui.stop="closed";renderPhone(false);G.gd.manual=true;gdStop("test");gdResetVisitor();G.gd.movedAt=null;G.gd.onWall=false;gdAdvance(250);""');
    await W(300); await R('var t0=gdNow();while(gdNow()-t0<40000){gdAdvance(250);if(G.gd.cur&&G.gd.cur.item.id==="tapmarker")break}""'); /* the tip's own landing (pw.js tipPlaced, merge P6.8: Azu's hop over, the tip placed from where Azu stands), then the measure */ await tipPlaced(p, 8000, 'tapmarker');
    /* the words: the words' button (an App tip carries Show less beside them, merge P3.5b7b, call 44 a; as test9ja reads them) */
    /* the test's own figure: the opaque pixels of what shows, as drawn (object-fit: contain): the live 3D canvas where Azu acts (P8.0: its
       drawing buffer is kept), else the still picture; the head its top 40 %, middle 60 % */
    /* no tip on the phone (a mutation, a tip gone before its measure): one result that fails every check, never a crash */
    return R('var az=ph.querySelector(".azfab"),bub0=ph.querySelector(".gdbub");if(!az||!bub0||!az.querySelector(".azstill,canvas.az3d")||!bub0.querySelector(".gdtail")){["no tip",99,false,false,false,false,"",-1,[false,false],"",["",""]]}else{' +
      'var cv3=az.querySelector("canvas.az3d"),i=cv3&&cv3.getClientRects().length?cv3:az.querySelector(".azstill"),r=i.getBoundingClientRect(),c=document.createElement("canvas");c.width=i.naturalWidth||i.width;c.height=i.naturalHeight||i.height;var x=c.getContext("2d");x.drawImage(i,0,0);var d=x.getImageData(0,0,c.width,c.height).data,L=1e9,T=1e9,Rr=-1,B=-1;' +
      'for(var y=0;y<c.height;y++)for(var q=0;q<c.width;q++)if(d[(y*c.width+q)*4+3]>40){L=Math.min(L,q);Rr=Math.max(Rr,q);T=Math.min(T,y);B=Math.max(B,y)}var s=Math.min(r.width/c.width,r.height/c.height),ox=r.left+(r.width-c.width*s)/2,oy=r.top+(r.height-c.height*s)/2,P0=ph.getBoundingClientRect(),F={l:Math.max(P0.left,ox+L*s),r:Math.min(P0.right,ox+(Rr+1)*s),t:oy+T*s,b:oy+(B+1)*s},w=F.r-F.l,h=F.b-F.t,H={l:F.l+w*.2,r:F.r-w*.2,t:F.t,b:F.t+h*.4};' +
      'var bub=ph.querySelector(".gdbub"),tl=bub.querySelector(".gdtail").getBoundingClientRect(),k=bub.dataset.tail,mid=(tl.top+tl.bottom)/2,cx=(tl.left+tl.right)/2,gap=k==="left"?Math.abs(tl.left-H.r):k==="right"?Math.abs(tl.right-H.l):k==="down"?Math.abs(tl.bottom-H.t):Math.abs(tl.top-F.b),along=k==="left"||k==="right"?(mid>=H.t-1&&mid<=H.b+1):(cx>=H.l-1&&cx<=H.r+1);' +
      'var m=gdMarker(),A=az.getBoundingClientRect(),P=ph.getBoundingClientRect(),qq=P.height/ph.offsetHeight,ax=(A.left+A.right)/2,mx=P.left+m.x*qq,pt=ph.querySelector(".gdpoint");' +
      /* the room on each side of the head (client px, as the figure): [left of the head, right of it] */
      'var bb=bub.getBoundingClientRect(),bw=bb.width,bh=bb.height,hy=(H.t+H.b)/2,my=P.top+m.y*qq,rg={l:mx-GD_RING*qq,r:mx+GD_RING*qq,t:my-GD_RING*qq,b:my+GD_RING*qq},mks=[].filter.call(ph.querySelectorAll("#wall .mk b,#wall .mk span,.campins .cpin b,.campins .cpin i"),gdSeen).map(function(e){var x=e.getBoundingClientRect(),o=e.closest(".mk,.cpin");return{l:x.left,r:x.right,t:x.top,b:x.bottom,n:(o||e).textContent.trim().slice(0,24)}}),' +
      /* each side: "" when free, else what takes it (the phone's edge, the marker's ring, a marker's or point's words) */
      'room=function(l){var X={l:l,r:l+bw,t:hy-bh/2,b:hy+bh/2},o=mks.filter(function(o){return gdOver(X,o)>0})[0];return X.l<P.left+GD_GUT*qq||X.r>P.right-GD_GUT*qq?"the phone edge":gdOver(X,rg)?"the marker ring":o?o.n:""},why=[room(H.l-GD_TIP*qq-bw),room(H.r+GD_TIP*qq)],free=why.map(function(w){return!w});' +
      '[k,Math.round(gap*10)/10,along,az.classList.contains("gd-point"),az.dataset.gdlean===(mx<ax?"left":"right"),!!pt&&getComputedStyle(pt).display!=="none",bub.querySelector("[data-gdbub]").textContent.trim(),az.getAnimations().length,free,m.id,why,az.dataset.azPlace||""]}');
  };
  /* the rule: beside the head; above it (the `down` tail) only when neither side is free */
  const byRule = t => t[0] === 'left' || t[0] === 'right' || t[0] === 'down' && !t[8][0] && !t[8][1];
  const placed = t => t[1] <= 4 && t[2] && t[3] && t[4] && t[5] && t[6] === 'Tap here.' && t[9] === 'painting';
  const th = await tapHere(false), thf = await tapHere(false, 0.5);
  ok(`[tap here] the wall's "Tap here." (the Ribeira Palace, the wall's own pan, the Torreão case): with the edge lean (P8.1) the bubble has a side: beside the head, inward from the phone's right edge, its tail's tip on the head (within 4 px, the test's own measure of the figure as it shows), the mascot pointing at the marker (leaning to it, its pointer shown)`,
    placed(th) && th[0] === 'right' && th[11] === 'edge-right', th);
  ok('[tap here] ...where a side is free (the wall panned to 0.5, room beside the head by the test\'s arithmetic): the bubble beside the head, its tail on it',
    (thf[8][0] || thf[8][1]) && placed(thf) && (thf[0] === 'left' || thf[0] === 'right'), thf);
  const thr = await tapHere(true), thrf = await tapHere(true, 0.5);
  ok('[reduced motion] ...under Reduce Motion: the same places at both pans (above the head where no side is free, beside it where one is), no hop (no animation on the mascot), the tail on the head',
    [[thr, th], [thrf, thf]].every(([r, t]) => r[0] === t[0] && r[1] <= 4 && r[2] && r[7] === 0 && byRule(r)), { thr, thrf });
  await R('gdStop("test");D.guidance.on=false;P.profile.motion="phone";""');
  tsec('tap here');

  // ---------- [card] the mascot beside Start, nothing over anything, the glow ----------
  const openCard = async (o) => {
    await R(base(o) + 'D.card.hints.on=true;D.guidance.on=true;G.gd.manual=false;G.hs={glow:false,tapped:false,t:0};ui.locFolded=false;ui.locShown=0;G.locRoom=false;setWall("ribeira");ui.view="main";ui.stop="closed";renderPhone(false);gdResetVisitor();""'); await W(500);
    await tapEl('[data-marker="painting"]');
    /* the card settles, the Locate label's cue opens it (the guidance's own moment), the hero's words make room: then measured */
    await until('!!ph.querySelector(".ts-locate__label:not(.ts-locate__label--fold)")&&!!ph.querySelector(".hero .gstart.hsglow")', 8000); await W(900);
    return R('var P=ph.getBoundingClientRect(),q=P.height/ph.offsetHeight,g=function(s){var e=ph.querySelector(s);if(!e||!e.getClientRects().length||getComputedStyle(e).visibility==="hidden")return null;var r=e.getBoundingClientRect();return{l:(r.left-P.left)/q,t:(r.top-P.top)/q,r:(r.right-P.left)/q,b:(r.bottom-P.top)/q,el:e}},' +
      'B={eyebrow:g(".hero .w small"),title:g(".hero .w h2"),line:g(".hero .w p"),mascot:g(".hero .hsfig"),start:g(".hero .gstart"),label:g(".ts-locate__label:not(.ts-locate__label--fold)"),pin:g(".ts-locate__pin")},inkOf=function(e){var rg=document.createRange();rg.selectNodeContents(e);var r=rg.getBoundingClientRect();return{l:(r.left-P.left)/q,t:(r.top-P.top)/q,r:(r.right-P.left)/q,b:(r.bottom-P.top)/q}};' +
      '["eyebrow","title","line"].forEach(function(k){if(B[k])B[k]=Object.assign(inkOf(B[k].el),{el:B[k].el})});var ov=[],ks=Object.keys(B);for(var i=0;i<ks.length;i++)for(var j=i+1;j<ks.length;j++){var a=B[ks[i]],b=B[ks[j]];if(!a||!b||ks[i]==="label"&&ks[j]==="pin")continue;var x=Math.min(a.r,b.r)-Math.max(a.l,b.l),y=Math.min(a.b,b.b)-Math.max(a.t,b.t);if(x>0&&y>0)ov.push(ks[i]+"/"+ks[j]+" "+Math.round(x*y))}' +
      'var whole=function(e){return!!e&&e.el.scrollWidth<=e.el.clientWidth+1&&e.l>=0&&e.r<=ph.offsetWidth&&e.b<=ph.offsetHeight},st=B.start;' +
      '[!!B.mascot,!!B.mascot&&!!st&&B.mascot.r<=st.l+2&&B.mascot.b>st.t&&B.mascot.t<st.b,ov,whole(st),!!B.label&&whole(B.label),st&&Math.round(st.b-st.t),B.pin&&Math.round(B.pin.b-B.pin.t),st&&st.el.classList.contains("hsglow"),st&&getComputedStyle(st.el).animationName,!!B.label]');
  };
  const c1 = await openCard({});
  ok('[card] the Ribeira Palace opened by a real tap on its marker (390 px): the mascot in sight at the hero, standing left of Start the guide, pointing at it', c1[0] && c1[1], c1);
  ok('[card] ...nothing over anything: the hero\'s eyebrow, title and line, the mascot, Start, Find it on the wall and its pin (0 px², the test\'s arithmetic); each text whole; each target 44 px', c1[9] && c1[2].length === 0 && c1[3] && c1[4] && c1[5] >= 44 && c1[6] >= 44, c1);
  ok('[card] ...Start the guide\'s calm "tap me" life once the card has settled: a soft glow and a slow pulse', c1[7] && c1[8] === 'hspulse', c1);
  await tapEl('.hero .gstart'); await W(400);
  const c2 = await R('var a=G.on;stopTour();ui.view="main";ui.stop="half";renderPhone(false);[a,G.hs.tapped,!!ph.querySelector(".hero .gstart.hsglow")]'); await W(1200);
  const c3 = await R('!!ph.querySelector(".hero .gstart.hsglow")');
  ok('[card] ...a real tap on it starts the tour, and the glow is gone (not back once the card is drawn again)', c2[0] && c2[1] && !c2[2] && !c3, [c2, c3]);
  const c4 = await openCard({ lang: 'pt' });
  ok('[card] ...in Portuguese too ("Visita com o guia", "Encontra-o na parede"): nothing over anything, each text whole', c4[0] && c4[1] && c4[2].length === 0 && c4[3] && c4[4], c4);
  const c5 = await openCard({ reduce: true });
  ok('[reduced motion] ...the glow alone under Reduce Motion, no pulse', c5[7] && c5[8] === 'none', c5);
  await R('P.profile.motion="phone";D.guidance.on=false;D.card.hints.on=false;""');
  tsec('card');

  // ---------- [guess] longer, longest the first time ----------
  /* the scene's start is a first visit (gd12Only); the second guess is the same visit's tour started again */
  const guess = async (again) => { await R(again ? 'if(G.on)stopTour();gdBeatClose();ui.view="main";ui.stop="full";renderPhone(false);startTour();""' : 'if(G.on)stopTour();gdBeatClose();D.guidance.on=true;gd12Keep();gd12Only(["guessyear"]);ui.view="main";ui.stop="full";renderPhone(false);startTour();""'); await until('G.gd.plan', 8000);
    await R('var b=G.gd.plan&&gdPlanBeat("guessyear");b&&gd12Seam(b.after);""'); await until('!!ph.querySelector(".gdbeat .bt-range")', 12000);
    return R('var B=G.gd.bt;[B&&B.kind,B&&B.waitS,B&&B.tm&&B.tm.waitT&&Math.round(B.tm.waitT.left/1000),!!(P.gdVisitor.visit&&P.gdVisitor.visit.guessed)]'); };
  await R(base() + 'gdResetVisitor();""');
  const g1 = await guess(false), g2 = await guess(true);
  ok('[guess] "Before I tell you, a guess": 14 s to answer (it was 8), 18 s the first time in a visit (+4 s)', g1[0] === 'guess' && g1[1] === 18 && g1[2] === 18 && g2[1] === 14 && g2[2] === 14, [g1, g2]);
  await R('if(G.on)stopTour();gdBeatClose();ui.tab="guide";ui.level=9;ui.op={};renderEditor();""');
  const gr = await R('var f=ed.querySelector(\'[data-fo="gd:i:guessyear"]\'),w=f&&[].filter.call(f.querySelectorAll(".row"),function(r){return/^Waits \\(s\\)|^First guess of a visit/.test(r.querySelector("label").textContent)}).map(function(r){var i=r.querySelector("input[type=range]");return r.querySelector("label").textContent+"|"+(i&&i.max)+"|"+(i&&i.value)});w');
  ok('[guess] ...two Editor rows: Waits (s), up to 30, 14; First guess of a visit (+ s), 4', JSON.stringify(gr) === JSON.stringify(['Waits (s)|30|14', 'First guess of a visit (+ s)|10|4']), gr);
  tsec('guess');

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log('fails', fails);
  await b.close();
})();
