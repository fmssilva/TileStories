// test11m (Playwright + the installed Edge): node tests/test11m.js -> PASS/FAIL per check. Merge rounds P3.5b2a and P3.5b2b: the scope
// bar (editor/kit.js's scopeBar), the one profile (core/profile.js: P.profile, profileDefaults), the visitor's defaults (App › 1.1
// Profiles › The visitor's defaults), editing on any option (editor/shell.js, editor/card-tab.js), the phone's Settings in W's order and
// words (phone/settings.js). The study's hand test 9 and call 21, by real clicks on the bar and real taps on the phone.
// [bar] the five tabs (Style, Mode, Language, Audience, Depth: the visit length's name since call 147 a) list only their options, each with one default marked, no "All";
//   Text size and Reduce motion apart, under "Preview only", with the rows "A pick in the phone's Settings" and "Filling an empty
//   field"; no hold line and no view-only mark;
// [follow] the phone follows each tab: Style › Playful (its class and Fredoka titles), Mode › Dark, Language › PT (the card in
//   Portuguese), Audience › Fun (the quiz shown, no audience hides it; the visit length its own: nothing locked), Visit length › Quick; the defaults again
//   by real clicks;
// [settings] a pick in the phone's Settings (a real tap) moves the bar (Fun pressed, no line); with "A pick in the phone's Settings"
//   on Only previews, Settings' Dark darkens the phone and the bar stays on Light, its line says why, an Editor edit then lands in the
//   bar's cell (Premium · Light), not the phone's; "Back to the bar" puts the phone back;
// [phone] a follow pick in Settings shows on the bar as followed: Light or dark › Phone ("· Phone", the option it resolves to
//   pressed), Language › Phone; Audience › Fun leaves the style and the visit length as they were (no "· Fun's");
// [edit] off a default (Mode › Dark), a click on an Editor row (App › 1.2's accent) lands in the Premium · Dark cell, one Undo step,
//   no view-only line or mark; Undo puts it back; a 1.1 default row moves the bar;
// [words] Settings' groups in W's order and the words of call 33 in EN and PT (Settings / Definições, Who's exploring? / Quem explora?,
//   How long do you have? / Quanto tempo tem?, Style / Estilo, Light or dark / Claro ou escuro, Text size, Language / Idioma, Reduce
//   motion / Reduzir movimento, Phone / Telemóvel), the bar's option words from the same table (each with its PT); no "Appearance",
//   "Aspeto", "Time", "System" or "Follow the phone" on the phone; the guide's panel option "Captions bar", no "Classic" panel;
// [names] no '"look|', '"Appearance"', 'appearance_', a word key 'time_', or 'profileBar' left in src/; the theme knob is "style".
// MUTATE=1: a Settings pick no longer moves the bar (always held), and an edit lands in the phone's cell instead of the bar's:
//   [settings] turns red.
const { chromium, labUrl } = require('./pw');
const { bar, barGroup, barPressed, barDefaults, barLine, barBack } = require('./bar');
const fs = require('fs'), path = require('path');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1250 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe'), { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const tap = async sel => { await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.click(sel); await W(300) };
  if (process.env.MUTATE) {
    await R('on("profileChanging",function(k,v,src){if(src==="settings"&&!ui.scopeHold)ui.scopeHold=JSON.parse(JSON.stringify(P.profile))});scopeBarAt=function(){return scopeNow()};""');
    console.log('MUTATION: a Settings pick is always held (the bar never moves), and an edit lands in the phone\'s cell instead of the bar\'s');
  }
  const reset = 'if(G.on)stopTour();if(G.gd.pages)gdPagesEnd("test",false);gdStop("test");closeOverlays();LAB.previewBar=false;LAB.noCamera=false;LAB.phone.lang=null;D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;' +
    'D.wall.theme={};Object.assign(D.app.theme,{mode:"light",style:"premium"});D.wall.langs.opensIn="phone";D.app.defaultAudience="expert";D.app.defaultLength="classic";' +
    'P.profile=profileDefaults();P.profile.asked=true;P.profile.motion="reduced";ui.scopeHold=null;ui.scopeSettings="move";' +
    'pointOpen("painting");goScreen("main",{stop:"half",reset:true});ui.tab="app";ui.level=1;ui.op={};emit("profileChanged","test");renderAll(false);""';
  await R(reset); await W(400);
  const cls = () => R('[].slice.call(ph.classList).filter(function(c){return/^ts-/.test(c)}).join(" ")');
  const openSettings = async () => { await R('var c=[].filter.call(ph.querySelectorAll("[data-act=cardsettings]"),function(i){return i.getClientRects().length&&getComputedStyle(i.closest(".ts-topbar")).visibility!=="hidden"})[0];c&&c.setAttribute("data-t11m","set");""'); await tap('#ph [data-t11m="set"]') };

  // ---------- [bar] ----------
  const want = { style: ['premium', 'playful'], mode: ['light', 'dark'], lang: ['en', 'pt'], audience: ['expert', 'fun'], length: ['quick', 'classic', 'deep'] };
  const groups = {}; for (const k of Object.keys(want)) groups[k] = await barGroup(p, k);
  const names = await R('JSON.stringify([].map.call(document.querySelectorAll("#pbar .ptabs .pgrp > .pl"),function(e){return e.textContent}))');
  ok('[bar] five tabs in the dimensions\' order, named Style, Mode, Language, Audience, Depth (call 147 a)', names === JSON.stringify(['Style', 'Mode', 'Language', 'Audience', 'Depth']), names);
  ok('[bar] each tab lists only its options (no All, no Auto, no Phone), each with one default marked', Object.keys(want).every(k => JSON.stringify(groups[k].opts.map(o => o.v)) === JSON.stringify(want[k]) && groups[k].opts.filter(o => o.def).length === 1),
    Object.keys(want).map(k => k + ':' + groups[k].opts.map(o => o.v + (o.def ? '*' : '')).join(',')));
  const defs = JSON.stringify(await barDefaults(p));
  ok('[bar] the defaults marked: Premium, Light, EN (this computer\'s language), Expert, Classic', defs === JSON.stringify(['style|premium', 'mode|light', 'lang|en', 'audience|expert', 'length|classic']), defs);
  ok('[bar] no "All" anywhere on the bar', !(await R('/\\bAll\\b/.test(document.getElementById("pbar").textContent)')));
  const apart = await R('var a=document.querySelector("#pbar .papart");JSON.stringify([a&&a.querySelector(".pl").textContent,!!a.querySelector("[data-pgrp=text]"),!!a.querySelector("[data-pgrp=motion]"),!!a.querySelector("[data-pgrp=settings]"),!document.querySelector("#pbar .ptabs [data-pgrp=text]")])');
  ok('[bar] Text size and Reduce motion apart, under "Preview only", with the row "A pick in the phone\'s Settings"', apart === JSON.stringify(['Preview only', true, true, true, true]), apart);
  ok('[bar] the row "Filling an empty field" beside it (For everyone, the default; Only this option)', (await R('var g=document.querySelector("#pbar .papart [data-pgrp=fill]");g?g.textContent:""')) === 'Filling an empty fieldFor everyoneOnly this option' && (await barGroup(p, 'fill')).opts.filter(o => o.on).map(o => o.v).join() === 'everyone');
  ok('[bar] no hold line, no view-only mark: the Editor edits', (await barLine(p)) === '' && !(await R('/View only/.test(document.getElementById("pbar").textContent)||ed.classList.contains("ed--viewonly")')));

  // ---------- [follow] ----------
  const face = () => R('var t=[].slice.call(ph.querySelectorAll(".hero *")).filter(function(x){return[].some.call(x.childNodes,function(n){return n.nodeType===3&&/Ribeira Palace/.test(n.textContent)})})[0];t?getComputedStyle(t).fontFamily:""');
  await bar(p, 'style', 'playful');
  ok('[follow] Style › Playful: P.profile.style, the phone\'s ts-style-playful, its rounded titles (Fredoka)', (await R('P.profile.style')) === 'playful' && /ts-style-playful/.test(await cls()) && /Fredoka/.test(await face()));
  await barBack(p); await bar(p, 'mode', 'dark');
  ok('[follow] Mode › Dark: the phone\'s ts-mode-dark', (await R('P.profile.mode')) === 'dark' && /ts-mode-dark/.test(await cls()));
  await barBack(p); await bar(p, 'lang', 'pt');
  ok('[follow] Language › PT: the card in Portuguese', (await R('langNow().lang')) === 'pt' && /Paço/.test(await R('ph.querySelector(".hero").textContent')));
  await barBack(p); await bar(p, 'audience', 'fun');
  const lg = await barGroup(p, 'length'), quiz = await R('var q=ph.querySelector(\'[data-ref="b:b_quiz"]\');q?getComputedStyle(q).display:"absent"');
  ok('[follow] Audience › Fun: the visit length its own (Classic, nothing disabled, no lock), the quiz shown (Family\'s value; Expert\'s hidden quiz did not carry)', JSON.stringify(lg.opts.map(o => o.v + (o.on ? ':on' : '') + (o.off ? ':off' : ''))) === JSON.stringify(['quick', 'classic:on', 'deep']) && !(await R('!!document.querySelector("#pbar .plock")')) && quiz !== 'none' && quiz !== 'absent', { lg, quiz });
  await barBack(p); await bar(p, 'length', 'quick');
  ok('[follow] Visit length › Quick: the phone\'s visit length', (await R('lengthNow()')) === 'quick');
  await barBack(p);
  ok('[follow] the defaults again (real clicks on the marked options): every tab on its default, no line', JSON.stringify(await barPressed(p)) === JSON.stringify(['style|premium', 'mode|light', 'lang|en', 'audience|expert', 'length|classic', 'text|phone', 'motion|reduced']) && (await barLine(p)) === '', await barPressed(p));

  // ---------- [settings] ----------
  await openSettings(); await tap('#ph .vset [data-prof="audience|fun"]');
  const pr1 = await barPressed(p), line1 = await barLine(p);
  ok('[settings] Settings › Fun (a real tap) moves the bar: Audience on Fun, no line', pr1.indexOf('audience|fun') >= 0 && line1 === '', { pr1, line1 });
  await barBack(p); await R('closeOverlays();renderPhone(true);""');
  await bar(p, 'settings', 'preview'); await openSettings(); await tap('#ph .vset [data-prof="mode|dark"]');
  const held = await barPressed(p), dk = /ts-mode-dark/.test(await cls()), line2 = await barLine(p);
  ok('[settings] Only previews: Settings › Dark darkens the phone, the bar stays on Light, its line says why', dk && held.indexOf('mode|light') >= 0 && held.indexOf('mode|dark') < 0 && /previews a pick in its Settings/.test(line2), { held, line2 });
  await R('closeOverlays();ui.tab="app";ui.op={"n:1.2":true,"ap:look":true};renderEditor();""'); await W(300);
  await tap('#ed [data-set="@D.app.theme.accent"][data-v="garden"]');
  const hc = JSON.parse(await R('JSON.stringify(D.app.theme.accent)'));
  ok('[settings] while the bar holds, an edit (App › Accent › Garden) lands in the bar\'s cell (Premium · Light), not the phone\'s (Dark)', hc['style:premium|mode:light'] === 'garden' && hc['style:premium|mode:dark'] !== 'garden', hc);
  await tap('#undo');
  await tap('#pbar [data-pfhold]');
  ok('[settings] Back to the bar: the phone back on Light, no hold, no line', /ts-mode-light/.test(await cls()) && (await R('ui.scopeHold===null')) && (await barLine(p)) === '');
  await bar(p, 'settings', 'move'); await R('closeOverlays();renderPhone(true);""');

  // ---------- [phone] ----------
  await R(reset); await W(300); await R('P.profile.mode="light";emit("profileChanged","test");renderAll(true);""'); await openSettings();
  await tap('#ph .vset [data-prof="mode|phone"]');
  const mg = await barGroup(p, 'mode');
  ok('[phone] Settings › Light or dark › Phone: the bar\'s Mode follows ("· Phone"), the option it resolves to pressed (Light here)', /Phone/.test(mg.follow) && mg.opts.filter(o => o.on).map(o => o.v).join() === 'light' && (await R('P.profile.mode')) === 'phone', mg);
  await tap('#ph .vset [data-vis="lang|pt"]'); await tap('#ph .vset [data-vis="lang|phone"]');
  const lgp = await barGroup(p, 'lang');
  ok('[phone] Settings › Language › Phone: the bar\'s Language follows ("· Phone")', /Phone/.test(lgp.follow) && (await R('P.profile.lang')) === 'phone', lgp);
  await tap('#ph .vset [data-prof="audience|fun"]');
  const sg = await barGroup(p, 'style'), ln = await barGroup(p, 'length');
  ok('[phone] Settings › Fun: Style stays on Premium and Visit length on Classic, no follow tag (the dimensions are independent)', sg.opts.filter(o => o.on)[0].v === 'premium' && !sg.follow && ln.opts.filter(o => o.on)[0].v === 'classic' && !ln.follow, { sg, ln });

  // ---------- [edit] ----------
  await R(reset); await W(300); await R('ui.op={"n:1.2":true,"ap:look":true};renderEditor();""'); await W(200);
  const acc0 = await R('JSON.stringify(D.app.theme.accent)'), u0 = await R('undoPast.length');
  await bar(p, 'mode', 'dark');
  await tap('#ed [data-set="@D.app.theme.accent"][data-v="garden"]'); await W(200);
  const acc1 = JSON.parse(await R('JSON.stringify(D.app.theme.accent)')), u1 = await R('undoPast.length');
  ok('[edit] off a default (Mode › Dark), a click on App › Accent › Garden lands in the Premium · Dark cell only, one Undo step', acc1['style:premium|mode:dark'] === 'garden' && acc1['style:premium|mode:light'] === JSON.parse(acc0)['style:premium|mode:light'] && u1 === u0 + 1, { acc1, u0, u1 });
  ok('[edit] no view-only line or mark (the Editor edits on every option), the phone on Garden', (await barLine(p)) === '' && !(await R('ed.classList.contains("ed--viewonly")')) && /ts-accent-garden/.test(await cls()));
  await tap('#undo');
  ok('[edit] Undo puts the cell back', (await R('JSON.stringify(D.app.theme.accent)')) === acc0);
  await barBack(p);
  // merge P6.3 (call 75 d, edit in place): the style a visitor starts on is the theme's own pick, edited in 1.2 Theme and mode; 1.1's
  // defaults show it as a link row there
  await R('ui.op={"ap:look":true};renderEditor();""'); await W(200);
  await tap('#ed [data-fo="ap:look"] [data-set="@D.app.theme.style"][data-v="playful"]');
  const dfs = await barDefaults(p);
  ok('[edit] 1.2 Theme and mode › Style a visitor starts on › Playful (a real click; 1.1\'s defaults link to it): the bar\'s default mark moves and the bar goes with it', dfs.indexOf('style|playful') >= 0 && (await barPressed(p)).indexOf('style|playful') >= 0, dfs);
  await tap('#undo');

  // ---------- [words] ----------
  const wordsOf = async lang => { await R(reset); await R('P.profile.lang="' + lang + '";emit("profileChanged","test");renderAll(true);setOverlay("settings",true);renderPhone(true);""'); await W(300);
    return JSON.parse(await R('var v=ph.querySelector(".vset");JSON.stringify({title:(v.querySelector(".ts-sheet__head b")||v.querySelector(".ts-sheet__head")).textContent.trim(),labels:[].map.call(v.querySelectorAll("small.ts-type--labelCaps,small[class*=labelCaps]"),function(e){return e.textContent.trim()}),mode:[].map.call(v.querySelectorAll("[data-prof^=\\"mode|\\"]"),function(e){return e.textContent.trim()}),text:v.textContent})')) };
  const en = await wordsOf('en'), pt = await wordsOf('pt');
  // W's areas (merge P4.3): Your visit (who, how long, interests), Look and reading (style, light or dark, text size, language); Reduce motion in Sound and motion, after them
  // round P10.7g (call 145 a, _4.7 §6.7): Your visit gains Exploring together? (asked in the tour, changed here)
  const ORDER_EN = ["Who's exploring?", 'How long do you have?', 'Anything you love?', 'Exploring together?', 'Style', 'Light or dark', 'Text size', 'Language'],
    ORDER_PT = ['Quem explora?', 'Quanto tempo tem?', 'Algo de que goste?', 'Exploram juntos?', 'Estilo', 'Claro ou escuro', 'Tamanho do texto', 'Idioma'];
  ok('[words] EN: "Settings", the groups in W\'s order (Who\'s exploring?, How long do you have?, Style, Light or dark, Text size, Language, Reduce motion), Light or dark: Phone, Light, Dark',
    en.title === 'Settings' && JSON.stringify(en.labels.slice(0, 8)) === JSON.stringify(ORDER_EN) && en.labels.indexOf("Reduce motion") > 7 && JSON.stringify(en.mode) === JSON.stringify(['Phone', 'Light', 'Dark']), en.labels.slice(0, 8).concat([en.title], en.mode));
  ok('[words] PT: "Definições", Quem explora?, Quanto tempo tem?, Algo de que goste?, Estilo, Claro ou escuro, Tamanho do texto, Idioma, Reduzir movimento depois; Telemóvel, Claro, Escuro',
    pt.title === 'Definições' && JSON.stringify(pt.labels.slice(0, 8)) === JSON.stringify(ORDER_PT) && pt.labels.indexOf("Reduzir movimento") > 7 && JSON.stringify(pt.mode) === JSON.stringify(['Telemóvel', 'Claro', 'Escuro']), pt.labels.slice(0, 8).concat([pt.title], pt.mode));
  const bad = [/Appearance/, /Aspeto/, /\bTime\b/, /\bTempo\b/, /System/, /Sistema/, /Follow the phone/, /Seguir o telem/, /Card settings/];
  ok('[words] no "Appearance", "Aspeto", "Time", "System" or "Follow the phone" in Settings, EN or PT', bad.every(r => !r.test(en.text) && !r.test(pt.text)), bad.filter(r => r.test(en.text) || r.test(pt.text)).map(String));
  const onb = await R('P.profile.lang="en";JSON.stringify([TXT("aud_title"),withLang("pt",function(){return TXT("aud_title")})])');
  ok('[words] onboarding asks "Who\'s exploring?" / "Quem explora?"', onb === JSON.stringify(["Who's exploring?", 'Quem explora?']), onb);
  const barWords = await R('JSON.stringify([].map.call(document.querySelectorAll("#pbar [data-pf]"),function(b){var q=b.dataset.pf.split("|"),k=q[0]==="lang"?null:{style:"style_",mode:"mode_",audience:"aud_",length:"length_",text:"text_",motion:q[1]==="phone"?"mode_":"reduce_"}[q[0]]+(q[0]==="motion"&&q[1]==="reduced"?"on":q[1]);return k?[k,b.textContent,D.words.tx[k]&&D.words.tx[k].en,D.words.tx[k]&&D.words.tx[k].pt]:null}).filter(Boolean))');
  const bw = JSON.parse(barWords);
  ok('[words] every option word on the bar is the phone\'s own (the word table\'s EN), each with its PT', bw.length >= 15 && bw.every(w => w[1] === w[2] && w[3] && w[3].length > 0), bw.filter(w => !(w[1] === w[2] && w[3])).slice(0, 4));
  await R('ui.tab="guide";ui.level=9;ui.op={};renderEditor();""'); await W(500);
  const panel = await R('JSON.stringify([].map.call(ed.querySelectorAll("[data-set=\\"@D.guide.panel\\"]"),function(b){return b.textContent}))');
  ok('[words] the guide\'s panel option reads "Captions bar" (no "Classic" panel)', panel === JSON.stringify(['Dock', 'Captions bar']), panel);

  // ---------- [names] ----------
  const SRC = path.join(__dirname, '..', 'src'), files = []; (function walk(d) { fs.readdirSync(d).forEach(f => { const q = path.join(d, f); if (fs.statSync(q).isDirectory()) walk(q); else if (/\.(js|css)$/.test(f)) files.push(q) }) })(SRC);
  const pats = [/["']look\|/, /"Appearance"/, /appearance_/, /\btime_/, /profileBar/], hits = [];
  files.forEach(f => { const s = fs.readFileSync(f, 'utf8'); pats.forEach(r => { if (r.test(s)) hits.push(path.relative(SRC, f) + ' ' + r) }) });
  ok('[names] no "look|", "Appearance", appearance_, a word key time_ or profileBar left in src/', hits.length === 0, hits);
  const knob = await R('JSON.stringify([themeOptions("style").map(function(o){return o.option}),themeOptions("look").length,D.app.theme.style,"look" in D.app.theme])');
  ok('[names] the theme knob is "style" (premium, playful), no "look" knob or D.app.theme.look', knob === JSON.stringify([['premium', 'playful'], 0, 'premium', false]), knob);
  const rs = await R('JSON.stringify([TXOWN.settings_appearance,TXOWN.visitor_settings])');
  ok('[names] the framework\'s settings_appearance and visitor_settings are retired (CardStrings: PROPOSED renames)', rs === JSON.stringify(['retired', 'retired']), rs);

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + '  (' + Math.round((Date.now() - T0) / 1000) + ' s)');
  await b.close(); process.exit(fails ? 1 : 0);
})();
