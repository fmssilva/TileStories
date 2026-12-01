// test12q (Node for the rules, then Playwright + the installed Edge): node tests/test12q.js -> PASS/FAIL per check. Rounds P9.1-P9.2
// (calls 110, 111, 113): the wall acts (world/wall-moments.js, world/step-onwall.js, world/wall-scene.js, mascot/expression.js's Gesture
// row, guide/tour.js's line versions, world/tour-scenes.js's scenes), by real mouse clicks on the Lab's phone and Editor. The tour's look
// ([spot] [life] [dock] [flip]) and the tour's last fixes are test12r's (split in round P9.2: each file under 300 s).
// [rules]  (Node) the step's world use: Fun plays every one, Expert only the uses that point at the content, the gate's form passed on;
//          the step's pick (its own, its block's at the start, None, a word of its version, a version not set); a scene's plan: each
//          part at its own seconds per visit length, a part that does not fit dropped (never sped up) and its time taken out (Fun and the
//          region shorter); the river and the fire Expert only, never on the region; the region on a Quick visit and a tier 0-1 phone;
//          Calm's five stills (four without the river) cross-faded, no haptics; Reduce Motion's stills, no haptics unless chosen; the
//          sounds at their parts (Calm low); the minimum age; the shake decays; the build check's problems; a step's word per version
//          and its migration; a kind's fall.
// [onwall] the story's step on the river: the ship at the quay at the word "river" (the step's On the wall row), through the director;
//          as decoration Expert does not see it; the row's At the start by a real click moves it.
// [word]   (call 113 b) the row's word per version by real clicks: a word tapped in Expert · EN and one in Fun · EN (the scope bar's
//          audience by a real click) each kept; a version with none "not set"; the tour plays at Fun's word for a Fun visitor; an older
//          single position migrates to Expert EN's word.
// [quake]  the 1755 step: after its line the notice and the offer with its length; Just tell me (a real click): no scene, the tour on;
//          Show me (a real click, the tour's sound on): the scene takes the wall (Wall Life suspended, Azu serious, the Reconstruction
//          label), the rumble, the cracks, the fall, the river, the fire and the quiet each drawn, each sound played once at its part
//          from its place, haptic pulses, then the rebuilding line, the tour on; lowered it goes on in the rest view; Skip: the
//          rebuilding still follows (in Fun's run, muted: every sound silent and why); Fun on a Quick visit (the region, the gentle
//          version, no river, no fire, its gaiola placeholder); Calm (four stills, one an act, no pulses); Reduce Motion on a tier 1 phone (the
//          region, four stills, no pulses).
// [lines]  the line registry lists the look-back lines (left and right for every place a tour plays on: round P10.0, the five with a card), the scene's notice, offer (each visit's length), quiet and rebuilding lines
//          for each audience, and the tile's ask, EN and PT.
// [editor] the rows at their nodes: 1.5 During a tour, 3.1 the scene's foldout (For this visit, each part's seconds per length, each
//          sound's clip and volume), 3.3.5 Points at the content, 3.3.8 a step's On the wall with its versions; each declares its demo;
//          the console's tw_quake and tw_quake_calm are [quake]'s runs; tw_onwall and tw_word run in test12r's [scenes] (time).
// MUTATE=1 (or a list: rules, onwall, word, quake, parts, sound): Expert sees decoration; a step's moment never fires; one word for
//   every version; Show me never plays; the river and the fire never drawn; the sounds never play.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path'), vm = require('vm');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['rules', 'onwall', 'word', 'quake', 'parts', 'sound'] : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now();

  // ---------- [rules] (Node: the file as the page runs it) ----------
  const cx = { Math, Infinity, D: { wall: {} } }; vm.createContext(cx);
  ['world/wall-moments.js', 'world/tour-stage.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(__dirname, '..', 'src', f), 'utf8'), cx));
  const run = s => vm.runInContext(s, cx);
  if (MUT.includes('rules')) { run('worldUsePlays=function(u,c){return{play:!!u,form:c.form,why:""}}'); console.log('MUTATION: Expert sees decoration'); }
  if (MUT.includes('word')) { run('var _smo=stepMomentOf;stepMomentOf=function(a,w,v){var k=w&&Object.keys(w)[0];return _smo(a,w,k)}'); console.log('MUTATION: one word for every version (the rule)'); }
  const r1 = run('[worldUsePlays({points:false},{aud:"fun",form:"full"}).play,worldUsePlays({points:false},{aud:"expert",form:"full"}).play,worldUsePlays({points:true},{aud:"expert",form:"calm"}).form,worldUsePlays(null,{aud:"fun"}).play]');
  ok('[rules] Fun plays every use, Expert only one that points at the content, in the gate\'s form', JSON.stringify(r1) === JSON.stringify([true, false, 'calm', false]), r1);
  const r2 = run('var U=[{id:"a",placement:{block:"b1"}},{id:"b"}];[stepWorldPick({onWall:"b",onWallAt:"word",onWallWord:{"en|expert":3}},U,"b1","en|expert"),stepWorldPick({},U,"b1"),stepWorldPick({onWall:"auto"},U,"b2"),stepWorldPick({onWall:"none"},U,"b1"),stepWorldPick({onWall:"b",onWallAt:"end"},U,""),stepWorldPick({onWall:"b",onWallAt:"word",onWallWord:{"en|expert":3}},U,"b1","en|fun")].map(function(k){return[k.id,k.at,k.word,k.from]})');
  ok('[rules] a step\'s pick: its own (at its version\'s word; a version not set at the start), else its block\'s use at the start, None plays nothing', JSON.stringify(r2) === JSON.stringify([['b', 'word', 3, 'step'], ['a', 'start', -1, 'block'], ['', 'start', -1, 'none'], ['', 'start', -1, 'none'], ['b', 'end', -1, 'step'], ['b', 'start', -1, 'step']]), r2);
  const r3 = run('var S0=D.wall.scenes[0],c=function(o){return Object.assign({aud:"expert",len:"classic",reduce:false,calm:false,tier:2,ageMin:12,haptics:true,rmHaptics:false,fade_s:0.2,cross_s:1.5},o)};' +
    '[scenePlan(S0,c({})),scenePlan(S0,c({aud:"fun",ageMin:7,len:"quick"})),scenePlan(S0,c({len:"deep",tier:1})),scenePlan(S0,c({calm:true})),scenePlan(S0,c({reduce:true})),scenePlan(S0,c({reduce:true,rmHaptics:true})),scenePlan(S0,c({ageMin:5}))].map(function(p){return[p.offer,p.scope,p.len_s,p.version,p.form,p.stills.length,p.fade_s,p.haptics,p.shake_mm,p.dust,p.falling]})');
  ok('[rules] a scene\'s plan: Expert 40 s on the wall (4 mm, dust); Fun Quick 20 s on the region (2 mm, tiles falling); Deep on a tier 1 phone the region, its water and fire dropped and their time taken out (34 s); Calm five stills cross-faded, no haptics; Reduce Motion stills with 0.2 s fades, haptics only when chosen; under its minimum age not offered',
    JSON.stringify(r3) === JSON.stringify([[true, 'wall', 40, 'expert', 'full', 0, 0, true, 4, true, false], [true, 'region', 20, 'fun', 'full', 0, 0, true, 2, false, true], [true, 'region', 34, 'expert', 'full', 0, 0, true, 4, true, false],
      [true, 'wall', 40, 'expert', 'calm', 5, 1.5, false, 0, false, false], [true, 'wall', 40, 'expert', 'reduced', 5, 0.2, false, 0, false, false], [true, 'wall', 40, 'expert', 'reduced', 5, 0.2, true, 0, false, false], [false, 'wall', 40, 'expert', 'full', 0, 0, true, 4, true, false]]), r3);
  // the parts per length: their own seconds, the ones that do not fit dropped and their time taken out; the sounds at their parts
  const r7 = run('var S=D.wall.scenes[0],pk=function(o){var p=scenePlan(S,Object.assign({aud:"expert",len:"classic",tier:2,haptics:true},o));return[p.len_s,p.parts.map(function(x){return x.key+" "+x.t0+"-"+x.t1}).join(", "),p.dropped.map(function(x){return x.key}).join(","),p.sounds.map(function(x){return x.key+"@"+x.t+"x"+x.vol}).join(","),p.stills.map(function(x){return x.key}).join(",")]};' +
    '[pk({}),pk({aud:"fun"}),pk({len:"deep"}),pk({len:"quick"}),pk({calm:true,len:"quick"})]');
  ok('[rules] the parts per visit length: Classic Expert all six at their seconds, each sound at its part; Fun no river, no fire, the quiet sooner (24 s); Deep 60 s; Quick 20 s on the region without water or fire; Calm on Quick four stills, its sounds at 40 %',
    r7[0][0] === 40 && r7[0][1] === 'rumble 0-8, cracks 2-14, fall 6-14, river 12-26, fire 18-32, quiet 30-40' && r7[0][2] === '' && r7[0][3] === 'rumble@0x1,cracks@2x0.55,tiles@6x0.8,dust@14x0.7,bell@30x0.6,rebuild@-1x0.7' &&
    r7[1][0] === 24 && r7[1][1] === 'rumble 0-8, cracks 2-14, fall 6-14, quiet 14-24' && r7[1][2] === 'river,fire' && r7[2][0] === 60 && /river 16-36, fire 24-46, quiet 44-60/.test(r7[2][1]) &&
    r7[3][0] === 20 && r7[3][2] === 'river,fire' && r7[4][4] === 'before,cracks,ash,rebuilt' && /rumble@0x0.4/.test(r7[4][3]), r7);
  // a step's word per version, and the migration of today's single position
  const r8 = run('var st={onWallAt:"word:16",gestureAt:"word:4"},m1=stepMomentMigrate(st,"onWallAt","onWallWord",null,"en|expert"),m2=stepMomentMigrate(st,"gestureAt","gestureWord","pt|fun","en|expert"),m3=stepMomentMigrate(st,"onWallAt","onWallWord",null,"en|expert");' +
    '[m1,m2,m3,JSON.stringify(st),stepMomentOf("word",st.onWallWord,"en|expert").word,stepMomentOf("word",st.onWallWord,"en|fun").unset,stepMomentOf("word",st.onWallWord,"en|fun").at,stepMomentOf("end",null,"en|fun").at]');
  ok('[rules] a word per version of the line: today\'s single position becomes Expert EN\'s word (or the version it was tapped in), once; a version without its own word is not set and plays at the start',
    JSON.stringify(r8) === JSON.stringify([true, true, false, '{"onWallAt":"word","gestureAt":"word","onWallWord":{"en|expert":16},"gestureWord":{"pt|fun":4}}', 16, true, 'start', 'end']), r8);
  const r4 = run('var p=scenePlan(D.wall.scenes[0],{aud:"expert",len:"classic",tier:2,haptics:true});[sceneShakeAt(p,0.5).k>0.8,sceneShakeAt(p,7.9).k<0.01,sceneShakeAt(p,8.1).k,scenePartAt(p,1),scenePartAt(p,4),scenePartAt(p,10),scenePartAt(p,15),scenePartAt(p,27),scenePartAt(p,35)]');
  ok('[rules] the shake decays from its strongest to nothing over the rumble; the parts in their order', JSON.stringify(r4) === JSON.stringify([true, true, 0, 'rumble', 'cracks', 'fall', 'river', 'fire', 'quiet']), r4);
  const r5 = run('var S1=JSON.parse(JSON.stringify(D.wall.scenes[0])),C={none:0,light:1,medium:2,heavy:4};var a=sceneProblems([S1],15,C).length;delete S1.parts[1].calm;S1.parts[4].flash_hz=3;S1.parts[3].at.classic=[12,20];S1.stills.push({key:"x",part:""});S1.sounds[1].part="nope";var b=sceneProblems([S1],3,C);[a,b.length,b.join(" | ").slice(0,400)]');
  ok('[rules] the build check: the shipped scene clean; a part with no Calm form, 3 flashes a second, a time under its shortest, six stills, a sound with no part, a cost over the budget each a problem', r5[0] === 0 && r5[1] === 6, r5);
  const r6 = run('[tourStageResolve("",{def:"out",allow:["balloon"],fall:"balloon"},function(){return false},false).stage,tourStageResolve("",{def:"out",allow:["balloon"],fall:"balloon"},function(){return true},true).stage]');
  ok('[rules] the flip card\'s tile with no Tile marked falls to the balloon (its kind\'s fall); Reduce Motion takes Out of the wall to On the wall', JSON.stringify(r6) === JSON.stringify(['balloon', 'wall']), r6);

  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(1200);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  // waits end on a state, never on a fixed time (the Architect's machine is slower): polled each 150 ms
  const until = async (cond, ms) => { const t0 = Date.now(); while (Date.now() - t0 < (ms || 30000)) { if (await R('!!(' + cond + ')')) return true; await W(150); } return false; };
  await R('D.app.comfort.phoneUp=900;P.guide.mute=true;""');
  if (MUT.includes('onwall')) { await R('sowFire=function(s){if(s)s.fired=true};""'); console.log('MUTATION: a step\'s moment never fires'); }
  if (MUT.includes('word')) { await R('var _smo=stepMomentOf;stepMomentOf=function(a,w,v){var k=w&&Object.keys(w)[0];return _smo(a,w,k)};""'); console.log('MUTATION: one word for every version (the page)'); }
  if (MUT.includes('parts')) { await R('wsRiverDraw=function(){};wsFireDraw=function(){};""'); console.log('MUTATION: the river and the fire never drawn'); }
  if (MUT.includes('sound')) { await R('wsSndPlay=function(s,q){var r={key:q.key,t:s.t,played:false,why:"mutated"};s.snd.push(r);return r};""'); console.log('MUTATION: the sounds never play'); }
  if (MUT.includes('quake')) { await R('var _wc=wsChoose;wsChoose=function(c,w){if(c==="show")return;_wc(c,w)};""'); console.log('MUTATION: Show me never plays'); }
  const at = async (x, y) => { const r = await J('(function(){var q=ph.getBoundingClientRect();return[q.left,q.top,q.width/ph.offsetWidth]})()'); return [r[0] + x * r[2], r[1] + y * r[2]]; };
  const clickSel = async (sel, root) => { const c = await J(`(function(){var e=${root || 'ph'}.querySelector('${sel}');if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"center"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true; };
  const drag = async (dx, steps) => { await R('window.scrollTo(0,0);""'); const [x, y] = await at(195, 280), q = (await at(1, 0))[0] - (await at(0, 0))[0], n = steps || 8; await p.mouse.move(x, y); await p.mouse.down(); for (let i = 1; i <= n; i++) await p.mouse.move(x + dx * q * i / n, y); await p.mouse.move(x + dx * q, y); await p.mouse.up(); };
  const start = async () => {
    await R('window.scrollTo(0,0);twSetup();D.app.comfort.phoneUp=900;""'); await W(900);
    const P = await J('(function(){var q=twPlace(),P=worldToScreen(q.pos.x,q.pos.y);return[P.x,P.y]})()'); const [x, y] = await at(P[0], P[1]); await p.mouse.click(x, y);
    await until('ph.querySelector(\'.tapc [data-tapact="tour"]\')', 8000); const t = await clickSel('.tapc [data-tapact="tour"]');
    await until('ui.wt&&ui.wt.ballBox&&G.on', 15000); await W(400); return t;
  };
  const step = async id => { await R(`twStep("${id}");""`); };
  const box = sel => J(`(function(){var e=ph.querySelector('${sel}');if(!e||!e.getClientRects().length)return null;var r=phRect(e);return{l:r.l,t:r.t,r:r.l+r.w,b:r.t+r.h}})()`);
  const hit = (a, c) => !!a && !!c && a.l < c.r && c.l < a.r && a.t < c.b && c.t < a.b;
  const restart = async () => { await R('if(G.on)stopTour();wtEnd();if(overlayOn("howknow"))howKnowClose();window.scrollTo(0,0);""'); const r = await R('Promise.resolve((function(){twSetup();D.app.comfort.phoneUp=900;return twStart()})())'); await until('ui.wt&&ui.wt.ballBox&&G.on', 15000); return r; };
  const put = () => R('if(G.on)stopTour();wtEnd();twMotion("");P.profile.audience="expert";P.profile.length="classic";emit("profileChanged","audience");LAB.deviceTier=2;LAB.lowered=false;D.app.effectPolicy.tour="dim";""');

  // ---------- [onwall] the ship at "river" ----------
  await restart();
  await R('P.profile.audience="expert";emit("profileChanged","audience");""'); const t0 = await R('performance.now()'); await step('g4');
  const fired = await until(`G.sowLast&&G.sowLast.step==="g4"&&G.sowLast.at>${t0}`, 25000);
  const o1 = await J('({last:G.sowLast,word:(G.words[16]||{}).w,run:(lifeNow().filter(function(x){return x.id==="rp2"})[0]||{}).run,log:G.sow&&G.sow.log})');
  ok('[onwall] the story\'s step: at the word "river" of its line the ship plays at the quay (the step\'s On the wall row), through the director', fired && /river/.test(o1.last.why) && o1.word && /river/.test(o1.word) && o1.run >= 0, o1);
  await R('twPlace().world.onWall[1].points=false;""'); const t0b = await R('performance.now()'); await step('g4');
  const skipped = await until(`G.sow&&G.sow.id==="g4"&&G.sow.log.length>0`, 25000); const o2 = await J('G.sow&&G.sow.log');
  ok('[onwall] the same use as decoration: Expert does not see it (the mark\'s reason)', skipped && o2[0].act === 'skip' && /point at the content/.test(o2[0].why), o2);
  await R('twPlace().world.onWall[1].points=true;""');
  // the row: Places › the POI › Guide script › the step's On the wall, At the start by a real click
  await R('ui.tab="places";ui.sel.gstep="g4";ui.op.m3=true;ui.op["gs:g4"]=true;renderEditor();""'); await W(400);
  const j4 = await R('(ui.fullSteps||D.tour.guideSteps).findIndex(function(s){return s.id==="g4"})');
  const pathRoot = await R('ui.fullSteps?"ui.fullSteps":"D.tour.guideSteps"');
  const clicked = await clickSel(`[data-set="@${pathRoot}.${j4}.onWallAt"][data-v="start"]`, 'ed');
  const o3 = await J(`(ui.fullSteps||D.tour.guideSteps)[${j4}].onWallAt`);
  ok('[onwall] Places › the POI › Guide script › the step\'s On the wall row: At the start, by a real click, sets the step\'s moment', clicked && o3 === 'start', { clicked, o3 });
  await R(`(ui.fullSteps||D.tour.guideSteps)[${j4}].onWallAt="word";""`);

  // ---------- [word] a word per version (call 113 b) ----------
  // the row in the version shown: Expert · EN, a real click on "castle"; the scope bar's Fun by a real click, then "palace"
  const keepW = await J(`(ui.fullSteps||D.tour.guideSteps)[${j4}].onWallWord`);
  const wordBtn = async re => J(`(function(){var f=ed.querySelector('[data-fo="gs:g4"]');var b=f&&[].filter.call(f.querySelectorAll('[data-set^="@${pathRoot}.${j4}.onWallWord."]'),function(x){return ${re}.test(x.textContent)})[0];if(!b)return null;b.scrollIntoView({block:"center"});var q=b.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2,b.dataset.set]})()`);
  await R('ui.tab="places";ui.level=9;ui.sel.gstep="g4";ui.op.m3=true;ui.op["gs:g4"]=true;renderEditor();""'); await W(300);
  const wb1 = await wordBtn('/^castle$/'); if (wb1) await p.mouse.click(wb1[0], wb1[1]); await W(300);
  const fb = await J('(function(){var b=document.querySelector(\'#pbar [data-pf="audience|fun"]\');if(!b)return null;b.scrollIntoView({block:"center"});var q=b.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()');
  if (fb) await p.mouse.click(fb[0], fb[1]); await W(400); await R('ui.op["gs:g4"]=true;renderEditor();""'); await W(300);
  const wb2 = await wordBtn('/^palace$/'); if (wb2) await p.mouse.click(wb2[0], wb2[1]); await W(300);
  const w1 = await J(`(function(){var st=(ui.fullSteps||D.tour.guideSteps)[${j4}],v=ed.querySelector('[data-fo="gs:g4"] [data-stgvers="onWallWord"]');return{w:st.onWallWord,aud:P.profile.audience,vers:v?v.textContent:""}})()`);
  ok('[word] the step\'s On the wall row keeps a word per version: "castle" tapped in Expert · EN, the scope bar\'s Fun by a real click, "palace" tapped in Fun · EN; the Portuguese ones kept; the row lists each',
    !!wb1 && !!fb && !!wb2 && w1.aud === 'fun' && +w1.w['en|expert'] === 9 && +w1.w['en|fun'] === 18 && +w1.w['pt|expert'] === 17 && +w1.w['pt|fun'] === 24 && /Expert · EN: “castle”/.test(w1.vers) && /Fun · EN: “palace”/.test(w1.vers), { wb1, wb2, w1 });
  // a version with none: not set, the step's start; the tour for a Fun visitor plays at Fun's word
  await R(`delete (ui.fullSteps||D.tour.guideSteps)[${j4}].onWallWord["en|fun"];ui.op["gs:g4"]=true;renderEditor();""`); await W(200);
  const w2 = await J('(function(){var f=ed.querySelector(\'[data-fo="gs:g4"]\');return{vers:(f.querySelector(\'[data-stgvers="onWallWord"]\')||{}).textContent,mark:[].map.call(f.querySelectorAll("[data-expmark]"),function(e){return e.dataset.expmark})}})()');
  await R(`(ui.fullSteps||D.tour.guideSteps)[${j4}].onWallWord["en|fun"]=18;""`);
  const t0w = await R('performance.now()'); await step('g4'); const fw = await until(`G.sowLast&&G.sowLast.step==="g4"&&G.sowLast.at>${t0w}`, 25000); const w3 = await J('G.sowLast');
  ok('[word] Fun · EN with no word says "not set" (it plays at the step\'s start); set again, the Fun visitor\'s tour plays the ship at Fun\'s word ("palace")',
    /Fun · EN: not set/.test(w2.vers) && w2.mark.indexOf('not set') >= 0 && fw && /palace/.test(w3.why), { w2, w3 });
  // the migration: an older single position becomes Expert EN's word
  const w4 = await J(`(function(){var st=(ui.fullSteps||D.tour.guideSteps)[${j4}];st.onWallAt="word:16";delete st.onWallWord;scopeExpandAll();return{at:st.onWallAt,w:st.onWallWord}})()`);
  ok('[word] an older config\'s single position ("word:16") migrates on load to Expert EN\'s word', w4.at === 'word' && JSON.stringify(w4.w) === '{"en|expert":16}', w4);
  await R(`(ui.fullSteps||D.tour.guideSteps)[${j4}].onWallWord=${JSON.stringify(keepW)};P.profile.audience="expert";emit("profileChanged","audience");ui.tab="guide";renderEditor();""`);

  // ---------- [quake] ----------
  const toOffer = async () => { await R('G.sceneLast=null;""'); await step('g7'); return until('G.scene&&G.scene.phase==="offer"&&G.scene.at&&ph.querySelector(\'[data-ws="show"]\')', 40000); };
  const showRun = async speed => { const c = await clickSel('[data-ws="show"]'); await R(`if(G.scene)G.scene.speed=${speed};G.t12q={mid:{}};(function f(){var s=G.scene,m=G.t12q.mid;if(s&&s.phase==="play"){m.suspend=m.suspend||LIFE.suspend;m.mood=azMood();m.top=m.top||!!ph.querySelector(".ws-top .ts-recon");m.gaiola=m.gaiola||!!ph.querySelector(".ws-gaiola");if(s.shake&&s.shake.k>0)m.shook=Math.max(m.shook||0,Math.abs(s.shake.x));if(LAB.lowered&&ph.classList.contains("wt-resting"))m.rested=Math.max(m.rested||0,s.t)}if(s&&s.phase==="lines"&&ph.querySelector(".ws-gaiola"))m.gaiola=true;if(s)requestAnimationFrame(f)})();""`); return c; };
  const sceneDone = async () => { await until('!G.scene', 90000); await until('!G.on||(D.tour.guideSteps[G.i]||{}).id!=="g7"', 8000); return J('({last:G.sceneLast&&{choice:G.sceneLast.choice,seen:G.sceneLast.seen,pulses:G.sceneLast.pulses,said:G.sceneLast.said,skipped:G.sceneLast.skipped,k:G.sceneLast.k,snd:G.sceneLast.snd,plan:{form:G.sceneLast.plan.form,version:G.sceneLast.plan.version,scope:G.sceneLast.plan.scope,len:G.sceneLast.plan.len_s,falling:G.sceneLast.plan.falling,sounds:G.sceneLast.plan.sounds,dropped:G.sceneLast.plan.dropped.map(function(d){return d.key})}},mid:G.t12q&&G.t12q.mid,i:G.i,id:(D.tour.guideSteps[G.i]||{}).id,on:G.on,waiting:G.waiting})'); };
  // each sound of the plan logged once, at its part's time (the clock at 8 times: within 1.2 s), played (or silent, and why)
  const sndAt = (last, played) => (last.plan.sounds || []).length > 0 && last.plan.sounds.every(q => { const r = (last.snd || []).filter(x => x.key === q.key); return r.length === 1 && (q.t < 0 || Math.abs(r[0].t - q.t) <= 1.2) && (played ? r[0].played && r[0].pan >= -1 && r[0].pan <= 1 && r[0].dur > 0 : !r[0].played && /muted/.test(r[0].why)); });
  const q0 = await toOffer();
  const qo = await J('({said:Object.keys(G.scene.said),mood:azMood(),chips:[].map.call(ph.querySelectorAll("[data-ws]"),function(e){return e.textContent}),notice:(ph.querySelector(".ws-notice")||{}).textContent})');
  const qt = await clickSel('[data-ws="tell"]'); const qd = await J('({scene:!!G.scene,last:G.sceneLast&&G.sceneLast.choice})'); await until('G.i!==7||!G.on', 8000);
  ok('[quake] after the 1755 step\'s line: the notice and the offer with its length (Show me / Just tell me), Azu serious; Just tell me (a real click): no scene, the tour goes on',
    q0 && qo.said.length === 2 && /1755/.test(qo.said[0]) && /74 seconds/.test(qo.said[1]) && qo.chips.length === 2 && qo.mood === 'serious' && qt && !qd.scene && qd.last === 'tell' && (await R('G.i!==7')), { qo, qd });
  // the Show me run with the tour's sound on (the scene's sounds play; Azu's lines are said)
  await R('P.guide.mute=false;""');
  const q1 = await toOffer(); await showRun(8);
  await until('G.scene&&G.scene.phase==="play"&&G.scene.t>3', 20000); await R('document.querySelector(\'[data-pt="lower"]\').click();""');
  await until('G.scene&&G.t12q.mid.rested>0&&G.scene.t>G.t12q.mid.rested+2', 20000); await R('document.querySelector(\'[data-pt="lower"]\').click();""');
  const qe = await sceneDone(); await R('P.guide.mute=true;""');
  ok('[quake] Show me (a real click): the scene takes the wall (Wall Life suspended, Azu serious, the Reconstruction label), the wall shakes a few mm, haptic pulses, the quiet and the rebuilding lines; lowered it goes on in the rest view; then the tour goes on',
    q1 && qe.last && qe.last.choice === 'show' && qe.last.pulses > 0 && qe.last.said.length >= 4 && !!qe.mid.suspend && qe.mid.mood === 'serious' && qe.mid.top && qe.mid.shook > 0 && qe.mid.shook <= 4 && qe.mid.rested > 0 && qe.id !== 'g7', qe);
  ok('[quake] the six parts in their order, each drawn on the wall (the cracks, the palace\'s fall, the river over the quay, the fire\'s glow, the ash: each reached its end)',
    !!qe.last && JSON.stringify(qe.last.seen) === JSON.stringify(['rumble', 'cracks', 'fall', 'river', 'fire', 'quiet']) && ['cracks', 'fall', 'river', 'fire', 'ash'].every(k => (qe.last.k || {})[k] > 0.9), { seen: qe.last && qe.last.seen, k: qe.last && qe.last.k });
  ok('[quake] the tour\'s sound on: each of the six sounds played once at its part, from where it happens (its pan), the rebuilding\'s chord at the rebuilding line', !!qe.last && sndAt(qe.last, true), qe.last && qe.last.snd);
  // Fun on a Quick visit (the region, the gentle version), skipped by a real click once its tiles fall: the rebuilding line still
  // follows, with the gaiola's placeholder
  await R('stopTour();wtEnd();P.profile.audience="fun";P.profile.length="quick";emit("profileChanged","audience");""'); await restart();
  const q3 = await toOffer(); await showRun(8); await until('G.scene&&G.scene.phase==="play"&&G.scene.t>9', 20000);
  const sk = await clickSel('[data-ws="skip"]'); const qf = await sceneDone();
  ok('[quake] Skip (a real click): the scene stops and the rebuilding line still follows', q3 && sk && qf.last.skipped && qf.last.said.some(t => /built it all again/.test(t)), { sk, last: qf.last });
  ok('[quake] Fun on a Quick visit: the place\'s region, acts 1-3 in 40 s (round P10.9), the gentle version (tiles falling, 2 mm, no river, no fire), its words, the gaiola\'s labelled placeholder under the rebuilding line',
    q3 && qf.last.plan.version === 'fun' && qf.last.plan.scope === 'region' && qf.last.plan.len === 40 && qf.last.plan.falling && qf.last.plan.dropped.join() === 'river,fire' && qf.mid.shook <= 2 && qf.mid.gaiola && qf.last.said.some(t => /built it all again/.test(t)), qf);
  // muted, skipped at 5 s: the sounds due by then and the chord logged silent with why; none after the skip
  const fs5 = (qf.last.snd || []).map(x => x.key);
  ok('[quake] muted: every sound due is silent and says why (the tour is muted); skipped, the parts\' later sounds never come, the rebuilding\'s chord still cued',
    fs5.length >= 3 && (qf.last.snd || []).every(x => !x.played && /muted/.test(x.why)) && fs5.indexOf('bell') < 0 && fs5.indexOf('dust') < 0 && fs5.indexOf('rebuild') >= 0, qf.last.snd);
  // Calm: the four stills; Reduce Motion on a tier 1 phone: the region, the stills, no pulses
  await R('stopTour();wtEnd();P.profile.audience="expert";P.profile.length="classic";emit("profileChanged","audience");twMotion("calm");""'); await restart();
  const q4 = await toOffer(); await showRun(8); const qc = await sceneDone();
  await R('stopTour();wtEnd();twMotion("reduced");LAB.deviceTier=1;""'); await restart();
  const q5 = await toOffer(); await showRun(8); const qr = await sceneDone();
  ok('[quake] Calm: one still an act (round P10.9: before, the cracks and the fall, the arcades, today), nothing shakes, no pulses; Reduce Motion on a tier 1 phone: the region (no water), the same four stills, no pulses',
    q4 && qc.last.plan.form === 'calm' && JSON.stringify(qc.last.seen) === JSON.stringify(['before', 'cracks', 'arcades', 'today']) && !qc.mid.shook && qc.last.pulses === 0 &&
    q5 && qr.last.plan.form === 'reduced' && qr.last.plan.scope === 'region' && JSON.stringify(qr.last.seen) === JSON.stringify(['before', 'cracks', 'arcades', 'today']) && qr.last.pulses === 0, { calm: qc.last, rm: qr.last });
  await put();

  // ---------- [lines] ----------
  const ln = await J('(function(){var L=voiceLines(),has=function(o,re,l){return L.filter(function(x){return x.owner===o&&x.lang===l&&re.test(x.text)}).length};return["en","pt"].map(function(l){return{places:D.wall.pois.filter(function(p){return p.card&&!p.soon}).length,look:has("world/world-tour",/./,l),offer:has("world/wall-scene",/40|20|60/,l),scene:has("world/wall-scene",/./,l),flip:has("world/world-stage",/./,l)}})})()');
  ok('[lines] the registry: the look-back lines, the scene\'s notice, offer (each visit\'s length, each audience), quiet, rebuilding and the offer\'s two rungs, the tile\'s three lines, EN and PT',
    ln.every(x => x.places === 5 && x.look === 2 * x.places && x.offer >= 6 && x.scene >= 16 && x.flip === 3), ln);

  // ---------- [editor] ----------
  const ed1 = await J('(function(){var out={};[["app","pol:fx"],["places","wall:onwall"]].forEach(function(t){ui.tab=t[0];ui.level=9;ui.op={};ui.op[t[1]]=true;ui.op["wsc:quake1755"]=true;renderEditor();var f=ed.querySelector(\'[data-fo="\'+t[1]+\'"]\');out[t[1]]=f?[].map.call(f.querySelectorAll(".row"),function(r){return r.querySelector("label")?r.querySelector("label").textContent:""}):null});' +
    'ui.tab="places";ui.level=9;ui.op={};ui.op["pl:onwall"]=true;ui.op["pw:rp2"]=true;renderEditor();var f=ed.querySelector(\'[data-fo="pw:rp2"]\');out.use=f?[].map.call(f.querySelectorAll(".row label"),function(l){return l.textContent}):null;' +
    'ui.sel.gstep="g7";ui.op.m3=true;ui.op["gs:g7"]=true;renderEditor();var g=ed.querySelector(\'[data-fo="gs:g7"]\');out.step=g?[].filter.call(g.querySelectorAll(".row"),function(r){var l=r.querySelector("label");return l&&l.textContent==="On the wall"}).map(function(r){return r.textContent.slice(0,160)}):null;return out})()');
  await R('if(G.on)stopTour();wtEnd();D.app.effectPolicy.tour="dim";ui.tab="app";ui.level=9;ui.op={};ui.op["pol:fx"]=true;renderEditor();""'); await W(300);
  const asis = await clickSel('[data-set="@D.app.effectPolicy.tour"][data-v="asis"]', 'ed'); const pol = await R('D.app.effectPolicy.tour'); await R('D.app.effectPolicy.tour="dim";window.scrollTo(0,0);""');
  ok('[editor] App › 1.5 › During a tour: As is, by a real click, sets the policy', asis && pol === 'asis', { asis, pol });
  const keys = ['D.app.effectPolicy.tour','D.wall.scenes.0.scope', 'D.wall.scenes.0.len.quick', 'D.wall.scenes.0.minAge', 'D.wall.scenes.0.haptics.rm', 'D.wall.pois.6.world.onWall.1.points', 'D.tour.guideSteps.4.onWall', 'D.tour.guideSteps.4.onWallAt', 'D.wall.scenes.0.sounds.0.clip', 'D.wall.scenes.0.sounds.0.vol'];
  const noDemo = await J(JSON.stringify(keys) + '.filter(function(k){return!rowDemoOf(k)})');
  ok('[editor] the rows at their nodes: App › 1.5 During a tour; Places › 3.1 the scene (scope, a length per visit, notice, minimum age, haptics, its parts with their forms, Solemn); 3.3.5 Points at the content; 3.3.8 the step\'s On the wall; each declares its demo',
    ed1['pol:fx'] && ed1['pol:fx'].some(t => /During a tour/.test(t)) && ed1['wall:onwall'] && ['Scope', 'Length · Quick', 'Length · Deep', 'Sensitive notice', 'Minimum age', 'Haptics under Reduce Motion', 'Mood', 'For this visit', 'Part · The rumble', 'Part · The palace falls', 'Part · The river', 'Part · The fire', 'Part · The quiet', 'Sound · The rumble', 'Sound · The rebuilding'].every(k => ed1['wall:onwall'].some(t => t.indexOf(k) === 0)) &&
    ed1.use && ed1.use.indexOf('Points at the content') >= 0 && ed1.step && ed1.step.length === 1 && /Scene · The earthquake/.test(ed1.step[0]) && noDemo.length === 0, { ed1, noDemo });
  } catch (e) { ok('the run reached its end (a section stopped: ' + String(e.message).slice(0, 160) + ')', false); }
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? `FAILED ${fails}` : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
