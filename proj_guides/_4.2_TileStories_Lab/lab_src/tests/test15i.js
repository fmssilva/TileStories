// test15i (Playwright + the installed Edge, about 2 min): node tests/test15i.js -> PASS/FAIL per check. M2 to 100 % (the developer's
// answers of 2026-12-01): Services and the app shell, through the preview bar's, the visitor's and the Editor's controls.
// [offline]  the preview bar's Network button (real clicks: this computer's, mobile data, slow, offline): offline shows the banner over the
//            wall (You're offline, what still works, OK), OK (a real click) folds it to the Offline mark, the mark opens it again; a metric
//            sent offline waits in the outbox; Ask (the live agent, a stand-in model) answers with the offline reading and Azu's line; a
//            Learn more link waits; a live voice gives way (the live source says no network); back online (a real click): Back online,
//            what waited is sent;
// [slow]     on a slow network Ask waits App › 1.5's seconds, then the offline reading with the slow line;
// [noar]     the preview bar's No AR (a real click): the flat wall with its mark, the tracking hint gone; 1.3's A phone without AR on Explore
//            opens Explore instead; AR again: the wall;
// [consent]  the consent over Hello: four short lines (one yes covers the metrics and the crash reports; nothing typed; Ask's AI; either
//            way), More (a real click) opens the privacy sheet with the details; its switch (a real click) withdraws the yes; Settings ›
//            Privacy (a real click) opens the same sheet;
// [motion]   Settings › Reduce motion says Phone follows the phone's own setting; 1.2 › Motion level's help says Calm is the author's and
//            the visitor keeps Reduce motion;
// [ontap]    1.3 › On tap has its Aa (14 words); a ⚠ empty row of the scope bar's list for an On tap word (a real click) opens the App tab
//            at On tap with its words open (and a Settings word at Settings), never the Detail Card tab;
// [sound]    1.4: the Cues as accordions (no table); UI sounds a reference line to the library (1.2.5, round V7e: its Sound table is test16f's); a cue's Try (a real click) plays it; 4.1 › Sound (a real pick) changes
//            the cue the card's open plays; UI sounds under the voice are quieter;
// [packs]    after the consent on Wi-Fi the offer shows once; on mobile data Settings › Downloads › Download (a real click) waits for Wi-Fi,
//            Wi-Fi again downloads it; Remove; a budget under the pack's size warns on 5.5; Sound of the place Off (a real click) silences
//            the sound walk;
// [a11y]     8.1's Ready for visitors counts alt text and captions per language; Go to (a real click) opens the first record missing in
//            5.1; a record's alt text is the Media frame's label;
// [bar]      1.3 › Action bar › Fill Solid (a real click) writes the Premium · Light cell only and the main bar turns solid; Playful's
//            empty cell shows Solid; Explore lists the games before the tours for Fun, after them for Expert.
// MUTATE=1 (or a list: offline, slow, noar, consent, ontap, sound, packs, a11y, bar): the network always live; the slow wait skipped; No
// AR ignored; the consent's lines back to one paragraph; goOwner back to the Detail Card tab; the card's pick ignored; the Wi-Fi rule
// ignored; the count ignores the language; the bar's cells ignored. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['offline', 'slow', 'noar', 'consent', 'ontap', 'sound', 'packs', 'a11y', 'bar'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required', '--disable-accelerated-2d-canvas'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15i")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";P.profile.theme="premium";P.profile.mode="light";emit("profileChanged","audience");if(G.scene)sceneEnd("aborted");closeOverlays();stateHide();goScreen("main",{stop:"closed"});renderPhone(false);';
  const click = async (sel, root) => { const l = p.locator((root || '') + sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(450); return true };
  const netTo = async want => { for (let i = 0; i < 5; i++) { if (await J('LAB.phone.net') === want) return true; await click('#ptool [data-pt="phoneNet"]'); } return await J('LAB.phone.net') === want };
  const edOpen = (tab, ops) => R('ui.tab="' + tab + '";ui.level=1;ui.q="";ui.op=' + JSON.stringify(ops) + ';renderEditor();""');
  if (MUT.includes('offline')) await R('netLive=function(){return true};""');
  if (MUT.includes('slow')) await R('netSlowMs=function(){return 1};""');
  if (MUT.includes('noar')) await R('arOn=function(){return cameraOn()};""');
  if (MUT.includes('consent')) await R('fbConsentLines=function(){return[TXT("fb_consent_line")]};""');
  if (MUT.includes('ontap')) await R('edPathOf=function(){return null};""');
  if (MUT.includes('sound')) await R('feedback=function(id){var e=cueOf(id);if(!e)return;ui.fbLast={id:id,cue:e.id,hap:e.hap,snd:e.snd}};""');
  if (MUT.includes('packs')) await R('packMayLoad=function(){return netLive()};""');
  if (MUT.includes('a11y')) await R('mediaA11yCount=(function(f){return function(k,fl){var r=f(k,fl);return r.map(function(x){return Object.assign({},x,{n:r[0].n})})}})(mediaA11yCount);""');
  if (MUT.includes('bar')) await R('pv=(function(f){return function(path){return/^D\\.app\\.main\\.bar\\./.test(path)?"glass":f.apply(null,arguments)}})(pv);""');

  // ---------- [offline] ----------
  await R(base + 'LAB.phone.net=null;ui.net={state:null,shown:"",at:0,sent:0};LAB.outbox=[];P.fb.consent="yes";P.fb.id="v-t15i";renderPhone(false);""'); await W(300);
  const mob = await netTo('mobile'), mobShown = await J('ui.net.shown');
  const off = await netTo('offline');
  const ban = await J('(function(){var n=ph.querySelector(".net-note--banner");return n?n.textContent:""})()');
  await click('[data-netok]', '#ph ');
  const mark = await J('!!ph.querySelector(".net-note--mark [data-netmark]")');
  await click('[data-netmark]', '#ph '); const again = await J('!!ph.querySelector(".net-note--banner")'); await click('[data-netok]', '#ph ');
  await R('fbLog("open","card","t15i");""'); const q1 = await J('LAB.outbox.map(function(r){return r.state})');
  await R('D.guide.ask="ai";window.__keepS=sampleFn;sampleFn=function(){return Promise.resolve({text:"LIVE"})};ask("When was the palace built?");""'); await W(300);
  const ans = await J('G.answer'); await R('G.askOpen=false;G.busy=false;renderGuide();""');
  const link = await J('(function(){var p0=fbPlaceNow&&fbPlaceNow();ui.fbx.dry=true;var u=fbOpenLink(0);ui.fbx.dry=false;return{u:u,say:(ph.querySelector(".net-say")||{}).textContent||""}})()');
  const voice = await J('(function(){var o=voicePlan("answer").order;var lv=o.filter(function(x){return x.src==="live"})[0];return lv?{ok:lv.ok,why:lv.why}:null})()');
  ok('[offline] the Network button cycles (mobile data: no notice); offline: the banner (You\'re offline, what still works, OK); OK folds it to the Offline mark, the mark opens it again; a metric waits; Ask answers with the offline reading and Azu\'s line; a Learn more link waits; the live voice says no network',
    mob && !mobShown && off && /You're offline/.test(ban) && /still works/.test(ban) && mark && again && q1.join() === 'waiting' && /^I'm offline right now/.test(ans) && ans.indexOf('LIVE') < 0 && link.u === '' && /back online/.test(link.say) && voice && voice.ok === false && /no network/.test(voice.why),
    { mob, mobShown, off, ban, mark, again, q1, ans, link, voice });
  await netTo(null); await W(200);
  const back = await J('({shown:ui.net.shown,text:(ph.querySelector(".net-note--back")||{}).textContent||"",out:LAB.outbox.map(function(r){return r.state})})');
  ok('[offline] back online (a real click): Back online, what waited has been sent; the outbox entry is sent', back.shown === 'back' && /Back online/.test(back.text) && /sent/.test(back.text) && back.out.join() === 'sent', back);
  // the Editor: 1.5 › Without a network
  await edOpen('app', { 'n:1.5': true, 'pol:net': true }); await W(300);
  const ed1 = await J('(function(){var f=ed.querySelector(\'[data-fo="pol:net"]\');return f?{rows:[].map.call(f.querySelectorAll(".row > label"),function(l){return l.textContent.trim()}).slice(0,12),aa:!!f.querySelector(\'[data-own="tx|pol:net"]\')}:null})()');
  ok('[offline] App › 1.5 › Without a network: Tell the visitor, A slow network waits, the rule per feature, the references to 7.5, 4.6 and 1.7, its words (Aa)',
    ed1 && ed1.rows.indexOf('Tell the visitor') >= 0 && ed1.rows.some(r => /slow network waits/.test(r)) && ed1.rows.some(r => /^Ask/.test(r)) && ed1.aa, ed1);
  tsec('offline');

  // ---------- [slow] ----------
  await R(base + 'D.app.offline.slowWait=3;D.guide.ask="ai";sampleFn=function(){return Promise.resolve({text:"LIVE"})};""'); await netTo('slow');
  await R('ask("Who lived in the palace?");""'); await W(1200); const s1 = await J('G.answer');
  await W(2400); const s2 = await J('G.answer'); await R('G.askOpen=false;G.busy=false;renderGuide();D.app.offline.slowWait=6;""');
  ok('[slow] a slow network: Ask is still thinking after 1 s, then (3 s) the offline reading with the slow line', s1 === await J('TXT("guide_thinking")') && /^The network is slow/.test(s2), { s1, s2 });
  await netTo(null); await R('sampleFn=window.__keepS||null;D.guide.ask="search";""');
  tsec('slow');

  // ---------- [noar] ----------
  await R(base + '""');
  await click('#ptool [data-pt="noar"]'); await W(300);
  const na = await J('({view:ui.view,flat:!!ph.querySelector(".mn-flat"),text:(ph.querySelector(".mn-flat")||{}).textContent||"",hint:!!ph.querySelector(".mn-hint")})');
  await R('D.app.main.noAR="explore";goScreen(cameraOn()?"main":"explore",{stop:"closed"});renderPhone(false);""'); const nx = await J('({view:ui.view,cam:cameraOn()})');
  await R('D.app.main.noAR="flat";""'); await click('#ptool [data-pt="noar"]'); const nb = await J('({view:ui.view,flat:!!ph.querySelector(".mn-flat"),noAR:LAB.noAR})');
  ok('[noar] No AR (a real click): the flat wall with its mark (drag to look around), no tracking hint; A phone without AR on Explore opens Explore; AR again (a real click): the wall, no mark',
    na.view === 'main' && na.flat && /drag/.test(na.text) && !na.hint && nx.view === 'explore' && !nx.cam && nb.view === 'main' && !nb.flat && !nb.noAR, { na, nx, nb });
  tsec('noar');

  // ---------- [consent] ----------
  await R(base + 'P.fb={consent:null,id:"",session:"",variant:{},asked:{},open:{}};ui.fbx.privacy=false;fbConsentShow();""'); await W(300);
  const cs = await J('(function(){var c=ph.querySelector(".fb-consent");return c?{lines:[].map.call(c.querySelectorAll(".fb-consent__lines li"),function(l){return l.textContent}),more:!!c.querySelector(\'[data-fbprivacy="open"]\')}:null})()');
  await click('.fb-consent [data-fbprivacy="open"]', '#ph ');
  const pv1 = await J('(function(){var s=ph.querySelector(".fb-privacy");return s?{text:s.textContent,sw:!!s.querySelector(\'[data-fbprivacy="yes"]\')}:null})()');
  await click('.fb-privacy [data-fbprivacy="close"]', '#ph '); await click('.fb-consent [data-fbconsent="yes"]', '#ph ');
  const y = await J('P.fb.consent');
  await R('goScreen("you");setOverlay("settings",true);renderPhone(true);""'); await click('.vset [data-vhelp="privacy"]', '#ph ');
  const pv2 = await J('(function(){var s=ph.querySelector(".fb-privacy");return s?{sw:!!s.querySelector(\'[data-fbprivacy="no"]\')}:null})()');
  await click('.fb-privacy [data-fbprivacy="no"]', '#ph '); const n2 = await J('P.fb.consent');
  await click('.fb-privacy [data-fbprivacy="close"]', '#ph ');
  ok('[consent] four short lines (crash report, nothing typed, the AI service, either way), each under 100 characters; More (a real click) opens the privacy sheet with the details; Yes; Settings › Privacy (a real click) opens it with the yes On; its switch (a real click) withdraws it',
    cs && cs.lines.length === 4 && /crash report/.test(cs.lines[0]) && /type/.test(cs.lines[1]) && /AI service/.test(cs.lines[2]) && /either way/.test(cs.lines[3]) && cs.lines.every(l => l.length < 100) && cs.more &&
    pv1 && /random number/.test(pv1.text) && /ads/.test(pv1.text) && pv1.sw && y === 'yes' && pv2 && pv2.sw && n2 === 'no', { cs, pv1, y, pv2, n2 });
  tsec('consent');

  // ---------- [motion] ----------
  await R(base + 'goScreen("you");setOverlay("settings",true);renderPhone(true);""');
  const mo = await J('({line:(ph.querySelector(".vreduce-line")||{}).textContent||"",help:APP_KNOB_HELP.motion})');
  ok('[motion] Settings › Reduce motion: Phone follows the phone\'s own setting; 1.2 › Motion level: the author\'s, never a visitor\'s pick, the visitor keeps Reduce motion (Phone by default, the phone\'s accessibility setting)',
    /phone's own setting/.test(mo.line) && /never picks it/.test(mo.help) && /keeps Reduce motion/.test(mo.help) && /accessibility setting/.test(mo.help), mo);
  await R('closeOverlays();renderPhone(false);""');

  // ---------- [ontap] ----------
  await R(base + 'window.__tapPt=D.words.tx.tap_story.pt;D.words.tx.tap_story.pt="";setProfile("lang","pt");ui.scopeEmptyOpen=true;ui.tab="card";renderAll(true);""'); await W(400);
  const ti = await J('(ui.scopeEmptyRows||[]).findIndex(function(e){return/On tap/.test(e.name)&&/Story/.test(e.name)})');
  if (ti >= 0) await click('#pbar [data-pfgo="' + ti + '"]');
  const ot = await J('(function(){var f=ed.querySelector(\'[data-fo="tap:looks"]\');return{tab:ui.tab,open:!!(f&&f.open),aa:f?(f.querySelector(\'[data-own="tx|tap:looks"]\')||{}).textContent||"":"",box:!!(f&&f.querySelector(\'[data-tx^="tap_story|"]\'))}})()');
  await R('D.words.tx.tap_story.pt=window.__tapPt;D.words.tx.settings_privacy.pt="";ui.scopeEmptyOpen=true;ui.tab="card";renderAll(true);""'); await W(300);
  const si = await J('(ui.scopeEmptyRows||[]).findIndex(function(e){return/Settings/.test(e.name)&&/Privacy/.test(e.name)})');
  if (si >= 0) await click('#pbar [data-pfgo="' + si + '"]');
  const st = await J('({tab:ui.tab,cur:[].map.call(ed.querySelectorAll(".cur"),function(x){return x.dataset.fo})})');
  await R('D.words.tx.settings_privacy.pt="Privacidade";setProfile("lang","en");ui.scopeEmptyOpen=false;renderAll(true);""');
  ok('[ontap] 1.3 › On tap has its Aa (14 words); the ⚠ empty row of an On tap word (a real click) opens the App tab at On tap with its words open; a Settings word\'s row opens Settings on the App tab',
    ti >= 0 && ot.tab === 'global' && ot.open && /14 words/.test(ot.aa) && ot.box && si >= 0 && st.tab === 'app' && st.cur.indexOf('s5settings') >= 0, { ti, ot, si, st });
  tsec('ontap');

  // ---------- [sound] ----------
  await R(base + '""'); await edOpen('app', { 'n:1.4': true, s4h: true, 'ap:uicues': true, 'snd:mix': true });
  const s4 = await J('(function(){var f=ed.querySelector(\'[data-fo="s4h"]\');return f?{tables:f.querySelectorAll("table").length,sounds:f.querySelectorAll(\'details[data-fo^="snd:s:"]\').length,cues:ed.querySelectorAll(\'[data-fo="ap:uicues"] details[data-fo^="cue:"]\').length,cuesN:D.app.cues.cues.length,ref:/the library\'s sound table \\(1\\.2\\.5\\)/.test(f.textContent),mix:!!f.querySelector(\'[data-fo="snd:mix"]\')&&/Under the voice/.test(f.textContent)}:null})()');
  await R('D.app.cues.haptics=true;ui.fbLast=null;""'); await edOpen('app', { 'n:1.4': true, 'ap:uicues': true, 'cue:right': true });
  await click('[data-fo="cue:right"] [data-try="right"]', '#ed '); const tr = await J('ui.fbLast');
  await edOpen('card', { s1: true, s1snd: true }); await W(300);
  const sel = '#ed [data-fo="s1snd"] select[data-sel="@D.card.sound.open"]'; let picked = false;
  if (await p.locator(sel).count()) { await p.locator(sel).scrollIntoViewIfNeeded(); await p.selectOption(sel, 'collect'); await W(400); picked = true }
  await R('feedback("open");""'); const fo1 = await J('ui.fbLast');
  await R('D.card.sound.open="open";G.utter={};""'); const qg = await J('sndGain("chime")'), qx = await J('fxPreset("sound","chime").vol*D.guide.musicDuck/100'); await R('G.utter=null;""');
  ok('[sound] 1.4: every Cue (D.app.cues, 16 since V7e) as accordions, no table; UI sounds one reference line to 1.2.5 (no list of its own); the mix\'s Under the voice row; a cue\'s Try (a real click) plays it (Success); 4.1 › Sound (a real pick: A stamp collected) makes the card\'s open play that cue; UI sounds under the voice at Under the voice (7.1, D.guide.musicDuck)',
    s4 && s4.tables === 0 && s4.sounds === 0 && s4.ref && s4.cues >= 13 && s4.cues === s4.cuesN && s4.mix && tr && tr.cue === 'right' && tr.hap === 'success' && picked && fo1 && fo1.cue === 'collect' && Math.abs(qg - qx) < 1e-9 && qg < 1, { s4, tr, picked, fo1, qg, qx });
  tsec('sound');

  // ---------- [packs] ----------
  await R(base + 'LAB.phone.net=null;ui.net.state=null;P.packs={full:"none",offered:false};ui.packOffer=false;P.fb={consent:null,id:"",session:"",variant:{},asked:{},open:{}};fbConsentShow();""'); await W(300);
  await click('.fb-consent [data-fbconsent="no"]', '#ph '); await W(200);
  const of1 = await J('!!ph.querySelector(".pk-offer")'); await click('.pk-offer [data-pk="later"]', '#ph ');
  await R('packOfferShow();""'); const of2 = await J('!!ph.querySelector(".pk-offer")');
  await netTo('mobile'); await R('goScreen("you");setOverlay("settings",true);renderPhone(true);""');
  await click('.vset [data-pk="get"]', '#ph '); const pw = await J('({st:P.packs.full,row:(ph.querySelector(".vdown")||{}).textContent||""})');
  await netTo(null); await W(1600); await R('setOverlay("settings",true);renderPhone(true);""');
  const pd = await J('({st:P.packs.full,row:(ph.querySelector(".vdown")||{}).textContent||""})');
  await click('.vset [data-pk="remove"]', '#ph '); const pr = await J('P.packs.full');
  await R('D.app.packs.full=50;""'); await edOpen('library', { 'n:5.5': true, 'ml:packs': true, 'ml:offer': true }); await W(300);
  const warn = await J('(function(){var f=ed.querySelector(\'[data-fo="ml:packs"]\');return f?(f.querySelector(".note.warn")||{}).textContent||"":""})()'); await R('D.app.packs.full=250;""');
  await R('goScreen("you");setOverlay("settings",true);renderPhone(true);""'); const amb0 = await J('!!ph.querySelector(".vambience [data-vis]")');
  await click('.vambience [data-vis]', '#ph '); const amb = await J('(function(){var v=P.vis.ambience;closeOverlays();goScreen("main",{stop:"closed"});renderPhone(false);P.guide.mute=false;var w=swSilent();P.guide.mute=true;return{v:v,why:w}})()'); await R('P.vis.ambience=true;closeOverlays();renderPhone(false);""');
  ok('[packs] after the consent on Wi-Fi the offer shows once (Not now, a real click: never again); on mobile data Download (a real click) waits for Wi-Fi; Wi-Fi again: on your phone; Remove; a budget under the pack warns on 5.5; Sound of the place Off (a real click) silences the walk',
    of1 && !of2 && pw.st === 'waiting' && /Waiting for Wi-Fi/.test(pw.row) && pd.st === 'done' && /On your phone/.test(pd.row) && pr === 'none' && /Over budget/.test(warn) && amb0 && amb.v === false && /Sound of the place/.test(amb.why), { of1, of2, pw, pd, pr, warn, amb0, amb });
  tsec('packs');

  // ---------- [a11y] ----------
  await R(base + '""'); await edOpen('words', { w1: true }); await W(300);
  const a1 = await J('(function(){var r=ed.querySelector("[data-a11y]");return{text:r?r.textContent:"",counts:mediaA11yCount(MEDIA_ALT_KINDS,"alt").map(function(c){return c.lang+":"+c.n+"/"+c.of})}})()');
  await R('window.__altPt=D.media.filter(function(r){return r.id==="paco_hero"})[0].alt.pt;D.media.filter(function(r){return r.id==="paco_hero"})[0].alt.pt="";""');
  const a2 = await J('mediaA11yCount(MEDIA_ALT_KINDS,"alt").map(function(c){return c.lang+":"+c.n})');
  await R('D.media.filter(function(r){return r.id==="paco_hero"})[0].alt.pt=window.__altPt;renderEditor();""');
  const goOk = await click('[data-a11ygo]', '#ed '); const a3 = await J('({tab:ui.tab,open:[].map.call(ed.querySelectorAll(\'details[data-fo^="ml:r:"][open]\'),function(d){return d.dataset.fo})})');
  const lab = await J('(function(){var h=compHtml("media",{rec:"media:paco_hero",pic:""});return(h.match(/aria-label="([^"]*)"/)||["",""])[1]})()');
  const enN = +a1.counts[0].split(':')[1].split('/')[0], ptN0 = a2.filter(x => /^pt/.test(x))[0], enN2 = a2.filter(x => /^en/.test(x))[0];
  ok('[a11y] 8.1 › Ready for visitors counts alt text and captions per language (the five written in EN and PT); one emptied in PT counts one less in PT only; Go to (a real click) opens the first missing record in 5.1; the alt text is the Media frame\'s label',
    /pictures with alt text/.test(a1.text) && /sounds and videos with a caption/.test(a1.text) && enN >= 5 && ptN0 && +ptN0.split(':')[1] === enN - 1 && +enN2.split(':')[1] === enN && goOk && a3.tab === 'library' && a3.open.length >= 1 && /palace square/.test(lab), { a1, a2, a3, lab });
  tsec('a11y');

  // ---------- [bar] ----------
  await R(base + '""'); await edOpen('app', { 'n:1.3': true, 'ap:main': true, 'ap:bar': true }); await W(300);
  await click('[data-fo="ap:bar"] [data-set="@D.app.main.bar.fill"][data-v="solid"]', '#ed ');
  const c1 = await J('({cell:scopeCell("D.app.main.bar.fill",{style:"premium",mode:"light"}),dark:scopeCell("D.app.main.bar.fill",{style:"premium",mode:"dark"}),cls:(ph.querySelector(".mn-bar nav")||{}).className||""})');
  await R('setProfile("theme","playful","bar");renderAll(true);""'); const c2 = await J('({v:pv("D.app.main.bar.fill"),cls:(ph.querySelector(".mn-bar nav")||{}).className||""})');
  await R('setProfile("theme","premium","bar");scopeSet("D.app.main.bar.fill","glass",{at:{style:"premium",mode:"light"}});renderAll(true);""');
  await R('P.profile.audience="fun";emit("profileChanged","audience");goScreen("explore",{stop:"closed"});renderPhone(false);""'); await W(300);
  const ord = async () => J('(function(){var x=ph.querySelector(".xp");if(!x)return null;var secs=[].map.call(x.querySelectorAll("[data-xpsec]"),function(e){return e.dataset.xpsec});var h=x.querySelector("[data-xphunt]"),t=x.querySelector("[data-xpsec=tour]");return{secs:secs,g:h&&t?(h.compareDocumentPosition(t)&4?"before":"after"):""}})()');
  const fun = await ord(); await R('P.profile.audience="expert";emit("profileChanged","audience");renderPhone(false);""'); const exp = await ord();
  ok('[bar] 1.3 › Action bar › Fill Solid (a real click) writes the Premium · Light cell only and the main bar turns solid; Playful\'s cell shows Solid; Explore: the games before the tours for Fun, after them for Expert',
    c1.cell === 'solid' && c1.dark !== 'solid' && /fill-solid/.test(c1.cls) && c2.v === 'solid' && fun && exp && fun.g === 'before' && exp.g === 'after', { c1, c2, fun, exp });
  tsec('bar');

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL the test stopped: ' + (e && e.stack || e)); }
  await b.close();
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
