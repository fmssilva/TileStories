// test12q (Node for the rules, then Playwright + the installed Edge): node tests/test12q.js -> PASS/FAIL per check. Round P9.1 (calls
// 110, 111): the wall acts (world/wall-moments.js, world/step-onwall.js, world/wall-scene.js, world/world-tour.js's fixes, world/world.js's
// spotlight, world/wall-life.js's moments and avoidance, world/world-stage.js's flip tile, world/tour-scenes.js's five scenes), by real
// mouse clicks and drags on the Lab's phone (the drag of the wall stands in for moving the phone, world/wall.js).
// [rules]  (Node) the step's world use: Fun plays every one, Expert only the uses that point at the content, the gate's form passed on;
//          the step's pick (its own, its block's at the start, None, a word); a scene's plan: Expert's and Fun's versions, the lengths
//          per visit, the region on a Quick visit and a tier 0-1 phone, Calm's four stills cross-faded and no haptics, Reduce Motion's
//          stills and no haptics unless chosen, the minimum age; the shake decays to nothing; the build check's problems; a kind's fall.
// [spot]   the tour on the wall by real clicks: the wall outside the palace dims (its canvas alpha against As is), the loops outside
//          it pause; the balloon close to the palace (a string's gap), its string seen, on no other place's name; Azu beside it,
//          64-96 pt, never on it; App › 1.5's During a tour: As is by a real click: nothing dims.
// [life]   As is: the tram (the Arched gate's) fades out wherever it would cover the palace or its name.
// [dock]   away by a real drag: the pill with Azu, the place's name and an arrow, inside the screen; the longest phone-up: a tip only.
// [onwall] the story's step on the river: the ship at the quay at the word "river" (the step's On the wall row), through the director;
//          as decoration Expert does not see it; the row's At the start by a real click moves it.
// [quake]  the 1755 step: after its line the notice and the offer with its length; Just tell me (a real click): no scene, the tour on;
//          Show me (a real click): the scene takes the wall (Wall Life suspended, Azu serious, the Reconstruction label), the rumble,
//          the cracks and the quiet, haptic pulses, then the rebuilding line, the tour on; lowered it goes on in the rest view; Skip:
//          the rebuilding still follows (in Fun's run); Fun on a Quick visit (the region, the gentle version, its gaiola placeholder); Calm (the four
//          stills, no pulses); Reduce Motion on a tier 1 phone (the region, the stills, no pulses).
// [flip]   the fun fact's step: a tile of the wall glows by the palace, the line says to tap the tile; a real click turns it, the
//          Request done by the visitor, the fact on its back inside the screen; with no Tile marked: the balloon's Panel.
// [lines]  the line registry lists the look-back lines, the scene's notice, offer (each visit's length), quiet and rebuilding lines
//          for each audience, and the tile's ask, EN and PT.
// [editor] the rows at their nodes: 1.5 During a tour, 3.1 the scene's foldout, 3.3.5 Points at the content, 3.3.8 a step's On the
//          wall; each declares its demo; tw_spot, tw_onwall and tw_flip pass from Ask Azu's console (tw_quake, tw_quake_calm: [quake]'s runs).
// MUTATE=1 (or a list: rules, spot, life, onwall, quake, flip): Expert sees decoration; the spotlight never dims; nothing keeps off the
//   place; a step's moment never fires; Show me never plays; the tile never shows.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path'), vm = require('vm');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['rules', 'spot', 'life', 'onwall', 'quake', 'flip'] : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now();

  // ---------- [rules] (Node: the file as the page runs it) ----------
  const cx = { Math, Infinity, D: { wall: {} } }; vm.createContext(cx);
  ['world/wall-moments.js', 'world/tour-stage.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(__dirname, '..', 'src', f), 'utf8'), cx));
  const run = s => vm.runInContext(s, cx);
  if (MUT.includes('rules')) { run('worldUsePlays=function(u,c){return{play:!!u,form:c.form,why:""}}'); console.log('MUTATION: Expert sees decoration'); }
  const r1 = run('[worldUsePlays({points:false},{aud:"fun",form:"full"}).play,worldUsePlays({points:false},{aud:"expert",form:"full"}).play,worldUsePlays({points:true},{aud:"expert",form:"calm"}).form,worldUsePlays(null,{aud:"fun"}).play]');
  ok('[rules] Fun plays every use, Expert only one that points at the content, in the gate\'s form', JSON.stringify(r1) === JSON.stringify([true, false, 'calm', false]), r1);
  const r2 = run('var U=[{id:"a",placement:{block:"b1"}},{id:"b"}];[stepWorldPick({onWall:"b",onWallAt:"word:3"},U,"b1"),stepWorldPick({},U,"b1"),stepWorldPick({onWall:"auto"},U,"b2"),stepWorldPick({onWall:"none"},U,"b1"),stepWorldPick({onWall:"b",onWallAt:"end"},U,"")].map(function(k){return[k.id,k.at,k.word,k.from]})');
  ok('[rules] a step\'s pick: its own (at a word), else its block\'s use at the start, None plays nothing', JSON.stringify(r2) === JSON.stringify([['b', 'word', 3, 'step'], ['a', 'start', -1, 'block'], ['', 'start', -1, 'none'], ['', 'start', -1, 'none'], ['b', 'end', -1, 'step']]), r2);
  const r3 = run('var S0=D.wall.scenes[0],c=function(o){return Object.assign({aud:"expert",len:"classic",reduce:false,calm:false,tier:2,ageMin:12,haptics:true,rmHaptics:false,fade_s:0.2,cross_s:1.5},o)};' +
    '[scenePlan(S0,c({})),scenePlan(S0,c({aud:"fun",ageMin:7,len:"quick"})),scenePlan(S0,c({len:"deep",tier:1})),scenePlan(S0,c({calm:true})),scenePlan(S0,c({reduce:true})),scenePlan(S0,c({reduce:true,rmHaptics:true})),scenePlan(S0,c({ageMin:5}))].map(function(p){return[p.offer,p.scope,p.len_s,p.version,p.form,p.stills.length,p.fade_s,p.haptics,p.shake_mm,p.dust,p.falling]})');
  ok('[rules] a scene\'s plan: Expert 40 s on the wall (4 mm, dust); Fun Quick 20 s on the region (2 mm, tiles falling); Deep 60 s on a tier 1 phone the region; Calm four stills cross-faded, no haptics; Reduce Motion stills with 0.2 s fades, haptics only when chosen; under its minimum age not offered',
    JSON.stringify(r3) === JSON.stringify([[true, 'wall', 40, 'expert', 'full', 0, 0, true, 4, true, false], [true, 'region', 20, 'fun', 'full', 0, 0, true, 2, false, true], [true, 'region', 60, 'expert', 'full', 0, 0, true, 4, true, false],
      [true, 'wall', 40, 'expert', 'calm', 4, 1.5, false, 0, false, false], [true, 'wall', 40, 'expert', 'reduced', 4, 0.2, false, 0, false, false], [true, 'wall', 40, 'expert', 'reduced', 4, 0.2, true, 0, false, false], [false, 'wall', 40, 'expert', 'full', 0, 0, true, 4, true, false]]), r3);
  const r4 = run('var p=scenePlan(D.wall.scenes[0],{aud:"expert",len:"classic",tier:2,haptics:true});[sceneShakeAt(p,0.5).k>0.8,sceneShakeAt(p,15.9).k<0.01,sceneShakeAt(p,16.1).k,scenePartAt(p,1),scenePartAt(p,10),scenePartAt(p,30)]');
  ok('[rules] the shake decays from its strongest to nothing over the rumble; the parts in their order', JSON.stringify(r4) === JSON.stringify([true, true, 0, 'rumble', 'cracks', 'quiet']), r4);
  const r5 = run('var S1=JSON.parse(JSON.stringify(D.wall.scenes[0])),C={none:0,light:1,medium:2,heavy:4};var a=sceneProblems([S1],15,C).length;delete S1.parts[1].calm;S1.parts[2].flash_hz=3;var b=sceneProblems([S1],3,C);[a,b.length,b.join(" | ").slice(0,200)]');
  ok('[rules] the build check: the shipped scene clean; a part with no Calm form, 3 flashes a second, a cost over the budget each a problem', r5[0] === 0 && r5[1] === 3, r5);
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
  if (MUT.includes('spot')) { await R('Object.defineProperty(D.app.effectPolicy,"tour",{get:function(){return"asis"},set:function(){},configurable:true});""'); console.log('MUTATION: the spotlight never dims'); }
  if (MUT.includes('life')) { await R('lifeAvoid=function(){return[]};""'); console.log('MUTATION: nothing keeps off the place'); }
  if (MUT.includes('onwall')) { await R('sowFire=function(s){if(s)s.fired=true};""'); console.log('MUTATION: a step\'s moment never fires'); }
  if (MUT.includes('quake')) { await R('var _wc=wsChoose;wsChoose=function(c,w){if(c==="show")return;_wc(c,w)};""'); console.log('MUTATION: Show me never plays'); }
  if (MUT.includes('flip')) { await R('wsFlipOf=function(){return null};""'); console.log('MUTATION: the tile never shows'); }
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

  // ---------- [spot] ----------
  const t1 = await start();
  const s1 = await J('(function(){var p=twPlace(),pb=wtPlaceBox(p),a=worldToScreen(pb.x0,pb.y0),z=worldToScreen(pb.x1,pb.y1),B={l:Math.min(a.x,z.x),t:Math.min(a.y,z.y),r:Math.max(a.x,z.x),b:Math.max(a.y,z.y)},b=ui.wt.ballBox,az=ui.wt.azu,' +
    'others=(WORLD.placed||[]).filter(function(q){return q.id!==p.id&&!q.hidden&&!q.off}).map(function(q){return{l:q.x,t:q.y,r:q.x+q.w,b:q.y+q.h}}).concat([].filter.call(ph.querySelectorAll(".mn-ptr"),function(e){return!e.hidden&&e.getClientRects().length}).map(function(e){var r=phRect(e);return{l:r.l,t:r.t,r:r.l+r.w,b:r.t+r.h}}));' +
    'return{B:B,ball:b,azu:az,others:others,gap:Math.max(B.l-b.r,b.l-B.r,B.t-b.b,b.t-B.b,0),slen:+ph.querySelector(".wtour").dataset.slen,paused:lifeNow().filter(function(x){return x.paused==="outside the told place"}).length,' +
    'alpha:[twAlpha((B.l+B.r)/2,(B.t+B.b)/2),twAlpha(12,wtTopBand()+12)],spot:ph.classList.contains("wt-spot")}})()');
  const azb = s1.azu ? { l: s1.azu.x - s1.azu.size * 0.4, t: s1.azu.y - s1.azu.size, r: s1.azu.x + s1.azu.size * 0.4, b: s1.azu.y } : null;
  const near = !!s1.azu && !!s1.ball && Math.abs(s1.azu.y - s1.ball.b) <= s1.azu.size * 1.2 + (s1.B.b - s1.B.t) && Math.min(Math.abs(s1.azu.x - s1.ball.l), Math.abs(s1.azu.x - s1.ball.r)) <= s1.azu.size * 1.5;
  ok('[spot] the balloon close to the palace (a string\'s gap, or Azu\'s height and 16 px when Azu stands between), its string seen (16 px or more), on no other place\'s name or pointer; Azu beside it (64-96 pt), never on it',
    !!t1 && s1.gap <= Math.max(72, (s1.azu ? s1.azu.size : 0) + 16) && s1.slen >= 16 && !s1.others.some(o => hit(o, s1.ball)) && !!s1.azu && s1.azu.size >= 64 && s1.azu.size <= 96 && !hit(azb, s1.ball) && near, { gap: s1.gap, slen: s1.slen, ball: s1.ball, azu: s1.azu, others: s1.others.length });
  // App › 1.5 Policy › During a tour: As is (its row by a real click: [editor]; a row's click plays its demo, which ends the tour)
  await R('D.app.effectPolicy.tour="asis";worldKick();""');
  await until('!ph.classList.contains("wt-spot")', 4000); await W(300);
  const s2 = await J(`(function(){var B=${JSON.stringify(s1.B)};return{pol:D.app.effectPolicy.tour,alpha:[twAlpha((B.l+B.r)/2,(B.t+B.b)/2),twAlpha(12,wtTopBand()+12)],spot:ph.classList.contains("wt-spot"),paused:lifeNow().filter(function(x){return x.paused==="outside the told place"}).length}})()`);
  ok('[spot] Dimmed (the default): the wall outside the palace dims (its alpha over As is\'s by 60 or more), inside it not, the loops outside pause; As is: nothing dims, nothing pauses, the tour going on',
    s1.spot && s1.paused >= 3 && s1.alpha[1] - s2.alpha[1] >= 60 && s1.alpha[0] - s2.alpha[0] <= 20 && s2.pol === 'asis' && !s2.spot && s2.paused === 0 && (await R('G.on&&!!ui.wt')), { dim: s1.alpha, asis: s2 });

  // ---------- [life] As is: the tram keeps off the palace and its name ----------
  const st2 = await until('LIFE.run.ag1', 8000);
  // a free loop slot for the tram (the other loops may hold App policy's three)
  await R('window.scrollTo(0,0);G.t12qLoops=D.app.effectPolicy.loops;D.app.effectPolicy.loops=9;LIFE.run.ag1.next=0;G.t12q={seen:0,inside:0,shown:0,t0:performance.now()/1000};worldKick();""');
  await R('(function(){var t0=performance.now();(function f(){var t=WORLD.told,dr=LIFE.drawn.ag1,g=G.t12q;if(t&&dr&&dr.at!==g.last&&dr.at>=g.t0*1000){g.last=dr.at;g.seen++;var hit=[t.box,t.label].some(function(q){return q&&dr.x0<q.x1&&q.x0<dr.x1&&dr.y0<q.y1&&q.y0<dr.y1});if(hit){g.inside++;if(dr.a>0.01)g.shown++}}if(performance.now()-t0<6500)requestAnimationFrame(f)})()})();""');
  await until('LIFE.run.ag1&&LIFE.run.ag1.runStart>=G.t12q.t0&&performance.now()/1000-LIFE.run.ag1.runStart>lifeRunLen(lifeUses().filter(function(x){return x.u.id==="ag1"})[0],effectResolve(lifeUses().filter(function(x){return x.u.id==="ag1"})[0].u))', 12000);
  const l1 = await J('G.t12q'); l1.tour = await J('({on:G.on,wt:!!ui.wt,pol:D.app.effectPolicy.tour})'); await R('D.app.effectPolicy.loops=G.t12qLoops;""');
  ok('[life] As is: the tram runs, and in every frame it would cover the palace or its name it is not drawn', !!st2 && l1.seen > 5 && l1.inside > 0 && l1.shown === 0, l1);
  await R('D.app.effectPolicy.tour="dim";""');

  // ---------- [dock] away by a real drag; the phone-up tip ----------
  // the long drags as the console's scenes dispatch them (twDrag: the palace surely leaves the screen), as test12p's [away]
  await R('twDrag(260,0);""'); await until('ui.wt&&ui.wt.look.state==="away"&&ph.querySelector(".wt-dock .wt-dockn")', 8000);
  const d1 = await J('(function(){var d=ph.querySelector(".wt-dock");if(!d)return{state:ui.wt?ui.wt.look.state:"no tour",on:G.on};var b=phRect(d);return{state:ui.wt.look.state,name:d.querySelector(".wt-dockn").textContent,arrow:!!d.querySelector(".wt-arrow .ts-icon"),l:b.l,r:b.l+b.w,w:b.w,W:ph.offsetWidth,place:L(twPlace().name)}})()');
  ok('[dock] away: the docked pill shows Azu, the place\'s name and an arrow, inside the screen', d1.state === 'away' && d1.name === d1.place && d1.arrow && d1.l >= 0 && d1.r <= d1.W && d1.w >= 120, d1);
  await R('twDrag(-260,0);""'); await until('ui.wt&&ui.wt.look.state==="in_view"', 8000);
  await R('D.app.comfort.phoneUp=1;""'); await W(300); await until('ui.wt.phoneUp>=1', 5000); await step('g1');
  const tip = await until('ph.querySelector(".wtour .wt-tip")', 5000);
  const d2 = await J('({rest:ph.classList.contains("wt-resting"),state:ui.wt.look.state,text:(ph.querySelector(".wt-tip")||{}).textContent||""})');
  ok('[dock] past the longest phone-up: a tip that the phone may come down; the tour stays live (no rest view)', tip && !d2.rest && /lower/i.test(d2.text), d2);
  await R('D.app.comfort.phoneUp=900;""');

  // ---------- [onwall] the ship at "river" ----------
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
  await R(`(ui.fullSteps||D.tour.guideSteps)[${j4}].onWallAt="word:16";""`);

  // ---------- [quake] ----------
  const toOffer = async () => { await R('G.sceneLast=null;""'); await step('g7'); return until('G.scene&&G.scene.phase==="offer"&&G.scene.at&&ph.querySelector(\'[data-ws="show"]\')', 40000); };
  const showRun = async speed => { const c = await clickSel('[data-ws="show"]'); await R(`if(G.scene)G.scene.speed=${speed};G.t12q={mid:{}};(function f(){var s=G.scene,m=G.t12q.mid;if(s&&s.phase==="play"){m.suspend=m.suspend||LIFE.suspend;m.mood=azMood();m.top=m.top||!!ph.querySelector(".ws-top .ts-recon");m.gaiola=m.gaiola||!!ph.querySelector(".ws-gaiola");if(s.shake&&s.shake.k>0)m.shook=Math.max(m.shook||0,Math.abs(s.shake.x));if(LAB.lowered&&ph.classList.contains("wt-resting"))m.rested=Math.max(m.rested||0,s.t)}if(s&&s.phase==="lines"&&ph.querySelector(".ws-gaiola"))m.gaiola=true;if(s)requestAnimationFrame(f)})();""`); return c; };
  const sceneDone = async () => { await until('!G.scene', 90000); await until('!G.on||(D.tour.guideSteps[G.i]||{}).id!=="g7"', 8000); return J('({last:G.sceneLast&&{choice:G.sceneLast.choice,seen:G.sceneLast.seen,pulses:G.sceneLast.pulses,said:G.sceneLast.said,skipped:G.sceneLast.skipped,plan:{form:G.sceneLast.plan.form,version:G.sceneLast.plan.version,scope:G.sceneLast.plan.scope,len:G.sceneLast.plan.len_s,falling:G.sceneLast.plan.falling}},mid:G.t12q&&G.t12q.mid,i:G.i,id:(D.tour.guideSteps[G.i]||{}).id,on:G.on,waiting:G.waiting})'); };
  const q0 = await toOffer();
  const qo = await J('({said:Object.keys(G.scene.said),mood:azMood(),chips:[].map.call(ph.querySelectorAll("[data-ws]"),function(e){return e.textContent}),notice:(ph.querySelector(".ws-notice")||{}).textContent})');
  const qt = await clickSel('[data-ws="tell"]'); const qd = await J('({scene:!!G.scene,last:G.sceneLast&&G.sceneLast.choice})'); await until('G.i!==7||!G.on', 8000);
  ok('[quake] after the 1755 step\'s line: the notice and the offer with its length (Show me / Just tell me), Azu serious; Just tell me (a real click): no scene, the tour goes on',
    q0 && qo.said.length === 2 && /1755/.test(qo.said[0]) && /40 seconds/.test(qo.said[1]) && qo.chips.length === 2 && qo.mood === 'serious' && qt && !qd.scene && qd.last === 'tell' && (await R('G.i!==7')), { qo, qd });
  const q1 = await toOffer(); await showRun(4);
  await until('G.scene&&G.scene.phase==="play"&&G.scene.t>3', 20000); await R('document.querySelector(\'[data-pt="lower"]\').click();""');
  await until('G.scene&&G.t12q.mid.rested>0&&G.scene.t>G.t12q.mid.rested+2', 20000); await R('document.querySelector(\'[data-pt="lower"]\').click();""');
  const qe = await sceneDone();
  ok('[quake] Show me (a real click): the scene takes the wall (Wall Life suspended, Azu serious, the Reconstruction label), the wall shakes a few mm, then the rumble, the cracks and the quiet, haptic pulses, the quiet and the rebuilding lines; lowered it goes on in the rest view; then the tour goes on',
    q1 && qe.last && qe.last.choice === 'show' && JSON.stringify(qe.last.seen) === JSON.stringify(['rumble', 'cracks', 'quiet']) && qe.last.pulses > 0 && qe.last.said.length >= 4 && !!qe.mid.suspend && qe.mid.mood === 'serious' && qe.mid.top && qe.mid.shook > 0 && qe.mid.shook <= 4 && qe.mid.rested > 0 && qe.id !== 'g7', qe);
  // Fun on a Quick visit (the region, the gentle version), skipped by a real click once its tiles fall: the rebuilding line still
  // follows, with the gaiola's placeholder
  await R('stopTour();wtEnd();P.profile.audience="fun";P.profile.length="quick";emit("profileChanged","audience");""'); await restart();
  const q3 = await toOffer(); await showRun(4); await until('G.scene&&G.scene.phase==="play"&&G.scene.t>5', 20000);
  const sk = await clickSel('[data-ws="skip"]'); const qf = await sceneDone();
  ok('[quake] Skip (a real click): the scene stops and the rebuilding line still follows', q3 && sk && qf.last.skipped && qf.last.said.some(t => /got back up/.test(t)), { sk, last: qf.last });
  ok('[quake] Fun on a Quick visit: the place\'s region, 20 s, the gentle version (tiles falling, 2 mm), its words, the gaiola\'s labelled placeholder under the rebuilding line',
    q3 && qf.last.plan.version === 'fun' && qf.last.plan.scope === 'region' && qf.last.plan.len === 20 && qf.last.plan.falling && qf.mid.shook <= 2 && qf.mid.gaiola && qf.last.said.some(t => /got back up/.test(t)), qf);
  // Calm: the four stills; Reduce Motion on a tier 1 phone: the region, the stills, no pulses
  await R('stopTour();wtEnd();P.profile.audience="expert";P.profile.length="classic";emit("profileChanged","audience");twMotion("calm");""'); await restart();
  const q4 = await toOffer(); await showRun(8); const qc = await sceneDone();
  await R('stopTour();wtEnd();twMotion("reduced");LAB.deviceTier=1;""'); await restart();
  const q5 = await toOffer(); await showRun(8); const qr = await sceneDone();
  ok('[quake] Calm: four stills (before, the cracks, ash grey, rebuilt), nothing shakes, no pulses; Reduce Motion on a tier 1 phone: the region, the same stills, no pulses',
    q4 && qc.last.plan.form === 'calm' && JSON.stringify(qc.last.seen) === JSON.stringify(['before', 'cracks', 'ash', 'rebuilt']) && !qc.mid.shook && qc.last.pulses === 0 &&
    q5 && qr.last.plan.form === 'reduced' && qr.last.plan.scope === 'region' && JSON.stringify(qr.last.seen) === JSON.stringify(['before', 'cracks', 'ash', 'rebuilt']) && qr.last.pulses === 0, { calm: qc.last, rm: qr.last });
  await put();

  // ---------- [flip] ----------
  await restart(); await drag(60); await until('ui.wt.look.state==="in_view"', 5000); await step('g2');
  const f0 = await until('ph.querySelector(".wtour .wt-flip")&&ph.querySelector(".wtour .wt-flip").offsetWidth>0', 8000); await W(300);
  const f1 = await J('(function(){var b=phRect(ph.querySelector(".wtour .wt-flip"));return{stage:ui.wt.stage.stage,line:G.tpText,tile:{l:b.l,r:b.l+b.w,w:b.w},W:ph.offsetWidth,req:!!G.req}})()');
  const fc = await clickSel('.wtour .wt-flip'); await until('G.req&&G.req.done', 5000); await W(900);
  const f2 = await J('(function(){var f=ph.querySelector(".wtour .wt-flip"),bc=phRect(f.querySelector(".bc"));return{on:f.classList.contains("on"),done:G.req?G.req.done:(G.reqLast||""),back:{l:bc.l,r:bc.l+bc.w},fact:f.querySelector(".wt-flipa").textContent}})()');
  ok('[flip] a tile of the wall glows by the palace at its true size, the line says to tap the tile; a real click turns it over, done by the visitor, the fact on its back inside the screen',
    f0 && f1.stage === 'out' && /tile/.test(f1.line) && f1.tile.l >= 0 && f1.tile.r <= f1.W && f1.tile.w >= 48 && fc && f2.on && f2.done === 'visitor' && f2.back.l >= 0 && f2.back.r <= f1.W && /seven months/.test(f2.fact), { f1, f2 });
  await R('G.t12tile=twPlace().world.parts.filter(function(q){return q.role==="tile"})[0];G.t12tile.role="";""'); await step('g2'); await until('ui.wt.i===2&&ui.wt.stage', 5000); await W(400);
  const f3 = await J('({stage:ui.wt.stage.stage,fell:ui.wt.stage.fell,size:ui.wt.size,tile:!!ph.querySelector(".wtour .wt-flip"),panel:!!ph.querySelector(".wt-ball--panel")})');
  await R('G.t12tile.role="tile";""');
  ok('[flip] no Tile marked: the step plays in the balloon\'s Panel (its kind\'s fall), and says it fell', f3.stage === 'balloon' && f3.fell === 'out' && !f3.tile && f3.size === 'panel' && f3.panel, f3);
  await put();

  // ---------- [lines] ----------
  const ln = await J('(function(){var L=voiceLines(),has=function(o,re,l){return L.filter(function(x){return x.owner===o&&x.lang===l&&re.test(x.text)}).length};return["en","pt"].map(function(l){return{look:has("world/world-tour",/./,l),offer:has("world/wall-scene",/40|20|60/,l),scene:has("world/wall-scene",/./,l),flip:has("world/world-stage",/./,l)}})})()');
  ok('[lines] the registry: the look-back lines, the scene\'s notice, offer (each visit\'s length, each audience), quiet, rebuilding and the offer\'s two rungs, the tile\'s three lines, EN and PT',
    ln.every(x => x.look === 2 && x.offer >= 6 && x.scene >= 16 && x.flip === 3), ln);

  // ---------- [editor] ----------
  // the hand-test scenes first (a row's click below plays its demo over the phone)
  // the console's touches land where the phone is drawn: the page back at its top (the Editor's clicks scrolled it)
  await R('window.scrollTo(0,0);ui.tab="guide";ui.op={};renderEditor();ph.scrollIntoView({block:"center"});""'); await W(300);
  const pre = await J('(function(){twSetup();var pr=ph.getBoundingClientRect(),vh=innerHeight;var p=twPlace(),Q=worldToScreen(p.pos.x,p.pos.y),h=worldHit(Q.x,Q.y);return{view:ui.view,stop:ui.stop,tap:ui.tap,ov:ui.overlays,on:G.on,hit:h&&h.id,Q:[Math.round(Q.x),Math.round(Q.y)],world:worldOn(),wall:LAB.wall,len:P.profile.length,aud:P.profile.audience,phone:[Math.round(pr.top),Math.round(pr.bottom),vh,scrollY]}})()');
  // in a page of their own, as the developer opens the Lab and its console (the sections above leave this page's phone as they used it)
  const p2 = await b.newPage({ viewport: { width: 1500, height: 1000 } }); p2.on('pageerror', e => errs.push(e.message));
  await p2.goto(labUrl('#probe')); await p2.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p2.waitForTimeout(1200);
  const J2 = src => p2.evaluate(s => LAB.run(s), 'Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await J2('P.guide.mute=true');
  const sc = [];
  for (const id of ['tw_spot', 'tw_onwall', 'tw_flip']) sc.push([id].concat(await J2(`Promise.resolve((function(){var s=AGSCENES.filter(function(x){return x.id==="${id}"})[0];s.setup();return s.act()})()).then(function(r){return[r[0],r[1]]})`)));
  ok('[editor] the hand-test scenes pass from Ask Azu\'s console (tw_spot, tw_onwall, tw_flip; tw_quake and tw_quake_calm are [quake]\'s own runs, so the file stays under 300 s)', sc.every(x => x[1] === true), { sc, pre });
  await p2.close();
  const ed1 = await J('(function(){var out={};[["app","pol:fx"],["places","wall:onwall"]].forEach(function(t){ui.tab=t[0];ui.level=9;ui.op={};ui.op[t[1]]=true;ui.op["wsc:quake1755"]=true;renderEditor();var f=ed.querySelector(\'[data-fo="\'+t[1]+\'"]\');out[t[1]]=f?[].map.call(f.querySelectorAll(".row"),function(r){return r.querySelector("label")?r.querySelector("label").textContent:""}):null});' +
    'ui.tab="places";ui.level=9;ui.op={};ui.op["pl:onwall"]=true;ui.op["pw:rp2"]=true;renderEditor();var f=ed.querySelector(\'[data-fo="pw:rp2"]\');out.use=f?[].map.call(f.querySelectorAll(".row label"),function(l){return l.textContent}):null;' +
    'ui.sel.gstep="g7";ui.op.m3=true;ui.op["gs:g7"]=true;renderEditor();var g=ed.querySelector(\'[data-fo="gs:g7"]\');out.step=g?[].filter.call(g.querySelectorAll(".row"),function(r){var l=r.querySelector("label");return l&&l.textContent==="On the wall"}).map(function(r){return r.textContent.slice(0,160)}):null;return out})()');
  await R('if(G.on)stopTour();wtEnd();D.app.effectPolicy.tour="dim";ui.tab="app";ui.level=9;ui.op={};ui.op["pol:fx"]=true;renderEditor();""'); await W(300);
  const asis = await clickSel('[data-set="@D.app.effectPolicy.tour"][data-v="asis"]', 'ed'); const pol = await R('D.app.effectPolicy.tour'); await R('D.app.effectPolicy.tour="dim";window.scrollTo(0,0);""');
  ok('[editor] App › 1.5 › During a tour: As is, by a real click, sets the policy', asis && pol === 'asis', { asis, pol });
  const keys = ['D.app.effectPolicy.tour','D.wall.scenes.0.scope', 'D.wall.scenes.0.len.quick', 'D.wall.scenes.0.minAge', 'D.wall.scenes.0.haptics.rm', 'D.wall.pois.6.world.onWall.1.points', 'D.tour.guideSteps.4.onWall', 'D.tour.guideSteps.4.onWallAt'];
  const noDemo = await J(JSON.stringify(keys) + '.filter(function(k){return!rowDemoOf(k)})');
  ok('[editor] the rows at their nodes: App › 1.5 During a tour; Places › 3.1 the scene (scope, a length per visit, notice, minimum age, haptics, its parts with their forms, Solemn); 3.3.5 Points at the content; 3.3.8 the step\'s On the wall; each declares its demo',
    ed1['pol:fx'] && ed1['pol:fx'].some(t => /During a tour/.test(t)) && ed1['wall:onwall'] && ['Scope', 'Length · Quick', 'Length · Deep', 'Sensitive notice', 'Minimum age', 'Haptics under Reduce Motion', 'Mood', 'Part · The rumble', 'Part · The quiet'].every(k => ed1['wall:onwall'].some(t => t.indexOf(k) === 0)) &&
    ed1.use && ed1.use.indexOf('Points at the content') >= 0 && ed1.step && ed1.step.length === 1 && /Scene · The earthquake/.test(ed1.step[0]) && noDemo.length === 0, { ed1, noDemo });
  } catch (e) { ok('the run reached its end (a section stopped: ' + String(e.message).slice(0, 160) + ')', false); }
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? `FAILED ${fails}` : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
