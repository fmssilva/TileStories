// test15h (Playwright + the installed Edge, about 2 min): node tests/test15h.js -> PASS/FAIL per check. Decision pass, step 1 (calls 226,
// 230): the sheets' gaps closed to "decided", through the Editor's and the visitor's controls.
// [normal]  one name for the middle length (calls 143, 147 a): App › 1.7's experiment Depth reads Quick · Normal; 6.4's beat
//           Length reads From Normal, its Plays in "at Normal"; no "Classic" left in the App, Places, Experiences and Guide tabs (every
//           foldout open) nor in the console's scene labels; the data key stays classic; (fix round A, C, 2026-12-01) the dimension is
//           Depth in 1.1's line ("Now: Expert (...), Normal, Premium", no id), its subtitle, 1.7's experiment and 1.3 › Audience in
//           Settings (no "visit length"); 1.3 › Settings panel's help lists the text sizes the phone offers, Phone · S · M · L · XL;
// [spots]   Places › 3.1 › Tracking › Safe standing spots: the floor plan, the three stand-ins, each spot's rows; the rules (the spot whose
//           reach holds a place, the nearest of them; the places no spot reaches; too close with its way out); + Add a spot (a real
//           click: one spot more in the widest stretch no spot reaches, one Undo step), Remove this spot (one step); a tour's start on the
//           wall names the place's spot in the guide's pill, once a spot a visit; the camera stepped in past Too close shows A step back,
//           stepped back it goes; never during the show's good spot;
// [beats]   6.4 › S1: + Add a beat (a real click: a beat at the end, at the last beat's place, its foldout open), Move earlier (a real
//           click: one up), Its place (a real pick: the frame's place, the old part cleared), Remove this beat; each one Undo step (the
//           top bar's Undo, a real click); the dilemma moves as one (its beat and its branches), a branch has no Move;
// [stops]   6.3 › The palace's three lives: + Add a stop (a real click: the next stop of the axis after the last, its line a new word, the
//           build's journey check clean), Remove this stop; each one Undo step; a scene's journey adds none (its acts are the scene's).
// MUTATE=1 (or a list: normal, spots, beats, stops): Classic back in 1.7; the spot always the first; Move does nothing; a stop added out
// of the axis's order. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['normal', 'spots', 'beats', 'stops'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required', '--disable-accelerated-2d-canvas'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const base = (aud, mode) => 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15h")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="' + (aud || 'expert') + '";P.profile.motion="phone";P.profile.text="m";P.profile.mode="' + (mode || 'light') + '";P.profile.length="classic";emit("profileChanged","audience");if(G.on)stopTour();if(typeof wtEnd==="function")wtEnd();if(G.story)storyEnd("t");if(G.scene)sceneEnd("aborted");if(ui.tc)tcHide();timeHome("home");goScreen("main",{stop:"closed"});renderPhone(false);';
  const edOpen = (tab, ops, extra) => R('ui.tab="' + tab + '";ui.level=1;' + (extra || '') + 'ui.op=' + JSON.stringify(ops) + ';renderEditor();""');
  const click = async sel => { const l = p.locator('#ed ' + sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(450); return true };
  const undo = async () => { if (await p.locator('#undo').isDisabled()) return; await p.click('#undo'); await W(450) }; // nothing to undo (a change that wrote nothing): no step
  if (MUT.includes('normal')) await R('FB_EXP_KINDS.length.names=["Quick","Classic"];""');
  if (MUT.includes('spots')) await R('ssSpotFor=function(s){return(s||[])[0]||null};""');
  if (MUT.includes('beats')) await R('steMove=function(){return false};""');
  if (MUT.includes('stops')) await R('jnNextStop=function(m){var ks=journeyStops(m);return ks[0]};""');

  // ---------- [normal] ----------
  await R(base() + '""');
  await edOpen('app', { 'n:1.7': true, 'ap:feedback': true, 'fbx:x_length': true }); await W(400);
  const fx = await J('(function(){var f=ed.querySelector(\'[data-fo="fbx:x_length"]\');return f?f.textContent.replace(/\\s+/g," "):""})()');
  await edOpen('exp', { 'n:6.4': true, 'sty:s1_pombal': true, 'stb:s1_pombal:p2': true }, 'ui.storyEd="s1_pombal";'); await W(400);
  const st = await J('(function(){var f=ed.querySelector(\'[data-fo="stb:s1_pombal:p2"]\'),s=ed.querySelector(\'[data-fo="sty:s1_pombal"]\'),o=f?[].map.call(f.querySelectorAll("option"),function(x){return x.textContent}):[];return{len:o.filter(function(t){return/^From |Deep only/.test(t)}),plays:s?((s.textContent.match(/Plays in[^·]*·[^·]*·[^·]*/)||[""])[0]):""}})()');
  const cls = await J('(function(){var out={};["app","places","exp","guide"].forEach(function(t){ui.tab=t;ui.level=9;ui.op={};renderEditor();out[t]=(ed.textContent.match(/\\bClassic\\b/g)||[]).length});ui.level=1;out.scenes=AGSCENES.filter(function(s){return/\\bClassic\\b/.test(String(s.label||"")+JSON.stringify(s.expect||""))}).map(function(s){return s.id});out.key=PROFILE_LENGTHS.indexOf("classic")>=0;return out})()');
  ok('[normal] 1.7 › Depth reads Quick · Normal; 6.4\'s beat Length From Quick · From Normal · Deep only, Plays in "at Normal"; no "Classic" in the App, Places, Experiences and Guide tabs (every foldout open) nor in a console scene; the data key stays classic (calls 143, 147 a)',
    /^Depth/.test(fx.trim()) && /Quick/.test(fx) && /Normal/.test(fx) && !/Classic|visit length/i.test(fx) && st.len.join() === 'From Quick,From Normal,Deep only' && /at Normal/.test(st.plays) && cls.app === 0 && cls.places === 0 && cls.exp === 0 && cls.guide === 0 && cls.scenes.length === 0 && cls.key,
    { fx: fx.slice(0, 200), st, cls });
  // the Editor's words for Depth (fix A) and the Settings panel's help (fix C)
  await edOpen('app', { 'ap:prof': true, 'n:1.3': true, 'n:setyou': true, 's8set': true, 's5settings': true }); await W(400);
  const nm = await J('(function(){var n1=ed.querySelector(\'[data-fo="ap:prof"]\'),s8=ed.querySelector(\'[data-comp="s8set"]\')||ed.querySelector(\'[data-fo="s8set"]\'),s5=ed.querySelector(\'[data-comp="s5settings"]\')||ed.querySelector(\'[data-fo="s5settings"]\'),t=function(e){return e?e.textContent.replace(/\\s+/g," "):""};var l=t(n1);return{now:(l.match(/Now: [^.]*\\./)||[""])[0],vl:/visit length/i.test(l),s8:t(s8).slice(0,160),s5:t(s5),key:P.profile.length}})()');
  ok('[normal] App › 1.1 names Depth, never "visit length", its line "Now: …" the option\'s name (Normal, Premium), never an id; 1.3 › Audience in Settings says the Depth; Settings panel\'s help lists Text size: Phone · S · M · L · XL (fixes A, C)',
    /Now: .*, Normal, Premium\./.test(nm.now) && !/classic|premium/.test(nm.now) && !nm.vl && /the Depth/.test(nm.s8) && !/visit length/i.test(nm.s8) && nm.s5.indexOf('Text size: Phone · S · M · L · XL') >= 0 && !/Default \/ Large/.test(nm.s5) && nm.key === 'classic', nm);
  tsec('normal');

  // ---------- [spots] ----------
  await R(base() + '""');
  const pure = await J('(function(){var S=[{id:"a",x:100,reach:{x0:0,x1:200}},{id:"b",x:300,reach:{x0:150,x1:450}},{id:"c",x:470,reach:{x0:460,x1:640}}];return{in1:ssSpotFor(S,120).id,both:ssSpotFor(S,190).id,reach:ssSpotFor(S,440).id,none:ssSpotFor(S,455).id,un:ssUnreached(S,[{pos:{x:455}},{pos:{x:50}}]).length,close:[ssTooClose(0.9,1,false),ssTooClose(1.1,1,true),ssTooClose(1.25,1,true),ssTooClose(1.1,1,false)],nw:ssNewSpot(S,640,2.6).x}})()');
  ok('[spots] the rules: the spot whose reach holds the place (the nearest of them; a nearer spot that does not reach it never), else the nearest spot; a place no spot reaches listed; too close under Too close, gone only 0.2 m past it; a new spot in the widest stretch no spot reaches',
    pure.in1 === 'a' && pure.both === 'a' && pure.reach === 'b' && pure.none === 'c' && pure.un === 1 && JSON.stringify(pure.close) === '[true,true,false,false]' && pure.nw === 455, pure);
  await edOpen('places', { 'n:3.1': true, 'wall:lisbon': true, 'wall:spots': true }); await W(400);
  const ed0 = await J('(function(){var f=ed.querySelector(\'[data-fo="wall:spots"]\');return f?{plan:!!f.querySelector("svg.ss-plan"),dots:f.querySelectorAll("svg.ss-plan circle").length,spots:[].map.call(f.querySelectorAll(\'details[data-fo^="ss:"]\'),function(d){return d.dataset.fo}),node:(f.closest("[data-node]")||{dataset:{}}).dataset.node,close:!!f.querySelector(\'[data-num="@D.wall.tooCloseM"]\')}:null})()');
  const n0 = await R('D.wall.spots.length'); const added = await click('[data-ssadd]');
  const a1 = await J('(function(){var s=D.wall.spots[D.wall.spots.length-1];return{n:D.wall.spots.length,id:s.id,x:s.x,open:!!ed.querySelector(\'details[data-fo="ss:\'+s.id+\'"][open]\')}})()');
  await undo(); const n1 = await R('D.wall.spots.length');
  await edOpen('places', { 'n:3.1': true, 'wall:lisbon': true, 'wall:spots': true, 'ss:sp_window': true }); await W(400);
  const removed = await click('[data-fo="ss:sp_window"] [data-ssdel]'); const n2 = await J('D.wall.spots.map(function(s){return s.id})');
  await undo(); const n3 = await J('D.wall.spots.map(function(s){return s.id})');
  ok('[spots] Places › 3.1 › Tracking › Safe standing spots: the floor plan (the places and the three spots), Too close, each spot in place; + Add a spot (a real click) adds one in the widest stretch no spot reaches, its foldout open, one Undo step; Remove this spot (a real click) one step',
    ed0 && ed0.plan && ed0.spots.join() === 'ss:sp_door,ss:sp_bench,ss:sp_window' && ed0.close && n0 === 3 && added && a1.n === 4 && a1.open && n1 === 3 && removed && n2.join() === 'sp_door,sp_bench' && n3.join() === 'sp_door,sp_bench,sp_window',
    { ed0, n0, added, a1, n1, removed, n2, n3 });
  // the flow: a tour's start on the wall names the place's spot, once a visit
  await R(base() + 'sgMem().ssNamed=[];var E=window.__ssE=[];on("ss.stand",function(id,pl,why){E.push([id,pl,why])});""');
  await R('wtDemoTour("g1");""'); await W(1500);
  const f1 = await J('({shown:ui.ss.shown,text:(ph.querySelector(".ss-pill")||{}).textContent||"",ev:window.__ssE.slice(),place:ui.wt&&ui.wt.place})');
  await R('if(G.on)stopTour();wtEnd();ui.ss.stand=null;""'); await W(400); await R('wtDemoTour("g1");""'); await W(1200);
  const f2 = await J('({shown:ui.ss.shown,ev:window.__ssE.length})');
  await R('if(G.on)stopTour();wtEnd();ui.ss.stand=null;""'); await W(300);
  ok('[spots] a tour\'s start on the wall (the place\'s tour played there) names the spot whose reach holds the place in the guide\'s pill (the Ribeira Palace: by the bench, 3 m back); the same spot is not named again that visit',
    f1.shown === 'stand' && /by the bench, about 3 m/.test(f1.text) && f1.ev.length === 1 && f1.ev[0][0] === 'sp_bench' && f1.ev[0][1] === 'ribeira_palace' && f2.shown !== 'stand' && f2.ev === 1, { f1, f2 });
  // A step back: the camera stepped in past Too close, then back; never while the show's good spot shows
  await R(base('fun') + 'mainLookAt(0.5,0.5);ui.camZoom=3;camPaint();camLayer();""'); await W(700);
  const b1 = await J('({shown:ui.ss.shown,d:ssDistNow(),text:(ph.querySelector(".ss-pill")||{}).textContent||""})');
  await R('ui.camZoom=2.3;camPaint();camLayer();""'); await W(500); const b2 = await J('({shown:ui.ss.shown,d:ssDistNow()})');
  await R('ui.camZoom=1.5;camPaint();camLayer();""'); await W(500); const b3 = await J('({shown:ui.ss.shown,d:ssDistNow()})');
  // the good spot's guide (its own step back): one tick with the show holding for the spot, the scene put back at once
  await R('ui.camZoom=3;camPaint();camLayer();""'); await W(400); const b4 = await J('(function(){var k=G.scene;G.scene={hold:"spot",sc:{}};try{ssTick();return{shown:ui.ss.shown}}finally{G.scene=k;ssTick()}})()'); await R('ui.camZoom=1;camPaint();camLayer();""'); await W(400);
  ok('[spots] the camera stepped in past Too close (1 m: 0.87 m) shows A step back with Fun\'s words; at 1.13 m (under 1.2 m) it stays; at 1.73 m it goes; never during the show\'s good spot',
    b1.shown === 'back' && /A step back/.test(b1.text) && /Step back/.test(b1.text) && b2.shown === 'back' && b3.shown === '' && b4.shown === '', { b1, b2, b3, b4 });
  tsec('spots');

  // ---------- [beats] ----------
  await R(base() + '""');
  const S1 = 'D.wall.stories.filter(function(x){return x.id==="s1_pombal"})[0]';
  const order = () => J(S1 + '.beats.map(function(b){return b.id})');
  await edOpen('exp', { 'n:6.4': true, 'sty:s1_pombal': true }, 'ui.storyEd="s1_pombal";'); await W(400);
  const o0 = await order(); const ad = await click('[data-stbeat^="add|s1_pombal"]'); const o1 = await order(); const nid = o1[o1.length - 1];
  const nb = await J('(function(){var s=' + S1 + ',b=s.beats.filter(function(x){return x.id==="' + nid + '"})[0],lp="";for(var i=s.beats.length-2;i>=0&&!lp;i--){var w=storyBeatWhere(s.beats[i],storyOf("s1_pombal"));if(w&&w.place)lp=w.place}return{frame:b.frame,lastPlace:lp,open:!!ed.querySelector(\'details[data-fo="stb:s1_pombal:' + nid + '"][open]\')}})()');
  const mv = await click('[data-stbeat="up|s1_pombal|' + nid + '"]'); const o2 = await order();
  await undo(); const o3 = await order();
  // its place: a real pick on p2 (a beat framed by a part of the palace): the place changes, the old part goes
  await edOpen('exp', { 'n:6.4': true, 'sty:s1_pombal': true, 'stb:s1_pombal:p2': true }, 'ui.storyEd="s1_pombal";'); await W(400);
  const p2a = await J(S1 + '.beats.filter(function(x){return x.id==="p2"})[0].frame');
  const ps = '#ed [data-fo="stb:s1_pombal:p2"] select[data-stplace]'; let picked = false;
  if (await p.locator(ps).count()) { await p.locator(ps).scrollIntoViewIfNeeded(); await p.selectOption(ps, 'castle_hill'); await W(500); picked = true }
  const p2b = await J(S1 + '.beats.filter(function(x){return x.id==="p2"})[0].frame'); await undo(); const p2c = await J(S1 + '.beats.filter(function(x){return x.id==="p2"})[0].frame');
  await edOpen('exp', { 'n:6.4': true, 'sty:s1_pombal': true, ['stb:s1_pombal:' + nid]: true }, 'ui.storyEd="s1_pombal";'); await W(400);
  const del = await click('[data-stbeat="del|s1_pombal|' + nid + '"]'); const o4 = await order(); await undo(); const o5 = await order(); await undo(); const o6 = await order();
  ok('[beats] 6.4 › S1 by real clicks: + Add a beat (one at the end, at the last beat\'s place, its foldout open), Move earlier (one up), Remove this beat; Its place (a real pick on p2: Castle Hill, the palace\'s part cleared); each one Undo step',
    ad && o1.length === o0.length + 1 && nb.frame && nb.frame.place === nb.lastPlace && nb.open && mv && o2[o2.length - 2] === nid && o3[o3.length - 1] === nid && picked && p2b.place === 'castle_hill' && !p2b.part && JSON.stringify(p2c) === JSON.stringify(p2a) &&
    del && o4.join() === o0.join() && o5.join() === o1.join() && o6.join() === o0.join(), { o0, o1, nid, nb, mv, o2, o3, p2a, p2b, p2c, del, o4, o5, o6 });
  // the dilemma moves as one: S5's choice beat and its two branches; a branch has no Move
  const dl = await J('(function(){var s=D.wall.stories.filter(function(x){return x.id==="s5_ship"})[0];if(!s)return null;var c=s.beats.filter(function(x){return x.choice})[0];if(!c)return{none:true};var ids=function(){return s.beats.map(function(b){return b.id}).join()},i0=ids(),u=steUnits(s).map(function(g){return g.map(function(b){return b.id}).join("+")}),k=u.findIndex(function(x){return x.indexOf(c.id+"+")===0}),moved=steMove(s,c.id,k>0?-1:1),i1=ids();steMove(s,c.id,k>0?1:-1);return{unit:u[k],moved:moved,before:i0,after:i1,back:ids()===i0,branchRow:steOrderRow(s,storyBeatById(s,c.choice.a),0).indexOf("data-stbeat")<0}})()');
  ok('[beats] the dilemma moves as one (its beat with its two branches together); a branch has no Move of its own',
    dl && !dl.none && /\+.*\+/.test(dl.unit) && dl.moved && dl.after !== dl.before && dl.back && dl.branchRow, dl);
  tsec('beats');

  // ---------- [stops] ----------
  await R(base() + '""');
  const keys = () => J('momentById("palace_lives").stops.map(function(s){return s.key})');
  await edOpen('exp', { 'n:6.3': true, 'mom:palace_lives': true }, 'ui.moment="palace_lives";'); await W(400);
  const k0 = await keys(); const sa = await click('[data-jnstop^="add|"]'); const k1 = await keys();
  const s1 = await J('(function(){var m=momentById("palace_lives"),s=m.stops[m.stops.length-1];return{line:s.line,word:!!D.words.tx[s.line],at:s.at,problems:journeyProblems([m]),open:!!ed.querySelector(\'details[data-fo="jns:palace_lives:\'+(m.stops.length-1)+\'"][open]\'),order:journeyStops(m).indexOf(s.key)>journeyStops(m).indexOf(m.stops[m.stops.length-2].key)}})()');
  await undo(); const k2 = await keys();
  await edOpen('exp', { 'n:6.3': true, 'mom:palace_lives': true, 'jns:palace_lives:1': true }, 'ui.moment="palace_lives";'); await W(400);
  const sr = await click('[data-fo="jns:palace_lives:1"] [data-jnstop^="del|"]'); const k3 = await keys(); await undo(); const k4 = await keys();
  await edOpen('exp', { 'n:6.3': true, 'mom:through_time': true }, 'ui.moment="through_time";'); await W(400);
  const sc = await J('({add:!!ed.querySelector(\'[data-fo="mom:through_time"] [data-jnstop]\'),line:/the scene\'s acts/.test((ed.querySelector(\'[data-fo="mom:through_time"]\')||{}).textContent||"")})');
  ok('[stops] 6.3 › The palace\'s three lives by real clicks: + Add a stop (the next stop of the axis after the last, its line a new word, the journey check clean, its foldout open), Remove this stop; each one Undo step; the scene\'s journey adds none (its acts are the scene\'s)',
    sa && k1.length === k0.length + 1 && s1.word && s1.problems.length === 0 && s1.order && s1.open && k2.join() === k0.join() && sr && k3.length === k0.length - 1 && k3.indexOf(k0[1]) < 0 && k4.join() === k0.join() && !sc.add && sc.line,
    { k0, k1, s1, k2, sr, k3, k4, sc });
  tsec('stops');
  } catch (e) { fails++; console.log('FAIL crash ' + (e && e.stack || e)); }
  ok('no page error', errs.length === 0, errs.slice(0, 5));
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL crash ' + e.message); process.exit(1) });
