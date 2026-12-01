// test15f (Playwright + the installed Edge, about 3 min): node tests/test15f.js -> PASS/FAIL per check. Round The developer's notes
// (calls 225, 226; _4.11 §1-§3, §8): the Feedback domain and the roles of several phones, through the visitor's and the Editor's controls.
// [plan]     the pure rules (feedback/feedback-plan.js, phone/session-plan.js): the readable message (where, now, proposed, the
//            language, the version), the event schema (a field outside it dropped, an unknown event refused), the variant pick
//            (the same id the same option, both options reached), SUS (all 3: 50; the best: 100), UEQ-S, the visitor's sheet row and
//            its CSV; sessionApplies (a follower that Follows applies the Guide's clock, one that Explores does not, a find always,
//            the Guide never a follower's clock) and the roster;
// [correct]  the console's fb_correct (a block tapped, the form sent, the readable message), and Add something by real clicks and
//            keys: the outbox holds an addition, its "To add";
// [learn]    the card's foot: Learn more's three links, a real click opens one (recorded); 3.3.7 › Learn more › + Add a link adds a
//            link, one Undo step takes it away;
// [learnblock] (decision pass, call 229 (3)) 3.3.7's + Add block › Learn more (a real click) puts the block on the place's card; placed
//            mid-card (its section Stories) it draws the place's three links, a real click on one opens it, the card's foot keeps no
//            link (none said twice); 4.3's Look Chips draws them as three chips;
// [consent]  after Start the consent shows (non-modal); No thanks: a card opened sends nothing; Yes: an anonymous id and the card's
//            open event in the schema;
// [study]    the console's fb_study (study mode, the variant on every event, the stars, SUS 75, UEQ-S 2 / 2, the study's row); the
//            variant Outlines turns a place's presence to its region, Markers to its point;
// [editor]   App › 1.7 Feedback by a real click on the App tab: its rows; Study mode On by a real click writes it; Undo brings it back;
// [roles]    the Guide (this page) with a follower (#phone2) and the big screen (#display): the follower and the screen follow the
//            Guide's years and its scene; the follower's Explore (a real click in its frame) keeps its own years while the Guide moves;
//            Back to the guide re-joins; the Guide's roster counts them; the screen's band names the scene.
// MUTATE=1 (or a list: plan, correct, learnblock, consent, study, roles): the schema keeps every field; Send writes nothing; the Learn
// more block draws nothing; the metrics ignore the consent; no SUS score; the Guide sends no role (every phone applies every message).
// Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['plan', 'correct', 'learnblock', 'consent', 'study', 'roles'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required', '--disable-accelerated-2d-canvas'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15f")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";emit("profileChanged","audience");if(G.scene)sceneEnd("aborted");goScreen("main",{stop:"closed"});renderPhone(false);';
  if (MUT.includes('plan')) await R('fbEvent=function(b,e){return Object.assign({},b,e)};""');
  if (MUT.includes('correct')) await R('fbFormSend=function(){return null};""');
  if (MUT.includes('learnblock')) await R('KPREV.learn_more=function(){return""};""');
  if (MUT.includes('consent')) await R('fbLog=(function(f){return function(ev,ft,w,ms){var c=P.fb.consent;P.fb.consent="yes";try{return f(ev,ft,w,ms)}finally{P.fb.consent=c}}})(fbLog);""');
  if (MUT.includes('study')) await R('susScore=function(){return null};""');
  if (MUT.includes('roles')) await R('spRole=function(){return""};""');
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 120000))]);

  // ---------- [plan] ----------
  const pl = await J(`(function(){var m=fbMessageText({kind:"correction",place:"The Ribeira Palace",block:"Quick facts",field:"Facts",now:"1511",proposed:"1505",lang:"en",app:"Lab 0.98"}),
    e=fbEvent({id:"v-a",session:"s-1",aud:"fun",look:"playful · dark",name:"Ana",typed:"hello"},{ev:"open",feature:"card",what:"ribeira_palace"}),bad=fbEvent({id:"v-a"},{ev:"chat"}),
    x={id:"x_presence",options:["point","region"]},picks={};for(var i=0;i<40;i++)picks[fbPick("v-"+i,x)]=1;
    var row=fbSheetRow([fbEvent({id:"v-a",session:"s"},{ev:"open",feature:"card"}),Object.assign(fbEvent({id:"v-a",session:"s",variant:{x_presence:"region"}},{ev:"answer",feature:"sus",what:"75"}),{t:"2026-11-30T10:00:00Z"})]),
    me=function(r,mo){return{role:r,mode:mo}};
    return{body:m.body,fields:Object.keys(e).sort(),bad:bad,same:fbPick("v-a",x)===fbPick("v-a",x),both:Object.keys(picks).sort(),sus3:susScore([3,3,3,3,3,3,3,3,3,3]),susBest:susScore([5,1,5,1,5,1,5,1,5,1]),susBad:susScore([1,2]),
      ueq:ueqsScore([7,7,7,7,1,1,1,1]),row:row,csv:fbCsv([row]).split("\\n").length,
      ap:[sessionApplies(me("follower","follow"),{kind:"clock",role:"guide"}),sessionApplies(me("follower","explore"),{kind:"clock",role:"guide"}),sessionApplies(me("follower","explore"),{kind:"event",what:"find",role:"follower"}),
        sessionApplies(me("guide"),{kind:"clock",role:"follower"}),sessionApplies(me("display"),{kind:"event",what:"scene",role:"guide"}),sessionApplies(me(""),{kind:"clock"}),sessionApplies(me("guide"),{kind:"mode",role:"follower",mode:"explore"})],
      roster:sessionRoster({a:{role:"follower",mode:"explore"},b:{role:"follower"},c:{role:"display"}})}})()`);
  ok('[plan] the message is readable (where, now, proposed, the language, the version, apply by hand)', /Where: The Ribeira Palace › Quick facts › Facts/.test(pl.body) && /Now: “1511”/.test(pl.body) && /Proposed: “1505”/.test(pl.body) && /Language: en · App: Lab 0.98/.test(pl.body) && /by hand in the POI Editor/.test(pl.body), pl.body);
  ok('[plan] the event keeps its schema only (no name, no words typed); an unknown event is refused', pl.fields.join() === 'app,aud,ev,feature,id,look,session,v,what' && pl.bad === null, pl);
  ok('[plan] the variant: the same id the same option, both options reached over 40 ids', pl.same && pl.both.join() === 'point,region', pl.both);
  ok('[plan] SUS 50 for all 3, 100 for the best, null when incomplete; UEQ-S pragmatic 3, hedonic -3', pl.sus3 === 50 && pl.susBest === 100 && pl.susBad === null && pl.ueq.pragmatic === 3 && pl.ueq.hedonic === -3, pl);
  ok('[plan] the visitor\'s sheet row (opened 1, the variant, the SUS) and its CSV (a header and a row)', pl.row.opened === 1 && pl.row.variant === 'x_presence=region' && pl.row.sus === '75' && pl.csv === 2, pl.row);
  ok('[plan] sessionApplies: Follow yes, Explore no, a find always, the Guide never a follower\'s clock, the screen the Guide\'s scene, no roles all, the Guide a mode; the roster', pl.ap.join() === 'true,false,true,false,true,true,true' && pl.roster.following === 1 && pl.roster.exploring === 1 && pl.roster.screens === 1, pl.ap);

  // ---------- [correct] ----------
  await R(base + '""');
  const c1 = await scene('fb_correct'); ok('[correct] fb_correct: a block tapped, the form sent, the readable message', c1 && c1.ok, c1);
  await R(base + 'fbDemoCard();""'); await W(800);
  const n0 = await J('LAB.outbox.length');
  await p.click('[data-fbfoot="add"]'); await W(400); await p.click('.fb-form [data-fbtext="text"]'); await p.keyboard.type('The palace had a theatre, the Opera do Tejo.'); await p.click('[data-fbform="send"]'); await W(400);
  const add = await J('LAB.outbox.slice(' + n0 + ').map(function(r){return{kind:r.kind,body:r.body.body,f:r.body.fields&&r.body.fields.kind}})');
  ok('[correct] Add something by real clicks and keys: an addition in the outbox, its "To add"', add.length === 1 && add[0].f === 'addition' && /To add: “The palace had a theatre/.test(add[0].body), add);

  // ---------- [learn] ----------
  await R(base + 'fbDemoCard();ui.fbx.dry=true;ui.fbx.opened=[];""'); await W(800);
  const links = await J('[].map.call(ph.querySelectorAll("[data-fblink]"),function(x){return x.textContent})');
  await p.click('[data-fblink="1"]'); await W(300);
  const opened = await J('ui.fbx.opened.slice()');
  ok('[learn] Learn more: three links at the card\'s foot; a real click opens the museum\'s', links.length === 3 && opened.length === 1 && /museudelisboa/.test(opened[0]), { links, opened });
  await p.click('.utab[data-tab="places"]'); await W(600);
  await R('var p0=placeById("arched_gate");ui.m.place=p0.id;ui.op["poi:"+p0.id]=true;ui.op["pl:learnmore"]=true;edGoNode("3.3.7");ui.m.place=p0.id;ui.op["poi:"+p0.id]=true;ui.op["pl:learnmore"]=true;renderEditor();var f=ed.querySelector("[data-fblmadd]");if(f)f.scrollIntoView({block:"center"});""'); await W(900);
  const nL = await J('(placeById("arched_gate").learnMore||[]).length');
  const addBtn = await p.$('[data-fblmadd]'); if (addBtn) { await addBtn.click(); await W(500); }
  const nL2 = await J('(placeById("arched_gate").learnMore||[]).length'); await R('undo();renderAll(true);""'); await W(400);
  const nL3 = await J('(placeById("arched_gate").learnMore||[]).length');
  ok('[learn] 3.3.7 › Learn more of the Arched gate (none yet) › + Add a link (a real click) adds a link; one Undo step takes it away', !!addBtn && nL2 === nL + 1 && nL3 === nL, { found: !!addBtn, nL, nL2, nL3 });

  // ---------- [learnblock] ----------
  await R(base + 'D.poi.card=D.poi.card.filter(function(b){return b.kind!=="learn_more"});fbDemoCard();ui.fbx.dry=true;ui.fbx.opened=[];edGoNode("3.3.7");ui.op.mcard=true;renderEditor();var f=ed.querySelector(\'[data-fo="mcard"] [data-cadd="learn_more"]\');if(f)f.scrollIntoView({block:"center"});""'); await W(800);
  const lmAdd = await p.$('[data-fo="mcard"] [data-cadd="learn_more"]'); if (lmAdd) { await lmAdd.click(); await W(600); }
  const lmb = await J('(function(){var b=D.poi.card.filter(function(x){return x.kind==="learn_more"})[0];if(!b)return null;b.grp="stories";fbDemoCard();var e=scr.querySelector(\'[data-ref="b:\'+b.id+\'"]\'),items=[].map.call(scr.querySelectorAll(".item[data-ref]"),function(x){return x.dataset.ref});if(e)e.scrollIntoView({block:"center"});var ft=ph.querySelector(".fb-foot");return{id:b.id,rows:e?e.querySelectorAll(".ts-row[data-fblink]").length:0,at:items.indexOf("b:"+b.id),n:items.length,foot:ft?ft.querySelectorAll("[data-fblink]").length:0}})()');
  if (lmb && lmb.rows) { await p.click('[data-ref="b:' + lmb.id + '"] [data-fblink="1"]'); await W(300); }
  const lmOpened = await J('ui.fbx.opened.slice()');
  const lmChips = await J('(function(){D.card.blockDefs.learn_more.o.look="chips";renderAll(false);var b=D.poi.card.filter(function(x){return x.kind==="learn_more"})[0],e=b&&scr.querySelector(\'[data-ref="b:\'+b.id+\'"]\');var n=e?e.querySelectorAll(".ts-chip[data-fblink]").length:0;D.card.blockDefs.learn_more.o.look="rows";D.poi.card=D.poi.card.filter(function(x){return x.kind!=="learn_more"});ui.fbx.dry=false;renderAll(true);return n})()');
  ok('[learnblock] 3.3.7 › + Add block › Learn more (a real click): mid-card it draws the place\'s three links, a real click opens one; the foot keeps none; Chips: three chips',
    !!lmAdd && !!lmb && lmb.rows === 3 && lmb.at > 0 && lmb.at < lmb.n - 1 && lmb.foot === 0 && lmOpened.length === 1 && /museudelisboa/.test(lmOpened[0]) && lmChips === 3, { found: !!lmAdd, lmb, lmOpened, lmChips });

  // ---------- [consent] ----------
  await R(base + 'P.fb={consent:null,id:"",session:"",variant:{},asked:{},open:{}};emit("start.done");""'); await W(500);
  const shown = await J('!!ph.querySelector(".fb-consent")');
  const cw = await J('["fb_consent_line","fb_consent_study"].map(function(k){var w=D.words.tx[k];return[/crash report/.test(w.en)&&/AI service/.test(w.en),/relatório de erro/.test(w.pt)&&/serviço de IA/.test(w.pt)]}).concat([/crash report/.test((ph.querySelector(".fb-consent")||{}).textContent||"")])');
  ok('[consent] its words (EN and PT, the line and the study\'s) name the crash reports (one yes for both) and that Ask\'s questions go to an AI service; the panel shows them (fix B)', JSON.stringify(cw) === '[[true,true],[true,true],true]', cw);
  await p.click('[data-fbconsent="no"]'); await W(300);
  const m0 = await J('LAB.outbox.length'); await R('pointOpen("painting");emit("card.opened","t");""'); await W(300); const m1 = await J('LAB.outbox.length');
  ok('[consent] after Start the consent shows; No thanks: a card opened sends nothing', shown && m1 === m0 && await J('P.fb.consent') === 'no', { shown, m0, m1 });
  await R(base + 'P.fb={consent:null,id:"",session:"",variant:{},asked:{},open:{}};fbConsentShow();""'); await W(300); await p.click('[data-fbconsent="yes"]'); await W(300);
  const k0 = await J('LAB.outbox.length'); await R('emit("card.opened","t");""'); await W(200);
  const ev = await J('LAB.outbox.slice(' + k0 + ').map(function(r){return r.body})');
  ok('[consent] Yes: an anonymous id; a card opened sends one event in the schema (open, card, the id)', ev.length === 1 && ev[0].ev === 'open' && ev[0].feature === 'card' && /^v-/.test(ev[0].id) && !('name' in ev[0]), ev);

  // ---------- [study] ----------
  await R(base + '""');
  const st = await scene('fb_study'); ok('[study] fb_study: consent Yes, the variant on every event, the stars, SUS 75, UEQ-S, the study\'s row', st && st.ok, st);
  const pres = await J('(function(){var p0=placeById("ribeira_palace"),keep=JSON.parse(JSON.stringify(P.fb)),e=D.app.feedback.experiments[0].on;D.app.feedback.experiments[0].on=true;P.fb.variant={x_presence:"region"};var a=placePresence(p0);P.fb.variant={x_presence:"point"};var b0=placePresence(p0);P.fb=keep;D.app.feedback.experiments[0].on=e;return[a,b0,p0.world.shapes.length]})()');
  ok('[study] the presence experiment: Outlines shows a place by its region, Markers by its point', pres[0] === 'region' && pres[1] === 'point', pres);

  // ---------- [editor] ----------
  await R(base + '""'); await p.click('.utab[data-tab="app"]'); await W(800);
  await R('ui.op["ap:feedback"]=true;edGoNode("1.7|ap:feedback");renderEditor();var f=ed.querySelector(\'[data-fo="ap:feedback"]\');if(f)f.scrollIntoView({block:"start"});""'); await W(900);
  const rows = await J('[].map.call(ed.querySelectorAll(\'[data-fo="ap:feedback"] .row > label\'),function(l){return l.textContent.trim()}).filter(Boolean)');
  const want = ['Where messages go', 'Suggest a correction · Add something', 'Ask for an opinion', 'Study mode', 'SUS', 'UEQ-S', 'Automatic metrics', 'The event\'s fields', 'The live log'];
  ok('[editor] App › 1.7 Feedback holds its rows in place', want.every(w => rows.some(r => r.indexOf(w) === 0)), rows);
  const was = await J('String(D.app.feedback.study)');
  await p.click('[data-set="@D.app.feedback.study"][data-v="true"]'); await W(400); const now = await J('String(D.app.feedback.study)');
  await R('undo();renderAll(true);""'); await W(300); const back = await J('String(D.app.feedback.study)');
  ok('[editor] Study mode On by a real click; one Undo step brings it back', was === 'false' && now === 'true' && back === 'false', { was, now, back });

  // ---------- [roles] ----------
  await R(base + 'D.app.shared.on=true;D.app.shared.roles="guide";spRepaintBar();""'); await W(300);
  await R('spAddPhone();spAddScreen();""');
  for (let i = 0; i < 60; i++) { if (await J('(function(){var a=document.querySelector(".lab-phone2:not(.lab-screen3)"),b=document.querySelector(".lab-screen3");try{return!!(a&&a.contentWindow.labPhone2&&b&&b.contentWindow.labPhone2)}catch(e){return false}})()')) break; await W(1500); }
  await W(4000);
  const sts = () => J('(function(){var a=document.querySelector(".lab-phone2:not(.lab-screen3)").contentWindow.labPhone2.state(),b=document.querySelector(".lab-screen3").contentWindow.labPhone2.state();return{g:timeState().years,line:(ph.querySelector(".sp-role")||{}).textContent||"",f:a,s:b}})()');
  await R('setTime("years",1,"visitor");var sc=(D.wall.scenes||[])[0];if(sc)sceneShow(sc,wsPlan(sc),{why:"t15f"});""'); await W(3500);
  const led = await sts();
  ok('[roles] the follower and the big screen follow the Guide\'s years and its scene; the screen\'s band names it', led.f.years === 1 && led.s.years === 1 && !!led.f.scene && !!led.s.scene && led.f.role === 'follower' && led.s.role === 'display' && /earthquake/i.test(led.s.line), led);
  const fr = await (await p.$('.lab-phone2:not(.lab-screen3)')).contentFrame();
  await fr.evaluate(() => document.querySelector('[data-sprole="explore"]').click()); await W(1200);
  await R('if(G.scene)sceneEnd("t");setTime("years",2,"visitor");""'); await W(2000);
  const ex = await sts();
  ok('[roles] Explore (its button pressed in the follower\'s frame): it keeps its own years while the Guide moves; the Guide\'s roster counts it', ex.f.mode === 'explore' && ex.f.years === 1 && ex.s.years === 2 && /1 exploring/.test(ex.line), ex);
  await fr.evaluate(() => document.querySelector('[data-sprole="follow"]').click()); await W(2000);
  const bk = await sts();
  ok('[roles] Back to the guide re-joins at the Guide\'s years, its scene ended; the roster counts it following', bk.f.mode === 'follow' && bk.f.years === 2 && !bk.f.scene && /1 following/.test(bk.line), bk);
  await R('document.querySelectorAll(".lab-phone2").forEach(function(f){f.remove()});D.app.shared.on=false;D.app.shared.roles="off";""');
  } catch (e) { fails++; console.log('FAIL crashed: ' + (e && e.message || e).split('\n')[0]); }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
